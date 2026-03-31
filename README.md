# Dependency Lab 3.0

**Versión**: 3.0
**Fecha**: Marzo 2026
**Estado**: ✅ Operativo - Documentación Completa

---

## 🎯 Descripción

**Dependency Lab 3.0** es un sistema de investigación académica para medir y analizar **dependencia estructural** en la economía global. El proyecto implementa múltiples índices de dependencia basados en teoría de la dependencia, análisis de sistemas-mundo y economía política internacional.

### Índices Principales

- **SDI v1.5** - Structural Dependency Index (versión estándar)
- **SDI v2.0** - Structural Dependency Index (versión avanzada con ajustes CH/ESR)
- **CH** - Currency Hierarchy Index (complemento de SDI v2.0)
- **ESR v2** - Expanded Social Reproduction Index (complemento de SDI v2.0)
- **SMC** - State Mediating Capacity Index (en desarrollo)
- **SRO** - Social Reproduction Outcomes (estudios de caso profundos)

### Cobertura

- **45 países** (31 en SDI v1.5, 30 en SDI v2.0, 45 en MACRODATABASE V10)
- **Período**: 1960-2024 (variable por índice)
- **381 variables** en MACRODATABASE V10
- **200+ variables SRO** para Vietnam, Indonesia, Malaysia

---

## 📂 Estructura del Proyecto

