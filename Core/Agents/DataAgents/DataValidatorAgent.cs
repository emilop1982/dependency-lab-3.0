using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Models.Data;
using Microsoft.Extensions.Logging;

namespace ResearchAutomation.Agents.Core.Agents.DataAgents;

/// <summary>
/// Agent responsible for validating data quality
/// Checks for missing values, outliers, duplicates, and data consistency
/// NO MOCKS - Real data validation with comprehensive checks
/// </summary>
public class DataValidatorAgent : BaseAgent
{
    public override AgentType Type => AgentType.DataValidator;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability>
        {
            AgentCapability.ValidateData
        };

    public DataValidatorAgent(ILogger logger)
        : base(logger, "DataValidator")
    {
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(AgentTask task, CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            _logger.LogInformation("🔍 DataValidatorAgent starting data validation");

            // Extract parameters
            var dataFrame = GetParameter<DataFrame>(task, "dataFrame")
                ?? throw new ArgumentException("dataFrame is required");

            var parameters = ExtractParameters(task);

            _logger.LogInformation($"Validating DataFrame: {dataFrame.RowCount} rows, {dataFrame.ColumnCount} columns");

            // Perform validation
            var validationResult = await Task.Run(() => ValidateDataFrame(dataFrame, parameters, cancellationToken), cancellationToken);

            validationResult.ValidationDuration = DateTime.UtcNow - startTime;

            // Log results
            LogValidationResults(validationResult);

            // Create result
            var result = AgentResult.Success(task.TaskId, AgentId)
                .WithData("validationResult", validationResult)
                .WithData("isValid", validationResult.IsValid)
                .WithData("qualityScore", validationResult.QualityScore)
                .WithData("errorCount", validationResult.Errors.Count)
                .WithData("warningCount", validationResult.Warnings.Count);

            // Add errors as warnings to result
            foreach (var error in validationResult.Errors)
            {
                result.WithWarning($"[{error.Code}] {error.Message}");
            }

            result.Metadata["validationDuration"] = validationResult.ValidationDuration.TotalSeconds.ToString("F3");
            result.Metadata["qualityScore"] = validationResult.QualityScore.ToString("F2");

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error validating data");
            return AgentResult.Failure(task.TaskId, AgentId, $"Data validation failed: {ex.Message}", ex);
        }
    }

    private ValidationParameters ExtractParameters(AgentTask task)
    {
        return new ValidationParameters
        {
            RequiredColumns = GetParameter<List<string>>(task, "requiredColumns") ?? new List<string>(),
            MaxMissingPercentage = GetParameter<double?>(task, "maxMissingPercentage") ?? 50.0,
            CheckOutliers = GetParameter<bool?>(task, "checkOutliers") ?? true,
            OutlierThreshold = GetParameter<double?>(task, "outlierThreshold") ?? 1.5,
            CheckDuplicates = GetParameter<bool?>(task, "checkDuplicates") ?? true,
            ExpectedYearRange = GetParameter<(int?, int?)?>(task, "expectedYearRange"),
            CheckYearContinuity = GetParameter<bool?>(task, "checkYearContinuity") ?? false,
            YearColumnName = GetParameter<string>(task, "yearColumn") ?? "Year",
            CountryColumnName = GetParameter<string>(task, "countryColumn") ?? "Country"
        };
    }

    private ValidationResult ValidateDataFrame(DataFrame dataFrame, ValidationParameters parameters, CancellationToken cancellationToken)
    {
        var result = new ValidationResult
        {
            Metrics = new DataQualityMetrics
            {
                TotalRows = dataFrame.RowCount,
                TotalColumns = dataFrame.ColumnCount
            }
        };

        // 1. Validate required columns
        ValidateRequiredColumns(dataFrame, parameters, result);

        // 2. Validate each column
        foreach (var column in dataFrame.Columns)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateColumn(dataFrame, column, parameters, result);
        }

        // 3. Calculate overall missing value percentage
        CalculateMissingValueMetrics(dataFrame, result);

        // 4. Check for duplicate rows
        if (parameters.CheckDuplicates)
        {
            CheckDuplicateRows(dataFrame, result);
        }

        // 5. Validate year range (if year column exists)
        if (dataFrame.Columns.Any(c => c.Name == parameters.YearColumnName))
        {
            ValidateYearColumn(dataFrame, parameters, result);
        }

