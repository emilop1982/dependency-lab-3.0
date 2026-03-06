# ===================================================================
# AGENT CAPITAL IMPORTS - SDI LÓPEZ (2025)
# ===================================================================
# Responsabilidad: Cálculo preciso Capital Import Dependency
# Funcionalidades:
#   - Procesamiento archivos BACI por año (1996-2023)
#   - Extracción códigos HS92 6-dígitos bienes de capital (84-90)
#   - Mapeo correcto países importadores (j column)
#   - Consolidación por país-año
#   - Cálculo Capital_Imports / GFK por país
#   - Validación contra países clave (USA, China, etc.)
#   - Integración con dimensión comercial

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║          AGENT CAPITAL IMPORTS - SDI LÓPEZ (2025)             ║\n")
cat("║        Cálculo de Dependencia de Importaciones de Capital     ║\n")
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
  library(data.table)  # Para procesamiento rápido de archivos grandes
})

cat("✅ Paquetes cargados\n\n")

# ===================================================================
# OBTENER CÓDIGOS HS92 DE BIENES DE CAPITAL (6 DÍGITOS)
# ===================================================================

#' Obtener lista completa de códigos HS92 para bienes de capital
#' Capítulos 84-90: Maquinaria, equipo eléctrico, vehículos, instrumentos de precisión
#'
#' Según BACI HS92 classification:
#' - Chapter 84: Nuclear reactors, boilers, machinery and mechanical appliances
#' - Chapter 85: Electrical machinery and equipment
#' - Chapter 86: Railway locomotives, rolling stock, track fixtures
#' - Chapter 87: Vehicles other than railway
#' - Chapter 88: Aircraft, spacecraft
#' - Chapter 89: Ships, boats and floating structures
#' - Chapter 90: Optical, photographic, measuring, medical instruments
get_capital_goods_codes <- function() {
  cat("📋 GENERANDO CÓDIGOS HS92 DE BIENES DE CAPITAL (6 DÍGITOS)...\n")
  cat("   ℹ️  Capítulos HS92: 84-90 (Maquinaria, equipos, vehículos, instrumentos)\n\n")

  # Cargar códigos de productos si está disponible
  product_codes_file <- file.path(CONFIG$DIR_DATA_RAW, "product_codes_HS92_V202501.csv")

  if (file.exists(product_codes_file)) {
    cat("   📂 Cargando product_codes_HS92_V202501.csv...\n")

    # BACI product codes file tiene columna "code", no "k"
    product_codes <- fread(product_codes_file, stringsAsFactors = FALSE)

    # Ver nombres de columnas
    col_names <- names(product_codes)
    cat(sprintf("      Columnas detectadas: %s\n", paste(col_names, collapse = ", ")))

    # Identificar columna de código
    code_col <- if ("code" %in% col_names) {
      "code"
    } else if ("k" %in% col_names) {
      "k"
    } else if ("hs6" %in% col_names) {
      "hs6"
    } else {
      col_names[1]  # Usar primera columna por defecto
    }

    cat(sprintf("      Usando columna '%s' para códigos\n", code_col))

    # Filtrar capítulos 84-90 (códigos de 6 dígitos)
    capital_codes <- product_codes %>%
      filter(nchar(as.character(.data[[code_col]])) == 6,
             substr(as.character(.data[[code_col]]), 1, 2) %in%
               c("84", "85", "86", "87", "88", "89", "90"))

    capital_codes_vector <- unique(as.integer(capital_codes[[code_col]]))

    cat(sprintf("   ✅ Códigos HS92 cargados desde archivo: %d códigos\n",
                length(capital_codes_vector)))

  } else {
    cat("   ⚠️  Archivo product_codes no encontrado, generando códigos manualmente...\n")

    # Generar todos los códigos de 6 dígitos para capítulos 84-90
    # Cada capítulo tiene códigos desde XX0000 hasta XX9999
    chapters <- c(84, 85, 86, 87, 88, 89, 90)
    capital_codes_vector <- c()

    for (chapter in chapters) {
      # Generar códigos de 6 dígitos: ej. 840000-849999
      codes_chapter <- seq(chapter * 10000, (chapter + 1) * 10000 - 1)
      capital_codes_vector <- c(capital_codes_vector, codes_chapter)
    }

    cat(sprintf("   ✅ Códigos HS92 generados: %d códigos potenciales\n",
                length(capital_codes_vector)))
  }

  # Mostrar información por capítulo
  cat("\n   📊 RESUMEN POR CAPÍTULO:\n")
  for (ch in c(84, 85, 86, 87, 88, 89, 90)) {
    n_codes <- sum(capital_codes_vector >= ch * 10000 & capital_codes_vector < (ch + 1) * 10000)
    ch_name <- switch(as.character(ch),
                     "84" = "Maquinaria y aparatos mecánicos",
                     "85" = "Máquinas y aparatos eléctricos",
                     "86" = "Locomotoras y material ferroviario",
                     "87" = "Vehículos automóviles y tractores",
                     "88" = "Aeronaves y naves espaciales",
                     "89" = "Barcos y estructuras flotantes",
                     "90" = "Instrumentos de óptica, medición y precisión")
    cat(sprintf("      • Ch %d: %4d códigos - %s\n", ch, n_codes, ch_name))
  }

  return(capital_codes_vector)
}

