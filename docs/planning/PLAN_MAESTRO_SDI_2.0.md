# 🎯 PLAN MAESTRO: SDI v2.0 - Dependency Lab 3.0

**Fecha**: Marzo 12, 2026
**Objetivo**: Actualizar SDI 1.5 → SDI 2.0 con expansión geográfica y nuevas dimensiones

---

## 📋 ESTRATEGIA GENERAL

### Concepto Clave
- **NO integrar inmediatamente** CH y ESR al SDI
- **Crear bases SEPARADAS** para cada dimensión
- **Expandir geográficamente** SDI 1.5 primero
- **Integrar al final** cuando todo esté completo

---

## 🌍 FASE 0: Expansión Geográfica SDI 1.5

### Objetivo
Agregar 6 países nuevos a SDI 1.5 (31 → 37 países)

### Países a Agregar
1. **VNM** - Vietnam
2. **IDN** - Indonesia
3. **TUR** - Turquía
4. **RUS** - Rusia
5. **EGY** - Egipto
6. **PHL** - Filipinas

*(ZAF - Sudáfrica ya está en SDI 1.5)*

### Variables SDI 1.5 Necesarias (6 dimensiones)

Para cada país necesitamos:

#### CD - Commercial Dependency
- Share_Primary (exportaciones primarias)
- Share_High (exportaciones alta tecnología)
- Otros indicadores comerciales

#### FD - Financial Dependency
- FDI_ratio
- Portfolio_ratio
- Debt_ratio

#### PD - Productive Dependency
- WS (wage share)
- GFK_ratio (capital fijo/PIB)
- PROD (productividad)

#### TD - Technological Dependency
- VAX_IN (valor agregado extranjero en exportaciones)
- DFD_FVA (demanda final doméstica - valor agregado extranjero)
- GVC_Backward_Index

#### ND - Network Dependency
- betweenness (centralidad intermediación)
- degree_asymmetry

#### DD - Distributive Dependency
- FFD_DVA_ratio
- surplus_extraction
- WS_norm_DD

### ¿Dónde están estos datos?

**Opción A**: Algunos países pueden estar en bases subyacentes de SDI 1.5
- WIOD (World Input-Output Database)
- UNCTAD
- Penn World Tables

**Opción B**: Requiere construcción desde fuentes primarias

### Pregunta Crítica
❓ **¿Estos 6 países DEBEN tener SDI 1.5 completo antes de continuar?**

**O** podemos:
1. Crear CH, ESR, SMC para los 42 actuales
2. Expandir SDI 1.5 geográficamente en paralelo/después

---

## 📊 FASE 1: Base ESR (Expanded Social Reproduction)

### Estado Actual
✅ **COMPLETA** para 42 países

**Variables (5/8 funcionales)**:
1. ✅ health_exp_pct_gdp
2. ✅ education_exp_pct_gdp
3. ✅ flfp_rate
4. ✅ mmr_inverted
5. ✅ food_production_norm

**Archivo**: `data/processed/ESR.csv`

**Cobertura**: 873/1,176 observaciones completas (74.2%)

### Acción Requerida
✅ **NINGUNA** - Ya está lista

---

## 💰 FASE 2: Base CH (Currency Hierarchy)

### Estado Actual
⚠️ **MUY INCOMPLETA** - Solo 1/5 variables

**Variables actuales**:
1. ✅ fc_debt_ratio (deuda externa/total)

**Variables faltantes (4/5)**:
2. ❌ swap_access (acceso líneas swap Fed/ECB/PBOC)
3. ❌ sdr_weight (peso en canasta SDR)
4. ❌ fx_reserves_share (participación en reservas globales COFER)
5. ❌ sov_rating_norm (rating soberano normalizado)

### Plan de Acción

#### Variable 2: swap_access
**Fuente**: Fed, ECB, PBOC announcements
**Método**: Codificación manual

**Valores**:
- Standing swap lines permanent (1.0): USA, EUR, UK, JPN, CHE, CAN
- Temporal facilities (0.5): Activados durante crisis (2008, 2020)
- Sin acceso (0.0): Resto

**Esfuerzo**: 1 hora

---

#### Variable 3: sdr_weight
**Fuente**: IMF SDR basket 2023-2027
**Método**: Codificación manual

**Valores fijos**:
- USD: 43.38%
- EUR: 29.31%
- CNY: 12.28%
- JPY: 7.59%
- GBP: 7.44%
- Resto: 0%

**Esfuerzo**: 30 minutos

---

#### Variable 4: fx_reserves_share
**Fuente**: IMF COFER (Currency Composition of Foreign Exchange Reserves)
**URL**: https://data.imf.org/?sk=E6A5F467-C14B-4AA8-9F6D-5A09EC4E62A4
**Método**: Descarga manual Excel + asignación a países emisores

