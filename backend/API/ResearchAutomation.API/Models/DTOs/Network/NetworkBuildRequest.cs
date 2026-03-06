using System.ComponentModel.DataAnnotations;

namespace ResearchAutomation.API.Models.DTOs.Network;

/// <summary>
/// Request to build a trade network
/// </summary>
public class NetworkBuildRequest
{
    /// <summary>
    /// Path to BACI data file (CSV)
    /// </summary>
    [Required]
    public string DataFilePath { get; set; } = string.Empty;

    /// <summary>
    /// Years to include in the network
    /// </summary>
    [Required]
    [MinLength(1, ErrorMessage = "At least one year must be specified")]
    public int[] Years { get; set; } = Array.Empty<int>();

    /// <summary>
    /// Countries to include (ISO3 codes). If empty, includes all countries.
    /// </summary>
    public string[]? Countries { get; set; }

    /// <summary>
    /// Technology categories to include (Lall classification: PP, RB1, RB2, LT1, LT2, HT1, HT2, HT3).
    /// If empty, includes all categories.
    /// </summary>
    public string[]? TechCategories { get; set; }

    /// <summary>
    /// Whether to create a directed network (default: true)
    /// </summary>
    public bool IsDirected { get; set; } = true;

    /// <summary>
    /// Minimum trade value to include an edge (in thousands USD)
    /// </summary>
    public double MinTradeValue { get; set; } = 0;

    /// <summary>
    /// Output directory for network files
    /// </summary>
    [Required]
    public string OutputDirectory { get; set; } = string.Empty;

    /// <summary>
    /// Optional network name/identifier
    /// </summary>
    public string? NetworkName { get; set; }
}
