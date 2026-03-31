# DEPENDENCY LAB 3.0 - PLAN MAESTRO COMPLETO
## Basado en Master Technical & Research Document (Marzo 2026)

**Fecha:** 25-26 de marzo de 2026
**Versión:** Post-corrección SMC (5 componentes)
**Propósito:** Plan ejecutable completo para completar los 5 índices + 7 módulos de plataforma

---

## 📊 ESTADO ACTUAL DEL PROYECTO

### ✅ COMPLETADO (Actualizado 25/03/2026)

#### 1. SDI v2.0 - Structural Dependency Index ✅ 100%
- **Cobertura:** 30 países, 1996-2023, 828 observaciones completas
- **PC1 varianza:** 49.97%
- **Dimensiones (6):** CD, FD_adj, PD, TD, ND, DD_adj
- **Moduladores:** CH (Currency Hierarchy), ESR_v2
- **Archivos:**
  - `data/processed/SDI_v2.0_PANEL.csv`
  - `data/processed/SDI_v2.0_RANKING_2023.csv`
  - `data/processed/CH.csv`
  - `data/processed/ESR_v2_panel.csv`
  - `data/processed/FD_adjusted_panel.csv`
  - `data/processed/DD_adjusted_panel.csv`

**Top 5 más dependientes (2023):**
1. Thailand: 0.867
2. Mexico: 0.831
3. Colombia: 0.762
4. Peru: 0.700
5. Malaysia: 0.693

**Top 5 menos dependientes (2023):**
30. USA: 0.086
29. China: 0.149
28. Germany: 0.155
27. Norway: 0.223
26. South Korea: 0.252

#### 2. SMC - State Mediating Capacity ✅ 100% (ACTUALIZADO HOY)
- **Cobertura:** 42 países, 1996-2023, 92.9% coverage
- **Componentes:** ⚠️ **CAMBIO CRÍTICO: 6 → 5 componentes**

**ANTES (Master Document):**
```
6 componentes:
1. SMC_mva (Manufacturing VA)
2. SMC_gfcf_public (Public investment)
3. SMC_kaopen (Capital controls)
4. SMC_cbi (CB independence)
5. SMC_fdi_regulation (FDI regulation)
6. SMC_monetary_sov (Monetary sovereignty)
```

**AHORA (25/03/2026):**
```
5 componentes:
1. SMC_mva (Manufacturing VA)
2. SMC_gfcf_public (Public investment)
3. SMC_kaopen (Capital controls)
4. SMC_cbi (CB independence)
5. SMC_fdi_regulation (FDI regulation)
❌ SMC_monetary_sov - ELIMINADO (problema conceptual)
```

**Razón del cambio:** `monetary_sov` confundía tipo de régimen cambiario con capacidad monetaria real. Eliminarlo MEJORÓ la varianza explicada de PC1: 42.6% (vs 37.9% anterior).

**Nuevos rankings (2023):**
1. **China: 0.715** (fue 2do, ahora 1ero)
2. **Thailand: 0.554**
3. **India: 0.531**

**Bottom:** Netherlands (0.071), Luxembourg (0.083), Ireland (0.108)

**Archivo:** `data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv` (integrado)

⚠️ **NOTA CRÍTICA:** El Master Document asume 6 componentes SMC. Actualizar toda la documentación y módulos de plataforma para reflejar 5 componentes.

#### 3. CH - Currency Hierarchy ✅ 100%
- **Componentes (4):** fc_debt_inverted, sdr_weight, swap_access, fx_reserves_share
- **Función:** Modula FD → FD_adj
- **Formula:** `FD_adj = FD × (1 + 0.5 × (1 - CH))`

#### 4. ESR v2 - Expanded Social Reproduction ✅ 100%
- **Componentes (5):** life_expectancy, education_exp, flfp, mmr (inverted), food_sovereignty
- **Función:** Modula DD → DD_adj
- **Formula:** `DD_adj = DD × (1 + 0.5 × (1 - ESR_v2))`
- **Innovación:** Usa outcome (life expectancy) en vez de input (health expenditure)

#### 5. MACRODATABASE V9 ✅ 100%
- **Observaciones:** 2,975 (country-year pairs)
- **Variables:** 183 (160 de V8 + 23 nuevas)
- **Países:** 42
- **Período:** 1995-2023

---

### 🔲 PENDIENTE DE CONSTRUCCIÓN

#### 6. SCR - State-Capital Relations Index 🔲 EN DISEÑO
**Status:** No iniciado - construcción sprint actual (P3-P6)

**Definición conceptual:**
> Mide el grado en que el estado opera con **autonomía relativa del capital dominante** (especialmente financiero y comprador) y despliega su capacidad institucional en servicio de un proyecto de acumulación nacional.

**Distinción crítica de SMC:**
- **SMC:** ¿Tiene el estado capacidad?
- **SCR:** ¿En interés de quién usa esa capacidad?

**Componentes (5):**
```
SCR = f(
  SCR_soe,              -- SOE share in commanding heights
  SCR_public_banking,   -- Public bank assets / total banking
  SCR_fiscal,           -- Tax revenue from capital / total tax
  SCR_labor,            -- Union density × (1 - ITUC Rights/5)
  SCR_retention         -- 1 - (capital_flight / GDP)
)
```

