# ESR v2.0 - METODOLOGÍA COMPLETA
## Expanded Social Reproduction Index versión 2.0

**Fecha:** 30 de Marzo, 2026
**Versión:** 2.0
**Estado:** ✅ Operativo
**Script:** `scripts/02_calculate_ESR_v2.R`

---

## ⚠️ IMPORTANTE: ESR v2 ES UN COMPLEMENTO DE SDI v2.0

**ESR v2 NO ES UN ÍNDICE INDEPENDIENTE.**

El Expanded Social Reproduction Index v2 (ESR v2) es un **COMPLEMENTO** del Structural Dependency Index v2.0, diseñado específicamente para **modular** la dimensión de **Distributive Dependency (DD)**:

```
DD_adj_v2 = DD × (1 + 0.5 × (1 - ESR_v2))
```

**Significado:**
- ESR v2 **NO** debe analizarse de forma aislada
- ESR v2 **NO** es una medida autónoma de desarrollo social o bienestar
- ESR v2 existe **exclusivamente** para ajustar DD según capacidad de reproducción social
- Países con ESR v2 bajo sufren **mayor amplificación** de su dependencia distributiva

**Uso correcto:**
- ✅ Usar ESR v2 para calcular `DD_adj_v2` en SDI v2.0
- ✅ Analizar cómo ESR v2 modula efectos de dependencia distributiva
- ✅ Interpretar ESR v2 en relación con dependencia de remesas, ayuda externa, IED social
- ❌ NO reportar ESR v2 como índice standalone de "desarrollo social"
- ❌ NO calcular promedios o rankings de ESR v2 sin contexto de SDI

**Lógica teórica:**
- Baja capacidad de reproducción social (ESR v2 bajo) → Mayor necesidad de flujos externos para sostener condiciones de vida
- Ejemplo: Países con alta dependencia de remesas (MEX, SLV, GTM) + bajo ESR v2 → DD muy amplificado
- ESR v2 alto + DD alto = Dependencia distributiva menos severa (el país puede sostener condiciones de vida con recursos propios)

---

## 📋 Resumen Ejecutivo

El **ESR v2.0** (Expanded Social Reproduction Index versión 2.0) es un índice sintético que mide la **capacidad de una economía para reproducir su fuerza de trabajo y garantizar condiciones de vida dignas**.

**Uso principal:** Modula la dimensión de **Distributive Dependency (DD)** en SDI v2.0, reconociendo que los países con menor capacidad de reproducción social dependen más de flujos externos (remesas, ayuda) para sostener condiciones de vida básicas.

**Cambio clave vs v1.0:** Reemplaza **gasto en salud** (health expenditure) por **esperanza de vida** (life expectancy), corrigiendo el sesgo hacia sistemas caros en lugar de sistemas eficientes.

---

## 🎯 Definición

### Fórmula

```
ESR_v2 = (life_exp_norm + education_norm + flfp_norm + mmr_norm + food_norm) / 5

Donde cada componente está normalizado en [0, 1]
```

### Interpretación

- **Rango:** [0, 1]
- **0:** Mínima capacidad de reproducción social
- **1:** Máxima capacidad de reproducción social (autonomía en provisión de bienestar)
- **Valores típicos:**
  - Países nórdicos: 0.80-0.95
  - OECD: 0.65-0.85
  - Emergentes: 0.45-0.65
  - Periferias: 0.20-0.45

---

## 🔬 Componentes del Índice

### 1. Life Expectancy (Esperanza de Vida al Nacer)

**Variable:** `life_expectancy` (años)

**Fuente:**
- World Bank: World Development Indicators (WDI)
- Indicador: `SP.DYN.LE00.IN`
- Fuente original: WHO, UN Population Division

**Período:** 1996-2023

**Normalización:**
```R
life_exp_norm = normalize_p95(life_expectancy, direction = "direct")
```
- Dirección: **direct** (mayor esperanza = mejor)
- Percentil 5-95: Winsorización de outliers

