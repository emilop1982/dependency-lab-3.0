# CRITICAL FIX: CD Formula Correction

**Date:** March 5, 2026
**Issue:** Commercial Dependency (CD) calculated with WRONG formula
**Status:** ✅ FIXED

---

## Problem Discovered

Brasil showed as the **LEAST commercially dependent country** (CD = 0.136, rank 31/31) when it should have been HIGH due to commodity exports.

### Symptoms

**Brazil 2020 (BEFORE fix):**
- CD = 0.162
- Share_Primary = 36% (commodities)
- Share_High = 4% (low high-tech)
- Result: LOWEST CD in dataset ❌

**China 2020 (BEFORE fix):**
- CD = 0.268
- Share_Primary = 1%
- Share_High = 38%
- Result: HIGHER CD than Brazil ❌ (impossible!)

---

## Root Cause

CD was calculated with **INCORRECT formula** that included components belonging to PD (Productive Dependency):

### INCORRECT Formula (v1.4 and earlier)
```r
CD = (1/5) × [
  Share_Prim_norm +
  Share_High_norm_inv +
  VAX_IN_ratio_norm +      # ❌ BELONGS TO PD, NOT CD!
  DFD_FVA_ratio_norm +     # ❌ BELONGS TO PD, NOT CD!
  Capital_Imports_norm
]
```

**Why this caused the error:**
- VAX_IN = Domestic value added (high for Brazil due to internal production)
- High VAX_IN LOWERED Brazil's CD artificially
- Brazil has high domestic production capacity → high VAX_IN → LOW CD (wrong!)

---

## Solution Applied

### CORRECT Formula (v1.5 FIXED)
```r
CD = (1/3) × [
  Share_Prim_norm +        # Primary goods exports (direct)
  Share_High_norm_inv +    # High-tech exports (inverse)
  Capital_Imports_norm     # Capital goods imports (direct)
]
```

**Rationale:**
- CD measures COMMERCIAL dependency, not productive capacity
- VAX_IN and DFD_FVA measure PRODUCTIVE dependency → moved to PD
- CD now only includes TRADE STRUCTURE components

---

## Results AFTER Fix

### Brazil 2020 (AFTER fix):
- CD = **0.529** ✅ (was 0.162)
- Share_Primary = 36%
- Share_High = 4%
- Result: HIGH CD (correct for commodity exporter)

### China 2020 (AFTER fix):
- CD = **0.009** ✅ (was 0.268)
- Share_Primary = 1%
- Share_High = 38%
- Result: VERY LOW CD (correct for high-tech exporter)

---

## Impact on SDI Rankings

### Brazil - Average 1996-2023

**BEFORE fix:**
- SDI rank: ~25-30 (very low)
- CD = 0.136 (LOWEST, incorrect)

**AFTER fix:**
- **SDI rank: 8 / 31** ✅
- **CD = 0.442** ✅
- SDI = 0.602

### Top 10 SDI Rankings (AFTER fix)

1. **Thailand** - 0.9360 (CD=0.576)
2. **Colombia** - 0.8460 (CD=0.636) ← Now in top 10 ✅
3. **Mexico** - 0.8112 (CD=0.384)
4. **Peru** - 0.8089 (CD=0.560)
5. **Argentina** - 0.7630 (CD=0.640) ← Now in top 10 ✅
6. **Chile** - 0.7110 (CD=0.648 - copper exporter) ✅
7. **Malaysia** - 0.6300 (CD=0.388)
8. **Brazil** - 0.6017 (CD=0.442) ✅
9. **India** - 0.5620 (CD=0.312)
10. **Costa Rica** - 0.5460 (CD=0.236)

**Latin American commodity exporters now correctly rank high in dependency.**

---

## Technical Changes

### Files Modified

1. **`MACRODATABASE_V8_OFFICIAL.csv`**
   - CD recalculated for all 1219 observations
   - VAX_IN and DFD_FVA NO LONGER used in CD

2. **`SDI_v1.5_PANEL.csv`**
   - Regenerated with correct CD
   - 856 observations with complete data

