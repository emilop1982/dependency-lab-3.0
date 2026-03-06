# 00_data_preparation/ - Data Pipeline Scripts

---

## PURPOSE

This folder contains scripts that **prepare and enrich the raw data** to generate `MACRODATABASE_V8_OFFICIAL.csv`, which is used by the main SDI scripts.

⚠️ **IMPORTANT:** These scripts are **OPTIONAL** for most users. The processed database `MACRODATABASE_V8_OFFICIAL.csv` is already available in `01_data/raw/`.

**Only run these scripts if:**
- You want to update the database with new raw data
- You need to understand how variables like `BARAN`, `capital_import_dependency`, or network metrics are calculated
- You're extending the database to new countries or years

---

## PIPELINE OVERVIEW

```
RAW DATA SOURCES
├── World Bank WDI
├── OECD TiVA
└── BACI trade data
    ↓
00_data_preparation/ SCRIPTS (5 scripts)
├── 01_data_manager.R          → Clean and validate data
├── 02_capital_imports.R        → Calculate capital import dependency
├── 03_network_metrics.R        → Calculate trade network metrics
├── 04_tiva_completion.R        → Complete TiVA gaps (1996-1998, 2021-2023)
└── 05_baran_ratio.R            → Calculate Baran ratio (surplus analysis)
    ↓
MACRODATABASE_V8_OFFICIAL.csv
    ↓
02_scripts/ MAIN PIPELINE (3 scripts)
├── 01_generate_sdi.R           → PCA to create SDI
├── 02_generate_outputs.R       → Maps, tables, rankings
└── 03_generate_time_series.R  → Time series plots
    ↓
FINAL OUTPUTS
```

---

## SCRIPTS

### 01_data_manager.R

**Purpose:** Load, clean, and validate MACRODATABASE

**Functions:**
- Load MACRODATABASE from raw sources
- Convert string variables to numeric
- Detect and handle missing values
- Interpolate time series gaps (max 3 years)
- Detect outliers (IQR method)
- Quality control checks
- Generate metadata

**Input:**
- `01_data/raw/MACRODATABASE_V*.csv` (original WDI + TiVA merge)

**Output:**
- `01_data/processed/MACRODATABASE_V*_cleaned.csv`
- Quality control reports
- Metadata files

**Time:** ~2 minutes

---

### 02_capital_imports.R

**Purpose:** Calculate Capital Import Dependency from BACI trade data

**Formula:**
```
Capital Import Dependency = Capital Imports / GFK

Where:
- Capital Imports = Sum of imports in HS92 chapters 84-90
  (machinery, electrical equipment, vehicles, instruments)
- GFK = Gross Fixed Capital Formation
```

**Process:**
1. Load BACI HS92 files (1996-2023)
2. Filter capital goods codes (84-90, 6-digit)
3. Aggregate imports by country-year
4. Calculate ratio with GFK from MACRODATABASE

**Input:**
- `01_data/raw/BACI_HS92_Y*.csv` (28 files, 1996-2023)
- `01_data/raw/product_codes_HS92_V202501.csv`
- MACRODATABASE (for GFK)

**Output:**
- `01_data/processed/capital_imports_raw.csv`
- `01_data/processed/capital_import_dependency.csv`

**Time:** ~15-20 minutes (large BACI files)

**Note:** This creates the `capital_import_dependency` variable used in CD (Commercial Dependency) dimension.

---

### 03_network_metrics.R

**Purpose:** Calculate trade network metrics (degree, betweenness, closeness)

**Metrics calculated:**
- **Degree (in/out):** Number of trade partners
- **Weighted degree:** Trade volume with partners
- **Betweenness:** Position as intermediary in global trade
- **Closeness:** Distance to other countries in network
- **Network asymmetry:** Difference between in-degree and out-degree

**Input:**
- BACI trade data
- Country mapping

**Output:**
- Network metrics added to MACRODATABASE

**Usage:** These metrics feed into ND (Network Dependency) dimension.

**Time:** ~10 minutes

---

### 04_tiva_completion.R

**Purpose:** Complete TiVA variables for missing years

**Problem:** OECD TiVA database has gaps:
- 1996-1998: TiVA not available
- 2021-2023: TiVA not yet published

**Solution:** Multiple imputation strategies
1. **Linear interpolation** for short gaps (1-3 years)
2. **Exponential smoothing** for longer gaps
3. **Growth rate extrapolation** for recent years
4. **Cross-country validation** using similar economies

**Variables completed:**
- VAX_IN (domestic VA in exports)
- DFD_FVA (foreign VA in domestic demand)
- FFD_DVA (domestic VA in foreign demand)
- GVC_Backward_Index
- Sectoral VALU variables

**Input:**
- MACRODATABASE with TiVA gaps
- Historical growth rates

**Output:**
- `01_data/processed/MACRODATABASE_TiVA_completed.csv`
- Imputation validation reports

**Time:** ~5 minutes

---

### 05_baran_ratio.R

**Purpose:** Calculate Baran Ratio (surplus utilization indicator)

**Formula:**
```
BARAN = GFK / SURPLUS

Where:
- SURPLUS = VA - W (Value Added minus Wage Bill)
- GFK = Gross Fixed Capital Formation
```

