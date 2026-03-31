using System.ComponentModel.DataAnnotations;

namespace ResearchAutomation.API.Models.DTOs.Econometric;

/// <summary>
/// Request for panel data estimation (Fixed Effects, Random Effects, Two-Way FE)
/// </summary>
public class PanelDataEstimationRequest
{
    /// <summary>
    /// Data file path (CSV format)
    /// </summary>
    [Required]
    public string DataFilePath { get; set; } = string.Empty;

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
    /// Panel entity identifier column (e.g., "country")
    /// </summary>
    [Required]
    public string EntityColumn { get; set; } = string.Empty;

    /// <summary>
    /// Time identifier column (e.g., "year")
    /// </summary>
    [Required]
    public string TimeColumn { get; set; } = string.Empty;

    /// <summary>
    /// Estimation method
    /// </summary>
    public PanelEstimationMethod Method { get; set; } = PanelEstimationMethod.FixedEffects;

    /// <summary>
    /// Whether to use clustered standard errors
    /// </summary>
    public bool ClusteredStandardErrors { get; set; } = true;

    /// <summary>
    /// Column to cluster standard errors by (default: entity)
    /// </summary>
    public string? ClusterColumn { get; set; }

    /// <summary>
    /// Whether to include time fixed effects (for Two-Way FE)
    /// </summary>
    public bool IncludeTimeEffects { get; set; } = false;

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
}

/// <summary>
/// Panel data estimation methods
/// </summary>
public enum PanelEstimationMethod
{
    /// <summary>
    /// Fixed Effects (within estimator)
    /// </summary>
    FixedEffects,

    /// <summary>
    /// Random Effects (GLS estimator)
    /// </summary>
    RandomEffects,

    /// <summary>
    /// Two-Way Fixed Effects (entity + time)
    /// </summary>
    TwoWayFixedEffects,

    /// <summary>
    /// Pooled OLS (no panel structure)
    /// </summary>
    PooledOLS
}
