# Estado del Plan de Expansión - Abril 2026

**Fecha de análisis**: 6 Abril 2026
**Plan original**: PLAN_MAESTRO_SDI_v2.0_COMPLETO.md (6 Marzo 2026)
**Base de datos actual**: MACRODATABASE_V10_with_SRO.csv

---

## 📊 Resumen Ejecutivo

### Estado General: ✅ **70% COMPLETADO**

| Componente | Plan Original | Estado Actual | Progreso |
|------------|---------------|---------------|----------|
| **Países** | 31 → 42 | **45 países** | ✅ 107% (superado) |
| **Variables** | ~150 | **381 variables** | ✅ 254% (superado) |
| **SDI v2.0** | Calcular | ✅ **Implementado** | ✅ 100% |
| **CH Index** | 5 vars + índice | ✅ **6 vars + CH_index** | ✅ 100% |
| **ESR v2** | 8 vars + índice | ⚠️ **6 vars + ESR_v2** | ⚠️ 75% |
| **SMC Index** | 7 vars + índice | ✅ **7 vars + SMC_index** | ✅ 100% |
| **Backend API** | 5 controllers nuevos | ⚠️ **SMCController existe** | ⚠️ 20% |
| **Frontend** | 3 tabs nuevos | ⚠️ **No implementado** | ❌ 0% |

---

## 🌍 I. PAÍSES

### Plan Original (42 países)

**31 países existentes:**
ARG, AUS, AUT, BEL, BRA, CAN, CHL, CHN, COL, CRI, DNK, FIN, FRA, DEU, IND, IRL, ITA, JPN, MYS, MEX, NLD, NZL, NOR, PER, KOR, ESP, SWE, CHE, THA, GBR, USA

**11 países nuevos planificados:**
VNM, ZAF, IDN, TUR, RUS, EGY, PHL, ECU, PRY, URY, BOL

### Estado Actual (45 países)

**Países en MACRODATABASE_V10:**
```
ARG, AUS, AUT, BEL, BOL, BRA, CAN, CHE, CHL, CHN, COL, CRI,
DEU, DNK, DOM, ECU, ESP, FIN, FRA, GBR, GTM, HND, IDN, IND,
IRL, ITA, JPN, KOR, MEX, MYS, NIC, NLD, NOR, NZL, PER, PRY,
SLV, SWE, THA, URY, USA, VEN, VNM, ZAF
```

### Análisis de Implementación

✅ **Países del plan implementados (7/11):**
- VNM (Vietnam) ✅
- ZAF (Sudáfrica) ✅
- IDN (Indonesia) ✅
- BOL (Bolivia) ✅
- ECU (Ecuador) ✅
- PRY (Paraguay) ✅
- URY (Uruguay) ✅

❌ **Países del plan NO implementados (4/11):**
- TUR (Turquía) ❌
- RUS (Rusia) ❌
- EGY (Egipto) ❌
- PHL (Filipinas) ❌

🆕 **Países EXTRA no planificados (7 adicionales):**
- DOM (República Dominicana) 🆕
- GTM (Guatemala) 🆕
- HND (Honduras) 🆕
- NIC (Nicaragua) 🆕
- SLV (El Salvador) 🆕
- VEN (Venezuela) 🆕
- (1 país con código "11" - posible error de dato)

**Total: 45 países (superó meta de 42)**

---

## 📈 II. VARIABLES E ÍNDICES

### A. SDI (Structural Dependency Index)

| Variable | Plan | Estado | Notas |
|----------|------|--------|-------|
| `SDI` | v1.5 existente | ✅ Existe | Versión estándar |
| `SDI_v2.0` | Calcular | ✅ Existe | **Versión avanzada con ajustes** |

**Estado**: ✅ **COMPLETADO** - SDI v2.0 ya calculado

---

### B. CH (Currency Hierarchy)

**Plan**: 5 variables + 1 índice

