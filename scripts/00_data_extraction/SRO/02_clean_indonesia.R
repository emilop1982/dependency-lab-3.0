# ==============================================================================
# SCRIPT: 02_clean_indonesia.R
# PURPOSE: Clean and consolidate SRO data for Indonesia
# AUTHOR: Dependency Lab 3.0
# DATE: 2026-03-30
# NOTE: Indonesia files have MULTIPLE SHEETS per file (consolidated structure)
# ==============================================================================

# Load libraries
library(tidyverse)
library(readxl)
library(here)

# Set working directory
setwd(here::here())

# Define paths
raw_path <- "Data/raw/SRO/Indonesia/ORIGINAL"
output_path <- "Data/processed/SRO"

# Ensure output directory exists
if (!dir.exists(output_path)) {
  dir.create(output_path, recursive = TRUE)
}

cat("=== CLEANING SRO DATA - INDONESIA ===\n\n")

# ==============================================================================
# FUNCTION: Read single sheet from Excel file
# ==============================================================================
read_sro_sheet <- function(file_path, sheet_name, var_prefix) {

  tryCatch({
    # Read Excel sheet (skip first row)
    df <- read_excel(file_path, sheet = sheet_name, skip = 1)

    # Rename columns
    colnames(df) <- c("year", "value", if(ncol(df) == 3) "unit" else NULL)

    # Create variable name from prefix and sheet name
    var_name <- paste0(var_prefix, "_", sheet_name)

    # Clean and transform
    df_clean <- df %>%
      mutate(
        year = as.integer(year),
        value = as.numeric(value),
        variable = var_name,
        country = "Indonesia",
        iso3 = "IDN"
      ) %>%
      select(country, iso3, year, variable, value) %>%
      filter(!is.na(year), !is.na(value))

    return(df_clean)

  }, error = function(e) {
    cat("    ⚠️  Error reading sheet", sheet_name, ":", e$message, "\n")
    return(NULL)
  })
}

# ==============================================================================
# FUNCTION: Process consolidated Excel file with multiple sheets
# ==============================================================================
process_consolidated_file <- function(file_path, var_prefix) {

  cat("Processing:", basename(file_path), "\n")

  # Get all sheet names
  sheets <- excel_sheets(file_path)
  cat("  Found", length(sheets), "sheets\n")

  # Initialize list
  sheet_data <- list()

  # Process each sheet
  for (sheet in sheets) {
    cat("  - Sheet:", sheet, "... ")
    data <- read_sro_sheet(file_path, sheet, var_prefix)

    if (!is.null(data)) {
      sheet_data[[sheet]] <- data
      cat("✅ ", nrow(data), "obs\n")
    } else {
      cat("❌\n")
    }
  }

  # Combine all sheets from this file
  if (length(sheet_data) > 0) {
    return(bind_rows(sheet_data))
  } else {
    return(NULL)
  }
}

# ==============================================================================
# FUNCTION: Process simple single-variable file
# ==============================================================================
process_simple_file <- function(file_path, var_name) {

  tryCatch({
    df <- read_excel(file_path, skip = 1)
    colnames(df) <- c("year", "value", if(ncol(df) == 3) "unit" else NULL)

    df_clean <- df %>%
      mutate(
        year = as.integer(year),
        value = as.numeric(value),
        variable = var_name,
        country = "Indonesia",
        iso3 = "IDN"
      ) %>%
      select(country, iso3, year, variable, value) %>%
      filter(!is.na(year), !is.na(value))

    return(df_clean)

  }, error = function(e) {
    cat("  ⚠️  Error:", e$message, "\n")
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
  filename <- basename(file)

  # Remove "SRO_" prefix and "_Indonesia.xlsx" suffix
  var_prefix <- str_remove(filename, "^SRO_") %>%
    str_remove("_Indonesia\\.xlsx$")

  # Check if file has multiple sheets (consolidated) or single sheet
  sheets <- excel_sheets(file)

  if (length(sheets) > 1) {
    # Consolidated file with multiple sheets
    data <- process_consolidated_file(file, var_prefix)
  } else {
    # Simple file with single variable
    cat("Processing:", var_prefix, "... ")
    data <- process_simple_file(file, var_prefix)
    if (!is.null(data)) {
      cat("✅ ", nrow(data), "observations\n")
    } else {
      cat("❌ Failed\n")
    }
  }

  if (!is.null(data)) {
    all_data[[var_prefix]] <- data
  }

  cat("\n")
}

# ==============================================================================
# CONSOLIDATE ALL VARIABLES
# ==============================================================================

cat("=== CONSOLIDATING DATA ===\n")

# Combine all datasets
indonesia_sro <- bind_rows(all_data)

cat("Total observations:", nrow(indonesia_sro), "\n")
cat("Variables:", length(unique(indonesia_sro$variable)), "\n")
cat("Year range:", min(indonesia_sro$year), "-", max(indonesia_sro$year), "\n")

# ==============================================================================
# PIVOT TO WIDE FORMAT
# ==============================================================================

cat("\n=== CREATING WIDE FORMAT ===\n")

indonesia_sro_wide <- indonesia_sro %>%
  pivot_wider(
    id_cols = c(country, iso3, year),
    names_from = variable,
    values_from = value
  ) %>%
  arrange(year)

cat("Wide format dimensions:", nrow(indonesia_sro_wide), "rows x", ncol(indonesia_sro_wide), "columns\n")

# ==============================================================================
# VARIABLE MAPPING AND CATEGORIZATION
# ==============================================================================

variable_levels <- indonesia_sro %>%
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

# Export long format
output_file_long <- file.path(output_path, "Indonesia_SRO_long.csv")
write_csv(indonesia_sro, output_file_long)
cat("✅ Long format:", output_file_long, "\n")

# Export wide format
output_file_wide <- file.path(output_path, "Indonesia_SRO_wide.csv")
write_csv(indonesia_sro_wide, output_file_wide)
cat("✅ Wide format:", output_file_wide, "\n")

# Export metadata
output_file_meta <- file.path(output_path, "Indonesia_SRO_metadata.csv")
write_csv(variable_levels, output_file_meta)
cat("✅ Metadata:", output_file_meta, "\n")

# ==============================================================================
# SUMMARY STATISTICS BY LEVEL
# ==============================================================================

cat("\n=== SUMMARY BY LEVEL ===\n")

summary_by_level <- indonesia_sro %>%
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
completeness <- indonesia_sro %>%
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
high_complete <- completeness %>% filter(completeness_pct >= 80)
if (nrow(high_complete) > 0) {
  print(high_complete %>% select(variable, completeness_pct))
} else {
  cat("  (none)\n")
}

cat("\nVariables with <50% completeness:\n")
low_complete <- completeness %>% filter(completeness_pct < 50)
if (nrow(low_complete) > 0) {
  print(low_complete %>% select(variable, completeness_pct, year_min, year_max))
} else {
  cat("  (none)\n")
}

# ==============================================================================
# DONE
# ==============================================================================

cat("\n=== ✅ INDONESIA SRO DATA CLEANING COMPLETE ===\n")
cat("\nOutput files created in:", output_path, "\n")
cat("  - Indonesia_SRO_long.csv   : Long format (", nrow(indonesia_sro), " rows)\n")
cat("  - Indonesia_SRO_wide.csv   : Wide format (", nrow(indonesia_sro_wide), " rows)\n")
cat("  - Indonesia_SRO_metadata.csv : Variable metadata\n")
cat("\nNext step: Integrate with MACRODATABASE V9\n")
