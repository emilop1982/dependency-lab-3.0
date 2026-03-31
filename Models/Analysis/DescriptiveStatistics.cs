namespace ResearchAutomation.Agents.Models.Analysis;

/// <summary>
/// Result of descriptive statistical analysis
/// </summary>
public class DescriptiveStatisticsResult
{
    /// <summary>
    /// Summary statistics for numeric columns
    /// </summary>
    public Dictionary<string, NumericStatistics> NumericColumns { get; set; } = new();

    /// <summary>
    /// Frequency distributions for categorical columns
    /// </summary>
    public Dictionary<string, FrequencyDistribution> CategoricalColumns { get; set; } = new();

    /// <summary>
    /// Overall dataset summary
    /// </summary>
    public DatasetSummary Summary { get; set; } = new();

    /// <summary>
    /// Cross-tabulations (if requested)
    /// </summary>
    public List<CrossTabulation> CrossTabs { get; set; } = new();

    /// <summary>
    /// Time taken for analysis
    /// </summary>
    public TimeSpan AnalysisDuration { get; set; }
}

/// <summary>
/// Statistical measures for a numeric column
/// </summary>
public class NumericStatistics
{
    public string ColumnName { get; set; } = string.Empty;
    public int Count { get; set; }
    public int MissingCount { get; set; }
    public double MissingPercentage { get; set; }

    // Central Tendency
    public double Mean { get; set; }
    public double Median { get; set; }
    public double? Mode { get; set; }

    // Dispersion
    public double StandardDeviation { get; set; }
    public double Variance { get; set; }
    public double Range { get; set; }
    public double InterquartileRange { get; set; }
    public double CoefficientOfVariation { get; set; }

    // Distribution Shape
    public double Skewness { get; set; }
    public double Kurtosis { get; set; }

    // Positional Statistics
    public double Min { get; set; }
    public double Max { get; set; }
    public double Q1 { get; set; }  // 25th percentile
    public double Q2 { get; set; }  // 50th percentile (median)
    public double Q3 { get; set; }  // 75th percentile
    public double P10 { get; set; }  // 10th percentile
    public double P90 { get; set; }  // 90th percentile

    // Additional Metrics
    public double Sum { get; set; }
    public int UniqueValues { get; set; }

    /// <summary>
    /// Whether the distribution appears normal (based on skewness and kurtosis)
    /// </summary>
    public bool AppearsNormal { get; set; }

    /// <summary>
    /// Outliers detected (using IQR method)
    /// </summary>
    public int OutlierCount { get; set; }
}

/// <summary>
/// Frequency distribution for categorical/string columns
/// </summary>
public class FrequencyDistribution
{
    public string ColumnName { get; set; } = string.Empty;
    public int Count { get; set; }
    public int MissingCount { get; set; }
    public double MissingPercentage { get; set; }
    public int UniqueValues { get; set; }

    /// <summary>
    /// Top N most frequent values with counts and percentages
    /// </summary>
    public List<FrequencyItem> TopValues { get; set; } = new();

    /// <summary>
    /// Mode (most frequent value)
    /// </summary>
    public string? Mode { get; set; }

    /// <summary>
    /// Frequency of the mode
    /// </summary>
    public int ModeFrequency { get; set; }

    /// <summary>
    /// Concentration ratio (how concentrated the values are)
    /// </summary>
    public double ConcentrationRatio { get; set; }
}

/// <summary>
/// A single frequency item
/// </summary>
public class FrequencyItem
{
    public string Value { get; set; } = string.Empty;
    public int Count { get; set; }
    public double Percentage { get; set; }
    public double CumulativePercentage { get; set; }
}

/// <summary>
/// Overall dataset summary
/// </summary>
public class DatasetSummary
{
    public int TotalRows { get; set; }
    public int TotalColumns { get; set; }
    public int NumericColumns { get; set; }
    public int CategoricalColumns { get; set; }
    public int DateTimeColumns { get; set; }
    public int BooleanColumns { get; set; }
    public double OverallMissingPercentage { get; set; }
    public long MemorySizeBytes { get; set; }

    /// <summary>
    /// Data quality assessment based on completeness
    /// </summary>
    public string QualityAssessment { get; set; } = string.Empty;
}

/// <summary>
/// Cross-tabulation between two categorical variables
/// </summary>
public class CrossTabulation
{
    public string RowVariable { get; set; } = string.Empty;
    public string ColumnVariable { get; set; } = string.Empty;

    /// <summary>
    /// Matrix of counts [row][column] -> count
    /// </summary>
    public Dictionary<string, Dictionary<string, int>> Counts { get; set; } = new();

    /// <summary>
    /// Matrix of percentages [row][column] -> percentage
    /// </summary>
    public Dictionary<string, Dictionary<string, double>> Percentages { get; set; } = new();

    /// <summary>
    /// Row totals
    /// </summary>
    public Dictionary<string, int> RowTotals { get; set; } = new();

    /// <summary>
    /// Column totals
    /// </summary>
    public Dictionary<string, int> ColumnTotals { get; set; } = new();

    /// <summary>
    /// Grand total
    /// </summary>
    public int GrandTotal { get; set; }
}

/// <summary>
/// Parameters for descriptive analysis
/// </summary>
public class DescriptiveAnalysisParameters
{
    /// <summary>
    /// Columns to analyze (null = all columns)
    /// </summary>
    public List<string>? Columns { get; set; }

    /// <summary>
    /// Include skewness and kurtosis calculations
    /// </summary>
    public bool IncludeDistributionShape { get; set; } = true;

    /// <summary>
    /// Maximum number of top values to include in frequency distributions
    /// </summary>
    public int MaxTopValues { get; set; } = 10;

    /// <summary>
    /// Threshold for treating a numeric column as categorical
    /// (if unique values &lt; threshold, treat as categorical)
    /// </summary>
    public int CategoricalThreshold { get; set; } = 20;

    /// <summary>
    /// Include cross-tabulations
    /// </summary>
    public bool IncludeCrossTabs { get; set; } = false;

    /// <summary>
    /// Pairs of columns for cross-tabulation
    /// </summary>
    public List<(string Row, string Column)> CrossTabPairs { get; set; } = new();

    /// <summary>
    /// Percentiles to calculate (in addition to standard quartiles)
    /// </summary>
    public List<double> AdditionalPercentiles { get; set; } = new();
}
