# 🎯 PLAN MAESTRO SDI v2.0 - Sistema Integrado Completo

**Fecha**: 6 Marzo 2026
**Versión**: 1.0
**Objetivo**: Actualizar SDI v1.5 → SDI v2.0 con CH + ESR + SMC + 42 países e integrar al Dependency Lab Dashboard

---

## 📊 I. ARQUITECTURA DEL SISTEMA INTEGRADO

### **Sistema Actual (SDI v1.5)**

```
┌─────────────────────────────────────────────────────────┐
│                   DEPENDENCY LAB v2.0                    │
├─────────────────────────────────────────────────────────┤
│                                                          │
│  [Frontend Dashboard]                                    │
│   ├── Tab 1: Network Analysis                          │
│   ├── Tab 2: Bilateral Trade                           │
│   ├── Tab 3: Regional Integration                      │
│   ├── Tab 4: SDI Analysis (básico)                     │
│   ├── Tab 5: Econometric Models                        │
│   └── Tab 6: AI Reports                                │
│                                                          │
│  [Backend .NET API]                                     │
│   ├── NetworkController.cs                             │
│   ├── DescriptiveController.cs                         │
│   ├── EconometricController.cs                         │
│   ├── SDIController.cs (básico)                        │
│   └── ReportController.cs                              │
│                                                          │
│  [Data Layer - R Scripts]                               │
│   ├── SDI-Lopez-2025/                                  │
│   │   ├── 00_data_preparation/ (5 scripts)             │
│   │   ├── 02_scripts/ (3 scripts SDI v1.5)             │
│   │   └── 01_data/raw/MACRODATABASE_V8.csv             │
│   │                                                     │
│   └── Datos: 31 países, 6 dimensiones                  │
│                                                          │
└─────────────────────────────────────────────────────────┘
```

### **Sistema Objetivo (SDI v2.0)**

```
┌─────────────────────────────────────────────────────────────────┐
│                  DEPENDENCY LAB v3.0 + SDI v2.0                  │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  [Frontend Dashboard - EXTENDIDO]                               │
│   ├── Tab 1-6: Existentes (actualizados)                       │
│   ├── Tab 7: SDI v2.0 Analysis ⭐ NUEVO                        │
│   ├── Tab 8: Components (CH + ESR + SMC) ⭐ NUEVO              │
│   └── Tab 9: Dependency Matrix (SDI × SMC) ⭐ NUEVO            │
│                                                                  │
│  [Backend .NET API - EXTENDIDO]                                 │
│   ├── Existentes (6 controllers)                               │
│   ├── SDIv2Controller.cs ⭐ NUEVO                              │
│   ├── CHController.cs ⭐ NUEVO                                 │
│   ├── ESRController.cs ⭐ NUEVO                                │
│   ├── SMCController.cs ⭐ NUEVO                                │
│   └── DependencyMatrixController.cs ⭐ NUEVO                   │
│                                                                  │
│  [Data Layer - Pipeline R Extendido]                            │
│   ├── 00_data_extraction/ ⭐ NUEVO (20 scripts)                │
│   │   ├── CH/ (5 scripts para 5 variables)                     │
│   │   ├── ESR/ (8 scripts para 8 variables)                    │
│   │   ├── SMC/ (7 scripts para 7 variables)                    │
│   │   └── countries/ (scripts para 11 países nuevos)           │
│   │                                                             │
│   ├── 01_data_processing/ ⭐ NUEVO (7 scripts)                 │
│   │   ├── 01_calculate_CH_index.R                              │
│   │   ├── 02_calculate_ESR_index.R                             │
│   │   ├── 03_calculate_SMC_index.R                             │
│   │   ├── 04_apply_adjustments.R (FD_adj, DD_adj)              │
│   │   ├── 05_generate_SDI_v2.0.R                               │
│   │   ├── 06_robustness_tests.R                                │
│   │   └── 07_generate_matrix_data.R (SDI × SMC)                │
│   │                                                             │
│   ├── 02_data_integration/ ⭐ NUEVO (1 script)                 │
│   │   └── 00_master_pipeline.R (orquesta todo)                 │
│   │                                                             │
│   └── MACRODATABASE_V9_OFFICIAL.csv ⭐ RESULTADO               │
│       (42 países, 6 dim + 20 vars + CH + ESR + SMC + SDI v2.0) │
│                                                                  │
└─────────────────────────────────────────────────────────────────┘
```