# ===================================================================
# CARGAR MAPEO DE PAÍSES (CÓDIGOS BACI)
# ===================================================================

#' Cargar y preparar mapeo de códigos de países
#' IMPORTANTE: BACI usa códigos de 3 dígitos para países
#' Estos códigos son estándar de UN COMTRADE
load_country_codes_baci <- function() {
  cat("\n🌍 CARGANDO MAPEO DE PAÍSES BACI...\n")
  cat("   ℹ️  BACI usa códigos de 3 dígitos (ej: USA=842, CHN=156, ARG=32)\n\n")

  mapping_file <- file.path(CONFIG$DIR_DATA_RAW, CONFIG$FILE_COUNTRY_MAPPING)

  if (!file.exists(mapping_file)) {
    stop(sprintf("❌ Error: Archivo no encontrado: %s", mapping_file))
  }

  mapping <- read.csv(mapping_file, stringsAsFactors = FALSE)

  cat(sprintf("   📂 Archivo cargado: %d filas\n", nrow(mapping)))
  cat(sprintf("   📋 Columnas: %s\n", paste(names(mapping), collapse = ", ")))

  # Verificar columnas necesarias
  required_cols <- c("iso3", "country_name")

  # Intentar identificar columna de código BACI (código de 3 dígitos)
  baci_col <- NULL
  possible_names <- c("country_code", "code_baci", "baci_code", "code_3digit", "code")

  for (col_name in possible_names) {
    if (col_name %in% names(mapping)) {
      baci_col <- col_name
      break
    }
  }

  if (is.null(baci_col)) {
    cat("   ⚠️  Columna de código BACI no identificada automáticamente\n")

    # Buscar columna numérica que parezca código de país
    numeric_cols <- names(mapping)[sapply(mapping, is.numeric)]

    if (length(numeric_cols) > 0) {
      # Preferir columna con valores típicos de códigos de país (10-900)
      for (col in numeric_cols) {
        vals <- mapping[[col]][!is.na(mapping[[col]])]
        if (length(vals) > 0 && min(vals) >= 4 && max(vals) <= 900) {
          baci_col <- col
          cat(sprintf("   ℹ️  Usando columna '%s' como código BACI (rango: %d-%d)\n",
                      baci_col, min(vals), max(vals)))
          break
        }
      }
    }

    if (is.null(baci_col)) {
      stop("❌ Error: No se pudo identificar columna de códigos BACI")
    }
  } else {
    cat(sprintf("   ✅ Columna de código BACI identificada: '%s'\n", baci_col))
  }

  # Renombrar para estandarizar
  mapping$baci_code <- as.integer(mapping[[baci_col]])

  # Verificar que los códigos son válidos
  n_valid <- sum(!is.na(mapping$baci_code))
  cat(sprintf("   ✅ Códigos BACI válidos: %d/%d\n", n_valid, nrow(mapping)))

  # Filtrar solo países con código BACI válido
  mapping <- mapping %>%
    filter(!is.na(baci_code)) %>%
    arrange(baci_code)

  # Mostrar ejemplos de países clave
  cat("\n   📝 CÓDIGOS DE PAÍSES CLAVE:\n")
  key_countries <- c("United States", "China", "Germany", "Brazil", "Argentina",
                    "Mexico", "Canada", "France", "United Kingdom", "Japan")

  for (country in key_countries) {
    row <- mapping %>% filter(country_name == country)
    if (nrow(row) > 0) {
      cat(sprintf("      • %-20s %s → BACI Code: %3d\n",
                  row$country_name[1],
                  row$iso3[1],
                  row$baci_code[1]))
    }
  }

  cat(sprintf("\n   ✅ Mapeo final: %d países con códigos BACI\n", nrow(mapping)))

  return(mapping)
}

