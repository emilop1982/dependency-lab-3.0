namespace ResearchAutomation.API.Models.DTOs.Descriptive;

/// <summary>
/// Response containing correlation matrix results
/// </summary>
public class CorrelationMatrixResponse
{
    /// <summary>
    /// List of variables in the matrix
    /// </summary>
    public List<string> Variables { get; set; } = new();

    /// <summary>
    /// Correlation matrix (row x column)
    /// </summary>
    public double[][] Matrix { get; set; } = Array.Empty<double[]>();

    /// <summary>
    /// P-values matrix (row x column)
    /// </summary>
    public double[][] PValues { get; set; } = Array.Empty<double[]>();

    /// <summary>
    /// Number of observations used
    /// </summary>
    public int Observations { get; set; }

    /// <summary>
    /// List of top correlation pairs
    /// </summary>
    public List<CorrelationPair> TopCorrelations { get; set; } = new();

    /// <summary>
    /// Raw data for scatter plots (variable name -> list of values)
    /// </summary>
    public Dictionary<string, List<double>> RawData { get; set; } = new();

    /// <summary>
    /// Year range used
    /// </summary>
    public int StartYear { get; set; }
    public int EndYear { get; set; }

    /// <summary>
    /// Countries included in the analysis
    /// </summary>
    public List<string> CountriesUsed { get; set; } = new();
}

/// <summary>
/// Represents a pair of correlated variables
/// </summary>
public class CorrelationPair
{
    public string Variable1 { get; set; } = string.Empty;
    public string Variable2 { get; set; } = string.Empty;
    public double Correlation { get; set; }
    public double PValue { get; set; }
    public bool IsSignificant { get; set; }
}
