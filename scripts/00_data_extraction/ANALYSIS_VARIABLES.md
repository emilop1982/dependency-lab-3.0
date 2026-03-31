# 📊 ANÁLISIS COMPLETO: Variables Nuevas vs Variables Existentes

**Fecha**: Marzo 9, 2026
**Propósito**: Identificar qué variables YA EXISTEN en MACRODATABASE_V8 vs cuáles necesitas descargar

---

## 📍 PAÍSES ACTUALES VS PROYECTADOS

### Países en V8 (31 países) ✅
```
ARG, AUS, AUT, BEL, BRA, CAN, CHL, CHN, COL, CRI,
DNK, FIN, FRA, DEU, IND, IRL, ITA, JPN, MYS, MEX,
NLD, NZL, NOR, PER, KOR, ESP, SWE, CHE, THA, GBR, USA
```

### Países a AGREGAR para v2.0 (11 países) ⏳
```
VNM (Vietnam)
ZAF (South Africa)
IDN (Indonesia)
TUR (Turkey)
RUS (Russia)
EGY (Egypt)
PHL (Philippines)
ECU (Ecuador)
PRY (Paraguay)
URY (Uruguay)
BOL (Bolivia)
```

**PROBLEMA**: MACRODATABASE_V8 NO tiene datos económicos básicos para estos 11 países
- No hay Y (GDP), X (exports), M (imports), etc.
- Necesitarás agregarlos desde fuentes externas (World Bank, BACI, etc.)

---

## 🔍 ANÁLISIS POR COMPONENTE

### ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
### CH - CURRENCY HIERARCHY (5 variables)
### ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

#### ✅ CH-1: Foreign Currency Debt Ratio (`fc_debt_ratio`)

**Script**: `CH/01_fc_debt.R`

**Qué busca**:
- External debt stocks (US$) - Indicador WB: `DT.DOD.DECT.CD`
- Total government debt (% GDP) - Indicador WB: `GC.DOD.TOTL.GD.ZS`
- Calcula: FC debt / Total debt

**YA TIENES en V8**:
- ✅ `Debt.liabilities..portfolio.debt...other.investment.` (columna 81)
- ✅ `Debt_ratio` (columna 137)
- ✅ `Debt_ratio_norm` (columna 139)

**DECISIÓN**:
- **USAR V8**: `Debt_ratio` es muy similar (external debt / assets)
- **O DESCARGAR**: Si quieres diferencia específica entre FC debt vs local currency debt
- **RECOMENDACIÓN**: ✅ **USAR V8** - `Debt_ratio` cubre el concepto

---

#### ⚠️ CH-2: Swap Line Access (`swap_access`)

**Script**: `CH/02_swap_lines.R`

**Qué busca**:
- Acceso a líneas swap Fed/ECB/PBOC
- **Codificación MANUAL** (no se descarga)

**YA TIENES en V8**: ❌ NO

**DECISIÓN**:
- **MANUAL**: Este script codifica manualmente (1.0, 0.5, 0.0)
- **COBERTURA**: Solo 31 países actuales tienen código
- **11 NUEVOS**: Necesitas agregar manualmente

**RECOMENDACIÓN**: ✅ **EJECUTAR SCRIPT** - La codificación manual es correcta

---

#### ⚠️ CH-3: SDR Basket Weight (`sdr_weight`)

**Script**: `CH/03_sdr_weight.R`

**Qué busca**:
- Peso en canasta SDR del FMI
- **Codificación MANUAL** basada en datos FMI 2023

**YA TIENES en V8**: ❌ NO

**DECISIÓN**:
- **MANUAL**: Solo 5 monedas en SDR (USD, EUR, CNY, JPY, GBP)
- **31 países**: Solo ~13 tienen peso >0
- **11 NUEVOS**: Ninguno está en SDR → peso = 0

**RECOMENDACIÓN**: ✅ **EJECUTAR SCRIPT** - Codificación correcta

---

#### ⚠️ CH-4: FX Reserves Share (`fx_reserves_share`)

**Script**: `CH/04_fx_reserves.R`

**Qué busca**:
- Share of global FX reserves held in each currency
- Fuente: IMF COFER Database

**YA TIENES en V8**:
- ✅ `FX.Reserves.minus.gold` (columna 84) - PERO es nivel absoluto, no share

**DECISIÓN**:
- **USAR V8**: Puedes calcular share = FX_Reserves_país / Total_Global
- **O DESCARGAR**: Para datos COFER precisos

**RECOMENDACIÓN**: ⚠️ **CALCULAR desde V8** o descargar COFER real

---

#### ⚠️ CH-5: Sovereign Rating (`sov_rating_norm`)

**Script**: `CH/05_sov_rating.R`

**Qué busca**:
- Sovereign credit rating S&P/Moody's/Fitch
- **Codificación MANUAL** (AAA=21 → D=1)