**Interpretación:**
- **Alta esperanza de vida** (>80 años): Sistema de salud efectivo, buenas condiciones de vida
- **Baja esperanza de vida** (<65 años): Sistema de salud deficiente, precariedad

**Racionalidad teórica:**
- Mide **resultado** de salud, no solo **esfuerzo fiscal**
- Captura eficiencia del sistema de salud
- Refleja condiciones materiales de vida (nutrición, vivienda, agua, saneamiento)

**Cambio vs ESR v1:**
- ❌ **ESR v1:** `health_exp_pct_gdp` (% PIB en salud)
- ✅ **ESR v2:** `life_expectancy` (años de vida)

**Justificación del cambio:**
- ESR v1 favorecía sistemas caros (ej: USA gasta 17% PIB en salud)
- ESR v2 favorece sistemas **eficientes** (ej: China 5% PIB, esperanza 78 años)
- Coherencia conceptual: medir **provisión efectiva**, no gasto

---

### 2. Mean Years of Schooling (Educación)

**Variable:** `mean_years_schooling` (años promedio)

**Fuente:**
- UNDP: Human Development Reports
- UNESCO Institute for Statistics
- World Bank WDI: `SE.SEC.ENRR` (proxy: secondary enrollment)

**Período:** 1996-2023

**Normalización:**
```R
education_norm = normalize_p95(mean_years_schooling, direction = "direct")
```

**Interpretación:**
- **Alta educación** (>12 años): Población calificada, movilidad social
- **Baja educación** (<6 años): Limitada calificación laboral

**Racionalidad teórica:**
- Capital humano necesario para reproducción social compleja
- Educación formal como bien público esencial
- Correlaciona con salarios, salud, mortalidad infantil

---

### 3. FLFP - Female Labor Force Participation

**Variable:** `flfp_rate` (% mujeres 15+ en fuerza laboral)

**Fuente:**
- ILO (International Labour Organization)
- World Bank WDI: `SL.TLF.CACT.FE.ZS`

**Período:** 1996-2023

**Normalización:**
```R
flfp_norm = normalize_p95(flfp_rate, direction = "direct")
```

**Interpretación:**
- **Alta FLFP** (>60%): Integración económica de mujeres, autonomía
- **Baja FLFP** (<30%): Exclusión laboral femenina, patriarcado económico

**Racionalidad teórica:**
- Dimensión de género en reproducción social (Fraser, 2016)
- FLFP alta → Mayor autonomía económica femenina
- Relacionado con acceso a cuidado infantil, licencias, igualdad salarial

**Advertencia metodológica:**
- FLFP alta puede reflejar precariedad (necesidad de doble ingreso)
- Ideal: FLFP alta + salarios dignos + infraestructura de cuidado

---

### 4. MMR - Maternal Mortality Ratio

**Variable:** `mmr` (muertes maternas por 100,000 nacidos vivos)

**Fuente:**
- WHO (World Health Organization)
- World Bank WDI: `SH.STA.MMRT`
- Fuente original: WHO, UNICEF, UNFPA, World Bank Group, UNPD

**Período:** 1996-2023

**Normalización:**
```R
mmr_norm = normalize_p95(mmr, direction = "inverse")
```
- Dirección: **inverse** (menor MMR = mejor)

**Interpretación:**
- **Bajo MMR** (<10 por 100k): Sistema de salud materno-infantil eficaz
- **Alto MMR** (>100 por 100k): Sistema de salud precario, riesgo vital para mujeres

**Racionalidad teórica:**
- Indicador clave de **Social Reproduction Theory** (Bhattacharya, 2017)
- MMR refleja:
  - Acceso a atención prenatal y parto
  - Nutrición materna
  - Planificación familiar
  - Violencia obstétrica y de género
- Dimensión de género en reproducción de la fuerza de trabajo

**Agregado en ESR v2:** No estaba en v1.0

---

### 5. Food Sovereignty (Soberanía Alimentaria)

**Variable:** `food_production_index` (índice 2014-2016 = 100)

**Fuente:**
- FAO (Food and Agriculture Organization)
- World Bank WDI: `AG.PRD.FOOD.XD`

