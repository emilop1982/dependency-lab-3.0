# PLAN DE RENOVACIÓN INTEGRAL - DEPENDENCY LAB 3.0 DASHBOARD
## SDI v2.0 + SMC + ESR Complete Integration

**Fecha:** 24 Marzo 2026
**Objetivo:** Renovar completamente el dashboard para reflejar SDI v2.0, SMC, ESR con coherencia técnica y estética

---

## FILOSOFÍA DEL PLAN

1. **Backend primero, Frontend después**
2. **Paso a paso con aprobación en cada etapa**
3. **Unidad estética consistente** (paleta de colores, tipografía, layouts)
4. **Limpieza y profesionalización** (nombres de variables, diccionarios, documentación)
5. **Testing en cada paso**

---

## FASE 1: DIAGNÓSTICO Y PREPARACIÓN

### 1.1 Estado Actual del Backend

**Controllers disponibles:**
- ✅ `DescriptiveController.cs` - Funciona con MACRODATABASE_V9
- ✅ `SDIController.cs` - Funciona, usa SDI v1.5 (legacy)
- ✅ `AnalysisController.cs` - Estado: revisar
- ⚠️ `NetworkController.cs` - Placeholder (sin datos BACI)
- ❌ `EconometricController.cs` - Deshabilitado (requiere Agents)
- ❌ `ReportController.cs` - Deshabilitado (requiere Agents)

**Datos disponibles:**
- ✅ MACRODATABASE_V9 (2,975 obs, 183 vars, 1995-2023)
- ✅ SDI_v2.0_PANEL.csv (828 obs, 1996-2023, 30 países)
- ✅ Variables SDI v2.0: `SDI_v2.0`, `FD_adj_v2`, `DD_adj_v2`
- ✅ Variables CH: 6 componentes
- ✅ Variables ESR_v2: 6 componentes
- ✅ Variables SMC: 7 componentes
- ❌ Datos BACI (trade networks) - NO disponibles

### 1.2 Estado Actual del Frontend

**Pestañas existentes:**
1. Overview - ¿Funciona?
2. SDI Map - **USA SDI v1.5** (necesita actualizar a v2.0)
3. Descriptive - ¿Funciona?
4. Econometric - **NO funciona** (backend deshabilitado)
5. Network - **NO funciona** (faltan datos BACI)
6. AI Reports - ¿Funciona con Claude API?
7. SDI Components - ¿Funciona?

**Pestañas faltantes:**
- ❌ Currency Hierarchy (CH)
- ❌ Social Reproduction (ESR/SRO)
- ❌ State Capacity (SMC)

**Problemas identificados:**
- ❌ Correlations no funcionan
- ❌ Network Analysis no funciona (sin BACI)
- ❌ Econometric Analysis no funciona
- ❌ Variables mostradas son legacy (v1.5)
- ❌ Diccionario de variables no visible
- ❌ Nombres de variables poco claros
- ❌ Estética inconsistente

---

## FASE 2: BACKEND - ACTUALIZACIÓN COMPLETA

### 2.1 Controllers - Prioridades

**PRIORIDAD ALTA:**
1. **DescriptiveController** - Actualizar para SDI v2.0
   - Añadir endpoint específico para SDI v2.0
   - Añadir endpoint para CH components
   - Añadir endpoint para ESR components
   - Añadir endpoint para SMC components
   - Mejorar correlations endpoint

2. **SDIController** - Renovar completamente
   - Cambiar de SDI v1.5 a SDI v2.0
   - Usar columnas correctas: `SDI_v2.0`, no `SDI`
   - Retornar componentes v2.0: FD_adj, DD_adj, CH, ESR, SMC

3. **Crear CHController** (nuevo)
   - GET /api/CH/components?year=2023
   - GET /api/CH/rankings?year=2023
   - GET /api/CH/timeseries?country=ARG

4. **Crear ESRController** (nuevo)
   - GET /api/ESR/components?year=2023
   - GET /api/ESR/rankings?year=2023
   - GET /api/ESR/timeseries?country=ARG

5. **Crear SMCController** (nuevo)
   - GET /api/SMC/components?year=2023
   - GET /api/SMC/rankings?year=2023
   - GET /api/SMC/timeseries?country=ARG

**PRIORIDAD MEDIA:**
6. **AnalysisController** - Revisar y actualizar
   - Verificar endpoints existentes
   - Añadir análisis comparativos v1.5 vs v2.0

