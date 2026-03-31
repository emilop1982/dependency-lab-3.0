################################################################################
# CBI - Central Bank Independence (Garriga)
################################################################################
# Variable: cbi_inverted
# Definición: Índice de independencia del banco central (invertido para SMC)
#             Mayor valor = menos independiente = mayor capacidad estatal
# Fuente: Garriga (2016, updated)
# URL: http://www.acarlogarriga.com/
# Cobertura temporal: 1996-2023
################################################################################

library(dplyr)
library(tidyr)
library(readr)
library(readxl)

cat("═══════════════════════════════════════════════════════════════════\n")
cat("  PROCESAMIENTO: CBI (Central Bank Independence - Garriga)\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

# Países en el análisis (42 países)
COUNTRIES_42 <- c('ARG', 'AUS', 'AUT', 'BEL', 'BOL', 'BRA', 'CAN', 'CHL',
                  'CHN', 'COL', 'CRI', 'CHE', 'DEU', 'DNK', 'ECU', 'EGY',
                  'ESP', 'FIN', 'FRA', 'GBR', 'IDN', 'IND', 'IRL', 'ITA',
                  'JPN', 'KOR', 'MEX', 'MYS', 'NLD', 'NOR', 'NZL', 'PER',
                  'PHL', 'PRY', 'RUS', 'SWE', 'THA', 'TUR', 'URY', 'USA',
                  'VNM', 'ZAF')

# Mapeo de códigos World Bank numéricos a ISO3
wb_code_to_iso3 <- c(
  '32' = 'ARG', '36' = 'AUS', '40' = 'AUT', '56' = 'BEL',
  '68' = 'BOL', '76' = 'BRA', '124' = 'CAN', '152' = 'CHL',
  '156' = 'CHN', '170' = 'COL', '188' = 'CRI', '756' = 'CHE',
  '276' = 'DEU', '208' = 'DNK', '218' = 'ECU', '818' = 'EGY',
  '724' = 'ESP', '246' = 'FIN', '250' = 'FRA', '826' = 'GBR',
  '360' = 'IDN', '356' = 'IND', '372' = 'IRL', '380' = 'ITA',
  '392' = 'JPN', '410' = 'KOR', '484' = 'MEX', '458' = 'MYS',
  '528' = 'NLD', '578' = 'NOR', '554' = 'NZL', '604' = 'PER',
  '608' = 'PHL', '600' = 'PRY', '643' = 'RUS', '752' = 'SWE',
  '764' = 'THA', '792' = 'TUR', '858' = 'URY', '840' = 'USA',
  '704' = 'VNM', '710' = 'ZAF'
)

# ============================================================================
# PASO 1: LEER ARCHIVO CBI
# ============================================================================

cat("📥 PASO 1: Leyendo archivo CBI (Garriga)\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

input_file <- "data/input/SMC/CBI_web_last_version.xlsx"
cbi_raw <- read_excel(input_file, sheet = 1)

cat(sprintf("✅ Archivo leído\n"))
cat(sprintf("   Dimensiones: %d filas × %d columnas\n", nrow(cbi_raw), ncol(cbi_raw)))

# ============================================================================
# PASO 2: FILTRAR Y LIMPIAR
# ============================================================================

cat("\n\n🔍 PASO 2: Filtrando datos\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

# Seleccionar columnas relevantes
# lvaw_garriga = weighted average CBI index (preferido)
cbi_clean <- cbi_raw %>%
  select(year, cname, ccodewb, lvaw_garriga) %>%
  filter(!is.na(lvaw_garriga)) %>%
  mutate(ccodewb = as.character(ccodewb))

cat(sprintf("Variables seleccionadas:\n"))
cat("  - year: Año\n")
cat("  - ccodewb: Código World Bank\n")
cat("  - lvaw_garriga: CBI index (weighted average)\n\n")

# ============================================================================
# PASO 3: MAPEAR A ISO3
# ============================================================================

cat("🗺️  PASO 3: Mapeando códigos WB a ISO3\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

cbi_mapped <- cbi_clean %>%
  mutate(iso3 = wb_code_to_iso3[ccodewb]) %>%
  filter(!is.na(iso3)) %>%
  select(iso3, year, cbi = lvaw_garriga)

# Filtrar solo nuestros 42 países y período 1996-2023
cbi_filtered <- cbi_mapped %>%
  filter(iso3 %in% COUNTRIES_42,
         year >= 1996, year <= 2023)

cat(sprintf("✅ Países filtrados: %d de 42\n", length(unique(cbi_filtered$iso3))))
cat(sprintf("   Observaciones: %d\n", nrow(cbi_filtered)))

# Verificar cobertura
missing_countries <- setdiff(COUNTRIES_42, unique(cbi_filtered$iso3))
if (length(missing_countries) > 0) {
  cat(sprintf("\n⚠️  Países faltantes (%d): %s\n",
              length(missing_countries),
              paste(missing_countries, collapse = ', ')))
}

# ============================================================================
# PASO 4: NORMALIZAR E INVERTIR
# ============================================================================

cat("\n\n📐 PASO 4: Normalizando e invirtiendo CBI\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

# Estadísticas CBI original
cbi_stats <- cbi_filtered %>%
  summarise(
    min = min(cbi, na.rm = TRUE),
    max = max(cbi, na.rm = TRUE),
    mean = mean(cbi, na.rm = TRUE),
    median = median(cbi, na.rm = TRUE)
  )

cat("CBI original (lvaw_garriga):\n")
print(cbi_stats)
cat("\nInterpretación:\n")
cat("  - Rango: [0, 1] (ya normalizado por Garriga)\n")
cat("  - 0 = Totalmente dependiente del gobierno\n")
cat("  - 1 = Totalmente independiente\n\n")

# CBI ya viene normalizado [0,1], solo necesitamos invertir
cbi_normalized <- cbi_filtered %>%
  mutate(
    cbi_norm = cbi,  # Ya está en [0,1]
    # Invertir: mayor independencia = menor capacidad estatal
    # Por tanto: cbi_inverted = 1 - cbi
    cbi_inverted = 1 - cbi_norm
  )

cat("CBI normalizado e invertido:\n")
cat("  - cbi_norm: [0, 1] donde 1 = máxima independencia\n")
cat("  - cbi_inverted: [0, 1] donde 1 = mínima independencia (máxima capacidad estatal)\n\n")

# Verificar inversión
cat("Verificación (países con máxima/mínima independencia, año más reciente disponible):\n")

# Tomar último año disponible por país
latest_year_data <- cbi_normalized %>%
  group_by(iso3) %>%
  filter(year == max(year)) %>%
  ungroup()

top_independent <- latest_year_data %>%
  arrange(desc(cbi_norm)) %>%
  select(iso3, year, cbi, cbi_norm, cbi_inverted) %>%
  head(5)

cat("\nMás independientes (menor capacidad estatal):\n")
print(top_independent)

top_dependent <- latest_year_data %>%
  arrange(cbi_norm) %>%
  select(iso3, year, cbi, cbi_norm, cbi_inverted) %>%
  head(5)

cat("\nMenos independientes (mayor capacidad estatal):\n")
print(top_dependent)

# ============================================================================
# PASO 5: EXPANDIR A PANEL COMPLETO
# ============================================================================

cat("\n\n📋 PASO 5: Expandiendo a panel completo (1996-2023)\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

# Crear panel completo
full_panel <- expand.grid(
  iso3 = COUNTRIES_42,
  year = 1996:2023,
  stringsAsFactors = FALSE
)

# CBI cambia poco (solo con reformas legales)
# Para años faltantes, usar forward fill (último valor conocido)
cbi_panel <- full_panel %>%
  left_join(cbi_normalized, by = c('iso3', 'year')) %>%
  group_by(iso3) %>%
  arrange(year) %>%
  # Forward fill: usar último valor conocido
  tidyr::fill(cbi, cbi_norm, cbi_inverted, .direction = 'down') %>%
  # Backward fill para años iniciales sin datos
  tidyr::fill(cbi, cbi_norm, cbi_inverted, .direction = 'up') %>%
  ungroup()

# Estadísticas de cobertura
coverage_stats <- cbi_panel %>%
  summarise(
    total_obs = n(),
    valid_obs = sum(!is.na(cbi)),
    missing_obs = sum(is.na(cbi)),
    coverage_pct = valid_obs / total_obs * 100
  )

cat("Cobertura después de forward/backward fill:\n")
print(coverage_stats)

# ============================================================================
# PASO 6: GUARDAR DATOS
# ============================================================================

cat("\n\n💾 PASO 6: Guardando datos procesados\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

output_file <- "data/input/SMC/cbi.csv"
write_csv(cbi_panel, output_file)

cat("✅ Datos guardados en:", output_file, "\n")
cat(sprintf("   Observaciones: %d\n", nrow(cbi_panel)))
cat(sprintf("   Países: %d\n", length(unique(cbi_panel$iso3))))
cat(sprintf("   Período: %d-%d\n", min(cbi_panel$year), max(cbi_panel$year)))
cat(sprintf("   Cobertura: %.1f%%\n", coverage_stats$coverage_pct))

# Países sin datos
countries_no_data <- cbi_panel %>%
  group_by(iso3) %>%
  summarise(has_data = any(!is.na(cbi))) %>%
  filter(!has_data) %>%
  pull(iso3)

if (length(countries_no_data) > 0) {
  cat(sprintf("\n⚠️  Países sin datos CBI (%d): %s\n",
              length(countries_no_data),
              paste(countries_no_data, collapse = ', ')))
}

cat("\n════════════════════════════════════════════════════════════════════\n")
cat("  COMPLETADO: cbi_inverted\n")
cat("════════════════════════════════════════════════════════════════════\n")
