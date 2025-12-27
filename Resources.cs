using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.Json.Serialization;

namespace Helpers;

public class Resources
{
}
public class CreateCompanyResource
{
    [JsonPropertyName("company")]
    public CompanyResource Company { get; set; }
}

public class CompanyResource
{
    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("stateTaxes")]
    public List<string> StateTaxes { get; set; }

    [JsonPropertyName("municipalTaxes")]
    public List<string> MunicipalTaxes { get; set; }

    [JsonPropertyName("status")]
    public string Status { get; set; }

    [JsonPropertyName("createdOn")]
    public DateTimeOffset CreatedOn { get; set; }

    [JsonPropertyName("modifiedOn")]
    public DateTimeOffset ModifiedOn { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("accountId")]
    public string AccountId { get; set; }

    [JsonPropertyName("tradeName")]
    public string TradeName { get; set; }

    [JsonPropertyName("federalTaxNumber")]
    public long FederalTaxNumber { get; set; }

    [JsonPropertyName("municipalTaxNumber")]
    public string MunicipalTaxNumber { get; set; }

    [JsonPropertyName("taxRegime")]
    public string TaxRegime { get; set; }

    [JsonPropertyName("address")]
    public AddressResource Address { get; set; }
}

public class AddressResource
{
    [JsonPropertyName("state")]
    public string State { get; set; }

    [JsonPropertyName("city")]
    public CityResource City { get; set; }

    [JsonPropertyName("district")]
    public string District { get; set; }

    [JsonPropertyName("additionalInformation")]
    public string AdditionalInformation { get; set; }

    [JsonPropertyName("street")]
    public string Street { get; set; }

    [JsonPropertyName("number")]
    public string Number { get; set; }

    [JsonPropertyName("postalCode")]
    public string PostalCode { get; set; }

    [JsonPropertyName("country")]
    public string Country { get; set; }
}

public class CityResource
{
    [JsonPropertyName("code")]
    public string Code { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }
}
public class MunicipalTaxResource
{
    [JsonPropertyName("municipalTax")]
    public MunicipalTax MunicipalTax { get; set; }
}

public class MunicipalTax
{
    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("companyId")]
    public string CompanyId { get; set; }

    [JsonPropertyName("accountId")]
    public string AccountId { get; set; }

    [JsonPropertyName("status")]
    public string Status { get; set; }

    [JsonPropertyName("city")]
    public City City { get; set; }

    [JsonPropertyName("taxNumber")]
    public string TaxNumber { get; set; }

    [JsonPropertyName("specialTaxRegime")]
    public string SpecialTaxRegime { get; set; }

    [JsonPropertyName("legalNature")]
    public string LegalNature { get; set; }

    [JsonPropertyName("economicActivities")]
    public List<string> EconomicActivities { get; set; } = [];

    [JsonPropertyName("regionalTaxNumber")]
    public long RegionalTaxNumber { get; set; }

    [JsonPropertyName("rpsSerialNumber")]
    public string RpsSerialNumber { get; set; }

    [JsonPropertyName("rpsNumber")]
    public int RpsNumber { get; set; }

    [JsonPropertyName("lastRpsSent")]
    public int LastRpsSent { get; set; }

    [JsonPropertyName("issRate")]
    public decimal IssRate { get; set; }

    [JsonPropertyName("environment")]
    public string Environment { get; set; }

    [JsonPropertyName("fiscalStatus")]
    public string FiscalStatus { get; set; }

    [JsonPropertyName("federalTaxDetermination")]
    public string FederalTaxDetermination { get; set; }

    [JsonPropertyName("municipalTaxDetermination")]
    public string MunicipalTaxDetermination { get; set; }

    [JsonPropertyName("rpsSerialNumbers")]
    public List<string> RpsSerialNumbers { get; set; } = [];
}

public class City
{
    [JsonPropertyName("country")]
    public string Country { get; set; }

    [JsonPropertyName("state")]
    public string State { get; set; }

    [JsonPropertyName("code")]
    public string Code { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }
}
public class CityExtendedResource : CityResource
{
    public string? Country { get; set; }
    public string State { get; set; }
}

public class EconomicActivityResource
{
    public EconomicActivityResource()
    { }