**PRIORIDAD BAJA (dejar para después):**
7. **NetworkController** - Requiere datos BACI
8. **EconometricController** - Requiere reconstruir sin Agents
9. **ReportController** - Requiere reconstruir sin Agents

### 2.2 Diccionario de Variables

**Crear endpoint: GET /api/Descriptive/dictionary**

Retornar JSON con:
```json
{
  "variables": [
    {
      "name": "SDI_v2.0",
      "label": "Synthetic Dependency Index v2.0",
      "description": "Índice sintético de dependencia basado en PCA de 6 dimensiones ajustadas",
      "range": "[0, 1]",
      "source": "Calculado (PCA)",
      "category": "Dependency",
      "version": "2.0"
    },
    // ... todas las 183 variables
  ],
  "categories": ["Dependency", "Currency Hierarchy", "Social Reproduction", "State Capacity", "Trade", "Finance", "Production"]
}
```

### 2.3 Actualización de Nombres de Variables

**Mapeo de nombres amigables:**

| Variable Técnica | Nombre Amigable | Categoría |
|------------------|-----------------|-----------|
| `SDI_v2.0` | Synthetic Dependency Index v2.0 | Dependency |
| `FD_adj_v2` | Financial Dependency (adjusted) | Dependency |
| `DD_adj_v2` | Distributive Dependency (adjusted) | Dependency |
| `CH_index` | Currency Hierarchy Index | Currency |
| `CH_sdr_weight` | SDR Basket Weight | Currency |
| `CH_swap_access` | Central Bank Swap Access | Currency |
| `CH_fx_reserves` | FX Reserves Share | Currency |
| `ESR_v2` | Expanded Social Reproduction | Social |
| `ESR_life_exp_norm` | Life Expectancy (normalized) | Social |
| `ESR_flfp_norm` | Female Labor Participation | Social |
| `ESR_mmr_norm` | Maternal Mortality (inverted) | Social |
| `SMC_index` | State Mediating Capacity | State |
| `SMC_mva` | Manufacturing Value Added | State |
| `SMC_kaopen` | Capital Account Control | State |
| `SMC_monetary_sov` | Monetary Sovereignty | State |

---

## FASE 3: FRONTEND - RENOVACIÓN COMPLETA

### 3.1 Estructura de Pestañas Propuesta

**Pestañas principales (orden sugerido):**

1. **📊 Overview** - Dashboard general con KPIs
2. **🗺️ SDI Map** - Mapa mundial con SDI v2.0
3. **📈 Dependency Analysis** - Análisis detallado SDI v2.0
4. **💰 Currency Hierarchy** - CH components y rankings (NUEVO)
5. **👥 Social Reproduction** - ESR components y rankings (NUEVO)
6. **🏛️ State Capacity** - SMC components y rankings (NUEVO)
7. **📊 Descriptive Statistics** - Stats y correlaciones
8. **🤖 AI Reports** - Reportes con Claude
9. **ℹ️ Methodology** - Explicación metodológica (NUEVO)

### 3.2 Paleta de Colores y Estética

**Colores propuestos (mantener consistencia):**

```css
:root {
    /* Primary gradients (actual) */
    --primary-gradient: linear-gradient(135deg, #ec4899 0%, #a855f7 100%);
    --secondary-gradient: linear-gradient(135deg, #1e293b 0%, #334155 100%);

    /* Nuevos gradientes por categoría */
    --dependency-gradient: linear-gradient(135deg, #ef4444 0%, #dc2626 100%);  /* Rojo */
    --currency-gradient: linear-gradient(135deg, #f59e0b 0%, #d97706 100%);    /* Naranja */
    --social-gradient: linear-gradient(135deg, #10b981 0%, #059669 100%);      /* Verde */
    --state-gradient: linear-gradient(135deg, #3b82f6 0%, #2563eb 100%);       /* Azul */

    /* Accents */
    --accent-dependency: #ef4444;
    --accent-currency: #f59e0b;
    --accent-social: #10b981;
    --accent-state: #3b82f6;
}
```

**Tipografía:**
- Headings: `Inter, sans-serif` - Weight 700-900
- Body: `Inter, sans-serif` - Weight 400-500
- Monospace: `'Fira Code', monospace` (para datos)

**Componentes UI:**
- Cards con `border-radius: 12px`
- Sombras sutiles: `box-shadow: 0 4px 20px rgba(0, 0, 0, 0.5)`
- Transiciones suaves: `transition: all 0.3s ease`

### 3.3 Visualizaciones por Pestaña

