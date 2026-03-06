# SDI - CHANGELOG

All notable changes to the Synthetic Dependency Index project.

---

## [1.5] - 2026-03-05

### Added
- **Malaysia** included (31 countries total, was 30)
- New FD formula with 3 components: Debt, Capital Flight, XR Volatility
- New TD formula separating production (VALU) from exports (Share)
- Malaysia FD completion for 1996-1998 (interpolation method)
- Two-panel map layout (Panel 1: CD/FD/PD, Panel 2: TD/ND/DD)
- Quintile-based ranking visualization (Q1-Q5)
- Viridis color scale for all maps
- Transparent background for all visualizations
- Complete README documentation
- Organized script structure in `SDI_v1.5_SYSTEM/`

### Changed

- **⚠️ CD Formula** (CRITICAL FIX - March 5, 2026):
  - **PROBLEM DISCOVERED:** Brazil showed as LEAST commercially dependent (rank 31/31) when it should be HIGH
  - **Old (INCORRECT):** `CD = (1/5) × [Share_Prim + Share_High_inv + VAX_IN + DFD_FVA + Capital_Imports]`
  - **New (CORRECT):** `CD = (1/3) × [Share_Prim + Share_High_inv + Capital_Imports]`
  - **Rationale:** VAX_IN and DFD_FVA belong to PD (Productive Dependency), NOT CD
  - **Impact:** Brazil now rank 8/31 (SDI=0.602, CD=0.442) instead of ~25/31
  - **Result:** Latin American commodity exporters now correctly rank high
  - **Variance improved:** PC1 explains 41.61% (was ~38%)
  - **See:** `CRITICAL_FIX_CD_FORMULA_2026-03-05.md` for full details

- **TD Formula** (Major Change):
  - Old: Used `tech_sectoral_bias = VALU_Primary / (VALU_Primary + VALU_tech)`
  - New: `TD = (1/3) × [(1-VALU_tech_ext/VALU) + (1-Share_High) + GVC_Backward]`
  - Rationale: China/Brazil issue resolved - separates internal production from export structure

- **FD Formula** (Major Change):
  - Old: Measured financial integration (high for developed countries)
  - New: `FD = (1/3) × [Debt_ratio + Capital_Flight + XR_Volatility]`
  - Rationale: Measures actual financial dependency, not just integration

- **PD Formula** (Confirmed):
  - Removed WS (Wage Share) - moved to distributive analysis
  - VAX_IN and DFD_FVA now normalized by GDP (Y), not exports (X)
  - Formula: `PD = (1/5) × [ULC + PROD_inv + GFK_inv + VAX_IN_Y_inv + DFD_FVA_Y]`
  - NOTE: VAX_IN and DFD_FVA were REMOVED from CD and kept ONLY in PD

- **Database**: MACRODATABASE_V7_with_new_FD → **MACRODATABASE_V8_OFFICIAL**

- **Visualization**:
  - Maps use viridis scale (was gradient2 red-yellow-blue)
  - Rankings by quintiles (was 3 categories: High/Medium/Low)
  - Two separate panel images (was single 2×3 grid)

### Fixed
- **⚠️ CRITICAL: Brazil CD rank 31/31** (solved with correct CD formula - removed VAX_IN and DFD_FVA)
- Malaysia FD missing for 1996-1998 (solved with interpolation)
- China TD > Brazil TD issue (solved with new TD formula)
- FD negative loading in PCA (solved with new FD formula)
- Map panel layout (now 3+3 vertical instead of 2×3 grid)
- Viridis color direction (lighter = less dependent, darker = more dependent)

### Removed
- WS (Wage Share) from PD formula
- Old TD calculation using only VALU ratios
- Old FD calculation using only financial liabilities

### Technical Details

**Countries:** 31 (was 30)
**Period:** 1996-2023
**PCA Variance Explained (PC1):** 41.61% (was ~38%, improved after CD fix)
**Dimensions:** 6 (CD, FD, PD, TD, ND, DD)

**Key Scripts:**
- `02_scripts/SDI_v1.5_SYSTEM/01_GENERATE_SDI_v1.5.R` - Main SDI calculation
- `02_scripts/paso_05_dimensiones/GENERATE_FINAL_OUTPUTS_v1.5.R` - Final outputs
- `02_scripts/paso_05_dimensiones/RECALCULATE_CD_CORRECT_FORMULA.R` - CD formula fix (CRITICAL)
- `02_scripts/paso_05_dimensiones/FIX_MALAYSIA_FD.R` - Malaysia FD completion

