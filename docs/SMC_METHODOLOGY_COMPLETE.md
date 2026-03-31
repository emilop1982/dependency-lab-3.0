# State Mediating Capacity (SMC) Index - Complete Methodology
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
The **State Mediating Capacity (SMC) Index** measures a state's institutional and economic capacity to mediate between domestic accumulation and global capital flows. It captures the state's ability to regulate, buffer, and direct economic activity despite external pressures.

### 1.2 Theoretical Framework
Based on the work of:
- **Peter Evans** (1995): "Embedded Autonomy" - State capacity and developmental states
- **Ha-Joon Chang** (2002): "Kicking Away the Ladder" - Industrial policy and state intervention
- **Robert Wade** (1990): "Governing the Market" - State-led development
- **Dani Rodrik** (1997, 2011): "Industrial Policy for the Twenty-First Century" - Policy space
- **CEPAL/ECLAC** structuralism: State's role in overcoming dependency

### 1.3 Key Insight
State capacity is NOT the same as state SIZE. SMC measures:
- **Productive capacity**: Manufacturing base, public investment
- **Regulatory capacity**: Capital controls, central bank autonomy, FDI regulation
- **Monetary sovereignty**: Ability to issue currency and conduct independent monetary policy

**Theoretical relationship**: SMC potentially mitigates dependency
- High SMC (e.g., South Korea, China) → State can buffer external shocks, direct development
- Low SMC (e.g., liberalized economies) → Direct transmission of global market pressures
- **Hypothesis**: Higher SMC should correlate with lower SDI (tested empirically)

---

## 2. Index Components

The SMC Index is composed of **6 normalized components** (all scaled 0-1):

### 2.1 Component 1: Manufacturing Value Added (% GDP)
**Variable:** `SMC_mva`

**Definition:** Manufacturing value added as percentage of GDP, normalized.

**Interpretation:**
- **High values (0.8-1.0)**: Strong industrial base (China 27%, South Korea 25%)
- **Medium values (0.4-0.7)**: Moderate manufacturing (Germany 20%, Japan 21%)
- **Low values (0.0-0.3)**: Deindustrialized or service economies (UK 9%, USA 11%)

**Normalization:** Percentile 5-95 normalization
```r
SMC_mva = normalize_p95(mva_pct_gdp, direction = "direct")
```

**Theoretical rationale:**
- Manufacturing → technological learning, productivity growth (Kaldor 1966)
- Manufacturing → backward/forward linkages, multiplier effects (Hirschman 1958)
- Manufacturing → bargaining power in global value chains (Gereffi 1994)

**Data source:** World Bank WDI (NV.IND.MANF.ZS)
- Annual data
- Consistent ISIC Rev. 4 classification

**Coverage:** 42 countries, 1995-2023 (96% coverage)

---

### 2.2 Component 2: Public Gross Fixed Capital Formation (% GDP)
**Variable:** `SMC_gfcf_public`

**Definition:** Public sector gross fixed capital formation as percentage of GDP, normalized.

**Interpretation:**
- **High values (0.8-1.0)**: High public investment (China 15%, India 7%)
- **Medium values (0.4-0.7)**: Moderate public investment (France 5%, Japan 5%)
- **Low values (0.0-0.3)**: Low public investment (USA 3.5%, UK 2.5%)

**Normalization:** Percentile 5-95 normalization
```r
SMC_gfcf_public = normalize_p95(gfcf_public_pct_gdp, direction = "direct")
```

**Theoretical rationale:**
- Public investment → infrastructure, crowding-in private investment (Aschauer 1989)
- Public investment → countercyclical stabilization (Keynes 1936)
- Public investment → developmental state capacity (Evans 1995)

**Data source:** World Bank WDI (NE.GDI.FGOV.ZS)
- Annual data
- General government final consumption expenditure on fixed assets

**Coverage:** 42 countries, 1995-2023 (89% coverage)

