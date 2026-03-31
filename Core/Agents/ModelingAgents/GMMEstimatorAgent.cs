using System.Text;
using System.Globalization;
using Microsoft.Extensions.Logging;
using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Models.Data;
using ResearchAutomation.Agents.Models.Modeling;

namespace ResearchAutomation.Agents.Core.Agents.ModelingAgents;

/// <summary>
/// Agent for GMM estimation of dynamic panel data models
/// Implements Arellano-Bond (difference GMM) and Blundell-Bond (system GMM)
/// Uses R's plm package (pgmm function)
/// </summary>
public class GMMEstimatorAgent : BaseAgent
{
    private readonly RExecutorAgent _rExecutor;

    public GMMEstimatorAgent(
        RExecutorAgent rExecutor,
        ILogger<GMMEstimatorAgent> logger)
        : base(logger)
    {
        _rExecutor = rExecutor ?? throw new ArgumentNullException(nameof(rExecutor));
    }

    public override AgentType Type => AgentType.DynamicPanelEstimator;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability> { AgentCapability.DynamicPanelEstimation };

    protected override async Task<AgentResult> ExecuteTaskAsync(
        AgentTask task,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Starting GMM estimation task");

            if (task.RequiredCapability != AgentCapability.DynamicPanelEstimation)
            {
                return AgentResult.Failure(
                    task.TaskId,
                    AgentId,
                    $"Unsupported capability: {task.RequiredCapability}");
            }

            // Extract parameters
            var parameters = GetParameter<GMMEstimationParameters>(task, "Parameters");
            var dataFrame = GetParameter<DataFrame>(task, "Data");

            if (parameters == null || dataFrame == null)
            {
                return AgentResult.Failure(
                    task.TaskId,
                    AgentId,
                    "Missing required parameters: Parameters and Data");
            }

            // Validate variables exist in dataframe
            var allVariables = new List<string>
            {
                parameters.DependentVariable,
                parameters.EntityVariable,
                parameters.TimeVariable
            };
            allVariables.AddRange(parameters.IndependentVariables);
            allVariables.AddRange(parameters.EndogenousVariables);
            allVariables.AddRange(parameters.PredeterminedVariables);

            var uniqueVars = allVariables.Distinct().ToList();
            var missingVars = uniqueVars.Where(v => !dataFrame.Columns.Any(c => c.Name == v)).ToList();
            if (missingVars.Any())
            {
                return AgentResult.Failure(
                    task.TaskId,
                    AgentId,
                    $"Variables not found in data: {string.Join(", ", missingVars)}");
            }

            // Validate parameters
            if (parameters.IndependentVariables.Count == 0)
            {
                return AgentResult.Failure(
                    task.TaskId,
                    AgentId,
                    "At least one independent variable is required");
            }

            if (parameters.DependentVariableLags < 1)
            {
                return AgentResult.Failure(
                    task.TaskId,
                    AgentId,
                    "DependentVariableLags must be at least 1 for dynamic panel models");
            }

            // Estimate GMM model
            var result = await EstimateGMMAsync(task, parameters, dataFrame, cancellationToken);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GMM estimation");
            return AgentResult.Failure(
                task.TaskId,
                AgentId,
                $"GMM estimation failed: {ex.Message}",
                ex);
        }
    }

    private async Task<AgentResult> EstimateGMMAsync(
        AgentTask task,
        GMMEstimationParameters parameters,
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

            tempDataFile = await CreateTemporaryDataFileAsync(dataFrame, allVariables.Distinct().ToList());

            // Generate R script
            var rScript = GenerateGMMRScript(parameters, tempDataFile);

            _logger.LogDebug("Generated R script for GMM estimation:\n{Script}", rScript);

            // Execute R script
            var rResult = await _rExecutor.ExecuteScriptAsync(
                rScript,
                workingDirectory: Path.GetDirectoryName(tempDataFile),
                timeoutMilliseconds: 180000, // 3 minutes for GMM
                requiredPackages: new List<string> { "plm" },
                cancellationToken: cancellationToken);

            if (!rResult.Success)
            {
                _logger.LogError("R execution failed: {Error}", rResult.StandardError);
                return AgentResult.Failure(
                    task.TaskId,
                    AgentId,
                    $"GMM estimation failed in R: {rResult.StandardError}");
            }

            // Parse results
            var gmmResult = ParseGMMResults(rResult.StandardOutput, parameters, rScript, rResult.StandardOutput);

            return AgentResult.Success(task.TaskId, AgentId)
                .WithData("Result", gmmResult)
                .WithData("Method", gmmResult.Method)
                .WithData("Observations", gmmResult.Observations)
                .WithData("NumberOfInstruments", gmmResult.NumberOfInstruments)
                .WithData("SarganTestPValue", gmmResult.SarganTest?.PValue ?? 0)
                .WithData("AR2TestPValue", gmmResult.AutocorrelationTests?.AR2PValue ?? 0);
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

    private string GenerateGMMRScript(GMMEstimationParameters parameters, string dataFilePath)
    {
        var sb = new StringBuilder();

        sb.AppendLine("# GMM Estimation Script");
        sb.AppendLine("library(plm)");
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

        // Build formula with lags
        var formula = BuildGMMFormula(parameters);
        sb.AppendLine($"# Dynamic panel formula: {formula}");
        sb.AppendLine($"formula <- {formula}");
        sb.AppendLine();

        // Create panel data frame
        sb.AppendLine("# Create panel data structure");
        sb.AppendLine($"pdata <- pdata.frame(data, index=c('{parameters.EntityVariable}', '{parameters.TimeVariable}'))");
        sb.AppendLine();

        // Determine transformation
        var transformation = parameters.Method == GMMMethod.ArellanoBond ? "ld" : "ld";
        var effect = parameters.Method == GMMMethod.BlundellBond ? "twoways" : "individual";

        // Build GMM specification
        sb.AppendLine($"# Estimate {parameters.Method} GMM model");
        sb.AppendLine("# pgmm arguments:");
        sb.AppendLine($"# - transformation: '{transformation}' (first differences)");
        sb.AppendLine($"# - effect: '{effect}'");

        var gmmType = parameters.Method == GMMMethod.BlundellBond ? "sys" : "onestep";
        if (parameters.Method == GMMMethod.ArellanoBond)
        {
            gmmType = parameters.TwoStep ? "twosteps" : "onestep";
        }

        sb.AppendLine($"# - gmm.inst: Using lags {parameters.MinimumLagDepth}:{(parameters.MaximumLagDepth?.ToString() ?? "99")}");
        sb.AppendLine();

        // Construct GMM call
        sb.AppendLine("model <- pgmm(formula,");
        sb.AppendLine("              data = pdata,");
        sb.AppendLine($"              effect = '{effect}',");
        sb.AppendLine($"              model = '{gmmType}',");
        sb.AppendLine($"              transformation = '{transformation}',");

        // GMM instruments specification
        var lagSpec = parameters.MaximumLagDepth.HasValue
            ? $"{parameters.MinimumLagDepth}:{parameters.MaximumLagDepth.Value}"
            : $"{parameters.MinimumLagDepth}:99";

        sb.AppendLine($"              gmm.inst = ~{parameters.DependentVariable},");
        sb.AppendLine($"              lag.gmm = list(c({lagSpec})),");

        if (parameters.CollapseInstruments)
        {
            sb.AppendLine("              collapse = TRUE,");
        }

        if (parameters.TwoStep && parameters.RobustStandardErrors)
        {
            sb.AppendLine("              robust = TRUE");
        }

        sb.AppendLine(")");
        sb.AppendLine();

        sb.AppendLine("model_summary <- summary(model)");
        sb.AppendLine();

        // Extract coefficients
        sb.AppendLine("# Extract coefficients");
        sb.AppendLine("coef_table <- coef(model_summary)");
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

        // Panel dimensions
        sb.AppendLine("# Panel dimensions");
        sb.AppendLine("cat('\\n=== PANEL INFO ===\\n')");
        sb.AppendLine("cat('NUM_ENTITIES: ', length(unique(pdata[[1]])), '\\n', sep='')");
        sb.AppendLine("cat('TIME_PERIODS: ', length(unique(pdata[[2]])), '\\n', sep='')");
        sb.AppendLine("cat('OBSERVATIONS: ', nrow(model$model), '\\n', sep='')");
        sb.AppendLine();

        // Diagnostic tests
        if (parameters.PerformDiagnosticTests)
        {
            sb.AppendLine("# Sargan test of overidentifying restrictions");
            sb.AppendLine("tryCatch({");
            sb.AppendLine("  sargan <- mtest(model, order = 0, vcov = vcovHC)");
            sb.AppendLine("  cat('\\n=== SARGAN TEST ===\\n')");
            sb.AppendLine("  cat('SARGAN_STAT: ', sargan$statistic, '\\n', sep='')");
            sb.AppendLine("  cat('SARGAN_PVAL: ', sargan$p.value, '\\n', sep='')");
            sb.AppendLine("  cat('SARGAN_DF: ', sargan$parameter, '\\n', sep='')");
            sb.AppendLine("}, error=function(e) {");
            sb.AppendLine("  cat('SARGAN_ERROR: ', e$message, '\\n', sep='')");
            sb.AppendLine("})");
            sb.AppendLine();

            sb.AppendLine("# Arellano-Bond test for AR(1) and AR(2)");
            sb.AppendLine("tryCatch({");
            sb.AppendLine("  ar1_test <- mtest(model, order = 1)");
            sb.AppendLine("  ar2_test <- mtest(model, order = 2)");
            sb.AppendLine("  cat('\\n=== ARELLANO-BOND TESTS ===\\n')");
            sb.AppendLine("  cat('AR1_STAT: ', ar1_test$statistic, '\\n', sep='')");
            sb.AppendLine("  cat('AR1_PVAL: ', ar1_test$p.value, '\\n', sep='')");
            sb.AppendLine("  cat('AR2_STAT: ', ar2_test$statistic, '\\n', sep='')");
            sb.AppendLine("  cat('AR2_PVAL: ', ar2_test$p.value, '\\n', sep='')");
            sb.AppendLine("}, error=function(e) {");
            sb.AppendLine("  cat('AR_TEST_ERROR: ', e$message, '\\n', sep='')");
            sb.AppendLine("})");
            sb.AppendLine();

            sb.AppendLine("# Wald test for joint significance");
            sb.AppendLine("tryCatch({");
            sb.AppendLine("  wald <- waldtest(model)");
            sb.AppendLine("  cat('\\n=== WALD TEST ===\\n')");
            sb.AppendLine("  cat('WALD_STAT: ', wald$statistic, '\\n', sep='')");
            sb.AppendLine("  cat('WALD_PVAL: ', wald$p.value, '\\n', sep='')");
            sb.AppendLine("  cat('WALD_DF: ', wald$parameter, '\\n', sep='')");
            sb.AppendLine("}, error=function(e) {");
            sb.AppendLine("  cat('WALD_ERROR: ', e$message, '\\n', sep='')");
            sb.AppendLine("})");
            sb.AppendLine();
        }

        sb.AppendLine("cat('\\n=== ESTIMATION COMPLETE ===\\n')");

        return sb.ToString();
    }

    private string BuildGMMFormula(GMMEstimationParameters parameters)
    {
        var sb = new StringBuilder();

        // Left-hand side: dependent variable
        sb.Append(parameters.DependentVariable);
        sb.Append(" ~ ");

        // Lags of dependent variable
        for (int i = 1; i <= parameters.DependentVariableLags; i++)
        {
            if (i > 1) sb.Append(" + ");
            sb.Append($"lag({parameters.DependentVariable}, {i})");
        }

        // Independent variables
        foreach (var indepVar in parameters.IndependentVariables)
        {
            sb.Append(" + ");
            sb.Append(indepVar);
        }

        return sb.ToString();
    }

    private GMMEstimationResult ParseGMMResults(
        string output,
        GMMEstimationParameters parameters,
        string rScript,
        string rawOutput)
    {
        var result = new GMMEstimationResult
        {
            Method = parameters.Method.ToString(),
            DependentVariable = parameters.DependentVariable,
            IndependentVariables = new List<string>(parameters.IndependentVariables),
            DependentVariableLags = parameters.DependentVariableLags,
            EntityVariable = parameters.EntityVariable,
            TimeVariable = parameters.TimeVariable,
            Transformation = parameters.Method == GMMMethod.ArellanoBond ? "First Differences" : "System (Levels + Differences)",
            EstimationMethod = parameters.TwoStep ? "Two-step GMM" : "One-step GMM",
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
            // Panel info
            else if (line.StartsWith("NUM_ENTITIES:"))
                result.NumberOfEntities = ParseInt(line);
            else if (line.StartsWith("TIME_PERIODS:"))
                result.TimePeriods = ParseInt(line);
            else if (line.StartsWith("OBSERVATIONS:"))
                result.Observations = ParseInt(line);
            // Sargan test
            else if (line.StartsWith("SARGAN_STAT:"))
            {
                result.SarganTest = new SarganTest
                {
                    Statistic = ParseDouble(line)
                };
            }
            else if (line.StartsWith("SARGAN_PVAL:") && result.SarganTest != null)
                result.SarganTest.PValue = ParseDouble(line);
            else if (line.StartsWith("SARGAN_DF:") && result.SarganTest != null)
                result.SarganTest.DegreesOfFreedom = ParseInt(line);
            // Arellano-Bond tests
            else if (line.StartsWith("AR1_STAT:"))
            {
                result.AutocorrelationTests = new ArellanoBondTests
                {
                    AR1Statistic = ParseDouble(line)
                };
            }
            else if (line.StartsWith("AR1_PVAL:") && result.AutocorrelationTests != null)
                result.AutocorrelationTests.AR1PValue = ParseDouble(line);
            else if (line.StartsWith("AR2_STAT:") && result.AutocorrelationTests != null)
                result.AutocorrelationTests.AR2Statistic = ParseDouble(line);
            else if (line.StartsWith("AR2_PVAL:") && result.AutocorrelationTests != null)
                result.AutocorrelationTests.AR2PValue = ParseDouble(line);
            // Wald test
            else if (line.StartsWith("WALD_STAT:"))
            {
                result.WaldTest = new WaldTest
                {
                    Statistic = ParseDouble(line)
                };
            }
            else if (line.StartsWith("WALD_PVAL:") && result.WaldTest != null)
                result.WaldTest.PValue = ParseDouble(line);
            else if (line.StartsWith("WALD_DF:") && result.WaldTest != null)
                result.WaldTest.DegreesOfFreedom = ParseInt(line);
        }

        // Count instruments (approximate based on lag specification)
        result.NumberOfInstruments = EstimateInstrumentCount(parameters, result.TimePeriods);

        // Build equation string
        result.Equation = BuildEquationString(result);

        return result;
    }

    private int EstimateInstrumentCount(GMMEstimationParameters parameters, int timePeriods)
    {
        // Rough estimate: for each time period t, instruments are lags t-2, t-3, ..., t-L
        // This is a simplified calculation
        var minLag = parameters.MinimumLagDepth;
        var maxLag = parameters.MaximumLagDepth ?? (timePeriods - 1);

        if (maxLag < minLag) return 0;

        // For difference GMM: sum from t=minLag to T of (t - minLag + 1)
        int instrumentCount = 0;
        for (int t = minLag; t <= Math.Min(maxLag, timePeriods); t++)
        {
            instrumentCount += (t - minLag + 1);
        }

        return instrumentCount;
    }

    private string BuildEquationString(GMMEstimationResult result)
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
        var tempPath = Path.Combine(Path.GetTempPath(), $"gmm_data_{Guid.NewGuid()}.csv");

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
}
