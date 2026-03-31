################################################################################
# 01_imf_fas_public_banking.R
# Descarga y procesa datos del IMF Financial Access Survey
# Para SCR: % de activos bancarios en manos públicas
# Dependency Lab 3.0
################################################################################

library(tidyverse)
library(IMFData)
library(countrycode)

# Crear directorios
dir.create("data/input/SCR", recursive = TRUE, showWarnings = FALSE)
dir.create("data/processed/SCR", recursive = TRUE, showWarnings = FALSE)

cat("============================================\n")
cat("DESCARGA IMF FINANCIAL ACCESS SURVEY (FAS)\n")
cat("============================================\n\n")

# =============================================================================
# 1. EXPLORAR DATABASES DISPONIBLES
# =============================================================================

cat("1. Explorando databases IMF disponibles...\n")

# Obtener lista de databases
databases <- DataflowMethod('IMF')

# Buscar Financial Access Survey
fas_db <- databases %>%
  filter(str_detect(DatabaseID, "FAS") | str_detect(DatabaseText, "Financial Access"))

if (nrow(fas_db) > 0) {
  cat("✓ Financial Access Survey encontrado:\n")
  print(fas_db)
} else {
  cat("⚠ No se encontró FAS directamente. Mostrando databases disponibles:\n")
  print(head(databases, 20))
}

# Database ID para FAS
fas_id <- "FAS"

# =============================================================================
# 2. EXPLORAR ESTRUCTURA FAS
# =============================================================================

cat("\n2. Explorando estructura FAS...\n")

# Obtener estructura del dataset
fas_structure <- DataStructureMethod(fas_id)

# Ver dimensiones disponibles
cat("\nDimensiones disponibles:\n")
print(names(fas_structure))

# Ver indicadores disponibles
if ("Indicator" %in% names(fas_structure)) {
  indicators <- fas_structure$Indicator

  # Buscar indicadores relacionados con bancos públicos/estatales
  public_bank_indicators <- indicators %>%
    filter(str_detect(tolower(Description), "public|state|government|ownership"))

  cat("\n✓ Indicadores relacionados con banca pública:\n")
  print(public_bank_indicators)
} else {
  cat("\n⚠ No se encontró dimensión 'Indicator'\n")
  cat("Dimensiones disponibles:\n")
  print(names(fas_structure))
}

# =============================================================================
# 3. DESCARGAR DATOS
# =============================================================================

cat("\n3. Descargando datos...\n")

# Indicadores objetivo (ajustar según disponibilidad)
# Típicamente: Assets in public banks (% of total bank assets)
target_indicators <- c(
  "FBKAST_PA_GOV",  # Assets public banks
  "FBKAST_PA_FOR",  # Assets foreign banks
  "FBKAST_PA_PRI"   # Assets private banks
)

# Intentar descarga
tryCatch({
  # Descargar todos los países, todos los años disponibles
  fas_data <- CompactDataMethod(
    DatabaseID = fas_id,
    QueryFilter = list(
      Indicator = target_indicators,
      Frequency = "A"  # Annual
    ),
    StartDate = "2000",
    EndDate = "2023"
  )

  cat("✓ Datos descargados exitosamente\n")
  cat(sprintf("  Observaciones: %d\n", nrow(fas_data)))
  cat(sprintf("  Países: %d\n", n_distinct(fas_data$REF_AREA)))
  cat(sprintf("  Años: %d-%d\n",
              min(as.numeric(fas_data$TIME_PERIOD), na.rm = TRUE),
              max(as.numeric(fas_data$TIME_PERIOD), na.rm = TRUE)))

  # Guardar datos crudos
  write_csv(fas_data, "data/input/SCR/IMF_FAS_raw.csv")
  cat("✓ Datos crudos guardados: data/input/SCR/IMF_FAS_raw.csv\n")

}, error = function(e) {
  cat("\n✗ Error en descarga:\n")
  cat(sprintf("  %s\n", e$message))
  cat("\n⚠ La descarga de IMF FAS requiere exploración manual de indicadores\n")
  cat("   Visita: https://data.imf.org/FAS\n")
  cat("   O usa el portal de datos del IMF para descargar manualmente\n")

  # Crear archivo de instrucciones
  instructions <- tibble(
    Task = "Download IMF Financial Access Survey",
    URL = "https://data.imf.org/?sk=E5DCAB7E-A5CA-4892-A6EA-598B5463A34C",
    Indicator = "Assets in public banks (% of total bank assets)",
    Alternative = "Or: Government bank branches per 100,000 adults",
    Period = "2000-2023",
    Format = "CSV",
    SaveTo = "data/input/SCR/IMF_FAS_public_banks.csv",
    Status = "MANUAL DOWNLOAD REQUIRED"
  )

  write_csv(instructions, "data/input/SCR/DOWNLOAD_INSTRUCTIONS_IMF_FAS.csv")
  cat("\n✓ Instrucciones guardadas: data/input/SCR/DOWNLOAD_INSTRUCTIONS_IMF_FAS.csv\n")
})

# =============================================================================
# 4. PROCESAR DATOS (si la descarga fue exitosa)
# =============================================================================

if (file.exists("data/input/SCR/IMF_FAS_raw.csv")) {
  cat("\n4. Procesando datos...\n")

  fas_raw <- read_csv("data/input/SCR/IMF_FAS_raw.csv", show_col_types = FALSE)

  # Procesar
  fas_processed <- fas_raw %>%
    mutate(
      iso3 = countrycode(REF_AREA, "imf", "iso3c"),
      year = as.numeric(TIME_PERIOD),
      value = as.numeric(OBS_VALUE)
    ) %>%
    filter(!is.na(iso3), !is.na(year), !is.na(value)) %>%
    select(iso3, year, indicator = INDICATOR, value)

  # Pivotar para tener % público
  fas_wide <- fas_processed %>%
    pivot_wider(names_from = indicator, values_from = value)

  # Guardar procesado
  write_csv(fas_processed, "data/processed/SCR/SCR_public_banking.csv")
  cat("✓ Datos procesados: data/processed/SCR/SCR_public_banking.csv\n")

  # Resumen
  cat("\nRESUMEN:\n")
  cat(sprintf("  Países: %d\n", n_distinct(fas_processed$iso3)))
  cat(sprintf("  Período: %d-%d\n", min(fas_processed$year), max(fas_processed$year)))
  cat(sprintf("  Cobertura promedio: %.1f%%\n",
              100 * sum(!is.na(fas_processed$value)) / nrow(fas_processed)))
}

cat("\n============================================\n")
cat("DESCARGA COMPLETADA\n")
cat("============================================\n")