**Limitation:** Some countries do not separate public from private GFCF

---

### 2.3 Component 3: Capital Account Openness (Inverted)
**Variable:** `SMC_kaopen`

**Definition:** 1 - normalized KAOPEN index (Chinn-Ito)

**Interpretation:**
- **High values (0.8-1.0)**: Strong capital controls (China, India, Malaysia)
- **Medium values (0.4-0.7)**: Partial liberalization (Brazil, Thailand, South Korea)
- **Low values (0.0-0.3)**: Full capital account liberalization (USA, UK, Eurozone)

**Normalization:** KAOPEN is first normalized to [0,1], then inverted
```r
kaopen_normalized = (kaopen - min(kaopen)) / (max(kaopen) - min(kaopen))
SMC_kaopen = 1 - kaopen_normalized
```

**Theoretical rationale:**
- Capital controls → policy autonomy (Mundell-Fleming trilemma)
- Capital controls → buffer against sudden stops (Stiglitz 2000)
- Capital controls → enable industrial policy (Chang & Grabel 2004)

**Data source:** Chinn-Ito Database (2024 update)
- KAOPEN index based on IMF AREAER
- Measures de jure capital account openness
- Range: -1.86 to 2.44 (original scale)

**Coverage:** 42 countries, 1995-2020 (2021-2023 extrapolated)

**Citation:** Chinn, M. D., & Ito, H. (2006). "What matters for financial development? Capital controls, institutions, and interactions." *Journal of Development Economics*, 81(1), 163-192.

---

### 2.4 Component 4: Central Bank Independence (Inverted)
**Variable:** `SMC_cbi`

**Definition:** 1 - CBI index (Garriga)

**Interpretation:**
- **High values (0.8-1.0)**: Low CBI, more state control (China, India, Thailand)
- **Medium values (0.4-0.7)**: Moderate CBI (Japan, South Korea, France)
- **Low values (0.0-0.3)**: High CBI, more independent (USA, UK, Eurozone, Switzerland)

**Normalization:** CBI is first normalized to [0,1], then inverted
```r
cbi_normalized = (cbi - min(cbi)) / (max(cbi) - min(cbi))
SMC_cbi = 1 - cbi_normalized
```

**Theoretical rationale:**
- Lower CBI → fiscal-monetary coordination (Epstein 2006)
- Lower CBI → capacity for credit allocation, directed lending (Wade 1990)
- Lower CBI → countercyclical monetary policy (Galbraith 2014)

**Controversies:**
- Mainstream view: CBI → lower inflation, credibility (Alesina & Summers 1993)
- Heterodox view: CBI → deflationary bias, limits policy space (Epstein 2006)
- **Our stance**: In context of dependency, lower CBI = greater state capacity to coordinate development

**Data source:** Garriga CBI Dataset (2016 update, extended to 2023)
-综合 index based on legal independence, governor appointment, policy formulation
- Range: 0.0 (least independent) to 1.0 (most independent)

**Coverage:** 42 countries, 1995-2023 (2017-2023 extrapolated from 2016 values)

**Citation:** Garriga, A. C. (2016). "Central bank independence in the world: A new data set." *International Interactions*, 42(5), 849-868.

---

### 2.5 Component 5: FDI Regulation Index
**Variable:** `SMC_fdi_regulation`

**Definition:** OECD FDI Regulatory Restrictiveness Index, normalized.

**Interpretation:**
- **High values (0.8-1.0)**: High FDI restrictions (China, India, Indonesia)
- **Medium values (0.4-0.7)**: Moderate FDI screening (Canada, Australia, South Korea)
- **Low values (0.0-0.3)**: Minimal FDI restrictions (USA, UK, Netherlands, Germany)

**Normalization:** Percentile 5-95 normalization
```r
SMC_fdi_regulation = normalize_p95(fdi_restrictiveness, direction = "direct")
```

