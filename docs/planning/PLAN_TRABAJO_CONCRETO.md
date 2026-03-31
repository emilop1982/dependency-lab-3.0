# PLAN DE TRABAJO CONCRETO - Dependency Lab 3.0
**Fecha:** 29 de Marzo 2026
**Objetivo:** Completar SRO y expandir cobertura de países sin romper funcionalidad existente

---

## 🎯 PRIORIDADES

1. **CORTO PLAZO** (esta sesión): Vietnam SRO data gaps
2. **MEDIANO PLAZO** (próximas sesiones): Implementar SRO backend completo
3. **EXPANSIÓN**: Agregar países prioritarios a MACRODATABASE V9

---

## 📊 FASE 1: VIETNAM SRO - COMPLETAR DATA GAPS (P9)

### Estado Actual
✅ Vietnam ya está en MACRODATABASE V9
✅ ESR v2 components ya calculados
⚠️ Faltan 2 variables L3/L4 específicas:

1. **Mean years of schooling** (post-2010) - UNDP HDR
2. **Informal employment rate** - ILO ILOSTAT

### TAREA 1.1: Descargar Mean Years of Schooling (UNDP)
**Acción:** MANUAL (no API disponible)
**Fuente:** https://hdr.undp.org/data-center/human-development-index
**Pasos:**
1. Ir a HDR Data Center
2. Seleccionar "Mean years of schooling"
3. País: Vietnam
4. Años: 2010-2023
5. Descargar CSV
6. Guardar en: `Data/raw/SRO/Vietnam/undp_mean_years_schooling_vnm.csv`

**Variables necesarias:**
- `country`: Vietnam
- `year`: 2010-2023
- `mean_years_schooling`: valor numérico

---

### TAREA 1.2: Descargar Informal Employment Rate (ILO)
**Acción:** MANUAL (ILO ILOSTAT web interface)
**Fuente:** https://ilostat.ilo.org/data/
**Pasos:**
1. Topic: "Informality"
2. Indicator: `EMP_NIFL_SEX_ECO_NB` (Informal employment rate)
3. Country: Viet Nam
4. Años: 1995-2023
5. Descargar CSV
6. Guardar en: `Data/raw/SRO/Vietnam/ilo_informal_employment_vnm.csv`

**Variables necesarias:**
- `country`: Vietnam
- `year`: 1995-2023
- `informal_employment_rate`: % de empleo informal

---

### TAREA 1.3: Crear script de integración Vietnam SRO
**Acción:** CREAR SCRIPT R
**Archivo:** `scripts/00_data_extraction/SRO/01_vietnam_L3_L4.R`
**Sin tocar:** Los scripts ESR existentes funcionan bien

**Script debe:**
1. Leer los 2 CSV descargados manualmente
2. Limpiar y normalizar datos
3. Merge con datos existentes de Vietnam en MACRODATABASE V9
4. Exportar a: `Data/processed/SRO/Vietnam_L3_L4_complete.csv`

**Estructura del output:**
```csv
country,iso3,year,mean_years_schooling,informal_employment_rate,secondary_enrollment,tertiary_enrollment,public_edu_exp,researchers_per_million,rd_expenditure,gini,urbanization_rate,vulnerable_employment
Vietnam,VNM,2010,...,...,...
Vietnam,VNM,2011,...,...,...
...
Vietnam,VNM,2023,...,...,...
```

---

## 📊 FASE 2: SRO BACKEND IMPLEMENTATION

### Estado Actual
✅ Frontend SRO tab estructura completa (placeholder)
❌ Backend API endpoint no existe
❌ Visualizaciones no conectadas

### TAREA 2.1: Crear SRO Controller en Backend API
**Acción:** AGREGAR CONTROLLER C#
**Archivo NUEVO:** `backend/ResearchAutomation.API/Controllers/SROController.cs`
**Sin tocar:** Los controllers existentes (SDI, SMC, Network, Report)

**Endpoints necesarios:**
```csharp
GET /api/sro/countries                    // Lista países con SRO data
GET /api/sro/analysis/{country}/{year}    // Data completa país-año
GET /api/sro/comparison?year=2023         // Comparación cross-country
GET /api/sro/timeseries/{country}         // Serie temporal país
```

