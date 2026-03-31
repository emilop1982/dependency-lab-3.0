# ══════════════════════════════════════════════════════════════════════════
# ANÁLISIS ESTADÍSTICO COMPLETO ESR
# Dependency Lab 3.0 - SDI v2.0
# Fecha: Marzo 12, 2026
# ══════════════════════════════════════════════════════════════════════════

library(dplyr)
library(readr)
library(tidyr)

cat('\n╔═══════════════════════════════════════════════════════════════════╗\n')
cat('║  ANÁLISIS ESTADÍSTICO COMPLETO - ESR                             ║\n')
cat('║  (Expanded Social Reproduction)                                  ║\n')
cat('╚═══════════════════════════════════════════════════════════════════╝\n\n')

# Crear directorios
dir.create('data/processed', recursive = TRUE, showWarnings = FALSE)
dir.create('reports', recursive = TRUE, showWarnings = FALSE)

# ══════════════════════════════════════════════════════════════════════════
# 1. CARGAR DATOS Y CALCULAR ÍNDICE ESR
# ══════════════════════════════════════════════════════════════════════════

cat('1. CARGANDO DATOS Y CALCULANDO ÍNDICE ESR\n')
cat('═══════════════════════════════════════════════════════════════════\n\n')

ESR <- read_csv('data/processed/ESR.csv', show_col_types = FALSE)

# Normalización Min-Max por variable
normalize <- function(x) {
  (x - min(x, na.rm = TRUE)) / (max(x, na.rm = TRUE) - min(x, na.rm = TRUE))
}

# Calcular componentes normalizados
ESR <- ESR %>%
  mutate(
    health_norm = normalize(health_exp_pct_gdp),
    education_norm = normalize(education_exp_pct_gdp),
    flfp_norm = normalize(flfp_rate),
    mmr_norm = mmr_inverted,  # Ya está normalizada
    food_norm = food_production_norm  # Ya está normalizada
  )

# Calcular índice ESR
ESR <- ESR %>%
  mutate(
    ESR_index = (health_norm + education_norm + flfp_norm +
                 mmr_norm + food_norm) / 5
  )

# Guardar
write_csv(ESR, 'data/processed/ESR_with_index.csv')

cat('✅ Índice ESR calculado y guardado\n')
cat(sprintf('   Observaciones: %d\n', nrow(ESR)))
cat(sprintf('   Observaciones con ESR válido: %d (%.1f%%)\n\n',
            sum(!is.na(ESR$ESR_index)),
            sum(!is.na(ESR$ESR_index)) / nrow(ESR) * 100))

# ══════════════════════════════════════════════════════════════════════════
# 2. ESTADÍSTICAS DESCRIPTIVAS GLOBALES
# ══════════════════════════════════════════════════════════════════════════

cat('2. ESTADÍSTICAS DESCRIPTIVAS GLOBALES\n')
cat('═══════════════════════════════════════════════════════════════════\n\n')

stats_global <- ESR %>%
  summarise(
    n_total = n(),
    n_valid = sum(!is.na(ESR_index)),
    n_missing = sum(is.na(ESR_index)),
    missing_pct = n_missing / n_total * 100,

    mean = mean(ESR_index, na.rm = TRUE),
    median = median(ESR_index, na.rm = TRUE),
    sd = sd(ESR_index, na.rm = TRUE),
    cv = sd / mean,

    min = min(ESR_index, na.rm = TRUE),
    p10 = quantile(ESR_index, 0.10, na.rm = TRUE),
    q25 = quantile(ESR_index, 0.25, na.rm = TRUE),
    q50 = quantile(ESR_index, 0.50, na.rm = TRUE),
    q75 = quantile(ESR_index, 0.75, na.rm = TRUE),
    p90 = quantile(ESR_index, 0.90, na.rm = TRUE),
    max = max(ESR_index, na.rm = TRUE)
  )

print(stats_global)

# Guardar
write_csv(stats_global, 'data/processed/ESR_statistics_global.csv')

cat('\n')

# Distribución por quintiles
quintiles <- ESR %>%
  filter(!is.na(ESR_index)) %>%
  mutate(quintile = ntile(ESR_index, 5)) %>%
  group_by(quintile) %>%
  summarise(
    n = n(),
    min_ESR = min(ESR_index),
    max_ESR = max(ESR_index),
    mean_ESR = mean(ESR_index),
    .groups = 'drop'
  )

