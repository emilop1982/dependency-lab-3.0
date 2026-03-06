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
        { "CD", "CD_calc" },      // Commercial Dependency (calculated)
        { "FD", "FD_calc" },      // Financial Dependency (calculated)
        { "PD", "PD_calc" },      // Productive Dependency (calculated)
        { "TD", "TD_calc" },      // Technological Dependency (calculated)
        { "ND", "ND_calc" },      // Network Dependency (calculated)
        { "DD", "DD_calc" },      // Distributive Dependency (calculated)
        { "SDI", "SDI" }  // Integrated SDI (PCA-based, normalized 0-1)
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

        // Get database path from configuration or use default
        _databasePath = configuration["DataSources:Primary"]
            ?? configuration["DatabasePath"]
            ?? Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "Data", "input", "MACRODATABASE_V5_FULL.csv");

        _logger.LogInformation("SDI Controller initialized with database: {Path}", _databasePath);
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
    public async Task<ActionResult<SDIComponentsResponse>> GetSDIComponents(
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

            if (request.IncludeSDI && !componentsToRetrieve.Contains("SDI"))
            {
                componentsToRetrieve.Add("SDI");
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
                                var value = csv.GetField<double?>(columnName);

                                switch (component)
                                {
                                    case "CD": countryData.CD = value; break;
                                    case "FD": countryData.FD = value; break;
                                    case "PD": countryData.PD = value; break;
                                    case "TD": countryData.TD = value; break;
                                    case "ND": countryData.ND = value; break;
                                    case "DD": countryData.DD = value; break;
                                    case "SDI": countryData.SDI = value; break;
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
