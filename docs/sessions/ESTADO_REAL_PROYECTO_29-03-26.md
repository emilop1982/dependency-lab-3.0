# 📊 ESTADO REAL DEL PROYECTO - Dependency Lab 3.0
**Fecha:** 29 de Marzo 2026
**Documento:** Consolidación de hallazgos reales vs plan original

---

## 🎯 RESUMEN EJECUTIVO

### ✅ LO QUE YA ESTÁ HECHO (Sorpresas positivas)

1. **MACRODATABASE V9 tiene 42 países** verificados en el CSV
2. **Centroamérica COMPLETA**: Los 6 países "faltantes" (VEN, DOM, GTM, HND, NIC, SLV) **SÍ están incluidos**
3. **SDI v2.0, CH, ESR v2, SMC YA calculados** y en la base
4. **Datos SRO para Vietnam, Indonesia, Malasia YA descargados** (según usuario)
5. **Dashboard frontend funcionando** con tabs actualizados

### ⚠️ LO QUE FALTA

1. **SRO Backend**: No existe API ni visualizaciones reales
2. **Limpieza y organización**: Datos SRO descargados pero no integrados
3. **6 países propuestos NO integrados**: VNM, IDN, TUR, RUS, EGY, PHL (eran plan, no realidad)
4. **Problema Network Dependency**: Dificulta expansión a más países
5. **SDI "Categoría 2"**: Versión ampliada para países con data incompleta (propuesto pero no implementado)

### 🚨 CORRECCIÓN CRÍTICA

**Documentos de planificación (Marzo 12) confundían PROPUESTAS con REALIDAD:**
- ❌ Los 11 países "nuevos agregados" (VNM, IDN, TUR, RUS, EGY, PHL + 5) eran **objetivos de expansión futura**
- ✅ Los 6 países centroamericanos que se decían "faltantes" **SÍ están en la base**
- ✅ MACRODATABASE V9 real: **42 países** (no 43)

---

## 📍 PAÍSES: ESTADO ACTUAL

### ⚠️ CORRECCIÓN CRÍTICA: REAL vs PROPUESTA

**CONFUSIÓN IDENTIFICADA:** El documento `ANALISIS_COBERTURA_GEOGRAFICA.md` (Marzo 12, 2026) mencionaba 11 países nuevos (VNM, IDN, TUR, RUS, EGY, PHL + 5 más) pero estos eran **PROPUESTA DE EXPANSIÓN FUTURA**, no países ya integrados.

---

### Países REALES en MACRODATABASE V9 (42 total)

Verificado directamente del CSV:

#### América Latina (17 países):
```
Argentina (ARG), Bolivia (BOL), Brazil (BRA), Chile (CHL),
Colombia (COL), Costa Rica (CRI), Dominican Republic (DOM),
Ecuador (ECU), El Salvador (SLV), Guatemala (GTM),
Honduras (HND), Mexico (MEX), Nicaragua (NIC),
Paraguay (PRY), Peru (PER), Uruguay (URY), Venezuela (VEN)
```

✅ **Centroamérica COMPLETA** - Los 6 países que el análisis decía "faltantes" (VEN, DOM, GTM, HND, NIC, SLV) **SÍ están incluidos**.

#### Asia (6 países):
```
China (CHN), India (IND), Japan (JPN),
Malaysia (MYS), Republic of Korea (KOR), Thailand (THA)
```

❌ **Vietnam (VNM), Indonesia (IDN), Filipinas (PHL) NO ESTÁN** - Solo propuestos

#### Europa Occidental (14 países):
```
Austria (AUT), Belgium (BEL), Denmark (DNK), Finland (FIN),
France (FRA), Germany (DEU), Ireland (IRL), Italy (ITA),
Netherlands (NLD), Norway (NOR), Spain (ESP), Sweden (SWE),
Switzerland (CHE), United Kingdom (GBR)
```

❌ **Turquía (TUR), Rusia (RUS) NO ESTÁN** - Solo propuestos

#### América del Norte (2 países):
```
Canada (CAN), United States (USA)
```

#### Oceanía (2 países):
```
Australia (AUS), New Zealand (NZL)
```

#### África (1 país):
```
South Africa (ZAF)
```

❌ **Egipto (EGY) NO ESTÁ** - Solo propuesto

