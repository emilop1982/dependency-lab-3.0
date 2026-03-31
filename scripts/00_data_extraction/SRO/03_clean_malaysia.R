# ==============================================================================
# SCRIPT: 03_clean_malaysia.R
# PURPOSE: Clean and consolidate SRO data for Malaysia
# AUTHOR: Dependency Lab 3.0
# DATE: 2026-03-30
# ==============================================================================

# Load libraries
library(tidyverse)
library(readxl)
library(here)

# Set working directory
setwd(here::here())

# Define paths
raw_path <- "Data/raw/SRO/Malaysia/ORIGINAL"
output_path <- "Data/processed/SRO"

# Ensure output directory exists
if (!dir.exists(output_path)) {
  dir.create(output_path, recursive = TRUE)
}

cat("=== CLEANING SRO DATA - MALAYSIA ===\n\n")

# ==============================================================================
# FUNCTION: Read and clean single Excel file
# ==============================================================================
read_sro_file <- function(file_path, var_name) {

  tryCatch({
    # Read Excel file (skip first row, use second row as headers)
    df <- read_excel(file_path, skip = 1)

    # Rename columns to standard names
    colnames(df) <- c("year", "value", if(ncol(df) == 3) "unit" else NULL)

    # Clean and transform
    df_clean <- df %>%
      mutate(
        year = as.integer(year),
        value = as.numeric(value),
        variable = var_name,
        country = "Malaysia",
        iso3 = "MYS"
      ) %>%
      select(country, iso3, year, variable, value) %>%
      filter(!is.na(year), !is.na(value))

    return(df_clean)

  }, error = function(e) {
    cat("  ⚠️  Error reading", basename(file_path), ":", e$message, "\n")
    return(NULL)
  })
}

# ==============================================================================
# PROCESS ALL FILES
# ==============================================================================

# Get list of all Excel files
files <- list.files(raw_path, pattern = "\\.xlsx$", full.names = TRUE)

cat("Found", length(files), "Excel files\n\n")

# Initialize list to store all datasets
all_data <- list()

# Process each file
for (file in files) {
  # Extract variable name from filename
  filename <- basename(file)
  # Remove "SRO_" prefix and "_Malaysia.xlsx" suffix
  var_name <- str_remove(filename, "^SRO_") %>%
    str_remove("_Malaysia\\.xlsx$")

  cat("Processing:", var_name, "... ")

  # Read and clean
  data <- read_sro_file(file, var_name)

  if (!is.null(data)) {
    all_data[[var_name]] <- data
    cat("✅ ", nrow(data), "observations\n")
  } else {
    cat("❌ Failed\n")
  }
}

# ==============================================================================
# CONSOLIDATE ALL VARIABLES
# ==============================================================================

cat("\n=== CONSOLIDATING DATA ===\n")

# Combine all datasets
malaysia_sro <- bind_rows(all_data)

cat("Total observations:", nrow(malaysia_sro), "\n")
cat("Variables:", length(unique(malaysia_sro$variable)), "\n")
cat("Year range:", min(malaysia_sro$year), "-", max(malaysia_sro$year), "\n")

# ==============================================================================
# PIVOT TO WIDE FORMAT
# ==============================================================================

cat("\n=== CREATING WIDE FORMAT ===\n")

malaysia_sro_wide <- malaysia_sro %>%
  pivot_wider(
    id_cols = c(country, iso3, year),
    names_from = variable,
    values_from = value
  ) %>%
  arrange(year)

cat("Wide format dimensions:", nrow(malaysia_sro_wide), "rows x", ncol(malaysia_sro_wide), "columns\n")

# ==============================================================================
# VARIABLE MAPPING AND CATEGORIZATION
# ==============================================================================

# Create metadata about variables by level
variable_levels <- malaysia_sro %>%
  distinct(variable) %>%
  mutate(
    level = case_when(
      str_detect(variable, "^L1_") ~ "L1_Material_Foundations",
      str_detect(variable, "^L2_") ~ "L2_Transformation_Capacity",
      str_detect(variable, "^L3_") ~ "L3_Human_Capital",
      str_detect(variable, "^L4_") ~ "L4_Social_Cohesion",
      str_detect(variable, "^Sup_") ~ "Supplementary",
      TRUE ~ "Other"
    ),
    dimension = str_extract(variable, "(?<=^L[1-4]_)[^_]+"),
    dimension = if_else(is.na(dimension),
                        str_extract(variable, "(?<=^Sup_)[^_]+"),
                        dimension)
  ) %>%
  arrange(level, dimension, variable)

