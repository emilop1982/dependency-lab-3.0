# ❗ PROBLEMAS CRÍTICOS DE DATOS - SDI v2.0

**Fecha**: Marzo 11, 2026
**Estado**: VERSIÓN MÍNIMA (9/20 variables)

---

## 🚨 PROBLEMA #1: CH INUTILIZABLE (CRÍTICO)

### Descripción

**CH (Currency Hierarchy) tiene solo 1/5 componentes (20%)**

Componente disponible:
- ✅ fc_debt_ratio (deuda externa/total)

Componentes faltantes (80%):
- ❌ swap_access (acceso líneas swap Fed/ECB/PBOC)
- ❌ sdr_weight (peso en canasta SDR)
- ❌ fx_reserves_share (participación en reservas globales)
- ❌ sov_rating_norm (rating soberano)

### Impacto

**BLOQUEANTE TOTAL para SDI v2.0**

1. CH no captura jerarquía monetaria real
   - USA aparece con CH=0.000 (debería ser CH~1.0)
   - Thailand aparece con CH=0.894 (debería ser bajo)

2. No se puede calcular **FD_adj = FD × (1 + 0.5 × (1 - CH))**
   - Fórmula requiere CH funcional
   - Sin CH, no hay SDI v2.0

3. fc_debt_ratio mide **dependencia financiera**, no jerarquía monetaria
   - Solo captura deuda, no posición en sistema monetario internacional

### Análisis de Rankings Actuales (INCORRECTOS)

```
TOP CH (incorrecto):
1. Thailand    0.894  ❌ NO es moneda hegemónica
2. Russia      0.787  ❌ NO es moneda hegemónica
3. Turkey      0.667  ❌ NO es moneda hegemónica

BOTTOM CH (incorrecto):
40. Sweden     0.000  ❌ Debería ser media (EUR zona)
41. Norway     0.000  ❌ Debería ser media-baja
42. USA        0.000  ❌ Debería ser TOP absoluto (USD es hegemónico)
```

### Componentes que Faltan y su Importancia

#### swap_access (CRÍTICO)
**¿Qué captura?**: Acceso a liquidez ilimitada de bancos centrales

**Países con acceso permanente** (Standing swap lines Fed):
- USA, Eurozone, UK, Japan, Switzerland, Canada

**Importancia**: Diferencia jerarquía TOP de resto
- Con swap lines: Nunca crisis liquidez USD/EUR
- Sin swap lines: Vulnerables a shock liquidez internacional

**Fuente**: Fed announcements (datos públicos)
**Esfuerzo**: 1 hora codificación manual (valores estables)

---

#### sdr_weight (CRÍTICO)
**¿Qué captura?**: Reconocimiento FMI como moneda de reserva

**Monedas en canasta SDR** (2023-2027):
- USD: 43.38%
- EUR: 29.31%
- CNY: 12.28%
- JPY: 7.59%
- GBP: 7.44%
- Resto: 0%

**Importancia**: Solo 5 monedas reconocidas como reserva global

**Fuente**: IMF SDR Valuation (público)
**Esfuerzo**: 30 min codificación manual (valores estables 5 años)

---

#### fx_reserves_share (IMPORTANTE)
**¿Qué captura?**: Uso real como moneda de reserva internacional

**Shares globales** (IMF COFER 2023):
- USD: ~60%
- EUR: ~20%
- JPY: ~6%
- GBP: ~5%
- CNY: ~3%
- Otros: ~6%

**Importancia**: Mide uso real vs reconocimiento formal

**Fuente**: IMF COFER (descargable Excel)
**Esfuerzo**: 1 hora descarga + asignación a países

---

#### sov_rating_norm (COMPLEMENTARIO)
**¿Qué captura?**: Credibilidad crediticia internacional

**Importancia**: Correlaciona con jerarquía pero no la determina
- Útil pero no esencial para CH funcional

**Fuente**: Trading Economics (web scraping) o datasets académicos
**Esfuerzo**: 2 horas scraping o búsqueda dataset

