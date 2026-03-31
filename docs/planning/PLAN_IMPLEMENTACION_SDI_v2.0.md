# 🎯 PLAN DE IMPLEMENTACIÓN SDI v2.0

**Fecha**: 23 Marzo 2026
**Decisión**: Implementar SDI v2.0 con ajustes ESR_v2 → DD y FD_v2.0 → FD_adj
**Estado**: Aprobado ✅

---

## 📊 ARQUITECTURA SDI v2.0 (FINAL)

### **Fórmula:**
```r
SDI_v2.0 = PCA(CD, FD_adj, PD, TD, ND, DD_adj)
```

### **Ajustes:**
```r
# 1. Reconstruir FD con deuda en moneda EXTRANJERA
FD_v2.0 = (1/3) × [fc_debt_ratio_norm + Capital_Flight_norm + XR_Volatility_norm]

# 2. Modular FD con CH
FD_adj = FD_v2.0 × (1 + 0.5 × (1 - CH))

# 3. Modular DD con ESR
DD_adj = DD × (1 + 0.5 × (1 - ESR_v2))

# 4. Calcular SDI v2.0 con PCA
SDI_v2.0 = PCA(CD, FD_adj, PD, TD, ND, DD_adj)
```

### **Variables auxiliares:**
```r
# ESR_v2 (mejorado con life_expectancy)
ESR_v2 = (life_expectancy_norm + education_exp_norm + flfp_norm + mmr_norm + food_norm) / 5

# CH (ya calculado)
CH = (fc_debt_inverted + sdr_weight_norm + swap_access + fx_reserves_share_norm) / 4
```

---

## 🔄 CAMBIOS RESPECTO A SDI v1.5

| Componente | SDI v1.5 | SDI v2.0 | Justificación |
|------------|----------|----------|---------------|
| **FD** | Debt_ratio (total) | fc_debt_ratio (extranjera) | Captura vulnerabilidad, no solo financiarización |
| **FD_adj** | FD sin ajustar | FD × f(CH) | CH modera vulnerabilidad financiera |
| **DD_adj** | DD sin ajustar | DD × f(ESR) | ESR modera dependencia distributiva |
| **ESR** | health_exp (gasto) | life_expectancy (resultado) | Mide provisión real, no solo esfuerzo fiscal |
| **Dimensiones PCA** | 6 (sin ajustes) | 6 (2 ajustadas) | Integra factores estructurales |

---

## 📋 TAREAS DE IMPLEMENTACIÓN

### **TAREA 1: Reconstruir FD_v2.0** ⏱️ 30 min

**Script**: `scripts/02_calculate_FD_v2.0.R`

**Objetivo**: Reemplazar Debt_ratio por fc_debt_ratio

**Input:**
- `data/processed/CH.csv` (fc_debt_ratio ya existe)
- `scripts/SDI-Lopez-2025/01_data/raw/MACRODATABASE_V8_OFFICIAL.csv` (FD_comp2, FD_comp3)

**Proceso:**
```r
# 1. Cargar fc_debt_ratio de CH.csv
fc_debt <- CH %>% select(iso3, year, fc_debt_ratio)

# 2. Cargar otros componentes de FD
fd_components <- MACRODATABASE %>%
  select(iso3, year, FD_comp2, FD_comp3) # Capital_Flight, XR_Volatility

# 3. Normalizar fc_debt_ratio [0,1] percentil 5-95
fc_debt_norm <- normalize_p95(fc_debt_ratio)

# 4. Calcular FD_v2.0
FD_v2.0 = (fc_debt_norm + FD_comp2_norm + FD_comp3_norm) / 3
```

**Output:**
- `data/processed/FD_v2.0_panel.csv`

**Verificación:**
- USA: FD_v2.0 debe ser BAJO (fc_debt ≈ 0)
- Perú: FD_v2.0 debe ser ALTO (fc_debt ≈ 0.57)
- Correlación CH × FD_v2.0 debe ser NEGATIVA

---

### **TAREA 2: Calcular ESR_v2** ⏱️ 15 min

**Script**: `scripts/02_calculate_ESR_v2.R`

**Objetivo**: Usar life_expectancy en lugar de health_exp

**Input:**
- `data/input/ESR/life_expectancy.csv` (ya descargado)
- `data/processed/ESR_with_index.csv` (education, flfp, mmr, food)

