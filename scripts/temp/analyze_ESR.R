library(dplyr)
library(readr)
library(tidyr)

cat('\n╔════════════════════════════════════════════════════════════════╗\n')
cat('║  ANÁLISIS ESR - Cobertura y Estadísticas Descriptivas        ║\n')
cat('╚════════════════════════════════════════════════════════════════╝\n\n')

# Cargar datos
ESR <- read_csv('data/processed/ESR.csv', show_col_types = FALSE)

cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('1. INFORMACIÓN GENERAL\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

cat(sprintf('Países: %d\n', length(unique(ESR$iso3))))
cat(sprintf('Años: %d-%d (%d años)\n', min(ESR$year), max(ESR$year),
            max(ESR$year) - min(ESR$year) + 1))
cat(sprintf('Observaciones totales: %d\n', nrow(ESR)))
cat(sprintf('Observaciones esperadas: %d\n\n',
            length(unique(ESR$iso3)) * (max(ESR$year) - min(ESR$year) + 1)))

cat('Variables ESR:\n')
cat('  1. health_exp_pct_gdp      - Gasto salud % PIB\n')
cat('  2. education_exp_pct_gdp   - Gasto educación % PIB\n')
cat('  3. flfp_rate               - Participación laboral femenina %\n')
cat('  4. mmr_inverted            - Mortalidad materna (invertida, 0-1)\n')
cat('  5. food_production_norm    - Producción alimentos (normalizada, 0-1)\n\n')

cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('2. COBERTURA POR VARIABLE (Missing %)\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

# Cobertura por variable
var_coverage <- data.frame(
  Variable = c('health_exp_pct_gdp', 'education_exp_pct_gdp', 'flfp_rate',
               'mmr_inverted', 'food_production_norm'),
  Missing = c(
    sum(is.na(ESR$health_exp_pct_gdp)),
    sum(is.na(ESR$education_exp_pct_gdp)),
    sum(is.na(ESR$flfp_rate)),
    sum(is.na(ESR$mmr_inverted)),
    sum(is.na(ESR$food_production_norm))
  ),
  Missing_Pct = c(
    sum(is.na(ESR$health_exp_pct_gdp)) / nrow(ESR) * 100,
    sum(is.na(ESR$education_exp_pct_gdp)) / nrow(ESR) * 100,
    sum(is.na(ESR$flfp_rate)) / nrow(ESR) * 100,
    sum(is.na(ESR$mmr_inverted)) / nrow(ESR) * 100,
    sum(is.na(ESR$food_production_norm)) / nrow(ESR) * 100
  ),
  Valid = c(
    sum(!is.na(ESR$health_exp_pct_gdp)),
    sum(!is.na(ESR$education_exp_pct_gdp)),
    sum(!is.na(ESR$flfp_rate)),
    sum(!is.na(ESR$mmr_inverted)),
    sum(!is.na(ESR$food_production_norm))
  )
)

print(var_coverage)

cat('\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('3. ESTADÍSTICAS DESCRIPTIVAS POR VARIABLE\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

# Estadísticas descriptivas
desc_stats <- ESR %>%
  summarise(
    across(
      c(health_exp_pct_gdp, education_exp_pct_gdp, flfp_rate,
        mmr_inverted, food_production_norm),
      list(
        Mean = ~mean(., na.rm = TRUE),
        SD = ~sd(., na.rm = TRUE),
        Min = ~min(., na.rm = TRUE),
        Q25 = ~quantile(., 0.25, na.rm = TRUE),
        Median = ~median(., na.rm = TRUE),
        Q75 = ~quantile(., 0.75, na.rm = TRUE),
        Max = ~max(., na.rm = TRUE)
      ),
      .names = "{.col}_{.fn}"
    )
  )

# Transponer para mejor visualización
desc_long <- desc_stats %>%
  pivot_longer(everything(), names_to = "stat", values_to = "value") %>%
  separate(stat, into = c("variable", "statistic"), sep = "_(?=[^_]+$)") %>%
  pivot_wider(names_from = statistic, values_from = value)

print(desc_long, n = 25)

cat('\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('4. COBERTURA POR PAÍS\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

# Cobertura por país
country_coverage <- ESR %>%
  group_by(iso3, country) %>%
  summarise(
    n_years = n(),
    health_missing = sum(is.na(health_exp_pct_gdp)),
    education_missing = sum(is.na(education_exp_pct_gdp)),
    flfp_missing = sum(is.na(flfp_rate)),
    mmr_missing = sum(is.na(mmr_inverted)),
    food_missing = sum(is.na(food_production_norm)),
    total_missing = health_missing + education_missing + flfp_missing +
                    mmr_missing + food_missing,
    total_possible = n_years * 5,
    missing_pct = total_missing / total_possible * 100,
    .groups = 'drop'
  ) %>%
  arrange(desc(missing_pct))

cat('PAÍSES CON MAYOR MISSING (Top 10):\n\n')
print(country_coverage %>%
      select(iso3, country, missing_pct, health_missing, education_missing,
             flfp_missing, mmr_missing, food_missing) %>%
      head(10))

cat('\n\nPAÍSES CON MENOR MISSING (Top 10):\n\n')
print(country_coverage %>%
      select(iso3, country, missing_pct, health_missing, education_missing,
             flfp_missing, mmr_missing, food_missing) %>%
      tail(10))

cat('\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('5. ANÁLISIS TEMPORAL (Missing por año)\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

# Missing por año
temporal_coverage <- ESR %>%
  group_by(year) %>%
  summarise(
    n_countries = n(),
    health_missing = sum(is.na(health_exp_pct_gdp)),
    education_missing = sum(is.na(education_exp_pct_gdp)),
    flfp_missing = sum(is.na(flfp_rate)),
    mmr_missing = sum(is.na(mmr_inverted)),
    food_missing = sum(is.na(food_production_norm)),
    total_missing_pct = (health_missing + education_missing + flfp_missing +
                        mmr_missing + food_missing) / (n_countries * 5) * 100,
    .groups = 'drop'
  )

cat('Años con MAYOR missing:\n\n')
print(temporal_coverage %>%
      arrange(desc(total_missing_pct)) %>%
      head(5))

cat('\n\nAños con MENOR missing:\n\n')
print(temporal_coverage %>%
      arrange(total_missing_pct) %>%
      head(5))

cat('\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('6. VALORES EXTREMOS Y OUTLIERS\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

# Outliers por variable
cat('Health Expenditure % GDP:\n')
cat(sprintf('  Valores > 15%%: %d observaciones\n',
            sum(ESR$health_exp_pct_gdp > 15, na.rm = TRUE)))
outliers_health <- ESR %>%
  filter(health_exp_pct_gdp > 15) %>%
  select(iso3, country, year, health_exp_pct_gdp) %>%
  arrange(desc(health_exp_pct_gdp))
if(nrow(outliers_health) > 0) {
  cat('\n')
  print(head(outliers_health, 5))
}

cat('\n\nEducation Expenditure % GDP:\n')
cat(sprintf('  Valores > 8%%: %d observaciones\n',
            sum(ESR$education_exp_pct_gdp > 8, na.rm = TRUE)))
outliers_edu <- ESR %>%
  filter(education_exp_pct_gdp > 8) %>%
  select(iso3, country, year, education_exp_pct_gdp) %>%
  arrange(desc(education_exp_pct_gdp))
if(nrow(outliers_edu) > 0) {
  cat('\n')
  print(head(outliers_edu, 5))
}

cat('\n\nFemale Labor Force Participation:\n')
cat(sprintf('  Valores < 30%%: %d observaciones\n',
            sum(ESR$flfp_rate < 30, na.rm = TRUE)))
outliers_flfp <- ESR %>%
  filter(flfp_rate < 30) %>%
  select(iso3, country, year, flfp_rate) %>%
  arrange(flfp_rate)
if(nrow(outliers_flfp) > 0) {
  cat('\n')
  print(head(outliers_flfp, 5))
}

cat('\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('7. OBSERVACIONES CON TODAS LAS VARIABLES COMPLETAS\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

# Observaciones completas
ESR_complete <- ESR %>%
  filter(
    !is.na(health_exp_pct_gdp) &
    !is.na(education_exp_pct_gdp) &
    !is.na(flfp_rate) &
    !is.na(mmr_inverted) &
    !is.na(food_production_norm)
  )

cat(sprintf('Observaciones completas: %d / %d (%.1f%%)\n',
            nrow(ESR_complete), nrow(ESR),
            nrow(ESR_complete) / nrow(ESR) * 100))

# Por país
complete_by_country <- ESR %>%
  mutate(complete = !is.na(health_exp_pct_gdp) &
                    !is.na(education_exp_pct_gdp) &
                    !is.na(flfp_rate) &
                    !is.na(mmr_inverted) &
                    !is.na(food_production_norm)) %>%
  group_by(iso3, country) %>%
  summarise(
    n_years = n(),
    complete_years = sum(complete),
    complete_pct = complete_years / n_years * 100,
    .groups = 'drop'
  ) %>%
  arrange(desc(complete_pct))

cat('\nPaíses con mejor cobertura completa:\n\n')
print(head(complete_by_country %>% select(iso3, country, complete_years, n_years, complete_pct), 10))

cat('\n\nPaíses con peor cobertura completa:\n\n')
print(tail(complete_by_country %>% select(iso3, country, complete_years, n_years, complete_pct), 10))

# Guardar reportes
write_csv(var_coverage, 'data/processed/ESR_variable_coverage.csv')
write_csv(country_coverage, 'data/processed/ESR_country_coverage.csv')
write_csv(temporal_coverage, 'data/processed/ESR_temporal_coverage.csv')
write_csv(complete_by_country, 'data/processed/ESR_completeness_by_country.csv')

cat('\n\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n')
cat('✅ ANÁLISIS COMPLETADO\n')
cat('━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n')

cat('Archivos guardados:\n')
cat('  • ESR.csv\n')
cat('  • ESR_variable_coverage.csv\n')
cat('  • ESR_country_coverage.csv\n')
cat('  • ESR_temporal_coverage.csv\n')
cat('  • ESR_completeness_by_country.csv\n\n')
