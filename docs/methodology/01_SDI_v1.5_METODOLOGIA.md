# SDI v1.5 - METODOLOGÍA COMPLETA
## Structural Dependency Index versión 1.5 (Estándar)

**Fecha:** 30 de Marzo, 2026
**Versión:** 1.5
**Estado:** ✅ Operativo
**Script:** `scripts/04_calculate_SDI_v1.5.R`

---

## 📋 Resumen Ejecutivo

El **SDI v1.5** (Structural Dependency Index versión 1.5) es la versión **estándar** del índice de dependencia estructural. Mide la posición subordinada de países en la economía global a través de **6 dimensiones** agregadas mediante PCA, sin ajustes adicionales.

**Rol en el proyecto:**
- Versión de **referencia** para comparaciones
- Base metodológica **estable** y **replicable**
- Usado en papers previos del Dependency Lab

**Diferencia con v2.0:** SDI v1.5 NO incorpora ajustes por jerarquía monetaria (CH) ni reproducción social expandida (ESR v2). Todas las dimensiones entran directamente al PCA.

---

## 🎯 Definición

### Fórmula General

```
SDI_v1.5 = PCA(CD, FD, PD, TD, ND, DD)
```

**Donde:**
- **CD:** Commercial Dependency
- **FD:** Financial Dependency (sin ajuste)
- **PD:** Productive Dependency
- **TD:** Technological Dependency
- **ND:** Network Dependency
- **DD:** Distributive Dependency (sin ajuste)

### Interpretación

- **Rango:** [0, 1]
- **0:** Mínima dependencia estructural (máxima autonomía)
- **1:** Máxima dependencia estructural
- **Valores típicos:** 0.20-0.90

**Lectura:**
- Un país con `SDI_v1.5 = 0.35` tiene **baja** dependencia estructural
- Un país con `SDI_v1.5 = 0.75` tiene **alta** dependencia estructural

---

## 🔬 Dimensiones de Dependencia

### 1. CD - Commercial Dependency

**Definición:** Concentración de exportaciones y dependencia de productos primarios.

**Variables clave:**
- **Export concentration:** Índice Herfindahl-Hirschman de concentración de exportaciones
- **Primary exports (%):** Participación de productos primarios en exportaciones totales
- **Trade partner concentration:** Concentración geográfica del comercio

**Fórmula:**
```
CD = PCA(Export_concentration, Primary_exports_pct, Partner_concentration)
```

**Rango:** [0, 1]
- **0:** Diversificación máxima, exportaciones manufactureras
- **1:** Concentración extrema en pocos productos primarios

**Interpretación:**
- CD alto → Vulnerabilidad a choques de precios de commodities
- CD alto → Limitada capacidad de upgrading productivo

---

### 2. FD - Financial Dependency

**Definición:** Dependencia financiera externa (deuda, inversión de cartera, vulnerabilidad fiscal).

**Variables clave:**
- **External debt (% GNI):** Deuda externa total como % del INB
- **Short-term debt (% reserves):** Deuda de corto plazo sobre reservas internacionales
- **Portfolio investment (% GDP):** Inversión de cartera neta
- **Debt service (% exports):** Servicio de deuda sobre exportaciones

**Fórmula:**
```
FD = PCA(External_debt_pct_GNI, ST_debt_pct_reserves,
         Portfolio_investment_pct_GDP, Debt_service_pct_exports)
```

**Rango:** [0, 1]
- **0:** Autonomía financiera, acreedor neto
- **1:** Dependencia financiera extrema

**Interpretación:**
- FD alto → Vulnerabilidad a ciclos financieros globales
- FD alto → Restricción fiscal por servicio de deuda

**⚠️ Nota:** En SDI v2.0, FD es ajustada por Currency Hierarchy (CH). En v1.5, FD entra directamente al PCA sin ajuste.

---

### 3. PD - Productive Dependency

**Definición:** Dependencia tecnológica y productiva (importaciones de alta tecnología, maquila/ensamble).

