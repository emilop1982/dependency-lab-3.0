using System.ComponentModel.DataAnnotations;

namespace ResearchAutomation.API.Models.DTOs.Network;

/// <summary>
/// Request to calculate centrality measures
/// </summary>
public class CentralityRequest
{
    /// <summary>
    /// Network ID from build response
    /// </summary>
    [Required]
    public string NetworkId { get; set; } = string.Empty;

    /// <summary>
    /// Centrality measures to calculate
    /// </summary>
    [Required]
    [MinLength(1, ErrorMessage = "At least one centrality measure must be specified")]
    public CentralityMeasure[] Measures { get; set; } = Array.Empty<CentralityMeasure>();

    /// <summary>
    /// Whether to normalize centrality values (0-1)
    /// </summary>
    public bool Normalize { get; set; } = true;

    /// <summary>
    /// Output directory for results
    /// </summary>
    public string? OutputDirectory { get; set; }
}

/// <summary>
/// Available centrality measures
/// </summary>
public enum CentralityMeasure
{
    /// <summary>
    /// Degree centrality (number of connections)
    /// </summary>
    Degree,

    /// <summary>
    /// Betweenness centrality (bridging position)
    /// </summary>
    Betweenness,

    /// <summary>
    /// Closeness centrality (average distance to all nodes)
    /// </summary>
    Closeness,

    /// <summary>
    /// Eigenvector centrality (influence of connections)
    /// </summary>
    Eigenvector
}
