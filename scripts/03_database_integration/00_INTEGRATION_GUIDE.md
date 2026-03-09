# 📘 GUÍA DE INTEGRACIÓN: SDI v2.0 → MACRODATABASE V9

**Fecha**: Marzo 9, 2026
**Propósito**: Integrar CH, ESR, SMC y SDI v2.0 a la MACRODATABASE
**Input**: MACRODATABASE_V8_OFFICIAL.csv (160 columnas, 31 países)
**Output**: MACRODATABASE_V9_OFFICIAL.csv (180+ columnas, 42 países)

---

## 🎯 VISIÓN GENERAL DEL PROCESO

```
MACRODATABASE_V8_OFFICIAL.csv (160 cols, 31 países)
    ↓
[PASO 1] Cargar y validar V8
    ↓
[PASO 2] Agregar 20 variables nuevas (CH/ESR/SMC)
    ↓
[PASO 3] Agregar 3 índices (CH_index, ESR_index, SMC_index)
    ↓
[PASO 4] Recalcular FD_adj y DD_adj
    ↓
[PASO 5] Recalcular SDI v2.0 con PCA
    ↓
[PASO 6] Expandir a 42 países (agregar 11 nuevos)
    ↓
[PASO 7] Validar y guardar V9
    ↓
MACRODATABASE_V9_OFFICIAL.csv (180+ cols, 42 países)
```

---

## 📊 ESTRUCTURA DE COLUMNAS

### MACRODATABASE V8 (160 columnas actuales)
- Columnas 1-126: Variables económicas básicas
- Columnas 127-133: **6 dimensiones SDI v1.5** (CD, FD, PD, TD, ND, DD)
- Columna 133: **SDI v1.5**
- Columnas 134-160: Variables adicionales

### MACRODATABASE V9 (agregar ~23 columnas)

#### Nuevas columnas a agregar (posiciones 161-183):
```
161. fc_debt_ratio              # CH component 1
162. swap_access                 # CH component 2
163. sdr_weight                  # CH component 3
164. fx_reserves_share           # CH component 4
165. sov_rating_norm             # CH component 5
166. CH_index                    # ← ÍNDICE CH

167. health_exp_pct_gdp          # ESR component 1
168. education_exp_pct_gdp       # ESR component 2
169. social_prot_coverage        # ESR component 3
170. slum_population_pct_inv     # ESR component 4
171. flfp_rate                   # ESR component 5
172. mmr_inverted                # ESR component 6
173. uhc_index_norm              # ESR component 7
174. food_production_norm        # ESR component 8
175. ESR_index                   # ← ÍNDICE ESR

176. public_emp_pct              # SMC component 1
177. cbi_inverted                # SMC component 2
178. gfcf_public_pct_gdp         # SMC component 3
179. kaopen_inverted             # SMC component 4
180. fdi_regulation_index        # SMC component 5
181. monetary_sov_index          # SMC component 6
182. mva_pct_gdp                 # SMC component 7
183. SMC_index                   # ← ÍNDICE SMC

184. FD_adj                      # ← DIMENSIÓN AJUSTADA
185. DD_adj                      # ← DIMENSIÓN AJUSTADA
186. SDI_v2_0                    # ← SDI v2.0 (NUEVO!)
187. quadrant                    # ← Cuadrante SDI × SMC
```

---

## 🔧 PASOS DETALLADOS

### PASO 1: Cargar y Validar V8
**Script**: `01_load_validate_v8.R`

```r
# Cargar V8
v8 <- read_csv("MACRODATABASE_V8_OFFICIAL.csv")

# VALIDACIONES
✓ Verificar 160 columnas
✓ Verificar 1,219 filas (31 países × años)
✓ Verificar que existan: CD, FD, PD, TD, ND, DD, SDI
✓ Verificar rango años: 1996-2023
✓ Verificar países: 31 (ARG a USA)

# OUTPUT
- Reporte de validación
- Estadísticas descriptivas
- Lista de países y años
```