**YA TIENES en V8**: ❌ NO

**DECISIÓN**:
- **MANUAL**: Ratings actuales (2024) codificados
- **31 países**: Todos tienen rating
- **11 NUEVOS**: Necesitas agregar ratings manualmente

**RECOMENDACIÓN**: ✅ **EJECUTAR SCRIPT** - Codificación correcta, actualizar ratings si es necesario

---

### ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
### ESR - EXPANDED SOCIAL REPRODUCTION (8 variables)
### ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

#### ❌ ESR-1: Health Expenditure (`health_exp_pct_gdp`)

**Script**: `ESR/01_health_exp.R`

**Qué busca**:
- Government health expenditure (% GDP)
- Indicador WB: `SH.XPD.CHEX.GD.ZS`

**YA TIENES en V8**: ❌ NO

**DECISIÓN**:
- **DESCARGAR OBLIGATORIO** desde World Bank
- **31 países**: Disponible en WDI
- **11 NUEVOS**: También disponible

**RECOMENDACIÓN**: ❌ **DESCARGAR** - Variable clave, no hay proxy

---

#### ❌ ESR-2: Education Expenditure (`education_exp_pct_gdp`)

**Script**: `ESR/02_education_exp.R`

**Qué busca**:
- Government education expenditure (% GDP)
- Indicador WB: `SE.XPD.TOTL.GD.ZS`

**YA TIENES en V8**: ❌ NO

**DECISIÓN**:
- **DESCARGAR OBLIGATORIO**
- **31 países**: Disponible
- **11 NUEVOS**: También disponible

**RECOMENDACIÓN**: ❌ **DESCARGAR** - Variable clave

---

#### ❌ ESR-3: Social Protection Coverage (`social_prot_coverage`)

**Script**: `ESR/03_social_prot.R`

**Qué busca**:
- Social protection coverage (% population)
- Fuente: ILO Social Protection Database

**YA TIENES en V8**: ❌ NO

**DECISIÓN**:
- **DESCARGAR** (puede fallar - ILO data limitado)
- **Cobertura**: Variable con muchos NAs esperados

**RECOMENDACIÓN**: ⚠️ **INTENTAR DESCARGAR** - Esperado: 30-50% missing data

---

#### ❌ ESR-4: Slum Population (`slum_population_pct`)

**Script**: `ESR/04_slums.R`

**Qué busca**:
- % of urban population in slums
- Indicador WB: `EN.POP.SLUM.UR.ZS`

**YA TIENES en V8**: ❌ NO

**DECISIÓN**:
- **DESCARGAR**
- **Cobertura**: Solo países en desarrollo tienen datos

**RECOMENDACIÓN**: ⚠️ **DESCARGAR** - Muchos países desarrollados = NA

---

#### ❌ ESR-5: Female Labor Force Participation (`flfp_rate`)

**Script**: `ESR/05_flfp.R`

**Qué busca**:
- Female labor force participation rate
- Indicador WB: `SL.TLF.CACT.FE.ZS`

**YA TIENES en V8**: ❌ NO

**DECISIÓN**:
- **DESCARGAR OBLIGATORIO**
- **Cobertura**: Buena (ILO/World Bank)

**RECOMENDACIÓN**: ❌ **DESCARGAR** - Variable clave

---

#### ❌ ESR-6: Maternal Mortality Ratio (`mmr`)

**Script**: `ESR/06_mmr.R`

**Qué busca**:
- Maternal mortality ratio (per 100k births)
- Indicador WB: `SH.STA.MMRT`

**YA TIENES en V8**: ❌ NO

**DECISIÓN**:
- **DESCARGAR OBLIGATORIO**
- **Cobertura**: Buena (WHO/World Bank)

**RECOMENDACIÓN**: ❌ **DESCARGAR** - Variable clave

---

#### ❌ ESR-7: Universal Health Coverage Index (`uhc_index`)

**Script**: `ESR/07_uhc.R`

**Qué busca**:
- UHC service coverage index (0-100)
- Indicador WB: `SH.UHC.SRVS.CV.XD`

**YA TIENES en V8**: ❌ NO

**DECISIÓN**:
- **DESCARGAR OBLIGATORIO**
- **Cobertura**: Buena

**RECOMENDACIÓN**: ❌ **DESCARGAR** - Variable clave

---

#### ❌ ESR-8: Food Sovereignty (`food_production_index`)

**Script**: `ESR/08_food_sov.R`

**Qué busca**:
- Food production index (2014-2016=100)
- Indicador WB: `AG.PRD.FOOD.XD`

**YA TIENES en V8**: ❌ NO

**DECISIÓN**:
- **DESCARGAR**
- **Cobertura**: Buena (FAO/World Bank)

**RECOMENDACIÓN**: ❌ **DESCARGAR** - Variable clave

