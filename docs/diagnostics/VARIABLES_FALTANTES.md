# 📋 VARIABLES FALTANTES - SDI v2.0 Versión Mínima

**Fecha**: Marzo 11, 2026
**Versión Actual**: MÍNIMA (9/20 variables descargadas - 45%)

---

## ✅ VARIABLES DESCARGADAS (9/20)

### ESR - 6/8 variables (75%)
| Variable | Fuente | Missing % | Serie | Estado |
|----------|--------|-----------|-------|--------|
| health_exp_pct_gdp | World Bank (SH.XPD.CHEX.GD.ZS) | 14.3% | 1996-2023 | ✅ |
| education_exp_pct_gdp | World Bank (SE.XPD.TOTL.GD.ZS) | 26.4% | 1996-2023 | ✅ |
| flfp_rate | World Bank (SL.TLF.CACT.FE.ZS) | 0.0% | 1996-2023 | ✅ |
| mmr_inverted | World Bank (SH.STA.MMRT) | 0.0% | 1996-2023 | ✅ |
| food_production_norm | World Bank (AG.PRD.FOOD.XD) | 3.9% | 1996-2023 | ✅ |
| slum_population_inverted | World Bank (EN.POP.SLUM.UR.ZS) | 65.1% | Esporádico | ✅ |

### CH - 1/5 variables (20%)
| Variable | Fuente | Missing % | Serie | Estado |
|----------|--------|-----------|-------|--------|
| fc_debt_ratio | World Bank (calculado) | 0.0% | 1996-2023 | ✅ |

### SMC - 2/7 variables (29%)
| Variable | Fuente | Missing % | Serie | Estado |
|----------|--------|-----------|-------|--------|
| mva_pct_gdp | World Bank (NV.IND.MANF.ZS) | 2.9% | 1996-2023 | ✅ |
| gfcf_public_pct_gdp | World Bank (NE.GDI.FTOT.ZS) × 0.20 | 0.3% | 1996-2023 | ✅ ⚠️ PROXY |

---

## ❌ VARIABLES FALTANTES (11/20)

### ESR - 2 variables faltantes

#### 1. social_prot_coverage
**¿Qué es?**: % población cubierta por programas de protección social

**Dónde buscar**:
- 🌐 **ILO Social Protection Database**: https://www.social-protection.org/gimi/WSPDB.action
- 📊 Cobertura: ~150 países
- 📅 Serie temporal: Variable por país (2000-presente típicamente)
- 💾 Formato: Requiere descarga manual o web scraping
- 📝 Indicador: "Effective coverage of social protection benefits (% of population)"

**Alternativas**:
- World Bank Aspire Database (social assistance)
- OECD Social Expenditure Database (solo OECD)

**Acción requerida**: Descarga manual de ILO SPD por país

---

#### 2. uhc_index_norm
**¿Qué es?**: Índice de cobertura de servicios de salud universal (0-100)

**Dónde buscar**:
- 🌐 **WHO Global Health Observatory**: https://www.who.int/data/gho/data/indicators/indicator-details/GHO/uhc-index-of-service-coverage
- 📊 Cobertura: ~180 países
- 📅 Serie temporal: 2000, 2005, 2010, 2015, 2017, 2019, 2021 (no anual)
- 💾 Formato: Descarga Excel desde WHO GHO
- 📝 Indicador: "UHC service coverage index (SDG 3.8.1)"

**Alternativas**:
- Usar health_exp_pct_gdp como proxy (ya tenemos)
- Excluir variable (índice ESR funciona con 6/8)

**Acción requerida**: Descarga manual WHO GHO o usar proxy

---

### CH - 4 variables faltantes

#### 3. swap_access
**¿Qué es?**: Acceso a líneas de swap de bancos centrales (0.0 = no, 0.5 = temporal, 1.0 = permanente)

**Dónde buscar**:
- 🏦 **Federal Reserve**: https://www.federalreserve.gov/monetarypolicy/bst_liquidityswaps.htm
  - Standing swap lines (permanent): CAN, GBR, JPN, CHE, ECB
  - Temporary facilities: Anunciados durante crisis (2008, 2020)
- 🇪🇺 **ECB**: Automático para Eurozone
- 🇨🇳 **PBOC**: Bilateral swap agreements (consultar announcements)

**Formato**: Codificación manual desde announcements oficiales
**Serie temporal**: Relativamente estable (pocos cambios)

**Acción requerida**: Codificar manualmente desde fuentes oficiales

---

