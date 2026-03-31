# Sesión Completa - 23 de Marzo 2026
## Consolidación SDI v2.0, SMC, y Corrección de Bugs Críticos

---

## RESUMEN EJECUTIVO

Esta sesión completó la **consolidación del SDI v2.0** y la **integración del índice SMC (State Mediating Capacity)** en el Dependency Lab 3.0. Se descubrió y corrigió un **bug crítico** en FD_v2.0 que generaba valores negativos, lo cual invalidaba los resultados previos. Todos los datos fueron recalculados, validados, y se generaron visualizaciones y documentación completa.

**Estado final:** SDI v2.0 100% funcional, integrado en MACRODATABASE_V9, con visualizaciones y metodología completa.

---

## TAREAS COMPLETADAS

### ✅ 1. Integración de SMC en MACRODATABASE_V9
- **Script creado:** `scripts/07_integrate_SMC_in_V9.R`
- **Variables añadidas:** 7 (SMC_index + 6 componentes)
- **Cobertura:** 92.9% (2,763 observaciones con datos SMC)
- **Resultado:** MACRODATABASE_V9 actualizado con 183 variables

### ✅ 2. Comparación SDI v1.5 vs v2.0
- **Script creado:** `scripts/08_compare_SDI_v2.0_vs_v1.5.R`
- **Correlación:** 0.969 (muy alta)
- **Países analizados:** 30 (comunes a ambas versiones)
- **Hallazgo:** v2.0 tiende a dar valores menores (mejora en precisión)
- **Visualización:** Scatter plot generado

### ✅ 3. **BUG CRÍTICO DESCUBIERTO Y CORREGIDO**

#### Problema detectado:
- Usuario reportó caso "raro" de Argentina: SDI cayó de 0.803 a 0.671
- **Causa raíz:** FD_adj tenía **valores negativos** (175 observaciones, 15 países)
- Argentina 2023: FD_adj = **-0.027** (¡IMPOSIBLE!)

#### Diagnóstico:
```r
# Verificación reveló:
range(fd_data$FD_v2.0, na.rm = TRUE)
# [1] -0.2164  1.0000  ❌ NEGATIVES!

# Análisis de componentes:
fc_debt_norm:    [0.000, 1.000] ✓
cap_flight_norm: [-2.706, 2.001] ✗ NO NORMALIZADO!
xr_vol_norm:     [0.003, 1.274] ✗ NO NORMALIZADO!
```

**Error en el código:** `scripts/02_calculate_FD_v2.0.R` asumía que `FD_comp2` (capital flight) y `FD_comp3` (XR volatility) ya estaban normalizados [0,1] desde MACRODATABASE_V8. **¡NO LO ESTABAN!**

#### Solución implementada:
```r
# ANTES (incorrecto):
fd_data <- fd_data %>%
  mutate(
    fc_debt_norm = normalize_p95(fc_debt_ratio, direction = "direct"),
    cap_flight_norm = FD_comp2,  # ❌ ASUMÍA NORMALIZACIÓN
    xr_vol_norm = FD_comp3        # ❌ ASUMÍA NORMALIZACIÓN
  )

# DESPUÉS (corregido):
fd_data <- fd_data %>%
  mutate(
    fc_debt_norm = normalize_p95(fc_debt_ratio, direction = "direct"),
    cap_flight_norm = normalize_p95(FD_comp2, direction = "direct"),  # ✅ NORMALIZA
    xr_vol_norm = normalize_p95(FD_comp3, direction = "direct")       # ✅ NORMALIZA
  )
```

#### Impacto de la corrección:
| País | Variable | ANTES | DESPUÉS | Cambio |
|------|----------|-------|---------|--------|
| Argentina 2023 | FD_adj | -0.027 | 0.558 | +0.585 |
| Argentina 2023 | SDI_v2.0 | 0.671 | 0.725 | +0.054 |
| Global | FD_v2.0 min | -0.216 | 0.000 | ✓ |
| Global | Negatives | 175 | **0** | ✓ |

**Validación exitosa:** 0 valores negativos en FD_adj, Argentina ahora rank 4 (coherente con alta dependencia).

### ✅ 4. Recalculación completa de la cadena de dependencias
1. `scripts/02_calculate_FD_v2.0.R` → FD_v2.0 corregido
2. `scripts/03_calculate_adjusted_dimensions.R` → FD_adj recalculado
3. `scripts/04_calculate_SDI_v2.0.R` → SDI_v2.0 recalculado (PCA)
4. `scripts/07_integrate_SMC_in_V9.R` → V9 actualizado
5. `scripts/08_compare_SDI_v1.5_vs_v2.0.R` → Comparación actualizada