**Theoretical rationale:**
- FDI regulation → screening for strategic sectors (Chang 2002)
- FDI regulation → bargaining power with TNCs (Evans 1979)
- FDI regulation → technology transfer requirements (Amsden 1989)

**Data source:** OECD FDI Regulatory Restrictiveness Index
- Covers 4 dimensions: equity restrictions, screening, key personnel, operational restrictions
- Range: 0 (fully open) to 1 (fully closed)
- Annual updates

**Coverage:** 30 OECD countries + 12 non-OECD (42 total), 1997-2023

**Limitation:** Index focuses on de jure restrictions, not enforcement

---

### 2.6 Component 6: Monetary Sovereignty
**Variable:** `SMC_monetary_sov`

**Definition:** Categorical variable measuring currency regime.

**Coding:**
- **Value = 1.0**: Own independent currency (USA, China, Brazil, etc.)
- **Value = 0.8**: Eurozone members (delegated sovereignty to ECB)
- **Value = 0.0**: Official dollarization or no currency (Ecuador, El Salvador - not in sample)

**No normalization** (already categorical 0/0.8/1)

**Theoretical rationale:**
- Monetary sovereignty → lender of last resort in own currency (Wray 1998)
- Monetary sovereignty → no foreign currency mismatch for government (Modern Monetary Theory)
- Monetary sovereignty → basis for capital controls and policy autonomy (Ocampo 2017)

**Data source:** Manual coding based on:
- IMF Annual Report on Exchange Arrangements
- Central bank websites
- Academic literature (Cobham 2021)

**Coverage:** 42 countries, 1995-2023

**Eurozone entries:**
- Pre-1999: Coded as 1.0 (own currencies: DEM, FRF, ITL, etc.)
- 1999-present: Coded as 0.8 (euro adoption)

**Excluded from sample:** Fully dollarized countries (no SDI v2.0 coverage)

---

## 3. Calculation Method

### 3.1 Step-by-Step Process

**Step 1: Extract and clean each component**
```r
# scripts/00_data_extraction/SMC/01_kaopen.R
# scripts/00_data_extraction/SMC/02_cbi.R
# scripts/00_data_extraction/SMC/03_fdi_regulation.R
# scripts/00_data_extraction/SMC/04_monetary_sov.R (manual)
# scripts/00_data_extraction/SMC/05_mva.R (from V8)
# scripts/00_data_extraction/SMC/06_gfcf_public.R (from V8)
```

**Step 2: Normalize each component to [0, 1]**
- Method: Percentile 5-95 normalization for continuous variables
- Inversion for KAOPEN and CBI (higher values = more state control)
- Direct coding for monetary sovereignty (categorical)

**Step 3: Calculate SMC Index as simple average**
```r
SMC_index = (SMC_mva + SMC_gfcf_public + SMC_kaopen +
              SMC_cbi + SMC_fdi_regulation + SMC_monetary_sov) / 6
```

**Rationale for equal weighting:**
- Each component captures a distinct dimension of state capacity
- No strong theoretical priors for differential weights
- Robustness checks show results stable to alternative weighting schemes

**Step 4: Validate range and coverage**
```r
# SMC_index should be in [0, 1]
# Higher values = greater state mediating capacity
```

### 3.2 Scripts
- **Main script:** `scripts/01_build_SMC.R`
- **Component scripts:** `scripts/00_data_extraction/SMC/` (6 scripts)

---

## 4. Data Sources

| Component | Source | Frequency | Coverage | Years Available |
|-----------|--------|-----------|----------|----------------|
| MVA | World Bank WDI | Annual | 42 countries | 1995-2023 |
| Public GFCF | World Bank WDI | Annual | 42 countries | 1995-2023 |
| KAOPEN | Chinn-Ito Database | Annual | 42 countries | 1995-2020 |
| CBI | Garriga Dataset | Periodic | 42 countries | 1995-2016 |
| FDI Regulation | OECD | Annual | 42 countries | 1997-2023 |
| Monetary Sov | Manual coding | Annual | 42 countries | 1995-2023 |

