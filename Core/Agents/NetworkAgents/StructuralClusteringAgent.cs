using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Models.Network;
using Microsoft.Extensions.Logging;

namespace ResearchAutomation.Agents.Core.Agents.NetworkAgents;

/// <summary>
/// Agent responsible for structural clustering of countries in trade network
/// Implements K-Means clustering (k=3) to classify countries into:
/// - Centro (high centrality, high-tech exporters)
/// - Semiperiferia (medium centrality, mixed profile)
/// - Periferia (low centrality, primary product exporters)
/// Based on world-systems theory (Wallerstein)
/// </summary>
public class StructuralClusteringAgent : BaseAgent
{
    private const int MAX_KMEANS_ITERATIONS = 100;
    private const double KMEANS_TOLERANCE = 1e-6;

    public override AgentType Type => AgentType.CommunityDetector; // Closest match for clustering

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability>
        {
            AgentCapability.DetectCommunities
        };

    public StructuralClusteringAgent(ILogger logger)
        : base(logger, "StructuralClustering")
    {
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(AgentTask task, CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            _logger.LogInformation("🔍 StructuralClusteringAgent starting classification");

            // Extract parameters
            var network = GetParameter<TradeNetwork>(task, "network");
            var numberOfClusters = GetParameter<int?>(task, "numberOfClusters") ?? 3;
            var method = GetParameter<string>(task, "method") ?? "kmeans";

            if (network == null)
            {
                return AgentResult.Failure(task.TaskId, AgentId, "No network provided");
            }

            if (network.Nodes.Count == 0)
            {
                return AgentResult.Failure(task.TaskId, AgentId, "Network has no nodes");
            }

            _logger.LogInformation($"Clustering {network.Nodes.Count} countries into {numberOfClusters} groups");

            // Perform clustering
            StructuralClusteringResult result;

            if (method.Equals("kmeans", StringComparison.OrdinalIgnoreCase))
            {
                result = await PerformKMeansClusteringAsync(network, numberOfClusters, cancellationToken);
            }
            else
            {
                // Default to threshold-based
                result = PerformThresholdClassification(network);
            }

            // Update network edges with flow types
            UpdateEdgeFlowTypes(network, result);

            // Add positions to network
            network.StructuralPositions = result.Positions;

            _logger.LogInformation(
                $"✅ Classification complete: {result.CenterCountries.Count} Center, " +
                $"{result.SemiPeripheryCountries.Count} Semi-Periphery, " +
                $"{result.PeripheryCountries.Count} Periphery");

            var duration = (DateTime.UtcNow - startTime).TotalSeconds;

            var agentResult = AgentResult.Success(task.TaskId, AgentId)
                .WithData("clusteringResult", result)
                .WithData("network", network)
                .WithData("centerCountries", result.CenterCountries)
                .WithData("semiPeripheryCountries", result.SemiPeripheryCountries)
                .WithData("peripheryCountries", result.PeripheryCountries);

            agentResult.Metadata["duration"] = duration.ToString("F3");
            agentResult.Metadata["algorithm"] = result.Algorithm;

            return agentResult;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error performing structural clustering");
            return AgentResult.Failure(task.TaskId, AgentId, $"Clustering failed: {ex.Message}", ex);
        }
    }

    private async Task<StructuralClusteringResult> PerformKMeansClusteringAsync(
        TradeNetwork network,
        int k,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation($"Running K-Means clustering with k={k}");

        // Extract features from centrality metrics
        var features = new List<double[]>();
        var nodeIndices = new Dictionary<int, string>(); // index -> ISO3

        int index = 0;
        foreach (var node in network.Nodes)
        {
            var featureVector = new double[]
            {
                node.EigenvectorCentrality,
                node.InDegreeCentrality,
                node.OutDegreeCentrality,
                node.BetweennessCentrality,
                node.ClosenessCentrality
            };

            features.Add(featureVector);
            nodeIndices[index] = node.ISO3;
            index++;
        }

        // Standardize features (z-score normalization)
        var standardizedFeatures = StandardizeFeatures(features);

        // Run K-Means
        var (clusterAssignments, centroids) = RunKMeans(standardizedFeatures, k);

        // Map clusters to structural positions
        var clusterToPosition = MapClustersToPositions(clusterAssignments, features, centroids, k);

        // Create structural positions
        var positions = new List<StructuralPosition>();
        var centerCountries = new List<string>();
        var semiPeripheryCountries = new List<string>();
        var peripheryCountries = new List<string>();

        for (int i = 0; i < clusterAssignments.Length; i++)
        {
            var iso3 = nodeIndices[i];
            var node = network.Nodes.First(n => n.ISO3 == iso3);
            var clusterId = clusterAssignments[i];
            var positionClass = clusterToPosition[clusterId];

            // Calculate distance to centroid
            var distance = CalculateEuclideanDistance(standardizedFeatures[i], centroids[clusterId]);

            // Calculate structural score (0-100)
            var structuralScore = CalculateStructuralScore(features[i]);

            var position = new StructuralPosition
            {
                ISO3 = iso3,
                CountryName = iso3,
                Year = network.Year,
                PositionClass = positionClass,
                ClusterId = clusterId,
                DistanceToCentroid = distance,
                StructuralScore = structuralScore,
                Centrality = network.CentralityMetrics.FirstOrDefault(c => c.ISO3 == iso3),
                GDP = node.GDP,
                SDI = node.SDI,
                GVC_Backward = node.GVC_Backward
            };

            // Calculate confidence based on distance to centroid
            // Closer to centroid = higher confidence
            var maxDistance = centroids.Select(c => CalculateEuclideanDistance(c, centroids[clusterId])).Max();
            position.ConfidenceScore = maxDistance > 0 ? 1.0 - (distance / maxDistance) : 1.0;

            positions.Add(position);

            // Update node
            node.StructuralPosition = positionClass;

            // Add to lists
            switch (positionClass)
            {
                case StructuralPositionClass.Center:
                    centerCountries.Add(iso3);
                    break;
                case StructuralPositionClass.SemiPeriphery:
                    semiPeripheryCountries.Add(iso3);
                    break;
                case StructuralPositionClass.Periphery:
                    peripheryCountries.Add(iso3);
                    break;
            }
        }

        var result = new StructuralClusteringResult
        {
            Positions = positions,
            Year = network.Year,
            Algorithm = "K-Means",
            NumberOfClusters = k,
            CenterCountries = centerCountries,
            SemiPeripheryCountries = semiPeripheryCountries,
            PeripheryCountries = peripheryCountries
        };

        return await Task.FromResult(result);
    }

