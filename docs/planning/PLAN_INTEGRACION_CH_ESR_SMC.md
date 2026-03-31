# PLAN DE INTEGRACIÓN: CH, ESR, SMC
## Sesión 24-03-26 - Estructura Corregida

---

## 🎯 ESTRUCTURA CORRECTA

### ❌ NO HACER: Tabs Separados para CH y ESR
### ✅ SÍ HACER: Integración en Indicadores Existentes

---

## 📊 COMPONENTES DISPONIBLES EN V9

### Currency Hierarchy (CH) - 6 componentes
```
CH_index                # Índice agregado de jerarquía monetaria
CH_fc_debt_inverted     # Deuda en moneda extranjera (invertida, ↑ mejor)
CH_fc_debt_ratio        # Ratio deuda moneda extranjera
CH_sdr_weight           # Peso en SDR del FMI
CH_swap_access          # Acceso a swap lines del Fed
CH_fx_reserves          # Reservas FX como % PIB
```

**Relación:** CH modula FD → `FD_adj_v2 = f(FD_calc, CH_index)`

### Social Reproduction (ESR) - 7 componentes
```
ESR_v2                  # Índice agregado de reproducción social
ESR_life_exp            # Esperanza de vida (años)
ESR_life_exp_norm       # Esperanza de vida normalizada
ESR_education_norm      # Educación normalizada (años esperados)
ESR_flfp_norm           # Female labor force participation (normalizada)
ESR_mmr_norm            # Maternal mortality ratio (normalizada, invertida)
ESR_food_norm           # Food sovereignty (normalizada)
```

**Relación:** ESR modula DD → `DD_adj_v2 = f(DD_calc, ESR_v2)`

### State Mediating Capacity (SMC) - 7 componentes
```
SMC_index               # Índice agregado de capacidad estatal
SMC_mva                 # Manufacturing value added (% PIB)
SMC_gfcf_public         # Public gross fixed capital formation (% PIB)
SMC_kaopen              # Capital account openness (Chinn-Ito index)
SMC_cbi                 # Central bank independence (Cukierman index)
SMC_fdi_regulation      # FDI regulation index (OECD)
SMC_monetary_sov        # Monetary sovereignty composite
```

**Relación:** SMC es **independiente** - mide capacidad institucional del estado

---

## 🏗️ IMPLEMENTACIÓN

### 1. Integrar CH en Análisis de FD

**Ubicación:** Tab "SDI Components" (existente)

**Comportamiento:**
- Cuando usuario selecciona `FD` o `FD_adj_v2` en el selector
- Mostrar panel adicional con análisis de Currency Hierarchy:
  - Heatmap de 6 componentes CH por país
  - Gráfico que muestra cómo CH modula FD
  - Explicación metodológica: "FD_adj_v2 = FD ajustado por posición en jerarquía monetaria"

**Visualizaciones:**
1. **Heatmap CH:** 6 componentes × top 20 países
2. **Scatter plot:** CH_index vs FD_adj_v2 (mostrar correlación inversa)
3. **Ranking:** Top 10 países con mayor/menor CH_index

**Backend:** ✅ Ya existe en SDIController
- `CH_index`, `CH_fc_debt_inverted`, etc. ya están en MACRODATABASE_V9
- Solo necesitamos agregarlos al `ComponentColumns` dictionary

### 2. Integrar ESR en Análisis de DD

**Ubicación:** Tab "SDI Components" (existente)

**Comportamiento:**
- Cuando usuario selecciona `DD` o `DD_adj_v2` en el selector
- Mostrar panel adicional con análisis de Social Reproduction:
  - Heatmap de 7 componentes ESR por país
  - Gráfico que muestra cómo ESR modula DD
  - Explicación metodológica: "DD_adj_v2 = DD ajustado por capacidad de reproducción social"

**Visualizaciones:**
1. **Heatmap ESR:** 7 componentes × top 20 países
2. **Scatter plot:** ESR_v2 vs DD_adj_v2 (mostrar interacción)
3. **Ranking:** Top 10 países con mayor/menor ESR_v2

