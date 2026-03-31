# ==============================================================================
# SCRIPT: 06_compare_SDI_versions.R
# PURPOSE: Systematic comparison of SDI versions (old, v1.5, v2.0, US)
# AUTHOR: Dependency Lab 3.0
# DATE: 2026-03-30
# ==============================================================================

# Load libraries
library(tidyverse)
library(here)

# Set working directory
setwd(here::here())

# Define paths
input_path <- "Data/processed/MACRODATABASE_V9"
output_path <- "docs/methodology"

# Create output directory
if (!dir.exists(output_path)) {
  dir.create(output_path, recursive = TRUE)
}

cat("=== SYSTEMATIC COMPARISON OF SDI VERSIONS ===\n\n")

# ==============================================================================
# LOAD DATA
# ==============================================================================

cat("Loading MACRODATABASE V9...\n")

macro <- read_csv(
  file.path(input_path, "MACRODATABASE_V9_OFFICIAL.csv"),
  show_col_types = FALSE
)

cat("  ✅ Loaded:", nrow(macro), "observations\n\n")

# ==============================================================================
# EXTRACT SDI VERSIONS
# ==============================================================================

cat("=== EXTRACTING SDI DATA ===\n")

sdi_data <- macro %>%
  select(pais, iso3, year, SDI_old, SDI, SDI_v2.0, SDI_US) %>%
  # Remove duplicates (macro has repeated rows per trade partner)
  distinct(iso3, year, .keep_all = TRUE)

cat("  Unique country-years:", nrow(sdi_data), "\n")
cat("  Countries:", n_distinct(sdi_data$iso3), "\n")
cat("  Years:", min(sdi_data$year), "-", max(sdi_data$year), "\n\n")

# ==============================================================================
# VERSION COVERAGE ANALYSIS
# ==============================================================================

cat("=== VERSION COVERAGE ANALYSIS ===\n\n")

coverage <- tibble(
  version = c("SDI_old", "SDI", "SDI_v2.0", "SDI_US"),
  observations = c(
    sum(!is.na(sdi_data$SDI_old)),
    sum(!is.na(sdi_data$SDI)),
    sum(!is.na(sdi_data$SDI_v2.0)),
    sum(!is.na(sdi_data$SDI_US))
  ),
  countries = c(
    n_distinct(sdi_data$iso3[!is.na(sdi_data$SDI_old)]),
    n_distinct(sdi_data$iso3[!is.na(sdi_data$SDI)]),
    n_distinct(sdi_data$iso3[!is.na(sdi_data$SDI_v2.0)]),
    n_distinct(sdi_data$iso3[!is.na(sdi_data$SDI_US)])
  ),
  year_min = c(
    min(sdi_data$year[!is.na(sdi_data$SDI_old)], na.rm = TRUE),
    min(sdi_data$year[!is.na(sdi_data$SDI)], na.rm = TRUE),
    min(sdi_data$year[!is.na(sdi_data$SDI_v2.0)], na.rm = TRUE),
    min(sdi_data$year[!is.na(sdi_data$SDI_US)], na.rm = TRUE)
  ),
  year_max = c(
    max(sdi_data$year[!is.na(sdi_data$SDI_old)], na.rm = TRUE),
    max(sdi_data$year[!is.na(sdi_data$SDI)], na.rm = TRUE),
    max(sdi_data$year[!is.na(sdi_data$SDI_v2.0)], na.rm = TRUE),
    max(sdi_data$year[!is.na(sdi_data$SDI_US)], na.rm = TRUE)
  ),
  mean_value = c(
    mean(sdi_data$SDI_old, na.rm = TRUE),
    mean(sdi_data$SDI, na.rm = TRUE),
    mean(sdi_data$SDI_v2.0, na.rm = TRUE),
    mean(sdi_data$SDI_US, na.rm = TRUE)
  ),
  min_value = c(
    min(sdi_data$SDI_old, na.rm = TRUE),
    min(sdi_data$SDI, na.rm = TRUE),
    min(sdi_data$SDI_v2.0, na.rm = TRUE),
    min(sdi_data$SDI_US, na.rm = TRUE)
  ),
  max_value = c(
    max(sdi_data$SDI_old, na.rm = TRUE),
    max(sdi_data$SDI, na.rm = TRUE),
    max(sdi_data$SDI_v2.0, na.rm = TRUE),
    max(sdi_data$SDI_US, na.rm = TRUE)
  )
)

