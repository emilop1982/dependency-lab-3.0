namespace ResearchAutomation.Agents.Models.Modeling;

/// <summary>
/// Results of a Two-Stage Least Squares (2SLS) / IV regression
/// </summary>
public class TwoSLSRegressionResult
{
    /// <summary>
    /// First stage regression results (one per endogenous variable)
    /// </summary>
    public List<FirstStageResult> FirstStageResults { get; set; } = new();

    /// <summary>
    /// Second stage (structural equation) coefficients
    /// </summary>
    public List<RegressionCoefficient> Coefficients { get; set; } = new();

    /// <summary>
    /// Model fit statistics for second stage
    /// </summary>
    public ModelFitStatistics FitStatistics { get; set; } = new();

    /// <summary>
    /// Instrument validity tests
    /// </summary>
    public InstrumentTests InstrumentTests { get; set; } = new();

    /// <summary>
    /// Dependent variable name
    /// </summary>
    public string DependentVariable { get; set; } = string.Empty;

    /// <summary>
    /// Endogenous variables (instrumented)
    /// </summary>
    public List<string> EndogenousVariables { get; set; } = new();

    /// <summary>
    /// Exogenous variables (included instruments)
    /// </summary>
    public List<string> ExogenousVariables { get; set; } = new();

    /// <summary>
    /// Instruments (excluded instruments)
    /// </summary>
    public List<string> Instruments { get; set; } = new();

    /// <summary>
    /// Number of observations
    /// </summary>
    public int Observations { get; set; }

    /// <summary>
    /// Degrees of freedom
    /// </summary>
    public int DegreesOfFreedom { get; set; }

    /// <summary>
    /// Whether the model is exactly identified (# instruments = # endogenous)
    /// </summary>
    public bool IsExactlyIdentified => Instruments.Count == EndogenousVariables.Count;

    /// <summary>
    /// Whether the model is overidentified (# instruments > # endogenous)
    /// </summary>
    public bool IsOveridentified => Instruments.Count > EndogenousVariables.Count;

    /// <summary>
    /// Structural equation as string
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
/// First stage regression results
/// </summary>
public class FirstStageResult
{
    /// <summary>
    /// Endogenous variable being instrumented
    /// </summary>
    public string EndogenousVariable { get; set; } = string.Empty;

    /// <summary>
    /// R-squared of first stage
    /// </summary>
    public double RSquared { get; set; }

    /// <summary>
    /// Adjusted R-squared of first stage
    /// </summary>
    public double AdjustedRSquared { get; set; }

    /// <summary>
    /// F-statistic for excluded instruments
    /// </summary>
    public double FStatistic { get; set; }

    /// <summary>
    /// P-value for F-statistic
    /// </summary>
    public double FStatisticPValue { get; set; }

    /// <summary>
    /// Partial R-squared (instruments alone)
    /// </summary>
    public double PartialRSquared { get; set; }

    /// <summary>
    /// Whether instruments are weak (F < 10 rule of thumb)
    /// </summary>
    public bool HasWeakInstruments => FStatistic < 10;

    /// <summary>
    /// Instrument strength assessment
    /// </summary>
    public string InstrumentStrength
    {
        get
        {
            if (FStatistic >= 20) return "Strong";
            if (FStatistic >= 10) return "Adequate";
            if (FStatistic >= 5) return "Weak";
            return "Very Weak";
        }
    }

    /// <summary>
    /// Coefficients for this first stage
    /// </summary>
    public List<RegressionCoefficient> Coefficients { get; set; } = new();
}

/// <summary>
/// Tests for instrument validity
/// </summary>
public class InstrumentTests
{
    /// <summary>
    /// Sargan test of overidentifying restrictions
    /// Only valid for homoskedastic errors
    /// </summary>
    public SarganTest? SarganTest { get; set; }

    /// <summary>
    /// Hansen J test of overidentifying restrictions
    /// Robust to heteroskedasticity
    /// </summary>
    public HansenTest? HansenTest { get; set; }

    /// <summary>
    /// Endogeneity test (Hausman-Wu test)
    /// Tests whether OLS is consistent
    /// </summary>
    public EndogeneityTest? EndogeneityTest { get; set; }

    /// <summary>
    /// Weak instruments test (Cragg-Donald, Stock-Yogo)
    /// </summary>
    public WeakInstrumentTest? WeakInstrumentTest { get; set; }
}

/// <summary>
/// Sargan test for overidentification
/// </summary>
public class SarganTest
{
    /// <summary>
    /// Test statistic
    /// </summary>
    public double Statistic { get; set; }

