# ===================================================================
# MASTER PIPELINE: SDI v2.0 COMPLETE WORKFLOW
# ===================================================================
# Purpose: Orchestrate entire SDI v2.0 calculation pipeline
# Order:
#   1. Extract data (CH, ESR, SMC) - 20 scripts
#   2. Calculate indices (CH, ESR, SMC) - 3 scripts
#   3. Apply adjustments (FD, DD) - 1 script
#   4. Generate SDI v2.0 with PCA - 1 script
#   5. Generate dependency matrix - 1 script
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║                 SDI v2.0 MASTER PIPELINE                       ║\n")
cat("║          Complete Workflow Orchestration                       ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

library(here)

# Start timer
start_time <- Sys.time()

# ===================================================================
# PHASE 1: DATA EXTRACTION (20 scripts)
# ===================================================================

cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat("PHASE 1: DATA EXTRACTION\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n")

extraction_dir <- "../00_data_extraction"

# CH extraction (5 scripts)
cat("🔹 Extracting CH components (5 scripts)...\n")
source(file.path(extraction_dir, "CH/01_fc_debt.R"))
source(file.path(extraction_dir, "CH/02_swap_lines.R"))
source(file.path(extraction_dir, "CH/03_sdr_weight.R"))
source(file.path(extraction_dir, "CH/04_fx_reserves.R"))
source(file.path(extraction_dir, "CH/05_sov_rating.R"))
cat("✅ CH extraction completed\n\n")

# ESR extraction (8 scripts)
cat("🔹 Extracting ESR components (8 scripts)...\n")
source(file.path(extraction_dir, "ESR/01_health_exp.R"))
source(file.path(extraction_dir, "ESR/02_education_exp.R"))
source(file.path(extraction_dir, "ESR/03_social_prot.R"))
source(file.path(extraction_dir, "ESR/04_slums.R"))
source(file.path(extraction_dir, "ESR/05_flfp.R"))
source(file.path(extraction_dir, "ESR/06_mmr.R"))
source(file.path(extraction_dir, "ESR/07_uhc.R"))
source(file.path(extraction_dir, "ESR/08_food_sov.R"))
cat("✅ ESR extraction completed\n\n")

# SMC extraction (7 scripts)
cat("🔹 Extracting SMC components (7 scripts)...\n")
source(file.path(extraction_dir, "SMC/01_public_emp.R"))
source(file.path(extraction_dir, "SMC/02_banking_cbi.R"))
source(file.path(extraction_dir, "SMC/03_gfcf_public.R"))
source(file.path(extraction_dir, "SMC/04_kaopen.R"))
source(file.path(extraction_dir, "SMC/05_fdi_regulation.R"))
source(file.path(extraction_dir, "SMC/06_monetary_sov.R"))
source(file.path(extraction_dir, "SMC/07_mva_pib.R"))
cat("✅ SMC extraction completed\n\n")

cat("✅ PHASE 1 COMPLETED: 20 extraction scripts executed\n\n")

# ===================================================================
# PHASE 2: INDEX CALCULATION (3 scripts)
# ===================================================================

cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat("PHASE 2: INDEX CALCULATION\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n")

processing_dir <- "../01_data_processing"

cat("🔹 Calculating CH index...\n")
source(file.path(processing_dir, "01_calculate_CH_index.R"))

cat("🔹 Calculating ESR index...\n")
source(file.path(processing_dir, "02_calculate_ESR_index.R"))

cat("🔹 Calculating SMC index...\n")
source(file.path(processing_dir, "03_calculate_SMC_index.R"))

cat("✅ PHASE 2 COMPLETED: 3 indices calculated (CH, ESR, SMC)\n\n")

# ===================================================================
# PHASE 3: APPLY ADJUSTMENTS (1 script)
# ===================================================================

cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat("PHASE 3: APPLY ADJUSTMENTS\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n")

cat("🔹 Applying FD and DD adjustments...\n")
source(file.path(processing_dir, "04_apply_adjustments.R"))

cat("✅ PHASE 3 COMPLETED: Adjustments applied\n\n")

# ===================================================================
# PHASE 4: GENERATE SDI v2.0 (1 script)
# ===================================================================

cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat("PHASE 4: GENERATE SDI v2.0\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n")

cat("🔹 Running PCA and generating SDI v2.0...\n")
source(file.path(processing_dir, "05_generate_SDI_v2.0.R"))

cat("✅ PHASE 4 COMPLETED: SDI v2.0 generated\n\n")

# ===================================================================
# PHASE 5: GENERATE DEPENDENCY MATRIX (1 script)
# ===================================================================

cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat("PHASE 5: GENERATE DEPENDENCY MATRIX\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n")

cat("🔹 Creating SDI × SMC matrix and quadrants...\n")
source(file.path(processing_dir, "07_generate_matrix_data.R"))

cat("✅ PHASE 5 COMPLETED: Dependency matrix generated\n\n")

# ===================================================================
# FINAL SUMMARY
# ===================================================================

end_time <- Sys.time()
elapsed_time <- difftime(end_time, start_time, units = "mins")

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║              ✅ MASTER PIPELINE COMPLETED                      ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")
cat(sprintf("⏱️  Total execution time: %.2f minutes\n", as.numeric(elapsed_time)))
cat("\n📦 DELIVERABLES:\n")
cat("  ✅ CH Index (5 components)\n")
cat("  ✅ ESR Index (8 components)\n")
cat("  ✅ SMC Index (7 components)\n")
cat("  ✅ Adjusted Dimensions (FD_adj, DD_adj)\n")
cat("  ✅ SDI v2.0 Panel\n")
cat("  ✅ Dependency Matrix (4 quadrants)\n")
cat("\n📂 Output location: ../../data/processed/SDI_v2.0/\n")
cat("\n🎯 NEXT STEPS:\n")
cat("  1. Review output files for quality\n")
cat("  2. Run robustness tests\n")
cat("  3. Integrate with backend API\n")
cat("  4. Create frontend visualizations\n")
cat("\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat("Pipeline execution log saved with timestamp: ", format(Sys.time(), "%Y-%m-%d %H:%M:%S"), "\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n")
