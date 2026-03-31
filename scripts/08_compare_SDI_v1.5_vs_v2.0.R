#!/usr/bin/env Rscript
# ============================================================================
# TAREA: Análisis comparativo SDI v1.5 vs v2.0
# ============================================================================
# Objetivo: Comparar rankings, scatter plot, cambios por país
# ============================================================================

suppressPackageStartupMessages({
  library(dplyr)
  library(readr)
  library(ggplot2)
  library(tidyr)
})

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  Análisis Comparativo SDI v1.5 vs v2.0                        ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# ============================================================================
# 1. CARGAR DATOS
# ============================================================================

cat("📂 1. Cargando datos SDI v1.5 y v2.0\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# SDI v1.5
sdi_v1.5 <- read_csv("scripts/SDI-Lopez-2025/01_data/processed/SDI_v1.5_PANEL.csv",
                     show_col_types = FALSE) %>%
  rename(SDI_v1.5 = SDI)  # Renombrar para claridad
cat(sprintf("  ✓ SDI v1.5: %d observaciones\n", nrow(sdi_v1.5)))
cat(sprintf("     Período: %d-%d\n", min(sdi_v1.5$year), max(sdi_v1.5$year)))
cat(sprintf("     Países: %d\n\n", n_distinct(sdi_v1.5$pais)))

# SDI v2.0
sdi_v2.0 <- read_csv("data/processed/SDI_v2.0_PANEL.csv",
                     show_col_types = FALSE)
cat(sprintf("  ✓ SDI v2.0: %d observaciones\n", nrow(sdi_v2.0)))
cat(sprintf("     Período: %d-%d\n", min(sdi_v2.0$year), max(sdi_v2.0$year)))
cat(sprintf("     Países: %d\n\n", n_distinct(sdi_v2.0$iso3)))

# ============================================================================
# 2. IDENTIFICAR AÑO COMÚN Y PAÍSES COMUNES
# ============================================================================

cat("🔍 2. Identificando período y países comunes\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# Años comunes
years_v1.5 <- unique(sdi_v1.5$year)
years_v2.0 <- unique(sdi_v2.0$year)
years_common <- intersect(years_v1.5, years_v2.0)

cat(sprintf("  Años comunes: %d-%d (%d años)\n",
            min(years_common), max(years_common), length(years_common)))

# Países comunes (v1.5 usa "pais", v2.0 usa "pais" también)
countries_v1.5 <- unique(sdi_v1.5$pais)
countries_v2.0 <- unique(sdi_v2.0$pais)
countries_common <- intersect(countries_v1.5, countries_v2.0)

cat(sprintf("  Países comunes: %d\n", length(countries_common)))

# Países solo en v1.5
only_v1.5 <- setdiff(countries_v1.5, countries_v2.0)
if(length(only_v1.5) > 0) {
  cat(sprintf("  Solo en v1.5: %d países (%s)\n",
              length(only_v1.5), paste(head(only_v1.5, 5), collapse = ", ")))
}

# Países solo en v2.0
only_v2.0 <- setdiff(countries_v2.0, countries_v1.5)
if(length(only_v2.0) > 0) {
  cat(sprintf("  Solo en v2.0: %d países (%s)\n",
              length(only_v2.0), paste(head(only_v2.0, 5), collapse = ", ")))
}

# Seleccionar año de referencia (último año común con más datos)
year_ref <- years_common %>%
  lapply(function(y) {
    data.frame(
      year = y,
      n_v1.5 = sum(!is.na(sdi_v1.5$SDI_v1.5[sdi_v1.5$year == y])),
      n_v2.0 = sum(!is.na(sdi_v2.0$SDI_v2.0[sdi_v2.0$year == y]))
    )
  }) %>%
  bind_rows() %>%
  mutate(total = pmin(n_v1.5, n_v2.0)) %>%
  arrange(desc(year)) %>%
  slice(1) %>%
  pull(year)

cat(sprintf("\n  ✓ Año de referencia para comparación: %d\n\n", year_ref))

# ============================================================================
# 3. MERGE PARA AÑO DE REFERENCIA
# ============================================================================

cat(sprintf("🔗 3. Comparación para año %d\n", year_ref))
cat("────────────────────────────────────────────────────────────────\n\n")

comparison <- sdi_v1.5 %>%
  filter(year == year_ref) %>%
  select(pais, SDI_v1.5) %>%
  inner_join(
    sdi_v2.0 %>%
      filter(year == year_ref) %>%
      select(pais, SDI_v2.0),
    by = "pais"
  ) %>%
  mutate(
    diff_absolute = SDI_v2.0 - SDI_v1.5,
    diff_percent = (diff_absolute / SDI_v1.5) * 100,
    rank_v1.5 = rank(-SDI_v1.5, ties.method = "first"),
    rank_v2.0 = rank(-SDI_v2.0, ties.method = "first"),
    rank_change = rank_v1.5 - rank_v2.0  # Positivo = mejora (baja ranking)
  )

cat(sprintf("  ✓ Países comparados: %d\n\n", nrow(comparison)))

# ============================================================================
# 4. ESTADÍSTICAS COMPARATIVAS
# ============================================================================

cat("📊 4. Estadísticas comparativas\n")
cat("════════════════════════════════════════════════════════════════\n\n")

# Correlación
corr <- cor(comparison$SDI_v1.5, comparison$SDI_v2.0, use = "complete.obs")
cat(sprintf("Correlación SDI v1.5 × v2.0: %.3f\n\n", corr))

# Estadísticas descriptivas
stats_comp <- data.frame(
  Versión = c("SDI v1.5", "SDI v2.0", "Diferencia"),
  Media = c(mean(comparison$SDI_v1.5, na.rm = TRUE),
            mean(comparison$SDI_v2.0, na.rm = TRUE),
            mean(comparison$diff_absolute, na.rm = TRUE)),
  Mediana = c(median(comparison$SDI_v1.5, na.rm = TRUE),
              median(comparison$SDI_v2.0, na.rm = TRUE),
              median(comparison$diff_absolute, na.rm = TRUE)),
  SD = c(sd(comparison$SDI_v1.5, na.rm = TRUE),
         sd(comparison$SDI_v2.0, na.rm = TRUE),
         sd(comparison$diff_absolute, na.rm = TRUE)),
  Min = c(min(comparison$SDI_v1.5, na.rm = TRUE),
          min(comparison$SDI_v2.0, na.rm = TRUE),
          min(comparison$diff_absolute, na.rm = TRUE)),
  Max = c(max(comparison$SDI_v1.5, na.rm = TRUE),
          max(comparison$SDI_v2.0, na.rm = TRUE),
          max(comparison$diff_absolute, na.rm = TRUE))
)

print(stats_comp, digits = 3)

# ============================================================================
# 5. PAÍSES QUE MÁS CAMBIAN
# ============================================================================

cat("\n\n🔺 5. Países con mayores cambios\n")
cat("════════════════════════════════════════════════════════════════\n\n")

cat("TOP 10 PAÍSES QUE AUMENTAN DEPENDENCIA (v2.0 > v1.5):\n\n")
top_increase <- comparison %>%
  arrange(desc(diff_absolute)) %>%
  head(10) %>%
  select(pais, SDI_v1.5, SDI_v2.0, diff_absolute, diff_percent, rank_change)

for(i in 1:nrow(top_increase)) {
  cat(sprintf("%2d. %-20s: %.3f → %.3f (+%.3f, %+.1f%%) [Rank: %+d]\n",
              i, top_increase$pais[i],
              top_increase$SDI_v1.5[i],
              top_increase$SDI_v2.0[i],
              top_increase$diff_absolute[i],
              top_increase$diff_percent[i],
              top_increase$rank_change[i]))
}

cat("\n\nTOP 10 PAÍSES QUE DISMINUYEN DEPENDENCIA (v2.0 < v1.5):\n\n")
top_decrease <- comparison %>%
  arrange(diff_absolute) %>%
  head(10) %>%
  select(pais, SDI_v1.5, SDI_v2.0, diff_absolute, diff_percent, rank_change)

for(i in 1:nrow(top_decrease)) {
  cat(sprintf("%2d. %-20s: %.3f → %.3f (%.3f, %.1f%%) [Rank: %+d]\n",
              i, top_decrease$pais[i],
              top_decrease$SDI_v1.5[i],
              top_decrease$SDI_v2.0[i],
              top_decrease$diff_absolute[i],
              top_decrease$diff_percent[i],
              top_decrease$rank_change[i]))
}

# ============================================================================
# 6. SCATTER PLOT
# ============================================================================

cat("\n\n📈 6. Generando scatter plot\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# Crear directorio si no existe
dir.create("reports/visualizations", showWarnings = FALSE, recursive = TRUE)

# Scatter plot
p <- ggplot(comparison, aes(x = SDI_v1.5, y = SDI_v2.0)) +
  geom_point(aes(color = diff_absolute), size = 3, alpha = 0.7) +
  geom_abline(intercept = 0, slope = 1, linetype = "dashed", color = "gray40") +
  geom_smooth(method = "lm", se = TRUE, color = "blue", alpha = 0.2) +
  scale_color_gradient2(
    low = "green", mid = "gray", high = "red",
    midpoint = 0,
    name = "Cambio\nv2.0 - v1.5"
  ) +
  labs(
    title = sprintf("SDI v1.5 vs v2.0 (%d)", year_ref),
    subtitle = sprintf("Correlación: %.3f | N = %d países", corr, nrow(comparison)),
    x = "SDI v1.5",
    y = "SDI v2.0"
  ) +
  theme_minimal() +
  theme(
    plot.title = element_text(size = 16, face = "bold"),
    plot.subtitle = element_text(size = 12),
    legend.position = "right"
  )

# Guardar
ggsave("reports/visualizations/SDI_v1.5_vs_v2.0_scatter.png",
       p, width = 10, height = 8, dpi = 300)

cat("  ✓ Scatter plot guardado: reports/visualizations/SDI_v1.5_vs_v2.0_scatter.png\n\n")

# ============================================================================
# 7. GUARDAR RESULTADOS
# ============================================================================

cat("💾 7. Guardando resultados\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# Guardar comparación completa
write_csv(comparison, "data/processed/SDI_v1.5_vs_v2.0_comparison.csv")
cat("  ✓ Comparación guardada: data/processed/SDI_v1.5_vs_v2.0_comparison.csv\n\n")

# ============================================================================
# RESUMEN
# ============================================================================

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  COMPARACIÓN SDI v1.5 vs v2.0 COMPLETADA                       ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

cat(sprintf("✅ Año comparado: %d\n", year_ref))
cat(sprintf("✅ Países comparados: %d\n", nrow(comparison)))
cat(sprintf("✅ Correlación: %.3f\n\n", corr))

cat("✅ Archivos generados:\n")
cat("   • data/processed/SDI_v1.5_vs_v2.0_comparison.csv\n")
cat("   • reports/visualizations/SDI_v1.5_vs_v2.0_scatter.png\n\n")

cat("📄 Siguiente: Generar visualizaciones adicionales\n\n")
