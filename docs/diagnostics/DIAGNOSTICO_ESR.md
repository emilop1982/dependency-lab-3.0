# 🔍 DIAGNÓSTICO: Variables ESR (Costo de Reproducción Social)

**Fecha**: Marzo 12, 2026
**Objetivo**: Identificar qué variables ESR podemos obtener partiendo de SDI 1.5

---

## 📋 VARIABLES ESR PROPUESTAS (8 total)

### 1. health_exp_pct_gdp - Gasto en salud % PIB
**Fuente**: World Bank (SH.XPD.CHEX.GD.ZS)
**Estado en SDI 1.5**: ❌ NO EXISTE
**Disponibilidad**: ✅ SÍ - Descargable de World Bank API
**Cobertura descargada**: 1996-2023, 42 países
**Missing actual**: 14.3%

---

### 2. education_exp_pct_gdp - Gasto en educación % PIB
**Fuente**: World Bank (SE.XPD.TOTL.GD.ZS)
**Estado en SDI 1.5**: ❌ NO EXISTE
**Disponibilidad**: ✅ SÍ - Descargable de World Bank API
**Cobertura descargada**: 1996-2023, 42 países
**Missing actual**: 26.4%

---

### 3. social_prot_coverage - Cobertura protección social
**Fuente**: ILO Social Protection Database
**Estado en SDI 1.5**: ❌ NO EXISTE
**Disponibilidad**: ⚠️ DIFÍCIL - Requiere descarga manual ILO
**Indicador ILO**: "Effective coverage of social protection benefits (% population)"
**Cobertura esperada**: ~150 países, serie irregular
**Esfuerzo estimado**: 3-4 horas (descarga manual país por país)

**Alternativa**:
- World Bank intentado: per_si_allsi.cov_pop → NO EXISTE en WDI
- OECD Social Expenditure → Solo ~35 países OECD

---

### 4. slum_population_pct_inverted - Población sin slums
**Fuente**: World Bank (EN.POP.SLUM.UR.ZS)
**Estado en SDI 1.5**: ❌ NO EXISTE
**Disponibilidad**: ⚠️ SÍ pero ESPORÁDICO
**Cobertura descargada**: 1996-2023, 42 países
**Missing actual**: 65.1%

**PROBLEMA CRÍTICO**:
```
Variable slums tiene datos muy esporádicos (1 observación cada 5-10 años)

Ejemplo Argentina (28 años, 1996-2023):
- Datos disponibles: 2000, 2002, 2004, 2006, 2008, 2010, 2012, 2014, 2016, 2018, 2020, 2022
- Solo años pares aproximadamente
- Años impares: todos NA

Ejemplo USA:
- Todos los años: NA (sin datos)

Ejemplo Australia:
- Datos años pares desde 2000
- Valores muy bajos (0.045% - 0.165%)
```

**¿Qué mide?**: % población urbana viviendo en slums (tugurios/asentamientos precarios)
**Indicador original WB**: EN.POP.SLUM.UR.ZS - "Population living in slums (% of urban population)"
**Inversión**: 100 - slum_pct (para que mayor valor = mejor provisión vivienda)

**Consecuencia**:
- ESR calculado con slums tiene 72.5% missing
- Solo 323/1,176 observaciones válidas

**Alternativas**:
1. Excluir slums → ESR con 5/7 variables
2. Buscar proxy vivienda (ONU-Habitat, DHS housing quality)
3. Interpolación (no recomendado - datos no reales)

---

### 5. flfp_rate - Tasa participación laboral femenina
**Fuente**: World Bank (SL.TLF.CACT.FE.ZS)
**Estado en SDI 1.5**: ❌ NO EXISTE
**Disponibilidad**: ✅ SÍ - Descargable de World Bank API
**Cobertura descargada**: 1996-2023, 42 países
**Missing actual**: 0.0% (excelente)

---

### 6. mmr_inverted - Mortalidad materna (invertida)
**Fuente**: World Bank (SH.STA.MMRT)
**Estado en SDI 1.5**: ❌ NO EXISTE
**Disponibilidad**: ✅ SÍ - Descargable de World Bank API
**Cobertura descargada**: 1996-2023, 42 países
**Missing actual**: 0.0% (excelente)

**Indicador original**: SH.STA.MMRT - Maternal mortality ratio (per 100,000 live births)
**Inversión**: 1 - (mmr/max_mmr) para que menor mortalidad = mejor

---

### 7. uhc_index_norm - Índice cobertura salud universal
**Fuente**: WHO Global Health Observatory
**Estado en SDI 1.5**: ❌ NO EXISTE
**Disponibilidad**: ⚠️ DIFÍCIL - Descarga manual WHO