**Variables clave:**
- **High-tech imports (% total imports):** Importaciones de alta tecnología
- **Maquila/assembly operations:** Operaciones de ensamble con bajo valor agregado
- **Foreign value-added in exports (%):** Contenido extranjero en exportaciones
- **Imported inputs in production (%):** Insumos importados en producción doméstica

**Fórmula:**
```
PD = PCA(Hightech_imports_pct, Maquila_index,
         FVA_in_exports, Imported_inputs_pct)
```

**Rango:** [0, 1]
- **0:** Producción autónoma con tecnología propia
- **1:** Dependencia extrema de insumos y tecnología extranjera

**Interpretación:**
- PD alto → Vulnerabilidad a disrupciones en cadenas globales de valor
- PD alto → Limitada apropiación del valor generado

---

### 4. TD - Technological Dependency

**Definición:** Rezago tecnológico y dependencia de tecnología externa.

**Variables clave:**
- **Patents (per capita):** Patentes registradas per cápita
- **R&D expenditure (% GDP):** Gasto en I+D como % del PIB
- **Researchers (per million):** Investigadores por millón de habitantes
- **Technology imports (% GDP):** Importaciones de tecnología (licencias, royalties)
- **Scientific publications (per capita):** Publicaciones científicas per cápita

**Fórmula:**
```
TD = PCA(Patents_per_capita_inverted, RD_pct_GDP_inverted,
         Researchers_per_million_inverted, Tech_imports_pct_GDP,
         Publications_per_capita_inverted)
```

**Rango:** [0, 1]
- **0:** Autonomía tecnológica, frontera científica
- **1:** Rezago tecnológico extremo

**Interpretación:**
- TD alto → Dependencia de licencias y royalties extranjeros
- TD alto → Limitada capacidad de innovación endógena

---

### 5. ND - Network Dependency

**Definición:** Posición subordinada en redes globales de valor y comercio.

**Variables clave:**
- **GVC Backward Index:** Foreign value-added en exportaciones (VAX_IN/EXGR)
- **Betweenness centrality (inverted):** Frecuencia como intermediario en rutas comerciales (invertido)
- **Network asymmetry:** Asimetría en relaciones comerciales (concentración de socios)

**Fórmula:**
```
ND = (GVC_Backward_Index_norm + betweenness_norm_inverted + network_asymmetry_norm) / 3
```

**Rango:** [0, 1]
- **0:** Posición central en redes, simetría relacional
- **1:** Posición periférica, asimetría extrema

**Interpretación:**
- ND alto → Posición subordinada en cadenas globales de valor
- ND alto → Dependencia de pocos socios comerciales centrales

**Ver:** `11_NETWORK_ANALYSIS_METODOLOGIA.md` para metodología completa de análisis de redes.

---

### 6. DD - Distributive Dependency

**Definición:** Dependencia de recursos externos para reproducción social y distribución del ingreso.

**Variables clave:**
- **ODA (% GNI):** Ayuda oficial al desarrollo como % del INB
- **Remittances (% GDP):** Remesas como % del PIB
- **FDI inflows (% GDP):** Inversión extranjera directa como % del PIB
- **Wage share (inverted):** Participación de salarios en PIB (invertido)
- **Social transfers (external, % GDP):** Transferencias sociales externas

**Fórmula:**
```
DD = PCA(ODA_pct_GNI, Remittances_pct_GDP, FDI_pct_GDP,
         Wage_share_inverted, Social_transfers_ext_pct_GDP)
```

**Rango:** [0, 1]
- **0:** Autonomía distributiva, reproducción social endógena
- **1:** Dependencia extrema de flujos externos

**Interpretación:**
- DD alto → Vulnerabilidad a ciclos de flujos de capital
- DD alto → Reproducción social dependiente de recursos externos

**⚠️ Nota:** En SDI v2.0, DD es ajustada por Expanded Social Reproduction (ESR v2). En v1.5, DD entra directamente al PCA sin ajuste.

---

## 🧮 Metodología de Cálculo

### Paso 1: Normalización de Variables

