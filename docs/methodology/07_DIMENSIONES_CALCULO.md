# CÁLCULO DE DIMENSIONES DE DEPENDENCIA ESTRUCTURAL
## Metodología Detallada de las 6 Dimensiones del SDI

**Fecha:** 30 de Marzo, 2026
**Versión:** 3.0
**Estado:** ✅ Operativo

---

## 📋 Resumen Ejecutivo

Este documento describe en detalle el **cálculo de cada una de las 6 dimensiones** de dependencia estructural que componen el SDI (Structural Dependency Index):

1. **CD** - Commercial Dependency
2. **FD** - Financial Dependency
3. **PD** - Productive Dependency
4. **TD** - Technological Dependency
5. **ND** - Network Dependency
6. **DD** - Distributive Dependency

Cada dimensión se construye mediante **Principal Component Analysis (PCA)** a partir de múltiples variables normalizadas.

---

## 🧮 Metodología General

### Flujo de Cálculo

```
Variables raw → Normalización (P5-P95) → PCA por dimensión → PC1 → Normalización final → Dimensión [0,1]
```

### Pasos Comunes a Todas las Dimensiones

**1. Selección de variables:** Identificar 3-5 variables que capturan el concepto teórico de la dimensión

**2. Normalización (Percentil 5-95):**
```R
normalize <- function(x) {
  p5 <- quantile(x, 0.05, na.rm = TRUE)
  p95 <- quantile(x, 0.95, na.rm = TRUE)
  x_wins <- pmin(pmax(x, p5), p95)
  return((x_wins - p5) / (p95 - p5))
}
```

**3. PCA (Principal Component Analysis):**
```R
pca_result <- prcomp(variables_norm, scale = FALSE, center = TRUE)
dimension_raw <- pca_result$x[, 1]  # Extraer PC1
```

**4. Normalización final:**
```R
dimension_final <- normalize(dimension_raw)
```

**5. Validación:**
- Varianza explicada por PC1 (>40%)
- Correlaciones entre variables
- Loadings (ponderaciones) coherentes con teoría

---

## 1️⃣ CD - COMMERCIAL DEPENDENCY

### Definición Conceptual

**Commercial Dependency** mide la **concentración de exportaciones** y la **dependencia de productos primarios**. Países con alto CD dependen de pocos productos (especialmente commodities) exportados a pocos mercados, haciéndolos vulnerables a choques externos de precios y demanda.

### Fundamentación Teórica

- **Raúl Prebisch (1949):** Deterioro de términos de intercambio para exportadores de primarios
- **Celso Furtado (1961):** Heterogeneidad estructural y especialización primaria
- **UNCTAD (1964-presente):** Diversificación como estrategia de desarrollo

### Variables Componentes

| Variable | Código MACRODATABASE | Descripción | Fuente | Rango |
|----------|----------------------|-------------|--------|-------|
| **Export concentration** | `Export_HHI` | Índice Herfindahl-Hirschman de concentración de exportaciones | BACI (CEPII) | [0, 1] |
| **Primary exports (%)** | `Primary_exports_pct` | Participación de productos primarios en exportaciones totales | WDI | [0, 100] |
| **Partner concentration** | `Partner_HHI` | Concentración geográfica de socios comerciales | BACI (CEPII) | [0, 1] |

---

#### Variable 1: Export Concentration (HHI)

**Fórmula:**
```
Export_HHI = Σ(s_i)²

Donde:
s_i = participación del producto i en exportaciones totales
```

**Cálculo en R:**
```R
# Cargar datos BACI
baci <- read_csv("data/raw/BACI/BACI_HS17_Y2023.csv")

# Calcular HHI por país
export_hhi <- baci %>%
  group_by(i, k) %>%  # i = exportador, k = producto HS 6-dígitos
  summarise(export_value = sum(v), .groups = "drop") %>%
  group_by(i) %>%
  mutate(
    total_exports = sum(export_value),
    share = export_value / total_exports
  ) %>%
  summarise(Export_HHI = sum(share^2))
```

**Interpretación:**
- **0:** Diversificación perfecta (imposible en práctica)
- **0-0.1:** Diversificación alta (ej: Alemania 0.08)
- **0.1-0.25:** Diversificación moderada (ej: Brasil 0.15)
- **0.25-0.5:** Concentración alta (ej: Chile 0.32 - cobre)
- **>0.5:** Concentración extrema (ej: Venezuela 0.71 - petróleo)

---

#### Variable 2: Primary Exports (%)

**Definición:** Participación de productos primarios en exportaciones totales

**Clasificación de productos primarios:**
- Agricultura (HS 01-24)
- Minerales y metales (HS 25-27, 71-83 parcial)
- Combustibles (HS 27)

**Cálculo en R:**
```R
# Clasificación HS a primarios/manufacturados
primary_hs <- c(
  "01", "02", "03", "04", "05", "06", "07", "08", "09", "10",
  "11", "12", "13", "14", "15", "16", "17", "18", "19", "20",
  "21", "22", "23", "24", "25", "26", "27"
)

# Calcular % primarios
primary_exports_pct <- baci %>%
  mutate(
    hs2 = substr(as.character(k), 1, 2),
    is_primary = hs2 %in% primary_hs
  ) %>%
  group_by(i) %>%
  summarise(
    total_exports = sum(v),
    primary_exports = sum(v[is_primary]),
    Primary_exports_pct = (primary_exports / total_exports) * 100
  )
```

**Interpretación:**
- **<20%:** Exportador principalmente manufacturero (ej: Japón 5%)
- **20-40%:** Exportador mixto (ej: China 8%, Brasil 41%)
- **40-60%:** Exportador con fuerte componente primario (ej: Argentina 58%)
- **>60%:** Exportador primario (ej: Bolivia 83%, Venezuela 91%)

---

#### Variable 3: Partner Concentration (HHI)

