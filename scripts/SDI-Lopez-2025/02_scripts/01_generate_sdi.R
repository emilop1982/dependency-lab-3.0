#!/usr/bin/env Rscript
################################################################################
# SDI v1.5 - PIPELINE COMPLETO
################################################################################
# Este script genera el SDI v1.5 desde MACRODATABASE_V8_OFFICIAL.csv
#
# Input:  - MACRODATABASE_V8_OFFICIAL.csv (con dimensiones pre-calculadas)
#         - capital_import_dependency.csv
# Output: - SDI_v1.5_PANEL.csv (panel completo por país-año)
#         - SDI_v1.5_AVERAGES_1996-2023.csv (promedios por país)
#         - Mapas y rankings básicos
#
# IMPORTANTE: Las dimensiones CD, FD, PD, TD, ND, DD deben estar pre-calculadas
# en MACRODATABASE_V8_OFFICIAL.csv
################################################################################

suppressPackageStartupMessages({
  library(dplyr)
  library(readr)
  library(FactoMineR)
  library(ggplot2)
  library(sf)
  library(rnaturalearth)
  library(tidyr)
})

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║    SDI v1.5 - PIPELINE COMPLETO                               ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

################################################################################
# 1. CARGAR DATOS
################################################################################

cat("📂 Cargando datos...\n")
data <- read_csv("01_data/raw/MACRODATABASE_V8_OFFICIAL.csv", show_col_types = FALSE)
capital <- read_csv("01_data/processed/capital_import_dependency.csv", show_col_types = FALSE)

data <- data %>%
  left_join(capital %>% select(pais, year, capital_import_dependency),
            by = c("pais", "year"))

cat(sprintf("  ✓ %d observaciones cargadas\n", nrow(data)))
cat(sprintf("  ✓ %d países únicos\n", length(unique(data$pais))))

################################################################################
# 2. VERIFICAR DIMENSIONES
################################################################################

cat("\n📊 Verificando dimensiones pre-calculadas...\n")

dims <- c("CD", "FD", "PD", "TD", "ND", "DD")
for(dim in dims) {
  completeness <- mean(!is.na(data[[dim]])) * 100
  cat(sprintf("  - %s: %.1f%% completo\n", dim, completeness))
}

################################################################################
# 3. CALCULAR SDI CON PCA
################################################################################

cat("\n🔬 Calculando SDI con PCA...\n")

pca_data <- data %>%
  filter(!is.na(CD), !is.na(FD), !is.na(PD), !is.na(TD), !is.na(ND), !is.na(DD)) %>%
  select(pais, year, CD, FD, PD, TD, ND, DD)

cat(sprintf("  ✓ %d observaciones con datos completos\n", nrow(pca_data)))
cat(sprintf("  ✓ %d países con datos completos\n", length(unique(pca_data$pais))))

pca_input <- pca_data %>% select(CD, FD, PD, TD, ND, DD)
pca_result <- PCA(pca_input, scale.unit = TRUE, ncp = 6, graph = FALSE)

# Normalizar PC1 a rango [0,1]
pca_data$PC1_raw <- pca_result$ind$coord[, 1]
sdi_min <- min(pca_data$PC1_raw, na.rm = TRUE)
sdi_max <- max(pca_data$PC1_raw, na.rm = TRUE)
pca_data$SDI <- (pca_data$PC1_raw - sdi_min) / (sdi_max - sdi_min)

cat(sprintf("  ✓ Varianza explicada (PC1): %.2f%%\n", pca_result$eig[1, 2]))

################################################################################
# 4. GUARDAR RESULTADOS
################################################################################

cat("\n💾 Guardando archivos...\n")

# Panel completo
write_csv(pca_data, "01_data/processed/SDI_v1.5_PANEL.csv")
cat("  ✓ SDI_v1.5_PANEL.csv\n")

# Promedios 1996-2023
averages <- pca_data %>%
  filter(year >= 1996, year <= 2023) %>%
  group_by(pais) %>%
  summarize(
    CD = mean(CD, na.rm = TRUE),
    FD = mean(FD, na.rm = TRUE),
    PD = mean(PD, na.rm = TRUE),
    TD = mean(TD, na.rm = TRUE),
    ND = mean(ND, na.rm = TRUE),
    DD = mean(DD, na.rm = TRUE),
    SDI = mean(SDI, na.rm = TRUE),
    .groups = 'drop'
  ) %>%
  arrange(desc(SDI))

write_csv(averages, "01_data/processed/SDI_v1.5_AVERAGES_1996-2023.csv")
cat("  ✓ SDI_v1.5_AVERAGES_1996-2023.csv\n")

################################################################################
# 5. RESUMEN
################################################################################

cat("\n═══════════════════════════════════════════════════════════════\n")
cat("  SDI v1.5 - RESUMEN\n")
cat("═══════════════════════════════════════════════════════════════\n\n")

cat(sprintf("Países con datos completos: %d\n", nrow(averages)))
cat(sprintf("Período de análisis: 1996-2023\n"))
cat(sprintf("Varianza explicada (PC1): %.2f%%\n\n", pca_result$eig[1, 2]))

cat("Top 5 MÁS dependientes:\n")
for(i in 1:5) {
  cat(sprintf("  %d. %-20s: SDI = %.4f\n", i, averages$pais[i], averages$SDI[i]))
}

cat("\nTop 5 MENOS dependientes:\n")
n <- nrow(averages)
for(i in (n-4):n) {
  rank <- n - i + 1
  cat(sprintf("  %d. %-20s: SDI = %.4f\n", rank, averages$pais[i], averages$SDI[i]))
}

cat("\n✅ SDI v1.5 GENERACIÓN COMPLETA\n\n")
