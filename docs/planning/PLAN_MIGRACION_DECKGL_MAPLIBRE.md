# PLAN DE MIGRACIÓN: deck.gl + MapLibre GL JS
## Dependency Lab 3.0 - Sistema de Visualización Modernizado

**Fecha:** 2026-03-24
**Inspiración:** World Monitor (worldmonitor.xyz)
**Objetivo:** Migrar de Plotly a deck.gl + MapLibre GL JS para visualizaciones de clase mundial

---

## 🎯 MOTIVACIÓN

### Problemas del Sistema Actual (Plotly)
- ❌ Mapas pequeños, no ocupan todo el ancho
- ❌ No hay globo 3D interactivo
- ❌ Performance limitada con muchos marcadores
- ❌ Diseño no profesional
- ❌ No hay progressive disclosure
- ❌ Falta opacidad adaptativa en marcadores

### Ventajas del Nuevo Sistema (deck.gl + MapLibre)
- ✅ **Globo 3D** con rotación y pitch (como World Monitor)
- ✅ **WebGL acelerado** - 60fps con miles de marcadores
- ✅ **Progressive disclosure** - capas aparecen con zoom
- ✅ **Opacidad adaptativa** - 0.2 en vista mundial, 1.0 close-up
- ✅ **Mapas full-width** - diseño profesional
- ✅ **Open source** - 0 costo de licencia
- ✅ **Tiles gratuitos** - CARTO Dark Matter style
- ✅ **Clustering** con Supercluster en zoom bajo

---

## 📚 STACK TECNOLÓGICO

### Librerías Core
```json
{
  "deck.gl": "^8.9.0",           // Capas de datos WebGL
  "maplibre-gl": "^3.6.0",       // Motor del mapa base
  "supercluster": "^8.0.0"       // Clustering de marcadores
}
```

### Tiles Gratuitos (Elegir 1)

#### **OPCIÓN RECOMENDADA: CARTO Dark Matter** ⭐
```javascript
const TILE_URL = 'https://{s}.basemaps.cartocdn.com/dark_all/{z}/{x}/{y}.png';
// Pros: Más parecido a World Monitor, gratis sin límites
```

#### Opción 2: MapTiler Basic Dark
```javascript
const TILE_URL = 'https://api.maptiler.com/maps/basic-dark/{z}/{x}/{y}.png?key=YOUR_KEY';
// Pros: 50,000 requests/mes gratis
// Cons: Requiere API key
```

#### Opción 3: Stadia Maps Alidade
```javascript
const TILE_URL = 'https://tiles.stadiamaps.com/tiles/alidade_smooth_dark/{z}/{x}/{y}.png';
// Pros: 200,000 tiles/día gratis
// Cons: Requiere registro
```

---

## 🗺️ TIPOS DE CAPAS DECK.GL

### Para Dependency Lab (SDI, CH, ESR, SMC)

#### 1. **ScatterplotLayer** - Puntos de países
```javascript
new ScatterplotLayer({
  id: 'countries-layer',
  data: countriesData,
  getPosition: d => [d.longitude, d.latitude],
  getRadius: d => Math.sqrt(d.SMC_index) * 100000,
  getFillColor: d => colorScale(d.SDI_v2_0),
  opacity: adaptiveOpacity(zoomLevel), // 0.2 global, 1.0 zoomed
  pickable: true,
  onHover: showTooltip
})
```

#### 2. **ColumnLayer** - Barras 3D por valor
```javascript
new ColumnLayer({
  id: 'smc-columns',
  data: countriesData,
  getPosition: d => [d.longitude, d.latitude],
  getElevation: d => d.SMC_index * 1000000,
  getFillColor: d => [59, 130, 246], // Azul SMC
  radius: 50000,
  extruded: true,
  pickable: true
})
```

#### 3. **ArcLayer** - Flujos comerciales (CD)
```javascript
new ArcLayer({
  id: 'trade-flows',
  data: tradeData,
  getSourcePosition: d => [d.origin_lon, d.origin_lat],
  getTargetPosition: d => [d.dest_lon, d.dest_lat],
  getWidth: d => d.trade_volume / 1000000,
  getSourceColor: [16, 185, 129], // Verde
  getTargetColor: [239, 68, 68],  // Rojo
  pickable: true
})
```

