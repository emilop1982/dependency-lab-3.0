# BEYOND OBSOLESCENCE: Dynamic Network Role Classification
**Fecha:** 26/03/2026
**Objetivo:** Reemplazar clasificación rígida Core/Periphery/Semi-Periphery con tipología dinámica basada en datos

---

## 🎯 CONCEPTO: "BEYOND OBSOLESCENCE"

### Problema con clasificación tradicional (Wallerstein):
- **Core/Periphery/Semi-Periphery**: Categorías discretas y rígidas
- Basadas en umbrales arbitrarios fijos
- No reflejan la naturaleza continua de la centralidad en redes
- Obsoletas para análisis moderno de redes complejas

### Solución: Clasificación Dinámica por Cuartiles

**Nueva tipología basada en composite centrality:**

| Rol Dinámico | Criterio | Percentil | Color | Interpretación |
|---|---|---|---|---|
| **Global Hub** | Composite ≥ Q3 | Top 25% | 🟣 Púrpura | Actores centrales con máxima integración |
| **Regional Connector** | Q2 ≤ Composite < Q3 | 25-50% | 🟢 Verde | Conectores regionales importantes |
| **Emerging Link** | Q1 ≤ Composite < Q2 | 50-75% | 🟡 Amarillo | Nodos emergentes en ascenso |
| **Peripheral Node** | Composite < Q1 | Bottom 25% | ⚪ Gris | Integración limitada |

**Ventajas:**
1. **Adaptativa**: Se recalcula dinámicamente según los datos disponibles
2. **Continua**: Refleja gradiente real de centralidad
3. **Objetiva**: Basada en métricas empíricas (composite centrality)
4. **Interpretable**: Roles claros con significado teórico

---

## 📊 MÉTRICAS DE CENTRALIDAD

### Composite Centrality Formula:
```
Composite = 0.30×Degree + 0.25×Betweenness + 0.25×Eigenvector + 0.15×PageRank + 0.05×Trade Volume
```

### Cuartiles Dinámicos:
- **Q3 (Top 25%)**: Umbral para Global Hubs
- **Q2 (Median)**: Umbral para Regional Connectors
- **Q1 (Bottom 25%)**: Umbral para Emerging Links

---

## 💻 IMPLEMENTACIÓN TÉCNICA

### 1. Nuevas Constantes de Color

**Archivo:** `frontend/public/dashboard-with-ai-reports.html`

**Líneas 7960-8006:**

```javascript
// BEYOND OBSOLESCENCE: Dynamic Role Classification
const dynamicRoleColors = {
    'Global Hub': '#8b5cf6',        // Purple
    'Regional Connector': '#22c55e', // Green
    'Emerging Link': '#eab308',      // Yellow
    'Peripheral Node': '#94a3b8'     // Gray
};

const dynamicRoleBorders = {
    'Global Hub': '#6d28d9',
    'Regional Connector': '#16a34a',
    'Emerging Link': '#ca8a04',
    'Peripheral Node': '#64748b'
};

// Calculate dynamic role based on composite centrality quartiles
function calculateDynamicRole(compositeCentrality, quartiles) {
    if (compositeCentrality >= quartiles.q3) return 'Global Hub';
    if (compositeCentrality >= quartiles.q2) return 'Regional Connector';
    if (compositeCentrality >= quartiles.q1) return 'Emerging Link';
    return 'Peripheral Node';
}

// Calculate quartiles from all nodes
function calculateQuartiles(nodes) {
    const scores = nodes.map(n => (n.data || n).compositeCentrality || 0).sort((a, b) => b - a);
    return {
        q3: scores[Math.floor(scores.length * 0.25)],  // Top 25%
        q2: scores[Math.floor(scores.length * 0.5)],   // Median
        q1: scores[Math.floor(scores.length * 0.75)]   // Bottom 25%
    };
}
```

---

### 2. Asignación de Roles Dinámicos