print(coverage)

# Export
write_csv(coverage, file.path(output_path, "SDI_versions_coverage.csv"))
cat("\n✅ Coverage analysis saved\n\n")

# ==============================================================================
# COUNTRY AVAILABILITY BY VERSION
# ==============================================================================

cat("=== COUNTRY AVAILABILITY BY VERSION ===\n\n")

countries_by_version <- sdi_data %>%
  group_by(iso3, pais) %>%
  summarise(
    has_SDI_old = any(!is.na(SDI_old)),
    has_SDI = any(!is.na(SDI)),
    has_SDI_v2.0 = any(!is.na(SDI_v2.0)),
    has_SDI_US = any(!is.na(SDI_US)),
    n_obs_old = sum(!is.na(SDI_old)),
    n_obs_v15 = sum(!is.na(SDI)),
    n_obs_v20 = sum(!is.na(SDI_v2.0)),
    n_obs_US = sum(!is.na(SDI_US)),
    .groups = "drop"
  ) %>%
  mutate(
    versions_available = has_SDI_old + has_SDI + has_SDI_v2.0 + has_SDI_US
  ) %>%
  arrange(desc(versions_available), iso3)

cat("Countries with all 4 versions:", sum(countries_by_version$versions_available == 4), "\n")
cat("Countries with 3 versions:", sum(countries_by_version$versions_available == 3), "\n")
cat("Countries with 2 versions:", sum(countries_by_version$versions_available == 2), "\n")
cat("Countries with 1 version:", sum(countries_by_version$versions_available == 1), "\n\n")

# Export
write_csv(countries_by_version, file.path(output_path, "SDI_versions_by_country.csv"))
cat("✅ Country availability saved\n\n")

# ==============================================================================
# PAIRWISE CORRELATIONS
# ==============================================================================

cat("=== PAIRWISE CORRELATIONS ===\n\n")

# Calculate correlations
cor_old_v15 <- cor(sdi_data$SDI_old, sdi_data$SDI, use = "complete.obs")
cor_old_v20 <- cor(sdi_data$SDI_old, sdi_data$SDI_v2.0, use = "complete.obs")
cor_v15_v20 <- cor(sdi_data$SDI, sdi_data$SDI_v2.0, use = "complete.obs")
cor_US_v15 <- cor(sdi_data$SDI_US, sdi_data$SDI, use = "complete.obs")
cor_US_v20 <- cor(sdi_data$SDI_US, sdi_data$SDI_v2.0, use = "complete.obs")

correlations <- tibble(
  comparison = c(
    "SDI_old vs SDI (v1.5)",
    "SDI_old vs SDI_v2.0",
    "SDI (v1.5) vs SDI_v2.0",
    "SDI_US vs SDI (v1.5)",
    "SDI_US vs SDI_v2.0"
  ),
  correlation = round(c(cor_old_v15, cor_old_v20, cor_v15_v20, cor_US_v15, cor_US_v20), 4),
  n_obs = c(
    sum(!is.na(sdi_data$SDI_old) & !is.na(sdi_data$SDI)),
    sum(!is.na(sdi_data$SDI_old) & !is.na(sdi_data$SDI_v2.0)),
    sum(!is.na(sdi_data$SDI) & !is.na(sdi_data$SDI_v2.0)),
    sum(!is.na(sdi_data$SDI_US) & !is.na(sdi_data$SDI)),
    sum(!is.na(sdi_data$SDI_US) & !is.na(sdi_data$SDI_v2.0))
  )
)

print(correlations)

