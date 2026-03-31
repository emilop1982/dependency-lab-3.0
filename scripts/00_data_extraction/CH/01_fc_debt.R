# ===================================================================
# CH COMPONENT 1: FOREIGN CURRENCY DEBT RATIO
# ===================================================================
# Purpose: Extract and calculate foreign currency debt / total debt ratio
# Variable: fc_debt_ratio
# Source: World Bank IDS + IMF GFS
# Period: 1996-2023
# Countries: 42
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  CH-1: Foreign Currency Debt Ratio Extraction                 ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# Load packages
library(dplyr)
library(readr)
library(tidyr)
library(wbstats)

# Configuration
OUTPUT_DIR <- "../../data/input/CH/"
dir.create(OUTPUT_DIR, recursive = TRUE, showWarnings = FALSE)

# List of 42 countries (ISO3)
COUNTRIES_42 <- c(
  # 31 existing countries
  "ARG", "AUS", "AUT", "BEL", "BRA", "CAN", "CHL", "CHN", "COL", "CRI",
  "DNK", "FIN", "FRA", "DEU", "IND", "IRL", "ITA", "JPN", "MYS", "MEX",
  "NLD", "NZL", "NOR", "PER", "KOR", "ESP", "SWE", "CHE", "THA", "GBR", "USA",
  # 11 new countries
  "VNM", "ZAF", "IDN", "TUR", "RUS", "EGY", "PHL", "ECU", "PRY", "URY", "BOL"
)

# ===================================================================
# STEP 1: DOWNLOAD DATA FROM WORLD BANK
# ===================================================================

cat("📥 Downloading data from World Bank IDS...\n")

# Indicators:
# DT.DOD.DECT.CD - External debt stocks, total (current US$)
# DT.DOD.DECT.GN.ZS - External debt stocks (% of GNI)
# GC.DOD.TOTL.GD.ZS - Central government debt, total (% of GDP)
# NY.GDP.MKTP.CD - GDP (current US$)

indicators <- c(
  "DT.DOD.DECT.CD",      # External debt (proxy for FC debt)
  "GC.DOD.TOTL.GD.ZS",   # Total government debt (% GDP)
  "NY.GDP.MKTP.CD"       # GDP
)

raw_data <- tryCatch({
  wb_data(
    indicator = indicators,
    country = COUNTRIES_42,
    start_date = 1996,
    end_date = 2023
  )
}, error = function(e) {
  cat("❌ ERROR downloading data from World Bank:\n")
  cat("   ", e$message, "\n\n")
  cat("⚠️  ESTE SCRIPT REQUIERE DATOS REALES\n")
  cat("   Opciones:\n")
  cat("   1. Verificar conexión a internet\n")
  cat("   2. Reintentar la descarga\n")
  cat("   3. Descargar manualmente desde World Bank API\n")
  cat("   4. Usar archivo CSV pre-descargado si está disponible\n\n")
  stop("Cannot proceed without real data. Script stopped.")
})

if (is.null(raw_data) || nrow(raw_data) == 0) {
  stop("❌ No data downloaded. Cannot continue with empty dataset.")
}

cat("✅ Data downloaded successfully\n")
cat(sprintf("   Downloaded %d observations\n", nrow(raw_data)))

# ===================================================================
# STEP 2: CLEAN AND CALCULATE RATIO
# ===================================================================

cat("🧹 Cleaning and calculating fc_debt_ratio...\n")

data_cleaned <- raw_data %>%
  rename(
    iso3 = iso3c,
    year = date,
    external_debt_usd = DT.DOD.DECT.CD,
    govt_debt_pct_gdp = GC.DOD.TOTL.GD.ZS,
    gdp_usd = NY.GDP.MKTP.CD
  ) %>%
  # Calculate total debt in USD
  mutate(
    total_debt_usd = (govt_debt_pct_gdp / 100) * gdp_usd,
    # FC debt ratio = external debt / total debt
    fc_debt_ratio = external_debt_usd / total_debt_usd,
    # Cap at [0, 1]
    fc_debt_ratio = pmin(1, pmax(0, fc_debt_ratio, na.rm = TRUE))
  ) %>%
  select(iso3, country, year, fc_debt_ratio, external_debt_usd, total_debt_usd) %>%
  arrange(iso3, year)

# ===================================================================
# STEP 3: VALIDATE DATA
# ===================================================================

cat("✅ Validating data...\n")

# Coverage check
coverage <- data_cleaned %>%
  group_by(iso3) %>%
  summarise(
    n_years = n(),
    pct_complete = n() / 28 * 100,
    n_missing = sum(is.na(fc_debt_ratio)),
    pct_missing = n_missing / n() * 100,
    mean_value = mean(fc_debt_ratio, na.rm = TRUE)
  )

# Report problematic countries
problematic <- coverage %>%
  filter(pct_missing > 30)

if (nrow(problematic) > 0) {
  cat("⚠️  Countries with >30% missing data:\n")
  print(problematic)
  cat("\n💡 Recommendation: Consider manual data collection or alternative proxies\n")
}

# ===================================================================
# STEP 4: SAVE RESULTS
# ===================================================================

cat("💾 Saving results...\n")

# Save cleaned data
write_csv(data_cleaned, file.path(OUTPUT_DIR, "fc_debt_raw.csv"))

# Save coverage report
write_csv(coverage, file.path(OUTPUT_DIR, "fc_debt_coverage.csv"))

# ===================================================================
# STEP 5: SUMMARY
# ===================================================================

cat("\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat("✅ EXTRACTION COMPLETED: CH-1 (Foreign Currency Debt Ratio)\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat(sprintf("  Countries processed: %d\n", length(unique(data_cleaned$iso3))))
cat(sprintf("  Total observations: %d\n", nrow(data_cleaned)))
cat(sprintf("  Period: %d-%d\n", min(data_cleaned$year), max(data_cleaned$year)))
cat(sprintf("  Missing data: %.1f%%\n",
    sum(is.na(data_cleaned$fc_debt_ratio)) / nrow(data_cleaned) * 100))
cat(sprintf("  Mean ratio: %.3f\n", mean(data_cleaned$fc_debt_ratio, na.rm = TRUE)))
cat(sprintf("  Files saved:\n"))
cat(sprintf("    → %s\n", file.path(OUTPUT_DIR, "fc_debt_raw.csv")))
cat(sprintf("    → %s\n", file.path(OUTPUT_DIR, "fc_debt_coverage.csv")))
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n")