**Estructura de respuesta:**
```json
{
  "country": "Vietnam",
  "iso3": "VNM",
  "year": 2023,
  "levels": {
    "L1_material_foundations": {
      "health": { "life_expectancy": 75.3, ... },
      "food_security": { ... },
      "water_sanitation": { ... }
    },
    "L2_transformation_capacity": { ... },
    "L3_human_capital": {
      "education": {
        "mean_years_schooling": 8.5,
        "secondary_enrollment": 85.2,
        ...
      }
    },
    "L4_social_cohesion": {
      "labor_market": {
        "informal_employment_rate": 56.3,
        "vulnerable_employment": 49.8,
        ...
      }
    }
  }
}
```

---

### TAREA 2.2: Crear SRO Agent
**Acción:** AGREGAR AGENT C#
**Archivo NUEVO:** `Core/Agents/AnalyticalAgents/SROAnalysisAgent.cs`
**Sin tocar:** Los agents existentes

**Responsabilidades:**
1. Leer MACRODATABASE V9 + archivos SRO específicos
2. Calcular agregaciones por nivel (L1, L2, L3, L4)
3. Comparaciones cross-country
4. Series temporales

---

### TAREA 2.3: Conectar Frontend con Backend
**Acción:** MODIFICAR FUNCIÓN EN DASHBOARD
**Archivo:** `frontend/public/dashboard-with-ai-reports.html`
**Función a modificar:** `loadSROAnalysis()` (línea 14499)

**Cambios:**
1. Reemplazar placeholder por fetch real a `/api/sro/analysis/{country}/{year}`
2. Parsear JSON response
3. Renderizar visualizaciones con Plotly

---

## 📊 FASE 3: EXPANSIÓN DE PAÍSES

### Estado Actual
- **43 países** en MACRODATABASE V9
- **Cobertura regional desbalanceada:**
  - ✅ América Latina: 17 países (buena cobertura)
  - ✅ Asia: 6 países (incompleto - falta Vietnam, Indonesia, Filipinas)
  - ⚠️ África: 1 país (Sudáfrica) - **muy incompleto**
  - ✅ Desarrollados: 18 países (buena cobertura)

### Países Prioritarios según Plan Maestro (P12)

#### 🌍 ÁFRICA (urgente - solo 1 país actual)
1. **Nigeria** (mayor economía África)
   - Población: 220M
   - Importancia teórica: petro-dependencia, semi-periferia

2. **Etiopía** (developmental state debate)
   - Developmental state autóctono
   - Datos limitados pero caso teórico crítico

#### 🌏 ASIA (completar cobertura)
3. **Vietnam** (ya en V9, completar SRO)
   - Estado desarrollista socialista
   - GVC manufacturing hub

4. **Indonesia** (P11 - caso nickel nationalism)
   - Resource nationalism
   - SCR/DAI case study prioritario

5. **Filipinas**
   - Contraste con Vietnam (liberalización temprana)
   - Remittances dependency

---

### TAREA 3.1: Auditoría de Datos - Nigeria
**Acción:** VERIFICAR DISPONIBILIDAD DE DATOS
**Países:** Nigeria, Etiopía

**Checklist por país:**

**SDI v2.0 components (6 dimensiones):**
- [ ] CD - Commercial Dependency (WDI/WITS)
- [ ] FD - Financial Dependency (BIS, WDI)
- [ ] PD - Productive Dependency (WDI)
- [ ] TD - Technological Dependency (WIPO, WDI)
- [ ] ND - Natural Dependency (WDI, OECD TiVA)
- [ ] DD - Distributive Dependency (WDI)

**CH components (4):**
- [ ] SDR basket weight (IMF) - será 0
- [ ] FX reserves share (IMF COFER) - será 0
- [ ] Swap lines access (manual) - será 0
- [ ] FC debt ratio (BIS) - **VERIFICAR**

**ESR v2 components (5):**
- [ ] Life expectancy (WDI)
- [ ] Education expenditure (WDI/UNESCO)
- [ ] FLFP (ILO)
- [ ] MMR (WHO)
- [ ] Food sovereignty (FAO)

**SMC components (6):**
- [ ] Manufacturing VA (WDI)
- [ ] Public GFCF (WDI)
- [ ] KAOPEN (Chinn-Ito)
- [ ] CBI (Garriga)
- [ ] FDI regulation (OECD) - **posible gap**
- [ ] Monetary sovereignty (manual)

---

### TAREA 3.2: Scripts de Extracción para Nuevos Países
**Acción:** CREAR SCRIPTS ESPECÍFICOS
**Archivos NUEVOS:**
- `scripts/00_data_extraction/countries/nigeria_extraction.R`
- `scripts/00_data_extraction/countries/ethiopia_extraction.R`
- `scripts/00_data_extraction/countries/indonesia_expansion.R`