| Variable | Plan | Estado Actual | Notas |
|----------|------|---------------|-------|
| FC Debt Ratio | `CH_fc_debt_ratio` | ✅ `CH_fc_debt_ratio` | Foreign currency debt / Total debt |
| FC Debt Inverted | - | ✅ `CH_fc_debt_inverted` | 🆕 Inversión para normalización |
| Swap Lines | `CH_swap_access` | ✅ `CH_swap_access` | Acceso a líneas swap |
| SDR Weight | `CH_sdr_weight` | ✅ `CH_sdr_weight` | Peso en canasta SDR |
| FX Reserves | `CH_fx_reserves` | ✅ `CH_fx_reserves` | % reservas internacionales |
| Sov Rating | Planificado | ❓ No visible | ¿Falta o renombrado? |
| **CH Index** | `CH_index` | ✅ `CH_index` | **Índice compuesto** |

**Estado**: ✅ **95% COMPLETADO** (falta validar sov_rating)

---

### C. ESR (Expanded Social Reproduction)

**Plan**: 8 variables + 1 índice

| Variable | Plan | Estado Actual | Notas |
|----------|------|---------------|-------|
| Health Expenditure | `health_exp` | ❌ No visible | **FALTA** |
| Education Expenditure | `education_exp` | ✅ `ESR_education_norm` | Normalizado |
| Social Protection | `social_prot` | ❌ No visible | **FALTA** (ILO) |
| Slums | `slums` | ❌ No visible | **FALTA** (UN-Habitat) |
| FLFP | `flfp` | ✅ `ESR_flfp_norm` | Female labor force participation |
| MMR | `mmr` | ✅ `ESR_mmr_norm` | Maternal mortality ratio |
| UHC | `uhc` | ❌ No visible | **FALTA** (WHO) |
| Food Sovereignty | `food_sov` | ✅ `ESR_food_norm` | Food security |
| Life Expectancy | - | ✅ `ESR_life_exp` + `_norm` | 🆕 Agregada |
| **ESR v2 Index** | `ESR_v2` | ✅ `ESR_v2` | **Índice compuesto** |

**Estado**: ⚠️ **75% COMPLETADO** - Faltan 3 variables:
1. Health expenditure (% PIB)
2. Social protection (% PIB)
3. UHC service coverage index

---

### D. SMC (State Mediating Capacity)

**Plan**: 7 variables + 1 índice

| Variable | Plan | Estado Actual | Notas |
|----------|------|---------------|-------|
| Public Employment | `public_emp` | ❓ No visible directo | ¿Falta o renombrado? |
| Central Bank Independence | `cbi` | ✅ `SMC_cbi` | Garriga index |
| Public GFCF | `gfcf_public` | ✅ `SMC_gfcf_public` | Public investment |
| KAOPEN | `kaopen` | ✅ `SMC_kaopen` | Financial openness |
| FDI Regulation | `fdi_regulation` | ✅ `SMC_fdi_regulation` | OECD FDI Index |
| Monetary Sovereignty | `monetary_sov` | ✅ `SMC_monetary_sov` | Calculado |
| MVA % PIB | `mva_pib` | ✅ `SMC_mva` | Manufacturing value added |
| **SMC Index** | `SMC_index` | ✅ `SMC_index` | **Índice compuesto** |

**Estado**: ✅ **95% COMPLETADO** (falta validar public_emp)

---

## 🔧 III. BACKEND API (.NET)

### Plan Original: 5 Controllers Nuevos

| Controller | Endpoints Planificados | Estado Actual | Progreso |
|------------|------------------------|---------------|----------|
| `SDIv2Controller.cs` | `/api/sdiv2/panel`, `/comparison`, etc. | ❌ No existe | 0% |
| `CHController.cs` | `/api/ch/index`, `/components`, `/adjustment` | ❌ No existe | 0% |
| `ESRController.cs` | `/api/esr/index`, `/components`, `/subdimensions` | ❌ No existe | 0% |
| `SMCController.cs` | `/api/smc/index`, `/components` | ✅ **Existe** | 100% |
| `DependencyMatrixController.cs` | `/api/matrix/all`, `/quadrant` | ❌ No existe | 0% |

