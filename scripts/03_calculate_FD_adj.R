#!/usr/bin/env Rscript
# ============================================================================
# TAREA 4: Calcular FD_adj = FD_v2.0 × (1 + 0.5 × (1 - CH))
# ============================================================================
# Ajuste: CH (Currency Hierarchy) modera FD_v2.0
# - Bajo CH → FD_adj AUMENTA (mayor vulnerabilidad por moneda periférica)
# - Alto CH → FD_adj DISMINUYE (menor vulnerabilidad por moneda de reserva)
# ============================================================================

suppressPackageStartupMessages({
  library(dplyr)
  library(readr)
  library(tidyr)
})

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  TAREA 4: Calcular FD_adj con CH                              ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# ============================================================================
# 1. CARGAR DATOS
# ============================================================================

cat("📂 1. Cargando datos\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# 1.1 FD_v2.0 (Financial Dependency v2.0)
fd_data <- read_csv("data/processed/FD_v2.0_panel.csv", show_col_types = FALSE) %>%
  select(iso3, pais, year, FD_v2.0)

cat(sprintf("  ✓ FD_v2.0 (Financial Dependency): %d observaciones\n", nrow(fd_data)))

# 1.2 CH (Currency Hierarchy)
ch_data <- read_csv("data/processed/CH.csv", show_col_types = FALSE) %>%
  select(iso3, country, year, CH_index)

cat(sprintf("  ✓ CH (Currency Hierarchy): %d observaciones\n\n", nrow(ch_data)))

# ============================================================================
# 2. MERGE FD_v2.0 CON CH
# ============================================================================

cat("🔗 2. Integrando FD_v2.0 con CH\n")
cat("────────────────────────────────────────────────────────────────\n\n")

fd_adj_data <- fd_data %>%
  left_join(ch_data, by = c("iso3", "year"))

# Usar country si falta pais
fd_adj_data <- fd_adj_data %>%
  mutate(country = coalesce(pais, country)) %>%
  select(-pais)

cat(sprintf("  ✓ Datos integrados: %d observaciones\n", nrow(fd_adj_data)))
cat(sprintf("  ✓ Países: %d\n", n_distinct(fd_adj_data$iso3)))
cat(sprintf("  ✓ Período: %d-%d\n\n", min(fd_adj_data$year), max(fd_adj_data$year)))

# ============================================================================
# 3. CALCULAR FD_adj
# ============================================================================

cat("🧮 3. Calculando FD_adj\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# Fórmula: FD_adj = FD_v2.0 × (1 + 0.5 × (1 - CH))
#
# Interpretación:
# - CH = 1 (moneda de reserva) → FD_adj = FD_v2.0 × 1.0 (sin amplificación)
# - CH = 0 (moneda periférica) → FD_adj = FD_v2.0 × 1.5 (amplificación +50%)
#
# Lógica: Países con BAJO CH tienen MAYOR vulnerabilidad financiera
#         porque su posición monetaria subordinada amplifica exposición

fd_adj_data <- fd_adj_data %>%
  mutate(
    # Calcular FD_adj
    FD_adj = FD_v2.0 * (1 + 0.5 * (1 - CH_index)),

    # Diferencia absoluta y porcentual
    diff_absolute = FD_adj - FD_v2.0,
    diff_percent = (diff_absolute / FD_v2.0) * 100
  )

cat("✅ FD_adj calculado\n")
cat("   Fórmula: FD_adj = FD_v2.0 × (1 + 0.5 × (1 - CH))\n\n")

# ============================================================================
# 4. ESTADÍSTICAS Y VERIFICACIÓN
# ============================================================================

cat("📊 4. Estadísticas FD_adj\n")
cat("════════════════════════════════════════════════════════════════\n\n")

# Estadísticas globales
stats <- fd_adj_data %>%
  filter(!is.na(FD_adj)) %>%
  summarise(
    n_obs = n(),
    mean_FD = mean(FD_v2.0, na.rm = TRUE),
    mean_FD_adj = mean(FD_adj, na.rm = TRUE),
    median_FD = median(FD_v2.0, na.rm = TRUE),
    median_FD_adj = median(FD_adj, na.rm = TRUE),
    sd_FD = sd(FD_v2.0, na.rm = TRUE),
    sd_FD_adj = sd(FD_adj, na.rm = TRUE),
    min_FD_adj = min(FD_adj, na.rm = TRUE),
    max_FD_adj = max(FD_adj, na.rm = TRUE)
  )

cat("Estadísticas globales:\n")
cat(sprintf("  Observaciones válidas: %d\n", stats$n_obs))
cat(sprintf("  FD_v2.0:      Media = %.3f | Mediana = %.3f | SD = %.3f\n",
            stats$mean_FD, stats$median_FD, stats$sd_FD))
cat(sprintf("  FD_adj:       Media = %.3f | Mediana = %.3f | SD = %.3f\n",
            stats$mean_FD_adj, stats$median_FD_adj, stats$sd_FD_adj))
cat(sprintf("  Rango FD_adj: [%.3f, %.3f]\n\n", stats$min_FD_adj, stats$max_FD_adj))

# Verificación: Países clave (2020)
key_countries <- fd_adj_data %>%
  filter(year == 2020, iso3 %in% c("USA", "CHN", "DEU", "ARG", "PER", "THA")) %>%
  select(country, CH_index, FD_v2.0, FD_adj, diff_percent) %>%
  arrange(desc(diff_percent))

cat("Verificación - Países clave (2020):\n\n")
print(key_countries, n = 10)

cat("\n\n💡 INTERPRETACIÓN:\n")
cat("  → Perú (CH bajo): FD_adj >> FD_v2.0 (alta amplificación)\n")
cat("  → USA (CH alto): FD_adj ≈ FD_v2.0 (baja amplificación)\n")
cat("  → China (CH medio): FD_adj > FD_v2.0 (amplificación moderada)\n\n")

# Verificación dirección: correlación CH × diff_percent
cor_ch_diff <- fd_adj_data %>%
  filter(!is.na(CH_index), !is.na(diff_percent), is.finite(diff_percent)) %>%
  summarise(cor = cor(CH_index, diff_percent, use = "complete.obs")) %>%
  pull(cor)

cat(sprintf("Correlación CH × %%cambio FD: %.3f\n", cor_ch_diff))
if(cor_ch_diff < -0.9) {
  cat("✅ NEGATIVA FUERTE: Bajo CH → Mayor amplificación (correcto)\n\n")
} else if(cor_ch_diff < 0) {
  cat("✅ NEGATIVA: Dirección correcta\n\n")
} else {
  cat("⚠️  POSITIVA o NULA: Revisar fórmula\n\n")
}

# ============================================================================
# 5. GUARDAR RESULTADOS
# ============================================================================

cat("💾 5. Guardando FD_adj\n")
cat("────────────────────────────────────────────────────────────────\n\n")

output <- fd_adj_data %>%
  select(iso3, country, year, FD_v2.0, CH_index, FD_adj, diff_absolute, diff_percent)

write_csv(output, "data/processed/FD_adjusted_panel.csv")

cat("✅ Archivo guardado: data/processed/FD_adjusted_panel.csv\n")
cat(sprintf("   Observaciones: %d\n", nrow(output)))
cat(sprintf("   Variables: %d\n\n", ncol(output)))

# ============================================================================
# RESUMEN FINAL
# ============================================================================

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  TAREA 4 COMPLETADA: FD_adj                                    ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

cat("✅ Ajuste implementado:\n")
cat("   → FD_adj = FD_v2.0 × (1 + 0.5 × (1 - CH))\n\n")

cat("✅ Resultado:\n")
cat("   → Bajo CH → FD amplificado (moneda periférica)\n")
cat("   → Alto CH → FD moderado (moneda de reserva)\n")
cat("   → Captura jerarquía monetaria global\n\n")

cat("📄 Siguiente: Calcular SDI_v2.0 = PCA(CD, FD_adj, PD, TD, ND, DD_adj)\n\n")
