namespace ResearchAutomation.API.Models.DTOs.Descriptive;

/// <summary>
/// Request DTO for Synthetic Dependency Index (SDI) data
/// </summary>
public class SDIDataRequest
{
    /// <summary>
    /// Year for which to retrieve SDI data (1980-2023)
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Optional region filter: "all", "latam", "asia", "developed"
    /// Default: "all"
    /// </summary>
    public string Region { get; set; } = "all";
}
