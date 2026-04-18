# Dependency Lab 3.0

**Version**: 3.0
**Status**: Production Ready
**Last Updated**: April 6, 2026

---

## Overview

**Dependency Lab 3.0** is an integrated research platform for measuring and analyzing **structural dependency** in the global economy. The system implements multiple dependency indices based on dependency theory, world-systems analysis, and international political economy.

### Key Features

- **Multiple Dependency Indices**: SDI v1.5, SDI v2.0, SMC, SRO, CH, ESR
- **Interactive Web Dashboard**: Real-time visualizations and analytics
- **REST API**: Complete programmatic access to all data and indices
- **AI-Powered Reports**: Literature-augmented report generation using RAG
- **Econometric Analysis**: Panel data regression with multiple transformations
- **Network Analysis**: Global trade network visualization and metrics
- **Coverage**: 45 countries, 381 variables, 1960-2024

---

## Table of Contents

- [Quick Start](#quick-start)
- [System Architecture](#system-architecture)
- [Installation](#installation)
- [Usage](#usage)
- [Dashboard Features](#dashboard-features)
- [API Documentation](#api-documentation)
- [Project Structure](#project-structure)
- [Methodology](#methodology)
- [Troubleshooting](#troubleshooting)
- [Contributing](#contributing)
- [License](#license)

---

## Quick Start

### Prerequisites

- **.NET 8.0 SDK** - Backend API
- **Python 3.9+** - RAG Service & scripts
- **R 4.0+** - Data processing (optional)
- **Git** - Version control

### Three-Service Architecture

The system requires **3 services** running simultaneously:

1. **Backend API** (.NET) - Port 6001 - Main data API
2. **RAG Service** (Python FastAPI) - Port 8001 - Literature search
3. **Frontend Server** (Python) - Port 8082 - Web interface

### Starting the System

#### Option A: Using Scripts (Recommended)

```bash
cd /path/to/Dependency_Lab_3.0

# 1. Start Backend API + Frontend
./start_servers.sh

# 2. Start RAG Service (separate terminal)
cd backend/RAG-Service
SERVICE_PORT=8001 ./venv/bin/python main.py

# 3. Wait ~75 seconds for backend cache to load
# Look for: "✅ MACRODATABASE loaded successfully!"

# 4. Verify all services are running
./check_servers.sh
curl http://localhost:8001/health  # RAG service
```

#### Option B: Manual Start

```bash
# Terminal 1: Backend API
cd backend/ResearchAutomation.API
dotnet run --urls="http://localhost:6001"

# Terminal 2: RAG Service
cd backend/RAG-Service
SERVICE_PORT=8001 ./venv/bin/python main.py

# Terminal 3: Frontend Server
cd frontend/public
python3 -m http.server 8082
```

### Access the Dashboard

Open your browser and navigate to:

- **Main Dashboard**: http://localhost:8082/dashboard-with-integration.html
- **SRO Dashboard**: http://localhost:8082/dashboard-with-sro.html
- **API Documentation**: http://localhost:6001/swagger

---

## System Architecture

```
┌─────────────────────────────────────────────────────────┐
│  Browser (localhost:8082)                               │
│  Interactive Dashboard + Visualizations                 │
└────────────────────┬────────────────────────────────────┘
                     │
                     │ HTTP/Fetch API calls
                     │
┌────────────────────▼────────────────────────────────────┐
│  Frontend HTTP Server (Python)                          │
│  Port: 8082                                             │
│  Serves: Static HTML/JS/CSS                             │
└─────────────────────────────────────────────────────────┘
                     │
                     │ REST API Calls
                     │
┌────────────────────▼────────────────────────────────────┐
│  Backend API (.NET 8.0)                                 │
│  Port: 6001                                             │
│  • In-memory cache: 275,284 rows (load time: ~75s)     │
│  • Endpoints: SDI, SMC, SRO, Network, Econometric       │
│  • Data: MACRODATABASE_V10 (706MB CSV)                  │
└─────────────────────────────────────────────────────────┘
                     │
                     │ Literature search requests
                     │
┌────────────────────▼────────────────────────────────────┐
│  RAG Literature Service (Python FastAPI)                │
│  Port: 8001                                             │
│  • Semantic search over 89 academic papers              │
│  • Vector embeddings (FAISS)                            │
│  • Categories: dependency_theory, world_systems, etc.   │
└─────────────────────────────────────────────────────────┘
```

---

## Installation

### 1. Clone the Repository

```bash
git clone https://github.com/yourusername/Dependency_Lab_3.0.git
cd Dependency_Lab_3.0
```

### 2. Backend API Setup (.NET)

```bash
cd backend/ResearchAutomation.API
dotnet restore
dotnet build
```

### 3. RAG Service Setup (Python)

```bash
cd backend/RAG-Service
python3 -m venv venv
source venv/bin/activate  # On Windows: venv\Scripts\activate
pip install -r requirements.txt

# Index the literature (first time only)
python main.py  # Will create indices on startup
```

**RAG Service Requirements** (`requirements.txt`):
```
fastapi>=0.104.0
uvicorn>=0.24.0
sentence-transformers>=2.2.2
faiss-cpu>=1.7.4
python-dotenv>=1.0.0
pydantic>=2.0.0
```

### 4. Data Files

The repository includes processed data in `data/processed/MACRODATABASE_V10/`. Ensure this file exists:

- `MACRODATABASE_V10_with_SRO.csv` (706MB)

If missing, you'll need to run the data processing pipeline (see R scripts in `scripts/`).

---

## Usage

### Dashboard Navigation

The dashboard includes multiple analysis modules:

1. **Integration Analysis** - Phase diagrams, temporal evolution, correlation matrices
2. **Network Analysis** - Global trade network visualization with Cytoscape
3. **Econometric Analysis** - OLS regression with multiple transformations
4. **Bilateral Trade** - Country-to-country trade analysis and time series
5. **Descriptive Statistics** - Summary statistics and correlations
6. **SRO Analysis** - Social Reproduction Outcomes (6 specialized tabs)
7. **AI Reports** - Literature-augmented report generation

### Example Workflow: Integration Analysis

1. Open http://localhost:8082/dashboard-with-integration.html
2. Navigate to "Integration Analysis" tab
3. Select visualization type (Phase Diagram, 3D Scatter, Temporal Evolution)
4. Choose countries and year range
5. Select variables (SDI, SMC, SRO)
6. Click "Analyze"
7. Explore interactive Plotly visualizations

### Example Workflow: Network Analysis

1. Navigate to "Network Analysis" tab
2. Set parameters:
   - Year: 2020
   - Top countries: 30
   - Min trade value: 500,000
   - Tech category: all
3. Click "Build Network"
4. Interact with Cytoscape graph:
   - Zoom/pan with mouse
   - Click nodes for details
   - View network statistics

### Example Workflow: AI Reports

1. Navigate to "AI Reports" tab
2. View available sources:
   - **Literature**: 89 academic papers (from RAG service)
   - **Session analyses**: Network, SDI, Econometric results
3. Select sources to include
4. Enter report prompt (e.g., "Analyze dependency trends in Malaysia")
5. Generate report with literature citations

---

## Dashboard Features

### ✅ Integration Analysis

- **Phase Diagram (SDI vs SMC)**
  - Scatter plot with color-coded SRO values
  - Dynamic axis ranges based on actual data
  - Show trajectories over time (checkbox)
  - Hover tooltips with year and values

- **3D Scatter Plot**
  - Three-dimensional visualization (SDI, SMC, SRO)
  - Rotate and zoom interactively

- **Temporal Evolution**
  - Dual Y-axis line chart
  - Left axis: SDI & SMC (0-1 scale)
  - Right axis: SRO (dynamic scale)
  - Multiple countries comparison

- **Correlation Heatmap**
  - Visual correlation matrix
  - Color scale: red (negative) to blue (positive)

### ✅ Network Analysis

- **Build Trade Networks**
  - 30+ countries
  - 816 bilateral trade edges
  - Tech category filtering (all, high-tech, medium-tech, low-tech)

- **Cytoscape Visualization**
  - Interactive force-directed layout
  - Node size = trade volume
  - Edge width = trade flow strength

- **Network Statistics**
  - Node count, edge count, density
  - Centrality measures

### ✅ Econometric Analysis

- **OLS Regression**
  - Dependent variable selection
  - Multiple independent variables
  - Transformations: none, log, diff, pct_change
  - Results: R², coefficients, p-values, diagnostics

### ✅ Bilateral Trade

- **Country-to-Country Analysis**
  - Trade flow analysis between two countries
  - Time series visualization
  - Year selector: 1995-2023 (29 years)

### ✅ AI Reports

- **Source Integration**
  - Backend literature (RAG service)
  - Session analyses (localStorage)
  - Merged view with categories

- **Literature Categories**
  - dependency_theory
  - world_systems
  - unequal_exchange
  - monetary_hierarchy
  - social_reproduction

---

## API Documentation

### Base URL

```
http://localhost:6001/api
```

### Authentication

No authentication required for local development.

### Key Endpoints

#### Descriptive Statistics

```bash
# POST /api/Descriptive/statistics
curl -X POST "http://localhost:6001/api/Descriptive/statistics" \
  -H "Content-Type: application/json" \
  -d '{
    "Countries": ["MYS"],
    "Variable": "SDI_v2.0",
    "StartYear": 2010,
    "EndYear": 2020
  }'

# Response:
{
  "Variable": "SDI_v2.0",
  "Countries": ["MYS"],
  "Observations": 11,
  "Mean": 0.5205,
  "StdDev": 0.0328,
  "Min": 0.4580,
  "Max": 0.5680
}
```

#### Network Analysis

```bash
# GET /api/Network/build-cytoscape
curl "http://localhost:6001/api/Network/build-cytoscape?year=2020&topCountries=30&minTradeValue=500000&techCategory=all"

# Response:
{
  "success": true,
  "data": {
    "networkId": "...",
    "nodeCount": 30,
    "edgeCount": 816,
    "nodes": [...],
    "edges": [...]
  }
}
```

#### Bilateral Trade

```bash
# GET /api/Network/bilateral-trade
curl "http://localhost:6001/api/Network/bilateral-trade?year=2020&country1Code=842&country2Code=156"

# Response:
{
  "Success": true,
  "Data": {
    "Year": 2020,
    "Country1": { "Code": "842", "Name": "United States" },
    "Country2": { "Code": "156", "Name": "China" },
    "TradeFlow": { "Export": 124.5B, "Import": 435.4B }
  }
}
```

#### RAG Literature Service

```bash
# GET /health - Check service status
curl http://localhost:8001/health

# Response:
{
  "status": "healthy",
  "version": "1.0.0",
  "indexed_documents": 89,
  "indexed_chunks": 89,
  "embedding_model": "sentence-transformers/all-MiniLM-L6-v2"
}

# GET /list - List all indexed papers
curl http://localhost:8001/list

# Response:
{
  "papers": [
    {
      "paper_id": "amin_1974_accumulation",
      "title": "Accumulation on a World Scale",
      "authors": "Samir Amin",
      "year": 1974,
      "category": "dependency_theory",
      "chunk_count": 1
    },
    ...
  ],
  "total_papers": 89,
  "total_chunks": 89
}

# POST /search - Semantic search
curl -X POST "http://localhost:8001/search" \
  -H "Content-Type: application/json" \
  -d '{
    "query": "unequal exchange and trade patterns",
    "top_k": 5
  }'
```

### Response Format Consistency Note

**Important**: Different endpoints use different capitalization conventions:

| Endpoint Type | Response Format | Example |
|---------------|----------------|---------|
| Network Analysis | lowercase | `result.success`, `result.data` |
| Econometric Analysis | lowercase | `result.success`, `result.data` |
| Bilateral Trade | **PascalCase** | `result.Success`, `result.Data` |
| SDI/SMC/SRO | **PascalCase** | `result.Success`, `result.Data` |

This is a known quirk - ensure frontend code handles both conventions.

---

## Project Structure

```
Dependency_Lab_3.0/
├── README.md                              # This file
├── RESUMEN_PRESENTACION_MARTES.md        # Spanish presentation notes
├── SERVER_MANAGEMENT.md                  # Server management guide
├── CACHE_MIGRATION_STATUS.md             # Cache migration notes
├── start_servers.sh                      # Start all servers
├── stop_servers.sh                       # Stop all servers
├── check_servers.sh                      # Health check
│
├── backend/
│   ├── ResearchAutomation.API/           # .NET 8.0 Backend API
│   │   ├── Controllers/                  # API Controllers
│   │   │   ├── DescriptiveController.cs  # Descriptive statistics
│   │   │   ├── EconometricController.cs  # Regression analysis
│   │   │   ├── SDIController.cs          # SDI endpoints
│   │   │   ├── SMCController.cs          # SMC endpoints
│   │   │   ├── SROController.cs          # SRO endpoints
│   │   │   ├── NetworkController.cs      # Network analysis
│   │   │   └── ReportController.cs       # AI report sources
│   │   ├── Services/                     # Business logic
│   │   │   ├── MacroDatabaseCache.cs     # Singleton cache (275k rows)
│   │   │   └── LiteratureRAGAgent.cs     # RAG integration
│   │   ├── Models/                       # Data models
│   │   └── Program.cs                    # API startup
│   │
│   └── RAG-Service/                      # Python FastAPI RAG Service
│       ├── main.py                       # FastAPI app
│       ├── embeddings_service.py         # Sentence transformers
│       ├── vector_store.py               # FAISS index
│       ├── indexer.py                    # Document indexing
│       ├── models.py                     # Pydantic models
│       ├── requirements.txt              # Python dependencies
│       └── indices/                      # FAISS indices storage
│           └── literature_index.faiss    # 89 papers indexed
│
├── frontend/
│   └── public/
│       ├── dashboard-with-integration.html  # Main dashboard
│       ├── dashboard-with-sro.html          # SRO specialized dashboard
│       ├── ai-reports-integration.js        # AI reports module
│       └── js/
│           └── session-tracker.js           # Session tracking
│
├── data/
│   ├── processed/
│   │   └── MACRODATABASE_V10/
│   │       └── MACRODATABASE_V10_with_SRO.csv  # 706MB, 275,284 rows
│   └── rag/
│       └── theoretical/                     # 89 academic papers
│           ├── dependency_theory/
│           ├── world_systems/
│           ├── unequal_exchange/
│           ├── monetary_hierarchy/
│           └── social_reproduction/
│
├── docs/
│   ├── methodology/                      # Methodological documentation
│   │   ├── 00_METODOLOGIA_INDICE_MASTER.md
│   │   ├── 02_SDI_v2.0_METODOLOGIA.md
│   │   ├── 06_SRO_METODOLOGIA.md
│   │   ├── 10_MACRODATABASE_V10_DOCUMENTATION.md
│   │   └── [13 more documents]
│   ├── INTEGRATION_ARCHITECTURE.md       # Integration analysis docs
│   └── SRO_INDEX_METHODOLOGY.md          # SRO methodology
│
└── scripts/                              # R analysis scripts
    ├── 00_data_extraction/
    ├── 01_data_processing/
    ├── 04_indices_calculation/
    └── 05_analysis/
```

---

## Methodology

### SDI v2.0 (Structural Dependency Index)

**Formula**:
```
SDI_v2.0 = PCA(CD, FD_adj, PD, TD, ND, DD_adj)

Where:
  FD_adj = FD × (1 + 0.5 × (1 - CH))
  DD_adj = DD × (1 + 0.5 × (1 - ESR_v2))
```

**Dimensions**:
- **CD** - Commercial Dependency (export concentration)
- **FD_adj** - Financial Dependency adjusted by Currency Hierarchy
- **PD** - Productive Dependency (technological production dependency)
- **TD** - Technological Dependency (technological gap)
- **ND** - Network Dependency (position in global value chains)
- **DD_adj** - Distributive Dependency adjusted by Expanded Social Reproduction

**Interpretation**:
- **0.0**: Minimum structural dependency (maximum autonomy)
- **1.0**: Maximum structural dependency
- **Typical range**: 0.15-0.90

**Top 5 Countries - Lowest Dependency (2023)**:
1. USA (0.091)
2. Germany (0.125)
3. Japan (0.178)
4. France (0.201)
5. UK (0.223)

### SRO (Social Reproduction Outcomes)

Deep case studies for Vietnam, Indonesia, and Malaysia with 329 structural indicators across 4 dimensions.

**Dimensions**:
- **L1** - Material Foundations (health, food security, water/sanitation)
- **L2** - Transformation Capacity (energy, transport, digital infrastructure)
- **L3** - Human Capital (education, innovation, demographics)
- **L4** - Social Cohesion (inequality, labor markets, urbanization)

**Normalization**:
```
normalized_indicator = (value - min) / (max - min)
dimension_index = mean(normalized_indicators)
SRO_composite = (L1 + L2 + L3 + L4) / 4
```

See `docs/methodology/06_SRO_METODOLOGIA.md` for complete methodology.

---

## Troubleshooting

### Backend API not responding

**Symptoms**: Dashboard shows "Connection Refused" or timeout errors.

**Solutions**:

1. Check if backend is running:
```bash
ps aux | grep dotnet
```

2. Check logs:
```bash
tail -f backend/ResearchAutomation.API/api.log
```

3. Verify cache loaded successfully (look for):
```
✅ MACRODATABASE loaded successfully!
```

4. Restart backend:
```bash
./stop_servers.sh
./start_servers.sh
```

### RAG Service not accessible

**Symptoms**: AI Reports shows "No sources available" despite literature being indexed.

**Solutions**:

1. Check if RAG service is running:
```bash
curl http://localhost:8001/health
```

2. If not running, start it:
```bash
cd backend/RAG-Service
SERVICE_PORT=8001 ./venv/bin/python main.py
```

3. Check logs:
```bash
tail -f /tmp/rag_service.log
```

4. Verify 89 documents indexed:
```bash
curl http://localhost:8001/list | python3 -m json.tool
```

### Integration Analysis - Phase Diagram empty

**Symptoms**: Console shows "Merged data points: X" but graph is blank.

**Known fixes applied** (should not occur):
- Dynamic axis ranges (no longer hardcoded)
- Plotly loading wait implemented
- Correlation heatmap no longer overwrites main visualization
- Explicit container height set

**If it still occurs**:
1. Open DevTools (F12) → Console
2. Look for JavaScript errors
3. Verify Plotly loaded: `typeof Plotly !== 'undefined'`
4. Check container exists: `document.getElementById('integrationMainViz')`

### Network Analysis - "Failed to build network"

**Symptoms**: Error when clicking "Build Network" button.

**Solution**: This was a case sensitivity bug, fixed in current version. If it occurs:
- Check browser console for exact error
- Verify backend response format (should be lowercase: `success`, `data`)

### Slow initial load (75 seconds)

**Symptoms**: Backend takes ~75 seconds to respond after startup.

**This is expected behavior**:
- Backend loads 275,284 rows into memory cache on startup
- Subsequent requests are < 1 second
- Wait for log message: "✅ MACRODATABASE loaded successfully!"

**To verify cache loaded**:
```bash
curl -X POST "http://localhost:6001/api/Descriptive/statistics" \
  -H "Content-Type: application/json" \
  -d '{"Countries": ["USA"], "Variable": "SDI_v2.0", "StartYear": 2020, "EndYear": 2020}'
```

If response is instant, cache is ready.

### Port conflicts

**Symptoms**: "Address already in use" error.

**Solutions**:

```bash
# Check what's using port 6001
lsof -i :6001

# Kill process on port 6001
lsof -ti:6001 | xargs kill -9

# Check port 8001 (RAG service)
lsof -i :8001
lsof -ti:8001 | xargs kill -9

# Check port 8082 (frontend)
lsof -i :8082
lsof -ti:8082 | xargs kill -9
```

---

## Contributing

### Development Setup

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/my-feature`
3. Make changes and test thoroughly
4. Commit with descriptive messages
5. Push to your fork
6. Create a Pull Request

### Code Style

- **C#**: Follow .NET conventions, use async/await
- **Python**: PEP 8, type hints where applicable
- **JavaScript**: ES6+, functional style preferred
- **R**: tidyverse style guide

### Testing Checklist

Before submitting PR, verify:
- [ ] Backend API starts without errors
- [ ] RAG service starts and health check passes
- [ ] Frontend loads without console errors
- [ ] Integration Analysis renders all visualizations
- [ ] Network Analysis builds successfully
- [ ] Econometric Analysis runs regression
- [ ] Bilateral Trade displays results
- [ ] AI Reports loads literature sources

---

## Known Issues & Quirks

### Backend Response Capitalization Inconsistency

Different endpoints use different JSON key capitalization:

| Endpoint | Format |
|----------|--------|
| Network Analysis | lowercase |
| Econometric Analysis | lowercase |
| Bilateral Trade | PascalCase |
| SDI/SMC/SRO | PascalCase |

This is a known quirk maintained for backward compatibility.

### Plotly Rendering Requirements

- Always use `await waitForPlotly()` before rendering
- Containers need explicit `height` (not `min-height`)
- Avoid rendering multiple plots to same container simultaneously

### Dynamic vs. Hardcoded Ranges

All visualizations now use **dynamic ranges** based on actual data (not hardcoded):
- Phase Diagram: SDI and SMC ranges calculated with 10% padding
- Temporal Evolution: SRO range dynamic (not fixed 70-80)

This allows proper visualization of countries with atypical values.

---

## Documentation

### Methodological Documentation (Spanish)

Located in `docs/methodology/` - 16 documents, 800+ pages total:

- `00_METODOLOGIA_INDICE_MASTER.md` - Master index
- `02_SDI_v2.0_METODOLOGIA.md` - SDI v2.0 complete methodology
- `06_SRO_METODOLOGIA.md` - SRO methodology
- `10_MACRODATABASE_V10_DOCUMENTATION.md` - Variable dictionary (381 vars)
- `11_NETWORK_ANALYSIS_METODOLOGIA.md` - Network analysis methodology

### Technical Documentation (English/Spanish)

- `INTEGRATION_ARCHITECTURE.md` - Integration analysis architecture
- `SRO_INDEX_METHODOLOGY.md` - SRO index calculation
- `CACHE_MIGRATION_STATUS.md` - Cache migration notes
- `SERVER_MANAGEMENT.md` - Server management (Spanish)

---

## Performance Notes

### Backend Cache

- **Load time**: ~40-75 seconds on startup
- **Memory usage**: ~2GB for 275,284 rows
- **Query performance**: < 1 second after cache loaded
- **Implementation**: Singleton pattern, loaded once per application lifetime

### RAG Service

- **Model**: sentence-transformers/all-MiniLM-L6-v2
- **Indexed documents**: 89 papers
- **Embedding dimension**: 384
- **Search latency**: ~100-300ms for semantic search
- **Index**: FAISS IndexFlatL2

### Frontend

- **Plotly visualizations**: Client-side rendering
- **Data transfer**: JSON payloads typically < 1MB
- **Browser requirements**: Modern browser with ES6 support

---

## Roadmap

### Completed (April 2026)

- [x] Backend API with caching
- [x] RAG Literature Service integration
- [x] Integration Analysis (Phase Diagram, 3D Scatter, Temporal Evolution)
- [x] Network Analysis with Cytoscape
- [x] Econometric Analysis (OLS regression)
- [x] Bilateral Trade analysis
- [x] AI Reports with source merging
- [x] SRO Analysis (6 specialized tabs)
- [x] Dynamic visualization ranges
- [x] Dual Y-axis temporal charts

### In Progress

- [ ] SMC (State Mediating Capacity) completion
- [ ] Additional econometric models (panel FE, IV)
- [ ] Export functionality (PDF reports, data downloads)

### Future

- [ ] User authentication
- [ ] Saved analysis sessions
- [ ] Custom index builder
- [ ] Multi-language support (Spanish, Portuguese)

---

## Citation

If you use this project in academic research, please cite:

```
López, E. (2026). Dependency Lab 3.0: A Comprehensive System for Measuring
Structural Dependency in the Global Economy. [Software].
https://github.com/yourusername/Dependency_Lab_3.0
```

---

## License

[License to be determined]

---

## Authors & Acknowledgments

**Project Lead**: Emiliano López
**AI Assistant**: Claude Code (Anthropic)
**Last Updated**: April 6, 2026

### Data Sources

- **CEPII** - BACI bilateral trade database
- **OECD** - TiVA (Trade in Value Added) database
- **World Bank** - World Development Indicators (WDI)
- **Chinn & Ito** - KAOPEN financial openness index
- **Garriga** - Central Bank Independence database
- **Penn World Table** - Development indicators
- **IMF** - International Financial Statistics (IFS)
- **WIPO** - Patent statistics
- **UNESCO** - Education and science data

### Special Thanks

- Dependency theory scholars: Samir Amin, Andre Gunder Frank, Ruy Mauro Marini
- World-systems analysis: Immanuel Wallerstein, Giovanni Arrighi
- Anthropic team for Claude Code assistance

---

**Project Status**: ✅ Production Ready - Fully Operational

For questions, issues, or contributions, please open an issue on GitHub.
