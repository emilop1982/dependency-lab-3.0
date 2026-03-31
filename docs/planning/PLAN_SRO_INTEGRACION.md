# 📊 PLAN: INTEGRACIÓN DATOS SRO EXISTENTES
**Fecha creación:** 29 de Marzo 2026
**Para ejecutar:** 30 de Marzo 2026 (mañana)
**Prioridad:** ALTA - Datos ya descargados, falta integración

---

## 🎯 OBJETIVO

Integrar los datos SRO (Structural Research Observatory) que **ya están descargados** para:
- ✅ Vietnam (VNM)
- ✅ Indonesia (IDN)
- ✅ Malasia (MYS)

Y preparar el sistema para descargar SRO para el resto de países.

---

## 📋 DATOS SRO: ¿QUÉ SON?

### Niveles SRO (4 capas)

**LEVEL 1 - Material Foundations of Life:**
- Health system (life expectancy, mortality, health expenditure)
- Food security (production, imports, availability)
- Water & sanitation (access, quality)

**LEVEL 2 - Transformation Capacity:**
- Energy (consumption, renewables, access)
- Transport (infrastructure, connectivity)
- Digital infrastructure (internet, broadband)

**LEVEL 3 - Human Capital:**
- Education (enrollment, years of schooling, expenditure)
- Innovation (R&D, researchers, patents)
- Demographics (population, growth, dependency ratios)

**LEVEL 4 - Social Cohesion:**
- Inequality (Gini, income shares, poverty)
- Urbanization (rate, slum population)
- Labor market (informality, vulnerable employment, social protection)

### Variables por nivel (total: ~40-50 variables)

Según `DependencyLab3_Master_Document.md`, Vietnam SRO tiene:

**L3 - Structural Determinants:**
- Secondary enrollment rate (WDI)
- Tertiary enrollment rate (WDI)
- Public education exp/GDP (WDI)
- Mean years of schooling (UNDP HDR) ⚠️ Gap post-2010
- Researchers per million (WDI)
- R&D expenditure/GDP (WDI)
- Scientific publications/capita (WDI calculable)
- Population & growth (WDI)

**L4 - Structural Conditions:**
- Gini coefficient (WDI)
- Income share top/bottom 10% (WDI)
- Urbanization rate (WDI)
- Informal employment rate (ILO) ⚠️ Gap
- Vulnerable employment rate (WDI)
- Social protection coverage (WDI parcial)

---

## 🗂️ PASO 1: LOCALIZAR Y ORGANIZAR DATOS EXISTENTES

### 1.1 Usuario identifica ubicación

**ACCIÓN REQUERIDA (USUARIO):**
Indicar dónde están los archivos descargados para:
- Vietnam SRO
- Indonesia SRO
- Malasia SRO

**Formatos posibles:**
- CSV files
- Excel files (.xlsx, .xls)
- JSON files
- Carpetas con múltiples archivos

**Información necesaria:**
- ¿Un archivo por país o múltiples archivos?
- ¿Qué variables específicas incluyen?
- ¿Período temporal? (esperado: 1995-2023)

---

### 1.2 Crear estructura de directorios

Una vez localizado, organizaremos así:

```
/Data/
├── raw/
│   └── SRO/
│       ├── Vietnam/
│       │   ├── ORIGINAL/              # Archivos originales (backup)
│       │   │   └── [archivos descargados por usuario]
│       │   ├── education_data.csv     # Limpio
│       │   ├── health_data.csv        # Limpio
│       │   ├── labor_data.csv         # Limpio
│       │   └── demographics_data.csv  # Limpio
│       ├── Indonesia/
│       │   └── [misma estructura]
│       └── Malaysia/
│           └── [misma estructura]
└── processed/
    └── SRO/
        ├── Vietnam_L3_complete.csv    # Level 3 integrado
        ├── Vietnam_L4_complete.csv    # Level 4 integrado
        ├── Indonesia_L3_complete.csv
        ├── Indonesia_L4_complete.csv
        ├── Malaysia_L3_complete.csv
        └── Malaysia_L4_complete.csv
```

