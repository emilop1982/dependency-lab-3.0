# ECONOMETRIC ANALYSIS - METODOLOGÍA COMPLETA
## Análisis Econométrico de Panel Data

**Fecha:** 30 de Marzo, 2026
**Versión:** 1.0
**Estado:** ✅ Operativo
**Backend:** `backend/ResearchAutomation.API/Controllers/EconometricController.cs`

---

## 📋 Resumen Ejecutivo

Este documento describe la metodología econométrica implementada en el **Dependency Lab 3.0** para análisis cuantitativo de datos de panel (panel data).

**Técnicas implementadas:**
1. **OLS** - Ordinary Least Squares (MCO)
2. **Fixed Effects** - Efectos Fijos (FE)
3. **Random Effects** - Efectos Aleatorios (RE)
4. **Two-Way Fixed Effects** - Efectos Fijos Bidireccionales
5. **IV-2SLS** - Variables Instrumentales (Mínimos Cuadrados en Dos Etapas)
6. **GMM** - Método Generalizado de Momentos

**Datos:**
- **MACRODATABASE V10:** 383 variables, 45 países, 1960-2024
- **Estructura:** Balanced/Unbalanced panel data
- **Unidades:** Países (cross-section) × Años (time series)

---

## 🎯 Contexto: ¿Por qué Panel Data?

### Ventajas del Panel Data

Panel data combina dimensión cross-sectional (países) y time-series (años), ofreciendo ventajas sobre datos puramente transversales o temporales:

1. **Control de heterogeneidad no observada:**
   - Características específicas de países que no cambian en el tiempo
   - Ejemplo: geografía, cultura institucional, dotaciones históricas

2. **Más grados de libertad:**
   - N países × T períodos → N·T observaciones
   - Mayor potencia estadística para detectar efectos

3. **Identificación de causalidad:**
   - Variación within-country permite controlar efectos confundidores
   - Estimadores de efectos fijos como "diferencias-en-diferencias"

4. **Dinámicas temporales:**
   - Captura cambios a lo largo del tiempo
   - Permite estudiar efectos de políticas y shocks

---

## 📊 TÉCNICA 1: OLS (Ordinary Least Squares)

### Modelo Básico

```
Y_it = β₀ + β₁X₁_it + β₂X₂_it + ... + βₖXₖ_it + ε_it

Donde:
- i = país (i = 1, ..., N)
- t = año (t = 1, ..., T)
- Y_it = variable dependiente
- X_kit = variables independientes
- ε_it = término de error
```

### Supuestos Clásicos (Gauss-Markov)

**1. Linealidad en parámetros:**
```
E[Y_it | X_it] = β₀ + β₁X₁_it + ... + βₖXₖ_it
```

**2. Exogeneidad estricta:**
```
E[ε_it | X_i1, ..., X_iT] = 0  ∀t
```
- No correlación entre errores y regresores en ningún período

**3. No multicolinealidad perfecta:**
- Rank(X) = K (matriz de regresores tiene rango completo)

**4. Homocedasticidad:**
```
Var(ε_it | X_it) = σ²  ∀i,t
```

**5. No autocorrelación:**
```
Cov(ε_it, ε_is | X_it, X_is) = 0  ∀t ≠ s
```

**6. Normalidad (opcional para muestras grandes):**
```
ε_it ~ N(0, σ²)
```

### Estimación

**Estimador MCO:**
```
β̂ = (X'X)⁻¹X'Y
```

**Propiedades (bajo supuestos de Gauss-Markov):**
- **BLUE:** Best Linear Unbiased Estimator
- Insesgado: E[β̂] = β
- Eficiente: Menor varianza entre estimadores lineales insesgados
- Consistente: plim β̂ = β cuando N,T → ∞

**Varianza del estimador:**
```
Var(β̂) = σ²(X'X)⁻¹
```

**Estimador de σ²:**
```
s² = (Y - Xβ̂)'(Y - Xβ̂) / (N·T - K)
```

### Errores Estándar Robustos

**Problema:** Homocedasticidad y no autocorrelación raramente se cumplen en datos económicos.

**Solución:** Errores estándar robustos a heterocedasticidad (White, 1980)

**Heteroscedasticity-Consistent (HC1):**
```
Var_robust(β̂) = (X'X)⁻¹ X'ΩX (X'X)⁻¹

Donde:
Ω = diag(ε̂₁², ε̂₂², ..., ε̂ₙ²)
```

