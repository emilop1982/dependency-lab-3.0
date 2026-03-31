# 📁 INSTRUCCIONES: Dónde Colocar los Datos SRO

**Fecha:** 30 de Marzo 2026
**Para:** Integración datos SRO Vietnam, Indonesia, Malasia

---

## 🎯 ESTRUCTURA CREADA

He creado las siguientes carpetas para organizar tus datos:

```
/Data/raw/SRO/
├── Vietnam/
│   └── ORIGINAL/          ← COLOCA AQUÍ tus archivos Vietnam
├── Indonesia/
│   └── ORIGINAL/          ← COLOCA AQUÍ tus archivos Indonesia
└── Malaysia/
    └── ORIGINAL/          ← COLOCA AQUÍ tus archivos Malaysia
```

---

## 📥 CÓMO COLOCAR TUS DATOS

### Paso 1: Localiza tus archivos descargados

Busca en tu computadora los datos SRO que mencionaste que ya tienes para:
- Vietnam
- Indonesia
- Malasia

Pueden estar en formato:
- CSV (`.csv`)
- Excel (`.xlsx`, `.xls`)
- JSON (`.json`)
- Múltiples archivos en una carpeta

---

### Paso 2: Copia los archivos a las carpetas ORIGINAL

**Para Vietnam:**
```
Tus archivos → /Users/emiliano/Desktop/Dependency_Lab_3.0/Data/raw/SRO/Vietnam/ORIGINAL/
```

**Para Indonesia:**
```
Tus archivos → /Users/emiliano/Desktop/Dependency_Lab_3.0/Data/raw/SRO/Indonesia/ORIGINAL/
```

**Para Malasia:**
```
Tus archivos → /Users/emiliano/Desktop/Dependency_Lab_3.0/Data/raw/SRO/Malaysia/ORIGINAL/
```

**IMPORTANTE:**
- ✅ **COPIA** los archivos (no muevas), así mantienes backup en ubicación original
- ✅ Coloca TODO lo que tengas para cada país
- ✅ No cambies nombres de archivos (lo haremos después)

---

### Paso 3: Infórmame qué archivos colocaste

Una vez copiados, dime:

1. **¿Cuántos archivos hay por país?**
   - Vietnam: ¿1 archivo? ¿varios?
   - Indonesia: ¿1 archivo? ¿varios?
   - Malasia: ¿1 archivo? ¿varios?

2. **¿Qué formato tienen?**
   - CSV, Excel, JSON, otro

3. **¿Qué variables/columnas incluyen?** (aproximadamente)
   - Ejemplo: "educación, salud, demografía"
   - O: "no estoy seguro, varios indicadores"

4. **¿Qué años cubren?**
   - Ejemplo: 1995-2023, 2000-2020, etc.

---

## 🔍 CÓMO VER SI LO HICISTE BIEN

Abre Terminal y ejecuta:

```bash
ls -la /Users/emiliano/Desktop/Dependency_Lab_3.0/Data/raw/SRO/Vietnam/ORIGINAL/
ls -la /Users/emiliano/Desktop/Dependency_Lab_3.0/Data/raw/SRO/Indonesia/ORIGINAL/
ls -la /Users/emiliano/Desktop/Dependency_Lab_3.0/Data/raw/SRO/Malaysia/ORIGINAL/
```

Deberías ver listados de archivos en cada carpeta.

---

## ❓ SI NO ENCUENTRAS LOS ARCHIVOS

Si no recuerdas dónde guardaste los datos SRO, puedes buscarlos:

**Opción 1 - Buscar por nombre:**
```bash
find ~/Desktop -name "*vietnam*" -o -name "*indonesia*" -o -name "*SRO*" 2>/dev/null | grep -v Library
```

**Opción 2 - Buscar archivos CSV/Excel recientes:**
```bash
find ~/Desktop -name "*.csv" -o -name "*.xlsx" -mtime -60 2>/dev/null | grep -v Library
```

**Opción 3 - Buscar en Downloads:**
```bash
ls -lht ~/Downloads/*.{csv,xlsx,xls} 2>/dev/null | head -20
```

---

## 📋 VARIABLES SRO QUE ESPERAMOS

Según el plan, los datos SRO deberían incluir variables como:

**LEVEL 3 - Human Capital:**
- Secondary enrollment rate
- Tertiary enrollment rate
- Public education expenditure % GDP
- Mean years of schooling
- Researchers per million
- R&D expenditure % GDP
- Population & demographics

**LEVEL 4 - Social Cohesion:**
- Gini coefficient
- Income inequality
- Urbanization rate
- Informal employment rate
- Vulnerable employment
- Social protection coverage

**No te preocupes si no tienen todas** - trabajamos con lo que tengas.

---

## ⏭️ PRÓXIMO PASO

Una vez que coloques los archivos e me informes:

1. Crearé scripts de limpieza personalizados para cada país
2. Estandarizaremos formatos
3. Generaremos archivos procesados limpios
4. Integraremos en el sistema

**Tiempo estimado después de colocar archivos:** 2-3 horas

---

## 💡 EJEMPLO DE CÓMO DEBERÍA QUEDAR

```
/Data/raw/SRO/Vietnam/ORIGINAL/
  ├── vietnam_education_data.csv
  ├── vietnam_labor_statistics.xlsx
  └── vietnam_demographics.csv

/Data/raw/SRO/Indonesia/ORIGINAL/
  └── indonesia_sro_complete.xlsx

/Data/raw/SRO/Malaysia/ORIGINAL/
  ├── mys_human_capital.csv
  └── mys_social_indicators.csv
```

---

**¿Listo para copiar los archivos?** 📂