---

### ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
### SMC - STATE MEDIATING CAPACITY (7 variables)
### ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

#### ⚠️ SMC-1: Public Sector Employment (`public_emp_pct`)

**Script**: `SMC/01_public_emp.R`

**Qué busca**:
- Public employment as % of total
- Fuente: ILO / OECD
- **Codificación MANUAL** (data limitado)

**YA TIENES en V8**: ❌ NO

**DECISIÓN**:
- **MANUAL**: Script tiene valores estimados
- **Cobertura**: OECD = bueno, otros = estimación

**RECOMENDACIÓN**: ✅ **EJECUTAR SCRIPT** - Usar estimaciones manuales

---

#### ⚠️ SMC-2: Central Bank Independence (`cbi_inverted`)

**Script**: `SMC/02_banking_cbi.R`

**Qué busca**:
- Central bank independence index (Garriga)
- **Codificación MANUAL** basada en Garriga dataset

**YA TIENES en V8**: ❌ NO

**DECISIÓN**:
- **MANUAL**: Garriga index no es API, requiere dataset
- **Cobertura**: 31 países con datos

**RECOMENDACIÓN**: ✅ **EJECUTAR SCRIPT** - Codificación correcta

---

#### ⚠️ SMC-3: Public Investment (`gfcf_public_pct_gdp`)

**Script**: `SMC/03_gfcf_public.R`

**Qué busca**:
- Public gross fixed capital formation (% GDP)
- Indicador WB: `NE.GDI.TOTL.ZS` × factor público

**YA TIENES en V8**:
- ✅ `GFK` (columna 12) - Gross Fixed Capital Formation

**DECISIÓN**:
- **USAR V8**: `GFK` es total GFCF
- **Aproximación**: Public = ~20% of total (script usa esto)

**RECOMENDACIÓN**: ✅ **USAR V8** - Calcular `GFK * 0.20` como proxy

---

#### ⚠️ SMC-4: Capital Account Openness (`kaopen_inverted`)

**Script**: `SMC/04_kaopen.R`

**Qué busca**:
- Chinn-Ito KAOPEN index
- **Codificación MANUAL** basada en Chinn-Ito dataset

**YA TIENES en V8**: ❌ NO

**DECISIÓN**:
- **MANUAL**: Chinn-Ito index disponible online pero no API
- **Cobertura**: 31 países tienen datos

**RECOMENDACIÓN**: ✅ **EJECUTAR SCRIPT** - Codificación correcta

---

#### ⚠️ SMC-5: FDI Regulation (`fdi_regulation_index`)

**Script**: `SMC/05_fdi_regulation.R`

**Qué busca**:
- OECD FDI Regulatory Restrictiveness Index
- **Codificación MANUAL** desde OECD

**YA TIENES en V8**: ❌ NO (aunque tienes FDI flows)

**DECISIÓN**:
- **MANUAL**: OECD FDI index no es API directa
- **Cobertura**: OECD + algunos emergentes

**RECOMENDACIÓN**: ✅ **EJECUTAR SCRIPT** - Codificación correcta

---

#### ⚠️ SMC-6: Monetary Sovereignty (`monetary_sov_index`)

**Script**: `SMC/06_monetary_sov.R`

**Qué busca**:
- Composite: currency issuance + convertibility + reserves
- **Codificación MANUAL** (cálculo propio)

**YA TIENES en V8**:
- ✅ `FX.Reserves.minus.gold` (columna 84) - Parcial

**DECISIÓN**:
- **MANUAL**: Composite basado en clasificación teórica
- Script combina varios factores cualitativos

**RECOMENDACIÓN**: ✅ **EJECUTAR SCRIPT** - Composite correcto

---

#### ✅ SMC-7: Manufacturing Value Added (`mva_pct_gdp`)

**Script**: `SMC/07_mva_pib.R`

**Qué busca**:
- Manufacturing value added (% GDP)
- Indicador WB: `NV.IND.MANF.ZS`

**YA TIENES en V8**:
- ✅ `VALU` (columna 52) - Value added (TiVA based)
- ✅ Varios `VALU_*` por sector

**DECISIÓN**:
- **USAR V8**: `VALU_Medium.High.Tech` + `VALU_Medium.Low.Tech` ≈ manufacturing
- **O DESCARGAR**: Para dato exacto World Bank

**RECOMENDACIÓN**: ✅ **USAR V8** - Combinar sectores manufactura

---

## 📋 RESUMEN EJECUTIVO

### Variables que YA TIENES (usar V8):
| Variable | Proxy en V8 | Acción |
|----------|-------------|--------|
| `fc_debt_ratio` | `Debt_ratio` | ✅ Usar columna 137 |
| `fx_reserves_share` | `FX.Reserves.minus.gold` | ⚠️ Calcular share |
| `gfcf_public_pct_gdp` | `GFK * 0.20` | ✅ Calcular columna 12 × 0.20 |
| `mva_pct_gdp` | `VALU_*` sectores | ✅ Sumar sectores manufactura |

