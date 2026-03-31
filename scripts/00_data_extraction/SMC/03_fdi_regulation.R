################################################################################
# FDI REGULATION - OECD FDI Regulatory Restrictiveness Index
################################################################################
# Variable: fdi_regulation
# Definición: Índice de restricciones regulatorias a la inversión extranjera directa
#             Mayor valor = más restrictivo = mayor capacidad estatal de controlar FDI
# Fuente: OECD FDI Regulatory Restrictiveness Index
# URL: https://stats.oecd.org/Index.aspx?DataSetCode=FDIINDEX
# Cobertura temporal: 1997-2023 (irregular)
################################################################################

library(dplyr)
library(tidyr)
library(readr)

cat("═══════════════════════════════════════════════════════════════════\n")
cat("  PROCESAMIENTO: FDI Regulation (OECD FDI Index)\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

# Países en el análisis (42 países)
COUNTRIES_42 <- c('ARG', 'AUS', 'AUT', 'BEL', 'BOL', 'BRA', 'CAN', 'CHL',
                  'CHN', 'COL', 'CRI', 'CHE', 'DEU', 'DNK', 'ECU', 'EGY',
                  'ESP', 'FIN', 'FRA', 'GBR', 'IDN', 'IND', 'IRL', 'ITA',
                  'JPN', 'KOR', 'MEX', 'MYS', 'NLD', 'NOR', 'NZL', 'PER',
                  'PHL', 'PRY', 'RUS', 'SWE', 'THA', 'TUR', 'URY', 'USA',
                  'VNM', 'ZAF')

# ============================================================================
# PASO 1: LEER ARCHIVO FDI (31MB CSV)
# ============================================================================

cat("📥 PASO 1: Leyendo archivo OECD FDI Index (31 MB)\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

input_file <- "data/input/SMC/OECD,DF_FDIINDEX,+all.csv"
fdi_raw <- read_csv(input_file, show_col_types = FALSE)

cat(sprintf("✅ Archivo leído\n"))
cat(sprintf("   Dimensiones: %d filas × %d columnas\n", nrow(fdi_raw), ncol(fdi_raw)))

# ============================================================================
# PASO 2: FILTRAR SECTOR TOTAL
# ============================================================================

cat("\n\n🔍 PASO 2: Filtrando sector 'Total FDI Index'\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

# Filtrar solo "Total FDI Index" (agregado de todos los sectores)
fdi_total <- fdi_raw %>%
  filter(`Sector / Industry` == "Total FDI Index") %>%
  select(iso3 = LOCATION,
         country = Country,
         year = TIME_PERIOD,
         fdi_index = OBS_VALUE) %>%
  mutate(
    year = as.numeric(year),
    fdi_index = as.numeric(fdi_index)
  ) %>%
  filter(!is.na(fdi_index))

cat(sprintf("Observaciones con Total FDI Index: %d\n", nrow(fdi_total)))
cat(sprintf("Países únicos: %d\n", length(unique(fdi_total$iso3))))
cat(sprintf("Años únicos: %d\n", length(unique(fdi_total$year))))

cat("\nAños disponibles:\n")
print(sort(unique(fdi_total$year)))

# ============================================================================
# PASO 3: FILTRAR NUESTROS 42 PAÍSES
# ============================================================================

cat("\n\n🗺️  PASO 3: Filtrando 42 países del análisis\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

fdi_filtered <- fdi_total %>%
  filter(iso3 %in% COUNTRIES_42,
         year >= 1996, year <= 2023)

cat(sprintf("✅ Países filtrados: %d de 42\n", length(unique(fdi_filtered$iso3))))
cat(sprintf("   Observaciones: %d\n", nrow(fdi_filtered)))

# Verificar cobertura por país
coverage_by_country <- fdi_filtered %>%
  group_by(iso3) %>%
  summarise(n_years = n()) %>%
  arrange(desc(n_years))

cat("\nCobertura por país (TOP 10):\n")
print(head(coverage_by_country, 10))

# Países faltantes
missing_countries <- setdiff(COUNTRIES_42, unique(fdi_filtered$iso3))
if (length(missing_countries) > 0) {
  cat(sprintf("\n⚠️  Países SIN datos FDI (%d): %s\n",
              length(missing_countries),
              paste(missing_countries, collapse = ', ')))
  cat("   (Esperado: OECD FDI Index tiene cobertura limitada)\n")
}

# ============================================================================
# PASO 4: NORMALIZAR
# ============================================================================

cat("\n\n📐 PASO 4: Normalizando FDI Index\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

# Estadísticas FDI original
fdi_stats <- fdi_filtered %>%
  summarise(
    min = min(fdi_index, na.rm = TRUE),
    max = max(fdi_index, na.rm = TRUE),
    mean = mean(fdi_index, na.rm = TRUE),
    median = median(fdi_index, na.rm = TRUE)
  )

cat("FDI Index original:\n")
print(fdi_stats)
cat("\nInterpretación:\n")
cat("  - Rango: [0, 1] (ya normalizado por OECD)\n")
cat("  - 0 = Sin restricciones a FDI\n")
cat("  - 1 = Totalmente restrictivo\n")
cat("  - Mayor valor = MÁS restrictivo = MAYOR capacidad estatal\n")
cat("  - ⚠️ NO necesita inversión (ya orientado correctamente para SMC)\n\n")

# FDI Index ya está normalizado [0,1] y orientado correctamente
# Mayor valor = más restrictivo = mayor capacidad estatal
fdi_normalized <- fdi_filtered %>%
  mutate(
    fdi_regulation_norm = fdi_index  # Ya está en [0,1] y orientado correctamente
  )

# Verificar países con mayor/menor restricción
latest_year_data <- fdi_normalized %>%
  group_by(iso3) %>%
  filter(year == max(year)) %>%
  ungroup()

cat("Países con MAYOR restricción a FDI (mayor control estatal, último año):\n")
top_restrictive <- latest_year_data %>%
  arrange(desc(fdi_regulation_norm)) %>%
  select(iso3, year, fdi_index, fdi_regulation_norm) %>%
  head(5)
print(top_restrictive)

cat("\nPaíses con MENOR restricción a FDI (menor control estatal, último año):\n")
top_open <- latest_year_data %>%
  arrange(fdi_regulation_norm) %>%
  select(iso3, year, fdi_index, fdi_regulation_norm) %>%
  head(5)
print(top_open)

# ============================================================================
# PASO 5: EXPANDIR A PANEL (con forward fill)
# ============================================================================

cat("\n\n📋 PASO 5: Expandiendo a panel 1996-2023\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

# Crear panel completo solo para países con al menos un dato
countries_with_data <- unique(fdi_filtered$iso3)

full_panel <- expand.grid(
  iso3 = countries_with_data,
  year = 1996:2023,
  stringsAsFactors = FALSE
)

# FDI Regulation cambia poco entre años medidos
# Usar forward/backward fill para completar años faltantes
fdi_panel <- full_panel %>%
  left_join(fdi_normalized, by = c('iso3', 'year')) %>%
  group_by(iso3) %>%
  arrange(year) %>%
  # Forward fill
  tidyr::fill(fdi_index, fdi_regulation_norm, .direction = 'down') %>%
  # Backward fill
  tidyr::fill(fdi_index, fdi_regulation_norm, .direction = 'up') %>%
  ungroup()

# Estadísticas de cobertura
coverage_stats <- fdi_panel %>%
  summarise(
    countries_with_data = n_distinct(iso3),
    total_obs = n(),
    valid_obs = sum(!is.na(fdi_regulation_norm)),
    missing_obs = sum(is.na(fdi_regulation_norm)),
    coverage_pct = valid_obs / total_obs * 100
  )

cat("Cobertura después de forward/backward fill:\n")
print(coverage_stats)

cat(sprintf("\n⚠️  NOTA IMPORTANTE:\n"))
cat(sprintf("   - FDI Index solo disponible para %d de 42 países\n", coverage_stats$countries_with_data))
cat(sprintf("   - Países sin datos NO se incluyen en panel final\n"))
cat(sprintf("   - Cobertura limitada es característica del dataset OECD\n"))

# ============================================================================
# PASO 6: GUARDAR DATOS
# ============================================================================

cat("\n\n💾 PASO 6: Guardando datos procesados\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

output_file <- "data/input/SMC/fdi_regulation.csv"
write_csv(fdi_panel, output_file)

cat("✅ Datos guardados en:", output_file, "\n")
cat(sprintf("   Observaciones: %d\n", nrow(fdi_panel)))
cat(sprintf("   Países: %d (de 42 totales)\n", length(unique(fdi_panel$iso3))))
cat(sprintf("   Período: %d-%d\n", min(fdi_panel$year), max(fdi_panel$year)))
cat(sprintf("   Cobertura: %.1f%% (para países con datos)\n", coverage_stats$coverage_pct))

cat("\n════════════════════════════════════════════════════════════════════\n")
cat("  COMPLETADO: fdi_regulation\n")
cat("════════════════════════════════════════════════════════════════════\n")
