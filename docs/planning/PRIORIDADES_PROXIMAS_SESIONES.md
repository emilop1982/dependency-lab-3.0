# PRIORIDADES PRÓXIMAS SESIONES

## 🎯 ORDEN DE EJECUCIÓN

### ✅ ACTUAL: Opción C - Revisión Dashboard Tabs
**Razón:** Presentación mañana 27/03/2026
**Urgencia:** CRÍTICA

**Tareas:**
1. ✅ Cambio CRÍTICO: Migrar mapas de CARTO → Tianditu (天地图)
   - Incluye línea de 10 segmentos Mar del Sur de China
   - Taiwan representado correctamente
   - Inset 南海诸岛 (Mar del Sur de China)
   - WGS-84 nativo compatible con deck.gl/MapLibre

2. Revisar tabs del dashboard:
   - CH Tab (Capital Hierarchy)
   - ESR Tab (Expanded Social Reproduction)
   - DD/FD Tabs (Distributive/Financial Dependency)
   - SDI Overview Tab
   - Rankings Tab
   - Time Series Tab
   - AI Reports Tab

3. Decisión sobre SDI Components Tab (obsoleto desde cambio SMC 6→5)

**Entregables para presentación:**
- Mapas con estándar cartográfico chino
- Dashboard tabs funcionando correctamente
- Visualizaciones actualizadas

---

### 🔄 SIGUIENTE: Opción B - Construir SCR v0.1
**Objetivo:** Completar índice State-Capital Relations

**Tareas pendientes:**
1. Descargar datos manualmente:
   - IMF Financial Access Survey (banca pública)
     - Seguir: `data/input/SCR/INSTRUCTIONS_IMF_FAS_DOWNLOAD.csv`
     - Guardar: `data/input/SCR/IMF_FAS_public_banking.csv`

   - ICTD Government Revenue Dataset (progresividad fiscal)
     - Seguir: `data/input/SCR/INSTRUCTIONS_ICTD_GRD_DOWNLOAD.csv`
     - Guardar: `data/input/SCR/ICTD_GRD_fiscal_progressivity.csv`

2. Crear scripts de procesamiento:
   - `scripts/00_data_extraction/SCR/02_process_imf_fas.R`
   - `scripts/00_data_extraction/SCR/04_process_ictd.R`

3. **P3**: Expandir capital flight data (3-4 hrs)
   - Extender datos existentes de capital flight
   - Normalizar y preparar para SCR

4. **P6**: Descargar ILO + ITUC labor data (1 hr)
   - Derechos laborales / sindicalización
   - International Labour Organization
   - International Trade Union Confederation

5. Construir SCR v0.1:
   - Combinar 4 componentes:
     1. Banca pública (IMF FAS)
     2. Progresividad fiscal (ICTD)
     3. Capital flight (extendido)
     4. Derechos laborales (ILO/ITUC)
   - PCA para agregación
   - Validación y normalización

**Tiempo estimado:** 8-10 hrs

---

### 📊 DESPUÉS: Opción A - Completar Visualizaciones Académicas
**Objetivo:** Finalizar P1 y P2 para publicación

**Tareas pendientes:**
1. **P2**: SDI v1.5 vs v2.0 comparative analysis (2-3 hrs)
   - Ejecutar: `scripts/08_compare_SDI_v1.5_vs_v2.0.R`
   - Scatter plot con línea 45°
   - Identificar cambios significativos en ranking
   - Análisis de qué países mejoraron/empeoraron
   - Explicar razones metodológicas

2. Visualizaciones adicionales para paper:
   - Mapas por año (series temporales geográficas)
   - Animación evolución SDI 2001-2023
   - Análisis convergencia/divergencia regional
   - Heatmaps de correlaciones entre componentes
   - Descomposición de varianza por región

3. Documentación metodológica:
   - Actualizar `docs/SDI_v2.0_METHODOLOGY_COMPLETE.md`
   - Documentar cambio SMC 6→5 componentes
   - Justificación eliminación monetary_sov
   - Mejoras en PCA (42.6% vs 37.9%)

**Tiempo estimado:** 4-6 hrs

---

## 📋 TRACKING DE TAREAS P1-P12

### Sprint Tasks del Master Document

- ✅ **P1 (parcial)**: Visualizaciones SDI v2.0 - 70% completado
  - ✅ Mapas mundiales
  - ✅ Series temporales regionales
  - ✅ Scatter plots
  - ⏳ Comparación v1.5 vs v2.0 pendiente

- 🔲 **P2**: Comparative analysis SDI v1.5 vs v2.0 - NO INICIADO

- 🔲 **P3**: Capital flight data expansion - NO INICIADO

- 🔄 **P4**: IMF FAS download - 50% (infraestructura lista)

- 🔄 **P5**: ICTD GRD download - 50% (infraestructura lista)

- 🔲 **P6**: ILO/ITUC labor data - NO INICIADO

- 🔲 **P7-P8**: Build DAI v0.1 - NO INICIADO

- 🔲 **P9-P12**: SRO qualitative cases - NO INICIADO

---

## 🗓️ CALENDARIO ESTIMADO

### Semana 1 (27 Mar - 2 Abr)
- ✅ Día 1 (27 Mar): Presentación + revisión dashboard tabs (Opción C)
- Día 2: Construir SCR v0.1 - Parte 1 (descargas + procesamiento)
- Día 3: Construir SCR v0.1 - Parte 2 (capital flight + labor)
- Día 4: Construir SCR v0.1 - Parte 3 (PCA + validación)
- Día 5: Completar visualizaciones académicas (P1 + P2)

### Semana 2 (3-9 Abr)
- Construir DAI v0.1 (P7-P8)
- Casos SRO Vietnam/Indonesia (P9-P11)
- África expansion plan (P12)

---

## ⚠️ ISSUES CRÍTICOS IDENTIFICADOS

### 1. FDI Regulation Component (SMC)
**Problema:** China (0.214) aparece con menos regulación FDI que Tailandia (0.268)
**Causa:** OECD mide restricciones formales, no capacidad estatal real
**Estado:** Documentado, pendiente decisión metodológica
**Opciones:**
- A) Eliminar (como se hizo con monetary_sov)
- B) Reemplazar con otro indicador
- C) Ajuste manual para casos como China

### 2. SDI Components Tab
**Problema:** Obsoleto desde cambio SMC 6→5 componentes
**Estado:** Requiere decisión
**Opciones:**
- A) Eliminar completamente
- B) Actualizar con nueva descomposición

### 3. Mapas en Dashboard
**Problema:** CARTO no incluye estándar cartográfico chino
**Solución:** ✅ Migración a Tianditu (en curso)

---

## 📊 MÉTRICAS DE PROGRESO

### Índices (5 totales)
- ✅ Completos: 4/5 (SDI, SMC, CH, ESR)
- 🔄 En construcción: 1/5 (SCR - 50%)
- 🔲 Pendientes: 2/5 (DAI, SRO)

### Sprint Tasks (12 totales)
- ✅ Completados: 0/12
- 🔄 En progreso: 3/12 (P1, P4, P5)
- 🔲 Pendientes: 9/12

### Visualizaciones
- ✅ Generadas: 22 archivos PNG
- 🔄 Pendientes: Comparación v1.5 vs v2.0

### Plataforma
- ✅ Backend: Funcionando
- ✅ Frontend: Actualizado (SMC 5 componentes)
- 🔄 Mapas: Migración a Tianditu en curso
- ⚠️ Dashboard tabs: Revisión pendiente

---

**Última actualización:** 26 de marzo de 2026
**Próxima acción:** Migrar mapas a Tianditu para presentación 27/03