### Variables MANUALES (ejecutar scripts, NO descargar):
| Variable | Script | Cobertura |
|----------|--------|-----------|
| `swap_access` | `CH/02_swap_lines.R` | ✅ 31 países OK, agregar 11 |
| `sdr_weight` | `CH/03_sdr_weight.R` | ✅ Todos (mayoría = 0) |
| `sov_rating_norm` | `CH/05_sov_rating.R` | ✅ 31 OK, agregar 11 |
| `public_emp_pct` | `SMC/01_public_emp.R` | ✅ Estimaciones OK |
| `cbi_inverted` | `SMC/02_banking_cbi.R` | ✅ Garriga index OK |
| `kaopen_inverted` | `SMC/04_kaopen.R` | ✅ Chinn-Ito OK |
| `fdi_regulation_index` | `SMC/05_fdi_regulation.R` | ✅ OECD index OK |
| `monetary_sov_index` | `SMC/06_monetary_sov.R` | ✅ Composite OK |

### Variables a DESCARGAR (World Bank/ILO):
| Variable | Indicador | Prioridad | Cobertura Esperada |
|----------|-----------|-----------|-------------------|
| `health_exp_pct_gdp` | `SH.XPD.CHEX.GD.ZS` | 🔴 ALTA | 90% |
| `education_exp_pct_gdp` | `SE.XPD.TOTL.GD.ZS` | 🔴 ALTA | 85% |
| `flfp_rate` | `SL.TLF.CACT.FE.ZS` | 🔴 ALTA | 95% |
| `mmr` | `SH.STA.MMRT` | 🔴 ALTA | 90% |
| `uhc_index` | `SH.UHC.SRVS.CV.XD` | 🔴 ALTA | 85% |
| `social_prot_coverage` | ILO | 🟡 MEDIA | 60% |
| `slum_population_pct` | `EN.POP.SLUM.UR.ZS` | 🟡 MEDIA | 70% |
| `food_production_norm` | `AG.PRD.FOOD.XD` | 🟡 MEDIA | 90% |

---

## 🌍 PROBLEMA: 11 PAÍSES NUEVOS

### Datos que FALTAN para 11 países nuevos:
```
VNM, ZAF, IDN, TUR, RUS, EGY, PHL, ECU, PRY, URY, BOL
```

**En MACRODATABASE_V8**: ❌ NO tienen datos económicos básicos
- No hay Y (GDP), X, M, BARAN, etc.
- NO puedes calcular dimensiones SDI v1.5 (CD, FD, PD, TD, ND, DD)

**Opciones**:
1. **AGREGAR datos básicos primero** (GDP, trade, etc.) desde World Bank + BACI
2. **SOLO incluir en SDI v2.0** (con CH/ESR/SMC) pero dejar dimensiones v1.5 como NA
3. **ESPERAR** hasta tener pipeline completo de 42 países

**RECOMENDACIÓN**:
- **FASE 1**: Trabajar con 31 países actuales
- **FASE 2**: Agregar 11 países después con pipeline completo

---

## ✅ PLAN DE ACCIÓN RECOMENDADO

### PASO 1: Usar lo que YA TIENES (rápido)
```r
# Crear scripts que usen V8 directamente
- fc_debt_ratio ← Debt_ratio (V8 col 137)
- gfcf_public ← GFK * 0.20 (V8 col 12)
- mva_pct_gdp ← VALU_Med.High + VALU_Med.Low (V8)
- fx_reserves_share ← Calcular desde FX.Reserves (V8 col 84)
```

### PASO 2: Ejecutar scripts MANUALES (8 variables)
```bash
# Estos tienen codificación correcta, NO requieren descarga
Rscript CH/02_swap_lines.R
Rscript CH/03_sdr_weight.R
Rscript CH/05_sov_rating.R
Rscript SMC/01_public_emp.R
Rscript SMC/02_banking_cbi.R
Rscript SMC/04_kaopen.R
Rscript SMC/05_fdi_regulation.R
Rscript SMC/06_monetary_sov.R
```

### PASO 3: DESCARGAR variables críticas (8 variables ESR)
```r
# Intentar descarga con mejor configuración
options(timeout = 300)
library(wbstats)

# Ejecutar scripts ESR uno por uno
```

### PASO 4: INTEGRAR A V9 (solo 31 países por ahora)

### PASO 5: EXPANDIR a 42 países (proyecto separado)

---

**¿Quieres que:**
1. Cree scripts modificados que usen V8 directamente (4 variables)?
2. Ejecutemos los 8 scripts manuales (swap lines, ratings, etc.)?
3. Intentemos descargar las 8 variables ESR críticas?
