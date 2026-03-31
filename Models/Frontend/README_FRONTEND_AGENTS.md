# Frontend Agents - Sistema de Visualización JSON

Este documento describe los agentes de frontend y cómo utilizar las configuraciones JSON para generar visualizaciones, tablas, dashboards y reportes.

## Agentes Disponibles

### 1. ChartGeneratorAgent
Genera gráficos interactivos usando Plotly.js, Chart.js o ApexCharts a partir de configuraciones JSON.

**Capabilities:** `AgentCapability.GenerateCharts`

**Tipos de gráficos soportados:**
- Line (Líneas)
- Bar (Barras)
- Scatter (Dispersión)
- Pie / Donut (Circular)
- Area (Área)
- Heatmap (Mapa de calor)
- Box (Cajas)
- Histogram (Histograma)
- TimeSeries (Series temporales)
- Radar, Treemap, Sankey, Network

**Ejemplo de uso:**

```csharp
using ResearchAutomation.Agents.Models.Frontend;

// Cargar template predefinido
var chartConfig = TemplateLoader.LoadChartTemplate("timeseries-chart");

// Personalizar con datos reales
chartConfig.Title = "GDP Growth Over Time";
chartConfig.Data.Series[0].Name = "GDP";
chartConfig.Data.Series[0].Values = new List<double> { 2.1, 2.5, 3.0, 2.8, 3.2 };
chartConfig.Data.Categories = new List<string> { "2018", "2019", "2020", "2021", "2022" };

// Crear tarea para el agente
var task = new AgentTask("GenerateChart", AgentCapability.GenerateCharts)
    .WithParameter("chartConfig", chartConfig)
    .WithParameter("outputPath", "Results/Charts/gdp_growth.html");

// Ejecutar con el agente
var result = await chartGeneratorAgent.ExecuteTaskAsync(task);

// El resultado contiene:
// - chartCode: JavaScript generado
// - htmlOutput: HTML completo standalone
// - chartId: ID del gráfico generado
```

**Templates disponibles:**
- `timeseries-chart.json` - Para series temporales
- `correlation-heatmap.json` - Para matrices de correlación

---

### 2. TableGeneratorAgent
Genera tablas HTML con Bootstrap 5 y DataTables para funcionalidad avanzada.

**Capabilities:** `AgentCapability.GenerateTables`

**Características:**
- Ordenamiento y filtrado
- Búsqueda integrada
- Paginación configurable
- Exportación a CSV, Excel, PDF
- Responsive design
- Formato de datos (números, fechas, moneda, porcentajes)

**Ejemplo de uso:**

```csharp
// Cargar template de tabla de regresión
var tableConfig = TemplateLoader.LoadTableTemplate("regression-results-table");

// Agregar datos de resultados
tableConfig.Data = new List<Dictionary<string, object>>
{
    new() {
        { "variable", "GDP" },
        { "coefficient", 0.453 },
        { "std_error", 0.082 },
        { "t_statistic", 5.52 },
        { "p_value", 0.0001 },
        { "significance", "***" }
    },
    new() {
        { "variable", "FDI" },
        { "coefficient", 0.287 },
        { "std_error", 0.091 },
        { "t_statistic", 3.15 },
        { "p_value", 0.002 },
        { "significance", "**" }
    }
};

var task = new AgentTask("GenerateTable", AgentCapability.GenerateTables)
    .WithParameter("tableConfig", tableConfig)
    .WithParameter("outputPath", "Results/Tables/regression_results.html");

var result = await tableGeneratorAgent.ExecuteTaskAsync(task);
```

**Templates disponibles:**
- `regression-results-table.json` - Resultados econométricos

---

### 3. DashboardBuilderAgent
Construye dashboards interactivos combinando múltiples componentes (gráficos, tablas, métricas).

**Capabilities:** `AgentCapability.BuildDashboard`

**Componentes soportados:**
- Chart (Gráficos)
- Table (Tablas)
- Card (Tarjetas de información)
- Metric (Métricas numéricas)
- Text (Texto/Markdown)
- Image (Imágenes)
- Filter (Filtros interactivos)
- Button (Botones de acción)

**Ejemplo de uso:**

```csharp
// Cargar template de dashboard econométrico
var dashboardConfig = TemplateLoader.LoadDashboardTemplate("econometrics-dashboard");

// Personalizar título y descripción
dashboardConfig.Title = "FDI Impact Analysis Dashboard";
dashboardConfig.Description = "Comprehensive analysis of Foreign Direct Investment effects";

// Actualizar métricas
dashboardConfig.Components[0].Configuration = new { value = "0.87", label = "R²", icon = "bi-graph-up" };
dashboardConfig.Components[1].Configuration = new { value = "2,450", label = "N", icon = "bi-table" };

// Agregar filtros personalizados
dashboardConfig.Interactivity.Filters[0].Options = new List<string> {
    "United States", "China", "Germany", "Japan"
};

var task = new AgentTask("BuildDashboard", AgentCapability.BuildDashboard)
    .WithParameter("dashboardConfig", dashboardConfig)
    .WithParameter("outputPath", "Results/Dashboards/fdi_analysis.html");

var result = await dashboardBuilderAgent.ExecuteTaskAsync(task);
```