    /// <summary>
    /// P-value (H0: instruments are valid)
    /// </summary>
    public double PValue { get; set; }

    /// <summary>
    /// Degrees of freedom (# overidentifying restrictions)
    /// </summary>
    public int DegreesOfFreedom { get; set; }

    /// <summary>
    /// Whether instruments appear valid (fail to reject H0)
    /// </summary>
    public bool InstrumentsValid => PValue > 0.05;

    /// <summary>
    /// Test interpretation
    /// </summary>
    public string Interpretation
    {
        get
        {
            if (PValue > 0.1) return "Strong evidence instruments are valid";
            if (PValue > 0.05) return "Instruments appear valid";
            if (PValue > 0.01) return "Some evidence instruments may be invalid";
            return "Instruments likely invalid";
        }
    }
}

/// <summary>
/// Hansen J test for overidentification (robust version)
/// </summary>
public class HansenTest
{
    /// <summary>
    /// J-statistic
    /// </summary>
    public double Statistic { get; set; }

    /// <summary>
    /// P-value (H0: instruments are valid)
    /// </summary>
    public double PValue { get; set; }

    /// <summary>
    /// Degrees of freedom
    /// </summary>
    public int DegreesOfFreedom { get; set; }

    /// <summary>
    /// Whether instruments appear valid
    /// </summary>
    public bool InstrumentsValid => PValue > 0.05;
}

/// <summary>
/// Test for endogeneity (Hausman-Wu test)
/// </summary>
public class EndogeneityTest
{
    /// <summary>
    /// Test statistic
    /// </summary>
    public double Statistic { get; set; }

    /// <summary>
    /// P-value (H0: variables are exogenous)
    /// </summary>
    public double PValue { get; set; }

    /// <summary>
    /// Degrees of freedom
    /// </summary>
    public int DegreesOfFreedom { get; set; }

    /// <summary>
    /// Whether endogeneity is detected (reject H0)
    /// </summary>
    public bool EndogeneityDetected => PValue < 0.05;

    /// <summary>
    /// Test interpretation
    /// </summary>
    public string Interpretation
    {
        get
        {
            if (PValue < 0.01) return "Strong evidence of endogeneity - IV required";
            if (PValue < 0.05) return "Endogeneity detected - IV preferred";
            if (PValue < 0.1) return "Weak evidence of endogeneity";
            return "No evidence of endogeneity - OLS may be sufficient";
        }
    }
}

/// <summary>
/// Weak instruments test
/// </summary>
public class WeakInstrumentTest
{
    /// <summary>
    /// Cragg-Donald F-statistic
    /// </summary>
    public double CraggDonaldF { get; set; }

    /// <summary>
    /// Stock-Yogo critical values for 10% maximal IV size
    /// </summary>
    public double? StockYogoCritical10 { get; set; }

    /// <summary>
    /// Stock-Yogo critical values for 15% maximal IV size
    /// </summary>
    public double? StockYogoCritical15 { get; set; }

    /// <summary>
    /// Stock-Yogo critical values for 20% maximal IV size
    /// </summary>
    public double? StockYogoCritical20 { get; set; }

    /// <summary>
    /// Whether instruments are weak
    /// </summary>
    public bool InstrumentsWeak => CraggDonaldF < 10;

    /// <summary>
    /// Instrument strength assessment
    /// </summary>
    public string Assessment
    {
        get
        {
            if (CraggDonaldF >= 20) return "Strong instruments";
            if (CraggDonaldF >= 10) return "Adequate instruments";
            if (CraggDonaldF >= 5) return "Weak instruments";
            return "Very weak instruments - results unreliable";
        }
    }
}

/// <summary>
/// Parameters for 2SLS estimation
/// </summary>
public class TwoSLSEstimationParameters
{
    /// <summary>
    /// Dependent variable (Y)
    /// </summary>
    public string DependentVariable { get; set; } = string.Empty;

    /// <summary>
    /// Endogenous variables (variables to be instrumented)
    /// </summary>
    public List<string> EndogenousVariables { get; set; } = new();

    /// <summary>
    /// Exogenous variables (included instruments / controls)
    /// </summary>
    public List<string> ExogenousVariables { get; set; } = new();

    /// <summary>
    /// Instruments (excluded instruments)
    /// </summary>
    public List<string> Instruments { get; set; } = new();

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
    /// Whether to perform diagnostic tests
    /// </summary>
    public bool PerformDiagnosticTests { get; set; } = true;
}
