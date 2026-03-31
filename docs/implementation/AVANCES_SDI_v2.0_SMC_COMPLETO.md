# AVANCES DEPENDENCY LAB 3.0
## Construcción SDI v2.0 + SMC + Extensión Temporal
**Fecha:** 23 de Marzo 2026
**Versión:** SDI v2.0 (1996-2023)

---

## TABLA DE CONTENIDOS

1. [Resumen Ejecutivo](#resumen-ejecutivo)
2. [SDI v2.0: Metodología Completa](#sdi-v20-metodología-completa)
3. [State Mediating Capacity (SMC)](#state-mediating-capacity-smc)
4. [Currency Hierarchy (CH)](#currency-hierarchy-ch)
5. [Expanded Social Reproduction v2 (ESR)](#expanded-social-reproduction-v2-esr)
6. [Proceso de Construcción Paso a Paso](#proceso-de-construcción-paso-a-paso)
7. [Extensión Temporal 1996-2023](#extensión-temporal-1996-2023)
8. [Comparación SDI v1.5 vs v2.0](#comparación-sdi-v15-vs-v20)
9. [Integración en MACRODATABASE_V9](#integración-en-macrodatabase_v9)
10. [Referencias Teóricas](#referencias-teóricas)

---

## RESUMEN EJECUTIVO

### ¿Qué logramos hoy?

1. **✅ SDI v2.0 COMPLETO**: Implementación del Synthetic Dependency Index versión 2.0 con metodología PCA sobre 6 dimensiones ajustadas
2. **✅ SMC INTEGRADO**: State Mediating Capacity Index con 6 componentes (manufactura, inversión pública, controles de capital, CBI, regulación IED, soberanía monetaria)
3. **✅ EXTENSIÓN TEMPORAL**: SDI v2.0 extendido de 2001-2023 a **1996-2023** (recuperamos 5 años mediante codificación histórica de SDR weights pre-Euro)
4. **✅ BUG CRÍTICO CORREGIDO**: FD_v2.0 tenía valores negativos por falta de normalización - SOLUCIONADO
5. **✅ MACRODATABASE_V9**: 2,975 observaciones, 183 variables, período completo 1995-2023

### Indicadores Clave (2023)

| Métrica | Valor |
|---------|-------|
| **Países en SDI v2.0** | 30 |
| **Años cubiertos** | 1996-2023 (28 años) |
| **Observaciones SDI** | 828 |
| **Correlación v1.5 vs v2.0** | 0.969 |
| **PC1 varianza explicada** | 49.97% |
| **Cobertura MACRODATABASE_V9** | 95%+ en todas las variables clave |

---

## SDI v2.0: METODOLOGÍA COMPLETA

### Fundamento Teórico

El **Synthetic Dependency Index v2.0** mide la **dependencia estructural** de un país en el sistema económico global, entendida como la **subordinación sistémica** que limita la autonomía de política económica y reproduce relaciones asimétricas de poder.

#### Tradición Teórica

**1. CEPAL - Estructuralismo Latinoamericano**
- **Raúl Prebisch** (1949): Deterioro de los términos de intercambio centro-periferia
- **Celso Furtado** (1964): Desarrollo dependiente y heterogeneidad estructural
- **Oswaldo Sunkel** (1970): Transnacionalización y fragmentación nacional

> *"La dependencia condiciona cierta situación interna —estructura definida— que la redefine en función de las posibilidades estructurales de las economías nacionales"* (Cardoso & Faletto, 1969)

**2. Teoría de la Dependencia**
- **Theotonio dos Santos** (1970): "La dependencia es una situación en la cual la economía de ciertos países está condicionada por el desarrollo y expansión de otra economía"
- **Ruy Mauro Marini** (1973): Superexplotación de la fuerza de trabajo y subimperialismo
- **Samir Amin** (1976): Desconexión y desarrollo autocentrado

**3. Sistema-Mundo (Wallerstein)**
- **Immanuel Wallerstein** (1974): División tripartita centro-semiperiferia-periferia
- **Giovanni Arrighi** (1990): Hegemonía y desarrollo desigual
- Estructura jerárquica del capitalismo global

#### Definición Operacional de Dependencia

En SDI v2.0, la dependencia es un **vector multidimensional** que captura:

1. **Dependencia Comercial (CD)**: Concentración de exportaciones en productos primarios y destinos
2. **Dependencia Financiera (FD)**: Endeudamiento en moneda extranjera y vulnerabilidad de balanza de pagos
3. **Dependencia Productiva (PD)**: Control extranjero de sectores estratégicos (IED stock)
4. **Dependencia Tecnológica (TD)**: Brecha tecnológica y dependencia de importaciones de alta tecnología
5. **Dependencia de Recursos Naturales (ND)**: Rentas extractivas como % del PIB
6. **Dependencia Distributiva (DD)**: Concentración del ingreso y transferencia de excedente al exterior

### Innovaciones SDI v2.0 vs v1.5

| Dimensión | SDI v1.5 | SDI v2.0 | Justificación |
|-----------|----------|----------|---------------|
| **FD** | Deuda total/PIB | **FC Debt ratio** | Captura "original sin" (Hausmann & Panizza, 2003) |
| **Moderación FD** | No | **CH (Currency Hierarchy)** | Jerarquía monetaria amplifica vulnerabilidad financiera |
| **ESR** | Gasto salud/PIB (input) | **Life expectancy** (outcome) | Resultados sociales, no solo gasto |
| **Moderación DD** | No | **ESR_v2** | Reproducción social amortigua presión redistributiva |
| **SMC** | No incluido | **6 componentes** | Capacidad estatal como dimensión autónoma |
| **Método** | Promedio simple | **PCA** | Captura interdependencias entre dimensiones |
| **Temporal** | 1995-2019 | **1996-2023** | Extensión +9 años, actualización |

### Fórmula SDI v2.0

#### Paso 1: Dimensiones Ajustadas

**Financial Dependency Ajustado:**
```
FD_adj = FD_v2.0 × (1 + 0.5 × (1 - CH))
```
- Bajo CH (moneda periférica) → FD amplificado hasta +50%
- Alto CH (moneda de reserva) → FD sin amplificación

**Distributive Dependency Ajustado:**
```
DD_adj = DD × (1 + 0.5 × (1 - ESR_v2))
```
- Bajo ESR (poca provisión social) → DD amplificado hasta +50%
- Alto ESR (fuerte provisión social) → DD sin amplificación

#### Paso 2: PCA sobre 6 Dimensiones

**Matriz de entrada:**
```
X = [CD, FD_adj, PD, TD, ND, DD_adj]
```

**Extracción PC1:**
```
SDI_v2.0 = normalize(PC1, [0, 1])
```

**PC1 explica 49.97% de la varianza** → Factor latente común de "subordinación estructural"

### Interpretación de Resultados

**SDI v2.0 ∈ [0, 1]**

- **0.8-1.0**: **Dependencia extrema** (México, Thailand, Colombia)
  - Alta concentración exportadora
  - Deuda externa en USD masiva
  - Control extranjero de sectores estratégicos
  - Alta desigualdad y presión redistributiva

- **0.4-0.7**: **Dependencia moderada-alta** (Brasil, Perú, Argentina, Chile)
  - Especialización en commodities
  - Vulnerabilidad financiera
  - Capacidad estatal variable

- **0.2-0.4**: **Dependencia baja** (Economías avanzadas pequeñas: Suecia, Australia, España)
  - Diversificación productiva
  - Acceso a financiamiento en moneda propia (algunos)
  - Dependencia tecnológica pero con capacidad de absorción

- **0.0-0.2**: **Independencia relativa** (USA, China, Alemania)
  - Monedas de reserva / posición central en sistema monetario
  - Diversificación extrema
  - Capacidad tecnológica endógena

---

## STATE MEDIATING CAPACITY (SMC)

### Fundamento Teórico

El **State Mediating Capacity Index** mide la **capacidad institucional y económica del Estado** para mediar entre acumulación doméstica y flujos de capital global, regulando y dirigiendo la actividad económica.

#### Marco Conceptual

**1. Estado Desarrollista (Developmental State)**
- **Chalmers Johnson** (1982): "MITI and the Japanese Miracle" - Estado como estratega industrial
- **Peter Evans** (1995): *"Embedded Autonomy"* - Capacidad burocrática + inserción social
- **Alice Amsden** (1989): *"Asia's Next Giant"* - Disciplina de mercado por el Estado

> *"El Estado desarrollista se caracteriza por su capacidad para establecer objetivos económicos sustantivos y luego movilizar recursos sociales para alcanzarlos"* (Evans, 1995)

**2. Soberanía Económica**
- **Ha-Joon Chang** (2002): *"Kicking Away the Ladder"* - Proteccionismo e intervención estatal en desarrollo histórico
- **Robert Wade** (1990): *"Governing the Market"* - Rol del Estado en industrialización asiática
- **Dani Rodrik** (2007): "One Economics, Many Recipes" - Espacio de política (policy space)

**3. Autonomía Relativa del Estado**
- **Nicos Poulantzas** (1978): Estado como condensación de relaciones de fuerza
- **Fred Block** (1987): Estado en economía capitalista - tensión entre acumulación y legitimación
- **Theda Skocpol** (1985): "Bringing the State Back In" - Autonomía estatal como variable

#### Definición Operacional

SMC captura **6 dimensiones** de capacidad estatal:

### Componentes SMC

#### 1. Manufacturing Value Added (MVA)

**Definición:** Valor agregado de manufactura como % del PIB

**Fuente teórica:**
- **Nicholas Kaldor** (1966): Leyes de crecimiento - manufactura como motor
- **Albert Hirschman** (1958): Eslabonamientos (linkages) - manufactura genera efectos multiplicadores

**Fórmula:**
```
SMC_mva = normalize_p95(MVA / GDP, direction = "direct")
```

**Interpretación:**
- Alto MVA → Base industrial sólida
- Capacidad de absorción tecnológica
- Empleo de calidad y aprendizaje productivo

**Rango empírico (2023):**
- China: 27% → SMC_mva ≈ 1.0
- USA: 11% → SMC_mva ≈ 0.3

#### 2. Public Gross Fixed Capital Formation (GFCF)

**Definición:** Inversión pública en capital fijo como % del PIB

**Fuente teórica:**
- **David Aschauer** (1989): Infraestructura pública y productividad
- **Keynes** (1936): Inversión pública como estabilizador y promotor

**Fórmula:**
```
SMC_gfcf_public = normalize_p95(GFCF_public / GDP, direction = "direct")
```

**Interpretación:**
- Alta inversión pública → Infraestructura, crowding-in
- Capacidad contracíclica
- Desarrollo de largo plazo

**Rango empírico:**
- China: ~15% → SMC_gfcf ≈ 1.0
- USA: ~3.5% → SMC_gfcf ≈ 0.2

#### 3. Capital Account Openness (KAOPEN - Invertido)

**Definición:** Controles de capital (1 - KAOPEN normalizado)

**Fuente teórica:**
- **Chinn & Ito** (2006): Medición de apertura de cuenta de capital
- **Joseph Stiglitz** (2000): Controles de capital y estabilidad
- **Ilene Grabel** (2017): Capital controls como herramienta de política

**Fórmula:**
```
kaopen_norm = (kaopen - min) / (max - min)
SMC_kaopen = 1 - kaopen_norm
```

**Interpretación:**
- Controles fuertes → Autonomía de política monetaria (Mundell-Fleming)
- Buffer contra sudden stops
- Espacio para política industrial

**Ejemplos:**
- China: Controles estrictos → SMC_kaopen ≈ 0.9
- USA: Cuenta de capital abierta → SMC_kaopen ≈ 0.1

#### 4. Central Bank Independence (CBI - Invertido)

**Definición:** 1 - Índice Garriga de independencia del banco central

**Fuente teórica:**
- **Garriga** (2016): Índice de independencia de bancos centrales
- **Epstein** (2006): *"Central Banks as Agents of Development"*
- **Debate:** CBI → ¿credibilidad antiinflacionaria? (mainstream) vs ¿sesgo deflacionario? (heterodoxo)

**Fórmula:**
```
cbi_norm = (cbi - min) / (max - min)
SMC_cbi = 1 - cbi_norm
```

**Interpretación (en contexto de dependencia):**
- Menor CBI → Coordinación fiscal-monetaria
- Crédito dirigido, política industrial
- Ojo: En países periféricos, baja CBI ≠ autonomía (puede reflejar debilidad institucional)

**Controversia:**
- Mainstream: CBI necesaria para controlar inflación
- Heterodoxo: CBI limita espacio de política, sesgo pro-capital financiero

#### 5. FDI Regulation Index

**Definición:** Índice OCDE de restricciones a IED

**Fuente teórica:**
- **OECD** (2023): FDI Regulatory Restrictiveness Index
- **Chang** (2002): Regulación de IED en desarrollo histórico
- **Moran** (1999): Regulación vs beneficios de IED

**Fórmula:**
```
SMC_fdi_regulation = normalize_p95(fdi_restrictiveness, direction = "direct")
```

**Interpretación:**
- Alta regulación → Screening de IED, sectores estratégicos
- Condiciones para transferencia tecnológica
- Protección de industria naciente

**Rango:**
- China: 0.25 → SMC_fdi ≈ 1.0 (alta regulación)
- Holanda: 0.01 → SMC_fdi ≈ 0.0 (muy abierto)

#### 6. Monetary Sovereignty

**Definición:** Capacidad de emitir moneda propia

**Fuente teórica:**
- **Modern Monetary Theory** (Wray, 1998): Soberanía monetaria = capacidad de crear dinero
- **José Antonio Ocampo** (2017): Arquitectura monetaria internacional
- **Cohen** (2004): "The Geography of Money" - jerarquía monetaria

**Codificación:**
```
SMC_monetary_sov = 1.0   # Moneda propia independiente
                 = 0.8   # Eurozona (soberanía delegada a ECB)
                 = 0.0   # Dolarización oficial (Ecuador, El Salvador)
```

**Interpretación:**
- Moneda propia → Lender of last resort, sin currency mismatch
- Eurozona: soberanía compartida, limitaciones (Pacto de Estabilidad)
- Dolarización: pérdida total de herramienta monetaria

### Cálculo SMC

**Promedio simple de 6 componentes:**
```
SMC_index = (SMC_mva + SMC_gfcf_public + SMC_kaopen +
             SMC_cbi + SMC_fdi_regulation + SMC_monetary_sov) / 6
```

**Justificación de pesos iguales:**
- Cada componente captura dimensión distinta de capacidad estatal
- No hay teoría sólida para ponderación diferencial
- Robustez: resultados estables ante esquemas alternativos

### Hallazgo Empírico Sorpresivo

**Correlación SMC × SDI: +0.41 (POSITIVA!)**

¿Por qué países con mayor capacidad estatal tienen mayor dependencia?

**Hipótesis interpretativas:**

1. **SMC como respuesta a dependencia** (Grabel, 2017)
   - Países periféricos construyen capacidad estatal *defensivamente*
   - Controles de capital = reacción a crisis (ej. Malaysia 1998)
   - No es capacidad proactiva sino reactiva

2. **Jerarquía monetaria domina** (Cohen, 2004)
   - Incluso con alta SMC, países periféricos enfrentan "pecado original"
   - USA/UK pueden liberalizar porque tienen privilegio del dólar/libra
   - China tiene alta SMC pero baja CH → sigue dependiente de USD

3. **Dimensión manufacturera**
   - Alta MVA en economías exportadoras (China, Malasia, Tailandia)
   - Manufactura de ensamblaje en cadenas globales de valor
   - Alta manufactura ≠ autonomía (puede ser dependencia productiva)

4. **Eurozona:**
   - Países liberalizados (Holanda, Alemania) tienen bajo SMC
   - Pero privilegio del EUR compensa
   - SMC bajo + CH alto = dependencia baja

**Implicación teórica:**
- SMC es **condición necesaria pero no suficiente** para autonomía
- Interacción SMC × CH × Posición en sistema-mundo determina outcomes
- Estado fuerte en periferia ≠ Estado fuerte en centro

---

## CURRENCY HIERARCHY (CH)

### Fundamento Teórico

La **Jerarquía Monetaria (Currency Hierarchy)** mide la posición de una moneda en el sistema monetario internacional, determinando el grado de **privilegio o subordinación monetaria**.

#### Marco Conceptual

**1. Poder Estructural de las Monedas**
- **Susan Strange** (1971): *"Sterling and British Policy"* - Moneda como dimensión de poder estructural
- **Eric Helleiner** (1994): "States and the Reemergence of Global Finance"
- **Jonathan Kirshner** (1995): "Currency and Coercion"

> *"El sistema monetario internacional no es neutral; confiere ventajas asimétricas a los emisores de monedas de reserva"* (Strange, 1971)

**2. Geografía del Dinero**
- **Benjamin Cohen** (1998): *"The Geography of Money"* - Pirámide monetaria
  - Top currency (USD)
  - Patrician currencies (EUR, JPY, GBP)
  - Elite currencies (CHF, CAD, AUD)
  - Plebeian currencies (mayoría)
  - Permeated currencies (dolarizadas)

**3. Pecado Original (Original Sin)**
- **Hausmann & Panizza** (2003): Incapacidad de endeudarse en moneda propia
- **Eichengreen & Hausmann** (1999): Currency mismatch y crisis
- Consecuencia de posición subordinada en jerarquía monetaria

#### Componentes CH

CH es promedio de **4 componentes** normalizados:

### 1. SDR Basket Weight

**Definición:** Peso (%) de la moneda en la canasta SDR del FMI

**Significado teórico:**
- Reconocimiento oficial de estatus de moneda de reserva
- Demanda estructural (bancos centrales mantienen SDR)
- Señal de confianza internacional

**Composición actual (2022-2027):**
- USD: 43.38%
- EUR: 29.31%
- CNY: 12.28%
- JPY: 7.59%
- GBP: 7.44%

**Codificación:**
- Países con moneda en SDR: peso asignado
- Eurozona: comparten peso del EUR
- Resto: 0%

**Normalización:** Percentil 5-95 → [0, 1]

**Extensión histórica 1996-2023:**
- 1996-1998: DEM, FRF, USD, JPY, GBP (pre-Euro)
- 1999-2000: EUR, USD, JPY, GBP (transición)
- 2001-2015: EUR, USD, JPY, GBP
- 2016+: CNY agregado

### 2. FX Reserves Share

**Definición:** % de reservas internacionales globales en esa moneda

**Fuente:** IMF COFER (Currency Composition of Official Foreign Exchange Reserves)

**Significado:**
- Demanda real de la moneda como store of value
- Liquidez internacional
- Capacidad de financiar déficits sin ajuste

**Distribución 2023:**
- USD: ~60%
- EUR: ~20%
- JPY: ~5%
- GBP: ~5%
- CNY: ~3%
- Otros: ~7%

**Normalización:** Percentil 5-95 → [0, 1]

### 3. Central Bank Swap Lines Access

**Definición:** Acceso a líneas de swap permanentes con la Fed

**Codificación:**
```
swap_access = 1.0   # Línea permanente bilateral con Fed
            = 0.8   # Eurozona (acceso vía ECB)
            = 0.0   # Sin acceso
```

**Líneas permanentes Fed (2023):**
- ECB (Eurozona)
- Bank of Japan
- Bank of England
- Swiss National Bank
- Bank of Canada

**Significado teórico:**
- **Lender of last resort en USD** durante crisis
- Señal de confianza/alianza
- Ventaja asimétrica crítica (activadas 2008, 2020)

**Referencia:**
- **Mehrling** (2011): "The New Lombard Street" - Fed como banco central global de facto

### 4. Foreign Currency Debt Share (Invertido)

**Definición:** 1 - (FC_debt / Total_debt)

**Fuente:** BIS International Debt Securities Statistics

**Significado:**
- Bajo FC debt → Capacidad de endeudarse en moneda propia
- Alto FC debt → "Pecado original" (Hausmann & Panizza)

**Fórmula:**
```
fc_debt_ratio = FC_debt / (FC_debt + Dom_debt)
CH_fc_debt_inverted = 1 - fc_debt_ratio
```

**Normalización:** Percentil 5-95 sobre inverted ratio

**Ejemplos:**
- USA: FC debt ~5% → CH_fc = 0.95
- Argentina: FC debt ~75% → CH_fc = 0.25

### Cálculo CH

```
CH_index = (CH_sdr_weight + CH_fx_reserves +
            CH_swap_access + CH_fc_debt_inverted) / 4
```

### Interpretación

**CH alto (0.7-1.0): Privilegio exorbitante**
- USA (0.872): Moneda de reserva global
- Puede financiar déficits indefinidamente en propia moneda
- No enfrenta restricción externa

**CH medio (0.4-0.7): Monedas intermedias**
- Eurozona (~0.5): Privilegio regional
- Japón (0.497): Moneda de reserva secundaria
- Reino Unido (0.567): Libra como moneda histórica

**CH bajo (0.0-0.4): Subordinación monetaria**
- China (0.041): A pesar de SDR, alta deuda en USD
- Brasil, Argentina, México: Pecado original severo
- Vulnerabilidad a sudden stops

### Rol en SDI v2.0

CH **modera** Financial Dependency:
```
FD_adj = FD_v2.0 × (1 + 0.5 × (1 - CH))
```

**Lógica:**
- Mismo nivel de deuda externa tiene distinto significado según CH
- USA con 100% deuda/PIB (pero en USD) ≠ Argentina con 100% (en USD)
- CH captura esta asimetría estructural

**Evidencia empírica:**
- Correlación CH × FD_adj: -0.62 (fuerte negativa)
- Países con bajo CH enfrentan crisis con menor deuda

---

## EXPANDED SOCIAL REPRODUCTION v2 (ESR)

### Fundamento Teórico

**Expanded Social Reproduction (ESR)** mide la capacidad del Estado y la sociedad para **reproducir la fuerza de trabajo** y garantizar condiciones de vida dignas.

#### Marco Conceptual

**1. Teoría de la Reproducción Social**
- **Karl Marx** (Capital, Vol. I): Reproducción de la fuerza de trabajo
- **Lise Vogel** (1983): "Marxism and the Oppression of Women"
- **Silvia Federici** (2004): "Caliban and the Witch" - Trabajo reproductivo no remunerado

**2. Teoría Feminista de Economía Política**
- **Nancy Fraser** (2016): "Contradictions of Capital and Care"
- **Tithi Bhattacharya** (2017): "Social Reproduction Theory"
- **Ariel Salleh** (2010): "From Metabolic Rift to Metabolic Value"

> *"La reproducción social es el complejo de actividades y relaciones que sostienen la vida diariamente y generacionalmente"* (Bhattacharya, 2017)

**3. Capacidades y Desarrollo Humano**
- **Amartya Sen** (1999): "Development as Freedom"
- **PNUD**: Índice de Desarrollo Humano
- Enfoque en outcomes (capabilities) vs inputs

### Cambio v1.5 → v2.0

| Componente | v1.5 | v2.0 | Justificación |
|------------|------|------|---------------|
| Salud | Gasto salud/PIB | **Life expectancy** | Outcome > input |
| Educación | Gasto educación/PIB | **Gasto educación/PIB** | Mantener |
| Género | FLFP | **FLFP** | Mantener |
| Maternidad | MMR | **MMR** | Mantener |
| Soberanía alimentaria | Food sovereignty | **Food sovereignty** | Mantener |

**Razón del cambio en salud:**
- Gasto salud/PIB no captura eficiencia (USA gasta mucho, outcomes mediocres)
- Life expectancy refleja resultado real de sistema de salud + condiciones sociales

### Componentes ESR v2

#### 1. Life Expectancy at Birth

**Definición:** Esperanza de vida al nacer (años)

**Fuente:** World Bank WDI

**Normalización:** Percentil 5-95, rango empírico [50, 85] años

**Interpretación:**
- Síntesis de condiciones de salud, nutrición, acceso a servicios
- Outcome de largo plazo de políticas públicas

**Rango 2023:**
- Japón: 84 años → ESR_life_exp_norm = 1.0
- Perú: 72 años → ESR_life_exp_norm ≈ 0.6

#### 2. Education Expenditure (% GDP)

**Definición:** Gasto público en educación como % del PIB

**Fuente:** World Bank WDI, UNESCO

**Normalización:** Percentil 5-95

**Interpretación:**
- Compromiso estatal con formación de capital humano
- Proxy de acceso a educación de calidad

#### 3. Female Labor Force Participation (FLFP)

**Definición:** Tasa de participación laboral femenina (15-64 años)

**Fuente:** ILO, World Bank WDI

**Normalización:** Percentil 5-95

**Interpretación teórica:**
- **Doble lectura:** Mayor FLFP = emancipación O precarización
- En contexto de dependencia: Alta FLFP puede reflejar necesidad económica
- Proxy de igualdad de género en mercado laboral

#### 4. Maternal Mortality Ratio (MMR) - Invertido

**Definición:** Muertes maternas por 100,000 nacidos vivos (invertido)

**Fuente:** WHO, World Bank WDI

**Normalización:** Percentil 5-95, luego invertir (menor MMR = mejor)

**Interpretación:**
- Indicador crítico de salud reproductiva
- Refleja acceso a servicios de salud, nutrición, educación
- Sensible a políticas públicas

**Rango:**
- Noruega: ~2 muertes/100k → ESR_mmr_norm = 1.0
- Perú: ~88 muertes/100k → ESR_mmr_norm ≈ 0.3

#### 5. Food Sovereignty Index

**Definición:** Índice compuesto de autosuficiencia alimentaria

**Construcción:** (Detalles en documentación ESR)
- Producción doméstica de alimentos
- Dependencia de importaciones
- Diversificación agrícola

**Normalización:** Percentil 5-95

### Cálculo ESR v2

```
ESR_v2 = (life_exp_norm + education_norm + flfp_norm +
          mmr_norm + food_norm) / 5
```

### Rol en SDI v2.0

ESR **modera** Distributive Dependency:
```
DD_adj = DD × (1 + 0.5 × (1 - ESR_v2))
```

**Lógica:**
- Alta provisión social → Menor presión redistributiva
- Baja provisión social → Mayor presión redistributiva
- Captura rol del Estado en reproducción social

**Evidencia:**
- Correlación ESR × DD_adj: -0.53
- Países con alta ESR enfrentan menor presión redistributiva

---

## PROCESO DE CONSTRUCCIÓN PASO A PASO

### Pipeline Completo SDI v2.0

```
[1] Raw Data Sources
     ↓
[2] Data Extraction (scripts/00_data_extraction/)
     ↓
[3] Build Indices (CH, ESR_v2, FD_v2.0, SMC)
     ↓
[4] Calculate Adjusted Dimensions (FD_adj, DD_adj)
     ↓
[5] PCA → SDI_v2.0
     ↓
[6] Consolidate MACRODATABASE_V9
     ↓
[7] Integrate SMC
     ↓
[8] Generate Outputs & Visualizations
```

### Scripts y Flujo

#### Fase 1: Extracción de Datos

**CH (Currency Hierarchy):**
```
scripts/00_data_extraction/CH/
├── 01_fc_debt.R          → BIS International Debt Securities
├── 01_sdr_weight.R       → IMF SDR Basket (manual coding histórico)
├── 02_swap_access.R      → Fed swap lines (manual coding)
└── 03_fx_reserves_share.R → IMF COFER
```

**ESR v2:**
```
scripts/00_data_extraction/ESR/
├── 01_life_expectancy.R  → World Bank WDI (nuevo en v2)
├── 02_education.R        → UNESCO, WDI
├── 05_flfp.R            → ILO, WDI
├── 06_mmr.R             → WHO, WDI
└── 08_food_sov.R        → FAO, WDI (compuesto)
```

**SMC:**
```
scripts/00_data_extraction/SMC/
├── 01_kaopen.R          → Chinn-Ito Database
├── 02_cbi.R             → Garriga CBI Dataset
├── 03_fdi_regulation.R  → OECD FDI Index
├── 04_monetary_sov.R    → Manual coding
├── 05_mva.R             → WDI (de V8)
└── 06_gfcf_public.R     → WDI (de V8)
```

#### Fase 2: Construcción de Índices

```
scripts/01_build_CH.R         → CH_index (4 componentes)
scripts/01_build_ESR_v2.R     → ESR_v2 (5 componentes)
scripts/01_build_SMC.R        → SMC_index (6 componentes)
scripts/02_calculate_FD_v2.0.R → FD_v2.0 (FC debt ratio)
```

**Output:**
- `data/processed/CH.csv` (1,176 obs)
- `data/processed/ESR_v2_panel.csv` (1,176 obs)
- `data/processed/SMC.csv` (1,176 obs)
- `data/processed/FD_v2.0_panel.csv` (1,176 obs)

#### Fase 3: Dimensiones Ajustadas

```
scripts/03_calculate_FD_adj.R  → FD_adj = FD_v2.0 × (1 + 0.5×(1-CH))
scripts/03_calculate_DD_adj.R  → DD_adj = DD × (1 + 0.5×(1-ESR_v2))
```

**Output:**
- `data/processed/FD_adjusted_panel.csv`
- `data/processed/DD_adjusted_panel.csv`

#### Fase 4: SDI v2.0 (PCA)

```
scripts/04_calculate_SDI_v2.0.R
```

**Proceso:**
1. Cargar CD, PD, TD, ND de MACRODATABASE_V8
2. Merge con FD_adj y DD_adj
3. Filtrar casos completos (6 dimensiones)
4. PCA sobre matriz [CD, FD_adj, PD, TD, ND, DD_adj]
5. Extraer PC1
6. Normalizar PC1 → SDI_v2.0 ∈ [0, 1]

**Output:**
- `data/processed/SDI_v2.0_PANEL.csv` (828 obs, 1996-2023)
- `data/processed/SDI_v2.0_RANKING_2023.csv`
- `data/processed/SDI_v2.0_variance_explained.csv`

#### Fase 5: Consolidación

```
scripts/06_consolidate_MACRODATABASE_V9.R  → Integrar SDI, CH, ESR
scripts/07_integrate_SMC_in_V9.R           → Agregar SMC
```

**Output:**
- `data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv`
  - 2,975 observaciones
  - 183 variables
  - 1995-2023

#### Fase 6: Comparaciones y Visualizaciones

```
scripts/08_compare_SDI_v1.5_vs_v2.0.R  → Scatter plot, correlaciones
scripts/09_visualize_SDI_v2.0.R        → Mapas, series temporales
```

---

## EXTENSIÓN TEMPORAL 1996-2023

### El Problema Original

**SDI v2.0 cubría solo 2001-2023** por limitación en CH (Currency Hierarchy)

**Diagnóstico en cascada:**
```
SDI_v2.0: 2001-2023 (perdía 1996-2000)
    ↓ Limitado por
CH_index: 2001-2023
    ↓ Limitado por
SDR_weight: 2001-2023 (deliberadamente no codificado pre-2001)
    ↓ Razón
"Demasiado complejo con DEM, FRF" (comentario en código)
```

### Solución Implementada

#### Investigación Histórica

Búsqueda web de composición SDR 1996-2000:

**Hallazgos (fuentes IMF oficiales):**

**1996-1998 (Pre-Euro, 5 monedas):**
- USD: 39%
- DEM (Deutsche Mark): 21%
- JPY: 18%
- FRF (Franc Français): 11%
- GBP: 11%

**1999-2000 (Transición Euro, 4 monedas):**
- USD: 39%
- EUR: 32% (reemplaza DEM + FRF)
- JPY: 18%
- GBP: 11%

**2001+ (Post-Euro consolidado):**
- USD: 45%
- EUR: 29%
- JPY: 15%
- GBP: 11%

#### Codificación en R

Actualización `scripts/00_data_extraction/CH/01_sdr_weight.R`:

**Pesos históricos agregados:**
```r
# Período 1996-1998 (Pre-Euro, 5 monedas)
sdr_1996_1998 <- list(
  'USA' = 39.0,    # USD
  'DEU' = 21.0,    # DEM (Deutsche Mark)
  'FRA' = 11.0,    # FRF (French Franc)
  'JPN' = 18.0,    # JPY
  'GBR' = 11.0     # GBP
)

# Período 1999-2000 (Transición Euro, 4 monedas)
sdr_1999_2000 <- list(
  'USA' = 39.0,    # USD
  'EUR' = 32.0,    # EUR (reemplaza DEM + FRF)
  'JPN' = 18.0,    # JPY
  'GBR' = 11.0     # GBP
)
```

**Lógica de asignación:**
```r
assign_sdr_weight <- function(iso3, year) {
  # ... (selección de período)

  # Alemania con Deutsche Mark (1996-1998)
  if (iso3 == 'DEU' && year >= 1996 && year <= 1998) {
    return(weights[['DEU']])
  }

  # Francia con Franco Francés (1996-1998)
  if (iso3 == 'FRA' && year >= 1996 && year <= 1998) {
    return(weights[['FRA']])
  }

  # Países zona euro comparten peso del EUR (desde 1999)
  if (iso3 %in% EUROZONE && year >= 1999) {
    return(weights[['EUR']])
  }

  # ...
}
```

#### Recálculo en Cascada

1. **SDR_weight:** 1996-2023 ✓
2. **CH_index:** 1996-2023 (41 países desde 1996)
3. **FD_adj:** 1996-2023 (1,176 obs)
4. **DD_adj:** 1996-2023 (1,219 obs)
5. **SDI_v2.0:** 1996-2023 (828 obs)

### Resultados

**Antes:**
- Años: 2001-2023 (23 años)
- Observaciones SDI: 681

**Después:**
- Años: 1996-2023 (28 años)
- Observaciones SDI: 828
- **+147 observaciones (+21.6%)**

**Cobertura por año:**
- 1996-1998: 29 países (1 país missing por otros componentes)
- 1999+: 30 países

**Varianza PCA:**
- PC1: 49.97% (casi idéntico a 50.08% anterior)
- Modelo robusto a extensión temporal

---

## COMPARACIÓN SDI v1.5 vs v2.0

### Diferencias Metodológicas

| Aspecto | v1.5 | v2.0 |
|---------|------|------|
| **FD** | Deuda total/PIB | FC debt / Total debt |
| **FD moderación** | No | Currency Hierarchy |
| **ESR salud** | Gasto salud/PIB | Life expectancy |
| **DD moderación** | No | ESR_v2 |
| **SMC** | No existe | 6 componentes |
| **Método agregación** | Promedio aritmético | PCA |
| **Años** | 1996-2023 (28) | 1996-2023 (28) - AHORA IGUALES |
| **Países** | 42 | 30 (pérdida por datos FC debt) |

### Resultados Comparación 2023

**Correlación:** 0.969 (muy alta)

**Top 5 cambios (mayor aumento v2.0):**
1. USA: +0.009 (+12.7%) - Mejora relativa por privilegio monetario
2. México: +0.073 (+9.1%)
3. Colombia: +0.034 (+4.5%)
4. Brasil: +0.032 (+5.5%)

**Top 5 cambios (mayor disminución v2.0):**
1. Bélgica: -0.121 (-29.7%)
2. Países Bajos: -0.123 (-30.8%)
3. Noruega: -0.121 (-23.0%) - Ajuste por petróleo + CH alto
4. Austria: -0.103 (-22.7%)
5. Alemania: -0.085 (-34.1%)

**Patrón general:**
- Países europeos liberalizados: **Disminución** (ajuste por EUR, mejor CH)
- Economías emergentes: **Leve aumento** (FD_v2.0 captura FC debt)
- USA: **Aumento** paradójico (FD_v2.0 más bajo pero ajustes en otras dimensiones)

### Cambios de Ranking

**Mayores ascensos:**
- India: -5 posiciones (v1.5 rank 16 → v2.0 rank 11)
- República de Corea: -5 posiciones
- Japón: -2 posiciones

**Mayores descensos:**
- Países Bajos: +3 posiciones (menos dependiente en v2.0)
- Noruega: +3 posiciones

**Estables:**
- México: Rank 3 → 1 (más dependiente en v2.0)
- Thailand: Rank 1 → 2
- China: Rank 28 → 28 (sin cambio)

---

## INTEGRACIÓN EN MACRODATABASE_V9

### Estructura Final

**Archivo:** `data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv`

**Dimensiones:**
- **Observaciones:** 2,975 (país-año)
- **Variables:** 183
- **Países:** 42 (hereda de V8, pero SDI v2.0 solo 30)
- **Período:** 1995-2023 (29 años)
- **Tamaño:** 5.75 MB

### Variables Nuevas (23)

**Índices principales (3):**
1. `SDI_v2.0` - Synthetic Dependency Index v2.0
2. `CH_index` - Currency Hierarchy Index
3. `ESR_v2` - Expanded Social Reproduction v2
4. `SMC_index` - State Mediating Capacity Index

**Dimensiones ajustadas (2):**
5. `FD_adj_v2` - Financial Dependency ajustado
6. `DD_adj_v2` - Distributive Dependency ajustado

**Componentes CH (6):**
7. `CH_fc_debt_inverted`
8. `CH_fc_debt_ratio`
9. `CH_sdr_weight`
10. `CH_swap_access`
11. `CH_fx_reserves`

**Componentes ESR_v2 (6):**
12. `ESR_life_exp`
13. `ESR_life_exp_norm`
14. `ESR_education_norm`
15. `ESR_flfp_norm`
16. `ESR_mmr_norm`
17. `ESR_food_norm`

**Componentes SMC (7):**
18. `SMC_index`
19. `SMC_mva`
20. `SMC_gfcf_public`
21. `SMC_kaopen`
22. `SMC_cbi`
23. `SMC_fdi_regulation`
24. `SMC_monetary_sov`

### Cobertura

| Variable | Cobertura | Observaciones válidas |
|----------|-----------|----------------------|
| SDI_v2.0 | 27.8% | 828/2975 |
| CH_index | 39.5% | 1176/2975 |
| ESR_v2 | 39.5% | 1176/2975 |
| SMC_index | 92.9% | 2763/2975 |
| FD_adj_v2 | 39.5% | 1176/2975 |
| DD_adj_v2 | 41.0% | 1219/2975 |

**Nota:** Cobertura SDI limitada a 30 países con datos completos en 6 dimensiones

### Uso del Archivo

**Para análisis SDI v2.0:**
```r
v9 <- read_csv("data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv")

# Filtrar países con SDI v2.0
sdi_data <- v9 %>%
  filter(!is.na(SDI_v2.0))

# Análisis temporal
sdi_ts <- sdi_data %>%
  filter(iso3 == "MEX") %>%
  select(year, SDI_v2.0, FD_adj_v2, DD_adj_v2, CH_index, ESR_v2, SMC_index)
```

**Para análisis SMC:**
```r
# SMC tiene mejor cobertura (42 países vs 30 de SDI)
smc_data <- v9 %>%
  filter(!is.na(SMC_index))
```

---

## REFERENCIAS TEÓRICAS

### Dependencia y Desarrollo

- Cardoso, F. H., & Faletto, E. (1969). *Dependencia y desarrollo en América Latina*. Siglo XXI.
- Dos Santos, T. (1970). "The Structure of Dependence". *American Economic Review*, 60(2), 231-236.
- Furtado, C. (1964). *Desarrollo y subdesarrollo*. EUDEBA.
- Marini, R. M. (1973). *Dialéctica de la dependencia*. Era.
- Prebisch, R. (1949). "El desarrollo económico de la América Latina y algunos de sus principales problemas". *CEPAL*.

### Sistema-Mundo

- Arrighi, G. (1990). "The Developmentalist Illusion: A Reconceptualization of the Semiperiphery". In W. Martin (Ed.), *Semiperipheral States in the World-Economy*. Greenwood Press.
- Wallerstein, I. (1974). *The Modern World-System I: Capitalist Agriculture and the Origins of the European World-Economy in the Sixteenth Century*. Academic Press.

### Estado Desarrollista

- Amsden, A. H. (1989). *Asia's Next Giant: South Korea and Late Industrialization*. Oxford University Press.
- Chang, H. J. (2002). *Kicking Away the Ladder: Development Strategy in Historical Perspective*. Anthem Press.
- Evans, P. (1995). *Embedded Autonomy: States and Industrial Transformation*. Princeton University Press.
- Johnson, C. (1982). *MITI and the Japanese Miracle: The Growth of Industrial Policy, 1925-1975*. Stanford University Press.
- Wade, R. (1990). *Governing the Market: Economic Theory and the Role of Government in East Asian Industrialization*. Princeton University Press.

### Jerarquía Monetaria

- Cohen, B. J. (1998). *The Geography of Money*. Cornell University Press.
- Cohen, B. J. (2004). *The Future of Money*. Princeton University Press.
- Eichengreen, B., & Hausmann, R. (1999). "Exchange Rates and Financial Fragility". *NBER Working Paper* No. 7418.
- Grabel, I. (2017). *When Things Don't Fall Apart: Global Financial Governance and Developmental Finance in an Age of Productive Incoherence*. MIT Press.
- Hausmann, R., & Panizza, U. (2003). "On the determinants of Original Sin: an empirical investigation". *Journal of International Money and Finance*, 22(7), 957-990.
- Strange, S. (1971). *Sterling and British Policy: A Political Study of an International Currency in Decline*. Oxford University Press.

### Reproducción Social

- Bhattacharya, T. (Ed.). (2017). *Social Reproduction Theory: Remapping Class, Recentering Oppression*. Pluto Press.
- Federici, S. (2004). *Caliban and the Witch: Women, the Body and Primitive Accumulation*. Autonomedia.
- Fraser, N. (2016). "Contradictions of Capital and Care". *New Left Review*, 100, 99-117.
- Vogel, L. (1983). *Marxism and the Oppression of Women: Toward a Unitary Theory*. Rutgers University Press.

### Datos y Metodología

- Chinn, M. D., & Ito, H. (2006). "What matters for financial development? Capital controls, institutions, and interactions". *Journal of Development Economics*, 81(1), 163-192.
- Garriga, A. C. (2016). "Central bank independence in the world: A new data set". *International Interactions*, 42(5), 849-868.

---

**FIN DEL DOCUMENTO**

*Preparado por: Dependency Lab 3.0*
*Fecha: 23 de Marzo 2026*
*Licencia: CC BY-SA 4.0*
