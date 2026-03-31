using System.Text;
using System.Globalization;
using Microsoft.Extensions.Logging;
using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Models.Data;
using ResearchAutomation.Agents.Models.Modeling;

namespace ResearchAutomation.Agents.Core.Agents.ModelingAgents;

/// <summary>
/// Agent for performing econometric diagnostic tests
/// Tests for heteroskedasticity, autocorrelation, normality, specification
/// Uses R for statistical tests
/// </summary>
public class DiagnosticAnalyzerAgent : BaseAgent
{
    private readonly RExecutorAgent _rExecutor;

    public override AgentType Type => AgentType.DiagnosticAnalyzer;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability>
        {
            AgentCapability.DiagnosticTests
        };

    public DiagnosticAnalyzerAgent(ILogger logger, RExecutorAgent rExecutor)
        : base(logger, "DiagnosticAnalyzer")
    {
        _rExecutor = rExecutor;
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(AgentTask task, CancellationToken cancellationToken)
    {
        return task.RequiredCapability switch
        {
            AgentCapability.DiagnosticTests => await PerformDiagnosticTestsAsync(task, cancellationToken),
            _ => AgentResult.Failure(task.TaskId, AgentId, $"Unsupported capability: {task.RequiredCapability}")
        };
    }

    /// <summary>
    /// Perform diagnostic tests on a regression model
    /// </summary>
    private async Task<AgentResult> PerformDiagnosticTestsAsync(AgentTask task, CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;
        _logger.LogInformation("Starting diagnostic tests for task {TaskId}", task.TaskId);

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

            var parameters = new DiagnosticTestsParameters
            {
                TestHeteroskedasticity = GetParameter<bool?>(task, "testHeteroskedasticity") ?? true,
                TestAutocorrelation = GetParameter<bool?>(task, "testAutocorrelation") ?? true,
                TestNormality = GetParameter<bool?>(task, "testNormality") ?? true,
                TestSpecification = GetParameter<bool?>(task, "testSpecification") ?? true,
                TestMulticollinearity = GetParameter<bool?>(task, "testMulticollinearity") ?? true,
                AutocorrelationOrder = GetParameter<int?>(task, "autocorrelationOrder") ?? 1,
                ResetPower = GetParameter<int?>(task, "resetPower") ?? 2,
                SignificanceLevel = GetParameter<double?>(task, "significanceLevel") ?? 0.05
            };

            // Validate variables exist
            var allVars = new List<string> { dependentVar };
            allVars.AddRange(independentVars);

            var missingVars = allVars.Where(v => !dataFrame.Columns.Any(c => c.Name == v)).ToList();
            if (missingVars.Any())
            {
                return AgentResult.Failure(task.TaskId, AgentId,
                    $"Variables not found in dataFrame: {string.Join(", ", missingVars)}");
            }

            // Create temporary CSV file
            var tempCsvPath = await CreateTemporaryDataFileAsync(dataFrame, allVars);

            try
            {
                // Generate R script
                var rScript = GenerateDiagnosticRScript(
                    dependentVar,
                    independentVars,
                    parameters,
                    tempCsvPath);

                _logger.LogDebug("Generated R script for diagnostic tests");

                // Execute R script
                var requiredPackages = new List<string> { "lmtest", "car", "tseries" };
                var rResult = await _rExecutor.ExecuteScriptAsync(
                    rScript,
                    timeoutMilliseconds: 120000, // 2 minutes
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
                var diagnosticResult = ParseDiagnosticOutput(rOutput, dependentVar, independentVars);

                // Generate assessment
                GenerateAssessment(diagnosticResult, parameters);

                // Create successful result
                var result = AgentResult.Success(task.TaskId, AgentId)
                    .WithData("diagnosticResult", diagnosticResult)
                    .WithData("heteroskedasticityTests", diagnosticResult.HeteroskedasticityTests)
                    .WithData("autocorrelationTests", diagnosticResult.AutocorrelationTests)
                    .WithData("normalityTests", diagnosticResult.NormalityTests)
                    .WithData("specificationTests", diagnosticResult.SpecificationTests)
                    .WithData("multicollinearityDiagnostics", diagnosticResult.MulticollinearityDiagnostics)
                    .WithData("assessment", diagnosticResult.Assessment)
                    .WithData("passesDiagnostics", diagnosticResult.Assessment.PassesDiagnostics);

                result.Metrics.CustomMetrics["severityLevel"] = diagnosticResult.Assessment.Severity;
                result.Metrics.CustomMetrics["issuesDetected"] = diagnosticResult.Assessment.IssuesDetected.Count;

                // Add warnings for detected issues
                foreach (var issue in diagnosticResult.Assessment.IssuesDetected)
                {
                    result.WithWarning(issue);
                }

                var duration = DateTime.UtcNow - startTime;
                _logger.LogInformation(
                    "Diagnostic tests completed in {Duration}ms. Severity={Severity}, Issues={Issues}",
                    duration.TotalMilliseconds,
                    diagnosticResult.Assessment.Severity,
                    diagnosticResult.Assessment.IssuesDetected.Count);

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
            _logger.LogError(ex, "Error during diagnostic tests for task {TaskId}", task.TaskId);
            return AgentResult.Failure(task.TaskId, AgentId, $"Diagnostic tests failed: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Create temporary CSV file with data for R
    /// </summary>
    private async Task<string> CreateTemporaryDataFileAsync(DataFrame dataFrame, List<string> variables)
    {
        var tempPath = Path.Combine(Path.GetTempPath(), $"diagnostic_data_{Guid.NewGuid()}.csv");

        using var writer = new StreamWriter(tempPath);
        await writer.WriteLineAsync(string.Join(",", variables));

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
    /// Generate R script for diagnostic tests
    /// </summary>
    private string GenerateDiagnosticRScript(
        string dependentVar,
        List<string> independentVars,
        DiagnosticTestsParameters parameters,
        string dataFilePath)
    {
        var script = new StringBuilder();

        // Load packages
        script.AppendLine("# Load required packages");
        script.AppendLine("library(lmtest)  # For diagnostic tests");
        script.AppendLine("library(car)     # For VIF");
        script.AppendLine("library(tseries) # For Jarque-Bera test");
        script.AppendLine();

        // Load data
        script.AppendLine("# Load data");
        script.AppendLine($"data <- read.csv('{dataFilePath.Replace("\\", "/")}', header=TRUE)");
        script.AppendLine();

        // Estimate model
        var formula = $"{dependentVar} ~ {string.Join(" + ", independentVars)}";
        script.AppendLine("# Estimate model");
        script.AppendLine($"model <- lm({formula}, data=data)");
        script.AppendLine();

        script.AppendLine("cat('===DIAGNOSTIC_RESULTS===\\n')");
        script.AppendLine();

        // Heteroskedasticity tests
        if (parameters.TestHeteroskedasticity)
        {
            script.AppendLine("# Breusch-Pagan test");
            script.AppendLine("bp_test <- bptest(model)");
            script.AppendLine("cat('BP_STATISTIC: ', bp_test$statistic, '\\n')");
            script.AppendLine("cat('BP_PVALUE: ', bp_test$p.value, '\\n')");
            script.AppendLine("cat('BP_DF: ', bp_test$parameter, '\\n')");
            script.AppendLine();

            script.AppendLine("# White test");
            script.AppendLine("white_test <- bptest(model, ~ fitted(model) + I(fitted(model)^2))");
            script.AppendLine("cat('WHITE_STATISTIC: ', white_test$statistic, '\\n')");
            script.AppendLine("cat('WHITE_PVALUE: ', white_test$p.value, '\\n')");
            script.AppendLine("cat('WHITE_DF: ', white_test$parameter, '\\n')");
            script.AppendLine();
        }

        // Autocorrelation tests
        if (parameters.TestAutocorrelation)
        {
            script.AppendLine("# Durbin-Watson test");
            script.AppendLine("dw_test <- dwtest(model)");
            script.AppendLine("cat('DW_STATISTIC: ', dw_test$statistic, '\\n')");
            script.AppendLine("cat('DW_PVALUE: ', dw_test$p.value, '\\n')");
            script.AppendLine();

            script.AppendLine("# Breusch-Godfrey test");
            script.AppendLine($"bg_test <- bgtest(model, order={parameters.AutocorrelationOrder})");
            script.AppendLine("cat('BG_STATISTIC: ', bg_test$statistic, '\\n')");
            script.AppendLine("cat('BG_PVALUE: ', bg_test$p.value, '\\n')");
            script.AppendLine($"cat('BG_ORDER: {parameters.AutocorrelationOrder}\\n')");
            script.AppendLine("cat('BG_DF: ', bg_test$parameter, '\\n')");
            script.AppendLine();
        }

        // Normality tests
        if (parameters.TestNormality)
        {
            script.AppendLine("# Jarque-Bera test");
            script.AppendLine("jb_test <- jarque.bera.test(residuals(model))");
            script.AppendLine("cat('JB_STATISTIC: ', jb_test$statistic, '\\n')");
            script.AppendLine("cat('JB_PVALUE: ', jb_test$p.value, '\\n')");
            script.AppendLine();

            script.AppendLine("# Calculate skewness and kurtosis");
            script.AppendLine("residuals_vec <- residuals(model)");
            script.AppendLine("n <- length(residuals_vec)");
            script.AppendLine("skew <- sum((residuals_vec - mean(residuals_vec))^3/sd(residuals_vec)^3) / n");
            script.AppendLine("kurt <- sum((residuals_vec - mean(residuals_vec))^4/sd(residuals_vec)^4) / n");
            script.AppendLine("cat('SKEWNESS: ', skew, '\\n')");
            script.AppendLine("cat('KURTOSIS: ', kurt, '\\n')");
            script.AppendLine();

            script.AppendLine("# Shapiro-Wilk test (if sample size allows)");
            script.AppendLine("if (n <= 5000) {");
            script.AppendLine("  sw_test <- shapiro.test(residuals(model))");
            script.AppendLine("  cat('SW_STATISTIC: ', sw_test$statistic, '\\n')");
            script.AppendLine("  cat('SW_PVALUE: ', sw_test$p.value, '\\n')");
            script.AppendLine("}");
            script.AppendLine();
        }

        // Specification test (RESET)
        if (parameters.TestSpecification)
        {
            script.AppendLine("# RESET test");
            script.AppendLine($"reset_test <- resettest(model, power={parameters.ResetPower})");
            script.AppendLine("cat('RESET_STATISTIC: ', reset_test$statistic, '\\n')");
            script.AppendLine("cat('RESET_PVALUE: ', reset_test$p.value, '\\n')");
            script.AppendLine("cat('RESET_DF_NUM: ', reset_test$parameter[1], '\\n')");
            script.AppendLine("cat('RESET_DF_DEN: ', reset_test$parameter[2], '\\n')");
            script.AppendLine();
        }

        // Multicollinearity (VIF)
        if (parameters.TestMulticollinearity && independentVars.Count > 1)
        {
            script.AppendLine("# VIF for multicollinearity");
            script.AppendLine("vif_values <- vif(model)");
            script.AppendLine("cat('===VIF_VALUES===\\n')");
            script.AppendLine("for(var in names(vif_values)) {");
            script.AppendLine("  cat('VIF_', var, ': ', vif_values[var], '\\n', sep='')");
            script.AppendLine("}");
            script.AppendLine();
        }

        // Model summary
        script.AppendLine("cat('OBSERVATIONS: ', nobs(model), '\\n')");
        script.AppendLine();

        script.AppendLine("cat('===END_RESULTS===\\n')");

        return script.ToString();
    }

    /// <summary>
    /// Parse R output and extract diagnostic test results
    /// </summary>
    private DiagnosticTestsResult ParseDiagnosticOutput(
        string rOutput,
        string dependentVar,
        List<string> independentVars)
    {
        var result = new DiagnosticTestsResult
        {
            ModelSummary = $"{dependentVar} ~ {string.Join(" + ", independentVars)}"
        };

        var lines = rOutput.Split('\n');

        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();

            // Breusch-Pagan test
            if (line.StartsWith("BP_STATISTIC:"))
            {
                result.HeteroskedasticityTests.BreuschPaganTest = new BreuschPaganTest
                {
                    Statistic = ParseDouble(line)
                };
            }
            else if (line.StartsWith("BP_PVALUE:"))
            {
                if (result.HeteroskedasticityTests.BreuschPaganTest != null)
                    result.HeteroskedasticityTests.BreuschPaganTest.PValue = ParseDouble(line);
            }
            else if (line.StartsWith("BP_DF:"))
            {
                if (result.HeteroskedasticityTests.BreuschPaganTest != null)
                    result.HeteroskedasticityTests.BreuschPaganTest.DegreesOfFreedom = (int)ParseDouble(line);
            }

            // White test
            else if (line.StartsWith("WHITE_STATISTIC:"))
            {
                result.HeteroskedasticityTests.WhiteTest = new WhiteTest
                {
                    Statistic = ParseDouble(line)
                };
            }
            else if (line.StartsWith("WHITE_PVALUE:"))
            {
                if (result.HeteroskedasticityTests.WhiteTest != null)
                    result.HeteroskedasticityTests.WhiteTest.PValue = ParseDouble(line);
            }
            else if (line.StartsWith("WHITE_DF:"))
            {
                if (result.HeteroskedasticityTests.WhiteTest != null)
                    result.HeteroskedasticityTests.WhiteTest.DegreesOfFreedom = (int)ParseDouble(line);
            }

            // Durbin-Watson test
            else if (line.StartsWith("DW_STATISTIC:"))
            {
                result.AutocorrelationTests.DurbinWatsonTest = new DurbinWatsonTest
                {
                    Statistic = ParseDouble(line)
                };
            }
            else if (line.StartsWith("DW_PVALUE:"))
            {
                if (result.AutocorrelationTests.DurbinWatsonTest != null)
                    result.AutocorrelationTests.DurbinWatsonTest.PValue = ParseDouble(line);
            }

            // Breusch-Godfrey test
            else if (line.StartsWith("BG_STATISTIC:"))
            {
                result.AutocorrelationTests.BreuschGodfreyTest = new BreuschGodfreyTest
                {
                    Statistic = ParseDouble(line)
                };
            }
            else if (line.StartsWith("BG_PVALUE:"))
            {
                if (result.AutocorrelationTests.BreuschGodfreyTest != null)
                    result.AutocorrelationTests.BreuschGodfreyTest.PValue = ParseDouble(line);
            }
            else if (line.StartsWith("BG_ORDER:"))
            {
                if (result.AutocorrelationTests.BreuschGodfreyTest != null)
                    result.AutocorrelationTests.BreuschGodfreyTest.Order = (int)ParseDouble(line);
            }
            else if (line.StartsWith("BG_DF:"))
            {
                if (result.AutocorrelationTests.BreuschGodfreyTest != null)
                    result.AutocorrelationTests.BreuschGodfreyTest.DegreesOfFreedom = (int)ParseDouble(line);
            }

            // Jarque-Bera test
            else if (line.StartsWith("JB_STATISTIC:"))
            {
                result.NormalityTests.JarqueBeraTest = new JarqueBeraTest
                {
                    Statistic = ParseDouble(line)
                };
            }
            else if (line.StartsWith("JB_PVALUE:"))
            {
                if (result.NormalityTests.JarqueBeraTest != null)
                    result.NormalityTests.JarqueBeraTest.PValue = ParseDouble(line);
            }
            else if (line.StartsWith("SKEWNESS:"))
            {
                if (result.NormalityTests.JarqueBeraTest != null)
                    result.NormalityTests.JarqueBeraTest.Skewness = ParseDouble(line);
            }
            else if (line.StartsWith("KURTOSIS:"))
            {
                if (result.NormalityTests.JarqueBeraTest != null)
                    result.NormalityTests.JarqueBeraTest.Kurtosis = ParseDouble(line);
            }

            // Shapiro-Wilk test
            else if (line.StartsWith("SW_STATISTIC:"))
            {
                result.NormalityTests.ShapiroWilkTest = new ShapiroWilkTest
                {
                    Statistic = ParseDouble(line)
                };
            }
            else if (line.StartsWith("SW_PVALUE:"))
            {
                if (result.NormalityTests.ShapiroWilkTest != null)
                    result.NormalityTests.ShapiroWilkTest.PValue = ParseDouble(line);
            }

            // RESET test
            else if (line.StartsWith("RESET_STATISTIC:"))
            {
                result.SpecificationTests.ResetTest = new ResetTest
                {
                    Statistic = ParseDouble(line)
                };
            }
            else if (line.StartsWith("RESET_PVALUE:"))
            {
                if (result.SpecificationTests.ResetTest != null)
                    result.SpecificationTests.ResetTest.PValue = ParseDouble(line);
            }
            else if (line.StartsWith("RESET_DF_NUM:"))
            {
                if (result.SpecificationTests.ResetTest != null)
                {
                    var numerator = (int)ParseDouble(line);
                    result.SpecificationTests.ResetTest.DegreesOfFreedom = (numerator, result.SpecificationTests.ResetTest.DegreesOfFreedom.Denominator);
                }
            }
            else if (line.StartsWith("RESET_DF_DEN:"))
            {
                if (result.SpecificationTests.ResetTest != null)
                {
                    var denominator = (int)ParseDouble(line);
                    result.SpecificationTests.ResetTest.DegreesOfFreedom = (result.SpecificationTests.ResetTest.DegreesOfFreedom.Numerator, denominator);
                }
            }

            // VIF values
            else if (line.StartsWith("VIF_"))
            {
                var parts = line.Split(':');
                if (parts.Length >= 2)
                {
                    var varName = parts[0].Substring(4).Trim(); // Remove "VIF_"
                    var vif = ParseDouble(line);

                    if (result.MulticollinearityDiagnostics == null)
                        result.MulticollinearityDiagnostics = new MulticollinearityDiagnostics();

                    result.MulticollinearityDiagnostics.VIFValues[varName] = vif;
                }
            }

            // Observations
            else if (line.StartsWith("OBSERVATIONS:"))
            {
                result.Observations = (int)ParseDouble(line);
            }
        }

        // Calculate VIF statistics
        if (result.MulticollinearityDiagnostics != null && result.MulticollinearityDiagnostics.VIFValues.Any())
        {
            result.MulticollinearityDiagnostics.AverageVIF = result.MulticollinearityDiagnostics.VIFValues.Values.Average();
            result.MulticollinearityDiagnostics.MaxVIF = result.MulticollinearityDiagnostics.VIFValues.Values.Max();
            result.MulticollinearityDiagnostics.ProblematicVariables = result.MulticollinearityDiagnostics.VIFValues
                .Where(kvp => kvp.Value > 10)
                .Select(kvp => kvp.Key)
                .ToList();
        }

        return result;
    }

    /// <summary>
    /// Generate overall assessment and recommendations
    /// </summary>
    private void GenerateAssessment(DiagnosticTestsResult result, DiagnosticTestsParameters parameters)
    {
        var issues = new List<string>();
        var recommendations = new List<string>();
        int severity = 0;

        // Check heteroskedasticity
        if (result.HeteroskedasticityTests.HeteroskedasticityDetected)
        {
            issues.Add("Heteroskedasticity detected");
            recommendations.Add("Use robust standard errors (HC1 or HC3)");
            severity = Math.Max(severity, 2);
        }

        // Check autocorrelation
        if (result.AutocorrelationTests.AutocorrelationDetected)
        {
            issues.Add("Autocorrelation detected");
            recommendations.Add("Consider Newey-West standard errors or ARMA errors");
            severity = Math.Max(severity, 2);
        }

        // Check normality
        if (result.NormalityTests.NormalityViolated)
        {
            issues.Add("Residuals not normally distributed");
            recommendations.Add("With large samples, inference is still valid due to CLT");
            severity = Math.Max(severity, 1);
        }

        // Check specification
        if (result.SpecificationTests.MisspecificationDetected)
        {
            issues.Add("Model specification issues detected (RESET test)");
            recommendations.Add("Consider non-linear terms, interactions, or alternative functional form");
            severity = Math.Max(severity, 3);
        }

        // Check multicollinearity
        if (result.MulticollinearityDiagnostics?.MulticollinearityDetected == true)
        {
            issues.Add($"Multicollinearity detected (Max VIF: {result.MulticollinearityDiagnostics.MaxVIF:F2})");
            recommendations.Add($"Consider removing or combining variables: {string.Join(", ", result.MulticollinearityDiagnostics.ProblematicVariables)}");
            severity = Math.Max(severity, 2);
        }

        result.Assessment.IssuesDetected = issues;
        result.Assessment.Recommendations = recommendations;
        result.Assessment.Severity = severity;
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
}
