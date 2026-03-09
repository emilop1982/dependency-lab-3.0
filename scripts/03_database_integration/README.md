# 🔗 INTEGRACIÓN SDI v2.0 → MACRODATABASE V9

**Propósito**: Sistema paso a paso para integrar CH, ESR, SMC y SDI v2.0 a la MACRODATABASE

---

## 📋 ARCHIVOS CREADOS

| Archivo | Propósito |
|---------|-----------|
| `00_INTEGRATION_GUIDE.md` | **LEE PRIMERO** - Guía conceptual completa |
| `00_MASTER_INTEGRATION.R` | Script maestro interactivo (PAUSA en cada paso) |
| `README.md` | Este archivo - Guía de ejecución |

---

## 🚀 CÓMO EJECUTAR LA INTEGRACIÓN

### OPCIÓN A: Ejecutar TODO de una vez (Recomendado)

```r
setwd("/Users/emiliano/Desktop/Dependency_Lab_3.0/scripts/03_database_integration")
source("00_MASTER_INTEGRATION.R")
```

**Qué hace**:
1. Carga MACRODATABASE_V8
2. Agrega 20 variables nuevas (CH/ESR/SMC)
3. Agrega 3 índices (CH_index, ESR_index, SMC_index)
4. Calcula FD_adj y DD_adj
5. Recalcula SDI v2.0
6. Expande a 42 países
7. Agrega cuadrante matriz
8. Guarda MACRODATABASE_V9

**Modo interactivo**: El script **PAUSARÁ** después de cada paso para que verifiques los resultados.

---

### OPCIÓN B: Ejecutar paso a paso manualmente

Si prefieres control total, ejecuta cada paso individualmente:

```r
# PASO 1: Cargar V8
source("01_load_validate_v8.R")

# PASO 2: Agregar variables
source("02_merge_new_variables.R")

# PASO 3: Agregar índices
source("03_add_indices.R")

# ... etc
```

*(Nota: Scripts individuales pendientes de crear si los necesitas)*

---

## 📊 FLUJO DE VERIFICACIÓN

En cada pausa del script maestro, debes:

### PASO 1: Validar V8
- ✅ Verificar 160 columnas
- ✅ Verificar países (31)
- ✅ Ver estadísticas SDI v1.5

### PASO 2: Verificar merge de variables
- ✅ Ver tabla de missing data
- ✅ Confirmar que 20 variables se agregaron
- ✅ Revisar cobertura por variable

### PASO 3: Verificar índices
- ✅ Confirmar CH, ESR, SMC están en [0, 1]
- ✅ Ver correlaciones (deben ser bajas)
- ✅ Ver estadísticas descriptivas

### PASO 4: Verificar ajustes
- ✅ Comparar FD vs FD_adj (debe aumentar)
- ✅ Comparar DD vs DD_adj (debe aumentar)
- ✅ Ver magnitud de cambios

### PASO 5: Verificar SDI v2.0
- ✅ Ver varianza explicada PC1 (>35%)
- ✅ Ver correlación con SDI v1.5 (~0.85)
- ✅ Identificar países con mayores cambios

### PASO 6: Verificar expansión 42 países
- ✅ Confirmar 11 países nuevos agregados
- ✅ Ver cobertura de datos por país nuevo
- ✅ Decidir umbrales de inclusión

### PASO 7: Verificar cuadrantes
- ✅ Ver distribución por cuadrante (4 grupos)
- ✅ Confirmar clasificación teórica
- ✅ Listar países representativos

### PASO 8: Validación final
- ✅ Confirmar 187 columnas
- ✅ Confirmar ~1,680 filas
- ✅ Revisar diccionario de variables

---

## 🎯 ANTES DE EMPEZAR

### Prerequisitos cumplidos ✓

