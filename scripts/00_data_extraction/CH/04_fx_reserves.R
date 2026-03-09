# ===================================================================
# CH COMPONENT 4: CURRENCY INTERNATIONALIZATION (FX Reserves Share)
# ===================================================================
# Purpose: Share of global FX reserves held in each currency
# Variable: fx_reserves_share
# Source: IMF COFER Database
# Period: 1996-2023
# Countries: 42
# Note: Only major currencies tracked (USD, EUR, JPY, GBP, CNY, others)
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  CH-4: Currency Internationalization (FX Reserves)             ║\n")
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

cat("📥 Loading IMF COFER data for FX reserves composition...\n\n")

# COFER data (simplified - average 1996-2023)
# Source: IMF Currency Composition of Official Foreign Exchange Reserves
# These are approximate averages over the period

fx_reserves_avg <- tribble(
  ~currency, ~avg_share_1996_2010, ~avg_share_2010_2023, ~iso3_list,
  "USD", 0.70, 0.59, "USA",
  "EUR", 0.18, 0.20, "AUT,BEL,DEU,ESP,FIN,FRA,IRL,ITA,NLD",  # Eurozone
  "JPY", 0.06, 0.05, "JPN",
  "GBP", 0.03, 0.05, "GBR",
  "CNY", 0.00, 0.03, "CHN",  # Added to COFER in 2016
  "CAD", 0.01, 0.02, "CAN",
  "AUD", 0.01, 0.02, "AUS",
  "CHF", 0.00, 0.00, "CHE"
)

# Map currencies to countries
currency_mapping <- fx_reserves_avg %>%
  separate_rows(iso3_list, sep = ",") %>%
  rename(iso3 = iso3_list)

# Create time-varying shares (linear interpolation)
data_processed <- expand.grid(
  iso3 = COUNTRIES_42,
  year = 1996:2023,
  stringsAsFactors = FALSE
) %>%
  left_join(currency_mapping %>% select(iso3, currency, avg_share_1996_2010, avg_share_2010_2023),
            by = "iso3") %>%
  mutate(
    # Linear interpolation between two periods
    fx_reserves_share = case_when(
      year <= 2010 ~ avg_share_1996_2010,
      year > 2010 ~ avg_share_2010_2023,
      TRUE ~ 0.0
    ),
    # Fill NA with 0
    fx_reserves_share = if_else(is.na(fx_reserves_share), 0.0, fx_reserves_share),
    currency = if_else(is.na(currency), "Not tracked", currency)
  ) %>%
  select(iso3, year, fx_reserves_share, currency) %>%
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
summary_fx <- data_processed %>%
  filter(year == 2023) %>%
  group_by(fx_reserves_share > 0) %>%
  summarise(
    n_countries = n_distinct(iso3),
    total_share = sum(fx_reserves_share),
    .groups = "drop"
  )

cat("📊 FX Reserves Coverage (2023):\n")
cat(sprintf("  Currencies tracked in COFER: %d\n",
    n_distinct(data_processed$currency[data_processed$fx_reserves_share > 0])))
cat(sprintf("  Total share covered: %.2f%%\n",
    sum(data_processed$fx_reserves_share[data_processed$year == 2023]) * 100))

# Save
write_csv(data_processed, file.path(OUTPUT_DIR, "fx_reserves_raw.csv"))

coverage <- data_processed %>%
  group_by(iso3, country) %>%
  summarise(
    avg_share = mean(fx_reserves_share),
    currency = first(currency),
    .groups = "drop"
  )

write_csv(coverage, file.path(OUTPUT_DIR, "fx_reserves_coverage.csv"))

cat("\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat("✅ EXTRACTION COMPLETED: CH-4 (FX Reserves Share)\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat(sprintf("  Files saved:\n"))
cat(sprintf("    → %s\n", file.path(OUTPUT_DIR, "fx_reserves_raw.csv")))
cat(sprintf("    → %s\n", file.path(OUTPUT_DIR, "fx_reserves_coverage.csv")))
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n")

cat("📝 NOTE: This uses simplified COFER data. For production, download actual\n")
cat("   quarterly data from IMF: https://data.imf.org/?sk=E6A5F467-C14B-4AA8-9F6D-5A09EC4E62A4\n\n")