# ==============================================================================
# EXPORT RESULTS
# ==============================================================================

cat("\n=== EXPORTING CLEANED DATA ===\n")

# Export long format (all variables stacked)
output_file_long <- file.path(output_path, "Malaysia_SRO_long.csv")
write_csv(malaysia_sro, output_file_long)
cat("✅ Long format:", output_file_long, "\n")

# Export wide format (variables as columns)
output_file_wide <- file.path(output_path, "Malaysia_SRO_wide.csv")
write_csv(malaysia_sro_wide, output_file_wide)
cat("✅ Wide format:", output_file_wide, "\n")

# Export variable metadata
output_file_meta <- file.path(output_path, "Malaysia_SRO_metadata.csv")
write_csv(variable_levels, output_file_meta)
cat("✅ Metadata:", output_file_meta, "\n")

# ==============================================================================
# SUMMARY STATISTICS BY LEVEL
# ==============================================================================

cat("\n=== SUMMARY BY LEVEL ===\n")

summary_by_level <- malaysia_sro %>%
  left_join(variable_levels, by = "variable") %>%
  group_by(level, dimension) %>%
  summarise(
    n_variables = n_distinct(variable),
    n_obs = n(),
    year_min = min(year),
    year_max = max(year),
    .groups = "drop"
  ) %>%
  arrange(level, dimension)

print(summary_by_level)

# ==============================================================================
# DATA COMPLETENESS CHECK
# ==============================================================================

cat("\n=== DATA COMPLETENESS (1995-2023) ===\n")

target_years <- 1995:2023
completeness <- malaysia_sro %>%
  filter(year >= 1995, year <= 2023) %>%
  group_by(variable) %>%
  summarise(
    years_available = n(),
    completeness_pct = round(100 * n() / length(target_years), 1),
    year_min = min(year),
    year_max = max(year),
    .groups = "drop"
  ) %>%
  arrange(desc(completeness_pct))

cat("\nVariables with >80% completeness (1995-2023):\n")
print(completeness %>% filter(completeness_pct >= 80) %>% select(variable, completeness_pct))

cat("\nVariables with <50% completeness:\n")
low_complete <- completeness %>% filter(completeness_pct < 50)
if (nrow(low_complete) > 0) {
  print(low_complete %>% select(variable, completeness_pct, year_min, year_max))
} else {
  cat("  (none)\n")
}

# ==============================================================================
# HIGHLIGHT: Malaysia has Mean Years of Schooling data!
# ==============================================================================

cat("\n=== 🌟 SPECIAL NOTE: MEAN YEARS OF SCHOOLING ===\n")

mys_data <- malaysia_sro %>%
  filter(str_detect(variable, "MeanYrs")) %>%
  filter(year >= 1990)

if (nrow(mys_data) > 0) {
  cat("Malaysia has Mean Years of Schooling data!\n")
  cat("  Coverage:", min(mys_data$year), "-", max(mys_data$year), "\n")
  cat("  Observations:", nrow(mys_data), "\n")
  cat("\nThis variable was missing for Vietnam and needed for L3 analysis.\n")
} else {
  cat("Mean Years of Schooling not found in expected format.\n")
}

# ==============================================================================
# DONE
# ==============================================================================

cat("\n=== ✅ MALAYSIA SRO DATA CLEANING COMPLETE ===\n")
cat("\nOutput files created in:", output_path, "\n")
cat("  - Malaysia_SRO_long.csv   : Long format (", nrow(malaysia_sro), " rows)\n")
cat("  - Malaysia_SRO_wide.csv   : Wide format (", nrow(malaysia_sro_wide), " rows)\n")
cat("  - Malaysia_SRO_metadata.csv : Variable metadata\n")
cat("\nNext step: Integrate with MACRODATABASE V9\n")
