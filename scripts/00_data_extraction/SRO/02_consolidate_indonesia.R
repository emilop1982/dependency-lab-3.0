# =============================================================================
# SCRIPT: Consolidación datos SRO Indonesia
# Dependency Lab 3.0
# Fecha: 31 Marzo 2026
# =============================================================================
# Objetivo: Leer todos los archivos Excel SRO de Indonesia y consolidar en un
#           solo CSV limpio con formato estandarizado
# =============================================================================

library(tidyverse)
library(readxl)
library(here)

# Configuración
country <- "Indonesia"
iso3 <- "IDN"
sro_dir <- here("data/raw/SRO/Indonesia/ORIGINAL")
output_dir <- here("data/processed/SRO")

# Crear directorio output si no existe
if (!dir.exists(output_dir)) {
  dir.create(output_dir, recursive = TRUE)
}

cat("=== Consolidación SRO Indonesia ===\n")
cat("Directorio input:", sro_dir, "\n")
cat("Directorio output:", output_dir, "\n\n")

# -----------------------------------------------------------------------------
# 1. Listar todos los archivos Excel
# -----------------------------------------------------------------------------

files <- list.files(sro_dir, pattern = "\\.xlsx$", full.names = TRUE)

cat("Archivos encontrados:", length(files), "\n")
for (f in files) {
  cat("  -", basename(f), "\n")
}
cat("\n")

# -----------------------------------------------------------------------------
# 2. Función para leer y procesar cada archivo
# -----------------------------------------------------------------------------

process_sro_file <- function(file_path) {

  filename <- basename(file_path)
  cat("Procesando:", filename, "... ")

  tryCatch({

    # Extraer metadata del nombre del archivo
    # Formato: SRO_L[nivel]_[category]_[variable]_Vietnam.xlsx
    parts <- str_split(filename, "_")[[1]]

    level <- parts[2]                    # L1, L2, L3, L4, Sup
    category <- parts[3]                 # Health, Energy, Edu, etc.
    variable_name <- parts[4]            # LifeExpectancy, etc.

    # Obtener todas las hojas del Excel
    sheets <- excel_sheets(file_path)

    # Procesar cada hoja (pueden ser variantes del mismo indicador)
    all_data <- list()

    for (sheet_name in sheets) {

      # Leer Excel saltando primera fila (título) y usando fila 2 como headers
      # Row 1: "Life expectancy at birth, total (years)"
      # Row 2: "Year", "Value", "Unit"
      # Row 3+: datos
      data_raw <- read_excel(file_path, sheet = sheet_name, skip = 1)

      # Limpiar nombres de columnas
      names(data_raw) <- str_trim(names(data_raw))

      # Detectar estructura del Excel
      # La estructura típica es: Year, Value, Unit

      if ("Year" %in% names(data_raw) || "year" %in% tolower(names(data_raw))) {
        # Estructura tipo: Year, Value, Unit
        data_clean <- data_raw %>%
          select(matches("^Year$|^year$", ignore.case = TRUE),
                 matches("^Value$|^value$", ignore.case = TRUE)) %>%
          rename(
            year = 1,
            value = 2
          ) %>%
          filter(!is.na(year), !is.na(value))

      } else {
        # Estructura tipo: columnas son años (poco probable pero mantener)
        data_clean <- data_raw %>%
          pivot_longer(
            cols = -1,
            names_to = "year",
            values_to = "value"
          ) %>%
          select(year, value) %>%
          mutate(year = as.numeric(str_extract(year, "\\d{4}"))) %>%
          filter(!is.na(year), !is.na(value))
      }

      # Agregar metadata
      data_clean <- data_clean %>%
        mutate(
          country = country,
          iso3 = iso3,
          level = level,
          category = category,
          variable = variable_name,
          sheet = sheet_name,  # Guardar qué hoja es (total, female, male, etc.)
          source_file = filename
        ) %>%
        select(country, iso3, year, level, category, variable, sheet, value, source_file)

      all_data[[sheet_name]] <- data_clean
    }

    # Consolidar todas las hojas
    data_final <- bind_rows(all_data)

    cat("OK (", nrow(data_final), "obs,", length(sheets), "sheets)\n")

    return(data_final)

  }, error = function(e) {
    cat("ERROR -", e$message, "\n")
    return(NULL)
  })
}

# -----------------------------------------------------------------------------
# 3. Procesar todos los archivos
# -----------------------------------------------------------------------------

cat("\n--- Procesando archivos ---\n")

sro_data_list <- map(files, process_sro_file)

# Filtrar NULLs (archivos con error)
sro_data_list <- sro_data_list[!sapply(sro_data_list, is.null)]

cat("\nArchivos procesados exitosamente:", length(sro_data_list), "\n\n")

# -----------------------------------------------------------------------------
# 4. Consolidar en un solo dataframe
# -----------------------------------------------------------------------------

cat("--- Consolidando datos ---\n")

sro_indonesia_long <- bind_rows(sro_data_list)

