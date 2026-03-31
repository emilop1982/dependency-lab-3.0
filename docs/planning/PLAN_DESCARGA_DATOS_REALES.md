# PLAN DE DESCARGA DE DATOS REALES - SDI v2.0
**Fecha**: Marzo 10, 2026
**Principio**: Solo datos descargables de APIs oficiales o datasets académicos verificables

---

## 🎯 OBJETIVO
Construir SDI v2.0 con **datos 100% reales y constatables**, descargando paso a paso.

---

## 📊 FASE 1: Variables World Bank (Ya sabemos que funcionan)

### ESR - 6 variables descargables ✅

| Variable | Indicador WDI | API | Serie Temporal | Notas |
|----------|---------------|-----|----------------|-------|
| health_exp_pct_gdp | SH.XPD.CHEX.GD.ZS | wbstats | 1996-2023 | ✅ Funciona |
| education_exp_pct_gdp | SE.XPD.TOTL.GD.ZS | wbstats | 1996-2023 | ✅ Funciona |
| flfp_rate | SL.TLF.CACT.FE.ZS | wbstats | 1996-2023 | ✅ Funciona |
| mmr_inverted | SH.STA.MMRT | wbstats | 1996-2023 | ✅ Funciona |
| food_production | AG.PRD.FOOD.XD | wbstats | 1996-2023 | ✅ Funciona |
| slum_population | EN.POP.SLUM.UR.ZS | wbstats | Esporádico | ✅ Funciona (65% missing) |

**Excluidas**:
- ❌ social_prot_coverage - No existe en WDI
- ❌ uhc_index - Archivado en WDI

### CH - 1 variable descargable ✅

| Variable | Indicadores WDI | API | Serie Temporal | Notas |
|----------|----------------|-----|----------------|-------|
| fc_debt_ratio | DT.DOD.DECT.CD, GC.DOD.TOTL.GD.ZS, NY.GDP.MKTP.CD | wbstats | 1996-2023 | ✅ Funciona |

**NO descargables de WDI**:
- ❌ swap_access - Solo anuncios Fed/ECB/PBOC
- ❌ sdr_weight - Solo IMF publications
- ❌ fx_reserves_share - COFER no tiene API pública simple
- ❌ sov_rating - S&P no tiene API pública

### SMC - 2 variables descargables ✅

| Variable | Indicador WDI | API | Serie Temporal | Notas |
|----------|--------------|-----|----------------|-------|
| mva_pct_gdp | NV.IND.MANF.ZS | wbstats | 1996-2023 | ✅ Funciona |
| gfcf_total | NE.GDI.FTOT.ZS | wbstats | 1996-2023 | ✅ (proxy: 20% = público) |

**NO descargables de WDI**:
- ❌ public_emp_pct
- ❌ cbi_inverted
- ❌ kaopen_inverted
- ❌ fdi_regulation
- ❌ monetary_sov

---

## 📊 FASE 2: Datasets Académicos Descargables

### KAOPEN - Chinn-Ito Capital Account Openness Index

**Fuente**: http://web.pdx.edu/~ito/Chinn-Ito_website.htm
- ✅ Dataset público descargable (Excel/Stata)
- ✅ Serie temporal 1970-2022
- ✅ ~180 países
- 📥 Método: Descarga manual, importar a R

### CBI - Garriga Central Bank Independence Index

**Fuente**: Garriga, A. C. (2016). "Central Bank Independence in the World: A New Data Set"
- ✅ Dataset académico descargable
- ⚠️ Serie temporal: 1970-2012 (desactualizado)
- ✅ ~180 países
- 📥 Método: Descargar desde Harvard Dataverse o paper appendix

### FDI Regulation - OECD FDI Restrictiveness Index

**Fuente**: https://www.oecd.org/investment/fdiindex.htm
- ✅ Dataset OECD descargable (Excel)
- ✅ Serie temporal 1997-2023
- ⚠️ Solo ~85 países (principalmente OECD + grandes economías)
- 📥 Método: OECD.Stat API o descarga Excel

---

## 📊 FASE 3: Datos OECD.Stat (API disponible)

