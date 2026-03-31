# Arquitectura AI Reports v2.0 - Basada en Interacciones Previas
**Fecha:** 26/03/2026
**Objetivo:** Generar reportes inteligentes que sinteticen las exploraciones del usuario en la plataforma

---

## ❌ PROBLEMAS DE LA VERSIÓN ANTERIOR

### 1. **No capturaba interacciones previas**
- Usuario exploraba SDI map, SMC analysis, correlations, econometric models
- AI Reports generaba reportes genéricos sin usar ese contexto
- **Resultado:** Reportes desconectados de la exploración real del usuario

### 2. **RAG desactualizado**
- LiteratureRAGAgent no tenía documentos recientes
- No había RAG con teoría de la dependencia estructural
- **Resultado:** Reportes sin fundamento teórico sólido

### 3. **No integraba resultados calculados**
- SDI rankings, SMC scores, correlations ya calculadas se ignoraban
- Backend recalculaba todo desde cero (lento e innecesario)
- **Resultado:** Reportes lentos y sin aprovechar análisis previos

---

## ✅ NUEVA ARQUITECTURA - 3 COMPONENTES

### **COMPONENTE 1: SESSION TRACKER (Rastreador de Sesión)**

**Objetivo:** Capturar todas las interacciones del usuario en la plataforma

**Implementación:** JavaScript en frontend (localStorage + sessionStorage)

```javascript
// session-tracker.js - Nuevo archivo
class AnalysisSession {
    constructor() {
        this.sessionId = this.getOrCreateSessionId();
        this.interactions = this.loadInteractions();
    }

    // Track SDI interactions
    trackSDIAnalysis(country, year, sdiScore, components) {
        this.interactions.sdi.push({
            timestamp: Date.now(),
            country: country,
            year: year,
            sdiScore: sdiScore,
            components: components // CH, ESR, SMC scores
        });
        this.save();
    }

    // Track SMC interactions
    trackSMCAnalysis(year, countries, smcData) {
        this.interactions.smc.push({
            timestamp: Date.now(),
            year: year,
            countries: countries,
            data: smcData // kaopen, cbi, fdi_reg, etc.
        });
        this.save();
    }

    // Track Correlation interactions
    trackCorrelationAnalysis(variables, correlationMatrix, year) {
        this.interactions.correlations.push({
            timestamp: Date.now(),
            variables: variables,
            matrix: correlationMatrix,
            year: year
        });
        this.save();
    }

    // Track Econometric models
    trackEconometricModel(modelType, depVar, indVars, results) {
        this.interactions.econometric.push({
            timestamp: Date.now(),
            modelType: modelType,
            dependentVariable: depVar,
            independentVariables: indVars,
            results: results // coefficients, R², p-values
        });
        this.save();
    }

    // Track Network analysis
    trackNetworkAnalysis(year, techCategory, networkStats, communities) {
        this.interactions.network.push({
            timestamp: Date.now(),
            year: year,
            techCategory: techCategory,
            stats: networkStats, // density, clustering, etc.
            communities: communities
        });
        this.save();
    }

    // Track Bilateral Trade
    trackBilateralTrade(country1, country2, year, exports, imports, balance) {
        this.interactions.bilateralTrade.push({
            timestamp: Date.now(),
            country1: country1,
            country2: country2,
            year: year,
            exports: exports,
            imports: imports,
            balance: balance
        });
        this.save();
    }

    // Track SRO Analysis (Social Reproduction Outcomes)
    trackSROAnalysis(country, year, sroData) {
        this.interactions.sro.push({
            timestamp: Date.now(),
            country: country,
            year: year,
            data: sroData // Level I-IV indicators
        });
        this.save();
    }

    // Track State-class Analysis (Future module)
    trackStateClassAnalysis(country, year, stateClassData) {
        this.interactions.stateClass.push({
            timestamp: Date.now(),
            country: country,
            year: year,
            data: stateClassData
        });
        this.save();
    }

    // Track Delinking Analysis (Future module)
    trackDelinkingAnalysis(country, year, delinkingData) {
        this.interactions.delinking.push({
            timestamp: Date.now(),
            country: country,
            year: year,
            data: delinkingData
        });
        this.save();
    }

    // Get complete analysis context for AI Report
    getAnalysisContext() {
        return {
            sessionId: this.sessionId,
            sessionDuration: Date.now() - this.interactions.sessionStart,
            totalInteractions: this.getTotalInteractions(),
            sdiAnalyses: this.interactions.sdi,
            smcAnalyses: this.interactions.smc,
            sroAnalyses: this.interactions.sro,
            correlations: this.interactions.correlations,
            econometricModels: this.interactions.econometric,
            networkAnalyses: this.interactions.network,
            bilateralTrade: this.interactions.bilateralTrade,
            stateClassAnalyses: this.interactions.stateClass,
            delinkingAnalyses: this.interactions.delinking,
            focusedCountries: this.extractFocusedCountries(),
            focusedYears: this.extractFocusedYears(),
            keyVariables: this.extractKeyVariables()
        };
    }

    // Extract patterns
    extractFocusedCountries() {
        const countryCounts = {};
        // Count countries across all interactions
        this.interactions.sdi.forEach(a => {
            countryCounts[a.country] = (countryCounts[a.country] || 0) + 1;
        });
        this.interactions.smc.forEach(a => {
            a.countries?.forEach(c => {
                countryCounts[c] = (countryCounts[c] || 0) + 1;
            });
        });
        this.interactions.sro.forEach(a => {
            countryCounts[a.country] = (countryCounts[a.country] || 0) + 1;
        });
        // Sort by frequency
        return Object.entries(countryCounts)
            .sort((a, b) => b[1] - a[1])
            .map(([country, count]) => ({ country, count }));
    }

    extractFocusedYears() {
        const years = new Set();
        this.interactions.sdi.forEach(a => years.add(a.year));
        this.interactions.smc.forEach(a => years.add(a.year));
        this.interactions.sro.forEach(a => years.add(a.year));
        this.interactions.network.forEach(a => years.add(a.year));
        this.interactions.bilateralTrade.forEach(a => years.add(a.year));
        return Array.from(years).sort((a, b) => b - a);
    }

    extractKeyVariables() {
        const varCounts = {};
        this.interactions.correlations.forEach(c => {
            c.variables.forEach(v => {
                varCounts[v] = (varCounts[v] || 0) + 1;
            });
        });
        return Object.entries(varCounts)
            .sort((a, b) => b[1] - a[1])
            .map(([variable, count]) => ({ variable, count }));
    }

    save() {
        sessionStorage.setItem('analysisSession', JSON.stringify(this.interactions));
    }

    loadInteractions() {
        const stored = sessionStorage.getItem('analysisSession');
        if (stored) {
            return JSON.parse(stored);
        }
        return {
            sessionStart: Date.now(),
            sdi: [],
            smc: [],
            sro: [],
            correlations: [],
            econometric: [],
            network: [],
            bilateralTrade: [],
            stateClass: [],      // Future module
            delinking: []        // Future module
        };
    }
}

// Global instance
const analysisSession = new AnalysisSession();
```

