# 📚 ESTRATEGIA: Completar Education Data para 42 Países

**Fecha**: Marzo 12, 2026

---

## 📊 SITUACIÓN ACTUAL

### Países con Problemas Severos (< 40% cobertura)

| País | Cobertura WB | Años válidos | ¿Es OECD? |
|------|--------------|--------------|-----------|
| **China** | 14.3% | 4/28 | NO |
| **Australia** | 10.7% | 3/28 | SÍ |
| **USA** | 25% | 7/28 | SÍ |
| **Egipto** | 25% | 7/28 | NO |
| **Francia** | 28.6% | 8/28 | SÍ |
| **Corea** | 35.7% | 10/28 | SÍ |

### Países con Datos Aceptables (> 75% cobertura)

**NO-OECD con buenos datos WB**:
- ✅ India (78.6%) - WB suficiente
- ✅ Argentina (96.4%) - WB suficiente
- ✅ Tailandia (100%) - WB suficiente
- ✅ Brasil (85.7%) - WB suficiente
- ✅ Malasia (92.9%) - WB suficiente
- ✅ Indonesia (85.7%) - WB suficiente
- ✅ Sudáfrica (92.9%) - WB suficiente

**OECD con buenos datos WB**:
- ✅ UK (85.7%)
- ✅ España (92.9%)
- ✅ Italia (92.9%)
- ✅ Países Bajos (92.9%)
- ✅ Suecia (92.9%)
- ✅ Noruega (96.4%)

---

## 🎯 ESTRATEGIA POR FUENTE

### FUENTE 1: OECD Education at a Glance

**Qué es**: Base de datos OECD de indicadores educación
**URL**: https://stats.oecd.org/

**Países cubiertos**:
- ✅ 38 miembros OECD (todos nuestros 25 países OECD)
- ✅ **Partner countries** (algunos no-miembros):
  - China (datos desde ~2010)
  - Brasil (datos parciales)
  - India (datos parciales)
  - Indonesia (datos parciales)
  - Rusia (datos parciales)
  - Sudáfrica (datos parciales)

**Indicador**: "Expenditure on educational institutions as % of GDP"

**Serie temporal**: Varía por país
- OECD members: 1995-2022 típicamente
- Partners: 2010-2022 típicamente (más limitado)

**Método descarga**:
1. OECD R package (requiere instalación)
2. OECD.Stat web interface → Descarga manual Excel
3. OECD Data Explorer API

**Esfuerzo estimado**: 1-2 horas

---

### FUENTE 2: UIS (UNESCO Institute for Statistics)

**Qué es**: Fuente primaria que alimenta World Bank
**URL**: http://data.uis.unesco.org/

**¿Por qué considerarla?**:
- World Bank a veces tiene gaps que UIS original no tiene
- Puede tener actualizaciones más recientes

**Países cubiertos**:
- ~200 países (cobertura global)
- Incluye todos nuestros 42 países

**Problema conocido**:
- Países OECD reportan a OECD, no a UNESCO
- Entonces UIS tendrá los mismos gaps que WB para USA, Australia, etc.

**Utilidad**:
- ⚠️ Baja para países OECD con gaps
- ✅ Posible para verificar países NO-OECD (China, Egipto)

---

### FUENTE 3: Fuentes Nacionales

#### China - National Bureau of Statistics
**URL**: http://www.stats.gov.cn/english/

**Indicador**: Public expenditure on education as % GDP
**Disponibilidad**: Anuarios estadísticos 1996-2023
**Formato**: Tablas en sitio web (algunos años PDF)

**Problema**:
- Interface en chino (algunos años solo en chino)
- Requiere navegación manual año por año
- Formato inconsistente entre años

**Esfuerzo estimado**: 2-3 horas

**Alternativa China**:
- **Asian Development Bank (ADB)** Key Indicators
- **China Statistical Yearbook** (versión inglés existe)

---

#### Egipto - CAPMAS (Central Agency for Public Mobilization and Statistics)
**URL**: https://www.capmas.gov.eg/

**Problema**:
- Sitio principalmente árabe
- Datos educación limitados en inglés

**Alternativa**:
- **World Bank Development Indicators** ya revisado (25% cobertura)
- Posiblemente **African Development Bank**

---

### FUENTE 4: Bases de Datos Regionales

#### Asian Development Bank (ADB)
**URL**: https://www.adb.org/data/main

**Países asiáticos cubiertos**: China, India, Indonesia, Tailandia, Malasia, Vietnam, Filipinas, Corea

