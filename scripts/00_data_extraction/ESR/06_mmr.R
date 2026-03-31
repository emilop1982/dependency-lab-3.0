# ===================================================================
# ESR COMPONENT 6: MATERNAL MORTALITY RATIO
# ===================================================================
# Purpose: Maternal mortality ratio (per 100,000 live births)
# Variable: mmr (inverted: lower is better)
# Source: WHO / World Bank
# Period: 1996-2023
# Countries: 42
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  ESR-6: Maternal Mortality Ratio                              ║\n")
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

cat("📥 Downloading maternal mortality data...\n")

# WDI: SH.STA.MMRT - Maternal mortality ratio (per 100,000 live births)
data_cleaned <- tryCatch({
  raw_data <- wb_data(
    indicator = "SH.STA.MMRT",
    country = COUNTRIES_42,
    start_date = 1996,
    end_date = 2023
  )

  result <- raw_data %>%
    rename(
      iso3 = iso3c,
      year = date,
      mmr = SH.STA.MMRT
    ) %>%
    select(iso3, country, year, mmr) %>%
    arrange(iso3, year)

  cat("✅ Data downloaded\n")
  result
}, error = function(e) {
  cat("❌ Error:", e$message, "\n")
  cat("💡 Creating template\n")
  expand.grid(iso3 = COUNTRIES_42, year = 1996:2023, stringsAsFactors = FALSE) %>%
    mutate(country = iso3, mmr = NA_real_)
})

# Invert (lower MMR = better)
# Normalize: mmr_normalized = 1 - (mmr / max_mmr)
max_mmr <- max(data_cleaned$mmr, na.rm = TRUE)
data_cleaned <- data_cleaned %>%
  mutate(mmr_inverted = 1 - (mmr / max_mmr))

coverage <- data_cleaned %>%
  group_by(iso3) %>%
  summarise(
    n_missing = sum(is.na(mmr)),
    pct_missing = n_missing / n() * 100,
    mean_value = mean(mmr, na.rm = TRUE)
  )

write_csv(data_cleaned, file.path(OUTPUT_DIR, "mmr_raw.csv"))
write_csv(coverage, file.path(OUTPUT_DIR, "mmr_coverage.csv"))

cat("\n✅ COMPLETED: ESR-6 (Maternal Mortality Ratio)\n")
cat(sprintf("  Missing: %.1f%%\n", sum(is.na(data_cleaned$mmr)) / nrow(data_cleaned) * 100))
cat(sprintf("  Files: %s\n\n", file.path(OUTPUT_DIR, "mmr_raw.csv")))
