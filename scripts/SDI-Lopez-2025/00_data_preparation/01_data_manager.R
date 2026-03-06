# ===================================================================
# AGENT DATA MANAGER - SDI LÓPEZ (2025)
# ===================================================================
# Responsabilidad: Gestión integral de datos y fuentes
# Funcionalidades:
#   - Carga automática de MACRODATABASE_V4_con_EWN.csv
#   - Conversión automática String → Numeric con validación
#   - Mapeo de códigos de países (compatibilidad 42 países)
#   - Interpolación inteligente OECD-TiVA
#   - Control de calidad automático de datos
#   - Generación de metadatos por dataset

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║            AGENT DATA MANAGER - SDI LÓPEZ (2025)              ║\n")
cat("║              Gestión Integral de Datos y Fuentes              ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# ===================================================================
# CARGAR CONFIGURACIÓN
# ===================================================================

if (!exists("CONFIG")) {
  if (file.exists("00_setup/00_config.R")) {
    source("00_setup/00_config.R")
  } else {
    stop("❌ Error: No se encontró la configuración del proyecto")
  }
}

# ===================================================================
# CARGAR PAQUETES NECESARIOS
# ===================================================================

suppressPackageStartupMessages({
  library(dplyr)
  library(readr)
  library(tidyr)
  library(zoo)      # Para interpolación
  library(stringr)  # Para manipulación de strings
})

cat("✅ Paquetes cargados\n\n")

# ===================================================================
# FUNCIONES DE CARGA DE DATOS
# ===================================================================

#' Cargar MACRODATABASE con validación
load_macrodatabase <- function() {

  # Primero intentar cargar versión con TiVA completado
  completed_path <- file.path(CONFIG$DIR_DATA_PROCESSED, "MACRODATABASE_TiVA_completed.csv")

  if (file.exists(completed_path)) {
    cat("📂 CARGANDO MACRODATABASE con TiVA COMPLETADO...\n")
    file_path <- completed_path
  } else {
    cat("📂 CARGANDO MACRODATABASE_V4_con_EWN.csv...\n")
    file_path <- file.path(CONFIG$DIR_DATA_RAW, CONFIG$FILE_MACRODATABASE)

    if (!file.exists(file_path)) {
      stop(sprintf("❌ Error: Archivo no encontrado: %s", file_path))
    }
  }

  # Cargar datos
  data <- read.csv(file_path, stringsAsFactors = FALSE, na.strings = c("", "NA", "N/A", "#N/A"))

  cat(sprintf("   ✅ Cargado: %d filas × %d columnas\n", nrow(data), ncol(data)))
  cat(sprintf("   📅 Años: %d - %d\n", min(data$year, na.rm = TRUE), max(data$year, na.rm = TRUE)))

  # Mostrar primeras variables
  cat("   📋 Variables principales:\n")
  main_vars <- c("pais", "year", "Y", "C", "I", "G", "X", "M", "GFK",
                "Share_Prim", "Share_High", "ULC", "PROD", "WS")
  available_vars <- intersect(main_vars, names(data))
  for (var in head(available_vars, 10)) {
    cat(sprintf("      • %s\n", var))
  }

  return(data)
}

#' Cargar mapeo de códigos de países
load_country_mapping <- function() {
  cat("\n🌍 CARGANDO MAPEO DE PAÍSES (42 países compatibles)...\n")

  file_path <- file.path(CONFIG$DIR_DATA_RAW, CONFIG$FILE_COUNTRY_MAPPING)

  if (!file.exists(file_path)) {
    stop(sprintf("❌ Error: Archivo no encontrado: %s", file_path))
  }

  mapping <- read.csv(file_path, stringsAsFactors = FALSE)

  cat(sprintf("   ✅ Mapeo cargado: %d países\n", nrow(mapping)))

  # Mostrar algunos países
  cat("   📝 Ejemplos de países:\n")
  for (i in 1:min(5, nrow(mapping))) {
    cat(sprintf("      • %s (%s)\n", mapping$country_name[i], mapping$iso3[i]))
  }

  return(mapping)
}

# ===================================================================
# FUNCIONES DE LIMPIEZA DE DATOS
# ===================================================================

#' Convertir variables string a numeric de forma robusta
convert_to_numeric_robust <- function(data, columns) {
  cat("\n🔧 CONVIRTIENDO VARIABLES A NUMERIC...\n")

  converted_count <- 0

  for (col in columns) {
    if (col %in% names(data)) {
      original_class <- class(data[[col]])[1]

      if (!is.numeric(data[[col]])) {
        # Limpiar y convertir
        data[[col]] <- gsub(",", ".", gsub("\\s", "", as.character(data[[col]])))
        data[[col]] <- suppressWarnings(as.numeric(data[[col]]))

        converted_count <- converted_count + 1
        cat(sprintf("   ✅ %s: %s → numeric\n", col, original_class))
      }
    } else {
      cat(sprintf("   ⚠️  %s: No encontrada en el dataset\n", col))
    }
  }

  cat(sprintf("\n   📊 Total convertidas: %d/%d variables\n", converted_count, length(columns)))

  return(data)
}

#' Identificar y reportar valores faltantes
analyze_missing_data <- function(data) {
  cat("\n🔍 ANÁLISIS DE VALORES FALTANTES...\n")

  missing_summary <- data.frame(
    variable = names(data),
    n_total = nrow(data),
    n_missing = sapply(data, function(x) sum(is.na(x))),
    pct_missing = sapply(data, function(x) round(100 * sum(is.na(x)) / length(x), 2))
  )

  missing_summary <- missing_summary %>%
    filter(n_missing > 0) %>%
    arrange(desc(pct_missing))

  if (nrow(missing_summary) > 0) {
    cat("   ⚠️  Variables con valores faltantes:\n")
    for (i in 1:min(10, nrow(missing_summary))) {
      cat(sprintf("      • %s: %d/%d (%.1f%%)\n",
                  missing_summary$variable[i],
                  missing_summary$n_missing[i],
                  missing_summary$n_total[i],
                  missing_summary$pct_missing[i]))
    }

    if (nrow(missing_summary) > 10) {
      cat(sprintf("      ... y %d variables más\n", nrow(missing_summary) - 10))
    }
  } else {
    cat("   ✅ No hay valores faltantes\n")
  }

  return(missing_summary)
}

#' Detectar y reportar outliers
detect_outliers <- function(data, columns) {
  cat("\n🔍 DETECTANDO OUTLIERS (Método IQR)...\n")

  outlier_report <- list()

  for (col in columns) {
    if (col %in% names(data) && is.numeric(data[[col]])) {
      x <- data[[col]][!is.na(data[[col]])]

      if (length(x) > 0) {
        Q1 <- quantile(x, 0.25)
        Q3 <- quantile(x, 0.75)
        IQR <- Q3 - Q1

        lower_bound <- Q1 - 3 * IQR
        upper_bound <- Q3 + 3 * IQR

        outliers <- data[[col]] < lower_bound | data[[col]] > upper_bound
        n_outliers <- sum(outliers, na.rm = TRUE)

        if (n_outliers > 0) {
          outlier_report[[col]] <- list(
            n_outliers = n_outliers,
            pct_outliers = round(100 * n_outliers / length(x), 2),
            lower_bound = lower_bound,
            upper_bound = upper_bound
          )

          cat(sprintf("   ⚠️  %s: %d outliers (%.1f%%)\n",
                      col, n_outliers, outlier_report[[col]]$pct_outliers))
        }
      }
    }
  }

  if (length(outlier_report) == 0) {
    cat("   ✅ No se detectaron outliers extremos\n")
  }

  return(outlier_report)
}

# ===================================================================
# INTERPOLACIÓN INTELIGENTE
# ===================================================================

#' Interpolación para variables con gaps temporales
interpolate_time_series <- function(data, variables, max_gap = 3) {
  cat("\n🔧 INTERPOLACIÓN DE SERIES TEMPORALES...\n")
  cat(sprintf("   Estrategia: Interpolación lineal para gaps ≤ %d años\n", max_gap))

  data_interpolated <- data

  for (var in variables) {
    if (var %in% names(data) && is.numeric(data[[var]])) {

      data_interpolated <- data_interpolated %>%
        group_by(pais) %>%
        arrange(year) %>%
        mutate(
          !!var := zoo::na.approx(.data[[var]], na.rm = FALSE, maxgap = max_gap)
        ) %>%
        ungroup()

      # Contar valores interpolados
      n_original_na <- sum(is.na(data[[var]]))
      n_interpolated_na <- sum(is.na(data_interpolated[[var]]))
      n_filled <- n_original_na - n_interpolated_na

      if (n_filled > 0) {
        cat(sprintf("   ✅ %s: %d valores interpolados\n", var, n_filled))
      }
    }
  }

  return(data_interpolated)
}

# ===================================================================
# GENERACIÓN DE METADATOS
# ===================================================================

#' Generar metadatos del dataset
generate_metadata <- function(data, dataset_name = "MACRODATABASE") {
  cat("\n📋 GENERANDO METADATOS...\n")

  metadata <- data.frame(
    variable = names(data),
    type = sapply(data, function(x) class(x)[1]),
    n_valid = sapply(data, function(x) sum(!is.na(x))),
    n_missing = sapply(data, function(x) sum(is.na(x))),
    pct_missing = sapply(data, function(x) round(100 * sum(is.na(x)) / length(x), 2)),
    mean = sapply(data, function(x) ifelse(is.numeric(x), round(mean(x, na.rm = TRUE), 4), NA)),
    median = sapply(data, function(x) ifelse(is.numeric(x), round(median(x, na.rm = TRUE), 4), NA)),
    sd = sapply(data, function(x) ifelse(is.numeric(x), round(sd(x, na.rm = TRUE), 4), NA)),
    min = sapply(data, function(x) ifelse(is.numeric(x), round(min(x, na.rm = TRUE), 4), NA)),
    max = sapply(data, function(x) ifelse(is.numeric(x), round(max(x, na.rm = TRUE), 4), NA)),
    stringsAsFactors = FALSE
  )

  # Guardar metadatos
  metadata_file <- file.path(CONFIG$DIR_DATA_METADATA,
                            sprintf("%s_metadata.csv", dataset_name))

  write.csv(metadata, metadata_file, row.names = FALSE)

  cat(sprintf("   ✅ Metadatos guardados: %s\n", basename(metadata_file)))

  return(metadata)
}

# ===================================================================
# CONTROL DE CALIDAD
# ===================================================================

#' Realizar control de calidad completo
quality_control <- function(data) {
  cat("\n✅ CONTROL DE CALIDAD...\n")

  qc_report <- list()

  # 1. Verificar estructura básica
  cat("\n   1️⃣  Estructura básica:\n")
  qc_report$n_rows <- nrow(data)
  qc_report$n_cols <- ncol(data)
  qc_report$n_countries <- length(unique(data$pais))
  qc_report$year_range <- range(data$year, na.rm = TRUE)

  cat(sprintf("      • Observaciones: %d\n", qc_report$n_rows))
  cat(sprintf("      • Variables: %d\n", qc_report$n_cols))
  cat(sprintf("      • Países: %d\n", qc_report$n_countries))
  cat(sprintf("      • Años: %d - %d\n", qc_report$year_range[1], qc_report$year_range[2]))

  # 2. Verificar variables clave
  cat("\n   2️⃣  Variables clave:\n")
  key_vars <- c("pais", "year", "Y", "X", "M", "GFK")
  qc_report$key_vars_present <- key_vars %in% names(data)
  names(qc_report$key_vars_present) <- key_vars

  for (var in key_vars) {
    status <- if (var %in% names(data)) "✅" else "❌"
    cat(sprintf("      %s %s\n", status, var))
  }

  # 3. Verificar valores numéricos
  cat("\n   3️⃣  Validación de valores:\n")
  numeric_vars <- names(data)[sapply(data, is.numeric)]
  qc_report$n_numeric_vars <- length(numeric_vars)

  # Verificar valores negativos donde no deberían existir
  positive_only_vars <- c("Y", "C", "I", "G", "X", "M", "GFK", "FDI_liabilities")
  negative_issues <- list()

  for (var in positive_only_vars) {
    if (var %in% names(data) && is.numeric(data[[var]])) {
      n_negative <- sum(data[[var]] < 0, na.rm = TRUE)
      if (n_negative > 0) {
        negative_issues[[var]] <- n_negative
        cat(sprintf("      ⚠️  %s: %d valores negativos\n", var, n_negative))
      }
    }
  }

  if (length(negative_issues) == 0) {
    cat("      ✅ No se detectaron valores negativos anómalos\n")
  }

  qc_report$negative_issues <- negative_issues

  # 4. Verificar duplicados
  cat("\n   4️⃣  Verificar duplicados:\n")
  if ("pais" %in% names(data) && "year" %in% names(data)) {
    duplicates <- data %>%
      group_by(pais, year) %>%
      filter(n() > 1) %>%
      ungroup()

    qc_report$n_duplicates <- nrow(duplicates)

    if (nrow(duplicates) > 0) {
      cat(sprintf("      ⚠️  %d observaciones duplicadas\n", nrow(duplicates)))
    } else {
      cat("      ✅ No hay duplicados\n")
    }
  }

  # Guardar reporte de QC
  qc_file <- file.path(CONFIG$DIR_OUTPUTS_VALIDATION,
                      sprintf("QC_report_%s.rds", format(Sys.time(), "%Y%m%d_%H%M%S")))

  saveRDS(qc_report, qc_file)
  cat(sprintf("\n   💾 Reporte de QC guardado: %s\n", basename(qc_file)))

  return(qc_report)
}

# ===================================================================
# FUNCIÓN PRINCIPAL DEL AGENTE
# ===================================================================

#' Ejecutar Agent Data Manager completo
run_data_manager <- function() {
  cat("\n")
  cat("═══════════════════════════════════════════════════════════════\n")
  cat("        EJECUTANDO AGENT DATA MANAGER - PIPELINE COMPLETO      \n")
  cat("═══════════════════════════════════════════════════════════════\n")

  # PASO 1: Cargar datos
  data_raw <- load_macrodatabase()

  # PASO 2: Cargar mapeo de países
  country_mapping <- load_country_mapping()

  # PASO 3: Convertir variables a numeric
  numeric_vars <- c("Y", "C", "I", "G", "X", "M", "GFK",
                   "Share_Prim", "Share_High", "VAX_IN", "DFD_FVA", "FFD_DVA",
                   "FDI_liabilities", "Portfolio_equity_liabilities", "Debt_liabilities_total",
                   "Exchange_Rate", "ULC", "PROD", "WS",
                   "degree_in", "degree_out", "betweenness_norm")

  data_clean <- convert_to_numeric_robust(data_raw, numeric_vars)

  # PASO 4: Análisis de valores faltantes
  missing_report <- analyze_missing_data(data_clean)

  # PASO 5: Interpolación de series temporales
  vars_to_interpolate <- c("VAX_IN", "DFD_FVA", "FFD_DVA",
                          "FDI_liabilities", "Portfolio_equity_liabilities")

  data_interpolated <- interpolate_time_series(data_clean, vars_to_interpolate, max_gap = 3)

  # PASO 6: Detección de outliers
  outlier_vars <- c("Y", "X", "M", "GFK", "ULC", "PROD")
  outlier_report <- detect_outliers(data_interpolated, outlier_vars)

  # PASO 7: Control de calidad
  qc_report <- quality_control(data_interpolated)

  # PASO 8: Generar metadatos
  metadata <- generate_metadata(data_interpolated, "MACRODATABASE_V4_cleaned")

  # PASO 9: Guardar datos procesados
  output_file <- file.path(CONFIG$DIR_DATA_PROCESSED, "MACRODATABASE_V4_cleaned.csv")
  write.csv(data_interpolated, output_file, row.names = FALSE)

  cat("\n")
  cat("═══════════════════════════════════════════════════════════════\n")
  cat("             AGENT DATA MANAGER - COMPLETADO                   \n")
  cat("═══════════════════════════════════════════════════════════════\n")
  cat(sprintf("\n📊 Datos procesados: %d observaciones × %d variables\n",
              nrow(data_interpolated), ncol(data_interpolated)))
  cat(sprintf("💾 Archivo guardado: %s\n", basename(output_file)))
  cat(sprintf("📋 Metadatos: %d variables documentadas\n", nrow(metadata)))
  cat("\n✅ Pipeline de datos completado exitosamente\n\n")

  # Retornar datos y reportes
  return(list(
    data = data_interpolated,
    country_mapping = country_mapping,
    missing_report = missing_report,
    outlier_report = outlier_report,
    qc_report = qc_report,
    metadata = metadata
  ))
}

# ===================================================================
# EJECUTAR EL AGENTE
# ===================================================================

# Ejecutar solo si se llama directamente (no si se hace source)
if (!interactive()) {
  result <- run_data_manager()

  # Hacer disponibles los datos en el entorno global
  MACRODATABASE_CLEAN <<- result$data
  COUNTRY_MAPPING <<- result$country_mapping

  cat("✅ Datos disponibles en:\n")
  cat("   • MACRODATABASE_CLEAN\n")
  cat("   • COUNTRY_MAPPING\n")
}
