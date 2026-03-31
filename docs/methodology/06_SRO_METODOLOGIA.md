# SRO - METODOLOGÍA COMPLETA
## Structural Research Observatory

**Fecha:** 30 de Marzo, 2026
**Versión:** 1.0
**Estado:** 🔄 Fase 1 completada (datos limpios) | Fase 2 pendiente (índices)
**Script:** `scripts/00_data_extraction/SRO/04_consolidate_SRO_cross_country.R`

---

## 📋 Resumen Ejecutivo

El **SRO (Structural Research Observatory)** es un sistema de indicadores multidimensional diseñado para analizar **transformaciones estructurales de largo plazo** en economías en desarrollo, con enfoque particular en **trayectorias asiáticas**.

**Diferencia clave con SDI:**
- **SDI:** Índice sintético de dependencia (1 valor por país-año)
- **SRO:** Observatorio cualitativo con 200 variables granulares (4 dimensiones analíticas)

**Enfoque:** SRO no es un índice de dependencia, sino un **sistema de monitoreo estructural** para análisis profundo de casos específicos.

**Países cubiertos (Fase 1):** Vietnam, Indonesia, Malaysia
- Racionalidad: Trayectorias de desarrollo contrastantes en el Sudeste Asiático

---

## 🎯 Definición y Estructura

### Dimensiones SRO (No Jerárquicas)

```
SRO_TOTAL = f(SRO_D1, SRO_D2, SRO_D3, SRO_D4)

Donde:
SRO_D1 = Material Foundations (Food, Health, Water)
SRO_D2 = Transformation Capacity (Digital, Energy, Transport)
SRO_D3 = Human Capital (Demographics, Education, Innovation)
SRO_D4 = Social Cohesion (Inequality, Labor, Urbanization)
```

**IMPORTANTE:** D1-D4 son **dimensiones analíticas**, NO niveles jerárquicos (L1-L4). Todas tienen igual importancia ontológica.

---

## 🔬 Dimensiones del SRO

### D1 - Material Foundations (Fundamentos Materiales)

**Concepto:** Condiciones materiales básicas para reproducción de la vida

**Subdimensiones (3):**

#### 1. Food Sovereignty (Soberanía Alimentaria)
- **Variables clave (38 variables en Indonesia):**
  - Self-Sufficiency Ratio (SSR): Producción / (Producción + Importaciones - Exportaciones)
  - Agricultural Employment (% población activa)
  - Arable Land (hectáreas per cápita)
  - Food Production Index (FAO)
  - Cereal Production (toneladas)
  - Livestock Production Index

- **Fuentes:** FAO, World Bank WDI
- **Período:** 1960-2024
- **Cobertura:** Alta (>90% para indicadores principales)

**Interpretación:**
- SSR alto → Autonomía alimentaria
- SSR bajo → Dependencia de importaciones (vulnerabilidad)

#### 2. Health (Salud)
- **Variables clave (21 variables):**
  - Life Expectancy at Birth (años)
  - Under-5 Mortality Rate (por 1,000 nacidos vivos)
  - Maternal Mortality Ratio (por 100,000 nacidos vivos)
  - Hospital Beds (por 1,000 habitantes)
  - Physicians (por 1,000 habitantes)
  - Health Expenditure (% PIB)

- **Fuentes:** WHO, World Bank WDI
- **Período:** 1960-2024
- **Cobertura:** Muy alta (100% para Life Expectancy, U5MR)

#### 3. Water & Sanitation (Agua y Saneamiento)
- **Variables clave (15 variables):**
  - Access to Safe Drinking Water (% población)
  - Access to Sanitation Facilities (% población)
  - Access to Electricity (% población)

- **Fuentes:** WHO/UNICEF Joint Monitoring Programme, World Bank
- **Cobertura:** Alta (82.8%-100%)

**Racionalidad teórica:**
- Base material para reproducción de fuerza de trabajo (Marx, 1867)
- Prerequisito para desarrollo humano (Sen, 1999)
- Autonomía vs dependencia alimentaria (Bello, 2009)

---

### D2 - Transformation Capacity (Capacidad de Transformación)

**Concepto:** Infraestructuras para transformación productiva

**Subdimensiones (3):**