cat('Distribución por Quintiles:\n')
print(quintiles)

cat('\n')

# ══════════════════════════════════════════════════════════════════════════
# 3. ESTADÍSTICAS POR PAÍS
# ══════════════════════════════════════════════════════════════════════════

cat('3. ESTADÍSTICAS POR PAÍS\n')
cat('═══════════════════════════════════════════════════════════════════\n\n')

stats_by_country <- ESR %>%
  group_by(iso3, country) %>%
  summarise(
    n_years = n(),
    n_valid = sum(!is.na(ESR_index)),
    n_missing = sum(is.na(ESR_index)),
    coverage_pct = n_valid / n_years * 100,

    ESR_mean = mean(ESR_index, na.rm = TRUE),
    ESR_median = median(ESR_index, na.rm = TRUE),
    ESR_sd = sd(ESR_index, na.rm = TRUE),
    ESR_min = min(ESR_index, na.rm = TRUE),
    ESR_max = max(ESR_index, na.rm = TRUE),

    # Tendencia temporal (pendiente regresión lineal)
    trend = if_else(
      n_valid >= 10,
      coef(lm(ESR_index ~ year, data = cur_data()))[2],
      NA_real_
    ),

    .groups = 'drop'
  ) %>%
  arrange(desc(ESR_mean))

# Agregar ranking
stats_by_country <- stats_by_country %>%
  mutate(rank = rank(-ESR_mean, ties.method = 'min', na.last = 'keep'))

cat('TOP 10 Países (Mayor ESR):\n')
print(stats_by_country %>%
      select(rank, iso3, country, ESR_mean, coverage_pct, trend) %>%
      head(10), n = 10)

cat('\n\nBOTTOM 10 Países (Menor ESR):\n')
print(stats_by_country %>%
      select(rank, iso3, country, ESR_mean, coverage_pct, trend) %>%
      tail(10), n = 10)

# Guardar
write_csv(stats_by_country, 'data/processed/ESR_statistics_by_country.csv')

cat('\n')

# ══════════════════════════════════════════════════════════════════════════
# 4. ESTADÍSTICAS POR AÑO (EVOLUCIÓN TEMPORAL)
# ══════════════════════════════════════════════════════════════════════════

cat('4. ESTADÍSTICAS POR AÑO (EVOLUCIÓN TEMPORAL)\n')
cat('═══════════════════════════════════════════════════════════════════\n\n')

stats_by_year <- ESR %>%
  group_by(year) %>%
  summarise(
    n_countries = n(),
    n_valid = sum(!is.na(ESR_index)),
    coverage_pct = n_valid / n_countries * 100,

    ESR_mean = mean(ESR_index, na.rm = TRUE),
    ESR_median = median(ESR_index, na.rm = TRUE),
    ESR_sd = sd(ESR_index, na.rm = TRUE),
    ESR_cv = ESR_sd / ESR_mean,
    ESR_min = min(ESR_index, na.rm = TRUE),
    ESR_max = max(ESR_index, na.rm = TRUE),

    .groups = 'drop'
  )

cat('Evolución Temporal (primeros 5 años):\n')
print(head(stats_by_year, 5))

cat('\n\nEvolución Temporal (últimos 5 años):\n')
print(tail(stats_by_year, 5))

# Guardar
write_csv(stats_by_year, 'data/processed/ESR_statistics_by_year.csv')

cat('\n')

# ══════════════════════════════════════════════════════════════════════════
# 5. ANÁLISIS POR COMPONENTE
# ══════════════════════════════════════════════════════════════════════════

cat('5. ANÁLISIS POR COMPONENTE\n')
cat('═══════════════════════════════════════════════════════════════════\n\n')

# Correlaciones con ESR total
correlations <- ESR %>%
  filter(!is.na(ESR_index)) %>%
  summarise(
    cor_health = cor(health_norm, ESR_index, use = 'complete.obs'),
    cor_education = cor(education_norm, ESR_index, use = 'complete.obs'),
    cor_flfp = cor(flfp_norm, ESR_index, use = 'complete.obs'),
    cor_mmr = cor(mmr_norm, ESR_index, use = 'complete.obs'),
    cor_food = cor(food_norm, ESR_index, use = 'complete.obs')
  )

