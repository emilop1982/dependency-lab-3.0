# SDI VERSIONS SYSTEMATIC COMPARISON
**Generated:** 2026-03-30

## Coverage Summary

| Version | Obs | Countries | Years | Mean | Range |
|---------|-----|-----------|-------|------|-------|
| SDI_old | 847 | 31 | 1996-2023 | 0.483 | [0.000, 1.000] |
| SDI (v1.5) | 856 | 31 | 1996-2023 | 0.483 | [0.000, 1.000] |
| SDI_v2.0 | 828 | 30 | 1996-2023 | 0.440 | [0.000, 1.000] |
| SDI_US | 1189 | 42 | 1995-2023 | 1.152 | [0.08, 3.01] |

## Key Findings

- **SDI_old vs SDI (v1.5):** Correlation = 1.0000 (nearly identical)
- **SDI (v1.5) vs SDI_v2.0:** Correlation = 0.9382
- **Mean difference (v2.0 - v1.5):** -0.0441
- **Countries with data:** SDI_US has 12 more countries than v2.0

## Recommendations

1. **SDI_old**: Obsolete, functionally identical to SDI v1.5 → **REMOVE**
2. **SDI (v1.5)**: Current standard → **KEEP**
3. **SDI_v2.0**: Latest version with CH/ESR adjustments → **KEEP**
4. **SDI_US**: Unscaled version, different scale → **REMOVE** (or document separately)

## Files Generated

- SDI_versions_coverage.csv
- SDI_versions_by_country.csv
- SDI_versions_correlations.csv
- SDI_v15_vs_v20_differences.csv
- SDI_versions_time_series_examples.csv
- SDI_US_scaling_analysis.csv