**Outputs:**
- `SDI_v1.5_PANEL.csv` - Panel data (país × año)
- `SDI_v1.5_AVERAGES_1996-2023.csv` - Country averages
- 7 CSV ranking tables (SDI + 6 dimensions)
- 3 PNG maps (World + 2 panels)
- 2 PNG rankings (All countries + LatAm)

---

## [1.4] - 2026-03-04

### Added
- New TD formula (first iteration - later revised in v1.5)
- PD reorganization (removed WS)
- Korea data fixes
- Comprehensive dimension verification

### Changed
- TD calculation methodology
- PD components (5 instead of 6)

---

## [1.2] - Earlier

### Added
- Korea and Malaysia data corrections
- Network dependency calculations
- Complete 6-dimension framework

---

## [1.0] - Initial Release

### Added
- Initial SDI calculation framework
- 6 dimensions: CD, FD, PD, TD, ND, DD
- PCA-based index construction
- 30 countries
- Period: 1996-2023

---

## Summary of Major Formula Changes

### Technological Dependency (TD)

**v1.0 → v1.4:**
```
TD = based on tech_sectoral_bias = VALU_Primary / (VALU_Primary + VALU_tech)
```
**Problem:** China showed higher TD than Brazil (incorrect)

**v1.4 → v1.5:**
```
TD = (1/3) × [(1 - VALU_tech_extended/VALU_total) + (1 - Share_High) + GVC_Backward]

Where:
- VALU_tech_extended = VALU_High.Tech + VALU_Medium.High.Tech
- VALU_total = sum of all VALU sectors
- Share_High = High-tech exports / Total exports
- GVC_Backward = Backward GVC participation index
```
**Solution:** Separates production capacity (VALU) from export structure (Share)

### Financial Dependency (FD)

**v1.0 → v1.4:**
```
FD = based on financial liabilities / GDP
```
**Problem:** Developed countries had high FD (measured integration, not dependency)

**v1.4 → v1.5:**
```
FD = (1/3) × [Debt_ratio + Capital_Flight + XR_Volatility]

Where:
- Debt_ratio = External debt liabilities / GDP
- Capital_Flight = (Total_Liabilities - Total_Assets) / GDP
- XR_Volatility = Rolling 5-year SD of exchange rate / mean(XR)
```
**Solution:** Captures actual financial vulnerability

### Productive Dependency (PD)

**v1.0 → v1.4:**
```
PD = (1/6) × [ULC + PROD_inv + GFK_inv + WS + VAX_IN_X_inv + DFD_FVA_X]
```

**v1.4 → v1.5:**
```
PD = (1/5) × [ULC + PROD_inv + GFK_inv + VAX_IN_Y_inv + DFD_FVA_Y]
```
**Changes:**
- Removed WS (distributive, not productive)
- Changed normalization from exports (X) to GDP (Y) for VAX_IN and DFD_FVA

---

## Migration Guide: v1.4 → v1.5

### For Users

1. **Update database:**
   ```bash
   # V8 is already created with new FD
   # Use: MACRODATABASE_V8_OFFICIAL.csv
   ```

2. **Regenerate SDI:**
   ```bash
   cd SDI-Lopez-2025
   Rscript 02_scripts/SDI_v1.5_SYSTEM/01_GENERATE_SDI_v1.5.R
   ```

3. **Generate outputs:**
   ```bash
   Rscript 02_scripts/paso_05_dimensiones/GENERATE_FINAL_OUTPUTS_v1.5.R
   ```

### For Developers

**Key Script Changes:**
- `GENERATE_SDI_v1.5_COMPLETE.R` now uses pre-calculated dimensions from V8
- `GENERATE_FINAL_OUTPUTS_v1.5.R` uses viridis + quintiles + 2 panels
- `FIX_MALAYSIA_FD.R` completes Malaysia 1996-1998

**Breaking Changes:**
- TD formula completely different (cannot compare directly with v1.4)
- FD formula completely different (cannot compare directly with v1.4)
- Rankings now use quintiles instead of 3 categories

---

## Known Issues

### Resolved in v1.5
- ✅ Malaysia FD missing for 1996-1998
- ✅ China TD > Brazil TD (incorrect)
- ✅ FD negative loading in PCA
- ✅ Map colors not colorblind-friendly
- ✅ Ranking categories too broad

### Remaining (Non-critical)
- Some tidyselect deprecation warnings (cosmetic)
- ggplot2 `size` → `linewidth` deprecation (cosmetic)

---

**Maintained by:** Emiliano López
**Last Updated:** March 5, 2026
