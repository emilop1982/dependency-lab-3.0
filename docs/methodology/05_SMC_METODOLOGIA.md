# SMC - METODOLOGÍA COMPLETA
## State Mediating Capacity Index

**Fecha:** 30 de Marzo, 2026
**Versión:** 1.0
**Estado:** 🔄 En desarrollo (cobertura parcial)
**Script:** `scripts/01_build_SMC.R`, `scripts/01_build_SMC_PCA.R`

---

## 📋 Resumen Ejecutivo

El **SMC (State Mediating Capacity Index)** es un índice sintético que mide la **capacidad del Estado para mediar y regular los flujos económicos internacionales**, reflejando su autonomía en políticas productivas, monetarias, fiscales y de inversión extranjera.

**Concepto clave:** SMC mide **cuánto control** tiene el Estado sobre la economía doméstica frente a mercados globales. No mide eficiencia ni calidad institucional, sino **capacidad de intervención**.

**Estado actual:** Desarrollo parcial. Solo 2 de 7 componentes originalmente planificados tienen cobertura completa.

---

## 🎯 Definición

### Fórmula (Versión PCA)

```
SMC = PCA(mva_norm, gfcf_public_norm, kaopen_inv, cbi_inv, fdi_regulation_norm)

Donde cada componente está normalizado en [0, 1]
```

### Interpretación

- **Rango:** [0, 1]
- **0:** Mínima capacidad de mediación estatal (Estado subordinado a mercados)
- **1:** Máxima capacidad de mediación estatal (Estado autónomo)
- **Valores típicos:**
  - Desarrollistas (China, Corea histórico): 0.65-0.85
  - Social-demócratas (Nórdicos): 0.55-0.70
  - Neoliberales (UK, Chile): 0.25-0.45
  - Ultra-liberales (Hong Kong, Singapur): 0.10-0.30

---

## 🔬 Componentes del Índice

### 1. MVA - Manufacturing Value Added

**Variable:** `mva_pct_gdp` (% del PIB)

**Fuente:**
- World Bank: World Development Indicators (WDI)
- Indicador: `NV.IND.MANF.ZS`
- UNIDO (United Nations Industrial Development Organization)

**Período:** 1996-2023

**Normalización:**
```R
mva_norm = (mva_pct_gdp - min) / (max - min)
```
- Dirección: **direct** (mayor MVA = mayor capacidad estatal)

**Interpretación:**
- **Alto MVA** (>25% PIB): Economía industrializada con base productiva diversificada
- **MVA medio** (15-25%): Industrialización intermedia
- **Bajo MVA** (<15%): Economía desindustrializada o primario-exportadora

**Racionalidad teórica:**
- Manufactura = base material del poder estatal (Chang, 2002)
- Economías con sector manufacturero robusto tienen mayor capacidad de:
  - Generar empleo formal
  - Capturar rentas tecnológicas
  - Desarrollar linkages productivos
- Opuesto: Economías rentistas (petróleo, minería) o financiarizadas (UK, USA)

**Cobertura:** 42/42 países ✅

---

### 2. Public GFCF - Public Gross Fixed Capital Formation

**Variable:** `gfcf_public_pct_gdp` (% del PIB)

**Fuente:**
- IMF: Government Finance Statistics (GFS)
- World Bank: World Development Indicators
- National statistical offices

**Período:** 1996-2023

**Normalización:**
```R
gfcf_public_norm = (gfcf_public_pct_gdp - min) / (max - min)
```
- Dirección: **direct** (mayor inversión pública = mayor capacidad estatal)

**Interpretación:**
- **Alta inversión pública** (>8% PIB): Estado activo en infraestructura y desarrollo
- **Inversión media** (4-8%): Inversión pública moderada
- **Baja inversión** (<4%): Estado minimalista, infraestructura privatizada

**Racionalidad teórica:**
- Inversión pública = capacidad fiscal del Estado
- GFCF público alto → Estado puede moldear desarrollo territorial y sectorial
- Incluye:
  - Infraestructura de transporte (carreteras, puertos, aeropuertos)
  - Infraestructura energética
  - Edificios públicos (escuelas, hospitales)
  - Redes de comunicación

**Cobertura:** 42/42 países ✅

---

### 3. KAOPEN - Capital Account Openness (invertido)

**Variable:** `kaopen_inverted` [0, 1]

**Fuente:**
- Chinn, M. D., & Ito, H. (2006, updated 2023)
- URL: http://web.pdx.edu/~ito/Chinn-Ito_website.htm
- Base: IMF Annual Report on Exchange Arrangements and Exchange Restrictions (AREAER)

