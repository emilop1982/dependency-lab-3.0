# Legal Layer - Diagrama de Arquitectura

**Proyecto**: Dependency Lab 3.0 - Legal & Regulatory Framework Integration
**Fecha**: 30 de marzo de 2026
**Versión**: 1.0

---

## Arquitectura General del Sistema

```mermaid
graph TB
    subgraph "FUENTES DE DATOS"
        CCLW[CCLW<br/>Climate Laws<br/>climate-laws.org]
        RISE[RISE<br/>World Bank ESMAP<br/>rise.esmap.org]
        IEA[IEA<br/>Policy Database<br/>iea.org]
        IRENA[IRENA<br/>Policies Database<br/>irena.org]
    end

    subgraph "INGESTION LAYER"
        S1[CCLW Scraper<br/>Playwright<br/>212 leyes]
        S2[RISE Scraper<br/>Playwright<br/>15 países]
        S3[IEA Scraper<br/>Futuro]
        S4[IRENA Scraper<br/>Futuro]
    end

    subgraph "PROCESSING LAYER"
        P1[Legal Parser<br/>Metadata Extraction<br/>MCDA Tags]
        P2[RISE Parser<br/>Score Extraction<br/>4 Pillars]
        P3[IEA Parser<br/>Futuro]
        P4[IRENA Parser<br/>Futuro]
    end

    subgraph "DATA STORAGE"
        PG[(PostgreSQL<br/>efd_research)]
        QD[(Qdrant<br/>Vector DB<br/>Pendiente)]
    end

    subgraph "DATA LAYER - PostgreSQL"
        T1[legal_documents<br/>212 leyes]
        T2[rise_indicators<br/>15 países]
        V1[country_legal_regulatory_summary<br/>Integration View]
    end

    subgraph "API LAYER"
        API1[REST API<br/>FastAPI/Flask<br/>Pendiente]
        API2[Search API<br/>Semantic Search<br/>Pendiente]
    end

    subgraph "APPLICATION LAYER"
        DASH[Dashboard<br/>React/Next.js<br/>Pendiente]
        AGENTS[RAG Agents<br/>Legal Analysis<br/>Pendiente]
    end

    subgraph "OUTPUTS"
        VIS[Visualizaciones<br/>Mapas + Gráficos]
        REP[Reports<br/>PDF/Excel]
        MCDA[MCDA Integration<br/>Legal Enablement]
    end

    CCLW --> S1
    RISE --> S2
    IEA --> S3
    IRENA --> S4

    S1 --> P1
    S2 --> P2
    S3 --> P3
    S4 --> P4

    P1 --> T1
    P2 --> T2
    P3 --> T1
    P4 --> T1

    T1 --> PG
    T2 --> PG
    T1 --> V1
    T2 --> V1
    V1 --> PG

    T1 -.Vectorización.-> QD

    PG --> API1
    QD -.Semantic Search.-> API2

    API1 --> DASH
    API2 --> DASH
    API1 --> AGENTS
    API2 --> AGENTS

    DASH --> VIS
    DASH --> REP
    AGENTS --> MCDA
```

---

## Pipeline de Datos - Flujo Detallado

```mermaid
sequenceDiagram
    participant User
    participant Scraper
    participant Parser
    participant Loader
    participant PostgreSQL
    participant Qdrant

    User->>Scraper: Execute scraping script
    Scraper->>Scraper: Fetch country list (15 MVP)
    loop For each country
        Scraper->>Web: GET /country/{slug}
        Web-->>Scraper: HTML + JavaScript
        Scraper->>Scraper: Extract data (Playwright)
        Scraper->>Scraper: Rate limiting (3s)
    end
    Scraper->>Scraper: Save to JSON (raw/)
    Scraper-->>User: 212 laws / 15 RISE scores

    User->>Parser: Execute parser script
    Parser->>Parser: Load raw JSON
    loop For each document
        Parser->>Parser: Extract metadata
        Parser->>Parser: Tag energy sectors
        Parser->>Parser: Tag policy instruments
        Parser->>Parser: Flag MCDA relevance
    end
    Parser->>Parser: Save to JSON (parsed/)
    Parser-->>User: Enriched metadata

    User->>Loader: Execute loader script
    Loader->>Loader: Load parsed JSON
    Loader->>PostgreSQL: Check duplicates
    loop For each document
        PostgreSQL-->>Loader: Exists?
        alt New document
            Loader->>PostgreSQL: INSERT document
        else Duplicate
            Loader->>Loader: Skip or UPDATE
        end
    end
    Loader->>PostgreSQL: COMMIT transaction
    Loader-->>User: 212 inserted, 0 errors

    Note over Qdrant: FUTURE: Vectorization
    User->>Qdrant: Generate embeddings
    Qdrant->>Qdrant: Create collection
    Qdrant->>PostgreSQL: Fetch documents
    loop For each document
        Qdrant->>Qdrant: Generate vector (OpenAI)
        Qdrant->>Qdrant: Store vector + metadata
    end
    Qdrant-->>User: 212 vectors loaded
```

