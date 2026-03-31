using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Models.Data;
using ResearchAutomation.Agents.Models.Analysis;
using Microsoft.Extensions.Logging;

namespace ResearchAutomation.Agents.Core.Agents.AnalysisAgents;

/// <summary>
/// Agent responsible for calculating descriptive statistics
/// Provides comprehensive statistical analysis for numeric and categorical data
/// NO MOCKS - Real statistical calculations
/// </summary>
public class DescriptiveAnalyzerAgent : BaseAgent
{
    public override AgentType Type => AgentType.DescriptiveAnalyzer;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability>
        {
            AgentCapability.DescriptiveStatistics
        };

    public DescriptiveAnalyzerAgent(ILogger logger)
        : base(logger, "DescriptiveAnalyzer")
    {
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(AgentTask task, CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            _logger.LogInformation("📊 DescriptiveAnalyzerAgent starting analysis");

            // Extract parameters
            var dataFrame = GetParameter<DataFrame>(task, "dataFrame")
                ?? throw new ArgumentException("dataFrame is required");

            var parameters = ExtractParameters(task);

            _logger.LogInformation($"Analyzing DataFrame: {dataFrame.RowCount} rows, {dataFrame.ColumnCount} columns");

            // Perform analysis
            var analysisResult = await Task.Run(() => AnalyzeDataFrame(dataFrame, parameters, cancellationToken), cancellationToken);

            analysisResult.AnalysisDuration = DateTime.UtcNow - startTime;

            // Log results
            LogAnalysisResults(analysisResult);

            // Create result
            var result = AgentResult.Success(task.TaskId, AgentId)
                .WithData("analysisResult", analysisResult)
                .WithData("numericStats", analysisResult.NumericColumns)
                .WithData("categoricalStats", analysisResult.CategoricalColumns)
                .WithData("summary", analysisResult.Summary);

            result.Metadata["analysisDuration"] = analysisResult.AnalysisDuration.TotalSeconds.ToString("F3");
            result.Metadata["numericColumnsAnalyzed"] = analysisResult.NumericColumns.Count.ToString();
            result.Metadata["categoricalColumnsAnalyzed"] = analysisResult.CategoricalColumns.Count.ToString();

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error performing descriptive analysis");
            return AgentResult.Failure(task.TaskId, AgentId, $"Descriptive analysis failed: {ex.Message}", ex);
        }
    }

    private DescriptiveAnalysisParameters ExtractParameters(AgentTask task)
    {
        return new DescriptiveAnalysisParameters
        {
            Columns = GetParameter<List<string>>(task, "columns"),
            IncludeDistributionShape = GetParameter<bool?>(task, "includeDistributionShape") ?? true,
            MaxTopValues = GetParameter<int?>(task, "maxTopValues") ?? 10,
            CategoricalThreshold = GetParameter<int?>(task, "categoricalThreshold") ?? 20,
            IncludeCrossTabs = GetParameter<bool?>(task, "includeCrossTabs") ?? false,
            CrossTabPairs = GetParameter<List<(string, string)>>(task, "crossTabPairs") ?? new List<(string, string)>(),
            AdditionalPercentiles = GetParameter<List<double>>(task, "additionalPercentiles") ?? new List<double>()
        };
    }

