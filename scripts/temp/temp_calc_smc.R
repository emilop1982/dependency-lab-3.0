library(dplyr)
library(readr)

cat('\n╔═══════════════════════════════════════════════════════════════╗\n')
cat('║  ÍNDICE SMC PARCIAL - Análisis por Componente                ║\n')
cat('╚═══════════════════════════════════════════════════════════════╝\n\n')

# Load data
data <- read_csv('data/input/consolidated_v1_minima.csv', show_col_types = FALSE)

cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('COMPONENTES SMC (State Mediating Capacity)\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

cat('✅ DISPONIBLES (2/7 = 29%):\n')
cat('  1. mva_pct_gdp                - Valor agregado manufactura % PIB\n')
cat('  2. gfcf_public_pct_gdp        - Inversión pública % PIB (PROXY: 20% de total)\n\n')

cat('❌ FALTANTES (5/7 = 71%):\n')
cat('  3. public_emp_pct             - Empleo público % empleo total (OECD)\n')
cat('  4. cbi_inverted               - Independencia banco central invertida (Garriga)\n')
cat('  5. kaopen_inverted            - Apertura cuenta capital invertida (Chinn-Ito)\n')
cat('  6. fdi_regulation_index       - Restricciones a IED (OECD)\n')
cat('  7. monetary_sov_index         - Soberanía monetaria compuesta\n\n')

cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('ESTADÍSTICAS POR COMPONENTE (valores originales)\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

comp_stats <- data.frame(
  Variable = c('mva', 'gfcf_public'),
  Mean = c(
    mean(data$mva_pct_gdp, na.rm=TRUE),
    mean(data$gfcf_public_pct_gdp, na.rm=TRUE)
  ),
  SD = c(
    sd(data$mva_pct_gdp, na.rm=TRUE),
    sd(data$gfcf_public_pct_gdp, na.rm=TRUE)
  ),
  Missing_Pct = c(
    sum(is.na(data$mva_pct_gdp))/nrow(data)*100,
    sum(is.na(data$gfcf_public_pct_gdp))/nrow(data)*100
  )
)

print(comp_stats)

cat('\n⚠️  ADVERTENCIA: gfcf_public es un PROXY (20% de inversión total)\n')
cat('    No es dato real de inversión pública.\n\n')

cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('NORMALIZACIÓN Y CÁLCULO ÍNDICE\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

cat('Método: Min-Max normalization → [0, 1]\n')
cat('⚠️  ADVERTENCIA: SMC con solo 2/7 componentes (29%) es muy parcial\n')
cat('Fórmula: SMC = promedio de 2 componentes normalizados\n\n')

# Normalize and calculate
data_calc <- data %>%
  mutate(
    mva_norm = (mva_pct_gdp - min(mva_pct_gdp, na.rm=T)) /
               (max(mva_pct_gdp, na.rm=T) - min(mva_pct_gdp, na.rm=T)),
    gfcf_norm = (gfcf_public_pct_gdp - min(gfcf_public_pct_gdp, na.rm=T)) /
                (max(gfcf_public_pct_gdp, na.rm=T) - min(gfcf_public_pct_gdp, na.rm=T)),
    SMC_index_partial = (mva_norm + gfcf_norm) / 2
  )

cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('ESTADÍSTICAS ÍNDICE SMC PARCIAL\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

cat(sprintf('Observaciones totales: %d\n', nrow(data_calc)))
cat(sprintf('Observaciones válidas: %d\n', sum(!is.na(data_calc$SMC_index_partial))))
cat(sprintf('Missing: %.1f%%\n\n', sum(is.na(data_calc$SMC_index_partial))/nrow(data_calc)*100))

cat(sprintf('Mean:   %.3f\n', mean(data_calc$SMC_index_partial, na.rm=TRUE)))
cat(sprintf('SD:     %.3f\n', sd(data_calc$SMC_index_partial, na.rm=TRUE)))
cat(sprintf('Min:    %.3f\n', min(data_calc$SMC_index_partial, na.rm=TRUE)))
cat(sprintf('Q25:    %.3f\n', quantile(data_calc$SMC_index_partial, 0.25, na.rm=TRUE)))
cat(sprintf('Median: %.3f\n', median(data_calc$SMC_index_partial, na.rm=TRUE)))
cat(sprintf('Q75:    %.3f\n', quantile(data_calc$SMC_index_partial, 0.75, na.rm=TRUE)))
cat(sprintf('Max:    %.3f\n\n', max(data_calc$SMC_index_partial, na.rm=TRUE)))

# Ranking by country
ranking <- data_calc %>%
  group_by(iso3, country) %>%
  summarise(
    SMC_mean = mean(SMC_index_partial, na.rm=TRUE),
    mva_mean = mean(mva_norm, na.rm=TRUE),
    gfcf_mean = mean(gfcf_norm, na.rm=TRUE),
    .groups='drop'
  ) %>%
  arrange(desc(SMC_mean))

cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('TOP 10 PAÍSES (mayor SMC = mayor capacidad mediadora del estado)\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')
print(head(ranking %>% select(iso3, country, SMC_mean), 10))

cat('\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('BOTTOM 10 PAÍSES (menor SMC = menor capacidad mediadora del estado)\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')
print(tail(ranking %>% select(iso3, country, SMC_mean), 10))

cat('\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('ANÁLISIS COMPONENTES - TOP 5 PAÍSES\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')
cat('Muestra qué componentes impulsan el SMC de cada país:\n')
cat('(NOTA: Solo tenemos 2 componentes, falta el 71%)\n\n')

top5 <- head(ranking, 5) %>%
  select(iso3, country, SMC_mean, mva_mean, gfcf_mean)

print(top5)

# Save
write_csv(data_calc, 'data/processed/indices_parciales/SMC_index_partial.csv')
write_csv(ranking, 'data/processed/indices_parciales/SMC_ranking.csv')

cat('\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('✅ ÍNDICE SMC PARCIAL CALCULADO\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

cat('📁 Archivos guardados:\n')
cat('  • SMC_index_partial.csv - Serie completa con componentes\n')
cat('  • SMC_ranking.csv - Promedios por país\n\n')

cat('💡 CONCLUSIONES:\n')
cat('  • Índice MUY parcial con solo 2/7 componentes (29%)\n')
cat('  • gfcf_public es PROXY (20% de total), no dato real\n')
cat('  • Componente más fuerte: mva_pct_gdp (2.9% missing)\n')
cat('  • Faltantes: public_emp, cbi, kaopen, fdi_reg, monetary_sov\n')
cat('  • PRIORIDAD ALTA: Descargar datasets académicos (KAOPEN, CBI, FDI)\n\n')