**Tiempo estimado:** 30 minutos

---

## 🧹 PASO 2: LIMPIEZA Y ESTANDARIZACIÓN

### 2.1 Crear script de limpieza por país

**Script:** `scripts/00_data_extraction/SRO/01_clean_vietnam.R`

**Tareas del script:**
```r
# 1. Leer archivos originales
vietnam_raw <- read_csv("Data/raw/SRO/Vietnam/ORIGINAL/[archivo].csv")

# 2. Estandarizar nombres de columnas
# Asegurar: country, iso3, year, [variables]
vietnam_clean <- vietnam_raw %>%
  rename(
    iso3 = ISO3,
    year = Year,
    # ... resto de renombres
  )

# 3. Filtrar años relevantes (1995-2023)
vietnam_clean <- vietnam_clean %>%
  filter(year >= 1995 & year <= 2023)

# 4. Handle missing values
# Documentar % missing por variable
# Imputación si necesario (forward/backward fill conservador)

# 5. Normalizar valores (percentile 5-95)
# Solo para variables que requieren normalización

# 6. Exportar
# L3: Education + Innovation + Demographics
# L4: Inequality + Urbanization + Labor

write_csv(vietnam_L3, "Data/processed/SRO/Vietnam_L3_complete.csv")
write_csv(vietnam_L4, "Data/processed/SRO/Vietnam_L4_complete.csv")
```

**Scripts a crear:**
- `01_clean_vietnam.R`
- `02_clean_indonesia.R`
- `03_clean_malaysia.R`

**Tiempo estimado:** 2-3 horas (todos los scripts)

---

### 2.2 Estructura de archivos limpios

**Columnas estándar:**
```csv
country,iso3,year,variable_name,value,source,notes
Vietnam,VNM,2010,secondary_enrollment,85.2,WDI,
Vietnam,VNM,2010,mean_years_schooling,8.5,UNDP,
```

O formato wide:
```csv
country,iso3,year,secondary_enrollment,tertiary_enrollment,mean_years_schooling,...
Vietnam,VNM,2010,85.2,28.4,8.5,...
```

**Recomendación:** Formato wide (más fácil para análisis)

---

## 🔗 PASO 3: INTEGRACIÓN CON MACRODATABASE V9

### 3.1 Verificar compatibilidad

**Verificar que:**
- Los 3 países ya están en MACRODATABASE V9 (Malasia SÍ, Vietnam e Indonesia NO)
- Años coinciden (1995-2023)
- ISO3 codes correctos

**Para Malasia (MYS):**
- ✅ Ya está en V9 → Solo agregar columnas SRO

**Para Vietnam (VNM) e Indonesia (IDN):**
- ❌ NO están en V9 → Requiere TAMBIÉN datos SDI/SMC (otra tarea)
- Opción temporal: Crear archivo SRO standalone

---

### 3.2 Agregar columnas SRO a MACRODATABASE

**Script:** `scripts/07_integrate_SRO_in_V9.R`

```r
# Leer MACRODATABASE V9
db_v9 <- read_csv("Data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv")

# Leer SRO data
sro_vietnam <- read_csv("Data/processed/SRO/Vietnam_L3_complete.csv")
sro_indonesia <- read_csv("Data/processed/SRO/Indonesia_L3_complete.csv")
sro_malaysia <- read_csv("Data/processed/SRO/Malaysia_L3_complete.csv")

# Combinar L3 + L4 en un solo df por país
sro_all <- bind_rows(
  sro_vietnam_L3, sro_vietnam_L4,
  sro_indonesia_L3, sro_indonesia_L4,
  sro_malaysia_L3, sro_malaysia_L4
)

# Left join con MACRODATABASE
db_v9_sro <- db_v9 %>%
  left_join(sro_all, by = c("iso3", "year"))

# Exportar
write_csv(db_v9_sro, "Data/processed/MACRODATABASE_V9/MACRODATABASE_V9_with_SRO.csv")
```

