namespace ResearchAutomation.Agents.Models.Modeling;

/// <summary>
/// Results of econometric diagnostic tests
/// </summary>
public class DiagnosticTestsResult
{
    /// <summary>
    /// Heteroskedasticity tests
    /// </summary>
    public HeteroskedasticityTests HeteroskedasticityTests { get; set; } = new();

    /// <summary>
    /// Autocorrelation tests
    /// </summary>
    public AutocorrelationTests AutocorrelationTests { get; set; } = new();

    /// <summary>
    /// Normality tests
    /// </summary>
    public NormalityTests NormalityTests { get; set; } = new();

    /// <summary>
    /// Specification tests
    /// </summary>
    public SpecificationTests SpecificationTests { get; set; } = new();

    /// <summary>
    /// Multicollinearity diagnostics (VIF)
    /// </summary>
    public MulticollinearityDiagnostics? MulticollinearityDiagnostics { get; set; }

    /// <summary>
    /// Overall assessment
    /// </summary>
    public DiagnosticAssessment Assessment { get; set; } = new();

    /// <summary>
    /// Model that was tested
    /// </summary>
    public string ModelSummary { get; set; } = string.Empty;

    /// <summary>
    /// Number of observations
    /// </summary>
    public int Observations { get; set; }
}

/// <summary>
/// Heteroskedasticity tests
/// </summary>
public class HeteroskedasticityTests
{
    /// <summary>
    /// Breusch-Pagan test
    /// </summary>
    public BreuschPaganTest? BreuschPaganTest { get; set; }

    /// <summary>
    /// White test
    /// </summary>
    public WhiteTest? WhiteTest { get; set; }

    /// <summary>
    /// Overall assessment
    /// </summary>
    public bool HeteroskedasticityDetected
    {
        get
        {
            var bpDetected = BreuschPaganTest?.HeteroskedasticityDetected ?? false;
            var whiteDetected = WhiteTest?.HeteroskedasticityDetected ?? false;
            return bpDetected || whiteDetected;
        }
    }
}

/// <summary>
/// Breusch-Pagan test for heteroskedasticity
/// </summary>
public class BreuschPaganTest
{
    /// <summary>
    /// Test statistic (Chi-squared)
    /// </summary>
    public double Statistic { get; set; }

    /// <summary>
    /// P-value (H0: homoskedasticity)
    /// </summary>
    public double PValue { get; set; }

    /// <summary>
    /// Degrees of freedom
    /// </summary>
    public int DegreesOfFreedom { get; set; }

    /// <summary>
    /// Whether heteroskedasticity is detected
    /// </summary>
    public bool HeteroskedasticityDetected => PValue < 0.05;

    /// <summary>
    /// Test interpretation
    /// </summary>
    public string Interpretation
    {
        get
        {
            if (PValue < 0.01) return "Strong evidence of heteroskedasticity - use robust standard errors";
            if (PValue < 0.05) return "Heteroskedasticity detected - consider robust standard errors";
            if (PValue < 0.1) return "Weak evidence of heteroskedasticity";
            return "No evidence of heteroskedasticity";
        }
    }
}

/// <summary>
/// White test for heteroskedasticity
/// </summary>
public class WhiteTest
{
    /// <summary>
    /// Test statistic (Chi-squared)
    /// </summary>
    public double Statistic { get; set; }

    /// <summary>
    /// P-value (H0: homoskedasticity)
    /// </summary>
    public double PValue { get; set; }

    /// <summary>
    /// Degrees of freedom
    /// </summary>
    public int DegreesOfFreedom { get; set; }

    /// <summary>
    /// Whether heteroskedasticity is detected
    /// </summary>
    public bool HeteroskedasticityDetected => PValue < 0.05;
}

/// <summary>
/// Autocorrelation tests
/// </summary>
public class AutocorrelationTests
{
    /// <summary>
    /// Durbin-Watson test
    /// </summary>
    public DurbinWatsonTest? DurbinWatsonTest { get; set; }

    /// <summary>
    /// Breusch-Godfrey test
    /// </summary>
    public BreuschGodfreyTest? BreuschGodfreyTest { get; set; }

    /// <summary>
    /// Overall assessment
    /// </summary>
    public bool AutocorrelationDetected
    {
        get
        {
            var dwDetected = DurbinWatsonTest?.AutocorrelationDetected ?? false;
            var bgDetected = BreuschGodfreyTest?.AutocorrelationDetected ?? false;
            return dwDetected || bgDetected;
        }
    }
}

/// <summary>
/// Durbin-Watson test for first-order autocorrelation
/// </summary>
public class DurbinWatsonTest
{
    /// <summary>
    /// DW statistic (ranges from 0 to 4, 2 = no autocorrelation)
    /// </summary>
    public double Statistic { get; set; }

