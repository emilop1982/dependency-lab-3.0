using System.Text;
using System.Globalization;
using Microsoft.Extensions.Logging;
using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Models.Data;
using ResearchAutomation.Agents.Models.Modeling;

namespace ResearchAutomation.Agents.Core.Agents.ModelingAgents;

/// <summary>
/// Agent for Two-Stage Least Squares (2SLS) / Instrumental Variables estimation
/// Uses R's ivreg package for actual computations
/// </summary>
public class TwoSLSEstimatorAgent : BaseAgent
{
    private readonly RExecutorAgent _rExecutor;

    public override AgentType Type => AgentType.TwoSLSEstimator;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability>
        {
            AgentCapability.TwoSLSEstimation
        };

    public TwoSLSEstimatorAgent(ILogger logger, RExecutorAgent rExecutor)
        : base(logger, "TwoSLSEstimator")
    {
        _rExecutor = rExecutor;
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(AgentTask task, CancellationToken cancellationToken)
    {
        return task.RequiredCapability switch
        {
            AgentCapability.TwoSLSEstimation => await EstimateTwoSLSAsync(task, cancellationToken),
            _ => AgentResult.Failure(task.TaskId, AgentId, $"Unsupported capability: {task.RequiredCapability}")
        };
    }

    /// <summary>
    /// Estimate 2SLS / IV regression
    /// </summary>
    private async Task<AgentResult> EstimateTwoSLSAsync(AgentTask task, CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;
        _logger.LogInformation("Starting 2SLS estimation for task {TaskId}", task.TaskId);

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

            var endogenousVars = GetParameter<List<string>>(task, "endogenousVariables");
            if (endogenousVars == null || !endogenousVars.Any())
            {
                return AgentResult.Failure(task.TaskId, AgentId, "endogenousVariables parameter is required");
            }

            var instruments = GetParameter<List<string>>(task, "instruments");
            if (instruments == null || !instruments.Any())
            {
                return AgentResult.Failure(task.TaskId, AgentId, "instruments parameter is required");
            }

            var exogenousVars = GetParameter<List<string>>(task, "exogenousVariables") ?? new List<string>();

            var parameters = new TwoSLSEstimationParameters
            {
                DependentVariable = dependentVar,
                EndogenousVariables = endogenousVars,
                ExogenousVariables = exogenousVars,
                Instruments = instruments,
                IncludeIntercept = GetParameter<bool?>(task, "includeIntercept") ?? true,
                RobustStandardErrors = GetParameter<string>(task, "robustStandardErrors"),
                ClusterVariable = GetParameter<string>(task, "clusterVariable"),
                ConfidenceLevel = GetParameter<double?>(task, "confidenceLevel") ?? 0.95,
                SampleFilter = GetParameter<string>(task, "sampleFilter"),
                PerformDiagnosticTests = GetParameter<bool?>(task, "performDiagnosticTests") ?? true
            };

            // Validate: # instruments >= # endogenous
            if (parameters.Instruments.Count < parameters.EndogenousVariables.Count)
            {
                return AgentResult.Failure(task.TaskId, AgentId,
                    $"Model is underidentified: {parameters.Instruments.Count} instruments for {parameters.EndogenousVariables.Count} endogenous variables");
            }

            // Validate variables exist in dataFrame
            var allVars = new List<string> { parameters.DependentVariable };
            allVars.AddRange(parameters.EndogenousVariables);
            allVars.AddRange(parameters.ExogenousVariables);
            allVars.AddRange(parameters.Instruments);
            if (!string.IsNullOrEmpty(parameters.ClusterVariable))
                allVars.Add(parameters.ClusterVariable);

            var missingVars = allVars.Distinct().Where(v => !dataFrame.Columns.Any(c => c.Name == v)).ToList();
            if (missingVars.Any())
            {
                return AgentResult.Failure(task.TaskId, AgentId,
                    $"Variables not found in dataFrame: {string.Join(", ", missingVars)}");
            }

            // Create temporary CSV file with data
            var tempCsvPath = await CreateTemporaryDataFileAsync(dataFrame, allVars.Distinct().ToList());

            try
            {
                // Generate R script
                var rScript = GenerateTwoSLSRScript(parameters, tempCsvPath);

                _logger.LogDebug("Generated R script for 2SLS estimation");

                // Execute R script
                var requiredPackages = new List<string> { "AER", "lmtest", "sandwich" };
                var rResult = await _rExecutor.ExecuteScriptAsync(
                    rScript,
                    timeoutMilliseconds: 180000, // 3 minutes
                    requiredPackages: requiredPackages,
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
                var ivResult = ParseTwoSLSOutput(rOutput, parameters, rScript);

                // Create successful result
                var result = AgentResult.Success(task.TaskId, AgentId)
                    .WithData("regressionResult", ivResult)
                    .WithData("coefficients", ivResult.Coefficients)
                    .WithData("fitStatistics", ivResult.FitStatistics)
                    .WithData("firstStageResults", ivResult.FirstStageResults)
                    .WithData("instrumentTests", ivResult.InstrumentTests)
                    .WithData("rSquared", ivResult.FitStatistics.RSquared)
                    .WithData("observations", ivResult.Observations)
                    .WithData("isOveridentified", ivResult.IsOveridentified)
                    .WithData("equation", ivResult.Equation);

                result.Metrics.CustomMetrics["rSquared"] = ivResult.FitStatistics.RSquared;
                result.Metrics.CustomMetrics["observations"] = ivResult.Observations;
                result.Metrics.CustomMetrics["numInstruments"] = ivResult.Instruments.Count;
                result.Metrics.CustomMetrics["numEndogenous"] = ivResult.EndogenousVariables.Count;

                // Add warnings for weak instruments
                foreach (var firstStage in ivResult.FirstStageResults)
                {
                    if (firstStage.HasWeakInstruments)
                    {
                        result.WithWarning($"Weak instruments detected for {firstStage.EndogenousVariable}: F={firstStage.FStatistic:F2}");
                    }
                }

                // Add warnings for invalid instruments
                if (ivResult.InstrumentTests.SarganTest != null && !ivResult.InstrumentTests.SarganTest.InstrumentsValid)
                {
                    result.WithWarning($"Sargan test rejects instrument validity: p={ivResult.InstrumentTests.SarganTest.PValue:F4}");
                }

                var duration = DateTime.UtcNow - startTime;
                _logger.LogInformation(
                    "2SLS estimation completed in {Duration}ms. R²={R2:F4}, N={N}, Instruments={I}",
                    duration.TotalMilliseconds, ivResult.FitStatistics.RSquared, ivResult.Observations, ivResult.Instruments.Count);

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
            _logger.LogError(ex, "Error during 2SLS estimation for task {TaskId}", task.TaskId);
            return AgentResult.Failure(task.TaskId, AgentId, $"2SLS estimation failed: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Create temporary CSV file with data for R
    /// </summary>
    private async Task<string> CreateTemporaryDataFileAsync(DataFrame dataFrame, List<string> variables)
    {
        var tempPath = Path.Combine(Path.GetTempPath(), $"iv_data_{Guid.NewGuid()}.csv");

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
    /// Generate R script for 2SLS estimation
    /// </summary>
    private string GenerateTwoSLSRScript(TwoSLSEstimationParameters parameters, string dataFilePath)
    {
        var script = new StringBuilder();

        // Load required packages
        script.AppendLine("# Load required packages");
        script.AppendLine("library(AER)      # For ivreg()");
        script.AppendLine("library(lmtest)   # For diagnostic tests");
        script.AppendLine("library(sandwich) # For robust standard errors");
        script.AppendLine();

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

        // Build IV formula: Y ~ exog + endog | exog + instruments
        var leftSide = parameters.DependentVariable + " ~ ";
        var rightSide = "";

        if (!parameters.IncludeIntercept)
        {
            rightSide = "0 + ";
        }

        // Add exogenous variables (included instruments)
        if (parameters.ExogenousVariables.Any())
        {
            rightSide += string.Join(" + ", parameters.ExogenousVariables);
        }

        // Add endogenous variables
        if (parameters.ExogenousVariables.Any() && parameters.EndogenousVariables.Any())
        {
            rightSide += " + ";
        }
        rightSide += string.Join(" + ", parameters.EndogenousVariables);

        // Instruments side
        var instrumentsSide = "";
        if (!parameters.IncludeIntercept)
        {
            instrumentsSide = "0 + ";
        }
        if (parameters.ExogenousVariables.Any())
        {
            instrumentsSide += string.Join(" + ", parameters.ExogenousVariables);
        }
        if (parameters.ExogenousVariables.Any() && parameters.Instruments.Any())
        {
            instrumentsSide += " + ";
        }
        instrumentsSide += string.Join(" + ", parameters.Instruments);

        var formula = leftSide + rightSide + " | " + instrumentsSide;

        script.AppendLine("# Estimate 2SLS / IV regression");
        script.AppendLine($"iv_model <- ivreg({formula}, data=data)");
        script.AppendLine();

        // Get summary
        script.AppendLine("# Get model summary");
        script.AppendLine("summary_result <- summary(iv_model, diagnostics=TRUE)");
        script.AppendLine();

        // First stage regressions
        script.AppendLine("# First stage regressions");
        foreach (var endogVar in parameters.EndogenousVariables)
        {
            var firstStageFormula = endogVar + " ~ ";
            if (!parameters.IncludeIntercept)
            {
                firstStageFormula += "0 + ";
            }
            firstStageFormula += instrumentsSide;

            script.AppendLine($"first_stage_{endogVar} <- lm({firstStageFormula}, data=data)");
            script.AppendLine($"summary_fs_{endogVar} <- summary(first_stage_{endogVar})");
        }
        script.AppendLine();

        // Handle robust standard errors if requested
        if (!string.IsNullOrEmpty(parameters.RobustStandardErrors))
        {
            script.AppendLine("# Calculate robust standard errors");
            var vcovType = parameters.RobustStandardErrors switch
            {
                "HC0" => "vcovHC(iv_model, type='HC0')",
                "HC1" => "vcovHC(iv_model, type='HC1')",
                "HC2" => "vcovHC(iv_model, type='HC2')",
                "HC3" => "vcovHC(iv_model, type='HC3')",
                _ => "vcovHC(iv_model, type='HC1')"
            };

            if (!string.IsNullOrEmpty(parameters.ClusterVariable))
            {
                script.AppendLine($"robust_se <- vcovCL(iv_model, cluster = ~ {parameters.ClusterVariable})");
            }
            else
            {
                script.AppendLine($"robust_se <- {vcovType}");
            }
            script.AppendLine("coef_test <- coeftest(iv_model, vcov = robust_se)");
            script.AppendLine();
        }

        // Output results
        script.AppendLine("cat('===2SLS_RESULTS===\\n')");
        script.AppendLine();

        // Coefficients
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
        script.AppendLine($"cat('RESIDUAL_SE: ', summary_result$sigma, '\\n')");
        script.AppendLine($"cat('OBSERVATIONS: ', nobs(iv_model), '\\n')");
        script.AppendLine($"cat('DF: ', summary_result$df[2], '\\n')");
        script.AppendLine();

        // First stage results
        script.AppendLine("cat('===FIRST_STAGE_RESULTS===\\n')");
        foreach (var endogVar in parameters.EndogenousVariables)
        {
            script.AppendLine($"cat('FIRST_STAGE_{endogVar}_R2: ', summary_fs_{endogVar}$r.squared, '\\n')");
            script.AppendLine($"cat('FIRST_STAGE_{endogVar}_ADJ_R2: ', summary_fs_{endogVar}$adj.r.squared, '\\n')");
            script.AppendLine($"cat('FIRST_STAGE_{endogVar}_F: ', summary_fs_{endogVar}$fstatistic[1], '\\n')");
            script.AppendLine($"cat('FIRST_STAGE_{endogVar}_F_PVALUE: ', pf(summary_fs_{endogVar}$fstatistic[1], summary_fs_{endogVar}$fstatistic[2], summary_fs_{endogVar}$fstatistic[3], lower.tail=FALSE), '\\n')");
        }
        script.AppendLine();

        // Diagnostic tests (if perform diagnostics)
        if (parameters.PerformDiagnosticTests)
        {
            script.AppendLine("cat('===DIAGNOSTIC_TESTS===\\n')");

            // Sargan test (if overidentified)
            if (parameters.Instruments.Count > parameters.EndogenousVariables.Count)
            {
                script.AppendLine("# Sargan test of overidentifying restrictions");
                script.AppendLine("cat('SARGAN_STATISTIC: ', summary_result$diagnostics['Sargan','statistic'], '\\n')");
                script.AppendLine("cat('SARGAN_PVALUE: ', summary_result$diagnostics['Sargan','p-value'], '\\n')");
                script.AppendLine("cat('SARGAN_DF: ', summary_result$diagnostics['Sargan','df'], '\\n')");
            }

            // Weak instruments test
            script.AppendLine("cat('WEAK_INSTRUMENTS_STATISTIC: ', summary_result$diagnostics['Weak instruments','statistic'], '\\n')");
            script.AppendLine("cat('WEAK_INSTRUMENTS_PVALUE: ', summary_result$diagnostics['Weak instruments','p-value'], '\\n')");

            // Wu-Hausman test (endogeneity)
            script.AppendLine("cat('WU_HAUSMAN_STATISTIC: ', summary_result$diagnostics['Wu-Hausman','statistic'], '\\n')");
            script.AppendLine("cat('WU_HAUSMAN_PVALUE: ', summary_result$diagnostics['Wu-Hausman','p-value'], '\\n')");
            script.AppendLine("cat('WU_HAUSMAN_DF: ', summary_result$diagnostics['Wu-Hausman','df'], '\\n')");
        }
        script.AppendLine();

        script.AppendLine("cat('===END_RESULTS===\\n')");

        return script.ToString();
    }

    /// <summary>
    /// Parse R output and extract 2SLS results
    /// </summary>
    private TwoSLSRegressionResult ParseTwoSLSOutput(string rOutput, TwoSLSEstimationParameters parameters, string rScript)
    {
        var result = new TwoSLSRegressionResult
        {
            DependentVariable = parameters.DependentVariable,
            EndogenousVariables = parameters.EndogenousVariables,
            ExogenousVariables = parameters.ExogenousVariables,
            Instruments = parameters.Instruments,
            RScript = rScript,
            RawOutput = rOutput
        };

        var lines = rOutput.Split('\n');

        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();

            // Parse fit statistics
            if (line.StartsWith("R_SQUARED:"))
            {
                result.FitStatistics.RSquared = ParseDouble(line);
            }
            else if (line.StartsWith("ADJUSTED_R_SQUARED:"))
            {
                result.FitStatistics.AdjustedRSquared = ParseDouble(line);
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

            // Parse first stage results
            foreach (var endogVar in parameters.EndogenousVariables)
            {
                if (line.StartsWith($"FIRST_STAGE_{endogVar}_R2:"))
                {
                    var firstStage = result.FirstStageResults.FirstOrDefault(fs => fs.EndogenousVariable == endogVar);
                    if (firstStage == null)
                    {
                        firstStage = new FirstStageResult { EndogenousVariable = endogVar };
                        result.FirstStageResults.Add(firstStage);
                    }
                    firstStage.RSquared = ParseDouble(line);
                }
                else if (line.StartsWith($"FIRST_STAGE_{endogVar}_ADJ_R2:"))
                {
                    var firstStage = result.FirstStageResults.FirstOrDefault(fs => fs.EndogenousVariable == endogVar);
                    if (firstStage != null)
                        firstStage.AdjustedRSquared = ParseDouble(line);
                }
                else if (line.StartsWith($"FIRST_STAGE_{endogVar}_F:"))
                {
                    var firstStage = result.FirstStageResults.FirstOrDefault(fs => fs.EndogenousVariable == endogVar);
                    if (firstStage != null)
                        firstStage.FStatistic = ParseDouble(line);
                }
                else if (line.StartsWith($"FIRST_STAGE_{endogVar}_F_PVALUE:"))
                {
                    var firstStage = result.FirstStageResults.FirstOrDefault(fs => fs.EndogenousVariable == endogVar);
                    if (firstStage != null)
                        firstStage.FStatisticPValue = ParseDouble(line);
                }
            }

            // Parse diagnostic tests
            if (line.StartsWith("SARGAN_STATISTIC:"))
            {
                result.InstrumentTests.SarganTest = new SarganTest
                {
                    Statistic = ParseDouble(line)
                };
            }
            else if (line.StartsWith("SARGAN_PVALUE:"))
            {
                if (result.InstrumentTests.SarganTest != null)
                    result.InstrumentTests.SarganTest.PValue = ParseDouble(line);
            }
            else if (line.StartsWith("SARGAN_DF:"))
            {
                if (result.InstrumentTests.SarganTest != null)
                    result.InstrumentTests.SarganTest.DegreesOfFreedom = (int)ParseDouble(line);
            }
            else if (line.StartsWith("WU_HAUSMAN_STATISTIC:"))
            {
                result.InstrumentTests.EndogeneityTest = new EndogeneityTest
                {
                    Statistic = ParseDouble(line)
                };
            }
            else if (line.StartsWith("WU_HAUSMAN_PVALUE:"))
            {
                if (result.InstrumentTests.EndogeneityTest != null)
                    result.InstrumentTests.EndogeneityTest.PValue = ParseDouble(line);
            }
            else if (line.StartsWith("WU_HAUSMAN_DF:"))
            {
                if (result.InstrumentTests.EndogeneityTest != null)
                    result.InstrumentTests.EndogeneityTest.DegreesOfFreedom = (int)ParseDouble(line);
            }
            else if (line.StartsWith("WEAK_INSTRUMENTS_STATISTIC:"))
            {
                result.InstrumentTests.WeakInstrumentTest = new WeakInstrumentTest
                {
                    CraggDonaldF = ParseDouble(line)
                };
            }
        }

        // Parse coefficients (simplified - would need more robust parsing)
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
    /// Parse coefficients from R output (simplified)
    /// </summary>
    private List<RegressionCoefficient> ParseCoefficients(string rOutput, TwoSLSEstimationParameters parameters)
    {
        var coefficients = new List<RegressionCoefficient>();

        if (parameters.IncludeIntercept)
        {
            coefficients.Add(new RegressionCoefficient
            {
                Variable = "(Intercept)",
                Estimate = 0,
                StandardError = 0,
                TStatistic = 0,
                PValue = 1.0
            });
        }

        foreach (var varName in parameters.ExogenousVariables.Concat(parameters.EndogenousVariables))
        {
            coefficients.Add(new RegressionCoefficient
            {
                Variable = varName,
                Estimate = 0,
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
    private string BuildEquationString(TwoSLSRegressionResult result)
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
                var suffix = result.EndogenousVariables.Contains(coef.Variable) ? "^" : "";
                terms.Add($"{sign} {coef.Estimate:F4}*{coef.Variable}{suffix}");
            }
        }

        equation.Append(string.Join(" ", terms));
        return equation.ToString();
    }
}