    private DescriptiveStatisticsResult AnalyzeDataFrame(DataFrame dataFrame, DescriptiveAnalysisParameters parameters, CancellationToken cancellationToken)
    {
        var result = new DescriptiveStatisticsResult();

        // Determine which columns to analyze
        var columnsToAnalyze = parameters.Columns ?? dataFrame.Columns.Select(c => c.Name).ToList();

        // Analyze each column
        foreach (var columnName in columnsToAnalyze)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var column = dataFrame.Columns.FirstOrDefault(c => c.Name == columnName);
            if (column == null)
            {
                _logger.LogWarning($"Column '{columnName}' not found in DataFrame");
                continue;
            }

            // Get column values
            var values = dataFrame.Rows
                .Select(r => r.ContainsKey(columnName) ? r[columnName] : null)
                .ToList();

            var nonNullValues = values.Where(v => v != null).ToList();
            var uniqueCount = nonNullValues.Distinct().Count();

            // Decide if numeric or categorical
            bool isNumeric = column.DataType == DataType.Numeric || column.DataType == DataType.Integer;
            bool treatAsCategorical = !isNumeric || (uniqueCount < parameters.CategoricalThreshold && uniqueCount < nonNullValues.Count * 0.05);

            if (isNumeric && !treatAsCategorical)
            {
                var stats = CalculateNumericStatistics(columnName, values, parameters);
                result.NumericColumns[columnName] = stats;
            }
            else if (column.DataType == DataType.String || treatAsCategorical)
            {
                var freq = CalculateFrequencyDistribution(columnName, values, parameters);
                result.CategoricalColumns[columnName] = freq;
            }
        }

        // Generate dataset summary
        result.Summary = GenerateDatasetSummary(dataFrame, result);

        // Generate cross-tabulations if requested
        if (parameters.IncludeCrossTabs && parameters.CrossTabPairs.Any())
        {
            foreach (var (rowVar, colVar) in parameters.CrossTabPairs)
            {
                var crossTab = GenerateCrossTabulation(dataFrame, rowVar, colVar);
                if (crossTab != null)
                {
                    result.CrossTabs.Add(crossTab);
                }
            }
        }

