# 📥 BASES DE DATOS MANUALES REQUERIDAS - SMC (State Mediating Capacity)

**Fecha**: Marzo 13, 2026
**Fase**: 3 - Completar SMC antes de SDI v2.0

---

## 🎯 RESUMEN EJECUTIVO

Para completar **SMC (State Mediating Capacity)**, necesitamos **5 variables adicionales** que **NO están disponibles en World Bank API**. Estas deben descargarse manualmente de fuentes académicas y organismos especializados.

**Variables ya disponibles (2/7)**:
- ✅ `mva` (Manufacturing Value Added) - World Bank
- ✅ `gfcf_public` (Public Investment, proxy) - World Bank

**Variables pendientes (5/7)**:
- 🔴 `kaopen_inverted` - Chinn-Ito Index (académico)
- 🔴 `cbi_inverted` - Garriga Central Bank Independence (académico)
- 🔴 `fdi_regulation` - OECD FDI Index (organismo internacional)
- 🔴 `monetary_sov` - Ilzetzki-Reinhart-Rogoff (académico)
- 🟡 `public_emp` - OECD.Stat (opcional, cobertura limitada)

**Esfuerzo total estimado**: 3-5 horas

---

## 📊 VARIABLE 1: KAOPEN (Capital Account Openness)

### Definición
Índice de apertura de la cuenta de capitales (Chinn & Ito). Mide restricciones legales a movimientos de capital transfronterizos.

### Fuente Oficial
**Chinn-Ito Index Website**
🌐 http://web.pdx.edu/~ito/Chinn-Ito_website.htm

### Pasos de Descarga

1. **Ir a la página principal**:
   ```
   http://web.pdx.edu/~ito/Chinn-Ito_website.htm
   ```

2. **Buscar sección "Download"** o "Data"

3. **Descargar archivo Excel**:
   - Archivo típico: `kaopen_2022.xls` o similar
   - Contiene: country codes (ISO3), years, kaopen values

4. **Ubicar columnas clave**:
   - `country` o `iso3`: código de país
   - `year`: año
   - `kaopen` o `ka_open`: valor del índice

5. **Guardar como CSV**:
   - Convertir Excel → CSV
   - Guardar en: `data/input/SMC/kaopen_raw.csv`

### Formato Esperado

```csv
iso3,year,kaopen
ARG,1996,0.234
ARG,1997,0.256
...
```

### Cobertura Esperada
- **Países**: ~180 (incluye nuestros 42)
- **Período**: 1970-2022 (posiblemente hasta 2021 o 2020)
- **Frecuencia**: Anual

### Notas Importantes

- ⚠️ **Kaopen varía de -1.86 a +2.44** (no normalizado)
- ⚠️ **Mayor valor = MÁS abierto** (necesitamos invertir para SMC)
- ⚠️ Verificar actualizaciones: dataset se actualiza cada 1-2 años

### Esfuerzo Estimado
⏱️ **15-20 minutos**

### Alternativa si No Disponible
- Usar proxy: `Trade Openness (% GDP)` de World Bank
- Código WB: `NE.TRD.GNFS.ZS`
- **NO recomendado** (mide comercio, no flujos de capital)

---

## 📊 VARIABLE 2: CBI (Central Bank Independence)

### Definición
Índice de independencia del banco central (Garriga 2016). Mide autonomía legal del banco central respecto al gobierno.

### Fuente Oficial
**Central Bank Independence Dataset (Garriga)**
🌐 http://www.acarlogarriga.com/
🌐 https://sites.google.com/site/cagarriga/cbi-data-1970

### Pasos de Descarga

1. **Ir al sitio de Garriga**:
   ```
   http://www.acarlogarriga.com/
   ```
   O buscar: "Garriga Central Bank Independence dataset"

2. **Buscar sección "Data" o "Datasets"**

3. **Descargar archivo**:
   - Puede ser: `.dta` (Stata), `.xls`, `.csv`
   - Título típico: "CBI Dataset 1970-2020" o similar

