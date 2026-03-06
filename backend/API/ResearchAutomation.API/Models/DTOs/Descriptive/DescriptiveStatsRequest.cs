namespace ResearchAutomation.API.Models.DTOs.Descriptive;

/// <summary>
/// Request DTO for Descriptive Statistics analysis
/// </summary>
public class DescriptiveStatsRequest
{
    /// <summary>
    /// Variable to analyze (e.g., "Y", "C", "SDI_US")
    /// </summary>
    public string Variable { get; set; } = string.Empty;

    /// <summary>
    /// List of country ISO3 codes (e.g., ["ARG", "BRA", "CHL"])
    /// </summary>
    public List<string> Countries { get; set; } = new();

    /// <summary>
    /// Start year for analysis (1980-2023)
    /// </summary>
    public int StartYear { get; set; }

    /// <summary>
    /// End year for analysis (1980-2023)
    /// </summary>
    public int EndYear { get; set; }

    /// <summary>
    /// Whether to calculate correlations with other variables
    /// </summary>
    public bool CalculateCorrelations { get; set; } = false;

    /// <summary>
    /// Variables to correlate with (if CalculateCorrelations is true)
    /// </summary>
    public List<string>? CorrelationVariables { get; set; }
}
