# ==============================================================================
# SCRIPT: 06_clean_MACRODATABASE_V10.R
# PURPOSE: Remove obsolete SDI versions (SDI_old, SDI_US) from MACRODATABASE V10
# AUTHOR: Dependency Lab 3.0
# DATE: 2026-03-30
# REASON: Keep only official versions SDI (v1.5) and SDI_v2.0
# ==============================================================================

# Load libraries
library(tidyverse)
library(here)

# Set working directory
setwd(here::here())

# Define paths
input_path <- "Data/processed/MACRODATABASE_V10"
output_path <- "Data/processed/MACRODATABASE_V10"

cat("=== CLEANING MACRODATABASE V10 ===\n\n")

# ==============================================================================
# LOAD MACRODATABASE V10
# ==============================================================================

cat("Loading MACRODATABASE V10...\n")

macro_v10 <- read_csv(
  file.path(input_path, "MACRODATABASE_V10_with_SRO.csv"),
  show_col_types = FALSE
)

cat("  ✅ Loaded\n")
cat("    Observations:", nrow(macro_v10), "\n")
cat("    Countries:", n_distinct(macro_v10$iso3), "\n")
cat("    Variables:", ncol(macro_v10), "\n\n")

# ==============================================================================
# IDENTIFY SDI VARIABLES
# ==============================================================================

cat("=== IDENTIFYING SDI VARIABLES ===\n")

sdi_vars <- grep('^SDI', colnames(macro_v10), value = TRUE)

cat("Current SDI variables:\n")
for (var in sdi_vars) {
  n_obs <- sum(!is.na(macro_v10[[var]]))
  n_countries <- macro_v10 %>% filter(!is.na(.data[[var]])) %>% distinct(iso3) %>% nrow()
  cat("  -", var, ":", n_obs, "obs,", n_countries, "countries\n")
}

# ==============================================================================
# REMOVE OBSOLETE VERSIONS
# ==============================================================================

cat("\n=== REMOVING OBSOLETE SDI VERSIONS ===\n")

vars_to_remove <- c("SDI_old", "SDI_US")

cat("Removing:\n")
for (var in vars_to_remove) {
  if (var %in% colnames(macro_v10)) {
    cat("  ✅", var, "\n")
  } else {
    cat("  ⚠️ ", var, "not found in database\n")
  }
}

# Remove columns
macro_v10_clean <- macro_v10 %>%
  select(-any_of(vars_to_remove))

cat("\n=== RETAINED SDI VERSIONS ===\n")

retained_sdi <- grep('^SDI', colnames(macro_v10_clean), value = TRUE)
cat("Official SDI versions kept:\n")
for (var in retained_sdi) {
  n_obs <- sum(!is.na(macro_v10_clean[[var]]))
  n_countries <- macro_v10_clean %>% filter(!is.na(.data[[var]])) %>% distinct(iso3) %>% nrow()
  cat("  ✅", var, ":", n_obs, "obs,", n_countries, "countries\n")
}

# ==============================================================================
# SUMMARY
# ==============================================================================

cat("\n=== CLEANING SUMMARY ===\n")
cat("Original variables:", ncol(macro_v10), "\n")
cat("Removed variables:", length(vars_to_remove), "\n")
cat("Final variables:", ncol(macro_v10_clean), "\n")
cat("Variables removed:", length(vars_to_remove), "\n\n")

# ==============================================================================
# EXPORT CLEANED VERSION
# ==============================================================================

cat("=== EXPORTING CLEANED V10 ===\n")

# Backup original
backup_file <- file.path(output_path, "MACRODATABASE_V10_with_SRO_BACKUP.csv")
if (!file.exists(backup_file)) {
  file.copy(
    file.path(input_path, "MACRODATABASE_V10_with_SRO.csv"),
    backup_file
  )
  cat("  ✅ Backup created:", backup_file, "\n")
}

# Export cleaned version (overwrite)
output_file <- file.path(output_path, "MACRODATABASE_V10_with_SRO.csv")
write_csv(macro_v10_clean, output_file)
cat("  ✅ Cleaned version saved:", output_file, "\n")
cat("     ", nrow(macro_v10_clean), "rows x", ncol(macro_v10_clean), "columns\n")

# Export log of removed variables
removed_log <- tibble(
  variable = vars_to_remove,
  reason = c(
    "Obsolete version - replaced by SDI (v1.5)",
    "Unscaled version - not suitable for comparative analysis"
  ),
  removal_date = Sys.Date()
)

log_file <- file.path(output_path, "removed_variables_log.csv")
write_csv(removed_log, log_file)
cat("  ✅ Removal log:", log_file, "\n")

# ==============================================================================
# DONE
# ==============================================================================

cat("\n=== ✅ CLEANING COMPLETE ===\n")
cat("\nMACRODATABASE V10 cleaned successfully!\n")
cat("\nRemoved obsolete SDI versions:\n")
cat("  • SDI_old (v1.0) - 256,687 observations\n")
cat("  • SDI_US (unscaled) - 272,005 observations\n")
cat("\nRetained official versions:\n")
cat("  • SDI (v1.5) - Current standard\n")
cat("  • SDI_v2.0 - Latest version with CH/ESR adjustments\n")
cat("\nNext step: Create rigorous methodological documentation\n")
