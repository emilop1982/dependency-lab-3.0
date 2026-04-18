# Gaps Metodológicos: Frontend vs Documentación

**Fecha de análisis**: 6 Abril 2026
**Propósito**: Identificar discrepancias entre el tab "Methodology" del dashboard y los documentos metodológicos oficiales

---

## 📊 Resumen Ejecutivo

### Estado General: ⚠️ **DESACTUALIZADO Y SIMPLIFICADO EN EXCESO**

El frontend tiene un tab de metodología (`dashboard-with-integration.html:4216-4563`) que presenta versiones simplificadas e incorrectas de las fórmulas y conceptos.

**Documentación oficial**: 16 documentos, 800+ páginas, 2,047 líneas solo en SDI/CH/ESR/SMC
**Frontend actual**: ~350 líneas de HTML con descripciones básicas

---

## 🔴 GAPS CRÍTICOS IDENTIFICADOS

### 1. SDI v2.0 - Dimensiones Incorrectas

#### Frontend actual (INCORRECTO):
```
Dimensiones: CD, FD_adj, PD, TD, ND, DD_adj

ND - Natural Dependency
"Dependence on natural resource exports"
```

#### Documentación oficial (CORRECTO):
```
Dimensiones: CD, FD_adj, PD, TD, ND, DD_adj

ND - NETWORK Dependency (NO "Natural")
"Position in global value chains and trade networks"
"Network centrality, betweenness, clustering coefficients"
```

**Impacto**: ALTO - Confusión conceptual total. ND no tiene nada que ver con recursos naturales, es sobre REDES de comercio.

---

### 2. CH (Currency Hierarchy) - Variables Incompletas

#### Frontend actual:
```html
CH = (CH_sdr_weight + CH_fx_reserves + CH_swap_access + (1 - CH_fc_debt)) / 4
```

**Dice que son 4 variables:**
1. SDR Basket Weight
2. FX Reserves Share
3. Fed Swap Lines Access
4. Foreign Currency Debt (Inverted)

#### Documentación oficial (`03_CH_METODOLOGIA.md`):
```
CH = weighted_average(5 componentes)

Variables:
1. FC_DEBT_RATIO - Foreign currency debt / Total debt
2. SWAP_LINES - Access to central bank swap lines
3. SDR_WEIGHT - Weight in IMF SDR basket
4. FX_RESERVES - Currency share in global reserves
5. SOV_RATING - Sovereign credit rating (proxy for risk premium)
```

**Gap**: Frontend NO menciona `sov_rating` (5ta variable)

**Estado en MACRODATABASE_V10**: ❓ No visible directamente
- Posible que no esté implementada
- Posible que esté con otro nombre

---

### 3. ESR v2 - Fórmula Simplificada en Exceso

#### Frontend actual:
```html
ESR_v2 = (life_exp_norm + edu_exp_norm + flfp_norm + (1 - mmr_norm) + food_sov_norm) / 5
```

**Variables mencionadas (5):**
1. Life Expectancy
2. Education Expenditure
3. Female Labor Participation (FLFP)
4. Maternal Mortality Ratio (MMR) - inverted
5. Food Sovereignty

#### Documentación oficial (`04_ESR_v2_METODOLOGIA.md`):

**ESR v2 tiene 3 SUB-DIMENSIONES con 8 variables:**

**Sub-dimensión 1: Reproductive Health (peso 0.35)**
```
1. Life Expectancy (SE.01)
2. Maternal Mortality Ratio (SE.02) - inverted
3. Female Labor Force Participation (SE.03)
```

**Sub-dimensión 2: Public Social Provision (peso 0.40)**
```
4. Health Expenditure (% GDP) (SE.04)
5. Education Expenditure (% GDP) (SE.05)
6. Social Protection Coverage (SE.06)
```

**Sub-dimensión 3: Food Sovereignty & Living Conditions (peso 0.25)**
```
7. Food production/consumption ratio (SE.07)
8. Population in slums (% urban) (SE.08) - inverted
```

**Fórmula correcta:**
```r
ESR_v2 = 0.35 × Sub1 + 0.40 × Sub2 + 0.25 × Sub3

Donde:
  Sub1 = (life_exp + (1-mmr) + flfp) / 3
  Sub2 = (health_exp + edu_exp + social_prot) / 3
  Sub3 = (food_sov + (1-slums)) / 2
```

**Gaps identificados:**
- ❌ Frontend NO muestra estructura de 3 sub-dimensiones
- ❌ Frontend NO muestra ponderaciones (0.35, 0.40, 0.25)
- ❌ Frontend omite 3 variables: `health_exp`, `social_prot`, `slums`
- ❌ Frontend usa promedio simple (INCORRECTO) en vez de promedio ponderado

