# PLAN DE TRABAJO - PRÓXIMAS SESIONES
## Dependency Lab 3.0 - Revisión y Mejoras Post-SMC

**Fecha creación:** 25 de marzo de 2026
**Basado en:** Sesión SMC completada + Revisión integral pendiente

---

## 📊 ESTADO ACTUAL DEL PROYECTO

### ✅ Completado (Actualizado 25/03/2026):

#### 1. SDI v2.0 ✅
- 681 observaciones completas (2001-2023)
- 30 países con datos completos
- PC1 explica 47.0% de varianza
- Archivos: `SDI_v2.0_PANEL.csv`, `SDI_v2.0_RANKING_2023.csv`

#### 2. ESR (Essential Social Reproduction) ✅
- **Cobertura:** 42 países, 1996-2023, 1,176 observaciones
- **Componentes (5):**
  1. Health (life_expectancy)
  2. Education expenditure
  3. Female labor force participation
  4. Maternal mortality ratio (inverted)
  5. Food sovereignty
- **Archivos:** `ESR_v2_panel.csv`

#### 3. CH (Currency Hierarchy) ✅
- **Cobertura:** 42 países, 1996-2023, 1,176 observaciones
- **Componentes (4):**
  1. fc_debt_inverted (Foreign Currency Debt)
  2. sdr_weight_norm (SDR basket weight)
  3. swap_access (Central Bank swap lines)
  4. fx_reserves_share_norm (FX reserves share)
- **Archivo:** `CH.csv`

#### 4. SMC (State Mediating Capacity) ✅ ACTUALIZADO HOY
- **Cobertura:** 42 países, 1996-2023, 11,544 observaciones
- **Componentes (5):** ⚠️ CAMBIO: antes 6, ahora 5
  1. SMC_mva (Manufacturing value added)
  2. SMC_gfcf_public (Public investment)
  3. SMC_kaopen (Capital controls - inverted)
  4. SMC_cbi (Central bank independence - inverted)
  5. SMC_fdi_regulation (FDI regulation)
  - ~~6. SMC_monetary_sov~~ ❌ ELIMINADO (25/03/2026)
- **PCA:** PC1 explica 42.6% varianza (mejoró de 37.9%)
- **Rankings actualizados:** China (0.715), Tailandia (0.554), India (0.531)
- **Archivo:** Integrado en `MACRODATABASE_V9_OFFICIAL.csv` ✅
- **Backend + Frontend:** Actualizados ✅

#### 5. DD (Development Differential) ✅
- Modulación con ESR_v2
- Archivo: `DD_adjusted_panel.csv`

#### 6. FD (Financial Dependency) ✅
- Usa deuda en moneda extranjera (fc_debt_ratio)
- Modulado por CH
- Archivo: `FD_adjusted_panel.csv`

### ⚠️ Problemas Conocidos:
1. **SMC_fdi_regulation** - Problema conceptual (OECD mide formal, no capacidad real)
2. **SDI Components Tab** - Obsoleto después de cambios SMC
3. **AI Reports** - No funciona correctamente, necesita RAG + cache
4. **12 países perdidos** - Sin datos CH/FD o incompletos

### ⏳ PENDIENTES CRÍTICOS (del 23/03/2026):

#### Alta Prioridad:
1. ❌ **Análisis comparativo SDI v1.5 vs v2.0**
   - Comparar rankings 2020 (último año común)
   - Scatter plot v1.5 vs v2.0
   - Identificar países que suben/bajan

2. ❌ **Visualizaciones SDI v2.0**
   - Mapas mundiales (SDI, FD_adj, DD_adj, CH, ESR, SMC)
   - Series temporales países clave
   - Rankings por dimensión
   - Scatter plots inter-componentes

3. ⚠️ **Documentación metodológica**
   - CH methodology (parcial)
   - SMC methodology (actualizar a 5 componentes)
   - Integración narrativa general

4. ❌ **Sistema AI Reports** (RAG + cache)

#### Media Prioridad:
5. ⏳ **Revisión tabs dashboard**
   - CH, ESR, DD, FD tabs
   - SDI Overview, Rankings, Time Series
   - Decisión sobre SDI Components tab

6. ❌ **Expansión geográfica** (opcional)
   - 12 países perdidos
   - Imputación/estimación datos faltantes

---

## 🎯 OBJETIVOS PRINCIPALES (CONSOLIDADO)

### TRACK 1: ANÁLISIS Y VISUALIZACIÓN (Publicación académica)
**Objetivo:** Completar análisis SDI v2.0 para publicación

1. ✅ **Análisis comparativo SDI v1.5 vs v2.0**
   - Comparar rankings, cambios metodológicos
   - Identificar países ganadores/perdedores

2. ✅ **Visualizaciones completas**
   - Mapas, series temporales, scatter plots
   - Rankings por dimensión

3. ✅ **Documentación metodológica**
   - Completar CH methodology
   - Actualizar SMC methodology (5 componentes)

### TRACK 2: PLATAFORMA WEB (Funcionalidad dashboard)
**Objetivo:** Asegurar que todos los tabs funcionen correctamente

4. ✅ **Revisión tabs dashboard**
   - Verificar CH, ESR, DD, FD, SDI Overview
   - Verificar Rankings, Time Series
   - Decisión SDI Components tab

5. ✅ **Sistema AI Reports con RAG + cache**
   - Arquitectura RAG para contexto académico
   - Cache de sesión y memoria
   - Integración con MACRODATABASE_V9

### TRACK 3: MEJORAS METODOLÓGICAS (Opcional/Futuro)
6. ⏳ **Resolver FDI regulation** (mediano plazo)
7. ⏳ **Expansión geográfica** (12 países perdidos)

---

# 🤖 PARTE 1: MEJORA DEL SISTEMA AI REPORTS

## 📋 ESTADO ACTUAL

### Arquitectura Actual (Limitada):
```
Frontend → Backend API → Claude API
                ↓
         (Sin contexto)
         (Sin memoria)
         (Sin fuentes académicas)
```

### Problemas Identificados:
1. **Sin conocimiento de la plataforma**: Claude no sabe qué datos/análisis están disponibles
2. **Sin memoria entre requests**: Cada informe es independiente
3. **Sin fuentes académicas**: No accede a papers/literatura
4. **Sin acceso a datos reales**: No puede consultar MACRODATABASE_V9
5. **Respuestas genéricas**: Sin contexto específico del proyecto

### Endpoint Actual:
- `POST /api/Report/generate`
- Parámetros: Topic, ReportType, NetworkId, SDIId, ModelIds
- Problema: No existe backend implementado (controlador faltante)

---

## 🏗️ ARQUITECTURA PROPUESTA: RAG + CACHE

### Componentes del Sistema:

```
┌─────────────────────────────────────────────────────────────┐
│                    DEPENDENCY LAB 3.0                        │
│                   AI REPORTS SYSTEM v2.0                     │
└─────────────────────────────────────────────────────────────┘

┌──────────────┐
│   FRONTEND   │ (Usuario solicita informe)
└──────┬───────┘
       │
       ▼
┌──────────────────────────────────────────────────────────────┐
│  BACKEND API (.NET 8.0)                                      │
│  ┌────────────────────────────────────────────────────────┐ │
│  │ ReportController.cs                                     │ │
│  │  - GenerateReport(ReportRequest)                       │ │
│  │  - GetReportStatus(reportId)                           │ │
│  │  - ListReports()                                       │ │
│  └────────────────────────────────────────────────────────┘ │
│                           ▼                                  │
│  ┌────────────────────────────────────────────────────────┐ │
│  │ ORCHESTRATOR SERVICE                                    │ │
│  │  1. Extrae contexto de cache                           │ │
│  │  2. Consulta RAG                                        │ │
│  │  3. Genera prompts enriquecidos                        │ │
│  │  4. Llama a Claude API                                 │ │
│  │  5. Almacena resultado en cache                        │ │
│  └────────────────────────────────────────────────────────┘ │
└──────────────────────────────────────────────────────────────┘
       │                    │                    │
       ▼                    ▼                    ▼
┌─────────────┐    ┌──────────────┐    ┌──────────────────┐
│   CACHE     │    │  RAG SYSTEM  │    │   CLAUDE API     │
│  (Redis)    │    │  (Semantic)  │    │  (Anthropic)     │
└─────────────┘    └──────────────┘    └──────────────────┘
       │                    │
       ▼                    ▼
┌─────────────────────────────────────────────────────────┐
│             DATA SOURCES (Knowledge Base)                │
│  1. MACRODATABASE_V9 (CSV)                              │
│  2. Metodología SDI v2.0 (Markdown docs)                │
│  3. Literatura académica (PDFs/papers)                   │
│  4. Análisis previos (cached reports)                   │
│  5. Resultados visualizaciones (JSON)                   │
└─────────────────────────────────────────────────────────┘
```

---

## 🔧 COMPONENTE 1: SISTEMA RAG (Retrieval-Augmented Generation)

### Objetivo:
Proporcionar contexto relevante a Claude desde la base de conocimiento del proyecto

### Tecnologías Sugeridas:

**Opción A - Simple (Inicio rápido):**
- **Semantic Kernel** (Microsoft, .NET nativo)
- Embeddings: OpenAI `text-embedding-3-small` o Azure OpenAI
- Vector store: In-memory o SQLite con vectores

**Opción B - Producción (Más robusto):**
- **LangChain .NET** o **Kernel Memory**
- Embeddings: OpenAI o Claude embeddings (cuando disponibles)
- Vector store: **Qdrant** (open source) o **Pinecone** (cloud)
- Document loaders: PDF, CSV, Markdown

### Estructura de Knowledge Base:

```
knowledge_base/
├── methodology/
│   ├── SDI_v2.0_methodology.md
│   ├── CH_methodology.md
│   ├── ESR_methodology.md
│   ├── SMC_methodology.md (5 componentes)
│   ├── DD_methodology.md
│   └── FD_methodology.md
│
├── data_dictionary/
│   ├── MACRODATABASE_V9_schema.md
│   ├── variables_CH.md
│   ├── variables_ESR.md
│   └── variables_SMC.md
│
├── literature/
│   ├── papers/
│   │   ├── Kvangraven_2021_dependency.pdf
│   │   ├── Saad-Filho_structuralism.pdf
│   │   └── ... (más papers)
│   └── summaries/
│       └── literature_index.md
│
├── previous_analyses/
│   ├── network_analysis_template.md
│   ├── panel_regression_template.md
│   └── descriptive_stats_template.md
│
└── platform_context/
    ├── available_endpoints.md
    ├── visualization_capabilities.md
    └── data_coverage.md
```

### Proceso de Indexación:

1. **Chunking:** Dividir documentos en fragmentos semánticos (512-1024 tokens)
2. **Embedding:** Generar vectores para cada chunk
3. **Metadata:** Añadir metadatos (tipo documento, fecha, relevancia)
4. **Storage:** Almacenar en vector database

### Proceso de Retrieval:

```csharp
// Pseudocódigo
public async Task<List<Chunk>> RetrieveRelevantContext(string query, int topK = 5)
{
    // 1. Generar embedding de la query
    var queryEmbedding = await embeddings.GenerateEmbedding(query);

    // 2. Búsqueda semántica
    var results = await vectorStore.SimilaritySearch(
        queryEmbedding,
        topK,
        filter: new { category = "methodology" } // opcional
    );

    // 3. Reranking (opcional pero recomendado)
    var reranked = await Rerank(results, query);

    return reranked;
}
```

---

## 💾 COMPONENTE 2: SISTEMA DE CACHE (Memoria de Sesión)

### Objetivo:
Mantener contexto de la sesión del usuario y reutilizar análisis previos

### Capas de Cache:

#### 1. **Session Cache** (Redis o In-Memory)
Duración: Mientras dure la sesión del usuario

```json
{
  "sessionId": "user_123_20260325",
  "created": "2026-03-25T10:00:00Z",
  "lastActivity": "2026-03-25T10:45:00Z",
  "context": {
    "selectedCountries": ["CHN", "BRA", "IND", "MEX"],
    "selectedYear": 2023,
    "currentTab": "AI_Reports",
    "recentVisualizations": [
      {
        "type": "SMC_radar",
        "countries": ["CHN", "BRA", "IND"],
        "timestamp": "2026-03-25T10:30:00Z",
        "data": { /* snapshot de datos */ }
      }
    ],
    "recentAnalyses": [
      {
        "type": "descriptive_stats",
        "variables": ["SMC_index", "CH_debt"],
        "result": { /* resultados cacheados */ }
      }
    ]
  }
}
```

#### 2. **Platform State Cache**
Datos que el usuario ha explorado en la plataforma

```json
{
  "userId": "emiliano_123",
  "platformState": {
    "viewedCountries": ["CHN", "BRA", "IND", "MEX", "ARG"],
    "exploredTabs": ["SMC", "CH", "AI_Reports"],
    "generatedReports": [
      {
        "reportId": "rpt_001",
        "topic": "State Mediating Capacity in BRICS",
        "generated": "2026-03-25T09:00:00Z",
        "summary": "Analysis of SMC trends..."
      }
    ],
    "bookmarkedVisualizations": [],
    "preferences": {
      "citationStyle": "APA",
      "reportLength": "medium",
      "includeVisualizations": true
    }
  }
}
```

#### 3. **Report Generation Cache**
Resultados de informes previos