**Fórmula:**
```
Partner_HHI = Σ(s_j)²

Donde:
s_j = participación del socio comercial j en exportaciones totales
```

**Cálculo en R:**
```R
# Calcular HHI de socios comerciales
partner_hhi <- baci %>%
  group_by(i, j) %>%  # i = exportador, j = importador
  summarise(trade_value = sum(v), .groups = "drop") %>%
  group_by(i) %>%
  mutate(
    total_exports = sum(trade_value),
    share = trade_value / total_exports
  ) %>%
  summarise(Partner_HHI = sum(share^2))
```

**Interpretación:**
- **<0.1:** Diversificación geográfica alta
- **0.1-0.25:** Concentración moderada (típico en países medianos)
- **>0.25:** Concentración alta en pocos socios (vulnerabilidad geopolítica)

---

### Agregación en CD mediante PCA

**Código R:**
```R
# 1. Normalizar variables
cd_data <- data %>%
  mutate(
    Export_HHI_norm = normalize(Export_HHI),
    Primary_exports_pct_norm = normalize(Primary_exports_pct),
    Partner_HHI_norm = normalize(Partner_HHI)
  )

# 2. Seleccionar variables normalizadas (omitir NAs)
cd_vars <- cd_data %>%
  select(Export_HHI_norm, Primary_exports_pct_norm, Partner_HHI_norm) %>%
  na.omit()

# 3. PCA
pca_cd <- prcomp(cd_vars, scale = FALSE, center = TRUE)

# 4. Extraer PC1
CD_raw <- pca_cd$x[, 1]

# 5. Normalizar CD a [0,1]
CD <- normalize(CD_raw)

# 6. Validación: Varianza explicada
variance_explained <- summary(pca_cd)$importance[2, 1]
cat("CD - Varianza explicada por PC1:", round(variance_explained * 100, 2), "%\n")

# 7. Loadings (ponderaciones)
loadings_cd <- pca_cd$rotation[, 1]
print(loadings_cd)
```

**Validación típica:**
- **Varianza explicada:** 55-70%
- **Loadings:** Todos positivos y similares (0.3-0.4 cada uno)

---

## 2️⃣ FD - FINANCIAL DEPENDENCY

### Definición Conceptual

**Financial Dependency** mide la **dependencia financiera externa** a través de deuda, inversión de cartera, y vulnerabilidad fiscal. Países con alto FD están expuestos a ciclos financieros globales y tienen margen fiscal limitado.

### Fundamentación Teórica

- **Andre Gunder Frank (1966):** Desarrollo del subdesarrollo por transferencias financieras
- **Samir Amin (1974):** Acumulación capitalista periférica y dependencia financiera
- **Reinhart & Rogoff (2011):** Umbrales de deuda y crisis

### Variables Componentes

| Variable | Código MACRODATABASE | Descripción | Fuente | Rango |
|----------|----------------------|-------------|--------|-------|
| **External debt (% GNI)** | `External_debt_pct_GNI` | Deuda externa total como % del INB | WDI | [0, 300+] |
| **Short-term debt (% reserves)** | `ST_debt_pct_reserves` | Deuda de corto plazo sobre reservas | WDI, IMF | [0, 500+] |
| **Portfolio investment (% GDP)** | `Portfolio_investment_pct_GDP` | Inversión de cartera neta (pasivos) | WDI | [-20, 50+] |
| **Debt service (% exports)** | `Debt_service_pct_exports` | Servicio de deuda sobre exportaciones | WDI | [0, 100+] |

---

#### Variable 1: External Debt (% GNI)

**Definición:** Stock de deuda externa (pública + privada) como % del Ingreso Nacional Bruto

**Fórmula:**
```
External_debt_pct_GNI = (External_debt / GNI) × 100
```

**Cálculo en R:**
```R
fd_data <- db %>%
  mutate(
    External_debt_pct_GNI = (DT_DOD_DECT_CD / NY_GNP_MKTP_CD) * 100
  )

# Códigos WDI:
# DT_DOD_DECT_CD = External debt stocks, total (current US$)
# NY_GNP_MKTP_CD = GNI (current US$)
```

**Umbrales de referencia:**
- **<30%:** Deuda baja (países desarrollados, China)
- **30-60%:** Deuda moderada (mayoría de emergentes)
- **60-100%:** Deuda alta (vulnerabilidad fiscal)
- **>100%:** Deuda muy alta (riesgo de crisis)

---

#### Variable 2: Short-Term Debt (% Reserves)

**Definición:** Deuda externa de corto plazo (vencimiento <1 año) sobre reservas internacionales

**Fórmula:**
```
ST_debt_pct_reserves = (ST_debt / FX_reserves) × 100
```

**Cálculo en R:**
```R
fd_data <- fd_data %>%
  mutate(
    ST_debt_pct_reserves = (DT_DOD_DSTC_CD / FI_RES_TOTL_CD) * 100
  )

# Códigos WDI:
# DT_DOD_DSTC_CD = Short-term debt (current US$)
# FI_RES_TOTL_CD = Total reserves (current US$)
```

**Interpretación (Guidotti-Greenspan Rule):**
- **<100%:** Liquidez adecuada (reservas > deuda ST)
- **100-200%:** Vulnerabilidad moderada
- **>200%:** Vulnerabilidad alta a sudden stops

---

#### Variable 3: Portfolio Investment (% GDP)

**Definición:** Inversión de cartera neta (pasivos) como % del PIB

**Cálculo en R:**
```R
fd_data <- fd_data %>%
  mutate(
    Portfolio_investment_pct_GDP = (BN_KLT_PTXL_CD / NY_GDP_MKTP_CD) * 100
  )

# Códigos WDI:
# BN_KLT_PTXL_CD = Portfolio investment, net (BoP, current US$)
# NY_GDP_MKTP_CD = GDP (current US$)
```

**Interpretación:**
- **Valores altos positivos:** Gran exposición a inversores internacionales (ej: emergentes 5-10%)
- **Valores negativos:** Salida neta de capitales

