using Microsoft.Extensions.Logging;
using ResearchAutomation.Agents.Core.Agents.DataAgents;
using ResearchAutomation.Agents.Core.Agents.ModelingAgents;
using ResearchAutomation.Agents.Core.Agents.NetworkAgents;
using ResearchAutomation.Agents.Core.Agents.ReportingAgents;
using ResearchAutomation.Agents.Core.Agents.AnalysisAgents;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Keep property names as-is (don't convert to camelCase)
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Dependency Lab API",
        Version = "v1",
        Description = "REST API for Research Automation Agents Framework"
    });
});

// CORS configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Register all agents as singletons
builder.Services.AddSingleton<DataLoaderAgent>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<DataLoaderAgent>>();
    var agent = new DataLoaderAgent(logger);
    agent.InitializeAsync().Wait(); // Initialize agent on startup
    return agent;
});

builder.Services.AddSingleton<DescriptiveAnalyzerAgent>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<DescriptiveAnalyzerAgent>>();
    var agent = new DescriptiveAnalyzerAgent(logger);
    agent.InitializeAsync().Wait();
    return agent;
});

builder.Services.AddSingleton<CorrelationAnalyzerAgent>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<CorrelationAnalyzerAgent>>();
    var agent = new CorrelationAnalyzerAgent(logger);
    agent.InitializeAsync().Wait();
    return agent;
});

builder.Services.AddSingleton<BACIDataLoaderAgent>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<BACIDataLoaderAgent>>();
    return new BACIDataLoaderAgent(logger);
});

builder.Services.AddSingleton<CountryMappingAgent>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<CountryMappingAgent>>();
    return new CountryMappingAgent(logger);
});

builder.Services.AddSingleton<LallClassifierAgent>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<LallClassifierAgent>>();
    return new LallClassifierAgent(logger);
});

builder.Services.AddSingleton<TradeNetworkBuilderAgent>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<TradeNetworkBuilderAgent>>();
    return new TradeNetworkBuilderAgent(logger);
});

builder.Services.AddSingleton<CentralityCalculatorAgent>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<CentralityCalculatorAgent>>();
    return new CentralityCalculatorAgent(logger);
});

builder.Services.AddSingleton<StructuralClusteringAgent>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<StructuralClusteringAgent>>();
    return new StructuralClusteringAgent(logger);
});

builder.Services.AddSingleton<CommunityDetectionAgent>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<CommunityDetectionAgent>>();
    return new CommunityDetectionAgent(logger);
});

builder.Services.AddSingleton<TemporalNetworkAgent>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<TemporalNetworkAgent>>();
    return new TemporalNetworkAgent(logger);
});

builder.Services.AddSingleton<NetworkVisualizationAgent>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<NetworkVisualizationAgent>>();
    return new NetworkVisualizationAgent(logger);
});

builder.Services.AddSingleton<RExecutorAgent>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<RExecutorAgent>>();
    var agent = new RExecutorAgent(logger);
    agent.InitializeAsync().Wait(); // Initialize R environment on startup
    return agent;
});

builder.Services.AddSingleton<OLSEstimatorAgent>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<OLSEstimatorAgent>>();
    var rExecutor = sp.GetRequiredService<RExecutorAgent>();
    var agent = new OLSEstimatorAgent(logger, rExecutor);
    agent.InitializeAsync().Wait(); // Initialize agent on startup
    return agent;
});

builder.Services.AddSingleton<PanelDataEstimatorAgent>(sp =>
{
    var rExecutor = sp.GetRequiredService<RExecutorAgent>();
    var logger = sp.GetRequiredService<ILogger<PanelDataEstimatorAgent>>();
    return new PanelDataEstimatorAgent(rExecutor, logger);
});

builder.Services.AddSingleton<TableGeneratorAgent>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<TableGeneratorAgent>>();
    return new TableGeneratorAgent(logger);
});

