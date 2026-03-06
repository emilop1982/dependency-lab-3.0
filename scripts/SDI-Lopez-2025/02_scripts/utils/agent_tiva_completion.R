# ===================================================================
# AGENT TIVA COMPLETION - SDI LÓPEZ (2025)
# ===================================================================
# Responsabilidad: Completamiento de variables OECD-TiVA 2019-2023
# Método: Regresión con variables macro observables (NIVEL 2)
#
# Variables objetivo:
#   - VAX_IN: Valor agregado doméstico en exportaciones
#   - DFD_FVA: Demanda final doméstica - valor agregado extranjero
#   - FFD_DVA: Demanda final extranjera - valor agregado doméstico
#   - GVC_Backward_Index: Participación backward en CGV
#   - VALU: Valor agregado total
#   - VALU_High_Tech: VA en alta tecnología
#   - VALU_Primary: VA en productos primarios

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║          AGENT TIVA COMPLETION - SDI LÓPEZ (2025)             ║\n")
cat("║      Completamiento Variables OECD-TiVA 2019-2023             ║\n")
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
  library(tidyr)
  library(ggplot2)
  library(zoo)  # Para interpolación
})

cat("✅ Paquetes cargados\n\n")

# ===================================================================
# ANÁLISIS DE DATOS FALTANTES
# ===================================================================

#' Analizar patrones de datos faltantes por año
analyze_missing_patterns <- function(data) {

  cat("📊 ANÁLISIS DE DATOS FALTANTES\n")
  cat("═══════════════════════════════════════════════════════════════\n\n")

  # Variables objetivo
  target_vars <- c("VAX_IN", "DFD_FVA", "FFD_DVA", "GVC_Backward_Index",
                   "VALU", "VALU_High_Tech", "VALU_Primary")

  # Verificar cuáles existen
  existing_vars <- target_vars[target_vars %in% names(data)]

  if (length(existing_vars) == 0) {
    cat("❌ No se encontraron variables OECD-TiVA en el dataset\n")
    return(NULL)
  }

  cat(sprintf("✅ Variables encontradas: %d/%d\n", length(existing_vars), length(target_vars)))
  for (var in existing_vars) {
    cat(sprintf("   • %s\n", var))
  }

  # Análisis por año
  cat("\n📅 ANÁLISIS POR AÑO:\n\n")

  missing_by_year <- data %>%
    group_by(year) %>%
    summarise(
      n_countries = n(),
      across(all_of(existing_vars),
             list(missing = ~sum(is.na(.x)),
                  pct = ~round(100 * sum(is.na(.x)) / n(), 1)),
             .names = "{.col}_{.fn}")
    )

  # Mostrar resumen
  for (i in 1:nrow(missing_by_year)) {
    year_row <- missing_by_year[i, ]
    cat(sprintf("%d: ", year_row$year))

    for (var in existing_vars) {
      missing_col <- paste0(var, "_missing")
      pct_col <- paste0(var, "_pct")

      if (year_row[[pct_col]] == 0) {
        cat("✅ ")
      } else if (year_row[[pct_col]] < 50) {
        cat(sprintf("⚠️  %s(%.0f%%) ", var, year_row[[pct_col]]))
      } else {
        cat(sprintf("❌ %s(%.0f%%) ", var, year_row[[pct_col]]))
      }
    }
    cat("\n")
  }

  # Identificar último año con datos completos
  complete_years <- missing_by_year %>%
    filter(if_any(ends_with("_pct"), ~.x < 50))

  if (nrow(complete_years) > 0) {
    last_complete <- max(complete_years$year)
    cat(sprintf("\n📌 Último año con datos mayormente completos: %d\n", last_complete))
    cat(sprintf("📌 Años a completar: %d-%d\n",
                last_complete + 1, max(data$year, na.rm = TRUE)))
  } else {
    last_complete <- min(data$year, na.rm = TRUE)
    cat("\n⚠️  No se encontró año con datos completos\n")
  }

  return(list(
    existing_vars = existing_vars,
    missing_by_year = missing_by_year,
    last_complete_year = last_complete
  ))
}

# ===================================================================
# SELECCIÓN DE PREDICTORES POR VARIABLE
# ===================================================================

