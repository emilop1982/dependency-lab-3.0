# ===================================================================
# PROCESSING 5: GENERATE SDI v2.0 WITH PCA
# ===================================================================
# Purpose: Calculate SDI v2.0 using adjusted dimensions via PCA
# Inputs: 6 dimensions (4 unchanged + 2 adjusted: FD_adj, DD_adj)
# Method: PCA, extract PC1 as SDI v2.0
# Output: SDI_v2.0_PANEL.csv
# ===================================================================

cat("\n╔══════════════════════════════════════════════════════════╗\n")
cat("║  PROCESSING: Generate SDI v2.0 with PCA                 ║\n")
cat("╚══════════════════════════════════════════════════════════╝\n\n")

library(dplyr); library(readr); library(tidyr)

INPUT_DIR <- "../../data/processed/SDI_v2.0/"
OUTPUT_DIR <- "../../data/processed/SDI_v2.0/"

cat("📥 Loading adjusted dimensions...\n")

dims_adjusted <- read_csv(file.path(INPUT_DIR, "dimensions_adjusted.csv"), show_col_types = FALSE)

# ===================================================================
# PREPARE DATA FOR PCA
# ===================================================================

cat("📊 Preparing data for PCA (6 dimensions)...\n")

pca_data <- dims_adjusted %>%
  select(iso3, country, year, CD_adj, FD_adj, PD_adj, TD_adj, ND_adj, DD_adj) %>%
  drop_na()  # Remove any rows with missing values

cat(sprintf("  Observations: %d\n", nrow(pca_data)))
cat(sprintf("  Countries: %d\n", n_distinct(pca_data$iso3)))

# Matrix for PCA (only dimensions)
pca_matrix <- pca_data %>%
  select(CD_adj, FD_adj, PD_adj, TD_adj, ND_adj, DD_adj) %>%
  as.matrix()

# ===================================================================
# RUN PCA
# ===================================================================

cat("\n🔬 Running PCA...\n")

pca_result <- prcomp(pca_matrix, center = TRUE, scale. = TRUE)

# Extract PC1
pc1_scores <- pca_result$x[, 1]

# Variance explained
var_explained <- summary(pca_result)$importance[2, 1] * 100

cat(sprintf("✅ PC1 explains %.2f%% of variance\n", var_explained))

# ===================================================================
# NORMALIZE SDI v2.0 TO [0, 1]
# ===================================================================

cat("📏 Normalizing SDI v2.0 to [0, 1]...\n")

sdi_v2 <- pca_data %>%
  mutate(
    SDI_v2_raw = pc1_scores,
    SDI_v2 = (pc1_scores - min(pc1_scores)) / (max(pc1_scores) - min(pc1_scores))
  )

# ===================================================================
# SAVE RESULTS
# ===================================================================

cat("💾 Saving SDI v2.0 panel...\n")

# Full panel
sdi_v2_panel <- sdi_v2 %>%
  select(iso3, country, year, SDI_v2, SDI_v2_raw, CD_adj, FD_adj, PD_adj, TD_adj, ND_adj, DD_adj) %>%
  arrange(iso3, year)

write_csv(sdi_v2_panel, file.path(OUTPUT_DIR, "SDI_v2.0_PANEL.csv"))

# Calculate averages
sdi_v2_averages <- sdi_v2_panel %>%
  group_by(iso3, country) %>%
  summarise(
    SDI_v2_mean = mean(SDI_v2, na.rm = TRUE),
    SDI_v2_sd = sd(SDI_v2, na.rm = TRUE),
    n_years = n(),
    .groups = "drop"
  ) %>%
  arrange(desc(SDI_v2_mean))

write_csv(sdi_v2_averages, file.path(OUTPUT_DIR, "SDI_v2.0_AVERAGES.csv"))

# Save PCA results
pca_summary <- data.frame(
  component = paste0("PC", 1:6),
  variance_explained = summary(pca_result)$importance[2, ],
  cumulative_variance = summary(pca_result)$importance[3, ]
)

write_csv(pca_summary, file.path(OUTPUT_DIR, "PCA_variance_explained.csv"))

# ===================================================================
# SUMMARY REPORT
# ===================================================================

cat("\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat("✅ SDI v2.0 GENERATION COMPLETED\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat(sprintf("  Countries: %d\n", length(unique(sdi_v2_panel$iso3))))
cat(sprintf("  Years: %d-%d\n", min(sdi_v2_panel$year), max(sdi_v2_panel$year)))
cat(sprintf("  Total observations: %d\n", nrow(sdi_v2_panel)))
cat(sprintf("  PC1 variance explained: %.2f%%\n", var_explained))
cat(sprintf("  Mean SDI v2.0: %.3f\n", mean(sdi_v2_panel$SDI_v2, na.rm = TRUE)))
cat(sprintf("  SD: %.3f\n", sd(sdi_v2_panel$SDI_v2, na.rm = TRUE)))
cat("\n📊 Top 5 most dependent (highest SDI v2.0):\n")
print(head(sdi_v2_averages, 5))
cat("\n📊 Top 5 least dependent (lowest SDI v2.0):\n")
print(tail(sdi_v2_averages, 5))
cat("\n💾 Files saved:\n")
cat(sprintf("  → %s\n", file.path(OUTPUT_DIR, "SDI_v2.0_PANEL.csv")))
cat(sprintf("  → %s\n", file.path(OUTPUT_DIR, "SDI_v2.0_AVERAGES.csv")))
cat(sprintf("  → %s\n", file.path(OUTPUT_DIR, "PCA_variance_explained.csv")))
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n")
