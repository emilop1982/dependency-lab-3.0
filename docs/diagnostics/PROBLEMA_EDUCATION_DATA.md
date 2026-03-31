# 🚨 PROBLEMA CRÍTICO: Education Data Missing para Países Clave

**Fecha**: Marzo 12, 2026
**Variable**: education_exp_pct_gdp
**Indicador WB**: SE.XPD.TOTL.GD.ZS

---

## 📊 Problema Identificado

### Países con Missing Severo en Education

| País | Observaciones | Años con datos | % Cobertura |
|------|--------------|----------------|-------------|
| **USA** | 7/28 | 2015-2021 | 25% |
| **Australia** | 3/28 | 2020-2022 | 10.7% |
| **China** | 4/28 | 1996, 1998, 1999, 2023 | 14.3% |
| **Francia** | 8/28 | Disperso | 28.6% |
| **Alemania** | 16/28 | Disperso | 57.1% |

### Países con Datos Completos (Comparación)

| País | Observaciones | % Cobertura |
|------|--------------|-------------|
| Argentina | 27/28 | 96.4% |
| UK | 24/28 | 85.7% |
| Brasil | 24/28 | 85.7% |
| Canadá | 21/28 | 75% |

---

## 🔍 Causa Raíz

### World Bank SE.XPD.TOTL.GD.ZS

**Fuente primaria**: UNESCO Institute for Statistics (UIS)

**Problema**: Muchos países OECD **NO reportan a UNESCO**, reportan a **OECD directamente**.

### Patrones de Reporte

#### Grupo 1: Reportan a UNESCO → Datos WB completos
- América Latina: Argentina, Brasil, Chile, Perú
- Algunos europeos: UK, España, Italia, Países Bajos, Suecia
- Algunos asiáticos: Tailandia, Malasia, Vietnam

#### Grupo 2: Reportan a OECD → Datos WB incompletos/missing
- **USA**: Solo 2015-2021
- **Australia**: Solo 2020-2022
- **Francia**: Disperso
- **Alemania**: Parcial
- **Nueva Zelanda**: Parcial
- **Japón**: Checking...

#### Grupo 3: No reportan consistentemente a ninguno
- **China**: Datos muy dispersos

---

## 📥 SOLUCIÓN: Descargar de OECD

### Indicador OECD

**Dataset**: OECD Education at a Glance
**Indicador**: Government expenditure on education as % of GDP
**URL**: https://stats.oecd.org/

### Método de Descarga

#### Opción A: OECD R Package (Recomendada)

```r
library(OECD)

# Buscar dataset educación
search_dataset("education expenditure")

# Descargar
edu_oecd <- get_dataset("EDU_FIN_IND")

# Filtrar: Gasto gobierno educación % GDP
edu_clean <- edu_oecd %>%
  filter(
    INDICATOR == "EDUGDP",  # Education as % GDP
    MEASURE == "PC_GDP"      # Percentage of GDP
  )
```

**Países OECD con datos esperados**: 38 países
**Serie temporal esperada**: 1995-2022

---

#### Opción B: Descarga Manual Excel

1. Ir a: https://stats.oecd.org/Index.aspx?DataSetCode=EDU_FIN_IND
2. Seleccionar:
   - Indicator: "Expenditure on educational institutions as % GDP"
   - Countries: USA, AUS, FRA, DEU, NZL, JPN, etc.
   - Years: 1996-2023
3. Descargar Excel
4. Importar a R

**Esfuerzo estimado**: 30-45 minutos

---

## 🎯 Plan de Acción Recomendado

### PASO 1: Descargar OECD Education Data (1 hora)

**Países prioritarios sin datos WB**:
- USA (0/28 en período relevante)
- Australia (3/28)
- Francia (8/28)
- Nueva Zelanda (missing alto)
- Japón (verificar)

**Resultado esperado**:
- USA: ~25-28 años completos
- Australia: ~25-28 años completos
- Francia: ~25-28 años completos

---

### PASO 2: Merge OECD + WB Data

```r
# WB data (actual)
edu_wb <- read_csv('data/input/ESR/education_exp.csv')

# OECD data (a descargar)
edu_oecd <- read_csv('data/input/ESR/education_exp_oecd.csv')

# Combinar: priorizar WB, llenar gaps con OECD
edu_combined <- edu_wb %>%
  left_join(edu_oecd, by=c('iso3', 'year'), suffix=c('_wb', '_oecd')) %>%
  mutate(
    education_exp_pct_gdp = coalesce(education_exp_pct_gdp_wb,
                                     education_exp_pct_gdp_oecd),
    source = case_when(
      !is.na(education_exp_pct_gdp_wb) ~ 'WB',
      !is.na(education_exp_pct_gdp_oecd) ~ 'OECD',
      TRUE ~ 'Missing'
    )
  )
```

---

### PASO 3: Recalcular ESR.csv

Con datos combinados WB + OECD:

**Cobertura esperada**:
- USA: 25/28 → 89% (vs 25% actual)
- Australia: 25/28 → 89% (vs 10.7% actual)
- China: Probablemente sigue bajo (no OECD)
- Francia, Alemania: ~100%

**ESR observaciones completas esperadas**:
- Actual: 758/1,176 (64.5%)
- Con OECD: ~950-1,000/1,176 (80-85%)

---

## ⚠️ Países que Seguirán con Problemas

### China - NO OECD

**Problema**: China NO es miembro OECD, tampoco reporta consistentemente a UNESCO

**Opciones**:
1. **Fuentes nacionales**: National Bureau of Statistics of China
   - URL: http://www.stats.gov.cn/english/
   - Requiere navegación manual + traducción
   - Esfuerzo: 2-3 horas

2. **Asian Development Bank (ADB)**:
   - Tiene algunos datos educación Asia
   - Cobertura limitada

3. **Aceptar gaps**: China con missing en education
   - ESR para China incompleto
   - Documentar limitación

**Recomendación**: Intentar fuente nacional China si es crítico, sino aceptar gaps

---

### Otros Países Problemáticos Potenciales

- **Rusia**: Verificar cobertura (no OECD)
- **India**: Verificar cobertura (no OECD)
- **Indonesia**: Verificar cobertura (no OECD)

---

## 📋 RESUMEN EJECUTIVO

### Problema
- **Education data missing** para USA (75%), Australia (89%), China (86%)
- Causa: Países OECD reportan a OECD, no UNESCO/WB

### Solución
1. ✅ Descargar OECD Education data (1 hora)
2. ✅ Merge WB + OECD (30 min)
3. ✅ Recalcular ESR.csv (15 min)

### Resultado Esperado
- **USA, Australia, Francia, Alemania**: ~90% cobertura
- **ESR general**: 64.5% → 80-85% observaciones completas
- **China**: Seguirá con gaps (requiere investigación adicional)

### Esfuerzo Total
**1.5-2 horas** para solución OECD

---

## ❓ Decisión Requerida

**¿Procedemos a descargar OECD education data?**

1. ✅ **SÍ - Descargar OECD** (Recomendado)
   - Soluciona USA, Australia, Francia inmediatamente
   - 1.5-2 horas de trabajo
   - ESR pasa de 64% a ~80-85% completo

2. ⚠️ **Buscar fuentes nacionales** (China, Rusia, India)
   - Requiere investigación país por país
   - 3-5 horas adicionales
   - Resultado incierto

3. ❌ **Aceptar limitaciones actuales**
   - USA, Australia, China con ESR muy incompleto
   - No recomendado - países muy importantes

---

**Fin del diagnóstico**
