using System.ComponentModel.DataAnnotations;

namespace ResearchAutomation.API.Models.DTOs.Descriptive;

/// <summary>
/// Request for correlation matrix calculation
/// </summary>
public class CorrelationMatrixRequest
{
    /// <summary>
    /// List of variables to correlate
    /// </summary>
    [Required]
    [MinLength(2, ErrorMessage = "At least 2 variables must be specified")]
    public List<string> Variables { get; set; } = new();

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
    /// Correlation method: "pearson" or "spearman"
    /// </summary>
    public string Method { get; set; } = "pearson";
}
