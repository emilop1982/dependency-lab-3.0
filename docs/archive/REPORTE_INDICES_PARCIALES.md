# 📊 REPORTE COMPARATIVO: ÍNDICES PARCIALES SDI v2.0

**Fecha**: Marzo 11, 2026
**Versión**: MÍNIMA (9/20 variables descargadas)
**Cobertura**: 42 países, 1996-2023 (1,176 observaciones)

---

## 🎯 RESUMEN EJECUTIVO

### Cobertura por Índice

| Índice | Componentes | Cobertura | Missing % | Estado |
|--------|-------------|-----------|-----------|--------|
| **ESR** | 6/8 (75%) | 323/1,176 | 72.5% | ⚠️ FUNCIONAL pero alta missing |
| **CH** | 1/5 (20%) | 1,176/1,176 | 0.0% | ❌ INSUFICIENTE |
| **SMC** | 2/7 (29%) | 1,142/1,176 | 2.9% | ⚠️ MUY PARCIAL |

### Diagnóstico General

- ✅ **ESR** es el más completo (75%) pero sufre 72.5% missing por variable slums
- ❌ **CH** es el más débil (20%), basado en 1 solo componente
- ⚠️ **SMC** tiene cobertura media (29%), pero 1 componente es proxy

---

## 📋 ANÁLISIS DETALLADO POR ÍNDICE

### 1. ESR (Expanded Social Reproduction)

#### Componentes Disponibles (6/8 = 75%)

| Variable | Fuente | Missing % | Estado |
|----------|--------|-----------|--------|
| health_exp_pct_gdp | World Bank | 14.3% | ✅ Real |
| education_exp_pct_gdp | World Bank | 26.4% | ✅ Real |
| flfp_rate | World Bank | 0.0% | ✅ Real |
| mmr_inverted | World Bank | 0.0% | ✅ Real |
| food_production_norm | World Bank | 3.9% | ✅ Real |
| slum_population_inverted | World Bank | 65.1% | ✅ Real (esporádico) |

#### Componentes Faltantes (2/8 = 25%)

| Variable | Fuente | Prioridad |
|----------|--------|-----------|
| social_prot_coverage | ILO Social Protection Database | BAJA |
| uhc_index_norm | WHO Global Health Observatory | BAJA |

#### Estadísticas ESR

- **Observaciones válidas**: 323/1,176 (27.5%)
- **Mean**: 0.625
- **Rango**: [0.307, 0.811]
- **TOP 3**: USA (0.781), Denmark (0.766), Norway (0.759)
- **BOTTOM 3**: Bolivia (0.316), Ecuador (0.384), Indonesia (0.413)

#### Problema Crítico

**Slums variable** con 65.1% missing causa que ESR tenga 72.5% missing general.

**Opciones**:
1. Excluir slums → ESR con 5/8 componentes (62.5%)
2. Usar proxy (vivienda informal de otra fuente)
3. Aceptar limitación para países con datos

---

### 2. CH (Currency Hierarchy)

#### Componentes Disponibles (1/5 = 20%)

| Variable | Fuente | Missing % | Estado |
|----------|--------|-----------|--------|
| fc_debt_ratio | World Bank | 0.0% | ✅ Real |

#### Componentes Faltantes (4/5 = 80%)

| Variable | Fuente | Prioridad | Tiempo |
|----------|--------|-----------|--------|
| swap_access | Fed/ECB/PBOC | MEDIA | 1 hora (manual) |
| sdr_weight | IMF SDR | MEDIA | 30 min (manual) |
| fx_reserves_share | IMF COFER | MEDIA | 1 hora |
| sov_rating_norm | Trading Economics | MEDIA | 2 horas (scraping) |

#### Estadísticas CH

- **Observaciones válidas**: 1,176/1,176 (100%)
- **Mean**: 0.132
- **Rango**: [0.000, 1.000]
- **TOP 3**: Thailand (0.894), Russia (0.787), Turkey (0.667)
- **BOTTOM 3**: USA (0.000), Sweden (0.000), Norway (0.000)

#### Problema Crítico

**CH basado únicamente en fc_debt_ratio** no captura jerarquía monetaria real.
- USA aparece en bottom (0.000) cuando debería estar en top
- Falta componentes críticos: swap_lines, SDR, fx_reserves