#### 4. sdr_weight
**¿Qué es?**: Peso de la moneda en la canasta SDR del FMI (%)

**Dónde buscar**:
- 🌐 **IMF SDR Valuation**: https://www.imf.org/en/About/Factsheets/Sheets/2023/IMF-Special-Drawing-Right-SDR
- 📊 Cobertura: Solo 5 monedas (USD, EUR, JPY, GBP, CNY)
- 📅 Revisión: Cada 5 años (última 2022)
- 💾 Formato: Publicación IMF

**Pesos actuales (2023-2027)**:
- USD: 43.38%
- EUR: 29.31%
- CNY: 12.28%
- JPY: 7.59%
- GBP: 7.44%

**Acción requerida**: Codificar manualmente (valores estables por 5 años)

---

#### 5. fx_reserves_share
**¿Qué es?**: Participación de la moneda en reservas internacionales globales (%)

**Dónde buscar**:
- 🌐 **IMF COFER (Currency Composition of Official Foreign Exchange Reserves)**:
  - https://data.imf.org/?sk=E6A5F467-C14B-4AA8-9F6D-5A09EC4E62A4
- 📊 Cobertura: Datos agregados globales, NO por país emisor directo
- 📅 Serie temporal: Trimestral 1999-presente
- 💾 Formato: Descarga Excel/API

**Problema**: COFER reporta holdings agregados, no emisión por país
**Solución**: Usar shares globales como proxy (USD ~60%, EUR ~20%, etc.)

**Acción requerida**: Descargar COFER y asignar a países emisores

---