**Usuario verifica**: ✓ Confirmar que V8 está completo

---

### PASO 2: Agregar 20 Variables Nuevas
**Script**: `02_merge_new_variables.R`

```r
# Cargar datos procesados de extracción
ch_data <- read_csv("../../data/input/CH/[all_5_components].csv")
esr_data <- read_csv("../../data/input/ESR/[all_8_components].csv")
smc_data <- read_csv("../../data/input/SMC/[all_7_components].csv")

# MERGE por iso3 + year
v8_extended <- v8 %>%
  left_join(ch_data, by = c("iso3", "year")) %>%
  left_join(esr_data, by = c("iso3", "year")) %>%
  left_join(smc_data, by = c("iso3", "year"))

# VALIDACIONES
✓ Verificar merge correcto (sin duplicados)
✓ Verificar missing data por variable
✓ Verificar que iso3 + year sean únicos
✓ Mostrar cobertura por variable

# OUTPUT
- Columnas: 160 → 180
- Reporte de missing data
- Estadísticas de cada nueva variable
```

**Usuario verifica**:
- ✓ Ver tabla de cobertura
- ✓ Confirmar que 20 variables se agregaron
- ✓ Revisar missing data (esperado en algunos casos)

---

### PASO 3: Agregar Índices CH, ESR, SMC
**Script**: `03_add_indices.R`

```r
# Cargar índices calculados
ch_index <- read_csv("../../data/processed/SDI_v2.0/CH_index_panel.csv")
esr_index <- read_csv("../../data/processed/SDI_v2.0/ESR_index_panel.csv")
smc_index <- read_csv("../../data/processed/SDI_v2.0/SMC_index_panel.csv")

# MERGE
v8_with_indices <- v8_extended %>%
  left_join(ch_index %>% select(iso3, year, CH_index), by = c("iso3", "year")) %>%
  left_join(esr_index %>% select(iso3, year, ESR_index), by = c("iso3", "year")) %>%
  left_join(smc_index %>% select(iso3, year, SMC_index), by = c("iso3", "year"))

# VALIDACIONES
✓ Verificar que CH_index está en [0, 1]
✓ Verificar que ESR_index está en [0, 1]
✓ Verificar que SMC_index está en [0, 1]
✓ Calcular correlaciones entre índices

# OUTPUT
- Columnas: 180 → 183
- Matriz de correlaciones (CH × ESR × SMC)
- Distribución de índices (histogramas)
```

**Usuario verifica**:
- ✓ Ver distribución de cada índice
- ✓ Confirmar que están normalizados
- ✓ Ver correlaciones (esperamos baja correlación)

---

### PASO 4: Calcular FD_adj y DD_adj
**Script**: `04_calculate_adjustments.R`

```r
# Aplicar fórmulas de ajuste
v8_adjusted <- v8_with_indices %>%
  mutate(
    # FD_adj = FD × (1 + 0.5 × (1 - CH))
    FD_adj = FD * (1 + 0.5 * (1 - CH_index)),

    # DD_adj = DD × (1 + 0.5 × (1 - ESR))
    DD_adj = DD * (1 + 0.5 * (1 - ESR_index))
  )

# VALIDACIONES
✓ Comparar FD vs FD_adj (debe ser FD_adj >= FD)
✓ Comparar DD vs DD_adj (debe ser DD_adj >= DD)
✓ Calcular cambio promedio (%)
✓ Identificar países con mayor ajuste

# OUTPUT
- Columnas: 183 → 185
- Tabla de comparación FD vs FD_adj
- Tabla de comparación DD vs DD_adj
- Ranking de países por magnitud de ajuste
```

**Usuario verifica**:
- ✓ Ver tabla de cambios FD → FD_adj
- ✓ Ver tabla de cambios DD → DD_adj
- ✓ Confirmar que ajustes son razonables

