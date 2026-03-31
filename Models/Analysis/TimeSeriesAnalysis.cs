namespace ResearchAutomation.Agents.Models.Analysis;

/// <summary>
/// Result of time series analysis
/// </summary>
public class TimeSeriesAnalysisResult
{
    /// <summary>
    /// Time series metrics for each variable
    /// </summary>
    public Dictionary<string, TimeSeriesMetrics> VariableMetrics { get; set; } = new();

    /// <summary>
    /// Panel data prepared for visualization (country-year format)
    /// </summary>
    public PanelDataset PanelData { get; set; } = new();

    /// <summary>
    /// Growth rate calculations
    /// </summary>
    public Dictionary<string, GrowthRateResult> GrowthRates { get; set; } = new();

    /// <summary>
    /// Moving averages calculated
    /// </summary>
    public Dictionary<string, MovingAverageResult> MovingAverages { get; set; } = new();

    /// <summary>
    /// Trend analysis results
    /// </summary>
    public Dictionary<string, TrendAnalysis> Trends { get; set; } = new();

    /// <summary>
    /// Year range in the data
    /// </summary>
    public (int Min, int Max) YearRange { get; set; }

    /// <summary>
    /// Countries/entities analyzed
    /// </summary>
    public List<string> Entities { get; set; } = new();

    /// <summary>
    /// Time taken for analysis
    /// </summary>
    public TimeSpan AnalysisDuration { get; set; }
}

/// <summary>
/// Time series metrics for a single variable
/// </summary>
public class TimeSeriesMetrics
{
    public string VariableName { get; set; } = string.Empty;
    public int Observations { get; set; }
    public int MissingObservations { get; set; }
    public double MissingPercentage { get; set; }

    /// <summary>
    /// Number of time periods (years)
    /// </summary>
    public int TimePeriods { get; set; }

    /// <summary>
    /// Number of entities (countries)
    /// </summary>
    public int Entities { get; set; }

    /// <summary>
    /// Whether the panel is balanced (all entities have all years)
    /// </summary>
    public bool IsBalancedPanel { get; set; }

    /// <summary>
    /// Average value across all observations
    /// </summary>
    public double OverallMean { get; set; }

    /// <summary>
    /// Overall standard deviation
    /// </summary>
    public double OverallStdDev { get; set; }

    /// <summary>
    /// Between-entity variation (std dev of entity means)
    /// </summary>
    public double BetweenVariation { get; set; }

    /// <summary>
    /// Within-entity variation (average std dev within entities)
    /// </summary>
    public double WithinVariation { get; set; }

    /// <summary>
    /// First-order autocorrelation (lag 1)
    /// </summary>
    public double Autocorrelation { get; set; }
}

/// <summary>
/// Growth rate calculations for a variable
/// </summary>
public class GrowthRateResult
{
    public string VariableName { get; set; } = string.Empty;

    /// <summary>
    /// Year-over-year percentage changes
    /// Format: [Country][Year] -> Growth Rate
    /// </summary>
    public Dictionary<string, Dictionary<int, double>> GrowthRates { get; set; } = new();

    /// <summary>
    /// Average growth rate by country
    /// </summary>
    public Dictionary<string, double> AverageGrowthByEntity { get; set; } = new();

    /// <summary>
    /// Overall average growth rate
    /// </summary>
    public double OverallAverageGrowth { get; set; }

    /// <summary>
    /// Volatility of growth (std dev)
    /// </summary>
    public double GrowthVolatility { get; set; }

    /// <summary>
    /// Compound Annual Growth Rate (CAGR)
    /// </summary>
    public Dictionary<string, double> CAGR { get; set; } = new();
}

/// <summary>
/// Moving average calculations
/// </summary>
public class MovingAverageResult
{
    public string VariableName { get; set; } = string.Empty;
    public int WindowSize { get; set; }

    /// <summary>
    /// Moving averages by entity and year
    /// Format: [Country][Year] -> Moving Average
    /// </summary>
    public Dictionary<string, Dictionary<int, double>> Values { get; set; } = new();

    /// <summary>
    /// Type of moving average (Simple, Exponential, Weighted)
    /// </summary>
    public string Type { get; set; } = "Simple";
}

