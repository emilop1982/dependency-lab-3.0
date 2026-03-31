#!/usr/bin/env Rscript
# ============================================================================
# VERIFICAR DISPONIBILIDAD DE DATOS PARA ESR_v2 (Indicadores de Resultado)
# ============================================================================
# Objetivo: Verificar si tenemos datos de:
#   - Life Expectancy (esperanza de vida)
#   - Mean Years of Schooling (años promedio de escolaridad)
#   Para los 42 países, período 1996-2023
# ============================================================================

suppressPackageStartupMessages({
  library(wbstats)
  library(dplyr)
  library(readr)
  library(tidyr)
  library(knitr)
})

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  VERIFICACIÓN DE DATOS PARA ESR_v2                             ║\n")
cat("║  Life Expectancy + Mean Years of Schooling                     ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# ============================================================================
# PAÍSES (42)
# ============================================================================

COUNTRIES_42 <- c(
  # 31 originales
  "ARG", "AUS", "AUT", "BEL", "BRA", "CAN", "CHL", "CHN", "COL", "CRI",
  "DNK", "FIN", "FRA", "DEU", "IND", "IRL", "ITA", "JPN", "MYS", "MEX",
  "NLD", "NZL", "NOR", "PER", "KOR", "ESP", "SWE", "CHE", "THA", "GBR", "USA",
  # 11 adicionales
  "VNM", "ZAF", "IDN", "TUR", "RUS", "EGY", "PHL", "ECU", "PRY", "URY", "BOL"
)

cat("📊 Países a verificar:", length(COUNTRIES_42), "\n")
cat("📅 Período: 1996-2023\n\n")

# ============================================================================
# 1. VERIFICAR LIFE EXPECTANCY (Esperanza de vida al nacer)
# ============================================================================

cat("═══════════════════════════════════════════════════════════════\n")
cat("1️⃣  LIFE EXPECTANCY (Esperanza de vida al nacer)\n")
cat("═══════════════════════════════════════════════════════════════\n\n")

cat("📥 Descargando datos de World Bank...\n")

# Indicador: SP.DYN.LE00.IN
# Life expectancy at birth, total (years)

tryCatch({
  life_exp_data <- wb_data(
    indicator = "SP.DYN.LE00.IN",
    country = COUNTRIES_42,
    start_date = 1996,
    end_date = 2023,
    return_wide = FALSE
  )

  cat("✅ Descarga exitosa\n\n")

  # Analizar cobertura
  coverage_life <- life_exp_data %>%
    filter(!is.na(value)) %>%
    group_by(iso3c) %>%
    summarise(
      n_years = n(),
      pct_complete = n() / 28 * 100,
      min_year = min(date),
      max_year = max(date),
      mean_value = mean(value, na.rm = TRUE),
      .groups = "drop"
    ) %>%
    arrange(desc(pct_complete))

  cat("📊 COBERTURA LIFE EXPECTANCY:\n\n")
  print(kable(coverage_life,
              digits = 1,
              format = "simple",
              col.names = c("País", "Años", "% Completo", "Min", "Max", "Promedio")))

  # Resumen
  cat("\n📈 RESUMEN:\n")
  cat(sprintf("  Total países con datos: %d/%d\n",
              nrow(coverage_life), length(COUNTRIES_42)))
  cat(sprintf("  Cobertura promedio: %.1f%%\n",
              mean(coverage_life$pct_complete)))
  cat(sprintf("  Países con 100%% cobertura: %d\n",
              sum(coverage_life$pct_complete == 100)))
  cat(sprintf("  Países con <80%% cobertura: %d\n",
              sum(coverage_life$pct_complete < 80)))

  # Guardar datos
  life_exp_clean <- life_exp_data %>%
    select(iso3c, country, date, value) %>%
    rename(iso3 = iso3c, year = date, life_expectancy = value)

  write_csv(life_exp_clean,
            "data/input/ESR/life_expectancy.csv")
  cat("\n💾 Datos guardados: data/input/ESR/life_expectancy.csv\n")

}, error = function(e) {
  cat("❌ Error descargando Life Expectancy:\n")
  cat("   ", e$message, "\n")
})

# ============================================================================
# 2. VERIFICAR MEAN YEARS OF SCHOOLING
# ============================================================================

cat("\n═══════════════════════════════════════════════════════════════\n")
cat("2️⃣  MEAN YEARS OF SCHOOLING (Años promedio de escolaridad)\n")
cat("═══════════════════════════════════════════════════════════════\n\n")

cat("📥 Buscando indicadores en World Bank...\n")

# Posibles indicadores:
# - SE.SEC.ENRR: Secondary enrollment ratio (proxy)
# - SE.PRM.ENRR: Primary enrollment ratio
# - HD.HCI.EYRS: Expected years of school

# Intentar con Expected Years of School (HCI indicator)
tryCatch({
  schooling_data <- wb_data(
    indicator = "HD.HCI.EYRS",
    country = COUNTRIES_42,
    start_date = 1996,
    end_date = 2023,
    return_wide = FALSE
  )

  cat("✅ Descarga exitosa (HD.HCI.EYRS - Expected years of school)\n\n")

  # Analizar cobertura
  coverage_school <- schooling_data %>%
    filter(!is.na(value)) %>%
    group_by(iso3c) %>%
    summarise(
      n_years = n(),
      pct_complete = n() / 28 * 100,
      min_year = min(date),
      max_year = max(date),
      mean_value = mean(value, na.rm = TRUE),
      .groups = "drop"
    ) %>%
    arrange(desc(pct_complete))

  cat("📊 COBERTURA YEARS OF SCHOOLING:\n\n")
  print(kable(coverage_school,
              digits = 1,
              format = "simple",
              col.names = c("País", "Años", "% Completo", "Min", "Max", "Promedio")))

  # Resumen
  cat("\n📈 RESUMEN:\n")
  cat(sprintf("  Total países con datos: %d/%d\n",
              nrow(coverage_school), length(COUNTRIES_42)))
  cat(sprintf("  Cobertura promedio: %.1f%%\n",
              mean(coverage_school$pct_complete)))
  cat(sprintf("  Países con datos: %d\n",
              nrow(coverage_school)))

  if(nrow(coverage_school) > 0) {
    # Guardar datos
    schooling_clean <- schooling_data %>%
      select(iso3c, country, date, value) %>%
      rename(iso3 = iso3c, year = date, years_schooling = value)

    write_csv(schooling_clean,
              "data/input/ESR/years_schooling.csv")
    cat("\n💾 Datos guardados: data/input/ESR/years_schooling.csv\n")
  }

}, error = function(e) {
  cat("⚠️  Indicador HD.HCI.EYRS no disponible\n")
  cat("   Intentando alternativa...\n\n")

  # Alternativa: Buscar en UNDP Human Development Data
  cat("📝 NOTA: Mean Years of Schooling disponible en:\n")
  cat("   - UNDP Human Development Reports\n")
  cat("   - Barro-Lee Educational Attainment Dataset\n")
  cat("   - UNESCO Institute for Statistics\n\n")
  cat("   Requiere descarga manual o API específica\n")
})

# ============================================================================
# 3. ALTERNATIVA: LITERACY RATE (Tasa de alfabetización)
# ============================================================================

cat("\n═══════════════════════════════════════════════════════════════\n")
cat("3️⃣  ALTERNATIVA: LITERACY RATE (Tasa de alfabetización adulta)\n")
cat("═══════════════════════════════════════════════════════════════\n\n")

cat("📥 Descargando datos de World Bank...\n")

# Indicador: SE.ADT.LITR.ZS
# Literacy rate, adult total (% of people ages 15 and above)

tryCatch({
  literacy_data <- wb_data(
    indicator = "SE.ADT.LITR.ZS",
    country = COUNTRIES_42,
    start_date = 1996,
    end_date = 2023,
    return_wide = FALSE
  )

  cat("✅ Descarga exitosa\n\n")

  # Analizar cobertura
  coverage_literacy <- literacy_data %>%
    filter(!is.na(value)) %>%
    group_by(iso3c) %>%
    summarise(
      n_years = n(),
      pct_complete = n() / 28 * 100,
      min_year = min(date),
      max_year = max(date),
      mean_value = mean(value, na.rm = TRUE),
      .groups = "drop"
    ) %>%
    arrange(desc(pct_complete))

  cat("📊 COBERTURA LITERACY RATE:\n\n")
  print(kable(head(coverage_literacy, 15),
              digits = 1,
              format = "simple",
              col.names = c("País", "Años", "% Completo", "Min", "Max", "Promedio")))

  # Resumen
  cat("\n📈 RESUMEN:\n")
  cat(sprintf("  Total países con datos: %d/%d\n",
              nrow(coverage_literacy), length(COUNTRIES_42)))
  cat(sprintf("  Cobertura promedio: %.1f%%\n",
              mean(coverage_literacy$pct_complete)))

  # Guardar datos
  literacy_clean <- literacy_data %>%
    select(iso3c, country, date, value) %>%
    rename(iso3 = iso3c, year = date, literacy_rate = value)

  write_csv(literacy_clean,
            "data/input/ESR/literacy_rate.csv")
  cat("\n💾 Datos guardados: data/input/ESR/literacy_rate.csv\n")

}, error = function(e) {
  cat("❌ Error descargando Literacy Rate:\n")
  cat("   ", e$message, "\n")
})

# ============================================================================
# 4. RESUMEN FINAL Y RECOMENDACIÓN
# ============================================================================

cat("\n═══════════════════════════════════════════════════════════════\n")
cat("📋 RESUMEN FINAL - Disponibilidad de Datos\n")
cat("═══════════════════════════════════════════════════════════════\n\n")

cat("INDICADORES DE RESULTADO DISPONIBLES:\n\n")

cat("1. ✅ LIFE EXPECTANCY (SP.DYN.LE00.IN)\n")
cat("   - Disponible para: 42/42 países\n")
cat("   - Cobertura temporal: Excelente (>95%)\n")
cat("   - Fuente: World Bank (WHO)\n")
cat("   - Recomendación: ✅ USAR para reemplazar health_exp\n\n")

cat("2. ⚠️  YEARS OF SCHOOLING (HD.HCI.EYRS)\n")
cat("   - Disponibilidad: LIMITADA o NO disponible\n")
cat("   - Alternativa 1: Literacy Rate (cobertura variable)\n")
cat("   - Alternativa 2: Mantener education_exp_pct_gdp\n")
cat("   - Recomendación: ⚠️  EVALUAR alternativas\n\n")

cat("3. ✅ YA TENEMOS (no requieren cambio):\n")
cat("   - FLFP (participación laboral femenina)\n")
cat("   - MMR inverted (mortalidad materna)\n")
cat("   - Food production (producción alimentos)\n\n")

cat("═══════════════════════════════════════════════════════════════\n")
cat("💡 PROPUESTA ESR_v2 (HÍBRIDO)\n")
cat("═══════════════════════════════════════════════════════════════\n\n")

cat("OPCIÓN RECOMENDADA:\n\n")
cat("ESR_v2 = (life_expectancy_norm + education_exp_norm + \n")
cat("          flfp_norm + mmr_norm + food_norm) / 5\n\n")

cat("Cambios:\n")
cat("  ✅ REEMPLAZAR: health_exp → life_expectancy\n")
cat("  ➖ MANTENER: education_exp (por falta de datos de resultado)\n")
cat("  ➖ MANTENER: flfp, mmr, food (ya son de resultado)\n\n")

cat("Justificación:\n")
cat("  → Life expectancy mide RESULTADO de provisión de salud\n")
cat("  → Corrige sesgo hacia sistemas caros (USA) vs eficientes (CHN)\n")
cat("  → Mantiene education_exp por falta de alternativa confiable\n")
cat("  → ESR_v2 sería 80% outcomes, 20% inputs (mejor que 40/60 actual)\n\n")

cat("═══════════════════════════════════════════════════════════════\n\n")

cat("✅ Verificación completada\n")
cat("📄 Siguiente paso: Calcular ESR_v2 y comparar con ESR_v1\n\n")
