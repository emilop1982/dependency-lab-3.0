# ==============================================================================
# SCRIPT: 05_integrate_SRO_with_MACRODATABASE.R
# PURPOSE: Integrate SRO data with MACRODATABASE V9 to create V10
# AUTHOR: Dependency Lab 3.0
# DATE: 2026-03-30
# ==============================================================================

# Load libraries
library(tidyverse)
library(here)

# Set working directory
setwd(here::here())

# Define paths
sro_path <- "Data/processed/SRO"
macro_path <- "Data/processed/MACRODATABASE_V9"
output_path <- "Data/processed/MACRODATABASE_V10"

# Create output directory
if (!dir.exists(output_path)) {
  dir.create(output_path, recursive = TRUE)
}

cat("=== INTEGRATING SRO DATA WITH MACRODATABASE V9 ===\n\n")

# ==============================================================================
# LOAD MACRODATABASE V9
# ==============================================================================

cat("Loading MACRODATABASE V9...\n")

macro_v9 <- read_csv(
  file.path(macro_path, "MACRODATABASE_V9_OFFICIAL.csv"),
  show_col_types = FALSE
)

cat("  ✅ MACRODATABASE V9 loaded\n")
cat("    ", nrow(macro_v9), "observations\n")
cat("    ", n_distinct(macro_v9$iso3), "countries\n")
cat("    ", ncol(macro_v9), "variables\n")
cat("    Years:", min(macro_v9$year, na.rm = TRUE), "-",
    max(macro_v9$year, na.rm = TRUE), "\n\n")

# ==============================================================================
# LOAD SRO DATA
# ==============================================================================

cat("Loading SRO consolidated data...\n")

sro_wide <- read_csv(
  file.path(sro_path, "SRO_ALL_wide.csv"),
  show_col_types = FALSE
)

cat("  ✅ SRO data loaded\n")
cat("    ", nrow(sro_wide), "observations\n")
cat("    ", n_distinct(sro_wide$iso3), "countries:",
    paste(unique(sro_wide$iso3), collapse = ", "), "\n")
cat("    ", ncol(sro_wide), "variables (including SRO indicators)\n")
cat("    Years:", min(sro_wide$year, na.rm = TRUE), "-",
    max(sro_wide$year, na.rm = TRUE), "\n\n")

# ==============================================================================
# IDENTIFY OVERLAP
# ==============================================================================

cat("=== ANALYZING COUNTRY OVERLAP ===\n")

macro_countries <- unique(macro_v9$iso3)
sro_countries <- unique(sro_wide$iso3)

countries_in_both <- intersect(macro_countries, sro_countries)
countries_only_macro <- setdiff(macro_countries, sro_countries)
countries_only_sro <- setdiff(sro_countries, macro_countries)

cat("\nCountries in both databases:", length(countries_in_both), "\n")
if (length(countries_in_both) > 0) {
  cat("  →", paste(countries_in_both, collapse = ", "), "\n")
}

cat("\nCountries only in MACRODATABASE V9:", length(countries_only_macro), "\n")
cat("  → These will keep their existing SDI/SMC data\n")

cat("\nCountries only in SRO (NEW COUNTRIES):", length(countries_only_sro), "\n")
if (length(countries_only_sro) > 0) {
  cat("  → These will be ADDED to V10:", paste(countries_only_sro, collapse = ", "), "\n")
}

# ==============================================================================
# PREPARE SRO DATA FOR INTEGRATION
# ==============================================================================

cat("\n=== PREPARING SRO DATA FOR INTEGRATION ===\n")

# Remove 'country' column from sro_wide (keep only iso3, year, and variables)
sro_for_merge <- sro_wide %>%
  select(-country)

# Prefix all SRO variable names (except iso3 and year) with "SRO_"
sro_columns <- colnames(sro_for_merge)
sro_columns <- sro_columns[!sro_columns %in% c("iso3", "year")]

cat("Renaming", length(sro_columns), "SRO variables with 'SRO_' prefix...\n")

sro_for_merge <- sro_for_merge %>%
  rename_with(
    ~ paste0("SRO_", .x),
    .cols = all_of(sro_columns)
  )

cat("  ✅ SRO variables prefixed\n")
cat("    Example:", head(grep("^SRO_", colnames(sro_for_merge), value = TRUE), 3), "\n")

# ==============================================================================
# MERGE STRATEGY
# ==============================================================================

cat("\n=== MERGE STRATEGY ===\n")
cat("1. For MYS (Malaysia): Left join MACRODATABASE V9 with SRO data\n")
cat("2. For VNM, IDN: Add as new countries (no existing SDI/SMC data)\n")
cat("3. For other countries: Keep MACRODATABASE V9 as-is\n\n")

# ==============================================================================
# EXECUTE MERGE
# ==============================================================================

cat("=== EXECUTING MERGE ===\n")

# Perform left join: keep all MACRODATABASE V9 rows, add SRO data where available
macro_v10 <- macro_v9 %>%
  left_join(
    sro_for_merge,
    by = c("iso3", "year")
  )

cat("  ✅ Merged existing countries with SRO data\n")
cat("    MACRODATABASE V9 + SRO columns:", ncol(macro_v10), "variables\n")

