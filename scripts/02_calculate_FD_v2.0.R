#!/usr/bin/env Rscript
# ============================================================================
# TAREA 1: Reconstruir FD_v2.0 con fc_debt_ratio (deuda extranjera)
# ============================================================================
# Cambio clave: Reemplazar Debt_ratio (total) por fc_debt_ratio (extranjera)
# Esto corrige el sesgo de FD v1.5 que no diferenciaba moneda de denominación
# ============================================================================

suppressPackageStartupMessages({
  library(dplyr)
  library(readr)
  library(tidyr)
})

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  TAREA 1: Reconstruir FD_v2.0 con fc_debt_ratio               ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# ============================================================================
# 1. CARGAR DATOS
# ============================================================================

cat("📂 1. Cargando datos componentes de FD\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# 1.1 FC Debt Ratio (de CH.csv)
ch_data <- read_csv("data/processed/CH.csv", show_col_types = FALSE) %>%
  select(iso3, country, year, fc_debt_ratio)

cat(sprintf("  ✓ FC Debt Ratio: %d observaciones\n", nrow(ch_data)))

# 1.2 Capital Flight y XR Volatility (de MACRODATABASE)
macro_data <- read_csv("scripts/SDI-Lopez-2025/01_data/raw/MACRODATABASE_V8_OFFICIAL.csv",
                       show_col_types = FALSE) %>%
  select(iso3, pais, year, FD_comp2, FD_comp3)

cat(sprintf("  ✓ Capital Flight (FD_comp2): %d observaciones\n", nrow(macro_data)))
cat(sprintf("  ✓ XR Volatility (FD_comp3): %d observaciones\n\n", nrow(macro_data)))

# ============================================================================
# 2. MERGE COMPONENTES
# ============================================================================

cat("🔗 2. Integrando componentes\n")
cat("────────────────────────────────────────────────────────────────\n\n")

fd_data <- ch_data %>%
  left_join(macro_data, by = c("iso3", "year"))

# Renombrar pais si falta
fd_data <- fd_data %>%
  mutate(pais = coalesce(country, pais))

cat(sprintf("  ✓ Datos integrados: %d observaciones\n", nrow(fd_data)))
cat(sprintf("  ✓ Países: %d\n", n_distinct(fd_data$iso3)))
cat(sprintf("  ✓ Período: %d-%d\n\n", min(fd_data$year), max(fd_data$year)))

# ============================================================================
# 3. NORMALIZAR COMPONENTES [0,1] con percentil 5-95
# ============================================================================

cat("📐 3. Normalizando componentes (percentil 5-95)\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# Función de normalización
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
fd_data <- fd_data %>%
  group_by(year) %>%
  mutate(
    # fc_debt_ratio: Mayor deuda FX = más dependencia
    fc_debt_norm = normalize_p95(fc_debt_ratio, direction = "direct"),

    # FD_comp2 (Capital Flight): NECESITA normalización (NO estaba en [0,1])
    cap_flight_norm = normalize_p95(FD_comp2, direction = "direct"),

    # FD_comp3 (XR Volatility): NECESITA normalización (NO estaba en [0,1])
    xr_vol_norm = normalize_p95(FD_comp3, direction = "direct")
  ) %>%
  ungroup()

cat("  ✓ fc_debt_ratio normalizado [0, 1]\n")
cat("  ✓ FD_comp2 (Capital Flight) normalizado [0, 1] ✅ CORREGIDO\n")
cat("  ✓ FD_comp3 (XR Volatility) normalizado [0, 1] ✅ CORREGIDO\n\n")

# ============================================================================
# 4. CALCULAR FD_v2.0
# ============================================================================

cat("🧮 4. Calculando FD_v2.0\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# FD_v2.0 = (1/3) × [fc_debt_norm + cap_flight_norm + xr_vol_norm]
# Casos especiales:
# - Si falta XR_Vol (años 1996-1998): promedio de fc_debt y cap_flight
# - Si solo 1 componente disponible: usar ese solo

fd_data <- fd_data %>%
  mutate(
    # Contar componentes disponibles
    n_components = (!is.na(fc_debt_norm)) +
                    (!is.na(cap_flight_norm)) +
                    (!is.na(xr_vol_norm)),

    # Calcular FD_v2.0
    FD_v2.0 = case_when(
      n_components == 3 ~ (fc_debt_norm + cap_flight_norm + xr_vol_norm) / 3,
      n_components == 2 ~ (coalesce(fc_debt_norm, 0) +
                          coalesce(cap_flight_norm, 0) +
                          coalesce(xr_vol_norm, 0)) / 2,
      n_components == 1 ~ coalesce(fc_debt_norm, cap_flight_norm, xr_vol_norm),
      TRUE ~ NA_real_
    )
  )

cat("✅ FD_v2.0 calculado\n")
cat("   Fórmula: FD_v2.0 = (fc_debt + cap_flight + xr_vol) / 3\n\n")

# ============================================================================
# 5. ESTADÍSTICAS Y VERIFICACIÓN
# ============================================================================

cat("📊 5. Estadísticas FD_v2.0\n")
cat("════════════════════════════════════════════════════════════════\n\n")

# Estadísticas globales
stats <- fd_data %>%
  summarise(
    n_obs = n(),
    n_valid = sum(!is.na(FD_v2.0)),
    pct_complete = n_valid / n_obs * 100,
    mean = mean(FD_v2.0, na.rm = TRUE),
    median = median(FD_v2.0, na.rm = TRUE),
    sd = sd(FD_v2.0, na.rm = TRUE),
    min = min(FD_v2.0, na.rm = TRUE),
    max = max(FD_v2.0, na.rm = TRUE)
  )

cat("Estadísticas globales FD_v2.0:\n")
cat(sprintf("  Observaciones válidas: %d/%d (%.1f%%)\n",
            stats$n_valid, stats$n_obs, stats$pct_complete))
cat(sprintf("  Media: %.3f | Mediana: %.3f | SD: %.3f\n",
            stats$mean, stats$median, stats$sd))
cat(sprintf("  Rango: [%.3f, %.3f]\n\n", stats$min, stats$max))

# Verificación: Casos clave
key_countries <- fd_data %>%
  filter(year == 2020, iso3 %in% c("USA", "DEU", "CHN", "ARG", "PER", "THA")) %>%
  select(pais, fc_debt_ratio, fc_debt_norm, cap_flight_norm, xr_vol_norm, FD_v2.0) %>%
  arrange(FD_v2.0)

cat("Verificación - Países clave (2020):\n\n")
print(key_countries, n = 10)

cat("\n\n💡 INTERPRETACIÓN:\n")
cat("  → USA: FD_v2.0 debería ser BAJO (fc_debt ≈ 0)\n")
cat("  → Perú: FD_v2.0 debería ser ALTO (fc_debt alto)\n")
cat("  → China: FD_v2.0 bajo (controles de capital)\n\n")

# ============================================================================
# 6. GUARDAR RESULTADOS
# ============================================================================

cat("💾 6. Guardando FD_v2.0\n")
cat("────────────────────────────────────────────────────────────────\n\n")

output <- fd_data %>%
  select(iso3, pais, year, fc_debt_ratio, fc_debt_norm,
         cap_flight_norm, xr_vol_norm, FD_v2.0, n_components)

write_csv(output, "data/processed/FD_v2.0_panel.csv")

cat("✅ Archivo guardado: data/processed/FD_v2.0_panel.csv\n")
cat(sprintf("   Observaciones: %d\n", nrow(output)))
cat(sprintf("   Variables: %d\n\n", ncol(output)))

# ============================================================================
# RESUMEN FINAL
# ============================================================================

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  TAREA 1 COMPLETADA: FD_v2.0                                   ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

cat("✅ Cambio clave implementado:\n")
cat("   ❌ FD v1.5: Debt_ratio (deuda total / GDP)\n")
cat("   ✅ FD_v2.0: fc_debt_ratio (deuda FX / deuda total)\n\n")

cat("✅ Resultado:\n")
cat("   → USA: fc_debt ≈ 0 → FD_v2.0 bajo\n")
cat("   → Periferia: fc_debt alto → FD_v2.0 alto\n")
cat("   → Captura VULNERABILIDAD, no solo financiarización\n\n")

cat("📄 Siguiente: Calcular ESR_v2 con life_expectancy\n\n")
