# SDI v2.0 Pipeline - Complete Script Collection

**Created**: March 9, 2026
**Total Scripts**: 27 new scripts for SDI v2.0
**Purpose**: Calculate SDI v2.0 with Currency Hierarchy (CH), Expanded Social Reproduction (ESR), and State Mediating Capacity (SMC)

---

## 📁 Structure

```
scripts/
├── 00_data_extraction/          # 20 scripts - Extract raw data
│   ├── CH/                      # 5 scripts - Currency Hierarchy
│   ├── ESR/                     # 8 scripts - Social Reproduction
│   └── SMC/                     # 7 scripts - State Capacity
│
├── 01_data_processing/          # 6 scripts - Calculate indices
│   ├── 01_calculate_CH_index.R
│   ├── 02_calculate_ESR_index.R
│   ├── 03_calculate_SMC_index.R
│   ├── 04_apply_adjustments.R
│   ├── 05_generate_SDI_v2.0.R
│   └── 07_generate_matrix_data.R
│
└── 02_data_integration/         # 1 script - Master orchestrator
    └── 00_master_pipeline.R
```

---

## 🚀 Execution

### Option 1: Run Complete Pipeline

```r
setwd("/Users/emiliano/Desktop/Dependency_Lab_3.0/scripts/02_data_integration")
source("00_master_pipeline.R")
```

### Option 2: Run Phase by Phase

```r
# Phase 1: Extract CH data
setwd("../00_data_extraction/CH")
source("01_fc_debt.R")
source("02_swap_lines.R")
source("03_sdr_weight.R")
source("04_fx_reserves.R")
source("05_sdr_rating.R")

# Phase 2: Calculate CH index
setwd("../../01_data_processing")
source("01_calculate_CH_index.R")

# ... (continue with ESR and SMC)

# Phase 5: Generate final SDI v2.0
source("05_generate_SDI_v2.0.R")
```

---

## 📊 Components Breakdown

### CH - Currency Hierarchy (5 variables)
1. **fc_debt** - Foreign currency debt ratio
2. **swap_lines** - Central bank swap line access
3. **sdr_weight** - Weight in SDR basket
4. **fx_reserves** - Currency internationalization
5. **sov_rating** - Sovereign credit rating

### ESR - Expanded Social Reproduction (8 variables)
1. **health_exp** - Health expenditure (% GDP)
2. **education_exp** - Education expenditure (% GDP)
3. **social_prot** - Social protection coverage
4. **slums** - Slum population (inverted)
5. **flfp** - Female labor force participation
6. **mmr** - Maternal mortality ratio (inverted)
7. **uhc** - Universal health coverage
8. **food_sov** - Food sovereignty (production index)

### SMC - State Mediating Capacity (7 variables)
1. **public_emp** - Public sector employment (%)
2. **banking_cbi** - Central bank independence (inverted)
3. **gfcf_public** - Public investment (% GDP)
4. **kaopen** - Capital account openness (inverted)
5. **fdi_regulation** - FDI restrictiveness
6. **monetary_sov** - Monetary sovereignty (composite)
7. **mva_pib** - Manufacturing value added (% GDP)

---

## 📤 Outputs

All outputs saved to: `../../data/processed/SDI_v2.0/`

### Main Deliverables

| File | Description |
|------|-------------|
| `CH_index_panel.csv` | CH index for all countries/years |
| `ESR_index_panel.csv` | ESR index for all countries/years |
| `SMC_index_panel.csv` | SMC index for all countries/years |
| `dimensions_adjusted.csv` | 6 dimensions with FD_adj and DD_adj |
| `SDI_v2.0_PANEL.csv` | **Final SDI v2.0** (PCA-derived) |
| `SDI_v2.0_AVERAGES.csv` | Country averages 1996-2023 |
| `dependency_matrix_panel.csv` | SDI × SMC matrix with quadrants |
| `quadrant_summary.csv` | Summary by quadrant |

---

## 🔬 Methodology

### Step 1: Extract and Normalize Components
- Download/compile data for 20 components
- Normalize to [0, 1] scale
- Handle missing data

### Step 2: Calculate Composite Indices
- CH = weighted average of 5 components (equal weights)
- ESR = weighted average of 8 components (equal weights)
- SMC = weighted average of 7 components (equal weights)

### Step 3: Apply Theoretical Adjustments
- **FD_adj** = FD × (1 + 0.5 × (1 - CH))
  *Rationale*: Countries with weaker currencies (high CH) face amplified financial dependency

- **DD_adj** = DD × (1 + 0.5 × (1 - ESR))
  *Rationale*: Countries with weaker social reproduction (low ESR) face amplified distributional dependency

### Step 4: Generate SDI v2.0 via PCA
- Input: 6 dimensions (CD, FD_adj, PD, TD, ND, DD_adj)
- Method: Principal Component Analysis
- Output: PC1 normalized to [0, 1] as SDI v2.0

### Step 5: Create Dependency Matrix
- Combine SDI v2.0 × SMC
- Define 4 quadrants:
  - **Quadrant I**: Low SDI, High SMC (Non-Hegemonic Autonomy)
  - **Quadrant II**: Low SDI, Low SMC (Hegemonic Centers)
  - **Quadrant III**: High SDI, Low SMC (Subordinate Periphery)
  - **Quadrant IV**: High SDI, High SMC (Contested Semi-Periphery)

---

## 📝 Data Sources

- **World Bank**: Health, education, slums, food production, MVA
- **ILO**: FLFP, social protection, public employment
- **IMF**: FX reserves (COFER), public investment (GFS)
- **WHO**: MMR, UHC
- **OECD**: FDI regulation index
- **Garriga**: Central bank independence
- **Chinn-Ito**: Capital account openness (KAOPEN)
- **Manual coding**: Swap lines, SDR weights, sovereign ratings, monetary sovereignty

---

## ⚠️ Important Notes

1. **Data Quality**: Some variables have significant missing data. Review `*_coverage.csv` files for each component.

2. **Manual Updates Required**:
   - Swap lines: Update annually as Fed/ECB/PBOC announce changes
   - Sovereign ratings: Update semi-annually from S&P/Moody's/Fitch
   - SDR weights: Update when IMF revises basket (every 5 years)

3. **Weighting**: Currently using equal weights. Can be refined based on theoretical justification or statistical methods (factor analysis, expert survey, etc.)

4. **Missing Countries**: 11 new countries added (Vietnam, South Africa, Indonesia, Turkey, Russia, Egypt, Philippines, Ecuador, Paraguay, Uruguay, Bolivia). Ensure data coverage.

---

## 🎯 Next Steps

1. **Run Pipeline**: Execute master pipeline and verify outputs
2. **Robustness Tests**: Test sensitivity to weights, missing data, PCA method
3. **Backend Integration**: Create .NET controllers for new indices
4. **Frontend**: Build visualizations for dashboard v3
5. **Documentation**: Write methodology paper

---

**Contact**: Emiliano López
**Framework**: Based on "Beyond Obsolescence" theoretical framework
**Version**: 2.0 (March 2026)