### Controllers Existentes (no en plan original)

- `DescriptiveController.cs` ✅
- `EconometricController.cs` ✅
- `NetworkController.cs` ✅
- `SDIController.cs` ✅ (básico, no v2.0 específico)
- `SMCController.cs` ✅
- `SROController.cs` ✅
- `ReportController.cs` ✅

**Estado**: ⚠️ **20% COMPLETADO** - Solo SMCController implementado

---

## 🎨 IV. FRONTEND DASHBOARD

### Plan Original: 3 Tabs Nuevos

| Tab | Features Planificados | Estado Actual | Progreso |
|-----|----------------------|---------------|----------|
| **Tab 7: SDI v2.0 Analysis** | Comparación v1.5 vs v2.0, impacto ajustes | ❌ No existe | 0% |
| **Tab 8: Components Deep Dive** | CH, ESR, SMC sub-tabs con visualizaciones | ❌ No existe | 0% |
| **Tab 9: Dependency Matrix** | Scatter SDI × SMC, 4 cuadrantes | ❌ No existe | 0% |

### Tabs Existentes (implementados)

1. ✅ Descriptive Statistics
2. ✅ Integration Analysis (Phase Diagram, 3D, Temporal)
3. ✅ Network Analysis (Cytoscape)
4. ✅ Econometric Analysis (OLS)
5. ✅ Bilateral Trade
6. ✅ SRO Analysis (6 sub-tabs)
7. ✅ AI Reports (RAG Literature)

**Estado**: ❌ **0% COMPLETADO** - Tabs planificados no implementados

---

## 📋 V. GAPS Y TRABAJO PENDIENTE

### 🔴 Alta Prioridad

#### 1. Completar Variables ESR (3 faltantes)
- [ ] `health_exp` - Health expenditure (% GDP) - WHO/WDI
- [ ] `social_prot` - Social protection expenditure (% GDP) - ILO
- [ ] `uhc` - UHC service coverage index - WHO

**Scripts a crear:**
- `scripts/00_data_extraction/ESR/09_health_exp.R`
- `scripts/00_data_extraction/ESR/10_social_prot.R`
- `scripts/00_data_extraction/ESR/11_uhc.R`

**Impacto**: ESR_v2 podría estar incompleto sin estas variables

#### 2. Implementar Backend Controllers (4 faltantes)
- [ ] `SDIv2Controller.cs`
- [ ] `CHController.cs`
- [ ] `ESRController.cs`
- [ ] `DependencyMatrixController.cs`

**Impacto**: No se puede acceder a datos v2.0 desde frontend

#### 3. Implementar Frontend Tabs (3 faltantes)
- [ ] Tab 7: SDI v2.0 Analysis
- [ ] Tab 8: Components Deep Dive
- [ ] Tab 9: Dependency Matrix

**Impacto**: Usuarios no pueden visualizar SDI v2.0 en dashboard

### 🟡 Media Prioridad

#### 4. Agregar Países Faltantes del Plan Original (4)
- [ ] TUR (Turquía) - BRICS, economía emergente importante
- [ ] RUS (Rusia) - BRICS, economía G20
- [ ] EGY (Egipto) - MENA region
- [ ] PHL (Filipinas) - Asia-Pacífico

**Impacto**: Cobertura geográfica, análisis regional

#### 5. Validar Variables con Estado Incierto
- [ ] `CH_sov_rating` - ¿Existe con otro nombre?
- [ ] `SMC_public_emp` - ¿Existe con otro nombre?

### 🔴 Alta Prioridad (NUEVO - Crítico para Credibilidad)

#### 7. Actualizar Metodología en Frontend
**Problema identificado**: Tab "Methodology" del dashboard tiene información desactualizada e incorrecta

