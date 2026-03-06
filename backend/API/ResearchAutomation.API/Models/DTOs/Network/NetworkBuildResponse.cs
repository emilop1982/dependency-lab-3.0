namespace ResearchAutomation.API.Models.DTOs.Network;

/// <summary>
/// Response from building a trade network
/// </summary>
public class NetworkBuildResponse
{
    /// <summary>
    /// Unique identifier for the created network
    /// </summary>
    public string NetworkId { get; set; } = string.Empty;

    /// <summary>
    /// Network name
    /// </summary>
    public string NetworkName { get; set; } = string.Empty;

    /// <summary>
    /// Number of nodes (countries) in the network
    /// </summary>
    public int NodeCount { get; set; }

    /// <summary>
    /// Number of edges (trade links) in the network
    /// </summary>
    public int EdgeCount { get; set; }

    /// <summary>
    /// Total trade value in the network (thousands USD)
    /// </summary>
    public double TotalTradeValue { get; set; }

    /// <summary>
    /// Network density (ratio of actual edges to possible edges)
    /// </summary>
    public double Density { get; set; }

    /// <summary>
    /// Years included in the network
    /// </summary>
    public int[] Years { get; set; } = Array.Empty<int>();

    /// <summary>
    /// Whether the network is directed
    /// </summary>
    public bool IsDirected { get; set; }

    /// <summary>
    /// Additional network metrics
    /// </summary>
    public Dictionary<string, double> Metrics { get; set; } = new();

    /// <summary>
    /// Time taken to build the network
    /// </summary>
    public TimeSpan Duration { get; set; }

    /// <summary>
    /// Output file paths
    /// </summary>
    public NetworkFiles Files { get; set; } = new();

    /// <summary>
    /// Success message
    /// </summary>
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// Network output files
/// </summary>
public class NetworkFiles
{
    /// <summary>
    /// Path to edge list CSV file
    /// </summary>
    public string? EdgeListPath { get; set; }

    /// <summary>
    /// Path to node attributes CSV file
    /// </summary>
    public string? NodeAttributesPath { get; set; }

    /// <summary>
    /// Path to network metadata JSON file
    /// </summary>
    public string? MetadataPath { get; set; }
}
