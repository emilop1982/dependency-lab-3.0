namespace ResearchAutomation.Agents.Models.Modeling;

/// <summary>
/// Result of R script execution
/// </summary>
public class RExecutionResult
{
    /// <summary>
    /// Whether the R script executed successfully
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Standard output from R
    /// </summary>
    public string StandardOutput { get; set; } = string.Empty;

    /// <summary>
    /// Standard error from R
    /// </summary>
    public string StandardError { get; set; } = string.Empty;

    /// <summary>
    /// Exit code from R process
    /// </summary>
    public int ExitCode { get; set; }

    /// <summary>
    /// Time taken to execute the script
    /// </summary>
    public TimeSpan ExecutionTime { get; set; }

    /// <summary>
    /// Error message if execution failed
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Warnings from R (if any)
    /// </summary>
    public List<string> Warnings { get; set; } = new();

    /// <summary>
    /// Parsed results (key-value pairs extracted from output)
    /// </summary>
    public Dictionary<string, object> ParsedResults { get; set; } = new();

    /// <summary>
    /// Working directory used for execution
    /// </summary>
    public string WorkingDirectory { get; set; } = string.Empty;

    /// <summary>
    /// R script that was executed
    /// </summary>
    public string Script { get; set; } = string.Empty;
}

/// <summary>
/// Parameters for R script execution
/// </summary>
public class RExecutionParameters
{
    /// <summary>
    /// R script to execute
    /// </summary>
    public string Script { get; set; } = string.Empty;

    /// <summary>
    /// Working directory for R execution
    /// </summary>
    public string? WorkingDirectory { get; set; }

    /// <summary>
    /// Timeout in milliseconds (default: 60 seconds)
    /// </summary>
    public int TimeoutMilliseconds { get; set; } = 60000;

    /// <summary>
    /// Path to R executable (if not in PATH)
    /// </summary>
    public string? RExecutablePath { get; set; }

    /// <summary>
    /// Environment variables to set
    /// </summary>
    public Dictionary<string, string>? EnvironmentVariables { get; set; }

    /// <summary>
    /// Input data to pass to R script (as temporary file)
    /// </summary>
    public string? InputData { get; set; }

    /// <summary>
    /// Whether to capture warnings from R
    /// </summary>
    public bool CaptureWarnings { get; set; } = true;

    /// <summary>
    /// Whether to parse numeric results from output
    /// </summary>
    public bool ParseResults { get; set; } = true;

    /// <summary>
    /// Additional R libraries to load
    /// </summary>
    public List<string>? RequiredPackages { get; set; }

    /// <summary>
    /// Whether to suppress R startup messages
    /// </summary>
    public bool Quiet { get; set; } = true;

    /// <summary>
    /// Whether to save workspace on exit
    /// </summary>
    public bool SaveWorkspace { get; set; } = false;
}

/// <summary>
/// R package information
/// </summary>
public class RPackageInfo
{
    public string Name { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public bool IsInstalled { get; set; }
    public bool IsLoaded { get; set; }
}

/// <summary>
/// R environment information
/// </summary>
public class REnvironmentInfo
{
    /// <summary>
    /// R version string
    /// </summary>
    public string RVersion { get; set; } = string.Empty;

    /// <summary>
    /// Platform information
    /// </summary>
    public string Platform { get; set; } = string.Empty;

    /// <summary>
    /// Installed packages
    /// </summary>
    public List<RPackageInfo> InstalledPackages { get; set; } = new();

    /// <summary>
    /// R_HOME path
    /// </summary>
    public string RHome { get; set; } = string.Empty;

    /// <summary>
    /// Library paths
    /// </summary>
    public List<string> LibraryPaths { get; set; } = new();

    /// <summary>
    /// Whether R is available
    /// </summary>
    public bool IsAvailable { get; set; }
}
