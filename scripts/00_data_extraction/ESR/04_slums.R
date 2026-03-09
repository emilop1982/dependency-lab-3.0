# ===================================================================
# ESR COMPONENT 4: SLUM POPULATION (%)
# ===================================================================
# Purpose: % of urban population living in slums
# Variable: slum_population_pct
# Source: UN-Habitat / World Bank
# Period: 1996-2023
# Countries: 42
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  ESR-4: Slum Population (% Urban)                             ║\n")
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

cat("📥 Downloading slum population data...\n")

# WDI: EN.POP.SLUM.UR.ZS - Population living in slums (% urban population)
tryCatch({
  raw_data <- wb_data(
    indicator = "EN.POP.SLUM.UR.ZS",
    country = COUNTRIES_42,
    start_date = 1996,
    end_date = 2023
  )

  data_cleaned <- raw_data %>%
    rename(
      iso3 = iso3c,
      year = date,
      slum_population_pct = EN.POP.SLUM.UR.ZS
    ) %>%
    select(iso3, country, year, slum_population_pct) %>%
    arrange(iso3, year)

  cat("✅ Data downloaded\n")
}, error = function(e) {
  cat("❌ Error:", e$message, "\n")
  data_cleaned <- expand.grid(iso3 = COUNTRIES_42, year = 1996:2023) %>%
    mutate(slum_population_pct = NA_real_)
})

# Invert scale (lower slums = better social reproduction)
data_cleaned <- data_cleaned %>%
  mutate(slum_population_pct_inverted = 100 - slum_population_pct)

coverage <- data_cleaned %>%
  group_by(iso3) %>%
  summarise(
    n_missing = sum(is.na(slum_population_pct)),
    pct_missing = n_missing / n() * 100,
    mean_value = mean(slum_population_pct, na.rm = TRUE)
  )

write_csv(data_cleaned, file.path(OUTPUT_DIR, "slums_raw.csv"))
write_csv(coverage, file.path(OUTPUT_DIR, "slums_coverage.csv"))

cat("\n✅ COMPLETED: ESR-4 (Slum Population)\n")
cat(sprintf("  Missing: %.1f%%\n", sum(is.na(data_cleaned$slum_population_pct)) / nrow(data_cleaned) * 100))
cat(sprintf("  Files: %s\n\n", file.path(OUTPUT_DIR, "slums_raw.csv")))