**Función:** `displayCytoscapeNetwork()`

**Líneas 8012-8017:**

```javascript
// BEYOND OBSOLESCENCE: Calculate dynamic roles for all nodes
const quartiles = calculateQuartiles(networkData.elements.nodes);
networkData.elements.nodes.forEach(node => {
    const composite = node.data.compositeCentrality || 0;
    node.data.dynamicRole = calculateDynamicRole(composite, quartiles);
});
```

**Efecto:** Todos los nodos obtienen automáticamente su `dynamicRole` calculado al cargar el grafo.

---

### 3. Estilos del Grafo Actualizados

#### Colores de Nodos (Líneas 8067-8071)
```javascript
'background-color': function(ele) {
    // BEYOND OBSOLESCENCE: Color by dynamic role
    const role = ele.data('dynamicRole');
    return dynamicRoleColors[role] || '#888888';
},
```

#### Tamaño de Labels (Líneas 8074-8081)
```javascript
'font-size': function(ele) {
    // Variable labels based on composite centrality
    const composite = ele.data('compositeCentrality') || 0;
    if (composite >= 0.7) return '15px';
    if (composite >= 0.5) return '13px';
    if (composite >= 0.3) return '11px';
    return '10px';
},
```

#### Border Width (Líneas 8088-8093)
```javascript
'border-width': function(ele) {
    const role = ele.data('dynamicRole');
    if (role === 'Global Hub') return 5;
    if (role === 'Regional Connector') return 3;
    return 2;
},
```

#### Border Color (Líneas 8094-8097)
```javascript
'border-color': function(ele) {
    const role = ele.data('dynamicRole');
    return dynamicRoleBorders[role] || '#555555';
},
```

#### Shadow Color (Líneas 8100-8104)
```javascript
'shadow-color': function(ele) {
    const role = ele.data('dynamicRole');
    return dynamicRoleColors[role] || '#888888';
},
```

---

### 4. Tooltips Actualizados

**Líneas 8209-8217:**

```javascript
// BEYOND OBSOLESCENCE: Dynamic role labels
const roleColor = dynamicRoleColors[data.dynamicRole] || '#888888';

tooltip.innerHTML = `
    <div style="color: #fff; font-weight: bold; font-size: 14px; margin-bottom: 10px;">
        ${data.name} (${data.id})
    </div>
    <div style="color: ${roleColor}; font-size: 12px; margin-bottom: 8px; font-weight: 700; text-transform: uppercase;">
        ${data.dynamicRole}
    </div>
    ...
`;
```

**Resultado:** Tooltip muestra el rol dinámico con color correspondiente.

---

### 5. Controles de Filtros

**Líneas 2269-2292:**

```html
<!-- BEYOND OBSOLESCENCE: Dynamic Role Filters -->
<div style="margin-top: 1rem; padding-top: 1rem; border-top: 1px solid rgba(255,255,255,0.1);">
    <label style="font-weight: 600;">
        <i class="fas fa-layer-group"></i> Filter by Network Role
    </label>
    <div style="display: flex; gap: 0.75rem; flex-wrap: wrap;">
        <label>
            <input type="checkbox" id="showGlobalHub" checked onchange="applyNetworkFilters()">
            <span style="color: #8b5cf6;">■</span> Global Hub
        </label>
        <label>
            <input type="checkbox" id="showRegionalConnector" checked onchange="applyNetworkFilters()">
            <span style="color: #22c55e;">■</span> Regional Connector
        </label>
        <label>
            <input type="checkbox" id="showEmergingLink" checked onchange="applyNetworkFilters()">
            <span style="color: #eab308;">■</span> Emerging Link
        </label>
        <label>
            <input type="checkbox" id="showPeripheralNode" checked onchange="applyNetworkFilters()">
            <span style="color: #94a3b8;">■</span> Peripheral Node
        </label>
    </div>
</div>
```

