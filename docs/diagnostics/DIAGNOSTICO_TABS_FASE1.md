# DIAGNÓSTICO TABS - FASE 1
**Fecha:** 26/03/2026

---

## ✅ TABS FUNCIONANDO

### 1. SDI Interactive Map (`sdi-map`)
- **Estado:** ✅ FUNCIONAL
- **Backend:** SDIController.cs - `/api/SDI/components`
- **Data:** MACRODATABASE_V9_OFFICIAL.csv
- **Mapas:** CARTO Dark Matter (post-rollback Tianditu)
- **Notas:** CH y ESR paneles funcionan correctamente

### 2. SMC Analysis (`smc-analysis`)
- **Estado:** ✅ FUNCIONAL
- **Backend:** SMCController.cs - `/api/SMC/components`
- **Data:** MACRODATABASE_V9_OFFICIAL.csv (42 países, 1996-2023)
- **Visualizaciones:** Mapas, componentes, rankings funcionan

---

## ❌ TABS CON PROBLEMAS

### 3. Network Analysis (`network`)
**Estado:** ❌ ROTO

**Problema principal:** Base de datos BACI no existe

**Detalles técnicos:**
- Backend: `NetworkController.cs` (líneas 433-436, 1585-1588, 1845-1848)
- Busca archivos en: `/Data/baci/raw/BACI_HS92_Y{year}_V202501.csv`
- Busca diccionario en: `/Data/baci/raw/diccionario_codigos_compl.csv`
- **Directorio `/Data/baci/` NO EXISTE**

**Endpoints afectados:**
- `/api/Network/build-cytoscape` (POST)
- `/api/Network/bilateral-trade` (GET)
- `/api/Network/regional-integration` (GET)

**Archivos BACI esperados:**
```
/Data/baci/raw/BACI_HS92_Y2023_V202501.csv
/Data/baci/raw/BACI_HS92_Y2022_V202501.csv
/Data/baci/raw/BACI_HS92_Y2021_V202501.csv
...
/Data/baci/raw/diccionario_codigos_compl.csv  (mapeo BACI code → ISO3)
```

**Solución requerida:**
1. **Opción A - Descargar datos BACI:**
   - Fuente: http://www.cepii.fr/CEPII/en/bdd_modele/bdd_modele_item.asp?id=37
   - Versión: BACI HS92 V202501
   - Años necesarios: 1995-2023 (según periodo SDI)
   - Tamaño estimado: ~15-20 GB completo
   - Tiempo: 3-4 hrs descarga + procesamiento

2. **Opción B - Usar datos alternativos:**
   - WITS (World Bank)
   - UN COMTRADE
   - Requiere script conversión a formato BACI

3. **Opción C - Deshabilitar temporalmente:**
   - Ocultar tab Network hasta tener datos
   - Mensaje error claro al usuario

---

### 4. Bilateral Trade (`bilateral-trade`)
**Estado:** ❌ ROTO

**Problema:** Depende de BACI (mismo que Network)

**Backend:**
- Endpoint: `/api/Network/bilateral-trade` (GET)
- Controller: `NetworkController.cs` líneas 1557-1735
- Usa mismo path BACI que Network

**Solución:** Igual que Network Analysis (necesita datos BACI)

---

### 5. AI Reports (`reports`)
**Estado:** ⚠️ PARCIAL - RAG DESACTUALIZADO

**Problema:** Sistema RAG necesita reconstrucción con 3 componentes

**Backend:**
- Controller: `ReportController.cs`
- Endpoints:
  - `/api/Report/generate` (POST)
  - `/api/Report/list` (GET)
  - `/api/Report/sources` (GET)
  - `/api/Report/{id}` (GET)
  - `/api/Report/{id}/download` (GET)

**RAG actual vs. RAG necesario:**

| Componente | Estado Actual | Estado Requerido |
|---|---|---|
| Teoría de la dependencia | ❓ Desconocido | ✅ Embeddings de papers + libro López |
| **Resultados data en cache** | ❌ NO EXISTE | ✅ **MUY IMPORTANTE** - embeddings de todos los resultados SDI/SMC calculados |
| RAGs por país | ❌ NO EXISTE | ✅ Embeddings específicos por país (Vietnam, China, etc.) |

**Componente 2 - "Resultados data en cache" (CRÍTICO):**
Este es el más importante según usuario. Debe incluir embeddings de:
- Rankings SDI v2.0 completos (30 países, 1996-2023)
- Rankings SMC completos (42 países, 1996-2023)
- Valores CH_index, ESR_v2 por país-año
- Dimensiones: CD, FD_adj, PD, TD, ND, DD_adj por país-año
- Trayectorias temporales (e.g., "China SDI: 0.711 en 1996 → 0.149 en 2023")
- Comparaciones regionales (BRICS, LATAM, Asia-Pacific)