**Integración en tabs existentes:**

```javascript
// En loadSDIAnalysis() - después de mostrar resultados
function loadSDIAnalysis(country, year) {
    // ... código existente ...

    // Track interaction
    analysisSession.trackSDIAnalysis(country, year, sdiScore, {
        ch: chScore,
        esr: esrScore,
        smc: smcScore
    });
}

// Similar para otros tabs: loadSMCAnalysis(), runCorrelationAnalysis(), etc.
```

---

### **COMPONENTE 2: RAG SYSTEM (3 Knowledge Bases)**

**Objetivo:** Proveer contexto teórico y empírico para reportes de calidad académica

#### **2.1 Theoretical RAG (Teoría de la Dependencia)**

**Ubicación documentos:** `/Users/emiliano/Desktop/Dependency_Lab_3.0/data/rag/theoretical/`

**Estructura:**
```
data/rag/theoretical/
├── dependency_theory_core/
│   ├── gunder_frank_1967.pdf
│   ├── cardoso_faletto_1979.pdf
│   ├── amin_1974.pdf
│   ├── dos_santos_1970.pdf
│   └── marini_1973.pdf
├── structural_dependency/
│   ├── Lopez_SDI_methodology.pdf
│   ├── Lopez_2025_structural_dependency.pdf
│   └── SMC_theoretical_framework.pdf
├── embeddings/
│   └── theoretical_embeddings.pkl  # Generado por backend
└── metadata.json
```

