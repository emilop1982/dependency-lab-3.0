# PLAN DE INTEGRACIÓN SDI v2.0 EN DEPENDENCY LAB 3.0 PLATFORM

**Fecha:** 23 Marzo 2026
**Proyecto:** Dependency Lab 3.0
**Versión:** SDI v2.0 + SMC Integration

---

## 1. ESTADO ACTUAL DE LA PLATAFORMA

### 1.1 Arquitectura Identificada

**FRONTEND:**
- Ubicación: `/frontend/public/dashboard-v2.html`
- Tecnología: HTML standalone con Plotly.js, Cytoscape.js
- Puerto: http://localhost:8000 (HTTP server activo)
- Tamaño: 437KB (dashboard completo)
- Tema: Dark theme con gradientes pink-purple-cyan

**BACKEND:**
- Ubicación: `/backend/API/ResearchAutomation.API/`
- Tecnología: ASP.NET Core 8.0.413
- Puerto configurado: **6000** (appsettings.json)
- Puerto esperado por frontend: **6001** ❌ **MISMATCH**
- Estado: **NO RUNNING** (necesita iniciar)

### 1.2 Controllers Disponibles

```
/api/Descriptive     - Estadísticas descriptivas, variables, SDI data
/api/Econometric     - Modelos econométricos, panel data analysis
/api/Network         - Análisis de redes, trade networks, Cytoscape
/api/SDI             - SDI Components (v1.5 LEGACY)
/api/Report          - Generación de reportes con Claude AI
/api/Analysis        - Análisis generales
```

### 1.3 Configuración Actual (appsettings.json)

```json
{
  "Urls": "http://localhost:6000",
  "DataPaths": {
    "MacroDatabase": "../../../data/input/MACRODATABASE_V8_OFFICIAL.csv",  ❌
    "SDI_v1_5": "../../../data/processed/SDI_v1.5/SDI_v1.5_PANEL.csv",
    "SDI_v2_0": "../../../data/processed/SDI_v2.0/SDI_v2.0_PANEL.csv"  ✓
  },
  "Claude": {
    "ApiKey": "sk-ant-...",
    "Model": "claude-3-5-sonnet-20241022"
  }
}
```

### 1.4 Problemas Críticos Identificados

1. **Port Mismatch**: Frontend llama a puerto 6001, backend configura 6000
2. **Database V8**: Apunta a MACRODATABASE_V8 en lugar de V9
3. **SDI Legacy**: SDIController usa columnas v1.5 (_calc columns)
4. **API Offline**: Backend no está corriendo actualmente
5. **Missing SMC**: No hay endpoints para SMC components

---

## 2. DATOS DISPONIBLES PARA INTEGRACIÓN

### 2.1 MACRODATABASE_V9_OFFICIAL.csv

**Ubicación:** `/data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv`

**Contenido:**
- 2,975 observaciones (1995-2023, 29 años)
- 183 variables totales
- 30 países (COUNTRIES_30)

**Variables Nuevas SDI v2.0:**
```
SDI_v2.0             - Synthetic Dependency Index v2.0 (PCA)
FD_adj_v2            - Financial Dependency ajustado por CH
DD_adj_v2            - Distributive Dependency ajustado por ESR
```

**Variables Currency Hierarchy (CH):**
```
CH_index             - Currency Hierarchy Index (4 componentes)
CH_sdr_weight        - SDR Basket Weight (normalizado)
CH_swap_access       - Swap Lines Access (0/1)
CH_fx_reserves       - Share Global FX Reserves (normalizado)
CH_fc_debt_inverted  - Foreign Currency Debt (invertido)
```

**Variables ESR v2:**
```
ESR_v2               - Expanded Social Reproduction v2 (5 componentes)
ESR_life_exp_norm    - Life Expectancy (normalizado)
ESR_flfp_norm        - Female Labor Force Participation
ESR_mmr_norm         - Maternal Mortality Ratio (invertido)
ESR_education_norm   - Education Expenditure
ESR_food_norm        - Food Sovereignty Index
```

**Variables SMC:**
```
SMC_index            - State Mediating Capacity (6 componentes)
SMC_mva              - Manufacturing Value Added (normalizado)
SMC_gfcf_public      - Public GFCF % GDP
SMC_kaopen           - Capital Account Control (invertido)
SMC_cbi              - Central Bank Independence (invertido)
SMC_fdi_regulation   - FDI Regulation Index
SMC_monetary_sov     - Monetary Sovereignty (0/0.8/1)
```