    public EconomicActivityResource(string codigo, EconomicActivityType tipo)
    {
        this.Code = int.Parse(codigo, System.Globalization.CultureInfo.InvariantCulture);
        this.Type = tipo;
    }

    public EconomicActivityType Type { get; set; }
    public int Code { get; set; }
}

public class MainEconomicActivity : EconomicActivityResource
{
    public MainEconomicActivity()
    { }

    public MainEconomicActivity(string code)
        : base(code, EconomicActivityType.Main)
    {
    }
}

public class SecondaryEconomicActivity : EconomicActivityResource
{
    public SecondaryEconomicActivity()
    { }

    public SecondaryEconomicActivity(string code)
        : base(code, EconomicActivityType.Secondary)
    {
    }
}

public class RequestMunicipalTaxDomain
{

    public CityExtendedResource City { get; set; }

    public string? TaxNumber { get; set; }

    public ApiEnvironment Environment { get; set; }

    public SpecialTaxRegime? SpecialTaxRegime { get; set; }

    public string? Email { get; set; }

    public LegalNature? LegalNature { get; set; }
    public IReadOnlyCollection<EconomicActivityResource>? EconomicActivities { get; set; }

    public long? CompanyRegistryNumber { get; set; }

    public long? RegionalTaxNumber { get; set; }

    public decimal? IssRate { get; set; }

    public FederalTaxDeterminationBy? FederalTaxDetermination { get; set; }

    public MunicipalTaxDeterminationBy? MunicipalTaxDetermination { get; set; }

    public string? LoginName { get; set; }

    public string? LoginPassword { get; set; }

    public string? AuthIssueValue { get; set; }

    public string RpsSerialNumber { get; set; }

    public long RpsNumber { get; set; }

    public long LastRpsSent { get; set; }
}


public class CompanyV1
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("tradeName")]
    public string? TradeName { get; set; }

    [JsonPropertyName("federalTaxNumber")]
    public long FederalTaxNumber { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("address")]
    public AddressV1? Address { get; set; }

    [JsonPropertyName("openningDate")]
    public DateTime? OpenningDate { get; set; }

    [JsonPropertyName("createdOn")]
    public DateTime? CreatedOn { get; set; }

    [JsonPropertyName("modifiedOn")]
    public DateTime? ModifiedOn { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("taxRegime")]
    public string? TaxRegime { get; set; }

    [JsonPropertyName("specialTaxRegime")]
    public string? SpecialTaxRegime { get; set; }

    [JsonPropertyName("legalNature")]
    public string? LegalNature { get; set; }

    [JsonPropertyName("environment")]
    public string? Environment { get; set; }

    [JsonPropertyName("fiscalStatus")]
    public string? FiscalStatus { get; set; }

    [JsonPropertyName("companyRegistryNumber")]
    public long CompanyRegistryNumber { get; set; }

    [JsonPropertyName("regionalTaxNumber")]
    public long RegionalTaxNumber { get; set; }

    [JsonPropertyName("municipalTaxNumber")]
    public string? MunicipalTaxNumber { get; set; }

    [JsonPropertyName("rpsSerialNumber")]
    public string? RpsSerialNumber { get; set; }

    [JsonPropertyName("rpsNumber")]
    public int RpsNumber { get; set; }

    [JsonPropertyName("issRate")]
    public decimal IssRate { get; set; }
}

public class AddressV1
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
    public CityV1? City { get; set; }

    [JsonPropertyName("state")]
    public string? State { get; set; }
}

public class CityV1
{
    [JsonPropertyName("code")]
    public string? Code { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }
}

public enum CompanyFiscalStatus
{
    CityNotSupported = -3,
    Pending = -2,
    Inactive = -1,
    None = 0,
    Active = 1
}

public enum Status
{
    Inactive = -1,
    None = 0,
    Active = 1
}

public enum SpecialTaxRegime
{

    Automatico = -1,


    Nenhum = 0,


    MicroempresaMunicipal = 1,


    Estimativa = 2,

    SociedadeDeProfissionais = 3,


    Cooperativa = 4,


    MicroempreendedorIndividual = 5,


    MicroempresarioEmpresaPequenoPorte = 6
}