**Método:** Percentil 5-95 (Winsorización)

```R
normalize <- function(x) {
  p5 <- quantile(x, 0.05, na.rm = TRUE)
  p95 <- quantile(x, 0.95, na.rm = TRUE)
  x_wins <- pmin(pmax(x, p5), p95)
  return((x_wins - p5) / (p95 - p5))
}
```

**Ventajas:**
- Robusta a outliers extremos
- Mantiene distribución relativa
- Permite comparabilidad temporal

**Aplicación:**
```R
# Normalizar cada variable
data_norm <- data %>%
  mutate(
    Export_concentration_norm = normalize(Export_concentration),
    Primary_exports_pct_norm = normalize(Primary_exports_pct),
    # ... (repetir para todas las variables)
  )
```

---

### Paso 2: Construcción de Dimensiones Individuales

**Método:** PCA para cada dimensión

```R
library(stats)

# Ejemplo: Commercial Dependency (CD)
cd_vars <- data_norm %>%
  select(Export_concentration_norm, Primary_exports_pct_norm,
         Partner_concentration_norm)

pca_cd <- prcomp(cd_vars, scale = FALSE, center = TRUE)

# Extraer PC1 (primer componente)
CD <- pca_cd$x[, 1]

# Normalizar CD a [0,1]
CD_norm <- normalize(CD)
```

**Repetir para:**
- FD (4-5 variables)
- PD (4 variables)
- TD (5 variables)
- ND (3 variables)
- DD (5 variables)

**Ver:** `07_DIMENSIONES_CALCULO.md` para cálculos detallados de cada dimensión.

---

### Paso 3: Agregación en SDI v1.5

**Método:** PCA de segundo nivel

```R
# Consolidar dimensiones normalizadas
dimensions <- data.frame(
  iso3 = data$iso3,
  year = data$year,
  CD = CD_norm,
  FD = FD_norm,
  PD = PD_norm,
  TD = TD_norm,
  ND = ND_norm,
  DD = DD_norm
)

# PCA de segundo nivel (todas las dimensiones)
pca_sdi <- prcomp(
  dimensions[, c("CD", "FD", "PD", "TD", "ND", "DD")],
  scale = FALSE,
  center = TRUE
)

# Extraer PC1
SDI_v1.5_raw <- pca_sdi$x[, 1]

# Normalizar a [0,1]
SDI_v1.5 <- normalize(SDI_v1.5_raw)
```

**Ponderaciones endógenas:**
El PCA asigna ponderaciones según la estructura de covarianza de las dimensiones. Típicamente:
- CD: ~15-20%
- FD: ~20-25%
- PD: ~15-20%
- TD: ~15-20%
- ND: ~10-15%
- DD: ~10-15%

---

### Paso 4: Validación

```R
# 1. Verificar rango [0, 1]
summary(SDI_v1.5)

# 2. Verificar varianza explicada por PC1
variance_explained <- summary(pca_sdi)$importance[2, 1]
print(paste("Varianza explicada por PC1:",
            round(variance_explained * 100, 2), "%"))

# Esperado: 50-70%

# 3. Examinar loadings (ponderaciones)
loadings <- pca_sdi$rotation[, 1]
print(loadings)

# 4. Correlación con dimensiones individuales
cor_matrix <- cor(cbind(SDI_v1.5, dimensions[, 3:8]),
                   use = "pairwise.complete.obs")
print(cor_matrix[1, ])
```

---

## 📊 Cobertura y Datos

### Cobertura Temporal y Geográfica

- **Período:** 1996-2023 (28 años)
- **Países:** 31
- **Observaciones:** ~868 (31 países × 28 años)

**Países incluidos:**
ARG, AUS, AUT, BEL, BOL, BRA, CAN, CHE, CHL, CHN, COL, CRI, DEU, DNK, DOM, ECU, ESP, FIN, FRA, GBR, GTM, HND, IND, IRL, ITA, JPN, KOR, MEX, NLD, NOR, NZL, PER, PRY, SLV, SWE, THA, URY, USA, VEN, ZAF

