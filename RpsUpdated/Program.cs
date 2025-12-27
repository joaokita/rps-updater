using Helpers;
using System.Collections.Concurrent;
using System.Text.Json;
using System.Net.Http;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;

// Constants and configuration
const string BaseFilesPath = "after-migration/files";
const int MaxDegreeOfParallelism = 16;
const string ApiKeyMappingsFileName = "apikey_mappings.json";
const string V1JsonDirectoryName = "2_convert_mongo_object_to_api_object";
const string MatchesCsvFileName = "rps_matches.csv";
const string MismatchesCsvFileName = "rps_mismatches.csv";
const string MissingMunicipalTaxWithRpsCsvFileName = "rps_missing_municipal_tax_with_rps.csv";

// Cancellation support
using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (s, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};
var cancellationToken = cts.Token;

// Paths
var basePath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", ".."));
var filesPath = Path.Combine(basePath, BaseFilesPath);
var apiKeysMappingPath = Path.Combine(filesPath, ApiKeyMappingsFileName);
var filesJsonDirectory = Path.Combine(filesPath, V1JsonDirectoryName);

// Read API key mappings
string apiKeysMappingsJson;
try
{
    apiKeysMappingsJson = await File.ReadAllTextAsync(apiKeysMappingPath, cancellationToken);
}
catch (IOException ex)
{
    Console.WriteLine($"❌ Failed to read API key mappings file: {ex.Message}");
    return;
}

ApiKeyMappingsFile? apiKeysMapped;
try
{
    apiKeysMapped = JsonSerializer.Deserialize<ApiKeyMappingsFile>(apiKeysMappingsJson);
}
catch (JsonException ex)
{
    Console.WriteLine($"❌ Failed to deserialize API key mappings file: {ex.Message}");
    return;
}
if (apiKeysMapped is null)
{
    Console.WriteLine("❌ API key mappings file is empty or invalid.");
    return;
}

var validApiKeysMapped = apiKeysMapped.Mappings
    .Where(m => !string.IsNullOrEmpty(m.Id) && !string.IsNullOrEmpty(m.ApiKey))
    .ToDictionary(m => m.Id!, m => m.ApiKey!);

// Track results (thread-safe collections)
var mismatches = new ConcurrentBag<RpsMismatchResult>();
var matches = new ConcurrentBag<RpsMatchResult>();
var missingInV2 = new ConcurrentBag<string>();
var missingMunicipalTax = new ConcurrentBag<string>();
var missingMunicipalTaxWithRps = new ConcurrentBag<MissingMunicipalTaxWithRpsResult>();
var serializationFailures = new ConcurrentBag<SerializationFailureResult>();
var processed = 0;
var totalCount = validApiKeysMapped.Count;

// JSON options
var jsonOptions = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true
};
jsonOptions.Converters.Add(new EconomicActivitiesIgnoringConverter());

// HttpClient reuse
var httpClient = HttpClientFactory.Instance;

// Parallel options
var parallelOptions = new ParallelOptions
{
    MaxDegreeOfParallelism = MaxDegreeOfParallelism,
    CancellationToken = cancellationToken
};

