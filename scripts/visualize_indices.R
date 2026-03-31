#!/usr/bin/env Rscript
# ============================================================================
# Script: visualize_indices.R
# Purpose: Generar visualizaciones completas de ESR, CH, SMC
# Author: Dependency Lab 3.0
# Date: 2026-03-23
# ============================================================================

# Cargar librerías
suppressPackageStartupMessages({
  library(dplyr)
  library(tidyr)
  library(readr)
  library(ggplot2)
  library(scales)
  library(gridExtra)
})

# Configuración
cat("=== VISUALIZACIÓN DE ÍNDICES ESR, CH, SMC ===\n")
cat("Fecha:", Sys.Date(), "\n\n")

# Definir rutas
base_path <- "/Users/emiliano/Desktop/Dependency_Lab_3.0"
data_path <- file.path(base_path, "data/processed")
viz_path <- file.path(base_path, "reports/visualizations")

# Crear directorio de visualizaciones
dir.create(viz_path, showWarnings = FALSE, recursive = TRUE)

# Configuración de tema ggplot
theme_set(theme_minimal(base_size = 12) +
  theme(
    plot.title = element_text(face = "bold", size = 14),
    plot.subtitle = element_text(size = 11, color = "gray40"),
    axis.title = element_text(face = "bold"),
    legend.position = "bottom",
    panel.grid.minor = element_blank()
  ))

# Colores personalizados
colors_indices <- c(
  "ESR" = "#2E86AB",
  "CH" = "#A23B72",
  "SMC" = "#F18F01"
)

# ============================================================================
# 1. CARGAR DATOS
# ============================================================================

cat("1. Cargando datos consolidados...\n")

# Datos en formato largo
indices_long <- read_csv(
  file.path(data_path, paste0("INDICES_CONSOLIDADOS_LONG_", Sys.Date(), ".csv")),
  show_col_types = FALSE
)

# Datos en formato ancho
indices_wide <- read_csv(
  file.path(data_path, paste0("INDICES_CONSOLIDADOS_WIDE_", Sys.Date(), ".csv")),
  show_col_types = FALSE
)

cat("   ✓ Datos cargados:", nrow(indices_long), "observaciones\n\n")

# ============================================================================
# 2. DISTRIBUCIONES (BOXPLOTS)
# ============================================================================

cat("2. Generando boxplots de distribuciones...\n")

p_boxplot <- ggplot(indices_long, aes(x = variable, y = value, fill = variable)) +
  geom_boxplot(alpha = 0.7, outlier.shape = 16, outlier.alpha = 0.5) +
  scale_fill_manual(values = colors_indices) +
  labs(
    title = "Distribución de Índices ESR, CH y SMC",
    subtitle = "Período 1996-2023, 42 países",
    x = "Índice",
    y = "Valor (escala 0-1)",
    caption = "Dependency Lab 3.0 | 2026-03-23"
  ) +
  theme(legend.position = "none") +
  coord_flip()

ggsave(
  filename = file.path(viz_path, "01_boxplots_indices.png"),
  plot = p_boxplot,
  width = 10,
  height = 6,
  dpi = 300
)
cat("   ✓ Guardado: 01_boxplots_indices.png\n")

# ============================================================================
# 3. EVOLUCIÓN TEMPORAL (MEDIAS GLOBALES)
# ============================================================================

cat("3. Generando serie temporal de medias globales...\n")

temporal_means <- indices_long %>%
  group_by(variable, year) %>%
  summarise(
    mean_value = mean(value, na.rm = TRUE),
    sd_value = sd(value, na.rm = TRUE),
    n = n(),
    se = sd_value / sqrt(n),
    .groups = "drop"
  )

p_temporal <- ggplot(temporal_means, aes(x = year, y = mean_value, color = variable)) +
  geom_line(size = 1.2) +
  geom_point(size = 2, alpha = 0.7) +
  geom_ribbon(
    aes(ymin = mean_value - se, ymax = mean_value + se, fill = variable),
    alpha = 0.2,
    color = NA
  ) +
  scale_color_manual(values = colors_indices, name = "Índice") +
  scale_fill_manual(values = colors_indices, name = "Índice") +
  scale_x_continuous(breaks = seq(1996, 2024, 4)) +
  labs(
    title = "Evolución Temporal de los Índices (Media Global)",
    subtitle = "Con intervalos de error estándar",
    x = "Año",
    y = "Valor Promedio (0-1)",
    caption = "Dependency Lab 3.0 | 2026-03-23"
  )