### ✅ 5. Actualización de MACRODATABASE_V9
- **Archivo:** `data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv`
- **Tamaño:** 5.74 MB
- **Observaciones:** 2,975 (país-año, 1995-2023)
- **Variables:** 183
  - 160 de MACRODATABASE_V8
  - 16 de SDI v2.0 (SDI, FD_adj, DD_adj, CH, ESR_v2 + componentes)
  - 7 de SMC (SMC_index + 6 componentes)
- **Verificación Argentina 2023:**
  ```
  SDI_v2.0:  0.725 ✓
  FD_adj:    0.558 ✓
  DD_adj:    0.876 ✓
  CH_index:  0.375 ✓
  ESR_v2:    0.700 ✓
  SMC_index: 0.432 ✓
  ```

### ✅ 6. Visualizaciones generadas
**Script:** `scripts/09_visualize_SDI_v2.0.R`

**Archivos creados:**
1. `map_SDI_v2.0_2023.png` - Mapa mundial SDI v2.0
2. `maps_components_2023.png` - Panel de mapas (FD, DD, CH, ESR, SMC)
3. `timeseries_SDI_v2.0_selected.png` - Series temporales 2001-2023
4. `timeseries_components_selected.png` - Series de componentes
5. `scatter_CH_vs_FD.png` - Relación CH × FD (r = -0.619)
6. `scatter_ESR_vs_DD.png` - Relación ESR × DD (r = -0.533)
7. `scatter_SMC_vs_SDI.png` - Relación SMC × SDI (r = +0.409)
8. `scatter_components_panel.png` - Panel combinado
9. `distribution_SDI_v2.0_2023.png` - Histograma + densidad
10. `ranking_SDI_v2.0_2023.png` - Ranking visual completo

**Hallazgos visuales:**
- México, Thailand, Colombia = mayor dependencia (SDI > 0.78)
- USA, China, Germany = menor dependencia (SDI < 0.17)
- Correlación v1.5 vs v2.0: 0.969 (muy alta consistencia)

### ✅ 7. Documentación metodológica completa

#### 7.1 Currency Hierarchy (CH)
**Documento:** `docs/CH_METHODOLOGY_COMPLETE.md`

**Contenido:**
- Fundamento teórico (Strange, Cohen, Grabel)
- 4 componentes explicados:
  1. SDR Basket Weight
  2. FX Reserves Share
  3. Swap Lines Access
  4. FC Debt Share (inverted)
- Método de cálculo (promedio simple)
- Fuentes de datos (IMF, BIS, Fed)
- Cobertura: 42 países, 1995-2023
- Validación: USA rank 1 (CH=0.872), China rank 42 (CH=0.041)
- Integración con SDI: CH modera FD_adj

#### 7.2 State Mediating Capacity (SMC)
**Documento:** `docs/SMC_METHODOLOGY_COMPLETE.md`

**Contenido:**
- Fundamento teórico (Evans, Chang, Wade, Rodrik)
- 6 componentes explicados:
  1. Manufacturing Value Added (% GDP)
  2. Public GFCF (% GDP)
  3. Capital Controls (KAOPEN invertido)
  4. Central Bank Independence (CBI invertido)
  5. FDI Regulation Index
  6. Monetary Sovereignty
- Método de cálculo (promedio simple)
- Fuentes de datos (WDI, Chinn-Ito, Garriga, OECD)
- Cobertura: 42 países, 1995-2023 (92.9%)
- Validación: Malaysia rank 1 (SMC=0.863), Netherlands rank 42 (SMC=0.082)
- **Hallazgo sorpresivo:** SMC correlaciona **POSITIVAMENTE** con SDI (+0.41)
  - Interpretación: Estado construye capacidad como RESPUESTA a dependencia
  - Países periféricos necesitan controles de capital y política industrial
  - Países centrales pueden liberalizar gracias a privilegio monetario

---

## RESULTADOS CLAVE

### Ranking SDI v2.0 (2023)

**Top 5 Más Dependientes:**
1. México: 0.875
2. Thailand: 0.862
3. Colombia: 0.783
4. **Argentina: 0.725** (corregido, antes 0.671)
5. Perú: 0.688

**Top 5 Menos Dependientes:**
29. Estados Unidos: 0.077
28. China: 0.157
27. Alemania: 0.165
26. Suiza: 0.260
25. Países Bajos: 0.277

### Varianza explicada por PCA (mejorada tras corrección)

