# ===================================================================
# ESR COMPONENT 7: UNIVERSAL HEALTH COVERAGE INDEX
# ===================================================================
# Purpose: UHC service coverage index (0-100)
# Variable: uhc_index
# Source: WHO / World Bank
# Period: 1996-2023
# Countries: 42
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  ESR-7: Universal Health Coverage Index                       ║\n")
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

cat("📥 Downloading UHC service coverage index...\n")

# WDI: SH.UHC.SRVS.CV.XD - UHC service coverage index
data_cleaned <- tryCatch({
  raw_data <- wb_data(
    indicator = "SH.UHC.SRVS.CV.XD",
    country = COUNTRIES_42,
    start_date = 1996,
    end_date = 2023
  )

  result <- raw_data %>%
    rename(
      iso3 = iso3c,
      year = date,
      uhc_index = SH.UHC.SRVS.CV.XD
    ) %>%
    select(iso3, country, year, uhc_index) %>%
    arrange(iso3, year)

  cat("✅ Data downloaded\n")
  result
}, error = function(e) {
  cat("❌ Error:", e$message, "\n")
  cat("💡 Creating template - indicator not available\n")
  expand.grid(iso3 = COUNTRIES_42, year = 1996:2023, stringsAsFactors = FALSE) %>%
    mutate(country = iso3, uhc_index = NA_real_)
})

# Normalize to [0, 1]
data_cleaned <- data_cleaned %>%
  mutate(uhc_index_norm = uhc_index / 100)

coverage <- data_cleaned %>%
  group_by(iso3) %>%
  summarise(
    n_missing = sum(is.na(uhc_index)),
    pct_missing = n_missing / n() * 100,
    mean_value = mean(uhc_index, na.rm = TRUE)
  )

write_csv(data_cleaned, file.path(OUTPUT_DIR, "uhc_raw.csv"))
write_csv(coverage, file.path(OUTPUT_DIR, "uhc_coverage.csv"))

cat("\n✅ COMPLETED: ESR-7 (Universal Health Coverage)\n")
cat(sprintf("  Missing: %.1f%%\n", sum(is.na(data_cleaned$uhc_index)) / nrow(data_cleaned) * 100))
cat(sprintf("  Files: %s\n\n", file.path(OUTPUT_DIR, "uhc_raw.csv")))
