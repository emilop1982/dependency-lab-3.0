################################################################################
# 09_visualize_SDI_v2.0.R
# Genera visualizaciones clave del SDI v2.0 y sus componentes
# Dependency Lab 3.0
################################################################################

# Cargar librerías
library(tidyverse)
library(sf)
library(rnaturalearth)
library(rnaturalearthdata)
library(viridis)
library(patchwork)
library(scales)

# Crear directorio para visualizaciones si no existe
dir.create("reports/visualizations", recursive = TRUE, showWarnings = FALSE)

# =============================================================================
# 1. CARGAR DATOS
# =============================================================================

# Panel SDI v2.0
sdi_panel <- read_csv("data/processed/SDI_v2.0_PANEL.csv", show_col_types = FALSE)

# Ranking 2023
sdi_2023 <- read_csv("data/processed/SDI_v2.0_RANKING_2023.csv", show_col_types = FALSE)

# MACRODATABASE_V9 (para componentes adicionales)
v9 <- read_csv("data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv",
               show_col_types = FALSE)

# Datos geográficos
world <- ne_countries(scale = "medium", returnclass = "sf")

# =============================================================================
# 2. MAPA MUNDIAL: SDI v2.0 (2023)
# =============================================================================

cat("Generando mapa mundial SDI v2.0...\n")

# Preparar datos para el mapa
map_data <- sdi_2023 %>%
  mutate(iso3 = case_when(
    pais == "Republic of Korea" ~ "KOR",
    pais == "United Kingdom" ~ "GBR",
    pais == "United States" ~ "USA",
    TRUE ~ countrycode::countrycode(pais, "country.name", "iso3c")
  ))

# Unir con shapefile
world_sdi <- world %>%
  left_join(map_data, by = c("iso_a3" = "iso3"))

# Crear mapa
p1 <- ggplot(world_sdi) +
  geom_sf(aes(fill = SDI_v2.0), color = "white", size = 0.1) +
  scale_fill_viridis(
    option = "plasma",
    name = "SDI v2.0",
    na.value = "grey90",
    breaks = seq(0, 1, 0.2),
    labels = sprintf("%.1f", seq(0, 1, 0.2)),
    limits = c(0, 1)
  ) +
  labs(
    title = "Synthetic Dependency Index v2.0 (2023)",
    subtitle = "Higher values indicate greater structural dependency",
    caption = "Source: Dependency Lab 3.0 | N = 30 countries"
  ) +
  theme_minimal() +
  theme(
    plot.title = element_text(size = 14, face = "bold"),
    plot.subtitle = element_text(size = 10),
    legend.position = "bottom",
    legend.key.width = unit(2, "cm"),
    panel.grid = element_blank(),
    axis.text = element_blank()
  )

ggsave("reports/visualizations/map_SDI_v2.0_2023.png",
       p1, width = 12, height = 7, dpi = 300)

# =============================================================================
# 3. MAPAS DE COMPONENTES (2023)
# =============================================================================

cat("Generando mapas de componentes...\n")

# Preparar datos de componentes para 2023
comp_2023 <- v9 %>%
  filter(year == 2023) %>%
  select(iso3, FD_adj_v2, DD_adj_v2, CH_index, ESR_v2, SMC_index)

# Unir con shapefile
world_comp <- world %>%
  left_join(comp_2023, by = c("iso_a3" = "iso3"))

# Función para crear mapas de componentes
create_component_map <- function(data, var_name, var_label, color_option = "viridis") {
  ggplot(data) +
    geom_sf(aes(fill = !!sym(var_name)), color = "white", size = 0.1) +
    scale_fill_viridis(
      option = color_option,
      name = var_label,
      na.value = "grey90",
      limits = c(0, 1)
    ) +
    labs(title = paste(var_label, "(2023)")) +
    theme_minimal() +
    theme(
      plot.title = element_text(size = 11, face = "bold"),
      legend.position = "bottom",
      legend.key.width = unit(1.5, "cm"),
      panel.grid = element_blank(),
      axis.text = element_blank()
    )
}