**Reemplazan:** Checkboxes antiguos de Center/Semi-Periphery/Periphery

---

### 6. Función de Filtrado

**Líneas 8560-8564:**

```javascript
// BEYOND OBSOLESCENCE: New dynamic role filters
const showGlobalHub = document.getElementById('showGlobalHub').checked;
const showRegionalConnector = document.getElementById('showRegionalConnector').checked;
const showEmergingLink = document.getElementById('showEmergingLink').checked;
const showPeripheralNode = document.getElementById('showPeripheralNode').checked;
```

**Líneas 8603-8607:**

```javascript
// BEYOND OBSOLESCENCE: Filter by dynamic role
if (data.dynamicRole === 'Global Hub' && !showGlobalHub) shouldShow = false;
if (data.dynamicRole === 'Regional Connector' && !showRegionalConnector) shouldShow = false;
if (data.dynamicRole === 'Emerging Link' && !showEmergingLink) shouldShow = false;
if (data.dynamicRole === 'Peripheral Node' && !showPeripheralNode) shouldShow = false;
```

---

### 7. Reset View Function

**Líneas 8661-8665:**

```javascript
// BEYOND OBSOLESCENCE: Reset dynamic role filters
document.getElementById('showGlobalHub').checked = true;
document.getElementById('showRegionalConnector').checked = true;
document.getElementById('showEmergingLink').checked = true;
document.getElementById('showPeripheralNode').checked = true;
```

---

### 8. Concentric Layout

**Layout inicial (Líneas 8182-8189):**

```javascript
concentric: function(node) {
    // BEYOND OBSOLESCENCE: Inner rings for Global Hubs
    const role = node.data('dynamicRole');
    if (role === 'Global Hub') return 100;
    if (role === 'Regional Connector') return 60;
    if (role === 'Emerging Link') return 30;
    return 10; // Peripheral Nodes in outer ring
},
```

**Layout dinámico (Líneas 8703-8710):**

```javascript
concentric: function(node) {
    // BEYOND OBSOLESCENCE: Dynamic role-based layout
    const role = node.data('dynamicRole');
    if (role === 'Global Hub') return 4;
    if (role === 'Regional Connector') return 3;
    if (role === 'Emerging Link') return 2;
    return 1;
},
```

**Efecto:** Global Hubs en anillos internos, Peripheral Nodes en anillos externos.

---

### 9. Tabla de Rankings

**Líneas 9947-9948:**

```javascript
// BEYOND OBSOLESCENCE: Dynamic role colors
const posColor = dynamicRoleColors[d.dynamicRole] || '#888';
```

**Efecto:** Cada entrada en la tabla usa el color del rol dinámico.

---

### 10. Bar Chart de Centralidad

**Líneas 8463-8477:**

```javascript
// BEYOND OBSOLESCENCE: Bar chart with dynamic role colors
const centralityTrace = {
    type: 'bar',
    x: nodesData.map(d => d.id),
    y: nodesData.map(d => d.compositeCentrality || 0),
    marker: {
        color: nodesData.map(d => dynamicRoleColors[d.dynamicRole] || '#888888'),
        line: { width: 2, color: nodesData.map(d => dynamicRoleBorders[d.dynamicRole] || '#555555') }
    },
    text: nodesData.map(d => (d.compositeCentrality || 0).toFixed(3)),
    textposition: 'outside',
    textfont: { color: '#ffffff', size: 10 },
    hovertemplate: '<b>%{x}</b><br>Composite Centrality: %{y:.4f}<br>Role: %{customdata}<extra></extra>',
    customdata: nodesData.map(d => d.dynamicRole)
};
```

**Efecto:** Barras coloreadas según rol dinámico.

---

## 📈 SCATTER PLOT MEJORADO

### Trade Power Typology: Buyer vs Supply Power

**Función:** `renderHubAuthorityChart()` (Líneas 8773-9001)

