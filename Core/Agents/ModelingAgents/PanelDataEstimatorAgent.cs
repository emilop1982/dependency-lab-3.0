using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Models;
using ResearchAutomation.Agents.Models.Data;
using ResearchAutomation.Agents.Models.Modeling;
using System.Globalization;
using System.Text;
using Microsoft.Extensions.Logging;

namespace ResearchAutomation.Agents.Core.Agents.ModelingAgents;

/// <summary>
/// Agent for panel data estimation (Fixed Effects, Random Effects, etc.)
/// Uses R's plm package for econometric analysis of panel/longitudinal data
/// </summary>
public class PanelDataEstimatorAgent : BaseAgent
{
    private readonly RExecutorAgent _rExecutor;

    public PanelDataEstimatorAgent(
        RExecutorAgent rExecutor,
        ILogger<PanelDataEstimatorAgent> logger)
        : base(logger)
    {
        _rExecutor = rExecutor ?? throw new ArgumentNullException(nameof(rExecutor));
    }

    public override AgentType Type => AgentType.PanelDataEstimator;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability> { AgentCapability.PanelDataEstimation };

    protected override async Task<AgentResult> ExecuteTaskAsync(
        AgentTask task,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Starting panel data estimation task");

            if (task.RequiredCapability != AgentCapability.PanelDataEstimation)
            {
                return AgentResult.Failure(
                    task.TaskId,
                    AgentId,
                    $"Unsupported capability: {task.RequiredCapability}");
            }

            // Extract parameters
            var parameters = GetParameter<PanelDataEstimationParameters>(task, "Parameters");
            var dataFrame = GetParameter<DataFrame>(task, "Data");

            if (parameters == null || dataFrame == null)
            {
                return AgentResult.Failure(
                    task.TaskId,
                    AgentId,
                    "Missing required parameters: Parameters and Data");
            }

            // Validate variables exist in dataframe
            var allVariables = new List<string> {
                parameters.DependentVariable,
                parameters.EntityVariable,
                parameters.TimeVariable
            };
            allVariables.AddRange(parameters.IndependentVariables);

            var missingVars = allVariables.Where(v => !dataFrame.Columns.Any(c => c.Name == v)).ToList();
            if (missingVars.Any())
            {
                return AgentResult.Failure(
                    task.TaskId,
                    AgentId,
                    $"Variables not found in data: {string.Join(", ", missingVars)}");
            }

            // Validate we have enough variables
            if (parameters.IndependentVariables.Count == 0)
            {
                return AgentResult.Failure(
                    task.TaskId,
                    AgentId,
                    "At least one independent variable is required");
            }

            // Estimate panel data model
            var result = await EstimatePanelDataAsync(task, parameters, dataFrame, cancellationToken);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in panel data estimation");
            return AgentResult.Failure(
                task.TaskId,
                AgentId,
                $"Panel data estimation failed: {ex.Message}",
                ex);
        }
    }

    private async Task<AgentResult> EstimatePanelDataAsync(
        AgentTask task,
        PanelDataEstimationParameters parameters,
        DataFrame dataFrame,
        CancellationToken cancellationToken)
    {
        string? tempDataFile = null;

        try
        {
            // Create temporary data file
            var allVariables = new List<string>
            {
                parameters.DependentVariable,
                parameters.EntityVariable,
                parameters.TimeVariable
            };
            allVariables.AddRange(parameters.IndependentVariables);

            tempDataFile = await CreateTemporaryDataFileAsync(dataFrame, allVariables);

            // Generate R script
            var rScript = GeneratePanelRScript(parameters, tempDataFile);

            _logger.LogDebug("Generated R script for panel data estimation:\n{Script}", rScript);

            // Execute R script
            var rResult = await _rExecutor.ExecuteScriptAsync(
                rScript,
                workingDirectory: Path.GetDirectoryName(tempDataFile),
                timeoutMilliseconds: 120000, // 2 minutes for complex panel models
                requiredPackages: new List<string> { "plm", "lmtest", "car" },
                cancellationToken: cancellationToken);

            if (!rResult.Success)
            {
                _logger.LogError("R execution failed: {Error}", rResult.StandardError);
                return AgentResult.Failure(
                    task.TaskId,
                    AgentId,
                    $"Panel data estimation failed in R: {rResult.StandardError}");
            }

            // Parse results
            var panelResult = ParsePanelResults(rResult.StandardOutput, parameters, rScript, rResult.StandardOutput);

            return AgentResult.Success(task.TaskId, AgentId)
                .WithData("Result", panelResult)
                .WithData("Method", panelResult.Method)
                .WithData("RSquared", panelResult.PanelStatistics.OverallRSquared)
                .WithData("Observations", panelResult.Observations)
                .WithData("NumberOfEntities", panelResult.NumberOfEntities)
                .WithData("TimePeriods", panelResult.TimePeriods)
                .WithData("IsBalanced", panelResult.IsBalanced);
        }
        finally
        {
            // Clean up temporary file
            if (tempDataFile != null && File.Exists(tempDataFile))
            {
                try
                {
                    File.Delete(tempDataFile);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to delete temporary data file: {File}", tempDataFile);
                }
            }
        }
    }

    private string GeneratePanelRScript(PanelDataEstimationParameters parameters, string dataFilePath)
    {
        var sb = new StringBuilder();

        sb.AppendLine("# Panel Data Estimation Script");
        sb.AppendLine("library(plm)");
        sb.AppendLine("library(lmtest)");
        sb.AppendLine("library(car)");
        sb.AppendLine();

        // Load data
        sb.AppendLine("# Load data");
        sb.AppendLine($"data <- read.csv('{dataFilePath.Replace("\\", "/")}', stringsAsFactors=FALSE)");
        sb.AppendLine();

        // Apply sample filter if specified
        if (!string.IsNullOrWhiteSpace(parameters.SampleFilter))
        {
            sb.AppendLine("# Apply sample filter");
            sb.AppendLine($"data <- subset(data, {parameters.SampleFilter})");
            sb.AppendLine();
        }

        // Build formula
        var formula = BuildFormula(parameters);
        sb.AppendLine($"# Formula: {formula}");
        sb.AppendLine($"formula <- {formula}");
        sb.AppendLine();

        // Create panel data frame
        sb.AppendLine("# Create panel data structure");
        sb.AppendLine($"pdata <- pdata.frame(data, index=c('{parameters.EntityVariable}', '{parameters.TimeVariable}'))");
        sb.AppendLine();

        // Determine model type
        var modelType = parameters.Method switch
        {
            PanelEstimationMethod.FixedEffects => "within",
            PanelEstimationMethod.RandomEffects => "random",
            PanelEstimationMethod.Between => "between",
            PanelEstimationMethod.Pooled => "pooling",
            PanelEstimationMethod.FirstDifferences => "fd",
            _ => "within"
        };

        // Estimate main model
        sb.AppendLine($"# Estimate {parameters.Method} model");
        sb.AppendLine($"model <- plm(formula, data=pdata, model='{modelType}', effect='{parameters.EffectType}')");
        sb.AppendLine("model_summary <- summary(model)");
        sb.AppendLine();

        // Extract coefficients
        sb.AppendLine("# Extract coefficients");
        sb.AppendLine("coef_table <- coef(summary(model))");
        sb.AppendLine("cat('\\n=== COEFFICIENTS ===\\n')");
        sb.AppendLine("for (i in 1:nrow(coef_table)) {");
        sb.AppendLine("  var_name <- rownames(coef_table)[i]");
        sb.AppendLine("  cat('COEF_', i, '_VAR: ', var_name, '\\n', sep='')");
        sb.AppendLine("  cat('COEF_', i, '_EST: ', coef_table[i, 1], '\\n', sep='')");
        sb.AppendLine("  cat('COEF_', i, '_SE: ', coef_table[i, 2], '\\n', sep='')");
        sb.AppendLine("  cat('COEF_', i, '_TSTAT: ', coef_table[i, 3], '\\n', sep='')");
        sb.AppendLine("  cat('COEF_', i, '_PVAL: ', coef_table[i, 4], '\\n', sep='')");
        sb.AppendLine("}");
        sb.AppendLine();

        // Panel statistics
        sb.AppendLine("# Panel statistics");
        sb.AppendLine("cat('\\n=== PANEL STATISTICS ===\\n')");
        sb.AppendLine("cat('NUM_ENTITIES: ', pdim(model)$nT$n, '\\n', sep='')");
        sb.AppendLine("cat('TIME_PERIODS: ', pdim(model)$nT$T, '\\n', sep='')");
        sb.AppendLine("cat('OBSERVATIONS: ', pdim(model)$nT$N, '\\n', sep='')");
        sb.AppendLine("cat('IS_BALANCED: ', pdim(model)$balanced, '\\n', sep='')");
        sb.AppendLine();

        // R-squared values
        sb.AppendLine("# R-squared values");
        sb.AppendLine("rsq <- r.squared(model)");
        sb.AppendLine("cat('RSQUARED_OVERALL: ', rsq['rsq'], '\\n', sep='')");

        // For FE and RE, get within/between R²
        if (modelType == "within" || modelType == "random")
        {
            sb.AppendLine("within_rsq <- r.squared(model, model='within')");
            sb.AppendLine("between_rsq <- r.squared(model, model='between')");
            sb.AppendLine("cat('RSQUARED_WITHIN: ', within_rsq['rsq'], '\\n', sep='')");
            sb.AppendLine("cat('RSQUARED_BETWEEN: ', between_rsq['rsq'], '\\n', sep='')");
        }
        sb.AppendLine();

        // For Random Effects, extract theta and rho
        if (modelType == "random")
        {
            sb.AppendLine("# Random effects parameters");
            sb.AppendLine("ercomp <- ercomp(model)");
            sb.AppendLine("cat('THETA: ', ercomp$theta, '\\n', sep='')");
            sb.AppendLine("cat('RHO: ', ercomp$rho, '\\n', sep='')");
            sb.AppendLine();
        }

        // Hausman test (if comparing FE vs RE)
        if (parameters.PerformHausmanTest &&
            (parameters.Method == PanelEstimationMethod.FixedEffects ||
             parameters.Method == PanelEstimationMethod.RandomEffects))
        {
            sb.AppendLine("# Hausman test (FE vs RE)");
            sb.AppendLine("tryCatch({");
            sb.AppendLine("  fe_model <- plm(formula, data=pdata, model='within', effect='{parameters.EffectType}')");
            sb.AppendLine("  re_model <- plm(formula, data=pdata, model='random', effect='{parameters.EffectType}')");
            sb.AppendLine("  hausman_test <- phtest(fe_model, re_model)");
            sb.AppendLine("  cat('\\n=== HAUSMAN TEST ===\\n')");
            sb.AppendLine("  cat('HAUSMAN_STAT: ', hausman_test$statistic, '\\n', sep='')");
            sb.AppendLine("  cat('HAUSMAN_PVAL: ', hausman_test$p.value, '\\n', sep='')");
            sb.AppendLine("  cat('HAUSMAN_DF: ', hausman_test$parameter, '\\n', sep='')");
            sb.AppendLine("}, error=function(e) {");
            sb.AppendLine("  cat('HAUSMAN_ERROR: ', e$message, '\\n', sep='')");
            sb.AppendLine("})");
            sb.AppendLine();
        }

        // Test for fixed effects vs pooled OLS
        if (parameters.TestFixedEffects &&
            (parameters.Method == PanelEstimationMethod.FixedEffects ||
             parameters.Method == PanelEstimationMethod.Pooled))
        {
            sb.AppendLine("# F-test for fixed effects vs pooled OLS");
            sb.AppendLine("tryCatch({");
            sb.AppendLine("  pooled_model <- plm(formula, data=pdata, model='pooling')");
            sb.AppendLine("  fe_model <- plm(formula, data=pdata, model='within', effect='{parameters.EffectType}')");
            sb.AppendLine("  fe_test <- pFtest(fe_model, pooled_model)");
            sb.AppendLine("  cat('\\n=== FIXED EFFECTS TEST ===\\n')");
            sb.AppendLine("  cat('FE_TEST_STAT: ', fe_test$statistic, '\\n', sep='')");
            sb.AppendLine("  cat('FE_TEST_PVAL: ', fe_test$p.value, '\\n', sep='')");
            sb.AppendLine("  cat('FE_TEST_DF1: ', fe_test$parameter[1], '\\n', sep='')");
            sb.AppendLine("  cat('FE_TEST_DF2: ', fe_test$parameter[2], '\\n', sep='')");
            sb.AppendLine("}, error=function(e) {");
            sb.AppendLine("  cat('FE_TEST_ERROR: ', e$message, '\\n', sep='')");
            sb.AppendLine("})");
            sb.AppendLine();
        }

        // Residual statistics
        sb.AppendLine("# Residual statistics");
        sb.AppendLine("residuals <- residuals(model)");
        sb.AppendLine("cat('\\n=== RESIDUALS ===\\n')");
        sb.AppendLine("cat('RESIDUAL_MIN: ', min(residuals), '\\n', sep='')");
        sb.AppendLine("cat('RESIDUAL_MAX: ', max(residuals), '\\n', sep='')");
        sb.AppendLine("cat('RESIDUAL_MEAN: ', mean(residuals), '\\n', sep='')");
        sb.AppendLine("cat('RESIDUAL_SD: ', sd(residuals), '\\n', sep='')");
        sb.AppendLine();

        sb.AppendLine("cat('\\n=== ESTIMATION COMPLETE ===\\n')");

        return sb.ToString();
    }

    private string BuildFormula(PanelDataEstimationParameters parameters)
    {
        var independentVars = string.Join(" + ", parameters.IndependentVariables);

        if (!parameters.IncludeIntercept)
        {
            independentVars = "-1 + " + independentVars;
        }

        return $"{parameters.DependentVariable} ~ {independentVars}";
    }

    private PanelDataEstimationResult ParsePanelResults(
        string output,
        PanelDataEstimationParameters parameters,
        string rScript,
        string rawOutput)
    {
        var result = new PanelDataEstimationResult
        {
            Method = parameters.Method.ToString(),
            DependentVariable = parameters.DependentVariable,
            IndependentVariables = new List<string>(parameters.IndependentVariables),
            EntityVariable = parameters.EntityVariable,
            TimeVariable = parameters.TimeVariable,
            RScript = rScript,
            RawOutput = rawOutput
        };

        var lines = output.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        // Parse coefficients
        var coefficientCount = 0;
        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();

            if (line.StartsWith("COEF_") && line.Contains("_VAR:"))
            {
                coefficientCount++;
                var coef = new RegressionCoefficient();

                // Extract variable name
                var varLine = line;
                coef.Variable = varLine.Split(':')[1].Trim();

                // Look ahead for other coefficient properties
                for (int j = i + 1; j < Math.Min(i + 5, lines.Length); j++)
                {
                    var propLine = lines[j].Trim();
                    if (propLine.StartsWith($"COEF_{coefficientCount}_EST:"))
                        coef.Estimate = ParseDouble(propLine);
                    else if (propLine.StartsWith($"COEF_{coefficientCount}_SE:"))
                        coef.StandardError = ParseDouble(propLine);
                    else if (propLine.StartsWith($"COEF_{coefficientCount}_TSTAT:"))
                        coef.TStatistic = ParseDouble(propLine);
                    else if (propLine.StartsWith($"COEF_{coefficientCount}_PVAL:"))
                        coef.PValue = ParseDouble(propLine);
                }

                result.Coefficients.Add(coef);
            }
            // Panel statistics
            else if (line.StartsWith("NUM_ENTITIES:"))
                result.NumberOfEntities = ParseInt(line);
            else if (line.StartsWith("TIME_PERIODS:"))
                result.TimePeriods = ParseInt(line);
            else if (line.StartsWith("OBSERVATIONS:"))
                result.Observations = ParseInt(line);
            else if (line.StartsWith("IS_BALANCED:"))
                result.IsBalanced = ParseBool(line);
            // R-squared values
            else if (line.StartsWith("RSQUARED_OVERALL:"))
                result.PanelStatistics.OverallRSquared = ParseDouble(line);
            else if (line.StartsWith("RSQUARED_WITHIN:"))
                result.PanelStatistics.WithinRSquared = ParseDouble(line);
            else if (line.StartsWith("RSQUARED_BETWEEN:"))
                result.PanelStatistics.BetweenRSquared = ParseDouble(line);
            // Random effects parameters
            else if (line.StartsWith("THETA:"))
                result.PanelStatistics.Theta = ParseDouble(line);
            else if (line.StartsWith("RHO:"))
                result.PanelStatistics.Rho = ParseDouble(line);
            // Hausman test
            else if (line.StartsWith("HAUSMAN_STAT:"))
            {
                result.HausmanTest = new HausmanTest
                {
                    Statistic = ParseDouble(line)
                };
            }
            else if (line.StartsWith("HAUSMAN_PVAL:") && result.HausmanTest != null)
                result.HausmanTest.PValue = ParseDouble(line);
            else if (line.StartsWith("HAUSMAN_DF:") && result.HausmanTest != null)
                result.HausmanTest.DegreesOfFreedom = ParseInt(line);
            // Fixed effects test
            else if (line.StartsWith("FE_TEST_STAT:"))
            {
                result.FixedEffectsTest = new FixedEffectsTest
                {
                    Statistic = ParseDouble(line)
                };
            }
            else if (line.StartsWith("FE_TEST_PVAL:") && result.FixedEffectsTest != null)
                result.FixedEffectsTest.PValue = ParseDouble(line);
            else if (line.StartsWith("FE_TEST_DF1:") && result.FixedEffectsTest != null)
            {
                var df1 = ParseInt(line);
                var df2 = result.FixedEffectsTest.DegreesOfFreedom.Denominator;
                result.FixedEffectsTest.DegreesOfFreedom = (df1, df2);
            }
            else if (line.StartsWith("FE_TEST_DF2:") && result.FixedEffectsTest != null)
            {
                var df1 = result.FixedEffectsTest.DegreesOfFreedom.Numerator;
                var df2 = ParseInt(line);
                result.FixedEffectsTest.DegreesOfFreedom = (df1, df2);
            }
        }

        // Build equation string
        result.Equation = BuildEquationString(result);

        return result;
    }

    private string BuildEquationString(PanelDataEstimationResult result)
    {
        var sb = new StringBuilder();
        sb.Append($"{result.DependentVariable} = ");

        for (int i = 0; i < result.Coefficients.Count; i++)
        {
            var coef = result.Coefficients[i];
            if (i > 0 && coef.Estimate >= 0)
                sb.Append(" + ");
            else if (i > 0)
                sb.Append(" ");

            if (coef.Variable == "(Intercept)")
                sb.Append($"{coef.Estimate:F4}");
            else
                sb.Append($"{coef.Estimate:F4}*{coef.Variable}");
        }

        return sb.ToString();
    }

    private async Task<string> CreateTemporaryDataFileAsync(DataFrame dataFrame, List<string> variables)
    {
        var tempPath = Path.Combine(Path.GetTempPath(), $"panel_data_{Guid.NewGuid()}.csv");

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

        _logger.LogDebug("Created temporary data file: {File} with {Rows} rows and {Cols} columns",
            tempPath, dataFrame.Rows.Count, variables.Count);

        return tempPath;
    }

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

    private int ParseInt(string line)
    {
        var parts = line.Split(':');
        if (parts.Length >= 2)
        {
            var valueStr = parts[1].Trim();
            if (int.TryParse(valueStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var value))
            {
                return value;
            }
        }
        return 0;
    }

    private bool ParseBool(string line)
    {
        var parts = line.Split(':');
        if (parts.Length >= 2)
        {
            var valueStr = parts[1].Trim().ToLower();
            return valueStr == "true" || valueStr == "1";
        }
        return false;
    }
}
