# 📊 SDI v2.0 - Synthetic Dependency Index
## Metodología Completa

**Versión**: 2.0
**Fecha**: Marzo 2026
**Autores**: Emiliano López + Claude
**Base de datos**: MACRODATABASE_V9

---

## 🎯 1. RESUMEN EJECUTIVO

El **Synthetic Dependency Index v2.0 (SDI v2.0)** es un índice compuesto que mide la dependencia estructural de los países en el sistema económico global. Integra seis dimensiones de dependencia, dos de ellas ajustadas por factores estructurales (jerarquía monetaria y provisión social estatal).

### Características principales:
- **Método**: Principal Component Analysis (PCA)
- **Rango**: [0, 1] (0 = mínima dependencia, 1 = máxima dependencia)
- **Período**: 1995-2023
- **Cobertura**: 30 países con datos completos para PCA (43 países en total en base)
- **Varianza explicada**: PC1 = 47.0%

### Cambios clave vs SDI v1.5:
1. **FD_v2.0**: Usa deuda en moneda extranjera (no deuda total)
2. **FD_adj**: Ajustado por Currency Hierarchy (CH)
3. **DD_adj**: Ajustado por Expanded Social Reproduction v2 (ESR_v2)
4. **ESR_v2**: Usa life expectancy (no health expenditure)

---

## 🔧 2. ARQUITECTURA DEL ÍNDICE

### 2.1 Fórmula General

```
SDI_v2.0 = PCA(CD, FD_adj, PD, TD, ND, DD_adj)
```

Donde PCA extrae el primer componente principal (PC1) y lo normaliza a [0, 1].

### 2.2 Dimensiones

| Dimensión | Nombre | Descripción | Fuente V8 | Ajuste |
|-----------|--------|-------------|-----------|--------|
| **CD** | Commercial Dependency | Dependencia comercial | MACRODATABASE_V8 | No ajustado |
| **FD_adj** | Financial Dependency | Dependencia financiera | **Reconstruido + CH** | ✅ Ajustado |
| **PD** | Productive Dependency | Dependencia productiva | MACRODATABASE_V8 | No ajustado |
| **TD** | Technological Dependency | Dependencia tecnológica | MACRODATABASE_V8 | No ajustado |
| **ND** | Natural Dependency | Dependencia de recursos naturales | MACRODATABASE_V8 | No ajustado |
| **DD_adj** | Distributive Dependency | Dependencia distributiva | **ESR_v2** | ✅ Ajustado |

---

## 📐 3. METODOLOGÍA DETALLADA

### 3.1 FD_v2.0 (Financial Dependency v2.0)

#### **Problema en FD v1.5:**
- Usaba `Debt_ratio` = Deuda total / GDP
- No diferenciaba entre:
  - USA: Deuda alta pero en **USD** (su propia moneda) → Baja vulnerabilidad
  - Perú: Deuda alta pero en **USD** (moneda extranjera) → Alta vulnerabilidad

#### **Solución en FD_v2.0:**
```r
# Componentes:
# 1. fc_debt_ratio: Foreign Currency Debt / Total Debt (de CH)
# 2. Capital_Flight: FD_comp2 (de MACRODATABASE_V8)
# 3. XR_Volatility: FD_comp3 (de MACRODATABASE_V8)

# Normalización percentil 5-95:
fc_debt_norm = normalize_p95(fc_debt_ratio, direction = "direct")
cap_flight_norm = FD_comp2  # Ya normalizado
xr_vol_norm = FD_comp3       # Ya normalizado

# Cálculo:
FD_v2.0 = (fc_debt_norm + cap_flight_norm + xr_vol_norm) / 3
```