    /// <summary>
    /// P-value
    /// </summary>
    public double? PValue { get; set; }

    /// <summary>
    /// Whether autocorrelation is detected
    /// </summary>
    public bool AutocorrelationDetected
    {
        get
        {
            // DW < 1.5 or DW > 2.5 suggests autocorrelation
            return Statistic < 1.5 || Statistic > 2.5;
        }
    }

    /// <summary>
    /// Type of autocorrelation detected
    /// </summary>
    public string AutocorrelationType
    {
        get
        {
            if (Statistic < 1.5) return "Positive autocorrelation";
            if (Statistic > 2.5) return "Negative autocorrelation";
            return "No autocorrelation";
        }
    }

    /// <summary>
    /// Interpretation
    /// </summary>
    public string Interpretation
    {
        get
        {
            if (Statistic < 1.0) return "Strong positive autocorrelation - results unreliable";
            if (Statistic < 1.5) return "Positive autocorrelation detected";
            if (Statistic > 3.0) return "Strong negative autocorrelation";
            if (Statistic > 2.5) return "Negative autocorrelation detected";
            return "No significant autocorrelation";
        }
    }
}

/// <summary>
/// Breusch-Godfrey test for higher-order autocorrelation
/// </summary>
public class BreuschGodfreyTest
{
    /// <summary>
    /// Test statistic (LM statistic)
    /// </summary>
    public double Statistic { get; set; }

    /// <summary>
    /// P-value (H0: no autocorrelation)
    /// </summary>
    public double PValue { get; set; }

    /// <summary>
    /// Order of autocorrelation tested
    /// </summary>
    public int Order { get; set; }

    /// <summary>
    /// Degrees of freedom
    /// </summary>
    public int DegreesOfFreedom { get; set; }

    /// <summary>
    /// Whether autocorrelation is detected
    /// </summary>
    public bool AutocorrelationDetected => PValue < 0.05;

    /// <summary>
    /// Interpretation
    /// </summary>
    public string Interpretation
    {
        get
        {
            if (PValue < 0.01) return $"Strong evidence of autocorrelation up to order {Order}";
            if (PValue < 0.05) return $"Autocorrelation detected up to order {Order}";
            if (PValue < 0.1) return "Weak evidence of autocorrelation";
            return "No evidence of autocorrelation";
        }
    }
}

/// <summary>
/// Normality tests
/// </summary>
public class NormalityTests
{
    /// <summary>
    /// Jarque-Bera test
    /// </summary>
    public JarqueBeraTest? JarqueBeraTest { get; set; }

    /// <summary>
    /// Shapiro-Wilk test
    /// </summary>
    public ShapiroWilkTest? ShapiroWilkTest { get; set; }

    /// <summary>
    /// Overall assessment
    /// </summary>
    public bool NormalityViolated
    {
        get
        {
            var jbViolated = JarqueBeraTest?.NormalityViolated ?? false;
            var swViolated = ShapiroWilkTest?.NormalityViolated ?? false;
            return jbViolated || swViolated;
        }
    }
}

/// <summary>
/// Jarque-Bera test for normality of residuals
/// </summary>
public class JarqueBeraTest
{
    /// <summary>
    /// Test statistic
    /// </summary>
    public double Statistic { get; set; }

    /// <summary>
    /// P-value (H0: normality)
    /// </summary>
    public double PValue { get; set; }

    /// <summary>
    /// Skewness of residuals
    /// </summary>
    public double Skewness { get; set; }

    /// <summary>
    /// Kurtosis of residuals
    /// </summary>
    public double Kurtosis { get; set; }

    /// <summary>
    /// Whether normality is violated
    /// </summary>
    public bool NormalityViolated => PValue < 0.05;

    /// <summary>
    /// Interpretation
    /// </summary>
    public string Interpretation
    {
        get
        {
            if (PValue < 0.01) return "Strong evidence residuals are not normal";
            if (PValue < 0.05) return "Residuals not normally distributed";
            if (PValue < 0.1) return "Weak evidence of non-normality";
            return "Residuals appear normally distributed";
        }
    }
}

/// <summary>
/// Shapiro-Wilk test for normality
/// </summary>
public class ShapiroWilkTest
{
    /// <summary>
    /// W statistic
    /// </summary>
    public double Statistic { get; set; }

    /// <summary>
    /// P-value (H0: normality)
    /// </summary>
    public double PValue { get; set; }

    /// <summary>
    /// Whether normality is violated
    /// </summary>
    public bool NormalityViolated => PValue < 0.05;
}

/// <summary>
/// Specification tests
/// </summary>
public class SpecificationTests
{
    /// <summary>
    /// RESET test for functional form
    /// </summary>
    public ResetTest? ResetTest { get; set; }

