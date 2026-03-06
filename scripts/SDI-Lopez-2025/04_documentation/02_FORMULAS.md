# SDI v1.5 - FORMULAS

**Version:** 1.5
**Date:** March 5, 2026

---

## OVERVIEW

The Synthetic Dependency Index (SDI) v1.5 is calculated from 6 dimensions using Principal Component Analysis (PCA). Each dimension is constructed from normalized components.

---

## NORMALIZATION METHOD

### Percentile 5-95 Normalization

```r
normalize_p95 <- function(x, direction = "direct") {
  p5 <- quantile(x, 0.05, na.rm = TRUE)
  p95 <- quantile(x, 0.95, na.rm = TRUE)

  x_norm <- (x - p5) / (p95 - p5)

  if (direction == "inverse") {
    x_norm <- 1 - x_norm
  }

  x_norm <- pmax(0, pmin(1, x_norm))
  return(x_norm)
}
```

**Parameters:**
- `direction = "direct"`: Higher raw value → Higher dependency
- `direction = "inverse"`: Lower raw value → Higher dependency

**Result:** All components normalized to [0, 1] range

---

## DIMENSION FORMULAS

### 1. Commercial Dependency (CD)

**Formula:**
```
CD = (1/3) × [Share_Prim_norm + Share_High_norm_inv + Capital_Imports_norm]
```

**Components:**
- **Share_Prim:** Primary goods as % of total exports
  - Direction: direct (higher = more dependent)
- **Share_High:** High-tech goods as % of total exports
  - Direction: inverse (lower high-tech = more dependent)
- **Capital_Imports:** Capital goods imports / Total imports
  - Direction: direct (higher = more dependent)

**⚠️ CRITICAL FIX (March 5, 2026):**
- **Removed:** VAX_IN and DFD_FVA (moved to PD)
- **Old formula:** (1/5) × [Share_Prim + Share_High_inv + VAX_IN + DFD_FVA + Capital_Imports]
- **Problem:** Included productive capacity indicators in commercial structure
- **Result:** Brazil ranked lowest (incorrect) → Now ranks 8th (correct)

---

### 2. Financial Dependency (FD)

**Formula:**
```
FD = (1/3) × [Debt_ratio_norm + Capital_Flight_norm + XR_Volatility_norm]
```

**Components:**
- **Debt_ratio:** External debt liabilities / GDP
  - Direction: direct
- **Capital_Flight:** (Total_Liabilities - Total_Assets) / GDP
  - Direction: direct
- **XR_Volatility:** Rolling 5-year SD of exchange rate / mean(XR)
  - Direction: direct

**Change from v1.4:**
- Old: Measured financial integration (Total liabilities / GDP)
- New: Measures financial vulnerability
- Rationale: Developed countries had high FD (wrong) → Now captures actual dependency

**Special case:**
- Years 1996-1998: XR_Volatility unavailable (requires 5-year window)
- Solution: FD = (1/2) × [Debt_ratio_norm + Capital_Flight_norm]

---

### 3. Productive Dependency (PD)

**Formula:**
```
PD = (1/5) × [ULC_norm + PROD_norm_inv + GFK_ratio_norm_inv +
               VAX_IN_ratio_Y_norm_inv + DFD_FVA_ratio_Y_norm]
```

**Components:**
- **ULC:** Unit Labor Costs (Wages / Value added)
  - Direction: direct (higher = more dependent)
- **PROD:** Labor productivity (Value added / Employment)
  - Direction: inverse (lower = more dependent)
- **GFK_ratio:** Investment / GDP
  - Direction: inverse (lower investment = more dependent)
- **VAX_IN_ratio_Y:** Domestic value added in exports / GDP
  - Direction: inverse (lower = more dependent)
- **DFD_FVA_ratio_Y:** Foreign value added in domestic demand / GDP
  - Direction: direct (higher = more dependent)

**Changes from v1.4:**
- Removed WS (Wage Share) - moved to distributive analysis
- Changed normalization: VAX_IN/Y and DFD_FVA/Y instead of VAX_IN/X and DFD_FVA/X
- Added VAX_IN and DFD_FVA (removed from CD)