**Indicador WHO**: "UHC service coverage index (SDG 3.8.1)"
**URL**: https://www.who.int/data/gho/data/indicators/indicator-details/GHO/uhc-index-of-service-coverage
**Cobertura esperada**: ~180 países
**Serie temporal**: 2000, 2005, 2010, 2015, 2017, 2019, 2021 (NO anual)
**Formato**: Descarga Excel desde WHO GHO
**Esfuerzo estimado**: 1 hora descarga manual

**Problema en World Bank**:
- Indicador SH.UHC.SRVS.CV.XD → ARCHIVADO/NO DISPONIBLE
- No descargable via wbstats

**Alternativa**:
- Usar health_exp_pct_gdp como proxy (ya tenemos)

---

### 8. food_production_norm - Producción alimentos
**Fuente**: World Bank (AG.PRD.FOOD.XD)
**Estado en SDI 1.5**: ❌ NO EXISTE
**Disponibilidad**: ✅ SÍ - Descargable de World Bank API
**Cobertura descargada**: 1996-2023, 42 países
**Missing actual**: 3.9%

**Indicador**: AG.PRD.FOOD.XD - Food production index (2014-2016 = 100)
**Normalización**: index/200 (capped at 1.0)

---

## 📊 RESUMEN: Variables ESR Disponibles

| Variable | Fuente | Descargable | Missing % | Estado |
|----------|--------|-------------|-----------|--------|
| health_exp_pct_gdp | World Bank | ✅ API | 14.3% | ✅ LISTO |
| education_exp_pct_gdp | World Bank | ✅ API | 26.4% | ✅ LISTO |
| flfp_rate | World Bank | ✅ API | 0.0% | ✅ LISTO |
| mmr_inverted | World Bank | ✅ API | 0.0% | ✅ LISTO |
| food_production_norm | World Bank | ✅ API | 3.9% | ✅ LISTO |
| slum_population_inverted | World Bank | ⚠️ API (esporádico) | 65.1% | ⚠️ PROBLEMA |
| social_prot_coverage | ILO SPD | ❌ Manual | N/A | ❌ NO DESCARGADO |
| uhc_index_norm | WHO GHO | ❌ Manual | N/A | ❌ NO DESCARGADO |

### Variables YA descargadas (5/8 = 62.5%)
1. ✅ health_exp_pct_gdp
2. ✅ education_exp_pct_gdp
3. ✅ flfp_rate
4. ✅ mmr_inverted
5. ✅ food_production_norm

### Variables descargadas con PROBLEMA (1/8)
6. ⚠️ slum_population_inverted - 65% missing

### Variables NO descargadas (2/8 = 25%)
7. ❌ social_prot_coverage - Requiere descarga manual ILO (3-4 horas)
8. ❌ uhc_index_norm - Requiere descarga manual WHO (1 hora)

---

## ⚠️ PROBLEMA CRÍTICO: Variable SLUMS

### ¿Por qué tiene 65% missing?

**World Bank EN.POP.SLUM.UR.ZS NO es serie anual**

Fuente de datos:
- ONU-Habitat + Censos nacionales de vivienda
- Encuestas demográficas (DHS, LSMS)
- Metodología: Household surveys sobre condiciones vivienda

**Frecuencia real**:
- Países desarrollados: Cada 5-10 años o SIN DATOS (ej: USA, UK, países nórdicos)
- Países en desarrollo: Irregular según disponibilidad censos/encuestas
- Algunos países: Solo 1-2 observaciones en todo el período

### Países SIN DATOS (0% cobertura)
```
USA, CAN, JPN, varios europeos → No reportan slums
```

### Países CON DATOS pero esporádicos
```
Argentina: 12/28 años (43%)
Brasil: ~15/28 años (54%)
India: ~8/28 años (29%)
```

### Consecuencia para ESR

Si calculamos ESR con slums:
- **ESR válido**: 323/1,176 observaciones (27.5%)
- **ESR missing**: 853/1,176 observaciones (72.5%)

Países más afectados:
- Desarrollados sin reporte slums: ESR casi completamente missing
- Países con datos slums esporádicos: ESR missing años sin slums

---

## 🎯 OPCIONES PARA RESOLVER SLUMS

### OPCIÓN 1: ESR sin slums (5 variables)
**Fórmula**: ESR = (health + education + flfp + mmr + food_production) / 5

**Pro**:
- Cobertura ~85% observaciones válidas
- Solo variables con datos confiables
- Descargado y funcional

**Contra**:
- Pierde dimensión vivienda/hábitat
- ESR conceptualmente incompleto

**Esfuerzo**: 30 minutos (recalcular)

---

### OPCIÓN 2: Buscar proxy vivienda alternativo

**Fuentes alternativas**:

1. **ONU-Habitat Global Urban Indicators**
   - Broader housing quality indicators
   - Posiblemente mejor cobertura
   - Esfuerzo: 2-3 horas investigación + descarga

2. **DHS Housing Quality Index**
   - Demographic Health Surveys
   - Indicadores: agua, saneamiento, materiales construcción
   - Cobertura: ~90 países (principalmente en desarrollo)
   - Esfuerzo: 3-4 horas descarga + procesamiento

3. **IPUMS International - Housing variables**
   - Censos de población con variables vivienda
   - Muy buena calidad pero requiere solicitud acceso
   - Esfuerzo: 4-5 horas + espera aprobación

**Pro**: Mantiene dimensión vivienda
**Contra**: Requiere investigación adicional, resultados inciertos

---

### OPCIÓN 3: Interpolar slums
Llenar gaps entre observaciones disponibles

**Pro**: Aumenta cobertura a ~40-50%
**Contra**: Datos NO reales (interpolados)

**Recomendación**: ❌ NO - viola principio datos constatables

---

### OPCIÓN 4: Usar slums solo donde disponible
Aceptar ESR con 72.5% missing

**Pro**: Mantiene concepto completo
**Contra**: ESR poco útil (solo 323 observaciones)

**Recomendación**: ❌ NO - cobertura muy baja

---

## 🔍 VARIABLES QUE YA EXISTEN EN SDI 1.5

Revisando MACRODATABASE_V8.csv:

| Variable SDI 1.5 | Descripción | ¿Útil para ESR? |
|------------------|-------------|-----------------|
| WS | Wage share (participación salarial) | ⚠️ Relacionado pero NO es gasto social |
| AVERAGE_WAGE | Salario promedio | ⚠️ Relacionado pero NO mide provisión social |
| FX.Reserves.minus.gold | Reservas internacionales | ❌ Es para CH, no ESR |

**Conclusión**: SDI 1.5 NO tiene variables ESR directas
- WS es distribución funcional del ingreso (dimensión DD)
- No hay gasto salud, educación, protección social

---

## 📊 RESUMEN EJECUTIVO

### LO QUE TENEMOS (5/8 variables ESR)

✅ **Funcionales y descargadas**:
1. health_exp_pct_gdp (14.3% missing)
2. education_exp_pct_gdp (26.4% missing)
3. flfp_rate (0% missing)
4. mmr_inverted (0% missing)
5. food_production_norm (3.9% missing)

### LO QUE NO TENEMOS BIEN

⚠️ **Problemática**:
6. slum_population_inverted (65.1% missing) - Datos esporádicos

❌ **No descargadas**:
7. social_prot_coverage - Requiere ILO manual
8. uhc_index_norm - Requiere WHO manual

---

## 💡 RECOMENDACIONES

### RECOMENDACIÓN PRINCIPAL: ESR con 5 variables

**Calcular ESR = (health + education + flfp + mmr + food) / 5**

**Justificación**:
1. ✅ Todas variables descargables World Bank API
2. ✅ Series temporales completas 1996-2023
3. ✅ Cobertura ~85% observaciones válidas
4. ✅ Missing promedio ~9% (muy aceptable)
5. ✅ Captura dimensiones clave: salud, educación, género, alimentación

**Dimensiones cubiertas**:
- Salud: health_exp + mmr
- Educación: education_exp
- Género: flfp
- Alimentación: food_production

**Dimensiones NO cubiertas**:
- Vivienda (slums problemático)
- Protección social (no descargado)
- Cobertura salud universal (no descargado)

---

### OPCIÓN EXPANDIDA: Agregar UHC + Social Protection

**Si se dispone de 4-5 horas adicionales**:

1. Descargar WHO UHC index manualmente (1 hora)
   - Serie limitada: 2000, 2005, 2010, 2015, 2017, 2019, 2021
   - Requiere interpolación para años intermedios

2. Descargar ILO Social Protection coverage (3-4 horas)
   - Descarga manual país por país
   - Cobertura variable

**Resultado**: ESR 7/8 (87.5%) excluyendo solo slums

**Esfuerzo**: 4-5 horas
**Recomendación**: Solo si tiempo disponible

---

## ❓ PREGUNTAS PARA DECISIÓN

1. **¿Calcular ESR con 5 variables (sin slums, social_prot, uhc)?**
   - Más rápido, 100% datos reales World Bank
   - Cubre dimensiones principales

2. **¿Vale la pena 4-5 horas para agregar UHC + Social Protection?**
   - Mejora concepto ESR
   - Pero requiere descarga manual y puede tener gaps

3. **¿Buscar proxy vivienda alternativo a slums?**
   - DHS housing quality, ONU-Habitat
   - 2-4 horas investigación, resultado incierto

---

**Fin del diagnóstico**