**Proceso:**
```r
# 1. Normalizar life_expectancy [0,1] percentil 5-95
life_exp_norm <- normalize_p95(life_expectancy)

# 2. Tomar otros componentes ya normalizados
education_norm, flfp_norm, mmr_norm, food_norm

# 3. Calcular ESR_v2
ESR_v2 = (life_exp_norm + education_norm + flfp_norm + mmr_norm + food_norm) / 5
```

**Output:**
- `data/processed/ESR_v2_panel.csv`

**Verificación:**
- China: ESR_v2 sube vs ESR_v1 (+5 ranking)
- USA: ESR_v2 baja vs ESR_v1 (-13 ranking)
- Correlación ESR_v2 × DD debe ser NEGATIVA (-0.85)

---

### **TAREA 3: Calcular DD_adj** ⏱️ 20 min

**Script**: `scripts/03_calculate_DD_adj.R`

**Objetivo**: Ajustar DD con ESR_v2

**Input:**
- `scripts/SDI-Lopez-2025/01_data/raw/MACRODATABASE_V8_OFFICIAL.csv` (DD)
- `data/processed/ESR_v2_panel.csv`

**Proceso:**
```r
# 1. Merge DD con ESR_v2
data <- DD_raw %>%
  left_join(ESR_v2, by = c("iso3", "year"))

# 2. Aplicar ajuste
DD_adj = DD × (1 + 0.5 × (1 - ESR_v2))

# 3. Verificar dirección
# Bajo ESR → DD_adj SUBE (más dependencia)
# Alto ESR → DD_adj BAJA (menos dependencia)
```

**Output:**
- `data/processed/DD_adjusted_panel.csv`

**Verificación:**
- Tailandia (ESR bajo): DD_adj > DD original
- USA (ESR alto): DD_adj ≈ DD original
- China (ESR sube con v2): DD_adj baja más

---

### **TAREA 4: Calcular FD_adj** ⏱️ 20 min

**Script**: `scripts/03_calculate_FD_adj.R`

**Objetivo**: Ajustar FD_v2.0 con CH

**Input:**
- `data/processed/FD_v2.0_panel.csv`
- `data/processed/CH.csv`

**Proceso:**
```r
# 1. Merge FD_v2.0 con CH
data <- FD_v2.0 %>%
  left_join(CH, by = c("iso3", "year"))

# 2. Aplicar ajuste
FD_adj = FD_v2.0 × (1 + 0.5 × (1 - CH))

# 3. Verificar dirección
# Bajo CH → FD_adj SUBE (más vulnerabilidad)
# Alto CH → FD_adj BAJA (menos vulnerabilidad)
```

**Output:**
- `data/processed/FD_adjusted_panel.csv`

**Verificación:**
- Perú (CH bajo): FD_adj >> FD_v2.0 (+46%)
- USA (CH alto): FD_adj ≈ FD_v2.0 (+12%)
- Correlación CH × FD_adj debe ser negativa

---

### **TAREA 5: Calcular SDI v2.0** ⏱️ 45 min

**Script**: `scripts/04_calculate_SDI_v2.0.R`

**Objetivo**: PCA con 6 dimensiones (2 ajustadas)

**Input:**
- `scripts/SDI-Lopez-2025/01_data/raw/MACRODATABASE_V8_OFFICIAL.csv` (CD, PD, TD, ND)
- `data/processed/FD_adjusted_panel.csv`
- `data/processed/DD_adjusted_panel.csv`

**Proceso:**
```r
# 1. Merge todas las dimensiones
sdi_data <- MACRODATABASE %>%
  select(iso3, pais, year, CD, PD, TD, ND) %>%
  left_join(FD_adjusted, by = c("iso3", "year")) %>%
  left_join(DD_adjusted, by = c("iso3", "year"))

# 2. Filtrar observaciones completas
sdi_complete <- sdi_data %>%
  filter(!is.na(CD), !is.na(FD_adj), !is.na(PD),
         !is.na(TD), !is.na(ND), !is.na(DD_adj))

# 3. PCA
pca_input <- sdi_complete %>%
  select(CD, FD_adj, PD, TD, ND, DD_adj)

pca_result <- PCA(pca_input, scale.unit = TRUE, ncp = 6, graph = FALSE)

# 4. Extraer PC1
PC1 <- pca_result$ind$coord[, 1]

# 5. Normalizar a [0, 1]
SDI_v2.0 = (PC1 - min(PC1)) / (max(PC1) - min(PC1))
```

