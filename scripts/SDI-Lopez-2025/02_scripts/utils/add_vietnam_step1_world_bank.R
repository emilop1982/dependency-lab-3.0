# ===================================================================
# AGREGAR VIETNAM AL SDI - PASO 1: DATOS BANCO MUNDIAL
# ===================================================================
# Descarga datos macroeconómicos de Vietnam del Banco Mundial
# Variables: Y, C, I, G, X, M, Population, etc.
# Periodo: 1980-2023
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║         AGREGAR VIETNAM - PASO 1: BANCO MUNDIAL               ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# Instalar/cargar paquetes necesarios
if (!require("wbstats")) install.packages("wbstats")
if (!require("dplyr")) install.packages("dplyr")
if (!require("tidyr")) install.packages("tidyr")

library(wbstats)
library(dplyr)
library(tidyr)

# ===================================================================
# INDICADORES DEL BANCO MUNDIAL NECESARIOS
# ===================================================================

# Mapeo de variables SDI → Indicadores WB
wb_indicators <- c(
  # Cuentas Nacionales
  "NY.GDP.MKTP.CD" = "Y",              # GDP (current US$)
  "NE.CON.TOTL.CD" = "C",              # Final consumption expenditure (current US$)
  "NE.GDI.TOTL.CD" = "GFK",            # Gross capital formation (current US$)
  "NE.EXP.GNFS.CD" = "X",              # Exports of goods and services (current US$)
  "NE.IMP.GNFS.CD" = "M",              # Imports of goods and services (current US$)

  # Empleo y Productividad
  "SP.POP.TOTL" = "L",                 # Population (proxy for labor force)
  "SL.TLF.TOTL.IN" = "L_force",        # Labor force, total

  # Tipo de cambio
  "PA.NUS.FCRF" = "XR",                # Official exchange rate (LCU per US$)

  # Finanzas
  "BX.KLT.DINV.WD.GD.ZS" = "FDI_pct",  # FDI, net inflows (% of GDP)
  "FI.RES.TOTL.CD" = "RSV",            # Total reserves (includes gold, current US$)

  # Deuda
  "DT.DOD.DECT.CD" = "DHC",            # External debt stocks, total (current US$)

  # Comercio
  "TX.VAL.MRCH.CD.WT" = "X_merch",     # Merchandise exports (current US$)
  "TM.VAL.MRCH.CD.WT" = "M_merch"      # Merchandise imports (current US$)
)

cat("📊 Descargando datos del Banco Mundial para Vietnam...\n")
cat(sprintf("   Variables a descargar: %d\n", length(wb_indicators)))
cat(sprintf("   Periodo: 1980-2023\n\n"))

# ===================================================================
# DESCARGAR DATOS
# ===================================================================

vietnam_wb <- wb_data(
  indicator = names(wb_indicators),
  country = "VNM",  # ISO3 code for Vietnam
  start_date = 1980,
  end_date = 2023,
  return_wide = TRUE
)

if (nrow(vietnam_wb) == 0) {
  stop("❌ Error: No se pudieron descargar datos de Vietnam")
}

cat(sprintf("✅ Datos descargados: %d observaciones\n", nrow(vietnam_wb)))

# ===================================================================
# RENOMBRAR Y LIMPIAR VARIABLES
# ===================================================================

cat("\n📝 Procesando variables...\n")

# Renombrar columnas según mapeo
vietnam_clean <- vietnam_wb %>%
  select(
    iso3c,
    date,
    country,
    all_of(names(wb_indicators))
  ) %>%
  rename(
    iso3 = iso3c,
    year = date,
    pais = country
  )

# Renombrar indicadores a nombres SDI
for (i in 1:length(wb_indicators)) {
  old_name <- names(wb_indicators)[i]
  new_name <- wb_indicators[i]

  if (old_name %in% names(vietnam_clean)) {
    names(vietnam_clean)[names(vietnam_clean) == old_name] <- new_name
  }
}

# ===================================================================
# CALCULAR VARIABLES DERIVADAS
# ===================================================================

cat("🔧 Calculando variables derivadas...\n")

