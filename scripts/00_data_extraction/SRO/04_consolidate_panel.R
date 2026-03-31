# =============================================================================
# SCRIPT: Consolidar panel SRO de 3 países
# Dependency Lab 3.0
# Fecha: 31 Marzo 2026
# =============================================================================
# Objetivo: Consolidar datos SRO de Vietnam, Indonesia y Malaysia en un solo
#           panel CSV para análisis comparativo
# =============================================================================

library(tidyverse)
library(here)

cat("=== Consolidación Panel SRO (3 países) ===\n\n")

# Configuración
sro_dir <- here("data/processed/SRO")
output_dir <- here("data/processed/SRO")

# -----------------------------------------------------------------------------
# 1. Leer archivos consolidados de cada país
# -----------------------------------------------------------------------------

cat("--- Leyendo archivos individuales ---\n")

vietnam <- read_csv(file.path(sro_dir, "Vietnam_SRO_long.csv"),
                    show_col_types = FALSE)
cat("✅ Vietnam:", nrow(vietnam), "obs\n")

indonesia <- read_csv(file.path(sro_dir, "Indonesia_SRO_long.csv"),
                      show_col_types = FALSE)
cat("✅ Indonesia:", nrow(indonesia), "obs\n")

malaysia <- read_csv(file.path(sro_dir, "Malaysia_SRO_long.csv"),
                     show_col_types = FALSE)
cat("✅ Malaysia:", nrow(malaysia), "obs\n")

# -----------------------------------------------------------------------------
# 2. Verificar estructura de columnas
# -----------------------------------------------------------------------------

cat("\n--- Verificando estructura ---\n")

cat("Columnas Vietnam:", paste(names(vietnam), collapse = ", "), "\n")
cat("Columnas Indonesia:", paste(names(indonesia), collapse = ", "), "\n")
cat("Columnas Malaysia:", paste(names(malaysia), collapse = ", "), "\n")

# Verificar que todas tienen las mismas columnas
if (!all(names(vietnam) == names(indonesia)) ||
    !all(names(vietnam) == names(malaysia))) {
  cat("\n⚠️  ADVERTENCIA: Las columnas no coinciden exactamente\n")
  cat("Se procederá con bind_rows que maneja columnas faltantes\n")
}

# -----------------------------------------------------------------------------
# 3. Consolidar en un solo dataframe
# -----------------------------------------------------------------------------

cat("\n--- Consolidando panel ---\n")

sro_panel <- bind_rows(vietnam, indonesia, malaysia)

cat("Total observaciones:", nrow(sro_panel), "\n")
cat("Países:", n_distinct(sro_panel$country), "\n")
cat("Período:", min(sro_panel$year, na.rm = TRUE), "-",
    max(sro_panel$year, na.rm = TRUE), "\n")
cat("Variables únicas:", n_distinct(sro_panel$variable), "\n")

# -----------------------------------------------------------------------------
# 4. Estadísticas por país
# -----------------------------------------------------------------------------

cat("\n--- Estadísticas por país ---\n")

stats_country <- sro_panel %>%
  group_by(country, iso3) %>%
  summarise(
    n_obs = n(),
    n_variables = n_distinct(variable),
    years = paste(min(year, na.rm = TRUE), "-", max(year, na.rm = TRUE)),
    pct_missing = round(sum(is.na(value)) / n() * 100, 1),
    .groups = "drop"
  )

print(stats_country)

# -----------------------------------------------------------------------------
# 5. Estadísticas por nivel SRO
# -----------------------------------------------------------------------------

cat("\n--- Estadísticas por nivel SRO ---\n")

stats_level <- sro_panel %>%
  group_by(level) %>%
  summarise(
    n_countries = n_distinct(country),
    n_variables = n_distinct(variable),
    n_obs = n(),
    years = paste(min(year, na.rm = TRUE), "-", max(year, na.rm = TRUE)),
    pct_missing = round(sum(is.na(value)) / n() * 100, 1),
    .groups = "drop"
  ) %>%
  arrange(level)

print(stats_level)

# -----------------------------------------------------------------------------
# 6. Estadísticas por nivel y país
# -----------------------------------------------------------------------------

cat("\n--- Cobertura por nivel y país ---\n")

coverage <- sro_panel %>%
  group_by(country, level) %>%
  summarise(
    n_variables = n_distinct(variable),
    n_obs = n(),
    .groups = "drop"
  ) %>%
  pivot_wider(
    names_from = country,
    values_from = c(n_variables, n_obs),
    names_sep = "_"
  )

print(coverage)

# -----------------------------------------------------------------------------
# 7. Exportar panel consolidado
# -----------------------------------------------------------------------------

cat("\n--- Exportando panel ---\n")

# Panel LONG (formato tidy)
output_panel <- file.path(output_dir, "SRO_PANEL_3countries.csv")
write_csv(sro_panel, output_panel)
cat("✅ Panel LONG exportado:", output_panel, "\n")

# Panel WIDE (para análisis)
cat("\n--- Creando versión WIDE ---\n")

