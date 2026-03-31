using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Models.Network;
using Microsoft.Extensions.Logging;

namespace ResearchAutomation.Agents.Core.Agents.NetworkAgents;

/// <summary>
/// Agent responsible for analyzing temporal evolution of trade networks
/// Identifies:
/// - Upgraders: countries improving their structural position
/// - Downgraders: countries worsening their structural position
/// - Centrality trends
/// - Community stability
/// - Structural mobility patterns
/// </summary>
public class TemporalNetworkAgent : BaseAgent
{
    public override AgentType Type => AgentType.TemporalNetworkAnalyzer;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability>
        {
            AgentCapability.AnalyzeTemporalNetworks
        };

    public TemporalNetworkAgent(ILogger logger)
        : base(logger, "TemporalNetwork")
    {
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(AgentTask task, CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            _logger.LogInformation("📈 TemporalNetworkAgent starting temporal analysis");

            // Extract parameters
            var networks = GetParameter<List<TradeNetwork>>(task, "networks");
            var startYear = GetParameter<int?>(task, "startYear");
            var endYear = GetParameter<int?>(task, "endYear");

            if (networks == null || networks.Count == 0)
            {
                return AgentResult.Failure(task.TaskId, AgentId, "No networks provided");
            }

            // Sort networks by year
            networks = networks.OrderBy(n => n.Year).ToList();

            if (!startYear.HasValue)
            {
                startYear = networks.First().Year;
            }

            if (!endYear.HasValue)
            {
                endYear = networks.Last().Year;
            }

            _logger.LogInformation($"Analyzing temporal evolution from {startYear} to {endYear} ({networks.Count} networks)");

            // Analyze temporal evolution
            var result = await AnalyzeTemporalEvolutionAsync(networks, startYear.Value, endYear.Value, cancellationToken);

            _logger.LogInformation(
                $"✅ Temporal analysis complete: {result.Upgraders.Count} upgraders, " +
                $"{result.Downgraders.Count} downgraders, {result.StableCountries.Count} stable");

            var duration = (DateTime.UtcNow - startTime).TotalSeconds;

            var agentResult = AgentResult.Success(task.TaskId, AgentId)
                .WithData("temporalResult", result)
                .WithData("upgraders", result.Upgraders)
                .WithData("downgraders", result.Downgraders)
                .WithData("stableCountries", result.StableCountries);

            agentResult.Metadata["duration"] = duration.ToString("F3");
            agentResult.Metadata["yearsAnalyzed"] = networks.Count.ToString();

            return agentResult;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error analyzing temporal networks");
            return AgentResult.Failure(task.TaskId, AgentId, $"Temporal analysis failed: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Analyze temporal evolution across multiple years
    /// </summary>
    private async Task<TemporalAnalysisResult> AnalyzeTemporalEvolutionAsync(
        List<TradeNetwork> networks,
        int startYear,
        int endYear,
        CancellationToken cancellationToken)
    {
        // Get all countries that appear in any network
        var allCountries = networks
            .SelectMany(n => n.Nodes.Select(node => node.ISO3))
            .Distinct()
            .OrderBy(iso3 => iso3)
            .ToList();

        _logger.LogInformation($"Tracking {allCountries.Count} countries over {networks.Count} years");

        // Analyze each country's trajectory
        var trajectories = new List<CountryTrajectory>();

        foreach (var iso3 in allCountries)
        {
            var trajectory = AnalyzeCountryTrajectory(iso3, networks, startYear, endYear);
            trajectories.Add(trajectory);
        }

        // Classify countries as upgraders, downgraders, or stable
        var upgraders = trajectories
            .Where(t => t.OverallTrend == TrajectoryTrend.Ascending && t.PositionChange > 0)
            .OrderByDescending(t => t.PositionChange)
            .ToList();

        var downgraders = trajectories
            .Where(t => t.OverallTrend == TrajectoryTrend.Descending && t.PositionChange < 0)
            .OrderBy(t => t.PositionChange)
            .ToList();

        var stable = trajectories
            .Where(t => t.OverallTrend == TrajectoryTrend.Stable)
            .ToList();

        // Analyze structural shifts
        var structuralShifts = AnalyzeStructuralShifts(networks);

        // Analyze community stability
        var communityStability = AnalyzeCommunityStability(networks);

        var result = new TemporalAnalysisResult
        {
            StartYear = startYear,
            EndYear = endYear,
            NumberOfYears = networks.Count,
            CountriesAnalyzed = allCountries.Count,
            Trajectories = trajectories,
            Upgraders = upgraders,
            Downgraders = downgraders,
            StableCountries = stable,
            StructuralShifts = structuralShifts,
            CommunityEvolutions = communityStability
        };

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Analyze a single country's trajectory over time
    /// </summary>
    private CountryTrajectory AnalyzeCountryTrajectory(
        string iso3,
        List<TradeNetwork> networks,
        int startYear,
        int endYear)
    {
        var trajectory = new CountryTrajectory
        {
            ISO3 = iso3,
            StartYear = startYear,
            EndYear = endYear
        };

        // Collect year-by-year data
        foreach (var network in networks)
        {
            var node = network.Nodes.FirstOrDefault(n => n.ISO3 == iso3);
            if (node != null)
            {
                trajectory.YearlyCentrality[network.Year] = node.CompositeCentralityScore;
                trajectory.YearlyPosition[network.Year] = node.StructuralPosition;

                if (node.CommunityId.HasValue)
                {
                    trajectory.YearlyCommunity[network.Year] = node.CommunityId.Value;
                }
            }
        }

        // Calculate start and end values
        if (trajectory.YearlyCentrality.Count >= 2)
        {
            var orderedYears = trajectory.YearlyCentrality.Keys.OrderBy(y => y).ToList();
            var firstYear = orderedYears.First();
            var lastYear = orderedYears.Last();

            trajectory.StartCentrality = trajectory.YearlyCentrality[firstYear];
            trajectory.EndCentrality = trajectory.YearlyCentrality[lastYear];
            trajectory.CentralityChange = trajectory.EndCentrality - trajectory.StartCentrality;

            // Position change (numerically: Center=2, SemiPeriphery=1, Periphery=0)
            trajectory.StartPosition = trajectory.YearlyPosition[firstYear];
            trajectory.EndPosition = trajectory.YearlyPosition[lastYear];
            trajectory.PositionChange = GetPositionValue(trajectory.EndPosition) - GetPositionValue(trajectory.StartPosition);

            // Determine trend
            trajectory.OverallTrend = DetermineTrend(trajectory.YearlyCentrality);

            // Calculate volatility (standard deviation of year-to-year changes)
            var changes = new List<double>();
            for (int i = 1; i < orderedYears.Count; i++)
            {
                var prevYear = orderedYears[i - 1];
                var currYear = orderedYears[i];
                if (trajectory.YearlyCentrality.ContainsKey(prevYear) && trajectory.YearlyCentrality.ContainsKey(currYear))
                {
                    changes.Add(trajectory.YearlyCentrality[currYear] - trajectory.YearlyCentrality[prevYear]);
                }
            }

            if (changes.Count > 0)
            {
                var mean = changes.Average();
                trajectory.Volatility = Math.Sqrt(changes.Select(c => Math.Pow(c - mean, 2)).Average());
            }
        }

        return trajectory;
    }

    /// <summary>
    /// Get numeric value for structural position (for comparison)
    /// </summary>
    private int GetPositionValue(StructuralPositionClass position)
    {
        return position switch
        {
            StructuralPositionClass.Center => 2,
            StructuralPositionClass.SemiPeriphery => 1,
            StructuralPositionClass.Periphery => 0,
            _ => 0
        };
    }

    /// <summary>
    /// Determine overall trend from time series
    /// </summary>
    private TrajectoryTrend DetermineTrend(Dictionary<int, double> timeSeries)
    {
        if (timeSeries.Count < 2)
        {
            return TrajectoryTrend.Stable;
        }

        var years = timeSeries.Keys.OrderBy(y => y).ToList();
        var values = years.Select(y => timeSeries[y]).ToList();

        // Simple linear regression
        double sumX = 0, sumY = 0, sumXY = 0, sumX2 = 0;
        int n = values.Count;

        for (int i = 0; i < n; i++)
        {
            double x = i;
            double y = values[i];
            sumX += x;
            sumY += y;
            sumXY += x * y;
            sumX2 += x * x;
        }

        double slope = (n * sumXY - sumX * sumY) / (n * sumX2 - sumX * sumX);

        // Classify based on slope
        if (slope > 0.01)
        {
            return TrajectoryTrend.Ascending;
        }
        else if (slope < -0.01)
        {
            return TrajectoryTrend.Descending;
        }
        else
        {
            return TrajectoryTrend.Stable;
        }
    }

    /// <summary>
    /// Analyze structural shifts between positions over time
    /// </summary>
    private List<StructuralShift> AnalyzeStructuralShifts(List<TradeNetwork> networks)
    {
        var shifts = new List<StructuralShift>();

        // Find countries that changed positions between consecutive years
        for (int i = 1; i < networks.Count; i++)
        {
            var prevNetwork = networks[i - 1];
            var currNetwork = networks[i];

            foreach (var currNode in currNetwork.Nodes)
            {
                var prevNode = prevNetwork.Nodes.FirstOrDefault(n => n.ISO3 == currNode.ISO3);
                if (prevNode != null && prevNode.StructuralPosition != currNode.StructuralPosition)
                {
                    var shift = new StructuralShift
                    {
                        ISO3 = currNode.ISO3,
                        Year = currNetwork.Year,
                        FromPosition = prevNode.StructuralPosition,
                        ToPosition = currNode.StructuralPosition,
                        IsUpgrade = GetPositionValue(currNode.StructuralPosition) > GetPositionValue(prevNode.StructuralPosition)
                    };

                    shifts.Add(shift);
                }
            }
        }

        return shifts.OrderBy(s => s.Year).ThenBy(s => s.ISO3).ToList();
    }

    /// <summary>
    /// Analyze community membership stability over time
    /// </summary>
    private List<CommunityEvolution> AnalyzeCommunityStability(List<TradeNetwork> networks)
    {
        var evolutions = new List<CommunityEvolution>();

        // Get all countries
        var allCountries = networks
            .SelectMany(n => n.Nodes.Select(node => node.ISO3))
            .Distinct()
            .ToList();

        foreach (var iso3 in allCountries)
        {
            var yearlyCommunities = new Dictionary<int, int>();

            foreach (var network in networks)
            {
                var node = network.Nodes.FirstOrDefault(n => n.ISO3 == iso3);
                if (node?.CommunityId.HasValue == true)
                {
                    yearlyCommunities[network.Year] = node.CommunityId.Value;
                }
            }

            if (yearlyCommunities.Count >= 2)
            {
                var orderedYears = yearlyCommunities.Keys.OrderBy(y => y).ToList();
                var startYear = orderedYears.First();
                var endYear = orderedYears.Last();

                // Count switches
                int switches = 0;
                for (int i = 1; i < orderedYears.Count; i++)
                {
                    if (yearlyCommunities[orderedYears[i]] != yearlyCommunities[orderedYears[i - 1]])
                    {
                        switches++;
                    }
                }

                // Stability = 1 - (switches / possible_switches)
                double stability = orderedYears.Count > 1
                    ? 1.0 - ((double)switches / (orderedYears.Count - 1))
                    : 1.0;

                var evolution = new CommunityEvolution
                {
                    ISO3 = iso3,
                    StartYear = startYear,
                    EndYear = endYear,
                    StartCommunity = yearlyCommunities[startYear],
                    EndCommunity = yearlyCommunities[endYear],
                    NumberOfSwitches = switches,
                    Stability = stability,
                    YearlyCommunities = yearlyCommunities
                };

                evolutions.Add(evolution);
            }
        }

        return evolutions;
    }
}
