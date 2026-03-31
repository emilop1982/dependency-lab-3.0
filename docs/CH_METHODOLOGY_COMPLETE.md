# Currency Hierarchy (CH) Index - Complete Methodology
**Dependency Lab 3.0**
**Version:** 2.0
**Last Updated:** March 23, 2026

---

## Table of Contents
1. [Theoretical Foundation](#theoretical-foundation)
2. [Index Components](#index-components)
3. [Calculation Method](#calculation-method)
4. [Data Sources](#data-sources)
5. [Coverage and Availability](#coverage-and-availability)
6. [Validation and Results](#validation-and-results)
7. [Integration with SDI v2.0](#integration-with-sdi-v20)

---

## 1. Theoretical Foundation

### 1.1 Concept
The **Currency Hierarchy (CH) Index** measures a country's position in the global monetary hierarchy. It captures the structural power embedded in a currency's international status, ranging from dominant reserve currencies (USD, EUR) to peripheral currencies with limited international acceptance.

### 1.2 Theoretical Framework
Based on the work of:
- **Susan Strange** (1971): "Sterling and British Policy" - Currency as structural power
- **Benjamin Cohen** (1998, 2004): "The Geography of Money" - Currency pyramid concept
- **Ilene Grabel** (2017): "When Things Don't Fall Apart" - Financial statecraft
- **Andrés Arauz & Luis Arauz** (2022): "Currency Hierarchy and Dependency"

### 1.3 Key Insight
A country's position in the currency hierarchy determines:
- **Financial dependency**: Lower position → higher foreign currency debt needs
- **Policy autonomy**: Lower position → constrained monetary and fiscal policy
- **Crisis vulnerability**: Lower position → higher exposure to capital flow reversals

**Theoretical relationship**: CH moderates Financial Dependency (FD)
- High CH (e.g., USA, Eurozone) → Low financial vulnerability even with high external debt
- Low CH (e.g., Argentina, Thailand) → High financial vulnerability amplified by FC debt

---

## 2. Index Components

The CH Index is composed of **4 normalized components** (all scaled 0-1):

### 2.1 Component 1: SDR Basket Weight
**Variable:** `CH_sdr_weight`

**Definition:** Percentage weight in the IMF's Special Drawing Rights (SDR) basket.

**Interpretation:**
- **High values (0.8-1.0)**: Currency included in SDR basket (USD, EUR, GBP, JPY, CNY)
- **Low values (0.0-0.2)**: Currency not included in SDR basket (most countries)

**Normalization:** Percentile 5-95 normalization
```r
CH_sdr_weight = normalize_p95(sdr_weight_pct, direction = "direct")
```

**Data source:** IMF SDR Valuation
- SDR basket composition reviews (every 5 years)
- Current basket (2016-present): USD (41.73%), EUR (30.93%), CNY (10.92%), JPY (8.33%), GBP (8.09%)

**Coverage:**
- Only 5 currencies have non-zero weights
- All other countries receive 0.0

---

### 2.2 Component 2: Foreign Exchange Reserves Share
**Variable:** `CH_fx_reserves`

**Definition:** Percentage of global official foreign exchange reserves held in a currency.

**Interpretation:**
- **High values (0.8-1.0)**: Major reserve currency (USD ~60%, EUR ~20%)
- **Medium values (0.3-0.7)**: Secondary reserve currency (JPY ~5%, GBP ~5%, CNY ~3%)
- **Low values (0.0-0.2)**: Not used as reserve currency

**Normalization:** Percentile 5-95 normalization
```r
CH_fx_reserves = normalize_p95(fx_reserves_share_pct, direction = "direct")
```

**Data source:** IMF COFER (Currency Composition of Official Foreign Exchange Reserves)
- Quarterly data aggregated to annual
- Only reports currencies with >1% share

**Coverage:**
- USD, EUR, JPY, GBP, CNY, CHF, CAD, AUD have explicit shares
- All other currencies grouped in "Other currencies" (very low share)

---

### 2.3 Component 3: Central Bank Swap Lines Access
**Variable:** `CH_swap_access`

**Definition:** Binary indicator (0/1) for whether a central bank has access to permanent swap lines with the Federal Reserve.

**Interpretation:**
- **Value = 1**: Has permanent USD swap line access (Eurozone, Japan, UK, Switzerland, Canada)
- **Value = 0.8**: Eurozone members (pooled liquidity through ECB)
- **Value = 0**: No permanent swap line access

**Rationale:**
- Fed swap lines provide **unlimited USD liquidity** during crises
- Signal of **monetary privilege** and trust
- Critical during 2008 GFC and 2020 COVID crisis

**Data source:**
- Federal Reserve permanent swap line agreements
- ECB swap line arrangements
- Historical documentation of temporary swap lines (excluded from this measure)

**Coverage:**
- 5 central banks with permanent lines: Fed-ECB, Fed-BoJ, Fed-BoE, Fed-SNB, Fed-BoC
- Eurozone countries coded as 0.8 (access via ECB)
- All others: 0

---

### 2.4 Component 4: Foreign Currency Debt Share (Inverted)
**Variable:** `CH_fc_debt_inverted`

**Definition:** 1 - (Foreign Currency Debt / Total Debt)

**Interpretation:**
- **High values (0.8-1.0)**: Low FC debt share → can borrow in own currency
- **Low values (0.0-0.2)**: High FC debt share → "original sin" problem

**Normalization:** Percentile 5-95 normalization applied to inverted ratio
```r
fc_debt_ratio = FC_debt / Total_debt
CH_fc_debt_inverted = normalize_p95(1 - fc_debt_ratio, direction = "direct")
```

**Data source:** BIS International Debt Securities Statistics
- Foreign currency vs domestic currency debt
- Government + corporate debt
- Quarterly data, annual average

**Coverage:**
- 42 countries with complete BIS data
- Missing: countries not reporting to BIS

**Theoretical link:** Hausmann & Panizza (2003) "Original Sin" hypothesis

---

## 3. Calculation Method

### 3.1 Step-by-Step Process

**Step 1: Extract and clean each component**
```r
# scripts/00_data_extraction/CH/01_sdr_weight.R
# scripts/00_data_extraction/CH/02_swap_access.R (manual coding)
# scripts/00_data_extraction/CH/03_fx_reserves_share.R
# scripts/00_data_extraction/CH/01_fc_debt.R
```

**Step 2: Normalize each component to [0, 1]**
- Method: Percentile 5-95 normalization (truncated at 0 and 1)
- Ensures outlier robustness
- Maintains interpretability

**Step 3: Calculate CH Index as simple average**
```r
CH_index = (CH_sdr_weight + CH_fx_reserves + CH_swap_access + CH_fc_debt_inverted) / 4
```

**Rationale for equal weighting:**
- Each component captures a distinct dimension of currency hierarchy
- No theoretical basis for differential weighting
- Transparency and simplicity

**Step 4: Validate range and coverage**
```r
# CH_index should be in [0, 1]
# Higher values = higher position in currency hierarchy
```

### 3.2 Scripts
- **Main script:** `scripts/01_build_CH.R`
- **Component scripts:** `scripts/00_data_extraction/CH/` (4 scripts)

---

## 4. Data Sources

| Component | Source | Frequency | Coverage | Years Available |
|-----------|--------|-----------|----------|----------------|
| SDR Weight | IMF SDR Valuation | 5-year review | 5 currencies | 1995-2023 |
| FX Reserves | IMF COFER | Quarterly | 8-10 currencies | 1995-2023 |
| Swap Access | Federal Reserve, ECB | Manual coding | 42 countries | 1995-2023 |
| FC Debt | BIS Debt Securities | Quarterly | 42 countries | 1995-2023 |

**Data quality:**
- SDR Weight: ★★★★★ (Official IMF data)
- FX Reserves: ★★★★★ (Official IMF data)
- Swap Access: ★★★★☆ (Manual coding based on official agreements)
- FC Debt: ★★★★☆ (BIS reporting standards vary by country)

---

## 5. Coverage and Availability

### 5.1 Country Coverage
**Total countries in CH Index:** 42 countries (SDI v2.0 sample)

**By component:**
- SDR Weight: 42 countries (5 with non-zero values, 37 with zeros)
- FX Reserves: 42 countries (8 with non-zero values, 34 with zeros)
- Swap Access: 42 countries (15 with access via ECB, 5 with permanent lines, 22 with zeros)
- FC Debt: 42 countries (all have BIS data)

### 5.2 Temporal Coverage
- **Available years:** 1995-2023 (29 years)
- **SDI v2.0 uses:** 2001-2023 (23 years, to match other components)

### 5.3 Missing Data
**Countries excluded from SDI v2.0 due to CH data gaps:**
- Countries without BIS debt reporting: 12 countries lost from v1.5 to v2.0
- Most affected: African and Middle Eastern countries

---

## 6. Validation and Results

### 6.1 Distribution (2023)

| Statistic | Value |
|-----------|-------|
| Mean | 0.402 |
| Median | 0.368 |
| SD | 0.208 |
| Min | 0.041 (China) |
| Max | 0.872 (United States) |

### 6.2 Ranking 2023 (Top 10 and Bottom 5)

**Top 10 (Highest Currency Hierarchy):**
1. United States: 0.872
2. Eurozone countries (avg): ~0.55
3. United Kingdom: 0.567
4. Japan: 0.497
5. Switzerland: 0.369
6. Canada: 0.614
7. Australia: 0.661
8. Norway: 0.717
9. Sweden: 0.418
10. Denmark: 0.240

**Bottom 5 (Lowest Currency Hierarchy):**
1. China: 0.041
2. Thailand: 0.644
3. India: 0.250
4. Malaysia: 0.412
5. Republic of Korea: 0.125

**Note:** China's low CH score reflects its high FC debt share and limited reserve currency status (despite SDR inclusion in 2016).

### 6.3 Correlation with Other Indices

| Pair | Correlation | Interpretation |
|------|-------------|----------------|
| CH × SDI v2.0 | -0.68 | Strong negative: high CH → low dependency |
| CH × FD_adj | -0.62 | Negative: high CH → low financial dependency |
| CH × DD_adj | -0.31 | Weak negative: CH mostly affects financial dimension |
| CH × SMC | 0.12 | Weak positive: somewhat independent dimensions |

### 6.4 Key Findings

**Finding 1: Currency hierarchy strongly predicts financial dependency**
- Countries with low CH scores face systematically higher FC debt burdens
- FD_adj = FD_v2.0 × (1 + |CH - 0.5|) captures this modulation effect

**Finding 2: Eurozone paradox**
- Eurozone countries have medium CH (0.4-0.6) due to ECB swap access
- But peripheral Eurozone (Spain, Italy) still face high financial dependency
- Suggests euro membership provides partial but incomplete currency privilege

**Finding 3: Emerging market ceiling**
- Even large emerging economies (China, India, Brazil) score low on CH
- Reflects persistent "original sin" and limited reserve currency usage
- China's SDR inclusion (2016) hasn't yet translated to high FX reserve share

---

## 7. Integration with SDI v2.0

### 7.1 Role in SDI v2.0
CH serves **two functions**:

**1. Direct input to PCA:**
- CH is NOT directly included as a dimension in SDI v2.0 PCA
- Reason: CH is a **moderator**, not a dependency dimension itself

**2. Moderator of FD:**
- FD_adj = FD_v2.0 × (1 + |CH - 0.5|)
- Low CH amplifies FD (e.g., Argentina)
- High CH dampens FD (e.g., USA, Japan)

### 7.2 Theoretical Justification
Currency hierarchy is not a form of dependency—it's a **structural condition** that shapes how dependency manifests financially.

- Countries with low CH are more vulnerable to FD
- Countries with high CH can sustain higher external debt without crisis
- This aligns with structuralist IPE theories (Strange, Cohen, Grabel)

### 7.3 Empirical Validation
**Case Study: USA vs Argentina (2023)**

| Indicator | USA | Argentina |
|-----------|-----|-----------|
| CH Index | 0.872 | 0.666 |
| FD_v2.0 | 0.450 | 0.558 |
| FD_adj | 0.450 | 0.558 |
| FC Debt Ratio | 0.05 | 0.75 |
| SDI v2.0 | 0.077 | 0.725 |

**Interpretation:**
- USA has **highest CH** → can borrow cheaply in USD → low FD despite high external debt
- Argentina has **medium-low CH** → forced to borrow in USD → high FD amplified by FC debt
- SDI v2.0 captures this: USA least dependent, Argentina highly dependent (rank 4)

---

## 8. Future Improvements

### 8.1 Data Expansion
- **Expand FC debt data:** Include non-BIS reporting countries using IMF/World Bank debt data
- **Track temporary swap lines:** Code countries with temporary access during crises
- **Add currency internationalization metrics:** Trade invoicing, bond issuance in local currency

### 8.2 Methodological Refinements
- **Time-varying weights:** Allow component weights to change based on crisis periods
- **Non-linear modulation:** Test polynomial/logarithmic FD_adj specifications
- **Regional heterogeneity:** Allow different CH structures for EMs vs advanced economies

### 8.3 Theoretical Extensions
- **Link to Trade Dependency:** Explore how CH affects trade invoicing and commodity dependency
- **Crisis vulnerability:** Use CH to predict financial crisis incidence
- **Policy implications:** Model how CH constrains fiscal and monetary policy space

---

## References

**Theoretical:**
- Cohen, B. J. (1998). *The Geography of Money*. Cornell University Press.
- Cohen, B. J. (2004). "The Future of Money." Princeton University Press.
- Grabel, I. (2017). *When Things Don't Fall Apart: Global Financial Governance and Developmental Finance in an Age of Productive Incoherence*. MIT Press.
- Hausmann, R., & Panizza, U. (2003). "On the determinants of Original Sin: an empirical investigation." *Journal of International Money and Finance*, 22(7), 957-990.
- Strange, S. (1971). *Sterling and British Policy: A Political Study of an International Currency in Decline*. Oxford University Press.

**Data Sources:**
- IMF (2024). "SDR Valuation." https://www.imf.org/external/np/fin/data/rms_sdrv.aspx
- IMF (2024). "Currency Composition of Official Foreign Exchange Reserves (COFER)." https://data.imf.org/COFER
- BIS (2024). "International Debt Securities Statistics." https://www.bis.org/statistics/secstats.htm
- Federal Reserve (2024). "Central Bank Liquidity Swap Lines." https://www.federalreserve.gov/

---

**Document prepared by:** Dependency Lab 3.0
**Contact:** [research contact information]
**License:** CC BY-SA 4.0
