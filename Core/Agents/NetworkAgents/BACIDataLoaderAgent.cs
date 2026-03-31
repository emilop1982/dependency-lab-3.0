using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Models.Network;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace ResearchAutomation.Agents.Core.Agents.NetworkAgents;

/// <summary>
/// Agent responsible for loading BACI (Base pour l'Analyse du Commerce International) trade data
/// Parses CSV files with format: t,i,j,k,v,q (year,exporter,importer,product,value,quantity)
/// CRITICAL: ProductCode must remain STRING to preserve leading zeros (e.g., "010121")
/// NO MOCKS - Real file reading only
/// </summary>
public class BACIDataLoaderAgent : BaseAgent
{
    public override AgentType Type => AgentType.NetworkBuilder;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability>
        {
            AgentCapability.LoadCSV,
            AgentCapability.BuildNetworks
        };

    public BACIDataLoaderAgent(ILogger logger)
        : base(logger, "BACIDataLoader")
    {
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(AgentTask task, CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            _logger.LogInformation("📊 BACIDataLoaderAgent starting BACI data load");

            // Extract parameters
            var filePath = GetParameter<string>(task, "filePath") ?? throw new ArgumentException("filePath is required");
            var year = GetParameter<int?>(task, "year");
            var filterCountries = GetParameter<List<int>>(task, "filterCountries");
            var filterProducts = GetParameter<List<string>>(task, "filterProducts");
            var maxRows = GetParameter<int?>(task, "maxRows");

            // Validate file exists
            if (!File.Exists(filePath))
            {
                return AgentResult.Failure(
                    task.TaskId,
                    AgentId,
                    $"BACI file not found: {filePath}");
            }

            // Get file info
            var fileInfo = new FileInfo(filePath);
            _logger.LogInformation($"Loading BACI file: {fileInfo.Name} ({fileInfo.Length / (1024.0 * 1024.0):F2} MB)");

            // Load the data
            var flows = await LoadBACIFileAsync(filePath, year, filterCountries, filterProducts, maxRows, cancellationToken);

            _logger.LogInformation(
                $"✅ Loaded {flows.Count:N0} BACI trade flows");

            // Calculate statistics
            var stats = CalculateStatistics(flows);

            // Create result
            var result = AgentResult.Success(task.TaskId, AgentId)
                .WithData("flows", flows)
                .WithData("flowCount", flows.Count)
                .WithData("stats", stats);

            result.Metadata["fileName"] = fileInfo.Name;
            result.Metadata["fileSizeMB"] = (fileInfo.Length / (1024.0 * 1024.0)).ToString("F2");
            result.Metadata["loadDuration"] = (DateTime.UtcNow - startTime).TotalSeconds.ToString("F3");

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error loading BACI data");
            return AgentResult.Failure(task.TaskId, AgentId, $"BACI load failed: {ex.Message}", ex);
        }
    }

    private async Task<List<BACITradeFlow>> LoadBACIFileAsync(
        string filePath,
        int? filterYear,
        List<int>? filterCountries,
        List<string>? filterProducts,
        int? maxRows,
        CancellationToken cancellationToken)
    {
        var flows = new List<BACITradeFlow>();
        var lineNumber = 0;
        var skippedLines = 0;

        using var reader = new StreamReader(filePath);

        // BACI files have NO header, start reading data immediately
        string? line;
        while ((line = await reader.ReadLineAsync()) != null)
        {
            cancellationToken.ThrowIfCancellationRequested();

            lineNumber++;

            try
            {
                var flow = ParseBACILine(line, lineNumber);

                // Apply filters
                if (!ShouldIncludeFlow(flow, filterYear, filterCountries, filterProducts))
                {
                    skippedLines++;
                    continue;
                }

                flows.Add(flow);

                // Check max rows limit
                if (maxRows.HasValue && flows.Count >= maxRows.Value)
                {
                    _logger.LogInformation($"Reached max rows limit: {maxRows.Value} (at line {lineNumber})");
                    break;
                }

                // Progress logging every 1M lines
                if (lineNumber % 1000000 == 0)
                {
                    _logger.LogInformation($"Progress: {lineNumber:N0} lines read, {flows.Count:N0} flows loaded");
                }
            }
            catch (Exception ex)
            {
                var linePreview = line != null && line.Length > 100 ? line.Substring(0, 100) + "..." : line;
                _logger.LogWarning($"Error parsing BACI line {lineNumber}: {ex.Message}. Line: {linePreview}");
                skippedLines++;
            }
        }

        _logger.LogInformation($"Parsing complete: {lineNumber:N0} lines read, {flows.Count:N0} flows loaded, {skippedLines:N0} skipped");

        return flows;
    }

