# SDI v1.5 - Synthetic Dependency Index

**Author:** Emiliano López
**Version:** 1.5
**Date:** March 5, 2026
**Status:** Production Ready ✅

---

## OVERVIEW

The **Synthetic Dependency Index (SDI) v1.5** measures structural dependency across six key dimensions using Principal Component Analysis.

### Six Dimensions

1. **CD** - Commercial Dependency
2. **FD** - Financial Dependency
3. **PD** - Productive Dependency
4. **TD** - Technological Dependency
5. **ND** - Network Dependency
6. **DD** - Distributive Dependency

### Coverage

- **31 countries** with complete data
- **Period:** 1996-2023 (28 years for most countries)
- **Observations:** 856 country-year pairs
- **PC1 Variance Explained:** 41.61%

---

## QUICK START

### Option A: Standard Workflow (RECOMMENDED)

**Use the prepared database MACRODATABASE_V8_OFFICIAL.csv**

```bash
cd SDI-Lopez-2025

# 1. Generate SDI (PCA from 6 dimensions)
Rscript 02_scripts/01_generate_sdi.R

# 2. Generate outputs (tables, maps, rankings)
Rscript 02_scripts/02_generate_outputs.R

# 3. Generate time series visualizations
Rscript 02_scripts/03_generate_time_series.R
```

**Time:** ~5 minutes

---

### Option B: Complete Pipeline (Advanced)

**Regenerate MACRODATABASE from raw sources**

⚠️ Only needed if updating raw data or understanding variable construction

```bash
cd SDI-Lopez-2025

# STEP 0: Data preparation (creates MACRODATABASE_V8)
Rscript 00_data_preparation/01_data_manager.R
Rscript 00_data_preparation/02_capital_imports.R      # Needs BACI data
Rscript 00_data_preparation/03_network_metrics.R
Rscript 00_data_preparation/04_tiva_completion.R
Rscript 00_data_preparation/05_baran_ratio.R

# STEP 1-3: SDI generation and outputs (same as Option A)
Rscript 02_scripts/01_generate_sdi.R
Rscript 02_scripts/02_generate_outputs.R
Rscript 02_scripts/03_generate_time_series.R
```

**Time:** ~40 minutes (mostly BACI processing)

See: `00_data_preparation/README.md` for details

---

### Results:

```
03_outputs/
├── tables/SDI_v1.5_Ranking_Table.csv         # Rankings
├── maps/SDI_v1.5_World_Map.png               # World map
├── rankings/SDI_v1.5_Country_Rankings.png    # Country ranking chart
└── time_series/Brazil_dimensions_evolution.png
```

---

## TOP RANKINGS (Average 1996-2023)

### Most Dependent (Top 5)
1. **Thailand** - 0.9360
2. **Colombia** - 0.8460
3. **Mexico** - 0.8112
4. **Peru** - 0.8089
5. **Argentina** - 0.7630

### Least Dependent (Top 5)
1. **United States** - 0.0295
2. **Germany** - 0.2196
3. **Japan** - 0.3004
4. **China** - 0.3342
5. **France** - 0.3385

---

## PROJECT STRUCTURE

