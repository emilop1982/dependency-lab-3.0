################################################################################
# 10_visualize_regional_groups.R
# Genera visualizaciones específicas para agrupaciones regionales/estratégicas
# BRICS, LATAM, Asia, etc.
# Dependency Lab 3.0
################################################################################

# Cargar librerías
library(tidyverse)
library(viridis)
library(patchwork)
library(scales)

# Crear directorio si no existe
dir.create("reports/visualizations", recursive = TRUE, showWarnings = FALSE)

# =============================================================================
# 1. CARGAR DATOS
# =============================================================================

cat("Cargando datos...\n")

# MACRODATABASE_V9 (panel completo)
v9 <- read_csv("data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv",
               show_col_types = FALSE)

# =============================================================================
# 2. DEFINIR AGRUPACIONES
# =============================================================================

# BRICS
brics <- c("Brazil", "Russia", "India", "China", "South Africa")

# LATAM (países disponibles en la base)
latam <- c("Brazil", "Mexico", "Argentina", "Colombia", "Chile", "Peru")

# Asia-Pacífico (países disponibles)
asia <- c("China", "India", "Indonesia", "Japan", "Republic of Korea",
          "Malaysia", "Thailand", "Vietnam", "Philippines", "Singapore")

# Países centrales (comparación)
core <- c("United States", "Germany", "United Kingdom", "France", "Japan")

# =============================================================================
# 3. SERIES TEMPORALES BRICS - SDI v2.0
# =============================================================================

cat("Generando series temporales BRICS...\n")

# Filtrar datos BRICS
brics_data <- v9 %>%
  filter(pais %in% brics, year >= 2001) %>%
  select(pais, year, SDI_v2.0, FD_adj_v2, DD_adj_v2, CH_index, ESR_v2, SMC_index)

# Serie temporal SDI BRICS
p_brics_sdi <- ggplot(brics_data, aes(x = year, y = SDI_v2.0, color = pais)) +
  geom_line(linewidth = 1) +
  geom_point(size = 2) +
  scale_color_viridis_d(name = "Country", option = "plasma") +
  scale_y_continuous(limits = c(0, 1), breaks = seq(0, 1, 0.2)) +
  scale_x_continuous(breaks = seq(2001, 2023, 3)) +
  labs(
    title = "BRICS Countries: SDI v2.0 Evolution (2001-2023)",
    subtitle = "Structural Dependency Index trajectory",
    x = "Year",
    y = "SDI v2.0"
  ) +
  theme_minimal() +
  theme(
    plot.title = element_text(size = 13, face = "bold"),
    plot.subtitle = element_text(size = 10),
    legend.position = "right",
    panel.grid.minor = element_blank()
  )

ggsave("reports/visualizations/timeseries_BRICS_SDI.png",
       p_brics_sdi, width = 10, height = 6, dpi = 300)

# Serie temporal componentes BRICS
brics_comp <- brics_data %>%
  pivot_longer(cols = c(FD_adj_v2, DD_adj_v2, CH_index, ESR_v2, SMC_index),
               names_to = "component", values_to = "value")

comp_labels <- c(
  "FD_adj_v2" = "Financial Dependency",
  "DD_adj_v2" = "Distributive Dependency",
  "CH_index" = "Currency Hierarchy",
  "ESR_v2" = "Expanded Social Repr.",
  "SMC_index" = "State Capacity"
)

p_brics_comp <- ggplot(brics_comp, aes(x = year, y = value, color = pais)) +
  geom_line(linewidth = 0.7) +
  facet_wrap(~ component, ncol = 2,
             labeller = labeller(component = comp_labels)) +
  scale_color_viridis_d(name = "Country", option = "plasma") +
  scale_y_continuous(limits = c(0, 1)) +
  scale_x_continuous(breaks = seq(2001, 2023, 5)) +
  labs(
    title = "BRICS: Component Evolution (2001-2023)",
    x = "Year",
    y = "Index Value"
  ) +
  theme_minimal() +
  theme(
    plot.title = element_text(size = 13, face = "bold"),
    legend.position = "bottom",
    strip.text = element_text(face = "bold", size = 9),
    panel.grid.minor = element_blank()
  )

ggsave("reports/visualizations/timeseries_BRICS_components.png",
       p_brics_comp, width = 12, height = 10, dpi = 300)

# =============================================================================
# 4. SERIES TEMPORALES LATAM
# =============================================================================

cat("Generando series temporales LATAM...\n")

