################################################################################
# 03_ictd_fiscal_instructions.R
# Genera instrucciones para descarga manual del ICTD Government Revenue Dataset
# Para SCR: Progresividad fiscal (impuestos directos vs indirectos)
# Dependency Lab 3.0
################################################################################

library(tidyverse)

# Crear directorios
dir.create("data/input/SCR", recursive = TRUE, showWarnings = FALSE)
dir.create("data/processed/SCR", recursive = TRUE, showWarnings = FALSE)

cat("============================================\n")
cat("ICTD GOVERNMENT REVENUE DATASET (GRD)\n")
cat("INSTRUCCIONES DE DESCARGA MANUAL\n")
cat("============================================\n\n")

# =============================================================================
# INSTRUCCIONES DE DESCARGA
# =============================================================================

instructions <- tibble(
  Step = 1:8,
  Action = c(
    "Visitar el portal ICTD Government Revenue Dataset",
    "Navegar a la sección 'Download Data'",
    "Seleccionar 'GRD 2024' (versión más reciente)",
    "Descargar el archivo completo en formato CSV o Excel",
    "Buscar variables: 'Direct taxes (% of GDP)' y 'Indirect taxes (% of GDP)'",
    "Alternativa: Usar 'Tax revenue by category' y calcular ratio",
    "Guardar archivo como: data/input/SCR/ICTD_GRD_fiscal_progressivity.csv",
    "Ejecutar script 04_process_ictd.R para procesar"
  ),
  URL_Details = c(
    "https://www.wider.unu.edu/project/government-revenue-dataset",
    "https://www.wider.unu.edu/database/government-revenue-dataset",
    "Última versión disponible",
    "",
    "Variables clave para progresividad",
    "",
    "Nombre exacto del archivo",
    "Script de procesamiento automático"
  ),
  Notes = c(
    "Portal ICTD/UNU-WIDER",
    "Datos de libre acceso",
    "GRD 2024 cubre hasta ~2021",
    "Formato CSV preferido",
    "Direct/Indirect ratio mide progresividad",
    "Mayor direct/indirect = más progresivo",
    "En carpeta SCR",
    "Procesamiento y normalización"
  )
)

# Guardar instrucciones
write_csv(instructions, "data/input/SCR/INSTRUCTIONS_ICTD_GRD_DOWNLOAD.csv")

cat("✓ Instrucciones guardadas en:\n")
cat("  data/input/SCR/INSTRUCTIONS_ICTD_GRD_DOWNLOAD.csv\n\n")

# Imprimir instrucciones
cat("PASOS A SEGUIR:\n")
cat("===============\n\n")
for (i in 1:nrow(instructions)) {
  cat(sprintf("%d. %s\n", instructions$Step[i], instructions$Action[i]))
  if (instructions$URL_Details[i] != "") {
    cat(sprintf("   → %s\n", instructions$URL_Details[i]))
  }
  if (instructions$Notes[i] != "") {
    cat(sprintf("   ℹ %s\n", instructions$Notes[i]))
  }
  cat("\n")
}

# =============================================================================
# PLANTILLA DE DATOS
# =============================================================================

cat("\nCREANDO PLANTILLA DE DATOS...\n")
cat("================================\n\n")

# Variables de interés en GRD
grd_variables <- tribble(
  ~Variable_Code, ~Variable_Name, ~Uso_en_SCR,
  "tax_dir_gd", "Direct taxes (% of GDP)", "Numerador progresividad",
  "tax_ind_gd", "Indirect taxes (% of GDP)", "Denominador progresividad",
  "tax_income_gd", "Income taxes (% of GDP)", "Alternativa progresividad",
  "tax_corp_gd", "Corporate taxes (% of GDP)", "Complemento",
  "tax_goods_gd", "Taxes on goods/services (% of GDP)", "Regresividad",
  "tax_trade_gd", "Trade taxes (% of GDP)", "Regresividad",
  "tax_tot_gd", "Total tax revenue (% of GDP)", "Control/contexto"
)

write_csv(grd_variables, "data/input/SCR/INFO_ICTD_VARIABLES.csv")

cat("✓ Variables de interés documentadas\n\n")

# Crear plantilla con estructura esperada
template <- tibble(
  Country = character(),
  ISO3 = character(),
  Year = numeric(),
  tax_dir_gd = numeric(),
  tax_ind_gd = numeric(),
  tax_income_gd = numeric(),
  tax_corp_gd = numeric(),
  tax_goods_gd = numeric(),
  tax_tot_gd = numeric()
)

# Guardar plantilla
write_csv(template, "data/input/SCR/TEMPLATE_ICTD_GRD.csv")

cat("✓ Plantilla creada: data/input/SCR/TEMPLATE_ICTD_GRD.csv\n\n")

# =============================================================================
# INFORMACIÓN ADICIONAL
# =============================================================================

cat("INFORMACIÓN SOBRE EL INDICADOR:\n")
cat("================================\n\n")

indicator_info <- tribble(
  ~Aspect, ~Details,
  "Nombre", "Fiscal Progressivity Ratio",
  "Fuente", "ICTD Government Revenue Dataset (GRD)",
  "Cálculo", "Ratio = Direct taxes / (Direct + Indirect taxes)",
  "Alternativa", "Ratio = (Income + Corporate) / (Goods + Trade taxes)",
  "Definición", "Proporción de ingresos fiscales de impuestos progresivos vs regresivos",
  "Uso en SCR", "Proxy de orientación redistributiva del estado",
  "Orientación", "Mayor ratio = Mayor orientación hacia intereses colectivos",
  "Normalización", "Ratio natural [0-1], no requiere normalización adicional",
  "Cobertura esperada", "~190 países, 1990-2021",
  "Calidad", "Alta para países OCDE, variable para países en desarrollo"
)

write_csv(indicator_info, "data/input/SCR/INFO_ICTD_INDICATOR.csv")

cat("Indicador objetivo:\n")
cat("  → Fiscal Progressivity = Direct_tax / (Direct_tax + Indirect_tax)\n\n")

cat("Interpretación:\n")
cat("  → Ratio > 0.6: Sistema fiscal progresivo (países nórdicos)\n")
cat("  → Ratio 0.4-0.6: Moderadamente progresivo (OCDE promedio)\n")
cat("  → Ratio < 0.4: Regresivo (dependencia de impuestos indirectos)\n\n")

cat("Países prioritarios en nuestra muestra:\n")
priority_countries <- c(
  "China", "Brazil", "India", "Russia", "South Africa",
  "Mexico", "Indonesia", "Vietnam", "Thailand", "Malaysia",
  "Argentina", "Colombia", "Chile", "Peru", "Philippines",
  "United States", "Germany", "United Kingdom", "France", "Japan"
)
cat(sprintf("  → %s\n", paste(priority_countries, collapse = ", ")))

cat("\n============================================\n")
cat("NOTA IMPORTANTE:\n")
cat("============================================\n")
cat("El ICTD GRD es de acceso público y descarga directa\n")
cat("No requiere registro ni API key\n")
cat("Archivo completo ~15-20 MB en CSV\n")
cat("============================================\n\n")

cat("PRÓXIMO PASO:\n")
cat("============================================\n")
cat("1. Descargar datos siguiendo instrucciones\n")
cat("2. Guardar como: data/input/SCR/ICTD_GRD_fiscal_progressivity.csv\n")
cat("3. Ejecutar: Rscript scripts/00_data_extraction/SCR/04_process_ictd.R\n")
cat("============================================\n")
