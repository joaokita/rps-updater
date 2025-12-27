using Helpers;

using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

// Configuration
var config = new MigrationConfig
{
    BaseFilesPath = "after-migration/files",
    RemoteApiBaseUrl = "https://api.nfse.io/v2/companies",
    LocalApiBaseUrl = "http://localhost:9140/v2/companies",
    MaxDegreeOfParallelism = 10,
    MaxRetries = 3,
    TimeoutSeconds = 30
};

var basePath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", ".."));
var filesPath = Path.Combine(basePath, config.BaseFilesPath);
var filesJsonDirectory = Path.Combine(filesPath, "2_convert_mongo_object_to_api_object");
var csvOutputPath = Path.Combine(filesPath, "companies_status.csv");

// Load API key mappings
var apiKeysMapped = await LoadApiKeyMappingsAsync(Path.Combine(filesPath, "apikey_mappings.json"));

// Load company IDs to process
var companyIds = await LoadCompanyIdsAsync(Path.Combine(filesPath, "missing_companies.txt"));

Console.WriteLine($"Processing {companyIds.Count} companies with parallelism of {config.MaxDegreeOfParallelism}...");

var jsonOptions = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true,
    Converters = { new JsonStringEnumConverter() }
};

var results = new ConcurrentBag<CompanyMigrationResult>();
var processedCount = 0;

using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(config.TimeoutSeconds) };
using var cts = new CancellationTokenSource();

Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
    Console.WriteLine("\nCancellation requested. Waiting for in-flight operations...");
};

try
{
    await Parallel.ForEachAsync(
        companyIds,
        new ParallelOptions
        {
            MaxDegreeOfParallelism = config.MaxDegreeOfParallelism,
            CancellationToken = cts.Token
        },
        async (companyId, cancellationToken) =>
        {
            var result = await ProcessCompanyAsync(
                companyId,
                apiKeysMapped,
                filesJsonDirectory,
                config,
                httpClient,
                jsonOptions,
                cancellationToken);

            results.Add(result);

            var count = Interlocked.Increment(ref processedCount);
            LogResult(result, count, companyIds.Count);
        });
}
catch (OperationCanceledException)
{
    Console.WriteLine("Operation was cancelled.");
}

await SaveResultsToCsvAsync(csvOutputPath, results);
PrintSummary(results);

// Helper methods
static async Task<Dictionary<string, string>> LoadApiKeyMappingsAsync(string path)
{
    var json = await File.ReadAllTextAsync(path);
    var mappings = JsonSerializer.Deserialize<ApiKeyMappingsFile>(json)
        ?? throw new InvalidOperationException("Failed to deserialize API key mappings file.");

    return mappings.Mappings
        .Where(m => !string.IsNullOrEmpty(m.Id) && !string.IsNullOrEmpty(m.ApiKey))
        .ToDictionary(m => m.Id!, m => m.ApiKey!);
}

static async Task<IReadOnlyList<string>> LoadCompanyIdsAsync(string path)
{
    var content = await File.ReadAllTextAsync(path);
    return content
        .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Distinct()
        .ToList();
}

static async Task<CompanyMigrationResult> ProcessCompanyAsync(
    string companyId,
    Dictionary<string, string> apiKeysMapped,
    string filesJsonDirectory,
    MigrationConfig config,
    HttpClient httpClient,
    JsonSerializerOptions jsonOptions,
    CancellationToken cancellationToken)
{
    apiKeysMapped.TryGetValue(companyId, out var apiKey);

    var (statusCode, exists, error) = await CheckCompanyExistsAsync(
        companyId, apiKey, config, httpClient, cancellationToken);

    if (statusCode != 404 || string.IsNullOrEmpty(apiKey))
    {
        return new CompanyMigrationResult(companyId, statusCode, exists, error);
    }

    var jsonFilePath = Path.Combine(filesJsonDirectory, $"{companyId}.json");
    if (!File.Exists(jsonFilePath))
    {
        return new CompanyMigrationResult(companyId, statusCode, false, error)
        {
            CreateError = $"JSON file not found: {jsonFilePath}"
        };
    }

    return await CreateCompanyFromFileAsync(
        companyId, apiKey, jsonFilePath, config, httpClient, jsonOptions, cancellationToken);
}