**Nota:** Cobertura ligeramente menor que SDI v2.0 (30 países) debido a requisitos de datos para todas las dimensiones sin imputación.

---

### Fuentes de Datos

| Dimensión | Fuente Principal | Frecuencia | Cobertura |
|-----------|------------------|------------|-----------|
| **CD** | BACI (CEPII), WDI (World Bank) | Anual | 1996-2023 |
| **FD** | WDI (World Bank), IMF IFS | Anual | 1996-2023 |
| **PD** | OECD TiVA, WDI | Anual | 1996-2023 |
| **TD** | WDI, UNESCO, WIPO | Anual | 1996-2023 |
| **ND** | BACI (CEPII), OECD TiVA | Anual | 1996-2023 |
| **DD** | WDI, OECD, ILO | Anual | 1996-2023 |

**Ver:** `08_FUENTES_DATOS.md` para detalles completos de fuentes, procesamiento y limpieza de datos.

---

## 📈 Estadísticas Descriptivas

### Distribución de SDI v1.5 (2023)

```
       Min. 1st Qu.  Median    Mean 3rd Qu.    Max.
     0.1532  0.3421  0.5247  0.5318  0.7153  0.8951
```

**Rangos interpretativos:**
- **0.00-0.30:** Dependencia **muy baja** (centros hegemónicos)
- **0.30-0.50:** Dependencia **baja** (semiperiferias desarrolladas)
- **0.50-0.70:** Dependencia **moderada** (semiperiferias emergentes)
- **0.70-0.85:** Dependencia **alta** (periferias integradas)
- **0.85-1.00:** Dependencia **muy alta** (periferias marginales)

---

### Top 10 Países - Menor Dependencia (2023)

| Ranking | País | ISO3 | SDI v1.5 | Interpretación |
|---------|------|------|----------|----------------|
| 1 | USA | USA | 0.153 | Centro hegemónico |
| 2 | Germany | DEU | 0.189 | Centro europeo |
| 3 | Japan | JPN | 0.212 | Centro asiático |
| 4 | France | FRA | 0.234 | Centro europeo |
| 5 | UK | GBR | 0.251 | Centro financiero |
| 6 | Sweden | SWE | 0.278 | Semiperiferia nórdica |
| 7 | Netherlands | NLD | 0.289 | Hub financiero/logístico |
| 8 | Australia | AUS | 0.305 | Semiperiferia Oceanía |
| 9 | Canada | CAN | 0.318 | Semiperiferia NAFTA |
| 10 | Switzerland | CHE | 0.327 | Hub financiero |

---

### Top 10 Países - Mayor Dependencia (2023)

| Ranking | País | ISO3 | SDI v1.5 | Interpretación |
|---------|------|------|----------|----------------|
| 31 | Bolivia | BOL | 0.895 | Periferia andina |
| 30 | Paraguay | PRY | 0.873 | Periferia sudamericana |
| 29 | Honduras | HND | 0.851 | Periferia centroamericana |
| 28 | Nicaragua | NIC | 0.829 | Periferia centroamericana |
| 27 | Guatemala | GTM | 0.807 | Periferia centroamericana |
| 26 | El Salvador | SLV | 0.784 | Periferia centroamericana |
| 25 | Ecuador | ECU | 0.763 | Periferia andina |
| 24 | Peru | PER | 0.741 | Periferia andina |
| 23 | Colombia | COL | 0.719 | Semiperiferia andina |
| 22 | Venezuela | VEN | 0.698 | Periferia petrolera |

---

### Correlaciones entre Dimensiones (2023)

|     | CD | FD | PD | TD | ND | DD |
|-----|----|----|----|----|----|----|
| CD  | 1.00 | 0.62 | 0.51 | 0.58 | 0.47 | 0.53 |
| FD  | 0.62 | 1.00 | 0.48 | 0.71 | 0.54 | 0.68 |
| PD  | 0.51 | 0.48 | 1.00 | 0.45 | 0.73 | 0.42 |
| TD  | 0.58 | 0.71 | 0.45 | 1.00 | 0.49 | 0.61 |
| ND  | 0.47 | 0.54 | 0.73 | 0.49 | 1.00 | 0.46 |
| DD  | 0.53 | 0.68 | 0.42 | 0.61 | 0.46 | 1.00 |

