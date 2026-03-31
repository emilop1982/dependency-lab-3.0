# ============================================================================
# STRUCTURAL RESEARCH OBSERVATORY (SRO) - INDEX CALCULATION
# ============================================================================
# Script: 01_calculate_SRO_indices.R
# Purpose: Calculate normalized indices for SRO dimensions (L1-L4, Sup)
# Methodology: Min-Max normalization similar to HDI approach
# Countries: Vietnam (VNM), Indonesia (IDN), Malaysia (MYS)
# Period: 1960-2024
# ============================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  SRO INDEX CALCULATION - Normalization & Composite Indices    ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# Load required libraries
suppressPackageStartupMessages({
  library(tidyverse)
  library(data.table)
})

# ============================================================================
# 1. LOAD SRO PANEL DATA
# ============================================================================

cat("📊 1. Loading SRO Panel Data\n")
cat("────────────────────────────────────────────────────────────────\n\n")

sro_panel <- fread("data/processed/SRO/SRO_PANEL_3countries.csv")

cat(sprintf("  • Total observations: %s\n", format(nrow(sro_panel), big.mark = ",")))
cat(sprintf("  • Countries: %s\n", paste(unique(sro_panel$iso3), collapse = ", ")))
cat(sprintf("  • Years: %d-%d\n", min(sro_panel$year), max(sro_panel$year)))
cat(sprintf("  • Dimensions: %s\n", paste(unique(sro_panel$level), collapse = ", ")))
cat("\n")

# ============================================================================
# 2. MIN-MAX NORMALIZATION BY INDICATOR
# ============================================================================