cat('Correlación de cada componente con ESR total:\n')
print(correlations)

# Estadísticas por componente
component_stats <- ESR %>%
  summarise(
    across(
      c(health_norm, education_norm, flfp_norm, mmr_norm, food_norm),
      list(
        mean = ~mean(., na.rm = TRUE),
        sd = ~sd(., na.rm = TRUE),
        min = ~min(., na.rm = TRUE),
        max = ~max(., na.rm = TRUE)
      ),
      .names = '{.col}_{.fn}'
    )
  ) %>%
  pivot_longer(everything(), names_to = 'stat', values_to = 'value') %>%
  separate(stat, into = c('component', 'statistic'), sep = '_(?=[^_]+$)') %>%
  pivot_wider(names_from = statistic, values_from = value)

cat('\n\nEstadísticas por Componente Normalizado:\n')
print(component_stats)

# Contribución promedio de cada componente
contribution <- ESR %>%
  filter(!is.na(ESR_index)) %>%
  summarise(
    health_contribution = mean(health_norm / ESR_index, na.rm = TRUE) * 100 / 5,
    education_contribution = mean(education_norm / ESR_index, na.rm = TRUE) * 100 / 5,
    flfp_contribution = mean(flfp_norm / ESR_index, na.rm = TRUE) * 100 / 5,
    mmr_contribution = mean(mmr_norm / ESR_index, na.rm = TRUE) * 100 / 5,
    food_contribution = mean(food_norm / ESR_index, na.rm = TRUE) * 100 / 5
  )

cat('\n\nContribución promedio de cada componente al ESR (%):\n')
print(contribution)

# Guardar análisis componentes
component_analysis <- bind_rows(
  correlations %>% mutate(metric = 'correlation'),
  contribution %>% mutate(metric = 'contribution_pct')
)

write_csv(component_analysis, 'data/processed/ESR_component_analysis.csv')

cat('\n')

# ══════════════════════════════════════════════════════════════════════════
# 6. ANÁLISIS REGIONAL
# ══════════════════════════════════════════════════════════════════════════

cat('6. ANÁLISIS REGIONAL\n')
cat('═══════════════════════════════════════════════════════════════════\n\n')

# Clasificación regional
region_map <- tribble(
  ~iso3, ~region,
  'ARG', 'América Latina',
  'AUS', 'Oceanía',
  'AUT', 'Europa Occidental',
  'BEL', 'Europa Occidental',
  'BOL', 'América Latina',
  'BRA', 'América Latina',
  'CAN', 'América del Norte',
  'CHE', 'Europa Occidental',
  'CHL', 'América Latina',
  'CHN', 'Asia',
  'COL', 'América Latina',
  'CRI', 'América Latina',
  'DEU', 'Europa Occidental',
  'DNK', 'Europa Occidental',
  'ECU', 'América Latina',
  'EGY', 'Medio Oriente/África',
  'ESP', 'Europa Occidental',
  'FIN', 'Europa Occidental',
  'FRA', 'Europa Occidental',
  'GBR', 'Europa Occidental',
  'IDN', 'Asia',
  'IND', 'Asia',
  'IRL', 'Europa Occidental',
  'ITA', 'Europa Occidental',
  'JPN', 'Asia',
  'KOR', 'Asia',
  'MEX', 'América Latina',
  'MYS', 'Asia',
  'NLD', 'Europa Occidental',
  'NOR', 'Europa Occidental',
  'NZL', 'Oceanía',
  'PER', 'América Latina',
  'PHL', 'Asia',
  'PRY', 'América Latina',
  'RUS', 'Eurasia',
  'SWE', 'Europa Occidental',
  'THA', 'Asia',
  'TUR', 'Eurasia',
  'URY', 'América Latina',
  'USA', 'América del Norte',
  'VNM', 'Asia',
  'ZAF', 'Medio Oriente/África'
)

