namespace ResearchAutomation.Agents.Models.Network;

/// <summary>
/// Structural position of a country in the world economy
/// Combines network centrality with economic characteristics
/// Based on world-systems theory (Wallerstein) and dependency theory
/// </summary>
public class StructuralPosition
{
    /// <summary>
    /// Country ISO3
    /// </summary>
    public string ISO3 { get; set; } = string.Empty;

    /// <summary>
    /// Country name
    /// </summary>
    public string CountryName { get; set; } = string.Empty;

    /// <summary>
    /// Year of classification
    /// </summary>
    public int Year { get; set; }

    // ========== CLASSIFICATION ==========

    /// <summary>
    /// Structural position class (Centro, Semiperiferia, Periferia)
    /// </summary>
    public StructuralPositionClass PositionClass { get; set; }

    /// <summary>
    /// Cluster ID from clustering algorithm
    /// </summary>
    public int ClusterId { get; set; }

    /// <summary>
    /// Confidence score of classification (0-1)
    /// </summary>
    public double ConfidenceScore { get; set; }

    /// <summary>
    /// Distance to cluster centroid
    /// </summary>
    public double DistanceToCentroid { get; set; }

    // ========== UNDERLYING METRICS ==========

    /// <summary>
    /// Centrality metrics used for classification
    /// </summary>
    public CentralityMetrics? Centrality { get; set; }

    /// <summary>
    /// Technology export profile
    /// </summary>
    public TechnologyExportProfile? ExportProfile { get; set; }

    /// <summary>
    /// Composite structural score (0-100, higher = more central)
    /// </summary>
    public double StructuralScore { get; set; }

    // ========== ECONOMIC INDICATORS ==========

    /// <summary>
    /// GDP (USD)
    /// </summary>
    public double? GDP { get; set; }

    /// <summary>
    /// GDP per capita (USD)
    /// </summary>
    public double? GDPPerCapita { get; set; }

    /// <summary>
    /// Structural Dependency Index
    /// </summary>
    public double? SDI { get; set; }

    /// <summary>
    /// Global Value Chain participation
    /// </summary>
    public double? GVC_Backward { get; set; }

    // ========== CLASSIFICATION CRITERIA ==========

    /// <summary>
    /// Whether meets Center criteria
    /// </summary>
    public bool MeetsCenterCriteria =>
        Centrality?.EigenvectorCentrality > 0.7 ||
        (Centrality?.DegreeCentrality > 0.6 && Centrality?.BetweennessCentrality > 0.5);

    /// <summary>
    /// Whether meets Periphery criteria
    /// </summary>
    public bool MeetsPeripheryCriteria =>
        Centrality?.EigenvectorCentrality < 0.3 &&
        Centrality?.DegreeCentrality < 0.3;

    /// <summary>
    /// Whether meets Semi-Periphery criteria (everything else)
    /// </summary>
    public bool MeetsSemiPeripheryCriteria =>
        !MeetsCenterCriteria && !MeetsPeripheryCriteria;

    // ========== POSITION CHARACTERISTICS ==========

    /// <summary>
    /// Main export specialization
    /// </summary>
    public string ExportSpecialization { get; set; } = string.Empty;

    /// <summary>
    /// Primary trade partners (top 5)
    /// </summary>
    public List<string> PrimaryPartners { get; set; } = new();

    /// <summary>
    /// Dominant dependency relationship (if any)
    /// </summary>
    public string? DominantDependency { get; set; }

    // ========== TEMPORAL EVOLUTION ==========

    /// <summary>
    /// Position in previous year
    /// </summary>
    public StructuralPositionClass? PreviousPosition { get; set; }

    /// <summary>
    /// Whether position changed from previous year
    /// </summary>
    public bool PositionChanged => PreviousPosition.HasValue &&
                                    PreviousPosition.Value != PositionClass;

    /// <summary>
    /// Type of position change
    /// </summary>
    public PositionChangeType? ChangeType { get; set; }

    /// <summary>
    /// Trend over last 5 years
    /// </summary>
    public string? FiveYearTrend { get; set; }
}

/// <summary>
/// Type of structural position change
/// </summary>
public enum PositionChangeType
{
    /// <summary>
    /// Upgraded (periphery → semi, or semi → center)
    /// </summary>
    Upgrading,

    /// <summary>
    /// Downgraded (center → semi, or semi → periphery)
    /// </summary>
    Downgrading,