```json
{
  "reportId": "rpt_001",
  "topic": "State Mediating Capacity in BRICS",
  "generated": "2026-03-25T09:00:00Z",
  "metadata": {
    "wordCount": 3500,
    "tokensUsed": 12000,
    "claudeModel": "claude-3-5-sonnet-20241022",
    "generationTime": "45s"
  },
  "content": "# State Mediating Capacity in BRICS...",
  "keyFindings": [
    "China has highest SMC (0.715)",
    "Brazil shows declining trend..."
  ],
  "sourcesUsed": [
    "MACRODATABASE_V9:2023",
    "Kvangraven_2021",
    "SMC_PCA_variance.csv"
  ],
  "relatedReports": ["rpt_002", "rpt_003"]
}
```

### Estrategia de Cache:

```csharp
// Pseudocódigo
public class CacheStrategy
{
    // 1. Verificar si existe informe similar reciente
    public async Task<CachedReport?> CheckSimilarReport(string topic, TimeSpan maxAge)
    {
        var cacheKey = GenerateCacheKey(topic);
        var cached = await cache.GetAsync<CachedReport>(cacheKey);

        if (cached != null && (DateTime.Now - cached.Generated) < maxAge)
        {
            return cached;
        }
        return null;
    }

    // 2. Almacenar nuevo informe
    public async Task CacheReport(Report report)
    {
        var cacheKey = GenerateCacheKey(report.Topic);
        await cache.SetAsync(cacheKey, report, expiration: TimeSpan.FromDays(7));

        // También indexar en vector store para búsqueda semántica
        await vectorStore.Index(report);
    }

    // 3. Recuperar contexto de sesión
    public async Task<SessionContext> GetSessionContext(string sessionId)
    {
        var context = await cache.GetAsync<SessionContext>($"session:{sessionId}");
        return context ?? new SessionContext();
    }
}
```

---

## 🎨 COMPONENTE 3: PROMPT ENGINEERING CON CONTEXTO

### Estructura del Prompt Enriquecido:

```markdown
# SYSTEM PROMPT (Fijo)

You are an academic research assistant specialized in political economy, dependency theory, and development studies. You work with the DEPENDENCY LAB platform, which analyzes structural dependency using the SDI v2.0 methodology.

## Your Capabilities:
- Access to MACRODATABASE_V9 (1995-2023, 130+ countries, 100+ variables)
- Knowledge of SDI v2.0 components: CH, ESR, SMC, DD, FD
- Understanding of dependency theory (Prebisch, Marini, Kvangraven, Saad-Filho)
- Ability to interpret panel data, network analysis, and PCA results

## Your Task:
Generate rigorous academic reports that:
1. Ground analysis in dependency theory
2. Use empirical evidence from MACRODATABASE_V9
3. Cite academic literature appropriately
4. Include statistical evidence where relevant
5. Acknowledge limitations and data gaps

---

# USER REQUEST

Topic: {{TOPIC}}
Report Type: {{REPORT_TYPE}}
Length: {{LENGTH}}
Citation Style: {{CITATION_STYLE}}
Audience Level: {{AUDIENCE_LEVEL}}

---

# PLATFORM CONTEXT (from Cache)

## Current User Session:
{{SESSION_CONTEXT}}

## Recent User Activity:
The user has recently explored:
- Countries: {{SELECTED_COUNTRIES}}
- Visualizations: {{RECENT_VISUALIZATIONS}}
- Analyses performed: {{RECENT_ANALYSES}}

## Previous Reports by User:
{{RELATED_REPORTS_SUMMARY}}

---

# KNOWLEDGE BASE CONTEXT (from RAG)

## Relevant Methodology:
{{RETRIEVED_METHODOLOGY}}

## Relevant Data Dictionary:
{{RETRIEVED_DATA_SCHEMA}}

## Relevant Literature:
{{RETRIEVED_PAPERS}}

## Similar Previous Analyses:
{{SIMILAR_ANALYSES}}

---

# DATA CONTEXT

## Available Data for Analysis:
{{DATA_AVAILABILITY}}

## Key Statistics (if requested):
{{DESCRIPTIVE_STATS}}

## Suggested Visualizations:
{{VISUALIZATION_SUGGESTIONS}}

---

# INSTRUCTIONS

Please generate a {{LENGTH}} academic {{REPORT_TYPE}} on "{{TOPIC}}" that:

1. **Introduction (15%)**
   - Contextualize within dependency theory
   - State research question clearly
   - Preview key findings

2. **Theoretical Framework (20%)**
   - Ground in dependency literature
   - Reference SDI v2.0 methodology
   - Cite: {{SUGGESTED_CITATIONS}}

3. **Empirical Analysis (40%)**
   - Use data from MACRODATABASE_V9
   - Present statistics/visualizations
   - Interpret results rigorously

4. **Discussion (20%)**
   - Connect to broader literature
   - Acknowledge limitations
   - Policy implications

5. **Conclusion (5%)**
   - Summarize key findings
   - Future research directions

## Format Requirements:
- Use Markdown formatting
- Include proper {{CITATION_STYLE}} citations
- Add data tables if relevant
- Suggest visualizations for key findings

## Academic Standards:
- Avoid overgeneralizations
- Acknowledge data limitations
- Maintain critical perspective
- Ground claims in evidence
```

---

## 📊 COMPONENTE 4: FLUJO DE GENERACIÓN

### Proceso Completo:

```
1. USER REQUEST
   ↓
2. EXTRACT SESSION CONTEXT (Cache)
   - ¿Qué ha explorado el usuario?
   - ¿Qué informes previos ha generado?
   - ¿Qué visualizaciones ha visto?
   ↓
3. SEMANTIC SEARCH (RAG)
   - Buscar metodología relevante
   - Buscar papers académicos
   - Buscar análisis similares previos
   ↓
4. DATA QUERY (si aplica)
   - Consultar MACRODATABASE_V9
   - Calcular estadísticas descriptivas
   - Preparar datos para visualización
   ↓
5. CONSTRUCT ENRICHED PROMPT
   - System prompt + contexto
   - RAG results
   - Session context
   - Data context
   ↓
6. CALL CLAUDE API
   - Model: claude-3-5-sonnet-20241022
   - Max tokens: 8000-16000
   - Temperature: 0.3 (más determinista)
   ↓
7. POST-PROCESS RESPONSE
   - Validar formato Markdown
   - Extraer key findings
   - Generar metadata
   ↓
8. CACHE RESULT
   - Almacenar informe completo
   - Indexar para futuras búsquedas
   - Actualizar session context
   ↓
9. RETURN TO USER
```

---

## 🛠️ IMPLEMENTACIÓN TÉCNICA

### Stack Tecnológico Propuesto:

#### Backend (.NET 8.0):
```
ResearchAutomation.API/
├── Controllers/
│   └── ReportController.cs          (Endpoints)
├── Services/
│   ├── ReportOrchestrator.cs        (Lógica principal)
│   ├── RAGService.cs                (Semantic search)
│   ├── CacheService.cs              (Redis/Memory)
│   ├── ClaudeApiService.cs          (Anthropic API)
│   └── DataQueryService.cs          (MACRODATABASE_V9)
├── Models/
│   ├── ReportRequest.cs
│   ├── ReportResponse.cs
│   ├── SessionContext.cs
│   └── KnowledgeChunk.cs
└── Infrastructure/
    ├── VectorStore/
    │   └── QdrantClient.cs
    └── Cache/
        └── RedisCache.cs
```

#### Dependencias NuGet:
```xml
<!-- Claude API -->
<PackageReference Include="Anthropic.SDK" Version="latest" />

<!-- Semantic Kernel (RAG) -->
<PackageReference Include="Microsoft.SemanticKernel" Version="1.0.0" />
<PackageReference Include="Microsoft.SemanticKernel.Connectors.OpenAI" Version="1.0.0" />

<!-- Vector Store -->
<PackageReference Include="Qdrant.Client" Version="latest" />
<!-- O alternativa: -->
<PackageReference Include="Microsoft.SemanticKernel.Connectors.Memory.Qdrant" Version="latest" />

<!-- Cache -->
<PackageReference Include="StackExchange.Redis" Version="2.7.0" />
<PackageReference Include="Microsoft.Extensions.Caching.StackExchangeRedis" Version="8.0.0" />

<!-- Document Processing -->
<PackageReference Include="UglyToad.PdfPig" Version="latest" /> <!-- PDF parsing -->
<PackageReference Include="Markdig" Version="latest" /> <!-- Markdown processing -->
```

### Configuración (appsettings.json):

```json
{
  "Anthropic": {
    "ApiKey": "${ANTHROPIC_API_KEY}",
    "Model": "claude-3-5-sonnet-20241022",
    "MaxTokens": 16000,
    "Temperature": 0.3
  },
  "OpenAI": {
    "ApiKey": "${OPENAI_API_KEY}",
    "EmbeddingModel": "text-embedding-3-small"
  },
  "VectorStore": {
    "Provider": "Qdrant",
    "Url": "http://localhost:6333",
    "CollectionName": "dependency_lab_knowledge"
  },
  "Cache": {
    "Provider": "Redis",
    "ConnectionString": "localhost:6379",
    "SessionExpirationMinutes": 60,
    "ReportExpirationDays": 7
  },
  "KnowledgeBase": {
    "Path": "./knowledge_base",
    "AutoIndexOnStartup": true,
    "ChunkSize": 512,
    "ChunkOverlap": 50
  }
}
```

---

## 📝 EJEMPLO DE CÓDIGO: ReportOrchestrator

```csharp
public class ReportOrchestrator
{
    private readonly RAGService _rag;
    private readonly CacheService _cache;
    private readonly ClaudeApiService _claude;
    private readonly DataQueryService _dataQuery;

    public async Task<ReportResponse> GenerateReport(ReportRequest request, string sessionId)
    {
        // 1. Verificar cache de informes similares
        var cached = await _cache.CheckSimilarReport(request.Topic, TimeSpan.FromHours(24));
        if (cached != null && !request.ForceRegenerate)
        {
            return new ReportResponse
            {
                Content = cached.Content,
                FromCache = true,
                Metadata = cached.Metadata
            };
        }

        // 2. Recuperar contexto de sesión
        var sessionContext = await _cache.GetSessionContext(sessionId);

        // 3. Búsqueda semántica en knowledge base
        var ragResults = await _rag.RetrieveRelevantContext(
            query: request.Topic,
            topK: 10,
            filters: new[] { "methodology", "literature", "data_dictionary" }
        );

        // 4. Consultar datos si es necesario
        DataContext? dataContext = null;
        if (request.IncludeDataAnalysis)
        {
            dataContext = await _dataQuery.GetRelevantData(
                countries: sessionContext.SelectedCountries,
                year: sessionContext.SelectedYear,
                variables: InferRelevantVariables(request.Topic)
            );
        }

        // 5. Construir prompt enriquecido
        var enrichedPrompt = BuildEnrichedPrompt(
            request: request,
            sessionContext: sessionContext,
            ragResults: ragResults,
            dataContext: dataContext
        );

        // 6. Llamar a Claude API
        var response = await _claude.GenerateReport(enrichedPrompt);

        // 7. Post-procesar y extraer metadata
        var processedReport = PostProcessReport(response);

        // 8. Cachear resultado
        await _cache.CacheReport(new CachedReport
        {
            Topic = request.Topic,
            Content = processedReport.Content,
            Metadata = processedReport.Metadata,
            Generated = DateTime.UtcNow,
            SourcesUsed = ragResults.Select(r => r.Source).ToList()
        });

        // 9. Actualizar contexto de sesión
        await _cache.UpdateSessionContext(sessionId, new SessionUpdate
        {
            LastReport = processedReport.Metadata.ReportId,
            Timestamp = DateTime.UtcNow
        });

        return processedReport;
    }
}
```

---

## 🚀 PLAN DE IMPLEMENTACIÓN (Fases)

### FASE 1: Infraestructura Base (1-2 días)
**Objetivo:** Preparar componentes básicos

**Tareas:**
1. ✅ Instalar y configurar Qdrant (vector store)
   ```bash
   docker run -p 6333:6333 qdrant/qdrant
   ```

2. ✅ Instalar y configurar Redis (cache)
   ```bash
   docker run -p 6379:6379 redis:alpine
   ```

3. ✅ Crear estructura del backend:
   - ReportController.cs
   - Services base (interfaces)
   - Models/DTOs

4. ✅ Configurar Anthropic SDK
   - API key en environment variables
   - Test básico de conexión

**Entregable:** Backend con estructura básica + infraestructura running

---

### FASE 2: Sistema RAG Básico (2-3 días)
**Objetivo:** Implementar búsqueda semántica sobre documentación

**Tareas:**
1. ✅ Crear knowledge base inicial:
   ```
   knowledge_base/
   ├── methodology/
   │   ├── SDI_v2.0_methodology.md
   │   ├── CH_methodology.md
   │   ├── ESR_methodology.md
   │   └── SMC_methodology.md
   └── data_dictionary/
       └── MACRODATABASE_V9_schema.md
   ```

2. ✅ Implementar document chunking:
   - Leer archivos Markdown
   - Dividir en chunks semánticos
   - Generar embeddings (OpenAI)

3. ✅ Indexar en Qdrant:
   - Crear colección
   - Almacenar chunks + metadata
   - Test de búsqueda

4. ✅ Implementar RAGService:
   ```csharp
   public async Task<List<Chunk>> RetrieveContext(string query, int topK)
   {
       var embedding = await GenerateEmbedding(query);
       var results = await _qdrant.Search(embedding, topK);
       return results;
   }
   ```

