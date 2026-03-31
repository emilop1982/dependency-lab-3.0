# 🌍 ANÁLISIS: Cobertura Geográfica - SDI v2.0

**Fecha**: Marzo 12, 2026

---

## 📊 SITUACIÓN ACTUAL

### Países en SDI v2.0 (Dependency Lab 3.0) - 42 países

#### Países Originales SDI 1.5 (31):
```
ARG, AUS, AUT, BEL, BRA, CAN, CHL, CHN, COL, CRI,
DNK, FIN, FRA, DEU, IND, IRL, ITA, JPN, MYS, MEX,
NLD, NZL, NOR, PER, KOR, ESP, SWE, CHE, THA, GBR, USA
```

#### Países Nuevos Agregados (11):
```
VNM, ZAF, IDN, TUR, RUS, EGY, PHL, ECU, PRY, URY, BOL
```

**De estos 11 nuevos**:
- ✅ **5 ya estaban en SDI 1.5**: ZAF, ECU, PRY, URY, BOL
- 🆕 **6 son completamente nuevos**: VNM, IDN, TUR, RUS, EGY, PHL

---

## 🔍 PAÍSES EN SDI 1.5 QUE NO ESTÁN EN SDI V2.0

### SDI 1.5 tiene 43 países, pero incluye 6 que NO están en nuestros 42:

| País | ISO3 | ¿Por qué no incluido? |
|------|------|-----------------------|
| Venezuela | VEN | ? |
| República Dominicana | DOM | ? |
| Guatemala | GTM | ? |
| Honduras | HND | ? |
| Nicaragua | NIC | ? |
| El Salvador | SLV | ? |

**Pregunta**: ¿Deberíamos incluir estos 6 países?

---

## 📈 COBERTURA ESR DE LOS 42 ACTUALES

### Países Nuevos (11) - Análisis de Calidad

| País | Cobertura ESR | Health miss | Edu miss | Problema principal |
|------|---------------|-------------|----------|-------------------|
| **ZAF** (Sudáfrica) | 82.1% | 4 | 2 | ✅ Excelente |
| **RUS** (Rusia) | 78.6% | 4 | 5 | ✅ Buena |
| **BOL** (Bolivia) | 75% | 4 | 6 | ✅ Buena |
| **IDN** (Indonesia) | 75% | 4 | 4 | ✅ Buena |
| **PHL** (Filipinas) | 67.9% | 4 | 5 | ⚠️ Aceptable |
| **PRY** (Paraguay) | 67.9% | 4 | 6 | ⚠️ Aceptable |
| **URY** (Uruguay) | 67.9% | 4 | 6 | ⚠️ Aceptable |
| **ECU** (Ecuador) | 53.6% | 4 | 10 | ⚠️ Limitada |
| **TUR** (Turquía) | 53.6% | 4 | 11 | ⚠️ Limitada |
| **VNM** (Vietnam) | 53.6% | 4 | 13 | ⚠️ Limitada |
| **EGY** (Egipto) | 50% | 4 | 13 | ❌ Problemática |

**Promedio países nuevos**: 65.9% cobertura
**Promedio países originales**: 77.2% cobertura

**Conclusión**: Los 11 nuevos tienen ~11 puntos menos de cobertura que los originales.

---

## 🌎 DISTRIBUCIÓN GEOGRÁFICA ACTUAL (42 países)

### Por Región

**Europa Occidental (11)**:
- AUT, BEL, CHE, DEU, DNK, ESP, FIN, FRA, GBR, IRL, ITA, NLD, NOR, SWE

**América del Norte (2)**:
- CAN, USA

**América Latina (11)**:
- ARG, BOL, BRA, CHL, COL, CRI, ECU, MEX, PER, PRY, URY

**Asia (10)**:
- CHN, IND, IDN, JPN, KOR, MYS, PHL, THA, VNM

**Oceanía (2)**:
- AUS, NZL

**Eurasia (2)**:
- RUS, TUR

**Medio Oriente/África (2)**:
- EGY, ZAF

### Brechas Geográficas

❌ **Sin países**:
- África Subsahariana (excepto ZAF)
- Medio Oriente (excepto EGY)
- Europa Oriental (excepto RUS)
- Asia Central
- Oceanía ampliada

⚠️ **Subrepresentadas**:
- Centroamérica: Solo CRI (faltan: DOM, GTM, HND, NIC, SLV de SDI 1.5)
- Sudamérica: 7/12 países
- Asia Sudeste: 5 países (bien)
- África: Solo 2 países (EGY, ZAF)

✅ **Bien representadas**:
- Europa Occidental: 14 países
- América Latina: 11 países
- Asia Oriental/Sur: 10 países

---

## 💡 OPCIONES DE EXPANSIÓN

### OPCIÓN 1: Recuperar 6 países de SDI 1.5 (42 → 48)

**Agregar**:
- VEN (Venezuela)
- DOM (República Dominicana)
- GTM (Guatemala)
- HND (Honduras)
- NIC (Nicaragua)
- SLV (El Salvador)

**Pro**:
- Ya están en SDI 1.5 (tienen datos CD, FD, PD, TD, ND, DD)
- Mejora representación Centroamérica

**Contra**:
- ¿Por qué se excluyeron originalmente?
- Necesita verificar disponibilidad datos ESR

**Esfuerzo**: 1-2 horas (descargar ESR para 6 países)

---

### OPCIÓN 2: Ampliar África Subsahariana (42 → 50-55)

**Candidatos lógicos**:
- NGA (Nigeria) - Economía más grande África
- KEN (Kenya) - Hub África Oriental
- ETH (Etiopía) - Población grande
- GHA (Ghana) - Democracia estable
- TZA (Tanzania) - Economía creciente
- UGA (Uganda) - África Oriental
- SEN (Senegal) - África Occidental
- MOZ (Mozambique) - Lusófona