**PROBLEMA:** Vietnam e Indonesia no están en V9 → Ver PASO 4

**Tiempo estimado:** 1 hora

---

## 📊 PASO 4: DECISIÓN ESTRATÉGICA

### Opción A: SRO standalone (rápido)

**Para países sin SDI/SMC (Vietnam, Indonesia):**
- Crear base de datos SRO separada
- No integrar en MACRODATABASE todavía
- Backend SRO puede leerlo independiente

**Ventajas:**
- ✅ SRO funcional sin esperar SDI/SMC
- ✅ No rompe MACRODATABASE V9 existente
- ✅ Rápido (1-2 días)

**Desventajas:**
- ⚠️ Datos fragmentados (SRO separado de SDI)
- ⚠️ Después hay que mergear cuando SDI esté

**Output:**
```
/Data/processed/SRO/
  ├── SRO_PANEL_3countries.csv  # VNM, IDN, MYS panel largo
  └── SRO_WIDE_3countries.csv   # VNM, IDN, MYS panel ancho
```

---

### Opción B: Esperar a tener SDI/SMC completo (más robusto)

**Integración simultánea:**
- Descargar SDI/SMC para Vietnam e Indonesia (PLAN 2)
- Integrar SRO + SDI + SMC juntos
- MACRODATABASE V9 → V10 con 42 → 44 países

**Ventajas:**
- ✅ Todo consolidado desde el inicio
- ✅ Base única, no fragmentación

**Desventajas:**
- ⚠️ SRO backend tiene que esperar
- ⚠️ Más lento (5-7 días)

---

### 💡 RECOMENDACIÓN: Opción A + Backend agnóstico

**PLAN HÍBRIDO:**

1. **Ahora (1-2 días):**
   - Limpiar SRO de 3 países
   - Crear `SRO_PANEL_3countries.csv`
   - Backend SRO lee tanto MACRODATABASE como archivos standalone
   - SRO tab funcional para 3 países

2. **Después (con PLAN 2):**
   - Descargar SDI/SMC Vietnam e Indonesia
   - Mergear todo en MACRODATABASE V10
   - Backend SRO ahora lee solo MACRODATABASE V10

**Backend SQL agnóstico:**
```csharp
// Leer de múltiples fuentes
var sroData = new List<SROData>();

// Fuente 1: MACRODATABASE (países con SDI completo)
sroData.AddRange(ReadFromMacrodatabase());

// Fuente 2: Archivos standalone (países solo SRO)
sroData.AddRange(ReadFromStandaloneSRO());

return sroData;
```

---

## 🖥️ PASO 5: BACKEND API

### 5.1 Crear SROController.cs

**Archivo:** `backend/ResearchAutomation.API/Controllers/SROController.cs`

**Endpoints:**
```csharp
[ApiController]
[Route("api/sro")]
public class SROController : ControllerBase
{
    // GET /api/sro/countries
    // Lista países con datos SRO disponibles
    [HttpGet("countries")]
    public async Task<IActionResult> GetCountries()
    {
        return Ok(new { countries = new[] { "VNM", "IDN", "MYS" } });
    }

    // GET /api/sro/analysis/VNM/2023
    // Data completa país-año
    [HttpGet("analysis/{iso3}/{year}")]
    public async Task<IActionResult> GetAnalysis(string iso3, int year)
    {
        // Leer de SRO_PANEL_3countries.csv
        var data = await _sroService.GetCountryYear(iso3, year);
        return Ok(data);
    }

    // GET /api/sro/timeseries/VNM?start=1995&end=2023
    [HttpGet("timeseries/{iso3}")]
    public async Task<IActionResult> GetTimeSeries(
        string iso3,
        int? start = 1995,
        int? end = 2023)
    {
        var data = await _sroService.GetTimeSeries(iso3, start, end);
        return Ok(data);
    }

    // GET /api/sro/comparison?year=2023
    // Comparación cross-country
    [HttpGet("comparison")]
    public async Task<IActionResult> GetComparison(int year = 2023)
    {
        var data = await _sroService.GetComparison(year);
        return Ok(data);
    }
}
```