**Entregable:** Sistema RAG funcional con búsqueda semántica

---

### FASE 3: Sistema de Cache (1-2 días)
**Objetivo:** Implementar memoria de sesión y cache de informes

**Tareas:**
1. ✅ Implementar CacheService:
   - Session context storage
   - Report caching
   - TTL management

2. ✅ Definir estructuras de datos:
   - SessionContext model
   - CachedReport model
   - Cache keys strategy

3. ✅ Implementar persistencia:
   - Redis para cache temporal
   - Opcional: SQLite para persistencia long-term

**Entregable:** Sistema de cache funcional

---

### FASE 4: Integración Claude API (2-3 días)
**Objetivo:** Generar informes con contexto enriquecido

**Tareas:**
1. ✅ Implementar ClaudeApiService:
   - Construcción de prompts
   - Llamada a API
   - Manejo de errores/rate limits

2. ✅ Diseñar templates de prompts:
   - System prompt base
   - Templates por tipo de informe
   - Inserción de contexto dinámico

3. ✅ Implementar ReportOrchestrator:
   - Flujo completo de generación
   - Integración RAG + Cache + Claude

4. ✅ Testing:
   - Informes de prueba
   - Validación de calidad
   - Ajuste de prompts

**Entregable:** Sistema completo de generación de informes

---

### FASE 5: Integración con Datos (2-3 días)
**Objetivo:** Acceder a MACRODATABASE_V9 para análisis empírico

**Tareas:**
1. ✅ Implementar DataQueryService:
   - Leer CSV MACRODATABASE_V9
   - Queries por país/año/variable
   - Estadísticas descriptivas

2. ✅ Añadir contexto de datos al prompt:
   - Extraer datos relevantes
   - Formatear para inclusión en prompt
   - Sugerir visualizaciones

3. ✅ Implementar cache de queries:
   - Evitar re-leer CSV constantemente
   - Cache de estadísticas frecuentes

**Entregable:** Informes con análisis de datos reales

---

### FASE 6: Literatura Académica (Opcional - 3-4 días)
**Objetivo:** Integrar papers académicos en RAG

**Tareas:**
1. ⏳ Procesar PDFs de papers:
   - Extraer texto con PdfPig
   - Chunking por secciones
   - Metadata (autores, año, journal)

2. ⏳ Indexar en knowledge base:
   - Añadir a Qdrant
   - Tag por tema/autor
   - Búsqueda híbrida (keyword + semantic)

3. ⏳ Implementar citación automática:
   - Generar BibTeX
   - Formatear según estilo (APA/Chicago/etc)
   - Insertar en texto generado

**Entregable:** Sistema con acceso a literatura académica

---

### FASE 7: Frontend + UX (2 días)
**Objetivo:** Mejorar interfaz de usuario

**Tareas:**
1. ✅ Actualizar UI de AI Reports tab:
   - Mostrar contexto disponible
   - Progress indicators
   - Preview de fuentes usadas

2. ✅ Añadir features:
   - Historial de informes
   - Regenerar con modificaciones
   - Export (PDF, DOCX)

3. ✅ Feedback visual:
   - Indicar uso de cache
   - Mostrar fuentes RAG usadas
   - Estadísticas de generación

**Entregable:** Interfaz completa y pulida

---

## 📊 MÉTRICAS DE ÉXITO

### Calidad del Informe:
- ✅ Cita fuentes académicas correctamente
- ✅ Usa datos de MACRODATABASE_V9
- ✅ Mantiene coherencia teórica (dependency theory)
- ✅ Longitud apropiada (según request)
- ✅ Formato académico riguroso

### Performance:
- ⏱️ Tiempo de generación: < 60s para informe corto
- ⏱️ Tiempo de generación: < 120s para informe largo
- 💰 Tokens usados: Optimizado por cache + RAG
- 🔄 Cache hit rate: > 30% para queries repetidas

### User Experience:
- 👤 Usuario puede ver qué fuentes se usaron
- 👤 Informes previos son reutilizables
- 👤 Contexto de sesión es transparente
- 👤 Regeneración con modificaciones es fácil

---

# 📊 PARTE 2: ANÁLISIS COMPARATIVO SDI v1.5 vs v2.0

## Objetivo:
Validar cambios metodológicos y documentar mejoras de SDI v2.0

## Datos necesarios:
- **SDI v1.5:** `scripts/SDI-Lopez-2025/01_data/processed/SDI_v1.5_PANEL.csv`
- **SDI v2.0:** `data/processed/SDI_v2.0_PANEL.csv`
- **Año común:** 2020 (último año en v1.5)

## Análisis a realizar:

### 1. Comparación Rankings 2020

**Script R:**
```r
# Cargar ambas versiones
sdi_v15 <- read_csv("scripts/SDI-Lopez-2025/01_data/processed/SDI_v1.5_PANEL.csv") %>%
  filter(year == 2020) %>%
  select(iso3, pais, SDI_v1.5 = SDI)

sdi_v20 <- read_csv("data/processed/SDI_v2.0_PANEL.csv") %>%
  filter(year == 2020) %>%
  select(iso3, pais, SDI_v2.0 = SDI)

# Merge
comparison <- sdi_v15 %>%
  inner_join(sdi_v20, by = c("iso3", "pais")) %>%
  mutate(
    rank_v1.5 = rank(desc(SDI_v1.5)),
    rank_v2.0 = rank(desc(SDI_v2.0)),
    rank_change = rank_v1.5 - rank_v2.0,
    value_change = SDI_v2.0 - SDI_v1.5
  ) %>%
  arrange(desc(abs(rank_change)))

# Países con mayor cambio
gainers <- comparison %>% filter(rank_change > 5) %>% arrange(desc(rank_change))
losers <- comparison %>% filter(rank_change < -5) %>% arrange(rank_change)
```

**Visualizaciones:**
1. Scatter plot: SDI v1.5 (x) vs SDI v2.0 (y) con línea 45°
2. Barplot: Top 10 ganadores y perdedores en ranking
3. Tabla: Cambios metodológicos por país

### 2. Análisis de Componentes

**Comparación componente por componente:**
- FD v1.5 vs FD v2.0 (foreign currency debt)
- DD v1.5 vs DD v2.0 (con/sin modulación ESR)
- ESR v1 vs ESR v2 (health_exp vs life_expectancy)
- SMC v1 vs SMC v2 (6 vs 5 componentes)

### 3. Narrativa de Cambios

**Documentar:**
- **Mejoras conceptuales**: Por qué fc_debt es mejor que debt/gdp
- **Mejoras empíricas**: Por qué ESR_v2 modula mejor DD
- **Ajustes SMC**: Por qué eliminar monetary_sov mejora PCA
- **Impacto en rankings**: Qué países suben/bajan y por qué