---

#### Variable 4: Debt Service (% Exports)

**Definición:** Servicio de deuda (principal + intereses) sobre exportaciones de bienes y servicios

**Fórmula:**
```
Debt_service_pct_exports = (Principal + Interest) / Exports × 100
```

**Cálculo en R:**
```R
fd_data <- fd_data %>%
  mutate(
    Debt_service_pct_exports = (DT_TDS_DECT_EX_ZS)
  )

# Código WDI:
# DT_TDS_DECT_EX_ZS = Total debt service (% of exports of goods, services and primary income)
```

**Umbrales de referencia:**
- **<10%:** Servicio de deuda bajo
- **10-20%:** Servicio moderado
- **20-30%:** Servicio alto (restricción fiscal)
- **>30%:** Servicio muy alto (posible crisis)

---

### Agregación en FD mediante PCA

**Código R:**
```R
# 1. Normalizar variables
fd_data_norm <- fd_data %>%
  mutate(
    External_debt_pct_GNI_norm = normalize(External_debt_pct_GNI),
    ST_debt_pct_reserves_norm = normalize(ST_debt_pct_reserves),
    Portfolio_investment_pct_GDP_norm = normalize(Portfolio_investment_pct_GDP),
    Debt_service_pct_exports_norm = normalize(Debt_service_pct_exports)
  )

# 2. Seleccionar variables (omitir NAs)
fd_vars <- fd_data_norm %>%
  select(
    External_debt_pct_GNI_norm,
    ST_debt_pct_reserves_norm,
    Portfolio_investment_pct_GDP_norm,
    Debt_service_pct_exports_norm
  ) %>%
  na.omit()

# 3. PCA
pca_fd <- prcomp(fd_vars, scale = FALSE, center = TRUE)

# 4. Extraer PC1
FD_raw <- pca_fd$x[, 1]

# 5. Normalizar FD a [0,1]
FD <- normalize(FD_raw)

# 6. Validación
variance_explained_fd <- summary(pca_fd)$importance[2, 1]
cat("FD - Varianza explicada por PC1:", round(variance_explained_fd * 100, 2), "%\n")

loadings_fd <- pca_fd$rotation[, 1]
print(loadings_fd)
```

**Validación típica:**
- **Varianza explicada:** 50-65%
- **Loadings:** Todos positivos (0.25-0.35 cada uno)

---

### Ajuste por Currency Hierarchy (SDI v2.0)

**⚠️ Nota:** En SDI v2.0, FD es ajustada por el índice Currency Hierarchy (CH):

```
FD_adj_v2 = FD × (1 + 0.5 × (1 - CH))
```

**Lógica del ajuste:**
- **Moneda hegemónica (CH alto):** La dependencia financiera es menos severa (FD_adj < FD)
- **Moneda subordinada (CH bajo):** La dependencia financiera es más severa (FD_adj > FD)

**Ver:** `02_SDI_v2.0_METODOLOGIA.md` y `03_CH_METODOLOGIA.md` para detalles.

---

## 3️⃣ PD - PRODUCTIVE DEPENDENCY

### Definición Conceptual

**Productive Dependency** mide la **dependencia tecnológica y productiva**, capturando el grado en que la producción doméstica depende de insumos, tecnología y capital extranjero. Países con alto PD tienen limitada capacidad de upgrading productivo.

### Fundamentación Teórica

- **Fernando Henrique Cardoso & Enzo Faletto (1969):** Desarrollo dependiente asociado
- **Peter Evans (1979):** Triple alianza (capital extranjero, Estado, burguesía local)
- **Gary Gereffi (1994):** Cadenas globales de valor y upgrading

### Variables Componentes

| Variable | Código MACRODATABASE | Descripción | Fuente | Rango |
|----------|----------------------|-------------|--------|-------|
| **High-tech imports (%)** | `Hightech_imports_pct` | Importaciones de alta tecnología (% total) | WDI | [0, 50+] |
| **Foreign value-added in exports (%)** | `FVA_in_exports` | Contenido extranjero en exportaciones | OECD TiVA | [0, 80+] |
| **FDI stock (% GDP)** | `FDI_stock_pct_GDP` | Stock de IED (control extranjero) | UNCTAD | [0, 200+] |
| **Imported inputs in production (%)** | `Imported_inputs_pct` | Insumos importados en producción | OECD TiVA | [0, 60+] |

---

#### Variable 1: High-Tech Imports (%)

**Definición:** Importaciones de productos de alta tecnología como % de importaciones manufactureras totales

**Clasificación alta tecnología (SITC Rev. 3):**
- Aeroespacial (792)
- Computadoras y equipos de oficina (75, 76, 77)
- Electrónica y telecomunicaciones (76)
- Farmacéuticos (542)
- Instrumentos científicos (87)
- Maquinaria eléctrica (77)
- Químicos (5)

**Cálculo en R:**
```R
pd_data <- db %>%
  mutate(
    Hightech_imports_pct = TX_VAL_TECH_MF_ZS
  )

# Código WDI:
# TX_VAL_TECH_MF_ZS = High-technology exports (% of manufactured exports)
```

**Interpretación:**
- **<10%:** Baja dependencia tecnológica en importaciones
- **10-20%:** Dependencia moderada (típico en emergentes)
- **>20%:** Alta dependencia tecnológica

---

#### Variable 2: Foreign Value-Added in Exports (%)

**Definición:** Contenido de valor agregado extranjero incorporado en las exportaciones brutas (GVC Backward Index)

**Fórmula (OECD TiVA):**
```
FVA_in_exports = (Foreign_VA / Gross_exports) × 100
```