**Templates disponibles:**
- `econometrics-dashboard.json` - Dashboard completo de análisis econométrico

**Layout System:**
- Grid layout de 12 columnas (Bootstrap style)
- Posicionamiento flexible (row, col, width, height)
- Responsive breakpoints configurables

---

### 4. HTMLReportAgent
Genera reportes HTML profesionales con estructura de secciones, tabla de contenidos y exportación a PDF.

**Capabilities:** `AgentCapability.CompileReport`

**Características:**
- Cover page con branding
- Tabla de contenidos automática
- Resumen ejecutivo
- Secciones jerárquicas (niveles 1-3)
- Múltiples tipos de contenido (texto, tablas, gráficos, fórmulas)
- Soporte para LaTeX/MathJax
- Markdown integrado
- Exportación a PDF

**Ejemplo de uso:**

```csharp
// Cargar template de reporte
var reportConfig = TemplateLoader.LoadReportTemplate("research-report");

// Personalizar metadatos
reportConfig.Title = "Foreign Direct Investment and Economic Growth";
reportConfig.Subtitle = "A Panel Data Analysis of Emerging Markets";
reportConfig.Authors = new List<string> { "Dr. John Smith", "Dr. Jane Doe" };
reportConfig.Date = DateTime.Now;

// Agregar contenido a secciones existentes
var introSection = reportConfig.Sections[0]; // Section 1: Introduction
introSection.Content[0].Data = @"
This study examines the relationship between Foreign Direct Investment (FDI)
and economic growth in emerging markets over the period 2000-2020.
Using panel data techniques, we find a significant positive effect...
";

// Agregar nueva sección con resultados
var resultsSection = reportConfig.Sections[2]; // Section 3: Results
resultsSection.Content.Add(new ReportContent
{
    Type = ContentType.Chart,
    Title = "GDP Growth vs FDI Inflows",
    Order = 1
});

resultsSection.Content.Add(new ReportContent
{
    Type = ContentType.Table,
    Title = "Regression Results",
    Order = 2,
    Data = tableData // Datos de tabla
});

var task = new AgentTask("GenerateReport", AgentCapability.CompileReport)
    .WithParameter("reportConfig", reportConfig)
    .WithParameter("outputPath", "Results/Reports/final_report.html");

var result = await htmlReportAgent.ExecuteTaskAsync(task);
```

**Templates disponibles:**
- `research-report.json` - Estructura completa de reporte de investigación

**Tipos de contenido:**
- Text (Texto plano)
- Markdown (Markdown con sintaxis completa)
- Chart (Gráficos embebidos)
- Table (Tablas embebidas)
- Formula (Ecuaciones LaTeX)
- Code (Bloques de código)
- Alert (Cajas de alerta/advertencia)
- Quote (Citas)
- KeyValue (Pares clave-valor)
- Metric (Métricas destacadas)

---

## Flujo de Trabajo Completo

### Ejemplo: Generar Dashboard + Reporte de Análisis Econométrico

```csharp
using ResearchAutomation.Agents.Core.Agents.ReportingAgents;
using ResearchAutomation.Agents.Models.Frontend;

// 1. Generar gráfico de series temporales
var chartConfig = TemplateLoader.LoadChartTemplate("timeseries-chart");
chartConfig.Title = "GDP and FDI Trends";
chartConfig.Data.Series = new List<DataSeries>
{
    new() { Name = "GDP", Values = gdpData, Color = "#667eea" },
    new() { Name = "FDI", Values = fdiData, Color = "#764ba2" }
};

var chartTask = new AgentTask("Chart1", AgentCapability.GenerateCharts)
    .WithParameter("chartConfig", chartConfig)
    .WithParameter("outputPath", "Results/Charts/trends.html");

var chartResult = await chartGeneratorAgent.ExecuteTaskAsync(chartTask);

// 2. Generar tabla de resultados de regresión
var tableConfig = TemplateLoader.LoadTableTemplate("regression-results-table");
tableConfig.Data = regressionResults;

var tableTask = new AgentTask("Table1", AgentCapability.GenerateTables)
    .WithParameter("tableConfig", tableConfig)
    .WithParameter("outputPath", "Results/Tables/regression.html");

var tableResult = await tableGeneratorAgent.ExecuteTaskAsync(tableTask);

// 3. Construir dashboard interactivo
var dashboardConfig = TemplateLoader.LoadDashboardTemplate("econometrics-dashboard");
// ... personalizar con datos ...

var dashboardTask = new AgentTask("Dashboard1", AgentCapability.BuildDashboard)
    .WithParameter("dashboardConfig", dashboardConfig)
    .WithParameter("outputPath", "Results/Dashboards/analysis.html");

var dashboardResult = await dashboardBuilderAgent.ExecuteTaskAsync(dashboardTask);

// 4. Compilar reporte completo
var reportConfig = TemplateLoader.LoadReportTemplate("research-report");
reportConfig.Title = "Economic Analysis Report";
// ... agregar secciones con gráficos y tablas ...

var reportTask = new AgentTask("Report1", AgentCapability.CompileReport)
    .WithParameter("reportConfig", reportConfig)
    .WithParameter("outputPath", "Results/Reports/final_report.html");

var reportResult = await htmlReportAgent.ExecuteTaskAsync(reportTask);
```

