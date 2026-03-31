# SDI v2.0 - METODOLOGÍA COMPLETA
## Structural Dependency Index versión 2.0

**Fecha:** 30 de Marzo, 2026
**Versión:** 2.0
**Estado:** ✅ Operativo
**Script:** `scripts/04_calculate_SDI_v2.0.R`

---

## ⚠️ IMPORTANTE: CH Y ESR SON COMPLEMENTOS DE SDI v2.0

**SDI v2.0 integra CH y ESR como moduladores, NO como índices separados.**

El **SDI v2.0** utiliza dos índices complementarios para ajustar dimensiones específicas de dependencia:

1. **Currency Hierarchy (CH)** modula **Financial Dependency (FD):**
   ```
   FD_adj_v2 = FD × (1 + 0.5 × (1 - CH))
   ```

2. **Expanded Social Reproduction (ESR v2)** modula **Distributive Dependency (DD):**
   ```
   DD_adj_v2 = DD × (1 + 0.5 × (1 - ESR_v2))
   ```

**Significado:**
- CH y ESR **NO son índices independientes** de desarrollo o autonomía
- CH y ESR **existen exclusivamente** para ajustar SDI v2.0
- Análisis de CH o ESR **aislados** carece de sentido teórico
- El índice principal es **SDI v2.0**, que integra 6 dimensiones (2 de ellas moduladas)

**Uso correcto en investigación:**
- ✅ Reportar **SDI v2.0** como índice principal de dependencia estructural
- ✅ Mencionar que FD está ajustada por jerarquía monetaria (CH)
- ✅ Mencionar que DD está ajustada por reproducción social (ESR v2)
- ✅ Analizar interacciones: "SDI v2.0 × CH" o "SDI v2.0 × ESR v2"
- ❌ NO reportar rankings de CH o ESR v2 como medidas standalone
- ❌ NO interpretar CH como "poder monetario global" sin contexto de dependencia
- ❌ NO interpretar ESR v2 como "índice de bienestar social" independiente

---

## 📋 Resumen Ejecutivo

El **SDI v2.0** (Structural Dependency Index versión 2.0) es un índice sintético que mide la dependencia estructural de países en la economía global, incorporando ajustes por **jerarquía monetaria (CH)** y **reproducción social expandida (ESR v2)**.

**Diferencia clave con v1.5:** SDI v2.0 modula las dimensiones de dependencia financiera (FD) y distributiva (DD) según la posición en la jerarquía monetaria internacional y las capacidades de reproducción social, reflejando mejor las asimetrías de poder en el sistema mundial.

---

## 🎯 Definición

### Fórmula General

```
SDI_v2.0 = PCA(CD, FD_adj, PD, TD, ND, DD_adj)

Donde:
- FD_adj = FD × (1 + 0.5 × (1 - CH))
- DD_adj = DD × (1 + 0.5 × (1 - ESR_v2))
```

### Interpretación

- **Rango:** [0, 1]
- **0:** Mínima dependencia estructural (autonomía máxima)
- **1:** Máxima dependencia estructural
- **Valores típicos:** 0.15-0.85

---

## 🔬 Dimensiones de Dependencia

### Dimensiones Base (No ajustadas)

| Código | Nombre | Descripción | Rango |
|--------|--------|-------------|-------|
| **CD** | Commercial Dependency | Concentración de exportaciones y dependencia de productos primarios | [0,1] |
| **PD** | Productive Dependency | Dependencia tecnológica y productiva (high-tech imports, maquila) | [0,1] |
| **TD** | Technological Dependency | Rezago tecnológico (patents, R&D, tech imports) | [0,1] |
| **ND** | Network Dependency | Posición en redes globales de valor (GVC participation, BACI) | [0,1] |

### Dimensiones Ajustadas

#### 1. FD_adj - Financial Dependency Ajustada

**Fórmula:**
```
FD_adj = FD × (1 + 0.5 × (1 - CH))
```

**Componentes:**
- **FD:** Financial Dependency base (deuda externa, inversión de cartera, etc.)
- **CH:** Currency Hierarchy Index [0,1]