---

## 🔄 II. PIPELINE COMPLETO (RAW DATA → FRONTEND)

### **Diagrama de Flujo**

```
FUENTES DE DATOS EXTERNAS
├── World Bank (WDI, IDS, GHE)
├── IMF (COFER, GFS, GFCF)
├── OECD (TiVA, FDI Index)
├── ILO (SPD, Employment)
├── WHO (MMR, UHC)
├── UNESCO (Education)
├── UN-Habitat (Slums)
├── FAO (Food)
├── BIS (Debt data)
├── Chinn-Ito (KAOPEN)
├── Garriga (CBI)
└── Manual (Swap lines, Ratings)
    ↓
┌─────────────────────────────────────────────────────┐
│ FASE 1: EXTRACCIÓN DE DATOS (Semanas 1-4)          │
│ 00_data_extraction/ - 20 scripts R                 │
├─────────────────────────────────────────────────────┤
│ → CH/01_fc_debt.R           (BIS/WB)              │
│ → CH/02_swap_lines.R         (Manual)             │
│ → CH/03_sdr_weight.R         (IMF)                │
│ → CH/04_fx_reserves.R        (IMF COFER)          │
│ → CH/05_sov_rating.R         (Manual)             │
│                                                     │
│ → ESR/01_health_exp.R        (WHO)                │
│ → ESR/02_education_exp.R     (UNESCO)             │
│ → ESR/03_social_prot.R       (ILO)                │
│ → ESR/04_slums.R             (UN-Habitat)         │
│ → ESR/05_flfp.R              (ILO)                │
│ → ESR/06_mmr.R               (WHO)                │
│ → ESR/07_uhc.R               (WHO)                │
│ → ESR/08_food_sov.R          (FAO)                │
│                                                     │
│ → SMC/01_public_emp.R        (ILO)                │
│ → SMC/02_banking_cbi.R       (Garriga)            │
│ → SMC/03_gfcf_public.R       (IMF/PWT)            │
│ → SMC/04_kaopen.R            (Chinn-Ito)          │
│ → SMC/05_fdi_regulation.R    (OECD)               │
│ → SMC/06_monetary_sov.R      (Calculado)          │
│ → SMC/07_mva_pib.R           (UNIDO)              │
│                                                     │
│ → countries/add_vietnam.R                          │
│ → countries/add_south_africa.R                     │
│ → countries/add_indonesia.R                        │
│ → countries/add_turkey.R                           │
│ → countries/add_11_more.R                          │
└─────────────────────────────────────────────────────┘
    ↓
RAW DATA FILES (CSV individuales por variable)
    ↓
┌─────────────────────────────────────────────────────┐
│ FASE 2: PROCESAMIENTO (Semanas 5-10)               │
│ 01_data_processing/ - 7 scripts R                  │
├─────────────────────────────────────────────────────┤
│ → 01_calculate_CH_index.R                          │
│    - Normaliza 5 variables CH                      │
│    - Aplica ponderación teórica                    │
│    - Genera CH_index_panel.csv                     │
│                                                     │
│ → 02_calculate_ESR_index.R                         │
│    - Normaliza 8 variables ESR                     │
│    - Calcula FLFP × MMR interactiva                │
│    - 3 sub-dimensiones ponderadas                  │
│    - Genera ESR_index_panel.csv                    │
│                                                     │
│ → 03_calculate_SMC_index.R                         │
│    - Normaliza 7 variables SMC                     │
│    - 3 sub-dimensiones ponderadas                  │
│    - Genera SMC_index_panel.csv                    │
│                                                     │
│ → 04_apply_adjustments.R                           │
│    - FD_adj = FD_raw × (1 + 0.5×(1-CH))           │
│    - DD_adj = DD_raw × (1 + 0.5×(1-ESR))          │
│    - Genera adjusted_dimensions.csv                │
│                                                     │
│ → 05_generate_SDI_v2.0.R                           │
│    - PCA con 6 dimensiones (2 ajustadas)          │
│    - Extrae PC1 como SDI v2.0                      │
│    - Normaliza [0,1]                               │
│    - Genera SDI_v2.0_panel.csv                     │
│                                                     │
│ → 06_robustness_tests.R                            │
│    - Tests de sensibilidad k                       │
│    - Ponderaciones alternativas                    │
│    - Correlaciones v1.5 vs v2.0                    │
│    - Genera robustness_results/                    │
│                                                     │
│ → 07_generate_matrix_data.R                        │
│    - Merge SDI v2.0 × SMC                          │
│    - Calcula cuadrantes (4)                        │
│    - Genera dependency_matrix.csv                  │
└─────────────────────────────────────────────────────┘
    ↓
MACRODATABASE_V9_OFFICIAL.csv
(42 países × 28 años × 150+ variables)
    ↓
┌─────────────────────────────────────────────────────┐
│ FASE 3: BACKEND API (Semanas 11-12)                │
│ .NET Controllers                                    │
├─────────────────────────────────────────────────────┤
│ → SDIv2Controller.cs                                │
│    - GET /api/sdiv2/panel                          │
│    - GET /api/sdiv2/averages                       │
│    - GET /api/sdiv2/comparison (v1.5 vs v2.0)      │
│    - GET /api/sdiv2/country/{iso3}                 │
│                                                     │
│ → CHController.cs                                   │
│    - GET /api/ch/index                             │
│    - GET /api/ch/components (5 variables)          │
│    - GET /api/ch/adjustment (FD_raw vs FD_adj)     │
│                                                     │
│ → ESRController.cs                                  │
│    - GET /api/esr/index                            │
│    - GET /api/esr/components (8 variables)         │
│    - GET /api/esr/subdimensions (3)                │
│    - GET /api/esr/adjustment (DD_raw vs DD_adj)    │
│                                                     │
│ → SMCController.cs                                  │
│    - GET /api/smc/index                            │
│    - GET /api/smc/components (7 variables)         │
│    - GET /api/smc/subdimensions (3)                │
│                                                     │
│ → DependencyMatrixController.cs                     │
│    - GET /api/matrix/all                           │
│    - GET /api/matrix/quadrant/{n}                  │
│    - GET /api/matrix/trajectories                  │
└─────────────────────────────────────────────────────┘
    ↓
REST API ENDPOINTS
    ↓
┌─────────────────────────────────────────────────────┐
│ FASE 4: FRONTEND (Semanas 13-16)                   │
│ Dashboard Tabs                                      │
├─────────────────────────────────────────────────────┤
│ → Tab 7: SDI v2.0 Analysis                         │
│    - Comparación v1.5 vs v2.0                      │
│    - Impacto de ajustes CH/ESR                     │
│    - Rankings con/sin ajustes                      │
│    - Radar charts 6 dimensiones                    │
│                                                     │
│ → Tab 8: Components Deep Dive                      │
│    Sub-tab CH: 5 variables + FD_adj                │
│    Sub-tab ESR: 8 variables + DD_adj               │
│    Sub-tab SMC: 7 variables                        │
│    - Mapas coropléticos                            │
│    - Rankings por componente                       │
│    - Series temporales                             │
│                                                     │
│ → Tab 9: Dependency Matrix                         │
│    - Scatter plot SDI v2.0 × SMC                   │
│    - 4 cuadrantes color-coded                      │
│    - Filtros región/desarrollo                     │
│    - Trayectorias temporales                       │
│    - Quadrant summary cards                        │
└─────────────────────────────────────────────────────┘
    ↓
DEPENDENCY LAB v3.0 COMPLETO
```