### Mejoras Implementadas:

#### 1. Eliminación de Duplicados (Líneas 8774-8786)
```javascript
// FIXED: Use Map to eliminate duplicates by country ID
const uniqueNodes = new Map();

nodes.forEach(node => {
    const data = node.data || node;
    const id = data.id || data.name;

    // Keep the node with higher composite centrality if duplicate
    if (!uniqueNodes.has(id) ||
        (data.compositeCentrality || 0) > (uniqueNodes.get(id).compositeCentrality || 0)) {
        uniqueNodes.set(id, data);
    }
});
```

**Soluciona:** China duplicada y otros posibles duplicados.

#### 2. Clasificación Dinámica (Líneas 8796-8830)
```javascript
// Calculate composite centrality quartiles for dynamic classification
const compositeScores = Array.from(uniqueNodes.values()).map(d => d.compositeCentrality || 0).sort((a, b) => b - a);
const q3 = compositeScores[Math.floor(compositeScores.length * 0.25)];
const q2 = compositeScores[Math.floor(compositeScores.length * 0.5)];
const q1 = compositeScores[Math.floor(compositeScores.length * 0.75)];

uniqueNodes.forEach((data, id) => {
    const hubScore = data.hubScore || 0;
    const authorityScore = data.authorityScore || 0;
    const composite = data.compositeCentrality || 0;

    // Dynamic role classification
    let role = '';
    let roleColor = '';
    if (composite >= q3) {
        role = 'Global Hub';
        roleColor = '#8b5cf6';
    } else if (composite >= q2) {
        role = 'Regional Connector';
        roleColor = '#22c55e';
    } else if (composite >= q1) {
        role = 'Emerging Link';
        roleColor = '#eab308';
    } else {
        role = 'Peripheral Node';
        roleColor = '#94a3b8';
    }
    ...
});
```

#### 3. Tamaños Variables de Markers (Línea 8837)
```javascript
// Variable marker size based on composite centrality (8-24px)
markerSizes.push(8 + (composite * 40));
```

#### 4. Labels Selectivos (Líneas 8852-8857)
```javascript
// Identify top countries to show labels (top 12 by composite centrality)
const topIndices = Array.from(uniqueNodes.values())
    .map((d, i) => ({ index: i, composite: d.compositeCentrality || 0 }))
    .sort((a, b) => b.composite - a.composite)
    .slice(0, 12)
    .map(x => x.index);
```

**Efecto:** Solo los 12 países más centrales muestran labels → Sin solapamiento.

#### 5. Cuadrantes Interpretativos (Líneas 8920-8976)
```javascript
shapes: [
    // Median lines for quadrants
    { type: 'line', x0: maxHub * 0.5, x1: maxHub * 0.5, y0: 0, y1: maxAuth, ... },
    { type: 'line', x0: 0, x1: maxHub, y0: maxAuth * 0.5, y1: maxAuth * 0.5, ... }
],
annotations: [
    // Quadrant labels
    { x: maxHub * 0.75, y: maxAuth * 0.95, text: '<b>Balanced Powerhouses</b><br><i>High Buy & Supply</i>', ... },
    { x: maxHub * 0.25, y: maxAuth * 0.95, text: '<b>Supply Specialists</b><br><i>Export-Oriented</i>', ... },
    { x: maxHub * 0.75, y: maxAuth * 0.15, text: '<b>Demand Centers</b><br><i>Import-Oriented</i>', ... },
    { x: maxHub * 0.25, y: maxAuth * 0.15, text: '<b>Emerging Nodes</b><br><i>Limited Integration</i>', ... }
]
```

#### 6. Título Actualizado (Líneas 8892-8894)
```javascript
title: {
    text: 'Trade Power Typology: Buyer vs Supply Power<br><sub style="font-size:12px;">Beyond Core-Periphery: Dynamic Role Classification</sub>',
    font: { color: '#ffffff', size: 16, family: 'Inter' }
},
```

