# 🌍 PLAN 2: EXPANSIÓN SDI + SMC A NUEVOS PAÍSES
**Fecha:** 30 de Marzo 2026 (HOY)
**Basado en:** Investigación previa (ANALISIS_COBERTURA_GEOGRAFICA.md + VARIABLES_FALTANTES.md)
**Prioridad:** ALTA - Usuario solicitó específicamente

---

## 🎯 PAÍSES OBJETIVO (Prioridad Usuario)

### Prioridad 1: Asia (URGENTE)
- **VNM (Vietnam)** - Datos SRO descargados, caso pilot methodology
- **IDN (Indonesia)** - Datos SRO descargados, nickel nationalism case

### Prioridad 2: Europa Oriental
- **RUS (Rusia)** - Gran economía, Eurasia

### Prioridad 3: África (CRÍTICO - solo 1 de 42 actual)
Países a definir HOY. Candidatos investigados:
- **NGA (Nigeria)** - Mayor economía África
- **KEN (Kenya)** - Hub África Oriental
- **ETH (Etiopía)** - Población grande, developmental state
- **GHA (Ghana)** - Democracia estable

**DECISIÓN REQUERIDA HOY:** ¿Cuántos países de África? ¿Cuáles específicamente?

---

## 📊 DATOS NECESARIOS POR PAÍS

### Para SDI v2.0 (6 dimensiones):
1. **CD** - Commercial Dependency (WDI indicators)
2. **FD** - Financial Dependency (WDI + BIS)
3. **PD** - Productive Dependency (WDI)
4. **TD** - Technological Dependency (WDI + WIPO)
5. **ND** - Network Dependency ⚠️ **PROBLEMA** (BACI/WITS bilateral trade)
6. **DD** - Distributive Dependency (WDI)

### Para ajustes (moderadores):
7. **ESR v2** - Expanded Social Reproduction (6 variables WDI)
8. **CH** - Currency Hierarchy (5 variables - mayoría manual)

### Para SMC (7 componentes):
9. **SMC** - State Mediating Capacity

**Total variables por país:** ~60-80 indicadores

---

## ⚠️ PROBLEMA CRÍTICO: NETWORK DEPENDENCY

### El Obstáculo Principal

**ND requiere:**
- Datos bilaterales de comercio (BACI database)
- Matriz completa todos-con-todos
- Cálculo de centralidad (betweenness, degree)
- GVC participation (OECD TiVA)

**Países africanos/pequeños:**
- ❌ BACI tiene gaps significativos
- ❌ OECD TiVA solo cubre ~85 países
- ❌ Sin ND completo → SDI v2.0 NO se puede calcular

### 💡 SOLUCIÓN: SDI "CATEGORÍA 2"

Ya investigaste esto en Marzo 12. Propuesta:

**SDI Categoría 1 (Completo):**
- 6 dimensiones: CD, FD_adj, PD, TD, **ND**, DD_adj
- Cálculo: PCA completo
- Países: 42 actuales + Vietnam, Indonesia, Rusia si tienen datos bilaterales

**SDI Categoría 2 (Ampliado sin ND):**
- 5 dimensiones: CD, FD_adj, PD, TD, DD_adj (sin ND)
- Cálculo: PCA ajustado a 5 dimensiones
- Países: África + cualquier país sin datos bilaterales completos

**Validación:**
- PCA con 5 dims explica ~38-42% varianza (vs 47% con 6)
- Correlación SDI-Cat1 vs SDI-Cat2 (para países con ambos): r > 0.85
- Ranking similar pero no idéntico

**Decisión:** ¿Implementamos Categoría 2 o solo expandimos donde ND sea factible?

---

## 📥 FASE 1: DESCARGAR DATOS BÁSICOS (WDI)

### Variables World Bank (aplica a TODOS los países)

**Script:** `scripts/expansion/01_download_wdi_new_countries.R`

