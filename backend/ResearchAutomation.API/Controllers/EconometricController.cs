using Microsoft.AspNetCore.Mvc;
using ResearchAutomation.API.Models.DTOs.Common;
using ResearchAutomation.API.Models.DTOs.Econometric;
using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Core.Agents.ModelingAgents;
using ResearchAutomation.Agents.Core.Agents.DataAgents;

namespace ResearchAutomation.API.Controllers;

/// <summary>
/// Controller for econometric analysis operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EconometricController : ControllerBase
{
    private readonly OLSEstimatorAgent _olsEstimator;
    private readonly PanelDataEstimatorAgent _panelEstimator;
    private readonly DataLoaderAgent _dataLoader;
    private readonly ILogger<EconometricController> _logger;
    private readonly string _defaultDataPath;

    public EconometricController(
        OLSEstimatorAgent olsEstimator,
        PanelDataEstimatorAgent panelEstimator,
        DataLoaderAgent dataLoader,
        ILogger<EconometricController> logger,
        IConfiguration configuration)
    {
        _olsEstimator = olsEstimator;
        _panelEstimator = panelEstimator;
        _dataLoader = dataLoader;
        _logger = logger;
        _defaultDataPath = configuration["DataSources:Primary"]
            ?? Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "data", "processed", "MACRODATABASE_V10", "MACRODATABASE_V10_with_SRO.csv");
    }

    /// <summary>
    /// Estimate an OLS regression model
    /// </summary>
    /// <param name="request">OLS estimation parameters</param>
    /// <returns>Model estimation results</returns>
    /// <response code="200">Model estimated successfully</response>
    /// <response code="400">Invalid request parameters</response>
    /// <response code="500">Internal server error</response>
    [HttpPost("ols")]
    [ProducesResponseType(typeof(ModelResultResponse), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    [ProducesResponseType(typeof(ErrorResponse), 500)]
    public async Task<ActionResult<ModelResultResponse>> EstimateOLS(
        [FromBody] OLSEstimationRequest request)
    {
        try
        {
            _logger.LogInformation("Estimating OLS model: {DependentVar} ~ {IndependentVars}",
                request.DependentVariable, string.Join(" + ", request.IndependentVariables));

            // Use default data path if not provided
            var dataFilePath = string.IsNullOrEmpty(request.DataFilePath)
                ? _defaultDataPath
                : request.DataFilePath;

            // Validate data file exists
            if (!System.IO.File.Exists(dataFilePath))
            {
                return BadRequest(new ErrorResponse(
                    "FileNotFound",
                    $"Data file not found: {dataFilePath}",
                    "Please provide a valid path to a CSV file"));
            }

            // Update request with resolved path
            request.DataFilePath = dataFilePath;

            // Create output directory if specified
            if (!string.IsNullOrEmpty(request.OutputDirectory) && !Directory.Exists(request.OutputDirectory))
            {
                Directory.CreateDirectory(request.OutputDirectory);
            }

            var modelId = Guid.NewGuid().ToString();
            var startTime = DateTime.UtcNow;

            // Load data using DataLoaderAgent
            _logger.LogInformation("Loading data from {Path}", dataFilePath);

            // Build list of required variables
            var requiredVars = new List<string> { request.DependentVariable };
            requiredVars.AddRange(request.IndependentVariables);

            var loadTask = new AgentTask($"load-{modelId}", AgentCapability.LoadCSV)
                .WithParameter("filePath", dataFilePath)
                .WithParameter("countries", request.Countries)
                .WithParameter("startYear", request.StartYear)
                .WithParameter("endYear", request.EndYear)
                .WithParameter("variables", requiredVars)
                .WithParameter("countryColumn", "iso3")
                .WithParameter("yearColumn", "year");

            var loadResult = await _dataLoader.ExecuteAsync(loadTask);

            if (!loadResult.IsSuccess)
            {
                _logger.LogError("Data loading failed: {Error}", loadResult.Error?.Message);
                return StatusCode(500, new ErrorResponse(
                    "DataLoadFailed",
                    "Failed to load data file",
                    loadResult.Error?.Message));
            }

            var dataFrame = loadResult.GetData<ResearchAutomation.Agents.Models.Data.DataFrame>("dataFrame");
            if (dataFrame == null)
            {
                return StatusCode(500, new ErrorResponse(
                    "DataLoadFailed",
                    "Failed to load data into DataFrame",
                    "DataFrame is null after loading"));
            }

            _logger.LogInformation("Loaded {Rows} rows, {Cols} columns", dataFrame.RowCount, dataFrame.ColumnCount);

            // Create OLS estimation task with DataFrame
            var task = new AgentTask($"ols-{modelId}", AgentCapability.OLSEstimation)
                .WithParameter("dataFrame", dataFrame)
                .WithParameter("dependentVariable", request.DependentVariable)
                .WithParameter("independentVariables", request.IndependentVariables)
                .WithParameter("includeIntercept", request.IncludeIntercept)
                .WithParameter("robustStandardErrors", request.RobustStandardErrors)
                .WithParameter("confidenceLevel", request.ConfidenceLevel)
                .WithParameter("outputDirectory", request.OutputDirectory ?? "");

            var result = await _olsEstimator.ExecuteAsync(task);

            if (!result.IsSuccess)
            {
                _logger.LogError("OLS estimation failed: {Error}", result.Error?.Message);
                return StatusCode(500, new ErrorResponse(
                    "EstimationFailed",
                    "Failed to estimate OLS model",
                    result.Error?.Message));
            }

            var duration = DateTime.UtcNow - startTime;

            // Extract results
            var response = new ModelResultResponse
            {
                ModelId = modelId,
                ModelName = request.ModelName ?? $"OLS-{DateTime.UtcNow:yyyyMMdd-HHmmss}",
                ModelType = "OLS",
                DependentVariable = request.DependentVariable,
                IndependentVariables = request.IndependentVariables,
                Observations = result.GetData<int>("observations"),
                RSquared = result.GetData<double>("rSquared"),
                AdjustedRSquared = result.GetData<double>("adjustedRSquared"),
                FStatistic = result.GetData<double>("fStatistic"),
                FStatisticPValue = result.GetData<double>("fStatisticPValue"),
                LogLikelihood = result.Data.ContainsKey("logLikelihood") ? result.GetData<double>("logLikelihood") : null,
                AIC = result.Data.ContainsKey("aic") ? result.GetData<double>("aic") : null,
                BIC = result.Data.ContainsKey("bic") ? result.GetData<double>("bic") : null,
                Coefficients = result.GetData<CoefficientEstimate[]>("coefficients") ?? Array.Empty<CoefficientEstimate>(),
                Duration = duration,
                Message = $"Successfully estimated OLS model with R² = {result.GetData<double>("rSquared"):F4}"
            };

            // Add diagnostics if available
            if (result.Data.ContainsKey("diagnostics"))
            {
                response.Diagnostics = result.GetData<ModelDiagnostics>("diagnostics");
            }

            // Add file paths if available
            if (result.Data.ContainsKey("summaryPath"))
            {
                response.Files.SummaryPath = result.GetData<string>("summaryPath");
            }
            if (result.Data.ContainsKey("residualsPath"))
            {
                response.Files.ResidualsPath = result.GetData<string>("residualsPath");
            }
            if (result.Data.ContainsKey("predictionsPath"))
            {
                response.Files.PredictionsPath = result.GetData<string>("predictionsPath");
            }

            _logger.LogInformation("OLS model {ModelId} estimated successfully: R² = {RSquared:F4}",
                modelId, response.RSquared);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error estimating OLS model");
            return StatusCode(500, new ErrorResponse(
                "InternalError",
                "An unexpected error occurred while estimating the model",
                ex.Message));
        }
    }

    /// <summary>
    /// Estimate OLS regression directly without R dependency (simple implementation)
    /// </summary>
    /// <param name="request">OLS estimation parameters</param>
    /// <returns>Model estimation results</returns>
    /// <response code="200">Model estimated successfully</response>
    /// <response code="400">Invalid request parameters</response>
    /// <response code="500">Internal server error</response>
    [HttpPost("ols-direct")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    [ProducesResponseType(typeof(ErrorResponse), 500)]
    public async Task<ActionResult<object>> EstimateOLSDirect(
        [FromBody] OLSEstimationRequest request)
    {
        try
        {
            _logger.LogInformation("Direct OLS estimation: {DependentVar} ~ {IndependentVars}",
                request.DependentVariable, string.Join(" + ", request.IndependentVariables));

            // Use default data path
            var dataFilePath = string.IsNullOrEmpty(request.DataFilePath)
                ? _defaultDataPath.Replace("V4_con_EWN", "V5_FULL")
                : request.DataFilePath;

            if (!System.IO.File.Exists(dataFilePath))
            {
                return BadRequest(new ErrorResponse(
                    "FileNotFound",
                    $"Data file not found: {dataFilePath}"));
            }

            // Read CSV data
            var lines = await System.IO.File.ReadAllLinesAsync(dataFilePath);
            if (lines.Length < 2)
            {
                return BadRequest(new ErrorResponse("EmptyData", "Data file is empty"));
            }

            var headers = lines[0].Split(',').Select(h => h.Trim()).ToList();

            // Find column indices (case-insensitive for iso3 and year)
            var depIdx = headers.IndexOf(request.DependentVariable);
            var indIdxs = request.IndependentVariables.Select(v => headers.IndexOf(v)).ToArray();
            var iso3Idx = headers.FindIndex(h => h.Equals("iso3", StringComparison.OrdinalIgnoreCase) || h.Equals("ISO3", StringComparison.OrdinalIgnoreCase));
            var yearIdx = headers.FindIndex(h => h.Equals("year", StringComparison.OrdinalIgnoreCase) || h.Equals("Year", StringComparison.OrdinalIgnoreCase));

            if (depIdx == -1)
            {
                return BadRequest(new ErrorResponse("VariableNotFound",
                    $"Dependent variable '{request.DependentVariable}' not found"));
            }

            foreach (var (varName, idx) in request.IndependentVariables.Zip(indIdxs))
            {
                if (idx == -1)
                {
                    return BadRequest(new ErrorResponse("VariableNotFound",
                        $"Independent variable '{varName}' not found"));
                }
            }

            // Collect data with filters
            var yList = new List<double>();
            var xLists = request.IndependentVariables.Select(_ => new List<double>()).ToArray();
            var countriesUsed = new HashSet<string>();

            for (int i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Split(',');
                if (parts.Length <= Math.Max(depIdx, indIdxs.Max())) continue;

                // Filter by country if specified
                if (request.Countries != null && request.Countries.Count > 0 && iso3Idx >= 0)
                {
                    var iso3 = parts[iso3Idx].Trim();
                    if (!request.Countries.Contains(iso3)) continue;
                    countriesUsed.Add(iso3);
                }

                // Filter by year if specified
                if (yearIdx >= 0 && int.TryParse(parts[yearIdx], out int year))
                {
                    if (year < request.StartYear || year > request.EndYear) continue;
                }

                // Parse values
                if (!double.TryParse(parts[depIdx], System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double y)) continue;

                bool validRow = true;
                var xValues = new double[request.IndependentVariables.Length];
                for (int j = 0; j < indIdxs.Length; j++)
                {
                    if (!double.TryParse(parts[indIdxs[j]], System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out xValues[j]))
                    {
                        validRow = false;
                        break;
                    }
                }

                if (!validRow) continue;

                yList.Add(y);
                for (int j = 0; j < xValues.Length; j++)
                {
                    xLists[j].Add(xValues[j]);
                }
            }

            if (yList.Count < request.IndependentVariables.Length + 2)
            {
                return BadRequest(new ErrorResponse("InsufficientData",
                    $"Not enough observations: {yList.Count}"));
            }

            // Apply transformations if specified
            if (request.Transformation != "none")
            {
                var transformedY = ApplyTransformation(yList, request.Transformation);
                var transformedXs = xLists.Select(x => ApplyTransformation(x, request.Transformation)).ToArray();

                // Ensure all arrays have same length after transformation
                var minLen = Math.Min(transformedY.Count, transformedXs.Min(x => x.Count));
                yList = transformedY.Take(minLen).ToList();
                for (int j = 0; j < xLists.Length; j++)
                {
                    xLists[j] = transformedXs[j].Take(minLen).ToList();
                }
            }

            int n = yList.Count;
            int k = request.IndependentVariables.Length + (request.IncludeIntercept ? 1 : 0);

            // Build X matrix (with intercept if specified)
            var X = new double[n, k];
            for (int i = 0; i < n; i++)
            {
                int col = 0;
                if (request.IncludeIntercept)
                {
                    X[i, col++] = 1.0; // Intercept
                }
                for (int j = 0; j < request.IndependentVariables.Length; j++)
                {
                    X[i, col++] = xLists[j][i];
                }
            }

            var Y = yList.ToArray();

            // OLS: beta = (X'X)^-1 * X'Y
            var XtX = new double[k, k];
            var XtY = new double[k];

            // Calculate X'X
            for (int i = 0; i < k; i++)
            {
                for (int j = 0; j < k; j++)
                {
                    double sum = 0;
                    for (int t = 0; t < n; t++)
                    {
                        sum += X[t, i] * X[t, j];
                    }
                    XtX[i, j] = sum;
                }
            }

            // Calculate X'Y
            for (int i = 0; i < k; i++)
            {
                double sum = 0;
                for (int t = 0; t < n; t++)
                {
                    sum += X[t, i] * Y[t];
                }
                XtY[i] = sum;
            }

            // Invert X'X using Gaussian elimination
            var XtXInv = InvertMatrix(XtX, k);
            if (XtXInv == null)
            {
                return BadRequest(new ErrorResponse("SingularMatrix",
                    "Cannot estimate model: X'X matrix is singular"));
            }

            // Calculate beta = (X'X)^-1 * X'Y
            var beta = new double[k];
            for (int i = 0; i < k; i++)
            {
                double sum = 0;
                for (int j = 0; j < k; j++)
                {
                    sum += XtXInv[i, j] * XtY[j];
                }
                beta[i] = sum;
            }

            // Calculate fitted values and residuals
            var fitted = new double[n];
            var residuals = new double[n];
            double SSR = 0; // Sum of squared residuals
            double meanY = Y.Average();
            double SST = 0; // Total sum of squares

            for (int i = 0; i < n; i++)
            {
                double yHat = 0;
                for (int j = 0; j < k; j++)
                {
                    yHat += X[i, j] * beta[j];
                }
                fitted[i] = yHat;
                residuals[i] = Y[i] - yHat;
                SSR += residuals[i] * residuals[i];
                SST += (Y[i] - meanY) * (Y[i] - meanY);
            }

            // R-squared
            double rSquared = 1 - (SSR / SST);
            double adjRSquared = 1 - ((1 - rSquared) * (n - 1) / (n - k));

            // Standard errors
            double s2 = SSR / (n - k); // Variance of residuals
            var se = new double[k];
            for (int i = 0; i < k; i++)
            {
                se[i] = Math.Sqrt(s2 * XtXInv[i, i]);
            }

            // t-statistics and p-values
            var tStats = new double[k];
            var pValues = new double[k];
            int df = n - k;

            for (int i = 0; i < k; i++)
            {
                tStats[i] = beta[i] / se[i];
                pValues[i] = 2 * (1 - StudentTCDF(Math.Abs(tStats[i]), df));
            }

            // F-statistic
            double SSM = SST - SSR; // Model sum of squares
            double MSM = SSM / (k - 1);
            double MSE = SSR / (n - k);
            double fStatistic = MSM / MSE;
            double fPValue = 1 - FisherCDF(fStatistic, k - 1, n - k);

            // Build coefficients
            var coefficients = new List<object>();
            int betaIdx = 0;

            if (request.IncludeIntercept)
            {
                coefficients.Add(new
                {
                    variable = "Intercept",
                    estimate = beta[betaIdx],
                    standardError = se[betaIdx],
                    tStatistic = tStats[betaIdx],
                    pValue = pValues[betaIdx]
                });
                betaIdx++;
            }

            for (int j = 0; j < request.IndependentVariables.Length; j++)
            {
                var varName = request.IndependentVariables[j];
                if (request.Transformation != "none")
                {
                    varName = GetTransformationLabel(request.Transformation) + varName;
                }
                coefficients.Add(new
                {
                    variable = varName,
                    estimate = beta[betaIdx],
                    standardError = se[betaIdx],
                    tStatistic = tStats[betaIdx],
                    pValue = pValues[betaIdx]
                });
                betaIdx++;
            }

            var response = new
            {
                success = true,
                data = new
                {
                    modelType = "OLS",
                    transformation = request.Transformation,
                    dependentVariable = request.Transformation != "none"
                        ? GetTransformationLabel(request.Transformation) + request.DependentVariable
                        : request.DependentVariable,
                    independentVariables = request.IndependentVariables.Select(v =>
                        request.Transformation != "none" ? GetTransformationLabel(request.Transformation) + v : v).ToArray(),
                    observations = n,
                    goodnessOfFit = new
                    {
                        rSquared = rSquared,
                        adjustedRSquared = adjRSquared,
                        fStatistic = fStatistic,
                        fStatisticPValue = fPValue,
                        residualStdError = Math.Sqrt(s2)
                    },
                    coefficients = coefficients,
                    fittedValues = fitted.ToArray(), // All fitted values for scatter plot
                    actualValues = Y.ToArray(), // All actual values for scatter plot
                    countriesUsed = countriesUsed.ToList(),
                    yearRange = new { start = request.StartYear, end = request.EndYear }
                }
            };

            _logger.LogInformation("Direct OLS completed: R²={R2:F4}, n={N}", rSquared, n);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in direct OLS estimation");
            return StatusCode(500, new ErrorResponse(
                "InternalError",
                "An unexpected error occurred",
                ex.Message));
        }
    }

    /// <summary>
    /// Fixed Effects (Within) panel regression - real data implementation
    /// </summary>
    [HttpPost("fixed-effects")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    public async Task<ActionResult<object>> EstimateFixedEffects([FromBody] OLSEstimationRequest request)
    {
        try
        {
            _logger.LogInformation("Fixed Effects estimation: {DependentVar} ~ {IndependentVars}",
                request.DependentVariable, string.Join(" + ", request.IndependentVariables));

            var dataFilePath = string.IsNullOrEmpty(request.DataFilePath)
                ? _defaultDataPath.Replace("V4_con_EWN", "V5_FULL")
                : request.DataFilePath;

            if (!System.IO.File.Exists(dataFilePath))
            {
                return BadRequest(new ErrorResponse("FileNotFound", $"Data file not found: {dataFilePath}"));
            }

            var lines = await System.IO.File.ReadAllLinesAsync(dataFilePath);
            if (lines.Length < 2)
            {
                return BadRequest(new ErrorResponse("EmptyData", "Data file is empty"));
            }

            var headers = lines[0].Split(',').Select(h => h.Trim()).ToList();
            var depIdx = headers.IndexOf(request.DependentVariable);
            var indIdxs = request.IndependentVariables.Select(v => headers.IndexOf(v)).ToArray();
            var iso3Idx = headers.FindIndex(h => h.Equals("iso3", StringComparison.OrdinalIgnoreCase));
            var yearIdx = headers.FindIndex(h => h.Equals("year", StringComparison.OrdinalIgnoreCase));

            if (depIdx == -1)
                return BadRequest(new ErrorResponse("VariableNotFound", $"Dependent variable '{request.DependentVariable}' not found"));

            foreach (var (varName, idx) in request.IndependentVariables.Zip(indIdxs))
            {
                if (idx == -1)
                    return BadRequest(new ErrorResponse("VariableNotFound", $"Independent variable '{varName}' not found"));
            }

            // Collect panel data with entity (country) identifiers
            var panelData = new List<(string entity, int year, double y, double[] x)>();

            for (int i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Split(',');
                if (parts.Length <= Math.Max(depIdx, indIdxs.Max())) continue;

                string entity = "";
                int year = 0;

                if (iso3Idx >= 0) entity = parts[iso3Idx].Trim();
                if (yearIdx >= 0) int.TryParse(parts[yearIdx], out year);

                // Filter by country
                if (request.Countries != null && request.Countries.Count > 0)
                {
                    if (!request.Countries.Contains(entity)) continue;
                }

                // Filter by year
                if (year < request.StartYear || year > request.EndYear) continue;

                // Parse values
                if (!double.TryParse(parts[depIdx], System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double y)) continue;

                var xValues = new double[request.IndependentVariables.Length];
                bool validRow = true;
                for (int j = 0; j < indIdxs.Length; j++)
                {
                    if (!double.TryParse(parts[indIdxs[j]], System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out xValues[j]))
                    {
                        validRow = false;
                        break;
                    }
                }

                if (!validRow) continue;
                panelData.Add((entity, year, y, xValues));
            }

            if (panelData.Count < request.IndependentVariables.Length + 2)
            {
                return BadRequest(new ErrorResponse("InsufficientData", $"Not enough observations: {panelData.Count}"));
            }

            // Apply transformations per entity if specified
            if (request.Transformation != "none")
            {
                var transformedData = new List<(string entity, int year, double y, double[] x)>();
                var entities_temp = panelData.Select(p => p.entity).Distinct().ToList();

                foreach (var entity in entities_temp)
                {
                    var entityObs = panelData.Where(p => p.entity == entity).OrderBy(p => p.year).ToList();

                    if (request.Transformation == "log")
                    {
                        foreach (var obs in entityObs)
                        {
                            if (obs.y > 0 && obs.x.All(v => v > 0))
                            {
                                transformedData.Add((obs.entity, obs.year, Math.Log(obs.y),
                                    obs.x.Select(v => Math.Log(v)).ToArray()));
                            }
                        }
                    }
                    else if (request.Transformation == "growth")
                    {
                        for (int i = 1; i < entityObs.Count; i++)
                        {
                            var prev = entityObs[i - 1];
                            var curr = entityObs[i];
                            if (prev.y != 0)
                            {
                                var yGrowth = ((curr.y - prev.y) / prev.y) * 100;
                                var xGrowth = new double[curr.x.Length];
                                bool valid = true;
                                for (int j = 0; j < curr.x.Length; j++)
                                {
                                    if (prev.x[j] != 0)
                                        xGrowth[j] = ((curr.x[j] - prev.x[j]) / prev.x[j]) * 100;
                                    else
                                        valid = false;
                                }
                                if (valid)
                                    transformedData.Add((curr.entity, curr.year, yGrowth, xGrowth));
                            }
                        }
                    }
                    else if (request.Transformation == "ma3" && entityObs.Count >= 3)
                    {
                        for (int i = 2; i < entityObs.Count; i++)
                        {
                            var yMa = (entityObs[i].y + entityObs[i - 1].y + entityObs[i - 2].y) / 3;
                            var xMa = new double[entityObs[i].x.Length];
                            for (int j = 0; j < xMa.Length; j++)
                            {
                                xMa[j] = (entityObs[i].x[j] + entityObs[i - 1].x[j] + entityObs[i - 2].x[j]) / 3;
                            }
                            transformedData.Add((entityObs[i].entity, entityObs[i].year, yMa, xMa));
                        }
                    }
                    else if (request.Transformation == "ma5" && entityObs.Count >= 5)
                    {
                        for (int i = 4; i < entityObs.Count; i++)
                        {
                            var yMa = (entityObs[i].y + entityObs[i - 1].y + entityObs[i - 2].y + entityObs[i - 3].y + entityObs[i - 4].y) / 5;
                            var xMa = new double[entityObs[i].x.Length];
                            for (int j = 0; j < xMa.Length; j++)
                            {
                                xMa[j] = (entityObs[i].x[j] + entityObs[i - 1].x[j] + entityObs[i - 2].x[j] + entityObs[i - 3].x[j] + entityObs[i - 4].x[j]) / 5;
                            }
                            transformedData.Add((entityObs[i].entity, entityObs[i].year, yMa, xMa));
                        }
                    }
                }
                panelData = transformedData;
            }

            if (panelData.Count < request.IndependentVariables.Length + 2)
            {
                return BadRequest(new ErrorResponse("InsufficientData", $"Not enough observations after transformation: {panelData.Count}"));
            }

            // Group by entity for within transformation
            var entities = panelData.Select(p => p.entity).Distinct().ToList();
            var entityMeans = new Dictionary<string, (double yMean, double[] xMeans)>();

            foreach (var entity in entities)
            {
                var entityData = panelData.Where(p => p.entity == entity).ToList();
                var yMean = entityData.Average(p => p.y);
                var xMeans = new double[request.IndependentVariables.Length];
                for (int j = 0; j < xMeans.Length; j++)
                {
                    xMeans[j] = entityData.Average(p => p.x[j]);
                }
                entityMeans[entity] = (yMean, xMeans);
            }

            // Apply within transformation (demean by entity)
            var yDemeaned = new List<double>();
            var xDemeaned = request.IndependentVariables.Select(_ => new List<double>()).ToArray();

            foreach (var obs in panelData)
            {
                var means = entityMeans[obs.entity];
                yDemeaned.Add(obs.y - means.yMean);
                for (int j = 0; j < obs.x.Length; j++)
                {
                    xDemeaned[j].Add(obs.x[j] - means.xMeans[j]);
                }
            }

            // OLS on demeaned data (no intercept for within estimator)
            int n = yDemeaned.Count;
            int k = request.IndependentVariables.Length;
            int numEntities = entities.Count;

            var X = new double[n, k];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < k; j++)
                {
                    X[i, j] = xDemeaned[j][i];
                }
            }

            var Y = yDemeaned.ToArray();

            // OLS: beta = (X'X)^-1 * X'Y
            var XtX = new double[k, k];
            var XtY = new double[k];

            for (int i = 0; i < k; i++)
            {
                for (int j = 0; j < k; j++)
                {
                    double sum = 0;
                    for (int t = 0; t < n; t++)
                        sum += X[t, i] * X[t, j];
                    XtX[i, j] = sum;
                }
                double sumY = 0;
                for (int t = 0; t < n; t++)
                    sumY += X[t, i] * Y[t];
                XtY[i] = sumY;
            }

            var XtXInv = InvertMatrix(XtX, k);
            var beta = new double[k];
            for (int i = 0; i < k; i++)
            {
                double sum = 0;
                for (int j = 0; j < k; j++)
                    sum += XtXInv[i, j] * XtY[j];
                beta[i] = sum;
            }

            // Calculate fitted values and residuals
            var fitted = new double[n];
            var residuals = new double[n];
            double SSR = 0, SST = 0;
            double yMeanTotal = Y.Average();

            for (int i = 0; i < n; i++)
            {
                double yhat = 0;
                for (int j = 0; j < k; j++)
                    yhat += X[i, j] * beta[j];
                fitted[i] = yhat;
                residuals[i] = Y[i] - yhat;
                SSR += residuals[i] * residuals[i];
                SST += (Y[i] - yMeanTotal) * (Y[i] - yMeanTotal);
            }

            // R-squared (within)
            double rSquaredWithin = 1 - (SSR / SST);

            // Degrees of freedom: n - k - (numEntities - 1)
            int df = n - k - (numEntities - 1);
            double s2 = SSR / df;

            // Standard errors
            var se = new double[k];
            for (int i = 0; i < k; i++)
            {
                se[i] = Math.Sqrt(s2 * XtXInv[i, i]);
            }

            // t-statistics and p-values
            var tStats = new double[k];
            var pValues = new double[k];
            for (int i = 0; i < k; i++)
            {
                tStats[i] = beta[i] / se[i];
                pValues[i] = 2 * (1 - StudentTCDF(Math.Abs(tStats[i]), df));
            }

            // F-statistic
            double SSM = SST - SSR;
            double MSM = SSM / k;
            double MSE = SSR / df;
            double fStatistic = MSM / MSE;
            double fPValue = 1 - FisherCDF(fStatistic, k, df);

            // Calculate entity fixed effects (alpha_i)
            var fixedEffects = new Dictionary<string, double>();
            foreach (var entity in entities)
            {
                var means = entityMeans[entity];
                double alphaI = means.yMean;
                for (int j = 0; j < k; j++)
                {
                    alphaI -= beta[j] * means.xMeans[j];
                }
                fixedEffects[entity] = alphaI;
            }

            // Build coefficients
            var coefficients = new List<object>();
            for (int j = 0; j < request.IndependentVariables.Length; j++)
            {
                coefficients.Add(new
                {
                    variable = request.IndependentVariables[j],
                    estimate = beta[j],
                    standardError = se[j],
                    tStatistic = tStats[j],
                    pValue = pValues[j]
                });
            }

            // Calculate actual fitted values (not demeaned)
            var actualFitted = new List<double>();
            var actualY = new List<double>();
            for (int i = 0; i < panelData.Count; i++)
            {
                var obs = panelData[i];
                double yhat = fixedEffects[obs.entity];
                for (int j = 0; j < k; j++)
                {
                    yhat += beta[j] * obs.x[j];
                }
                actualFitted.Add(yhat);
                actualY.Add(obs.y);
            }

            var response = new
            {
                success = true,
                data = new
                {
                    modelType = "Fixed Effects (Within)",
                    transformation = request.Transformation,
                    dependentVariable = request.DependentVariable,
                    independentVariables = request.IndependentVariables,
                    observations = n,
                    numberOfEntities = numEntities,
                    numberOfPeriods = panelData.Select(p => p.year).Distinct().Count(),
                    goodnessOfFit = new
                    {
                        rSquaredWithin = rSquaredWithin,
                        fStatistic = fStatistic,
                        fStatisticPValue = fPValue,
                        residualStdError = Math.Sqrt(s2),
                        degreesOfFreedom = df
                    },
                    coefficients = coefficients,
                    fixedEffects = fixedEffects.OrderByDescending(kv => kv.Value).Take(10)
                        .Select(kv => new { entity = kv.Key, effect = kv.Value }).ToList(),
                    fittedValues = actualFitted.ToArray(),
                    actualValues = actualY.ToArray(),
                    countriesUsed = entities,
                    yearRange = new { start = request.StartYear, end = request.EndYear }
                }
            };

            _logger.LogInformation("Fixed Effects completed: R²(within)={R2:F4}, n={N}, entities={E}",
                rSquaredWithin, n, numEntities);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Fixed Effects estimation");
            return StatusCode(500, new ErrorResponse("InternalError", "An unexpected error occurred", ex.Message));
        }
    }

    /// <summary>
    /// Random Effects (GLS) panel regression - real data implementation
    /// </summary>
    [HttpPost("random-effects")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    public async Task<ActionResult<object>> EstimateRandomEffects([FromBody] OLSEstimationRequest request)
    {
        try
        {
            _logger.LogInformation("Random Effects estimation: {DependentVar} ~ {IndependentVars}",
                request.DependentVariable, string.Join(" + ", request.IndependentVariables));

            var dataFilePath = string.IsNullOrEmpty(request.DataFilePath)
                ? _defaultDataPath.Replace("V4_con_EWN", "V5_FULL")
                : request.DataFilePath;

            if (!System.IO.File.Exists(dataFilePath))
                return BadRequest(new ErrorResponse("FileNotFound", $"Data file not found: {dataFilePath}"));

            var lines = await System.IO.File.ReadAllLinesAsync(dataFilePath);
            if (lines.Length < 2)
                return BadRequest(new ErrorResponse("EmptyData", "Data file is empty"));

            var headers = lines[0].Split(',').Select(h => h.Trim()).ToList();
            var depIdx = headers.IndexOf(request.DependentVariable);
            var indIdxs = request.IndependentVariables.Select(v => headers.IndexOf(v)).ToArray();
            var iso3Idx = headers.FindIndex(h => h.Equals("iso3", StringComparison.OrdinalIgnoreCase));
            var yearIdx = headers.FindIndex(h => h.Equals("year", StringComparison.OrdinalIgnoreCase));

            if (depIdx == -1)
                return BadRequest(new ErrorResponse("VariableNotFound", $"Dependent variable '{request.DependentVariable}' not found"));

            foreach (var (varName, idx) in request.IndependentVariables.Zip(indIdxs))
            {
                if (idx == -1)
                    return BadRequest(new ErrorResponse("VariableNotFound", $"Independent variable '{varName}' not found"));
            }

            // Collect panel data
            var panelData = new List<(string entity, int year, double y, double[] x)>();

            for (int i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Split(',');
                if (parts.Length <= Math.Max(depIdx, indIdxs.Max())) continue;

                string entity = "";
                int year = 0;

                if (iso3Idx >= 0) entity = parts[iso3Idx].Trim();
                if (yearIdx >= 0) int.TryParse(parts[yearIdx], out year);

                if (request.Countries != null && request.Countries.Count > 0)
                {
                    if (!request.Countries.Contains(entity)) continue;
                }

                if (year < request.StartYear || year > request.EndYear) continue;

                if (!double.TryParse(parts[depIdx], System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double y)) continue;

                var xValues = new double[request.IndependentVariables.Length];
                bool validRow = true;
                for (int j = 0; j < indIdxs.Length; j++)
                {
                    if (!double.TryParse(parts[indIdxs[j]], System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out xValues[j]))
                    {
                        validRow = false;
                        break;
                    }
                }

                if (!validRow) continue;
                panelData.Add((entity, year, y, xValues));
            }

            if (panelData.Count < request.IndependentVariables.Length + 2)
                return BadRequest(new ErrorResponse("InsufficientData", $"Not enough observations: {panelData.Count}"));

            // Apply transformations if specified (same as Fixed Effects)
            if (request.Transformation != "none")
            {
                var transformedData = new List<(string entity, int year, double y, double[] x)>();
                var entities_temp = panelData.Select(p => p.entity).Distinct().ToList();

                foreach (var entity in entities_temp)
                {
                    var entityObs = panelData.Where(p => p.entity == entity).OrderBy(p => p.year).ToList();

                    if (request.Transformation == "log")
                    {
                        foreach (var obs in entityObs)
                        {
                            if (obs.y > 0 && obs.x.All(v => v > 0))
                            {
                                transformedData.Add((obs.entity, obs.year, Math.Log(obs.y),
                                    obs.x.Select(v => Math.Log(v)).ToArray()));
                            }
                        }
                    }
                    else if (request.Transformation == "growth")
                    {
                        for (int i = 1; i < entityObs.Count; i++)
                        {
                            var prev = entityObs[i - 1];
                            var curr = entityObs[i];
                            if (prev.y != 0)
                            {
                                var yGrowth = ((curr.y - prev.y) / prev.y) * 100;
                                var xGrowth = new double[curr.x.Length];
                                bool valid = true;
                                for (int j = 0; j < curr.x.Length; j++)
                                {
                                    if (prev.x[j] != 0)
                                        xGrowth[j] = ((curr.x[j] - prev.x[j]) / prev.x[j]) * 100;
                                    else
                                        valid = false;
                                }
                                if (valid)
                                    transformedData.Add((curr.entity, curr.year, yGrowth, xGrowth));
                            }
                        }
                    }
                }
                panelData = transformedData;
            }

            var entities = panelData.Select(p => p.entity).Distinct().ToList();
            int n = panelData.Count;
            int N = entities.Count;
            int k = request.IndependentVariables.Length + (request.IncludeIntercept ? 1 : 0);

            // Step 1: Run Fixed Effects to get sigma_u^2 and sigma_e^2
            var entityMeans = new Dictionary<string, (double yMean, double[] xMeans, int count)>();
            foreach (var entity in entities)
            {
                var entityData = panelData.Where(p => p.entity == entity).ToList();
                var yMean = entityData.Average(p => p.y);
                var xMeans = new double[request.IndependentVariables.Length];
                for (int j = 0; j < xMeans.Length; j++)
                {
                    xMeans[j] = entityData.Average(p => p.x[j]);
                }
                entityMeans[entity] = (yMean, xMeans, entityData.Count);
            }

            // Calculate within residuals for sigma_e^2
            var yDemeaned = new List<double>();
            var xDemeaned = request.IndependentVariables.Select(_ => new List<double>()).ToArray();

            foreach (var obs in panelData)
            {
                var means = entityMeans[obs.entity];
                yDemeaned.Add(obs.y - means.yMean);
                for (int j = 0; j < obs.x.Length; j++)
                {
                    xDemeaned[j].Add(obs.x[j] - means.xMeans[j]);
                }
            }

            // OLS on demeaned data for FE estimates
            int kNoIntercept = request.IndependentVariables.Length;
            var XFE = new double[n, kNoIntercept];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < kNoIntercept; j++)
                {
                    XFE[i, j] = xDemeaned[j][i];
                }
            }

            var YFE = yDemeaned.ToArray();
            var XtXFE = new double[kNoIntercept, kNoIntercept];
            var XtYFE = new double[kNoIntercept];

            for (int i = 0; i < kNoIntercept; i++)
            {
                for (int j = 0; j < kNoIntercept; j++)
                {
                    double sum = 0;
                    for (int t = 0; t < n; t++)
                        sum += XFE[t, i] * XFE[t, j];
                    XtXFE[i, j] = sum;
                }
                double sumY = 0;
                for (int t = 0; t < n; t++)
                    sumY += XFE[t, i] * YFE[t];
                XtYFE[i] = sumY;
            }

            var XtXInvFE = InvertMatrix(XtXFE, kNoIntercept);
            var betaFE = new double[kNoIntercept];
            for (int i = 0; i < kNoIntercept; i++)
            {
                double sum = 0;
                for (int j = 0; j < kNoIntercept; j++)
                    sum += XtXInvFE[i, j] * XtYFE[j];
                betaFE[i] = sum;
            }

            // Calculate sigma_e^2 (idiosyncratic error variance)
            double SSR_FE = 0;
            for (int i = 0; i < n; i++)
            {
                double yhat = 0;
                for (int j = 0; j < kNoIntercept; j++)
                    yhat += XFE[i, j] * betaFE[j];
                SSR_FE += (YFE[i] - yhat) * (YFE[i] - yhat);
            }
            double sigma_e2 = SSR_FE / (n - N - kNoIntercept);

            // Step 2: Calculate sigma_u^2 (entity-specific variance)
            // Use between estimator variance
            double yGrandMean = panelData.Average(p => p.y);
            var xGrandMeans = new double[kNoIntercept];
            for (int j = 0; j < kNoIntercept; j++)
            {
                xGrandMeans[j] = panelData.Average(p => p.x[j]);
            }

            // Between group variance
            double SSB = 0;
            foreach (var entity in entities)
            {
                var means = entityMeans[entity];
                double yhatB = 0;
                for (int j = 0; j < kNoIntercept; j++)
                {
                    yhatB += betaFE[j] * (means.xMeans[j] - xGrandMeans[j]);
                }
                SSB += means.count * (means.yMean - yGrandMean - yhatB) * (means.yMean - yGrandMean - yhatB);
            }

            double avgT = (double)n / N;
            double sigma_u2 = Math.Max(0, (SSB / (N - 1) - sigma_e2) / avgT);

            // Step 3: Calculate theta for GLS transformation
            double theta = 1 - Math.Sqrt(sigma_e2 / (avgT * sigma_u2 + sigma_e2));

            // Step 4: Apply GLS transformation (quasi-demeaning)
            var yGLS = new List<double>();
            var xGLS = request.IndependentVariables.Select(_ => new List<double>()).ToArray();
            var interceptGLS = new List<double>();

            foreach (var obs in panelData)
            {
                var means = entityMeans[obs.entity];
                yGLS.Add(obs.y - theta * means.yMean);
                for (int j = 0; j < obs.x.Length; j++)
                {
                    xGLS[j].Add(obs.x[j] - theta * means.xMeans[j]);
                }
                interceptGLS.Add(1 - theta);
            }

            // Step 5: OLS on GLS-transformed data
            var XGLS = new double[n, k];
            for (int i = 0; i < n; i++)
            {
                int col = 0;
                if (request.IncludeIntercept)
                {
                    XGLS[i, col++] = interceptGLS[i];
                }
                for (int j = 0; j < kNoIntercept; j++)
                {
                    XGLS[i, col++] = xGLS[j][i];
                }
            }

            var YGLS = yGLS.ToArray();
            var XtXGLS = new double[k, k];
            var XtYGLS = new double[k];

            for (int i = 0; i < k; i++)
            {
                for (int j = 0; j < k; j++)
                {
                    double sum = 0;
                    for (int t = 0; t < n; t++)
                        sum += XGLS[t, i] * XGLS[t, j];
                    XtXGLS[i, j] = sum;
                }
                double sumY = 0;
                for (int t = 0; t < n; t++)
                    sumY += XGLS[t, i] * YGLS[t];
                XtYGLS[i] = sumY;
            }

            var XtXInvGLS = InvertMatrix(XtXGLS, k);
            var betaRE = new double[k];
            for (int i = 0; i < k; i++)
            {
                double sum = 0;
                for (int j = 0; j < k; j++)
                    sum += XtXInvGLS[i, j] * XtYGLS[j];
                betaRE[i] = sum;
            }

            // Calculate R-squared and statistics
            var fitted = new double[n];
            var residuals = new double[n];
            double SSR = 0, SST = 0;
            double yMeanTotal = panelData.Average(p => p.y);

            for (int i = 0; i < n; i++)
            {
                double yhat = 0;
                int col = 0;
                if (request.IncludeIntercept)
                {
                    yhat += betaRE[col++];
                }
                for (int j = 0; j < kNoIntercept; j++)
                {
                    yhat += betaRE[col++] * panelData[i].x[j];
                }
                fitted[i] = yhat;
                residuals[i] = panelData[i].y - yhat;
                SSR += residuals[i] * residuals[i];
                SST += (panelData[i].y - yMeanTotal) * (panelData[i].y - yMeanTotal);
            }

            double rSquaredOverall = 1 - (SSR / SST);
            int df = n - k;
            double s2 = SSR / df;

            // Standard errors
            var se = new double[k];
            for (int i = 0; i < k; i++)
            {
                se[i] = Math.Sqrt(s2 * XtXInvGLS[i, i]);
            }

            // t-statistics and p-values
            var tStats = new double[k];
            var pValues = new double[k];
            for (int i = 0; i < k; i++)
            {
                tStats[i] = betaRE[i] / se[i];
                pValues[i] = 2 * (1 - StudentTCDF(Math.Abs(tStats[i]), df));
            }

            // F-statistic
            double SSM = SST - SSR;
            double MSM = SSM / (k - 1);
            double MSE = SSR / df;
            double fStatistic = MSM / MSE;
            double fPValue = 1 - FisherCDF(fStatistic, k - 1, df);

            // Build coefficients
            var coefficients = new List<object>();
            int betaIdx = 0;
            if (request.IncludeIntercept)
            {
                coefficients.Add(new
                {
                    variable = "Intercept",
                    estimate = betaRE[betaIdx],
                    standardError = se[betaIdx],
                    tStatistic = tStats[betaIdx],
                    pValue = pValues[betaIdx]
                });
                betaIdx++;
            }

            for (int j = 0; j < request.IndependentVariables.Length; j++)
            {
                coefficients.Add(new
                {
                    variable = request.IndependentVariables[j],
                    estimate = betaRE[betaIdx],
                    standardError = se[betaIdx],
                    tStatistic = tStats[betaIdx],
                    pValue = pValues[betaIdx]
                });
                betaIdx++;
            }

            var response = new
            {
                success = true,
                data = new
                {
                    modelType = "Random Effects (GLS)",
                    transformation = request.Transformation,
                    dependentVariable = request.DependentVariable,
                    independentVariables = request.IndependentVariables,
                    observations = n,
                    numberOfEntities = N,
                    numberOfPeriods = panelData.Select(p => p.year).Distinct().Count(),
                    goodnessOfFit = new
                    {
                        rSquaredOverall = rSquaredOverall,
                        fStatistic = fStatistic,
                        fStatisticPValue = fPValue,
                        theta = theta,
                        sigma_u = Math.Sqrt(sigma_u2),
                        sigma_e = Math.Sqrt(sigma_e2)
                    },
                    coefficients = coefficients,
                    fittedValues = fitted.ToArray(),
                    actualValues = panelData.Select(p => p.y).ToArray(),
                    countriesUsed = entities,
                    yearRange = new { start = request.StartYear, end = request.EndYear }
                }
            };

            _logger.LogInformation("Random Effects completed: R²(overall)={R2:F4}, theta={Theta:F4}, n={N}",
                rSquaredOverall, theta, n);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Random Effects estimation");
            return StatusCode(500, new ErrorResponse("InternalError", "An unexpected error occurred", ex.Message));
        }
    }

    /// <summary>
    /// Two-Way Fixed Effects (entity + time effects) panel regression
    /// </summary>
    [HttpPost("twoway-fe")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    public async Task<ActionResult<object>> EstimateTwoWayFE([FromBody] OLSEstimationRequest request)
    {
        try
        {
            _logger.LogInformation("Two-Way FE estimation: {DependentVar} ~ {IndependentVars}",
                request.DependentVariable, string.Join(" + ", request.IndependentVariables));

            var dataFilePath = string.IsNullOrEmpty(request.DataFilePath)
                ? _defaultDataPath.Replace("V4_con_EWN", "V5_FULL")
                : request.DataFilePath;

            if (!System.IO.File.Exists(dataFilePath))
                return BadRequest(new ErrorResponse("FileNotFound", $"Data file not found: {dataFilePath}"));

            var lines = await System.IO.File.ReadAllLinesAsync(dataFilePath);
            if (lines.Length < 2)
                return BadRequest(new ErrorResponse("EmptyData", "Data file is empty"));

            var headers = lines[0].Split(',').Select(h => h.Trim()).ToList();
            var depIdx = headers.IndexOf(request.DependentVariable);
            var indIdxs = request.IndependentVariables.Select(v => headers.IndexOf(v)).ToArray();
            var iso3Idx = headers.FindIndex(h => h.Equals("iso3", StringComparison.OrdinalIgnoreCase));
            var yearIdx = headers.FindIndex(h => h.Equals("year", StringComparison.OrdinalIgnoreCase));

            if (depIdx == -1)
                return BadRequest(new ErrorResponse("VariableNotFound", $"Dependent variable '{request.DependentVariable}' not found"));

            foreach (var (varName, idx) in request.IndependentVariables.Zip(indIdxs))
            {
                if (idx == -1)
                    return BadRequest(new ErrorResponse("VariableNotFound", $"Independent variable '{varName}' not found"));
            }

            // Collect panel data
            var panelData = new List<(string entity, int year, double y, double[] x)>();

            for (int i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Split(',');
                if (parts.Length <= Math.Max(depIdx, indIdxs.Max())) continue;

                string entity = "";
                int year = 0;

                if (iso3Idx >= 0) entity = parts[iso3Idx].Trim();
                if (yearIdx >= 0) int.TryParse(parts[yearIdx], out year);

                if (request.Countries != null && request.Countries.Count > 0)
                {
                    if (!request.Countries.Contains(entity)) continue;
                }

                if (year < request.StartYear || year > request.EndYear) continue;

                if (!double.TryParse(parts[depIdx], System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double y)) continue;

                var xValues = new double[request.IndependentVariables.Length];
                bool validRow = true;
                for (int j = 0; j < indIdxs.Length; j++)
                {
                    if (!double.TryParse(parts[indIdxs[j]], System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out xValues[j]))
                    {
                        validRow = false;
                        break;
                    }
                }

                if (!validRow) continue;
                panelData.Add((entity, year, y, xValues));
            }

            if (panelData.Count < request.IndependentVariables.Length + 2)
                return BadRequest(new ErrorResponse("InsufficientData", $"Not enough observations: {panelData.Count}"));

            var entities = panelData.Select(p => p.entity).Distinct().ToList();
            var years = panelData.Select(p => p.year).Distinct().OrderBy(y => y).ToList();
            int n = panelData.Count;
            int N = entities.Count;
            int T = years.Count;
            int k = request.IndependentVariables.Length;

            // Calculate entity means
            var entityMeans = new Dictionary<string, (double yMean, double[] xMeans)>();
            foreach (var entity in entities)
            {
                var entityData = panelData.Where(p => p.entity == entity).ToList();
                var yMean = entityData.Average(p => p.y);
                var xMeans = new double[k];
                for (int j = 0; j < k; j++)
                    xMeans[j] = entityData.Average(p => p.x[j]);
                entityMeans[entity] = (yMean, xMeans);
            }

            // Calculate time means
            var timeMeans = new Dictionary<int, (double yMean, double[] xMeans)>();
            foreach (var year in years)
            {
                var yearData = panelData.Where(p => p.year == year).ToList();
                var yMean = yearData.Average(p => p.y);
                var xMeans = new double[k];
                for (int j = 0; j < k; j++)
                    xMeans[j] = yearData.Average(p => p.x[j]);
                timeMeans[year] = (yMean, xMeans);
            }

            // Calculate grand means
            double yGrandMean = panelData.Average(p => p.y);
            var xGrandMeans = new double[k];
            for (int j = 0; j < k; j++)
                xGrandMeans[j] = panelData.Average(p => p.x[j]);

            // Apply two-way demeaning: y_it - y_i. - y_.t + y_..
            var yDemeaned = new List<double>();
            var xDemeaned = Enumerable.Range(0, k).Select(_ => new List<double>()).ToArray();

            foreach (var obs in panelData)
            {
                var entityMean = entityMeans[obs.entity];
                var timeMean = timeMeans[obs.year];

                yDemeaned.Add(obs.y - entityMean.yMean - timeMean.yMean + yGrandMean);
                for (int j = 0; j < k; j++)
                {
                    xDemeaned[j].Add(obs.x[j] - entityMean.xMeans[j] - timeMean.xMeans[j] + xGrandMeans[j]);
                }
            }

            // OLS on demeaned data
            var X = new double[n, k];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < k; j++)
                    X[i, j] = xDemeaned[j][i];
            }

            var Y = yDemeaned.ToArray();
            var XtX = new double[k, k];
            var XtY = new double[k];

            for (int i = 0; i < k; i++)
            {
                for (int j = 0; j < k; j++)
                {
                    double sum = 0;
                    for (int t = 0; t < n; t++)
                        sum += X[t, i] * X[t, j];
                    XtX[i, j] = sum;
                }
                double sumY = 0;
                for (int t = 0; t < n; t++)
                    sumY += X[t, i] * Y[t];
                XtY[i] = sumY;
            }

            var XtXInv = InvertMatrix(XtX, k);
            var beta = new double[k];
            for (int i = 0; i < k; i++)
            {
                double sum = 0;
                for (int j = 0; j < k; j++)
                    sum += XtXInv[i, j] * XtY[j];
                beta[i] = sum;
            }

            // Calculate statistics
            var fitted = new double[n];
            var residuals = new double[n];
            double SSR = 0, SST = 0;
            double yMeanDemeaned = Y.Average();

            for (int i = 0; i < n; i++)
            {
                double yhat = 0;
                for (int j = 0; j < k; j++)
                    yhat += X[i, j] * beta[j];
                fitted[i] = yhat;
                residuals[i] = Y[i] - yhat;
                SSR += residuals[i] * residuals[i];
                SST += (Y[i] - yMeanDemeaned) * (Y[i] - yMeanDemeaned);
            }

            double rSquaredWithin = 1 - (SSR / SST);
            int df = n - k - (N - 1) - (T - 1);
            double s2 = SSR / df;

            var se = new double[k];
            for (int i = 0; i < k; i++)
                se[i] = Math.Sqrt(s2 * XtXInv[i, i]);

            var tStats = new double[k];
            var pValues = new double[k];
            for (int i = 0; i < k; i++)
            {
                tStats[i] = beta[i] / se[i];
                pValues[i] = 2 * (1 - StudentTCDF(Math.Abs(tStats[i]), df));
            }

            double SSM = SST - SSR;
            double MSM = SSM / k;
            double MSE = SSR / df;
            double fStatistic = MSM / MSE;
            double fPValue = 1 - FisherCDF(fStatistic, k, df);

            var coefficients = new List<object>();
            for (int j = 0; j < k; j++)
            {
                coefficients.Add(new
                {
                    variable = request.IndependentVariables[j],
                    estimate = beta[j],
                    standardError = se[j],
                    tStatistic = tStats[j],
                    pValue = pValues[j]
                });
            }

            var response = new
            {
                success = true,
                data = new
                {
                    modelType = "Two-Way Fixed Effects",
                    transformation = request.Transformation,
                    dependentVariable = request.DependentVariable,
                    independentVariables = request.IndependentVariables,
                    observations = n,
                    numberOfEntities = N,
                    numberOfPeriods = T,
                    goodnessOfFit = new
                    {
                        rSquaredWithin = rSquaredWithin,
                        fStatistic = fStatistic,
                        fStatisticPValue = fPValue,
                        residualStdError = Math.Sqrt(s2),
                        degreesOfFreedom = df
                    },
                    coefficients = coefficients,
                    fittedValues = fitted.ToArray(),
                    actualValues = Y.ToArray(),
                    countriesUsed = entities,
                    yearsUsed = years,
                    yearRange = new { start = request.StartYear, end = request.EndYear }
                }
            };

            _logger.LogInformation("Two-Way FE completed: R²(within)={R2:F4}, n={N}, entities={E}, periods={T}",
                rSquaredWithin, n, N, T);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Two-Way FE estimation");
            return StatusCode(500, new ErrorResponse("InternalError", "An unexpected error occurred", ex.Message));
        }
    }

    /// <summary>
    /// Instrumental Variables (2SLS) estimation with lag instruments
    /// </summary>
    [HttpPost("iv-2sls")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    public async Task<ActionResult<object>> EstimateIV2SLS([FromBody] OLSEstimationRequest request)
    {
        try
        {
            _logger.LogInformation("IV-2SLS estimation: {DependentVar} ~ {IndependentVars}, lags={Lags}",
                request.DependentVariable, string.Join(" + ", request.IndependentVariables), request.Lags);

            if (request.Lags < 1)
                return BadRequest(new ErrorResponse("InvalidLags", "At least 1 lag is required for IV estimation"));

            var dataFilePath = string.IsNullOrEmpty(request.DataFilePath)
                ? _defaultDataPath.Replace("V4_con_EWN", "V5_FULL")
                : request.DataFilePath;

            if (!System.IO.File.Exists(dataFilePath))
                return BadRequest(new ErrorResponse("FileNotFound", $"Data file not found: {dataFilePath}"));

            var lines = await System.IO.File.ReadAllLinesAsync(dataFilePath);
            var headers = lines[0].Split(',').Select(h => h.Trim()).ToList();
            var depIdx = headers.IndexOf(request.DependentVariable);
            var indIdxs = request.IndependentVariables.Select(v => headers.IndexOf(v)).ToArray();
            var iso3Idx = headers.FindIndex(h => h.Equals("iso3", StringComparison.OrdinalIgnoreCase));
            var yearIdx = headers.FindIndex(h => h.Equals("year", StringComparison.OrdinalIgnoreCase));

            if (depIdx == -1)
                return BadRequest(new ErrorResponse("VariableNotFound", $"Dependent variable not found"));

            // Collect panel data
            var panelData = new List<(string entity, int year, double y, double[] x)>();
            for (int i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Split(',');
                if (parts.Length <= Math.Max(depIdx, indIdxs.Max())) continue;

                string entity = iso3Idx >= 0 ? parts[iso3Idx].Trim() : "";
                int year = 0;
                if (yearIdx >= 0) int.TryParse(parts[yearIdx], out year);

                if (request.Countries != null && request.Countries.Count > 0 && !request.Countries.Contains(entity)) continue;
                if (year < request.StartYear || year > request.EndYear) continue;

                if (!double.TryParse(parts[depIdx], System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double y)) continue;

                var xValues = new double[request.IndependentVariables.Length];
                bool validRow = true;
                for (int j = 0; j < indIdxs.Length; j++)
                {
                    if (!double.TryParse(parts[indIdxs[j]], System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out xValues[j]))
                    {
                        validRow = false;
                        break;
                    }
                }
                if (validRow) panelData.Add((entity, year, y, xValues));
            }

            // Create lagged instruments per entity
            var dataWithLags = new List<(double y, double[] x, double[] instruments)>();
            var entities = panelData.Select(p => p.entity).Distinct().ToList();

            foreach (var entity in entities)
            {
                var entityObs = panelData.Where(p => p.entity == entity).OrderBy(p => p.year).ToList();
                for (int i = request.Lags; i < entityObs.Count; i++)
                {
                    var current = entityObs[i];
                    // Instruments: lags 1 to request.Lags of each X variable
                    var instruments = new List<double>();
                    for (int lag = 1; lag <= request.Lags; lag++)
                    {
                        for (int j = 0; j < current.x.Length; j++)
                        {
                            instruments.Add(entityObs[i - lag].x[j]);
                        }
                    }
                    dataWithLags.Add((current.y, current.x, instruments.ToArray()));
                }
            }

            if (dataWithLags.Count < request.IndependentVariables.Length * 2)
                return BadRequest(new ErrorResponse("InsufficientData", $"Not enough observations after creating lags: {dataWithLags.Count}"));

            int n = dataWithLags.Count;
            int kX = request.IndependentVariables.Length + (request.IncludeIntercept ? 1 : 0);
            int kZ = request.IndependentVariables.Length * request.Lags + (request.IncludeIntercept ? 1 : 0);

            // Build matrices
            var Y = dataWithLags.Select(d => d.y).ToArray();
            var X = new double[n, kX];
            var Z = new double[n, kZ];

            for (int i = 0; i < n; i++)
            {
                int colX = 0, colZ = 0;
                if (request.IncludeIntercept)
                {
                    X[i, colX++] = 1.0;
                    Z[i, colZ++] = 1.0;
                }
                for (int j = 0; j < dataWithLags[i].x.Length; j++)
                    X[i, colX++] = dataWithLags[i].x[j];
                for (int j = 0; j < dataWithLags[i].instruments.Length; j++)
                    Z[i, colZ++] = dataWithLags[i].instruments[j];
            }

            // 2SLS: First stage - regress X on Z
            // X_hat = Z(Z'Z)^-1 Z'X
            var ZtZ = new double[kZ, kZ];
            for (int i = 0; i < kZ; i++)
            {
                for (int j = 0; j < kZ; j++)
                {
                    double sum = 0;
                    for (int t = 0; t < n; t++)
                        sum += Z[t, i] * Z[t, j];
                    ZtZ[i, j] = sum;
                }
            }

            var ZtZInv = InvertMatrix(ZtZ, kZ);
            if (ZtZInv == null)
                return BadRequest(new ErrorResponse("SingularMatrix", "Z'Z matrix is singular"));

            // Z'X
            var ZtX = new double[kZ, kX];
            for (int i = 0; i < kZ; i++)
            {
                for (int j = 0; j < kX; j++)
                {
                    double sum = 0;
                    for (int t = 0; t < n; t++)
                        sum += Z[t, i] * X[t, j];
                    ZtX[i, j] = sum;
                }
            }

            // Pi = (Z'Z)^-1 Z'X
            var Pi = new double[kZ, kX];
            for (int i = 0; i < kZ; i++)
            {
                for (int j = 0; j < kX; j++)
                {
                    double sum = 0;
                    for (int p = 0; p < kZ; p++)
                        sum += ZtZInv[i, p] * ZtX[p, j];
                    Pi[i, j] = sum;
                }
            }

            // X_hat = Z * Pi
            var XHat = new double[n, kX];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < kX; j++)
                {
                    double sum = 0;
                    for (int p = 0; p < kZ; p++)
                        sum += Z[i, p] * Pi[p, j];
                    XHat[i, j] = sum;
                }
            }

            // Second stage: Y on X_hat
            var XHatTXHat = new double[kX, kX];
            var XHatTY = new double[kX];

            for (int i = 0; i < kX; i++)
            {
                for (int j = 0; j < kX; j++)
                {
                    double sum = 0;
                    for (int t = 0; t < n; t++)
                        sum += XHat[t, i] * XHat[t, j];
                    XHatTXHat[i, j] = sum;
                }
                double sumY = 0;
                for (int t = 0; t < n; t++)
                    sumY += XHat[t, i] * Y[t];
                XHatTY[i] = sumY;
            }

            var XHatTXHatInv = InvertMatrix(XHatTXHat, kX);
            var beta = new double[kX];
            for (int i = 0; i < kX; i++)
            {
                double sum = 0;
                for (int j = 0; j < kX; j++)
                    sum += XHatTXHatInv[i, j] * XHatTY[j];
                beta[i] = sum;
            }

            // Calculate residuals using ORIGINAL X (not X_hat)
            var residuals = new double[n];
            double SSR = 0, SST = 0;
            double yMean = Y.Average();

            for (int i = 0; i < n; i++)
            {
                double yhat = 0;
                for (int j = 0; j < kX; j++)
                    yhat += X[i, j] * beta[j];
                residuals[i] = Y[i] - yhat;
                SSR += residuals[i] * residuals[i];
                SST += (Y[i] - yMean) * (Y[i] - yMean);
            }

            double rSquared = 1 - (SSR / SST);
            int df = n - kX;
            double s2 = SSR / df;

            // Standard errors (using X_hat)
            var se = new double[kX];
            for (int i = 0; i < kX; i++)
                se[i] = Math.Sqrt(s2 * XHatTXHatInv[i, i]);

            var tStats = new double[kX];
            var pValues = new double[kX];
            for (int i = 0; i < kX; i++)
            {
                tStats[i] = beta[i] / se[i];
                pValues[i] = 2 * (1 - StudentTCDF(Math.Abs(tStats[i]), df));
            }

            var coefficients = new List<object>();
            int betaIdx = 0;
            if (request.IncludeIntercept)
            {
                coefficients.Add(new
                {
                    variable = "Intercept",
                    estimate = beta[betaIdx],
                    standardError = se[betaIdx],
                    tStatistic = tStats[betaIdx],
                    pValue = pValues[betaIdx]
                });
                betaIdx++;
            }

            for (int j = 0; j < request.IndependentVariables.Length; j++)
            {
                coefficients.Add(new
                {
                    variable = request.IndependentVariables[j],
                    estimate = beta[betaIdx],
                    standardError = se[betaIdx],
                    tStatistic = tStats[betaIdx],
                    pValue = pValues[betaIdx]
                });
                betaIdx++;
            }

            var response = new
            {
                success = true,
                data = new
                {
                    modelType = "Instrumental Variables (2SLS)",
                    transformation = request.Transformation,
                    dependentVariable = request.DependentVariable,
                    independentVariables = request.IndependentVariables,
                    observations = n,
                    numberOfEntities = entities.Count,
                    lagsUsed = request.Lags,
                    numberOfInstruments = kZ,
                    goodnessOfFit = new
                    {
                        rSquared = rSquared,
                        residualStdError = Math.Sqrt(s2),
                        degreesOfFreedom = df
                    },
                    coefficients = coefficients,
                    fittedValues = dataWithLags.Select((d, i) => {
                        double yhat = 0;
                        for (int j = 0; j < kX; j++) yhat += X[i, j] * beta[j];
                        return yhat;
                    }).ToArray(),
                    actualValues = Y,
                    countriesUsed = entities,
                    yearRange = new { start = request.StartYear, end = request.EndYear }
                }
            };

            _logger.LogInformation("IV-2SLS completed: R²={R2:F4}, n={N}, lags={L}", rSquared, n, request.Lags);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in IV-2SLS estimation");
            return StatusCode(500, new ErrorResponse("InternalError", "An unexpected error occurred", ex.Message));
        }
    }

    /// <summary>
    /// GMM (Arellano-Bond) estimation for dynamic panels
    /// </summary>
    [HttpPost("gmm")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    public async Task<ActionResult<object>> EstimateGMM([FromBody] OLSEstimationRequest request)
    {
        try
        {
            _logger.LogInformation("GMM (Arellano-Bond) estimation: {DependentVar} ~ {IndependentVars}",
                request.DependentVariable, string.Join(" + ", request.IndependentVariables));

            var dataFilePath = string.IsNullOrEmpty(request.DataFilePath)
                ? _defaultDataPath.Replace("V4_con_EWN", "V5_FULL")
                : request.DataFilePath;

            if (!System.IO.File.Exists(dataFilePath))
                return BadRequest(new ErrorResponse("FileNotFound", $"Data file not found: {dataFilePath}"));

            var lines = await System.IO.File.ReadAllLinesAsync(dataFilePath);
            var headers = lines[0].Split(',').Select(h => h.Trim()).ToList();
            var depIdx = headers.IndexOf(request.DependentVariable);
            var indIdxs = request.IndependentVariables.Select(v => headers.IndexOf(v)).ToArray();
            var iso3Idx = headers.FindIndex(h => h.Equals("iso3", StringComparison.OrdinalIgnoreCase));
            var yearIdx = headers.FindIndex(h => h.Equals("year", StringComparison.OrdinalIgnoreCase));

            if (depIdx == -1)
                return BadRequest(new ErrorResponse("VariableNotFound", $"Dependent variable not found"));

            // Collect panel data
            var panelData = new List<(string entity, int year, double y, double[] x)>();
            for (int i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Split(',');
                if (parts.Length <= Math.Max(depIdx, indIdxs.Max())) continue;

                string entity = iso3Idx >= 0 ? parts[iso3Idx].Trim() : "";
                int year = 0;
                if (yearIdx >= 0) int.TryParse(parts[yearIdx], out year);

                if (request.Countries != null && request.Countries.Count > 0 && !request.Countries.Contains(entity)) continue;
                if (year < request.StartYear || year > request.EndYear) continue;

                if (!double.TryParse(parts[depIdx], System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double y)) continue;

                var xValues = new double[request.IndependentVariables.Length];
                bool validRow = true;
                for (int j = 0; j < indIdxs.Length; j++)
                {
                    if (!double.TryParse(parts[indIdxs[j]], System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out xValues[j]))
                    {
                        validRow = false;
                        break;
                    }
                }
                if (validRow) panelData.Add((entity, year, y, xValues));
            }

            var entities = panelData.Select(p => p.entity).Distinct().ToList();

            // GMM with first differences and lagged levels as instruments
            // Δy_it = β₁Δx₁_it + ... + ε_it
            // Instruments: y_{i,t-2}, x_{i,t-2}, etc.
            var diffData = new List<(double deltaY, double[] deltaX, double[] instruments)>();

            foreach (var entity in entities)
            {
                var entityObs = panelData.Where(p => p.entity == entity).OrderBy(p => p.year).ToList();

                // Need at least 3 observations for first difference + lag-2 instruments
                for (int t = 2; t < entityObs.Count; t++)
                {
                    var current = entityObs[t];
                    var previous = entityObs[t - 1];
                    var laggedForInst = entityObs[t - 2];

                    double dY = current.y - previous.y;
                    var dX = new double[current.x.Length];
                    for (int j = 0; j < current.x.Length; j++)
                        dX[j] = current.x[j] - previous.x[j];

                    // Instruments: lag-2 levels of Y and X variables
                    var instruments = new List<double>();
                    instruments.Add(laggedForInst.y); // y_{t-2}
                    for (int j = 0; j < laggedForInst.x.Length; j++)
                        instruments.Add(laggedForInst.x[j]); // x_{t-2}

                    // Add more lags if available
                    for (int lag = 3; lag <= Math.Min(t, request.MaxLagInstruments + 1); lag++)
                    {
                        var lagObs = entityObs[t - lag];
                        instruments.Add(lagObs.y);
                        for (int j = 0; j < lagObs.x.Length; j++)
                            instruments.Add(lagObs.x[j]);
                    }

                    diffData.Add((dY, dX, instruments.ToArray()));
                }
            }

            if (diffData.Count < request.IndependentVariables.Length + 2)
                return BadRequest(new ErrorResponse("InsufficientData", $"Not enough observations for GMM: {diffData.Count}"));

            int n = diffData.Count;
            int kX = request.IndependentVariables.Length;
            int maxInst = diffData.Max(d => d.instruments.Length);

            // Pad instruments to same length
            for (int i = 0; i < diffData.Count; i++)
            {
                if (diffData[i].instruments.Length < maxInst)
                {
                    var padded = new double[maxInst];
                    Array.Copy(diffData[i].instruments, padded, diffData[i].instruments.Length);
                    diffData[i] = (diffData[i].deltaY, diffData[i].deltaX, padded);
                }
            }

            int kZ = maxInst;

            // Build matrices for GMM
            var deltaY = diffData.Select(d => d.deltaY).ToArray();
            var deltaX = new double[n, kX];
            var Z = new double[n, kZ];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < kX; j++)
                    deltaX[i, j] = diffData[i].deltaX[j];
                for (int j = 0; j < kZ; j++)
                    Z[i, j] = diffData[i].instruments[j];
            }

            // One-step GMM: β = (X'Z(Z'Z)^-1Z'X)^-1 X'Z(Z'Z)^-1Z'Y
            var ZtZ = new double[kZ, kZ];
            for (int i = 0; i < kZ; i++)
            {
                for (int j = 0; j < kZ; j++)
                {
                    double sum = 0;
                    for (int t = 0; t < n; t++)
                        sum += Z[t, i] * Z[t, j];
                    ZtZ[i, j] = sum;
                }
            }

            var ZtZInv = InvertMatrix(ZtZ, kZ);
            if (ZtZInv == null)
                return BadRequest(new ErrorResponse("SingularMatrix", "Cannot invert Z'Z"));

            // Z'X
            var ZtX = new double[kZ, kX];
            for (int i = 0; i < kZ; i++)
            {
                for (int j = 0; j < kX; j++)
                {
                    double sum = 0;
                    for (int t = 0; t < n; t++)
                        sum += Z[t, i] * deltaX[t, j];
                    ZtX[i, j] = sum;
                }
            }

            // Z'Y
            var ZtY = new double[kZ];
            for (int i = 0; i < kZ; i++)
            {
                double sum = 0;
                for (int t = 0; t < n; t++)
                    sum += Z[t, i] * deltaY[t];
                ZtY[i] = sum;
            }

            // X'Z(Z'Z)^-1Z'X
            var XtZZtZInvZtX = new double[kX, kX];
            for (int i = 0; i < kX; i++)
            {
                for (int j = 0; j < kX; j++)
                {
                    double sum = 0;
                    for (int p = 0; p < kZ; p++)
                    {
                        double innerSum = 0;
                        for (int q = 0; q < kZ; q++)
                            innerSum += ZtZInv[p, q] * ZtX[q, j];
                        sum += ZtX[p, i] * innerSum;
                    }
                    XtZZtZInvZtX[i, j] = sum;
                }
            }

            var XtZZtZInvZtXInv = InvertMatrix(XtZZtZInvZtX, kX);
            if (XtZZtZInvZtXInv == null)
                return BadRequest(new ErrorResponse("SingularMatrix", "Cannot compute GMM estimator"));

            // X'Z(Z'Z)^-1Z'Y
            var XtZZtZInvZtY = new double[kX];
            for (int i = 0; i < kX; i++)
            {
                double sum = 0;
                for (int p = 0; p < kZ; p++)
                {
                    double innerSum = 0;
                    for (int q = 0; q < kZ; q++)
                        innerSum += ZtZInv[p, q] * ZtY[q];
                    sum += ZtX[p, i] * innerSum;
                }
                XtZZtZInvZtY[i] = sum;
            }

            // β = (X'Z(Z'Z)^-1Z'X)^-1 X'Z(Z'Z)^-1Z'Y
            var beta = new double[kX];
            for (int i = 0; i < kX; i++)
            {
                double sum = 0;
                for (int j = 0; j < kX; j++)
                    sum += XtZZtZInvZtXInv[i, j] * XtZZtZInvZtY[j];
                beta[i] = sum;
            }

            // Calculate residuals and statistics
            var residuals = new double[n];
            double SSR = 0, SST = 0;
            double yMean = deltaY.Average();

            for (int i = 0; i < n; i++)
            {
                double yhat = 0;
                for (int j = 0; j < kX; j++)
                    yhat += deltaX[i, j] * beta[j];
                residuals[i] = deltaY[i] - yhat;
                SSR += residuals[i] * residuals[i];
                SST += (deltaY[i] - yMean) * (deltaY[i] - yMean);
            }

            double rSquared = 1 - (SSR / SST);
            int df = n - kX;
            double s2 = SSR / df;

            // Standard errors (simplified)
            var se = new double[kX];
            for (int i = 0; i < kX; i++)
                se[i] = Math.Sqrt(s2 * XtZZtZInvZtXInv[i, i]);

            var tStats = new double[kX];
            var pValues = new double[kX];
            for (int i = 0; i < kX; i++)
            {
                tStats[i] = beta[i] / se[i];
                pValues[i] = 2 * (1 - StudentTCDF(Math.Abs(tStats[i]), df));
            }

            var coefficients = new List<object>();
            for (int j = 0; j < kX; j++)
            {
                coefficients.Add(new
                {
                    variable = "Δ" + request.IndependentVariables[j],
                    estimate = beta[j],
                    standardError = se[j],
                    tStatistic = tStats[j],
                    pValue = pValues[j]
                });
            }

            var response = new
            {
                success = true,
                data = new
                {
                    modelType = "GMM (Arellano-Bond)",
                    transformation = "First Differences",
                    dependentVariable = "Δ" + request.DependentVariable,
                    independentVariables = request.IndependentVariables.Select(v => "Δ" + v).ToArray(),
                    observations = n,
                    numberOfEntities = entities.Count,
                    numberOfInstruments = kZ,
                    maxLagInstruments = request.MaxLagInstruments,
                    goodnessOfFit = new
                    {
                        rSquared = rSquared,
                        residualStdError = Math.Sqrt(s2),
                        degreesOfFreedom = df
                    },
                    coefficients = coefficients,
                    fittedValues = diffData.Select((d, i) => {
                        double yhat = 0;
                        for (int j = 0; j < kX; j++) yhat += deltaX[i, j] * beta[j];
                        return yhat;
                    }).ToArray(),
                    actualValues = deltaY,
                    countriesUsed = entities,
                    yearRange = new { start = request.StartYear, end = request.EndYear }
                }
            };

            _logger.LogInformation("GMM completed: R²={R2:F4}, n={N}, instruments={Z}", rSquared, n, kZ);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GMM estimation");
            return StatusCode(500, new ErrorResponse("InternalError", "An unexpected error occurred", ex.Message));
        }
    }

    // Helper: Apply data transformation
    private List<double> ApplyTransformation(List<double> data, string transformation)
    {
        switch (transformation)
        {
            case "log":
                return data.Where(v => v > 0).Select(v => Math.Log(v)).ToList();
            case "growth":
                var growth = new List<double>();
                for (int i = 1; i < data.Count; i++)
                {
                    if (data[i - 1] != 0)
                        growth.Add(((data[i] - data[i - 1]) / data[i - 1]) * 100);
                }
                return growth;
            case "ma3":
                var ma3 = new List<double>();
                for (int i = 2; i < data.Count; i++)
                    ma3.Add((data[i] + data[i - 1] + data[i - 2]) / 3);
                return ma3;
            case "ma5":
                var ma5 = new List<double>();
                for (int i = 4; i < data.Count; i++)
                    ma5.Add((data[i] + data[i - 1] + data[i - 2] + data[i - 3] + data[i - 4]) / 5);
                return ma5;
            default:
                return data;
        }
    }

    // Helper: Get transformation label
    private string GetTransformationLabel(string transformation)
    {
        return transformation switch
        {
            "log" => "ln(",
            "growth" => "Growth_",
            "ma3" => "MA3_",
            "ma5" => "MA5_",
            _ => ""
        };
    }

    // Helper: Invert matrix using Gaussian elimination
    private double[,]? InvertMatrix(double[,] matrix, int n)
    {
        var augmented = new double[n, 2 * n];

        // Create augmented matrix [A|I]
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
                augmented[i, j] = matrix[i, j];
            augmented[i, n + i] = 1;
        }

        // Gaussian elimination with partial pivoting
        for (int col = 0; col < n; col++)
        {
            // Find pivot
            int maxRow = col;
            for (int row = col + 1; row < n; row++)
            {
                if (Math.Abs(augmented[row, col]) > Math.Abs(augmented[maxRow, col]))
                    maxRow = row;
            }

            // Swap rows
            for (int j = 0; j < 2 * n; j++)
            {
                (augmented[col, j], augmented[maxRow, j]) = (augmented[maxRow, j], augmented[col, j]);
            }

            // Check for singularity
            if (Math.Abs(augmented[col, col]) < 1e-10)
                return null;

            // Scale pivot row
            double pivot = augmented[col, col];
            for (int j = 0; j < 2 * n; j++)
                augmented[col, j] /= pivot;

            // Eliminate column
            for (int row = 0; row < n; row++)
            {
                if (row != col)
                {
                    double factor = augmented[row, col];
                    for (int j = 0; j < 2 * n; j++)
                        augmented[row, j] -= factor * augmented[col, j];
                }
            }
        }

        // Extract inverse
        var inverse = new double[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                inverse[i, j] = augmented[i, n + j];

        return inverse;
    }

    // Helper: Student's t CDF approximation
    private double StudentTCDF(double t, int df)
    {
        double x = df / (df + t * t);
        double a = df / 2.0;
        double b = 0.5;
        return 1 - 0.5 * IncompleteBeta(x, a, b);
    }

    // Helper: Fisher F CDF approximation
    private double FisherCDF(double f, int df1, int df2)
    {
        double x = df2 / (df2 + df1 * f);
        return 1 - IncompleteBeta(x, df2 / 2.0, df1 / 2.0);
    }

    // Helper: Incomplete beta function (simplified)
    private double IncompleteBeta(double x, double a, double b)
    {
        // Simplified approximation using continued fraction
        if (x < 0 || x > 1) return 0;
        if (x == 0) return 0;
        if (x == 1) return 1;

        // Use simple numerical integration
        int steps = 1000;
        double sum = 0;
        double dx = x / steps;

        for (int i = 1; i <= steps; i++)
        {
            double xi = i * dx;
            sum += Math.Pow(xi, a - 1) * Math.Pow(1 - xi, b - 1) * dx;
        }

        // Normalize by beta function
        double beta = GammaLn(a) + GammaLn(b) - GammaLn(a + b);
        return sum / Math.Exp(beta);
    }

    // Helper: Log gamma function (Stirling approximation)
    private double GammaLn(double x)
    {
        if (x <= 0) return double.PositiveInfinity;

        // Stirling's approximation
        return (x - 0.5) * Math.Log(x) - x + 0.5 * Math.Log(2 * Math.PI) +
               1.0 / (12.0 * x) - 1.0 / (360.0 * x * x * x);
    }

    /// <summary>
    /// Estimate a panel data model (Fixed Effects, Random Effects, Two-Way FE)
    /// </summary>
    /// <param name="request">Panel data estimation parameters</param>
    /// <returns>Model estimation results</returns>
    /// <response code="200">Model estimated successfully</response>
    /// <response code="400">Invalid request parameters</response>
    /// <response code="500">Internal server error</response>
    [HttpPost("panel")]
    [ProducesResponseType(typeof(ModelResultResponse), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    [ProducesResponseType(typeof(ErrorResponse), 500)]
    public async Task<ActionResult<ModelResultResponse>> EstimatePanelData(
        [FromBody] PanelDataEstimationRequest request)
    {
        try
        {
            _logger.LogInformation("Estimating {Method} panel model: {DependentVar} ~ {IndependentVars}",
                request.Method, request.DependentVariable, string.Join(" + ", request.IndependentVariables));

            // Validate data file exists
            if (!System.IO.File.Exists(request.DataFilePath))
            {
                return BadRequest(new ErrorResponse(
                    "FileNotFound",
                    $"Data file not found: {request.DataFilePath}",
                    "Please provide a valid path to a CSV file"));
            }

            // Create output directory if specified
            if (!string.IsNullOrEmpty(request.OutputDirectory) && !Directory.Exists(request.OutputDirectory))
            {
                Directory.CreateDirectory(request.OutputDirectory);
            }

            var modelId = Guid.NewGuid().ToString();
            var startTime = DateTime.UtcNow;

            var task = new AgentTask($"panel-{modelId}", AgentCapability.PanelDataEstimation)
                .WithParameter("dataFilePath", request.DataFilePath)
                .WithParameter("dependentVariable", request.DependentVariable)
                .WithParameter("independentVariables", request.IndependentVariables)
                .WithParameter("entityColumn", request.EntityColumn)
                .WithParameter("timeColumn", request.TimeColumn)
                .WithParameter("method", request.Method.ToString())
                .WithParameter("clusteredStandardErrors", request.ClusteredStandardErrors)
                .WithParameter("clusterColumn", request.ClusterColumn ?? request.EntityColumn)
                .WithParameter("includeTimeEffects", request.IncludeTimeEffects)
                .WithParameter("confidenceLevel", request.ConfidenceLevel)
                .WithParameter("outputDirectory", request.OutputDirectory ?? "");

            var result = await _panelEstimator.ExecuteAsync(task);

            if (!result.IsSuccess)
            {
                _logger.LogError("Panel estimation failed: {Error}", result.Error?.Message);
                return StatusCode(500, new ErrorResponse(
                    "EstimationFailed",
                    "Failed to estimate panel data model",
                    result.Error?.Message));
            }

            var duration = DateTime.UtcNow - startTime;

            // Extract results
            var response = new ModelResultResponse
            {
                ModelId = modelId,
                ModelName = request.ModelName ?? $"{request.Method}-{DateTime.UtcNow:yyyyMMdd-HHmmss}",
                ModelType = request.Method.ToString(),
                DependentVariable = request.DependentVariable,
                IndependentVariables = request.IndependentVariables,
                Observations = result.GetData<int>("observations"),
                RSquared = result.GetData<double>("rSquared"),
                AdjustedRSquared = result.GetData<double>("adjustedRSquared"),
                FStatistic = result.GetData<double>("fStatistic"),
                FStatisticPValue = result.GetData<double>("fStatisticPValue"),
                LogLikelihood = result.Data.ContainsKey("logLikelihood") ? result.GetData<double>("logLikelihood") : null,
                AIC = result.Data.ContainsKey("aic") ? result.GetData<double>("aic") : null,
                BIC = result.Data.ContainsKey("bic") ? result.GetData<double>("bic") : null,
                Coefficients = result.GetData<CoefficientEstimate[]>("coefficients") ?? Array.Empty<CoefficientEstimate>(),
                Duration = duration,
                Message = $"Successfully estimated {request.Method} model with R² = {result.GetData<double>("rSquared"):F4}"
            };

            // Add diagnostics if available
            if (result.Data.ContainsKey("diagnostics"))
            {
                response.Diagnostics = result.GetData<ModelDiagnostics>("diagnostics");
            }

            // Add file paths if available
            if (result.Data.ContainsKey("summaryPath"))
            {
                response.Files.SummaryPath = result.GetData<string>("summaryPath");
            }
            if (result.Data.ContainsKey("residualsPath"))
            {
                response.Files.ResidualsPath = result.GetData<string>("residualsPath");
            }
            if (result.Data.ContainsKey("predictionsPath"))
            {
                response.Files.PredictionsPath = result.GetData<string>("predictionsPath");
            }

            _logger.LogInformation("Panel model {ModelId} ({Method}) estimated successfully: R² = {RSquared:F4}",
                modelId, request.Method, response.RSquared);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error estimating panel data model");
            return StatusCode(500, new ErrorResponse(
                "InternalError",
                "An unexpected error occurred while estimating the model",
                ex.Message));
        }
    }

    /// <summary>
    /// Get model information by ID
    /// </summary>
    /// <param name="id">Model ID</param>
    /// <returns>Model results</returns>
    /// <response code="200">Model found</response>
    /// <response code="404">Model not found</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ModelResultResponse), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 404)]
    public ActionResult<ModelResultResponse> GetModelInfo(string id)
    {
        try
        {
            // TODO: Implement model storage and retrieval
            _logger.LogInformation("Retrieving model {ModelId}", id);

            return NotFound(new ErrorResponse(
                "NotImplemented",
                "Model retrieval not yet implemented",
                "This endpoint will be available in a future update"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving model");
            return StatusCode(500, new ErrorResponse(
                "InternalError",
                "An unexpected error occurred",
                ex.Message));
        }
    }

    /// <summary>
    /// List all estimated models
    /// </summary>
    /// <returns>List of model IDs and basic info</returns>
    /// <response code="200">List retrieved successfully</response>
    [HttpGet("list")]
    [ProducesResponseType(typeof(string[]), 200)]
    public ActionResult<string[]> ListModels()
    {
        try
        {
            _logger.LogInformation("Listing available models");

            // TODO: Implement model listing
            return Ok(Array.Empty<string>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing models");
            return StatusCode(500, new ErrorResponse(
                "InternalError",
                "An unexpected error occurred",
                ex.Message));
        }
    }
}
