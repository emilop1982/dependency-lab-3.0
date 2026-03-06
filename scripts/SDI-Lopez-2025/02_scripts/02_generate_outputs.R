#!/usr/bin/env Rscript
################################################################################
# GENERAR OUTPUTS FINALES - SDI v1.5
################################################################################

suppressPackageStartupMessages({
  library(dplyr)
  library(readr)
  library(ggplot2)
  library(sf)
  library(rnaturalearth)
  library(gridExtra)
  library(knitr)
  library(kableExtra)
})

cat("╔════════════════════════════════════════════════════════════════╗\n")
cat("║    OUTPUTS FINALES SDI v1.5 - 05 MARCH 2026                   ║\n")
cat("╚════════════════════════════════════════════════════════════════╝\n\n")

output_dir <- "03_outputs/05_MARCH_2026_FINAL"

# Cargar datos
averages <- read_csv("01_data/processed/SDI_v1.5_AVERAGES_1996-2023.csv", show_col_types = FALSE)
panel <- read_csv("01_data/processed/SDI_v1.5_PANEL.csv", show_col_types = FALSE)

################################################################################
# 1. TABLAS
################################################################################

cat("📊 Generando tablas...\n")

# Tabla ranking SDI
ranking_table <- averages %>%
  mutate(Rank = row_number()) %>%
  select(Rank, Country = pais, SDI, CD, FD, PD, TD, ND, DD) %>%
  mutate(across(where(is.numeric) & !Rank, ~round(., 4)))

write_csv(ranking_table, file.path(output_dir, "tables/SDI_v1.5_Ranking_Table.csv"))
cat("  ✓ SDI_v1.5_Ranking_Table.csv\n")

# Tablas por dimensión
dimensions <- c("CD", "FD", "PD", "TD", "ND", "DD")
dim_names <- c(
  "CD" = "Commercial Dependency",
  "FD" = "Financial Dependency",
  "PD" = "Productive Dependency",
  "TD" = "Technological Dependency",
  "ND" = "Network Dependency",
  "DD" = "Distributive Dependency"
)

for(dim in dimensions) {
  dim_table <- averages %>%
    arrange(desc(.data[[dim]])) %>%
    mutate(Rank = row_number()) %>%
    select(Rank, Country = pais, !!dim := .data[[dim]], SDI) %>%
    mutate(across(where(is.numeric) & !Rank, ~round(., 4)))

  filename <- sprintf("%s_Ranking_Table.csv", dim)
  write_csv(dim_table, file.path(output_dir, "tables", filename))
  cat(sprintf("  ✓ %s\n", filename))
}

################################################################################
# 2. MAPA MUNDIAL SDI PROMEDIO
################################################################################

cat("\n🗺️  Generando mapa mundial SDI...\n")

world <- ne_countries(scale = "medium", returnclass = "sf")

# Mapping de nombres
country_mapping <- c(
  "United States" = "United States of America",
  "Republic of Korea" = "South Korea",
  "United Kingdom" = "United Kingdom"
)

averages_map <- averages %>%
  mutate(name = ifelse(pais %in% names(country_mapping),
                       country_mapping[pais],
                       pais))

world_sdi <- world %>%
  left_join(averages_map, by = "name")

# Mapa SDI
p_sdi <- ggplot() +
  geom_sf(data = world, fill = "grey90", color = "white", size = 0.2) +
  geom_sf(data = world_sdi %>% filter(!is.na(SDI)),
          aes(fill = SDI), color = "white", size = 0.2) +
  scale_fill_viridis_c(
    option = "viridis",
    direction = -1,
    na.value = "grey90",
    name = "SDI",
    limits = c(0, 1),
    breaks = c(0, 0.25, 0.5, 0.75, 1)
  ) +
  labs(
    title = "Synthetic Dependency Index (SDI) v1.5",
    subtitle = "Average 1996-2023 | 30 countries",
    caption = "Source: SDI López (2025)"
  ) +
  theme_minimal() +
  theme(
    plot.title = element_text(face = "bold", size = 18, hjust = 0.5),
    plot.subtitle = element_text(size = 14, hjust = 0.5),
    plot.caption = element_text(size = 10),
    legend.position = "bottom",
    legend.key.width = unit(2, "cm"),
    panel.grid = element_blank(),
    axis.text = element_blank(),
    panel.background = element_rect(fill = "transparent", colour = NA),
    plot.background = element_rect(fill = "transparent", colour = NA)
  )

ggsave(file.path(output_dir, "maps/SDI_v1.5_World_Map.png"),
       p_sdi, width = 14, height = 8, dpi = 300, bg = "transparent")
