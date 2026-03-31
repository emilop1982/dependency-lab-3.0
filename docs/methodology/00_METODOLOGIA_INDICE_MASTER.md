# METODOLOGÍA COMPLETA - DEPENDENCY LAB 3.0
## Índice Maestro de Documentación Metodológica

**Fecha de actualización:** 30 de Marzo, 2026
**Versión:** 3.0
**Estado:** En desarrollo

---

## 📚 Estructura de Documentación

Este índice organiza toda la documentación metodológica del proyecto Dependency Lab 3.0, que incluye múltiples índices e indicadores de dependencia estructural.

---

## 🎯 Índices Principales

### 1. SDI - Structural Dependency Index

#### 1.1 SDI v1.5 (Versión Estándar)
**Documento:** `01_SDI_v1.5_METODOLOGIA.md`
**Estado:** ✅ Operativo
**Países:** 31
**Período:** 1996-2023
**Dimensiones:** 6 (CD, FD, PD, TD, ND, DD)

**Fórmula:**
```
SDI_v1.5 = PCA(CD, FD, PD, TD, ND, DD)
```

**Características:**
- Índice normalizado [0,1]
- PCA con 6 dimensiones sin ajustes
- Usado como estándar de comparación

---

#### 1.2 SDI v2.0 (Versión Avanzada)
**Documento:** `02_SDI_v2.0_METODOLOGIA.md`
**Estado:** ✅ Operativo
**Países:** 30
**Período:** 1996-2023
**Dimensiones:** 6 ajustadas (CD, FD_adj, PD, TD, ND, DD_adj)

**Fórmula:**
```
SDI_v2.0 = PCA(CD, FD_adj, PD, TD, ND, DD_adj)

Donde:
FD_adj = FD × (1 + 0.5 × (1 - CH))
DD_adj = DD × (1 + 0.5 × (1 - ESR_v2))
```

**Características:**
- Incorpora Currency Hierarchy (CH)
- Incorpora Expanded Social Reproduction (ESR v2)
- Modula Financial Dependency y Distributive Dependency
- Refleja mejor las relaciones de poder monetario y reproducción social

**Diferencias con v1.5:**
- Correlación: 0.938
- Diferencia media: -0.044 (v2.0 ligeramente menor)
- Mayores cambios: Malaysia (-21.8%), China (-17.2%), Perú (+8.7%)

---

### 2. CH - Currency Hierarchy Index
**Documento:** `03_CH_METODOLOGIA.md`
**Estado:** 🔄 En revisión
**Países:** 42
**Período:** 1995-2023

⚠️ **IMPORTANTE: CH es un COMPLEMENTO de SDI v2.0, NO un índice independiente.**

**Fórmula:**
```
CH = PCA(
  SDR_weight,           # Peso en canasta SDR del FMI
  FX_reserves_share,    # Participación en reservas FX globales
  Swap_access,          # Acceso a líneas swap con Fed/ECB/BoE
  FC_debt_ratio,        # Ratio deuda en moneda extranjera
  Sovereign_rating      # Calificación soberana
)
```

**Normalización:** Percentil 5-95

**Uso exclusivo:** Modula Financial Dependency en SDI v2.0
```
FD_adj_v2 = FD × (1 + 0.5 × (1 - CH))
```

**NO reportar CH como índice standalone.** CH solo tiene sentido en el contexto de SDI v2.0.

---

### 3. ESR - Expanded Social Reproduction Index
**Documento:** `04_ESR_v2_METODOLOGIA.md`
**Estado:** 🔄 En revisión
**Países:** 42
**Período:** 1995-2023

⚠️ **IMPORTANTE: ESR v2 es un COMPLEMENTO de SDI v2.0, NO un índice independiente.**

**Fórmula ESR v2.0:**
```
ESR_v2 = PCA(
  Life_expectancy,         # Esperanza de vida al nacer
  Mean_years_schooling,    # Años promedio de escolaridad
  FLFP,                    # Participación laboral femenina
  MMR,                     # Razón de mortalidad materna
  Food_sovereignty         # Autosuficiencia alimentaria
)
```