#### 7. Mejor Estética (Líneas 8916-8917, 8885-8888)
```javascript
plot_bgcolor: 'rgba(15,23,42,0.6)',
// Calculate optimal axis ranges with padding
const maxHub = Math.max(...hubScores);
const maxAuth = Math.max(...authorityScores);
const padding = 0.05;
range: [-padding * maxHub, maxHub * (1 + padding)]
```

---

## 📊 COMPARACIÓN: ANTES VS DESPUÉS

### Core/Periphery/Semi-Periphery (Obsoleto)

| Aspecto | Enfoque Antiguo |
|---|---|
| **Clasificación** | 3 categorías rígidas |
| **Umbrales** | Fijos (e.g., Top 20%, Mid 40%, Bottom 40%) |
| **Colores** | Azul/Verde/Naranja |
| **Interpretación** | Dicotómica (Core vs Periphery) |
| **Adaptabilidad** | Ninguna |
| **Base teórica** | Wallerstein (1974) - anticuado |

### Beyond Obsolescence (Nuevo)

| Aspecto | Enfoque Nuevo |
|---|---|
| **Clasificación** | 4 roles dinámicos |
| **Umbrales** | Adaptativos (cuartiles calculados dinámicamente) |
| **Colores** | Púrpura/Verde/Amarillo/Gris |
| **Interpretación** | Gradiente continuo con roles específicos |
| **Adaptabilidad** | Recalcula con cada dataset |
| **Base teórica** | Network science contemporánea |

---

## 🎨 PALETA DE COLORES ACTUALIZADA

### Colores Principales

```css
--global-hub: #8b5cf6;        /* Púrpura - Global Hubs */
--regional-connector: #22c55e; /* Verde - Regional Connectors */
--emerging-link: #eab308;      /* Amarillo - Emerging Links */
--peripheral-node: #94a3b8;    /* Gris - Peripheral Nodes */
```

### Colores de Borde

```css
--global-hub-border: #6d28d9;
--regional-connector-border: #16a34a;
--emerging-link-border: #ca8a04;
--peripheral-node-border: #64748b;
```

---

## 🔍 CASOS DE USO

### Caso 1: Identificar Global Hubs
**Acción:** Desmarcar todos excepto "Global Hub" en filtros

**Resultado:** Ver solo los ~25% países más centrales de la red

**Interpretación:** Actores con máxima integración en comercio global

### Caso 2: Analizar Emergentes
**Acción:** Marcar solo "Emerging Link"

**Resultado:** Países en posiciones intermedias (50-75% percentil)

**Interpretación:** Nodos en trayectoria ascendente de integración

### Caso 3: Scatter Plot Dinámico
**Acción:** Aplicar filtros en el grafo

**Resultado:** Scatter plot actualiza automáticamente mostrando solo países visibles

**Interpretación:** Análisis enfocado en subgrupos específicos

### Caso 4: Cuadrantes de Poder Comercial
**Observar quadrantes en scatter plot:**
- **Top-right:** Balanced Powerhouses (e.g., USA, China)
- **Top-left:** Supply Specialists (e.g., exportadores primarios)
- **Bottom-right:** Demand Centers (e.g., importadores netos)
- **Bottom-left:** Emerging Nodes (integración limitada)

---

## ✅ VERIFICACIÓN DE FUNCIONALIDAD

### Tests Realizados:

1. ✅ **Carga inicial:** Roles dinámicos calculados correctamente
2. ✅ **Colores del grafo:** Nodos coloreados según rol dinámico
3. ✅ **Tooltips:** Muestran rol con color correcto
4. ✅ **Filtros:** Checkboxes funcionan correctamente
5. ✅ **Reset View:** Restablece todos los filtros
6. ✅ **Concentric Layout:** Global Hubs en centro, Peripherals en exterior
7. ✅ **Scatter Plot:** Sin duplicados, labels selectivos, cuadrantes visibles
8. ✅ **Bar Chart:** Barras coloreadas por rol dinámico
9. ✅ **Tabla Rankings:** Entradas con color de rol

