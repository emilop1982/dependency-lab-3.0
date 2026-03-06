#!/usr/bin/env Rscript
################################################################################
# SDI LÓPEZ (2025) - BARAN RATIO ANALYSIS AGENT
################################################################################
# Purpose: Calculate and analyze Baran Ratio as surplus utilization indicator
# Formula: Baran Ratio = GFK / SURPLUS
# SURPLUS = VA - W (Marxist Political Economy framework)
# Author: Dr. Emiliano López - CONICET-UNLP
# Date: November 2025 | Updated: February 2026
################################################################################

# Load required libraries
suppressPackageStartupMessages({
  library(dplyr)
  library(tidyr)
  library(readr)
  library(ggplot2)
  library(yaml)
  library(scales)
})

cat("\n╔════════════════════════════════════════════════════════════════╗\n")
cat("║     SDI LÓPEZ (2025) - BARAN RATIO ANALYSIS AGENT             ║\n")
cat("║     Surplus Utilization & Marxian Economic Indicators         ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

################################################################################
# 1. CONFIGURATION
################################################################################

# Define 5-category classification
categorize_sdi <- function(sdi_value) {
  case_when(
    sdi_value < 0.20 ~ "Hegemonic Centers",
    sdi_value < 0.40 ~ "Semi-hegemonic Powers",
    sdi_value < 0.60 ~ "Semi-peripheral Economies",
    sdi_value < 0.80 ~ "Peripheral Economies",
    TRUE ~ "Hyper-peripheral Economies"
  )
}

# Color palette (5 categories)
colors_5cat <- c(
  "Hegemonic Centers" = "#2E7D32",
  "Semi-hegemonic Powers" = "#66BB6A",
  "Semi-peripheral Economies" = "#FDD835",
  "Peripheral Economies" = "#FB8C00",
  "Hyper-peripheral Economies" = "#C62828"
)

# Professional theme
theme_baran <- function(base_size = 12) {
  theme_minimal(base_size = base_size) +
    theme(
      plot.title = element_text(size = 14, face = "bold", hjust = 0.5),
      plot.subtitle = element_text(size = 11, hjust = 0.5, color = "gray30"),
      axis.title = element_text(size = 11, face = "bold"),
      axis.text = element_text(size = 10),
      legend.position = "bottom",
      legend.title = element_text(face = "bold", size = 10),
      legend.text = element_text(size = 9),
      panel.grid.minor = element_blank(),
      panel.grid.major = element_line(color = "gray90", linewidth = 0.3),
      panel.background = element_rect(fill = "transparent", color = NA),
      plot.background = element_rect(fill = "transparent", color = NA),
      legend.background = element_rect(fill = "transparent", color = NA),
      legend.box.background = element_rect(fill = "transparent", color = NA)
    )
}

################################################################################
# 2. LOAD DATA
################################################################################

cat("📂 Loading data...\n")

# Load macro data
macro_data <- read_csv(
  "01_data/processed/MACRODATABASE_TiVA_completed.csv",
  show_col_types = FALSE
)

# Load SDI data
sdi_data <- read_csv(
  "01_data/processed/SDI_final.csv",
  show_col_types = FALSE
)

cat("✓ Data loaded successfully\n")
cat("  Macro observations:", nrow(macro_data), "\n")
cat("  SDI observations:", nrow(sdi_data), "\n")

################################################################################
# 3. CALCULATE BARAN RATIO AND MARXIAN INDICATORS
################################################################################

cat("\n--- Section 1: Calculating Baran Ratio and Marxian Indicators ---\n")

# Calculate Baran Ratio and complementary indicators
data_baran <- macro_data %>%
  filter(
    !is.na(Y),
    !is.na(W),
    !is.na(WS),
    !is.na(GFK),
    !is.na(VALU),
    year >= 1996,
    year <= 2023
  ) %>%
  mutate(
    # Core Marxian variables
    # THEORETICAL FORMULA: Surplus = VA - W
    # (From MEMGS Model Specification v13, Marxist Political Economy framework)
    # VALU is in millions, need to scale to match W and GFK units
    VALU_scaled = VALU * 1e6,
    SURPLUS = VALU_scaled - W,

    # Baran Ratio (main indicator)
    BARAN_RATIO = ifelse(SURPLUS > 0, GFK / SURPLUS, NA),

    # Complementary indicators
    WAGE_SHARE = WS,                        # WS is wage share (proportion)
    SURPLUS_RATE = SURPLUS / VALU_scaled,   # Surplus as % of Value Added
    INVESTMENT_INTENSITY = GFK / Y,         # Investment intensity (GFK/GDP)
    VA_GDP_RATIO = VALU_scaled / Y,         # Value Added / GDP ratio

    # Validation flags
    surplus_positive = SURPLUS > 0,
    baran_valid = !is.na(BARAN_RATIO) & BARAN_RATIO >= 0 & BARAN_RATIO <= 1.5,
    baran_problematic = !is.na(BARAN_RATIO) & BARAN_RATIO > 1.0
  ) %>%
  # Merge with SDI
  left_join(sdi_data, by = c("pais", "year")) %>%
  mutate(
    SDI_Category = categorize_sdi(SDI)
  ) %>%
  # Filter valid cases
  filter(surplus_positive, !is.na(BARAN_RATIO))

cat("✓ Baran Ratio calculated\n")
cat("  Total observations:", nrow(data_baran), "\n")
cat("  Countries:", length(unique(data_baran$pais)), "\n")
cat("  Period:", min(data_baran$year), "-", max(data_baran$year), "\n")
cat("  Valid Baran Ratios:", sum(data_baran$baran_valid, na.rm = TRUE), "\n")
cat("  Problematic cases (>1.0):", sum(data_baran$baran_problematic, na.rm = TRUE), "\n")

################################################################################
# 4. STATISTICS BY SDI CATEGORY
################################################################################

cat("\n--- Section 2: Statistics by SDI Category ---\n")

baran_by_category <- data_baran %>%
  filter(!is.na(SDI_Category)) %>%
  group_by(SDI_Category) %>%
  summarise(
    n_obs = n(),
    n_countries = n_distinct(pais),
    mean_baran = mean(BARAN_RATIO, na.rm = TRUE),
    median_baran = median(BARAN_RATIO, na.rm = TRUE),
    sd_baran = sd(BARAN_RATIO, na.rm = TRUE),
    min_baran = min(BARAN_RATIO, na.rm = TRUE),
    max_baran = max(BARAN_RATIO, na.rm = TRUE),
    mean_surplus_rate = mean(SURPLUS_RATE, na.rm = TRUE),
    mean_wage_share = mean(WAGE_SHARE, na.rm = TRUE),
    mean_investment = mean(INVESTMENT_INTENSITY, na.rm = TRUE),
    .groups = "drop"
  ) %>%
  arrange(desc(mean_baran))

cat("\nBaran Ratio by SDI Category:\n")
print(baran_by_category, n = Inf)

# Export
write_csv(baran_by_category, "03_outputs/reports_baran/Baran_by_SDI_Category.csv")
cat("✓ Exported: Baran_by_SDI_Category.csv\n")

################################################################################
# 5. STATISTICS BY COUNTRY
################################################################################

cat("\n--- Section 3: Statistics by Country ---\n")

baran_by_country <- data_baran %>%
  group_by(pais, SDI_Category) %>%
  summarise(
    n_years = n(),
    mean_baran = mean(BARAN_RATIO, na.rm = TRUE),
    median_baran = median(BARAN_RATIO, na.rm = TRUE),
    sd_baran = sd(BARAN_RATIO, na.rm = TRUE),
    mean_sdi = mean(SDI, na.rm = TRUE),
    .groups = "drop"
  ) %>%
  arrange(desc(mean_baran))

write_csv(baran_by_country, "03_outputs/reports_baran/Baran_by_Country.csv")
cat("✓ Exported: Baran_by_Country.csv\n")

################################################################################
# 6. VISUALIZATION 1: BOXPLOT BY SDI CATEGORY
################################################################################

cat("\n📊 Creating Visualization 1: Distribution by SDI Category...\n")

p1 <- ggplot(data_baran %>% filter(!is.na(SDI_Category)),
             aes(x = SDI_Category, y = BARAN_RATIO, fill = SDI_Category)) +
  geom_boxplot(alpha = 0.7, outlier.alpha = 0.5) +
  stat_summary(fun = mean, geom = "point", shape = 23, size = 3,
               fill = "white", color = "black") +
  scale_fill_manual(values = colors_5cat, name = "SDI Category") +
  scale_y_continuous(
    limits = c(0, 1.5),
    breaks = seq(0, 1.5, 0.25)
  ) +
  labs(
    title = "Baran Ratio Distribution by SDI Category (1996-2023)",
    subtitle = "White diamond shows mean value",
    x = "SDI Category",
    y = "Baran Ratio (GFK / Surplus)",
    caption = "Source: SDI López (2025) | Baran Ratio = GFK / (Y - WS)"
  ) +
  theme_baran() +
  theme(
    axis.text.x = element_text(angle = 45, hjust = 1),
    legend.position = "none"
  )

ggsave(
  "03_outputs/visualizations_baran/Fig01_Baran_Distribution_by_SDI_Category.png",
  plot = p1, width = 12, height = 8, dpi = 300, bg = "transparent"
)

cat("✓ Saved: Fig01_Baran_Distribution_by_SDI_Category.png\n")

################################################################################
# 7. VISUALIZATION 2: TEMPORAL EVOLUTION BY CATEGORY
################################################################################

cat("\n📊 Creating Visualization 2: Temporal Evolution by Category...\n")

baran_temporal <- data_baran %>%
  filter(!is.na(SDI_Category)) %>%
  group_by(year, SDI_Category) %>%
  summarise(
    mean_baran = mean(BARAN_RATIO, na.rm = TRUE),
    sd_baran = sd(BARAN_RATIO, na.rm = TRUE),
    n = n(),
    .groups = "drop"
  )

p2 <- ggplot(baran_temporal, aes(x = year, y = mean_baran, color = SDI_Category)) +
  geom_line(linewidth = 1.2, alpha = 0.8) +
  geom_point(size = 2, alpha = 0.6) +
  geom_ribbon(
    aes(ymin = mean_baran - sd_baran, ymax = mean_baran + sd_baran,
        fill = SDI_Category),
    alpha = 0.2, color = NA
  ) +
  scale_color_manual(values = colors_5cat, name = "SDI Category") +
  scale_fill_manual(values = colors_5cat, name = "SDI Category") +
  scale_x_continuous(breaks = seq(1996, 2023, 4)) +
  labs(
    title = "Baran Ratio Temporal Evolution by SDI Category (1996-2023)",
    subtitle = "Lines show mean values, shaded areas show ± 1 SD",
    x = "Year",
    y = "Mean Baran Ratio",
    caption = "Source: SDI López (2025)"
  ) +
  theme_baran() +
  theme(legend.position = "right")

ggsave(
  "03_outputs/visualizations_baran/Fig02_Baran_Temporal_Evolution_by_Category.png",
  plot = p2, width = 14, height = 8, dpi = 300, bg = "transparent"
)

cat("✓ Saved: Fig02_Baran_Temporal_Evolution_by_Category.png\n")

# Export temporal data
write_csv(baran_temporal, "03_outputs/reports_baran/Baran_Temporal_by_Category.csv")

################################################################################
# 8. VISUALIZATION 3: SDI vs BARAN SCATTER WITH QUADRANTS
################################################################################

cat("\n📊 Creating Visualization 3: SDI vs Baran Scatter with Quadrants...\n")

scatter_data <- data_baran %>%
  filter(!is.na(SDI), !is.na(BARAN_RATIO), !is.na(SDI_Category))

median_sdi <- median(scatter_data$SDI, na.rm = TRUE)
median_baran <- median(scatter_data$BARAN_RATIO, na.rm = TRUE)
cor_sdi_baran <- cor(scatter_data$SDI, scatter_data$BARAN_RATIO, use = "complete.obs")

p3 <- ggplot(scatter_data, aes(x = SDI, y = BARAN_RATIO, color = SDI_Category)) +
  geom_vline(xintercept = median_sdi, linetype = "dashed", color = "grey50", linewidth = 0.5) +
  geom_hline(yintercept = median_baran, linetype = "dashed", color = "grey50", linewidth = 0.5) +
  geom_point(alpha = 0.6, size = 2.5) +
  geom_smooth(method = "lm", se = TRUE, color = "black", fill = "grey70",
              alpha = 0.2, linewidth = 1) +
  scale_color_manual(values = colors_5cat, name = "SDI Category") +
  scale_x_continuous(limits = c(0, 1), breaks = seq(0, 1, 0.2)) +
  scale_y_continuous(limits = c(0, 1.5), breaks = seq(0, 1.5, 0.25)) +
  labs(
    title = "SDI vs Baran Ratio: Scatter Plot with Quadrants (1996-2023)",
    subtitle = sprintf("Correlation: r = %.3f | Dashed lines show medians", cor_sdi_baran),
    x = "Synthetic Dependency Index (SDI)",
    y = "Baran Ratio (GFK / Surplus)",
    caption = "Source: SDI López (2025)"
  ) +
  annotate("text", x = 0.1, y = 1.4, label = "Low Dependency\nHigh Baran",
           size = 3, color = "grey40", fontface = "italic") +
  annotate("text", x = 0.9, y = 1.4, label = "High Dependency\nHigh Baran",
           size = 3, color = "grey40", fontface = "italic") +
  annotate("text", x = 0.1, y = 0.1, label = "Low Dependency\nLow Baran",
           size = 3, color = "grey40", fontface = "italic") +
  annotate("text", x = 0.9, y = 0.1, label = "High Dependency\nLow Baran",
           size = 3, color = "grey40", fontface = "italic") +
  theme_baran() +
  theme(legend.position = "right")

ggsave(
  "03_outputs/visualizations_baran/Fig03_SDI_vs_Baran_Scatter_Quadrants.png",
  plot = p3, width = 12, height = 8, dpi = 300, bg = "transparent"
)

cat("✓ Saved: Fig03_SDI_vs_Baran_Scatter_Quadrants.png\n")

################################################################################
# 9. VISUALIZATION 4: BARAN vs INVESTMENT RATE
################################################################################

cat("\n📊 Creating Visualization 4: Baran Ratio vs Investment Rate...\n")

p4 <- ggplot(data_baran %>% filter(!is.na(SDI_Category)),
             aes(x = INVESTMENT_INTENSITY, y = BARAN_RATIO, color = SDI_Category)) +
  geom_point(alpha = 0.6, size = 2.5) +
  geom_smooth(method = "lm", se = FALSE, linewidth = 0.8) +
  scale_color_manual(values = colors_5cat, name = "SDI Category") +
  scale_x_continuous(labels = percent_format(accuracy = 1)) +
  labs(
    title = "Baran Ratio vs Investment Rate by SDI Category (1996-2023)",
    subtitle = "Relationship between surplus utilization and investment intensity",
    x = "Investment Rate (GFK / Y)",
    y = "Baran Ratio (GFK / Surplus)",
    caption = "Source: SDI López (2025)"
  ) +
  theme_baran() +
  theme(legend.position = "right")

ggsave(
  "03_outputs/visualizations_baran/Fig04_Baran_vs_Investment_Rate.png",
  plot = p4, width = 12, height = 8, dpi = 300, bg = "transparent"
)

cat("✓ Saved: Fig04_Baran_vs_Investment_Rate.png\n")

################################################################################
# 10. VISUALIZATION 5: MARXIAN TRIANGLE (Wage Share vs Surplus Rate vs Baran)
################################################################################

cat("\n📊 Creating Visualization 5: Marxian Triangle Analysis...\n")

# Create 3-panel comparison
p5a <- ggplot(data_baran %>% filter(!is.na(SDI_Category)),
              aes(x = WAGE_SHARE, y = SURPLUS_RATE, color = SDI_Category)) +
  geom_point(alpha = 0.5, size = 2) +
  scale_color_manual(values = colors_5cat) +
  scale_x_continuous(labels = percent_format()) +
  scale_y_continuous(labels = percent_format()) +
  labs(x = "Wage Share", y = "Surplus Rate") +
  theme_baran() + theme(legend.position = "none")

p5b <- ggplot(data_baran %>% filter(!is.na(SDI_Category)),
              aes(x = SURPLUS_RATE, y = BARAN_RATIO, color = SDI_Category)) +
  geom_point(alpha = 0.5, size = 2) +
  scale_color_manual(values = colors_5cat) +
  scale_x_continuous(labels = percent_format()) +
  labs(x = "Surplus Rate", y = "Baran Ratio") +
  theme_baran() + theme(legend.position = "none")

p5c <- ggplot(data_baran %>% filter(!is.na(SDI_Category)),
              aes(x = WAGE_SHARE, y = BARAN_RATIO, color = SDI_Category)) +
  geom_point(alpha = 0.5, size = 2) +
  scale_color_manual(values = colors_5cat, name = "SDI Category") +
  scale_x_continuous(labels = percent_format()) +
  labs(x = "Wage Share", y = "Baran Ratio") +
  theme_baran() + theme(legend.position = "bottom")

library(gridExtra)
p5 <- grid.arrange(
  p5a, p5b, p5c, ncol = 3,
  top = grid::textGrob("Marxian Triangle: Wage Share, Surplus Rate, and Baran Ratio",
                       gp = grid::gpar(fontsize = 14, fontface = "bold"))
)

ggsave(
  "03_outputs/visualizations_baran/Fig05_Marxian_Triangle_Analysis.png",
  plot = p5, width = 16, height = 6, dpi = 300, bg = "transparent"
)

cat("✓ Saved: Fig05_Marxian_Triangle_Analysis.png\n")

################################################################################
# 11. EXPORT COMPLETE DATASET
################################################################################

cat("\n💾 Exporting complete Baran Ratio dataset...\n")

data_baran_export <- data_baran %>%
  select(pais, year, SDI, SDI_Category, Y, WS, GFK, SURPLUS, BARAN_RATIO,
         WAGE_SHARE, SURPLUS_RATE, INVESTMENT_INTENSITY,
         surplus_positive, baran_valid, baran_problematic)

write_csv(data_baran_export, "03_outputs/reports_baran/Baran_Ratio_Complete.csv")
cat("✓ Exported: Baran_Ratio_Complete.csv\n")

# Export problematic cases
problematic_cases <- data_baran %>%
  filter(baran_problematic) %>%
  select(pais, year, SDI, SDI_Category, BARAN_RATIO, SURPLUS, GFK, Y, WS) %>%
  arrange(desc(BARAN_RATIO))

write_csv(problematic_cases, "03_outputs/reports_baran/Baran_Problematic_Cases.csv")
cat("✓ Exported: Baran_Problematic_Cases.csv (", nrow(problematic_cases), " cases)\n")

################################################################################
# 12. GENERATE YAML REPORT
################################################################################

cat("\n📝 Generating YAML report...\n")

# Prepare YAML structure
yaml_report <- list(
  metadata = list(
    title = "Baran Ratio Analysis Report",
    author = "Dr. Emiliano López - CONICET-UNLP",
    project = "SDI López (2025)",
    date = format(Sys.time(), "%Y-%m-%d %H:%M:%S"),
    formula = "Baran Ratio = GFK / (Y - WS)"
  ),

  dataset_info = list(
    period = paste(min(data_baran$year), max(data_baran$year), sep = "-"),
    total_observations = nrow(data_baran),
    countries = length(unique(data_baran$pais)),
    valid_ratios = sum(data_baran$baran_valid, na.rm = TRUE),
    problematic_cases = sum(data_baran$baran_problematic, na.rm = TRUE)
  ),

  global_statistics = list(
    baran_ratio = list(
      mean = mean(data_baran$BARAN_RATIO, na.rm = TRUE),
      median = median(data_baran$BARAN_RATIO, na.rm = TRUE),
      sd = sd(data_baran$BARAN_RATIO, na.rm = TRUE),
      min = min(data_baran$BARAN_RATIO, na.rm = TRUE),
      max = max(data_baran$BARAN_RATIO, na.rm = TRUE),
      q25 = quantile(data_baran$BARAN_RATIO, 0.25, na.rm = TRUE),
      q75 = quantile(data_baran$BARAN_RATIO, 0.75, na.rm = TRUE)
    ),
    surplus_rate = list(
      mean = mean(data_baran$SURPLUS_RATE, na.rm = TRUE),
      median = median(data_baran$SURPLUS_RATE, na.rm = TRUE)
    ),
    wage_share = list(
      mean = mean(data_baran$WAGE_SHARE, na.rm = TRUE),
      median = median(data_baran$WAGE_SHARE, na.rm = TRUE)
    ),
    investment_intensity = list(
      mean = mean(data_baran$INVESTMENT_INTENSITY, na.rm = TRUE),
      median = median(data_baran$INVESTMENT_INTENSITY, na.rm = TRUE)
    )
  ),

  by_sdi_category = lapply(split(baran_by_category, baran_by_category$SDI_Category), function(x) {
    list(
      n_observations = as.integer(x$n_obs),
      n_countries = as.integer(x$n_countries),
      mean_baran_ratio = x$mean_baran,
      median_baran_ratio = x$median_baran,
      sd_baran_ratio = x$sd_baran,
      mean_surplus_rate = x$mean_surplus_rate,
      mean_wage_share = x$mean_wage_share,
      mean_investment_intensity = x$mean_investment
    )
  }),

  top_countries = list(
    highest_baran = lapply(1:10, function(i) {
      list(
        country = baran_by_country$pais[i],
        category = baran_by_country$SDI_Category[i],
        mean_baran_ratio = baran_by_country$mean_baran[i],
        mean_sdi = baran_by_country$mean_sdi[i]
      )
    }),
    lowest_baran = lapply((nrow(baran_by_country)-9):nrow(baran_by_country), function(i) {
      list(
        country = baran_by_country$pais[i],
        category = baran_by_country$SDI_Category[i],
        mean_baran_ratio = baran_by_country$mean_baran[i],
        mean_sdi = baran_by_country$mean_sdi[i]
      )
    })
  ),

  correlations = list(
    sdi_vs_baran = cor(data_baran$SDI, data_baran$BARAN_RATIO, use = "complete.obs"),
    baran_vs_investment = cor(data_baran$BARAN_RATIO, data_baran$INVESTMENT_INTENSITY, use = "complete.obs"),
    wage_share_vs_surplus = cor(data_baran$WAGE_SHARE, data_baran$SURPLUS_RATE, use = "complete.obs")
  ),

  visualizations = list(
    "Fig01_Baran_Distribution_by_SDI_Category.png",
    "Fig02_Baran_Temporal_Evolution_by_Category.png",
    "Fig03_SDI_vs_Baran_Scatter_Quadrants.png",
    "Fig04_Baran_vs_Investment_Rate.png",
    "Fig05_Marxian_Triangle_Analysis.png"
  ),

  data_files = list(
    "Baran_Ratio_Complete.csv",
    "Baran_by_SDI_Category.csv",
    "Baran_by_Country.csv",
    "Baran_Temporal_by_Category.csv",
    "Baran_Problematic_Cases.csv"
  )
)

# Write YAML
write_yaml(yaml_report, "03_outputs/reports_baran/BARAN_RATIO_RESULTS.yaml")
cat("✓ YAML report saved: BARAN_RATIO_RESULTS.yaml\n")

################################################################################
# FINAL SUMMARY
################################################################################

cat("\n╔════════════════════════════════════════════════════════════════╗\n")
cat("║              ✅ BARAN RATIO ANALYSIS COMPLETED                 ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

cat("📊 VISUALIZATIONS CREATED:\n")
cat("   1. Distribution by SDI Category (boxplot)\n")
cat("   2. Temporal Evolution by Category (time series)\n")
cat("   3. SDI vs Baran Scatter with Quadrants\n")
cat("   4. Baran vs Investment Rate\n")
cat("   5. Marxian Triangle Analysis\n\n")

cat("📄 DATA FILES EXPORTED:\n")
cat("   - Baran_Ratio_Complete.csv (", nrow(data_baran_export), " observations)\n")
cat("   - Baran_by_SDI_Category.csv\n")
cat("   - Baran_by_Country.csv\n")
cat("   - Baran_Temporal_by_Category.csv\n")
cat("   - Baran_Problematic_Cases.csv\n")
cat("   - BARAN_RATIO_RESULTS.yaml\n\n")

cat("📁 OUTPUTS LOCATION:\n")
cat("   Visualizations: 03_outputs/visualizations_baran/\n")
cat("   Reports: 03_outputs/reports_baran/\n\n")

cat("KEY FINDINGS:\n")
cat("   Mean Baran Ratio:", round(mean(data_baran$BARAN_RATIO, na.rm = TRUE), 3), "\n")
cat("   Median Baran Ratio:", round(median(data_baran$BARAN_RATIO, na.rm = TRUE), 3), "\n")
cat("   SDI-Baran Correlation:", round(cor_sdi_baran, 3), "\n")
cat("   Problematic cases (>1.0):", sum(data_baran$baran_problematic), "\n\n")

cat("═══════════════════════════════════════════════════════════════════\n")
cat("Analysis completed successfully!\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")