# ===================================================================
# PROCESAR ARCHIVO BACI INDIVIDUAL
# ===================================================================

#' Procesar un archivo BACI para extraer importaciones de capital
#'
#' ESTRUCTURA BACI:
#' - t: año (year)
#' - i: código país exportador (3 dígitos)
#' - j: código país IMPORTADOR (3 dígitos) ← USAMOS ESTA COLUMNA
#' - k: código producto HS92 (6 dígitos)
#' - v: valor en MILES de USD
#' - q: cantidad en toneladas
process_baci_year <- function(year, capital_codes, country_mapping) {

  baci_file <- file.path(CONFIG$DIR_DATA_RAW,
                        sprintf("BACI_HS92_Y%d_V202501.csv", year))

  if (!file.exists(baci_file)) {
    cat(sprintf("   ⚠️  Archivo no encontrado: BACI_HS92_Y%d\n", year))
    return(NULL)
  }

  cat(sprintf("   📂 Procesando año %d...\n", year))

  # Cargar archivo BACI usando data.table para velocidad
  # IMPORTANTE: Usamos solo las columnas necesarias para eficiencia
  baci_data <- fread(baci_file,
                    select = c("t", "j", "k", "v"),  # Solo año, importador, producto, valor
                    stringsAsFactors = FALSE)

  cat(sprintf("      • Total flujos comerciales: %s\n",
              format(nrow(baci_data), big.mark = ",")))

  # Verificar estructura
  expected_cols <- c("t", "j", "k", "v")
  missing_cols <- setdiff(expected_cols, names(baci_data))

  if (length(missing_cols) > 0) {
    cat(sprintf("      ⚠️  Columnas faltantes: %s\n", paste(missing_cols, collapse = ", ")))
    return(NULL)
  }

  # PASO 1: Filtrar bienes de capital (capítulos HS92: 84-90)
  cat(sprintf("      • Filtrando códigos HS92 de capital (%d códigos)...\n",
              length(capital_codes)))

  baci_capital <- baci_data %>%
    filter(k %in% capital_codes)

  cat(sprintf("      • Flujos de bienes de capital: %s (%.1f%% del total)\n",
              format(nrow(baci_capital), big.mark = ","),
              100 * nrow(baci_capital) / nrow(baci_data)))

  rm(baci_data)  # Liberar memoria
  gc(verbose = FALSE)

  # PASO 2: Filtrar países objetivo (los 42 países de nuestro análisis)
  cat(sprintf("      • Filtrando %d países objetivo...\n", nrow(country_mapping)))

  capital_imports <- baci_capital %>%
    filter(j %in% country_mapping$baci_code) %>%  # j = IMPORTADOR
    group_by(j, t) %>%
    summarise(
      capital_imports_usd = sum(v, na.rm = TRUE) * 1000,  # Convertir miles a USD
      n_transactions = n(),
      n_products = n_distinct(k),
      .groups = 'drop'
    )

  cat(sprintf("      • Importaciones agregadas: %d país-año\n", nrow(capital_imports)))
  cat(sprintf("      • Países con datos: %d\n",
              length(unique(capital_imports$j))))

  # PASO 3: Mapear códigos BACI a nombres de países
  capital_imports <- capital_imports %>%
    left_join(
      country_mapping %>% select(baci_code, iso3, country_name, pais),
      by = c("j" = "baci_code")
    ) %>%
    rename(year = t, country_code_baci = j) %>%
    select(country_name, pais, iso3, year,
           capital_imports_usd, n_transactions, n_products,
           country_code_baci)

  # Verificar países clave
  key_check <- capital_imports %>%
    filter(country_name %in% c("United States", "China", "Germany", "Brazil", "Argentina")) %>%
    arrange(desc(capital_imports_usd))

  if (nrow(key_check) > 0) {
    cat("      • Países clave identificados:\n")
    for (i in 1:min(5, nrow(key_check))) {
      cat(sprintf("         %s: $%s millones (%d transacciones)\n",
                  key_check$country_name[i],
                  format(round(key_check$capital_imports_usd[i] / 1e6, 1), big.mark = ","),
                  key_check$n_transactions[i]))
    }
  }

  return(capital_imports)
}