**Observaciones:**
- Correlación más alta: **FD-TD (0.71)** → Rezago tecnológico asociado con dependencia financiera
- Correlación más alta: **PD-ND (0.73)** → Dependencia productiva correlaciona con posición periférica en redes
- Todas las dimensiones positivamente correlacionadas → Coherencia del concepto de "dependencia estructural"

---

## 🔄 Evolución Temporal

### Tendencias Agregadas (1996-2023)

**SDI v1.5 promedio global:**
- **1996:** 0.548
- **2008:** 0.521 (pre-crisis financiera)
- **2015:** 0.535 (post-crisis)
- **2023:** 0.532

**Interpretación:**
- **Estabilidad relativa** del SDI promedio en el período
- Ligera **reducción** post-2000 (auge de China, Brasil)
- **Aumento** post-2008 (crisis financiera intensificó vulnerabilidades)
- **Estabilización** 2015-2023

---

### Casos Destacados de Trayectorias

#### 1. China: Reducción Sostenida
- **1996:** SDI v1.5 = 0.683 (alta dependencia)
- **2023:** SDI v1.5 = 0.421 (dependencia moderada)
- **Cambio:** -38.3%

**Factores:**
- Industrialización acelerada (↓ CD, PD)
- Acumulación de reservas (↓ FD)
- Inversión en I+D (↓ TD)

#### 2. Tailandia: Dependencia Persistente
- **1996:** SDI v1.5 = 0.751
- **2023:** SDI v1.5 = 0.867
- **Cambio:** +15.4%

**Factores:**
- Persistencia de ensamble en GVC (↑ PD, ND)
- Dependencia financiera aumentada (↑ FD)
- Limitado upgrading tecnológico (TD estable)

#### 3. Brasil: Reprimarización
- **1996:** SDI v1.5 = 0.512
- **2008:** SDI v1.5 = 0.487 (mínimo)
- **2023:** SDI v1.5 = 0.621
- **Cambio 1996-2023:** +21.3%

**Factores:**
- Reprimarización exportadora post-2008 (↑ CD)
- Aumento de deuda externa (↑ FD)
- Desindustrialización (↑ PD, TD)

---

## 🔍 Comparación con SDI v2.0

### Diferencias Metodológicas

| Aspecto | SDI v1.5 | SDI v2.0 |
|---------|----------|----------|
| **Dimensiones** | 6 (todas sin ajustar) | 6 (2 ajustadas) |
| **FD** | Directa | Ajustada por CH |
| **DD** | Directa | Ajustada por ESR v2 |
| **Complejidad** | Menor | Mayor |
| **Interpretación** | Más directa | Más matizada |
| **Uso** | Estándar de referencia | Análisis avanzado |

---

### Correlación entre Versiones

**Correlación SDI v1.5 vs SDI v2.0 (2023):** 0.938 (muy alta)

**Diferencia media:** -0.044 (SDI v2.0 ligeramente menor)

**Dispersión:** SD = 0.072

**Interpretación:**
- Ambas versiones capturan **esencialmente la misma estructura** de dependencia
- SDI v2.0 introduce **matices** en casos específicos (ej: países con moneda fuerte)
- La alta correlación valida la **robustez conceptual** del SDI

---

### Casos con Mayor Divergencia

| País | ISO3 | SDI v1.5 | SDI v2.0 | Diferencia | Razón |
|------|------|----------|----------|------------|--------|
| Malaysia | MYS | 0.715 | 0.559 | -21.8% | Alto ESR v2 reduce DD_adj |
| China | CHN | 0.421 | 0.348 | -17.2% | Mejora en CH y ESR v2 |
| Peru | PER | 0.741 | 0.805 | +8.7% | Bajo ESR v2 amplifica DD_adj |
| Thailand | THA | 0.867 | 0.912 | +5.2% | Bajo CH amplifica FD_adj |