**Sin tocar:** Los scripts existentes de CH, SMC, ESR funcionan con filtros de países

**Estructura del script:**
```r
# nigeria_extraction.R
library(tidyverse)
library(WDI)

# Lista de indicadores WDI necesarios
indicators <- c(
  "NY.GDP.MKTP.CD",           # GDP
  "NE.EXP.GNFS.ZS",          # Exports % GDP
  "NV.IND.MANF.ZS",          # Manufacturing VA
  # ... resto de indicadores
)

# Extraer para Nigeria
nigeria_data <- WDI(
  country = "NG",
  indicator = indicators,
  start = 1995,
  end = 2023
)

# Exportar
write_csv(nigeria_data, "Data/raw/countries/nigeria_wdi_raw.csv")
```

---

### TAREA 3.3: Integrar Nuevos Países en MACRODATABASE V9
**Acción:** MODIFICAR SCRIPT DE CONSOLIDACIÓN
**Archivo a modificar:** `scripts/06_consolidate_MACRODATABASE_V9.R`

**Cambios necesarios:**
1. Agregar Nigeria, Etiopía, Indonesia a lista de países
2. Verificar que pipeline de cálculo funcione para nuevos países
3. Re-calcular PCA de SDI v2.0 con muestra expandida
4. Exportar MACRODATABASE V10

**⚠️ PRECAUCIÓN:**
- Backup de `MACRODATABASE_V9_OFFICIAL.csv` antes de modificar
- Verificar que países existentes no cambien sus valores
- Comparar rankings SDI antes/después de expansión

---

## 🔄 ORDEN DE EJECUCIÓN RECOMENDADO

### SESIÓN 1 (HOY): Vietnam SRO Data
1. ✅ Descargar manualmente UNDP mean years schooling
2. ✅ Descargar manualmente ILO informal employment
3. ✅ Crear script `01_vietnam_L3_L4.R`
4. ✅ Verificar integración con datos existentes

**Output:** `Vietnam_L3_L4_complete.csv` listo

---

### SESIÓN 2: SRO Backend
1. Crear `SROController.cs`
2. Crear `SROAnalysisAgent.cs`
3. Probar endpoints con Vietnam data
4. Conectar frontend

**Output:** SRO tab funcional con Vietnam

---

### SESIÓN 3: Auditoría Expansión
1. Verificar disponibilidad datos Nigeria
2. Verificar disponibilidad datos Etiopía/Indonesia
3. Crear matriz de completitud de datos
4. Decidir qué países agregar primero

**Output:** Plan de expansión con data availability confirmada

---

### SESIÓN 4: Expansión Países
1. Ejecutar scripts de extracción
2. Integrar en MACRODATABASE
3. Re-calcular índices
4. Validar resultados

**Output:** MACRODATABASE V10 con 45-48 países

---

## 🛡️ PRINCIPIOS DE SEGURIDAD

### ✅ HACER:
1. **Crear archivos nuevos** en vez de modificar existentes cuando sea posible
2. **Backup** antes de modificar MACRODATABASE V9
3. **Validar** que países existentes no cambien después de modificaciones
4. **Documentar** cada cambio en este documento

### ❌ NO HACER:
1. **NO modificar** scripts que calculan SDI/SMC/CH/ESR sin documentar cambios
2. **NO tocar** el backend API existente (controllers SDI, Network, Econometric)
3. **NO modificar** el frontend de tabs que funcionan bien (SDI Map, SMC Analysis)
4. **NO cambiar** estructura de MACRODATABASE V9 (columnas existentes)

---

## 📝 TRACKING DE PROGRESO

### Vietnam SRO (P9)
- [ ] UNDP data descargada
- [ ] ILO data descargada
- [ ] Script `01_vietnam_L3_L4.R` creado
- [ ] Output `Vietnam_L3_L4_complete.csv` verificado

### SRO Backend
- [ ] `SROController.cs` implementado
- [ ] `SROAnalysisAgent.cs` implementado
- [ ] Endpoints testeados
- [ ] Frontend conectado

### Expansión Países
- [ ] Auditoría Nigeria completada
- [ ] Auditoría Etiopía completada
- [ ] Scripts extracción creados
- [ ] MACRODATABASE V10 generada

---

**PRÓXIMO PASO INMEDIATO:** Descargar datos Vietnam (TAREA 1.1 y 1.2)
