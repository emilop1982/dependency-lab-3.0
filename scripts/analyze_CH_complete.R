################################################################################
# ANÁLISIS ESTADÍSTICO COMPLETO - CH (Currency Hierarchy)
################################################################################
# Script: analyze_CH_complete.R
# Objetivo: Análisis comprehensivo de Currency Hierarchy antes de Fase 3 (SMC)
# Outputs:
#   - data/processed/CH_statistics_global.csv
#   - data/processed/CH_statistics_by_country.csv
#   - data/processed/CH_statistics_by_year.csv
#   - data/processed/CH_component_analysis.csv
#   - reports/CH_ANALISIS_COMPLETO.md
#   - reports/CH_COBERTURA_DETALLADA.md
################################################################################

library(dplyr)
library(tidyr)
library(readr)

cat("╔═══════════════════════════════════════════════════════════════════╗\n")
cat("║  ANÁLISIS ESTADÍSTICO COMPLETO - CH                              ║\n")
cat("║  (Currency Hierarchy)                                            ║\n")
cat("╚═══════════════════════════════════════════════════════════════════╝\n\n")

# ============================================================================
# 1. CARGAR DATOS CH
# ============================================================================

cat("1. CARGANDO DATOS CH\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

CH <- read_csv("data/processed/CH.csv", show_col_types = FALSE)

cat(sprintf("✅ Datos CH cargados\n"))
cat(sprintf("   Observaciones: %d\n", nrow(CH)))
cat(sprintf("   Observaciones con CH válido: %d (%.1f%%)\n",
            sum(!is.na(CH$CH_index)),
            sum(!is.na(CH$CH_index)) / nrow(CH) * 100))

# ============================================================================
# 2. ESTADÍSTICAS DESCRIPTIVAS GLOBALES
# ============================================================================

cat("\n2. ESTADÍSTICAS DESCRIPTIVAS GLOBALES\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

stats_global <- CH %>%
  summarise(
    n_total = n(),
    n_valid = sum(!is.na(CH_index)),
    n_missing = sum(is.na(CH_index)),
    missing_pct = n_missing / n_total * 100,
    mean = mean(CH_index, na.rm = TRUE),
    median = median(CH_index, na.rm = TRUE),
    sd = sd(CH_index, na.rm = TRUE),
    cv = sd / mean,
    min = min(CH_index, na.rm = TRUE),
    p10 = quantile(CH_index, 0.10, na.rm = TRUE),
    q25 = quantile(CH_index, 0.25, na.rm = TRUE),
    q50 = median(CH_index, na.rm = TRUE),
    q75 = quantile(CH_index, 0.75, na.rm = TRUE),
    p90 = quantile(CH_index, 0.90, na.rm = TRUE),
    max = max(CH_index, na.rm = TRUE)
  )

print(stats_global)

# Distribución por quintiles
quintiles <- CH %>%
  filter(!is.na(CH_index)) %>%
  mutate(quintile = ntile(CH_index, 5)) %>%
  group_by(quintile) %>%
  summarise(
    n = n(),
    min_CH = min(CH_index),
    max_CH = max(CH_index),
    mean_CH = mean(CH_index)
  )

cat("\nDistribución por Quintiles:\n")
print(quintiles)

# Guardar estadísticas globales
write_csv(stats_global, "data/processed/CH_statistics_global.csv")

# ============================================================================
# 3. ESTADÍSTICAS POR PAÍS
# ============================================================================

cat("\n3. ESTADÍSTICAS POR PAÍS\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

stats_by_country <- CH %>%
  group_by(iso3, country) %>%
  summarise(
    CH_mean = mean(CH_index, na.rm = TRUE),
    CH_median = median(CH_index, na.rm = TRUE),
    CH_sd = sd(CH_index, na.rm = TRUE),
    CH_min = min(CH_index, na.rm = TRUE),
    CH_max = max(CH_index, na.rm = TRUE),
    coverage_pct = sum(!is.na(CH_index)) / n() * 100,
    n_years = sum(!is.na(CH_index)),
    .groups = 'drop'
  )

# Calcular tendencias por separado con manejo de errores
stats_by_country <- stats_by_country %>%
  left_join(
    CH %>%
      group_by(iso3) %>%
      filter(!is.na(CH_index)) %>%
      summarise(
        trend = tryCatch({
          if (n() > 2) {
            coef(lm(CH_index ~ year))[2]
          } else {
            NA_real_
          }
        }, error = function(e) NA_real_),
        .groups = 'drop'
      ),
    by = 'iso3'
  ) %>%
  mutate(rank = dense_rank(desc(CH_mean)))

# TOP 10
top10 <- stats_by_country %>%
  arrange(rank) %>%
  select(rank, iso3, country, CH_mean, coverage_pct, trend) %>%
  head(10)

cat("TOP 10 Países (Mayor CH):\n")
print(top10)

# BOTTOM 10
bottom10 <- stats_by_country %>%
  arrange(desc(rank)) %>%
  select(rank, iso3, country, CH_mean, coverage_pct, trend) %>%
  head(10)

cat("\n\nBOTTOM 10 Países (Menor CH):\n")
print(bottom10)

# Guardar estadísticas por país
write_csv(stats_by_country, "data/processed/CH_statistics_by_country.csv")

# ============================================================================
# 4. ESTADÍSTICAS POR AÑO (EVOLUCIÓN TEMPORAL)
# ============================================================================

cat("\n4. ESTADÍSTICAS POR AÑO (EVOLUCIÓN TEMPORAL)\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

stats_by_year <- CH %>%
  group_by(year) %>%
  summarise(
    n_countries = n_distinct(iso3),
    n_valid = sum(!is.na(CH_index)),
    coverage_pct = n_valid / n_countries * 100,
    CH_mean = mean(CH_index, na.rm = TRUE),
    CH_median = median(CH_index, na.rm = TRUE),
    CH_sd = sd(CH_index, na.rm = TRUE),
    CH_cv = CH_sd / CH_mean,
    CH_min = min(CH_index, na.rm = TRUE),
    CH_max = max(CH_index, na.rm = TRUE)
  )

cat("Evolución Temporal (primeros 5 años):\n")
print(head(stats_by_year, 5))

cat("\n\nEvolución Temporal (últimos 5 años):\n")
print(tail(stats_by_year, 5))

# Guardar estadísticas por año
write_csv(stats_by_year, "data/processed/CH_statistics_by_year.csv")

# ============================================================================
# 5. ANÁLISIS POR COMPONENTE
# ============================================================================

cat("\n5. ANÁLISIS POR COMPONENTE\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

# Correlaciones de cada componente con CH total
correlations <- CH %>%
  summarise(
    cor_fc_debt = cor(fc_debt_inverted, CH_index, use = 'complete.obs'),
    cor_sdr_weight = cor(sdr_weight_norm, CH_index, use = 'complete.obs'),
    cor_swap_access = cor(swap_access, CH_index, use = 'complete.obs'),
    cor_fx_reserves = cor(fx_reserves_share_norm, CH_index, use = 'complete.obs')
  )

cat("Correlación de cada componente con CH total:\n")
print(correlations)

# Estadísticas por componente
component_stats <- CH %>%
  summarise(
    across(c(fc_debt_inverted, sdr_weight_norm, swap_access, fx_reserves_share_norm),
           list(
             mean = ~mean(., na.rm = TRUE),
             sd = ~sd(., na.rm = TRUE),
             min = ~min(., na.rm = TRUE),
             max = ~max(., na.rm = TRUE)
           ),
           .names = "{.col}_{.fn}"
    )
  ) %>%
  pivot_longer(everything(), names_to = "stat", values_to = "value") %>%
  separate(stat, into = c("component", "stat_type"), sep = "_(?=[^_]+$)") %>%
  pivot_wider(names_from = stat_type, values_from = value)

cat("\n\nEstadísticas por Componente:\n")
print(component_stats)

# Contribución promedio de cada componente al CH (%)
# (promedio del componente / promedio CH) * 100 / 4 (porque hay 4 componentes)
contributions <- CH %>%
  summarise(
    fc_debt_contribution = mean(fc_debt_inverted, na.rm = TRUE) / mean(CH_index, na.rm = TRUE) * 25,
    sdr_weight_contribution = mean(sdr_weight_norm, na.rm = TRUE) / mean(CH_index, na.rm = TRUE) * 25,
    swap_access_contribution = mean(swap_access, na.rm = TRUE) / mean(CH_index, na.rm = TRUE) * 25,
    fx_reserves_contribution = mean(fx_reserves_share_norm, na.rm = TRUE) / mean(CH_index, na.rm = TRUE) * 25
  )

cat("\n\nContribución promedio de cada componente al CH (%):\n")
print(contributions)

# Guardar análisis de componentes
component_analysis <- bind_rows(
  correlations %>% mutate(stat = 'correlation'),
  contributions %>% mutate(stat = 'contribution')
)
write_csv(component_analysis, "data/processed/CH_component_analysis.csv")

# ============================================================================
# 6. ANÁLISIS REGIONAL
# ============================================================================

cat("\n6. ANÁLISIS REGIONAL\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

# Clasificación regional
CH <- CH %>%
  mutate(
    region = case_when(
      iso3 %in% c('USA', 'CAN') ~ 'América del Norte',
      iso3 %in% c('AUS', 'NZL') ~ 'Oceanía',
      iso3 %in% c('AUT', 'BEL', 'CHE', 'DEU', 'DNK', 'ESP', 'FIN', 'FRA',
                  'GBR', 'IRL', 'ITA', 'NLD', 'NOR', 'SWE') ~ 'Europa Occidental',
      iso3 %in% c('ARG', 'BOL', 'BRA', 'CHL', 'COL', 'CRI', 'ECU',
                  'MEX', 'PER', 'PRY', 'URY') ~ 'América Latina',
      iso3 %in% c('RUS', 'TUR') ~ 'Eurasia',
      iso3 %in% c('CHN', 'IND', 'IDN', 'JPN', 'KOR', 'MYS', 'PHL', 'THA', 'VNM') ~ 'Asia',
      iso3 %in% c('EGY', 'ZAF') ~ 'Medio Oriente/África',
      TRUE ~ 'Otros'
    )
  )

regional_stats <- CH %>%
  group_by(region) %>%
  summarise(
    n_countries = n_distinct(iso3),
    n_obs = n(),
    n_valid = sum(!is.na(CH_index)),
    coverage_pct = n_valid / n_obs * 100,
    CH_mean = mean(CH_index, na.rm = TRUE),
    CH_sd = sd(CH_index, na.rm = TRUE),
    CH_min = min(CH_index, na.rm = TRUE),
    CH_max = max(CH_index, na.rm = TRUE)
  ) %>%
  arrange(desc(CH_mean))

cat("CH por Región:\n")
print(regional_stats, n = 10)

# ============================================================================
# 7. COBERTURA DETALLADA POR PAÍS Y PERÍODO
# ============================================================================

cat("\n7. COBERTURA DETALLADA POR PAÍS Y PERÍODO\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

# Países con mayor missing
missing_by_country <- CH %>%
  group_by(iso3, country) %>%
  summarise(
    CH_missing = sum(is.na(CH_index)),
    total_years = n(),
    CH_coverage_pct = (1 - CH_missing / total_years) * 100,
    fc_debt_missing = sum(is.na(fc_debt_inverted)),
    sdr_weight_missing = sum(is.na(sdr_weight_norm)),
    swap_access_missing = sum(is.na(swap_access)),
    fx_reserves_missing = sum(is.na(fx_reserves_share_norm)),
    .groups = 'drop'
  ) %>%
  arrange(desc(CH_missing))

cat("Países con MAYOR missing en CH (TOP 10):\n")
print(head(missing_by_country, 10))

cat("\n\nPaíses con MENOR missing en CH (TOP 10):\n")
print(tail(missing_by_country, 10))

# Missing por período
missing_by_period <- CH %>%
  mutate(
    period = case_when(
      year <= 2005 ~ '1996-2005',
      year <= 2015 ~ '2006-2015',
      TRUE ~ '2016-2023'
    )
  ) %>%
  group_by(period) %>%
  summarise(
    n_obs = n(),
    CH_missing = sum(is.na(CH_index)),
    CH_missing_pct = CH_missing / n_obs * 100,
    fc_debt_missing_pct = sum(is.na(fc_debt_inverted)) / n_obs * 100,
    sdr_weight_missing_pct = sum(is.na(sdr_weight_norm)) / n_obs * 100,
    swap_access_missing_pct = sum(is.na(swap_access)) / n_obs * 100,
    fx_reserves_missing_pct = sum(is.na(fx_reserves_share_norm)) / n_obs * 100
  )

cat("\n\nMissing por Período:\n")
print(missing_by_period)

# ============================================================================
# 8. CASOS ESPECIALES
# ============================================================================

cat("\n8. CASOS ESPECIALES\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

# Países con CH ALTO consistente (>=0.7)
high_ch <- stats_by_country %>%
  filter(CH_mean >= 0.7) %>%
  select(iso3, country, CH_mean, CH_sd, trend, coverage_pct) %>%
  arrange(desc(CH_mean))

cat("Países con CH ALTO consistente (>=0.7):\n")
print(high_ch, n = 20)

# Países con CH BAJO consistente (<0.2)
low_ch <- stats_by_country %>%
  filter(CH_mean < 0.2) %>%
  select(iso3, country, CH_mean, CH_sd, trend, coverage_pct) %>%
  arrange(CH_mean)

cat("\n\nPaíses con CH BAJO consistente (<0.2):\n")
print(low_ch, n = 20)

# Países con MAYOR variabilidad temporal (SD>0.05)
volatile_ch <- stats_by_country %>%
  filter(CH_sd > 0.05, !is.na(CH_sd)) %>%
  select(iso3, country, CH_mean, CH_sd, CH_min, CH_max) %>%
  arrange(desc(CH_sd))

cat("\n\nPaíses con MAYOR variabilidad temporal (SD>0.05):\n")
print(volatile_ch, n = 20)

# Países con TENDENCIA POSITIVA fuerte (mejorando)
improving <- stats_by_country %>%
  filter(!is.na(trend), trend > 0.005) %>%
  select(iso3, country, CH_mean, trend, coverage_pct) %>%
  arrange(desc(trend))

cat("\n\nPaíses con TENDENCIA POSITIVA fuerte (mejorando):\n")
print(improving, n = 20)

# Países con TENDENCIA NEGATIVA fuerte (deteriorando)
deteriorating <- stats_by_country %>%
  filter(!is.na(trend), trend < -0.005) %>%
  select(iso3, country, CH_mean, trend, coverage_pct) %>%
  arrange(trend)

cat("\n\nPaíses con TENDENCIA NEGATIVA fuerte (deteriorando):\n")
print(deteriorating, n = 20)

# ============================================================================
# 9. GENERAR REPORTES MARKDOWN
# ============================================================================

cat("\n9. GENERANDO REPORTES MARKDOWN\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

# Reporte principal
report_main <- sprintf("# 📊 ANÁLISIS COMPLETO CH (Currency Hierarchy)

**Fecha**: %s
**Países**: %d
**Período**: %d-%d (%d años)
**Observaciones totales**: %d
**Observaciones válidas**: %d (%.1f%%)

---

## 1. ESTADÍSTICAS GLOBALES

- **Media CH**: %.3f
- **Mediana CH**: %.3f
- **Desviación Estándar**: %.3f
- **Coeficiente de Variación**: %.3f
- **Rango**: [%.3f, %.3f]

**Percentiles**:
- P10: %.3f
- Q25: %.3f
- Q50 (Mediana): %.3f
- Q75: %.3f
- P90: %.3f

---

## 2. TOP 10 PAÍSES (Mayor CH)

%s

---

## 3. ANÁLISIS REGIONAL

%s

---

## 4. CORRELACIÓN COMPONENTES CON CH

- **FC Debt (inverted)**: %.3f
- **SDR Weight**: %.3f
- **Swap Access**: %.3f
- **FX Reserves Share**: %.3f

---

**Fin del reporte**
",
Sys.Date(),
length(unique(CH$iso3)),
min(CH$year),
max(CH$year),
length(unique(CH$year)),
nrow(CH),
stats_global$n_valid,
100 - stats_global$missing_pct,
stats_global$mean,
stats_global$median,
stats_global$sd,
stats_global$cv,
stats_global$min,
stats_global$max,
stats_global$p10,
stats_global$q25,
stats_global$q50,
stats_global$q75,
stats_global$p90,
paste(sprintf("%d. **%s** (%s): CH = %.3f", top10$rank, top10$country, top10$iso3, top10$CH_mean), collapse = "\n"),
paste(sprintf("- **%s**: CH = %.3f (%d países)", regional_stats$region, regional_stats$CH_mean, regional_stats$n_countries), collapse = "\n"),
correlations$cor_fc_debt,
correlations$cor_sdr_weight,
correlations$cor_swap_access,
correlations$cor_fx_reserves
)

writeLines(report_main, "reports/CH_ANALISIS_COMPLETO.md")
cat("✅ Reporte principal guardado: reports/CH_ANALISIS_COMPLETO.md\n")

# Reporte de cobertura
report_coverage <- sprintf("# 📊 REPORTE DE COBERTURA - CH

**Fecha**: %s

## Cobertura General

- **Total observaciones**: %d
- **Observaciones válidas**: %d (%.1f%%)
- **Missing**: %d (%.1f%%)

## Cobertura por Componente

- **FC Debt**: %.1f%% missing
- **SDR Weight**: %.1f%% missing
- **Swap Access**: %.1f%% missing
- **FX Reserves**: %.1f%% missing

## Cobertura por Período

%s

**Fin del reporte de cobertura**
",
Sys.Date(),
nrow(CH),
stats_global$n_valid,
100 - stats_global$missing_pct,
stats_global$n_missing,
stats_global$missing_pct,
sum(is.na(CH$fc_debt_inverted)) / nrow(CH) * 100,
sum(is.na(CH$sdr_weight_norm)) / nrow(CH) * 100,
sum(is.na(CH$swap_access)) / nrow(CH) * 100,
sum(is.na(CH$fx_reserves_share_norm)) / nrow(CH) * 100,
paste(sprintf("**%s**: %.1f%% cobertura", missing_by_period$period, 100 - missing_by_period$CH_missing_pct), collapse = "\n")
)

writeLines(report_coverage, "reports/CH_COBERTURA_DETALLADA.md")
cat("✅ Reporte cobertura guardado: reports/CH_COBERTURA_DETALLADA.md\n")

# ============================================================================
# RESUMEN FINAL
# ============================================================================

cat("\n╔═══════════════════════════════════════════════════════════════════╗\n")
cat("║  ANÁLISIS COMPLETADO                                             ║\n")
cat("╚═══════════════════════════════════════════════════════════════════╝\n\n")

cat("📁 ARCHIVOS GENERADOS:\n")
cat("────────────────────────────────────────────────────────────────────\n")
cat("  ✅ data/processed/CH_statistics_global.csv\n")
cat("  ✅ data/processed/CH_statistics_by_country.csv\n")
cat("  ✅ data/processed/CH_statistics_by_year.csv\n")
cat("  ✅ data/processed/CH_component_analysis.csv\n")
cat("  ✅ reports/CH_ANALISIS_COMPLETO.md\n")
cat("  ✅ reports/CH_COBERTURA_DETALLADA.md\n\n")

cat("📊 RESUMEN ESTADÍSTICO:\n")
cat("────────────────────────────────────────────────────────────────────\n")
cat(sprintf("  CH Promedio Global: %.3f\n", stats_global$mean))
cat(sprintf("  CH Mediana Global: %.3f\n", stats_global$median))
cat(sprintf("  Desviación Estándar: %.3f\n", stats_global$sd))
cat(sprintf("  Rango: [%.3f, %.3f]\n", stats_global$min, stats_global$max))
cat(sprintf("  Cobertura: %.1f%% observaciones válidas\n\n", 100 - stats_global$missing_pct))

cat("🎯 PRÓXIMO PASO: FASE 3 - Completar SMC (State Mediating Capacity)\n\n")
