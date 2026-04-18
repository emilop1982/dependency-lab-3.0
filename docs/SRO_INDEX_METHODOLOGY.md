# SRO Index Methodology

## Overview
The **Social Reproduction Outcomes (SRO)** is a multidimensional index that evaluates **quality of life and human development** across structural conditions in Vietnam, Indonesia, and Malaysia.

## Purpose
The SRO measures the **quality of life of inhabitants** in terms of:
- **Material well-being** (health, food, water)
- **Transformative capacity** (infrastructure, energy, digital access)
- **Human capital** (education, innovation)
- **Social cohesion** (inequality, labor conditions)

These dimensions capture **structural conditions for human flourishing** beyond simple economic metrics.

---

## Calculation Method

### 1. Min-Max Normalization (Component Level)
**IMPORTANT**: Normalization is applied at the **indicator level**, not at the dimension level.

Each **individual indicator** within a dimension is normalized using:

```
normalized_indicator = (value - min) / (max - min)
```

Where:
- `min` = minimum value **for that specific indicator** across all countries and years
- `max` = maximum value **for that specific indicator** across all countries and years
- Range: [0, 1] where 0 = worst performance, 1 = best performance

**Example**:
- Indicator: Life Expectancy
  - Vietnam 2023: 74.6 years
  - Min (all countries/years): 55 years
  - Max (all countries/years): 80 years
  - Normalized: (74.6 - 55) / (80 - 55) = **0.784**

### 2. Dimension Indices
After normalizing **each indicator individually**, the dimension index is calculated as:

```
dimension_index = mean(normalized_indicators within that dimension)
```

**Example for L1 (Material Foundations)**:
- L1 has 128 indicators (health, food, water)
- Each indicator is normalized individually [0-1]
- L1_index = average of all 128 normalized indicators

### 3. Composite SRO Index

```
SRO_composite = (L1 + L2 + L3 + L4) / 4
```

**Note**: The SRO uses **4 core dimensions** to evaluate structural quality of life.

---

## Dimensions & Key Variables

### D1 - Material Foundations (128 indicators)
**Purpose**: Physical well-being and basic needs satisfaction

#### Food Sovereignty
| Code | Variable | Unit | Interpretation |
|------|----------|------|----------------|
| SL.AGR.EMPL.ZS | Agricultural Employment | % of total employment | ↓ Declining = structural transformation |
| AG.PRD.CREL.MT | Cereal Production | metric tons | ↑ Higher = food production capacity |
| AG.YLD.CREL.KG | Cereal Yield | kg/hectare | ↑ Higher = agricultural productivity |
| SN.ITK.DEFC.ZS | Undernourishment | % of population | ↓ Lower = better food security |
| TX.VAL.FOOD.ZS.UN | Food Exports | % of merchandise exports | Context-dependent |
| TM.VAL.FOOD.ZS.UN | Food Imports | % of merchandise imports | ↓ Lower = less food dependency |

#### Health
| Code | Variable | Unit | Interpretation |
|------|----------|------|----------------|
| SP.DYN.LE00.IN | Life Expectancy | years | ↑ Higher = better health outcomes |
| SH.DYN.MORT | Under-5 Mortality | per 1000 live births | ↓ Lower = better child health |
| SH.STA.MMRT | Maternal Mortality | per 100000 live births | ↓ Lower = better maternal care |
| SH.MED.BEDS.ZS | Hospital Beds | per 1000 people | ↑ Higher = healthcare capacity |
| SH.XPD.CHEX.GD.ZS | Health Expenditure | % of GDP | ↑ Higher = healthcare investment |

#### Water & Sanitation
| Code | Variable | Unit | Interpretation |
|------|----------|------|----------------|
| SH.H2O.SMDW.ZS | Safe Drinking Water | % of population | ↑ Higher = better water access |
| SH.STA.SMSS.ZS | Safe Sanitation | % of population | ↑ Higher = better sanitation |
| SH.H2O.BASW.ZS | Basic Water Access | % of population | ↑ Higher = broader access |
| SH.STA.BASS.ZS | Basic Sanitation | % of population | ↑ Higher = broader access |

---

### D2 - Transformation Capacity (73 indicators)
**Purpose**: Infrastructure enabling social and economic transformation

#### Digital Infrastructure
| Code | Variable | Unit | Interpretation |
|------|----------|------|----------------|
| IT.NET.USER.ZS | Internet Users | % of population | ↑ Higher = digital connectivity |
| IT.NET.BBND.P2 | Fixed Broadband | per 100 people | ↑ Higher = advanced internet |
| IT.CEL.SETS.P2 | Mobile Subscriptions | per 100 people | ↑ Higher = mobile connectivity |

#### Energy
| Code | Variable | Unit | Interpretation |
|------|----------|------|----------------|
| EG.ELC.ACCS.ZS | Electricity Access | % of population | ↑ Higher = energy infrastructure |
| EG.USE.ELEC.KH.PC | Power Consumption | kWh per capita | ↑ Higher = energy intensity |
| EG.FEC.RNEW.ZS | Renewable Energy | % of total | ↑ Higher = sustainable transition |
| EN.ATM.CO2E.PC | CO2 Emissions | tons per capita | ↓ Lower = environmental benefit |

