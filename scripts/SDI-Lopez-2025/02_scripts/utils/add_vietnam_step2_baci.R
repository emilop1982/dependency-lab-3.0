# ===================================================================
# AGREGAR VIETNAM AL SDI - PASO 2: DATOS BACI
# ===================================================================
# Extrae datos de comercio de Vietnam de archivos BACI existentes
# Código Vietnam: 704
# Calcula: X, M por producto, Share_Prim, Share_High, etc.
# Periodo: 1996-2023
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║          AGREGAR VIETNAM - PASO 2: DATOS BACI                 ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# Cargar paquetes
library(dplyr)
library(tidyr)
library(readr)

# ===================================================================
# CONFIGURACIÓN
# ===================================================================

VIETNAM_CODE <- 704
YEARS <- 1996:2023
DATA_DIR <- "01_data/raw"

# Clasificación tecnológica según LALL (2000)
# Basado en códigos HS92 a 2 dígitos

tech_classification <- list(
  primary = c("01", "02", "03", "04", "05", "06", "07", "08", "09", "10",
              "11", "12", "13", "14", "15", "16", "17", "18", "19", "20",
              "21", "22", "23", "24", "25", "26", "27", "28", "29"),

  resource_based = c("25", "26", "27", "28", "29", "35", "36", "37",
                     "38", "39", "40", "41", "42", "43", "44", "45",
                     "46", "47", "48", "49"),

  low_tech = c("50", "51", "52", "53", "54", "55", "56", "57", "58",
               "59", "60", "61", "62", "63", "64", "65", "66", "67",
               "68", "69", "70", "71", "94", "95", "96"),

  medium_tech = c("72", "73", "74", "75", "76", "78", "79", "80",
                  "81", "82", "83", "89", "91", "92", "93"),

  high_tech = c("84", "85", "86", "87", "88", "90")
)

cat(sprintf("🔧 Configuración:\n"))
cat(sprintf("   Código Vietnam: %d\n", VIETNAM_CODE))
cat(sprintf("   Años a procesar: %d-%d\n", min(YEARS), max(YEARS)))
cat(sprintf("   Directorio datos: %s\n\n", DATA_DIR))

# ===================================================================
# FUNCIÓN: CLASIFICAR PRODUCTOS POR TECNOLOGÍA
# ===================================================================

classify_product <- function(hs_code) {
  # Extraer primeros 2 dígitos
  hs2 <- substr(sprintf("%06d", hs_code), 1, 2)

  if (hs2 %in% tech_classification$high_tech) {
    return("High")
  } else if (hs2 %in% tech_classification$medium_tech) {
    return("MedHigh")
  } else if (hs2 %in% tech_classification$low_tech) {
    return("Low")
  } else if (hs2 %in% tech_classification$resource_based) {
    return("BRes")
  } else if (hs2 %in% tech_classification$primary) {
    return("Prim")
  } else {
    return("Other")
  }
}

# ===================================================================
# PROCESAR ARCHIVOS BACI AÑO POR AÑO
# ===================================================================

vietnam_trade_data <- list()

