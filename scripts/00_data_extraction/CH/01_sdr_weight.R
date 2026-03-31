################################################################################
# SDR WEIGHT - Currency Hierarchy Component
################################################################################
# Variable: sdr_weight
# Definición: Peso de la moneda nacional en la canasta de Derechos Especiales
#             de Giro (SDR) del FMI
# Fuente: IMF SDR Basket Reviews
# URL: https://www.imf.org/en/About/Factsheets/Sheets/2023/special-drawing-rights-sdr
# Cobertura temporal: 1996-2023
# Metodología: Manual coding basado en revisiones históricas del SDR basket
################################################################################

library(dplyr)
library(tidyr)
library(readr)

# Países en el análisis (42 países)
COUNTRIES_42 <- c('ARG', 'AUS', 'AUT', 'BEL', 'BOL', 'BRA', 'CAN', 'CHL',
                  'CHN', 'COL', 'CRI', 'CHE', 'DEU', 'DNK', 'ECU', 'EGY',
                  'ESP', 'FIN', 'FRA', 'GBR', 'IDN', 'IND', 'IRL', 'ITA',
                  'JPN', 'KOR', 'MEX', 'MYS', 'NLD', 'NOR', 'NZL', 'PER',
                  'PHL', 'PRY', 'RUS', 'SWE', 'THA', 'TUR', 'URY', 'USA',
                  'VNM', 'ZAF')

# Nombres de países para referencia
COUNTRY_NAMES <- c(
  'ARG' = 'Argentina', 'AUS' = 'Australia', 'AUT' = 'Austria',
  'BEL' = 'Belgium', 'BOL' = 'Bolivia', 'BRA' = 'Brazil',
  'CAN' = 'Canada', 'CHL' = 'Chile', 'CHN' = 'China',
  'COL' = 'Colombia', 'CRI' = 'Costa Rica', 'CHE' = 'Switzerland',
  'DEU' = 'Germany', 'DNK' = 'Denmark', 'ECU' = 'Ecuador',
  'EGY' = 'Egypt, Arab Rep.', 'ESP' = 'Spain', 'FIN' = 'Finland',
  'FRA' = 'France', 'GBR' = 'United Kingdom', 'IDN' = 'Indonesia',
  'IND' = 'India', 'IRL' = 'Ireland', 'ITA' = 'Italy',
  'JPN' = 'Japan', 'KOR' = 'Korea, Rep.', 'MEX' = 'Mexico',
  'MYS' = 'Malaysia', 'NLD' = 'Netherlands', 'NOR' = 'Norway',
  'NZL' = 'New Zealand', 'PER' = 'Peru', 'PHL' = 'Philippines',
  'PRY' = 'Paraguay', 'RUS' = 'Russia', 'SWE' = 'Sweden',
  'THA' = 'Thailand', 'TUR' = 'Turkiye', 'URY' = 'Uruguay',
  'USA' = 'United States', 'VNM' = 'Viet Nam', 'ZAF' = 'South Africa'
)

# Países de la zona euro en nuestro dataset
EUROZONE <- c('AUT', 'BEL', 'DEU', 'ESP', 'FIN', 'FRA', 'IRL', 'ITA', 'NLD')

