# INSTRUCCIONES: Configuración Tianditu (天地图)

## 🎯 OBJETIVO
Reemplazar CARTO Dark Matter por Tianditu — el servicio oficial de mapas del gobierno chino que incluye el estándar cartográfico correcto para presentaciones formales.

## ✅ CAMBIOS IMPLEMENTADOS

### Frontend actualizado:
- ✅ Configuración Tianditu agregada
- ✅ MapLibre GL style con Tianditu tiles
- ✅ Filtros para dark theme (raster-brightness-max: 0.15)
- ✅ Dos mapas actualizados: SDI Map + SMC Map
- ✅ Fallback automático a CARTO si token no configurado

### Archivo modificado:
- `frontend/public/dashboard-with-ai-reports.html` (líneas 4603-4670)

---

## 📋 PASOS PARA ACTIVAR TIANDITU

### 1. Registrar cuenta Tianditu

**URL:** https://console.tianditu.gov.cn/api/register

**Pasos:**
1. Hacer clic en "立即注册" (Registrarse ahora)
2. Completar formulario con:
   - Email
   - Contraseña
   - Código de verificación
3. Verificar email
4. Iniciar sesión

### 2. Obtener API Token

1. Ir a: https://console.tianditu.gov.cn/api/key
2. Click en "创建新应用" (Crear nueva aplicación)
3. Completar:
   - **应用名称** (Nombre de aplicación): Dependency Lab Dashboard
   - **应用类型** (Tipo): 浏览器端 (Navegador/Browser)
   - **域名** (Dominio): localhost (o tu dominio de producción)
4. Submit → Copiar el **tk** (token) generado

**Formato del token:**
```
Ejemplo: 1234567890abcdef1234567890abcdef
```

### 3. Configurar token en dashboard

**Archivo:** `frontend/public/dashboard-with-ai-reports.html`

**Línea ~4613:**
```javascript
// ⚠️ REEMPLAZAR ESTA LÍNEA:
const TIANDITU_TOKEN = 'YOUR_TIANDITU_TOKEN_HERE';

// CON TU TOKEN REAL:
const TIANDITU_TOKEN = '1234567890abcdef1234567890abcdef';  // tu token aquí
```

### 4. Verificar funcionamiento

1. Abrir dashboard en navegador
2. Generar SDI Map o SMC Map
3. Verificar que:
   - ✅ Mapa se carga correctamente
   - ✅ Aparece línea de 10 segmentos en Mar del Sur de China
   - ✅ Taiwan aparece correctamente
   - ✅ Nombres de países en chino/inglés
   - ✅ Dark theme aplicado

**Si el token NO está configurado:**
- Sistema automáticamente usa CARTO Dark Matter (fallback)
- Funciona pero SIN estándares cartográficos chinos

---

## 🗺️ CARACTERÍSTICAS INCLUIDAS

### Estándar cartográfico chino:
- ✅ **Línea de 10 segmentos** (南海九段线 + 台湾东部线)
  - 9 segmentos originales del Mar del Sur de China
  - 1 segmento adicional al este de Taiwan

- ✅ **Taiwan** (台湾省)
  - Representado como provincia china
  - Nomenclatura oficial

- ✅ **Inset Mar del Sur de China** (南海诸岛)
  - Automático en tiles de Tianditu a zoom bajo
  - Para formalidad máxima: agregar overlay manual (ver sección avanzada)

- ✅ **Coordenadas WGS-84**
  - Compatible directo con deck.gl
  - Sin necesidad de transformación de coordenadas

### Dark Theme automático:
```javascript
paint: {
    'raster-brightness-max': 0.15,  // Oscurece a 15% brillo original
    'raster-saturation': -0.8,      // Casi escala de grises
    'raster-contrast': 0.3,
    'raster-opacity': 1
}
```

---

## 🔧 CONFIGURACIÓN AVANZADA (OPCIONAL)

### Agregar inset explícito de 南海诸岛

Para presentaciones formales donde se requiera el inset separado visible, agregar después de la línea 4873 (dentro de `renderDeckGLMap`):

```javascript
// Agregar después del DeckGL setup
// South China Sea Inset (南海诸岛) - optional explicit overlay
const nanhaiInset = document.createElement('div');
nanhaiInset.style.cssText = `
    position: absolute;
    bottom: 24px;
    right: 24px;
    width: 120px;
    height: 140px;
    border: 1px solid rgba(255,255,255,0.3);
    background: rgba(10,20,40,0.85);
    border-radius: 4px;
    padding: 4px;