**Utilidad**:
- ✅ Posible para China (complementar OECD)
- ⚠️ India, Indonesia, Tailandia ya tienen buenos datos WB

---

#### African Development Bank (AfDB)
**Países cubiertos**: Egipto, Sudáfrica

**Utilidad**:
- ✅ Posible para Egipto (25% WB)
- ⚠️ Sudáfrica ya tiene 92.9% WB

---

## 📋 PLAN DE ACCIÓN RECOMENDADO

### PRIORIDAD 1: OECD Data (Soluciona 5/6 países problemáticos)

**Países a resolver**:
1. ✅ USA (25% → ~90%)
2. ✅ Australia (10.7% → ~90%)
3. ✅ Francia (28.6% → ~95%)
4. ✅ Corea (35.7% → ~85%)
5. ⚠️ China (14.3% → posible 40-50% con OECD partner data)

**Método**:
```r
# Opción A: Instalar OECD package
install.packages("OECD")
library(OECD)

# Descargar Education at a Glance data
edu_oecd <- get_dataset("EAG_FIN_RATIO")

# Filtrar: Expenditure on education as % GDP
# Para países: USA, AUS, FRA, KOR, CHN (si disponible)
```

**Opción B (Manual)**:
1. Ir a: https://stats.oecd.org/Index.aspx?DataSetCode=EAG_FIN_RATIO
2. Seleccionar países + indicador + años 1996-2023
3. Descargar Excel
4. Importar a R

**Esfuerzo**: 1-2 horas
**Impacto**: Resuelve USA, AUS, FRA, KOR completamente

---

### PRIORIDAD 2: China - Fuentes Específicas

**Problema**: China NO-OECD, WB solo 14.3%

**Opciones**:

#### Opción A: OECD Partner Data
- OECD tiene datos China como "partner country"
- Serie limitada (probablemente 2010-2022)
- Mejora: 14.3% → ~40-50%

#### Opción B: China Statistical Yearbook
- Fuente oficial nacional
- Serie completa 1996-2023 posible
- Requiere navegación manual (2-3 horas)
- Mejora: 14.3% → ~90-100%

#### Opción C: Asian Development Bank
- Datos China parciales
- Más fácil que fuente nacional
- Mejora: 14.3% → ~60-70%

**Recomendación**: Probar OECD partner primero (1 hora), si insuficiente → ADB (1 hora más)

---

### PRIORIDAD 3: Egipto (Menor prioridad)

**Problema**: 25% cobertura

**Opciones**:
- African Development Bank (1 hora)
- Fuente nacional CAPMAS (difícil, árabe)
- Aceptar gaps (Egipto es menos central que USA, China)

**Recomendación**: Prioridad BAJA, solo si sobra tiempo

---

## 🎯 PLAN SECUENCIAL RECOMENDADO

### PASO 1: Descargar OECD (1.5 horas)

**Acción**:
```r
# Instalar package
install.packages("OECD")

# Descargar data
library(OECD)
edu_oecd <- get_dataset("EAG_FIN_RATIO")

# Filtrar nuestros países OECD
oecd_countries <- c('USA', 'AUS', 'FRA', 'KOR', 'DEU', 'GBR', 'JPN',
                    'CAN', 'NZL', 'BEL', 'NLD', 'ESP', 'ITA', 'SWE',
                    'NOR', 'DNK', 'FIN', 'CHE', 'AUT', 'IRL', 'MEX',
                    'CHL', 'TUR', 'COL', 'CRI')

# Filtrar + transformar
edu_oecd_clean <- edu_oecd %>%
  filter(
    COU %in% oecd_countries,
    INDICATOR == "XGDP",  # Education as % GDP
    Year >= 1996
  ) %>%
  select(iso3 = COU, year = Year, education_exp_pct_gdp = Value)

# Guardar
write_csv(edu_oecd_clean, 'data/input/ESR/education_exp_oecd.csv')
```

**Resultado esperado**:
- USA: 7 → 25 años
- Australia: 3 → 25 años
- Francia: 8 → 26 años
- Corea: 10 → 24 años

---

### PASO 2: Verificar OECD Partner Data para China (30 min)

**Acción**:
```r
# Ver si OECD tiene China
china_oecd <- edu_oecd %>% filter(COU == 'CHN')

# Si tiene datos, incorporar
# Si NO tiene datos → ir a Paso 3
```

**Resultado esperado**:
- Posible: China 4 → 12-15 años (2010-2023)
- Si NO disponible: Continuar con Paso 3

---

### PASO 3: China - Asian Development Bank (1 hora)

