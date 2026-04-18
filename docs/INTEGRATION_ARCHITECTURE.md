# Arquitectura de Integración de Datos: SDI-SMC-SRO

**Fecha:** 2026-04-03
**Estado:** Documentación de arquitectura escalable para análisis integrado

---

## 1. Estado Actual de los Datos

### 1.1 MACRODATABASE_V10_with_SRO.csv
**Ubicación:** `/data/processed/MACRODATABASE_V10/`

**Contenido:**
- ✅ **SDI_v2.0**: Datos completos para ~44 países (1995-2023)
- ✅ **SMC_index**: Datos completos para ~44 países (1995-2023)
- ⚠️ **Columnas SRO_\***: 200 columnas definidas pero **VACÍAS** (pendiente de carga)
  - SRO_L1_* (74 variables): Material Foundations
  - SRO_L2_* (46 variables): Transformation Capacity
  - SRO_L3_* (40 variables): Human Capital
  - SRO_L4_* (29 variables): Social Cohesion
  - SRO_Sup_* (11 variables): Supplementary Indicators

**Países con SDI+SMC completos (2010-2020):**
ARG, AUS, AUT, BEL, BRA, CAN, CHE, CHL, CHN, COL, CRI, DEU, DNK, DOM, ECU, ESP, FIN, FRA, GBR, GTM, HND, IDN, IND, IRL, ITA, JPN, KOR, MEX, MYS, NIC, NLD, NOR, NZL, PER, PRY, SLV, SWE, THA, URY, USA, VEN, VNM, ZAF

### 1.2 SRO_PANEL_3countries.csv
**Ubicación:** `/data/processed/SRO/`

**Contenido:**
- ✅ **Datos SRO granulares**: Variables detalladas (SP.DYN.LE00.IN, etc.)
- ✅ **Cobertura temporal**: 1960-2024 (según variable)
- ❌ **No tiene SDI/SMC**

**Países disponibles:**
- VNM (Vietnam)
- IDN (Indonesia)
- MYS (Malaysia)

**Variables ejemplo:**
- SP.DYN.LE00.IN (Life Expectancy)
- SN.ITK.DEFC.ZS (Malnutrition)
- EG.ELC.ACCS.ZS (Electricity Access)
- IT.NET.USER.ZS (Internet Penetration)
- SE.TER.ENRR (Tertiary Education)
- SL.UEM.TOTL.ZS (Unemployment)

---

## 2. Arquitectura de Tabs del Dashboard

### 2.1 SRO Observatory Tab
**Estado:** ✅ FUNCIONA PERFECTAMENTE - NO TOCAR

**Fuente de datos:** SRO_PANEL_3countries.csv
**Endpoint:** `/api/SRO/timeseries/{country}/{variable}`
**Controller:** SROController.cs
**Países:** VNM, IDN, MYS (3 países)

**Propósito:**
Análisis profundo y detallado de indicadores SRO con:
- Selección por dimensiones (L1-L4, Sup)
- Selección por categorías (Food Security, Health, etc.)
- Variables granulares de World Bank, FAO, etc.
- Visualizaciones específicas de SRO

**NO MODIFICAR:** Este tab funciona correctamente y es independiente.

---

### 2.2 Integrated Development Analysis Tab
**Estado:** 🔧 EN DESARROLLO - REQUIERE AJUSTES

**Propósito:**
Análisis triádico SDI-SMC-SRO para identificar patrones de transformación estructural y desarrollo.

#### Arquitectura Actual (2026-04-03):

```
┌─────────────────────────────────────────────────────┐
│ Fuentes de Datos (Estado Actual)                    │
├─────────────────────────────────────────────────────┤
│ SDI: MACRODATABASE (44 países)                      │
│      POST /api/Descriptive/statistics               │
│      Variable: "SDI_v2.0"                           │
│                                                      │
│ SMC: MACRODATABASE (44 países)                      │
│      POST /api/Descriptive/statistics               │
│      Variable: "SMC_index"                          │
│                                                      │
│ SRO: SRO_PANEL (3 países: VNM, IDN, MYS)           │
│      GET /api/SRO/timeseries/{country}/{variable}   │
│      Variables: SP.DYN.LE00.IN, etc.                │
└─────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────┐
│ Intersección de Datos (2010-2020)                   │
├─────────────────────────────────────────────────────┤
│ País con datos completos SDI+SMC+SRO:               │
│   • MYS (Malaysia) ✅                                │
│                                                      │
│ Países con SDI+SMC pero SIN SRO (todavía):          │
│   • VNM (tiene SRO pero SDI/SMC = NA) ⚠️            │
│   • IDN (tiene SRO pero SDI/SMC = NA) ⚠️            │
│   • ARG, BRA, CHN, etc. (43 países más) ⏳          │
└─────────────────────────────────────────────────────┘
```