#### 6. sov_rating_norm
**¿Qué es?**: Rating crediticio soberano normalizado (S&P/Moody's/Fitch)

**Dónde buscar**:
- 📊 **Fuentes comerciales** (requieren suscripción):
  - S&P Global Ratings
  - Moody's Sovereign Ratings
  - Fitch Ratings

- 🎓 **Alternativas académicas**:
  - **Sovereign Credit Ratings Database** (varios papers académicos)
  - **Trading Economics**: https://tradingeconomics.com/country-list/rating (gratis, actualizado)
  - **OECD Sovereign Borrowing Outlook** (subset de países)

**Serie temporal**: Desde 1980s, actualización semestral/anual

**Acción requerida**:
- Opción A: Web scraping Trading Economics
- Opción B: Buscar dataset académico publicado
- Opción C: Codificar manualmente ratings actuales

---

### SMC - 5 variables faltantes

#### 7. public_emp_pct
**¿Qué es?**: Empleo público como % del empleo total

**Dónde buscar**:
- 🌐 **OECD.Stat - Government at a Glance**:
  - https://stats.oecd.org/
  - Dataset: "GOV" → "Public Sector Employment"
- 📊 Cobertura: ~35 países OECD
- 📅 Serie temporal: Variable (1995-2022)
- 💾 Formato: OECD R package o descarga CSV

**Código R**:
```r
library(OECD)
search_dataset("government employment")
public_emp <- get_dataset("GOV_2024")
```

**Para países NO-OECD**: ILO ILOSTAT tiene estimaciones parciales

**Acción requerida**: Descargar OECD.Stat (OECD) + buscar fuentes regionales (otros)

---

#### 8. cbi_inverted
**¿Qué es?**: Independencia del banco central invertida (1 - CBI, donde alto = más control estatal)

**Dónde buscar**:
- 🎓 **Garriga (2016) Dataset**: "Central Bank Independence in the World: A New Data Set"
  - Paper: International Interactions, Vol. 42, Issue 5
  - 📥 Descarga: Harvard Dataverse o author's website
  - 📊 Cobertura: ~180 países
  - 📅 Serie temporal: 1970-2012 (⚠️ desactualizado)
  - 💾 Formato: Stata .dta

**Actualización post-2012**: Requiere codificación manual de reformas legales

**Acción requerida**: Descargar Garriga dataset + actualizar manualmente 2013-2023

---

#### 9. kaopen_inverted
**¿Qué es?**: Apertura de cuenta de capital invertida (1 - KAOPEN, donde alto = más controles)

**Dónde buscar**:
- 🌐 **Chinn-Ito Index**:
  - http://web.pdx.edu/~ito/Chinn-Ito_website.htm
  - 📊 Cobertura: ~180 países
  - 📅 Serie temporal: 1970-2022
  - 💾 Formato: Excel descargable
  - 📝 Indicador: KAOPEN index (-1.86 a 2.44, normalizar)

**Actualización**: Autores actualizan anualmente

**Acción requerida**: Descargar Excel, importar a R, normalizar

---

#### 10. fdi_regulation_index
**¿Qué es?**: Índice de restricciones a IED (0 = abierto, 1 = cerrado)

**Dónde buscar**:
- 🌐 **OECD FDI Regulatory Restrictiveness Index**:
  - https://www.oecd.org/investment/fdiindex.htm
  - 📊 Cobertura: ~85 países (OECD + grandes economías)
  - 📅 Serie temporal: 1997-2023
  - 💾 Formato: Excel descargable o OECD.Stat

**Código R**:
```r
library(OECD)
fdi_reg <- get_dataset("FDI_RESTRICTIVENESS")
```

**Acción requerida**: Descargar OECD FDI Index

---

#### 11. monetary_sov_index
**¿Qué es?**: Soberanía monetaria compuesta (régimen cambiario, dolarización, etc.)

**Dónde buscar**:
- 🎓 **Ilzetzki, Reinhart & Rogoff (2019)**: "Exchange Arrangements Entering the 21st Century"
  - Paper: Quarterly Journal of Economics
  - 📥 Dataset: http://www.carmenreinhart.com/data/
  - 📊 Cobertura: ~180 países
  - 📅 Serie temporal: 1946-2016 (actualizado periódicamente)
  - 💾 Formato: Excel
  - 📝 Variable: Fine classification of exchange rate regimes (1-15)

**Componentes adicionales**:
- Dolarización oficial: IMF AREAER (Annual Report on Exchange Arrangements)
- Convertibilidad: Mismo Ilzetzki-Reinhart-Rogoff

**Acción requerida**: Descargar Ilzetzki-RR + construir índice compuesto

---

## 📊 RESUMEN DE ACCIONES

### Prioridad ALTA (necesarias para índices funcionales)

| Variable | Fuente | Dificultad | Tiempo estimado |
|----------|--------|------------|-----------------|
| kaopen_inverted | Chinn-Ito (web) | 🟢 Fácil | 15 min |
| fdi_regulation | OECD.Stat | 🟢 Fácil | 30 min |
| cbi_inverted | Garriga (dataset) | 🟡 Media | 1 hora |
| public_emp_pct | OECD.Stat | 🟡 Media | 1 hora |
| monetary_sov | Ilzetzki-RR | 🟡 Media | 2 horas |

### Prioridad MEDIA (mejoran cobertura)

| Variable | Fuente | Dificultad | Tiempo estimado |
|----------|--------|------------|-----------------|
| swap_access | Fed/ECB/PBOC | 🟢 Fácil | 1 hora (manual) |
| sdr_weight | IMF | 🟢 Fácil | 30 min (manual) |
| fx_reserves_share | IMF COFER | 🟡 Media | 1 hora |
| sov_rating | Trading Economics | 🟡 Media | 2 horas (scraping) |

### Prioridad BAJA (opcional)

| Variable | Fuente | Dificultad | Tiempo estimado |
|----------|--------|------------|-----------------|
| social_prot_coverage | ILO SPD | 🔴 Difícil | 3-4 horas (manual) |
| uhc_index | WHO GHO | 🟡 Media | 1 hora (Excel manual) |

---

## 🎯 ESTRATEGIA RECOMENDADA

### PASO 1: Calcular índices parciales con 9 variables actuales
- Ver qué tan útiles son ESR (6/8), CH (1/5), SMC (2/7)
- Identificar cuáles variables faltantes son críticas

### PASO 2: Agregar datasets académicos fáciles (VERSIÓN EXPANDIDA)
- ✅ Descargar Chinn-Ito KAOPEN (15 min)
- ✅ Descargar OECD FDI Regulation (30 min)
- ✅ Descargar Garriga CBI (1 hora)
- → Esto lleva SMC a 5/7 (71%)

### PASO 3: Decidir sobre variables que requieren codificación manual
- ¿Vale la pena codificar swap_lines/sdr_weight manualmente?
- ¿O los índices funcionan sin ellas?

### PASO 4: Evaluar necesidad de variables con descarga difícil
- social_prot, uhc pueden excluirse o usar proxies

---

## 📁 ARCHIVOS GENERADOS

- ✅ `data/input/consolidated_v1_minima.csv` - 9 variables descargadas
- ✅ `PLAN_DESCARGA_DATOS_REALES.md` - Plan general
- ✅ `VARIABLES_FALTANTES.md` - Este documento

**Próximo paso**: Calcular índices parciales o expandir a versión completa.