---

### PASO 5: Recalcular SDI v2.0 con PCA
**Script**: `05_recalculate_sdi_v2.R`

```r
# Preparar matriz para PCA (6 dimensiones)
pca_matrix <- v8_adjusted %>%
  select(CD, FD_adj, PD, TD, ND, DD_adj) %>%
  drop_na()

# Correr PCA
pca_result <- prcomp(pca_matrix, center = TRUE, scale. = TRUE)

# Extraer PC1 y normalizar
SDI_v2_0 <- (pca_result$x[, 1] - min(pca_result$x[, 1])) /
            (max(pca_result$x[, 1]) - min(pca_result$x[, 1]))

# Agregar a database
v8_with_sdi_v2 <- v8_adjusted %>%
  mutate(SDI_v2_0 = SDI_v2_0)

# VALIDACIONES
✓ Verificar varianza explicada PC1 (esperamos >35%)
✓ Comparar SDI v1.5 vs SDI v2.0 (correlación esperada ~0.85)
✓ Identificar países con mayor cambio
✓ Ver loadings de PCA

# OUTPUT
- Columnas: 185 → 186
- Varianza explicada por PC1
- Correlación SDI_v1.5 vs SDI_v2.0
- Ranking cambios (top 10 que suben, top 10 que bajan)
- Gráfico scatter SDI_v1.5 vs SDI_v2.0
```

**Usuario verifica**:
- ✓ Ver varianza explicada (debe ser razonable)
- ✓ Ver correlación con v1.5 (esperamos alta pero no perfecta)
- ✓ Revisar países con grandes cambios (¿tiene sentido teóricamente?)

---

### PASO 6: Expandir a 42 Países
**Script**: `06_expand_to_42_countries.R`

```r
# 11 países nuevos a agregar
NEW_COUNTRIES <- c("VNM", "ZAF", "IDN", "TUR", "RUS",
                   "EGY", "PHL", "ECU", "PRY", "URY", "BOL")

# Para cada país nuevo:
# 1. Cargar datos de extracción (CH, ESR, SMC)
# 2. Cargar datos económicos básicos (si existen)
# 3. Calcular dimensiones básicas (CD, FD, PD, TD, ND, DD)
# 4. Aplicar ajustes (FD_adj, DD_adj)
# 5. Calcular SDI v2.0

# OPCIONES:
# A) Si hay datos completos → calcular todo
# B) Si faltan datos básicos → dejar NA en dimensiones antiguas,
#    pero incluir CH/ESR/SMC/SDI_v2.0

# VALIDACIONES
✓ Verificar que 11 países se agregaron
✓ Verificar cobertura de datos por país nuevo
✓ Comparar estadísticas: 31 países vs 42 países

# OUTPUT
- Filas: ~1,219 → ~1,680 (42 países × 40 años)
- Reporte de cobertura por país nuevo
- Warning si hay muchos NAs
```

**Usuario verifica**:
- ✓ Ver tabla de cobertura de 11 países nuevos
- ✓ Decidir: ¿incluir países con datos incompletos?
- ✓ Confirmar expansión

---

### PASO 7: Agregar Cuadrante de Matriz
**Script**: `07_add_matrix_quadrant.R`

```r
# Calcular mediana SDI v2.0 y SMC
sdi_median <- median(v9$SDI_v2_0, na.rm = TRUE)
smc_median <- median(v9$SMC_index, na.rm = TRUE)

# Asignar cuadrante
v9 <- v9 %>%
  mutate(
    quadrant = case_when(
      SDI_v2_0 <= sdi_median & SMC_index >= smc_median ~ "I - Non-Hegemonic Autonomy",
      SDI_v2_0 <= sdi_median & SMC_index < smc_median ~ "II - Hegemonic Centers",
      SDI_v2_0 > sdi_median & SMC_index < smc_median ~ "III - Subordinate Periphery",
      SDI_v2_0 > sdi_median & SMC_index >= smc_median ~ "IV - Contested Semi-Periphery"
    )
  )

# VALIDACIONES
✓ Contar países por cuadrante
✓ Verificar que suman 42 países
✓ Mostrar países representativos por cuadrante

# OUTPUT
- Columnas: 186 → 187
- Distribución por cuadrante
- Lista de países por cuadrante
```

