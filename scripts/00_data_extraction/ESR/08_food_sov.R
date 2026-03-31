# ===================================================================
# ESR COMPONENT 8: FOOD SOVEREIGNTY (Food Production Index)
# ===================================================================
# Purpose: Food production index (2014-2016 = 100)
# Variable: food_production_index
# Source: FAO / World Bank
# Period: 1996-2023
# Countries: 42
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  ESR-8: Food Sovereignty (Production Index)                   ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

library(dplyr)
library(readr)
library(wbstats)

OUTPUT_DIR <- "../../data/input/ESR/"
dir.create(OUTPUT_DIR, recursive = TRUE, showWarnings = FALSE)

COUNTRIES_42 <- c(
  "ARG", "AUS", "AUT", "BEL", "BRA", "CAN", "CHL", "CHN", "COL", "CRI",
  "DNK", "FIN", "FRA", "DEU", "IND", "IRL", "ITA", "JPN", "MYS", "MEX",
  "NLD", "NZL", "NOR", "PER", "KOR", "ESP", "SWE", "CHE", "THA", "GBR", "USA",
  "VNM", "ZAF", "IDN", "TUR", "RUS", "EGY", "PHL", "ECU", "PRY", "URY", "BOL"
)

cat("📥 Downloading food production index...\n")

# WDI: AG.PRD.FOOD.XD - Food production index (2014-2016 = 100)
data_cleaned <- tryCatch({
  raw_data <- wb_data(
    indicator = "AG.PRD.FOOD.XD",
    country = COUNTRIES_42,
    start_date = 1996,
    end_date = 2023
  )

  result <- raw_data %>%
    rename(
      iso3 = iso3c,
      year = date,
      food_production_index = AG.PRD.FOOD.XD
    ) %>%
    select(iso3, country, year, food_production_index) %>%
    arrange(iso3, year)

  cat("✅ Data downloaded\n")
  result
}, error = function(e) {
  cat("❌ Error:", e$message, "\n")
  cat("💡 Creating template\n")
  expand.grid(iso3 = COUNTRIES_42, year = 1996:2023, stringsAsFactors = FALSE) %>%
    mutate(country = iso3, food_production_index = NA_real_)
})

# Normalize to [0, 1] scale (index / 200 to cap at reasonable max)
data_cleaned <- data_cleaned %>%
  mutate(food_production_norm = pmin(1, food_production_index / 200))

coverage <- data_cleaned %>%
  group_by(iso3) %>%
  summarise(
    n_missing = sum(is.na(food_production_index)),
    pct_missing = n_missing / n() * 100,
    mean_value = mean(food_production_index, na.rm = TRUE)
  )

write_csv(data_cleaned, file.path(OUTPUT_DIR, "food_sov_raw.csv"))
write_csv(coverage, file.path(OUTPUT_DIR, "food_sov_coverage.csv"))

cat("\n✅ COMPLETED: ESR-8 (Food Sovereignty)\n")
cat(sprintf("  Missing: %.1f%%\n", sum(is.na(data_cleaned$food_production_index)) / nrow(data_cleaned) * 100))
cat(sprintf("  Files: %s\n\n", file.path(OUTPUT_DIR, "food_sov_raw.csv")))
