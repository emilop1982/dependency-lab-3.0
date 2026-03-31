#!/usr/bin/env Rscript
# ============================================================================
# TAREA 7: Consolidar MACRODATABASE_V9
# ============================================================================
# Objetivo: Crear MACRODATABASE_V9 con:
# - SDI_v2.0 y sus 6 dimensiones (CD, FD_adj, PD, TD, ND, DD_adj)
# - Componentes internos de CH (fc_debt_inverted, sdr_weight, swap, fx_reserves)
# - Componentes internos de ESR_v2 (life_exp, education, flfp, mmr, food)
# - Mantener variables originales de V8
# ============================================================================

suppressPackageStartupMessages({
  library(dplyr)
  library(readr)
  library(tidyr)
})

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  TAREA 7: Consolidar MACRODATABASE_V9                         ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# ============================================================================
# 1. CARGAR MACRODATABASE_V8 (BASE)
# ============================================================================

cat("📂 1. Cargando MACRODATABASE_V8 (base)\n")
cat("────────────────────────────────────────────────────────────────\n\n")

v8 <- read_csv("scripts/SDI-Lopez-2025/01_data/raw/MACRODATABASE_V8_OFFICIAL.csv",
               show_col_types = FALSE)

cat(sprintf("  ✓ MACRODATABASE_V8: %d observaciones, %d variables\n", nrow(v8), ncol(v8)))
cat(sprintf("  ✓ Período: %d-%d\n\n", min(v8$year, na.rm = TRUE), max(v8$year, na.rm = TRUE)))

# ============================================================================
# 2. CARGAR SDI_v2.0 Y DIMENSIONES AJUSTADAS
# ============================================================================

