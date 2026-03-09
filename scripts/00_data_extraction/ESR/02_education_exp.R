# ===================================================================
# ESR COMPONENT 2: EDUCATION EXPENDITURE (% GDP)
# ===================================================================
# Purpose: Government education expenditure as % of GDP
# Variable: education_exp_pct_gdp
# Source: UNESCO Institute for Statistics / World Bank
# Period: 1996-2023
# Countries: 42
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  ESR-2: Education Expenditure (% GDP)                         ║\n")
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

cat("📥 Downloading education expenditure data...\n")

# WDI: SE.XPD.TOTL.GD.ZS - Government expenditure on education (% GDP)
tryCatch({
  raw_data <- wb_data(
    indicator = "SE.XPD.TOTL.GD.ZS",
    country = COUNTRIES_42,
    start_date = 1996,
    end_date = 2023
  )

  data_cleaned <- raw_data %>%
    rename(
      iso3 = iso3c,
      year = date,
      education_exp_pct_gdp = SE.XPD.TOTL.GD.ZS
    ) %>%
    select(iso3, country, year, education_exp_pct_gdp) %>%
    arrange(iso3, year)

  cat("✅ Data downloaded\n")
}, error = function(e) {
  cat("❌ Error:", e$message, "\n")
  data_cleaned <- expand.grid(iso3 = COUNTRIES_42, year = 1996:2023) %>%
    mutate(education_exp_pct_gdp = NA_real_)
})

coverage <- data_cleaned %>%
  group_by(iso3) %>%
  summarise(
    n_missing = sum(is.na(education_exp_pct_gdp)),
    pct_missing = n_missing / n() * 100,
    mean_value = mean(education_exp_pct_gdp, na.rm = TRUE)
  )

write_csv(data_cleaned, file.path(OUTPUT_DIR, "education_exp_raw.csv"))
write_csv(coverage, file.path(OUTPUT_DIR, "education_exp_coverage.csv"))

cat("\n✅ COMPLETED: ESR-2 (Education Expenditure)\n")
cat(sprintf("  Missing: %.1f%%\n", sum(is.na(data_cleaned$education_exp_pct_gdp)) / nrow(data_cleaned) * 100))
cat(sprintf("  Files: %s\n\n", file.path(OUTPUT_DIR, "education_exp_raw.csv")))
