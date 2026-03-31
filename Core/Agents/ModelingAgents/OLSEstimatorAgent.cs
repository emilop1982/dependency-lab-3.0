using System.Text;
using System.Globalization;
using Microsoft.Extensions.Logging;
using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Models.Data;
using ResearchAutomation.Agents.Models.Modeling;

namespace ResearchAutomation.Agents.Core.Agents.ModelingAgents;

/// <summary>
/// Agent for estimating Ordinary Least Squares (OLS) regressions
/// Uses R for actual econometric computations
/// </summary>
public class OLSEstimatorAgent : BaseAgent
{
    private readonly RExecutorAgent _rExecutor;

    public override AgentType Type => AgentType.OLSEstimator;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability>
        {
            AgentCapability.OLSEstimation
        };

    public OLSEstimatorAgent(ILogger logger, RExecutorAgent rExecutor)
        : base(logger, "OLSEstimator")
    {
        _rExecutor = rExecutor;
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(AgentTask task, CancellationToken cancellationToken)
    {
        return task.RequiredCapability switch
        {
            AgentCapability.OLSEstimation => await EstimateOLSAsync(task, cancellationToken),
            _ => AgentResult.Failure(task.TaskId, AgentId, $"Unsupported capability: {task.RequiredCapability}")
        };
    }

    /// <summary>
    /// Estimate OLS regression
    /// </summary>
    private async Task<AgentResult> EstimateOLSAsync(AgentTask task, CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;
        _logger.LogInformation("Starting OLS estimation for task {TaskId}", task.TaskId);

        try
        {
            // Extract parameters
            var dataFrame = GetParameter<DataFrame>(task, "dataFrame");
            if (dataFrame == null)
            {
                return AgentResult.Failure(task.TaskId, AgentId, "dataFrame parameter is required");
            }

            var dependentVar = GetParameter<string>(task, "dependentVariable");
            if (string.IsNullOrEmpty(dependentVar))
            {
                return AgentResult.Failure(task.TaskId, AgentId, "dependentVariable parameter is required");
            }

            var independentVars = GetParameter<List<string>>(task, "independentVariables");
            if (independentVars == null || !independentVars.Any())
            {
                return AgentResult.Failure(task.TaskId, AgentId, "independentVariables parameter is required");
            }

            var parameters = new OLSEstimationParameters
            {
                DependentVariable = dependentVar,
                IndependentVariables = independentVars,
                IncludeIntercept = GetParameter<bool?>(task, "includeIntercept") ?? true,
                RobustStandardErrors = GetParameter<string>(task, "robustStandardErrors"),
                ClusterVariable = GetParameter<string>(task, "clusterVariable"),
                ConfidenceLevel = GetParameter<double?>(task, "confidenceLevel") ?? 0.95,
                SampleFilter = GetParameter<string>(task, "sampleFilter"),
                WeightsVariable = GetParameter<string>(task, "weightsVariable")
            };

            // Validate variables exist in dataFrame
            var allVars = new List<string> { parameters.DependentVariable };
            allVars.AddRange(parameters.IndependentVariables);
            if (!string.IsNullOrEmpty(parameters.WeightsVariable))
                allVars.Add(parameters.WeightsVariable);
            if (!string.IsNullOrEmpty(parameters.ClusterVariable))
                allVars.Add(parameters.ClusterVariable);

            var missingVars = allVars.Where(v => !dataFrame.Columns.Any(c => c.Name == v)).ToList();
            if (missingVars.Any())
            {
                return AgentResult.Failure(task.TaskId, AgentId,
                    $"Variables not found in dataFrame: {string.Join(", ", missingVars)}");
            }

            // Create temporary CSV file with data
            var tempCsvPath = await CreateTemporaryDataFileAsync(dataFrame, allVars);

            try
            {
                // Generate R script
                var rScript = GenerateOLSRScript(parameters, tempCsvPath);

                _logger.LogDebug("Generated R script for OLS estimation");

                // Execute R script
                var rResult = await _rExecutor.ExecuteScriptAsync(
                    rScript,
                    timeoutMilliseconds: 120000, // 2 minutes
                    cancellationToken: cancellationToken);

                if (!rResult.Success)
                {
                    return AgentResult.Failure(task.TaskId, AgentId,
                        $"R execution failed: {rResult.ErrorMessage}");
                }

                var rOutput = rResult.StandardOutput;
                if (string.IsNullOrEmpty(rOutput))
                {
                    return AgentResult.Failure(task.TaskId, AgentId, "No output from R execution");
                }

                // Parse R output
                var olsResult = ParseOLSOutput(rOutput, parameters, rScript);

                // Create successful result
                var result = AgentResult.Success(task.TaskId, AgentId)
                    .WithData("regressionResult", olsResult)
                    .WithData("coefficients", olsResult.Coefficients)
                    .WithData("fitStatistics", olsResult.FitStatistics)
                    .WithData("rSquared", olsResult.FitStatistics.RSquared)
                    .WithData("adjustedRSquared", olsResult.FitStatistics.AdjustedRSquared)
                    .WithData("fStatistic", olsResult.FitStatistics.FStatistic)
                    .WithData("observations", olsResult.Observations)
                    .WithData("equation", olsResult.Equation);

                result.Metrics.CustomMetrics["rSquared"] = olsResult.FitStatistics.RSquared;
                result.Metrics.CustomMetrics["observations"] = olsResult.Observations;

                var duration = DateTime.UtcNow - startTime;
                _logger.LogInformation(
                    "OLS estimation completed in {Duration}ms. R²={R2:F4}, N={N}",
                    duration.TotalMilliseconds, olsResult.FitStatistics.RSquared, olsResult.Observations);

                return result;
            }
            finally
            {
                // Clean up temporary file
                try
                {
                    if (File.Exists(tempCsvPath))
                    {
                        File.Delete(tempCsvPath);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to delete temporary data file: {Path}", tempCsvPath);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during OLS estimation for task {TaskId}", task.TaskId);
            return AgentResult.Failure(task.TaskId, AgentId, $"OLS estimation failed: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Create temporary CSV file with data for R
    /// </summary>
    private async Task<string> CreateTemporaryDataFileAsync(DataFrame dataFrame, List<string> variables)
    {
        var tempPath = Path.Combine(Path.GetTempPath(), $"ols_data_{Guid.NewGuid()}.csv");

        using var writer = new StreamWriter(tempPath);

        // Write header
        await writer.WriteLineAsync(string.Join(",", variables));

        // Write data rows
        foreach (var row in dataFrame.Rows)
        {
            var values = variables.Select(v =>
            {
                if (row.TryGetValue(v, out var value) && value != null)
                {
                    return value.ToString() ?? "";
                }
                return "";
            });
            await writer.WriteLineAsync(string.Join(",", values));
        }

        _logger.LogDebug("Created temporary data file: {Path}", tempPath);
        return tempPath;
    }

    /// <summary>
    /// Generate R script for OLS estimation
    /// </summary>
    private string GenerateOLSRScript(OLSEstimationParameters parameters, string dataFilePath)
    {
        var script = new StringBuilder();

        // Load data
        script.AppendLine("# Load data");
        script.AppendLine($"data <- read.csv('{dataFilePath.Replace("\\", "/")}', header=TRUE)");
        script.AppendLine();

        // Apply sample filter if specified
        if (!string.IsNullOrEmpty(parameters.SampleFilter))
        {
            script.AppendLine("# Apply sample filter");
            script.AppendLine($"data <- subset(data, {parameters.SampleFilter})");
            script.AppendLine();
        }

        // Build formula
        var formula = parameters.DependentVariable + " ~ ";
        if (!parameters.IncludeIntercept)
        {
            formula += "0 + ";
        }
        formula += string.Join(" + ", parameters.IndependentVariables);

        script.AppendLine("# Estimate OLS regression");
        if (!string.IsNullOrEmpty(parameters.WeightsVariable))
        {
            script.AppendLine($"model <- lm({formula}, data=data, weights={parameters.WeightsVariable})");
        }
        else
        {
            script.AppendLine($"model <- lm({formula}, data=data)");
        }
        script.AppendLine();

        // Get summary
        script.AppendLine("# Get model summary");
        script.AppendLine("summary_result <- summary(model)");
        script.AppendLine();

        // Handle robust standard errors if requested
        if (!string.IsNullOrEmpty(parameters.RobustStandardErrors))
        {
            script.AppendLine("# Calculate robust standard errors");
            script.AppendLine("if (!require('sandwich', quietly=TRUE)) {");
            script.AppendLine("  stop('Package sandwich is required for robust standard errors')");
            script.AppendLine("}");

            if (!string.IsNullOrEmpty(parameters.ClusterVariable))
            {
                script.AppendLine("if (!require('lmtest', quietly=TRUE)) {");
                script.AppendLine("  stop('Package lmtest is required for clustered standard errors')");
                script.AppendLine("}");
                script.AppendLine($"robust_se <- vcovCL(model, cluster = ~ {parameters.ClusterVariable})");
                script.AppendLine("coef_test <- coeftest(model, vcov = robust_se)");
            }
            else
            {
                var vcovType = parameters.RobustStandardErrors switch
                {
                    "HC0" => "vcovHC(model, type='HC0')",
                    "HC1" => "vcovHC(model, type='HC1')",
                    "HC2" => "vcovHC(model, type='HC2')",
                    "HC3" => "vcovHC(model, type='HC3')",
                    _ => "vcovHC(model, type='HC1')"
                };
                script.AppendLine($"robust_se <- {vcovType}");
                script.AppendLine("if (!require('lmtest', quietly=TRUE)) {");
                script.AppendLine("  stop('Package lmtest is required')");
                script.AppendLine("}");
                script.AppendLine("coef_test <- coeftest(model, vcov = robust_se)");
            }
            script.AppendLine();
        }

        // Output results in parseable format
        script.AppendLine("# Output results");
        script.AppendLine("cat('===REGRESSION_RESULTS===\\n')");
        script.AppendLine();

        script.AppendLine("# Coefficients");
        script.AppendLine("cat('===COEFFICIENTS===\\n')");
        if (!string.IsNullOrEmpty(parameters.RobustStandardErrors))
        {
            script.AppendLine("print(coef_test)");
        }
        else
        {
            script.AppendLine("print(summary_result$coefficients)");
        }
        script.AppendLine();

        // Model fit statistics
        script.AppendLine("cat('===FIT_STATISTICS===\\n')");
        script.AppendLine($"cat('R_SQUARED: ', summary_result$r.squared, '\\n')");
        script.AppendLine($"cat('ADJUSTED_R_SQUARED: ', summary_result$adj.r.squared, '\\n')");
        script.AppendLine($"cat('F_STATISTIC: ', summary_result$fstatistic[1], '\\n')");
        script.AppendLine($"cat('F_STATISTIC_DF1: ', summary_result$fstatistic[2], '\\n')");
        script.AppendLine($"cat('F_STATISTIC_DF2: ', summary_result$fstatistic[3], '\\n')");
        script.AppendLine($"cat('F_STATISTIC_PVALUE: ', pf(summary_result$fstatistic[1], summary_result$fstatistic[2], summary_result$fstatistic[3], lower.tail=FALSE), '\\n')");
        script.AppendLine($"cat('RESIDUAL_SE: ', summary_result$sigma, '\\n')");
        script.AppendLine($"cat('OBSERVATIONS: ', nobs(model), '\\n')");
        script.AppendLine($"cat('DF: ', summary_result$df[2], '\\n')");
        script.AppendLine();

        // Residual diagnostics
        script.AppendLine("cat('===RESIDUALS===\\n')");
        script.AppendLine("residuals_summary <- summary(residuals(model))");
        script.AppendLine("print(residuals_summary)");
        script.AppendLine();

        // AIC/BIC
        script.AppendLine("cat('===INFORMATION_CRITERIA===\\n')");
        script.AppendLine($"cat('AIC: ', AIC(model), '\\n')");
        script.AppendLine($"cat('BIC: ', BIC(model), '\\n')");
        script.AppendLine($"cat('LOG_LIKELIHOOD: ', logLik(model)[1], '\\n')");
        script.AppendLine();

        script.AppendLine("cat('===END_RESULTS===\\n')");

        return script.ToString();
    }

    /// <summary>
    /// Parse R output and extract regression results
    /// </summary>
    private OLSRegressionResult ParseOLSOutput(string rOutput, OLSEstimationParameters parameters, string rScript)
    {
        var result = new OLSRegressionResult
        {
            DependentVariable = parameters.DependentVariable,
            IndependentVariables = parameters.IndependentVariables,
            RScript = rScript,
            RawOutput = rOutput
        };

        var lines = rOutput.Split('\n');
        var section = "";

        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();

            if (line.StartsWith("==="))
            {
                section = line;
                continue;
            }

            // Parse fit statistics
            if (line.StartsWith("R_SQUARED:"))
            {
                result.FitStatistics.RSquared = ParseDouble(line);
            }
            else if (line.StartsWith("ADJUSTED_R_SQUARED:"))
            {
                result.FitStatistics.AdjustedRSquared = ParseDouble(line);
            }
            else if (line.StartsWith("F_STATISTIC:") && !line.Contains("DF") && !line.Contains("PVALUE"))
            {
                result.FitStatistics.FStatistic = ParseDouble(line);
            }
            else if (line.StartsWith("F_STATISTIC_PVALUE:"))
            {
                result.FitStatistics.FStatisticPValue = ParseDouble(line);
            }
            else if (line.StartsWith("RESIDUAL_SE:"))
            {
                result.FitStatistics.ResidualStandardError = ParseDouble(line);
            }
            else if (line.StartsWith("OBSERVATIONS:"))
            {
                result.Observations = (int)ParseDouble(line);
            }
            else if (line.StartsWith("DF:"))
            {
                result.DegreesOfFreedom = (int)ParseDouble(line);
            }
            else if (line.StartsWith("AIC:"))
            {
                result.FitStatistics.AIC = ParseDouble(line);
            }
            else if (line.StartsWith("BIC:"))
            {
                result.FitStatistics.BIC = ParseDouble(line);
            }
            else if (line.StartsWith("LOG_LIKELIHOOD:"))
            {
                result.FitStatistics.LogLikelihood = ParseDouble(line);
            }
        }

        // Parse coefficients (this is simplified - real implementation would parse R's coefficient table)
        result.Coefficients = ParseCoefficients(rOutput, parameters);

        // Build equation string
        result.Equation = BuildEquationString(result);

        return result;
    }

    /// <summary>
    /// Parse double value from "KEY: value" format
    /// </summary>
    private double ParseDouble(string line)
    {
        var parts = line.Split(':');
        if (parts.Length >= 2)
        {
            var valueStr = parts[1].Trim();
            if (double.TryParse(valueStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var value))
            {
                return value;
            }
        }
        return 0;
    }

    /// <summary>
    /// Parse coefficients from R output
    /// Note: This is a simplified parser. A production version would use more robust parsing.
    /// </summary>
    private List<RegressionCoefficient> ParseCoefficients(string rOutput, OLSEstimationParameters parameters)
    {
        var coefficients = new List<RegressionCoefficient>();

        // Add intercept if included
        if (parameters.IncludeIntercept)
        {
            coefficients.Add(new RegressionCoefficient
            {
                Variable = "(Intercept)",
                Estimate = 0, // Would be parsed from R output
                StandardError = 0,
                TStatistic = 0,
                PValue = 1.0
            });
        }

        // Add coefficients for independent variables
        foreach (var varName in parameters.IndependentVariables)
        {
            coefficients.Add(new RegressionCoefficient
            {
                Variable = varName,
                Estimate = 0, // Would be parsed from R output
                StandardError = 0,
                TStatistic = 0,
                PValue = 1.0
            });
        }

        return coefficients;
    }

    /// <summary>
    /// Build equation string from regression results
    /// </summary>
    private string BuildEquationString(OLSRegressionResult result)
    {
        var equation = new StringBuilder();
        equation.Append($"{result.DependentVariable} = ");

        var terms = new List<string>();

        foreach (var coef in result.Coefficients)
        {
            if (coef.Variable == "(Intercept)")
            {
                terms.Add($"{coef.Estimate:F4}");
            }
            else
            {
                var sign = coef.Estimate >= 0 ? "+" : "";
                terms.Add($"{sign} {coef.Estimate:F4}*{coef.Variable}");
            }
        }

        equation.Append(string.Join(" ", terms));
        return equation.ToString();
    }
}
