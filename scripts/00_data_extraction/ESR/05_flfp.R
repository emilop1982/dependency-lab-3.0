# ===================================================================
# ESR COMPONENT 5: FEMALE LABOR FORCE PARTICIPATION (%)
# ===================================================================
# Purpose: Female labor force participation rate
# Variable: flfp_rate
# Source: ILO / World Bank
# Period: 1996-2023
# Countries: 42
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  ESR-5: Female Labor Force Participation (%)                  ║\n")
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

cat("📥 Downloading female labor force participation data...\n")

# WDI: SL.TLF.CACT.FE.ZS - Labor force participation rate, female (% ages 15+)
data_cleaned <- tryCatch({
  raw_data <- wb_data(
    indicator = "SL.TLF.CACT.FE.ZS",
    country = COUNTRIES_42,
    start_date = 1996,
    end_date = 2023
  )

  result <- raw_data %>%
    rename(
      iso3 = iso3c,
      year = date,
      flfp_rate = SL.TLF.CACT.FE.ZS
    ) %>%
    select(iso3, country, year, flfp_rate) %>%
    arrange(iso3, year)

  cat("✅ Data downloaded\n")
  result
}, error = function(e) {
  cat("❌ Error:", e$message, "\n")
  cat("💡 Creating template - requires manual data entry\n")
  expand.grid(iso3 = COUNTRIES_42, year = 1996:2023, stringsAsFactors = FALSE) %>%
    mutate(country = iso3, flfp_rate = NA_real_)
})

coverage <- data_cleaned %>%
  group_by(iso3) %>%
  summarise(
    n_missing = sum(is.na(flfp_rate)),
    pct_missing = n_missing / n() * 100,
    mean_value = mean(flfp_rate, na.rm = TRUE)
  )

write_csv(data_cleaned, file.path(OUTPUT_DIR, "flfp_raw.csv"))
write_csv(coverage, file.path(OUTPUT_DIR, "flfp_coverage.csv"))

cat("\n✅ COMPLETED: ESR-5 (Female Labor Force Participation)\n")
cat(sprintf("  Missing: %.1f%%\n", sum(is.na(data_cleaned$flfp_rate)) / nrow(data_cleaned) * 100))
cat(sprintf("  Files: %s\n\n", file.path(OUTPUT_DIR, "flfp_raw.csv")))