---

## Estructura de Base de Datos

```mermaid
erDiagram
    LEGAL_DOCUMENTS ||--o{ COUNTRY_LEGAL_SUMMARY : aggregates
    RISE_INDICATORS ||--o{ COUNTRY_LEGAL_SUMMARY : aggregates

    LEGAL_DOCUMENTS {
        uuid doc_id PK
        text title
        char3_array country_iso3
        varchar doc_type
        smallint year_enacted
        text_array energy_sectors
        text_array policy_instruments
        text_array technologies
        boolean mcda_relevant
        text_array affects_criteria
        text summary_text
        varchar source_db
        text source_url
    }

    RISE_INDICATORS {
        serial id PK
        char3 country_iso3
        smallint year
        smallint overall_score
        smallint electricity_access_score
        smallint clean_cooking_score
        smallint renewable_energy_score
        smallint energy_efficiency_score
    }

    COUNTRY_LEGAL_SUMMARY {
        char3 country_iso3 PK
        varchar country_name
        smallint rise_overall
        smallint rise_renewable
        int total_laws
        int energy_laws
        int mcda_laws
    }

    RISE_LATEST_SCORES {
        char3 country_iso3 PK
        smallint year
        smallint overall_score
        smallint renewable_energy_score
    }

    RISE_INDICATORS ||--|| RISE_LATEST_SCORES : "latest year"
```

---

## Componentes del Pipeline

### 1. Scrapers (Ingestion Layer)

```mermaid
graph LR
    subgraph "CCLW Scraper"
        C1[legal_ingester_fixed.py<br/>245 líneas]
        C2[Playwright Browser]
        C3[Rate Limiter<br/>3 segundos]
        C4[JSON Output<br/>cclw_laws_fixed.json]
    end

    subgraph "RISE Scraper"
        R1[rise_ingester.py<br/>320 líneas]
        R2[Playwright Browser]
        R3[Score Parser<br/>Regex + Text Analysis]
        R4[JSON Output<br/>rise_indicators.json]
    end

    C1 --> C2
    C2 --> C3
    C3 --> C4

    R1 --> R2
    R2 --> R3
    R3 --> R4
```

### 2. Parsers (Processing Layer)

```mermaid
graph TD
    subgraph "Legal Parser"
        LP1[legal_parser.py<br/>408 líneas]
        LP2{Metadata<br/>Extraction}
        LP3[Energy Sectors]
        LP4[Policy Instruments]
        LP5[Technologies]
        LP6[MCDA Flags]
    end

    LP1 --> LP2
    LP2 --> LP3
    LP2 --> LP4
    LP2 --> LP5
    LP2 --> LP6

    subgraph "RISE Parser"
        RP1[rise_ingester.py<br/>_parse_scores method]
        RP2{Text<br/>Section<br/>Isolation}
        RP3[Score<br/>Extraction<br/>0-100]
        RP4[4 Pillars<br/>+ Overall]
    end

    RP1 --> RP2
    RP2 --> RP3
    RP3 --> RP4
```

### 3. Loaders (Data Layer)

```mermaid
graph TD
    subgraph "Legal Loader"
        LL1[legal_loader.py<br/>325 líneas]
        LL2{Check<br/>Duplicate}
        LL3[Batch Insert<br/>50 docs]
        LL4[Validation]
        LL5[Error Handling]
    end

    LL1 --> LL2
    LL2 -->|New| LL3
    LL2 -->|Exists| LL5
    LL3 --> LL4

    subgraph "RISE Loader"
        RL1[rise_loader.py<br/>340 líneas]
        RL2{Exists?<br/>country+year}
        RL3[INSERT]
        RL4[UPDATE]
        RL5[Score<br/>Validation<br/>0-100]
    end

    RL1 --> RL2
    RL2 -->|New| RL3
    RL2 -->|Exists| RL4
    RL3 --> RL5
    RL4 --> RL5
```

---

## Arquitectura de Búsqueda Semántica (Futuro)

