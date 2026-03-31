# SESIÓN 25/03/2026 - Revisión y Corrección SMC

## 🎯 OBJETIVO
Revisar y corregir problemas conceptuales en el índice State Mediating Capacity (SMC)

---

## ✅ PROBLEMAS IDENTIFICADOS Y RESUELTOS

### 1. SMC_monetary_sov - ELIMINADO COMPLETAMENTE

**Problema Detectado:**
- China (0.349) tenía MENOR soberanía monetaria que Tailandia (0.8)
- Resultado contradictorio con la realidad

**Causa Raíz:**
El componente `SMC_monetary_sov` confundía:
- **Tipo de régimen cambiario** (clasificación Ilzetzki-Reinhart-Rogoff)
- Con **capacidad/soberanía monetaria** del estado

Ejemplos del problema:
- China: "Crawling peg/managed" → 0.4 (bajo)
- Tailandia: "Managed floating" → 0.8 (alto)
- La clasificación no mide CONTROL sino TIPO de régimen

**Solución Implementada: OPCIÓN A - Eliminación Total**

Razones:
1. **Redundancia conceptual**: KAOPEN + CBI ya capturan soberanía monetaria
   - KAOPEN: Control de cuenta de capital
   - CBI: Independencia del banco central
2. **Problema metodológico**: Confunde tipo con capacidad
3. **Mejora empírica**: PC1 explica MEJOR la varianza sin este componente

---

## 🔧 CAMBIOS TÉCNICOS IMPLEMENTADOS

### A. Recálculo SMC con 5 componentes

**Script R modificado:** `scripts/01_build_SMC_PCA.R`

**Componentes finales SMC:**
1. `SMC_mva` - Manufacturing Value Added (% GDP)
2. `SMC_gfcf_public` - Public Gross Fixed Capital Formation (% GDP)
3. `SMC_kaopen` - Capital Account Openness (Chinn-Ito, invertido)
4. `SMC_cbi` - Central Bank Independence (invertido)
5. `SMC_fdi_regulation` - FDI Regulatory Restrictiveness

**Eliminado:**
- ~~`SMC_monetary_sov`~~ - Eliminado completamente

**Resultados PCA:**
```
ANTES (6 componentes):
- PC1 varianza explicada: 37.9%
- China SMC: valor incorrecto

DESPUÉS (5 componentes):
- PC1 varianza explicada: 42.6% ✅ MEJORÓ
- China SMC: 0.715 (más alto) ✅ CORRECTO
- Tailandia SMC: 0.554
- India SMC: 0.531
```

**Base de datos actualizada:**
- Archivo: `data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv`
- Observaciones actualizadas: 11,544
- Backup creado: `MACRODATABASE_V9_OFFICIAL_backup_before_SMC_PCA.csv`
- Archivo varianza: `data/processed/MACRODATABASE_V9/SMC_PCA_variance.csv`

### B. Backend actualizado

**Archivos modificados:**

1. **`backend/ResearchAutomation.API/Controllers/SMCController.cs`**
   - Eliminado `SMC_monetary_sov` de ComponentColumns (líneas 23-31)
   - Eliminado de listas por defecto (líneas 86, 138)
   - Eliminado de switch statements (líneas 198-206, 285-294, 309-317)

2. **`backend/ResearchAutomation.API/Models/DTOs/SMC/SMCComponentsResponse.cs`**
   - Eliminada propiedad `SMC_monetary_sov` de `CountrySMCComponents`
   - Eliminada de `SMCComponentStatistics`

**Estado:** Backend reiniciado y funcionando en puerto 6001

### C. Frontend actualizado

**Archivo:** `frontend/public/dashboard-with-ai-reports.html`

**Cambios:**
1. **Metadata actualizado** (líneas 5491-5523)
   - Eliminado `SMC_monetary_sov` de `smcComponentMetadata`
   - Ahora solo 5 componentes

2. **Radar Chart actualizado** (líneas 12350-12363)
   - Función `createSMCComponentRadarChart()`
   - Cambiado de 6 a 5 ejes
   - Eliminado eje "Monetary Sovereignty"

3. **Stacked Bar Chart actualizado** (líneas 12440-12446)
   - Función `createSMCComponentStackedBar()`
   - Cambiado de 6 a 5 componentes

4. **API Request actualizado** (línea 11367)
   - Ahora solicita solo 5 componentes

---

## ⚠️ PROBLEMAS IDENTIFICADOS (PENDIENTES)

### 2. SMC_fdi_regulation - PROBLEMA CONCEPTUAL SIMILAR

**Problema Detectado:**
- China (0.214) tiene MENOR valor que Tailandia (0.268) y Malasia (0.257)
- China aparece en 4to lugar en regulación FDI
- No refleja la realidad del control estatal chino sobre FDI

**Análisis del Problema:**

**Datos OECD FDI Regulatory Restrictiveness Index (2020):**
```
Tailandia: 0.268
Malasia:   0.257
China:     0.214
```

**Tendencia histórica China:**
- 1997: 0.625 (muy restrictivo)
- 2010: 0.436
- 2015: 0.395
- 2020: 0.214 (liberalizado)

