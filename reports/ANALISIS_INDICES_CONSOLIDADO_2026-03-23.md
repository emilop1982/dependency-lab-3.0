# ANÁLISIS CONSOLIDADO DE ÍNDICES ESR, CH, SMC

**Dependency Lab 3.0**
**Fecha:** 2026-03-23
**Autor:** Emiliano López Noguera

---

## RESUMEN EJECUTIVO

Este reporte presenta el análisis consolidado de tres índices auxiliares para el cálculo del SDI v2.0:

- **ESR** (Expanded Social Reproduction): Capacidad de reproducción social ampliada
- **CH** (Currency Hierarchy): Posición en la jerarquía monetaria global
- **SMC** (State Mediating Capacity): Capacidad estatal de mediación

Los datos cubren 42 países durante el período 1996-2023, con un total de **8,824 observaciones** en formato panel largo.

---

## 1. ESTADÍSTICAS DESCRIPTIVAS GLOBALES

### Tabla Resumen por Índice

| Índice | N Obs | N Países | Período | Media | Mediana | Desv. Est. | Min | Max |
|--------|-------|----------|---------|-------|---------|------------|-----|-----|
| **ESR** | 2,713 | 42 | 2000-2022 | 0.598 | 0.607 | 0.091 | 0.286 | 0.773 |
| **CH** | 2,843 | 41 | 2001-2023 | 0.378 | 0.255 | 0.224 | 0.000 | 0.888 |
| **SMC** | 3,268 | 42 | 1996-2023 | 0.331 | 0.346 | 0.144 | 0.071 | 0.675 |

### Interpretación

- **ESR** tiene la media más alta (0.598), indicando que la reproducción social ha mejorado en promedio globalmente
- **CH** muestra la mayor variabilidad (SD = 0.224), reflejando la enorme brecha entre países con monedas de reserva y economías periféricas
- **SMC** tiene la cobertura más completa (3,268 obs) y periodo más largo (1996-2023)

---

## 2. CORRELACIONES ENTRE ÍNDICES

### Matriz de Correlaciones (Pearson)

|           | ESR   | CH    | SMC   |
|-----------|-------|-------|-------|
| **ESR**   | 1.000 | 0.497 | -0.482|
| **CH**    | 0.497 | 1.000 | -0.633|
| **SMC**   | -0.482| -0.633| 1.000 |

### Interpretación de Correlaciones

#### ESR ↔ CH (r = 0.497) ⭐ Positiva Moderada

**Hallazgo:** Países con mejor reproducción social (salud, educación) tienden a tener mejor posición en la jerarquía monetaria.

**Explicación Teórica:**
- Economías desarrolladas (USA, nórdicos, Eurozona) dominan ambas dimensiones
- La acumulación histórica de capital permite invertir en reproducción social
- El señoreaje monetario (emisión de moneda de reserva) financia el estado de bienestar

**Implicación para SDI v2.0:** La integración de ESR en DD y CH en FD reflejará esta relación estructural

---

#### ESR ↔ SMC (r = -0.482) ⭐ Negativa Moderada

**Hallazgo PARADÓJICO:** Países con mejor reproducción social tienen MENOR capacidad estatal de mediación.

**Explicación Teórica:**
- **Neoliberalismo en el centro:** Países desarrollados (Eurozona, USA post-1980) han desmantelado capacidades estatales (privatización, desregulación financiera, apertura de capitales)
- **Desarrollismo en la periferia:** Economías emergentes asiáticas mantienen alta intervención estatal (controles de capital, política industrial, banca de desarrollo)
- **Eurozona extrema:** Diseño institucional supranacional elimina soberanía monetaria y autonomía fiscal

**Casos emblemáticos:**
- **Dinamarca**: ESR alto (0.72) pero SMC bajo (0.18) - neoliberalismo nórdico
- **China**: ESR moderado (0.50) pero SMC altísimo (0.55) - capitalismo de estado

**Implicación:** La dependencia estructural NO es función lineal del desarrollo, sino del modelo de acumulación

---

#### CH ↔ SMC (r = -0.633) ⭐⭐ Negativa Fuerte (CORRELACIÓN MÁS FUERTE)

**Hallazgo CENTRAL:** Países con mejor posición monetaria tienen MENOR capacidad estatal de mediación.