**Valores aproximados** (Q4 2023):
- USD: ~60%
- EUR: ~20%
- JPY: ~6%
- GBP: ~5%
- CNY: ~3%
- Otros: ~6%

**Esfuerzo**: 1 hora

---

#### Variable 5: sov_rating_norm (OPCIONAL)
**Fuente**: Trading Economics o datasets académicos
**Método**: Web scraping o descarga manual

**Esfuerzo**: 2 horas

**Decisión**: ¿Incluir o dejar CH con 4/5?

---

### Resultado Esperado CH

**Archivo objetivo**: `data/processed/CH.csv`

**Estructura**:
```
iso3, country, year, fc_debt_ratio, swap_access, sdr_weight,
fx_reserves_share, [sov_rating_norm]
```

**Esfuerzo total**: 2.5 - 4.5 horas

---

## ⚙️ FASE 3: Base SMC (State Mediating Capacity)

### Estado Actual
⚠️ **MUY INCOMPLETA** - Solo 2/7 variables

**Variables actuales**:
1. ✅ mva_pct_gdp (manufactura % PIB)
2. ⚠️ gfcf_public_pct_gdp (PROXY - 20% de inversión total)

**Variables faltantes (5/7)**:
3. ❌ public_emp_pct (empleo público %)
4. ❌ cbi_inverted (independencia banco central invertida)
5. ❌ kaopen_inverted (apertura cuenta capital invertida)
6. ❌ fdi_regulation_index (restricciones IED)
7. ❌ monetary_sov_index (soberanía monetaria compuesta)

### Plan de Acción

#### Variable 5: kaopen_inverted
**Fuente**: Chinn-Ito Index
**URL**: http://web.pdx.edu/~ito/Chinn-Ito_website.htm
**Método**: Descarga Excel

**Cobertura**: ~180 países, 1970-2022
**Esfuerzo**: 15 minutos

---

#### Variable 6: fdi_regulation_index
**Fuente**: OECD FDI Restrictiveness Index
**URL**: https://www.oecd.org/investment/fdiindex.htm
**Método**: Descarga Excel o OECD.Stat

**Cobertura**: ~85 países (OECD + grandes economías), 1997-2023
**Esfuerzo**: 30 minutos

---

#### Variable 4: cbi_inverted
**Fuente**: Garriga Central Bank Independence Index
**Paper**: Garriga (2016), International Interactions
**Método**: Harvard Dataverse download

**Cobertura**: ~180 países, 1970-2012
**Problema**: Desactualizado (termina 2012)
**Esfuerzo**: 1 hora + actualización manual 2013-2023

---

#### Variable 3: public_emp_pct
**Fuente**: OECD.Stat - Public Sector Employment
**Método**: OECD API o descarga manual

**Cobertura**: ~35 países OECD
**Problema**: Solo OECD members
**Esfuerzo**: 1 hora

**Alternativa para NO-OECD**: ILO ILOSTAT (parcial)

---

#### Variable 7: monetary_sov_index
**Fuente**: Ilzetzki-Reinhart-Rogoff Exchange Rate Classifications
**URL**: http://www.carmenreinhart.com/data/
**Método**: Descarga Excel + construcción índice compuesto

**Componentes**:
- Régimen cambiario (1-15 scale)
- Dolarización oficial
- Convertibilidad

**Esfuerzo**: 2 horas

---

### Resultado Esperado SMC

**Archivo objetivo**: `data/processed/SMC.csv`

**Estructura**:
```
iso3, country, year, mva_pct_gdp, gfcf_public_pct_gdp,
public_emp_pct, cbi_inverted, kaopen_inverted,
fdi_regulation_index, monetary_sov_index
```

**Esfuerzo total**: 5-6 horas

---

## 🔗 FASE 4: Integración ESR → DD_adj

### Objetivo
Ajustar dimensión DD (Distributive Dependency) con ESR

### Fórmula
```
DD_adj = DD × (1 + 0.5 × (1 - ESR))
```

**Interpretación**:
- ESR alto (buena provisión social) → DD_adj ≈ DD
- ESR bajo (mala provisión social) → DD_adj > DD (mayor dependencia)

### Proceso

1. **Calcular ESR normalizado [0,1]**:
   ```r
   ESR_index = (health_norm + education_norm + flfp_norm +
                mmr_norm + food_norm) / 5
   ```

2. **Merge ESR con SDI 1.5**:
   ```r
   # De MACRODATABASE_V8
   DD_original <- sdi %>% select(iso3, year, DD)

   # De ESR.csv
   ESR_index <- esr %>% select(iso3, year, ESR_index)

   # Merge
   merged <- DD_original %>% left_join(ESR_index)
   ```

