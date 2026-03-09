# ===================================================================
# PROCESSING 4: APPLY ADJUSTMENTS TO FD AND DD
# ===================================================================
# Purpose: Adjust FD and DD dimensions based on CH and ESR
# Formula: FD_adj = FD_raw × (1 + 0.5 × (1 - CH))
#          DD_adj = DD_raw × (1 + 0.5 × (1 - ESR))
# ===================================================================

cat("\n╔══════════════════════════════════════════════════════════╗\n")
cat("║  PROCESSING: Apply FD and DD Adjustments                ║\n")
cat("╚══════════════════════════════════════════════════════════╝\n\n")

library(dplyr); library(readr)

INPUT_DIR_V15 <- "../../data/processed/SDI_v1.5/"
INPUT_DIR_V20 <- "../../data/processed/SDI_v2.0/"
OUTPUT_DIR <- "../../data/processed/SDI_v2.0/"

cat("📥 Loading SDI v1.5 dimensions (FD, DD), CH, ESR...\n")

# Load SDI v1.5 panel with original FD and DD
sdi_v15 <- read_csv(file.path(INPUT_DIR_V15, "SDI_v1.5_PANEL.csv"), show_col_types = FALSE)

# Load CH and ESR indices
ch_index <- read_csv(file.path(INPUT_DIR_V20, "CH_index_panel.csv"), show_col_types = FALSE) %>%
  select(iso3, year, CH_index)

esr_index <- read_csv(file.path(INPUT_DIR_V20, "ESR_index_panel.csv"), show_col_types = FALSE) %>%
  select(iso3, year, ESR_index)

# Merge
adjustment_data <- sdi_v15 %>%
  select(iso3, country, year, FD, DD, CD, PD, TD, ND) %>%
  left_join(ch_index, by = c("iso3", "year")) %>%
  left_join(esr_index, by = c("iso3", "year"))

cat("✅ Data loaded and merged\n\n")

# ===================================================================
# APPLY ADJUSTMENTS
# ===================================================================

cat("⚙️  Applying adjustment formulas...\n")
cat("   FD_adj = FD × (1 + 0.5 × (1 - CH))\n")
cat("   DD_adj = DD × (1 + 0.5 × (1 - ESR))\n\n")

adjustment_data <- adjustment_data %>%
  mutate(
    # Adjustment factors
    CH_adjustment_factor = 1 + 0.5 * (1 - CH_index),
    ESR_adjustment_factor = 1 + 0.5 * (1 - ESR_index),

    # Adjusted dimensions
    FD_adj = FD * CH_adjustment_factor,
    DD_adj = DD * ESR_adjustment_factor,

    # Keep other dimensions unchanged
    CD_adj = CD,
    PD_adj = PD,
    TD_adj = TD,
    ND_adj = ND
  )

# ===================================================================
# SAVE RESULTS
# ===================================================================

cat("💾 Saving adjusted dimensions...\n")

# Save full adjustment data
write_csv(adjustment_data, file.path(OUTPUT_DIR, "dimensions_adjusted.csv"))

# Save comparison
comparison <- adjustment_data %>%
  select(iso3, country, year,
         FD, FD_adj, DD, DD_adj,
         CH_index, ESR_index,
         CH_adjustment_factor, ESR_adjustment_factor)

write_csv(comparison, file.path(OUTPUT_DIR, "adjustment_comparison.csv"))

# Summary statistics
summary_stats <- adjustment_data %>%
  summarise(
    mean_FD = mean(FD, na.rm = TRUE),
    mean_FD_adj = mean(FD_adj, na.rm = TRUE),
    change_FD_pct = (mean_FD_adj / mean_FD - 1) * 100,
    mean_DD = mean(DD, na.rm = TRUE),
    mean_DD_adj = mean(DD_adj, na.rm = TRUE),
    change_DD_pct = (mean_DD_adj / mean_DD - 1) * 100
  )

cat("\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat("✅ ADJUSTMENTS COMPLETED\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat(sprintf("  Mean FD (raw):      %.3f\n", summary_stats$mean_FD))
cat(sprintf("  Mean FD (adjusted): %.3f (%.1f%% change)\n",
    summary_stats$mean_FD_adj, summary_stats$change_FD_pct))
cat(sprintf("  Mean DD (raw):      %.3f\n", summary_stats$mean_DD))
cat(sprintf("  Mean DD (adjusted): %.3f (%.1f%% change)\n",
    summary_stats$mean_DD_adj, summary_stats$change_DD_pct))
cat("\n💾 Files saved:\n")
cat(sprintf("  → %s\n", file.path(OUTPUT_DIR, "dimensions_adjusted.csv")))
cat(sprintf("  → %s\n", file.path(OUTPUT_DIR, "adjustment_comparison.csv")))
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n")