cat("  ✓ SDI_v1.5_World_Map.png\n")

################################################################################
# 3. PANEL MAPAS 6 DIMENSIONES (2x3)
################################################################################

cat("\n🗺️  Generando panel de mapas por dimensiones...\n")

# Función para crear mapa de una dimensión
create_dimension_map <- function(dimension, title) {
  world_dim <- world %>%
    left_join(
      averages %>%
        mutate(name = ifelse(pais %in% names(country_mapping),
                             country_mapping[pais], pais)),
      by = "name"
    )

  ggplot() +
    geom_sf(data = world, fill = "grey90", color = "white", size = 0.1) +
    geom_sf(data = world_dim %>% filter(!is.na(.data[[dimension]])),
            aes(fill = .data[[dimension]]), color = "white", size = 0.1) +
    scale_fill_viridis_c(
      option = "viridis",
      direction = -1,
      na.value = "grey90",
      name = dimension,
      limits = c(0, 1)
    ) +
    labs(title = title) +
    theme_void() +
    theme(
      plot.title = element_text(face = "bold", size = 12, hjust = 0.5),
      legend.position = "bottom",
      legend.key.width = unit(1, "cm"),
      legend.key.height = unit(0.3, "cm"),
      legend.title = element_text(size = 9),
      legend.text = element_text(size = 8),
      panel.background = element_rect(fill = "transparent", colour = NA),
      plot.background = element_rect(fill = "transparent", colour = NA)
    )
}

# Crear los 6 mapas
map_CD <- create_dimension_map("CD", "Commercial Dependency (CD)")
map_FD <- create_dimension_map("FD", "Financial Dependency (FD)")
map_PD <- create_dimension_map("PD", "Productive Dependency (PD)")
map_TD <- create_dimension_map("TD", "Technological Dependency (TD)")
map_ND <- create_dimension_map("ND", "Network Dependency (ND)")
map_DD <- create_dimension_map("DD", "Distributive Dependency (DD)")

# Panel 1: Commercial, Financial, Productive Dependencies (3 mapas verticales)
panel_1 <- arrangeGrob(
  map_CD, map_FD, map_PD,
  ncol = 1,
  nrow = 3,
  top = grid::textGrob("Panel 1: Commercial, Financial, Productive Dependencies (Average 1996-2023)",
                       gp = grid::gpar(fontsize = 14, fontface = "bold"))
)

ggsave(file.path(output_dir, "maps/SDI_v1.5_Panel_1_CD_FD_PD.png"),
       panel_1, width = 12, height = 16, dpi = 300, bg = "transparent")
cat("  ✓ SDI_v1.5_Panel_1_CD_FD_PD.png\n")

# Panel 2: Technological, Network, Distributive Dependencies (3 mapas verticales)
panel_2 <- arrangeGrob(
  map_TD, map_ND, map_DD,
  ncol = 1,
  nrow = 3,
  top = grid::textGrob("Panel 2: Technological, Network, Distributive Dependencies (Average 1996-2023)",
                       gp = grid::gpar(fontsize = 14, fontface = "bold"))
)

ggsave(file.path(output_dir, "maps/SDI_v1.5_Panel_2_TD_ND_DD.png"),
       panel_2, width = 12, height = 16, dpi = 300, bg = "transparent")
cat("  ✓ SDI_v1.5_Panel_2_TD_ND_DD.png\n")

################################################################################
# 4. FIGURA RANKING
################################################################################

cat("\n📊 Generando figura de ranking...\n")

# Preparar datos para colores por quintiles
ranking_data <- averages %>%
  mutate(
    Rank = row_number(),
    Quintile = case_when(
      SDI >= quantile(SDI, 0.8) ~ "Q5: Very High (Top 20%)",
      SDI >= quantile(SDI, 0.6) ~ "Q4: High (60-80%)",
      SDI >= quantile(SDI, 0.4) ~ "Q3: Medium (40-60%)",
      SDI >= quantile(SDI, 0.2) ~ "Q2: Low (20-40%)",
      TRUE ~ "Q1: Very Low (Bottom 20%)"
    ),
    Quintile = factor(Quintile, levels = c(
      "Q1: Very Low (Bottom 20%)",
      "Q2: Low (20-40%)",
      "Q3: Medium (40-60%)",
      "Q4: High (60-80%)",
      "Q5: Very High (Top 20%)"
    ))
  )

