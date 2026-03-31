# BARAN RATIO - METODOLOGÍA COMPLETA
## Razón de Baran: Indicador de Utilización del Excedente

**Fecha:** 30 de Marzo, 2026
**Autor:** Dr. Emiliano López - CONICET-UNLP
**Marco teórico:** Economía Política Marxista
**Script:** `scripts/SDI-Lopez-2025/00_data_preparation/05_baran_ratio.R`

---

## 📋 Resumen Ejecutivo

El **Baran Ratio** es un indicador derivado de la Economía Política Marxista que mide **qué proporción del excedente económico se destina a la acumulación de capital fijo** (inversión productiva).

**Nombre:** En honor a **Paul A. Baran** (1910-1964), economista marxista autor de *The Political Economy of Growth* (1957), donde desarrolló el concepto de "excedente económico" (*economic surplus*).

---

## 🎯 Definición

### Fórmula

```
Baran Ratio = GFK / SURPLUS

Donde:
- GFK = Gross Fixed Capital Formation (Formación Bruta de Capital Fijo)
- SURPLUS = VA - W (Excedente = Valor Agregado - Salarios)
```

### Componentes

#### 1. SURPLUS (Excedente)

**Definición marxista:**
```
SURPLUS = VA - W
```

**Variables:**
- `VA` (VALU): Valor Agregado total de la economía
- `W`: Masa salarial total (compensación a trabajadores)

**Interpretación:** Representa la porción del valor creado que NO va a los trabajadores, es decir, el **excedente apropiado por el capital** (ganancias, rentas, intereses, plusvalía).

#### 2. GFK (Gross Fixed Capital Formation)

**Definición:** Inversión en activos fijos tangibles

**Incluye:**
- Maquinaria y equipo
- Construcciones (plantas, fábricas, edificios)
- Infraestructura productiva
- Software y activos intangibles (desde SCN 2008)

**Excluye:**
- Inventarios (cambio en existencias)
- Activos financieros
- Tierra (compra/venta de terrenos)

---

## 📊 Interpretación del Ratio

### Rango de Valores

| Rango | Interpretación | Implicación |
|-------|----------------|-------------|
| **0.0 - 0.3** | Baja utilización productiva del excedente | Excedente se destina a consumo de lujo, servicios, fuga de capitales |
| **0.3 - 0.5** | Utilización moderada | Equilibrio entre acumulación y otras formas de uso del excedente |
| **0.5 - 0.8** | Alta tasa de acumulación | Economías en fase de industrialización rápida |
| **0.8 - 1.0** | Acumulación intensiva | Típico de economías desarrollistas (ej: China) |
| **> 1.0** | **Problemático** | Indica: (a) Surplus negativo, o (b) Inversión financiada con deuda externa |

### Casos Límite

**Baran = 0:**
- Todo el excedente va a consumo/renta, nada a inversión productiva
- Economías rentistas o estancadas

**Baran = 1:**
- Todo el excedente se reinvierte en capital fijo
- Máxima tasa de acumulación (modelo soviético o chino)

**Baran > 1:**
- **Casos problemáticos que requieren revisión:**
  1. Surplus negativo (salarios > VA) → Subsidios o errores de medición
  2. Inversión financiada externamente (deuda, IED) → No proviene del excedente interno
  3. Errores en datos de VA o W

---

## 🔬 Marco Teórico: Economía Política Marxista

### Origen: Paul A. Baran (1957)

Baran definió el **excedente económico** como:

> "La diferencia entre lo que una sociedad produce y los costos de producirlo"

**Dos conceptos clave:**

1. **Excedente Actual:** Lo que efectivamente se genera (VA - W)
2. **Excedente Potencial:** Lo que podría generarse con pleno empleo de recursos

### Relación con Categorías Marxistas

#### Excedente vs Plusvalía

```
Plusvalía (s) = Valor creado por trabajadores - Salarios
SURPLUS = VA - W  ≈  Plusvalía + Depreciación + Impuestos indirectos
```

**Diferencia:** SURPLUS en Cuentas Nacionales incluye depreciación e impuestos, mientras que plusvalía marxista es más restrictiva.

#### Tasa de Plusvalía vs Baran Ratio