#' Seleccionar predictores específicos según variable objetivo
select_predictors_for_variable <- function(target_var, available_vars) {

  # Predictores base (siempre intentar usar)
  base_predictors <- c("Y", "X", "M", "C", "GFK")

  # Predictores específicos según variable
  specific_mapping <- list(
    "VAX_IN" = c(base_predictors, "Share_High", "Share_Prim", "PROD",
                "degree_out", "ULC"),

    "GVC_Backward_Index" = c("M", "X", "Y", "Share_High", "degree_in",
                            "degree_out", "Capital_Import_Dependency"),

    "DFD_FVA" = c("M", "C", "Y", "Share_High", "GVC_Backward_Index",
                 "Capital_Import_Dependency"),

    "FFD_DVA" = c("X", "Y", "Share_High", "PROD", "degree_out", "VAX_IN"),

    "VALU" = c("X", "Y", "VAX_IN", "Share_High", "PROD"),

    "VALU_High_Tech" = c("X", "Y", "Share_High", "PROD", "degree_out"),

    "VALU_Primary" = c("X", "Y", "Share_Prim", "degree_in")
  )

  # Obtener predictores para esta variable
  predictors <- specific_mapping[[target_var]]

  if (is.null(predictors)) {
    predictors <- base_predictors
  }

  # Filtrar solo los disponibles
  available_predictors <- predictors[predictors %in% available_vars]

  return(available_predictors)
}

# ===================================================================
# COMPLETAMIENTO CON REGRESIÓN MACRO
# ===================================================================

#' Completar variable usando regresión con predictores macro
complete_with_regression <- function(data, target_var, last_complete_year) {

  cat(sprintf("\n🔧 COMPLETANDO: %s\n", target_var))
  cat("   Método: Regresión con variables macro observables\n")

  # Verificar existencia
  if (!target_var %in% names(data)) {
    cat("   ❌ Variable no encontrada\n")
    return(data)
  }

  # Datos de entrenamiento (hasta último año completo)
  training_data <- data %>%
    filter(year <= last_complete_year, !is.na(.data[[target_var]]))

  if (nrow(training_data) < 30) {
    cat(sprintf("   ⚠️  Pocos datos de entrenamiento (%d obs), usando extrapolación lineal\n",
                nrow(training_data)))
    return(complete_with_linear_trend(data, target_var, last_complete_year))
  }

  # Seleccionar predictores
  available_vars <- names(data)
  predictors <- select_predictors_for_variable(target_var, available_vars)

  cat(sprintf("   📊 Predictores seleccionados: %d\n", length(predictors)))
  cat(sprintf("      %s\n", paste(predictors, collapse = ", ")))

  if (length(predictors) < 2) {
    cat("   ⚠️  Predictores insuficientes, usando extrapolación lineal\n")
    return(complete_with_linear_trend(data, target_var, last_complete_year))
  }

  # Construir fórmula
  formula_text <- paste(target_var, "~",
                       paste(predictors, collapse = " + "),
                       "+ factor(pais)")

  model_formula <- as.formula(formula_text)

  # Entrenar modelo
  tryCatch({
    model <- lm(model_formula, data = training_data)

    # Calidad del modelo
    r_squared <- summary(model)$r.squared
    adj_r_squared <- summary(model)$adj.r.squared

    cat(sprintf("   📈 R² = %.3f | R² ajustado = %.3f\n", r_squared, adj_r_squared))

    if (r_squared < 0.25) {
      cat("   ⚠️  Modelo con bajo R² (< 0.25), usando extrapolación lineal\n")
      return(complete_with_linear_trend(data, target_var, last_complete_year))
    }

    # Predecir valores faltantes
    data_to_predict <- data %>%
      filter(year > last_complete_year | is.na(.data[[target_var]]))

    if (nrow(data_to_predict) > 0) {
      predictions <- predict(model, newdata = data_to_predict, na.action = na.pass)

      # Aplicar ajustes por COVID y cambios estructurales
      predictions <- apply_structural_adjustments(
        predictions, target_var, data_to_predict$year)

      # Asegurar valores razonables
      predictions <- constrain_predictions(predictions, target_var, data)

      # Insertar predicciones en dataset
      missing_indices <- which(data$year > last_complete_year |
                               is.na(data[[target_var]]))

      if (length(missing_indices) == length(predictions)) {
        data[missing_indices, target_var] <- predictions
        n_filled <- sum(!is.na(predictions))
        cat(sprintf("   ✅ Valores completados: %d\n", n_filled))
      }
    }

  }, error = function(e) {
    cat(sprintf("   ❌ Error en modelo: %s\n", e$message))
    cat("   Usando extrapolación lineal como fallback\n")
    data <- complete_with_linear_trend(data, target_var, last_complete_year)
  })

  return(data)
}