ggsave(
  filename = file.path(viz_path, "02_temporal_evolution.png"),
  plot = p_temporal,
  width = 12,
  height = 7,
  dpi = 300
)
cat("   ✓ Guardado: 02_temporal_evolution.png\n")

# ============================================================================
# 4. HEATMAP DE CORRELACIONES
# ============================================================================

cat("4. Generando heatmap de correlaciones...\n")

# Calcular matriz de correlaciones
cor_data <- indices_wide %>%
  select(ESR_index, CH_index, SMC_index) %>%
  na.omit()

cor_matrix <- cor(cor_data)

# Convertir a formato largo para ggplot
cor_long <- as.data.frame(as.table(cor_matrix))
names(cor_long) <- c("Variable1", "Variable2", "Correlation")

# Limpiar nombres
cor_long <- cor_long %>%
  mutate(
    Variable1 = gsub("_index", "", Variable1),
    Variable2 = gsub("_index", "", Variable2)
  )

p_heatmap <- ggplot(cor_long, aes(x = Variable1, y = Variable2, fill = Correlation)) +
  geom_tile(color = "white", size = 1.5) +
  geom_text(aes(label = round(Correlation, 3)), size = 6, fontface = "bold") +
  scale_fill_gradient2(
    low = "#d73027",
    mid = "#ffffbf",
    high = "#1a9850",
    midpoint = 0,
    limits = c(-1, 1),
    name = "Correlación"
  ) +
  labs(
    title = "Matriz de Correlaciones entre Índices",
    subtitle = "Correlación de Pearson (n = observaciones completas)",
    caption = "Dependency Lab 3.0 | 2026-03-23"
  ) +
  theme(
    axis.title = element_blank(),
    axis.text = element_text(size = 12, face = "bold"),
    panel.grid = element_blank()
  ) +
  coord_fixed()

ggsave(
  filename = file.path(viz_path, "03_correlation_heatmap.png"),
  plot = p_heatmap,
  width = 8,
  height = 8,
  dpi = 300
)
cat("   ✓ Guardado: 03_correlation_heatmap.png\n")

# ============================================================================
# 5. SCATTERPLOTS DE CORRELACIONES
# ============================================================================

cat("5. Generando scatterplots de correlaciones...\n")

# ESR vs CH
p_esr_ch <- ggplot(indices_wide %>% filter(!is.na(ESR_index) & !is.na(CH_index)),
                   aes(x = ESR_index, y = CH_index)) +
  geom_point(alpha = 0.4, size = 2, color = "#2E86AB") +
  geom_smooth(method = "lm", se = TRUE, color = "#A23B72", fill = "#A23B72", alpha = 0.2) +
  labs(
    title = "ESR vs CH",
    subtitle = sprintf("r = %.3f", cor(indices_wide$ESR_index, indices_wide$CH_index, use = "complete.obs")),
    x = "ESR (Reproducción Social)",
    y = "CH (Jerarquía Monetaria)"
  )

# ESR vs SMC
p_esr_smc <- ggplot(indices_wide %>% filter(!is.na(ESR_index) & !is.na(SMC_index)),
                    aes(x = ESR_index, y = SMC_index)) +
  geom_point(alpha = 0.4, size = 2, color = "#2E86AB") +
  geom_smooth(method = "lm", se = TRUE, color = "#F18F01", fill = "#F18F01", alpha = 0.2) +
  labs(
    title = "ESR vs SMC",
    subtitle = sprintf("r = %.3f", cor(indices_wide$ESR_index, indices_wide$SMC_index, use = "complete.obs")),
    x = "ESR (Reproducción Social)",
    y = "SMC (Capacidad Estatal)"
  )

# CH vs SMC
p_ch_smc <- ggplot(indices_wide %>% filter(!is.na(CH_index) & !is.na(SMC_index)),
                   aes(x = CH_index, y = SMC_index)) +
  geom_point(alpha = 0.4, size = 2, color = "#A23B72") +
  geom_smooth(method = "lm", se = TRUE, color = "#F18F01", fill = "#F18F01", alpha = 0.2) +
  labs(
    title = "CH vs SMC",
    subtitle = sprintf("r = %.3f", cor(indices_wide$CH_index, indices_wide$SMC_index, use = "complete.obs")),
    x = "CH (Jerarquía Monetaria)",
    y = "SMC (Capacidad Estatal)"
  )

