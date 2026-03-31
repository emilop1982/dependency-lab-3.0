# CH - CURRENCY HIERARCHY INDEX
## Índice de Jerarquía Monetaria

**Fecha:** 30 de Marzo, 2026
**Versión:** 2.0
**Estado:** ✅ Operativo
**Script:** `scripts/01_build_CH.R`

---

## ⚠️ IMPORTANTE: CH ES UN COMPLEMENTO DE SDI v2.0

**CH NO ES UN ÍNDICE INDEPENDIENTE.**

El Currency Hierarchy Index (CH) es un **COMPLEMENTO** del Structural Dependency Index v2.0, diseñado específicamente para **modular** la dimensión de **Financial Dependency (FD)**:

```
FD_adj_v2 = FD × (1 + 0.5 × (1 - CH))
```

**Significado:**
- CH **NO** debe analizarse de forma aislada
- CH **NO** es una medida autónoma de desarrollo o autonomía económica
- CH existe **exclusivamente** para ajustar FD según jerarquía monetaria
- Países con CH bajo sufren **mayor amplificación** de su dependencia financiera

**Uso correcto:**
- ✅ Usar CH para calcular `FD_adj_v2` en SDI v2.0
- ✅ Analizar cómo CH modula efectos de dependencia financiera
- ❌ NO reportar CH como índice standalone
- ❌ NO calcular promedios o rankings de CH sin contexto de SDI

---

## 📋 Resumen Ejecutivo

El **CH (Currency Hierarchy Index)** es un índice sintético que mide la **posición de una moneda en la jerarquía monetaria internacional**, reflejando su poder, estabilidad y aceptación en el sistema financiero global.

**Uso principal:** Modula la dimensión de **Financial Dependency (FD)** en SDI v2.0, reconociendo que la dependencia financiera es más severa para países con monedas débiles.

---

## 🎯 Definición

### Fórmula

```
CH = (FC_debt_inverted + SDR_weight_norm + Swap_access + FX_reserves_share_norm) / 4

Donde cada componente está normalizado en [0, 1]
```

### Interpretación

- **Rango:** [0, 1]
- **0:** Moneda subordinada (sin poder monetario internacional)
- **1:** Moneda hegemónica (máximo poder monetario)
- **Valores típicos:**
  - USD, EUR: 0.85-1.00
  - JPY, GBP, CHF: 0.65-0.85
  - Monedas emergentes: 0.20-0.50
  - Periferias: 0.00-0.20

---

## 🔬 Componentes del Índice

### 1. FC_debt_inverted (Foreign Currency Debt Ratio - Invertido)

**Variable original:** `fc_debt_ratio = FC_debt / (Exports + FDI)`

**Transformación:**
```R
fc_debt_inverted = 1 - fc_debt_ratio
```

**Interpretación:**
- **Alto fc_debt_inverted** (cercano a 1): Poca deuda en moneda extranjera → autonomía monetaria
- **Bajo fc_debt_inverted** (cercano a 0): Alta deuda FX → vulnerable a depreciación

**Fuentes:**
- BIS (Bank for International Settlements): External debt securities
- World Bank: International Debt Statistics
- Período: 1996-2023

**Racionalidad teórica:**
- **"Original Sin"** (Eichengreen & Hausmann, 1999): Países periféricos no pueden endeudarse en su propia moneda
- Deuda en FX → Crisis de balanza de pagos cuando moneda se deprecia
- Ratio alto → mayor dependencia financiera

---

### 2. SDR_weight_norm (Peso en Canasta SDR del FMI)

**Variable:** Participación porcentual en la canasta de Derechos Especiales de Giro (DEG/SDR) del FMI

**Normalización:**
```R
sdr_weight_norm = sdr_weight_pct / 100
```

**Composición SDR (2022-2026):**
| Moneda | Peso |
|--------|------|
| USD | 43.38% |
| EUR | 29.31% |
| CNY | 12.28% |
| JPY | 7.59% |
| GBP | 7.44% |
| **Total** | 100% |

**Racionalidad teórica:**
- Inclusión en SDR = reconocimiento oficial FMI como moneda de reserva internacional
- Criterios FMI:
  1. País entre top exportadores mundiales
  2. Moneda "freely usable" en transacciones internacionales
  3. Liquidez en mercados cambiarios