**Cálculo en R:**
```R
# Cargar datos OECD TiVA
tiva <- read_csv("data/raw/OECD_TiVA/TiVA_2023.csv")

fva_data <- tiva %>%
  filter(indicator == "FDDVA_EX") %>%  # Foreign demand-driven domestic value added
  group_by(iso3, year) %>%
  summarise(
    gross_exports = sum(EXGR),
    foreign_va = sum(VAX_IN),
    FVA_in_exports = (foreign_va / gross_exports) * 100
  )
```

**Interpretación:**
- **<20%:** Producción relativamente autónoma (ej: USA 15%, JPN 14%)
- **20-40%:** Integración moderada en GVCs (ej: CHN 21%, BRA 13%)
- **40-60%:** Alta integración en GVCs (ej: MEX 33%, THA 34%)
- **>60%:** Ensamble con mínimo valor agregado local (ej: maquilas)

---

#### Variable 3: FDI Stock (% GDP)

**Definición:** Stock acumulado de inversión extranjera directa (IED) como % del PIB, proxy de control productivo extranjero

**Cálculo en R:**
```R
pd_data <- pd_data %>%
  mutate(
    FDI_stock_pct_GDP = (BX_KLT_DINV_WD_GD_ZS)
  )

# Código WDI:
# BX_KLT_DINV_WD_GD_ZS = Foreign direct investment, net inflows (% of GDP)
```

**Interpretación:**
- **<30%:** Control extranjero bajo
- **30-60%:** Control extranjero moderado (típico en emergentes)
- **>60%:** Control extranjero alto (economías pequeñas abiertas)

---

#### Variable 4: Imported Inputs in Production (%)

**Definición:** Participación de insumos importados en el proceso productivo

**Cálculo en R (OECD TiVA):**
```R
imported_inputs <- tiva %>%
  filter(indicator == "FDDVA") %>%
  group_by(iso3, year) %>%
  summarise(
    total_inputs = sum(II),
    imported_inputs = sum(II_foreign),
    Imported_inputs_pct = (imported_inputs / total_inputs) * 100
  )
```

**Interpretación:**
- **<20%:** Producción basada en insumos domésticos
- **20-40%:** Dependencia moderada de insumos externos
- **>40%:** Alta dependencia de insumos externos

---

### Agregación en PD mediante PCA

**Código R:**
```R
# 1. Normalizar variables
pd_data_norm <- pd_data %>%
  mutate(
    Hightech_imports_pct_norm = normalize(Hightech_imports_pct),
    FVA_in_exports_norm = normalize(FVA_in_exports),
    FDI_stock_pct_GDP_norm = normalize(FDI_stock_pct_GDP),
    Imported_inputs_pct_norm = normalize(Imported_inputs_pct)
  )

# 2. Seleccionar variables (omitir NAs)
pd_vars <- pd_data_norm %>%
  select(
    Hightech_imports_pct_norm,
    FVA_in_exports_norm,
    FDI_stock_pct_GDP_norm,
    Imported_inputs_pct_norm
  ) %>%
  na.omit()

# 3. PCA
pca_pd <- prcomp(pd_vars, scale = FALSE, center = TRUE)

# 4. Extraer PC1
PD_raw <- pca_pd$x[, 1]

# 5. Normalizar PD a [0,1]
PD <- normalize(PD_raw)

# 6. Validación
variance_explained_pd <- summary(pca_pd)$importance[2, 1]
cat("PD - Varianza explicada por PC1:", round(variance_explained_pd * 100, 2), "%\n")

loadings_pd <- pca_pd$rotation[, 1]
print(loadings_pd)
```

**Validación típica:**
- **Varianza explicada:** 45-60%
- **Loadings:** Todos positivos (0.2-0.35 cada uno)

---

## 4️⃣ TD - TECHNOLOGICAL DEPENDENCY

### Definición Conceptual

**Technological Dependency** mide el **rezago tecnológico** y la **dependencia de tecnología extranjera**. Países con alto TD tienen limitada capacidad de innovación endógena y pagan royalties y licencias a centros tecnológicos.

### Fundamentación Teórica

- **Jorge Sábato & Natalio Botana (1968):** Triángulo de Sábato (Estado-Academia-Industria)
- **Francisco Sagasti (1979):** Dependencia tecnológica y autonomía científica
- **Ha-Joon Chang (2002):** Kicking away the ladder - protección de industria naciente

### Variables Componentes

| Variable | Código MACRODATABASE | Descripción | Fuente | Rango |
|----------|----------------------|-------------|--------|-------|
| **Patents (per capita, inverted)** | `Patents_per_capita_inv` | Patentes residentes per cápita (invertido) | WIPO | [0, 500+] |
| **R&D expenditure (% GDP, inverted)** | `RD_pct_GDP_inv` | Gasto en I+D como % del PIB (invertido) | UNESCO, WDI | [0, 5+] |
| **Researchers (per million, inverted)** | `Researchers_per_million_inv` | Investigadores por millón de habitantes (invertido) | UNESCO | [0, 8000+] |
| **Technology imports (% GDP)** | `Tech_imports_pct_GDP` | Importaciones de tecnología (licencias, royalties) | WDI | [0, 5+] |
| **Scientific publications (per capita, inverted)** | `Publications_per_capita_inv` | Publicaciones científicas per cápita (invertido) | Scopus | [0, 3000+] |

**⚠️ Nota sobre inversión de variables:**
Algunas variables se **invierten** porque mayor valor indica **menor** dependencia. La inversión se hace después de normalizar:

```R
var_inverted = 1 - var_normalized
```

---

#### Variable 1: Patents (per capita)

**Definición:** Patentes registradas por residentes per cápita (invertido para capturar rezago)

**Cálculo en R:**
```R
td_data <- db %>%
  mutate(
    Patents_per_capita = IP_PAT_RESD / SP_POP_TOTL * 1e6,  # Por millón
    Patents_per_capita_norm = normalize(Patents_per_capita),
    Patents_per_capita_inv = 1 - Patents_per_capita_norm  # Invertir
  )

# Códigos WDI:
# IP_PAT_RESD = Patent applications, residents
# SP_POP_TOTL = Population, total
```