```
SDI-Lopez-2025/
│
├── README.md                           # This file
├── QUICKSTART.md                       # Quick usage guide
├── CHANGELOG.md                        # Version history v1.0→v1.5
│
├── 00_data_preparation/                # Data pipeline (OPTIONAL)
│   ├── 01_data_manager.R               # Clean/validate data
│   ├── 02_capital_imports.R            # Capital import dependency
│   ├── 03_network_metrics.R            # Trade network metrics
│   ├── 04_tiva_completion.R            # Complete TiVA gaps
│   ├── 05_baran_ratio.R                # Baran ratio (surplus)
│   └── README.md                       # Data preparation docs
│
├── 01_data/                            # Data files
│   ├── raw/
│   │   └── MACRODATABASE_V8_OFFICIAL.csv  # Main database (READY)
│   └── processed/
│       ├── SDI_v1.5_PANEL.csv            # Panel data (856 obs)
│       ├── SDI_v1.5_AVERAGES.csv         # Country averages
│       └── capital_import_dependency.csv  # From 00_data_preparation/
│
├── 02_scripts/                         # Main SDI scripts (START HERE)
│   ├── 01_generate_sdi.R               # Generate SDI from 6 dimensions
│   ├── 02_generate_outputs.R           # Maps, tables, rankings
│   ├── 03_generate_time_series.R       # Time series plots
│   └── utils/                          # Helper functions
│
├── 03_outputs/                         # Results
│   ├── tables/                         # 8 CSV files
│   ├── maps/                           # 3 PNG files
│   ├── rankings/                       # 2 PNG files
│   └── time_series/                    # 6 PNG files
│
├── 04_documentation/                   # Documentation
│   ├── 01_METHODOLOGY_v1.5.md          # Complete methodology
│   ├── 02_FORMULAS.md                  # Formulas for all dimensions
│   ├── 03_DATA_SOURCES.md              # Data sources
│   ├── 04_CRITICAL_FIXES.md            # Important fixes (CD)
│   └── 05_VERSION_HISTORY.md           # Version history
│
└── 99_archive/                         # Historical versions
    ├── versions_1.0_to_1.4/            # Old scripts
    ├── old_outputs/                    # Old outputs
    └── historical_docs/                # Old documentation
```

---

## KEY FEATURES

✅ **31 countries** including Malaysia
✅ **CD formula corrected** (March 5, 2026 - critical fix)
✅ **FD with 3 components** (Debt, Capital Flight, XR Volatility)
✅ **TD new formula** (separates production from exports)
✅ **Clean structure** (only v1.5 functional files)
✅ **Complete documentation** (methodology, formulas, sources)
✅ **Reproducible** (3 main scripts + 5 optional data prep scripts)
✅ **Variables documented** (BARAN ratio, capital imports, network metrics)

---

## DATA PREPARATION VARIABLES

The following variables in MACRODATABASE_V8 are generated by `00_data_preparation/` scripts:

### From 02_capital_imports.R
- **`capital_import_dependency`** → Ratio of capital goods imports to GFK
- Used in: **CD** (Commercial Dependency) dimension
- Source: BACI HS92 chapters 84-90 (machinery, equipment, vehicles)

### From 03_network_metrics.R
- **`degree_in`, `degree_out`** → Number of trade partners
- **`betweenness`** → Position as intermediary in global trade
- **`network_asymmetry`** → Difference between in-degree and out-degree
- Used in: **ND** (Network Dependency) dimension

### From 04_tiva_completion.R
- **`VAX_IN`** → Domestic value added in exports
- **`DFD_FVA`** → Foreign value added in domestic demand
- **`FFD_DVA`** → Domestic value added in foreign demand
- **`GVC_Backward_Index`** → Backward GVC participation
- Used in: **PD** (Productive Dependency) and **DD** (Distributive Dependency) dimensions

### From 05_baran_ratio.R
- **`BARAN`** → Ratio of capital formation to surplus (GFK/SURPLUS)
- Used in: Supplementary analysis (not in SDI dimensions)
- Framework: Marxist Political Economy

**Note:** All these variables are already calculated in MACRODATABASE_V8_OFFICIAL.csv

---

## WHAT'S NEW IN v1.5

### 🔴 CRITICAL FIX: CD Formula (March 5, 2026)

**Problem:** Brazil showed as LEAST commercially dependent (rank 31/31) when it exports 26% primary goods.

**Root cause:** CD included VAX_IN and DFD_FVA (productive indicators)

**Solution:**
- **Old:** `CD = (1/5) × [Share_Prim + Share_High_inv + VAX_IN + DFD_FVA + Capital_Imports]`
- **New:** `CD = (1/3) × [Share_Prim + Share_High_inv + Capital_Imports]`

**Result:** Brazil now rank 8/31 (SDI=0.602) ✅

See: `04_documentation/04_CRITICAL_FIXES.md`

### Other Major Changes

- **FD:** New 3-component formula (debt, capital flight, XR volatility)
- **TD:** Separates production capacity (VALU) from export structure (Share)
- **PD:** Removed WS, added VAX_IN and DFD_FVA from CD
- **Variance:** PC1 explains 41.61% (improved from ~38%)

---

## DOCUMENTATION

### Core Documents