**¿Dónde están estos datos?**
- MACRODATABASE_V9_OFFICIAL.csv (553 MB, 2,975 obs × 183 vars)
- reports/visualizations/ (22 PNG files, 300 DPI)
- Potencialmente: agregados calculados que deben generarse

**Solución requerida:**
1. Extraer de MACRODATABASE_V9 → JSON agregado con:
   - Rankings por año
   - Trayectorias por país
   - Estadísticas descriptivas
2. Crear embeddings Claude/OpenAI de ese JSON
3. Integrar con teoría dependencia + country profiles
4. Reconstruir RAG system completo

**Tiempo estimado:** 6-8 hrs

---

## ⏳ TABS NO EVALUADOS AÚN

### 6. Descriptive Statistics (`descriptive`)
**Estado:** ⏳ PENDIENTE DIAGNÓSTICO
- Backend: `DescriptiveController.cs`
- Endpoints: `/api/Descriptive/statistics`, `/correlations`

### 7. Correlation Analysis (`correlations`)
**Estado:** ⏳ PENDIENTE DIAGNÓSTICO
- Backend: `DescriptiveController.cs`
- Endpoint: `/api/Descriptive/correlations`

### 8. Econometric Analysis (`econometric`)
**Estado:** ⏳ PENDIENTE DIAGNÓSTICO
- Backend: `EconometricController.cs`
- Endpoints: OLS, Panel, GMM, IV-2SLS

---

## 🔄 CAMBIO REQUERIDO

### 9. SDI Components → SRO
**Estado:** ✅ FUNCIONA pero debe renombrarse

**Acción requerida:**
- Cambiar botón "SDI Components" → "SRO - Structural Research Observatory"
- Mantener funcionalidad actual (paneles CH/ESR)
- Frontend: línea 700 en dashboard-with-ai-reports.html
- Desarrollo completo SRO = FASE 4 (posterior)

---

## 📊 RESUMEN EJECUTIVO

| Tab | Estado | Problema | Prioridad |
|---|---|---|---|
| SDI Map | ✅ Funciona | Ninguno | - |
| SMC Analysis | ✅ Funciona | Ninguno | - |
| SDI Components | ✅ Funciona | Renombrar → SRO | Baja |
| Network Analysis | ❌ Roto | Falta BACI database | **Alta** |
| Bilateral Trade | ❌ Roto | Falta BACI database | **Alta** |
| AI Reports | ⚠️ Parcial | RAG desactualizado | **Crítica** |
| Descriptive Stats | ⏳ Sin evaluar | - | Media |
| Correlations | ⏳ Sin evaluar | - | Media |
| Econometric | ⏳ Sin evaluar | - | Media |

---

## 🎯 PLAN DE ACCIÓN INMEDIATA

### Prioridad 1: BACI Database (Network + Bilateral Trade)
**Decisión necesaria del usuario:**
- ¿Descargar BACI completo? (3-4 hrs, ~20 GB)
- ¿Usar datos alternativos? (requiere script conversión)
- ¿Deshabilitar tabs temporalmente?

### Prioridad 2: AI Reports RAG
**Tareas:**
1. Extraer datos SDI/SMC de MACRODATABASE_V9 → JSON
2. Crear embeddings "resultados en cache"
3. Integrar teoría + country profiles
4. Reconstruir RAG system

**Tiempo:** 6-8 hrs

### Prioridad 3: Diagnóstico tabs restantes
- Descriptive Statistics
- Correlations
- Econometric

**Tiempo:** 1-2 hrs

### Prioridad 4: Renombrar SDI Components → SRO
**Tiempo:** 5 minutos (cambio cosmético)

---

## 📁 ARCHIVOS RELACIONADOS

**Backend Controllers:**
- `/backend/ResearchAutomation.API/Controllers/NetworkController.cs`
- `/backend/ResearchAutomation.API/Controllers/ReportController.cs`
- `/backend/ResearchAutomation.API/Controllers/SDIController.cs`
- `/backend/ResearchAutomation.API/Controllers/SMCController.cs`

**Frontend:**
- `/frontend/public/dashboard-with-ai-reports.html`

**Data:**
- `/data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv` (553 MB)
- `/reports/visualizations/*.png` (22 archivos)
- `/Data/baci/raw/` ❌ NO EXISTE (necesita crearse)

**Modelos:**
- `/Models/Network/BACITradeFlow.cs`
- `/Core/Agents/NetworkAgents/BACIDataLoaderAgent.cs`