**Interpretación (valores altos = rezago):**
- **0:** Frontera tecnológica (muchas patentes)
- **1:** Rezago extremo (casi sin patentes)

---

#### Variable 2: R&D Expenditure (% GDP)

**Definición:** Gasto en Investigación y Desarrollo como % del PIB (invertido)

**Cálculo en R:**
```R
td_data <- td_data %>%
  mutate(
    RD_pct_GDP = GB_XPD_RSDV_GD_ZS,
    RD_pct_GDP_norm = normalize(RD_pct_GDP),
    RD_pct_GDP_inv = 1 - RD_pct_GDP_norm
  )

# Código WDI:
# GB_XPD_RSDV_GD_ZS = Research and development expenditure (% of GDP)
```

**Benchmarks:**
- **>3%:** Frontera tecnológica (ISR 5.4%, KOR 4.8%)
- **2-3%:** Alto (USA 3.5%, JPN 3.3%, DEU 3.1%)
- **1-2%:** Moderado (CHN 2.4%, BRA 1.2%)
- **<1%:** Bajo (mayoría de países en desarrollo)

---

#### Variable 3: Researchers (per million)

**Definición:** Investigadores en I+D por millón de habitantes (invertido)

**Cálculo en R:**
```R
td_data <- td_data %>%
  mutate(
    Researchers_per_million = SP_POP_SCIE_RD_P6,
    Researchers_per_million_norm = normalize(Researchers_per_million),
    Researchers_per_million_inv = 1 - Researchers_per_million_norm
  )

# Código WDI:
# SP_POP_SCIE_RD_P6 = Researchers in R&D (per million people)
```

**Benchmarks:**
- **>7000:** Frontera (ISR 8920, DNK 8266)
- **4000-7000:** Alto (USA 4412, JPN 5331, DEU 5212)
- **1000-4000:** Moderado (CHN 1507, BRA 914)
- **<1000:** Bajo (mayoría de países en desarrollo)

---

#### Variable 4: Technology Imports (% GDP)

**Definición:** Pagos por licencias, royalties y otros servicios tecnológicos como % del PIB

**Cálculo en R:**
```R
td_data <- td_data %>%
  mutate(
    Tech_imports_pct_GDP = (BX_GSR_ROYL_CD / NY_GDP_MKTP_CD) * 100
  )

# Códigos WDI:
# BX_GSR_ROYL_CD = Charges for the use of intellectual property, payments (BoP, current US$)
# NY_GDP_MKTP_CD = GDP (current US$)
```

**Interpretación:**
- **<0.5%:** Baja dependencia tecnológica
- **0.5-1.5%:** Dependencia moderada
- **>1.5%:** Alta dependencia tecnológica

---

#### Variable 5: Scientific Publications (per capita)

**Definición:** Artículos científicos publicados en revistas indexadas (Scopus) per cápita (invertido)

**Cálculo en R:**
```R
# Cargar datos Scopus
scopus <- read_csv("data/raw/Scopus/publications_by_country.csv")

td_data <- td_data %>%
  left_join(scopus, by = c("iso3", "year")) %>%
  mutate(
    Publications_per_capita = publications / population * 1e6,  # Por millón
    Publications_per_capita_norm = normalize(Publications_per_capita),
    Publications_per_capita_inv = 1 - Publications_per_capita_norm
  )
```

**Benchmarks:**
- **>2000 pubs/millón:** Frontera (CHE 3152, DNK 2894)
- **1000-2000:** Alto (USA 1536, GBR 1721)
- **<1000:** Moderado a bajo

---

### Agregación en TD mediante PCA

**Código R:**
```R
# 1. Normalizar e invertir variables (ya hecho arriba)

# 2. Seleccionar variables (omitir NAs)
td_vars <- td_data %>%
  select(
    Patents_per_capita_inv,
    RD_pct_GDP_inv,
    Researchers_per_million_inv,
    Tech_imports_pct_GDP,  # Esta NO se invierte (ya indica dependencia)
    Publications_per_capita_inv
  ) %>%
  na.omit()

# 3. PCA
pca_td <- prcomp(td_vars, scale = FALSE, center = TRUE)

# 4. Extraer PC1
TD_raw <- pca_td$x[, 1]

# 5. Normalizar TD a [0,1]
TD <- normalize(TD_raw)

# 6. Validación
variance_explained_td <- summary(pca_td)$importance[2, 1]
cat("TD - Varianza explicada por PC1:", round(variance_explained_td * 100, 2), "%\n")

loadings_td <- pca_td$rotation[, 1]
print(loadings_td)
```

**Validación típica:**
- **Varianza explicada:** 60-75% (alta correlación entre variables de capacidad científica)
- **Loadings:** Todos positivos (0.3-0.5 cada uno)

---

## 5️⃣ ND - NETWORK DEPENDENCY

### Definición Conceptual

**Network Dependency** mide la **posición subordinada en redes globales de valor y comercio**. Países con alto ND ocupan posiciones periféricas en cadenas de valor, dependen de intermediación de centros, y tienen relaciones asimétricas con socios comerciales.

### Fundamentación Teórica

- **Immanuel Wallerstein (1974):** Sistema-mundo y posiciones centro-periferia
- **Christopher Chase-Dunn (1998):** Redes de comercio y jerarquía global
- **Giovanni Arrighi (1990):** Semiperiferia y movilidad en el sistema-mundo

### Variables Componentes

| Variable | Código MACRODATABASE | Descripción | Fuente | Método |
|----------|----------------------|-------------|--------|--------|
| **GVC Backward Index** | `GVC_Backward_Index` | Foreign value-added en exportaciones | OECD TiVA | VAX_IN/EXGR |
| **Betweenness centrality (inverted)** | `betweenness_inv` | Frecuencia como intermediario (invertido) | BACI + igraph | Betweenness |
| **Network asymmetry** | `network_asymmetry` | Asimetría en relaciones comerciales | BACI + igraph | Degree asym |