# Combinar en un grid
p_scatter_grid <- grid.arrange(p_esr_ch, p_esr_smc, p_ch_smc, ncol = 3)

ggsave(
  filename = file.path(viz_path, "04_scatterplots_correlations.png"),
  plot = p_scatter_grid,
  width = 18,
  height = 6,
  dpi = 300
)
cat("   ✓ Guardado: 04_scatterplots_correlations.png\n")

# ============================================================================
# 6. RANKINGS DE PAÍSES (TOP 15 Y BOTTOM 15)
# ============================================================================

cat("6. Generando rankings de países...\n")

# Calcular promedios por país
country_means <- indices_long %>%
  group_by(iso3, country, variable) %>%
  summarise(mean_value = mean(value, na.rm = TRUE), .groups = "drop")

# Función para crear gráfico de ranking
create_ranking_plot <- function(var_name, color) {
  var_data <- country_means %>%
    filter(variable == var_name) %>%
    arrange(desc(mean_value))

  top_15 <- head(var_data, 15)
  bottom_15 <- tail(var_data, 15)

  combined <- bind_rows(
    top_15 %>% mutate(group = "Top 15"),
    bottom_15 %>% mutate(group = "Bottom 15")
  ) %>%
    mutate(country = factor(country, levels = country[order(mean_value)]))

  ggplot(combined, aes(x = mean_value, y = country, fill = group)) +
    geom_col() +
    scale_fill_manual(values = c("Top 15" = color, "Bottom 15" = "gray60")) +
    labs(
      title = paste0("Ranking de Países: ", var_name),
      subtitle = "Promedio temporal (Top 15 y Bottom 15)",
      x = "Valor Promedio (0-1)",
      y = NULL,
      fill = "Grupo"
    ) +
    theme(axis.text.y = element_text(size = 9))
}

# ESR ranking
p_rank_esr <- create_ranking_plot("ESR", colors_indices["ESR"])
ggsave(
  filename = file.path(viz_path, "05_ranking_ESR.png"),
  plot = p_rank_esr,
  width = 10,
  height = 8,
  dpi = 300
)

# CH ranking
p_rank_ch <- create_ranking_plot("CH", colors_indices["CH"])
ggsave(
  filename = file.path(viz_path, "06_ranking_CH.png"),
  plot = p_rank_ch,
  width = 10,
  height = 8,
  dpi = 300
)

# SMC ranking
p_rank_smc <- create_ranking_plot("SMC", colors_indices["SMC"])
ggsave(
  filename = file.path(viz_path, "07_ranking_SMC.png"),
  plot = p_rank_smc,
  width = 10,
  height = 8,
  dpi = 300
)

cat("   ✓ Guardados rankings: 05-07_ranking_*.png\n")

# ============================================================================
# 7. COBERTURA TEMPORAL POR ÍNDICE
# ============================================================================

cat("7. Generando análisis de cobertura temporal...\n")

coverage <- indices_long %>%
  group_by(variable, year) %>%
  summarise(n_countries = n_distinct(iso3), .groups = "drop")

p_coverage <- ggplot(coverage, aes(x = year, y = n_countries, color = variable, group = variable)) +
  geom_line(size = 1.2) +
  geom_point(size = 2.5) +
  scale_color_manual(values = colors_indices, name = "Índice") +
  scale_x_continuous(breaks = seq(1996, 2024, 4)) +
  scale_y_continuous(breaks = seq(0, 50, 5)) +
  labs(
    title = "Cobertura Temporal de los Índices",
    subtitle = "Número de países con datos disponibles por año",
    x = "Año",
    y = "Número de Países",
    caption = "Dependency Lab 3.0 | 2026-03-23"
  )

ggsave(
  filename = file.path(viz_path, "08_temporal_coverage.png"),
  plot = p_coverage,
  width = 12,
  height = 7,
  dpi = 300
)
cat("   ✓ Guardado: 08_temporal_coverage.png\n")

# ============================================================================
# 8. DENSITY PLOTS
# ============================================================================

cat("8. Generando density plots...\n")

