namespace ResearchAutomation.API.Models.DTOs.Descriptive;

/// <summary>
/// Response DTO for Descriptive Statistics analysis
/// </summary>
public class DescriptiveStatsResponse
{
    /// <summary>
    /// Variable analyzed
    /// </summary>
    public string Variable { get; set; } = string.Empty;

    /// <summary>
    /// Statistical summary
    /// </summary>
    public StatsSummary Stats { get; set; } = new();

    /// <summary>
    /// Time series data for each country
    /// Dictionary: CountryISO3 -> List of {Year, Value}
    /// </summary>
    public Dictionary<string, List<YearValue>> TimeSeriesData { get; set; } = new();

    /// <summary>
    /// Distribution data for box plots (all years combined)
    /// Dictionary: CountryISO3 -> List of values
    /// </summary>
    public Dictionary<string, List<double>> DistributionData { get; set; } = new();

    /// <summary>
    /// Correlation matrix (if requested)
    /// Dictionary: Variable -> Correlation coefficient
    /// </summary>
    public Dictionary<string, double>? Correlations { get; set; }

    /// <summary>
    /// Year range analyzed
    /// </summary>
    public YearRange YearRange { get; set; } = new();
}

public class StatsSummary
{
    public double Mean { get; set; }
    public double Median { get; set; }
    public double StdDev { get; set; }
    public double Min { get; set; }
    public double Max { get; set; }
    public int Observations { get; set; }
}

public class YearValue
{
    public int Year { get; set; }
    public double Value { get; set; }
}

public class YearRange
{
    public int StartYear { get; set; }
    public int EndYear { get; set; }
}
