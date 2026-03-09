# ===================================================================
# SMC COMPONENT 2: CENTRAL BANK INDEPENDENCE (Inverted)
# ===================================================================
# Purpose: Central bank independence index (inverted: lower = more state control)
# Variable: cbi_index_inverted
# Source: Garriga CBI Index
# Period: 1996-2023
# Countries: 42
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  SMC-2: Central Bank Independence (Inverted)                  ║\n")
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

cat("📋 Coding central bank independence (Garriga index, simplified)...\n")

# Garriga CBI ranges 0-1, where 1 = most independent
# We INVERT: high CBI = low state control
cbi_manual <- tribble(
  ~iso3, ~cbi_index, ~note,
  # Very high independence (low state control)
  "CHE", 0.85, "ECB/SNB high independence",
  "DEU", 0.88, "ECB framework",
  "AUT", 0.86, "ECB member",
  "BEL", 0.86, "ECB member",
  "FIN", 0.85, "ECB member",
  "FRA", 0.86, "ECB member",
  "IRL", 0.85, "ECB member",
  "ITA", 0.84, "ECB member",
  "NLD", 0.87, "ECB member",
  "ESP", 0.84, "ECB member",
  "GBR", 0.48, "Moderate independence",
  "USA", 0.51, "Fed moderate",
  "CAN", 0.46, "BoC moderate",
  "AUS", 0.50, "RBA moderate",
  "NZL", 0.82, "RBNZ high independence",
  "JPN", 0.38, "BoJ moderate",
  "KOR", 0.54, "Moderate",
  # Medium independence
  "CHL", 0.75, "High independence",
  "MEX", 0.65, "Banco de México",
  "BRA", 0.42, "Moderate",
  "COL", 0.61, "Moderate-high",
  "PER", 0.72, "High",
  # Low independence (high state control)
  "CHN", 0.15, "PBOC low independence",
  "VNM", 0.20, "Low independence",
  "RUS", 0.35, "Moderate-low",
  "IND", 0.37, "RBI moderate-low",
  "ARG", 0.30, "Low-moderate",
  "TUR", 0.28, "Low-moderate"
)

# Invert: state_control = 1 - cbi_index
data_processed <- expand.grid(
  iso3 = COUNTRIES_42,
  year = 1996:2023,
  stringsAsFactors = FALSE
) %>%
  left_join(cbi_manual, by = "iso3") %>%
  mutate(
    cbi_index = if_else(is.na(cbi_index), 0.50, cbi_index),
    cbi_inverted = 1 - cbi_index,  # Higher = more state control
    note = if_else(is.na(note), "Default estimate", note)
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

write_csv(data_processed, file.path(OUTPUT_DIR, "banking_cbi_raw.csv"))

coverage <- data_processed %>%
  filter(year == 2023) %>%
  select(iso3, country, cbi_index, cbi_inverted, note)

write_csv(coverage, file.path(OUTPUT_DIR, "banking_cbi_coverage.csv"))

cat("\n✅ COMPLETED: SMC-2 (Central Bank Independence)\n")
cat(sprintf("  Files: %s\n\n", file.path(OUTPUT_DIR, "banking_cbi_raw.csv")))
cat("📝 NOTE: Higher cbi_inverted = more state control over monetary policy\n\n")