#### 4. **HexagonLayer** - Density heatmap
```javascript
new HexagonLayer({
  id: 'dependency-density',
  data: countriesData,
  getPosition: d => [d.longitude, d.latitude],
  getElevation: d => d.SDI_v2_0 * 10000,
  elevationScale: 100,
  colorRange: [
    [16, 185, 129],   // Bajo
    [245, 158, 11],   // Medio
    [239, 68, 68]     // Alto
  ],
  extruded: true
})
```

#### 5. **GeoJsonLayer** - Coropletas por país
```javascript
new GeoJsonLayer({
  id: 'countries-choropleth',
  data: 'https://raw.githubusercontent.com/datasets/geo-countries/master/data/countries.geojson',
  getFillColor: d => getChoroplethColor(d.properties.ISO_A3, sdiData),
  getLineColor: [255, 255, 255, 50],
  lineWidthMinPixels: 1,
  pickable: true,
  filled: true,
  stroked: true
})
```

---

## 🎨 DISEÑO FULL-WIDTH

### Layout Actual (Problemático)
```html
<div class="chart-container" style="margin: 2rem;">
  <div id="sdiChoropleth" style="min-height: 500px;"></div>
</div>
```
- ❌ Márgenes grandes (2rem)
- ❌ Altura fija pequeña (500px)
- ❌ No ocupa ancho completo

### Layout Nuevo (Full-Width)
```html
<div class="map-container-fullwidth">
  <div id="sdiGlobeMap" style="width: 100vw; height: 80vh; margin-left: calc(-1 * var(--sidebar-width));"></div>

  <div class="map-controls">
    <button onclick="toggleGlobeMode()">🌍 Globo / 🗺️ Plano</button>
    <button onclick="resetCamera()">📍 Reset Vista</button>
  </div>

  <div class="map-legend">
    <!-- Color scale + stats -->
  </div>
</div>
```

**CSS Requerido:**
```css
.map-container-fullwidth {
  position: relative;
  width: 100vw;
  margin-left: calc(-50vw + 50%);
  background: #0f172a;
}

.map-controls {
  position: absolute;
  top: 20px;
  right: 20px;
  z-index: 1000;
  display: flex;
  gap: 10px;
}

.map-legend {
  position: absolute;
  bottom: 40px;
  left: 20px;
  background: rgba(15, 23, 42, 0.9);
  padding: 1rem;
  border-radius: 8px;
  backdrop-filter: blur(10px);
}
```

---

## 🔍 TEXTOS EXPLICATIVOS INTERACTIVOS

### Componente de Explicación (Side Panel)

Cuando el usuario hace clic en un componente/subcomponente, aparece un panel lateral con:

```html
<div id="explanationPanel" class="explanation-panel hidden">
  <button onclick="closeExplanation()" class="close-btn">×</button>

  <h3 id="expTitle">Financial Dependency (FD)</h3>

  <div class="explanation-content">
    <div class="explanation-section">
      <h4>📖 Definition</h4>
      <p id="expDefinition">
        Financial Dependency measures a country's reliance on external capital flows
        and vulnerability to exchange rate volatility...
      </p>
    </div>

    <div class="explanation-section">
      <h4>📊 Components</h4>
      <ul id="expComponents">
        <li><strong>FD_comp1:</strong> Capital Liabilities Structure</li>
        <li><strong>FD_comp2:</strong> Exchange Rate Volatility</li>
        <li><strong>FD_comp3:</strong> Capital Import Dependency</li>
      </ul>
    </div>

    <div class="explanation-section">
      <h4>🔢 Calculation Method</h4>
      <p id="expMethod">
        FD = PCA([FD_comp1_norm, FD_comp2_norm, FD_comp3_norm])
      </p>
    </div>

    <div class="explanation-section">
      <h4>📚 Literature</h4>
      <ul id="expLiterature">
        <li>López-Noguera (2025) - SDI v2.0 Methodology</li>
        <li>Kaltenbrunner & Painceira (2018) - Subordinated Financialization</li>
      </ul>
    </div>

    <div class="explanation-section">
      <h4>🌍 Global Context (2023)</h4>
      <div class="stats-grid">
        <div class="stat-item">
          <span class="stat-label">Mean:</span>
          <span class="stat-value" id="expMean">0.542</span>
        </div>
        <div class="stat-item">
          <span class="stat-label">Range:</span>
          <span class="stat-value" id="expRange">0.123 - 0.891</span>
        </div>
      </div>
    </div>
  </div>
</div>
```