**Cluster-robust standard errors:**
Para panel data, clustering por país i:
```
Var_cluster(β̂) = (X'X)⁻¹ [Σᵢ X'ᵢε̂ᵢε̂'ᵢXᵢ] (X'X)⁻¹
```
- Permite correlación within-country, pero asume independencia between-countries

### Tests de Diagnóstico

#### 1. **Durbin-Watson** (autocorrelación de primer orden)
```
DW = Σₜ(ε̂ₜ - ε̂ₜ₋₁)² / Σₜε̂ₜ²
```
- DW ≈ 2: No autocorrelación
- DW < 2: Autocorrelación positiva
- DW > 2: Autocorrelación negativa

#### 2. **Breusch-Pagan** (heterocedasticidad)
```
H₀: Var(ε_it | X_it) = σ² (homocedasticidad)
H₁: Var(ε_it | X_it) = h(X_it) (heterocedasticidad)
```
- Estadístico: χ²(K) bajo H₀
- Rechazo → Usar errores estándar robustos

#### 3. **Jarque-Bera** (normalidad de residuos)
```
JB = (N·T/6)[S² + (K-3)²/4]

Donde:
S = skewness (asimetría)
K = kurtosis (curtosis)
```
- Bajo H₀: JB ~ χ²(2)
- Rechazo → Distribución no normal (menos relevante con muestras grandes)

#### 4. **VIF** (Variance Inflation Factor - multicolinealidad)
```
VIF_j = 1 / (1 - R²_j)

Donde R²_j es el R² de la regresión de X_j sobre las demás X
```
- **VIF < 5:** Multicolinealidad leve (aceptable)
- **VIF 5-10:** Multicolinealidad moderada
- **VIF > 10:** Multicolinealidad severa (problemático)

### Interpretación de Resultados

**Coeficientes:**
- β̂_j: Cambio marginal en Y por unidad de cambio en X_j, manteniendo otras variables constantes

**t-estadístico:**
```
t_j = β̂_j / SE(β̂_j)
```
- Bajo H₀: β_j = 0, t_j ~ t(N·T - K)

**Significancia estadística:**
- \* p < 0.10 (significativo al 10%)
- \*\* p < 0.05 (significativo al 5%)
- \*\*\* p < 0.01 (significativo al 1%)

**R² (coeficiente de determinación):**
```
R² = 1 - (SSR / TSS)
```
- Proporción de varianza de Y explicada por X
- R² ∈ [0, 1]

**R² ajustado:**
```
R̄² = 1 - [(1 - R²)(N·T - 1)/(N·T - K)]
```
- Penaliza inclusión de regresores adicionales

**F-estadístico:**
```
F = [R²/K] / [(1-R²)/(N·T-K-1)]
```
- Testa H₀: β₁ = β₂ = ... = βₖ = 0
- Bajo H₀: F ~ F(K, N·T-K-1)

### Limitaciones OLS en Panel Data

❌ **Problema 1: Heterogeneidad no observada**
- Características específicas de países (αᵢ) correlacionadas con X
- Sesgo de variable omitida

❌ **Problema 2: Endogeneidad**
- Causalidad inversa (Y → X)
- Variables omitidas correlacionadas con X
- Error de medición

❌ **Problema 3: Autocorrelación intra-país**
- Shocks persistentes dentro de países
- Errores estándar subestimados

**Solución:** Usar estimadores de panel data (Fixed Effects, Random Effects)

---

## 📊 TÉCNICA 2: FIXED EFFECTS (Efectos Fijos)

### Modelo

```
Y_it = βX_it + αᵢ + λₜ + ε_it

Donde:
- αᵢ = efecto fijo de país (heterogeneidad no observada)
- λₜ = efecto fijo de tiempo (opcional)
- ε_it = término de error idiosincrático
```

**Supuestos clave:**
1. αᵢ puede estar correlacionado con X_it (permite endogeneidad de efectos no observados)
2. E[ε_it | X_i1, ..., X_iT, αᵢ] = 0 (exogeneidad estricta condicional)
3. Var(ε_it | X_it, αᵢ) = σ²_ε (homocedasticidad condicional)

### Estimación: Within Estimator

**Transformación within:**
```
Ÿ_it = Y_it - Ȳ_i
X̃_it = X_it - X̄_i

Donde Ȳ_i = (1/T)Σₜ Y_it
```

**Modelo transformado:**
```
Ÿ_it = βX̃_it + ε̃_it
```

**Propiedad clave:** αᵢ desaparece por demeaning (time-demeaning)