**Output:**
- `data/processed/SDI_v2.0_PANEL.csv`
- `data/processed/SDI_v2.0_loadings.csv`
- `data/processed/SDI_v2.0_variance_explained.csv`

**Verificación:**
- Rango [0, 1]
- PC1 explica >35% varianza
- Rankings coherentes con teoría de dependencia

---

### **TAREA 6: Comparar v1.5 vs v2.0** ⏱️ 30 min

**Script**: `scripts/05_compare_SDI_versions.R`

**Objetivo**: Analizar impacto de cambios metodológicos

**Análisis:**
```r
# 1. Cargar ambas versiones
SDI_v1.5 <- read_csv("scripts/SDI-Lopez-2025/01_data/processed/SDI_v1.5_PANEL.csv")
SDI_v2.0 <- read_csv("data/processed/SDI_v2.0_PANEL.csv")

# 2. Comparaciones
- Correlación v1.5 × v2.0
- Cambios en rankings (top 10, bottom 10)
- Cambios por país clave (USA, CHN, DEU, ARG, PER, THA)
- Scatter plot v1.5 vs v2.0
- Diferencias absolutas y porcentuales
```

**Output:**
- `reports/SDI_v1.5_vs_v2.0_COMPARISON.md`
- `reports/SDI_v2.0_RANKING_CHANGES.csv`
- `reports/visualizations/SDI_v1.5_vs_v2.0_scatter.png`

---

### **TAREA 7: Generar reportes** ⏱️ 30 min

**Scripts:**
- `scripts/06_generate_reports_v2.0.R`
- `scripts/07_generate_visualizations_v2.0.R`

**Outputs:**

**Reportes:**
- `reports/SDI_v2.0_METHODOLOGY.md` (documentación metodológica)
- `reports/SDI_v2.0_RESULTS.md` (resultados principales)
- `reports/SDI_v2.0_COUNTRY_PROFILES.md` (perfiles por país)

**Visualizaciones:**
- Mapas mundiales (SDI v2.0, FD_adj, DD_adj)
- Rankings por dimensión
- Series temporales países clave
- Scatter plots (CH × FD, ESR × DD)

---

## ⏱️ CRONOGRAMA

| Tarea | Duración | Acumulado |
|-------|----------|-----------|
| 1. FD_v2.0 | 30 min | 0:30 |
| 2. ESR_v2 | 15 min | 0:45 |
| 3. DD_adj | 20 min | 1:05 |
| 4. FD_adj | 20 min | 1:25 |
| 5. SDI v2.0 | 45 min | 2:10 |
| 6. Comparación | 30 min | 2:40 |
| 7. Reportes | 30 min | 3:10 |

**Total estimado**: ~3 horas

---

## ✅ CRITERIOS DE ÉXITO

### **1. Verificaciones Técnicas:**
- [ ] FD_v2.0: Correlación CH × FD < -0.3 (negativa)
- [ ] ESR_v2: Correlación ESR × DD < -0.7 (fuerte negativa)
- [ ] FD_adj: Perú aumenta +40-50%, USA aumenta +10-15%
- [ ] DD_adj: Tailandia aumenta +20-30%, USA aumenta <15%
- [ ] SDI v2.0: PC1 explica >35% varianza
- [ ] SDI v2.0: Rango [0, 1], sin valores NA críticos

### **2. Verificaciones Conceptuales:**
- [ ] USA: SDI_v2.0 > SDI_v1.5 (sube por FD_v2.0 y ESR_v2 bajos)
- [ ] China: SDI_v2.0 < SDI_v1.5 (baja por ESR_v2 alto)
- [ ] Perú/Argentina: SDI_v2.0 > SDI_v1.5 (suben por CH bajo)
- [ ] Rankings coherentes con teoría de dependencia

### **3. Documentación:**
- [ ] Metodología completa documentada
- [ ] Comparación v1.5 vs v2.0 clara
- [ ] Justificación teórica de cambios
- [ ] Limitaciones explicitadas

---

## 🚀 PRÓXIMO PASO

**Ejecutar TAREA 1**: Reconstruir FD_v2.0 con fc_debt_ratio

```bash
cd /Users/emiliano/Desktop/Dependency_Lab_3.0
Rscript scripts/02_calculate_FD_v2.0.R
```

---

**Preparado por**: Claude + Emiliano
**Fecha**: 23 Marzo 2026
**Estado**: Listo para implementar ✅
