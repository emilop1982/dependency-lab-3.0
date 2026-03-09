# ===================================================================
# PROCESSING 7: GENERATE SDI × SMC DEPENDENCY MATRIX
# ===================================================================
# Purpose: Create 4-quadrant matrix combining SDI v2.0 and SMC
# Quadrants:
#   I: Low SDI, High SMC (Non-Hegemonic Autonomy)
#   II: Low SDI, Low/Variable SMC (Hegemonic Centers)
#   III: High SDI, Low SMC (Subordinate Periphery)
#   IV: High SDI, High SMC (Contested Semi-Periphery)
# ===================================================================

cat("\n╔══════════════════════════════════════════════════════════╗\n")
cat("║  PROCESSING: Generate SDI × SMC Dependency Matrix       ║\n")
cat("╚══════════════════════════════════════════════════════════╝\n\n")

library(dplyr); library(readr)

INPUT_DIR <- "../../data/processed/SDI_v2.0/"
OUTPUT_DIR <- "../../data/processed/SDI_v2.0/"

cat("📥 Loading SDI v2.0 and SMC indices...\n")

sdi_v2 <- read_csv(file.path(INPUT_DIR, "SDI_v2.0_PANEL.csv"), show_col_types = FALSE) %>%
  select(iso3, country, year, SDI_v2)

smc_index <- read_csv(file.path(INPUT_DIR, "SMC_index_panel.csv"), show_col_types = FALSE) %>%
  select(iso3, year, SMC_index)

# ===================================================================
# MERGE SDI × SMC
# ===================================================================

cat("🔗 Merging SDI v2.0 and SMC...\n")

matrix_data <- sdi_v2 %>%
  left_join(smc_index, by = c("iso3", "year")) %>%
  drop_na()

# ===================================================================
# DEFINE QUADRANTS
# ===================================================================

cat("📐 Defining quadrants (median split)...\n")

# Calculate medians
sdi_median <- median(matrix_data$SDI_v2, na.rm = TRUE)
smc_median <- median(matrix_data$SMC_index, na.rm = TRUE)

cat(sprintf("  SDI median: %.3f\n", sdi_median))
cat(sprintf("  SMC median: %.3f\n", smc_median))

# Assign quadrants
matrix_data <- matrix_data %>%
  mutate(
    quadrant = case_when(
      SDI_v2 <= sdi_median & SMC_index >= smc_median ~ "I - Non-Hegemonic Autonomy",
      SDI_v2 <= sdi_median & SMC_index < smc_median ~ "II - Hegemonic Centers",
      SDI_v2 > sdi_median & SMC_index < smc_median ~ "III - Subordinate Periphery",
      SDI_v2 > sdi_median & SMC_index >= smc_median ~ "IV - Contested Semi-Periphery",
      TRUE ~ "Undefined"
    ),
    quadrant_num = case_when(
      SDI_v2 <= sdi_median & SMC_index >= smc_median ~ 1,
      SDI_v2 <= sdi_median & SMC_index < smc_median ~ 2,
      SDI_v2 > sdi_median & SMC_index < smc_median ~ 3,
      SDI_v2 > sdi_median & SMC_index >= smc_median ~ 4,
      TRUE ~ 0
    )
  )

# ===================================================================
# SAVE RESULTS
# ===================================================================

cat("💾 Saving matrix data...\n")

# Full panel
write_csv(matrix_data, file.path(OUTPUT_DIR, "dependency_matrix_panel.csv"))

# Averages by country
matrix_averages <- matrix_data %>%
  group_by(iso3, country) %>%
  summarise(
    SDI_v2_mean = mean(SDI_v2, na.rm = TRUE),
    SMC_mean = mean(SMC_index, na.rm = TRUE),
    quadrant_mode = names(sort(table(quadrant), decreasing = TRUE))[1],
    n_years = n(),
    .groups = "drop"
  ) %>%
  mutate(
    quadrant_num = case_when(
      SDI_v2_mean <= sdi_median & SMC_mean >= smc_median ~ 1,
      SDI_v2_mean <= sdi_median & SMC_mean < smc_median ~ 2,
      SDI_v2_mean > sdi_median & SMC_mean < smc_median ~ 3,
      SDI_v2_mean > sdi_median & SMC_mean >= smc_median ~ 4,
      TRUE ~ 0
    )
  )

write_csv(matrix_averages, file.path(OUTPUT_DIR, "dependency_matrix_averages.csv"))

# Quadrant summary
quadrant_summary <- matrix_averages %>%
  group_by(quadrant_mode) %>%
  summarise(
    n_countries = n(),
    countries = paste(iso3, collapse = ", "),
    mean_SDI = mean(SDI_v2_mean),
    mean_SMC = mean(SMC_mean),
    .groups = "drop"
  )

write_csv(quadrant_summary, file.path(OUTPUT_DIR, "quadrant_summary.csv"))

# ===================================================================
# SUMMARY REPORT
# ===================================================================

cat("\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat("✅ DEPENDENCY MATRIX COMPLETED\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat(sprintf("  Total observations: %d\n", nrow(matrix_data)))
cat(sprintf("  Countries: %d\n", length(unique(matrix_data$iso3))))
cat(sprintf("  SDI median: %.3f | SMC median: %.3f\n", sdi_median, smc_median))
cat("\n📊 Distribution by Quadrant:\n")
print(quadrant_summary)
cat("\n💾 Files saved:\n")
cat(sprintf("  → %s\n", file.path(OUTPUT_DIR, "dependency_matrix_panel.csv")))
cat(sprintf("  → %s\n", file.path(OUTPUT_DIR, "dependency_matrix_averages.csv")))
cat(sprintf("  → %s\n", file.path(OUTPUT_DIR, "quadrant_summary.csv")))
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n")