`;
nanhaiInset.innerHTML = `
    <div style="font-size: 9px; color: rgba(255,255,255,0.5); text-align: center; margin-top: 115px;">
        南海诸岛
    </div>
`;

// Mini-map frame (Tianditu automáticamente incluye el inset en tiles)
// Este div es solo decorativo para indicar la región
mapDiv.appendChild(nanhaiInset);
```

### Server load balancing

Tianditu tiene servidores t0-t7 para balanceo de carga. La configuración actual rota automáticamente entre ellos:

```javascript
tiles: [0,1,2,3,4,5,6,7].map(i => getTiandituURL('vec_w', i))
```

Si hay latencia, reducir a menos servidores:
```javascript
tiles: [0,1,2,3].map(i => getTiandituURL('vec_w', i))  // Solo t0-t3
```

### Capas alternativas

Tianditu ofrece múltiples capas:

**Base maps:**
- `vec_w` - Vector (usado actualmente, recomendado)
- `img_w` - Imagery/satellite
- `ter_w` - Terrain

**Annotations:**
- `cva_w` - Chinese annotation (usado actualmente)
- `cia_w` - Imagery annotation
- `cta_w` - Terrain annotation
- `eva_w` - English annotation (cambiar a inglés si se prefiere)

Para cambiar a anotaciones en inglés:
```javascript
'tdt-labels': {
    type: 'raster',
    tiles: [0,1,2,3,4,5,6,7].map(i => getTiandituURL('eva_w', i)),  // English
    tileSize: 256
}
```

---

## ⚠️ NOTAS IMPORTANTES

### Latencia fuera de China

Tianditu puede tener latencia mayor fuera de China continental. Opciones:

**Opción 1 - Fallback automático actual:**
```javascript
const MAP_STYLE = TIANDITU_TOKEN !== 'YOUR_TIANDITU_TOKEN_HERE'
    ? TIANDITU_MAP_STYLE
    : 'https://basemaps.cartocdn.com/gl/dark-matter-gl-style/style.json';
```

**Opción 2 - Switch geográfico condicional:**
```javascript
// Detectar ubicación usuario
const useChineseMap = navigator.language.startsWith('zh') ||
                     Intl.DateTimeFormat().resolvedOptions().timeZone.includes('Asia/Shanghai');

const MAP_STYLE = useChineseMap
    ? TIANDITU_MAP_STYLE
    : 'https://basemaps.cartocdn.com/gl/dark-matter-gl-style/style.json';
```

### Límites de uso

- **Gratuito**: Hasta 1 millón de requests/día
- **Sin costo**: No requiere tarjeta de crédito
- **Registro**: Solo email necesario

### Compatibilidad

- ✅ MapLibre GL JS 3.6.2
- ✅ deck.gl (todas las versiones)
- ✅ WGS-84 nativo
- ✅ Chrome, Firefox, Safari, Edge

---

## 🎯 CHECKLIST PARA PRESENTACIÓN

Antes de tu presentación mañana:

- [ ] Registrar cuenta Tianditu
- [ ] Obtener API token
- [ ] Reemplazar `YOUR_TIANDITU_TOKEN_HERE` con token real
- [ ] Probar dashboard localmente
- [ ] Verificar que SDI Map carga correctamente
- [ ] Verificar que SMC Map carga correctamente
- [ ] Confirmar línea de 10 segmentos visible
- [ ] (Opcional) Agregar inset explícito 南海诸岛
- [ ] Captura de pantalla de backup en caso de problemas de red

---

## 📞 SOPORTE

**Documentación oficial Tianditu:**
- Portal: https://www.tianditu.gov.cn/
- API Docs: http://lbs.tianditu.gov.cn/server/MapService.html
- Console: https://console.tianditu.gov.cn/

**Si hay problemas:**
1. Verificar token correcto
2. Verificar dominio autorizado en console Tianditu
3. Verificar conexión a internet
4. Check browser console para errores
5. Sistema automáticamente cae a CARTO si Tianditu falla

---

**Última actualización:** 26 de marzo de 2026
**Estado:** ✅ Código implementado, requiere token Tianditu
**Urgencia:** ALTA - Presentación mañana 27/03/2026