```r
library(wbstats)

# Países nuevos
new_countries <- c("VNM", "IDN", "RUS", "NGA", "KEN", "ETH", "GHA")

# Indicadores SDI base (mismo que países actuales)
indicators <- c(
  # CD - Commercial Dependency
  "NE.EXP.GNFS.ZS",      # Exports % GDP
  "NE.IMP.GNFS.ZS",      # Imports % GDP
  "TX.VAL.MRCH.CD.WT",   # Merchandise exports

  # FD - Financial Dependency
  "DT.DOD.DECT.CD",      # External debt
  "BX.KLT.DINV.CD.WD",   # FDI inflows
  "FM.LBL.BMNY.GD.ZS",   # Broad money % GDP

  # PD - Productive Dependency
  "NV.AGR.TOTL.ZS",      # Agriculture VA % GDP
  "NV.IND.TOTL.ZS",      # Industry VA % GDP
  "NV.IND.MANF.ZS",      # Manufacturing VA % GDP

  # TD - Technological Dependency
  "GB.XPD.RSDV.GD.ZS",   # R&D expenditure % GDP
  "IP.PAT.RESD",         # Patent applications residents
  "IP.PAT.NRES",         # Patent applications non-residents

  # DD - Distributive Dependency
  "SI.POV.GINI",         # Gini coefficient
  "NY.ADJ.NNTY.PC.KD",   # Adjusted net national income per capita

  # ESR v2
  "SP.DYN.LE00.IN",      # Life expectancy
  "SE.XPD.TOTL.GD.ZS",   # Education exp % GDP
  "SL.TLF.CACT.FE.ZS",   # Female labor participation
  "SH.STA.MMRT",         # Maternal mortality
  "AG.PRD.FOOD.XD",      # Food production index
  "EN.POP.SLUM.UR.ZS",   # Slum population

  # SMC
  "NV.IND.MANF.ZS",      # Manufacturing VA (ya incluido)
  "NE.GDI.FTOT.ZS"       # Gross fixed capital formation
)

# Descargar 1995-2023
data_new <- wb_data(
  indicator = indicators,
  country = new_countries,
  start_date = 1995,
  end_date = 2023
)

# Exportar
write_csv(data_new, "Data/raw/expansion/wdi_new_countries.csv")
```

**Tiempo estimado:** 30 minutos
**Output:** CSV con ~60 variables × 7 países × 29 años = ~12,000 observaciones

---

## 📥 FASE 2: DATOS ESPECÍFICOS

### 2.1 Network Dependency (CRÍTICO)

**Fuente:** BACI (UN Comtrade bilateral trade)
**URL:** http://www.cepii.fr/CEPII/en/bdd_modele/bdd_modele_item.asp?id=37

**Verificación necesaria:**
```r
# Verificar si país tiene datos en BACI
library(tradestatistics)

countries_check <- c("VNM", "IDN", "RUS", "NGA", "KEN", "ETH", "GHA")

for (country in countries_check) {
  coverage <- ots_country_year(country, years = 1995:2023)
  cat(sprintf("%s: %d/%d años con datos\n",
              country,
              sum(!is.na(coverage)),
              29))
}
```

**Decisión por país:**
- Si cobertura > 80% (23+ años) → SDI Categoría 1 (con ND)
- Si cobertura < 80% → SDI Categoría 2 (sin ND)

**Tiempo estimado:** 2-3 horas (verificar + descargar si factible)

---

### 2.2 Currency Hierarchy (CH) - 4 variables faltantes

Actualmente solo tienes `CH_fc_debt_ratio`. Faltan:

#### A) SDR Basket Weight (manual, 30 min)
**Fuente:** IMF SDR Valuation
**Datos:**
```
USD: 41.73%
EUR: 30.93%
CNY: 10.92%
JPY: 8.33%
GBP: 8.09%
Otros: 0%
```

Para Vietnam, Indonesia, Rusia, Nigeria, Kenya, Etiopía, Ghana: **0%**

#### B) FX Reserves Share (1 hora)
**Fuente:** IMF COFER Database
**URL:** https://data.imf.org/?sk=E6A5F467-C14B-4AA8-9F6D-5A09EC4E62A4

Asignar shares globales a países emisores:
- USD: ~60%
- EUR: ~20%
- CNY: ~3%
- Otros: ~0%

#### C) Swap Lines Access (manual, 1 hora)
**Fuente:** Federal Reserve, ECB, PBOC announcements

**Permanentes (1.0):**
- CAN, GBR, JPN, CHE, Eurozone

**Temporales 2008/2020 (0.5):**
- KOR, BRA, MEX, SGP

**Sin acceso (0.0):**
- Vietnam, Indonesia, Rusia, Nigeria, Kenya, Etiopía, Ghana

#### D) ~~Sovereign Rating~~ (opcional)
Puede omitirse o usar Trading Economics