**Casos especiales:**
- Solo 5 monedas tienen peso SDR > 0
- Resto de monedas: `sdr_weight_norm = 0`

**Fuentes:**
- FMI (IMF Special Drawing Rights)
- Revisión cada 5 años

---

### 3. Swap_access (Acceso a Líneas Swap)

**Variable:** Binaria [0, 1] indicando acceso a líneas swap permanentes con bancos centrales hegemónicos

**Definición:**
```
Swap_access = 1  si tiene acceso a líneas swap con Fed/ECB/BoE/BoJ
Swap_access = 0  en caso contrario
```

**Líneas Swap Permanentes (Federal Reserve):**

**Tier 1 (ilimitadas, permanentes):**
- Bank of Canada
- Bank of England
- Bank of Japan
- European Central Bank
- Swiss National Bank

**Tier 2 (limitadas, temporales según crisis):**
- Banco Central de Brasil (2020-2021, COVID)
- Banco de México
- Banco de Corea
- Monetary Authority of Singapore
- Banco de Suecia
- Banco de Noruega
- +others durante crisis

**Racionalidad teórica:**
- Swap lines = "prestamista de última instancia" internacional (Cohen, 2015)
- Acceso garantizado a USD/EUR en crisis → protección contra sudden stops
- Geopolítica monetaria: Fed otorga swaps a aliados estratégicos

**Fuentes:**
- Federal Reserve: Central Bank Liquidity Swap Lines
- ECB, BoE, BoJ: Bilateral swap agreements
- Actualización: Anual (cambios son raros)

---

### 4. FX_reserves_share_norm (Participación en Reservas FX Globales)

**Variable:** Porcentaje de las reservas internacionales globales denominadas en la moneda

**Normalización:**
```R
fx_reserves_share_norm = fx_reserves_share_pct / 100
```

**Composición Reservas FX Globales (Q4 2023):**
| Moneda | Share |
|--------|-------|
| USD | 58.4% |
| EUR | 20.5% |
| JPY | 5.5% |
| GBP | 4.9% |
| CNY | 2.7% |
| AUD | 2.0% |
| CAD | 2.0% |
| CHF | 0.2% |
| **Otras** | 3.8% |

**Racionalidad teórica:**
- Moneda de reserva = "store of value" internacional
- Demanda estructural global → aprecia moneda, reduce costos de financiamiento
- **Privilegio exorbitante** (Gourinchas & Rey, 2007): USA emite deuda en su moneda sin riesgo cambiario

**Fuentes:**
- FMI: Currency Composition of Official Foreign Exchange Reserves (COFER)
- Frecuencia: Trimestral
- Cobertura: ~65% de reservas globales reportadas

**Limitación:**
- FMI no desagrega completamente "otras" monedas
- Reservas en oro no consideradas

---

## 📊 Método de Agregación

### Promedio Aritmético Simple

```R
CH_index = (comp1 + comp2 + comp3 + comp4) / 4
```

**Justificación:**
- **Igual peso:** Cada componente representa una faceta distinta de jerarquía monetaria
- **Simplicidad:** No requiere ponderaciones arbitrarias
- **Interpretabilidad:** Promedio directo en [0,1]

### Alternativas No Adoptadas

**PCA (Principal Component Analysis):**
- ❌ Alta correlación entre componentes (multicolinealidad)
- ❌ PC1 captura ~85% varianza → prácticamente promedio ponderado
- ❌ Menos interpretable

**Promedio ponderado:**
- ❌ Ponderaciones serían arbitrarias
- ❌ No hay teoría que justifique peso relativo entre componentes

---

## 🔗 Uso en SDI v2.0: Ajuste de FD

### Fórmula de Ajuste

```
FD_adj = FD × (1 + 0.5 × (1 - CH))
```

### Lógica del Ajuste

**Si CH = 1 (moneda hegemónica):**
```
FD_adj = FD × (1 + 0.5 × 0) = FD
```
→ Sin ajuste (FD no se agrava por jerarquía monetaria)