```
Dependency_Lab_3.0/
├── README.md                           # Este archivo
├── CHANGELOG.md                        # Registro de cambios
├── .gitignore                          # Exclusiones de Git
│
├── backend/                            # Backend services (C#/.NET + Python)
│   ├── ResearchAutomation.API/        # API REST principal
│   ├── RAG-Service/                   # Servicio RAG (Retrieval-Augmented Generation)
│   └── pipeline/                      # Pipeline de datos
│
├── data/                               # Datos del proyecto
│   ├── raw/                           # Datos crudos (sin procesar)
│   │   ├── WDI/                       # World Development Indicators
│   │   ├── BACI/                      # Datos de comercio bilateral
│   │   ├── OECD_TiVA/                 # Trade in Value Added
│   │   ├── KAOPEN/                    # Chinn-Ito Index
│   │   ├── CBI/                       # Central Bank Independence
│   │   ├── OECD_FDI_Reg/              # FDI Regulatory Restrictiveness
│   │   ├── IFS/                       # IMF International Financial Statistics
│   │   ├── WIPO/                      # Patents data
│   │   ├── UNESCO/                    # Education and science data
│   │   ├── PWT/                       # Penn World Table
│   │   └── SRO/                       # Social Reproduction Outcomes
│   │       ├── Vietnam/
│   │       ├── Indonesia/
│   │       └── Malaysia/
│   ├── processed/                     # Datos procesados
│   │   ├── MACRODATABASE_V10/         # ⭐ Base consolidada principal
│   │   ├── SDI_v1.5/                  # Resultados SDI v1.5
│   │   ├── SDI_v2.0/                  # Resultados SDI v2.0
│   │   ├── dimensions/                # Dimensiones individuales (CD, FD, PD, TD, ND, DD)
│   │   ├── CH/                        # Currency Hierarchy results
│   │   ├── ESR/                       # Expanded Social Reproduction results
│   │   ├── SMC/                       # State Mediating Capacity results
│   │   ├── SCR/                       # State-Capital Relations results
│   │   └── SRO/                       # SRO processed data
│   ├── input/                         # Inputs organizados por índice
│   ├── output/                        # Outputs generados
│   │   ├── reports/
│   │   ├── visualizations/
│   │   └── exports/
│   └── rag/                           # Sistema RAG
│       ├── theoretical/               # Literatura teórica
│       ├── country_profiles/          # Perfiles de países
│       └── results_cache/             # Cache de resultados
│
├── scripts/                            # Scripts R de análisis
│   ├── 00_data_extraction/            # Extracción de datos de fuentes
│   │   ├── CH/
│   │   ├── ESR/
│   │   ├── SMC/
│   │   ├── SCR/
│   │   ├── SRO/
│   │   └── countries/
│   ├── 01_data_processing/            # Procesamiento y limpieza
│   ├── 02_data_integration/           # Integración de fuentes
│   ├── 03_database_integration/       # Integración con base de datos
│   ├── 04_indices_calculation/        # Cálculo de índices
│   ├── 05_analysis/                   # Scripts de análisis
│   ├── 06_visualization/              # Visualizaciones
│   ├── utils/                         # Funciones auxiliares
│   ├── temp/                          # Scripts temporales
│   └── archive/                       # Scripts archivados
│
├── docs/                               # ⭐ Documentación completa del proyecto
│   ├── methodology/                   # Documentación metodológica (16 docs, 800+ págs)
│   │   ├── 00_METODOLOGIA_INDICE_MASTER.md
│   │   ├── 01_SDI_v1.5_METODOLOGIA.md
│   │   ├── 02_SDI_v2.0_METODOLOGIA.md
│   │   ├── 03_CH_METODOLOGIA.md
│   │   ├── 04_ESR_v2_METODOLOGIA.md
│   │   ├── 05_SMC_METODOLOGIA.md
│   │   ├── 06_SRO_METODOLOGIA.md
│   │   ├── 07_BARAN_RATIO_METODOLOGIA.md
│   │   ├── 07_DIMENSIONES_CALCULO.md
│   │   ├── 08_ECONOMETRIC_ANALYSIS_METODOLOGIA.md
│   │   ├── 08_FUENTES_DATOS.md
│   │   ├── 09_ECONOMETRIC_APPLICATIONS_DEPENDENCY.md
│   │   ├── 10_MACRODATABASE_V10_DOCUMENTATION.md
│   │   ├── 11_NETWORK_ANALYSIS_METODOLOGIA.md
│   │   ├── 12_DEPENDENCY_LAB_VS_HDI_MARCO_TEORICO.md
│   │   ├── 13_VALIDACION_ROBUSTEZ.md
│   │   └── SDI_VERSIONS_COMPARISON_REPORT.md
│   ├── planning/                      # Planificación del proyecto
│   ├── sessions/                      # Sesiones de trabajo
│   ├── api/                           # Documentación de API
│   ├── architecture/                  # Arquitectura del sistema
│   ├── features/                      # Características y funcionalidades
│   └── archive/                       # Documentación archivada
│
├── frontend/                           # Frontend (web dashboard)
│   └── public/
│
├── reports/                            # Reportes generados
│
├── indices/                            # Índices y definiciones
│
├── literature_service/                 # Servicio de literatura
│
└── logs/                               # Logs del sistema
```

---

## 🌐 API REST & Dashboard Interactivo

### Iniciar el Sistema

**Backend API (puerto 6001):**
```bash
cd backend/ResearchAutomation.API
dotnet run
```

**Frontend Dashboard (puerto 8082):**
```bash
cd frontend/public
python3 -m http.server 8082
```

### Acceder al Dashboard
- **Dashboard Principal:** http://localhost:8082/dashboard-with-sro.html
- **API Swagger:** http://localhost:6001/swagger
- **API Base:** http://localhost:6001/api

### Endpoints Principales

**SRO (Social Reproduction Outcomes):**
```
GET  /api/sro/countries           → Lista de países disponibles
GET  /api/sro/indices?year=2023   → Índices normalizados SRO
GET  /api/sro/data?year=2023      → Datos completos por dimensiones
POST /api/sro/data                → Consultas con filtros avanzados
```

**SDI (Structural Dependency Index):**
```
GET  /api/sdi/components          → Componentes del SDI v2.0
POST /api/sdi/temporal            → Análisis temporal
```

**Otros índices disponibles:** SMC, CH, Network Analysis, Econometric Models

---

## 🚀 Quick Start

### 1. Requisitos