**CSS:**
```css
.explanation-panel {
  position: fixed;
  right: 0;
  top: 0;
  width: 400px;
  height: 100vh;
  background: linear-gradient(135deg, #1e293b 0%, #0f172a 100%);
  border-left: 2px solid #3b82f6;
  z-index: 2000;
  overflow-y: auto;
  padding: 2rem;
  transform: translateX(100%);
  transition: transform 0.3s ease;
  box-shadow: -5px 0 20px rgba(0,0,0,0.5);
}

.explanation-panel:not(.hidden) {
  transform: translateX(0);
}

.explanation-section {
  margin-bottom: 2rem;
  padding-bottom: 1.5rem;
  border-bottom: 1px solid rgba(59, 130, 246, 0.2);
}

.explanation-section:last-child {
  border-bottom: none;
}

.stats-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 1rem;
  margin-top: 1rem;
}

.stat-item {
  background: rgba(59, 130, 246, 0.1);
  padding: 0.75rem;
  border-radius: 8px;
  text-align: center;
}

.stat-label {
  display: block;
  font-size: 0.85rem;
  color: #94a3b8;
  margin-bottom: 0.25rem;
}

.stat-value {
  display: block;
  font-size: 1.25rem;
  font-weight: 700;
  color: #3b82f6;
}
```

---

## 📝 TEXTOS EXPLICATIVOS - DATABASE

### Estructura JSON para Explicaciones