**1. Overview:**
- Card con SDI v2.0 promedio global
- Mini charts: Tendencia SDI 1996-2023
- Top 5 países más dependientes
- Top 5 países menos dependientes

**2. SDI Map:**
- Mapa Choropleth con SDI v2.0
- Selector de año (1996-2023)
- Escala de colores: Verde (bajo) → Rojo (alto)
- Tooltip: País, SDI v2.0, componentes principales

**3. Dependency Analysis:**
- Gráfico radar: 6 dimensiones del SDI v2.0
- Time series: Evolución SDI por país
- Scatter: FD_adj vs DD_adj
- Ranking table: Todos los países

**4. Currency Hierarchy (NUEVO):**
- Radar chart: 4 componentes CH
- Bar chart: CH_index ranking
- Time series: Evolución CH por país
- Detalle componentes: SDR weight, Swap access, FX reserves, FC debt

**5. Social Reproduction (NUEVO):**
- Radar chart: 5 componentes ESR
- Bar chart: ESR_v2 ranking
- Scatter: Life expectancy vs FLFP
- Time series: Evolución ESR

**6. State Capacity (NUEVO):**
- Radar chart: 6 componentes SMC
- Bar chart: SMC_index ranking
- Heatmap: SMC por país y componente
- Time series: Evolución SMC

**7. Descriptive Statistics:**
- Variable selector (con diccionario visible)
- Correlation matrix (funcional)
- Scatter plots dinámicos
- Summary statistics table

**8. AI Reports:**
- Mantener como está
- Actualizar prompts para incluir SDI v2.0

**9. Methodology (NUEVO):**
- Explicación SDI v2.0
- Ecuaciones (FD_adj, DD_adj, PCA)
- Bibliografía
- Link a documentos técnicos

---

## FASE 4: IMPLEMENTACIÓN PASO A PASO

### PASO 1: Backend - SDIController v2.0
**Pregunta:** ¿Actualizo SDIController para usar SDI_v2.0 en lugar de SDI legacy?

**Tareas:**
- [ ] Cambiar columnas de SDI v1.5 a v2.0
- [ ] Añadir endpoint `/api/SDI/v2/components`
- [ ] Retornar FD_adj, DD_adj, CH, ESR, SMC
- [ ] Testing con Postman/curl

### PASO 2: Backend - DescriptiveController mejoras
**Pregunta:** ¿Añado endpoints para diccionario de variables y correlaciones mejoradas?

**Tareas:**
- [ ] GET /api/Descriptive/dictionary
- [ ] GET /api/Descriptive/correlations (fix actual)
- [ ] Testing

### PASO 3: Backend - CHController (nuevo)
**Pregunta:** ¿Creo CHController con endpoints para Currency Hierarchy?

**Tareas:**
- [ ] GET /api/CH/components?year=2023
- [ ] GET /api/CH/rankings
- [ ] GET /api/CH/timeseries?country=ARG
- [ ] Testing

### PASO 4: Backend - ESRController (nuevo)
**Pregunta:** ¿Creo ESRController con endpoints para Social Reproduction?

**Tareas:**
- [ ] GET /api/ESR/components?year=2023
- [ ] GET /api/ESR/rankings
- [ ] GET /api/ESR/timeseries?country=ARG
- [ ] Testing

### PASO 5: Backend - SMCController (nuevo)
**Pregunta:** ¿Creo SMCController con endpoints para State Capacity?

**Tareas:**
- [ ] GET /api/SMC/components?year=2023
- [ ] GET /api/SMC/rankings
- [ ] GET /api/SMC/timeseries?country=ARG
- [ ] Testing

### PASO 6: Frontend - Actualizar SDI Map a v2.0
**Pregunta:** ¿Actualizo el mapa para usar SDI_v2.0 y cambio paleta de colores?

**Tareas:**
- [ ] Cambiar llamada API a SDI v2.0
- [ ] Actualizar tooltip con componentes v2.0
- [ ] Cambiar escala de colores
- [ ] Testing visual

### PASO 7: Frontend - Pestaña Currency Hierarchy (nueva)
**Pregunta:** ¿Creo la pestaña CH con visualizaciones propuestas?

**Tareas:**
- [ ] HTML estructura pestaña
- [ ] Radar chart 4 componentes
- [ ] Ranking bar chart
- [ ] Time series
- [ ] Aplicar estética naranja (--currency-gradient)

### PASO 8: Frontend - Pestaña Social Reproduction (nueva)
**Pregunta:** ¿Creo la pestaña ESR/SRO con visualizaciones propuestas?