# ===================================================================
# PROCESAR TODOS LOS AÑOS BACI
# ===================================================================

#' Procesar todos los archivos BACI disponibles
process_all_baci_years <- function(start_year = 1996, end_year = 2023) {
  cat("\n📦 PROCESANDO ARCHIVOS BACI (1996-2023)...\n")
  cat("═══════════════════════════════════════════════════════════════\n\n")

  # Obtener códigos de bienes de capital
  capital_codes <- get_capital_goods_codes()

  # Cargar mapeo de países
  country_mapping <- load_country_codes_baci()

  cat("\n🔄 PROCESANDO ARCHIVOS POR AÑO...\n")

  all_capital_imports <- list()
  years_processed <- c()

  for (year in start_year:end_year) {
    result <- process_baci_year(year, capital_codes, country_mapping)

    if (!is.null(result)) {
      all_capital_imports[[as.character(year)]] <- result
      years_processed <- c(years_processed, year)
    }
  }

  cat("\n")
  cat("═══════════════════════════════════════════════════════════════\n")
  cat(sprintf("✅ Procesados %d años exitosamente\n", length(years_processed)))
  cat("═══════════════════════════════════════════════════════════════\n\n")

  # Consolidar todos los años
  cat("🔗 CONSOLIDANDO DATOS...\n")
  capital_imports_complete <- bind_rows(all_capital_imports)

  cat(sprintf("   ✅ Total observaciones: %s\n",
              format(nrow(capital_imports_complete), big.mark = ",")))
  cat(sprintf("   📅 Años: %d - %d\n",
              min(capital_imports_complete$year, na.rm = TRUE),
              max(capital_imports_complete$year, na.rm = TRUE)))
  cat(sprintf("   🌍 Países únicos: %d\n",
              length(unique(capital_imports_complete$country_name))))

  return(capital_imports_complete)
}

# ===================================================================
# CALCULAR CAPITAL IMPORT DEPENDENCY
# ===================================================================

#' Calcular ratio Capital_Imports / GFK
calculate_capital_import_dependency <- function(capital_imports, macrodatabase) {
  cat("\n📊 CALCULANDO CAPITAL IMPORT DEPENDENCY...\n")

  # Verificar que MACRODATABASE tenga GFK
  if (!"GFK" %in% names(macrodatabase)) {
    stop("❌ Error: Variable GFK no encontrada en MACRODATABASE")
  }

  # Preparar MACRODATABASE
  macro_gfk <- macrodatabase %>%
    select(pais_macro = pais, year, GFK, codigo_baci) %>%
    filter(!is.na(GFK), GFK > 0)

  cat(sprintf("   📂 MACRODATABASE: %d observaciones con GFK válido\n", nrow(macro_gfk)))

  # Merge capital imports con GFK usando codigo_baci (más confiable que nombres)
  capital_dependency <- capital_imports %>%
    left_join(
      macro_gfk,
      by = c("country_code_baci" = "codigo_baci", "year" = "year")
    ) %>%
    mutate(
      capital_import_dependency = capital_imports_usd / GFK,  # Ambos en USD
      has_gfk = !is.na(GFK)
    ) %>%
    select(-pais_macro)  # Remover columna duplicada del join, mantener pais original

  # Resumen
  cat("\n   📊 RESUMEN DEL CÁLCULO:\n")
  cat(sprintf("      • Observaciones totales: %d\n", nrow(capital_dependency)))
  cat(sprintf("      • Con GFK válido: %d\n", sum(capital_dependency$has_gfk)))
  cat(sprintf("      • Sin GFK: %d\n", sum(!capital_dependency$has_gfk)))

  # Estadísticas descriptivas
  valid_dep <- capital_dependency$capital_import_dependency[
    !is.na(capital_dependency$capital_import_dependency)
  ]

  if (length(valid_dep) > 0) {
    cat("\n   📈 ESTADÍSTICAS DESCRIPTIVAS:\n")
    cat(sprintf("      • Media: %.4f\n", mean(valid_dep)))
    cat(sprintf("      • Mediana: %.4f\n", median(valid_dep)))
    cat(sprintf("      • Min: %.4f\n", min(valid_dep)))
    cat(sprintf("      • Max: %.4f\n", max(valid_dep)))
    cat(sprintf("      • P5: %.4f\n", quantile(valid_dep, 0.05)))
    cat(sprintf("      • P95: %.4f\n", quantile(valid_dep, 0.95)))
  }

  return(capital_dependency)
}