3. **`SDI_v1.5_AVERAGES_1996-2023.csv`**
   - Country averages updated
   - Rankings completely changed

### Scripts Created

- **`RECALCULATE_CD_CORRECT_FORMULA.R`** (new)
  - Recalculates CD with correct 3-component formula
  - Applies global p5-p95 normalization
  - Updates MACRODATABASE_V8_OFFICIAL.csv

### Scripts Re-run

1. `01_GENERATE_SDI_v1.5.R` - PCA with corrected CD
2. `GENERATE_FINAL_OUTPUTS_v1.5.R` - All maps, tables, rankings
3. `02_GENERATE_TIME_SERIES.R` - Time series visualizations

---

## Validation

### CD Rankings (Average 1996-2023) - Top 10 Most Dependent

1. **Paraguay** - CD = 0.770 (47.8% primary exports) ✅
2. **Ecuador** - CD = 0.731 (64.7% primary exports) ✅
3. **Norway** - CD = 0.708 (66.8% primary exports - oil) ✅
4. **Chile** - CD = 0.648 (38.4% primary exports - copper) ✅
5. **Argentina** - CD = 0.640 (43.8% primary exports) ✅
6. **Colombia** - CD = 0.636 (50.6% primary exports) ✅
7. **Australia** - CD = 0.586 (43.0% primary exports) ✅
8. **Thailand** - CD = 0.576 (19.5% primary, but low high-tech) ✅
9. **Peru** - CD = 0.560 (28.4% primary exports) ✅
10. **Belgium** - CD = 0.525 (9.2% primary, 13.3% high-tech)

**All rankings now match economic intuition.**

---

## PCA Variance Improvement

**BEFORE fix:**
- PC1 variance explained: ~38%

**AFTER fix:**
- **PC1 variance explained: 41.61%** ✅

The corrected CD has better consistency with other dimensions.

---

## Breaking Changes

⚠️ **This is a MAJOR methodological change**

### Not backward compatible with v1.4

- CD formula completely different
- Rankings substantially changed
- Cannot compare v1.4 CD with v1.5 CD directly

### Papers/presentations using v1.4 should be updated

- Brazil was incorrectly shown as low commercial dependency
- Latin American rankings were wrong
- Need to revise all CD-related analysis

---

## Outputs Updated

### CSV Tables (7 files)
✅ All regenerated with correct CD

### Maps (3 PNG files)
✅ All regenerated:
- `SDI_v1.5_World_Map.png`
- `SDI_v1.5_Panel_1_CD_FD_PD.png`
- `SDI_v1.5_Panel_2_TD_ND_DD.png`

### Rankings (2 PNG files)
✅ All regenerated:
- `SDI_v1.5_Country_Rankings.png`
- `SDI_v1.5_LatAm_Rankings.png`

### Time Series (6 PNG files)
✅ All regenerated with correct data

---

## Lessons Learned

1. **Dimension components must match conceptual definition**
   - CD = COMMERCIAL dependency (trade structure)
   - PD = PRODUCTIVE dependency (production capacity)
   - Mixing them creates nonsense results

2. **Always validate rankings against economic intuition**
   - Brazil as lowest CD should have been red flag
   - Commodity exporters MUST have high CD

3. **Document formula changes clearly**
   - Previous versions had wrong formula
   - Need clear migration guide

---

## Next Steps

- [x] Fix CD formula
- [x] Regenerate all SDI calculations
- [x] Update all visualizations
- [x] Update README and CHANGELOG
- [ ] Revise any papers/presentations using v1.4 data
- [ ] Add unit tests for dimension calculations

---

## References

**Corrected formula source:**
- López (2025) - SDI v1.5 Methodology
- Section: Commercial Dependency (CD) - Trade Structure

**Script:**
- `02_scripts/paso_05_dimensiones/RECALCULATE_CD_CORRECT_FORMULA.R`

---

**Fixed by:** Claude Code + Emiliano López
**Date:** March 5, 2026
**Version:** SDI v1.5 (CD CORRECTED)
**Status:** ✅ Production Ready
