namespace CompanyComparer.Model;

/// <summary>
///     Regimes de Tributação
/// </summary>
[Flags]
public enum TaxRegime
{
    /// <summary>
    ///     Nenhum
    /// </summary>
    None = 0,

    /// <summary>
    ///     Lucro Real
    /// </summary>
    LucroReal = 2,

    /// <summary>
    ///     Lucro Presumido
    /// </summary>
    LucroPresumido = 4,

    /// <summary>
    ///     Simples Nacional
    /// </summary>
    SimplesNacional = 8,

    /// <summary>
    ///     Simples Nacional Sublimite Excedido
    /// </summary>
    SimplesNacionalExcessoSublimite = 12,

    /// <summary>
    ///     Microempreendedor Individual
    /// </summary>
    MicroempreendedorIndividual = 16,

    /// <summary>
    ///     Isento
    /// </summary>
    Isento = 32
}

/// <summary>
///     Status da Empresa
/// </summary>
public enum CompanyStatus
{
    /// <summary>
    ///     Inativa
    /// </summary>
    Inactive = -1,

    /// <summary>
    ///     Nenhum
    /// </summary>
    None = 0,

    /// <summary>
    /// Ativa
    /// </summary>
    Active = 1
}

/// <summary>
///     Regime especial de tributação
/// </summary>
public enum SpecialTaxRegime
{
    /// <summary>
    ///     Automático
    /// </summary>
    Automatico = -1,

    /// <summary>
    ///     Nenhum
    /// </summary>
    Nenhum = 0,

    /// <summary>
    ///     Microempresa Municipal
    /// </summary>
    MicroempresaMunicipal = 1,

    /// <summary>
    ///     Estimativa
    /// </summary>
    Estimativa = 2,

    /// <summary>
    ///     Sociedade de Profissionais
    /// </summary>
    SociedadeDeProfissionais = 3,

    /// <summary>
    ///     Cooperativa
    /// </summary>
    Cooperativa = 4,

    /// <summary>
    ///     MicroempreendedorIndividual
    /// </summary>
    MicroempreendedorIndividual = 5,

    /// <summary>
    ///     Microempresario e Empresa de Pequeno Porte
    /// </summary>
    MicroempresarioEmpresaPequenoPorte = 6
}

/// <summary>
///     Status do certificado
/// </summary>
public enum CertificateStatus
{
    /// <summary>
    ///     Inativo
    /// </summary>
    Inactive = -3,

    /// <summary>
    ///     Vencido
    /// </summary>
    Overdue = -2,

    /// <summary>
    ///     Pendente
    /// </summary>
    Pending = -1,

    /// <summary>
    ///     Nenhum
    /// </summary>
    None = 0,

    /// <summary>
    ///     Ativo
    /// </summary>
    Active = 1
}

/// <summary>
/// Ambiente da Inscrição Municipal
/// </summary>
public enum EnvironmentType
{
    None = 0,

    /// <summary>
    ///     1 - Produção
    /// </summary>
    Production = 1,

    /// <summary>
    ///     2 - Homologação (testes)
    /// </summary>
    Test = 2
}

/// <summary>
/// Natureza Legal da empresa
/// </summary>
public enum LegalNature
{
    /// <summary>
    /// Nenhum definido
    /// </summary>
    None = 0,

    /// <summary>
    /// 201-1 Empresa Pública
    /// </summary>
    EmpresaPublica = 2011,

    /// <summary>
    /// 203-8 Sociedade de Economia Mista
    /// </summary>
    SociedadeEconomiaMista = 2038,

    /// <summary>
    /// 204 -6 Sociedade Anônima Aberta
    /// </summary>
    SociedadeAnonimaAberta = 2046,

    /// <summary>
    /// 205-4 Sociedade Anônima Fechada
    /// </summary>
    SociedadeAnonimaFechada = 2054,

    /// <summary>
    /// 206-2 Sociedade Empresária Limitada
    /// </summary>
    SociedadeEmpresariaLimitada = 2062,

    /// <summary>
    /// 207-0 Sociedade Empresária em Nome Coletivo
    /// </summary>
    SociedadeEmpresariaEmNomeColetivo = 2070,

    /// <summary>
    /// 208-9 Sociedade Empresária em Comandita Simples
    /// </summary>
    SociedadeEmpresariaEmComanditaSimples = 2089,

    /// <summary>
    /// 209-7 Sociedade Empresária em Comandita por Ações
    /// </summary>
    SociedadeEmpresariaEmComanditaporAcoes = 2097,

    /// <summary>
    /// 212-7 Sociedade em Conta de Participação
    /// </summary>
    SociedadeemContaParticipacao = 2127,

    /// <summary>
    /// 213-5 Empresário (Individual)
    /// </summary>
    Empresario = 2135,

