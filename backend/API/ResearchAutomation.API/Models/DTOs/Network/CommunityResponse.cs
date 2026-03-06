namespace ResearchAutomation.API.Models.DTOs.Network;

/// <summary>
/// Response with community detection results
/// </summary>
public class CommunityResponse
{
    /// <summary>
    /// Network ID
    /// </summary>
    public string NetworkId { get; set; } = string.Empty;

    /// <summary>
    /// Algorithm used
    /// </summary>
    public string Algorithm { get; set; } = string.Empty;

    /// <summary>
    /// Number of communities detected
    /// </summary>
    public int CommunityCount { get; set; }

    /// <summary>
    /// Modularity score (quality of community detection)
    /// </summary>
    public double Modularity { get; set; }

    /// <summary>
    /// Number of iterations performed
    /// </summary>
    public int Iterations { get; set; }

    /// <summary>
    /// Detected communities with member countries
    /// </summary>
    public Community[] Communities { get; set; } = Array.Empty<Community>();

    /// <summary>
    /// Country to community mapping
    /// </summary>
    public Dictionary<string, int> CountryCommunities { get; set; } = new();

    /// <summary>
    /// Time taken to detect communities
    /// </summary>
    public TimeSpan Duration { get; set; }

    /// <summary>
    /// Output file path (if saved)
    /// </summary>
    public string? OutputFilePath { get; set; }

    /// <summary>
    /// Success message
    /// </summary>
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// A detected community
/// </summary>
public class Community
{
    /// <summary>
    /// Community ID
    /// </summary>
    public int CommunityId { get; set; }

    /// <summary>
    /// Number of members
    /// </summary>
    public int MemberCount { get; set; }

    /// <summary>
    /// Member countries (ISO3 codes)
    /// </summary>
    public string[] Members { get; set; } = Array.Empty<string>();

    /// <summary>
    /// Total trade volume within community
    /// </summary>
    public double InternalTradeVolume { get; set; }

    /// <summary>
    /// Average centrality of members
    /// </summary>
    public double? AverageCentrality { get; set; }

    /// <summary>
    /// Community label/name (if identifiable)
    /// </summary>
    public string? Label { get; set; }
}
