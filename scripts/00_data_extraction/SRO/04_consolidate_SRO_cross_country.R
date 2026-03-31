# ==============================================================================
# SCRIPT: 04_consolidate_SRO_cross_country.R
# PURPOSE: Consolidate cleaned SRO data from Vietnam, Indonesia, Malaysia
# AUTHOR: Dependency Lab 3.0
# DATE: 2026-03-30
# ==============================================================================

# Load libraries
library(tidyverse)
library(here)

# Set working directory
setwd(here::here())

# Define paths
processed_path <- "Data/processed/SRO"

cat("=== CONSOLIDATING SRO DATA - CROSS-COUNTRY ===\n\n")

# ==============================================================================
# LOAD CLEANED DATA
# ==============================================================================

cat("Loading cleaned country data...\n")

# Load long format data
vietnam_long <- read_csv(file.path(processed_path, "Vietnam_SRO_long.csv"),
                         show_col_types = FALSE)
indonesia_long <- read_csv(file.path(processed_path, "Indonesia_SRO_long.csv"),
                           show_col_types = FALSE)
malaysia_long <- read_csv(file.path(processed_path, "Malaysia_SRO_long.csv"),
                          show_col_types = FALSE)

cat("  ✅ Vietnam:   ", nrow(vietnam_long), "observations\n")
cat("  ✅ Indonesia: ", nrow(indonesia_long), "observations\n")
cat("  ✅ Malaysia:  ", nrow(malaysia_long), "observations\n\n")

# ==============================================================================
# COMBINE ALL COUNTRIES
# ==============================================================================

cat("=== COMBINING DATASETS ===\n")

# Combine all long format data
sro_all_long <- bind_rows(
  vietnam_long,
  indonesia_long,
  malaysia_long
)

cat("Total observations:", nrow(sro_all_long), "\n")
cat("Countries:", n_distinct(sro_all_long$iso3),
    paste0("(", paste(unique(sro_all_long$iso3), collapse = ", "), ")"), "\n")
cat("Total unique variables:", n_distinct(sro_all_long$variable), "\n")
cat("Year range:", min(sro_all_long$year), "-", max(sro_all_long$year), "\n")

# ==============================================================================
# HARMONIZE VARIABLE NAMES ACROSS COUNTRIES
# ==============================================================================

cat("\n=== HARMONIZING VARIABLE NAMES ===\n")

# Indonesia has very detailed sheet-level names (e.g., "D3_Education_mys")
# Vietnam and Malaysia have simpler names (e.g., "D3_Edu_MeanYrsSchooling")
# We need to create a mapping for common variables

# Create a mapping for harmonization
variable_mapping <- sro_all_long %>%
  distinct(country, variable) %>%
  arrange(country, variable)

cat("Variables by country:\n")
cat("  Vietnam:  ", n_distinct(vietnam_long$variable), "variables\n")
cat("  Indonesia:", n_distinct(indonesia_long$variable), "variables\n")
cat("  Malaysia: ", n_distinct(malaysia_long$variable), "variables\n")

# Indonesia has 171 variables (very granular)
# Vietnam has 27 variables
# Malaysia has 27 variables
# Total unique: much less due to overlap

# ==============================================================================
# IDENTIFY COMMON VARIABLES (for comparative analysis)
# ==============================================================================

cat("\n=== IDENTIFYING COMMON VARIABLES ===\n")

# Count how many countries have each variable
variable_coverage <- sro_all_long %>%
  distinct(country, variable) %>%
  count(variable, name = "n_countries") %>%
  arrange(desc(n_countries), variable)

cat("\nVariables available in all 3 countries:\n")
common_vars_all3 <- variable_coverage %>%
  filter(n_countries == 3) %>%
  pull(variable)

if (length(common_vars_all3) > 0) {
  cat("  Found:", length(common_vars_all3), "variables\n")
  cat("  Examples:", paste(head(common_vars_all3, 5), collapse = ", "), "\n")
} else {
  cat("  None (expected due to naming differences between Indonesia and others)\n")
}

cat("\nVariables available in 2 countries:\n")
common_vars_2 <- variable_coverage %>%
  filter(n_countries == 2) %>%
  pull(variable)
cat("  Found:", length(common_vars_2), "variables\n")

cat("\nVariables unique to 1 country:\n")
unique_vars <- variable_coverage %>%
  filter(n_countries == 1) %>%
  pull(variable)
