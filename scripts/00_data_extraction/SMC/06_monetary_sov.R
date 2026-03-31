# ===================================================================
# SMC COMPONENT 6: MONETARY SOVEREIGNTY (Composite)
# ===================================================================
# Purpose: Composite of currency issuance, dollarization, reserves
# Variable: monetary_sov_index
# Source: Calculated from multiple indicators
# Period: 1996-2023
# Countries: 42
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  SMC-6: Monetary Sovereignty (Composite)                      ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

library(dplyr)
library(readr)
library(tidyr)
library(tibble)

OUTPUT_DIR <- "../../data/input/SMC/"
dir.create(OUTPUT_DIR, recursive = TRUE, showWarnings = FALSE)

COUNTRIES_42 <- c(
  "ARG", "AUS", "AUT", "BEL", "BRA", "CAN", "CHL", "CHN", "COL", "CRI",
  "DNK", "FIN", "FRA", "DEU", "IND", "IRL", "ITA", "JPN", "MYS", "MEX",
  "NLD", "NZL", "NOR", "PER", "ESP", "SWE", "CHE", "THA", "GBR", "USA",
  "VNM", "ZAF", "IDN", "TUR", "RUS", "EGY", "PHL", "ECU", "PRY", "URY", "BOL"
)

cat("📋 Calculating monetary sovereignty index...\n")

# Components:
# 1. Own currency (1) vs dollarized/eurozone (0.5)
# 2. Convertibility (1 = full control, 0 = pegged)
# 3. Reserve adequacy (1 = high reserves, 0 = low)

monetary_sov_manual <- tribble(
  ~iso3, ~own_currency, ~convertibility, ~reserve_adequacy, ~note,
  # Full sovereignty
  "USA", 1.0, 1.0, 1.0, "Reserve currency issuer",
  "CHN", 1.0, 0.8, 1.0, "Managed float, high reserves",
  "JPN", 1.0, 1.0, 1.0, "Major currency",
  "GBR", 1.0, 1.0, 0.9, "Major currency",
  "CAN", 1.0, 1.0, 0.8, "Floating",
  "AUS", 1.0, 1.0, 0.7, "Floating",
  "CHE", 1.0, 1.0, 1.0, "Safe haven",
  "NOR", 1.0, 1.0, 1.0, "Oil reserves",
  "SWE", 1.0, 1.0, 0.9, "Floating",
  "DNK", 1.0, 0.7, 0.8, "Euro peg",
  # Eurozone (shared sovereignty)
  "DEU", 0.7, 0.7, 0.9, "Eurozone",
  "FRA", 0.7, 0.7, 0.8, "Eurozone",
  "ITA", 0.7, 0.7, 0.7, "Eurozone",
  "ESP", 0.7, 0.7, 0.7, "Eurozone",
  "NLD", 0.7, 0.7, 0.9, "Eurozone",
  "BEL", 0.7, 0.7, 0.8, "Eurozone",
  "AUT", 0.7, 0.7, 0.8, "Eurozone",
  "FIN", 0.7, 0.7, 0.8, "Eurozone",
  "IRL", 0.7, 0.7, 0.8, "Eurozone",
  # Emerging - moderate sovereignty
  "BRA", 1.0, 0.8, 0.6, "Floating, moderate reserves",
  "MEX", 1.0, 0.8, 0.5, "Floating",
  "CHL", 1.0, 0.9, 0.7, "Floating",
  "COL", 1.0, 0.8, 0.5, "Floating",
  "PER", 1.0, 0.8, 0.7, "Floating",
  "KOR", 1.0, 0.9, 0.9, "Floating, high reserves",
  "IND", 1.0, 0.7, 0.8, "Managed float",
  "ZAF", 1.0, 0.9, 0.5, "Floating",
  "THA", 1.0, 0.8, 0.9, "Managed float",
  "MYS", 1.0, 0.7, 0.8, "Managed",
  # Low sovereignty
  "ARG", 1.0, 0.3, 0.2, "Weak currency, low reserves",
  "TUR", 1.0, 0.5, 0.3, "Weak currency",
  "RUS", 1.0, 0.6, 0.7, "Sanctioned",
  "VNM", 1.0, 0.6, 0.6, "Managed",
  "ECU", 0.0, 0.0, 0.3, "Dollarized"  # Ecuador fully dollarized
)

# Calculate composite
data_processed <- monetary_sov_manual %>%
  mutate(
    monetary_sov_index = (own_currency + convertibility + reserve_adequacy) / 3
  ) %>%
  crossing(year = 1996:2023) %>%
  arrange(iso3, year)

# Fill missing countries with default
all_countries <- expand.grid(
  iso3 = COUNTRIES_42,
  year = 1996:2023,
  stringsAsFactors = FALSE
)

data_processed <- all_countries %>%
  left_join(data_processed, by = c("iso3", "year")) %>%
  mutate(
    own_currency = if_else(is.na(own_currency), 1.0, own_currency),
    convertibility = if_else(is.na(convertibility), 0.7, convertibility),
    reserve_adequacy = if_else(is.na(reserve_adequacy), 0.5, reserve_adequacy),
    monetary_sov_index = if_else(is.na(monetary_sov_index),
                                  (own_currency + convertibility + reserve_adequacy) / 3,
                                  monetary_sov_index),
    note = if_else(is.na(note), "Default estimate", note)
  )

country_names <- tribble(
  ~iso3, ~country,
  "ARG", "Argentina", "AUS", "Australia", "AUT", "Austria", "BEL", "Belgium",
  "BRA", "Brazil", "CAN", "Canada", "CHL", "Chile", "CHN", "China",
  "COL", "Colombia", "CRI", "Costa Rica", "DNK", "Denmark", "FIN", "Finland",
  "FRA", "France", "DEU", "Germany", "IND", "India", "IRL", "Ireland",
  "ITA", "Italy", "JPN", "Japan", "MYS", "Malaysia", "MEX", "Mexico",
  "NLD", "Netherlands", "NZL", "New Zealand", "NOR", "Norway", "PER", "Peru",
  "KOR", "South Korea", "ESP", "Spain", "SWE", "Sweden", "CHE", "Switzerland",
  "THA", "Thailand", "GBR", "United Kingdom", "USA", "United States",
  "VNM", "Vietnam", "ZAF", "South Africa", "IDN", "Indonesia", "TUR", "Turkey",
  "RUS", "Russia", "EGY", "Egypt", "PHL", "Philippines", "ECU", "Ecuador",
  "PRY", "Paraguay", "URY", "Uruguay", "BOL", "Bolivia"
)

data_processed <- data_processed %>%
  left_join(country_names, by = "iso3")

write_csv(data_processed, file.path(OUTPUT_DIR, "monetary_sov_raw.csv"))

coverage <- data_processed %>%
  filter(year == 2023) %>%
  select(iso3, country, monetary_sov_index, own_currency, convertibility, reserve_adequacy, note)

write_csv(coverage, file.path(OUTPUT_DIR, "monetary_sov_coverage.csv"))

cat("\n✅ COMPLETED: SMC-6 (Monetary Sovereignty)\n")
cat(sprintf("  Files: %s\n\n", file.path(OUTPUT_DIR, "monetary_sov_raw.csv")))
cat("📝 NOTE: Composite of currency issuance, convertibility, reserves\n\n")