## Entregable:
- **Script R:** `scripts/08_compare_SDI_v1.5_vs_v2.0.R` ✅ (ya existe)
- **Reporte:** `reports/SDI_v1.5_vs_v2.0_COMPARISON.md`
- **Visualizaciones:** PNG files en `reports/figures/`

---

# 📈 PARTE 3: VISUALIZACIONES COMPLETAS

## Objetivo:
Generar visualizaciones académicas para publicación y dashboard

## Visualizaciones Requeridas:

### 1. Mapas Mundiales (Choropleth)

**Variables a mapear:**
- SDI v2.0 (2023)
- CH (2023)
- ESR_v2 (2023)
- SMC (2023)
- FD_adj (2023)
- DD_adj (2023)

**Herramienta:** R + `ggplot2` + `sf` o Python + `geopandas`

**Script R ejemplo:**
```r
library(sf)
library(rnaturalearth)
library(ggplot2)

# Cargar geometrías países
world <- ne_countries(scale = "medium", returnclass = "sf")

# Merge con datos SDI
sdi_2023 <- read_csv("data/processed/SDI_v2.0_PANEL.csv") %>%
  filter(year == 2023)

world_sdi <- world %>%
  left_join(sdi_2023, by = c("iso_a3" = "iso3"))

# Mapa
ggplot(world_sdi) +
  geom_sf(aes(fill = SDI), color = "white", size = 0.2) +
  scale_fill_viridis_c(option = "plasma", direction = -1,
                       name = "SDI v2.0") +
  theme_minimal() +
  labs(title = "Structural Dependency Index 2023",
       subtitle = "Higher values = Greater dependency",
       caption = "Source: Dependency Lab 3.0")

ggsave("reports/figures/map_SDI_2023.png", width = 12, height = 8, dpi = 300)
```

### 2. Series Temporales

**Países clave para graficar:**
- **Global South:** China, India, Brazil, Mexico, South Africa
- **Semi-periphery:** Korea, Thailand, Malaysia
- **Core:** USA, Germany, Japan
- **Comparativas:** BRICS, LATAM, Asia

**Variables:**
- SDI v2.0 (2001-2023)
- Componentes individuales (CH, ESR, SMC, DD, FD)

**Ejemplo:**
```r
sdi_panel <- read_csv("data/processed/SDI_v2.0_PANEL.csv")

brics <- c("BRA", "RUS", "IND", "CHN", "ZAF")

sdi_panel %>%
  filter(iso3 %in% brics) %>%
  ggplot(aes(x = year, y = SDI, color = pais, group = pais)) +
  geom_line(size = 1.2) +
  geom_point(size = 2) +
  scale_color_brewer(palette = "Set1") +
  theme_minimal() +
  labs(title = "SDI Evolution in BRICS Countries",
       subtitle = "2001-2023",
       x = "Year", y = "SDI v2.0",
       color = "Country")

ggsave("reports/figures/timeseries_SDI_BRICS.png", width = 10, height = 6, dpi = 300)
```

### 3. Scatter Plots (Relaciones inter-componentes)

**Plots clave:**
1. **CH × FD_adj** (validar modulación)
2. **ESR_v2 × DD_adj** (validar modulación)
3. **SMC × SDI** (capacidad estatal vs dependencia)
4. **FD × DD** (financial vs productive dependency)
5. **CH × SMC** (currency hierarchy vs state capacity)

**Con regresión lineal y R²**

### 4. Rankings por Dimensión

**Barplots horizontales:**
- Top 15 y Bottom 15 por cada componente
- Color coding por región (LATAM, Asia, Core, etc.)

### 5. Heatmap de Correlaciones

**Matriz de correlación:**
- Variables: SDI, CH, ESR, SMC, FD_adj, DD_adj
- Año: 2023
- Incluir valores numéricos y colores

## Scripts a crear:

```
scripts/visualizations/
├── 01_maps_mundial.R
├── 02_time_series.R
├── 03_scatter_plots.R
├── 04_rankings.R
└── 05_correlation_heatmap.R
```

## Entregables:
- **Figuras:** `reports/figures/*.png` (alta resolución para papers)
- **Figuras web:** `frontend/public/assets/visualizations/*.png` (para dashboard)

---

# 📚 PARTE 4: DOCUMENTACIÓN METODOLÓGICA

## Objetivo:
Completar documentación académica rigurosa para publicación

## Documentos a crear/actualizar:

### 1. CH Methodology (NUEVO)

**Archivo:** `docs/CH_METHODOLOGY_COMPLETE.md`

**Contenido:**
```markdown
# Currency Hierarchy (CH) - Complete Methodology

## Theoretical Foundation
- Kaltenbrunner & Painceira (2015): Developing countries' subordinated insertion
- Rey (2015): Global Financial Cycle and monetary autonomy
- Bonizzi et al. (2019): Subordinate financialization

## Components (4)

### 1. Foreign Currency Debt (fc_debt_inverted)
**Source:** BIS International Debt Securities
**Measure:** % external debt in foreign currency
**Orientation:** Inverted (lower FC debt = higher hierarchy position)
**Rationale:** Countries borrowing in own currency have monetary autonomy

### 2. SDR Basket Weight (sdr_weight_norm)
**Source:** IMF SDR composition
**Measure:** Weight in SDR basket (USD, EUR, CNY, JPY, GBP)
**Orientation:** Direct (higher weight = higher hierarchy)
**Rationale:** Only "key currencies" are included in SDR

### 3. Central Bank Swap Access (swap_access)
**Source:** Federal Reserve, ECB, PBoC swap agreements
**Measure:** Binary/continuous (access to USD/EUR/CNY swaps)
**Orientation:** Direct (access = higher hierarchy)
**Rationale:** Swap lines provide liquidity in crisis

### 4. FX Reserves Share (fx_reserves_share_norm)
**Source:** COFER (IMF)
**Measure:** % of global FX reserves held in currency
**Orientation:** Direct (higher share = higher hierarchy)
**Rationale:** Reserve currencies have international demand

## Aggregation Method
Principal Component Analysis (PCA)
- PC1 explains X% of variance
- Normalized to [0, 1]
- Higher = Top of hierarchy (USA, EUR, CHN)
- Lower = Bottom of hierarchy (LATAM, most Asian)

## Data Coverage
- Countries: 42
- Period: 1996-2023
- Observations: 1,176

## References
[Lista completa de papers citados]
```

### 2. SMC Methodology (ACTUALIZAR)

**Archivo:** `docs/SMC_METHODOLOGY_COMPLETE.md` (ya existe, actualizar)

**Cambios necesarios:**
- ✅ Actualizar de 6 a 5 componentes
- ✅ Documentar eliminación de monetary_sov
- ✅ Explicar mejora en PCA (42.6% vs 37.9%)
- ✅ Actualizar rankings (China primero)
- ❌ Nota sobre FDI regulation (limitación OECD)