// Processing logic
await Parallel.ForEachAsync(validApiKeysMapped, parallelOptions, async (kvp, ct) =>
{
    var (companyId, apiKey) = kvp;
    var current = Interlocked.Increment(ref processed);
    Console.WriteLine($"[{current}/{totalCount}] Processing Company {companyId}");

    try
    {
        // Get company from V2 API
        var companyResource = await CompanyApiClient.GetCompanyAsync(httpClient, companyId, apiKey, jsonOptions, ct);
        if (companyResource == null)
        {
            Console.WriteLine($"[{current}/{totalCount}]   ❌ Company not found in V2");
            missingInV2.Add(companyId);
            return;
        }

        var municipalTaxId = companyResource.Company?.MunicipalTaxNumber;

        // Read V1 JSON file first to get RPS number
        var jsonFilePath = Path.Combine(filesJsonDirectory, $"{companyId}.json");
        var v1Json = await ReadFileSafeAsync(jsonFilePath, ct);

        CompanyV1? v1Object = null;
        int rpsFromV1 = 0;

        if (!string.IsNullOrEmpty(v1Json))
        {
            try
            {
                v1Object = JsonSerializer.Deserialize<CompanyV1>(v1Json, jsonOptions);
                rpsFromV1 = v1Object?.RpsNumber ?? 0;
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"[{current}/{totalCount}]   ❌ Failed to deserialize V1 JSON file: {ex.Message}");
                serializationFailures.Add(new SerializationFailureResult(companyId, "V1JsonFile", ex.Message));
                return;
            }
        }

        if (string.IsNullOrEmpty(municipalTaxId))
        {
            Console.WriteLine($"[{current}/{totalCount}]   ⚠️ No municipal tax number found for company");
            missingMunicipalTax.Add(companyId);

            if (rpsFromV1 > 1)
            {
                Console.WriteLine($"[{current}/{totalCount}]   🟡 Missing MunicipalTax but has V1 RPS: {rpsFromV1}");
                missingMunicipalTaxWithRps.Add(new MissingMunicipalTaxWithRpsResult(companyId, rpsFromV1, apiKey));
            }
            return;
        }

        // Get municipal tax from V2 API
        var municipalTaxResource = await CompanyApiClient.GetMunicipalTaxAsync(httpClient, companyId, municipalTaxId, apiKey, jsonOptions, ct);

        if (municipalTaxResource == null)
        {
            Console.WriteLine($"[{current}/{totalCount}]   ❌ Municipal tax not found");
            missingMunicipalTax.Add(companyId);

            if (rpsFromV1 > 1)
            {
                Console.WriteLine($"[{current}/{totalCount}]   🟡 Missing MunicipalTax but has V1 RPS: {rpsFromV1}");
                missingMunicipalTaxWithRps.Add(new MissingMunicipalTaxWithRpsResult(companyId, rpsFromV1, apiKey));
            }
            return;
        }

        var rpsFromV2 = municipalTaxResource.MunicipalTax?.RpsNumber ?? 0;
        var rpsSerialNumberV2 = municipalTaxResource.MunicipalTax?.RpsSerialNumber ?? string.Empty;

        if (string.IsNullOrEmpty(v1Json))
        {
            Console.WriteLine($"[{current}/{totalCount}]   ⚠️ V1 JSON file not found: {jsonFilePath}");
            return;
        }

        // Compare RPS numbers
        if (rpsFromV1 != rpsFromV2)
        {
            Console.WriteLine($"[{current}/{totalCount}]   🔴 MISMATCH - V1 RPS: {rpsFromV1}, V2 RPS: {rpsFromV2}, V2 Serial: {rpsSerialNumberV2}");
            mismatches.Add(new RpsMismatchResult(
                CompanyId: companyId,
                MunicipalTaxId: municipalTaxId,
                ApiKey: apiKey,
                RpsV1: rpsFromV1,
                RpsV2: rpsFromV2,
                Difference: rpsFromV1 - rpsFromV2,
                RpsSerialNumberV2: rpsSerialNumberV2
            ));
        }
        else
        {
            Console.WriteLine($"[{current}/{totalCount}]   ✅ RPS Match: {rpsFromV1}, V2 Serial: {rpsSerialNumberV2}");
            matches.Add(new RpsMatchResult(
                CompanyId: companyId,
                MunicipalTaxId: municipalTaxId,
                RpsNumber: rpsFromV1,
                RpsSerialNumberV2: rpsSerialNumberV2,
                ApiKey: apiKey
            ));
        }
    }
    catch (HttpRequestException ex)
    {
        Console.WriteLine($"[{current}/{totalCount}]   ❌ HTTP error: {ex.Message}");
        serializationFailures.Add(new SerializationFailureResult(companyId, "HttpRequest", ex.Message));
    }
    catch (TaskCanceledException)
    {
        Console.WriteLine($"[{current}/{totalCount}]   ⚠️ Operation cancelled.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[{current}/{totalCount}]   ❌ Unexpected error: {ex.Message}");
        serializationFailures.Add(new SerializationFailureResult(companyId, "General", ex.Message));
    }
});