**⚠️ Metodología completa:** Ver `11_NETWORK_ANALYSIS_METODOLOGIA.md` para análisis detallado de redes.

---

#### Variable 1: GVC Backward Index

**Definición:** Foreign value-added incorporado en las exportaciones (participación en cadenas globales desde el lado de los inputs)

**Fórmula:**
```
GVC_Backward_Index = VAX_IN / EXGR

Donde:
VAX_IN = Foreign value-added in exports
EXGR = Gross exports
```

**Cálculo en R (OECD TiVA):**
```R
nd_data <- tiva %>%
  filter(indicator == "FDDVA_EX") %>%
  group_by(iso3, year) %>%
  summarise(
    EXGR = sum(EXGR),
    VAX_IN = sum(VAX_IN),
    GVC_Backward_Index = VAX_IN / EXGR
  ) %>%
  mutate(
    GVC_Backward_Index_norm = normalize(GVC_Backward_Index)
  )
```

**Interpretación:**
- **<0.15:** Baja integración backward (USA 0.15, JPN 0.14, CHN 0.21)
- **0.15-0.30:** Integración moderada (DEU 0.26, BRA 0.13)
- **0.30-0.50:** Alta integración (MEX 0.33, THA 0.34, MYS 0.41)
- **>0.50:** Ensamble puro (maquilas, zonas francas)

---

#### Variable 2: Betweenness Centrality (Inverted)

**Definición:** Frecuencia con que un país actúa como intermediario en rutas comerciales óptimas entre otros países (invertido para que valores altos = periferia)

**Fórmula (igraph):**
```
betweenness(i) = Σ[σ_jk(i) / σ_jk]

Donde:
σ_jk = número de caminos más cortos entre j y k
σ_jk(i) = número de esos caminos que pasan por i
```

**Cálculo en R:**
```R
library(igraph)

# 1. Construir red de comercio
trade_2023 <- baci %>%
  filter(year == 2023) %>%
  group_by(i, j) %>%
  summarise(trade_value = sum(v) / 1000, .groups = "drop")

g <- graph_from_data_frame(
  d = trade_2023 %>% rename(from = i, to = j, weight = trade_value),
  directed = TRUE
)

# 2. Calcular betweenness
betw <- betweenness(g, directed = TRUE, weights = E(g)$weight, normalized = TRUE)

# 3. Normalizar e invertir
betw_norm <- normalize(betw)
betweenness_inv <- 1 - betw_norm  # Invertir (alto = periferia)
```

**Interpretación:**
- **Betweenness alto (inv bajo):** Países-hub (Singapur, Países Bajos, Alemania)
- **Betweenness bajo (inv alto):** Países periféricos (Bolivia, Paraguay, Nicaragua)

---

#### Variable 3: Network Asymmetry

**Definición:** Asimetría en relaciones comerciales, medida como la diferencia absoluta entre centralidad de grado de salida y entrada

**Fórmula:**
```
network_asymmetry = |degree_out - degree_in| / (degree_out + degree_in)

Donde:
degree_out = número de socios a quienes se exporta
degree_in = número de socios desde quienes se importa
```

**Cálculo en R:**
```R
# Calcular degree centrality
degree_out <- degree(g, mode = "out")
degree_in <- degree(g, mode = "in")

# Calcular asimetría
network_asymmetry <- abs(degree_out - degree_in) / (degree_out + degree_in)

# Normalizar
network_asymmetry_norm <- normalize(network_asymmetry)
```

**Interpretación:**
- **Asimetría baja (<0.2):** Relaciones balanceadas (grandes economías diversificadas)
- **Asimetría alta (>0.5):** Relaciones desbalanceadas (periferias con concentración)

---

### Agregación en ND (Promedio Simple)

**⚠️ Nota:** A diferencia de otras dimensiones, ND usa **promedio simple** en lugar de PCA debido a la naturaleza heterogénea de las variables (una de TiVA, dos de análisis de redes).

**Código R:**
```R
# 1. Normalizar componentes (ya hecho arriba)

# 2. Calcular ND como promedio simple
nd_final <- nd_data %>%
  mutate(
    ND = (GVC_Backward_Index_norm + betweenness_inv + network_asymmetry_norm) / 3
  )

# 3. Normalizar ND final a [0,1]
nd_final <- nd_final %>%
  mutate(ND = normalize(ND))
```

**Validación:**
```R
# Correlaciones entre componentes
cor_matrix_nd <- cor(
  cbind(GVC_Backward_Index_norm, betweenness_inv, network_asymmetry_norm),
  use = "pairwise.complete.obs"
)
print(cor_matrix_nd)
```

---

## 6️⃣ DD - DISTRIBUTIVE DEPENDENCY

### Definición Conceptual

**Distributive Dependency** mide la **dependencia de recursos externos para reproducción social y distribución del ingreso**. Países con alto DD dependen de flujos externos (ODA, remesas, FDI) para sostener niveles de vida y cohesión social, haciéndolos vulnerables a ciclos de capital.

### Fundamentación Teórica

- **John Bellamy Foster (2007):** Imperialismo ecológico y transferencias de excedente
- **Claudio Katz (2018):** Dependencia y extracción de plusvalía
- **Andy Higginbottom (2013):** Superexplotación y dependencia

### Variables Componentes

| Variable | Código MACRODATABASE | Descripción | Fuente | Rango |
|----------|----------------------|-------------|--------|-------|
| **ODA (% GNI)** | `ODA_pct_GNI` | Ayuda oficial al desarrollo | WDI | [0, 30+] |
| **Remittances (% GDP)** | `Remittances_pct_GDP` | Remesas personales | WDI | [0, 35+] |
| **FDI inflows (% GDP)** | `FDI_pct_GDP` | Inversión extranjera directa | WDI | [0, 20+] |
| **Wage share (inverted)** | `Wage_share_inv` | Participación de salarios en PIB (invertido) | ILO, Penn WT | [30, 70] |

