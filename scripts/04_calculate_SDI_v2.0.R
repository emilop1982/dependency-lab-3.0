#!/usr/bin/env Rscript
# ============================================================================
# TAREA 5: Calcular SDI_v2.0 = PCA(CD, FD_adj, PD, TD, ND, DD_adj)
# ============================================================================
# SDI v2.0: Synthetic Dependency Index con ajustes estructurales
# - FD_adj: Financial Dependency ajustado por Currency Hierarchy
# - DD_adj: Distributive Dependency ajustado por ESR v2
# - Método: PCA (Principal Component Analysis) → PC1 normalizado [0,1]
# ============================================================================

suppressPackageStartupMessages({
  library(dplyr)
  library(readr)
  library(tidyr)
  library(FactoMineR)
})

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  TAREA 5: Calcular SDI_v2.0 con PCA                           ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# ============================================================================
# 1. CARGAR DATOS
# ============================================================================

cat("📂 1. Cargando dimensiones de dependencia\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# 1.1 Dimensiones originales (CD, PD, TD, ND) de MACRODATABASE
macro_data <- read_csv("scripts/SDI-Lopez-2025/01_data/raw/MACRODATABASE_V8_OFFICIAL.csv",
                       show_col_types = FALSE) %>%
  select(iso3, pais, year, CD, PD, TD, ND)

cat(sprintf("  ✓ CD, PD, TD, ND: %d observaciones\n", nrow(macro_data)))

# 1.2 FD_adj (Financial Dependency ajustado)
fd_adj <- read_csv("data/processed/FD_adjusted_panel.csv", show_col_types = FALSE) %>%
  select(iso3, year, FD_adj)

cat(sprintf("  ✓ FD_adj: %d observaciones\n", nrow(fd_adj)))

# 1.3 DD_adj (Distributive Dependency ajustado)
dd_adj <- read_csv("data/processed/DD_adjusted_panel.csv", show_col_types = FALSE) %>%
  select(iso3, year, DD_adj)

cat(sprintf("  ✓ DD_adj: %d observaciones\n\n", nrow(dd_adj)))

# ============================================================================
# 2. MERGE TODAS LAS DIMENSIONES
# ============================================================================

cat("🔗 2. Integrando las 6 dimensiones\n")
cat("────────────────────────────────────────────────────────────────\n\n")

sdi_data <- macro_data %>%
  left_join(fd_adj, by = c("iso3", "year")) %>%
  left_join(dd_adj, by = c("iso3", "year"))

cat(sprintf("  ✓ Datos integrados: %d observaciones\n", nrow(sdi_data)))
cat(sprintf("  ✓ Países: %d\n", n_distinct(sdi_data$iso3)))
cat(sprintf("  ✓ Período: %d-%d\n\n", min(sdi_data$year, na.rm = TRUE),
            max(sdi_data$year, na.rm = TRUE)))

# ============================================================================
# 3. FILTRAR CASOS COMPLETOS
# ============================================================================

cat("🔍 3. Filtrando observaciones completas\n")
cat("────────────────────────────────────────────────────────────────\n\n")

sdi_complete <- sdi_data %>%
  filter(!is.na(CD), !is.na(FD_adj), !is.na(PD),
         !is.na(TD), !is.na(ND), !is.na(DD_adj))

cat(sprintf("  ✓ Casos completos: %d/%d (%.1f%%)\n",
            nrow(sdi_complete), nrow(sdi_data),
            nrow(sdi_complete) / nrow(sdi_data) * 100))
cat(sprintf("  ✓ Países en PCA: %d\n", n_distinct(sdi_complete$iso3)))
cat(sprintf("  ✓ Período PCA: %d-%d\n\n", min(sdi_complete$year), max(sdi_complete$year)))

# ============================================================================
# 4. EJECUTAR PCA
# ============================================================================

cat("🧮 4. Ejecutando PCA (Principal Component Analysis)\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# Preparar matriz de entrada (solo las 6 dimensiones)
pca_input <- sdi_complete %>%
  select(CD, FD_adj, PD, TD, ND, DD_adj)

cat("Dimensiones en PCA:\n")
cat("  1. CD (Commercial Dependency)\n")
cat("  2. FD_adj (Financial Dependency ajustado por CH)\n")
cat("  3. PD (Productive Dependency)\n")
cat("  4. TD (Technological Dependency)\n")
cat("  5. ND (Natural Dependency)\n")
cat("  6. DD_adj (Distributive Dependency ajustado por ESR_v2)\n\n")

# PCA con FactoMineR
pca_result <- PCA(pca_input, scale.unit = TRUE, ncp = 6, graph = FALSE)

cat("✅ PCA completado\n\n")

# ============================================================================
# 5. EXTRAER PC1 Y CALCULAR SDI_v2.0
# ============================================================================

cat("📊 5. Extrayendo PC1 y normalizando SDI_v2.0\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# PC1 scores
pc1_scores <- pca_result$ind$coord[, 1]

# Normalizar a [0, 1]
sdi_v2 <- (pc1_scores - min(pc1_scores)) / (max(pc1_scores) - min(pc1_scores))

# Agregar a datos completos
sdi_complete <- sdi_complete %>%
  mutate(
    PC1 = pc1_scores,
    SDI_v2.0 = sdi_v2
  )

cat(sprintf("  ✓ PC1 extraído: rango [%.3f, %.3f]\n",
            min(pc1_scores), max(pc1_scores)))
cat(sprintf("  ✓ SDI_v2.0 normalizado: rango [%.3f, %.3f]\n\n",
            min(sdi_v2), max(sdi_v2)))

# ============================================================================
# 6. VARIANZA EXPLICADA
# ============================================================================

cat("📈 6. Varianza explicada por componentes principales\n")
cat("════════════════════════════════════════════════════════════════\n\n")

variance <- as.data.frame(pca_result$eig)
colnames(variance) <- c("eigenvalue", "variance_pct", "cumulative_pct")
variance$component <- paste0("PC", 1:nrow(variance))

# Mostrar primeras 3 componentes
cat("Componentes principales:\n\n")
print(variance[1:3, c("component", "variance_pct", "cumulative_pct")], row.names = FALSE)

cat(sprintf("\n💡 PC1 explica %.1f%% de la varianza total\n\n", variance$variance_pct[1]))

if(variance$variance_pct[1] > 35) {
  cat("✅ PC1 > 35%: Buena representación unidimensional\n\n")
} else {
  cat("⚠️  PC1 < 35%: Considerar interpretación multidimensional\n\n")
}

# ============================================================================
# 7. LOADINGS (CARGAS DE VARIABLES)
# ============================================================================

cat("🔢 7. Loadings de variables en PC1\n")
cat("════════════════════════════════════════════════════════════════\n\n")

loadings <- as.data.frame(pca_result$var$coord[, 1])
colnames(loadings) <- "PC1_loading"
loadings$variable <- rownames(loadings)
loadings <- loadings[, c("variable", "PC1_loading")]
loadings <- loadings %>% arrange(desc(abs(PC1_loading)))

cat("Cargas en PC1 (ordenadas por magnitud):\n\n")
print(loadings, row.names = FALSE, digits = 3)

cat("\n💡 Variables con |loading| > 0.4 son las más influyentes\n\n")

# ============================================================================
# 8. ESTADÍSTICAS SDI_v2.0
# ============================================================================

cat("📊 8. Estadísticas SDI_v2.0\n")
cat("════════════════════════════════════════════════════════════════\n\n")

stats <- sdi_complete %>%
  summarise(
    n_obs = n(),
    mean = mean(SDI_v2.0, na.rm = TRUE),
    median = median(SDI_v2.0, na.rm = TRUE),
    sd = sd(SDI_v2.0, na.rm = TRUE),
    min = min(SDI_v2.0, na.rm = TRUE),
    max = max(SDI_v2.0, na.rm = TRUE)
  )

cat("Estadísticas globales SDI_v2.0:\n")
cat(sprintf("  Observaciones: %d\n", stats$n_obs))
cat(sprintf("  Media: %.3f | Mediana: %.3f | SD: %.3f\n",
            stats$mean, stats$median, stats$sd))
cat(sprintf("  Rango: [%.3f, %.3f] ✅ Normalizado [0, 1]\n\n", stats$min, stats$max))

# Verificación: Países clave (2020)
key_countries <- sdi_complete %>%
  filter(year == 2020, iso3 %in% c("USA", "CHN", "DEU", "ARG", "PER", "THA", "FRA")) %>%
  select(pais, SDI_v2.0, CD, FD_adj, PD, TD, ND, DD_adj) %>%
  arrange(desc(SDI_v2.0))

cat("Verificación - Países clave (2020):\n\n")
print(key_countries, n = 10, digits = 3)

cat("\n\n💡 INTERPRETACIÓN SDI_v2.0:\n")
cat("  → Valores altos: Mayor dependencia estructural\n")
cat("  → Valores bajos: Menor dependencia estructural\n")
cat("  → Ajustes CH y ESR_v2 capturan factores contextuales\n\n")

# ============================================================================
# 9. GUARDAR RESULTADOS
# ============================================================================

cat("💾 9. Guardando resultados SDI_v2.0\n")
cat("────────────────────────────────────────────────────────────────\n\n")

# 9.1 Panel completo
output_panel <- sdi_complete %>%
  select(iso3, pais, year, CD, FD_adj, PD, TD, ND, DD_adj, PC1, SDI_v2.0)

write_csv(output_panel, "data/processed/SDI_v2.0_PANEL.csv")
cat("✅ data/processed/SDI_v2.0_PANEL.csv\n")
cat(sprintf("   %d observaciones, %d variables\n\n", nrow(output_panel), ncol(output_panel)))

# 9.2 Loadings
write_csv(loadings, "data/processed/SDI_v2.0_loadings.csv")
cat("✅ data/processed/SDI_v2.0_loadings.csv\n")
cat(sprintf("   %d componentes principales\n\n", nrow(loadings)))

# 9.3 Varianza explicada
variance_output <- variance %>% select(component, variance_pct, cumulative_pct)
write_csv(variance_output, "data/processed/SDI_v2.0_variance_explained.csv")
cat("✅ data/processed/SDI_v2.0_variance_explained.csv\n")
cat(sprintf("   %d componentes principales\n\n", nrow(variance_output)))

# ============================================================================
# RESUMEN FINAL
# ============================================================================

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  TAREA 5 COMPLETADA: SDI_v2.0                                  ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

cat("✅ SDI_v2.0 calculado con PCA:\n")
cat(sprintf("   → %d observaciones completas\n", nrow(output_panel)))
cat(sprintf("   → PC1 explica %.1f%% varianza\n", variance$variance_pct[1]))
cat("   → Rango [0, 1] normalizado\n\n")

cat("✅ Ajustes estructurales implementados:\n")
cat("   → FD_adj: Modulado por Currency Hierarchy (CH)\n")
cat("   → DD_adj: Modulado por Expanded Social Reproduction (ESR_v2)\n\n")

cat("📄 Siguiente: Mostrar ranking 2023 para revisión\n\n")
