# PLAN REAL - Dependency Lab 3.0
**Fecha**: 10 Abril 2026
**Estado del Proyecto**: Producción - SDI v2.0 Implementado
**Última revisión**: Conversación con Emiliano - Clarificación de prioridades

---

## 🎯 CLARIFICACIONES IMPORTANTES

### ❌ CORRECCIONES A PLANES ANTERIORES

#### 1. ESR y CH NO son índices independientes
**INCORRECTO (planes anteriores):**
- CH, ESR y SMC como índices separados al mismo nivel que SDI

**CORRECTO:**
- **CH** (Currency Hierarchy) → Modula la dimensión **FD** (Financial Dependency)
  - `FD_adj = FD × (1 + 0.5 × (1 - CH))`
- **ESR** (Expanded Social Reproduction) → Modula la dimensión **DD** (Distributive Dependency)
  - `DD_adj = DD × (1 + 0.5 × (1 - ESR))`
- **SMC** (State Mediating Capacity) → Índice INDEPENDIENTE complementario a SDI

**Fórmula SDI v2.0:**
```
SDI_v2.0 = PCA(CD, FD_adj, PD, TD, ND, DD_adj)

Donde:
  FD_adj = Financial Dependency ajustado por CH
  DD_adj = Distributive Dependency ajustado por ESR
```

#### 2. SDI v2.0 - Estado Real
**✅ YA IMPLEMENTADO:**
- Backend: Datos en MACRODATABASE_V10
- Frontend: Mapa principal usa SDI_v2.0
- API: Endpoints funcionando
- Cálculo: PCA con 6 dimensiones (2 ajustadas)

**❌ NO NECESARIO:**
- Tabs específicos de "SDI v2.0 Analysis" (el sistema YA usa v2.0)
- Controllers específicos SDIv2Controller (funcionalidad ya existe en SDIController)

---

## 📋 PRIORIDADES REALES (Acordadas)

### 🔴 **PRIORIDAD 1: EXPANSIÓN GEOGRÁFICA**
**Estado**: En curso (Emiliano calculando)
**Objetivo**: Ampliar cobertura de países más allá de los 45 actuales

**Acciones pendientes:**
- [ ] Esperar cálculos de Emiliano para nuevos países
- [ ] Integrar nuevos países cuando estén listos
- [ ] Validar que SDI v2.0, SMC funcionen con países ampliados
- [ ] Actualizar documentación con nueva cobertura

**Países candidatos mencionados en planes previos:**
- TUR (Turquía), RUS (Rusia), EGY (Egipto), PHL (Filipinas)
- Otros por definir según criterios de Emiliano

---

### 🔴 **PRIORIDAD 2: MEJORAR METODOLOGÍA (Documentación)**
**Estado**: CRÍTICO - Errores actuales afectan credibilidad
**Objetivo**: Corregir errores y actualizar documentación metodológica

#### 2.1 Errores críticos identificados en Frontend
**Tab "Methodology" del dashboard tiene información incorrecta:**

1. **ND mal etiquetado**
   - ❌ "Natural Dependency"
   - ✅ "Network Dependency"

2. **Descripción incorrecta de CH/ESR**
   - ❌ CH y ESR como índices independientes
   - ✅ CH modula FD, ESR modula DD (son ajustes, no índices separados)

3. **Variables desactualizadas**
   - ❌ ESR: 5 variables
   - ✅ ESR: 6-8 variables en 3 sub-dimensiones con ponderaciones
   - ❌ SMC: 6 variables promedio simple
   - ✅ SMC: 7 variables en 3 sub-dimensiones con ponderaciones

4. **Cobertura desactualizada**
   - ❌ 42 países, 1995-2023
   - ✅ 45 países, 1960-2024

**Acciones:**
- [ ] Corregir etiqueta ND en frontend
- [ ] Actualizar tab Methodology con arquitectura correcta (CH→FD, ESR→DD)
- [ ] Documentar ponderaciones reales de ESR y SMC
- [ ] Actualizar cobertura de datos
- [ ] Agregar justificaciones teóricas (dependency theory, world-systems, etc.)

#### 2.2 Documentación metodológica oficial
**Referencia**: `/docs/methodology/` (16 documentos, 800+ páginas)

**Tarea**: Asegurar que frontend refleje fielmente estos documentos

---

### 🟡 **PRIORIDAD 3: MEJORAR SMC**
**Estado**: Requiere revisión metodológica
**Objetivo**: Refinar State Mediating Capacity Index

**Problemas identificados:**
1. **FDI Regulation component problemático**
   - China (0.214) aparece con menos regulación que Tailandia (0.268)
   - OECD mide restricciones formales, no capacidad estatal real

2. **Posible variable faltante**: `public_emp` (empleo público %)

**Opciones de mejora:**
- A) Eliminar FDI regulation (como se hizo con monetary_sov)
- B) Reemplazar con otro indicador de capacidad estatal
- C) Ajuste manual para casos como China
- D) Mantener pero documentar limitaciones

