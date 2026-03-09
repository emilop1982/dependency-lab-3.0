# ===================================================================
# PROCESSING 3: CALCULATE SMC INDEX (State Mediating Capacity)
# ===================================================================
# Components: public_emp, cbi_inverted, gfcf_public, kaopen_inverted,
#             fdi_regulation, monetary_sov, mva_pib
# Output: SMC_index_panel.csv
# ===================================================================

cat("\n╔══════════════════════════════════════════════════════════╗\n")
cat("║  PROCESSING: Calculate SMC Index                        ║\n")
cat("╚══════════════════════════════════════════════════════════╝\n\n")

library(dplyr); library(readr)

INPUT_DIR <- "../../data/input/SMC/"
OUTPUT_DIR <- "../../data/processed/SDI_v2.0/"
dir.create(OUTPUT_DIR, recursive = TRUE, showWarnings = FALSE)

cat("📥 Loading 7 SMC components...\n")

public_emp <- read_csv(file.path(INPUT_DIR, "public_emp_raw.csv"), show_col_types = FALSE)
cbi <- read_csv(file.path(INPUT_DIR, "banking_cbi_raw.csv"), show_col_types = FALSE)
gfcf <- read_csv(file.path(INPUT_DIR, "gfcf_public_raw.csv"), show_col_types = FALSE)
kaopen <- read_csv(file.path(INPUT_DIR, "kaopen_raw.csv"), show_col_types = FALSE)
fdi_reg <- read_csv(file.path(INPUT_DIR, "fdi_regulation_raw.csv"), show_col_types = FALSE)
monetary_sov <- read_csv(file.path(INPUT_DIR, "monetary_sov_raw.csv"), show_col_types = FALSE)
mva <- read_csv(file.path(INPUT_DIR, "mva_pib_raw.csv"), show_col_types = FALSE)

# Merge
smc_data <- public_emp %>%
  select(iso3, country, year, public_emp_pct) %>%
  left_join(cbi %>% select(iso3, year, cbi_inverted), by = c("iso3", "year")) %>%
  left_join(gfcf %>% select(iso3, year, gfcf_public_pct_gdp), by = c("iso3", "year")) %>%
  left_join(kaopen %>% select(iso3, year, kaopen_inverted), by = c("iso3", "year")) %>%
  left_join(fdi_reg %>% select(iso3, year, fdi_regulation_index), by = c("iso3", "year")) %>%
  left_join(monetary_sov %>% select(iso3, year, monetary_sov_index), by = c("iso3", "year")) %>%
  left_join(mva %>% select(iso3, year, mva_pct_gdp_norm), by = c("iso3", "year"))

# Normalize
normalize <- function(x) (x - min(x, na.rm = TRUE)) / (max(x, na.rm = TRUE) - min(x, na.rm = TRUE))

smc_data <- smc_data %>%
  mutate(across(c(public_emp_pct, cbi_inverted, gfcf_public_pct_gdp,
                   kaopen_inverted, fdi_regulation_index, monetary_sov_index, mva_pct_gdp_norm),
                 ~ normalize(.), .names = "{.col}_norm"))

# Calculate SMC index
smc_data <- smc_data %>%
  mutate(
    SMC_index = (public_emp_pct_norm + cbi_inverted_norm + gfcf_public_pct_gdp_norm +
                 kaopen_inverted_norm + fdi_regulation_index_norm +
                 monetary_sov_index_norm + mva_pct_gdp_norm_norm) / 7
  )

write_csv(smc_data, file.path(OUTPUT_DIR, "SMC_index_panel.csv"))

cat("\n✅ SMC INDEX COMPLETED\n")
cat(sprintf("  Mean SMC: %.3f\n", mean(smc_data$SMC_index, na.rm = TRUE)))
cat(sprintf("  File: %s\n\n", file.path(OUTPUT_DIR, "SMC_index_panel.csv")))