#### **Normalización percentil 5-95:**
```r
normalize_p95 <- function(x, direction = "direct") {
  p5 <- quantile(x, 0.05, na.rm = TRUE)
  p95 <- quantile(x, 0.95, na.rm = TRUE)

  x_norm <- (x - p5) / (p95 - p5)

  if (direction == "inverse") {
    x_norm <- 1 - x_norm
  }

  x_norm <- pmax(0, pmin(1, x_norm))  # Truncar en [0,1]
  return(x_norm)
}
```

#### **Resultados 2020:**
| País | fc_debt_ratio | FD_v2.0 | Interpretación |
|------|---------------|---------|----------------|
| Perú | 1.00 | 0.607 | Alta vulnerabilidad (deuda en USD) |
| Tailandia | 0.742 | 0.429 | Vulnerabilidad media-alta |
| USA | 0.00 | 0.291 | Baja vulnerabilidad (deuda en USD) |
| China | 0.00 | 0.035 | Muy baja vulnerabilidad |

---

### 3.2 FD_adj (Financial Dependency Ajustado por CH)

#### **Justificación teórica:**
La jerarquía monetaria (CH) modera la vulnerabilidad financiera. Países con monedas de reserva (USA, Eurozona) tienen **menor vulnerabilidad** ante el mismo nivel de deuda externa que países periféricos.

#### **Fórmula:**
```r
FD_adj = FD_v2.0 × (1 + 0.5 × (1 - CH))
```

#### **Interpretación:**
- **CH = 1** (moneda de reserva, ej: USD) → `FD_adj = FD_v2.0 × 1.0` (sin amplificación)
- **CH = 0** (moneda periférica) → `FD_adj = FD_v2.0 × 1.5` (+50% amplificación)

#### **Resultados 2020:**
| País | CH | FD_v2.0 | FD_adj | % Cambio |
|------|----|---------| -------|----------|
| Perú | 0.000 | 0.607 | 0.910 | +50.0% |
| Tailandia | 0.190 | 0.429 | 0.602 | +40.5% |
| China | 0.441 | 0.035 | 0.045 | +27.9% |
| USA | 0.882 | 0.291 | 0.308 | +5.9% |

**Correlación CH × % cambio FD: -1.000** (perfecto: menor CH → mayor amplificación)

---

### 3.3 ESR_v2 (Expanded Social Reproduction v2)

#### **Problema en ESR v1:**
- Usaba `health_exp_pct_gdp` (gasto en salud / GDP)
- Sesgo: Favorecía sistemas **caros** sobre sistemas **eficientes**
- Ejemplo:
  - USA: 16.8% GDP en salud → ESR alto
  - China: 5.1% GDP en salud → ESR bajo
  - **PERO**: China tiene mejor esperanza de vida per cápita en relación a su gasto

#### **Solución en ESR_v2:**
Reemplazar `health_exp` (input) por `life_expectancy` (outcome)

#### **Fórmula:**
```r
ESR_v2 = (life_exp_norm + education_norm + flfp_norm + mmr_norm + food_norm) / 5
```

#### **Componentes:**
| Variable | Descripción | Fuente | Normalización |
|----------|-------------|--------|---------------|
| `life_expectancy` | Esperanza de vida al nacer (años) | World Bank WDI | Percentil 5-95, directo |
| `education_exp` | Gasto en educación % GDP | Eurostat/OECD | Percentil 5-95, directo |
| `flfp` | Female Labor Force Participation | ILO | Percentil 5-95, directo |
| `mmr` | Maternal Mortality Ratio | WHO | Percentil 5-95, **inverso** |
| `food_sov` | Food Sovereignty Index | FAO | Percentil 5-95, directo |

#### **Resultados 2020:**
| País | ESR_v1 | ESR_v2 | Cambio | Life Exp | Health Exp |
|------|--------|--------|--------|----------|------------|
| Noruega | 0.713 | 0.812 | +0.099 (+14%) | 80.8 | 9.1% |
| China | 0.563 | 0.634 | +0.071 (+13%) | 78.0 | 5.1% |
| USA | 0.734 | 0.712 | -0.022 (-3%) | 77.0 | 16.8% |

