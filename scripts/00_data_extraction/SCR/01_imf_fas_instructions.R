################################################################################
# 01_imf_fas_instructions.R
# Genera instrucciones para descarga manual del IMF Financial Access Survey
# Para SCR: % de activos bancarios en manos públicas
# Dependency Lab 3.0
################################################################################

library(tidyverse)

# Crear directorios
dir.create("data/input/SCR", recursive = TRUE, showWarnings = FALSE)
dir.create("data/processed/SCR", recursive = TRUE, showWarnings = FALSE)

cat("============================================\n")
cat("IMF FINANCIAL ACCESS SURVEY (FAS)\n")
cat("INSTRUCCIONES DE DESCARGA MANUAL\n")
cat("============================================\n\n")

# =============================================================================
# INSTRUCCIONES DE DESCARGA
# =============================================================================

instructions <- tibble(
  Step = 1:8,
  Action = c(
    "Visitar el portal de datos del IMF Financial Access Survey",
    "Seleccionar indicador: 'Commercial bank branches per 100,000 adults' O 'Percentage of government-owned banks'",
    "Alternativa: Usar 'Assets held by government-owned banks (% of total bank assets)'",
    "Seleccionar todos los países disponibles",
    "Seleccionar período: 2000-2023",
    "Descargar en formato CSV",
    "Guardar archivo como: data/input/SCR/IMF_FAS_public_banking.csv",
    "Ejecutar script 02_process_imf_fas.R para procesar"
  ),
  URL_Details = c(
    "https://data.imf.org/?sk=E5DCAB7E-A5CA-4892-A6EA-598B5463A34C",
    "En la interfaz web del FAS",
    "O buscar en IMF Data Portal > Financial Sector",
    "",
    "",
    "Click en 'Export' > CSV",
    "",
    ""
  ),
  Notes = c(
    "Portal principal de FAS",
    "Indicador primario para SCR",
    "Si no disponible, usar proxies",
    "Especialmente países en nuestra muestra",
    "Máxima cobertura temporal",
    "Formato estándar IMF",
    "Nombre exacto del archivo",
    "Script de procesamiento automático"
  )
)

# Guardar instrucciones
write_csv(instructions, "data/input/SCR/INSTRUCTIONS_IMF_FAS_DOWNLOAD.csv")

cat("✓ Instrucciones guardadas en:\n")
cat("  data/input/SCR/INSTRUCTIONS_IMF_FAS_DOWNLOAD.csv\n\n")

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

# Crear plantilla con estructura esperada
template <- tibble(
  Country = character(),
  CountryCode = character(),
  IndicatorName = character(),
  IndicatorCode = character(),
  Year = numeric(),
  Value = numeric()
)

# Guardar plantilla
write_csv(template, "data/input/SCR/TEMPLATE_IMF_FAS.csv")

cat("✓ Plantilla creada: data/input/SCR/TEMPLATE_IMF_FAS.csv\n\n")

# =============================================================================
# INFORMACIÓN ADICIONAL
# =============================================================================

cat("INFORMACIÓN SOBRE EL INDICADOR:\n")
cat("================================\n\n")

indicator_info <- tribble(
  ~Aspect, ~Details,
  "Nombre", "Government-owned bank assets (% of total bank assets)",
  "Fuente", "IMF Financial Access Survey (FAS)",
  "Definición", "Percentage of commercial banking assets held by majority government-owned institutions",
  "Uso en SCR", "Proxy de orientación pro-estatal vs pro-mercado en sistema financiero",
  "Orientación", "Mayor % = Mayor orientación hacia intereses colectivos",
  "Normalización", "Ya está en % (0-100), normalizar a 0-1",
  "Cobertura esperada", "~120 países, 2004-2020",
  "Alternativas", "Si no disponible: usar public credit institutions, development banks"
)

write_csv(indicator_info, "data/input/SCR/INFO_IMF_FAS_INDICATOR.csv")

cat("Indicador objetivo:\n")
cat("  → Government-owned bank assets (% of total)\n\n")

cat("Países prioritarios en nuestra muestra:\n")
priority_countries <- c(
  "China", "Brazil", "India", "Russia", "South Africa",
  "Mexico", "Indonesia", "Vietnam", "Thailand", "Malaysia",
  "Argentina", "Colombia", "Chile", "Peru", "Philippines",
  "United States", "Germany", "United Kingdom", "France", "Japan"
)
cat(sprintf("  → %s\n", paste(priority_countries, collapse = ", ")))

cat("\n============================================\n")
cat("PRÓXIMO PASO:\n")
cat("============================================\n")
cat("1. Descargar datos manualmente siguiendo instrucciones\n")
cat("2. Guardar como: data/input/SCR/IMF_FAS_public_banking.csv\n")
cat("3. Ejecutar: Rscript scripts/00_data_extraction/SCR/02_process_imf_fas.R\n")
cat("============================================\n")