static async Task<(int StatusCode, bool Exists, string Error)> CheckCompanyExistsAsync(
    string companyId,
    string? apiKey,
    MigrationConfig config,
    HttpClient httpClient,
    CancellationToken cancellationToken)
{
    for (var attempt = 1; attempt <= config.MaxRetries; attempt++)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{config.RemoteApiBaseUrl}/{companyId}");
            if (!string.IsNullOrEmpty(apiKey))
            {
                request.Headers.Add("Authorization", $"ApiKey {apiKey}");
            }

            using var response = await httpClient.SendAsync(request, cancellationToken);
            var statusCode = (int)response.StatusCode;
            return (statusCode, statusCode != 404, string.Empty);
        }
        catch (Exception ex) when (attempt < config.MaxRetries && !cancellationToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)), cancellationToken);
            if (attempt == config.MaxRetries - 1)
            {
                return (-1, false, ex is TaskCanceledException ? "Timeout" : ex.Message);
            }
        }
        catch (Exception ex)
        {
            return (-1, false, ex.Message);
        }
    }

    return (-1, false, "Max retries exceeded");
}

static async Task<CompanyMigrationResult> CreateCompanyFromFileAsync(
    string companyId,
    string apiKey,
    string jsonFilePath,
    MigrationConfig config,
    HttpClient httpClient,
    JsonSerializerOptions jsonOptions,
    CancellationToken cancellationToken)
{
    try
    {
        var jsonContent = await File.ReadAllTextAsync(jsonFilePath, cancellationToken);
        var companyData = JsonSerializer.Deserialize<CompanyResource>(jsonContent, jsonOptions);

        if (companyData is null)
        {
            return new CompanyMigrationResult(companyId, 404, false, string.Empty)
            {
                CreateError = $"Failed to deserialize company data from: {jsonFilePath}"
            };
        }

        var (created, createStatusCode, createError) = await PostCompanyAsync(
            companyData, apiKey, config.LocalApiBaseUrl, httpClient, jsonOptions, cancellationToken);

        if (!created)
        {
            return new CompanyMigrationResult(companyId, 404, false, string.Empty)
            {
                CreateError = createError
            };
        }

        var (municipalTaxCreated, municipalTaxError) = await CreateMunicipalTaxIfExistsAsync(
            companyId, apiKey, jsonContent, config.LocalApiBaseUrl, httpClient, jsonOptions, cancellationToken);

        return new CompanyMigrationResult(companyId, createStatusCode, true, string.Empty)
        {
            Created = true,
            MunicipalTaxCreated = municipalTaxCreated,
            MunicipalTaxError = municipalTaxError
        };
    }
    catch (Exception ex)
    {
        return new CompanyMigrationResult(companyId, 404, false, string.Empty)
        {
            CreateError = $"POST error: {ex.Message}"
        };
    }
}

static async Task<(bool Success, int StatusCode, string Error)> PostCompanyAsync(
    CompanyResource companyData,
    string apiKey,
    string baseUrl,
    HttpClient httpClient,
    JsonSerializerOptions jsonOptions,
    CancellationToken cancellationToken)
{
    var createResource = new CreateCompanyResource { Company = companyData };
    var requestBody = JsonSerializer.Serialize(createResource, jsonOptions);

    using var request = new HttpRequestMessage(HttpMethod.Post, baseUrl);
    request.Headers.Add("Authorization", $"ApiKey {apiKey}");
    request.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");

    using var response = await httpClient.SendAsync(request, cancellationToken);
    var statusCode = (int)response.StatusCode;

    if (statusCode is >= 200 and < 300)
    {
        return (true, statusCode, string.Empty);
    }

    var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
    return (false, statusCode, $"Status {statusCode}: {responseBody}");
}

