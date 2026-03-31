#!/usr/bin/env Rscript
# ============================================================================
# Script: consolidate_indices_panel_long.R
# Purpose: Consolidar ESR, CH, SMC en formato panel largo
# Author: Dependency Lab 3.0
# Date: 2026-03-23
# ============================================================================

# Cargar librerías
suppressPackageStartupMessages({
  library(dplyr)
  library(tidyr)
  library(readr)
  library(ggplot2)
})

# Configuración
cat("=== CONSOLIDACIÓN DE ÍNDICES EN FORMATO PANEL LARGO ===\n")
cat("Fecha:", Sys.Date(), "\n\n")

# Definir rutas
base_path <- "/Users/emiliano/Desktop/Dependency_Lab_3.0"
data_path <- file.path(base_path, "data/processed")
output_path <- data_path
viz_path <- file.path(base_path, "reports/visualizations")

# Crear directorio de visualizaciones si no existe
dir.create(viz_path, showWarnings = FALSE, recursive = TRUE)

# ============================================================================
# 1. CARGAR DATOS
# ============================================================================

cat("1. Cargando datos...\n")

# ESR (con índice calculado)
esr_data <- read_csv(
  file.path(data_path, "ESR_with_index.csv"),
  show_col_types = FALSE
) %>%
  select(iso3, country, year, ESR_index) %>%
  distinct(iso3, year, .keep_all = TRUE)  # Eliminar duplicados

cat("   - ESR:", nrow(esr_data), "observaciones\n")

# CH (con índice calculado)
ch_data <- read_csv(
  file.path(data_path, "CH.csv"),
  show_col_types = FALSE
) %>%
  select(iso3, country, year, CH_index) %>%
  distinct(iso3, year, .keep_all = TRUE)  # Eliminar duplicados

cat("   - CH:", nrow(ch_data), "observaciones\n")

# SMC (con índice calculado)
smc_data <- read_csv(
  file.path(data_path, "SMC.csv"),
  show_col_types = FALSE
) %>%
  select(iso3, year, SMC_index) %>%
  distinct(iso3, year, .keep_all = TRUE)  # Eliminar duplicados

# Agregar nombre de país a SMC usando ESR o CH como referencia
country_mapping <- esr_data %>%
  select(iso3, country) %>%
  distinct()

smc_data <- smc_data %>%
  left_join(country_mapping, by = "iso3") %>%
  select(iso3, country, year, SMC_index)

cat("   - SMC:", nrow(smc_data), "observaciones\n\n")

# ============================================================================
# 2. CONSOLIDAR EN FORMATO ANCHO
# ============================================================================

cat("2. Consolidando datos en formato ancho...\n")

# Unir todos los índices
indices_wide <- esr_data %>%
  full_join(ch_data, by = c("iso3", "country", "year")) %>%
  full_join(smc_data, by = c("iso3", "country", "year")) %>%
  arrange(iso3, year)

cat("   - Datos consolidados:", nrow(indices_wide), "observaciones\n")
cat("   - Países únicos:", n_distinct(indices_wide$iso3), "\n")
cat("   - Período:", min(indices_wide$year, na.rm = TRUE), "-",
    max(indices_wide$year, na.rm = TRUE), "\n\n")

# Guardar versión ancha
output_file_wide <- file.path(
  output_path,
  paste0("INDICES_CONSOLIDADOS_WIDE_", Sys.Date(), ".csv")
)
write_csv(indices_wide, output_file_wide)
cat("   ✓ Guardado formato ancho:", basename(output_file_wide), "\n\n")

# ============================================================================
# 3. CONVERTIR A FORMATO LARGO (PANEL LARGO)
# ============================================================================

cat("3. Convirtiendo a formato panel largo...\n")

indices_long <- indices_wide %>%
  pivot_longer(
    cols = c(ESR_index, CH_index, SMC_index),
    names_to = "variable",
    values_to = "value"
  ) %>%
  # Limpiar nombre de variable (remover "_index")
  mutate(variable = gsub("_index$", "", variable)) %>%
  # Ordenar
  arrange(iso3, year, variable) %>%
  # Filtrar valores NA
  filter(!is.na(value))

cat("   - Observaciones totales:", nrow(indices_long), "\n")
cat("   - Variables:", unique(indices_long$variable), "\n\n")

# Guardar versión larga
output_file_long <- file.path(
  output_path,
  paste0("INDICES_CONSOLIDADOS_LONG_", Sys.Date(), ".csv")
)
write_csv(indices_long, output_file_long)
cat("   ✓ Guardado formato largo:", basename(output_file_long), "\n\n")

# ============================================================================
# 4. ESTADÍSTICAS DESCRIPTIVAS
# ============================================================================

cat("4. Generando estadísticas descriptivas...\n\n")

# Estadísticas por variable
stats_by_variable <- indices_long %>%
  group_by(variable) %>%
  summarise(
    n_obs = n(),
    n_countries = n_distinct(iso3),
    n_years = n_distinct(year),
    mean = mean(value, na.rm = TRUE),
    median = median(value, na.rm = TRUE),
    sd = sd(value, na.rm = TRUE),
    min = min(value, na.rm = TRUE),
    max = max(value, na.rm = TRUE),
    p25 = quantile(value, 0.25, na.rm = TRUE),
    p75 = quantile(value, 0.75, na.rm = TRUE),
    iqr = IQR(value, na.rm = TRUE),
    .groups = "drop"
  )