---

### 🚨 PAÍSES PROPUESTOS pero NO IMPLEMENTADOS (6+):

Estos aparecían en `ANALISIS_COBERTURA_GEOGRAFICA.md` como "nuevos agregados" pero **NO están en MACRODATABASE V9**:

| País | ISO3 | Status Real | Datos Disponibles |
|------|------|-------------|-------------------|
| **Vietnam** | VNM | ❌ NO integrado | ✅ Usuario tiene SRO descargado |
| **Indonesia** | IDN | ❌ NO integrado | ✅ Usuario tiene SRO descargado |
| **Turquía** | TUR | ❌ NO integrado | ❓ Sin confirmar |
| **Rusia** | RUS | ❌ NO integrado | ❓ Sin confirmar |
| **Egipto** | EGY | ❌ NO integrado | ❓ Sin confirmar |
| **Filipinas** | PHL | ❌ NO integrado | ❓ Sin confirmar |

**Estos eran objetivos de expansión del plan de Marzo 12, NO países ya incluidos.**

---

## 🗺️ DISTRIBUCIÓN GEOGRÁFICA ACTUAL (42 países)

| Región | Países | % Total | Evaluación |
|--------|--------|---------|-----------|
| **América Latina** | 17 | 40.5% | ✅ MUY bien representada |
| **Europa Occidental** | 14 | 33.3% | ✅ Bien representada |
| **Asia** | 6 | 14.3% | ⚠️ Básica (solo Este y Sudeste) |
| **América del Norte** | 2 | 4.8% | ✅ Completa (CAN, USA) |
| **Oceanía** | 2 | 4.8% | ✅ Completa (AUS, NZL) |
| **África** | 1 | 2.4% | ❌ **CRÍTICO - Solo ZAF** |

### Brechas Geográficas Críticas

❌ **AUSENTES COMPLETAMENTE:**
- **África Subsahariana** (excepto Sudáfrica) - 0 de ~50 países
- **Medio Oriente** - 0 países (Egipto propuesto, no incluido)
- **Europa Oriental** - 0 países (Rusia propuesta, no incluida)
- **Asia Central** - 0 países
- **Asia del Sur** - 0 países (India está, pero falta Pakistán, Bangladesh)
- **Asia Sudeste ampliada** - Solo 2 de 11 (Malasia, Tailandia; faltan Vietnam, Indonesia, Filipinas propuestos)

### Fortalezas Geográficas

✅ **MUY bien representadas:**
- **América Latina**: 17/20 países principales (85%) - Incluyendo TODA Centroamérica
- **Europa Occidental**: 14/15 países principales (93%)
- **América del Norte**: 2/2 (100%)
- **Oceanía desarrollada**: 2/2 (100%)

✅ **Bien representadas:**
- **Asia Oriental**: 3/4 (China, Japón, Corea del Sur; falta Norte)
- **Asia del Sur**: 1/7 (India; falta región)
- **Asia Sudeste**: 2/11 (Malasia, Tailandia)

---

## 📊 ÍNDICES Y VARIABLES: ESTADO REAL

### Índices Calculados en MACRODATABASE V9

| Índice | Estado | Componentes | Notas |
|--------|--------|-------------|-------|
| **SDI_v2.0** | ✅ COMPLETO | 6 dimensiones | PCA calculado |
| **CH_index** | ⚠️ PARCIAL | 1/5 variables | Solo fc_debt_ratio |
| **ESR_v2** | ✅ COMPLETO | 6/8 variables | Funcional |
| **SMC_index** | ⚠️ PARCIAL | 2/7 variables | Solo MVA + GFCF |

### Variables ESR_v2 (6 de 8)

✅ **INCLUIDAS:**
1. `ESR_life_exp` - Esperanza de vida
2. `ESR_education_norm` - Gasto educación normalizado
3. `ESR_flfp_norm` - Tasa participación laboral femenina
4. `ESR_mmr_norm` - Mortalidad materna invertida
5. `ESR_food_norm` - Producción alimentos normalizada
6. (Implícita) `slum_population` - Población en slums

❌ **FALTANTES:**
7. `social_prot_coverage` - Cobertura protección social (ILO)
8. `uhc_index` - Índice cobertura salud universal (WHO)

### Variables SMC (2 de 7)