**Cambio conceptual**: ESR_v2 mide **provisión efectiva**, no solo esfuerzo fiscal.

---

### 3.4 DD_adj (Distributive Dependency Ajustado por ESR_v2)

#### **Justificación teórica:**
ESR_v2 (provisión social estatal) modera la dependencia distributiva. Países con fuerte provisión social estatal tienen **menor dependencia** del mercado laboral y las cadenas de valor globales para reproducción social.

#### **Fórmula:**
```r
DD_adj = DD × (1 + 0.5 × (1 - ESR_v2))
```

#### **Interpretación:**
- **ESR_v2 = 1** (máxima provisión social) → `DD_adj = DD × 1.0` (sin amplificación)
- **ESR_v2 = 0** (mínima provisión social) → `DD_adj = DD × 1.5` (+50% amplificación)

#### **Resultados 2020:**
| País | ESR_v2 | DD | DD_adj | % Cambio |
|------|--------|----|--------|----------|
| Perú | 0.606 | 0.420 | 0.503 | +19.7% |
| Tailandia | 0.622 | 0.694 | 0.825 | +18.9% |
| USA | 0.671 | 0.112 | 0.130 | +16.4% |
| Alemania | 0.730 | 0.146 | 0.166 | +13.5% |

**Correlación ESR_v2 × % cambio DD: -1.000** (perfecto: menor ESR → mayor amplificación)

---

### 3.5 PCA (Principal Component Analysis)

#### **Input:**
Matriz de 6 dimensiones × N observaciones completas:
```r
pca_input <- data.frame(
  CD,      # Commercial Dependency
  FD_adj,  # Financial Dependency ajustado
  PD,      # Productive Dependency
  TD,      # Technological Dependency
  ND,      # Natural Dependency
  DD_adj   # Distributive Dependency ajustado
)
```

#### **Proceso:**
```r
library(FactoMineR)

# PCA con estandarización
pca_result <- PCA(pca_input, scale.unit = TRUE, ncp = 6, graph = FALSE)

# Extraer PC1
pc1_scores <- pca_result$ind$coord[, 1]

# Normalizar a [0, 1]
SDI_v2.0 = (pc1_scores - min(pc1_scores)) / (max(pc1_scores) - min(pc1_scores))
```

#### **Varianza explicada:**
| Componente | Varianza % | Acumulada % |
|------------|-----------|-------------|
| PC1 | **47.0%** | 47.0% |
| PC2 | 17.2% | 64.2% |
| PC3 | 12.9% | 77.1% |

✅ **PC1 > 35%**: Buena representación unidimensional

#### **Loadings (Cargas en PC1):**
| Variable | Loading | Interpretación |
|----------|---------|----------------|
| DD_adj | **0.850** | Más influyente |
| PD | **0.820** | Muy influyente |
| TD | 0.636 | Influyente |
| FD_adj | 0.629 | Influyente |
| ND | 0.606 | Influyente |
| CD | 0.506 | Moderadamente influyente |

**Todas las variables tienen |loading| > 0.4** → Contribuyen significativamente a SDI v2.0

---

## 📊 4. RESULTADOS Y RANKINGS

### 4.1 Ranking 2023 (Top 10 y Bottom 10)

#### 🔴 Países MÁS dependientes (2023):
| Rank | País | SDI v2.0 |
|------|------|----------|
| 1 | Tailandia | 0.867 |
| 2 | México | 0.831 |
| 3 | Colombia | 0.762 |
| 4 | Perú | 0.700 |
| 5 | Malasia | 0.693 |
| 6 | Argentina | 0.671 |
| 7 | Chile | 0.578 |
| 8 | Irlanda | 0.577 |
| 9 | Brasil | 0.559 |
| 10 | India | 0.467 |