**Lógica del ajuste:**
- Si `CH = 1` (moneda hegemónica, ej: USD):
  - Factor = (1 + 0.5 × 0) = 1.0
  - `FD_adj = FD × 1.0` (sin cambio)

- Si `CH = 0` (moneda subordinada):
  - Factor = (1 + 0.5 × 1) = 1.5
  - `FD_adj = FD × 1.5` (aumenta 50%)

**Interpretación:** Países con monedas débiles (bajo CH) sufren mayor dependencia financiera porque:
- Pagan primas de riesgo más altas
- Tienen menor acceso a liquidez en crisis
- Enfrentan mayor volatilidad cambiaria

**Ejemplo:**
```
País A: FD = 0.6, CH = 0.2
FD_adj = 0.6 × (1 + 0.5 × 0.8) = 0.6 × 1.4 = 0.84

País B: FD = 0.6, CH = 0.9
FD_adj = 0.6 × (1 + 0.5 × 0.1) = 0.6 × 1.05 = 0.63
```

---

#### 2. DD_adj - Distributive Dependency Ajustada

**Fórmula:**
```
DD_adj = DD × (1 + 0.5 × (1 - ESR_v2))
```

**Componentes:**
- **DD:** Distributive Dependency base (remesas, ayuda externa, FDI)
- **ESR_v2:** Expanded Social Reproduction Index [0,1]

**Lógica del ajuste:**
- Si `ESR_v2 = 1` (alta capacidad de reproducción social):
  - Factor = (1 + 0.5 × 0) = 1.0
  - `DD_adj = DD × 1.0` (sin cambio)

- Si `ESR_v2 = 0` (baja capacidad de reproducción social):
  - Factor = (1 + 0.5 × 1) = 1.5
  - `DD_adj = DD × 1.5` (aumenta 50%)

**Interpretación:** Países con menor ESR dependen más de flujos externos (remesas, ayuda) para sostener condiciones de vida básicas.

**Ejemplo:**
```
País A: DD = 0.5, ESR_v2 = 0.3
DD_adj = 0.5 × (1 + 0.5 × 0.7) = 0.5 × 1.35 = 0.675

País B: DD = 0.5, ESR_v2 = 0.8
DD_adj = 0.5 × (1 + 0.5 × 0.2) = 0.5 × 1.1 = 0.55
```

---

## 📊 Método de Agregación: PCA

### Justificación Metodológica

Se utiliza **Principal Component Analysis (PCA)** porque:

1. **Captura estructura latente** de covarianza entre dimensiones
2. **Reduce dimensionalidad** preservando información (PC1 concentra ~35-45% varianza)
3. **Ponderaciones endógenas** (no arbitrarias)
4. **Ortogonalidad** de componentes

### Procedimiento

#### Paso 1: Preparar datos
```R
# Seleccionar las 6 dimensiones
pca_input <- data %>%
  select(CD, FD_adj, PD, TD, ND, DD_adj)
```

#### Paso 2: Ejecutar PCA
```R
library(FactoMineR)

# PCA con estandarización
pca_result <- PCA(
  pca_input,
  scale.unit = TRUE,  # Estandarizar variables
  ncp = 6,            # Calcular 6 componentes
  graph = FALSE
)
```

**Parámetros:**
- `scale.unit = TRUE`: Variables se estandarizan (media=0, sd=1) antes de PCA
- Esto asegura que todas las dimensiones tengan igual peso inicial
- Sin estandarización, dimensiones con mayor varianza dominarían

#### Paso 3: Extraer PC1
```R
# Extraer scores del primer componente principal
pc1_scores <- pca_result$ind$coord[, 1]
```

#### Paso 4: Normalizar a [0,1]
```R
# Normalización min-max
SDI_v2.0 <- (pc1_scores - min(pc1_scores)) /
            (max(pc1_scores) - min(pc1_scores))
```

**Resultado:** Índice normalizado donde:
- **0 = País con menor dependencia estructural**
- **1 = País con mayor dependencia estructural**