**Estado en MACRODATABASE_V10:**
- ✅ `ESR_life_exp_norm`
- ✅ `ESR_mmr_norm`
- ✅ `ESR_flfp_norm`
- ❌ `ESR_health_exp` - NO VISIBLE
- ✅ `ESR_education_norm`
- ❌ `ESR_social_prot` - NO VISIBLE
- ✅ `ESR_food_norm`
- ❌ `ESR_slums` - NO VISIBLE

**Conclusión**: ESR_v2 está incompleto. Faltan 3/8 variables (37.5%)

---

### 4. SMC (State Mediating Capacity) - Fórmula Incompleta

#### Frontend actual:
```html
SMC = (SMC_mva + SMC_gfcf_public + SMC_kaopen + SMC_cbi + SMC_fdi_reg + SMC_mon_sov) / 6
```

**Variables mencionadas (6):**
1. Manufacturing VA (% GDP)
2. Public GFCF (% GDP)
3. Capital Controls (KAOPEN inverted)
4. Central Bank Control (CBI inverted)
5. FDI Regulation
6. Monetary Sovereignty

#### Documentación oficial (`05_SMC_METODOLOGIA.md`):

**SMC tiene 3 SUB-DIMENSIONES con 7 variables:**

**Sub-dimensión 1: Productive Capacity (peso 0.35)**
```
1. Manufacturing Value Added (% GDP) (SMC.01)
2. Public GFCF (% GDP) (SMC.02)
```

**Sub-dimensión 2: Financial Autonomy (peso 0.40)**
```
3. Capital Account Openness (KAOPEN inverted) (SMC.03)
4. Central Bank Independence (CBI inverted) (SMC.04)
5. FDI Regulatory Restrictiveness (SMC.05)
```

**Sub-dimensión 3: State Capacity (peso 0.25)**
```
6. Public Employment (% labor force) (SMC.06)
7. Monetary Sovereignty (categorical) (SMC.07)
```

**Fórmula correcta:**
```r
SMC = 0.35 × Sub1 + 0.40 × Sub2 + 0.25 × Sub3

Donde:
  Sub1 = (mva + gfcf_public) / 2
  Sub2 = ((1-kaopen) + (1-cbi) + fdi_reg) / 3
  Sub3 = (public_emp + mon_sov) / 2
```

**Gaps identificados:**
- ❌ Frontend NO muestra estructura de 3 sub-dimensiones
- ❌ Frontend NO muestra ponderaciones (0.35, 0.40, 0.25)
- ❌ Frontend omite 1 variable crítica: `public_emp`
- ❌ Frontend usa promedio simple (INCORRECTO) en vez de promedio ponderado

**Estado en MACRODATABASE_V10:**
- ✅ `SMC_mva`
- ✅ `SMC_gfcf_public`
- ✅ `SMC_kaopen`
- ✅ `SMC_cbi`
- ✅ `SMC_fdi_regulation`
- ❓ `SMC_public_emp` - NO VISIBLE (¿falta o renombrado?)
- ✅ `SMC_monetary_sov`

---

### 5. FD v2.0 - Conceptos Incompletos

#### Frontend actual:
```html
FD_v2.0 = (fc_debt_norm + cap_flight_norm + xr_vol_norm) / 3
```

#### Documentación oficial (`02_SDI_v2.0_METODOLOGIA.md` - Sección FD):

**FD v2.0 tiene 4 componentes (NO 3):**
```
1. Foreign Currency Debt Ratio (FD.01)
2. Capital Flight (net errors and omissions) (FD.02)
3. Exchange Rate Volatility (FD.03)
4. External Financing Dependency (FD.04)
```

**Gap**: Frontend omite `external_financing_dependency`

---

### 6. Datos Básicos Desactualizados

#### Frontend actual:
```html
<p>All indices are calculated using MACRODATABASE V10 covering 42 countries from 1995-2023.</p>
```

#### Estado real:
```
MACRODATABASE V10:
- 45 países (no 42)
- 381 variables
- Periodo: 1960-2024 (no 1995-2023)
```

---

### 7. Normalización - Información Correcta pero Incompleta

#### Frontend actual:
✅ Muestra "Percentile 5-95 Normalization" correctamente
✅ Incluye código R correcto

#### Documentación oficial:
Tiene MÚLTIPLES métodos de normalización según variable:
- Min-Max [0,1]
- Percentile 5-95 (outlier-robust)
- Z-score (para PCA inputs)
- Categorical (para variables binarias/ordinales)

**Gap**: Frontend solo explica UN método

---

### 8. PCA - Información Parcial

#### Frontend actual:
```html
Variance explained by PC1: 47.0% (excellent for unidimensional representation)
```

✅ Correcto
✅ Incluye código R

#### Documentación oficial (`02_SDI_v2.0_METODOLOGIA.md`):
Incluye análisis completo:
- Loadings de cada dimensión en PC1
- Scree plot
- Pruebas de Kaiser-Meyer-Olkin (KMO)
- Bartlett's test
- Robustness checks
- Comparación v1.5 vs v2.0