**Acciones:**
- [ ] Revisar metodología SMC actual
- [ ] Decidir sobre FDI regulation component
- [ ] Validar que todas las 7 variables estén presentes y correctas
- [ ] Recalcular SMC si hay cambios
- [ ] Documentar decisiones metodológicas

---

### 🟡 **PRIORIDAD 4: ARQUITECTURA DE DATOS - PROBLEMA DE PERFORMANCE**

#### 4.1 Estado Actual: CSV + Cache In-Memory
**Archivo actual**: `MACRODATABASE_V10_with_SRO.csv`
- Tamaño: 706 MB
- Filas: 275,284
- Variables: 381
- Tiempo de carga: ~40-75 segundos al inicio del backend
- Memoria: ~2 GB en RAM

**Ventajas actuales:**
- ✅ Simple (no requiere servidor DB)
- ✅ Portable (solo archivos CSV)
- ✅ Funciona bien una vez cargado (<1 seg queries)

**Problemas actuales:**
- ⚠️ Tiempo de inicio lento (75 segundos)
- ⚠️ Alto uso de memoria (2GB)
- ⚠️ Difícil de actualizar (requiere reiniciar backend)
- ⚠️ Escalabilidad limitada si crece más

#### 4.2 Opciones de Migración a SQL

##### **OPCIÓN A: SQLite (Recomendada - Bajo Riesgo)**
**Ventajas:**
- ✅ Archivo único portable (.db)
- ✅ No requiere servidor separado
- ✅ Queries rápidas con índices
- ✅ Fácil migración desde CSV
- ✅ .NET tiene soporte nativo (Microsoft.Data.Sqlite)
- ✅ Backup/versionado simple (copiar archivo .db)

**Desventajas:**
- ⚠️ No óptimo para escrituras concurrentes (solo lectura aquí)
- ⚠️ Límite teórico 281 TB (no es problema)

**Implementación estimada:** 1-2 días
**Riesgo:** BAJO

##### **OPCIÓN B: PostgreSQL (Mayor Robustez - Riesgo Medio)**
**Ventajas:**
- ✅ Queries muy rápidas con índices
- ✅ Soporte para análisis complejos (window functions, CTEs)
- ✅ Escalable a millones de filas
- ✅ Backup profesional

**Desventajas:**
- ⚠️ Requiere servidor PostgreSQL corriendo
- ⚠️ Configuración más compleja
- ⚠️ Portabilidad reducida (necesita servidor en cualquier máquina)

**Implementación estimada:** 3-5 días
**Riesgo:** MEDIO

##### **OPCIÓN C: Mantener CSV + Optimizaciones (Sin Cambio - Riesgo Cero)**
**Mejoras posibles:**
- Comprimir CSV (gzip)
- Lazy loading (cargar solo columnas necesarias)
- Particionar por año
- Cache más eficiente

**Implementación estimada:** 1-2 días
**Riesgo:** CERO

#### 4.3 Recomendación

**Para el contexto actual (investigación académica, dashboard local):**

```
FASE 1 (Inmediata): Optimizar CSV actual
  - Implementar lazy loading
  - Mejorar cache
  - Comprimir archivos
  → Tiempo: 1-2 días, Riesgo: BAJO

FASE 2 (Si expansión continúa): Migrar a SQLite
  - Si llegas a >100 países o >500 variables
  - Migración gradual (CSV + SQLite en paralelo)
  - Rollback fácil si hay problemas
  → Tiempo: 2-3 días, Riesgo: BAJO

FASE 3 (Solo si publicas como servicio web): PostgreSQL
  - Si el dashboard se hace público y tiene múltiples usuarios
  - Requiere infraestructura más seria
  → Tiempo: 1 semana, Riesgo: MEDIO
```

**Acciones:**
- [ ] Documentar arquitectura actual de datos
- [ ] Medir performance actual (benchmarks)
- [ ] Implementar optimizaciones CSV (Fase 1)
- [ ] Preparar script de migración CSV → SQLite (para cuando sea necesario)
- [ ] Documentar plan de migración y rollback

---

### 🟢 **PRIORIDAD 5: CONSOLIDACIÓN Y ORDEN DE MATERIALES**

#### 5.1 Problema: Documentación fragmentada y potencialmente confusa

**Observación**: Muchos planes, documentos de sesiones, algunos desactualizados

**Directorio `/docs/`:**
- `planning/`: 14 planes (algunos contradictorios o desactualizados)
- `sessions/`: 20+ reportes de sesiones
- `methodology/`: 16 documentos metodológicos (OFICIALES)
- `implementation/`, `features/`, `diagnostics/`, `archive/`

**Riesgo**: Confusión sobre qué es válido, duplicación de info

#### 5.2 Acciones de Consolidación