```mermaid
graph TB
    subgraph "User Interface"
        UI[Dashboard<br/>Search Box]
    end

    subgraph "API Layer"
        API[Search API<br/>POST /api/search/semantic]
    end

    subgraph "Vector Processing"
        EMB[Embedding Generator<br/>OpenAI/Cohere]
        QS[Qdrant Search<br/>Similarity: cosine]
    end

    subgraph "Storage"
        QD[(Qdrant<br/>legal_docs<br/>212 vectors)]
        PG[(PostgreSQL<br/>Full metadata)]
    end

    subgraph "Response"
        RES[Results<br/>Top K matches<br/>+ metadata]
    end

    UI -->|"Query: 'battery storage Bolivia'"| API
    API --> EMB
    EMB -->|Query Vector| QS
    QS --> QD
    QD -->|Top 5 doc_ids<br/>+ similarity scores| QS
    QS --> PG
    PG -->|Full document data| RES
    RES --> UI
```

---

## Integración MCDA

```mermaid
graph LR
    subgraph "Legal Layer"
        LL[legal_documents<br/>212 leyes]
        RS[rise_indicators<br/>15 países]
        SUM[country_legal_<br/>regulatory_summary]
    end

    subgraph "MCDA System"
        CR[Criteria:<br/>Legal_Enablement]
        SC[Scoring:<br/>0-10 scale]
        WG[Weighting:<br/>20% weight]
    end

    subgraph "Country Analysis"
        CA[Bolivia<br/>Battery Storage<br/>Feasibility]
    end

    LL --> SUM
    RS --> SUM
    SUM --> CR
    CR --> SC
    SC --> WG
    WG --> CA

    CA -->|"RISE Renewable: 24/100<br/>17 leyes energéticas<br/>4 MCDA-relevant<br/>→ Legal_Enablement: 3/10"| CA
```

---

## Stack Tecnológico

### Actual (Implementado)

| Capa | Tecnología | Versión | Estado |
|------|------------|---------|--------|
| **Language** | Python | 3.11 | ✅ |
| **Database** | PostgreSQL | 17.9 | ✅ |
| **Scraping** | Playwright | 1.42.0 | ✅ |
| **Logging** | Loguru | 0.7.2 | ✅ |
| **DB Adapter** | psycopg2-binary | 2.9.9 | ✅ |

### Futuro (Pendiente)

| Capa | Tecnología | Propósito | Prioridad |
|------|------------|-----------|-----------|
| **Vector DB** | Qdrant | Semantic search | ⭐⭐⭐ Alta |
| **Embeddings** | OpenAI text-embedding-3-small | Vector generation | ⭐⭐⭐ Alta |
| **API** | FastAPI | REST endpoints | ⭐⭐ Media |
| **Frontend** | React / Next.js | Dashboard | ⭐⭐ Media |
| **Charts** | Chart.js / Recharts | Visualizaciones | ⭐ Baja |
| **Maps** | Leaflet / D3.js | Mapa mundial | ⭐ Baja |

---

## Métricas del Sistema

### Estado Actual

```mermaid
pie title "Distribución de Leyes por Región"
    "Asia" : 79
    "África" : 64
    "LATAM" : 51
    "MENA" : 17
```

```mermaid
pie title "Progreso del Proyecto"
    "Completado" : 73
    "Pendiente" : 27
```

### Cobertura de Datos

| Métrica | Valor Actual | Objetivo Final | Progreso |
|---------|--------------|----------------|----------|
| **Países RISE** | 15 | 140 | 11% |
| **Leyes CCLW** | 212 | 500+ | 42% |
| **Vectorización** | 0 | 212 | 0% |
| **Dashboard** | No | Sí | 0% |
| **Agentes RAG** | 0 | 3 | 0% |

---

## Flujo de Trabajo del Usuario

```mermaid
journey
    title Investigador Analizando Bolivia
    section Búsqueda
      Acceder dashboard: 5: Usuario
      Buscar "battery storage Bolivia": 5: Usuario
      Ver resultados semánticos: 4: Sistema
    section Análisis
      Revisar 4 leyes MCDA: 4: Usuario
      Ver RISE Renewable: 24/100: 3: Sistema
      Comparar con Brasil: 72/100: 4: Sistema
    section Decisión
      Calcular Legal_Enablement: 3/10: 3: Sistema
      Generar report PDF: 5: Sistema
      Exportar datos Excel: 5: Usuario
```

---

## Escalabilidad

### Capacidad Actual