**Total tiempo CH:** 2-3 horas

---

### 2.3 SMC - 5 variables faltantes

Actualmente tienes `SMC_mva` y `SMC_gfcf_public`. Faltan:

#### A) KAOPEN (Chinn-Ito) - 15 minutos ✅ FÁCIL
**Fuente:** http://web.pdx.edu/~ito/Chinn-Ito_website.htm
**Acción:**
1. Descargar Excel
2. Filtrar países: VNM, IDN, RUS, NGA, KEN, ETH, GHA
3. Años 1995-2022 (último disponible)
4. Invertir: `SMC_kaopen = 1 - kaopen_norm`

#### B) FDI Regulation (OECD) - 30 minutos ✅ FÁCIL
**Fuente:** https://www.oecd.org/investment/fdiindex.htm
**Cobertura:** ~85 países

**Verificar si están:**
- VNM: ✅ Probablemente sí
- IDN: ✅ Probablemente sí
- RUS: ✅ Sí
- NGA: ❓ Verificar
- KEN: ❓ Verificar
- ETH: ❌ Probablemente no
- GHA: ❓ Verificar

Si no están: Dejar NA o proxy (0.5 default)

#### C) Central Bank Independence (Garriga) - 1 hora
**Fuente:** Garriga (2016) Dataset, Harvard Dataverse
**Serie:** 1970-2012 (desactualizado)

**Problema:** Datos hasta 2012, necesita actualización manual 2013-2023

**Alternativa:** Usar 2012 value constante o research updates

#### D) Public Employment - 1 hora ⚠️ DIFÍCIL
**Fuente:** OECD.Stat (solo ~35 países OECD)

**Problema:** Países africanos/asiáticos NO están en OECD

**Alternativa:** ILO ILOSTAT estimaciones parciales o dejar NA

#### E) Monetary Sovereignty - 2 horas
**Fuente:** Ilzetzki-Reinhart-Rogoff Exchange Rate Classifications
**URL:** http://www.carmenreinhart.com/data/

**Construcción:**
```
1.0 = Moneda propia flotante
0.8 = Eurozone
0.5 = Peg ajustable
0.2 = Currency board
0.0 = Dolarización oficial
```

**Total tiempo SMC:** 4-6 horas

---

## 🔧 FASE 3: CONSTRUIR DIMENSIONES

### Script por país: `scripts/expansion/02_build_vietnam_dimensions.R`

```r
# Leer WDI descargado
wdi_vnm <- read_csv("Data/raw/expansion/wdi_new_countries.csv") %>%
  filter(iso3 == "VNM")

# Calcular CD (Commercial Dependency)
cd_vnm <- wdi_vnm %>%
  mutate(
    trade_openness = (exports_gdp + imports_gdp) / 2,
    export_concentration = calculate_hhi(export_shares), # Requiere BACI
    CD = (trade_openness_norm + export_concentration_norm) / 2
  )

# Calcular FD (Financial Dependency)
fd_vnm <- wdi_vnm %>%
  mutate(
    external_debt_gdp = external_debt / gdp,
    fdi_inflows_gdp = fdi_inflows / gdp,
    FD = (debt_norm + fdi_norm + reserves_norm) / 3
  )

# ... resto de dimensiones

# Exportar
write_csv(vietnam_dimensions, "Data/processed/expansion/Vietnam_dimensions.csv")
```

**Scripts necesarios:**
- `02_build_vietnam_dimensions.R`
- `03_build_indonesia_dimensions.R`
- `04_build_russia_dimensions.R`
- `05_build_nigeria_dimensions.R` (si se incluye)
- etc.

**Tiempo por país:** 2-3 horas
**Total para 7 países:** 14-21 horas

---

## 🧮 FASE 4: CALCULAR SDI v2.0

### Opción A: SDI Categoría 1 (con ND, si datos disponibles)

**Países con datos bilaterales:**
- VNM: Verificar
- IDN: Verificar
- RUS: Probablemente sí

```r
library(FactoMineR)

# PCA 6 dimensiones
sdi_data <- data_frame(CD, FD_adj, PD, TD, ND, DD_adj)

pca_result <- PCA(sdi_data, scale.unit = TRUE, ncp = 6, graph = FALSE)

pc1_scores <- pca_result$ind$coord[, 1]

SDI_v2.0 = (pc1_scores - min(pc1_scores)) / (max(pc1_scores) - min(pc1_scores))
```