**Período:** 1996-2023

**Construcción del indicador original:**
KAOPEN se basa en 4 variables binarias del FMI:
1. Existencia de múltiples tipos de cambio
2. Restricciones a transacciones en cuenta corriente
3. Restricciones a transacciones en cuenta de capital
4. Requerimiento de entrega de ingresos por exportaciones

**Normalización e inversión:**
```R
kaopen_norm = (kaopen - min) / (max - min)
kaopen_inverted = 1 - kaopen_norm
```
- Dirección original: Mayor KAOPEN = mayor apertura
- **Inversión:** Mayor `kaopen_inverted` = mayor **control de capitales** = mayor capacidad estatal

**Interpretación:**
- **kaopen_inverted alto** (>0.7): Fuerte control de capitales (China, India histórico)
- **kaopen_inverted medio** (0.4-0.7): Controles selectivos
- **kaopen_inverted bajo** (<0.4): Libre movilidad de capitales (OECD)

**Racionalidad teórica:**
- Control de capitales = autonomía monetaria y cambiaria (Trilemma de Mundell)
- Permite:
  - Fijar tipo de cambio sin perder política monetaria independiente
  - Evitar sudden stops y ataques especulativos
  - Orientar crédito hacia sectores estratégicos
- Referencias: Gallagher (2015), Grabel (2017)

**Cobertura:** 42/42 países ✅

---

### 4. CBI - Central Bank Independence (invertido)

**Variable:** `cbi_inverted` [0, 1]

**Fuente:**
- Garriga, A. C. (2016). "Central Bank Independence in the World: A New Data Set". *International Interactions*, 42(5), 849-868.
- URL: http://www.acarlogarriga.com/
- Base: Análisis legal de estatutos de bancos centrales

**Período:** 1996-2023 (con forward/backward fill)

**Construcción del indicador original:**
Garriga codifica independencia del banco central en 16 dimensiones legales:
- Nombramiento y remoción de directores
- Objetivos explícitos (inflación vs empleo)
- Limitaciones al financiamiento del déficit fiscal
- Control sobre política cambiaria
- Autonomía en política monetaria

**Índice agregado:** `lvaw_garriga` (weighted average) [0, 1]

**Normalización e inversión:**
```R
cbi_norm = lvaw_garriga  # Ya está en [0,1]
cbi_inverted = 1 - cbi_norm
```
- Dirección original: Mayor CBI = mayor independencia del gobierno
- **Inversión:** Mayor `cbi_inverted` = mayor **control gubernamental** sobre banco central = mayor capacidad estatal

**Interpretación:**
- **cbi_inverted alto** (>0.7): Banco central subordinado al gobierno (China, Turquía)
- **cbi_inverted medio** (0.4-0.7): Independencia parcial
- **cbi_inverted bajo** (<0.4): Banco central autónomo (Eurozona, Chile)

**Racionalidad teórica:**
- CBI alta = ortodoxia monetaria, prioridad antiinflacionaria
- CBI baja = heterodoxia, espacio para financiar desarrollo con política monetaria
- Debate:
  - **Mainstream:** CBI alta → menor inflación, mayor credibilidad
  - **Heterodoxo:** CBI alta → política monetaria atada, imposibilidad de financiar desarrollo (Epstein, 2019)

**Actualización:** CBI cambia solo con reformas legales (poco frecuente). Forward/backward fill preserva último valor conocido.

**Cobertura:** 41/42 países (falta 1 país)

---

### 5. FDI Regulation - FDI Regulatory Restrictiveness

**Variable:** `fdi_regulation_norm` [0, 1]

**Fuente:**
- OECD FDI Regulatory Restrictiveness Index
- URL: https://stats.oecd.org/Index.aspx?DataSetCode=FDIINDEX

**Período:** 1997-2023 (frecuencia irregular, típicamente cada 2-3 años)

**Construcción del indicador:**
OECD evalúa restricciones legales a IED en 4 dimensiones:
1. **Equity restrictions:** Límites a participación accionaria extranjera
2. **Screening mechanisms:** Procedimientos de aprobación previa
3. **Restrictions on key personnel:** Requisitos de nacionalidad para directores/gerentes
4. **Operational restrictions:** Limitaciones operativas (ej: repatriación de utilidades)

**Sectores evaluados:** 22 sectores económicos (manufactura, servicios, primario)

**Índice agregado:** Promedio ponderado sectorial [0, 1]

**Normalización:**
```R
fdi_regulation_norm = fdi_index  # Ya está en [0,1] por OECD
```
- Dirección: Mayor valor = **más restrictivo** = mayor capacidad estatal
- **No requiere inversión** (ya orientado correctamente para SMC)

