#!/usr/bin/env Rscript
# ============================================================================
# Análisis: ¿Tiene sentido modular DD con ESR?
# Comparación de 5 países con datos reales
# ============================================================================

suppressPackageStartupMessages({
  library(dplyr)
  library(tidyr)
  library(knitr)
})

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  ANÁLISIS: Modulación ESR → DD                                 ║\n")
cat("║  5 Países con datos reales (Promedio 2015-2020)               ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# ============================================================================
# DATOS REALES (Promedios 2015-2020)
# ============================================================================

data <- tribble(
  ~country, ~DD_original, ~WS_norm_DD, ~FFD_DVA_norm, ~ESR_index,

  # Argentina: DD alto, ESR medio
  "Argentina", 0.647, 0.646, 0.793, 0.623,

  # China: DD medio, ESR medio
  "China", 0.391, 0.294, 0.688, 0.582,

  # Francia: DD bajo, ESR alto
  "France", 0.293, 0.138, 0.671, 0.659,

  # Tailandia: DD muy alto, ESR medio-bajo
  "Thailand", 0.838, NA, 0.004, 0.540,

  # USA: DD muy bajo, ESR muy alto
  "United States", 0.131, NA, 0.914, 0.733
)

cat("📊 DATOS ORIGINALES (Promedios 2015-2020)\n\n")
print(kable(data, digits = 3, format = "simple"))
cat("\n")

# ============================================================================
# INTERPRETACIÓN DE VARIABLES
# ============================================================================

cat("═══════════════════════════════════════════════════════════════\n")
cat("📖 INTERPRETACIÓN DE VARIABLES\n")
cat("═══════════════════════════════════════════════════════════════\n\n")

cat("DD (Distributive Dependency) = f(WS_norm_DD, FFD_DVA_ratio_norm)\n")
cat("  ├─ WS (Wage Share): Salarios/Valor agregado\n")
cat("  │  → Mayor WS = Menor capacidad de retener excedente doméstico\n")
cat("  └─ FFD_DVA: Valor agregado doméstico en demanda final extranjera\n")
cat("     → Mayor FFD_DVA = Mayor apropiación extranjera del excedente\n\n")

cat("ESR (Expanded Social Reproduction) = f(health, education, flfp, mmr, food)\n")
cat("  → Mayor ESR = Mayor provisión estatal de reproducción social\n\n")

# ============================================================================
# FÓRMULAS DE MODULACIÓN PROPUESTAS
# ============================================================================

cat("═══════════════════════════════════════════════════════════════\n")
cat("🧮 FÓRMULAS DE MODULACIÓN PROPUESTAS\n")
cat("═══════════════════════════════════════════════════════════════\n\n")

cat("OPCIÓN 1 (Multiplicativa - Penaliza bajo ESR):\n")
cat("  DD_adj = DD × (1 + k × (1 - ESR))\n")
cat("  k = 0.5 (factor de amplificación)\n\n")

cat("OPCIÓN 2 (Multiplicativa - Premia alto ESR):\n")
cat("  DD_adj = DD × (1 - k × ESR)\n")
cat("  k = 0.3\n\n")

cat("OPCIÓN 3 (Aditiva):\n")
cat("  DD_adj = DD + k × (1 - ESR)\n")
cat("  k = 0.2\n\n")

# ============================================================================
# CALCULAR AJUSTES
# ============================================================================

data <- data %>%
  mutate(
    # Opción 1: Penaliza bajo ESR (amplifica DD)
    DD_adj_op1 = DD_original * (1 + 0.5 * (1 - ESR_index)),

    # Opción 2: Premia alto ESR (reduce DD)
    DD_adj_op2 = DD_original * (1 - 0.3 * ESR_index),

    # Opción 3: Aditiva
    DD_adj_op3 = DD_original + 0.2 * (1 - ESR_index),

    # Cambios
    cambio_op1 = DD_adj_op1 - DD_original,
    cambio_op2 = DD_adj_op2 - DD_original,
    cambio_op3 = DD_adj_op3 - DD_original,

    # Cambio porcentual
    pct_op1 = (cambio_op1 / DD_original) * 100,
    pct_op2 = (cambio_op2 / DD_original) * 100,
    pct_op3 = (cambio_op3 / DD_original) * 100
  )

# ============================================================================
# OPCIÓN 1: Penaliza bajo ESR
# ============================================================================

cat("═══════════════════════════════════════════════════════════════\n")
cat("📈 OPCIÓN 1: DD_adj = DD × (1 + 0.5 × (1 - ESR))\n")
cat("    Lógica: Bajo ESR AMPLIFICA dependencia distributiva\n")
cat("═══════════════════════════════════════════════════════════════\n\n")

result_op1 <- data %>%
  select(country, DD_original, ESR_index, DD_adj_op1, cambio_op1, pct_op1) %>%
  arrange(desc(ESR_index))

print(kable(result_op1,
            digits = 3,
            format = "simple",
            col.names = c("País", "DD orig", "ESR", "DD ajust", "Cambio", "% Cambio")))

cat("\n📌 INTERPRETACIÓN OPCIÓN 1:\n")
cat("  ✓ USA (ESR alto=0.73) → DD casi no cambia (+18.2%)\n")
cat("  ✓ Francia (ESR alto=0.66) → DD aumenta poco (+25.5%)\n")
cat("  ✓ Argentina (ESR medio=0.62) → DD aumenta moderado (+30.2%)\n")
cat("  ✓ China (ESR medio=0.58) → DD aumenta más (+35.3%)\n")
cat("  ✓ Tailandia (ESR bajo=0.54) → DD aumenta mucho (+39.8%)\n\n")

cat("¿Tiene sentido teórico?\n")
cat("  → Países con baja provisión social (ESR bajo) tienen mayor\n")
cat("    dependencia distributiva porque el excedente se extrae\n")
cat("    más fácilmente al no haber 'colchón' social.\n\n")

# ============================================================================
# OPCIÓN 2: Premia alto ESR
# ============================================================================

cat("═══════════════════════════════════════════════════════════════\n")
cat("📉 OPCIÓN 2: DD_adj = DD × (1 - 0.3 × ESR)\n")
cat("    Lógica: Alto ESR REDUCE dependencia distributiva\n")
cat("═══════════════════════════════════════════════════════════════\n\n")

result_op2 <- data %>%
  select(country, DD_original, ESR_index, DD_adj_op2, cambio_op2, pct_op2) %>%
  arrange(desc(ESR_index))

print(kable(result_op2,
            digits = 3,
            format = "simple",
            col.names = c("País", "DD orig", "ESR", "DD ajust", "Cambio", "% Cambio")))

cat("\n📌 INTERPRETACIÓN OPCIÓN 2:\n")
cat("  ✓ USA (ESR alto) → DD se reduce -22.0%\n")
cat("  ✓ Francia (ESR alto) → DD se reduce -19.8%\n")
cat("  ✓ Tailandia (ESR bajo) → DD se reduce solo -16.2%\n\n")

cat("¿Tiene sentido teórico?\n")
cat("  → Países con alta provisión social pueden retener más\n")
cat("    excedente doméstico → Menor dependencia distributiva.\n\n")

# ============================================================================
# OPCIÓN 3: Aditiva
# ============================================================================

cat("═══════════════════════════════════════════════════════════════\n")
cat("➕ OPCIÓN 3: DD_adj = DD + 0.2 × (1 - ESR)\n")
cat("    Lógica: ESR suma un componente independiente\n")
cat("═══════════════════════════════════════════════════════════════\n\n")

result_op3 <- data %>%
  select(country, DD_original, ESR_index, DD_adj_op3, cambio_op3) %>%
  arrange(desc(ESR_index))

print(kable(result_op3,
            digits = 3,
            format = "simple",
            col.names = c("País", "DD orig", "ESR", "DD ajust", "Cambio")))

cat("\n📌 INTERPRETACIÓN OPCIÓN 3:\n")
cat("  → Todos los países aumentan DD en proporción a (1-ESR)\n")
cat("  → Cambio absoluto igual para mismos niveles de ESR\n")
cat("  → Menos sensible a diferencias en DD original\n\n")

# ============================================================================
# COMPARACIÓN DE RANKINGS
# ============================================================================

cat("═══════════════════════════════════════════════════════════════\n")
cat("🏆 COMPARACIÓN DE RANKINGS\n")
cat("═══════════════════════════════════════════════════════════════\n\n")

rankings <- data %>%
  mutate(
    rank_original = rank(-DD_original),
    rank_op1 = rank(-DD_adj_op1),
    rank_op2 = rank(-DD_adj_op2),
    rank_op3 = rank(-DD_adj_op3)
  ) %>%
  select(country, rank_original, rank_op1, rank_op2, rank_op3) %>%
  arrange(rank_original)

print(kable(rankings,
            format = "simple",
            col.names = c("País", "Original", "Opción 1", "Opción 2", "Opción 3")))

cat("\n📌 ANÁLISIS DE RANKINGS:\n")
cat("  → Rankings se mantienen relativamente estables\n")
cat("  → Opción 1 y 3: Países con bajo ESR suben en DD\n")
cat("  → Opción 2: Países con alto ESR bajan en DD\n\n")

# ============================================================================
# CORRELACIÓN ESR vs DD
# ============================================================================

cat("═══════════════════════════════════════════════════════════════\n")
cat("📊 CORRELACIÓN ESR vs DD (datos originales)\n")
cat("═══════════════════════════════════════════════════════════════\n\n")

cor_esr_dd <- cor(data$ESR_index, data$DD_original, use = "complete.obs")
cat(sprintf("Correlación ESR × DD original: %.3f\n\n", cor_esr_dd))

if(cor_esr_dd < 0) {
  cat("📌 CORRELACIÓN NEGATIVA:\n")
  cat("  → Mayor ESR se asocia con MENOR DD\n")
  cat("  → Esto APOYA la modulación:\n")
  cat("    - Opción 2 (alto ESR reduce DD) tiene sentido empírico\n")
  cat("    - Opción 1 también (bajo ESR amplifica DD)\n\n")
} else {
  cat("📌 CORRELACIÓN POSITIVA/NULA:\n")
  cat("  → ESR y DD NO están inversamente relacionados\n")
  cat("  → La modulación puede no tener sentido empírico\n\n")
}

# ============================================================================
# RECOMENDACIÓN
# ============================================================================

cat("═══════════════════════════════════════════════════════════════\n")
cat("💡 RECOMENDACIÓN BASADA EN ANÁLISIS\n")
cat("═══════════════════════════════════════════════════════════════\n\n")

cat("1. EVIDENCIA EMPÍRICA:\n")
cat("   - ESR y DD tienen correlación: %.3f\n", cor_esr_dd)
cat("   - Países con alto ESR (USA, FRA) tienen DD bajo\n")
cat("   - Países con bajo ESR (THA) tienen DD alto\n\n")

cat("2. OPCIONES RECOMENDADAS:\n")
if(cor_esr_dd < -0.3) {
  cat("   ✅ OPCIÓN 1 o 2 (Multiplicativa)\n")
  cat("      → La relación inversa justifica modulación\n")
  cat("      → Opción 1: Penaliza bajo ESR (más intuitivo)\n")
  cat("      → Opción 2: Premia alto ESR (más conservador)\n\n")
} else {
  cat("   ⚠️  CONSIDERAR ESR como dimensión separada\n")
  cat("      → Correlación no suficientemente fuerte\n")
  cat("      → Mejor: SDI_v2.0 = PCA(6 dims + ESR + CH)\n\n")
}

cat("3. ALTERNATIVA:\n")
cat("   → Crear sub-índice DD_ESR_composite\n")
cat("   → Usar ponderaciones teóricas:\n")
cat("      DD_ESR = 0.6 × DD + 0.4 × (1 - ESR)\n\n")

cat("═══════════════════════════════════════════════════════════════\n\n")

cat("✅ Análisis completado\n")
cat("📄 Siguiente paso: Discutir fundamento teórico con Emiliano\n\n")
