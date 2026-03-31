using Microsoft.Extensions.Logging;
using ResearchAutomation.Agents.Core.Agents.Base;
using System.Text;
using System.Text.Json;

namespace ResearchAutomation.Agents.Core.Agents.ReportingAgents;

/// <summary>
/// Agent that retrieves and formats analysis results for AI report generation.
/// Loads network analysis, SDI analysis, and econometric results from JSON files
/// and formats them as structured Markdown tables for LLM consumption.
/// </summary>
public class AnalysisContextRetrieverAgent : BaseAgent
{
    public override AgentType Type => AgentType.AnalysisContextRetriever;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability>
        {
            AgentCapability.DataRetrieval,
            AgentCapability.DataTransformation
        };

    private readonly string _outputPath;

    public AnalysisContextRetrieverAgent(ILogger logger)
        : base(logger, "AnalysisContextRetrieverAgent")
    {
        _outputPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "..", "..", "Data", "output"
        );

        _logger.LogInformation("AnalysisContextRetrieverAgent initialized. Output path: {Path}", _outputPath);
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(
        AgentTask task,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("AnalysisContextRetrieverAgent executing task: {TaskId}", task.TaskId);

        try
        {
            var context = new StringBuilder();
            var loadedSources = new List<string>();

            // Get parameters
            var networkAnalysisIds = GetParameter<string[]>(task, "networkAnalysisIds") ?? Array.Empty<string>();
            var sdiAnalysisIds = GetParameter<string[]>(task, "sdiAnalysisIds") ?? Array.Empty<string>();
            var econometricResultIds = GetParameter<string[]>(task, "econometricResultIds") ?? Array.Empty<string>();
            var descriptiveStatsIds = GetParameter<string[]>(task, "descriptiveStatsIds") ?? Array.Empty<string>();
            var correlationAnalysisIds = GetParameter<string[]>(task, "correlationAnalysisIds") ?? Array.Empty<string>();

            // Load descriptive statistics results (FIRST - academic order)
            foreach (var id in descriptiveStatsIds)
            {
                if (await LoadDescriptiveStatistics(context, id))
                {
                    loadedSources.Add($"Descriptive Stats: {id}");
                }
            }

            // Load correlation analysis results (SECOND - before regressions)
            foreach (var id in correlationAnalysisIds)
            {
                if (await LoadCorrelationAnalysis(context, id))
                {
                    loadedSources.Add($"Correlation: {id}");
                }
            }

            // Load econometric results (THIRD - now with correlation context)
            foreach (var id in econometricResultIds)
            {
                if (await LoadEconometricResults(context, id))
                {
                    loadedSources.Add($"Econometric: {id}");
                }
            }

            // Load network analysis results (FOURTH)
            foreach (var id in networkAnalysisIds)
            {
                if (await LoadNetworkAnalysis(context, id))
                {
                    loadedSources.Add($"Network: {id}");
                }
            }

            // Load SDI analysis results (FIFTH)
            foreach (var id in sdiAnalysisIds)
            {
                if (await LoadSDIAnalysis(context, id))
                {
                    loadedSources.Add($"SDI: {id}");
                }
            }

            _logger.LogInformation("Loaded {Count} analysis sources: {Sources}",
                loadedSources.Count, string.Join(", ", loadedSources));

            return AgentResult.Success(task.TaskId, AgentId)
                .WithData("analysisContext", context.ToString())
                .WithData("loadedSources", loadedSources.ToArray())
                .WithData("totalCharacters", context.Length);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving analysis context");
            return AgentResult.Failure(task.TaskId, AgentId, $"Error: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Load network analysis results and format as Markdown
    /// </summary>
    private async Task<bool> LoadNetworkAnalysis(StringBuilder context, string analysisId)
    {
        try
        {
            var filePath = Path.Combine(_outputPath, $"{analysisId}.json");

            if (!File.Exists(filePath))
            {
                _logger.LogWarning("Network analysis file not found: {Path}", filePath);
                return false;
            }

            var json = await File.ReadAllTextAsync(filePath);
            var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            context.AppendLine();
            context.AppendLine("# ========================================");
            context.AppendLine($"# NETWORK ANALYSIS: {analysisId}");
            context.AppendLine("# ========================================");
            context.AppendLine();

            // Check for visualization HTML file
            var htmlPath = Path.Combine(_outputPath, $"{analysisId}.html");
            var hasVisualization = File.Exists(htmlPath);

            // Extract network metadata
            if (root.TryGetProperty("metadata", out var metadata))
            {
                context.AppendLine("## Network Metadata");
                context.AppendLine();

                if (metadata.TryGetProperty("year", out var year))
                    context.AppendLine($"- **Year**: {year.GetInt32()}");

                if (metadata.TryGetProperty("threshold", out var threshold))
                    context.AppendLine($"- **Threshold**: {threshold.GetDouble():N0}");

                if (metadata.TryGetProperty("nodes", out var nodes))
                    context.AppendLine($"- **Nodes**: {nodes.GetInt32()}");

                if (metadata.TryGetProperty("edges", out var edges))
                    context.AppendLine($"- **Edges**: {edges.GetInt32()}");

                context.AppendLine();
            }

            // Add visualization reference if available
            if (hasVisualization)
            {
                context.AppendLine("## 📊 Interactive Visualizations Available");
                context.AppendLine();
                context.AppendLine($"**IMPORTANT**: Interactive network visualization is available at: `Data/output/{analysisId}.html`");
                context.AppendLine();
                context.AppendLine("This HTML file contains:");
                context.AppendLine("- Interactive network graph with drag-and-drop nodes");
                context.AppendLine("- Centrality metrics visualization (eigenvector, degree, betweenness)");
                context.AppendLine("- Community detection coloring");
                context.AppendLine("- Country-level trade flow details");
                context.AppendLine("- Zoom, pan, and hover interactions");
                context.AppendLine();
                context.AppendLine("**In your report**: Reference this visualization by mentioning \"Interactive network graph available in accompanying HTML file\" or \"See network_XXXX.html for interactive visualization\".");
                context.AppendLine();
            }

            // Extract top central nodes
            if (root.TryGetProperty("elements", out var elements))
            {
                if (elements.TryGetProperty("nodes", out var nodesArray))
                {
                    context.AppendLine("## Top 20 Central Countries");
                    context.AppendLine();
                    context.AppendLine("| Rank | Country | Eigenvector | Degree | Betweenness | Position | Exports (USD) | Imports (USD) |");
                    context.AppendLine("|------|---------|-------------|--------|-------------|----------|---------------|---------------|");

                    var nodesList = nodesArray.EnumerateArray()
                        .Select(n => n.GetProperty("data"))
                        .OrderByDescending(n => n.GetProperty("eigenvector").GetDouble())
                        .Take(20)
                        .ToList();

                    int rank = 1;
                    foreach (var node in nodesList)
                    {
                        var id = node.GetProperty("id").GetString() ?? "N/A";
                        var eigenvector = node.GetProperty("eigenvector").GetDouble();
                        var degree = node.GetProperty("degree").GetDouble();
                        var betweenness = node.GetProperty("betweenness").GetDouble();
                        var position = node.GetProperty("position").GetString() ?? "N/A";
                        var exports = node.TryGetProperty("exports", out var exp) ? exp.GetDouble() : 0;
                        var imports = node.TryGetProperty("imports", out var imp) ? imp.GetDouble() : 0;

                        context.AppendLine($"| {rank} | {id} | {eigenvector:F4} | {degree:F4} | {betweenness:F4} | {position} | ${exports:N0} | ${imports:N0} |");
                        rank++;
                    }

                    context.AppendLine();
                }
            }

            // Extract community information if available
            if (root.TryGetProperty("communities", out var communities))
            {
                context.AppendLine("## Community Detection Results");
                context.AppendLine();

                var communityCount = communities.EnumerateArray().Count();
                context.AppendLine($"**Total Communities Detected**: {communityCount}");
                context.AppendLine();

                // Show largest communities
                var topCommunities = communities.EnumerateArray()
                    .OrderByDescending(c => c.GetProperty("memberCount").GetInt32())
                    .Take(5)
                    .ToList();

                context.AppendLine("### Top 5 Largest Communities");
                context.AppendLine();
                context.AppendLine("| Community ID | Members | Key Countries |");
                context.AppendLine("|--------------|---------|---------------|");

                foreach (var community in topCommunities)
                {
                    var commId = community.GetProperty("communityId").GetString() ?? "N/A";
                    var memberCount = community.GetProperty("memberCount").GetInt32();

                    var keyMembers = "N/A";
                    if (community.TryGetProperty("members", out var members))
                    {
                        keyMembers = string.Join(", ", members.EnumerateArray()
                            .Take(5)
                            .Select(m => m.GetString() ?? ""));
                    }

                    context.AppendLine($"| {commId} | {memberCount} | {keyMembers} |");
                }

                context.AppendLine();
            }

            _logger.LogDebug("Loaded network analysis: {Id} ({Length} chars)",
                analysisId, context.Length);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading network analysis: {Id}", analysisId);
            return false;
        }
    }

    /// <summary>
    /// Load SDI analysis results and format as Markdown
    /// </summary>
    private async Task<bool> LoadSDIAnalysis(StringBuilder context, string analysisId)
    {
        try
        {
            var filePath = Path.Combine(_outputPath, $"{analysisId}.json");

            if (!File.Exists(filePath))
            {
                _logger.LogWarning("SDI analysis file not found: {Path}", filePath);
                return false;
            }

            var json = await File.ReadAllTextAsync(filePath);
            var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            context.AppendLine();
            context.AppendLine("# ========================================");
            context.AppendLine($"# SDI ANALYSIS: {analysisId}");
            context.AppendLine("# ========================================");
            context.AppendLine();

            // Check for visualization HTML file
            var htmlPath = Path.Combine(_outputPath, $"{analysisId}.html");
            var hasVisualization = File.Exists(htmlPath);

            // Extract metadata
            if (root.TryGetProperty("metadata", out var metadata))
            {
                context.AppendLine("## SDI Metadata");
                context.AppendLine();

                if (metadata.TryGetProperty("year", out var year))
                    context.AppendLine($"- **Year**: {year.GetInt32()}");

                if (metadata.TryGetProperty("countries", out var countries))
                    context.AppendLine($"- **Countries Analyzed**: {countries.GetInt32()}");

                if (metadata.TryGetProperty("region", out var region))
                    context.AppendLine($"- **Region**: {region.GetString()}");

                context.AppendLine();
            }

            // Add visualization reference if available
            if (hasVisualization)
            {
                context.AppendLine("## 📊 Interactive Visualizations Available");
                context.AppendLine();
                context.AppendLine($"**IMPORTANT**: Interactive SDI visualization is available at: `Data/output/{analysisId}.html`");
                context.AppendLine();
                context.AppendLine("This HTML file contains:");
                context.AppendLine("- SDI scores by country (bar charts)");
                context.AppendLine("- Component breakdown radar charts (CD, FD, PD, TD, ND, DD)");
                context.AppendLine("- Geographic distribution maps");
                context.AppendLine("- Time series evolution graphs");
                context.AppendLine("- Interactive filtering and sorting");
                context.AppendLine();
                context.AppendLine("**In your report**: Reference this visualization by mentioning \"See sdi_XXXX.html for interactive SDI component breakdown\" or \"Interactive visualizations available in accompanying HTML file\".");
                context.AppendLine();
            }

            // Extract SDI scores
            if (root.TryGetProperty("results", out var results))
            {
                context.AppendLine("## SDI Scores by Country");
                context.AppendLine();
                context.AppendLine("| Rank | Country | SDI | CD | FD | PD | TD | ND | DD | Classification |");
                context.AppendLine("|------|---------|-----|----|----|----|----|----|----|----------------|");

                var resultsList = results.EnumerateArray()
                    .OrderByDescending(r => r.GetProperty("sdi_total").GetDouble())
                    .Take(30)
                    .ToList();

                int rank = 1;
                foreach (var result in resultsList)
                {
                    var iso3 = result.GetProperty("iso3").GetString() ?? "N/A";
                    var sdiTotal = result.GetProperty("sdi_total").GetDouble();
                    var cd = result.GetProperty("CD").GetDouble();
                    var fd = result.GetProperty("FD").GetDouble();
                    var pd = result.GetProperty("PD").GetDouble();
                    var td = result.GetProperty("TD").GetDouble();
                    var nd = result.GetProperty("ND").GetDouble();
                    var dd = result.GetProperty("DD").GetDouble();

                    var classification = sdiTotal > 0.7 ? "High Dependency" :
                                       sdiTotal > 0.5 ? "Medium Dependency" :
                                       sdiTotal > 0.3 ? "Low Dependency" : "Autonomous";

                    context.AppendLine($"| {rank} | {iso3} | {sdiTotal:F3} | {cd:F3} | {fd:F3} | {pd:F3} | {td:F3} | {nd:F3} | {dd:F3} | {classification} |");
                    rank++;
                }

                context.AppendLine();
            }

            // Component summary statistics
            context.AppendLine("## SDI Component Statistics");
            context.AppendLine();
            context.AppendLine("Summary of dependency components across all countries:");
            context.AppendLine();

            if (root.TryGetProperty("statistics", out var stats))
            {
                context.AppendLine("| Component | Mean | Std Dev | Min | Max |");
                context.AppendLine("|-----------|------|---------|-----|-----|");

                var components = new[] { "SDI", "CD", "FD", "PD", "TD", "ND", "DD" };
                foreach (var comp in components)
                {
                    if (stats.TryGetProperty(comp, out var compStats))
                    {
                        var mean = compStats.GetProperty("mean").GetDouble();
                        var std = compStats.GetProperty("std").GetDouble();
                        var min = compStats.GetProperty("min").GetDouble();
                        var max = compStats.GetProperty("max").GetDouble();

                        context.AppendLine($"| {comp} | {mean:F3} | {std:F3} | {min:F3} | {max:F3} |");
                    }
                }

                context.AppendLine();
            }

            _logger.LogDebug("Loaded SDI analysis: {Id} ({Length} chars)",
                analysisId, context.Length);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading SDI analysis: {Id}", analysisId);
            return false;
        }
    }

    /// <summary>
    /// Load econometric results and format as Markdown
    /// </summary>
    private async Task<bool> LoadEconometricResults(StringBuilder context, string analysisId)
    {
        try
        {
            var filePath = Path.Combine(_outputPath, $"{analysisId}.json");

            if (!File.Exists(filePath))
            {
                _logger.LogWarning("Econometric results file not found: {Path}", filePath);
                return false;
            }

            var json = await File.ReadAllTextAsync(filePath);
            var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            context.AppendLine();
            context.AppendLine("# ========================================");
            context.AppendLine($"# ECONOMETRIC RESULTS: {analysisId}");
            context.AppendLine("# ========================================");
            context.AppendLine();

            // Check for visualization HTML file
            var htmlPath = Path.Combine(_outputPath, $"{analysisId}.html");
            var hasVisualization = File.Exists(htmlPath);

            // Model specification
            if (root.TryGetProperty("modelType", out var modelType))
            {
                context.AppendLine("## Model Specification");
                context.AppendLine();
                context.AppendLine($"- **Model Type**: {modelType.GetString()}");

                if (root.TryGetProperty("dependentVariable", out var depVar))
                    context.AppendLine($"- **Dependent Variable**: {depVar.GetString()}");

                if (root.TryGetProperty("observations", out var obs))
                    context.AppendLine($"- **Observations**: {obs.GetInt32()}");

                context.AppendLine();
            }

            // Add visualization reference if available
            if (hasVisualization)
            {
                context.AppendLine("## 📊 Interactive Visualizations Available");
                context.AppendLine();
                context.AppendLine($"**IMPORTANT**: Interactive econometric visualization is available at: `Data/output/{analysisId}.html`");
                context.AppendLine();
                context.AppendLine("This HTML file contains:");
                context.AppendLine("- Coefficient plots with confidence intervals");
                context.AppendLine("- Residual diagnostic plots (normality, homoscedasticity)");
                context.AppendLine("- Fitted vs. actual values scatter plots");
                context.AppendLine("- Influence and leverage plots");
                context.AppendLine("- Interactive hover for detailed statistics");
                context.AppendLine();
                context.AppendLine("**In your report**: Reference this visualization by mentioning \"See regression_XXXX.html for diagnostic plots\" or \"Interactive econometric visualizations available in accompanying HTML file\".");
                context.AppendLine();
            }

            // Coefficients table
            if (root.TryGetProperty("coefficients", out var coefficients))
            {
                context.AppendLine("## Regression Coefficients");
                context.AppendLine();
                context.AppendLine("| Variable | Coefficient | Std Error | t-statistic | p-value | Significance |");
                context.AppendLine("|----------|-------------|-----------|-------------|---------|--------------|");

                foreach (var coef in coefficients.EnumerateArray())
                {
                    var variable = coef.GetProperty("variable").GetString() ?? "N/A";
                    var estimate = coef.GetProperty("estimate").GetDouble();
                    var stdError = coef.GetProperty("stdError").GetDouble();
                    var tStat = coef.GetProperty("tStatistic").GetDouble();
                    var pValue = coef.GetProperty("pValue").GetDouble();

                    var significance = pValue < 0.001 ? "***" :
                                     pValue < 0.01 ? "**" :
                                     pValue < 0.05 ? "*" :
                                     pValue < 0.1 ? "." : "";

                    context.AppendLine($"| {variable} | {estimate:F4} | {stdError:F4} | {tStat:F3} | {pValue:F4} | {significance} |");
                }

                context.AppendLine();
                context.AppendLine("*Significance levels: *** p<0.001, ** p<0.01, * p<0.05, . p<0.1*");
                context.AppendLine();
            }

            // Model fit statistics
            if (root.TryGetProperty("fitStatistics", out var fitStats))
            {
                context.AppendLine("## Model Fit Statistics");
                context.AppendLine();

                if (fitStats.TryGetProperty("rSquared", out var r2))
                    context.AppendLine($"- **R²**: {r2.GetDouble():F4}");

                if (fitStats.TryGetProperty("adjustedRSquared", out var adjR2))
                    context.AppendLine($"- **Adjusted R²**: {adjR2.GetDouble():F4}");

                if (fitStats.TryGetProperty("fStatistic", out var fStat))
                    context.AppendLine($"- **F-statistic**: {fStat.GetDouble():F2}");

                if (fitStats.TryGetProperty("aic", out var aic))
                    context.AppendLine($"- **AIC**: {aic.GetDouble():F2}");

                if (fitStats.TryGetProperty("bic", out var bic))
                    context.AppendLine($"- **BIC**: {bic.GetDouble():F2}");

                context.AppendLine();
            }

            // Diagnostic tests
            if (root.TryGetProperty("diagnostics", out var diagnostics))
            {
                context.AppendLine("## Diagnostic Tests");
                context.AppendLine();

                foreach (var test in diagnostics.EnumerateArray())
                {
                    var testName = test.GetProperty("test").GetString() ?? "N/A";
                    var statistic = test.GetProperty("statistic").GetDouble();
                    var pValue = test.GetProperty("pValue").GetDouble();
                    var interpretation = test.GetProperty("interpretation").GetString() ?? "N/A";

                    context.AppendLine($"- **{testName}**: statistic = {statistic:F3}, p-value = {pValue:F4}");
                    context.AppendLine($"  - {interpretation}");
                }

                context.AppendLine();
            }

            _logger.LogDebug("Loaded econometric results: {Id} ({Length} chars)",
                analysisId, context.Length);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading econometric results: {Id}", analysisId);
            return false;
        }
    }

    /// <summary>
    /// Load descriptive statistics results and format as Markdown
    /// </summary>
    private async Task<bool> LoadDescriptiveStatistics(StringBuilder context, string analysisId)
    {
        try
        {
            var filePath = Path.Combine(_outputPath, $"{analysisId}.json");

            if (!File.Exists(filePath))
            {
                _logger.LogWarning("Descriptive statistics file not found: {Path}", filePath);
                return false;
            }

            var json = await File.ReadAllTextAsync(filePath);
            var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            context.AppendLine();
            context.AppendLine("# ========================================");
            context.AppendLine($"# DESCRIPTIVE STATISTICS: {analysisId}");
            context.AppendLine("# ========================================");
            context.AppendLine();

            // Dataset summary
            if (root.TryGetProperty("summary", out var summary))
            {
                context.AppendLine("## Dataset Summary");
                context.AppendLine();

                if (summary.TryGetProperty("totalRows", out var rows))
                    context.AppendLine($"- **Total Observations**: {rows.GetInt32():N0}");

                if (summary.TryGetProperty("totalColumns", out var cols))
                    context.AppendLine($"- **Total Variables**: {cols.GetInt32()}");

                if (summary.TryGetProperty("numericColumns", out var numCols))
                    context.AppendLine($"- **Numeric Variables**: {numCols.GetInt32()}");

                if (summary.TryGetProperty("categoricalColumns", out var catCols))
                    context.AppendLine($"- **Categorical Variables**: {catCols.GetInt32()}");

                if (summary.TryGetProperty("overallMissingPercentage", out var missing))
                    context.AppendLine($"- **Missing Data**: {missing.GetDouble():F2}%");

                if (summary.TryGetProperty("qualityAssessment", out var quality))
                    context.AppendLine($"- **Data Quality**: {quality.GetString()}");

                context.AppendLine();
            }

            // Numeric statistics
            if (root.TryGetProperty("numericColumns", out var numericColumns))
            {
                context.AppendLine("## Numeric Variable Statistics");
                context.AppendLine();
                context.AppendLine("| Variable | N | Mean | Std Dev | Min | Q1 | Median | Q3 | Max | Skewness | Kurtosis | Outliers |");
                context.AppendLine("|----------|---|------|---------|-----|-------|--------|-------|-----|----------|----------|----------|");

                foreach (var prop in numericColumns.EnumerateObject())
                {
                    var varName = prop.Name;
                    var stats = prop.Value;

                    var count = stats.TryGetProperty("count", out var c) ? c.GetInt32() : 0;
                    var mean = stats.TryGetProperty("mean", out var m) ? m.GetDouble() : 0;
                    var std = stats.TryGetProperty("standardDeviation", out var s) ? s.GetDouble() : 0;
                    var min = stats.TryGetProperty("min", out var mn) ? mn.GetDouble() : 0;
                    var q1 = stats.TryGetProperty("q1", out var q1v) ? q1v.GetDouble() : 0;
                    var median = stats.TryGetProperty("median", out var med) ? med.GetDouble() : 0;
                    var q3 = stats.TryGetProperty("q3", out var q3v) ? q3v.GetDouble() : 0;
                    var max = stats.TryGetProperty("max", out var mx) ? mx.GetDouble() : 0;
                    var skew = stats.TryGetProperty("skewness", out var sk) ? sk.GetDouble() : 0;
                    var kurt = stats.TryGetProperty("kurtosis", out var kt) ? kt.GetDouble() : 0;
                    var outliers = stats.TryGetProperty("outlierCount", out var ol) ? ol.GetInt32() : 0;

                    context.AppendLine($"| {varName} | {count:N0} | {mean:F2} | {std:F2} | {min:F2} | {q1:F2} | {median:F2} | {q3:F2} | {max:F2} | {skew:F2} | {kurt:F2} | {outliers} |");
                }

                context.AppendLine();

                // Interpretation guide
                context.AppendLine("### Statistical Interpretation Guide");
                context.AppendLine();
                context.AppendLine("- **Skewness**: Values near 0 indicate symmetric distribution; |skew| > 1 indicates strong asymmetry");
                context.AppendLine("- **Kurtosis**: Values near 3 indicate normal-like tails; kurtosis > 3 indicates heavy tails");
                context.AppendLine("- **Outliers**: Detected using IQR method (values beyond Q1-1.5×IQR or Q3+1.5×IQR)");
                context.AppendLine();
            }

            // Categorical distributions
            if (root.TryGetProperty("categoricalColumns", out var categoricalColumns))
            {
                context.AppendLine("## Categorical Variable Distributions");
                context.AppendLine();

                foreach (var prop in categoricalColumns.EnumerateObject())
                {
                    var varName = prop.Name;
                    var dist = prop.Value;

                    var uniqueValues = dist.TryGetProperty("uniqueValues", out var uv) ? uv.GetInt32() : 0;
                    var mode = dist.TryGetProperty("mode", out var md) ? md.GetString() : "N/A";
                    var modeFreq = dist.TryGetProperty("modeFrequency", out var mf) ? mf.GetInt32() : 0;

                    context.AppendLine($"### {varName}");
                    context.AppendLine();
                    context.AppendLine($"- **Unique Values**: {uniqueValues}");
                    context.AppendLine($"- **Mode**: {mode} ({modeFreq} occurrences)");
                    context.AppendLine();

                    if (dist.TryGetProperty("topValues", out var topValues))
                    {
                        context.AppendLine("**Top Values**:");
                        context.AppendLine();
                        context.AppendLine("| Value | Count | Percentage | Cumulative % |");
                        context.AppendLine("|-------|-------|------------|--------------|");

                        foreach (var item in topValues.EnumerateArray().Take(10))
                        {
                            var value = item.GetProperty("value").GetString() ?? "N/A";
                            var count = item.GetProperty("count").GetInt32();
                            var pct = item.GetProperty("percentage").GetDouble();
                            var cumPct = item.GetProperty("cumulativePercentage").GetDouble();

                            context.AppendLine($"| {value} | {count:N0} | {pct:F2}% | {cumPct:F2}% |");
                        }

                        context.AppendLine();
                    }
                }
            }

            _logger.LogDebug("Loaded descriptive statistics: {Id} ({Length} chars)",
                analysisId, context.Length);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading descriptive statistics: {Id}", analysisId);
            return false;
        }
    }

    /// <summary>
    /// Load correlation analysis results and format as Markdown
    /// </summary>
    private async Task<bool> LoadCorrelationAnalysis(StringBuilder context, string analysisId)
    {
        try
        {
            var filePath = Path.Combine(_outputPath, $"{analysisId}.json");

            if (!File.Exists(filePath))
            {
                _logger.LogWarning("Correlation analysis file not found: {Path}", filePath);
                return false;
            }

            var json = await File.ReadAllTextAsync(filePath);
            var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            context.AppendLine();
            context.AppendLine("# ========================================");
            context.AppendLine($"# CORRELATION ANALYSIS: {analysisId}");
            context.AppendLine("# ========================================");
            context.AppendLine();

            // Analysis metadata
            if (root.TryGetProperty("variables", out var variables))
            {
                var varList = variables.EnumerateArray().Select(v => v.GetString()).ToList();
                context.AppendLine("## Analysis Scope");
                context.AppendLine();
                context.AppendLine($"- **Variables Analyzed**: {varList.Count}");
                context.AppendLine($"- **Variable Names**: {string.Join(", ", varList)}");
            }

            if (root.TryGetProperty("observations", out var obs))
            {
                context.AppendLine($"- **Observations**: {obs.GetInt32():N0}");
            }

            if (root.TryGetProperty("correlationMatrix", out var corrMatrixProp))
            {
                if (corrMatrixProp.TryGetProperty("method", out var method))
                {
                    context.AppendLine($"- **Correlation Method**: {method.GetString()}");
                }
            }

            context.AppendLine();

            // Correlation matrix
            if (root.TryGetProperty("correlationMatrix", out var corrMatrix))
            {
                if (corrMatrix.TryGetProperty("variables", out var vars))
                {
                    var varList = vars.EnumerateArray().Select(v => v.GetString()).ToList();

                    context.AppendLine("## Correlation Matrix (Pearson)");
                    context.AppendLine();

                    // Header
                    context.Append("| Variable |");
                    foreach (var v in varList)
                    {
                        context.Append($" {v} |");
                    }
                    context.AppendLine();

                    // Separator
                    context.Append("|----------|");
                    foreach (var v in varList)
                    {
                        context.Append("-------|");
                    }
                    context.AppendLine();

                    // Matrix rows
                    if (corrMatrix.TryGetProperty("matrix", out var matrix))
                    {
                        foreach (var var1 in varList)
                        {
                            context.Append($"| **{var1}** |");

                            foreach (var var2 in varList)
                            {
                                if (matrix.TryGetProperty(var1, out var row))
                                {
                                    if (row.TryGetProperty(var2, out var corr))
                                    {
                                        var corrValue = corr.GetDouble();
                                        var symbol = "";

                                        // Add visual indicators for correlation strength
                                        if (var1 != var2)
                                        {
                                            var absCorr = Math.Abs(corrValue);
                                            if (absCorr >= 0.7) symbol = "**";  // Strong
                                            else if (absCorr >= 0.5) symbol = "*";  // Moderate
                                        }

                                        context.Append($" {symbol}{corrValue:F3}{symbol} |");
                                    }
                                    else
                                    {
                                        context.Append(" - |");
                                    }
                                }
                            }

                            context.AppendLine();
                        }
                    }

                    context.AppendLine();
                    context.AppendLine("*Note: ** indicates |r| ≥ 0.7 (strong correlation), * indicates |r| ≥ 0.5 (moderate correlation)*");
                    context.AppendLine();
                }
            }

            // Highly correlated pairs
            if (root.TryGetProperty("highlyCorrelatedPairs", out var highCorr))
            {
                var pairs = highCorr.EnumerateArray().ToList();

                if (pairs.Any())
                {
                    context.AppendLine("## Highly Correlated Variable Pairs");
                    context.AppendLine();
                    context.AppendLine("| Rank | Variable 1 | Variable 2 | Pearson r | Strength | Direction | Interpretation |");
                    context.AppendLine("|------|------------|------------|-----------|----------|-----------|----------------|");

                    int rank = 1;
                    foreach (var pair in pairs.Take(20))
                    {
                        var var1 = pair.GetProperty("variable1").GetString();
                        var var2 = pair.GetProperty("variable2").GetString();
                        var corr = pair.GetProperty("correlation").GetDouble();
                        var strength = pair.GetProperty("strength").GetString();

                        var direction = corr > 0 ? "Positive ↗" : "Negative ↘";

                        var interpretation = Math.Abs(corr) switch
                        {
                            >= 0.9 => "Very strong relationship",
                            >= 0.7 => "Strong relationship",
                            >= 0.5 => "Moderate relationship",
                            >= 0.3 => "Weak relationship",
                            _ => "Negligible"
                        };

                        context.AppendLine($"| {rank} | {var1} | {var2} | {corr:F3} | {strength} | {direction} | {interpretation} |");
                        rank++;
                    }

                    context.AppendLine();
                }
            }

            // Covariance matrix (if available)
            if (root.TryGetProperty("covarianceMatrix", out var covMatrix))
            {
                context.AppendLine("## Covariance Matrix");
                context.AppendLine();
                context.AppendLine("*Available for advanced analysis - covariances measure the joint variability of variables*");
                context.AppendLine();
            }

            // Multicollinearity analysis (VIF)
            if (root.TryGetProperty("multicollinearityAnalysis", out var multicollinearity))
            {
                context.AppendLine("## Multicollinearity Analysis (Variance Inflation Factor)");
                context.AppendLine();

                if (multicollinearity.TryGetProperty("multicollinearityDetected", out var detected))
                {
                    var isDetected = detected.GetBoolean();
                    var status = isDetected ? "⚠️ **MULTICOLLINEARITY DETECTED**" : "✅ **No significant multicollinearity**";
                    context.AppendLine($"**Status**: {status}");
                    context.AppendLine();
                }

                if (multicollinearity.TryGetProperty("vifThreshold", out var threshold))
                {
                    context.AppendLine($"**VIF Threshold Used**: {threshold.GetDouble():F1}");
                    context.AppendLine();
                }

                if (multicollinearity.TryGetProperty("vifResults", out var vifResults))
                {
                    context.AppendLine("| Variable | VIF | Tolerance | R² | Severity | Status | Action Required |");
                    context.AppendLine("|----------|-----|-----------|-----|----------|--------|-----------------|");

                    foreach (var prop in vifResults.EnumerateObject())
                    {
                        var varName = prop.Name;
                        var result = prop.Value;

                        var vif = result.GetProperty("vif").GetDouble();
                        var tolerance = result.GetProperty("tolerance").GetDouble();
                        var rSquared = result.GetProperty("rSquared").GetDouble();
                        var severity = result.GetProperty("severity").GetString();
                        var isProblematic = result.GetProperty("isProblematic").GetBoolean();

                        var status = isProblematic ? "⚠️ Problematic" : "✅ OK";

                        var action = vif switch
                        {
                            >= 20 => "Remove variable",
                            >= 10 => "Consider removal",
                            >= 5 => "Monitor closely",
                            _ => "None"
                        };

                        context.AppendLine($"| {varName} | {vif:F2} | {tolerance:F4} | {rSquared:F4} | {severity} | {status} | {action} |");
                    }

                    context.AppendLine();

                    context.AppendLine("### VIF Interpretation Guide");
                    context.AppendLine();
                    context.AppendLine("**Variance Inflation Factor (VIF)** measures how much the variance of a regression coefficient");
                    context.AppendLine("is inflated due to multicollinearity with other predictors.");
                    context.AppendLine();
                    context.AppendLine("**Thresholds**:");
                    context.AppendLine("- **VIF < 5**: No concern - low multicollinearity");
                    context.AppendLine("- **5 ≤ VIF < 10**: Moderate multicollinearity (acceptable but monitor)");
                    context.AppendLine("- **10 ≤ VIF < 20**: High multicollinearity (consider removing variable or using ridge regression)");
                    context.AppendLine("- **VIF ≥ 20**: Severe multicollinearity (must address - coefficients unreliable)");
                    context.AppendLine();
                    context.AppendLine("**Tolerance** = 1 - R² = proportion of variance NOT explained by other predictors");
                    context.AppendLine("- Low tolerance (< 0.1) indicates high multicollinearity");
                    context.AppendLine();
                    context.AppendLine("**R²** = proportion of variance explained by other predictors in auxiliary regression");
                    context.AppendLine();
                }

                // Recommendations
                if (multicollinearity.TryGetProperty("recommendations", out var recommendations))
                {
                    var recList = recommendations.EnumerateArray()
                        .Select(r => r.GetString())
                        .Where(r => !string.IsNullOrEmpty(r))
                        .ToList();

                    if (recList.Any())
                    {
                        context.AppendLine("### Recommendations to Address Multicollinearity");
                        context.AppendLine();

                        foreach (var rec in recList)
                        {
                            context.AppendLine($"- {rec}");
                        }

                        context.AppendLine();
                    }
                }
            }

            _logger.LogDebug("Loaded correlation analysis: {Id} ({Length} chars)",
                analysisId, context.Length);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading correlation analysis: {Id}", analysisId);
            return false;
        }
    }

    /// <summary>
    /// Scan output directory for available analyses
    /// Returns summary information about each available analysis file
    /// </summary>
    public async Task<AvailableAnalysesSummary> ScanAvailableAnalysesAsync()
    {
        var summary = new AvailableAnalysesSummary
        {
            NetworkAnalyses = new List<NetworkAnalysisSummary>(),
            SDIAnalyses = new List<SDIAnalysisSummary>(),
            EconometricModels = new List<EconometricModelSummary>(),
            ScannedAt = DateTime.UtcNow
        };

        try
        {
            if (!Directory.Exists(_outputPath))
            {
                _logger.LogWarning("Output directory does not exist: {Path}", _outputPath);
                return summary;
            }

            var jsonFiles = Directory.GetFiles(_outputPath, "*.json");
            _logger.LogInformation("Scanning {Count} JSON files in {Path}", jsonFiles.Length, _outputPath);

            foreach (var filePath in jsonFiles)
            {
                var fileName = Path.GetFileNameWithoutExtension(filePath);
                var fileInfo = new FileInfo(filePath);

                try
                {
                    var json = await File.ReadAllTextAsync(filePath);
                    var doc = JsonDocument.Parse(json);
                    var root = doc.RootElement;

                    // Determine file type based on structure and filename patterns
                    if (fileName.StartsWith("network", StringComparison.OrdinalIgnoreCase))
                    {
                        var networkSummary = await ExtractNetworkSummary(fileName, filePath, root, fileInfo);
                        if (networkSummary != null)
                            summary.NetworkAnalyses.Add(networkSummary);
                    }
                    else if (fileName.StartsWith("sdi", StringComparison.OrdinalIgnoreCase))
                    {
                        var sdiSummary = await ExtractSDISummary(fileName, filePath, root, fileInfo);
                        if (sdiSummary != null)
                            summary.SDIAnalyses.Add(sdiSummary);
                    }
                    else if (root.TryGetProperty("modelType", out _) ||
                             root.TryGetProperty("coefficients", out _))
                    {
                        // Looks like an econometric model
                        var econSummary = await ExtractEconometricSummary(fileName, filePath, root, fileInfo);
                        if (econSummary != null)
                            summary.EconometricModels.Add(econSummary);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Error parsing file {FileName}, skipping", fileName);
                }
            }

            _logger.LogInformation("Scan complete: {Networks} networks, {SDI} SDI analyses, {Econ} econometric models",
                summary.NetworkAnalyses.Count, summary.SDIAnalyses.Count, summary.EconometricModels.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scanning available analyses");
        }

        return summary;
    }

    private Task<NetworkAnalysisSummary?> ExtractNetworkSummary(
        string id, string filePath, JsonElement root, FileInfo fileInfo)
    {
        try
        {
            var summary = new NetworkAnalysisSummary
            {
                Id = id,
                Name = id.Replace("_", " ").Replace("network", "Network Analysis"),
                FilePath = filePath,
                FileSize = fileInfo.Length,
                CreatedAt = fileInfo.CreationTimeUtc
            };

            if (root.TryGetProperty("metadata", out var metadata))
            {
                if (metadata.TryGetProperty("year", out var year))
                    summary.Year = year.GetInt32();

                if (metadata.TryGetProperty("nodes", out var nodes))
                    summary.CountryCount = nodes.GetInt32();

                if (metadata.TryGetProperty("edges", out var edges))
                    summary.EdgeCount = edges.GetInt32();

                if (metadata.TryGetProperty("threshold", out var threshold))
                    summary.Description = $"Trade network with {summary.CountryCount} countries, threshold ${threshold.GetDouble():N0}";
            }

            if (root.TryGetProperty("elements", out var elements))
            {
                if (elements.TryGetProperty("nodes", out var nodesArray))
                {
                    var nodesList = nodesArray.EnumerateArray().ToList();
                    if (nodesList.Count > 0)
                    {
                        var firstNode = nodesList[0].GetProperty("data");
                        // Calculate density if we have edge count
                        if (summary.EdgeCount > 0 && summary.CountryCount > 0)
                        {
                            var maxEdges = summary.CountryCount * (summary.CountryCount - 1);
                            summary.Density = maxEdges > 0 ? (double)summary.EdgeCount / maxEdges : 0;
                        }
                    }
                }
            }

            return Task.FromResult<NetworkAnalysisSummary?>(summary);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error extracting network summary for {Id}", id);
            return Task.FromResult<NetworkAnalysisSummary?>(null);
        }
    }

    private Task<SDIAnalysisSummary?> ExtractSDISummary(
        string id, string filePath, JsonElement root, FileInfo fileInfo)
    {
        try
        {
            var summary = new SDIAnalysisSummary
            {
                Id = id,
                Name = id.Replace("_", " ").Replace("sdi", "SDI Analysis").Replace("-", " "),
                FilePath = filePath,
                FileSize = fileInfo.Length,
                CreatedAt = fileInfo.CreationTimeUtc
            };

            if (root.TryGetProperty("metadata", out var metadata))
            {
                if (metadata.TryGetProperty("year", out var year))
                    summary.Year = year.GetInt32();

                if (metadata.TryGetProperty("countries", out var countries))
                    summary.CountryCount = countries.GetInt32();

                if (metadata.TryGetProperty("region", out var region))
                    summary.Region = region.GetString() ?? "Global";
            }

            if (root.TryGetProperty("results", out var results))
            {
                var resultsList = results.EnumerateArray().ToList();
                summary.CountryCount = resultsList.Count;

                // Calculate average SDI
                if (resultsList.Count > 0)
                {
                    var totalSDI = resultsList
                        .Select(r => r.GetProperty("sdi_total").GetDouble())
                        .Sum();
                    summary.AverageSDI = totalSDI / resultsList.Count;
                }

                // Count components
                if (resultsList.Count > 0)
                {
                    var firstResult = resultsList[0];
                    var componentCount = 0;
                    if (firstResult.TryGetProperty("CD", out _)) componentCount++;
                    if (firstResult.TryGetProperty("FD", out _)) componentCount++;
                    if (firstResult.TryGetProperty("PD", out _)) componentCount++;
                    if (firstResult.TryGetProperty("TD", out _)) componentCount++;
                    if (firstResult.TryGetProperty("ND", out _)) componentCount++;
                    if (firstResult.TryGetProperty("DD", out _)) componentCount++;
                    summary.ComponentCount = componentCount;
                }
            }

            summary.Description = $"SDI analysis for {summary.Region}, {summary.CountryCount} countries, avg SDI: {summary.AverageSDI:F3}";

            return Task.FromResult<SDIAnalysisSummary?>(summary);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error extracting SDI summary for {Id}", id);
            return Task.FromResult<SDIAnalysisSummary?>(null);
        }
    }

    private Task<EconometricModelSummary?> ExtractEconometricSummary(
        string id, string filePath, JsonElement root, FileInfo fileInfo)
    {
        try
        {
            var summary = new EconometricModelSummary
            {
                Id = id,
                Name = id.Replace("_", " "),
                FilePath = filePath,
                FileSize = fileInfo.Length,
                CreatedAt = fileInfo.CreationTimeUtc
            };

            if (root.TryGetProperty("modelType", out var modelType))
                summary.ModelType = modelType.GetString() ?? "Unknown";

            if (root.TryGetProperty("dependentVariable", out var depVar))
                summary.DependentVariable = depVar.GetString() ?? "Unknown";

            if (root.TryGetProperty("observations", out var obs))
                summary.Observations = obs.GetInt32();

            if (root.TryGetProperty("fitStatistics", out var fitStats))
            {
                if (fitStats.TryGetProperty("rSquared", out var r2))
                    summary.RSquared = r2.GetDouble();

                if (fitStats.TryGetProperty("adjustedRSquared", out var adjR2))
                    summary.AdjustedRSquared = adjR2.GetDouble();
            }

            if (root.TryGetProperty("coefficients", out var coefficients))
            {
                var significantCount = coefficients.EnumerateArray()
                    .Count(c => c.GetProperty("pValue").GetDouble() < 0.05);
                summary.SignificantVariables = significantCount;
            }

            summary.Description = $"{summary.ModelType} model, {summary.Observations} obs, R² = {summary.RSquared:F3}";

            return Task.FromResult<EconometricModelSummary?>(summary);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error extracting econometric summary for {Id}", id);
            return Task.FromResult<EconometricModelSummary?>(null);
        }
    }
}

/// <summary>
/// Summary of available analyses found in output directory
/// </summary>
public class AvailableAnalysesSummary
{
    public List<NetworkAnalysisSummary> NetworkAnalyses { get; set; } = new();
    public List<SDIAnalysisSummary> SDIAnalyses { get; set; } = new();
    public List<EconometricModelSummary> EconometricModels { get; set; } = new();
    public DateTime ScannedAt { get; set; }
}

/// <summary>
/// Summary of a network analysis file
/// </summary>
public class NetworkAnalysisSummary
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Year { get; set; }
    public int CountryCount { get; set; }
    public int EdgeCount { get; set; }
    public string? TechLevel { get; set; }
    public double Density { get; set; }
    public string Description { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Summary of an SDI analysis file
/// </summary>
public class SDIAnalysisSummary
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public int Year { get; set; }
    public int CountryCount { get; set; }
    public int ComponentCount { get; set; }
    public double AverageSDI { get; set; }
    public string Description { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Summary of an econometric model file
/// </summary>
public class EconometricModelSummary
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ModelType { get; set; } = string.Empty;
    public string DependentVariable { get; set; } = string.Empty;
    public int Observations { get; set; }
    public double RSquared { get; set; }
    public double AdjustedRSquared { get; set; }
    public int SignificantVariables { get; set; }
    public string Description { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public DateTime CreatedAt { get; set; }
}
