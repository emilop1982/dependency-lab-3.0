using Microsoft.AspNetCore.Mvc;
using ResearchAutomation.API.Models.DTOs.Common;
using ResearchAutomation.API.Models.DTOs.SRO;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;

namespace ResearchAutomation.API.Controllers;

/// <summary>
/// Controller for SRO (Social Reproduction Outcomes) operations
/// Provides access to SRO data for Vietnam, Indonesia, and Malaysia
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SROController : ControllerBase
{
    private readonly ILogger<SROController> _logger;
    private readonly string _sroDataPath;

    private static readonly HashSet<string> AvailableCountries = new()
    {
        "VNM", "IDN", "MYS"
    };

    private static readonly Dictionary<string, string> LevelDescriptions = new()
    {
        { "L1", "Material Foundations - Health, Food Security, Water/Sanitation" },
        { "L2", "Transformation Capacity - Energy, Transport, Digital Infrastructure" },
        { "L3", "Human Capital - Education, Innovation, Demographics" },
        { "L4", "Social Cohesion - Inequality, Labor Market, Urbanization" },
        { "Sup", "Supplementary Indicators - Environment, Gender, Migration" }
    };

    private readonly string _sroIndicesPath;
    private readonly string _sroMetadataPath;

    public SROController(
        ILogger<SROController> logger,
        IConfiguration configuration)
    {
        _logger = logger;
        _sroDataPath = configuration["DataSources:SRO"]
            ?? Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "data", "processed", "SRO", "SRO_PANEL_3countries.csv");
        _sroIndicesPath = configuration["DataSources:SRO_Indices"]
            ?? Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "data", "processed", "SRO", "SRO_INDICES.csv");
        _sroMetadataPath = configuration["DataSources:SRO_Metadata"]
            ?? Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "data", "processed", "SRO", "SRO_VARIABLES_DICTIONARY.csv");
        _logger.LogInformation("SRO Controller initialized with data: {Path}", _sroDataPath);
        _logger.LogInformation("SRO Indices path: {Path}", _sroIndicesPath);
        _logger.LogInformation("SRO Metadata path: {Path}", _sroMetadataPath);
    }

    /// <summary>
    /// Get SRO data via GET request
    /// </summary>
    [HttpGet("data")]
    [ProducesResponseType(typeof(SRODataResponse), 200)]
    public async Task<ActionResult<SRODataResponse>> GetSRODataQuery(
        [FromQuery] int year = 2023,
        [FromQuery] string? countries = null)
    {
        var request = new SRODataRequest
        {
            Year = year,
            Countries = string.IsNullOrEmpty(countries)
                ? null
                : countries.Split(',').Select(c => c.Trim().ToUpper()).ToList()
        };
        return await GetSRODataPost(request);
    }

    /// <summary>
    /// Get SRO data via POST request
    /// </summary>
    [HttpPost("data")]
    [ProducesResponseType(typeof(SRODataResponse), 200)]
    public async Task<ActionResult<SRODataResponse>> GetSRODataPost([FromBody] SRODataRequest request)
    {
        try
        {
            // Validate year
            if (request.Year < 1960 || request.Year > DateTime.Now.Year)
            {
                return BadRequest(new ErrorResponse(
                    "InvalidYear",
                    $"Year must be between 1960 and {DateTime.Now.Year}",
                    $"Requested: {request.Year}"
                ));
            }

            // Validate countries
            if (request.Countries != null && request.Countries.Any())
            {
                var invalidCountries = request.Countries.Where(c => !AvailableCountries.Contains(c.ToUpper())).ToList();
                if (invalidCountries.Any())
                {
                    return BadRequest(new ErrorResponse(
                        "InvalidCountries",
                        "Some requested countries are not available",
                        $"Invalid: {string.Join(", ", invalidCountries)}"
                    ));
                }
            }

            // Check if file exists
            if (!System.IO.File.Exists(_sroDataPath))
            {
                _logger.LogError("SRO data file not found: {Path}", _sroDataPath);
                return NotFound(new ErrorResponse("DataFileNotFound", "SRO data file not found", _sroDataPath));
            }

            // Read and filter data
            var sroData = await ReadSRODataAsync();
            var yearData = sroData.Where(r => r.Year == request.Year).ToList();

            if (!yearData.Any())
            {
                return NotFound(new ErrorResponse(
                    "NoDataForYear",
                    $"No data for year {request.Year}",
                    $"Available years: {sroData.Min(r => r.Year)}-{sroData.Max(r => r.Year)}"
                ));
            }

            // Filter by countries if specified
            if (request.Countries != null && request.Countries.Any())
            {
                yearData = yearData.Where(r => request.Countries.Contains(r.ISO3, StringComparer.OrdinalIgnoreCase)).ToList();
            }

            // Filter by levels if specified
            if (request.Levels != null && request.Levels.Any())
            {
                yearData = yearData.Where(r => request.Levels.Contains(r.Level, StringComparer.OrdinalIgnoreCase)).ToList();
            }

            // Group by country
            var countriesData = yearData
                .GroupBy(r => new { r.Country, r.ISO3, r.Year })
                .Select(g => new CountrySROData
                {
                    Country = g.Key.Country,
                    ISO3 = g.Key.ISO3,
                    Year = g.Key.Year,
                    L1 = g.Where(r => r.Level == "L1")
                          .ToList() // Materialize to handle duplicates
                          .GroupBy(r => $"{r.Category}_{r.Variable}_{r.Sheet}")
                          .ToDictionary(grp => grp.Key, grp => (object?)grp.Last().Value),
                    L2 = g.Where(r => r.Level == "L2")
                          .ToList() // Materialize to handle duplicates
                          .GroupBy(r => $"{r.Category}_{r.Variable}_{r.Sheet}")
                          .ToDictionary(grp => grp.Key, grp => (object?)grp.Last().Value),
                    L3 = g.Where(r => r.Level == "L3")
                          .ToList() // Materialize to handle duplicates
                          .GroupBy(r => $"{r.Category}_{r.Variable}_{r.Sheet}")
                          .ToDictionary(grp => grp.Key, grp => (object?)grp.Last().Value),
                    L4 = g.Where(r => r.Level == "L4")
                          .ToList() // Materialize to handle duplicates
                          .GroupBy(r => $"{r.Category}_{r.Variable}_{r.Sheet}")
                          .ToDictionary(grp => grp.Key, grp => (object?)grp.Last().Value),
                    Sup = g.Where(r => r.Level == "Sup")
                          .ToList() // Materialize to handle duplicates
                          .GroupBy(r => $"{r.Category}_{r.Variable}_{r.Sheet}")
                          .ToDictionary(grp => grp.Key, grp => (object?)grp.Last().Value)
                })
                .ToList();

            // Calculate summary
            var totalVariables = yearData.Select(r => r.Variable).Distinct().Count();
            var totalValues = yearData.Count;
            var nonNullValues = yearData.Count(r => r.Value.HasValue);
            var coveragePercent = totalValues > 0 ? (double)nonNullValues / totalValues * 100 : 0;

            var response = new SRODataResponse
            {
                Year = request.Year,
                Countries = countriesData,
                Summary = new SROSummaryStats
                {
                    TotalCountries = countriesData.Count,
                    TotalVariables = totalVariables,
                    CoveragePercent = Math.Round(coveragePercent, 2),
                    AvailableLevels = yearData.Select(r => r.Level).Distinct().OrderBy(l => l).ToList()
                },
                Metadata = new SROMetadata
                {
                    Source = Path.GetFileName(_sroDataPath),
                    TotalObservations = sroData.Count,
                    DataPeriod = $"{sroData.Min(r => r.Year)}-{sroData.Max(r => r.Year)}",
                    RequestTime = DateTime.UtcNow
                }
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving SRO data");
            return StatusCode(500, new ErrorResponse("InternalServerError", "Error retrieving SRO data", ex.Message));
        }
    }

    /// <summary>
    /// Get time series data for a variable
    /// </summary>
    [HttpGet("timeseries/{country}/{variable}")]
    [ProducesResponseType(typeof(SROTimeSeriesResponse), 200)]
    public async Task<ActionResult<SROTimeSeriesResponse>> GetTimeSeries(
        string country,
        string variable,
        [FromQuery] int? startYear = null,
        [FromQuery] int? endYear = null)
    {
        try
        {
            var countryUpper = country.ToUpper();

            if (!AvailableCountries.Contains(countryUpper))
            {
                return BadRequest(new ErrorResponse("InvalidCountry", $"Country {country} not available", "Available: VNM, IDN, MYS"));
            }

            var sroData = await ReadSRODataAsync();
            var variableData = sroData
                .Where(r => r.ISO3.Equals(countryUpper, StringComparison.OrdinalIgnoreCase) &&
                           r.Sheet.Equals(variable, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (!variableData.Any())
            {
                return NotFound(new ErrorResponse("VariableNotFound", $"Variable {variable} not found", $"Country: {country}"));
            }

            if (startYear.HasValue)
                variableData = variableData.Where(r => r.Year >= startYear.Value).ToList();
            if (endYear.HasValue)
                variableData = variableData.Where(r => r.Year <= endYear.Value).ToList();

            var first = variableData.First();
            var response = new SROTimeSeriesResponse
            {
                Country = first.Country,
                ISO3 = first.ISO3,
                Variable = first.Variable,
                Level = first.Level,
                Category = first.Category,
                Data = variableData.OrderBy(r => r.Year)
                    .Select(r => new TimeSeriesPoint { Year = r.Year, Value = r.Value })
                    .ToList()
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving time series");
            return StatusCode(500, new ErrorResponse("InternalServerError", "Error retrieving time series", ex.Message));
        }
    }

    /// <summary>
    /// Get available countries
    /// </summary>
    [HttpGet("countries")]
    public IActionResult GetAvailableCountries()
    {
        var countries = new List<object>
        {
            new { iso3 = "VNM", name = "Vietnam" },
            new { iso3 = "IDN", name = "Indonesia" },
            new { iso3 = "MYS", name = "Malaysia" }
        };
        return Ok(ApiResponse<List<object>>.SuccessResponse(countries));
    }

    /// <summary>
    /// Get SRO dimensions
    /// </summary>
    [HttpGet("dimensions")]
    [HttpGet("levels")] // Backward compatibility
    public IActionResult GetDimensions()
    {
        return Ok(ApiResponse<Dictionary<string, string>>.SuccessResponse(LevelDescriptions));
    }

    /// <summary>
    /// Get SRO normalized indices (0-1 scale, calculated via R script)
    /// </summary>
    [HttpGet("indices")]
    [ProducesResponseType(typeof(SROIndicesResponse), 200)]
    public async Task<ActionResult<SROIndicesResponse>> GetSROIndices(
        [FromQuery] int year = 2023,
        [FromQuery] string? countries = null)
    {
        try
        {
            // Check if file exists
            if (!System.IO.File.Exists(_sroIndicesPath))
            {
                _logger.LogError("SRO indices file not found: {Path}", _sroIndicesPath);
                return NotFound(new ErrorResponse("IndicesFileNotFound", "SRO indices file not found", _sroIndicesPath));
            }

            // Read indices data
            var allIndices = await ReadSROIndicesAsync();
            var yearIndices = allIndices.Where(i => i.Year == year).ToList();

            if (!yearIndices.Any())
            {
                return NotFound(new ErrorResponse(
                    "NoIndicesForYear",
                    $"No indices for year {year}",
                    $"Available years: {allIndices.Min(i => i.Year)}-{allIndices.Max(i => i.Year)}"
                ));
            }

            // Filter by countries if specified
            if (!string.IsNullOrEmpty(countries))
            {
                var countryList = countries.Split(',').Select(c => c.Trim().ToUpper()).ToList();
                yearIndices = yearIndices.Where(i => countryList.Contains(i.ISO3, StringComparer.OrdinalIgnoreCase)).ToList();
            }

            var response = new SROIndicesResponse
            {
                Year = year,
                Countries = yearIndices,
                Metadata = new SROIndicesMetadata
                {
                    Source = Path.GetFileName(_sroIndicesPath),
                    GeneratedDate = System.IO.File.GetLastWriteTimeUtc(_sroIndicesPath),
                    TotalObservations = allIndices.Count,
                    DataPeriod = $"{allIndices.Min(i => i.Year)}-{allIndices.Max(i => i.Year)}"
                }
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving SRO indices");
            return StatusCode(500, new ErrorResponse("InternalServerError", "Error retrieving SRO indices", ex.Message));
        }
    }

    private async Task<List<SRORecord>> ReadSRODataAsync()
    {
        using var reader = new StreamReader(_sroDataPath);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            TrimOptions = TrimOptions.Trim
        });

        var records = new List<SRORecord>();
        await foreach (var record in csv.GetRecordsAsync<SRORecord>())
        {
            records.Add(record);
        }
        return records;
    }

    private async Task<List<CountrySROIndices>> ReadSROIndicesAsync()
    {
        using var reader = new StreamReader(_sroIndicesPath);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            TrimOptions = TrimOptions.Trim
        });

        var records = new List<CountrySROIndices>();
        await foreach (var record in csv.GetRecordsAsync<CountrySROIndices>())
        {
            records.Add(record);
        }
        return records;
    }

    /// <summary>
    /// Get variable metadata from SRO dictionary
    /// </summary>
    [HttpGet("metadata")]
    [ProducesResponseType(typeof(SROMetadataResponse), 200)]
    public async Task<ActionResult<SROMetadataResponse>> GetMetadata(
        [FromQuery] string? dimension = null,
        [FromQuery] string? category = null)
    {
        try
        {
            if (!System.IO.File.Exists(_sroMetadataPath))
            {
                _logger.LogError("SRO metadata file not found: {Path}", _sroMetadataPath);
                return NotFound(new ErrorResponse("MetadataFileNotFound", "SRO metadata file not found", _sroMetadataPath));
            }

            var allMetadata = await ReadSROMetadataAsync();

            // Filter by dimension if specified
            if (!string.IsNullOrEmpty(dimension))
            {
                allMetadata = allMetadata.Where(m => m.Dimension.Equals(dimension, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            // Filter by category if specified
            if (!string.IsNullOrEmpty(category))
            {
                allMetadata = allMetadata.Where(m => m.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var response = new SROMetadataResponse
            {
                Variables = allMetadata,
                TotalVariables = allMetadata.Count,
                Source = Path.GetFileName(_sroMetadataPath)
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving SRO metadata");
            return StatusCode(500, new ErrorResponse("InternalServerError", "Error retrieving SRO metadata", ex.Message));
        }
    }

    /// <summary>
    /// Get metadata for a specific variable code
    /// </summary>
    [HttpGet("metadata/{code}")]
    [ProducesResponseType(typeof(VariableMetadata), 200)]
    public async Task<ActionResult<VariableMetadata>> GetVariableMetadata(string code)
    {
        try
        {
            if (!System.IO.File.Exists(_sroMetadataPath))
            {
                _logger.LogError("SRO metadata file not found: {Path}", _sroMetadataPath);
                return NotFound(new ErrorResponse("MetadataFileNotFound", "SRO metadata file not found", _sroMetadataPath));
            }

            var allMetadata = await ReadSROMetadataAsync();
            var metadata = allMetadata.FirstOrDefault(m => m.Code.Equals(code, StringComparison.OrdinalIgnoreCase));

            if (metadata == null)
            {
                return NotFound(new ErrorResponse("VariableNotFound", $"Variable {code} not found in metadata", "Available codes in dictionary"));
            }

            return Ok(metadata);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving variable metadata for {Code}", code);
            return StatusCode(500, new ErrorResponse("InternalServerError", "Error retrieving variable metadata", ex.Message));
        }
    }

    private async Task<List<VariableMetadata>> ReadSROMetadataAsync()
    {
        using var reader = new StreamReader(_sroMetadataPath);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            TrimOptions = TrimOptions.Trim
        });

        var records = new List<VariableMetadata>();
        await foreach (var record in csv.GetRecordsAsync<VariableMetadata>())
        {
            records.Add(record);
        }
        return records;
    }

    private class SRORecord
    {
        [CsvHelper.Configuration.Attributes.Name("country")]
        public string Country { get; set; } = string.Empty;

        [CsvHelper.Configuration.Attributes.Name("iso3")]
        public string ISO3 { get; set; } = string.Empty;

        [CsvHelper.Configuration.Attributes.Name("year")]
        public int Year { get; set; }

        [CsvHelper.Configuration.Attributes.Name("level")]
        public string Level { get; set; } = string.Empty;

        [CsvHelper.Configuration.Attributes.Name("category")]
        public string Category { get; set; } = string.Empty;

        [CsvHelper.Configuration.Attributes.Name("variable")]
        public string Variable { get; set; } = string.Empty;

        [CsvHelper.Configuration.Attributes.Name("sheet")]
        public string Sheet { get; set; } = string.Empty;

        [CsvHelper.Configuration.Attributes.Name("value")]
        public double? Value { get; set; }

        [CsvHelper.Configuration.Attributes.Name("source_file")]
        public string Source_file { get; set; } = string.Empty;
    }
}
