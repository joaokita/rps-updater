using CompanyComparer.Model;
using CompanyComparer.Service;

using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;



namespace CompanyComparer;

class Program
{
    private static readonly HttpClient httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(30) // 30 second timeout for API calls
    };
    private const string API_BASE_URL = "https://api.nfe.io/v1/companies";
    private const int MAX_CONCURRENT_REQUESTS = 16; // Reduced to avoid rate limiting
    private const int DELAY_BETWEEN_REQUESTS_MS = 200; // 500ms delay between requests

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    private static int _processedCount = 0;

    static async Task Main(string[] args)
    {
        Console.WriteLine("Company Data Comparison Tool");
        Console.WriteLine("============================\n");
        Console.WriteLine("\n");

        var mappingsPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", "files", "apikey_mappings.json");
        var jsonFilesDirectory = Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", "files", "2_convert_mongo_object_to_api_object");

        Console.WriteLine($"Reading mappings from: {mappingsPath}");
        Console.WriteLine($"JSON files directory: {jsonFilesDirectory}\n");
        Console.WriteLine("============================\n");
        Console.WriteLine("\n");

        var mappingsJson = await File.ReadAllTextAsync(mappingsPath);
        var mappingsData = JsonSerializer.Deserialize<ApiKeyMappingsFile>(mappingsJson);

        var validMappings = mappingsData.Mappings
            .Where(m => !string.IsNullOrEmpty(m.Id) && !string.IsNullOrEmpty(m.ApiKey))
            .ToList();

        Console.WriteLine($"Found {mappingsData.Mappings.Count} mappings to process.\n");
        Console.WriteLine($"Found {validMappings.Count} valid mappings with id and apiKey.\n");
        Console.WriteLine("============================\n");
        Console.WriteLine("\n");

        var itemsToProcess = validMappings.ToList();
        var totalCount = itemsToProcess.Count;
        Console.WriteLine($"*** SAMPLE RUN: Processing only {totalCount} items (max {totalCount}) ***\n");

        // Process companies with concurrency control
        var allResults = new List<Service.ComparisonResult>();
        var semaphore = new SemaphoreSlim(MAX_CONCURRENT_REQUESTS);
        var tasks = new List<Task<List<Service.ComparisonResult>>>();
        var comparisonService = new ComparisonService();
        CancellationToken cancellationToken = CancellationToken.None;

        // Reset counter
        _processedCount = 0;

        foreach (var mapping in itemsToProcess)
        {
            tasks.Add(ProcessCompanyAsync(mapping, jsonFilesDirectory, semaphore, comparisonService, totalCount, cancellationToken));
        }

        var completedResults = await Task.WhenAll(tasks);

        foreach (var resultList in completedResults)
        {
            allResults.AddRange(resultList);
        }

        // Generate CSV report
        var csvPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", "files", "comparison_report_sample.csv"));

        // Ensure directory exists
        var csvDirectory = Path.GetDirectoryName(csvPath);
        if (!string.IsNullOrEmpty(csvDirectory) && !Directory.Exists(csvDirectory))
        {
            Directory.CreateDirectory(csvDirectory);
        }

        comparisonService.GenerateCsvReport(allResults, csvPath);
        Console.WriteLine($"CSV saved to: {csvPath}");

        Console.WriteLine($"\n===========================================");
        Console.WriteLine($"SAMPLE RUN COMPLETE!");
        Console.WriteLine($"===========================================");
        Console.WriteLine($"Total mappings processed: {itemsToProcess.Count} of {validMappings.Count}");
        Console.WriteLine($"Total differences found: {allResults.Count}");
    }

    static async Task<List<Service.ComparisonResult>> ProcessCompanyAsync(
        ApiKeyMapping mapping,
        string jsonFilesDirectory,
        SemaphoreSlim semaphore,
        ComparisonService comparisonService,
        int totalCount,
        CancellationToken cancellationToken)
    {
        await semaphore.WaitAsync();
        try
        {
            var currentCount = Interlocked.Increment(ref _processedCount);
            var companyId = mapping.Id!;
            Console.WriteLine($"[{currentCount}/{totalCount}] Processing company: {companyId}");

            // 1. Fetch data from API
            CompanyV1Model? apiCompany = null;
            string? apiError = null;

            try
            {
                // Add delay to avoid rate limiting
                await Task.Delay(DELAY_BETWEEN_REQUESTS_MS);

                Console.WriteLine($"  → Calling API: {API_BASE_URL}/{companyId}");

                using var request = new HttpRequestMessage(HttpMethod.Get, $"{API_BASE_URL}/{companyId}");

                if (!string.IsNullOrEmpty(mapping.ApiKey))
                {
                    request.Headers.Add("Authorization", $"ApiKey {mapping.ApiKey}");
                }

                using var response = await httpClient.SendAsync(request, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    apiError = $"HTTP {response.StatusCode}: {response.ReasonPhrase}";
                    Console.WriteLine($"  ❌ API error: {apiError}");
                }
                else
                {
                    var apiJson = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    Console.WriteLine($"  → Received response ({apiJson.Length} characters)");

                    try
                    {
                        // Deserialize the wrapper
                        var wrapper = JsonSerializer.Deserialize<CompanyV1ResponseWrapper>(apiJson, JsonOptions);

                        apiCompany = wrapper?.Companies;

                        if (apiCompany != null)
                        {
                            Console.WriteLine($"  ✓ API data fetched successfully");
                        }
                        else
                        {
                            apiError = "API response wrapper was valid but 'companies' property was null";
                            Console.WriteLine($"  ⚠ {apiError}");
                        }
                    }
                    catch (JsonException ex)
                    {
                        apiError = $"JSON deserialization failed: {ex.Message}";
                        Console.WriteLine($"  ❌ {apiError}");

                        // Optional: Log the raw JSON for debugging (first 500 chars)
                        Console.WriteLine($"  Raw JSON preview: {apiJson.Substring(0, Math.Min(500, apiJson.Length))}...");
                    }
                }
            }
            catch (TaskCanceledException)
            {
                apiError = $"Timeout: Request took longer than 30 seconds";
                Console.WriteLine($"  ❌ API timeout: {apiError}");
            }
            catch (HttpRequestException ex)
            {
                apiError = $"HTTP Exception: {ex.Message}";
                Console.WriteLine($"  ❌ API HTTP error: {apiError}");
            }
            catch (Exception ex)
            {
                apiError = $"Exception: {ex.Message}";
                Console.WriteLine($"  ❌ API error: {apiError}");
            }

            CompanyV1Model? localCompany = null;
            string? localError = null;
            var filePath = Path.Combine(jsonFilesDirectory, $"{companyId}.json");
            string localJson = string.Empty;

            try
            {
                localJson = await File.ReadAllTextAsync(filePath);
                localCompany = JsonSerializer.Deserialize<CompanyV1Model>(localJson, JsonOptions);
            }
            catch (JsonException ex)
            {
                localError = $"JSON Exception: {ex.Message}";
                Console.WriteLine($"  ❌ Local file JSON error: {localError}");

                // Debug aid: Log snippet of problematic JSON
                var preview = localJson.Length > 200 ? localJson.Substring(0, 200) + "..." : localJson;
                Console.WriteLine($"  JSON preview: {preview}");
            }
            catch (Exception ex)
            {
                localError = $"Exception: {ex.Message}";
                Console.WriteLine($"  ❌ Local file error: {localError}");
            }

            var differences = comparisonService.CompareTwoCompanies(
                companyId,
                apiCompany,   // V1 = API result
                apiError,
                localCompany, // V2 = Local file
                localError
            );

            if (differences.Count == 0)
            {
                Console.WriteLine($"  ✓ No differences found");
            }
            else
            {
                Console.WriteLine($"  ⚠ Found {differences.Count} differences");
            }

            return differences;
        }
        finally
        {
            semaphore.Release();
        }
    }
}
