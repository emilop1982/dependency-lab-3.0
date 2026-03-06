# ===================================================================
# AGREGAR VIETNAM AL SDI - PASO 3: INTEGRACIÓN
# ===================================================================
# Integra datos de Banco Mundial + BACI en MACRODATABASE
# Actualiza archivo de compatibilidad de países
# Genera MACRODATABASE_V4_con_EWN_VIETNAM.csv
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║        AGREGAR VIETNAM - PASO 3: INTEGRACIÓN FINAL            ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# Cargar paquetes
library(dplyr)
library(tidyr)
library(readr)

# ===================================================================
# CARGAR DATOS PROCESADOS
# ===================================================================

cat("📂 Cargando datos procesados...\n")

# Datos del Banco Mundial
vietnam_wb_file <- "01_data/processed/vietnam_wb_data.csv"
if (!file.exists(vietnam_wb_file)) {
  stop(paste("❌ Error: No se encuentra", vietnam_wb_file,
             "\n   Ejecuta primero: add_vietnam_step1_world_bank.R"))
}
vietnam_wb <- read_csv(vietnam_wb_file, show_col_types = FALSE)
cat(sprintf("✅ Banco Mundial: %d observaciones\n", nrow(vietnam_wb)))

# Datos de BACI
vietnam_baci_file <- "01_data/processed/vietnam_baci_data.csv"
if (!file.exists(vietnam_baci_file)) {
  stop(paste("❌ Error: No se encuentra", vietnam_baci_file,
             "\n   Ejecuta primero: add_vietnam_step2_baci.R"))
}
vietnam_baci <- read_csv(vietnam_baci_file, show_col_types = FALSE)
cat(sprintf("✅ BACI: %d observaciones\n", nrow(vietnam_baci)))

# MACRODATABASE original
macro_file <- "01_data/raw/MACRODATABASE_V4_con_EWN.csv"
if (!file.exists(macro_file)) {
  stop(paste("❌ Error: No se encuentra", macro_file))
}
macrodatabase <- read_csv(macro_file, show_col_types = FALSE)
cat(sprintf("✅ MACRODATABASE original: %d observaciones, %d países\n",
            nrow(macrodatabase), length(unique(macrodatabase$pais))))

# ===================================================================
# COMBINAR DATOS DE VIETNAM
# ===================================================================

cat("\n🔧 Combinando datos de Vietnam...\n")

# Merge WB + BACI por año
vietnam_combined <- vietnam_wb %>%
  left_join(vietnam_baci, by = "year") %>%
  mutate(
    # Usar datos BACI para X, M si están disponibles (más precisos)
    X = ifelse(!is.na(X_baci), X_baci, X),
    M = ifelse(!is.na(M_baci), M_baci, M),

    # Asegurar que iso3 sea "VNM"
    iso3 = "VNM",
    pais = "Vietnam"
  ) %>%
  select(-X_baci, -M_baci)  # Eliminar duplicados

cat(sprintf("✅ Datos combinados: %d años (%d-%d)\n",
            nrow(vietnam_combined),
            min(vietnam_combined$year),
            max(vietnam_combined$year)))

# ===================================================================
# AJUSTAR ESTRUCTURA A MACRODATABASE
# ===================================================================

cat("\n📋 Ajustando estructura de datos...\n")

# Obtener nombres de columnas de MACRODATABASE
macro_cols <- names(macrodatabase)

# Asegurar que Vietnam tenga todas las columnas
for (col in macro_cols) {
  if (!col %in% names(vietnam_combined)) {
    # Agregar columna faltante como NA
    vietnam_combined[[col]] <- NA

    # Intentar inferir tipo de datos
    col_type <- class(macrodatabase[[col]])[1]
    if (col_type == "numeric" || col_type == "double") {
      vietnam_combined[[col]] <- NA_real_
    } else if (col_type == "integer") {
      vietnam_combined[[col]] <- NA_integer_
    } else if (col_type == "character") {
      vietnam_combined[[col]] <- NA_character_
    }
  }
}

# Reordenar columnas según MACRODATABASE
vietnam_combined <- vietnam_combined %>%
  select(all_of(macro_cols))

cat(sprintf("✅ Estructura ajustada: %d columnas\n", ncol(vietnam_combined)))

# ===================================================================
# AGREGAR VIETNAM A MACRODATABASE
# ===================================================================

cat("\n➕ Agregando Vietnam a MACRODATABASE...\n")

# Combinar
macrodatabase_new <- bind_rows(macrodatabase, vietnam_combined) %>%
  arrange(pais, year)

cat(sprintf("✅ Nueva MACRODATABASE:\n"))
cat(sprintf("   Países: %d (antes: %d)\n",
            length(unique(macrodatabase_new$pais)),
            length(unique(macrodatabase$pais))))
cat(sprintf("   Observaciones: %d (antes: %d)\n",
            nrow(macrodatabase_new),
            nrow(macrodatabase)))

# ===================================================================
# GUARDAR NUEVA MACRODATABASE
# ===================================================================

cat("\n💾 Guardando nueva MACRODATABASE...\n")