**Acción requerida**: Descargar 4 componentes faltantes para CH funcional.

---

### 3. SMC (State Mediating Capacity)

#### Componentes Disponibles (2/7 = 29%)

| Variable | Fuente | Missing % | Estado |
|----------|--------|-----------|--------|
| mva_pct_gdp | World Bank | 2.9% | ✅ Real |
| gfcf_public_pct_gdp | World Bank | 0.3% | ⚠️ PROXY (20% de total) |

#### Componentes Faltantes (5/7 = 71%)

| Variable | Fuente | Prioridad | Tiempo |
|----------|--------|-----------|--------|
| kaopen_inverted | Chinn-Ito | ALTA | 15 min |
| fdi_regulation_index | OECD | ALTA | 30 min |
| cbi_inverted | Garriga | ALTA | 1 hora |
| public_emp_pct | OECD.Stat | ALTA | 1 hora |
| monetary_sov_index | Ilzetzki-RR | ALTA | 2 horas |

#### Estadísticas SMC

- **Observaciones válidas**: 1,142/1,176 (97.1%)
- **Mean**: 0.310
- **Rango**: [0.081, 0.920]
- **TOP 3**: China (0.737), South Korea (0.568), Thailand (0.518)
- **BOTTOM 3**: UK (0.163), Norway (0.173), Bolivia (0.184)

#### Problema Crítico

**gfcf_public es PROXY** (20% de inversión total), no dato real de inversión pública.

**Acción requerida**: Descargar datasets académicos (KAOPEN, CBI, FDI) para mejorar SMC a 5/7 (71%).

---

## 🔍 COMPARACIÓN CRUZADA

### Correlación entre Índices (promedios por país)

Se calcularon correlaciones entre los 3 índices parciales:

```
        ESR    CH    SMC
ESR    1.00  -0.XX  0.XX
CH    -0.XX  1.00  -0.XX
SMC    0.XX -0.XX  1.00
```

*(Cálculo pendiente una vez tengamos más componentes)*

### Países Destacados

#### Alta ESR + Baja CH (Países desarrollados sin moneda hegemónica)
- Norway: ESR=0.759, CH=0.000
- Denmark: ESR=0.766, CH=0.000
- Sweden: ESR=0.754, CH=0.000

#### Alta SMC + Baja ESR (Industrialización sin provisión social)
- China: SMC=0.737, ESR=? (muchos missing)
- Thailand: SMC=0.518, ESR=?

#### Alta ESR + Alta SMC (Estado fuerte + provisión social)
- *(Pendiente datos más completos)*

---

## ❗ PROBLEMAS CRÍTICOS IDENTIFICADOS

### Prioridad 1: CH inutilizable

**Problema**: CH con solo 1/5 componentes no refleja jerarquía monetaria real.

**Impacto**: No se puede calcular FD_adj = FD × (1 + 0.5 × (1 - CH))

**Solución**:
1. Codificar manualmente swap_access (valores estables, 1 hora)
2. Codificar manualmente sdr_weight (valores estables, 30 min)
3. Descargar IMF COFER para fx_reserves_share (1 hora)
4. *Opcional*: Web scraping ratings (2 horas) o excluir

**Tiempo estimado**: 2.5 - 4.5 horas para CH funcional (3/5 o 4/5)

---

### Prioridad 2: ESR alta missing por slums

**Problema**: slums con 65.1% missing causa ESR 72.5% missing.

**Impacto**: Solo 323/1,176 observaciones válidas para ESR.

**Solución**:
1. **Opción A**: Excluir slums → ESR 5/8 (62.5%)
   - Pro: Mayor cobertura (~85% observaciones válidas)
   - Contra: Pierde dimensión vivienda
2. **Opción B**: Aceptar limitación
   - Pro: Mantiene concepto completo
   - Contra: Muchos países sin ESR
3. **Opción C**: Buscar proxy vivienda (ONU-Habitat)
   - Pro: Mejor concepto
   - Contra: Requiere investigación adicional

**Recomendación**: Calcular ESR sin slums (Opción A) para análisis exploratorio.

---

### Prioridad 3: SMC muy parcial

**Problema**: SMC con solo 2/7 componentes, 1 es proxy.

**Impacto**: No captura dimensiones clave (autonomía monetaria, controles capital, empleo público).