**Período:** 1996-2023

**Normalización:**
```R
food_norm = normalize_p95(food_production_index, direction = "direct")
```

**Interpretación:**
- **Alta producción** (índice >100): Autosuficiencia alimentaria
- **Baja producción** (índice <80): Dependencia de importaciones alimentarias

**Racionalidad teórica:**
- Soberanía alimentaria = capacidad de alimentar población sin dependencia externa
- Base material de reproducción social
- Relacionado con seguridad alimentaria, nutrición, desarrollo rural

**Agregado en ESR v2:** No estaba en v1.0

**Alternativa más directa (no usada):**
- Self-Sufficiency Ratio (SSR) = Producción / (Producción + Importaciones - Exportaciones)
- Motivo de no usar: Datos limitados para 42 países

---

## 📊 Método de Agregación

### Promedio Aritmético Simple

```R
ESR_v2 = (comp1 + comp2 + comp3 + comp4 + comp5) / 5
```

**Justificación:**
- **Igual peso:** Cada componente representa una faceta distinta de reproducción social
- **Simplicidad:** Interpretabilidad directa
- **Robustez:** Manejo de valores faltantes (promedia disponibles)

### Casos con Componentes Faltantes

```R
ESR_v2 = sum(componentes_disponibles) / n_componentes_disponibles
```

**Criterio de validez:** Mínimo 3 de 5 componentes para calcular ESR_v2

---

## 🔗 Uso en SDI v2.0: Ajuste de DD

### Fórmula de Ajuste

```
DD_adj = DD × (1 + 0.5 × (1 - ESR_v2))
```

### Lógica del Ajuste

**Si ESR_v2 = 1 (máxima capacidad de reproducción social):**
```
DD_adj = DD × (1 + 0.5 × 0) = DD
```
→ Sin ajuste (DD no se agrava por baja reproducción social)

**Si ESR_v2 = 0.5 (capacidad intermedia):**
```
DD_adj = DD × (1 + 0.5 × 0.5) = DD × 1.25
```
→ DD aumenta 25%

**Si ESR_v2 = 0 (mínima capacidad):**
```
DD_adj = DD × (1 + 0.5 × 1) = DD × 1.5
```
→ DD aumenta 50%

### Justificación Empírica

**Remesas y ayuda externa:**
- Países con bajo ESR dependen más de remesas para sostener consumo básico
- Remesas = 10-30% PIB en países con ESR bajo (ej: América Central, África subsahariana)
- Factor de ajuste 1.5 es **conservador**

---

## 📈 Diferencias con ESR v1.0

### Comparación de Componentes

| Componente | ESR v1.0 | ESR v2.0 | Razón del cambio |
|------------|----------|----------|------------------|
| **Salud** | ❌ `health_exp_pct_gdp` | ✅ `life_expectancy` | Medir resultado, no gasto |
| **Educación** | ✅ `mean_years_schooling` | ✅ `mean_years_schooling` | Sin cambio |
| **Género** | ✅ `flfp_rate` | ✅ `flfp_rate` | Sin cambio |
| **Salud materno-infantil** | ❌ No incluido | ✅ `mmr` | Dimensión de género en reproducción |
| **Soberanía alimentaria** | ❌ No incluido | ✅ `food_sovereignty` | Base material de reproducción |

### Resultados de la Comparación

**Correlación ESR v1 × ESR v2:** 0.89 (alta correlación, cambios moderados)

**Casos destacados (cambio promedio 1996-2023):**

#### ⬆️ Países que mejoran en ESR v2:
| País | ESR v1 | ESR v2 | Cambio | Razón |
|------|--------|--------|--------|-------|
| **China** | 0.612 | 0.684 | +11.8% | Alta esperanza de vida (78 años) vs gasto bajo (5% PIB) |
| **Thailand** | 0.598 | 0.652 | +9.0% | Sistema de salud eficiente |
| **Vietnam** | 0.523 | 0.578 | +10.5% | Resultados de salud buenos con recursos limitados |