ESR_regional <- ESR %>%
  left_join(region_map, by = 'iso3') %>%
  group_by(region) %>%
  summarise(
    n_countries = n_distinct(iso3),
    n_obs = n(),
    n_valid = sum(!is.na(ESR_index)),
    coverage_pct = n_valid / n_obs * 100,

    ESR_mean = mean(ESR_index, na.rm = TRUE),
    ESR_sd = sd(ESR_index, na.rm = TRUE),
    ESR_min = min(ESR_index, na.rm = TRUE),
    ESR_max = max(ESR_index, na.rm = TRUE),

    .groups = 'drop'
  ) %>%
  arrange(desc(ESR_mean))

cat('ESR por Región:\n')
print(ESR_regional, n = 10)

cat('\n')

# ══════════════════════════════════════════════════════════════════════════
# 7. COBERTURA DETALLADA
# ══════════════════════════════════════════════════════════════════════════

cat('7. COBERTURA DETALLADA POR PAÍS Y PERÍODO\n')
cat('═══════════════════════════════════════════════════════════════════\n\n')

# Missing por componente y país
missing_detail <- ESR %>%
  group_by(iso3, country) %>%
  summarise(
    total_years = n(),

    health_missing = sum(is.na(health_exp_pct_gdp)),
    education_missing = sum(is.na(education_exp_pct_gdp)),
    flfp_missing = sum(is.na(flfp_rate)),
    mmr_missing = sum(is.na(mmr_inverted)),
    food_missing = sum(is.na(food_production_norm)),

    ESR_missing = sum(is.na(ESR_index)),
    ESR_coverage_pct = (total_years - ESR_missing) / total_years * 100,

    .groups = 'drop'
  ) %>%
  arrange(desc(ESR_missing))

cat('Países con MAYOR missing en ESR (TOP 10):\n')
print(missing_detail %>%
      select(iso3, country, ESR_missing, total_years, ESR_coverage_pct,
             health_missing, education_missing) %>%
      head(10), n = 10)

cat('\n\nPaíses con MENOR missing en ESR (TOP 10):\n')
print(missing_detail %>%
      select(iso3, country, ESR_missing, total_years, ESR_coverage_pct) %>%
      tail(10), n = 10)

# Missing por década
missing_by_period <- ESR %>%
  mutate(
    period = case_when(
      year >= 1996 & year <= 2005 ~ '1996-2005',
      year >= 2006 & year <= 2015 ~ '2006-2015',
      year >= 2016 & year <= 2023 ~ '2016-2023',
      TRUE ~ 'Other'
    )
  ) %>%
  group_by(period) %>%
  summarise(
    n_obs = n(),
    ESR_missing = sum(is.na(ESR_index)),
    ESR_missing_pct = ESR_missing / n_obs * 100,

    health_missing_pct = sum(is.na(health_exp_pct_gdp)) / n_obs * 100,
    education_missing_pct = sum(is.na(education_exp_pct_gdp)) / n_obs * 100,

    .groups = 'drop'
  )

cat('\n\nMissing por Período:\n')
print(missing_by_period)

cat('\n')

# ══════════════════════════════════════════════════════════════════════════
# 8. CASOS ESPECIALES
# ══════════════════════════════════════════════════════════════════════════

cat('8. CASOS ESPECIALES\n')
cat('═══════════════════════════════════════════════════════════════════\n\n')

# Países con ESR alto consistente (>0.7)
high_ESR <- stats_by_country %>%
  filter(ESR_mean >= 0.7) %>%
  select(iso3, country, ESR_mean, ESR_sd, trend, coverage_pct) %>%
  arrange(desc(ESR_mean))

cat('Países con ESR ALTO consistente (>=0.7):\n')
print(high_ESR, n = 20)

# Países con ESR bajo consistente (<0.4)
low_ESR <- stats_by_country %>%
  filter(ESR_mean < 0.4) %>%
  select(iso3, country, ESR_mean, ESR_sd, trend, coverage_pct) %>%
  arrange(ESR_mean)

cat('\n\nPaíses con ESR BAJO consistente (<0.4):\n')
print(low_ESR, n = 20)

# Países con mayor variabilidad (SD > 0.05)
volatile_ESR <- stats_by_country %>%
  filter(ESR_sd > 0.05, !is.na(ESR_sd)) %>%
  select(iso3, country, ESR_mean, ESR_sd, ESR_min, ESR_max) %>%
  arrange(desc(ESR_sd))