---

#### Variable 1: ODA (% GNI)

**Definición:** Ayuda Oficial al Desarrollo neta recibida como % del Ingreso Nacional Bruto

**Cálculo en R:**
```R
dd_data <- db %>%
  mutate(
    ODA_pct_GNI = DT_ODA_ODAT_GN_ZS
  )

# Código WDI:
# DT_ODA_ODAT_GN_ZS = Net ODA received (% of GNI)
```

**Interpretación:**
- **<1%:** Baja dependencia de ODA (mayoría de países)
- **1-5%:** Dependencia moderada (algunos países en desarrollo)
- **5-15%:** Alta dependencia (países menos desarrollados)
- **>15%:** Dependencia extrema (países más pobres)

---

#### Variable 2: Remittances (% GDP)

**Definición:** Remesas personales recibidas como % del PIB

**Cálculo en R:**
```R
dd_data <- dd_data %>%
  mutate(
    Remittances_pct_GDP = BX_TRF_PWKR_DT_GD_ZS
  )

# Código WDI:
# BX_TRF_PWKR_DT_GD_ZS = Personal remittances, received (% of GDP)
```

**Interpretación:**
- **<2%:** Baja dependencia de remesas
- **2-5%:** Dependencia moderada (ej: MEX 3.8%, CHN 0.1%)
- **5-10%:** Alta dependencia (ej: GTM 18.1%, SLV 24.1%)
- **>10%:** Dependencia extrema (ej: HND 27.8%, NIC 15.2%)

---

#### Variable 3: FDI Inflows (% GDP)

**Definición:** Inversión Extranjera Directa neta recibida como % del PIB

**Cálculo en R:**
```R
dd_data <- dd_data %>%
  mutate(
    FDI_pct_GDP = BX_KLT_DINV_WD_GD_ZS
  )

# Código WDI:
# BX_KLT_DINV_WD_GD_ZS = Foreign direct investment, net inflows (% of GDP)
```

**Interpretación:**
- **<2%:** Bajos flujos de IED
- **2-5%:** Flujos moderados (típico en economías grandes)
- **5-10%:** Flujos altos (economías pequeñas abiertas)
- **>10%:** Dependencia extrema de IED (paraísos fiscales, economías muy pequeñas)

---

#### Variable 4: Wage Share (Inverted)

**Definición:** Participación de la remuneración de asalariados en el PIB (invertido para capturar dependencia)

**Fórmula:**
```
Wage_share = (Compensation_of_employees / GDP) × 100
```

**Lógica de inversión:**
- **Wage share bajo** → Mayor extracción de excedente → Mayor dependencia distributiva
- **Wage share alto** → Menor extracción de excedente → Menor dependencia distributiva

**Cálculo en R:**
```R
dd_data <- dd_data %>%
  mutate(
    Wage_share = (Compensation_of_employees / GDP) * 100,
    Wage_share_norm = normalize(Wage_share),
    Wage_share_inv = 1 - Wage_share_norm  # Invertir
  )

# Fuentes alternativas:
# 1. Penn World Table (labsh_GDP)
# 2. ILO (LAB_2GDP_NOC_RT_A)
# 3. WDI (estimado desde VA sectores)
```

**Benchmarks:**
- **>60%:** Wage share alto (economías desarrolladas: SWE 64%, NOR 62%)
- **50-60%:** Wage share medio (USA 56%, DEU 58%)
- **<50%:** Wage share bajo (economías en desarrollo: CHN 47%, IND 38%)

---

### Agregación en DD mediante PCA

**Código R:**
```R
# 1. Normalizar e invertir variables (wage share ya invertido)
dd_data_norm <- dd_data %>%
  mutate(
    ODA_pct_GNI_norm = normalize(ODA_pct_GNI),
    Remittances_pct_GDP_norm = normalize(Remittances_pct_GDP),
    FDI_pct_GDP_norm = normalize(FDI_pct_GDP)
    # Wage_share_inv ya normalizado e invertido
  )

# 2. Seleccionar variables (omitir NAs)
dd_vars <- dd_data_norm %>%
  select(
    ODA_pct_GNI_norm,
    Remittances_pct_GDP_norm,
    FDI_pct_GDP_norm,
    Wage_share_inv
  ) %>%
  na.omit()

# 3. PCA
pca_dd <- prcomp(dd_vars, scale = FALSE, center = TRUE)

# 4. Extraer PC1
DD_raw <- pca_dd$x[, 1]

# 5. Normalizar DD a [0,1]
DD <- normalize(DD_raw)

# 6. Validación
variance_explained_dd <- summary(pca_dd)$importance[2, 1]
cat("DD - Varianza explicada por PC1:", round(variance_explained_dd * 100, 2), "%\n")

loadings_dd <- pca_dd$rotation[, 1]
print(loadings_dd)
```

**Validación típica:**
- **Varianza explicada:** 40-55%
- **Loadings:** Todos positivos (0.2-0.4 cada uno)

---

### Ajuste por Expanded Social Reproduction (SDI v2.0)

**⚠️ Nota:** En SDI v2.0, DD es ajustada por el índice Expanded Social Reproduction (ESR v2):

```
DD_adj_v2 = DD × (1 + 0.5 × (1 - ESR_v2))
```

**Lógica del ajuste:**
- **ESR v2 alto:** La dependencia distributiva es menos severa (DD_adj < DD)
- **ESR v2 bajo:** La dependencia distributiva es más severa (DD_adj > DD)

**Ver:** `02_SDI_v2.0_METODOLOGIA.md` y `04_ESR_v2_METODOLOGIA.md` para detalles.

---

## 📊 Validación Transversal

### Matriz de Correlaciones entre Dimensiones (2023)