**Usuario verifica**:
- ✓ Ver distribución por cuadrante
- ✓ Confirmar que clasificación tiene sentido teórico

---

### PASO 8: Validación Final y Guardado
**Script**: `08_validate_and_save_v9.R`

```r
# VALIDACIONES FINALES
✓ Verificar 187 columnas
✓ Verificar ~1,680 filas (42 países)
✓ Verificar que no hay duplicados (iso3 + year únicos)
✓ Calcular % missing por columna
✓ Verificar que SDI v2.0 está normalizado [0, 1]
✓ Crear diccionario de variables

# GUARDADO
write_csv(v9, "MACRODATABASE_V9_OFFICIAL.csv")

# OUTPUTS ADICIONALES
- Diccionario de variables (187 columnas explicadas)
- Reporte de cambios V8 → V9
- Estadísticas comparativas
- Log de validación
```

**Usuario verifica**:
- ✓ Revisar diccionario de variables
- ✓ Confirmar que V9 está completo
- ✓ Ver reporte de cambios

---

## 📋 CHECKLIST DE INTEGRACIÓN

### Antes de empezar
- [ ] MACRODATABASE_V8_OFFICIAL.csv existe
- [ ] Scripts de extracción ejecutados (20 archivos CSV creados)
- [ ] Scripts de procesamiento ejecutados (CH, ESR, SMC calculados)
- [ ] Backup de V8 creado

### Durante el proceso
- [ ] PASO 1 completado ✓
- [ ] PASO 2 completado ✓
- [ ] PASO 3 completado ✓
- [ ] PASO 4 completado ✓
- [ ] PASO 5 completado ✓
- [ ] PASO 6 completado ✓
- [ ] PASO 7 completado ✓
- [ ] PASO 8 completado ✓

### Después de completar
- [ ] MACRODATABASE_V9_OFFICIAL.csv creado
- [ ] Validación final pasada
- [ ] Diccionario de variables generado
- [ ] Reporte de integración guardado
- [ ] Commit en git

---

## 🚨 PUNTOS CRÍTICOS DE ATENCIÓN

1. **Missing Data**: Es normal tener NAs en algunas variables nuevas. Documentar cuáles y cuánto.

2. **Países Nuevos**: Los 11 países nuevos pueden tener menos datos históricos. Decidir umbral mínimo de cobertura.

3. **Correlación SDI v1.5 vs v2.0**: Esperamos correlación alta (~0.80-0.90) pero no perfecta. Si es muy baja (<0.70), revisar.

4. **Ajustes FD/DD**: Los ajustes deberían aumentar la dependencia (FD_adj > FD, DD_adj > DD). Si no, revisar fórmulas.

5. **Cuadrantes**: Verificar que países clave estén en cuadrantes esperados (ej: USA en II, China en I, Argentina en III).

---

## 📊 MÉTRICAS DE ÉXITO

| Métrica | Objetivo | Verificación |
|---------|----------|--------------|
| Columnas V9 | 187 | ✓ Contar columnas |
| Filas V9 | ~1,680 | ✓ 42 países × ~40 años |
| Missing data | <20% promedio | ✓ Por variable |
| Correlación SDI v1.5 vs v2.0 | 0.80-0.90 | ✓ Scatter plot |
| Varianza PC1 | >35% | ✓ PCA summary |
| Cuadrantes | 4 grupos balanceados | ✓ Distribución |

---

**Próximo paso**: Ejecutar script de integración paso a paso con pausas para verificación del usuario.