**Cambios vs v1 (2023):**
- ❌ Removido: Public health expenditure (redundante con life expectancy)
- ✅ Agregado: Food sovereignty (SSR - Self-Sufficiency Ratio)
- ✅ Agregado: Maternal Mortality Ratio (MMR)

**Normalización:** Percentil 5-95

**Uso exclusivo:** Modula Distributive Dependency en SDI v2.0
```
DD_adj_v2 = DD × (1 + 0.5 × (1 - ESR_v2))
```

**NO reportar ESR v2 como índice standalone de "bienestar social".** ESR v2 solo tiene sentido en el contexto de SDI v2.0.

---

### 4. SMC - State Mediating Capacity Index
**Documento:** `05_SMC_METODOLOGIA.md`
**Estado:** 🔄 En desarrollo
**Países:** 42 (parcial)
**Período:** 1995-2023

**Fórmula:**
```
SMC = PCA(
  Manufacturing_VA,        # Valor agregado manufacturero (% PIB)
  Public_GFCF,            # Inversión pública (% PIB)
  KAOPEN,                 # Apertura cuenta de capital (Chinn-Ito)
  CBI,                    # Independencia banco central (Garriga)
  FDI_regulation,         # Regulación IED (OECD)
  Public_employment,      # Empleo público (% total)
  Monetary_sovereignty    # Soberanía monetaria (Ilzetzki-RR)
)
```

**Estado actual:** Solo 2/7 componentes completamente disponibles (Manufacturing VA, Public GFCF)

**Normalización:** Percentil 5-95

---

### 5. SRO - Structural Research Observatory
**Documento:** `06_SRO_METODOLOGIA.md`
**Estado:** ✅ Fase 1 completada (datos limpios)
**Países:** 3 (Vietnam, Indonesia, Malaysia)
**Período:** 1960-2024
**Variables:** 200

**Estructura:**
```
SRO_TOTAL = f(SRO_D1, SRO_D2, SRO_D3, SRO_D4)

Donde:
SRO_D1 = Material Foundations (Food, Health, Water)
SRO_D2 = Transformation Capacity (Digital, Energy, Transport)
SRO_D3 = Human Capital (Demographics, Education, Innovation)
SRO_D4 = Social Cohesion (Inequality, Labor, Urbanization)
```

**Características:**
- 4 dimensiones analíticas (no jerárquicas)
- 15 subdimensiones
- Datos granulares (especialmente Indonesia: 171 variables)
- Complementario al SDI (enfoque cualitativo vs cuantitativo)

---

## 📊 Dimensiones de Dependencia Estructural

### Dimensiones SDI v1.5 / v2.0

| Código | Dimensión | Descripción | Variables clave |
|--------|-----------|-------------|-----------------|
| **CD** | Commercial Dependency | Concentración comercial y dependencia de exportaciones primarias | Export concentration, Primary exports % |
| **FD** | Financial Dependency | Dependencia financiera externa | External debt, Portfolio investment |
| **PD** | Productive Dependency | Dependencia tecnológica y productiva | High-tech imports, Maquila/assembly |
| **TD** | Technological Dependency | Rezago tecnológico y dependencia | Patents, R&D, Technology imports |
| **ND** | Network Dependency | Posición en redes globales de valor | GVC participation, BACI trade networks |
| **DD** | Distributive Dependency | Dependencia de recursos externos para reproducción social | ODA, Remittances, FDI |

### Ajustes en SDI v2.0

- **FD → FD_adj**: Ajustado por Currency Hierarchy (CH)
  - Países con monedas fuertes (alto CH) tienen menor dependencia financiera
  - Países con monedas débiles (bajo CH) tienen mayor dependencia financiera

- **DD → DD_adj**: Ajustado por Expanded Social Reproduction (ESR v2)
  - Países con alto ESR tienen menor dependencia distributiva
  - Países con bajo ESR tienen mayor dependencia distributiva

---

## 🔬 Metodología Transversal

