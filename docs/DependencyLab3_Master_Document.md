# DEPENDENCY LAB 3.0
## Master Technical & Research Document
### Integrated Framework: SDI · SMC · SRO · SCR · DAI

**Author:** Emiliano López  
**Affiliation:** IdIHCS-CONICET / Universidad Nacional de La Plata · Tricontinental Institute for Social Research  
**Version:** March 2026 (internal working document for platform development)  
**Status:** Active — for use with Claude Code to complete platform build

---

## TABLE OF CONTENTS

1. [Purpose and Scope](#1-purpose-and-scope)
2. [Theoretical Architecture: *Beyond Obsolescence*](#2-theoretical-architecture-beyond-obsolescence)
3. [Complete Index System: Five Instruments](#3-complete-index-system-five-instruments)
   - 3.1 SDI v2.0 — Structural Dependency Index
   - 3.2 SMC — State Mediating Capacity
   - 3.3 SCR — State-Capital Relations (new)
   - 3.4 DAI — Delinking Advancement Index (new)
   - 3.5 SRO — Structural Research Observatory
4. [Data Architecture: MACRODATABASE V9](#4-data-architecture-macrodatabase-v9)
5. [Six-Quadrant Analytical Typology](#5-six-quadrant-analytical-typology)
6. [Country Case Studies](#6-country-case-studies)
7. [Platform Specifications for Development](#7-platform-specifications-for-development)
8. [Pending Tasks & Sprint Plan](#8-pending-tasks--sprint-plan)
9. [Bibliography](#9-bibliography)

---

## 1. PURPOSE AND SCOPE

Dependency Lab 3.0 is an **interactive research and visualization platform** for systematic analysis of structural dependency in the contemporary global economy. It operationalizes Marxist dependency theory — drawing on Baran, Amin, Marini, Dos Santos, and Bambirra — through five complementary quantitative indices and a qualitative country research layer, enabling both cross-country comparison and longitudinal trajectory analysis.

### What the platform does

- **Measures** structural constraints on peripheral accumulation across six dimensions (SDI v2.0)
- **Tracks** state institutional capacity to navigate those constraints (SMC)
- **Assesses** in whose interests state capacity is deployed — class direction of state action (SCR)
- **Evaluates** the directional orientation of external economic relations — toward metropolitan demand or internal priorities (DAI)
- **Disaggregates** country-specific structural conditions through qualitative research layers (SRO)

### Guiding paradox

The framework is motivated by a central paradox: Western hegemony is in structural decline, yet the mechanisms of peripheral dependency have not weakened — they have become more sophisticated and less visible, operating through financial hierarchies, technological monopolization, and institutional asymmetries. The multipolar transition creates *opportunities* for autonomous development that only materialize when states have both the institutional capacity (SMC) and the class-political orientation (SCR) to implement strategies of selective delinking (DAI).

### For Claude Code

This document provides the complete analytical specification for all five indices, the data pipeline, and the platform modules that need to be built. Each section specifies: variable definitions, data sources with URLs, computation formulas, validation logic, and visualization requirements. The MACRODATABASE V9 is the master data file (`data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv`, 2,975 obs × 183 variables, 42 countries, 1995–2023).

---

## 2. THEORETICAL ARCHITECTURE: *BEYOND OBSOLESCENCE*

The analytical framework is grounded in *Beyond Obsolescence: Dependency Analysis as Cornerstone of Global South Political Economy in the Multipolar Era* (López, RIPE, 2026). The argument proceeds in three layers.

### 2.1 The Classical Dependency Tradition

Classical Marxist dependency theory — developed as a tricontinental synthesis across Latin America, Africa, and Asia — identifies the structural mechanisms by which global capitalism systematically produces and reproduces asymmetric development:

| Theorist | Key Mechanism | Index Operationalization |
|---|---|---|
| **Baran** (1957) | Surplus extraction: actual vs. potential surplus | DD dimension, Baran ratio analysis |
| **Marini** (1973) | Super-exploitation: wages below value of labor power | DD_adj via ESR modulation |
| **Dos Santos** (1970) | Structural conditioning: development of some = underdevelopment of others | SDI as systemic position |
| **Amin** (1976, 1990) | Autocentric vs. extraverted accumulation; delinking | DAI measures delinking direction |
| **Bambirra** (1972) | Dependent capitalism as class configuration | SCR captures class direction of state |

### 2.2 The Multipolar Conjuncture

The contemporary analysis begins with the paradox: US hegemonic decline has not produced a weakening of dependency mechanisms but their intensification through new forms. Four structural processes define the current conjuncture:

1. **Subordinate financialization** — peripheral economies' insertion into global capital markets is structurally asymmetric (Kaltenbrunner & Painceira 2018; Bonizzi et al. 2019)
2. **GVC hierarchy** — global value chain integration reproduces dependency through technological control and value extraction (Suwandi 2019; Dallas et al. 2019)
3. **Monetary hierarchy** — the currency system amplifies financial vulnerability for peripheral economies (captured by CH modulator on FD)
4. **Imperial aggression** — hegemonic decline produces military and financial coercion, not accommodation (Merino & Morgenfeld 2025)

### 2.3 The Measurement Framework

The framework operationalizes two sets of analytical questions through five indices:

```
QUESTION SET 1: STRUCTURAL POSITION
  SDI → How structurally dependent is this economy?
        Dimensions: CD, FD_adj, PD, TD, ND, DD_adj [range 0–1]

QUESTION SET 2: STATE AND AGENCY
  SMC → What institutional capacity does the state have?
        Dimensions: MVA, GFCF, KAOPEN, CBI, FDI_REG, MON_SOV [range 0–1]
  SCR → In whose class interests is that capacity deployed?
        Dimensions: SOE, public banking, fiscal progressivity, labor power, capital retention [range 0–1]
  DAI → In what direction are external economic relations oriented?
        Dimensions: trade_south, manuf_south, tech_autonomy, alt_finance, monetary_sov [range 0–1]

QUALITATIVE LAYER:
  SRO → What are the concrete structural conditions at country level?
        Levels L1–L4: macro political economy → structural determinants → institutional capacity
```

### 2.4 Key Analytical Claims

From these five instruments, the framework can generate four analytically significant findings:

**Finding A — Persistence:** Most peripheral economies show narrow SDI variation over 28 years (1996–2023). Dependency is structurally reproduced, not dissolved by growth.

**Finding B — Exception:** China's SDI declined from 0.711 (1996) to 0.149 (2023) — a uniquely successful trajectory requiring *both* high SMC *and* class-political orientation (SCR) toward developmental goals.

**Finding C — Sophistication:** Contemporary dependency operates through mechanisms that appear voluntary and market-driven (FDI, trade agreements, financial integration) but reproduce asymmetric value extraction.

**Finding D — Conditionality:** The multipolar transition creates structural opportunities but not automatic benefits. Whether opportunities translate into developmental gains depends on the state's class-political content (SCR) and the directionality of external relations (DAI).

---

## 3. COMPLETE INDEX SYSTEM: FIVE INSTRUMENTS

### 3.1 SDI v2.0 — Structural Dependency Index

#### Status: ✅ COMPLETE (828 obs, 30 countries, 1996–2023)

#### Conceptual definition

SDI v2.0 measures the **structural subordination** of an economy within the global capitalist system — the multi-dimensional constraints that limit the autonomy of economic policy and reproduce asymmetric power relations. It operationalizes Marini's analysis of the dependent capital circuit (D-M...P...M'-D') across six phases of accumulation.

#### Dimensional architecture

| Dimension | Abbreviation | Theoretical Source | Key Variables | Adjuster |
|---|---|---|---|---|
| Commercial Dependency | CD | Prebisch (1949); Emmanuel (1972) | Export concentration, terms of trade, primary commodity share | None |
| Financial Dependency | FD_adj | Kaltenbrunner & Painceira (2018); Hausmann & Panizza (2003) | FC debt ratio, portfolio exposure, debt service | **CH modulator** |
| Productive Dependency | PD | Furtado (1964); Evans (1979) | FDI stock/GDP, foreign control of strategic sectors | None |
| Technological Dependency | TD | Amin (1976); Suwandi (2019) | High-tech import ratio, R&D gap, patent balance | None |
| Network Dependency | ND | Dallas et al. (2019); Gereffi (2018) | GVC backward participation, betweenness centrality | None |
| Distributive Dependency | DD_adj | Marini (1973); Bhattacharya (2017) | Wage share, surplus extraction, Gini | **ESR modulator** |

#### Modulator 1: Currency Hierarchy (CH)

CH amplifies FD for economies with subordinate currencies and reduces it for monetary hegemons:

```
FD_adj = FD_v2.0 × (1 + 0.5 × (1 - CH_index))
```

CH components (4 variables, equal weight after normalization):
- `fc_debt_inverted` — 1 minus foreign currency debt share (higher = more monetary sovereignty)
- `sdr_weight_norm` — weight in IMF SDR basket [USD=43.38%, EUR=29.31%, CNY=12.28%, JPY=7.59%, GBP=7.44%, others=0]
- `swap_access` — access to central bank swap lines [standing=1.0, temporal=0.5, none=0]
- `fx_reserves_share_norm` — share of global FX reserves held in this currency

**Validation:** Peru (CH=0.000): FD amplified +50%. USA (CH=0.882): FD amplified only +5.9%. Correlation CH × % change FD = −1.000.

#### Modulator 2: Expanded Social Reproduction v2 (ESR_v2)

ESR amplifies DD for economies with weak social provisioning:

```
DD_adj = DD × (1 + 0.5 × (1 - ESR_v2))
```

ESR_v2 components (5 variables):
- `life_expectancy` — life expectancy at birth (years), normalized [outcome-based, replaces health_exp input]
- `education_exp_norm` — public education expenditure % GDP
- `flfp_norm` — female labor force participation rate
- `mmr_norm` — maternal mortality ratio (inverted — lower MMR = higher ESR)
- `food_sovereignty_norm` — food production index (FAO)

**Innovation vs ESR v1:** Uses life expectancy (outcome) rather than health expenditure (input). China ESR rises from 0.563 to 0.676 because its system is *efficient*, not just well-funded. USA ESR falls from 0.734 to 0.671 because high spending produces mediocre outcomes.

#### Aggregation: PCA

```
SDI_v2.0 = normalize(PC1)
where PC1 = PCA(CD, FD_adj, PD, TD, ND, DD_adj)
PC1 explains 49.97% of total variance
```

PC1 loadings (2023): DD_adj (0.850) > PD (0.820) > TD (0.636) > FD_adj (0.629) > ND (0.606) > CD (0.506)

#### Key results: 2023 rankings

**Most dependent (top 5):**
1. Thailand: 0.867
2. Mexico: 0.831
3. Colombia: 0.762
4. Peru: 0.700
5. Malaysia: 0.693

**Least dependent (bottom 5):**
30. USA: 0.086
29. China: 0.149
28. Germany: 0.155
27. Norway: 0.223
26. South Korea: 0.252

**Correlation with SDI v1.5:** r = 0.969 (high continuity). Structural meaning: v2.0 better differentiates within the periphery and more precisely identifies monetary hierarchy effects.

#### Data files

```
data/processed/SDI_v2.0_PANEL.csv          — full panel 1996–2023
data/processed/SDI_v2.0_RANKING_2023.csv   — cross-section 2023
data/processed/CH.csv                       — Currency Hierarchy panel
data/processed/ESR_v2_panel.csv            — ESR v2 panel
data/processed/FD_v2.0_panel.csv           — Financial Dependency v2
data/processed/DD_adjusted_panel.csv       — DD adjusted by ESR
data/processed/FD_adjusted_panel.csv       — FD adjusted by CH
```

---

### 3.2 SMC — State Mediating Capacity

#### Status: ✅ COMPLETE (42 countries, 1996–2023, 92.9% coverage)

#### Conceptual definition

SMC measures the **institutional and economic capacity of the state** to mediate between domestic accumulation and global capital flows. Following Jessop's (2007, 2016) strategic-relational approach and the developmental state literature (Evans 1995; Amsden 1989; Wade 1990), SMC captures not administrative quality per se but the concrete instruments through which states can direct accumulation, defend monetary sovereignty, and condition foreign capital's access to domestic markets.

**Critical distinction from SCR:** SMC measures *whether* the state has capacity. SCR (below) measures *in whose interests* it uses it. A state can score high SMC and low SCR (Gulf petromonarchies: capable but comprador). China current: high both.

#### Component architecture

| Component | Variable | Source | Theoretical Grounding |
|---|---|---|---|
| `SMC_mva` | Manufacturing value added % GDP | World Bank WDI NV.IND.MANF.ZS | Kaldor (1966): manufacturing as developmental engine |
| `SMC_gfcf_public` | Public gross fixed capital formation % GDP | IMF WEO; PWT | Aschauer (1989): public investment and productivity |
| `SMC_kaopen` | 1 − Chinn-Ito financial openness index | Chinn & Ito (2006) | Capital controls as policy instrument |
| `SMC_cbi` | 1 − Central bank independence (Garriga 2016) | Harvard Dataverse | CBI limits monetary policy autonomy |
| `SMC_fdi_regulation` | FDI restrictiveness index (inverted) | OECD; UNCTAD binary proxy | Conditionality of foreign investment |
| `SMC_monetary_sov` | Composite monetary sovereignty score | IRR exchange rate regime + dollarization | Monetary autonomy for countercyclical policy |

**Formula:**
```
SMC_index = mean(normalize_p95(mva_norm, gfcf_norm, kaopen_norm, 
                               cbi_norm, fdi_reg_norm, monetary_sov_norm))
```

#### Key results: 2023 rankings

**Top SMC (highest state capacity):**
1. Thailand: 0.566
2. China: 0.550
3. India: 0.541
4. Malaysia: 0.520
5. South Korea: 0.510

**Bottom SMC (lowest state capacity):**
42. Netherlands: 0.071
41. Luxembourg: 0.083
40. Ireland: 0.108
39. New Zealand: 0.098
38. Australia: 0.102

**Analytical interpretation:** The paradox of low SMC in wealthy European/Oceanian economies is not state failure — it reflects that their development model is premised precisely on abandoning the instruments SMC measures. Small open economies that depend on monetary and commercial hierarchies their trading partners challenged.

#### Data file

```
data/processed/SMC.csv — complete panel 42 countries 1996–2023
```

---

### 3.3 SCR — State-Capital Relations Index

#### Status: 🔲 IN DESIGN — construction to begin this sprint

#### Conceptual definition

> **SCR** measures the degree to which the state operates with *relative autonomy from the dominant fractions of capital* — particularly financial and comprador capital — and deploys its institutional capacity in service of a nationally-oriented accumulation project.

SCR is **not** a measure of authoritarian capacity or bureaucratic quality. It measures the *class direction* of state action: toward national-popular accumulation or toward metropolitan-comprador reproduction. This distinction — critical in Poulantzas (1978), operationalized through Jessop's (2016) strategic-relational approach — is what transforms the static SMC quadrant map into a dynamic theory of developmental trajectories.

**The key problem SCR solves:** Identical SMC scores can correspond to radically different political economies. South Korea 1975 (high SMC, high SCR: developmental state disciplining chaebols) and Saudi Arabia 2023 (high SMC, low SCR: capable state serving comprador-rentier interests) cannot be distinguished by SMC alone.

#### Component architecture

```
SCR = f(
  SOE_strategic,        -- State ownership in commanding heights
  public_banking,       -- Public control over credit allocation
  fiscal_progressivity, -- Who bears the tax burden: capital or labor?
  labor_power,          -- Institutional strength of labor vs. capital
  capital_retention     -- Absence of capital flight = state contains comprador fraction
)
```

#### Variable specification

| Variable | Operationalization | Source | URL | Direction |
|---|---|---|---|---|
| `SCR_soe` | SOE share of assets in energy + banking + telecoms | World Bank SOE Database; OECD; national accounts | https://www.worldbank.org/en/topic/competitiveness/brief/soe | + |
| `SCR_public_bank` | Public bank assets / total banking system assets | IMF Financial Access Survey (FAS) | https://data.imf.org/?sk=E5DCAB7E | + |
| `SCR_fiscal` | Tax revenue from capital/wealth / total tax revenue | ICTD Government Revenue Dataset | https://www.ictd.ac/dataset/grd/ | + |
| `SCR_labor` | Union density % × (1 − ITUC Rights Index/5) | ILO ILOSTAT; ITUC Global Rights Index | https://ilostat.ilo.org/; https://www.ituc-csi.org/ituc-global-rights-index | + |
| `SCR_retention` | 1 − (capital_flight / GDP) [Ndikumana-Boyce method] | PERI/UMass dataset; UNCTAD IIP | https://www.peri.umass.edu/ | + |

**Formula (preliminary — PCA to derive empirical loadings):**
```
SCR_index = normalize_p95(
  0.25 × SCR_soe_norm +
  0.20 × SCR_public_bank_norm +
  0.20 × SCR_fiscal_norm +
  0.20 × SCR_labor_norm +
  0.15 × SCR_retention_norm
)
```

#### Theoretical validation criteria

- SCR should correlate **negatively** with capital flight / GDP
- SCR should be **independent from SMC** in cases of high-capacity comprador states (Gulf, Singapore)
- SCR trajectory South Korea: high 1970–1990 → declining 1995–2023 as chaebol capture deepens
- SCR trajectory China: sustained high despite reform era as party-state retains strategic direction
- SCR trajectory Vietnam: declining 2012–2023 as private capital (Vingroup, VinFast) expands vs. SOEs

#### Data availability assessment (for 30 SDI countries)

| Variable | Global Coverage | Difficulty | Priority |
|---|---|---|---|
| `SCR_public_bank` | IMF FAS: 180+ countries | **Low — 1 hr download** | P4 |
| `SCR_fiscal` | ICTD GRPD: 190+ countries | **Low — 1 hr download** | P5 |
| `SCR_labor` | ILO + ITUC: 100+ countries | **Low — 1 hr download** | P6 |
| `SCR_retention` | N-B Africa dataset + UNCTAD expansion | Medium — 3–4 hrs | P3 |
| `SCR_soe` | WB SOE DB: irregular coverage | High — 4–5 hrs manual | P7 (later) |

---

### 3.4 DAI — Delinking Advancement Index

#### Status: 🔲 IN DESIGN — DAI v0.1 can be built within current sprint (fast track available)

#### Conceptual definition

> **DAI** measures the degree to which a country's external economic relations — commercial, financial, and technological — are *subordinated to internal developmental priorities* rather than oriented toward metropolitan needs, demand, and capital.

DAI operationalizes Amin's (1990) core distinction between **autocentric accumulation** (internal dynamic dominates external insertion) and **extraverted accumulation** (metropolitan demand and capital determine internal structure). Delinking does not mean autarky: it means "subjecting external relations to the logic of internal development" (Amin 1990, p. 62). The methodological template is Macheda & Nadalini (2021) who measure China's delinking trajectory through labor terms of trade, SOE ratios, and exchange rate autonomy.

**Fundamental validation:** DAI should correlate **negatively** with SDI. If more delinking → less structural dependency, this cross-validates both indices simultaneously.

#### Component architecture

```
DAI = f(
  trade_south,          -- Share of exports going to Global South
  manuf_south,          -- Manufactures traded South-South (not just commodities)
  tech_autonomy,        -- Endogenous technological capacity
  alt_finance,          -- Participation in non-Bretton-Woods financial institutions
  monetary_sovereignty  -- Exchange rate regime and reserve composition
)
```

#### Variable specification

| Variable | Operationalization | Source | URL | Direction |
|---|---|---|---|---|
| `DAI_trade_south` | % total exports to non-OECD countries | WITS bilateral trade / UNCTAD Stat | https://wits.worldbank.org/ | + |
| `DAI_manuf_south` | % manufacturing exports (HS 84–92) to Global South | WITS / UN COMTRADE | https://wits.worldbank.org/ | + |
| `DAI_tech_autonomy` | Resident patent applications / total applications | WIPO IP Stats; WDI IP.PAT.RESD | https://www.wipo.int/ipstats/ | + |
| `DAI_alt_finance` | Institutional membership score (see coding below) | Manual coding from websites | Multiple | + |
| `DAI_monetary_sov` | IRR exchange rate regime + % reserves not in USD | Ilzetzki-Reinhart-Rogoff; IMF COFER | http://www.carmenreinhart.com/ | + |

**Alt_finance coding protocol (manual, ~2–3 hrs for 42 countries):**
```
NDB (New Development Bank):
  Founding member (BRA, RUS, IND, CHN, ZAF): 1.0
  Post-2021 member (ARG, EGY, UAE, BGD, URY, etc.): 0.7
  Dialogue partner: 0.3
  Not member: 0.0

AIIB (Asian Infrastructure Investment Bank):
  Member: 1.0 / Non-member: 0.0

CAF (Development Bank of Latin America):
  Member: 1.0 / Non-member: 0.0

FLAR (Latin American Reserve Fund):
  Member (BOL, COL, CRI, ECU, PER, URY, VEN): 1.0

PBOC bilateral swap line (active):
  Active: 1.0 / None: 0.0

alt_finance_score = weighted_sum / max_possible → normalize [0,1]
```

**Formula:**
```
DAI_index = normalize_p95(
  0.25 × DAI_trade_south_norm +
  0.20 × DAI_manuf_south_norm +
  0.20 × DAI_tech_autonomy_norm +
  0.20 × DAI_alt_finance_norm +
  0.15 × DAI_monetary_sov_norm
)
```

#### DAI v0.1 Fast Track (buildable in current sprint)

Three of five variables are already available or quick to download. Build v0.1 with 4 variables now, add `manuf_south` once WITS data is downloaded:

```r
# Step 1: Variables accessible immediately
# DAI_trade_south: WITS → Trade Flows → All reporters, non-OECD partners
# DAI_tech_autonomy: WDI IP.PAT.RESD / (IP.PAT.RESD + IP.PAT.NRES)
# DAI_monetary_sov: already in SMC as SMC_monetary_sov — reuse directly

# Step 2: Manual coding (2–3 hrs)
# DAI_alt_finance: code 42 countries against institutions listed above

# Step 3: DAI v0.1 construction
library(tidyverse)

normalize_p95 <- function(x) {
  p5  <- quantile(x, 0.05, na.rm = TRUE)
  p95 <- quantile(x, 0.95, na.rm = TRUE)
  pmax(0, pmin(1, (x - p5) / (p95 - p5)))
}

dai_v01 <- trade_south %>%
  left_join(tech_autonomy) %>%
  left_join(monetary_sov %>% select(iso3, year, SMC_monetary_sov)) %>%
  left_join(alt_finance) %>%
  mutate(
    trade_south_n   = normalize_p95(pct_exports_nonoecd),
    tech_autonomy_n = normalize_p95(resident_patent_share),
    monetary_sov_n  = normalize_p95(SMC_monetary_sov),
    alt_finance_n   = normalize_p95(alt_finance_score),
    DAI_v01 = (0.30 * trade_south_n + 0.25 * tech_autonomy_n +
               0.25 * monetary_sov_n + 0.20 * alt_finance_n)
  )

# Critical validation
cor.test(dai_v01$DAI_v01, dai_v01$SDI_v2.0, method = "spearman")
# Expected: negative correlation (more delinking → less dependency)
```

---

### 3.5 SRO — Structural Research Observatory

#### Status: ⏳ IN PROGRESS — Vietnam L3/L4 active; template established

#### Conceptual definition

The SRO is the **qualitative and meso-level complement** to the four quantitative indices. Where SDI, SMC, SCR, and DAI provide aggregate, longitudinal measures of structural position and state capacity, the SRO disaggregates specific structural dimensions into their concrete components at the country level: education systems, innovation capacity, demographic structure, social inequality, urbanization, and labor market formalization.

The SRO creates a **recursive analytical loop**: macro indices are both validated (do the numbers match the structural conditions?) and enriched (what micro mechanisms drive the macro patterns?) by country-level structural research.

#### SRO levels

```
L1 — Global Structural Position
     World-system position, commodity chains, terms of trade evolution
     Feeds directly into: SDI dimensions (CD, TD, ND)

L2 — State-Capital Configuration  
     Historical class structure, accumulation regime, institutional trajectory
     Feeds directly into: SMC, SCR interpretation

L3 — Structural Determinants
     3.7 Education system: enrollment rates, mean years schooling, public expenditure
     3.8 Innovation capacity: R&D/GDP, researchers/million, scientific publications
     3.9 Demographic structure: age dependency, population growth, urbanization
     Feeds into: ESR components, SMC manufacturing capacity

L4 — Structural Conditions
     3.10 Social inequality: Gini, income shares, poverty rates
     3.11 Housing and urbanization: urbanization rate, slum population
     3.12 Labor market: informality rate, vulnerable employment, social protection
     Feeds into: DD_adj, ESR labor components, SCR labor power dimension
```

#### Active case: Vietnam

The Vietnam SRO (L3 and L4) is the pilot for the full SRO methodology. Coverage status:

| Layer | Dimension | Variable | Status | Source |
|---|---|---|---|---|
| L3 | Education | Secondary enrollment rate | ✅ Full (13 pts) | WDI SE.SEC.ENRR |
| L3 | Education | Tertiary enrollment rate | ✅ Full (40 pts) | WDI SE.TER.ENRR |
| L3 | Education | Public education exp/GDP | ✅ Full (15 pts) | WDI SE.XPD.TOTL.GD.ZS |
| L3 | Education | Mean years of schooling | ⚠️ Gap post-2010 | UNDP HDR (manual download) |
| L3 | Innovation | Researchers per million | ✅ Full (6 pts) | WDI SP.POP.SCIE.RD.P6 |
| L3 | Innovation | R&D expenditure/GDP | ✅ Full (7 pts) | WDI GB.XPD.RSDV.GD.ZS |
| L3 | Innovation | Scientific publications/capita | ✅ Calculable | IP.JRN.ARTC.SC / SP.POP.TOTL |
| L3 | Demography | Population & growth | ✅ Full (65 pts) | WDI SP.POP.TOTL |
| L4 | Inequality | Gini coefficient | ✅ Full (13 pts) | WDI SI.POV.GINI |
| L4 | Inequality | Income share top/bottom 10% | ✅ Full (13 pts) | WDI SI.DST.* |
| L4 | Urbanization | Urbanization rate | ✅ Full (65 pts) | WDI SP.URB.TOTL.IN.ZS |
| L4 | Labor | Informal employment rate | ⚠️ Gap — ILO manual | ILO ILOSTAT (not in WDI) |
| L4 | Labor | Vulnerable employment rate | ✅ Full (33 pts) | WDI SL.EMP.VULN.ZS |
| L4 | Labor | Social protection coverage | ✅ Partial (6 pts) | WDI per_allsp.cov_pop_tot |

**Two remaining gaps for Vietnam:**
1. **Mean years of schooling post-2010:** Manual download from UNDP HDR → https://hdr.undp.org/data-center/human-development-index
2. **Informal employment rate:** ILO ILOSTAT → https://ilostat.ilo.org/data/ → Topic: Informality → Country: Viet Nam → Indicator: EMP_NIFL_SEX_ECO_NB

**SRO → SCR/DAI connection (Vietnam):**
- Low labor power (ITUC Rights Index 5/5 = most repressive): directly validates low `SCR_labor`
- ~70% exports dominated by Samsung/Intel/LG: directly informs DAI and `SCR_soe` analysis
- Rising private capital (Vingroup, VinFast) vs. declining SOE share: the central SCR research question

---

## 4. DATA ARCHITECTURE: MACRODATABASE V9

### 4.1 Master file specifications

```
File: data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv
Observations: 2,975 (country-year pairs)
Variables: 183 (160 from V8 + 23 new)
Countries: 42
Period: 1995–2023 (29 years)
Size: 5.75 MB
```

### 4.2 Variable inventory

**Indices (4):**
- `SDI_v2.0` — Structural Dependency Index v2.0 [0,1]
- `CH_index` — Currency Hierarchy Index [0,1]
- `ESR_v2` — Expanded Social Reproduction v2 [0,1]
- `SMC_index` — State Mediating Capacity Index [0,1]

**Adjusted dimensions (2):**
- `FD_adj_v2` — Financial Dependency adjusted by CH [0,1]
- `DD_adj_v2` — Distributive Dependency adjusted by ESR_v2 [0,1]

**CH components (5):**
- `CH_fc_debt_inverted`, `CH_fc_debt_ratio`, `CH_sdr_weight`, `CH_swap_access`, `CH_fx_reserves`

**ESR_v2 components (6):**
- `ESR_life_exp`, `ESR_life_exp_norm`, `ESR_education_norm`, `ESR_flfp_norm`, `ESR_mmr_norm`, `ESR_food_norm`

**SMC components (6):**
- `SMC_mva`, `SMC_gfcf_public`, `SMC_kaopen`, `SMC_cbi`, `SMC_fdi_regulation`, `SMC_monetary_sov`

**Variables to add (pending):**
- `SCR_index` + 5 components (build this sprint)
- `DAI_index` + 5 components (build this sprint)

### 4.3 Coverage map

| Index | Countries with data | Period | % Coverage in V9 |
|---|---|---|---|
| SDI_v2.0 | 30 | 1996–2023 | 27.8% (constrained by FC debt BIS data) |
| SMC_index | 42 | 1996–2023 | 92.9% |
| ESR_v2 | 42 | 1996–2023 | 39.5% |
| CH_index | 42 | 1996–2023 | 39.5% |
| SCR_index | 30–42 (TBD) | 1996–2023 | TBD |
| DAI_index | 30–42 (TBD) | 1996–2023 | TBD |

### 4.4 Country list (42 countries)

**SDI v2.0 core (30 with complete BIS data):**
ARG, AUS, AUT, BEL, BRA, CAN, CHL, CHN, COL, DNK, FIN, FRA, DEU, IND, IRL, ITA, JPN, MYS, MEX, NLD, NOR, PER, KOR, ESP, SWE, CHE, THA, GBR, USA + 1 additional TBD

**SMC-only extension (12):**
ZAF, IDN, TUR, RUS, EGY, PHL, ECU, PRY, URY, BOL, VNM + 1

**Expansion candidates (pending geographic coverage analysis):**
NGA, KEN, ETH, GHA — for Africa extension (requires SDI construction from scratch)

---

## 5. SIX-QUADRANT ANALYTICAL TYPOLOGY

### 5.1 The SDI × SMC map (existing — 4 quadrants)

The intersection of SDI and SMC generates the foundational typology from *Beyond Obsolescence*:

| Quadrant | SDI | SMC | Configuration | Representative Cases |
|---|---|---|---|---|
| **I** | Low | High | **Non-Hegemonic Autonomy** | China, Vietnam, South Korea (historical) |
| **II** | Low | Low | **Hegemonic Centers** | USA, Germany, Switzerland |
| **III** | High | Low | **Subordinate Periphery** | Mexico, Colombia, Central America |
| **IV** | High | High | **Contested Semi-Periphery** | Brazil, Argentina, Malaysia, Indonesia |

### 5.2 The SCR × DAI extension (new — trajectory typology)

Adding SCR and DAI transforms position into trajectory:

| SDI | SMC | SCR | DAI | Trajectory | Examples | Research Priority |
|---|---|---|---|---|---|---|
| High | High | **High** | **High** | **Active Delinking** | China 1980–2005; Vietnam post-Doi Moi (partial) | High — transformation pathway |
| High | High | **Low** | **Low** | **Captured Developmentalism** | Brazil 2015–22; Indonesia (Suharto) | High — failed transformation |
| High | Low | **High** | **Low** | **Fragile Resistance** | Bolivia 2006–19; Ecuador (Correa) | Medium — constrained agency |
| High | Low | **Low** | **Low** | **Structural Subordination** | Central America; Sub-Saharan Africa | Medium — baseline periphery |
| Low | High | **High** | **High** | **Consolidated Autonomy** | China current; South Korea 1970–85 | High — successful case |
| Low | High | **Low** | **High** | **Market Delinking** | BRICS+ resource exporters (fragile) | Low — structurally unstable |

### 5.3 Developmental transition pathways

The framework identifies three historically documented transformation pathways:

**Pathway A — Developmental State:** High SMC + increasing SCR → sustained SDI reduction. Requires disciplining domestic capital (not just foreign) and maintaining popular class coalitions in state apparatus. South Korea 1963–1987; Taiwan 1953–1985; China 1978–present.

**Pathway B — Comprador Capture:** High SMC + declining SCR → SDI persistence or increase. State instruments captured by export-oriented or financial fractions. Brazil post-2015; Argentina under IMF programs; Indonesia post-Suharto.

**Pathway C — Emancipatory Delinking:** Low initial SMC but rising SCR + DAI → slow but directionally consistent SDI reduction. Requires building state capacity simultaneously with protecting class-political orientation. Cuba; Bolivia under Morales; Vietnam (contested reading).

---

## 6. COUNTRY CASE STUDIES

### 6.1 Vietnam — Active SRO Case

**Structural position (2023):**
- SDI v2.0: ~0.75–0.85 (estimated, high dependency)
- SMC: ~0.50 (medium-high — party-state retains developmental instruments)
- SCR: unknown — central research question
- DAI: medium-low (strong trade_south, but limited alt_finance and tech_autonomy)

**Central analytical puzzle:** Vietnam sits at a structural crossroads. The Vietnamese Communist Party formally commands the SOE sector and banking system, suggesting capacity (SMC) and potentially class-political orientation (SCR). But ~70% of exports are dominated by Samsung, Intel, and LG — exactly the "dependent industrialization" pattern Masina & Cerimele (2018) identify. Three competing interpretations:

1. **Active Delinking (Q-I trajectory):** VCP is using foreign investment strategically while maintaining control over commanding heights — SOE sector, state banking, capital controls. SCR high, DAI increasing.

2. **Captured Developmentalism (Q-IV → comprador):** Rising domestic private capital (Vingroup, VinFast, Masan) is capturing the party-state, just as Gainsborough (2010) predicts. SCR declining.

3. **Fragile Platform Dependency:** Neither genuinely delinking nor fully captured — Vietnam is becoming a "dual dependent" economy: structurally reliant on Chinese inputs AND Western export markets. This is what the DAI's `manuf_south` component will empirically test.

**SCR research questions for Vietnam:**
- Are SOE assets as % of GDP increasing or declining (2010–2023)?
- Is fiscal progressivity falling as export-oriented firms receive tax incentives?
- What does the ITUC Rights Index trajectory look like? (Currently 5/5 = most repressive — key for SCR_labor)
- What is capital_flight trajectory for Vietnam post-2015?

**DAI data points for Vietnam:**
- `trade_south`: ~65–70% exports to Asia (non-OECD) — already high, but dominated by OECD-oriented supply chains
- `tech_autonomy`: ~2% resident patents — critically low, key DAI weakness
- `alt_finance`: ADB member; no NDB full membership; ASEAN+3 CMI — limited alternative architecture
- `monetary_sovereignty`: VND managed float, strong capital controls — partial sovereignty

**Key SRO-SCR-DAI linkages for Vietnam:**
The persistence of high vulnerable employment (50%+ by ILO estimates) combined with systematic repression of independent unions (ITUC 5/5) is the structural labor condition that both validates low `SCR_labor` AND confirms Marini's super-exploitation mechanism at the micro level — linking the L4 SRO data directly to both SDI (DD_adj) and SCR simultaneously.

---

### 6.2 Indonesia — Comparative Case

**Structural position:**
- SDI: ~0.55–0.65 (contested semi-periphery)
- SMC: ~0.45 (medium — Jokowi-era resource nationalism partially reversed by financialization)
- SCR: medium (functioning trade unions post-1998; but elite-captured fiscality)
- DAI: low (commodity exports to OECD; limited alternative financial architecture despite AIIB membership)

**The nickel question:** Indonesia's nickel export ban (2020) and downstream processing requirements represent the paradigmatic SCR exercise — a state deploying SMC against metropolitan capital's interests. But the DAI diagnosis is more complex: if battery export markets are primarily OECD and Chinese EVs, this is not genuine delinking but a new form of metropolitan orientation at a higher processing stage. The `manuf_south` component of DAI is the critical empirical test.

**Kvangraven's finding:** Indonesia is documented as a case of "peripheralization of industrial activities" — manufacturing GDP share rises but technological capability stagnates, GVC integration reproduces hierarchy without upgrading (Kvangraven 2021; Suwandi 2019). The SDI v2.0 should reflect this through high TD dimension despite growing MVA.

---

### 6.3 African Cases — Expansion Priority

**Nigeria (SCR-DAI pilot):**
- SCR: very low despite nominal SOE ownership — classic petro-comprador configuration
- DAI: low (oil exports to OECD); interesting trajectory with AfCFTA and NDB 2023 admission
- Research question: Tinubu-era subsidy removal + naira devaluation = textbook SCR decline event
- Data: ICTD ✅; Ndikumana-Boyce ✅; ILO partial ⚠️

**South Africa (SCR-DAI analytical showcase):**
- SCR: medium-low — ANC inherited apartheid-era mining-financial complex. BEE created comprador fraction, not developmental transformation. High COSATU density but declining fiscal progressivity + very high capital flight.
- DAI: structurally low (commodity exports to OECD) despite institutionally favorable position (NDB founder, BRICS, AfCFTA, PBOC swap)
- Key tension: institutional architecture points toward South-South (DAI institutional score: high), trade structure remains metropolitan-oriented (DAI trade_south: low). Perfect SCR × DAI tension case.
- Data: all WDI ✅; ICTD ✅; SARB excellent ✅; Ndikumana-Boyce ✅

**Ethiopia (aspirational case):**
- SCR: potentially high (EPRDF/PP developmental state experiments — textile corridors, GERD dam, conditionality resistance)
- Constrained by: Tigray conflict, external debt, post-2022 IMF pressure
- Data: limited WDI ⚠️; Ndikumana-Boyce ✅; AIIB member ✅

---

## 7. PLATFORM SPECIFICATIONS FOR DEVELOPMENT

### 7.1 Module architecture

```
DEPENDENCY LAB 3.0 — PLATFORM MODULES

├── MODULE 1: DEPENDENCY MAP (SDI × SMC)
│   ├── Interactive scatter plot, all 42 countries, animated 1996–2023
│   ├── 4-quadrant overlay with labels
│   ├── Country trajectory arrows (start → end points)
│   └── Click to expand country profile

├── MODULE 2: EXTENDED MAP (SDI × SMC × SCR × DAI)
│   ├── 4-panel country dashboard (see visualization spec below)
│   ├── Trajectory Analyzer: vector arrows showing direction of movement
│   └── Emancipatory Conjuncture Alerts (see spec below)

├── MODULE 3: INDEX EXPLORER
│   ├── Select any of 5 indices → world map choropleth
│   ├── Time slider 1996–2023
│   ├── Country comparison: select 2–5 countries → radar chart
│   └── Dimension breakdown: SDI dimensions as stacked bar

├── MODULE 4: TRAJECTORY ANALYZER
│   ├── Single country view: all 4 indices time series with shading
│   ├── Crisis periods and government change markers
│   └── Typology position over time (which quadrant trajectory)

├── MODULE 5: COUNTRY PROFILES (SRO integration)
│   ├── Structural position summary (SDI + SMC + SCR + DAI snapshot)
│   ├── SRO L1–L4 data panels
│   ├── SCR/DAI qualitative analysis section
│   └── Key research questions and literature references

├── MODULE 6: DELINKING FEASIBILITY SCANNER
│   ├── Country input → structural prerequisites checklist
│   ├── DAI entry points: which component most improvable?
│   └── Bottleneck identification across all 4 dimensions

└── MODULE 7: BARAN RATIO ANALYSIS
    ├── Existing analysis: actual vs. potential surplus
    ├── Country rankings, temporal evolution, crisis dynamics
    └── Integration with SDI dimensions (validation)
```

### 7.2 4-Panel Country Dashboard (Module 2 specification)

```
┌────────────────────────────┬────────────────────────────┐
│  PANEL A: SDI × SMC        │  PANEL B: SCR × DAI        │
│  Structural position       │  Class direction           │
│  scatter (all countries)   │  scatter (all countries)   │
│  ● = this country          │  ● = this country          │
│  Arrow: 1996 → 2023        │  Arrow: 1996 → 2023        │
│  4 quadrant background     │  4 quadrant background     │
├────────────────────────────┴────────────────────────────┤
│  PANEL C: TIME SERIES (1996–2023)                        │
│  Line chart: SDI (red) + SMC (green) + SCR (blue)        │
│             + DAI (orange)                               │
│  Shaded bands: IMF programs / crises / elections         │
│  Vertical markers: key political economy events          │
├─────────────────────────────────────────────────────────┤
│  PANEL D: DIMENSION BREAKDOWN                            │
│  Radar chart: 6 SDI dimensions (CD/FD/PD/TD/ND/DD)     │
│  + 6 SMC components side by side                        │
│  Year selector slider                                    │
└─────────────────────────────────────────────────────────┘
```

### 7.3 Emancipatory Conjuncture Alert System

Flags countries experiencing significant discontinuities:

```javascript
// Alert thresholds
const alerts = {
  SCR_positive: { threshold: 0.10, window: 3, label: "Emerging developmental reorientation" },
  SCR_negative: { threshold: -0.10, window: 3, label: "Comprador recapture detected" },
  DAI_advance:  { threshold: 0.08, window: 5, label: "Delinking advance" },
  DAI_retreat:  { threshold: -0.08, window: 5, label: "Metropolitan reorientation" },
  SDI_spike:    { threshold: 0.15, window: 2, label: "Dependency crisis event" }
}

// For each alert triggered:
// - Show country, index, year range, magnitude
// - Cross-reference with: IMF program onset, capital flight surge, union density collapse (negative)
// - Or: SOE expansion, fiscal reform, South-South agreement (positive)
```

### 7.4 Delinking Feasibility Scanner

```
INPUT: country ISO3 + year

OUTPUT:
1. STRUCTURAL PREREQUISITES
   ✅/⚠️/❌  SDI below 0.7 (delinking from extreme dependency position)
   ✅/⚠️/❌  SMC above 0.3 (minimum institutional capacity)
   ✅/⚠️/❌  SCR above 0.3 (minimum class-political orientation)
   
2. DAI ENTRY POINTS (ranked by feasibility)
   Trade: trade_south currently [X]% — improving? Y/N
   Finance: alt_finance score [X] — which institutions available to join?
   Technology: resident patent share [X]% — R&D investment trajectory?
   
3. BINDING CONSTRAINT IDENTIFICATION
   "Primary bottleneck: [SCR] — state capacity exists but 
    is oriented toward comprador interests (capital flight 
    trend: increasing)"
```

### 7.5 Technical stack requirements

```
Data:
  - Master: MACRODATABASE_V9_OFFICIAL.csv (already exists)
  - R scripts for SDI/SMC/SCR/DAI calculation (exist for SDI/SMC)
  - JSON files for country profiles (to be created)
  
Frontend:
  - Interactive visualizations: D3.js or Plotly
  - Maps: Leaflet.js or Mapbox
  - Time series: Recharts or Observable Plot
  
Key data transformations needed:
  - SDI v1.5 vs v2.0 comparison panel (pending)
  - SCR panel construction (pending)
  - DAI panel construction (pending)
  - Country event markers (IMF programs, elections, crises) — manual coding
```

---

## 8. PENDING TASKS & SPRINT PLAN

### Current sprint (March 25–31, 2026)

| Priority | Task | Hours | Output File |
|---|---|---|---|
| **P1** | Generate SDI v2.0 visualizations: world maps, time series, scatter plots (CH×FD, ESR×DD, SMC×SDI) | 4–5 | PNG/PDF figures |
| **P2** | SDI v1.5 vs v2.0 comparative analysis: scatter plots, ranking shifts | 2–3 | Comparative report + figures |
| **P3** | Compile SCR capital_retention: expand N-B method to all 30 SDI countries | 3–4 | `capital_flight_expanded.csv` |
| **P4** | Download IMF FAS public banking data for 42 countries | 1 | `public_banking_panel.csv` |
| **P5** | Download ICTD GRPD fiscal progressivity for 42 countries | 1 | `fiscal_progressivity_panel.csv` |
| **P6** | Download ILO union density + ITUC Rights Index for 42 countries | 1 | `labor_power_panel.csv` |
| **P7** | Build DAI v0.1: WITS trade_south + WDI patents + manual alt_finance | 4–5 | `DAI_v01_panel.csv` |
| **P8** | Test DAI v0.1 correlation with SDI v2.0 | 1 | Validation scatter + cor.test output |
| **P9** | Vietnam SRO: resolve 2 remaining gaps (UNDP schooling + ILO informality) | 2 | `VNM_L3L4_complete.csv` |
| **P10** | Vietnam SRO: qualitative SCR analysis (SOE trajectory, VCP-capital relations) | 3 | `VNM_SCR_qualitative.md` |
| **P11** | Indonesia SRO: nickel nationalism as SCR/DAI case study | 2 | `IDN_SCR_DAI_case.md` |
| **P12** | Africa expansion plan: NGR + ZAF data audit | 2 | `Africa_expansion_plan.md` |

### Next sprint (April 2026)

- Construct SCR v0.1 from available components (P3–P6 outputs)
- Build SCR × DAI interactive scatter module (platform)
- Trajectory Analyzer module (platform)
- Integrate SCR + DAI into MACRODATABASE V10
- Draft methodology paper for SCR + DAI (target: journal submission Q3 2026)

### Medium-term (Q2–Q3 2026)

- Geographic expansion: Nigeria + South Africa full data construction
- Ethiopia SRO (limited data, focus on L1–L2)
- ECO-dependency dimension (7th dimension, posponed from v2.0)
- Panel regression: determinants of SDI (RRPE paper Section 4.4)

---

## 9. BIBLIOGRAPHY

### Foundational: Dependency Theory

- Amin, S. (1974). *Accumulation on a world scale*. Monthly Review Press.
- Amin, S. (1976). *Unequal development*. Monthly Review Press.
- Amin, S. (1990). *Delinking: Towards a polycentric world*. Zed Books.
- Amin, S. (2010). *The law of worldwide value* (2nd ed.). Monthly Review Press.
- Amin, S. (2013). *The implosion of contemporary capitalism*. Monthly Review Press.
- Baran, P. A. (1957). *The political economy of growth*. Monthly Review Press.
- Bambirra, V. (1972). *El capitalismo dependiente latinoamericano*. Siglo XXI.
- Dos Santos, T. (1970). The structure of dependence. *American Economic Review*, *60*(2), 231–236.
- Emmanuel, A. (1972). *Unequal exchange*. Monthly Review Press.
- Furtado, C. (1964). *Development and underdevelopment*. University of California Press.
- Marini, R. M. (1973). *Dialéctica de la dependencia*. Ediciones Era.
- Marini, R. M. (2022). *The dialectics of dependency* (A. Latimer, Trans.). Monthly Review Press.
- Prebisch, R. (1950). *The economic development of Latin America and its principal problems*. ECLAC.

### Contemporary Renewal

- Artner, A., & Yin, Z. (2023). Towards a non-hegemonic world order. *Third World Quarterly*, *44*(10), 2193–2207. https://doi.org/10.1080/01436597.2023.2251422
- Kvangraven, I. H. (2021). Beyond the stereotype: Restating the relevance of the dependency research programme. *Development and Change*, *52*(1), 76–112. https://doi.org/10.1111/dech.12593
- López, E. (2026). Beyond obsolescence: Dependency analysis as cornerstone of Global South political economy in the multipolar era. *Review of International Political Economy*. [accepted]
- Macheda, F., & Nadalini, R. (2021). Samir Amin in Beijing: Delving into China's delinking policy. *Review of African Political Economy*, *48*(167), 119–141. https://doi.org/10.1080/03056244.2020.1837094
- Martins, C. E. (2021). The longue durée of the Marxist theory of dependency. *Latin American Perspectives*, *48*(1), 15–34.
- Prashad, V. (2007). *The darker nations: A people's history of the Third World*. The New Press.
- Prashad, V. (2012). *The poorer nations: A possible history of the Global South*. Verso.

### Subordinate Financialization

- Alami, I., Alves, C., Bonizzi, B., Kaltenbrunner, A., Koddenbrock, K., Kvangraven, I., & Powell, J. (2023). International financial subordination: A critical research agenda. *Review of International Political Economy*, *30*(4), 1360–1386. https://doi.org/10.1080/09692290.2022.2098359
- Becker, J., Jäger, J., Leubolt, B., & Weissenbacher, R. (2010). Peripheral financialization and vulnerability to crisis. *Competition & Change*, *14*(3–4), 225–247.
- Bonizzi, B., Kaltenbrunner, A., & Powell, J. (2019). *Subordinate financialization in emerging capitalist economies* (GPERC WP No. 23044). University of Greenwich.
- Bortz, P. G., & Kaltenbrunner, A. (2018). The international dimension of financialization in developing and emerging economies. *Development and Change*, *49*(2), 375–393.

### Global Value Chains & Super-Exploitation

- Dallas, M. P., Ponte, S., & Sturgeon, T. J. (2019). Power in global value chains. *Review of International Political Economy*, *26*(4), 666–694.
- Higginbottom, A. (2023). Superexploitation and the imperialist drive of capitalism. *Monthly Review*, *74*(11), 29–53.
- Kasahara, S. (2004). *The flying geese paradigm: A critical study* (UNCTAD DP No. 169). UNCTAD.
- Suwandi, I. (2019). *Value chains: The new economic imperialism*. Monthly Review Press.
- Smith, J. (2016). *Imperialism in the twenty-first century*. Monthly Review Press.

### Developmental State & State Theory

- Amsden, A. H. (1989). *Asia's next giant*. Oxford University Press.
- Alami, I., & Dixon, A. D. (2021). Uneven and combined state capitalism. *EPA: Economy and Space*, *55*(1), 72–99.
- Block, F. (1987). *Revising state theory*. Temple University Press.
- Evans, P. (1979). *Dependent development*. Princeton University Press.
- Evans, P. (1995). *Embedded autonomy*. Princeton University Press.
- Jessop, B. (2007). *State power: A strategic-relational approach*. Polity Press.
- Jessop, B. (2016). *The state: Past, present, future*. Polity Press.
- Johnson, C. (1982). *MITI and the Japanese miracle*. Stanford University Press.
- Poulantzas, N. (1978). *State, power, socialism*. New Left Books.
- Wade, R. (1990). *Governing the market*. Princeton University Press.
- Wong, J. (2004). The adaptive developmental state in East Asia. *Journal of East Asian Studies*, *4*(3), 345–362.

### Capital Flight & Class Analysis

- Ndikumana, L., & Boyce, J. (2011). *Africa's odious debts*. Zed Books.
- Ndikumana, L., & Boyce, J. (2018). *Capital flight from Africa: Updated methodology and new estimates* (PERI WP No. 469). University of Massachusetts Amherst.

### Vietnam & Southeast Asia

- Beeson, M., & Pham, H. H. (2012). Developmentalism with Vietnamese characteristics. *Journal of Contemporary Asia*, *42*(4), 539–559.
- Beresford, M. (2008). Doi Moi in review. *Journal of Contemporary Asia*, *38*(2), 221–243.
- Fforde, A., & de Vylder, S. (1996). *From plan to market: The economic transition in Vietnam*. Westview Press.
- Gainsborough, M. (2010). *Vietnam: Rethinking the state*. Zed Books.
- Masina, P. P. (2006). *Vietnam's development strategies*. Routledge.
- Masina, P. P., & Cerimele, M. (2018). Patterns of industrialisation and the state of industrial labour in post-WTO-accession Vietnam. *European Journal of East Asian Studies*, *17*(2), 289–323.
- Naseemullah, A. (2022). Dependent development in the twenty-first century. *Third World Quarterly*, *43*(9), 2225–2243.
- Sheldon, P., & Kwon, S.-H. (2023). Samsung in Vietnam. *The Economic and Labour Relations Review*, *34*(1), 66–85.
- Sperber, N. (2023). Partido y Estado en China. *New Left Review*, *142*.
- Weber, I. M., & Qi, H. (2022). *The state-constituted market economy: A conceptual framework for China's state-market relations* [Preprint].

### African Political Economy

- Ndlovu-Gatsheni, S. J. (2023). Beyond the coloniser's model of the world. *Third World Quarterly*, *44*(10), 2246–2262.
- Rodney, W. (1972). *How Europe underdeveloped Africa*. Bogle-L'Ouverture.

### Data Sources (with URLs)

| Dataset | Use | URL |
|---|---|---|
| MACRODATABASE V9 | Master data file | `data/processed/MACRODATABASE_V9/` |
| ICTD GRPD | Fiscal progressivity (SCR) | https://www.ictd.ac/dataset/grd/ |
| IMF Financial Access Survey | Public banking (SCR) | https://data.imf.org/?sk=E5DCAB7E |
| ILO ILOSTAT | Union density (SCR) | https://ilostat.ilo.org/topics/trade-unions/ |
| ITUC Global Rights Index | Labor rights (SCR) | https://www.ituc-csi.org/ituc-global-rights-index |
| PERI/UMass (Ndikumana-Boyce) | Capital flight (SCR) | https://www.peri.umass.edu/ |
| WITS Bilateral Trade | Trade South (DAI) | https://wits.worldbank.org/ |
| WIPO IP Statistics | Patent autonomy (DAI) | https://www.wipo.int/ipstats/ |
| IMF COFER | Reserve composition (DAI) | https://data.imf.org/?sk=E6A5F467 |
| Chinn-Ito KAOPEN | Capital controls (SMC) | http://web.pdx.edu/~ito/ |
| IRR Exchange Rate | Monetary regime (SMC/DAI) | http://www.carmenreinhart.com/data/ |
| Garriga CBI | Central bank independence (SMC) | Harvard Dataverse |
| BIS Locational Statistics | FC debt (CH) | https://www.bis.org/statistics/bankstats.htm |
| UNDP HDR | Mean years schooling (SRO) | https://hdr.undp.org/data-center/ |
| ILO ILOSTAT (informality) | Informal employment (SRO) | https://ilostat.ilo.org/data/ |
| World Bank WDI | Multiple (SDI/SRO) | https://data.worldbank.org/ |
| OECD TiVA | GVC participation (TD/ND) | https://www.oecd.org/sti/ind/measuringtradeinvalue-addedanoecd-wtojointinitiative.htm |

---

*Document prepared: March 2026*  
*Dependency Lab 3.0 · IdIHCS-CONICET / UNLP · Tricontinental Institute*  
*For internal use — not for external distribution in current form*  
*Next review: after DAI v0.1 and SCR v0.1 validation (expected April 2026)*