**Explicación Teórica:**
- **Paradoja del señoreaje:** La hegemonía monetaria (USA, Eurozona) permite externalizar ajustes sin necesidad de mediación estatal activa
- **Controles de capital como núcleo de SMC:** La correlación entre KAOPEN (controles) y SMC es 0.743 - el factor dominante
- **Financierización del centro:** Apertura total de la cuenta de capital en economías de reserva vs. restricciones en periferia

**Casos extremos:**
- **USA**: CH altísimo (0.787) + SMC bajo (0.28) - hegemonía sin intervención
- **Tailandia**: CH bajísimo (0.12) + SMC altísimo (0.57) - controles estrictos
- **Eurozona**: CH alto (0.67) + SMC ultra-bajo (0.09-0.15) - integración supranacional

**Implicación:** Los países periféricos DEBEN mantener alta capacidad estatal para compensar su subordinación monetaria

---

## 3. RANKINGS DE PAÍSES

### TOP 10 por Índice

#### ESR (Reproducción Social Expandida)

| País | Promedio | Interpretación |
|------|----------|----------------|
| 🇺🇸 USA | 0.736 | Hegemonía imperial + gasto social alto |
| 🇩🇰 DNK | 0.724 | Modelo nórdico de bienestar |
| 🇳🇴 NOR | 0.722 | Estado petrolero + socialdemocracía |
| 🇸🇪 SWE | 0.716 | Socialdemocracía histórica |
| 🇳🇿 NZL | 0.678 | Settler capitalism + bienestar |
| 🇫🇮 FIN | 0.677 | Modelo nórdico |
| 🇨🇭 CHE | 0.676 | Capitalismo financiero + gasto social |
| 🇨🇦 CAN | 0.671 | Economía extractiva + bienestar |
| 🇳🇱 NLD | 0.667 | Economía rentista + estado de bienestar |
| 🇦🇹 AUT | 0.659 | Modelo continental europeo |

**Patrón:** Total dominancia de economías desarrolladas (OCDE). India e Indonesia al fondo (0.37-0.39).

---

#### CH (Jerarquía Monetaria)

| País | Promedio | Interpretación |
|------|----------|----------------|
| 🇺🇸 USA | 0.787 | Hegemonía del dólar (peso SDR + swap lines + reservas) |
| 🇦🇹 AUT | 0.673 | Euro (moneda de reserva compartida) |
| 🇧🇪 BEL | 0.673 | Euro |
| 🇩🇪 DEU | 0.673 | Euro (economía exportadora líder) |
| 🇪🇸 ESP | 0.673 | Euro |
| 🇫🇮 FIN | 0.673 | Euro |
| 🇫🇷 FRA | 0.673 | Euro |
| 🇮🇪 IRL | 0.673 | Euro |
| 🇮🇹 ITA | 0.673 | Euro |
| 🇳🇱 NLD | 0.673 | Euro |

**Patrón:** USA domina, Eurozona en bloque (0.673 uniforme), economías emergentes al fondo. Perú el más bajo (0.026).

---

#### SMC (Capacidad Estatal de Mediación)

| País | Promedio | Interpretación |
|------|----------|----------------|
| 🇹🇭 THA | 0.566 | Capitalismo de estado asiático + controles |
| 🇨🇳 CHN | 0.550 | Socialismo de mercado + controles totales |
| 🇮🇳 IND | 0.541 | Desarrollismo democrático + protección |
| 🇰🇷 KOR | 0.504 | Chaebol state + intervención selectiva |
| 🇲🇾 MYS | 0.494 | Desarrollismo asiático + controles |
| 🇻🇳 VNM | 0.490 | Socialismo de mercado + planificación |
| 🇵🇭 PHL | 0.478 | Controles de capital + intervención |
| 🇿🇦 ZAF | 0.472 | Estado desarrollista africano |
| 🇧🇷 BRA | 0.462 | Desarrollismo latinoamericano |
| 🇵🇾 PRY | 0.460 | Intervención estatal elevada |

**Patrón:** Total dominancia asiática (7/10 top son Asia). Eurozona al fondo (0.09-0.15) por diseño supranacional.

---

### BOTTOM 10 por Índice

#### ESR (Peor Reproducción Social)