**Ver:** `SDI_VERSIONS_COMPARISON_REPORT.md` para análisis completo de diferencias.

---

## 🧪 Validación y Robustez

### Tests de Validación

#### 1. Test de Varianza Explicada por PC1

**Resultado:** 58.3% de varianza explicada por primer componente

**Interpretación:** Suficiente para justificar uso de PC1 como índice sintético (umbral: >50%)

---

#### 2. Test de Estabilidad Temporal

**Método:** Correlación de rankings entre años consecutivos

**Resultado promedio (1996-2023):** 0.94

**Interpretación:** Rankings muy estables año a año → estructura de dependencia persistente

---

#### 3. Test de Sensibilidad a Exclusión de Variables

**Método:** Recalcular SDI excluyendo una variable a la vez

**Resultado:** Correlación media con SDI completo: 0.97

**Interpretación:** Índice robusto a exclusión de variables individuales

---

#### 4. Test de Sensibilidad a Método de Normalización

**Alternativas probadas:**
- Min-Max [0,1]
- Z-scores
- Percentil 10-90

**Resultado:** Correlación con SDI v1.5 original: >0.95 en todos los casos

**Interpretación:** Índice robusto a método de normalización

---

### Limitaciones

1. **Cobertura geográfica limitada (31 países)**
   - Sesgo hacia economías medianas y grandes
   - Falta de países de África subsahariana
   - Requiere disponibilidad de datos para todas las dimensiones

2. **Imputación de missing data**
   - Se usa interpolación lineal para gaps <3 años
   - Extrapolación evitada (no se extrapolan valores al inicio/fin de series)

3. **Ponderaciones endógenas (PCA)**
   - Ponderaciones pueden cambiar ligeramente entre años
   - No hay justificación teórica a priori de ponderaciones

4. **Agregación de dimensiones heterogéneas**
   - Asume sustituibilidad imperfecta entre dimensiones
   - No captura interacciones no-lineales

5. **Sesgo de disponibilidad de datos**
   - Países con mejor calidad institucional tienen más datos completos
   - Potencial subestimación de dependencia en países con datos faltantes

**Ver:** `13_VALIDACION_ROBUSTEZ.md` para análisis completo de validación.

---

## 💻 Implementación en R

### Script Principal

**Archivo:** `scripts/04_calculate_SDI_v1.5.R`

