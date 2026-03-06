using System.ComponentModel.DataAnnotations;

namespace ResearchAutomation.API.Models.DTOs.Network;

/// <summary>
/// Request to detect communities in the network
/// </summary>
public class CommunityRequest
{
    /// <summary>
    /// Network ID from build response
    /// </summary>
    [Required]
    public string NetworkId { get; set; } = string.Empty;

    /// <summary>
    /// Community detection algorithm
    /// </summary>
    public CommunityAlgorithm Algorithm { get; set; } = CommunityAlgorithm.Louvain;

    /// <summary>
    /// Resolution parameter for Louvain algorithm (default: 1.0)
    /// Higher values lead to more communities
    /// </summary>
    [Range(0.1, 10.0)]
    public double Resolution { get; set; } = 1.0;

    /// <summary>
    /// Maximum number of iterations
    /// </summary>
    [Range(1, 1000)]
    public int MaxIterations { get; set; } = 100;

    /// <summary>
    /// Output directory for results
    /// </summary>
    public string? OutputDirectory { get; set; }
}

/// <summary>
/// Available community detection algorithms
/// </summary>
public enum CommunityAlgorithm
{
    /// <summary>
    /// Louvain algorithm (modularity optimization)
    /// </summary>
    Louvain,

    /// <summary>
    /// Label propagation algorithm
    /// </summary>
    LabelPropagation,

    /// <summary>
    /// Greedy modularity optimization
    /// </summary>
    GreedyModularity
}
