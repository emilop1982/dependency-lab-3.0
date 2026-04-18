# Documentos Obsoletos y Plan de Consolidación
**Fecha**: 10 Abril 2026
**Propósito**: Identificar documentación desactualizada y proponer consolidación

---

## 🚨 PROBLEMA IDENTIFICADO

El proyecto tiene **múltiples planes y documentos**, algunos con **información contradictoria** o **desactualizada**, especialmente sobre la arquitectura de CH/ESR/SMC.

**Riesgo**: Confusión sobre qué es válido, duplicación de esfuerzos, errores conceptuales.

---

## 📁 DOCUMENTOS OBSOLETOS IDENTIFICADOS

### CATEGORÍA A: Planes Pre-SDI v2.0 (Marzo 2026 o anteriores)

#### ❌ OBSOLETO - Contiene errores conceptuales sobre CH/ESR

**`/docs/planning/PLAN_MAESTRO_SDI_2.0.md`** (6 Marzo 2026)
- **Problema**: Trata CH, ESR, SMC como índices independientes al mismo nivel que SDI
- **Error**: No refleja que CH→FD_adj y ESR→DD_adj son AJUSTES, no índices separados
- **Acción**: Mover a `/docs/archive/2026-03/` con nota de obsolescencia

**`/docs/PLAN_MAESTRO_SDI_v2.0_COMPLETO.md`** (6 Marzo 2026)
- **Problema**: Mismo error conceptual, plan de implementación ya ejecutado
- **Acción**: Mover a `/docs/archive/2026-03/`

**`/docs/planning/PLAN_INTEGRACION_CH_ESR_SMC.md`**
- **Problema**: Plan de integración que ya se completó
- **Acción**: Mover a `/docs/archive/completed/`

**`/docs/planning/PLAN_IMPLEMENTACION_SDI_v2.0.md`**
- **Problema**: SDI v2.0 ya está implementado
- **Acción**: Mover a `/docs/archive/completed/`

---

#### ⚠️ PARCIALMENTE OBSOLETO - Requiere actualización

**`/docs/planning/PLAN_EXPANSION_SDI_SMC.md`**
- **Problema**: Puede tener info desactualizada sobre países/variables
- **Acción**: Revisar y actualizar o archivar

**`/docs/planning/PLAN_CORRECCION_DASHBOARD.md`**
- **Problema**: Correcciones probablemente ya aplicadas
- **Acción**: Verificar si se completó, archivar si está hecho

**`/docs/planning/PLAN_MIGRACION_ECHARTS_GEOJSON.md`**
**`/docs/planning/PLAN_MIGRACION_DECKGL_MAPLIBRE.md`**
- **Problema**: Planes de migración de mapas, estado incierto
- **Acción**: Verificar si se completaron, archivar o mantener como referencia

---

#### 🤔 ESTADO INCIERTO - Requiere revisión

**`/docs/planning/PRIORIDADES_PROXIMAS_SESIONES.md`** (26 Marzo 2026)
- **Contenido**: Plan de trabajo con Opción C (revisión dashboard tabs)
- **Acción**: Comparar con PLAN_REAL_ABRIL_2026.md, probablemente obsoleto

**`/docs/planning/PLAN_PROXIMAS_SESIONES.md`**
**`/docs/planning/PLAN_TRABAJO_CONCRETO.md`**
- **Acción**: Revisar si siguen vigentes o son redundantes

---

### CATEGORÍA B: Documentos de Sesiones (Archivos Históricos)

**`/docs/sessions/`** (20+ documentos)
- **Naturaleza**: Reportes históricos de sesiones de trabajo
- **Acción**: **MANTENER** como registro histórico, pero **NO** como documentación oficial
- **Reorganización**: Crear subcarpetas por mes/año
  ```
  /docs/sessions/
    ├── 2026-03/
    │   ├── SESSION_2026-03-24.md
    │   ├── SESSION_2026-03-31.md
    │   └── ...
    ├── 2026-04/
    │   └── SESSION_2026-04-01_SRO_Visualizations.md
    └── README.md  (índice de sesiones)
  ```

---

### CATEGORÍA C: Planes de Expansión

**`/docs/PLAN_EXPANSION_STATUS_APR_2026.md`**
- **Estado**: Actualizado (6 Abril 2026)
- **Problema**: Contiene errores sobre CH/ESR como índices independientes
- **Acción**: **ACTUALIZAR** con arquitectura correcta, luego mantener

---

## ✅ DOCUMENTOS VÁLIDOS Y OFICIALES