#### Transport & Logistics
| Code | Variable | Unit | Interpretation |
|------|----------|------|----------------|
| IS.AIR.PSGR | Air Passengers | number | ↑ Higher = transport utilization |
| IS.RRS.TOTL.KM | Rail Lines | route-km | ↑ Higher = rail infrastructure |
| IS.ROD.PAVE.ZS | Paved Roads | % of total roads | ↑ Higher = road quality |
| NE.GDI.FTOT.ZS | Transport Investment | % of GDP | ↑ Higher = infrastructure spending |

---

### D3 - Human Capital (76 indicators)
**Purpose**: Knowledge, skills, and human development potential

#### Demographics
| Code | Variable | Unit | Interpretation |
|------|----------|------|----------------|
| SP.POP.TOTL | Total Population | persons | Context-dependent |
| SP.POP.GROW | Population Growth | % annual | Context-dependent |
| SP.POP.DPND | Dependency Ratio | ratio | ↓ Lower = demographic dividend |
| SP.DYN.TFRT.IN | Fertility Rate | births/woman | Declining = demographic transition |
| SP.URB.TOTL.IN.ZS | Urban Population | % of total | ↑ Higher = urbanization |

#### Education
| Code | Variable | Unit | Interpretation |
|------|----------|------|----------------|
| SE.SEC.ENRR | Secondary Enrollment | % gross | ↑ Higher = education access |
| SE.TER.ENRR | Tertiary Enrollment | % gross | ↑ Higher = higher education |
| SE.XPD.TOTL.GD.ZS | Education Spending | % of GDP | ↑ Higher = education investment |
| HD.HCI.OVRL | Human Capital Index | 0-1 | ↑ Higher = human development |

#### Innovation
| Code | Variable | Unit | Interpretation |
|------|----------|------|----------------|
| GB.XPD.RSDV.GD.ZS | R&D Expenditure | % of GDP | ↑ Higher = innovation investment |
| SP.POP.SCIE.RD.P6 | Researchers | per million | ↑ Higher = research capacity |
| IP.PAT.RESD | Patent Applications | number | ↑ Higher = domestic innovation |
| TX.VAL.TECH.MF.ZS | High-Tech Exports | % of mfg exports | ↑ Higher = tech sophistication |

---

### D4 - Social Cohesion & Sustainability (52 indicators)
**Purpose**: Social integration, distributive justice, and long-term sustainability

#### Inequality
| Code | Variable | Unit | Interpretation |
|------|----------|------|----------------|
| SI.POV.GINI | Gini Index | 0-100 | ↓ Lower = more equality |
| SI.POV.DDAY | Poverty $2.15/day | % of population | ↓ Lower = less poverty |
| SI.DST.FRST.20 | Income Share Low 20% | % of total | ↑ Higher = more equal |
| SI.DST.10TH.10 | Income Share High 10% | % of total | ↓ Lower = more equal |

#### Labor Market
| Code | Variable | Unit | Interpretation |
|------|----------|------|----------------|
| SL.EMP.VULN.ZS | Vulnerable Employment | % of total | ↓ Lower = better job quality |
| SL.UEM.TOTL.ZS | Unemployment Rate | % of labor force | ↓ Lower = better labor market |
| SL.UEM.1524.ZS | Youth Unemployment | % ages 15-24 | ↓ Lower = youth employment |
| SL.TLF.CACT.ZS | Labor Participation | % ages 15+ | Context-dependent |

#### Urbanization
| Code | Variable | Unit | Interpretation |
|------|----------|------|----------------|
| SP.URB.TOTL | Urban Population | persons | ↑ Higher = urbanization extent |
| SP.URB.GROW | Urban Growth | % annual | High = rapid urbanization |
| EN.POP.SLUM.UR.ZS | Slum Population | % of urban | ↓ Lower = better living conditions |
| EN.URB.LCTY.UR.ZS | Largest City Share | % of urban | High = urban primacy |

#### Supplementary: Environment, Gender, Migration
| Code | Variable | Unit | Interpretation |
|------|----------|------|----------------|
| EN.GHG.CO2.PC.CE.AR5 | CO2 Emissions | tons per capita | ↓ Lower = climate benefit |
| AG.LND.FRST.ZS | Forest Area | % of land | ↑ Higher = preservation |
| SL.TLF.CACT.FE.ZS | Female Labor Participation | % female 15+ | ↑ Higher = gender equality |
| SG.GEN.PARL.ZS | Women in Parliament | % of seats | ↑ Higher = political equality |
| BX.TRF.PWKR.DT.GD.ZS | Remittances | % of GDP | Context-dependent |

**Total**: 329 indicators across 4 dimensions

**Full Variable Dictionary**: `data/processed/SRO/SRO_VARIABLES_DICTIONARY.csv`

## Data Sources
- World Bank World Development Indicators
- FAO Food Balance Sheets
- OECD Statistics
- National Statistical Offices

## Limitations
- Min-max normalization is sensitive to outliers
- Equal weighting assumes all dimensions are equally important
- Reference range limited to 3 countries (may not reflect global extremes)

## Generated: 2026-03-31