    /// <summary>
    /// Parse a single BACI line
    /// Format: t,i,j,k,v,q
    /// - t: year (int)
    /// - i: exporter country code (int)
    /// - j: importer country code (int)
    /// - k: HS6 product code (STRING with leading zeros - CRITICAL!)
    /// - v: trade value in thousands USD (double)
    /// - q: quantity in tons (double, can be empty)
    /// </summary>
    private BACITradeFlow ParseBACILine(string line, int lineNumber)
    {
        var parts = line.Split(',');

        if (parts.Length < 5)  // Minimum: t,i,j,k,v (q is optional)
        {
            throw new FormatException($"Invalid BACI format: expected at least 5 columns, got {parts.Length}");
        }

        try
        {
            var flow = new BACITradeFlow
            {
                // t: year (int) - MUST use InvariantCulture
                Year = int.Parse(parts[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture),

                // i: exporter code (int)
                ExporterCode = int.Parse(parts[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture),

                // j: importer code (int)
                ImporterCode = int.Parse(parts[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture),

                // k: HS6 product code (STRING - preserve leading zeros!)
                // "010121" is DIFFERENT from "10121"
                ProductCode = parts[3].Trim(),

                // v: value in thousands USD (double) - MUST use InvariantCulture
                ValueUSD = double.Parse(parts[4].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture),

                // q: quantity in tons (double, optional)
                QuantityTons = parts.Length > 5 && !string.IsNullOrWhiteSpace(parts[5])
                    ? double.Parse(parts[5].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture)
                    : null
            };

            // Validate product code format (should be 6 digits)
            if (flow.ProductCode.Length != 6 || !flow.ProductCode.All(char.IsDigit))
            {
                _logger.LogWarning($"Line {lineNumber}: ProductCode '{flow.ProductCode}' is not 6 digits");
            }

            // Validate positive values
            if (flow.ValueUSD < 0)
            {
                throw new FormatException($"Negative trade value: {flow.ValueUSD}");
            }

            if (flow.QuantityTons.HasValue && flow.QuantityTons.Value < 0)
            {
                throw new FormatException($"Negative quantity: {flow.QuantityTons}");
            }

            return flow;
        }
        catch (FormatException ex)
        {
            throw new FormatException($"Error parsing BACI line {lineNumber}: {ex.Message}. Line: {line}", ex);
        }
    }

    private bool ShouldIncludeFlow(
        BACITradeFlow flow,
        int? filterYear,
        List<int>? filterCountries,
        List<string>? filterProducts)
    {
        // Filter by year
        if (filterYear.HasValue && flow.Year != filterYear.Value)
        {
            return false;
        }

        // Filter by countries (either exporter or importer)
        if (filterCountries != null && filterCountries.Any())
        {
            if (!filterCountries.Contains(flow.ExporterCode) &&
                !filterCountries.Contains(flow.ImporterCode))
            {
                return false;
            }
        }

        // Filter by products
        if (filterProducts != null && filterProducts.Any())
        {
            if (!filterProducts.Contains(flow.ProductCode))
            {
                return false;
            }
        }

        return true;
    }

    private Dictionary<string, object> CalculateStatistics(List<BACITradeFlow> flows)
    {
        if (!flows.Any())
        {
            return new Dictionary<string, object>
            {
                ["flowCount"] = 0,
                ["totalValue"] = 0.0,
                ["avgValue"] = 0.0
            };
        }

        var stats = new Dictionary<string, object>
        {
            ["flowCount"] = flows.Count,
            ["uniqueExporters"] = flows.Select(f => f.ExporterCode).Distinct().Count(),
            ["uniqueImporters"] = flows.Select(f => f.ImporterCode).Distinct().Count(),
            ["uniqueProducts"] = flows.Select(f => f.ProductCode).Distinct().Count(),
            ["totalValueThousandUSD"] = flows.Sum(f => f.ValueUSD),
            ["avgValueThousandUSD"] = flows.Average(f => f.ValueUSD),
            ["minValueThousandUSD"] = flows.Min(f => f.ValueUSD),
            ["maxValueThousandUSD"] = flows.Max(f => f.ValueUSD),
            ["flowsWithQuantity"] = flows.Count(f => f.QuantityTons.HasValue),
            ["percentWithQuantity"] = flows.Any() ? (flows.Count(f => f.QuantityTons.HasValue) * 100.0 / flows.Count) : 0.0
        };

        // Year range
        var years = flows.Select(f => f.Year).Distinct().OrderBy(y => y).ToList();
        if (years.Any())
        {
            stats["minYear"] = years.First();
            stats["maxYear"] = years.Last();
            stats["yearCount"] = years.Count;
        }

        return stats;
    }
}