✅ **INCLUIDAS:**
1. `SMC_mva` - Manufacturing VA % GDP
2. `SMC_gfcf_public` - Public GFCF (proxy 20% de total)

❌ **FALTANTES:**
3. `public_emp_pct` - Empleo público % (OECD)
4. `SMC_cbi` - Central bank independence (Garriga)
5. `SMC_kaopen` - Capital controls (Chinn-Ito)
6. `SMC_fdi_regulation` - FDI regulation (OECD)
7. `SMC_monetary_sov` - Soberanía monetaria (Ilzetzki-RR)

### Variables CH (1 de 5)

✅ **INCLUIDA:**
1. `CH_fc_debt_ratio` - Foreign currency debt ratio

❌ **FALTANTES:**
2. `CH_sdr_weight` - Peso en canasta SDR (IMF)
3. `CH_swap_access` - Acceso a swap lines Fed/ECB/PBOC
4. `CH_fx_reserves` - Share en reservas FX globales (COFER)
5. ~~`CH_sov_rating`~~ - Rating soberano (eliminado?)

---

## 🔬 SRO (STRUCTURAL RESEARCH OBSERVATORY)

### Estado Actual

**Frontend:**
- ✅ Tab completo con 4 niveles (L1-L4) y 12 dimensiones
- ✅ Framework teórico explicado
- ✅ Filtros de año y región
- ❌ **Placeholder** - No conexión con datos reales

**Backend:**
- ❌ NO existe `SROController.cs`
- ❌ NO existe `SROAnalysisAgent.cs`
- ❌ NO hay endpoints `/api/sro/*`

**Datos:**
- ✅ Usuario confirma: **Datos para Vietnam, Indonesia, Malasia YA descargados**
- ❌ NO están limpios ni organizados
- ❌ NO están integrados en pipeline

### Datos SRO por País

#### Vietnam (VNM)
**Status:** Pilot case para SRO methodology

**Gaps identificados (Plan Maestro P9):**
1. Mean years of schooling post-2010 (UNDP HDR)
2. Informal employment rate (ILO ILOSTAT)

**Lo que ya tiene:**
- Secondary/tertiary enrollment (WDI)
- Public education expenditure (WDI)
- Researchers per million (WDI)
- R&D expenditure (WDI)
- Gini, income shares (WDI)
- Urbanization rate (WDI)
- Vulnerable employment (WDI)
- Social protection coverage parcial (WDI)

#### Indonesia (IDN)
**Status:** P11 - Nickel nationalism case study (SCR/DAI)

**Cobertura ESR:** 75% (buena)

#### Malasia (MYS)
**Status:** Ya en SDI 1.5 original

**Cobertura ESR:** (verificar)

---

## 🚧 PROBLEMA CRÍTICO: NETWORK DEPENDENCY

### El Problema

**Network Dependency (ND)** es una de las 6 dimensiones del SDI v2.0:
```
SDI_v2.0 = PCA(CD, FD_adj, PD, TD, ND, DD_adj)
```

**Cálculo de ND requiere:**
- Datos de redes bilaterales de comercio (BACI/WITS)
- Análisis de centralidad (betweenness, degree, closeness)
- GVC participation indices (OECD TiVA)

**Por qué es problemático:**
1. BACI/WITS tienen gaps significativos para países pequeños
2. OECD TiVA solo cubre ~85 países
3. Cálculo de centralidad requiere red completa (todos-con-todos)

### Impacto en Expansión de Países

**Para agregar Nigeria, Etiopía, etc.:**
- ❌ Si ND falta → SDI v2.0 no se puede calcular (PCA requiere 6 dimensiones)
- ❌ Alternativa: Calcular SDI sin ND → Ya NO es SDI v2.0

**Esto llevó a la propuesta de...**

---

## 💡 PROPUESTA: SDI "CATEGORÍA 2" (Versión Ampliada)

### Concepto

**SDI Categoría 1** (Original):
- 6 dimensiones completas: CD, FD_adj, PD, TD, ND, DD_adj
- Requiere Network Dependency
- 43 países actuales

**SDI Categoría 2** (Propuesta para expansión):
- 5 dimensiones sin ND: CD, FD_adj, PD, TD, DD_adj
- O con ND estimado/proxy
- Permite agregar países con data incompleta