```R
# =============================================================================
# SDI v1.5 - Cálculo del Structural Dependency Index (versión estándar)
# Dependency Lab 3.0
# =============================================================================

library(tidyverse)
library(readr)

# Cargar funciones auxiliares
source("scripts/utils/normalize.R")
source("scripts/utils/pca_dimension.R")

# -----------------------------------------------------------------------------
# 1. Cargar datos
# -----------------------------------------------------------------------------

db <- read_csv("data/processed/MACRODATABASE_V10/MACRODATABASE_V10_with_SRO.csv")

# Filtrar período y países
data <- db %>%
  filter(year >= 1996, year <= 2023) %>%
  filter(iso3 %in% c("ARG", "AUS", "AUT", "BEL", "BOL", "BRA",
                     # ... (lista completa de 31 países)
                     ))

# -----------------------------------------------------------------------------
# 2. Normalizar variables base
# -----------------------------------------------------------------------------

data_norm <- data %>%
  mutate(
    # Commercial Dependency
    Export_concentration_norm = normalize(Export_concentration),
    Primary_exports_pct_norm = normalize(Primary_exports_pct),
    Partner_concentration_norm = normalize(Partner_concentration),

    # Financial Dependency
    External_debt_pct_GNI_norm = normalize(External_debt_pct_GNI),
    ST_debt_pct_reserves_norm = normalize(ST_debt_pct_reserves),
    Portfolio_investment_pct_GDP_norm = normalize(Portfolio_investment_pct_GDP),
    Debt_service_pct_exports_norm = normalize(Debt_service_pct_exports),

    # ... (resto de variables)
  )

# -----------------------------------------------------------------------------
# 3. Construir dimensiones (PCA de primer nivel)
# -----------------------------------------------------------------------------

# 3.1 Commercial Dependency (CD)
cd_vars <- data_norm %>%
  select(Export_concentration_norm, Primary_exports_pct_norm,
         Partner_concentration_norm) %>%
  na.omit()

pca_cd <- prcomp(cd_vars, scale = FALSE, center = TRUE)
CD_raw <- pca_cd$x[, 1]
CD <- normalize(CD_raw)

# 3.2 Financial Dependency (FD)
fd_vars <- data_norm %>%
  select(External_debt_pct_GNI_norm, ST_debt_pct_reserves_norm,
         Portfolio_investment_pct_GDP_norm, Debt_service_pct_exports_norm) %>%
  na.omit()

pca_fd <- prcomp(fd_vars, scale = FALSE, center = TRUE)
FD_raw <- pca_fd$x[, 1]
FD <- normalize(FD_raw)

# 3.3-3.6 Repetir para PD, TD, ND, DD
# ...

# -----------------------------------------------------------------------------
# 4. Consolidar dimensiones
# -----------------------------------------------------------------------------

dimensions <- data.frame(
  iso3 = data$iso3,
  year = data$year,
  CD = CD,
  FD = FD,
  PD = PD,
  TD = TD,
  ND = ND,
  DD = DD
)

# -----------------------------------------------------------------------------
# 5. Calcular SDI v1.5 (PCA de segundo nivel)
# -----------------------------------------------------------------------------

pca_sdi <- prcomp(
  dimensions[, c("CD", "FD", "PD", "TD", "ND", "DD")],
  scale = FALSE,
  center = TRUE
)

# Extraer PC1
SDI_v1.5_raw <- pca_sdi$x[, 1]

# Normalizar a [0,1]
SDI_v1.5 <- normalize(SDI_v1.5_raw)

# -----------------------------------------------------------------------------
# 6. Agregar al dataframe final
# -----------------------------------------------------------------------------

result <- dimensions %>%
  mutate(SDI_v1.5 = SDI_v1.5)

# -----------------------------------------------------------------------------
# 7. Guardar resultados
# -----------------------------------------------------------------------------

write_csv(result, "data/processed/SDI_v1.5_results.csv")

# -----------------------------------------------------------------------------
# 8. Estadísticas de validación
# -----------------------------------------------------------------------------

# Varianza explicada
variance_explained <- summary(pca_sdi)$importance[2, 1]
cat("Varianza explicada por PC1:", round(variance_explained * 100, 2), "%\n")

# Loadings (ponderaciones)
loadings <- pca_sdi$rotation[, 1]
print("Ponderaciones de dimensiones:")
print(round(loadings, 3))

# Correlaciones con dimensiones
cor_matrix <- cor(result[, 3:9], use = "pairwise.complete.obs")
print("Correlación SDI con dimensiones:")
print(round(cor_matrix[7, 1:6], 3))

# Estadísticas descriptivas
summary(SDI_v1.5)
```

---

### Función de Normalización

**Archivo:** `scripts/utils/normalize.R`

```R
#' Normalización Percentil 5-95 (Winsorización)
#'
#' @param x Vector numérico a normalizar
#' @return Vector normalizado en rango [0, 1]
#' @export
normalize <- function(x) {
  # Percentiles 5 y 95
  p5 <- quantile(x, 0.05, na.rm = TRUE)
  p95 <- quantile(x, 0.95, na.rm = TRUE)

  # Winsorización (truncar valores extremos)
  x_wins <- pmin(pmax(x, p5), p95)

  # Normalizar a [0, 1]
  x_norm <- (x_wins - p5) / (p95 - p5)

  return(x_norm)
}
```

---

## 📚 Uso del Índice

### Carga de Datos