### 2.2 SDI_v2.0_PANEL.csv

**Ubicación:** `/data/processed/SDI_v2.0_PANEL.csv`

**Contenido:**
- 828 observaciones
- **Cobertura temporal: 1996-2023** (28 años) ✓
- 30 países
- PC1 explica 49.97% de la varianza

**Columnas:**
```
iso3, year, pais, region
SDI_v2.0             - [0, 1]
FD_adj               - Financial Dependency ajustado
DD_adj               - Distributive Dependency ajustado
ESR_v2               - Expanded Social Reproduction
CH_index             - Currency Hierarchy
SMC_index            - State Mediating Capacity
+ 22 componentes individuales
```

---

## 3. PLAN DE INTEGRACIÓN (PASO A PASO)

### FASE 1: CONFIGURACIÓN Y ACTUALIZACIÓN DEL BACKEND

#### 1.1 Actualizar appsettings.json

**Cambios requeridos:**

```json
{
  "Urls": "http://localhost:6001",  // ✓ CAMBIAR de 6000 a 6001
  "DataPaths": {
    "MacroDatabase": "../../../data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv",  // ✓ V8→V9
    "SDI_v1_5": "../../../data/processed/SDI_v1.5/SDI_v1.5_PANEL.csv",
    "SDI_v2_0": "../../../data/processed/SDI_v2.0/SDI_v2.0_PANEL.csv"  // ✓ Ya existe
  }
}
```

#### 1.2 Actualizar SDIController.cs

**Cambios requeridos:**

```csharp
// ANTES (v1.5):
private static readonly Dictionary<string, string> ComponentColumns = new()
{
    { "CD", "CD_calc" },
    { "FD", "FD_calc" },
    { "PD", "PD_calc" },
    { "TD", "TD_calc" },
    { "ND", "ND_calc" },
    { "DD", "DD_calc" },
    { "SDI", "SDI" }
};

// DESPUÉS (v2.0):
private static readonly Dictionary<string, string> ComponentColumns = new()
{
    { "SDI_v2.0", "SDI_v2.0" },       // NEW: PCA-based index
    { "FD_adj", "FD_adj_v2" },        // NEW: Adjusted by CH
    { "DD_adj", "DD_adj_v2" },        // NEW: Adjusted by ESR
    { "CH", "CH_index" },             // NEW: Currency Hierarchy
    { "ESR", "ESR_v2" },              // NEW: Social Reproduction
    { "SMC", "SMC_index" },           // NEW: State Capacity

    // Legacy v1.5 (mantener para compatibilidad)
    { "CD", "CD_calc" },
    { "FD", "FD_calc" },
    { "PD", "PD_calc" },
    { "TD", "TD_calc" },
    { "ND", "ND_calc" },
    { "DD", "DD_calc" },
    { "SDI_v1.5", "SDI" }
};
```

#### 1.3 Crear SMCController.cs (NUEVO)

**Endpoint requerido:**

```csharp
[ApiController]
[Route("api/[controller]")]
public class SMCController : ControllerBase
{
    // GET api/SMC/components?year=2023
    [HttpGet("components")]
    public async Task<IActionResult> GetSMCComponents(int year = 2023)

    // GET api/SMC/rankings?year=2023
    [HttpGet("rankings")]
    public async Task<IActionResult> GetSMCRankings(int year = 2023)

    // GET api/SMC/timeseries?country=ARG
    [HttpGet("timeseries")]
    public async Task<IActionResult> GetSMCTimeSeries(string country)
}
```

#### 1.4 Actualizar DescriptiveController.cs

**Añadir endpoint para SDI v2.0:**

```csharp
// GET api/Descriptive/sdi?year=2023&version=2.0
[HttpGet("sdi")]
public async Task<IActionResult> GetSDI(int year = 2023, string version = "2.0")
{
    // Cargar desde SDI_v2.0_PANEL.csv si version == "2.0"
    // Cargar desde SDI_v1.5_PANEL.csv si version == "1.5"
    // Retornar rankings, componentes, región
}
```

---

### FASE 2: ACTUALIZACIÓN DEL FRONTEND

#### 2.1 Actualizar dashboard-v2.html

**Sección a modificar: Línea 2714**