# ===================================================================
# AJUSTES ESTRUCTURALES (COVID, SHOCKS)
# ===================================================================

#' Aplicar ajustes por efectos COVID y cambios estructurales
apply_structural_adjustments <- function(predictions, target_var, years) {

  adjusted <- predictions

  # Años de efecto
  covid_years <- c(2020, 2021)
  recovery_years <- c(2022, 2023)

  # AJUSTE 1: GVC_Backward_Index (reducción participación CGV)
  if (target_var == "GVC_Backward_Index") {
    covid_factor <- ifelse(years %in% covid_years, 0.85, 1.0)
    recovery_factor <- ifelse(years %in% recovery_years, 0.95, 1.0)
    adjusted <- predictions * covid_factor * recovery_factor
  }

  # AJUSTE 2: VAX_IN (posible aumento por reshoring)
  if (target_var == "VAX_IN") {
    reshoring_factor <- ifelse(years >= 2021, 1.03, 1.0)
    adjusted <- predictions * reshoring_factor
  }

  # AJUSTE 3: DFD_FVA (reducción dependencia durante disrupciones)
  if (target_var == "DFD_FVA") {
    disruption_factor <- ifelse(years %in% covid_years, 0.92, 1.0)
    adjusted <- predictions * disruption_factor
  }

  # AJUSTE 4: VALU variables (volatilidad comercial)
  if (grepl("VALU", target_var)) {
    trade_volatility <- ifelse(years == 2020, 0.88,
                              ifelse(years == 2021, 0.95, 1.0))
    adjusted <- predictions * trade_volatility
  }

  return(adjusted)
}

# ===================================================================
# RESTRICCIONES DE VALORES
# ===================================================================

#' Asegurar que predicciones estén en rangos razonables
constrain_predictions <- function(predictions, target_var, data) {

  # Valores históricos para referencia
  historical_vals <- data[[target_var]][!is.na(data[[target_var]])]

  if (length(historical_vals) == 0) return(predictions)

  hist_min <- quantile(historical_vals, 0.01, na.rm = TRUE)
  hist_max <- quantile(historical_vals, 0.99, na.rm = TRUE)
  hist_mean <- mean(historical_vals, na.rm = TRUE)
  hist_sd <- sd(historical_vals, na.rm = TRUE)

  constrained <- predictions

  # RESTRICCIÓN 1: No negativos para variables de valor
  if (target_var %in% c("VAX_IN", "VALU", "VALU_High_Tech", "VALU_Primary",
                       "DFD_FVA", "FFD_DVA")) {
    constrained <- pmax(0, constrained)
  }

  # RESTRICCIÓN 2: Indices entre 0 y 1
  if (target_var == "GVC_Backward_Index") {
    constrained <- pmax(0, pmin(1, constrained))
  }

  # RESTRICCIÓN 3: No exceder rango histórico extremo
  # (permitir hasta 3 SD fuera del rango histórico)
  extreme_low <- hist_min - 3 * hist_sd
  extreme_high <- hist_max + 3 * hist_sd

  constrained <- pmax(extreme_low, pmin(extreme_high, constrained))

  # Advertir si hay valores fuera de rango normal
  out_of_range <- sum(constrained < hist_min | constrained > hist_max, na.rm = TRUE)
  if (out_of_range > 0) {
    cat(sprintf("      ⚠️  %d valores fuera del rango histórico normal\n", out_of_range))
  }

  return(constrained)
}