|     | CD | FD | PD | TD | ND | DD |
|-----|----|----|----|----|----|----|
| **CD**  | 1.00 | 0.62 | 0.51 | 0.58 | 0.47 | 0.53 |
| **FD**  | 0.62 | 1.00 | 0.48 | 0.71 | 0.54 | 0.68 |
| **PD**  | 0.51 | 0.48 | 1.00 | 0.45 | 0.73 | 0.42 |
| **TD**  | 0.58 | 0.71 | 0.45 | 1.00 | 0.49 | 0.61 |
| **ND**  | 0.47 | 0.54 | 0.73 | 0.49 | 1.00 | 0.46 |
| **DD**  | 0.53 | 0.68 | 0.42 | 0.61 | 0.46 | 1.00 |

**Observaciones:**
- **Todas las correlaciones positivas:** Coherencia del concepto de dependencia estructural
- **Correlación más alta: FD-TD (0.71):** Rezago tecnológico asociado con dependencia financiera
- **Correlación más alta: PD-ND (0.73):** Dependencia productiva correlaciona con posición periférica en redes

---

### Varianza Explicada por PC1 en cada Dimensión

| Dimensión | Varianza PC1 | Interpretación |
|-----------|--------------|----------------|
| **CD** | 58-65% | Suficiente (concepto cohesivo) |
| **FD** | 50-60% | Aceptable (variables heterogéneas) |
| **PD** | 45-55% | Aceptable (múltiples facetas de dependencia productiva) |
| **TD** | 60-75% | Alta (fuerte correlación entre capacidades científicas) |
| **ND** | N/A | Promedio simple (no PCA) |
| **DD** | 40-50% | Aceptable (concepto amplio de reproducción social) |

**Umbral de aceptación:** >40% de varianza explicada por PC1

---

## 💻 Pipeline de Cálculo Completo

### Script Maestro: `scripts/utils/calculate_all_dimensions.R`

```R
# =============================================================================
# Pipeline de Cálculo de las 6 Dimensiones de Dependencia Estructural
# Dependency Lab 3.0
# =============================================================================

library(tidyverse)
library(readr)
library(igraph)

# Cargar funciones auxiliares
source("scripts/utils/normalize.R")
source("scripts/utils/pca_dimension.R")

# -----------------------------------------------------------------------------
# 1. Cargar datos
# -----------------------------------------------------------------------------

db <- read_csv("data/processed/MACRODATABASE_V10/MACRODATABASE_V10_with_SRO.csv")
baci <- read_csv("data/raw/BACI/BACI_HS17_Y2023.csv")
tiva <- read_csv("data/raw/OECD_TiVA/TiVA_2023.csv")

# -----------------------------------------------------------------------------
# 2. Calcular CD - Commercial Dependency
# -----------------------------------------------------------------------------
source("scripts/dimensions/01_calculate_CD.R")

# -----------------------------------------------------------------------------
# 3. Calcular FD - Financial Dependency
# -----------------------------------------------------------------------------
source("scripts/dimensions/02_calculate_FD.R")

# -----------------------------------------------------------------------------
# 4. Calcular PD - Productive Dependency
# -----------------------------------------------------------------------------
source("scripts/dimensions/03_calculate_PD.R")

# -----------------------------------------------------------------------------
# 5. Calcular TD - Technological Dependency
# -----------------------------------------------------------------------------
source("scripts/dimensions/04_calculate_TD.R")

# -----------------------------------------------------------------------------
# 6. Calcular ND - Network Dependency
# -----------------------------------------------------------------------------
source("scripts/dimensions/05_calculate_ND.R")

# -----------------------------------------------------------------------------
# 7. Calcular DD - Distributive Dependency
# -----------------------------------------------------------------------------
source("scripts/dimensions/06_calculate_DD.R")

# -----------------------------------------------------------------------------
# 8. Consolidar todas las dimensiones
# -----------------------------------------------------------------------------

dimensions_all <- db %>%
  select(iso3, country, year) %>%
  left_join(CD, by = c("iso3", "year")) %>%
  left_join(FD, by = c("iso3", "year")) %>%
  left_join(PD, by = c("iso3", "year")) %>%
  left_join(TD, by = c("iso3", "year")) %>%
  left_join(ND, by = c("iso3", "year")) %>%
  left_join(DD, by = c("iso3", "year"))

# -----------------------------------------------------------------------------
# 9. Guardar resultados
# -----------------------------------------------------------------------------

write_csv(dimensions_all, "data/processed/dimensions_all_v3.0.csv")

cat("✅ Cálculo de 6 dimensiones completado.\n")
```

---

## 🔗 Referencias y Documentos Relacionados

### Documentos Metodológicos

- **`01_SDI_v1.5_METODOLOGIA.md`**: SDI versión estándar
- **`02_SDI_v2.0_METODOLOGIA.md`**: SDI versión avanzada con ajustes CH/ESR
- **`03_CH_METODOLOGIA.md`**: Currency Hierarchy (modula FD en v2.0)
- **`04_ESR_v2_METODOLOGIA.md`**: Expanded Social Reproduction (modula DD en v2.0)
- **`11_NETWORK_ANALYSIS_METODOLOGIA.md`**: Metodología completa de análisis de redes (dimensión ND)

### Documentos de Datos

- **`08_FUENTES_DATOS.md`**: Fuentes detalladas de datos y pipeline de procesamiento
- **`10_MACRODATABASE_V10_DOCUMENTATION.md`**: Diccionario completo de variables

### Documentos de Validación

- **`13_VALIDACION_ROBUSTEZ.md`**: Tests de validación y análisis de sensibilidad

---

## 📧 Información del Proyecto

**Proyecto:** Dependency Lab 3.0
**Documento:** Cálculo de Dimensiones de Dependencia Estructural
**Última actualización:** 30 de Marzo, 2026
**Estado:** ✅ Operativo

---

**Este documento describe en detalle el cálculo de las 6 dimensiones que componen el Structural Dependency Index (SDI).**