**Fuentes de datos:**
| Variable | Source | URL | Dificultad |
|---|---|---|---|
| `SCR_public_bank` | IMF FAS | https://data.imf.org/?sk=E5DCAB7E | **Baja - 1 hr** |
| `SCR_fiscal` | ICTD GRPD | https://www.ictd.ac/dataset/grd/ | **Baja - 1 hr** |
| `SCR_labor` | ILO + ITUC | https://ilostat.ilo.org/ + ITUC | **Baja - 1 hr** |
| `SCR_retention` | PERI (N-B) | https://www.peri.umass.edu/ | **Media - 3-4 hrs** |
| `SCR_soe` | WB SOE DB | Manual | **Alta - 4-5 hrs** |

**Validación teórica esperada:**
- China: **SCR alto** (partido-estado retiene dirección estratégica)
- Corea del Sur: **SCR declinante** 1970-1990 (alto) → 1995-2023 (bajo, captura chaebol)
- Vietnam: **SCR en disputa** (VCP vs Vingroup/VinFast)
- Golfo: **SCR bajo** (alta SMC pero comprador-rentista)

#### 7. DAI - Delinking Advancement Index 🔲 EN DISEÑO
**Status:** DAI v0.1 construible en sprint actual (P7)

**Definición conceptual (Amin 1990):**
> Mide el grado en que las relaciones económicas externas están **subordinadas a prioridades de desarrollo interno** en vez de orientadas hacia necesidades metropolitanas.

**NO es autarquía:** Es "someter relaciones externas a la lógica del desarrollo interno"

**Componentes (5):**
```
DAI = f(
  DAI_trade_south,      -- % exports to Global South
  DAI_manuf_south,      -- % manufacturing exports South-South
  DAI_tech_autonomy,    -- Resident patents / total patents
  DAI_alt_finance,      -- NDB/AIIB/CAF/FLAR membership
  DAI_monetary_sov      -- IRR regime + % reserves not in USD
)
```

**Fuentes de datos:**
| Variable | Source | URL | Dificultad |
|---|---|---|---|
| `DAI_trade_south` | WITS | https://wits.worldbank.org/ | Media - 2 hrs |
| `DAI_manuf_south` | WITS (HS 84-92) | https://wits.worldbank.org/ | Media - 2 hrs |
| `DAI_tech_autonomy` | WDI IP.PAT.RESD | https://data.worldbank.org/ | Baja - 30 min |
| `DAI_alt_finance` | Manual coding | NDB/AIIB/CAF/FLAR websites | Media - 2-3 hrs |
| `DAI_monetary_sov` | IRR + IMF COFER | http://www.carmenreinhart.com/ | Baja - 1 hr |

**DAI v0.1 Fast Track (buildable NOW):**
3 de 5 variables ya disponibles o descargables rápidamente:
- `DAI_tech_autonomy`: Ya en WDI ✅
- `DAI_monetary_sov`: Reutilizar `SMC_monetary_sov` (aunque lo eliminé de SMC, sirve aquí) ✅
- `DAI_alt_finance`: Manual coding 2-3 hrs ⏳
- `DAI_trade_south`: WITS download 2 hrs ⏳
- `DAI_manuf_south`: WITS + filtro HS 2 hrs ⏳

**Validación crítica:**
```r
cor.test(dai_v01$DAI, dai_v01$SDI_v2.0, method = "spearman")
# Esperado: correlación NEGATIVA
# Más delinking → menos dependencia
```

**Casos de validación:**
- China: **DAI alto** (trade_south ~60%, NDB/AIIB founder, tech_autonomy creciente)
- USA/Alemania: **DAI bajo** (OECD-oriented)
- Vietnam: **DAI medio-bajo** (alto trade_south pero bajo tech_autonomy)

#### 8. SRO - Structural Research Observatory ⏳ EN PROGRESO
**Status:** Vietnam L3/L4 activo, template establecido

**Definición:**
Capa **cualitativa y meso-nivel** que complementa los 4 índices cuantitativos. Desagrega dimensiones estructurales específicas por país.

**4 Niveles:**
```
L1 - Global Structural Position
     World-system, commodity chains, terms of trade
     → Feeds: SDI (CD, TD, ND)

L2 - State-Capital Configuration
     Class structure, accumulation regime, institutional trajectory
     → Feeds: SMC, SCR interpretation

L3 - Structural Determinants
     - Education system (enrollment, years schooling, expenditure)
     - Innovation capacity (R&D, researchers, publications)
     - Demographic structure (age dependency, urbanization)
     → Feeds: ESR components, SMC capacity

L4 - Structural Conditions
     - Social inequality (Gini, income shares, poverty)
     - Housing and urbanization (slums, urban rate)
     - Labor market (informality, vulnerable employment, social protection)
     → Feeds: DD_adj, ESR labor, SCR labor power
```