**Backend:** ✅ Ya existe en SDIController
- `ESR_v2`, `ESR_life_exp_norm`, etc. ya están en MACRODATABASE_V9
- Solo necesitamos agregarlos al `ComponentColumns` dictionary

### 3. Crear Tab SMC Independiente

**Ubicación:** Nuevo tab en dashboard

**UI Design:**
```html
<div class="tab-pane fade" id="smc-tab">
    <div class="card gradient-bg-blue">
        <div class="card-header">
            <h5><i class="fas fa-landmark"></i> State Mediating Capacity (SMC)</h5>
            <p>Institutional capacity of the state to mediate economic processes</p>
        </div>
        <div class="card-body">
            <!-- Year selector -->
            <!-- SMC Map: Choropleth of SMC_index -->
            <!-- SMC Components Heatmap: 7 components × countries -->
            <!-- SMC Ranking Table -->
            <!-- Component Details Section -->
        </div>
    </div>
</div>
```

**Visualizaciones:**
1. **Mapa Coroplético:** SMC_index por país
2. **Heatmap:** 7 componentes SMC × top 20 países
3. **Radar Chart:** Perfil SMC de países seleccionados
4. **Ranking Table:** Ordenado por SMC_index

**Backend:**
- Crear endpoint `/api/SMC/components?year=2023`
- Similar estructura a `/api/SDI/components`
- Retornar 7 componentes SMC por país

---

## 📝 TAREAS TÉCNICAS

### Tarea 1: Actualizar Backend - SDIController
```csharp
// Agregar a ComponentColumns dictionary (línea 24)
private static readonly Dictionary<string, string> ComponentColumns = new()
{
    // ... existing components ...

    // Currency Hierarchy (CH) - modula FD
    { "CH_index", "CH_index" },
    { "CH_fc_debt_inverted", "CH_fc_debt_inverted" },
    { "CH_fc_debt_ratio", "CH_fc_debt_ratio" },
    { "CH_sdr_weight", "CH_sdr_weight" },
    { "CH_swap_access", "CH_swap_access" },
    { "CH_fx_reserves", "CH_fx_reserves" },

    // Social Reproduction (ESR) - modula DD
    { "ESR_v2", "ESR_v2" },
    { "ESR_life_exp", "ESR_life_exp" },
    { "ESR_life_exp_norm", "ESR_life_exp_norm" },
    { "ESR_education_norm", "ESR_education_norm" },
    { "ESR_flfp_norm", "ESR_flfp_norm" },
    { "ESR_mmr_norm", "ESR_mmr_norm" },
    { "ESR_food_norm", "ESR_food_norm" }
};
```

### Tarea 2: Actualizar DTO - SDIComponentsResponse
Agregar propiedades para CH y ESR en `CountrySDIComponents` class

### Tarea 3: Crear SMCController
Nuevo controlador con endpoint `/api/SMC/components` similar a SDIController

### Tarea 4: Frontend - Integrar CH en FD
Detectar cuando `componentSelect` cambia a FD o FD_adj_v2:
```javascript
document.getElementById('componentSelect').addEventListener('change', (e) => {
    const selected = e.target.value;

    if (selected === 'FD' || selected === 'FD_adj_v2') {
        // Mostrar panel CH
        showCHAnalysis();
    } else {
        // Ocultar panel CH
        hideCHAnalysis();
    }
});
```

### Tarea 5: Frontend - Integrar ESR en DD
Similar a Tarea 4, pero para DD/DD_adj_v2

### Tarea 6: Frontend - Crear Tab SMC
Nuevo tab con visualizaciones completas de SMC

---

## 🎨 DISEÑO UI

### Paleta de Colores

**Currency Hierarchy (CH):**
- Color: Dorado/Naranja `#f59e0b` (representa moneda/oro)
- Gradient: `linear-gradient(135deg, #f59e0b 0%, #d97706 100%)`
- Icono: `fas fa-coins`

