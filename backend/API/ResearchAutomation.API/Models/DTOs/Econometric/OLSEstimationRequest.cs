using System.ComponentModel.DataAnnotations;

namespace ResearchAutomation.API.Models.DTOs.Econometric;

/// <summary>
/// Request for OLS regression estimation
/// </summary>
public class OLSEstimationRequest
{
    /// <summary>
    /// Data file path (CSV format) - Optional, uses configured default if not provided
    /// </summary>
    public string? DataFilePath { get; set; }

    /// <summary>
    /// Dependent variable name
    /// </summary>
    [Required]
    public string DependentVariable { get; set; } = string.Empty;

    /// <summary>
    /// Independent variable names
    /// </summary>
    [Required]
    [MinLength(1, ErrorMessage = "At least one independent variable must be specified")]
    public string[] IndependentVariables { get; set; } = Array.Empty<string>();

    /// <summary>
    /// Whether to include an intercept term
    /// </summary>
    public bool IncludeIntercept { get; set; } = true;

    /// <summary>
    /// Whether to use robust standard errors (HC1)
    /// </summary>
    public bool RobustStandardErrors { get; set; } = false;

    /// <summary>
    /// Confidence level for intervals (default: 0.95)
    /// </summary>
    [Range(0.8, 0.99)]
    public double ConfidenceLevel { get; set; } = 0.95;

    /// <summary>
    /// Output directory for results
    /// </summary>
    public string? OutputDirectory { get; set; }

    /// <summary>
    /// Model name for identification
    /// </summary>
    public string? ModelName { get; set; }

    /// <summary>
    /// List of country ISO3 codes to include (optional - if empty, uses all countries)
    /// </summary>
    public List<string>? Countries { get; set; }

    /// <summary>
    /// Start year for the analysis
    /// </summary>
    [Range(1980, 2023)]
    public int StartYear { get; set; } = 2000;

    /// <summary>
    /// End year for the analysis
    /// </summary>
    [Range(1980, 2023)]
    public int EndYear { get; set; } = 2023;

    /// <summary>
    /// Data transformation: "none", "log", "growth", "ma3", "ma5"
    /// </summary>
    public string Transformation { get; set; } = "none";

    /// <summary>
    /// Number of lags to include for independent variables (for IV/GMM)
    /// </summary>
    [Range(0, 5)]
    public int Lags { get; set; } = 0;

    /// <summary>
    /// Instruments for 2SLS/IV estimation (variable names or "lag1", "lag2", etc.)
    /// </summary>
    public string[]? Instruments { get; set; }

    /// <summary>
    /// For GMM: maximum lag depth for instruments
    /// </summary>
    [Range(1, 10)]
    public int MaxLagInstruments { get; set; } = 2;
}