**Software necesario:**
- R >= 4.0 (con paquetes: tidyverse, plm, igraph, readr, haven)
- .NET 8.0 SDK
- Python 3.9+
- Node.js (para frontend, opcional)

### 2. Instalación de Paquetes R

```R
install.packages(c(
  "tidyverse",
  "readr",
  "haven",
  "plm",
  "igraph",
  "tidygraph",
  "ggraph",
  "WDI",
  "zoo",
  "data.table"
))
```

### 3. Backend (.NET)

```bash
cd backend/ResearchAutomation.API
dotnet restore
dotnet run
# → http://localhost:6001
```

### 4. RAG Service (Python)

```bash
cd backend/RAG-Service
python3 -m venv venv
source venv/bin/activate
pip install -r requirements.txt
python app.py
# → http://localhost:6001
```

### 5. Frontend (opcional)

```bash
cd frontend/public
open dashboard-with-ai-reports.html
```

---

## 📊 Uso del Sistema

### Opción 1: Acceder a Datos Procesados (Recomendado)

Los datos ya están procesados en **MACRODATABASE V10**:

```R
library(tidyverse)

# Cargar base consolidada
db <- read_csv("data/processed/MACRODATABASE_V10/MACRODATABASE_V10_with_SRO.csv")

# Filtrar SDI v2.0 para 2023
sdi_2023 <- db %>%
  filter(year == 2023) %>%
  select(iso3, country, SDI_v2.0, CH, ESR_v2, SMC_index) %>%
  arrange(SDI_v2.0)

# Ver ranking
print(sdi_2023)
```

### Opción 2: Ejecutar Pipeline Completo

Para replicar el cálculo completo desde datos raw:

```bash
# 1. Extraer datos de fuentes
Rscript scripts/00_data_extraction/download_all_sources.R

# 2. Procesar y limpiar datos
Rscript scripts/01_data_processing/clean_all_sources.R

# 3. Calcular dimensiones individuales
Rscript scripts/04_indices_calculation/calculate_dimensions.R

# 4. Calcular SDI v2.0
Rscript scripts/04_indices_calculation/calculate_SDI_v2.0.R

# 5. Consolidar en MACRODATABASE V10
Rscript scripts/06_consolidate_MACRODATABASE_V10.R
```

---

## 📖 Documentación Metodológica

La documentación metodológica completa (800+ páginas) está disponible en `docs/methodology/`.

**Empezar por:**
- **`00_METODOLOGIA_INDICE_MASTER.md`** - Índice maestro de toda la metodología
- **`02_SDI_v2.0_METODOLOGIA.md`** - Metodología completa del SDI v2.0
- **`10_MACRODATABASE_V10_DOCUMENTATION.md`** - Diccionario de variables

**Documentos clave:**

| Documento | Descripción | Páginas |
|-----------|-------------|---------|
| `01_SDI_v1.5_METODOLOGIA.md` | SDI versión estándar (sin ajustes) | 50+ |
| `02_SDI_v2.0_METODOLOGIA.md` | SDI versión avanzada (con CH/ESR) | 100+ |
| `06_SRO_METODOLOGIA.md` | Social Reproduction Outcomes (caso profundo) | 40+ |
| `07_DIMENSIONES_CALCULO.md` | Cálculo detallado de 6 dimensiones | 100+ |
| `08_FUENTES_DATOS.md` | 10 fuentes de datos y pipeline | 80+ |
| `09_ECONOMETRIC_APPLICATIONS_DEPENDENCY.md` | Aplicaciones econométricas con código R | 100+ |
| `10_MACRODATABASE_V10_DOCUMENTATION.md` | Diccionario de 381 variables | 100+ |
| `11_NETWORK_ANALYSIS_METODOLOGIA.md` | Análisis de redes y dimensión ND | 60+ |
| `12_DEPENDENCY_LAB_VS_HDI_MARCO_TEORICO.md` | Marco teórico: crítica al IDH | 50+ |
| `13_VALIDACION_ROBUSTEZ.md` | Tests de validación y robustez | 90+ |
| **`SRO_INDEX_METHODOLOGY.md`** | **Cálculo de índices SRO normalizados** | **5** |