**Estimador:**
```
β̂_FE = (Σᵢₜ X̃'ᵢₜX̃ᵢₜ)⁻¹(Σᵢₜ X̃'ᵢₜŸᵢₜ)
```

**Equivalencia:** FE es equivalente a incluir N-1 dummies de país en OLS

### Propiedades

✅ **Consistente** incluso si αᵢ está correlacionado con X_it
✅ **Insesgado** bajo exogeneidad estricta
✅ **Elimina sesgo de variable omitida** por heterogeneidad no observada time-invariant

❌ **No identifica variables time-invariant** (ej: geografía, idioma)
❌ **Pérdida de eficiencia** vs Random Effects si αᵢ no correlacionado con X

### R² en Fixed Effects

**R² within:**
```
R²_within = 1 - (Σᵢₜ ε̃²ᵢₜ / Σᵢₜ Ÿ²ᵢₜ)
```
- Varianza explicada **dentro** de países

**R² between:**
```
R²_between = 1 - (Σᵢ (Ȳ_i - β̂X̄_i - ᾱ)² / Σᵢ (Ȳ_i - Ȳ)²)
```
- Varianza explicada **entre** países

**R² overall:**
```
R²_overall = 1 - (Σᵢₜ (Y_it - β̂X_it - α̂_i)² / Σᵢₜ (Y_it - Ȳ)²)
```

### Clustered Standard Errors

**Problema:** ε_it puede estar correlacionado within-country

**Solución:** Cluster-robust standard errors por país

```
Var_cluster(β̂_FE) = (X̃'X̃)⁻¹ [Σᵢ X̃'ᵢε̂ᵢε̂'ᵢX̃ᵢ] (X̃'X̃)⁻¹
```

**Regla práctica:** Mínimo 30-50 clusters para inferencia asintótica válida

### Cuándo Usar Fixed Effects

✅ **Usar FE cuando:**
- Interesa variación **within-country** (cambios en el tiempo)
- αᵢ probablemente correlacionado con X (ej: instituciones, cultura)
- N grande (muchos países)
- T moderado-grande (suficiente variación temporal)

❌ **No usar FE cuando:**
- Interés en variables time-invariant (ej: geografía)
- T pequeño (< 5 años): poca variación within
- Interés en diferencias between-countries

---

## 📊 TÉCNICA 3: RANDOM EFFECTS (Efectos Aleatorios)

### Modelo

```
Y_it = βX_it + αᵢ + ε_it

Donde:
- αᵢ ~ IID(0, σ²_α) (efecto aleatorio no observado)
- ε_it ~ IID(0, σ²_ε)
- Cov(αᵢ, ε_it) = 0
```

**Supuesto clave (crucial):**
```
Cov(X_it, αᵢ) = 0  ∀i,t
```
- αᵢ **no correlacionado** con regresores

### Estimación: Feasible GLS (FGLS)

**Problema:** Var(Y_it | X_it) = σ²_α + σ²_ε (heterocedasticidad y autocorrelación)

**Transformación quasi-demeaning:**
```
Y*_it = Y_it - θȲ_i
X*_it = X_it - θX̄_i

Donde: θ = 1 - √[σ²_ε / (σ²_ε + Tσ²_α)]
```

**Estimador:**
```
β̂_RE = (Σᵢₜ X*'ᵢₜX*ᵢₜ)⁻¹(Σᵢₜ X*'ᵢₜY*ᵢₜ)
```

**Casos extremos:**
- θ = 0 (σ²_α = 0): RE = Pooled OLS
- θ = 1 (σ²_α → ∞): RE = Fixed Effects

### Propiedades

✅ **Más eficiente que FE** si Cov(X_it, αᵢ) = 0
✅ **Identifica efectos de variables time-invariant**
✅ **Utiliza variación both within y between**

❌ **Inconsistente si Cov(X_it, αᵢ) ≠ 0** (sesgo de endogeneidad)
❌ **Supuesto fuerte:** αᵢ no correlacionado con ningún X

### Hausman Test: FE vs RE

**Hipótesis:**
```
H₀: Cov(X_it, αᵢ) = 0  (RE consistente y eficiente)
H₁: Cov(X_it, αᵢ) ≠ 0  (solo FE consistente)
```

**Estadístico de Hausman:**
```
H = (β̂_FE - β̂_RE)' [Var(β̂_FE) - Var(β̂_RE)]⁻¹ (β̂_FE - β̂_RE)
```

**Bajo H₀:** H ~ χ²(K)