---

## 📁 III. ESTRUCTURA DE ARCHIVOS COMPLETA

```
/Users/emiliano/Desktop/research_automation_agents/
│
├── SDI-Lopez-2025/                           # Proyecto R
│   │
│   ├── 00_data_extraction/                   # ⭐ NUEVO
│   │   ├── CH/
│   │   │   ├── 01_fc_debt.R
│   │   │   ├── 02_swap_lines.R
│   │   │   ├── 03_sdr_weight.R
│   │   │   ├── 04_fx_reserves.R
│   │   │   └── 05_sov_rating.R
│   │   ├── ESR/
│   │   │   ├── 01_health_exp.R
│   │   │   ├── 02_education_exp.R
│   │   │   ├── 03_social_prot.R
│   │   │   ├── 04_slums.R
│   │   │   ├── 05_flfp.R
│   │   │   ├── 06_mmr.R
│   │   │   ├── 07_uhc.R
│   │   │   └── 08_food_sov.R
│   │   ├── SMC/
│   │   │   ├── 01_public_emp.R
│   │   │   ├── 02_banking_cbi.R
│   │   │   ├── 03_gfcf_public.R
│   │   │   ├── 04_kaopen.R
│   │   │   ├── 05_fdi_regulation.R
│   │   │   ├── 06_monetary_sov.R
│   │   │   └── 07_mva_pib.R
│   │   ├── countries/
│   │   │   ├── add_vietnam.R
│   │   │   ├── add_south_africa.R
│   │   │   ├── add_indonesia.R
│   │   │   ├── add_turkey.R
│   │   │   └── add_11_more.R
│   │   └── README.md
│   │
│   ├── 01_data_processing/                   # ⭐ NUEVO
│   │   ├── 01_calculate_CH_index.R
│   │   ├── 02_calculate_ESR_index.R
│   │   ├── 03_calculate_SMC_index.R
│   │   ├── 04_apply_adjustments.R
│   │   ├── 05_generate_SDI_v2.0.R
│   │   ├── 06_robustness_tests.R
│   │   ├── 07_generate_matrix_data.R
│   │   ├── utils/
│   │   │   ├── normalization.R
│   │   │   └── validation.R
│   │   └── README.md
│   │
│   ├── 02_data_integration/                  # ⭐ NUEVO
│   │   ├── 00_master_pipeline.R
│   │   └── README.md
│   │
│   ├── 00_data_preparation/                  # ✅ EXISTENTE
│   │   ├── 01_data_manager.R
│   │   ├── 02_capital_imports.R
│   │   ├── 03_network_metrics.R
│   │   ├── 04_tiva_completion.R
│   │   └── 05_baran_ratio.R
│   │
│   ├── 02_scripts/                           # ✅ EXISTENTE (mantener para v1.5)
│   │   ├── 01_generate_sdi.R
│   │   ├── 02_generate_outputs.R
│   │   └── 03_generate_time_series.R
│   │
│   ├── 01_data/
│   │   ├── raw/
│   │   │   ├── MACRODATABASE_V8_OFFICIAL.csv     # ✅ Existente
│   │   │   ├── MACRODATABASE_V9_OFFICIAL.csv     # ⭐ Resultado final
│   │   │   ├── CH/                               # ⭐ Datos CH raw
│   │   │   │   ├── fc_debt_raw.csv
│   │   │   │   ├── swap_lines_manual.csv
│   │   │   │   ├── sdr_weights.csv
│   │   │   │   ├── fx_reserves_cofer.csv
│   │   │   │   └── sovereign_ratings.csv
│   │   │   ├── ESR/                              # ⭐ Datos ESR raw
│   │   │   │   ├── health_exp_who.csv
│   │   │   │   ├── education_exp_unesco.csv
│   │   │   │   ├── social_prot_ilo.csv
│   │   │   │   ├── slums_unhabitat.csv
│   │   │   │   ├── flfp_ilo.csv
│   │   │   │   ├── mmr_who.csv
│   │   │   │   ├── uhc_who.csv
│   │   │   │   └── food_sov_fao.csv
│   │   │   └── SMC/                              # ⭐ Datos SMC raw
│   │   │       ├── public_emp_ilo.csv
│   │   │       ├── cbi_garriga.csv
│   │   │       ├── gfcf_imf_pwt.csv
│   │   │       ├── kaopen_chinn_ito.csv
│   │   │       ├── fdi_regulation_oecd.csv
│   │   │       └── mva_unido.csv
│   │   │
│   │   └── processed/
│   │       ├── SDI_v1.5_PANEL.csv                # ✅ Existente
│   │       ├── SDI_v2.0_PANEL.csv                # ⭐ Nuevo
│   │       ├── CH_index_panel.csv                # ⭐ Nuevo
│   │       ├── ESR_index_panel.csv               # ⭐ Nuevo
│   │       ├── SMC_index_panel.csv               # ⭐ Nuevo
│   │       ├── dependency_matrix.csv             # ⭐ Nuevo
│   │       └── robustness/                       # ⭐ Tests
│   │           ├── sensitivity_k.csv
│   │           ├── correlation_v1_v2.csv
│   │           └── rankings_comparison.csv
│   │
│   ├── 03_outputs/
│   │   ├── tables/
│   │   ├── maps/
│   │   ├── rankings/
│   │   └── time_series/
│   │
│   └── 04_documentation/
│       ├── 01_METHODOLOGY_v2.0.md                # ⭐ Actualizar
│       ├── 02_FORMULAS_v2.0.md                   # ⭐ Actualizar
│       ├── 03_DATA_SOURCES_v2.0.md               # ⭐ Actualizar
│       └── 08_DECISIONES_METODOLOGICAS.md        # ⭐ Nuevo
│
├── API/ResearchAutomation.API/                   # Backend .NET
│   ├── Controllers/
│   │   ├── NetworkController.cs                  # ✅ Existente
│   │   ├── DescriptiveController.cs              # ✅ Existente
│   │   ├── EconometricController.cs              # ✅ Existente
│   │   ├── SDIController.cs                      # ✅ Existente (básico)
│   │   ├── ReportController.cs                   # ✅ Existente
│   │   ├── SDIv2Controller.cs                    # ⭐ Nuevo
│   │   ├── CHController.cs                       # ⭐ Nuevo
│   │   ├── ESRController.cs                      # ⭐ Nuevo
│   │   ├── SMCController.cs                      # ⭐ Nuevo
│   │   └── DependencyMatrixController.cs         # ⭐ Nuevo
│   │
│   ├── Models/
│   │   ├── SDIv2/                                # ⭐ Nuevo
│   │   │   ├── CHData.cs
│   │   │   ├── ESRData.cs
│   │   │   ├── SMCData.cs
│   │   │   ├── SDIv2Response.cs
│   │   │   └── AdjustmentComparison.cs
│   │   └── Matrix/                               # ⭐ Nuevo
│   │       ├── MatrixPosition.cs
│   │       ├── QuadrantDefinition.cs
│   │       └── MatrixStats.cs
│   │
│   └── Data/
│       └── MACRODATABASE_V9_OFFICIAL.csv         # ⭐ Symlink desde SDI-Lopez-2025
│
└── frontend/public/
    ├── dashboard-with-ai-reports.html            # ✅ Existente
    ├── dashboard-v3.html                         # ⭐ Nuevo (con SDI v2.0)
    └── js/
        ├── sdiv2.js                              # ⭐ Nuevo
        ├── components.js                         # ⭐ Nuevo
        └── matrix.js                             # ⭐ Nuevo
```