- **[01_METHODOLOGY_v1.5.md](04_documentation/01_METHODOLOGY_v1.5.md)** - Complete methodology
- **[02_FORMULAS.md](04_documentation/02_FORMULAS.md)** - All formulas explained
- **[03_DATA_SOURCES.md](04_documentation/03_DATA_SOURCES.md)** - Data sources and processing
- **[04_CRITICAL_FIXES.md](04_documentation/04_CRITICAL_FIXES.md)** - Important fixes
- **[05_VERSION_HISTORY.md](04_documentation/05_VERSION_HISTORY.md)** - Version history

### Quick Guides

- **[QUICKSTART.md](QUICKSTART.md)** - Get started in 5 minutes
- **[CHANGELOG.md](CHANGELOG.md)** - What changed from v1.0 to v1.5

---

## REQUIREMENTS

### R Packages

```r
# Core
library(dplyr)
library(readr)
library(FactoMineR)

# Visualization
library(ggplot2)
library(sf)
library(rnaturalearth)
library(gridExtra)
library(viridis)
```

Install all:
```r
install.packages(c("dplyr", "readr", "FactoMineR", "ggplot2",
                   "sf", "rnaturalearth", "gridExtra", "viridis"))
```

---

## OUTPUTS GENERATED

### Tables (CSV)
- `SDI_v1.5_Ranking_Table.csv` - Full ranking with all dimensions
- `CD_Ranking_Table.csv` - Commercial Dependency ranking
- `FD_Ranking_Table.csv` - Financial Dependency ranking
- `PD_Ranking_Table.csv` - Productive Dependency ranking
- `TD_Ranking_Table.csv` - Technological Dependency ranking
- `ND_Ranking_Table.csv` - Network Dependency ranking
- `DD_Ranking_Table.csv` - Distributive Dependency ranking
- `SDI_v1.5_PANEL.csv` - Panel data (copied to tables/)

### Maps (PNG)
- `SDI_v1.5_World_Map.png` - World map with SDI
- `SDI_v1.5_Panel_1_CD_FD_PD.png` - Panel 1: CD, FD, PD
- `SDI_v1.5_Panel_2_TD_ND_DD.png` - Panel 2: TD, ND, DD

### Rankings (PNG)
- `SDI_v1.5_Country_Rankings.png` - All countries by quintile
- `SDI_v1.5_LatAm_Rankings.png` - Latin America comparison

### Time Series (PNG)
- `SDI_evolution_key_countries.png` - 9 key countries evolution
- `Brazil_dimensions_evolution.png` - Brazil 6 dimensions
- `LatAm_evolution.png` - Latin America comparison
- `Asia_evolution.png` - Asia comparison
- `Extreme_cases_comparison.png` - Top 5 vs Bottom 5
- `Dimensions_facet_selected_countries.png` - 4 countries × 6 dimensions

---

## CITATIONS

### Main Reference

López, E. (2025). *Synthetic Dependency Index v1.5: A Multidimensional Measure of Structural Dependency*. Working Paper.

### Data Sources

- OECD (2023). Trade in Value Added (TiVA) Database
- World Bank (2024). World Development Indicators
- CEPII (2024). BACI International Trade Database

---

## CHANGELOG

**v1.5 (March 2026):**
- 🔴 **CRITICAL:** CD formula fix (removed VAX_IN, DFD_FVA)
- FD: New 3-component formula
- TD: New formula (production vs exports)
- Malaysia added (31 countries)
- Variance improved to 41.61%

**v1.4 (March 2026):**
- TD and PD reorganization
- Korea data extended

**v1.2 (February 2026):**
- Korea and Malaysia data fixes

**v1.0 (Initial):**
- First release, 30 countries

See full changelog: [CHANGELOG.md](CHANGELOG.md)

---

## SUPPORT

For questions or issues:
- Check documentation: `04_documentation/`
- Review fixes: `04_documentation/04_CRITICAL_FIXES.md`
- Consult version history: `04_documentation/05_VERSION_HISTORY.md`

---

## LICENSE

[Add license information]

---

**Last Updated:** March 5, 2026
**Version:** 1.5 (CD CORRECTED)
**Status:** Production Ready ✅