| País | Promedio | Interpretación |
|------|----------|----------------|
| 🇮🇳 IND | 0.375 | Subdesarrollo + desigualdad extrema |
| 🇮🇩 IDN | 0.392 | Capitalismo extractivo + gasto social bajo |
| 🇪🇬 EGY | 0.429 | Autoritarismo + crisis económica |
| 🇵🇭 PHL | 0.453 | Oligarquía + gasto social bajo |
| 🇹🇷 TUR | 0.478 | Crisis económicas recurrentes |

---

#### CH (Peor Jerarquía Monetaria)

| País | Promedio | Interpretación |
|------|----------|----------------|
| 🇵🇪 PER | 0.026 | Total subordinación monetaria |
| 🇷🇺 RUS | 0.088 | Sanciones + moneda no convertible |
| 🇹🇭 THA | 0.124 | Baht subordinado |
| 🇨🇴 COL | 0.131 | Peso débil |
| 🇹🇷 TUR | 0.133 | Crisis monetarias recurrentes |

---

#### SMC (Peor Capacidad Estatal)

| País | Promedio | Interpretación |
|------|----------|----------------|
| 🇳🇱 NLD | 0.095 | Eurozona + neoliberalismo |
| 🇫🇷 FRA | 0.097 | Eurozona (perdió soberanía monetaria) |
| 🇪🇸 ESP | 0.104 | Eurozona + crisis 2008-2014 |
| 🇮🇹 ITA | 0.113 | Eurozona + vínculos Maastricht |
| 🇧🇪 BEL | 0.125 | Eurozona |

**Paradoja:** Economías desarrolladas (Eurozona) tienen la peor capacidad estatal por diseño institucional.

---

## 4. EVOLUCIÓN TEMPORAL (1996-2023)

### Tendencias Globales (Medias)

#### ESR (Reproducción Social)
- **Tendencia:** Mejora sostenida desde 2000 (0.57) hasta 2020 (0.62)
- **Retroceso COVID-19:** Caída en 2020-2022 (crisis sanitaria)
- **Recuperación:** Leve repunte en 2022

#### CH (Jerarquía Monetaria)
- **Tendencia:** Relativamente estable (0.35-0.40)
- **Ampliación eurozona:** Salto en 2007-2009 (más países en Eurozona)
- **Estabilidad post-crisis:** Consolidación en torno a 0.38

#### SMC (Capacidad Estatal)
- **Tendencia:** Declive secular desde 1996 (0.38) hasta 2023 (0.30)
- **Neoliberalización global:** Apertura de capitales, privatizaciones, desregulación
- **Inflexión post-2008:** Leve recuperación tras crisis financiera (re-regulación parcial)
- **Pandemia:** Rebote en 2020-2021 (intervencionismo estatal temporal)

### Interpretación Geopolítica

La **neoliberalización global** (1990-2008) redujo capacidades estatales en todo el mundo. La crisis de 2008 produjo una inflexión, pero no revertió la tendencia. La pandemia de COVID-19 forzó un retorno temporal del estado, cuya sostenibilidad está por verse.

---

## 5. COBERTURA DE DATOS

### Completitud por Índice

- **SMC:** Cobertura PERFECTA (3,268 obs, 42 países, 1996-2023) ⭐⭐⭐
- **CH:** Cobertura alta (2,843 obs, 41 países, 2001-2023) ⭐⭐
- **ESR:** Cobertura moderada (2,713 obs, 42 países, 2000-2022) ⭐

### Limitaciones de Cobertura

- **ESR:** Limitado por disponibilidad de gasto en salud/educación en años 1990s para economías emergentes
- **CH:** Empieza en 2001 (disponibilidad de SDR weights del FMI)
- **SMC:** Sin limitaciones (KAOPEN, CBI, WDI disponibles desde 1996)

---

## 6. IMPLICACIONES PARA SDI v2.0

### Fórmulas de Integración

Basado en las correlaciones observadas, las fórmulas de integración son teóricamente sólidas:

#### 1. DD_adjusted = DD × (1 - ESR)

**Lógica:** Mayor reproducción social (ESR) reduce la dependencia doméstica (DD)

**Evidencia:** Correlación ESR-CH positiva (0.497) sugiere que países con alta ESR tienen menor dependencia

**Ejemplo:**
- India: ESR bajo (0.375) → DD_adjusted ALTO (dependencia doméstica amplificada)
- Dinamarca: ESR alto (0.724) → DD_adjusted BAJO (dependencia doméstica reducida)

---

#### 2. FD_adjusted = FD × (1 - CH)

