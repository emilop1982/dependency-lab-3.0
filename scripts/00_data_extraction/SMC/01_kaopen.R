################################################################################
# KAOPEN - Capital Account Openness Index (Chinn-Ito)
################################################################################
# Variable: kaopen_inverted
# Definición: Índice de apertura de cuenta de capitales (invertido para SMC)
#             Mayor valor = más restricciones = mayor capacidad estatal
# Fuente: Chinn & Ito (2006, updated 2023)
# URL: http://web.pdx.edu/~ito/Chinn-Ito_website.htm
# Cobertura temporal: 1996-2023
################################################################################

library(dplyr)
library(tidyr)
library(readr)
library(readxl)

cat("═══════════════════════════════════════════════════════════════════\n")
cat("  PROCESAMIENTO: KAOPEN (Chinn-Ito Capital Account Openness)\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

# Países en el análisis (42 países)
COUNTRIES_42 <- c('ARG', 'AUS', 'AUT', 'BEL', 'BOL', 'BRA', 'CAN', 'CHL',
                  'CHN', 'COL', 'CRI', 'CHE', 'DEU', 'DNK', 'ECU', 'EGY',
                  'ESP', 'FIN', 'FRA', 'GBR', 'IDN', 'IND', 'IRL', 'ITA',
                  'JPN', 'KOR', 'MEX', 'MYS', 'NLD', 'NOR', 'NZL', 'PER',
                  'PHL', 'PRY', 'RUS', 'SWE', 'THA', 'TUR', 'URY', 'USA',
                  'VNM', 'ZAF')

# ============================================================================
# PASO 1: LEER ARCHIVO KAOPEN
# ============================================================================

cat("📥 PASO 1: Leyendo archivo KAOPEN\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

# Leer archivo Excel
input_file <- "data/input/SMC/kaopen_2023.xls"

# Intentar leer diferentes hojas del Excel
sheets <- excel_sheets(input_file)
cat("Hojas disponibles en el archivo:\n")
print(sheets)

# Leer la primera hoja (usualmente es la principal)
kaopen_raw <- read_excel(input_file, sheet = 1)

cat(sprintf("\n✅ Archivo leído\n"))
cat(sprintf("   Dimensiones: %d filas × %d columnas\n", nrow(kaopen_raw), ncol(kaopen_raw)))
cat("\nPrimeras columnas:\n")
print(names(kaopen_raw)[1:min(10, ncol(kaopen_raw))])

# ============================================================================
# PASO 2: IDENTIFICAR ESTRUCTURA Y LIMPIAR
# ============================================================================

cat("\n\n🔍 PASO 2: Identificando estructura del dataset\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

# Mostrar primeras filas
cat("Primeras 5 filas:\n")
print(head(kaopen_raw, 5))

# Buscar columnas clave (pueden variar según versión)
# Típicamente: country/cn/cname, year, ka_open/kaopen
possible_country_cols <- c('ccode', 'iso3', 'country', 'iso', 'countryname')
possible_year_cols <- c('year', 'yr')
possible_kaopen_cols <- c('kaopen', 'ka_open', 'KAOPEN')

country_col <- names(kaopen_raw)[names(kaopen_raw) %in% possible_country_cols][1]
year_col <- names(kaopen_raw)[names(kaopen_raw) %in% possible_year_cols][1]
kaopen_col <- names(kaopen_raw)[names(kaopen_raw) %in% possible_kaopen_cols][1]

# Si no encuentra columnas estándar, el dataset puede estar en formato wide
if (is.na(country_col) || is.na(year_col) || is.na(kaopen_col)) {
  cat("⚠️  Dataset en formato wide (años como columnas)\n")
  cat("   Convirtiendo a formato long...\n\n")

  # Asumir que primera columna es país
  country_col <- names(kaopen_raw)[1]

  # Convertir de wide a long
  kaopen_long <- kaopen_raw %>%
    pivot_longer(
      cols = -1,  # Todas las columnas excepto la primera
      names_to = "year",
      values_to = "kaopen"
    ) %>%
    rename(country = 1) %>%
    mutate(
      year = as.numeric(year),
      kaopen = as.numeric(kaopen)
    ) %>%
    filter(!is.na(year), !is.na(kaopen))

} else {
  cat(sprintf("✅ Dataset en formato long estándar\n"))
  cat(sprintf("   País: %s\n", country_col))
  cat(sprintf("   Año: %s\n", year_col))
  cat(sprintf("   KAOPEN: %s\n\n", kaopen_col))

  kaopen_long <- kaopen_raw %>%
    select(country = all_of(country_col),
           year = all_of(year_col),
           kaopen = all_of(kaopen_col)) %>%
    mutate(
      year = as.numeric(year),
      kaopen = as.numeric(kaopen)
    )
}

# ============================================================================
# PASO 3: MAPEAR NOMBRES DE PAÍSES A ISO3
# ============================================================================

cat("\n🗺️  PASO 3: Mapeando nombres de países a códigos ISO3\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

# Mapeo de nombres (puede variar según dataset)
country_mapping <- c(
  'Argentina' = 'ARG', 'Australia' = 'AUS', 'Austria' = 'AUT',
  'Belgium' = 'BEL', 'Bolivia' = 'BOL', 'Brazil' = 'BRA',
  'Canada' = 'CAN', 'Chile' = 'CHL', 'China' = 'CHN',
  'Colombia' = 'COL', 'Costa Rica' = 'CRI', 'Switzerland' = 'CHE',
  'Germany' = 'DEU', 'Denmark' = 'DNK', 'Ecuador' = 'ECU',
  'Egypt' = 'EGY', 'Spain' = 'ESP', 'Finland' = 'FIN',
  'France' = 'FRA', 'United Kingdom' = 'GBR', 'Indonesia' = 'IDN',
  'India' = 'IND', 'Ireland' = 'IRL', 'Italy' = 'ITA',
  'Japan' = 'JPN', 'Korea' = 'KOR', 'Mexico' = 'MEX',
  'Malaysia' = 'MYS', 'Netherlands' = 'NLD', 'Norway' = 'NOR',
  'New Zealand' = 'NZL', 'Peru' = 'PER', 'Philippines' = 'PHL',
  'Paraguay' = 'PRY', 'Russia' = 'RUS', 'Sweden' = 'SWE',
  'Thailand' = 'THA', 'Turkey' = 'TUR', 'Uruguay' = 'URY',
  'United States' = 'USA', 'Vietnam' = 'VNM', 'South Africa' = 'ZAF',
  # Variaciones comunes
  'Korea, Rep.' = 'KOR', 'Russian Federation' = 'RUS',
  'Viet Nam' = 'VNM', 'Egypt, Arab Rep.' = 'EGY',
  'Türkiye' = 'TUR', 'Turkiye' = 'TUR'
)

# Si ya tiene ISO3, verificar
if (all(nchar(kaopen_long$country[!is.na(kaopen_long$country)][1:min(10, nrow(kaopen_long))]) == 3)) {
  cat("✅ Dataset ya usa códigos ISO3\n")
  kaopen_long <- kaopen_long %>%
    rename(iso3 = country)
} else {
  cat("⚠️  Mapeando nombres a ISO3\n")
  # Mapear nombres a ISO3
  kaopen_long <- kaopen_long %>%
    mutate(iso3 = country_mapping[country]) %>%
    filter(!is.na(iso3))
}

# Filtrar solo nuestros 42 países
kaopen_filtered <- kaopen_long %>%
  filter(iso3 %in% COUNTRIES_42,
         year >= 1996, year <= 2023) %>%
  select(iso3, year, kaopen)

cat(sprintf("✅ Países filtrados: %d de 42\n", length(unique(kaopen_filtered$iso3))))
cat(sprintf("   Observaciones: %d\n", nrow(kaopen_filtered)))

# Verificar cobertura
missing_countries <- setdiff(COUNTRIES_42, unique(kaopen_filtered$iso3))
if (length(missing_countries) > 0) {
  cat(sprintf("\n⚠️  Países faltantes (%d): %s\n",
              length(missing_countries),
              paste(missing_countries, collapse = ', ')))
}

# ============================================================================
# PASO 4: NORMALIZAR E INVERTIR
# ============================================================================

cat("\n\n📐 PASO 4: Normalizando e invirtiendo KAOPEN\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

# Estadísticas KAOPEN original
kaopen_stats <- kaopen_filtered %>%
  summarise(
    min = min(kaopen, na.rm = TRUE),
    max = max(kaopen, na.rm = TRUE),
    mean = mean(kaopen, na.rm = TRUE),
    median = median(kaopen, na.rm = TRUE)
  )

cat("KAOPEN original:\n")
print(kaopen_stats)

# Normalizar [0, 1]
kaopen_normalized <- kaopen_filtered %>%
  mutate(
    kaopen_norm = (kaopen - min(kaopen, na.rm = TRUE)) /
                  (max(kaopen, na.rm = TRUE) - min(kaopen, na.rm = TRUE)),
    # Invertir: mayor apertura = menor control = menor SMC
    # Por tanto: kaopen_inverted = 1 - kaopen_norm
    kaopen_inverted = 1 - kaopen_norm
  )

cat("\nKAOPEN normalizado e invertido:\n")
cat("  - kaopen_norm: [0, 1] donde 1 = máxima apertura\n")
cat("  - kaopen_inverted: [0, 1] donde 1 = mínima apertura (máximo control)\n\n")

# Verificar inversión
cat("Verificación (países con máxima/mínima apertura):\n")
top_open <- kaopen_normalized %>%
  filter(year == 2020) %>%
  arrange(desc(kaopen_norm)) %>%
  select(iso3, kaopen, kaopen_norm, kaopen_inverted) %>%
  head(5)

cat("\nMás abiertos (menor control de capitales):\n")
print(top_open)

top_closed <- kaopen_normalized %>%
  filter(year == 2020) %>%
  arrange(kaopen_norm) %>%
  select(iso3, kaopen, kaopen_norm, kaopen_inverted) %>%
  head(5)

cat("\nMás cerrados (mayor control de capitales):\n")
print(top_closed)

# ============================================================================
# PASO 5: GUARDAR DATOS
# ============================================================================

cat("\n\n💾 PASO 5: Guardando datos procesados\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

output_file <- "data/input/SMC/kaopen.csv"
write_csv(kaopen_normalized, output_file)

cat("✅ Datos guardados en:", output_file, "\n")
cat(sprintf("   Observaciones: %d\n", nrow(kaopen_normalized)))
cat(sprintf("   Países: %d\n", length(unique(kaopen_normalized$iso3))))
cat(sprintf("   Período: %d-%d\n", min(kaopen_normalized$year), max(kaopen_normalized$year)))

# Cobertura por país
coverage <- kaopen_normalized %>%
  group_by(iso3) %>%
  summarise(n_years = n()) %>%
  arrange(n_years)

cat(sprintf("\n   Cobertura promedio: %.1f años por país\n", mean(coverage$n_years)))
cat(sprintf("   Rango: %d-%d años\n", min(coverage$n_years), max(coverage$n_years)))

cat("\n════════════════════════════════════════════════════════════════════\n")
cat("  COMPLETADO: kaopen_inverted\n")
cat("════════════════════════════════════════════════════════════════════\n")
