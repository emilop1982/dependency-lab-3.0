# ===================================================================
# AGENT NETWORK ANALYZER - SDI LÓPEZ (2025)
# ===================================================================
# Responsabilidad: Análisis de redes comerciales y posicionamiento
# Funcionalidades:
#   - Construcción matrices de comercio bilateral (BACI)
#   - Cálculo métricas de centralidad (degree, betweenness, closeness)
#   - Análisis de asimetrías comerciales (degree_in/degree_out)
#   - Identificación de posiciones centro-periferia
#   - Validación: USA alta centralidad = baja dependencia
#   - Corrección de orientación para Network Dependency (Ecuación 5)

cat("\n")
cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║         AGENT NETWORK ANALYZER - SDI LÓPEZ (2025)             ║\n")
cat("║         Análisis de Redes Comerciales y Posicionamiento       ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# ===================================================================
# CARGAR CONFIGURACIÓN
# ===================================================================

if (!exists("CONFIG")) {
  if (file.exists("00_setup/00_config.R")) {
    source("00_setup/00_config.R")
  } else {
    stop("❌ Error: No se encontró la configuración del proyecto")
  }
}

# ===================================================================
# CARGAR PAQUETES NECESARIOS
# ===================================================================

suppressPackageStartupMessages({
  library(dplyr)
  library(tidyr)
  library(data.table)
  library(igraph)      # Para análisis de redes
})

cat("✅ Paquetes cargados (incluyendo igraph para análisis de redes)\n\n")

# ===================================================================
# CONSTRUIR MATRIZ DE COMERCIO BILATERAL
# ===================================================================

#' Construir matriz de comercio bilateral desde BACI
#'
#' @param year Año a procesar
#' @param country_mapping Mapeo de códigos de países
#' @param min_trade_value Valor mínimo de comercio para incluir (default: $1M USD)
#' @return Lista con matriz de adyacencia y metadata
build_trade_matrix_from_baci <- function(year, country_mapping, min_trade_value = 1e6) {

  cat(sprintf("📊 CONSTRUYENDO MATRIZ DE COMERCIO BILATERAL - AÑO %d\n", year))

  baci_file <- file.path(CONFIG$DIR_DATA_RAW,
                        sprintf("BACI_HS92_Y%d_V202501.csv", year))

  if (!file.exists(baci_file)) {
    cat(sprintf("   ⚠️  Archivo no encontrado: BACI_HS92_Y%d\n", year))
    return(NULL)
  }

  cat("   📂 Cargando datos BACI...\n")

  # Cargar solo columnas necesarias: exportador (i), importador (j), valor (v)
  baci_data <- fread(baci_file,
                    select = c("i", "j", "v"),
                    stringsAsFactors = FALSE)

  cat(sprintf("      • Total flujos: %s\n", format(nrow(baci_data), big.mark = ",")))

  # Filtrar solo países de nuestro análisis
  countries_codes <- country_mapping$baci_code

  trade_bilateral <- baci_data %>%
    filter(i %in% countries_codes, j %in% countries_codes) %>%
    group_by(i, j) %>%
    summarise(
      trade_value_usd = sum(v, na.rm = TRUE) * 1000,  # Convertir miles a USD
      .groups = 'drop'
    ) %>%
    filter(trade_value_usd >= min_trade_value)  # Filtrar flujos muy pequeños

  rm(baci_data)
  gc(verbose = FALSE)

  cat(sprintf("      • Flujos bilaterales relevantes: %s\n",
              format(nrow(trade_bilateral), big.mark = ",")))
  cat(sprintf("      • Países exportadores: %d\n", length(unique(trade_bilateral$i))))
  cat(sprintf("      • Países importadores: %d\n", length(unique(trade_bilateral$j))))

  # Mapear códigos BACI a nombres de países
  trade_bilateral <- trade_bilateral %>%
    left_join(country_mapping %>% select(baci_code, iso3, country_name),
              by = c("i" = "baci_code")) %>%
    rename(exporter_iso3 = iso3, exporter_name = country_name) %>%
    left_join(country_mapping %>% select(baci_code, iso3, country_name),
              by = c("j" = "baci_code")) %>%
    rename(importer_iso3 = iso3, importer_name = country_name)

  # Crear matriz de adyacencia (países × países)
  # Filas = exportadores, Columnas = importadores
  countries_list <- sort(unique(c(trade_bilateral$exporter_iso3,
                                  trade_bilateral$importer_iso3)))

  n_countries <- length(countries_list)

  cat(sprintf("\n   📐 Construyendo matriz de adyacencia %d × %d...\n",
              n_countries, n_countries))

  # Inicializar matriz con ceros
  adj_matrix <- matrix(0, nrow = n_countries, ncol = n_countries,
                      dimnames = list(countries_list, countries_list))

  # Llenar matriz con valores de comercio
  for (i in 1:nrow(trade_bilateral)) {
    exp_iso <- trade_bilateral$exporter_iso3[i]
    imp_iso <- trade_bilateral$importer_iso3[i]
    value <- trade_bilateral$trade_value_usd[i]

    if (!is.na(exp_iso) && !is.na(imp_iso)) {
      adj_matrix[exp_iso, imp_iso] <- value
    }
  }

  # Calcular estadísticas de la matriz
  total_trade <- sum(adj_matrix)
  density <- sum(adj_matrix > 0) / (n_countries * (n_countries - 1))

  cat("   ✅ Matriz construida exitosamente\n")
  cat(sprintf("      • Comercio total: $%.2f billones USD\n", total_trade / 1e12))
  cat(sprintf("      • Densidad de red: %.2f%%\n", density * 100))
  cat(sprintf("      • Conexiones no-cero: %d/%d\n",
              sum(adj_matrix > 0), n_countries * (n_countries - 1)))

  return(list(
    year = year,
    matrix = adj_matrix,
    countries = countries_list,
    trade_bilateral = trade_bilateral,
    metadata = list(
      total_trade = total_trade,
      density = density,
      n_countries = n_countries
    )
  ))
}

# ===================================================================
# CALCULAR MÉTRICAS DE CENTRALIDAD
# ===================================================================

#' Calcular todas las métricas de centralidad usando igraph
#'
#' @param adj_matrix Matriz de adyacencia (países × países)
#' @return Data frame con métricas por país
calculate_centrality_metrics <- function(adj_matrix) {

  cat("\n🔍 CALCULANDO MÉTRICAS DE CENTRALIDAD...\n")

  # Crear grafo dirigido desde matriz de adyacencia
  # Ponderado por valor de comercio
  graph <- graph_from_adjacency_matrix(adj_matrix,
                                       mode = "directed",
                                       weighted = TRUE,
                                       diag = FALSE)

  countries <- rownames(adj_matrix)
  n_countries <- length(countries)

  cat(sprintf("   📊 Red comercial: %d nodos, %d conexiones\n",
              vcount(graph), ecount(graph)))

  # MÉTRICA 1: Degree Centrality
  cat("\n   1️⃣  Degree Centrality (In/Out)\n")

  # Degree in: cuántos países le exportan (importaciones)
  degree_in <- degree(graph, mode = "in", normalized = FALSE)

  # Degree out: a cuántos países exporta
  degree_out <- degree(graph, mode = "out", normalized = FALSE)

  # Degree normalizado
  degree_in_norm <- degree_in / (n_countries - 1)
  degree_out_norm <- degree_out / (n_countries - 1)

  cat(sprintf("      • Degree In promedio: %.2f (rango: %d-%d)\n",
              mean(degree_in), min(degree_in), max(degree_in)))
  cat(sprintf("      • Degree Out promedio: %.2f (rango: %d-%d)\n",
              mean(degree_out), min(degree_out), max(degree_out)))

  # MÉTRICA 2: Strength (degree ponderado por valor comercial)
  cat("\n   2️⃣  Strength (Weighted Degree)\n")

  strength_in <- strength(graph, mode = "in")  # Total importaciones
  strength_out <- strength(graph, mode = "out")  # Total exportaciones

  cat(sprintf("      • Strength In promedio: $%.2f billones\n",
              mean(strength_in) / 1e12))
  cat(sprintf("      • Strength Out promedio: $%.2f billones\n",
              mean(strength_out) / 1e12))

  # MÉTRICA 3: Betweenness Centrality
  cat("\n   3️⃣  Betweenness Centrality\n")
  cat("      (Midiendo intermediación en flujos comerciales...)\n")

  betweenness <- betweenness(graph, directed = TRUE, weights = E(graph)$weight)
  betweenness_norm <- betweenness / max(betweenness, na.rm = TRUE)

  cat(sprintf("      • Betweenness promedio: %.2f\n", mean(betweenness, na.rm = TRUE)))
  cat(sprintf("      • Países con alta intermediación: %d\n",
              sum(betweenness_norm > 0.5, na.rm = TRUE)))

  # MÉTRICA 4: Closeness Centrality
  cat("\n   4️⃣  Closeness Centrality\n")

  closeness_in <- closeness(graph, mode = "in", weights = 1/E(graph)$weight)
  closeness_out <- closeness(graph, mode = "out", weights = 1/E(graph)$weight)

  # Normalizar
  closeness_in_norm <- closeness_in / max(closeness_in, na.rm = TRUE)
  closeness_out_norm <- closeness_out / max(closeness_out, na.rm = TRUE)

  cat(sprintf("      • Closeness In promedio: %.4f\n", mean(closeness_in, na.rm = TRUE)))
  cat(sprintf("      • Closeness Out promedio: %.4f\n", mean(closeness_out, na.rm = TRUE)))

  # MÉTRICA 5: Eigenvector Centrality
  cat("\n   5️⃣  Eigenvector Centrality\n")

  eigen_result <- eigen_centrality(graph, directed = TRUE, weights = E(graph)$weight)
  eigenvector <- eigen_result$vector

  cat(sprintf("      • Eigenvector promedio: %.4f\n", mean(eigenvector, na.rm = TRUE)))

  # Consolidar todas las métricas
  centrality_metrics <- data.frame(
    iso3 = countries,

    # Degree
    degree_in = degree_in,
    degree_out = degree_out,
    degree_in_norm = degree_in_norm,
    degree_out_norm = degree_out_norm,

    # Strength (weighted degree)
    strength_in = strength_in,
    strength_out = strength_out,

    # Betweenness
    betweenness = betweenness,
    betweenness_norm = betweenness_norm,

    # Closeness
    closeness_in = closeness_in,
    closeness_out = closeness_out,
    closeness_in_norm = closeness_in_norm,
    closeness_out_norm = closeness_out_norm,

    # Eigenvector
    eigenvector = eigenvector,

    stringsAsFactors = FALSE
  )

  cat("\n   ✅ Métricas de centralidad calculadas para", n_countries, "países\n")

  return(centrality_metrics)
}

# ===================================================================
# CALCULAR ASIMETRÍAS COMERCIALES
# ===================================================================

#' Calcular asimetrías comerciales (para Network Dependency)
#'
#' IMPORTANTE: Mayor asimetría (degree_in/degree_out) = Mayor dependencia
#' Países periféricos importan de muchos pero exportan a pocos
calculate_trade_asymmetries <- function(centrality_metrics) {

  cat("\n⚖️  CALCULANDO ASIMETRÍAS COMERCIALES...\n")

  asymmetries <- centrality_metrics %>%
    mutate(
      # ASIMETRÍA 1: Degree Asymmetry (conectividad)
      # Ratio > 1: más socios de importación que exportación
      degree_asymmetry = (degree_in + 1) / (degree_out + 1),  # +1 para evitar div/0

      # ASIMETRÍA 2: Strength Asymmetry (volumen)
      # Ratio > 1: importa más valor del que exporta
      strength_asymmetry = (strength_in + 1) / (strength_out + 1),

      # ASIMETRÍA 3: Dependencia neta
      # Positivo: importador neto, Negativo: exportador neto
      net_dependence = (strength_in - strength_out) / (strength_in + strength_out + 1),

      # ÍNDICE DE VULNERABILIDAD
      # Combina asimetrías de grado y volumen
      vulnerability_index = (degree_asymmetry * strength_asymmetry)^0.5
    )

  # Estadísticas
  cat(sprintf("   📊 Degree Asymmetry promedio: %.3f\n",
              mean(asymmetries$degree_asymmetry, na.rm = TRUE)))
  cat(sprintf("   📊 Países con asimetría > 1.2: %d (importan más conexiones)\n",
              sum(asymmetries$degree_asymmetry > 1.2, na.rm = TRUE)))

  cat(sprintf("\n   📊 Strength Asymmetry promedio: %.3f\n",
              mean(asymmetries$strength_asymmetry, na.rm = TRUE)))
  cat(sprintf("   📊 Países con asimetría > 1.5: %d (importan mucho más valor)\n",
              sum(asymmetries$strength_asymmetry > 1.5, na.rm = TRUE)))

  return(asymmetries)
}

# ===================================================================
# IDENTIFICAR POSICIONES CENTRO-PERIFERIA
# ===================================================================

#' Clasificar países según su posición en la red
identify_network_positions <- function(metrics_with_asymmetries) {

  cat("\n🎯 IDENTIFICANDO POSICIONES CENTRO-PERIFERIA...\n")

  positions <- metrics_with_asymmetries %>%
    mutate(
      # Calcular puntajes compuestos
      centrality_score = (degree_out_norm + betweenness_norm + eigenvector) / 3,

      # Clasificación basada en múltiples criterios
      position = case_when(
        # CENTRO: Alta centralidad, baja asimetría
        centrality_score > 0.6 & degree_asymmetry < 1.2 ~ "Core",

        # SEMI-PERIFERIA: Centralidad media
        centrality_score > 0.4 & centrality_score <= 0.6 ~ "Semi-Periphery",

        # PERIFERIA: Baja centralidad, alta asimetría
        centrality_score <= 0.4 | degree_asymmetry > 1.5 ~ "Periphery",

        # Default
        TRUE ~ "Semi-Periphery"
      )
    )

  # Contar por categoría
  position_counts <- positions %>%
    count(position) %>%
    arrange(desc(n))

  cat("\n   📊 CLASIFICACIÓN DE PAÍSES:\n")
  for (i in 1:nrow(position_counts)) {
    cat(sprintf("      • %-15s: %2d países\n",
                position_counts$position[i],
                position_counts$n[i]))
  }

  # Mostrar ejemplos por categoría
  cat("\n   📝 EJEMPLOS POR POSICIÓN:\n")
  for (pos in c("Core", "Semi-Periphery", "Periphery")) {
    examples <- positions %>%
      filter(position == pos) %>%
      arrange(desc(centrality_score)) %>%
      head(3)

    if (nrow(examples) > 0) {
      cat(sprintf("\n      %s:\n", pos))
      for (j in 1:min(3, nrow(examples))) {
        cat(sprintf("         • %s (centrality: %.3f, asymmetry: %.3f)\n",
                    examples$iso3[j],
                    examples$centrality_score[j],
                    examples$degree_asymmetry[j]))
      }
    }
  }

  return(positions)
}

# ===================================================================
# VALIDAR RESULTADOS CONTRA EXPECTATIVAS TEÓRICAS
# ===================================================================

#' Validar métricas de red contra expectativas teóricas
validate_network_metrics <- function(network_positions) {

  cat("\n✅ VALIDACIÓN CONTRA EXPECTATIVAS TEÓRICAS\n")
  cat("═══════════════════════════════════════════════════════════════\n\n")

  # VALIDACIÓN 1: USA debe ser país central
  cat("   1️⃣  VALIDACIÓN USA (País Central)\n")
  usa_data <- network_positions %>% filter(iso3 == "USA")

  if (nrow(usa_data) > 0) {
    cat(sprintf("      • Posición clasificada: %s\n", usa_data$position))
    cat(sprintf("      • Centrality score: %.3f\n", usa_data$centrality_score))
    cat(sprintf("      • Degree asymmetry: %.3f\n", usa_data$degree_asymmetry))
    cat(sprintf("      • Betweenness (norm): %.3f\n", usa_data$betweenness_norm))

    if (usa_data$position == "Core" && usa_data$degree_asymmetry < 1.2) {
      cat("      ✅ VALIDACIÓN EXITOSA: USA clasificado como Centro\n")
    } else {
      cat("      ⚠️  ADVERTENCIA: USA no cumple expectativas de país central\n")
    }
  } else {
    cat("      ❌ USA no encontrado en los datos\n")
  }

  # VALIDACIÓN 2: China (posición intermedia)
  cat("\n   2️⃣  VALIDACIÓN CHINA (Posición de Transición)\n")
  chn_data <- network_positions %>% filter(iso3 == "CHN")

  if (nrow(chn_data) > 0) {
    cat(sprintf("      • Posición clasificada: %s\n", chn_data$position))
    cat(sprintf("      • Centrality score: %.3f\n", chn_data$centrality_score))
    cat(sprintf("      • Degree asymmetry: %.3f\n", chn_data$degree_asymmetry))

    if (chn_data$position %in% c("Core", "Semi-Periphery")) {
      cat("      ✅ VALIDACIÓN EXITOSA: China en posición intermedia/alta\n")
    } else {
      cat("      ⚠️  ADVERTENCIA: China clasificada como Periferia\n")
    }
  }

  # VALIDACIÓN 3: Países de América Latina (periferia)
  cat("\n   3️⃣  VALIDACIÓN AMÉRICA LATINA (Países Periféricos)\n")
  latam_countries <- c("ARG", "BRA", "CHL", "COL", "MEX")
  latam_data <- network_positions %>% filter(iso3 %in% latam_countries)

  if (nrow(latam_data) > 0) {
    n_periphery <- sum(latam_data$position == "Periphery")
    cat(sprintf("      • Países analizados: %d\n", nrow(latam_data)))
    cat(sprintf("      • Clasificados como Periferia: %d (%.1f%%)\n",
                n_periphery, 100 * n_periphery / nrow(latam_data)))

    for (i in 1:nrow(latam_data)) {
      cat(sprintf("         %s: %s (asimetría: %.3f)\n",
                  latam_data$iso3[i],
                  latam_data$position[i],
                  latam_data$degree_asymmetry[i]))
    }

    if (n_periphery >= nrow(latam_data) * 0.6) {
      cat("      ✅ VALIDACIÓN EXITOSA: Mayoría en Periferia\n")
    } else {
      cat("      ⚠️  ADVERTENCIA: Pocos países clasificados como Periferia\n")
    }
  }

  # VALIDACIÓN 4: Correlación centralidad-dependencia
  cat("\n   4️⃣  VALIDACIÓN CORRELACIÓN\n")
  cat("      (Alta centralidad debe correlacionar con baja dependencia)\n")

  correlation <- cor(network_positions$centrality_score,
                    network_positions$degree_asymmetry,
                    use = "complete.obs")

  cat(sprintf("      • Correlación centrality vs asymmetry: %.3f\n", correlation))

  if (correlation < -0.3) {
    cat("      ✅ VALIDACIÓN EXITOSA: Correlación negativa detectada\n")
  } else if (correlation > 0.3) {
    cat("      ❌ ERROR: Correlación positiva (inconsistente con teoría)\n")
  } else {
    cat("      ⚠️  ADVERTENCIA: Correlación débil\n")
  }

  cat("\n═══════════════════════════════════════════════════════════════\n")
}

# ===================================================================
# PREPARAR DATOS PARA NETWORK DEPENDENCY (ECUACIÓN 5)
# ===================================================================

#' Preparar variables para integración en ecuación (5) de Network Dependency
#'
#' ECUACIÓN (5): ND = (1/2) × [Degree_Asymmetry + (1 - Betweenness)]
#'
#' IMPORTANTE:
#' - Degree_Asymmetry: Mayor valor = Mayor dependencia
#' - Betweenness: Mayor valor = MENOR dependencia (por eso invertimos)
prepare_network_dependency_variables <- function(network_positions) {

  cat("\n🔧 PREPARANDO VARIABLES PARA NETWORK DEPENDENCY (ECUACIÓN 5)\n")

  network_vars <- network_positions %>%
    select(iso3,
           degree_asymmetry,
           betweenness_norm,
           centrality_score,
           position) %>%
    mutate(
      # Variable 1: Degree Asymmetry (ya normalizada implícitamente)
      # Valores típicos: 0.8-2.0, donde > 1 indica más importaciones
      degree_asymmetry_component = degree_asymmetry,

      # Variable 2: Betweenness invertido (alta intermediación = baja dependencia)
      betweenness_inverted = 1 - betweenness_norm,

      # NETWORK DEPENDENCY (sin normalizar aún)
      # Será normalizada después con percentiles 5-95
      network_dependency_raw = (degree_asymmetry_component + betweenness_inverted) / 2
    )

  cat("\n   📊 ESTADÍSTICAS DE COMPONENTES:\n")
  cat(sprintf("      • Degree Asymmetry: %.3f ± %.3f (rango: %.3f-%.3f)\n",
              mean(network_vars$degree_asymmetry_component, na.rm = TRUE),
              sd(network_vars$degree_asymmetry_component, na.rm = TRUE),
              min(network_vars$degree_asymmetry_component, na.rm = TRUE),
              max(network_vars$degree_asymmetry_component, na.rm = TRUE)))

  cat(sprintf("      • Betweenness Inverted: %.3f ± %.3f (rango: %.3f-%.3f)\n",
              mean(network_vars$betweenness_inverted, na.rm = TRUE),
              sd(network_vars$betweenness_inverted, na.rm = TRUE),
              min(network_vars$betweenness_inverted, na.rm = TRUE),
              max(network_vars$betweenness_inverted, na.rm = TRUE)))

  cat(sprintf("\n      • Network Dependency (raw): %.3f ± %.3f\n",
              mean(network_vars$network_dependency_raw, na.rm = TRUE),
              sd(network_vars$network_dependency_raw, na.rm = TRUE)))

  # Mostrar top/bottom 5
  cat("\n   📝 TOP 5 - MAYOR DEPENDENCIA DE RED:\n")
  top5 <- network_vars %>%
    arrange(desc(network_dependency_raw)) %>%
    head(5)

  for (i in 1:nrow(top5)) {
    cat(sprintf("      %d. %s: %.3f (%s)\n",
                i, top5$iso3[i], top5$network_dependency_raw[i], top5$position[i]))
  }

  cat("\n   📝 TOP 5 - MENOR DEPENDENCIA DE RED:\n")
  bottom5 <- network_vars %>%
    arrange(network_dependency_raw) %>%
    head(5)

  for (i in 1:nrow(bottom5)) {
    cat(sprintf("      %d. %s: %.3f (%s)\n",
                i, bottom5$iso3[i], bottom5$network_dependency_raw[i], bottom5$position[i]))
  }

  return(network_vars)
}

# ===================================================================
# FUNCIÓN PRINCIPAL DEL AGENTE
# ===================================================================

#' Ejecutar Agent Network Analyzer completo
run_network_analyzer <- function(years = 2019:2023, country_mapping) {

  cat("\n")
  cat("═══════════════════════════════════════════════════════════════\n")
  cat("     EJECUTANDO AGENT NETWORK ANALYZER - PIPELINE COMPLETO     \n")
  cat("═══════════════════════════════════════════════════════════════\n\n")

  cat(sprintf("📅 Procesando años: %d-%d\n", min(years), max(years)))
  cat(sprintf("🌍 Países objetivo: %d\n\n", nrow(country_mapping)))

  all_results <- list()

  for (year in years) {
    cat("\n")
    cat(sprintf("╔══════════════════════════════════════════════════════════╗\n"))
    cat(sprintf("║                    AÑO %d                                ║\n", year))
    cat(sprintf("╚══════════════════════════════════════════════════════════╝\n"))

    # PASO 1: Construir matriz de comercio bilateral
    trade_matrix <- build_trade_matrix_from_baci(year, country_mapping)

    if (is.null(trade_matrix)) {
      cat(sprintf("⚠️  Saltando año %d (datos no disponibles)\n", year))
      next
    }

    # PASO 2: Calcular métricas de centralidad
    centrality_metrics <- calculate_centrality_metrics(trade_matrix$matrix)

    # PASO 3: Calcular asimetrías comerciales
    metrics_with_asymmetries <- calculate_trade_asymmetries(centrality_metrics)

    # PASO 4: Identificar posiciones centro-periferia
    network_positions <- identify_network_positions(metrics_with_asymmetries)

    # PASO 5: Validar resultados
    validate_network_metrics(network_positions)

    # PASO 6: Preparar variables para Network Dependency
    network_dependency_vars <- prepare_network_dependency_variables(network_positions)

    # Agregar año y guardar
    network_dependency_vars$year <- year
    all_results[[as.character(year)]] <- network_dependency_vars

    cat(sprintf("\n✅ Año %d procesado exitosamente\n", year))
  }

  # Consolidar todos los años
  cat("\n")
  cat("═══════════════════════════════════════════════════════════════\n")
  cat("                  CONSOLIDANDO RESULTADOS                      \n")
  cat("═══════════════════════════════════════════════════════════════\n\n")

  network_metrics_complete <- bind_rows(all_results)

  cat(sprintf("📊 Total observaciones: %d (países × años)\n", nrow(network_metrics_complete)))
  cat(sprintf("📅 Años procesados: %d\n", length(unique(network_metrics_complete$year))))
  cat(sprintf("🌍 Países únicos: %d\n", length(unique(network_metrics_complete$iso3))))

  # Guardar resultados
  output_file <- file.path(CONFIG$DIR_DATA_PROCESSED,
                          "network_positions_all_years.csv")
  write.csv(network_metrics_complete, output_file, row.names = FALSE)

  cat(sprintf("\n💾 Resultados guardados: %s\n", basename(output_file)))

  cat("\n")
  cat("═══════════════════════════════════════════════════════════════\n")
  cat("          AGENT NETWORK ANALYZER - COMPLETADO                  \n")
  cat("═══════════════════════════════════════════════════════════════\n\n")

  cat("✅ Métricas de red calculadas correctamente\n")
  cat("✅ Variables preparadas para ecuación (5): Network Dependency\n")
  cat("✅ Validaciones teóricas completadas\n\n")

  return(network_metrics_complete)
}

# ===================================================================
# EJECUTAR EL AGENTE
# ===================================================================

# Ejecutar solo si se llama directamente
if (!interactive()) {

  # Cargar mapeo de países si no está disponible
  if (!exists("COUNTRY_MAPPING")) {
    mapping_file <- file.path(CONFIG$DIR_DATA_RAW, CONFIG$FILE_COUNTRY_MAPPING)
    COUNTRY_MAPPING <- read.csv(mapping_file, stringsAsFactors = FALSE)

    # Asegurarse de que tenga la columna baci_code
    if (!"baci_code" %in% names(COUNTRY_MAPPING)) {
      if ("country_code" %in% names(COUNTRY_MAPPING)) {
        COUNTRY_MAPPING$baci_code <- COUNTRY_MAPPING$country_code
      }
    }
  }

  # Ejecutar análisis (últimos 5 años por defecto)
  NETWORK_METRICS <<- run_network_analyzer(
    years = 2019:2023,
    country_mapping = COUNTRY_MAPPING
  )

  cat("✅ Datos disponibles en:\n")
  cat("   • NETWORK_METRICS\n\n")
}
