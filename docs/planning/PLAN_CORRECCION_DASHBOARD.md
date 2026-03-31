# PLAN CORRECCIÓN DASHBOARD - DEPENDENCY LAB 3.0

**Fecha:** 26/03/2026
**Objetivo:** Diagnosticar y arreglar todos los tabs del dashboard existente

---

## 📊 INVENTARIO DASHBOARD ACTUAL

### Main Research Contributions (4 tabs)
1. ✅ **SDI Interactive Map** (`sdi-map`) - FUNCIONANDO
2. ✅ **SMC Analysis** (`smc-analysis`) - FUNCIONANDO
3. ⏳ **SDI Components** (`sdi-components`) - A REVISAR
4. ⏳ **AI Reports** (`reports`) - A REVISAR

### Analytical Tools (5 tabs)
5. ⏳ **Descriptive Statistics** (`descriptive`) - A REVISAR
6. ⏳ **Correlation Analysis** (`correlations`) - A REVISAR
7. ⏳ **Econometric Analysis** (`econometric`) - A REVISAR
8. ⏳ **Network Analysis** (`network`) - A REVISAR
9. ⏳ **Bilateral Trade** (`bilateral-trade`) - A REVISAR

**Total:** 9 tabs

---

## 🔧 BACKEND - INVENTARIO CONTROLLERS

| Controller | Endpoints | Status |
|---|---|---|
| `SDIController.cs` | `/api/SDI/components` (GET/POST) | ✅ Funcional |
| `SMCController.cs` | `/api/SMC/components` (GET/POST) | ✅ Funcional |
| `DescriptiveController.cs` | `/api/Descriptive/statistics`, `/correlations` | ✅ Existe |
| `EconometricController.cs` | `/api/Econometric/*` (OLS, Panel, GMM, IV) | ✅ Existe |
| `NetworkController.cs` | `/api/Network/*` (build, centrality, communities, bilateral-trade) | ✅ Existe |
| `ReportController.cs` | `/api/Report/*` (generate, list, sources) | ✅ Existe |
| `AnalysisController.cs` | `/api/Analysis/sdi`, `/sdi/temporal` | ✅ Existe |

**SRO:** ❌ NO existe controller - pendiente crear

---

## 📋 PLAN DE TRABAJO

### FASE 1: DIAGNÓSTICO COMPLETO (1-2 hrs)
**Objetivo:** Probar cada tab y documentar errores

- [ ] **Tab 1: SDI Map** - Validar mapas cargan con CARTO
- [ ] **Tab 2: SMC Analysis** - Validar visualizaciones y datos
- [ ] **Tab 3: SDI Components** - Validar paneles CH/ESR, sub-components
- [ ] **Tab 4: AI Reports** - Validar generación de reportes Claude
- [ ] **Tab 5: Descriptive Stats** - Validar cálculos estadísticos
- [ ] **Tab 6: Correlations** - Validar matriz de correlaciones
- [ ] **Tab 7: Econometric** - Validar OLS, Panel, GMM, IV
- [ ] **Tab 8: Network** - Validar construcción de redes y centralidad
- [ ] **Tab 9: Bilateral Trade** - Validar análisis de comercio bilateral

**Output:** Lista de bugs por tab

---

### FASE 2: CORRECCIONES CRÍTICAS (prioritarias)
**Objetivo:** Arreglar errores que rompen funcionalidad básica

Basado en diagnóstico de Fase 1

---

### FASE 3: MEJORAS DE INTEGRACIÓN
**Objetivo:** Asegurar consistencia entre tabs

- [ ] Verificar que todos los tabs usan MACRODATABASE_V9_OFFICIAL.csv
- [ ] Verificar sincronización año/país entre tabs
- [ ] Verificar que SDI v2.0 y SMC están integrados correctamente en todos los tabs relevantes
- [ ] Actualizar descripciones metodológicas donde sea necesario

---

### FASE 4: SRO - STRUCTURAL RESEARCH OBSERVATORY
**Objetivo:** Implementar módulo SRO (según documento maestro Sección 3.5)