---

### Soluciones Propuestas

#### OPCIÓN A: Mínimo Funcional (3/5 componentes) - 2.5 horas

Incluir:
1. ✅ fc_debt_ratio (ya tenemos)
2. 📝 swap_access (1 hora codificación manual)
3. 📝 sdr_weight (30 min codificación manual)
4. 📥 fx_reserves_share (1 hora descarga COFER)

Excluir:
- sov_rating_norm (opcional)

**Resultado**: CH 4/5 (80%) funcional
**Esfuerzo**: 2.5 horas
**Recomendación**: ✅ EJECUTAR

---

#### OPCIÓN B: Completo (5/5 componentes) - 4.5 horas

Opción A + sov_rating

**Resultado**: CH 5/5 (100%)
**Esfuerzo**: 4.5 horas
**Recomendación**: Solo si se requiere perfección

---

#### OPCIÓN C: Solo datasets descargables (2/5) - 1 hora

Incluir:
1. ✅ fc_debt_ratio
2. 📥 fx_reserves_share (COFER)

Excluir codificación manual

**Resultado**: CH 2/5 (40%) - sigue insuficiente
**Recomendación**: ❌ NO SUFICIENTE

---

## 🚨 PROBLEMA #2: ESR ALTA MISSING POR SLUMS (SEVERO)

### Descripción

**ESR tiene 72.5% missing** debido a variable slums (65.1% missing)

Componentes ESR:
- ✅ health_exp (14.3% missing)
- ✅ education_exp (26.4% missing)
- ✅ flfp (0% missing)
- ✅ mmr (0% missing)
- ✅ food_production (3.9% missing)
- ⚠️ **slums (65.1% missing)** ← PROBLEMA

Faltantes:
- ❌ social_prot (no descargado)
- ❌ uhc_index (no descargado)

### Impacto

**SEVERO pero NO bloqueante**

1. ESR solo válido para 323/1,176 observaciones (27.5%)
2. Muchos países sin ESR en años recientes
3. No se puede calcular **DD_adj = DD × (1 + 0.5 × (1 - ESR))** para muchos casos

### Análisis Cobertura por País

Países con **mejor cobertura ESR** (menos missing):
- Países desarrollados OECD: ~80% cobertura
- Algunos emergentes: ~60% cobertura

Países con **peor cobertura ESR** (más missing):
- Pequeños países en desarrollo: ~20% cobertura
- Causado principalmente por slums missing

### ¿Por qué slums tiene 65% missing?

**World Bank EN.POP.SLUM.UR.ZS es esporádico**

- No se reporta anualmente
- Solo países con encuestas vivienda periódicas
- Típicamente: 1 dato cada 5-10 años

Ejemplo cobertura temporal:
```
Argentina: 1996, 2001, 2006, 2012 (4/28 años = 14%)
Bolivia:   2001, 2009, 2018 (3/28 = 11%)
USA:       Missing completo (0%)
```

### Soluciones Propuestas

#### OPCIÓN A: ESR sin slums (5/8 componentes) - 30 min

**Nuevo cálculo**:
```r
ESR = (health + education + flfp + mmr + food_production) / 5
```

**Resultado**:
- Cobertura: ~85% observaciones válidas (vs 27.5% actual)
- Missing baja a ~15%
- Pierde dimensión vivienda

**Pro**:
- Cobertura mucho mejor
- Suficiente para análisis

**Contra**:
- Concepto incompleto (sin vivienda)
- ESR 5/8 (62.5%)

**Recomendación**: ✅ EJECUTAR para análisis exploratorio

---

#### OPCIÓN B: Buscar proxy vivienda - 3-4 horas

**Fuentes alternativas**:
- ONU-Habitat Global Urban Indicators
- DHS (Demographic Health Surveys) - vivienda informal
- IPUMS International - housing quality

**Resultado**:
- Posiblemente mejor cobertura
- Más trabajo investigación

**Pro**: Mantiene concepto vivienda
**Contra**: Requiere investigación adicional