builder.Services.AddSingleton<ChartGeneratorAgent>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<ChartGeneratorAgent>>();
    return new ChartGeneratorAgent(logger);
});

builder.Services.AddSingleton<HTMLReportAgent>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<HTMLReportAgent>>();
    var chartGen = sp.GetRequiredService<ChartGeneratorAgent>();
    var tableGen = sp.GetRequiredService<TableGeneratorAgent>();
    return new HTMLReportAgent(logger, chartGen, tableGen);
});

builder.Services.AddSingleton<DashboardBuilderAgent>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<DashboardBuilderAgent>>();
    return new DashboardBuilderAgent(logger);
});

// Register DatasetReferenceLoader for AI Reports
builder.Services.AddSingleton<DatasetReferenceLoader>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<DatasetReferenceLoader>>();
    return new DatasetReferenceLoader(logger);
});

// Register AnalysisContextRetrieverAgent for AI Reports
builder.Services.AddSingleton<AnalysisContextRetrieverAgent>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<AnalysisContextRetrieverAgent>>();
    var agent = new AnalysisContextRetrieverAgent(logger);
    agent.InitializeAsync().Wait(); // Initialize immediately on startup
    return agent;
});

builder.Services.AddSingleton<ClaudeReportAgent>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<ClaudeReportAgent>>();
    var configuration = sp.GetRequiredService<IConfiguration>();
    var referenceLoader = sp.GetRequiredService<DatasetReferenceLoader>();
    var agent = new ClaudeReportAgent(logger, configuration, referenceLoader);
    agent.InitializeAsync().Wait(); // Initialize immediately on startup
    return agent;
});

// Register CitationFormatterAgent for AI Reports
builder.Services.AddSingleton<CitationFormatterAgent>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<CitationFormatterAgent>>();
    var agent = new CitationFormatterAgent(logger);
    agent.InitializeAsync().Wait(); // Initialize immediately on startup
    return agent;
});

// Register LiteratureRAGAgent for AI Reports
builder.Services.AddSingleton<LiteratureRAGAgent>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<LiteratureRAGAgent>>();
    var configuration = sp.GetRequiredService<IConfiguration>();
    var serviceUrl = configuration["LiteratureRAG:ServiceUrl"] ?? "http://localhost:8000";
    var agent = new LiteratureRAGAgent(logger, serviceUrl);
    agent.InitializeAsync().Wait(); // Initialize immediately on startup
    return agent;
});

// Register MACRODATABASE Cache (CRITICAL for performance)
builder.Services.AddSingleton<ResearchAutomation.API.Services.MacroDatabaseCache>();

// SignalR for real-time updates (SPRINT 4)
builder.Services.AddSignalR();

var app = builder.Build();

// Load MACRODATABASE cache immediately on startup
var cache = app.Services.GetRequiredService<ResearchAutomation.API.Services.MacroDatabaseCache>();
await cache.LoadAsync();

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Dependency Lab API v1");
        c.RoutePrefix = string.Empty; // Swagger at root
    });
}

app.UseCors("AllowAll");
app.UseRouting();
app.UseAuthorization();

app.MapControllers();
// app.MapHub<AnalysisHub>("/hubs/analysis");  // Uncomment in SPRINT 4

Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
Console.WriteLine("║   DEPENDENCY LAB API - RESEARCH AUTOMATION AGENTS           ║");
Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
Console.WriteLine();
Console.WriteLine("✅ API is running at: http://localhost:6001");
Console.WriteLine("📄 Swagger UI available at: http://localhost:6001");
Console.WriteLine();
Console.WriteLine("🔧 Registered Agents:");
Console.WriteLine("   • Data Loaders (4 agents)");
Console.WriteLine("   • Analysis Agents (2 agents)");
Console.WriteLine("   • Network Analysis (6 agents)");
Console.WriteLine("   • Econometric Models (3 agents)");
Console.WriteLine("   • Reporting (7 agents)");
Console.WriteLine();

app.Run("http://localhost:6001");
