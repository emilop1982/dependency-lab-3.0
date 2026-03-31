# PLAN DE MIGRACIÓN SEGURA: Natural Earth → ECharts GeoJSON

## 🎯 OBJETIVO
Migrar de Natural Earth (Taiwan separado) a ECharts GeoJSON (estándares cartográficos chinos) sin romper el dashboard.

---

## ⚠️ PROBLEMAS A RESOLVER

### 1. Sistema de matching diferente
**ANTES (Natural Earth):**
```javascript
// Matching por código ISO
feature.properties.ISO_A3 === "CHN"  // China
feature.properties.ISO_A3 === "TWN"  // Taiwan (separado)
```

**DESPUÉS (ECharts):**
```javascript
// Matching por nombre
feature.properties.name === "China"  // China (incluye Taiwan)
// Taiwan NO existe como entidad separada
```

### 2. Tu backend devuelve ISO3
```javascript
// API response:
{
  "CHN": { sdi: 0.25, ... },  // Código ISO
  "TWN": { sdi: 0.45, ... },  // Código ISO
  ...
}
```

---

## ✅ SOLUCIÓN: MIGRACIÓN EN 3 FASES

---

## FASE 1: PREPARACIÓN (Sin cambiar nada visible)

### Paso 1.1: Crear tabla de mapeo ISO → Nombre ECharts