```mermaid
graph LR
    subgraph "Capacidad Actual"
        C1[15 países<br/>15 min scraping]
        C2[212 leyes<br/>PostgreSQL]
        C3[8 MB storage]
    end

    subgraph "Capacidad Objetivo"
        O1[140 países<br/>30 min scraping]
        O2[500+ leyes<br/>PostgreSQL]
        O3[50 MB storage<br/>+ vectors]
    end

    C1 -.Escalar 9x.-> O1
    C2 -.Escalar 2.4x.-> O2
    C3 -.Escalar 6x.-> O3
```

### Performance

| Componente | 15 Países | 140 Países (Estimado) | Escalabilidad |
|------------|-----------|------------------------|---------------|
| CCLW Scraper | 4 min | 35 min | Lineal |
| RISE Scraper | 3 min | 30 min | Lineal |
| Parser | 1 min | 8 min | Lineal |
| Loader | 1 sec | 5 sec | Sub-lineal |
| **Total** | **~8 min** | **~73 min** | **Lineal** |

---

## Seguridad y Compliance

```mermaid
graph TD
    subgraph "Data Sources"
        DS1[CCLW<br/>Public Domain]
        DS2[RISE<br/>World Bank Open Data]
    end

    subgraph "Scraping Ethics"
        SE1[Rate Limiting<br/>3-5 seconds]
        SE2[User-Agent<br/>Research identification]
        SE3[robots.txt<br/>Compliance]
    end

    subgraph "Data Storage"
        ST1[PostgreSQL<br/>Local/Cloud]
        ST2[No Personal Data]
        ST3[Citable Sources]
    end

    subgraph "Usage"
        US1[Academic Research]
        US2[Policy Analysis]
        US3[Open Source]
    end

    DS1 --> SE1
    DS2 --> SE1
    SE1 --> SE2
    SE2 --> SE3
    SE3 --> ST1
    ST1 --> ST2
    ST2 --> ST3
    ST3 --> US1
    ST3 --> US2
    ST3 --> US3
```

---

## Roadmap Visual

```mermaid
gantt
    title Legal Layer - Roadmap 4 Semanas
    dateFormat  YYYY-MM-DD
    section Semana 1
    Vectorización Qdrant           :crit, a1, 2026-03-31, 3d
    Expansión RISE 140 países      :crit, a2, 2026-04-01, 1d
    section Semana 2
    API REST Backend               :a3, 2026-04-07, 2d
    Dashboard Frontend             :a4, 2026-04-08, 3d
    section Semana 3
    IEA Scraper                    :a5, 2026-04-14, 2d
    IRENA Scraper                  :a6, 2026-04-15, 2d
    Agentes RAG                    :a7, 2026-04-16, 2d
    section Semana 4
    MCDA Integration               :a8, 2026-04-21, 2d
    Testing End-to-End             :a9, 2026-04-23, 2d
    Documentación Final            :a10, 2026-04-24, 1d
```

---

## Monitoreo y Logs

```mermaid
graph TD
    subgraph "Logging System"
        L1[Loguru<br/>Structured Logging]
        L2[Log Files<br/>legal_pipeline.log]
        L3[Console Output<br/>Real-time]
    end

    subgraph "Metrics Tracked"
        M1[Scraping Success Rate]
        M2[Parser Accuracy]
        M3[Load Errors]
        M4[Duplicate Count]
    end

    subgraph "Alerts"
        A1[Rate Limit Warnings]
        A2[Database Errors]
        A3[Validation Failures]
    end

    L1 --> L2
    L1 --> L3
    M1 --> L1
    M2 --> L1
    M3 --> L1
    M4 --> L1
    L1 --> A1
    L1 --> A2
    L1 --> A3
```

---

## Conclusión

Esta arquitectura proporciona:

1. **Escalabilidad**: De 15 a 140 países sin cambios estructurales
2. **Modularidad**: Cada componente es independiente y reemplazable
3. **Extensibilidad**: Fácil agregar nuevas fuentes (IEA, IRENA, parlamentos)
4. **Robustez**: Manejo de errores, validación, logging
5. **Integración**: MCDA, dashboard, agentes RAG
6. **Mantenibilidad**: Código documentado, tests, logs estructurados

**Próximo paso crítico**: Vectorización Qdrant para habilitar búsqueda semántica.

---

**Documento**: Diagrama de Arquitectura Legal Layer
**Versión**: 1.0
**Fecha**: 30 de marzo de 2026
**Autor**: TRICON Economic Team - Dependency Lab 3.0
