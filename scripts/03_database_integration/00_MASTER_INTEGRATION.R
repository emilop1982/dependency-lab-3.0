# ===================================================================
# MASTER INTEGRATION: MACRODATABASE V8 → V9
# ===================================================================
# Purpose: Integrate CH, ESR, SMC, and SDI v2.0 into MACRODATABASE
# Mode: INTERACTIVE - Pauses at each step for user verification
# Input: MACRODATABASE_V8_OFFICIAL.csv (160 cols, 31 countries)
# Output: MACRODATABASE_V9_OFFICIAL.csv (187 cols, 42 countries)
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║     MASTER INTEGRATION: MACRODATABASE V8 → V9                 ║\n")
cat("║     MODO INTERACTIVO - Verificación paso a paso               ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

library(dplyr)
library(readr)
library(tidyr)

# Configuration
BASE_DIR <- "../SDI-Lopez-2025/01_data/raw"
PROCESSED_DIR <- "../../data/processed/SDI_v2.0"
OUTPUT_DIR <- "../../data/processed/final"
dir.create(OUTPUT_DIR, recursive = TRUE, showWarnings = FALSE)

# Helper function: Wait for user confirmation
wait_for_user <- function(message = "¿Continuar al siguiente paso? (y/n): ") {
  cat("\n")
  cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
  cat("⏸️  ", message, "\n")
  cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")

  response <- readline(prompt = "Respuesta: ")

  if (tolower(response) != "y") {
    cat("❌ Proceso detenido por el usuario.\n")
    cat("💡 Puedes reiniciar desde este paso después de revisar.\n")
    stop("Integration stopped by user")
  }

  cat("✅ Confirmado. Continuando...\n\n")
}

# Start timer
start_time <- Sys.time()

# ===================================================================
# PASO 1: CARGAR Y VALIDAR MACRODATABASE V8
# ===================================================================

cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat("PASO 1/8: Cargar y Validar MACRODATABASE V8\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n")

cat("📥 Cargando MACRODATABASE_V8_OFFICIAL.csv...\n")

v8_path <- file.path(BASE_DIR, "MACRODATABASE_V8_OFFICIAL.csv")

if (!file.exists(v8_path)) {
  stop("❌ ERROR: MACRODATABASE_V8_OFFICIAL.csv no encontrado en:", v8_path)
}

v8 <- read_csv(v8_path, show_col_types = FALSE)

cat("✅ V8 cargado exitosamente\n\n")

# Validaciones
cat("🔍 VALIDACIONES V8:\n")
cat(sprintf("  • Columnas: %d (esperadas: 160)\n", ncol(v8)))
cat(sprintf("  • Filas: %d\n", nrow(v8)))
cat(sprintf("  • Países únicos: %d\n", n_distinct(v8$iso3)))
cat(sprintf("  • Rango años: %d - %d\n", min(v8$year), max(v8$year)))

# Verificar columnas clave
required_cols <- c("iso3", "year", "pais", "CD", "FD", "PD", "TD", "ND", "DD", "SDI")
missing_cols <- setdiff(required_cols, names(v8))

if (length(missing_cols) > 0) {
  stop("❌ ERROR: Columnas faltantes en V8: ", paste(missing_cols, collapse = ", "))
}

cat("  ✓ Todas las columnas clave presentes\n")

# Mostrar países
cat("\n📊 Países en V8:\n")
paises_v8 <- v8 %>% distinct(iso3, pais) %>% arrange(iso3)
print(paises_v8, n = 31)

cat("\n📈 Estadísticas SDI v1.5:\n")
cat(sprintf("  • Media: %.3f\n", mean(v8$SDI, na.rm = TRUE)))
cat(sprintf("  • SD: %.3f\n", sd(v8$SDI, na.rm = TRUE)))
cat(sprintf("  • Min: %.3f (%s)\n",
    min(v8$SDI, na.rm = TRUE),
    v8$pais[which.min(v8$SDI)]))
cat(sprintf("  • Max: %.3f (%s)\n",
    max(v8$SDI, na.rm = TRUE),
    v8$pais[which.max(v8$SDI)]))

wait_for_user("✓ Verificar que V8 está correcto. ¿Continuar al PASO 2?")

# ===================================================================
# PASO 2: AGREGAR 20 VARIABLES NUEVAS (CH, ESR, SMC)
# ===================================================================

cat("\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat("PASO 2/8: Agregar 20 Variables Nuevas (CH/ESR/SMC)\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n")

cat("📥 Cargando componentes CH, ESR, SMC...\n")

# Cargar todos los componentes individuales
INPUT_CH <- "../../data/input/CH"
INPUT_ESR <- "../../data/input/ESR"
INPUT_SMC <- "../../data/input/SMC"

# CH (5 components)
fc_debt <- read_csv(file.path(INPUT_CH, "fc_debt_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, fc_debt_ratio)

swap_lines <- read_csv(file.path(INPUT_CH, "swap_lines_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, swap_access)

sdr_weight <- read_csv(file.path(INPUT_CH, "sdr_weight_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, sdr_weight)

fx_reserves <- read_csv(file.path(INPUT_CH, "fx_reserves_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, fx_reserves_share)

sov_rating <- read_csv(file.path(INPUT_CH, "sov_rating_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, sov_rating_norm)

# ESR (8 components)
health_exp <- read_csv(file.path(INPUT_ESR, "health_exp_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, health_exp_pct_gdp)

education_exp <- read_csv(file.path(INPUT_ESR, "education_exp_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, education_exp_pct_gdp)

social_prot <- read_csv(file.path(INPUT_ESR, "social_prot_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, social_prot_coverage)

slums <- read_csv(file.path(INPUT_ESR, "slums_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, slum_population_pct_inverted)

flfp <- read_csv(file.path(INPUT_ESR, "flfp_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, flfp_rate)

mmr <- read_csv(file.path(INPUT_ESR, "mmr_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, mmr_inverted)

uhc <- read_csv(file.path(INPUT_ESR, "uhc_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, uhc_index_norm)

food_sov <- read_csv(file.path(INPUT_ESR, "food_sov_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, food_production_norm)

# SMC (7 components)
public_emp <- read_csv(file.path(INPUT_SMC, "public_emp_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, public_emp_pct)

banking_cbi <- read_csv(file.path(INPUT_SMC, "banking_cbi_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, cbi_inverted)

gfcf_public <- read_csv(file.path(INPUT_SMC, "gfcf_public_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, gfcf_public_pct_gdp)

kaopen <- read_csv(file.path(INPUT_SMC, "kaopen_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, kaopen_inverted)

fdi_reg <- read_csv(file.path(INPUT_SMC, "fdi_regulation_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, fdi_regulation_index)

monetary_sov <- read_csv(file.path(INPUT_SMC, "monetary_sov_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, monetary_sov_index)

mva <- read_csv(file.path(INPUT_SMC, "mva_pib_raw.csv"), show_col_types = FALSE) %>%
  select(iso3, year, mva_pct_gdp)

cat("✅ 20 componentes cargados\n\n")

# MERGE secuencial
cat("🔗 Haciendo merge con V8...\n")

v8_extended <- v8 %>%
  left_join(fc_debt, by = c("iso3", "year")) %>%
  left_join(swap_lines, by = c("iso3", "year")) %>%
  left_join(sdr_weight, by = c("iso3", "year")) %>%
  left_join(fx_reserves, by = c("iso3", "year")) %>%
  left_join(sov_rating, by = c("iso3", "year")) %>%
  left_join(health_exp, by = c("iso3", "year")) %>%
  left_join(education_exp, by = c("iso3", "year")) %>%
  left_join(social_prot, by = c("iso3", "year")) %>%
  left_join(slums, by = c("iso3", "year")) %>%
  left_join(flfp, by = c("iso3", "year")) %>%
  left_join(mmr, by = c("iso3", "year")) %>%
  left_join(uhc, by = c("iso3", "year")) %>%
  left_join(food_sov, by = c("iso3", "year")) %>%
  left_join(public_emp, by = c("iso3", "year")) %>%
  left_join(banking_cbi, by = c("iso3", "year")) %>%
  left_join(gfcf_public, by = c("iso3", "year")) %>%
  left_join(kaopen, by = c("iso3", "year")) %>%
  left_join(fdi_reg, by = c("iso3", "year")) %>%
  left_join(monetary_sov, by = c("iso3", "year")) %>%
  left_join(mva, by = c("iso3", "year"))

cat("✅ Merge completado\n\n")

cat("📊 RESULTADO PASO 2:\n")
cat(sprintf("  • Columnas: %d → %d (+%d)\n", ncol(v8), ncol(v8_extended), ncol(v8_extended) - ncol(v8)))
cat(sprintf("  • Filas: %d (sin cambios)\n", nrow(v8_extended)))

# Reporte de missing data
cat("\n📉 Missing data por variable nueva:\n")
new_vars <- c("fc_debt_ratio", "swap_access", "sdr_weight", "fx_reserves_share", "sov_rating_norm",
              "health_exp_pct_gdp", "education_exp_pct_gdp", "social_prot_coverage",
              "slum_population_pct_inverted", "flfp_rate", "mmr_inverted", "uhc_index_norm",
              "food_production_norm", "public_emp_pct", "cbi_inverted", "gfcf_public_pct_gdp",
              "kaopen_inverted", "fdi_regulation_index", "monetary_sov_index", "mva_pct_gdp")

missing_report <- sapply(new_vars, function(var) {
  if (var %in% names(v8_extended)) {
    sum(is.na(v8_extended[[var]])) / nrow(v8_extended) * 100
  } else {
    NA
  }
})

missing_df <- data.frame(
  Variable = new_vars,
  Missing_Pct = round(missing_report, 1)
) %>% arrange(desc(Missing_Pct))

print(missing_df, n = 20)

wait_for_user("✓ Revisar variables agregadas y missing data. ¿Continuar al PASO 3?")

# ===================================================================
# PASO 3: AGREGAR ÍNDICES (CH, ESR, SMC)
# ===================================================================

cat("\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n")
cat("PASO 3/8: Agregar Índices CH, ESR, SMC\n")
cat("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n")

cat("📥 Cargando índices calculados...\n")

ch_index <- read_csv(file.path(PROCESSED_DIR, "CH_index_panel.csv"), show_col_types = FALSE) %>%
  select(iso3, year, CH_index)

esr_index <- read_csv(file.path(PROCESSED_DIR, "ESR_index_panel.csv"), show_col_types = FALSE) %>%
  select(iso3, year, ESR_index)

smc_index <- read_csv(file.path(PROCESSED_DIR, "SMC_index_panel.csv"), show_col_types = FALSE) %>%
  select(iso3, year, SMC_index)

v8_with_indices <- v8_extended %>%
  left_join(ch_index, by = c("iso3", "year")) %>%
  left_join(esr_index, by = c("iso3", "year")) %>%
  left_join(smc_index, by = c("iso3", "year"))

cat("✅ Índices agregados\n\n")

cat("📊 RESULTADO PASO 3:\n")
cat(sprintf("  • Columnas: %d → %d (+3)\n", ncol(v8_extended), ncol(v8_with_indices)))

# Estadísticas de índices
cat("\n📈 Estadísticas de índices:\n\n")

indices_stats <- v8_with_indices %>%
  summarise(
    CH_mean = mean(CH_index, na.rm = TRUE),
    CH_sd = sd(CH_index, na.rm = TRUE),
    ESR_mean = mean(ESR_index, na.rm = TRUE),
    ESR_sd = sd(ESR_index, na.rm = TRUE),
    SMC_mean = mean(SMC_index, na.rm = TRUE),
    SMC_sd = sd(SMC_index, na.rm = TRUE)
  )

print(indices_stats)

# Correlaciones
cat("\n🔗 Matriz de correlaciones:\n")
cor_matrix <- v8_with_indices %>%
  select(CH_index, ESR_index, SMC_index) %>%
  cor(use = "complete.obs")

print(round(cor_matrix, 3))

wait_for_user("✓ Revisar índices y correlaciones. ¿Continuar al PASO 4?")

cat("\n💾 Guardando checkpoint (v8_with_indices.csv)...\n")
write_csv(v8_with_indices, file.path(OUTPUT_DIR, "checkpoint_step3.csv"))
cat("✅ Checkpoint guardado\n")

# Continue with remaining steps...
cat("\n🎯 PASOS 4-8 se ejecutarán a continuación...\n")
cat("   (Script completo en desarrollo)\n\n")

end_time <- Sys.time()
elapsed <- difftime(end_time, start_time, units = "mins")

cat("⏱️  Tiempo transcurrido: ", round(as.numeric(elapsed), 2), " minutos\n\n")