**Gap**: Frontend no muestra detalles técnicos ni validación

---

## 📋 GAPS POR SECCIÓN

### A. SDI v2.0

| Aspecto | Frontend | Docs Oficiales | Gap |
|---------|----------|----------------|-----|
| Fórmula principal | ✅ Correcto | ✅ Igual | - |
| Dimensiones nombres | ❌ **ND = "Natural"** | ✅ ND = "Network" | **CRÍTICO** |
| Dimensiones descripciones | ⚠️ Vagas | ✅ Detalladas | MEDIO |
| PCA variance | ✅ 47.0% | ✅ 47.0% | - |
| PCA loadings | ❌ No muestra | ✅ Tabla completa | ALTO |
| Robustness tests | ❌ No menciona | ✅ 10 tests | ALTO |
| Comparación v1.5 vs v2.0 | ❌ No existe | ✅ Análisis completo | ALTO |

### B. CH (Currency Hierarchy)

| Aspecto | Frontend | Docs Oficiales | Gap |
|---------|----------|----------------|-----|
| Número de variables | ⚠️ Dice "4" | ✅ 5 variables | ALTO |
| Variables listadas | ❌ Omite `sov_rating` | ✅ Todas | ALTO |
| Fórmula | ⚠️ Promedio simple | ✅ Weighted average | MEDIO |
| Ponderaciones | ❌ No muestra | ✅ Pesos específicos | MEDIO |
| Justificación teórica | ❌ No existe | ✅ 15+ págs | ALTO |
| Fuentes de datos | ⚠️ Menciona algunas | ✅ Todas con URLs | BAJO |

### C. ESR v2

| Aspecto | Frontend | Docs Oficiales | Gap |
|---------|----------|----------------|-----|
| Número de variables | ❌ Dice "5" | ✅ 8 variables | **CRÍTICO** |
| Sub-dimensiones | ❌ No menciona | ✅ 3 sub-dims | **CRÍTICO** |
| Ponderaciones | ❌ Promedio simple | ✅ Weighted (0.35/0.40/0.25) | **CRÍTICO** |
| Variables faltantes | ❌ Omite 3: health_exp, social_prot, slums | ✅ Todas | **CRÍTICO** |
| Justificación teórica | ❌ No existe | ✅ 25+ págs | ALTO |
| Marco conceptual | ❌ No existe | ✅ Social Reproduction Theory | ALTO |

### D. SMC

| Aspecto | Frontend | Docs Oficiales | Gap |
|---------|----------|----------------|-----|
| Número de variables | ⚠️ Dice "6" | ✅ 7 variables | ALTO |
| Sub-dimensiones | ❌ No menciona | ✅ 3 sub-dims | ALTO |
| Ponderaciones | ❌ Promedio simple | ✅ Weighted (0.35/0.40/0.25) | ALTO |
| Variables faltantes | ❌ Omite `public_emp` | ✅ Todas | ALTO |
| Justificación teórica | ❌ No existe | ✅ 20+ págs | ALTO |
| Marco conceptual | ❌ No existe | ✅ State Autonomy Theory | ALTO |

### E. FD v2.0

| Aspecto | Frontend | Docs Oficiales | Gap |
|---------|----------|----------------|-----|
| Número de componentes | ⚠️ Dice "3" | ✅ 4 componentes | MEDIO |
| Variables faltantes | ❌ Omite `ext_financing_dep` | ✅ Todas | MEDIO |
| Justificación "FC debt" | ✅ Buena explicación | ✅ Mismo concepto | - |

---

## 🎯 PLAN DE ACTUALIZACIÓN METODOLÓGICA FRONTEND

### Opción A: Actualización Completa (Recomendado)

**Objetivo**: Frontend refleja fielmente toda la metodología oficial

#### Fase 1: Corrección de Errores Críticos (1-2 días)
- [ ] Corregir ND: "Natural" → "Network"
- [ ] Corregir descripciones de dimensiones
- [ ] Actualizar datos básicos (45 países, 1960-2024, 381 vars)
- [ ] Agregar advertencias de variables faltantes

#### Fase 2: Completar Fórmulas (2-3 días)
- [ ] CH: Agregar 5ta variable (`sov_rating`) con nota "en implementación"
- [ ] ESR v2: Mostrar estructura de 3 sub-dimensiones
- [ ] ESR v2: Agregar ponderaciones (0.35, 0.40, 0.25)
- [ ] ESR v2: Listar 8 variables (marcar faltantes)
- [ ] SMC: Mostrar estructura de 3 sub-dimensiones
- [ ] SMC: Agregar ponderaciones
- [ ] SMC: Agregar `public_emp` con nota "en implementación"
- [ ] FD v2.0: Agregar 4to componente

