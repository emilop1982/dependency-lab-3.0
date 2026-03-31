using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Models.Modeling;

namespace ResearchAutomation.Agents.Core.Agents.ModelingAgents;

/// <summary>
/// Agent for executing R scripts
/// This is the foundation for all econometric modeling agents
/// </summary>
public class RExecutorAgent : BaseAgent
{
    private readonly string? _rExecutablePath;
    private REnvironmentInfo? _cachedEnvironmentInfo;

    public override AgentType Type => AgentType.RExecutor;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability>
        {
            AgentCapability.ExecuteRScript
        };

    public RExecutorAgent(ILogger logger, string? rExecutablePath = null)
        : base(logger, "RExecutor")
    {
        _rExecutablePath = rExecutablePath;
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(AgentTask task, CancellationToken cancellationToken)
    {
        return task.RequiredCapability switch
        {
            AgentCapability.ExecuteRScript => await ExecuteRScriptAsync(task, cancellationToken),
            _ => AgentResult.Failure(task.TaskId, AgentId, $"Unsupported capability: {task.RequiredCapability}")
        };
    }

    /// <summary>
    /// Execute an R script and return the results
    /// </summary>
    private async Task<AgentResult> ExecuteRScriptAsync(AgentTask task, CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;
        _logger.LogInformation("Executing R script for task {TaskId}", task.TaskId);

        try
        {
            // Extract parameters
            var script = GetParameter<string>(task, "script");
            if (string.IsNullOrWhiteSpace(script))
            {
                return AgentResult.Failure(task.TaskId, AgentId, "Script parameter is required");
            }

            var parameters = new RExecutionParameters
            {
                Script = script,
                WorkingDirectory = GetParameter<string>(task, "workingDirectory"),
                TimeoutMilliseconds = GetParameter<int?>(task, "timeoutMilliseconds") ?? 60000,
                RExecutablePath = GetParameter<string>(task, "rExecutablePath") ?? _rExecutablePath,
                CaptureWarnings = GetParameter<bool?>(task, "captureWarnings") ?? true,
                ParseResults = GetParameter<bool?>(task, "parseResults") ?? true,
                Quiet = GetParameter<bool?>(task, "quiet") ?? true,
                SaveWorkspace = GetParameter<bool?>(task, "saveWorkspace") ?? false,
                RequiredPackages = GetParameter<List<string>>(task, "requiredPackages"),
                InputData = GetParameter<string>(task, "inputData")
            };

            // Validate R is available
            var rPath = await FindRExecutableAsync(parameters.RExecutablePath);
            if (string.IsNullOrEmpty(rPath))
            {
                return AgentResult.Failure(task.TaskId, AgentId,
                    "R executable not found. Please ensure R is installed and in PATH, or provide RExecutablePath parameter.");
            }

            // Execute the R script
            var result = await ExecuteRProcessAsync(rPath, parameters, cancellationToken);

            // Create result
            var agentResult = result.Success
                ? AgentResult.Success(task.TaskId, AgentId)
                : AgentResult.Failure(task.TaskId, AgentId, result.ErrorMessage ?? "R script execution failed");

            agentResult.WithData("executionResult", result)
                       .WithData("success", result.Success)
                       .WithData("output", result.StandardOutput)
                       .WithData("error", result.StandardError)
                       .WithData("exitCode", result.ExitCode)
                       .WithData("warnings", result.Warnings)
                       .WithData("parsedResults", result.ParsedResults);

            agentResult.Metrics.CustomMetrics["executionTimeMs"] = result.ExecutionTime.TotalMilliseconds;
            agentResult.Metrics.CustomMetrics["exitCode"] = result.ExitCode;

            var duration = DateTime.UtcNow - startTime;
            _logger.LogInformation("R script execution completed in {Duration}ms. Success: {Success}",
                duration.TotalMilliseconds, result.Success);

            return agentResult;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing R script for task {TaskId}", task.TaskId);
            return AgentResult.Failure(task.TaskId, AgentId, $"Exception during R execution: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Execute R process with the given script
    /// </summary>
    private async Task<RExecutionResult> ExecuteRProcessAsync(
        string rPath,
        RExecutionParameters parameters,
        CancellationToken cancellationToken)
    {
        var result = new RExecutionResult
        {
            Script = parameters.Script,
            WorkingDirectory = parameters.WorkingDirectory ?? Directory.GetCurrentDirectory()
        };

        var startTime = DateTime.UtcNow;

        try
        {
            // Create temporary file for R script
            var tempScriptPath = Path.Combine(Path.GetTempPath(), $"r_script_{Guid.NewGuid()}.R");

            // Prepare script with error handling and output capture
            var wrappedScript = PrepareRScript(parameters);
            await File.WriteAllTextAsync(tempScriptPath, wrappedScript, cancellationToken);

            try
            {
                // Configure process
                var processStartInfo = new ProcessStartInfo
                {
                    FileName = rPath,
                    Arguments = BuildRArguments(tempScriptPath, parameters),
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                    WorkingDirectory = result.WorkingDirectory
                };

                // Set environment variables if provided
                if (parameters.EnvironmentVariables != null)
                {
                    foreach (var (key, value) in parameters.EnvironmentVariables)
                    {
                        processStartInfo.Environment[key] = value;
                    }
                }

                using var process = new Process { StartInfo = processStartInfo };

                var outputBuilder = new StringBuilder();
                var errorBuilder = new StringBuilder();

                process.OutputDataReceived += (sender, e) =>
                {
                    if (e.Data != null)
                    {
                        outputBuilder.AppendLine(e.Data);
                    }
                };

                process.ErrorDataReceived += (sender, e) =>
                {
                    if (e.Data != null)
                    {
                        errorBuilder.AppendLine(e.Data);
                    }
                };

                _logger.LogDebug("Starting R process: {RPath} {Arguments}", rPath, processStartInfo.Arguments);

                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                // Wait for process to complete with timeout
                var completed = await Task.Run(() =>
                    process.WaitForExit(parameters.TimeoutMilliseconds), cancellationToken);

                if (!completed)
                {
                    _logger.LogWarning("R process timed out after {Timeout}ms", parameters.TimeoutMilliseconds);
                    try
                    {
                        process.Kill();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error killing timed out R process");
                    }

                    result.Success = false;
                    result.ErrorMessage = $"R execution timed out after {parameters.TimeoutMilliseconds}ms";
                    result.ExitCode = -1;
                    return result;
                }

                result.ExitCode = process.ExitCode;
                result.StandardOutput = outputBuilder.ToString();
                result.StandardError = errorBuilder.ToString();
                result.ExecutionTime = DateTime.UtcNow - startTime;

                // Check for success
                result.Success = result.ExitCode == 0;

                if (!result.Success)
                {
                    result.ErrorMessage = $"R process exited with code {result.ExitCode}";
                    _logger.LogWarning("R execution failed with exit code {ExitCode}. Error: {Error}",
                        result.ExitCode, result.StandardError);
                }
                else
                {
                    _logger.LogDebug("R execution successful. Output length: {Length}",
                        result.StandardOutput.Length);
                }

                // Parse warnings if requested
                if (parameters.CaptureWarnings)
                {
                    result.Warnings = ExtractWarnings(result.StandardOutput, result.StandardError);
                }

                // Parse results if requested
                if (parameters.ParseResults && result.Success)
                {
                    result.ParsedResults = ParseROutput(result.StandardOutput);
                }
            }
            finally
            {
                // Clean up temporary script file
                try
                {
                    if (File.Exists(tempScriptPath))
                    {
                        File.Delete(tempScriptPath);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to delete temporary R script file: {Path}", tempScriptPath);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception during R process execution");
            result.Success = false;
            result.ErrorMessage = $"Exception: {ex.Message}";
            result.ExitCode = -1;
            result.ExecutionTime = DateTime.UtcNow - startTime;
        }

        return result;
    }

    /// <summary>
    /// Prepare R script with error handling and output formatting
    /// </summary>
    private string PrepareRScript(RExecutionParameters parameters)
    {
        var scriptBuilder = new StringBuilder();

        // Suppress startup messages if requested
        if (parameters.Quiet)
        {
            scriptBuilder.AppendLine("options(warn=1)"); // Print warnings as they occur
        }

        // Load required packages
        if (parameters.RequiredPackages != null && parameters.RequiredPackages.Any())
        {
            scriptBuilder.AppendLine("# Load required packages");
            foreach (var package in parameters.RequiredPackages)
            {
                scriptBuilder.AppendLine($"if (!require('{package}', quietly = TRUE)) {{");
                scriptBuilder.AppendLine($"  stop('Required package not installed: {package}')");
                scriptBuilder.AppendLine("}");
            }
            scriptBuilder.AppendLine();
        }

        // Add user script
        scriptBuilder.AppendLine("# User script");
        scriptBuilder.AppendLine(parameters.Script);

        // Don't save workspace unless requested
        if (!parameters.SaveWorkspace)
        {
            scriptBuilder.AppendLine();
            scriptBuilder.AppendLine("# Clean exit");
            scriptBuilder.AppendLine("q(save='no')");
        }

        return scriptBuilder.ToString();
    }

    /// <summary>
    /// Build R command line arguments
    /// </summary>
    private string BuildRArguments(string scriptPath, RExecutionParameters parameters)
    {
        var args = new List<string>();

        if (parameters.Quiet)
        {
            args.Add("--quiet");
            args.Add("--no-save");
        }

        args.Add("--vanilla"); // Don't load .Rprofile or workspace
        args.Add($"--file=\"{scriptPath}\"");

        return string.Join(" ", args);
    }

    /// <summary>
    /// Extract warnings from R output
    /// </summary>
    private List<string> ExtractWarnings(string stdout, string stderr)
    {
        var warnings = new List<string>();

        // Pattern to match R warnings
        var warningPattern = new Regex(@"Warning.*?:\s*(.+?)(?=\n|$)", RegexOptions.Multiline);

        foreach (Match match in warningPattern.Matches(stdout))
        {
            if (match.Success && match.Groups.Count > 1)
            {
                warnings.Add(match.Groups[1].Value.Trim());
            }
        }

        foreach (Match match in warningPattern.Matches(stderr))
        {
            if (match.Success && match.Groups.Count > 1)
            {
                var warning = match.Groups[1].Value.Trim();
                if (!warnings.Contains(warning))
                {
                    warnings.Add(warning);
                }
            }
        }

        return warnings;
    }

    /// <summary>
    /// Parse numeric results from R output
    /// Format expected: KEY: value
    /// </summary>
    private Dictionary<string, object> ParseROutput(string output)
    {
        var results = new Dictionary<string, object>();

        // Pattern to match "KEY: value" format
        var resultPattern = new Regex(@"^([A-Z_][A-Z0-9_]*)\s*:\s*(.+)$", RegexOptions.Multiline);

        foreach (Match match in resultPattern.Matches(output))
        {
            if (match.Success && match.Groups.Count > 2)
            {
                var key = match.Groups[1].Value.Trim();
                var valueStr = match.Groups[2].Value.Trim();

                // Try to parse as number
                if (double.TryParse(valueStr, out var numValue))
                {
                    results[key] = numValue;
                }
                else if (bool.TryParse(valueStr, out var boolValue))
                {
                    results[key] = boolValue;
                }
                else
                {
                    results[key] = valueStr;
                }
            }
        }

        return results;
    }

    /// <summary>
    /// Find R executable path
    /// </summary>
    private async Task<string?> FindRExecutableAsync(string? providedPath)
    {
        // If path is provided, verify it exists
        if (!string.IsNullOrEmpty(providedPath))
        {
            if (File.Exists(providedPath))
            {
                return providedPath;
            }
            _logger.LogWarning("Provided R executable path does not exist: {Path}", providedPath);
        }

        // Try common locations
        var commonPaths = new[]
        {
            "R", // Assume in PATH
            "/usr/bin/R",
            "/usr/local/bin/R",
            "/opt/homebrew/bin/R",
            "/Library/Frameworks/R.framework/Resources/bin/R",
            "C:\\Program Files\\R\\R-4.3.0\\bin\\R.exe",
            "C:\\Program Files\\R\\R-4.2.0\\bin\\R.exe",
            "C:\\Program Files\\R\\R-4.1.0\\bin\\R.exe"
        };

        foreach (var path in commonPaths)
        {
            try
            {
                // Try to execute R --version
                var processStartInfo = new ProcessStartInfo
                {
                    FileName = path,
                    Arguments = "--version",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using var process = Process.Start(processStartInfo);
                if (process != null)
                {
                    await process.WaitForExitAsync();
                    if (process.ExitCode == 0)
                    {
                        _logger.LogInformation("Found R executable at: {Path}", path);
                        return path;
                    }
                }
            }
            catch
            {
                // Continue trying other paths
            }
        }

        _logger.LogError("R executable not found in common locations");
        return null;
    }

    /// <summary>
    /// Execute R script directly (public API for other agents)
    /// </summary>
    public async Task<RExecutionResult> ExecuteScriptAsync(
        string script,
        string? workingDirectory = null,
        int timeoutMilliseconds = 60000,
        List<string>? requiredPackages = null,
        CancellationToken cancellationToken = default)
    {
        var parameters = new RExecutionParameters
        {
            Script = script,
            WorkingDirectory = workingDirectory,
            TimeoutMilliseconds = timeoutMilliseconds,
            RequiredPackages = requiredPackages,
            RExecutablePath = _rExecutablePath
        };

        var rPath = await FindRExecutableAsync(parameters.RExecutablePath);
        if (string.IsNullOrEmpty(rPath))
        {
            return new RExecutionResult
            {
                Success = false,
                ErrorMessage = "R executable not found",
                ExitCode = -1
            };
        }

        return await ExecuteRProcessAsync(rPath, parameters, cancellationToken);
    }

    /// <summary>
    /// Get R environment information
    /// </summary>
    public async Task<REnvironmentInfo> GetEnvironmentInfoAsync()
    {
        if (_cachedEnvironmentInfo != null)
        {
            return _cachedEnvironmentInfo;
        }

        var info = new REnvironmentInfo();

        try
        {
            var rPath = await FindRExecutableAsync(_rExecutablePath);
            if (string.IsNullOrEmpty(rPath))
            {
                info.IsAvailable = false;
                return info;
            }

            info.IsAvailable = true;

            // Get R version
            var versionScript = "cat(R.version.string)";
            var parameters = new RExecutionParameters
            {
                Script = versionScript,
                Quiet = true,
                ParseResults = false
            };

            var result = await ExecuteRProcessAsync(rPath, parameters, CancellationToken.None);
            if (result.Success)
            {
                info.RVersion = result.StandardOutput.Trim();
            }

            // Get platform
            var platformScript = "cat(R.version$platform)";
            parameters.Script = platformScript;
            result = await ExecuteRProcessAsync(rPath, parameters, CancellationToken.None);
            if (result.Success)
            {
                info.Platform = result.StandardOutput.Trim();
            }

            // Cache the info
            _cachedEnvironmentInfo = info;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting R environment info");
            info.IsAvailable = false;
        }

        return info;
    }
}