```javascript
// Agregar ANTES de la función renderDeckGLMap (línea ~4603)

// Mapeo ISO3 → ECharts country name
const ISO_TO_ECHARTS = {
    // Casos especiales primero
    'TWN': 'China',  // Taiwan se mapea a China en ECharts
    'CHN': 'China',
    'USA': 'United States',
    'GBR': 'United Kingdom',
    'KOR': 'South Korea',
    'PRK': 'North Korea',
    'RUS': 'Russia',
    'COD': 'Dem. Rep. Congo',
    'CAF': 'Central African Rep.',
    'COG': 'Congo',
    'CIV': "Côte d'Ivoire",
    'DOM': 'Dominican Rep.',
    'GNQ': 'Eq. Guinea',
    'SSD': 'S. Sudan',
    'TLS': 'Timor-Leste',

    // Casos directos (nombre = país)
    'AFG': 'Afghanistan',
    'ALB': 'Albania',
    'DZA': 'Algeria',
    'AGO': 'Angola',
    'ARG': 'Argentina',
    'ARM': 'Armenia',
    'AUS': 'Australia',
    'AUT': 'Austria',
    'AZE': 'Azerbaijan',
    'BHS': 'Bahamas',
    'BGD': 'Bangladesh',
    'BLR': 'Belarus',
    'BEL': 'Belgium',
    'BLZ': 'Belize',
    'BEN': 'Benin',
    'BTN': 'Bhutan',
    'BOL': 'Bolivia',
    'BIH': 'Bosnia and Herz.',
    'BWA': 'Botswana',
    'BRA': 'Brazil',
    'BRN': 'Brunei',
    'BGR': 'Bulgaria',
    'BFA': 'Burkina Faso',
    'BDI': 'Burundi',
    'KHM': 'Cambodia',
    'CMR': 'Cameroon',
    'CAN': 'Canada',
    'TCD': 'Chad',
    'CHL': 'Chile',
    'COL': 'Colombia',
    'CRI': 'Costa Rica',
    'HRV': 'Croatia',
    'CUB': 'Cuba',
    'CYP': 'Cyprus',
    'CZE': 'Czech Rep.',
    'DNK': 'Denmark',
    'DJI': 'Djibouti',
    'ECU': 'Ecuador',
    'EGY': 'Egypt',
    'SLV': 'El Salvador',
    'ERI': 'Eritrea',
    'EST': 'Estonia',
    'ETH': 'Ethiopia',
    'FJI': 'Fiji',
    'FIN': 'Finland',
    'FRA': 'France',
    'GAB': 'Gabon',
    'GMB': 'Gambia',
    'GEO': 'Georgia',
    'DEU': 'Germany',
    'GHA': 'Ghana',
    'GRC': 'Greece',
    'GTM': 'Guatemala',
    'GIN': 'Guinea',
    'GNB': 'Guinea-Bissau',
    'GUY': 'Guyana',
    'HTI': 'Haiti',
    'HND': 'Honduras',
    'HUN': 'Hungary',
    'ISL': 'Iceland',
    'IND': 'India',
    'IDN': 'Indonesia',
    'IRN': 'Iran',
    'IRQ': 'Iraq',
    'IRL': 'Ireland',
    'ISR': 'Israel',
    'ITA': 'Italy',
    'JAM': 'Jamaica',
    'JPN': 'Japan',
    'JOR': 'Jordan',
    'KAZ': 'Kazakhstan',
    'KEN': 'Kenya',
    'KWT': 'Kuwait',
    'KGZ': 'Kyrgyzstan',
    'LAO': 'Laos',
    'LVA': 'Latvia',
    'LBN': 'Lebanon',
    'LSO': 'Lesotho',
    'LBR': 'Liberia',
    'LBY': 'Libya',
    'LTU': 'Lithuania',
    'LUX': 'Luxembourg',
    'MKD': 'Macedonia',
    'MDG': 'Madagascar',
    'MWI': 'Malawi',
    'MYS': 'Malaysia',
    'MLI': 'Mali',
    'MRT': 'Mauritania',
    'MEX': 'Mexico',
    'MDA': 'Moldova',
    'MNG': 'Mongolia',
    'MNE': 'Montenegro',
    'MAR': 'Morocco',
    'MOZ': 'Mozambique',
    'MMR': 'Myanmar',
    'NAM': 'Namibia',
    'NPL': 'Nepal',
    'NLD': 'Netherlands',
    'NZL': 'New Zealand',
    'NIC': 'Nicaragua',
    'NER': 'Niger',
    'NGA': 'Nigeria',
    'NOR': 'Norway',
    'OMN': 'Oman',
    'PAK': 'Pakistan',
    'PSE': 'Palestine',
    'PAN': 'Panama',
    'PNG': 'Papua New Guinea',
    'PRY': 'Paraguay',
    'PER': 'Peru',
    'PHL': 'Philippines',
    'POL': 'Poland',
    'PRT': 'Portugal',
    'QAT': 'Qatar',
    'ROU': 'Romania',
    'RWA': 'Rwanda',
    'SAU': 'Saudi Arabia',
    'SEN': 'Senegal',
    'SRB': 'Serbia',
    'SLE': 'Sierra Leone',
    'SVK': 'Slovakia',
    'SVN': 'Slovenia',
    'SLB': 'Solomon Is.',
    'SOM': 'Somalia',
    'ZAF': 'South Africa',
    'ESP': 'Spain',
    'LKA': 'Sri Lanka',
    'SDN': 'Sudan',
    'SUR': 'Suriname',
    'SWZ': 'Swaziland',
    'SWE': 'Sweden',
    'CHE': 'Switzerland',
    'SYR': 'Syria',
    'TJK': 'Tajikistan',
    'TZA': 'Tanzania',
    'THA': 'Thailand',
    'TGO': 'Togo',
    'TTO': 'Trinidad and Tobago',
    'TUN': 'Tunisia',
    'TUR': 'Turkey',
    'TKM': 'Turkmenistan',
    'UGA': 'Uganda',
    'UKR': 'Ukraine',
    'ARE': 'United Arab Emirates',
    'URY': 'Uruguay',
    'UZB': 'Uzbekistan',
    'VEN': 'Venezuela',
    'VNM': 'Vietnam',
    'ESH': 'W. Sahara',
    'YEM': 'Yemen',
    'ZMB': 'Zambia',
    'ZWE': 'Zimbabwe'
};

// Función helper: convertir ISO3 a nombre ECharts
function iso3ToEChartsName(iso3) {
    return ISO_TO_ECHARTS[iso3] || null;
}
```

**VALIDAR:** Nada cambia visualmente, solo agregaste código.

---

### Paso 1.2: Descargar ECharts GeoJSON localmente

```bash
curl -o frontend/public/world-china-standard.json \
  "https://cdn.jsdelivr.net/npm/echarts/map/json/world.json"
```

**VALIDAR:** Archivo descargado correctamente.

---

## FASE 2: MIGRACIÓN DUAL (Ambos sistemas funcionando)

### Paso 2.1: Crear función de carga dual