        // 6. Calculate quality score
        CalculateQualityScore(result);

        // 7. Generate recommendations
        GenerateRecommendations(result);

        // 8. Determine if valid
        result.IsValid = result.Errors.Count == 0;

        return result;
    }

    private void ValidateRequiredColumns(DataFrame dataFrame, ValidationParameters parameters, ValidationResult result)
    {
        foreach (var requiredColumn in parameters.RequiredColumns)
        {
            if (!dataFrame.Columns.Any(c => c.Name == requiredColumn))
            {
                result.Errors.Add(new ValidationError
                {
                    Code = "MISSING_REQUIRED_COLUMN",
                    Message = $"Required column '{requiredColumn}' is missing",
                    ColumnName = requiredColumn,
                    Severity = ValidationSeverity.Critical
                });
            }
        }
    }

    private void ValidateColumn(DataFrame dataFrame, DataColumn column, ValidationParameters parameters, ValidationResult result)
    {
        var columnValidation = new ColumnValidation
        {
            ColumnName = column.Name,
            DataType = column.DataType,
            TotalValues = dataFrame.RowCount,
            IsValid = true
        };

        // Get column values
        var values = dataFrame.Rows
            .Select(r => r.ContainsKey(column.Name) ? r[column.Name] : null)
            .ToList();

        // Count missing values
        var missingCount = values.Count(v => v == null);
        columnValidation.MissingValues = missingCount;
        columnValidation.MissingPercentage = dataFrame.RowCount > 0
            ? (missingCount * 100.0 / dataFrame.RowCount)
            : 0;

        // Count unique values
        var nonNullValues = values.Where(v => v != null).ToList();
        columnValidation.UniqueValues = nonNullValues.Distinct().Count();

        // Check missing percentage threshold
        if (columnValidation.MissingPercentage > parameters.MaxMissingPercentage)
        {
            columnValidation.IsValid = false;
            columnValidation.Issues.Add($"High missing value percentage: {columnValidation.MissingPercentage:F2}%");

            result.Warnings.Add(new ValidationWarning
            {
                Code = "HIGH_MISSING_VALUES",
                Message = $"Column '{column.Name}' has {columnValidation.MissingPercentage:F2}% missing values (threshold: {parameters.MaxMissingPercentage}%)",
                ColumnName = column.Name,
                Severity = ValidationSeverity.Warning
            });

            result.Metrics.ColumnsWithHighMissing.Add(column.Name);
        }

        // Validate numeric columns
        if (column.DataType == DataType.Numeric || column.DataType == DataType.Integer)
        {
            ValidateNumericColumn(nonNullValues, column.Name, parameters, columnValidation, result);
        }

        // Validate string columns
        if (column.DataType == DataType.String)
        {
            ValidateStringColumn(nonNullValues, column.Name, columnValidation, result);
        }

        result.ColumnValidations[column.Name] = columnValidation;
    }

    private void ValidateNumericColumn(List<object?> nonNullValues, string columnName, ValidationParameters parameters, ColumnValidation columnValidation, ValidationResult result)
    {
        if (!nonNullValues.Any())
            return;

        try
        {
            var numericValues = nonNullValues
                .Select(v =>
                {
                    if (v is double d) return d;
                    if (v is int i) return (double)i;
                    if (v is float f) return (double)f;
                    if (v is long l) return (double)l;
                    return double.TryParse(v?.ToString(), out var parsed) ? parsed : (double?)null;
                })
                .Where(v => v.HasValue)
                .Select(v => v!.Value)
                .ToList();

            if (!numericValues.Any())
                return;

            // Calculate statistics
            var mean = numericValues.Average();
            var variance = numericValues.Sum(v => Math.Pow(v - mean, 2)) / numericValues.Count;
            var stdDev = Math.Sqrt(variance);

            columnValidation.Mean = mean;
            columnValidation.StdDev = stdDev;
            columnValidation.MinValue = numericValues.Min();
            columnValidation.MaxValue = numericValues.Max();

            // Check for outliers using IQR method
            if (parameters.CheckOutliers && numericValues.Count >= 4)
            {
                var sorted = numericValues.OrderBy(v => v).ToList();
                var q1Index = (int)(sorted.Count * 0.25);
                var q3Index = (int)(sorted.Count * 0.75);
                var q1 = sorted[q1Index];
                var q3 = sorted[q3Index];
                var iqr = q3 - q1;
                var lowerBound = q1 - (parameters.OutlierThreshold * iqr);
                var upperBound = q3 + (parameters.OutlierThreshold * iqr);

                var outliers = numericValues.Count(v => v < lowerBound || v > upperBound);
                columnValidation.OutliersDetected = outliers;

                if (outliers > 0)
                {
                    var outlierPercentage = (outliers * 100.0 / numericValues.Count);

                    if (outlierPercentage > 5.0)  // More than 5% outliers
                    {
                        result.Warnings.Add(new ValidationWarning
                        {
                            Code = "OUTLIERS_DETECTED",
                            Message = $"Column '{columnName}' has {outliers} outliers ({outlierPercentage:F2}%)",
                            ColumnName = columnName,
                            Severity = ValidationSeverity.Info
                        });
                    }
                }
            }

            // Check for zero variance (constant column)
            if (stdDev < 1e-10)
            {
                result.Warnings.Add(new ValidationWarning
                {
                    Code = "CONSTANT_COLUMN",
                    Message = $"Column '{columnName}' appears to be constant (no variation)",
                    ColumnName = columnName,
                    Severity = ValidationSeverity.Info
                });
            }

            // Check for infinite or NaN values
            var hasInvalidValues = numericValues.Any(v => double.IsNaN(v) || double.IsInfinity(v));
            if (hasInvalidValues)
            {
                result.Errors.Add(new ValidationError
                {
                    Code = "INVALID_NUMERIC_VALUES",
                    Message = $"Column '{columnName}' contains NaN or Infinity values",
                    ColumnName = columnName,
                    Severity = ValidationSeverity.Error
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning($"Error validating numeric column '{columnName}': {ex.Message}");
        }
    }

    private void ValidateStringColumn(List<object?> nonNullValues, string columnName, ColumnValidation columnValidation, ValidationResult result)
    {
        if (!nonNullValues.Any())
            return;

        var stringValues = nonNullValues
            .Select(v => v?.ToString())
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .ToList();

        if (!stringValues.Any())
        {
            result.Warnings.Add(new ValidationWarning
            {
                Code = "EMPTY_STRING_COLUMN",
                Message = $"Column '{columnName}' contains only empty or whitespace values",
                ColumnName = columnName,
                Severity = ValidationSeverity.Warning
            });
            return;
        }

        // Check for very low cardinality (might be categorical)
        var uniqueCount = stringValues.Distinct().Count();
        if (uniqueCount < 10 && uniqueCount < stringValues.Count * 0.1)
        {
            result.Warnings.Add(new ValidationWarning
            {
                Code = "LOW_CARDINALITY",
                Message = $"Column '{columnName}' has low cardinality ({uniqueCount} unique values) - consider treating as categorical",
                ColumnName = columnName,
                Severity = ValidationSeverity.Info
            });
        }

        // Check for very long strings (potential data issues)
        var maxLength = stringValues.Max(s => s!.Length);
        if (maxLength > 1000)
        {
            result.Warnings.Add(new ValidationWarning
            {
                Code = "LONG_STRING_VALUES",
                Message = $"Column '{columnName}' contains very long values (max: {maxLength} characters)",
                ColumnName = columnName,
                Severity = ValidationSeverity.Info
            });
        }
    }

    private void CalculateMissingValueMetrics(DataFrame dataFrame, ValidationResult result)
    {
        var totalCells = dataFrame.RowCount * dataFrame.ColumnCount;
        if (totalCells == 0)
        {
            result.Metrics.MissingValuePercentage = 0;
            result.Metrics.CompleteRowsPercentage = 0;
            return;
        }

        // Calculate total missing values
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

        result.Metrics.MissingValuePercentage = (totalMissing * 100.0) / totalCells;

        // Calculate complete rows
        var completeRows = dataFrame.Rows.Count(row =>
        {
            return dataFrame.Columns.All(column =>
                row.ContainsKey(column.Name) && row[column.Name] != null);
        });

        result.Metrics.CompleteRows = completeRows;
        result.Metrics.CompleteRowsPercentage = (completeRows * 100.0) / dataFrame.RowCount;

        // Estimate memory size
        result.Metrics.MemorySizeBytes = EstimateMemorySize(dataFrame);
    }

    private void CheckDuplicateRows(DataFrame dataFrame, ValidationResult result)
    {
        var rowSignatures = new HashSet<string>();
        var duplicateCount = 0;

        foreach (var row in dataFrame.Rows)
        {
            // Create a signature for the row
            var signature = string.Join("|", dataFrame.Columns
                .OrderBy(c => c.Name)
                .Select(c => row.ContainsKey(c.Name) ? row[c.Name]?.ToString() ?? "NULL" : "NULL"));

            if (!rowSignatures.Add(signature))
            {
                duplicateCount++;
            }
        }

        result.Metrics.DuplicateRows = duplicateCount;

        if (duplicateCount > 0)
        {
            var duplicatePercentage = (duplicateCount * 100.0) / dataFrame.RowCount;
            result.Warnings.Add(new ValidationWarning
            {
                Code = "DUPLICATE_ROWS",
                Message = $"Found {duplicateCount} duplicate rows ({duplicatePercentage:F2}%)",
                Severity = ValidationSeverity.Warning
            });
        }
    }

    private void ValidateYearColumn(DataFrame dataFrame, ValidationParameters parameters, ValidationResult result)
    {
        var yearColumn = dataFrame.Columns.FirstOrDefault(c => c.Name == parameters.YearColumnName);
        if (yearColumn == null)
            return;

        var years = dataFrame.Rows
            .Select(r => r.ContainsKey(parameters.YearColumnName) ? r[parameters.YearColumnName] : null)
            .Where(v => v != null)
            .Select(v =>
            {
                if (v is int intYear) return intYear;
                if (v is double doubleYear) return (int)doubleYear;
                if (int.TryParse(v!.ToString(), out var year)) return year;
                return (int?)null;
            })
            .Where(y => y.HasValue)
            .Select(y => y!.Value)
            .ToList();

        if (!years.Any())
        {
            result.Errors.Add(new ValidationError
            {
                Code = "INVALID_YEAR_COLUMN",
                Message = $"Year column '{parameters.YearColumnName}' contains no valid year values",
                ColumnName = parameters.YearColumnName,
                Severity = ValidationSeverity.Error
            });
            return;
        }

        var minYear = years.Min();
        var maxYear = years.Max();

        // Check if years are reasonable (e.g., between 1800 and 2100)
        if (minYear < 1800 || maxYear > 2100)
        {
            result.Warnings.Add(new ValidationWarning
            {
                Code = "UNUSUAL_YEAR_RANGE",
                Message = $"Year range ({minYear} - {maxYear}) is unusual",
                ColumnName = parameters.YearColumnName,
                Severity = ValidationSeverity.Warning
            });
        }

        // Check against expected year range
        if (parameters.ExpectedYearRange.HasValue)
        {
            var (expectedMin, expectedMax) = parameters.ExpectedYearRange.Value;
            if (expectedMin.HasValue && minYear < expectedMin.Value)
            {
                result.Warnings.Add(new ValidationWarning
                {
                    Code = "YEAR_BELOW_EXPECTED",
                    Message = $"Minimum year ({minYear}) is below expected ({expectedMin.Value})",
                    ColumnName = parameters.YearColumnName,
                    Severity = ValidationSeverity.Warning
                });
            }
            if (expectedMax.HasValue && maxYear > expectedMax.Value)
            {
                result.Warnings.Add(new ValidationWarning
                {
                    Code = "YEAR_ABOVE_EXPECTED",
                    Message = $"Maximum year ({maxYear}) is above expected ({expectedMax.Value})",
                    ColumnName = parameters.YearColumnName,
                    Severity = ValidationSeverity.Warning
                });
            }
        }

        // Check for year continuity
        if (parameters.CheckYearContinuity)
        {
            var uniqueYears = years.Distinct().OrderBy(y => y).ToList();
            var gaps = new List<int>();

            for (int i = 1; i < uniqueYears.Count; i++)
            {
                if (uniqueYears[i] - uniqueYears[i - 1] > 1)
                {
                    gaps.Add(uniqueYears[i - 1]);
                }
            }

            if (gaps.Any())
            {
                result.Warnings.Add(new ValidationWarning
                {
                    Code = "YEAR_GAPS",
                    Message = $"Found {gaps.Count} gaps in year continuity (first gap after {gaps[0]})",
                    ColumnName = parameters.YearColumnName,
                    Severity = ValidationSeverity.Info
                });
            }
        }
    }

    private void CalculateQualityScore(ValidationResult result)
    {
        // Quality score calculation (0-100)
        var score = 100.0;

        // Deduct points for errors (critical issues)
        score -= result.Errors.Count * 20.0;

        // Deduct points for warnings
        score -= result.Warnings.Count * 5.0;

        // Deduct points for missing values
        score -= result.Metrics.MissingValuePercentage * 0.5;

        // Deduct points for duplicate rows
        if (result.Metrics.TotalRows > 0)
        {
            var duplicatePercentage = (result.Metrics.DuplicateRows * 100.0) / result.Metrics.TotalRows;
            score -= duplicatePercentage * 0.3;
        }

        // Bonus for high completeness
        if (result.Metrics.CompleteRowsPercentage > 95.0)
        {
            score += 5.0;
        }

        // Ensure score is between 0 and 100
        result.QualityScore = Math.Max(0, Math.Min(100, score));
    }

    private void GenerateRecommendations(ValidationResult result)
    {
        // Recommendations based on validation results

        if (result.Metrics.MissingValuePercentage > 10.0)
        {
            result.Recommendations.Add($"Consider imputation strategies for missing values ({result.Metrics.MissingValuePercentage:F2}% missing)");
        }

        if (result.Metrics.ColumnsWithHighMissing.Any())
        {
            result.Recommendations.Add($"Consider removing columns with high missing values: {string.Join(", ", result.Metrics.ColumnsWithHighMissing)}");
        }

        if (result.Metrics.DuplicateRows > 0)
        {
            result.Recommendations.Add("Remove duplicate rows before analysis");
        }

        var columnsWithOutliers = result.ColumnValidations.Values
            .Where(cv => cv.OutliersDetected > 0)
            .Select(cv => cv.ColumnName)
            .ToList();

        if (columnsWithOutliers.Any())
        {
            result.Recommendations.Add($"Investigate outliers in: {string.Join(", ", columnsWithOutliers)}");
        }

        if (result.Metrics.CompleteRowsPercentage < 50.0)
        {
            result.Recommendations.Add("Low data completeness - consider collecting more data or using listwise deletion carefully");
        }

        if (result.Errors.Any(e => e.Code == "MISSING_REQUIRED_COLUMN"))
        {
            result.Recommendations.Add("Critical: Add missing required columns before proceeding with analysis");
        }
    }

    private long EstimateMemorySize(DataFrame dataFrame)
    {
        // Rough estimate: 8 bytes per numeric value, 50 bytes average per string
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

    private void LogValidationResults(ValidationResult result)
    {
        _logger.LogInformation($"✅ Validation complete - Quality Score: {result.QualityScore:F2}/100");
        _logger.LogInformation($"   Errors: {result.Errors.Count}, Warnings: {result.Warnings.Count}");
        _logger.LogInformation($"   Missing Values: {result.Metrics.MissingValuePercentage:F2}%");
        _logger.LogInformation($"   Complete Rows: {result.Metrics.CompleteRows}/{result.Metrics.TotalRows} ({result.Metrics.CompleteRowsPercentage:F2}%)");
        _logger.LogInformation($"   Duplicate Rows: {result.Metrics.DuplicateRows}");

        if (result.Errors.Any())
        {
            _logger.LogWarning($"⚠️ {result.Errors.Count} ERRORS found:");
            foreach (var error in result.Errors.Take(5))
            {
                _logger.LogWarning($"   - [{error.Code}] {error.Message}");
            }
            if (result.Errors.Count > 5)
            {
                _logger.LogWarning($"   ... and {result.Errors.Count - 5} more");
            }
        }

        if (result.Warnings.Any())
        {
            _logger.LogInformation($"ℹ️ {result.Warnings.Count} warnings:");
            foreach (var warning in result.Warnings.Take(3))
            {
                _logger.LogInformation($"   - [{warning.Code}] {warning.Message}");
            }
            if (result.Warnings.Count > 3)
            {
                _logger.LogInformation($"   ... and {result.Warnings.Count - 3} more");
            }
        }

        if (result.Recommendations.Any())
        {
            _logger.LogInformation($"💡 {result.Recommendations.Count} recommendations:");
            foreach (var rec in result.Recommendations.Take(3))
            {
                _logger.LogInformation($"   - {rec}");
            }
        }
    }
}