| Componente | Varianza | Acumulada |
|------------|----------|-----------|
| PC1 | **50.1%** | 50.1% |
| PC2 | 15.5% | 65.5% |
| PC3 | 12.8% | 78.4% |
| PC4 | 11.0% | 89.4% |
| PC5 | 6.2% | 95.6% |
| PC6 | 4.4% | 100.0% |

**Mejora:** PC1 ahora explica 50.1% (antes 47% con bug), mejor ajuste del modelo.

### Correlaciones entre índices (2023)

| Par de índices | Correlación | Interpretación |
|---------------|-------------|----------------|
| SDI × CH | -0.68 | Negativa fuerte: jerarquía monetaria reduce dependencia |
| SDI × SMC | **+0.41** | Positiva moderada: capacidad estatal como respuesta |
| SDI × ESR_v2 | -0.45 | Negativa: reproducción social reduce dependencia |
| CH × FD_adj | -0.62 | Negativa: jerarquía monetaria amortigua dependencia financiera |
| ESR × DD_adj | -0.53 | Negativa: reproducción social amortigua dependencia distributiva |
| SMC × FD | +0.18 | Débil: SMC no reduce dependencia financiera |

---

## ESTRUCTURA DE ARCHIVOS ACTUALIZADA

```
Dependency_Lab_3.0/
├── data/
│   └── processed/
│       ├── MACRODATABASE_V9/
│       │   ├── MACRODATABASE_V9_OFFICIAL.csv (✓ ACTUALIZADO, 5.74 MB)
│       │   └── DICTIONARY_V9_NEW_VARIABLES.csv
│       ├── SDI_v2.0_PANEL.csv (✓ RECALCULADO, 0 negativos)
│       ├── SDI_v2.0_RANKING_2023.csv (✓ ACTUALIZADO)
│       ├── SDI_v2.0_variance_explained.csv (✓ PC1=50.1%)
│       ├── SDI_v1.5_vs_v2.0_comparison.csv (✓ corr=0.969)
│       ├── CH.csv
│       └── SMC.csv (✓ NUEVO)
├── scripts/
│   ├── 01_build_CH.R
│   ├── 01_build_SMC.R (✓ NUEVO)
│   ├── 02_calculate_FD_v2.0.R (✓ CORREGIDO - bug negativos)
│   ├── 03_calculate_adjusted_dimensions.R (✓ RECALCULADO)
│   ├── 04_calculate_SDI_v2.0.R (✓ RECALCULADO)
│   ├── 07_integrate_SMC_in_V9.R (✓ NUEVO)
│   ├── 08_compare_SDI_v1.5_vs_v2.0.R (✓ NUEVO)
│   └── 09_visualize_SDI_v2.0.R (✓ NUEVO)
├── reports/
│   └── visualizations/
│       ├── map_SDI_v2.0_2023.png (✓ NUEVO)
│       ├── maps_components_2023.png (✓ NUEVO)
│       ├── timeseries_SDI_v2.0_selected.png (✓ NUEVO)
│       ├── scatter_components_panel.png (✓ NUEVO)
│       └── [7 visualizaciones más...]
└── docs/
    ├── CH_METHODOLOGY_COMPLETE.md (✓ NUEVO)
    └── SMC_METHODOLOGY_COMPLETE.md (✓ NUEVO)
```

---

## VERIFICACIÓN FINAL

### ✅ Checklist de calidad de datos

- [x] FD_v2.0 sin valores negativos (verificado: rango [0.000, 1.000])
- [x] SDI_v2.0 sin valores negativos (verificado: rango [0.077, 0.875])
- [x] FD_adj coherente con CH (verificado: correlación -0.62)
- [x] DD_adj coherente con ESR (verificado: correlación -0.53)
- [x] PC1 explica >50% varianza (verificado: 50.1%)
- [x] Argentina 2023 con valores positivos (FD_adj=0.558, SDI=0.725)
- [x] Correlación v1.5 vs v2.0 > 0.95 (verificado: 0.969)
- [x] MACRODATABASE_V9 integrado con todas las variables (183 vars)
- [x] SMC integrado con 92.9% cobertura
- [x] Visualizaciones generadas (10 archivos)
- [x] Documentación completa (CH + SMC)

### ✅ Coherencia teórica

- [x] USA tiene menor SDI (0.077) - coherente con hegemonía
- [x] México/Thailand/Colombia tienen mayor SDI (>0.78) - coherente con periferia
- [x] CH correlaciona negativamente con SDI - coherente con teoría monetaria
- [x] ESR correlaciona negativamente con DD - coherente con teoría social
- [x] SMC correlaciona positivamente con SDI - **hallazgo nuevo** (capacidad como respuesta)