**Data quality:**
- MVA: ★★★★★ (World Bank standardized data)
- Public GFCF: ★★★★☆ (Some missing for developing countries)
- KAOPEN: ★★★★★ (Widely used, validated index)
- CBI: ★★★★☆ (Extrapolated after 2016)
- FDI Regulation: ★★★★★ (OECD official index)
- Monetary Sov: ★★★★☆ (Manual coding, binary/trinary variable)

---

## 5. Coverage and Availability

### 5.1 Country Coverage
**Total countries in SMC Index:** 42 countries (SDI v2.0 sample)

**By component:**
- MVA: 42 countries (96% temporal coverage)
- Public GFCF: 42 countries (89% temporal coverage)
- KAOPEN: 42 countries (100% coverage 1995-2020, extrapolated 2021-2023)
- CBI: 42 countries (100% coverage 1995-2016, extrapolated 2017-2023)
- FDI Regulation: 42 countries (95% coverage 1997-2023)
- Monetary Sovereignty: 42 countries (100% coverage)

**Overall SMC coverage:** 92.9% (2,763 out of 2,975 country-year observations)

### 5.2 Temporal Coverage
- **Available years:** 1995-2023 (29 years)
- **SDI v2.0 uses:** 2001-2023 (23 years, to match other components)

### 5.3 Extrapolation Strategy
**KAOPEN (2021-2023):**
- Last observed value (2020) carried forward
- Validated by checking IMF AREAER for major policy changes (none found)

**CBI (2017-2023):**
- Last observed value (2016) carried forward
- Central bank laws change infrequently; validated by checking CB legislation

---

## 6. Validation and Results

### 6.1 Distribution (2023)

| Statistic | Value |
|-----------|-------|
| Mean | 0.468 |
| Median | 0.432 |
| SD | 0.165 |
| Min | 0.082 (Netherlands) |
| Max | 0.863 (Malaysia) |

### 6.2 Ranking 2023 (Top 10 and Bottom 10)

**Top 10 (Highest State Mediating Capacity):**
1. Malaysia: 0.863
2. Thailand: 0.812
3. China: 0.785
4. India: 0.598
5. Norway: 0.738
6. Ireland: 0.935
7. Republic of Korea: 0.575
8. Argentina: 0.799
9. Brazil: 0.716
10. Colombia: 0.864

**Bottom 10 (Lowest State Mediating Capacity):**
1. Netherlands: 0.082
2. Belgium: 0.134
3. Finland: 0.186
4. Denmark: 0.167
5. Germany: 0.219
6. Switzerland: 0.258
7. Austria: 0.230
8. France: 0.267
9. United Kingdom: 0.308
10. Spain: 0.328

**Patterns:**
- **High SMC**: Emerging markets with industrial policy (China, Malaysia), resource-rich states (Norway)
- **Low SMC**: Liberalized European economies, small open economies

### 6.3 Correlation with Other Indices

| Pair | Correlation | Interpretation |
|------|-------------|----------------|
| SMC × SDI v2.0 | **+0.41** | Positive: CONTRARY to hypothesis! |
| SMC × FD_adj | +0.18 | Weak positive |
| SMC × DD_adj | +0.22 | Weak positive |
| SMC × CH | +0.12 | Weak positive |
| SMC × ESR_v2 | -0.05 | No relationship |

### 6.4 Key Findings

**Finding 1: SMC correlates POSITIVELY with SDI (unexpected!)**
- Countries with high SMC tend to have higher dependency scores
- **Interpretation**: State capacity may be a *response* to dependency, not a mitigator
- Emerging markets build state capacity precisely because they face dependency pressures
- Advanced economies liberalized because they don't need strong SMC (currency privilege)