# Backup de la original
backup_file <- "01_data/raw/MACRODATABASE_V4_con_EWN_BACKUP.csv"
if (!file.exists(backup_file)) {
  file.copy(macro_file, backup_file)
  cat(sprintf("✅ Backup creado: %s\n", backup_file))
}

# Guardar nueva versión
output_file <- "01_data/raw/MACRODATABASE_V5_con_VIETNAM.csv"
write.csv(macrodatabase_new, output_file, row.names = FALSE)
cat(sprintf("✅ Nueva MACRODATABASE guardada: %s\n", output_file))

# También sobrescribir la original (opcional, comentar si no quieres)
# write.csv(macrodatabase_new, macro_file, row.names = FALSE)
# cat(sprintf("✅ MACRODATABASE original actualizada\n"))

# ===================================================================
# ACTUALIZAR ARCHIVO DE COMPATIBILIDAD
# ===================================================================

cat("\n📝 Actualizando archivo de compatibilidad...\n")

compat_file <- "01_data/raw/COMPATIBILIDAD_42_PAISES_3DIGITOS_FINAL.csv"

if (file.exists(compat_file)) {
  compatibilidad <- read_csv(compat_file, show_col_types = FALSE)

  # Agregar Vietnam
  vietnam_entry <- data.frame(
    pais = "Vietnam",
    iso3 = "VNM",
    country_code = 704,
    country_name = "Vietnam",
    en_diccionario = TRUE,
    status = "✅ MAPEADO",
    tiene_datos_baci = TRUE,
    status_final = "✅ CONFIRMADO 3D"
  )

  # Verificar si ya existe
  if ("VNM" %in% compatibilidad$iso3) {
    cat("⚠️  Vietnam ya existe en archivo de compatibilidad\n")
  } else {
    compatibilidad_new <- bind_rows(compatibilidad, vietnam_entry) %>%
      arrange(pais)

    # Guardar
    output_compat <- "01_data/raw/COMPATIBILIDAD_43_PAISES_FINAL.csv"
    write.csv(compatibilidad_new, output_compat, row.names = FALSE)

    cat(sprintf("✅ Archivo actualizado: %s\n", output_compat))
    cat(sprintf("   Países: %d → %d\n",
                nrow(compatibilidad),
                nrow(compatibilidad_new)))
  }
} else {
  cat("⚠️  Archivo de compatibilidad no encontrado, saltando...\n")
}

# ===================================================================
# RESUMEN FINAL
# ===================================================================

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║                    INTEGRACIÓN COMPLETADA                      ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

cat("📊 RESUMEN:\n")
cat("════════════════════════════════════════════════════════════════\n\n")

vietnam_summary <- vietnam_combined %>%
  summarise(
    years = n(),
    year_start = min(year),
    year_end = max(year),
    obs_gdp = sum(!is.na(Y)),
    obs_exports = sum(!is.na(X)),
    obs_imports = sum(!is.na(M)),
    avg_gdp_bn = mean(Y, na.rm = TRUE) / 1e9,
    avg_exports_bn = mean(X, na.rm = TRUE) / 1e9,
    avg_share_high = mean(Share_High, na.rm = TRUE)
  )

cat(sprintf("🇻🇳 VIETNAM:\n"))
cat(sprintf("   Periodo: %d-%d (%d años)\n",
            vietnam_summary$year_start,
            vietnam_summary$year_end,
            vietnam_summary$years))
cat(sprintf("   Observaciones GDP: %d/%d\n",
            vietnam_summary$obs_gdp,
            vietnam_summary$years))
cat(sprintf("   Observaciones X: %d/%d\n",
            vietnam_summary$obs_exports,
            vietnam_summary$years))
cat(sprintf("   Observaciones M: %d/%d\n",
            vietnam_summary$obs_imports,
            vietnam_summary$years))
cat(sprintf("   GDP promedio: $%.1f B\n", vietnam_summary$avg_gdp_bn))
cat(sprintf("   Exportaciones promedio: $%.1f B\n", vietnam_summary$avg_exports_bn))
cat(sprintf("   Share alta tecnología: %.1f%%\n", vietnam_summary$avg_share_high * 100))

cat("\n📁 ARCHIVOS GENERADOS:\n")
cat(sprintf("   ✅ %s\n", output_file))
cat(sprintf("   ✅ %s (backup)\n", backup_file))
if (exists("output_compat")) {
  cat(sprintf("   ✅ %s\n", output_compat))
}

cat("\n════════════════════════════════════════════════════════════════\n")
cat("✅ VIETNAM AGREGADO EXITOSAMENTE\n\n")

cat("📋 PRÓXIMOS PASOS:\n")
cat("   1. Ejecutar agente TiVA completion para imputar variables faltantes\n")
cat("   2. Re-ejecutar pipeline SDI completo\n")
cat("   3. Validar resultados para Vietnam\n")
cat("\n   Comando sugerido:\n")
cat("   source('02_scripts/agent_coordinator.R')\n")
cat("   run_sdi_pipeline()\n")
cat("════════════════════════════════════════════════════════════════\n\n")

# Retornar nueva macrodatabase
invisible(macrodatabase_new)