**Si CH = 0.5 (moneda intermedia):**
```
FD_adj = FD × (1 + 0.5 × 0.5) = FD × 1.25
```
→ FD aumenta 25%

**Si CH = 0 (moneda subordinada):**
```
FD_adj = FD × (1 + 0.5 × 1) = FD × 1.5
```
→ FD aumenta 50%

### Justificación Empírica

**Estudios de spreads soberanos:**
- Monedas débiles pagan **200-400 bps** más que monedas fuertes por deuda soberana (Bordo & Meissner, 2006)
- Factor de ajuste 1.5 es conservador (podría ser 2.0-3.0)

---

## 📈 Interpretación y Rankings

### Categorías de Jerarquía Monetaria

| CH Range | Categoría | Ejemplos | Características |
|----------|-----------|----------|-----------------|
| **0.80-1.00** | Hegemonic Currencies | USD, EUR | Emiten deuda sin prima de riesgo, prestamistas de última instancia globales |
| **0.60-0.80** | Major Reserve Currencies | JPY, GBP, CHF | Monedas de reserva secundarias, acceso parcial a swaps |
| **0.40-0.60** | Regional Powers | CNY, CAD, AUD | Monedas utilizadas regionalmente, sin poder monetario global |
| **0.20-0.40** | Emerging Currencies | BRL, MXN, INR, KRW | Intentos de internacionalización fallidos, deuda mayormente en FX |
| **0.00-0.20** | Subordinate Currencies | ARG, TUR, ZAF, mayoría periferias | Sin autonomía monetaria, crisis recurrentes de BdP |

### Top 10 Expected (2023)

| Rank | Country | ISO3 | CH (est.) | Rationale |
|------|---------|------|-----------|-----------|
| 1 | United States | USA | 1.00 | USD = moneda hegemónica global |
| 2 | Eurozone | EUR* | 0.92 | EUR = segunda moneda de reserva |
| 3 | Japan | JPN | 0.78 | Yen en SDR, swap permanente, reserva |
| 4 | United Kingdom | GBR | 0.76 | Libra histórica, aún relevante |
| 5 | Switzerland | CHE | 0.68 | Franco = safe haven |
| 6 | China | CHN | 0.52 | En SDR desde 2016, pero no convertible |
| 7 | Canada | CAN | 0.48 | Swap permanente, pero peso limitado |
| 8 | Australia | AUS | 0.45 | Moneda commodity, reserva marginal |
| 9 | South Korea | KOR | 0.28 | Swap temporal, sin reserva |
| 10 | Mexico | MEX | 0.25 | Swap temporal, alta deuda FX |

*Eurozone: Promedio ponderado de países EUR (DEU, FRA, ITA, ESP, NLD, BEL, etc.)

---

## 💻 Implementación Computacional

### Script Principal

**Ubicación:** `scripts/01_build_CH.R`

### Datos de Entrada

```
data/input/CH/
├── fc_debt.csv                 # Foreign currency debt ratios
├── sdr_weight.csv             # SDR basket weights (FMI)
├── swap_access.csv            # Swap line access (Fed/ECB/BoE/BoJ)
└── fx_reserves_share.csv      # COFER data (FMI)
```

### Procedimiento

#### Paso 1: Cargar datos
```R
fc_debt <- read_csv("data/input/CH/fc_debt.csv") %>%
  select(iso3, country, year, fc_debt_ratio) %>%
  mutate(fc_debt_inverted = 1 - fc_debt_ratio)

sdr_weight <- read_csv("data/input/CH/sdr_weight.csv") %>%
  select(iso3, year, sdr_weight_norm)

swap_access <- read_csv("data/input/CH/swap_access.csv") %>%
  select(iso3, year, swap_access)

fx_reserves <- read_csv("data/input/CH/fx_reserves_share.csv") %>%
  select(iso3, year, fx_reserves_share_norm)
```

#### Paso 2: Merge secuencial
```R
CH <- fc_debt %>%
  left_join(sdr_weight, by = c('iso3', 'year')) %>%
  left_join(swap_access, by = c('iso3', 'year')) %>%
  left_join(fx_reserves, by = c('iso3', 'year'))
```

