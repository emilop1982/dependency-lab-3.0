using Microsoft.AspNetCore.Mvc;
using ResearchAutomation.API.Models.DTOs.Common;
using ResearchAutomation.API.Models.DTOs.SMC;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;

namespace ResearchAutomation.API.Controllers;

/// <summary>
/// Controller for State Mediating Capacity (SMC) analysis operations
/// Measures institutional capacity to mediate dependency relationships
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SMCController : ControllerBase
{
    private readonly ILogger<SMCController> _logger;
    private readonly string _databasePath;

    // SMC Component column names in the database
    private static readonly Dictionary<string, string> ComponentColumns = new()
    {
        { "SMC_index", "SMC_index" },                    // Aggregate SMC Index
        { "SMC_mva", "SMC_mva" },                        // Manufacturing Value Added (% GDP)
        { "SMC_gfcf_public", "SMC_gfcf_public" },        // Public Gross Fixed Capital Formation (% GDP)
        { "SMC_kaopen", "SMC_kaopen" },                  // Capital Account Openness (Chinn-Ito)
        { "SMC_cbi", "SMC_cbi" },                        // Central Bank Independence
        { "SMC_fdi_regulation", "SMC_fdi_regulation" }   // FDI Regulatory Restrictiveness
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

    public SMCController(
        ILogger<SMCController> logger,
        IConfiguration configuration)
    {
        _logger = logger;

        // Get database path from configuration or use default (V10 with SRO integration)
        _databasePath = configuration["DataSources:Primary"]
            ?? configuration["DatabasePath"]
            ?? Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "data", "processed", "MACRODATABASE_V10", "MACRODATABASE_V10_with_SRO.csv");

        _logger.LogInformation("SMC Controller initialized with database: {Path}", _databasePath);
    }

    /// <summary>
    /// Get SMC components data via GET request with query parameters
    /// </summary>
    /// <param name="year">Year to query (default: 2023)</param>
    /// <param name="region">Region filter (default: "all")</param>
    /// <returns>SMC components data by country</returns>
    [HttpGet("components")]
    [ProducesResponseType(typeof(SMCComponentsResponse), 200)]
    public async Task<ActionResult<SMCComponentsResponse>> GetSMCComponentsQuery(
        [FromQuery] int year = 2023,
        [FromQuery] string region = "all")
    {
        var request = new SMCComponentsRequest
        {
            Year = year,
            Region = region,
            Components = new List<string> { "SMC_index", "SMC_mva", "SMC_gfcf_public", "SMC_kaopen", "SMC_cbi", "SMC_fdi_regulation" }
        };
        return await GetSMCComponentsPost(request);
    }

    /// <summary>
    /// Get SMC components data for specified year, countries, and components
    /// </summary>
    /// <param name="request">SMC components request parameters</param>
    /// <returns>SMC components data by country with statistics</returns>
    /// <response code="200">SMC components data retrieved successfully</response>
    /// <response code="400">Invalid request parameters</response>
    /// <response code="404">Database file not found</response>
    /// <response code="500">Internal server error</response>
    [HttpPost("components")]
    [ProducesResponseType(typeof(SMCComponentsResponse), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    [ProducesResponseType(typeof(ErrorResponse), 404)]
    [ProducesResponseType(typeof(ErrorResponse), 500)]
    public async Task<ActionResult<SMCComponentsResponse>> GetSMCComponentsPost(
        [FromBody] SMCComponentsRequest request)
    {
        try
        {
            _logger.LogInformation(
                "Getting SMC components for year {Year}, region {Region}, countries: {Countries}",
                request.Year, request.Region, request.Countries?.Count ?? 0);

            // Validate year range (database is 1995-2023)
            if (request.Year < 1995 || request.Year > 2023)
            {
                return BadRequest(new ErrorResponse(
                    "InvalidYear",
                    "Year must be between 1995 and 2023 for SMC components data",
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
                : new List<string> { "SMC_index", "SMC_mva", "SMC_gfcf_public", "SMC_kaopen", "SMC_cbi", "SMC_fdi_regulation" };

            // Read CSV and extract SMC components
            var countriesData = new List<CountrySMCComponents>();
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

                        var countryData = new CountrySMCComponents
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
                                    case "SMC_index": countryData.SMC_index = value; break;
                                    case "SMC_mva": countryData.SMC_mva = value; break;
                                    case "SMC_gfcf_public": countryData.SMC_gfcf_public = value; break;
                                    case "SMC_kaopen": countryData.SMC_kaopen = value; break;
                                    case "SMC_cbi": countryData.SMC_cbi = value; break;
                                    case "SMC_fdi_regulation": countryData.SMC_fdi_regulation = value; break;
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
                    $"No SMC components data found for year {request.Year} with the specified filters",
                    "Try adjusting the year, region, or country filters"
                ));
            }

            // Calculate statistics for each component
            var statistics = CalculateStatistics(countriesData, componentsToRetrieve);

            var response = new SMCComponentsResponse
            {
                Year = request.Year,
                CountriesCount = countriesData.Count,
                Countries = countriesData.OrderBy(c => c.ISO3).ToList(),
                Statistics = statistics,
                AvailableComponents = componentsToRetrieve
            };

            _logger.LogInformation(
                "Successfully retrieved SMC components for {Count} countries",
                countriesData.Count);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving SMC components data");
            return StatusCode(500, new ErrorResponse(
                "InternalError",
                "An error occurred while retrieving SMC components data",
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
    private SMCComponentStatistics CalculateStatistics(
        List<CountrySMCComponents> data,
        List<string> components)
    {
        var stats = new SMCComponentStatistics();

        foreach (var component in components)
        {
            var values = component switch
            {
                "SMC_index" => data.Where(d => d.SMC_index.HasValue).Select(d => d.SMC_index!.Value).ToList(),
                "SMC_mva" => data.Where(d => d.SMC_mva.HasValue).Select(d => d.SMC_mva!.Value).ToList(),
                "SMC_gfcf_public" => data.Where(d => d.SMC_gfcf_public.HasValue).Select(d => d.SMC_gfcf_public!.Value).ToList(),
                "SMC_kaopen" => data.Where(d => d.SMC_kaopen.HasValue).Select(d => d.SMC_kaopen!.Value).ToList(),
                "SMC_cbi" => data.Where(d => d.SMC_cbi.HasValue).Select(d => d.SMC_cbi!.Value).ToList(),
                "SMC_fdi_regulation" => data.Where(d => d.SMC_fdi_regulation.HasValue).Select(d => d.SMC_fdi_regulation!.Value).ToList(),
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
                case "SMC_index": stats.SMC_index = componentStats; break;
                case "SMC_mva": stats.SMC_mva = componentStats; break;
                case "SMC_gfcf_public": stats.SMC_gfcf_public = componentStats; break;
                case "SMC_kaopen": stats.SMC_kaopen = componentStats; break;
                case "SMC_cbi": stats.SMC_cbi = componentStats; break;
                case "SMC_fdi_regulation": stats.SMC_fdi_regulation = componentStats; break;
            }
        }

        return stats;
    }

    private double CalculateMedian(List<double> values)
    {
        var sorted = values.OrderBy(x => x).ToList();
        int count = sorted.Count();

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