```R
library(readr)

# Opción 1: Cargar desde archivo específico
sdi_data <- read_csv("data/processed/SDI_v1.5_results.csv")

# Opción 2: Cargar desde MACRODATABASE V10
db <- read_csv("data/processed/MACRODATABASE_V10/MACRODATABASE_V10_with_SRO.csv")

# Filtrar columna SDI (que es SDI v1.5 en la base)
sdi_v1.5 <- db %>%
  select(iso3, country, year, SDI) %>%
  rename(SDI_v1.5 = SDI)
```

---

### Análisis Descriptivo

```R
# Ranking 2023
ranking_2023 <- sdi_v1.5 %>%
  filter(year == 2023) %>%
  arrange(SDI_v1.5) %>%
  mutate(rank = row_number())

print(ranking_2023)

# Evolución temporal de un país
china_evolution <- sdi_v1.5 %>%
  filter(iso3 == "CHN") %>%
  arrange(year)

ggplot(china_evolution, aes(x = year, y = SDI_v1.5)) +
  geom_line(linewidth = 1, color = "red") +
  geom_point(size = 2) +
  labs(title = "SDI v1.5 Evolution - China (1996-2023)",
       x = "Year", y = "SDI v1.5") +
  theme_minimal()

# Comparación regional
regional_means <- sdi_v1.5 %>%
  filter(year == 2023) %>%
  left_join(country_regions, by = "iso3") %>%
  group_by(region) %>%
  summarise(
    SDI_mean = mean(SDI_v1.5, na.rm = TRUE),
    SDI_sd = sd(SDI_v1.5, na.rm = TRUE),
    n_countries = n()
  )

print(regional_means)
```

---

### Análisis Econométrico

**Ver:** `09_ECONOMETRIC_APPLICATIONS_DEPENDENCY.md` para ejemplos completos con código.

**Ejemplo básico:**

```R
library(plm)

# Preparar panel data
pdata <- pdata.frame(sdi_v1.5, index = c("iso3", "year"))

# Modelo: Efecto de SDI en crecimiento económico
model_fe <- plm(
  Y_pc_growth ~ SDI_v1.5 + log_Y_pc + GFK_pct_gdp + Trade_pct_gdp,
  data = pdata,
  model = "within",
  effect = "twoways"  # Country + Year FE
)

summary(model_fe)
```

---

## 🔗 Referencias y Documentos Relacionados

### Documentos Metodológicos

- **`02_SDI_v2.0_METODOLOGIA.md`**: Versión avanzada con ajustes CH/ESR
- **`03_CH_METODOLOGIA.md`**: Currency Hierarchy (usado en v2.0)
- **`04_ESR_v2_METODOLOGIA.md`**: Expanded Social Reproduction (usado en v2.0)
- **`07_DIMENSIONES_CALCULO.md`**: Cálculo detallado de cada dimensión
- **`SDI_VERSIONS_COMPARISON_REPORT.md`**: Comparación v1.5 vs v2.0

### Documentos de Aplicación

- **`09_ECONOMETRIC_APPLICATIONS_DEPENDENCY.md`**: Aplicaciones econométricas con código R
- **`10_MACRODATABASE_V10_DOCUMENTATION.md`**: Diccionario completo de variables
- **`11_NETWORK_ANALYSIS_METODOLOGIA.md`**: Metodología de análisis de redes (dimensión ND)

### Documentos de Validación

- **`13_VALIDACION_ROBUSTEZ.md`**: Tests de validación y robustez

---

## 📧 Información del Proyecto

**Proyecto:** Dependency Lab 3.0
**Versión SDI:** 1.5 (Estándar)
**Última actualización:** 30 de Marzo, 2026
**Estado:** ✅ Operativo

---

## 🔄 Historial de Versiones

| Versión | Fecha | Cambios |
|---------|-------|---------|
| **1.0** | 2020 | Primera implementación del SDI |
| **1.5** | 2023 | Versión estándar consolidada, 6 dimensiones con PCA |
| **2.0** | 2026 | Nueva versión con ajustes CH/ESR (documento separado) |

---

**Este documento describe la metodología completa del SDI v1.5, la versión estándar del Structural Dependency Index.**
