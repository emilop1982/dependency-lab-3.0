namespace ResearchAutomation.Agents.Models.Modeling;

/// <summary>
/// Results of GMM estimation for dynamic panel data
/// </summary>
public class GMMEstimationResult
{
    /// <summary>
    /// GMM method used (Arellano-Bond, Blundell-Bond)
    /// </summary>
    public string Method { get; set; } = string.Empty;

    /// <summary>
    /// Regression coefficients
    /// </summary>
    public List<RegressionCoefficient> Coefficients { get; set; } = new();

    /// <summary>
    /// Sargan test of overidentifying restrictions
    /// </summary>
    public SarganTest? SarganTest { get; set; }

    /// <summary>
    /// Arellano-Bond test for autocorrelation (AR1, AR2)
    /// </summary>
    public ArellanoBondTests? AutocorrelationTests { get; set; }

    /// <summary>
    /// Wald test for joint significance
    /// </summary>
    public WaldTest? WaldTest { get; set; }

    /// <summary>
    /// Dependent variable name
    /// </summary>
    public string DependentVariable { get; set; } = string.Empty;

    /// <summary>
    /// Independent variables (excluding lags)
    /// </summary>
    public List<string> IndependentVariables { get; set; } = new();

    /// <summary>
    /// Number of lags of dependent variable included
    /// </summary>
    public int DependentVariableLags { get; set; }

    /// <summary>
    /// Entity (panel) variable name
    /// </summary>
    public string EntityVariable { get; set; } = string.Empty;

    /// <summary>
    /// Time variable name
    /// </summary>
    public string TimeVariable { get; set; } = string.Empty;

    /// <summary>
    /// Number of entities
    /// </summary>
    public int NumberOfEntities { get; set; }

    /// <summary>
    /// Number of time periods
    /// </summary>
    public int TimePeriods { get; set; }

    /// <summary>
    /// Total observations
    /// </summary>
    public int Observations { get; set; }

    /// <summary>
    /// Number of instruments used
    /// </summary>
    public int NumberOfInstruments { get; set; }

    /// <summary>
    /// GMM transformation applied
    /// </summary>
    public string Transformation { get; set; } = string.Empty;

    /// <summary>
    /// Whether one-step or two-step GMM
    /// </summary>
    public string EstimationMethod { get; set; } = string.Empty;

    /// <summary>
    /// Regression equation as string
    /// </summary>
    public string Equation { get; set; } = string.Empty;

    /// <summary>
    /// R script that was executed
    /// </summary>
    public string RScript { get; set; } = string.Empty;

    /// <summary>
    /// Raw R output
    /// </summary>
    public string RawOutput { get; set; } = string.Empty;
}

/// <summary>
/// Arellano-Bond tests for autocorrelation in first-differenced residuals
/// </summary>
public class ArellanoBondTests
{
    /// <summary>
    /// AR(1) test statistic
    /// </summary>
    public double AR1Statistic { get; set; }

    /// <summary>
    /// AR(1) p-value (H0: no first-order autocorrelation)
    /// Expected to reject for first-differenced residuals
    /// </summary>
    public double AR1PValue { get; set; }

    /// <summary>
    /// AR(2) test statistic
    /// </summary>
    public double AR2Statistic { get; set; }

    /// <summary>
    /// AR(2) p-value (H0: no second-order autocorrelation)
    /// Should NOT reject - indicates valid instruments
    /// </summary>
    public double AR2PValue { get; set; }

    /// <summary>
    /// Whether AR(1) is detected (expected)
    /// </summary>
    public bool AR1Detected => AR1PValue < 0.05;

    /// <summary>
    /// Whether AR(2) is detected (problematic)
    /// </summary>
    public bool AR2Detected => AR2PValue < 0.05;

    /// <summary>
    /// Whether instruments appear valid
    /// </summary>
    public bool InstrumentsValid => !AR2Detected;

