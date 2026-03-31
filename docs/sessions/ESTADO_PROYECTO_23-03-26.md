# 📊 ESTADO DEL PROYECTO - 23 Marzo 2026

**Proyecto**: Dependency Lab 3.0
**Última actualización**: 23 Marzo 2026

---

## ✅ COMPLETADO

### 1. **SDI v2.0** ✅ 100% COMPLETADO

**Archivos generados**:
- ✅ `data/processed/FD_v2.0_panel.csv`
- ✅ `data/processed/ESR_v2_panel.csv`
- ✅ `data/processed/DD_adjusted_panel.csv`
- ✅ `data/processed/FD_adjusted_panel.csv`
- ✅ `data/processed/SDI_v2.0_PANEL.csv`
- ✅ `data/processed/SDI_v2.0_RANKING_2023.csv`
- ✅ `data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv`
- ✅ `docs/SDI_v2.0_METHODOLOGY_COMPLETE.md`

**Resultados**:
- 681 observaciones completas (2001-2023)
- 30 países con datos completos
- PC1 explica 47.0% de varianza
- Rankings coherentes con teoría de dependencia

**Cambios implementados vs SDI v1.5**:
1. FD_v2.0: Usa deuda en moneda extranjera (fc_debt_ratio)
2. FD_adj: Modulado por Currency Hierarchy (CH)
3. DD_adj: Modulado por ESR_v2
4. ESR_v2: Usa life_expectancy en lugar de health_exp

---

### 2. **ESR (Expanded Social Reproduction)** ✅ 100% COMPLETADO

**Versiones**:
- ✅ ESR_v1: Con health_exp (gasto en salud)
- ✅ ESR_v2: Con life_expectancy (esperanza de vida)

**Archivos**:
- `data/processed/ESR_with_index.csv` (v1)
- `data/processed/ESR_v2_panel.csv` (v2)

**Cobertura**: 42 países, 1996-2023, 1,176 observaciones

**Componentes** (5):
1. Health (life_expectancy en v2, health_exp en v1)
2. Education expenditure
3. Female labor force participation
4. Maternal mortality ratio (inverted)
5. Food sovereignty

---

### 3. **CH (Currency Hierarchy)** ✅ 100% COMPLETADO

**Archivo**: `data/processed/CH.csv`

**Cobertura**: 42 países, 1996-2023, 1,176 observaciones

**Componentes** (4):
1. fc_debt_inverted (Foreign Currency Debt - invertido)
2. sdr_weight_norm (SDR basket weight)
3. swap_access (Central Bank swap lines)
4. fx_reserves_share_norm (FX reserves share)

---

### 4. **SMC (State Mediating Capacity)** ✅ 100% COMPLETADO

**Archivo**: `data/processed/SMC.csv`

**Cobertura**: 42 países, 1996-2023, 3,268 observaciones (100% completas)

**Componentes** (6):
1. mva_norm (Manufacturing value added)
2. gfcf_public_norm (Public investment)
3. kaopen_inverted (Capital controls)
4. cbi_inverted (Central bank dependence)
5. fdi_regulation_norm (FDI regulation)
6. monetary_sov (Monetary sovereignty)

**Reportes**:
- ✅ `reports/SMC_ANALISIS_COMPLETO.md`
- ✅ `reports/SMC_COBERTURA_DETALLADA.md`

**Rankings**:
- Top 3: Tailandia (0.566), China (0.550), India (0.541)
- Bottom 3: Irlanda (0.108), Luxemburgo (0.083), Países Bajos (0.071)

---

## ⏳ PENDIENTE

### 1. **Integración SMC en MACRODATABASE_V9** ❌

**Estado**: SMC calculado pero NO integrado en MACRODATABASE_V9

**Acción requerida**:
- Agregar SMC_index y sus 6 componentes a MACRODATABASE_V9
- Actualizar diccionario de variables

---

### 2. **Análisis comparativo SDI v1.5 vs v2.0** ❌

**Estado**: No ejecutado

**Acción requerida**:
- Cargar SDI v1.5 de `scripts/SDI-Lopez-2025/01_data/processed/SDI_v1.5_PANEL.csv`
- Comparar rankings 2020 (último año común)
- Scatter plot v1.5 vs v2.0
- Análisis de cambios por país
- Identificar países que suben/bajan

---

### 3. **Visualizaciones** ❌

**Estado**: No generadas para SDI v2.0

**Visualizaciones pendientes**:
- Mapas mundiales (SDI v2.0, FD_adj, DD_adj, CH, ESR_v2, SMC)
- Series temporales países clave (2001-2023)
- Rankings por dimensión
- Scatter plots:
  - CH × FD_adj
  - ESR_v2 × DD_adj
  - SMC × SDI v2.0
- Comparación v1.5 vs v2.0

---

### 4. **Documentación metodológica CH y SMC** ⚠️

**Estado**: Parcial

**Pendiente**:
- Documentación metodológica completa de CH (similar a SDI_v2.0_METHODOLOGY)
- Documentación metodológica completa de SMC
- Integración de CH y SMC en narrativa general del proyecto

---

### 5. **Expansión geográfica** ❌

**Estado**: No iniciado

**Países perdidos** (12):
- Sin datos CH/FD: República Dominicana, El Salvador, Guatemala, Honduras, Nicaragua, Venezuela
- Datos incompletos: Bolivia, Ecuador, Nueva Zelanda, Paraguay, Sudáfrica, Uruguay

**Opciones**:
1. Imputación de fc_debt_ratio para países sin datos BIS
2. Métodos alternativos de estimación CH
3. Aceptar cobertura actual (30 países)

---

## 📋 TAREAS PRIORITARIAS

### Opción A: Consolidar lo existente (2-3 horas)
1. ✅ Integrar SMC en MACRODATABASE_V9
2. ✅ Generar visualizaciones clave
3. ✅ Documentar CH y SMC metodológicamente
4. ✅ Análisis comparativo SDI v1.5 vs v2.0

### Opción B: Ampliar primero (5-8 horas)
1. Investigar imputación/estimación para países perdidos
2. Recalcular SDI v2.0 con cobertura ampliada
3. Luego consolidar con visualizaciones y documentación

---

## 🎯 DECISIÓN REQUERIDA

**¿Qué ruta seguir?**

**A. Consolidar lo existente primero** (recomendado)
- SDI v2.0 con 30 países está teóricamente coherente
- Permite publicar resultados completos
- Expansión geográfica puede ser fase posterior

**B. Ampliar cobertura primero**
- Mejora representatividad (especialmente América Latina)
- Requiere investigación metodológica adicional
- Mayor riesgo de introducir sesgos con imputación

---

**¿Cuál prefieres: A (consolidar) o B (ampliar)?**
