# ===================================================================
# CH COMPONENT 3: SDR BASKET WEIGHT
# ===================================================================
# Purpose: Code weight in IMF's Special Drawing Rights basket
# Variable: sdr_weight
# Source: IMF SDR Factsheet (manual coding)
# Period: 1996-2023
# Countries: 42
# Note: Only 5 currencies in SDR basket (USD, EUR, CNY, JPY, GBP)
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  CH-3: SDR Basket Weight                                       ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

library(dplyr)
library(readr)
library(tidyr)

OUTPUT_DIR <- "../../data/input/CH/"
dir.create(OUTPUT_DIR, recursive = TRUE, showWarnings = FALSE)

COUNTRIES_42 <- c(
  "ARG", "AUS", "AUT", "BEL", "BRA", "CAN", "CHL", "CHN", "COL", "CRI",
  "DNK", "FIN", "FRA", "DEU", "IND", "IRL", "ITA", "JPN", "MYS", "MEX",
  "NLD", "NZL", "NOR", "PER", "KOR", "ESP", "SWE", "CHE", "THA", "GBR", "USA",
  "VNM", "ZAF", "IDN", "TUR", "RUS", "EGY", "PHL", "ECU", "PRY", "URY", "BOL"
)

cat("📋 Coding SDR basket weights (as of 2023)...\n\n")

# SDR basket composition (2023 revision):
# USD: 43.38%
# EUR: 29.31%
# CNY: 12.28%
# JPY: 7.59%
# GBP: 7.44%
# Total: 100%

sdr_weights_2023 <- tribble(
  ~iso3, ~sdr_weight, ~currency, ~note,
  "USA", 0.4338, "USD", "Dollar weight",
  "CHN", 0.1228, "CNY", "Renminbi weight",
  "JPN", 0.0759, "JPY", "Yen weight",
  "GBR", 0.0744, "GBP", "Pound weight",
  # EUR distributed among Eurozone (19 countries, equal share)
  "AUT", 0.2931 / 19, "EUR", "Euro weight / 19",
  "BEL", 0.2931 / 19, "EUR", "Euro weight / 19",
  "DEU", 0.2931 / 19, "EUR", "Euro weight / 19",
  "ESP", 0.2931 / 19, "EUR", "Euro weight / 19",
  "FIN", 0.2931 / 19, "EUR", "Euro weight / 19",
  "FRA", 0.2931 / 19, "EUR", "Euro weight / 19",
  "IRL", 0.2931 / 19, "EUR", "Euro weight / 19",
  "ITA", 0.2931 / 19, "EUR", "Euro weight / 19",
  "NLD", 0.2931 / 19, "EUR", "Euro weight / 19"
  # Other Eurozone countries if needed
)

# Expand to all years
data_processed <- expand.grid(
  iso3 = COUNTRIES_42,
  year = 1996:2023,
  stringsAsFactors = FALSE
) %>%
  left_join(sdr_weights_2023 %>% select(iso3, sdr_weight, currency, note),
            by = "iso3") %>%
  mutate(
    sdr_weight = if_else(is.na(sdr_weight), 0.0, sdr_weight),
    currency = if_else(is.na(currency), "Not in SDR", currency),
    note = if_else(is.na(note), "No SDR weight", note)
  ) %>%
  arrange(iso3, year)

# Add country names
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

# Summary
summary_sdr <- data_processed %>%
  filter(year == 2023) %>%
  group_by(sdr_weight > 0) %>%
  summarise(
    n_countries = n_distinct(iso3),
    total_weight = sum(sdr_weight),
    .groups = "drop"
  )

cat("📊 SDR Coverage:\n")
cat(sprintf("  Countries in SDR basket: %d (weight sum = %.4f)\n",
    sum(data_processed$year == 2023 & data_processed$sdr_weight > 0),
    sum(data_processed$sdr_weight[data_processed$year == 2023])))
cat(sprintf("  Countries NOT in SDR: %d\n",
    sum(data_processed$year == 2023 & data_processed$sdr_weight == 0)))

# Save
write_csv(data_processed, file.path(OUTPUT_DIR, "sdr_weight_raw.csv"))

coverage <- data_processed %>%
  group_by(iso3, country) %>%
  summarise(sdr_weight = first(sdr_weight), currency = first(currency), .groups = "drop")

write_csv(coverage, file.path(OUTPUT_DIR, "sdr_weight_coverage.csv"))

cat("\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat("✅ EXTRACTION COMPLETED: CH-3 (SDR Basket Weight)\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat(sprintf("  Files saved:\n"))
cat(sprintf("    → %s\n", file.path(OUTPUT_DIR, "sdr_weight_raw.csv")))
cat(sprintf("    → %s\n", file.path(OUTPUT_DIR, "sdr_weight_coverage.csv")))
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n")