cat('\n\nPaíses con MAYOR variabilidad temporal (SD>0.05):\n')
print(volatile_ESR, n = 10)

# Países con tendencia positiva fuerte (trend > 0.005)
improving_ESR <- stats_by_country %>%
  filter(trend > 0.005, !is.na(trend)) %>%
  select(iso3, country, ESR_mean, trend, coverage_pct) %>%
  arrange(desc(trend))

cat('\n\nPaíses con TENDENCIA POSITIVA fuerte (mejorando):\n')
print(improving_ESR, n = 10)

# Países con tendencia negativa fuerte (trend < -0.005)
declining_ESR <- stats_by_country %>%
  filter(trend < -0.005, !is.na(trend)) %>%
  select(iso3, country, ESR_mean, trend, coverage_pct) %>%
  arrange(trend)

cat('\n\nPaíses con TENDENCIA NEGATIVA fuerte (deteriorando):\n')
print(declining_ESR, n = 10)

cat('\n')

# ══════════════════════════════════════════════════════════════════════════
# 9. GENERAR REPORTE MARKDOWN
# ══════════════════════════════════════════════════════════════════════════

cat('9. GENERANDO REPORTES MARKDOWN\n')
cat('═══════════════════════════════════════════════════════════════════\n\n')

# Reporte principal
report_lines <- c(
  '# 📊 ANÁLISIS COMPLETO ESR (Expanded Social Reproduction)',
  '',
  sprintf('**Fecha**: %s', Sys.Date()),
  '**Países**: 42',
  '**Período**: 1996-2023 (28 años)',
  sprintf('**Observaciones totales**: %d', nrow(ESR)),
  sprintf('**Observaciones válidas**: %d (%.1f%%)',
          sum(!is.na(ESR$ESR_index)),
          sum(!is.na(ESR$ESR_index)) / nrow(ESR) * 100),
  '',
  '---',
  '',
  '## 1. ESTADÍSTICAS GLOBALES',
  '',
  sprintf('- **Media ESR**: %.3f', stats_global$mean),
  sprintf('- **Mediana ESR**: %.3f', stats_global$median),
  sprintf('- **Desviación Estándar**: %.3f', stats_global$sd),
  sprintf('- **Coeficiente de Variación**: %.3f', stats_global$cv),
  sprintf('- **Rango**: [%.3f, %.3f]', stats_global$min, stats_global$max),
  '',
  '**Percentiles**:',
  sprintf('- P10: %.3f', stats_global$p10),
  sprintf('- Q25: %.3f', stats_global$q25),
  sprintf('- Q50 (Mediana): %.3f', stats_global$q50),
  sprintf('- Q75: %.3f', stats_global$q75),
  sprintf('- P90: %.3f', stats_global$p90),
  '',
  '---',
  '',
  '## 2. TOP 10 PAÍSES (Mayor ESR)',
  ''
)

# Agregar top 10
for(i in 1:min(10, nrow(high_ESR))) {
  report_lines <- c(report_lines,
    sprintf('%d. **%s** (%s): ESR = %.3f',
            i, high_ESR$country[i], high_ESR$iso3[i], high_ESR$ESR_mean[i]))
}

report_lines <- c(report_lines,
  '',
  '---',
  '',
  '## 3. ANÁLISIS REGIONAL',
  ''
)

# Agregar regional
for(i in 1:nrow(ESR_regional)) {
  report_lines <- c(report_lines,
    sprintf('- **%s**: ESR = %.3f (%d países)',
            ESR_regional$region[i],
            ESR_regional$ESR_mean[i],
            ESR_regional$n_countries[i]))
}

report_lines <- c(report_lines,
  '',
  '---',
  '',
  '## 4. CORRELACIÓN COMPONENTES CON ESR',
  '',
  sprintf('- **Health**: %.3f', correlations$cor_health),
  sprintf('- **Education**: %.3f', correlations$cor_education),
  sprintf('- **Female Labor Force**: %.3f', correlations$cor_flfp),
  sprintf('- **Maternal Mortality**: %.3f', correlations$cor_mmr),
  sprintf('- **Food Production**: %.3f', correlations$cor_food),
  '',
  '---',
  '',
  '**Fin del reporte**'
)