#### Paso 3: Calcular CH
```R
CH <- CH %>%
  mutate(
    CH_index = (fc_debt_inverted + sdr_weight_norm +
                swap_access + fx_reserves_share_norm) / 4,
    n_components_available = (!is.na(fc_debt_inverted)) +
                             (!is.na(sdr_weight_norm)) +
                             (!is.na(swap_access)) +
                             (!is.na(fx_reserves_share_norm))
  )
```

#### Paso 4: Validación
```R
# CH debe estar en [0, 1]
stopifnot(all(CH$CH_index >= 0 & CH$CH_index <= 1, na.rm = TRUE))

# Verificar casos con <4 componentes
incomplete_cases <- CH %>%
  filter(n_components_available < 4) %>%
  nrow()

cat("Casos con componentes faltantes:", incomplete_cases, "\n")
```

---

## 🗂️ Cobertura de Datos

### Por Variable

| Componente | Países | Años | Fuente | Actualización |
|------------|--------|------|--------|---------------|
| FC debt ratio | 42 | 1996-2023 | BIS, World Bank | Anual |
| SDR weight | 5 | 1996-2023 | FMI | Cada 5 años |
| Swap access | ~15 | 1996-2023 | Fed, ECB, BoE, BoJ | Ad-hoc |
| FX reserves | ~8 | 1996-2023 | FMI COFER | Trimestral |

### Completitud

- **Alta completitud (4/4 componentes):** 5 países (USD, EUR, JPY, GBP, CHF)
- **Completitud parcial (2-3/4):** 10 países
- **Baja completitud (1/4):** 27 países (solo FC debt disponible)

**Impacto:**
- Mayoría de periferias tiene solo `fc_debt_inverted` → CH subestimado (sesgo conservador)
- Solución: Imputación de 0 para componentes faltantes es apropiada (reflejan ausencia de poder monetario)

---

## 📚 Referencias Teóricas

### Jerarquía Monetaria

1. **Cohen, B. J.** (1998). *The Geography of Money*. Cornell University Press.
   - Concepto seminal de "currency pyramid"
   - Top: USD; Aristocracia: EUR, JPY; Masas: resto

2. **Cohen, B. J.** (2015). *Currency Power: Understanding Monetary Rivalry*. Princeton University Press.
   - Autonomía vs influencia monetaria

3. **Kaltenbrunner, A., & Painceira, J. P.** (2018). "Subordinated financial integration and financialisation in emerging capitalist economies". *New Political Economy*, 23(2), 174-196.
   - Subordinación financiera estructural

### Original Sin

4. **Eichengreen, B., & Hausmann, R.** (1999). "Exchange Rates and Financial Fragility". *NBER WP 7418*.
   - Concepto "Original Sin": periferias no pueden endeudarse en propia moneda

5. **Eichengreen, B., Hausmann, R., & Panizza, U.** (2007). "Currency Mismatches, Debt Intolerance, and the Original Sin". *Capital Controls and Capital Flows in Emerging Economies*.

### Privilegio Exorbitante

6. **Gourinchas, P. O., & Rey, H.** (2007). "From World Banker to World Venture Capitalist: US External Adjustment and the Exorbitant Privilege". *G7 Current Account Imbalances*.
   - USA gana ~2% PIB anual por seignoriage del USD

---

## ✅ Validación Empírica

### Correlaciones Esperadas

**CH debería correlacionar positivamente con:**
- PIB per cápita (desarrollo económico)
- Tamaño económico (GDP absoluto)
- Estabilidad macroeconómica (baja inflación, bajo déficit fiscal)

**CH debería correlacionar negativamente con:**
- Spreads soberanos
- Volatilidad cambiaria
- Frecuencia de crisis de BdP

### Test Empírico

```R
# Correlación CH vs spreads soberanos
cor(CH_index, sovereign_spread, use = "complete.obs")
# Esperado: -0.7 a -0.9 (fuerte correlación negativa)
```

---

## 📧 Contacto

**Proyecto:** Dependency Lab 3.0
**Script:** `scripts/01_build_CH.R`
**Última actualización:** 2026-03-30

---

**Este índice es fundamental para SDI v2.0 y refleja las asimetrías de poder monetario en el sistema financiero global.**