print(stats_by_variable)
cat("\n")

# Guardar estadísticas
stats_file <- file.path(
  output_path,
  paste0("INDICES_STATISTICS_", Sys.Date(), ".csv")
)
write_csv(stats_by_variable, stats_file)
cat("   ✓ Guardadas estadísticas:", basename(stats_file), "\n\n")

# Estadísticas por país (promedio temporal)
stats_by_country <- indices_long %>%
  group_by(iso3, country, variable) %>%
  summarise(
    n_obs = n(),
    mean_value = mean(value, na.rm = TRUE),
    sd_value = sd(value, na.rm = TRUE),
    min_value = min(value, na.rm = TRUE),
    max_value = max(value, na.rm = TRUE),
    .groups = "drop"
  ) %>%
  arrange(variable, desc(mean_value))

# Guardar estadísticas por país
stats_country_file <- file.path(
  output_path,
  paste0("INDICES_BY_COUNTRY_", Sys.Date(), ".csv")
)
write_csv(stats_by_country, stats_country_file)
cat("   ✓ Guardadas estadísticas por país:", basename(stats_country_file), "\n\n")

# TOP 10 y BOTTOM 10 por variable
cat("5. TOP 10 y BOTTOM 10 países (promedio temporal):\n\n")

for (var in unique(stats_by_country$variable)) {
  var_data <- stats_by_country %>% filter(variable == var)

  cat("   ", var, ":\n")
  cat("   TOP 10:\n")
  top_10 <- var_data %>%
    slice_max(mean_value, n = 10) %>%
    select(country, mean_value)
  print(top_10, n = 10)

  cat("\n   BOTTOM 10:\n")
  bottom_10 <- var_data %>%
    slice_min(mean_value, n = 10) %>%
    select(country, mean_value)
  print(bottom_10, n = 10)
  cat("\n")
}

# ============================================================================
# 6. MATRIZ DE CORRELACIONES
# ============================================================================

cat("6. Calculando correlaciones entre índices...\n\n")

# Crear matriz de correlaciones (formato ancho necesario)
cor_data <- indices_wide %>%
  select(ESR_index, CH_index, SMC_index) %>%
  na.omit()

if (nrow(cor_data) > 0) {
  cor_matrix <- cor(cor_data, use = "pairwise.complete.obs")
  cat("Matriz de correlaciones:\n")
  print(round(cor_matrix, 3))
  cat("\n")

  # Guardar matriz de correlaciones
  cor_file <- file.path(
    output_path,
    paste0("INDICES_CORRELATIONS_", Sys.Date(), ".csv")
  )
  write.csv(cor_matrix, cor_file, row.names = TRUE)
  cat("   ✓ Guardada matriz de correlaciones:", basename(cor_file), "\n\n")
} else {
  cat("   ⚠ No hay suficientes datos para calcular correlaciones\n\n")
}

# ============================================================================
# 7. COBERTURA TEMPORAL
# ============================================================================

cat("7. Análisis de cobertura temporal...\n\n")

coverage_temporal <- indices_long %>%
  group_by(variable, year) %>%
  summarise(
    n_countries = n_distinct(iso3),
    n_obs = n(),
    mean_value = mean(value, na.rm = TRUE),
    .groups = "drop"
  ) %>%
  arrange(variable, year)

# Guardar cobertura temporal
coverage_file <- file.path(
  output_path,
  paste0("INDICES_TEMPORAL_COVERAGE_", Sys.Date(), ".csv")
)
write_csv(coverage_temporal, coverage_file)
cat("   ✓ Guardada cobertura temporal:", basename(coverage_file), "\n\n")

# ============================================================================
# 8. RESUMEN FINAL
# ============================================================================

cat("=== RESUMEN DE CONSOLIDACIÓN ===\n\n")

summary_stats <- indices_long %>%
  group_by(variable) %>%
  summarise(
    Total_Obs = n(),
    Países = n_distinct(iso3),
    Años = n_distinct(year),
    Período = paste(min(year), "-", max(year)),
    Promedio = round(mean(value, na.rm = TRUE), 3),
    Mediana = round(median(value, na.rm = TRUE), 3),
    SD = round(sd(value, na.rm = TRUE), 3),
    .groups = "drop"
  )

print(summary_stats)

cat("\n=== ARCHIVOS GENERADOS ===\n\n")
cat("Datos:\n")
cat("  -", basename(output_file_wide), "\n")
cat("  -", basename(output_file_long), "\n\n")
cat("Análisis:\n")
cat("  -", basename(stats_file), "\n")
cat("  -", basename(stats_country_file), "\n")
cat("  -", basename(cor_file), "\n")
cat("  -", basename(coverage_file), "\n\n")

cat("✓ Consolidación completada exitosamente\n")
cat("Tiempo de ejecución:", format(Sys.time(), "%Y-%m-%d %H:%M:%S"), "\n")
