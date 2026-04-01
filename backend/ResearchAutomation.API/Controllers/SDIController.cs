using Microsoft.AspNetCore.Mvc;
using ResearchAutomation.API.Models.DTOs.Common;
using ResearchAutomation.API.Models.DTOs.SDI;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;

namespace ResearchAutomation.API.Controllers;

/// <summary>
/// Controller for SDI Components analysis operations
/// Based on López-Noguera (2025) methodology
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SDIController : ControllerBase
{
    private readonly ILogger<SDIController> _logger;
    private readonly string _databasePath;

    // SDI Component column names in the database
    // Using _calc columns which contain the properly calculated dependency indices
    private static readonly Dictionary<string, string> ComponentColumns = new()
    {
        // MAIN DIMENSIONS (calculated indices)
        { "CD", "CD_calc" },      // Commercial Dependency (calculated)
        { "FD", "FD_calc" },      // Financial Dependency (calculated)
        { "PD", "PD_calc" },      // Productive Dependency (calculated)
        { "TD", "TD_calc" },      // Technological Dependency (calculated)
        { "ND", "ND_calc" },      // Network Dependency (calculated)
        { "DD", "DD_calc" },      // Distributive Dependency (calculated)

        // ADJUSTED INDICES
        { "FD_adj_v2", "FD_adj_v2" },  // FD Adjusted v2.0 (with Currency Hierarchy)
        { "DD_adj_v2", "DD_adj_v2" },  // DD Adjusted v2.0 (with Social Reproduction)
        { "SDI", "SDI" },         // Integrated SDI v1.5 (legacy)
        { "SDI_v2.0", "SDI_v2.0" },  // Integrated SDI v2.0 (PCA-based, normalized 0-1)

        // COMMERCIAL DEPENDENCY (CD) SUB-COMPONENTS
        { "CD_Share_Primary_norm", "Share_Primary_norm" },  // Share of primary exports (normalized)
        { "CD_Share_High_norm", "Share_High_norm" },  // Share of high-tech exports (normalized)
        { "CD_VAX_IN", "VAX_IN" },  // Foreign value added in exports
        { "CD_VAX_IN_norm", "VAX_IN_norm" },  // Foreign VA in exports (normalized)
        { "CD_DFD_FVA", "DFD_FVA" },  // Domestic final demand foreign VA
        { "CD_DFD_FVA_norm", "DFD_FVA_norm" },  // DFD foreign VA (normalized)
        { "CD_Share_Prim", "Share_Prim" },  // Share primary (raw)
        { "CD_Share_BRes", "Share_BRes" },  // Share basic resources
        { "CD_Share_Low", "Share_Low" },  // Share low-tech
        { "CD_Share_MedHigh", "Share_MedHigh" },  // Share medium-high tech
        { "CD_Share_High", "Share_High" },  // Share high-tech (raw)

        // FINANCIAL DEPENDENCY (FD) SUB-COMPONENTS
        { "FD_comp1", "FD_comp1" },  // FD Component 1: Capital Liabilities Structure
        { "FD_comp1_norm", "FD_comp1_norm" },  // FD comp1 normalized
        { "FD_comp2", "FD_comp2" },  // FD Component 2: Exchange Rate Volatility
        { "FD_comp2_norm", "FD_comp2_norm" },  // FD comp2 normalized
        { "FD_comp3", "FD_comp3" },  // FD Component 3: Capital Import Dependency
        { "FD_comp3_norm", "FD_comp3_norm" },  // FD comp3 normalized
        { "FD_FDI_ratio", "FDI_ratio" },  // FDI liabilities / Total liabilities
        { "FD_FDI_ratio_norm", "FDI_ratio_norm" },  // FDI ratio normalized
        { "FD_Portfolio_ratio", "Portfolio_ratio" },  // Portfolio equity / Total liabilities
        { "FD_Portfolio_ratio_norm", "Portfolio_ratio_norm" },  // Portfolio ratio normalized
        { "FD_Debt_ratio", "Debt_ratio" },  // Debt / Total liabilities
        { "FD_Debt_ratio_norm", "Debt_ratio_norm" },  // Debt ratio normalized
        { "FD_Capital_Imports", "Capital_Imports" },  // Capital imports dependency
        { "FD_Capital_Imports_norm", "Capital_Imports_norm" },  // Capital imports normalized
        { "FD_XR_volatility", "XR_volatility" },  // Exchange rate volatility
        { "FD_XR_CV", "XR_CV" },  // Exchange rate coefficient of variation

        // PRODUCTIVE DEPENDENCY (PD) SUB-COMPONENTS
        { "PD_PROD", "PROD" },  // Labor productivity (raw)
        { "PD_PROD_norm", "PROD_norm" },  // Labor productivity (normalized)
        { "PD_WS", "WS" },  // Wage share (raw)
        { "PD_WS_norm", "WS_norm" },  // Wage share (normalized)
        { "PD_WS_norm_PD", "WS_norm_PD" },  // Wage share normalized for PD
        { "PD_GFK", "GFK" },  // Gross fixed capital formation (raw)
        { "PD_GFK_norm", "GFK_norm" },  // GFK normalized
        { "PD_GFK_ratio", "GFK_ratio" },  // GFK ratio
        { "PD_GFK_ratio_norm", "GFK_ratio_norm" },  // GFK ratio normalized

        // TECHNOLOGICAL DEPENDENCY (TD) SUB-COMPONENTS
        { "TD_tech_sectoral_bias_raw", "tech_sectoral_bias_raw" },  // Technological sectoral bias
        { "TD_tech_sectoral_bias_norm", "tech_sectoral_bias_norm" },  // Tech bias normalized
        { "TD_GVC_Backward_Index", "GVC_Backward_Index" },  // GVC backward participation
        { "TD_GVC_Backward_Index_norm", "GVC_Backward_Index_norm" },  // GVC backward normalized
        { "TD_DFD_FVA", "DFD_FVA" },  // Domestic final demand foreign VA (shared with CD)
        { "TD_DFD_FVA_norm", "DFD_FVA_norm" },  // DFD FVA normalized
        { "TD_VAX_IN", "VAX_IN" },  // Foreign VA in exports (shared with CD)
        { "TD_VAX_IN_norm", "VAX_IN_norm" },  // VAX IN normalized

        // NETWORK DEPENDENCY (ND) SUB-COMPONENTS
        { "ND_network_asymmetry_raw", "network_asymmetry_raw" },  // Network asymmetry
        { "ND_network_asymmetry_norm", "network_asymmetry_norm" },  // Network asymmetry normalized
        { "ND_betweenness", "betweenness" },  // Betweenness centrality
        { "ND_betweenness_norm", "betweenness_norm" },  // Betweenness normalized
        { "ND_degree_out", "degree_out" },  // Out-degree centrality
        { "ND_degree_in", "degree_in" },  // In-degree centrality
        { "ND_weighted_out", "weighted_out" },  // Weighted out-degree
        { "ND_weighted_in", "weighted_in" },  // Weighted in-degree
        { "ND_Degree_Asymmetry", "Degree_Asymmetry" },  // Degree asymmetry

        // DISTRIBUTIVE DEPENDENCY (DD) SUB-COMPONENTS
        { "DD_surplus_extraction_raw", "surplus_extraction_raw" },  // Surplus extraction
        { "DD_surplus_extraction_norm", "surplus_extraction_norm" },  // Surplus extraction normalized
        { "DD_surplus_extraction", "surplus_extraction" },  // Surplus extraction (alternative)
        { "DD_WS_norm_DD", "WS_norm_DD" },  // Wage share normalized for DD
        { "DD_FFD_DVA", "FFD_DVA" },  // Foreign final demand domestic VA
        { "DD_FFD_DVA_norm", "FFD_DVA_norm" },  // FFD DVA normalized
        { "DD_FFD_DVA_ratio", "FFD_DVA_ratio" },  // FFD DVA ratio
        { "DD_FFD_DVA_ratio_norm", "FFD_DVA_ratio_norm" },  // FFD DVA ratio normalized

        // CURRENCY HIERARCHY (CH) - modulates Financial Dependency
        { "CH_index", "CH_index" },  // Aggregate Currency Hierarchy Index
        { "CH_fc_debt_inverted", "CH_fc_debt_inverted" },  // FC debt (inverted, higher = better)
        { "CH_fc_debt_ratio", "CH_fc_debt_ratio" },  // Foreign currency debt ratio
        { "CH_sdr_weight", "CH_sdr_weight" },  // Weight in IMF SDR basket
        { "CH_swap_access", "CH_swap_access" },  // Access to Fed swap lines
        { "CH_fx_reserves", "CH_fx_reserves" },  // FX reserves as % of GDP

        // SOCIAL REPRODUCTION (ESR) - modulates Distributive Dependency
        { "ESR_v2", "ESR_v2" },  // Aggregate Social Reproduction Index v2
        { "ESR_life_exp", "ESR_life_exp" },  // Life expectancy (years)
        { "ESR_life_exp_norm", "ESR_life_exp_norm" },  // Life expectancy (normalized)
        { "ESR_education_norm", "ESR_education_norm" },  // Expected years of schooling (normalized)
        { "ESR_flfp_norm", "ESR_flfp_norm" },  // Female labor force participation (normalized)
        { "ESR_mmr_norm", "ESR_mmr_norm" },  // Maternal mortality ratio (normalized, inverted)
        { "ESR_food_norm", "ESR_food_norm" }  // Food sovereignty (normalized)
    };

    // Region mappings
    private static readonly HashSet<string> LatamCountries = new()
    {
        "ARG", "BOL", "BRA", "CHL", "COL", "CRI", "DOM", "ECU", "SLV", "GTM",
        "HND", "MEX", "NIC", "PRY", "PER", "URY", "VEN"
    };

    private static readonly HashSet<string> AsiaCountries = new()
    {
        "CHN", "IND", "THA", "MYS", "KOR", "IDN", "PHL", "VNM", "BGD"
    };

    private static readonly HashSet<string> DevelopedCountries = new()
    {
        "USA", "CAN", "GBR", "DEU", "FRA", "ITA", "ESP", "AUS", "JPN", "NZL",
        "NOR", "SWE", "DNK", "FIN", "AUT", "BEL", "NLD", "CHE", "IRL"
    };

    private static readonly HashSet<string> EmergingCountries = new()
    {
        "BRA", "RUS", "IND", "CHN", "ZAF", "MEX", "TUR", "IDN", "POL", "THA"
    };

    public SDIController(
        ILogger<SDIController> logger,
        IConfiguration configuration)
    {
        _logger = logger;

        // Get database path from configuration or use default (V10 with SRO integration)
        _databasePath = configuration["DataSources:Primary"]
            ?? configuration["DatabasePath"]
            ?? Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "data", "processed", "MACRODATABASE_V10", "MACRODATABASE_V10_with_SRO.csv");

        _logger.LogInformation("SDI Controller initialized with database: {Path}", _databasePath);
    }

    /// <summary>
    /// Get SDI components data via GET request with query parameters
    /// </summary>
    /// <param name="year">Year to query (default: 2023)</param>
    /// <param name="region">Region filter (default: "all")</param>
    /// <returns>SDI components data by country</returns>
    [HttpGet("components")]
    [ProducesResponseType(typeof(SDIComponentsResponse), 200)]
    public async Task<ActionResult<SDIComponentsResponse>> GetSDIComponentsQuery(
        [FromQuery] int year = 2023,
        [FromQuery] string region = "all")
    {
        var request = new SDIComponentsRequest
        {
            Year = year,
            Region = region,
            Components = new List<string> { "CD", "FD", "PD", "TD", "ND", "DD" },
            IncludeSDI = true
        };
        return await GetSDIComponentsPost(request);
    }

    /// <summary>
    /// Get SDI components data for specified year, countries, and components
    /// </summary>
    /// <param name="request">SDI components request parameters</param>
    /// <returns>SDI components data by country with statistics</returns>
    /// <response code="200">SDI components data retrieved successfully</response>
    /// <response code="400">Invalid request parameters</response>
    /// <response code="404">Database file not found</response>
    /// <response code="500">Internal server error</response>
    [HttpPost("components")]
    [ProducesResponseType(typeof(SDIComponentsResponse), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    [ProducesResponseType(typeof(ErrorResponse), 404)]
    [ProducesResponseType(typeof(ErrorResponse), 500)]
    public async Task<ActionResult<SDIComponentsResponse>> GetSDIComponentsPost(
        [FromBody] SDIComponentsRequest request)
    {
        try
        {
            _logger.LogInformation(
                "Getting SDI components for year {Year}, region {Region}, countries: {Countries}",
                request.Year, request.Region, request.Countries?.Count ?? 0);

            // Validate year range (new database is 1995-2023)
            if (request.Year < 1995 || request.Year > 2023)
            {
                return BadRequest(new ErrorResponse(
                    "InvalidYear",
                    "Year must be between 1995 and 2023 for SDI components data",
                    "Please select a year within the available range"
                ));
            }

            // Check if database file exists
            if (!System.IO.File.Exists(_databasePath))
            {
                _logger.LogError("Database file not found at: {Path}", _databasePath);
                return NotFound(new ErrorResponse(
                    "DatabaseNotFound",
                    $"Database file not found at: {_databasePath}",
                    "Please ensure the database file is properly configured"
                ));
            }

            // Determine which components to retrieve
            var componentsToRetrieve = request.Components?.Count > 0
                ? request.Components
                : new List<string> { "CD", "FD", "PD", "TD", "ND", "DD" };

            if (request.IncludeSDI)
            {
                if (!componentsToRetrieve.Contains("SDI"))
                {
                    componentsToRetrieve.Add("SDI");
                }
                if (!componentsToRetrieve.Contains("SDI_v2.0"))
                {
                    componentsToRetrieve.Add("SDI_v2.0");
                }
            }

            // Read CSV and extract SDI components
            var countriesData = new List<CountrySDIComponents>();
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                MissingFieldFound = null,
                BadDataFound = null
            };

            using (var reader = new StreamReader(_databasePath))
            using (var csv = new CsvReader(reader, config))
            {
                await csv.ReadAsync();
                csv.ReadHeader();

                while (await csv.ReadAsync())
                {
                    try
                    {
                        var iso3 = csv.GetField<string>("iso3")?.Trim();
                        var year = csv.GetField<int>("year");
                        var countryName = csv.GetField<string>("pais")?.Trim();

                        // Filter by year
                        if (year != request.Year)
                            continue;

                        // Filter by country if specified
                        if (request.Countries?.Count > 0 && !request.Countries.Contains(iso3))
                            continue;

                        // Filter by region
                        if (!FilterByRegion(iso3, request.Region))
                            continue;

                        var countryData = new CountrySDIComponents
                        {
                            ISO3 = iso3 ?? string.Empty,
                            CountryName = countryName ?? string.Empty,
                            Year = year
                        };

                        // Read each requested component
                        foreach (var component in componentsToRetrieve)
                        {
                            if (ComponentColumns.TryGetValue(component, out var columnName))
                            {
                                // Handle "NA" strings gracefully
                                var fieldValue = csv.GetField<string>(columnName);
                                double? value = null;

                                if (!string.IsNullOrEmpty(fieldValue) &&
                                    fieldValue != "NA" &&
                                    double.TryParse(fieldValue, NumberStyles.Any, CultureInfo.InvariantCulture, out double parsedValue))
                                {
                                    value = parsedValue;
                                }

                                switch (component)
                                {
                                    // Main dimensions
                                    case "CD": countryData.CD = value; break;
                                    case "FD": countryData.FD = value; break;
                                    case "PD": countryData.PD = value; break;
                                    case "TD": countryData.TD = value; break;
                                    case "ND": countryData.ND = value; break;
                                    case "DD": countryData.DD = value; break;
                                    case "FD_adj_v2": countryData.FD_adj_v2 = value; break;
                                    case "DD_adj_v2": countryData.DD_adj_v2 = value; break;
                                    case "SDI": countryData.SDI = value; break;
                                    case "SDI_v2.0": countryData.SDI_v2_0 = value; break;

                                    // CD sub-components
                                    case "CD_Share_Primary_norm": countryData.CD_Share_Primary_norm = value; break;
                                    case "CD_Share_High_norm": countryData.CD_Share_High_norm = value; break;
                                    case "CD_VAX_IN": countryData.CD_VAX_IN = value; break;
                                    case "CD_VAX_IN_norm": countryData.CD_VAX_IN_norm = value; break;
                                    case "CD_DFD_FVA": countryData.CD_DFD_FVA = value; break;
                                    case "CD_DFD_FVA_norm": countryData.CD_DFD_FVA_norm = value; break;
                                    case "CD_Share_Prim": countryData.CD_Share_Prim = value; break;
                                    case "CD_Share_BRes": countryData.CD_Share_BRes = value; break;
                                    case "CD_Share_Low": countryData.CD_Share_Low = value; break;
                                    case "CD_Share_MedHigh": countryData.CD_Share_MedHigh = value; break;
                                    case "CD_Share_High": countryData.CD_Share_High = value; break;

                                    // FD sub-components
                                    case "FD_comp1": countryData.FD_comp1 = value; break;
                                    case "FD_comp1_norm": countryData.FD_comp1_norm = value; break;
                                    case "FD_comp2": countryData.FD_comp2 = value; break;
                                    case "FD_comp2_norm": countryData.FD_comp2_norm = value; break;
                                    case "FD_comp3": countryData.FD_comp3 = value; break;
                                    case "FD_comp3_norm": countryData.FD_comp3_norm = value; break;
                                    case "FD_FDI_ratio": countryData.FD_FDI_ratio = value; break;
                                    case "FD_FDI_ratio_norm": countryData.FD_FDI_ratio_norm = value; break;
                                    case "FD_Portfolio_ratio": countryData.FD_Portfolio_ratio = value; break;
                                    case "FD_Portfolio_ratio_norm": countryData.FD_Portfolio_ratio_norm = value; break;
                                    case "FD_Debt_ratio": countryData.FD_Debt_ratio = value; break;
                                    case "FD_Debt_ratio_norm": countryData.FD_Debt_ratio_norm = value; break;
                                    case "FD_Capital_Imports": countryData.FD_Capital_Imports = value; break;
                                    case "FD_Capital_Imports_norm": countryData.FD_Capital_Imports_norm = value; break;
                                    case "FD_XR_volatility": countryData.FD_XR_volatility = value; break;
                                    case "FD_XR_CV": countryData.FD_XR_CV = value; break;

                                    // PD sub-components
                                    case "PD_PROD": countryData.PD_PROD = value; break;
                                    case "PD_PROD_norm": countryData.PD_PROD_norm = value; break;
                                    case "PD_WS": countryData.PD_WS = value; break;
                                    case "PD_WS_norm": countryData.PD_WS_norm = value; break;
                                    case "PD_WS_norm_PD": countryData.PD_WS_norm_PD = value; break;
                                    case "PD_GFK": countryData.PD_GFK = value; break;
                                    case "PD_GFK_norm": countryData.PD_GFK_norm = value; break;
                                    case "PD_GFK_ratio": countryData.PD_GFK_ratio = value; break;
                                    case "PD_GFK_ratio_norm": countryData.PD_GFK_ratio_norm = value; break;

                                    // TD sub-components
                                    case "TD_tech_sectoral_bias_raw": countryData.TD_tech_sectoral_bias_raw = value; break;
                                    case "TD_tech_sectoral_bias_norm": countryData.TD_tech_sectoral_bias_norm = value; break;
                                    case "TD_GVC_Backward_Index": countryData.TD_GVC_Backward_Index = value; break;
                                    case "TD_GVC_Backward_Index_norm": countryData.TD_GVC_Backward_Index_norm = value; break;
                                    case "TD_DFD_FVA": countryData.TD_DFD_FVA = value; break;
                                    case "TD_DFD_FVA_norm": countryData.TD_DFD_FVA_norm = value; break;
                                    case "TD_VAX_IN": countryData.TD_VAX_IN = value; break;
                                    case "TD_VAX_IN_norm": countryData.TD_VAX_IN_norm = value; break;

                                    // ND sub-components
                                    case "ND_network_asymmetry_raw": countryData.ND_network_asymmetry_raw = value; break;
                                    case "ND_network_asymmetry_norm": countryData.ND_network_asymmetry_norm = value; break;
                                    case "ND_betweenness": countryData.ND_betweenness = value; break;
                                    case "ND_betweenness_norm": countryData.ND_betweenness_norm = value; break;
                                    case "ND_degree_out": countryData.ND_degree_out = value; break;
                                    case "ND_degree_in": countryData.ND_degree_in = value; break;
                                    case "ND_weighted_out": countryData.ND_weighted_out = value; break;
                                    case "ND_weighted_in": countryData.ND_weighted_in = value; break;
                                    case "ND_Degree_Asymmetry": countryData.ND_Degree_Asymmetry = value; break;

                                    // DD sub-components
                                    case "DD_surplus_extraction_raw": countryData.DD_surplus_extraction_raw = value; break;
                                    case "DD_surplus_extraction_norm": countryData.DD_surplus_extraction_norm = value; break;
                                    case "DD_surplus_extraction": countryData.DD_surplus_extraction = value; break;
                                    case "DD_WS_norm_DD": countryData.DD_WS_norm_DD = value; break;
                                    case "DD_FFD_DVA": countryData.DD_FFD_DVA = value; break;
                                    case "DD_FFD_DVA_norm": countryData.DD_FFD_DVA_norm = value; break;
                                    case "DD_FFD_DVA_ratio": countryData.DD_FFD_DVA_ratio = value; break;
                                    case "DD_FFD_DVA_ratio_norm": countryData.DD_FFD_DVA_ratio_norm = value; break;

                                    // Currency Hierarchy components
                                    case "CH_index": countryData.CH_index = value; break;
                                    case "CH_fc_debt_inverted": countryData.CH_fc_debt_inverted = value; break;
                                    case "CH_fc_debt_ratio": countryData.CH_fc_debt_ratio = value; break;
                                    case "CH_sdr_weight": countryData.CH_sdr_weight = value; break;
                                    case "CH_swap_access": countryData.CH_swap_access = value; break;
                                    case "CH_fx_reserves": countryData.CH_fx_reserves = value; break;

                                    // Expanded Social Reproduction components
                                    case "ESR_v2": countryData.ESR_v2 = value; break;
                                    case "ESR_life_exp": countryData.ESR_life_exp = value; break;
                                    case "ESR_life_exp_norm": countryData.ESR_life_exp_norm = value; break;
                                    case "ESR_education_norm": countryData.ESR_education_norm = value; break;
                                    case "ESR_flfp_norm": countryData.ESR_flfp_norm = value; break;
                                    case "ESR_mmr_norm": countryData.ESR_mmr_norm = value; break;
                                    case "ESR_food_norm": countryData.ESR_food_norm = value; break;
                                }
                            }
                        }

                        countriesData.Add(countryData);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning("Error reading row: {Error}", ex.Message);
                        continue;
                    }
                }
            }

            if (countriesData.Count == 0)
            {
                return NotFound(new ErrorResponse(
                    "NoDataFound",
                    $"No SDI components data found for year {request.Year} with the specified filters",
                    "Try adjusting the year, region, or country filters"
                ));
            }

            // Calculate statistics for each component
            var statistics = CalculateStatistics(countriesData, componentsToRetrieve);

            var response = new SDIComponentsResponse
            {
                Year = request.Year,
                CountriesCount = countriesData.Count,
                Countries = countriesData.OrderBy(c => c.ISO3).ToList(),
                Statistics = statistics,
                AvailableComponents = componentsToRetrieve
            };

            _logger.LogInformation(
                "Successfully retrieved SDI components for {Count} countries",
                countriesData.Count);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving SDI components data");
            return StatusCode(500, new ErrorResponse(
                "InternalError",
                "An error occurred while retrieving SDI components data",
                ex.Message
            ));
        }
    }

    /// <summary>
    /// Filter countries by region
    /// </summary>
    private bool FilterByRegion(string iso3, string region)
    {
        return region.ToLower() switch
        {
            "latam" => LatamCountries.Contains(iso3),
            "asia" => AsiaCountries.Contains(iso3),
            "developed" => DevelopedCountries.Contains(iso3),
            "emerging" => EmergingCountries.Contains(iso3),
            "all" => true,
            _ => true
        };
    }

    /// <summary>
    /// Calculate statistics for each component
    /// </summary>
    private ComponentStatistics CalculateStatistics(
        List<CountrySDIComponents> data,
        List<string> components)
    {
        var stats = new ComponentStatistics();

        foreach (var component in components)
        {
            var values = component switch
            {
                "CD" => data.Where(d => d.CD.HasValue).Select(d => d.CD!.Value).ToList(),
                "FD" => data.Where(d => d.FD.HasValue).Select(d => d.FD!.Value).ToList(),
                "PD" => data.Where(d => d.PD.HasValue).Select(d => d.PD!.Value).ToList(),
                "TD" => data.Where(d => d.TD.HasValue).Select(d => d.TD!.Value).ToList(),
                "ND" => data.Where(d => d.ND.HasValue).Select(d => d.ND!.Value).ToList(),
                "DD" => data.Where(d => d.DD.HasValue).Select(d => d.DD!.Value).ToList(),
                "SDI" => data.Where(d => d.SDI.HasValue).Select(d => d.SDI!.Value).ToList(),
                _ => new List<double>()
            };

            if (values.Count == 0)
                continue;

            var componentStats = new ComponentStats
            {
                Mean = values.Average(),
                Median = CalculateMedian(values),
                StdDev = CalculateStdDev(values),
                Min = values.Min(),
                Max = values.Max(),
                Count = values.Count
            };

            switch (component)
            {
                case "CD": stats.CD = componentStats; break;
                case "FD": stats.FD = componentStats; break;
                case "PD": stats.PD = componentStats; break;
                case "TD": stats.TD = componentStats; break;
                case "ND": stats.ND = componentStats; break;
                case "DD": stats.DD = componentStats; break;
                case "SDI": stats.SDI = componentStats; break;
            }
        }

        return stats;
    }

    private double CalculateMedian(List<double> values)
    {
        var sorted = values.OrderBy(x => x).ToList();
        int count = sorted.Count;

        if (count == 0)
            return 0;

        if (count % 2 == 0)
            return (sorted[count / 2 - 1] + sorted[count / 2]) / 2.0;
        else
            return sorted[count / 2];
    }

    private double CalculateStdDev(List<double> values)
    {
        if (values.Count <= 1)
            return 0;

        double mean = values.Average();
        double sumOfSquares = values.Sum(v => Math.Pow(v - mean, 2));
        return Math.Sqrt(sumOfSquares / (values.Count - 1));
    }
}