---

### Opción B: SDI Categoría 2 (sin ND, para países con gaps)

**Países sin datos bilaterales:**
- NGA, KEN, ETH, GHA

```r
# PCA 5 dimensiones (sin ND)
sdi_data_cat2 <- data_frame(CD, FD_adj, PD, TD, DD_adj)

pca_result_cat2 <- PCA(sdi_data_cat2, scale.unit = TRUE, ncp = 5, graph = FALSE)

pc1_scores <- pca_result_cat2$ind$coord[, 1]

SDI_v2.0_Cat2 = (pc1_scores - min(pc1_scores)) / (max(pc1_scores) - min(pc1_scores))
```

**Documentar claramente:**
- Qué países usan Cat1 vs Cat2
- Advertencia: No comparar directamente entre categorías
- Tabla de equivalencia aproximada (calibrar con países con ambos)

**Tiempo estimado:** 3-4 horas (ambas categorías)

---

## 📊 FASE 5: INTEGRACIÓN MACRODATABASE

### MACRODATABASE V9 → V10

**Script:** `scripts/expansion/06_integrate_new_countries.R`

```r
# Leer V9 actual
db_v9 <- read_csv("Data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv")

# Leer países nuevos
vietnam <- read_csv("Data/processed/expansion/Vietnam_complete.csv")
indonesia <- read_csv("Data/processed/expansion/Indonesia_complete.csv")
russia <- read_csv("Data/processed/expansion/Russia_complete.csv")
# ... resto

# Combinar
db_v10 <- bind_rows(
  db_v9,
  vietnam,
  indonesia,
  russia,
  # ... resto
)

# Re-calcular PCA global (con 42+N países)
# Esto puede cambiar ligeramente SDI de países existentes

# Backup V9
write_csv(db_v9, "Data/processed/MACRODATABASE_V9/MACRODATABASE_V9_BACKUP_before_expansion.csv")

# Exportar V10
write_csv(db_v10, "Data/processed/MACRODATABASE_V10/MACRODATABASE_V10_OFFICIAL.csv")
```

**Tiempo estimado:** 2-3 horas

---

## ⏱️ CRONOGRAMA TOTAL

| Fase | Tarea | Duración | Acumulado |
|------|-------|----------|-----------|
| **DECISIÓN** | Definir países África | 30 min | 0.5 hrs |
| **FASE 1** | Descargar WDI (7 países) | 30 min | 1 hr |
| **FASE 2.1** | Verificar/descargar BACI (ND) | 2-3 hrs | 4 hrs |
| **FASE 2.2** | Completar CH (4 vars) | 2-3 hrs | 7 hrs |
| **FASE 2.3** | Completar SMC (5 vars) | 4-6 hrs | 13 hrs |
| **FASE 3** | Construir dimensiones (7 países) | 14-21 hrs | 34 hrs |
| **FASE 4** | Calcular SDI Cat1 + Cat2 | 3-4 hrs | 38 hrs |
| **FASE 5** | Integrar MACRODATABASE V10 | 2-3 hrs | 41 hrs |
| **TEST** | Validación + comparaciones | 3-4 hrs | 45 hrs |
| **TOTAL** | | **~45 horas** | **~6 días** |

---

## 📋 PLAN DE EJECUCIÓN (6 DÍAS)

### DÍA 1 (HOY - 30 Marzo)
**Objetivo:** Decisiones + Setup + WDI

- [ ] **10:00-10:30** - Decidir países África (¿4? ¿2? ¿solo Nigeria?)
- [ ] **10:30-11:00** - Descargar WDI para países objetivo
- [ ] **11:00-13:00** - Verificar cobertura BACI/WITS (ND feasibility)
- [ ] **14:00-17:00** - Descargar KAOPEN + FDI Regulation (SMC fáciles)
- [ ] **17:00-18:00** - Manual: SDR weights + Swap access (CH)

**Entregables Día 1:**
- `wdi_new_countries.csv`
- `baci_coverage_report.md` (¿qué países tienen ND?)
- `kaopen_expansion.csv`
- `fdi_regulation_expansion.csv`

---

### DÍA 2 (31 Marzo)
**Objetivo:** Completar CH + SMC downloads

- [ ] **09:00-12:00** - Descargar Garriga CBI + actualizar 2013-2023
- [ ] **13:00-16:00** - Construir Monetary Sovereignty (Ilzetzki-RR)
- [ ] **16:00-18:00** - IMF COFER para FX reserves share