    /// <summary>
    /// No change
    /// </summary>
    Stable
}

/// <summary>
/// Result of structural clustering analysis
/// </summary>
public class StructuralClusteringResult
{
    /// <summary>
    /// Structural positions for all countries
    /// </summary>
    public List<StructuralPosition> Positions { get; set; } = new();

    /// <summary>
    /// Year of analysis
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Clustering algorithm used
    /// </summary>
    public string Algorithm { get; set; } = string.Empty;

    /// <summary>
    /// Number of clusters (typically 3)
    /// </summary>
    public int NumberOfClusters { get; set; }

    /// <summary>
    /// Countries in Center
    /// </summary>
    public List<string> CenterCountries { get; set; } = new();

    /// <summary>
    /// Countries in Semi-Periphery
    /// </summary>
    public List<string> SemiPeripheryCountries { get; set; } = new();

    /// <summary>
    /// Countries in Periphery
    /// </summary>
    public List<string> PeripheryCountries { get; set; } = new();

    /// <summary>
    /// Silhouette score (clustering quality, -1 to 1)
    /// </summary>
    public double? SilhouetteScore { get; set; }

    /// <summary>
    /// Davies-Bouldin index (lower is better)
    /// </summary>
    public double? DaviesBouldinIndex { get; set; }

    /// <summary>
    /// Countries that changed position from previous year
    /// </summary>
    public List<string> ChangedPositions { get; set; } = new();

    /// <summary>
    /// Upgraders (improved position)
    /// </summary>
    public List<string> Upgraders { get; set; } = new();

    /// <summary>
    /// Downgraders (worsened position)
    /// </summary>
    public List<string> Downgraders { get; set; } = new();
}

/// <summary>
/// Parameters for structural clustering
/// </summary>
public class StructuralClusteringParameters
{
    /// <summary>
    /// Clustering method
    /// </summary>
    public ClusteringMethod Method { get; set; } = ClusteringMethod.KMeans;

    /// <summary>
    /// Number of clusters (typically 3 for Centro/Semi/Periferia)
    /// </summary>
    public int NumberOfClusters { get; set; } = 3;

    /// <summary>
    /// Features to use for clustering
    /// </summary>
    public List<string> Features { get; set; } = new()
    {
        "EigenvectorCentrality",
        "DegreeCentrality",
        "BetweennessCentrality",
        "ClosenessCentrality"
    };

    /// <summary>
    /// Whether to standardize features before clustering
    /// </summary>
    public bool StandardizeFeatures { get; set; } = true;

    /// <summary>
    /// Threshold-based classification (alternative to clustering)
    /// </summary>
    public ThresholdConfiguration? Thresholds { get; set; }

    /// <summary>
    /// Weights for composite structural score
    /// </summary>
    public CentralityWeights Weights { get; set; } = new();

    /// <summary>
    /// Whether to use previous year's classification as prior
    /// </summary>
    public bool UsePriorClassification { get; set; } = false;
}

/// <summary>
/// Clustering method
/// </summary>
public enum ClusteringMethod
{
    /// <summary>
    /// K-Means clustering
    /// </summary>
    KMeans,

    /// <summary>
    /// Hierarchical clustering
    /// </summary>
    Hierarchical,

    /// <summary>
    /// Threshold-based classification
    /// </summary>
    ThresholdBased,

    /// <summary>
    /// DBSCAN (density-based)
    /// </summary>
    DBSCAN
}

/// <summary>
/// Threshold configuration for classification
/// </summary>
public class ThresholdConfiguration
{
    /// <summary>
    /// Minimum eigenvector centrality for Center
    /// </summary>
    public double CenterEigenvectorMin { get; set; } = 0.7;

    /// <summary>
    /// Minimum degree centrality for Center
    /// </summary>
    public double CenterDegreeMin { get; set; } = 0.6;

    /// <summary>
    /// Maximum eigenvector centrality for Periphery
    /// </summary>
    public double PeripheryEigenvectorMax { get; set; } = 0.3;

    /// <summary>
    /// Maximum degree centrality for Periphery
    /// </summary>
    public double PeripheryDegreeMax { get; set; } = 0.3;

    /// <summary>
    /// Minimum betweenness for Center
    /// </summary>
    public double CenterBetweennessMin { get; set; } = 0.5;
}