**Caso activo: Vietnam**
- **L3/L4:** 90% completo
- **Gaps pendientes (2):**
  1. Mean years schooling post-2010 (UNDP HDR - manual download)
  2. Informal employment rate (ILO ILOSTAT - manual download)

**SRO → SCR/DAI conexión (Vietnam):**
- ITUC Rights Index 5/5 (más represivo) → valida bajo `SCR_labor`
- ~70% exports Samsung/Intel/LG → informa DAI y `SCR_soe`
- Vingroup/VinFast vs SOEs → pregunta central SCR

---

## 🎯 MARCOS ANALÍTICOS

### 1. Tipología 4-Cuadrantes (SDI × SMC) - EXISTENTE

| Cuadrante | SDI | SMC | Configuración | Casos |
|---|---|---|---|---|
| **I** | Bajo | Alto | **Autonomía No-Hegemónica** | China, Vietnam, Corea (histórico) |
| **II** | Bajo | Bajo | **Centros Hegemónicos** | USA, Alemania, Suiza |
| **III** | Alto | Bajo | **Periferia Subordinada** | México, Colombia, Centroamérica |
| **IV** | Alto | Alto | **Semi-Periferia Contestada** | Brasil, Argentina, Malasia |

### 2. Tipología 6-Cuadrantes (+ SCR + DAI) - NUEVA

**Transforma posición en TRAYECTORIA:**

| SDI | SMC | SCR | DAI | Trayectoria | Ejemplos |
|---|---|---|---|---|---|
| Alto | Alto | **Alto** | **Alto** | **Delinking Activo** | China 1980-2005 |
| Alto | Alto | **Bajo** | **Bajo** | **Desarrollismo Capturado** | Brasil 2015-22 |
| Alto | Bajo | **Alto** | **Bajo** | **Resistencia Frágil** | Bolivia 2006-19 |
| Alto | Bajo | **Bajo** | **Bajo** | **Subordinación Estructural** | Centroamérica |
| Bajo | Alto | **Alto** | **Alto** | **Autonomía Consolidada** | China actual, Corea 1970-85 |
| Bajo | Alto | **Bajo** | **Alto** | **Delinking de Mercado** | BRICS+ (frágil) |

### 3. Vías de Transformación Desarrollista

**Vía A - Estado Desarrollista:**
SMC alto + SCR creciente → reducción sostenida SDI
- Requiere: disciplinar capital doméstico + coalición popular
- Casos: Corea 1963-87, Taiwan 1953-85, China 1978-presente

**Vía B - Captura Compradora:**
SMC alto + SCR declinante → persistencia/aumento SDI
- Captura por fracciones exportadoras/financieras
- Casos: Brasil post-2015, Argentina bajo FMI, Indonesia post-Suharto

**Vía C - Delinking Emancipatorio:**
SMC bajo inicial + SCR/DAI crecientes → reducción lenta SDI
- Requiere: construir capacidad estatal + proteger orientación de clase
- Casos: Cuba, Bolivia (Morales), Vietnam (lectura contestada)

---

## 📅 SPRINT ACTUAL (25-31 Marzo 2026)

### Basado en Master Document Sección 8 (P1-P12)

| Pri | Task | Hrs | Output | Status |
|---|---|---|---|---|
| **P1** | Generar visualizaciones SDI v2.0: mapas mundiales, series temporales, scatter plots (CH×FD, ESR×DD, SMC×SDI) | 4-5 | PNG/PDF figures | ❌ |
| **P2** | Análisis comparativo SDI v1.5 vs v2.0: scatter plots, cambios ranking | 2-3 | Comparative report + figures | ❌ |
| **P3** | Compilar SCR capital_retention: expandir método N-B a 30 países SDI | 3-4 | `capital_flight_expanded.csv` | ❌ |
| **P4** | Download IMF FAS public banking data (42 países) | 1 | `public_banking_panel.csv` | ❌ |
| **P5** | Download ICTD GRPD fiscal progressivity (42 países) | 1 | `fiscal_progressivity_panel.csv` | ❌ |
| **P6** | Download ILO union density + ITUC Rights Index (42 países) | 1 | `labor_power_panel.csv` | ❌ |
| **P7** | Build DAI v0.1: WITS trade_south + WDI patents + manual alt_finance | 4-5 | `DAI_v01_panel.csv` | ❌ |
| **P8** | Test DAI v0.1 correlation with SDI v2.0 | 1 | Validation scatter + cor.test | ❌ |
| **P9** | Vietnam SRO: resolver 2 gaps (UNDP schooling + ILO informality) | 2 | `VNM_L3L4_complete.csv` | ❌ |
| **P10** | Vietnam SRO: análisis cualitativo SCR (SOE trajectory, VCP-capital) | 3 | `VNM_SCR_qualitative.md` | ❌ |
| **P11** | Indonesia SRO: nickel nationalism como caso SCR/DAI | 2 | `IDN_SCR_DAI_case.md` | ❌ |
| **P12** | Africa expansion plan: NGR + ZAF data audit | 2 | `Africa_expansion_plan.md` | ❌ |

**Total estimado:** 26-32 horas

---