**Interpretación:**
- **Alta restricción** (>0.3): Fuerte control estatal sobre IED (China, Indonesia)
- **Restricción media** (0.1-0.3): Controles selectivos
- **Baja restricción** (<0.1): Política de puertas abiertas (OECD promedio)

**Racionalidad teórica:**
- Regulación de IED = control sobre propiedad de activos productivos
- Permite:
  - Proteger sectores estratégicos
  - Imponer requisitos de contenido local
  - Evitar desnacionalización económica
- Referencias: UNCTAD World Investment Report, Gallagher & Zarsky (2007)

**Limitación crítica:** Solo 39/42 países
- **Países faltantes:** Bolivia (BOL), Ecuador (ECU), Paraguay (PRY)
- Razón: OECD FDI Index tiene cobertura limitada a OECD + economías grandes

**Cobertura:** 39/42 países ⚠️

---

### 6. [PENDIENTE] Public Employment

**Variable:** `public_employment_pct_total` (% del empleo total)

**Fuente esperada:**
- ILO (International Labour Organization)
- OECD Government at a Glance
- National statistical offices

**Estado:** ❌ No disponible
- Datos muy fragmentados
- Definiciones inconsistentes entre países
- Solo OECD tiene series comparables (23 países)

**Interpretación esperada:**
- Alto empleo público → Mayor peso del Estado en economía, mayor capacidad de implementar políticas

**Cobertura:** 0/42 países

---

### 7. [REMOVIDO] Monetary Sovereignty

**Variable:** `monetary_sov` (clasificación régimen cambiario)

**Fuente:**
- Ilzetzki, Reinhart & Rogoff (2019). "Exchange Rate Arrangements in the 21st Century"

**Estado:** ⚠️ Removido de versión PCA

**Razones para remoción:**
1. **Redundancia conceptual:** Correlaciona >0.85 con KAOPEN + CBI
2. **Problemas de codificación:** Régimen de facto vs de jure difiere
3. **Colinealidad:** Genera problemas en PCA

**Cobertura:** 42/42 países (pero removido del índice)

---

## 📊 Métodos de Agregación

### Opción 1: Promedio Aritmético Simple

**Script:** `scripts/01_build_SMC.R`

```R
SMC_index = (mva_norm + gfcf_public_norm + kaopen_inv +
             cbi_inv + fdi_regulation_norm + monetary_sov) / 6
```

**Características:**
- ✅ Simplicidad e interpretabilidad
- ✅ Robustez a datos faltantes (promedio de disponibles)
- ❌ Asume igual peso para todos los componentes
- ❌ No captura estructura latente de covarianza

**Uso:** Análisis exploratorio, verificación de robustez

---

### Opción 2: Principal Component Analysis (PCA)

**Script:** `scripts/01_build_SMC_PCA.R`

```R
# Componentes: MVA, GFCF_public, KAOPEN_inv, CBI_inv, FDI_regulation
# (monetary_sov REMOVIDO)

pca_result <- PCA(smc_components, scale.unit = TRUE, ncp = 5, graph = FALSE)

PC1 <- pca_result$ind$coord[, 1]

# Normalizar a [0,1]
SMC_index = (PC1 - min(PC1)) / (max(PC1) - min(PC1))
```

**Parámetros:**
- `scale.unit = TRUE`: Estandariza variables (media=0, sd=1) antes de PCA
- `ncp = 5`: Calcula 5 componentes principales
- Extracción: PC1 (primer componente)

**Reversión de signo:**
```R
# Si PC1 correlaciona negativamente con indicadores de capacidad, invertir
if(cor(PC1, gfcf_public_norm) < 0) {
  PC1 <- -PC1
}
```

**Ventajas:**
- ✅ Captura estructura latente de covarianza
- ✅ Ponderaciones endógenas (no arbitrarias)
- ✅ Reduce dimensionalidad preservando información
- ✅ Consistente con metodología SDI v2.0

**Desventajas:**
- ❌ Menos interpretable que promedio simple
- ❌ Requiere >3 componentes disponibles por observación

**Varianza explicada esperada:** PC1 ~40-50% de varianza total

**Uso:** **Índice oficial** para análisis cuantitativo

---

## 🗂️ Cobertura de Datos

### Por Componente