# Crear mapas individuales
p_fd <- create_component_map(world_comp, "FD_adj_v2", "FD adjusted", "magma")
p_dd <- create_component_map(world_comp, "DD_adj_v2", "DD adjusted", "inferno")
p_ch <- create_component_map(world_comp, "CH_index", "Currency Hierarchy", "cividis")
p_esr <- create_component_map(world_comp, "ESR_v2", "ESR v2", "mako")
p_smc <- create_component_map(world_comp, "SMC_index", "State Capacity", "rocket")

# Combinar en panel
p_panel <- (p_fd | p_dd) / (p_ch | p_esr) / (p_smc | plot_spacer()) +
  plot_annotation(
    title = "SDI v2.0 Components (2023)",
    caption = "Source: Dependency Lab 3.0",
    theme = theme(plot.title = element_text(size = 14, face = "bold"))
  )

ggsave("reports/visualizations/maps_components_2023.png",
       p_panel, width = 14, height = 12, dpi = 300)

# =============================================================================
# 4. SERIES TEMPORALES: PAÍSES CLAVE
# =============================================================================

cat("Generando series temporales...\n")

# Seleccionar países clave (alto, medio, bajo SDI)
paises_clave <- c(
  "Mexico", "Thailand", "Colombia",      # Alto SDI
  "Brazil", "India", "Japan",            # Medio SDI
  "United States", "Germany", "China"    # Bajo SDI
)

# Filtrar panel
ts_data <- sdi_panel %>%
  filter(pais %in% paises_clave)

# Serie temporal SDI
p_ts_sdi <- ggplot(ts_data, aes(x = year, y = SDI_v2.0, color = pais)) +
  geom_line(size = 0.8) +
  geom_point(size = 1.5) +
  scale_color_viridis_d(name = "Country") +
  scale_y_continuous(limits = c(0, 1), breaks = seq(0, 1, 0.2)) +
  labs(
    title = "SDI v2.0 Evolution (2001-2023)",
    subtitle = "Selected countries by dependency level",
    x = "Year",
    y = "SDI v2.0"
  ) +
  theme_minimal() +
  theme(
    plot.title = element_text(size = 12, face = "bold"),
    legend.position = "right",
    panel.grid.minor = element_blank()
  )

ggsave("reports/visualizations/timeseries_SDI_v2.0_selected.png",
       p_ts_sdi, width = 10, height = 6, dpi = 300)

# Series temporales de componentes para países clave
ts_comp <- v9 %>%
  filter(pais %in% paises_clave, year >= 2001) %>%
  select(pais, year, FD_adj_v2, DD_adj_v2, CH_index, ESR_v2, SMC_index) %>%
  pivot_longer(cols = c(FD_adj_v2, DD_adj_v2, CH_index, ESR_v2, SMC_index),
               names_to = "component", values_to = "value")

# Etiquetas para componentes
comp_labels <- c(
  "FD_adj_v2" = "FD adjusted",
  "DD_adj_v2" = "DD adjusted",
  "CH_index" = "Currency Hierarchy",
  "ESR_v2" = "ESR v2",
  "SMC_index" = "State Capacity"
)

p_ts_comp <- ggplot(ts_comp, aes(x = year, y = value, color = pais)) +
  geom_line(size = 0.6) +
  facet_wrap(~ component, ncol = 2, labeller = labeller(component = comp_labels)) +
  scale_color_viridis_d(name = "Country") +
  scale_y_continuous(limits = c(0, 1)) +
  labs(
    title = "Component Evolution (2001-2023)",
    x = "Year",
    y = "Value"
  ) +
  theme_minimal() +
  theme(
    plot.title = element_text(size = 12, face = "bold"),
    legend.position = "bottom",
    strip.text = element_text(face = "bold"),
    panel.grid.minor = element_blank()
  )

ggsave("reports/visualizations/timeseries_components_selected.png",
       p_ts_comp, width = 12, height = 10, dpi = 300)

