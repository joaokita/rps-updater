using System.Text.Json.Serialization;

namespace CompanyComparer.Model;

public class CompanyV1Model
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("_t")]
    public List<string>? Types { get; set; }

    [JsonPropertyName("parentId")]
    public string? ParentId { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("caepf")]
    public string? Caepf { get; set; }

    [JsonPropertyName("federalTaxNumber")]
    public long? FederalTaxNumber { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("phoneNumber")]
    public string? PhoneNumber { get; set; }

    [JsonPropertyName("address")]
    public AddressModel? Address { get; set; }

    [JsonPropertyName("status")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public CompanyStatus Status { get; set; }

    [JsonPropertyName("type")]
    public int Type { get; set; }

    [JsonPropertyName("noTaxIdReason")]
    public string? NoTaxIdReason { get; set; }

    [JsonPropertyName("stateTaxNumber")]
    public string? StateTaxNumber { get; set; }

    [JsonPropertyName("createdOn")]
    public string? CreatedOn { get; set; }

    [JsonPropertyName("modifiedOn")]
    public string? ModifiedOn { get; set; }

    [JsonPropertyName("tradeName")]
    public string? TradeName { get; set; }

    [JsonPropertyName("taxRegime")]
    [JsonConverter(typeof(Converters.IntToStringConverter))]
    public string? TaxRegime { get; set; }

    [JsonPropertyName("specialTaxRegime")]
    [JsonConverter(typeof(Converters.IntToStringConverter))]
    public string? SpecialTaxRegime { get; set; }

    [JsonPropertyName("legalNature")]
    [JsonConverter(typeof(Converters.IntToStringConverter))]
    public string? LegalNature { get; set; }

    [JsonPropertyName("economicActivities")]
    public List<object>? EconomicActivities { get; set; }

    [JsonPropertyName("companyRegistryNumber")]
    [JsonConverter(typeof(Converters.IntToStringConverter))]
    public string? CompanyRegistryNumber { get; set; }

    [JsonPropertyName("regionalTaxNumber")]
    public long RegionalTaxNumber { get; set; }

    [JsonPropertyName("municipalTaxNumber")]
    public string? MunicipalTaxNumber { get; set; }

    [JsonPropertyName("issRate")]
    public decimal IssRate { get; set; }

    [JsonPropertyName("federalTaxDetermination")]
    public string? FederalTaxDetermination { get; set; }

    [JsonPropertyName("municipalTaxDetermination")]
    public string? MunicipalTaxDetermination { get; set; }

    [JsonPropertyName("loginName")]
    public string? LoginName { get; set; }

    [JsonPropertyName("loginPassword")]
    public string? LoginPassword { get; set; }

    [JsonPropertyName("authIssueValue")]
    public string? AuthIssueValue { get; set; }

    [JsonPropertyName("environment")]
    public string? Environment { get; set; }

    [JsonPropertyName("rpsSerialNumber")]
    public string? RpsSerialNumber { get; set; }

    [JsonPropertyName("rpsNumber")]
    public long RpsNumber { get; set; }

    [JsonPropertyName("lastRpsSent")]
    public long LastRpsSent { get; set; }

    [JsonPropertyName("fiscalStatus")]
    public string? FiscalStatus { get; set; }

    [JsonPropertyName("certificate")]
    public CertificateModel? Certificate { get; set; }

    [JsonPropertyName("apiKeys")]
    public List<object>? ApiKeys { get; set; }

    [JsonPropertyName("services")]
    public List<object>? Services { get; set; }
}

public class CompanyV1ResponseWrapper
{
    [JsonPropertyName("companies")]
    public CompanyV1Model? Companies { get; set; }
}

public class AddressModel
{
    [JsonPropertyName("country")]
    public string? Country { get; set; }

    [JsonPropertyName("postalCode")]
    public string? PostalCode { get; set; }

    [JsonPropertyName("street")]
    public string? Street { get; set; }

    [JsonPropertyName("number")]
    public string? Number { get; set; }

    [JsonPropertyName("additionalInformation")]
    public string? AdditionalInformation { get; set; }

    [JsonPropertyName("district")]
    public string? District { get; set; }

    [JsonPropertyName("city")]
    public CityModel? City { get; set; }

    [JsonPropertyName("state")]
    public string? State { get; set; }
}

public class CityModel
{
    [JsonPropertyName("code")]
    public string? Code { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }
}

public class CertificateModel
{
    [JsonPropertyName("thumbprint")]
    public string? Thumbprint { get; set; }

    [JsonPropertyName("modifiedOn")]
    public string? ModifiedOn { get; set; }

    [JsonPropertyName("expiresOn")]
    public string? ExpiresOn { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }
}
