# ===================================================================
# ESR COMPONENT 3: SOCIAL PROTECTION COVERAGE (%)
# ===================================================================
# Purpose: % of population covered by social protection floors
# Variable: social_prot_coverage
# Source: ILO Social Protection Database
# Period: 1996-2023
# Countries: 42
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  ESR-3: Social Protection Coverage (%)                        ║\n")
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

cat("📥 Downloading social protection coverage data...\n")

# WDI proxy: per_si_allsi.cov_pop (Social insurance coverage % population)
# Note: ILO data may need manual collection
data_cleaned <- tryCatch({
  raw_data <- wb_data(
    indicator = "per_si_allsi.cov_pop",
    country = COUNTRIES_42,
    start_date = 1996,
    end_date = 2023
  )

  result <- raw_data %>%
    rename(
      iso3 = iso3c,
      year = date,
      social_prot_coverage = per_si_allsi.cov_pop
    ) %>%
    select(iso3, country, year, social_prot_coverage) %>%
    arrange(iso3, year)

  cat("✅ Data downloaded\n")
  result
}, error = function(e) {
  cat("⚠️  World Bank indicator not available\n")
  cat("💡 Creating template for manual ILO data entry\n")

  expand.grid(iso3 = COUNTRIES_42, year = 1996:2023, stringsAsFactors = FALSE) %>%
    mutate(country = iso3, social_prot_coverage = NA_real_)
})

coverage <- data_cleaned %>%
  group_by(iso3) %>%
  summarise(
    n_missing = sum(is.na(social_prot_coverage)),
    pct_missing = n_missing / n() * 100,
    mean_value = mean(social_prot_coverage, na.rm = TRUE)
  )

write_csv(data_cleaned, file.path(OUTPUT_DIR, "social_prot_raw.csv"))
write_csv(coverage, file.path(OUTPUT_DIR, "social_prot_coverage.csv"))

cat("\n✅ COMPLETED: ESR-3 (Social Protection)\n")
cat(sprintf("  Missing: %.1f%%\n", sum(is.na(data_cleaned$social_prot_coverage)) / nrow(data_cleaned) * 100))
cat("📝 NOTE: Consider manual collection from ILO SPD database\n")
cat(sprintf("  Files: %s\n\n", file.path(OUTPUT_DIR, "social_prot_raw.csv")))