#### Fase 3: Agregar Contenido Teórico (3-4 días)
- [ ] SDI v2.0: Sección "Marco Teórico" (Dependency Theory, World-Systems)
- [ ] CH: Justificación teórica (Monetary Hierarchy, Kaltenbrunner-Painceira)
- [ ] ESR: Marco de Social Reproduction Theory
- [ ] SMC: Marco de State Autonomy Theory
- [ ] Referencias bibliográficas principales

#### Fase 4: Validación y Evidencia Empírica (2-3 días)
- [ ] Tabla de loadings PCA
- [ ] Tabla de varianza explicada (6 PCs)
- [ ] Robustness checks summary
- [ ] Comparación v1.5 vs v2.0 (scatter plot, correlación)
- [ ] Top 10 / Bottom 10 países por índice

#### Fase 5: Interactividad (3-4 días) - OPCIONAL
- [ ] Calculadora interactiva de índices
- [ ] Selector de país para ver fórmula aplicada
- [ ] Gráficos dinámicos de distribución
- [ ] Enlaces a documentos PDF descargables

**Tiempo total**: 2-3 semanas
**Resultado**: Sección de metodología profesional, publicable, alineada con docs

---

### Opción B: Actualización Mínima (Más rápida)

**Objetivo**: Corregir solo errores críticos

#### Tareas (1 semana):
1. Corregir ND: "Natural" → "Network"
2. Actualizar números: 45 países, 381 vars
3. Agregar disclaimer: "Algunas variables en implementación"
4. Agregar enlaces a docs completos: "Ver metodología completa →"

**Resultado**: Funcional pero no completo

---

## 📚 RECURSOS DISPONIBLES

### Documentos Metodológicos (Source of Truth)
```
docs/methodology/
├── 02_SDI_v2.0_METODOLOGIA.md          (100+ págs)
├── 03_CH_METODOLOGIA.md                (25+ págs)
├── 04_ESR_v2_METODOLOGIA.md            (30+ págs)
├── 05_SMC_METODOLOGIA.md               (20+ págs)
├── 07_DIMENSIONES_CALCULO.md           (100+ págs)
├── 08_FUENTES_DATOS.md                 (80+ págs)
├── 10_MACRODATABASE_V10_DOCUMENTATION.md (100+ págs)
└── 13_VALIDACION_ROBUSTEZ.md           (90+ págs)
```

**Total**: ~600 páginas de metodología detallada

### Frontend a Actualizar
```
frontend/public/dashboard-with-integration.html
  Líneas 4216-4563: Tab "Methodology"
```

---

## 🚨 PRIORIDAD DE CORRECCIONES

### P0 - CRÍTICO (Corregir YA)
1. ❌ ND = "Natural Dependency" → ✅ ND = "Network Dependency"
2. ❌ ESR v2: 5 vars promedio simple → ✅ 8 vars, 3 sub-dims, weighted
3. ⚠️ Datos: 42 países → ✅ 45 países

### P1 - ALTO (Corregir pronto)
4. CH: Agregar 5ta variable (`sov_rating`)
5. SMC: Mostrar 3 sub-dimensiones + ponderaciones
6. SMC: Agregar 7ma variable (`public_emp`)
7. FD v2.0: Agregar 4to componente

### P2 - MEDIO (Mejorar)
8. Agregar justificaciones teóricas
9. Agregar loadings PCA
10. Agregar robustness checks summary

### P3 - BAJO (Nice to have)
11. Interactividad (calculadoras, gráficos dinámicos)
12. PDFs descargables
13. Referencias bibliográficas completas

---

## 💡 RECOMENDACIÓN

**Opción Híbrida (2 semanas):**

**Semana 1: Correcciones críticas + estructura correcta**
- Días 1-2: Corregir P0 (ND, datos básicos, ESR estructura)
- Días 3-5: Completar P1 (CH, SMC, FD)

**Semana 2: Contenido teórico + validación**
- Días 1-3: Agregar justificaciones teóricas (marco conceptual)
- Días 4-5: Agregar evidencia empírica (loadings, robustness)

**Resultado**: Frontend profesional, correcto, alineado con documentación oficial, pero sin interactividad avanzada.

**Fase futura** (si hay tiempo): Agregar calculadoras interactivas, PDFs descargables, etc.

---

## 📅 Siguiente Paso

**¿Qué priorizamos?**
1. [ ] Opción A: Actualización completa (2-3 semanas)
2. [ ] Opción B: Actualización mínima (1 semana)
3. [ ] Opción Híbrida: Correcciones + estructura (2 semanas)

**Decisión del usuario**: _________________

---

**Última actualización**: 6 Abril 2026
**Analista**: Claude Code
**Prioridad**: ALTA - Afecta credibilidad académica del dashboard
