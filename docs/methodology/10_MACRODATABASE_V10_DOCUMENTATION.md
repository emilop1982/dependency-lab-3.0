# MACRODATABASE V10 - DOCUMENTACIÓN COMPLETA

**Dependency Lab 3.0**
**Versión:** 10.0
**Fecha última actualización:** Marzo 2026
**Archivo:** `data/processed/MACRODATABASE_V10/MACRODATABASE_V10_with_SRO.csv`

---

## TABLA DE CONTENIDOS

1. [Resumen Ejecutivo](#1-resumen-ejecutivo)
2. [Estructura de la Base de Datos](#2-estructura-de-la-base-de-datos)
3. [Cobertura Geográfica y Temporal](#3-cobertura-geográfica-y-temporal)
4. [Diccionario de Variables](#4-diccionario-de-variables)
5. [Fuentes de Datos](#5-fuentes-de-datos)
6. [Guía de Uso](#6-guía-de-uso)
7. [Calidad de Datos y Datos Faltantes](#7-calidad-de-datos-y-datos-faltantes)
8. [Historia de Versiones](#8-historia-de-versiones)
9. [Referencias](#9-referencias)

---

## 1. RESUMEN EJECUTIVO

### 1.1 Descripción General

MACRODATABASE V10 es una base de datos panel longitudinal que consolida 65 años de datos macroeconómicos, estructurales, financieros, sociales y de dependencia estructural para 45 países (1960-2024). Esta base constituye el núcleo empírico del proyecto Dependency Lab 3.0, integrando los índices de dependencia estructural (SDI v1.5 y v2.0), jerarquía monetaria (CH), reproducción social (ESR v2), capacidad estatal (SMC) y el Observatorio de Investigación Estructural (SRO).

### 1.2 Características Principales

- **Observaciones totales:** 275,286 filas (país-año)
- **Variables:** 381 columnas
- **Países:** 45 economías (centro, semiperiferia, periferia)
- **Período temporal:** 1960-2024 (65 años)
- **Formato:** Panel no balanceado (cobertura variable por país y variable)
- **Estructura:** Datos país-año con identificadores ISO3

### 1.3 Novedades de V10

MACRODATABASE V10 representa una expansión significativa respecto a V9:

- **Integración de SRO:** 200+ variables del Structural Research Observatory para Vietnam, Indonesia y Malasia
- **Extensión temporal:** Datos actualizados hasta 2024
- **Cobertura SRO:** 26 dimensiones organizadas en 4 niveles (L1-L4) + 2 dimensiones suplementarias
- **Variables SRO agregadas:** Índices compuestos por dimensión (FoodSov, Health, Water, Digital, Energy, Transport, Demographics, Education, Innovation, Inequality, Labor, Urban, Environment, Gender, Migration)
- **Variables SRO desagregadas:** Indicadores individuales por cada sub-dimensión (180+ variables WDI/FAO)

### 1.4 Uso Principal

Esta base de datos permite:
- Análisis econométrico de dependencia estructural (panel data, fixed effects, GMM)
- Estudios comparativos entre SDI v1.5 y v2.0
- Investigación sobre jerarquía monetaria internacional (Currency Hierarchy)
- Análisis de reproducción social expandida (ESR v2)
- Evaluación de capacidad estatal mediadora (SMC)
- Estudios de caso profundos (SRO: VNM, IDN, MYS)
- Análisis de redes de dependencia comercial y financiera
- Investigación sobre trayectorias nacionales de desarrollo

---

## 2. ESTRUCTURA DE LA BASE DE DATOS

### 2.1 Formato y Organización

**Tipo de datos:** Panel data longitudinal (country-year)
**Formato archivo:** CSV (Comma-Separated Values)
**Encoding:** UTF-8
**Separador:** Coma (,)
**Decimal:** Punto (.)
**Missing values:** `NA` o celda vacía

### 2.2 Variables de Identificación

```
pais      : Nombre del país (español)
year      : Año de observación (1960-2024)
iso3      : Código ISO3 del país (identificador único)
id        : ID numérico país
id_orig   : ID original del país (V8)
id_r      : ID región
codigo_baci : Código BACI para datos comerciales
```

**Ejemplo de estructura:**

| pais      | year | iso3 | Y         | SDI_v2.0 | CH_index | ESR_v2 | SMC_index |
|-----------|------|------|-----------|----------|----------|--------|-----------|
| Argentina | 2023 | ARG  | 632185.3  | 0.456    | 0.234    | 0.678  | 0.512     |
| Brasil    | 2023 | BRA  | 2126809.5 | 0.423    | 0.289    | 0.645  | 0.534     |
| Chile     | 2023 | CHL  | 335533.1  | 0.389    | 0.312    | 0.712  | 0.489     |

### 2.3 Dimensiones de la Base

- **Filas (observaciones):** 275,286 país-año
- **Columnas (variables):** 381
- **Tamaño archivo:** ~180 MB
- **Memoria requerida:** ~250 MB en R/Python

---

## 3. COBERTURA GEOGRÁFICA Y TEMPORAL

### 3.1 Cobertura por País

**Total países:** 45

#### 3.1.1 Clasificación por Región

**América Latina y Caribe (14):**
- ARG (Argentina)
- BOL (Bolivia)
- BRA (Brasil)
- CHL (Chile)
- COL (Colombia)
- CRI (Costa Rica)
- DOM (República Dominicana)
- ECU (Ecuador)
- GTM (Guatemala)
- HND (Honduras)
- MEX (México)
- NIC (Nicaragua)
- PRY (Paraguay)
- PER (Perú)
- SLV (El Salvador)
- URY (Uruguay)
- VEN (Venezuela)

**Asia y Oceanía (8):**
- AUS (Australia)
- CHN (China)
- IDN (Indonesia)
- IND (India)
- JPN (Japón)
- KOR (Corea del Sur)
- MYS (Malasia)
- NZL (Nueva Zelanda)
- THA (Tailandia)
- VNM (Vietnam)

**Europa (15):**
- AUT (Austria)
- BEL (Bélgica)
- CHE (Suiza)
- DEU (Alemania)
- DNK (Dinamarca)
- ESP (España)
- FIN (Finlandia)
- FRA (Francia)
- GBR (Reino Unido)
- IRL (Irlanda)
- ITA (Italia)
- NLD (Países Bajos)
- NOR (Noruega)
- SWE (Suecia)

**América del Norte (2):**
- CAN (Canadá)
- USA (Estados Unidos)

**África (1):**
- ZAF (Sudáfrica)

#### 3.1.2 Clasificación por Nivel de Dependencia

**Países Centro (10):**
USA, GBR, DEU, FRA, JPN, CAN, AUS, NLD, CHE, SWE

**Países Semiperiferia (15):**
CHN, KOR, ITA, ESP, BRA, MEX, ARG, CHL, IND, ZAF, THA, MYS, COL, PER, VNM

**Países Periferia (20):**
BOL, PRY, NIC, HND, SLV, GTM, ECU, DOM, CRI, URY, VEN, IDN, y otros

### 3.2 Cobertura Temporal

**Período completo:** 1960-2024 (65 años)

**Cobertura por tipo de variable:**

| Categoría de Variable | Período Disponible | Observaciones |
|----------------------|-------------------|---------------|
| Variables macroeconómicas básicas (Y, C, GFK, X, M) | 1960-2024 | ~95% |
| Variables laborales (WS, L, PROD, ULC) | 1960-2024 | ~90% |
| Variables financieras (FDI, Portfolio, Debt) | 1970-2024 | ~85% |
| Variables de comercio (EXGR, VAX_IN, GVC) | 1995-2024 | ~75% |
| Variables de redes (degree, betweenness) | 1990-2024 | ~80% |
| SDI v1.5 | 1996-2023 | ~90% |
| **SDI v2.0** | **2000-2023** | **~90%** |
| CH (Currency Hierarchy) | 2000-2023 | ~85% |
| ESR v2 (Expanded Social Reproduction) | 2000-2023 | ~80% |
| SMC (State Mediating Capacity) | 2000-2023 | ~75% |
| **SRO (Structural Research Observatory)** | **1960-2024** | **Solo VNM, IDN, MYS** |

---

## 4. DICCIONARIO DE VARIABLES

### ORGANIZACIÓN DEL DICCIONARIO

Las 381 variables de MACRODATABASE V10 están organizadas en 15 categorías principales:

1. [Identificadores y Estructura (7 variables)](#41-identificadores-y-estructura)
2. [Variables Macroeconómicas Básicas (19 variables)](#42-variables-macroeconómicas-básicas)
3. [Variables Laborales y Productividad (11 variables)](#43-variables-laborales-y-productividad)
4. [Variables de Comercio Exterior (38 variables)](#44-variables-de-comercio-exterior)
5. [Variables Financieras Internacionales (12 variables)](#45-variables-financieras-internacionales)
6. [Variables de Redes de Dependencia (8 variables)](#46-variables-de-redes-de-dependencia)
7. [Índice de Dependencia Estructural - SDI (33 variables)](#47-índice-de-dependencia-estructural-sdi)
8. [Jerarquía Monetaria - CH (6 variables)](#48-jerarquía-monetaria-ch)
9. [Reproducción Social Expandida - ESR v2 (7 variables)](#49-reproducción-social-expandida-esr-v2)
10. [Capacidad Estatal Mediadora - SMC (7 variables)](#410-capacidad-estatal-mediadora-smc)
11. [Observatorio de Investigación Estructural - SRO Nivel 1 (28 dimensiones)](#411-sro-nivel-1-necesidades-básicas)
12. [SRO Nivel 2 (21 dimensiones)](#412-sro-nivel-2-infraestructura)
13. [SRO Nivel 3 (15 dimensiones)](#413-sro-nivel-3-desarrollo-capacidades)
14. [SRO Nivel 4 (14 dimensiones)](#414-sro-nivel-4-desafíos-estructurales)
15. [SRO Suplementarias y Variables Raw (180+ variables)](#415-sro-variables-raw)

---

### 4.1 IDENTIFICADORES Y ESTRUCTURA

| Variable | Descripción | Tipo | Rango/Formato | Fuente |
|----------|-------------|------|---------------|--------|
| `pais` | Nombre del país (español) | String | Texto | Manual |
| `year` | Año de observación | Integer | 1960-2024 | Manual |
| `iso3` | Código ISO3 del país | String | 3 caracteres | ISO |
| `id` | Identificador numérico del país | Integer | 1-45 | Manual |
| `id_orig` | ID original del país (V8) | Integer | Variable | V8 |
| `id_r` | Identificador de región | Integer | 1-5 | Manual |
| `codigo_baci` | Código país para base BACI | Integer | Variable | BACI |

**Notas:**
- `iso3` es el identificador principal para merge y análisis
- `year` es el identificador temporal
- La combinación `iso3 + year` es única (primary key)

---

### 4.2 VARIABLES MACROECONÓMICAS BÁSICAS

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `Y` | PIB nominal | Millones USD corrientes | > 0 | WDI |
| `C` | Consumo final | Millones USD corrientes | > 0 | WDI |
| `GFK` | Formación bruta de capital fijo | Millones USD corrientes | ≥ 0 | WDI |
| `X` | Exportaciones bienes y servicios | Millones USD corrientes | ≥ 0 | WDI |
| `M` | Importaciones bienes y servicios | Millones USD corrientes | ≥ 0 | WDI |
| `GLOBAL.Y` | PIB mundial | Trillones USD | > 0 | WDI |
| `SH_GLOBAL.Y` | Share del PIB país en PIB mundial | Porcentaje | 0-100 | Calculado |
| `BARAN` | Baran Ratio: (Y-WS-WD)/Y | Ratio | 0-1 | Calculado |
| `GFK_pct_gdp` | Inversión como % del PIB | Porcentaje | 0-100 | WDI |
| `Trade_pct_gdp` | (X+M)/Y × 100 | Porcentaje | 0-300+ | Calculado |
| `log_Y` | Logaritmo natural del PIB | Log | Variable | Calculado |
| `Y_pc` | PIB per cápita | USD corrientes | > 0 | WDI |
| `log_Y_pc` | Log PIB per cápita | Log | Variable | Calculado |
| `Y_pc_growth` | Crecimiento anual PIB pc | Porcentaje | -50 a +50 | Calculado |

**Transformaciones comunes:**
```r
# PIB per cápita
Y_pc = Y / Population

# Crecimiento
Y_pc_growth = ((Y_pc_t - Y_pc_{t-1}) / Y_pc_{t-1}) × 100

# Share global
SH_GLOBAL.Y = (Y / GLOBAL.Y) × 100

# Baran Ratio (surplus utilization)
BARAN = (Y - WS - WD) / Y
```

**Notas:**
- Todas las variables monetarias en USD corrientes
- Para análisis de series temporales, deflactar con GDP deflator (WDI)
- Valores extremos en pequeñas economías (revisar outliers)

---

### 4.3 VARIABLES LABORALES Y PRODUCTIVIDAD

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `WS` | Wage share (compensación asalariados) | % del PIB | 20-80 | WDI |
| `WS_original` | Wage share sin transformar | % del PIB | 20-80 | WDI |
| `WS_norm` | Wage share normalizado | Percentil | 0-1 | Calculado |
| `W` | Masa salarial total | Millones USD | > 0 | Calculado |
| `L` | Empleo total | Miles personas | > 0 | WDI |
| `AVERAGE_WAGE` | Salario promedio: W/L | USD anuales | > 0 | Calculado |
| `PROD` | Productividad laboral: Y/L | USD por trabajador | > 0 | Calculado |
| `PROD_norm` | Productividad normalizada | Percentil | 0-1 | Calculado |
| `ULC` | Unit Labor Cost: W/Y | Ratio | 0-1 | Calculado |
| `ULC_norm` | ULC normalizado | Percentil | 0-1 | Calculado |
| `RULC_US` | ULC relativo a USA | Ratio | 0-5 | Calculado |
| `RULC_CH` | ULC relativo a China | Ratio | 0-5 | Calculado |
| `ULC.US` | ULC directo vs USA | Ratio | Variable | Calculado |
| `ULC.CH` | ULC directo vs China | Ratio | Variable | Calculado |

**Fórmulas:**

```
Wage Share (WS) = (Compensación asalariados / PIB) × 100

Masa salarial (W) = WS × Y

Productividad (PROD) = Y / L

Unit Labor Cost (ULC) = W / Y = (WS × Y) / Y = WS

RULC_US = ULC_country / ULC_USA

Normalización:
WS_norm = percentile_rank(WS, por año)
```

**Notas:**
- WS es clave para distribución funcional del ingreso
- RULC mide competitividad laboral relativa
- ULC y WS son conceptualmente equivalentes en este contexto
- `WS_original` preserva valores pre-transformación

---

### 4.4 VARIABLES DE COMERCIO EXTERIOR

#### 4.4.1 Composición Tecnológica de Exportaciones

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `Expo_Prim` | Exportaciones primarias | Millones USD | ≥ 0 | BACI/UNCTAD |
| `Expo_BRes` | Exportaciones basadas en recursos | Millones USD | ≥ 0 | BACI/UNCTAD |
| `Expo_Low` | Exportaciones baja tecnología | Millones USD | ≥ 0 | BACI/UNCTAD |
| `Expo_MedHigh` | Exportaciones media-alta tecnología | Millones USD | ≥ 0 | BACI/UNCTAD |
| `Expo_High` | Exportaciones alta tecnología | Millones USD | ≥ 0 | BACI/UNCTAD |
| `Share_Prim` | % exportaciones primarias | Porcentaje | 0-100 | Calculado |
| `Share_BRes` | % exportaciones basadas en recursos | Porcentaje | 0-100 | Calculado |
| `Share_Low` | % exportaciones baja tecnología | Porcentaje | 0-100 | Calculado |
| `Share_MedHigh` | % exportaciones media-alta tecnología | Porcentaje | 0-100 | Calculado |
| `Share_High` | % exportaciones alta tecnología | Porcentaje | 0-100 | Calculado |
| `Share_Primary_norm` | Share primarias normalizado | Percentil | 0-1 | Calculado |
| `Share_High_norm` | Share alta tecnología normalizado | Percentil | 0-1 | Calculado |
| `Share_Prim_norm` | Share primarias normalizado (alt) | Percentil | 0-1 | Calculado |

**Suma de shares = 100%:**
```
Share_Prim + Share_BRes + Share_Low + Share_MedHigh + Share_High = 100
```

**Clasificación tecnológica basada en:** Lall (2000), UNCTAD

#### 4.4.2 Cadenas Globales de Valor (GVC)

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `EXGR_total` | Gross exports | Millones USD | ≥ 0 | OECD TiVA |
| `VAX_IN` | Valor agregado extranjero en exportaciones | Millones USD | ≥ 0 | OECD TiVA |
| `VAX_IN_norm` | VAX_IN normalizado | Percentil | 0-1 | Calculado |
| `DFD_FVA` | Demand Final Directa - Foreign Value Added | Millones USD | ≥ 0 | OECD TiVA |
| `DFD_FVA_norm` | DFD_FVA normalizado | Percentil | 0-1 | Calculado |
| `FFD_DVA` | Foreign Final Demand - Domestic Value Added | Millones USD | ≥ 0 | OECD TiVA |
| `FFD_DVA_norm` | FFD_DVA normalizado | Percentil | 0-1 | Calculado |
| `FFD_DVA_ratio` | FFD_DVA / Y | Ratio | 0-1 | Calculado |
| `FFD_DVA_ratio_norm` | FFD_DVA ratio normalizado | Percentil | 0-1 | Calculado |
| `VALU` | Valor agregado en exportaciones | Millones USD | ≥ 0 | OECD TiVA |
| `GVC_Backward_Index` | Backward GVC participation | Ratio | 0-1 | Calculado |
| `GVC_Backward_Index_norm` | GVC Backward normalizado | Percentil | 0-1 | Calculado |

**Fórmulas GVC:**

```
GVC Backward Participation = VAX_IN / EXGR_total

Interpretación:
- GVC_Backward_Index alto → Mayor integración "hacia atrás" en cadenas
- VAX_IN alto → Mayor dependencia de insumos importados para exportar
- FFD_DVA alto → Mayor valor agregado doméstico capturado en demanda extranjera
```

**Fuente:** OECD Trade in Value Added (TiVA) Database
**Cobertura:** 1995-2018 (actualización bianual de OECD)

#### 4.4.3 Valor Agregado por Sector

| Variable | Descripción | Unidades | Fuente |
|----------|-------------|----------|--------|
| `VALU_Based.on.Resources` | VA en sectores basados en recursos | Millones USD | TiVA |
| `VALU_High.Tech` | VA en sectores alta tecnología | Millones USD | TiVA |
| `VALU_Low.Tech` | VA en sectores baja tecnología | Millones USD | TiVA |
| `VALU_Medium.High.Tech` | VA en sectores media-alta tecnología | Millones USD | TiVA |
| `VALU_Medium.Low.Tech` | VA en sectores media-baja tecnología | Millones USD | TiVA |
| `VALU_Primary` | VA en sectores primarios | Millones USD | TiVA |
| `VALU_Services` | VA en servicios | Millones USD | TiVA |

#### 4.4.4 Uso Intermedio por Sector

| Variable | Descripción | Unidades | Fuente |
|----------|-------------|----------|--------|
| `TTL_INT_FNL_Based.on.Resources` | Uso intermedio recursos | Millones USD | TiVA |
| `TTL_INT_FNL_High.Tech` | Uso intermedio alta tecnología | Millones USD | TiVA |
| `TTL_INT_FNL_Low.Tech` | Uso intermedio baja tecnología | Millones USD | TiVA |
| `TTL_INT_FNL_Medium.High.Tech` | Uso intermedio media-alta tecnología | Millones USD | TiVA |
| `TTL_INT_FNL_Medium.Low.Tech` | Uso intermedio media-baja tecnología | Millones USD | TiVA |
| `TTL_INT_FNL_Primary` | Uso intermedio primarios | Millones USD | TiVA |
| `TTL_INT_FNL_Services` | Uso intermedio servicios | Millones USD | TiVA |

---

### 4.5 VARIABLES FINANCIERAS INTERNACIONALES

#### 4.5.1 Posición de Inversión Internacional

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `FDI.assets` | Inversión Extranjera Directa - Activos | Millones USD | ≥ 0 | IMF IIP |
| `FDI.liabilities` | Inversión Extranjera Directa - Pasivos | Millones USD | ≥ 0 | IMF IIP |
| `Portfolio.equity.assets` | Inversión de cartera (equity) - Activos | Millones USD | ≥ 0 | IMF IIP |
| `Portfolio.equity.liabilities` | Inversión de cartera (equity) - Pasivos | Millones USD | ≥ 0 | IMF IIP |
| `Debt.assets..portfolio.debt...other.investment.` | Deuda - Activos | Millones USD | ≥ 0 | IMF IIP |
| `Debt.liabilities..portfolio.debt...other.investment.` | Deuda - Pasivos | Millones USD | ≥ 0 | IMF IIP |
| `financial.derivatives..assets.` | Derivados financieros - Activos | Millones USD | ≥ 0 | IMF IIP |
| `financial.derivatives..liabilities.` | Derivados financieros - Pasivos | Millones USD | ≥ 0 | IMF IIP |
| `FX.Reserves.minus.gold` | Reservas internacionales (sin oro) | Millones USD | ≥ 0 | IMF IIP |
| `Total.assets.excl..gold` | Total activos externos (sin oro) | Millones USD | ≥ 0 | IMF IIP |
| `Total_Assets` | Total activos externos | Millones USD | ≥ 0 | Calculado |
| `Total_Liabilities` | Total pasivos externos | Millones USD | ≥ 0 | Calculado |
| `Net_Financial_Position` | Posición financiera neta: Assets - Liabilities | Millones USD | Variable | Calculado |

**Fórmulas:**

```
Total_Assets = FDI.assets + Portfolio.equity.assets +
               Debt.assets + financial.derivatives.assets +
               FX.Reserves.minus.gold

Total_Liabilities = FDI.liabilities + Portfolio.equity.liabilities +
                    Debt.liabilities + financial.derivatives.liabilities

Net_Financial_Position = Total_Assets - Total_Liabilities
```

**Interpretación:**
- `Net_Financial_Position > 0` → País acreedor neto
- `Net_Financial_Position < 0` → País deudor neto
- FDI.liabilities alto + Net_Financial_Position negativo → Alta dependencia financiera

#### 4.5.2 Ratios de Dependencia Financiera

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `FDI_ratio` | FDI.liabilities / Total_Liabilities | Ratio | 0-1 | Calculado |
| `FDI_ratio_norm` | FDI_ratio normalizado | Percentil | 0-1 | Calculado |
| `Portfolio_ratio` | Portfolio.equity.liabilities / Total_Liabilities | Ratio | 0-1 | Calculado |
| `Portfolio_ratio_norm` | Portfolio_ratio normalizado | Percentil | 0-1 | Calculado |
| `Debt_ratio` | Debt.liabilities / Total_Liabilities | Ratio | 0-1 | Calculado |
| `Debt_ratio_norm` | Debt_ratio normalizado | Percentil | 0-1 | Calculado |
| `Capital_Imports` | Total_Liabilities / Y | Ratio | 0-5+ | Calculado |
| `Capital_Imports_norm` | Capital_Imports normalizado | Percentil | 0-1 | Calculado |
| `capital_import_dependency` | Capital_Imports (alias) | Ratio | 0-5+ | Calculado |

**Notas:**
- Suma de ratios: `FDI_ratio + Portfolio_ratio + Debt_ratio ≈ 1`
- `Capital_Imports > 1` es común en economías emergentes
- Fuente: IMF International Investment Position (IIP)

---

### 4.6 VARIABLES DE REDES DE DEPENDENCIA

#### 4.6.1 Métricas de Centralidad

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `degree_out` | Out-degree (exportaciones) | Número socios | 0-44 | BACI |
| `degree_in` | In-degree (importaciones) | Número socios | 0-44 | BACI |
| `weighted_out` | Weighted out-degree | USD Millones | ≥ 0 | BACI |
| `weighted_in` | Weighted in-degree | USD Millones | ≥ 0 | BACI |
| `betweenness` | Betweenness centrality | Valor | 0-1 | Calculado |
| `betweenness_norm` | Betweenness normalizado | Percentil | 0-1 | Calculado |
| `closeness` | Closeness centrality | Valor | 0-1 | Calculado |

**Interpretación:**
- `degree_out/in`: Número de socios comerciales
- `weighted_out/in`: Volumen total de comercio con socios
- `betweenness`: Posición como intermediario en red comercial global
- `closeness`: Distancia promedio a otros nodos (proximidad)

**Redes construidas con:** Flujos comerciales bilaterales BACI (CEPII)

#### 4.6.2 Asimetrías de Red

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `Degree_Asymmetry` | (degree_in - degree_out) / (degree_in + degree_out) | Ratio | -1 a +1 | Calculado |
| `network_asymmetry_raw` | Asimetría de red (raw) | Valor | Variable | Calculado |
| `network_asymmetry_norm` | Asimetría de red normalizada | Percentil | 0-1 | Calculado |

**Fórmula:**

```
Degree_Asymmetry = (degree_in - degree_out) / (degree_in + degree_out)

Interpretación:
- Degree_Asymmetry > 0 → Más importaciones que exportaciones
- Degree_Asymmetry < 0 → Más exportaciones que importaciones
- Degree_Asymmetry = 0 → Balance comercial en número de socios
```

#### 4.6.3 Variables Estructurales

| Variable | Descripción | Tipo | Valores | Fuente |
|----------|-------------|------|---------|--------|
| `grupo_structural` | Clasificación estructural | Categórica | Centro/Semiperiferia/Periferia | Manual |
| `is_periphery` | Indicador país periférico | Binaria | 0/1 | Manual |

---

### 4.7 ÍNDICE DE DEPENDENCIA ESTRUCTURAL (SDI)

#### 4.7.1 SDI Versión 2.0 (Principal)

**IMPORTANTE:** SDI v2.0 es la versión oficial para Dependency Lab 3.0.

| Variable | Descripción | Unidades | Rango | Período | Metodología |
|----------|-------------|----------|-------|---------|-------------|
| `SDI_v2.0` | **Índice de Dependencia Estructural v2.0** | Índice | 0-1 | 2000-2023 | `docs/methodology/SDI_v2.0_METODOLOGIA_COMPLETE.md` |
| `CD` | **Commercial Dependency** | Subíndice | 0-1 | 2000-2023 | Min-Max normalizado |
| `FD_adj_v2` | **Financial Dependency (ajustado por CH)** | Subíndice | 0-1 | 2000-2023 | FD × (1 + 0.5×(1-CH)) |
| `PD` | **Productive Dependency** | Subíndice | 0-1 | 2000-2023 | Min-Max normalizado |
| `TD` | **Technological Dependency** | Subíndice | 0-1 | 2000-2023 | Min-Max normalizado |
| `ND` | **Network Dependency** | Subíndice | 0-1 | 2000-2023 | Min-Max normalizado |
| `DD_adj_v2` | **Distributive Dependency (ajustado por ESR)** | Subíndice | 0-1 | 2000-2023 | DD × (1 + 0.5×(1-ESR_v2)) |

**Fórmula SDI v2.0:**

```
SDI_v2.0 = (CD + FD_adj_v2 + PD + TD + ND + DD_adj_v2) / 6

Donde:
- FD_adj_v2 = FD × (1 + 0.5 × (1 - CH_index))
- DD_adj_v2 = DD × (1 + 0.5 × (1 - ESR_v2))
```

**Interpretación:**
- **0-0.30:** Dependencia baja (países centro)
- **0.30-0.50:** Dependencia media (semiperiferia)
- **0.50-1.00:** Dependencia alta (periferia)

**Diferencia clave con SDI v1.5:**
1. **FD y DD ajustadas:** CH modula FD, ESR_v2 modula DD
2. **CH y ESR son COMPLEMENTOS de SDI, no índices independientes**
3. Mejor captura de heterogeneidad Sur Global

#### 4.7.2 Dimensiones de SDI v2.0 - Detalle

**Commercial Dependency (CD):**

Componentes:
- `Share_Primary_norm`: % exportaciones primarias (normalizado)
- `trade_openness`: (X+M)/Y × 100

Variables raw:
- `CD_calc`: CD calculado
- `CD_old`: CD versión anterior (V1.5)

**Financial Dependency (FD_adj_v2):**

Componentes base (FD sin ajustar):
- `FDI.liabilities_norm`: Pasivos IED normalizados
- `Portfolio.equity.liabilities_norm`: Pasivos cartera normalizados
- `Debt.liabilities_norm`: Pasivos deuda normalizados
- `XR_norm`: Tipo de cambio normalizado (depreciación)
- `XR_volatility`: Volatilidad tipo de cambio
- `XR_CV`: Coeficiente de variación tipo de cambio
- `Total_Assets`, `Total_Liabilities`, `Net_Financial_Position`

Ajuste por CH:
```
FD_adj_v2 = FD × (1 + 0.5 × (1 - CH_index))

Interpretación:
- Si CH alto (moneda fuerte) → FD_adj_v2 < FD (dependencia financiera mitigada)
- Si CH bajo (moneda débil) → FD_adj_v2 > FD (dependencia financiera amplificada)
```

Variables:
- `FD_calc`: FD calculado (sin ajustar)
- `FD_old`: FD versión anterior
- `FD_old_backup`: Backup FD
- `FD_comp1`, `FD_comp2`, `FD_comp3`: Componentes FD
- `FD_comp1_norm`, `FD_comp2_norm`, `FD_comp3_norm`: Componentes normalizados

**Productive Dependency (PD):**

Componentes:
- `WS_norm`: Wage share normalizado (inverso: bajo WS → alta PD)
- `GFK_norm`: Inversión normalizada (inverso)
- `PROD_norm`: Productividad laboral normalizada (inverso)

Variables:
- `PD_calc`: PD calculado
- `PD_old`: PD versión anterior
- `WS_norm_PD`: WS para cálculo PD
- `GFK_ratio`: GFK/Y
- `GFK_ratio_norm`: Ratio normalizado

**Technological Dependency (TD):**

Componentes:
- `Share_High_norm`: % exportaciones alta tecnología (inverso)
- `VAX_IN_norm`: Valor agregado extranjero en exportaciones
- `DFD_FVA_norm`: Demand Final Directa FVA

Variables:
- `TD_calc`: TD calculado
- `TD_old`: TD versión anterior
- `tech_sectoral_bias_raw`: Sesgo sectorial tecnológico (raw)
- `tech_sectoral_bias_norm`: Sesgo sectorial normalizado

**Network Dependency (ND):**

Componentes:
- `GVC_Backward_Index_norm`: Participación backward en GVC
- `betweenness_norm`: Centralidad betweenness (inverso)
- `network_asymmetry_norm`: Asimetría de red

Variables:
- `ND_calc`: ND calculado
- `ND_old`: ND versión anterior
- `Betweenness`: Betweenness (raw, alias)

**Distributive Dependency (DD_adj_v2):**

Componentes base (DD sin ajustar):
- `WS_norm`: Wage share normalizado (inverso)
- `FFD_DVA_norm`: Foreign Final Demand DVA (inverso)
- `surplus_extraction`: Extracción de surplus

Ajuste por ESR:
```
DD_adj_v2 = DD × (1 + 0.5 × (1 - ESR_v2))

Interpretación:
- Si ESR alto (buena reproducción social) → DD_adj_v2 < DD (dependencia distributiva mitigada)
- Si ESR bajo (mala reproducción social) → DD_adj_v2 > DD (dependencia distributiva amplificada)
```

Variables:
- `DD_calc`: DD calculado (sin ajustar)
- `DD_old`: DD versión anterior
- `WS_norm_DD`: WS para cálculo DD
- `FFD_DVA_ratio`: FFD_DVA / Y
- `FFD_DVA_ratio_norm`: Ratio normalizado
- `surplus_extraction_raw`: Extracción surplus raw
- `surplus_extraction_norm`: Extracción surplus normalizada

#### 4.7.3 SDI Versión 1.5 (Referencia)

| Variable | Descripción | Unidades | Rango | Período | Nota |
|----------|-------------|----------|-------|---------|------|
| `SDI` | SDI versión 1.5 | Índice | 0-1 | 1996-2023 | Versión anterior, para comparación |
| `FD` | Financial Dependency (v1.5, sin ajustar) | Subíndice | 0-1 | 1996-2023 | Sin modulación CH |
| `DD` | Distributive Dependency (v1.5, sin ajustar) | Subíndice | 0-1 | 1996-2023 | Sin modulación ESR |

**IMPORTANTE:** Para análisis nuevos usar **SDI_v2.0**, no SDI v1.5.

---

### 4.8 JERARQUÍA MONETARIA (CH)

**IMPORTANTE:** CH (Currency Hierarchy) es un **COMPLEMENTO de SDI v2.0**, no un índice independiente. CH modula la dimensión Financial Dependency (FD).

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `CH_index` | **Currency Hierarchy Index** | Índice | 0-1 | Calculado |
| `CH_fc_debt_inverted` | Foreign-currency debt inverted | Índice | 0-1 | BIS |
| `CH_fc_debt_ratio` | Foreign-currency debt ratio | Ratio | 0-1 | BIS |
| `CH_sdr_weight` | SDR basket weight normalizado | Índice | 0-1 | IMF SDR |
| `CH_swap_access` | Central bank swap line access | Binario | 0/1 | Fed/ECB/BoJ |
| `CH_fx_reserves` | FX reserves share normalizado | Índice | 0-1 | IMF COFER |

**Fórmula CH:**

```
CH_index = (CH_fc_debt_inverted + CH_sdr_weight + CH_swap_access + CH_fx_reserves) / 4

Interpretación:
- CH alto (0.7-1.0) → Moneda fuerte (hegemónica): USD, EUR, JPY, GBP
- CH medio (0.4-0.7) → Moneda regional: CNY, KRW, AUD
- CH bajo (0.0-0.4) → Moneda subordinada: mayoría de países periféricos
```

**Rol en SDI v2.0:**

```
FD_adj_v2 = FD × (1 + 0.5 × (1 - CH_index))

Ejemplo:
- País con CH = 0.2 (moneda débil):
  FD_adj_v2 = FD × (1 + 0.5 × 0.8) = FD × 1.4 (dependencia financiera amplificada 40%)

- País con CH = 0.8 (moneda fuerte):
  FD_adj_v2 = FD × (1 + 0.5 × 0.2) = FD × 1.1 (dependencia financiera amplificada solo 10%)
```

**Fuentes:**
- Foreign-currency debt: BIS International Debt Securities
- SDR weight: IMF Special Drawing Rights basket
- Swap lines: Federal Reserve, ECB, Bank of Japan
- FX reserves: IMF Currency Composition of Foreign Exchange Reserves (COFER)

**Documentación completa:** `docs/methodology/CH_METHODOLOGY_COMPLETE.md`

---

### 4.9 REPRODUCCIÓN SOCIAL EXPANDIDA (ESR v2)

**IMPORTANTE:** ESR v2 (Expanded Social Reproduction v2) es un **COMPLEMENTO de SDI v2.0**, no un índice independiente. ESR v2 modula la dimensión Distributive Dependency (DD).

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `ESR_v2` | **Expanded Social Reproduction Index v2** | Índice | 0-1 | Calculado |
| `ESR_life_exp` | Life expectancy at birth | Años | 40-85 | WDI |
| `ESR_life_exp_norm` | Life expectancy normalizado | Índice | 0-1 | Calculado |
| `ESR_education_norm` | Education index normalizado | Índice | 0-1 | Calculado |
| `ESR_flfp_norm` | Female labor force participation normalizado | Índice | 0-1 | Calculado |
| `ESR_mmr_norm` | Maternal mortality ratio normalizado (inverted) | Índice | 0-1 | Calculado |
| `ESR_food_norm` | Food sovereignty normalizado | Índice | 0-1 | Calculado |

**Fórmula ESR v2:**

```
ESR_v2 = (ESR_life_exp_norm + ESR_education_norm + ESR_flfp_norm +
          ESR_mmr_norm + ESR_food_norm) / 5

Interpretación:
- ESR_v2 alto (0.7-1.0) → Buena reproducción social (países nórdicos, desarrollo social alto)
- ESR_v2 medio (0.4-0.7) → Reproducción social media (mayoría emergentes)
- ESR_v2 bajo (0.0-0.4) → Reproducción social precaria (países pobres)
```

**Componentes:**

1. **Life expectancy (ESR_life_exp_norm):**
   - Fuente: WDI (SP.DYN.LE00.IN)
   - Normalización: Min-Max

2. **Education (ESR_education_norm):**
   - Mean years of schooling (25+ años)
   - Fuente: Barro-Lee, UNESCO
   - Normalización: Min-Max

3. **Female Labor Force Participation (ESR_flfp_norm):**
   - Fuente: WDI (SL.TLF.CACT.FE.ZS)
   - Normalización: Min-Max

4. **Maternal Mortality Ratio (ESR_mmr_norm):**
   - Fuente: WDI (SH.STA.MMRT) - INVERTED
   - Normalización: 1 - MinMax(MMR) (menor mortalidad = mayor índice)

5. **Food Sovereignty (ESR_food_norm):**
   - Self-sufficiency ratio (producción/consumo cereales)
   - Fuente: FAO
   - Normalización: Min-Max

**Rol en SDI v2.0:**

```
DD_adj_v2 = DD × (1 + 0.5 × (1 - ESR_v2))

Ejemplo:
- País con ESR_v2 = 0.3 (reproducción social precaria):
  DD_adj_v2 = DD × (1 + 0.5 × 0.7) = DD × 1.35 (dependencia distributiva amplificada 35%)

- País con ESR_v2 = 0.8 (reproducción social buena):
  DD_adj_v2 = DD × (1 + 0.5 × 0.2) = DD × 1.1 (dependencia distributiva amplificada solo 10%)
```

**Diferencia ESR v1 vs v2:**
- **ESR v1:** Solo 3 componentes (life exp, education, health)
- **ESR v2:** 5 componentes (agrega FLFP y food sovereignty)
- Mejor captura dimensión de género y soberanía alimentaria

**Documentación completa:** `docs/methodology/04_ESR_v2_METODOLOGIA.md`

---

### 4.10 CAPACIDAD ESTATAL MEDIADORA (SMC)

**State Mediating Capacity (SMC)** mide la capacidad del Estado para mediar relaciones de dependencia mediante políticas industriales, controles de capital, regulación de inversión extranjera, y política monetaria autónoma.

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `SMC_index` | **State Mediating Capacity Index** | Índice | 0-1 | Calculado |
| `SMC_mva` | Manufacturing Value Added % GDP normalizado | Índice | 0-1 | WDI |
| `SMC_gfcf_public` | Public Gross Fixed Capital Formation % GDP normalizado | Índice | 0-1 | WDI |
| `SMC_kaopen` | Capital controls: 1 - KAOPEN | Índice | 0-1 | Chinn-Ito |
| `SMC_cbi` | Central Bank Independence inverted: 1 - CBI | Índice | 0-1 | Garriga |
| `SMC_fdi_regulation` | FDI Regulation Index normalizado | Índice | 0-1 | OECD |
| `SMC_monetary_sov` | Monetary Sovereignty | Índice | 0/0.8/1 | Manual |

**Fórmula SMC:**

```
SMC_index = (SMC_mva + SMC_gfcf_public + SMC_kaopen +
             SMC_cbi + SMC_fdi_regulation + SMC_monetary_sov) / 6

Interpretación:
- SMC alto (0.6-1.0) → Alta capacidad estatal (ej. China, Vietnam, Corea)
- SMC medio (0.4-0.6) → Capacidad estatal media (mayoría emergentes)
- SMC bajo (0.0-0.4) → Baja capacidad estatal (países liberalizados, dolarizados)
```

**Componentes detalle:**

1. **SMC_mva:** Manufacturing Value Added % GDP
   - Fuente: WDI (NV.IND.MANF.ZS)
   - Normalización: Percentil 5-95

2. **SMC_gfcf_public:** Public Investment % GDP
   - Fuente: WDI (NE.GDI.TOTL.ZS × share_public)
   - Normalización: Percentil 5-95

3. **SMC_kaopen:** Capital Account Openness inverted
   - Fuente: Chinn-Ito Database
   - Transformación: `SMC_kaopen = 1 - KAOPEN_norm`
   - Mayor control capital = mayor valor

4. **SMC_cbi:** Central Bank Independence inverted
   - Fuente: Garriga CBI Dataset
   - Transformación: `SMC_cbi = 1 - CBI`
   - Menor independencia BC = mayor autonomía política monetaria

5. **SMC_fdi_regulation:** FDI Regulation Index
   - Fuente: OECD FDI Regulatory Restrictiveness Index
   - Normalización: Min-Max
   - Mayor regulación IED = mayor valor

6. **SMC_monetary_sov:** Monetary Sovereignty
   - Valores:
     - `1.0`: Moneda propia con política monetaria autónoma
     - `0.8`: Eurozona (moneda compartida, política centralizada)
     - `0.0`: Dolarizado (sin política monetaria propia)
   - Codificación manual por país

**Hipótesis teórica:**

SMC **modera** el efecto de SDI sobre outcomes de desarrollo:

```
growth_it = β₁·SDI_it + β₂·SMC_it + β₃·(SDI_it × SMC_it) + controls + ε_it

H: β₃ > 0 (SMC atenúa efectos negativos de dependencia)
```

**Documentación completa:** `docs/methodology/05_SMC_METODOLOGIA.md`

---

### 4.11 SRO NIVEL 1: NECESIDADES BÁSICAS

**Structural Research Observatory (SRO)** es un sistema de monitoreo profundo de dimensiones estructurales para Vietnam (VNM), Indonesia (IDN) y Malasia (MYS). El Nivel 1 cubre necesidades básicas reproductivas.

**COBERTURA:** Solo VNM, IDN, MYS | **PERÍODO:** 1960-2024

#### 4.11.1 L1 - Soberanía Alimentaria (Food Sovereignty)

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `SRO_L1_FoodSov_AgriEmployment` | Agricultural employment index | Índice | 0-1 | Compuesto |
| `SRO_L1_FoodSov_ArableLand` | Arable land index | Índice | 0-1 | Compuesto |
| `SRO_L1_FoodSov_SelfSufficiency` | Food self-sufficiency index | Índice | 0-1 | Compuesto |
| `SRO_L1_FoodSov_SSR` | Self-Sufficiency Ratio (cereales) | Índice | 0-1 | FAO |

**Variables raw (26 indicadores):**
- `SRO_L1_FoodSov_AgriEmp_SL.AGR.EMPL.ZS`: Employment in agriculture % total
- `SRO_L1_FoodSov_AgriEmp_AG.LND.ARBL.HA.PC`: Arable land hectares per capita
- `SRO_L1_FoodSov_AgriEmp_SN.ITK.DEFC.ZS`: Prevalence of undernourishment
- `SRO_L1_FoodSov_AgriEmp_AG.YLD.CREL.KG`: Cereal yield kg/ha
- `SRO_L1_FoodSov_AgriEmp_SN.ITK.MSFI.ZS`: Prevalence moderate/severe food insecurity
- `SRO_L1_FoodSov_AgriEmp_AG.PRD.CREL.MT`: Cereal production MT
- `SRO_L1_FoodSov_AgriEmp_AG.PRD.CROP.XD`: Crop production index
- `SRO_L1_FoodSov_AgriEmp_AG.PRD.LVSK.XD`: Livestock production index
- `SRO_L1_FoodSov_AgriEmp_AG.CON.FERT.ZS`: Fertilizer consumption kg/ha
- `SRO_L1_FoodSov_AgriEmp_AG.CON.FERT.PT.ZS`: Fertilizer consumption nutrients kg/ha
- `SRO_L1_FoodSov_AgriEmp_ER.H2O.FWAG.ZS`: Agricultural freshwater withdrawal % total
- `SRO_L1_FoodSov_AgriEmp_NV.AGR.EMPL.KD`: Agriculture value added per worker
- `SRO_L1_FoodSov_AgriEmp_SL.AGR.EMPL.FE.ZS`: Female employment in agriculture %
- `SRO_L1_FoodSov_AgriEmp_SL.AGR.EMPL.MA.ZS`: Male employment in agriculture %
- `SRO_L1_FoodSov_AgriEmp_NV.AGR.TOTL.KD`: Agriculture value added constant USD
- `SRO_L1_FoodSov_AgriEmp_AG.LND.ARBL.ZS`: Arable land % land area
- `SRO_L1_FoodSov_AgriEmp_AG.LND.AGRI.ZS`: Agricultural land % land area
- `SRO_L1_FoodSov_AgriEmp_AG.LND.CROP.ZS`: Permanent cropland % land area
- `SRO_L1_FoodSov_AgriEmp_AG.LND.CREL.HA`: Cereal land hectares
- `SRO_L1_FoodSov_AgriEmp_AG.LND.FRST.ZS`: Forest area % land area
- `SRO_L1_FoodSov_AgriEmp_AG.PRD.FOOD.XD`: Food production index
- `SRO_L1_FoodSov_AgriEmp_TX.VAL.FOOD.ZS.UN`: Food exports % merchandise exports
- `SRO_L1_FoodSov_AgriEmp_TM.VAL.FOOD.ZS.UN`: Food imports % merchandise imports
- `SRO_L1_FoodSov_AgriEmp_NV.AGR.TOTL.ZS`: Agriculture value added % GDP

**Variables SSR - FAO (10 indicadores):**
- `SRO_L1_FoodSov_SSR_FAO_Production_Cereals`: Cereal production tonnes
- `SRO_L1_FoodSov_SSR_FAO_Domestic supply quantity_Ce`: Cereal domestic supply
- `SRO_L1_FoodSov_SSR_FAO_Import Quantity_Cereals`: Cereal imports tonnes
- `SRO_L1_FoodSov_SSR_FAO_Export Quantity_Cereals`: Cereal exports tonnes
- `SRO_L1_FoodSov_SSR_FAO_Production_Rice`: Rice production tonnes
- `SRO_L1_FoodSov_SSR_FAO_Domestic supply quantity_Ri`: Rice domestic supply
- `SRO_L1_FoodSov_SSR_FAO_Production`: Total food production
- `SRO_L1_FoodSov_SSR_FAO_Import Quantity`: Total food imports
- `SRO_L1_FoodSov_SSR_FAO_Export Quantity`: Total food exports
- `SRO_L1_FoodSov_SSR_FAO_Stock Variation`: Food stock changes

**Fórmula SSR:**
```
SSR = Production / (Production + Imports - Exports + Stock_Variation)

Interpretación:
- SSR > 1.0 → Superávit alimentario (excedente exportable)
- SSR = 1.0 → Autosuficiencia alimentaria
- SSR < 1.0 → Dependencia importaciones alimentos
```

#### 4.11.2 L1 - Sistema de Salud (Health System)

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `SRO_L1_Health_HealthExpGDP` | Health expenditure % GDP | Índice | 0-1 | Compuesto |
| `SRO_L1_Health_HospitalBeds` | Hospital beds per 1000 | Índice | 0-1 | Compuesto |
| `SRO_L1_Health_LifeExpectancy` | Life expectancy at birth | Índice | 0-1 | Compuesto |
| `SRO_L1_Health_Under5Mortality` | Under-5 mortality per 1000 | Índice | 0-1 | Compuesto (inverted) |

**Variables raw (17 indicadores):**
- `SRO_L1_Health_System_SP.DYN.LE00.IN`: Life expectancy at birth years
- `SRO_L1_Health_System_SH.DYN.MORT`: Mortality rate under-5 per 1000
- `SRO_L1_Health_System_SH.XPD.GHED.GD.ZS`: Government health expenditure % GDP
- `SRO_L1_Health_System_SH.MED.BEDS.ZS`: Hospital beds per 1000
- `SRO_L1_Health_System_SH.STA.MMRT`: Maternal mortality ratio per 100,000
- `SRO_L1_Health_System_SP.DYN.LE00.FE.IN`: Life expectancy female
- `SRO_L1_Health_System_SP.DYN.LE00.MA.IN`: Life expectancy male
- `SRO_L1_Health_System_SP.DYN.IMRT.IN`: Infant mortality per 1000
- `SRO_L1_Health_System_SH.STA.BRTC.ZS`: Births attended by skilled health %
- `SRO_L1_Health_System_SH.XPD.EHEX.CH.ZS`: External health expenditure % current health
- `SRO_L1_Health_System_SH.XPD.GHED.GE.ZS`: Government health expenditure % government expenditure
- `SRO_L1_Health_System_SH.MED.NUMW.P3`: Nurses and midwives per 1000
- `SRO_L1_Health_System_SH_UHC_SCI`: UHC service coverage index
- `SRO_L1_Health_System_SH.DYN.NMRT`: Neonatal mortality per 1000
- `SRO_L1_Health_System_SH.XPD.CHEX.GD.ZS`: Current health expenditure % GDP
- `SRO_L1_Health_System_SH.XPD.OOPC.CH.ZS`: Out-of-pocket health expenditure % current health
- `SRO_L1_Health_System_SH.MED.PHYS.ZS`: Physicians per 1000

#### 4.11.3 L1 - Agua y Saneamiento (Water & Sanitation)

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `SRO_L1_Water_SafeDrinkingWater` | Safe drinking water access index | Índice | 0-1 | Compuesto |
| `SRO_L1_Water_Sanitation` | Basic sanitation access index | Índice | 0-1 | Compuesto |

**Variables raw (13 indicadores):**
- `SRO_L1_Water_Sanitation_SH.H2O.SMDW.ZS`: Safely managed drinking water % population
- `SRO_L1_Water_Sanitation_SH.STA.WASH.P5`: Mortality rate wash-related per 100,000
- `SRO_L1_Water_Sanitation_SH.H2O.SMDW.RU.ZS`: Safely managed water rural %
- `SRO_L1_Water_Sanitation_SH.H2O.SMDW.UR.ZS`: Safely managed water urban %
- `SRO_L1_Water_Sanitation_SH.H2O.BASW.RU.ZS`: Basic water rural %
- `SRO_L1_Water_Sanitation_SH.H2O.BASW.UR.ZS`: Basic water urban %
- `SRO_L1_Water_Sanitation_ER.H2O.INTR.PC`: Renewable internal freshwater m3/capita
- `SRO_L1_Water_Sanitation_ER.H2O.FWST.ZS`: Freshwater withdrawal % internal resources
- `SRO_L1_Water_Sanitation_SH.STA.BASS.RU.ZS`: Basic sanitation rural %
- `SRO_L1_Water_Sanitation_SH.STA.BASS.UR.ZS`: Basic sanitation urban %
- `SRO_L1_Water_Sanitation_SH.STA.ODFC.ZS`: Open defecation % population
- `SRO_L1_Water_Sanitation_SH.H2O.BASW.ZS`: Basic water access % population
- `SRO_L1_Water_Sanitation_SH.STA.BASS.ZS`: Basic sanitation % population

---

### 4.12 SRO NIVEL 2: INFRAESTRUCTURA

**COBERTURA:** Solo VNM, IDN, MYS | **PERÍODO:** 1960-2024

#### 4.12.1 L2 - Infraestructura Digital

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `SRO_L2_Digital_InternetPenetrate` | Internet penetration index | Índice | 0-1 | Compuesto |
| `SRO_L2_Digital_MobileBroadband` | Mobile broadband subscriptions index | Índice | 0-1 | Compuesto |

**Variables raw (7 indicadores):**
- `SRO_L2_Digital_IT.NET.USER.ZS`: Internet users % population
- `SRO_L2_Digital_IT.CEL.SETS.P2`: Mobile cellular subscriptions per 100
- `SRO_L2_Digital_IT.NET.SECR.P6`: Secure internet servers per million
- `SRO_L2_Digital_IT.NET.USER.FE.ZS`: Internet users female % population
- `SRO_L2_Digital_IT.NET.USER.MA.ZS`: Internet users male % population
- `SRO_L2_Digital_IT.MLT.MAIN.P2`: Fixed telephone subscriptions per 100
- `SRO_L2_Digital_IT.NET.BBND.P2`: Fixed broadband subscriptions per 100

#### 4.12.2 L2 - Infraestructura Energética

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `SRO_L2_Energy_ElecConsumption` | Electric power consumption kWh per capita | Índice | 0-1 | Compuesto |
| `SRO_L2_Energy_Electrification` | Access to electricity % population | Índice | 0-1 | Compuesto |
| `SRO_L2_Energy_RenewableShare` | Renewable energy consumption % total | Índice | 0-1 | Compuesto |

**Variables raw (14 indicadores):**
- `SRO_L2_Energy_EG.ELC.ACCS.ZS`: Access to electricity % population
- `SRO_L2_Energy_EG.USE.ELEC.KH.PC`: Electric power consumption kWh per capita
- `SRO_L2_Energy_EG.FEC.RNEW.ZS`: Renewable energy consumption % final energy
- `SRO_L2_Energy_EG.ELC.ACCS.UR.ZS`: Access to electricity urban %
- `SRO_L2_Energy_EG.ELC.LOSS.ZS`: Electric power transmission losses % output
- `SRO_L2_Energy_EG.GDP.PUSE.KO.PP.KD`: Energy intensity GDP PPP
- `SRO_L2_Energy_EG.USE.COMM.FO.ZS`: Fossil fuel energy consumption % total
- `SRO_L2_Energy_EG.ELC.HYRO.ZS`: Electricity production hydro %
- `SRO_L2_Energy_EG.ELC.FOSL.ZS`: Electricity production fossil %
- `SRO_L2_Energy_EG.ELC.RNWX.ZS`: Electricity production renewable excl hydro %
- `SRO_L2_Energy_EG.ELC.RNEW.ZS`: Electricity production renewable total %
- `SRO_L2_Energy_EG.ELC.ACCS.RU.ZS`: Access to electricity rural %
- `SRO_L2_Energy_EG.USE.PCAP.KG.OE`: Energy use kg oil equivalent per capita
- `SRO_L2_Energy_EG.IMP.CONS.ZS`: Energy imports net % energy use

#### 4.12.3 L2 - Infraestructura de Transporte y Logística

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `SRO_L2_Transport_GFCF_GDP` | Transport infrastructure investment % GDP | Índice | 0-1 | Compuesto |
| `SRO_L2_Transport_LPI` | Logistics Performance Index | Índice | 0-1 | World Bank |
| `SRO_L2_Transport_RailDen` | Railway density km per 1000 km2 | Índice | 0-1 | Compuesto |
| `SRO_L2_Transport_RailRoadDensity` | Rail+road density combined | Índice | 0-1 | Compuesto |

**Variables raw (14 indicadores):**
- `SRO_L2_Transport_Logistics_LP.LPI.OVRL.XQ`: Logistics Performance Index overall
- `SRO_L2_Transport_Logistics_NE.GDI.FTOT.ZS`: Gross fixed capital formation transport % GDP
- `SRO_L2_Transport_Logistics_IS.RRS.TOTL.KM`: Rail lines total km
- `SRO_L2_Transport_Logistics_IS.RRS.GOOD.MT.K6`: Railways goods transported million ton-km
- `SRO_L2_Transport_Logistics_LP.LPI.CUST.XQ`: LPI customs
- `SRO_L2_Transport_Logistics_LP.LPI.LOGS.XQ`: LPI logistics quality
- `SRO_L2_Transport_Logistics_IS.RRS.PASG.KM`: Railways passengers carried million passenger-km
- `SRO_L2_Transport_Logistics_IS.SHP.GOOD.TU`: Container port traffic TEU
- `SRO_L2_Transport_Logistics_IS.SHP.GCNW.XQ`: Liner shipping connectivity index
- `SRO_L2_Transport_Logistics_IS.AIR.PSGR`: Air transport passengers
- `SRO_L2_Transport_Logistics_IS.AIR.GOOD.MT.K1`: Air transport freight million ton-km
- `SRO_L2_Transport_Logistics_NE.GDI.TOTL.ZS`: Gross fixed capital formation % GDP
- `SRO_L2_Transport_Logistics_NE.GDI.FTOT.CD`: Gross fixed capital formation current USD
- `SRO_L2_Transport_Logistics_LP.LPI.INFR.XQ`: LPI infrastructure

**Variables densidad (2 indicadores):**
- `SRO_L2_Transport_RailDen_IS.RRS.TOTL.KM`: Rail lines total km
- `SRO_L2_Transport_RailDen_AG.LND.TOTL.K2`: Land area km2

**Fórmula densidad:**
```
Railway_Density = IS.RRS.TOTL.KM / AG.LND.TOTL.K2 × 1000
```

---

### 4.13 SRO NIVEL 3: DESARROLLO DE CAPACIDADES

**COBERTURA:** Solo VNM, IDN, MYS | **PERÍODO:** 1960-2024

#### 4.13.1 L3 - Demografía

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `SRO_L3_Demo_Population` | Population dynamics index | Índice | 0-1 | Compuesto |

**Variables raw (10 indicadores):**
- `SRO_L3_Demographics_SP.POP.TOTL`: Population total
- `SRO_L3_Demographics_SP.POP.GROW`: Population growth annual %
- `SRO_L3_Demographics_SP.POP.DPND`: Age dependency ratio % working-age
- `SRO_L3_Demographics_SP.DYN.TFRT.IN`: Fertility rate total births per woman
- `SRO_L3_Demographics_SP.POP.0014.TO.ZS`: Population ages 0-14 % total
- `SRO_L3_Demographics_SP.POP.1564.TO.ZS`: Population ages 15-64 % total
- `SRO_L3_Demographics_SP.POP.65UP.TO.ZS`: Population ages 65+ % total
- `SRO_L3_Demographics_SL.TLF.TOTL.IN`: Labor force total
- `SRO_L3_Demographics_SP.POP.DPND.YG`: Age dependency ratio young % working-age
- `SRO_L3_Demographics_SP.POP.DPND.OL`: Age dependency ratio old % working-age

#### 4.13.2 L3 - Educación

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `SRO_L3_Edu_Enrollment` | School enrollment index | Índice | 0-1 | Compuesto |
| `SRO_L3_Edu_MeanYrsSchooling` | Mean years of schooling | Años | 0-15 | Barro-Lee |

**Variables raw (15 indicadores):**
- `SRO_L3_Education_SE.SEC.ENRR`: School enrollment secondary gross %
- `SRO_L3_Education_SE.TER.ENRR`: School enrollment tertiary gross %
- `SRO_L3_Education_SE.XPD.TOTL.GD.ZS`: Government expenditure education % GDP
- `SRO_L3_Education_mys`: Mean years of schooling
- `SRO_L3_Education_eys`: Expected years of schooling
- `SRO_L3_Education_SE.ADT.LITR.ZS`: Adult literacy rate % ages 15+
- `SRO_L3_Education_SE.XPD.TOTL.GB.ZS`: Government expenditure education % government expenditure
- `SRO_L3_Education_SE.SEC.CUAT.UP.ZS`: Educational attainment completed upper secondary % ages 25+
- `SRO_L3_Education_SE.TER.CUAT.BA.ZS`: Educational attainment completed bachelor's % ages 25+
- `SRO_L3_Education_SE.ENR.TERT.FM.ZS`: School enrollment tertiary female % male
- `SRO_L3_Education_SL.UEM.NEET.ZS`: Youth not in education employment training % ages 15-24
- `SRO_L3_Education_SE.PRM.ENRL.TC.ZS`: Pupil-teacher ratio primary
- `SRO_L3_Education_mys_f`: Mean years schooling female
- `SRO_L3_Education_mys_m`: Mean years schooling male
- `SRO_L3_Education_BAR.SCHL.25UP`: Average years of schooling ages 25+

#### 4.13.3 L3 - Innovación y Ciencia

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `SRO_L3_Innov_RandD` | Research and development index | Índice | 0-1 | Compuesto |
| `SRO_L3_Innov_SciPubPC_IP.JRN.ARTC.SC` | Scientific publications total | Número | ≥ 0 | WDI |
| `SRO_L3_Innov_SciPubPC_SP.POP.TOTL` | Population total (for per capita) | Millones | > 0 | WDI |

**Variables raw (10 indicadores):**
- `SRO_L3_Innovation_SP.POP.SCIE.RD.P6`: Researchers in R&D per million
- `SRO_L3_Innovation_GB.XPD.RSDV.GD.ZS`: R&D expenditure % GDP
- `SRO_L3_Innovation_IP.JRN.ARTC.SC`: Scientific and technical journal articles
- `SRO_L3_Innovation_IP.PAT.RESD`: Patent applications residents
- `SRO_L3_Innovation_SP.POP.TECH.RD.P6`: Technicians in R&D per million
- `SRO_L3_Innovation_IP.PAT.NRES`: Patent applications non-residents
- `SRO_L3_Innovation_TX.VAL.TECH.MF.ZS`: High-technology exports % manufactured exports
- `SRO_L3_Innovation_NV.MNF.TECH.ZS.UN`: Medium and high-tech manufacturing value added % manufacturing
- `SRO_L3_Innovation_HD.HCI.OVRL`: Human Capital Index

---

### 4.14 SRO NIVEL 4: DESAFÍOS ESTRUCTURALES

**COBERTURA:** Solo VNM, IDN, MYS | **PERÍODO:** 1960-2024

#### 4.14.1 L4 - Desigualdad y Pobreza

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `SRO_L4_Ineq_GiniPoverty` | Inequality and poverty index | Índice | 0-1 | Compuesto |

**Variables raw (9 indicadores):**
- `SRO_L4_Inequality_SI.POV.GINI`: Gini index
- `SRO_L4_Inequality_SI.DST.10TH.10`: Income share held by highest 10%
- `SRO_L4_Inequality_SI.DST.FRST.10`: Income share held by lowest 10%
- `SRO_L4_Inequality_SI.POV.DDAY`: Poverty headcount $2.15/day PPP %
- `SRO_L4_Inequality_SI.POV.LMIC`: Poverty headcount $3.65/day PPP %
- `SRO_L4_Inequality_SI.DST.05TH.20`: Income share held by highest 20%
- `SRO_L4_Inequality_SI.DST.FRST.20`: Income share held by lowest 20%
- `SRO_L4_Inequality_SI.POV.MPUN`: Multidimensional poverty headcount %
- `SRO_L4_Inequality_SI.POV.NAHC`: Poverty headcount national poverty line %

#### 4.14.2 L4 - Mercado Laboral

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `SRO_L4_Labor_Informal` | Labor informality index | Índice | 0-1 | Compuesto |

**Variables raw (10 indicadores):**
- `SRO_L4_Labor_Market_SL.EMP.VULN.ZS`: Vulnerable employment % total employment
- `SRO_L4_Labor_Market_SL.EMP.SELF.ZS`: Self-employed % total employment
- `SRO_L4_Labor_Market_per_allsp.cov_pop_tot`: Social protection coverage % population
- `SRO_L4_Labor_Market_SL.TLF.CACT.ZS`: Labor force participation rate %
- `SRO_L4_Labor_Market_SL.EMP.WORK.ZS`: Employers % employment
- `SRO_L4_Labor_Market_SL.FAM.WORK.ZS`: Contributing family workers % employment
- `SRO_L4_Labor_Market_SL.EMP.VULN.FE.ZS`: Vulnerable employment female %
- `SRO_L4_Labor_Market_SL.UEM.1524.ZS`: Unemployment youth ages 15-24 %
- `SRO_L4_Labor_Market_per_si_allsi.cov_pop_tot`: Social insurance coverage % population
- `SRO_L4_Labor_Market_SL.UEM.TOTL.ZS`: Unemployment total % labor force

#### 4.14.3 L4 - Urbanización y Vivienda

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `SRO_L4_Urban_Slum` | Urban slum population index | Índice | 0-1 | Compuesto (inverted) |

**Variables raw (7 indicadores):**
- `SRO_L4_Urban_Housing_SP.URB.TOTL.IN.ZS`: Urban population % total
- `SRO_L4_Urban_Housing_SP.URB.GROW`: Urban population growth annual %
- `SRO_L4_Urban_Housing_EN.POP.SLUM.UR.ZS`: Population living in slums % urban
- `SRO_L4_Urban_Housing_EN.URB.LCTY.UR.ZS`: Population in largest city % urban
- `SRO_L4_Urban_Housing_SP.URB.TOTL`: Urban population total
- `SRO_L4_Urban_Housing_SP.RUR.TOTL.ZS`: Rural population % total
- `SRO_L4_Urban_Housing_SP.RUR.TOTL.ZG`: Rural population growth annual %

---

### 4.15 SRO VARIABLES SUPLEMENTARIAS

**COBERTURA:** Solo VNM, IDN, MYS | **PERÍODO:** 1960-2024

#### 4.15.1 Dimensiones Suplementarias

| Variable | Descripción | Unidades | Rango | Fuente |
|----------|-------------|----------|-------|--------|
| `SRO_Sup_Environment` | Environmental sustainability index | Índice | 0-1 | Compuesto |
| `SRO_Sup_Gender` | Gender equality index | Índice | 0-1 | Compuesto |

**Variables Environment (2 indicadores):**
- `SRO_Sup_Environment_EN.ATM.PM25.MC.M3`: PM2.5 air pollution mean annual exposure
- `SRO_Sup_Environment_EN.GHG.CO2.PC.CE.AR5`: CO2 emissions tonnes per capita

**Variables Gender (4 indicadores):**
- `SRO_Sup_Gender_SL.TLF.CACT.FE.ZS`: Female labor force participation rate %
- `SRO_Sup_Gender_SG.GEN.PARL.ZS`: Women in parliament % seats
- `SRO_Sup_Gender_SG.LAW.INDX`: Women Business and Law Index
- `SRO_Sup_Gender_gii`: Gender Inequality Index (UNDP)

#### 4.15.2 Migración

| Variable | Descripción | Unidades | Fuente |
|----------|-------------|----------|--------|
| `SRO_Sup_Migration` | Migration index | Índice | Compuesto |
| `SRO_Sup_Migration_SM.POP.NETM` | Net migration | Número | WDI |
| `SRO_Sup_Migration_BX.TRF.PWKR.DT.GD.ZS` | Personal remittances % GDP | Porcentaje | WDI |

---

## 5. FUENTES DE DATOS

### 5.1 Fuentes Principales

| Fuente | Acrónimo | Variables | Cobertura | URL |
|--------|----------|-----------|-----------|-----|
| World Bank World Development Indicators | WDI | ~150 | 1960-2024 | data.worldbank.org |
| OECD Trade in Value Added | TiVA | 38 | 1995-2018 | oecd.org/sti/ind/tiva |
| IMF International Investment Position | IIP | 12 | 1970-2024 | data.imf.org |
| CEPII BACI | BACI | Trade flows | 1995-2023 | cepii.fr/baci |
| IMF Special Drawing Rights | SDR | 2 | 2000-2024 | imf.org/sdr |
| Bank for International Settlements | BIS | 2 | 2000-2024 | bis.org |
| Federal Reserve Swap Lines | Fed | 1 | 2000-2024 | federalreserve.gov |
| IMF COFER | COFER | 1 | 2000-2024 | data.imf.org/cofer |
| Chinn-Ito KAOPEN | Chinn-Ito | 1 | 1970-2023 | web.pdx.edu/~ito/kaopen |
| Garriga CBI Dataset | Garriga | 1 | 1970-2023 | academics.hamilton.edu/garriga |
| OECD FDI Regulatory Restrictiveness | OECD FDI | 1 | 2000-2023 | oecd.org/investment/fdi |
| FAO Food Balance Sheets | FAO | 10 | 1960-2024 | fao.org/faostat |
| Barro-Lee Educational Attainment | Barro-Lee | 3 | 1950-2020 | barrolee.com |
| UNCTAD Trade Classification | UNCTAD | Trade tech | 1995-2023 | unctad.org |

### 5.2 Variables por Fuente

**World Development Indicators (WDI):** ~150 variables
- Variables macroeconómicas (Y, C, GFK, X, M)
- Variables laborales (WS, L)
- Variables educación (enrollment, literacy)
- Variables salud (life expectancy, mortality, health expenditure)
- Variables infraestructura (electricity, water, sanitation, internet)
- Variables energía (consumption, renewable share)
- Variables transporte (LPI, rail, ports, air)
- Variables demografía (population, fertility, age structure)
- Variables pobreza y desigualdad (Gini, poverty headcount)
- Variables laborales (unemployment, informality, participation)
- Variables urbanas (urbanization, slums)
- Variables ambientales (CO2, PM2.5)
- Variables género (FLFP, women in parliament)

**OECD TiVA:** 38 variables
- Gross exports, VAX_IN, DFD_FVA, FFD_DVA
- VALU por sector (7 sectores)
- TTL_INT_FNL por sector (7 sectores)
- Backward GVC participation

**IMF IIP:** 12 variables
- FDI assets/liabilities
- Portfolio equity assets/liabilities
- Debt assets/liabilities
- Derivatives assets/liabilities
- FX reserves

**BACI:** Trade flows + network metrics
- Exportaciones bilaterales por producto
- Importaciones bilaterales por producto
- Network centrality metrics (degree, betweenness, closeness)

**Calculadas:** ~100 variables
- Todos los índices (SDI, CH, ESR, SMC, SRO)
- Ratios y normalizaciones
- Tasas de crecimiento
- Interacciones

---

## 6. GUÍA DE USO

### 6.1 Cargar Base de Datos en R

```r
library(readr)
library(dplyr)

# Cargar MACRODATABASE V10
db <- read_csv("data/processed/MACRODATABASE_V10/MACRODATABASE_V10_with_SRO.csv")

# Verificar estructura
dim(db)          # 275,286 × 381
head(db)         # Primeras observaciones
names(db)        # Lista de variables

# Filtrar período específico
db_recent <- db %>% filter(year >= 2000, year <= 2023)

# Filtrar países específicos
db_latam <- db %>% filter(iso3 %in% c("ARG", "BRA", "CHL", "COL", "MEX"))

# Filtrar SRO countries
db_sro <- db %>% filter(iso3 %in% c("VNM", "IDN", "MYS"))
```

### 6.2 Análisis Econométrico Panel Data

```r
library(plm)
library(lmtest)
library(sandwich)

# Preparar datos panel
data_panel <- db %>%
  filter(year >= 2000, year <= 2023) %>%
  select(iso3, year, Y_pc_growth = Y_pc_growth, SDI = SDI_v2.0,
         log_Y_pc, GFK_pct_gdp, Trade_pct_gdp) %>%
  filter(!is.na(Y_pc_growth), !is.na(SDI))

# Convertir a panel data
pdata <- pdata.frame(data_panel, index = c("iso3", "year"))

# Estimar modelo Fixed Effects
model_fe <- plm(
  Y_pc_growth ~ SDI + log_Y_pc + GFK_pct_gdp + Trade_pct_gdp,
  data = pdata,
  model = "within",
  effect = "twoways"  # Country + Year FE
)

# Errores estándar cluster-robust
coeftest(model_fe, vcov = vcovHC(model_fe, type = "HC1", cluster = "group"))

# Resumen
summary(model_fe)
```

### 6.3 Modelo con Interacción (SMC modera SDI)

```r
# Estandarizar variables para interacción
data_int <- data_panel %>%
  mutate(
    SDI_std = (SDI - mean(SDI, na.rm = TRUE)) / sd(SDI, na.rm = TRUE),
    SMC_std = (SMC_index - mean(SMC_index, na.rm = TRUE)) / sd(SMC_index, na.rm = TRUE)
  )

pdata_int <- pdata.frame(data_int, index = c("iso3", "year"))

# Modelo con interacción
model_int <- plm(
  Y_pc_growth ~ SDI_std * SMC_std + log_Y_pc + GFK_pct_gdp,
  data = pdata_int,
  model = "within",
  effect = "twoways"
)

# Efectos marginales
beta_sdi <- coef(model_int)["SDI_std"]
beta_interaction <- coef(model_int)["SDI_std:SMC_std"]

# Evaluar en diferentes niveles de SMC
smc_levels <- c(-1, 0, 1)  # Low, Medium, High
for (smc in smc_levels) {
  marginal <- beta_sdi + beta_interaction * smc
  cat(sprintf("SMC = %+d SD: ∂growth/∂SDI = %.4f\n", smc, marginal))
}
```

### 6.4 Análisis de Serie Temporal (un país)

```r
library(zoo)
library(forecast)

# Serie temporal Argentina
arg_ts <- db %>%
  filter(iso3 == "ARG") %>%
  arrange(year) %>%
  select(year, SDI_v2.0, Y_pc, CH_index, ESR_v2, SMC_index)

# Plot evolución SDI
library(ggplot2)
ggplot(arg_ts, aes(x = year, y = SDI_v2.0)) +
  geom_line(size = 1.2, color = "darkred") +
  labs(title = "Argentina: Evolución SDI v2.0 (2000-2023)",
       x = "Año", y = "SDI v2.0") +
  theme_minimal()
```

### 6.5 Análisis SRO (casos profundos)

```r
# Filtrar países SRO
sro_data <- db %>%
  filter(iso3 %in% c("VNM", "IDN", "MYS"),
         year >= 1990) %>%
  select(iso3, pais, year,
         # Nivel 1
         SRO_L1_FoodSov_AgriEmployment,
         SRO_L1_FoodSov_SSR,
         SRO_L1_Health_LifeExpectancy,
         SRO_L1_Water_SafeDrinkingWater,
         # Nivel 2
         SRO_L2_Digital_InternetPenetrate,
         SRO_L2_Energy_Electrification,
         SRO_L2_Transport_LPI,
         # Nivel 3
         SRO_L3_Edu_Enrollment,
         SRO_L3_Innov_RandD,
         # Nivel 4
         SRO_L4_Ineq_GiniPoverty,
         SRO_L4_Labor_Informal,
         SRO_L4_Urban_Slum)

# Comparar trayectorias
library(tidyr)
sro_long <- sro_data %>%
  select(iso3, year, SRO_L1_FoodSov_SSR) %>%
  pivot_wider(names_from = iso3, values_from = SRO_L1_FoodSov_SSR)

# Plot
ggplot(sro_data, aes(x = year, y = SRO_L1_FoodSov_SSR, color = pais)) +
  geom_line(size = 1.2) +
  labs(title = "Food Self-Sufficiency: VNM vs IDN vs MYS",
       x = "Year", y = "SSR Index") +
  theme_minimal()
```

### 6.6 Comparar SDI v1.5 vs v2.0

```r
# Comparación versiones SDI
comparison <- db %>%
  filter(year >= 2000, year <= 2023) %>%
  select(iso3, pais, year, SDI_v1.5 = SDI, SDI_v2.0,
         FD_old, FD_adj_v2, DD_old, DD_adj_v2,
         CH_index, ESR_v2) %>%
  mutate(
    diff_SDI = SDI_v2.0 - SDI_v1.5,
    diff_FD = FD_adj_v2 - FD_old,
    diff_DD = DD_adj_v2 - DD_old
  )

# Correlación versiones
cor(comparison$SDI_v1.5, comparison$SDI_v2.0, use = "complete.obs")

# Países con mayor diferencia
top_diffs <- comparison %>%
  filter(year == 2023) %>%
  arrange(desc(abs(diff_SDI))) %>%
  head(10)

print(top_diffs)
```

### 6.7 Cargar Base de Datos en Python

```python
import pandas as pd
import numpy as np

# Cargar MACRODATABASE V10
db = pd.read_csv("data/processed/MACRODATABASE_V10/MACRODATABASE_V10_with_SRO.csv")

# Verificar estructura
print(db.shape)  # (275286, 381)
print(db.head())
print(db.columns)

# Filtrar
db_recent = db[(db['year'] >= 2000) & (db['year'] <= 2023)]
db_latam = db[db['iso3'].isin(['ARG', 'BRA', 'CHL', 'COL', 'MEX'])]
db_sro = db[db['iso3'].isin(['VNM', 'IDN', 'MYS'])]
```

### 6.8 Análisis Panel Data en Python

```python
from linearmodels import PanelOLS
import statsmodels.api as sm

# Preparar datos
data_panel = db[['iso3', 'year', 'Y_pc_growth', 'SDI_v2.0',
                  'log_Y_pc', 'GFK_pct_gdp', 'Trade_pct_gdp']].dropna()

# Set multi-index
data_panel = data_panel.set_index(['iso3', 'year'])

# Fixed Effects model
model = PanelOLS(
    dependent=data_panel['Y_pc_growth'],
    exog=sm.add_constant(data_panel[['SDI_v2.0', 'log_Y_pc',
                                      'GFK_pct_gdp', 'Trade_pct_gdp']]),
    entity_effects=True,
    time_effects=True
)

result = model.fit(cov_type='clustered', cluster_entity=True)
print(result)
```

---

## 7. CALIDAD DE DATOS Y DATOS FALTANTES

### 7.1 Patrones de Datos Faltantes por Categoría

| Categoría | Cobertura Promedio | Observaciones |
|-----------|-------------------|---------------|
| Variables macroeconómicas (Y, C, GFK, X, M) | 95% | Alta cobertura desde 1960 |
| Variables laborales (WS, L, PROD) | 90% | Algunos gaps en países pequeños años 60-70 |
| Variables financieras (IIP) | 85% | Cobertura desde 1970, mejora post-1990 |
| Variables comercio (TiVA) | 75% | Solo 1995-2018, actualización bianual OECD |
| Variables redes | 80% | Depende disponibilidad BACI |
| SDI v1.5 | 90% | 1996-2023 |
| SDI v2.0 | 90% | 2000-2023 (período oficial) |
| CH | 85% | 2000-2023, mejor cobertura centro/semiperiferia |
| ESR v2 | 80% | 2000-2023, gaps en componentes específicos (MMR, food) |
| SMC | 75% | 2000-2023, KAOPEN y CBI tienen gaps |
| SRO | 60-90% | Solo VNM, IDN, MYS; varía por nivel y dimensión |

### 7.2 Datos Faltantes por País (SDI v2.0)

**Alta cobertura (>95%):** USA, GBR, DEU, FRA, JPN, CAN, AUS, ITA, ESP, NLD, SWE

**Cobertura media (80-95%):** CHN, BRA, MEX, ARG, CHL, KOR, IND, ZAF, COL, PER

**Cobertura baja (<80%):** BOL, PRY, NIC, HND, SLV, GTM (gaps en variables financieras y GVC)

### 7.3 Recomendaciones Manejo Datos Faltantes

**Para análisis panel data:**

```r
# 1. Filtrar período con mejor cobertura
data_clean <- db %>%
  filter(year >= 2000, year <= 2023) %>%
  select(iso3, year, variables_clave) %>%
  na.omit()  # Listwise deletion

# 2. Imputación lineal (series temporales)
library(zoo)
data_imputed <- db %>%
  group_by(iso3) %>%
  arrange(year) %>%
  mutate(SDI_v2.0 = na.approx(SDI_v2.0, na.rm = FALSE)) %>%
  ungroup()

# 3. Panel balanceado (solo países con cobertura completa)
data_balanced <- db %>%
  filter(year >= 2000, year <= 2023) %>%
  group_by(iso3) %>%
  filter(sum(!is.na(SDI_v2.0)) == 24) %>%  # 24 años completos
  ungroup()
```

**Advertencias:**
- NO imputar variables índice (SDI, CH, ESR, SMC, SRO) - usar observaciones reales
- NO extrapolar valores fuera del período de cobertura
- Reportar siempre N efectivo en regresiones
- Considerar sesgo de selección al usar listwise deletion

### 7.4 Verificación de Calidad

```r
# Función verificar cobertura
check_coverage <- function(data, var) {
  data %>%
    group_by(iso3) %>%
    summarise(
      obs_total = n(),
      obs_disponibles = sum(!is.na(!!sym(var))),
      pct_cobertura = obs_disponibles / obs_total * 100
    ) %>%
    arrange(desc(pct_cobertura))
}

# Ejemplo
check_coverage(db, "SDI_v2.0")
check_coverage(db, "SMC_index")
```

---

## 8. HISTORIA DE VERSIONES

### 8.1 MACRODATABASE V8 (Base)

**Período:** Hasta 2022
**Variables:** ~120
**Países:** 45

Contenido:
- Variables macroeconómicas básicas (WDI)
- Variables laborales (WS, ULC, PROD)
- Variables comercio (BACI, TiVA)
- Variables financieras (IMF IIP)
- Variables redes (BACI-derived)
- SDI v1.5 (6 dimensiones sin ajustar)
- BARAN ratio

**Archivo:** `scripts/SDI-Lopez-2025/01_data/raw/MACRODATABASE_V8_OFFICIAL.csv`

### 8.2 MACRODATABASE V9

**Período:** 2000-2023
**Variables:** ~170
**Países:** 45

**Novedades V9:**
- **SDI v2.0** con FD y DD ajustadas
- **CH index** + 5 componentes internos
- **ESR v2** + 6 componentes internos
- **SMC index** + 6 componentes

**Fórmulas V9:**
```
SDI_v2.0 = (CD + FD_adj_v2 + PD + TD + ND + DD_adj_v2) / 6

FD_adj_v2 = FD × (1 + 0.5 × (1 - CH_index))
DD_adj_v2 = DD × (1 + 0.5 × (1 - ESR_v2))
```

**Script consolidación:** `scripts/06_consolidate_MACRODATABASE_V9.R`
**Script integración SMC:** `scripts/07_integrate_SMC_in_V9.R`
**Archivo:** `data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv`

### 8.3 MACRODATABASE V10 (Actual)

**Período:** 1960-2024
**Variables:** 381
**Países:** 45

**Novedades V10:**
- **SRO (Structural Research Observatory):** 200+ variables para VNM, IDN, MYS
- **4 niveles SRO:**
  - L1: Necesidades básicas (Food, Health, Water)
  - L2: Infraestructura (Digital, Energy, Transport)
  - L3: Desarrollo capacidades (Demographics, Education, Innovation)
  - L4: Desafíos estructurales (Inequality, Labor, Urban)
- **Dimensiones suplementarias:** Environment, Gender, Migration
- **Variables raw:** 180+ indicadores WDI/FAO desagregados por dimensión SRO
- **Extensión temporal:** Datos actualizados hasta 2024

**Scripts:**
- Integración SRO: `scripts/00_data_extraction/SRO/05_integrate_SRO_with_MACRODATABASE.R`
- Limpieza V10: `scripts/00_data_extraction/SRO/06_clean_MACRODATABASE_V10.R`

**Archivo:** `data/processed/MACRODATABASE_V10/MACRODATABASE_V10_with_SRO.csv`
**Metadata SRO:** `data/processed/MACRODATABASE_V10/MACRODATABASE_V10_SRO_variables_metadata.csv`

### 8.4 Comparación Versiones

| Característica | V8 | V9 | V10 |
|----------------|----|----|-----|
| Variables | 120 | 170 | 381 |
| Países | 45 | 45 | 45 |
| Período | -2022 | 2000-2023 | 1960-2024 |
| SDI versión | v1.5 | v2.0 | v2.0 |
| CH integrado | No | Sí | Sí |
| ESR integrado | No | Sí (v2) | Sí (v2) |
| SMC integrado | No | Sí | Sí |
| SRO integrado | No | No | **Sí** |
| Casos profundos | No | No | **VNM, IDN, MYS** |

---

## 9. REFERENCIAS

### 9.1 Bases de Datos

1. **World Bank (2024).** World Development Indicators. The World Bank Group. https://data.worldbank.org

2. **OECD (2024).** Trade in Value Added (TiVA) Database. OECD Publishing. https://oecd.org/sti/ind/tiva

3. **IMF (2024).** International Investment Position Database. International Monetary Fund. https://data.imf.org

4. **CEPII (2024).** BACI: International Trade Database at the Product-Level. http://cepii.fr/baci

5. **IMF (2024).** Special Drawing Rights (SDR) Basket. https://imf.org/sdr

6. **BIS (2024).** International Debt Securities Statistics. Bank for International Settlements. https://bis.org

7. **Chinn, M.D. & Ito, H. (2023).** A New Measure of Financial Openness. Journal of Comparative Policy Analysis. https://web.pdx.edu/~ito/kaopen

8. **Garriga, A.C. (2023).** Central Bank Independence in the World: A New Dataset. International Interactions. https://academics.hamilton.edu/government/garriga

9. **OECD (2024).** FDI Regulatory Restrictiveness Index. OECD Investment Division. https://oecd.org/investment/fdi

10. **FAO (2024).** FAOSTAT Food Balance Sheets. Food and Agriculture Organization. https://fao.org/faostat

11. **Barro, R.J. & Lee, J.W. (2020).** A New Data Set of Educational Attainment in the World, 1950-2010. http://barrolee.com

### 9.2 Metodologías

12. **López, E. (2025).** "SDI v2.0 Methodology: Integrating Currency Hierarchy and Expanded Social Reproduction." Dependency Lab 3.0 Technical Report. `docs/methodology/SDI_v2.0_METODOLOGIA_COMPLETE.md`

13. **López, E. (2025).** "Currency Hierarchy Index: Measuring Monetary Subordination in the International System." Dependency Lab 3.0 Technical Report. `docs/methodology/CH_METHODOLOGY_COMPLETE.md`

14. **López, E. (2025).** "Expanded Social Reproduction Index v2: Incorporating Gender and Food Sovereignty." Dependency Lab 3.0 Technical Report. `docs/methodology/04_ESR_v2_METODOLOGIA.md`

15. **López, E. (2025).** "State Mediating Capacity Index: Measuring State Autonomy to Regulate Dependency." Dependency Lab 3.0 Technical Report. `docs/methodology/05_SMC_METODOLOGIA.md`

16. **López, E. (2025).** "Structural Research Observatory (SRO): Deep Case Studies for Vietnam, Indonesia and Malaysia." Dependency Lab 3.0 Technical Report. `docs/methodology/06_SRO_METODOLOGIA.md`

### 9.3 Clasificaciones

17. **Lall, S. (2000).** "The Technological Structure and Performance of Developing Country Manufactured Exports, 1985-98." Oxford Development Studies, 28(3), 337-369.

18. **UNCTAD (2024).** Classification of Exports by Technological Intensity. https://unctad.org

---

## APÉNDICE A: LISTA COMPLETA DE PAÍSES

| ISO3 | País | Región | Grupo Estructural | SRO |
|------|------|--------|-------------------|-----|
| ARG | Argentina | América Latina | Semiperiferia | No |
| AUS | Australia | Oceanía | Centro | No |
| AUT | Austria | Europa | Centro | No |
| BEL | Bélgica | Europa | Centro | No |
| BOL | Bolivia | América Latina | Periferia | No |
| BRA | Brasil | América Latina | Semiperiferia | No |
| CAN | Canadá | América del Norte | Centro | No |
| CHE | Suiza | Europa | Centro | No |
| CHL | Chile | América Latina | Semiperiferia | No |
| CHN | China | Asia | Semiperiferia | No |
| COL | Colombia | América Latina | Semiperiferia | No |
| CRI | Costa Rica | América Latina | Periferia | No |
| DEU | Alemania | Europa | Centro | No |
| DNK | Dinamarca | Europa | Centro | No |
| DOM | República Dominicana | América Latina | Periferia | No |
| ECU | Ecuador | América Latina | Periferia | No |
| ESP | España | Europa | Semiperiferia | No |
| FIN | Finlandia | Europa | Centro | No |
| FRA | Francia | Europa | Centro | No |
| GBR | Reino Unido | Europa | Centro | No |
| GTM | Guatemala | América Latina | Periferia | No |
| HND | Honduras | América Latina | Periferia | No |
| **IDN** | **Indonesia** | **Asia** | **Semiperiferia** | **Sí** |
| IND | India | Asia | Semiperiferia | No |
| IRL | Irlanda | Europa | Centro | No |
| ITA | Italia | Europa | Semiperiferia | No |
| JPN | Japón | Asia | Centro | No |
| KOR | Corea del Sur | Asia | Semiperiferia | No |
| MEX | México | América Latina | Semiperiferia | No |
| **MYS** | **Malasia** | **Asia** | **Semiperiferia** | **Sí** |
| NIC | Nicaragua | América Latina | Periferia | No |
| NLD | Países Bajos | Europa | Centro | No |
| NOR | Noruega | Europa | Centro | No |
| NZL | Nueva Zelanda | Oceanía | Centro | No |
| PER | Perú | América Latina | Semiperiferia | No |
| PRY | Paraguay | América Latina | Periferia | No |
| SLV | El Salvador | América Latina | Periferia | No |
| SWE | Suecia | Europa | Centro | No |
| THA | Tailandia | Asia | Semiperiferia | No |
| URY | Uruguay | América Latina | Periferia | No |
| USA | Estados Unidos | América del Norte | Centro | No |
| VEN | Venezuela | América Latina | Periferia | No |
| **VNM** | **Vietnam** | **Asia** | **Semiperiferia** | **Sí** |
| ZAF | Sudáfrica | África | Semiperiferia | No |

**Total países:** 45
**Países con SRO:** 3 (VNM, IDN, MYS)
**Centro:** 16 | **Semiperiferia:** 15 | **Periferia:** 14

---

## APÉNDICE B: ESTRUCTURA DE ARCHIVOS

```
Dependency_Lab_3.0/
├── data/
│   └── processed/
│       ├── MACRODATABASE_V9/
│       │   ├── MACRODATABASE_V9_OFFICIAL.csv
│       │   └── DICTIONARY_V9_NEW_VARIABLES.csv
│       └── MACRODATABASE_V10/
│           ├── MACRODATABASE_V10_with_SRO.csv  ← ARCHIVO PRINCIPAL
│           ├── MACRODATABASE_V10_with_SRO_BACKUP.csv
│           └── MACRODATABASE_V10_SRO_variables_metadata.csv
│
├── scripts/
│   ├── 06_consolidate_MACRODATABASE_V9.R
│   ├── 07_integrate_SMC_in_V9.R
│   └── 00_data_extraction/
│       └── SRO/
│           ├── 05_integrate_SRO_with_MACRODATABASE.R
│           └── 06_clean_MACRODATABASE_V10.R
│
└── docs/
    └── methodology/
        ├── 10_MACRODATABASE_V10_DOCUMENTATION.md  ← ESTE DOCUMENTO
        ├── SDI_v2.0_METODOLOGIA_COMPLETE.md
        ├── CH_METHODOLOGY_COMPLETE.md
        ├── 04_ESR_v2_METODOLOGIA.md
        ├── 05_SMC_METODOLOGIA.md
        └── 06_SRO_METODOLOGIA.md
```

---

## APÉNDICE C: PREGUNTAS FRECUENTES (FAQ)

### C.1 ¿Cuál es la diferencia entre SDI v1.5 y SDI v2.0?

**SDI v1.5:**
- 6 dimensiones: CD, FD, PD, TD, ND, DD
- FD y DD sin ajustar
- Período: 1996-2023

**SDI v2.0 (OFICIAL):**
- 6 dimensiones: CD, **FD_adj_v2**, PD, TD, ND, **DD_adj_v2**
- **FD ajustada por CH** (Currency Hierarchy)
- **DD ajustada por ESR_v2** (Expanded Social Reproduction)
- **CH y ESR son COMPLEMENTOS de SDI, no índices independientes**
- Período: 2000-2023
- Mayor heterogeneidad Sur Global capturada

**Usar SDI v2.0 para análisis nuevos.**

### C.2 ¿CH y ESR son índices independientes o parte de SDI?

**IMPORTANTE:** CH y ESR son **COMPLEMENTOS DE SDI v2.0**, no índices independientes.

- **CH modula FD:** Países con monedas débiles (CH bajo) tienen dependencia financiera amplificada
- **ESR modula DD:** Países con mala reproducción social (ESR bajo) tienen dependencia distributiva amplificada

**Fórmulas:**
```
FD_adj_v2 = FD × (1 + 0.5 × (1 - CH_index))
DD_adj_v2 = DD × (1 + 0.5 × (1 - ESR_v2))
```

**No calcular promedios independientes de CH o ESR** - su rol es ajustar SDI.

### C.3 ¿Qué países tienen datos SRO?

**Solo 3 países:** Vietnam (VNM), Indonesia (IDN), Malasia (MYS)

**Período:** 1960-2024
**Variables:** 200+ (dimensiones agregadas + indicators raw)
**Niveles:** 4 (L1-L4) + 2 suplementarias

Otros países tienen `NA` en todas las variables SRO.

### C.4 ¿Cómo manejar datos faltantes en análisis panel?

**Opciones:**

1. **Listwise deletion (complete cases):**
   ```r
   data_clean <- data %>% na.omit()
   ```
   - Pro: Simple
   - Contra: Pérdida de observaciones

2. **Filtrar período alta cobertura:**
   ```r
   data_clean <- data %>% filter(year >= 2000, year <= 2023)
   ```

3. **Imputación lineal (solo series temporales continuas):**
   ```r
   data <- data %>%
     group_by(iso3) %>%
     mutate(var = na.approx(var, na.rm = FALSE))
   ```
   - **NO imputar índices (SDI, CH, ESR, SMC, SRO)**

4. **Panel balanceado:**
   ```r
   data_balanced <- data %>%
     group_by(iso3) %>%
     filter(n() == 24)  # 24 años completos
   ```

### C.5 ¿Cómo calcular tasas de crecimiento?

```r
library(dplyr)

data <- data %>%
  arrange(iso3, year) %>%
  group_by(iso3) %>%
  mutate(
    Y_pc_growth = (Y_pc / lag(Y_pc) - 1) * 100,
    SDI_change = SDI_v2.0 - lag(SDI_v2.0)
  ) %>%
  ungroup()
```

### C.6 ¿Dónde encuentro documentación de cada índice?

- **SDI v2.0:** `docs/methodology/SDI_v2.0_METODOLOGIA_COMPLETE.md`
- **CH:** `docs/methodology/CH_METHODOLOGY_COMPLETE.md`
- **ESR v2:** `docs/methodology/04_ESR_v2_METODOLOGIA.md`
- **SMC:** `docs/methodology/05_SMC_METODOLOGIA.md`
- **SRO:** `docs/methodology/06_SRO_METODOLOGIA.md`
- **Econometría:** `docs/methodology/08_ECONOMETRIC_ANALYSIS_METODOLOGIA.md`
- **Aplicaciones:** `docs/methodology/09_ECONOMETRIC_APPLICATIONS_DEPENDENCY.md`

### C.7 ¿Cómo citar esta base de datos?

**Citación sugerida:**

> López, E. (2026). MACRODATABASE V10: A Longitudinal Panel Database for Structural Dependency Analysis (1960-2024). Dependency Lab 3.0, Technical Report. https://github.com/your-repo/dependency-lab-3.0

---

**FIN DEL DOCUMENTO**

**Última actualización:** 30 de marzo de 2026
**Versión:** 1.0
**Autor:** Emiliano López
**Contacto:** [your-email]
**Proyecto:** Dependency Lab 3.0