# =============================================================================
# 5. SCATTER PLOTS: RELACIONES ENTRE COMPONENTES
# =============================================================================

cat("Generando scatter plots de componentes...\n")

# Datos 2023 para scatter plots
scatter_2023 <- v9 %>%
  filter(year == 2023) %>%
  select(pais, SDI_v2.0, FD_adj_v2, DD_adj_v2, CH_index, ESR_v2, SMC_index)

# CH vs FD_adj
p_ch_fd <- ggplot(scatter_2023, aes(x = CH_index, y = FD_adj_v2, label = pais)) +
  geom_point(aes(color = SDI_v2.0), size = 3, alpha = 0.7) +
  geom_smooth(method = "lm", se = TRUE, color = "blue", linetype = "dashed", size = 0.5) +
  scale_color_viridis(name = "SDI v2.0", limits = c(0, 1)) +
  labs(
    title = "Currency Hierarchy vs Financial Dependency (2023)",
    subtitle = sprintf("Correlation: %.3f | N = %d",
                      cor(scatter_2023$CH_index, scatter_2023$FD_adj_v2, use = "complete.obs"),
                      nrow(scatter_2023)),
    x = "Currency Hierarchy Index",
    y = "Financial Dependency (adjusted)"
  ) +
  theme_minimal() +
  theme(plot.title = element_text(size = 11, face = "bold"))

# ESR vs DD_adj
p_esr_dd <- ggplot(scatter_2023, aes(x = ESR_v2, y = DD_adj_v2, label = pais)) +
  geom_point(aes(color = SDI_v2.0), size = 3, alpha = 0.7) +
  geom_smooth(method = "lm", se = TRUE, color = "red", linetype = "dashed", size = 0.5) +
  scale_color_viridis(name = "SDI v2.0", limits = c(0, 1)) +
  labs(
    title = "Expanded Social Reproduction vs Distributive Dependency (2023)",
    subtitle = sprintf("Correlation: %.3f | N = %d",
                      cor(scatter_2023$ESR_v2, scatter_2023$DD_adj_v2, use = "complete.obs"),
                      nrow(scatter_2023)),
    x = "ESR v2 Index",
    y = "Distributive Dependency (adjusted)"
  ) +
  theme_minimal() +
  theme(plot.title = element_text(size = 11, face = "bold"))

# SMC vs SDI
p_smc_sdi <- ggplot(scatter_2023, aes(x = SMC_index, y = SDI_v2.0, label = pais)) +
  geom_point(aes(color = SDI_v2.0), size = 3, alpha = 0.7) +
  geom_smooth(method = "lm", se = TRUE, color = "darkgreen", linetype = "dashed", size = 0.5) +
  scale_color_viridis(name = "SDI v2.0", limits = c(0, 1)) +
  labs(
    title = "State Mediating Capacity vs SDI v2.0 (2023)",
    subtitle = sprintf("Correlation: %.3f | N = %d",
                      cor(scatter_2023$SMC_index, scatter_2023$SDI_v2.0, use = "complete.obs"),
                      nrow(scatter_2023)),
    x = "State Mediating Capacity Index",
    y = "SDI v2.0"
  ) +
  theme_minimal() +
  theme(plot.title = element_text(size = 11, face = "bold"))

# Guardar scatter plots
ggsave("reports/visualizations/scatter_CH_vs_FD.png", p_ch_fd, width = 8, height = 6, dpi = 300)
ggsave("reports/visualizations/scatter_ESR_vs_DD.png", p_esr_dd, width = 8, height = 6, dpi = 300)
ggsave("reports/visualizations/scatter_SMC_vs_SDI.png", p_smc_sdi, width = 8, height = 6, dpi = 300)

# Panel combinado de scatter plots
p_scatter_panel <- (p_ch_fd / p_esr_dd / p_smc_sdi) +
  plot_annotation(
    title = "Component Relationships (2023)",
    caption = "Source: Dependency Lab 3.0",
    theme = theme(plot.title = element_text(size = 14, face = "bold"))
  )

