namespace ResearchAutomation.Agents.Models.Network;

/// <summary>
/// Result of temporal network analysis
/// </summary>
public class TemporalAnalysisResult
{
    /// <summary>
    /// Starting year of analysis
    /// </summary>
    public int StartYear { get; set; }

    /// <summary>
    /// Ending year of analysis
    /// </summary>
    public int EndYear { get; set; }

    /// <summary>
    /// Number of years analyzed
    /// </summary>
    public int NumberOfYears { get; set; }

    /// <summary>
    /// Number of countries analyzed
    /// </summary>
    public int CountriesAnalyzed { get; set; }

    /// <summary>
    /// All country trajectories
    /// </summary>
    public List<CountryTrajectory> Trajectories { get; set; } = new();

    /// <summary>
    /// Countries that upgraded (improved position)
    /// </summary>
    public List<CountryTrajectory> Upgraders { get; set; } = new();

    /// <summary>
    /// Countries that downgraded (worsened position)
    /// </summary>
    public List<CountryTrajectory> Downgraders { get; set; } = new();

    /// <summary>
    /// Countries that remained stable
    /// </summary>
    public List<CountryTrajectory> StableCountries { get; set; } = new();

    /// <summary>
    /// All structural position shifts
    /// </summary>
    public List<StructuralShift> StructuralShifts { get; set; } = new();

    /// <summary>
    /// Community membership evolution for all countries
    /// </summary>
    public List<CommunityEvolution> CommunityEvolutions { get; set; } = new();
}

/// <summary>
/// Trajectory of a country over time
/// </summary>
public class CountryTrajectory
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
    /// Centrality at start
    /// </summary>
    public double StartCentrality { get; set; }

    /// <summary>
    /// Centrality at end
    /// </summary>
    public double EndCentrality { get; set; }

    /// <summary>
    /// Change in centrality (end - start)
    /// </summary>
    public double CentralityChange { get; set; }

    /// <summary>
    /// Structural position at start
    /// </summary>
    public StructuralPositionClass StartPosition { get; set; }

    /// <summary>
    /// Structural position at end
    /// </summary>
    public StructuralPositionClass EndPosition { get; set; }

    /// <summary>
    /// Change in position (numeric: +1 = upgrade, -1 = downgrade)
    /// </summary>
    public int PositionChange { get; set; }

    /// <summary>
    /// Overall trend
    /// </summary>
    public TrajectoryTrend OverallTrend { get; set; }

    /// <summary>
    /// Volatility of centrality (standard deviation of changes)
    /// </summary>
    public double Volatility { get; set; }

    /// <summary>
    /// Year-by-year centrality scores
    /// </summary>
    public Dictionary<int, double> YearlyCentrality { get; set; } = new();

    /// <summary>
    /// Year-by-year structural positions
    /// </summary>
    public Dictionary<int, StructuralPositionClass> YearlyPosition { get; set; } = new();

    /// <summary>
    /// Year-by-year community IDs
    /// </summary>
    public Dictionary<int, int> YearlyCommunity { get; set; } = new();

    /// <summary>
    /// Is this country an upgrader?
    /// </summary>
    public bool IsUpgrader => OverallTrend == TrajectoryTrend.Ascending && PositionChange > 0;

    /// <summary>
    /// Is this country a downgrader?
    /// </summary>
    public bool IsDowngrader => OverallTrend == TrajectoryTrend.Descending && PositionChange < 0;

    /// <summary>
    /// Is this country stable?
    /// </summary>
    public bool IsStable => OverallTrend == TrajectoryTrend.Stable;
}

/// <summary>
/// A structural shift (country changing position)
/// </summary>
public class StructuralShift
{
    /// <summary>
    /// Country ISO3 code
    /// </summary>
    public string ISO3 { get; set; } = string.Empty;

    /// <summary>
    /// Year of the shift
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Position before the shift
    /// </summary>
    public StructuralPositionClass FromPosition { get; set; }

    /// <summary>
    /// Position after the shift
    /// </summary>
    public StructuralPositionClass ToPosition { get; set; }

    /// <summary>
    /// Is this an upgrade (moving towards center)?
    /// </summary>
    public bool IsUpgrade { get; set; }

    /// <summary>
    /// Description of the shift
    /// </summary>
    public string Description => IsUpgrade
        ? $"{ISO3}: {FromPosition} → {ToPosition} (Upgrade)"
        : $"{ISO3}: {FromPosition} → {ToPosition} (Downgrade)";
}

/// <summary>
/// Trend of a trajectory
/// </summary>
public enum TrajectoryTrend
{
    /// <summary>
    /// Increasing centrality over time
    /// </summary>
    Ascending,

    /// <summary>
    /// Decreasing centrality over time
    /// </summary>
    Descending,

    /// <summary>
    /// Stable centrality over time
    /// </summary>
    Stable,

    /// <summary>
    /// Fluctuating (no clear trend)
    /// </summary>
    Fluctuating
}

/// <summary>
/// Network-level temporal metrics
/// </summary>
public class NetworkTemporalMetrics
{
    /// <summary>
    /// Year
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Number of nodes
    /// </summary>
    public int NodeCount { get; set; }

    /// <summary>
    /// Number of edges
    /// </summary>
    public int EdgeCount { get; set; }

    /// <summary>
    /// Network density
    /// </summary>
    public double Density { get; set; }

    /// <summary>
    /// Average centrality
    /// </summary>
    public double AverageCentrality { get; set; }

    /// <summary>
    /// Modularity (if community detection was run)
    /// </summary>
    public double? Modularity { get; set; }

    /// <summary>
    /// Number of communities
    /// </summary>
    public int? NumberOfCommunities { get; set; }
}