```javascript
// VERIFICAR: const API_URL = 'http://localhost:6001/api';
// Ya está en 6001, perfecto ✓
```

#### 2.2 Añadir Sección "SDI v2.0 Components"

**Nuevas visualizaciones:**

1. **Radar Chart: CH Components (4 dimensiones)**
   - SDR Weight
   - Swap Lines Access
   - FX Reserves Share
   - FC Debt (inverted)

2. **Stacked Bar: ESR_v2 Components (5 dimensiones)**
   - Life Expectancy
   - FLFP
   - MMR (inverted)
   - Education Expenditure
   - Food Sovereignty

3. **Heatmap: SMC Components (6 dimensiones)**
   - Manufacturing VA
   - Public GFCF
   - Capital Controls
   - CBI (inverted)
   - FDI Regulation
   - Monetary Sovereignty

4. **Time Series: SDI v2.0 (1996-2023)**
   - 30 países
   - Comparación con v1.5
   - Destacar cambios metodológicos (2001: FC debt, ESR v2)

#### 2.3 Modificar Mapa SDI

**Actualizar para usar SDI_v2.0:**

```javascript
// Línea ~3819: fetch SDI data
const response = await fetch(`${API_URL}/Descriptive/sdi?version=2.0`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ year: selectedYear })
});

// Añadir selector de versión: v1.5 vs v2.0
<select id="sdiVersionSelector">
    <option value="1.5">SDI v1.5 (Legacy)</option>
    <option value="2.0" selected>SDI v2.0 (PCA + CH + ESR + SMC)</option>
</select>
```

#### 2.4 Nueva Pestaña: "Methodology Comparison"

**Visualización scatter plot:**

```javascript
// Correlation v1.5 vs v2.0 (r = 0.969)
Plotly.newPlot('comparisonScatter', [{
    x: sdi_v1_5_data,
    y: sdi_v2_0_data,
    mode: 'markers+text',
    text: country_codes,
    marker: {
        size: 10,
        color: colors_by_region,
        colorscale: 'Viridis'
    },
    type: 'scatter'
}], {
    title: 'SDI v1.5 vs v2.0 Comparison (2023)',
    xaxis: { title: 'SDI v1.5' },
    yaxis: { title: 'SDI v2.0' },
    annotations: [{
        text: 'Correlation: r = 0.969',
        xref: 'paper',
        yref: 'paper',
        x: 0.95,
        y: 0.05
    }]
});
```

---

### FASE 3: TESTING Y VALIDACIÓN

#### 3.1 Backend Testing

**Comandos:**

```bash
# 1. Compilar backend
cd /Users/emiliano/Desktop/Dependency_Lab_3.0/backend/API/ResearchAutomation.API
dotnet build

# 2. Ejecutar backend
dotnet run

# 3. Verificar endpoints
curl http://localhost:6001/api/Descriptive/sdi?year=2023
curl http://localhost:6001/api/SMC/components?year=2023
```

**Validaciones:**
- [✓] API corre en puerto 6001
- [✓] Carga MACRODATABASE_V9
- [✓] Retorna SDI_v2.0 correctamente
- [✓] SMC endpoints funcionan
- [✓] Rankings actualizados (Argentina ≈ 0.725)

#### 3.2 Frontend Testing

**Verificar:**

1. Dashboard carga en http://localhost:8000/dashboard-v2.html
2. Conecta exitosamente a API (puerto 6001)
3. Mapa SDI muestra datos v2.0
4. Rankings reflejan nuevos valores:
   - Argentina: 0.725 (no 0.671)
   - USA: valor bajo (alta dependencia estructural vs bajo SDI)
   - Países europeos: valores medios-altos

5. Gráficos de componentes:
   - CH: USA alto (SDR 43.38%), Argentina bajo
   - ESR_v2: Países nórdicos alto, Latam medio
   - SMC: Variabilidad por región

#### 3.3 Data Integrity Tests

**Queries de validación:**