```javascript
// Agregar DESPUÉS de la tabla ISO_TO_ECHARTS

// Flag para controlar qué GeoJSON usar
const USE_ECHARTS_GEOJSON = false;  // Cambiar a true cuando estés listo

// Función para cargar GeoJSON según configuración
async function loadWorldGeoJSON() {
    if (USE_ECHARTS_GEOJSON) {
        // ECharts (local, estándares chinos)
        const response = await fetch('/world-china-standard.json');
        return await response.json();
    } else {
        // Natural Earth (actual, funciona pero Taiwan separado)
        const response = await fetch('https://raw.githubusercontent.com/nvkelso/natural-earth-vector/master/geojson/ne_110m_admin_0_countries.geojson');
        return await response.json();
    }
}

// Función para enriquecer GeoJSON con datos SDI
function enrichGeoJSONWithData(geoJSON, sdiData, useECharts = false) {
    let matchedCount = 0;

    geoJSON.features.forEach(feature => {
        let sdiValue = null;
        let matchedISO = null;

        if (useECharts) {
            // ECharts: buscar por nombre
            const countryName = feature.properties.name;

            // Buscar ISO que mapee a este nombre
            for (const [iso, name] of Object.entries(ISO_TO_ECHARTS)) {
                if (name === countryName && sdiData[iso]) {
                    sdiValue = sdiData[iso];
                    matchedISO = iso;
                    matchedCount++;
                    break;
                }
            }
        } else {
            // Natural Earth: buscar por ISO (código actual)
            const possibleISO = [
                feature.properties.ISO_A3,
                feature.properties.ADM0_A3,
                feature.properties.ISO_A3_EH,
                feature.properties.WB_A3,
                feature.properties.iso_a3
            ].filter(code => code && code !== '-99');

            for (const iso of possibleISO) {
                if (sdiData[iso]) {
                    sdiValue = sdiData[iso];
                    matchedISO = iso;
                    matchedCount++;
                    break;
                }
            }
        }

        // Agregar datos al feature
        feature.properties.SDI = sdiValue;
        feature.properties.matched_iso = matchedISO;
        feature.properties.selected = false;
    });

    console.log(`Matched ${matchedCount} countries out of ${geoJSON.features.length} features`);
    return geoJSON;
}
```

### Paso 2.2: Actualizar función renderDeckGLMap

Reemplazar desde línea ~4734:

```javascript
// ANTES:
const countriesGeoJSON = await fetch('https://raw.githubusercontent.com/nvkelso/natural-earth-vector/master/geojson/ne_110m_admin_0_countries.geojson')
    .then(res => res.json());

// ... código de matching ...

// DESPUÉS:
const countriesGeoJSON = await loadWorldGeoJSON();
const enrichedGeoJSON = enrichGeoJSONWithData(
    countriesGeoJSON,
    sdiData,
    USE_ECHARTS_GEOJSON
);
```

**VALIDAR:**
1. Cambiar `USE_ECHARTS_GEOJSON = false` → mapas funcionan igual (Natural Earth)
2. Cambiar `USE_ECHARTS_GEOJSON = true` → mapas usan ECharts
3. Volver a `false` → rollback inmediato

---

## FASE 3: TESTING Y VALIDACIÓN

### Paso 3.1: Crear página de testing

```javascript
// Agregar botón de debug en dashboard (temporal)
<button onclick="testGeoJSONMatching()" style="position: fixed; top: 10px; right: 10px; z-index: 9999;">
    Test Matching
</button>

<script>
async function testGeoJSONMatching() {
    console.log('========== TESTING GEOJSON MATCHING ==========');

    // Cargar datos SDI
    const response = await fetch('/api/sdi/data?year=2023');
    const apiData = await response.json();
    const sdiData = apiData.data;

    console.log('SDI Data countries:', Object.keys(sdiData).sort());
    console.log('Total SDI countries:', Object.keys(sdiData).length);

    // Test Natural Earth
    console.log('\n--- NATURAL EARTH ---');
    const neGeoJSON = await fetch('https://raw.githubusercontent.com/nvkelso/natural-earth-vector/master/geojson/ne_110m_admin_0_countries.geojson')
        .then(r => r.json());
    const neEnriched = enrichGeoJSONWithData(neGeoJSON, sdiData, false);
    const neMatched = neEnriched.features.filter(f => f.properties.SDI !== null);
    console.log('Natural Earth matched:', neMatched.length);
    console.log('Matched countries:', neMatched.map(f => f.properties.matched_iso).sort());

    // Test ECharts
    console.log('\n--- ECHARTS ---');
    const ecGeoJSON = await fetch('/world-china-standard.json').then(r => r.json());
    const ecEnriched = enrichGeoJSONWithData(ecGeoJSON, sdiData, true);
    const ecMatched = ecEnriched.features.filter(f => f.properties.SDI !== null);
    console.log('ECharts matched:', ecMatched.length);
    console.log('Matched countries:', ecMatched.map(f => f.properties.matched_iso).sort());

    // Comparar
    console.log('\n--- COMPARISON ---');
    console.log('Difference:', neMatched.length - ecMatched.length);

    // Países que matchean en NE pero no en EC
    const neISOs = new Set(neMatched.map(f => f.properties.matched_iso));
    const ecISOs = new Set(ecMatched.map(f => f.properties.matched_iso));

    const onlyNE = [...neISOs].filter(iso => !ecISOs.has(iso));
    const onlyEC = [...ecISOs].filter(iso => !neISOs.has(iso));

    console.log('Only in Natural Earth:', onlyNE);
    console.log('Only in ECharts:', onlyEC);

    console.log('\n========== TEST COMPLETE ==========');
}
</script>
```

