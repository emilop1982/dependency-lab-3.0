# ===================================================================
# ESR COMPONENT 1: HEALTH EXPENDITURE (% GDP)
# ===================================================================
# Purpose: Government health expenditure as % of GDP
# Variable: health_exp_pct_gdp
# Source: WHO Global Health Expenditure Database
# Period: 1996-2023
# Countries: 42
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  ESR-1: Health Expenditure (% GDP)                            ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

library(dplyr)
library(readr)
library(tidyr)
library(wbstats)

OUTPUT_DIR <- "../../data/input/ESR/"
dir.create(OUTPUT_DIR, recursive = TRUE, showWarnings = FALSE)

COUNTRIES_42 <- c(
  "ARG", "AUS", "AUT", "BEL", "BRA", "CAN", "CHL", "CHN", "COL", "CRI",
  "DNK", "FIN", "FRA", "DEU", "IND", "IRL", "ITA", "JPN", "MYS", "MEX",
  "NLD", "NZL", "NOR", "PER", "KOR", "ESP", "SWE", "CHE", "THA", "GBR", "USA",
  "VNM", "ZAF", "IDN", "TUR", "RUS", "EGY", "PHL", "ECU", "PRY", "URY", "BOL"
)

cat("📥 Downloading health expenditure data from World Bank...\n")

# WDI Indicator: SH.XPD.CHEX.GD.ZS - Current health expenditure (% of GDP)
tryCatch({
  raw_data <- wb_data(
    indicator = "SH.XPD.CHEX.GD.ZS",
    country = COUNTRIES_42,
    start_date = 1996,
    end_date = 2023
  )

  data_cleaned <- raw_data %>%
    rename(
      iso3 = iso3c,
      year = date,
      health_exp_pct_gdp = SH.XPD.CHEX.GD.ZS
    ) %>%
    select(iso3, country, year, health_exp_pct_gdp) %>%
    arrange(iso3, year)

  cat("✅ Data downloaded successfully\n")
}, error = function(e) {
  cat("❌ Error:", e$message, "\n")
  data_cleaned <- expand.grid(
    iso3 = COUNTRIES_42,
    year = 1996:2023
  ) %>% mutate(health_exp_pct_gdp = NA_real_)
})

coverage <- data_cleaned %>%
  group_by(iso3) %>%
  summarise(
    n_missing = sum(is.na(health_exp_pct_gdp)),
    pct_missing = n_missing / n() * 100,
    mean_value = mean(health_exp_pct_gdp, na.rm = TRUE)
  )

write_csv(data_cleaned, file.path(OUTPUT_DIR, "health_exp_raw.csv"))
write_csv(coverage, file.path(OUTPUT_DIR, "health_exp_coverage.csv"))

cat("\n✅ COMPLETED: ESR-1 (Health Expenditure)\n")
cat(sprintf("  Missing data: %.1f%%\n", sum(is.na(data_cleaned$health_exp_pct_gdp)) / nrow(data_cleaned) * 100))
cat(sprintf("  Files: %s\n\n", file.path(OUTPUT_DIR, "health_exp_raw.csv")))
