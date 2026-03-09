# ===================================================================
# PROCESSING 1: CALCULATE CH INDEX (Currency Hierarchy)
# ===================================================================
# Purpose: Calculate CH composite index from 5 components
# Inputs: 5 CSV files from 00_data_extraction/CH/
# Output: CH_index_panel.csv
# Components: fc_debt, swap_lines, sdr_weight, fx_reserves, sov_rating
# Weighting: Equal weights (0.20 each) - can be adjusted
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  PROCESSING: Calculate CH Index (Currency Hierarchy)          ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

library(dplyr)
library(readr)
library(tidyr)

# Paths
INPUT_DIR <- "../../data/input/CH/"
OUTPUT_DIR <- "../../data/processed/SDI_v2.0/"
dir.create(OUTPUT_DIR, recursive = TRUE, showWarnings = FALSE)

cat("📥 Loading CH component data...\n\n")

# Load all 5 components
fc_debt <- read_csv(file.path(INPUT_DIR, "fc_debt_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, fc_debt_ratio)

swap_lines <- read_csv(file.path(INPUT_DIR, "swap_lines_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, swap_access)

sdr_weight <- read_csv(file.path(INPUT_DIR, "sdr_weight_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, sdr_weight)

fx_reserves <- read_csv(file.path(INPUT_DIR, "fx_reserves_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, fx_reserves_share)

sov_rating <- read_csv(file.path(INPUT_DIR, "sov_rating_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, sov_rating_norm)

cat("✅ Loaded 5 CH components\n\n")

# ===================================================================
# STEP 1: MERGE ALL COMPONENTS
# ===================================================================

cat("🔗 Merging components...\n")

ch_data <- fc_debt %>%
  left_join(swap_lines, by = c("iso3", "year")) %>%
  left_join(sdr_weight, by = c("iso3", "year")) %>%
  left_join(fx_reserves, by = c("iso3", "year")) %>%
  left_join(sov_rating, by = c("iso3", "year"))

# ===================================================================
# STEP 2: NORMALIZE COMPONENTS [0, 1]
# ===================================================================

cat("📊 Normalizing components to [0, 1]...\n")

normalize <- function(x) {
  (x - min(x, na.rm = TRUE)) / (max(x, na.rm = TRUE) - min(x, na.rm = TRUE))
}

ch_data <- ch_data %>%
  mutate(
    # fc_debt is already [0,1]
    fc_debt_norm = fc_debt_ratio,
    # swap_lines is already [0,1]
    swap_access_norm = swap_access,
    # sdr_weight: normalize
    sdr_weight_norm = normalize(sdr_weight),
    # fx_reserves: normalize
    fx_reserves_norm = normalize(fx_reserves_share),
    # sov_rating is already normalized
    sov_rating_norm_adj = sov_rating_norm
  )

# ===================================================================
# STEP 3: INVERT DIRECTION (Higher CH = More Hierarchy = Worse)
# ===================================================================

cat("🔄 Inverting indicators (high CH = disadvantage)...\n")

# For CH, we want:
# - HIGH fc_debt → HIGH dependency (bad) → keep as is
# - LOW swap_access → HIGH dependency (bad) → invert
# - LOW sdr_weight → HIGH dependency (bad) → invert
# - LOW fx_reserves → HIGH dependency (bad) → invert
# - LOW sov_rating → HIGH dependency (bad) → invert

ch_data <- ch_data %>%
  mutate(
    fc_debt_final = fc_debt_norm,  # High = bad (keep)
    swap_access_final = 1 - swap_access_norm,  # Invert
    sdr_weight_final = 1 - sdr_weight_norm,  # Invert
    fx_reserves_final = 1 - fx_reserves_norm,  # Invert
    sov_rating_final = 1 - sov_rating_norm_adj  # Invert (low rating = bad)
  )

# ===================================================================
# STEP 4: CALCULATE WEIGHTED AVERAGE (CH INDEX)
# ===================================================================

cat("⚖️  Calculating weighted CH index...\n")

# Equal weights for now (can be theoretically justified later)
weights <- list(
  fc_debt = 0.20,
  swap_access = 0.20,
  sdr_weight = 0.20,
  fx_reserves = 0.20,
  sov_rating = 0.20
)

ch_data <- ch_data %>%
  mutate(
    CH_index = (
      fc_debt_final * weights$fc_debt +
      swap_access_final * weights$swap_access +
      sdr_weight_final * weights$sdr_weight +
      fx_reserves_final * weights$fx_reserves +
      sov_rating_final * weights$sov_rating
    )
  )

# ===================================================================
# STEP 5: ADD COUNTRY NAMES AND METADATA
# ===================================================================

country_names <- tribble(
  ~iso3, ~country,
  "ARG", "Argentina", "AUS", "Australia", "AUT", "Austria", "BEL", "Belgium",
  "BRA", "Brazil", "CAN", "Canada", "CHL", "Chile", "CHN", "China",
  "COL", "Colombia", "CRI", "Costa Rica", "DNK", "Denmark", "FIN", "Finland",
  "FRA", "France", "DEU", "Germany", "IND", "India", "IRL", "Ireland",
  "ITA", "Italy", "JPN", "Japan", "MYS", "Malaysia", "MEX", "Mexico",
  "NLD", "Netherlands", "NZL", "New Zealand", "NOR", "Norway", "PER", "Peru",
  "KOR", "South Korea", "ESP", "Spain", "SWE", "Sweden", "CHE", "Switzerland",
  "THA", "Thailand", "GBR", "United Kingdom", "USA", "United States",
  "VNM", "Vietnam", "ZAF", "South Africa", "IDN", "Indonesia", "TUR", "Turkey",
  "RUS", "Russia", "EGY", "Egypt", "PHL", "Philippines", "ECU", "Ecuador",
  "PRY", "Paraguay", "URY", "Uruguay", "BOL", "Bolivia"
)

ch_data <- ch_data %>%
  left_join(country_names, by = "iso3")

# ===================================================================
# STEP 6: SAVE RESULTS
# ===================================================================

cat("💾 Saving results...\n")

# Full panel with all components
ch_panel <- ch_data %>%
  select(
    iso3, country, year, CH_index,
    fc_debt_final, swap_access_final, sdr_weight_final,
    fx_reserves_final, sov_rating_final
  ) %>%
  arrange(iso3, year)

write_csv(ch_panel, file.path(OUTPUT_DIR, "CH_index_panel.csv"))

# Summary statistics
ch_summary <- ch_panel %>%
  group_by(iso3, country) %>%
  summarise(
    CH_mean = mean(CH_index, na.rm = TRUE),
    CH_sd = sd(CH_index, na.rm = TRUE),
    CH_min = min(CH_index, na.rm = TRUE),
    CH_max = max(CH_index, na.rm = TRUE),
    .groups = "drop"
  ) %>%
  arrange(CH_mean)

write_csv(ch_summary, file.path(OUTPUT_DIR, "CH_index_summary.csv"))

# ===================================================================
# STEP 7: SUMMARY REPORT
# ===================================================================

cat("\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat("✅ CH INDEX CALCULATION COMPLETED\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat(sprintf("  Countries: %d\n", length(unique(ch_panel$iso3))))
cat(sprintf("  Years: %d-%d\n", min(ch_panel$year), max(ch_panel$year)))
cat(sprintf("  Total observations: %d\n", nrow(ch_panel)))
cat(sprintf("  Mean CH index: %.3f\n", mean(ch_panel$CH_index, na.rm = TRUE)))
cat(sprintf("  SD: %.3f\n", sd(ch_panel$CH_index, na.rm = TRUE)))
cat("\n📊 Highest CH (most hierarchical currency):\n")
print(head(arrange(ch_summary, desc(CH_mean)), 5))
cat("\n📊 Lowest CH (least hierarchical currency):\n")
print(head(arrange(ch_summary, CH_mean), 5))
cat("\n💾 Files saved:\n")
cat(sprintf("  → %s\n", file.path(OUTPUT_DIR, "CH_index_panel.csv")))
cat(sprintf("  → %s\n", file.path(OUTPUT_DIR, "CH_index_summary.csv")))
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n")
