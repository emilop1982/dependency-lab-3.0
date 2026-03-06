#!/usr/bin/env Rscript
################################################################################
# SDI v1.5 - SERIES TEMPORALES Y TRAYECTORIAS
################################################################################
# Genera visualizaciones de evolución temporal del SDI y sus dimensiones
#
# Input:  - SDI_v1.5_PANEL.csv
# Output: - Gráficos de series temporales por país y región
#         - Análisis de trayectorias y convergencia
#         - Comparaciones regionales
################################################################################

suppressPackageStartupMessages({
  library(dplyr)
  library(readr)
  library(ggplot2)
  library(tidyr)
  library(viridis)
})

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║    SDI v1.5 - SERIES TEMPORALES                               ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# Cargar datos
panel <- read_csv("01_data/processed/SDI_v1.5_PANEL.csv", show_col_types = FALSE)

# Crear directorio de salida
output_dir <- "03_outputs/05_MARCH_2026_FINAL/time_series"
dir.create(output_dir, showWarnings = FALSE, recursive = TRUE)

cat(sprintf("📁 Output directory: %s\n\n", output_dir))

################################################################################
# 1. EVOLUCIÓN SDI - PAÍSES CLAVE
################################################################################

cat("📈 1. Evolución SDI - Países clave...\n")

key_countries <- c("Brazil", "China", "Argentina", "Mexico", "United States",
                   "Germany", "India", "Malaysia", "Republic of Korea")

evolution_data <- panel %>%
  filter(pais %in% key_countries, year >= 2000)

p1 <- ggplot(evolution_data, aes(x = year, y = SDI, color = pais)) +
  geom_line(linewidth = 1.2) +
  geom_point(size = 2) +
  scale_color_viridis_d(option = "turbo", name = "Country") +
  labs(
    title = "SDI v1.5 Evolution - Key Countries",
    subtitle = "2000-2023",
    x = "Year",
    y = "Synthetic Dependency Index [0-1]",
    caption = "Source: SDI López (2025)"
  ) +
  theme_minimal() +
  theme(
    plot.title = element_text(face = "bold", size = 16, hjust = 0.5),
    plot.subtitle = element_text(size = 12, hjust = 0.5),
    legend.position = "bottom",
    panel.grid.minor = element_blank()
  )

ggsave(file.path(output_dir, "SDI_evolution_key_countries.png"),
       p1, width = 12, height = 7, dpi = 300)
cat("  ✓ SDI_evolution_key_countries.png\n")

################################################################################
# 2. EVOLUCIÓN POR DIMENSIONES - BRASIL
################################################################################

cat("📈 2. Evolución por dimensiones - Brasil...\n")

brazil_dims <- panel %>%
  filter(pais == "Brazil", year >= 2000) %>%
  select(year, CD, FD, PD, TD, ND, DD) %>%
  pivot_longer(-year, names_to = "dimension", values_to = "value")

p2 <- ggplot(brazil_dims, aes(x = year, y = value, color = dimension)) +
  geom_line(linewidth = 1.2) +
  geom_point(size = 2.5) +
  scale_color_viridis_d(option = "plasma", name = "Dimension") +
  labs(
    title = "Brazil - SDI v1.5 Dimensions Evolution",
    subtitle = "2000-2023",
    x = "Year",
    y = "Normalized Value [0-1]",
    caption = "Source: SDI López (2025)"
  ) +
  theme_minimal() +
  theme(
    plot.title = element_text(face = "bold", size = 16, hjust = 0.5),
    plot.subtitle = element_text(size = 12, hjust = 0.5),
    legend.position = "bottom"
  )

ggsave(file.path(output_dir, "Brazil_dimensions_evolution.png"),
       p2, width = 12, height = 7, dpi = 300)
cat("  ✓ Brazil_dimensions_evolution.png\n")

################################################################################
# 3. COMPARACIÓN REGIONAL - AMÉRICA LATINA
################################################################################

cat("📈 3. Comparación regional - América Latina...\n")

latam_countries <- c("Brazil", "Argentina", "Chile", "Colombia", "Mexico", "Peru")

latam_data <- panel %>%
  filter(pais %in% latam_countries, year >= 2000)

p3 <- ggplot(latam_data, aes(x = year, y = SDI, color = pais)) +
  geom_line(linewidth = 1.2) +
  geom_point(size = 2) +
  scale_color_viridis_d(option = "viridis", name = "Country") +
  labs(
    title = "SDI v1.5 - Latin America Evolution",
    subtitle = "2000-2023",
    x = "Year",
    y = "Synthetic Dependency Index [0-1]",
    caption = "Source: SDI López (2025)"
  ) +
  theme_minimal() +
  theme(
    plot.title = element_text(face = "bold", size = 16, hjust = 0.5),
    plot.subtitle = element_text(size = 12, hjust = 0.5),
    legend.position = "bottom"
  )

ggsave(file.path(output_dir, "LatAm_evolution.png"),
       p3, width = 12, height = 7, dpi = 300)
cat("  ✓ LatAm_evolution.png\n")

################################################################################
# 4. COMPARACIÓN REGIONAL - ASIA
################################################################################

cat("📈 4. Comparación regional - Asia...\n")