**Errores críticos**:
- ❌ **ND = "Natural Dependency"** → CORRECTO: "Network Dependency" (error conceptual grave)
- ❌ **ESR v2: 5 variables** → CORRECTO: 8 variables en 3 sub-dimensiones con ponderaciones
- ❌ **SMC: 6 variables promedio simple** → CORRECTO: 7 variables en 3 sub-dims con ponderaciones
- ❌ **CH: 4 variables** → CORRECTO: 5 variables (falta sov_rating)
- ⚠️ **Datos: 42 países, 1995-2023** → CORRECTO: 45 países, 1960-2024

**Documento de análisis**: Ver `/docs/METHODOLOGY_GAPS_FRONTEND.md` (análisis completo de gaps)

**Opciones**:
- **Opción A**: Actualización completa (2-3 semanas) - Refleja fielmente docs oficiales (600+ págs)
- **Opción B**: Actualización mínima (1 semana) - Solo corrige errores críticos
- **Opción C**: Híbrida (2 semanas) - Correcciones + estructura correcta + justificaciones teóricas

**Impacto**: MUY ALTO - Afecta credibilidad académica del proyecto

### 🟢 Baja Prioridad

#### 8. Documentación General
- [ ] Documentar decisiones tomadas vs plan original
- [ ] Crear guía de uso de SDI v2.0 en dashboard
- [ ] Actualizar README con cambios recientes

#### 9. Optimización
- [ ] Tests de robustez de SDI v2.0
- [ ] Validación cruzada ESR v2
- [ ] Análisis de sensibilidad SMC

---

## 🎯 VI. PROPUESTA DE PLAN DE ACCIÓN

### Opción A: Completar Infraestructura Frontend (Recomendado)

**Objetivo**: Hacer visible SDI v2.0 que ya está calculado

**Tareas**:
1. ✅ Datos: SDI v2.0, CH, ESR, SMC ya existen
2. 🔨 Backend: Crear 4 controllers (SDIv2, CH, ESR, Matrix)
3. 🎨 Frontend: Crear 3 tabs (SDI v2.0, Components, Matrix)

**Tiempo estimado**: 2-3 semanas
**Impacto**: ALTO - Usuarios podrán visualizar todo el trabajo ya hecho

### Opción B: Completar Variables ESR

**Objetivo**: Tener ESR v2 100% completo metodológicamente

**Tareas**:
1. 📥 Extraer 3 variables faltantes (health_exp, social_prot, uhc)
2. 🔄 Recalcular ESR_v2 con 8 variables completas
3. 🔄 Recalcular SDI v2.0 con ESR_v2 actualizado

**Tiempo estimado**: 1-2 semanas
**Impacto**: MEDIO - Mejora metodológica, resultados más robustos

### Opción C: Expansión de Países (TUR, RUS, EGY, PHL)

**Objetivo**: Llegar a 49 países (45 actual + 4 faltantes)

**Tareas**:
1. 📥 Extraer datos de 4 países para 381 variables
2. 🔄 Recalcular todos los índices
3. 🧪 Validar resultados

**Tiempo estimado**: 3-4 semanas
**Impacto**: MEDIO - Mejor cobertura geográfica

### Opción D: Estrategia Híbrida (Recomendada)

**Fase 1 (Inmediata - 1 semana):**
1. 🔴 **CRÍTICO**: Corregir errores metodológicos en Frontend
   - ND: "Natural" → "Network"
   - Actualizar datos: 45 países, 1960-2024
   - ESR/SMC: Mostrar estructura real (sub-dims + ponderaciones)
2. Crear 4 backend controllers básicos

**Fase 2 (Corto plazo - 2 semanas):**
3. Completar actualización metodológica Frontend
   - Agregar justificaciones teóricas
   - Agregar evidencia empírica (loadings PCA, robustness)
4. Crear 3 frontend tabs (SDI v2.0 Analysis, Components, Matrix)
5. Testing y refinamiento