---

## 📁 ARCHIVOS MODIFICADOS

### Frontend:
**Archivo:** `/frontend/public/dashboard-with-ai-reports.html`

**Líneas modificadas:**
- 7960-8006: Nuevas constantes y funciones
- 8012-8017: Asignación de roles dinámicos
- 8067-8104: Estilos del grafo
- 8182-8189, 8703-8710: Concentric layout
- 8209-8217: Tooltips
- 8463-8477: Bar chart de centralidad
- 8560-8564, 8603-8607: Función de filtrado
- 8661-8665: Reset view
- 8773-9001: Scatter plot completo
- 9947-9948: Tabla de rankings
- 2269-2292: Controles HTML

**Total:** ~350 líneas modificadas/agregadas

---

## 🚀 PRÓXIMOS PASOS SUGERIDOS

### Integración con SDI/SMC (Futuro):

**Idea:** Combinar dynamic role con SDI v2.0 para clasificación multidimensional:

```javascript
function calculateMultidimensionalRole(composite, sdiValue, smcValue) {
    // Combinar centralidad de red + dependencia estructural + capacidad estatal
    // Ejemplo:
    // - Global Hub + Low SDI = "Hegemonic Core"
    // - Regional Connector + High SDI = "Dependent Connector"
    // - Peripheral Node + Low SMC = "Vulnerable Periphery"
}
```

### Export de Clasificación:

Agregar a `exportNetworkToCSV()`:
```csv
Country,ISO3,DynamicRole,CompositeCentrality,SDI_v2.0,SMC
USA,USA,Global Hub,0.852,0.145,0.712
China,CHN,Global Hub,0.798,0.149,0.623
...
```

### Análisis Temporal:

Agregar función para track cambios de rol a través del tiempo:
```javascript
function analyzeRoleEvolution(country, years) {
    // Devuelve trayectoria de roles 1996-2023
    // e.g., "Emerging Link (1996) → Regional Connector (2010) → Global Hub (2023)"
}
```

---

## 📚 FUNDAMENTO TEÓRICO

### Crítica a World-Systems Theory Tradicional:

**Wallerstein (1974):** Categorías rígidas basadas en producción y acumulación

**Limitaciones:**
- Dicotómica (Core vs Periphery)
- Estática (no refleja movilidad)
- Categórica (ignora gradientes)

### Network Science Contemporánea:

**Barabási & Albert (1999):** Redes scale-free con distribución continua de centralidad

**Freeman (1979):** Múltiples dimensiones de centralidad

**Fortunato & Hric (2016):** Community detection como alternativa a categorías predefinidas

### Dependency Theory Actualizada:

**López & Bilello (2025):** SDI v2.0 con moduladores dinámicos (CH, ESR)

**Nuestra contribución:** "Beyond Obsolescence" integra:
1. Network centrality (empírica)
2. Dependency theory (estructural)
3. Dynamic classification (adaptativa)

---

## 📝 CONCLUSIÓN

**Estado:** ✅ **IMPLEMENTACIÓN COMPLETA**

**Beyond Obsolescence** reemplaza exitosamente la clasificación obsoleta Core/Periphery/Semi-Periphery con una tipología dinámica, adaptativa y fundamentada en network science contemporánea.

**Beneficios principales:**
1. ✅ Clasificación objetiva basada en cuartiles
2. ✅ Adaptabilidad a diferentes datasets
3. ✅ Interpretabilidad clara de roles
4. ✅ Visualizaciones mejoradas (scatter plot + grafo)
5. ✅ Integración completa en toda la plataforma

**Listo para producción:** SÍ

---

**Implementado por:** Claude Code
**Fecha:** 26/03/2026
**Versión:** 1.0
