#!/usr/bin/env Rscript
# ============================================================================
# TAREA 6: Mostrar ranking SDI v2.0 para 2023
# ============================================================================

suppressPackageStartupMessages({
  library(dplyr)
  library(readr)
})

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║  RANKING SDI v2.0 - AÑO 2023                                   ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

# Cargar SDI v2.0
sdi_v2 <- read_csv("data/processed/SDI_v2.0_PANEL.csv", show_col_types = FALSE)

# Filtrar 2023
ranking_2023 <- sdi_v2 %>%
  filter(year == 2023) %>%
  arrange(desc(SDI_v2.0)) %>%
  mutate(rank = row_number()) %>%
  select(rank, pais, SDI_v2.0, CD, FD_adj, PD, TD, ND, DD_adj)

cat(sprintf("PAÍSES DISPONIBLES EN 2023: %d\n\n", nrow(ranking_2023)))

cat("═══════════════════════════════════════════════════════════════════════════\n")
cat("RANKING COMPLETO 2023\n")
cat("═══════════════════════════════════════════════════════════════════════════\n\n")

# Mostrar tabla completa
for(i in 1:nrow(ranking_2023)) {
  cat(sprintf("%2d. %-20s | SDI: %.3f | CD: %.3f | FD: %.3f | PD: %.3f | TD: %.3f | ND: %.3f | DD: %.3f\n",
              ranking_2023$rank[i],
              ranking_2023$pais[i],
              ranking_2023$SDI_v2.0[i],
              ranking_2023$CD[i],
              ranking_2023$FD_adj[i],
              ranking_2023$PD[i],
              ranking_2023$TD[i],
              ranking_2023$ND[i],
              ranking_2023$DD_adj[i]))
}

cat("\n═══════════════════════════════════════════════════════════════════════════\n\n")

# TOP 10 MÁS DEPENDIENTES
cat("🔴 TOP 10 PAÍSES MÁS DEPENDIENTES (2023)\n")
cat("─────────────────────────────────────────\n\n")

top10 <- ranking_2023 %>% head(10)
for(i in 1:nrow(top10)) {
  cat(sprintf("%2d. %-20s SDI = %.3f\n", top10$rank[i], top10$pais[i], top10$SDI_v2.0[i]))
}

cat("\n")

# TOP 10 MENOS DEPENDIENTES
cat("🟢 TOP 10 PAÍSES MENOS DEPENDIENTES (2023)\n")
cat("───────────────────────────────────────────\n\n")

bottom10 <- ranking_2023 %>% tail(10) %>% arrange(SDI_v2.0)
for(i in 1:nrow(bottom10)) {
  cat(sprintf("%2d. %-20s SDI = %.3f\n", bottom10$rank[i], bottom10$pais[i], bottom10$SDI_v2.0[i]))
}

cat("\n═══════════════════════════════════════════════════════════════════════════\n\n")

# Estadísticas 2023
stats <- ranking_2023 %>%
  summarise(
    n = n(),
    media = mean(SDI_v2.0),
    mediana = median(SDI_v2.0),
    sd = sd(SDI_v2.0),
    min = min(SDI_v2.0),
    max = max(SDI_v2.0)
  )

cat("📊 ESTADÍSTICAS 2023\n\n")
cat(sprintf("Países: %d\n", stats$n))
cat(sprintf("Media: %.3f\n", stats$media))
cat(sprintf("Mediana: %.3f\n", stats$mediana))
cat(sprintf("Desviación estándar: %.3f\n", stats$sd))
cat(sprintf("Rango: [%.3f, %.3f]\n\n", stats$min, stats$max))

cat("═══════════════════════════════════════════════════════════════════════════\n\n")

# Guardar ranking
write_csv(ranking_2023, "data/processed/SDI_v2.0_RANKING_2023.csv")
cat("✅ Ranking guardado: data/processed/SDI_v2.0_RANKING_2023.csv\n\n")
