# SDI v1.5 - DATA SOURCES

**Version:** 1.5
**Date:** March 5, 2026

---

## PRIMARY DATA SOURCES

### 1. OECD TiVA Database (Trade in Value Added)
**URL:** https://www.oecd.org/sti/ind/measuring-trade-in-value-added.htm

**Variables used:**
- **VALU by sector:** Value added by technology level
  - VALU_High.Tech
  - VALU_Medium.High.Tech
  - VALU_Medium.Low.Tech
  - VALU_Low.Tech
  - VALU_Primary
- **VAX_IN:** Domestic value added in exports
- **DFD_FVA:** Foreign value added in domestic final demand
- **GVC indices:** Backward and forward participation

**Coverage:**
- 64 countries + ROW aggregate
- 1995-2020 (some countries start later)
- Annual frequency

**Notes:**
- Some missing values completed using interpolation
- Korea data adjusted for 2015-2023 period
- Malaysia included with special treatment

---

### 2. World Bank World Development Indicators (WDI)
**URL:** https://databank.worldbank.org/source/world-development-indicators

**Variables used:**

#### Financial Variables
- **Debt liabilities:** External debt (% GDP)
- **Total assets:** External position assets
- **Total liabilities:** External position liabilities
- **Exchange rate:** Local currency per USD

#### Labor Variables
- **Wages:** Compensation of employees
- **Employment:** Total employment
- **Labor force:** Labor force total

#### Production Variables
- **GDP:** Gross Domestic Product (current USD)
- **Gross Fixed Capital Formation:** Investment

#### Trade Variables
- **Exports:** Goods and services (% GDP)
- **Imports:** Goods and services (% GDP)

**Coverage:**
- 217 economies
- 1960-2023
- Annual frequency

---

### 3. BACI International Trade Database (CEPII)
**URL:** http://www.cepii.fr/CEPII/en/bdd_modele/bdd_modele_item.asp?id=37

**Variables used:**
- Bilateral trade flows (exporter → importer)
- Product codes (HS92 classification)
- Trade values in USD

**Classification:**
- **Primary goods:** HS codes 01-27
- **High-tech goods:** Custom classification based on OECD

**Coverage:**
- 200+ countries
- 5000+ products
- 1995-2023
- Annual frequency

**Network metrics calculated:**
- Degree (number of trading partners)
- Betweenness centrality
- Trade concentration indices

---

## DERIVED VARIABLES

### Commercial Dependency (CD) Components

#### Share_Prim
```
Share_Prim = Primary_exports / Total_exports
```
**Source:** BACI trade data

#### Share_High
```
Share_High = High_tech_exports / Total_exports
```
**Source:** BACI trade data

#### Capital_Imports
```
Capital_Imports = Capital_goods_imports / Total_imports
```
**Source:** BACI trade data + HS classification

---

### Financial Dependency (FD) Components

#### Debt_ratio
```
Debt_ratio = External_debt_liabilities / GDP
```
**Source:** World Bank WDI

#### Capital_Flight
```
Capital_Flight = (Total_Liabilities - Total_Assets) / GDP
```
**Source:** World Bank WDI (External position)

#### XR_Volatility
```
XR_Volatility = rolling_sd_5y(Exchange_rate) / mean(Exchange_rate)
```
**Source:** World Bank WDI
**Note:** Requires 5-year window → NA for 1996-1998

---

### Productive Dependency (PD) Components

#### ULC (Unit Labor Costs)
```
ULC = Total_wages / Value_added
```
**Sources:**
- Wages: World Bank WDI
- Value added: OECD TiVA

#### PROD (Labor Productivity)
```
PROD = Value_added / Employment
```
**Sources:**
- Value added: OECD TiVA
- Employment: World Bank WDI

#### GFK_ratio
```
GFK_ratio = Gross_Fixed_Capital_Formation / GDP
```
**Source:** World Bank WDI

#### VAX_IN_ratio_Y
```
VAX_IN_ratio_Y = VAX_IN / GDP
```
**Sources:**
- VAX_IN: OECD TiVA
- GDP: World Bank WDI

#### DFD_FVA_ratio_Y
```
DFD_FVA_ratio_Y = DFD_FVA / GDP
```
**Sources:**
- DFD_FVA: OECD TiVA
- GDP: World Bank WDI

---