# Crear identificador único para cada variable
sro_panel_wide <- sro_panel %>%
  mutate(
    # Combinar variable + sheet para identificador único
    var_id = paste(level, category, variable, sheet, sep = "_")
  ) %>%
  select(country, iso3, year, var_id, value) %>%
  # Agregar por variable si hay duplicados (tomar promedio)
  group_by(country, iso3, year, var_id) %>%
  summarise(value = mean(value, na.rm = TRUE), .groups = "drop") %>%
  # Pivotar a wide
  pivot_wider(
    names_from = var_id,
    values_from = value
  )

cat("Dimensiones panel WIDE:", nrow(sro_panel_wide), "filas x",
    ncol(sro_panel_wide), "columnas\n")

output_panel_wide <- file.path(output_dir, "SRO_PANEL_3countries_wide.csv")
write_csv(sro_panel_wide, output_panel_wide)
cat("✅ Panel WIDE exportado:", output_panel_wide, "\n")

# -----------------------------------------------------------------------------
# 8. Exportar por nivel (separado)
# -----------------------------------------------------------------------------

cat("\n--- Exportando por nivel ---\n")

for (lvl in unique(sro_panel$level)) {

  data_level <- sro_panel %>%
    filter(level == lvl) %>%
    select(country, iso3, year, variable, sheet, value) %>%
    # Crear identificador único
    mutate(var_full = paste(variable, sheet, sep = "_")) %>%
    select(-variable, -sheet) %>%
    # Pivotar
    pivot_wider(
      names_from = var_full,
      values_from = value,
      values_fn = mean  # Promediar si hay duplicados
    )

  output_level <- file.path(output_dir, paste0("SRO_PANEL_", lvl, ".csv"))
  write_csv(data_level, output_level)
  cat("✅ Exportado (", lvl, "):", output_level,
      "- Dim:", nrow(data_level), "x", ncol(data_level), "\n")
}

# -----------------------------------------------------------------------------
# 9. Reporte de calidad del panel
# -----------------------------------------------------------------------------

cat("\n--- Reporte de calidad del panel ---\n")

quality_panel <- sro_panel %>%
  group_by(country, level, category, variable) %>%
  summarise(
    n_years = n_distinct(year),
    year_min = min(year, na.rm = TRUE),
    year_max = max(year, na.rm = TRUE),
    n_obs = n(),
    n_missing = sum(is.na(value)),
    pct_missing = round(n_missing / n_obs * 100, 1),
    mean_value = round(mean(value, na.rm = TRUE), 2),
    sd_value = round(sd(value, na.rm = TRUE), 2),
    .groups = "drop"
  ) %>%
  arrange(country, level, category, variable)

output_quality <- file.path(output_dir, "SRO_PANEL_quality_report.csv")
write_csv(quality_panel, output_quality)
cat("✅ Reporte de calidad:", output_quality, "\n")

# Variables con >20% missing por país
cat("\nVariables con >20% missing data:\n")
missing_vars <- quality_panel %>%
  filter(pct_missing > 20) %>%
  select(country, level, category, variable, year_min, year_max, pct_missing)

if (nrow(missing_vars) > 0) {
  print(missing_vars)
} else {
  cat("  (Ninguna)\n")
}

# -----------------------------------------------------------------------------
# 10. Resumen final
# -----------------------------------------------------------------------------

cat("\n========================================\n")
cat("PANEL SRO CONSOLIDADO\n")
cat("========================================\n")
cat("Países:", n_distinct(sro_panel$country),
    "-", paste(unique(sro_panel$country), collapse = ", "), "\n")
cat("Total observaciones:", nrow(sro_panel), "\n")
cat("Variables totales:", n_distinct(sro_panel$variable), "\n")
cat("Período:", min(sro_panel$year, na.rm = TRUE), "-",
    max(sro_panel$year, na.rm = TRUE), "\n")
cat("Missing data global:", round(sum(is.na(sro_panel$value)) / nrow(sro_panel) * 100, 2), "%\n")
cat("\nNiveles SRO:\n")
cat("  - L1: Material Foundations (",
    sum(stats_level$level == "L1"), "variables)\n", sep = "")
cat("  - L2: Transformation Capacity (",
    sum(stats_level$level == "L2"), "variables)\n", sep = "")
cat("  - L3: Human Capital (",
    sum(stats_level$level == "L3"), "variables)\n", sep = "")
cat("  - L4: Social Cohesion (",
    sum(stats_level$level == "L4"), "variables)\n", sep = "")
cat("  - Sup: Supplementary (",
    sum(stats_level$level == "Sup"), "variables)\n", sep = "")
cat("\nArchivos generados:\n")
cat("  - SRO_PANEL_3countries.csv (LONG)\n")
cat("  - SRO_PANEL_3countries_wide.csv (WIDE)\n")
cat("  - SRO_PANEL_L1.csv\n")
cat("  - SRO_PANEL_L2.csv\n")
cat("  - SRO_PANEL_L3.csv\n")
cat("  - SRO_PANEL_L4.csv\n")
cat("  - SRO_PANEL_Sup.csv\n")
cat("  - SRO_PANEL_quality_report.csv\n")
cat("========================================\n\n")