### Normalización
**Método:** Percentil 5-95 (Winsorización)

```R
normalize <- function(x) {
  p5 <- quantile(x, 0.05, na.rm = TRUE)
  p95 <- quantile(x, 0.95, na.rm = TRUE)
  x_wins <- pmin(pmax(x, p5), p95)
  return((x_wins - p5) / (p95 - p5))
}
```

**Ventajas:**
- Robusta a outliers extremos
- Mantiene distribución relativa
- Permite comparabilidad temporal

### Agregación: Principal Component Analysis (PCA)

**Justificación:**
- Captura estructura latente de covarianza
- Reduce dimensionalidad preservando información
- Ponderaciones endógenas (no arbitrarias)

**Procedimiento:**
```R
# 1. Normalizar variables
data_norm <- apply(data, 2, normalize)

# 2. PCA
pca_result <- prcomp(data_norm, scale = FALSE)

# 3. Extraer PC1 (primer componente)
index <- pca_result$x[, 1]

# 4. Normalizar índice final [0,1]
index_final <- normalize(index)
```

---

## 📁 Estructura de Archivos

```
docs/methodology/
├── 00_METODOLOGIA_INDICE_MASTER.md              # Este documento (índice maestro)
├── 01_SDI_v1.5_METODOLOGIA.md                   # ⏳ Pendiente: SDI versión estándar
├── 02_SDI_v2.0_METODOLOGIA.md                   # ✅ SDI versión avanzada
├── 03_CH_METODOLOGIA.md                         # ✅ Currency Hierarchy (complemento SDI v2.0)
├── 04_ESR_v2_METODOLOGIA.md                     # ✅ Expanded Social Reproduction (complemento SDI v2.0)
├── 05_SMC_METODOLOGIA.md                        # ✅ State Mediating Capacity
├── 06_SRO_METODOLOGIA.md                        # ✅ Structural Research Observatory
├── 07_BARAN_RATIO_METODOLOGIA.md                # ✅ BARAN Ratio (surplus extraction)
├── 07_DIMENSIONES_CALCULO.md                    # ⏳ Pendiente: Cálculo de dimensiones individuales
├── 08_ECONOMETRIC_ANALYSIS_METODOLOGIA.md       # ✅ Análisis econométrico general
├── 08_FUENTES_DATOS.md                          # ⏳ Pendiente: Fuentes y procesamiento de datos
├── 09_ECONOMETRIC_APPLICATIONS_DEPENDENCY.md    # ✅ Aplicaciones econométricas con código R
├── 10_MACRODATABASE_V10_DOCUMENTATION.md        # ✅ Documentación completa MACRODATABASE V10
├── 11_NETWORK_ANALYSIS_METODOLOGIA.md           # ✅ Análisis de redes y dimensión ND
├── 12_DEPENDENCY_LAB_VS_HDI_MARCO_TEORICO.md    # ✅ Marco teórico: crítica al IDH
├── 13_VALIDACION_ROBUSTEZ.md                    # ⏳ Pendiente: Tests de robustez y validación
└── SDI_VERSIONS_COMPARISON_REPORT.md            # ✅ Comparación SDI v1.5 vs v2.0
```

---

## 🔄 Flujo de Trabajo

### Pipeline de Cálculo

```
1. Descarga de datos raw
   ├── WDI (World Bank)
   ├── BACI (CEPII)
   ├── Chinn-Ito (KAOPEN)
   ├── Garriga (CBI)
   └── OECD (FDI regulation)

2. Limpieza y procesamiento
   └── scripts/00_data_extraction/

3. Construcción de dimensiones
   ├── CD, FD, PD, TD, ND, DD
   ├── CH, ESR v2, SMC
   └── SRO_D1, D2, D3, D4

4. Cálculo de índices
   ├── SDI v1.5 = PCA(CD, FD, PD, TD, ND, DD)
   ├── SDI v2.0 = PCA(CD, FD_adj, PD, TD, ND, DD_adj)
   └── SRO_TOTAL = f(D1, D2, D3, D4)

5. Consolidación en MACRODATABASE
   └── Data/processed/MACRODATABASE_V10/
```

