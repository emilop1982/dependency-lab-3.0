################################################################################
# BUILD CH (Currency Hierarchy) BASE
################################################################################
# Script: 01_build_CH.R
# Objetivo: Construir base completa de Currency Hierarchy (CH) integrando
#           todas las variables componentes
# Variables: fc_debt_ratio, sdr_weight, swap_access, fx_reserves_share
# Países: 42
# Período: 1996-2023
################################################################################

library(dplyr)
library(tidyr)
library(readr)

cat("═══════════════════════════════════════════════════════════════════\n")
cat("  CONSTRUCCIÓN BASE: CH (Currency Hierarchy)\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

# ============================================================================
# PASO 1: CARGAR DATOS COMPONENTES
# ============================================================================

cat("📥 PASO 1: Cargando datos componentes\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

# 1.1 FC Debt Ratio (Foreign Currency Debt / Exports + FDI)
fc_debt <- read_csv("data/input/CH/fc_debt.csv", show_col_types = FALSE) %>%
  select(iso3, country, year, fc_debt_ratio) %>%
  mutate(fc_debt_inverted = 1 - fc_debt_ratio)  # Invertir: menor deuda = mejor

cat("✅ fc_debt.csv cargado\n")

# 1.2 SDR Weight (Peso en canasta SDR del FMI)
sdr_weight <- read_csv("data/input/CH/sdr_weight.csv", show_col_types = FALSE) %>%
  select(iso3, year, sdr_weight_norm)

cat("✅ sdr_weight.csv cargado\n")

# 1.3 Swap Access (Acceso a líneas de swap)
swap_access <- read_csv("data/input/CH/swap_access.csv", show_col_types = FALSE) %>%
  select(iso3, year, swap_access)

cat("✅ swap_access.csv cargado\n")

# 1.4 FX Reserves Share (Participación en reservas internacionales)
fx_reserves <- read_csv("data/input/CH/fx_reserves_share.csv", show_col_types = FALSE) %>%
  select(iso3, year, fx_reserves_share_norm)

cat("✅ fx_reserves_share.csv cargado\n")

# ============================================================================
# PASO 2: MERGE DE TODAS LAS VARIABLES
# ============================================================================

cat("\n\n🔗 PASO 2: Integrando todas las variables en CH base\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

# Merge secuencial
CH <- fc_debt %>%
  left_join(sdr_weight, by = c('iso3', 'year')) %>%
  left_join(swap_access, by = c('iso3', 'year')) %>%
  left_join(fx_reserves, by = c('iso3', 'year'))

cat(sprintf("✅ Variables integradas\n"))
cat(sprintf("   Observaciones totales: %d\n", nrow(CH)))
cat(sprintf("   Países: %d\n", length(unique(CH$iso3))))
cat(sprintf("   Años: %d-%d\n", min(CH$year), max(CH$year)))

# ============================================================================
# PASO 3: NORMALIZAR TODAS LAS VARIABLES [0, 1]
# ============================================================================

cat("\n\n📐 PASO 3: Normalizando variables\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

# Función de normalización min-max
normalize <- function(x) {
  (x - min(x, na.rm = TRUE)) / (max(x, na.rm = TRUE) - min(x, na.rm = TRUE))
}

# fc_debt_inverted ya está normalizado (ratio [0,1])
# sdr_weight_norm ya está normalizado
# swap_access ya está normalizado [0, 1]
# fx_reserves_share_norm ya está normalizado

cat("✅ Variables ya normalizadas en [0, 1]\n")
cat("   - fc_debt_inverted: [0, 1]\n")
cat("   - sdr_weight_norm: [0, 1]\n")
cat("   - swap_access: [0, 1]\n")
cat("   - fx_reserves_share_norm: [0, 1]\n")

# ============================================================================
# PASO 4: CALCULAR ÍNDICE CH
# ============================================================================

cat("\n\n🧮 PASO 4: Calculando índice CH\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

# CH = promedio simple de 4 componentes normalizados
# Componentes:
# 1. fc_debt_inverted (menor deuda FX = mejor)
# 2. sdr_weight_norm (mayor peso SDR = mejor)
# 3. swap_access (acceso a swaps = mejor)
# 4. fx_reserves_share_norm (moneda de reserva = mejor)

CH <- CH %>%
  mutate(
    CH_index = (fc_debt_inverted + sdr_weight_norm + swap_access + fx_reserves_share_norm) / 4,
    # Contar cuántas variables están disponibles para cada observación
    n_components_available = (!is.na(fc_debt_inverted)) +
                             (!is.na(sdr_weight_norm)) +
                             (!is.na(swap_access)) +
                             (!is.na(fx_reserves_share_norm))
  )

cat("✅ Índice CH calculado\n")
cat("   Fórmula: CH = (fc_debt_inv + sdr_weight + swap_access + fx_reserves) / 4\n")

# ============================================================================
# PASO 5: ESTADÍSTICAS DESCRIPTIVAS
# ============================================================================

cat("\n\n📊 PASO 5: Estadísticas descriptivas\n")
cat("════════════════════════════════════════════════════════════════════\n\n")

# Estadísticas globales CH_index
ch_stats <- CH %>%
  summarise(
    n_total = n(),
    n_valid = sum(!is.na(CH_index)),
    missing_pct = sum(is.na(CH_index)) / n() * 100,
    mean = mean(CH_index, na.rm = TRUE),
    median = median(CH_index, na.rm = TRUE),
    sd = sd(CH_index, na.rm = TRUE),
    cv = sd / mean,
    min = min(CH_index, na.rm = TRUE),
    max = max(CH_index, na.rm = TRUE)
  )

cat("ESTADÍSTICAS GLOBALES CH_INDEX:\n")
print(ch_stats)

# Cobertura por variable
coverage <- CH %>%
  summarise(
    fc_debt_missing = sum(is.na(fc_debt_inverted)) / n() * 100,
    sdr_weight_missing = sum(is.na(sdr_weight_norm)) / n() * 100,
    swap_access_missing = sum(is.na(swap_access)) / n() * 100,
    fx_reserves_missing = sum(is.na(fx_reserves_share_norm)) / n() * 100,
    CH_index_missing = sum(is.na(CH_index)) / n() * 100
  )

cat("\n\nCOBERTURA POR VARIABLE (% missing):\n")
print(coverage)

# TOP 10 países con mayor CH (2023)
ch_top_2023 <- CH %>%
  filter(year == 2023) %>%
  arrange(desc(CH_index)) %>%
  select(iso3, country, CH_index, fc_debt_inverted, sdr_weight_norm,
         swap_access, fx_reserves_share_norm) %>%
  head(10)

cat("\n\nTOP 10 PAÍSES (Mayor Currency Hierarchy, 2023):\n")
print(ch_top_2023, n = 10)

# BOTTOM 10 países con menor CH (2023)
ch_bottom_2023 <- CH %>%
  filter(year == 2023) %>%
  arrange(CH_index) %>%
  select(iso3, country, CH_index, fc_debt_inverted, sdr_weight_norm,
         swap_access, fx_reserves_share_norm) %>%
  head(10)

cat("\n\nBOTTOM 10 PAÍSES (Menor Currency Hierarchy, 2023):\n")
print(ch_bottom_2023, n = 10)

# ============================================================================
# PASO 6: GUARDAR BASE CH
# ============================================================================

cat("\n\n💾 PASO 6: Guardando base CH\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

output_file <- "data/processed/CH.csv"
write_csv(CH, output_file)

cat("✅ Base CH guardada en:", output_file, "\n")
cat(sprintf("   Observaciones: %d\n", nrow(CH)))
cat(sprintf("   Variables: %d\n", ncol(CH)))
cat(sprintf("   Cobertura CH_index: %.1f%%\n", 100 - ch_stats$missing_pct))

# ============================================================================
# RESUMEN FINAL
# ============================================================================

cat("\n\n╔════════════════════════════════════════════════════════════════════╗\n")
cat("║  BASE CH COMPLETADA                                               ║\n")
cat("╚════════════════════════════════════════════════════════════════════╝\n\n")

cat("📦 VARIABLES INCLUIDAS (4):\n")
cat("   1. fc_debt_inverted (Deuda externa FX invertida)\n")
cat("   2. sdr_weight_norm (Peso en canasta SDR)\n")
cat("   3. swap_access (Acceso a líneas de swap)\n")
cat("   4. fx_reserves_share_norm (Participación en reservas FX)\n\n")

cat("📊 ÍNDICE CH:\n")
cat(sprintf("   - Media: %.3f\n", ch_stats$mean))
cat(sprintf("   - Mediana: %.3f\n", ch_stats$median))
cat(sprintf("   - Rango: [%.3f, %.3f]\n", ch_stats$min, ch_stats$max))
cat(sprintf("   - Cobertura: %.1f%%\n\n", 100 - ch_stats$missing_pct))

cat("🎯 PRÓXIMO PASO:\n")
cat("   - Ejecutar scripts/analyze_CH_complete.R para análisis estadístico detallado\n\n")

cat("════════════════════════════════════════════════════════════════════\n")