    /// <summary>
    /// Overall assessment
    /// </summary>
    public bool MisspecificationDetected => ResetTest?.MisspecificationDetected ?? false;
}

/// <summary>
/// RESET test for functional form misspecification
/// </summary>
public class ResetTest
{
    /// <summary>
    /// F-statistic
    /// </summary>
    public double Statistic { get; set; }

    /// <summary>
    /// P-value (H0: correct specification)
    /// </summary>
    public double PValue { get; set; }

    /// <summary>
    /// Degrees of freedom (numerator, denominator)
    /// </summary>
    public (int Numerator, int Denominator) DegreesOfFreedom { get; set; }

    /// <summary>
    /// Whether misspecification is detected
    /// </summary>
    public bool MisspecificationDetected => PValue < 0.05;

    /// <summary>
    /// Interpretation
    /// </summary>
    public string Interpretation
    {
        get
        {
            if (PValue < 0.01) return "Strong evidence of misspecification - consider alternative functional form";
            if (PValue < 0.05) return "Misspecification detected - model may be incomplete";
            if (PValue < 0.1) return "Weak evidence of misspecification";
            return "No evidence of misspecification";
        }
    }
}

/// <summary>
/// Multicollinearity diagnostics
/// </summary>
public class MulticollinearityDiagnostics
{
    /// <summary>
    /// VIF values for each variable
    /// </summary>
    public Dictionary<string, double> VIFValues { get; set; } = new();

    /// <summary>
    /// Average VIF
    /// </summary>
    public double AverageVIF { get; set; }

    /// <summary>
    /// Maximum VIF
    /// </summary>
    public double MaxVIF { get; set; }

    /// <summary>
    /// Variables with high VIF (> 10)
    /// </summary>
    public List<string> ProblematicVariables { get; set; } = new();

    /// <summary>
    /// Whether multicollinearity is detected
    /// </summary>
    public bool MulticollinearityDetected => MaxVIF > 10 || ProblematicVariables.Any();

    /// <summary>
    /// Severity assessment
    /// </summary>
    public string Severity
    {
        get
        {
            if (MaxVIF >= 20) return "Severe multicollinearity";
            if (MaxVIF >= 10) return "High multicollinearity";
            if (MaxVIF >= 5) return "Moderate multicollinearity";
            return "No concerning multicollinearity";
        }
    }
}

/// <summary>
/// Overall diagnostic assessment
/// </summary>
public class DiagnosticAssessment
{
    /// <summary>
    /// List of issues detected
    /// </summary>
    public List<string> IssuesDetected { get; set; } = new();

    /// <summary>
    /// List of recommendations
    /// </summary>
    public List<string> Recommendations { get; set; } = new();

    /// <summary>
    /// Overall severity (0 = no issues, 3 = severe issues)
    /// </summary>
    public int Severity { get; set; }

    /// <summary>
    /// Whether model passes all diagnostic tests
    /// </summary>
    public bool PassesDiagnostics => Severity == 0;

    /// <summary>
    /// Summary assessment
    /// </summary>
    public string Summary
    {
        get
        {
            if (Severity == 0) return "Model passes all diagnostic tests";
            if (Severity == 1) return "Minor issues detected - model likely reliable";
            if (Severity == 2) return "Moderate issues detected - results should be interpreted with caution";
            return "Severe issues detected - results may be unreliable";
        }
    }
}

/// <summary>
/// Parameters for diagnostic tests
/// </summary>
public class DiagnosticTestsParameters
{
    /// <summary>
    /// Perform heteroskedasticity tests
    /// </summary>
    public bool TestHeteroskedasticity { get; set; } = true;

    /// <summary>
    /// Perform autocorrelation tests
    /// </summary>
    public bool TestAutocorrelation { get; set; } = true;

    /// <summary>
    /// Perform normality tests
    /// </summary>
    public bool TestNormality { get; set; } = true;

    /// <summary>
    /// Perform specification tests (RESET)
    /// </summary>
    public bool TestSpecification { get; set; } = true;

    /// <summary>
    /// Perform multicollinearity diagnostics (VIF)
    /// </summary>
    public bool TestMulticollinearity { get; set; } = true;

    /// <summary>
    /// Order for Breusch-Godfrey test (default: 1)
    /// </summary>
    public int AutocorrelationOrder { get; set; } = 1;

    /// <summary>
    /// Power for RESET test (default: 2)
    /// </summary>
    public int ResetPower { get; set; } = 2;

    /// <summary>
    /// Significance level for tests (default: 0.05)
    /// </summary>
    public double SignificanceLevel { get; set; } = 0.05;
}