**Recomendación**: Solo si Opción A insuficiente

---

#### OPCIÓN C: Interpolación slums - 1 hora

Interpolar valores missing entre observaciones disponibles

**Resultado**: Slums con ~30% missing (vs 65%)

**Pro**: Aumenta cobertura
**Contra**: Valores interpolados, no reales

**Recomendación**: ⚠️ Solo si aceptable usar datos interpolados

---

#### OPCIÓN D: Aceptar limitación - 0 horas

Usar ESR con slums solo para países/años disponibles

**Resultado**: ESR 6/8 pero solo 323 observaciones válidas

**Pro**: Mantiene concepto completo
**Contra**: Muchos países sin ESR

**Recomendación**: ❌ NO - cobertura muy baja

---

## 🚨 PROBLEMA #3: SMC MUY PARCIAL + PROXY (MODERADO)

### Descripción

**SMC tiene solo 2/7 componentes (29%)**, y 1 es proxy

Componentes disponibles:
- ✅ mva_pct_gdp (2.9% missing) - REAL
- ⚠️ gfcf_public (0.3% missing) - **PROXY** (20% de total)

Faltantes (71%):
- ❌ public_emp_pct
- ❌ cbi_inverted
- ❌ kaopen_inverted
- ❌ fdi_regulation_index
- ❌ monetary_sov_index

### Impacto

**MODERADO - SMC funciona pero muy incompleto**

1. SMC solo captura industrialización (mva) + inversión pública (proxy)
2. Falta dimensiones clave:
   - Autonomía monetaria (cbi, monetary_sov)
   - Control capital (kaopen, fdi_regulation)
   - Tamaño estado (public_emp)

3. gfcf_public es PROXY (20% de GFCF total)
   - No es dato real de inversión pública
   - Proporción pública/privada varía por país

### Problema del Proxy gfcf_public

**Supuesto**: Inversión pública = 20% de GFCF total

**Realidad** (datos OECD reales):
- Noruega: ~35% público
- USA: ~15% público
- Japón: ~25% público
- Chile: ~18% público

**Consecuencia**: Subestima países con mayor inversión pública, sobreestima otros

### Soluciones Propuestas

#### OPCIÓN A: Expandir SMC con datasets académicos - 2 horas

**Datasets descargables**:

1. **KAOPEN** (Chinn-Ito Index)
   - URL: http://web.pdx.edu/~ito/Chinn-Ito_website.htm
   - Formato: Excel descargable
   - Cobertura: ~180 países, 1970-2022
   - **Esfuerzo**: 15 min descarga + importación

2. **FDI Regulation** (OECD)
   - URL: https://www.oecd.org/investment/fdiindex.htm
   - Formato: Excel o OECD.Stat
   - Cobertura: ~85 países, 1997-2023
   - **Esfuerzo**: 30 min descarga

3. **CBI** (Garriga Central Bank Independence)
   - Fuente: Harvard Dataverse
   - Formato: Stata .dta
   - Cobertura: ~180 países, 1970-2012
   - **Esfuerzo**: 1 hora descarga + importación + actualización

**Resultado**: SMC 5/7 (71%)

**Recomendación**: ✅ EJECUTAR (VERSIÓN EXPANDIDA)

---

#### OPCIÓN B: Buscar datos GFCF público real - 2 horas

**Fuentes**:
- OECD.Stat Government Investment
- IMF Government Finance Statistics
- Datos nacionales tesoros/ministerios

**Resultado**: gfcf_public real (no proxy)

**Cobertura esperada**: ~35 países OECD + algunos emergentes

**Recomendación**: ⚠️ Complementario a Opción A

---

## 📊 RESUMEN PRIORIDADES

### 🔴 PRIORIDAD CRÍTICA: CH funcional

**Problema**: CH inutilizable (1/5 componentes)
**Impacto**: Bloquea SDI v2.0 completo
**Solución**: Codificar swap_access + sdr_weight + descargar COFER
**Esfuerzo**: 2.5 horas
**Recomendación**: **EJECUTAR INMEDIATAMENTE**