```javascript
const COMPONENT_EXPLANATIONS = {
  "CD": {
    title: "Commercial Dependency (CD)",
    definition: "Measures a country's dependence on international trade in primary commodities and low value-added goods, reflecting insertion in global value chains as supplier of raw materials rather than finished products.",
    components: [
      {
        key: "CD_Share_Primary_norm",
        name: "Primary Exports Share",
        description: "Percentage of exports composed of primary commodities (minerals, agriculture, energy). Higher values indicate commodity-dependent export structure."
      },
      {
        key: "CD_Share_High_norm",
        name: "High-Tech Exports Share",
        description: "Percentage of exports in high-technology sectors (inverted in calculation). Lower values indicate technological dependency."
      },
      {
        key: "CD_VAX_IN_norm",
        name: "Foreign Value Added in Exports",
        description: "Share of foreign inputs in domestic exports. Measures backward GVC integration and reliance on imported intermediates."
      },
      {
        key: "CD_DFD_FVA_norm",
        name: "Foreign VA in Domestic Final Demand",
        description: "Foreign value added embodied in domestic consumption. Indicates import dependency for final goods."
      }
    ],
    method: "CD = PCA([Share_Primary_norm, Share_High_norm(inverted), VAX_IN_norm, DFD_FVA_norm])",
    literature: [
      "López-Noguera (2025) - Synthetic Dependency Index v2.0",
      "Marini (1973) - Dialectics of Dependency",
      "UNCTAD (2013) - Global Value Chains"
    ],
    interpretation: {
      low: "< 0.3: Diversified export structure, high value-added production",
      medium: "0.3-0.6: Moderate commodity dependency",
      high: "> 0.6: Primary commodity exporter, low industrialization"
    }
  },

  "FD": {
    title: "Financial Dependency (FD)",
    definition: "Measures structural vulnerability arising from external capital flows, foreign currency exposure, and exchange rate volatility. Reflects subordinated position in global financial hierarchy.",
    components: [
      {
        key: "FD_comp1",
        name: "Capital Liabilities Structure",
        description: "Composition of external liabilities (FDI, portfolio, debt). Volatile capital (portfolio equity) increases dependency."
      },
      {
        key: "FD_comp2",
        name: "Exchange Rate Volatility",
        description: "Coefficient of variation of nominal exchange rate. Higher volatility indicates currency fragility and external shocks."
      },
      {
        key: "FD_comp3",
        name: "Capital Import Dependency",
        description: "Reliance on foreign capital inflows to finance domestic investment. Measures financial account vulnerability."
      },
      {
        key: "FD_FDI_ratio_norm",
        name: "FDI Concentration",
        description: "FDI liabilities as share of total external liabilities. High concentration reduces diversification."
      },
      {
        key: "FD_Portfolio_ratio_norm",
        name: "Portfolio Equity Exposure",
        description: "Most volatile form of capital. High exposure creates sudden-stop vulnerability."
      },
      {
        key: "FD_Debt_ratio_norm",
        name: "External Debt Ratio",
        description: "Debt liabilities as share of total. High debt creates repayment pressures and currency risk."
      },
      {
        key: "FD_Capital_Imports_norm",
        name: "Capital Import Dependency",
        description: "Foreign savings as % of domestic investment. Measures external financing reliance."
      }
    ],
    method: "FD = PCA([FD_comp1_norm, FD_comp2_norm, FD_comp3_norm])\nFD_adj_v2 = FD × (1 - CH_index)  [modulated by Currency Hierarchy]",
    literature: [
      "López-Noguera (2025) - Currency Hierarchy and Financial Dependency",
      "Kaltenbrunner & Painceira (2018) - Subordinated Financialization",
      "Bonizzi et al. (2020) - Financialization in Developing Economies",
      "Rey (2015) - Dilemma not Trilemma: Global Financial Cycle"
    ],
    interpretation: {
      low: "< 0.3: Financial autonomy, low currency vulnerability",
      medium: "0.3-0.6: Moderate external financing dependence",
      high: "> 0.6: High capital flow volatility, currency fragility"
    }
  },

  "PD": {
    title: "Productive Dependency (PD)",
    definition: "Measures dependency arising from low labor productivity, capital intensity, and wage share. Reflects position in international division of labor and domestic production capacity.",
    components: [
      {
        key: "PD_PROD_norm",
        name: "Labor Productivity",
        description: "Output per worker relative to global average. Low productivity indicates technological gap and low value-added production."
      },
      {
        key: "PD_WS_norm",
        name: "Wage Share of GDP",
        description: "Labor compensation as % of GDP. Low wage share indicates surplus extraction and limited domestic demand."
      },
      {
        key: "PD_GFK_norm",
        name: "Gross Fixed Capital Formation",
        description: "Investment rate as % of GDP. Low investment constrains productive capacity expansion."
      },
      {
        key: "PD_GFK_ratio_norm",
        name: "Capital Formation Ratio",
        description: "Domestic capital formation relative to GDP. Measures investment effort and future productive capacity."
      }
    ],
    method: "PD = PCA([PROD_norm(inverted), WS_norm, GFK_norm, GFK_ratio_norm])",
    literature: [
      "Marini (1973) - Superexploitation and Capital Accumulation",
      "Amin (1976) - Unequal Development",
      "Osorio (2009) - Productive Patterns and Dependency"
    ],
    interpretation: {
      low: "< 0.3: High productivity, capital-intensive production",
      medium: "0.3-0.6: Moderate productivity gaps",
      high: "> 0.6: Low productivity, labor-intensive, low wages"
    }
  },

  "TD": {
    title: "Technological Dependency (TD)",
    definition: "Measures reliance on foreign technology, backward GVC participation, and technological sectoral bias towards low-tech activities. Reflects position in global innovation hierarchy.",
    components: [
      {
        key: "TD_tech_sectoral_bias_norm",
        name: "Technological Sectoral Bias",
        description: "Concentration in low and medium-low technology sectors. Higher values indicate specialization in low-tech production."
      },
      {
        key: "TD_GVC_Backward_Index_norm",
        name: "GVC Backward Participation",
        description: "Foreign value added in exports. Measures dependency on imported technology and intermediates for export production."
      },
      {
        key: "TD_DFD_FVA_norm",
        name: "Foreign Tech in Domestic Demand",
        description: "Foreign technology embodied in domestic final consumption. Indicates import dependency for technology goods."
      },
      {
        key: "TD_VAX_IN_norm",
        name: "Foreign VA in Exports",
        description: "Reliance on foreign technology inputs for export competitiveness."
      }
    ],
    method: "TD = PCA([tech_sectoral_bias_norm, GVC_Backward_Index_norm, DFD_FVA_norm, VAX_IN_norm])",
    literature: [
      "Furtado (1961) - Technological Underdevelopment",
      "Perez & Soete (1988) - Technological Paradigms and Catching Up",
      "UNCTAD (2020) - Technology and Innovation Report"
    ],
    interpretation: {
      low: "< 0.3: Technological autonomy, high-tech specialization",
      medium: "0.3-0.6: Moderate technology gaps",
      high: "> 0.6: Technological dependency, low innovation capacity"
    }
  },

  "ND": {
    title: "Network Dependency (ND)",
    definition: "Measures asymmetric insertion in global trade networks, reflecting structural power imbalances and vulnerability to network disruptions.",
    components: [
      {
        key: "ND_network_asymmetry_norm",
        name: "Network Asymmetry",
        description: "Imbalance between in-degree and out-degree centrality. High asymmetry indicates peripheral position with limited bargaining power."
      },
      {
        key: "ND_betweenness_norm",
        name: "Betweenness Centrality",
        description: "Frequency as intermediary in trade paths. Low betweenness indicates bypass position without brokerage power."
      },
      {
        key: "ND_degree_out",
        name: "Out-Degree Centrality",
        description: "Number of export partners. Low out-degree indicates export concentration."
      },
      {
        key: "ND_degree_in",
        name: "In-Degree Centrality",
        description: "Number of import sources. Low in-degree indicates import concentration."
      },
      {
        key: "ND_weighted_out",
        name: "Weighted Out-Strength",
        description: "Total export volume. Captures trade size beyond number of partners."
      },
      {
        key: "ND_weighted_in",
        name: "Weighted In-Strength",
        description: "Total import volume."
      },
      {
        key: "ND_Degree_Asymmetry",
        name: "Degree Asymmetry",
        description: "Difference between import and export partner concentration."
      }
    ],
    method: "ND = PCA([network_asymmetry_norm, betweenness_norm(inverted), Degree_Asymmetry])",
    literature: [
      "Snyder & Kick (1979) - Structural Position in World System",
      "Mahutga (2006) - The Persistence of Structural Inequality",
      "De Benedictis & Tajoli (2011) - The World Trade Network"
    ],
    interpretation: {
      low: "< 0.3: Central network position, diversified partners",
      medium: "0.3-0.6: Semi-peripheral position",
      high: "> 0.6: Peripheral position, concentrated partners"
    }
  },

  "DD": {
    title: "Distributive Dependency (DD)",
    definition: "Measures dependency arising from unequal appropriation of surplus value, wage suppression, and value transfer through unequal exchange. Reflects distributive consequences of global insertion.",
    components: [
      {
        key: "DD_surplus_extraction_norm",
        name: "Surplus Extraction",
        description: "Rate of value extraction through wage compression and unequal exchange. Higher values indicate greater exploitation."
      },
      {
        key: "DD_WS_norm_DD",
        name: "Wage Share (DD adjusted)",
        description: "Labor compensation as % of GDP, adjusted for distributive dependency. Low wage share indicates surplus drain."
      },
      {
        key: "DD_FFD_DVA_norm",
        name: "Foreign Final Demand for Domestic VA",
        description: "Domestic value added captured by foreign final consumption. Measures value transfer through trade."
      },
      {
        key: "DD_FFD_DVA_ratio_norm",
        name: "FFD/DVA Ratio",
        description: "Ratio of value added going to foreign vs domestic final demand. High ratio indicates external orientation of production."
      }
    ],
    method: "DD = PCA([surplus_extraction_norm, WS_norm_DD, FFD_DVA_norm, FFD_DVA_ratio_norm])\nDD_adj_v2 = DD × (1 - ESR_v2)  [modulated by Social Reproduction capacity]",
    literature: [
      "Marini (1973) - Dialectics of Dependency - Superexploitation",
      "Amin (1976) - Unequal Exchange and Value Transfer",
      "Ricci (2019) - Unequal Exchange in the Age of Globalization",
      "Clelland (2014) - Ecological Unequal Exchange"
    ],
    interpretation: {
      low: "< 0.3: Egalitarian distribution, low surplus extraction",
      medium: "0.3-0.6: Moderate distributional dependency",
      high: "> 0.6: High surplus extraction, wage suppression, value drain"
    }
  }
};
```

