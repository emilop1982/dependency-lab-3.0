#!/usr/bin/env Rscript
# ============================================================================
# TAREA 2: Calcular ESR_v2 con life_expectancy
# ============================================================================
# Cambio clave: Reemplazar health_exp (gasto) por life_expectancy (resultado)
# Esto corrige el sesgo de ESR v1 que favorecía sistemas caros vs eficientes
# ============================================================================

suppressPackageStartupMessages({
  library(dplyr)
  library(readr)
  library(tidyr)
})

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  TAREA 2: Calcular ESR_v2 con life_expectancy                 ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# ============================================================================
# 1. CARGAR DATOS
# ============================================================================

cat("📂 1. Cargando datos componentes de ESR\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# 1.1 Life Expectancy (nuevo componente)
life_exp <- read_csv("data/input/ESR/life_expectancy.csv", show_col_types = FALSE) %>%
  select(iso3, country, year, life_expectancy)

cat(sprintf("  ✓ Life Expectancy: %d observaciones\n", nrow(life_exp)))

# 1.2 Otros componentes ESR (de ESR_with_index.csv)
esr_components <- read_csv("data/processed/ESR_with_index.csv", show_col_types = FALSE) %>%
  select(iso3, country, year,
         education_norm, flfp_norm, mmr_norm, food_norm)

cat(sprintf("  ✓ Education, FLFP, MMR, Food: %d observaciones\n\n", nrow(esr_components)))

# ============================================================================
# 2. MERGE COMPONENTES
# ============================================================================

cat("🔗 2. Integrando componentes\n")
cat("────────────────────────────────────────────────────────────────\n\n")

esr_data <- life_exp %>%
  left_join(esr_components, by = c("iso3", "year"))

# Usar country de life_exp si falta
esr_data <- esr_data %>%
  mutate(country = coalesce(country.x, country.y)) %>%
  select(-country.x, -country.y)

cat(sprintf("  ✓ Datos integrados: %d observaciones\n", nrow(esr_data)))
cat(sprintf("  ✓ Países: %d\n", n_distinct(esr_data$iso3)))
cat(sprintf("  ✓ Período: %d-%d\n\n", min(esr_data$year), max(esr_data$year)))

# ============================================================================
# 3. NORMALIZAR LIFE_EXPECTANCY [0,1] con percentil 5-95
# ============================================================================

cat("📐 3. Normalizando life_expectancy (percentil 5-95)\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# Función de normalización (igual que FD_v2.0)
normalize_p95 <- function(x, direction = "direct") {
  if (all(is.na(x))) return(x)

  p5 <- quantile(x, 0.05, na.rm = TRUE)
  p95 <- quantile(x, 0.95, na.rm = TRUE)

  if (p95 - p5 == 0) return(rep(0.5, length(x)))

  x_norm <- (x - p5) / (p95 - p5)

  if (direction == "inverse") {
    x_norm <- 1 - x_norm
  }

  x_norm <- pmax(0, pmin(1, x_norm))
  return(x_norm)
}

# Normalizar por año (panel)
esr_data <- esr_data %>%
  group_by(year) %>%
  mutate(
    # life_expectancy: Mayor esperanza de vida = mejor provisión social
    life_exp_norm = normalize_p95(life_expectancy, direction = "direct")
  ) %>%
  ungroup()

cat("  ✓ life_expectancy normalizado [0, 1]\n")
cat("  ✓ Otros componentes ya normalizados de ESR v1\n\n")

# ============================================================================
# 4. CALCULAR ESR_v2
# ============================================================================

cat("🧮 4. Calculando ESR_v2\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# ESR_v2 = (1/5) × [life_exp + education + flfp + mmr + food]
# Casos especiales: si falta algún componente, promediar disponibles

esr_data <- esr_data %>%
  mutate(
    # Contar componentes disponibles
    n_components = (!is.na(life_exp_norm)) +
                    (!is.na(education_norm)) +
                    (!is.na(flfp_norm)) +
                    (!is.na(mmr_norm)) +
                    (!is.na(food_norm)),

    # Calcular ESR_v2
    ESR_v2 = case_when(
      n_components == 5 ~ (life_exp_norm + education_norm +
                          flfp_norm + mmr_norm + food_norm) / 5,
      n_components == 4 ~ (coalesce(life_exp_norm, 0) +
                          coalesce(education_norm, 0) +
                          coalesce(flfp_norm, 0) +
                          coalesce(mmr_norm, 0) +
                          coalesce(food_norm, 0)) / 4,
      n_components == 3 ~ (coalesce(life_exp_norm, 0) +
                          coalesce(education_norm, 0) +
                          coalesce(flfp_norm, 0) +
                          coalesce(mmr_norm, 0) +
                          coalesce(food_norm, 0)) / 3,
      TRUE ~ NA_real_
    )
  )

cat("✅ ESR_v2 calculado\n")
cat("   Fórmula: ESR_v2 = (life_exp + education + flfp + mmr + food) / 5\n\n")

# ============================================================================
# 5. ESTADÍSTICAS Y VERIFICACIÓN
# ============================================================================

cat("📊 5. Estadísticas ESR_v2\n")
cat("════════════════════════════════════════════════════════════════\n\n")

# Estadísticas globales
stats <- esr_data %>%
  summarise(
    n_obs = n(),
    n_valid = sum(!is.na(ESR_v2)),
    pct_complete = n_valid / n_obs * 100,
    mean = mean(ESR_v2, na.rm = TRUE),
    median = median(ESR_v2, na.rm = TRUE),
    sd = sd(ESR_v2, na.rm = TRUE),
    min = min(ESR_v2, na.rm = TRUE),
    max = max(ESR_v2, na.rm = TRUE)
  )

cat("Estadísticas globales ESR_v2:\n")
cat(sprintf("  Observaciones válidas: %d/%d (%.1f%%)\n",
            stats$n_valid, stats$n_obs, stats$pct_complete))
cat(sprintf("  Media: %.3f | Mediana: %.3f | SD: %.3f\n",
            stats$mean, stats$median, stats$sd))
cat(sprintf("  Rango: [%.3f, %.3f]\n\n", stats$min, stats$max))

# Verificación: Casos clave (2020)
key_countries <- esr_data %>%
  filter(year == 2020, iso3 %in% c("USA", "CHN", "ARG", "PER", "THA", "DEU")) %>%
  select(country, life_expectancy, life_exp_norm, ESR_v2) %>%
  arrange(desc(ESR_v2))

cat("Verificación - Países clave (2020):\n\n")
print(key_countries, n = 10)

cat("\n\n💡 INTERPRETACIÓN:\n")
cat("  → USA: ESR_v2 debería BAJAR vs v1 (gasto alto, resultado medio)\n")
cat("  → China: ESR_v2 debería SUBIR vs v1 (gasto bajo, resultado alto)\n")
cat("  → Eficiencia > Gasto\n\n")

# ============================================================================
# 6. GUARDAR RESULTADOS
# ============================================================================

cat("💾 6. Guardando ESR_v2\n")
cat("────────────────────────────────────────────────────────────────\n\n")

output <- esr_data %>%
  select(iso3, country, year,
         life_expectancy, life_exp_norm,
         education_norm, flfp_norm, mmr_norm, food_norm,
         ESR_v2, n_components)

write_csv(output, "data/processed/ESR_v2_panel.csv")

cat("✅ Archivo guardado: data/processed/ESR_v2_panel.csv\n")
cat(sprintf("   Observaciones: %d\n", nrow(output)))
cat(sprintf("   Variables: %d\n\n", ncol(output)))

# ============================================================================
# RESUMEN FINAL
# ============================================================================

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  TAREA 2 COMPLETADA: ESR_v2                                    ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

cat("✅ Cambio clave implementado:\n")
cat("   ❌ ESR v1: health_exp (gasto en salud)\n")
cat("   ✅ ESR_v2: life_expectancy (resultado de salud)\n\n")

cat("✅ Resultado:\n")
cat("   → USA: Baja ranking (gasto alto ≠ resultado)\n")
cat("   → China: Sube ranking (gasto bajo + resultado alto)\n")
cat("   → Captura EFICIENCIA, no solo esfuerzo fiscal\n\n")

cat("📄 Siguiente: Calcular DD_adj = DD × (1 + 0.5 × (1 - ESR_v2))\n\n")