latam_data <- v9 %>%
  filter(pais %in% latam, year >= 2001) %>%
  select(pais, year, SDI_v2.0)

p_latam_sdi <- ggplot(latam_data, aes(x = year, y = SDI_v2.0, color = pais)) +
  geom_line(linewidth = 1) +
  geom_point(size = 2) +
  scale_color_viridis_d(name = "Country", option = "mako") +
  scale_y_continuous(limits = c(0, 1), breaks = seq(0, 1, 0.2)) +
  scale_x_continuous(breaks = seq(2001, 2023, 3)) +
  labs(
    title = "Latin America: SDI v2.0 Evolution (2001-2023)",
    subtitle = "Regional dependency patterns",
    x = "Year",
    y = "SDI v2.0"
  ) +
  theme_minimal() +
  theme(
    plot.title = element_text(size = 13, face = "bold"),
    plot.subtitle = element_text(size = 10),
    legend.position = "right",
    panel.grid.minor = element_blank()
  )

ggsave("reports/visualizations/timeseries_LATAM_SDI.png",
       p_latam_sdi, width = 10, height = 6, dpi = 300)

# =============================================================================
# 5. SERIES TEMPORALES ASIA-PACÍFICO
# =============================================================================

cat("Generando series temporales Asia-Pacífico...\n")

asia_data <- v9 %>%
  filter(pais %in% asia, year >= 2001) %>%
  select(pais, year, SDI_v2.0)

p_asia_sdi <- ggplot(asia_data, aes(x = year, y = SDI_v2.0, color = pais)) +
  geom_line(linewidth = 1) +
  geom_point(size = 1.5) +
  scale_color_viridis_d(name = "Country", option = "turbo") +
  scale_y_continuous(limits = c(0, 1), breaks = seq(0, 1, 0.2)) +
  scale_x_continuous(breaks = seq(2001, 2023, 3)) +
  labs(
    title = "Asia-Pacific: SDI v2.0 Evolution (2001-2023)",
    subtitle = "Diverse development pathways",
    x = "Year",
    y = "SDI v2.0"
  ) +
  theme_minimal() +
  theme(
    plot.title = element_text(size = 13, face = "bold"),
    plot.subtitle = element_text(size = 10),
    legend.position = "right",
    panel.grid.minor = element_blank()
  )

ggsave("reports/visualizations/timeseries_ASIA_SDI.png",
       p_asia_sdi, width = 10, height = 6, dpi = 300)

# =============================================================================
# 6. COMPARACIÓN REGIONAL: PROMEDIOS
# =============================================================================

cat("Generando comparación regional...\n")

# Calcular promedios regionales
regional_avg <- v9 %>%
  filter(year >= 2001) %>%
  mutate(region = case_when(
    pais %in% brics ~ "BRICS",
    pais %in% latam ~ "LATAM",
    pais %in% asia ~ "Asia-Pacific",
    pais %in% core ~ "Core",
    TRUE ~ "Other"
  )) %>%
  filter(region != "Other") %>%
  group_by(region, year) %>%
  summarise(
    SDI_mean = mean(SDI_v2.0, na.rm = TRUE),
    SDI_sd = sd(SDI_v2.0, na.rm = TRUE),
    n = n(),
    .groups = "drop"
  )

p_regional <- ggplot(regional_avg, aes(x = year, y = SDI_mean, color = region)) +
  geom_line(linewidth = 1.2) +
  geom_point(size = 2.5) +
  geom_ribbon(aes(ymin = SDI_mean - SDI_sd, ymax = SDI_mean + SDI_sd, fill = region),
              alpha = 0.15, color = NA) +
  scale_color_viridis_d(name = "Region") +
  scale_fill_viridis_d(name = "Region") +
  scale_y_continuous(limits = c(0, 1), breaks = seq(0, 1, 0.2)) +
  scale_x_continuous(breaks = seq(2001, 2023, 3)) +
  labs(
    title = "Regional Averages: SDI v2.0 (2001-2023)",
    subtitle = "Mean ± SD by regional grouping",
    x = "Year",
    y = "SDI v2.0 (Mean)"
  ) +
  theme_minimal() +
  theme(
    plot.title = element_text(size = 13, face = "bold"),
    plot.subtitle = element_text(size = 10),
    legend.position = "right",
    panel.grid.minor = element_blank()
  )

ggsave("reports/visualizations/timeseries_REGIONAL_comparison.png",
       p_regional, width = 11, height = 6, dpi = 300)