# ===================================================================
# EXTRAPOLACIÓN LINEAL (FALLBACK)
# ===================================================================

#' Extrapolación lineal simple usando tendencia histórica
complete_with_linear_trend <- function(data, target_var, last_complete_year) {

  cat(sprintf("   📉 Usando extrapolación lineal para %s\n", target_var))

  # Crear una función para extrapolar por país
  extrapolate_country <- function(df, var_name, last_year) {
    # Filtrar datos completos en ventana de tendencia
    trend_data <- df %>%
      filter(year >= (last_year - 4),
             year <= last_year,
             !is.na(.data[[var_name]]))

    # Si hay al menos 2 puntos, hacer regresión lineal
    if (nrow(trend_data) >= 2) {
      model <- lm(as.formula(paste(var_name, "~ year")), data = trend_data)

      # Predecir para años faltantes
      df_missing <- df %>%
        filter(is.na(.data[[var_name]]), year > last_year)

      if (nrow(df_missing) > 0) {
        predictions <- predict(model, newdata = df_missing)
        df[[var_name]][is.na(df[[var_name]]) & df$year > last_year] <- predictions
      }
    } else {
      # Si no hay suficientes datos, usar último valor conocido
      last_val <- tail(df[[var_name]][!is.na(df[[var_name]])], 1)
      if (length(last_val) > 0) {
        df[[var_name]][is.na(df[[var_name]]) & df$year > last_year] <- last_val
      }
    }

    return(df)
  }

  # Aplicar extrapolación por país
  result <- data %>%
    arrange(pais, year) %>%
    group_by(pais) %>%
    group_modify(~extrapolate_country(.x, target_var, last_complete_year)) %>%
    ungroup()

  n_filled <- sum(is.na(data[[target_var]]) & !is.na(result[[target_var]]))
  cat(sprintf("   ✅ Valores completados con tendencia: %d\n", n_filled))

  return(result)
}

# ===================================================================
# VALIDACIÓN DE COMPLETAMIENTO
# ===================================================================

#' Validar calidad del completamiento
validate_completion_quality <- function(original_data, completed_data,
                                       target_vars, last_complete_year) {

  cat("\n")
  cat("═══════════════════════════════════════════════════════════════\n")
  cat("              VALIDACIÓN DE CALIDAD                            \n")
  cat("═══════════════════════════════════════════════════════════════\n\n")

  validation_results <- list()

  for (var in target_vars) {
    if (!var %in% names(completed_data)) next

    cat(sprintf("📊 %s:\n", var))

    # Contar completamientos
    original_missing <- sum(is.na(original_data[[var]]))
    completed_missing <- sum(is.na(completed_data[[var]]))
    n_completed <- original_missing - completed_missing

    # Valores históricos vs predichos
    historical <- original_data[[var]][
      original_data$year <= last_complete_year & !is.na(original_data[[var]])
    ]

    predicted <- completed_data[[var]][
      is.na(original_data[[var]]) & !is.na(completed_data[[var]])
    ]

    if (length(predicted) > 0) {
      validation_results[[var]] <- list(
        n_completed = n_completed,
        historical_mean = mean(historical, na.rm = TRUE),
        historical_sd = sd(historical, na.rm = TRUE),
        predicted_mean = mean(predicted, na.rm = TRUE),
        predicted_sd = sd(predicted, na.rm = TRUE),
        historical_range = range(historical, na.rm = TRUE),
        predicted_range = range(predicted, na.rm = TRUE)
      )

      vr <- validation_results[[var]]

      cat(sprintf("   Valores completados: %d\n", vr$n_completed))
      cat(sprintf("   Histórico: μ=%.3f σ=%.3f rango=[%.3f, %.3f]\n",
                  vr$historical_mean, vr$historical_sd,
                  vr$historical_range[1], vr$historical_range[2]))
      cat(sprintf("   Predicho:  μ=%.3f σ=%.3f rango=[%.3f, %.3f]\n",
                  vr$predicted_mean, vr$predicted_sd,
                  vr$predicted_range[1], vr$predicted_range[2]))

      # Test de coherencia
      mean_diff_pct <- 100 * abs(vr$predicted_mean - vr$historical_mean) / vr$historical_mean

      if (mean_diff_pct < 20) {
        cat("   ✅ Medias coherentes (diferencia < 20%)\n")
      } else {
        cat(sprintf("   ⚠️  Medias divergentes (diferencia: %.1f%%)\n", mean_diff_pct))
      }

    } else {
      cat("   ℹ️  No hay valores predichos\n")
    }

    cat("\n")
  }

  return(validation_results)
}