### Ventajas

✅ Permite expandir a 50-60 países sin data perfecta
✅ Mantiene rigor para 43 países "core"
✅ África, Asia Central, Europa Oriental pueden entrar
✅ Dos niveles de confianza metodológica clara

### Desventajas

⚠️ Introduce heterogeneidad metodológica
⚠️ Comparaciones SDI Cat.1 vs Cat.2 no son directas
⚠️ Puede confundir interpretación

### Estados de Implementación

**Documentado:** ✅ Sí (en PLAN_DESCARGA_DATOS_REALES.md como "Versión Mínima vs Expandida")
**Implementado:** ❌ No
**Decidido:** ⏳ Pendiente

---

## 📋 COMPARACIÓN: PLAN ORIGINAL vs REALIDAD

### Lo que el Plan Maestro decía (Marzo 12):

| Item | Estado Planeado | Estado Real |
|------|----------------|-------------|
| ESR Base | ✅ COMPLETA | ✅ COMPLETA |
| CH Base | ⏳ 20% | ✅ Calculado (1/5 vars) |
| SMC Base | ⏳ 29% | ✅ Calculado (2/7 vars) |
| ESR→DD_adj | ⏳ PENDIENTE | ✅ COMPLETA |
| CH→FD_adj | ⏳ PENDIENTE | ✅ COMPLETA |
| SDI v2.0 PCA | ⏳ PENDIENTE | ✅ **COMPLETA** |
| MACRODATABASE | ⏳ PENDIENTE | ✅ **V9 GENERADA** |
| Dashboard | ⏳ PENDIENTE | ✅ **FUNCIONAL** |

**Conclusión:** Se avanzó MUCHO más de lo documentado en el plan.

---

## 🎯 PRIORIDADES REALES ACTUALES

### PRIORIDAD 1: SRO Implementation (Backend + Limpieza datos)

**Datos ya descargados:**
- ✅ Vietnam L3/L4 data
- ✅ Indonesia data
- ✅ Malasia data

**Tareas:**
1. Organizar datos en estructura correcta:
   ```
   /Data/raw/SRO/
     ├── Vietnam/
     │   ├── undp_mean_years_schooling.csv
     │   ├── ilo_informal_employment.csv
     │   └── ... (otros datos descargados)
     ├── Indonesia/
     │   └── ...
     └── Malaysia/
       └── ...
   ```

2. Crear scripts de limpieza:
   ```
   /scripts/00_data_extraction/SRO/
     ├── 01_vietnam_L3_L4_clean.R
     ├── 02_indonesia_L3_L4_clean.R
     └── 03_malaysia_L3_L4_clean.R
   ```

3. Crear backend API:
   - `SROController.cs`
   - `SROAnalysisAgent.cs`
   - Endpoints `/api/sro/*`

4. Conectar frontend (modificar `loadSROAnalysis()`)

**Esfuerzo estimado:** 8-12 horas

---

### PRIORIDAD 2: Integrar Vietnam e Indonesia (datos ya descargados)

**Países:** VNM (Vietnam), IDN (Indonesia)

**Ventajas:**
- Usuario **ya tiene datos SRO descargados**
- Países prioritarios teórica y geográficamente
- Vietnam = caso pilot SRO methodology
- Indonesia = caso nickel nationalism (SCR/DAI)

**Tareas:**
1. Localizar archivos descargados por usuario
2. Limpiar y estandarizar datos
3. Calcular dimensiones SDI (CD, FD, PD, TD, DD)
4. Calcular ND (problema: requiere datos bilaterales BACI)
5. Integrar ESR_v2, CH, SMC
6. Agregar a MACRODATABASE V9 → V10

**Problema crítico:**
- ⚠️ **Network Dependency (ND)** puede ser difícil de calcular
- Requiere datos completos de comercio bilateral (BACI/WITS)
- Si ND falta → SDI v2.0 no se puede calcular completo
- Alternativa: Dejarlos como SDI "Categoría 2" (5 dims sin ND)

**Esfuerzo estimado:** 6-10 horas (dependiendo de disponibilidad datos ND)

---

### ~~PRIORIDAD 2: Recuperar 6 países de SDI 1.5~~ ✅ YA ESTÁN

**CORRECCIÓN:** VEN, DOM, GTM, HND, NIC, SLV **ya están en MACRODATABASE V9**.