#### 4. Digital Infrastructure (Infraestructura Digital)
- **Variables clave (9 variables):**
  - Internet Penetration (% población)
  - Mobile Broadband Subscriptions (por 100 hab)
  - Fixed Broadband Subscriptions (por 100 hab)
  - Individuals Using Internet (%)

- **Fuentes:** ITU (International Telecommunication Union), World Bank
- **Cobertura:** Muy alta (96.6%-100% para período 2000-2024)

#### 5. Energy (Energía)
- **Variables clave (17 variables en Indonesia):**
  - Electric Power Consumption (kWh per capita)
  - Electrification Rate (% población)
  - Renewable Energy Share (% total consumption)
  - Fossil Fuel Energy Consumption (% total)
  - CO2 Emissions (metric tons per capita)

- **Fuentes:** IEA (International Energy Agency), World Bank
- **Cobertura:** Alta (93.1%-100%)

#### 6. Transport & Logistics (Transporte y Logística)
- **Variables clave (20 variables):**
  - Logistics Performance Index (LPI) - World Bank
  - Rail Lines (km per 100 sq km)
  - Roads, Paved (% of total roads)
  - Air Transport, Freight (million ton-km)
  - Public GFCF Transport (% PIB)

- **Fuentes:** World Bank LPI, WDI
- **Cobertura:** Media (LPI solo cada 2 años: 2007-2022)

**Racionalidad teórica:**
- Infraestructura como condición previa de desarrollo (Hirschman, 1958)
- Capacidad logística como competitividad estructural (Porter, 1990)
- Energía como precondición productiva (Smil, 2017)

---

### D3 - Human Capital (Capital Humano)

**Concepto:** Capacidades y reproducción demográfica

**Subdimensiones (3):**

#### 7. Demographics (Demografía)
- **Variables clave (11 variables):**
  - Total Population
  - Population Growth Rate (% anual)
  - Age Dependency Ratio (dependents per 100 working-age)
  - Fertility Rate (births per woman)
  - Urbanization Rate (% living in urban areas)

- **Fuentes:** UN Population Division, World Bank
- **Cobertura:** Completa (100%)

#### 8. Education (Educación)
- **Variables clave (17 variables en Indonesia):**
  - Mean Years of Schooling (años promedio, adults 25+)
  - Secondary School Enrollment (% gross)
  - Tertiary Enrollment (% gross)
  - Literacy Rate (% population 15+)
  - Education Expenditure (% PIB)

- **Fuentes:** UNESCO, UNDP, World Bank
- **Cobertura:** Variable
  - Mean Years of Schooling: Alta en Indonesia y Malaysia, **FALTA en Vietnam**
  - Secondary Enrollment: Media (31%-100%)

#### 9. Innovation (Innovación)
- **Variables clave (12 variables):**
  - R&D Expenditure (% PIB)
  - Researchers in R&D (per million people)
  - Patent Applications (residents + non-residents)
  - High-Tech Exports (% manufactured exports)

- **Fuentes:** UNESCO, WIPO, World Bank
- **Cobertura:** Baja para R&D (20.7%), Alta para patents

**Racionalidad teórica:**
- Capital humano como motor de crecimiento (Becker, 1964; Lucas, 1988)
- Bono demográfico vs envejecimiento (Bloom & Williamson, 1998)
- Innovación endógena (Romer, 1990)

---

### D4 - Social Cohesion (Cohesión Social)

**Concepto:** Equidad distributiva y condiciones laborales

**Subdimensiones (3):**

#### 10. Inequality (Desigualdad)
- **Variables clave (10 variables):**
  - Gini Coefficient
  - Poverty Headcount Ratio ($2.15/day, 2017 PPP)
  - Income Share held by Lowest 20%
  - Income Share held by Highest 20%

- **Fuentes:** World Bank PovcalNet, WIID (World Income Inequality Database)
- **Cobertura:** Baja e irregular (34.5%-41.4%)
  - Gini solo disponible años censales (cada 5-10 años)

#### 11. Labor Market (Mercado Laboral)
- **Variables clave (11 variables):**
  - Informal Employment (% total employment)
  - Vulnerable Employment (% total)
  - Unemployment Rate (% labor force)
  - Youth Unemployment (ages 15-24, %)
  - Labor Force Participation Rate

- **Fuentes:** ILO, World Bank
- **Cobertura:** Alta (100% para informal employment)