// Print final summary
Console.WriteLine("\n" + new string('=', 80));
Console.WriteLine("FINAL RESULTS SUMMARY");
Console.WriteLine(new string('=', 80));

Console.WriteLine($"\nTotal Processed: {processed}");
Console.WriteLine($"Missing in V2: {missingInV2.Count}");
Console.WriteLine($"Missing Municipal Tax: {missingMunicipalTax.Count}");
Console.WriteLine($"Missing Municipal Tax with RPS > 1: {missingMunicipalTaxWithRps.Count}");
Console.WriteLine($"RPS Matches: {matches.Count}");
Console.WriteLine($"RPS Mismatches: {mismatches.Count}");

if (!matches.IsEmpty)
{
    Console.WriteLine("\n--- RPS MATCHES ---");
    Console.WriteLine($"{"Company ID",-40} {"Municipal Tax",-20} {"RPS Number",-10} {"RPS Serial V2",-20} {"ApiKey",-40}");
    Console.WriteLine(new string('-', 130));

    foreach (var match in matches.OrderBy(m => m.CompanyId))
    {
        Console.WriteLine($"{match.CompanyId,-40} {match.MunicipalTaxId,-20} {match.RpsNumber,-10} {match.RpsSerialNumberV2,-20} {match.ApiKey,-40}");
    }

    // Export matches to CSV
    var matchesCsvPath = Path.Combine(filesPath, MatchesCsvFileName);
    var matchesCsvLines = new List<string> { "CompanyId,MunicipalTaxId,RpsNumber,RpsSerialNumberV2,ApiKey" };
    matchesCsvLines.AddRange(matches.Select(m => $"{m.CompanyId},{m.MunicipalTaxId},{m.RpsNumber},{m.RpsSerialNumberV2},{m.ApiKey}"));
    await File.WriteAllLinesAsync(matchesCsvPath, matchesCsvLines, cancellationToken);
    Console.WriteLine($"\n📁 Matches exported to: {matchesCsvPath}");
}

if (!mismatches.IsEmpty)
{
    Console.WriteLine("\n--- RPS MISMATCHES ---");
    Console.WriteLine($"{"Company ID",-40} {"Municipal Tax",-20} {"V1 RPS",-10} {"V2 RPS",-10} {"Diff",-10} {"RPS Serial V2",-20} {"ApiKey",-40}");
    Console.WriteLine(new string('-', 150));

    foreach (var mismatch in mismatches.OrderByDescending(m => Math.Abs(m.Difference)))
    {
        Console.WriteLine($"{mismatch.CompanyId,-40} {mismatch.MunicipalTaxId,-20} {mismatch.RpsV1,-10} {mismatch.RpsV2,-10} {mismatch.Difference,-10} {mismatch.RpsSerialNumberV2,-20} {mismatch.ApiKey,-40}");
    }

    // Export to CSV
    var csvPath = Path.Combine(filesPath, MismatchesCsvFileName);
    var csvLines = new List<string> { "CompanyId,MunicipalTaxId,ApiKey,RpsV1,RpsV2,Difference,RpsSerialNumberV2" };
    csvLines.AddRange(mismatches.Select(m => $"{m.CompanyId},{m.MunicipalTaxId},{m.ApiKey},{m.RpsV1},{m.RpsV2},{m.Difference},{m.RpsSerialNumberV2}"));
    await File.WriteAllLinesAsync(csvPath, csvLines, cancellationToken);
    Console.WriteLine($"\n📁 Mismatches exported to: {csvPath}");
}