        return result;
    }

    private NumericStatistics CalculateNumericStatistics(string columnName, List<object?> values, DescriptiveAnalysisParameters parameters)
    {
        var stats = new NumericStatistics
        {
            ColumnName = columnName,
            Count = values.Count,
            MissingCount = values.Count(v => v == null),
        };

        stats.MissingPercentage = stats.Count > 0 ? (stats.MissingCount * 100.0 / stats.Count) : 0;

        // Extract numeric values
        var numericValues = values
            .Where(v => v != null)
            .Select(v =>
            {
                if (v is double d) return d;
                if (v is int i) return (double)i;
                if (v is float f) return (double)f;
                if (v is long l) return (double)l;
                if (v is decimal m) return (double)m;
                if (double.TryParse(v?.ToString(), out var parsed)) return parsed;
                return (double?)null;
            })
            .Where(v => v.HasValue && !double.IsNaN(v.Value) && !double.IsInfinity(v.Value))
            .Select(v => v!.Value)
            .OrderBy(v => v)
            .ToList();

        if (!numericValues.Any())
        {
            return stats;
        }

        stats.UniqueValues = numericValues.Distinct().Count();

        // Basic statistics
        stats.Count = numericValues.Count;
        stats.Sum = numericValues.Sum();
        stats.Mean = numericValues.Average();
        stats.Min = numericValues.Min();
        stats.Max = numericValues.Max();
        stats.Range = stats.Max - stats.Min;

        // Median and quartiles
        stats.Median = CalculatePercentile(numericValues, 50);
        stats.Q1 = CalculatePercentile(numericValues, 25);
        stats.Q2 = stats.Median;
        stats.Q3 = CalculatePercentile(numericValues, 75);
        stats.P10 = CalculatePercentile(numericValues, 10);
        stats.P90 = CalculatePercentile(numericValues, 90);

        stats.InterquartileRange = stats.Q3 - stats.Q1;

        // Variance and standard deviation
        var variance = numericValues.Sum(v => Math.Pow(v - stats.Mean, 2)) / numericValues.Count;
        stats.Variance = variance;
        stats.StandardDeviation = Math.Sqrt(variance);

        // Coefficient of variation
        stats.CoefficientOfVariation = stats.Mean != 0 ? (stats.StandardDeviation / Math.Abs(stats.Mean)) : 0;

        // Mode (most frequent value) - for numeric data, use binning
        var modeCandidates = numericValues
            .GroupBy(v => Math.Round(v, 2))
            .OrderByDescending(g => g.Count())
            .FirstOrDefault();

        if (modeCandidates != null && modeCandidates.Count() > 1)
        {
            stats.Mode = modeCandidates.Key;
        }

        // Distribution shape (skewness and kurtosis)
        if (parameters.IncludeDistributionShape && numericValues.Count >= 3)
        {
            stats.Skewness = CalculateSkewness(numericValues, stats.Mean, stats.StandardDeviation);
            stats.Kurtosis = CalculateKurtosis(numericValues, stats.Mean, stats.StandardDeviation);

            // Check if distribution appears normal (rough heuristic)
            // Normal distribution has skewness ≈ 0 and kurtosis ≈ 3 (excess kurtosis ≈ 0)
            stats.AppearsNormal = Math.Abs(stats.Skewness) < 0.5 && Math.Abs(stats.Kurtosis - 3) < 1.0;
        }

        // Outlier detection using IQR method
        if (stats.InterquartileRange > 0)
        {
            var lowerBound = stats.Q1 - (1.5 * stats.InterquartileRange);
            var upperBound = stats.Q3 + (1.5 * stats.InterquartileRange);
            stats.OutlierCount = numericValues.Count(v => v < lowerBound || v > upperBound);
        }

        return stats;
    }

    private FrequencyDistribution CalculateFrequencyDistribution(string columnName, List<object?> values, DescriptiveAnalysisParameters parameters)
    {
        var freq = new FrequencyDistribution
        {
            ColumnName = columnName,
            Count = values.Count,
            MissingCount = values.Count(v => v == null || string.IsNullOrWhiteSpace(v?.ToString())),
        };

        freq.MissingPercentage = freq.Count > 0 ? (freq.MissingCount * 100.0 / freq.Count) : 0;

        // Get string values
        var stringValues = values
            .Where(v => v != null && !string.IsNullOrWhiteSpace(v.ToString()))
            .Select(v => v!.ToString()!)
            .ToList();

        if (!stringValues.Any())
        {
            return freq;
        }

        freq.UniqueValues = stringValues.Distinct().Count();

        // Calculate frequencies
        var frequencies = stringValues
            .GroupBy(v => v)
            .Select(g => new
            {
                Value = g.Key,
                Count = g.Count(),
                Percentage = (g.Count() * 100.0) / stringValues.Count
            })
            .OrderByDescending(f => f.Count)
            .ToList();

        // Mode
        var mode = frequencies.FirstOrDefault();
        if (mode != null)
        {
            freq.Mode = mode.Value;
            freq.ModeFrequency = mode.Count;
        }

        // Top values
        double cumulativePercentage = 0;
        foreach (var f in frequencies.Take(parameters.MaxTopValues))
        {
            cumulativePercentage += f.Percentage;
            freq.TopValues.Add(new FrequencyItem
            {
                Value = f.Value,
                Count = f.Count,
                Percentage = f.Percentage,
                CumulativePercentage = cumulativePercentage
            });
        }

        // Concentration ratio (percentage covered by top 3 values)
        freq.ConcentrationRatio = frequencies.Take(3).Sum(f => f.Percentage);

        return freq;
    }

    private DatasetSummary GenerateDatasetSummary(DataFrame dataFrame, DescriptiveStatisticsResult analysisResult)
    {
        var summary = new DatasetSummary
        {
            TotalRows = dataFrame.RowCount,
            TotalColumns = dataFrame.ColumnCount,
            NumericColumns = analysisResult.NumericColumns.Count,
            CategoricalColumns = analysisResult.CategoricalColumns.Count
        };

        // Count column types
        summary.DateTimeColumns = dataFrame.Columns.Count(c => c.DataType == DataType.DateTime);
        summary.BooleanColumns = dataFrame.Columns.Count(c => c.DataType == DataType.Boolean);

        // Calculate overall missing percentage
        var totalCells = dataFrame.RowCount * dataFrame.ColumnCount;
        if (totalCells > 0)
        {
            var totalMissing = 0;
            foreach (var row in dataFrame.Rows)
            {
                foreach (var column in dataFrame.Columns)
                {
                    if (!row.ContainsKey(column.Name) || row[column.Name] == null)
                    {
                        totalMissing++;
                    }
                }
            }
            summary.OverallMissingPercentage = (totalMissing * 100.0) / totalCells;
        }

        // Memory estimate
        summary.MemorySizeBytes = EstimateMemorySize(dataFrame);

        // Quality assessment
        if (summary.OverallMissingPercentage < 5)
            summary.QualityAssessment = "Excellent - Very complete dataset";
        else if (summary.OverallMissingPercentage < 10)
            summary.QualityAssessment = "Good - Mostly complete dataset";
        else if (summary.OverallMissingPercentage < 25)
            summary.QualityAssessment = "Fair - Some missing values";
        else if (summary.OverallMissingPercentage < 50)
            summary.QualityAssessment = "Poor - Many missing values";
        else
            summary.QualityAssessment = "Critical - Majority of data is missing";

        return summary;
    }

    private CrossTabulation? GenerateCrossTabulation(DataFrame dataFrame, string rowVariable, string columnVariable)
    {
        try
        {
            var crossTab = new CrossTabulation
            {
                RowVariable = rowVariable,
                ColumnVariable = columnVariable
            };

            // Get unique values for each variable
            var rowValues = dataFrame.GetUniqueValues(rowVariable)
                .Select(v => v?.ToString() ?? "NULL")
                .Where(s => !string.IsNullOrEmpty(s))
                .ToList();

            var colValues = dataFrame.GetUniqueValues(columnVariable)
                .Select(v => v?.ToString() ?? "NULL")
                .Where(s => !string.IsNullOrEmpty(s))
                .ToList();

            // Initialize matrices
            foreach (var rowVal in rowValues)
            {
                crossTab.Counts[rowVal] = new Dictionary<string, int>();
                crossTab.Percentages[rowVal] = new Dictionary<string, double>();
                crossTab.RowTotals[rowVal] = 0;

                foreach (var colVal in colValues)
                {
                    crossTab.Counts[rowVal][colVal] = 0;
                    crossTab.Percentages[rowVal][colVal] = 0;
                }
            }

            foreach (var colVal in colValues)
            {
                crossTab.ColumnTotals[colVal] = 0;
            }

            // Count occurrences
            foreach (var row in dataFrame.Rows)
            {
                if (!row.ContainsKey(rowVariable) || !row.ContainsKey(columnVariable))
                    continue;

                var rowVal = row[rowVariable]?.ToString() ?? "NULL";
                var colVal = row[columnVariable]?.ToString() ?? "NULL";

                if (string.IsNullOrEmpty(rowVal) || string.IsNullOrEmpty(colVal))
                    continue;

                if (crossTab.Counts.ContainsKey(rowVal) && crossTab.Counts[rowVal].ContainsKey(colVal))
                {
                    crossTab.Counts[rowVal][colVal]++;
                    crossTab.RowTotals[rowVal]++;
                    crossTab.ColumnTotals[colVal]++;
                    crossTab.GrandTotal++;
                }
            }

            // Calculate percentages
            if (crossTab.GrandTotal > 0)
            {
                foreach (var rowVal in rowValues)
                {
                    foreach (var colVal in colValues)
                    {
                        var count = crossTab.Counts[rowVal][colVal];
                        crossTab.Percentages[rowVal][colVal] = (count * 100.0) / crossTab.GrandTotal;
                    }
                }
            }

            return crossTab;
        }
        catch (Exception ex)
        {
            _logger.LogWarning($"Failed to generate cross-tabulation for {rowVariable} x {columnVariable}: {ex.Message}");
            return null;
        }
    }

    private double CalculatePercentile(List<double> sortedValues, double percentile)
    {
        if (!sortedValues.Any())
            return 0;

        if (sortedValues.Count == 1)
            return sortedValues[0];

        var index = (percentile / 100.0) * (sortedValues.Count - 1);
        var lowerIndex = (int)Math.Floor(index);
        var upperIndex = (int)Math.Ceiling(index);

        if (lowerIndex == upperIndex)
            return sortedValues[lowerIndex];

        var lowerValue = sortedValues[lowerIndex];
        var upperValue = sortedValues[upperIndex];
        var fraction = index - lowerIndex;

        return lowerValue + (fraction * (upperValue - lowerValue));
    }

    private double CalculateSkewness(List<double> values, double mean, double stdDev)
    {
        if (stdDev == 0 || values.Count < 3)
            return 0;

        var n = values.Count;
        var sum = values.Sum(v => Math.Pow((v - mean) / stdDev, 3));

        // Sample skewness (adjusted for sample size)
        return (n / ((n - 1.0) * (n - 2.0))) * sum;
    }

    private double CalculateKurtosis(List<double> values, double mean, double stdDev)
    {
        if (stdDev == 0 || values.Count < 4)
            return 0;

        var n = values.Count;
        var sum = values.Sum(v => Math.Pow((v - mean) / stdDev, 4));

        // Sample kurtosis (adjusted for sample size)
        var kurtosis = ((n * (n + 1.0)) / ((n - 1.0) * (n - 2.0) * (n - 3.0))) * sum;

        // Subtract correction factor for sample kurtosis
        var correction = (3.0 * Math.Pow(n - 1.0, 2)) / ((n - 2.0) * (n - 3.0));

        return kurtosis - correction + 3.0;  // Return kurtosis (not excess kurtosis)
    }

    private long EstimateMemorySize(DataFrame dataFrame)
    {
        long estimate = 0;

        foreach (var column in dataFrame.Columns)
        {
            if (column.DataType == DataType.Numeric || column.DataType == DataType.Integer)
            {
                estimate += dataFrame.RowCount * 8;
            }
            else if (column.DataType == DataType.String)
            {
                estimate += dataFrame.RowCount * 50;
            }
            else
            {
                estimate += dataFrame.RowCount * 16;
            }
        }

        return estimate;
    }

    private void LogAnalysisResults(DescriptiveStatisticsResult result)
    {
        _logger.LogInformation($"✅ Descriptive analysis complete");
        _logger.LogInformation($"   Numeric columns analyzed: {result.NumericColumns.Count}");
        _logger.LogInformation($"   Categorical columns analyzed: {result.CategoricalColumns.Count}");
        _logger.LogInformation($"   Dataset quality: {result.Summary.QualityAssessment}");
        _logger.LogInformation($"   Overall missing: {result.Summary.OverallMissingPercentage:F2}%");

        // Log summary of numeric columns
        if (result.NumericColumns.Any())
        {
            _logger.LogInformation($"   📈 Numeric Statistics:");
            foreach (var stat in result.NumericColumns.Values.Take(3))
            {
                _logger.LogInformation($"      {stat.ColumnName}: mean={stat.Mean:F2}, std={stat.StandardDeviation:F2}, range=[{stat.Min:F2}, {stat.Max:F2}]");
            }
            if (result.NumericColumns.Count > 3)
            {
                _logger.LogInformation($"      ... and {result.NumericColumns.Count - 3} more");
            }
        }

        // Log summary of categorical columns
        if (result.CategoricalColumns.Any())
        {
            _logger.LogInformation($"   📊 Categorical Distributions:");
            foreach (var freq in result.CategoricalColumns.Values.Take(3))
            {
                _logger.LogInformation($"      {freq.ColumnName}: {freq.UniqueValues} unique values, mode='{freq.Mode}' ({freq.ModeFrequency} occurrences)");
            }
            if (result.CategoricalColumns.Count > 3)
            {
                _logger.LogInformation($"      ... and {result.CategoricalColumns.Count - 3} more");
            }
        }
    }
}