### Metodología (Source of Truth)
**`/docs/methodology/`** (16 documentos)
- ✅ `00_METODOLOGIA_INDICE_MASTER.md`
- ✅ `02_SDI_v2.0_METODOLOGIA.md`
- ✅ `03_CH_METODOLOGIA.md`
- ✅ `04_ESR_v2_METODOLOGIA.md`
- ✅ `05_SMC_METODOLOGIA.md`
- ✅ `06_SRO_METODOLOGIA.md`
- ✅ `10_MACRODATABASE_V10_DOCUMENTATION.md`
- ... (resto son válidos)

**Acción**: **MANTENER** como documentación oficial metodológica

---

### Nuevos Documentos Oficiales (Abril 2026)
- ✅ `/docs/planning/PLAN_REAL_ABRIL_2026.md` (ESTE plan - oficial actual)
- ✅ `/docs/DATA_ARCHITECTURE_AND_PERFORMANCE.md` (arquitectura técnica)
- ✅ `/README.md` (entrada principal del proyecto)

---

## 🎯 PLAN DE CONSOLIDACIÓN

### FASE 1: Archivar Documentos Obsoletos (1 hora)

```bash
# Crear estructura de archivo
mkdir -p /docs/archive/2026-03-obsolete
mkdir -p /docs/archive/completed
mkdir -p /docs/archive/superseded

# Mover documentos obsoletos con errores conceptuales
mv /docs/planning/PLAN_MAESTRO_SDI_2.0.md \
   /docs/archive/2026-03-obsolete/

mv /docs/PLAN_MAESTRO_SDI_v2.0_COMPLETO.md \
   /docs/archive/2026-03-obsolete/

# Mover planes completados
mv /docs/planning/PLAN_INTEGRACION_CH_ESR_SMC.md \
   /docs/archive/completed/

mv /docs/planning/PLAN_IMPLEMENTACION_SDI_v2.0.md \
   /docs/archive/completed/

# Agregar README en cada carpeta de archivo explicando por qué
```

---

### FASE 2: Agregar Advertencias a Documentos Archivados (30 min)

**Prepend a cada archivo archivado:**
```markdown
---
**⚠️ DOCUMENTO OBSOLETO**
**Fecha de archivo**: 10 Abril 2026
**Razón**: [Contiene errores conceptuales / Ya implementado / Superseded por...]
**Documento actual**: Ver `/docs/planning/PLAN_REAL_ABRIL_2026.md`
---

[Contenido original...]
```

---

### FASE 3: Crear Documentos "Source of Truth" (2-3 horas)

#### 3.1 ARCHITECTURE.md (Prioritario)
**`/docs/ARCHITECTURE.md`**
```markdown
# Arquitectura del Sistema Dependency Lab 3.0

## Índices y Ajustes

### SDI v2.0 (Structural Dependency Index)
Fórmula: PCA(CD, FD_adj, PD, TD, ND, DD_adj)

### Componentes:
1. CD (Commercial Dependency) - Sin ajuste
2. **FD_adj** - Financial Dependency ajustado por CH
   - FD_adj = FD × (1 + 0.5 × (1 - CH))
   - CH (Currency Hierarchy) NO es índice independiente
3. PD (Productive Dependency) - Sin ajuste
4. TD (Technological Dependency) - Sin ajuste
5. ND (**Network** Dependency) - Sin ajuste
6. **DD_adj** - Distributive Dependency ajustado por ESR
   - DD_adj = DD × (1 + 0.5 × (1 - ESR))
   - ESR (Expanded Social Reproduction) NO es índice independiente

### SMC (State Mediating Capacity)
Índice INDEPENDIENTE complementario a SDI
Mide capacidad estatal para mediar relaciones estado-capital

### SRO (Social Reproduction Outcomes)
Estudios profundos de casos: Vietnam, Indonesia, Malaysia
329 indicadores estructurales en 4 dimensiones (D1-D4)
```

---

#### 3.2 DATA_PIPELINE.md
**`/docs/DATA_PIPELINE.md`**
```markdown
# Pipeline de Datos - Dependency Lab 3.0

## Flujo Completo

1. **Extracción** (R scripts)
   - /scripts/00_data_extraction/
   - Output: CSV individuales por variable

2. **Procesamiento** (R scripts)
   - /scripts/01_data_processing/
   - Cálculo de índices (CH, ESR, SMC)
   - Ajustes (FD_adj, DD_adj)
   - PCA para SDI v2.0

3. **Consolidación**
   - Output: MACRODATABASE_V10_with_SRO.csv (706 MB)

4. **Backend API** (.NET)
   - Cache in-memory (2 GB RAM)
   - Controllers REST API

5. **Frontend** (HTML + JS)
   - Dashboard interactivo
   - Visualizaciones Plotly/Cytoscape

Ver: DATA_ARCHITECTURE_AND_PERFORMANCE.md para detalles técnicos
```