cat("🔢 2. Calculating Min-Max Normalization\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# Create unique indicator ID
sro_panel <- sro_panel %>%
  mutate(indicator_id = paste(category, variable, sheet, sep = "_"))

# Calculate min/max for each indicator across all countries and years
normalization_params <- sro_panel %>%
  group_by(indicator_id, level) %>%
  summarise(
    min_value = min(value, na.rm = TRUE),
    max_value = max(value, na.rm = TRUE),
    .groups = "drop"
  )

cat(sprintf("  • Unique indicators: %d\n", nrow(normalization_params)))
cat(sprintf("  • Normalization range: [0, 1] using (x - min) / (max - min)\n"))
cat("\n")

# ============================================================================
# 3. APPLY NORMALIZATION
# ============================================================================

cat("📐 3. Applying Normalization to All Values\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# Join normalization parameters and calculate normalized values
sro_normalized <- sro_panel %>%
  left_join(normalization_params, by = c("indicator_id", "level")) %>%
  mutate(
    range = max_value - min_value,
    value_normalized = ifelse(
      range > 0,
      (value - min_value) / range,
      0.5  # If no variation, assign middle value
    )
  )

cat(sprintf("  • Observations normalized: %s\n", format(nrow(sro_normalized), big.mark = ",")))
cat("\n")

# ============================================================================
# 4. CALCULATE DIMENSION INDICES
# ============================================================================

cat("📊 4. Calculating Dimension Indices (0-1 scale)\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# Calculate average normalized value per dimension, country, year
dimension_indices_long <- sro_normalized %>%
  group_by(country, iso3, year, level) %>%
  summarise(
    dimension_index = mean(value_normalized, na.rm = TRUE),
    n_indicators = n(),
    .groups = "drop"
  )

# Pivot to wide format with one row per country-year
dimension_indices <- dimension_indices_long %>%
  select(-n_indicators) %>%
  pivot_wider(
    names_from = level,
    values_from = dimension_index,
    names_prefix = ""
  ) %>%
  rename_with(~paste0(., "_index"), .cols = c(L1, L2, L3, L4, Sup))

cat(sprintf("  • Countries with indices: %s\n", paste(unique(dimension_indices$iso3), collapse = ", ")))
cat(sprintf("  • Years covered: %d-%d\n", min(dimension_indices$year), max(dimension_indices$year)))
cat(sprintf("  • Total country-year observations: %d\n", nrow(dimension_indices)))
cat("\n")

# ============================================================================
# 5. CALCULATE COMPOSITE SRO INDEX
# ============================================================================

cat("🎯 5. Calculating Composite SRO Index\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# Simple average of all 5 dimensions
sro_indices_final <- dimension_indices %>%
  mutate(
    SRO_composite = (L1_index + L2_index + L3_index + L4_index + Sup_index) / 5
  ) %>%
  arrange(year, desc(SRO_composite))

# Show summary stats
cat("  Summary Statistics (2023):\n")
summary_2023 <- sro_indices_final %>%
  filter(year == 2023) %>%
  select(country, L1_index, L2_index, L3_index, L4_index, Sup_index, SRO_composite)

print(summary_2023, n = Inf)
cat("\n")

# ============================================================================
# 6. SAVE RESULTS
# ============================================================================

cat("💾 6. Saving SRO Indices\n")
cat("────────────────────────────────────────────────────────────────\n\n")

output_file <- "data/processed/SRO/SRO_INDICES.csv"
fwrite(sro_indices_final, output_file)

cat(sprintf("  ✅ Saved: %s\n", output_file))
cat(sprintf("  • Rows: %d\n", nrow(sro_indices_final)))
cat(sprintf("  • Columns: %s\n", paste(names(sro_indices_final), collapse = ", ")))
cat("\n")

# ============================================================================
# 7. GENERATE METHODOLOGY DOCUMENTATION
# ============================================================================

cat("📝 7. Generating Methodology Documentation\n")
cat("────────────────────────────────────────────────────────────────\n\n")

methodology_doc <- sprintf('
# SRO Index Methodology

## Overview
The Structural Research Observatory (SRO) Index provides normalized measurements
of structural conditions across five key dimensions for Vietnam, Indonesia, and Malaysia.

## Calculation Method

### 1. Min-Max Normalization
Each indicator is normalized using:

```
normalized_value = (value - min) / (max - min)
```

Where:
- `min` = minimum value across all countries and years for that indicator
- `max` = maximum value across all countries and years for that indicator
- Range: [0, 1] where 0 = worst case, 1 = best case

### 2. Dimension Indices
For each dimension (L1, L2, L3, L4, Sup):

```
dimension_index = mean(normalized_indicators)
```

### 3. Composite SRO Index

```
SRO_composite = (L1 + L2 + L3 + L4 + Sup) / 5
```

## Dimensions

1. **L1 - Material Foundations** (%d indicators)
   - Health systems, food sovereignty, water & sanitation

2. **L2 - Transformation Capacity** (%d indicators)
   - Energy infrastructure, transport, digital connectivity

3. **L3 - Human Capital** (%d indicators)
   - Education, innovation, demographics

4. **L4 - Social Cohesion** (%d indicators)
   - Inequality, labor markets, urbanization

5. **Sup - Supplementary Indicators** (%d indicators)
   - Environment, gender equality, migration

## Data Sources
- World Bank World Development Indicators
- FAO Food Balance Sheets
- OECD Statistics
- National Statistical Offices

## Limitations
- Min-max normalization is sensitive to outliers
- Equal weighting assumes all dimensions are equally important
- Reference range limited to 3 countries (may not reflect global extremes)

## Generated: %s
',
  sro_normalized %>% filter(level == "L1") %>% distinct(indicator_id) %>% nrow(),
  sro_normalized %>% filter(level == "L2") %>% distinct(indicator_id) %>% nrow(),
  sro_normalized %>% filter(level == "L3") %>% distinct(indicator_id) %>% nrow(),
  sro_normalized %>% filter(level == "L4") %>% distinct(indicator_id) %>% nrow(),
  sro_normalized %>% filter(level == "Sup") %>% distinct(indicator_id) %>% nrow(),
  Sys.Date()
)

writeLines(methodology_doc, "docs/SRO_INDEX_METHODOLOGY.md")
cat("  ✅ Saved: docs/SRO_INDEX_METHODOLOGY.md\n\n")

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  ✅ SRO INDEX CALCULATION COMPLETE                            ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")
