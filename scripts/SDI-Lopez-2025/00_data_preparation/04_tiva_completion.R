################################################################################
#                    AGENT TiVA IMPUTATION & COMPLETION
################################################################################
# Proyecto: SDI López (2025)
# Propósito: Completar variables OECD TiVA faltantes (1995-2023)
#
# Métodos:
#   1. Interpolación lineal para gaps pequeños
#   2. Regresión con VALU y variables macro
#   3. Extrapolación con tendencia para 2021-2023
#
# Variables TiVA a completar:
#   - VAX_IN, DFD_FVA, FFD_DVA
#   - GVC_Backward_Index
#   - VALU_Primary, VALU_High.Tech
################################################################################

suppressPackageStartupMessages({
  library(dplyr)
  library(tidyr)
  library(zoo)
})

if (!exists("CONFIG")) {
  source("00_setup/00_config.R")
}

run_tiva_completion <- function() {
  
  cat("\n╔══════════════════════════════════════════════════════════════════════╗\n")
  cat("║          AGENT TiVA IMPUTATION - SDI LÓPEZ (2025)                   ║\n")
  cat("╚══════════════════════════════════════════════════════════════════════╝\n")
  
  # Cargar datos
  cat("\n📂 Cargando MACRODATABASE...\n")
  data <- read.csv("01_data/raw/MACRODATABASE_V4_con_EWN.csv", stringsAsFactors = FALSE)
  data <- data %>% filter(year >= 1995, year <= 2023)

  # Asegurar que variables numéricas sean numeric
  # IMPORTANTE: Remover comas de números antes de convertir
  num_vars <- c("Y", "X", "M", "VALU", "WS", "VAX_IN", "DFD_FVA", "FFD_DVA",
                "GVC_Backward_Index", "VALU_Primary", "VALU_High.Tech", "C", "GFK",
                "PROD", "ULC", "Share_Prim", "Share_High", "FDI.liabilities",
                "Portfolio.equity.liabilities", "Debt.liabilities..portfolio.debt...other.investment.",
                "XR", "degree_in", "degree_out")
  for (v in num_vars) {
    if (v %in% names(data)) {
      # Remover comas si es character
      if (is.character(data[[v]])) {
        data[[v]] <- gsub(",", "", data[[v]])
      }
      data[[v]] <- as.numeric(data[[v]])
    }
  }

  cat(sprintf("✓ %d observaciones (1995-2023)\n", nrow(data)))
  
  # Diagnóstico inicial
  cat("\n📊 DIAGNÓSTICO INICIAL:\n")
  tiva_vars <- c("VAX_IN", "DFD_FVA", "FFD_DVA", "GVC_Backward_Index",
                 "VALU_Primary", "VALU_High.Tech", "VALU", "GFK",
                 "Share_Prim", "Share_High")
  
  for (var in tiva_vars) {
    n_miss <- sum(is.na(data[[var]]))
    pct <- 100 * n_miss / nrow(data)
    cat(sprintf("  %s: %d faltantes (%.1f%%)\n", var, n_miss, pct))
  }
  
  # PASO 1: Interpolación lineal
  cat("\n🔧 PASO 1: Interpolación lineal (gaps ≤ 2 años)...\n")
  
  for (var in tiva_vars) {
    data <- data %>%
      arrange(pais, year) %>%
      group_by(pais) %>%
      mutate(
        !!var := na.approx(.data[[var]], maxgap = 2, na.rm = FALSE)
      ) %>%
      ungroup()
  }
  
  # PASO 2: Regresión
  cat("\n🔧 PASO 2: Regresión con variables observables...\n")
  
  # VAX_IN
  cat("  → VAX_IN\n")
  train <- data %>% filter(!is.na(VAX_IN), !is.na(Y), !is.na(X), !is.na(M), !is.na(VALU))
  if (nrow(train) >= 50) {
    model <- lm(VAX_IN ~ Y + X + M + VALU, data = train)
    cat(sprintf("    R² = %.3f\n", summary(model)$r.squared))
    
    pred_idx <- is.na(data$VAX_IN) & !is.na(data$Y) & !is.na(data$X) & 
                !is.na(data$M) & !is.na(data$VALU)
    if (sum(pred_idx) > 0) {
      data$VAX_IN[pred_idx] <- predict(model, newdata = data[pred_idx, ])
      cat(sprintf("    Imputados: %d\n", sum(pred_idx)))
    }
  }
  
  # DFD_FVA
  cat("  → DFD_FVA\n")
  train <- data %>% filter(!is.na(DFD_FVA), !is.na(Y), !is.na(M), !is.na(VALU))
  if (nrow(train) >= 50) {
    model <- lm(DFD_FVA ~ Y + M + VALU, data = train)
    cat(sprintf("    R² = %.3f\n", summary(model)$r.squared))
    
    pred_idx <- is.na(data$DFD_FVA) & !is.na(data$Y) & !is.na(data$M) & !is.na(data$VALU)
    if (sum(pred_idx) > 0) {
      data$DFD_FVA[pred_idx] <- predict(model, newdata = data[pred_idx, ])
      cat(sprintf("    Imputados: %d\n", sum(pred_idx)))
    }
  }
  
  # FFD_DVA
  cat("  → FFD_DVA\n")
  train <- data %>% filter(!is.na(FFD_DVA), !is.na(Y), !is.na(X), !is.na(VAX_IN))
  if (nrow(train) >= 50) {
    model <- lm(FFD_DVA ~ Y + X + VAX_IN, data = train)
    cat(sprintf("    R² = %.3f\n", summary(model)$r.squared))
    
    pred_idx <- is.na(data$FFD_DVA) & !is.na(data$Y) & !is.na(data$X) & !is.na(data$VAX_IN)
    if (sum(pred_idx) > 0) {
      data$FFD_DVA[pred_idx] <- predict(model, newdata = data[pred_idx, ])
      cat(sprintf("    Imputados: %d\n", sum(pred_idx)))
    }
  }
  
  # GVC_Backward_Index
  cat("  → GVC_Backward_Index\n")
  train <- data %>% filter(!is.na(GVC_Backward_Index), !is.na(M), !is.na(Y), !is.na(DFD_FVA))
  if (nrow(train) >= 50) {
    model <- lm(GVC_Backward_Index ~ M + Y + DFD_FVA, data = train)
    cat(sprintf("    R² = %.3f\n", summary(model)$r.squared))
    
    pred_idx <- is.na(data$GVC_Backward_Index) & !is.na(data$M) & 
                !is.na(data$Y) & !is.na(data$DFD_FVA)
    if (sum(pred_idx) > 0) {
      data$GVC_Backward_Index[pred_idx] <- predict(model, newdata = data[pred_idx, ])
      cat(sprintf("    Imputados: %d\n", sum(pred_idx)))
    }
  }
  
  # VALU_Primary
  cat("  → VALU_Primary\n")
  train <- data %>% filter(!is.na(VALU_Primary), !is.na(Y), !is.na(VALU))
  if (nrow(train) >= 50) {
    model <- lm(VALU_Primary ~ Y + VALU, data = train)
    cat(sprintf("    R² = %.3f\n", summary(model)$r.squared))
    
    pred_idx <- is.na(data$VALU_Primary) & !is.na(data$Y) & !is.na(data$VALU)
    if (sum(pred_idx) > 0) {
      data$VALU_Primary[pred_idx] <- predict(model, newdata = data[pred_idx, ])
      cat(sprintf("    Imputados: %d\n", sum(pred_idx)))
    }
  }
  
  # VALU_High.Tech
  cat("  → VALU_High.Tech\n")
  train <- data %>% filter(!is.na(VALU_High.Tech), !is.na(Y), !is.na(VALU))
  if (nrow(train) >= 50) {
    model <- lm(VALU_High.Tech ~ Y + VALU, data = train)
    cat(sprintf("    R² = %.3f\n", summary(model)$r.squared))

    pred_idx <- is.na(data$VALU_High.Tech) & !is.na(data$Y) & !is.na(data$VALU)
    if (sum(pred_idx) > 0) {
      data$VALU_High.Tech[pred_idx] <- predict(model, newdata = data[pred_idx, ])
      cat(sprintf("    Imputados: %d\n", sum(pred_idx)))
    }
  }

  # VALU (Total Value Added)
  cat("  → VALU\n")
  train <- data %>% filter(!is.na(VALU), !is.na(Y), !is.na(X), !is.na(M))
  if (nrow(train) >= 50) {
    model <- lm(VALU ~ Y + X + M, data = train)
    cat(sprintf("    R² = %.3f\n", summary(model)$r.squared))

    pred_idx <- is.na(data$VALU) & !is.na(data$Y) & !is.na(data$X) & !is.na(data$M)
    if (sum(pred_idx) > 0) {
      data$VALU[pred_idx] <- predict(model, newdata = data[pred_idx, ])
      cat(sprintf("    Imputados: %d\n", sum(pred_idx)))
    }
  }

  # GFK (Gross Fixed Capital Formation)
  cat("  → GFK\n")
  train <- data %>% filter(!is.na(GFK), !is.na(Y), !is.na(C))
  if (nrow(train) >= 50) {
    model <- lm(GFK ~ Y + C, data = train)
    cat(sprintf("    R² = %.3f\n", summary(model)$r.squared))

    pred_idx <- is.na(data$GFK) & !is.na(data$Y) & !is.na(data$C)
    if (sum(pred_idx) > 0) {
      data$GFK[pred_idx] <- predict(model, newdata = data[pred_idx, ])
      cat(sprintf("    Imputados: %d\n", sum(pred_idx)))
    }
  }

  # Share_Prim (Primary exports share)
  cat("  → Share_Prim\n")
  train <- data %>% filter(!is.na(Share_Prim), !is.na(X), !is.na(Y))
  if (nrow(train) >= 50) {
    model <- lm(Share_Prim ~ X + Y, data = train)
    cat(sprintf("    R² = %.3f\n", summary(model)$r.squared))

    pred_idx <- is.na(data$Share_Prim) & !is.na(data$X) & !is.na(data$Y)
    if (sum(pred_idx) > 0) {
      data$Share_Prim[pred_idx] <- predict(model, newdata = data[pred_idx, ])
      cat(sprintf("    Imputados: %d\n", sum(pred_idx)))
    }
  }

  # Share_High (High-tech exports share)
  cat("  → Share_High\n")
  train <- data %>% filter(!is.na(Share_High), !is.na(X), !is.na(Y))
  if (nrow(train) >= 50) {
    model <- lm(Share_High ~ X + Y, data = train)
    cat(sprintf("    R² = %.3f\n", summary(model)$r.squared))

    pred_idx <- is.na(data$Share_High) & !is.na(data$X) & !is.na(data$Y)
    if (sum(pred_idx) > 0) {
      data$Share_High[pred_idx] <- predict(model, newdata = data[pred_idx, ])
      cat(sprintf("    Imputados: %d\n", sum(pred_idx)))
    }
  }

  # PASO 3: Extrapolación para 2021-2023
  cat("\n🔧 PASO 3: Extrapolación tendencia 2021-2023...\n")
  
  for (var in tiva_vars) {
    data <- data %>%
      arrange(pais, year) %>%
      group_by(pais) %>%
      mutate(
        last_obs_year = max(year[!is.na(.data[[var]])], na.rm = TRUE),
        trend = {
          recent <- tail(.data[[var]][!is.na(.data[[var]])], 5)
          if (length(recent) >= 3) {
            coef(lm(recent ~ seq_along(recent)))[2]
          } else {
            0
          }
        },
        !!var := ifelse(
          year > last_obs_year & year <= last_obs_year + 3 & is.na(.data[[var]]),
          tail(.data[[var]][!is.na(.data[[var]])], 1) + trend * (year - last_obs_year),
          .data[[var]]
        )
      ) %>%
      select(-last_obs_year, -trend) %>%
      ungroup()
  }
  
  # Diagnóstico final
  cat("\n📊 DIAGNÓSTICO FINAL:\n")
  for (var in tiva_vars) {
    n_miss <- sum(is.na(data[[var]]))
    pct <- 100 * n_miss / nrow(data)
    cat(sprintf("  %s: %d faltantes (%.1f%%)\n", var, n_miss, pct))
  }
  
  # Guardar
  output_file <- "01_data/processed/MACRODATABASE_TiVA_completed.csv"
  write.csv(data, output_file, row.names = FALSE)
  cat(sprintf("\n✅ Guardado: %s\n", output_file))
  
  cat("\n╔══════════════════════════════════════════════════════════════════════╗\n")
  cat("║                   COMPLETACIÓN FINALIZADA                            ║\n")
  cat("╚══════════════════════════════════════════════════════════════════════╝\n")
  
  return(data)
}

if (!interactive()) {
  run_tiva_completion()
}