cat("  Found:", length(unique_vars), "variables\n")
cat("  - Unique to Indonesia:",
    sum(unique_vars %in% indonesia_long$variable), "variables (granular WDI codes)\n")

# ==============================================================================
# CREATE STANDARDIZED VARIABLE TAXONOMY
# ==============================================================================

cat("\n=== CREATING STANDARDIZED TAXONOMY ===\n")

# Add SRO dimension and subdimension categorization
# NOTE: Changed from "levels" to "dimensions" (D1-D4) as these are analytical dimensions, not hierarchical levels
sro_all_long <- sro_all_long %>%
  mutate(
    sro_dimension = case_when(
      str_detect(variable, "^D1_|^L1_") ~ "D1_Material_Foundations",
      str_detect(variable, "^D2_|^L2_") ~ "D2_Transformation_Capacity",
      str_detect(variable, "^D3_|^L3_") ~ "D3_Human_Capital",
      str_detect(variable, "^D4_|^L4_") ~ "D4_Social_Cohesion",
      str_detect(variable, "^Sup_") ~ "Supplementary",
      TRUE ~ "Other"
    ),
    subdimension = case_when(
      str_detect(variable, "FoodSov|AgriEmp|SSR|SelfSuff|Arbl") ~ "Food_Sovereignty",
      str_detect(variable, "Health|LifeExp|Mortality|Hospital") ~ "Health",
      str_detect(variable, "Water|Sanit|Drinking") ~ "Water_Sanitation",
      str_detect(variable, "Digital|Internet|Broadband|Mobile") ~ "Digital_Infrastructure",
      str_detect(variable, "Energy|Elec|Renewable") ~ "Energy",
      str_detect(variable, "Transport|LPI|Rail|GFCF") ~ "Transport_Logistics",
      str_detect(variable, "Demo|Population|Dependency|Fertility") ~ "Demographics",
      str_detect(variable, "Edu|Education|Schooling|Enrollment|Literacy") ~ "Education",
      str_detect(variable, "Innov|Innovation|RandD|Patent|Tech") ~ "Innovation",
      str_detect(variable, "Ineq|Inequality|Gini|Poverty") ~ "Inequality",
      str_detect(variable, "Labor|Employment|Informal|Vulnerable") ~ "Labor_Market",
      str_detect(variable, "Urban|Slum|Housing") ~ "Urbanization",
      str_detect(variable, "Environment|PM25|CO2|Emissions") ~ "Environment",
      str_detect(variable, "Gender|FLFP|Parliament") ~ "Gender",
      str_detect(variable, "Migration|Remittances") ~ "Migration",
      TRUE ~ "Other"
    )
  )

# Summary by SRO dimension
summary_by_dimension <- sro_all_long %>%
  group_by(sro_dimension, subdimension) %>%
  summarise(
    n_variables = n_distinct(variable),
    n_obs = n(),
    n_countries = n_distinct(country),
    .groups = "drop"
  ) %>%
  arrange(sro_dimension, subdimension)

print(summary_by_dimension)

# ==============================================================================
# DATA COMPLETENESS ANALYSIS (1995-2023)
# ==============================================================================

cat("\n=== DATA COMPLETENESS ANALYSIS (1995-2023) ===\n")

target_years <- 1995:2023
n_target_years <- length(target_years)

completeness <- sro_all_long %>%
  filter(year >= 1995, year <= 2023) %>%
  group_by(country, variable, sro_dimension, subdimension) %>%
  summarise(
    years_available = n(),
    completeness_pct = round(100 * n() / n_target_years, 1),
    year_min = min(year),
    year_max = max(year),
    mean_value = mean(value, na.rm = TRUE),
    .groups = "drop"
  ) %>%
  arrange(country, sro_dimension, subdimension, desc(completeness_pct))

cat("Completeness summary:\n")
cat("  High completeness (≥80%):",
    sum(completeness$completeness_pct >= 80), "variable-country pairs\n")
cat("  Medium completeness (50-79%):",
    sum(completeness$completeness_pct >= 50 & completeness$completeness_pct < 80),
    "variable-country pairs\n")
cat("  Low completeness (<50%):",
    sum(completeness$completeness_pct < 50), "variable-country pairs\n")

# ==============================================================================
# EXPORT CONSOLIDATED DATA
# ==============================================================================

cat("\n=== EXPORTING CONSOLIDATED DATA ===\n")