cat("📂 2. Cargando SDI_v2.0 y dimensiones ajustadas\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# SDI_v2.0 completo (tiene CD, FD_adj, PD, TD, ND, DD_adj, SDI_v2.0)
sdi_v2 <- read_csv("data/processed/SDI_v2.0_PANEL.csv", show_col_types = FALSE) %>%
  select(iso3, year, SDI_v2.0, FD_adj_v2 = FD_adj, DD_adj_v2 = DD_adj)

cat(sprintf("  ✓ SDI_v2.0: %d observaciones\n\n", nrow(sdi_v2)))

# ============================================================================
# 3. CARGAR COMPONENTES INTERNOS DE CH
# ============================================================================

cat("📂 3. Cargando componentes internos de CH\n")
cat("────────────────────────────────────────────────────────────────\n\n")

ch_components <- read_csv("data/processed/CH.csv", show_col_types = FALSE) %>%
  select(iso3, year,
         CH_index,
         CH_fc_debt_inverted = fc_debt_inverted,
         CH_fc_debt_ratio = fc_debt_ratio,
         CH_sdr_weight = sdr_weight_norm,
         CH_swap_access = swap_access,
         CH_fx_reserves = fx_reserves_share_norm)

cat(sprintf("  ✓ CH componentes: %d observaciones\n", nrow(ch_components)))
cat("     Variables: CH_index, fc_debt_inverted, fc_debt_ratio,\n")
cat("                sdr_weight, swap_access, fx_reserves_share\n\n")

# ============================================================================
# 4. CARGAR COMPONENTES INTERNOS DE ESR_v2
# ============================================================================

cat("📂 4. Cargando componentes internos de ESR_v2\n")
cat("────────────────────────────────────────────────────────────────\n\n")

esr_v2_components <- read_csv("data/processed/ESR_v2_panel.csv", show_col_types = FALSE) %>%
  select(iso3, year,
         ESR_v2,
         ESR_life_exp = life_expectancy,
         ESR_life_exp_norm = life_exp_norm,
         ESR_education_norm = education_norm,
         ESR_flfp_norm = flfp_norm,
         ESR_mmr_norm = mmr_norm,
         ESR_food_norm = food_norm)

cat(sprintf("  ✓ ESR_v2 componentes: %d observaciones\n", nrow(esr_v2_components)))
cat("     Variables: ESR_v2, life_exp, life_exp_norm,\n")
cat("                education_norm, flfp_norm, mmr_norm, food_norm\n\n")

# ============================================================================
# 5. MERGE SECUENCIAL
# ============================================================================

cat("🔗 5. Consolidando MACRODATABASE_V9\n")
cat("────────────────────────────────────────────────────────────────\n\n")

v9 <- v8 %>%
  # Añadir SDI_v2.0 y dimensiones ajustadas
  left_join(sdi_v2, by = c("iso3", "year")) %>%
  # Añadir componentes CH
  left_join(ch_components, by = c("iso3", "year")) %>%
  # Añadir componentes ESR_v2
  left_join(esr_v2_components, by = c("iso3", "year"))

cat(sprintf("  ✓ MACRODATABASE_V9 consolidado: %d observaciones\n", nrow(v9)))
cat(sprintf("  ✓ Variables: %d (V8) + %d (nuevas) = %d total\n",
            ncol(v8), ncol(v9) - ncol(v8), ncol(v9)))
cat(sprintf("  ✓ Período: %d-%d\n\n", min(v9$year, na.rm = TRUE), max(v9$year, na.rm = TRUE)))

# ============================================================================
# 6. VERIFICACIÓN DE COBERTURA
# ============================================================================

cat("📊 6. Verificación de cobertura\n")
cat("════════════════════════════════════════════════════════════════\n\n")

coverage <- v9 %>%
  summarise(
    total_obs = n(),
    SDI_v2_coverage = sum(!is.na(SDI_v2.0)),
    SDI_v2_pct = SDI_v2_coverage / total_obs * 100,
    CH_coverage = sum(!is.na(CH_index)),
    CH_pct = CH_coverage / total_obs * 100,
    ESR_v2_coverage = sum(!is.na(ESR_v2)),
    ESR_v2_pct = ESR_v2_coverage / total_obs * 100,
    FD_adj_coverage = sum(!is.na(FD_adj_v2)),
    FD_adj_pct = FD_adj_coverage / total_obs * 100,
    DD_adj_coverage = sum(!is.na(DD_adj_v2)),
    DD_adj_pct = DD_adj_coverage / total_obs * 100
  )

cat("Cobertura de nuevas variables:\n\n")
cat(sprintf("  SDI_v2.0:   %4d/%d (%.1f%%)\n",
            coverage$SDI_v2_coverage, coverage$total_obs, coverage$SDI_v2_pct))
cat(sprintf("  CH_index:   %4d/%d (%.1f%%)\n",
            coverage$CH_coverage, coverage$total_obs, coverage$CH_pct))
cat(sprintf("  ESR_v2:     %4d/%d (%.1f%%)\n",
            coverage$ESR_v2_coverage, coverage$total_obs, coverage$ESR_v2_pct))
cat(sprintf("  FD_adj:     %4d/%d (%.1f%%)\n",
            coverage$FD_adj_coverage, coverage$total_obs, coverage$FD_adj_pct))
cat(sprintf("  DD_adj:     %4d/%d (%.1f%%)\n\n",
            coverage$DD_adj_coverage, coverage$total_obs, coverage$DD_adj_pct))

# ============================================================================
# 7. LISTADO DE NUEVAS VARIABLES
# ============================================================================

cat("📋 7. Nuevas variables en MACRODATABASE_V9\n")
cat("════════════════════════════════════════════════════════════════\n\n")

new_vars <- setdiff(colnames(v9), colnames(v8))

cat(sprintf("Total de nuevas variables: %d\n\n", length(new_vars)))

cat("ÍNDICES PRINCIPALES:\n")
cat("  • SDI_v2.0              - Synthetic Dependency Index v2.0\n")
cat("  • CH_index              - Currency Hierarchy Index\n")
cat("  • ESR_v2                - Expanded Social Reproduction v2\n\n")

cat("DIMENSIONES AJUSTADAS:\n")
cat("  • FD_adj_v2             - Financial Dependency ajustado por CH\n")
cat("  • DD_adj_v2             - Distributive Dependency ajustado por ESR_v2\n\n")

cat("COMPONENTES CH (Currency Hierarchy):\n")
cat("  • CH_fc_debt_inverted   - Foreign Currency Debt (invertido)\n")
cat("  • CH_fc_debt_ratio      - Foreign Currency Debt Ratio\n")
cat("  • CH_sdr_weight         - SDR Basket Weight\n")
cat("  • CH_swap_access        - Central Bank Swap Lines Access\n")
cat("  • CH_fx_reserves        - FX Reserves Share\n\n")

cat("COMPONENTES ESR_v2 (Expanded Social Reproduction):\n")
cat("  • ESR_life_exp          - Life Expectancy (años)\n")
cat("  • ESR_life_exp_norm     - Life Expectancy normalizado\n")
cat("  • ESR_education_norm    - Education Expenditure normalizado\n")
cat("  • ESR_flfp_norm         - Female Labor Force Participation normalizado\n")
cat("  • ESR_mmr_norm          - Maternal Mortality Ratio normalizado (invertido)\n")
cat("  • ESR_food_norm         - Food Sovereignty normalizado\n\n")

# ============================================================================
# 8. GUARDAR MACRODATABASE_V9
# ============================================================================

cat("💾 8. Guardando MACRODATABASE_V9\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# Crear directorio si no existe
dir.create("data/processed/MACRODATABASE_V9", showWarnings = FALSE, recursive = TRUE)

# Guardar
output_path <- "data/processed/MACRODATABASE_V9/MACRODATABASE_V9_OFFICIAL.csv"
write_csv(v9, output_path)

cat(sprintf("✅ Archivo guardado: %s\n", output_path))
cat(sprintf("   Observaciones: %d\n", nrow(v9)))
cat(sprintf("   Variables: %d\n", ncol(v9)))
cat(sprintf("   Tamaño: %.2f MB\n\n", file.size(output_path) / 1024^2))

# ============================================================================
# 9. CREAR DICCIONARIO DE VARIABLES
# ============================================================================

cat("📖 9. Creando diccionario de variables nuevas\n")
cat("────────────────────────────────────────────────────────────────\n\n")

dictionary <- data.frame(
  variable = c("SDI_v2.0", "CH_index", "ESR_v2", "FD_adj_v2", "DD_adj_v2",
               "CH_fc_debt_inverted", "CH_fc_debt_ratio", "CH_sdr_weight",
               "CH_swap_access", "CH_fx_reserves",
               "ESR_life_exp", "ESR_life_exp_norm", "ESR_education_norm",
               "ESR_flfp_norm", "ESR_mmr_norm", "ESR_food_norm"),
  description = c(
    "Synthetic Dependency Index v2.0 (PCA de 6 dimensiones ajustadas)",
    "Currency Hierarchy Index (promedio de 4 componentes monetarios)",
    "Expanded Social Reproduction v2 (promedio de 5 componentes sociales)",
    "Financial Dependency ajustado por Currency Hierarchy",
    "Distributive Dependency ajustado por ESR v2",
    "Foreign Currency Debt Share (invertido): 1 - (FC_debt/Total_debt)",
    "Foreign Currency Debt Ratio: FC_debt / Total_debt",
    "SDR Basket Weight (normalizado percentil 5-95)",
    "Central Bank Swap Lines Access (dummy 0/1)",
    "Share of Global FX Reserves (normalizado percentil 5-95)",
    "Life Expectancy at birth (años)",
    "Life Expectancy normalizado (percentil 5-95)",
    "Education Expenditure % GDP normalizado (percentil 5-95)",
    "Female Labor Force Participation Rate normalizado (percentil 5-95)",
    "Maternal Mortality Ratio normalizado e invertido (percentil 5-95)",
    "Food Sovereignty Index normalizado (percentil 5-95)"
  ),
  source = c(
    "Calculado (PCA)", "Calculado (promedio)", "Calculado (promedio)",
    "Calculado (ajuste)", "Calculado (ajuste)",
    "Calculado (BIS)", "Calculado (BIS)", "IMF SDR", "Swap lines databases", "IMF COFER",
    "World Bank WDI", "Calculado", "Calculado", "Calculado", "Calculado", "Calculado"
  ),
  range = c(
    "[0, 1]", "[0, 1]", "[0, 1]", "[-∞, +∞]", "[0, +∞]",
    "[0, 1]", "[0, 1]", "[0, 1]", "[0, 1]", "[0, 1]",
    "[50, 85]", "[0, 1]", "[0, 1]", "[0, 1]", "[0, 1]", "[0, 1]"
  )
)

dict_path <- "data/processed/MACRODATABASE_V9/DICTIONARY_V9_NEW_VARIABLES.csv"
write_csv(dictionary, dict_path)

cat(sprintf("✅ Diccionario guardado: %s\n\n", dict_path))

# ============================================================================
# RESUMEN FINAL
# ============================================================================

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  TAREA 7 COMPLETADA: MACRODATABASE_V9                         ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

cat("✅ MACRODATABASE_V9 creado exitosamente\n\n")

cat("📊 CONTENIDO:\n")
cat(sprintf("   • %d observaciones\n", nrow(v9)))
cat(sprintf("   • %d variables (%d nuevas)\n", ncol(v9), length(new_vars)))
cat(sprintf("   • %d países\n", n_distinct(v9$iso3)))
cat(sprintf("   • Período: %d-%d\n\n", min(v9$year, na.rm = TRUE), max(v9$year, na.rm = TRUE)))

cat("✅ NUEVAS VARIABLES:\n")
cat("   • SDI_v2.0 (con FD_adj y DD_adj)\n")
cat("   • CH componentes (4 variables)\n")
cat("   • ESR_v2 componentes (6 variables)\n\n")

cat("📄 Siguiente: Generar documentación completa\n\n")
