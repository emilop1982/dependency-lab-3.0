using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Models.Network;
using Microsoft.Extensions.Logging;

namespace ResearchAutomation.Agents.Core.Agents.NetworkAgents;

/// <summary>
/// Agent responsible for detecting communities/modules in trade networks
/// Implements the Louvain algorithm for modularity optimization
/// Identifies trade blocks, regional communities, and integration patterns
/// </summary>
public class CommunityDetectionAgent : BaseAgent
{
    private const int MAX_LOUVAIN_ITERATIONS = 100;
    private const double MODULARITY_TOLERANCE = 1e-8;

    public override AgentType Type => AgentType.CommunityDetector;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability>
        {
            AgentCapability.DetectCommunities
        };

    public CommunityDetectionAgent(ILogger logger)
        : base(logger, "CommunityDetection")
    {
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(AgentTask task, CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            _logger.LogInformation("🔍 CommunityDetectionAgent starting community detection");

            // Extract parameters
            var network = GetParameter<TradeNetwork>(task, "network");
            var useWeighted = GetParameter<bool?>(task, "useWeighted") ?? true;
            var resolution = GetParameter<double?>(task, "resolution") ?? 1.0;

            if (network == null)
            {
                return AgentResult.Failure(task.TaskId, AgentId, "No network provided");
            }

            if (network.Nodes.Count == 0)
            {
                return AgentResult.Failure(task.TaskId, AgentId, "Network has no nodes");
            }

            _logger.LogInformation($"Detecting communities for {network.Nodes.Count} nodes, {network.Edges.Count} edges");

            // Run Louvain algorithm
            var result = await RunLouvainAlgorithmAsync(network, useWeighted, resolution, cancellationToken);

            // Update network nodes with community assignments
            UpdateNetworkNodesWithCommunities(network, result);

            _logger.LogInformation(
                $"✅ Community detection complete: {result.NumberOfCommunities} communities found, " +
                $"modularity = {result.Modularity:F4}");

            var duration = (DateTime.UtcNow - startTime).TotalSeconds;

            var agentResult = AgentResult.Success(task.TaskId, AgentId)
                .WithData("communityResult", result)
                .WithData("network", network)
                .WithData("numberOfCommunities", result.NumberOfCommunities)
                .WithData("modularity", result.Modularity)
                .WithData("communities", result.Communities);

            agentResult.Metadata["duration"] = duration.ToString("F3");
            agentResult.Metadata["algorithm"] = "Louvain";
            agentResult.Metadata["modularity"] = result.Modularity.ToString("F4");

            return agentResult;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error detecting communities");
            return AgentResult.Failure(task.TaskId, AgentId, $"Community detection failed: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Run the Louvain algorithm for community detection
    /// </summary>
    private async Task<CommunityDetectionResult> RunLouvainAlgorithmAsync(
        TradeNetwork network,
        bool useWeighted,
        double resolution,
        CancellationToken cancellationToken)
    {
        int n = network.Nodes.Count;

        // Create node index mapping
        var nodeToIndex = new Dictionary<string, int>();
        var indexToNode = new Dictionary<int, string>();

        for (int i = 0; i < network.Nodes.Count; i++)
        {
            var iso3 = network.Nodes[i].ISO3;
            nodeToIndex[iso3] = i;
            indexToNode[i] = iso3;
        }

        // Build adjacency matrix with weights
        var adjacency = BuildWeightedAdjacencyMatrix(network, nodeToIndex, useWeighted);

        // Calculate total weight of network
        double totalWeight = 0;
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                totalWeight += adjacency[i, j];
            }
        }
        totalWeight /= 2.0; // Undirected network

        // Initialize: each node in its own community
        var communityAssignment = new int[n];
        for (int i = 0; i < n; i++)
        {
            communityAssignment[i] = i;
        }

        bool improved = true;
        int iteration = 0;
        double previousModularity = -1;

        while (improved && iteration < MAX_LOUVAIN_ITERATIONS)
        {
            improved = false;
            iteration++;

            // Phase 1: Optimize modularity by moving nodes
            for (int node = 0; node < n; node++)
            {
                int originalCommunity = communityAssignment[node];
                double bestModularityGain = 0;
                int bestCommunity = originalCommunity;

                // Calculate modularity gain for moving to each neighbor's community
                var neighborCommunities = GetNeighborCommunities(node, communityAssignment, adjacency);

                foreach (var targetCommunity in neighborCommunities)
                {
                    if (targetCommunity == originalCommunity)
                        continue;

                    // Calculate modularity gain
                    double gain = CalculateModularityGain(
                        node, originalCommunity, targetCommunity,
                        communityAssignment, adjacency, totalWeight, resolution);

                    if (gain > bestModularityGain)
                    {
                        bestModularityGain = gain;
                        bestCommunity = targetCommunity;
                    }
                }

                // Move node if beneficial
                if (bestCommunity != originalCommunity)
                {
                    communityAssignment[node] = bestCommunity;
                    improved = true;
                }
            }

            // Calculate current modularity
            double currentModularity = CalculateModularity(communityAssignment, adjacency, totalWeight, resolution);

            _logger.LogDebug($"Iteration {iteration}: Modularity = {currentModularity:F4}");

            // Check convergence
            if (Math.Abs(currentModularity - previousModularity) < MODULARITY_TOLERANCE)
            {
                _logger.LogInformation($"Louvain converged after {iteration} iterations");
                break;
            }

            previousModularity = currentModularity;
        }

        // Renumber communities sequentially
        var communityMapping = RenumberCommunities(communityAssignment);

        // Build result
        var result = BuildCommunityDetectionResult(
            network, communityAssignment, communityMapping, adjacency, totalWeight, resolution, indexToNode);

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Build weighted adjacency matrix from network
    /// </summary>
    private double[,] BuildWeightedAdjacencyMatrix(
        TradeNetwork network,
        Dictionary<string, int> nodeToIndex,
        bool useWeighted)
    {
        int n = network.Nodes.Count;
        var adjacency = new double[n, n];

        foreach (var edge in network.Edges)
        {
            if (nodeToIndex.TryGetValue(edge.SourceISO3, out var sourceIdx) &&
                nodeToIndex.TryGetValue(edge.TargetISO3, out var targetIdx))
            {
                double weight = useWeighted ? Math.Log10(edge.TradeValue + 1) : 1.0;

                // Treat as undirected: add weight in both directions
                adjacency[sourceIdx, targetIdx] += weight;
                adjacency[targetIdx, sourceIdx] += weight;
            }
        }

        return adjacency;
    }

    /// <summary>
    /// Get all unique communities of neighbors
    /// </summary>
    private HashSet<int> GetNeighborCommunities(int node, int[] communityAssignment, double[,] adjacency)
    {
        int n = adjacency.GetLength(0);
        var communities = new HashSet<int> { communityAssignment[node] }; // Include own community

        for (int i = 0; i < n; i++)
        {
            if (adjacency[node, i] > 0)
            {
                communities.Add(communityAssignment[i]);
            }
        }

        return communities;
    }

    /// <summary>
    /// Calculate modularity gain from moving a node to a different community
    /// </summary>
    private double CalculateModularityGain(
        int node,
        int fromCommunity,
        int toCommunity,
        int[] communityAssignment,
        double[,] adjacency,
        double totalWeight,
        double resolution)
    {
        int n = adjacency.GetLength(0);

        // Calculate degree of node
        double nodeDegree = 0;
        for (int i = 0; i < n; i++)
        {
            nodeDegree += adjacency[node, i];
        }

        // Calculate sum of weights from node to nodes in target community
        double edgesToTarget = 0;
        for (int i = 0; i < n; i++)
        {
            if (communityAssignment[i] == toCommunity && i != node)
            {
                edgesToTarget += adjacency[node, i];
            }
        }

        // Calculate sum of weights from node to nodes in original community
        double edgesFromOriginal = 0;
        for (int i = 0; i < n; i++)
        {
            if (communityAssignment[i] == fromCommunity && i != node)
            {
                edgesFromOriginal += adjacency[node, i];
            }
        }

        // Calculate total degree of target community
        double targetCommunityDegree = 0;
        for (int i = 0; i < n; i++)
        {
            if (communityAssignment[i] == toCommunity)
            {
                for (int j = 0; j < n; j++)
                {
                    targetCommunityDegree += adjacency[i, j];
                }
            }
        }

        // Calculate total degree of original community
        double originalCommunityDegree = 0;
        for (int i = 0; i < n; i++)
        {
            if (communityAssignment[i] == fromCommunity)
            {
                for (int j = 0; j < n; j++)
                {
                    originalCommunityDegree += adjacency[i, j];
                }
            }
        }

        double m2 = 2.0 * totalWeight;

        // Modularity gain formula
        double gainToTarget = edgesToTarget - resolution * (nodeDegree * targetCommunityDegree) / m2;
        double lossFromOriginal = edgesFromOriginal - resolution * (nodeDegree * (originalCommunityDegree - nodeDegree)) / m2;

        return gainToTarget - lossFromOriginal;
    }

    /// <summary>
    /// Calculate overall modularity of the current partition
    /// </summary>
    private double CalculateModularity(int[] communityAssignment, double[,] adjacency, double totalWeight, double resolution)
    {
        int n = adjacency.GetLength(0);
        double modularity = 0;
        double m2 = 2.0 * totalWeight;

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (communityAssignment[i] == communityAssignment[j])
                {
                    double ki = 0, kj = 0;
                    for (int k = 0; k < n; k++)
                    {
                        ki += adjacency[i, k];
                        kj += adjacency[j, k];
                    }

                    modularity += adjacency[i, j] - resolution * (ki * kj) / m2;
                }
            }
        }

        return modularity / m2;
    }