4. **Si es Stata (.dta)**:
   - Abrir en R:
     ```r
     library(haven)
     cbi <- read_dta("garriga_cbi.dta")
     write_csv(cbi, "data/input/SMC/cbi_raw.csv")
     ```

5. **Ubicar columnas clave**:
   - `country` / `iso3` / `cowcode`: identificador de país
   - `year`: año
   - `cbi` / `lvau` / `lvaw`: índice CBI (varios tipos)
   - Usar preferiblemente: **`lvaw`** (weighted average)

6. **Guardar en**: `data/input/SMC/cbi_raw.csv`

### Formato Esperado

```csv
iso3,year,cbi
ARG,1996,0.45
ARG,1997,0.45
...
```

### Cobertura Esperada
- **Países**: ~180 (incluye nuestros 42)
- **Período**: 1970-2017 (última actualización conocida)
- **Frecuencia**: Anual
- ⚠️ **Advertencia**: CBI cambia poco (reformas legales son raras)

### Notas Importantes

- ⚠️ **CBI varía de 0 a 1** (ya normalizado)
- ⚠️ **Mayor valor = MÁS independiente** (necesitamos invertir para SMC)
- ⚠️ Dataset académico, puede no actualizarse después de 2017-2020

### Esfuerzo Estimado
⏱️ **1 hora** (incluye búsqueda, descarga, conversión si es Stata)

### Alternativa si No Disponible
- **Polity IV** o **Democracy Index** como proxy
- **NO recomendado** (miden democracia, no independencia bancaria)
- Última opción: **Excluir de SMC**

---

## 📊 VARIABLE 3: FDI REGULATION (OECD FDI Regulatory Restrictiveness Index)

### Definición
Índice de restricciones regulatorias a la inversión extranjera directa (OECD). Mide barreras legales/administrativas a FDI.

### Fuente Oficial
**OECD FDI Regulatory Restrictiveness Index**
🌐 https://stats.oecd.org/Index.aspx?DataSetCode=FDIINDEX
🌐 https://www.oecd.org/investment/fdiindex.htm

### Pasos de Descarga

1. **Opción A: OECD.Stat (Recomendado)**

   ```
   https://stats.oecd.org/Index.aspx?DataSetCode=FDIINDEX
   ```

   - Click "Export" → "Text file (CSV)"
   - Seleccionar:
     - Countries: All (incluye no-OECD)
     - Time: 1997-2023
     - Measure: "Total FDI Index"

2. **Opción B: Descarga directa desde sitio OECD**

   ```
   https://www.oecd.org/investment/fdiindex.htm
   ```

   - Buscar "Download data" o "Excel file"
   - Archivo típico: `FDI_Index.xlsx`

3. **Guardar en**: `data/input/SMC/fdi_regulation_raw.csv`

### Formato Esperado

```csv
iso3,year,fdi_index
ARG,1997,0.098
ARG,2003,0.082
...
```

### Cobertura Esperada
- **Países**: ~80 (OECD + principales no-OECD)
- **Período**: 1997-2023
- **Frecuencia**: Irregular (1997, 2003, 2006, 2010, 2012, 2014, 2016, 2018, 2020, 2022)
- ⚠️ **NO es serie continua anual**

### Notas Importantes

- ⚠️ **FDI Index varía de 0 a 1**
- ⚠️ **Mayor valor = MÁS restrictivo** (ya orientado correctamente para SMC)
- ⚠️ **Cobertura limitada a ~25 de nuestros 42 países**
- ⚠️ Países NO-OECD pueden faltar: BOL, PRY, ECU, URY, EGY, VNM, etc.

### Países de Nuestro Dataset en OECD FDI Index

**Esperados (>80% probabilidad)**:
- OECD: AUS, AUT, BEL, CAN, CHL, COL, CRI, DEU, DNK, ESP, FIN, FRA, GBR, IRL, ITA, JPN, KOR, MEX, NLD, NOR, NZL, SWE, CHE, TUR, USA
- No-OECD con datos: ARG, BRA, CHN, IND, IDN, RUS, ZAF