if (!missingMunicipalTaxWithRps.IsEmpty)
{
    Console.WriteLine("\n--- MISSING MUNICIPAL TAX WITH RPS > 1 ---");
    Console.WriteLine($"{"Company ID",-40} {"RPS V1",-10} {"ApiKey",-40}");
    Console.WriteLine(new string('-', 90));

    foreach (var item in missingMunicipalTaxWithRps.OrderByDescending(m => m.RpsV1))
    {
        Console.WriteLine($"{item.CompanyId,-40} {item.RpsV1,-10} {item.ApiKey,-40}");
    }

    // Export to CSV
    var csvPath = Path.Combine(filesPath, MissingMunicipalTaxWithRpsCsvFileName);
    var csvLines = new List<string> { "CompanyId,RpsV1,ApiKey" };
    csvLines.AddRange(missingMunicipalTaxWithRps.Select(m => $"{m.CompanyId},{m.RpsV1},{m.ApiKey}"));
    await File.WriteAllLinesAsync(csvPath, csvLines, cancellationToken);
    Console.WriteLine($"\n📁 Missing Municipal Tax with RPS exported to: {csvPath}");
}

if (!missingInV2.IsEmpty)
{
    Console.WriteLine("\n--- MISSING IN V2 ---");
    foreach (var id in missingInV2)
    {
        Console.WriteLine($"  - {id}");
    }
}

// Result records
static Task<string?> ReadFileSafeAsync(string path, CancellationToken ct) => ReadFileSafeAsyncImpl(path, ct);
static async Task<string?> ReadFileSafeAsyncImpl(string path, CancellationToken ct)
{
    try
    {
        return await File.ReadAllTextAsync(path, ct);
    }
    catch (FileNotFoundException)
    {
        return null;
    }
    catch (DirectoryNotFoundException)
    {
        return null;
    }
    catch (IOException)
    {
        return null;
    }
}

record RpsMismatchResult(
    string CompanyId,
    string MunicipalTaxId,
    string ApiKey,
    int RpsV1,
    int RpsV2,
    int Difference,
    string RpsSerialNumberV2
);

record RpsMatchResult(
    string CompanyId,
    string MunicipalTaxId,
    int RpsNumber,
    string RpsSerialNumberV2,
    string ApiKey
);

record SerializationFailureResult(
    string CompanyId,
    string Source,
    string ErrorMessage
);

record MissingMunicipalTaxWithRpsResult(
    string CompanyId,
    int RpsV1,
    string ApiKey
);

// HttpClientFactory for static reuse
static class HttpClientFactory
{
    public static readonly HttpClient Instance = new HttpClient();
}

// API client logic
static class CompanyApiClient
{
    public static async Task<CreateCompanyResource?> GetCompanyAsync(HttpClient httpClient, string companyId, string apiKey, JsonSerializerOptions options, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"{Config.ApiBaseUrl}/{companyId}");
        request.Headers.Add("Authorization", $"ApiKey {apiKey}");
        using var response = await httpClient.SendAsync(request, ct);
        if (response.StatusCode != System.Net.HttpStatusCode.OK)
            return null;
        var json = await response.Content.ReadAsStringAsync(ct);
        try
        {
            return JsonSerializer.Deserialize<CreateCompanyResource>(json, options);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public static async Task<MunicipalTaxResource?> GetMunicipalTaxAsync(HttpClient httpClient, string companyId, string municipalTaxId, string apiKey, JsonSerializerOptions options, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"{Config.ApiBaseUrl}/{companyId}/municipaltaxes/{municipalTaxId}");
        request.Headers.Add("Authorization", $"ApiKey {apiKey}");
        using var response = await httpClient.SendAsync(request, ct);
        if (response.StatusCode != System.Net.HttpStatusCode.OK)
            return null;
        var json = await response.Content.ReadAsStringAsync(ct);
        try
        {
            return JsonSerializer.Deserialize<MunicipalTaxResource>(json, options);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}

class EconomicActivitiesIgnoringConverter : System.Text.Json.Serialization.JsonConverter<object>
{
    public override bool CanConvert(Type typeToConvert) => false;

    public override object? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        throw new NotImplementedException();
    }

    public override void Write(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
    {
        throw new NotImplementedException();
    }
}

static class Config
{
    public const string ApiBaseUrl = "https://api.nfse.io/v2/companies";
}

// To test the execution, you can wrap the main logic in a function and call it from Main.
// This allows you to run the program once and verify its behavior.