static async Task<(bool Created, string Error)> CreateMunicipalTaxIfExistsAsync(
    string companyId,
    string apiKey,
    string jsonContent,
    string baseUrl,
    HttpClient httpClient,
    JsonSerializerOptions jsonOptions,
    CancellationToken cancellationToken)
{
    using var jsonDoc = JsonDocument.Parse(jsonContent);

    if (!jsonDoc.RootElement.TryGetProperty("MunicipalTax", out var municipalTaxElement) &&
        !jsonDoc.RootElement.TryGetProperty("municipalTax", out municipalTaxElement))
    {
        return (false, string.Empty);
    }

    var municipalTaxResource = JsonSerializer.Deserialize<MunicipalTaxResource>(
        municipalTaxElement.GetRawText(), jsonOptions);

    if (municipalTaxResource is null)
    {
        return (false, string.Empty);
    }

    var requestBody = JsonSerializer.Serialize(municipalTaxResource, jsonOptions);

    using var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/{companyId}/municipaltaxes");
    request.Headers.Add("Authorization", $"ApiKey {apiKey}");
    request.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");

    using var response = await httpClient.SendAsync(request, cancellationToken);
    var statusCode = (int)response.StatusCode;

    if (statusCode is >= 200 and < 300)
    {
        return (true, string.Empty);
    }

    var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
    return (false, $"Status {statusCode}: {responseBody}");
}

static void LogResult(CompanyMigrationResult result, int current, int total)
{
    var progress = $"[{current}/{total}]";
    var details = new StringBuilder($"{progress} Company: {result.CompanyId}, Status: {result.StatusCode}, Exists: {result.Exists}");

    if (result.Created) details.Append($", Created: {result.Created}");
    if (result.MunicipalTaxCreated) details.Append($", MunicipalTaxCreated: {result.MunicipalTaxCreated}");
    if (!string.IsNullOrEmpty(result.Error)) details.Append($", Error: {result.Error}");
    if (!string.IsNullOrEmpty(result.CreateError)) details.Append($", CreateError: {result.CreateError}");
    if (!string.IsNullOrEmpty(result.MunicipalTaxError)) details.Append($", MunicipalTaxError: {result.MunicipalTaxError}");

    Console.WriteLine(details.ToString());
}

static async Task SaveResultsToCsvAsync(string path, ConcurrentBag<CompanyMigrationResult> results)
{
    var csvLines = new List<string>(results.Count + 1)
    {
        "CompanyId,StatusCode,Exists,Created,CreateError,MunicipalTaxCreated,MunicipalTaxError,Error"
    };

    csvLines.AddRange(
        results
            .OrderBy(r => r.CompanyId)
            .Select(r => string.Join(",",
                r.CompanyId,
                r.StatusCode,
                r.Exists,
                r.Created,
                EscapeCsvField(r.CreateError),
                r.MunicipalTaxCreated,
                EscapeCsvField(r.MunicipalTaxError),
                EscapeCsvField(r.Error))));

    await File.WriteAllLinesAsync(path, csvLines);
    Console.WriteLine($"CSV saved to: {path}");
}

static string EscapeCsvField(string value) =>
    string.IsNullOrEmpty(value) ? "\"\"" : $"\"{value.Replace("\"", "\"\"")}\"";

static void PrintSummary(ConcurrentBag<CompanyMigrationResult> results)
{
    var resultsList = results.ToList();
    Console.WriteLine($"""
        Total processed: {resultsList.Count}
        Existing: {resultsList.Count(r => r.Exists)}
        Not found: {resultsList.Count(r => !r.Exists)}
        Created: {resultsList.Count(r => r.Created)}
        Create Failed: {resultsList.Count(r => !r.Created && !string.IsNullOrEmpty(r.CreateError))}
        MunicipalTax Created: {resultsList.Count(r => r.MunicipalTaxCreated)}
        MunicipalTax Failed: {resultsList.Count(r => !r.MunicipalTaxCreated && !string.IsNullOrEmpty(r.MunicipalTaxError))}
        """);
}

// Types
record MigrationConfig
{
    public required string BaseFilesPath { get; init; }
    public required string RemoteApiBaseUrl { get; init; }
    public required string LocalApiBaseUrl { get; init; }
    public int MaxDegreeOfParallelism { get; init; } = 10;
    public int MaxRetries { get; init; } = 3;
    public int TimeoutSeconds { get; init; } = 30;
}

record CompanyMigrationResult(string CompanyId, int StatusCode, bool Exists, string Error)
{
    public bool Created { get; init; }
    public string CreateError { get; init; } = string.Empty;
    public bool MunicipalTaxCreated { get; init; }
    public string MunicipalTaxError { get; init; } = string.Empty;
}