**Probablemente ausentes**:
- BOL, ECU, EGY, MYS, PER, PHL, PRY, THA, URY, VNM

### Esfuerzo Estimado
⏱️ **30-45 minutos**

### Alternativa si No Disponible
- **UNCTAD Investment Policy Monitor** (menos estructurado)
- **Fraser Institute Economic Freedom** (proxy débil)
- Última opción: **Excluir de SMC** o **codificar manualmente para países faltantes**

---

## 📊 VARIABLE 4: MONETARY SOVEREIGNTY (Ilzetzki-Reinhart-Rogoff)

### Definición
Clasificación de regímenes cambiarios (Ilzetzki, Reinhart, Rogoff 2019). Mide autonomía en política monetaria según tipo de régimen cambiario.

### Fuente Oficial
**Exchange Rate Arrangements Entering the 21st Century**
🌐 https://www.ilzetzki.com/irr-data
🌐 http://www.carmenreinhart.com/data/

### Pasos de Descarga

1. **Ir al sitio de Ilzetzki**:
   ```
   https://www.ilzetzki.com/irr-data
   ```

2. **Descargar archivo principal**:
   - Archivo: `ERR_Annual.xlsx` o similar
   - Contiene clasificación anual de regímenes cambiarios

3. **Si no está disponible, ir a sitio de Reinhart**:
   ```
   http://www.carmenreinhart.com/data/
   ```
   - Buscar "Exchange Rate Arrangements"
   - Descargar dataset completo

4. **Ubicar columnas clave**:
   - `country` / `iso3`: código de país
   - `year`: año
   - `coarse` o `fine`: clasificación de régimen (1-14)
     - 1 = No separate legal tender
     - 2 = Pre announced peg or currency board
     - ...
     - 13 = Freely falling
     - 14 = Dual market

5. **Codificar a monetary_sov**:
   ```
   Regímenes con ALTA soberanía (0.8-1.0):
   - Freely floating (11)
   - Managed floating (8-10)

   Regímenes con BAJA soberanía (0.0-0.3):
   - No separate legal tender (1)
   - Currency board (2)
   - Conventional peg (3-5)
   ```

6. **Guardar en**: `data/input/SMC/monetary_sov_raw.csv`

### Formato Esperado

```csv
iso3,year,regime_coarse,monetary_sov
ARG,1996,3,0.2
ARG,1997,3,0.2
ARG,2002,13,0.5
...
```

### Cobertura Esperada
- **Países**: ~150-180 (incluye nuestros 42)
- **Período**: 1946-2019 (última actualización conocida)
- **Frecuencia**: Anual (mensual en versión completa)

### Notas Importantes

- ⚠️ **Requiere codificación manual**: régimen → monetary_sov [0,1]
- ⚠️ **Puede no incluir actualizaciones post-2019**
- ⚠️ **Clasificación es interpretativa** (no mecánica)
- ⚠️ Países con "Freely falling" (crisis) necesitan tratamiento especial

### Esquema de Codificación Sugerido

```r
monetary_sov = case_when(
  regime_coarse == 1 ~ 0.0,   # No currency
  regime_coarse == 2 ~ 0.1,   # Currency board
  regime_coarse %in% 3:5 ~ 0.2,  # Pegs
  regime_coarse %in% 6:7 ~ 0.4,  # Crawling pegs
  regime_coarse %in% 8:10 ~ 0.7, # Managed floating
  regime_coarse == 11 ~ 1.0,     # Free floating
  regime_coarse == 13 ~ 0.5,     # Freely falling (crisis, asignar medio)
  TRUE ~ NA_real_
)
```

### Esfuerzo Estimado
⏱️ **2-3 horas** (incluye descarga, comprensión, codificación)

### Alternativa si No Disponible
- **IMF AREAER** (Annual Report on Exchange Arrangements)
- **Reinhart-Rogoff Natural Classification** (versión anterior)
- Última opción: **Excluir de SMC**