**Social Reproduction (ESR):**
- Color: Verde `#10b981` (representa vida/salud)
- Gradient: `linear-gradient(135deg, #10b981 0%, #059669 100%)`
- Icono: `fas fa-heartbeat`

**State Mediating Capacity (SMC):**
- Color: Azul `#3b82f6` (representa instituciones)
- Gradient: `linear-gradient(135deg, #3b82f6 0%, #2563eb 100%)`
- Icono: `fas fa-landmark`

---

## 📐 LAYOUT PROPUESTO

### Tab "SDI Components" (Mejorado)

```
┌─────────────────────────────────────────────────────────────┐
│ SDI Components                                              │
├─────────────────────────────────────────────────────────────┤
│ Year: [2023 ▼]  Component: [FD - Financial Dependency ▼]   │
├─────────────────────────────────────────────────────────────┤
│                                                             │
│ [HEATMAP: FD por país]                                     │
│                                                             │
├─────────────────────────────────────────────────────────────┤
│ 💰 Currency Hierarchy Analysis (Modulates FD)              │
├─────────────────────────────────────────────────────────────┤
│                                                             │
│ [HEATMAP: 6 componentes CH × países]                       │
│                                                             │
│ [SCATTER: CH_index vs FD_adj_v2]                          │
│                                                             │
│ Methodology: FD_adj_v2 adjusts financial dependency by...  │
└─────────────────────────────────────────────────────────────┘
```

### Nuevo Tab "SMC"

```
┌─────────────────────────────────────────────────────────────┐
│ 🏛️ State Mediating Capacity (SMC)                          │
├─────────────────────────────────────────────────────────────┤
│ Year: [2023 ▼]                                             │
├─────────────────────────────────────────────────────────────┤
│                                                             │
│ [CHOROPLETH MAP: SMC_index]                                │
│                                                             │
├─────────────────────────────────────────────────────────────┤
│ SMC Components                                              │
├─────────────────────────────────────────────────────────────┤
│                                                             │
│ [HEATMAP: 7 componentes × países]                         │
│                                                             │
│ [RADAR CHART: Country profiles]                           │
│                                                             │
│ [RANKING TABLE]                                            │
└─────────────────────────────────────────────────────────────┘
```

---

## ✅ ORDEN DE IMPLEMENTACIÓN

1. **Backend:** Agregar CH y ESR a SDIController (15 min)
2. **Backend:** Crear SMCController (30 min)
3. **Frontend:** Integrar CH en análisis de FD (45 min)
4. **Frontend:** Integrar ESR en análisis de DD (45 min)
5. **Frontend:** Crear tab SMC completo (1.5 hrs)
6. **Testing:** Probar todas las funcionalidades (30 min)

**Tiempo total estimado:** ~4 horas

---

## 📌 NOTAS METODOLÓGICAS

### Relación FD - CH
- **FD_calc:** Dependencia financiera "bruta" (flujos de capital, deuda externa)
- **CH_index:** Posición en jerarquía monetaria global
- **FD_adj_v2:** FD modulada por CH
  - Países con **alto CH** (USD, EUR): FD tiene menor impacto
  - Países con **bajo CH** (monedas periféricas): FD tiene mayor impacto

### Relación DD - ESR
- **DD_calc:** Dependencia distributiva "bruta" (extracción de excedente)
- **ESR_v2:** Capacidad de reproducción social
- **DD_adj_v2:** DD modulada por ESR
  - Países con **alto ESR**: Pueden sostener mayor extracción
  - Países con **bajo ESR**: DD tiene impacto más severo

### SMC Independiente
SMC mide capacidad institucional del estado para:
- Regular flujos de capital (kaopen)
- Mantener independencia monetaria (cbi, monetary_sov)
- Promover industrialización (mva)
- Invertir en infraestructura (gfcf_public)

---

**Documento creado:** 2026-03-24 01:30
**Próximo paso:** Comenzar implementación backend
