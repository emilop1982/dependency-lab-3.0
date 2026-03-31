namespace ResearchAutomation.Agents.Models.Modeling;

/// <summary>
/// Results of an OLS regression
/// </summary>
public class OLSRegressionResult
{
    /// <summary>
    /// Regression coefficients
    /// </summary>
    public List<RegressionCoefficient> Coefficients { get; set; } = new();

    /// <summary>
    /// Model fit statistics
    /// </summary>
    public ModelFitStatistics FitStatistics { get; set; } = new();

    /// <summary>
    /// Residual diagnostics
    /// </summary>
    public ResidualDiagnostics Residuals { get; set; } = new();

    /// <summary>
    /// Dependent variable name
    /// </summary>
    public string DependentVariable { get; set; } = string.Empty;

    /// <summary>
    /// Independent variable names
    /// </summary>
    public List<string> IndependentVariables { get; set; } = new();

    /// <summary>
    /// Number of observations
    /// </summary>
    public int Observations { get; set; }

    /// <summary>
    /// Degrees of freedom
    /// </summary>
    public int DegreesOfFreedom { get; set; }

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
/// A single regression coefficient with statistics
/// </summary>
public class RegressionCoefficient
{
    /// <summary>
    /// Variable name (or "Intercept")
    /// </summary>
    public string Variable { get; set; } = string.Empty;

    /// <summary>
    /// Estimated coefficient value
    /// </summary>
    public double Estimate { get; set; }

    /// <summary>
    /// Standard error of the estimate
    /// </summary>
    public double StandardError { get; set; }

    /// <summary>
    /// T-statistic
    /// </summary>
    public double TStatistic { get; set; }

    /// <summary>
    /// P-value for significance test
    /// </summary>
    public double PValue { get; set; }

    /// <summary>
    /// Lower bound of 95% confidence interval
    /// </summary>
    public double ConfidenceIntervalLower { get; set; }

    /// <summary>
    /// Upper bound of 95% confidence interval
    /// </summary>
    public double ConfidenceIntervalUpper { get; set; }

    /// <summary>
    /// Whether the coefficient is statistically significant at 5% level
    /// </summary>
    public bool IsSignificant => PValue < 0.05;

    /// <summary>
    /// Significance stars (***=0.001, **=0.01, *=0.05, .=0.1)
    /// </summary>
    public string SignificanceStars
    {
        get
        {
            if (PValue < 0.001) return "***";
            if (PValue < 0.01) return "**";
            if (PValue < 0.05) return "*";
            if (PValue < 0.1) return ".";
            return "";
        }
    }
}

/// <summary>
/// Model fit statistics
/// </summary>
public class ModelFitStatistics
{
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
    /// P-value for F-statistic
    /// </summary>
    public double FStatisticPValue { get; set; }

    /// <summary>
    /// Residual standard error
    /// </summary>
    public double ResidualStandardError { get; set; }

    /// <summary>
    /// Log-likelihood
    /// </summary>
    public double? LogLikelihood { get; set; }

    /// <summary>
    /// Akaike Information Criterion
    /// </summary>
    public double? AIC { get; set; }

    /// <summary>
    /// Bayesian Information Criterion
    /// </summary>
    public double? BIC { get; set; }

    /// <summary>
    /// Whether the model is statistically significant (F-test)
    /// </summary>
    public bool IsSignificant => FStatisticPValue < 0.05;
}

/// <summary>
/// Residual diagnostics
/// </summary>
public class ResidualDiagnostics
{
    /// <summary>
    /// Minimum residual
    /// </summary>
    public double Min { get; set; }

    /// <summary>
    /// First quartile of residuals
    /// </summary>
    public double Q1 { get; set; }

    /// <summary>
    /// Median residual
    /// </summary>
    public double Median { get; set; }

    /// <summary>
    /// Third quartile of residuals
    /// </summary>
    public double Q3 { get; set; }

    /// <summary>
    /// Maximum residual
    /// </summary>
    public double Max { get; set; }

    /// <summary>
    /// Mean of residuals (should be close to 0)
    /// </summary>
    public double Mean { get; set; }

    /// <summary>
    /// Standard deviation of residuals
    /// </summary>
    public double StandardDeviation { get; set; }
}

/// <summary>
/// Parameters for OLS estimation
/// </summary>
public class OLSEstimationParameters
{
    /// <summary>
    /// Dependent variable (Y)
    /// </summary>
    public string DependentVariable { get; set; } = string.Empty;

    /// <summary>
    /// Independent variables (X)
    /// </summary>
    public List<string> IndependentVariables { get; set; } = new();

    /// <summary>
    /// Whether to include intercept
    /// </summary>
    public bool IncludeIntercept { get; set; } = true;

    /// <summary>
    /// Robust standard errors (HC0, HC1, HC2, HC3)
    /// </summary>
    public string? RobustStandardErrors { get; set; }

    /// <summary>
    /// Cluster variable for clustered standard errors
    /// </summary>
    public string? ClusterVariable { get; set; }

    /// <summary>
    /// Confidence level for confidence intervals (default 0.95)
    /// </summary>
    public double ConfidenceLevel { get; set; } = 0.95;

    /// <summary>
    /// Sample selection (filter expression)
    /// </summary>
    public string? SampleFilter { get; set; }

    /// <summary>
    /// Weights variable for weighted least squares
    /// </summary>
    public string? WeightsVariable { get; set; }
}

/// <summary>
/// Specification for regression equation
/// </summary>
public class RegressionSpecification
{
    /// <summary>
    /// Name of the specification
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Dependent variable
    /// </summary>
    public string DependentVariable { get; set; } = string.Empty;

    /// <summary>
    /// Independent variables
    /// </summary>
    public List<string> IndependentVariables { get; set; } = new();

    /// <summary>
    /// Fixed effects variables (for panel data)
    /// </summary>
    public List<string>? FixedEffects { get; set; }

    /// <summary>
    /// Controls to include
    /// </summary>
    public List<string>? Controls { get; set; }

    /// <summary>
    /// Build formula string for R
    /// </summary>
    public string ToRFormula()
    {
        var rightSide = string.Join(" + ", IndependentVariables);
        if (Controls != null && Controls.Any())
        {
            rightSide += " + " + string.Join(" + ", Controls);
        }
        return $"{DependentVariable} ~ {rightSide}";
    }
}