    private StructuralClusteringResult PerformThresholdClassification(TradeNetwork network)
    {
        _logger.LogInformation("Performing threshold-based classification");

        var positions = new List<StructuralPosition>();
        var centerCountries = new List<string>();
        var semiPeripheryCountries = new List<string>();
        var peripheryCountries = new List<string>();

        foreach (var node in network.Nodes)
        {
            var eigenvector = node.EigenvectorCentrality;
            var degree = (node.InDegreeCentrality + node.OutDegreeCentrality) / 2;
            var betweenness = node.BetweennessCentrality;

            // Classify based on thresholds
            StructuralPositionClass positionClass;

            if (eigenvector > 0.7 || (degree > 0.6 && betweenness > 0.5))
            {
                positionClass = StructuralPositionClass.Center;
                centerCountries.Add(node.ISO3);
            }
            else if (eigenvector < 0.3 && degree < 0.3)
            {
                positionClass = StructuralPositionClass.Periphery;
                peripheryCountries.Add(node.ISO3);
            }
            else
            {
                positionClass = StructuralPositionClass.SemiPeriphery;
                semiPeripheryCountries.Add(node.ISO3);
            }

            var structuralScore = CalculateStructuralScore(new[]
            {
                eigenvector,
                node.InDegreeCentrality,
                node.OutDegreeCentrality,
                betweenness,
                node.ClosenessCentrality
            });

            var position = new StructuralPosition
            {
                ISO3 = node.ISO3,
                CountryName = node.ISO3,
                Year = network.Year,
                PositionClass = positionClass,
                StructuralScore = structuralScore,
                Centrality = network.CentralityMetrics.FirstOrDefault(c => c.ISO3 == node.ISO3),
                GDP = node.GDP,
                SDI = node.SDI,
                GVC_Backward = node.GVC_Backward,
                ConfidenceScore = 1.0 // High confidence for threshold-based
            };

            positions.Add(position);
            node.StructuralPosition = positionClass;
        }

        return new StructuralClusteringResult
        {
            Positions = positions,
            Year = network.Year,
            Algorithm = "Threshold-Based",
            NumberOfClusters = 3,
            CenterCountries = centerCountries,
            SemiPeripheryCountries = semiPeripheryCountries,
            PeripheryCountries = peripheryCountries
        };
    }

    private List<double[]> StandardizeFeatures(List<double[]> features)
    {
        int numFeatures = features[0].Length;
        var standardized = new List<double[]>();

        // Calculate means and standard deviations
        var means = new double[numFeatures];
        var stdevs = new double[numFeatures];

        for (int j = 0; j < numFeatures; j++)
        {
            var values = features.Select(f => f[j]).ToList();
            means[j] = values.Average();
            stdevs[j] = Math.Sqrt(values.Select(v => Math.Pow(v - means[j], 2)).Average());
        }

        // Standardize
        foreach (var feature in features)
        {
            var standardizedFeature = new double[numFeatures];
            for (int j = 0; j < numFeatures; j++)
            {
                if (stdevs[j] > 0)
                {
                    standardizedFeature[j] = (feature[j] - means[j]) / stdevs[j];
                }
                else
                {
                    standardizedFeature[j] = 0;
                }
            }
            standardized.Add(standardizedFeature);
        }

        return standardized;
    }