---

### 🟠 PRIORIDAD ALTA: ESR cobertura

**Problema**: ESR 72.5% missing por slums
**Impacto**: ESR solo válido para 323/1,176 observaciones
**Solución**: Calcular ESR sin slums (5/8 componentes)
**Esfuerzo**: 30 minutos
**Recomendación**: **EJECUTAR**

---

### 🟡 PRIORIDAD MEDIA: SMC expandido

**Problema**: SMC muy parcial (2/7), 1 componente es proxy
**Impacto**: SMC funciona pero muy incompleto
**Solución**: Descargar KAOPEN + CBI + FDI (datasets académicos)
**Esfuerzo**: 2 horas
**Recomendación**: **EJECUTAR después de CH y ESR**

---

## 🎯 PLAN DE ACCIÓN RECOMENDADO

### FASE 1: Resolver bloqueos críticos (3 horas)

**Objetivo**: CH funcional + ESR con mejor cobertura

1. ✅ Codificar swap_access manualmente (1 hora)
   - Standing swap lines: USA, EUR, UK, JPN, CHE, CAN
   - Temporal swaps: Consultar Fed announcements 2008, 2020

2. ✅ Codificar sdr_weight manualmente (30 min)
   - Pesos SDR 2023: USD 43.38%, EUR 29.31%, CNY 12.28%, JPY 7.59%, GBP 7.44%

3. ✅ Descargar IMF COFER fx_reserves_share (1 hora)
   - https://data.imf.org/?sk=E6A5F467-C14B-4AA8-9F6D-5A09EC4E62A4

4. ✅ Recalcular ESR sin slums (30 min)
   - ESR = (health + education + flfp + mmr + food) / 5

**Resultado**:
- CH: 4/5 (80%) ✅ FUNCIONAL
- ESR: 5/8 (62.5%) con ~85% cobertura ✅ FUNCIONAL
- SMC: 2/7 (29%) ⚠️ Sigue parcial

**Estado**: SDI v2.0 PARCIALMENTE FUNCIONAL

---

### FASE 2: Expandir SMC (2 horas)

**Objetivo**: SMC completo (5/7)

1. ✅ Descargar KAOPEN (15 min)
2. ✅ Descargar OECD FDI Regulation (30 min)
3. ✅ Descargar Garriga CBI (1 hora)
4. ✅ Recalcular SMC con 5 componentes (15 min)

**Resultado**:
- CH: 4/5 (80%) ✅
- ESR: 5/8 (62.5%) ✅
- SMC: 5/7 (71%) ✅ FUNCIONAL

**Estado**: SDI v2.0 FUNCIONAL COMPLETO

---

### FASE 3 (Opcional): Perfeccionar (3-4 horas)

1. Buscar proxy vivienda para ESR (3 horas)
2. Descargar sov_rating para CH (2 horas)
3. Buscar GFCF público real (2 horas)
4. Codificar public_emp + monetary_sov para SMC (3 horas)

**Resultado**: Indices más completos
**Recomendación**: Solo si Fase 1+2 insuficiente

---

## ✅ ARCHIVOS DE REFERENCIA

Documentación creada:

- `PLAN_DESCARGA_DATOS_REALES.md` - Plan general de descarga
- `VARIABLES_FALTANTES.md` - URLs y fuentes de 11 variables faltantes
- `REPORTE_INDICES_PARCIALES.md` - Análisis comparativo de los 3 índices
- `PROBLEMAS_CRITICOS_DATOS.md` - Este documento

Datos generados:

- `data/input/consolidated_v1_minima.csv` - 9 variables descargadas
- `data/processed/indices_parciales/ESR_*.csv` - Índice ESR parcial
- `data/processed/indices_parciales/CH_*.csv` - Índice CH parcial
- `data/processed/indices_parciales/SMC_*.csv` - Índice SMC parcial

---

**Fin del análisis de problemas críticos**