    /// <summary>
    /// Interpretation of tests
    /// </summary>
    public string Interpretation
    {
        get
        {
            if (AR2Detected)
            {
                return "AR(2) detected - instruments may be invalid or model misspecified";
            }
            if (AR1Detected)
            {
                return "AR(1) detected (expected), AR(2) not detected - instruments appear valid";
            }
            return "No AR(1) or AR(2) detected - unusual pattern, check specification";
        }
    }
}

/// <summary>
/// Wald test for joint significance of coefficients
/// </summary>
public class WaldTest
{
    /// <summary>
    /// Wald chi-squared statistic
    /// </summary>
    public double Statistic { get; set; }

    /// <summary>
    /// P-value (H0: all coefficients = 0)
    /// </summary>
    public double PValue { get; set; }

    /// <summary>
    /// Degrees of freedom
    /// </summary>
    public int DegreesOfFreedom { get; set; }

    /// <summary>
    /// Whether model is jointly significant
    /// </summary>
    public bool IsSignificant => PValue < 0.05;

    /// <summary>
    /// Interpretation
    /// </summary>
    public string Interpretation
    {
        get
        {
            if (PValue < 0.01) return "Strong evidence of joint significance";
            if (PValue < 0.05) return "Model is jointly significant";
            if (PValue < 0.1) return "Weak evidence of joint significance";
            return "Model not jointly significant";
        }
    }
}

/// <summary>
/// Parameters for GMM estimation
/// </summary>
public class GMMEstimationParameters
{
    /// <summary>
    /// Dependent variable (Y)
    /// </summary>
    public string DependentVariable { get; set; } = string.Empty;

    /// <summary>
    /// Independent variables (X) - excluding lags
    /// </summary>
    public List<string> IndependentVariables { get; set; } = new();

    /// <summary>
    /// Entity (panel) variable (e.g., "Country", "Firm")
    /// </summary>
    public string EntityVariable { get; set; } = string.Empty;

    /// <summary>
    /// Time variable (e.g., "Year", "Quarter")
    /// </summary>
    public string TimeVariable { get; set; } = string.Empty;

    /// <summary>
    /// GMM method to use
    /// </summary>
    public GMMMethod Method { get; set; } = GMMMethod.ArellanoBond;

    /// <summary>
    /// Number of lags of dependent variable to include
    /// </summary>
    public int DependentVariableLags { get; set; } = 1;

    /// <summary>
    /// Minimum lag depth for GMM instruments (default: 2)
    /// </summary>
    public int MinimumLagDepth { get; set; } = 2;

    /// <summary>
    /// Maximum lag depth for GMM instruments (null = use all available)
    /// </summary>
    public int? MaximumLagDepth { get; set; }

    /// <summary>
    /// Whether to use one-step or two-step GMM
    /// </summary>
    public bool TwoStep { get; set; } = true;

    /// <summary>
    /// Whether to use robust (Windmeijer corrected) standard errors
    /// Only applicable for two-step GMM
    /// </summary>
    public bool RobustStandardErrors { get; set; } = true;

    /// <summary>
    /// Whether to collapse instrument matrix (reduces instrument count)
    /// </summary>
    public bool CollapseInstruments { get; set; } = false;

    /// <summary>
    /// Endogenous variables that need GMM-style instruments
    /// If empty, all independent variables treated as predetermined
    /// </summary>
    public List<string> EndogenousVariables { get; set; } = new();

    /// <summary>
    /// Predetermined variables (can use shorter lags as instruments)
    /// </summary>
    public List<string> PredeterminedVariables { get; set; } = new();

    /// <summary>
    /// Sample selection (filter expression)
    /// </summary>
    public string? SampleFilter { get; set; }

    /// <summary>
    /// Whether to perform diagnostic tests
    /// </summary>
    public bool PerformDiagnosticTests { get; set; } = true;
}

/// <summary>
/// GMM estimation methods
/// </summary>
public enum GMMMethod
{
    /// <summary>
    /// Arellano-Bond (1991) difference GMM
    /// First-differences transformation to eliminate fixed effects
    /// </summary>
    ArellanoBond,

    /// <summary>
    /// Blundell-Bond (1998) system GMM
    /// Combines levels and first-differences equations
    /// More efficient when series are persistent
    /// </summary>
    BlundellBond
}