    /// <summary>
    /// Renumber communities to be sequential starting from 0
    /// </summary>
    private Dictionary<int, int> RenumberCommunities(int[] communityAssignment)
    {
        var uniqueCommunities = communityAssignment.Distinct().OrderBy(c => c).ToList();
        var mapping = new Dictionary<int, int>();

        for (int i = 0; i < uniqueCommunities.Count; i++)
        {
            mapping[uniqueCommunities[i]] = i;
        }

        // Update assignments
        for (int i = 0; i < communityAssignment.Length; i++)
        {
            communityAssignment[i] = mapping[communityAssignment[i]];
        }

        return mapping;
    }

    /// <summary>
    /// Build the final community detection result
    /// </summary>
    private CommunityDetectionResult BuildCommunityDetectionResult(
        TradeNetwork network,
        int[] communityAssignment,
        Dictionary<int, int> communityMapping,
        double[,] adjacency,
        double totalWeight,
        double resolution,
        Dictionary<int, string> indexToNode)
    {
        int n = network.Nodes.Count;
        int numCommunities = communityMapping.Values.Max() + 1;

        // Calculate final modularity
        double modularity = CalculateModularity(communityAssignment, adjacency, totalWeight, resolution);

        // Build communities
        var communities = new List<TradeCommunity>();

        for (int communityId = 0; communityId < numCommunities; communityId++)
        {
            var members = new List<string>();
            double totalTrade = 0;
            double internalTrade = 0;

            // Get members
            for (int i = 0; i < n; i++)
            {
                if (communityAssignment[i] == communityId)
                {
                    members.Add(indexToNode[i]);
                }
            }

            // Calculate trade statistics
            for (int i = 0; i < n; i++)
            {
                if (communityAssignment[i] == communityId)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (adjacency[i, j] > 0)
                        {
                            totalTrade += adjacency[i, j];
                            if (communityAssignment[j] == communityId)
                            {
                                internalTrade += adjacency[i, j];
                            }
                        }
                    }
                }
            }