---

## 📝 IV. SCRIPTS DETALLADOS - FASE 1: EXTRACCIÓN

### 4.1. Template de Script de Extracción

**Todos los scripts siguen este patrón estándar:**

```r
# ===================================================================
# [NOMBRE DEL SCRIPT]
# ===================================================================
# Propósito: [Descripción]
# Variable destino: [nombre_variable]
# Fuente: [URL o fuente]
# Periodo: 1996-2023
# Países: 42
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  [TÍTULO DEL SCRIPT]                                          ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# Cargar paquetes
library(dplyr)
library(readr)
library(tidyr)

# Configuración
source("00_setup/00_config.R")
OUTPUT_DIR <- "01_data/raw/[CH|ESR|SMC]/"
dir.create(OUTPUT_DIR, recursive = TRUE, showWarnings = FALSE)

# Lista de 42 países (ISO3)
COUNTRIES_42 <- c(
  # 31 existentes
  "ARG", "AUS", "AUT", "BEL", "BRA", "CAN", "CHL", "CHN", "COL", "CRI",
  "DNK", "FIN", "FRA", "DEU", "IND", "IRL", "ITA", "JPN", "MYS", "MEX",
  "NLD", "NZL", "NOR", "PER", "KOR", "ESP", "SWE", "CHE", "THA", "GBR", "USA",
  # 11 nuevos
  "VNM", "ZAF", "IDN", "TUR", "RUS", "EGY", "PHL", "ECU", "PRY", "URY", "BOL"
)

# ===================================================================
# STEP 1: DESCARGAR DATOS
# ===================================================================

cat("📥 Descargando datos de [FUENTE]...\n")

# [CÓDIGO ESPECÍFICO DE DESCARGA SEGÚN FUENTE]
# Ejemplos:
# - API: httr::GET(), jsonlite::fromJSON()
# - WDI: wbstats::wb_data()
# - CSV directo: readr::read_csv()
# - Manual: readxl::read_excel() de archivo compilado

# ===================================================================
# STEP 2: LIMPIAR Y FILTRAR
# ===================================================================

cat("🧹 Limpiando y filtrando datos...\n")

data_cleaned <- raw_data %>%
  filter(iso3 %in% COUNTRIES_42) %>%
  filter(year >= 1996 & year <= 2023) %>%
  select(iso3, pais, year, [variable_name]) %>%
  arrange(iso3, year)

# ===================================================================
# STEP 3: VALIDAR
# ===================================================================

cat("✅ Validando datos...\n")

# Chequear cobertura
coverage <- data_cleaned %>%
  group_by(iso3) %>%
  summarise(
    n_years = n(),
    pct_complete = n() / 28 * 100,
    n_missing = sum(is.na([variable_name])),
    pct_missing = n_missing / n() * 100
  )

# Reportar problemas
problematic <- coverage %>%
  filter(pct_missing > 30)

if (nrow(problematic) > 0) {
  cat("⚠️  Países con >30% datos faltantes:\n")
  print(problematic)
}

# ===================================================================
# STEP 4: GUARDAR
# ===================================================================

cat("💾 Guardando resultados...\n")

# Guardar datos raw
write_csv(data_cleaned, file.path(OUTPUT_DIR, "[filename]_raw.csv"))

# Guardar reporte de cobertura
write_csv(coverage, file.path(OUTPUT_DIR, "[filename]_coverage.csv"))

# ===================================================================
# STEP 5: RESUMEN
# ===================================================================

cat("\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat("✅ COMPLETADO\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat(sprintf("  Países procesados: %d\n", length(unique(data_cleaned$iso3))))
cat(sprintf("  Observaciones totales: %d\n", nrow(data_cleaned)))
cat(sprintf("  Periodo: %d-%d\n", min(data_cleaned$year), max(data_cleaned$year)))
cat(sprintf("  Missing global: %.1f%%\n", sum(is.na(data_cleaned[[4]])) / nrow(data_cleaned) * 100))
cat(sprintf("  Archivo guardado: %s\n", file.path(OUTPUT_DIR, "[filename]_raw.csv")))
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n")
```