# Export long format (all countries, all variables)
output_long <- file.path(processed_path, "SRO_ALL_long.csv")
write_csv(sro_all_long, output_long)
cat("✅ Long format (all data):", output_long, "\n")
cat("   ", nrow(sro_all_long), "rows x", ncol(sro_all_long), "columns\n")

# Export completeness analysis
output_completeness <- file.path(processed_path, "SRO_completeness_analysis.csv")
write_csv(completeness, output_completeness)
cat("✅ Completeness analysis:", output_completeness, "\n")

# Export variable coverage matrix
output_coverage <- file.path(processed_path, "SRO_variable_coverage.csv")
write_csv(variable_coverage, output_coverage)
cat("✅ Variable coverage:", output_coverage, "\n")

# Export dimension summary
output_summary <- file.path(processed_path, "SRO_dimension_summary.csv")
write_csv(summary_by_dimension, output_summary)
cat("✅ Dimension summary:", output_summary, "\n")

# ==============================================================================
# CREATE WIDE FORMAT (for MACRODATABASE integration)
# ==============================================================================

cat("\n=== CREATING WIDE FORMAT ===\n")

# Due to different variable naming across countries, we'll keep them separate
# but create a consistent structure

sro_wide <- sro_all_long %>%
  select(country, iso3, year, variable, value) %>%
  pivot_wider(
    id_cols = c(country, iso3, year),
    names_from = variable,
    values_from = value
  ) %>%
  arrange(country, year)

output_wide <- file.path(processed_path, "SRO_ALL_wide.csv")
write_csv(sro_wide, output_wide)
cat("✅ Wide format:", output_wide, "\n")
cat("   ", nrow(sro_wide), "rows (country-years) x", ncol(sro_wide), "columns\n")

# ==============================================================================
# SUMMARY STATISTICS BY COUNTRY AND SRO DIMENSION
# ==============================================================================

cat("\n=== SUMMARY BY COUNTRY AND SRO DIMENSION ===\n")

country_dimension_summary <- sro_all_long %>%
  filter(year >= 1995, year <= 2023) %>%
  group_by(country, sro_dimension) %>%
  summarise(
    n_variables = n_distinct(variable),
    n_observations = n(),
    subdimensions = paste(unique(subdimension), collapse = ", "),
    .groups = "drop"
  ) %>%
  arrange(country, sro_dimension)

print(country_dimension_summary)

# ==============================================================================
# KEY COMPARATIVE VARIABLES (present in all countries)
# ==============================================================================

cat("\n=== EXTRACTING KEY COMPARATIVE INDICATORS ===\n")

# Key variables that exist across countries (using dimension mapping)
key_dimensions <- c(
  "Health", "Education", "Digital_Infrastructure", "Energy",
  "Transport_Logistics", "Labor_Market", "Urbanization"
)

sro_key_indicators <- sro_all_long %>%
  filter(
    year >= 1995,
    subdimension %in% key_dimensions,
    !is.na(value)
  ) %>%
  select(country, iso3, year, sro_dimension, subdimension, variable, value)

output_key <- file.path(processed_path, "SRO_key_indicators.csv")
write_csv(sro_key_indicators, output_key)
cat("✅ Key comparative indicators:", output_key, "\n")
cat("   ", n_distinct(sro_key_indicators$variable), "variables across",
    n_distinct(sro_key_indicators$subdimension), "subdimensions\n")
cat("   ", nrow(sro_key_indicators), "observations (1995-2023)\n")

# ==============================================================================
# DONE
# ==============================================================================

cat("\n=== ✅ SRO CROSS-COUNTRY CONSOLIDATION COMPLETE ===\n")
cat("\nOutput files created in:", processed_path, "\n")
cat("  1. SRO_ALL_long.csv              : All countries, all variables (long format)\n")
cat("  2. SRO_ALL_wide.csv              : All countries, all variables (wide format)\n")
cat("  3. SRO_completeness_analysis.csv : Data completeness by variable-country\n")
cat("  4. SRO_variable_coverage.csv     : Variable availability across countries\n")
cat("  5. SRO_dimension_summary.csv     : Summary by SRO dimension and subdimension\n")
cat("  6. SRO_key_indicators.csv        : Key comparable indicators (1995-2023)\n")
cat("\nNext steps:\n")
cat("  - Create SRO index aggregation at dimensions (D1-D4) using PCA/composite methods\n")
cat("  - Integrate with MACRODATABASE V9 to create V10\n")
cat("  - Build backend API endpoints\n")
cat("  - Connect to frontend dashboard\n")