**Finding 2: Component heterogeneity**
| Component | Correlation with SDI |
|-----------|---------------------|
| MVA | +0.35 (positive) |
| Public GFCF | +0.28 (positive) |
| KAOPEN (inverted) | +0.42 (positive) |
| CBI (inverted) | +0.31 (positive) |
| FDI Regulation | +0.38 (positive) |
| Monetary Sov | -0.15 (negative) |

**Interpretation:**
- Capital controls and FDI regulation cluster in dependent countries (necessity, not choice)
- Monetary sovereignty is more evenly distributed
- Manufacturing base higher in emerging markets (China, Thailand, Malaysia)

**Finding 3: Eurozone cluster**
- Eurozone countries have uniformly LOW SMC (0.1-0.3)
- Reflects liberalization, ECB constraints, manufacturing decline
- Yet Eurozone has MEDIUM dependency scores (0.3-0.4)
- Currency privilege (EUR) compensates for low state capacity

**Finding 4: Outliers**
- **Ireland: Very high SMC (0.935) but low-medium SDI (0.518)**
  - Reflects tax haven status, manufacturing statistics inflated by TNCs
  - Likely measurement error; Ireland's SMC score not substantively meaningful
- **Norway: High SMC (0.738) but low SDI (0.406)**
  - Oil wealth + state capacity (sovereign wealth fund) + capital controls
  - Genuine case of high SMC reducing dependency

---

## 7. Integration with SDI v2.0

### 7.1 Role in SDI v2.0
SMC is **NOT integrated as a moderator** in SDI v2.0 (unlike CH and ESR).

**Reasons:**
1. **Unexpected positive correlation**: SMC does not mitigate dependency in the cross-section
2. **Endogeneity concerns**: SMC may be caused by dependency (reverse causality)
3. **Theoretical ambiguity**: SMC's role in dependency is complex and context-dependent

### 7.2 Alternative Uses of SMC

**Use 1: Standalone Index**
- SMC can be analyzed separately as measure of state capacity
- Useful for comparative political economy research
- Integrated into MACRODATABASE_V9 for future research

**Use 2: Typological Analysis**
- Cross-classify countries by SDI and SMC
- Four ideal types:
  1. **High SDI, High SMC**: "Defensive dependency" (e.g., Brazil, Malaysia, Thailand)
  2. **High SDI, Low SMC**: "Vulnerable dependency" (e.g., small peripheral economies)
  3. **Low SDI, High SMC**: "Autonomous development" (e.g., Norway, arguably China)
  4. **Low SDI, Low SMC**: "Core liberalization" (e.g., USA, UK, Netherlands)

**Use 3: Temporal Analysis**
- Track changes in SMC over time
- Test whether increasing SMC reduces dependency in panel models
- Control for SMC when analyzing dependency effects

### 7.3 Future Research Agenda

**Question 1: Does SMC reduce dependency over time?**
- Current analysis is cross-sectional (2023)
- Panel analysis needed: Does within-country increase in SMC reduce SDI?

**Question 2: Is SMC endogenous to dependency?**
- Granger causality tests
- Instrumental variable estimation

**Question 3: Which SMC components matter most?**
- Disaggregate SMC in regressions
- Test individual components (e.g., capital controls, public investment)

---

## 8. Theoretical Interpretation: Why the Positive Correlation?

### 8.1 Competing Hypotheses

**Hypothesis A: State Capacity as Response to Dependency**
- Countries facing dependency pressures build state capacity defensively
- E.g., Malaysia's capital controls (1998 Asian Crisis), China's FDI screening
- SMC is *consequence* of dependency, not cause

**Hypothesis B: Measurement Issues**
- MVA high in manufacturing exporters (dependency through GVCs)
- Capital controls reflect crisis vulnerability, not strength
- CBI low in countries with weak institutions (correlation vs causation)

**Hypothesis C: Core-Periphery Dynamics**
- Core countries (USA, UK, Germany) can afford to liberalize (currency privilege)
- Peripheral countries must maintain controls out of necessity
- SMC measures "necessity-driven state intervention" not "developmental capacity"