---

## 📊 VARIABLE 5: PUBLIC EMPLOYMENT (Empleo público % empleo total)

### Definición
Participación del empleo público en el empleo total. Mide capacidad administrativa del estado.

### Fuente Oficial
**OECD Government at a Glance**
🌐 https://stats.oecd.org/
🌐 https://www.oecd.org/gov/govataglance.htm

### Pasos de Descarga

1. **Ir a OECD.Stat**:
   ```
   https://stats.oecd.org/
   ```

2. **Buscar**: "Public employment"

3. **Navegar a**:
   - Labour → Public Sector Employment → General Government Employment

4. **Seleccionar**:
   - Countries: All
   - Time: 1996-2023
   - Measure: "% of total employment"

5. **Export → CSV**

6. **Guardar en**: `data/input/SMC/public_emp_raw.csv`

### Formato Esperado

```csv
iso3,year,public_emp_pct
AUT,2000,15.2
AUT,2001,15.4
...
```

### Cobertura Esperada
- **Países**: ~36 OECD (solo ~15-20 de nuestros 42)
- **Período**: Variable por país (2000-2023 típicamente)
- **Frecuencia**: Anual (pero con gaps)

### Notas Importantes

- ⚠️ **Cobertura LIMITADA a países OECD**
- ⚠️ **Países NO-OECD probablemente ausentes**: ARG, BOL, BRA, CHN, EGY, IDN, IND, MYS, PER, PHL, PRY, RUS, THA, URY, VNM, ZAF
- ⚠️ **Definiciones varían por país** (general government vs. central government)
- ⚠️ **NO es variable crítica para SMC** (puede excluirse)

### Países de Nuestro Dataset Probablemente Disponibles

**Alta probabilidad (OECD)**:
- AUS, AUT, BEL, CAN, CHL, COL, CRI, DEU, DNK, ESP, FIN, FRA, GBR, IRL, ITA, JPN, KOR, MEX, NLD, NOR, NZL, SWE, CHE, TUR, USA

**Baja/Nula probabilidad**:
- ARG, BOL, BRA, CHN, ECU, EGY, IDN, IND, MYS, PER, PHL, PRY, RUS, THA, URY, VNM, ZAF

### Esfuerzo Estimado
⏱️ **1 hora** (descarga + limpieza)

### Alternativa si No Disponible
- **ILO ILOSTAT** (empleo por sector)
- **World Bank Government Wage Bill % GDP** (proxy indirecto)
- **Recomendado**: **EXCLUIR de SMC** debido a baja cobertura

---

## 🗂️ ESTRUCTURA DE ARCHIVOS ESPERADA

### Directorio de Descarga

```
data/input/SMC/
├── mva.csv                      # ✅ Ya descargado (World Bank)
├── gfcf_public.csv              # ✅ Ya descargado (World Bank)
├── kaopen_raw.csv               # 🔴 Descargar manualmente
├── cbi_raw.csv                  # 🔴 Descargar manualmente
├── fdi_regulation_raw.csv       # 🔴 Descargar manualmente
├── monetary_sov_raw.csv         # 🔴 Descargar manualmente
└── public_emp_raw.csv           # 🟡 Opcional (baja cobertura)
```

### Scripts de Procesamiento

Luego de descargar, ejecutaremos scripts que:
1. Limpian y normalizan cada dataset
2. Filtran solo nuestros 42 países
3. Filtran período 1996-2023
4. Normalizan a [0, 1]
5. Invierten variables donde sea necesario (KAOPEN, CBI)
6. Guardan en `data/input/SMC/[variable]_clean.csv`

---

## ⏱️ CRONOGRAMA DE DESCARGA

### Sesión 1 (1-1.5 horas) - Variables Académicas Simples
1. ✅ KAOPEN (15-20 min)
2. ✅ FDI Regulation (30-45 min)

### Sesión 2 (2-3 horas) - Variables Académicas Complejas
3. ✅ CBI (1 hora)
4. ✅ Monetary Sovereignty (2-3 horas)