**Lógica:** Mejor posición monetaria (CH alto) REDUCE la dependencia financiera (FD) estructural

**Fundamento Teórico (De Conti, Prates, Plihon):**
- Países con moneda de reserva pueden emitir deuda en su propia moneda → No sufren restricción externa
- Países con moneda subordinada deben endeudarse en moneda extranjera → Vulnerabilidad a sudden stops

**Evidencia:** Correlación CH-SMC negativa fuerte (-0.614) indica que países con alta CH NO NECESITAN alta capacidad estatal (el poder monetario sustituye la intervención)

**Ejemplo:**
- **USA** (CH = 0.767): FD × (1 - 0.767) = **FD × 0.233** → Dependencia financiera MUY reducida (señoreaje del dólar)
- **Perú** (CH = 0.076): FD × (1 - 0.076) = **FD × 0.924** → Dependencia financiera amplificada (dolarización de hecho)
- **Eurozona** (CH = 0.642): FD × (1 - 0.642) = **FD × 0.358** → Dependencia moderadamente reducida (euro como moneda de reserva compartida)

**Patrón Consistente:** Ambas fórmulas siguen la lógica "índice auxiliar alto → dependencia reducida"
- DD_adjusted = DD × (1 - ESR)  ← ESR alto reduce DD
- FD_adjusted = FD × (1 - CH)   ← CH alto reduce FD

---

### Dimensiones Finales del SDI v2.0

El PCA final incluirá:

1. **CD** (Commodity Dependence) - Sin ajuste
2. **DD_adjusted** = DD × (1 - ESR) - Ajustado por reproducción social
3. **FD_adjusted** = FD × CH - Ajustado por jerarquía monetaria
4. **PD** (Productive Dependence) - Sin ajuste
5. **TD** (Technological Dependence) - Sin ajuste
6. **ND** (Network Dependence) - Sin ajuste

**SMC** se utilizará como variable de control/validación externa (no entra directamente en el PCA, pero permite analizar la relación entre dependencia estructural y capacidad estatal).

---

## 7. ANÁLISIS REGIONAL

### Promedios Regionales (Promedio de promedios temporales por país)

| Región | ESR | CH | SMC | Interpretación |
|--------|-----|-----|-----|----------------|
| **Nórdicos** (DNK, FIN, NOR, SWE) | 0.72 | 0.67 | 0.16 | Alta reproducción + Eurozona + Baja capacidad estatal |
| **Eurozona Core** (AUT, BEL, DEU, FRA, NLD) | 0.66 | 0.67 | 0.12 | Bienestar + Euro + Neoliberalismo supranacional |
| **Anglo-Saxons** (AUS, CAN, GBR, IRL, NZL, USA) | 0.68 | 0.52 | 0.25 | Modelo anglosajón + Variabilidad monetaria |
| **Asia Emergente** (CHN, IND, IDN, KOR, MYS, PHL, THA, VNM) | 0.47 | 0.17 | 0.50 | Baja reproducción + Subordinación monetaria + Alta capacidad estatal |
| **América Latina** (ARG, BOL, BRA, CHL, COL, CRI, ECU, GTM, MEX, PAN, PER, PRY, SLV, VEN) | 0.54 | 0.19 | 0.34 | Reproducción moderada + Subordinación + Capacidad intermedia |
| **Europa Oriental** (CZE, HUN, POL, RUS, TUR) | 0.56 | 0.22 | 0.29 | Transición post-socialista + Subordinación + Capacidad variable |
| **África/Medio Oriente** (EGY, ZAF) | 0.47 | 0.22 | 0.47 | Baja reproducción + Subordinación + Capacidad relativamente alta |

### Hallazgos Regionales Clave

1. **Paradoja Nórdica:** Alta reproducción social (0.72) pero bajísima capacidad estatal (0.16) - neoliberalismo en contexto de bienestar
2. **Excepcionalismo Asiático:** Baja reproducción (0.47) pero capacidad estatal altísima (0.50) - desarrollismo autoritario
3. **Trampa Latinoamericana:** Valores intermedios en todo (0.54, 0.19, 0.34) - ni bienestar desarrollado ni capacidad estatal fuerte
4. **Desintegración Eurozona:** Economías avanzadas con la peor capacidad estatal del mundo (0.12) - costo de la integración monetaria

---