**Interpretation:**
- High BARAN → Larger portion of surplus invested in capital
- Low BARAN → Surplus used for other purposes (consumption, finance, etc.)

**Theoretical framework:** Marxist Political Economy (Paul Baran)

**Input:**
- MACRODATABASE with Y (GDP), WS (Wage Share), GFK

**Output:**
- BARAN variable added to MACRODATABASE

**Usage:**
- Used in analysis of surplus utilization patterns
- Complementary indicator for dependency analysis
- Available for additional research

**Time:** ~1 minute

---

## COMPLETE WORKFLOW

### Option A: Use Existing Database (RECOMMENDED)

```bash
# Skip data preparation entirely
# Use MACRODATABASE_V8_OFFICIAL.csv directly

cd /Users/emiliano/Desktop/SDI-Lopez-2025
Rscript 02_scripts/01_generate_sdi.R
Rscript 02_scripts/02_generate_outputs.R
Rscript 02_scripts/03_generate_time_series.R
```

**Time:** ~5 minutes

---

### Option B: Regenerate Complete Database

```bash
cd /Users/emiliano/Desktop/SDI-Lopez-2025

# STEP 0: Data preparation (creates MACRODATABASE_V8)
Rscript 00_data_preparation/01_data_manager.R
Rscript 00_data_preparation/02_capital_imports.R
Rscript 00_data_preparation/03_network_metrics.R
Rscript 00_data_preparation/04_tiva_completion.R
Rscript 00_data_preparation/05_baran_ratio.R

# STEP 1-3: SDI generation and outputs
Rscript 02_scripts/01_generate_sdi.R
Rscript 02_scripts/02_generate_outputs.R
Rscript 02_scripts/03_generate_time_series.R
```

**Time:** ~40 minutes (mostly capital imports processing)

---

## REQUIREMENTS

### Data Files Needed

**For 02_capital_imports.R:**
- BACI_HS92_Y1996_V202501.csv through BACI_HS92_Y2023_V202501.csv (28 files)
- product_codes_HS92_V202501.csv
- country_codes_V202501b.csv

**For other scripts:**
- MACRODATABASE_V4_con_EWN.csv (WDI + TiVA base)

**Where to get BACI data:**
- Website: http://www.cepii.fr/CEPII/en/bdd_modele/bdd_modele_item.asp?id=37
- Register for free access
- Download HS92 classification (1996-2023)

---

## VARIABLES GENERATED

### From 02_capital_imports.R
- `capital_import_dependency` → Used in CD dimension

### From 03_network_metrics.R
- `degree_in`, `degree_out` → Used in ND dimension
- `weighted_in`, `weighted_out`
- `betweenness` → Used in ND dimension
- `closeness`
- `network_asymmetry` → Used in ND dimension

### From 04_tiva_completion.R
- `VAX_IN` → Used in PD dimension (removed from CD in v1.5!)
- `DFD_FVA` → Used in PD dimension (removed from CD in v1.5!)
- `FFD_DVA` → Used in DD dimension
- `GVC_Backward_Index` → Used in PD dimension

### From 05_baran_ratio.R
- `BARAN` → Supplementary analysis (not in SDI dimensions)

---

## WHEN TO RUN THESE SCRIPTS

### Update BACI data (annual)
→ Re-run `02_capital_imports.R`

### New TiVA release
→ Re-run `04_tiva_completion.R`

### Add new countries
→ Re-run entire pipeline (01-05)

### Update WDI data
→ Re-run entire pipeline (01-05)

### Change methodology
→ Modify relevant script and re-run downstream steps

---

## ARCHIVED VERSIONS

Old versions of these scripts (with different names and structures) are in:
```
99_archive/versions_1.0_to_1.4/scripts/
├── paso_01_macrodatabase/
├── paso_02_capital_imports/
├── paso_03_network_metrics/
├── paso_04_tiva_completion/
└── paso_09_calculos_extras/
```

**Do not use archived versions** - they contain outdated formulas and logic.

---

## TROUBLESHOOTING

### BACI files not found
→ Download from CEPII website or use existing MACRODATABASE_V8_OFFICIAL.csv

### Memory issues with BACI processing
→ Close other applications, use 64-bit R, or process years sequentially

### TiVA completion warnings
→ Normal for 1996-1998 and 2021-2023, check validation reports

### Missing packages
```r
install.packages(c("dplyr", "readr", "data.table", "tidyr", "zoo"))
```

---

## TECHNICAL NOTES

### Capital goods classification (HS92)
- **Chapter 84:** Nuclear reactors, boilers, machinery
- **Chapter 85:** Electrical machinery and equipment
- **Chapter 86:** Railway locomotives and rolling stock
- **Chapter 87:** Vehicles (excluding railway)
- **Chapter 88:** Aircraft and spacecraft
- **Chapter 89:** Ships and floating structures
- **Chapter 90:** Optical, measuring, medical instruments

### Network metrics calculation
Uses weighted directed trade network where:
- Nodes = Countries
- Edges = Bilateral trade flows
- Weights = Trade value (USD)

### TiVA imputation validation
All imputations validated against:
- Historical trends
- Regional averages
- Cross-country correlations
- Economic theory expectations

---

**Created:** March 5, 2026
**Purpose:** Document data preparation pipeline for SDI v1.5
**Status:** Optional - database already prepared in V8