---

## Personalización de Estilos

Todos los agentes soportan personalización completa de estilos mediante:

### 1. Paletas de colores
```json
"colorPalette": [
  "#667eea",  // Púrpura
  "#764ba2",  // Violeta
  "#f093fb",  // Rosa
  "#4facfe",  // Azul claro
  "#43e97b"   // Verde
]
```

### 2. Tipografía
```json
"typography": {
  "fontFamily": "Inter, system-ui, sans-serif",
  "baseFontSize": 16,
  "headingFont": "Inter, system-ui, sans-serif",
  "codeFont": "Fira Code, monospace",
  "lineHeight": 1.6
}
```

### 3. Temas
```json
"theme": {
  "primaryColor": "#667eea",
  "secondaryColor": "#764ba2",
  "accentColor": "#f093fb",
  "backgroundColor": "#ffffff",
  "textColor": "#212529"
}
```

### 4. CSS Personalizado
Todos los templates aceptan un campo `customCss` para estilos adicionales:

```json
"styling": {
  "customCss": ".my-class { color: red; }"
}
```

---

## Templates Predefinidos

### Templates de Gráficos
- `timeseries-chart.json` - Series temporales con múltiples líneas
- `correlation-heatmap.json` - Matriz de correlación con gradiente

### Templates de Tablas
- `regression-results-table.json` - Resultados de regresión econométrica

### Templates de Dashboards
- `econometrics-dashboard.json` - Dashboard completo con métricas, gráficos y tablas

### Templates de Reportes
- `research-report.json` - Estructura completa de reporte académico

---

## Creación de Templates Personalizados

Puedes crear y guardar tus propios templates:

```csharp
// Crear configuración personalizada
var customChart = new ChartConfiguration
{
    ChartType = ChartType.Bar,
    Title = "My Custom Chart",
    // ... más configuración ...
};

// Guardar como template
TemplateLoader.SaveTemplate("my-custom-chart", customChart);

// Usar después
var loaded = TemplateLoader.LoadChartTemplate("my-custom-chart");
```

---

## Integración con AgentBridgeController

Estos agentes de frontend se integran perfectamente con el sistema de orquestación:

```csharp
// En tu workflow de análisis
var workflow = new WorkflowDefinition
{
    Name = "Complete Analysis with Visualizations"
};

// Paso 1: Análisis de datos
workflow.Tasks.Add(new AgentTask("LoadData", AgentCapability.LoadCSV));
workflow.Tasks.Add(new AgentTask("Analyze", AgentCapability.DescriptiveStatistics));

// Paso 2: Generación de visualizaciones
workflow.Tasks.Add(new AgentTask("GenerateCharts", AgentCapability.GenerateCharts)
    .WithParameter("chartConfig", chartConfig));

workflow.Tasks.Add(new AgentTask("GenerateTables", AgentCapability.GenerateTables)
    .WithParameter("tableConfig", tableConfig));

// Paso 3: Dashboard y reporte
workflow.Tasks.Add(new AgentTask("BuildDashboard", AgentCapability.BuildDashboard));
workflow.Tasks.Add(new AgentTask("CompileReport", AgentCapability.CompileReport));

var result = await orchestrator.ExecuteWorkflowAsync(workflow);
```

---

## Ventajas del Sistema JSON

1. **Separación de lógica y presentación**: Los datos y la configuración visual están separados
2. **Reutilización**: Templates pueden ser reutilizados en múltiples análisis
3. **Versionamiento**: Fácil de versionar en Git
4. **Colaboración**: Diseñadores pueden crear templates sin tocar código
5. **Consistencia**: Todos los reportes mantienen la misma estética
6. **Programático**: Fácil de generar dinámicamente desde código
7. **Portabilidad**: JSON es universal y portable

---

## Próximos Pasos

1. Ver ejemplos completos en `/Workflows/Examples/`
2. Explorar templates disponibles en `/Models/Frontend/Templates/`
3. Leer documentación de integración en `INTEGRATION_PLAN.md`
4. Experimentar con diferentes tipos de visualizaciones

---

## Soporte

Para preguntas o soporte:
- Revisar documentación técnica en `/Docs/`
- Ver ejemplos de código en `/Tests/`
- Consultar el plan de integración completo en `INTEGRATION_PLAN.md`