            double cohesion = totalTrade > 0 ? internalTrade / totalTrade : 0;

            var community = new TradeCommunity
            {
                CommunityId = communityId,
                CommunityName = $"Community {communityId + 1}",
                Members = members,
                Size = members.Count,
                InternalTrade = internalTrade / 2.0, // Undirected, so divide by 2
                ExternalTrade = (totalTrade - internalTrade) / 2.0,
                TotalTrade = totalTrade / 2.0,
                Cohesion = cohesion,
                Year = network.Year
            };

            communities.Add(community);
        }

        // Sort communities by size
        communities = communities.OrderByDescending(c => c.Size).ToList();

        // Build country memberships
        var countryMemberships = new List<CountryCommunityMembership>();

        for (int i = 0; i < n; i++)
        {
            var iso3 = indexToNode[i];
            var node = network.Nodes.First(n => n.ISO3 == iso3);
            var communityId = communityAssignment[i];
            var community = communities.First(c => c.CommunityId == communityId);

            var membership = new CountryCommunityMembership
            {
                ISO3 = iso3,
                CountryName = iso3,
                CommunityId = communityId,
                CommunityName = community.CommunityName,
                Year = network.Year,
                Centrality = network.CentralityMetrics?.FirstOrDefault(c => c.ISO3 == iso3)
            };

            countryMemberships.Add(membership);
        }

        return new CommunityDetectionResult
        {
            Year = network.Year,
            Algorithm = "Louvain",
            NumberOfCommunities = numCommunities,
            Modularity = modularity,
            Resolution = resolution,
            Communities = communities,
            CountryMemberships = countryMemberships
        };
    }

    /// <summary>
    /// Update network nodes with community assignments
    /// </summary>
    private void UpdateNetworkNodesWithCommunities(TradeNetwork network, CommunityDetectionResult result)
    {
        var membershipDict = result.CountryMemberships.ToDictionary(m => m.ISO3);

        foreach (var node in network.Nodes)
        {
            if (membershipDict.TryGetValue(node.ISO3, out var membership))
            {
                node.CommunityId = membership.CommunityId;
            }
        }

        _logger.LogInformation("Updated network nodes with community assignments");
    }
}