### Sesión 3 (1 hora) - Variable Opcional
5. 🟡 Public Employment (1 hora) - **Solo si hay tiempo**

---

## 🚨 DECISIONES CRÍTICAS

### ¿Qué hacer si una variable NO está disponible?

| Variable | Prioridad | Acción si No Disponible |
|----------|-----------|-------------------------|
| **KAOPEN** | 🔴 ALTA | Intentar proxy (Trade Openness), si no → EXCLUIR |
| **CBI** | 🟡 MEDIA | EXCLUIR (no hay buen proxy) |
| **FDI Regulation** | 🟡 MEDIA | EXCLUIR o codificar manualmente países faltantes |
| **Monetary Sov** | 🔴 ALTA | Buscar Reinhart-Rogoff anterior, si no → EXCLUIR |
| **Public Emp** | 🟢 BAJA | EXCLUIR (cobertura limitada a OECD) |

### ¿Cuántas variables mínimas necesitamos para SMC funcional?

- **Óptimo**: 7/7 variables (100%)
- **Aceptable**: 5/7 variables (mva, gfcf_public, kaopen, cbi, monetary_sov)
- **Mínimo funcional**: 4/7 variables (mva, gfcf_public, kaopen, monetary_sov)

**Decisión**: Si logramos **≥4 variables**, SMC es funcional y procedemos a SDI v2.0.

---

## 📋 CHECKLIST DE DESCARGA

Usar este checklist durante las sesiones de descarga:

```
SMC - DESCARGA MANUAL DE VARIABLES
═══════════════════════════════════════════════════════════════

Variables World Bank (ya descargadas):
✅ mva (Manufacturing Value Added)
✅ gfcf_public (Public Investment, proxy)

Variables manuales CRÍTICAS:
☐ kaopen_raw.csv
  - Fuente: http://web.pdx.edu/~ito/Chinn-Ito_website.htm
  - Formato: CSV con iso3, year, kaopen
  - Guardado en: data/input/SMC/kaopen_raw.csv
  - ✅ Verificado: columnas correctas, 42 países presentes

☐ monetary_sov_raw.csv
  - Fuente: https://www.ilzetzki.com/irr-data
  - Formato: CSV con iso3, year, regime_coarse
  - Guardado en: data/input/SMC/monetary_sov_raw.csv
  - ✅ Verificado: requiere codificación a [0,1]

Variables manuales MEDIA PRIORIDAD:
☐ cbi_raw.csv
  - Fuente: http://www.acarlogarriga.com/
  - Formato: CSV con iso3, year, cbi
  - Guardado en: data/input/SMC/cbi_raw.csv
  - ✅ Verificado: columnas correctas

☐ fdi_regulation_raw.csv
  - Fuente: https://stats.oecd.org/Index.aspx?DataSetCode=FDIINDEX
  - Formato: CSV con iso3, year, fdi_index
  - Guardado en: data/input/SMC/fdi_regulation_raw.csv
  - ✅ Verificado: cobertura parcial esperada

Variable OPCIONAL (baja cobertura):
☐ public_emp_raw.csv
  - Fuente: https://stats.oecd.org/
  - Solo si tiempo disponible
```

---

## 🎯 PRÓXIMOS PASOS

### AHORA (Antes de continuar con Fase 3):
1. **Revisar este documento**
2. **Decidir qué variables descargar** (¿todas? ¿solo críticas?)
3. **Asignar tiempo** para sesiones de descarga manual

### DESPUÉS (Una vez descargados los datos):
1. Ejecutar scripts de limpieza por variable
2. Generar `SMC.csv` base integrada
3. Ejecutar `analyze_SMC_complete.R`
4. Proceder a Fase 4: Integración ESR→DD, CH→FD, SMC→SDI v2.0

---

**Fin del documento**

📧 Preguntas o dudas: revisar URLs antes de descargar, pueden haber cambiado.

🔄 **Última actualización**: 2026-03-13