**Causa Raíz:**
Similar al problema de `monetary_sov`, el índice OECD mide:
- **Restricciones formales/legales** (equity limits, screening requirements)
- ✅ China HA liberalizado formalmente (eliminar equity caps, reducir screening)

Pero NO mide:
- ❌ Controles administrativos informales
- ❌ Mecanismos de control partido-estado
- ❌ Política industrial (Made in China 2025)
- ❌ Revisiones de seguridad nacional (ampliadas)
- ❌ Requisitos de transferencia tecnológica (informales)
- ❌ Leyes de seguridad de datos (post-2020)
- ❌ Protección sectores estratégicos (dual circulation)

**Conclusión:**
OECD mide "openness formal" → China abrió formalmente
SMC necesita "state capacity to control" → China tiene MÁS capacidad

**Estado:** PENDIENTE para revisión posterior

---

## 📊 TABS DEL DASHBOARD - ESTADO DE REVISIÓN

### Tabs Revisados:
✅ **SMC Tab** - Corregido (5 componentes, PCA recalculado)

### Tabs con Problemas Conocidos:
⚠️ **SDI Components Tab** - YA NO TIENE SENTIDO
- Mostraba descomposición del SDI antiguo
- Con SMC recalculado, esta visualización está desactualizada
- **Acción requerida:** Decidir si eliminar o actualizar

### Tabs Pendientes de Revisión (mañana):
- ⏳ CH Tab (Capital Hierarchy)
- ⏳ ESR Tab (Essential Social Reproduction)
- ⏳ DD Tab (Development Differential)
- ⏳ FD Tab (Financial Dependency)
- ⏳ SDI Overview Tab
- ⏳ Rankings Tab
- ⏳ Time Series Tab
- ⏳ AI Reports Tab

---

## 📁 ARCHIVOS MODIFICADOS

### Scripts R:
- `scripts/01_build_SMC_PCA.R` - Recalculado con 5 componentes

### Backend C#:
- `backend/ResearchAutomation.API/Controllers/SMCController.cs`
- `backend/ResearchAutomation.API/Models/DTOs/SMC/SMCComponentsResponse.cs`
- `backend/ResearchAutomation.API/Models/DTOs/SMC/SMCComponentsRequest.cs` (sin cambios necesarios)

### Frontend:
- `frontend/public/dashboard-with-ai-reports.html`

### Datos:
- `data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv` - Actualizado
- `data/processed/MACRODATABASE_V9/SMC_PCA_results.csv` - Nuevo
- `data/processed/MACRODATABASE_V9/SMC_PCA_variance.csv` - Nuevo
- `data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL_backup_before_SMC_PCA.csv` - Backup

---

## 🎓 LECCIONES APRENDIDAS

### 1. Validez Conceptual > Disponibilidad de Datos
- No usar indicadores solo porque están disponibles
- Verificar que midan el CONCEPTO teórico requerido
- China es buen "test case" para detectar problemas conceptuales

### 2. Redundancia puede ser Ruido
- Eliminar `monetary_sov` MEJORÓ la varianza explicada (42.6% vs 37.9%)
- Componentes redundantes pueden agregar ruido en vez de señal
- PCA beneficia de componentes ortogonales

### 3. Formal vs Informal
- Índices internacionales tienden a medir aspectos formales/legales
- Capacidad estatal incluye mecanismos informales/administrativos
- Especialmente importante para estados desarrollistas (China, Singapur)

---

## 📋 PRÓXIMOS PASOS

### Inmediato (próxima sesión):
1. **Revisar tabs restantes** del dashboard
   - Verificar que visualizaciones usen datos actualizados
   - Identificar otros problemas conceptuales/técnicos

2. **Decisión sobre SDI Components Tab**
   - Eliminar si está obsoleto
   - Actualizar si es relevante

### Mediano plazo:
3. **Resolver FDI regulation component**
   - Opciones: eliminar, reemplazar, o ajustar manualmente
   - Requiere decisión teórica/metodológica

4. **Revisión integral SMC methodology**
   - Documentar cambios en metodología
   - Actualizar papers/reportes si es necesario

### Largo plazo:
5. **Validación completa SDI v2.0**
   - Verificar que todos los componentes midan conceptos correctos
   - Análisis de sensibilidad
   - Comparación con SDI v1.5

---

## 📊 MÉTRICAS DE CALIDAD

### PCA Quality:
- ✅ PC1 varianza: 42.6% (> 35% threshold)
- ✅ Cumulative PC1-PC3: 79.7%
- ✅ Interpretación unidimensional válida

### Data Coverage:
- ✅ 11,544 observaciones actualizadas
- ✅ Países: ~130
- ✅ Período: 1995-2023

### System Status:
- ✅ Backend: Funcionando (puerto 6001)
- ✅ Frontend: Actualizado
- ✅ Database: Actualizada y respaldada
- ⚠️ SDI Components Tab: Requiere atención

---

**Fecha:** 25 de marzo de 2026
**Duración sesión:** ~3 horas
**Estado general:** ✅ Problema principal resuelto, mejoras significativas en SMC