| Componente | Países | Cobertura | Años | Fuente |
|------------|--------|-----------|------|--------|
| **MVA** | 42/42 | ✅ 100% | 1996-2023 | World Bank WDI |
| **Public GFCF** | 42/42 | ✅ 100% | 1996-2023 | IMF GFS, WDI |
| **KAOPEN** | 42/42 | ✅ 100% | 1996-2023 | Chinn & Ito |
| **CBI** | 41/42 | ⚠️ 98% | 1996-2023 | Garriga |
| **FDI Regulation** | 39/42 | ⚠️ 93% | 1997-2023 | OECD |
| ~~Public Employment~~ | 0/42 | ❌ 0% | - | No disponible |
| ~~Monetary Sovereignty~~ | - | 🚫 Removido | - | Redundante |

### Completitud

- **Cobertura completa (5/5 componentes):** 39 países
- **Cobertura parcial (4/5):** 3 países (BOL, ECU, PRY - falta FDI regulation)
- **Sin cobertura (<3/5):** 0 países

**Criterio de validez PCA:** Mínimo 3 de 5 componentes para calcular SMC_index

---

## 📈 Resultados Esperados

### Top Countries (Alta Capacidad Estatal)

| País | SMC (est.) | Características |
|------|-----------|-----------------|
| **China** | 0.85 | Alta MVA, controles de capital, regulación IED, BC dependiente, inversión pública |
| **Norway** | 0.72 | Alta inversión pública, controles petroleros, welfare state |
| **South Korea** | 0.68 | Alta MVA, política industrial activa |
| **India** | 0.65 | Controles de capital, regulación IED, gran sector público |
| **Russia** | 0.63 | Control estatal de sectores estratégicos (energía) |

### Bottom Countries (Baja Capacidad Estatal)

| País | SMC (est.) | Características |
|------|-----------|-----------------|
| **Netherlands** | 0.25 | BC independiente, libre movilidad de capitales, bajo MVA |
| **Ireland** | 0.22 | Paraíso fiscal, BC independiente (ECB), bajo MVA |
| **Belgium** | 0.20 | BC independiente (ECB), libre movilidad de capitales |
| **Switzerland** | 0.18 | BC ultra-independiente, baja intervención estatal |
| **Denmark** | 0.15 | Modelo neoliberal nórdico, BC independiente |

---

## 💻 Implementación Computacional

### Pipeline de Cálculo

```bash
# 1. Extraer datos raw de fuentes
Rscript scripts/00_data_extraction/SMC/01_kaopen.R
Rscript scripts/00_data_extraction/SMC/02_cbi.R
Rscript scripts/00_data_extraction/SMC/03_fdi_regulation.R
# ... (MVA y GFCF_public de WDI)

# 2. Construir base SMC consolidada
Rscript scripts/01_build_SMC.R

# 3. Calcular SMC_index con PCA
Rscript scripts/01_build_SMC_PCA.R

# 4. Integrar en MACRODATABASE
Rscript scripts/07_integrate_SMC_in_V9.R
```

### Archivos de Salida

```
data/processed/
├── SMC.csv                    # Base consolidada con 5-6 componentes
├── SMC_PCA_results.csv        # Resultados PCA detallados
├── SMC_PCA_variance.csv       # Varianza explicada por PC1-PC5
└── SMC_analysis.csv           # Estadísticas descriptivas
```

---

## ⚠️ Limitaciones Críticas

### 1. Cobertura Incompleta de Componentes

**Problema:** Solo 5 de 7 componentes originalmente propuestos disponibles

**Componentes faltantes:**
- Public Employment: 0/42 países
- Monetary Sovereignty: Removido por redundancia

**Impacto:** SMC mide **capacidad estatal** de forma **incompleta**. Faltan dimensiones clave como:
- Tamaño del sector público
- Empresas estatales (% PIB)
- Subsidios y transferencias

**Solución futura:** Incorporar datos de:
- OECD Government at a Glance (public employment)
- Fortune Global 500 (state-owned enterprises)

---

### 2. Sesgo OECD en FDI Regulation

**Problema:** FDI Regulation solo disponible para 39/42 países

**Países excluidos:** BOL, ECU, PRY (todos América Latina, no-OECD)

**Sesgo:** Subestima capacidad estatal de periferias que no reportan a OECD

**Solución temporal:** Calcular SMC con 4/5 componentes para estos 3 países

---

### 3. Direccionalidad de Componentes

**Pregunta conceptual:** ¿Mayor capacidad estatal = mejor?

**Ambigüedad normativa:**
- SMC alto puede reflejar:
  - ✅ Estado desarrollista eficaz (China, Korea)
  - ❌ Estado autoritario ineficiente (Turkmenistán, Venezuela)

**Aclaración:** SMC mide **capacidad** (power), no **calidad** (performance)

**Uso apropiado:** Variable independiente en modelos causales, NO índice de "buen gobierno"