# Export
write_csv(correlations, file.path(output_path, "SDI_versions_correlations.csv"))
cat("\n✅ Correlations saved\n\n")

# ==============================================================================
# DIFFERENCES ANALYSIS (v1.5 vs v2.0)
# ==============================================================================

cat("=== DIFFERENCES ANALYSIS: SDI v1.5 vs v2.0 ===\n\n")

differences <- sdi_data %>%
  filter(!is.na(SDI) & !is.na(SDI_v2.0)) %>%
  mutate(
    diff_absolute = SDI_v2.0 - SDI,
    diff_relative = (SDI_v2.0 - SDI) / SDI * 100,
    change_direction = case_when(
      diff_absolute > 0.01 ~ "Increase",
      diff_absolute < -0.01 ~ "Decrease",
      TRUE ~ "Stable"
    )
  )

cat("Summary of differences (v2.0 - v1.5):\n")
cat("  Mean absolute difference:", round(mean(differences$diff_absolute), 4), "\n")
cat("  Median absolute difference:", round(median(differences$diff_absolute), 4), "\n")
cat("  SD of differences:", round(sd(differences$diff_absolute), 4), "\n")
cat("  Max increase:", round(max(differences$diff_absolute), 4), "\n")
cat("  Max decrease:", round(min(differences$diff_absolute), 4), "\n\n")

cat("Direction of changes:\n")
table(differences$change_direction) %>% print()

# Top 10 countries with largest increases
cat("\n\nTop 10 countries with LARGEST INCREASES (v2.0 > v1.5):\n")
top_increases <- differences %>%
  filter(year == 2020) %>%
  arrange(desc(diff_absolute)) %>%
  head(10) %>%
  select(iso3, pais, year, SDI, SDI_v2.0, diff_absolute, diff_relative)
print(top_increases)

# Top 10 countries with largest decreases
cat("\n\nTop 10 countries with LARGEST DECREASES (v2.0 < v1.5):\n")
top_decreases <- differences %>%
  filter(year == 2020) %>%
  arrange(diff_absolute) %>%
  head(10) %>%
  select(iso3, pais, year, SDI, SDI_v2.0, diff_absolute, diff_relative)
print(top_decreases)

# Export
write_csv(differences, file.path(output_path, "SDI_v15_vs_v20_differences.csv"))
cat("\n✅ Differences analysis saved\n\n")

# ==============================================================================
# TIME SERIES COMPARISON (EXAMPLE COUNTRIES)
# ==============================================================================

cat("=== TIME SERIES COMPARISON (SELECTED COUNTRIES) ===\n\n")

example_countries <- c("USA", "CHN", "BRA", "DEU", "IND", "MEX")

time_series_data <- sdi_data %>%
  filter(iso3 %in% example_countries) %>%
  select(pais, iso3, year, SDI_old, SDI, SDI_v2.0, SDI_US) %>%
  arrange(iso3, year)

# Export
write_csv(time_series_data, file.path(output_path, "SDI_versions_time_series_examples.csv"))
cat("✅ Time series for", length(example_countries), "countries saved\n\n")

# ==============================================================================
# SCALING ANALYSIS (SDI_US vs normalized versions)
# ==============================================================================

cat("=== SCALING ANALYSIS: SDI_US vs Normalized Versions ===\n\n")

scaling_comparison <- sdi_data %>%
  filter(!is.na(SDI_US) & !is.na(SDI)) %>%
  mutate(
    ratio_US_to_v15 = SDI_US / SDI,
    ratio_US_to_v20 = SDI_US / SDI_v2.0
  ) %>%
  summarise(
    mean_US = mean(SDI_US, na.rm = TRUE),
    mean_v15 = mean(SDI, na.rm = TRUE),
    mean_v20 = mean(SDI_v2.0, na.rm = TRUE),
    mean_ratio_US_v15 = mean(ratio_US_to_v15, na.rm = TRUE),
    mean_ratio_US_v20 = mean(ratio_US_to_v20, na.rm = TRUE),
    sd_US = sd(SDI_US, na.rm = TRUE),
    sd_v15 = sd(SDI, na.rm = TRUE),
    sd_v20 = sd(SDI_v2.0, na.rm = TRUE)
  )