### 3. Narrativa Integral del Proyecto

**Archivo:** `docs/SDI_v2.0_COMPLETE_FRAMEWORK.md`

**Estructura:**
1. **Introducción**
   - Dependency theory: Prebisch, Marini, Kvangraven
   - Multidimensionality of dependency
   - SDI v2.0 framework

2. **Components**
   - CH: Currency Hierarchy
   - ESR: Essential Social Reproduction
   - SMC: State Mediating Capacity

3. **Modulators**
   - FD_adj: Financial Dependency adjusted by CH
   - DD_adj: Development Differential adjusted by ESR

4. **Final Index**
   - PCA aggregation method
   - Weights and loadings
   - Interpretation

5. **Comparison with SDI v1.5**
   - Methodological improvements
   - Empirical differences
   - Validation

6. **Limitations and Future Work**
   - FDI regulation indicator
   - Geographic coverage
   - Data gaps

## Entregables:
- `docs/CH_METHODOLOGY_COMPLETE.md` (NUEVO)
- `docs/SMC_METHODOLOGY_COMPLETE.md` (ACTUALIZADO)
- `docs/SDI_v2.0_COMPLETE_FRAMEWORK.md` (NUEVO)

---

# 📱 PARTE 5: REVISIÓN DE TABS DEL DASHBOARD

## Tabs Pendientes de Revisión:

### 1. CH Tab (Capital Hierarchy)
**Estado:** ⏳ Pendiente revisión

**Verificar:**
- ✓ Componentes CH correctamente mostrados (debt, swap, reserves)
- ✓ Datos actualizados desde MACRODATABASE_V9
- ✓ Visualizaciones funcionando
- ✓ Interpretación correcta del índice

**Posibles problemas:**
- Datos de swap lines pueden estar desactualizados (actualización manual)
- SDR weights requieren verificación post-2021

---

### 2. ESR Tab (Essential Social Reproduction)
**Estado:** ⏳ Pendiente revisión

**Verificar:**
- ✓ 8 componentes ESR visibles
- ✓ Education data (problema conocido de cobertura)
- ✓ Health outcomes (MMR, UHC)
- ✓ Social protection coverage
- ✓ FLFP data actualizada

**Posibles problemas:**
- Education data tiene gaps conocidos
- Algunos indicadores con cobertura limitada

---

### 3. DD Tab (Development Differential)
**Estado:** ⏳ Pendiente revisión

**Verificar:**
- ✓ Modulación DD_adj correcta
- ✓ Formula aplicada correctamente
- ✓ Interpretación del ajuste
- ✓ Visualización clara

---

### 4. FD Tab (Financial Dependency)
**Estado:** ⏳ Pendiente revisión

**Verificar:**
- ✓ Componentes FD correctos
- ✓ Cálculo FD_adj con DD
- ✓ Datos de deuda externa actualizados
- ✓ Flujos de capital correctos

---

### 5. SDI Overview Tab
**Estado:** ⏳ Pendiente revisión

**Verificar:**
- ✓ Cálculo final SDI v2.0 correcto
- ✓ Ponderaciones aplicadas
- ✓ Rankings actualizados
- ✓ Comparación con SDI v1.5 (si disponible)

**Prioridad:** Alta (es el índice final)

---

### 6. Rankings Tab
**Estado:** ⏳ Pendiente revisión

**Verificar:**
- ✓ Rankings por componente
- ✓ Rankings regionales
- ✓ Cambios temporales
- ✓ Filtros funcionando

---

### 7. Time Series Tab
**Estado:** ⏳ Pendiente revisión

**Verificar:**
- ✓ Gráficos temporales funcionando
- ✓ Selección de países
- ✓ Selección de variables
- ✓ Export de datos

---

### 8. SDI Components Tab
**Estado:** ⚠️ OBSOLETO

**Decisión requerida:**
- **Opción A:** Eliminar (ya no tiene sentido con SMC recalculado)
- **Opción B:** Actualizar para mostrar descomposición actual
- **Opción C:** Convertir en "Methodology" tab explicativo

**Recomendación:** Opción A (eliminar) o C (convertir a explicativo)

---

## 🎯 PLAN DE REVISIÓN DE TABS

### Estrategia:
1. Revisar en orden de prioridad: SDI Overview → Rankings → CH/ESR/SMC → DD/FD → Time Series
2. Para cada tab:
   - Verificar que datos carguen correctamente
   - Probar visualizaciones
   - Validar cálculos con datos conocidos
   - Identificar problemas de UI/UX
3. Documentar problemas encontrados
4. Priorizar fixes

### Timeline sugerido:
- **Día 1:** SDI Overview + Rankings (más críticos)
- **Día 2:** CH + ESR + SMC (componentes principales)
- **Día 3:** DD + FD + Time Series + decisión sobre SDI Components

---

# 🔧 PARTE 3: DECISIONES METODOLÓGICAS PENDIENTES

## 1. FDI Regulation Component

**Problema:** OECD mide restricciones formales, no capacidad estatal real

**Opciones:**

### Opción A: Eliminar completamente
**Pros:**
- Evita problema conceptual
- SMC quedaría con 4 componentes muy sólidos

**Contras:**
- Pierde dimensión de control sobre FDI
- Reduce alcance del índice

### Opción B: Ajuste manual para casos conocidos
**Pros:**
- Corrige casos obvios (China, Singapur)
- Mantiene el componente

**Contras:**
- Subjetivo
- Difícil de justificar metodológicamente
- No escalable

### Opción C: Buscar indicador alternativo
**Pros:**
- Solución metodológicamente robusta

**Contras:**
- Puede no existir indicador mejor
- Requiere investigación extensa

### Opción D: Mantener con disclaimer
**Pros:**
- No requiere cambios
- Reconoce limitación

**Contras:**
- No resuelve el problema
- Resultados siguen siendo incorrectos

**Recomendación:** Opción A (eliminar) o C (buscar alternativa) para próxima iteración

---

## 2. SDI Components Tab

**Decisión:** ¿Qué hacer con este tab?

### Opción A: Eliminar
**Justificación:**
- Con SMC recalculado, la visualización antigua no tiene sentido
- Podría confundir al usuario
- Simplifica el dashboard

### Opción B: Actualizar
**Justificación:**
- Mostrar descomposición actual del SDI
- Ayuda a entender la metodología
- Valor pedagógico

### Opción C: Convertir a "Methodology Explainer"
**Justificación:**
- Tab explicativo sobre cómo se calcula SDI
- Diagrama de flujo: componentes → sub-índices → SDI final
- Links a documentación

**Recomendación:** Opción C (más valor agregado)

---

# 📅 CRONOGRAMA PROPUESTO (Actualizado con TODO)

## OPCIÓN A: Track Paralelo (Recomendado - 2 semanas)