3. **Calcular DD_adj**:
   ```r
   merged <- merged %>%
     mutate(DD_adj = DD * (1 + 0.5 * (1 - ESR_index)))
   ```

### Archivo Resultado
`data/processed/DD_adjusted.csv`

**Esfuerzo**: 1 hora

---

## 🔗 FASE 5: Integración CH → FD_adj

### Objetivo
Ajustar dimensión FD (Financial Dependency) con CH

### Fórmula
```
FD_adj = FD × (1 + 0.5 × (1 - CH))
```

**Interpretación**:
- CH alto (moneda hegemónica) → FD_adj ≈ FD
- CH bajo (moneda periférica) → FD_adj > FD (mayor dependencia)

### Proceso

1. **Calcular CH normalizado [0,1]**:
   ```r
   CH_index = (fc_debt_norm + swap_access + sdr_weight +
               fx_reserves_norm + [sov_rating_norm]) / 4 o 5
   ```

2. **Merge CH con SDI 1.5**:
   ```r
   FD_original <- sdi %>% select(iso3, year, FD)
   CH_index <- ch %>% select(iso3, year, CH_index)

   merged <- FD_original %>% left_join(CH_index)
   ```

3. **Calcular FD_adj**:
   ```r
   merged <- merged %>%
     mutate(FD_adj = FD * (1 + 0.5 * (1 - CH_index)))
   ```

### Archivo Resultado
`data/processed/FD_adjusted.csv`

**Esfuerzo**: 1 hora

---

## 🎯 FASE 6: Calcular SDI v2.0

### Dimensiones SDI v2.0 (6)

1. **CD** - Commercial Dependency (sin cambios)
2. **FD_adj** - Financial Dependency ajustado por CH ✨ NUEVO
3. **PD** - Productive Dependency (sin cambios)
4. **TD** - Technological Dependency (sin cambios)
5. **ND** - Network Dependency (sin cambios)
6. **DD_adj** - Distributive Dependency ajustado por ESR ✨ NUEVO

### Método: PCA (Principal Component Analysis)

```r
# Normalizar dimensiones [0,1]
data_normalized <- data %>%
  mutate(
    CD_norm = normalize(CD),
    FD_adj_norm = normalize(FD_adj),
    PD_norm = normalize(PD),
    TD_norm = normalize(TD),
    ND_norm = normalize(ND),
    DD_adj_norm = normalize(DD_adj)
  )

# PCA
pca_result <- prcomp(
  data_normalized %>% select(CD_norm, FD_adj_norm, PD_norm,
                             TD_norm, ND_norm, DD_adj_norm),
  scale = TRUE
)

# Extraer PC1 como SDI v2.0
data$SDI_v2.0 <- pca_result$x[,1]

# Normalizar [0,1]
data$SDI_v2.0_norm <- normalize(data$SDI_v2.0)
```

### Archivo Resultado
`data/processed/SDI_v2.0.csv`

**Esfuerzo**: 2 horas

---

## 📊 FASE 7: Actualizar MACRODATABASE

### Objetivo
Crear nueva MACRODATABASE con:
- Todas las variables SDI 1.5 originales
- Nuevas dimensiones: FD_adj, DD_adj
- Nuevo índice: SDI_v2.0
- Expansión geográfica (si aplica)

### Estructura

```
MACRODATABASE_V9.csv o MACRODATABASE_SDI_2.0.csv

Columnas originales (153) +
- FD_adj
- DD_adj
- ESR_index
- CH_index
- SDI_v2.0
- SDI_v2.0_norm
```

### Esfuerzo
2 horas

---

## 📁 FASE 8: Datos Secundarios (SUPPORT_DATA)

### Objetivo
Documentar variables esporádicas que NO entran en índices principales

### Variables

1. **slums** (slum_population_pct_inverted)
   - 65.1% missing
   - Datos esporádicos (cada 5-10 años)
   - Uso: Comparaciones puntuales, fundamentación escritos

2. **uhc_index** (cobertura salud universal WHO)
   - No descargado aún
   - Serie limitada: 2000, 2005, 2010, 2015, 2017, 2019, 2021

3. **social_prot_coverage** (ILO)
   - No descargado aún
   - Requiere descarga manual

### Archivos

```
data/support/
├── slums.csv                    # Ya existe
├── slums_coverage.md            # Documentación
├── uhc_index.csv                # Si se descarga
├── social_prot_coverage.csv     # Si se descarga
└── SUPPORT_DATA_NOTES.md        # Metodología
```

**Esfuerzo**: 1 hora documentación

---

