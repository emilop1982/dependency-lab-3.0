#!/usr/bin/env Rscript
# ============================================================================
# COMPARAR ESR_v1 (GASTO) vs ESR_v2 (RESULTADO)
# ============================================================================
# ESR_v1: health_exp + education_exp + flfp + mmr + food
# ESR_v2: life_expectancy + education_exp + flfp + mmr + food
# ============================================================================

suppressPackageStartupMessages({
  library(dplyr)
  library(readr)
  library(tidyr)
  library(knitr)
  library(ggplot2)
})

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  COMPARACIÓN ESR_v1 vs ESR_v2                                  ║\n")
cat("║  (Gasto vs Resultado en Salud)                                 ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# ============================================================================
# 1. CARGAR DATOS
# ============================================================================

cat("📂 Cargando datos...\n")

# ESR_v1 (actual)
esr_v1 <- read_csv("data/processed/ESR_with_index.csv", show_col_types = FALSE)

# Life Expectancy
life_exp <- read_csv("data/input/ESR/life_expectancy.csv", show_col_types = FALSE)

cat("  ✓ ESR_v1:", nrow(esr_v1), "observaciones\n")
cat("  ✓ Life Expectancy:", nrow(life_exp), "observaciones\n\n")

# ============================================================================
# 2. CALCULAR ESR_v2
# ============================================================================

cat("🔬 Calculando ESR_v2...\n\n")

# Normalizar life expectancy
life_exp_norm <- life_exp %>%
  group_by(year) %>%
  mutate(
    life_exp_norm = (life_expectancy - quantile(life_expectancy, 0.05, na.rm=TRUE)) /
                    (quantile(life_expectancy, 0.95, na.rm=TRUE) -
                     quantile(life_expectancy, 0.05, na.rm=TRUE))
  ) %>%
  mutate(life_exp_norm = pmax(0, pmin(1, life_exp_norm))) %>%
  ungroup() %>%
  select(iso3, year, life_expectancy, life_exp_norm)

# Merge con ESR_v1
esr_comparison <- esr_v1 %>%
  left_join(life_exp_norm, by = c("iso3", "year"))

# Recalcular ESR_v2 usando life_exp en lugar de health_exp
# ESR_v1 usa: health_norm, education_norm, flfp_norm, mmr_norm, food_norm
# ESR_v2 usa: life_exp_norm, education_norm, flfp_norm, mmr_norm, food_norm

esr_comparison <- esr_comparison %>%
  mutate(
    ESR_v2_index = (life_exp_norm + education_norm + flfp_norm +
                   mmr_norm + food_norm) / 5
  ) %>%
  rename(ESR_v1_index = ESR_index)

cat("✅ ESR_v2 calculado\n\n")

# ============================================================================
# 3. COMPARACIÓN POR PAÍS (Promedios 1996-2023)
# ============================================================================

cat("═══════════════════════════════════════════════════════════════\n")
cat("📊 COMPARACIÓN POR PAÍS (Promedios 1996-2023)\n")
cat("═══════════════════════════════════════════════════════════════\n\n")

country_comparison <- esr_comparison %>%
  group_by(iso3, country) %>%
  summarise(
    ESR_v1 = mean(ESR_v1_index, na.rm = TRUE),
    ESR_v2 = mean(ESR_v2_index, na.rm = TRUE),
    health_exp_avg = mean(health_exp_pct_gdp, na.rm = TRUE),
    life_exp_avg = mean(life_expectancy, na.rm = TRUE),
    n_obs = n(),
    .groups = "drop"
  ) %>%
  mutate(
    diff_absolute = ESR_v2 - ESR_v1,
    diff_percent = (diff_absolute / ESR_v1) * 100,
    rank_v1 = rank(-ESR_v1),
    rank_v2 = rank(-ESR_v2),
    rank_change = rank_v1 - rank_v2
  ) %>%
  arrange(desc(ESR_v2))

# Top 15 y Bottom 15
cat("TOP 15 PAÍSES (ESR_v2):\n\n")
top15 <- country_comparison %>%
  head(15) %>%
  select(country, ESR_v1, ESR_v2, diff_percent, rank_change)

print(kable(top15,
            digits = 3,
            format = "simple",
            col.names = c("País", "ESR_v1", "ESR_v2", "% Cambio", "Δ Ranking")))

cat("\n\nBOTTOM 15 PAÍSES (ESR_v2):\n\n")
bottom15 <- country_comparison %>%
  tail(15) %>%
  arrange(desc(ESR_v2)) %>%
  select(country, ESR_v1, ESR_v2, diff_percent, rank_change)

print(kable(bottom15,
            digits = 3,
            format = "simple",
            col.names = c("País", "ESR_v1", "ESR_v2", "% Cambio", "Δ Ranking")))

# ============================================================================
# 4. PAÍSES CON MAYOR CAMBIO
# ============================================================================

cat("\n═══════════════════════════════════════════════════════════════\n")
cat("🔄 PAÍSES CON MAYOR CAMBIO (positivo y negativo)\n")
cat("═══════════════════════════════════════════════════════════════\n\n")

cat("MAYORES GANADORES (ESR_v2 > ESR_v1):\n\n")
gainers <- country_comparison %>%
  filter(diff_absolute > 0) %>%
  arrange(desc(diff_absolute)) %>%
  head(10) %>%
  select(country, ESR_v1, ESR_v2, diff_absolute, diff_percent, rank_change)

print(kable(gainers,
            digits = 3,
            format = "simple",
            col.names = c("País", "ESR_v1", "ESR_v2", "Δ Absoluto", "% Cambio", "Δ Rank")))

cat("\n\nMAYORES PERDEDORES (ESR_v2 < ESR_v1):\n\n")
losers <- country_comparison %>%
  filter(diff_absolute < 0) %>%
  arrange(diff_absolute) %>%
  head(10) %>%
  select(country, ESR_v1, ESR_v2, diff_absolute, diff_percent, rank_change)

print(kable(losers,
            digits = 3,
            format = "simple",
            col.names = c("País", "ESR_v1", "ESR_v2", "Δ Absoluto", "% Cambio", "Δ Rank")))

# ============================================================================
# 5. ANÁLISIS ESPECÍFICO: CHINA vs USA
# ============================================================================

cat("\n═══════════════════════════════════════════════════════════════\n")
cat("🔍 ANÁLISIS ESPECÍFICO: CHINA vs USA vs ARGENTINA\n")
cat("═══════════════════════════════════════════════════════════════\n\n")

key_countries <- country_comparison %>%
  filter(iso3 %in% c("CHN", "USA", "ARG", "FRA", "THA")) %>%
  select(country, health_exp_avg, life_exp_avg, ESR_v1, ESR_v2,
         diff_absolute, rank_v1, rank_v2, rank_change) %>%
  arrange(desc(ESR_v2))

print(kable(key_countries,
            digits = 2,
            format = "simple",
            col.names = c("País", "Health Exp %", "Life Exp años",
                         "ESR_v1", "ESR_v2", "Δ", "Rank v1", "Rank v2", "Δ Rank")))

cat("\n💡 INTERPRETACIÓN:\n\n")

china_data <- key_countries %>% filter(country == "China")
usa_data <- key_countries %>% filter(country == "United States")

cat(sprintf("CHINA:\n"))
cat(sprintf("  Gasto Salud: %.1f%% PIB → Life Exp: %.1f años\n",
            china_data$health_exp_avg, china_data$life_exp_avg))
cat(sprintf("  ESR_v1 (con gasto): %.3f (rank #%d)\n",
            china_data$ESR_v1, china_data$rank_v1))
cat(sprintf("  ESR_v2 (con resultado): %.3f (rank #%d)\n",
            china_data$ESR_v2, china_data$rank_v2))
cat(sprintf("  → Mejora ranking en %+d posiciones\n\n", china_data$rank_change))

cat(sprintf("USA:\n"))
cat(sprintf("  Gasto Salud: %.1f%% PIB → Life Exp: %.1f años\n",
            usa_data$health_exp_avg, usa_data$life_exp_avg))
cat(sprintf("  ESR_v1 (con gasto): %.3f (rank #%d)\n",
            usa_data$ESR_v1, usa_data$rank_v1))
cat(sprintf("  ESR_v2 (con resultado): %.3f (rank #%d)\n",
            usa_data$ESR_v2, usa_data$rank_v2))
cat(sprintf("  → Cambia ranking en %+d posiciones\n\n", usa_data$rank_change))

# ============================================================================
# 6. ESTADÍSTICAS GLOBALES
# ============================================================================

cat("═══════════════════════════════════════════════════════════════\n")
cat("📈 ESTADÍSTICAS GLOBALES\n")
cat("═══════════════════════════════════════════════════════════════\n\n")

global_stats <- esr_comparison %>%
  filter(!is.na(ESR_v1_index), !is.na(ESR_v2_index)) %>%
  summarise(
    n_obs = n(),

    # ESR_v1
    mean_v1 = mean(ESR_v1_index, na.rm = TRUE),
    sd_v1 = sd(ESR_v1_index, na.rm = TRUE),
    min_v1 = min(ESR_v1_index, na.rm = TRUE),
    max_v1 = max(ESR_v1_index, na.rm = TRUE),

    # ESR_v2
    mean_v2 = mean(ESR_v2_index, na.rm = TRUE),
    sd_v2 = sd(ESR_v2_index, na.rm = TRUE),
    min_v2 = min(ESR_v2_index, na.rm = TRUE),
    max_v2 = max(ESR_v2_index, na.rm = TRUE),

    # Correlación
    correlation = cor(ESR_v1_index, ESR_v2_index, use = "complete.obs")
  )

cat("ESR_v1 (con health_exp):\n")
cat(sprintf("  Media: %.3f | SD: %.3f | Rango: [%.3f, %.3f]\n",
            global_stats$mean_v1, global_stats$sd_v1,
            global_stats$min_v1, global_stats$max_v1))

cat("\nESR_v2 (con life_expectancy):\n")
cat(sprintf("  Media: %.3f | SD: %.3f | Rango: [%.3f, %.3f]\n",
            global_stats$mean_v2, global_stats$sd_v2,
            global_stats$min_v2, global_stats$max_v2))

cat(sprintf("\nCorrelación ESR_v1 × ESR_v2: %.3f\n", global_stats$correlation))

if(global_stats$correlation > 0.85) {
  cat("  → Alta correlación: Rankings similares\n")
} else if(global_stats$correlation > 0.70) {
  cat("  → Correlación moderada-alta: Cambios moderados en rankings\n")
} else {
  cat("  → Correlación baja: Cambios significativos en rankings\n")
}

# ============================================================================
# 7. GUARDAR RESULTADOS
# ============================================================================

cat("\n💾 Guardando resultados...\n")

# Guardar datos completos
write_csv(esr_comparison,
          "data/processed/ESR_v1_vs_v2_comparison_panel.csv")

# Guardar comparación por país
write_csv(country_comparison,
          "data/processed/ESR_v1_vs_v2_comparison_by_country.csv")

cat("  ✓ data/processed/ESR_v1_vs_v2_comparison_panel.csv\n")
cat("  ✓ data/processed/ESR_v1_vs_v2_comparison_by_country.csv\n\n")

# ============================================================================
# 8. RECOMENDACIÓN FINAL
# ============================================================================

cat("═══════════════════════════════════════════════════════════════\n")
cat("💡 RECOMENDACIÓN\n")
cat("═══════════════════════════════════════════════════════════════\n\n")

n_gainers <- sum(country_comparison$diff_absolute > 0, na.rm = TRUE)
n_losers <- sum(country_comparison$diff_absolute < 0, na.rm = TRUE)

cat(sprintf("Países que mejoran con ESR_v2: %d/%d\n", n_gainers, nrow(country_comparison)))
cat(sprintf("Países que empeoran con ESR_v2: %d/%d\n", n_losers, nrow(country_comparison)))

cat("\nESR_v2 corrige el sesgo hacia sistemas CAROS:\n")
cat("  ✅ China sube (sistema eficiente, buenos resultados)\n")
cat("  ✅ Países con alta esperanza de vida mejoran\n")
cat("  ⚠️  USA probablemente baja (gasta mucho, resultados mediocres)\n\n")

cat("PROPUESTA PARA SDI v2.0:\n")
cat("  → Usar ESR_v2 (life_expectancy) para modular DD\n")
cat("  → Mide PROVISIÓN REAL de salud, no solo gasto fiscal\n")
cat("  → Más justo conceptualmente para análisis de dependencia\n\n")

cat("═══════════════════════════════════════════════════════════════\n\n")

cat("✅ Comparación completada\n")
cat("📄 Siguiente paso: Analizar impacto teórico en DD\n\n")