---

#### 3.3 METHODOLOGY_MASTER.md
**`/docs/METHODOLOGY_MASTER.md`**
```markdown
# Metodología Master - Dependency Lab 3.0

Este documento es el índice de la documentación metodológica oficial.

## Documentación Oficial (Source of Truth)

### Índices Principales
1. **SDI v2.0**: `/docs/methodology/02_SDI_v2.0_METODOLOGIA.md`
2. **SMC**: `/docs/methodology/05_SMC_METODOLOGIA.md`
3. **SRO**: `/docs/methodology/06_SRO_METODOLOGIA.md`

### Componentes de SDI v2.0
4. **CH (ajuste de FD)**: `/docs/methodology/03_CH_METODOLOGIA.md`
5. **ESR v2 (ajuste de DD)**: `/docs/methodology/04_ESR_v2_METODOLOGIA.md`

### Datos y Dimensiones
6. **MACRODATABASE_V10**: `/docs/methodology/10_MACRODATABASE_V10_DOCUMENTATION.md`
7. **Dimensiones (CD, FD, PD, TD, ND, DD)**: `/docs/methodology/07_DIMENSIONES_CALCULO.md`

### Análisis
8. **Network Analysis**: `/docs/methodology/11_NETWORK_ANALYSIS_METODOLOGIA.md`
9. **Econometric**: `/docs/methodology/08_ECONOMETRIC_ANALYSIS_METODOLOGIA.md`

## Arquitectura del Sistema
- `/docs/ARCHITECTURE.md` - Relación entre componentes
- `/docs/DATA_ARCHITECTURE_AND_PERFORMANCE.md` - Infraestructura técnica

## Plan Actual
- `/docs/planning/PLAN_REAL_ABRIL_2026.md` - Roadmap oficial
```

---

#### 3.4 ROADMAP_2026.md
**`/docs/ROADMAP_2026.md`**
```markdown
# Roadmap 2026 - Dependency Lab 3.0

Ver: `/docs/planning/PLAN_REAL_ABRIL_2026.md` (documento oficial)

## Resumen Ejecutivo

### ✅ Completado (Abril 2026)
- SDI v2.0 implementado y funcionando
- Dashboard con 7 tabs operativos
- SRO estudios profundos (VNM, IDN, MYS)
- 45 países, 381 variables, 1960-2024

### 🔴 Prioridades Actuales
1. Expansión geográfica (en curso)
2. Corregir metodología en frontend
3. Mejorar SMC (revisar FDI regulation)
4. Optimizar arquitectura de datos (CSV → SQL?)
5. Consolidar documentación

### 🗓️ Timeline
- Abril 2026: Correcciones metodológicas + optimizaciones
- Mayo-Junio 2026: Expansión geográfica + mejoras SMC
- Segundo semestre: Según nuevas necesidades
```

---

### FASE 4: Reorganizar /docs/sessions/ (1 hora)

```bash
# Crear estructura por mes
mkdir -p /docs/sessions/2026-03
mkdir -p /docs/sessions/2026-04

# Mover sesiones por fecha
mv /docs/sessions/SESSION_2026-03-*.md /docs/sessions/2026-03/
mv /docs/sessions/SESION_*-03-26*.md /docs/sessions/2026-03/
mv /docs/sessions/PROGRESO_SESION_*-03-26*.md /docs/sessions/2026-03/

mv /docs/sessions/SESSION_2026-04-*.md /docs/sessions/2026-04/

# Crear índice
cat > /docs/sessions/README.md << 'EOF'
# Registro de Sesiones - Dependency Lab 3.0

Documentos históricos de sesiones de trabajo.

## 2026-04
- [SESSION_2026-04-01_SRO_Visualizations.md](2026-04/SESSION_2026-04-01_SRO_Visualizations.md) - SRO dashboard completo

## 2026-03
- [SESSION_2026-03-31_FINAL_SUMMARY.md](2026-03/SESSION_2026-03-31_FINAL_SUMMARY.md)
- [PROGRESO_SESION_24-03-26.md](2026-03/PROGRESO_SESION_24-03-26.md)
- ... (ver carpeta)

**Nota**: Estos son registros históricos. Para el plan actual, ver `/docs/planning/PLAN_REAL_ABRIL_2026.md`
EOF
```