**VALIDAR:**
- Ejecutar test
- Verificar que matched count es similar (±2 países aceptable)
- Identificar países faltantes
- Ajustar tabla ISO_TO_ECHARTS si es necesario

---

### Paso 3.2: Validar casos especiales

```javascript
// Casos a verificar manualmente:
const CRITICAL_COUNTRIES = ['CHN', 'TWN', 'USA', 'GBR', 'KOR', 'BRA', 'IND', 'MEX'];

function validateCriticalCountries(enrichedGeoJSON) {
    console.log('\n--- CRITICAL COUNTRIES VALIDATION ---');
    CRITICAL_COUNTRIES.forEach(iso => {
        const feature = enrichedGeoJSON.features.find(
            f => f.properties.matched_iso === iso
        );
        if (feature) {
            console.log(`✓ ${iso}: ${feature.properties.name || feature.properties.NAME}`);
        } else {
            console.warn(`✗ ${iso}: NOT FOUND`);
        }
    });
}
```

---

## FASE 4: DESPLIEGUE GRADUAL

### Paso 4.1: Activar solo para un tab (SMC primero)

```javascript
// En createSMCMap (línea ~11442), usar ECharts
const USE_ECHARTS_FOR_SMC = true;  // Solo SMC usa ECharts

// En renderDeckGLMap (SDI), seguir con Natural Earth
const USE_ECHARTS_FOR_SDI = false;  // SDI sigue con Natural Earth
```

**VALIDAR:**
- SMC tab muestra mapa con estándares chinos
- SDI tab sigue funcionando normal
- Si SMC tiene problemas → rollback solo esa flag

---

### Paso 4.2: Activar para todos

Una vez validado SMC:

```javascript
const USE_ECHARTS_GEOJSON = true;  // Todos usan ECharts
```

**VALIDAR:**
- Todos los tabs funcionan
- Taiwan NO aparece separado
- Matching de países correcto

---

## FASE 5: LIMPIEZA (Post-despliegue)

### Paso 5.1: Remover código Natural Earth

```javascript
// Eliminar referencias a Natural Earth
// Mantener solo loadWorldGeoJSON con ECharts
```

### Paso 5.2: Documentar cambio

Actualizar `CLAUDE.md` con:
```markdown
## GeoJSON Source
- **Anterior:** Natural Earth (Taiwan separado)
- **Actual:** ECharts world.json (estándares cartográficos chinos)
- **Archivo:** `/frontend/public/world-china-standard.json`
- **CDN fallback:** `https://cdn.jsdelivr.net/npm/echarts/map/json/world.json`
```

---

## 📊 MÉTRICAS DE ÉXITO

### Antes de migración:
- [ ] Natural Earth carga correctamente
- [ ] ~30 países con datos SDI matchean
- [ ] Taiwan aparece separado (incorrecto)

### Después de migración:
- [ ] ECharts carga correctamente
- [ ] ~30 países con datos SDI matchean (mismo número ±2)
- [ ] Taiwan NO aparece separado (correcto)
- [ ] Línea 10 segmentos visible en geometría de China
- [ ] Ningún error en console
- [ ] Tooltips funcionan
- [ ] Selección de países funciona

---

## 🆘 ROLLBACK

En caso de problemas:

```javascript
// Cambiar esta línea:
const USE_ECHARTS_GEOJSON = true;

// A:
const USE_ECHARTS_GEOJSON = false;

// Recargar página (F5)
```

---

## ⏱️ ESTIMACIÓN DE TIEMPO

- **Fase 1 (Preparación):** 30 min
- **Fase 2 (Dual system):** 45 min
- **Fase 3 (Testing):** 30 min
- **Fase 4 (Despliegue):** 15 min
- **Fase 5 (Limpieza):** 15 min

**TOTAL:** ~2.5 horas

---

## 🎯 RECOMENDACIÓN

**Para tu presentación mañana:**
- NO hacer esta migración ahora
- Usar los PNGs que ya generamos

**Para después de la presentación:**
- Seguir este plan paso a paso
- Hacer en horario de bajo uso
- Tener backup del dashboard actual

---

**¿Quieres que implemente FASE 1 ahora (solo preparación, sin cambiar nada visible)?**