**Fase 3 (Mediano plazo - 2-3 semanas):**
6. Completar 3 variables ESR faltantes (health_exp, social_prot, slums)
7. Recalcular ESR_v2 y SDI v2.0 si es necesario
8. Validar CH y SMC variables faltantes

**Fase 4 (Largo plazo - 3-4 semanas):**
9. Agregar 4 países faltantes (TUR, RUS, EGY, PHL)
10. Documentación completa de cambios
11. Paper metodológico exportable

**Tiempo total**: 8-10 semanas
**Impacto**: MÁXIMO - Sistema completo, robusto y académicamente riguroso

### Opción E: Prioridad Metodología + Visualización (Nueva - Recomendada para Academia)

**Si el objetivo es publicación académica o presentación en conferencias**

**Fase 1 (Urgente - 1 semana):**
1. 🔴 Corregir TODOS los errores críticos de metodología
2. Actualizar tab Methodology con estructura correcta

**Fase 2 (2 semanas):**
3. Completar actualización metodológica con:
   - Marcos teóricos (Dependency, WSA, SRT)
   - Evidencia empírica completa
   - Referencias bibliográficas
4. Crear tabs de visualización SDI v2.0

**Fase 3 (1-2 semanas):**
5. Completar variables ESR faltantes
6. Recalcular índices con metodología oficial

**Tiempo**: 4-5 semanas
**Resultado**: Dashboard académicamente riguroso, publicable, con metodología impecable

---

## 🤔 VII. PREGUNTAS PARA EL USUARIO

### A. Prioridad General

1. **¿Cuál es la prioridad máxima ahora?**
   - [ ] 🔴 **Corregir metodología en Frontend** (errores críticos afectan credibilidad)
   - [ ] Hacer visible SDI v2.0 en dashboard (Crear tabs visualización)
   - [ ] Completar variables faltantes (ESR: 3 vars, CH: 1 var, SMC: 1 var)
   - [ ] Expandir a más países (TUR, RUS, EGY, PHL)
   - [ ] Otra: _________________

### B. Sobre Metodología Frontend

2. **¿Qué tan grave consideras los errores metodológicos actuales?**
   - [ ] 🔴 CRÍTICO - Debe corregirse YA (afecta credibilidad académica)
   - [ ] ⚠️ IMPORTANTE - Corregir pronto (1-2 semanas)
   - [ ] 🟡 MEDIO - Puede esperar

3. **¿Qué nivel de actualización metodológica prefieres?**
   - [ ] **Opción A**: Completa (2-3 semanas) - Refleja fielmente docs oficiales (600+ págs)
   - [ ] **Opción B**: Mínima (1 semana) - Solo corrige errores críticos
   - [ ] **Opción C**: Híbrida (2 semanas) - Correcciones + justificaciones teóricas

### C. Uso y Timing

4. **¿Para cuándo necesitas el sistema?**
   - [ ] Urgente (1-2 semanas) - Presentación martes fue solo el inicio
   - [ ] Corto plazo (1 mes)
   - [ ] Mediano plazo (2-3 meses)

5. **¿Qué uso le darás principalmente?**
   - [ ] **Paper académico** → Prioridad: Metodología impecable
   - [ ] **Presentaciones/conferencias** → Prioridad: Visualización + Metodología
   - [ ] **Dashboard interactivo público** → Prioridad: UI/UX + Backend completo
   - [ ] **Análisis interno** → Prioridad: Datos correctos + Funcionalidad

### D. Sobre Datos

6. **¿Las variables faltantes son críticas?**
   - **ESR v2** (faltan 3/8): health_exp, social_prot, slums
     - [ ] Sí, ESR debe estar 100% completo
     - [ ] No urgente, puede calcularse con 6/8 variables

   - **CH** (falta 1/5): sov_rating
     - [ ] Sí, necesaria
     - [ ] No urgente

   - **SMC** (falta 1/7): public_emp
     - [ ] Sí, necesaria
     - [ ] No urgente

