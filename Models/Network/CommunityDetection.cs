namespace ResearchAutomation.Agents.Models.Network;

/// <summary>
/// Result of community detection algorithm (Louvain)
/// </summary>
public class CommunityDetectionResult
{
    /// <summary>
    /// Year of the network analyzed
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Algorithm used for community detection
    /// </summary>
    public string Algorithm { get; set; } = "Louvain";

    /// <summary>
    /// Number of communities detected
    /// </summary>
    public int NumberOfCommunities { get; set; }

    /// <summary>
    /// Modularity score (quality of the partition)
    /// Range: -0.5 to 1.0, higher is better
    /// Typical good values: 0.3-0.7
    /// </summary>
    public double Modularity { get; set; }

    /// <summary>
    /// Resolution parameter used
    /// </summary>
    public double Resolution { get; set; } = 1.0;

    /// <summary>
    /// List of detected communities
    /// </summary>
    public List<TradeCommunity> Communities { get; set; } = new();

    /// <summary>
    /// Country-to-community memberships
    /// </summary>
    public List<CountryCommunityMembership> CountryMemberships { get; set; } = new();
}

/// <summary>
/// A detected trade community (block of closely trading countries)
/// </summary>
public class TradeCommunity
{
    /// <summary>
    /// Unique identifier for this community
    /// </summary>
    public int CommunityId { get; set; }

    /// <summary>
    /// Name/label for this community
    /// </summary>
    public string CommunityName { get; set; } = string.Empty;

    /// <summary>
    /// List of country ISO3 codes in this community
    /// </summary>
    public List<string> Members { get; set; } = new();

    /// <summary>
    /// Number of countries in this community
    /// </summary>
    public int Size { get; set; }

    /// <summary>
    /// Total trade within the community
    /// </summary>
    public double InternalTrade { get; set; }

    /// <summary>
    /// Total trade with countries outside the community
    /// </summary>
    public double ExternalTrade { get; set; }

    /// <summary>
    /// Total trade (internal + external)
    /// </summary>
    public double TotalTrade { get; set; }

    /// <summary>
    /// Cohesion score: internal_trade / total_trade
    /// Range: 0-1, higher means more cohesive community
    /// </summary>
    public double Cohesion { get; set; }

    /// <summary>
    /// Year of analysis
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Average centrality of members
    /// </summary>
    public double? AverageCentrality { get; set; }

    /// <summary>
    /// Dominant region (if geographically clustered)
    /// </summary>
    public string? DominantRegion { get; set; }

    /// <summary>
    /// Community description/interpretation
    /// </summary>
    public string? Description { get; set; }
}

/// <summary>
/// Country membership in a detected community
/// </summary>
public class CountryCommunityMembership
{
    /// <summary>
    /// Country ISO3 code
    /// </summary>
    public string ISO3 { get; set; } = string.Empty;

    /// <summary>
    /// Country name
    /// </summary>
    public string CountryName { get; set; } = string.Empty;

    /// <summary>
    /// ID of the community this country belongs to
    /// </summary>
    public int CommunityId { get; set; }

    /// <summary>
    /// Name of the community
    /// </summary>
    public string CommunityName { get; set; } = string.Empty;

    /// <summary>
    /// Year of analysis
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Strength of membership (0-1)
    /// Based on internal vs external connections
    /// </summary>
    public double? MembershipStrength { get; set; }

    /// <summary>
    /// Centrality metrics for this country
    /// </summary>
    public CentralityMetrics? Centrality { get; set; }

    /// <summary>
    /// Whether this country is a hub/connector in its community
    /// </summary>
    public bool IsHub { get; set; }

    /// <summary>
    /// Number of connections to other communities (bridge role)
    /// </summary>
    public int BridgeConnections { get; set; }
}

/// <summary>
/// Temporal analysis of how a country's community membership changes over time
/// </summary>
public class CommunityEvolution
{
    /// <summary>
    /// Country ISO3 code
    /// </summary>
    public string ISO3 { get; set; } = string.Empty;

    /// <summary>
    /// Starting year
    /// </summary>
    public int StartYear { get; set; }

    /// <summary>
    /// Ending year
    /// </summary>
    public int EndYear { get; set; }

    /// <summary>
    /// Community ID at start
    /// </summary>
    public int StartCommunity { get; set; }

    /// <summary>
    /// Community ID at end
    /// </summary>
    public int EndCommunity { get; set; }

    /// <summary>
    /// Did the country switch communities?
    /// </summary>
    public bool SwitchedCommunity => StartCommunity != EndCommunity;

    /// <summary>
    /// Number of times the country switched communities
    /// </summary>
    public int NumberOfSwitches { get; set; }

    /// <summary>
    /// Stability score (0-1): how consistent was community membership
    /// </summary>
    public double Stability { get; set; }

    /// <summary>
    /// Year-by-year community memberships
    /// </summary>
    public Dictionary<int, int> YearlyCommunities { get; set; } = new();
}