---

## 🚀 PLAN DE IMPLEMENTACIÓN

### Fase 1: Setup Infraestructura (1-2 horas)
1. Instalar dependencias deck.gl + MapLibre
2. Configurar CARTO Dark Matter tiles
3. Crear componente base de mapa
4. Implementar toggle Globo 3D / Plano

### Fase 2: Migrar Visualizaciones Existentes (3-4 horas)
1. SDI Components choropleth → GeoJsonLayer
2. CH panel → ScatterplotLayer con color scale
3. ESR panel → ColumnLayer 3D
4. SMC panel → HexagonLayer density

### Fase 3: Implementar Sub-Componentes (2-3 horas)
1. Panel desplegable para cada dimensión
2. Heatmap de sub-componentes × países
3. Fetch dinámico de sub-componentes desde API

### Fase 4: Textos Explicativos (1-2 horas)
1. Side panel deslizable
2. Database de explicaciones (COMPONENT_EXPLANATIONS)
3. Click handlers en componentes
4. Animaciones de entrada/salida

### Fase 5: Layout Full-Width (1 hora)
1. CSS para mapas full-width
2. Controles overlay (Globo/Plano, Reset, Zoom)
3. Leyenda flotante
4. Responsive design

### Fase 6: Progressive Disclosure + Performance (1-2 horas)
1. Opacidad adaptativa basada en zoom
2. Clustering con Supercluster
3. Lazy loading de capas
4. Optimización WebGL