```sql
-- Verificar cobertura temporal SDI v2.0
SELECT
    MIN(year) as min_year,  -- Debe ser 1996
    MAX(year) as max_year,  -- Debe ser 2023
    COUNT(DISTINCT year) as n_years,  -- Debe ser 28
    COUNT(*) as n_obs  -- Debe ser 828
FROM SDI_v2_0_PANEL;

-- Verificar Argentina 2023
SELECT
    pais, year,
    SDI_v2.0,      -- Debe ser 0.725
    FD_adj_v2,     -- Debe ser 0.558 (NO negativo)
    DD_adj_v2,     -- Debe ser 0.876
    CH_index,      -- Debe ser 0.375
    ESR_v2,        -- Debe ser 0.700
    SMC_index      -- Debe ser 0.432
FROM SDI_v2_0_PANEL
WHERE iso3 = 'ARG' AND year = 2023;

-- Verificar NO negativos en FD_adj
SELECT COUNT(*)
FROM SDI_v2_0_PANEL
WHERE FD_adj_v2 < 0;  -- Debe ser 0
```

---

## 4. MEJORAS PROPUESTAS (POST-INTEGRACIÓN)

### 4.1 Visualizaciones Avanzadas

1. **3D Scatter Plot: CH × ESR × SMC**
   - Eje X: Currency Hierarchy
   - Eje Y: Social Reproduction
   - Eje Z: State Capacity
   - Color: SDI_v2.0 value
   - Tamaño: Población o PIB

2. **Decomposition Chart: SDI v2.0**
   - Mostrar cómo FD_adj, DD_adj, CH, ESR, SMC contribuyen al PC1
   - Loadings del PCA visualizados

3. **Regional Comparison Dashboard**
   - Latam vs Asia vs Developed
   - Box plots por región
   - Time series regionales

### 4.2 Exportación de Datos

**Nuevos endpoints:**

```csharp
// GET api/Export/sdi-v2?format=csv&year=2023
[HttpGet("sdi-v2")]
public async Task<IActionResult> ExportSDI(string format = "csv", int? year = null)

// GET api/Export/full-database?format=xlsx
[HttpGet("full-database")]
public async Task<IActionResult> ExportFullDatabase(string format = "xlsx")
```

### 4.3 AI Reports con Claude

**Integrar SDI v2.0 en ReportController:**

```csharp
// Actualizar prompts para incluir:
// - Interpretación de CH components
// - Análisis de ESR_v2 (con life expectancy)
// - Evaluación de SMC
// - Comparación v1.5 vs v2.0

var prompt = $@"
Analiza el SDI v2.0 para {country} en {year}.

Componentes:
- SDI v2.0: {sdi}
- CH (Currency Hierarchy): {ch}
- ESR v2 (Social Reproduction): {esr}
- SMC (State Capacity): {smc}
- FD_adj (Financial Dependency): {fd}
- DD_adj (Distributive Dependency): {dd}

Proporciona:
1. Interpretación teórica (dependency theory, world-systems)
2. Comparación regional
3. Tendencias temporales (1996-2023)
4. Recomendaciones de política
";
```

### 4.4 Documentación Interactiva

**Nueva sección "Methodology":**

- Explicación de PCA
- Normalización percentil 5-95
- Fundamentación teórica de CH, ESR, SMC
- Bibliografía integrada (CEPAL, Strange, Fraser, Evans)
- Link a `AVANCES_SDI_v2.0_SMC_COMPLETO.md`

---

## 5. CHECKLIST DE IMPLEMENTACIÓN

### Backend Updates

- [ ] Actualizar appsettings.json (puerto 6001, MACRODATABASE_V9)
- [ ] Modificar SDIController.cs (añadir v2.0 columns)
- [ ] Crear SMCController.cs
- [ ] Actualizar DescriptiveController.cs (endpoint SDI version selector)
- [ ] Compilar y verificar sin errores
- [ ] Iniciar API y verificar puerto 6001

### Frontend Updates

- [ ] Añadir selector de versión SDI (v1.5 / v2.0)
- [ ] Crear visualizaciones CH components (radar chart)
- [ ] Crear visualizaciones ESR_v2 components (stacked bar)
- [ ] Crear visualizaciones SMC components (heatmap)
- [ ] Actualizar mapa SDI para usar v2.0
- [ ] Añadir pestaña "Methodology Comparison" (scatter v1.5 vs v2.0)
- [ ] Extender time series a 1996-2023
- [ ] Actualizar tooltips con nuevas definiciones

### Testing

- [ ] Verificar Argentina 2023: SDI = 0.725 (no 0.671)
- [ ] Verificar NO negativos en FD_adj
- [ ] Verificar cobertura 1996-2023 (828 obs)
- [ ] Verificar PC1 = 49.97%
- [ ] Verificar 30 países cargados
- [ ] Test all API endpoints
- [ ] Test frontend-backend integration
- [ ] Verificar visualizaciones cargan correctamente

