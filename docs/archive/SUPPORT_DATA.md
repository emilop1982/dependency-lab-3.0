# 📊 SUPPORT DATA - Datos Esporádicos de Soporte

**Fecha**: Marzo 12, 2026
**Propósito**: Variables con datos NO continuos que pueden fundamentar escritos con datos concretos, aunque no formen parte de series temporales completas.

---

## 🏘️ SLUMS - Población en Asentamientos Precarios

### ¿Qué es slums?

**Definición ONU-Habitat**:
- Hogares urbanos que carecen de uno o más de los siguientes:
  1. Acceso a agua potable mejorada
  2. Acceso a saneamiento mejorado
  3. Espacio habitable suficiente (no hacinamiento)
  4. Durabilidad de la vivienda
  5. Seguridad de tenencia

**Indicador World Bank**: EN.POP.SLUM.UR.ZS
- "Population living in slums (% of urban population)"
- Fuente: ONU-Habitat, Censos nacionales, Encuestas demográficas (DHS, LSMS)

### Cobertura de Datos

**Archivo**: `data/input/ESR/slums.csv`
- **Países**: 42
- **Período**: 1996-2023 (28 años)
- **Observaciones totales**: 1,176
- **Observaciones válidas**: 410 (34.9%)
- **Missing**: 766 (65.1%)

### ¿Por qué datos esporádicos?

**NO es serie anual**:
- Depende de censos de vivienda (cada 10 años típicamente)
- Depende de encuestas demográficas (DHS cada 5 años en algunos países)
- Países desarrollados: NO reportan (consideran slums = 0 o casi 0)

### Patrón de Disponibilidad por Tipo de País

#### Países Desarrollados (OECD)
**Sin datos o valores casi cero**:
- USA, Canadá: Sin datos reportados
- Países nórdicos (NOR, SWE, DNK, FIN): Sin datos
- Países europeos occidentales: Valores muy bajos (~0.1-0.5%) solo algunos años

**Ejemplo Australia**:
```
Años con datos: 2000, 2002, 2004, 2006, 2008, 2010, 2012, 2014, 2016, 2018, 2020
Valores: 0.045% - 0.165%
Missing: 17/28 años (60%)
```

#### Países en Desarrollo (América Latina)
**Datos más frecuentes pero irregulares**:

**Ejemplo Argentina**:
```
Años con datos: 2000, 2002, 2004, 2006, 2008, 2010, 2012, 2014, 2016, 2018, 2020, 2022
Valores: 14.5% - 20.3% (tendencia decreciente)
Missing: 16/28 años (57%)
Patrón: Principalmente años pares
```

**Ejemplo Brasil**:
```
Años con datos: Irregular, 1996, 2000, 2005, 2007, 2009, 2014, 2018, 2022
Valores: ~25-40% urbano
Missing: ~64%
```

#### Países en Desarrollo (Asia/África)
**Datos muy irregulares**:

**Ejemplo India**:
```
Años con datos: 2000, 2005, 2009, 2014, 2018
Valores: ~35-55% población urbana
Missing: 23/28 años (82%)
```

**Ejemplo Egipto**:
```
Años con datos: 2000, 2005, 2009, 2014, 2018
Valores: ~10-17%
Missing: ~82%
```

### Estadísticas Descriptivas (Solo Valores Válidos)

| Estadístico | Valor |
|-------------|-------|
| Mean | 11.7% |
| Median | 5.3% |
| SD | 14.9% |
| Min | 0.03% (Australia 2020) |
| Max | 68.3% (Bolivia 2000) |
| Q25 | 1.8% |
| Q75 | 15.9% |

### Países con Mayor % Slums (Promedio disponible)

| País | Observaciones | % Promedio | Años con datos |
|------|--------------|------------|----------------|
| Bolivia | 7 | 51.2% | 2000, 2005, 2009, 2012, 2014, 2018, 2020 |
| India | 5 | 45.8% | 2000, 2005, 2009, 2014, 2018 |
| Philippines | 8 | 40.6% | 2000, 2003, 2006, 2009, 2012, 2015, 2018, 2020 |
| Indonesia | 6 | 28.4% | 2000, 2005, 2009, 2014, 2018, 2020 |
| Egypt | 5 | 15.2% | 2000, 2005, 2009, 2014, 2018 |

### Países con Menor % Slums (Desarrollados)

| País | Observaciones | % Promedio | Nota |
|------|--------------|------------|------|
| Australia | 11 | 0.09% | Años pares 2000-2020 |
| New Zealand | 6 | 0.08% | Esporádico |
| Austria | 7 | 0.05% | Muy pocos datos |
| Switzerland | 5 | ~0% | Casi sin slums |

### Uso Recomendado

**Para escritos y fundamentación**:
1. ✅ Comparaciones cross-country en años específicos (ej: 2000, 2010, 2018)
2. ✅ Rangos y percentiles para categorizar países
3. ✅ Tendencias de largo plazo donde hay múltiples observaciones
4. ❌ NO usar para series temporales completas
5. ❌ NO interpolar valores missing

**Ejemplo uso válido**:
```
"En 2018, el % población en slums varió desde <0.1% en países desarrollados
(Australia, Nueva Zelanda) hasta >50% en Bolivia e India, evidenciando
brechas masivas en condiciones habitacionales."
```

---

## 🏥 UHC_INDEX - Cobertura Salud Universal (WHO)

### ¿Qué es UHC Index?

**Definición WHO**:
- Índice compuesto de cobertura de servicios esenciales de salud
- Indicador SDG 3.8.1 (Objetivos Desarrollo Sostenible)
- Rango: 0-100 (mayor = mejor cobertura)