**Solo si OECD no tiene China suficiente**

**Acción**:
1. Ir a: https://www.adb.org/data/main
2. Buscar "Education Expenditure % GDP" para China
3. Descargar Excel
4. Importar

**Resultado esperado**:
- China 4 → 15-20 años

---

### PASO 4: Merge WB + OECD + otras fuentes (30 min)

**Acción**:
```r
# Cargar todas las fuentes
edu_wb <- read_csv('data/input/ESR/education_exp.csv')
edu_oecd <- read_csv('data/input/ESR/education_exp_oecd.csv')
# edu_adb <- read_csv('data/input/ESR/education_exp_adb.csv')  # Si aplica

# Merge con prioridad: WB > OECD > ADB
edu_final <- edu_wb %>%
  full_join(edu_oecd, by = c('iso3', 'year'), suffix = c('_wb', '_oecd')) %>%
  mutate(
    education_exp_pct_gdp = coalesce(
      education_exp_pct_gdp_wb,
      education_exp_pct_gdp_oecd
    ),
    source = case_when(
      !is.na(education_exp_pct_gdp_wb) ~ 'WB',
      !is.na(education_exp_pct_gdp_oecd) ~ 'OECD',
      TRUE ~ 'Missing'
    )
  ) %>%
  select(iso3, country, year, education_exp_pct_gdp, source)

# Guardar
write_csv(edu_final, 'data/input/ESR/education_exp_combined.csv')
```

---

### PASO 5: Recalcular ESR.csv (15 min)

**Acción**:
```r
# Cargar consolidated con education actualizado
data <- read_csv('data/input/consolidated_v1_minima.csv') %>%
  select(-education_exp_pct_gdp)  # Remover vieja

# Merge nueva education
edu_new <- read_csv('data/input/ESR/education_exp_combined.csv')

data_updated <- data %>%
  left_join(edu_new %>% select(iso3, year, education_exp_pct_gdp),
            by = c('iso3', 'year'))

# Recrear ESR.csv
ESR_updated <- data_updated %>%
  select(iso3, country, year, health_exp_pct_gdp, education_exp_pct_gdp,
         flfp_rate, mmr_inverted, food_production_norm)

write_csv(ESR_updated, 'data/processed/ESR.csv')
```

---

## 📊 RESULTADOS ESPERADOS

### Después de PASO 1-2 (OECD)

| País | WB Actual | Con OECD | Mejora |
|------|-----------|----------|--------|
| USA | 25% | ~90% | +65 pts |
| Australia | 10.7% | ~90% | +79 pts |
| Francia | 28.6% | ~95% | +66 pts |
| Corea | 35.7% | ~85% | +49 pts |
| China | 14.3% | ~40%? | +26 pts (incierto) |

**ESR observaciones completas**:
- Actual: 758/1,176 (64.5%)
- Con OECD: ~950/1,176 (80.8%)

---

### Después de PASO 3 (ADB China)

| País | Con OECD | Con ADB | Mejora adicional |
|------|----------|---------|------------------|
| China | ~40% | ~70% | +30 pts |

**ESR observaciones completas**:
- ~980/1,176 (83.3%)

---

## ⏱️ ESFUERZO TOTAL

| Paso | Esfuerzo | Impacto |
|------|----------|---------|
| PASO 1: OECD download | 1.5 horas | 64.5% → 80.8% (+16.3 pts) |
| PASO 2: OECD China check | 0.5 horas | Posible +2-3 pts |
| PASO 3: ADB China | 1 hora | +2-3 pts |
| PASO 4: Merge | 0.5 horas | - |
| PASO 5: Recalcular ESR | 0.25 horas | - |
| **TOTAL** | **3.75 horas** | **64.5% → ~83%** |

---

## ❓ DECISIÓN

**¿Procedemos con este plan?**

1. ✅ **SÍ - Ejecutar PASO 1** (OECD, 1.5h) - Mínimo recomendado
   - Resuelve USA, Australia, Francia, Corea
   - ESR: 64.5% → 80.8%

2. ✅ **SÍ - Ejecutar PASO 1-3** (OECD + ADB, 3h) - Completo recomendado
   - Incluye intento de completar China
   - ESR: 64.5% → ~83%

3. ⚠️ **PARCIAL - Solo USA/AUS** (1h)
   - Descargar solo USA y Australia de OECD manualmente
   - ESR: 64.5% → ~75%

4. ❌ **NO - Aceptar gaps actuales**
   - Continuar con ESR 64.5%
   - No recomendado

---

**Fin del documento**
