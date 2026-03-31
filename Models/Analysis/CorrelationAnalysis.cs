namespace ResearchAutomation.Agents.Models.Analysis;

/// <summary>
/// Result of correlation analysis
/// </summary>
public class CorrelationAnalysisResult
{
    /// <summary>
    /// Correlation matrix (Pearson by default)
    /// </summary>
    public CorrelationMatrix CorrelationMatrix { get; set; } = new();

    /// <summary>
    /// Highly correlated pairs (above threshold)
    /// </summary>
    public List<CorrelationPair> HighlyCorrelatedPairs { get; set; } = new();

    /// <summary>
    /// Multicollinearity analysis (VIF)
    /// </summary>
    public MulticollinearityAnalysis? MulticollinearityAnalysis { get; set; }

    /// <summary>
    /// Covariance matrix
    /// </summary>
    public Dictionary<string, Dictionary<string, double>> CovarianceMatrix { get; set; } = new();

    /// <summary>
    /// Variables analyzed
    /// </summary>
    public List<string> Variables { get; set; } = new();

    /// <summary>
    /// Number of observations used
    /// </summary>
    public int Observations { get; set; }

    /// <summary>
    /// Time taken for analysis
    /// </summary>
    public TimeSpan AnalysisDuration { get; set; }
}

/// <summary>
/// Correlation matrix
/// </summary>
public class CorrelationMatrix
{
    /// <summary>
    /// Variables in the matrix
    /// </summary>
    public List<string> Variables { get; set; } = new();

    /// <summary>
    /// Correlation coefficients
    /// Matrix[Variable1][Variable2] -> Correlation coefficient
    /// </summary>
    public Dictionary<string, Dictionary<string, double>> Matrix { get; set; } = new();

    /// <summary>
    /// P-values for correlations (if calculated)
    /// </summary>
    public Dictionary<string, Dictionary<string, double>>? PValues { get; set; }

    /// <summary>
    /// Correlation method (Pearson, Spearman, Kendall)
    /// </summary>
    public string Method { get; set; } = "Pearson";

    /// <summary>
    /// Data formatted for heatmap visualization
    /// </summary>
    public HeatmapData HeatmapData { get; set; } = new();
}

/// <summary>
/// Heatmap data for visualization
/// </summary>
public class HeatmapData
{
    public List<string> XLabels { get; set; } = new();
    public List<string> YLabels { get; set; } = new();
    public List<List<double>> Values { get; set; } = new();

    /// <summary>
    /// Color scale range (min, max)
    /// </summary>
    public (double Min, double Max) Range { get; set; } = (-1, 1);
}

/// <summary>
/// A pair of correlated variables
/// </summary>
public class CorrelationPair
{
    public string Variable1 { get; set; } = string.Empty;
    public string Variable2 { get; set; } = string.Empty;
    public double Correlation { get; set; }
    public double PValue { get; set; }

    /// <summary>
    /// Strength of correlation
    /// </summary>
    public CorrelationStrength Strength { get; set; }

    /// <summary>
    /// Whether correlation is statistically significant
    /// </summary>
    public bool IsSignificant { get; set; }
}

/// <summary>
/// Correlation strength classification
/// </summary>
public enum CorrelationStrength
{
    None,           // |r| < 0.3
    Weak,           // 0.3 <= |r| < 0.5
    Moderate,       // 0.5 <= |r| < 0.7
    Strong,         // 0.7 <= |r| < 0.9
    VeryStrong      // |r| >= 0.9
}

/// <summary>
/// Multicollinearity analysis results
/// </summary>
public class MulticollinearityAnalysis
{
    /// <summary>
    /// VIF (Variance Inflation Factor) for each variable
    /// </summary>
    public Dictionary<string, VIFResult> VIFResults { get; set; } = new();

    /// <summary>
    /// Variables with high VIF (> threshold)
    /// </summary>
    public List<string> ProblematicVariables { get; set; } = new();

    /// <summary>
    /// VIF threshold used (typically 5 or 10)
    /// </summary>
    public double VIFThreshold { get; set; } = 10.0;

    /// <summary>
    /// Whether multicollinearity is detected
    /// </summary>
    public bool MulticollinearityDetected { get; set; }

    /// <summary>
    /// Recommendations for dealing with multicollinearity
    /// </summary>
    public List<string> Recommendations { get; set; } = new();

    /// <summary>
    /// Condition number of correlation matrix (another multicollinearity indicator)
    /// </summary>
    public double ConditionNumber { get; set; }
}

/// <summary>
/// VIF result for a single variable
/// </summary>
public class VIFResult
{
    public string Variable { get; set; } = string.Empty;

    /// <summary>
    /// VIF value (1 / (1 - R²))
    /// </summary>
    public double VIF { get; set; }

    /// <summary>
    /// R-squared from regressing this variable on all others
    /// </summary>
    public double RSquared { get; set; }

    /// <summary>
    /// Tolerance (1 - R²)
    /// </summary>
    public double Tolerance { get; set; }

    /// <summary>
    /// Whether VIF indicates multicollinearity (VIF > threshold)
    /// </summary>
    public bool IsProblematic { get; set; }

    /// <summary>
    /// Severity level
    /// </summary>
    public VIFSeverity Severity { get; set; }
}

/// <summary>
/// VIF severity classification
/// </summary>
public enum VIFSeverity
{
    None,           // VIF < 5
    Moderate,       // 5 <= VIF < 10
    High,           // 10 <= VIF < 20
    Severe          // VIF >= 20
}

/// <summary>
/// Parameters for correlation analysis
/// </summary>
public class CorrelationParameters
{
    /// <summary>
    /// Variables to include in correlation analysis (null = all numeric variables)
    /// </summary>
    public List<string>? Variables { get; set; }

    /// <summary>
    /// Correlation method (Pearson, Spearman, Kendall)
    /// </summary>
    public string Method { get; set; } = "Pearson";

    /// <summary>
    /// Threshold for identifying highly correlated pairs
    /// </summary>
    public double HighCorrelationThreshold { get; set; } = 0.7;

    /// <summary>
    /// Calculate p-values for correlations
    /// </summary>
    public bool CalculatePValues { get; set; } = false;

    /// <summary>
    /// Calculate covariance matrix
    /// </summary>
    public bool CalculateCovariance { get; set; } = true;

    /// <summary>
    /// Perform multicollinearity analysis (VIF)
    /// </summary>
    public bool AnalyzeMulticollinearity { get; set; } = true;

    /// <summary>
    /// VIF threshold for identifying problematic variables
    /// </summary>
    public double VIFThreshold { get; set; } = 10.0;

    /// <summary>
    /// Minimum observations required for correlation
    /// </summary>
    public int MinObservations { get; set; } = 10;

    /// <summary>
    /// How to handle missing values (Pairwise, Listwise)
    /// </summary>
    public string MissingValueHandling { get; set; } = "Pairwise";

    /// <summary>
    /// Generate heatmap data for visualization
    /// </summary>
    public bool GenerateHeatmapData { get; set; } = true;
}