/// <summary>
/// Trend analysis for a variable
/// </summary>
public class TrendAnalysis
{
    public string VariableName { get; set; } = string.Empty;

    /// <summary>
    /// Overall trend direction
    /// </summary>
    public TrendDirection Direction { get; set; }

    /// <summary>
    /// Strength of trend (0-1, based on R²)
    /// </summary>
    public double Strength { get; set; }

    /// <summary>
    /// Linear trend: y = slope * year + intercept
    /// </summary>
    public double Slope { get; set; }

    /// <summary>
    /// Linear trend intercept
    /// </summary>
    public double Intercept { get; set; }

    /// <summary>
    /// R-squared of linear trend
    /// </summary>
    public double RSquared { get; set; }

    /// <summary>
    /// Trend per entity
    /// </summary>
    public Dictionary<string, EntityTrend> TrendsByEntity { get; set; } = new();

    /// <summary>
    /// Whether trend is statistically significant (p < 0.05)
    /// </summary>
    public bool IsSignificant { get; set; }

    /// <summary>
    /// P-value of trend test
    /// </summary>
    public double PValue { get; set; }
}

/// <summary>
/// Trend for a specific entity
/// </summary>
public class EntityTrend
{
    public string Entity { get; set; } = string.Empty;
    public TrendDirection Direction { get; set; }
    public double Slope { get; set; }
    public double RSquared { get; set; }
}

/// <summary>
/// Trend direction
/// </summary>
public enum TrendDirection
{
    Unknown,
    Increasing,
    Decreasing,
    Stable,
    Volatile
}

/// <summary>
/// Panel dataset in long format (country-year)
/// </summary>
public class PanelDataset
{
    /// <summary>
    /// Entity identifier column name (e.g., "Country")
    /// </summary>
    public string EntityColumn { get; set; } = "Country";

    /// <summary>
    /// Time identifier column name (e.g., "Year")
    /// </summary>
    public string TimeColumn { get; set; } = "Year";

    /// <summary>
    /// Variable columns
    /// </summary>
    public List<string> VariableColumns { get; set; } = new();

    /// <summary>
    /// Panel data rows
    /// Each row: { "Country": "USA", "Year": 2020, "GDP": 21000, ... }
    /// </summary>
    public List<Dictionary<string, object?>> Rows { get; set; } = new();

    /// <summary>
    /// Unique entities
    /// </summary>
    public List<string> Entities { get; set; } = new();

    /// <summary>
    /// Unique time periods
    /// </summary>
    public List<int> TimePeriods { get; set; } = new();

    /// <summary>
    /// Whether panel is balanced
    /// </summary>
    public bool IsBalanced { get; set; }
}

/// <summary>
/// Parameters for time series analysis
/// </summary>
public class TimeSeriesParameters
{
    /// <summary>
    /// Variables to analyze (null = all numeric variables)
    /// </summary>
    public List<string>? Variables { get; set; }

    /// <summary>
    /// Entity/Country column name
    /// </summary>
    public string EntityColumn { get; set; } = "Country";

    /// <summary>
    /// Time/Year column name
    /// </summary>
    public string TimeColumn { get; set; } = "Year";

    /// <summary>
    /// Calculate growth rates
    /// </summary>
    public bool CalculateGrowthRates { get; set; } = true;

    /// <summary>
    /// Calculate moving averages
    /// </summary>
    public bool CalculateMovingAverages { get; set; } = true;

    /// <summary>
    /// Window size for moving averages
    /// </summary>
    public int MovingAverageWindow { get; set; } = 3;

    /// <summary>
    /// Type of moving average (Simple, Exponential, Weighted)
    /// </summary>
    public string MovingAverageType { get; set; } = "Simple";

    /// <summary>
    /// Perform trend analysis
    /// </summary>
    public bool AnalyzeTrends { get; set; } = true;

    /// <summary>
    /// Minimum number of observations required for trend analysis
    /// </summary>
    public int MinObservationsForTrend { get; set; } = 5;

    /// <summary>
    /// Calculate panel statistics (between/within variation)
    /// </summary>
    public bool CalculatePanelStats { get; set; } = true;

    /// <summary>
    /// Calculate autocorrelation
    /// </summary>
    public bool CalculateAutocorrelation { get; set; } = true;
}