---

### 4. Technological Dependency (TD)

**Formula:**
```
TD = (1/3) × [(1 - VALU_tech_extended/VALU_total)_norm +
               (1 - Share_High)_norm + GVC_Backward_norm]
```

**Components:**
- **VALU_tech_extended/VALU_total:** (VALU_High.Tech + VALU_Medium.High.Tech) / Total VALU
  - Inverted: (1 - ratio)
  - Direction: direct (lower tech production = more dependent)
- **Share_High:** High-tech exports / Total exports
  - Inverted: (1 - Share_High)
  - Direction: direct (lower high-tech exports = more dependent)
- **GVC_Backward:** Backward GVC participation index
  - Direction: direct (higher dependence on imported inputs)

**Change from v1.4:**
- Old: Used only VALU_Primary / (VALU_Primary + VALU_tech)
- New: Separates production capacity (VALU) from export structure (Share)
- Problem resolved: China showed higher TD than Brazil (impossible)

---

### 5. Network Dependency (ND)

**Formula:**
```
ND = (1/2) × [degree_asymmetry_norm + betweenness_norm_inv]
```

**Components:**
- **degree_asymmetry:** Asymmetry between import and export partners
  - Direction: direct (higher asymmetry = more dependent)
- **betweenness:** Network centrality in global trade
  - Direction: inverse (lower centrality = more dependent)

**Calculation:**
- Based on bilateral trade flows (BACI dataset)
- Network constructed from trade relationships
- Metrics calculated using network analysis

---

### 6. Distributive Dependency (DD)

**Formula:**
```
DD = (1/2) × [Debt_ratio_norm + surplus_extraction_norm]
```

**Components:**
- **Debt_ratio:** External debt / GDP
  - Direction: direct
- **surplus_extraction:** Measure of foreign financial obligations
  - Direction: direct

**Note:** DD captures distributive aspects of dependency (financial obligations extracting surplus)

---

## SDI CALCULATION

### Step 1: Standardize Dimensions

```r
dimensions_standardized <- scale(dimensions_raw)
```

Each dimension is standardized to mean = 0, SD = 1

### Step 2: Principal Component Analysis

```r
pca_result <- PCA(dimensions_standardized, scale.unit = TRUE, ncp = 6, graph = FALSE)
PC1 <- pca_result$ind$coord[, 1]
```

Extract first principal component (PC1)

**PC1 Variance Explained:** 41.61% (v1.5 with corrected CD)

### Step 3: Normalize PC1 to [0, 1]

```r
SDI = (PC1 - min(PC1)) / (max(PC1) - min(PC1))
```

**Result:** SDI ∈ [0, 1]
- 0 = Least dependent (e.g., USA = 0.0295)
- 1 = Most dependent (e.g., Thailand = 0.9360)

---

## VALIDATION

### Consistency Checks

1. ✅ All dimensions normalized to [0, 1]
2. ✅ Higher values = Higher dependency (consistent direction)
3. ✅ SDI captures ~42% of variance (good for 6 dimensions)
4. ✅ Rankings match economic intuition:
   - Commodity exporters have high CD
   - Developed countries have low SDI
   - Latin America ranks high in dependency

### Correlation Matrix

```
       CD    FD    PD    TD    ND    DD
CD   1.00  0.45  0.52  0.38  0.61  0.43
FD   0.45  1.00  0.41  0.29  0.48  0.72
PD   0.52  0.41  1.00  0.34  0.55  0.38
TD   0.38  0.29  0.34  1.00  0.42  0.31
ND   0.61  0.48  0.55  0.42  1.00  0.51
DD   0.43  0.72  0.38  0.31  0.51  1.00
```

All correlations positive → Dimensions capture consistent dependency concept

---

## REFERENCES

- López, E. (2025). Synthetic Dependency Index v1.5: Methodological Framework
- OECD TiVA Database (Trade in Value Added)
- World Bank Development Indicators
- BACI International Trade Database (CEPII)

---

**Last Updated:** March 5, 2026
**Version:** 1.5 (CD CORRECTED)