public enum TaxRegime
{
    Isento = 32,
    MicroempreendedorIndividual = 16,
    SimplesNacionalExcessoSublimite = 12,
    SimplesNacional = 8,
    LucroPresumido = 4,
    LucroReal = 2,
    None = 0
}
public enum MunicipalTaxStatus
{
    Inactive = -1,
    None = 0,
    Active = 1
}

public enum EnvironmentType
{
    None = 0,
    Production = 1,
    Test = 2
}

public enum LegalNature
{
    None = 0,
    EmpresaPublica = 2011,
    SociedadeEconomiaMista = 2038,
    SociedadeAnonimaAberta = 2046,
    SociedadeAnonimaFechada = 2054,
    SociedadeEmpresariaLimitada = 2062,
    SociedadeEmpresariaEmNomeColetivo = 2070,
    SociedadeEmpresariaEmComanditaSimples = 2089,
    SociedadeEmpresariaEmComanditaporAcoes = 2097,
    SociedadeemContaParticipacao = 2127,
    Empresario = 2135,
    Cooperativa = 2143,
    ConsorcioSociedades = 2151,
    GrupoSociedades = 2160,
    SociedadeEstrangeiraNoBrasil = 2178,
    EmpresaBinacionalArgentinoBrasileira = 2194,
    EmpresaDomiciliadaExterior = 2216,
    ClubeFundoInvestimento = 2224,
    SociedadeSimplesPura = 2232,
    SociedadeSimplesLimitada = 2240,
    SociedadeSimplesEmNomeColetivo = 2259,
    SociedadeSimplesEmComanditaSimples = 2267,
    EmpresaBinacional = 2275,
    ConsorcioEmpregadores = 2283,
    ConsorcioSimples = 2291,
    EireliNaturezaEmpresaria = 2305,
    EireliNaturezaSimples = 2313,
    SociedadeUnipessoaldeAdvogados = 2321,
    CooperativaDeConsumo = 2330,
    EmpresaSimplesDeInovacao = 2348,
    InvestidorNaoResidente = 2356,
    ServicoNotarial = 3034,
    FundacaoPrivada = 3069,
    ServicoSocialAutonomo = 3077,
    CondominioEdilicio = 3085,
    ComissaoConciliacaoPrevia = 3107,
    EntidadeMediacaoArbitragem = 3115,
    PartidoPolitico = 3123,
    EntidadeSindical = 3131,
    EstabelecimentoBrasilFundacaoAssociacaoEstrangeiras = 3204,
    FundacaoAssociacaoDomiciliadaExterior = 3212,
    OrganizacaoReligiosa = 3220,
    ComunidadeIndigena = 3239,
    FundoPrivado = 3247,
    OrgaoDirecaoNacionalPartidoPolitico = 3255,
    OrgaoDirecaoRegionalPartidoPolitico = 3263,
    OrgaoDirecaoLocalPartidoPolitico = 3271,
    ComiteFinanceiroDePartidoPolitico = 3280,
    FrentePlebiscitariaOuReferendaria = 3298,
    OrganizacaoSocial = 3301,
    DemaisCondominios = 3310,
    PlanoBeneficiosPrevidenciaComplementarFechada = 3328,
    AssociacaoPrivada = 3999,
    EmpresaIndividualImobiliaria = 4014,
    SeguradoEspecial = 4022,
    ContribuinteIndividual = 4081,
    CandidatoCargoPoliticoEletivo = 4090,
    Leiloeiro = 4111,
    ProdutorRural = 4120,
    OrganizacaoInternacional = 5010,
    RepresentacaoDiplomaticaEstrangeira = 5029,
    OutrasInstituicoesExtraterritoriais = 5037
}
public enum ApiEnvironment
{
    Development = 0,
    Production = 1,
    Staging = 2
}

public enum MunicipalTaxFiscalStatus
{
    CityNotSupported = -3,
    Pending = -2,
    Inactive = -1,
    None = 0,
    Active = 1
}

public enum FederalTaxDeterminationBy
{
    NotInformed = 0,
    Default = 2,
    SimplesNacional = 4
}

public enum MunicipalTaxDeterminationBy
{
    NotInformed = 0,
    Default = 2,
    SimplesNacional = 4
}

public enum EconomicActivityType
{
    None = 0,
    Main = 1,
    Secondary = 2
}