### Technological Dependency (TD) Components

#### VALU_tech_extended / VALU_total
```
VALU_tech_extended = VALU_High.Tech + VALU_Medium.High.Tech
VALU_total = sum(VALU_all_sectors)

ratio = VALU_tech_extended / VALU_total
```
**Source:** OECD TiVA

#### Share_High
(Same as CD component)

#### GVC_Backward
```
GVC_Backward = Foreign_VA_in_exports / Gross_exports
```
**Source:** OECD TiVA

---

### Network Dependency (ND) Components

#### degree_asymmetry
```
degree_asymmetry = |in_degree - out_degree| / (in_degree + out_degree)
```
Where:
- in_degree = number of import partners
- out_degree = number of export partners

**Source:** BACI trade network

#### betweenness
Network centrality measure:
```
betweenness = sum of shortest paths passing through node / total paths
```
**Source:** BACI trade network

---

### Distributive Dependency (DD) Components

#### Debt_ratio
(Same as FD component)

#### surplus_extraction
```
surplus_extraction = Net_foreign_income_payments / GDP
```
**Source:** World Bank WDI

---

## DATA PROCESSING

### 1. Data Cleaning

**Missing values:**
- OECD TiVA: Linear interpolation for gaps < 3 years
- World Bank: Carry forward for 1-year gaps
- BACI: No interpolation (use only available years)

**Outliers:**
- Winsorization at 1st and 99th percentiles for extreme values
- Manual inspection of 2020-2021 (COVID impact)

### 2. Data Integration

**Master database:** `MACRODATABASE_V8_OFFICIAL.csv`

**Structure:**
```
pais, year, [60+ variables including raw and normalized]
```

**Integration steps:**
1. Load OECD TiVA → base structure
2. Merge World Bank WDI (by country-year)
3. Add BACI trade metrics (by country-year)
4. Calculate derived variables
5. Normalize all components
6. Calculate dimensions (CD, FD, PD, TD, ND, DD)

### 3. Quality Checks

**Completeness:**
- 31 countries with complete data (all 6 dimensions)
- 856 observations total
- 1996-2023 period (28 years for most countries)

**Validation:**
- Cross-check with original sources
- Compare with previous versions (v1.0-v1.4)
- Economic intuition tests (rankings make sense)

---

## SPECIAL CASES

### Korea (Republic of Korea)
- Data extended 2015-2023 using World Bank + national sources
- VALU estimates based on growth rates

### Malaysia
- FD for 1996-1998: Average of comp1 and comp2 (no XR_Volatility)
- Complete data from 1999 onwards

### China
- VALU data quality issues 2021-2023
- Cross-validated with multiple sources

### COVID Period (2020-2021)
- Kept original data (no smoothing)
- Some outliers expected (supply chain disruptions)

---

## DATA AVAILABILITY

### Countries Included (31)

**Latin America (6):**
Argentina, Brazil, Chile, Colombia, Mexico, Peru

**Asia (6):**
China, India, Japan, Malaysia, Republic of Korea, Thailand

**Europe (14):**
Austria, Belgium, Denmark, Finland, France, Germany, Ireland, Italy, Netherlands, Norway, Spain, Sweden, Switzerland, United Kingdom

**Oceania (2):**
Australia, New Zealand

**North America (2):**
Canada, United States

**Central America (1):**
Costa Rica

### Time Coverage

- **Full period (1996-2023):** 30 countries
- **Belgium:** 1999-2023 (25 years)
- **Costa Rica:** 1996-2014 (19 years)

---

## UPDATES AND REVISIONS

### Version History

**V1-V7:** Historical databases (archived)

**V8 (March 2026 - CURRENT):**
- CD formula corrected (critical fix)
- FD with 3 components
- TD new formula
- PD reorganized (removed WS)
- 31 countries (Malaysia added)

---

## REFERENCES

### Official Sources
- OECD (2023). Trade in Value Added (TiVA) Database
- World Bank (2024). World Development Indicators
- CEPII (2024). BACI International Trade Database

### Methodological References
- López, E. (2025). SDI v1.5 Methodology
- OECD (2021). Measuring Trade in Value Added Methodology
- Baldwin & López-Gonzalez (2015). Supply-chain Trade: A Portrait of Global Patterns

---

**Last Updated:** March 5, 2026
**Version:** 1.5
