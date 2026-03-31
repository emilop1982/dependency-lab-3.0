#!/usr/bin/env Rscript
# ============================================================================
# TAREA: Integrar SMC en MACRODATABASE_V9
# ============================================================================
# Objetivo: Agregar SMC_index y sus 6 componentes a MACRODATABASE_V9
# ============================================================================

suppressPackageStartupMessages({
  library(dplyr)
  library(readr)
})

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  Integrar SMC en MACRODATABASE_V9                             ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# ============================================================================
# 1. CARGAR MACRODATABASE_V9 ACTUAL
# ============================================================================

cat("📂 1. Cargando MACRODATABASE_V9 actual\n")
cat("────────────────────────────────────────────────────────────────\n\n")

v9 <- read_csv("data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv",
               show_col_types = FALSE)

cat(sprintf("  ✓ MACRODATABASE_V9: %d observaciones, %d variables\n",
            nrow(v9), ncol(v9)))

# ============================================================================
# 2. CARGAR SMC
# ============================================================================

cat("\n📂 2. Cargando SMC (State Mediating Capacity)\n")
cat("────────────────────────────────────────────────────────────────\n\n")

smc <- read_csv("data/processed/SMC.csv", show_col_types = FALSE) %>%
  select(iso3, year,
         SMC_index,
         SMC_mva = mva_norm,
         SMC_gfcf_public = gfcf_public_norm,
         SMC_kaopen = kaopen_inverted,
         SMC_cbi = cbi_inverted,
         SMC_fdi_regulation = fdi_regulation_norm,
         SMC_monetary_sov = monetary_sov)

cat(sprintf("  ✓ SMC: %d observaciones\n", nrow(smc)))
cat("  ✓ Variables SMC:\n")
cat("    • SMC_index - State Mediating Capacity Index\n")
cat("    • SMC_mva - Manufacturing Value Added (normalized)\n")
cat("    • SMC_gfcf_public - Public Investment (normalized)\n")
cat("    • SMC_kaopen - Capital Controls (inverted)\n")
cat("    • SMC_cbi - Central Bank Independence (inverted)\n")
cat("    • SMC_fdi_regulation - FDI Regulation Index\n")
cat("    • SMC_monetary_sov - Monetary Sovereignty\n\n")

# ============================================================================
# 3. MERGE SMC CON V9
# ============================================================================