### 4.2. Scripts CH (Currency Hierarchy) - 5 Scripts

#### **CH/01_fc_debt.R** - Foreign Currency Debt Ratio

```r
# Variable: Foreign currency debt / Total debt
# Fuente: BIS Locational Banking Statistics o World Bank IDS
# Proxy: External debt / Total debt

# Descarga
library(wbstats)

indicators <- c(
  "DT.DOD.DECT.CD",    # External debt stocks (current US$)
  "GC.DOD.TOTL.GD.ZS"  # Central government debt, total (% of GDP)
)

raw_data <- wb_data(
  indicator = indicators,
  country = COUNTRIES_42,
  start_date = 1996,
  end_date = 2023
)

# Cálculo del ratio
data_processed <- raw_data %>%
  mutate(
    fc_debt_ratio = DT.DOD.DECT.CD / (GC.DOD.TOTL.GD.ZS / 100 * NY.GDP.MKTP.CD)
  ) %>%
  # Limitar a [0, 1]
  mutate(fc_debt_ratio = pmin(1, pmax(0, fc_debt_ratio)))
```

#### **CH/02_swap_lines.R** - Swap Line Access

```r
# Variable: Acceso a líneas swap de bancos centrales
# Fuente: MANUAL - Compilación de Fed, ECB, PBOC
# Codificación: 1.0 = permanente, 0.5 = temporal, 0.0 = sin acceso

# Tabla manual (actualizar anualmente)
swap_lines_2024 <- tribble(
  ~iso3, ~swap_access, ~type,
  "USA", 1.0, "Self (issuer)",
  "CAN", 1.0, "Fed permanent",
  "GBR", 1.0, "Fed permanent",
  "JPN", 1.0, "Fed permanent",
  "CHE", 1.0, "Fed permanent",
  "AUT", 1.0, "ECB (Eurozone)",
  "BEL", 1.0, "ECB (Eurozone)",
  "DEU", 1.0, "ECB (Eurozone)",
  "ESP", 1.0, "ECB (Eurozone)",
  "FIN", 1.0, "ECB (Eurozone)",
  "FRA", 1.0, "ECB (Eurozone)",
  "IRL", 1.0, "ECB (Eurozone)",
  "ITA", 1.0, "ECB (Eurozone)",
  "NLD", 1.0, "ECB (Eurozone)",
  "CHN", 0.5, "PBOC bilateral (selective)",
  "KOR", 0.5, "Fed temporary (crisis)",
  "BRA", 0.5, "Fed temporary (crisis)",
  "MEX", 0.5, "Fed temporary (crisis)",
  "AUS", 0.5, "Fed temporary (crisis)",
  # Resto = 0.0 (sin acceso)
)

# Expandir para todos los países y años
data_processed <- expand.grid(
  iso3 = COUNTRIES_42,
  year = 1996:2023
) %>%
  left_join(swap_lines_2024, by = "iso3") %>%
  mutate(swap_access = if_else(is.na(swap_access), 0.0, swap_access))
```

