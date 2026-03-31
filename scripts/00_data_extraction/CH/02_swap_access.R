################################################################################
# SWAP ACCESS - Currency Hierarchy Component
################################################################################
# Variable: swap_access
# Definición: Acceso a líneas de swap (intercambio de divisas) con bancos
#             centrales principales (Fed, ECB, PBOC)
# Fuente: Federal Reserve, ECB, PBOC official announcements
# URL: https://www.federalreserve.gov/monetarypolicy/bst_liquidityswaps.htm
# Cobertura temporal: 1996-2023
# Metodología: Manual coding basado en acuerdos documentados
################################################################################

library(dplyr)
library(tidyr)
library(readr)

# Países en el análisis (42 países)
COUNTRIES_42 <- c('ARG', 'AUS', 'AUT', 'BEL', 'BOL', 'BRA', 'CAN', 'CHL',
                  'CHN', 'COL', 'CRI', 'CHE', 'DEU', 'DNK', 'ECU', 'EGY',
                  'ESP', 'FIN', 'FRA', 'GBR', 'IDN', 'IND', 'IRL', 'ITA',
                  'JPN', 'KOR', 'MEX', 'MYS', 'NLD', 'NOR', 'PER',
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
cat("  CONSTRUCCIÓN: Swap Access (Acceso a líneas de swap)\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

# ============================================================================
# SWAP LINES - CLASIFICACIÓN
# ============================================================================
# Fuente: Federal Reserve, ECB, PBOC (varios años)
# ============================================================================

# Federal Reserve Standing Swap Lines (Permanent, desde 2013)
# Fuente: https://www.federalreserve.gov/monetarypolicy/bst_liquidityswaps.htm
FED_STANDING <- c(
  'USA',  # USD (obviamente)
  'CAN',  # Bank of Canada
  'GBR',  # Bank of England
  'JPN',  # Bank of Japan
  'CHE',  # Swiss National Bank
  EUROZONE  # European Central Bank (zona euro)
)

# PBOC Bilateral Swap Lines (2009-presente, selección de países en nuestro dataset)
# Fuente: PBOC announcements (varios años)
PBOC_SWAP <- c(
  'CHN',  # China (obviamente)
  'ARG',  # 2009, renovado 2014, 2018
  'AUS',  # 2012, renovado
  'BRA',  # 2013, renovado
  'CHL',  # 2015
  'KOR',  # 2009, renovado
  'MYS',  # 2009, renovado
  'RUS',  # 2014
  'THA',  # 2011, renovado
  'TUR',  # 2012, renovado
  'ZAF',  # 2015
  'GBR',  # 2013 (también tiene Fed)
  'CHE'   # 2014 (también tiene Fed)
)

# ============================================================================
# CREAR BASE DE DATOS SWAP_ACCESS
# ============================================================================

# Crear estructura de panel (42 países × 28 años)
swap_data <- expand.grid(
  iso3 = COUNTRIES_42,
  year = 1996:2023,
  stringsAsFactors = FALSE
) %>%
  arrange(iso3, year) %>%
  mutate(country = COUNTRY_NAMES[iso3])

# Función para asignar swap access según país y año
assign_swap_access <- function(iso3, year) {
  # Fed standing swap lines (desde 2013)
  if (iso3 %in% FED_STANDING && year >= 2013) {
    return(1.0)  # Máximo privilegio (acceso permanente a USD swaps)
  }

  # Fed standing swap lines pre-2013 (temporal durante crisis 2008-2010)
  # Durante crisis financiera global, Fed abrió líneas temporales
  if (iso3 %in% c('CAN', 'GBR', 'JPN', 'CHE', EUROZONE) && year >= 2008 && year <= 2012) {
    return(0.8)  # Alto privilegio temporal
  }

  # PBOC swap lines (desde 2009, gradual expansion)
  if (iso3 %in% PBOC_SWAP) {
    # Diferentes años de inicio según país
    if (iso3 == 'ARG' && year >= 2009) return(0.5)
    if (iso3 == 'AUS' && year >= 2012) return(0.5)
    if (iso3 == 'BRA' && year >= 2013) return(0.5)
    if (iso3 == 'CHL' && year >= 2015) return(0.5)
    if (iso3 == 'KOR' && year >= 2009) return(0.5)
    if (iso3 == 'MYS' && year >= 2009) return(0.5)
    if (iso3 == 'RUS' && year >= 2014) return(0.5)
    if (iso3 == 'THA' && year >= 2011) return(0.5)
    if (iso3 == 'TUR' && year >= 2012) return(0.5)
    if (iso3 == 'ZAF' && year >= 2015) return(0.5)
    # China tiene acceso a CNY swaps con otros países (no aplicable como receptor)
    if (iso3 == 'CHN') return(0.5)
  }

  # Sin acceso documentado a swap lines
  return(0.0)
}

# Aplicar función a todos los pares país-año
swap_data <- swap_data %>%
  rowwise() %>%
  mutate(swap_access = assign_swap_access(iso3, year)) %>%
  ungroup()

# Categoría descriptiva
swap_data <- swap_data %>%
  mutate(
    swap_category = case_when(
      swap_access == 1.0 ~ 'Fed Standing (Permanent)',
      swap_access == 0.8 ~ 'Fed Temporary (Crisis)',
      swap_access == 0.5 ~ 'PBOC Bilateral',
      swap_access == 0.0 ~ 'No Access',
      TRUE ~ 'Unknown'
    )
  )

# ============================================================================
# VALIDACIÓN Y ESTADÍSTICAS
# ============================================================================

cat("\n📊 ESTADÍSTICAS SWAP_ACCESS\n")
cat("════════════════════════════════════════════════════════════════\n\n")

# Países con acceso a swap lines (2023)
swap_2023 <- swap_data %>%
  filter(year == 2023, swap_access > 0) %>%
  arrange(desc(swap_access), country) %>%
  select(iso3, country, swap_access, swap_category)

cat("Países con acceso a swap lines (2023):\n")
print(swap_2023, n = 30)

# Distribución por categoría (2023)
swap_distribution <- swap_data %>%
  filter(year == 2023) %>%
  count(swap_category, name = 'n_countries') %>%
  arrange(desc(swap_category))

cat("\n\nDistribución por categoría (2023):\n")
print(swap_distribution)

# Evolución temporal
swap_evolution <- swap_data %>%
  group_by(year) %>%
  summarise(
    n_with_access = sum(swap_access > 0),
    n_fed_standing = sum(swap_access == 1.0),
    n_pboc = sum(swap_access == 0.5),
    mean_access = mean(swap_access)
  )

cat("\n\nEvolución temporal (últimos 10 años):\n")
print(filter(swap_evolution, year >= 2014), n = 10)

# ============================================================================
# GUARDAR DATOS
# ============================================================================

output_file <- "data/input/CH/swap_access.csv"
write_csv(swap_data, output_file)

cat("\n\n✅ Datos guardados en:", output_file, "\n")
cat("   Observaciones:", nrow(swap_data), "\n")
cat("   Países con acceso (2023):", nrow(swap_2023), "\n")
cat("   Rango: [0, 1]\n")

cat("\n════════════════════════════════════════════════════════════════\n")
cat("  COMPLETADO: swap_access\n")
cat("════════════════════════════════════════════════════════════════\n")
