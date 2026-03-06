# SDI v1.5 - PLAN DE REORGANIZACIÓN

**Fecha:** 5 de marzo 2026
**Objetivo:** Estructura limpia, funcional y clara para SDI v1.5

---

## PROBLEMA ACTUAL

- ❌ Archivos .md históricos sueltos en raíz (Baran, Korea, etc.)
- ❌ Múltiples carpetas "FINAL" con fechas
- ❌ Scripts mezclados (v1.0-v1.5)
- ❌ Outputs desorganizados en múltiples carpetas
- ❌ Documentación fragmentada
- ❌ No está claro qué usar para SDI v1.5

---

## ESTRUCTURA PROPUESTA

```
SDI-Lopez-2025/
│
├── 00_README.md                          # README principal del proyecto
├── QUICKSTART.md                         # Guía rápida de uso
├── CHANGELOG.md                          # Historial de cambios v1.0→v1.5
│
├── 01_data/
│   ├── raw/
│   │   └── MACRODATABASE_V8_OFFICIAL.csv   # Base de datos oficial
│   ├── processed/
│   │   ├── SDI_v1.5_PANEL.csv              # Panel completo (856 obs)
│   │   ├── SDI_v1.5_AVERAGES.csv           # Promedios por país
│   │   └── capital_import_dependency.csv   # Dependencia capital imports
│   └── README.md                           # Descripción de datos
│
├── 02_scripts/
│   ├── 01_generate_sdi.R                   # Script principal: generar SDI
│   ├── 02_generate_outputs.R              # Script: tablas, mapas, rankings
│   ├── 03_generate_time_series.R          # Script: series temporales
│   ├── utils/
│   │   ├── normalize.R                     # Funciones de normalización
│   │   └── plotting.R                      # Funciones de visualización
│   └── README.md                           # Guía de scripts
│
├── 03_outputs/
│   ├── tables/                             # 8 CSV (SDI + 6 dimensiones)
│   ├── maps/                               # 3 PNG (World + 2 panels)
│   ├── rankings/                           # 2 PNG (All + LatAm)
│   ├── time_series/                        # 6 PNG (evolución temporal)
│   └── README.md                           # Descripción de outputs
│
├── 04_documentation/
│   ├── 01_METHODOLOGY_v1.5.md              # Metodología completa
│   ├── 02_FORMULAS.md                      # Fórmulas de dimensiones
│   ├── 03_DATA_SOURCES.md                  # Fuentes de datos
│   ├── 04_CRITICAL_FIXES.md                # Fixes críticos (CD)
│   ├── 05_VERSION_HISTORY.md               # Historia v1.0→v1.5
│   └── README.md                           # Índice de documentación
│
└── 99_archive/
    ├── versions_1.0_to_1.4/                # Scripts antiguos
    ├── old_outputs/                        # Outputs versiones anteriores
    ├── historical_docs/                    # Docs históricos (Baran, Korea, etc.)
    └── README.md                           # Qué hay en archive
```

---

## ACCIONES A REALIZAR

### 1. LIMPIEZA DE RAÍZ ✅
**Mover a `99_archive/historical_docs/`:**
- Todos los .md históricos (Baran, Korea, econometric, etc.)
- FINAL folders antiguas
- Scripts sueltos en raíz (ADD_VIETNAM.R, RUN_PIPELINE.R)

**Mantener en raíz:**
- 00_README.md (nuevo, consolidado)
- QUICKSTART.md (nuevo)
- CHANGELOG.md (consolidado de v1.0→v1.5)
- Carpetas principales (01_data, 02_scripts, 03_outputs, 04_documentation, 99_archive)

### 2. REORGANIZACIÓN DE SCRIPTS ✅
**Consolidar en `02_scripts/` (solo v1.5):**
- `01_generate_sdi.R` ← SDI_v1.5_SYSTEM/01_GENERATE_SDI_v1.5.R
- `02_generate_outputs.R` ← paso_05_dimensiones/GENERATE_FINAL_OUTPUTS_v1.5.R
- `03_generate_time_series.R` ← SDI_v1.5_SYSTEM/02_GENERATE_TIME_SERIES.R
- `utils/` ← Funciones auxiliares

**Archivar:**
- `paso_XX/` completos → `99_archive/versions_1.0_to_1.4/scripts/`

### 3. CONSOLIDACIÓN DE DATOS ✅
**`01_data/` estructura final:**
```
01_data/
├── raw/
│   └── MACRODATABASE_V8_OFFICIAL.csv      # Única fuente de verdad
├── processed/
│   ├── SDI_v1.5_PANEL.csv                 # Panel principal
│   ├── SDI_v1.5_AVERAGES.csv              # Promedios
│   └── capital_import_dependency.csv      # Auxiliar
└── README.md
```