**Componentes**:
1. Salud reproductiva, materna, neonatal e infantil
2. Enfermedades infecciosas (TB, HIV, malaria)
3. Enfermedades no transmisibles
4. Capacidad de servicios y acceso

### Estado de Datos

**Fuente**: WHO Global Health Observatory
**Indicador**: GHO/uhc-index-of-service-coverage

**Disponibilidad**:
- ❌ NO descargado aún
- Serie temporal: 2000, 2005, 2010, 2015, 2017, 2019, 2021 (NO anual)
- Cobertura esperada: ~180 países
- Formato: Requiere descarga manual Excel desde WHO GHO

### ¿Por qué NO está en World Bank?

**World Bank indicador SH.UHC.SRVS.CV.XD**:
- Estado: ARCHIVADO / NO DISPONIBLE
- World Bank dejó de actualizar, refiere a WHO como fuente oficial

### Uso Potencial

**Si se descarga manualmente (1 hora)**:
- Años disponibles limitados: 2000, 2005, 2010, 2015, 2017, 2019, 2021
- Requeriría interpolación para años intermedios (datos NO reales)
- Útil para snapshots específicos pero no serie completa

**Recomendación**:
- ⚠️ Prioridad BAJA para serie ESR
- ✅ Útil como SUPPORT DATA para comparaciones puntuales
- Proxy disponible: health_exp_pct_gdp ya en ESR.csv

---

## 🛡️ SOCIAL_PROT_COVERAGE - Cobertura Protección Social

### ¿Qué es Social Protection Coverage?

**Definición ILO**:
- % población cubierta por al menos un programa de protección social
- Incluye: pensiones, desempleo, familia, maternidad, invalidez, salud

**Indicador ILO**: "Effective coverage of social protection benefits (% of population)"

### Estado de Datos

**Fuente**: ILO Social Protection Database
**URL**: https://www.social-protection.org/gimi/WSPDB.action

**Disponibilidad**:
- ❌ NO descargado
- Cobertura esperada: ~150 países
- Serie temporal: Variable por país (2000-presente típicamente)
- Formato: Requiere descarga manual país por país o web scraping

### ¿Por qué NO está en World Bank?

**World Bank indicador per_si_allsi.cov_pop**:
- Estado: NO EXISTE en World Bank WDI
- World Bank refiere a ILO como fuente primaria

### Uso Potencial

**Si se descarga manualmente (3-4 horas)**:
- Serie irregular por país
- Calidad variable según fuente nacional
- Posiblemente mayor cobertura que slums

**Recomendación**:
- ⚠️ Prioridad MEDIA para expandir ESR
- Requiere inversión significativa de tiempo
- Considerar después de analizar ESR con 5 variables actuales

---

## 📋 OTROS DATOS ESPORÁDICOS POTENCIALES

### Public Employment % (OECD)

**¿Qué es?**: Empleo público como % del empleo total

**Disponibilidad**:
- OECD.Stat: ~35 países OECD, serie irregular
- ILO ILOSTAT: Estimaciones parciales no-OECD
- ❌ NO descargado aún

**Uso**: Variable SMC (State Mediating Capacity)

---

### Sovereign Credit Ratings

**¿Qué es?**: Ratings crediticios soberanos (S&P, Moody's, Fitch)

**Disponibilidad**:
- Fuentes comerciales: Requieren suscripción
- Trading Economics: Web scraping posible
- ❌ NO descargado aún

**Uso**: Variable CH (Currency Hierarchy)

---

## 📁 ARCHIVOS DE DATOS ESPORÁDICOS

### Ubicación

```
data/input/ESR/
├── slums.csv                    # 410 obs válidas / 1,176 (34.9%)
└── slums_coverage.csv           # Reporte cobertura por país
```

### Archivos a Crear (Futuro)

```
data/support/
├── uhc_index.csv               # Si se descarga WHO (manual)
├── social_prot_coverage.csv    # Si se descarga ILO (manual)
└── SUPPORT_DATA_NOTES.md       # Notas metodológicas adicionales
```

---

## 💡 GUÍA DE USO PARA ESCRITOS

### ✅ USO VÁLIDO de Datos Esporádicos

1. **Comparaciones cross-sectional**:
   - "En 2018, Bolivia tenía 43% población urbana en slums vs 0.05% en Australia"

2. **Rangos y categorías**:
   - "Países se clasifican en: bajo (<5% slums), medio (5-20%), alto (>20%)"

3. **Tendencias de largo plazo** (donde hay suficientes puntos):
   - "Argentina redujo slums de 20% (2000) a 14.5% (2022)"

4. **Argumentos cualitativos**:
   - "La persistencia de slums en países en desarrollo evidencia..."

### ❌ USO NO VÁLIDO

1. ❌ Crear series temporales continuas mediante interpolación
2. ❌ Incluir en índices que requieren cobertura anual completa
3. ❌ Comparaciones año-a-año donde faltan datos
4. ❌ Análisis de panel con datos missing sin justificar

---

## 📊 RESUMEN

### Datos Esporádicos Disponibles

| Variable | Cobertura | Missing % | Uso Principal |
|----------|-----------|-----------|---------------|
| slums | 410/1,176 | 65.1% | Fundamentar escritos, comparaciones puntuales |

### Datos Esporádicos NO Descargados (Potenciales)

| Variable | Fuente | Esfuerzo | Prioridad |
|----------|--------|----------|-----------|
| uhc_index | WHO GHO | 1 hora | BAJA |
| social_prot_coverage | ILO SPD | 3-4 horas | MEDIA |
| public_emp_pct | OECD.Stat | 1 hora | MEDIA (para SMC) |
| sov_rating | Trading Economics | 2 horas | MEDIA (para CH) |

---

**Fin SUPPORT_DATA**