# ===================================================================
# VALIDACIÓN DE RESULTADOS
# ===================================================================

#' Validar resultados contra expectativas teóricas
validate_capital_imports <- function(capital_dependency) {
  cat("\n✅ VALIDACIÓN DE RESULTADOS...\n")

  # Países clave para validación
  key_countries <- c("United States", "China", "Germany", "Brazil", "Argentina")

  cat("\n   📊 VALORES PARA PAÍSES CLAVE (promedio temporal):\n")

  for (country in key_countries) {
    country_data <- capital_dependency %>%
      filter(pais == country, !is.na(capital_import_dependency))

    if (nrow(country_data) > 0) {
      avg_dep <- mean(country_data$capital_import_dependency, na.rm = TRUE)
      min_dep <- min(country_data$capital_import_dependency, na.rm = TRUE)
      max_dep <- max(country_data$capital_import_dependency, na.rm = TRUE)

      cat(sprintf("      • %s:\n", country))
      cat(sprintf("         - Promedio: %.4f\n", avg_dep))
      cat(sprintf("         - Rango: [%.4f - %.4f]\n", min_dep, max_dep))
      cat(sprintf("         - Años con datos: %d\n", nrow(country_data)))

      # Expectativas teóricas
      if (country == "United States") {
        if (avg_dep < 0.3) {
          cat("         ✅ Expectativa cumplida: Dependencia baja (país central)\n")
        } else {
          cat("         ⚠️  Dependencia mayor a lo esperado\n")
        }
      } else if (country %in% c("Brazil", "Argentina")) {
        if (avg_dep > 0.4) {
          cat("         ✅ Expectativa cumplida: Dependencia alta (periferia)\n")
        } else {
          cat("         ⚠️  Dependencia menor a lo esperado\n")
        }
      }
    } else {
      cat(sprintf("      • %s: ❌ Sin datos válidos\n", country))
    }
  }

  # Verificar distribución
  cat("\n   📊 DISTRIBUCIÓN GENERAL:\n")

  valid_deps <- capital_dependency %>%
    filter(!is.na(capital_import_dependency))

  if (nrow(valid_deps) > 0) {
    # Percentiles
    percentiles <- quantile(valid_deps$capital_import_dependency,
                           probs = c(0.1, 0.25, 0.5, 0.75, 0.9))

    cat("      Percentiles:\n")
    cat(sprintf("         10%%: %.4f\n", percentiles[1]))
    cat(sprintf("         25%%: %.4f\n", percentiles[2]))
    cat(sprintf("         50%%: %.4f (mediana)\n", percentiles[3]))
    cat(sprintf("         75%%: %.4f\n", percentiles[4]))
    cat(sprintf("         90%%: %.4f\n", percentiles[5]))

    # Categorías
    cat("\n      Categorías de dependencia:\n")
    n_low <- sum(valid_deps$capital_import_dependency < 0.3)
    n_med <- sum(valid_deps$capital_import_dependency >= 0.3 &
                valid_deps$capital_import_dependency < 0.6)
    n_high <- sum(valid_deps$capital_import_dependency >= 0.6)

    cat(sprintf("         • Baja (< 0.3): %d (%.1f%%)\n",
                n_low, 100 * n_low / nrow(valid_deps)))
    cat(sprintf("         • Media (0.3-0.6): %d (%.1f%%)\n",
                n_med, 100 * n_med / nrow(valid_deps)))
    cat(sprintf("         • Alta (> 0.6): %d (%.1f%%)\n",
                n_high, 100 * n_high / nrow(valid_deps)))
  }

  return(invisible(NULL))
}