### Documentation

- [ ] Actualizar README.md con SDI v2.0
- [ ] Añadir metodología en dashboard
- [ ] Documentar nuevos endpoints API
- [ ] Crear user guide para nuevas features

---

## 6. TIMELINE ESTIMADO

| Fase | Duración | Descripción |
|------|----------|-------------|
| Fase 1 | 2-3 horas | Backend updates + SMC controller |
| Fase 2 | 4-5 horas | Frontend visualizations + UI updates |
| Fase 3 | 2 horas | Testing + validation |
| Mejoras | 3-4 horas | Advanced features (opcional) |
| **TOTAL** | **11-14 horas** | Full integration |

---

## 7. PRIORIDADES

### ALTA PRIORIDAD (Crítico)

1. ✅ Actualizar appsettings.json (puerto + database path)
2. ✅ Actualizar SDIController.cs (v2.0 columns)
3. ✅ Frontend: selector de versión SDI
4. ✅ Verificar Argentina FD_adj NO negativo

### MEDIA PRIORIDAD (Importante)

5. ⚠️ Crear SMCController.cs
6. ⚠️ Visualizaciones CH, ESR_v2, SMC
7. ⚠️ Extender time series a 1996-2023

### BAJA PRIORIDAD (Nice to have)

8. ⭐ AI Reports con SDI v2.0
9. ⭐ Exportación datos (CSV/XLSX)
10. ⭐ Documentación interactiva

---

## 8. RIESGOS Y MITIGACIÓN

| Riesgo | Probabilidad | Impacto | Mitigación |
|--------|--------------|---------|------------|
| Port mismatch persiste | Baja | Alto | Verificar ambos archivos (appsettings + dashboard HTML) |
| MACRODATABASE_V9 no carga | Media | Alto | Verificar path relativo, permisos de archivo |
| Visualizaciones no renderizan | Media | Medio | Test con datos mock primero |
| API no inicia (dotnet error) | Baja | Alto | Verificar .NET 8.0 instalado, dependencies restored |
| Datos negativos aparecen | Muy Baja | Crítico | Ya corregido en scripts R, verificar V9 final |

---

## 9. PRÓXIMOS PASOS INMEDIATOS

1. **Iniciar Backend API:**
   ```bash
   cd /Users/emiliano/Desktop/Dependency_Lab_3.0/backend/API/ResearchAutomation.API
   dotnet restore
   dotnet build
   dotnet run
   ```

2. **Actualizar Configuración:**
   - Editar `appsettings.json`
   - Cambiar puerto 6000 → 6001
   - Cambiar MACRODATABASE_V8 → MACRODATABASE_V9

3. **Verificar Conexión:**
   - Abrir dashboard: http://localhost:8000/dashboard-v2.html
   - Verificar consola JavaScript: conexión exitosa a API
   - Test endpoint: http://localhost:6001/api/Descriptive/sdi

4. **Comenzar Modificaciones Backend:**
   - SDIController.cs: añadir v2.0 columns
   - Crear SMCController.cs básico
   - Recompilar y probar

---

## 10. CONTACTO Y REFERENCIAS

**Documentos relacionados:**
- `AVANCES_SDI_v2.0_SMC_COMPLETO.md` - Metodología completa
- `SESION_COMPLETA_23-03-26.md` - Historial de desarrollo
- `IMPLEMENTACION_SDI_v2.0_COMPLETADA.md` - Detalles técnicos

**Datos clave:**
- SDI v2.0 Panel: `/data/processed/SDI_v2.0_PANEL.csv`
- MACRODATABASE V9: `/data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv`
- Dictionary V9: `/data/processed/MACRODATABASE_V9/DICTIONARY_V9_NEW_VARIABLES.csv`

**Scripts R relevantes:**
- `scripts/consolidate_indices_panel_long.R` - Generación SDI_v2.0_PANEL
- `scripts/07_integrate_SMC_in_V9.R` - Integración SMC
- `scripts/08_compare_SDI_v1.5_vs_v2.0.R` - Comparación versiones

---

**PLAN CREADO:** 23 Marzo 2026
**VERSIÓN:** 1.0
**STATUS:** ✅ READY TO IMPLEMENT