---

## 📈 Varianza Explicada

**Criterio de validez:** PC1 debe explicar > 35% de varianza total

**Resultados típicos:**
```
PC1: ~40-45% de varianza
PC2: ~15-20% de varianza
PC3: ~10-12% de varianza
...
Acumulado PC1-PC3: ~65-75%
```

**Interpretación:** PC1 > 35% indica que existe una **dimensión latente común** de dependencia estructural que justifica el índice sintético.

---

## 🗂️ Datos y Cobertura

### Cobertura

- **Países:** 30
- **Período:** 1996-2023
- **Observaciones:** ~8,300 (país-año)
- **Frecuencia:** Anual

### Por qué 30 países (no 42)?

SDI v2.0 requiere:
1. **6 dimensiones completas** (CD, FD, PD, TD, ND, DD)
2. **CH disponible** (para FD_adj)
3. **ESR v2 disponible** (para DD_adj)

**Países sin SDI v2.0:** Generalmente por falta de datos de ND (Network Dependency), que requiere datos bilaterales de comercio (BACI).

---

## 🔄 Diferencias con SDI v1.5

### Comparación Metodológica

| Aspecto | SDI v1.5 | SDI v2.0 |
|---------|----------|----------|
| **Dimensiones** | CD, FD, PD, TD, ND, DD | CD, FD_adj, PD, TD, ND, DD_adj |
| **Ajustes** | Ninguno | CH (FD), ESR_v2 (DD) |
| **Países** | 31 | 30 |
| **Media** | 0.463 | 0.432 |
| **Correlación** | - | 0.938 con v1.5 |

### Correlaciones

```
SDI v1.5 vs SDI v2.0: r = 0.938 (n = 828)
```

**Interpretación:** Alta correlación pero diferencias sistemáticas según CH y ESR.

### Diferencias Promedio (v2.0 - v1.5)

- **Media:** -0.044 (v2.0 es ligeramente menor)
- **Mediana:** -0.044
- **SD:** 0.076
- **Rango:** [-0.27, +0.14]

### Países con Mayores Diferencias

#### ⬆️ Aumentos más grandes (v2.0 > v1.5):
| País | v1.5 | v2.0 | Diferencia | % |
|------|------|------|------------|---|
| Perú | 0.631 | 0.718 | +0.087 | +13.7% |
| Suiza | 0.203 | 0.284 | +0.081 | +39.9% |
| Colombia | 0.666 | 0.744 | +0.077 | +11.6% |
| Brasil | 0.599 | 0.666 | +0.067 | +11.1% |

**Explicación:** Países con bajo CH y/o bajo ESR ven aumentar su SDI en v2.0.

#### ⬇️ Disminuciones más grandes (v2.0 < v1.5):
| País | v1.5 | v2.0 | Diferencia | % |
|------|------|------|------------|---|
| Malaysia | 0.785 | 0.568 | -0.218 | -27.7% |
| China | 0.332 | 0.160 | -0.172 | -51.7% |
| India | 0.551 | 0.460 | -0.091 | -16.4% |
| Italia | 0.403 | 0.322 | -0.081 | -20.0% |

**Explicación:** Países con alto CH y/o alto ESR ven disminuir su SDI en v2.0.

---

## 💻 Implementación Computacional

### Script Principal

**Ubicación:** `scripts/04_calculate_SDI_v2.0.R`

### Dependencias

```R
library(dplyr)      # Manipulación de datos
library(readr)      # Lectura/escritura CSV
library(tidyr)      # Reestructuración de datos
library(FactoMineR) # PCA
```

### Pipeline de Ejecución

```bash
# 1. Calcular dimensiones base (CD, FD, PD, TD, ND, DD)
Rscript scripts/00_calculate_dimensions.R

# 2. Calcular CH
Rscript scripts/01_build_CH.R
Rscript scripts/02_calculate_FD_v2.0.R  # FD_adj

# 3. Calcular ESR v2
Rscript scripts/02_calculate_ESR_v2.R
Rscript scripts/03_calculate_DD_adj.R  # DD_adj

# 4. Calcular SDI v2.0
Rscript scripts/04_calculate_SDI_v2.0.R
```

