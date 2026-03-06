# ===================================================================
# CONFIGURACIÓN PRINCIPAL - SISTEMA SDI LÓPEZ (2025)
# ===================================================================
# Arquitectura: Multi-Agente + Control Sistemático
# Metodología: Six-Dimensional Framework con PCA
# Período: 1995-2023 | 42 Países

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  SISTEMA SDI LÓPEZ (2025) - CONFIGURACIÓN PRINCIPAL           ║\n")
cat("║  Synthetic Dependency Index - Six-Dimensional Framework       ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# ===================================================================
# CONFIGURACIÓN DE DIRECTORIOS
# ===================================================================

CONFIG <- list(

  # Directorios principales
  DIR_BASE = getwd(),
  DIR_SETUP = file.path(getwd(), "00_setup"),
  DIR_DATA = file.path(getwd(), "01_data"),
  DIR_SCRIPTS = file.path(getwd(), "02_scripts"),
  DIR_OUTPUTS = file.path(getwd(), "03_outputs"),
  DIR_DOCS = file.path(getwd(), "04_documentation"),
  DIR_TESTS = file.path(getwd(), "05_tests"),

  # Subdirectorios de datos
  DIR_DATA_RAW = file.path(getwd(), "01_data/raw"),
  DIR_DATA_PROCESSED = file.path(getwd(), "01_data/processed"),
  DIR_DATA_METADATA = file.path(getwd(), "01_data/metadata"),

  # Subdirectorios de outputs
  DIR_OUTPUTS_DATA = file.path(getwd(), "03_outputs/data"),
  DIR_OUTPUTS_REPORTS = file.path(getwd(), "03_outputs/reports"),
  DIR_OUTPUTS_PLOTS = file.path(getwd(), "03_outputs/plots"),
  DIR_OUTPUTS_VALIDATION = file.path(getwd(), "03_outputs/validation"),

  # Archivos de datos principales
  FILE_MACRODATABASE = "MACRODATABASE_V4_con_EWN.csv",
  FILE_COUNTRY_MAPPING = "COMPATIBILIDAD_42_PAISES_3DIGITOS_FINAL.csv",
  FILE_PRODUCT_CODES = "product_codes_HS92_V202501.csv",

  # Configuración de análisis
  ANALYSIS = list(
    year_start = 1995,
    year_end = 2023,
    n_countries = 42,
    n_dimensions = 6,
    normalization_method = "percentile_5_95",
    weighting_method = "gdp_inverse",
    aggregation_method = "pca_first_component"
  ),

  # Códigos HS92 de bienes de capital (84-90, 6 dígitos)
  HS92_CAPITAL_GOODS = list(
    chapters = c("84", "85", "86", "87", "88", "89", "90"),
    description = "Machinery, electrical equipment, vehicles, precision instruments"
  ),

  # Dimensiones SDI
  DIMENSIONS = list(
    CD = list(
      name = "Commercial Dependency",
      components = 5,
      variables = c("share_primary", "share_high_tech", "vax_in",
                   "dfd_fva", "capital_imports")
    ),
    FD = list(
      name = "Financial Dependency",
      components = 4,
      variables = c("fdi_liabilities", "portfolio_liabilities",
                   "debt_liabilities", "exchange_volatility")
    ),
    PD = list(
      name = "Productive Dependency",
      components = 4,
      variables = c("unit_labor_costs", "productivity",
                   "wage_share", "investment_rate")
    ),
    TD = list(
      name = "Technological Dependency",
      components = 2,
      variables = c("sectoral_bias", "gvc_backward")
    ),
    ND = list(
      name = "Network Dependency",
      components = 2,
      variables = c("degree_asymmetry", "betweenness_centrality")
    ),
    DD = list(
      name = "Distributive Dependency",
      components = 3,
      variables = c("surplus_rate", "wage_compression", "value_capture")
    )
  ),

  # Validación teórica
  VALIDATION = list(
    sdi_range = c(0, 1),
    usa_max_sdi = 0.4,
    china_sdi_range = c(0.3, 0.6),
    periphery_min_sdi = 0.5
  ),

  # Países clave para análisis
  KEY_COUNTRIES = list(
    core = c("United States", "Germany", "Japan", "United Kingdom", "France"),
    semi_periphery = c("China", "South Korea", "Brazil", "Russia", "India"),
    periphery = c("Argentina", "Chile", "Colombia", "Mexico", "South Africa")
  ),

  # Configuración de visualizaciones
  VIZ = list(
    theme = "minimal",
    color_palette = c("#8B0000", "#DC143C", "#FF6347", "#32CD32", "#228B22", "#006400"),
    resolution_dpi = 300,
    format = c("png", "pdf", "svg"),
    font_family = "sans"
  )
)

# ===================================================================
# VERIFICAR Y CREAR DIRECTORIOS
# ===================================================================

cat("📁 Verificando estructura de directorios...\n")

create_dir_if_missing <- function(dir_path) {
  if (!dir.exists(dir_path)) {
    dir.create(dir_path, recursive = TRUE)
    cat(sprintf("   ✅ Creado: %s\n", basename(dir_path)))
  } else {
    cat(sprintf("   ✓ Existe: %s\n", basename(dir_path)))
  }
}

# Crear directorios principales
create_dir_if_missing(CONFIG$DIR_DATA_RAW)
create_dir_if_missing(CONFIG$DIR_DATA_PROCESSED)
create_dir_if_missing(CONFIG$DIR_DATA_METADATA)
create_dir_if_missing(CONFIG$DIR_OUTPUTS_DATA)
create_dir_if_missing(CONFIG$DIR_OUTPUTS_REPORTS)
create_dir_if_missing(CONFIG$DIR_OUTPUTS_PLOTS)
create_dir_if_missing(CONFIG$DIR_OUTPUTS_VALIDATION)

# ===================================================================
# INSTALACIÓN DE PAQUETES NECESARIOS
# ===================================================================

cat("\n📦 Verificando paquetes R necesarios...\n")

required_packages <- c(
  # Manipulación de datos
  "dplyr", "tidyr", "readr", "readxl", "writexl",

  # Análisis estadístico
  "psych", "corrplot", "FactoMineR", "factoextra",

  # Series temporales
  "zoo", "xts", "forecast",

  # Análisis de redes
  "igraph", "network", "sna",

  # Visualizaciones básicas
  "ggplot2", "scales", "RColorBrewer", "viridis",

  # Visualizaciones avanzadas
  "plotly", "leaflet", "networkD3", "DT",

  # Dashboards interactivos
  "shiny", "shinydashboard", "flexdashboard",

  # Reportes y documentación
  "rmarkdown", "knitr", "kableExtra",

  # Utilidades
  "yaml", "jsonlite", "stringr", "lubridate"
)

# Función para instalar paquetes faltantes
install_if_missing <- function(packages) {
  # Check if utils package is available (needed for installed.packages)
  if (!requireNamespace("utils", quietly = TRUE)) {
    cat("⚠️  Cannot check installed packages in this environment\n")
    return(invisible(NULL))
  }

  # Get installed packages safely
  installed_pkgs <- tryCatch({
    utils::installed.packages()[, "Package"]
  }, error = function(e) {
    character(0)
  })

  new_packages <- packages[!(packages %in% installed_pkgs)]

  if (length(new_packages) > 0) {
    cat(sprintf("\n⚙️  Instalando %d paquetes faltantes...\n", length(new_packages)))
    for (pkg in new_packages) {
      cat(sprintf("   Installing: %s\n", pkg))
      tryCatch({
        utils::install.packages(pkg, repos = "https://cran.rstudio.com/", quiet = TRUE)
      }, error = function(e) {
        cat(sprintf("   ⚠️  Could not install: %s\n", pkg))
      })
    }
    cat("✅ Paquetes instalados exitosamente\n")
  } else {
    cat("✅ Todos los paquetes ya están instalados\n")
  }
}

# Instalar paquetes faltantes
install_if_missing(required_packages)

# Cargar paquetes principales
suppressPackageStartupMessages({
  library(dplyr)
  library(ggplot2)
  library(readr)
})

cat("✅ Paquetes principales cargados\n")

# ===================================================================
# VERIFICAR ARCHIVOS DE DATOS
# ===================================================================

cat("\n📊 Verificando archivos de datos principales...\n")

check_file <- function(filename, dir_path) {
  file_path <- file.path(dir_path, filename)
  if (file.exists(file_path)) {
    file_size <- file.size(file_path) / (1024^2)  # MB
    cat(sprintf("   ✅ %s (%.1f MB)\n", filename, file_size))
    return(TRUE)
  } else {
    cat(sprintf("   ❌ %s - NO ENCONTRADO\n", filename))
    return(FALSE)
  }
}

# Verificar archivos principales
check_file(CONFIG$FILE_MACRODATABASE, CONFIG$DIR_DATA_RAW)
check_file(CONFIG$FILE_COUNTRY_MAPPING, CONFIG$DIR_DATA_RAW)
check_file(CONFIG$FILE_PRODUCT_CODES, CONFIG$DIR_DATA_RAW)

# Verificar archivos BACI
cat("\n📦 Verificando archivos BACI (1996-2023)...\n")
baci_years <- 1996:2023
baci_available <- 0

for (year in baci_years) {
  filename <- sprintf("BACI_HS92_Y%d_V202501.csv", year)
  if (check_file(filename, CONFIG$DIR_DATA_RAW)) {
    baci_available <- baci_available + 1
  }
}

cat(sprintf("\n✅ Archivos BACI disponibles: %d/%d años\n",
            baci_available, length(baci_years)))

# ===================================================================
# FUNCIONES AUXILIARES GLOBALES
# ===================================================================

cat("\n🔧 Cargando funciones auxiliares globales...\n")

# Función de normalización percentiles 5-95
normalize_percentile <- function(x, p_low = 0.05, p_high = 0.95) {
  if (all(is.na(x))) return(x)

  p5 <- quantile(x, p_low, na.rm = TRUE)
  p95 <- quantile(x, p_high, na.rm = TRUE)

  if (p95 - p5 == 0) return(rep(0.5, length(x)))

  normalized <- (x - p5) / (p95 - p5)
  return(pmax(0, pmin(1, normalized)))
}

# Función para convertir string a numeric de forma robusta
convert_to_numeric <- function(x) {
  if (is.numeric(x)) return(x)

  # Eliminar espacios, reemplazar comas por puntos
  x_clean <- gsub(",", ".", gsub("\\s", "", as.character(x)))

  # Convertir a numérico
  return(suppressWarnings(as.numeric(x_clean)))
}

# Función para calcular estadísticas descriptivas
describe_variable <- function(x, var_name = "Variable") {
  data.frame(
    variable = var_name,
    n = sum(!is.na(x)),
    n_missing = sum(is.na(x)),
    mean = mean(x, na.rm = TRUE),
    median = median(x, na.rm = TRUE),
    sd = sd(x, na.rm = TRUE),
    min = min(x, na.rm = TRUE),
    max = max(x, na.rm = TRUE),
    p5 = quantile(x, 0.05, na.rm = TRUE),
    p95 = quantile(x, 0.95, na.rm = TRUE)
  )
}

# Función para logging con timestamp
log_message <- function(message, level = "INFO") {
  timestamp <- format(Sys.time(), "%Y-%m-%d %H:%M:%S")
  cat(sprintf("[%s] [%s] %s\n", timestamp, level, message))
}

cat("✅ Funciones auxiliares cargadas\n")

# ===================================================================
# EXPORTAR CONFIGURACIÓN
# ===================================================================

# Guardar configuración en formato YAML
if (!require(yaml, quietly = TRUE)) install.packages("yaml")
library(yaml)

config_file <- file.path(CONFIG$DIR_SETUP, "config.yaml")
write_yaml(CONFIG, config_file)

cat(sprintf("\n💾 Configuración guardada: %s\n", basename(config_file)))

# ===================================================================
# RESUMEN DE CONFIGURACIÓN
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  RESUMEN DE CONFIGURACIÓN                                      ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

cat(sprintf("📂 Directorio base:        %s\n", CONFIG$DIR_BASE))
cat(sprintf("📊 Período de análisis:    %d - %d\n",
            CONFIG$ANALYSIS$year_start, CONFIG$ANALYSIS$year_end))
cat(sprintf("🌍 Número de países:       %d\n", CONFIG$ANALYSIS$n_countries))
cat(sprintf("📐 Dimensiones SDI:        %d\n", CONFIG$ANALYSIS$n_dimensions))
cat(sprintf("📦 Paquetes instalados:    %d\n", length(required_packages)))
cat(sprintf("📁 Archivos BACI:          %d años disponibles\n", baci_available))

cat("\n✅ CONFIGURACIÓN COMPLETADA EXITOSAMENTE\n\n")

cat("🚀 Siguiente paso: Ejecutar agentes especializados\n")
cat("   - Agent Data Manager:      02_scripts/paso_01_macrodatabase/\n")
cat("   - Agent Capital Imports:   02_scripts/paso_02_capital_imports/\n")
cat("   - Agent Equations:         02_scripts/paso_05_dimensiones/\n")
cat("   - Agent Validation:        02_scripts/paso_07_validacion/\n")
cat("   - Agent Visualization:     02_scripts/paso_08_visualizaciones/\n\n")