**Paso 1: Identificar documentos obsoletos**
- [ ] Marcar planes pre-abril 2026 como `[OBSOLETO]` o mover a `/archive/`
- [ ] Especialmente: PLAN_MAESTRO_SDI_v2.0_COMPLETO.md (contiene errores CH/ESR)

**Paso 2: Crear documentos "source of truth"**
- [ ] `ARCHITECTURE.md` - Arquitectura real del sistema (CH→FD, ESR→DD, SMC independiente)
- [ ] `DATA_PIPELINE.md` - Pipeline completo de datos (CSV → R → Backend → Frontend)
- [ ] `METHODOLOGY_MASTER.md` - Resumen metodológico oficial (referencia a `/methodology/`)
- [ ] `ROADMAP_2026.md` - Plan real acordado (este documento + actualizaciones)

**Paso 3: Unificar convenciones**
- [ ] Nombres de variables (verificar consistencia CSV ↔ Backend ↔ Frontend)
- [ ] Etiquetas de dimensiones (asegurar ND = Network en todo)
- [ ] Convenciones de nomenclatura de archivos

**Paso 4: README principal actualizado**
- [ ] Actualizar `/README.md` como entrada principal
- [ ] Links a documentos "source of truth"
- [ ] Eliminar info contradictoria

---

## 📊 TRACKING DE TAREAS

### En Progreso
- 🔄 Expansión geográfica (Emiliano calculando)

### Próximas Acciones Inmediatas
1. ✅ Crear este documento (PLAN_REAL_ABRIL_2026.md)
2. [ ] Corregir errores críticos de metodología en frontend (1-2 días)
3. [ ] Documentar arquitectura de datos y problema de performance (1 día)
4. [ ] Identificar documentos obsoletos y marcarlos (2-3 horas)
5. [ ] Evaluar mejoras SMC (revisar con Emiliano)

### Bloqueadas (Esperando)
- Integración de nuevos países (esperando cálculos de Emiliano)
- Decisión sobre SMC mejoras (FDI regulation component)
- Decisión sobre migración SQL (evaluar después de optimizaciones CSV)

---

## 🗓️ TIMELINE ESTIMADO

### Semana 1 (11-17 Abril)
- **Día 1-2**: Corregir metodología frontend (errores críticos)
- **Día 3**: Documentar arquitectura de datos
- **Día 4-5**: Consolidación de materiales (identificar obsoletos, crear docs "source of truth")

### Semana 2 (18-24 Abril)
- **Día 1-2**: Optimizaciones CSV (lazy loading, cache mejorado)
- **Día 3-4**: Revisar SMC metodología (decisión sobre FDI regulation)
- **Día 5**: Integrar nuevos países (si están listos)

### Semana 3-4 (25 Abril - 8 Mayo)
- Según necesidades que surjan
- Posible: Preparar migración SQLite (si expansión lo requiere)
- Posible: Implementar mejoras SMC
- Documentación académica para papers

---

## 📝 NOTAS IMPORTANTES

### Sobre CH y ESR
- **NO son índices independientes**
- Son **ajustes estructurales** a dimensiones de SDI
- CH captura jerarquía monetaria (países con monedas hegemónicas tienen menor dependencia financiera)
- ESR captura provisión social estatal (países con mejor reproducción social tienen menor dependencia distributiva)

### Sobre SDI v2.0
- **Ya está implementado** en todo el sistema
- No requiere tabs adicionales específicos
- El dashboard principal YA usa v2.0

### Sobre SMC
- ES un índice independiente complementario a SDI
- Mide capacidad estatal para mediar relaciones estado-capital
- Requiere refinamiento metodológico

### Sobre Expansión Geográfica
- En curso (Emiliano calculando)
- Prioridad cuando estén los datos listos
- Verificar que sistema escale bien

### Sobre Migración SQL
- **No es urgente** pero debe estar documentado el riesgo
- Probar optimizaciones CSV primero
- SQLite como plan B (bajo riesgo)
- PostgreSQL solo si se hace público

---

## 🎯 OBJETIVOS FINALES (2026)

1. **✅ SDI v2.0 Robusto y Documentado**
   - Metodología impecable, sin errores
   - Cobertura geográfica amplia
   - Sistema performante

2. **✅ SMC Refinado**
   - Componentes metodológicamente sólidos
   - Documentación clara de decisiones

3. **✅ Sistema Escalable**
   - Arquitectura de datos óptima
   - Performance adecuada para expansión

4. **✅ Documentación Unificada**
   - Sin contradicciones
   - "Source of truth" claro
   - Fácil de entender para nuevos usuarios/colaboradores

5. **📄 Publicable**
   - Paper metodológico exportable
   - Visualizaciones académicas listas
   - Dashboard presentable

---

**Responsable**: Emiliano López + Claude Code
**Próxima revisión**: Después de correcciones metodológicas frontend
**Contacto para dudas**: Este documento es el plan oficial actual
