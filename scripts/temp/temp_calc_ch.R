library(dplyr)
library(readr)

cat('\n╔═══════════════════════════════════════════════════════════════╗\n')
cat('║  ÍNDICE CH PARCIAL - Análisis por Componente                 ║\n')
cat('╚═══════════════════════════════════════════════════════════════╝\n\n')

# Load data
data <- read_csv('data/input/consolidated_v1_minima.csv', show_col_types = FALSE)

cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('COMPONENTES CH (Currency Hierarchy)\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

cat('✅ DISPONIBLES (1/5 = 20%):\n')
cat('  1. fc_debt_ratio              - Deuda externa/total\n\n')

cat('❌ FALTANTES (4/5 = 80%):\n')
cat('  2. swap_access                - Acceso a swap lines (Fed/ECB/PBOC)\n')
cat('  3. sdr_weight                 - Peso en canasta SDR (FMI)\n')
cat('  4. fx_reserves_share          - Participación en reservas globales (COFER)\n')
cat('  5. sov_rating_norm            - Rating soberano normalizado\n\n')

cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('ESTADÍSTICAS POR COMPONENTE (valores originales)\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

comp_stats <- data.frame(
  Variable = c('fc_debt_ratio'),
  Mean = c(mean(data$fc_debt_ratio, na.rm=TRUE)),
  SD = c(sd(data$fc_debt_ratio, na.rm=TRUE)),
  Missing_Pct = c(sum(is.na(data$fc_debt_ratio))/nrow(data)*100)
)

print(comp_stats)

cat('\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('NORMALIZACIÓN Y CÁLCULO ÍNDICE\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

cat('Método: Min-Max normalization → [0, 1]\n')
cat('⚠️  ADVERTENCIA: CH con solo 1/5 componentes (20%) es muy parcial\n')
cat('Fórmula: CH = fc_debt_ratio normalizado (solo 1 componente)\n\n')

# Normalize and calculate
data_calc <- data %>%
  mutate(
    fc_norm = (fc_debt_ratio - min(fc_debt_ratio, na.rm=T)) /
              (max(fc_debt_ratio, na.rm=T) - min(fc_debt_ratio, na.rm=T)),
    CH_index_partial = fc_norm  # Solo 1 componente
  )

cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('ESTADÍSTICAS ÍNDICE CH PARCIAL\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

cat(sprintf('Observaciones totales: %d\n', nrow(data_calc)))
cat(sprintf('Observaciones válidas: %d\n', sum(!is.na(data_calc$CH_index_partial))))
cat(sprintf('Missing: %.1f%%\n\n', sum(is.na(data_calc$CH_index_partial))/nrow(data_calc)*100))

cat(sprintf('Mean:   %.3f\n', mean(data_calc$CH_index_partial, na.rm=TRUE)))
cat(sprintf('SD:     %.3f\n', sd(data_calc$CH_index_partial, na.rm=TRUE)))
cat(sprintf('Min:    %.3f\n', min(data_calc$CH_index_partial, na.rm=TRUE)))
cat(sprintf('Q25:    %.3f\n', quantile(data_calc$CH_index_partial, 0.25, na.rm=TRUE)))
cat(sprintf('Median: %.3f\n', median(data_calc$CH_index_partial, na.rm=TRUE)))
cat(sprintf('Q75:    %.3f\n', quantile(data_calc$CH_index_partial, 0.75, na.rm=TRUE)))
cat(sprintf('Max:    %.3f\n\n', max(data_calc$CH_index_partial, na.rm=TRUE)))

# Ranking by country
ranking <- data_calc %>%
  group_by(iso3, country) %>%
  summarise(
    CH_mean = mean(CH_index_partial, na.rm=TRUE),
    fc_mean = mean(fc_norm, na.rm=TRUE),
    .groups='drop'
  ) %>%
  arrange(desc(CH_mean))

cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('TOP 10 PAÍSES (mayor CH = mayor jerarquía monetaria)\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')
print(head(ranking %>% select(iso3, country, CH_mean), 10))

cat('\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('BOTTOM 10 PAÍSES (menor CH = menor jerarquía monetaria)\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')
print(tail(ranking %>% select(iso3, country, CH_mean), 10))

cat('\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('ANÁLISIS COMPONENTES - TOP 5 PAÍSES\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')
cat('Muestra qué componentes impulsan el CH de cada país:\n')
cat('(NOTA: Solo tenemos fc_debt_ratio, falta el 80% de componentes)\n\n')

top5 <- head(ranking, 5) %>%
  select(iso3, country, CH_mean, fc_mean)

print(top5)

# Save
write_csv(data_calc, 'data/processed/indices_parciales/CH_index_partial.csv')
write_csv(ranking, 'data/processed/indices_parciales/CH_ranking.csv')

cat('\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('✅ ÍNDICE CH PARCIAL CALCULADO\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

cat('📁 Archivos guardados:\n')
cat('  • CH_index_partial.csv - Serie completa con componentes\n')
cat('  • CH_ranking.csv - Promedios por país\n\n')

cat('💡 CONCLUSIONES:\n')
cat('  • Índice MUY parcial con solo 1/5 componentes (20%)\n')
cat('  • CH basado únicamente en fc_debt_ratio\n')
cat('  • Faltantes: swap_access, sdr_weight, fx_reserves, sov_rating\n')
cat('  • PRIORIDAD ALTA: Descargar componentes faltantes para CH funcional\n\n')
