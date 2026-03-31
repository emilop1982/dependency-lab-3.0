namespace ResearchAutomation.API.Models.DTOs.SRO;

/// <summary>
/// Response containing SRO data for requested countries and levels
/// </summary>
public class SRODataResponse
{
    /// <summary>
    /// Year of the data
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// SRO data by country
    /// </summary>
    public List<CountrySROData> Countries { get; set; } = new();

    /// <summary>
    /// Summary statistics
    /// </summary>
    public SROSummaryStats Summary { get; set; } = new();

    /// <summary>
    /// Metadata about the request
    /// </summary>
    public SROMetadata Metadata { get; set; } = new();
}

/// <summary>
/// SRO data for a single country
/// </summary>
public class CountrySROData
{
    /// <summary>
    /// Country name
    /// </summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>
    /// ISO3 country code
    /// </summary>
    public string ISO3 { get; set; } = string.Empty;

    /// <summary>
    /// Year of the data
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// L1: Material Foundations (Health, Food, Water)
    /// </summary>
    public Dictionary<string, object?> L1 { get; set; } = new();

    /// <summary>
    /// L2: Transformation Capacity (Energy, Transport, Digital)
    /// </summary>
    public Dictionary<string, object?> L2 { get; set; } = new();

    /// <summary>
    /// L3: Human Capital (Education, Innovation, Demographics)
    /// </summary>
    public Dictionary<string, object?> L3 { get; set; } = new();

    /// <summary>
    /// L4: Social Cohesion (Inequality, Labor, Urbanization)
    /// </summary>
    public Dictionary<string, object?> L4 { get; set; } = new();

    /// <summary>
    /// Sup: Supplementary indicators (Environment, Gender, Migration)
    /// </summary>
    public Dictionary<string, object?> Sup { get; set; } = new();
}

/// <summary>
/// Summary statistics for SRO data
/// </summary>
public class SROSummaryStats
{
    /// <summary>
    /// Total number of countries in response
    /// </summary>
    public int TotalCountries { get; set; }

    /// <summary>
    /// Total number of variables in response
    /// </summary>
    public int TotalVariables { get; set; }

    /// <summary>
    /// Data coverage percentage
    /// </summary>
    public double CoveragePercent { get; set; }

    /// <summary>
    /// Available levels in the data
    /// </summary>
    public List<string> AvailableLevels { get; set; } = new();
}

/// <summary>
/// Metadata about the SRO request
/// </summary>
public class SROMetadata
{
    /// <summary>
    /// Source file path
    /// </summary>
    public string Source { get; set; } = string.Empty;

    /// <summary>
    /// Total observations in the database
    /// </summary>
    public int TotalObservations { get; set; }

    /// <summary>
    /// Data period (min-max years)
    /// </summary>
    public string DataPeriod { get; set; } = string.Empty;

    /// <summary>
    /// Timestamp of the request
    /// </summary>
    public DateTime RequestTime { get; set; }
}

/// <summary>
/// Time series data response for SRO
/// </summary>
public class SROTimeSeriesResponse
{
    /// <summary>
    /// Country code
    /// </summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>
    /// ISO3 country code
    /// </summary>
    public string ISO3 { get; set; } = string.Empty;

    /// <summary>
    /// Variable name
    /// </summary>
    public string Variable { get; set; } = string.Empty;

    /// <summary>
    /// SRO level (L1, L2, L3, L4, Sup)
    /// </summary>
    public string Level { get; set; } = string.Empty;

    /// <summary>
    /// Category (Health, Energy, Education, etc.)
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Time series data points
    /// </summary>
    public List<TimeSeriesPoint> Data { get; set; } = new();
}

/// <summary>
/// Single time series data point
/// </summary>
public class TimeSeriesPoint
{
    /// <summary>
    /// Year
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Value
    /// </summary>
    public double? Value { get; set; }
}