## 🖥️ FASE 9: Dashboard Actualizado

### Objetivo
Actualizar frontend con MACRODATABASE_V9 / SDI_2.0

### Componentes a Actualizar

1. **Carga de datos**: Apuntar a nueva MACRODATABASE
2. **Visualizaciones SDI**: Incluir SDI v2.0 vs SDI v1.5
3. **Nuevas dimensiones**: FD_adj, DD_adj visualizables
4. **Expansión geográfica**: Si se agregaron países
5. **Dimensiones auxiliares**: CH, ESR, SMC como tabs adicionales

### Esfuerzo
3-5 horas

---

## ⏱️ RESUMEN ESFUERZO TOTAL

| Fase | Descripción | Esfuerzo | Prioridad |
|------|-------------|----------|-----------|
| 0 | Expansión geográfica SDI 1.5 | ❓ TBD | MEDIA |
| 1 | Base ESR | ✅ 0h (completa) | ALTA |
| 2 | Base CH | 2.5-4.5h | ALTA |
| 3 | Base SMC | 5-6h | ALTA |
| 4 | Integración ESR → DD_adj | 1h | ALTA |
| 5 | Integración CH → FD_adj | 1h | ALTA |
| 6 | Calcular SDI v2.0 | 2h | ALTA |
| 7 | Actualizar MACRODATABASE | 2h | ALTA |
| 8 | Documentar SUPPORT_DATA | 1h | BAJA |
| 9 | Dashboard actualizado | 3-5h | MEDIA |
| **TOTAL** | **18-24 horas** | **sin Fase 0** | |

---

## 🎯 ORDEN DE EJECUCIÓN RECOMENDADO

### PASO 1: Completar Dimensiones Auxiliares (8-11h)
1. ✅ ESR completa
2. 🔨 CH: Descargar 4 variables faltantes (2.5-4.5h)
3. 🔨 SMC: Descargar 5 variables faltantes (5-6h)

**Resultado**: 3 bases separadas completas

---

### PASO 2: Integrar y Calcular SDI v2.0 (4h)
4. 🔨 ESR → DD_adj (1h)
5. 🔨 CH → FD_adj (1h)
6. 🔨 Calcular SDI v2.0 PCA (2h)

**Resultado**: SDI v2.0 calculado para países actuales

---

### PASO 3: Consolidar y Documentar (3h)
7. 🔨 Actualizar MACRODATABASE (2h)
8. 📝 Documentar SUPPORT_DATA (1h)

**Resultado**: Base de datos completa y documentada

---

### PASO 4: Dashboard (3-5h)
9. 🔨 Actualizar frontend (3-5h)

**Resultado**: Dashboard funcional con SDI v2.0

---

### PASO 5 (OPCIONAL): Expansión Geográfica
0. 🔨 Agregar 6 países a SDI 1.5 (TBD)

**Resultado**: Cobertura ampliada

---

## ❓ DECISIONES PENDIENTES

### 1. Expansión Geográfica Timing
**¿Cuándo agregar VNM, IDN, TUR, RUS, EGY, PHL?**

- **Opción A**: Antes de completar CH/SMC
  - Pro: Todo junto desde inicio
  - Contra: Requiere datos SDI 1.5 base (CD, FD, PD, TD, ND, DD)

- **Opción B**: Después de SDI v2.0 funcional con 37 actuales
  - Pro: Primero consolida lo que tenemos
  - Contra: Dos iteraciones

**Recomendación**: Opción B (después)

---

### 2. Variables CH/SMC Opcionales
**¿Incluir variables difíciles?**

- CH: sov_rating_norm (2h scraping) - ¿Sí o No?
- SMC: public_emp_pct (solo OECD) - ¿Buscar alternativa o excluir?
- SMC: cbi_inverted (desactualizado 2012) - ¿Actualizar manual o excluir?

**Recomendación**:
- CH: 4/5 suficiente (excluir sov_rating)
- SMC: 5/7 con KAOPEN, FDI, CBI, monetary_sov + 2 actuales

---

### 3. SUPPORT_DATA Expansion
**¿Descargar uhc_index y social_prot?**

- Esfuerzo: 4-5h adicionales
- Beneficio: Fundamentación papers, NO para índices

**Recomendación**: BAJA prioridad, solo si sobra tiempo

---

## ✅ PRÓXIMO PASO INMEDIATO

**¿Empezamos con PASO 1 - Completar CH?**

1. Codificar swap_access (1h)
2. Codificar sdr_weight (30min)
3. Descargar COFER fx_reserves_share (1h)

**Resultado**: CH 4/5 variables → Base CH.csv completa

**¿Procedemos?**

---

**Fin del Plan Maestro**
