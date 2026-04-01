using Microsoft.AspNetCore.Mvc;
using ResearchAutomation.API.Models.DTOs.Common;
using ResearchAutomation.API.Models.DTOs.Descriptive;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;

namespace ResearchAutomation.API.Controllers;

/// <summary>
/// Controller for descriptive statistics and data analysis operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class DescriptiveController : ControllerBase
{
    private readonly ILogger<DescriptiveController> _logger;
    private readonly string _databasePath;

    // Region mappings
    private static readonly HashSet<string> LatamCountries = new()
    {
        "ARG", "BOL", "BRA", "CHL", "COL", "CRI", "DOM", "ECU", "SLV", "GTM",
        "HND", "MEX", "NIC", "PRY", "PER", "URY", "VEN"
    };

    private static readonly HashSet<string> AsiaCountries = new()
    {
        "CHN", "IND", "THA", "MYS", "KOR", "ZAF"
    };

    private static readonly HashSet<string> DevelopedCountries = new()
    {
        "USA", "CAN", "GBR", "DEU", "FRA", "ITA", "ESP", "AUS", "JPN", "NZL",
        "NOR", "SWE", "DNK", "FIN", "AUT", "BEL", "NLD", "CHE", "IRL"
    };

    public DescriptiveController(
        ILogger<DescriptiveController> logger,
        IConfiguration configuration)
    {
        _logger = logger;

        // Get database path from configuration or use default (V10 with SRO integration)
        _databasePath = configuration["DatabasePath"]
            ?? Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "data", "processed", "MACRODATABASE_V10", "MACRODATABASE_V10_with_SRO.csv");
    }

    /// <summary>
    /// Get Synthetic Dependency Index (SDI) data for specified year and region
    /// </summary>
    /// <param name="request">SDI data request parameters</param>
    /// <returns>SDI values by country with statistics</returns>
    /// <response code="200">SDI data retrieved successfully</response>
    /// <response code="400">Invalid request parameters</response>
    /// <response code="404">Database file not found</response>
    /// <response code="500">Internal server error</response>
    [HttpPost("sdi")]
    [ProducesResponseType(typeof(SDIDataResponse), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    [ProducesResponseType(typeof(ErrorResponse), 404)]
    [ProducesResponseType(typeof(ErrorResponse), 500)]
    public async Task<ActionResult<SDIDataResponse>> GetSDIData(
        [FromBody] SDIDataRequest request)
    {
        try
        {
            _logger.LogInformation("Getting SDI data for year {Year}, region {Region}", request.Year, request.Region);

            // Validate year range
            if (request.Year < 1995 || request.Year > 2023)
            {
                return BadRequest(new ErrorResponse(
                    "InvalidYear",
                    "Year must be between 1995 and 2023"
                ));
            }

            // Check if database file exists
            if (!System.IO.File.Exists(_databasePath))
            {
                _logger.LogError("Database file not found at: {Path}", _databasePath);
                return NotFound(new ErrorResponse(
                    "DatabaseNotFound",
                    $"Database file not found at: {_databasePath}"
                ));
            }

            // Read CSV and extract SDI data
            var countrySDI = new Dictionary<string, double>();

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                MissingFieldFound = null,
                BadDataFound = null
            };

            using (var reader = new StreamReader(_databasePath))
            using (var csv = new CsvReader(reader, config))
            {
                // Read all records
                var records = csv.GetRecords<dynamic>().ToList();

                foreach (var record in records)
                {
                    var recordDict = record as IDictionary<string, object>;

                    // Check if this record matches the requested year
                    if (recordDict != null &&
                        recordDict.ContainsKey("year") &&
                        int.TryParse(recordDict["year"]?.ToString(), out int year) &&
                        year == request.Year)
                    {
                        // Get ISO3 code and SDI value (using SDI_v2.0 column)
                        if (recordDict.ContainsKey("iso3") &&
                            recordDict.ContainsKey("SDI_v2.0"))
                        {
                            string? iso3 = recordDict["iso3"]?.ToString();
                            string? sdiStr = recordDict["SDI_v2.0"]?.ToString();

                            if (!string.IsNullOrEmpty(iso3) &&
                                !string.IsNullOrEmpty(sdiStr) &&
                                double.TryParse(sdiStr, NumberStyles.Any, CultureInfo.InvariantCulture, out double sdi))
                            {
                                // Apply region filter
                                bool includeCountry = request.Region.ToLower() switch
                                {
                                    "latam" => LatamCountries.Contains(iso3),
                                    "asia" => AsiaCountries.Contains(iso3),
                                    "developed" => DevelopedCountries.Contains(iso3),
                                    _ => true // "all" or default
                                };

                                if (includeCountry)
                                {
                                    countrySDI[iso3] = sdi;
                                }
                            }
                        }
                    }
                }
            }

            // Check if we have data
            if (countrySDI.Count == 0)
            {
                return NotFound(new ErrorResponse(
                    "NoDataFound",
                    $"No SDI data found for year {request.Year} and region {request.Region}"
                ));
            }

            // Calculate statistics
            var sdiValues = countrySDI.Values.ToList();
            var avgSDI = sdiValues.Average();
            var maxSDI = sdiValues.Max();
            var minSDI = sdiValues.Min();

            var response = new SDIDataResponse
            {
                CountrySDI = countrySDI,
                AverageSDI = Math.Round(avgSDI, 3),
                MaxSDI = Math.Round(maxSDI, 3),
                MinSDI = Math.Round(minSDI, 3),
                Year = request.Year,
                Region = request.Region,
                CountriesCount = countrySDI.Count
            };

            _logger.LogInformation("Successfully retrieved SDI data for {Count} countries", countrySDI.Count);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting SDI data");
            return StatusCode(500, new ErrorResponse(
                "InternalError",
                $"Error retrieving SDI data: {ex.Message}"
            ));
        }
    }

    /// <summary>
    /// Get temporal SDI data for selected countries across years
    /// </summary>
    /// <param name="request">Temporal SDI request with country codes</param>
    /// <returns>SDI values by country and year</returns>
    /// <response code="200">Temporal SDI data retrieved successfully</response>
    /// <response code="400">Invalid request parameters</response>
    /// <response code="404">Database file not found</response>
    /// <response code="500">Internal server error</response>
    [HttpPost("sdi/temporal")]
    [ProducesResponseType(typeof(Dictionary<string, List<SDITemporalPoint>>), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    [ProducesResponseType(typeof(ErrorResponse), 404)]
    [ProducesResponseType(typeof(ErrorResponse), 500)]
    public async Task<ActionResult<Dictionary<string, List<SDITemporalPoint>>>> GetSDITemporalData(
        [FromBody] SDITemporalRequest request)
    {
        try
        {
            _logger.LogInformation("Getting temporal SDI data for {Count} countries", request.CountryCodes?.Length ?? 0);

            // Validate request
            if (request.CountryCodes == null || request.CountryCodes.Length == 0)
            {
                return BadRequest(new ErrorResponse(
                    "InvalidRequest",
                    "At least one country code must be provided"
                ));
            }

            // Check if database file exists
            if (!System.IO.File.Exists(_databasePath))
            {
                _logger.LogError("Database file not found at: {Path}", _databasePath);
                return NotFound(new ErrorResponse(
                    "DatabaseNotFound",
                    $"Database file not found at: {_databasePath}"
                ));
            }

            // Read CSV and extract temporal SDI data
            var temporalData = new Dictionary<string, List<SDITemporalPoint>>();

            // Initialize dictionary for requested countries
            foreach (var code in request.CountryCodes)
            {
                temporalData[code] = new List<SDITemporalPoint>();
            }

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                MissingFieldFound = null,
                BadDataFound = null
            };

            using (var reader = new StreamReader(_databasePath))
            using (var csv = new CsvReader(reader, config))
            {
                // Read all records
                var records = csv.GetRecords<dynamic>().ToList();

                foreach (var record in records)
                {
                    var recordDict = record as IDictionary<string, object>;

                    if (recordDict != null &&
                        recordDict.ContainsKey("iso3") &&
                        recordDict.ContainsKey("year") &&
                        recordDict.ContainsKey("SDI_v2.0"))
                    {
                        string? iso3 = recordDict["iso3"]?.ToString();
                        string? yearStr = recordDict["year"]?.ToString();
                        string? sdiStr = recordDict["SDI_v2.0"]?.ToString();

                        if (!string.IsNullOrEmpty(iso3) &&
                            request.CountryCodes.Contains(iso3) &&
                            int.TryParse(yearStr, out int year) &&
                            !string.IsNullOrEmpty(sdiStr) &&
                            double.TryParse(sdiStr, NumberStyles.Any, CultureInfo.InvariantCulture, out double sdi) &&
                            sdi > 0) // Filter out 0 and negative values
                        {
                            temporalData[iso3].Add(new SDITemporalPoint
                            {
                                Year = year,
                                SDI = Math.Round(sdi, 4)
                            });
                        }
                    }
                }
            }

            // Sort each country's data by year
            foreach (var country in temporalData.Keys.ToList())
            {
                temporalData[country] = temporalData[country]
                    .OrderBy(p => p.Year)
                    .ToList();
            }

            // Remove countries with no data
            var countriesWithData = temporalData
                .Where(kvp => kvp.Value.Count > 0)
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

            if (countriesWithData.Count == 0)
            {
                return NotFound(new ErrorResponse(
                    "NoDataFound",
                    "No temporal SDI data found for the requested countries"
                ));
            }

            _logger.LogInformation("Successfully retrieved temporal SDI data for {Count} countries", countriesWithData.Count);

            return Ok(countriesWithData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting temporal SDI data");
            return StatusCode(500, new ErrorResponse(
                "InternalError",
                $"Error retrieving temporal SDI data: {ex.Message}"
            ));
        }
    }

    /// <summary>
    /// Get descriptive statistics for a variable across countries and years
    /// </summary>
    /// <param name="request">Descriptive statistics request parameters</param>
    /// <returns>Statistical summary, time series, and distribution data</returns>
    /// <response code="200">Statistics calculated successfully</response>
    /// <response code="400">Invalid request parameters</response>
    /// <response code="404">Database file or data not found</response>
    /// <response code="500">Internal server error</response>
    [HttpPost("statistics")]
    [ProducesResponseType(typeof(DescriptiveStatsResponse), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    [ProducesResponseType(typeof(ErrorResponse), 404)]
    [ProducesResponseType(typeof(ErrorResponse), 500)]
    public async Task<ActionResult<DescriptiveStatsResponse>> GetDescriptiveStatistics(
        [FromBody] DescriptiveStatsRequest request)
    {
        try
        {
            _logger.LogInformation(
                "Getting descriptive statistics for variable {Variable}, countries: [{Countries}], years: {StartYear}-{EndYear}",
                request.Variable,
                string.Join(", ", request.Countries),
                request.StartYear,
                request.EndYear
            );

            // Validate input parameters
            if (string.IsNullOrWhiteSpace(request.Variable))
            {
                return BadRequest(new ErrorResponse(
                    "InvalidVariable",
                    "Variable name is required"
                ));
            }

            if (request.Countries == null || request.Countries.Count == 0)
            {
                return BadRequest(new ErrorResponse(
                    "InvalidCountries",
                    "At least one country must be specified"
                ));
            }

            if (request.StartYear < 1980 || request.StartYear > 2023 ||
                request.EndYear < 1980 || request.EndYear > 2023)
            {
                return BadRequest(new ErrorResponse(
                    "InvalidYear",
                    "Years must be between 1980 and 2023"
                ));
            }

            if (request.StartYear > request.EndYear)
            {
                return BadRequest(new ErrorResponse(
                    "InvalidYearRange",
                    "Start year must be less than or equal to end year"
                ));
            }

            if (request.CalculateCorrelations &&
                (request.CorrelationVariables == null || request.CorrelationVariables.Count == 0))
            {
                return BadRequest(new ErrorResponse(
                    "InvalidCorrelationVariables",
                    "Correlation variables must be specified when CalculateCorrelations is true"
                ));
            }

            // Check if database file exists
            if (!System.IO.File.Exists(_databasePath))
            {
                _logger.LogError("Database file not found at: {Path}", _databasePath);
                return NotFound(new ErrorResponse(
                    "DatabaseNotFound",
                    $"Database file not found at: {_databasePath}"
                ));
            }

            // Read and filter CSV data
            var timeSeriesData = new Dictionary<string, List<YearValue>>();
            var distributionData = new Dictionary<string, List<double>>();
            var allValues = new List<double>();
            var correlationData = new Dictionary<string, List<(double mainValue, double corrValue)>>();

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                MissingFieldFound = null,
                BadDataFound = null
            };

            // Initialize data structures for requested countries
            foreach (var country in request.Countries)
            {
                timeSeriesData[country] = new List<YearValue>();
                distributionData[country] = new List<double>();
            }

            // Initialize correlation data structures if needed
            if (request.CalculateCorrelations && request.CorrelationVariables != null)
            {
                foreach (var corrVar in request.CorrelationVariables)
                {
                    correlationData[corrVar] = new List<(double, double)>();
                }
            }

            var foundCountries = new HashSet<string>();

            using (var reader = new StreamReader(_databasePath))
            using (var csv = new CsvReader(reader, config))
            {
                // Read header to check if variable exists
                csv.Read();
                csv.ReadHeader();
                var headers = csv.HeaderRecord;

                if (headers == null || !headers.Contains(request.Variable))
                {
                    return NotFound(new ErrorResponse(
                        "VariableNotFound",
                        $"Variable '{request.Variable}' not found in database"
                    ));
                }

                // Validate correlation variables if requested
                if (request.CalculateCorrelations && request.CorrelationVariables != null)
                {
                    foreach (var corrVar in request.CorrelationVariables)
                    {
                        if (!headers.Contains(corrVar))
                        {
                            return NotFound(new ErrorResponse(
                                "VariableNotFound",
                                $"Correlation variable '{corrVar}' not found in database"
                            ));
                        }
                    }
                }

                // Read all records
                var records = csv.GetRecords<dynamic>().ToList();

                foreach (var record in records)
                {
                    var recordDict = record as IDictionary<string, object>;

                    if (recordDict == null) continue;

                    // Get year, country, and variable value
                    if (!recordDict.ContainsKey("year") || !recordDict.ContainsKey("iso3"))
                        continue;

                    if (!int.TryParse(recordDict["year"]?.ToString(), out int year))
                        continue;

                    string? iso3 = recordDict["iso3"]?.ToString();

                    // Filter by year range and country
                    if (year < request.StartYear || year > request.EndYear ||
                        string.IsNullOrEmpty(iso3) ||
                        !request.Countries.Contains(iso3))
                        continue;

                    // Get variable value
                    if (!recordDict.ContainsKey(request.Variable))
                        continue;

                    string? valueStr = recordDict[request.Variable]?.ToString();

                    if (string.IsNullOrEmpty(valueStr) ||
                        !double.TryParse(valueStr, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
                        continue;

                    // Store data
                    foundCountries.Add(iso3);
                    timeSeriesData[iso3].Add(new YearValue { Year = year, Value = value });
                    distributionData[iso3].Add(value);
                    allValues.Add(value);

                    // Store correlation data if needed
                    if (request.CalculateCorrelations && request.CorrelationVariables != null)
                    {
                        foreach (var corrVar in request.CorrelationVariables)
                        {
                            if (recordDict.ContainsKey(corrVar))
                            {
                                string? corrValueStr = recordDict[corrVar]?.ToString();
                                if (!string.IsNullOrEmpty(corrValueStr) &&
                                    double.TryParse(corrValueStr, NumberStyles.Any, CultureInfo.InvariantCulture, out double corrValue))
                                {
                                    correlationData[corrVar].Add((value, corrValue));
                                }
                            }
                        }
                    }
                }
            }

            // Validate that we have data
            if (allValues.Count == 0)
            {
                return NotFound(new ErrorResponse(
                    "NoDataFound",
                    $"No data found for variable '{request.Variable}' in the specified countries and year range"
                ));
            }

            // Check for countries not found
            var missingCountries = request.Countries.Except(foundCountries).ToList();
            if (missingCountries.Count > 0)
            {
                _logger.LogWarning("Countries not found in data: {Countries}", string.Join(", ", missingCountries));
            }

            // Sort time series data by year for each country
            foreach (var country in timeSeriesData.Keys)
            {
                timeSeriesData[country] = timeSeriesData[country].OrderBy(yv => yv.Year).ToList();
            }

            // Calculate descriptive statistics
            var stats = CalculateStatistics(allValues);

            // Calculate correlations if requested
            Dictionary<string, double>? correlations = null;
            if (request.CalculateCorrelations && request.CorrelationVariables != null)
            {
                correlations = new Dictionary<string, double>();
                foreach (var corrVar in request.CorrelationVariables)
                {
                    if (correlationData.ContainsKey(corrVar) && correlationData[corrVar].Count > 0)
                    {
                        double correlation = CalculatePearsonCorrelation(correlationData[corrVar]);
                        correlations[corrVar] = Math.Round(correlation, 4);
                    }
                }
            }

            var response = new DescriptiveStatsResponse
            {
                Variable = request.Variable,
                Stats = stats,
                TimeSeriesData = timeSeriesData,
                DistributionData = distributionData,
                Correlations = correlations,
                YearRange = new YearRange
                {
                    StartYear = request.StartYear,
                    EndYear = request.EndYear
                }
            };

            _logger.LogInformation(
                "Successfully calculated descriptive statistics: {Observations} observations, Mean={Mean}, StdDev={StdDev}",
                stats.Observations,
                stats.Mean,
                stats.StdDev
            );

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating descriptive statistics");
            return StatusCode(500, new ErrorResponse(
                "InternalError",
                $"Error calculating descriptive statistics: {ex.Message}"
            ));
        }
    }

    /// <summary>
    /// Calculate descriptive statistics from a list of values
    /// </summary>
    private StatsSummary CalculateStatistics(List<double> values)
    {
        if (values.Count == 0)
        {
            return new StatsSummary();
        }

        // Mean
        double mean = values.Average();

        // Min and Max
        double min = values.Min();
        double max = values.Max();

        // Median
        var sortedValues = values.OrderBy(v => v).ToList();
        double median;
        int count = sortedValues.Count;
        if (count % 2 == 0)
        {
            // Even number of values - average of two middle values
            median = (sortedValues[count / 2 - 1] + sortedValues[count / 2]) / 2.0;
        }
        else
        {
            // Odd number of values - take middle value
            median = sortedValues[count / 2];
        }

        // Standard Deviation: √(Σ(x-μ)²/n)
        double sumSquaredDifferences = values.Sum(v => Math.Pow(v - mean, 2));
        double stdDev = Math.Sqrt(sumSquaredDifferences / count);

        return new StatsSummary
        {
            Mean = Math.Round(mean, 4),
            Median = Math.Round(median, 4),
            StdDev = Math.Round(stdDev, 4),
            Min = Math.Round(min, 4),
            Max = Math.Round(max, 4),
            Observations = count
        };
    }

    /// <summary>
    /// Calculate Pearson correlation coefficient
    /// Formula: r = Σ((x-x̄)(y-ȳ)) / √(Σ(x-x̄)²Σ(y-ȳ)²)
    /// </summary>
    private double CalculatePearsonCorrelation(List<(double x, double y)> values)
    {
        if (values.Count < 2)
        {
            return 0;
        }

        double meanX = values.Average(v => v.x);
        double meanY = values.Average(v => v.y);

        double sumXY = 0;
        double sumX2 = 0;
        double sumY2 = 0;

        foreach (var (x, y) in values)
        {
            double diffX = x - meanX;
            double diffY = y - meanY;

            sumXY += diffX * diffY;
            sumX2 += diffX * diffX;
            sumY2 += diffY * diffY;
        }

        // Avoid division by zero
        if (sumX2 == 0 || sumY2 == 0)
        {
            return 0;
        }

        double correlation = sumXY / Math.Sqrt(sumX2 * sumY2);

        return correlation;
    }

    /// <summary>
    /// Calculate correlation matrix for multiple variables
    /// </summary>
    /// <param name="request">Correlation matrix request parameters</param>
    /// <returns>Correlation matrix with p-values and raw data</returns>
    [HttpPost("correlations")]
    [ProducesResponseType(typeof(CorrelationMatrixResponse), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    [ProducesResponseType(typeof(ErrorResponse), 500)]
    public async Task<ActionResult<CorrelationMatrixResponse>> GetCorrelationMatrix(
        [FromBody] CorrelationMatrixRequest request)
    {
        try
        {
            _logger.LogInformation(
                "Calculating correlation matrix for variables: [{Variables}], years: {StartYear}-{EndYear}",
                string.Join(", ", request.Variables),
                request.StartYear,
                request.EndYear
            );

            // Validate input
            if (request.Variables.Count < 2)
            {
                return BadRequest(new ErrorResponse(
                    "InvalidVariables",
                    "At least 2 variables must be specified"
                ));
            }

            if (request.StartYear > request.EndYear)
            {
                return BadRequest(new ErrorResponse(
                    "InvalidYearRange",
                    "Start year must be less than or equal to end year"
                ));
            }

            // Check database path - use V5 if available
            var dbPath = _databasePath.Replace("V4_con_EWN", "V5_FULL");
            if (!System.IO.File.Exists(dbPath))
            {
                dbPath = _databasePath; // Fall back to configured path
            }

            if (!System.IO.File.Exists(dbPath))
            {
                return NotFound(new ErrorResponse(
                    "DatabaseNotFound",
                    $"Database file not found"
                ));
            }

            _logger.LogInformation("Using database: {Path}", dbPath);

            // Read CSV data
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                MissingFieldFound = null,
                BadDataFound = null
            };

            // Dictionary to store data for each variable
            var variableData = new Dictionary<string, List<double>>();
            foreach (var variable in request.Variables)
            {
                variableData[variable] = new List<double>();
            }

            var countriesUsed = new HashSet<string>();
            int validObservations = 0;

            using (var reader = new StreamReader(dbPath))
            using (var csv = new CsvReader(reader, config))
            {
                csv.Read();
                csv.ReadHeader();
                var headers = csv.HeaderRecord;

                // Validate all variables exist
                foreach (var variable in request.Variables)
                {
                    if (headers == null || !headers.Contains(variable))
                    {
                        return NotFound(new ErrorResponse(
                            "VariableNotFound",
                            $"Variable '{variable}' not found in database. Available columns include: {string.Join(", ", headers?.Take(20) ?? Array.Empty<string>())}"
                        ));
                    }
                }

                // Read all records
                var records = csv.GetRecords<dynamic>().ToList();

                foreach (var record in records)
                {
                    var recordDict = record as IDictionary<string, object>;
                    if (recordDict == null) continue;

                    // Check year filter
                    if (!recordDict.ContainsKey("year") ||
                        !int.TryParse(recordDict["year"]?.ToString(), out int year))
                        continue;

                    if (year < request.StartYear || year > request.EndYear)
                        continue;

                    // Check country filter if specified
                    string? iso3 = recordDict.ContainsKey("iso3") ? recordDict["iso3"]?.ToString() : null;
                    if (request.Countries != null && request.Countries.Count > 0)
                    {
                        if (string.IsNullOrEmpty(iso3) || !request.Countries.Contains(iso3))
                            continue;
                    }

                    // Try to read all variables for this observation
                    var values = new Dictionary<string, double>();
                    bool hasAllVariables = true;

                    foreach (var variable in request.Variables)
                    {
                        if (!recordDict.ContainsKey(variable))
                        {
                            hasAllVariables = false;
                            break;
                        }

                        string? valueStr = recordDict[variable]?.ToString();
                        if (string.IsNullOrEmpty(valueStr) ||
                            !double.TryParse(valueStr, NumberStyles.Any, CultureInfo.InvariantCulture, out double value) ||
                            double.IsNaN(value) || double.IsInfinity(value))
                        {
                            hasAllVariables = false;
                            break;
                        }

                        values[variable] = value;
                    }

                    // Only add if all variables have valid values
                    if (hasAllVariables)
                    {
                        foreach (var variable in request.Variables)
                        {
                            variableData[variable].Add(values[variable]);
                        }
                        validObservations++;
                        if (!string.IsNullOrEmpty(iso3))
                        {
                            countriesUsed.Add(iso3);
                        }
                    }
                }
            }

            if (validObservations < 2)
            {
                return NotFound(new ErrorResponse(
                    "InsufficientData",
                    $"Not enough valid observations found. Need at least 2, found {validObservations}"
                ));
            }

            _logger.LogInformation("Found {Count} valid observations for correlation analysis", validObservations);

            // Calculate correlation matrix
            int n = request.Variables.Count;
            var matrix = new double[n][];
            var pValues = new double[n][];
            var pairs = new List<CorrelationPair>();

            // Initialize all rows first
            for (int i = 0; i < n; i++)
            {
                matrix[i] = new double[n];
                pValues[i] = new double[n];
            }

            // Now calculate correlations
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i == j)
                    {
                        matrix[i][j] = 1.0;
                        pValues[i][j] = 0.0;
                    }
                    else if (j > i)
                    {
                        // Calculate correlation
                        var pairedData = variableData[request.Variables[i]]
                            .Zip(variableData[request.Variables[j]], (x, y) => (x, y))
                            .ToList();

                        double r = CalculatePearsonCorrelation(pairedData);
                        matrix[i][j] = Math.Round(r, 6);
                        matrix[j][i] = matrix[i][j];

                        // Calculate p-value using t-statistic
                        double pValue = CalculateCorrelationPValue(r, validObservations);
                        pValues[i][j] = Math.Round(pValue, 6);
                        pValues[j][i] = pValues[i][j];

                        // Add to pairs list
                        pairs.Add(new CorrelationPair
                        {
                            Variable1 = request.Variables[i],
                            Variable2 = request.Variables[j],
                            Correlation = matrix[i][j],
                            PValue = pValues[i][j],
                            IsSignificant = pValue < 0.05
                        });
                    }
                }
            }

            // Sort pairs by absolute correlation
            pairs = pairs.OrderByDescending(p => Math.Abs(p.Correlation)).ToList();

            var response = new CorrelationMatrixResponse
            {
                Variables = request.Variables,
                Matrix = matrix,
                PValues = pValues,
                Observations = validObservations,
                TopCorrelations = pairs.Take(20).ToList(),
                RawData = variableData,
                StartYear = request.StartYear,
                EndYear = request.EndYear,
                CountriesUsed = countriesUsed.OrderBy(c => c).ToList()
            };

            _logger.LogInformation(
                "Successfully calculated correlation matrix: {VarCount} variables, {Obs} observations, {Pairs} pairs",
                n, validObservations, pairs.Count
            );

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating correlation matrix");
            return StatusCode(500, new ErrorResponse(
                "InternalError",
                $"Error calculating correlation matrix: {ex.Message}"
            ));
        }
    }

    /// <summary>
    /// Calculate p-value for correlation using t-distribution approximation
    /// </summary>
    private double CalculateCorrelationPValue(double r, int n)
    {
        if (n <= 2 || Math.Abs(r) >= 1.0)
        {
            return r == 0 ? 1.0 : 0.0;
        }

        // t-statistic: t = r * sqrt((n-2) / (1-r²))
        double t = Math.Abs(r) * Math.Sqrt((n - 2) / (1 - r * r));
        int df = n - 2;

        // Approximate p-value using student's t-distribution
        // Using a simplified approximation for two-tailed test
        double x = df / (df + t * t);
        double pValue = 2 * IncompleteBeta(df / 2.0, 0.5, x);

        return Math.Min(1.0, Math.Max(0.0, pValue));
    }

    /// <summary>
    /// Incomplete beta function approximation for p-value calculation
    /// </summary>
    private double IncompleteBeta(double a, double b, double x)
    {
        if (x < 0 || x > 1) return 0;
        if (x == 0) return 0;
        if (x == 1) return 1;

        // Simple approximation using continued fraction
        double result = Math.Pow(x, a) * Math.Pow(1 - x, b) / (a * Beta(a, b));

        // Continued fraction approximation
        double sum = 1.0;
        double term = 1.0;
        for (int i = 1; i <= 100; i++)
        {
            term *= (a + i - 1) * x / (a + b + i - 1);
            sum += term;
            if (Math.Abs(term) < 1e-10) break;
        }

        return result * sum;
    }

    /// <summary>
    /// Beta function approximation
    /// </summary>
    private double Beta(double a, double b)
    {
        return Math.Exp(LogGamma(a) + LogGamma(b) - LogGamma(a + b));
    }

    /// <summary>
    /// Log gamma function approximation (Stirling's approximation)
    /// </summary>
    private double LogGamma(double x)
    {
        double[] coef = { 76.18009172947146, -86.50532032941677, 24.01409824083091,
                          -1.231739572450155, 0.1208650973866179e-2, -0.5395239384953e-5 };

        double y = x;
        double tmp = x + 5.5;
        tmp -= (x + 0.5) * Math.Log(tmp);
        double ser = 1.000000000190015;

        for (int j = 0; j < 6; j++)
        {
            y += 1.0;
            ser += coef[j] / y;
        }

        return -tmp + Math.Log(2.5066282746310005 * ser / x);
    }

    /// <summary>
    /// Get all available variables from the database
    /// </summary>
    /// <returns>List of variable names with descriptions</returns>
    [HttpGet("variables")]
    [ProducesResponseType(typeof(List<VariableInfo>), 200)]
    public async Task<IActionResult> GetAvailableVariables()
    {
        try
        {
            _logger.LogInformation("Getting available variables from database");

            var variables = new List<VariableInfo>();

            // Read header from CSV
            using (var reader = new StreamReader(_databasePath))
            using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = ",",
                MissingFieldFound = null
            }))
            {
                await csv.ReadAsync();
                csv.ReadHeader();
                var headers = csv.HeaderRecord;

                // Skip non-variable columns
                var skipColumns = new HashSet<string> { "iso3", "year", "pais", "id", "id_orig", "id_r", "codigo_baci" };

                foreach (var header in headers!)
                {
                    if (!skipColumns.Contains(header))
                    {
                        variables.Add(new VariableInfo
                        {
                            Name = header,
                            Label = GetVariableLabel(header)
                        });
                    }
                }
            }

            _logger.LogInformation($"Found {variables.Count} variables");
            return Ok(variables);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available variables");
            return StatusCode(500, new { error = "Failed to retrieve variables", details = ex.Message });
        }
    }

    private static string GetVariableLabel(string varName)
    {
        var labels = new Dictionary<string, string>
        {
            // Basic Economic Indicators
            { "Y", "GDP" },
            { "C", "Total Consumption" },
            { "GFK", "Capital Formation" },
            { "X", "Exports" },
            { "M", "Imports" },
            { "FDI", "Foreign Investment" },
            { "L", "Labor" },
            { "W", "Wages" },
            { "WS", "Wage Share" },
            { "PROD", "Productivity" },
            { "RSV", "Rate Surplus Value" },
            { "XR", "Exchange Rate" },
            { "r", "Interest Rate" },
            { "ULC", "Unit Labor Costs" },
            { "AVERAGE_WAGE", "Average Wage" },

            // SDI v2.0 Components
            { "SDI", "Synthetic Dependency Index" },
            { "SDI_v2.0", "SDI v2.0" },
            { "CD", "Commercial Dependency" },
            { "FD", "Financial Dependency" },
            { "PD", "Productive Dependency" },
            { "TD", "Technological Dependency" },
            { "ND", "Network Dependency" },
            { "DD", "Distributive Dependency" },
            { "FD_adj_v2", "Financial Dependency (Adjusted v2)" },
            { "DD_adj_v2", "Distributive Dependency (Adjusted v2)" },

            // CH Index (Currency Hierarchy)
            { "CH_index", "Currency Hierarchy Index" },
            { "CH_fc_debt_ratio", "Foreign Currency Debt Ratio" },
            { "CH_sdr_weight", "SDR Weight" },
            { "CH_swap_access", "Swap Line Access" },
            { "CH_fx_reserves", "FX Reserves Share" },

            // ESR (Economic & Social Rights)
            { "ESR_v2", "Economic & Social Rights Index v2" },
            { "ESR_life_exp", "Life Expectancy" },
            { "ESR_education_norm", "Education Index" },
            { "ESR_flfp_norm", "Female Labor Force Participation" },
            { "ESR_mmr_norm", "Maternal Mortality Ratio" },
            { "ESR_food_norm", "Food Security Index" },

            // SMC (State Monetary Capacity)
            { "SMC_index", "State Monetary Capacity Index" },
            { "SMC_mva", "Manufacturing Value Added" },
            { "SMC_gfcf_public", "Public Gross Fixed Capital Formation" },
            { "SMC_kaopen", "Capital Account Openness (KAOPEN)" },
            { "SMC_cbi", "Central Bank Independence" },
            { "SMC_fdi_regulation", "FDI Regulation Index" },
            { "SMC_monetary_sov", "Monetary Sovereignty" },

            // Trade Structure
            { "Share_High", "High-Tech Export Share" },
            { "Share_Prim", "Primary Export Share" },
            { "Share_Low", "Low-Tech Export Share" },
            { "Share_MedHigh", "Medium-High Tech Export Share" },

            // GVC Indicators
            { "GVC_Backward_Index", "GVC Backward Participation" },
            { "VAX_IN", "Value Added in Exports" },
            { "DFD_FVA", "Domestic Final Demand FVA" },
            { "FFD_DVA", "Foreign Final Demand DVA" },

            // Network Centrality
            { "degree_out", "Out-Degree Centrality" },
            { "degree_in", "In-Degree Centrality" },
            { "betweenness", "Betweenness Centrality" },
            { "closeness", "Closeness Centrality" },

            // Financial Indicators
            { "Portfolio.equity.liabilities", "Portfolio Equity Liabilities" },
            { "FDI.liabilities", "FDI Liabilities" },
            { "Debt.liabilities..portfolio.debt...other.investment.", "Debt Liabilities" },
            { "FX.Reserves.minus.gold", "FX Reserves (excl. Gold)" },
            { "Total.assets.excl..gold", "Total Assets (excl. Gold)" }
        };

        return labels.ContainsKey(varName) ? labels[varName] : varName;
    }
}

public class VariableInfo
{
    public string Name { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}

// DTOs for SDI endpoints
public class SDIDataRequest
{
    public int Year { get; set; } = 2023;
    public string Region { get; set; } = "all";
}

public class SDIDataResponse
{
    public Dictionary<string, double> CountrySDI { get; set; } = new();
    public double AverageSDI { get; set; }
    public double MaxSDI { get; set; }
    public double MinSDI { get; set; }
    public int Year { get; set; }
    public string Region { get; set; } = string.Empty;
    public int CountriesCount { get; set; }
}

public class SDITemporalRequest
{
    public string[] CountryCodes { get; set; } = Array.Empty<string>();
}

public class SDITemporalPoint
{
    public int Year { get; set; }
    public double SDI { get; set; }
}