vietnam_clean <- vietnam_clean %>%
  mutate(
    # Agregar identificadores
    id = 235,  # Nuevo ID para Vietnam
    id_orig = 43,  # Será el país 43
    id_r = 3,  # Región Asia (asumir)
    codigo_baci = 704,  # Código BACI de Vietnam

    # Wage share (proxy inicial, se refinará con más datos)
    WS = NA_real_,  # Será calculado después con datos de empleo

    # Productividad (GDP per worker) - proxy inicial
    PROD = ifelse(!is.na(Y) & !is.na(L), Y / L, NA_real_),

    # FDI en valores absolutos
    FDI = ifelse(!is.na(FDI_pct) & !is.na(Y), (FDI_pct/100) * Y, NA_real_),

    # Variables que se calcularán después
    W = NA_real_,
    WD = NA_character_,
    r = NA_real_,
    FIN1 = NA_real_,
    EX = NA_real_,
    AVERAGE_WAGE = NA_character_,
    ULC = NA_real_,
    RULC_US = NA_real_,
    RULC_CH = NA_real_,

    # Variables de comercio por tecnología (se calcularán con BACI)
    Expo_Prim = NA_character_,
    Expo_BRes = NA_character_,
    Expo_Low = NA_character_,
    Expo_MedHigh = NA_character_,
    Expo_High = NA_character_,
    Share_Prim = NA_real_,
    Share_BRes = NA_character_,
    Share_Low = NA_character_,
    Share_MedHigh = NA_character_,
    Share_High = NA_real_,

    # Variables de redes (se calcularán con BACI)
    degree_out = NA_integer_,
    degree_in = NA_integer_,
    weighted_out = NA_real_,
    weighted_in = NA_real_,
    betweenness = NA_real_,
    closeness = NA_real_,

    # Variables OECD-TiVA (se imputarán)
    DFD_FVA = NA_real_,
    EXGR_total = NA_real_,
    VAX_IN = NA_real_,
    EXGR_RIM = NA_real_,
    FFD_DVA = NA_real_,
    VALU = NA_real_,
    GVC_Backward_Index = NA_real_,

    # Variables TiVA sectoriales
    TTL_INT_FNL_Based.on.Resources = NA_real_,
    TTL_INT_FNL_High.Tech = NA_real_,
    TTL_INT_FNL_Low.Tech = NA_real_,
    TTL_INT_FNL_Medium.High.Tech = NA_real_,
    TTL_INT_FNL_Medium.Low.Tech = NA_real_,
    TTL_INT_FNL_Primary = NA_real_,
    TTL_INT_FNL_Services = NA_real_,
    VALU_Based.on.Resources = NA_real_,
    VALU_High.Tech = NA_real_,
    VALU_Low.Tech = NA_real_,
    VALU_Medium.High.Tech = NA_real_,
    VALU_Medium.Low.Tech = NA_real_,
    VALU_Primary = NA_real_,
    VALU_Services = NA_real_,

    # Variables EWN (External Wealth of Nations) - agregar después
    Portfolio.equity.assets = NA_real_,
    Portfolio.equity.liabilities = NA_real_,
    FDI.assets = NA_real_,
    FDI.liabilities = NA_real_,
    Debt.assets..portfolio.debt...other.investment. = NA_real_,
    Debt.liabilities..portfolio.debt...other.investment. = NA_real_,
    financial.derivatives..assets. = NA_real_,
    financial.derivatives..liabilities. = NA_real_,
    FX.Reserves.minus.gold = RSV,  # Usar reservas de WB
    Total.assets.excl..gold = NA_real_,

    # Clasificación estructural (temporal)
    grupo_structural = "Semiperiferia",
    is_periphery = 1,

    # Variables globales (se calcularán en integración)
    GLOBAL.Y = NA_character_,
    SH_GLOBAL.Y = NA_real_,
    SDI_US = NA_real_,
    ULC.US = NA_real_,
    ULC.CH = NA_real_
  )

# ===================================================================
# GUARDAR DATOS TEMPORALES
# ===================================================================

output_dir <- "01_data/processed"
if (!dir.exists(output_dir)) dir.create(output_dir, recursive = TRUE)

output_file <- file.path(output_dir, "vietnam_wb_data.csv")
write.csv(vietnam_clean, output_file, row.names = FALSE)

cat(sprintf("\n✅ Datos guardados en: %s\n", output_file))
cat(sprintf("   Años disponibles: %d - %d\n", min(vietnam_clean$year), max(vietnam_clean$year)))
cat(sprintf("   Observaciones: %d\n", nrow(vietnam_clean)))

# ===================================================================
# RESUMEN DE DISPONIBILIDAD
# ===================================================================

cat("\n📊 RESUMEN DE DISPONIBILIDAD DE DATOS:\n")
cat("════════════════════════════════════════════════════════════════\n\n")

key_vars <- c("Y", "C", "GFK", "X", "M", "L", "XR", "FDI", "RSV", "DHC")

for (var in key_vars) {
  if (var %in% names(vietnam_clean)) {
    n_available <- sum(!is.na(vietnam_clean[[var]]))
    pct_available <- round(100 * n_available / nrow(vietnam_clean), 1)

    if (pct_available >= 80) {
      cat(sprintf("✅ %-10s: %3d/%d obs (%.1f%%)\n", var, n_available, nrow(vietnam_clean), pct_available))
    } else if (pct_available >= 50) {
      cat(sprintf("⚠️  %-10s: %3d/%d obs (%.1f%%)\n", var, n_available, nrow(vietnam_clean), pct_available))
    } else {
      cat(sprintf("❌ %-10s: %3d/%d obs (%.1f%%)\n", var, n_available, nrow(vietnam_clean), pct_available))
    }
  }
}

cat("\n════════════════════════════════════════════════════════════════\n")
cat("✅ PASO 1 COMPLETADO\n")
cat("\nPróximos pasos:\n")
cat("  2. Ejecutar: add_vietnam_step2_baci.R (extraer datos comercio)\n")
cat("  3. Ejecutar: add_vietnam_step3_integrate.R (integrar en MACRODATABASE)\n")
cat("════════════════════════════════════════════════════════════════\n\n")

# Retornar datos para uso posterior
vietnam_clean