# ===================================================================
# FUNCIÓN PRINCIPAL DEL AGENTE
# ===================================================================

#' Ejecutar Agent Capital Imports completo
run_capital_imports_agent <- function() {
  cat("\n")
  cat("═══════════════════════════════════════════════════════════════\n")
  cat("      EJECUTANDO AGENT CAPITAL IMPORTS - PIPELINE COMPLETO     \n")
  cat("═══════════════════════════════════════════════════════════════\n\n")

  # PASO 1: Procesar todos los archivos BACI
  capital_imports <- process_all_baci_years(start_year = 1996, end_year = 2023)

  # Guardar importaciones brutas
  output_file_raw <- file.path(CONFIG$DIR_DATA_PROCESSED,
                               "capital_imports_raw.csv")
  write.csv(capital_imports, output_file_raw, row.names = FALSE)
  cat(sprintf("\n💾 Importaciones brutas guardadas: %s\n", basename(output_file_raw)))

  # PASO 2: Cargar MACRODATABASE para obtener GFK
  # Primero intentar archivo TiVA completado, luego cleaned, luego original
  macro_file <- file.path(CONFIG$DIR_DATA_PROCESSED, "MACRODATABASE_TiVA_completed.csv")

  if (!file.exists(macro_file)) {
    cat("\n⚠️  MACRODATABASE_TiVA_completed.csv no encontrado\n")
    cat("   Intentando cargar MACRODATABASE_V4_cleaned.csv...\n")
    macro_file <- file.path(CONFIG$DIR_DATA_PROCESSED, "MACRODATABASE_V4_cleaned.csv")

    if (!file.exists(macro_file)) {
      cat("\n⚠️  MACRODATABASE_V4_cleaned.csv no encontrado\n")
      cat("   Intentando cargar archivo original...\n")
      macro_file <- file.path(CONFIG$DIR_DATA_RAW, CONFIG$FILE_MACRODATABASE)
    }
  }

  macrodatabase <- read.csv(macro_file, stringsAsFactors = FALSE)
  cat(sprintf("\n📂 MACRODATABASE cargado: %d observaciones\n", nrow(macrodatabase)))

  # PASO 3: Calcular Capital Import Dependency
  capital_dependency <- calculate_capital_import_dependency(capital_imports, macrodatabase)

  # PASO 4: Validar resultados
  validate_capital_imports(capital_dependency)

  # PASO 5: Guardar resultados finales
  output_file_final <- file.path(CONFIG$DIR_DATA_PROCESSED,
                                 "capital_import_dependency.csv")
  write.csv(capital_dependency, output_file_final, row.names = FALSE)

  cat("\n")
  cat("═══════════════════════════════════════════════════════════════\n")
  cat("          AGENT CAPITAL IMPORTS - COMPLETADO                   \n")
  cat("═══════════════════════════════════════════════════════════════\n")
  cat(sprintf("\n📊 Observaciones finales: %d\n", nrow(capital_dependency)))
  cat(sprintf("💾 Archivo guardado: %s\n", basename(output_file_final)))
  cat("\n✅ Pipeline de capital imports completado exitosamente\n\n")

  return(capital_dependency)
}

# ===================================================================
# EJECUTAR EL AGENTE
# ===================================================================

# Ejecutar solo si se llama directamente
if (!interactive()) {
  CAPITAL_IMPORTS <<- run_capital_imports_agent()

  cat("✅ Datos disponibles en:\n")
  cat("   • CAPITAL_IMPORTS\n")
}