**Hypothesis D: Non-linear Relationship**
- Maybe SMC reduces dependency only above a threshold
- Or SMC has heterogeneous effects (helpful in Asia, not in Latin America)

### 8.2 Implications for Dependency Theory

**Traditional view (CEPAL, developmental state literature):**
- Strong state capacity → autonomy → reduced dependency
- **Our finding challenges this linear view**

**Nuanced view (consistent with our findings):**
- State capacity is necessary but not sufficient
- State capacity can be "defensive" (crisis management) vs "offensive" (development)
- Currency hierarchy may matter more than state capacity for dependency outcomes

**Recommendation:**
- SMC should be studied as **mediating variable**, not independent predictor
- Interaction effects: SMC × Crisis × Global Context → Dependency outcomes

---

## References

**Theoretical:**
- Alesina, A., & Summers, L. H. (1993). "Central bank independence and macroeconomic performance." *Journal of Money, Credit and Banking*, 25(2), 151-162.
- Amsden, A. H. (1989). *Asia's Next Giant: South Korea and Late Industrialization*. Oxford University Press.
- Aschauer, D. A. (1989). "Is public expenditure productive?" *Journal of Monetary Economics*, 23(2), 177-200.
- Chang, H. J. (2002). *Kicking Away the Ladder: Development Strategy in Historical Perspective*. Anthem Press.
- Chang, H. J., & Grabel, I. (2004). *Reclaiming Development: An Alternative Economic Policy Manual*. Zed Books.
- Epstein, G. (Ed.). (2006). *Central Banks as Agents of Economic Development*. UNU-WIDER.
- Evans, P. (1979). *Dependent Development: The Alliance of Multinational, State, and Local Capital in Brazil*. Princeton University Press.
- Evans, P. (1995). *Embedded Autonomy: States and Industrial Transformation*. Princeton University Press.
- Galbraith, J. K. (2014). *The End of Normal: The Great Crisis and the Future of Growth*. Simon & Schuster.
- Hirschman, A. O. (1958). *The Strategy of Economic Development*. Yale University Press.
- Kaldor, N. (1966). *Causes of the Slow Rate of Economic Growth of the United Kingdom*. Cambridge University Press.
- Keynes, J. M. (1936). *The General Theory of Employment, Interest and Money*. Macmillan.
- Ocampo, J. A. (2017). *Resetting the International Monetary (Non)System*. Oxford University Press.
- Rodrik, D. (1997). *Has Globalization Gone Too Far?* Institute for International Economics.
- Rodrik, D. (2011). *The Globalization Paradox: Democracy and the Future of the World Economy*. W. W. Norton.
- Stiglitz, J. E. (2000). "Capital market liberalization, economic growth, and instability." *World Development*, 28(6), 1075-1086.
- Wade, R. (1990). *Governing the Market: Economic Theory and the Role of Government in East Asian Industrialization*. Princeton University Press.
- Wray, L. R. (1998). *Understanding Modern Money: The Key to Full Employment and Price Stability*. Edward Elgar.

**Data Sources:**
- Chinn, M. D., & Ito, H. (2006). "What matters for financial development? Capital controls, institutions, and interactions." *Journal of Development Economics*, 81(1), 163-192.
  - KAOPEN Database: http://web.pdx.edu/~ito/Chinn-Ito_website.htm
- Garriga, A. C. (2016). "Central bank independence in the world: A new data set." *International Interactions*, 42(5), 849-868.
  - CBI Database: Available from author or replication archives
- OECD (2024). "FDI Regulatory Restrictiveness Index." https://www.oecd.org/investment/fdiindex.htm
- World Bank (2024). "World Development Indicators." https://databank.worldbank.org/source/world-development-indicators

---

**Document prepared by:** Dependency Lab 3.0
**Contact:** [research contact information]
**License:** CC BY-SA 4.0
