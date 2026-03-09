# ===================================================================
# SMC COMPONENT 7: MANUFACTURING VALUE ADDED (% GDP)
# ===================================================================
# Purpose: Manufacturing value added as % of GDP (industrial capacity)
# Variable: mva_pct_gdp
# Source: UNIDO / World Bank
# Period: 1996-2023
# Countries: 42
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  SMC-7: Manufacturing Value Added (% GDP)                     ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

library(dplyr)
library(readr)
library(wbstats)

OUTPUT_DIR <- "../../data/input/SMC/"
dir.create(OUTPUT_DIR, recursive = TRUE, showWarnings = FALSE)

COUNTRIES_42 <- c(
  "ARG", "AUS", "AUT", "BEL", "BRA", "CAN", "CHL", "CHN", "COL", "CRI",
  "DNK", "FIN", "FRA", "DEU", "IND", "IRL", "ITA", "JPN", "MYS", "MEX",
  "NLD", "NZL", "NOR", "PER", "KOR", "ESP", "SWE", "CHE", "THA", "GBR", "USA",
  "VNM", "ZAF", "IDN", "TUR", "RUS", "EGY", "PHL", "ECU", "PRY", "URY", "BOL"
)

cat("📥 Downloading manufacturing value added data...\n")

# WDI: NV.IND.MANF.ZS - Manufacturing, value added (% of GDP)
tryCatch({
  raw_data <- wb_data(
    indicator = "NV.IND.MANF.ZS",
    country = COUNTRIES_42,
    start_date = 1996,
    end_date = 2023
  )

  data_cleaned <- raw_data %>%
    rename(
      iso3 = iso3c,
      year = date,
      mva_pct_gdp = NV.IND.MANF.ZS
    ) %>%
    select(iso3, country, year, mva_pct_gdp) %>%
    arrange(iso3, year)

  cat("✅ Data downloaded\n")
}, error = function(e) {
  cat("❌ Error:", e$message, "\n")
  data_cleaned <- expand.grid(iso3 = COUNTRIES_42, year = 1996:2023) %>%
    mutate(mva_pct_gdp = NA_real_)
})

# Normalize to [0, 1] (typical range 5-35%, use 40% as max)
data_cleaned <- data_cleaned %>%
  mutate(mva_pct_gdp_norm = pmin(1, mva_pct_gdp / 40))

coverage <- data_cleaned %>%
  group_by(iso3) %>%
  summarise(
    n_missing = sum(is.na(mva_pct_gdp)),
    pct_missing = n_missing / n() * 100,
    mean_value = mean(mva_pct_gdp, na.rm = TRUE)
  )

write_csv(data_cleaned, file.path(OUTPUT_DIR, "mva_pib_raw.csv"))
write_csv(coverage, file.path(OUTPUT_DIR, "mva_pib_coverage.csv"))

cat("\n✅ COMPLETED: SMC-7 (Manufacturing Value Added)\n")
cat(sprintf("  Missing: %.1f%%\n", sum(is.na(data_cleaned$mva_pct_gdp)) / nrow(data_cleaned) * 100))
cat(sprintf("  Mean MVA/GDP: %.1f%%\n", mean(data_cleaned$mva_pct_gdp, na.rm = TRUE)))
cat(sprintf("  Files: %s\n\n", file.path(OUTPUT_DIR, "mva_pib_raw.csv")))
cat("📝 NOTE: Higher MVA = stronger industrial base = more state capacity\n\n")
