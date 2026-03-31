# ANÁLISIS DE REDES Y NETWORK DEPENDENCY (ND)

**Dependency Lab 3.0**
**Versión:** 1.0
**Fecha:** Marzo 2026

---

## TABLA DE CONTENIDOS

1. [Introducción](#1-introducción)
2. [Marco Teórico: Redes en la Teoría de la Dependencia](#2-marco-teórico-redes-en-la-teoría-de-la-dependencia)
3. [Dimensión Network Dependency (ND) del SDI](#3-dimensión-network-dependency-nd-del-sdi)
4. [Métricas de Centralidad de Redes](#4-métricas-de-centralidad-de-redes)
5. [Construcción de Redes Comerciales](#5-construcción-de-redes-comerciales)
6. [Interpretación de Métricas de Red](#6-interpretación-de-métricas-de-red)
7. [Análisis de Redes en R](#7-análisis-de-redes-en-r)
8. [Visualización de Redes](#8-visualización-de-redes)
9. [Aplicaciones Empíricas](#9-aplicaciones-empíricas)
10. [Referencias](#10-referencias)

---

## 1. INTRODUCCIÓN

### 1.1 ¿Qué es el Análisis de Redes en Dependency Lab?

El **análisis de redes** en Dependency Lab 3.0 se refiere al estudio de las **posiciones estructurales** que ocupan los países en las redes globales de comercio, producción y finanzas. A diferencia de análisis tradicionales que se enfocan en magnitudes absolutas (volumen de comercio, flujos de IED), el enfoque de redes examina las **relaciones** y **posiciones relativas** de los países en la economía mundial.

### 1.2 Concepto Clave: Dependencia de Red

La **dependencia de red** (Network Dependency) captura la idea de que la posición de un país en las redes globales determina su autonomía económica:

- **Países centrales** ocupan posiciones de intermediación, diversificación y simetría
- **Países periféricos** ocupan posiciones de marginalidad, concentración y asimetría
- **Países semiperiféricos** ocupan posiciones mixtas con características de ambos

Esta posición de red **complementa** otras dimensiones de dependencia estructural (comercial, financiera, productiva, tecnológica, distributiva).

### 1.3 Importancia del Análisis de Redes

El análisis de redes permite:

1. **Identificar jerarquías globales** más allá de clasificaciones binarias (centro/periferia)
2. **Medir poder estructural** derivado de la posición en redes
3. **Capturar interdependencias asimétricas** no visibles en datos bilaterales
4. **Evaluar vulnerabilidad sistémica** ante shocks en la red
5. **Analizar integración en Cadenas Globales de Valor (GVC)** desde perspectiva estructural

### 1.4 Redes Analizadas en Dependency Lab

**Principales redes:**

1. **Red de Comercio Bilateral** (BACI)
   - Nodos: 45 países
   - Aristas: Flujos comerciales bilaterales (exportaciones/importaciones)
   - Período: 1995-2023

2. **Red de Cadenas Globales de Valor** (TiVA)
   - Nodos: 45 países
   - Aristas: Flujos de valor agregado intermedio
   - Período: 1995-2018

3. **Red de Inversión Directa Extranjera** (conceptual)
   - Nodos: 45 países
   - Aristas: Stock IED bilateral
   - Período: 2000-2023

**Esta documentación se enfoca en la red de comercio bilateral**, que es la base para calcular la dimensión **Network Dependency (ND)** del SDI.

---

## 2. MARCO TEÓRICO: REDES EN LA TEORÍA DE LA DEPENDENCIA

### 2.1 De Prebisch a las Redes Globales

**Teoría clásica de la dependencia (Prebisch, 1950; Cardoso & Faletto, 1979):**
- Centro-periferia como estructura **binaria**
- Intercambio desigual basado en composición sectorial de exportaciones
- Deterioro términos de intercambio

**Teoría de redes contemporánea (Smith & White, 1992; Mahutga, 2006):**
- Centro-periferia como **continuo posicional**
- Intercambio desigual basado en **posición estructural** en red
- Poder derivado de **intermediación** (betweenness) y **centralidad**

### 2.2 Conceptos Clave de Redes

#### 2.2.1 Centralidad (Centrality)

**Definición:** Medida de la importancia de un nodo en la red.

**Tipos:**
- **Degree centrality:** Número de conexiones directas
- **Betweenness centrality:** Frecuencia como intermediario en rutas más cortas
- **Closeness centrality:** Proximidad promedio a todos los nodos
- **Eigenvector centrality:** Centralidad ponderada por centralidad de vecinos

**En contexto de dependencia:**
- Alta centralidad → Posición de poder, autonomía, capacidad de intermediación
- Baja centralidad → Posición marginal, dependencia de intermediarios

#### 2.2.2 Asimetría (Asymmetry)

**Definición:** Desequilibrio en las relaciones de intercambio.

**Tipos:**
- **Degree asymmetry:** Diferencia entre exportaciones e importaciones (número de socios)
- **Weighted asymmetry:** Diferencia en volumen de flujos
- **Structural asymmetry:** Asimetría en posiciones de red

**En contexto de dependencia:**
- Asimetría alta → Dependencia unidireccional, vulnerabilidad
- Asimetría baja → Interdependencia simétrica, autonomía relativa

#### 2.2.3 Concentración vs Diversificación

**Definición:** Distribución de enlaces en la red.

- **Concentración:** Pocos socios comerciales dominantes (alta dependencia)
- **Diversificación:** Muchos socios con pesos similares (baja dependencia)

**Medidas:**
- Herfindahl Index de concentración de exportaciones
- Número efectivo de socios (diversidad)
- Distribución de grado (degree distribution)

### 2.3 Modelos Core-Periphery en Redes

**Modelo core-periphery (Borgatti & Everett, 1999):**

- **Core (núcleo):** Conjunto de nodos densamente conectados entre sí
- **Periphery (periferia):** Nodos conectados principalmente al core, no entre sí
- **Semi-periphery:** Nodos con conexiones mixtas (core y periphery)

**Aplicación a comercio internacional:**

```
CORE: USA, GBR, DEU, FRA, JPN, NLD
- Comercian intensamente entre sí (alta densidad intra-core)
- Posiciones de intermediación (betweenness alto)
- Diversificación alta (muchos socios)

SEMI-PERIPHERY: CHN, BRA, MEX, IND, KOR, ESP, ITA
- Comercian con core y periphery
- Diversificación media
- Algunas funciones de intermediación

PERIPHERY: BOL, PRY, NIC, HND, SLV, ECU
- Comercian principalmente con core/semi-periphery
- Baja diversificación (pocos socios dominantes)
- Posiciones marginales (betweenness bajo)
```

### 2.4 Network Dependency: Síntesis Conceptual

**Network Dependency (ND)** combina tres dimensiones:

1. **Integración en GVC (backward participation):**
   - ¿Qué tan dependiente es un país de insumos importados para producir?
   - Medida: GVC Backward Index = VAX_IN / EXGR_total

2. **Posición de intermediación (betweenness):**
   - ¿Qué tan marginal o central es un país en flujos comerciales globales?
   - Medida: Betweenness centrality (normalizado e invertido)

3. **Asimetría de red (degree asymmetry):**
   - ¿Qué tan desequilibradas son las relaciones comerciales?
   - Medida: Network asymmetry (normalizado)

**Fórmula ND:**

```
ND = (GVC_Backward_Index_norm + betweenness_norm_inverted + network_asymmetry_norm) / 3

Donde:
- GVC_Backward_Index_norm: Mayor dependencia insumos importados → Mayor ND
- betweenness_norm_inverted: Menor centralidad → Mayor ND
- network_asymmetry_norm: Mayor asimetría → Mayor ND
```

**Interpretación:**
- **ND alto (0.7-1.0):** Dependencia de red alta (periferia)
- **ND medio (0.4-0.7):** Dependencia de red media (semiperiferia)
- **ND bajo (0.0-0.4):** Dependencia de red baja (centro)

---

## 3. DIMENSIÓN NETWORK DEPENDENCY (ND) DEL SDI

### 3.1 ND en el Contexto de SDI v2.0

**Structural Dependency Index (SDI v2.0)** tiene 6 dimensiones:

```
SDI_v2.0 = (CD + FD_adj + PD + TD + ND + DD_adj) / 6
```

**Network Dependency (ND)** es la **quinta dimensión**, capturando:
- Dependencia derivada de **posición estructural** en redes globales
- Vulnerabilidad a **interrupciones en cadenas de suministro**
- Falta de **autonomía comercial** por marginación en red

**Diferencia con otras dimensiones:**

| Dimensión | Qué mide | Ejemplo |
|-----------|----------|---------|
| **CD (Commercial)** | Composición de exportaciones | % exportaciones primarias |
| **FD (Financial)** | Pasivos externos y volatilidad cambiaria | Stock IED/PIB |
| **PD (Productive)** | Distribución funcional ingreso | Wage share bajo |
| **TD (Technological)** | Sofisticación exportaciones | % exportaciones alta tecnología |
| **ND (Network)** | **Posición en redes globales** | **Betweenness, GVC backward** |
| **DD (Distributive)** | Extracción de surplus | Surplus extraction ratio |

ND es la **única dimensión relacional** - no se puede calcular país por país, requiere considerar toda la red.

### 3.2 Componentes de Network Dependency (ND)

#### 3.2.1 GVC Backward Participation Index

**Definición:** Proporción de valor agregado extranjero en exportaciones brutas.

**Fórmula:**
```
GVC_Backward_Index = VAX_IN / EXGR_total

Donde:
- VAX_IN: Valor agregado extranjero en exportaciones
- EXGR_total: Exportaciones brutas
```

**Fuente:** OECD Trade in Value Added (TiVA)
**Variable en MACRODATABASE V10:** `GVC_Backward_Index`
**Normalización:** `GVC_Backward_Index_norm` (Min-Max por año)

**Interpretación:**
- **GVC_Backward alto (>0.30):** Alta dependencia insumos importados
  - Ejemplo: MEX = 0.35 (maquiladoras integradas a USA)
- **GVC_Backward medio (0.20-0.30):** Dependencia media
  - Ejemplo: CHN = 0.25 (integración GVC moderada)
- **GVC_Backward bajo (<0.20):** Baja dependencia insumos importados
  - Ejemplo: USA = 0.15, BRA = 0.12 (cadenas domésticas más completas)

**Significado para dependencia:**
- Alto GVC_Backward → Vulnerabilidad a disrupciones en proveedores extranjeros
- Captura de valor limitada (gran parte del valor agregado es importado)
- Ejemplo: Una fábrica en México que importa 70% de componentes de USA tiene GVC_Backward alto

#### 3.2.2 Betweenness Centrality (Invertido)

**Definición:** Frecuencia con la que un país aparece en el camino más corto entre dos otros países en la red comercial.

**Fórmula:**
```
Betweenness(v) = Σ_{s≠v≠t} (σ_st(v) / σ_st)

Donde:
- σ_st: Número total de caminos más cortos entre s y t
- σ_st(v): Número de esos caminos que pasan por v
```

**Fuente:** Calculado con BACI trade flows
**Variable en MACRODATABASE V10:** `betweenness`
**Normalización:** `betweenness_norm` (Min-Max por año)
**Uso en ND:** `betweenness_norm_inverted = 1 - betweenness_norm`

**Interpretación:**
- **Betweenness alto (>0.05):** Posición de intermediación importante
  - Ejemplo: NLD = 0.12 (hub comercial europeo), SGP = 0.15 (hub asiático)
  - → **betweenness_norm_inverted BAJO** → Contribuye poco a ND
- **Betweenness medio (0.01-0.05):** Intermediación moderada
  - Ejemplo: BRA = 0.03, MEX = 0.04
- **Betweenness bajo (<0.01):** Posición marginal
  - Ejemplo: BOL = 0.002, PRY = 0.001
  - → **betweenness_norm_inverted ALTO** → Contribuye mucho a ND

**Significado para dependencia:**
- Bajo betweenness → País marginalizado, no es ruta importante en comercio global
- Depende de intermediarios (países con alto betweenness) para acceder a mercados
- Ejemplo: Bolivia comercia principalmente a través de Brasil/Chile (intermediarios)

#### 3.2.3 Network Asymmetry

**Definición:** Desequilibrio estructural en relaciones de intercambio.

**Fórmula:**
```
Degree_Asymmetry = (degree_in - degree_out) / (degree_in + degree_out)

network_asymmetry_raw = f(Degree_Asymmetry, weighted_asymmetry, structural_asymmetry)
```

**Fuente:** Calculado con BACI
**Variables en MACRODATABASE V10:**
- `Degree_Asymmetry`
- `network_asymmetry_raw`
- `network_asymmetry_norm` (usada en ND)

**Interpretación Degree_Asymmetry:**
- **Asymmetry > 0:** Más importaciones que exportaciones (número de socios)
  - Ejemplo: MEX imports from 100 países, exports to 80 → Asymmetry = +0.11
- **Asymmetry = 0:** Balance
- **Asymmetry < 0:** Más exportaciones que importaciones
  - Ejemplo: DEU exports to 120 países, imports from 100 → Asymmetry = -0.09

**Significado para dependencia:**
- Alta asimetría positiva → Dependencia de múltiples proveedores para importar, pero concentración en destinos de exportación
- Alta asimetría (en valor absoluto) → Relaciones desbalanceadas, vulnerabilidad
- Ejemplo: Honduras importa de muchos países pero exporta casi solo a USA

### 3.3 Cálculo de Network Dependency (ND)

**Paso 1: Normalizar componentes**

```r
library(dplyr)

data <- data %>%
  group_by(year) %>%
  mutate(
    # Normalización Min-Max por año
    GVC_Backward_Index_norm = (GVC_Backward_Index - min(GVC_Backward_Index, na.rm = TRUE)) /
                              (max(GVC_Backward_Index, na.rm = TRUE) - min(GVC_Backward_Index, na.rm = TRUE)),

    betweenness_norm = (betweenness - min(betweenness, na.rm = TRUE)) /
                       (max(betweenness, na.rm = TRUE) - min(betweenness, na.rm = TRUE)),

    network_asymmetry_norm = (abs(network_asymmetry_raw) - min(abs(network_asymmetry_raw), na.rm = TRUE)) /
                             (max(abs(network_asymmetry_raw), na.rm = TRUE) - min(abs(network_asymmetry_raw), na.rm = TRUE))
  ) %>%
  ungroup()
```

**Paso 2: Invertir betweenness**

```r
# Betweenness alto → ND bajo (centralidad reduce dependencia)
data <- data %>%
  mutate(betweenness_norm_inverted = 1 - betweenness_norm)
```

**Paso 3: Calcular ND**

```r
data <- data %>%
  mutate(
    ND_calc = (GVC_Backward_Index_norm +
               betweenness_norm_inverted +
               network_asymmetry_norm) / 3
  )
```

**Paso 4: Normalización final de ND**

```r
data <- data %>%
  group_by(year) %>%
  mutate(
    ND = (ND_calc - min(ND_calc, na.rm = TRUE)) /
         (max(ND_calc, na.rm = TRUE) - min(ND_calc, na.rm = TRUE))
  ) %>%
  ungroup()
```

### 3.4 Interpretación de Valores ND

**Ejemplos de países por nivel de ND (año 2023):**

| País | ND | GVC_Backward | Betweenness | Asymmetry | Interpretación |
|------|----|--------------|--------------|-----------|-----------------|
| **BOL** | 0.82 | 0.65 | 0.001 | 0.45 | Alta dependencia red: bajo betweenness, asimetría alta |
| **PRY** | 0.79 | 0.58 | 0.002 | 0.52 | Alta dependencia red: marginalizado, asimétrico |
| **MEX** | 0.58 | 0.78 | 0.04 | 0.28 | Media-alta: alto GVC backward (maquilas), betweenness moderado |
| **BRA** | 0.42 | 0.32 | 0.03 | 0.18 | Media: bajo GVC backward (cadena doméstica), betweenness medio |
| **CHN** | 0.38 | 0.48 | 0.08 | 0.12 | Media: GVC moderado, betweenness alto (hub asiático) |
| **DEU** | 0.18 | 0.22 | 0.11 | 0.05 | Baja dependencia: betweenness muy alto, simetría alta |
| **USA** | 0.15 | 0.18 | 0.15 | 0.03 | Muy baja: máximo betweenness, autonomía alta |
| **NLD** | 0.12 | 0.25 | 0.18 | 0.02 | Muy baja: hub europeo, betweenness extremo |

**Patrones:**
- **Países centro:** ND < 0.25 (USA, DEU, NLD, GBR, FRA, JPN)
- **Países semiperiferia:** ND 0.25-0.55 (CHN, BRA, IND, KOR, ITA, ESP)
- **Países periferia:** ND > 0.55 (MEX, BOL, PRY, NIC, HND, ECU)

### 3.5 ND en Diferentes Sectores

**Nota:** El ND calculado en MACRODATABASE V10 es **agregado** (toda la economía).

**Extensión posible:** Calcular ND sectorial usando TiVA desagregado por sector:

- ND_Manufacturing
- ND_Services
- ND_Primary

**Fórmula sectorial:**
```
ND_sector_k = (GVC_Backward_k_norm + betweenness_k_norm_inv + asymmetry_k_norm) / 3
```

**Utilidad:**
- Países pueden tener baja dependencia de red en servicios, pero alta en manufactura
- Ejemplo: IND tiene ND bajo en servicios IT (hub global), pero ND alto en manufactura electrónica

---

## 4. MÉTRICAS DE CENTRALIDAD DE REDES

### 4.1 Degree Centrality

**Definición:** Número de conexiones directas que tiene un nodo.

**Fórmula:**
```
Degree(v) = Σ_u A(v,u)

Donde A es matriz de adyacencia (1 si existe arista, 0 si no)
```

**En redes comerciales dirigidas:**
- **Out-degree:** Número de países a los que exporta
- **In-degree:** Número de países desde los que importa

**Variables en MACRODATABASE V10:**
- `degree_out`: Out-degree (número destinos exportación)
- `degree_in`: In-degree (número orígenes importación)

**Interpretación:**
- **Degree alto:** Diversificación comercial alta
  - Ejemplo: DEU exporta a 140 países (degree_out = 140)
- **Degree bajo:** Concentración comercial
  - Ejemplo: BOL exporta a 25 países (degree_out = 25)

**Limitación:** No considera magnitud de flujos, solo presencia/ausencia

### 4.2 Weighted Degree

**Definición:** Suma de pesos de todas las conexiones.

**Fórmula:**
```
Weighted_Degree(v) = Σ_u w(v,u)

Donde w(v,u) es el peso de la arista (volumen comercio)
```

**Variables en MACRODATABASE V10:**
- `weighted_out`: Suma de exportaciones a todos los socios
- `weighted_in`: Suma de importaciones desde todos los socios

**Nota:** `weighted_out` ≈ total exports (X), `weighted_in` ≈ total imports (M)

### 4.3 Betweenness Centrality

**Definición:** Proporción de caminos más cortos entre todos los pares de nodos que pasan por un nodo dado.

**Fórmula:**
```
Betweenness(v) = Σ_{s≠v≠t} (σ_st(v) / σ_st)

Normalización:
Betweenness_norm(v) = Betweenness(v) / [(n-1)(n-2)/2]

Donde n = número de nodos
```

**Variable en MACRODATABASE V10:**
- `betweenness`: Betweenness centrality (raw)
- `betweenness_norm`: Betweenness normalizado

**Interpretación:**
- **Betweenness alto:** País es intermediario clave en rutas comerciales
  - Ejemplo: NLD (Rotterdam hub), SGP (hub marítimo asiático)
- **Betweenness bajo:** País es marginal, no intermedia comercio
  - Ejemplo: BOL (landlocked, pocas rutas pasan por Bolivia)

**Importancia:**
- Mide **poder estructural** derivado de control de flujos
- Países con alto betweenness tienen ventaja negociadora
- Barreras comerciales en países alto betweenness afectan desproporcionadamente la red

**Cálculo computacional:**
```r
library(igraph)

# Construir grafo desde matriz de comercio
g <- graph_from_data_frame(trade_edges, directed = TRUE, vertices = countries)

# Calcular betweenness
betw <- betweenness(g, directed = TRUE, weights = E(g)$weight)

# Normalizar
n <- vcount(g)
betw_norm <- betw / ((n - 1) * (n - 2) / 2)
```

### 4.4 Closeness Centrality

**Definición:** Inverso de la distancia promedio desde un nodo a todos los demás nodos.

**Fórmula:**
```
Closeness(v) = (n - 1) / Σ_u d(v, u)

Donde:
- d(v, u): Distancia más corta entre v y u
- n: Número de nodos
```

**Variable en MACRODATABASE V10:**
- `closeness`: Closeness centrality

**Interpretación:**
- **Closeness alto:** País está "cerca" de todos los demás (acceso rápido a mercados)
  - Ejemplo: USA, DEU, CHN (pocos saltos para llegar a cualquier país)
- **Closeness bajo:** País está "lejos" (requiere muchos intermediarios)
  - Ejemplo: BOL, PRY (requieren pasar por varios países para comerciar con Europa/Asia)

**Limitación en comercio internacional:**
- Closeness asume que distancias importan igual
- En comercio, magnitud de flujos es más relevante que número de saltos

### 4.5 Eigenvector Centrality

**Definición:** Centralidad basada en la centralidad de los vecinos (conexiones con nodos importantes valen más).

**Fórmula:**
```
x_v = (1/λ) Σ_u A(v,u) × x_u

Donde:
- λ: Eigenvalue principal de A
- x_v: Eigenvector centrality del nodo v
```

**No incluida en MACRODATABASE V10**, pero útil para análisis profundos.

**Interpretación:**
- Comerciar con USA (alto eigenvector) vale más que comerciar con BOL (bajo eigenvector)
- Captura **jerarquías implícitas** en la red

**Cálculo:**
```r
library(igraph)

eig <- eigen_centrality(g, directed = TRUE, weights = E(g)$weight)
eig_scores <- eig$vector
```

### 4.6 PageRank

**Definición:** Versión ponderada de eigenvector centrality con damping factor (usado por Google).

**Fórmula:**
```
PR(v) = (1 - d)/n + d × Σ_u (PR(u) / L(u))

Donde:
- d: Damping factor (típicamente 0.85)
- L(u): Out-degree del nodo u
```

**Aplicación a comercio:**
- Mide "importancia" considerando que importaciones desde países importantes valen más

**No incluida en MACRODATABASE V10**, pero útil para rankings alternativos.

---

## 5. CONSTRUCCIÓN DE REDES COMERCIALES

### 5.1 Fuente de Datos: BACI

**BACI (Base pour l'Analyse du Commerce International)** - CEPII

**Características:**
- Comercio bilateral a nivel producto (HS 6-digit)
- 200+ países
- 1995-2023
- Valores en USD miles
- Armonización de discrepancias espejo (importaciones reportadas ≠ exportaciones reportadas)

**Descarga:** http://cepii.fr/CEPII/en/bdd_modele/bdd_modele_item.asp?id=37

### 5.2 Preparación de Datos

**Paso 1: Agregar comercio bilateral a nivel país**

```r
library(dplyr)

# Cargar BACI (ejemplo año 2023)
baci_2023 <- read_csv("BACI_HS17_Y2023_V202401.csv")

# Sumar todos los productos por par de países
trade_bilateral <- baci_2023 %>%
  group_by(i, j) %>%  # i = exporter, j = importer
  summarise(
    trade_value = sum(v, na.rm = TRUE),  # v = value in USD thousands
    .groups = "drop"
  )

# Convertir a millones USD
trade_bilateral <- trade_bilateral %>%
  mutate(trade_value_millions = trade_value / 1000)
```

**Paso 2: Filtrar países Dependency Lab**

```r
# Lista de 45 países
countries_dl <- c("ARG", "AUS", "AUT", "BEL", "BOL", "BRA", "CAN", "CHE",
                  "CHL", "CHN", "COL", "CRI", "DEU", "DNK", "DOM", "ECU",
                  "ESP", "FIN", "FRA", "GBR", "GTM", "HND", "IDN", "IND",
                  "IRL", "ITA", "JPN", "KOR", "MEX", "MYS", "NIC", "NLD",
                  "NOR", "NZL", "PER", "PRY", "SLV", "SWE", "THA", "URY",
                  "USA", "VEN", "VNM", "ZAF")

# Filtrar
trade_dl <- trade_bilateral %>%
  filter(i %in% countries_dl, j %in% countries_dl)
```

**Paso 3: Construir matriz de adyacencia**

```r
library(tidyr)

# Convertir a matriz
trade_matrix <- trade_dl %>%
  pivot_wider(names_from = j, values_from = trade_value_millions, values_fill = 0) %>%
  column_to_rownames("i") %>%
  as.matrix()

# Verificar dimensiones
dim(trade_matrix)  # 45 x 45
```

### 5.3 Construcción del Grafo en R (igraph)

```r
library(igraph)

# Método 1: Desde edge list
trade_edges <- trade_dl %>%
  rename(from = i, to = j, weight = trade_value_millions)

g <- graph_from_data_frame(trade_edges, directed = TRUE)

# Método 2: Desde matriz de adyacencia
g <- graph_from_adjacency_matrix(trade_matrix, mode = "directed", weighted = TRUE)

# Verificar
vcount(g)  # 45 nodos
ecount(g)  # ~1800 aristas (45 × 44 máximo, menos si hay ceros)
```

### 5.4 Atributos de Nodos

```r
# Agregar atributos de países
V(g)$grupo_structural <- c("Centro", "Periferia", "Semiperiferia", ...)
V(g)$region <- c("Americas", "Europe", "Asia", ...)
V(g)$gdp <- c(632185, 2126809, 335533, ...)  # PIB de cada país

# Verificar
V(g)$name
V(g)$grupo_structural
```

### 5.5 Pesos de Aristas

**Opciones de peso:**

1. **Valor comercio (USD):** Ya incluido como `weight`
   ```r
   E(g)$weight  # trade_value_millions
   ```

2. **Log del valor comercio:**
   ```r
   E(g)$weight_log <- log(E(g)$weight + 1)
   ```

3. **Share del comercio:**
   ```r
   # Share del comercio bilateral en total comercio del exportador
   E(g)$weight_share <- E(g)$weight / vertex_attr(g, "total_exports")[ends(g, E(g))[,1]]
   ```

4. **Binarizado (presencia/ausencia):**
   ```r
   E(g)$weight_binary <- ifelse(E(g)$weight > threshold, 1, 0)
   ```

**Recomendación:** Usar `weight = trade_value_millions` para métricas de centralidad.

### 5.6 Redes Anuales (Panel de Redes)

Para análisis temporal, construir un grafo por año:

```r
library(purrr)

# Función construir grafo por año
build_graph_year <- function(year_data) {
  edges <- year_data %>%
    rename(from = i, to = j, weight = trade_value_millions)

  g <- graph_from_data_frame(edges, directed = TRUE)
  return(g)
}

# Aplicar a todos los años
graphs_by_year <- baci_data %>%
  group_by(year) %>%
  nest() %>%
  mutate(graph = map(data, build_graph_year))

# Acceder a grafo de año específico
g_2023 <- graphs_by_year %>% filter(year == 2023) %>% pull(graph) %>% .[[1]]
```

---

## 6. INTERPRETACIÓN DE MÉTRICAS DE RED

### 6.1 ¿Qué significa cada métrica en contexto de dependencia?

#### 6.1.1 Degree (Diversificación)

| Métrica | Interpretación Dependencia | Ejemplo |
|---------|---------------------------|---------|
| **degree_out alto** | Diversificación de mercados exportación → Menor dependencia de un solo socio | DEU exporta a 140 países |
| **degree_out bajo** | Concentración de mercados → Alta dependencia | HND exporta a 20 países (70% a USA) |
| **degree_in alto** | Diversificación de proveedores → Menor vulnerabilidad | USA importa desde 150 países |
| **degree_in bajo** | Concentración de proveedores → Alta vulnerabilidad | PRY importa desde 15 países |

**Indicador de dependencia:**
```
Degree_Asymmetry = (degree_in - degree_out) / (degree_in + degree_out)

Asymmetry > 0 → Más dependiente de importaciones (número de socios)
Asymmetry < 0 → Más diversificado en exportaciones
```

#### 6.1.2 Betweenness (Poder Estructural)

| Betweenness | Interpretación Dependencia | Ejemplo |
|-------------|---------------------------|---------|
| **Alto (>0.05)** | País es intermediario clave → Poder estructural alto → Baja dependencia | NLD (hub Rotterdam), SGP (hub asiático) |
| **Medio (0.01-0.05)** | Cierta capacidad de intermediación → Autonomía media | BRA, MEX, IND |
| **Bajo (<0.01)** | Marginalización → Depende de intermediarios → Alta dependencia | BOL, PRY, NIC |

**Implicaciones:**
- Alto betweenness → Capacidad de **cobrar "rentas" de intermediación**
- Bajo betweenness → **Paga rentas** a intermediarios

#### 6.1.3 GVC Backward Index (Dependencia Insumos)

| GVC_Backward | Interpretación | Ejemplo |
|--------------|----------------|---------|
| **Alto (>0.30)** | Alta dependencia insumos importados → Vulnerabilidad cadena suministro | MEX (0.35), VNM (0.38) |
| **Medio (0.20-0.30)** | Dependencia moderada | CHN (0.25), THA (0.28) |
| **Bajo (<0.20)** | Autonomía productiva relativa → Cadenas domésticas más completas | USA (0.15), BRA (0.12), IND (0.16) |

**Implicaciones:**
- Alto GVC_Backward + concentración geográfica → **Máxima vulnerabilidad**
  - Ejemplo: MEX importa 70% de insumos manufactura desde USA
- Bajo GVC_Backward → **Mayor captura de valor agregado doméstico**

### 6.2 Combinaciones de Métricas: Tipologías

#### Tipología 1: Centro Global

**Características:**
- degree_out **alto**
- degree_in **alto**
- betweenness **alto**
- GVC_Backward **bajo**
- **ND < 0.25**

**Países:** USA, DEU, NLD, GBR, FRA, JPN

**Perfil:**
- Diversificación máxima (comercia con casi todos)
- Intermediación alta (hub comercial)
- Autonomía productiva (cadenas domésticas completas)
- **Dependencia de red mínima**

#### Tipología 2: Semiperiferia Integrada

**Características:**
- degree_out **medio-alto**
- degree_in **medio-alto**
- betweenness **medio**
- GVC_Backward **medio-alto**
- **ND 0.35-0.55**

**Países:** CHN, KOR, MEX, BRA, IND, ITA, ESP

**Perfil:**
- Diversificación moderada
- Cierta capacidad de intermediación (hubs regionales)
- Integración GVC significativa
- **Dependencia de red media**

#### Tipología 3: Periferia Marginalizada

**Características:**
- degree_out **bajo**
- degree_in **bajo-medio**
- betweenness **muy bajo**
- GVC_Backward **alto** (si manufactura) o **bajo** (si primarios)
- **ND > 0.60**

**Países:** BOL, PRY, NIC, HND, SLV, ECU, URY, GTM

**Perfil:**
- Concentración extrema (1-3 socios dominan)
- Marginalización (no intermedian)
- Dependencia de insumos importados (manufactura) o exportaciones primarias
- **Dependencia de red muy alta**

### 6.3 Caso Especial: Export Processing Zones

**Países como MEX, VNM, MYS:**

- degree_out **medio**
- betweenness **bajo**
- GVC_Backward **muy alto** (>0.35)
- **ND alto (>0.55)** a pesar de diversificación moderada

**Explicación:**
- Integración en cadenas de valor **subordinada**
- Importan insumos, ensamblan, reexportan
- Poco valor agregado doméstico
- **Dependencia de red alta por GVC_Backward extremo**

**Ejemplo México:**
```
GVC_Backward_MEX = 0.35
betweenness_MEX = 0.04 (bajo)
→ ND_MEX = 0.58 (alto)

Interpretación:
- Maquiladoras importan 70% de insumos desde USA
- México es "punta de lanza" de cadena USA, no hub independiente
- Alta vulnerabilidad a shocks en USA (COVID, cambios arancelarios)
```

---

## 7. ANÁLISIS DE REDES EN R

### 7.1 Setup: Librerías Necesarias

```r
# Instalación (solo una vez)
install.packages(c("igraph", "tidygraph", "ggraph", "network", "sna", "intergraph"))

# Cargar
library(igraph)       # Análisis de redes
library(tidygraph)    # Tidy interface para igraph
library(ggraph)       # Visualización de redes
library(dplyr)        # Manipulación datos
library(readr)        # Lectura CSV
```

### 7.2 Construir Red desde MACRODATABASE V10

```r
# Cargar MACRODATABASE V10
db <- read_csv("data/processed/MACRODATABASE_V10/MACRODATABASE_V10_with_SRO.csv")

# Preparar datos de comercio bilateral (usando BACI)
# Nota: BACI no está en MACRODATABASE, se debe cargar por separado
baci_2023 <- read_csv("data/raw/BACI_HS17_Y2023.csv")

# Agregar a nivel país
trade_2023 <- baci_2023 %>%
  filter(i %in% unique(db$iso3), j %in% unique(db$iso3)) %>%
  group_by(i, j) %>%
  summarise(trade_value = sum(v) / 1000, .groups = "drop")  # Millones USD

# Construir grafo
g <- graph_from_data_frame(
  d = trade_2023 %>% rename(from = i, to = j, weight = trade_value),
  directed = TRUE,
  vertices = data.frame(iso3 = unique(db$iso3))
)

# Verificar
print(g)
```

### 7.3 Calcular Métricas de Centralidad

```r
# Degree
degree_out <- degree(g, mode = "out")
degree_in <- degree(g, mode = "in")

# Betweenness
betw <- betweenness(g, directed = TRUE, weights = E(g)$weight)

# Closeness
close <- closeness(g, mode = "all", weights = E(g)$weight)

# Eigenvector
eig <- eigen_centrality(g, directed = TRUE, weights = E(g)$weight)

# Crear data frame con resultados
centrality_results <- data.frame(
  iso3 = V(g)$name,
  degree_out = degree_out,
  degree_in = degree_in,
  betweenness = betw,
  closeness = close,
  eigenvector = eig$vector
)

# Ver top 10 por betweenness
centrality_results %>%
  arrange(desc(betweenness)) %>%
  head(10)
```

### 7.4 Normalizar Métricas

```r
# Normalización Min-Max
normalize <- function(x) {
  (x - min(x, na.rm = TRUE)) / (max(x, na.rm = TRUE) - min(x, na.rm = TRUE))
}

centrality_results <- centrality_results %>%
  mutate(
    betweenness_norm = normalize(betweenness),
    closeness_norm = normalize(closeness),
    eigenvector_norm = normalize(eigenvector)
  )
```

### 7.5 Calcular Network Dependency (ND)

```r
# Cargar GVC data desde MACRODATABASE
gvc_data <- db %>%
  filter(year == 2023) %>%
  select(iso3, GVC_Backward_Index)

# Merge con métricas de centralidad
network_data <- centrality_results %>%
  left_join(gvc_data, by = "iso3")

# Normalizar componentes ND
network_data <- network_data %>%
  mutate(
    GVC_Backward_Index_norm = normalize(GVC_Backward_Index),
    betweenness_norm_inverted = 1 - betweenness_norm,

    # Calcular asymmetry
    degree_asymmetry = (degree_in - degree_out) / (degree_in + degree_out),
    network_asymmetry_norm = normalize(abs(degree_asymmetry))
  )

# Calcular ND
network_data <- network_data %>%
  mutate(
    ND_calc = (GVC_Backward_Index_norm +
               betweenness_norm_inverted +
               network_asymmetry_norm) / 3,
    ND = normalize(ND_calc)
  )

# Ver ranking ND
network_data %>%
  select(iso3, ND, GVC_Backward_Index, betweenness, degree_asymmetry) %>%
  arrange(desc(ND)) %>%
  head(15)
```

### 7.6 Análisis de Comunidades (Core-Periphery)

```r
# Detectar comunidades con algoritmo Louvain
communities <- cluster_louvain(g, weights = E(g)$weight)

# Asignar a nodos
V(g)$community <- membership(communities)

# Convertir a data frame
community_results <- data.frame(
  iso3 = V(g)$name,
  community = V(g)$community
)

# Ver comunidades
table(V(g)$community)

# Identificar core (comunidad con más comercio interno)
community_trade <- data.frame(
  from_comm = V(g)$community[ends(g, E(g))[,1]],
  to_comm = V(g)$community[ends(g, E(g))[,2]],
  weight = E(g)$weight
) %>%
  filter(from_comm == to_comm) %>%  # Comercio intra-comunidad
  group_by(from_comm) %>%
  summarise(intra_trade = sum(weight), .groups = "drop") %>%
  arrange(desc(intra_trade))

# Comunidad con más comercio interno = core
core_community <- community_trade$from_comm[1]

# Etiquetar
community_results <- community_results %>%
  mutate(
    group = case_when(
      community == core_community ~ "Core",
      TRUE ~ paste0("Periphery_", community)
    )
  )
```

### 7.7 Análisis Temporal (Evolución ND)

```r
# Función calcular ND para un año
calculate_ND_year <- function(year_val, baci_data, macrodata) {

  # Filtrar año
  trade_year <- baci_data %>% filter(year == year_val)

  # Construir grafo
  g <- graph_from_data_frame(
    trade_year %>% rename(from = i, to = j, weight = trade_value),
    directed = TRUE
  )

  # Métricas
  betw <- betweenness(g, directed = TRUE, weights = E(g)$weight)
  degree_out <- degree(g, mode = "out")
  degree_in <- degree(g, mode = "in")

  # ND
  nd_data <- data.frame(
    iso3 = V(g)$name,
    year = year_val,
    betweenness = betw,
    degree_asymmetry = (degree_in - degree_out) / (degree_in + degree_out)
  ) %>%
    left_join(
      macrodata %>% filter(year == year_val) %>% select(iso3, GVC_Backward_Index),
      by = "iso3"
    ) %>%
    mutate(
      betweenness_norm = normalize(betweenness),
      GVC_Backward_Index_norm = normalize(GVC_Backward_Index),
      network_asymmetry_norm = normalize(abs(degree_asymmetry)),
      ND = (GVC_Backward_Index_norm + (1 - betweenness_norm) + network_asymmetry_norm) / 3
    )

  return(nd_data)
}

# Aplicar a todos los años 2000-2023
library(purrr)

nd_panel <- map_dfr(2000:2023, ~calculate_ND_year(.x, baci_all_years, db))

# Visualizar evolución
library(ggplot2)

nd_panel %>%
  filter(iso3 %in% c("USA", "CHN", "BRA", "MEX", "BOL")) %>%
  ggplot(aes(x = year, y = ND, color = iso3)) +
  geom_line(size = 1.2) +
  labs(title = "Network Dependency Evolution (2000-2023)",
       y = "ND Index", x = "Year", color = "Country") +
  theme_minimal()
```

---

## 8. VISUALIZACIÓN DE REDES

### 8.1 Visualización Básica (igraph)

```r
library(igraph)

# Plot simple
plot(g,
     vertex.size = 8,
     vertex.color = "lightblue",
     vertex.label = V(g)$name,
     vertex.label.cex = 0.7,
     edge.arrow.size = 0.3,
     edge.width = E(g)$weight / 10000,  # Escalar pesos
     layout = layout_with_fr(g))  # Fruchterman-Reingold layout
```

### 8.2 Visualización con ggraph (Recomendado)

```r
library(ggraph)
library(tidygraph)

# Convertir a tidygraph
g_tidy <- as_tbl_graph(g) %>%
  activate(nodes) %>%
  mutate(
    betweenness = centrality_betweenness(weights = weight, directed = TRUE),
    degree_out = centrality_degree(mode = "out"),
    degree_in = centrality_degree(mode = "in")
  )

# Plot básico
ggraph(g_tidy, layout = "fr") +
  geom_edge_link(aes(width = weight), alpha = 0.2, arrow = arrow(length = unit(2, 'mm'))) +
  geom_node_point(aes(size = betweenness, color = betweenness)) +
  geom_node_text(aes(label = name), repel = TRUE, size = 3) +
  scale_edge_width_continuous(range = c(0.1, 2)) +
  scale_color_viridis_c(option = "plasma") +
  labs(title = "Global Trade Network 2023",
       subtitle = "Node size/color = Betweenness centrality, Edge width = Trade volume") +
  theme_graph()
```

### 8.3 Colorear por Grupo Estructural

```r
# Agregar atributo grupo
V(g_tidy)$grupo <- c("Centro", "Periferia", "Semiperiferia", ...)  # Manual o desde DB

# Plot
ggraph(g_tidy, layout = "fr") +
  geom_edge_link(alpha = 0.1, arrow = arrow(length = unit(1, 'mm'))) +
  geom_node_point(aes(size = betweenness, color = grupo)) +
  geom_node_text(aes(label = name, filter = betweenness > 0.05), repel = TRUE) +
  scale_color_manual(values = c("Centro" = "#2ca02c",
                                  "Semiperiferia" = "#ff7f0e",
                                  "Periferia" = "#d62728")) +
  labs(title = "Trade Network by Structural Position") +
  theme_graph()
```

### 8.4 Visualización Core-Periphery

```r
# Agregar comunidad
V(g_tidy)$community <- membership(cluster_louvain(g_tidy, weights = weight))

# Etiquetar core
core_id <- 1  # ID de comunidad core (la más grande)
V(g_tidy)$is_core <- ifelse(V(g_tidy)$community == core_id, "Core", "Periphery")

# Plot
ggraph(g_tidy, layout = "fr") +
  geom_edge_link(alpha = 0.1) +
  geom_node_point(aes(color = is_core, size = degree_out)) +
  geom_node_text(aes(label = name, filter = is_core == "Core"), repel = TRUE) +
  scale_color_manual(values = c("Core" = "darkblue", "Periphery" = "gray70")) +
  labs(title = "Core-Periphery Structure") +
  theme_graph()
```

### 8.5 Heatmap de Matriz de Adyacencia

```r
library(pheatmap)

# Obtener matriz de adyacencia
adj_matrix <- as_adjacency_matrix(g, attr = "weight", sparse = FALSE)

# Log transformation para visualización
adj_matrix_log <- log(adj_matrix + 1)

# Ordenar por betweenness
betw_order <- order(centrality_results$betweenness, decreasing = TRUE)
adj_matrix_ordered <- adj_matrix_log[betw_order, betw_order]

# Heatmap
pheatmap(adj_matrix_ordered,
         color = colorRampPalette(c("white", "yellow", "red", "darkred"))(100),
         cluster_rows = FALSE,
         cluster_cols = FALSE,
         main = "Trade Network: Adjacency Matrix (ordered by betweenness)",
         fontsize = 6)
```

### 8.6 Visualización Geoespacial

```r
library(maps)
library(geosphere)

# Obtener coordenadas países
country_coords <- data.frame(
  iso3 = c("USA", "CHN", "BRA", ...),
  lon = c(-95, 105, -47, ...),
  lat = c(37, 35, -10, ...)
)

# Crear aristas como líneas entre países
edges_geo <- trade_2023 %>%
  rename(from = i, to = j) %>%
  left_join(country_coords, by = c("from" = "iso3")) %>%
  rename(lon_from = lon, lat_from = lat) %>%
  left_join(country_coords, by = c("to" = "iso3")) %>%
  rename(lon_to = lon, lat_to = lat)

# Plot
world_map <- map_data("world")

ggplot() +
  geom_polygon(data = world_map, aes(x = long, y = lat, group = group),
               fill = "gray90", color = "white", size = 0.1) +
  geom_curve(data = edges_geo %>% filter(trade_value > 50000),  # Solo flujos grandes
             aes(x = lon_from, y = lat_from, xend = lon_to, yend = lat_to,
                 alpha = trade_value),
             curvature = 0.2, color = "red", size = 0.5) +
  geom_point(data = country_coords, aes(x = lon, y = lat),
             color = "darkblue", size = 2) +
  coord_fixed(1.3) +
  theme_void() +
  labs(title = "Global Trade Network 2023")
```

---

## 9. APLICACIONES EMPÍRICAS

### 9.1 Pregunta 1: ¿Cómo afecta la posición de red (ND) al crecimiento económico?

**Hipótesis:** Países con alta dependencia de red (ND alto) tienen menor crecimiento.

**Modelo:**

```r
library(plm)

# Preparar datos
data_panel <- db %>%
  filter(year >= 2000, year <= 2023) %>%
  select(iso3, year, Y_pc_growth, ND, log_Y_pc, GFK_pct_gdp, Trade_pct_gdp) %>%
  filter(!is.na(Y_pc_growth), !is.na(ND))

pdata <- pdata.frame(data_panel, index = c("iso3", "year"))

# Fixed Effects
model_fe <- plm(
  Y_pc_growth ~ ND + log_Y_pc + GFK_pct_gdp + Trade_pct_gdp,
  data = pdata,
  model = "within",
  effect = "twoways"
)

# Resultados
coeftest(model_fe, vcov = vcovHC(model_fe, type = "HC1", cluster = "group"))
```

**Interpretación esperada:**
- Coeficiente ND < 0 (negativo y significativo)
- Un aumento de 0.1 en ND reduce crecimiento en ~0.5 pp
- Mecanismo: Marginación en redes limita acceso a tecnología, mercados, valor agregado

### 9.2 Pregunta 2: ¿Betweenness centrality protege contra shocks comerciales?

**Hipótesis:** Países con alto betweenness son más resilientes a caídas en el comercio global.

**Modelo:**

```r
# Crear variable shock (ej. COVID-19 2020)
data_shock <- db %>%
  filter(year >= 2015, year <= 2023) %>%
  mutate(
    covid_shock = ifelse(year == 2020, 1, 0),
    betweenness_high = ifelse(betweenness_norm > median(betweenness_norm, na.rm = TRUE), 1, 0)
  )

# Modelo DID (Difference-in-Differences)
model_shock <- plm(
  Y_pc_growth ~ covid_shock * betweenness_high + log_Y_pc + GFK_pct_gdp,
  data = pdata.frame(data_shock, index = c("iso3", "year")),
  model = "within",
  effect = "twoways"
)

# Coeficiente de interacción covid_shock:betweenness_high
# Esperado: Positivo (alto betweenness amortigua shock)
summary(model_shock)
```

### 9.3 Pregunta 3: ¿GVC backward participation aumenta vulnerabilidad?

**Hipótesis:** Alto GVC_Backward amplifica efectos de shocks en socios comerciales.

**Modelo:**

```r
# Crear variable shock_partner (ej. recesión en USA afecta a México)
data_gvc <- db %>%
  filter(year >= 2000, year <= 2023) %>%
  mutate(
    usa_growth = rep(usa_gdp_growth, times = 45),  # Repetir para todos los países
    gvc_backward_high = ifelse(GVC_Backward_Index > 0.25, 1, 0)
  )

# Modelo
model_gvc <- plm(
  Y_pc_growth ~ usa_growth * gvc_backward_high + log_Y_pc + GFK_pct_gdp,
  data = pdata.frame(data_gvc, index = c("iso3", "year")),
  model = "within",
  effect = "twoways"
)

# Coeficiente de interacción usa_growth:gvc_backward_high
# Esperado: Positivo (transmisión de shocks más fuerte cuando GVC_Backward alto)
summary(model_gvc)
```

### 9.4 Pregunta 4: ¿Evolución temporal de Network Dependency?

**Análisis descriptivo:**

```r
# Calcular ND promedio por grupo estructural y año
nd_evolution <- db %>%
  filter(year >= 2000, year <= 2023) %>%
  group_by(grupo_structural, year) %>%
  summarise(
    ND_mean = mean(ND, na.rm = TRUE),
    ND_sd = sd(ND, na.rm = TRUE),
    .groups = "drop"
  )

# Plot
ggplot(nd_evolution, aes(x = year, y = ND_mean, color = grupo_structural)) +
  geom_line(size = 1.2) +
  geom_ribbon(aes(ymin = ND_mean - ND_sd, ymax = ND_mean + ND_sd, fill = grupo_structural),
              alpha = 0.2) +
  labs(title = "Network Dependency Evolution by Structural Group (2000-2023)",
       y = "Network Dependency (ND)", x = "Year", color = "Group", fill = "Group") +
  scale_color_manual(values = c("Centro" = "#2ca02c", "Semiperiferia" = "#ff7f0e", "Periferia" = "#d62728")) +
  scale_fill_manual(values = c("Centro" = "#2ca02c", "Semiperiferia" = "#ff7f0e", "Periferia" = "#d62728")) +
  theme_minimal()
```

**Preguntas de investigación:**
- ¿Ha aumentado ND en periferia post-GFC 2008?
- ¿China redujo ND al ascender en jerarquía global?
- ¿COVID-19 2020 aumentó ND temporalmente por disrupciones?

### 9.5 Pregunta 5: ¿Qué países cambiaron posición de red?

**Análisis de movilidad:**

```r
# Comparar ND entre 2000 y 2023
mobility <- db %>%
  filter(year %in% c(2000, 2023)) %>%
  select(iso3, pais, year, ND, betweenness_norm, GVC_Backward_Index) %>%
  pivot_wider(names_from = year, values_from = c(ND, betweenness_norm, GVC_Backward_Index))

# Calcular cambio
mobility <- mobility %>%
  mutate(
    ND_change = ND_2023 - ND_2000,
    betweenness_change = betweenness_norm_2023 - betweenness_norm_2000,
    gvc_change = GVC_Backward_Index_2023 - GVC_Backward_Index_2000
  )

# Países con mayor reducción ND (mejora)
mobility %>%
  arrange(ND_change) %>%
  select(pais, ND_2000, ND_2023, ND_change, betweenness_change) %>%
  head(10)

# Países con mayor aumento ND (deterioro)
mobility %>%
  arrange(desc(ND_change)) %>%
  select(pais, ND_2000, ND_2023, ND_change, gvc_change) %>%
  head(10)
```

**Casos de estudio:**
- **China:** Reducción ND (ascenso a hub asiático, aumento betweenness)
- **México:** Aumento ND (integración NAFTA/USMCA, alto GVC_Backward)
- **Vietnam:** Aumento ND (integración GVC manufactura, maquilas asiáticas)

---

## 10. REFERENCIAS

### 10.1 Teoría de Redes y Dependencia

1. **Smith, D.A. & White, D.R. (1992).** "Structure and Dynamics of the Global Economy: Network Analysis of International Trade 1965-1980." *Social Forces*, 70(4), 857-893.

2. **Mahutga, M.C. (2006).** "The Persistence of Structural Inequality? A Network Analysis of International Trade, 1965-2000." *Social Forces*, 84(4), 1863-1889.

3. **Wallerstein, I. (1974).** *The Modern World-System I: Capitalist Agriculture and the Origins of the European World-Economy in the Sixteenth Century.* New York: Academic Press.

4. **Prebisch, R. (1950).** "The Economic Development of Latin America and its Principal Problems." *Economic Bulletin for Latin America*, 7, 1-22.

### 10.2 Métodos de Redes

5. **Borgatti, S.P. & Everett, M.G. (1999).** "Models of Core/Periphery Structures." *Social Networks*, 21(4), 375-395.

6. **Freeman, L.C. (1977).** "A Set of Measures of Centrality Based on Betweenness." *Sociometry*, 40(1), 35-41.

7. **Bonacich, P. (1987).** "Power and Centrality: A Family of Measures." *American Journal of Sociology*, 92(5), 1170-1182.

8. **Newman, M.E.J. (2010).** *Networks: An Introduction.* Oxford University Press.

### 10.3 Cadenas Globales de Valor

9. **Koopman, R., Wang, Z., & Wei, S.J. (2014).** "Tracing Value-Added and Double Counting in Gross Exports." *American Economic Review*, 104(2), 459-494.

10. **Gereffi, G. (1994).** "The Organization of Buyer-Driven Global Commodity Chains." In G. Gereffi & M. Korzeniewicz (Eds.), *Commodity Chains and Global Capitalism*. Westport: Praeger.

11. **Taglioni, D. & Winkler, D. (2016).** *Making Global Value Chains Work for Development.* World Bank.

### 10.4 Fuentes de Datos

12. **CEPII (2024).** BACI: International Trade Database at the Product-Level. http://cepii.fr/baci

13. **OECD (2024).** Trade in Value Added (TiVA) Database. https://oecd.org/sti/ind/tiva

14. **IMF (2024).** Direction of Trade Statistics (DOTS). https://data.imf.org/dots

### 10.5 Software

15. **Csardi, G. & Nepusz, T. (2006).** "The igraph Software Package for Complex Network Research." *InterJournal, Complex Systems*, 1695. https://igraph.org

16. **Pedersen, T.L. (2024).** ggraph: An Implementation of Grammar of Graphics for Graphs and Networks. https://ggraph.data-imaginist.com

---

**FIN DEL DOCUMENTO**

**Última actualización:** 30 de marzo de 2026
**Versión:** 1.0
**Autor:** Emiliano López
**Proyecto:** Dependency Lab 3.0