### Public Employment

**Fuente**: OECD.Stat - Public Sector Employment
- ✅ API disponible: OECD package en R
- ✅ Serie temporal variable por país
- ⚠️ Solo ~35 países OECD
- 📥 Método: OECD R package

**Query example**:
```r
library(OECD)
dataset <- "GOV_2024"
public_emp <- get_dataset("GOV_2024", filter = "PUBLIC_EMPLOYMENT")
```

---

## 📊 FASE 4: Variables NO Descargables (Decisión requerida)

### swap_access
- Fuente: Fed Standing Swap Lines + ECB + PBOC
- Datos: Anuncios oficiales (no API)
- **Opción A**: Codificar manualmente desde announcements
- **Opción B**: Excluir

### sdr_weight
- Fuente: IMF SDR Review
- Datos: Publicaciones cada 5 años
- **Opción A**: Codificar manualmente (cambia poco)
- **Opción B**: Excluir

### fx_reserves_share (COFER)
- Fuente: IMF COFER database
- ⚠️ COFER tiene datos agregados, no por moneda de cada país
- **Opción A**: Descargar COFER agregado y estimar
- **Opción B**: Excluir

### sov_rating
- Fuente: S&P, Moody's, Fitch
- Datos: Comerciales (no API pública)
- **Opción A**: Buscar fuentes académicas con históricos
- **Opción B**: Usar proxy (spreads soberanos de Bloomberg?)
- **Opción C**: Excluir

### monetary_sov_index
- Fuente: Compuesto (dolarización, régimen cambiario, etc.)
- **Opción A**: Calcular desde Ilzetzki-Reinhart-Rogoff exchange rate classifications
- **Opción B**: Excluir

---

## 🎯 ESTRATEGIA RECOMENDADA: Construcción Incremental

### VERSIÓN MÍNIMA (Solo World Bank)
**9 variables** (6 ESR + 1 CH + 2 SMC)
- ✅ 100% descargables
- ✅ Serie temporal completa
- ⚠️ CH muy incompleto (solo 1/5)
- ⚠️ SMC muy incompleto (solo 2/7)

### VERSIÓN EXPANDIDA (WB + Datasets Académicos)
**12 variables** (+KAOPEN, +CBI, +FDI Regulation)
- ✅ Descargables de fuentes oficiales
- ✅ Serie temporal (algunos más corta)
- ⚠️ Cobertura geográfica variable

### VERSIÓN COMPLETA (+ Codificación Manual Verificable)
**17-20 variables** (+ swap/SDR/rating/monetary_sov)
- ⚠️ Requiere codificación manual
- ✅ Pero basada en fuentes verificables documentadas
- ⚠️ Temporal puede ser constante en algunos casos

---

## 📝 PRÓXIMOS PASOS

**PASO 1**: Descargar VERSIÓN MÍNIMA (9 vars World Bank)
- Ejecutar scripts descarga WB
- Calcular índices parciales
- Ver qué tan útil es con solo estas variables

**PASO 2**: Descargar datasets académicos (KAOPEN, CBI, FDI)
- Descargar Excel/Stata files
- Importar a R
- Integrar con datos WB

**PASO 3**: Decidir sobre variables no-descargables
- ¿Vale la pena codificar manualmente swap/SDR/rating?
- ¿O el índice funciona sin ellas?

**PASO 4**: Documentar TODAS las fuentes
- Crear diccionario de variables con URLs
- Fecha de descarga
- Limitaciones conocidas

---

## ❓ PREGUNTAS PARA EL USUARIO

1. **¿Empezamos con VERSIÓN MÍNIMA (9 vars WB)?**
   - Más rápido, 100% verificable
   - Índices parciales pero funcionales

2. **¿O queremos VERSIÓN EXPANDIDA con datasets académicos?**
   - Más completo
   - Requiere descargas manuales de Excel/Stata

3. **¿Cuánto peso teórico tienen las variables no-descargables?**
   - ¿CH funciona sin swap_lines/sdr_weight?
   - ¿SMC funciona sin public_emp/kaopen?