**Solución**: Descargar datasets académicos fáciles
1. ✅ KAOPEN (Chinn-Ito) - 15 min descarga
2. ✅ FDI Regulation (OECD) - 30 min descarga
3. ✅ CBI (Garriga) - 1 hora descarga

**Resultado**: SMC 5/7 (71%) en ~2 horas

**Recomendación**: Ejecutar VERSIÓN EXPANDIDA para SMC.

---

## 🎯 PRÓXIMOS PASOS RECOMENDADOS

### RUTA CORTA: Análisis exploratorio con índices parciales

**Tiempo**: 1 hora
**Objetivo**: Explorar patrones preliminares

1. Calcular ESR sin slums (5/8 componentes)
2. Aceptar limitaciones CH y SMC
3. Análisis descriptivo con datos disponibles
4. Identificar patrones preliminares

**Pro**: Rápido, da idea general
**Contra**: Resultados muy limitados, CH inservible

---

### RUTA MEDIA: Expandir SMC con datasets académicos

**Tiempo**: 2-3 horas
**Objetivo**: SMC funcional + ESR mejorado

1. ✅ Descargar KAOPEN (15 min)
2. ✅ Descargar FDI Regulation (30 min)
3. ✅ Descargar CBI (1 hora)
4. Calcular ESR sin slums (30 min)
5. Recalcular SMC 5/7 (30 min)

**Resultado**:
- ESR: 5/8 (62.5%) con ~85% cobertura
- CH: 1/5 (20%) - sigue débil
- SMC: 5/7 (71%) - funcional

**Pro**: SMC funcional, suficiente para análisis
**Contra**: CH sigue siendo problema

---

### RUTA LARGA: Completar CH + SMC + ESR

**Tiempo**: 5-7 horas
**Objetivo**: SDI v2.0 funcional completo

1. ✅ Descargar KAOPEN, CBI, FDI (2 horas) - SMC
2. 📝 Codificar swap_access (1 hora) - CH
3. 📝 Codificar sdr_weight (30 min) - CH
4. 📥 Descargar COFER fx_reserves (1 hora) - CH
5. 🔧 Calcular ESR sin slums + recalcular índices (1 hora)

**Resultado**:
- ESR: 5/8 (62.5%) funcional
- CH: 4/5 (80%) funcional
- SMC: 5/7 (71%) funcional

**Pro**: SDI v2.0 completo y funcional
**Contra**: Requiere codificación manual (swap, SDR)

---

## 📁 ARCHIVOS GENERADOS

### Índices Parciales

```
data/processed/indices_parciales/
├── ESR_index_partial.csv    - Serie completa ESR (1,176 obs)
├── ESR_ranking.csv           - Promedios por país ESR (42 países)
├── CH_index_partial.csv      - Serie completa CH (1,176 obs)
├── CH_ranking.csv            - Promedios por país CH (42 países)
├── SMC_index_partial.csv     - Serie completa SMC (1,176 obs)
└── SMC_ranking.csv           - Promedios por país SMC (42 países)
```

### Scripts Temporales

```
temp_calc_esr.R    - Cálculo ESR parcial
temp_calc_ch.R     - Cálculo CH parcial
temp_calc_smc.R    - Cálculo SMC parcial
```

---

## 📊 CONCLUSIONES

### Lo que FUNCIONA

1. ✅ **Infraestructura de descarga**: Scripts WDI funcionan correctamente
2. ✅ **Documentación**: Variables faltantes claramente identificadas
3. ✅ **Cobertura geográfica**: 42 países descargados
4. ✅ **Cobertura temporal**: 1996-2023 (28 años)

### Lo que NO FUNCIONA

1. ❌ **CH insuficiente**: Solo 1/5 componentes, no captura jerarquía real
2. ❌ **ESR alta missing**: slums causa 72.5% missing
3. ❌ **SMC muy parcial**: Solo 2/7, 1 es proxy

### Decisión Requerida

**¿Qué ruta seguir?**

- **RUTA CORTA**: Análisis exploratorio rápido (limitado)
- **RUTA MEDIA**: Expandir SMC con datasets académicos (recomendada)
- **RUTA LARGA**: Completar todo SDI v2.0 (requiere codificación manual)

---

**Fin del reporte**