---

### FASE 5: Actualizar README.md Principal (30 min)

**`/README.md`** (actualizar sección de documentación)

```markdown
## 📚 Documentación

### Para Empezar
1. **README.md** (este archivo) - Entrada principal
2. **[ARCHITECTURE.md](docs/ARCHITECTURE.md)** - Arquitectura del sistema
3. **[PLAN_REAL_ABRIL_2026.md](docs/planning/PLAN_REAL_ABRIL_2026.md)** - Roadmap actual

### Metodología Oficial
Ver carpeta **[/docs/methodology/](docs/methodology/)** (16 documentos, 800+ páginas)
- Índice: [00_METODOLOGIA_INDICE_MASTER.md](docs/methodology/00_METODOLOGIA_INDICE_MASTER.md)

### Documentación Técnica
- [DATA_ARCHITECTURE_AND_PERFORMANCE.md](docs/DATA_ARCHITECTURE_AND_PERFORMANCE.md) - Infraestructura y performance
- [METHODOLOGY_MASTER.md](docs/METHODOLOGY_MASTER.md) - Índice metodológico

### Histórico
- [/docs/sessions/](docs/sessions/) - Registro de sesiones de trabajo
- [/docs/archive/](docs/archive/) - Documentos obsoletos/completados

### ⚠️ Documentos Obsoletos
Planes pre-abril 2026 pueden contener errores conceptuales (CH/ESR como índices independientes).
Ver: [DOCUMENTOS_OBSOLETOS_Y_CONSOLIDACION.md](docs/DOCUMENTOS_OBSOLETOS_Y_CONSOLIDACION.md)
```

---

## 📋 CHECKLIST DE CONSOLIDACIÓN

### Inmediato (Hoy)
- [ ] Crear `/docs/archive/2026-03-obsolete/`
- [ ] Crear `/docs/archive/completed/`
- [ ] Mover PLAN_MAESTRO_SDI_2.0.md y similares a archive
- [ ] Agregar warnings a archivos archivados

### Esta Semana
- [ ] Crear ARCHITECTURE.md
- [ ] Crear DATA_PIPELINE.md
- [ ] Crear METHODOLOGY_MASTER.md
- [ ] Crear ROADMAP_2026.md (link a PLAN_REAL_ABRIL_2026.md)
- [ ] Reorganizar /docs/sessions/ por mes
- [ ] Actualizar README.md principal

### Próxima Semana
- [ ] Revisar planes con estado incierto
- [ ] Decidir si archivar o mantener
- [ ] Crear índice completo de documentación válida
- [ ] Documentar convenciones de nomenclatura

---

## 🎯 RESULTADO ESPERADO

### Antes (Confuso)
```
/docs/
  ├── 50+ archivos mezclados
  ├── Planes contradictorios
  ├── Info desactualizada
  └── Difícil saber qué es válido
```

### Después (Claro)
```
/docs/
  ├── README.md → Entrada principal
  ├── ARCHITECTURE.md → Arquitectura sistema
  ├── METHODOLOGY_MASTER.md → Índice metodología
  ├── ROADMAP_2026.md → Plan actual
  ├── DATA_ARCHITECTURE_AND_PERFORMANCE.md → Infraestructura
  │
  ├── methodology/ (16 docs oficiales)
  │   └── 00_METODOLOGIA_INDICE_MASTER.md
  │
  ├── planning/
  │   ├── PLAN_REAL_ABRIL_2026.md ⭐ OFICIAL
  │   └── [otros planes activos]
  │
  ├── sessions/ (histórico, organizado por mes)
  │   ├── 2026-03/
  │   ├── 2026-04/
  │   └── README.md
  │
  └── archive/ (obsoletos, marcados claramente)
      ├── 2026-03-obsolete/
      ├── completed/
      └── README.md
```

**Beneficios**:
- ✅ Documentación clara y sin contradicciones
- ✅ Fácil encontrar información oficial
- ✅ Nuevos usuarios/colaboradores no se confunden
- ✅ Histórico preservado pero separado
- ✅ Arquitectura correcta (CH→FD, ESR→DD) en docs oficiales

---

**Responsable**: Claude Code + Emiliano
**Tiempo estimado**: 4-6 horas total
**Prioridad**: ALTA (afecta claridad del proyecto)