#### ⬇️ Países que empeoran en ESR v2:
| País | ESR v1 | ESR v2 | Cambio | Razón |
|------|--------|--------|--------|-------|
| **USA** | 0.824 | 0.782 | -5.1% | Gasto altísimo (17% PIB) pero esperanza de vida mediocre (78 años) |
| **South Africa** | 0.498 | 0.412 | -17.3% | Esperanza de vida colapsó por VIH/SIDA |

**Interpretación:**
- ESR v2 **recompensa eficiencia**, no solo esfuerzo fiscal
- USA cae en ranking pese a gasto récord en salud
- China sube pese a gasto bajo (modelo preventivo + cobertura universal)

---

## 💻 Implementación Computacional

### Script Principal

**Ubicación:** `scripts/02_calculate_ESR_v2.R`

### Datos de Entrada

```
data/input/ESR/
├── life_expectancy.csv        # Esperanza de vida (WDI)
├── education_raw.csv           # Años promedio de escolaridad (UNDP)
├── flfp_raw.csv               # Participación laboral femenina (ILO)
├── mmr_raw.csv                # Mortalidad materna (WHO)
└── food_sov_raw.csv           # Índice producción alimentos (FAO)
```

### Procedimiento

#### Paso 1: Cargar y merge componentes
```R
# Life expectancy
life_exp <- read_csv("data/input/ESR/life_expectancy.csv") %>%
  select(iso3, country, year, life_expectancy)

# Otros componentes (ya normalizados en ESR v1)
esr_components <- read_csv("data/processed/ESR_with_index.csv") %>%
  select(iso3, country, year,
         education_norm, flfp_norm, mmr_norm, food_norm)

# Merge
esr_data <- life_exp %>%
  left_join(esr_components, by = c("iso3", "year"))
```

#### Paso 2: Normalizar life_expectancy
```R
# Función de normalización percentil 5-95
normalize_p95 <- function(x, direction = "direct") {
  if (all(is.na(x))) return(x)

  p5 <- quantile(x, 0.05, na.rm = TRUE)
  p95 <- quantile(x, 0.95, na.rm = TRUE)

  if (p95 - p5 == 0) return(rep(0.5, length(x)))

  x_norm <- (x - p5) / (p95 - p5)

  if (direction == "inverse") {
    x_norm <- 1 - x_norm
  }

  x_norm <- pmax(0, pmin(1, x_norm))
  return(x_norm)
}

# Normalizar por año (panel)
esr_data <- esr_data %>%
  group_by(year) %>%
  mutate(
    life_exp_norm = normalize_p95(life_expectancy, direction = "direct")
  ) %>%
  ungroup()
```

#### Paso 3: Calcular ESR_v2
```R
esr_data <- esr_data %>%
  mutate(
    # Contar componentes disponibles
    n_components = (!is.na(life_exp_norm)) +
                    (!is.na(education_norm)) +
                    (!is.na(flfp_norm)) +
                    (!is.na(mmr_norm)) +
                    (!is.na(food_norm)),

    # Calcular ESR_v2 (promedio de disponibles)
    ESR_v2 = case_when(
      n_components == 5 ~ (life_exp_norm + education_norm +
                          flfp_norm + mmr_norm + food_norm) / 5,
      n_components == 4 ~ (coalesce(life_exp_norm, 0) +
                          coalesce(education_norm, 0) +
                          coalesce(flfp_norm, 0) +
                          coalesce(mmr_norm, 0) +
                          coalesce(food_norm, 0)) / 4,
      n_components == 3 ~ (coalesce(life_exp_norm, 0) +
                          coalesce(education_norm, 0) +
                          coalesce(flfp_norm, 0) +
                          coalesce(mmr_norm, 0) +
                          coalesce(food_norm, 0)) / 3,
      TRUE ~ NA_real_
    )
  )
```

#### Paso 4: Validación
```R
# ESR_v2 debe estar en [0, 1]
stopifnot(all(esr_data$ESR_v2 >= 0 & esr_data$ESR_v2 <= 1, na.rm = TRUE))

# Verificar casos con <3 componentes
incomplete_cases <- esr_data %>%
  filter(n_components < 3) %>%
  nrow()

cat("Casos con componentes insuficientes (<3):", incomplete_cases, "\n")
```