#### Componentes necesarios:

**Backend:**
- [ ] Crear `SROController.cs`
- [ ] Endpoints para L3 (Education, Innovation, Demography)
- [ ] Endpoints para L4 (Inequality, Urbanization, Labor)
- [ ] Integración con MACRODATABASE_V9

**Frontend:**
- [ ] Crear tab SRO o integrar en country profiles
- [ ] Visualizaciones L3: Education system, Innovation capacity, Demographics
- [ ] Visualizaciones L4: Inequality, Housing, Labor market
- [ ] Country selector con drill-down por dimensión

**Data:**
- Vietnam completo (caso piloto)
- Extender a otros 42 países según disponibilidad

**Prioridad:** Alta (es parte del framework completo según documento maestro)

---

### FASE 5: SCR & DAI (POST-DASHBOARD)
**Objetivo:** Construir índices SCR y DAI según documento maestro

**SCR - State-Capital Relations (Sección 3.3):**
- [ ] P3: Capital flight data (Ndikumana-Boyce) - 3-4 hrs
- [ ] P4: IMF FAS public banking data - 1 hr
- [ ] P5: ICTD fiscal progressivity - 1 hr
- [ ] P6: ILO union density + ITUC Rights Index - 1 hr
- [ ] Construir SCR_index con PCA
- [ ] Integrar en MACRODATABASE_V9
- [ ] Crear visualizaciones SCR

**DAI - Delinking Advancement Index (Sección 3.4):**
- [ ] P7: WITS trade_south + WDI patents - 2 hrs
- [ ] Manual coding alt_finance (NDB, AIIB, CAF, FLAR, PBOC swaps) - 2-3 hrs
- [ ] Construir DAI_v0.1
- [ ] Validar correlación negativa con SDI v2.0
- [ ] Crear visualizaciones DAI

**Prioridad:** Media (post-corrección dashboard)

---

## 🎯 ORDEN DE EJECUCIÓN RECOMENDADO

### Sprint 1 (ESTA SEMANA):
1. ✅ Fase 1: Diagnóstico completo todos los tabs
2. ✅ Fase 2: Correcciones críticas
3. ✅ Fase 3: Mejoras de integración

### Sprint 2 (PRÓXIMA SEMANA):
4. ✅ Fase 4: Implementar SRO completo
5. ⏳ Fase 5a: Construir SCR v0.1

### Sprint 3 (SIGUIENTE):
6. ⏳ Fase 5b: Construir DAI v0.1
7. ⏳ Integración SCR × DAI × SMC × SDI en dashboard

---

## 📝 NOTAS IMPORTANTES

### Del documento maestro:
- **NO** comparar SDI v1.5 vs v2.0 (descartado)
- **SRO es parte integral** del framework (Sección 3.5)
- **SCR y DAI** son extensiones críticas para tipología completa (Sección 5.2)
- Vietnam es caso piloto SRO L3/L4 (Sección 6.1)

### Estado actual confirmado:
- SDI v2.0 ✅ COMPLETO (30 países, 1996-2023)
- SMC ✅ COMPLETO (42 países, 1996-2023)
- CH (Currency Hierarchy) ✅ COMPLETO (modula FD)
- ESR v2 (Social Reproduction) ✅ COMPLETO (modula DD)
- SRO ❌ PENDIENTE (backend + frontend)
- SCR ❌ PENDIENTE (construcción completa)
- DAI ❌ PENDIENTE (construcción completa)

---

## 🔄 PRÓXIMO PASO INMEDIATO

**Ejecutar Fase 1 - Diagnóstico completo:**
Probar cada uno de los 9 tabs en el navegador y documentar:
- ✅ Funciona correctamente
- ⚠️ Funciona con errores menores
- ❌ Roto / No funciona
- 📝 Descripción del problema

**Tiempo estimado:** 1-2 horas
**Output:** `DIAGNOSTICO_TABS.md` con detalle de cada tab
