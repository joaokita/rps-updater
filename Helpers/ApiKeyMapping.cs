using System;
using System.Collections.Generic;
using System.Text;

namespace Helpers;


using System.Text.Json.Serialization;

public class ApiKeyMapping
{
    [JsonPropertyName("apikey")]
    public string? ApiKey { get; set; }

    [JsonPropertyName("ParentId")]
    public string? ParentId { get; set; }

    [JsonPropertyName("_id")]
    public string? Id { get; set; }

    [JsonPropertyName("fileName")]
    public string? FileName { get; set; }

    [JsonPropertyName("hasParentId")]
    public bool HasParentId { get; set; }

    [JsonPropertyName("searchError")]
    public string? SearchError { get; set; }

    [JsonPropertyName("searchErrorType")]
    public string? SearchErrorType { get; set; }
}

public class ApiKeyMappingsFile
{
    [JsonPropertyName("mappings")]
    public List<ApiKeyMapping>? Mappings { get; set; }
}