for (year in YEARS) {

  cat(sprintf("📅 Procesando año %d...", year))

  baci_file <- file.path(DATA_DIR, sprintf("BACI_HS92_Y%d_V202501.csv", year))

  if (!file.exists(baci_file)) {
    cat(sprintf(" ❌ Archivo no encontrado\n"))
    next
  }

  # Leer archivo BACI
  # Estructura esperada: t,i,j,k,v,q
  # t=año, i=exportador, j=importador, k=producto HS92, v=valor (miles USD), q=cantidad

  tryCatch({
    baci_data <- read_csv(baci_file,
                          col_types = cols(
                            t = col_integer(),
                            i = col_integer(),
                            j = col_integer(),
                            k = col_integer(),
                            v = col_double(),
                            q = col_double()
                          ),
                          show_col_types = FALSE)

    # Filtrar solo flujos donde Vietnam es exportador o importador
    vietnam_flows <- baci_data %>%
      filter(i == VIETNAM_CODE | j == VIETNAM_CODE)

    if (nrow(vietnam_flows) == 0) {
      cat(" ⚠️  Sin datos\n")
      next
    }

    # Separar exportaciones e importaciones
    exports <- vietnam_flows %>%
      filter(i == VIETNAM_CODE) %>%
      select(partner = j, product = k, value = v, quantity = q) %>%
      mutate(flow = "export")

    imports <- vietnam_flows %>%
      filter(j == VIETNAM_CODE) %>%
      select(partner = i, product = k, value = v, quantity = q) %>%
      mutate(flow = "import")

    # Clasificar por tecnología
    exports <- exports %>%
      mutate(tech_class = sapply(product, classify_product))

    imports <- imports %>%
      mutate(tech_class = sapply(product, classify_product))

    # Agregar exportaciones por tecnología
    exports_by_tech <- exports %>%
      group_by(tech_class) %>%
      summarise(value = sum(value, na.rm = TRUE) * 1000) %>%  # Convertir a USD
      ungroup()

    # Agregar importaciones por tecnología
    imports_by_tech <- imports %>%
      group_by(tech_class) %>%
      summarise(value = sum(value, na.rm = TRUE) * 1000) %>%
      ungroup()

    # Calcular totales
    total_exports <- sum(exports$value, na.rm = TRUE) * 1000
    total_imports <- sum(imports$value, na.rm = TRUE) * 1000

    # Calcular shares
    export_shares <- exports_by_tech %>%
      mutate(share = value / total_exports) %>%
      select(tech_class, share)

    # Calcular métricas de red (grado)
    n_export_partners <- length(unique(exports$partner))
    n_import_partners <- length(unique(imports$partner))

    # Guardar resultado del año
    vietnam_trade_data[[as.character(year)]] <- data.frame(
      year = year,
      X_baci = total_exports,
      M_baci = total_imports,
      Expo_Prim = exports_by_tech$value[exports_by_tech$tech_class == "Prim"][1],
      Expo_BRes = exports_by_tech$value[exports_by_tech$tech_class == "BRes"][1],
      Expo_Low = exports_by_tech$value[exports_by_tech$tech_class == "Low"][1],
      Expo_MedHigh = exports_by_tech$value[exports_by_tech$tech_class == "MedHigh"][1],
      Expo_High = exports_by_tech$value[exports_by_tech$tech_class == "High"][1],
      Share_Prim = export_shares$share[export_shares$tech_class == "Prim"][1],
      Share_BRes = export_shares$share[export_shares$tech_class == "BRes"][1],
      Share_Low = export_shares$share[export_shares$tech_class == "Low"][1],
      Share_MedHigh = export_shares$share[export_shares$tech_class == "MedHigh"][1],
      Share_High = export_shares$share[export_shares$tech_class == "High"][1],
      degree_out = n_export_partners,
      degree_in = n_import_partners,
      weighted_out = total_exports,
      weighted_in = total_imports
    )

    cat(sprintf(" ✅ X=%.2fB, M=%.2fB, Partners=%d/%d\n",
                total_exports/1e9, total_imports/1e9,
                n_export_partners, n_import_partners))

  }, error = function(e) {
    cat(sprintf(" ❌ Error: %s\n", e$message))
  })
}

# ===================================================================
# CONSOLIDAR DATOS
# ===================================================================

if (length(vietnam_trade_data) == 0) {
  stop("❌ Error: No se pudo procesar ningún año de BACI")
}

vietnam_baci <- bind_rows(vietnam_trade_data)

# Reemplazar NA con 0 en valores
vietnam_baci <- vietnam_baci %>%
  mutate(across(starts_with("Expo_"), ~replace_na(.x, 0))) %>%
  mutate(across(starts_with("Share_"), ~replace_na(.x, 0)))

cat(sprintf("\n✅ Datos BACI consolidados: %d años\n", nrow(vietnam_baci)))

# ===================================================================
# GUARDAR DATOS
# ===================================================================

output_dir <- "01_data/processed"
if (!dir.exists(output_dir)) dir.create(output_dir, recursive = TRUE)

output_file <- file.path(output_dir, "vietnam_baci_data.csv")
write.csv(vietnam_baci, output_file, row.names = FALSE)

cat(sprintf("✅ Datos guardados en: %s\n\n", output_file))

# ===================================================================
# RESUMEN
# ===================================================================

cat("📊 RESUMEN DE DATOS BACI:\n")
cat("════════════════════════════════════════════════════════════════\n\n")

summary_stats <- vietnam_baci %>%
  summarise(
    years = n(),
    avg_exports_bn = mean(X_baci, na.rm = TRUE) / 1e9,
    avg_imports_bn = mean(M_baci, na.rm = TRUE) / 1e9,
    avg_share_prim = mean(Share_Prim, na.rm = TRUE),
    avg_share_high = mean(Share_High, na.rm = TRUE),
    avg_partners_out = mean(degree_out, na.rm = TRUE),
    avg_partners_in = mean(degree_in, na.rm = TRUE)
  )

cat(sprintf("  Años procesados: %d\n", summary_stats$years))
cat(sprintf("  Exportaciones promedio: $%.1fB\n", summary_stats$avg_exports_bn))
cat(sprintf("  Importaciones promedio: $%.1fB\n", summary_stats$avg_imports_bn))
cat(sprintf("  Share productos primarios: %.1f%%\n", summary_stats$avg_share_prim * 100))
cat(sprintf("  Share alta tecnología: %.1f%%\n", summary_stats$avg_share_high * 100))
cat(sprintf("  Partners exportación: %.0f\n", summary_stats$avg_partners_out))
cat(sprintf("  Partners importación: %.0f\n", summary_stats$avg_partners_in))

cat("\n════════════════════════════════════════════════════════════════\n")
cat("✅ PASO 2 COMPLETADO\n")
cat("\nPróximo paso:\n")
cat("  3. Ejecutar: add_vietnam_step3_integrate.R (integrar todo)\n")
cat("════════════════════════════════════════════════════════════════\n\n")

# Retornar datos
vietnam_baci
