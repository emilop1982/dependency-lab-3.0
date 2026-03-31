#!/usr/bin/env Rscript
# ============================================================================
# TAREA 3: Calcular DD_adj = DD × (1 + 0.5 × (1 - ESR_v2))
# ============================================================================
# Ajuste: ESR_v2 modera DD (Dependencia Distributiva)
# - Bajo ESR → DD_adj AUMENTA (mayor dependencia por falta de provisión social)
# - Alto ESR → DD_adj DISMINUYE (menor dependencia por provisión social fuerte)
# ============================================================================

suppressPackageStartupMessages({
  library(dplyr)
  library(readr)
  library(tidyr)
})

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  TAREA 3: Calcular DD_adj con ESR_v2                          ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# ============================================================================
# 1. CARGAR DATOS
# ============================================================================

cat("📂 1. Cargando datos\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# 1.1 DD (Distributive Dependency) de MACRODATABASE
dd_data <- read_csv("scripts/SDI-Lopez-2025/01_data/raw/MACRODATABASE_V8_OFFICIAL.csv",
                    show_col_types = FALSE) %>%
  select(iso3, pais, year, DD)

cat(sprintf("  ✓ DD (Distributive Dependency): %d observaciones\n", nrow(dd_data)))

# 1.2 ESR_v2 (Expanded Social Reproduction v2)
esr_data <- read_csv("data/processed/ESR_v2_panel.csv", show_col_types = FALSE) %>%
  select(iso3, country, year, ESR_v2)

cat(sprintf("  ✓ ESR_v2: %d observaciones\n\n", nrow(esr_data)))

# ============================================================================
# 2. MERGE DD CON ESR_v2
# ============================================================================

cat("🔗 2. Integrando DD con ESR_v2\n")
cat("────────────────────────────────────────────────────────────────\n\n")

dd_adj_data <- dd_data %>%
  left_join(esr_data, by = c("iso3", "year"))

# Usar country si falta pais
dd_adj_data <- dd_adj_data %>%
  mutate(country = coalesce(pais, country)) %>%
  select(-pais)

cat(sprintf("  ✓ Datos integrados: %d observaciones\n", nrow(dd_adj_data)))
cat(sprintf("  ✓ Países: %d\n", n_distinct(dd_adj_data$iso3)))
cat(sprintf("  ✓ Período: %d-%d\n\n", min(dd_adj_data$year), max(dd_adj_data$year)))

# ============================================================================
# 3. CALCULAR DD_adj
# ============================================================================

cat("🧮 3. Calculando DD_adj\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# Fórmula: DD_adj = DD × (1 + 0.5 × (1 - ESR_v2))
#
# Interpretación:
# - ESR_v2 = 1 (máxima provisión social) → DD_adj = DD × 1.0 (sin amplificación)
# - ESR_v2 = 0 (mínima provisión social) → DD_adj = DD × 1.5 (amplificación +50%)
#
# Lógica: Países con BAJO ESR tienen MAYOR dependencia distributiva
#         porque carecen de provisión social estatal que amortigüe

dd_adj_data <- dd_adj_data %>%
  mutate(
    # Calcular DD_adj
    DD_adj = DD * (1 + 0.5 * (1 - ESR_v2)),

    # Diferencia absoluta y porcentual
    diff_absolute = DD_adj - DD,
    diff_percent = (diff_absolute / DD) * 100
  )

cat("✅ DD_adj calculado\n")
cat("   Fórmula: DD_adj = DD × (1 + 0.5 × (1 - ESR_v2))\n\n")

# ============================================================================
# 4. ESTADÍSTICAS Y VERIFICACIÓN
# ============================================================================

cat("📊 4. Estadísticas DD_adj\n")
cat("════════════════════════════════════════════════════════════════\n\n")

# Estadísticas globales
stats <- dd_adj_data %>%
  filter(!is.na(DD_adj)) %>%
  summarise(
    n_obs = n(),
    mean_DD = mean(DD, na.rm = TRUE),
    mean_DD_adj = mean(DD_adj, na.rm = TRUE),
    median_DD = median(DD, na.rm = TRUE),
    median_DD_adj = median(DD_adj, na.rm = TRUE),
    sd_DD = sd(DD, na.rm = TRUE),
    sd_DD_adj = sd(DD_adj, na.rm = TRUE),
    min_DD_adj = min(DD_adj, na.rm = TRUE),
    max_DD_adj = max(DD_adj, na.rm = TRUE)
  )

cat("Estadísticas globales:\n")
cat(sprintf("  Observaciones válidas: %d\n", stats$n_obs))
cat(sprintf("  DD original:  Media = %.3f | Mediana = %.3f | SD = %.3f\n",
            stats$mean_DD, stats$median_DD, stats$sd_DD))
cat(sprintf("  DD_adj:       Media = %.3f | Mediana = %.3f | SD = %.3f\n",
            stats$mean_DD_adj, stats$median_DD_adj, stats$sd_DD_adj))
cat(sprintf("  Rango DD_adj: [%.3f, %.3f]\n\n", stats$min_DD_adj, stats$max_DD_adj))

# Verificación: Países clave (2020)
key_countries <- dd_adj_data %>%
  filter(year == 2020, iso3 %in% c("USA", "CHN", "DEU", "ARG", "PER", "THA")) %>%
  select(country, ESR_v2, DD, DD_adj, diff_percent) %>%
  arrange(desc(diff_percent))

cat("Verificación - Países clave (2020):\n\n")
print(key_countries, n = 10)

cat("\n\n💡 INTERPRETACIÓN:\n")
cat("  → Tailandia (ESR bajo): DD_adj >> DD (alta amplificación)\n")
cat("  → USA (ESR alto): DD_adj ≈ DD (baja amplificación)\n")
cat("  → China (ESR medio-alto): DD_adj > DD (amplificación moderada)\n\n")

# Verificación dirección: correlación ESR × diff_percent
cor_esr_diff <- dd_adj_data %>%
  filter(!is.na(ESR_v2), !is.na(diff_percent)) %>%
  summarise(cor = cor(ESR_v2, diff_percent, use = "complete.obs")) %>%
  pull(cor)

cat(sprintf("Correlación ESR_v2 × %%cambio DD: %.3f\n", cor_esr_diff))
if(cor_esr_diff < -0.9) {
  cat("✅ NEGATIVA FUERTE: Bajo ESR → Mayor amplificación (correcto)\n\n")
} else if(cor_esr_diff < 0) {
  cat("✅ NEGATIVA: Dirección correcta\n\n")
} else {
  cat("⚠️  POSITIVA o NULA: Revisar fórmula\n\n")
}

# ============================================================================
# 5. GUARDAR RESULTADOS
# ============================================================================

cat("💾 5. Guardando DD_adj\n")
cat("────────────────────────────────────────────────────────────────\n\n")

output <- dd_adj_data %>%
  select(iso3, country, year, DD, ESR_v2, DD_adj, diff_absolute, diff_percent)

write_csv(output, "data/processed/DD_adjusted_panel.csv")

cat("✅ Archivo guardado: data/processed/DD_adjusted_panel.csv\n")
cat(sprintf("   Observaciones: %d\n", nrow(output)))
cat(sprintf("   Variables: %d\n\n", ncol(output)))

# ============================================================================
# RESUMEN FINAL
# ============================================================================

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  TAREA 3 COMPLETADA: DD_adj                                    ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

cat("✅ Ajuste implementado:\n")
cat("   → DD_adj = DD × (1 + 0.5 × (1 - ESR_v2))\n\n")

cat("✅ Resultado:\n")
cat("   → Bajo ESR → DD amplificado (falta provisión social)\n")
cat("   → Alto ESR → DD moderado (provisión social amortigua)\n")
cat("   → Captura rol del Estado en reproducción social\n\n")

cat("📄 Siguiente: Calcular FD_adj = FD_v2.0 × (1 + 0.5 × (1 - CH))\n\n")