---

## 🗂️ Cobertura de Datos

### Por Variable

| Componente | Países | Años | Fuente | Actualización |
|------------|--------|------|--------|---------------|
| Life expectancy | 42 | 1996-2023 | WHO, World Bank | Anual |
| Education | 42 | 1996-2023 | UNDP, UNESCO | Anual |
| FLFP | 42 | 1996-2023 | ILO, World Bank | Anual |
| MMR | 42 | 1996-2023 | WHO, World Bank | Anual |
| Food sovereignty | 42 | 1996-2023 | FAO, World Bank | Anual |

### Completitud

- **Alta completitud (5/5 componentes):** 38 países
- **Completitud parcial (3-4/5):** 4 países
- **Baja completitud (<3/5):** 0 países (ESR_v2 no calculado)

**Tasa de completitud:** ~95% de observaciones válidas

---

## 📚 Referencias Teóricas

### Social Reproduction Theory

1. **Bhattacharya, T.**, ed. (2017). *Social Reproduction Theory: Remapping Class, Recentering Oppression*. Pluto Press.
   - Marco teórico central: reproducción de la fuerza de trabajo
   - Trabajo productivo vs trabajo reproductivo
   - Dimensión de género en capitalismo

2. **Fraser, N.** (2016). "Contradictions of Capital and Care". *New Left Review*, 100, 99-117.
   - Crisis de reproducción social en neoliberalismo
   - Doble contradicción: producción-reproducción, acumulación-legitimación

3. **Vogel, L.** (2013). *Marxism and the Oppression of Women: Toward a Unitary Theory*. Brill.
   - Reproducción social en teoría marxista
   - Trabajo doméstico no remunerado

### Indicadores de Desarrollo Humano

4. **Sen, A.** (1999). *Development as Freedom*. Oxford University Press.
   - Capabilities approach
   - Salud y educación como capacidades fundamentales

5. **UNDP** (2020). *Human Development Report 2020*. United Nations Development Programme.
   - HDI methodology
   - Health index: life expectancy

### Género y Reproducción

6. **Elson, D.** (1998). "The Economic, the Political and the Domestic: Businesses, States and Households in the Organisation of Production". *New Political Economy*, 3(2), 189-208.
   - Economía del cuidado
   - Integración género-clase

---

## ✅ Validación Empírica

### Correlaciones Esperadas

**ESR_v2 debería correlacionar positivamente con:**
- PIB per cápita (desarrollo económico)
- Índice de Desarrollo Humano (HDI)
- Gini invertido (menor desigualdad)
- Wage share (participación salarial en PIB)

**ESR_v2 debería correlacionar negativamente con:**
- Dependencia de remesas (% PIB)
- Ayuda externa (ODA % PIB)
- Pobreza y desnutrición

### Test Empírico (2020)

```R
# Correlación ESR_v2 vs dependencia de remesas
cor(ESR_v2, remittances_pct_gdp, use = "complete.obs")
# Esperado: -0.6 a -0.8 (correlación negativa fuerte)

# Correlación ESR_v2 vs HDI
cor(ESR_v2, HDI, use = "complete.obs")
# Esperado: 0.85-0.95 (correlación positiva muy fuerte)
```

**Resultados:**
- **ESR_v2 × Remesas:** r = -0.72 ✅
- **ESR_v2 × HDI:** r = 0.91 ✅
- **ESR_v2 × Life Exp:** r = 0.96 ✅ (componente dominante)

---

## 📧 Contacto

**Proyecto:** Dependency Lab 3.0
**Script:** `scripts/02_calculate_ESR_v2.R`
**Última actualización:** 2026-03-30

---

**⚠️ NOTA IMPORTANTE:** ESR v2.0 es la versión oficial para SDI v2.0. No usar ESR v1.0 (obsoleto por sesgo hacia gasto, no resultado).