---

## 🔬 Metodología en Resumen

### SDI v2.0 (Structural Dependency Index)

**Fórmula:**
```
SDI_v2.0 = PCA(CD, FD_adj, PD, TD, ND, DD_adj)

Donde:
FD_adj = FD × (1 + 0.5 × (1 - CH))
DD_adj = DD × (1 + 0.5 × (1 - ESR_v2))
```

**Dimensiones:**
- **CD** - Commercial Dependency (concentración exportadora)
- **FD_adj** - Financial Dependency ajustada por Currency Hierarchy
- **PD** - Productive Dependency (dependencia tecnológica productiva)
- **TD** - Technological Dependency (rezago tecnológico)
- **ND** - Network Dependency (posición en redes globales de valor)
- **DD_adj** - Distributive Dependency ajustada por Expanded Social Reproduction

**Interpretación:**
- **0:** Mínima dependencia estructural (máxima autonomía)
- **1:** Máxima dependencia estructural
- **Valores típicos:** 0.15-0.90

### Top 5 Países - Menor Dependencia (2023)

| Ranking | País | ISO3 | SDI v2.0 |
|---------|------|------|----------|
| 1 | USA | USA | 0.091 |
| 2 | Germany | DEU | 0.125 |
| 3 | Japan | JPN | 0.178 |
| 4 | France | FRA | 0.201 |
| 5 | UK | GBR | 0.223 |

### Top 5 Países - Mayor Dependencia (2023)

| Ranking | País | ISO3 | SDI v2.0 |
|---------|------|------|----------|
| 30 | Thailand | THA | 0.912 |
| 29 | Bolivia | BOL | 0.887 |
| 28 | Paraguay | PRY | 0.865 |
| 27 | Honduras | HND | 0.841 |
| 26 | Nicaragua | NIC | 0.819 |

---

### SRO (Social Reproduction Outcomes)

El **SRO** provee estudios de caso profundos para **Vietnam, Indonesia y Malaysia** con 329 indicadores estructurales en 4 dimensiones.

**Fórmula de Índices:**
```
# Normalización Min-Max (por componente)
normalized_indicator = (value - min) / (max - min)

# Índice por dimensión
dimension_index = mean(normalized_indicators)

# Índice compuesto SRO
SRO_composite = (L1 + L2 + L3 + L4) / 4
```

**Dimensiones (4 dimensiones core):**
- **Dimensión 1 (L1)** - Material Foundations (128 indicadores): salud, seguridad alimentaria, agua/saneamiento
- **Dimensión 2 (L2)** - Transformation Capacity (73 indicadores): energía, transporte, infraestructura digital
- **Dimensión 3 (L3)** - Human Capital (76 indicadores): educación, innovación, demografía
- **Dimensión 4 (L4)** - Social Cohesion (52 indicadores): desigualdad, mercado laboral, urbanización

**Metodología Dual:**
- **Índices normalizados (0-1)**: Para comparaciones entre países y radar charts → Usar `/api/sro/indices`
- **Valores absolutos**: Para infografías de país y series temporales → Usar `/api/sro/data`

**Resultados SRO 2023:**

| Ranking | País | SRO Composite | Dim 1 (L1) | Dim 2 (L2) | Dim 3 (L3) | Dim 4 (L4) |
|---------|------|---------------|------------|------------|------------|------------|
| 1 | Indonesia | 0.604 | 0.551 | 0.785 | 0.593 | 0.330 |
| 2 | Vietnam | 0.595 | 0.605 | 0.672 | 0.496 | 0.470 |
| 3 | Malaysia | 0.557 | 0.318 | 0.782 | 0.437 | 0.403 |