## 🏗️ MÓDULOS DE PLATAFORMA (7 Módulos)

### MÓDULO 1: Dependency Map (SDI × SMC) - EXISTENTE PARCIAL
**Status:** ⚠️ Funcional pero requiere actualización SMC (6→5 componentes)

**Componentes:**
- Scatter plot interactivo, 42 países, animado 1996-2023
- Overlay 4-cuadrantes con etiquetas
- Flechas de trayectoria (start → end)
- Click → expand country profile

**Actualización requerida:**
- ✅ Backend SMC actualizado (5 componentes)
- ✅ Frontend SMC tab actualizado (5 componentes)
- ⏳ Scatter SDI×SMC requiere verificación

### MÓDULO 2: Extended Map (SDI × SMC × SCR × DAI) - NUEVO 🔲
**Status:** No implementado - requiere SCR + DAI

**Diseño: 4-Panel Country Dashboard**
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
│  Radar chart: 6 SDI dimensions (CD/FD/PD/TD/ND/DD)      │
│  + 5 SMC components side by side (ACTUALIZADO)          │
│  Year selector slider                                    │
└─────────────────────────────────────────────────────────┘
```

**Implementación:**
- **Dependencias:** SCR_index, DAI_index (construir primero)
- **Backend:** Nuevo endpoint `/api/ExtendedMap/country/{iso3}`
- **Frontend:** Nuevo tab "Extended Analysis"

### MÓDULO 3: Index Explorer - EXISTENTE PARCIAL
**Status:** ⚠️ Funcional para SDI/SMC/CH/ESR, falta SCR/DAI

**Features actuales:**
- World map choropleth para índices existentes
- Time slider 1996-2023
- Country comparison (2-5 países) → radar chart
- Dimension breakdown → stacked bar

**Actualizaciones requeridas:**
- ✅ SMC dimension breakdown (6→5 componentes)
- 🔲 Añadir SCR cuando disponible
- 🔲 Añadir DAI cuando disponible

### MÓDULO 4: Trajectory Analyzer - NUEVO 🔲
**Status:** No implementado

**Funcionalidad:**
- Vista single country: todas las series temporales (SDI, SMC, SCR, DAI)
- Marcadores de crisis periods y cambios de gobierno
- Tipología position over time (qué cuadrante/trayectoria)

**Diseño:**
```javascript
// Ejemplo: China trajectory
{
  country: "CHN",
  period: [1996, 2023],
  indices: {
    SDI: [0.711 (1996) → 0.149 (2023)],  // -78.9% ✅
    SMC: [0.480 → 0.715],                 // +48.9% ✅
    SCR: [0.65 → 0.75],                   // +15.4% (estimado)
    DAI: [0.30 → 0.68]                    // +126% (estimado)
  },
  trajectory: "Q-III → Q-I (Active Delinking → Consolidated Autonomy)",
  key_events: [
    {year: 2001, event: "WTO accession", impact: "SDI spike +0.12"},
    {year: 2008, event: "Global Financial Crisis", impact: "DAI +0.15"},
    {year: 2013, event: "Xi era begins", impact: "SCR +0.08"}
  ]
}
```

### MÓDULO 5: Country Profiles (SRO integration) - PARCIAL ⏳
**Status:** Vietnam activo, template establecido

**Estructura:**
```
COUNTRY PROFILE: Vietnam
├── Structural Position Summary
│   ├── SDI: 0.75-0.85 (high dependency)
│   ├── SMC: 0.50 (medium-high capacity)
│   ├── SCR: TBD (central research question)
│   └── DAI: 0.35-0.45 (medium-low delinking)
│
├── SRO Data Panels
│   ├── L1: Global Position
│   ├── L2: State-Capital Configuration
│   ├── L3: Structural Determinants
│   │   ├── 3.7 Education (✅ 90% complete)
│   │   ├── 3.8 Innovation (✅ 100% complete)
│   │   └── 3.9 Demographics (✅ 100% complete)
│   └── L4: Structural Conditions
│       ├── 3.10 Inequality (✅ 100%)
│       ├── 3.11 Urbanization (✅ 100%)
│       └── 3.12 Labor Market (⚠️ 80% - missing informality)
│
├── SCR/DAI Qualitative Analysis
│   ├── Central puzzle
│   ├── Competing interpretations
│   └── Research questions
│
└── Key Literature References
```

**Implementación:**
- **Backend:** `/api/SRO/country/{iso3}` → JSON con L1-L4 data
- **Frontend:** Tab "Country Profiles" con selector dropdown

### MÓDULO 6: Delinking Feasibility Scanner - NUEVO 🔲
**Status:** No implementado - requiere SCR + DAI

**Funcionalidad:**
```
INPUT: country ISO3 + year

OUTPUT:
1. STRUCTURAL PREREQUISITES
   ✅/⚠️/❌  SDI below 0.7 (delinking from extreme dependency)
   ✅/⚠️/❌  SMC above 0.3 (minimum institutional capacity)
   ✅/⚠️/❌  SCR above 0.3 (minimum class-political orientation)

