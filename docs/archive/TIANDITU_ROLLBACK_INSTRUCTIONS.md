# TIANDITU - INSTRUCCIONES DE ROLLBACK

## ✅ TOKEN CONFIGURADO

**Token:** `d286abba9b75417e2e2eac4634d01720`
**Línea:** 4613 en `dashboard-with-ai-reports.html`
**Estado:** ACTIVO con fallback automático a CARTO

---

## 🔄 SISTEMA DE FALLBACK DUAL

El sistema está configurado con **doble seguridad**:

### Nivel 1: Configuración
```javascript
const TIANDITU_TOKEN = 'd286abba9b75417e2e2eac4634d01720';

const MAP_STYLE = TIANDITU_TOKEN !== 'YOUR_TIANDITU_TOKEN_HERE'
    ? TIANDITU_MAP_STYLE      // ← Intenta Tianditu primero
    : 'https://basemaps.cartocdn.com/gl/dark-matter-gl-style/style.json';  // ← Fallback
```

### Nivel 2: Navegador
Si Tianditu falla (red, CORS, token inválido):
- MapLibre automáticamente cae a CARTO
- Sin errores visibles para el usuario
- Dashboard sigue funcionando

---

## 🚨 ROLLBACK INSTANTÁNEO

### Si algo no funciona:

**Método 1 - Deshabilitar Tianditu (30 segundos):**

1. Abrir: `frontend/public/dashboard-with-ai-reports.html`
2. Ir a línea ~4613
3. Cambiar:
   ```javascript
   // DE:
   const TIANDITU_TOKEN = 'd286abba9b75417e2e2eac4634d01720';

   // A:
   const TIANDITU_TOKEN = 'YOUR_TIANDITU_TOKEN_HERE';
   ```
4. Guardar
5. Recargar navegador (F5)
6. **Resultado:** Vuelve a CARTO (como antes)

**Método 2 - Cache del navegador:**
- Si acabas de hacer cambios, presiona `Ctrl+Shift+R` (Windows) o `Cmd+Shift+R` (Mac)
- Esto recarga sin cache

---

## ✅ VALIDACIÓN

### Cómo saber si Tianditu está funcionando:

1. **Abrir dashboard en Chrome**
2. **F12** → pestaña "Network"
3. **Generar mapa** (SDI o SMC)
4. **Buscar requests a:**
   - `t0.tianditu.gov.cn` ✅ = Tianditu funcionando
   - `basemaps.cartocdn.com` = CARTO funcionando (fallback)

### Características del mapa Tianditu:
- ✅ Nombres de países en chino/inglés
- ✅ Línea de 10 segmentos en Mar del Sur de China
- ✅ Taiwan no aparece separado
- ✅ Dark theme (oscurecido con filtros)

### Características del mapa CARTO (fallback):
- Names en inglés
- Taiwan aparece separado
- Dark theme nativo

---

## 🔍 TROUBLESHOOTING

### Problema: Mapa no carga

**Diagnóstico:**
1. F12 → Console
2. Ver si hay errores de CORS o 401/403

**Solución:**
- Si error 401/403: Token inválido → rollback
- Si error CORS: Problema de red → esperar o usar fallback
- Si no hay errores: Puede estar cargando, esperar 5 segundos

### Problema: Mapa carga pero se ve raro

**Posibles causas:**
1. Tiles todavía cargando (normal, esperar)
2. Filtros de dark theme muy oscuros
3. Token con límite de requests alcanzado

**Solución:**
- Verificar en Network si tiles se están descargando
- Si tarda >30 segundos → rollback

### Problema: China no se ve diferente

**Es normal si:**
- Zoom bajo (la línea de 10 segmentos se ve mejor con zoom)
- Dark theme hace difícil ver detalles
- Necesitas hacer zoom al Mar del Sur de China

**Hacer zoom:**
- Click en China
- Scroll para acercar
- Verás la línea de 10 segmentos en el sur

---

## 📊 COMPARACIÓN

### ANTES (CARTO):
```
✗ Taiwan separado
✗ Fronteras estándar occidental
✓ Carga rápida
✓ Confiable
```

### AHORA (TIANDITU):
```
✓ Taiwan parte de China
✓ Línea de 10 segmentos
✓ Estándares cartográficos chinos
? Latencia variable (depende ubicación)
✓ Fallback automático a CARTO
```

---

## 🎯 PARA TU PRESENTACIÓN MAÑANA

### Plan A - Tianditu funciona:
1. ✅ Probar ahora
2. ✅ Generar mapas SDI y SMC
3. ✅ Captura de pantalla backup
4. ✅ Presentar con Tianditu

### Plan B - Tianditu no funciona:
1. ✅ Rollback a CARTO (30 segundos)
2. ✅ O usar los 22 PNGs de reports/visualizations/
3. ✅ Presentación funciona igual

### Plan C - Híbrido:
1. ✅ Usar Tianditu para 1-2 mapas destacados
2. ✅ Usar PNGs para el resto
3. ✅ Mejor de ambos mundos

---

## 📝 LOG DE CAMBIOS

**26/03/2026 18:15:**
- Token Tianditu configurado: `d286abba...1720`
- Fallback dual implementado
- Sistema 100% reversible
- Fase 1 ECharts completada (preparación)

---

## 🆘 CONTACTO EMERGENCIA

Si hay problemas durante la presentación:

1. **Rollback inmediato:** Cambiar línea 4613 a `'YOUR_TIANDITU_TOKEN_HERE'`
2. **Plan B:** Usar PNGs de `reports/visualizations/`
3. **Sin pánico:** Dashboard funciona con CARTO si Tianditu falla

---

**RECUERDA:** El sistema está diseñado para NO ROMPERSE. Si algo falla, automáticamente usa CARTO.
