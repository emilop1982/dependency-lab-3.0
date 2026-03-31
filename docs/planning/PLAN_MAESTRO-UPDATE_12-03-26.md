# 📊 PLAN MAESTRO SDI v2.0 - UPDATE 12-03-26

**Proyecto**: Dependency Lab 3.0
**Objetivo**: Actualizar SDI 1.5 → SDI 2.0 con expansión geográfica y nuevas dimensiones
**Fecha Update**: Marzo 12, 2026
**Estado General**: FASE 1 COMPLETADA | FASE 1.5 PENDIENTE | FASES 2-9 PENDIENTES

---

## 📋 ÍNDICE

1. [Resumen Ejecutivo](#resumen-ejecutivo)
2. [Arquitectura SDI v2.0](#arquitectura-sdi-v20)
3. [COMPLETADO: FASE 1 - Base ESR](#completado-fase-1---base-esr)
4. [PENDIENTE: FASE 1.5 - Análisis Estadístico ESR](#pendiente-fase-15---análisis-estadístico-esr)
5. [PENDIENTE: FASE 2 - Base CH](#pendiente-fase-2---base-ch)
6. [PENDIENTE: FASE 3 - Base SMC](#pendiente-fase-3---base-smc)
7. [PENDIENTE: FASE 4-9 - Integración y Consolidación](#pendiente-fases-4-9)
8. [Cronograma y Esfuerzos](#cronograma-y-esfuerzos)
9. [Archivos Generados](#archivos-generados)

---

## 🎯 RESUMEN EJECUTIVO

### Avance Global: 20% Completado

| Fase | Estado | Progreso | Esfuerzo Invertido | Esfuerzo Pendiente |
|------|--------|----------|-------------------|-------------------|
| **FASE 1**: ESR Base | ✅ COMPLETA | 100% | 2h | 0h |
| **FASE 1.5**: Análisis ESR | ⏳ PENDIENTE | 0% | 0h | 1h |
| **FASE 2**: CH Base | ⏳ PENDIENTE | 20% | 0h | 2.5-4.5h |
| **FASE 3**: SMC Base | ⏳ PENDIENTE | 29% | 0h | 5-6h |
| **FASE 4**: ESR→DD_adj | ⏳ PENDIENTE | 0% | 0h | 1h |
| **FASE 5**: CH→FD_adj | ⏳ PENDIENTE | 0% | 0h | 1h |
| **FASE 6**: SDI v2.0 | ⏳ PENDIENTE | 0% | 0h | 2h |
| **FASE 7**: MACRODATABASE | ⏳ PENDIENTE | 0% | 0h | 2h |
| **FASE 8**: SUPPORT_DATA | ⏳ PENDIENTE | 0% | 0h | 1h |
| **FASE 9**: Dashboard | ⏳ PENDIENTE | 0% | 0h | 3-5h |
| **TOTAL** | | **20%** | **2h** | **18-24h** |

---

## 🏗️ ARQUITECTURA SDI v2.0

### Concepto Central

**SDI v2.0 = PCA (CD, FD_adj, PD, TD, ND, DD_adj)**

Donde:
- **FD_adj** = FD × (1 + 0.5 × (1 - CH))  ← Ajustado por Currency Hierarchy
- **DD_adj** = DD × (1 + 0.5 × (1 - ESR)) ← Ajustado por Expanded Social Reproduction

### Dimensiones SDI v2.0 (6)

| Dimensión | Nombre | Origen | Estado |
|-----------|--------|--------|--------|
| **CD** | Commercial Dependency | SDI 1.5 | ✅ Existe |
| **FD_adj** | Financial Dep. Adjusted | SDI 1.5 + **CH** | ⏳ Requiere CH |
| **PD** | Productive Dependency | SDI 1.5 | ✅ Existe |
| **TD** | Technological Dependency | SDI 1.5 | ✅ Existe |
| **ND** | Network Dependency | SDI 1.5 | ✅ Existe |
| **DD_adj** | Distributive Dep. Adjusted | SDI 1.5 + **ESR** | ⏳ Requiere ESR ✅ |

### Dimensiones Auxiliares (Nuevas)

| Dimensión | Variables | Propósito | Estado |
|-----------|-----------|-----------|--------|
| **ESR** | 5/8 | Ajustar DD → DD_adj | ✅ COMPLETA |
| **CH** | 1/5 | Ajustar FD → FD_adj | ⏳ 20% |
| **SMC** | 2/7 | Futura integración | ⏳ 29% |

---

## ✅ COMPLETADO: FASE 1 - Base ESR

### Objetivo
Construir base de datos **ESR (Expanded Social Reproduction)** con variables de gasto social y provisión estatal.

### Estado: ✅ COMPLETADA (100%)

**Fecha finalización**: Marzo 12, 2026
**Esfuerzo invertido**: 2 horas
**Cobertura**: 42 países, 1996-2023 (1,176 observaciones)

---

### Variables ESR Construidas (5/8)

#### Variable 1: health_exp_pct_gdp ✅
**Definición**: Gasto en salud como % del PIB
**Fuente primaria**: World Bank (SH.XPD.CHEX.GD.ZS)
**Fuente secundaria**: UNESCO (via Our World in Data)
**Método descarga**: `wbstats` R package + CSV OWID
**Cobertura**: 1,008/1,176 observaciones válidas (85.7%)
**Missing**: 14.3%
**Archivo**: `data/input/ESR/health_exp.csv`

---

#### Variable 2: education_exp_pct_gdp ✅
**Definición**: Gasto en educación como % del PIB
**Fuente primaria**: World Bank (SE.XPD.TOTL.GD.ZS)
**Fuente secundaria**: UNESCO (via Our World in Data)
**Método descarga**: `wbstats` R package + CSV OWID
**Cobertura**: 984/1,176 observaciones válidas (83.7%)
**Missing**: 16.3%
**Mejora con UNESCO**: WB solo 865 obs → WB+UNESCO 984 obs (+119)
**Archivo**: `data/input/ESR/education_exp_combined.csv`

**Nota crítica**: USA, Australia, Francia reportan a OECD/UNESCO, no a WB directamente. Solución: Our World in Data (UNESCO) mejoró cobertura de 64.5% → 74.2% observaciones completas.

---

#### Variable 3: flfp_rate ✅
**Definición**: Tasa de participación laboral femenina (%)
**Fuente**: World Bank (SL.TLF.CACT.FE.ZS)
**Método descarga**: `wbstats` R package
**Cobertura**: 1,176/1,176 observaciones válidas (100%)
**Missing**: 0%
**Archivo**: `data/input/ESR/flfp.csv`

---

#### Variable 4: mmr_inverted ✅
**Definición**: Mortalidad materna invertida (1 - mmr/max)
**Fuente**: World Bank (SH.STA.MMRT) - Maternal mortality ratio
**Método descarga**: `wbstats` R package
**Transformación**: Invertida para que mayor valor = mejor
**Cobertura**: 1,176/1,176 observaciones válidas (100%)
**Missing**: 0%
**Archivo**: `data/input/ESR/mmr.csv`

---

#### Variable 5: food_production_norm ✅
**Definición**: Índice producción alimentos normalizado
**Fuente**: World Bank (AG.PRD.FOOD.XD) - Food production index (2014-2016=100)
**Método descarga**: `wbstats` R package
**Transformación**: Normalizado index/200, capped at 1.0
**Cobertura**: 1,130/1,176 observaciones válidas (96.1%)
**Missing**: 3.9%
**Archivo**: `data/input/ESR/food_production.csv`

---

### Variables ESR NO Incluidas (3/8)

#### Variable 6: slum_population_inverted ❌ → SUPPORT_DATA
**Definición**: % población urbana SIN slums (100 - slum%)
**Fuente**: World Bank (EN.POP.SLUM.UR.ZS)
**Descargada**: ✅ Sí
**Problema**: Datos esporádicos (65.1% missing)
**Razón exclusión**: Series no anuales, solo cada 5-10 años
**Destino**: `SUPPORT_DATA.md` - Para fundamentación papers, no índices
**Archivo**: `data/input/ESR/slums.csv`

---

#### Variable 7: social_prot_coverage ❌ NO DESCARGADA
**Definición**: % población con cobertura protección social
**Fuente**: ILO Social Protection Database
**Estado**: NO descargada
**Razón**: Requiere descarga manual país por país (3-4 horas)
**Prioridad**: BAJA - No crítica para ESR funcional
**Decisión**: Pospuesta

---

#### Variable 8: uhc_index_norm ❌ NO DESCARGADA
**Definición**: Índice cobertura servicios salud universal (SDG 3.8.1)
**Fuente**: WHO Global Health Observatory
**Estado**: NO descargada
**Razón**: Descarga manual, serie limitada (2000, 2005, 2010, 2015, 2017, 2019, 2021)
**Proxy disponible**: health_exp_pct_gdp ya incluida
**Prioridad**: BAJA
**Decisión**: Pospuesta

---

### Archivo ESR Final

**Ubicación**: `data/processed/ESR.csv`

**Estructura**:
```csv
iso3, country, year, health_exp_pct_gdp, education_exp_pct_gdp,
flfp_rate, mmr_inverted, food_production_norm
```

**Dimensiones**: 1,176 filas × 8 columnas
**Países**: 42
**Período**: 1996-2023 (28 años)
**Observaciones completas**: 873/1,176 (74.2%)

---

### Cobertura por País (Resumen)

**Países con mejor cobertura (82.1% - 23/28 años completos)**:
- Argentina, Australia, Austria, Bélgica, Suiza, Alemania, Dinamarca, España, Finlandia, Francia, UK, Italia, Japón, Países Bajos, Noruega, Suecia, USA (16 países)

**Países con cobertura media (67-79%)**:
- Brasil, Canadá, Chile, China, Colombia, Costa Rica, India, Indonesia, Irlanda, Corea, Malasia, México, Perú, Filipinas, Paraguay, Rusia, Sudáfrica, Tailandia, Uruguay (19 países)

**Países con cobertura baja (<60%)**:
- Bolivia (75%), Ecuador (53.6%), Egipto (50%), Nueva Zelanda (53.6%), Turquía (53.6%), Vietnam (53.6%) (6 países)

**País con peor cobertura**: Corea (35.7%) - Problema con education data

---

### Archivos Generados FASE 1

```
data/input/ESR/
├── health_exp.csv                       # WB health data
├── education_exp.csv                    # WB education data (original)
├── education_exp_owid.csv              # UNESCO education data
├── education_exp_combined.csv          # WB + UNESCO merged
├── flfp.csv                            # Female labor force
├── mmr.csv                             # Maternal mortality
├── food_production.csv                 # Food production index
└── slums.csv                           # Slums (→ SUPPORT_DATA)

data/processed/
├── ESR.csv                             # ✅ BASE ESR FINAL
├── ESR_variable_coverage.csv           # Reporte missing por variable
├── ESR_country_coverage.csv            # Reporte missing por país
├── ESR_temporal_coverage.csv           # Reporte missing por año
└── ESR_completeness_by_country_v2.csv  # % años completos por país

SUPPORT_DATA.md                          # Documentación slums
RESUMEN_MEJORA_EDUCATION.md             # Documentación mejora education
PROBLEMA_EDUCATION_DATA.md              # Diagnóstico problema education
```

---

## ⏳ PENDIENTE: FASE 1.5 - Análisis Estadístico ESR

### Objetivo
Análisis estadístico completo y detallado de la variable ESR antes de continuar con CH/SMC.

### Estado: ⏳ PENDIENTE (0%)

**Esfuerzo estimado**: 1 hora
**Prioridad**: ALTA (antes de FASE 2)

---

### Tareas FASE 1.5

#### 1. Calcular Índice ESR Normalizado [0,1]

**Fórmula**:
```r
ESR_index = (health_norm + education_norm + flfp_norm +
             mmr_norm + food_norm) / 5
```

**Normalización Min-Max**:
```r
variable_norm = (variable - min(variable)) / (max(variable) - min(variable))
```

---

#### 2. Estadísticas Descriptivas Globales

- Media, mediana, desviación estándar
- Percentiles (Q25, Q50, Q75, P10, P90)
- Mínimo y máximo
- Coeficiente de variación
- Distribución por quintiles

---

#### 3. Estadísticas por País

Para cada uno de los 42 países:
- ESR promedio temporal (1996-2023)
- Tendencia temporal (¿aumenta/disminuye?)
- Volatilidad (SD temporal)
- Años con datos completos
- Ranking global

---

#### 4. Estadísticas por Año

Para cada año (1996-2023):
- ESR promedio cross-country
- Dispersión entre países
- Convergencia/divergencia temporal

---

#### 5. Análisis por Componente

Para cada variable (health, education, flfp, mmr, food):
- Contribución al ESR
- Correlación con ESR total
- Países outliers por componente

---

#### 6. Análisis Geográfico/Regional

- ESR promedio por región:
  - Europa Occidental
  - América Latina
  - Asia
  - OECD vs NO-OECD
  - Desarrollados vs Emergentes

---

#### 7. Análisis Temporal

- Evolución ESR 1996-2023
- Períodos de mejora/deterioro
- Impacto crisis (2008, 2020 COVID)

---

#### 8. Cobertura Detallada

**Por país**:
- Años con datos completos
- Años con missing parcial (¿qué variable falta?)
- % cobertura temporal

**Por período**:
- Missing por década (1996-2005, 2006-2015, 2016-2023)
- Tendencia cobertura (¿mejora con el tiempo?)

---

#### 9. Casos Especiales

**Identificar**:
- Países con ESR consistentemente alto (>0.8)
- Países con ESR consistentemente bajo (<0.4)
- Países con mayor variabilidad temporal
- Países con tendencias claras (mejora/deterioro)

---

### Script R a Crear

**Archivo**: `scripts/analyze_ESR_complete.R`

**Outputs**:
1. `data/processed/ESR_with_index.csv` - ESR con índice calculado
2. `data/processed/ESR_statistics_global.csv` - Stats globales
3. `data/processed/ESR_statistics_by_country.csv` - Stats por país
4. `data/processed/ESR_statistics_by_year.csv` - Stats por año
5. `data/processed/ESR_component_analysis.csv` - Análisis componentes
6. `reports/ESR_ANALISIS_COMPLETO.md` - Reporte Markdown completo
7. `reports/ESR_COBERTURA_DETALLADA.md` - Reporte cobertura

---

### Visualizaciones Recomendadas (Opcional)

Si hay tiempo:
- Distribución ESR (histograma)
- Evolución temporal por país (líneas)
- Mapa de calor cobertura (países × años)
- Box plots por región

---

## ⏳ PENDIENTE: FASE 2 - Base CH (Currency Hierarchy)

### Objetivo
Completar base de datos **CH** con variables de jerarquía monetaria internacional.

### Estado: ⏳ PENDIENTE (20%)

**Esfuerzo invertido**: 0 horas
**Esfuerzo pendiente**: 2.5-4.5 horas
**Prioridad**: ALTA

---

### Variables CH (5 total)

#### Variable 1: fc_debt_ratio ✅ COMPLETA
**Definición**: Ratio deuda externa / deuda total
**Fuente**: World Bank (cálculo de DT.DOD.DECT.CD, GC.DOD.TOTL.GD.ZS, NY.GDP.MKTP.CD)
**Método**: Descargado y calculado
**Fórmula**: external_debt_usd / (external_debt_usd + gov_debt_usd)
**Cobertura**: 1,176/1,176 (100%)
**Missing**: 0%
**Archivo**: `data/input/CH/fc_debt.csv`

**Estado**: ✅ Completa

---

#### Variable 2: swap_access ⏳ PENDIENTE
**Definición**: Acceso a líneas de swap de bancos centrales (0.0 / 0.5 / 1.0)
**Fuente**: Federal Reserve, ECB, PBOC announcements
**Método**: Codificación manual

**Valores**:
- **1.0** - Standing swap lines permanentes:
  - USA (Fed)
  - Eurozone (ECB)
  - UK (Bank of England)
  - Japan (BoJ)
  - Switzerland (SNB)
  - Canada (BoC)

- **0.5** - Temporal facilities (activadas durante crisis):
  - Crisis 2008: BRA, MEX, KOR, SGP
  - Crisis 2020: BRA, MEX, AUS, NZL, KOR, SGP, etc.
  - Asignar 0.5 si tuvo acceso temporal alguna vez

- **0.0** - Sin acceso:
  - Resto de países

**Serie temporal**: Relativamente constante (cambios solo en crisis)

**Esfuerzo**: 1 hora (investigar announcements + codificar)

**Archivo destino**: `data/input/CH/swap_access.csv`

**Estado**: ⏳ Pendiente

---

#### Variable 3: sdr_weight ⏳ PENDIENTE
**Definición**: Peso de la moneda en la canasta SDR del FMI (%)
**Fuente**: IMF SDR Valuation
**URL**: https://www.imf.org/en/About/Factsheets/Sheets/2023/IMF-Special-Drawing-Right-SDR
**Método**: Codificación manual

**Valores fijos (2023-2027)**:
- USD (USA): 43.38%
- EUR (Eurozone): 29.31%
  - AUT, BEL, DEU, ESP, FIN, FRA, IRL, ITA, NLD: 29.31% cada uno
- CNY (China): 12.28%
- JPY (Japan): 7.59%
- GBP (UK): 7.44%
- Resto: 0%

**Serie temporal**: Constante por 5 años (última revisión 2022, próxima 2027)

**Esfuerzo**: 30 minutos

**Archivo destino**: `data/input/CH/sdr_weight.csv`

**Estado**: ⏳ Pendiente

---

#### Variable 4: fx_reserves_share ⏳ PENDIENTE
**Definición**: Participación de la moneda en reservas internacionales globales (%)
**Fuente**: IMF COFER (Currency Composition of Official Foreign Exchange Reserves)
**URL**: https://data.imf.org/?sk=E6A5F467-C14B-4AA8-9F6D-5A09EC4E62A4
**Método**: Descarga Excel + asignación a países emisores

**Valores aproximados** (Q4 2023):
- USD: ~60%
- EUR: ~20%
- JPY: ~6%
- GBP: ~5%
- CNY: ~3%
- AUD: ~2%
- CAD: ~2%
- CHF: ~0.2%
- Otros: ~2%

**Serie temporal**: Trimestral 1999-2023, usar Q4 de cada año

**Problema**: COFER reporta agregados globales, NO por país emisor directo

**Solución**: Asignar shares globales a países emisores de cada moneda

**Esfuerzo**: 1 hora (descarga + procesamiento)

**Archivo destino**: `data/input/CH/fx_reserves_share.csv`

**Estado**: ⏳ Pendiente

---

#### Variable 5: sov_rating_norm ⏳ OPCIONAL
**Definición**: Rating crediticio soberano normalizado [0,1]
**Fuente**: S&P, Moody's, Fitch (comercial) o Trading Economics (gratis)
**Método**: Web scraping o dataset académico

**Ratings S&P** (ejemplo):
- AAA: 1.00
- AA+: 0.95
- AA: 0.90
- ...
- D: 0.00

**Problema**: Fuentes comerciales requieren suscripción

**Alternativas**:
- Trading Economics (web scraping 2 horas)
- Datasets académicos publicados
- Excluir variable (CH funciona con 4/5)

**Decisión recomendada**: ❌ EXCLUIR - CH 4/5 suficiente

**Esfuerzo**: 2 horas (si se incluye)

**Estado**: ⏳ Opcional - NO prioritaria

---

### Archivo CH Final

**Ubicación**: `data/processed/CH.csv`

**Estructura**:
```csv
iso3, country, year, fc_debt_ratio, swap_access, sdr_weight,
fx_reserves_share, [sov_rating_norm]
```

**Dimensiones**: 1,176 filas × 7-8 columnas
**Países**: 42
**Período**: 1996-2023

---

### Esfuerzo FASE 2

| Tarea | Esfuerzo | Prioridad |
|-------|----------|-----------|
| swap_access | 1h | ALTA |
| sdr_weight | 30min | ALTA |
| fx_reserves_share | 1h | ALTA |
| sov_rating_norm | 2h | BAJA (opcional) |
| **TOTAL** | **2.5-4.5h** | |

---

## ⏳ PENDIENTE: FASE 3 - Base SMC (State Mediating Capacity)

### Objetivo
Completar base de datos **SMC** con variables de capacidad estatal de mediación económica.

### Estado: ⏳ PENDIENTE (29%)

**Esfuerzo invertido**: 0 horas
**Esfuerzo pendiente**: 5-6 horas
**Prioridad**: ALTA

---

### Variables SMC (7 total)

#### Variable 1: mva_pct_gdp ✅ COMPLETA
**Definición**: Valor agregado manufactura como % del PIB
**Fuente**: World Bank (NV.IND.MANF.ZS)
**Método**: `wbstats` R package
**Cobertura**: 1,142/1,176 (97.1%)
**Missing**: 2.9%
**Archivo**: `data/input/SMC/mva.csv`

**Estado**: ✅ Completa

---

#### Variable 2: gfcf_public_pct_gdp ✅ COMPLETA (pero PROXY)
**Definición**: Inversión pública bruta como % del PIB
**Fuente**: World Bank (NE.GDI.FTOT.ZS) - Formación bruta capital fijo total
**Método**: `wbstats` R package
**Transformación**: PROXY = 20% de GFCF total (no es dato real)
**Cobertura**: 1,172/1,176 (99.7%)
**Missing**: 0.3%
**Archivo**: `data/input/SMC/gfcf_public.csv`

**Problema**: Es PROXY, no dato real de inversión pública

**Posible mejora futura**:
- OECD National Accounts - Government investment
- IMF Government Finance Statistics
- Esfuerzo: 2 horas
- Cobertura: ~35 países OECD

**Estado**: ✅ Completa (con limitación)

---

#### Variable 3: public_emp_pct ⏳ PENDIENTE
**Definición**: Empleo público como % del empleo total
**Fuente**: OECD.Stat - Government at a Glance
**URL**: https://stats.oecd.org/
**Dataset**: GOV - Public Sector Employment
**Método**: OECD R package o descarga manual

**Cobertura esperada**: ~35 países OECD

**Problema**: NO-OECD sin datos (IND, CHN, BRA, RUS, etc.)

**Alternativa NO-OECD**:
- ILO ILOSTAT (estimaciones parciales)
- Fuentes nacionales (difícil)

**Decisión**:
- Descargar OECD (30 min)
- Buscar ILO para NO-OECD (30 min adicionales)
- Aceptar missing para países sin datos

**Esfuerzo**: 1 hora

**Archivo destino**: `data/input/SMC/public_emp.csv`

**Estado**: ⏳ Pendiente

---

#### Variable 4: cbi_inverted ⏳ PENDIENTE
**Definición**: Independencia del banco central invertida (1 - CBI)
Mayor valor = Más control estatal sobre banco central
**Fuente**: Garriga (2016) Central Bank Independence Index
**Paper**: "Central Bank Independence in the World: A New Data Set", International Interactions
**URL**: Harvard Dataverse o author's website
**Método**: Descarga dataset (.dta Stata) + importar a R

**Cobertura**: ~180 países, 1970-2012

**Problema**: Dataset termina en 2012 (desactualizado 11 años)

**Opciones**:
1. Usar datos 2012 como constante 2012-2023 (no ideal)
2. Actualizar manualmente reformas legales importantes 2013-2023 (difícil)
3. Usar solo período 1996-2012 (17 años), missing 2013-2023

**Decisión recomendada**: Opción 3 (usar hasta 2012, missing después)

**Esfuerzo**: 1 hora (descarga + importación + transformación)

**Archivo destino**: `data/input/SMC/cbi_inverted.csv`

**Estado**: ⏳ Pendiente

---

#### Variable 5: kaopen_inverted ⏳ PENDIENTE
**Definición**: Apertura de cuenta de capital invertida (1 - KAOPEN)
Mayor valor = Más controles de capital
**Fuente**: Chinn-Ito Index
**URL**: http://web.pdx.edu/~ito/Chinn-Ito_website.htm
**Método**: Descarga Excel

**Cobertura**: ~180 países, 1970-2022
**Actualización**: Autores actualizan anualmente

**Indicador original**: KAOPEN index (rango: -1.86 a 2.44)

**Transformación**:
1. Normalizar KAOPEN a [0,1]
2. Invertir: kaopen_inverted = 1 - kaopen_norm

**Esfuerzo**: 15 minutos (descarga directa Excel)

**Archivo destino**: `data/input/SMC/kaopen_inverted.csv`

**Estado**: ⏳ Pendiente

---

#### Variable 6: fdi_regulation_index ⏳ PENDIENTE
**Definición**: Índice de restricciones a inversión extranjera directa (0=abierto, 1=cerrado)
**Fuente**: OECD FDI Regulatory Restrictiveness Index
**URL**: https://www.oecd.org/investment/fdiindex.htm
**Método**: Descarga Excel o OECD.Stat

**Cobertura**: ~85 países (OECD + grandes economías), 1997-2023

**Problema**: No cubre todos los 42 países (faltan pequeños NO-OECD)

**Países cubiertos de nuestros 42**:
- OECD: Todos los 25 miembros ✅
- NO-OECD grandes: CHN, IND, BRA, IDN, RUS, ZAF ✅
- NO-OECD pequeños: Posible missing (VNM, PHL, ECU, PRY, URY, BOL, EGY)

**Esfuerzo**: 30 minutos

**Archivo destino**: `data/input/SMC/fdi_regulation.csv`

**Estado**: ⏳ Pendiente

---

#### Variable 7: monetary_sov_index ⏳ PENDIENTE
**Definición**: Índice compuesto de soberanía monetaria
**Componentes**:
1. Régimen cambiario (más fijo = menos soberanía)
2. Dolarización oficial (sí/no)
3. Convertibilidad

**Fuente principal**: Ilzetzki-Reinhart-Rogoff Exchange Rate Classifications
**Paper**: "Exchange Arrangements Entering the 21st Century" (2019), QJE
**URL**: http://www.carmenreinhart.com/data/
**Método**: Descarga Excel

**Cobertura**: ~180 países, 1946-2016

**Clasificación régimen cambiario (1-15)**:
1. No separate legal tender (dolarización completa)
2. Pre announced peg or currency board
...
13. Freely floating
14. Freely falling
15. Dual market

**Transformación necesaria**:
```r
# Invertir para que mayor valor = más soberanía
monetary_sov = (regime_classification - 1) / 14
# Ajustar por dolarización, convertibilidad
```

**Problema**: Dataset termina 2016

**Actualización post-2016**:
- IMF AREAER (Annual Report on Exchange Arrangements) 2017-2023
- Requiere codificación manual

**Esfuerzo**: 2 horas (descarga + construcción índice + actualización)

**Archivo destino**: `data/input/SMC/monetary_sov.csv`

**Estado**: ⏳ Pendiente

---

### Archivo SMC Final

**Ubicación**: `data/processed/SMC.csv`

**Estructura**:
```csv
iso3, country, year, mva_pct_gdp, gfcf_public_pct_gdp, public_emp_pct,
cbi_inverted, kaopen_inverted, fdi_regulation_index, monetary_sov_index
```

**Dimensiones**: 1,176 filas × 10 columnas
**Países**: 42
**Período**: 1996-2023

---

### Esfuerzo FASE 3

| Tarea | Esfuerzo | Prioridad |
|-------|----------|-----------|
| kaopen_inverted | 15min | ALTA |
| fdi_regulation_index | 30min | ALTA |
| cbi_inverted | 1h | ALTA |
| public_emp_pct | 1h | MEDIA |
| monetary_sov_index | 2h | ALTA |
| **TOTAL** | **5-6h** | |

---

## ⏳ PENDIENTE: FASES 4-9

### FASE 4: Integración ESR → DD_adj (1 hora)

**Objetivo**: Ajustar dimensión DD con ESR

**Proceso**:
1. Calcular ESR_index normalizado [0,1]
2. Merge ESR con SDI 1.5 (MACRODATABASE_V8)
3. Calcular: `DD_adj = DD × (1 + 0.5 × (1 - ESR_index))`

**Archivo salida**: `data/processed/DD_adjusted.csv`

---

### FASE 5: Integración CH → FD_adj (1 hora)

**Objetivo**: Ajustar dimensión FD con CH

**Proceso**:
1. Calcular CH_index normalizado [0,1]
2. Merge CH con SDI 1.5 (MACRODATABASE_V8)
3. Calcular: `FD_adj = FD × (1 + 0.5 × (1 - CH_index))`

**Archivo salida**: `data/processed/FD_adjusted.csv`

---

### FASE 6: Calcular SDI v2.0 (2 horas)

**Objetivo**: PCA de 6 dimensiones

**Dimensiones**:
1. CD (sin cambios)
2. FD_adj (ajustado)
3. PD (sin cambios)
4. TD (sin cambios)
5. ND (sin cambios)
6. DD_adj (ajustado)

**Método**: Principal Component Analysis

**Archivo salida**: `data/processed/SDI_v2.0.csv`

---

### FASE 7: Actualizar MACRODATABASE (2 horas)

**Objetivo**: Crear MACRODATABASE_V9.csv o MACRODATABASE_SDI_2.0.csv

**Contenido**:
- Todas las variables SDI 1.5 (153 columnas)
- Nuevas variables:
  - FD_adj
  - DD_adj
  - ESR_index
  - CH_index
  - SDI_v2.0

**Archivo salida**: `MACRODATABASE_V9.csv`

---

### FASE 8: Documentar SUPPORT_DATA (1 hora)

**Objetivo**: Documentar variables esporádicas

**Variables**:
1. slums (ya existe)
2. uhc_index (si se descarga)
3. social_prot_coverage (si se descarga)

**Archivo salida**: `SUPPORT_DATA_NOTES.md`

---

### FASE 9: Dashboard Actualizado (3-5 horas)

**Objetivo**: Actualizar frontend con MACRODATABASE_V9

**Tareas**:
1. Actualizar carga de datos
2. Visualizaciones SDI v2.0 vs v1.5
3. Tabs CH, ESR, SMC
4. Expansión geográfica (si aplica)

---

## ⏱️ CRONOGRAMA Y ESFUERZOS

### Esfuerzos por Fase

| Fase | Descripción | Estado | Esfuerzo Invertido | Esfuerzo Pendiente |
|------|-------------|--------|-------------------|-------------------|
| **1** | ESR Base | ✅ COMPLETA | 2h | - |
| **1.5** | Análisis ESR | ⏳ PENDIENTE | - | 1h |
| **2** | CH Base | ⏳ PENDIENTE | - | 2.5-4.5h |
| **3** | SMC Base | ⏳ PENDIENTE | - | 5-6h |
| **4** | ESR→DD_adj | ⏳ PENDIENTE | - | 1h |
| **5** | CH→FD_adj | ⏳ PENDIENTE | - | 1h |
| **6** | SDI v2.0 | ⏳ PENDIENTE | - | 2h |
| **7** | MACRODATABASE | ⏳ PENDIENTE | - | 2h |
| **8** | SUPPORT_DATA | ⏳ PENDIENTE | - | 1h |
| **9** | Dashboard | ⏳ PENDIENTE | - | 3-5h |
| **TOTAL** | | | **2h** | **19-25h** |

---

### Cronograma Sugerido

#### Semana 1 (8-10 horas)
- ✅ Día 1: FASE 1.5 - Análisis ESR (1h)
- ✅ Día 2: FASE 2 - CH completa (2.5-4.5h)
- ✅ Día 3-4: FASE 3 - SMC completa (5-6h)

#### Semana 2 (6 horas)
- ✅ Día 5: FASE 4+5 - Integraciones (2h)
- ✅ Día 6: FASE 6+7 - SDI v2.0 + MACRODATABASE (4h)

#### Semana 3 (5-7 horas)
- ✅ Día 7: FASE 8 - SUPPORT_DATA (1h)
- ✅ Día 8-9: FASE 9 - Dashboard (3-5h)
- ✅ Día 10: Testing y ajustes

---

## 📁 ARCHIVOS GENERADOS

### Estructura de Directorios

```
Dependency_Lab_3.0/
│
├── data/
│   ├── input/
│   │   ├── ESR/
│   │   │   ├── health_exp.csv ✅
│   │   │   ├── education_exp_combined.csv ✅
│   │   │   ├── flfp.csv ✅
│   │   │   ├── mmr.csv ✅
│   │   │   ├── food_production.csv ✅
│   │   │   └── slums.csv ✅
│   │   │
│   │   ├── CH/
│   │   │   ├── fc_debt.csv ✅
│   │   │   ├── swap_access.csv ⏳
│   │   │   ├── sdr_weight.csv ⏳
│   │   │   └── fx_reserves_share.csv ⏳
│   │   │
│   │   ├── SMC/
│   │   │   ├── mva.csv ✅
│   │   │   ├── gfcf_public.csv ✅
│   │   │   ├── public_emp.csv ⏳
│   │   │   ├── cbi_inverted.csv ⏳
│   │   │   ├── kaopen_inverted.csv ⏳
│   │   │   ├── fdi_regulation.csv ⏳
│   │   │   └── monetary_sov.csv ⏳
│   │   │
│   │   └── MACRODATABASE_V8.csv ✅ (SDI 1.5 original)
│   │
│   ├── processed/
│   │   ├── ESR.csv ✅
│   │   ├── ESR_with_index.csv ⏳
│   │   ├── ESR_statistics_*.csv ⏳
│   │   ├── CH.csv ⏳
│   │   ├── SMC.csv ⏳
│   │   ├── DD_adjusted.csv ⏳
│   │   ├── FD_adjusted.csv ⏳
│   │   ├── SDI_v2.0.csv ⏳
│   │   └── MACRODATABASE_V9.csv ⏳
│   │
│   └── support/
│       ├── slums.csv ✅
│       ├── uhc_index.csv ⏳
│       └── social_prot_coverage.csv ⏳
│
├── scripts/
│   ├── 00_data_extraction/ (descarga WB) ✅
│   ├── analyze_ESR_complete.R ⏳
│   ├── build_CH.R ⏳
│   ├── build_SMC.R ⏳
│   ├── calculate_DD_adjusted.R ⏳
│   ├── calculate_FD_adjusted.R ⏳
│   └── calculate_SDI_v2.0.R ⏳
│
├── reports/
│   ├── ESR_ANALISIS_COMPLETO.md ⏳
│   └── ESR_COBERTURA_DETALLADA.md ⏳
│
├── PLAN_MAESTRO-UPDATE_12-03-26.md ✅ (este archivo)
├── SUPPORT_DATA.md ✅
├── RESUMEN_MEJORA_EDUCATION.md ✅
└── frontend/ (dashboard)
```

---

## 🎯 PRÓXIMOS PASOS INMEDIATOS

### 1. EJECUTAR FASE 1.5 - Análisis Estadístico ESR (1 hora)

**Crear script**: `scripts/analyze_ESR_complete.R`

**Outputs esperados**:
- `data/processed/ESR_with_index.csv`
- `data/processed/ESR_statistics_global.csv`
- `data/processed/ESR_statistics_by_country.csv`
- `data/processed/ESR_statistics_by_year.csv`
- `reports/ESR_ANALISIS_COMPLETO.md`
- `reports/ESR_COBERTURA_DETALLADA.md`

---

### 2. EJECUTAR FASE 2 - Completar CH (2.5-4.5 horas)

**Tareas**:
1. Codificar swap_access (1h)
2. Codificar sdr_weight (30min)
3. Descargar COFER fx_reserves_share (1h)

**Output esperado**: `data/processed/CH.csv`

---

### 3. EJECUTAR FASE 3 - Completar SMC (5-6 horas)

**Tareas**:
1. Descargar KAOPEN (15min)
2. Descargar FDI Regulation (30min)
3. Descargar CBI Garriga (1h)
4. Descargar public_emp OECD (1h)
5. Construir monetary_sov (2h)

**Output esperado**: `data/processed/SMC.csv`

---

## 📝 NOTAS FINALES

### Decisiones Tomadas

1. ✅ **slums** → SUPPORT_DATA (no incluir en ESR)
2. ✅ **ESR** con 5 variables (excluir social_prot, uhc_index)
3. ✅ **Education data** mejorada con UNESCO (Our World in Data)
4. ⏳ **CH** con 4/5 variables (excluir sov_rating - opcional)
5. ⏳ **SMC** con 5-7 variables (depende disponibilidad)

---

### Preguntas Abiertas

1. **Expansión geográfica**: ¿Agregar VNM, IDN, TUR, RUS, EGY, PHL ahora o después?
   - Requiere construir SDI 1.5 base para estos países
   - Recomendación: **Después** de SDI v2.0 funcional

2. **Variables opcionales**:
   - CH: sov_rating_norm (2h adicionales) - ¿Incluir?
   - SMC: public_emp solo OECD - ¿Suficiente o buscar alternativa?

3. **SUPPORT_DATA**: ¿Descargar uhc_index y social_prot?
   - Esfuerzo: 4-5h
   - Prioridad: BAJA

---

### Principios del Proyecto

✅ **Solo datos reales y constatables**
✅ **NO datos sintéticos, estimados o interpolados**
✅ **Documentar fuentes para cada variable**
✅ **Reportar missing % y cobertura**
✅ **Bases separadas antes de integrar**

---

**FIN DEL UPDATE 12-03-26**

**Última actualización**: Marzo 12, 2026
**Próxima revisión**: Post FASE 1.5 (Análisis ESR)