**Backend Implementation:**
```csharp
// TheoreticalRAGService.cs - Nuevo servicio
public class TheoreticalRAGService
{
    private readonly VectorDatabase _vectorDb;
    private readonly ILogger<TheoreticalRAGService> _logger;

    public TheoreticalRAGService(VectorDatabase vectorDb, ILogger<TheoreticalRAGService> logger)
    {
        _vectorDb = vectorDb;
        _logger = logger;
    }

    // Index all PDFs on startup
    public async Task IndexTheoreticalDocuments(string docsPath)
    {
        var pdfFiles = Directory.GetFiles(docsPath, "*.pdf", SearchOption.AllDirectories);

        foreach (var pdf in pdfFiles)
        {
            _logger.LogInformation("Indexing: {File}", Path.GetFileName(pdf));

            // Extract text from PDF
            var text = await ExtractTextFromPDF(pdf);

            // Chunk text (1000 tokens per chunk, 200 overlap)
            var chunks = ChunkText(text, maxTokens: 1000, overlap: 200);

            // Generate embeddings with Claude
            foreach (var chunk in chunks)
            {
                var embedding = await GenerateEmbedding(chunk.Text);

                await _vectorDb.AddDocument(new Document
                {
                    Id = Guid.NewGuid().ToString(),
                    Source = Path.GetFileName(pdf),
                    Content = chunk.Text,
                    Embedding = embedding,
                    Metadata = new {
                        Author = ExtractAuthor(pdf),
                        Year = ExtractYear(pdf),
                        ChunkIndex = chunk.Index
                    }
                });
            }
        }

        _logger.LogInformation("Indexed {Count} theoretical documents", pdfFiles.Length);
    }

    // Search theoretical knowledge
    public async Task<List<string>> SearchTheory(string query, int topK = 5)
    {
        var queryEmbedding = await GenerateEmbedding(query);
        var results = await _vectorDb.Search(queryEmbedding, topK);

        return results.Select(r => r.Content).ToList();
    }
}
```

#### **2.2 Results Cache (Resultados Pre-calculados)**

**Objetivo:** Cachear rankings, scores, correlations para acceso rápido

**Ubicación:** `/Users/emiliano/Desktop/Dependency_Lab_3.0/data/rag/results_cache/`

**Estructura:**
```
data/rag/results_cache/
├── sdi_rankings/
│   ├── sdi_ranking_2023.json
│   ├── sdi_ranking_2022.json
│   └── ... (1995-2023)
├── smc_scores/
│   ├── smc_scores_2023.json
│   └── ...
├── trajectories/
│   ├── argentina_trajectory_1995_2023.json
│   ├── brazil_trajectory_1995_2023.json
│   └── ... (por país)
└── correlations_cache/
    └── key_correlations_2023.json
```

**Generación automática al inicio:**
```csharp
// ResultsCacheService.cs - Nuevo servicio
public class ResultsCacheService
{
    private readonly string _cachePath;
    private readonly ILogger<ResultsCacheService> _logger;

    public async Task GenerateSDIRankingsCache()
    {
        // Read MACRODATABASE_V9_OFFICIAL.csv
        var data = await LoadMacrodatabase();

        // For each year 1995-2023
        for (int year = 1995; year <= 2023; year++)
        {
            var yearData = data.Where(r => r.Year == year).ToList();

            var ranking = yearData
                .OrderByDescending(r => r.SDI_v2)
                .Select((r, i) => new
                {
                    Rank = i + 1,
                    Country = r.Country,
                    ISO3 = r.ISO3,
                    SDI = r.SDI_v2,
                    CH = r.CH_Index,
                    ESR = r.ESR_Index,
                    SMC = r.SMC_Index,
                    Components = new
                    {
                        CurrencyHierarchy = r.CH_Index,
                        StructuralReproduction = r.ESR_Index,
                        MonetaryCapacity = r.SMC_Index
                    }
                })
                .ToList();

            // Save to JSON
            var filePath = Path.Combine(_cachePath, "sdi_rankings", $"sdi_ranking_{year}.json");
            await File.WriteAllTextAsync(filePath, JsonSerializer.Serialize(ranking, new JsonSerializerOptions { WriteIndented = true }));

            _logger.LogInformation("Generated SDI ranking cache for year {Year} ({Count} countries)", year, ranking.Count);
        }
    }

    public async Task<object> GetSDIRanking(int year)
    {
        var filePath = Path.Combine(_cachePath, "sdi_rankings", $"sdi_ranking_{year}.json");
        if (!File.Exists(filePath)) return null;

        var json = await File.ReadAllTextAsync(filePath);
        return JsonSerializer.Deserialize<object>(json);
    }

    public async Task<object> GetCountryTrajectory(string iso3)
    {
        var filePath = Path.Combine(_cachePath, "trajectories", $"{iso3.ToLower()}_trajectory_1995_2023.json");
        if (!File.Exists(filePath)) return null;

        var json = await File.ReadAllTextAsync(filePath);
        return JsonSerializer.Deserialize<object>(json);
    }
}
```