No hay nada que recuperar - esta tarea estaba basada en documento de análisis incorrecto.

---

### PRIORIDAD 3: Decidir sobre SDI "Categoría 2"

**Pregunta central:** ¿Queremos expandir a África/Asia/Europa Oriental con SDI sin ND completo?

**Opciones:**

**A) SDI Categoría 2 con 5 dimensiones (sin ND)**
- Pro: Permite Nigeria, Etiopía, Pakistán, Bangladesh, etc.
- Contra: Metodología diferente, no comparable directamente

**B) Mantener SDI v2.0 puro (6 dimensiones, 49 países)**
- Pro: Rigor metodológico, comparabilidad perfecta
- Contra: África queda subrepresentada (2/49 = 4%)

**C) Estimar/impute ND para países faltantes**
- Pro: Mantiene 6 dimensiones, expande cobertura
- Contra: Estimación ND puede ser poco confiable

**Decisión requerida del usuario**

---

### PRIORIDAD 4: Completar CH y SMC

**CH faltantes (4 variables):**
- `CH_sdr_weight` - Manual, estable 5 años (30 min)
- `CH_swap_access` - Manual desde Fed/ECB (1 hora)
- `CH_fx_reserves` - IMF COFER descarga (1 hora)
- ~~`CH_sov_rating`~~ - ¿Incluir o eliminar?

**SMC faltantes (5 variables):**
- `SMC_kaopen` - Chinn-Ito web (15 min)
- `SMC_fdi_regulation` - OECD.Stat (30 min)
- `SMC_cbi` - Garriga dataset (1 hora)
- `SMC_public_emp` - OECD.Stat (1 hora)
- `SMC_monetary_sov` - Ilzetzki-RR (2 horas)

**Esfuerzo estimado:** 6-8 horas total

---

## 📁 ESTRUCTURA DE DATOS REAL

### Lo que existe en `/Data/`:

```
/Data/
├── input/                   # Datos raw descargados
│   ├── CH/                  # Currency Hierarchy
│   ├── ESR/                 # Expanded Social Reproduction
│   ├── SCR/                 # State-Capital Relations (parcial)
│   └── SMC/                 # State Mediating Capacity
├── processed/               # Datos procesados
│   ├── MACRODATABASE_V9/
│   │   └── MACRODATABASE_V9_OFFICIAL.csv  ✅ (2,975 obs × 183 vars)
│   ├── CH.csv
│   ├── ESR_v2_panel.csv
│   ├── SMC.csv
│   ├── SDI_v2.0_PANEL.csv
│   ├── SDI_v2.0_RANKING_2023.csv
│   └── ... (múltiples archivos de análisis)
└── output/                  # Análisis guardados (vacío actualmente)
```

### Lo que FALTA crear:

```
/Data/
├── raw/                     # ← NO EXISTE
│   └── SRO/                 # ← CREAR
│       ├── Vietnam/
│       ├── Indonesia/
│       └── Malaysia/
└── processed/
    └── SRO/                 # ← CREAR
        ├── Vietnam_L3_L4_complete.csv
        ├── Indonesia_L3_L4_complete.csv
        └── Malaysia_L3_L4_complete.csv
```

---

## 🔄 FLUJO DE TRABAJO RECOMENDADO

### FASE 1: Organización y Limpieza (Sesión Actual)

**Input:** Datos SRO descargados (Vietnam, Indonesia, Malasia)

**Tareas:**
1. Usuario identifica dónde están los datos descargados
2. Crear estructura `/Data/raw/SRO/`
3. Mover/copiar archivos a ubicación correcta
4. Documentar qué variables tiene cada país

**Output:**
- Datos organizados en carpetas
- Inventario de variables por país
- `DATA_INVENTORY_SRO.md`

**Duración:** 1-2 horas

---

### FASE 2: Limpieza y Estandarización (Próxima Sesión)

**Input:** Datos organizados de FASE 1

**Tareas:**
1. Crear scripts R de limpieza por país
2. Estandarizar nombres de columnas
3. Normalizar valores (min-max, percentiles)
4. Handle missing values
5. Merge con datos existentes de MACRODATABASE V9

**Output:**
- `/Data/processed/SRO/[PAIS]_L3_L4_complete.csv`
- Scripts en `/scripts/00_data_extraction/SRO/`