#### 🟢 Países MENOS dependientes (2023):
| Rank | País | SDI v2.0 |
|------|------|----------|
| 29 | Estados Unidos | 0.086 |
| 28 | China | 0.149 |
| 27 | Alemania | 0.155 |
| 26 | Noruega | 0.223 |
| 25 | Corea del Sur | 0.252 |
| 24 | Suiza | 0.268 |
| 23 | Países Bajos | 0.287 |
| 22 | Dinamarca | 0.292 |
| 21 | Bélgica | 0.300 |
| 20 | Francia | 0.325 |

### 4.2 Estadísticas 2023
- **N**: 29 países
- **Media**: 0.433
- **Mediana**: 0.398
- **Desviación estándar**: 0.206
- **Rango**: [0.086, 0.867]

### 4.3 Coherencia teórica
✅ **Periferia/Semi-periferia** (América Latina, Sudeste Asiático): SDI alto (0.6-0.9)
✅ **Centro** (USA, Alemania, China): SDI bajo (0.1-0.2)
✅ **Economías rentistas** (Noruega): SDI muy bajo (0.22)

---

## 🗂️ 5. VARIABLES EN MACRODATABASE_V9

### 5.1 Índices principales
| Variable | Descripción | Rango |
|----------|-------------|-------|
| `SDI_v2.0` | Synthetic Dependency Index v2.0 | [0, 1] |
| `CH_index` | Currency Hierarchy Index | [0, 1] |
| `ESR_v2` | Expanded Social Reproduction v2 | [0, 1] |

### 5.2 Dimensiones ajustadas
| Variable | Descripción | Rango |
|----------|-------------|-------|
| `FD_adj_v2` | Financial Dependency ajustado por CH | [-∞, +∞] |
| `DD_adj_v2` | Distributive Dependency ajustado por ESR_v2 | [0, +∞] |

### 5.3 Componentes CH (Currency Hierarchy)
| Variable | Descripción | Fuente |
|----------|-------------|--------|
| `CH_fc_debt_inverted` | 1 - (FC debt / Total debt) | BIS |
| `CH_fc_debt_ratio` | Foreign Currency Debt / Total Debt | BIS |
| `CH_sdr_weight` | Peso en canasta SDR | IMF |
| `CH_swap_access` | Acceso a swap lines (0/1) | Swap databases |
| `CH_fx_reserves` | % de reservas globales FX | IMF COFER |

### 5.4 Componentes ESR_v2
| Variable | Descripción | Fuente |
|----------|-------------|--------|
| `ESR_life_exp` | Esperanza de vida (años) | World Bank WDI |
| `ESR_life_exp_norm` | Life expectancy normalizado | Calculado |
| `ESR_education_norm` | Education expenditure normalizado | Calculado |
| `ESR_flfp_norm` | Female labor force participation norm. | Calculado |
| `ESR_mmr_norm` | Maternal mortality ratio norm. (invertido) | Calculado |
| `ESR_food_norm` | Food sovereignty normalizado | Calculado |

---

## 📈 6. COBERTURA Y DISPONIBILIDAD

### 6.1 Cobertura temporal
- **MACRODATABASE_V9**: 1995-2023 (29 años)
- **SDI_v2.0**: 2001-2023 (23 años)
  - Limitado por disponibilidad de datos completos de las 6 dimensiones

### 6.2 Cobertura geográfica
- **Total países en V9**: 43
- **Países con SDI_v2.0**: 30 (con al menos 1 año de datos completos)
- **Países en ranking 2023**: 29

### 6.3 Completitud (sobre 1219 observaciones totales)
| Variable | Observaciones | % Cobertura |
|----------|---------------|-------------|
| SDI_v2.0 | 681 | 55.9% |
| FD_adj | 681 | 55.9% |
| DD_adj | 681 | 55.9% |
| CH_index | 805 | 66.0% |
| ESR_v2 | 1008 | 82.7% |

---

## 🔍 7. INTERPRETACIÓN Y USO