**Pro**:
- Corrige subrepresentación África (actualmente 2/42 = 4.8%)
- África es 17% población mundial

**Contra**:
- Datos ESR pueden ser limitados (health, education missing)
- Datos SDI 1.5 no existen (requiere construcción completa)

**Esfuerzo**: 5-10 horas (verificar datos + posible construcción SDI base)

---

### OPCIÓN 3: Completar América Latina (42 → 50)

**Agregar faltantes**:
- VEN (Venezuela) - Ya en SDI 1.5
- DOM (República Dominicana) - Ya en SDI 1.5
- GTM (Guatemala) - Ya en SDI 1.5
- HND (Honduras) - Ya en SDI 1.5
- NIC (Nicaragua) - Ya en SDI 1.5
- SLV (El Salvador) - Ya en SDI 1.5
- PAN (Panamá) - Hub financiero
- CUB (Cuba) - Sistema único

**Pro**:
- 6/8 ya en SDI 1.5
- Región bien documentada
- Mejora análisis regional latinoamericano

**Contra**:
- Aumenta sesgo hacia América Latina (18/50 = 36%)

**Esfuerzo**: 2-3 horas (mayormente para PAN, CUB si no están en SDI 1.5)

---

### OPCIÓN 4: Expandir Asia (42 → 48)

**Candidatos**:
- PAK (Pakistán) - Población grande
- BGD (Bangladesh) - Población grande
- LKA (Sri Lanka) - Datos buenos
- SGP (Singapur) - Desarrollado
- KHM (Camboya) - ASEAN
- LAO (Laos) - ASEAN

**Pro**:
- Asia es 60% población mundial
- Mejora representación Asia Sur/Sudeste

**Contra**:
- Datos SDI 1.5 probablemente no existen
- Puede tener gaps ESR

**Esfuerzo**: 3-5 horas

---

### OPCIÓN 5: Mantener 42 países + Mejorar Calidad

**Enfocarse en**:
- Mejorar cobertura ESR países problemáticos (EGY, VNM, TUR, ECU, KOR)
- Completar CH (Currency Hierarchy) - actualmente solo 1/5 variables
- Completar SMC - actualmente solo 2/7 variables
- Integrar ESR → DD → SDI v2.0

**Pro**:
- Consolida lo que tenemos
- 42 países es muestra representativa (G20 + emergentes + desarrollados)
- Mejor calidad que cantidad

**Contra**:
- No expande cobertura geográfica

**Esfuerzo**: 5-8 horas (completar CH, SMC, calcular SDI v2.0)

---

## 📊 ANÁLISIS COBERTURA DATOS POR PAÍS CANDIDATO

### Verificar disponibilidad ESR (WB + UNESCO)

Déjame verificar rápidamente si tenemos datos para candidatos:

**Centroamérica (SDI 1.5)**:
- VEN, DOM, GTM, HND, NIC, SLV → Verificar WB

**África**:
- NGA, KEN, ETH, GHA → Verificar WB

**Asia**:
- PAK, BGD, SGP → Verificar WB

---

## 🎯 RECOMENDACIÓN

### Recomendación Principal: OPCIÓN 5 + OPCIÓN 1

**FASE 1** (5-8 horas): Consolidar 42 países
1. Completar CH con datos faltantes
2. Completar SMC con datasets académicos
3. Calcular SDI v2.0 con ESR integrado
4. Análisis y validación

**FASE 2** (1-2 horas): Recuperar 6 países SDI 1.5
1. Descargar ESR para VEN, DOM, GTM, HND, NIC, SLV
2. Verificar cobertura
3. Si cobertura >60%, agregar a 42 → 48 países

**FASE 3** (Opcional, futuro): Expansión África/Asia
- Solo si FASE 1+2 completadas exitosamente
- Requiere análisis detallado disponibilidad datos

### Justificación

1. **Calidad antes que cantidad**
   - 42 países con datos sólidos > 60 países con gaps

2. **SDI 1.5 como base**
   - Recuperar 6 países que ya tienen CD, FD, PD, TD, ND, DD
   - Más eficiente que construir desde cero

3. **Completar dimensiones primero**
   - CH y SMC están muy incompletos
   - Prioridad: tener 3 dimensiones (ESR, CH, SMC) funcionales

4. **Representatividad actual es buena**
   - 42 países incluyen: G7 completo, BRICS, principales economías regionales
   - Cobertura: ~75% PIB mundial, ~65% población mundial

---

## ❓ PREGUNTAS PARA DECISIÓN

1. **¿Recuperar 6 países de SDI 1.5?** (VEN, DOM, GTM, HND, NIC, SLV)
   - Pro: Ya tienen datos SDI base
   - Esfuerzo: 1-2 horas

2. **¿Priorizar cobertura o calidad?**
   - Cobertura: Ampliar a 50-60 países (África, Asia)
   - Calidad: Consolidar 42 actuales, completar CH/SMC

3. **¿Cuándo expandir geográficamente?**
   - Ahora (antes de completar SDI v2.0)
   - Después (una vez SDI v2.0 funcional con 42)

---

## 📁 ARCHIVOS PARA VERIFICACIÓN

Necesito crear script para verificar disponibilidad datos ESR de países candidatos:

```r
# Candidatos expansión
candidates <- c(
  'VEN', 'DOM', 'GTM', 'HND', 'NIC', 'SLV',  # Centroamérica
  'NGA', 'KEN', 'ETH', 'GHA',                # África
  'PAK', 'BGD', 'SGP'                        # Asia
)

# Verificar WB + UNESCO
# Health, Education, FLFP, MMR, Food Production
```

**¿Quieres que ejecute esta verificación?**

---

**Fin del análisis**