cat("═══════════════════════════════════════════════════════════════════\n")
cat("  CONSTRUCCIÓN: SDR Weight (Peso en canasta SDR del FMI)\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

# ============================================================================
# PESOS HISTÓRICOS DEL SDR BASKET
# ============================================================================
# Fuente: IMF SDR Basket Reviews (1996-2023)
# ============================================================================

# Período 1996-1998 (Pre-Euro, 5 monedas)
sdr_1996_1998 <- list(
  'USA' = 39.0,    # USD
  'DEU' = 21.0,    # DEM (Deutsche Mark)
  'FRA' = 11.0,    # FRF (French Franc)
  'JPN' = 18.0,    # JPY
  'GBR' = 11.0     # GBP
)

# Período 1999-2000 (Transición Euro, 4 monedas)
sdr_1999_2000 <- list(
  'USA' = 39.0,    # USD
  'EUR' = 32.0,    # EUR (reemplaza DEM + FRF)
  'JPN' = 18.0,    # JPY
  'GBR' = 11.0     # GBP
)

# Período 2001-2005 (Post-Euro)
sdr_2001_2005 <- list(
  'USA' = 45.0,    # USD
  'EUR' = 29.0,    # EUR (zona euro)
  'JPN' = 15.0,    # JPY
  'GBR' = 11.0     # GBP
)

# Período 2006-2010
sdr_2006_2010 <- list(
  'USA' = 44.0,    # USD
  'EUR' = 34.0,    # EUR
  'JPN' = 11.0,    # JPY
  'GBR' = 11.0     # GBP
)

# Período 2011-2015
sdr_2011_2015 <- list(
  'USA' = 41.9,    # USD
  'EUR' = 37.4,    # EUR
  'JPN' = 9.4,     # JPY
  'GBR' = 11.3     # GBP
)

# Período 2016-2021 (CNY added Oct 2016)
sdr_2016_2021 <- list(
  'USA' = 41.73,   # USD
  'EUR' = 30.93,   # EUR
  'CHN' = 10.92,   # CNY (agregado Oct 2016)
  'JPN' = 8.33,    # JPY
  'GBR' = 8.09     # GBP
)

# Período 2022-2027 (Current)
sdr_2022_2027 <- list(
  'USA' = 43.38,   # USD
  'EUR' = 29.31,   # EUR
  'CHN' = 12.28,   # CNY
  'JPN' = 7.59,    # JPY
  'GBR' = 7.44     # GBP
)

# ============================================================================
# CREAR BASE DE DATOS SDR_WEIGHT
# ============================================================================

# Crear estructura de panel (42 países × 28 años)
sdr_data <- expand.grid(
  iso3 = COUNTRIES_42,
  year = 1996:2023,
  stringsAsFactors = FALSE
) %>%
  arrange(iso3, year) %>%
  mutate(country = COUNTRY_NAMES[iso3])

# Función para asignar peso SDR según país y año
assign_sdr_weight <- function(iso3, year) {
  # Determinar período
  if (year >= 2022) {
    weights <- sdr_2022_2027
  } else if (year >= 2016) {
    weights <- sdr_2016_2021
  } else if (year >= 2011) {
    weights <- sdr_2011_2015
  } else if (year >= 2006) {
    weights <- sdr_2006_2010
  } else if (year >= 2001) {
    weights <- sdr_2001_2005
  } else if (year >= 1999) {
    # 1999-2000: Post-Euro
    weights <- sdr_1999_2000
  } else if (year >= 1996) {
    # 1996-1998: Pre-Euro (con DEM y FRF)
    weights <- sdr_1996_1998
  } else {
    # Antes de 1996: No codificar
    return(NA_real_)
  }

  # Asignar peso según país
  if (iso3 == 'USA') {
    return(weights[['USA']])
  } else if (iso3 == 'GBR') {
    return(weights[['GBR']])
  } else if (iso3 == 'JPN') {
    return(weights[['JPN']])
  } else if (iso3 == 'CHN') {
    # China solo desde 2016
    if (year >= 2016) {
      return(weights[['CHN']])
    } else {
      return(0)  # No en SDR basket antes de 2016
    }
  } else if (iso3 == 'DEU' && year >= 1996 && year <= 1998) {
    # Alemania con Deutsche Mark (1996-1998)
    return(weights[['DEU']])
  } else if (iso3 == 'FRA' && year >= 1996 && year <= 1998) {
    # Francia con Franco Francés (1996-1998)
    return(weights[['FRA']])
  } else if (iso3 %in% EUROZONE && year >= 1999) {
    # Países zona euro comparten peso del EUR (desde 1999)
    return(weights[['EUR']])
  } else {
    # Países sin moneda en SDR basket
    return(0)
  }
}

# Aplicar función a todos los pares país-año
sdr_data <- sdr_data %>%
  rowwise() %>%
  mutate(sdr_weight_pct = assign_sdr_weight(iso3, year)) %>%
  ungroup()

# Normalizar [0, 1] - máximo es USD ~45%
sdr_data <- sdr_data %>%
  mutate(sdr_weight_norm = sdr_weight_pct / 45.0)

# ============================================================================
# VALIDACIÓN Y ESTADÍSTICAS
# ============================================================================

cat("\n📊 ESTADÍSTICAS SDR_WEIGHT\n")
cat("════════════════════════════════════════════════════════════════\n\n")

# Países con peso en SDR (2023)
sdr_2023 <- sdr_data %>%
  filter(year == 2023, sdr_weight_pct > 0) %>%
  arrange(desc(sdr_weight_pct)) %>%
  select(iso3, country, sdr_weight_pct, sdr_weight_norm)

cat("Países con moneda en SDR basket (2023):\n")
print(sdr_2023, n = 20)

# Cobertura temporal
coverage <- sdr_data %>%
  group_by(year) %>%
  summarise(
    n_countries_in_sdr = sum(sdr_weight_pct > 0, na.rm = TRUE),
    total_weight = sum(sdr_weight_pct, na.rm = TRUE)
  )

cat("\n\nCobertura temporal:\n")
print(coverage, n = 28)

# Missing data
missing_pct <- sum(is.na(sdr_data$sdr_weight_pct)) / nrow(sdr_data) * 100
cat(sprintf("\n\n⚠️  Missing data: %.1f%% (años 1996-2000 pre-Euro)\n", missing_pct))

# ============================================================================
# GUARDAR DATOS
# ============================================================================

output_file <- "data/input/CH/sdr_weight.csv"
write_csv(sdr_data, output_file)

cat("\n\n✅ Datos guardados en:", output_file, "\n")
cat("   Observaciones:", nrow(sdr_data), "\n")
cat("   Países con peso SDR (2023):", nrow(sdr_2023), "\n")
cat("   Rango normalizado: [0, 1]\n")

cat("\n════════════════════════════════════════════════════════════════\n")
cat("  COMPLETADO: sdr_weight\n")
cat("════════════════════════════════════════════════════════════════\n")