#### **CH/03_sdr_weight.R** - SDR Basket Weight

```r
# Variable: Peso en la canasta SDR del FMI
# Fuente: IMF SDR Factsheet
# Valores 2023: USD 43.38%, EUR 29.31%, CNY 12.28%, JPY 7.59%, GBP 7.44%

sdr_weights_2023 <- tribble(
  ~iso3, ~sdr_weight,
  "USA", 0.4338,
  "AUT", 0.2931 / 19,  # EUR distribuido entre Eurozona
  "BEL", 0.2931 / 19,
  "DEU", 0.2931 / 19,
  "ESP", 0.2931 / 19,
  "FIN", 0.2931 / 19,
  "FRA", 0.2931 / 19,
  "IRL", 0.2931 / 19,
  "ITA", 0.2931 / 19,
  "NLD", 0.2931 / 19,
  "CHN", 0.1228,
  "JPN", 0.0759,
  "GBR", 0.0744
)

# Expandir a todos los años
data_processed <- expand.grid(
  iso3 = COUNTRIES_42,
  year = 1996:2023
) %>%
  left_join(sdr_weights_2023, by = "iso3") %>%
  mutate(sdr_weight = if_else(is.na(sdr_weight), 0.0, sdr_weight))
```

#### **CH/04_fx_reserves.R** - Currency Internationalization

