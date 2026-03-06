# SDI v1.5 - Synthetic Dependency Index

**Author:** Emiliano López
**Date:** March 5, 2026
**Version:** 1.5
**Countries:** 31

---

## Overview

The **Synthetic Dependency Index (SDI) v1.5** is a multidimensional composite index that measures structural dependency across six key dimensions:

1. **CD** - Commercial Dependency
2. **FD** - Financial Dependency
3. **PD** - Productive Dependency
4. **TD** - Technological Dependency
5. **ND** - Network Dependency
6. **DD** - Debt Dependency

The index is constructed using **Principal Component Analysis (PCA)** on normalized dimension scores, with PC1 explaining ~38% of total variance.

---

## Key Changes in v1.5

### From v1.4 to v1.5:

1. **TD (Technological Dependency) - New Formula**
   - **Old (v1.4):** Used VALU_Primary / (VALU_Primary + VALU_tech)
   - **New (v1.5):** TD = (1/3) × [(1 - VALU_tech_extended/VALU_total) + (1 - Share_High) + GVC_Backward]
   - **Rationale:** Separates production capacity (VALU) from export structure (Share), incorporates GVC position

2. **FD (Financial Dependency) - New Formula**
   - **Old (v1.4):** Measured financial integration (liabilities as % GDP)
   - **New (v1.5):** FD = (1/3) × [Debt_ratio + Capital_Flight + XR_Volatility]
   - **Components:**
     - Debt_ratio: External debt / GDP
     - Capital_Flight: (Liabilities - Assets) / GDP
     - XR_Volatility: Rolling 5-year SD of exchange rate
   - **Rationale:** Captures actual financial vulnerability, not just integration

3. **PD (Productive Dependency) - Confirmed Formula**
   - PD = (1/5) × [ULC + PROD_inv + GFK_inv + VAX_IN_Y_inv + DFD_FVA_Y]
   - Removed WS (Wage Share) - moved to distributive analysis
   - VAX_IN and DFD_FVA normalized by GDP (Y), not exports (X)

4. **Database Upgrade**
   - MACRODATABASE_V7_with_new_FD → **MACRODATABASE_V8_OFFICIAL**
   - Malaysia FD completed for 1996-1998 (interpolation of comp1 + comp2)
   - **31 countries** with complete data (was 30 in v1.4)

---

## Countries Included (31)

### Latin America (6)
- Argentina, Brazil, Chile, Colombia, Mexico, Peru

### Asia (6)
- China, India, Japan, Malaysia, Republic of Korea, Thailand

### Europe (12)
- Austria, Belgium, Denmark, Finland, France, Germany, Ireland, Italy,
  Netherlands, Norway, Spain, Sweden, Switzerland, United Kingdom

### Oceania (2)
- Australia, New Zealand

### North America (2)
- Canada, United States

### Central America (1)
- Costa Rica

---

## Top Rankings (Average 1996-2023)

### Most Dependent (Top 5)
1. **Thailand** - SDI = 0.9407
2. **Mexico** - SDI = 0.8506
3. **Colombia** - SDI = 0.7508
4. **Peru** - SDI = 0.7431
5. **Malaysia** - SDI = 0.7189

### Least Dependent (Top 5)
1. **United States** - SDI = 0.0274
2. **Germany** - SDI = 0.2180
3. **Japan** - SDI = 0.3280
4. **Switzerland** - SDI = 0.3590
5. **Australia** - SDI = 0.3644

---

## File Structure

```
SDI-Lopez-2025/
├── 00_README_SDI_v1.5.md                    # This file
├── 01_data/
│   ├── raw/
│   │   └── MACRODATABASE_V8_OFFICIAL.csv    # Main database
│   └── processed/
│       ├── SDI_v1.5_PANEL.csv               # Panel data (país-año)
│       ├── SDI_v1.5_AVERAGES_1996-2023.csv  # Country averages
│       └── capital_import_dependency.csv    # Capital imports data
│
├── 02_scripts/
│   ├── SDI_v1.5_SYSTEM/                     # Core system scripts
│   │   ├── 01_GENERATE_SDI_v1.5.R           # Main SDI calculation
│   │   └── 02_GENERATE_TIME_SERIES.R        # Time series visualization
│   │
│   └── paso_05_dimensiones/                 # Dimension calculation scripts
│       ├── GENERATE_SDI_v1.5_COMPLETE.R     # Complete SDI pipeline
│       ├── GENERATE_FINAL_OUTPUTS_v1.5.R    # Final outputs (maps, tables)
│       ├── CALCULATE_NEW_FD.R               # FD calculation
│       ├── FIX_MALAYSIA_FD.R                # Malaysia FD completion
│       └── VERIFY_PD_COMPONENTS.R           # PD verification
│
└── 03_outputs/
    └── 05_MARCH_2026_FINAL/
        ├── tables/                          # CSV tables (7 files)
        │   ├── SDI_v1.5_Ranking_Table.csv
        │   ├── CD_Ranking_Table.csv
        │   ├── FD_Ranking_Table.csv
        │   ├── PD_Ranking_Table.csv
        │   ├── TD_Ranking_Table.csv
        │   ├── ND_Ranking_Table.csv
        │   └── DD_Ranking_Table.csv
        │
        ├── maps/                            # World maps (3 files)
        │   ├── SDI_v1.5_World_Map.png
        │   ├── SDI_v1.5_Panel_1_CD_FD_PD.png
        │   └── SDI_v1.5_Panel_2_TD_ND_DD.png
        │
        └── rankings/                        # Ranking figures (2 files)
            ├── SDI_v1.5_Country_Rankings.png
            └── SDI_v1.5_LatAm_Rankings.png
```

---

## Methodology

### Dimension Formulas

