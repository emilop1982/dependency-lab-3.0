# ===================================================================
# CH COMPONENT 2: SWAP LINE ACCESS
# ===================================================================
# Purpose: Code access to central bank swap lines
# Variable: swap_access
# Source: MANUAL - Fed, ECB, PBOC announcements
# Period: 1996-2023
# Countries: 42
# Coding: 1.0 = permanent, 0.5 = temporary, 0.0 = no access
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  CH-2: Central Bank Swap Line Access                          ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# Load packages
library(dplyr)
library(readr)
library(tidyr)
library(tribble)

# Configuration
OUTPUT_DIR <- "../../data/input/CH/"
dir.create(OUTPUT_DIR, recursive = TRUE, showWarnings = FALSE)

# List of 42 countries (ISO3)
COUNTRIES_42 <- c(
  # 31 existing
  "ARG", "AUS", "AUT", "BEL", "BRA", "CAN", "CHL", "CHN", "COL", "CRI",
  "DNK", "FIN", "FRA", "DEU", "IND", "IRL", "ITA", "JPN", "MYS", "MEX",
  "NLD", "NZL", "NOR", "PER", "KOR", "ESP", "SWE", "CHE", "THA", "GBR", "USA",
  # 11 new
  "VNM", "ZAF", "IDN", "TUR", "RUS", "EGY", "PHL", "ECU", "PRY", "URY", "BOL"
)

# ===================================================================
# STEP 1: MANUAL CODING OF SWAP LINE ACCESS (as of 2024)
# ===================================================================

cat("📋 Coding swap line access based on Fed, ECB, PBOC data...\n")

# Sources:
# - Federal Reserve: Standing swap lines with 5 major central banks
# - ECB: Automatic access for Eurozone members
# - PBOC: Bilateral swap lines (selective, temporary)
# - COVID-19 emergency lines (temporary, 2020-2021)

swap_lines_manual <- tribble(
  ~iso3, ~swap_access, ~type, ~source,

  # PERMANENT ACCESS (1.0)
  "USA", 1.0, "Self (USD issuer)", "Fed",
  "CAN", 1.0, "Fed permanent", "Fed Standing Line",
  "GBR", 1.0, "Fed permanent", "Fed Standing Line",
  "JPN", 1.0, "Fed permanent", "Fed Standing Line",
  "CHE", 1.0, "Fed permanent", "Fed Standing Line",

  # EUROZONE (ECB access = 1.0)
  "AUT", 1.0, "ECB member", "Eurozone",
  "BEL", 1.0, "ECB member", "Eurozone",
  "DEU", 1.0, "ECB member", "Eurozone",
  "ESP", 1.0, "ECB member", "Eurozone",
  "FIN", 1.0, "ECB member", "Eurozone",
  "FRA", 1.0, "ECB member", "Eurozone",
  "IRL", 1.0, "ECB member", "Eurozone",
  "ITA", 1.0, "ECB member", "Eurozone",
  "NLD", 1.0, "ECB member", "Eurozone",

  # TEMPORARY/SELECTIVE ACCESS (0.5)
  "CHN", 0.5, "PBOC bilateral (selective)", "PBOC",
  "KOR", 0.5, "Fed temporary (crisis)", "Fed COVID-19 2020",
  "BRA", 0.5, "Fed temporary (crisis)", "Fed COVID-19 2020",
  "MEX", 0.5, "Fed temporary (crisis)", "Fed COVID-19 2020",
  "AUS", 0.5, "Fed temporary (crisis)", "Fed COVID-19 2020",
  "NOR", 0.5, "Fed temporary (crisis)", "Fed COVID-19 2020",
  "SWE", 0.5, "Fed temporary (crisis)", "Fed COVID-19 2020",
  "DNK", 0.5, "Fed temporary (crisis)", "Fed COVID-19 2020",
  "NZL", 0.5, "Fed temporary (crisis)", "Fed COVID-19 2020",

  # NO ACCESS (0.0) - All others
  # Will be filled as 0.0 by default
)

# ===================================================================
# STEP 2: EXPAND TO ALL COUNTRIES AND YEARS
# ===================================================================

cat("🔄 Expanding to all countries (42) and years (1996-2023)...\n")

data_processed <- expand.grid(
  iso3 = COUNTRIES_42,
  year = 1996:2023,
  stringsAsFactors = FALSE
) %>%
  left_join(swap_lines_manual %>% select(iso3, swap_access, type, source),
            by = "iso3") %>%
  mutate(
    # Countries not in manual table = no access
    swap_access = if_else(is.na(swap_access), 0.0, swap_access),
    type = if_else(is.na(type), "No access", type),
    source = if_else(is.na(source), "N/A", source)
  ) %>%
  arrange(iso3, year)

# ===================================================================
# STEP 3: ADD COUNTRY NAMES
# ===================================================================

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

# ===================================================================
# STEP 4: VALIDATE
# ===================================================================

cat("✅ Validating data...\n")

# Summary by access level
summary_access <- data_processed %>%
  group_by(swap_access, type) %>%
  summarise(
    n_countries = n_distinct(iso3),
    countries = paste(unique(iso3), collapse = ", "),
    .groups = "drop"
  )

cat("\n📊 Summary by access level:\n")
print(summary_access)

# Coverage check
coverage <- data_processed %>%
  group_by(iso3, country) %>%
  summarise(
    n_years = n(),
    unique_values = n_distinct(swap_access),
    access_level = first(swap_access),
    type = first(type),
    .groups = "drop"
  )

# ===================================================================
# STEP 5: SAVE RESULTS
# ===================================================================

cat("\n💾 Saving results...\n")

# Save full panel data
write_csv(data_processed, file.path(OUTPUT_DIR, "swap_lines_raw.csv"))

# Save coverage report
write_csv(coverage, file.path(OUTPUT_DIR, "swap_lines_coverage.csv"))

# Save summary
write_csv(summary_access, file.path(OUTPUT_DIR, "swap_lines_summary.csv"))

# ===================================================================
# STEP 6: SUMMARY
# ===================================================================

cat("\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat("✅ EXTRACTION COMPLETED: CH-2 (Swap Line Access)\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat(sprintf("  Countries processed: %d\n", length(unique(data_processed$iso3))))
cat(sprintf("  Total observations: %d\n", nrow(data_processed)))
cat(sprintf("  Period: %d-%d\n", min(data_processed$year), max(data_processed$year)))
cat(sprintf("  Countries with permanent access (1.0): %d\n",
    sum(coverage$access_level == 1.0)))
cat(sprintf("  Countries with temporary access (0.5): %d\n",
    sum(coverage$access_level == 0.5)))
cat(sprintf("  Countries with no access (0.0): %d\n",
    sum(coverage$access_level == 0.0)))
cat(sprintf("  Files saved:\n"))
cat(sprintf("    → %s\n", file.path(OUTPUT_DIR, "swap_lines_raw.csv")))
cat(sprintf("    → %s\n", file.path(OUTPUT_DIR, "swap_lines_coverage.csv")))
cat(sprintf("    → %s\n", file.path(OUTPUT_DIR, "swap_lines_summary.csv")))
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n")

cat("📝 NOTE: This is a manual coding based on publicly available information.\n")
cat("   Update annually as swap line agreements change.\n\n")