```r
# Variable: % de reservas internacionales globales en la moneda
# Fuente: IMF COFER Database
# URL: https://data.imf.org/?sk=E6A5F467-C14B-4AA8-9F6D-5A09EC4E62A4

library(IMFData)

# Descargar COFER data
cofer_data <- IMFData::DataflowMethod(
  DatabaseID = "COFER",
  StartDate = "1996",
  EndDate = "2023"
)

# Procesar shares por moneda
fx_shares <- cofer_data %>%
  filter(Currency %in% c("USD", "EUR", "JPY", "GBP", "CNY")) %>%
  select(year, currency, share_of_total_reserves)

# Mapear a países
currency_mapping <- tribble(
  ~currency, ~iso3,
  "USD", "USA",
  "EUR", c("AUT", "BEL", "DEU", "ESP", "FIN", "FRA", "IRL", "ITA", "NLD"),
  "JPY", "JPN",
  "GBP", "GBR",
  "CNY", "CHN"
)

# Expandir y asignar
# ... (código de mapeo)
```

#### **CH/05_sov_rating.R** - Sovereign Risk Premium

```r
# Variable: Rating soberano convertido a escala numérica
# Fuente: S&P, Moody's, Fitch vía Trading Economics
# Escala: AAA=21, D=1

# Compilación manual (actualizar semestralmente)
sovereign_ratings_2024 <- tribble(
  ~iso3, ~rating_sp, ~rating_numeric,
  "USA", "AA+", 20,
  "DEU", "AAA", 21,
  "CHE", "AAA", 21,
  "NLD", "AAA", 21,
  "AUS", "AAA", 21,
  "CAN", "AAA", 21,
  "DNK", "AAA", 21,
  "NOR", "AAA", 21,
  "SWE", "AAA", 21,
  "GBR", "AA", 19,
  "FRA", "AA", 19,
  # ... (continuar para 42 países)
  "ARG", "CCC+", 6,
  "VNM", "BB", 11
)

# Normalizar a [0, 1]
data_processed <- sovereign_ratings_2024 %>%
  mutate(sov_rating_norm = rating_numeric / 21)

# Expandir temporalmente (ratings cambian lentamente)
# Interpolar cambios entre años
```

---

**(Continúa en siguiente mensaje - Este archivo es muy extenso. ¿Quieres que continúe con las secciones ESR, SMC, y el resto del plan?)**