2. DAI ENTRY POINTS (ranked by feasibility)
   Trade: trade_south currently [X]% — improving? Y/N
   Finance: alt_finance score [X] — which institutions available?
   Technology: resident patent share [X]% — R&D trajectory?

3. BINDING CONSTRAINT IDENTIFICATION
   "Primary bottleneck: [SCR] — state capacity exists but
    oriented toward comprador interests (capital flight
    trend: increasing)"

EXAMPLES:
- Vietnam: ✅ SDI 0.80, ✅ SMC 0.50, ⚠️ SCR unknown → "Build SCR before DAI"
- Mexico: ❌ SDI 0.83, ❌ SMC 0.15, ❌ SCR 0.12 → "All constraints binding"
- Brazil: ⚠️ SDI 0.65, ✅ SMC 0.42, ❌ SCR 0.25 → "SCR is bottleneck"
```

**Implementación:**
- **Backend:** `/api/Delinking/feasibility/{iso3}/{year}`
- **Frontend:** Interactive diagnostic tool

### MÓDULO 7: Baran Ratio Analysis - EXISTENTE ✅
**Status:** Ya implementado en versión anterior

**Mantener y actualizar:**
- Actual vs potential surplus analysis
- Country rankings
- Temporal evolution
- Integration with SDI dimensions

---

## 🚀 PLAN DE IMPLEMENTACIÓN REVISADO

### FASE 1: Consolidar lo Existente (2-3 días)

**Objetivo:** Asegurar SDI + SMC funcionando correctamente con cambios recientes

**Tareas:**
1. ✅ **Actualizar documentación SMC** (6→5 componentes)
   - Actualizar `docs/SMC_METHODOLOGY_COMPLETE.md`
   - Nota sobre eliminación `monetary_sov`
   - Nuevos rankings

2. ⏳ **P1: Generar visualizaciones SDI v2.0** (4-5 hrs)
   - Mapas mundiales (6 índices: SDI, CH, ESR, SMC, FD_adj, DD_adj)
   - Series temporales (BRICS, LATAM, Asia)
   - Scatter plots (CH×FD, ESR×DD, SMC×SDI)
   - Output: `reports/figures/*.png`

3. ⏳ **P2: Análisis comparativo SDI v1.5 vs v2.0** (2-3 hrs)
   - Ejecutar `scripts/08_compare_SDI_v1.5_vs_v2.0.R`
   - Scatter plot con línea 45°
   - Identificar ganadores/perdedores
   - Output: `reports/SDI_v1.5_vs_v2.0_COMPARISON.md`

4. ⏳ **Documentación metodológica CH** (3-4 hrs)
   - Crear `docs/CH_METHODOLOGY_COMPLETE.md`
   - Theoretical foundation
   - 4 componentes detallados
   - Validación

**Entregables:**
- Visualizaciones completas para publicación
- Documentación CH completa
- Análisis comparativo v1.5 vs v2.0
- SMC methodology actualizada

---

### FASE 2: Construir SCR v0.1 (3-4 días)

**Objetivo:** Primer índice SCR con 4 de 5 componentes

**Tareas:**
1. ⏳ **P4: Download IMF FAS public banking** (1 hr)
   - URL: https://data.imf.org/?sk=E5DCAB7E
   - Variables: Public bank assets / total banking
   - 42 países, 1996-2023
   - Output: `data/input/SCR/public_banking_panel.csv`

2. ⏳ **P5: Download ICTD fiscal progressivity** (1 hr)
   - URL: https://www.ictd.ac/dataset/grd/
   - Variables: Tax revenue from capital / total tax
   - 42 países
   - Output: `data/input/SCR/fiscal_progressivity_panel.csv`

3. ⏳ **P6: Download ILO + ITUC labor power** (1 hr)
   - ILO: Union density
   - ITUC: Global Rights Index
   - Formula: `SCR_labor = union_density × (1 - ITUC/5)`
   - Output: `data/input/SCR/labor_power_panel.csv`

4. ⏳ **P3: Compilar capital retention (N-B method)** (3-4 hrs)
   - Expandir método Ndikumana-Boyce a 30 países SDI
   - Formula: `SCR_retention = 1 - (capital_flight / GDP)`
   - Sources: PERI/UMass + UNCTAD IIP
   - Output: `data/input/SCR/capital_flight_expanded.csv`

5. ⏳ **Construir SCR v0.1** (2-3 hrs)
   - Integrar 4 componentes (posponer SOE para v0.2)
   - PCA para loadings empíricos
   - Normalizar [0,1]
   - Validar casos conocidos (China alto, Golfo bajo)
   - Output: `data/processed/SCR_v01_panel.csv`

6. ⏳ **Integrar en MACRODATABASE V10** (1 hr)
   - Merge SCR_v01 con V9
   - Crear backup V9
   - Output: `data/processed/MACRODATABASE_V10/MACRODATABASE_V10_OFFICIAL.csv`

**Entregables:**
- SCR v0.1 functional (4 componentes)
- MACRODATABASE V10 con SCR
- Documentación `docs/SCR_v01_METHODOLOGY.md`

---

### FASE 3: Construir DAI v0.1 (3-4 días)

**Objetivo:** Primer índice DAI con validación vs SDI

**Tareas:**
1. ⏳ **P7a: Download WDI tech autonomy** (30 min)
   - Variable: `IP.PAT.RESD / (IP.PAT.RESD + IP.PAT.NRES)`
   - Ya disponible en WDI
   - Output: `data/input/DAI/tech_autonomy.csv`

2. ⏳ **P7b: Download WITS trade_south** (2 hrs)
   - WITS → Trade Flows → All reporters, non-OECD partners
   - % total exports to non-OECD
   - 42 países, 1996-2023
   - Output: `data/input/DAI/trade_south_panel.csv`

3. ⏳ **P7c: Download WITS manuf_south** (2 hrs)
   - WITS → Trade Flows → HS codes 84-92
   - % manufacturing exports to non-OECD
   - Output: `data/input/DAI/manuf_south_panel.csv`

4. ⏳ **P7d: Manual coding alt_finance** (2-3 hrs)
   - NDB membership (founding/member/dialogue/none)
   - AIIB membership (member/none)
   - CAF membership (LATAM)
   - FLAR membership (LATAM)
   - PBOC swap lines (active/none)
   - Scoring protocol del Master Document
   - Output: `data/input/DAI/alt_finance_manual.csv`

5. ⏳ **P7e: Reutilizar monetary_sov** (30 min)
   - Usar `SMC_monetary_sov` que eliminé de SMC
   - IRR exchange rate regime + % reserves not in USD
   - Ya calculado
   - Output: Link directo desde SMC

6. ⏳ **Construir DAI v0.1** (2 hrs)
   - Integrar 5 componentes
   - Formula provisional (igual peso):
     ```r
     DAI_v01 = 0.25*trade_south_n + 0.20*manuf_south_n +
               0.20*tech_autonomy_n + 0.20*alt_finance_n +
               0.15*monetary_sov_n
     ```
   - Normalizar [0,1]
   - Output: `data/processed/DAI_v01_panel.csv`

7. ⏳ **P8: Validación crítica DAI vs SDI** (1 hr)
   - Correlación Spearman DAI × SDI
   - **Esperado: NEGATIVA** (más delinking → menos dependencia)
   - Scatter plot con línea de tendencia
   - Output: `reports/DAI_SDI_validation.png`

**Entregables:**
- DAI v0.1 functional
- Validación empírica (cor < 0)
- MACRODATABASE V10 con DAI
- Documentación `docs/DAI_v01_METHODOLOGY.md`

---

### FASE 4: SRO Vietnam + Casos (2-3 días)

**Objetivo:** Completar Vietnam SRO + iniciar Indonesia/África

**Tareas:**
1. ⏳ **P9: Vietnam SRO gaps** (2 hrs)
   - UNDP HDR: Mean years schooling post-2010
     URL: https://hdr.undp.org/data-center/
   - ILO ILOSTAT: Informal employment rate
     URL: https://ilostat.ilo.org/data/ → Informality
   - Output: `data/processed/SRO/VNM_L3L4_complete.csv`

2. ⏳ **P10: Vietnam SCR qualitative** (3 hrs)
   - SOE trajectory 2010-2023
   - VCP-capital relations
   - Vingroup/VinFast vs party-state
   - 3 interpretations: Active Delinking / Captured / Dual Dependency
   - Output: `reports/SRO/VNM_SCR_qualitative.md`

3. ⏳ **P11: Indonesia SCR/DAI case** (2 hrs)
   - Nickel export ban 2020
   - Downstream processing requirements
   - DAI question: ¿Genuine delinking o nueva orientación metropolitana?
   - Output: `reports/SRO/IDN_SCR_DAI_case.md`

4. ⏳ **P12: Africa expansion plan** (2 hrs)
   - Nigeria: Data audit (ICTD ✅, N-B ✅, ILO ⚠️)
   - South Africa: Data audit (all sources ✅)
   - Feasibility assessment
   - Output: `reports/Africa_expansion_plan.md`

**Entregables:**
- Vietnam SRO L3/L4 100% completo
- Vietnam SCR analysis cualitativo
- Indonesia nickel case study
- África expansion roadmap

---

### FASE 5: Plataforma - Módulos Nuevos (5-7 días)

**Objetivo:** Implementar Módulos 2, 4, 6 (requieren SCR+DAI)

#### 5.1 Backend API Extensions

**Nuevos controladores:**
```csharp
// Módulo 2: Extended Map
[Route("api/[controller]")]
public class ExtendedMapController : ControllerBase
{
    [HttpGet("country/{iso3}")]
    public ActionResult<ExtendedMapResponse> GetCountryExtendedMap(string iso3, int? year)
    {
        // Panel A: SDI × SMC data
        // Panel B: SCR × DAI data
        // Panel C: Time series 4 indices
        // Panel D: Dimension breakdown (6 SDI + 5 SMC)
    }

    [HttpGet("trajectory/{iso3}")]
    public ActionResult<TrajectoryResponse> GetCountryTrajectory(string iso3)
    {
        // Full trajectory 1996-2023
        // Quadrant transitions
        // Key events markers
    }
}

// Módulo 4: Trajectory Analyzer
[Route("api/[controller]")]
public class TrajectoryController : ControllerBase
{
    [HttpGet("analyze/{iso3}")]
    public ActionResult<TrajectoryAnalysis> AnalyzeTrajectory(string iso3)
    {
        // Typology position over time
        // Crisis/election markers
        // 4 índices series
    }
}

// Módulo 6: Delinking Scanner
[Route("api/[controller]")]
public class DelinkingController : ControllerBase
{
    [HttpPost("feasibility")]
    public ActionResult<DelinkingFeasibility> AssessFeasibility(
        [FromBody] DelinkingRequest request)
    {
        // Prerequisites check (SDI, SMC, SCR thresholds)
        // DAI entry points ranking
        // Binding constraint identification
    }
}

// Módulo 5: Country Profiles (SRO)
[Route("api/[controller]")]
public class SROController : ControllerBase
{
    [HttpGet("country/{iso3}")]
    public ActionResult<CountryProfileResponse> GetCountryProfile(string iso3)
    {
        // L1-L4 data panels
        // SCR/DAI qualitative analysis
        // Literature references
    }
}
```

#### 5.2 Frontend Implementation

**Nuevos tabs/pages:**
```javascript
// Tab: "Extended Analysis" (Módulo 2)
- 4-panel dashboard component
- D3.js scatter plots (SDI×SMC, SCR×DAI)
- Recharts time series
- Plotly radar chart

// Tab: "Trajectory Analyzer" (Módulo 4)
- Country selector
- Multi-line time series
- Event markers (IMF, crises, elections)
- Typology evolution visualization

// Tab: "Delinking Scanner" (Módulo 6)
- Country + year input
- Prerequisites checklist (visual ✅⚠️❌)
- DAI entry points ranked table
- Binding constraint diagnostic

// Tab: "Country Profiles" (Módulo 5)
- Dropdown country selector
- Structural position summary cards
- L1-L4 collapsible panels
- SCR/DAI qualitative section
```

**Actualizar tabs existentes:**
```javascript
// Tab: "SMC" - ACTUALIZADO
- Cambiar radar de 6 a 5 ejes
- Actualizar metadata componentes
- Remover "Monetary Sovereignty" axis

// Tab: "Index Explorer"
- Añadir SCR option
- Añadir DAI option
- World map choropleth para ambos
```

---

### FASE 6: Documentación Final (2-3 días)

**Objetivo:** Documentación académica completa

**Documentos a crear:**

1. **`docs/SDI_v2.0_COMPLETE_FRAMEWORK.md`**
   - Introducción: Dependency theory
   - Componentes: CH, ESR, SMC
   - Moduladores: FD_adj, DD_adj
   - Índice final: PCA aggregation
   - Comparación con SDI v1.5
   - Limitaciones y trabajo futuro

2. **`docs/CH_METHODOLOGY_COMPLETE.md`** (PENDIENTE)
   - Theoretical foundation (Kaltenbrunner, Rey, Bonizzi)
   - 4 componentes detallados
   - Aggregation method (PCA)
   - Validation
   - References

3. **`docs/SMC_METHODOLOGY_COMPLETE.md`** (ACTUALIZAR)
   - **Cambio crítico: 6 → 5 componentes**
   - Documentar eliminación monetary_sov
   - Nuevos rankings
   - PC1 varianza mejorada (42.6%)
   - Limitación FDI regulation (OECD)

4. **`docs/SCR_v01_METHODOLOGY.md`** (NUEVO)
   - Conceptual definition
   - Distinción de SMC
   - 4-5 componentes
   - Fuentes de datos
   - Validación teórica
   - Casos (China, Corea, Vietnam, Golfo)

5. **`docs/DAI_v01_METHODOLOGY.md`** (NUEVO)
   - Amin's delinking concept
   - 5 componentes
   - Validación vs SDI (correlación negativa)
   - Casos (China, Vietnam, USA/Alemania)

6. **`docs/SRO_FRAMEWORK.md`** (NUEVO)
   - 4 niveles (L1-L4)
   - Vietnam template
   - SRO → SCR/DAI linkages
   - Expansion roadmap

7. **`docs/PLATFORM_ARCHITECTURE.md`** (ACTUALIZAR)
   - 7 módulos specification
   - Backend API structure
   - Frontend components
   - Data flow diagrams

---

## 📊 CRONOGRAMA CONSOLIDADO

### Opción Recomendada: 4 Semanas (Full Implementation)

#### **Semana 1: Consolidación + Visualizaciones** (Fase 1)
- **Lunes:** P1 - Visualizaciones SDI v2.0 (mapas, series, scatters)
- **Martes:** P2 - Análisis comparativo v1.5 vs v2.0
- **Miércoles:** Documentación CH methodology
- **Jueves:** Actualizar SMC methodology (5 componentes)
- **Viernes:** Revisión tabs dashboard (verificar todo funciona post-SMC)

**Entregables:**
- Visualizaciones publicables
- Documentación CH + SMC actualizada
- Dashboard verificado

#### **Semana 2: SCR v0.1** (Fase 2)
- **Lunes:** P4, P5, P6 - Downloads (IMF FAS, ICTD, ILO, ITUC)
- **Martes-Miércoles:** P3 - Capital retention (N-B expansion)
- **Jueves:** Construir SCR v0.1 (PCA, normalization)
- **Viernes:** Integrar SCR en MACRODATABASE V10 + docs

**Entregables:**
- SCR v0.1 funcional (4 componentes)
- MACRODATABASE V10
- SCR methodology document

#### **Semana 3: DAI v0.1 + SRO** (Fase 3 + Fase 4)
- **Lunes:** P7 - DAI data downloads (WITS, WDI, manual coding)
- **Martes:** Construir DAI v0.1 + P8 validación vs SDI
- **Miércoles:** P9 - Vietnam SRO gaps + P10 - SCR qualitative
- **Jueves:** P11 - Indonesia case + P12 - Africa expansion plan
- **Viernes:** Integrar DAI en V10 + docs

**Entregables:**
- DAI v0.1 funcional y validado
- Vietnam SRO completo
- Indonesia + Africa cases
- DAI methodology document

#### **Semana 4: Plataforma Módulos Nuevos** (Fase 5)
- **Lunes-Martes:** Backend - ExtendedMapController, TrajectoryController, DelinkingController
- **Miércoles-Jueves:** Frontend - Extended Analysis tab, Trajectory tab, Delinking Scanner
- **Viernes:** SRO Country Profiles tab + testing integral

**Entregables:**
- Módulos 2, 4, 5, 6 implementados
- Plataforma completa funcional
- Testing + documentación

---

## 🎯 DECISIÓN ESTRATÉGICA INMEDIATA

### Para mañana (26/03/2026):

**OPCIÓN 1: Track Académico (Publicación Paper)**
Priorizar Fase 1 (consolidación + visualizaciones + docs)

**Razones:**
- Preparar SDI v2.0 para publicación
- Figuras de calidad para paper
- Metodología documentada completamente

**Tareas inmediatas:**
1. P1: Ejecutar visualizaciones SDI v2.0
2. P2: Análisis comparativo v1.5 vs v2.0
3. Crear CH_METHODOLOGY_COMPLETE.md

---

**OPCIÓN 2: Track Plataforma Completa (5 Índices)**
Priorizar Fase 2 (construir SCR v0.1 ASAP)

**Razones:**
- SCR es crítico para tipología 6-cuadrantes
- Datos SCR son relativamente fáciles (P4-P6 = 3 hrs)
- Permite implementar Módulos 2, 4, 6

**Tareas inmediatas:**
1. P4: Download IMF FAS (1 hr)
2. P5: Download ICTD (1 hr)
3. P6: Download ILO+ITUC (1 hr)
4. P3: Iniciar capital retention expansion

---

**OPCIÓN 3: Track Híbrido (Balanceado)**
Mañana AM: Académico (P1, P2) / Tarde: Plataforma (P4-P6)

**Razones:**
- Avance en ambos frentes
- P1-P2 son visuales, P4-P6 son downloads
- Minimiza context switching

---

## 📚 RECURSOS Y DEPENDENCIAS

### APIs y Data Sources Requeridas:
- ✅ MACRODATABASE V9 (ya existe)
- ✅ Anthropic API key (para AI Reports futuro)
- ⏳ WITS account (para trade data)
- ⏳ IMF FAS access
- ⏳ ICTD GRPD download
- ⏳ ILO ILOSTAT access
- ⏳ PERI/UMass capital flight data

### Infrastructure (para AI Reports - futuro):
- ⏳ Qdrant (vector store)
- ⏳ Redis (cache)
- ⏳ Docker

### R Packages Required:
```r
library(tidyverse)
library(FactoMineR)  # PCA
library(sf)          # Maps
library(rnaturalearth)
library(ggplot2)
library(plotly)
library(corrplot)
```

---

## 🎓 NOTAS FINALES

### Cambio Crítico SMC:
El documento maestro asume **6 componentes SMC**, pero hoy eliminamos `monetary_sov`. TODA la documentación, módulos de plataforma, y análisis subsecuentes deben reflejar **5 componentes SMC**.

### Validaciones Críticas Pendientes:
1. **DAI vs SDI:** Debe ser correlación **negativa** (validación teórica clave)
2. **SCR casos conocidos:**
   - China: SCR alto (validar)
   - Golfo: SCR bajo (validar)
   - Corea: SCR declinante 1990-2023 (validar)
3. **SMC nuevo ranking:** China #1 con 0.715 (antes #2)

### Prioridades según Objetivo:
- **Si objetivo = Paper:** Fase 1 (visualizaciones + docs)
- **Si objetivo = Plataforma completa:** Fase 2-3 (SCR + DAI)
- **Si objetivo = Balance:** Track híbrido

---

**Próxima actualización:** Después de decisión estratégica mañana
**Responsable:** Emiliano + Claude Code
**Estado:** ✅ Plan maestro consolidado, listo para ejecución

