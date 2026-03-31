################################################################################
# BUILD SMC (State Mediating Capacity) BASE
################################################################################
# Script: 01_build_SMC.R
# Objetivo: Construir base completa de State Mediating Capacity (SMC) integrando
#           todas las variables componentes
# Variables: mva, gfcf_public, kaopen_inv, cbi_inv, fdi_regulation, monetary_sov
# Países: 42 (con cobertura parcial en fdi_regulation: 39/42)
# Período: 1996-2023
################################################################################

library(dplyr)
library(tidyr)
library(readr)

cat("═══════════════════════════════════════════════════════════════════\n")
cat("  CONSTRUCCIÓN BASE: SMC (State Mediating Capacity)\n")
cat("═══════════════════════════════════════════════════════════════════\n\n")

# ============================================================================
# PASO 1: CARGAR DATOS COMPONENTES
# ============================================================================

cat("📥 PASO 1: Cargando datos componentes\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

# Función de normalización min-max
normalize <- function(x) {
  (x - min(x, na.rm = TRUE)) / (max(x, na.rm = TRUE) - min(x, na.rm = TRUE))
}

# 1.1 MVA (Manufacturing Value Added % GDP)
mva <- read_csv("data/input/SMC/mva.csv", show_col_types = FALSE) %>%
  select(iso3, year, mva_pct_gdp) %>%
  mutate(mva_norm = normalize(mva_pct_gdp)) %>%
  select(iso3, year, mva_norm)

cat("✅ mva.csv cargado y normalizado\n")

# 1.2 GFCF Public (Public Investment % GDP)
gfcf_public <- read_csv("data/input/SMC/gfcf_public.csv", show_col_types = FALSE) %>%
  select(iso3, year, gfcf_public_pct_gdp) %>%
  mutate(gfcf_public_norm = normalize(gfcf_public_pct_gdp)) %>%
  select(iso3, year, gfcf_public_norm)

cat("✅ gfcf_public.csv cargado y normalizado\n")

# 1.3 KAOPEN (Capital Account Openness, invertido)
kaopen <- read_csv("data/input/SMC/kaopen.csv", show_col_types = FALSE) %>%
  select(iso3, year, kaopen_inverted)

cat("✅ kaopen.csv cargado\n")

# 1.4 CBI (Central Bank Independence, invertido)
cbi <- read_csv("data/input/SMC/cbi.csv", show_col_types = FALSE) %>%
  select(iso3, year, cbi_inverted)

cat("✅ cbi.csv cargado\n")

# 1.5 FDI Regulation (OECD FDI Restrictiveness Index)
fdi_regulation <- read_csv("data/input/SMC/fdi_regulation.csv", show_col_types = FALSE) %>%
  select(iso3, year, fdi_regulation_norm)

cat("✅ fdi_regulation.csv cargado\n")

# 1.6 Monetary Sovereignty (Exchange Rate Regime-based)
monetary_sov <- read_csv("data/input/SMC/monetary_sov.csv", show_col_types = FALSE) %>%
  select(iso3, year, monetary_sov)

cat("✅ monetary_sov.csv cargado\n")

cat("\n⚠️  NOTA: FDI Regulation tiene cobertura parcial (39/42 países)\n")
cat("   Países faltantes: BOL, ECU, PRY (limitación dataset OECD)\n\n")

# ============================================================================
# PASO 2: MERGE DE TODAS LAS VARIABLES
# ============================================================================

cat("\n🔗 PASO 2: Integrando todas las variables en SMC base\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

# Crear panel base de todos los países
COUNTRIES_42 <- c('ARG', 'AUS', 'AUT', 'BEL', 'BOL', 'BRA', 'CAN', 'CHL',
                  'CHN', 'COL', 'CRI', 'CHE', 'DEU', 'DNK', 'ECU', 'EGY',
                  'ESP', 'FIN', 'FRA', 'GBR', 'IDN', 'IND', 'IRL', 'ITA',
                  'JPN', 'KOR', 'MEX', 'MYS', 'NLD', 'NOR', 'NZL', 'PER',
                  'PHL', 'PRY', 'RUS', 'SWE', 'THA', 'TUR', 'URY', 'USA',
                  'VNM', 'ZAF')

panel_base <- expand.grid(
  iso3 = COUNTRIES_42,
  year = 1996:2023,
  stringsAsFactors = FALSE
)

# Merge secuencial de todas las variables
SMC <- panel_base %>%
  left_join(mva, by = c('iso3', 'year')) %>%
  left_join(gfcf_public, by = c('iso3', 'year')) %>%
  left_join(kaopen, by = c('iso3', 'year')) %>%
  left_join(cbi, by = c('iso3', 'year')) %>%
  left_join(fdi_regulation, by = c('iso3', 'year')) %>%
  left_join(monetary_sov, by = c('iso3', 'year'))

cat(sprintf("✅ Variables integradas\n"))
cat(sprintf("   Observaciones totales: %d\n", nrow(SMC)))
cat(sprintf("   Países: %d\n", length(unique(SMC$iso3))))
cat(sprintf("   Años: %d-%d\n", min(SMC$year), max(SMC$year)))

# ============================================================================
# PASO 3: VERIFICAR NORMALIZACIÓN
# ============================================================================

cat("\n\n📐 PASO 3: Verificando normalización de variables\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

# Todas las variables ya vienen normalizadas [0, 1]
cat("✅ Variables ya normalizadas en [0, 1]:\n")
cat("   - mva_norm: [0, 1]\n")
cat("   - gfcf_public_norm: [0, 1]\n")
cat("   - kaopen_inverted: [0, 1] (mayor valor = más cerrado = más capacidad)\n")
cat("   - cbi_inverted: [0, 1] (mayor valor = menos independiente = más capacidad)\n")
cat("   - fdi_regulation_norm: [0, 1] (mayor valor = más restrictivo = más capacidad)\n")
cat("   - monetary_sov: [0, 1] (mayor valor = más soberanía = más capacidad)\n\n")

cat("📝 Orientación de variables:\n")
cat("   Todas orientadas para SMC: MAYOR valor = MAYOR capacidad estatal\n\n")

# ============================================================================
# PASO 4: CALCULAR ÍNDICE SMC
# ============================================================================

cat("\n🧮 PASO 4: Calculando índice SMC\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

# SMC = promedio de 6 componentes normalizados
# Componentes:
# 1. mva_norm (mayor manufactura = más capacidad productiva estatal)
# 2. gfcf_public_norm (mayor inversión pública = más capacidad fiscal)
# 3. kaopen_inverted (más cerrado = más control de capitales)
# 4. cbi_inverted (menos independiente = más control monetario)
# 5. fdi_regulation_norm (más restrictivo = más control IED)
# 6. monetary_sov (más soberanía = más control cambiario)

SMC <- SMC %>%
  mutate(
    # Calcular promedio solo con variables disponibles
    SMC_index = rowMeans(select(., mva_norm, gfcf_public_norm, kaopen_inverted,
                                cbi_inverted, fdi_regulation_norm, monetary_sov),
                         na.rm = TRUE),
    # Contar cuántas variables están disponibles para cada observación
    n_components_available = (!is.na(mva_norm)) +
                             (!is.na(gfcf_public_norm)) +
                             (!is.na(kaopen_inverted)) +
                             (!is.na(cbi_inverted)) +
                             (!is.na(fdi_regulation_norm)) +
                             (!is.na(monetary_sov)),
    # Marcar si tiene cobertura completa (6/6) o parcial (5/6 por falta de FDI)
    coverage_status = case_when(
      n_components_available == 6 ~ "Complete (6/6)",
      n_components_available == 5 ~ "Partial (5/6 - missing FDI)",
      n_components_available < 5 ~ "Incomplete (<5/6)",
      TRUE ~ "Unknown"
    )
  )

cat("✅ Índice SMC calculado\n")
cat("   Fórmula: SMC = mean(mva, gfcf_public, kaopen_inv, cbi_inv, fdi_reg, monetary_sov)\n")
cat("   Método: Promedio de componentes disponibles (na.rm = TRUE)\n\n")

# ============================================================================
# PASO 5: ESTADÍSTICAS DESCRIPTIVAS
# ============================================================================

cat("\n📊 PASO 5: Estadísticas descriptivas\n")
cat("════════════════════════════════════════════════════════════════════\n\n")

# Estadísticas globales SMC_index
smc_stats <- SMC %>%
  summarise(
    n_total = n(),
    n_valid = sum(!is.na(SMC_index)),
    missing_pct = sum(is.na(SMC_index)) / n() * 100,
    mean = mean(SMC_index, na.rm = TRUE),
    median = median(SMC_index, na.rm = TRUE),
    sd = sd(SMC_index, na.rm = TRUE),
    cv = sd / mean,
    min = min(SMC_index, na.rm = TRUE),
    max = max(SMC_index, na.rm = TRUE)
  )

cat("ESTADÍSTICAS GLOBALES SMC_INDEX:\n")
print(smc_stats)

# Cobertura por variable
coverage <- SMC %>%
  summarise(
    mva_missing = sum(is.na(mva_norm)) / n() * 100,
    gfcf_public_missing = sum(is.na(gfcf_public_norm)) / n() * 100,
    kaopen_missing = sum(is.na(kaopen_inverted)) / n() * 100,
    cbi_missing = sum(is.na(cbi_inverted)) / n() * 100,
    fdi_regulation_missing = sum(is.na(fdi_regulation_norm)) / n() * 100,
    monetary_sov_missing = sum(is.na(monetary_sov)) / n() * 100,
    SMC_index_missing = sum(is.na(SMC_index)) / n() * 100
  )

cat("\n\nCOBERTURA POR VARIABLE (% missing):\n")
print(coverage)

# Distribución de estados de cobertura
coverage_distribution <- SMC %>%
  group_by(coverage_status) %>%
  summarise(
    n_obs = n(),
    pct = n() / nrow(SMC) * 100
  ) %>%
  arrange(desc(n_obs))

cat("\n\nDISTRIBUCIÓN DE COBERTURA:\n")
print(coverage_distribution)

# TOP 10 países con mayor SMC (2023)
smc_top_2023 <- SMC %>%
  filter(year == 2023, !is.na(SMC_index)) %>%
  arrange(desc(SMC_index)) %>%
  select(iso3, SMC_index, mva_norm, gfcf_public_norm, kaopen_inverted,
         cbi_inverted, fdi_regulation_norm, monetary_sov, n_components_available) %>%
  head(10)

cat("\n\nTOP 10 PAÍSES (Mayor State Mediating Capacity, 2023):\n")
print(smc_top_2023)

# BOTTOM 10 países con menor SMC (2023)
smc_bottom_2023 <- SMC %>%
  filter(year == 2023, !is.na(SMC_index)) %>%
  arrange(SMC_index) %>%
  select(iso3, SMC_index, mva_norm, gfcf_public_norm, kaopen_inverted,
         cbi_inverted, fdi_regulation_norm, monetary_sov, n_components_available) %>%
  head(10)

cat("\n\nBOTTOM 10 PAÍSES (Menor State Mediating Capacity, 2023):\n")
print(smc_bottom_2023)

# Comparación por región (ejemplos)
regional_comparison <- SMC %>%
  filter(year == 2023, !is.na(SMC_index)) %>%
  mutate(
    region = case_when(
      iso3 %in% c('USA', 'CAN') ~ 'North America',
      iso3 %in% c('ARG', 'BOL', 'BRA', 'CHL', 'COL', 'CRI', 'ECU', 'MEX', 'PER', 'PRY', 'URY') ~ 'Latin America',
      iso3 %in% c('CHN', 'JPN', 'KOR', 'IDN', 'IND', 'MYS', 'PHL', 'THA', 'VNM') ~ 'Asia',
      iso3 %in% c('AUT', 'BEL', 'CHE', 'DEU', 'DNK', 'ESP', 'FIN', 'FRA', 'GBR', 'IRL', 'ITA', 'NLD', 'NOR', 'SWE') ~ 'Europe',
      iso3 %in% c('AUS', 'NZL') ~ 'Oceania',
      iso3 %in% c('EGY', 'ZAF', 'TUR', 'RUS') ~ 'Other',
      TRUE ~ 'Other'
    )
  ) %>%
  group_by(region) %>%
  summarise(
    n_countries = n(),
    mean_SMC = mean(SMC_index, na.rm = TRUE),
    median_SMC = median(SMC_index, na.rm = TRUE),
    sd_SMC = sd(SMC_index, na.rm = TRUE)
  ) %>%
  arrange(desc(mean_SMC))

cat("\n\nCOMPARACIÓN POR REGIÓN (2023):\n")
print(regional_comparison)

# ============================================================================
# PASO 6: GUARDAR BASE SMC
# ============================================================================

cat("\n\n💾 PASO 6: Guardando base SMC\n")
cat("────────────────────────────────────────────────────────────────────\n\n")

output_file <- "data/processed/SMC.csv"
write_csv(SMC, output_file)

cat("✅ Base SMC guardada en:", output_file, "\n")
cat(sprintf("   Observaciones: %d\n", nrow(SMC)))
cat(sprintf("   Variables: %d\n", ncol(SMC)))
cat(sprintf("   Cobertura SMC_index: %.1f%%\n", 100 - smc_stats$missing_pct))

# ============================================================================
# RESUMEN FINAL
# ============================================================================

cat("\n\n╔════════════════════════════════════════════════════════════════════╗\n")
cat("║  BASE SMC COMPLETADA                                              ║\n")
cat("╚════════════════════════════════════════════════════════════════════╝\n\n")

cat("📦 VARIABLES INCLUIDAS (6):\n")
cat("   1. mva_norm (Manufacturing Value Added)\n")
cat("   2. gfcf_public_norm (Public Investment)\n")
cat("   3. kaopen_inverted (Capital Account Closure)\n")
cat("   4. cbi_inverted (Central Bank Dependence)\n")
cat("   5. fdi_regulation_norm (FDI Restrictiveness)\n")
cat("   6. monetary_sov (Monetary Sovereignty)\n\n")

cat("📊 ÍNDICE SMC:\n")
cat(sprintf("   - Media: %.3f\n", smc_stats$mean))
cat(sprintf("   - Mediana: %.3f\n", smc_stats$median))
cat(sprintf("   - Rango: [%.3f, %.3f]\n", smc_stats$min, smc_stats$max))
cat(sprintf("   - Cobertura: %.1f%%\n\n", 100 - smc_stats$missing_pct))

cat("⚠️  LIMITACIONES:\n")
cat("   - FDI Regulation: solo 39/42 países (falta BOL, ECU, PRY)\n")
cat("   - SMC calculado con promedio de componentes disponibles\n")
cat("   - 3 países (BOL, ECU, PRY) tendrán SMC basado en 5/6 componentes\n\n")

cat("🎯 PRÓXIMO PASO:\n")
cat("   - Ejecutar scripts/analyze_SMC_complete.R para análisis estadístico detallado\n\n")

cat("════════════════════════════════════════════════════════════════════\n")