# =============================================================================
# 7. PANEL COMPARATIVO 2023: BRICS vs CORE
# =============================================================================

cat("Generando comparación BRICS vs Core 2023...\n")

brics_vs_core_2023 <- v9 %>%
  filter(year == 2023) %>%
  mutate(group = case_when(
    pais %in% brics ~ "BRICS",
    pais %in% core ~ "Core",
    TRUE ~ NA_character_
  )) %>%
  filter(!is.na(group)) %>%
  select(pais, group, SDI_v2.0, FD_adj_v2, DD_adj_v2, CH_index, ESR_v2, SMC_index) %>%
  pivot_longer(cols = c(SDI_v2.0, FD_adj_v2, DD_adj_v2, CH_index, ESR_v2, SMC_index),
               names_to = "indicator", values_to = "value")

indicator_labels <- c(
  "SDI_v2.0" = "SDI v2.0",
  "FD_adj_v2" = "Financial Dep.",
  "DD_adj_v2" = "Distributive Dep.",
  "CH_index" = "Currency Hier.",
  "ESR_v2" = "ESR v2",
  "SMC_index" = "State Capacity"
)

p_brics_core <- ggplot(brics_vs_core_2023,
                       aes(x = value, y = reorder(pais, value), fill = group)) +
  geom_col() +
  facet_wrap(~ indicator, ncol = 2, scales = "free_x",
             labeller = labeller(indicator = indicator_labels)) +
  scale_fill_manual(values = c("BRICS" = "#440154", "Core" = "#FDE725"),
                    name = "Group") +
  labs(
    title = "BRICS vs Core Countries: Indices Comparison (2023)",
    x = "Index Value",
    y = NULL
  ) +
  theme_minimal() +
  theme(
    plot.title = element_text(size = 13, face = "bold"),
    legend.position = "bottom",
    strip.text = element_text(face = "bold", size = 9),
    axis.text.y = element_text(size = 8),
    panel.grid.major.y = element_blank()
  )

ggsave("reports/visualizations/comparison_BRICS_vs_Core_2023.png",
       p_brics_core, width = 12, height = 14, dpi = 300)

# =============================================================================
# 8. TRAYECTORIAS INDIVIDUALES BRICS (Small Multiples)
# =============================================================================

cat("Generando trayectorias individuales BRICS...\n")

brics_traj <- v9 %>%
  filter(pais %in% brics, year >= 2001) %>%
  select(pais, year, SDI_v2.0, FD_adj_v2, DD_adj_v2, CH_index, ESR_v2, SMC_index) %>%
  pivot_longer(cols = c(SDI_v2.0, FD_adj_v2, DD_adj_v2, CH_index, ESR_v2, SMC_index),
               names_to = "indicator", values_to = "value")

p_brics_traj <- ggplot(brics_traj, aes(x = year, y = value, color = indicator)) +
  geom_line(linewidth = 0.8) +
  facet_wrap(~ pais, ncol = 3) +
  scale_color_viridis_d(name = "Indicator", option = "plasma",
                        labels = indicator_labels) +
  scale_y_continuous(limits = c(0, 1)) +
  scale_x_continuous(breaks = seq(2001, 2023, 7)) +
  labs(
    title = "BRICS Individual Trajectories (2001-2023)",
    subtitle = "All indices evolution by country",
    x = "Year",
    y = "Index Value"
  ) +
  theme_minimal() +
  theme(
    plot.title = element_text(size = 13, face = "bold"),
    plot.subtitle = element_text(size = 10),
    legend.position = "bottom",
    strip.text = element_text(face = "bold", size = 10),
    panel.grid.minor = element_blank()
  )

ggsave("reports/visualizations/trajectories_BRICS_individual.png",
       p_brics_traj, width = 14, height = 10, dpi = 300)

# =============================================================================
# RESUMEN
# =============================================================================

cat("\n========================================\n")
cat("VISUALIZACIONES REGIONALES GENERADAS:\n")
cat("========================================\n")
cat("✓ BRICS: Serie temporal SDI v2.0\n")
cat("✓ BRICS: Series temporales componentes\n")
cat("✓ LATAM: Serie temporal SDI v2.0\n")
cat("✓ Asia-Pacífico: Serie temporal SDI v2.0\n")
cat("✓ Comparación regional (promedios con SD)\n")
cat("✓ BRICS vs Core 2023 (panel comparativo)\n")
cat("✓ BRICS trayectorias individuales\n")
cat("\nArchivos guardados en: reports/visualizations/\n")
cat("========================================\n")