p_density <- ggplot(indices_long, aes(x = value, fill = variable)) +
  geom_density(alpha = 0.6) +
  scale_fill_manual(values = colors_indices, name = "Índice") +
  labs(
    title = "Distribución de Densidad de los Índices",
    subtitle = "Comparación de distribuciones (1996-2023)",
    x = "Valor (0-1)",
    y = "Densidad",
    caption = "Dependency Lab 3.0 | 2026-03-23"
  ) +
  theme(legend.position = "right")

ggsave(
  filename = file.path(viz_path, "09_density_plots.png"),
  plot = p_density,
  width = 12,
  height = 7,
  dpi = 300
)
cat("   ✓ Guardado: 09_density_plots.png\n")

# ============================================================================
# 9. SERIES TEMPORALES SELECCIONADAS (PAÍSES CLAVE)
# ============================================================================

cat("9. Generando series temporales de países seleccionados...\n")

# Seleccionar países clave
key_countries <- c("USA", "CHN", "DEU", "BRA", "IND", "MEX", "ARG", "KOR")

temporal_countries <- indices_long %>%
  filter(iso3 %in% key_countries)

p_temporal_countries <- ggplot(temporal_countries, aes(x = year, y = value, color = country)) +
  geom_line(size = 0.8) +
  geom_point(size = 1.5, alpha = 0.7) +
  facet_wrap(~variable, ncol = 1, scales = "free_y") +
  scale_x_continuous(breaks = seq(1996, 2024, 7)) +
  labs(
    title = "Evolución Temporal por País (Selección)",
    subtitle = "USA, China, Alemania, Brasil, India, México, Argentina, Corea del Sur",
    x = "Año",
    y = "Valor del Índice",
    color = "País",
    caption = "Dependency Lab 3.0 | 2026-03-23"
  ) +
  theme(legend.position = "bottom")

ggsave(
  filename = file.path(viz_path, "10_temporal_key_countries.png"),
  plot = p_temporal_countries,
  width = 14,
  height = 12,
  dpi = 300
)
cat("   ✓ Guardado: 10_temporal_key_countries.png\n")

# ============================================================================
# 10. SUMMARY STATISTICS PLOT
# ============================================================================

cat("10. Generando gráfico de estadísticas resumen...\n")

summary_stats <- indices_long %>%
  group_by(variable) %>%
  summarise(
    Mean = mean(value, na.rm = TRUE),
    Median = median(value, na.rm = TRUE),
    SD = sd(value, na.rm = TRUE),
    .groups = "drop"
  ) %>%
  pivot_longer(cols = c(Mean, Median, SD), names_to = "Statistic", values_to = "Value")

p_summary <- ggplot(summary_stats, aes(x = variable, y = Value, fill = Statistic)) +
  geom_col(position = "dodge", alpha = 0.8) +
  geom_text(
    aes(label = round(Value, 3)),
    position = position_dodge(width = 0.9),
    vjust = -0.5,
    size = 3.5
  ) +
  scale_fill_brewer(palette = "Set2") +
  labs(
    title = "Estadísticas Resumen por Índice",
    subtitle = "Media, Mediana y Desviación Estándar",
    x = "Índice",
    y = "Valor",
    fill = "Estadística",
    caption = "Dependency Lab 3.0 | 2026-03-23"
  ) +
  ylim(0, max(summary_stats$Value) * 1.15)

ggsave(
  filename = file.path(viz_path, "11_summary_statistics.png"),
  plot = p_summary,
  width = 10,
  height = 7,
  dpi = 300
)
cat("   ✓ Guardado: 11_summary_statistics.png\n")

# ============================================================================
# RESUMEN FINAL
# ============================================================================

cat("\n=== VISUALIZACIONES COMPLETADAS ===\n\n")
cat("Archivos generados en:", viz_path, "\n\n")
cat("  01. Boxplots de distribuciones\n")
cat("  02. Evolución temporal (medias globales)\n")
cat("  03. Heatmap de correlaciones\n")
cat("  04. Scatterplots de correlaciones\n")
cat("  05-07. Rankings de países por índice\n")
cat("  08. Cobertura temporal\n")
cat("  09. Density plots\n")
cat("  10. Series temporales países clave\n")
cat("  11. Estadísticas resumen\n\n")
cat("✓ Proceso de visualización completado exitosamente\n")
cat("Tiempo de ejecución:", format(Sys.time(), "%Y-%m-%d %H:%M:%S"), "\n")