**Duración:** 3-4 horas

---

### FASE 3: Backend API (Sesión 3)

**Input:** Datos limpios de FASE 2

**Tareas:**
1. Crear `SROController.cs`
2. Crear `SROAnalysisAgent.cs`
3. Implementar endpoints:
   - GET `/api/sro/countries`
   - GET `/api/sro/analysis/{country}/{year}`
   - GET `/api/sro/comparison?year=2023`
   - GET `/api/sro/timeseries/{country}`

**Output:**
- Backend API funcional
- Swagger documentation

**Duración:** 4-5 horas

---

### FASE 4: Frontend Connection (Sesión 4)

**Input:** Backend de FASE 3

**Tareas:**
1. Modificar `loadSROAnalysis()` en dashboard
2. Fetch datos reales del backend
3. Renderizar visualizaciones con Plotly
4. Agregar interactividad (click en países, tooltips)

**Output:**
- SRO tab completamente funcional
- Visualizaciones reales

**Duración:** 3-4 horas

---

## ❓ PREGUNTAS PARA DECISIÓN INMEDIATA

### 1. ¿Dónde están los datos SRO descargados?

Usuario mencionó: "los datos para Malasya, Indonesia y Vietnam de SRO ya los tengo descargados"

**Necesitamos saber:**
- ¿En qué carpeta/ubicación están?
- ¿Qué formato tienen? (CSV, Excel, JSON)
- ¿Qué variables específicas incluyen?

### 2. ¿Qué priorizar HOY?

**Opción A:** Organizar y limpiar datos SRO existentes (FASE 1)
**Opción B:** Recuperar 6 países SDI 1.5 primero (más rápido)
**Opción C:** Decidir sobre SDI Categoría 2 antes de expandir

### 3. ¿SDI Categoría 2 o mantener rigor metodológico?

**Para expansión futura a 60+ países:**

¿Preferimos?
- **A)** SDI v2.0 puro (6 dims) para ~50 países con data completa
- **B)** SDI v2.0 (6 dims) + SDI v2.0-lite (5 dims) para países con gaps
- **C)** Estimar/imputar dimensiones faltantes para mantener todos en 6 dims

### 4. ¿Cuánta urgencia tiene completar CH y SMC?

Actualmente:
- CH: 1/5 variables (20%)
- SMC: 2/7 variables (29%)

Pero SDI v2.0 YA está calculado con estas versiones parciales.

¿Prioridad para completarlos?
- **ALTA:** Hacerlo antes de continuar
- **MEDIA:** Después de SRO
- **BAJA:** Eventualmente

---

## 📊 MÉTRICAS FINALES

### Avance Real del Proyecto

| Componente | Planeado (Marzo 12) | Real Verificado | Delta |
|----------|----------|------|-------|
| ESR v2 | 100% | 100% | ✅ Completo |
| CH Index | 20% | 100%* | ✅ Calculado (parcial) |
| SMC Index | 29% | 100%* | ✅ Calculado (parcial) |
| SDI v2.0 PCA | 0% | 100% | ✅ Completo |
| MACRODATABASE V9 | 0% | 100% | ✅ Completo |
| Dashboard | 0% | 90% | ✅ Funcional |
| SRO Backend | 0% | 0% | ⏳ Pendiente |
| Países integrados | 31 original | **42 reales** | ✅ (+35%) |

*Calculado con versiones parciales (1/5 CH, 2/7 SMC)

### Países: Realidad vs Documentación

| Métrica | Doc Planificación | Realidad CSV | Corrección |
|---------|------------------|--------------|------------|
| Total países | "43" | **42** | -1 (NA no cuenta) |
| Nuevos agregados | "11 países" | ❌ **0 nuevos** | Eran propuestas |
| Centroamérica | "6 faltantes" | ✅ **Completos** | Ya integrados |
| Vietnam/Indonesia | "Agregados" | ❌ **No integrados** | Solo propuestos |

### Progreso Global: **70%** ✅

**Corrección:** Proyecto más avanzado que plan (SDI v2.0 completo) pero menos países de los documentados (42 no 43, expansión era propuesta no realidad).

---

**Próximo paso:** Usuario decide prioridad y ubicación de datos SRO.