### Archivos de Salida

```
data/processed/
├── SDI_v2.0_panel_long.csv     # Formato largo (país-año-SDI)
├── SDI_v2.0_panel_wide.csv     # Formato ancho (años como columnas)
├── SDI_v2.0_rankings.csv       # Rankings por año
└── SDI_v2.0_pca_results.csv    # Cargas, varianza explicada
```

---

## ✅ Criterios de Calidad

### 1. Completitud de Datos

**Requerimiento:** Todas las 6 dimensiones disponibles para año-país

```R
# Filtro aplicado
sdi_complete <- sdi_data %>%
  filter(
    !is.na(CD), !is.na(FD_adj), !is.na(PD),
    !is.na(TD), !is.na(ND), !is.na(DD_adj)
  )
```

**Tasa de completitud:** ~30% de observaciones potenciales (30 de 42 países)

### 2. Varianza Explicada

**Criterio:** PC1 > 35%

**Resultado típico:** 40-45%

**Validación:**
```R
if(variance$variance_pct[1] > 35) {
  cat("✅ PC1 > 35%: Buena representación unidimensional\n")
} else {
  cat("⚠️  PC1 < 35%: Considerar índice multidimensional\n")
}
```

### 3. Validación de Ajustes

**Verificar que ajustes son realistas:**

```R
# FD_adj debe ser entre FD y 1.5*FD
stopifnot(all(FD_adj >= FD & FD_adj <= FD * 1.5, na.rm = TRUE))

# DD_adj debe ser entre DD y 1.5*DD
stopifnot(all(DD_adj >= DD & DD_adj <= DD * 1.5, na.rm = TRUE))
```

---

## 📚 Referencias Metodológicas

### Fundamentos Teóricos

1. **Dependencia Estructural:**
   - Prebisch, R. (1950). *The Economic Development of Latin America*
   - Cardoso, F. H., & Faletto, E. (1979). *Dependency and Development in Latin America*
   - Amin, S. (1976). *Unequal Development*

2. **Jerarquía Monetaria:**
   - Cohen, B. J. (1998). *The Geography of Money*
   - Kaltenbrunner, A., & Painceira, J. P. (2018). "Subordinated financial integration and financialisation in emerging capitalist economies". *New Political Economy*

3. **Reproducción Social:**
   - Bhattacharya, T., ed. (2017). *Social Reproduction Theory*
   - Fraser, N. (2016). "Contradictions of Capital and Care". *New Left Review*

### Metodología Estadística

1. **PCA (Principal Component Analysis):**
   - Jolliffe, I. T. (2002). *Principal Component Analysis*. Springer.
   - Husson, F., Lê, S., & Pagès, J. (2017). *Exploratory Multivariate Analysis by Example Using R*

2. **Índices Sintéticos:**
   - OECD (2008). *Handbook on Constructing Composite Indicators*
   - Nardo, M., et al. (2005). *Tools for Composite Indicators Building*. European Commission.

---

## 🔧 Mantenimiento y Actualizaciones

### Frecuencia de Actualización

- **Anual:** Incorporar nuevo año de datos cuando WDI actualiza (típicamente junio-julio)
- **Revisión metodológica:** Cada 2-3 años

### Changelog

**v2.0 (2024):**
- ✅ Incorporación de CH en FD
- ✅ Incorporación de ESR v2 en DD
- ✅ Ajustes a 6 dimensiones

**v1.5 (2023):**
- Base sin ajustes
- 6 dimensiones simples

---

## 📧 Contacto

**Proyecto:** Dependency Lab 3.0
**Script:** `scripts/04_calculate_SDI_v2.0.R`
**Última actualización:** 2026-03-30

---

**⚠️ NOTA IMPORTANTE:** Este índice es complementario al SDI v1.5, no un reemplazo. Ambas versiones deben mantenerse en MACRODATABASE para análisis comparativos.