**MUY IMPORTANTE:** Este cache se genera UNA VEZ al iniciar el backend, luego se accede en milisegundos.

#### **2.3 Country-Specific RAG (Informes por País)**

**Ubicación:** `/Users/emiliano/Desktop/Dependency_Lab_3.0/data/rag/country_profiles/`

**Estructura:**
```
data/rag/country_profiles/
├── argentina/
│   ├── economic_reports.txt
│   ├── dependency_analysis.txt
│   └── structural_changes.txt
├── brazil/
│   └── ...
└── ... (por país de interés)
```

**Opcional:** Se puede poblar manualmente con informes específicos o auto-generar resúmenes.

---

### **COMPONENTE 3: INTELLIGENT REPORT GENERATOR**

**Objetivo:** Generar reportes que sinteticen la sesión de exploración del usuario

**Flujo mejorado:**

```
[User clicks "Generate Report"]
    ↓
1. Frontend envía:
   - Research question
   - Report type/length/style
   - **SESSION CONTEXT (analysisSession.getAnalysisContext())**
   ↓
2. Backend (ReportController):
   a) Recibe session context
   b) Identifica países y años explorados
   c) Recupera resultados de cache (SDI rankings, SMC scores)
   d) Busca en RAG teórico (query = research question)
   e) Busca en country-specific RAG si aplica
   ↓
3. ClaudeReportAgent genera reporte con:
   - Fundamento teórico (RAG)
   - Análisis empíricos del usuario (session context)
   - Datos cuantitativos (cache + MACRODATABASE)
   - Visualizaciones referenciadas
   ↓
4. Frontend muestra reporte con secciones:
   - Executive Summary
   - Theoretical Framework (from RAG)
   - **Your Analysis Journey** (session summary)
   - Empirical Findings (SDI, SMC, correlations)
   - Network Analysis (if explored)
   - Econometric Results (if run)
   - Conclusions & Policy Implications
```

**Ejemplo de prompt a Claude:**

```
You are a research assistant specializing in structural dependency theory.

RESEARCH QUESTION: {user's question}

THEORETICAL CONTEXT (from RAG):
{top 5 relevant chunks from dependency theory papers}

USER'S ANALYSIS SESSION:
- Session duration: 45 minutes
- Countries explored: Argentina (8 times), Brazil (5 times), Chile (3 times)
- Years analyzed: 2023, 2020, 2015
- SDI Scores found:
  * Argentina 2023: SDI = 0.42 (CH = 0.35, ESR = 0.48, SMC = 0.44)
  * Brazil 2023: SDI = 0.55 (CH = 0.52, ESR = 0.60, SMC = 0.53)
- SMC Analysis:
  * Argentina 2023: KAOPEN = 0.35, CBI = 0.42, FDI Regulation = 0.48
  * Brazil 2023: KAOPEN = 0.58, CBI = 0.65, FDI Regulation = 0.52
- SRO Analysis (Social Reproduction Outcomes):
  * Argentina 2023: Health = 0.72, Education = 0.68, Energy = 0.55
  * Brazil 2023: Health = 0.65, Education = 0.62, Energy = 0.58
- Correlations explored:
  * SDI vs FDI: r = -0.67 (p < 0.001)
  * SMC vs GDP growth: r = 0.54 (p < 0.01)
  * SRO vs SDI: r = -0.58 (p < 0.01)
- Econometric models run:
  * OLS: GDP ~ SDI + FDI + GVC_Index
    Coefficients: SDI = -2.34 (p < 0.05), R² = 0.68
- Network analysis:
  * Year 2020, High-tech products
  * Argentina: Regional Connector, Community 3
  * Brazil: Global Hub, Community 1
- Bilateral trade:
  * Argentina ↔ China (2020): Exports $6.8B, Imports $12.4B, Balance -$5.6B

EMPIRICAL DATA AVAILABLE:
{SDI rankings for relevant years}
{Country trajectories 1995-2023}

TASK:
Generate a comprehensive academic report that:
1. Grounds the analysis in dependency theory (use THEORETICAL CONTEXT)
2. Synthesizes the user's empirical explorations (use USER'S ANALYSIS SESSION)
3. Provides quantitative evidence from SDI database
4. Draws substantive conclusions about structural dependency patterns

Report should be {length}, use {citation_style}, and target {audience}.

IMPORTANT: Reference the specific analyses the user performed. For example:
"As shown in your SDI analysis, Argentina's score of 0.42 in 2023..."
"Your correlation analysis revealed a negative relationship (r = -0.67)..."
"The network analysis you conducted identified Brazil as a Global Hub..."
```