**Tiempo estimado:** 3-4 horas

---

### 5.2 Crear SROAnalysisAgent.cs

**Archivo:** `Core/Agents/AnalyticalAgents/SROAnalysisAgent.cs`

**Responsabilidades:**
```csharp
public class SROAnalysisAgent
{
    // Leer CSV SRO
    private async Task<List<SROData>> LoadSROData()
    {
        var csv = await File.ReadAllTextAsync("Data/processed/SRO/SRO_PANEL_3countries.csv");
        // Parse CSV...
        return sroData;
    }

    // Calcular agregaciones por nivel
    public SROLevelData GetLevelData(string iso3, int year, int level)
    {
        // L1: Material Foundations
        // L2: Transformation Capacity
        // L3: Human Capital
        // L4: Social Cohesion
    }

    // Comparaciones cross-country
    public ComparisonData GetComparison(int year)
    {
        // Ranking por nivel
        // Scatter plots nivel x nivel
    }
}
```

**Tiempo estimado:** 2-3 horas

---

## 🎨 PASO 6: FRONTEND VISUALIZACIONES

### 6.1 Modificar loadSROAnalysis()

**Archivo:** `frontend/public/dashboard-with-ai-reports.html`
**Función:** `loadSROAnalysis()` (línea ~14499)

**Cambios:**
```javascript
async function loadSROAnalysis() {
    const year = parseInt(document.getElementById('componentYear').value);
    const region = document.getElementById('componentRegion').value;

    document.getElementById('sroLoading').style.display = 'block';
    document.getElementById('sroResults').style.display = 'none';

    try {
        // FETCH REAL DATA
        const response = await fetch(`http://localhost:6001/api/sro/comparison?year=${year}`);
        const data = await response.json();

        // Render visualizations
        renderSROMap(data, year);
        renderSROLevels(data);
        renderSROTimeSeries(data);

        document.getElementById('sroLoading').style.display = 'none';
        document.getElementById('sroResults').style.display = 'block';

    } catch (error) {
        console.error('Error loading SRO:', error);
        document.getElementById('sroError').style.display = 'block';
        document.getElementById('sroErrorMessage').textContent = error.message;
    }
}
```

---

### 6.2 Crear visualizaciones Plotly

**Mapa mundial (solo 3 países por ahora):**
```javascript
function renderSROMap(data, year) {
    const mapData = [{
        type: 'choropleth',
        locationmode: 'ISO-3',
        locations: data.countries.map(c => c.iso3),
        z: data.countries.map(c => c.sro_composite_score),
        text: data.countries.map(c => c.country),
        colorscale: 'RdYlGn',
        colorbar: { title: 'SRO Score' }
    }];

    Plotly.newPlot('sroMapDiv', mapData, {
        title: `SRO Composite Score - ${year}`,
        geo: { projection: { type: 'natural earth' } }
    });
}
```

**Radar chart niveles L1-L4:**
```javascript
function renderSROLevels(data) {
    // Para cada país, radar con 4 niveles
    const traces = data.countries.map(country => ({
        type: 'scatterpolar',
        r: [country.L1_score, country.L2_score, country.L3_score, country.L4_score],
        theta: ['Material Foundations', 'Transformation', 'Human Capital', 'Social Cohesion'],
        fill: 'toself',
        name: country.country
    }));

    Plotly.newPlot('sroLevelsDiv', traces, {
        polar: {
            radialaxis: { visible: true, range: [0, 1] }
        }
    });
}
```

**Tiempo estimado:** 4-5 horas

---

## ⏱️ CRONOGRAMA TOTAL - PLAN SRO

| Fase | Tarea | Duración | Responsable |
|------|-------|----------|-------------|
| **PASO 1** | Localizar archivos | 30 min | Usuario |
| **PASO 1** | Crear estructura directorios | 30 min | Sistema |
| **PASO 2** | Scripts limpieza (3 países) | 2-3 hrs | Sistema |
| **PASO 2** | Ejecutar limpieza | 1 hr | Sistema |
| **PASO 3** | Script integración | 1 hr | Sistema |
| **PASO 4** | Crear SRO_PANEL standalone | 1 hr | Sistema |
| **PASO 5** | SROController.cs | 3-4 hrs | Sistema |
| **PASO 5** | SROAnalysisAgent.cs | 2-3 hrs | Sistema |
| **PASO 6** | Frontend modificaciones | 4-5 hrs | Sistema |
| **TEST** | Probar endpoints + visualizaciones | 2 hrs | Conjunto |
| **TOTAL** | | **16-20 hrs** | **~3 días** |

---

## 📋 CHECKLIST DE EJECUCIÓN

### Día 1 (Mañana - 30 Marzo)
- [ ] Usuario indica ubicación archivos SRO
- [ ] Crear estructura `/Data/raw/SRO/`
- [ ] Copiar archivos originales
- [ ] Crear script `01_clean_vietnam.R`
- [ ] Ejecutar y revisar output

### Día 2 (31 Marzo)
- [ ] Scripts `02_clean_indonesia.R` y `03_clean_malaysia.R`
- [ ] Crear `SRO_PANEL_3countries.csv`
- [ ] Comenzar SROController.cs
- [ ] Comenzar SROAnalysisAgent.cs

### Día 3 (1 Abril)
- [ ] Terminar backend
- [ ] Modificar frontend `loadSROAnalysis()`
- [ ] Crear visualizaciones Plotly
- [ ] Testing completo
- [ ] ✅ SRO tab funcional para VNM, IDN, MYS

---

## 🎯 ENTREGABLES FINALES

1. **Datos procesados:**
   - `SRO_PANEL_3countries.csv` (formato largo)
   - `SRO_WIDE_3countries.csv` (formato ancho)
   - Archivos individuales L3/L4 por país

2. **Backend:**
   - `SROController.cs` con 4 endpoints funcionales
   - `SROAnalysisAgent.cs` con lógica de agregación
   - Swagger documentation actualizada

3. **Frontend:**
   - SRO tab con visualizaciones reales
   - Mapas interactivos (3 países)
   - Radar charts niveles L1-L4
   - Series temporales

4. **Documentación:**
   - `SRO_DATA_DICTIONARY.md` (variables, fuentes, cobertura)
   - `SRO_API_DOCUMENTATION.md` (endpoints, ejemplos)

---

## ⚠️ RIESGOS Y MITIGACIONES

### Riesgo 1: Archivos en formato incompatible
**Mitigación:** Scripts robustos que lean Excel/CSV/JSON

### Riesgo 2: Datos faltantes significativos (>40%)
**Mitigación:** Documentar gaps, no imputar agresivamente

### Riesgo 3: Inconsistencias entre países
**Mitigación:** Normalización conservadora, mantener valores raw

### Riesgo 4: Backend lento leyendo CSV
**Mitigación:** Cache en memoria, considerar SQLite si >100k rows

---

## 🔄 DESPUÉS DE PLAN SRO

Una vez completado este plan:

**Opción 1: Expandir SRO a los 42 países actuales**
- Descargar L3/L4 data para los 39 países restantes
- Mismo pipeline de limpieza
- MACRODATABASE V9 → V9.1 (con SRO columns)

**Opción 2: Ejecutar PLAN 2 (Expansión SDI/SMC)**
- Vietnam e Indonesia integración completa
- África y otros países prioritarios

**Recomendación:** Ejecutar ambos en paralelo si hay tiempo.

---

**Próximo paso:** Esperar que usuario indique ubicación archivos SRO mañana.