---

### 4. Interpretación de CBI

**Debate teórico:** ¿CBI alta es buena o mala para desarrollo?

**Visión mainstream (FMI/BM):**
- CBI alta → menor inflación, mayor credibilidad
- CBI baja → tentación inflacionaria, inconsistencia temporal

**Visión heterodoxa (Epstein, Grabel):**
- CBI alta → política monetaria atada, subordinación a finanzas
- CBI baja → espacio fiscal, financiamiento del desarrollo

**Posición de SMC:** CBI baja = mayor capacidad estatal (agnóstico sobre eficiencia)

---

## 📚 Referencias Teóricas

### Capacidad Estatal

1. **Evans, P.** (1995). *Embedded Autonomy: States and Industrial Transformation*. Princeton University Press.
   - Concepto de "autonomía embebida" del Estado desarrollista

2. **Wade, R.** (1990). *Governing the Market: Economic Theory and the Role of Government in East Asian Industrialization*. Princeton University Press.
   - Estado como coordinador de industrialización (Corea, Taiwán)

3. **Chang, H. J.** (2002). *Kicking Away the Ladder: Development Strategy in Historical Perspective*. Anthem Press.
   - Crítica a políticas neoliberales, defensa de intervención estatal

### Control de Capitales

4. **Gallagher, K. P.** (2015). *Ruling Capital: Emerging Markets and the Reregulation of Cross-Border Finance*. Cornell University Press.
   - Justificación de controles de capital en mercados emergentes

5. **Grabel, I.** (2017). *When Things Don't Fall Apart: Global Financial Governance and Developmental Finance in an Age of Productive Incoherence*. MIT Press.
   - Heterogeneidad de regímenes cambiarios y de capitales

### Independencia de Bancos Centrales

6. **Epstein, G.** (2019). *What's Wrong with Modern Money Theory?*. Palgrave Macmillan.
   - Crítica heterodoxa a independencia de bancos centrales

7. **Garriga, A. C.** (2016). "Central Bank Independence in the World: A New Data Set". *International Interactions*, 42(5), 849-868.
   - Dataset de CBI usado en SMC

### Regulación de IED

8. **Gallagher, K. P., & Zarsky, L.** (2007). *The Enclave Economy: Foreign Investment and Sustainable Development in Mexico's Silicon Valley*. MIT Press.
   - Crítica a liberalización de IED sin regulación

---

## ✅ Validación Empírica

### Correlaciones Esperadas

**SMC debería correlacionar positivamente con:**
- Inversión pública (% PIB)
- Empleo manufacturero (% total)
- Política industrial activa (indicadores cualitativos)

**SMC debería correlacionar negativamente con:**
- Volatilidad cambiaria
- Spreads soberanos (parcialmente)
- Dependencia de commodities (parcialmente)

**SMC NO debería correlacionar con:**
- Calidad institucional (World Bank Governance Indicators)
- Democracia (Polity IV) - capacidad ≠ régimen político

### Test Empírico

```R
# Correlación SMC vs Public Investment
cor(SMC_index, gfcf_public_pct_gdp, use = "complete.obs")
# Esperado: 0.7-0.9 (componente directo)

# Correlación SMC vs Financialization
cor(SMC_index, financial_assets_pct_gdp, use = "complete.obs")
# Esperado: -0.4 a -0.6 (Estados fuertes menos financiarizados)
```

---

## 🔄 Roadmap de Desarrollo

### Fase 1: Base Mínima ✅ (Completada)

- [x] MVA, Public GFCF, KAOPEN, CBI, FDI Regulation
- [x] Cálculo con PCA
- [x] Integración en MACRODATABASE V9/V10

### Fase 2: Expansión de Componentes ⏳ (Pendiente)

- [ ] Agregar Public Employment (OECD + manual coding)
- [ ] Agregar State-Owned Enterprises (% PIB)
- [ ] Agregar Trade Policy (tariff rates, NTBs)

### Fase 3: Validación ⏳ (Pendiente)

- [ ] Correlaciones con indicadores de desarrollo
- [ ] Análisis de series temporales (cambios en SMC)
- [ ] Comparación con índices alternativos (Economic Freedom, etc.)

---

## 📧 Contacto

**Proyecto:** Dependency Lab 3.0
**Script principal:** `scripts/01_build_SMC_PCA.R`
**Última actualización:** 2026-03-30

---

**⚠️ ADVERTENCIA:** SMC está en desarrollo. Cobertura de componentes es parcial (5/7). Usar con precaución en análisis cuantitativos. Índice mide **capacidad estatal** (power), NO **calidad institucional** (performance).