**Tasa de plusvalía (s'):**
```
s' = SURPLUS / W  (Excedente / Salarios)
```

**Baran Ratio:**
```
B = GFK / SURPLUS  (Inversión / Excedente)
```

**Relación:**
- `s'` mide **generación** de excedente (explotación)
- `B` mide **uso** del excedente (acumulación vs otras formas)

---

## 📈 Indicadores Complementarios

### 1. Surplus Rate (Tasa de Excedente)

```
Surplus Rate = SURPLUS / VA
```

**Interpretación:** Qué % del valor agregado constituye excedente (vs salarios)

**Rango típico:** 30-60%

### 2. Wage Share (Participación Salarial)

```
Wage Share = W / VA  =  1 - Surplus Rate
```

**Interpretación:** Participación de los salarios en el valor agregado

**Tendencia global:** Declive desde los 1980s (Piketty, 2014)

### 3. Investment Intensity (Intensidad de Inversión)

```
Investment Intensity = GFK / Y
```

**Interpretación:** Inversión como % del PIB

**Rango típico:**
- Desarrollados: 18-25%
- En desarrollo (alto crecimiento): 30-45%
- Estancados: < 15%

### 4. Triángulo Marxiano

**Relaciones clave:**
```
(1) Wage Share ↑  →  Surplus Rate ↓
(2) Surplus Rate ↑  →  Mayor excedente disponible para inversión
(3) Baran Ratio ↑  →  Mayor % del excedente va a acumulación
```

---

## 🌍 Resultados por Categoría SDI

### Categorización

Se cruza Baran Ratio con **categorías SDI**:

| SDI Range | Categoría |
|-----------|-----------|
| 0.00-0.20 | Hegemonic Centers |
| 0.20-0.40 | Semi-hegemonic Powers |
| 0.40-0.60 | Semi-peripheral Economies |
| 0.60-0.80 | Peripheral Economies |
| 0.80-1.00 | Hyper-peripheral Economies |

### Patrones Esperados

**Hipótesis teórica:**

1. **Centros Hegemónicos** (bajo SDI):
   - Menor Baran Ratio (0.3-0.5)
   - Excedente va a servicios, consumo de lujo, renta financiera
   - Economías "post-industriales"

2. **Semiperiferias** (SDI medio):
   - Mayor Baran Ratio (0.5-0.7)
   - Economías industrializantes (China, Korea histórico)
   - Alta inversión en manufactura

3. **Periferias** (alto SDI):
   - Baran Ratio variable
   - Dependiente de:
     - Extracción de recursos (bajo B)
     - Maquila/ensamblaje (B moderado)
     - Fuga de capitales (bajo B)

---

## 💻 Implementación Computacional

### Script Principal

**Ubicación:** `scripts/SDI-Lopez-2025/00_data_preparation/05_baran_ratio.R`

### Variables Requeridas

```R
# De MACRODATABASE
- Y: PIB (GDP)
- W: Masa salarial (Compensation of employees)
- WS: Wage Share (W/VA como proporción)
- GFK: Formación bruta de capital fijo
- VALU: Valor agregado (millones, requiere escalado)
```

### Procedimiento de Cálculo

#### Paso 1: Escalar Valor Agregado
```R
# VALU está en millones, W y GFK en unidades de Y
VALU_scaled = VALU * 1e6
```

#### Paso 2: Calcular Surplus
```R
SURPLUS = VALU_scaled - W
```

**Validación:**
```R
stopifnot(SURPLUS > 0)  # Surplus debe ser positivo
```

#### Paso 3: Calcular Baran Ratio
```R
BARAN_RATIO = GFK / SURPLUS
```

**Filtro de validez:**
```R
# Mantener solo ratios "razonables"
baran_valid = BARAN_RATIO >= 0 & BARAN_RATIO <= 1.5
```

#### Paso 4: Indicadores Complementarios
```R
WAGE_SHARE = WS  # Ya calculado en MACRODATABASE
SURPLUS_RATE = SURPLUS / VALU_scaled
INVESTMENT_INTENSITY = GFK / Y
```

---

## 🔍 Validación y Casos Problemáticos

### Criterios de Validez

**Casos válidos:**
```R
surplus_positive = SURPLUS > 0
baran_valid = BARAN_RATIO >= 0 & BARAN_RATIO <= 1.5
```

**Casos problemáticos (requieren investigación):**
```R
baran_problematic = BARAN_RATIO > 1.0
```

### Causas de Baran > 1.0

1. **Surplus negativo:**
   - Salarios > Valor Agregado
   - Típico en años de crisis severa
   - Subsidios masivos del Estado

2. **Inversión financiada externamente:**
   - GFK proviene de deuda externa o IED
   - No sale del excedente doméstico
   - Común en economías dependientes

3. **Errores de medición:**
   - VA subestimado (economía informal)
   - W sobrestimado (incluye bonos, stock options)
   - GFK sobrestimado (incluye compras de activos usados)

---

## 📊 Análisis y Visualizaciones

### 1. Distribución por Categoría SDI (Boxplot)

**Muestra:** Dispersión del Baran Ratio en cada categoría SDI

**Elementos:**
- Caja: Q1-Q3 (rango intercuartil)
- Línea central: Mediana
- Diamante blanco: Media
- Puntos: Outliers

### 2. Evolución Temporal por Categoría (Time Series)

**Muestra:** Tendencias 1996-2023 del Baran Ratio promedio por categoría

**Elementos:**
- Líneas: Promedios anuales
- Área sombreada: ± 1 desviación estándar

### 3. SDI vs Baran (Scatter con Cuadrantes)

**Muestra:** Relación entre dependencia estructural y acumulación

**Cuadrantes:**
- **Alta Dep + Alto Baran:** Periferias industrializantes (China histórico)
- **Alta Dep + Bajo Baran:** Periferias extractivas (rentismo)
- **Baja Dep + Alto Baran:** Centros en fase expansiva (USA post-WWII)
- **Baja Dep + Bajo Baran:** Centros post-industriales (financiarización)

### 4. Baran vs Tasa de Inversión

**Muestra:** Relación entre B y GFK/Y

**Insight:** Misma inversión (GFK/Y) puede tener diferente Baran según tamaño del excedente.

### 5. Triángulo Marxiano

**3 paneles:**
- Wage Share vs Surplus Rate (relación inversa)
- Surplus Rate vs Baran Ratio (relación positiva esperada)
- Wage Share vs Baran Ratio (relación negativa esperada)

---

## 📚 Referencias Teóricas

### Fundamentos

1. **Baran, P. A.** (1957). *The Political Economy of Growth*. Monthly Review Press.
   - Concepto original de "excedente económico"
   - Crítica al subdesarrollo capitalista

2. **Baran, P. A., & Sweezy, P. M.** (1966). *Monopoly Capital*. Monthly Review Press.
   - Absorción del excedente en capitalismo monopolista
   - Waste, military spending, financialización

### Aplicaciones Empíricas

3. **Lippit, V. D.** (1985). "The Concept of the Surplus in Economic Development". *Review of Radical Political Economics*.
   - Medición empírica del excedente

4. **Bowles, S., & Boyer, R.** (1995). "Wages, Aggregate Demand, and Employment in an Open Economy". *Structural Change and Economic Dynamics*.
   - Wage-led vs profit-led growth

5. **Piketty, T.** (2014). *Capital in the Twenty-First Century*. Harvard University Press.
   - Declive de la participación salarial

### SDI y Dependencia

6. **López, E.** (2025). *Beyond Obsolescence: A New Synthetic Dependency Index*. [En prensa]
   - Integración de Baran Ratio con SDI
   - Patrones de acumulación en economías dependientes

---

## 🔧 Uso en Investigación

### Preguntas de Investigación

1. **¿Hay relación entre dependencia estructural y patrón de acumulación?**
   - Comparar Baran Ratio entre categorías SDI
   - Test ANOVA o Kruskal-Wallis

2. **¿La financiarización reduce el Baran Ratio?**
   - Time series: correlación negativa esperada con financialización
   - Países centrales post-1980

3. **¿El desarrollismo aumenta el Baran Ratio?**
   - Casos: China, Korea, Brasil ISI
   - Comparar períodos desarrollistas vs neoliberales

### Variables de Control

En regresiones con Baran Ratio como dependiente, controlar por:
- `SDI`: Dependencia estructural
- `Y_pc`: PIB per cápita (nivel de desarrollo)
- `GINI`: Desigualdad
- `Trade_openness`: Apertura comercial
- `Financialization_index`: Grado de financiarización

---

## 📁 Archivos de Salida

### Datos

```
03_outputs/reports_baran/
├── Baran_Ratio_Complete.csv          # Dataset completo
├── Baran_by_SDI_Category.csv         # Estadísticas por categoría
├── Baran_by_Country.csv               # Estadísticas por país
├── Baran_Temporal_by_Category.csv    # Serie temporal
├── Baran_Problematic_Cases.csv       # Casos > 1.0 para revisión
└── BARAN_RATIO_RESULTS.yaml          # Reporte automatizado
```

### Visualizaciones

```
03_outputs/visualizations_baran/
├── Fig01_Baran_Distribution_by_SDI_Category.png
├── Fig02_Baran_Temporal_Evolution_by_Category.png
├── Fig03_SDI_vs_Baran_Scatter_Quadrants.png
├── Fig04_Baran_vs_Investment_Rate.png
└── Fig05_Marxian_Triangle_Analysis.png
```

---

## ⚖️ Limitaciones y Precauciones

### 1. Medición del Valor Agregado

**Problema:** VA en Cuentas Nacionales subestima economía informal

**Impacto:** Surplus subestimado → Baran Ratio sobrestimado

**Solución:** Ajustar VA con estimaciones de informalidad (ILO)

### 2. Definición de Salarios

**Problema:** `W` en SCN incluye contribuciones sociales, puede incluir gerentes

**Marxista estricto:** Solo trabajadores productivos

**Cuentas Nacionales:** Toda "compensación de empleados"

### 3. Frontera Inversión/Consumo

**Problema:** Algunos gastos son ambiguos (I+D, educación corporativa)

**SCN 2008:** I+D ahora es inversión (antes gasto corriente)

### 4. Inversión Extranjera

**Problema:** GFK puede incluir IED que no proviene de surplus doméstico

**Solución:** Calcular `Baran Domestic = GFK_domestic / SURPLUS`

---

## 📧 Contacto y Citas

**Autor:** Dr. Emiliano López
**Afiliación:** CONICET-UNLP
**Proyecto:** SDI López (2025)

**Citar como:**
> López, E. (2025). "Baran Ratio: Measuring Surplus Utilization in Structurally Dependent Economies". *Dependency Lab 3.0 Technical Report*.

---

## 🔄 Actualizaciones

**v1.0 (2025-11):** Cálculo inicial con MACRODATABASE V8
**v1.1 (2026-02):** Incorporación de validación de casos > 1.0
**v1.2 (2026-03):** Documentación metodológica completa

---

**Este documento forma parte del sistema de documentación metodológica de Dependency Lab 3.0.**