- [x] Pipeline SDI v2.0 ejecutado (scripts 00_data_extraction completados)
- [x] Índices calculados (CH, ESR, SMC)
- [x] MACRODATABASE_V8_OFFICIAL.csv disponible
- [ ] **FALTA**: Ejecutar pipeline de extracción y procesamiento

### Si NO has ejecutado el pipeline aún:

```r
# Primero ejecuta el pipeline de datos
setwd("/Users/emiliano/Desktop/Dependency_Lab_3.0/scripts/02_data_integration")
source("00_master_pipeline.R")

# LUEGO ejecuta la integración
setwd("../03_database_integration")
source("00_MASTER_INTEGRATION.R")
```

---

## 📂 ESTRUCTURA DE SALIDA

```
Dependency_Lab_3.0/
└── data/
    └── processed/
        ├── SDI_v2.0/                    # Índices calculados
        │   ├── CH_index_panel.csv
        │   ├── ESR_index_panel.csv
        │   ├── SMC_index_panel.csv
        │   └── ...
        └── final/                        # ← OUTPUTS DE INTEGRACIÓN
            ├── checkpoint_step3.csv      # Checkpoints por paso
            ├── checkpoint_step5.csv
            ├── MACRODATABASE_V9_OFFICIAL.csv  # ← RESULTADO FINAL
            ├── integration_report.txt
            └── variable_dictionary.csv
```

---

## ⚠️ PROBLEMAS COMUNES

### Error: "MACRODATABASE_V8 not found"
**Solución**: Copiar V8 desde proyecto original
```bash
cp /Users/emiliano/Desktop/research_automation_agents/SDI-Lopez-2025/01_data/raw/MACRODATABASE_V8_OFFICIAL.csv \
   /Users/emiliano/Desktop/Dependency_Lab_3.0/data/input/
```

### Error: "CH_index_panel.csv not found"
**Solución**: Ejecutar pipeline de datos primero
```r
setwd("/Users/emiliano/Desktop/Dependency_Lab_3.0/scripts/02_data_integration")
source("00_master_pipeline.R")
```

### Warning: "High missing data in variable X"
**Esperado**: Algunas variables tienen datos limitados (ej: social_prot, slums)
**Acción**: Revisar documentación de fuentes, decidir si incluir o no

### Error: "Correlation SDI v1.5 vs v2.0 too low"
**Causa**: Posible error en ajustes o PCA
**Acción**: Revisar fórmulas en PASO 4 y PASO 5, verificar datos de entrada

---

## 📝 LOGS Y REPORTES

El script genera automáticamente:

1. **Console output**: Ver en pantalla cada validación
2. **Checkpoints**: Archivos CSV guardados después de cada paso
3. **Integration report**: Reporte final con métricas
4. **Variable dictionary**: Diccionario de 187 variables

---

## 🔄 REEJECUTAR DESDE UN PASO ESPECÍFICO

Si necesitas reejecutar desde un paso intermedio:

```r
# Cargar checkpoint del paso anterior
v8_checkpoint <- read_csv("../../data/processed/final/checkpoint_step3.csv")

# Continuar desde ahí
# (Modificar script para empezar desde el checkpoint)
```

---

## 📞 SOPORTE

**Documentación detallada**: Ver `00_INTEGRATION_GUIDE.md`

**Metodología SDI v2.0**: Ver `../README_SDI_v2.0.md`

**Issues conocidos**: Ver proyecto en Git

---

## ✅ CHECKLIST FINAL

Después de ejecutar la integración:

- [ ] MACRODATABASE_V9_OFFICIAL.csv creado
- [ ] 187 columnas verificadas
- [ ] ~1,680 filas verificadas
- [ ] Correlación SDI v1.5 vs v2.0 razonable (0.80-0.90)
- [ ] Cuadrantes balanceados (4 grupos)
- [ ] Diccionario de variables generado
- [ ] Commit en git
- [ ] Backup de V8 guardado

---

**Próximo paso**: Integrar V9 al backend API (.NET controllers)