---

## 📊 MACRODATABASE V10

**Archivo:** `MACRODATABASE_V10_with_SRO.csv`

**Estructura:**
- **Observaciones:** 275,285
- **Países:** 45 (43 originales + VNM, IDN)
- **Variables:** 383 (183 originales + 200 SRO)
- **Período:** 1960-2024 (expandido desde 1995-2023)

**Variables SDI incluidas:**
- `SDI`: SDI v1.5 (estándar)
- `SDI_v2.0`: SDI v2.0 (con ajustes CH/ESR)
- ~~`SDI_old`~~: Obsoleto, idéntico a v1.5 → **BORRAR**
- ~~`SDI_US`~~: Sin normalizar [0.08-3.01] → **BORRAR**

---

## 🎯 Roadmap de Documentación

### Fase 1: Índices Principales ✅ COMPLETADA
- [x] Índice maestro (00_METODOLOGIA_INDICE_MASTER.md)
- [ ] ⏳ SDI v1.5 metodología (01_SDI_v1.5_METODOLOGIA.md)
- [x] SDI v2.0 metodología (02_SDI_v2.0_METODOLOGIA.md)
- [x] CH metodología (03_CH_METODOLOGIA.md)
- [x] ESR v2 metodología (04_ESR_v2_METODOLOGIA.md)
- [x] SMC metodología (05_SMC_METODOLOGIA.md)
- [x] SRO metodología (06_SRO_METODOLOGIA.md)
- [x] BARAN Ratio metodología (07_BARAN_RATIO_METODOLOGIA.md)

### Fase 2: Análisis y Aplicaciones ✅ COMPLETADA
- [x] Análisis econométrico general (08_ECONOMETRIC_ANALYSIS_METODOLOGIA.md)
- [x] Aplicaciones econométricas con código R (09_ECONOMETRIC_APPLICATIONS_DEPENDENCY.md)
- [x] Documentación MACRODATABASE V10 (10_MACRODATABASE_V10_DOCUMENTATION.md)
- [x] Análisis de redes y dimensión ND (11_NETWORK_ANALYSIS_METODOLOGIA.md)
- [x] Comparación SDI v1.5 vs v2.0 (SDI_VERSIONS_COMPARISON_REPORT.md)

### Fase 3: Marco Teórico ✅ COMPLETADA
- [x] Crítica al IDH y epistemología de la dependencia (12_DEPENDENCY_LAB_VS_HDI_MARCO_TEORICO.md)

### Fase 4: Documentos Transversales 🔄 EN PROGRESO
- [ ] ⏳ Dimensiones individuales (CD, FD, PD, TD, ND, DD) - 07_DIMENSIONES_CALCULO.md
- [ ] ⏳ Fuentes de datos y pipeline - 08_FUENTES_DATOS.md
- [ ] ⏳ Validación y robustez - 13_VALIDACION_ROBUSTEZ.md

### Fase 5: Documentos Técnicos (Futura)
- [ ] Scripts R comentados y versionados
- [ ] API documentation (backend C#)
- [ ] Frontend integration guide
- [ ] Guía de replicación completa

---

## 📝 Convenciones de Documentación

### Formato de ecuaciones
- Variables en `code font`
- Ecuaciones en bloques de código
- Subíndices con underscore: `FD_adj`

### Nomenclatura
- **Índices agregados:** MAYÚSCULAS (SDI, CH, ESR, SMC, SRO)
- **Dimensiones:** Código de 2 letras (CD, FD, PD, etc.)
- **Versiones:** v1.5, v2.0 (no "version 2.0")

### Referencias
- Cada documento debe citar fuentes originales
- Incluir enlaces a papers y datasets
- Documentar cambios metodológicos con fecha

---

## 📧 Contacto y Contribuciones

**Proyecto:** Dependency Lab 3.0
**Institución:** [Pendiente]
**Última actualización:** 2026-03-30

---

**Este es un documento vivo que se actualiza conforme avanza el proyecto.**
