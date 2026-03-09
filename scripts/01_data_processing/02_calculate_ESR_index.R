# ===================================================================
# PROCESSING 2: CALCULATE ESR INDEX (Expanded Social Reproduction)
# ===================================================================
# Components: health_exp, education_exp, social_prot, slums, flfp, mmr, uhc, food_sov
# Output: ESR_index_panel.csv
# ===================================================================

cat("\n╔══════════════════════════════════════════════════════════╗\n")
cat("║  PROCESSING: Calculate ESR Index                        ║\n")
cat("╚══════════════════════════════════════════════════════════╝\n\n")

library(dplyr); library(readr)

INPUT_DIR <- "../../data/input/ESR/"
OUTPUT_DIR <- "../../data/processed/SDI_v2.0/"
dir.create(OUTPUT_DIR, recursive = TRUE, showWarnings = FALSE)

cat("📥 Loading 8 ESR components...\n")

# Load components
health <- read_csv(file.path(INPUT_DIR, "health_exp_raw.csv"), show_col_types = FALSE)
education <- read_csv(file.path(INPUT_DIR, "education_exp_raw.csv"), show_col_types = FALSE)
social_prot <- read_csv(file.path(INPUT_DIR, "social_prot_raw.csv"), show_col_types = FALSE)
slums <- read_csv(file.path(INPUT_DIR, "slums_raw.csv"), show_col_types = FALSE)
flfp <- read_csv(file.path(INPUT_DIR, "flfp_raw.csv"), show_col_types = FALSE)
mmr <- read_csv(file.path(INPUT_DIR, "mmr_raw.csv"), show_col_types = FALSE)
uhc <- read_csv(file.path(INPUT_DIR, "uhc_raw.csv"), show_col_types = FALSE)
food_sov <- read_csv(file.path(INPUT_DIR, "food_sov_raw.csv"), show_col_types = FALSE)

# Merge
esr_data <- health %>%
  select(iso3, country, year, health_exp_pct_gdp) %>%
  left_join(education %>% select(iso3, year, education_exp_pct_gdp), by = c("iso3", "year")) %>%
  left_join(social_prot %>% select(iso3, year, social_prot_coverage), by = c("iso3", "year")) %>%
  left_join(slums %>% select(iso3, year, slum_population_pct_inverted), by = c("iso3", "year")) %>%
  left_join(flfp %>% select(iso3, year, flfp_rate), by = c("iso3", "year")) %>%
  left_join(mmr %>% select(iso3, year, mmr_inverted), by = c("iso3", "year")) %>%
  left_join(uhc %>% select(iso3, year, uhc_index_norm), by = c("iso3", "year")) %>%
  left_join(food_sov %>% select(iso3, year, food_production_norm), by = c("iso3", "year"))

# Normalize all to [0,1]
normalize <- function(x) (x - min(x, na.rm = TRUE)) / (max(x, na.rm = TRUE) - min(x, na.rm = TRUE))

esr_data <- esr_data %>%
  mutate(across(c(health_exp_pct_gdp, education_exp_pct_gdp, social_prot_coverage,
                   slum_population_pct_inverted, flfp_rate, mmr_inverted,
                   uhc_index_norm, food_production_norm),
                 ~ normalize(.), .names = "{.col}_norm"))

# Calculate ESR index (equal weights)
esr_data <- esr_data %>%
  mutate(
    ESR_index = (health_exp_pct_gdp_norm + education_exp_pct_gdp_norm +
                 social_prot_coverage_norm + slum_population_pct_inverted_norm +
                 flfp_rate_norm + mmr_inverted_norm + uhc_index_norm_norm +
                 food_production_norm_norm) / 8
  )

# Save
write_csv(esr_data, file.path(OUTPUT_DIR, "ESR_index_panel.csv"))

cat("\n✅ ESR INDEX COMPLETED\n")
cat(sprintf("  Mean ESR: %.3f\n", mean(esr_data$ESR_index, na.rm = TRUE)))
cat(sprintf("  File: %s\n\n", file.path(OUTPUT_DIR, "ESR_index_panel.csv")))