cat("Total observaciones:", nrow(sro_indonesia_long), "\n")
cat("Período:", min(sro_indonesia_long$year, na.rm = TRUE), "-",
    max(sro_indonesia_long$year, na.rm = TRUE), "\n")
cat("Variables únicas:", n_distinct(sro_indonesia_long$variable), "\n")

# -----------------------------------------------------------------------------
# 5. Estadísticas descriptivas
# -----------------------------------------------------------------------------

cat("\n--- Estadísticas por nivel ---\n")

stats_by_level <- sro_indonesia_long %>%
  group_by(level) %>%
  summarise(
    n_variables = n_distinct(variable),
    n_obs = n(),
    years = paste(min(year, na.rm = TRUE), "-", max(year, na.rm = TRUE)),
    pct_missing = round(sum(is.na(value)) / n() * 100, 1)
  )

print(stats_by_level)

cat("\n--- Variables por categoría ---\n")

stats_by_category <- sro_indonesia_long %>%
  group_by(level, category) %>%
  summarise(
    n_variables = n_distinct(variable),
    n_obs = n(),
    .groups = "drop"
  ) %>%
  arrange(level, category)

print(stats_by_category)

# -----------------------------------------------------------------------------
# 6. Crear versión WIDE (para análisis)
# -----------------------------------------------------------------------------

cat("\n--- Creando versión WIDE ---\n")

sro_indonesia_wide <- sro_indonesia_long %>%
  # Crear nombre de columna único
  mutate(col_name = paste(level, category, variable, sep = "_")) %>%
  select(country, iso3, year, col_name, value) %>%
  pivot_wider(
    names_from = col_name,
    values_from = value
  )

cat("Columnas en versión wide:", ncol(sro_indonesia_wide), "\n")

# -----------------------------------------------------------------------------
# 7. Exportar archivos
# -----------------------------------------------------------------------------

cat("\n--- Exportando archivos ---\n")

# Versión LONG (formato tidy)
output_long <- file.path(output_dir, "Indonesia_SRO_long.csv")
write_csv(sro_indonesia_long, output_long)
cat("✅ Exportado (LONG):", output_long, "\n")

# Versión WIDE (para análisis)
output_wide <- file.path(output_dir, "Indonesia_SRO_wide.csv")
write_csv(sro_indonesia_wide, output_wide)
cat("✅ Exportado (WIDE):", output_wide, "\n")

# Versión por nivel (separados)
for (lvl in unique(sro_indonesia_long$level)) {

  data_level <- sro_indonesia_long %>%
    filter(level == lvl) %>%
    pivot_wider(
      id_cols = c(country, iso3, year),
      names_from = variable,
      values_from = value
    )

  output_level <- file.path(output_dir, paste0("Indonesia_", lvl, ".csv"))
  write_csv(data_level, output_level)
  cat("✅ Exportado (", lvl, "):", output_level, "\n")
}

# -----------------------------------------------------------------------------
# 8. Reporte de calidad de datos
# -----------------------------------------------------------------------------

cat("\n--- Reporte de calidad ---\n")

quality_report <- sro_indonesia_long %>%
  group_by(level, category, variable) %>%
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
  arrange(level, category, variable)

output_quality <- file.path(output_dir, "Indonesia_SRO_quality_report.csv")
write_csv(quality_report, output_quality)
cat("✅ Reporte de calidad:", output_quality, "\n")

# Mostrar variables con missing data significativo (>20%)
cat("\nVariables con >20% missing data:\n")
missing_vars <- quality_report %>%
  filter(pct_missing > 20) %>%
  select(level, category, variable, year_min, year_max, pct_missing)

if (nrow(missing_vars) > 0) {
  print(missing_vars)
} else {
  cat("  (Ninguna)\n")
}

# -----------------------------------------------------------------------------
# 9. Resumen final
# -----------------------------------------------------------------------------

cat("\n========================================\n")
cat("CONSOLIDACIÓN COMPLETADA\n")
cat("========================================\n")
cat("País:", country, "(", iso3, ")\n")
cat("Archivos procesados:", length(sro_data_list), "/", length(files), "\n")
cat("Total observaciones:", nrow(sro_indonesia_long), "\n")
cat("Variables:", n_distinct(sro_indonesia_long$variable), "\n")
cat("Período:", min(sro_indonesia_long$year, na.rm = TRUE), "-",
    max(sro_indonesia_long$year, na.rm = TRUE), "\n")
cat("\nArchivos generados:\n")
cat("  - Indonesia_SRO_long.csv\n")
cat("  - Indonesia_SRO_wide.csv\n")
cat("  - Indonesia_L1.csv\n")
cat("  - Indonesia_L2.csv\n")
cat("  - Indonesia_L3.csv\n")
cat("  - Indonesia_L4.csv\n")
cat("  - Indonesia_Sup.csv (si existe)\n")
cat("  - Indonesia_SRO_quality_report.csv\n")
cat("========================================\n\n")