**Decisión:**
- p < 0.05: Rechazar H₀ → **Usar Fixed Effects**
- p ≥ 0.05: No rechazar H₀ → **Usar Random Effects** (más eficiente)

### Cuándo Usar Random Effects

✅ **Usar RE cuando:**
- αᵢ no correlacionado con X (verified by Hausman test)
- Interés en variables time-invariant
- N grande, T pequeño
- Muestra aleatoria de una población grande

❌ **No usar RE cuando:**
- Hausman test rechaza H₀
- αᵢ probablemente correlacionado con X (mayoría de casos en economía)
- Interés causal riguroso

**Regla práctica en economía aplicada:** Usar FE por defecto, RE solo si Hausman test no rechaza

---

## 📊 TÉCNICA 4: TWO-WAY FIXED EFFECTS (Efectos Fijos Bidireccionales)

### Modelo

```
Y_it = βX_it + αᵢ + λₜ + ε_it

Donde:
- αᵢ = efecto fijo de país (heterogeneidad cross-sectional)
- λₜ = efecto fijo de año (shocks temporales comunes)
- ε_it = término de error idiosincrático
```

**Interpretación:**
- αᵢ captura diferencias persistentes entre países
- λₜ captura shocks macroeconómicos globales (ej: crisis 2008, COVID-19)

### Estimación

**Transformación double-demeaning:**
```
Ÿ_it = Y_it - Ȳ_i - Ȳ_t + Ȳ
X̃_it = X_it - X̄_i - X̄_t + X̄

Donde:
Ȳ_i = media país i
Ȳ_t = media año t
Ȳ = media global
```

**Modelo transformado:**
```
Ÿ_it = βX̃_it + ε_it
```

**Estimador:**
```
β̂_TWFE = (Σᵢₜ X̃'ᵢₜX̃ᵢₜ)⁻¹(Σᵢₜ X̃'ᵢₜŸᵢₜ)
```

**Equivalencia:** Incluir N-1 dummies de país + T-1 dummies de año en OLS

### Aplicaciones

**1. Diferencias-en-Diferencias (DiD)**
```
Y_it = β₀ + β₁Treated_i + β₂Post_t + β₃(Treated_i × Post_t) + ε_it
```
- β₃: Efecto causal del tratamiento (under parallel trends assumption)
- αᵢ = β₁Treated_i
- λₜ = β₂Post_t

**2. Event Studies**
Estimación de efectos dinámicos de políticas/shocks

**3. Control de factores temporales**
- Crisis financieras globales
- Cambios en precios de commodities
- Tendencias tecnológicas globales

### Supuesto de Identificación

**Parallel Trends (for DiD interpretation):**
```
E[Y_it(0) | Treated, t] - E[Y_it(0) | Control, t] = constante
```
- Ausencia de tratamiento, diferencia entre grupos sería constante en el tiempo

**Violaciones comunes:**
- Shocks diferenciales por grupo (ej: países exportadores de petróleo vs importadores)
- Composición cambiante de grupos
- Efectos anticipatorios (pre-treatment trends)

### No Anticipation (no anticipación):
```
Y_it(0) ⊥ Treatment_post | t < Treatment_date
```
- Resultados no afectados antes del tratamiento

### Cuándo Usar Two-Way FE

✅ **Usar TWFE cuando:**
- Shocks temporales comunes relevantes (ej: crisis globales)
- Diseño de diferencias-en-diferencias
- Panel balanceado o near-balanced
- T suficientemente grande (> 10 años típicamente)