### 7.1 Interpretación de valores
- **SDI < 0.3**: Baja dependencia estructural (centro, economías avanzadas autónomas)
- **0.3 ≤ SDI < 0.6**: Dependencia moderada (semi-periferia)
- **SDI ≥ 0.6**: Alta dependencia estructural (periferia)

### 7.2 Dimensiones más influyentes
Según loadings de PC1:
1. **DD_adj** (0.850): Dependencia distributiva modulada por provisión social
2. **PD** (0.820): Dependencia productiva en cadenas de valor
3. **TD** (0.636): Dependencia tecnológica
4. **FD_adj** (0.629): Vulnerabilidad financiera modulada por jerarquía monetaria

### 7.3 Casos de estudio

#### **Tailandia (SDI = 0.867)**
- Alto en todas dimensiones excepto CD
- FD_adj alto (vulnerabilidad financiera + CH bajo)
- DD_adj muy alto (dependencia distributiva + ESR medio-bajo)

#### **USA (SDI = 0.086)**
- Bajo en todas dimensiones
- FD_adj moderado (deuda alta pero en USD → CH alto modera)
- DD_adj muy bajo (economía diversificada + ESR medio)

#### **China (SDI = 0.149)**
- CD muy bajo (poca dependencia comercial)
- FD_adj muy bajo (controles de capital + deuda en CNY)
- DD_adj moderado (provisión social mejorando → ESR_v2 sube)

---

## ⚠️ 8. LIMITACIONES

### 8.1 Metodológicas
1. **PCA asume linealidad**: Las relaciones entre dimensiones pueden ser no-lineales
2. **Pesos iguales iniciales**: Todas las dimensiones entran con igual peso antes de PCA
3. **Sensibilidad a outliers**: Percentil 5-95 reduce pero no elimina

### 8.2 De datos
1. **Cobertura limitada**: Solo 30 países con datos completos para PCA
2. **Años faltantes**: Algunas series tienen gaps (ej: XR_Volatility 1996-1998)
3. **Calidad variable**: Datos de países periféricos menos confiables

### 8.3 Conceptuales
1. **Modulación ad-hoc**: Factor 0.5 en FD_adj y DD_adj es arbitrario (aunque teorizado)
2. **CH y ESR parciales**: No capturan toda la complejidad de jerarquía monetaria y provisión social
3. **Direccionalidad**: PCA no garantiza que PC1 sea "dependencia" (verificado ex-post por coherencia teórica)

---

## 📚 9. CAMBIOS VS SDI v1.5

### 9.1 Resumen de cambios

| Aspecto | SDI v1.5 | SDI v2.0 |
|---------|----------|----------|
| **FD componente 1** | Debt_ratio (total) | fc_debt_ratio (extranjera) |
| **FD ajuste** | No ajustado | Ajustado por CH |
| **DD ajuste** | No ajustado | Ajustado por ESR_v2 |
| **ESR salud** | health_exp (gasto) | life_expectancy (resultado) |
| **Dimensiones PCA** | 6 sin ajustes | 6 (2 ajustadas) |
| **PC1 varianza** | ~35% | 47.0% |

### 9.2 Impacto en rankings (2020)

#### Países que SUBEN en v2.0 vs v1.5:
- **Perú**: FD_v2.0 captura deuda en USD → SDI sube
- **China**: ESR_v2 reconoce eficiencia de salud → ESR sube, DD_adj baja
- **Países periféricos con CH bajo**: FD_adj amplificado

#### Países que BAJAN en v2.0 vs v1.5:
- **USA**: FD_v2.0 baja (deuda en USD no es vulnerable), ESR_v2 baja (gasto alto ≠ resultado)
- **Países centro con CH alto**: FD_adj moderado

---

## 🛠️ 10. ARCHIVOS Y SCRIPTS