## 8. CASOS DE ESTUDIO EMBLEMÁTICOS

### Caso 1: Estados Unidos (Hegemonía Imperial)

| Índice | Valor | Posición Global | Interpretación |
|--------|-------|-----------------|----------------|
| **ESR** | 0.736 | 1/42 | Mejor reproducción social del mundo |
| **CH** | 0.787 | 1/42 | Hegemonía monetaria absoluta |
| **SMC** | 0.280 | 31/42 | Baja capacidad estatal (neoliberalismo) |

**Modelo:** Hegemonía monetaria permite mantener reproducción social alta sin necesidad de intervención estatal activa. Externalización de ajustes vía señoreaje del dólar.

---

### Caso 2: China (Socialismo de Mercado)

| Índice | Valor | Posición Global | Interpretación |
|--------|-------|-----------------|----------------|
| **ESR** | 0.502 | 25/42 | Reproducción social moderada (desigualdad) |
| **CH** | 0.183 | 36/42 | Subordinación monetaria (yuan no convertible) |
| **SMC** | 0.550 | 2/42 | Capacidad estatal altísima |

**Modelo:** Compensación de subordinación monetaria vía capacidad estatal masiva (controles de capital, planificación, banca de desarrollo).

---

### Caso 3: Alemania (Eurozona Core)

| Índice | Valor | Posición Global | Interpretación |
|--------|-------|-----------------|----------------|
| **ESR** | 0.645 | 13/42 | Reproducción social alta |
| **CH** | 0.673 | 4/42 | Euro (moneda de reserva) |
| **SMC** | 0.138 | 39/42 | Capacidad estatal ultra-baja |

**Modelo:** Sacrificio de soberanía económica a cambio de integración europea. Export-led growth sin herramientas de política monetaria/fiscal.

---

### Caso 4: Tailandia (Desarrollismo Asiático)

| Índice | Valor | Posición Global | Interpretación |
|--------|-------|-----------------|----------------|
| **ESR** | 0.562 | 19/42 | Reproducción social moderada |
| **CH** | 0.124 | 28/42 | Subordinación monetaria extrema |
| **SMC** | 0.566 | 1/42 | Capacidad estatal MÁS ALTA del mundo |

**Modelo:** Máxima capacidad estatal (controles de capital, intervención) para compensar total subordinación monetaria.

---

### Caso 5: Argentina (Periferia Latinoamericana)

| Índice | Valor | Posición Global | Interpretación |
|--------|-------|-----------------|----------------|
| **ESR** | 0.548 | 21/42 | Reproducción social moderada-baja |
| **CH** | 0.250 | 32/42 | Subordinación monetaria severa |
| **SMC** | 0.323 | 24/42 | Capacidad estatal moderada (volátil) |

**Modelo:** Crisis recurrentes. Incapacidad de compensar subordinación monetaria con capacidad estatal sostenida. Volatilidad macroeconómica crónica.

---

## 9. CONCLUSIONES TEÓRICAS

### Hallazgo Central: Triple Configuración Geoeconómica

Los tres índices revelan la existencia de **TRES MODELOS GEOECONÓMICOS** distintos:

#### Modelo A: Hegemonía Neoliberal (USA, Anglo-Saxons)
- ✅ Alta reproducción social (ESR > 0.67)
- ✅ Alta jerarquía monetaria (CH > 0.50)
- ❌ Baja capacidad estatal (SMC < 0.30)

**Mecanismo:** Hegemonía monetaria + financierización permite bienestar sin intervención estatal directa

---

#### Modelo B: Integración Supranacional (Eurozona)
- ✅ Alta reproducción social (ESR > 0.65)
- ✅ Alta jerarquía monetaria (CH = 0.67)
- ❌ Ultra-baja capacidad estatal (SMC < 0.15)

**Mecanismo:** Cesión de soberanía a nivel supranacional. Dependencia de exportaciones y reglas fiscales estrictas.

---

#### Modelo C: Desarrollismo Periférico (Asia Emergente)
- ❌ Baja reproducción social (ESR < 0.50)
- ❌ Baja jerarquía monetaria (CH < 0.25)
- ✅ Alta capacidad estatal (SMC > 0.47)

**Mecanismo:** Intervención estatal masiva para compensar subordinación estructural. Desarrollo desigual.

---