#### Visualizaciones Implementadas:
1. **Phase Diagram**: SDI vs SMC con SRO como codificación de color
2. **3D Scatter**: Espacio tridimensional SDI-SMC-SRO
3. **Temporal Trajectories**: Trayectorias de desarrollo en el tiempo
4. **Correlation Matrix**: Relaciones estadísticas cruzadas
5. **Value Distributions**: Distribuciones (violin plots)
6. **Temporal Evolution**: Evolución temporal de las tres dimensiones

---

### 2.3 Network Analysis & Bilateral Trade Tabs
**Estado:** ✅ FUNCIONAN - NO TOCAR

**Fuente de datos:** BACI u otras bases de comercio
**Propósito:** Análisis de redes comerciales independiente de SDI/SMC/SRO

---

## 3. Arquitectura Futura (Escalable)

### Cuando se carguen datos SRO en MACRODATABASE:

```
┌─────────────────────────────────────────────────────┐
│ ARQUITECTURA FUTURA (Post-carga SRO)                │
├─────────────────────────────────────────────────────┤
│ TODAS las variables desde MACRODATABASE:            │
│                                                      │
│ SDI: POST /api/Descriptive/statistics               │
│      Variable: "SDI_v2.0"                           │
│                                                      │
│ SMC: POST /api/Descriptive/statistics               │
│      Variable: "SMC_index"                          │
│                                                      │
│ SRO: POST /api/Descriptive/statistics               │
│      Variables: "SRO_L1_Health_System_SP.DYN.LE00.IN" │
│                 "SRO_L2_Energy_EG.ELC.ACCS.ZS"      │
│                 "SRO_L3_Education_SE.TER.ENRR"      │
│                 ... (200+ variables SRO)            │
│                                                      │
│ ✅ VENTAJAS:                                         │
│   • Misma fuente = datos alineados                  │
│   • ~44 países disponibles                          │
│   • Series temporales consistentes                  │
│   • Un solo endpoint para todo                      │
└─────────────────────────────────────────────────────┘
```

### Cambios Necesarios (cuando llegue el momento):

**Frontend (dashboard-with-integration.html):**
```javascript
// CAMBIO MÍNIMO: Solo actualizar la función fetchSROData()

// ANTES (actual):
async function fetchSROData(countries, startYear, endYear, dimension) {
    const response = await fetch(`${API_URL}/SRO/timeseries/${country}/${dimension}?...`);
    // ...
}

// DESPUÉS (futuro):
async function fetchSROData(countries, startYear, endYear, dimension) {
    const response = await fetch(`${API_URL}/Descriptive/statistics`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
            Countries: countries,
            Variable: `SRO_L1_Health_System_${dimension}`, // Mapeo de dimension a columna
            StartYear: startYear,
            EndYear: endYear
        })
    });
    // ...
}
```

**No se requieren cambios en backend** - el endpoint `/api/Descriptive/statistics` ya está listo.

---

## 4. Plan de Migración

### Paso 1: Cargar datos SRO en MACRODATABASE ⏳
**Responsable:** Usuario
**Acción:** Poblar las 200 columnas SRO_* con datos reales

**Estructura esperada:**
```csv
pais,year,iso3,...,SDI_v2.0,SMC_index,SRO_L1_Health_System_SP.DYN.LE00.IN,...
Argentina,2010,ARG,...,0.726,0.325,75.3,...
Brazil,2010,BRA,...,0.612,0.283,73.5,...
...
```

### Paso 2: Actualizar frontend del tab Integration ⏳
**Responsable:** Desarrollador
**Acción:** Modificar `fetchSROData()` para usar endpoint Descriptive/statistics

**Estimación:** 30 minutos
**Riesgo:** Bajo (cambio localizado)

### Paso 3: Actualizar selector de variables SRO ⏳
**Acción:** Cambiar de códigos individuales (SP.DYN.LE00.IN) a columnas agregadas (SRO_L1_Health_System)