#### 1. Commercial Dependency (CD)
```
CD = (1/3) × [Share_Primary_norm + (1 - Share_High_norm) + Capital_Imports_ratio_norm]
```
- **Share_Primary:** Primary goods as % of exports
- **Share_High:** High-tech as % of exports (inverted)
- **Capital_Imports:** Capital goods imports / Total imports

#### 2. Financial Dependency (FD) [NEW in v1.5]
```
FD = (1/3) × [Debt_ratio_norm + Capital_Flight_norm + XR_Volatility_norm]
```
- **Debt_ratio:** External debt liabilities / GDP
- **Capital_Flight:** (Total_Liabilities - Total_Assets) / GDP
- **XR_Volatility:** Rolling 5-year SD of exchange rate / mean(XR)

#### 3. Productive Dependency (PD)
```
PD = (1/5) × [ULC_norm + PROD_norm_inv + GFK_ratio_norm_inv +
               VAX_IN_ratio_Y_norm_inv + DFD_FVA_ratio_Y_norm]
```
- **ULC:** Unit Labor Costs (direct)
- **PROD:** Labor productivity (inverse)
- **GFK/Y:** Investment / GDP (inverse)
- **VAX_IN/Y:** Domestic value added / GDP (inverse)
- **DFD_FVA/Y:** Foreign value added / GDP (direct)

#### 4. Technological Dependency (TD) [UPDATED in v1.5]
```
TD = (1/3) × [(1 - VALU_tech_extended/VALU_total)_norm +
               (1 - Share_High)_norm + GVC_Backward_norm]
```
- **VALU_tech_extended:** (VALU_High.Tech + VALU_Medium.High.Tech) / VALU_total (inverted)
- **Share_High:** High-tech exports / Total exports (inverted)
- **GVC_Backward:** Backward GVC participation index

#### 5. Network Dependency (ND)
```
ND = (1/2) × [degree_asymmetry_norm + betweenness_norm_inv]
```
- **degree_asymmetry:** Asymmetry between imports and exports partners
- **betweenness:** Network centrality (inverse)

#### 6. Debt Dependency (DD)
```
DD = (1/2) × [Debt_ratio_norm + surplus_extraction_norm]
```
- **Debt_ratio:** External debt / GDP
- **surplus_extraction:** Foreign financial obligations extraction measure

### Normalization

All components are normalized using **percentile 5-95 normalization**:

```R
normalize_p95 <- function(x, direction = "direct") {
  p5 <- quantile(x, 0.05, na.rm = TRUE)
  p95 <- quantile(x, 0.95, na.rm = TRUE)
  x_norm <- (x - p5) / (p95 - p5)
  if (direction == "inverse") x_norm <- 1 - x_norm
  x_norm <- pmax(0, pmin(1, x_norm))
  return(x_norm)
}
```

### SDI Calculation

The final SDI is calculated via **Principal Component Analysis (PCA)**:

1. Standardize the 6 dimensions (mean = 0, SD = 1)
2. Extract PC1 (first principal component)
3. Normalize PC1 to range [0, 1] using min-max:

```R
SDI = (PC1 - min(PC1)) / (max(PC1) - min(PC1))
```

---

## Usage

### Generate SDI v1.5 from scratch

```bash
cd /Users/emiliano/Desktop/SDI-Lopez-2025

# 1. Generate SDI panel and averages
Rscript 02_scripts/SDI_v1.5_SYSTEM/01_GENERATE_SDI_v1.5.R

# 2. Generate final outputs (maps, tables, rankings)
Rscript 02_scripts/paso_05_dimensiones/GENERATE_FINAL_OUTPUTS_v1.5.R

# 3. (Optional) Generate time series visualizations
Rscript 02_scripts/SDI_v1.5_SYSTEM/02_GENERATE_TIME_SERIES.R
```

### Output Files

After running the pipeline, you will have:

**Data Files:**
- `SDI_v1.5_PANEL.csv` - Panel data (país × año)
- `SDI_v1.5_AVERAGES_1996-2023.csv` - Country averages

**Tables (CSV):**
- 7 ranking tables (SDI + 6 dimensions)

**Maps (PNG):**
- World SDI map (viridis scale, transparent background)
- Panel 1: CD, FD, PD (3 vertical maps)
- Panel 2: TD, ND, DD (3 vertical maps)

**Rankings (PNG):**
- Country rankings (31 countries, colored by quintile)
- Latin America rankings (6 countries)

---

## Visualization Features

### Maps
- **Color scale:** Viridis (perceptually uniform, colorblind-friendly)
- **Background:** Transparent
- **Layout:** Two separate panels (3+3 vertical)
- **Range:** [0, 1] normalized

### Rankings
- **Classification:** By quintiles (Q1-Q5)
  - Q5: Very High (Top 20%)
  - Q4: High (60-80%)
  - Q3: Medium (40-60%)
  - Q2: Low (20-40%)
  - Q1: Very Low (Bottom 20%)
- **Colors:** Viridis palette
- **Order:** From most to least dependent

---

## Data Requirements

### Minimum Data for SDI Calculation

For a country to be included in SDI v1.5, it must have **complete data** for all 6 dimensions:
- CD, FD, PD, TD, ND, DD

### Special Cases

**Malaysia (1996-1998):**
- FD_comp3 (XR_Volatility) missing due to rolling window requirement
- Solution: FD calculated using average of FD_comp1 and FD_comp2 (normalized)
- From 1999 onwards: Full FD calculation with all 3 components

---

## References

López, E. (2025). *Synthetic Dependency Index v1.5: A Multidimensional Measure of Structural Dependency*. Working Paper.

---

## Contact

For questions or issues, contact: [Your Email]

---

**Last Updated:** March 5, 2026
**Version:** 1.5
**Status:** Production Ready ✅