---

## 🔧 IMPLEMENTACIÓN - PASOS

### **PASO 1: Session Tracker (Frontend)**

**Archivos a modificar:**
1. Crear `/frontend/public/js/session-tracker.js` (nuevo)
2. Modificar `/frontend/public/dashboard-with-ai-reports.html`:
   - Agregar `<script src="js/session-tracker.js"></script>`
   - Llamar `analysisSession.track*()` en cada función de análisis

**Esfuerzo:** 2-3 horas

### **PASO 2: Results Cache (Backend)**

**Archivos a crear:**
1. `/backend/ResearchAutomation.API/Services/ResultsCacheService.cs` (nuevo)
2. Modificar `/backend/ResearchAutomation.API/Program.cs`:
   - Registrar servicio
   - Generar cache al startup

**Esfuerzo:** 2-3 horas

### **PASO 3: Theoretical RAG (Backend)**

**Archivos a crear:**
1. `/backend/ResearchAutomation.API/Services/TheoreticalRAGService.cs` (nuevo)
2. `/backend/ResearchAutomation.API/Services/VectorDatabase.cs` (simple in-memory)
3. Crear carpeta `/data/rag/theoretical/`

**Documentos necesarios (usuario debe proveer):**
- PDFs de teoría de la dependencia (Frank, Cardoso-Faletto, Amin, etc.)
- Documentos metodológicos SDI v2.0
- Papers de López sobre structural dependency

**Ubicación recomendada:** `/Users/emiliano/Desktop/Dependency_Lab_3.0/data/rag/theoretical/`

**Esfuerzo:** 3-4 horas (código) + tiempo para recopilar PDFs

### **PASO 4: Intelligent Report Generator**

**Archivos a modificar:**
1. `/backend/ResearchAutomation.API/Controllers/ReportController.cs`
   - Agregar endpoint que reciba session context
   - Integrar TheoreticalRAGService
   - Integrar ResultsCacheService
2. `/backend/ResearchAutomation.Agents/Core/Agents/ReportingAgents/ClaudeReportAgent.cs`
   - Mejorar prompt template para incluir session context
   - Agregar sección "Your Analysis Journey"

**Esfuerzo:** 2-3 horas

---

## 📊 RESUMEN

**Total estimated effort:** 9-13 horas

**Beneficios clave:**
1. ✅ Reportes contextualizados con las exploraciones del usuario
2. ✅ Fundamento teórico sólido (RAG con papers de dependencia)
3. ✅ Acceso rápido a resultados pre-calculados (cache)
4. ✅ Reportes de calidad académica con datos reales
5. ✅ Experiencia coherente (dashboard → reporte integrado)

**Dónde poner documentos:**

```
/Users/emiliano/Desktop/Dependency_Lab_3.0/data/rag/
├── theoretical/                      ← PDFs de teoría aquí
│   ├── dependency_theory_core/
│   │   ├── gunder_frank_1967.pdf
│   │   ├── cardoso_faletto_1979.pdf
│   │   └── ...
│   └── structural_dependency/
│       ├── Lopez_SDI_methodology.pdf
│       └── ...
├── results_cache/                    ← Auto-generado por backend
│   ├── sdi_rankings/
│   ├── smc_scores/
│   └── trajectories/
└── country_profiles/                 ← Opcional (informes por país)
    ├── argentina/
    └── brazil/
```

---

## 🚀 PRÓXIMOS PASOS

**Opción A - Incremental (recomendada):**
1. Empezar con Session Tracker (frontend) → 2-3 hrs
2. Agregar Results Cache (backend) → 2-3 hrs
3. Mejorar Report Generator con session context → 2 hrs
4. Agregar Theoretical RAG cuando tengas PDFs → 3-4 hrs

**Opción B - Todo junto:**
1. Yo recopilo los PDFs que necesites
2. Implementamos todo en una sesión larga (9-13 hrs)

**¿Qué prefieres?**