**Script de Cálculo:** `scripts/01_calculate_SRO_indices.R`
**Índices Guardados:** `data/processed/SRO/SRO_INDICES.csv` (195 observaciones, 1960-2024)
**Documentación:** `docs/SRO_INDEX_METHODOLOGY.md`

---

## 🌐 API REST

El backend provee una API REST completa para acceder a datos e índices:

### Endpoints SRO

#### 1. Obtener Índices Normalizados (0-1)
```bash
GET http://localhost:6001/api/sro/indices?year=2023&countries=VNM,IDN,MYS
```

**Respuesta:**
```json
{
  "Year": 2023,
  "Countries": [
    {
      "Country": "Indonesia",
      "ISO3": "IDN",
      "Year": 2023,
      "L1_index": 0.551,
      "L2_index": 0.785,
      "L3_index": 0.593,
      "L4_index": 0.330,
      "Sup_index": 0.759,
      "SRO_composite": 0.604
    }
  ],
  "Metadata": {
    "Source": "SRO_INDICES.csv",
    "Methodology": "Min-Max Normalization",
    "Reference": "See docs/SRO_INDEX_METHODOLOGY.md",
    "DataPeriod": "1960-2024"
  }
}
```

**Uso:** Radar charts, comparaciones entre países, rankings

#### 2. Obtener Datos Absolutos (Valores Reales)
```bash
GET http://localhost:6001/api/sro/data?year=2023&countries=VNM,IDN,MYS
```

**Respuesta:**
```json
{
  "Year": 2023,
  "Countries": [
    {
      "Country": "Indonesia",
      "ISO3": "IDN",
      "Year": 2023,
      "L1": {
        "Health_LifeExpectancy_WDI": 71.5,
        "Food_CaloriesPerCapita_FAO": 2950,
        ...
      },
      "L2": { ... },
      "L3": { ... },
      "L4": { ... },
      "Sup": { ... }
    }
  ]
}
```

**Uso:** Infografías de país, series temporales, tablas detalladas

#### 3. Series Temporales
```bash
GET http://localhost:6001/api/sro/timeseries/VNM/LifeExpectancy?startYear=2000&endYear=2023
```

#### 4. Dimensiones Disponibles
```bash
GET http://localhost:6001/api/sro/dimensions
```

#### 5. Países Disponibles
```bash
GET http://localhost:6001/api/sro/countries
```

---

## 🧪 Análisis Econométrico

El proyecto incluye scripts completos para análisis econométrico con datos panel:

```R
library(plm)

# Cargar datos
db <- read_csv("data/processed/MACRODATABASE_V10/MACRODATABASE_V10_with_SRO.csv")

# Preparar panel data
pdata <- pdata.frame(db, index = c("iso3", "year"))

# Modelo: Efecto de SDI en crecimiento económico
model_fe <- plm(
  Y_pc_growth ~ SDI_v2.0 + log_Y_pc + GFK_pct_gdp + Trade_pct_gdp,
  data = pdata,
  model = "within",
  effect = "twoways"
)

summary(model_fe)
```

**Ver:** `docs/methodology/09_ECONOMETRIC_APPLICATIONS_DEPENDENCY.md` para 7 hipótesis testeables con código completo.

---

## 🌐 Análisis de Redes

El proyecto incluye análisis de redes de comercio global usando BACI + igraph:

```R
library(igraph)
library(tidygraph)

# Construir red de comercio
trade_network <- build_trade_network(year = 2023)

# Calcular centralidades
betw <- betweenness(trade_network, directed = TRUE)
degree <- degree(trade_network, mode = "all")

# Detectar comunidades
communities <- cluster_louvain(trade_network)
```

**Ver:** `docs/methodology/11_NETWORK_ANALYSIS_METODOLOGIA.md` para metodología completa.

---

## 📈 Fuentes de Datos

