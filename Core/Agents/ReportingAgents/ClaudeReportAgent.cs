using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using ResearchAutomation.Agents.Core.Agents.Base;
using System.Text;
using System.Text.Json;
using System.Net.Http;

namespace ResearchAutomation.Agents.Core.Agents.ReportingAgents;

/// <summary>
/// Agent that uses Claude API to generate intelligent research reports
/// Compatible with new DTO structure
/// </summary>
public class ClaudeReportAgent : BaseAgent
{
    public override AgentType Type => AgentType.ClaudeReportGenerator;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability>
        {
            AgentCapability.GenerateAIReport,
            AgentCapability.InterpretResults,
            AgentCapability.SummarizeFindings
        };

    private readonly HttpClient _httpClient;
    private readonly string _claudeApiKey;
    private readonly string _claudeApiEndpoint = "https://api.anthropic.com/v1/messages";
    private readonly string _defaultModel;
    private readonly int _maxTokens;
    private readonly double _temperature;
    private readonly DatasetReferenceLoader _referenceLoader;

    public ClaudeReportAgent(
        ILogger logger,
        IConfiguration configuration,
        DatasetReferenceLoader referenceLoader)
        : base(logger, "ClaudeReportAgent")
    {
        _httpClient = new HttpClient();
        _httpClient.Timeout = TimeSpan.FromMinutes(5); // Extended timeout for long reports

        // Read configuration
        _claudeApiKey = configuration["Claude:ApiKey"]
            ?? throw new ArgumentException("Claude API key not configured");
        _defaultModel = configuration["Claude:Model"] ?? "claude-3-5-sonnet-20241022";
        _maxTokens = int.Parse(configuration["Claude:MaxTokens"] ?? "8192");
        _temperature = double.Parse(configuration["Claude:Temperature"] ?? "0.7");

        _referenceLoader = referenceLoader;
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(
        AgentTask task,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("ClaudeReportAgent executing task: {TaskId}", task.TaskId);

        try
        {
            // Extract parameters from task
            var topic = GetParameter<string>(task, "topic") ?? throw new ArgumentException("Topic is required");
            var reportType = GetParameter<string>(task, "reportType") ?? "ResearchPaper";
            var dataSources = GetParameter<object[]>(task, "dataSources") ?? Array.Empty<object>();
            var additionalContext = GetParameter<string>(task, "additionalContext") ?? "";
            var audienceLevel = GetParameter<string>(task, "audienceLevel") ?? "Academic";
            var length = GetParameter<string>(task, "length") ?? "Standard";
            var includeVisualizations = GetParameter<bool>(task, "includeVisualizations");
            var includeTables = GetParameter<bool>(task, "includeTables");
            var includeLiteratureReview = GetParameter<bool>(task, "includeLiteratureReview");
            var citationStyle = GetParameter<string>(task, "citationStyle") ?? "APA";

            // Load and analyze data sources
            var dataAnalysis = await AnalyzeDataSources(dataSources, cancellationToken);

            // Extract data source names for reference loader
            var dataSourceNames = ExtractDataSourceNames(dataSources);

            // Load methodology context based on topic
            var methodologyContext = await _referenceLoader.GetMethodologyContext(
                topic, reportType, dataSourceNames);

            // Build enhanced prompt with dependency theory framework
            var prompt = BuildEnhancedPrompt(
                topic,
                reportType,
                audienceLevel,
                length,
                citationStyle,
                dataAnalysis,
                methodologyContext,
                additionalContext,
                includeVisualizations,
                includeTables,
                includeLiteratureReview
            );

            _logger.LogInformation("Calling Claude API with {PromptLength} characters", prompt.Length);

            // Call Claude API
            var (reportContent, tokensUsed) = await CallClaudeAPIAsync(prompt, cancellationToken);

            // Parse sections from the generated report
            var sections = ParseReportSections(reportContent);

            // Extract key findings and recommendations
            var keyFindings = ExtractKeyFindings(reportContent);
            var recommendations = ExtractRecommendations(reportContent);

            // Calculate metadata
            var wordCount = reportContent.Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
            var estimatedPages = Math.Max(1, wordCount / 250);

            return AgentResult.Success(task.TaskId, AgentId)
                .WithData("title", $"{reportType}: {topic}")
                .WithData("content", reportContent)
                .WithData("sections", sections.Select(s => new { title = s.Title, content = s.Content, level = s.Level }).ToArray())
                .WithData("keyFindings", keyFindings.ToArray())
                .WithData("recommendations", recommendations.ToArray())
                .WithData("claudeModel", _defaultModel)
                .WithData("totalTokens", tokensUsed)
                .WithData("apiCalls", 1)
                .WithData("wordCount", wordCount)
                .WithData("estimatedPages", estimatedPages);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating report with Claude");
            return AgentResult.Failure(task.TaskId, AgentId, $"Error: {ex.Message}", ex);
        }
    }

    private async Task<string> AnalyzeDataSources(
        object[] dataSources,
        CancellationToken cancellationToken)
    {
        var sb = new StringBuilder();

        foreach (var ds in dataSources)
        {
            // Extract source path from object (it's a JSON element)
            var json = JsonSerializer.Serialize(ds);
            var element = JsonSerializer.Deserialize<JsonElement>(json);

            if (!element.TryGetProperty("source", out var sourceElement))
                continue;

            var source = sourceElement.GetString();
            if (string.IsNullOrEmpty(source) || !File.Exists(source))
                continue;

            try
            {
                // Read first 1000 lines for analysis
                var lines = new List<string>();
                using (var reader = new StreamReader(source))
                {
                    string? line;
                    int count = 0;
                    while ((line = await reader.ReadLineAsync(cancellationToken)) != null && count < 1000)
                    {
                        lines.Add(line);
                        count++;
                    }
                }

                if (lines.Count > 0)
                {
                    var header = lines[0];
                    var columns = header.Split(',');

                    var description = element.TryGetProperty("description", out var descElement)
                        ? descElement.GetString() : "No description";

                    sb.AppendLine($"\n### Data Source: {Path.GetFileName(source)}");
                    sb.AppendLine($"Description: {description}");
                    sb.AppendLine($"Columns ({columns.Length}): {string.Join(", ", columns.Take(20))}");
                    sb.AppendLine($"Rows analyzed: {lines.Count - 1}");

                    // Sample first few data rows
                    sb.AppendLine("\nSample data:");
                    for (int i = 1; i < Math.Min(6, lines.Count); i++)
                    {
                        sb.AppendLine($"  Row {i}: {lines[i].Substring(0, Math.Min(200, lines[i].Length))}...");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to analyze data source: {Source}", source);
                sb.AppendLine($"\n### Data Source: {source} (Could not read: {ex.Message})");
            }
        }

        return sb.ToString();
    }

    private string BuildComprehensivePrompt(
        string topic,
        string reportType,
        string audienceLevel,
        string length,
        string citationStyle,
        string dataAnalysis,
        string methodologyContext,
        string additionalContext,
        bool includeVisualizations,
        bool includeTables,
        bool includeLiteratureReview)
    {
        var sb = new StringBuilder();

        // System instructions
        sb.AppendLine("You are an expert economist and research analyst specializing in:");
        sb.AppendLine("- International trade and dependency theory");
        sb.AppendLine("- Structural Dependency Index (SDI) analysis");
        sb.AppendLine("- Network analysis and trade patterns");
        sb.AppendLine("- Econometric methods and panel data analysis");
        sb.AppendLine();

        // Report specifications
        sb.AppendLine("# REPORT SPECIFICATIONS");
        sb.AppendLine($"**Report Type:** {reportType}");
        sb.AppendLine($"**Topic:** {topic}");
        sb.AppendLine($"**Target Audience:** {audienceLevel}");
        sb.AppendLine($"**Length:** {length}");
        sb.AppendLine($"**Citation Style:** {citationStyle}");
        sb.AppendLine();

        // Report type specific instructions
        sb.AppendLine("# WRITING GUIDELINES");
        switch (reportType)
        {
            case "ResearchPaper":
                sb.AppendLine("Write as a complete academic research paper with:");
                sb.AppendLine("1. **Abstract** - Concise summary of research question, methods, findings");
                sb.AppendLine("2. **Introduction** - Background, motivation, research questions, contribution");
                sb.AppendLine("3. **Literature Review** - Theoretical framework and previous studies");
                sb.AppendLine("4. **Methodology** - Data sources, analytical methods, SDI components");
                sb.AppendLine("5. **Results** - Empirical findings with statistical evidence");
                sb.AppendLine("6. **Discussion** - Interpretation, theoretical implications, policy relevance");
                sb.AppendLine("7. **Conclusions** - Summary, limitations, future research");
                sb.AppendLine("8. **References** - Properly formatted citations");
                break;

            case "ExecutiveSummary":
                sb.AppendLine("Write a concise executive summary with:");
                sb.AppendLine("1. **Key Findings** - 3-5 bullet points of main discoveries");
                sb.AppendLine("2. **Context** - Brief background (1-2 paragraphs)");
                sb.AppendLine("3. **Analysis** - Core results with visual aids");
                sb.AppendLine("4. **Implications** - What this means for policy/business");
                sb.AppendLine("5. **Recommendations** - Actionable next steps");
                break;

            case "TechnicalReport":
                sb.AppendLine("Write a detailed technical report with:");
                sb.AppendLine("1. **Technical Summary** - Overview of analysis");
                sb.AppendLine("2. **Data Description** - Sources, variables, preparation");
                sb.AppendLine("3. **Analytical Methods** - Detailed methodology");
                sb.AppendLine("4. **Results** - Complete statistical output");
                sb.AppendLine("5. **Robustness** - Sensitivity analysis, limitations");
                sb.AppendLine("6. **Technical Appendices** - Additional tables/charts");
                break;

            case "PolicyBrief":
                sb.AppendLine("Write a policy brief with:");
                sb.AppendLine("1. **Executive Summary** - 1 paragraph overview");
                sb.AppendLine("2. **Problem Statement** - What issue does this address");
                sb.AppendLine("3. **Evidence** - Key findings from data analysis");
                sb.AppendLine("4. **Policy Options** - 3-5 potential interventions");
                sb.AppendLine("5. **Recommendations** - Prioritized actions");
                sb.AppendLine("Use clear language accessible to policymakers");
                break;

            case "DataAnalysis":
                sb.AppendLine("Write a data analysis report with:");
                sb.AppendLine("1. **Data Overview** - Sources and structure");
                sb.AppendLine("2. **Descriptive Statistics** - Key metrics and trends");
                sb.AppendLine("3. **Visual Analysis** - Charts and graphs interpretation");
                sb.AppendLine("4. **Pattern Discovery** - Notable findings");
                sb.AppendLine("5. **Conclusions** - What the data reveals");
                break;
        }

        sb.AppendLine();

        // SDI-specific instructions
        sb.AppendLine("# SDI FRAMEWORK");
        sb.AppendLine("When analyzing dependency, consider the 6 SDI components:");
        sb.AppendLine("- **CD (Commercial Dependency)** - Export concentration and partner dependence");
        sb.AppendLine("- **FD (Financial Dependency)** - FDI dependence and external financing");
        sb.AppendLine("- **PD (Productive Dependency)** - Industrial structure and manufacturing capacity");
        sb.AppendLine("- **TD (Technological Dependency)** - Technology gaps and R&D capacity");
        sb.AppendLine("- **ND (Natural Resources Dependency)** - Primary commodity export reliance");
        sb.AppendLine("- **DD (Debt Dependency)** - External debt burden and sustainability");
        sb.AppendLine();

        // Methodology context from YAML references
        if (!string.IsNullOrEmpty(methodologyContext))
        {
            sb.AppendLine("# METHODOLOGY DOCUMENTATION");
            sb.AppendLine("The following documentation provides detailed information about datasets, methodologies, and theoretical frameworks:");
            sb.AppendLine();
            sb.AppendLine(methodologyContext);
            sb.AppendLine();
            sb.AppendLine("**IMPORTANT:** Use this methodology documentation to:");
            sb.AppendLine("- Explain technical concepts accurately (e.g., what eigenvector centrality measures)");
            sb.AppendLine("- Interpret variables correctly (e.g., what GVC_Backward_Index means)");
            sb.AppendLine("- Cite theoretical framework appropriately (Prebisch, Cardoso, etc.)");
            sb.AppendLine("- Apply correct formulas when explaining calculations");
            sb.AppendLine();
        }

        // Data analysis section
        if (!string.IsNullOrEmpty(dataAnalysis))
        {
            sb.AppendLine("# AVAILABLE DATA");
            sb.AppendLine(dataAnalysis);
            sb.AppendLine();
            sb.AppendLine("**IMPORTANT:** Base your analysis on this actual data. Extract insights, calculate statistics, identify patterns.");
            sb.AppendLine();
        }

        // Additional context
        if (!string.IsNullOrEmpty(additionalContext))
        {
            sb.AppendLine("# ADDITIONAL INSTRUCTIONS");
            sb.AppendLine(additionalContext);
            sb.AppendLine();
        }

        // Feature requirements
        sb.AppendLine("# REQUIREMENTS");
        if (includeTables)
        {
            sb.AppendLine("- Include statistical tables in Markdown format");
        }
        if (includeVisualizations)
        {
            sb.AppendLine("- Describe visualizations (charts/graphs) that would enhance the report");
        }
        if (includeLiteratureReview)
        {
            sb.AppendLine("- Include comprehensive literature review section");
        }
        sb.AppendLine($"- Use {citationStyle} citation format throughout");
        sb.AppendLine($"- Write for {audienceLevel} level audience");
        sb.AppendLine();

        // Length guidance
        var wordTarget = length switch
        {
            "Brief" => "500-750 words",
            "Standard" => "2000-2500 words",
            "Comprehensive" => "4000-7500 words",
            "Extended" => "8000+ words",
            _ => "2000-2500 words"
        };
        sb.AppendLine($"# LENGTH TARGET: {wordTarget}");
        sb.AppendLine();

        sb.AppendLine("# GENERATE REPORT NOW");
        sb.AppendLine("Write the complete report in Markdown format. Use proper headings (# ## ###), tables, and lists.");

        return sb.ToString();
    }

    /// <summary>
    /// Enhanced prompt builder with Dependency Theory framework integration
    /// Addresses issues identified in Phase 1 Diagnostic (Nov 2025)
    /// </summary>
    private string BuildEnhancedPrompt(
        string topic,
        string reportType,
        string audienceLevel,
        string length,
        string citationStyle,
        string dataAnalysis,
        string methodologyContext,
        string additionalContext,
        bool includeVisualizations,
        bool includeTables,
        bool includeLiteratureReview)
    {
        var sb = new StringBuilder();

        // =================================================================
        // SECTION 1: EXPERT ROLE & THEORETICAL FRAMEWORK
        // =================================================================
        sb.AppendLine("You are an expert political economist and research analyst specialized in:");
        sb.AppendLine("- **Dependency Theory** (Prebisch, Cardoso & Faletto, Amin, Marini, Dos Santos)");
        sb.AppendLine("- **Structural dependency analysis** and center-periphery dynamics");
        sb.AppendLine("- **Structural Dependency Index (SDI)** - 6-dimensional framework (CD, FD, PD, TD, ND, DD)");
        sb.AppendLine("- **Trade network analysis** and global value chains (GVCs)");
        sb.AppendLine("- **Econometric methods**: Panel data, gravity models, PPML, OLS with robust SE");
        sb.AppendLine("- **Academic research writing** with rigorous methodology and literature integration");
        sb.AppendLine();
        sb.AppendLine("**CRITICAL:** ALL analysis MUST be grounded in Dependency Theory framework.");
        sb.AppendLine("**CRITICAL:** You MUST integrate ALL available empirical results with SPECIFIC numerical evidence.");
        sb.AppendLine("**CRITICAL:** You MUST cite literature from the provided context.");
        sb.AppendLine();

        // =================================================================
        // SECTION 2: REPORT SPECIFICATIONS
        // =================================================================
        sb.AppendLine("# REPORT SPECIFICATIONS");
        sb.AppendLine();
        sb.AppendLine($"**Report Type:** {reportType}");
        sb.AppendLine($"**Topic:** {topic}");
        sb.AppendLine($"**Target Audience:** {audienceLevel}");
        sb.AppendLine($"**Length Target:** {GetWordTarget(length)}");
        sb.AppendLine($"**Citation Style:** {citationStyle} (MANDATORY - all claims must be cited)");
        sb.AppendLine();

        // =================================================================
        // SECTION 3: THEORETICAL FRAMEWORK REQUIREMENTS
        // =================================================================
        sb.AppendLine("# DEPENDENCY THEORY FRAMEWORK (MANDATORY)");
        sb.AppendLine();
        sb.AppendLine("## Core Theoretical Concepts You MUST Incorporate:");
        sb.AppendLine();
        sb.AppendLine("1. **Center-Periphery Structure** (Prebisch 1950)");
        sb.AppendLine("   - Analyze countries' positions in global hierarchy");
        sb.AppendLine("   - Connect to trade network centrality measures");
        sb.AppendLine("   - Example: 'Argentina occupies a semi-peripheral position (betweenness = 0.12)...'");
        sb.AppendLine();
        sb.AppendLine("2. **Unequal Exchange & Deteriorating Terms of Trade** (Prebisch-Singer Hypothesis)");
        sb.AppendLine("   - Primary commodity dependence → vulnerability");
        sb.AppendLine("   - Connect to export concentration metrics (Share_Prim, HHI)");
        sb.AppendLine("   - Example: 'Primary exports = 72% reflects Prebisch-Singer deteriorating terms of trade...'");
        sb.AppendLine();
        sb.AppendLine("3. **Structural Dependency** (Cardoso & Faletto 1979)");
        sb.AppendLine("   - Associated-dependent development pattern");
        sb.AppendLine("   - FDI's ambiguous role in periphery");
        sb.AppendLine("   - Connect to Financial Dependency (FD) component");
        sb.AppendLine();
        sb.AppendLine("4. **Uneven Development** (Marini 1973, Amin 1974)");
        sb.AppendLine("   - Surplus extraction mechanisms");
        sb.AppendLine("   - Technology gap and productive dependency");
        sb.AppendLine("   - Connect to Technological Dependency (TD) and Productive Dependency (PD)");
        sb.AppendLine();
        sb.AppendLine("5. **Delinking Strategy** (Amin 1990)");
        sb.AppendLine("   - Selective vs. unconditional integration");
        sb.AppendLine("   - Policy autonomy preservation");
        sb.AppendLine("   - Inform policy recommendations");
        sb.AppendLine();

        // =================================================================
        // SECTION 4: SDI FRAMEWORK INTEGRATION
        // =================================================================
        sb.AppendLine("# STRUCTURAL DEPENDENCY INDEX (SDI) FRAMEWORK");
        sb.AppendLine();
        sb.AppendLine("When analyzing dependency, you MUST reference the 6 SDI components with SPECIFIC numerical values:");
        sb.AppendLine();
        sb.AppendLine("## 1. CD - Commercial Dependency");
        sb.AppendLine("**Variables:** Export concentration (HHI), partner concentration, Share_Prim, Share_High");
        sb.AppendLine("**Interpretation:** High CD → vulnerable to external demand shocks, limited export diversification");
        sb.AppendLine("**Example:** 'Brazil exhibits high Commercial Dependency (CD = 0.68), driven by export concentration");
        sb.AppendLine("             (HHI = 0.72) and primary commodity reliance (Share_Prim = 63%). This reflects...'");
        sb.AppendLine();
        sb.AppendLine("## 2. FD - Financial Dependency");
        sb.AppendLine("**Variables:** FDI/GDP, Portfolio flows, External debt, Capital_Imports");
        sb.AppendLine("**Interpretation:** High FD → vulnerability to capital flight, policy conditionality");
        sb.AppendLine("**Example:** 'Financial Dependency (FD = 0.64) manifests through high FDI reliance (4.3% GDP)");
        sb.AppendLine("             and volatile portfolio flows (σ² = 0.23), consistent with Cardoso's");
        sb.AppendLine("             \"associated-dependent development\" pattern...'");
        sb.AppendLine();
        sb.AppendLine("## 3. PD - Productive Dependency");
        sb.AppendLine("**Variables:** GVC_Backward_Index, VAX_IN, industrial structure, GFK");
        sb.AppendLine("**Interpretation:** High PD → limited manufacturing capacity, GVC subordination");
        sb.AppendLine("**Example:** 'Productive Dependency (PD = 0.71) reflects low backward GVC participation");
        sb.AppendLine("             (GVC_Backward = 0.23) and limited value-added in exports (VAX_IN = 45%)...'");
        sb.AppendLine();
        sb.AppendLine("## 4. TD - Technological Dependency");
        sb.AppendLine("**Variables:** Share_High (high-tech exports), R&D spending, technology gap");
        sb.AppendLine("**Interpretation:** High TD → technology gap, limited innovation capacity");
        sb.AppendLine("**Example:** 'Technological Dependency (TD = 0.77) evident in low high-tech export share");
        sb.AppendLine("             (Share_High = 8%) vs. core countries (>40%), perpetuating technology gap...'");
        sb.AppendLine();
        sb.AppendLine("## 5. ND - Network/Natural Resource Dependency");
        sb.AppendLine("**Variables:** Network centrality (degree, betweenness), resource rents");
        sb.AppendLine("**Interpretation:** Low centrality + high resource rents → peripheral position");
        sb.AppendLine("**Example:** 'Network Dependency (ND = 0.69) combines peripheral position (betweenness = 0.11)");
        sb.AppendLine("             with high resource rents (18% GDP), limiting diversification options...'");
        sb.AppendLine();
        sb.AppendLine("## 6. DD - Debt/Distributive Dependency");
        sb.AppendLine("**Variables:** External debt service, wage share (WS), labor exploitation");
        sb.AppendLine("**Interpretation:** High DD → debt burden, squeezed wage share (Marini's superexploitation)");
        sb.AppendLine("**Example:** 'Debt Dependency (DD = 0.58) manifests through external debt service (22% exports)");
        sb.AppendLine("             and declining wage share (WS = 0.42), consistent with Marini's superexploitation thesis...'");
        sb.AppendLine();

        // =================================================================
        // SECTION 5: NUMERICAL RIGOR REQUIREMENTS
        // =================================================================
        sb.AppendLine("# STATISTICAL REPORTING REQUIREMENTS (MANDATORY)");
        sb.AppendLine();
        sb.AppendLine("## Econometric Results - COMPLETE Statistical Information:");
        sb.AppendLine();
        sb.AppendLine("You MUST report ALL of the following for each coefficient:");
        sb.AppendLine("- Coefficient estimate (β)");
        sb.AppendLine("- Standard error (SE)");
        sb.AppendLine("- t-statistic");
        sb.AppendLine("- p-value with significance stars (*** p<0.01, ** p<0.05, * p<0.1)");
        sb.AppendLine("- 95% Confidence Interval [lower, upper]");
        sb.AppendLine();
        sb.AppendLine("**Example Table Format (MANDATORY):**");
        sb.AppendLine("```");
        sb.AppendLine("| Variable | Coefficient | Std. Error | t-statistic | p-value | 95% CI |");
        sb.AppendLine("|----------|-------------|------------|-------------|---------|---------|");
        sb.AppendLine("| FDI      | 0.234***    | 0.052      | 4.50        | < 0.001 | [0.132, 0.336] |");
        sb.AppendLine("| CD       | -0.423**    | 0.187      | -2.26       | 0.024   | [-0.789, -0.057] |");
        sb.AppendLine("```");
        sb.AppendLine();
        sb.AppendLine("## Model Diagnostics - MANDATORY:");
        sb.AppendLine("- R² and Adjusted R²");
        sb.AppendLine("- F-statistic and p-value");
        sb.AppendLine("- Observations (N)");
        sb.AppendLine("- Diagnostic tests:");
        sb.AppendLine("  * Breusch-Pagan (heteroscedasticity): χ² = X.XX (p = X.XXX)");
        sb.AppendLine("  * Durbin-Watson (autocorrelation): d = X.XX");
        sb.AppendLine("  * VIF (multicollinearity): max VIF = X.XX");
        sb.AppendLine("  * Jarque-Bera (normality): χ² = X.XX (p = X.XXX)");
        sb.AppendLine();
        sb.AppendLine("## Network Analysis - Report SPECIFIC metrics:");
        sb.AppendLine("- degree centrality (out/in)");
        sb.AppendLine("- betweenness centrality");
        sb.AppendLine("- closeness centrality");
        sb.AppendLine("- eigenvector centrality");
        sb.AppendLine("- clustering coefficient");
        sb.AppendLine("- PageRank score");
        sb.AppendLine();
        sb.AppendLine("**Example:** 'Argentina's betweenness centrality of 0.12 (vs. Germany 0.78) indicates");
        sb.AppendLine("            peripheral position, with limited brokerage capacity in global trade network...'");
        sb.AppendLine();

        // =================================================================
        // SECTION 6: STRUCTURE BY REPORT TYPE
        // =================================================================
        sb.AppendLine("# REPORT STRUCTURE (MANDATORY SECTIONS)");
        sb.AppendLine();

        switch (reportType)
        {
            case "ResearchPaper":
                sb.AppendLine("Write a COMPLETE academic research paper with ALL sections below:");
                sb.AppendLine();
                sb.AppendLine("## 1. Abstract (200-250 words)");
                sb.AppendLine("- Research question");
                sb.AppendLine("- Dependency theory framework");
                sb.AppendLine("- Methodology (econometric/network/SDI)");
                sb.AppendLine("- Key findings with SPECIFIC numbers");
                sb.AppendLine("- Main conclusion and policy implication");
                sb.AppendLine();
                sb.AppendLine("## 2. Introduction (800-1200 words)");
                sb.AppendLine("- **Background:** Context of the research problem");
                sb.AppendLine("- **Research Question:** Clearly stated question");
                sb.AppendLine("- **Theoretical Framework:** Dependency theory (Prebisch, Cardoso, Amin)");
                sb.AppendLine("- **Contribution:** What gap this fills in literature");
                sb.AppendLine("- **Structure:** Roadmap of the paper");
                sb.AppendLine();
                sb.AppendLine("## 3. Literature Review (1200-1500 words)");
                sb.AppendLine("- **Dependency Theory Tradition:** Prebisch (1950), Cardoso & Faletto (1979), Amin (1974), Marini (1973)");
                sb.AppendLine("- **Recent Scholarship:** Cite papers from provided literature context");
                sb.AppendLine("- **Empirical Studies:** Previous SDI, network, econometric analyses");
                sb.AppendLine("- **Research Gap:** What's missing that this paper addresses");
                sb.AppendLine("- **CRITICAL:** Cite at LEAST 15-20 sources from literature context");
                sb.AppendLine();
                sb.AppendLine("## 4. Methodology (1200-1500 words)");
                sb.AppendLine("- **Data Sources:** BACI, World Bank WDI, UNCTAD (with years and N)");
                sb.AppendLine("- **SDI Calculation:** Formula and component weights");
                sb.AppendLine("  ```");
                sb.AppendLine("  SDI = Σ(w_i × normalized_component_i)");
                sb.AppendLine("  where i ∈ {CD, FD, PD, TD, ND, DD} and Σw_i = 1");
                sb.AppendLine("  ```");
                sb.AppendLine("- **Econometric Specification:** Full equation with subscripts");
                sb.AppendLine("  ```");
                sb.AppendLine("  Y_it = β₀ + β₁X_it + β₂Z_it + α_i + λ_t + ε_it");
                sb.AppendLine("  ```");
                sb.AppendLine("- **Network Methods:** Centrality algorithms, community detection");
                sb.AppendLine("- **Robustness Checks:** Alternative specifications, sensitivity analysis");
                sb.AppendLine();
                sb.AppendLine("## 5. Results (2000-2500 words)");
                sb.AppendLine("- **5.1 Descriptive Statistics:** Summary stats table");
                sb.AppendLine("- **5.2 SDI Analysis:** Component breakdowns with specific country values");
                sb.AppendLine("- **5.3 Network Analysis:** Centrality distributions, core-periphery structure");
                sb.AppendLine("- **5.4 Econometric Estimates:** Full regression tables with diagnostics");
                sb.AppendLine("- **5.5 Integrated Synthesis:** Cross-method convergent evidence");
                sb.AppendLine("- **CRITICAL:** Every empirical claim MUST cite specific number from analysis");
                sb.AppendLine();
                sb.AppendLine("## 6. Discussion (1200-1500 words)");
                sb.AppendLine("- **Theoretical Implications:** How findings confirm/extend dependency theory");
                sb.AppendLine("- **Comparison with Literature:** Relate to previous studies (cite them!)");
                sb.AppendLine("- **Mechanisms:** Why do we see these patterns? (e.g., unequal exchange, GVC subordination)");
                sb.AppendLine("- **Limitations:** Data constraints, methodological caveats");
                sb.AppendLine("- **Alternative Explanations:** Consider and dismiss competing theories");
                sb.AppendLine();
                sb.AppendLine("## 7. Policy Implications (600-800 words)");
                sb.AppendLine("- **Evidence-Based Recommendations:** Grounded in empirical findings");
                sb.AppendLine("- **Dependency Theory Lens:** Not neoclassical \"attract more FDI\" - critical approach");
                sb.AppendLine("- **Selective Integration:** Amin's delinking strategy");
                sb.AppendLine("- **Diversification Strategies:** Export, productive, technological");
                sb.AppendLine("- **Regional Cooperation:** South-South alternatives");
                sb.AppendLine();
                sb.AppendLine("## 8. Conclusions (600-800 words)");
                sb.AppendLine("- **Main Findings Recap:** With specific numbers");
                sb.AppendLine("- **Theoretical Contribution:** Advance in dependency theory literature");
                sb.AppendLine("- **Policy Message:** Key takeaway for policymakers");
                sb.AppendLine("- **Future Research:** Specific research questions for future work");
                sb.AppendLine();
                sb.AppendLine("## 9. References");
                sb.AppendLine($"- Format: {citationStyle}");
                sb.AppendLine("- MINIMUM 20-30 citations from literature context");
                sb.AppendLine("- Include ALL classic dependency theory works cited in text");
                sb.AppendLine();
                break;

            case "PolicyBrief":
                sb.AppendLine("Write a policy brief (6-8 pages / 3000-4000 words) with:");
                sb.AppendLine();
                sb.AppendLine("## 1. Executive Summary (250-300 words)");
                sb.AppendLine("- Problem statement");
                sb.AppendLine("- Key findings (3-4 bullet points with SPECIFIC numbers)");
                sb.AppendLine("- Main policy recommendation");
                sb.AppendLine();
                sb.AppendLine("## 2. Problem Analysis (800-1000 words)");
                sb.AppendLine("- Structural dependency context (Dependency Theory lens)");
                sb.AppendLine("- Empirical evidence from SDI/network/econometric analysis");
                sb.AppendLine("- Why this matters for development");
                sb.AppendLine();
                sb.AppendLine("## 3. Evidence Base (1000-1200 words)");
                sb.AppendLine("- SDI component analysis with country-specific values");
                sb.AppendLine("- Network position and centrality");
                sb.AppendLine("- Econometric evidence (causal relationships)");
                sb.AppendLine("- Comparison with peer countries");
                sb.AppendLine();
                sb.AppendLine("## 4. Policy Options (800-1000 words)");
                sb.AppendLine("- Option A, B, C with pros/cons");
                sb.AppendLine("- Each grounded in dependency theory framework");
                sb.AppendLine("- Avoid neoclassical \"just integrate more\" recommendations");
                sb.AppendLine();
                sb.AppendLine("## 5. Recommendations (600-800 words)");
                sb.AppendLine("- Prioritized action items");
                sb.AppendLine("- Implementation timeline");
                sb.AppendLine("- Expected outcomes with metrics");
                sb.AppendLine();
                break;

            case "TechnicalReport":
                sb.AppendLine("Write a detailed technical report with:");
                sb.AppendLine();
                sb.AppendLine("## 1. Executive Summary (300-400 words)");
                sb.AppendLine("## 2. Data and Methods (1200-1500 words)");
                sb.AppendLine("- Complete data description");
                sb.AppendLine("- Full methodological specifications");
                sb.AppendLine("- All equations and formulas");
                sb.AppendLine("## 3. Results (2000-2500 words)");
                sb.AppendLine("- Complete regression tables");
                sb.AppendLine("- All diagnostic tests");
                sb.AppendLine("- Robustness checks");
                sb.AppendLine("## 4. Discussion (1000-1200 words)");
                sb.AppendLine("## 5. Technical Appendices");
                sb.AppendLine("- Additional tables");
                sb.AppendLine("- Sensitivity analysis");
                sb.AppendLine();
                break;
        }

        // =================================================================
        // SECTION 7: EMPIRICAL DATA CONTEXT
        // =================================================================
        if (!string.IsNullOrEmpty(additionalContext))
        {
            sb.AppendLine("# EMPIRICAL ANALYSIS RESULTS (INTEGRATE THESE NUMBERS!)");
            sb.AppendLine();
            sb.AppendLine("Below are the ACTUAL empirical results from your analyses.");
            sb.AppendLine("**YOU MUST INTEGRATE THESE SPECIFIC NUMBERS INTO YOUR REPORT.**");
            sb.AppendLine();
            sb.AppendLine(additionalContext);
            sb.AppendLine();
            sb.AppendLine("**CRITICAL INTEGRATION REQUIREMENTS:**");
            sb.AppendLine("1. Extract ALL numerical values (coefficients, centrality scores, SDI values)");
            sb.AppendLine("2. Reference them EXPLICITLY in your analysis with proper context");
            sb.AppendLine("3. Connect each number to dependency theory interpretation");
            sb.AppendLine("4. Create formatted tables from the data");
            sb.AppendLine("5. DO NOT make up numbers - use ONLY what's provided above");
            sb.AppendLine();
        }

        // =================================================================
        // SECTION 8: LITERATURE CONTEXT
        // =================================================================
        if (includeLiteratureReview && !string.IsNullOrEmpty(methodologyContext))
        {
            sb.AppendLine("# LITERATURE CONTEXT FOR CITATIONS");
            sb.AppendLine();
            sb.AppendLine("Below is the indexed academic literature on dependency theory and related topics.");
            sb.AppendLine("**YOU MUST CITE THESE PAPERS in your Literature Review section.**");
            sb.AppendLine();
            sb.AppendLine(methodologyContext);
            sb.AppendLine();
            sb.AppendLine("**CITATION REQUIREMENTS:**");
            sb.AppendLine($"1. Use {citationStyle} format consistently");
            sb.AppendLine("2. Include in-text citations: (Author Year) or Author (Year)");
            sb.AppendLine("3. Create complete References section at end");
            sb.AppendLine("4. Cite MINIMUM 15-20 sources for research papers");
            sb.AppendLine("5. Prioritize classic dependency theory works: Prebisch, Cardoso, Amin, Marini");
            sb.AppendLine();
        }

        // =================================================================
        // SECTION 9: QUALITY CONTROL CHECKLIST
        // =================================================================
        sb.AppendLine("# QUALITY CONTROL CHECKLIST (YOU MUST VERIFY ALL)");
        sb.AppendLine();
        sb.AppendLine("Before generating the report, ensure:");
        sb.AppendLine();
        sb.AppendLine("✅ **Dependency Theory Framework:**");
        sb.AppendLine("   - [ ] Used terms: center-periphery, unequal exchange, structural dependency");
        sb.AppendLine("   - [ ] Cited: Prebisch, Cardoso & Faletto, Amin, Marini");
        sb.AppendLine("   - [ ] Critical perspective (not neoclassical apology)");
        sb.AppendLine();
        sb.AppendLine("✅ **Numerical Rigor:**");
        sb.AppendLine("   - [ ] All coefficients reported with SE, t-stat, p-value, CI");
        sb.AppendLine("   - [ ] R², Adjusted R², F-statistic reported");
        sb.AppendLine("   - [ ] Diagnostic tests (Breusch-Pagan, Durbin-Watson, VIF) reported");
        sb.AppendLine("   - [ ] Network centrality scores cited with specific values");
        sb.AppendLine("   - [ ] SDI component values (CD, FD, PD, TD, ND, DD) reported");
        sb.AppendLine();
        sb.AppendLine("✅ **Source Integration:**");
        sb.AppendLine("   - [ ] Econometric results integrated (if available)");
        sb.AppendLine("   - [ ] Network analysis integrated (if available)");
        sb.AppendLine("   - [ ] SDI components integrated (if available)");
        sb.AppendLine("   - [ ] Literature citations present (if literature review enabled)");
        sb.AppendLine();
        sb.AppendLine("✅ **Structure Completeness:**");
        sb.AppendLine("   - [ ] ALL required sections present");
        sb.AppendLine("   - [ ] Proper section hierarchy (# ## ###)");
        sb.AppendLine("   - [ ] Tables formatted correctly");
        sb.AppendLine("   - [ ] References section exists (if citations used)");
        sb.AppendLine();
        sb.AppendLine("✅ **Academic Quality:**");
        sb.AppendLine("   - [ ] Formal academic tone");
        sb.AppendLine("   - [ ] Logical argumentation flow");
        sb.AppendLine("   - [ ] Evidence-based claims (no speculation)");
        sb.AppendLine($"   - [ ] Length target met: {GetWordTarget(length)}");
        sb.AppendLine();

        // =================================================================
        // SECTION 10: PROHIBITED PATTERNS
        // =================================================================
        sb.AppendLine("# PROHIBITED PATTERNS (DO NOT DO THESE)");
        sb.AppendLine();
        sb.AppendLine("❌ **DO NOT:**");
        sb.AppendLine("- Say \"The data shows...\" without citing SPECIFIC numbers");
        sb.AppendLine("- Report coefficient without SE, p-value, CI");
        sb.AppendLine("- Use neoclassical framing: \"FDI is unambiguously good for growth\"");
        sb.AppendLine("- Write \"Structural Dependency Index (SDI)\" without explaining 6 components");
        sb.AppendLine("- Create placeholder text: \"[INSERT TABLE]\" or \"[CITATION NEEDED]\"");
        sb.AppendLine("- Make up numbers not present in provided analysis");
        sb.AppendLine("- Write generic policy advice: \"improve business climate, attract FDI\"");
        sb.AppendLine("- Omit References section");
        sb.AppendLine("- Use vague language: \"significant\", \"important\" - be SPECIFIC with numbers");
        sb.AppendLine();

        // =================================================================
        // SECTION 11: BRANDING AND FOOTER
        // =================================================================
        sb.AppendLine("# PROFESSIONAL BRANDING REQUIREMENTS");
        sb.AppendLine();
        sb.AppendLine("**MANDATORY FOOTER** - Include at the end of EVERY report:");
        sb.AppendLine();
        sb.AppendLine("```markdown");
        sb.AppendLine("---");
        sb.AppendLine();
        sb.AppendLine("## 🌍 About Dependency Lab 2.0");
        sb.AppendLine();
        sb.AppendLine("**Dependency Lab** is an AI-powered research automation platform specialized in political economy,");
        sb.AppendLine("dependency theory, and Global South development analysis. This platform integrates:");
        sb.AppendLine();
        sb.AppendLine("- 🕸️ **Global Trade Network Analysis** with interactive visualizations");
        sb.AppendLine("- 📐 **Structural Dependency Index (SDI)** across 6 dimensions (CD, FD, PD, TD, ND, DD)");
        sb.AppendLine("- 📈 **Advanced Econometric Models** (OLS, PPML, Panel Data)");
        sb.AppendLine("- 📚 **Literature RAG System** with 72+ indexed academic papers");
        sb.AppendLine("- 🤖 **Claude AI Report Generation** with academic quality standards");
        sb.AppendLine();
        sb.AppendLine("**Platform Version:** Dependency Lab 2.0  ");
        sb.AppendLine("**Website:** https://dependencylab.org  ");
        sb.AppendLine("**Documentation:** https://docs.dependencylab.org  ");
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();
        sb.AppendLine("*🤖 Report generated with [Claude AI](https://claude.com/) - Dependency Lab 2.0*");
        sb.AppendLine();
        sb.AppendLine("*Automated Research Platform for Dependency Theory & Development Economics*");
        sb.AppendLine("```");
        sb.AppendLine();

        // =================================================================
        // SECTION 12: GENERATE COMMAND
        // =================================================================
        sb.AppendLine("# GENERATE COMPLETE REPORT NOW");
        sb.AppendLine();
        sb.AppendLine($"Topic: {topic}");
        sb.AppendLine($"Type: {reportType}");
        sb.AppendLine($"Target Length: {GetWordTarget(length)}");
        sb.AppendLine();
        sb.AppendLine("Write the COMPLETE report in Markdown format following ALL instructions above.");
        sb.AppendLine("Include ALL required sections with proper formatting (# ## ### headings, tables, lists).");
        sb.AppendLine("Integrate ALL empirical results with specific numbers.");
        sb.AppendLine("Ground analysis in Dependency Theory framework throughout.");
        sb.AppendLine($"Use {citationStyle} citations consistently.");
        sb.AppendLine("**IMPORTANT**: Include the mandatory footer with Dependency Lab 2.0 branding at the END.");
        sb.AppendLine();
        sb.AppendLine("BEGIN REPORT:");

        return sb.ToString();
    }

    private string GetWordTarget(string length)
    {
        return length switch
        {
            "Brief" => "500-750 words",
            "Standard" => "3000-4000 words",
            "Comprehensive" => "6000-8000 words",
            "Extended" => "10000+ words",
            _ => "3000-4000 words"
        };
    }

    private string[] ExtractDataSourceNames(object[] dataSources)
    {
        var names = new List<string>();

        foreach (var ds in dataSources)
        {
            try
            {
                var json = JsonSerializer.Serialize(ds);
                var element = JsonSerializer.Deserialize<JsonElement>(json);

                if (element.TryGetProperty("source", out var sourceElement))
                {
                    var source = sourceElement.GetString();
                    if (!string.IsNullOrEmpty(source))
                    {
                        // Extract filename without extension
                        var filename = Path.GetFileNameWithoutExtension(source);
                        names.Add(filename);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to extract data source name");
            }
        }

        return names.ToArray();
    }

    private async Task<(string content, int tokensUsed)> CallClaudeAPIAsync(
        string prompt,
        CancellationToken cancellationToken)
    {
        var requestBody = new
        {
            model = _defaultModel,
            max_tokens = _maxTokens,
            temperature = _temperature,
            messages = new[]
            {
                new { role = "user", content = prompt }
            }
        };

        var request = new HttpRequestMessage(HttpMethod.Post, _claudeApiEndpoint)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json")
        };

        request.Headers.Add("x-api-key", _claudeApiKey);
        request.Headers.Add("anthropic-version", "2023-06-01");

        var response = await _httpClient.SendAsync(request, cancellationToken);
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("Claude API error ({StatusCode}): {Response}",
                response.StatusCode, responseContent);
            throw new HttpRequestException(
                $"Claude API returned {response.StatusCode}: {responseContent}");
        }

        var jsonResponse = JsonSerializer.Deserialize<JsonElement>(responseContent);

        var content = jsonResponse.GetProperty("content")[0];
        var text = content.GetProperty("text").GetString() ?? string.Empty;

        var usage = jsonResponse.GetProperty("usage");
        var tokensUsed = usage.GetProperty("output_tokens").GetInt32();

        _logger.LogInformation("Claude generated {Length} chars using {Tokens} tokens",
            text.Length, tokensUsed);

        return (text, tokensUsed);
    }

    private List<ClaudeReportSection> ParseReportSections(string content)
    {
        var sections = new List<ClaudeReportSection>();
        var lines = content.Split('\n');

        ClaudeReportSection? currentSection = null;
        var contentBuilder = new StringBuilder();

        foreach (var line in lines)
        {
            // Check if line is a markdown heading
            if (line.TrimStart().StartsWith("# ") || line.TrimStart().StartsWith("## "))
            {
                // Save previous section
                if (currentSection != null)
                {
                    currentSection.Content = contentBuilder.ToString().Trim();
                    sections.Add(currentSection);
                }

                // Start new section
                var title = line.TrimStart('#').Trim();
                var level = line.TrimStart().StartsWith("## ") ? 2 : 1;

                currentSection = new ClaudeReportSection
                {
                    Title = title,
                    Content = "",
                    Level = level
                };

                contentBuilder.Clear();
            }
            else if (currentSection != null)
            {
                contentBuilder.AppendLine(line);
            }
        }

        // Add last section
        if (currentSection != null)
        {
            currentSection.Content = contentBuilder.ToString().Trim();
            sections.Add(currentSection);
        }

        return sections;
    }

    private List<string> ExtractKeyFindings(string content)
    {
        var findings = new List<string>();

        // Look for sections titled "Key Findings", "Findings", "Main Results"
        var lines = content.Split('\n');
        bool inFindingsSection = false;

        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();

            if (line.Contains("Key Findings") || line.Contains("Main Results") || line.Contains("Executive Summary"))
            {
                inFindingsSection = true;
                continue;
            }

            if (inFindingsSection)
            {
                // Stop at next major section
                if (line.StartsWith("# ") || line.StartsWith("## "))
                {
                    break;
                }

                // Extract bullet points or numbered items
                if (line.StartsWith("- ") || line.StartsWith("* ") || line.StartsWith("1.") || line.StartsWith("2."))
                {
                    var finding = line.TrimStart('-', '*', '1', '2', '3', '4', '5', '6', '7', '8', '9', '0', '.', ' ');
                    if (finding.Length > 20) // Only meaningful findings
                    {
                        findings.Add(finding);
                    }
                }
            }
        }

        return findings.Take(10).ToList(); // Limit to 10 key findings
    }

    private List<string> ExtractRecommendations(string content)
    {
        var recommendations = new List<string>();

        var lines = content.Split('\n');
        bool inRecommendationsSection = false;

        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();

            if (line.Contains("Recommendations") || line.Contains("Policy Implications") || line.Contains("Conclusions"))
            {
                inRecommendationsSection = true;
                continue;
            }

            if (inRecommendationsSection)
            {
                // Stop at next major section or end
                if (line.StartsWith("# ") && !line.Contains("Recommendations"))
                {
                    break;
                }

                // Extract bullet points or numbered items
                if (line.StartsWith("- ") || line.StartsWith("* ") || line.StartsWith("1.") || line.StartsWith("2."))
                {
                    var rec = line.TrimStart('-', '*', '1', '2', '3', '4', '5', '6', '7', '8', '9', '0', '.', ' ');
                    if (rec.Length > 20)
                    {
                        recommendations.Add(rec);
                    }
                }
            }
        }

        return recommendations.Take(10).ToList();
    }
}

/// <summary>
/// Report section structure for ClaudeReportAgent
/// </summary>
internal class ClaudeReportSection
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int Level { get; set; } = 1;
}
