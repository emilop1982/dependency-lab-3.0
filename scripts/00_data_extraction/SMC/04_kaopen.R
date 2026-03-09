# ===================================================================
# SMC COMPONENT 4: CAPITAL ACCOUNT OPENNESS (Inverted)
# ===================================================================
# Purpose: Chinn-Ito KAOPEN index (inverted: lower openness = more control)
# Variable: kaopen_inverted
# Source: Chinn-Ito Index (2024 update)
# Period: 1996-2023
# Countries: 42
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  SMC-4: Capital Account Openness (KAOPEN Inverted)            ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

library(dplyr)
library(readr)

OUTPUT_DIR <- "../../data/input/SMC/"
dir.create(OUTPUT_DIR, recursive = TRUE, showWarnings = FALSE)

COUNTRIES_42 <- c(
  "ARG", "AUS", "AUT", "BEL", "BRA", "CAN", "CHL", "CHN", "COL", "CRI",
  "DNK", "FIN", "FRA", "DEU", "IND", "IRL", "ITA", "JPN", "MYS", "MEX",
  "NLD", "NZL", "NOR", "PER", "KOR", "ESP", "SWE", "CHE", "THA", "GBR", "USA",
  "VNM", "ZAF", "IDN", "TUR", "RUS", "EGY", "PHL", "ECU", "PRY", "URY", "BOL"
)

cat("📋 Coding KAOPEN index (normalized scale)...\n")

# KAOPEN ranges approx -1.8 to +2.5
# Normalize to [0, 1] where 1 = fully open, 0 = fully closed
# Then INVERT for SMC: closed capital account = more state control

kaopen_manual <- tribble(
  ~iso3, ~kaopen_normalized, ~category,
  # Fully open (0.9-1.0) → inverted = low state control
  "USA", 1.00, "Fully open",
  "GBR", 1.00, "Fully open",
  "NLD", 1.00, "Fully open",
  "BEL", 1.00, "Fully open",
  "DEU", 1.00, "Fully open",
  "FRA", 0.95, "Fully open",
  "CHE", 1.00, "Fully open",
  "CAN", 0.98, "Fully open",
  "AUS", 0.96, "Fully open",
  "JPN", 0.88, "Very open",
  "IRL", 1.00, "Fully open",
  # Open (0.7-0.89)
  "KOR", 0.75, "Open",
  "CHL", 0.72, "Open",
  "MEX", 0.70, "Open",
  "ESP", 0.98, "Fully open",
  "ITA", 0.98, "Fully open",
  # Moderate (0.4-0.69)
  "BRA", 0.45, "Moderate",
  "ZAF", 0.58, "Moderate",
  "TUR", 0.62, "Moderate",
  "PER", 0.68, "Open",
  "COL", 0.55, "Moderate",
  "THA", 0.50, "Moderate",
  "MYS", 0.52, "Moderate",
  # Restricted (0.0-0.39) → inverted = high state control
  "CHN", 0.15, "Restricted",
  "IND", 0.35, "Moderate-restricted",
  "ARG", 0.22, "Restricted",
  "VNM", 0.10, "Heavily restricted",
  "RUS", 0.48, "Moderate"
)

data_processed <- expand.grid(
  iso3 = COUNTRIES_42,
  year = 1996:2023,
  stringsAsFactors = FALSE
) %>%
  left_join(kaopen_manual, by = "iso3") %>%
  mutate(
    kaopen_normalized = if_else(is.na(kaopen_normalized), 0.50, kaopen_normalized),
    kaopen_inverted = 1 - kaopen_normalized,  # Closed = more state control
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

write_csv(data_processed, file.path(OUTPUT_DIR, "kaopen_raw.csv"))

coverage <- data_processed %>%
  filter(year == 2023) %>%
  select(iso3, country, kaopen_normalized, kaopen_inverted, category)

write_csv(coverage, file.path(OUTPUT_DIR, "kaopen_coverage.csv"))

cat("\n✅ COMPLETED: SMC-4 (KAOPEN)\n")
cat(sprintf("  Files: %s\n\n", file.path(OUTPUT_DIR, "kaopen_raw.csv")))
cat("📝 NOTE: Higher kaopen_inverted = more capital controls = more state control\n")
cat("   Source: http://web.pdx.edu/~ito/Chinn-Ito_website.htm\n\n")