**Entregables Día 2:**
- CH completo (5/5 variables) para 7 países
- SMC completo (7/7 variables) para 7 países

---

### DÍA 3 (1 Abril)
**Objetivo:** Construir dimensiones Vietnam + Indonesia

- [ ] **Todo el día** - Scripts `02_build_vietnam.R` + `03_build_indonesia.R`
- [ ] Calcular CD, FD, PD, TD, DD
- [ ] Calcular ND si BACI disponible
- [ ] Calcular ESR_v2, CH, SMC
- [ ] FD_adj, DD_adj

**Entregables Día 3:**
- `Vietnam_dimensions.csv` (6 dims SDI + ESR + CH + SMC)
- `Indonesia_dimensions.csv`

---

### DÍA 4 (2 Abril)
**Objetivo:** Construir dimensiones Rusia + África

- [ ] **Mañana** - `04_build_russia.R`
- [ ] **Tarde** - Scripts África (según países decididos)

**Entregables Día 4:**
- `Russia_dimensions.csv`
- `Nigeria_dimensions.csv` (si incluido)
- `Kenya_dimensions.csv` (si incluido)
- etc.

---

### DÍA 5 (3 Abril)
**Objetivo:** SDI v2.0 calculation + Integration

- [ ] **09:00-12:00** - Calcular SDI Cat1 (países con ND)
- [ ] **13:00-16:00** - Calcular SDI Cat2 (países sin ND)
- [ ] **16:00-18:00** - Script integración MACRODATABASE V10

**Entregables Día 5:**
- `SDI_v2.0_Cat1_expansion.csv`
- `SDI_v2.0_Cat2_expansion.csv`
- `MACRODATABASE_V10_OFFICIAL.csv` (42 → 49+ países)

---

### DÍA 6 (4 Abril)
**Objetivo:** Validación + Testing + Dashboard

- [ ] **09:00-12:00** - Validación cruzada Cat1 vs Cat2
- [ ] **13:00-15:00** - Comparar rankings V9 vs V10
- [ ] **15:00-17:00** - Actualizar frontend dashboard para V10
- [ ] **17:00-18:00** - Testing completo

**Entregables Día 6:**
- `SDI_v2.0_validation_report.md`
- `Rankings_comparison_V9_V10.csv`
- Dashboard actualizado con 49+ países

---

## ❓ DECISIONES REQUERIDAS HOY

### 1. ¿Cuántos países de África agregar?

**Opción A - Conservadora (2 países):**
- Nigeria (NGA)
- Kenya (KEN)
- **Esfuerzo:** ~20 horas menos

**Opción B - Moderada (4 países):**
- Nigeria, Kenya, Etiopía, Ghana
- **Esfuerzo:** Como planeado (~45 hrs)

**Opción C - Ambiciosa (8 países):**
- +Tanzania, Uganda, Senegal, Mozambique
- **Esfuerzo:** +15-20 horas (~60 hrs total)

### 2. ¿Implementar SDI Categoría 2?

**SÍ** → Permite incluir países sin ND completo
**NO** → Solo expandir donde ND sea factible

**Recomendación:** SÍ, con documentación clara de diferencias

### 3. ¿Completar CH y SMC o versiones parciales?

**Completo (5/5 CH, 7/7 SMC):**
- Pro: Rigor metodológico
- Contra: +10 horas trabajo

**Parcial (3/5 CH, 5/7 SMC):**
- Pro: Más rápido
- Contra: Inconsistencia con países actuales

**Recomendación:** Completo - ya tienes investigación de fuentes

---

## 🎯 RECOMENDACIÓN FINAL

**PLAN RECOMENDADO:**

1. **HOY:** Decidir 4 países África (Nigeria, Kenya, Etiopía, Ghana)
2. **Implementar SDI Categoría 2** para países sin ND
3. **Completar CH y SMC** (5/5 y 7/7)
4. **6 días trabajo** → MACRODATABASE V10 con 49 países
5. **Documentar claramente** Cat1 vs Cat2

**Resultado:**
- **42 → 49 países** (+17%)
- **África: 1 → 5 países** (+400%)
- **Asia: 6 → 8 países** (+33%)
- **Europa Oriental: 0 → 1** (Rusia)

---

**¿Empezamos con las decisiones HOY?**