**Archivar:**
- Databases antiguas (V1-V7) → `99_archive/old_databases/`

### 4. ORGANIZACIÓN DE OUTPUTS ✅
**Mantener solo:**
```
03_outputs/
├── tables/      # 8 CSV actualizados
├── maps/        # 3 PNG actualizados
├── rankings/    # 2 PNG actualizados
├── time_series/ # 6 PNG actualizados
└── README.md
```

**Archivar:**
- Outputs antiguos (SDI_1.2, FINAL folders) → `99_archive/old_outputs/`

### 5. DOCUMENTACIÓN CONSOLIDADA ✅
**Crear en `04_documentation/`:**

#### 01_METHODOLOGY_v1.5.md
- Overview del SDI
- 6 dimensiones explicadas
- Proceso de cálculo (PCA)
- Interpretación de resultados

#### 02_FORMULAS.md
- Fórmulas exactas de CD, FD, PD, TD, ND, DD
- Normalización p5-p95
- Cálculo PCA

#### 03_DATA_SOURCES.md
- OECD TIVA
- World Bank
- BACI trade data
- Construcción de variables

#### 04_CRITICAL_FIXES.md
- CD fix (Mar 5, 2026): VAX_IN y DFD_FVA removidos
- TD fix: Nueva fórmula separando producción y exportaciones
- FD fix: Nueva fórmula con 3 componentes
- Malaysia FD: Completion 1996-1998

#### 05_VERSION_HISTORY.md
- v1.0 → v1.2: Korea y Malaysia data fixes
- v1.2 → v1.4: TD y PD reorganización
- v1.4 → v1.5: CD critical fix, FD nueva fórmula
- Breaking changes y migration guides

### 6. ARCHIVE COMPLETO ✅
```
99_archive/
├── versions_1.0_to_1.4/
│   ├── scripts/           # Todos los paso_XX/
│   ├── documentation/     # Docs de versiones antiguas
│   └── README.md
├── old_outputs/
│   ├── SDI_1.2/
│   ├── FINAL_4-MARZO-2026/
│   ├── FINAL_CORRECTED_5-MARZO-2026/
│   └── README.md
├── old_databases/
│   ├── MACRODATABASE_V1-V7.csv files
│   └── README.md
├── historical_docs/
│   ├── Baran_ratio_analysis/
│   ├── Korea_integration/
│   ├── Econometric_analysis/
│   └── README.md
└── README.md              # Índice general del archive
```

---

## BENEFICIOS

✅ **Claridad:** Un solo lugar para cada cosa
✅ **Funcionalidad:** Scripts numerados en orden de ejecución
✅ **Reproducibilidad:** Todo documentado y versionado
✅ **Limpieza:** Archive para historia, raíz para trabajo actual
✅ **Facilidad de uso:** QUICKSTART.md para empezar rápido
✅ **Trazabilidad:** CHANGELOG documenta cambios v1.0→v1.5

---

## WORKFLOW TÍPICO (POST-REORGANIZACIÓN)

### Generar SDI v1.5 desde cero:
```bash
cd SDI-Lopez-2025

# 1. Generar SDI (PCA)
Rscript 02_scripts/01_generate_sdi.R

# 2. Generar outputs (mapas, tablas, rankings)
Rscript 02_scripts/02_generate_outputs.R

# 3. Generar series temporales
Rscript 02_scripts/03_generate_time_series.R
```

### Consultar resultados:
```
03_outputs/
├── tables/SDI_v1.5_Ranking_Table.csv      # Rankings
├── maps/SDI_v1.5_World_Map.png            # Mapa mundial
├── rankings/SDI_v1.5_Country_Rankings.png # Gráfico ranking
└── time_series/Brazil_dimensions_evolution.png
```

### Entender metodología:
```
04_documentation/
├── 01_METHODOLOGY_v1.5.md   # Leer primero
├── 02_FORMULAS.md            # Fórmulas técnicas
└── 04_CRITICAL_FIXES.md     # Cambios importantes
```

---

## PRÓXIMOS PASOS

1. ✅ **Crear estructura de carpetas**
2. ✅ **Mover archivos históricos a archive**
3. ✅ **Consolidar scripts en 02_scripts/**
4. ✅ **Limpiar 03_outputs/**
5. ✅ **Crear documentación consolidada**
6. ✅ **Crear README principal**
7. ✅ **Crear QUICKSTART.md**
8. ✅ **Validar que todo funciona**

---

**Implementación:** Paso a paso con validación en cada etapa
**Tiempo estimado:** ~30 minutos
**Riesgo:** Bajo (todo se mueve a archive, nada se borra)

---

**Status:** READY TO EXECUTE