7. **¿Los países faltantes (TUR, RUS, EGY, PHL) son críticos?**
   - [ ] Sí, necesarios para análisis regional completo
   - [ ] No, los 45 actuales son suficientes
   - [ ] Solo algunos críticos: _________________

### E. Estrategia Recomendada

8. **¿Cuál estrategia prefieres seguir?**
   - [ ] **Opción D**: Híbrida completa (8-10 semanas) - Todo
   - [ ] **Opción E**: Metodología + Visualización primero (4-5 semanas) - Academia
   - [ ] **Custom**: Definir juntos según respuestas anteriores

---

## 📊 VIII. RESUMEN VISUAL

```
PLAN MAESTRO SDI v2.0 - ESTADO ACTUAL + GAPS METODOLÓGICOS

┌─────────────────────────────────────────────────────────────┐
│                    DATOS (Data Layer)                        │
│  ✅ 45 países (vs 42 planificados) - SUPERADO               │
│  ✅ 381 variables (vs ~150 planificados) - SUPERADO         │
│  ✅ SDI_v2.0 calculado                                       │
│  ⚠️  CH_index (5-6 vars, falta sov_rating?)                │
│  ⚠️  ESR_v2 INCOMPLETO (6/8 vars, faltan 3)                │
│  ⚠️  SMC_index (6-7 vars, falta public_emp?)               │
│                                                              │
│  📊 MACRODATABASE_V10_with_SRO.csv (706MB, 275,284 rows)    │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│                   BACKEND API (.NET)                         │
│  ⚠️  1/5 controllers implementados                          │
│  ✅ SMCController.cs                                         │
│  ❌ SDIv2Controller.cs (FALTA)                               │
│  ❌ CHController.cs (FALTA)                                  │
│  ❌ ESRController.cs (FALTA)                                 │
│  ❌ DependencyMatrixController.cs (FALTA)                    │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│                  FRONTEND DASHBOARD                          │
│  ❌ 0/3 tabs SDI v2.0 implementados                          │
│  ❌ Tab 7: SDI v2.0 Analysis (FALTA)                         │
│  ❌ Tab 8: Components Deep Dive (FALTA)                      │
│  ❌ Tab 9: Dependency Matrix (FALTA)                         │
│                                                              │
│  ⚠️  Tab Methodology - DESACTUALIZADO/INCORRECTO           │
│  🔴 ERRORES CRÍTICOS:                                        │
│     • ND = "Natural" (FALSO) → Debe ser "Network"           │
│     • ESR: 5 vars (FALSO) → Debe ser 8 vars, 3 sub-dims    │
│     • SMC: 6 vars promedio simple (FALSO) → 7 vars weighted│
│     • CH: 4 vars (FALSO) → 5 vars                           │
│     • Datos: 42 países (FALSO) → 45 países                  │
│                                                              │
│  ✅ 7 tabs existentes funcionando (Integration, Network,    │
│     Econometric, Bilateral, Descriptive, SRO, AI Reports)   │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│              DOCUMENTACIÓN METODOLÓGICA                      │
│  ✅ 16 documentos oficiales (800+ páginas)                  │
│  ✅ Metodologías detalladas (SDI, CH, ESR, SMC)             │
│  ⚠️  Frontend NO refleja docs oficiales → GAP CRÍTICO      │
│                                                              │
│  📄 Ver: /docs/METHODOLOGY_GAPS_FRONTEND.md                 │
└─────────────────────────────────────────────────────────────┘

PROGRESO GENERAL: ██████████░░░░░  70%
METODOLOGÍA FRONTEND: ███░░░░░░░░░░░  20% (con errores críticos)
```

---

## 📅 Última Actualización

- **Fecha**: 6 Abril 2026
- **Analista**: Claude Code
- **Próxima revisión**: Después de definir prioridades con usuario