### Semana 1: TRACK 1 (Análisis + Documentación) || TRACK 2 (Dashboard)

**TRACK 1 - Publicación académica:**
- **Lunes:** Análisis comparativo SDI v1.5 vs v2.0
  - Ejecutar `scripts/08_compare_SDI_v1.5_vs_v2.0.R`
  - Scatter plots, rankings
  - Documentar cambios

- **Martes-Miércoles:** Visualizaciones completas
  - Mapas mundiales (6 variables)
  - Series temporales (BRICS, LATAM, Asia)
  - Scatter plots inter-componentes
  - Rankings por dimensión
  - Heatmap correlaciones

- **Jueves-Viernes:** Documentación metodológica
  - Crear `CH_METHODOLOGY_COMPLETE.md`
  - Actualizar `SMC_METHODOLOGY_COMPLETE.md` (5 componentes)
  - Crear `SDI_v2.0_COMPLETE_FRAMEWORK.md`

**TRACK 2 - Plataforma web (paralelo):**
- **Lunes:** Revisión tabs críticos
  - SDI Overview ✓
  - Rankings ✓
  - Identificar problemas

- **Martes:** Revisión componentes
  - CH tab ✓
  - ESR tab ✓
  - SMC tab (ya corregido) ✓

- **Miércoles:** Revisión moduladores
  - DD tab ✓
  - FD tab ✓
  - Time Series ✓

- **Jueves:** Decisión SDI Components tab
  - Eliminar o convertir a explicativo

- **Viernes:** AI Reports - Planificación
  - Decidir arquitectura (RAG + Cache)
  - Preparar infraestructura

### Semana 2: AI Reports + Refinamiento

**Lunes-Martes:** Infraestructura AI Reports
- Levantar Qdrant + Redis (Docker)
- Crear estructura backend
- Implementar RAGService básico

**Miércoles-Jueves:** Implementación AI Reports
- Integración Claude API
- Prompt engineering con contexto
- Cache de sesión

**Viernes:** Testing + Documentación
- Testing integral de todos los componentes
- Ajustes finales
- Documentación completa

---

## OPCIÓN B: Track Secuencial (3 semanas - más ordenado)

### Semana 1: Análisis y Visualización
- **Lunes:** Comparativo SDI v1.5 vs v2.0
- **Martes-Jueves:** Visualizaciones completas
- **Viernes:** Documentación metodológica (parte 1)

### Semana 2: Dashboard + Documentación
- **Lunes-Martes:** Revisión todos los tabs
- **Miércoles-Jueves:** Completar documentación
- **Viernes:** Preparación AI Reports

### Semana 3: AI Reports
- **Lunes-Martes:** Infraestructura (RAG + Cache)
- **Miércoles-Jueves:** Implementación completa
- **Viernes:** Testing + refinamiento

---

## RECOMENDACIÓN:

**OPCIÓN A** si tienes ayuda/colaboración (trabajo paralelo)
**OPCIÓN B** si trabajas solo (más enfoque, menos context switching)

---

# 🎯 PRÓXIMA SESIÓN: DECISIÓN ESTRATÉGICA

## Decisión Clave para mañana (26/03/2026):

### ¿QUÉ TRACK PRIORIZAR?

**OPCIÓN 1: Track Académico (Publicación)** 🎓
Prioridad: Análisis + Visualizaciones + Documentación

**Razones:**
- ✅ Preparar SDI v2.0 para publicación
- ✅ Generar figuras para paper
- ✅ Documentar metodología completa
- ✅ Validar contra SDI v1.5

**Tareas inmediatas (26/03):**
1. Ejecutar análisis comparativo SDI v1.5 vs v2.0
2. Comenzar visualizaciones (mapas, series temporales)
3. Crear esqueleto documentación CH

---

**OPCIÓN 2: Track Plataforma (Dashboard funcional)** 💻
Prioridad: Revisión tabs + AI Reports

**Razones:**
- ✅ Asegurar que dashboard funciona bien
- ✅ Implementar AI Reports (valor agregado)
- ✅ Experiencia de usuario completa

**Tareas inmediatas (26/03):**
1. Revisar tabs críticos (SDI Overview, Rankings)
2. Decidir arquitectura AI Reports (RAG + Cache)
3. Levantar infraestructura (Qdrant + Redis)

---

**OPCIÓN 3: Track Híbrido (Balanceado)** ⚖️
Combinar ambos en paralelo

**Razones:**
- ✅ Avance en ambos frentes
- ⚠️ Riesgo de context switching
- ⚠️ Requiere más disciplina

**Tareas inmediatas (26/03):**
1. MAÑANA: Análisis comparativo SDI v1.5 vs v2.0 (2-3 horas)
2. TARDE: Revisión tabs dashboard (2-3 horas)
3. DECISIÓN: Prioridad para resto de semana

---

## Mi Recomendación:

**OPCIÓN 1 (Track Académico)** si el objetivo principal es publicar paper
**OPCIÓN 2 (Track Plataforma)** si el objetivo es tener dashboard completo funcional
**OPCIÓN 3 (Híbrido)** si tienes tiempo flexible

### Criterio de decisión:
**¿Cuál es más urgente: publicar SDI v2.0 o tener la plataforma completamente funcional?**

---

# 📚 RECURSOS NECESARIOS

## APIs/Services:
- ✅ Anthropic API key (ya disponible)
- ⏳ OpenAI API key (para embeddings)
- ⏳ Docker (para Qdrant + Redis)

## Knowledge Base Inicial:
- ⏳ Documentos metodología (crear/compilar)
- ⏳ Data dictionary MACRODATABASE_V9
- ⏳ Papers académicos principales (PDFs)

## Infrastructure:
- ⏳ Qdrant instance
- ⏳ Redis instance
- ✅ Backend API (.NET 8.0) - ya existe

---

# 🎓 NOTAS FINALES

## Filosofía del Sistema AI Reports:

**No es solo "llamar a Claude"**, es crear un **research assistant inteligente** que:

1. **Conoce la plataforma:** Sabe qué datos están disponibles, qué análisis se pueden hacer
2. **Tiene memoria:** Recuerda lo que el usuario ha explorado
3. **Accede a conocimiento:** Consulta metodología y literatura académica
4. **Produce rigor académico:** No respuestas genéricas, sino análisis fundamentados

**El valor está en el CONTEXTO, no solo en el modelo.**

## Diferenciador clave:
Otros sistemas académicos con AI son genéricos. Este sistema será específico para:
- Dependency theory
- SDI v2.0 methodology
- MACRODATABASE_V9
- Literatura específica del campo

**Resultado:** Informes que realmente aportan valor académico.

---

**Próxima actualización:** 26 de marzo de 2026
**Responsable:** Emiliano + Claude Code
**Estado:** En planificación → Listo para iniciar implementación