# ===================================================================
# FUNCIÓN PRINCIPAL DEL AGENTE
# ===================================================================

#' Ejecutar Agent TiVA Completion completo
run_tiva_completion <- function(data) {

  cat("\n")
  cat("═══════════════════════════════════════════════════════════════\n")
  cat("     EJECUTANDO AGENT TIVA COMPLETION - PIPELINE COMPLETO      \n")
  cat("═══════════════════════════════════════════════════════════════\n\n")

  # Guardar datos originales para validación
  original_data <- data

  # PASO 1: Analizar datos faltantes
  missing_analysis <- analyze_missing_patterns(data)

  if (is.null(missing_analysis)) {
    cat("❌ No se puede proceder con el completamiento\n")
    return(data)
  }

  target_vars <- missing_analysis$existing_vars
  last_complete_year <- missing_analysis$last_complete_year

  # PASO 2: Completar cada variable
  cat("\n")
  cat("═══════════════════════════════════════════════════════════════\n")
  cat("              COMPLETAMIENTO DE VARIABLES                      \n")
  cat("═══════════════════════════════════════════════════════════════\n")

  completed_data <- data

  # Orden específico (algunas variables dependen de otras)
  completion_order <- c("VAX_IN", "GVC_Backward_Index", "DFD_FVA",
                       "FFD_DVA", "VALU", "VALU_High_Tech", "VALU_Primary")

  for (var in completion_order) {
    if (var %in% target_vars) {
      completed_data <- complete_with_regression(
        completed_data, var, last_complete_year)
    }
  }

  # PASO 3: Validar calidad
  validation_results <- validate_completion_quality(
    original_data, completed_data, target_vars, last_complete_year)

  # PASO 4: Guardar resultados
  output_file <- file.path(CONFIG$DIR_DATA_PROCESSED,
                          "MACRODATABASE_V4_TiVA_completed.csv")
  write.csv(completed_data, output_file, row.names = FALSE)

  cat("\n")
  cat("═══════════════════════════════════════════════════════════════\n")
  cat("          AGENT TIVA COMPLETION - COMPLETADO                   \n")
  cat("═══════════════════════════════════════════════════════════════\n\n")

  cat(sprintf("💾 Datos guardados: %s\n", basename(output_file)))
  cat(sprintf("📊 Variables completadas: %d\n", length(target_vars)))
  cat(sprintf("📅 Período: %d-%d\n",
              min(completed_data$year, na.rm = TRUE),
              max(completed_data$year, na.rm = TRUE)))

  cat("\n✅ Completamiento exitoso\n")
  cat("✅ Variables listas para cálculo de dimensiones SDI\n\n")

  return(list(
    data = completed_data,
    validation = validation_results,
    original_data = original_data
  ))
}

# ===================================================================
# EJECUTAR EL AGENTE
# ===================================================================

# Ejecutar solo si se llama directamente
if (!interactive()) {

  # Cargar datos limpios del Agent Data Manager
  if (!exists("MACRODATABASE_CLEAN")) {
    macro_file <- file.path(CONFIG$DIR_DATA_PROCESSED, "MACRODATABASE_V4_cleaned.csv")

    if (file.exists(macro_file)) {
      MACRODATABASE_CLEAN <- read.csv(macro_file, stringsAsFactors = FALSE)
    } else {
      stop("❌ Error: Ejecutar primero Agent Data Manager")
    }
  }

  # Ejecutar completamiento
  TIVA_RESULTS <<- run_tiva_completion(MACRODATABASE_CLEAN)

  cat("✅ Datos disponibles en:\n")
  cat("   • TIVA_RESULTS$data (datos completados)\n")
  cat("   • TIVA_RESULTS$validation (resultados validación)\n\n")
}