asia_countries <- c("China", "India", "Thailand", "Malaysia",
                    "Republic of Korea", "Japan")

asia_data <- panel %>%
  filter(pais %in% asia_countries, year >= 2000)

p4 <- ggplot(asia_data, aes(x = year, y = SDI, color = pais)) +
  geom_line(linewidth = 1.2) +
  geom_point(size = 2) +
  scale_color_viridis_d(option = "magma", name = "Country") +
  labs(
    title = "SDI v1.5 - Asia Evolution",
    subtitle = "2000-2023",
    x = "Year",
    y = "Synthetic Dependency Index [0-1]",
    caption = "Source: SDI López (2025)"
  ) +
  theme_minimal() +
  theme(
    plot.title = element_text(face = "bold", size = 16, hjust = 0.5),
    plot.subtitle = element_text(size = 12, hjust = 0.5),
    legend.position = "bottom"
  )

ggsave(file.path(output_dir, "Asia_evolution.png"),
       p4, width = 12, height = 7, dpi = 300)
cat("  ✓ Asia_evolution.png\n")

################################################################################
# 5. PANEL COMPARATIVO: TOP 5 vs BOTTOM 5
################################################################################

cat("📈 5. Panel comparativo: Top 5 vs Bottom 5...\n")

# Calcular promedio 1996-2023 para clasificar
averages <- panel %>%
  filter(year >= 1996, year <= 2023) %>%
  group_by(pais) %>%
  summarize(SDI_avg = mean(SDI, na.rm = TRUE), .groups = 'drop') %>%
  arrange(desc(SDI_avg))

top5 <- averages$pais[1:5]
bottom5 <- averages$pais[(nrow(averages)-4):nrow(averages)]

# Top 5
top5_data <- panel %>%
  filter(pais %in% top5, year >= 2000)

p5a <- ggplot(top5_data, aes(x = year, y = SDI, color = pais)) +
  geom_line(linewidth = 1.2) +
  geom_point(size = 2) +
  scale_color_viridis_d(option = "inferno", name = "Country") +
  labs(
    title = "Top 5 Most Dependent Countries",
    subtitle = "2000-2023",
    x = "Year",
    y = "SDI [0-1]"
  ) +
  ylim(0, 1) +
  theme_minimal() +
  theme(
    plot.title = element_text(face = "bold", size = 14, hjust = 0.5),
    legend.position = "bottom"
  )

# Bottom 5
bottom5_data <- panel %>%
  filter(pais %in% bottom5, year >= 2000)

p5b <- ggplot(bottom5_data, aes(x = year, y = SDI, color = pais)) +
  geom_line(linewidth = 1.2) +
  geom_point(size = 2) +
  scale_color_viridis_d(option = "cividis", name = "Country") +
  labs(
    title = "Top 5 Least Dependent Countries",
    subtitle = "2000-2023",
    x = "Year",
    y = "SDI [0-1]"
  ) +
  ylim(0, 1) +
  theme_minimal() +
  theme(
    plot.title = element_text(face = "bold", size = 14, hjust = 0.5),
    legend.position = "bottom"
  )

library(gridExtra)
p5 <- grid.arrange(p5a, p5b, ncol = 2,
                   top = grid::textGrob("SDI v1.5: Extreme Cases Comparison",
                                       gp = grid::gpar(fontsize = 16, fontface = "bold")))

ggsave(file.path(output_dir, "Extreme_cases_comparison.png"),
       p5, width = 14, height = 6, dpi = 300)
cat("  ✓ Extreme_cases_comparison.png\n")

################################################################################
# 6. FACET POR DIMENSIÓN - PAÍSES SELECCIONADOS
################################################################################

cat("📈 6. Facet por dimensión - Países seleccionados...\n")

selected_countries <- c("Brazil", "China", "United States", "Germany")

selected_dims <- panel %>%
  filter(pais %in% selected_countries, year >= 2000) %>%
  select(year, pais, CD, FD, PD, TD, ND, DD) %>%
  pivot_longer(cols = c(CD, FD, PD, TD, ND, DD),
               names_to = "dimension",
               values_to = "value")

p6 <- ggplot(selected_dims, aes(x = year, y = value, color = pais)) +
  geom_line(linewidth = 1) +
  facet_wrap(~ dimension, ncol = 3, scales = "free_y") +
  scale_color_viridis_d(option = "plasma", name = "Country") +
  labs(
    title = "SDI v1.5 Dimensions - Selected Countries",
    subtitle = "2000-2023 | Faceted by Dimension",
    x = "Year",
    y = "Value [0-1]",
    caption = "Source: SDI López (2025)"
  ) +
  theme_minimal() +
  theme(
    plot.title = element_text(face = "bold", size = 16, hjust = 0.5),
    plot.subtitle = element_text(size = 12, hjust = 0.5),
    legend.position = "bottom",
    strip.text = element_text(face = "bold", size = 11)
  )

ggsave(file.path(output_dir, "Dimensions_facet_selected_countries.png"),
       p6, width = 14, height = 10, dpi = 300)
cat("  ✓ Dimensions_facet_selected_countries.png\n")

cat("\n✅ SERIES TEMPORALES COMPLETADAS\n\n")
cat(sprintf("📁 Ubicación: %s\n\n", output_dir))