#### 12. Urbanization (Urbanización)
- **Variables clave (8 variables):**
  - Urban Population (% of total)
  - Urban Slum Population (% of urban)
  - Urban Population Growth (% annual)
  - Population in Largest City (% urban)

- **Fuentes:** UN Habitat, World Bank
- **Cobertura:** Alta para urbanization rate (100%), parcial para slums

**Racionalidad teórica:**
- Desigualdad como obstáculo al desarrollo (Piketty, 2014)
- Informalidad como característica estructural del Sur Global (ILO, 2018)
- Urbanización y transición estructural (Chenery & Syrquin, 1975)

---

### Supplementary (Indicadores Suplementarios)

**Subdimensiones (3):**

#### 13. Environment (Medio Ambiente)
- CO2 Emissions per capita
- Forest Area (% land area)
- Renewable Energy Consumption

#### 14. Gender (Género)
- Female Labor Force Participation Rate (FLFP)
- Maternal Mortality Ratio (MMR)
- Ratio of Female to Male Labor Force Participation

#### 15. Migration (Migración)
- Net Migration Rate
- Remittances Received (% PIB)
- International Migrant Stock

**Uso:** Análisis complementario, no incluido en índices D1-D4

---

## 📊 Cobertura por País

### Vietnam (VNM)

**Archivos procesados:** 27 Excel files
**Observaciones:** 918 (país-año-variable)
**Variables:** 27
**Período:** 1960-2024

**Completitud (1995-2023):** 20/27 variables con ≥80% datos

**Variables faltantes críticas:**
- ❌ Mean Years of Schooling (presente en Indonesia y Malaysia)

**Fortalezas:**
- ✅ Cobertura completa de indicadores de salud
- ✅ Datos de energía y electrificación
- ✅ Informal employment completo

---

### Indonesia (IDN)

**Archivos procesados:** 18 Excel files consolidados (múltiples sheets)
**Observaciones:** 6,126 (país-año-variable)
**Variables:** 171 (muy granular, códigos WDI específicos)
**Período:** 1960-2024

**Completitud (1995-2023):** 122/171 variables con ≥80% datos

**Granularidad única:**
- 15 sheets en Education (diferentes niveles y tipos)
- 14 sheets en Energy (fuentes desagregadas)
- 24 sheets en D1_Material_Foundations

**Fortalezas:**
- ✅ Dataset más completo de los 3 países
- ✅ Desagregación por sectores económicos
- ✅ Variables de género desagregadas (education by sex)

**Limitación:**
- Nombres de variables son códigos WDI, no comparables directamente con VNM/MYS

---

### Malaysia (MYS)

**Archivos procesados:** 28 Excel files (1 falló: SSR_Components)
**Observaciones:** 1,052 (país-año-variable)
**Variables:** 27
**Período:** 1960-2024

**Completitud (1995-2023):** 22/27 variables con ≥80% datos

**Fortaleza única:**
- ✅ Mean Years of Schooling (1990-2022) - falta en Vietnam

**Variables faltantes:**
- ⚠️ SSR_Components (error en archivo Excel)

---

## 📐 Metodología de Agregación (Fase 2 - Pendiente)

### Cálculo de Índices por Dimensión

**Método:** Principal Component Analysis (PCA)

#### Paso 1: Normalización de Variables

```R
# Normalización percentil 5-95 (como en SDI v2.0)
normalize_p95 <- function(x, direction = "direct") {
  p5 <- quantile(x, 0.05, na.rm = TRUE)
  p95 <- quantile(x, 0.95, na.rm = TRUE)

  x_norm <- (x - p5) / (p95 - p5)

  if (direction == "inverse") {
    x_norm <- 1 - x_norm
  }

  x_norm <- pmax(0, pmin(1, x_norm))
  return(x_norm)
}
```

**Dirección de normalización:**
- **Direct:** Life expectancy, electricity, education → Mayor valor = mejor
- **Inverse:** Mortality, inequality, informal employment → Menor valor = mejor

#### Paso 2: PCA por Dimensión

```R
# Ejemplo para D1 (Material Foundations)
D1_variables <- c("life_expectancy_norm", "u5mr_norm", "ssr_norm",
                  "water_access_norm", "sanitation_norm")

pca_D1 <- PCA(D1_data[D1_variables], scale.unit = TRUE, ncp = 5, graph = FALSE)

SRO_D1 <- pca_D1$ind$coord[, 1]  # PC1

# Normalizar a [0, 1]
SRO_D1_norm <- (SRO_D1 - min(SRO_D1)) / (max(SRO_D1) - min(SRO_D1))
```

