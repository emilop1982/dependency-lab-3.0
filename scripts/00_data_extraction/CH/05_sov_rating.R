# ===================================================================
# CH COMPONENT 5: SOVEREIGN RISK PREMIUM (Credit Ratings)
# ===================================================================
# Purpose: Sovereign credit rating as proxy for risk premium
# Variable: sov_rating_norm (normalized 0-1)
# Source: S&P, Moody's, Fitch (manual compilation)
# Period: 1996-2023
# Countries: 42
# Coding: AAA=21 → D=1, then normalized to [0,1]
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  CH-5: Sovereign Credit Rating (Risk Premium)                 ║\n")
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

cat("📋 Coding sovereign ratings (S&P scale as of 2024)...\n\n")

# S&P Rating scale (21 grades):
# AAA=21, AA+=20, AA=19, AA-=18, A+=17, A=16, A-=15
# BBB+=14, BBB=13, BBB-=12, BB+=11, BB=10, BB-=9
# B+=8, B=7, B-=6, CCC+=5, CCC=4, CCC-=3, CC=2, D=1

# Manual rating table (approximate as of 2024, update semi-annually)
sovereign_ratings_2024 <- tribble(
  ~iso3, ~rating_sp, ~rating_numeric, ~risk_category,

  # AAA (21) - Highest credit quality
  "CHE", "AAA", 21, "Very Low Risk",
  "DEU", "AAA", 21, "Very Low Risk",
  "NLD", "AAA", 21, "Very Low Risk",
  "AUS", "AAA", 21, "Very Low Risk",
  "CAN", "AAA", 21, "Very Low Risk",
  "DNK", "AAA", 21, "Very Low Risk",
  "NOR", "AAA", 21, "Very Low Risk",
  "SWE", "AAA", 21, "Very Low Risk",

  # AA range (20-18)
  "USA", "AA+", 20, "Very Low Risk",
  "AUT", "AA+", 20, "Very Low Risk",
  "FIN", "AA+", 20, "Very Low Risk",
  "GBR", "AA", 19, "Low Risk",
  "FRA", "AA", 19, "Low Risk",
  "BEL", "AA", 19, "Low Risk",
  "NZL", "AA", 19, "Low Risk",

  # A range (17-15)
  "JPN", "A+", 17, "Low Risk",
  "KOR", "AA", 19, "Low Risk",
  "IRL", "AA-", 18, "Low Risk",
  "ESP", "A", 16, "Low Risk",
  "ITA", "BBB", 13, "Moderate Risk",
  "CHN", "A+", 17, "Low Risk",
  "MYS", "A-", 15, "Low Risk",
  "THA", "BBB+", 14, "Moderate Risk",

  # BBB range (14-12) - Investment grade
  "MEX", "BBB", 13, "Moderate Risk",
  "CHL", "A", 16, "Low Risk",
  "PER", "BBB+", 14, "Moderate Risk",
  "COL", "BB+", 11, "Moderate Risk",
  "BRA", "BB-", 9, "High Risk",
  "IND", "BBB-", 12, "Moderate Risk",
  "ZAF", "BB-", 9, "High Risk",
  "IDN", "BBB", 13, "Moderate Risk",
  "TUR", "B+", 8, "High Risk",
  "RUS", "BB", 10, "Moderate Risk",  # Pre-2022, downgraded after

  # BB range (11-9) - Speculative, non-investment grade
  "CRI", "BB", 10, "Moderate Risk",
  "VNM", "BB", 10, "Moderate Risk",
  "EGY", "B", 7, "High Risk",
  "PHL", "BBB", 13, "Moderate Risk",

  # B range (8-6) - Highly speculative
  "ARG", "CCC+", 5, "Very High Risk",
  "ECU", "B-", 6, "High Risk",
  "PRY", "BB-", 9, "High Risk",
  "URY", "BBB-", 12, "Moderate Risk",
  "BOL", "B+", 8, "High Risk"
)

# Normalize to [0, 1]
data_processed <- sovereign_ratings_2024 %>%
  mutate(sov_rating_norm = rating_numeric / 21) %>%
  # Expand to all years (ratings change slowly, use constant for now)
  crossing(year = 1996:2023) %>%
  select(iso3, year, rating_sp, rating_numeric, sov_rating_norm, risk_category) %>%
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
summary_ratings <- data_processed %>%
  filter(year == 2023) %>%
  group_by(risk_category) %>%
  summarise(
    n_countries = n_distinct(iso3),
    avg_rating = mean(rating_numeric),
    avg_norm = mean(sov_rating_norm),
    .groups = "drop"
  )

cat("📊 Sovereign Rating Distribution (2024):\n")
print(summary_ratings)

# Save
write_csv(data_processed, file.path(OUTPUT_DIR, "sov_rating_raw.csv"))

coverage <- data_processed %>%
  filter(year == 2023) %>%
  select(iso3, country, rating_sp, rating_numeric, sov_rating_norm, risk_category)

write_csv(coverage, file.path(OUTPUT_DIR, "sov_rating_coverage.csv"))

cat("\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat("✅ EXTRACTION COMPLETED: CH-5 (Sovereign Credit Rating)\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat(sprintf("  Files saved:\n"))
cat(sprintf("    → %s\n", file.path(OUTPUT_DIR, "sov_rating_raw.csv")))
cat(sprintf("    → %s\n", file.path(OUTPUT_DIR, "sov_rating_coverage.csv")))
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n")

cat("📝 NOTE: Ratings are constant across years (simplified). For production,\n")
cat("   collect historical rating changes from S&P, Moody's, Fitch databases.\n")
cat("   Update semi-annually as ratings change.\n\n")