### Paso 4: Testing completo ⏳
**Verificar:**
- [ ] Datos se cargan correctamente para los 44 países
- [ ] Phase diagrams funcionan
- [ ] 3D scatter funciona
- [ ] Todas las visualizaciones renderizan correctamente
- [ ] Performance aceptable con 44 países

---

## 5. Decisiones de Diseño

### 5.1 ¿Por qué dos fuentes de datos SRO?

**SRO Observatory (SRO_PANEL):**
- Análisis profundo y detallado
- Variables individuales granulares
- Ideal para exploración de dimensiones específicas
- Limitado a 3 países piloto

**Integration Analysis (MACRODATABASE - futuro):**
- Análisis comparativo masivo
- Datos integrados y alineados con SDI/SMC
- Ideal para análisis estructural
- Escalable a 44+ países

### 5.2 ¿Por qué no fusionar ahora?

**Razones técnicas:**
1. Los datos SRO en MACRODATABASE están vacíos
2. VNM e IDN tienen SRO pero no SDI/SMC
3. Solo MYS tiene intersección completa actualmente

**Razones estratégicas:**
1. SRO Observatory ya funciona perfectamente
2. No romper funcionalidad existente
3. Arquitectura escalable lista para cuando lleguen los datos

---

## 6. Estado de Endpoints del Backend

### Endpoints Activos:

#### Descriptive Statistics
```
POST /api/Descriptive/statistics
Body: {
  "Countries": ["ARG", "BRA", ...],
  "Variable": "SDI_v2.0",  // o "SMC_index", o "SRO_L1_*" (futuro)
  "StartYear": 2010,
  "EndYear": 2020
}
```
**Estado:** ✅ Funcional
**Uso:** SDI, SMC (ahora), SRO (futuro)

#### SRO Time Series
```
GET /api/SRO/timeseries/{country}/{variable}?startYear=2010&endYear=2020
```
**Estado:** ✅ Funcional
**Uso:** SRO Observatory, Integration (temporal)
**Limitación:** Solo VNM, IDN, MYS

#### SDI Components
```
GET /api/SDI/components?countries=ARG&startYear=2010&endYear=2020
```
**Estado:** ✅ Funcional
**Limitación:** Solo devuelve año 2023 (no es temporal)
**Uso:** NO usar para integration analysis

#### SMC Components
```
GET /api/SMC/components?countries=ARG&startYear=2010&endYear=2020
```
**Estado:** ✅ Funcional
**Limitación:** Solo devuelve año 2023 (no es temporal)
**Uso:** NO usar para integration analysis

---

## 7. Checklist de Implementación

### Ahora (Estado Actual) ✅
- [x] SRO Observatory funciona con 3 países
- [x] Integration Analysis tiene estructura básica
- [x] Solo MYS disponible para análisis completo
- [x] Mensaje informativo correcto en UI
- [x] D3.js incluido para visualizaciones
- [x] Todas las funciones de visualización implementadas

### Cuando lleguen datos SRO (Futuro) ⏳
- [ ] Actualizar `fetchSROData()` en frontend
- [ ] Mapear variables SRO individuales a columnas agregadas
- [ ] Actualizar selector de países (todos los 44)
- [ ] Actualizar selector de variables SRO
- [ ] Testing completo con 44 países
- [ ] Actualizar mensajes informativos
- [ ] Verificar performance con datasets grandes

---

## 8. Notas Importantes

### NO TOCAR:
1. ❌ Backend controllers (funcionan correctamente)
2. ❌ SRO Observatory tab (funciona perfectamente)
3. ❌ Network/Bilateral Trade tabs
4. ❌ Archivos de datos

### MODIFICAR SOLO:
1. ✅ Frontend del tab Integration (solo fetchSROData cuando lleguen datos)
2. ✅ Selectores de países/variables en UI
3. ✅ Mensajes informativos

### PRINCIPIOS:
- **No romper funcionalidad existente**
- **Escalabilidad prioritaria**
- **Cambios mínimos e incrementales**
- **Documentación clara de decisiones**

---

## 9. Contacto y Mantenimiento

**Documentado por:** Claude (Anthropic)
**Fecha:** 2026-04-03
**Próxima revisión:** Cuando se carguen datos SRO en MACRODATABASE

**Preguntas:**
- ¿Cuándo estarán disponibles los datos SRO en MACRODATABASE?
- ¿Qué países serán prioritarios para la carga?
- ¿Habrá diferencias metodológicas entre SRO_PANEL y columnas SRO_* de MACRODATABASE?

---

**FIN DEL DOCUMENTO**
