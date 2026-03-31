namespace ResearchAutomation.Agents.Models.Modeling;

/// <summary>
/// Results of panel data estimation
/// </summary>
public class PanelDataEstimationResult
{
    /// <summary>
    /// Method used (FixedEffects, RandomEffects, Between, Within, Pooled)
    /// </summary>
    public string Method { get; set; } = string.Empty;

    /// <summary>
    /// Regression coefficients
    /// </summary>
    public List<RegressionCoefficient> Coefficients { get; set; } = new();

    /// <summary>
    /// Model fit statistics
    /// </summary>
    public ModelFitStatistics FitStatistics { get; set; } = new();

    /// <summary>
    /// Panel data statistics
    /// </summary>
    public PanelDataStatistics PanelStatistics { get; set; } = new();

    /// <summary>
    /// Hausman test (if comparing FE vs RE)
    /// </summary>
    public HausmanTest? HausmanTest { get; set; }

    /// <summary>
    /// F-test for fixed effects
    /// </summary>
    public FixedEffectsTest? FixedEffectsTest { get; set; }

    /// <summary>
    /// Dependent variable name
    /// </summary>
    public string DependentVariable { get; set; } = string.Empty;

    /// <summary>
    /// Independent variable names
    /// </summary>
    public List<string> IndependentVariables { get; set; } = new();

    /// <summary>
    /// Entity (panel) variable name (e.g., "Country")
    /// </summary>
    public string EntityVariable { get; set; } = string.Empty;

    /// <summary>
    /// Time variable name (e.g., "Year")
    /// </summary>
    public string TimeVariable { get; set; } = string.Empty;

    /// <summary>
    /// Number of entities (e.g., countries)
    /// </summary>
    public int NumberOfEntities { get; set; }

    /// <summary>
    /// Time periods
    /// </summary>
    public int TimePeriods { get; set; }

    /// <summary>
    /// Total observations
    /// </summary>
    public int Observations { get; set; }

    /// <summary>
    /// Whether panel is balanced
    /// </summary>
    public bool IsBalanced { get; set; }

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
/// Panel data specific statistics
/// </summary>
public class PanelDataStatistics
{
    /// <summary>
    /// Between R-squared (variation between entities)
    /// </summary>
    public double BetweenRSquared { get; set; }

    /// <summary>
    /// Within R-squared (variation within entities)
    /// </summary>
    public double WithinRSquared { get; set; }

    /// <summary>
    /// Overall R-squared
    /// </summary>
    public double OverallRSquared { get; set; }

    /// <summary>
    /// Between variance
    /// </summary>
    public double BetweenVariance { get; set; }

    /// <summary>
    /// Within variance
    /// </summary>
    public double WithinVariance { get; set; }

    /// <summary>
    /// Theta parameter (for RE: weight on between vs within)
    /// </summary>
    public double? Theta { get; set; }

    /// <summary>
    /// Rho (fraction of variance due to entity effects)
    /// </summary>
    public double? Rho { get; set; }
}

/// <summary>
/// Hausman test for FE vs RE
/// </summary>
public class HausmanTest
{
    /// <summary>
    /// Chi-squared statistic
    /// </summary>
    public double Statistic { get; set; }

    /// <summary>
    /// P-value (H0: RE is consistent and efficient)
    /// </summary>
    public double PValue { get; set; }

    /// <summary>
    /// Degrees of freedom
    /// </summary>
    public int DegreesOfFreedom { get; set; }

    /// <summary>
    /// Whether to use Fixed Effects (reject H0)
    /// </summary>
    public bool UseFixedEffects => PValue < 0.05;

    /// <summary>
    /// Recommended estimator
    /// </summary>
    public string RecommendedEstimator => UseFixedEffects ? "Fixed Effects" : "Random Effects";

    /// <summary>
    /// Test interpretation
    /// </summary>
    public string Interpretation
    {
        get
        {
            if (PValue < 0.01) return "Strong evidence for Fixed Effects - entity effects correlated with regressors";
            if (PValue < 0.05) return "Use Fixed Effects - Random Effects is inconsistent";
            if (PValue < 0.1) return "Weak evidence against Random Effects";
            return "Random Effects preferred - more efficient and consistent";
        }
    }
}

/// <summary>
/// F-test for presence of fixed effects
/// </summary>
public class FixedEffectsTest
{
    /// <summary>
    /// F-statistic
    /// </summary>
    public double Statistic { get; set; }

    /// <summary>
    /// P-value (H0: no fixed effects, pooled OLS sufficient)
    /// </summary>
    public double PValue { get; set; }

    /// <summary>
    /// Degrees of freedom (numerator, denominator)
    /// </summary>
    public (int Numerator, int Denominator) DegreesOfFreedom { get; set; }

    /// <summary>
    /// Whether fixed effects are significant
    /// </summary>
    public bool FixedEffectsSignificant => PValue < 0.05;

    /// <summary>
    /// Test interpretation
    /// </summary>
    public string Interpretation
    {
        get
        {
            if (PValue < 0.01) return "Strong evidence for fixed effects - pooled OLS inconsistent";
            if (PValue < 0.05) return "Fixed effects are significant - use FE or RE";
            if (PValue < 0.1) return "Weak evidence of fixed effects";
            return "No evidence of fixed effects - pooled OLS may be sufficient";
        }
    }
}

/// <summary>
/// Parameters for panel data estimation
/// </summary>
public class PanelDataEstimationParameters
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
    /// Entity (panel) variable (e.g., "Country", "Firm")
    /// </summary>
    public string EntityVariable { get; set; } = string.Empty;

    /// <summary>
    /// Time variable (e.g., "Year", "Quarter")
    /// </summary>
    public string TimeVariable { get; set; } = string.Empty;

    /// <summary>
    /// Estimation method
    /// </summary>
    public PanelEstimationMethod Method { get; set; } = PanelEstimationMethod.FixedEffects;

    /// <summary>
    /// Effect type (individual, time, twoways)
    /// </summary>
    public string EffectType { get; set; } = "individual";

    /// <summary>
    /// Whether to include intercept
    /// </summary>
    public bool IncludeIntercept { get; set; } = true;

    /// <summary>
    /// Robust standard errors
    /// </summary>
    public string? RobustStandardErrors { get; set; }

    /// <summary>
    /// Cluster variable for clustered standard errors
    /// </summary>
    public string? ClusterVariable { get; set; }

    /// <summary>
    /// Whether to perform Hausman test (compares FE vs RE)
    /// </summary>
    public bool PerformHausmanTest { get; set; } = true;

    /// <summary>
    /// Whether to test for fixed effects vs pooled OLS
    /// </summary>
    public bool TestFixedEffects { get; set; } = true;

    /// <summary>
    /// Sample selection (filter expression)
    /// </summary>
    public string? SampleFilter { get; set; }
}

/// <summary>
/// Panel estimation methods
/// </summary>
public enum PanelEstimationMethod
{
    /// <summary>
    /// Fixed Effects (within estimator)
    /// </summary>
    FixedEffects,

    /// <summary>
    /// Random Effects (GLS)
    /// </summary>
    RandomEffects,

    /// <summary>
    /// Between estimator (cross-sectional)
    /// </summary>
    Between,

    /// <summary>
    /// Pooled OLS (ignores panel structure)
    /// </summary>
    Pooled,

    /// <summary>
    /// First differences
    /// </summary>
    FirstDifferences
}