# Add new SRO-only countries (VNM, IDN)
new_countries_data <- sro_for_merge %>%
  filter(iso3 %in% countries_only_sro) %>%
  # Add minimal required columns from MACRODATABASE structure
  mutate(
    pais = case_when(
      iso3 == "VNM" ~ "Vietnam",
      iso3 == "IDN" ~ "Indonesia",
      TRUE ~ iso3
    )
  ) %>%
  select(pais, iso3, year, everything())

# Add placeholder columns for existing MACRO variables (will be NA)
# Preserve column types from macro_v9
existing_macro_vars <- setdiff(colnames(macro_v9), c("pais", "iso3", "year"))
for (var in existing_macro_vars) {
  if (!var %in% colnames(new_countries_data)) {
    # Match the type from macro_v9
    col_type <- class(macro_v9[[var]])[1]
    new_countries_data[[var]] <- switch(col_type,
      "character" = NA_character_,
      "numeric" = NA_real_,
      "integer" = NA_integer_,
      "logical" = NA,
      NA_real_  # default
    )
  }
}

# Reorder columns to match macro_v10
new_countries_data <- new_countries_data %>%
  select(all_of(colnames(macro_v10)))

# Combine everything
macro_v10_complete <- bind_rows(
  macro_v10,
  new_countries_data
) %>%
  arrange(iso3, year)

cat("  ✅ Added new countries:", paste(countries_only_sro, collapse = ", "), "\n")

# ==============================================================================
# SUMMARY OF V10
# ==============================================================================

cat("\n=== MACRODATABASE V10 SUMMARY ===\n")

cat("Total observations:", nrow(macro_v10_complete), "\n")
cat("Total countries:", n_distinct(macro_v10_complete$iso3), "\n")
cat("  - Original V9 countries:", length(macro_countries), "\n")
cat("  - New SRO countries:", length(countries_only_sro), "\n")
cat("Total variables:", ncol(macro_v10_complete), "\n")
cat("  - Original V9 variables:", ncol(macro_v9), "\n")
cat("  - New SRO variables:", ncol(macro_v10_complete) - ncol(macro_v9), "\n")
cat("Year range:", min(macro_v10_complete$year, na.rm = TRUE), "-",
    max(macro_v10_complete$year, na.rm = TRUE), "\n")

# Check SRO data availability by country
cat("\n=== SRO DATA COVERAGE IN V10 ===\n")

sro_coverage <- macro_v10_complete %>%
  group_by(iso3, pais) %>%
  summarise(
    years = n(),
    sro_vars_available = sum(!is.na(SRO_L1_FoodSov_AgriEmployment) |
                             !is.na(SRO_L1_Health_LifeExpectancy)),
    .groups = "drop"
  ) %>%
  filter(sro_vars_available > 0) %>%
  arrange(desc(sro_vars_available))

cat("Countries with SRO data:\n")
print(sro_coverage)

# ==============================================================================
# EXPORT MACRODATABASE V10
# ==============================================================================

cat("\n=== EXPORTING MACRODATABASE V10 ===\n")

output_file <- file.path(output_path, "MACRODATABASE_V10_with_SRO.csv")
write_csv(macro_v10_complete, output_file)
cat("✅ Exported:", output_file, "\n")
cat("   ", nrow(macro_v10_complete), "rows x", ncol(macro_v10_complete), "columns\n")

# Export metadata about new variables
sro_variables_list <- grep("^SRO_", colnames(macro_v10_complete), value = TRUE)

metadata <- tibble(
  variable_name = sro_variables_list,
  source = "SRO",
  countries_with_data = "VNM, IDN, MYS",
  coverage = "1960-2024"
)

metadata_file <- file.path(output_path, "MACRODATABASE_V10_SRO_variables_metadata.csv")
write_csv(metadata, metadata_file)
cat("✅ Metadata:", metadata_file, "\n")
cat("   ", nrow(metadata), "new SRO variables documented\n")

# Export summary comparison V9 vs V10
comparison <- tibble(
  metric = c("Total observations", "Total countries", "Total variables",
             "Year range", "SRO countries"),
  v9 = c(nrow(macro_v9), n_distinct(macro_v9$iso3), ncol(macro_v9),
         paste(range(macro_v9$year, na.rm = TRUE), collapse = "-"), "0 (MYS partial)"),
  v10 = c(nrow(macro_v10_complete), n_distinct(macro_v10_complete$iso3),
          ncol(macro_v10_complete),
          paste(range(macro_v10_complete$year, na.rm = TRUE), collapse = "-"),
          "3 (VNM, IDN, MYS)")
)

comparison_file <- file.path(output_path, "V9_vs_V10_comparison.csv")
write_csv(comparison, comparison_file)
cat("✅ Comparison:", comparison_file, "\n")

# ==============================================================================
# DONE
# ==============================================================================

cat("\n=== ✅ INTEGRATION COMPLETE ===\n")
cat("\nMACRODATABASE V10 successfully created with SRO data integrated!\n")
cat("\nKey changes:\n")
cat("  • Added", length(countries_only_sro), "new countries (Vietnam, Indonesia)\n")
cat("  • Added", length(sro_variables_list), "SRO variables\n")
cat("  • Enhanced Malaysia (MYS) with full SRO data\n")
cat("\nNext steps:\n")
cat("  • Calculate SRO dimensional indices (D1-D4)\n")
cat("  • Create backend API endpoints\n")
cat("  • Integrate with frontend dashboard\n")