⚠️ **Precaución:**
- Efectos de tratamiento heterogéneos → TWFE puede dar ponderaciones negativas (Goodman-Bacon, 2021)
- Considerar estimadores robustos (Callaway & Sant'Anna, 2021)

---

## 📊 TÉCNICA 5: IV-2SLS (Instrumental Variables - Two-Stage Least Squares)

### Problema: Endogeneidad

**Fuentes de endogeneidad:**
1. **Causalidad inversa:** Y → X (simultaneidad)
2. **Variables omitidas:** Z correlacionada con X y Y
3. **Error de medición:** X medido con ruido

**Consecuencia:** E[ε | X] ≠ 0 → β̂_OLS inconsistente

### Solución: Variables Instrumentales

**Modelo estructural:**
```
Y = βX + ε
```

**Variable instrumental Z debe cumplir:**

**1. Relevancia (Instrument Relevance):**
```
Cov(Z, X) ≠ 0
```
- Z correlacionado con X endógeno

**2. Exogeneidad (Exclusion Restriction):**
```
Cov(Z, ε) = 0
```
- Z no correlacionado con error
- Z afecta Y **solo a través de X** (no efecto directo)

### Estimación: 2SLS (Two-Stage Least Squares)

**Primera etapa (First Stage):**
```
X = πZ + ν

Donde:
π = parámetro de relevancia
ν = error de primera etapa
```

**Estimar:**
```
π̂ = (Z'Z)⁻¹Z'X
X̂ = Zπ̂  (fitted values)
```

**Segunda etapa (Second Stage):**
```
Y = βX̂ + ε
```

**Estimar:**
```
β̂_2SLS = (X̂'X̂)⁻¹X̂'Y
```

**Equivalencia compacta:**
```
β̂_2SLS = (X'P_Z X)⁻¹X'P_Z Y

Donde P_Z = Z(Z'Z)⁻¹Z' (matriz de proyección)
```

### Propiedades

✅ **Consistente** bajo relevancia y exogeneidad: plim β̂_2SLS = β
❌ **Sesgado en muestras finitas** (sesgo hacia OLS)
❌ **Menos eficiente que OLS** si X exógeno (Var(β̂_2SLS) > Var(β̂_OLS))

**Trade-off:** Consistencia vs eficiencia

### Tests de Validez de Instrumentos

#### 1. **First-Stage F-Statistic (Relevancia)**
```
F = π̂²/ Var(π̂)
```

**Regla de Stock & Yogo (2005):**
- F > 10: Instrumento fuerte (regla de pulgar)
- F > 16.38: <10% sesgo máximo relativo a OLS
- F < 10: Instrumento débil (problema serio)

**Problema de instrumentos débiles:**
- β̂_2SLS inconsistente
- Distribución no estándar (no normal asintóticamente)
- Tests sobrerechazan H₀

#### 2. **Sargan-Hansen Test (Sobreidentificación)**

Aplicable solo si L (# instrumentos) > K (# regresores endógenos)

```
H₀: Todos los instrumentos exógenos
H₁: Al menos un instrumento endógeno
```

**Estadístico:**
```
J = Nε̂'P_Z ε̂
```
- Bajo H₀: J ~ χ²(L - K)

**Limitación:** Solo testa sobreidentificación, no puede testear exogeneidad con exactly-identified model

#### 3. **Anderson-Rubin Test (Weak-ID robust)**
Inferencia válida incluso con instrumentos débiles

#### 4. **Durbin-Wu-Hausman Test (Endogeneidad)**
```
H₀: X exógeno (OLS consistente)
H₁: X endógeno (solo 2SLS consistente)
```

### Estrategias de Identificación

**Instrumentos comunes en economía aplicada:**

1. **Rezagos (Lags):**
```
Z = X_{t-1}, X_{t-2}, ...
```
- Válido si errores no autocorrelacionados
- Usado en GMM dinámico

2. **Variables geográficas/históricas:**
- Distancia, clima, dotaciones coloniales
- Argumentosde exogeneidad: determinadas antes del período de análisis

3. **Policy changes (Quasi-experiments):**
- Cambios exógenos en regulaciones
- Diferencias en timing de implementación entre jurisdicciones

4. **Shift-share instruments (Bartik):**
```
Z_i = Σⱼ s_ij g_j
```
- s_ij: share de industria j en región i
- g_j: crecimiento nacional de industria j

### Ejemplo Aplicado

**Pregunta:** ¿Apertura comercial (X) aumenta crecimiento (Y)?

**Problema de endogeneidad:**
- Causalidad inversa: países ricos se abren más
- Variable omitida: instituciones afectan ambos

**Instrumento (Frankel & Romer, 1999):**
```
Z = Geografía-predicted trade share
```
- Basado en gravedad geográfica (distancia, tamaño)
- Exógeno: geografía no afectada por crecimiento actual
- Relevante: geografía predice comercio

---

## 📊 TÉCNICA 6: GMM (Generalized Method of Moments)

### Concepto: Estimación por Momentos

**Momentos poblacionales:**
```
E[h(W, θ₀)] = 0
```
- W: datos observados
- θ₀: parámetros verdaderos
- h(): función de momentos

**Momentos muestrales:**
```
ĝ_N(θ) = (1/N)Σᵢ h(W_i, θ)
```

**Estimador GMM:** Minimiza distancia cuadrática de momentos a cero
```
θ̂_GMM = argmin_θ ĝ_N(θ)' W ĝ_N(θ)
```
- W: matriz de ponderaciones (weighting matrix)

### GMM para Panel Data Dinámico

**Modelo:**
```
Y_it = ρY_{it-1} + βX_it + αᵢ + ε_it
```

**Problema:**
- Y_{it-1} correlacionado con αᵢ → OLS inconsistente
- Fixed Effects elimina αᵢ pero Y_{it-1} - Ȳ_i correlacionado con ε_{it} - ε̄_i → FE inconsistente (para T pequeño)

### Arellano-Bond (1991): Difference GMM

**Transformación first-difference:**
```
ΔY_it = ρΔY_{it-1} + βΔX_it + Δε_it

Donde ΔY_it = Y_it - Y_{it-1}
```

**Condiciones de momentos:**
```
E[Y_{it-s} · Δε_it] = 0  para s ≥ 2, t = 3, ..., T
E[X_{it-s} · Δε_it] = 0  para s ≥ 2 (si X predeterminado)
```

**Instrumentos:**
- Y_{it-2}, Y_{it-3}, ..., Y_{i1} para ΔY_{it-1}
- Creciente número de instrumentos con t (instrument proliferation)

### Blundell-Bond (1998): System GMM

**Problema de Difference GMM:**
- Instrumentos débiles si series muy persistentes (ρ ≈ 1)
- Y_{it-2} poco correlacionado con ΔY_{it-1}

**Solución:** Combinar ecuaciones en diferencias y niveles

**Sistema:**
```
Ecuaciones en diferencias: ΔY_it = ρΔY_{it-1} + βΔX_it + Δε_it
Ecuaciones en niveles:     Y_it = ρY_{it-1} + βX_it + αᵢ + ε_it
```

**Condiciones adicionales:**
```
E[ΔY_{it-1} · (αᵢ + ε_it)] = 0
```
- Requiere stationarity de (Y_it, X_it)

**Instrumentos para niveles:**
- ΔY_{it-1} para Y_{it-1} en ecuación de niveles

### GMM Two-Step vs One-Step

**One-Step GMM:**
- W = matriz identidad (no óptima)
- Menos eficiente pero más robusto

**Two-Step GMM:**
```
Paso 1: Estimar θ̂₁ con W = I
Paso 2: Construir Ŵ = [Σᵢ ĝᵢĝ'ᵢ]⁻¹ usando residuos de paso 1
        Reestimar θ̂₂ con Ŵ óptima
```
- Asintóticamente eficiente
- Errores estándar pueden ser inconsistentes (corrección de Windmeijer, 2005)

### Tests de Validez

#### 1. **Sargan-Hansen J-Test (Sobreidentificación)**
```
H₀: Condiciones de momentos válidas (instrumentos exógenos)
```
- Estadístico: J ~ χ²(L - K)
- L = # instrumentos, K = # parámetros

#### 2. **Arellano-Bond Test (Autocorrelación)**

**AR(1) test:**
```
H₀: No autocorrelación de primer orden en Δε_it
```
- **Esperado:** Rechazo (por construcción: ε_it y ε_{it-1} en Δε_it)

**AR(2) test:**
```
H₀: No autocorrelación de segundo orden en Δε_it
```
- **Crítico:** No rechazo requerido para validez de Y_{it-2} como instrumento
- Rechazo → Instrumentos inválidos (violan E[Y_{it-2} · Δε_it] = 0)

### Instrument Proliferation (Problema)

**Riesgo:** Demasiados instrumentos (L) relativo a N

**Consecuencias:**
- Sobreajuste (overfitting)
- Sargan test pierde poder (siempre no rechaza)
- Sesgo finito sample

**Solución:** "Collapse" instruments

**Regla de Roodman (2009):**
- L < N (idealmente L << N)
- Limitar profundidad de rezagos (ej: solo t-2, t-3)
- Combinar instrumentos en subsets

### Cuándo Usar GMM

✅ **Usar GMM cuando:**
- Panel dinámico (Y_{t-1} como regresor)
- N grande, T pequeño (typical: N > 100, T < 10)
- Endogeneidad de regresores
- Heterogeneidad no observada (αᵢ)

❌ **No usar GMM cuando:**
- T grande (T > 20): usar FE con errores corregidos para autocorrelación
- N pequeño (N < 50): problemas de inferencia asintótica
- Instrumentos débiles o dudosos

---

## 📊 IMPLEMENTACIÓN EN DEPENDENCY LAB

### API Endpoints

**Backend:** `backend/ResearchAutomation.API/Controllers/EconometricController.cs`

#### 1. OLS Estimation
```http
POST /api/econometric/ols
Content-Type: application/json

{
  "dependentVariable": "SDI",
  "independentVariables": ["log_gdppc", "trade_openness", "fdi_gdp"],
  "startYear": 2000,
  "endYear": 2023,
  "includeIntercept": true,
  "robustStandardErrors": true,
  "confidenceLevel": 0.95
}
```

#### 2. Fixed Effects
```http
POST /api/econometric/fixed-effects
Content-Type: application/json

{
  "dependentVariable": "growth_rate",
  "independentVariables": ["investment_rate", "education", "trade"],
  "entityColumn": "iso3",
  "timeColumn": "year",
  "clusteredStandardErrors": true
}
```

#### 3. Random Effects
```http
POST /api/econometric/random-effects
Content-Type: application/json

{
  "dependentVariable": "inequality",
  "independentVariables": ["log_income", "education", "democracy"],
  "entityColumn": "iso3",
  "timeColumn": "year"
}
```

#### 4. Two-Way Fixed Effects
```http
POST /api/econometric/twoway-fe
Content-Type: application/json

{
  "dependentVariable": "Y",
  "independentVariables": ["X1", "X2"],
  "entityColumn": "iso3",
  "timeColumn": "year",
  "includeTimeEffects": true
}
```

#### 5. IV-2SLS
```http
POST /api/econometric/iv-2sls
Content-Type: application/json

{
  "dependentVariable": "growth",
  "independentVariables": ["trade_openness"],
  "instruments": ["geography_predicted_trade"],
  "lags": 0
}
```

#### 6. GMM
```http
POST /api/econometric/gmm
Content-Type: application/json

{
  "dependentVariable": "Y",
  "independentVariables": ["Y_lag1", "X"],
  "entityColumn": "iso3",
  "timeColumn": "year",
  "maxLagInstruments": 3
}
```

### Response Format

```json
{
  "modelId": "uuid",
  "modelType": "FixedEffects",
  "dependentVariable": "SDI",
  "independentVariables": ["log_gdppc", "trade"],
  "observations": 840,
  "rSquared": 0.523,
  "adjustedRSquared": 0.518,
  "fStatistic": 102.45,
  "fStatisticPValue": 0.0000,
  "coefficients": [
    {
      "variable": "log_gdppc",
      "coefficient": -0.0234,
      "standardError": 0.0087,
      "tStatistic": -2.69,
      "pValue": 0.0073,
      "confidenceIntervalLower": -0.0405,
      "confidenceIntervalUpper": -0.0063,
      "significance": "***"
    }
  ],
  "diagnostics": {
    "durbinWatson": 1.89,
    "breuschPagan": {
      "statistic": 23.45,
      "pValue": 0.0001,
      "interpretation": "Reject homoscedasticity"
    },
    "hausman": {
      "statistic": 15.67,
      "pValue": 0.0034,
      "interpretation": "Use Fixed Effects"
    }
  }
}
```

---

## 📚 Referencias

### Textos Fundamentales

1. **Wooldridge, J. M.** (2010). *Econometric Analysis of Cross Section and Panel Data* (2nd ed.). MIT Press.
   - Referencia definitiva para panel data
   - Capítulos 10-11: Fixed and Random Effects
   - Capítulo 14: GMM

2. **Greene, W. H.** (2018). *Econometric Analysis* (8th ed.). Pearson.
   - Tratamiento comprehensivo de todos los métodos
   - Capítulo 9: Panel Data
   - Capítulo 8: IV y 2SLS

3. **Cameron, A. C., & Trivedi, P. K.** (2005). *Microeconometrics: Methods and Applications*. Cambridge University Press.
   - Énfasis en aplicaciones
   - Capítulos 21-23: Panel Data methods

4. **Angrist, J. D., & Pischke, J. S.** (2009). *Mostly Harmless Econometrics: An Empiricist's Companion*. Princeton University Press.
   - Enfoque intuitivo y aplicado
   - Capítulo 5: Fixed Effects y DiD

### Papers Metodológicos Clave

**Fixed Effects:**
5. **Mundlak, Y.** (1978). "On the Pooling of Time Series and Cross Section Data". *Econometrica*, 46(1), 69-85.
   - Fundamentos teóricos de FE

**Instrumental Variables:**
6. **Stock, J. H., & Yogo, M.** (2005). "Testing for Weak Instruments in Linear IV Regression". In *Identification and Inference for Econometric Models*, 80-108.
   - Tests de instrumentos débiles

7. **Frankel, J. A., & Romer, D. H.** (1999). "Does Trade Cause Growth?". *American Economic Review*, 89(3), 379-399.
   - Ejemplo clásico de IV con geografía

**Difference-in-Differences:**
8. **Bertrand, M., Duflo, E., & Mullainathan, S.** (2004). "How Much Should We Trust Differences-In-Differences Estimates?". *Quarterly Journal of Economics*, 119(1), 249-275.
   - Problemas de inferencia en DiD

9. **Goodman-Bacon, A.** (2021). "Difference-in-Differences with Variation in Treatment Timing". *Journal of Econometrics*, 225(2), 254-277.
   - Heterogeneidad en TWFE

**GMM Dinámico:**
10. **Arellano, M., & Bond, S.** (1991). "Some Tests of Specification for Panel Data: Monte Carlo Evidence and an Application to Employment Equations". *Review of Economic Studies*, 58(2), 277-297.
    - Difference GMM original

11. **Blundell, R., & Bond, S.** (1998). "Initial Conditions and Moment Restrictions in Dynamic Panel Data Models". *Journal of Econometrics*, 87(1), 115-143.
    - System GMM

12. **Roodman, D.** (2009). "How to Do xtabond2: An Introduction to Difference and System GMM in Stata". *Stata Journal*, 9(1), 86-136.
    - Guía práctica de GMM

**Errores Estándar:**
13. **White, H.** (1980). "A Heteroskedasticity-Consistent Covariance Matrix Estimator and a Direct Test for Heteroskedasticity". *Econometrica*, 48(4), 817-838.
    - Errores estándar robustos

14. **Cameron, A. C., Gelbach, J. B., & Miller, D. L.** (2011). "Robust Inference With Multiway Clustering". *Journal of Business & Economic Statistics*, 29(2), 238-249.
    - Clustered standard errors

---

## ⚠️ Advertencias y Buenas Prácticas

### 1. Especificación del Modelo

❌ **Mala práctica:** Data mining (probar muchas especificaciones, reportar la "mejor")
✅ **Buena práctica:** Pre-register specification, justify teóricamente

❌ **Mala práctica:** Incluir todos los controles disponibles
✅ **Buena práctica:** Justificar cada control, testear robustez

### 2. Identificación Causal

⚠️ **Regresión ≠ Causalidad**
- Correlación no implica causalidad
- Identificar fuentes de variación exógena
- Explicitar supuestos de identificación

**Hierarchy of credibility (Angrist & Pischke):**
1. Randomized experiments (gold standard)
2. Quasi-experiments (natural experiments, DiD, RDD)
3. IV con instrumentos plausibles
4. Matching/weighting methods
5. Control exhaustivo de observables
6. Regresión simple (solo descriptiva)

### 3. Inferencia Estadística

⚠️ **p-values no son suficientes:**
- Reportar magnitudes económicas (economic significance)
- Considerar poder estadístico (statistical power)
- No "p-hacking" (buscar significancia ajustando modelo)

✅ **Reporte completo:**
- Coeficientes + errores estándar
- Intervalos de confianza
- Tests de robustez
- Análisis de sensibilidad

### 4. Panel Data Específico

⚠️ **Fixed Effects no es panacea:**
- Solo controla heterogeneidad time-invariant
- No controla choques time-varying correlacionados con X
- No identifica efectos de variables que no varían within-unit

⚠️ **GMM requiere expertise:**
- Fácil abusar (instrument proliferation)
- Instrumentos débiles/inválidos → resultados espurios
- Reportar SIEMPRE tests de validez (Hansen, AR2)

### 5. Replicabilidad

✅ **Documentar:**
- Código completo (scripts R/Python)
- Versión de datos utilizada
- Software y versiones
- Decisiones de limpieza de datos
- Observaciones excluidas y por qué

---

## 📧 Contacto

**Proyecto:** Dependency Lab 3.0
**Backend:** `backend/ResearchAutomation.API/Controllers/EconometricController.cs`
**Última actualización:** 2026-03-30

---

**⚠️ DISCLAIMER:** Los métodos econométricos son herramientas, no sustitutos del pensamiento crítico. La calidad de resultados depende crucialmente de:
1. Calidad de datos
2. Validez de supuestos de identificación
3. Justificación teórica del modelo
4. Transparencia en reporte

**Este documento provee fundamentos metodológicos rigurosos para análisis cuantitativo en Dependency Lab 3.0.**
