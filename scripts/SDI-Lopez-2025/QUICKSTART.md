# SDI v1.5 - QUICKSTART GUIDE

**Get started with SDI v1.5 in 5 minutes**

---

## PREREQUISITES

```r
# Install required packages
install.packages(c("dplyr", "readr", "FactoMineR", "ggplot2",
                   "sf", "rnaturalearth", "gridExtra", "viridis"))
```

---

## WORKFLOW

### Option 1: Generate Everything (Recommended)

```bash
cd /Users/emiliano/Desktop/SDI-Lopez-2025

# Run all 3 scripts in sequence
Rscript 02_scripts/01_generate_sdi.R
Rscript 02_scripts/02_generate_outputs.R
Rscript 02_scripts/03_generate_time_series.R
```

**Time:** ~5 minutes
**Output:** All tables, maps, rankings, and time series

---

### Option 2: Just the SDI

```bash
cd /Users/emiliano/Desktop/SDI-Lopez-2025
Rscript 02_scripts/01_generate_sdi.R
```

**Time:** ~1 minute
**Output:**
- `01_data/processed/SDI_v1.5_PANEL.csv`
- `01_data/processed/SDI_v1.5_AVERAGES.csv`

---

### Option 3: Use Existing Data

If SDI is already calculated, just generate visualizations:

```bash
cd /Users/emiliano/Desktop/SDI-Lopez-2025

# Generate tables, maps, rankings
Rscript 02_scripts/02_generate_outputs.R

# Generate time series
Rscript 02_scripts/03_generate_time_series.R
```

---

## WHAT EACH SCRIPT DOES

### 01_generate_sdi.R

**Input:**
- `01_data/raw/MACRODATABASE_V8_OFFICIAL.csv`

**Process:**
1. Load database with 6 pre-calculated dimensions (CD, FD, PD, TD, ND, DD)
2. Filter complete cases
3. Run PCA on 6 dimensions
4. Extract PC1 as SDI
5. Normalize SDI to [0, 1]

**Output:**
- `SDI_v1.5_PANEL.csv` - 856 observations
- `SDI_v1.5_AVERAGES.csv` - 31 countries

**Time:** ~1 minute

---

### 02_generate_outputs.R

**Input:**
- `01_data/processed/SDI_v1.5_AVERAGES.csv`

**Process:**
1. Generate ranking tables (SDI + 6 dimensions)
2. Create world map (viridis scale)
3. Create dimension panels (2 panels × 3 maps)
4. Create country rankings (quintiles)
5. Create Latin America ranking

**Output:**
- 8 CSV tables in `03_outputs/tables/`
- 3 PNG maps in `03_outputs/maps/`
- 2 PNG rankings in `03_outputs/rankings/`

**Time:** ~2-3 minutes

---

### 03_generate_time_series.R

**Input:**
- `01_data/processed/SDI_v1.5_PANEL.csv`

**Process:**
1. Evolution SDI for 9 key countries
2. Brazil dimensions evolution
3. Latin America comparison
4. Asia comparison
5. Top 5 vs Bottom 5
6. Facet plot (4 countries × 6 dimensions)

**Output:**
- 6 PNG files in `03_outputs/time_series/`

**Time:** ~1 minute

---

## CHECK RESULTS

### View Rankings

```bash
# Open in Excel/Numbers/LibreOffice
open 03_outputs/tables/SDI_v1.5_Ranking_Table.csv
```

### View Maps

```bash
# Open world map
open 03_outputs/maps/SDI_v1.5_World_Map.png

# Open dimension panels
open 03_outputs/maps/SDI_v1.5_Panel_1_CD_FD_PD.png
open 03_outputs/maps/SDI_v1.5_Panel_2_TD_ND_DD.png
```

### View Rankings Charts

```bash
# All countries
open 03_outputs/rankings/SDI_v1.5_Country_Rankings.png

# Latin America
open 03_outputs/rankings/SDI_v1.5_LatAm_Rankings.png
```

### View Time Series

```bash
# Open folder
open 03_outputs/time_series/
```

---

## COMMON TASKS

### Task 1: Check Top 10 Rankings

```r
library(readr)
rankings <- read_csv("03_outputs/tables/SDI_v1.5_Ranking_Table.csv")
head(rankings, 10)
```

### Task 2: Check Brazil Data

```r
library(readr)
library(dplyr)

panel <- read_csv("01_data/processed/SDI_v1.5_PANEL.csv")
brazil <- filter(panel, pais == "Brazil")

# Average
mean(brazil$SDI)

# Evolution
plot(brazil$year, brazil$SDI, type = "l")
```

### Task 3: Compare Countries

```r
library(readr)
library(dplyr)

averages <- read_csv("01_data/processed/SDI_v1.5_AVERAGES.csv")

# Select countries
comparison <- filter(averages, pais %in% c("Brazil", "China", "United States"))
print(comparison[, c("pais", "SDI", "CD", "FD", "PD", "TD", "ND", "DD")])
```

---

## UNDERSTANDING OUTPUTS

### SDI Interpretation

- **SDI = 0:** Minimum dependency (USA = 0.0295)
- **SDI = 1:** Maximum dependency (Thailand = 0.9360)
- **SDI > 0.7:** High dependency (LatAm commodity exporters)
- **SDI < 0.4:** Low dependency (Developed countries)

### Dimensions

- **CD:** Trade structure (primary exports, high-tech, capital imports)
- **FD:** Financial vulnerability (debt, capital flight, XR volatility)
- **PD:** Productive capacity (productivity, investment, value added)
- **TD:** Technology level (production, exports, GVC position)
- **ND:** Network position (trade partners, centrality)
- **DD:** Distributive aspects (debt, surplus extraction)

---

## TROUBLESHOOTING

### Error: "File not found"

```bash
# Make sure you're in the right directory
cd /Users/emiliano/Desktop/SDI-Lopez-2025
pwd
```

### Error: "Package not found"

```r
# Install missing package (example: dplyr)
install.packages("dplyr")
```

### Error: "Cannot open connection"

Check file paths in scripts match your system:
- Scripts expect data in `01_data/`
- Scripts output to `03_outputs/`

### Maps not showing

```r
# Install sf dependencies
install.packages("sf")

# On macOS, may need:
# brew install gdal
```

---

## NEXT STEPS

### Learn More

1. **Methodology:** Read `04_documentation/01_METHODOLOGY_v1.5.md`
2. **Formulas:** Check `04_documentation/02_FORMULAS.md`
3. **Data Sources:** See `04_documentation/03_DATA_SOURCES.md`
4. **Critical Fixes:** Review `04_documentation/04_CRITICAL_FIXES.md`

### Modify SDI

To change formulas or add countries:
1. Update `01_data/raw/MACRODATABASE_V8_OFFICIAL.csv`
2. Re-run scripts
3. Check results

---

## TYPICAL WORKFLOW

```
1. Generate SDI (once)
   ↓
2. Generate outputs (when needed)
   ↓
3. Analyze results
   ↓
4. Present findings (use maps, rankings, time series)
```

---

## TIME ESTIMATES

| Task | Time |
|------|------|
| Generate SDI | 1 min |
| Generate outputs (tables, maps, rankings) | 2-3 min |
| Generate time series | 1 min |
| **TOTAL** | **~5 min** |

---

## QUESTIONS?

- Check `README.md` for project overview
- Review `04_documentation/` for detailed info
- Check `04_documentation/04_CRITICAL_FIXES.md` for known issues

---

**Last Updated:** March 5, 2026
**Version:** 1.5