# Guardar reporte
writeLines(report_lines, 'reports/ESR_ANALISIS_COMPLETO.md')

cat('✅ Reporte principal guardado: reports/ESR_ANALISIS_COMPLETO.md\n')

# Reporte de cobertura
coverage_lines <- c(
  '# 📊 REPORTE DE COBERTURA - ESR',
  '',
  sprintf('**Fecha**: %s', Sys.Date()),
  '',
  '## Cobertura General',
  '',
  sprintf('- **Total observaciones**: %d', nrow(ESR)),
  sprintf('- **Observaciones válidas**: %d (%.1f%%)',
          sum(!is.na(ESR$ESR_index)),
          sum(!is.na(ESR$ESR_index)) / nrow(ESR) * 100),
  sprintf('- **Missing**: %d (%.1f%%)',
          sum(is.na(ESR$ESR_index)),
          sum(is.na(ESR$ESR_index)) / nrow(ESR) * 100),
  '',
  '## Cobertura por Componente',
  '',
  sprintf('- **Health**: %.1f%% missing',
          sum(is.na(ESR$health_exp_pct_gdp)) / nrow(ESR) * 100),
  sprintf('- **Education**: %.1f%% missing',
          sum(is.na(ESR$education_exp_pct_gdp)) / nrow(ESR) * 100),
  sprintf('- **FLFP**: %.1f%% missing',
          sum(is.na(ESR$flfp_rate)) / nrow(ESR) * 100),
  sprintf('- **MMR**: %.1f%% missing',
          sum(is.na(ESR$mmr_inverted)) / nrow(ESR) * 100),
  sprintf('- **Food**: %.1f%% missing',
          sum(is.na(ESR$food_production_norm)) / nrow(ESR) * 100),
  '',
  '## Cobertura por Período',
  ''
)

for(i in 1:nrow(missing_by_period)) {
  coverage_lines <- c(coverage_lines,
    sprintf('**%s**: %.1f%% cobertura',
            missing_by_period$period[i],
            100 - missing_by_period$ESR_missing_pct[i]))
}

coverage_lines <- c(coverage_lines,
  '',
  '**Fin del reporte de cobertura**'
)

writeLines(coverage_lines, 'reports/ESR_COBERTURA_DETALLADA.md')

cat('✅ Reporte cobertura guardado: reports/ESR_COBERTURA_DETALLADA.md\n\n')

# ══════════════════════════════════════════════════════════════════════════
# RESUMEN FINAL
# ══════════════════════════════════════════════════════════════════════════

cat('╔═══════════════════════════════════════════════════════════════════╗\n')
cat('║  ANÁLISIS COMPLETADO                                             ║\n')
cat('╚═══════════════════════════════════════════════════════════════════╝\n\n')

cat('📁 ARCHIVOS GENERADOS:\n')
cat('────────────────────────────────────────────────────────────────────\n')
cat('  ✅ data/processed/ESR_with_index.csv\n')
cat('  ✅ data/processed/ESR_statistics_global.csv\n')
cat('  ✅ data/processed/ESR_statistics_by_country.csv\n')
cat('  ✅ data/processed/ESR_statistics_by_year.csv\n')
cat('  ✅ data/processed/ESR_component_analysis.csv\n')
cat('  ✅ reports/ESR_ANALISIS_COMPLETO.md\n')
cat('  ✅ reports/ESR_COBERTURA_DETALLADA.md\n\n')

cat('📊 RESUMEN ESTADÍSTICO:\n')
cat('────────────────────────────────────────────────────────────────────\n')
cat(sprintf('  ESR Promedio Global: %.3f\n', stats_global$mean))
cat(sprintf('  ESR Mediana Global: %.3f\n', stats_global$median))
cat(sprintf('  Desviación Estándar: %.3f\n', stats_global$sd))
cat(sprintf('  Rango: [%.3f, %.3f]\n', stats_global$min, stats_global$max))
cat(sprintf('  Cobertura: %.1f%% observaciones válidas\n',
            sum(!is.na(ESR$ESR_index)) / nrow(ESR) * 100))
cat('\n')

cat('🎯 PRÓXIMO PASO: FASE 2 - Completar CH (Currency Hierarchy)\n\n')