cat("🔗 3. Integrando SMC en MACRODATABASE_V9\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# Verificar si SMC ya existe en V9
smc_cols_in_v9 <- intersect(colnames(smc), colnames(v9))
if(length(smc_cols_in_v9) > 2) {  # Más que iso3, year
  cat("  ⚠️  SMC ya existe en V9, será reemplazado\n\n")
  # Remover columnas SMC existentes
  v9 <- v9 %>% select(-any_of(setdiff(colnames(smc), c("iso3", "year"))))
}

# Merge
v9_updated <- v9 %>%
  left_join(smc, by = c("iso3", "year"))

cat(sprintf("  ✓ MACRODATABASE_V9 actualizado: %d observaciones\n", nrow(v9_updated)))
cat(sprintf("  ✓ Variables: %d (antes) → %d (después)\n",
            ncol(v9), ncol(v9_updated)))
cat(sprintf("  ✓ Variables nuevas agregadas: %d\n\n", ncol(v9_updated) - ncol(v9)))

# ============================================================================
# 4. VERIFICAR COBERTURA SMC
# ============================================================================

cat("📊 4. Verificación de cobertura SMC\n")
cat("════════════════════════════════════════════════════════════════\n\n")

coverage_smc <- v9_updated %>%
  summarise(
    total_obs = n(),
    smc_coverage = sum(!is.na(SMC_index)),
    smc_pct = smc_coverage / total_obs * 100
  )

cat(sprintf("Cobertura SMC:\n"))
cat(sprintf("  SMC_index: %d/%d (%.1f%%)\n\n",
            coverage_smc$smc_coverage,
            coverage_smc$total_obs,
            coverage_smc$smc_pct))

# ============================================================================
# 5. GUARDAR MACRODATABASE_V9 ACTUALIZADO
# ============================================================================

cat("💾 5. Guardando MACRODATABASE_V9 actualizado\n")
cat("────────────────────────────────────────────────────────────────\n\n")

output_path <- "data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv"
write_csv(v9_updated, output_path)

cat(sprintf("✅ Archivo guardado: %s\n", output_path))
cat(sprintf("   Observaciones: %d\n", nrow(v9_updated)))
cat(sprintf("   Variables: %d\n", ncol(v9_updated)))
cat(sprintf("   Tamaño: %.2f MB\n\n", file.size(output_path) / 1024^2))

# ============================================================================
# 6. ACTUALIZAR DICCIONARIO DE VARIABLES
# ============================================================================

cat("📖 6. Actualizando diccionario de variables\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# Cargar diccionario existente
dict_existing <- read_csv("data/processed/MACRODATABASE_V9/DICTIONARY_V9_NEW_VARIABLES.csv",
                         show_col_types = FALSE)

# Nuevas variables SMC
smc_vars <- data.frame(
  variable = c("SMC_index", "SMC_mva", "SMC_gfcf_public", "SMC_kaopen",
               "SMC_cbi", "SMC_fdi_regulation", "SMC_monetary_sov"),
  description = c(
    "State Mediating Capacity Index (promedio de 6 componentes)",
    "Manufacturing Value Added % GDP normalizado (percentil 5-95)",
    "Public Gross Fixed Capital Formation % GDP normalizado (percentil 5-95)",
    "Capital Account Openness inverted: 1 - KAOPEN (mayor control = mayor valor)",
    "Central Bank Independence inverted: 1 - CBI (menor independencia = mayor valor)",
    "FDI Regulation Index normalizado (mayor regulación = mayor valor)",
    "Monetary Sovereignty (1 = moneda propia, 0.8 = Eurozona, 0 = dolarizado)"
  ),
  source = c(
    "Calculado (promedio)", "World Bank WDI", "World Bank WDI",
    "Chinn-Ito Database", "Garriga CBI Dataset", "OECD FDI Index",
    "Calculado (manual)"
  ),
  range = c(
    "[0, 1]", "[0, 1]", "[0, 1]", "[0, 1]", "[0, 1]", "[0, 1]", "[0, 0.8, 1]"
  ),
  stringsAsFactors = FALSE
)

# Verificar si SMC ya está en diccionario
if(any(dict_existing$variable %in% smc_vars$variable)) {
  cat("  ⚠️  SMC ya existe en diccionario, será actualizado\n\n")
  dict_updated <- dict_existing %>%
    filter(!variable %in% smc_vars$variable) %>%
    bind_rows(smc_vars) %>%
    arrange(variable)
} else {
  dict_updated <- bind_rows(dict_existing, smc_vars) %>%
    arrange(variable)
}

# Guardar diccionario actualizado
dict_path <- "data/processed/MACRODATABASE_V9/DICTIONARY_V9_NEW_VARIABLES.csv"
write_csv(dict_updated, dict_path)

cat(sprintf("✅ Diccionario actualizado: %s\n", dict_path))
cat(sprintf("   Variables totales: %d (antes) → %d (después)\n\n",
            nrow(dict_existing), nrow(dict_updated)))

# ============================================================================
# 7. RESUMEN
# ============================================================================

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  INTEGRACIÓN SMC COMPLETADA                                    ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

cat("✅ SMC integrado en MACRODATABASE_V9:\n")
cat(sprintf("   • %d observaciones\n", nrow(v9_updated)))
cat(sprintf("   • %d variables (+7 SMC)\n", ncol(v9_updated)))
cat(sprintf("   • Cobertura SMC: %.1f%%\n\n", coverage_smc$smc_pct))

cat("✅ Variables SMC agregadas (7):\n")
cat("   • SMC_index (índice principal)\n")
cat("   • SMC_mva (manufactura)\n")
cat("   • SMC_gfcf_public (inversión pública)\n")
cat("   • SMC_kaopen (controles de capital)\n")
cat("   • SMC_cbi (independencia banco central)\n")
cat("   • SMC_fdi_regulation (regulación IED)\n")
cat("   • SMC_monetary_sov (soberanía monetaria)\n\n")

cat("📄 Siguiente: Análisis comparativo SDI v1.5 vs v2.0\n\n")