**TOTAL ESTIMADO: 9-14 horas de desarrollo**

---

## 📂 ESTRUCTURA DE ARCHIVOS

```
frontend/
├── public/
│   ├── dashboard-with-ai-reports.html
│   ├── libs/
│   │   ├── deck.gl@8.9.0.min.js
│   │   ├── maplibre-gl@3.6.0.min.js
│   │   └── supercluster@8.0.0.min.js
│   ├── css/
│   │   ├── dashboard.css
│   │   ├── maps-fullwidth.css          ← NUEVO
│   │   └── explanation-panel.css       ← NUEVO
│   ├── js/
│   │   ├── map-globe-renderer.js       ← NUEVO
│   │   ├── component-explanations.js   ← NUEVO (database)
│   │   └── subcomponents-panel.js      ← NUEVO
│   └── data/
│       └── countries.geojson           ← Para coropletas
```

---

## 🎨 PALETA DE COLORES (CARTO Dark Matter Style)

```css
:root {
  /* Backgrounds */
  --map-bg: #0f172a;
  --panel-bg: #1e293b;
  --panel-bg-glass: rgba(30, 41, 59, 0.9);

  /* SDI Dimensions Colors */
  --cd-color: #10b981;  /* Verde - Commercial */
  --fd-color: #f59e0b;  /* Naranja - Financial */
  --pd-color: #8b5cf6;  /* Púrpura - Productive */
  --td-color: #06b6d4;  /* Cyan - Technological */
  --nd-color: #ec4899;  /* Rosa - Network */
  --dd-color: #ef4444;  /* Rojo - Distributive */

  /* Modulation Layers */
  --ch-color: #f59e0b;  /* Naranja/Dorado - Currency Hierarchy */
  --esr-color: #10b981; /* Verde - Social Reproduction */
  --smc-color: #3b82f6; /* Azul - State Capacity */

  /* Choropleth Scale */
  --low-dependency: #10b981;    /* Verde */
  --mid-dependency: #f59e0b;    /* Naranja */
  --high-dependency: #ef4444;   /* Rojo */

  /* UI Elements */
  --text-primary: #f1f5f9;
  --text-secondary: #94a3b8;
  --border-color: rgba(59, 130, 246, 0.3);
  --shadow-strong: 0 10px 40px rgba(0,0,0,0.5);
}
```

---

## 🔗 CDN LINKS

### deck.gl
```html
<script src="https://unpkg.com/deck.gl@^8.9.0/dist.min.js"></script>
```

### MapLibre GL JS
```html
<link href="https://unpkg.com/maplibre-gl@^3.6.0/dist/maplibre-gl.css" rel="stylesheet" />
<script src="https://unpkg.com/maplibre-gl@^3.6.0/dist/maplibre-gl.js"></script>
```

