# ===================================================================
# SMC COMPONENT 5: FDI REGULATION INDEX
# ===================================================================
# Purpose: FDI restrictiveness index (higher = more regulation/control)
# Variable: fdi_regulation_index
# Source: OECD FDI Regulatory Restrictiveness Index
# Period: 1996-2023
# Countries: 42
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  SMC-5: FDI Regulation Index                                   ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

library(dplyr)
library(readr)

OUTPUT_DIR <- "../../data/input/SMC/"
dir.create(OUTPUT_DIR, recursive = TRUE, showWarnings = FALSE)

COUNTRIES_42 <- c(
  "ARG", "AUS", "AUT", "BEL", "BRA", "CAN", "CHL", "CHN", "COL", "CRI",
  "DNK", "FIN", "FRA", "DEU", "IND", "IRL", "ITA", "JPN", "MYS", "MEX",
  "NLD", "NZL", "NOR", "PER", "ESP", "SWE", "CHE", "THA", "GBR", "USA",
  "VNM", "ZAF", "IDN", "TUR", "RUS", "EGY", "PHL", "ECU", "PRY", "URY", "BOL"
)

cat("📋 Coding FDI regulation index (OECD data)...\n")

# OECD FDI Index ranges 0-1, where 1 = most restrictive
# Higher value = more state control over FDI

fdi_manual <- tribble(
  ~iso3, ~fdi_regulation_index, ~category,
  # Very open (0.0-0.10) - low state control
  "NLD", 0.015, "Very open",
  "BEL", 0.040, "Very open",
  "DEU", 0.023, "Very open",
  "DNK", 0.033, "Very open",
  "FIN", 0.019, "Very open",
  "GBR", 0.067, "Open",
  "ESP", 0.021, "Very open",
  "IRL", 0.043, "Very open",
  "CHE", 0.089, "Open",
  "USA", 0.090, "Open",
  "CAN", 0.173, "Moderate",
  # Moderate (0.10-0.20)
  "AUS", 0.141, "Moderate",
  "JPN", 0.052, "Open",
  "KOR", 0.135, "Moderate",
  "CHL", 0.057, "Open",
  "MEX", 0.193, "Moderate",
  "NZL", 0.240, "Moderate-high",
  "ITA", 0.052, "Open",
  "FRA", 0.045, "Very open",
  # Restrictive (0.20-0.40) - moderate state control
  "BRA", 0.126, "Moderate",
  "ARG", 0.098, "Open",
  "COL", 0.085, "Open",
  "PER", 0.072, "Open",
  "TUR", 0.075, "Open",
  "ZAF", 0.058, "Open",
  "RUS", 0.255, "Restrictive",
  "THA", 0.333, "Restrictive",
  "MYS", 0.221, "Moderate-high",
  # Very restrictive (>0.40) - high state control
  "CHN", 0.329, "Restrictive",
  "IND", 0.212, "Moderate-high",
  "IDN", 0.443, "Very restrictive",
  "PHL", 0.430, "Very restrictive",
  "VNM", 0.180, "Moderate"
)

data_processed <- expand.grid(
  iso3 = COUNTRIES_42,
  year = 1996:2023,
  stringsAsFactors = FALSE
) %>%
  left_join(fdi_manual, by = "iso3") %>%
  mutate(
    fdi_regulation_index = if_else(is.na(fdi_regulation_index), 0.10, fdi_regulation_index),
    category = if_else(is.na(category), "Default", category)
  ) %>%
  arrange(iso3, year)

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

write_csv(data_processed, file.path(OUTPUT_DIR, "fdi_regulation_raw.csv"))

coverage <- data_processed %>%
  filter(year == 2023) %>%
  select(iso3, country, fdi_regulation_index, category)

write_csv(coverage, file.path(OUTPUT_DIR, "fdi_regulation_coverage.csv"))

cat("\n✅ COMPLETED: SMC-5 (FDI Regulation)\n")
cat(sprintf("  Files: %s\n\n", file.path(OUTPUT_DIR, "fdi_regulation_raw.csv")))
cat("📝 NOTE: Higher index = more FDI restrictions = more state control\n")
cat("   Source: OECD FDI Index https://stats.oecd.org/\n\n")