    private (int[] assignments, double[][] centroids) RunKMeans(List<double[]> data, int k)
    {
        int n = data.Count;
        int dimensions = data[0].Length;

        // Initialize centroids randomly
        var random = new Random(42); // Fixed seed for reproducibility
        var centroids = new double[k][];
        var selectedIndices = new HashSet<int>();

        for (int i = 0; i < k; i++)
        {
            int idx;
            do
            {
                idx = random.Next(n);
            } while (selectedIndices.Contains(idx));

            selectedIndices.Add(idx);
            centroids[i] = (double[])data[idx].Clone();
        }

        int[] assignments = new int[n];
        bool changed = true;
        int iteration = 0;

        while (changed && iteration < MAX_KMEANS_ITERATIONS)
        {
            changed = false;

            // Assignment step
            for (int i = 0; i < n; i++)
            {
                double minDistance = double.MaxValue;
                int closestCentroid = 0;

                for (int j = 0; j < k; j++)
                {
                    double distance = CalculateEuclideanDistance(data[i], centroids[j]);
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        closestCentroid = j;
                    }
                }

                if (assignments[i] != closestCentroid)
                {
                    assignments[i] = closestCentroid;
                    changed = true;
                }
            }

            // Update step
            for (int j = 0; j < k; j++)
            {
                var clusterPoints = data.Where((_, idx) => assignments[idx] == j).ToList();

                if (clusterPoints.Count > 0)
                {
                    for (int d = 0; d < dimensions; d++)
                    {
                        centroids[j][d] = clusterPoints.Select(p => p[d]).Average();
                    }
                }
            }

            iteration++;
        }

        _logger.LogInformation($"K-Means converged after {iteration} iterations");

        return (assignments, centroids);
    }

    private Dictionary<int, StructuralPositionClass> MapClustersToPositions(
        int[] assignments,
        List<double[]> features,
        double[][] centroids,
        int k)
    {
        // Calculate average centrality for each cluster
        var clusterCentralities = new Dictionary<int, double>();

        for (int i = 0; i < k; i++)
        {
            var clusterFeatures = features.Where((_, idx) => assignments[idx] == i).ToList();
            if (clusterFeatures.Count > 0)
            {
                // Average of eigenvector and degree centrality
                var avgCentrality = clusterFeatures.Select(f => (f[0] + f[1] + f[2]) / 3.0).Average();
                clusterCentralities[i] = avgCentrality;
            }
            else
            {
                clusterCentralities[i] = 0;
            }
        }

        // Sort clusters by centrality and assign positions
        var sortedClusters = clusterCentralities.OrderByDescending(kvp => kvp.Value).ToList();

        var mapping = new Dictionary<int, StructuralPositionClass>();

        // Highest centrality = Center
        mapping[sortedClusters[0].Key] = StructuralPositionClass.Center;

        // Lowest centrality = Periphery
        mapping[sortedClusters[k - 1].Key] = StructuralPositionClass.Periphery;

        // Middle = Semi-Periphery
        for (int i = 1; i < k - 1; i++)
        {
            mapping[sortedClusters[i].Key] = StructuralPositionClass.SemiPeriphery;
        }

        return mapping;
    }

    private double CalculateEuclideanDistance(double[] a, double[] b)
    {
        double sum = 0;
        for (int i = 0; i < a.Length; i++)
        {
            sum += Math.Pow(a[i] - b[i], 2);
        }
        return Math.Sqrt(sum);
    }

    private double CalculateStructuralScore(double[] features)
    {
        // Weighted average of centrality metrics, scaled to 0-100
        // Weights: eigenvector 40%, degree 30%, betweenness 20%, closeness 10%
        var eigenvector = features[0];
        var inDegree = features[1];
        var outDegree = features[2];
        var betweenness = features[3];
        var closeness = features[4];

        var degree = (inDegree + outDegree) / 2.0;

        return 100.0 * (0.4 * eigenvector + 0.3 * degree + 0.2 * betweenness + 0.1 * closeness);
    }

    private void UpdateEdgeFlowTypes(TradeNetwork network, StructuralClusteringResult result)
    {
        var positionMap = result.Positions.ToDictionary(p => p.ISO3, p => p.PositionClass);

        foreach (var edge in network.Edges)
        {
            if (positionMap.TryGetValue(edge.SourceISO3, out var sourcePos) &&
                positionMap.TryGetValue(edge.TargetISO3, out var targetPos))
            {
                edge.FlowType = ClassifyFlowType(sourcePos, targetPos);
            }
        }

        _logger.LogInformation("Updated edge flow types based on structural positions");
    }

    private StructuralFlowType ClassifyFlowType(
        StructuralPositionClass source,
        StructuralPositionClass target)
    {
        if (source == StructuralPositionClass.Center && target == StructuralPositionClass.Center)
            return StructuralFlowType.CenterToCenter;

        if (source == StructuralPositionClass.Center && target == StructuralPositionClass.Periphery)
            return StructuralFlowType.CenterToPeriphery;

        if (source == StructuralPositionClass.Periphery && target == StructuralPositionClass.Center)
            return StructuralFlowType.PeripheryToCenter;

        if (source == StructuralPositionClass.Periphery && target == StructuralPositionClass.Periphery)
            return StructuralFlowType.PeripheryToPeriphery;

        return StructuralFlowType.SemiPeripheryInvolved;
    }
}