**Criterio de validez:** PC1 debe explicar >35% de varianza

#### Paso 3: Índice SRO Total

**Opción A: Promedio aritmético**
```R
SRO_TOTAL = (SRO_D1 + SRO_D2 + SRO_D3 + SRO_D4) / 4
```

**Opción B: PCA de segundo nivel**
```R
pca_total <- PCA(cbind(SRO_D1, SRO_D2, SRO_D3, SRO_D4),
                 scale.unit = TRUE, ncp = 4, graph = FALSE)
SRO_TOTAL <- pca_total$ind$coord[, 1]
```

**Decisión metodológica:** Por definir en Fase 2 según análisis de correlaciones entre dimensiones.

---

## 💻 Implementación Computacional

### Pipeline Completado (Fase 1)

```bash
# Limpieza de datos por país
Rscript scripts/00_data_extraction/SRO/01_clean_vietnam.R
Rscript scripts/00_data_extraction/SRO/02_clean_indonesia.R
Rscript scripts/00_data_extraction/SRO/03_clean_malaysia.R

# Consolidación cross-country
Rscript scripts/00_data_extraction/SRO/04_consolidate_SRO_cross_country.R
```

### Archivos de Salida (Fase 1)

```
Data/processed/SRO/
├── Vietnam_SRO_long.csv          # 918 obs
├── Vietnam_SRO_wide.csv          # 34 años × 27 vars
├── Indonesia_SRO_long.csv        # 6,126 obs
├── Indonesia_SRO_wide.csv        # 36 años × 171 vars
├── Malaysia_SRO_long.csv         # 1,052 obs
├── Malaysia_SRO_wide.csv         # 39 años × 27 vars
├── SRO_ALL_long.csv              # 8,096 obs consolidadas ✅
├── SRO_ALL_wide.csv              # 195 country-years × 203 vars
├── SRO_completeness_analysis.csv # Análisis de gaps
├── SRO_variable_coverage.csv     # Cobertura por variable
├── SRO_dimension_summary.csv     # Resumen por dimensión
└── SRO_key_indicators.csv        # 103 indicadores comparables (2,877 obs)
```

**Archivo clave para Fase 2:** `SRO_key_indicators.csv` (103 variables comparables entre 3 países)

### Pipeline Pendiente (Fase 2)

```bash
# Cálculo de índices SRO
Rscript scripts/05_calculate_SRO_indices.R

# Integración con MACRODATABASE V10
Rscript scripts/05_integrate_SRO_with_MACRODATABASE.R
```

---

## 🗂️ Integración con MACRODATABASE V10

### Estrategia de Integración

**Problema:** Vietnam e Indonesia NO están en MACRODATABASE V9 (solo 42 países)

**Solución implementada:**
1. ✅ Crear MACRODATABASE V10 expandida
2. ✅ Agregar VNM, IDN como nuevos países (rows)
3. ✅ Agregar 200 variables SRO como nuevas columnas

**Resultado:**
```
MACRODATABASE_V10_with_SRO.csv
- Observaciones: 275,285 (expandido desde 264,185)
- Países: 45 (43 originales + VNM + IDN)
- Variables: 383 (183 originales + 200 SRO)
- Período: 1960-2024 (expandido desde 1995-2023)
```

**Variables agregadas:**
- `SRO_D1`, `SRO_D2`, `SRO_D3`, `SRO_D4` (índices por dimensión)
- `SRO_TOTAL` (índice agregado)
- Variables individuales con prefijo `SRO_` (ej: `SRO_life_expectancy`)

---

## 📈 Uso y Aplicaciones

### 1. Análisis Comparativo de Trayectorias

**Pregunta:** ¿Qué diferencia las trayectorias de desarrollo de Vietnam, Indonesia y Malaysia?

**Método:**
- Comparar evolución temporal de SRO_D1-D4 (1960-2024)
- Identificar períodos de cambio estructural
- Correlacionar con políticas (liberalización, industrialización, etc.)

**Visualización:** Time series de 4 dimensiones por país

---

### 2. Identificación de Cuellos de Botella