    /// <summary>
    /// 214-3 Cooperativa
    /// </summary>
    Cooperativa = 2143,

    /// <summary>
    /// 215-1 Consórcio de Sociedades
    /// </summary>
    ConsorcioSociedades = 2151,

    /// <summary>
    /// 216-0 Grupo de Sociedades
    /// </summary>
    GrupoSociedades = 2160,

    /// <summary>
    /// 217-8 Estabelecimento, no Brasil, de Sociedade Estrangeira
    /// </summary>
    SociedadeEstrangeiraNoBrasil = 2178,

    /// <summary>
    /// 219-4 Estabelecimento, no Brasil, de Empresa Binacional Argentino-Brasileira
    /// </summary>
    EmpresaBinacionalArgentinoBrasileira = 2194,

    /// <summary>
    /// 221-6 Empresa Domiciliada no Exterior
    /// </summary>
    EmpresaDomiciliadaExterior = 2216,

    /// <summary>
    /// 222-4 Clube/Fundo de Investimento
    /// </summary>
    ClubeFundoInvestimento = 2224,

    /// <summary>
    /// 223-2 Sociedade Simples Pura
    /// </summary>
    SociedadeSimplesPura = 2232,

    /// <summary>
    /// 224-0 Sociedade Simples Limitada
    /// </summary>
    SociedadeSimplesLimitada = 2240,

    /// <summary>
    /// 225-9 Sociedade Simples em Nome Coletivo
    /// </summary>
    SociedadeSimplesEmNomeColetivo = 2259,

    /// <summary>
    /// 226-7 Sociedade Simples em Comandita Simples
    /// </summary>
    SociedadeSimplesEmComanditaSimples = 2267,

    /// <summary>
    /// 227-5 Empresa Binacional
    /// </summary>
    EmpresaBinacional = 2275,

    /// <summary>
    /// 228-3 Consórcio de Empregadores
    /// </summary>
    ConsorcioEmpregadores = 2283,

    /// <summary>
    /// 229-1 Consórcio Simples
    /// </summary>
    ConsorcioSimples = 2291,

    /// <summary>
    /// 230-5 Empresa Individual de Responsabilidade Limitada (de Natureza Empresária)
    /// </summary>
    EireliNaturezaEmpresaria = 2305,

    /// <summary>
    /// 231-3 Empresa Individual de Responsabilidade Limitada (de Natureza Simples)
    /// </summary>
    EireliNaturezaSimples = 2313,

    /// <summary>
    /// 232-1 Sociedade Unipessoal de Advogados
    /// </summary>
    SociedadeUnipessoaldeAdvogados = 2321,

    /// <summary>
    /// 233-0 Cooperativas de Consumo
    /// </summary>
    CooperativaDeConsumo = 2330,

    /// <summary>
    /// 234-8 Empresa Simples de Inovação - Inova Simples
    /// </summary>
    EmpresaSimplesDeInovacao = 2348,

    /// <summary>
    /// 235-6 Investidor Não Residente
    /// </summary>
    InvestidorNaoResidente = 2356,

    /// <summary>
    /// 303-4 Serviço Notarial e Registral (Cartório)
    /// </summary>
    ServicoNotarial = 3034,

    /// <summary>
    /// 306-9 Fundação Privada
    /// </summary>
    FundacaoPrivada = 3069,

    /// <summary>
    /// 307-7 Serviço Social Autônomo
    /// </summary>
    ServicoSocialAutonomo = 3077,

    /// <summary>
    /// 308-5 Condomínio Edilício
    /// </summary>
    CondominioEdilicio = 3085,

    /// <summary>
    /// 310-7 Comissão de Conciliação Prévia
    /// </summary>
    ComissaoConciliacaoPrevia = 3107,

    /// <summary>
    /// 311-5 Entidade de Mediação e Arbitragem
    /// </summary>
    EntidadeMediacaoArbitragem = 3115,

    /// <summary>
    /// 312-3 Partido Político
    /// </summary>
    PartidoPolitico = 3123,

    /// <summary>
    /// 313-1 Entidade Sindical
    /// </summary>
    EntidadeSindical = 3131,

    /// <summary>
    /// 320-4 Estabelecimento, no Brasil, de Fundação ou Associação Estrangeiras
    /// </summary>
    EstabelecimentoBrasilFundacaoAssociacaoEstrangeiras = 3204,

    /// <summary>
    /// 321-2 Fundação ou Associação Domiciliada no Exterior
    /// </summary>
    FundacaoAssociacaoDomiciliadaExterior = 3212,

    /// <summary>
    /// 322-0 Organização Religiosa
    /// </summary>
    OrganizacaoReligiosa = 3220,

    /// <summary>
    /// 323-9 Comunidade Indígena
    /// </summary>
    ComunidadeIndigena = 3239,