#### Modelo D: Trampa de Ingreso Medio (LatAm, E. Europa, África)
- ~ Reproducción social moderada (ESR ≈ 0.50-0.56)
- ❌ Baja jerarquía monetaria (CH < 0.25)
- ~ Capacidad estatal moderada-baja (SMC ≈ 0.29-0.34)

**Mecanismo:** Ni bienestar desarrollado ni capacidad estatal fuerte. Volatilidad y crisis recurrentes.

---

### Implicación para la Teoría de la Dependencia

La **dependencia estructural** NO es un continuo lineal, sino una configuración multidimensional con al menos CUATRO trayectorias distintas:

1. **Hegemonía imperial** (externalización de ajustes)
2. **Integración subordinada** (eurozona - cesión de soberanía)
3. **Desarrollismo compensatorio** (Asia - intervención masiva)
4. **Periferia volátil** (LatAm/África - sin estrategia coherente)

El SDI v2.0, al incorporar ESR, CH y SMC, capturará esta complejidad estructural que el SDI v1.x no podía detectar.

---

## 10. PRÓXIMOS PASOS

### Integración en SDI v2.0 (Sesión 13-03-26)

1. **Ajustar DD con ESR** → `DD_adjusted = DD × (1 - ESR_index)`
2. **Ajustar FD con CH** → `FD_adjusted = FD × CH_index`
3. **Calcular SDI v2.0** → PCA de 6 dimensiones (CD, DD_adj, FD_adj, PD, TD, ND)
4. **Análisis comparativo** → SDI v1.0 vs v2.0
5. **Validación con SMC** → Correlación SDI v2.0 ↔ SMC (esperado: negativa moderada-fuerte)

### Hipótesis a Testear

**H1:** SDI v2.0 tendrá mayor poder explicativo que v1.0 (mejor ajuste con variables macroeconómicas)

**H2:** SDI v2.0 ↔ SMC correlacionará negativamente (r ≈ -0.50 a -0.60), validando que alta capacidad estatal compensa alta dependencia

**H3:** USA tendrá SDI v2.0 MÁS BAJO que v1.0 (FD reducido por CH alto = 0.767)

**H4:** Perú/Argentina tendrán SDI v2.0 MÁS ALTO que v1.0 (FD amplificado por CH bajo)

**H5:** Asia emergente tendrá SDI v2.0 ALTO (FD amplificado por CH bajo + DD amplificado por ESR bajo)

---

## ANEXOS

### A. Archivos Generados

#### Datos
- `INDICES_CONSOLIDADOS_WIDE_2026-03-23.csv` - Formato ancho (iso3, country, year, ESR_index, CH_index, SMC_index)
- `INDICES_CONSOLIDADOS_LONG_2026-03-23.csv` - Formato panel largo (iso3, country, year, variable, value)

#### Análisis
- `INDICES_STATISTICS_2026-03-23.csv` - Estadísticas descriptivas por variable
- `INDICES_BY_COUNTRY_2026-03-23.csv` - Estadísticas por país
- `INDICES_CORRELATIONS_2026-03-23.csv` - Matriz de correlaciones
- `INDICES_TEMPORAL_COVERAGE_2026-03-23.csv` - Cobertura temporal

#### Visualizaciones (11 gráficos PNG)
- `01_boxplots_indices.png` - Distribuciones
- `02_temporal_evolution.png` - Evolución temporal
- `03_correlation_heatmap.png` - Heatmap de correlaciones
- `04_scatterplots_correlations.png` - Scatterplots
- `05-07_ranking_*.png` - Rankings por índice
- `08_temporal_coverage.png` - Cobertura
- `09_density_plots.png` - Densidades
- `10_temporal_key_countries.png` - Series temporales países clave
- `11_summary_statistics.png` - Estadísticas resumen

---

### B. Referencias Metodológicas

- **ESR:** Basado en teoría feminista de reproducción social (Fraser, Bhattacharya)
- **CH:** Deriva de teoría monetaria estructuralista (De Conti, Prates, Andrade)
- **SMC:** Inspirado en economía política comparada (Chang, Wade, Amsden)

---

**Fin del reporte**

---

**Generado por:** Dependency Lab 3.0
**Script:** `consolidate_indices_panel_long.R` + `visualize_indices.R`
**Fecha:** 2026-03-23
**Ubicación:** `/Users/emiliano/Desktop/Dependency_Lab_3.0/reports/`