# Gráfico de ranking (de MAYOR a MENOR desde arriba)
p_ranking <- ggplot(ranking_data, aes(x = reorder(pais, SDI), y = SDI, fill = Quintile)) +
  geom_col(width = 0.8) +
  scale_fill_manual(
    values = c(
      "Q1: Very Low (Bottom 20%)" = "#fde725",
      "Q2: Low (20-40%)" = "#90d743",
      "Q3: Medium (40-60%)" = "#35b779",
      "Q4: High (60-80%)" = "#31688e",
      "Q5: Very High (Top 20%)" = "#440154"
    ),
    name = "Quintile"
  ) +
  coord_flip() +
  labs(
    title = "SDI v1.5 Country Rankings",
    subtitle = "Synthetic Dependency Index (Average 1996-2023)",
    x = NULL,
    y = "Dependency Index [0-1]",
    caption = "Source: SDI López (2025) | 30 countries"
  ) +
  theme_minimal() +
  theme(
    plot.title = element_text(face = "bold", size = 18, hjust = 0.5),
    plot.subtitle = element_text(size = 14, hjust = 0.5),
    plot.caption = element_text(size = 10),
    axis.text.y = element_text(size = 10),
    axis.text.x = element_text(size = 10),
    legend.position = "bottom",
    legend.title = element_text(face = "bold"),
    panel.grid.major.y = element_blank(),
    panel.grid.minor = element_blank()
  )

ggsave(file.path(output_dir, "rankings/SDI_v1.5_Country_Rankings.png"),
       p_ranking, width = 10, height = 14, dpi = 300)
cat("  ✓ SDI_v1.5_Country_Rankings.png\n")

# Ranking América Latina
latam_data <- ranking_data %>%
  filter(pais %in% c("Brazil", "Argentina", "Chile", "Colombia", "Mexico", "Peru")) %>%
  arrange(desc(SDI)) %>%
  mutate(Rank_Latam = row_number())

p_latam <- ggplot(latam_data, aes(x = reorder(pais, SDI), y = SDI, fill = Quintile)) +
  geom_col(width = 0.7) +
  scale_fill_manual(
    values = c(
      "Q3: Medium (40-60%)" = "#35b779",
      "Q4: High (60-80%)" = "#31688e",
      "Q5: Very High (Top 20%)" = "#440154"
    ),
    name = "Quintile"
  ) +
  geom_text(aes(label = sprintf("%.3f", SDI)),
            vjust = -0.5, size = 4, fontface = "bold") +
  coord_flip() +
  labs(
    title = "SDI v1.5 - Latin America Rankings",
    subtitle = "Average 1996-2023",
    x = NULL,
    y = "Dependency Index [0-1]",
    caption = "Source: SDI López (2025)"
  ) +
  theme_minimal() +
  theme(
    plot.title = element_text(face = "bold", size = 16, hjust = 0.5),
    plot.subtitle = element_text(size = 12, hjust = 0.5),
    axis.text.y = element_text(size = 12, face = "bold"),
    legend.position = "bottom",
    panel.grid.major.y = element_blank()
  )

ggsave(file.path(output_dir, "rankings/SDI_v1.5_LatAm_Rankings.png"),
       p_latam, width = 8, height = 6, dpi = 300)
cat("  ✓ SDI_v1.5_LatAm_Rankings.png\n")

################################################################################
# RESUMEN
################################################################################

cat("\n═══════════════════════════════════════════════════════════════\n")
cat("  OUTPUTS GENERADOS - 05 MARCH 2026 FINAL\n")
cat("═══════════════════════════════════════════════════════════════\n\n")

cat("TABLAS (7 archivos CSV):\n")
cat("  ✓ SDI_v1.5_Ranking_Table.csv\n")
cat("  ✓ CD_Ranking_Table.csv\n")
cat("  ✓ FD_Ranking_Table.csv\n")
cat("  ✓ PD_Ranking_Table.csv\n")
cat("  ✓ TD_Ranking_Table.csv\n")
cat("  ✓ ND_Ranking_Table.csv\n")
cat("  ✓ DD_Ranking_Table.csv\n\n")

cat("MAPAS (3 archivos PNG):\n")
cat("  ✓ SDI_v1.5_World_Map.png (mapa mundial promedio)\n")
cat("  ✓ SDI_v1.5_Panel_1_CD_FD_PD.png (Panel 1: CD, FD, PD)\n")
cat("  ✓ SDI_v1.5_Panel_2_TD_ND_DD.png (Panel 2: TD, ND, DD)\n\n")

cat("RANKINGS (2 archivos PNG):\n")
cat("  ✓ SDI_v1.5_Country_Rankings.png (todos los países)\n")
cat("  ✓ SDI_v1.5_LatAm_Rankings.png (América Latina)\n\n")

cat("📁 Ubicación: ", output_dir, "\n\n")
cat("✅ OUTPUTS FINALES COMPLETADOS\n\n")