### Supercluster
```html
<script src="https://unpkg.com/supercluster@^8.0.0/dist/supercluster.min.js"></script>
```

---

## ✅ CHECKLIST DE MIGRACIÓN

### Preparación
- [ ] Instalar deck.gl via CDN
- [ ] Instalar MapLibre GL JS via CDN
- [ ] Instalar Supercluster via CDN
- [ ] Descargar countries.geojson para coropletas
- [ ] Crear component-explanations.js database

### Visualizaciones
- [ ] Migrar SDI choropleth a GeoJsonLayer
- [ ] Migrar SDI ranking a ColumnLayer 3D
- [ ] Migrar CH heatmap a ScatterplotLayer
- [ ] Migrar ESR heatmap a ScatterplotLayer
- [ ] Migrar SMC choropleth a GeoJsonLayer
- [ ] Crear ArcLayer para flujos comerciales (futuro)

### UI/UX
- [ ] Layout full-width para mapas
- [ ] Toggle Globo 3D / Mapa Plano
- [ ] Controles de cámara (Reset, Pitch, Rotation)
- [ ] Side panel explicativo deslizable
- [ ] Leyenda flotante con color scale
- [ ] Stats overlay (Mean, Range, Count)

### Sub-Componentes
- [ ] Panel desplegable por dimensión
- [ ] Fetch dinámico de sub-componentes
- [ ] Heatmap de sub-componentes × países
- [ ] Click handler para mostrar explicación

### Performance
- [ ] Opacidad adaptativa (0.2 → 1.0 con zoom)
- [ ] Progressive disclosure de capas
- [ ] Clustering con Supercluster en zoom < 5
- [ ] Lazy loading de GeoJSON pesado
- [ ] WebGL optimization (max 60fps)

### Testing
- [ ] Test en Chrome/Firefox/Safari
- [ ] Test responsive (desktop/tablet/mobile)
- [ ] Test con 42 países × 29 años
- [ ] Test de performance (60fps target)
- [ ] Test de memory leaks

---

## 📖 REFERENCIAS

### Documentación
- **deck.gl Docs:** https://deck.gl/docs
- **MapLibre GL JS:** https://maplibre.org/maplibre-gl-js/docs/
- **CARTO Basemaps:** https://carto.com/basemaps/
- **World Monitor (inspiración):** https://worldmonitor.xyz

### Ejemplos
- deck.gl GlobeView: https://deck.gl/examples/globe-view
- MapLibre + deck.gl: https://deck.gl/docs/get-started/using-with-maplibre
- Supercluster demo: https://github.com/mapbox/supercluster

---

## 🎯 ORDEN DE PRIORIDADES

### AHORA (Crítico)
1. ✅ Backend sub-componentes completado
2. 🔄 **Decidir:** ¿Migrar a deck.gl AHORA o después?

### Opción A: Migrar deck.gl AHORA
**Pros:**
- Un solo rediseño
- Sistema moderno desde el inicio
- No retrabajar Plotly luego

**Cons:**
- Retrasa sub-componentes
- Más riesgo técnico
- Requiere aprender deck.gl

### Opción B: Sub-componentes con Plotly AHORA, deck.gl DESPUÉS
**Pros:**
- Funcionalidad inmediata
- Menor riesgo
- Usa sistema conocido

**Cons:**
- Doble trabajo
- Mantener Plotly temporalmente
- Diseño no óptimo

---

## 💡 RECOMENDACIÓN

**Recomiendo Opción A: Migrar a deck.gl AHORA**

**Razones:**
1. El backend ya está listo (60+ sub-componentes)
2. Es mejor hacer UN cambio grande bien hecho
3. deck.gl es superior para visualizar 60+ variables
4. El diseño actual admites que "no es bueno"
5. World Monitor demuestra que funciona perfectamente

**Próximo paso:**
1. Crear `map-globe-renderer.js` base
2. Migrar 1 visualización como prueba (SDI choropleth)
3. Si funciona bien, migrar resto
4. Agregar sub-componentes con nuevo sistema
5. Implementar side panel explicativo

---

**¿Procedo con la migración a deck.gl ahora?** 🚀