### 10.1 Scripts de cálculo (en orden de ejecución)
| Script | Descripción | Output |
|--------|-------------|--------|
| `02_calculate_FD_v2.0.R` | Reconstruir FD con fc_debt_ratio | `FD_v2.0_panel.csv` |
| `02_calculate_ESR_v2.R` | Calcular ESR_v2 con life_expectancy | `ESR_v2_panel.csv` |
| `03_calculate_DD_adj.R` | Ajustar DD por ESR_v2 | `DD_adjusted_panel.csv` |
| `03_calculate_FD_adj.R` | Ajustar FD_v2.0 por CH | `FD_adjusted_panel.csv` |
| `04_calculate_SDI_v2.0.R` | PCA y normalización | `SDI_v2.0_PANEL.csv` |
| `05_show_ranking_2023.R` | Ranking 2023 | `SDI_v2.0_RANKING_2023.csv` |
| `06_consolidate_MACRODATABASE_V9.R` | Consolidar todo | `MACRODATABASE_V9_OFFICIAL.csv` |

### 10.2 Archivos de salida
```
data/processed/
├── FD_v2.0_panel.csv
├── ESR_v2_panel.csv
├── DD_adjusted_panel.csv
├── FD_adjusted_panel.csv
├── SDI_v2.0_PANEL.csv
├── SDI_v2.0_loadings.csv
├── SDI_v2.0_variance_explained.csv
├── SDI_v2.0_RANKING_2023.csv
└── MACRODATABASE_V9/
    ├── MACRODATABASE_V9_OFFICIAL.csv
    └── DICTIONARY_V9_NEW_VARIABLES.csv
```

---

## 📖 11. REFERENCIAS

### 11.1 Fuentes de datos
- **BIS**: Bank for International Settlements (Foreign Currency Debt)
- **World Bank WDI**: World Development Indicators (Life Expectancy)
- **IMF**: SDR basket weights, COFER database
- **Swap lines**: Federal Reserve, ECB, PBOC published agreements
- **MACRODATABASE_V8**: López (2025) - base original

### 11.2 Literatura
- **Jerarquía monetaria**: Cohen (1998, 2004), Vermeiren (2014), Murau et al. (2020)
- **Dependencia estructural**: Prebisch (1950), Dos Santos (1970), Marini (1973)
- **Reproducción social expandida**: Bhattacharya & Fraser (2017), Arruzza et al. (2019)
- **Indicadores compuestos**: OECD/JRC (2008) Handbook on Composite Indicators

---

## ✅ 12. VALIDACIÓN Y CALIDAD

### 12.1 Verificaciones implementadas
✅ **Direccionalidad**: Correlaciones CH × FD_adj y ESR_v2 × DD_adj = -1.000
✅ **Rango**: SDI_v2.0 ∈ [0, 1] para todos los valores
✅ **Coherencia teórica**: Rankings coherentes con teoría de dependencia
✅ **Varianza PCA**: PC1 explica 47% (>35% umbral)
✅ **Loadings**: Todas variables |loading| > 0.4

### 12.2 Casos de prueba (2020)
| País | SDI_v2.0 | Esperado | ✓ |
|------|----------|----------|---|
| Tailandia | 0.861 | Alto (periferia, CH bajo) | ✅ |
| Perú | 0.734 | Alto (periferia, deuda FX) | ✅ |
| USA | 0.052 | Bajo (centro, CH alto) | ✅ |
| China | 0.166 | Bajo (semi-periferia, controles) | ✅ |
| Alemania | 0.111 | Bajo (centro, CH medio-alto) | ✅ |

---

## 📧 13. CONTACTO Y SOPORTE

**Autor principal**: Emiliano López
**Desarrollo técnico**: Claude (Anthropic)
**Fecha de publicación**: Marzo 2026
**Versión**: 2.0

Para preguntas, reportar errores o solicitar acceso a datos:
- **Email**: [pending]
- **Repositorio**: [pending]

---

**Fin del documento metodológico SDI v2.0**

*Última actualización: Marzo 23, 2026*