    /// <summary>
    /// 324-7 Fundo Privado
    /// </summary>
    FundoPrivado = 3247,

    /// <summary>
    /// 325-5 Órgão de Direção Nacional de Partido Político
    /// </summary>
    OrgaoDirecaoNacionalPartidoPolitico = 3255,

    /// <summary>
    /// 326-3 Órgão de Direção Regional de Partido Político
    /// </summary>
    OrgaoDirecaoRegionalPartidoPolitico = 3263,

    /// <summary>
    /// 327-1 Órgão de Direção Local de Partido Político
    /// </summary>
    OrgaoDirecaoLocalPartidoPolitico = 3271,

    /// <summary>
    /// 328-0 Comitê Financeiro de Partido Político
    /// </summary>
    ComiteFinanceiroDePartidoPolitico = 3280,

    /// <summary>
    /// 329-8 Frente Plebiscitária ou Referendária
    /// </summary>
    FrentePlebiscitariaOuReferendaria = 3298,

    /// <summary>
    /// 330-1 Organização Social (OS)
    /// </summary>
    OrganizacaoSocial = 3301,

    /// <summary>
    /// 331-0 Demais Condomínios
    /// </summary>
    DemaisCondominios = 3310,

    /// <summary>
    /// 332-8 Plano de Benefícios de Previdência Complementar Fechada
    /// </summary>
    PlanoBeneficiosPrevidenciaComplementarFechada = 3328,

    /// <summary>
    /// 399-9 Associação Privada
    /// </summary>
    AssociacaoPrivada = 3999,

    /// <summary>
    /// 01-4 Empresa Individual Imobiliária
    /// </summary>
    EmpresaIndividualImobiliaria = 4014,

    /// <summary>
    /// 402-2 Segurado Especial
    /// </summary>
    SeguradoEspecial = 4022,

    /// <summary>
    /// 408-1 Contribuinte individual
    /// </summary>
    ContribuinteIndividual = 4081,

    /// <summary>
    /// 409-0 Candidato a Cargo Político Eletivo
    /// </summary>
    CandidatoCargoPoliticoEletivo = 4090,

    /// <summary>
    /// 411-1 Leiloeiro
    /// </summary>
    Leiloeiro = 4111,

    /// <summary>
    /// 412-0 Produtor Rural (Pessoa Física)
    /// </summary>
    ProdutorRural = 4120,

    /// <summary>
    /// 501-0 Organização Internacional
    /// </summary>
    OrganizacaoInternacional = 5010,

    /// <summary>
    /// 502-9 Representação Diplomática Estrangeira
    /// </summary>
    RepresentacaoDiplomaticaEstrangeira = 5029,

    /// <summary>
    /// 503-7 Outras Instituições Extraterritoriais
    /// </summary>
    OutrasInstituicoesExtraterritoriais = 5037
}

/// <summary>
/// Status da Prefeitura da Inscrição Municipal Cadastrada
/// </summary>
public enum MunicipalTaxFiscalStatus
{
    /// <summary>
    /// Cidade não suportada
    /// </summary>
    CityNotSupported = -3,

    ///<summary>
    /// Ambiente em desenvolvimento
    /// </summary>
    Pending = -2,

    ///<summary>
    ///Inativa
    /// </summary>
    Inactive = -1,

    /// <summary>
    /// Não definida
    /// </summary>
    None = 0,

    /// <summary>
    /// Ativa
    /// </summary>
    Active = 1
}

#pragma warning disable CA1027 // Mark enums with FlagsAttribute
/// <summary>
/// Determinação de impostos no âmbito federal
/// </summary>
public enum FederalTaxDeterminationBy
{
    /// <summary>
    /// Determinação não informada
    /// </summary>
    NotInformed = 0,

    /// <summary>
    /// Padrão Nacional
    /// </summary>
    Default = 2,

    /// <summary>
    /// Definida pelo regime do Simples Nacional
    /// </summary>
    SimplesNacional = 4
}

/// <summary>
/// Determinação de impostos no âmbito municipal
/// </summary>
public enum MunicipalTaxDeterminationBy
{
    /// <summary>
    /// Determinação não informada
    /// </summary>
    NotInformed = 0,

    /// <summary>
    /// Determinação aderente à legislação Nacional
    /// </summary>
    Default = 2,

    /// <summary>
    /// Determinação aderente ao regime do Simples Nacional
    /// </summary>
    SimplesNacional = 4
}
#pragma warning restore CA1027 // Mark enums with FlagsAttribute

/// <summary>
/// Tipo de atividade econômic
/// </summary>
public enum EconomicActivityType
{
    /// <summary>
    /// Nenhuma
    /// </summary>
    None = 0,

    /// <summary>
    /// Principal
    /// </summary>
    Main = 1,

    /// <summary>
    /// Secundária
    /// </summary>
    Secondary = 2
}