ggsave("reports/visualizations/scatter_components_panel.png",
       p_scatter_panel, width = 10, height = 14, dpi = 300)

# =============================================================================
# 6. DISTRIBUCIÓN SDI v2.0
# =============================================================================

cat("Generando visualización de distribución...\n")

# Histograma + densidad
p_dist <- ggplot(sdi_2023, aes(x = SDI_v2.0)) +
  geom_histogram(aes(y = ..density..), bins = 15, fill = "steelblue", alpha = 0.6, color = "black") +
  geom_density(color = "darkblue", size = 1) +
  geom_vline(aes(xintercept = mean(SDI_v2.0)), color = "red", linetype = "dashed", size = 0.8) +
  geom_vline(aes(xintercept = median(SDI_v2.0)), color = "orange", linetype = "dashed", size = 0.8) +
  annotate("text", x = mean(sdi_2023$SDI_v2.0) + 0.05, y = 2.5,
           label = paste0("Mean: ", round(mean(sdi_2023$SDI_v2.0), 3)), color = "red", size = 3.5) +
  annotate("text", x = median(sdi_2023$SDI_v2.0) + 0.05, y = 2.3,
           label = paste0("Median: ", round(median(sdi_2023$SDI_v2.0), 3)), color = "orange", size = 3.5) +
  labs(
    title = "SDI v2.0 Distribution (2023)",
    subtitle = paste0("N = ", nrow(sdi_2023), " countries | SD = ", round(sd(sdi_2023$SDI_v2.0), 3)),
    x = "SDI v2.0",
    y = "Density"
  ) +
  theme_minimal() +
  theme(plot.title = element_text(size = 12, face = "bold"))

ggsave("reports/visualizations/distribution_SDI_v2.0_2023.png",
       p_dist, width = 8, height = 6, dpi = 300)

# =============================================================================
# 7. RANKING VISUAL
# =============================================================================

cat("Generando visualización de ranking...\n")

# Top 15 y Bottom 15
p_rank <- sdi_2023 %>%
  mutate(pais = fct_reorder(pais, SDI_v2.0)) %>%
  ggplot(aes(x = SDI_v2.0, y = pais)) +
  geom_col(aes(fill = SDI_v2.0), show.legend = FALSE) +
  scale_fill_viridis(option = "plasma", direction = -1) +
  geom_text(aes(label = sprintf("%.3f", SDI_v2.0)), hjust = -0.1, size = 2.5) +
  scale_x_continuous(limits = c(0, 1), expand = expansion(mult = c(0, 0.15))) +
  labs(
    title = "SDI v2.0 Ranking (2023)",
    subtitle = "All 30 countries ordered by dependency level",
    x = "SDI v2.0",
    y = NULL
  ) +
  theme_minimal() +
  theme(
    plot.title = element_text(size = 12, face = "bold"),
    axis.text.y = element_text(size = 8),
    panel.grid.major.y = element_blank()
  )

ggsave("reports/visualizations/ranking_SDI_v2.0_2023.png",
       p_rank, width = 8, height = 10, dpi = 300)

# =============================================================================
# RESUMEN
# =============================================================================

cat("\n========================================\n")
cat("VISUALIZACIONES GENERADAS:\n")
cat("========================================\n")
cat("✓ Mapa mundial SDI v2.0 (2023)\n")
cat("✓ Mapas de componentes (FD, DD, CH, ESR, SMC)\n")
cat("✓ Series temporales SDI v2.0 (países seleccionados)\n")
cat("✓ Series temporales de componentes\n")
cat("✓ Scatter plots: CH vs FD, ESR vs DD, SMC vs SDI\n")
cat("✓ Distribución SDI v2.0 (histograma + densidad)\n")
cat("✓ Ranking visual completo\n")
cat("\nArchivos guardados en: reports/visualizations/\n")
cat("========================================\n")