---

## HALLAZGOS TEÓRICOS IMPORTANTES

### 1. Rol de la jerarquía monetaria (CH)
- **Determinante estructural** de la dependencia financiera
- USA puede sostener deuda externa masiva sin crisis (privilegio del dólar)
- Argentina con menor CH enfrenta crisis recurrentes por deuda en USD
- **Implicación:** Políticas industriales/fiscales insuficientes sin autonomía monetaria

### 2. Paradoja de la capacidad estatal (SMC)
- **Correlación positiva con SDI contradice hipótesis desarrollista**
- Posible interpretación: Estados periféricos construyen capacidad **defensivamente**
- Controles de capital y regulación FDI son **reacciones** a vulnerabilidad, no causas de autonomía
- Estados centrales pueden liberalizar porque tienen privilegio monetario (no necesitan SMC)

### 3. Reproducción social ampliada (ESR_v2)
- **Amortigua dependencia distributiva** (correlación -0.53)
- Países con mejor ESR (salud, educación, FLFP) tienen menor presión redistributiva
- Hallazgo coherente con teorías feministas de economía política

### 4. Especificidad del SDI v2.0
- **Captura múltiples dimensiones** de dependencia estructural
- PC1 (50.1%) = factor latente común de "subordinación en economía global"
- No reducible a PIB, comercio exterior, o deuda (va más allá de indicadores convencionales)

---

## PRÓXIMOS PASOS RECOMENDADOS

### Corto plazo (inmediato):
1. **Validar con usuarios/investigadores**: Presentar resultados para feedback
2. **Publicar datos en repositorio**: GitHub/OSF con documentación completa
3. **Análisis de robustez**: Bootstrapping, jackknife, pesos alternativos en PCA

### Mediano plazo (1-3 meses):
1. **Expandir cobertura de países**: Incorporar los 12 países perdidos (v1.5 → v2.0)
   - Buscar datos alternativos para FC debt (IMF/World Bank)
   - Completar gaps en SMC (GFCF público, FDI regulation)
2. **Análisis panel completo**: Efectos fijos, GMM, Granger causality
3. **Tipología de dependencia**: Cluster analysis (SDI × CH × SMC)

### Largo plazo (investigación futura):
1. **Análisis de crisis**: ¿SDI predice crisis financieras/cambiarias?
2. **Efectos de política**: ¿Cambios en SMC/CH reducen SDI en el tiempo?
3. **Desagregación regional**: Modelos específicos para América Latina, Asia, Europa
4. **Artículo académico**: "Synthetic Dependency Index v2.0: Measuring Structural Subordination in the Global Economy"

---

## CAMBIOS DESDE SDI v1.5

| Aspecto | SDI v1.5 | SDI v2.0 | Justificación |
|---------|----------|----------|---------------|
| **Financial Dependency** | Total debt/GDP | **FC debt ratio** | Captura "original sin" |
| **Currency Hierarchy** | No incluido | **4 componentes** | Modera FD |
| **ESR** | Health exp/GDP | **Life expectancy** | Outcome vs input |
| **SMC** | No incluido | **6 componentes** | Nueva dimensión |
| **Método agregación** | Promedio simple | **PCA** | Captura interdependencias |
| **Países** | 42 países | **30 países** | Pérdida por datos FC debt |
| **Años** | 1995-2019 | **2001-2023** | Actualizado + restringido |
| **PC1 varianza** | No aplica | **50.1%** | Fuerte factor común |

---

## CRÉDITOS

**Equipo Dependency Lab 3.0:**
- Desarrollo metodológico SDI v2.0
- Integración SMC
- Corrección bug FD_v2.0
- Visualizaciones y documentación

**Bases teóricas:**
- CEPAL (Prebisch, Furtado)
- Teoría de sistemas-mundo (Wallerstein)
- Economía política internacional (Strange, Cohen, Grabel)
- Desarrollismo asiático (Wade, Evans, Amsden, Chang)

**Fuentes de datos:**
- World Bank WDI
- IMF (COFER, SDR, AREAER)
- BIS (International Debt Securities)
- OECD (FDI Regulation Index)
- Chinn-Ito Database (KAOPEN)
- Garriga Dataset (CBI)

---

## LICENCIA Y CITACIÓN

**Licencia:** CC BY-SA 4.0

**Citación sugerida:**
```
Dependency Lab 3.0 (2026). "Synthetic Dependency Index v2.0:
Methodology and Results." Disponible en: [URL del repositorio]
```

---

**Documento generado:** 23 de marzo de 2026
**Última actualización:** 23 de marzo de 2026, 17:45