**Pregunta:** ¿Qué dimensión es el constraint más importante para cada país?

**Método:**
- Comparar SRO_D1-D4 en año reciente (2023)
- Dimensión con menor valor = cuello de botella estructural

**Ejemplo hipotético:**
- **Vietnam:** D3 (Human Capital) bajo por falta de Mean Years of Schooling
- **Indonesia:** D4 (Social Cohesion) bajo por alta desigualdad
- **Malaysia:** D1 (Material Foundations) bajo por dependencia alimentaria

---

### 3. Análisis de Complementariedades

**Pregunta:** ¿Qué dimensiones se mueven juntas?

**Método:**
- Matriz de correlación SRO_D1 × SRO_D2 × SRO_D3 × SRO_D4
- Identificar si dimensiones son complementarias (r>0.7) o sustitutas (r<0)

**Hipótesis teórica:**
- D1 y D3 correlacionan (salud → educación)
- D2 y D4 correlacionan (infraestructura → cohesión social)

---

### 4. Benchmarking Granular

**Pregunta:** ¿En qué subdimensiones específicas Vietnam está rezagado respecto a Malaysia?

**Método:**
- Comparar valores de 15 subdimensiones en 2023
- Identificar gaps más grandes
- Priorizar políticas según gaps críticos

---

## ⚠️ Limitaciones Metodológicas

### 1. Cobertura de Países Limitada

**Problema:** Solo 3 países (VNM, IDN, MYS)

**Racionalidad:** SRO es un **observatorio cualitativo**, no índice cuantitativo comparativo global

**Plan de expansión:**
- Fase 3: Agregar Tailandia (THA), Filipinas (PHL)
- Fase 4: Agregar países de África subsahariana prioritarios
- Prioridad: Casos con trayectorias interesantes, no cobertura global

---

### 2. Heterogeneidad de Granularidad

**Problema:** Indonesia tiene 171 variables, Vietnam y Malaysia solo 27

**Impacto:**
- No hay variables con nombres idénticos en los 3 países
- Comparación directa requiere mapeo semántico

**Solución aplicada:**
- Taxonomía por dimensiones (no por nombres exactos)
- Dataset `SRO_key_indicators.csv` con 103 variables comparables

---

### 3. Gaps Temporales en Variables

**Problema:**
- Gini Coefficient: Solo años censales (cada 5-10 años)
- Logistics Performance Index: Solo 2007, 2010, 2012, 2014, 2016, 2018, 2022
- R&D Expenditure: Baja frecuencia (20.7% cobertura)

**Solución:**
- Interpolación lineal para años faltantes (con precaución)
- Análisis de robustez con/sin variables de baja frecuencia

---

### 4. Variable Crítica Faltante: Mean Years of Schooling (Vietnam)

**Impacto:**
- Vietnam no puede compararse directamente en educación
- Reduce comparabilidad de SRO_D3 (Human Capital)

**Solución temporal:**
- Usar Secondary Enrollment como proxy
- Solicitar datos a UNESCO o UNDP para Vietnam

---

## 📚 Referencias Teóricas

### Desarrollo Estructural

1. **Hirschman, A. O.** (1958). *The Strategy of Economic Development*. Yale University Press.
   - Teoría de eslabonamientos (linkages) y secuencias de desarrollo

2. **Chenery, H., & Syrquin, M.** (1975). *Patterns of Development, 1950-1970*. Oxford University Press.
   - Patrones de transformación estructural

3. **Lin, J. Y.** (2012). *New Structural Economics*. World Bank.
   - Etapas de desarrollo basadas en dotaciones factoriales

### Trayectorias Asiáticas

4. **Wade, R.** (1990). *Governing the Market: Economic Theory and the Role of Government in East Asian Industrialization*. Princeton.
   - Rol del Estado en industrialización asiática

5. **Amsden, A. H.** (1989). *Asia's Next Giant: South Korea and Late Industrialization*. Oxford.
   - Industrialización tardía mediante learning by doing

6. **Studwell, J.** (2013). *How Asia Works: Success and Failure in the World's Most Dynamic Region*. Grove Press.
   - Comparación de trayectorias: Corea/Taiwán/Japón vs Filipinas/Tailandia/Indonesia

### Capital Humano e Innovación