**Tareas:**
- [ ] HTML estructura pestaña
- [ ] Radar chart 5 componentes
- [ ] Ranking bar chart
- [ ] Scatter plots
- [ ] Aplicar estética verde (--social-gradient)

### PASO 9: Frontend - Pestaña State Capacity (nueva)
**Pregunta:** ¿Creo la pestaña SMC con visualizaciones propuestas?

**Tareas:**
- [ ] HTML estructura pestaña
- [ ] Radar chart 6 componentes
- [ ] Ranking bar chart
- [ ] Heatmap
- [ ] Aplicar estética azul (--state-gradient)

### PASO 10: Frontend - Actualizar Descriptive Statistics
**Pregunta:** ¿Añado diccionario de variables visible y arreglo correlaciones?

**Tareas:**
- [ ] Mostrar diccionario de variables
- [ ] Fix correlation functionality
- [ ] Mejorar UI de selección de variables
- [ ] Testing

### PASO 11: Frontend - Pestaña Methodology (nueva)
**Pregunta:** ¿Creo pestaña explicativa con metodología SDI v2.0?

**Tareas:**
- [ ] Explicación textual SDI v2.0
- [ ] Ecuaciones LaTeX/MathJax
- [ ] Diagramas metodológicos
- [ ] Bibliografía

### PASO 12: Revisión Estética Global
**Pregunta:** ¿Reviso y unifico toda la estética del dashboard?

**Tareas:**
- [ ] Verificar paleta de colores consistente
- [ ] Verificar tipografía consistente
- [ ] Verificar spacing y layouts
- [ ] Verificar responsive design
- [ ] Testing en diferentes navegadores

---

## FASE 5: LIMPIEZA Y DOCUMENTACIÓN

### 5.1 Código Backend
- [ ] Eliminar código comentado
- [ ] Añadir XML comments a todos los endpoints
- [ ] Documentar DTOs
- [ ] Actualizar Swagger descriptions

### 5.2 Código Frontend
- [ ] Eliminar funciones no usadas
- [ ] Documentar funciones JavaScript
- [ ] Organizar CSS en secciones
- [ ] Minificar archivos (producción)

### 5.3 Documentación
- [ ] README.md actualizado
- [ ] API_DOCUMENTATION.md completo
- [ ] USER_GUIDE.md para dashboard
- [ ] METHODOLOGY.md técnico

---

## FASE 6: TESTING Y DEPLOY

### 6.1 Testing
- [ ] Test unitarios backend (endpoints)
- [ ] Test integración frontend-backend
- [ ] Test visual (todas las pestañas)
- [ ] Test responsive (mobile, tablet, desktop)
- [ ] Test performance (carga de datos)

### 6.2 Deploy
- [ ] Configurar para producción
- [ ] Optimizar assets (imágenes, CSS, JS)
- [ ] Configurar HTTPS
- [ ] Backup de datos

---

## DECISIONES PENDIENTES

**Antes de empezar, necesito tu aprobación sobre:**

1. **¿La estructura de pestañas propuesta está bien?** (9 pestañas total)
2. **¿La paleta de colores por categoría (rojo, naranja, verde, azul) te gusta?**
3. **¿Empezamos por el backend (SDIController v2.0) como PASO 1?**
4. **¿Los nombres amigables de variables te parecen correctos?**
5. **¿Network y Econometric los dejamos para después? (sin BACI, sin Agents)**

---

## TIMELINE ESTIMADO

| Fase | Duración | Descripción |
|------|----------|-------------|
| **Backend Updates** | 4-6 horas | PASOS 1-5 (Controllers) |
| **Frontend Core** | 6-8 horas | PASOS 6-10 (Pestañas principales) |
| **Frontend Polish** | 2-3 horas | PASOS 11-12 (Methodology + Estética) |
| **Documentation** | 2 horas | Fase 5 |
| **Testing** | 2 horas | Fase 6 |
| **TOTAL** | **16-21 horas** | Plan completo |

---

## PRÓXIMO PASO

**¿Comenzamos con el PASO 1: Actualizar SDIController para usar SDI v2.0?**

Esto implica:
- Cambiar de `SDI` a `SDI_v2.0` en el código
- Añadir columnas: `FD_adj_v2`, `DD_adj_v2`, `CH_index`, `ESR_v2`, `SMC_index`
- Crear endpoint `/api/SDI/v2/components?year=2023`
- Retornar ranking completo con nuevos componentes

**¿Procedo con esto o quieres ajustar algo del plan primero?**
