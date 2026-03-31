library(dplyr)
library(readr)

cat('\n╔═══════════════════════════════════════════════════════════════╗\n')
cat('║  ÍNDICE ESR PARCIAL - Análisis por Componente                ║\n')
cat('╚═══════════════════════════════════════════════════════════════╝\n\n')

# Load data
data <- read_csv('data/input/consolidated_v1_minima.csv', show_col_types = FALSE)

cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('COMPONENTES ESR\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

cat('✅ DISPONIBLES (6/8 = 75%):\n')
cat('  1. health_exp_pct_gdp         - Gasto salud % PIB\n')
cat('  2. education_exp_pct_gdp      - Gasto educación % PIB\n')
cat('  3. flfp_rate                  - Participación laboral femenina\n')
cat('  4. mmr_inverted               - Mort. materna (invertida)\n')
cat('  5. food_production_norm       - Producción alimentos\n')
cat('  6. slum_population_inverted   - Sin slums\n\n')

cat('❌ FALTANTES (2/8 = 25%):\n')
cat('  7. social_prot_coverage       - Cobertura protección social (ILO)\n')
cat('  8. uhc_index                  - Cobertura salud universal (WHO)\n\n')

cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('ESTADÍSTICAS POR COMPONENTE (valores originales)\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

comp_stats <- data.frame(
  Variable = c('health', 'education', 'flfp', 'mmr', 'food', 'slum'),
  Mean = c(
    mean(data$health_exp_pct_gdp, na.rm=TRUE),
    mean(data$education_exp_pct_gdp, na.rm=TRUE),
    mean(data$flfp_rate, na.rm=TRUE),
    mean(data$mmr_inverted, na.rm=TRUE),
    mean(data$food_production_norm, na.rm=TRUE),
    mean(data$slum_population_pct_inverted, na.rm=TRUE)
  ),
  SD = c(
    sd(data$health_exp_pct_gdp, na.rm=TRUE),
    sd(data$education_exp_pct_gdp, na.rm=TRUE),
    sd(data$flfp_rate, na.rm=TRUE),
    sd(data$mmr_inverted, na.rm=TRUE),
    sd(data$food_production_norm, na.rm=TRUE),
    sd(data$slum_population_pct_inverted, na.rm=TRUE)
  ),
  Missing_Pct = c(
    sum(is.na(data$health_exp_pct_gdp))/nrow(data)*100,
    sum(is.na(data$education_exp_pct_gdp))/nrow(data)*100,
    sum(is.na(data$flfp_rate))/nrow(data)*100,
    sum(is.na(data$mmr_inverted))/nrow(data)*100,
    sum(is.na(data$food_production_norm))/nrow(data)*100,
    sum(is.na(data$slum_population_pct_inverted))/nrow(data)*100
  )
)

print(comp_stats)

cat('\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('NORMALIZACIÓN Y CÁLCULO ÍNDICE\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

cat('Método: Min-Max normalization → [0, 1]\n')
cat('Fórmula: ESR = promedio de 6 componentes normalizados\n\n')

# Normalize and calculate
data_calc <- data %>%
  mutate(
    h_norm = (health_exp_pct_gdp - min(health_exp_pct_gdp, na.rm=T)) /
             (max(health_exp_pct_gdp, na.rm=T) - min(health_exp_pct_gdp, na.rm=T)),
    e_norm = (education_exp_pct_gdp - min(education_exp_pct_gdp, na.rm=T)) /
             (max(education_exp_pct_gdp, na.rm=T) - min(education_exp_pct_gdp, na.rm=T)),
    f_norm = (flfp_rate - min(flfp_rate, na.rm=T)) /
             (max(flfp_rate, na.rm=T) - min(flfp_rate, na.rm=T)),
    m_norm = mmr_inverted,
    p_norm = food_production_norm,
    s_norm = (slum_population_pct_inverted - min(slum_population_pct_inverted, na.rm=T)) /
             (max(slum_population_pct_inverted, na.rm=T) - min(slum_population_pct_inverted, na.rm=T)),
    ESR_index_partial = (h_norm + e_norm + f_norm + m_norm + p_norm + s_norm) / 6
  )

cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('ESTADÍSTICAS ÍNDICE ESR PARCIAL\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

cat(sprintf('Observaciones totales: %d\n', nrow(data_calc)))
cat(sprintf('Observaciones válidas: %d\n', sum(!is.na(data_calc$ESR_index_partial))))
cat(sprintf('Missing: %.1f%%\n\n', sum(is.na(data_calc$ESR_index_partial))/nrow(data_calc)*100))

cat(sprintf('Mean:   %.3f\n', mean(data_calc$ESR_index_partial, na.rm=TRUE)))
cat(sprintf('SD:     %.3f\n', sd(data_calc$ESR_index_partial, na.rm=TRUE)))
cat(sprintf('Min:    %.3f\n', min(data_calc$ESR_index_partial, na.rm=TRUE)))
cat(sprintf('Q25:    %.3f\n', quantile(data_calc$ESR_index_partial, 0.25, na.rm=TRUE)))
cat(sprintf('Median: %.3f\n', median(data_calc$ESR_index_partial, na.rm=TRUE)))
cat(sprintf('Q75:    %.3f\n', quantile(data_calc$ESR_index_partial, 0.75, na.rm=TRUE)))
cat(sprintf('Max:    %.3f\n\n', max(data_calc$ESR_index_partial, na.rm=TRUE)))

# Ranking by country
ranking <- data_calc %>%
  group_by(iso3, country) %>%
  summarise(
    ESR_mean = mean(ESR_index_partial, na.rm=TRUE),
    h_mean = mean(h_norm, na.rm=TRUE),
    e_mean = mean(e_norm, na.rm=TRUE),
    f_mean = mean(f_norm, na.rm=TRUE),
    m_mean = mean(m_norm, na.rm=TRUE),
    p_mean = mean(p_norm, na.rm=TRUE),
    s_mean = mean(s_norm, na.rm=TRUE),
    .groups='drop'
  ) %>%
  arrange(desc(ESR_mean))

cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('TOP 10 PAÍSES (mayor ESR = mejor provisión social)\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')
print(head(ranking %>% select(iso3, country, ESR_mean), 10))

cat('\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('BOTTOM 10 PAÍSES (menor ESR = peor provisión social)\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')
print(tail(ranking %>% select(iso3, country, ESR_mean), 10))

cat('\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('ANÁLISIS COMPONENTES - TOP 5 PAÍSES\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')
cat('Muestra qué componentes impulsan el ESR de cada país:\n\n')

top5 <- head(ranking, 5) %>%
  select(iso3, country, ESR_mean, h_mean, e_mean, f_mean, m_mean, p_mean, s_mean)

print(top5)

# Save
write_csv(data_calc, 'data/processed/indices_parciales/ESR_index_partial.csv')
write_csv(ranking, 'data/processed/indices_parciales/ESR_ranking.csv')

cat('\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('✅ ÍNDICE ESR PARCIAL CALCULADO\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

cat('📁 Archivos guardados:\n')
cat('  • ESR_index_partial.csv - Serie completa con componentes\n')
cat('  • ESR_ranking.csv - Promedios por país\n\n')

cat('💡 CONCLUSIONES:\n')
cat('  • Índice funcional con 6/8 componentes (75%)\n')
cat('  • Componente más problemático: slums (65% missing)\n')
cat('  • Faltantes: social_prot (ILO) y uhc_index (WHO)\n\n')
