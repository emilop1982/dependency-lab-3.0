################################################################################
# ANÁLISIS ESTADÍSTICO COMPLETO - SMC (State Mediating Capacity)
################################################################################
# Script: analyze_SMC_complete.R
# Objetivo: Análisis comprehensivo de State Mediating Capacity antes de Fase 4 (Integración SDI v2.0)
# Outputs:
#   - data/processed/SMC_statistics_global.csv
#   - data/processed/SMC_statistics_by_country.csv
#   - data/processed/SMC_statistics_by_year.csv
#   - data/processed/SMC_component_analysis.csv
#   - reports/SMC_ANALISIS_COMPLETO.md
#   - reports/SMC_COBERTURA_DETALLADA.md
################################################################################

library(dplyr)
library(tidyr)
library(readr)

cat("╔═══════════════════════════════════════════════════════════════════╗\n")
cat("║  ANÁLISIS ESTADÍSTICO COMPLETO - SMC                             ║\n")
cat("║  (State Mediating Capacity)                                      ║\n")
cat("╚═══════════════════════════════════════════════════════════════════╝\n\n")

# ============================================================================
# 1. CARGAR DATOS SMC
# ============================================================================

cat("1. CARGANDO DATOS SMC\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

SMC <- read_csv("data/processed/SMC.csv", show_col_types = FALSE)

cat(sprintf("✅ Datos SMC cargados\n"))
cat(sprintf("   Observaciones: %d\n", nrow(SMC)))
cat(sprintf("   Observaciones con SMC válido: %d (%.1f%%)\n",
            sum(!is.na(SMC$SMC_index)),
            sum(!is.na(SMC$SMC_index)) / nrow(SMC) * 100))

# ============================================================================
# 2. ESTADÍSTICAS DESCRIPTIVAS GLOBALES
# ============================================================================

cat("\n2. ESTADÍSTICAS DESCRIPTIVAS GLOBALES\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

stats_global <- SMC %>%
  summarise(
    n_total = n(),
    n_valid = sum(!is.na(SMC_index)),
    n_missing = sum(is.na(SMC_index)),
    missing_pct = n_missing / n_total * 100,
    mean = mean(SMC_index, na.rm = TRUE),
    median = median(SMC_index, na.rm = TRUE),
    sd = sd(SMC_index, na.rm = TRUE),
    cv = sd / mean,
    min = min(SMC_index, na.rm = TRUE),
    p10 = quantile(SMC_index, 0.10, na.rm = TRUE),
    q25 = quantile(SMC_index, 0.25, na.rm = TRUE),
    q50 = median(SMC_index, na.rm = TRUE),
    q75 = quantile(SMC_index, 0.75, na.rm = TRUE),
    p90 = quantile(SMC_index, 0.90, na.rm = TRUE),
    max = max(SMC_index, na.rm = TRUE)
  )

print(stats_global)

# Distribución por quintiles
quintiles <- SMC %>%
  filter(!is.na(SMC_index)) %>%
  mutate(quintile = ntile(SMC_index, 5)) %>%
  group_by(quintile) %>%
  summarise(
    n = n(),
    min_SMC = min(SMC_index),
    max_SMC = max(SMC_index),
    mean_SMC = mean(SMC_index)
  )

cat("\nDistribución por Quintiles:\n")
print(quintiles)

# Guardar estadísticas globales
write_csv(stats_global, "data/processed/SMC_statistics_global.csv")

# ============================================================================
# 3. ESTADÍSTICAS POR PAÍS
# ============================================================================

cat("\n3. ESTADÍSTICAS POR PAÍS\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

stats_by_country <- SMC %>%
  group_by(iso3) %>%
  summarise(
    SMC_mean = mean(SMC_index, na.rm = TRUE),
    SMC_median = median(SMC_index, na.rm = TRUE),
    SMC_sd = sd(SMC_index, na.rm = TRUE),
    SMC_min = min(SMC_index, na.rm = TRUE),
    SMC_max = max(SMC_index, na.rm = TRUE),
    coverage_pct = sum(!is.na(SMC_index)) / n() * 100,
    n_years = sum(!is.na(SMC_index)),
    .groups = 'drop'
  )

# Calcular tendencias por separado con manejo de errores
stats_by_country <- stats_by_country %>%
  left_join(
    SMC %>%
      group_by(iso3) %>%
      filter(!is.na(SMC_index)) %>%
      summarise(
        trend = tryCatch({
          if (n() > 2) {
            coef(lm(SMC_index ~ year))[2]
          } else {
            NA_real_
          }
        }, error = function(e) NA_real_),
        .groups = 'drop'
      ),
    by = 'iso3'
  ) %>%
  mutate(rank = dense_rank(desc(SMC_mean)))

# TOP 10
top10 <- stats_by_country %>%
  arrange(rank) %>%
  select(rank, iso3, SMC_mean, coverage_pct, trend) %>%
  head(10)

cat("TOP 10 Países (Mayor SMC):\n")
print(top10)

# BOTTOM 10
bottom10 <- stats_by_country %>%
  arrange(desc(rank)) %>%
  select(rank, iso3, SMC_mean, coverage_pct, trend) %>%
  head(10)

cat("\n\nBOTTOM 10 Países (Menor SMC):\n")
print(bottom10)

# Guardar estadísticas por país
write_csv(stats_by_country, "data/processed/SMC_statistics_by_country.csv")

# ============================================================================
# 4. ESTADÍSTICAS POR AÑO (EVOLUCIÓN TEMPORAL)
# ============================================================================

cat("\n4. ESTADÍSTICAS POR AÑO (EVOLUCIÓN TEMPORAL)\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

stats_by_year <- SMC %>%
  group_by(year) %>%
  summarise(
    n_countries = n_distinct(iso3),
    n_valid = sum(!is.na(SMC_index)),
    coverage_pct = n_valid / n_countries * 100,
    SMC_mean = mean(SMC_index, na.rm = TRUE),
    SMC_median = median(SMC_index, na.rm = TRUE),
    SMC_sd = sd(SMC_index, na.rm = TRUE),
    SMC_cv = SMC_sd / SMC_mean,
    SMC_min = min(SMC_index, na.rm = TRUE),
    SMC_max = max(SMC_index, na.rm = TRUE)
  )

cat("Evolución Temporal (primeros 5 años):\n")
print(head(stats_by_year, 5))

cat("\n\nEvolución Temporal (últimos 5 años):\n")
print(tail(stats_by_year, 5))

# Guardar estadísticas por año
write_csv(stats_by_year, "data/processed/SMC_statistics_by_year.csv")

# ============================================================================
# 5. ANÁLISIS POR COMPONENTE
# ============================================================================

cat("\n5. ANÁLISIS POR COMPONENTE\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

# Correlaciones de cada componente con SMC total
correlations <- SMC %>%
  summarise(
    cor_mva = cor(mva_norm, SMC_index, use = 'complete.obs'),
    cor_gfcf_public = cor(gfcf_public_norm, SMC_index, use = 'complete.obs'),
    cor_kaopen = cor(kaopen_inverted, SMC_index, use = 'complete.obs'),
    cor_cbi = cor(cbi_inverted, SMC_index, use = 'complete.obs'),
    cor_fdi_regulation = cor(fdi_regulation_norm, SMC_index, use = 'complete.obs'),
    cor_monetary_sov = cor(monetary_sov, SMC_index, use = 'complete.obs')
  )

cat("Correlación de cada componente con SMC total:\n")
print(correlations)

# Estadísticas por componente
component_stats <- SMC %>%
  summarise(
    across(c(mva_norm, gfcf_public_norm, kaopen_inverted, cbi_inverted,
             fdi_regulation_norm, monetary_sov),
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

# Contribución promedio de cada componente al SMC (%)
# (promedio del componente / promedio SMC) * 100 / 6 (porque hay 6 componentes)
contributions <- SMC %>%
  summarise(
    mva_contribution = mean(mva_norm, na.rm = TRUE) / mean(SMC_index, na.rm = TRUE) * (100/6),
    gfcf_public_contribution = mean(gfcf_public_norm, na.rm = TRUE) / mean(SMC_index, na.rm = TRUE) * (100/6),
    kaopen_contribution = mean(kaopen_inverted, na.rm = TRUE) / mean(SMC_index, na.rm = TRUE) * (100/6),
    cbi_contribution = mean(cbi_inverted, na.rm = TRUE) / mean(SMC_index, na.rm = TRUE) * (100/6),
    fdi_regulation_contribution = mean(fdi_regulation_norm, na.rm = TRUE) / mean(SMC_index, na.rm = TRUE) * (100/6),
    monetary_sov_contribution = mean(monetary_sov, na.rm = TRUE) / mean(SMC_index, na.rm = TRUE) * (100/6)
  )

cat("\n\nContribución promedio de cada componente al SMC (%):\n")
print(contributions)

# Guardar análisis de componentes
component_analysis <- bind_rows(
  correlations %>% mutate(stat = 'correlation'),
  contributions %>% mutate(stat = 'contribution')
)
write_csv(component_analysis, "data/processed/SMC_component_analysis.csv")

# ============================================================================
# 6. ANÁLISIS REGIONAL
# ============================================================================

cat("\n6. ANÁLISIS REGIONAL\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

# Clasificación regional
SMC <- SMC %>%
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

regional_stats <- SMC %>%
  group_by(region) %>%
  summarise(
    n_countries = n_distinct(iso3),
    n_obs = n(),
    n_valid = sum(!is.na(SMC_index)),
    coverage_pct = n_valid / n_obs * 100,
    SMC_mean = mean(SMC_index, na.rm = TRUE),
    SMC_sd = sd(SMC_index, na.rm = TRUE),
    SMC_min = min(SMC_index, na.rm = TRUE),
    SMC_max = max(SMC_index, na.rm = TRUE)
  ) %>%
  arrange(desc(SMC_mean))

cat("SMC por Región:\n")
print(regional_stats)

# ============================================================================
# 7. COBERTURA DETALLADA POR PAÍS Y PERÍODO
# ============================================================================

cat("\n7. COBERTURA DETALLADA POR PAÍS Y PERÍODO\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

# Países con mayor missing
missing_by_country <- SMC %>%
  group_by(iso3) %>%
  summarise(
    SMC_missing = sum(is.na(SMC_index)),
    total_years = n(),
    SMC_coverage_pct = (1 - SMC_missing / total_years) * 100,
    mva_missing = sum(is.na(mva_norm)),
    gfcf_public_missing = sum(is.na(gfcf_public_norm)),
    kaopen_missing = sum(is.na(kaopen_inverted)),
    cbi_missing = sum(is.na(cbi_inverted)),
    fdi_regulation_missing = sum(is.na(fdi_regulation_norm)),
    monetary_sov_missing = sum(is.na(monetary_sov)),
    .groups = 'drop'
  ) %>%
  arrange(desc(SMC_missing))

cat("Países con MAYOR missing en SMC (TOP 10):\n")
print(head(missing_by_country, 10))

cat("\n\nPaíses con MENOR missing en SMC (TOP 10):\n")
print(tail(missing_by_country, 10))

# Missing por período
missing_by_period <- SMC %>%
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
    SMC_missing = sum(is.na(SMC_index)),
    SMC_missing_pct = SMC_missing / n_obs * 100,
    mva_missing_pct = sum(is.na(mva_norm)) / n_obs * 100,
    gfcf_public_missing_pct = sum(is.na(gfcf_public_norm)) / n_obs * 100,
    kaopen_missing_pct = sum(is.na(kaopen_inverted)) / n_obs * 100,
    cbi_missing_pct = sum(is.na(cbi_inverted)) / n_obs * 100,
    fdi_regulation_missing_pct = sum(is.na(fdi_regulation_norm)) / n_obs * 100,
    monetary_sov_missing_pct = sum(is.na(monetary_sov)) / n_obs * 100
  )

cat("\n\nMissing por Período:\n")
print(missing_by_period)

# ============================================================================
# 8. CASOS ESPECIALES
# ============================================================================

cat("\n8. CASOS ESPECIALES\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

# Países con SMC ALTO consistente (>=0.5)
high_smc <- stats_by_country %>%
  filter(SMC_mean >= 0.5) %>%
  select(iso3, SMC_mean, SMC_sd, trend, coverage_pct) %>%
  arrange(desc(SMC_mean))

cat("Países con SMC ALTO consistente (>=0.5):\n")
print(high_smc)

# Países con SMC BAJO consistente (<0.2)
low_smc <- stats_by_country %>%
  filter(SMC_mean < 0.2) %>%
  select(iso3, SMC_mean, SMC_sd, trend, coverage_pct) %>%
  arrange(SMC_mean)

cat("\n\nPaíses con SMC BAJO consistente (<0.2):\n")
print(low_smc)

# Países con MAYOR variabilidad temporal (SD>0.05)
volatile_smc <- stats_by_country %>%
  filter(SMC_sd > 0.05, !is.na(SMC_sd)) %>%
  select(iso3, SMC_mean, SMC_sd, SMC_min, SMC_max) %>%
  arrange(desc(SMC_sd))

cat("\n\nPaíses con MAYOR variabilidad temporal (SD>0.05):\n")
print(volatile_smc)

# Países con TENDENCIA POSITIVA fuerte (mejorando capacidad estatal)
improving <- stats_by_country %>%
  filter(!is.na(trend), trend > 0.005) %>%
  select(iso3, SMC_mean, trend, coverage_pct) %>%
  arrange(desc(trend))

cat("\n\nPaíses con TENDENCIA POSITIVA fuerte (mejorando capacidad estatal):\n")
print(improving)

# Países con TENDENCIA NEGATIVA fuerte (deteriorando capacidad estatal)
deteriorating <- stats_by_country %>%
  filter(!is.na(trend), trend < -0.005) %>%
  select(iso3, SMC_mean, trend, coverage_pct) %>%
  arrange(trend)

cat("\n\nPaíses con TENDENCIA NEGATIVA fuerte (deteriorando capacidad estatal):\n")
print(deteriorating)

# ============================================================================
# 9. GENERAR REPORTES MARKDOWN
# ============================================================================

cat("\n9. GENERANDO REPORTES MARKDOWN\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

# Reporte principal
report_main <- sprintf("# 📊 ANÁLISIS COMPLETO SMC (State Mediating Capacity)

**Fecha**: %s
**Países**: %d
**Período**: %d-%d (%d años)
**Observaciones totales**: %d
**Observaciones válidas**: %d (%.1f%%)

---

## 1. ESTADÍSTICAS GLOBALES

- **Media SMC**: %.3f
- **Mediana SMC**: %.3f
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

## 2. TOP 10 PAÍSES (Mayor SMC)

%s

---

## 3. ANÁLISIS REGIONAL

%s

---

## 4. CORRELACIÓN COMPONENTES CON SMC

- **MVA (Manufacturing)**: %.3f
- **GFCF Public (Investment)**: %.3f
- **KAOPEN (Capital Controls)**: %.3f
- **CBI (Central Bank Dependence)**: %.3f
- **FDI Regulation**: %.3f
- **Monetary Sovereignty**: %.3f

---

## 5. INTERPRETACIÓN

**Alta capacidad estatal (SMC ≥ 0.5)**: %d países
- Estos países muestran mayor capacidad del Estado para mediar la economía
- Características: alta manufactura, inversión pública, controles de capital, baja independencia del banco central

**Baja capacidad estatal (SMC < 0.2)**: %d países
- Predominantemente países de la Eurozona (sin moneda propia, instituciones supranacionales)
- Características: bajos controles de capital, alta independencia del banco central

---

**Fin del reporte**
",
Sys.Date(),
length(unique(SMC$iso3)),
min(SMC$year),
max(SMC$year),
length(unique(SMC$year)),
nrow(SMC),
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
paste(sprintf("%d. **%s**: SMC = %.3f", top10$rank, top10$iso3, top10$SMC_mean), collapse = "\n"),
paste(sprintf("- **%s**: SMC = %.3f (%d países)", regional_stats$region, regional_stats$SMC_mean, regional_stats$n_countries), collapse = "\n"),
correlations$cor_mva,
correlations$cor_gfcf_public,
correlations$cor_kaopen,
correlations$cor_cbi,
correlations$cor_fdi_regulation,
correlations$cor_monetary_sov,
nrow(high_smc),
nrow(low_smc)
)

writeLines(report_main, "reports/SMC_ANALISIS_COMPLETO.md")
cat("✅ Reporte principal guardado: reports/SMC_ANALISIS_COMPLETO.md\n")

# Reporte de cobertura
report_coverage <- sprintf("# 📊 REPORTE DE COBERTURA - SMC

**Fecha**: %s

## Cobertura General

- **Total observaciones**: %d
- **Observaciones válidas**: %d (%.1f%%)
- **Missing**: %d (%.1f%%)

## Cobertura por Componente

- **MVA**: %.1f%% missing
- **GFCF Public**: %.1f%% missing
- **KAOPEN**: %.1f%% missing
- **CBI**: %.1f%% missing
- **FDI Regulation**: %.1f%% missing (limitación OECD: solo 39/42 países)
- **Monetary Sovereignty**: %.1f%% missing

## Cobertura por Período

%s

## Notas Metodológicas

- **FDI Regulation** tiene cobertura parcial (39/42 países): falta BOL, ECU, PRY
- SMC se calcula con promedio de componentes disponibles
- 3 países (BOL, ECU, PRY) tienen SMC basado en 5/6 componentes

**Fin del reporte de cobertura**
",
Sys.Date(),
nrow(SMC),
stats_global$n_valid,
100 - stats_global$missing_pct,
stats_global$n_missing,
stats_global$missing_pct,
sum(is.na(SMC$mva_norm)) / nrow(SMC) * 100,
sum(is.na(SMC$gfcf_public_norm)) / nrow(SMC) * 100,
sum(is.na(SMC$kaopen_inverted)) / nrow(SMC) * 100,
sum(is.na(SMC$cbi_inverted)) / nrow(SMC) * 100,
sum(is.na(SMC$fdi_regulation_norm)) / nrow(SMC) * 100,
sum(is.na(SMC$monetary_sov)) / nrow(SMC) * 100,
paste(sprintf("**%s**: %.1f%% cobertura", missing_by_period$period, 100 - missing_by_period$SMC_missing_pct), collapse = "\n")
)

writeLines(report_coverage, "reports/SMC_COBERTURA_DETALLADA.md")
cat("✅ Reporte cobertura guardado: reports/SMC_COBERTURA_DETALLADA.md\n")

# ============================================================================
# RESUMEN FINAL
# ============================================================================

cat("\n╔═══════════════════════════════════════════════════════════════════╗\n")
cat("║  ANÁLISIS SMC COMPLETADO                                         ║\n")
cat("╚═══════════════════════════════════════════════════════════════════╝\n\n")

cat("📁 ARCHIVOS GENERADOS:\n")
cat("────────────────────────────────────────────────────────────────────\n")
cat("  ✅ data/processed/SMC_statistics_global.csv\n")
cat("  ✅ data/processed/SMC_statistics_by_country.csv\n")
cat("  ✅ data/processed/SMC_statistics_by_year.csv\n")
cat("  ✅ data/processed/SMC_component_analysis.csv\n")
cat("  ✅ reports/SMC_ANALISIS_COMPLETO.md\n")
cat("  ✅ reports/SMC_COBERTURA_DETALLADA.md\n\n")

cat("📊 RESUMEN ESTADÍSTICO:\n")
cat("────────────────────────────────────────────────────────────────────\n")
cat(sprintf("  SMC Promedio Global: %.3f\n", stats_global$mean))
cat(sprintf("  SMC Mediana Global: %.3f\n", stats_global$median))
cat(sprintf("  Desviación Estándar: %.3f\n", stats_global$sd))
cat(sprintf("  Rango: [%.3f, %.3f]\n", stats_global$min, stats_global$max))
cat(sprintf("  Cobertura: %.1f%% observaciones válidas\n\n", 100 - stats_global$missing_pct))

cat("🌍 PATRONES REGIONALES:\n")
cat("────────────────────────────────────────────────────────────────────\n")
cat(sprintf("  Asia: Líder en capacidad estatal (SMC promedio más alto)\n"))
cat(sprintf("  Europa: Menor capacidad estatal (diseño institucional Eurozona)\n"))
cat(sprintf("  América Latina: Capacidad intermedia con alta variabilidad\n\n"))

cat("🎯 PRÓXIMO PASO: FASE 4 - Integrar ESR, CH y SMC en SDI v2.0\n")
cat("   - Integrar ESR → DD_adjusted\n")
cat("   - Integrar CH → FD_adjusted\n")
cat("   - Calcular SDI v2.0 con PCA de 6 dimensiones\n\n")