print(scaling_comparison)

# Export
write_csv(scaling_comparison, file.path(output_path, "SDI_US_scaling_analysis.csv"))
cat("\n✅ Scaling analysis saved\n\n")

# ==============================================================================
# GENERATE SUMMARY REPORT
# ==============================================================================

cat("=== GENERATING SUMMARY REPORT ===\n\n")

summary_report <- paste0(
  "# SDI VERSIONS SYSTEMATIC COMPARISON\n",
  "**Generated:** ", Sys.Date(), "\n\n",
  "## Coverage Summary\n\n",
  "| Version | Obs | Countries | Years | Mean | Range |\n",
  "|---------|-----|-----------|-------|------|-------|\n",
  sprintf("| SDI_old | %d | %d | %d-%d | %.3f | [%.3f, %.3f] |\n",
          coverage$observations[1], coverage$countries[1], coverage$year_min[1],
          coverage$year_max[1], coverage$mean_value[1], coverage$min_value[1], coverage$max_value[1]),
  sprintf("| SDI (v1.5) | %d | %d | %d-%d | %.3f | [%.3f, %.3f] |\n",
          coverage$observations[2], coverage$countries[2], coverage$year_min[2],
          coverage$year_max[2], coverage$mean_value[2], coverage$min_value[2], coverage$max_value[2]),
  sprintf("| SDI_v2.0 | %d | %d | %d-%d | %.3f | [%.3f, %.3f] |\n",
          coverage$observations[3], coverage$countries[3], coverage$year_min[3],
          coverage$year_max[3], coverage$mean_value[3], coverage$min_value[3], coverage$max_value[3]),
  sprintf("| SDI_US | %d | %d | %d-%d | %.3f | [%.2f, %.2f] |\n\n",
          coverage$observations[4], coverage$countries[4], coverage$year_min[4],
          coverage$year_max[4], coverage$mean_value[4], coverage$min_value[4], coverage$max_value[4]),
  "## Key Findings\n\n",
  sprintf("- **SDI_old vs SDI (v1.5):** Correlation = %.4f (nearly identical)\n", cor_old_v15),
  sprintf("- **SDI (v1.5) vs SDI_v2.0:** Correlation = %.4f\n", cor_v15_v20),
  sprintf("- **Mean difference (v2.0 - v1.5):** %.4f\n", mean(differences$diff_absolute)),
  sprintf("- **Countries with data:** SDI_US has %d more countries than v2.0\n\n",
          coverage$countries[4] - coverage$countries[3]),
  "## Recommendations\n\n",
  "1. **SDI_old**: Obsolete, functionally identical to SDI v1.5 → **REMOVE**\n",
  "2. **SDI (v1.5)**: Current standard → **KEEP**\n",
  "3. **SDI_v2.0**: Latest version with CH/ESR adjustments → **KEEP**\n",
  "4. **SDI_US**: Unscaled version, different scale → **REMOVE** (or document separately)\n\n",
  "## Files Generated\n\n",
  "- SDI_versions_coverage.csv\n",
  "- SDI_versions_by_country.csv\n",
  "- SDI_versions_correlations.csv\n",
  "- SDI_v15_vs_v20_differences.csv\n",
  "- SDI_versions_time_series_examples.csv\n",
  "- SDI_US_scaling_analysis.csv\n"
)

writeLines(summary_report, file.path(output_path, "SDI_VERSIONS_COMPARISON_REPORT.md"))
cat("✅ Summary report saved\n\n")

# ==============================================================================
# DONE
# ==============================================================================

cat("=== ✅ SYSTEMATIC COMPARISON COMPLETE ===\n\n")
cat("All analysis files saved in:", output_path, "\n")
cat("\nNext step: Review findings and create methodological documentation\n")