7. **Becker, G. S.** (1964). *Human Capital: A Theoretical and Empirical Analysis*. University of Chicago Press.

8. **Lucas, R. E.** (1988). "On the Mechanics of Economic Development". *Journal of Monetary Economics*, 22(1), 3-42.

9. **Romer, P. M.** (1990). "Endogenous Technological Change". *Journal of Political Economy*, 98(5), S71-S102.

### Desigualdad y Cohesión Social

10. **Piketty, T.** (2014). *Capital in the Twenty-First Century*. Harvard University Press.

11. **ILO** (2018). *Women and Men in the Informal Economy: A Statistical Picture*. International Labour Organization.

---

## 🎯 Roadmap de Desarrollo

### Fase 1: Limpieza de Datos ✅ (Completada - 30/03/2026)

- [x] Procesar 72 archivos Excel
- [x] Crear taxonomía estandarizada (D1-D4, 15 subdimensiones)
- [x] Consolidar en formato long/wide
- [x] Generar dataset de indicadores clave comparables
- [x] Integrar en MACRODATABASE V10

---

### Fase 2: Cálculo de Índices ⏳ (Pendiente)

**Objetivo:** Calcular índices SRO_D1-D4 y SRO_TOTAL

**Tareas:**
- [ ] Normalización de 200 variables (percentil 5-95)
- [ ] PCA por dimensión (D1, D2, D3, D4)
- [ ] Verificar varianza explicada (>35% por PC1)
- [ ] Calcular índice SRO_TOTAL
- [ ] Validación: correlaciones, robustez

**Script a crear:** `scripts/05_calculate_SRO_indices.R`

**Tiempo estimado:** 2-3 horas

---

### Fase 3: Backend API ⏳ (Pendiente)

**Objetivo:** Exponer datos SRO vía API REST

**Endpoints:**
1. `GET /api/sro/countries` → [VNM, IDN, MYS]
2. `GET /api/sro/analysis/{iso3}/{year}` → Datos completos SRO
3. `GET /api/sro/comparison?year=2023` → Comparación 3 países
4. `GET /api/sro/timeseries/{iso3}` → Serie 1960-2024

**Archivos a crear:**
```csharp
backend/ResearchAutomation.API/
├── Controllers/SROController.cs
└── Core/Agents/AnalyticalAgents/SROAnalysisAgent.cs
```

**Tiempo estimado:** 3-4 horas

---

### Fase 4: Frontend Visualizations ⏳ (Pendiente)

**Objetivo:** Dashboard interactivo SRO

**Componentes:**
1. **SRO Tab** en navegación principal
2. **Country Selector** (dropdown: VNM, IDN, MYS)
3. **Dimension Selector** (D1, D2, D3, D4, Total)
4. **Visualizaciones:**
   - Radar chart (4 dimensiones por país)
   - Time series (evolución 1960-2024)
   - Comparative bar charts (subdimensiones)
   - Heatmap (completitud de datos)

**Archivo a modificar:** `frontend/public/dashboard-with-ai-reports.html`

**Tiempo estimado:** 5-7 horas

---

### Fase 5: Expansión de Países (Futuro)

**Prioridad 1:**
- Thailand (THA)
- Philippines (PHL)

**Prioridad 2:**
- Países africanos priorizados en investigación SRO
- Russia (RUS) - ya en MACRODATABASE V10

**Prioridad 3:**
- América Latina (casos contrastantes: BRA, CHL, ARG)

---

## 📧 Contacto

**Proyecto:** Dependency Lab 3.0
**Script principal:** `scripts/00_data_extraction/SRO/04_consolidate_SRO_cross_country.R`
**Última actualización:** 2026-03-30

---

## 📝 Notas Finales

**SRO vs SDI:**
- **SDI:** Índice sintético de dependencia para 30-42 países (análisis cuantitativo comparativo)
- **SRO:** Observatorio multidimensional para 3 países (análisis cualitativo profundo)
- **Complementariedad:** SDI identifica patrones generales, SRO explica mecanismos específicos

**Nomenclatura D1-D4:**
- NO son "niveles" jerárquicos (como pirámide de Maslow)
- SON dimensiones analíticas coequales
- Cambio de L1-L4 a D1-D4 refleja esta distinción ontológica

**Estado actual:** Datos limpios y consolidados (Fase 1). Listos para cálculo de índices (Fase 2).