| Fuente | Institución | Variables | Período | Uso Principal |
|--------|-------------|-----------|---------|---------------|
| **WDI** | World Bank | 183 | 1960-2024 | CD, FD, PD, TD, DD |
| **BACI** | CEPII | 5000+ productos | 1995-2023 | CD, ND |
| **OECD TiVA** | OECD | 50+ | 1995-2020 | PD, ND |
| **KAOPEN** | Chinn-Ito | 1 | 1970-2021 | SMC |
| **CBI** | Garriga | 1 | 1970-2021 | SMC |
| **OECD FDI Reg** | OECD | 4 | 1997-2023 | SMC |
| **IFS** | IMF | 100+ | 1960-2024 | FD, CH |
| **WIPO** | WIPO | 20+ | 1980-2023 | TD |
| **UNESCO** | UNESCO | 50+ | 1970-2024 | ESR, TD |
| **PWT** | U. Groningen | 50+ | 1960-2019 | DD (wage share) |

**Ver:** `docs/methodology/08_FUENTES_DATOS.md` para detalles completos de fuentes y pipeline.

---

## ✅ Validación y Robustez

Todos los índices han pasado 10 tests de validación:

- ✅ Varianza explicada por PC1 (>50%)
- ✅ Loadings positivos y balanceados
- ✅ Estabilidad temporal (correlación >0.90)
- ✅ Robustez a normalización (correlación >0.95)
- ✅ Robustez a exclusión de variables
- ✅ Robustez a método de agregación
- ✅ Validación externa con índices de referencia
- ✅ Análisis de outliers
- ✅ Replicabilidad (diferencia <0.0001)
- ✅ Consistency checks

**Ver:** `docs/methodology/13_VALIDACION_ROBUSTEZ.md` para resultados completos.

---

## 🔧 Desarrollo

### Roadmap

**Fase 1: Documentación Metodológica** → ✅ **COMPLETADA**
- [x] 16 documentos metodológicos (800+ páginas)
- [x] SDI v1.5 y v2.0 completamente documentados
- [x] CH, ESR v2, SMC documentados
- [x] Pipeline de datos documentado
- [x] Tests de validación completados

**Fase 2: Backend y API** → 🔄 **En Progreso**
- [x] API REST funcional (puerto 6001)
- [x] Servicio RAG integrado (puerto 6001)
- [x] Endpoints SRO completados (`/api/sro/indices`, `/api/sro/data`, `/api/sro/timeseries`)
- [x] SRO: Índices normalizados calculados y servidos
- [ ] Endpoints para SDI, CH, ESR, SMC
- [ ] Sistema de caché optimizado

**Fase 3: Frontend** → 🔄 **En Progreso**
- [x] Dashboard base con tabs (SDI, Descriptive, Network, Econometric, SRO)
- [ ] SRO: Integrar `/api/sro/indices` para radar charts
- [ ] SRO: Mostrar valores absolutos en infografía de país
- [ ] SRO: Implementar mapa interactivo con zoom por país
- [ ] Visualizaciones dinámicas para SDI v2.0
- [ ] Sistema de reportes automáticos con Claude AI

**Fase 4: SMC Completado** → ⏳ **Pendiente**
- [ ] Completar 7 componentes de SMC
- [ ] Validación de SMC
- [ ] Integración en SDI v3.0

---

## 📝 Citación

Si utilizas este proyecto en investigación académica, por favor cita:

```
López, E. (2026). Dependency Lab 3.0: A Comprehensive System for Measuring
Structural Dependency in the Global Economy. [Software].
https://github.com/[tu-usuario]/Dependency_Lab_3.0
```

---

## 📧 Contacto

**Proyecto:** Dependency Lab 3.0
**Autor:** Emiliano López
**Colaborador:** Claude Code (Anthropic)
**Última actualización:** 30 de Marzo, 2026

---

## 📄 Licencia

[Pendiente definir licencia]

---

## 🙏 Agradecimientos

- CEPII por datos BACI
- OECD por TiVA database
- World Bank por WDI
- Chinn & Ito por KAOPEN
- Garriga por CBI database
- Penn World Table team

---

**Estado del Proyecto:** ✅ Operativo - Documentación Completa
