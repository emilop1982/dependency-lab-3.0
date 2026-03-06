# 02_scripts/ - R Scripts

---

## MAIN SCRIPTS (Run in order)

### 01_generate_sdi.R

**Purpose:** Generate SDI from 6 dimensions using PCA

**Input:**
- `01_data/raw/MACRODATABASE_V8_OFFICIAL.csv`

**Process:**
1. Load database
2. Filter complete cases (all 6 dimensions available)
3. Standardize dimensions
4. Run PCA
5. Extract PC1 as SDI
6. Normalize SDI to [0, 1]

**Output:**
- `01_data/processed/SDI_v1.5_PANEL.csv` (856 observations)
- `01_data/processed/SDI_v1.5_AVERAGES.csv` (31 countries)

**Time:** ~1 minute

**Usage:**
```bash
Rscript 02_scripts/01_generate_sdi.R
```

---

### 02_generate_outputs.R

**Purpose:** Generate tables, maps, and rankings

**Input:**
- `01_data/processed/SDI_v1.5_AVERAGES.csv`

**Output:**
- **Tables (8 CSV):**
  - SDI_v1.5_Ranking_Table.csv
  - CD/FD/PD/TD/ND/DD_Ranking_Table.csv (6 dimensions)
  - SDI_v1.5_PANEL.csv (copy)

- **Maps (3 PNG):**
  - SDI_v1.5_World_Map.png
  - SDI_v1.5_Panel_1_CD_FD_PD.png
  - SDI_v1.5_Panel_2_TD_ND_DD.png

- **Rankings (2 PNG):**
  - SDI_v1.5_Country_Rankings.png (31 countries)
  - SDI_v1.5_LatAm_Rankings.png (6 LatAm countries)

**Features:**
- Viridis color scale (lighter = less dependent)
- Quintile-based rankings (Q1-Q5)
- Transparent backgrounds
- High resolution (300 DPI)

**Time:** ~2-3 minutes

**Usage:**
```bash
Rscript 02_scripts/02_generate_outputs.R
```

---

### 03_generate_time_series.R

**Purpose:** Generate time series visualizations

**Input:**
- `01_data/processed/SDI_v1.5_PANEL.csv`

**Output (6 PNG files):**
1. `SDI_evolution_key_countries.png` - 9 key countries (2000-2023)
2. `Brazil_dimensions_evolution.png` - Brazil 6 dimensions
3. `LatAm_evolution.png` - Latin America comparison
4. `Asia_evolution.png` - Asia comparison
5. `Extreme_cases_comparison.png` - Top 5 vs Bottom 5
6. `Dimensions_facet_selected_countries.png` - 4 countries × 6 dimensions

**Time:** ~1 minute

**Usage:**
```bash
Rscript 02_scripts/03_generate_time_series.R
```

---

## UTILITIES

### utils/

Helper functions used by main scripts:
- Normalization functions
- Plotting themes
- Data processing utilities

---

## COMPLETE WORKFLOW

Run all three scripts in sequence:

```bash
cd /Users/emiliano/Desktop/SDI-Lopez-2025

# Generate SDI
Rscript 02_scripts/01_generate_sdi.R

# Generate outputs
Rscript 02_scripts/02_generate_outputs.R

# Generate time series
Rscript 02_scripts/03_generate_time_series.R
```

**Total time:** ~5 minutes

---

## REQUIREMENTS

### R Version
- R >= 4.0.0

### Required Packages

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
library(tidyr)
```

Install all:
```r
install.packages(c("dplyr", "readr", "FactoMineR", "ggplot2",
                   "sf", "rnaturalearth", "gridExtra", "viridis", "tidyr"))
```

---

## TROUBLESHOOTING

### Error: Package not found
```r
install.packages("package_name")
```

### Error: File not found
Check you're in the project root:
```bash
pwd
# Should show: /Users/emiliano/Desktop/SDI-Lopez-2025
```

### Maps not generating
Install sf system dependencies:
```bash
# macOS
brew install gdal

# Ubuntu
sudo apt-get install libgdal-dev
```

---

## ARCHIVED SCRIPTS

Old scripts (v1.0-v1.4) are in:
```
99_archive/versions_1.0_to_1.4/scripts/
```

These include:
- paso_01_macrodatabase/
- paso_02_capital_imports/
- paso_03_network_metrics/
- paso_04_tiva_completion/
- paso_05_dimensiones/ (old version)
- SDI_v1.5_SYSTEM/ (pre-consolidation)

---

**Last Updated:** March 5, 2026
**Version:** 1.5
