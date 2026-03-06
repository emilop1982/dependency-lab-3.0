namespace ResearchAutomation.API.Models.DTOs.Econometric;

/// <summary>
/// Response with econometric model estimation results
/// </summary>
public class ModelResultResponse
{
    /// <summary>
    /// Model ID
    /// </summary>
    public string ModelId { get; set; } = string.Empty;

    /// <summary>
    /// Model name
    /// </summary>
    public string ModelName { get; set; } = string.Empty;

    /// <summary>
    /// Model type (OLS, FixedEffects, RandomEffects, etc.)
    /// </summary>
    public string ModelType { get; set; } = string.Empty;

    /// <summary>
    /// Dependent variable
    /// </summary>
    public string DependentVariable { get; set; } = string.Empty;

    /// <summary>
    /// Independent variables
    /// </summary>
    public string[] IndependentVariables { get; set; } = Array.Empty<string>();

    /// <summary>
    /// Number of observations
    /// </summary>
    public int Observations { get; set; }

    /// <summary>
    /// R-squared
    /// </summary>
    public double RSquared { get; set; }

    /// <summary>
    /// Adjusted R-squared
    /// </summary>
    public double AdjustedRSquared { get; set; }

    /// <summary>
    /// F-statistic
    /// </summary>
    public double FStatistic { get; set; }

    /// <summary>
    /// F-statistic p-value
    /// </summary>
    public double FStatisticPValue { get; set; }

    /// <summary>
    /// Log-likelihood
    /// </summary>
    public double? LogLikelihood { get; set; }

    /// <summary>
    /// AIC (Akaike Information Criterion)
    /// </summary>
    public double? AIC { get; set; }

    /// <summary>
    /// BIC (Bayesian Information Criterion)
    /// </summary>
    public double? BIC { get; set; }

    /// <summary>
    /// Coefficient estimates
    /// </summary>
    public CoefficientEstimate[] Coefficients { get; set; } = Array.Empty<CoefficientEstimate>();

    /// <summary>
    /// Model diagnostics
    /// </summary>
    public ModelDiagnostics? Diagnostics { get; set; }

    /// <summary>
    /// Time taken to estimate
    /// </summary>
    public TimeSpan Duration { get; set; }

    /// <summary>
    /// Output file paths
    /// </summary>
    public ModelOutputFiles Files { get; set; } = new();

    /// <summary>
    /// Success message
    /// </summary>
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// Coefficient estimate with standard errors and test statistics
/// </summary>
public class CoefficientEstimate
{
    /// <summary>
    /// Variable name
    /// </summary>
    public string Variable { get; set; } = string.Empty;

    /// <summary>
    /// Coefficient value
    /// </summary>
    public double Coefficient { get; set; }

    /// <summary>
    /// Standard error
    /// </summary>
    public double StandardError { get; set; }

    /// <summary>
    /// t-statistic
    /// </summary>
    public double TStatistic { get; set; }

    /// <summary>
    /// p-value
    /// </summary>
    public double PValue { get; set; }

    /// <summary>
    /// Confidence interval lower bound
    /// </summary>
    public double ConfidenceIntervalLower { get; set; }

    /// <summary>
    /// Confidence interval upper bound
    /// </summary>
    public double ConfidenceIntervalUpper { get; set; }

    /// <summary>
    /// Significance level (*p<0.1, **p<0.05, ***p<0.01)
    /// </summary>
    public string Significance { get; set; } = string.Empty;
}

/// <summary>
/// Model diagnostic tests
/// </summary>
public class ModelDiagnostics
{
    /// <summary>
    /// Durbin-Watson statistic (autocorrelation test)
    /// </summary>
    public double? DurbinWatson { get; set; }

    /// <summary>
    /// Breusch-Pagan test for heteroskedasticity
    /// </summary>
    public TestStatistic? BreuschPagan { get; set; }

    /// <summary>
    /// Jarque-Bera test for normality
    /// </summary>
    public TestStatistic? JarqueBera { get; set; }

    /// <summary>
    /// Hausman test (for panel data)
    /// </summary>
    public TestStatistic? Hausman { get; set; }

    /// <summary>
    /// VIF (Variance Inflation Factors) for multicollinearity
    /// </summary>
    public Dictionary<string, double>? VIF { get; set; }
}

/// <summary>
/// Test statistic with p-value
/// </summary>
public class TestStatistic
{
    /// <summary>
    /// Test statistic value
    /// </summary>
    public double Statistic { get; set; }

    /// <summary>
    /// p-value
    /// </summary>
    public double PValue { get; set; }

    /// <summary>
    /// Interpretation
    /// </summary>
    public string? Interpretation { get; set; }
}

/// <summary>
/// Output file paths
/// </summary>
public class ModelOutputFiles
{
    /// <summary>
    /// Results summary CSV path
    /// </summary>
    public string? SummaryPath { get; set; }

    /// <summary>
    /// Residuals CSV path
    /// </summary>
    public string? ResidualsPath { get; set; }

    /// <summary>
    /// Predictions CSV path
    /// </summary>
    public string? PredictionsPath { get; set; }

    /// <summary>
    /// Diagnostic plots path
    /// </summary>
    public string? DiagnosticPlotsPath { get; set; }
}
