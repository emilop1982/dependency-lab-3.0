#!/usr/bin/env Rscript
# ============================================================================
# RECALCULATE SMC INDEX USING PCA (State Mediating Capacity)
# ============================================================================
# Methodology: Same as SDI_v2.0
# - Extract 6 SMC components from MACRODATABASE_V9
# - Apply PCA with scale.unit = TRUE
# - Extract PC1 and normalize to [0,1]
# - Update MACRODATABASE_V9 with new SMC_index
# ============================================================================

suppressPackageStartupMessages({
  library(dplyr)
  library(readr)
  library(FactoMineR)
})

cat("\n╔════════════════════════════════════════════════════════════════╗\n")
cat("║  RECALCULATE SMC INDEX USING PCA                              ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# ============================================================================
# 1. LOAD DATA
# ============================================================================

cat("📂 1. Loading MACRODATABASE_V9\n")
cat("────────────────────────────────────────────────────────────────\n\n")

db_path <- "data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv"

macro_data <- read_csv(db_path, show_col_types = FALSE)

cat(sprintf("  ✓ Total observations: %d\n", nrow(macro_data)))
cat(sprintf("  ✓ Countries: %d\n", n_distinct(macro_data$iso3)))
cat(sprintf("  ✓ Period: %d-%d\n\n", min(macro_data$year, na.rm = TRUE),
            max(macro_data$year, na.rm = TRUE)))

# ============================================================================
# 2. EXTRACT SMC COMPONENTS
# ============================================================================

cat("🔍 2. Extracting 5 SMC components\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# Note: We use 5 components (excluding public_emp and monetary_sov)
# SMC components in MACRODATABASE_V9:
# - SMC_mva: Manufacturing Value Added (% GDP)
# - SMC_gfcf_public: Public Gross Fixed Capital Formation (% GDP)
# - SMC_kaopen: Capital Account Openness (Chinn-Ito) - inverted
# - SMC_cbi: Central Bank Independence - inverted
# - SMC_fdi_regulation: FDI Regulatory Restrictiveness
#
# NOTE: SMC_monetary_sov REMOVED (redundant with kaopen+cbi, conceptual issues)

smc_data <- macro_data %>%
  select(pais, iso3, year,
         SMC_mva, SMC_gfcf_public, SMC_kaopen,
         SMC_cbi, SMC_fdi_regulation)

cat("  SMC Components:\n")
cat("    1. SMC_mva (Manufacturing Value Added)\n")
cat("    2. SMC_gfcf_public (Public Investment)\n")
cat("    3. SMC_kaopen (Capital Account Control)\n")
cat("    4. SMC_cbi (Central Bank Independence)\n")
cat("    5. SMC_fdi_regulation (FDI Regulation)\n\n")

# ============================================================================
# 3. FILTER COMPLETE CASES
# ============================================================================

cat("🔍 3. Filtering complete observations\n")
cat("────────────────────────────────────────────────────────────────\n\n")

smc_complete <- smc_data %>%
  filter(!is.na(SMC_mva) | !is.na(SMC_gfcf_public) | !is.na(SMC_kaopen) |
         !is.na(SMC_cbi) | !is.na(SMC_fdi_regulation))

# Count how many components each observation has
smc_complete <- smc_complete %>%
  mutate(
    n_components = (!is.na(SMC_mva)) + (!is.na(SMC_gfcf_public)) +
                    (!is.na(SMC_kaopen)) + (!is.na(SMC_cbi)) +
                    (!is.na(SMC_fdi_regulation))
  )

cat(sprintf("  ✓ Observations with at least 1 component: %d/%d\n",
            nrow(smc_complete), nrow(smc_data)))
cat(sprintf("  ✓ Countries: %d\n", n_distinct(smc_complete$iso3)))

# Distribution by number of components
comp_dist <- smc_complete %>%
  count(n_components) %>%
  arrange(desc(n_components))

cat("\n  Component availability:\n")
for(i in 1:nrow(comp_dist)) {
  cat(sprintf("    %d components: %d observations\n",
              comp_dist$n_components[i], comp_dist$n[i]))
}

# For PCA, we need at least 3 components
smc_pca <- smc_complete %>%
  filter(n_components >= 3)

cat(sprintf("\n  ✓ Observations with ≥3 components (for PCA): %d\n", nrow(smc_pca)))
cat(sprintf("  ✓ Countries in PCA: %d\n\n", n_distinct(smc_pca$iso3)))

# ============================================================================
# 4. EXECUTE PCA
# ============================================================================

cat("🧮 4. Executing PCA (Principal Component Analysis)\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# Prepare input matrix (only the 5 components)
pca_input <- smc_pca %>%
  select(SMC_mva, SMC_gfcf_public, SMC_kaopen,
         SMC_cbi, SMC_fdi_regulation)

# PCA with FactoMineR (same as SDI_v2.0)
# scale.unit = TRUE: standardize variables before PCA
# ncp = 5: compute all 5 components
pca_result <- PCA(pca_input, scale.unit = TRUE, ncp = 5, graph = FALSE)

cat("✅ PCA completed\n\n")

# ============================================================================
# 5. EXTRACT PC1 AND CALCULATE SMC_INDEX_PCA
# ============================================================================

cat("📊 5. Extracting PC1 and normalizing SMC_index\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# PC1 scores
pc1_scores <- pca_result$ind$coord[, 1]

# Normalize to [0, 1]
# Higher capacity = higher value
# Need to reverse if PC1 is negatively correlated with capacity
# Check correlation with a known high-capacity indicator (e.g., gfcf_public)
correlation_check <- cor(pc1_scores, pca_input$SMC_gfcf_public, use = "pairwise.complete.obs")

if(correlation_check < 0) {
  cat("  ⚠️  PC1 negatively correlated with capacity indicators\n")
  cat("  ✓  Reversing PC1 sign for correct interpretation\n\n")
  pc1_scores <- -pc1_scores
}

smc_index_pca <- (pc1_scores - min(pc1_scores)) / (max(pc1_scores) - min(pc1_scores))

# Add to complete data
smc_pca <- smc_pca %>%
  mutate(
    PC1 = pc1_scores,
    SMC_index_PCA = smc_index_pca
  )

cat(sprintf("  ✓ PC1 extracted: range [%.3f, %.3f]\n",
            min(pc1_scores), max(pc1_scores)))
cat(sprintf("  ✓ SMC_index_PCA normalized: range [%.3f, %.3f]\n\n",
            min(smc_index_pca), max(smc_index_pca)))

# ============================================================================
# 6. VARIANCE EXPLAINED
# ============================================================================

cat("📈 6. Variance explained by principal components\n")
cat("════════════════════════════════════════════════════════════════\n\n")

variance <- as.data.frame(pca_result$eig)
colnames(variance) <- c("eigenvalue", "variance_pct", "cumulative_pct")
variance$component <- paste0("PC", 1:nrow(variance))

# Show first 3 components
cat("Principal components:\n\n")
print(variance[1:3, c("component", "variance_pct", "cumulative_pct")], row.names = FALSE)

cat(sprintf("\n💡 PC1 explains %.1f%% of total variance\n\n", variance$variance_pct[1]))

if(variance$variance_pct[1] > 35) {
  cat("✅ PC1 > 35%: Good unidimensional representation\n\n")
} else {
  cat("⚠️  PC1 < 35%: Consider multidimensional analysis\n\n")
}

# ============================================================================
# 7. TOP/BOTTOM COUNTRIES
# ============================================================================

cat("🏆 7. Top and Bottom countries by SMC_index_PCA\n")
cat("════════════════════════════════════════════════════════════════\n\n")

# Get latest year data
latest_year <- max(smc_pca$year)
smc_latest <- smc_pca %>%
  filter(year == latest_year) %>%
  arrange(desc(SMC_index_PCA))

cat(sprintf("Year: %d\n\n", latest_year))

cat("Top 10 countries (Highest State Mediating Capacity):\n")
top10 <- smc_latest %>%
  select(pais, iso3, SMC_index_PCA, n_components) %>%
  head(10)
print(top10, row.names = FALSE)

cat("\n\nBottom 10 countries (Lowest State Mediating Capacity):\n")
bottom10 <- smc_latest %>%
  select(pais, iso3, SMC_index_PCA, n_components) %>%
  tail(10) %>%
  arrange(SMC_index_PCA)
print(bottom10, row.names = FALSE)

# ============================================================================
# 8. UPDATE MACRODATABASE_V9
# ============================================================================

cat("\n\n🔄 8. Updating MACRODATABASE_V9 with new SMC_index\n")
cat("════════════════════════════════════════════════════════════════\n\n")

# Prepare update data
smc_update <- smc_pca %>%
  select(iso3, year, SMC_index_new = SMC_index_PCA)

# Merge with original database
macro_updated <- macro_data %>%
  left_join(smc_update, by = c("iso3", "year")) %>%
  mutate(
    SMC_index_old = SMC_index,  # Keep old for comparison
    SMC_index = ifelse(!is.na(SMC_index_new), SMC_index_new, SMC_index)
  ) %>%
  select(-SMC_index_new)

# Count updates
n_updated <- sum(!is.na(smc_update$SMC_index_new))
n_total <- nrow(macro_data)

cat(sprintf("  ✓ Updated SMC_index for %d/%d observations (%.1f%%)\n",
            n_updated, n_total, n_updated/n_total*100))

# ============================================================================
# 9. SAVE UPDATED DATABASE
# ============================================================================

cat("\n💾 9. Saving updated database\n")
cat("════════════════════════════════════════════════════════════════\n\n")

# Backup original
backup_path <- "data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL_backup_before_SMC_PCA.csv"
file.copy(db_path, backup_path, overwrite = TRUE)
cat(sprintf("  ✓ Backup created: %s\n", backup_path))

# Save updated database
write_csv(macro_updated %>% select(-SMC_index_old), db_path)
cat(sprintf("  ✓ Updated database saved: %s\n", db_path))

# Save detailed SMC results
smc_output_path <- "data/processed/MACRODATABASE_V9/SMC_PCA_results.csv"
write_csv(smc_pca, smc_output_path)
cat(sprintf("  ✓ Detailed SMC results: %s\n", smc_output_path))

# Save variance analysis
variance_path <- "data/processed/MACRODATABASE_V9/SMC_PCA_variance.csv"
write_csv(variance, variance_path)
cat(sprintf("  ✓ Variance analysis: %s\n", variance_path))

cat("\n✅ SMC INDEX RECALCULATION COMPLETED\n\n")
cat("Summary:\n")
cat(sprintf("  • Method: PCA (Principal Component Analysis)\n"))
cat(sprintf("  • Components: 5 SMC indicators\n"))
cat(sprintf("  • PC1 variance explained: %.1f%%\n", variance$variance_pct[1]))
cat(sprintf("  • Scale: [0, 1] (0 = lowest capacity, 1 = highest capacity)\n"))
cat(sprintf("  • Observations updated: %d\n", n_updated))
cat(sprintf("  • Countries: %d\n\n", n_distinct(smc_pca$iso3)))
