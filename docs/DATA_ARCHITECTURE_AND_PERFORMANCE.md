# Arquitectura de Datos y Performance
**Dependency Lab 3.0**
**Fecha**: 10 Abril 2026
**Estado**: Documentación Técnica

---

## 🏗️ ARQUITECTURA ACTUAL

### Diagrama de Flujo de Datos

```
┌─────────────────────────────────────────────────────────────┐
│ FUENTES EXTERNAS                                             │
│ World Bank, IMF, OECD, ILO, WHO, UNESCO, etc.               │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────────┐
│ FASE 1: EXTRACCIÓN (R Scripts)                              │
│ /scripts/00_data_extraction/                                │
│   ├── CH/ (5 scripts)                                       │
│   ├── ESR/ (8 scripts)                                      │
│   ├── SMC/ (7 scripts)                                      │
│   └── Output: CSV individuales por variable                 │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────────┐
│ FASE 2: PROCESAMIENTO (R Scripts)                           │
│ /scripts/01_data_processing/                                │
│   ├── 01_calculate_CH_index.R                               │
│   ├── 02_calculate_ESR_index.R                              │
│   ├── 03_calculate_SMC_index.R                              │
│   ├── 04_apply_adjustments.R (FD_adj, DD_adj)               │
│   ├── 05_generate_SDI_v2.0.R                                │
│   └── 07_generate_matrix_data.R                             │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────────┐
│ MACRODATABASE_V10_with_SRO.csv                              │
│ • Tamaño: 706 MB                                            │
│ • Filas: 275,284                                            │
│ • Columnas: 381 variables                                   │
│ • Período: 1960-2024                                        │
│ • Países: 45                                                │
│ • Formato: CSV con headers                                  │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────────┐
│ BACKEND API (.NET 8.0)                                      │
│ /backend/ResearchAutomation.API/                            │
│                                                              │
│ MacroDatabaseCache.cs (Singleton)                           │
│   ├── LoadDatabase() → Lee CSV al inicio                    │
│   ├── Tiempo: ~40-75 segundos                               │
│   ├── Memoria: ~2 GB                                        │
│   └── Cache: List<Dictionary<string, string>>               │
│                                                              │
│ Controllers (8):                                             │
│   ├── DescriptiveController.cs                              │
│   ├── EconometricController.cs                              │
│   ├── NetworkController.cs                                  │
│   ├── SDIController.cs                                      │
│   ├── SMCController.cs                                      │
│   ├── SROController.cs                                      │
│   └── ReportController.cs                                   │
│                                                              │
│ Query Performance (post-carga):                             │
│   ├── LINQ queries en memoria                               │
│   └── Tiempo: <1 segundo                                    │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ▼ HTTP/REST API (Port 6001)
┌─────────────────────────────────────────────────────────────┐
│ FRONTEND (HTML + JavaScript)                                │
│ /frontend/public/                                           │
│   ├── dashboard-with-integration.html (Main)                │
│   ├── dashboard-with-sro.html (SRO)                         │
│   └── Python HTTP Server (Port 8082)                        │
│                                                              │
│ Visualizaciones:                                             │
│   ├── Plotly.js (charts)                                    │
│   ├── Cytoscape.js (networks)                               │
│   └── Mapas (ECharts/GeoJSON)                               │
└─────────────────────────────────────────────────────────────┘
```

---

## ⚡ ANÁLISIS DE PERFORMANCE

### Estado Actual

#### ✅ Ventajas del Sistema Actual (CSV + In-Memory Cache)

1. **Simplicidad**
   - No requiere servidor de base de datos
   - Instalación: solo copiar archivos CSV
   - Portable: funciona en cualquier máquina

2. **Performance de Queries (después de carga inicial)**
   - Queries < 1 segundo
   - LINQ en memoria es muy rápido
   - No latencia de red (DB local)

3. **Desarrollo**
   - Fácil debugging (abrir CSV en Excel/LibreOffice)
   - Versionado simple con git (aunque 706MB es grande)
   - R scripts pueden leer/escribir directamente

4. **Confiabilidad**
   - No hay servidor DB que pueda caerse
   - No hay problemas de conexión
   - No hay corrupción de índices

#### ⚠️ Problemas del Sistema Actual

1. **Tiempo de Inicio del Backend: 40-75 segundos**
   ```
   Breakdown:
   - Leer 706 MB de disco: ~10-15 seg
   - Parsear 275,284 filas × 381 cols: ~25-40 seg
   - Construir estructuras en memoria: ~5-10 seg
   - Validaciones y transformaciones: ~10-20 seg
   ```

   **Impacto**: Cada vez que reinicias el backend (cambios de código, crashes), hay que esperar >1 minuto.

2. **Uso de Memoria: ~2 GB RAM**
   ```
   Cálculo aproximado:
   - 275,284 filas × 381 cols = 104,883,204 valores
   - Promedio ~15 bytes/valor (string) = 1.57 GB
   - Overhead .NET (objetos, referencias) = ~400 MB
   - Total: ~2 GB
   ```

   **Impacto**: Backend consume mucha RAM (problema en servidores compartidos).

3. **Dificultad para Actualizar Datos**
   - Si actualizas MACRODATABASE_V10.csv, hay que:
     1. Detener backend
     2. Reemplazar archivo
     3. Reiniciar backend (esperar 75 seg)

   **Impacto**: Flujo de trabajo lento durante desarrollo/análisis iterativo.

4. **Escalabilidad Limitada**
   - Si llegas a 100 países × 500 variables × 65 años = 3.25M filas
   - Tamaño CSV: ~2-3 GB
   - Memoria: ~6-8 GB
   - Tiempo de carga: 3-5 minutos

   **Impacto**: Expansión geográfica tiene límite práctico.

5. **Git Performance**
   - 706 MB CSV es grande para git
   - Cada commit con cambios al CSV = 706 MB más en repo
   - Clones lentos

   **Impacto**: Colaboración difícil, repositorio crece rápido.

---

## 🔧 OPCIONES DE MEJORA

### OPCIÓN 1: Optimizaciones CSV (Sin Cambiar Arquitectura)

#### 1.1 Lazy Loading (Carga por Demanda)
**Concepto**: No cargar todo el CSV al inicio, solo cargar columnas/años necesarios.

**Implementación**:
```csharp
public class OptimizedCsvLoader
{
    // En lugar de cargar todo:
    private Dictionary<string, LazyColumn> _lazyColumns;

    public LazyColumn GetVariable(string varName)
    {
        if (!_lazyColumns.ContainsKey(varName))
        {
            // Lee solo esa columna del CSV
            _lazyColumns[varName] = LoadColumn(varName);
        }
        return _lazyColumns[varName];
    }
}
```

**Beneficios**:
- Tiempo de inicio: 5-10 seg (solo lee headers)
- Memoria inicial: ~100 MB
- Memoria crece según lo que se use

**Desventajas**:
- Primera query de una variable: 1-2 seg (cargar columna)
- Queries subsecuentes: <1 seg (cached)

**Esfuerzo**: 1-2 días
**Riesgo**: BAJO

---

#### 1.2 Compresión CSV (GZIP)
**Concepto**: Comprimir MACRODATABASE_V10.csv con gzip.

**Implementación**:
```bash
# Comprimir
gzip -k MACRODATABASE_V10_with_SRO.csv
# Resultado: MACRODATABASE_V10_with_SRO.csv.gz (~150-200 MB)

# .NET puede leer directamente:
using (var stream = new GZipStream(File.OpenRead("file.csv.gz"), CompressionMode.Decompress))
{
    // CsvHelper puede leer del stream
}
```

**Beneficios**:
- Tamaño en disco: 706 MB → ~150 MB (75% reducción)
- Git: Commits más pequeños
- Tiempo de carga: Similar (descompresión rápida)

**Desventajas**:
- No se puede abrir directamente en Excel (hay que descomprimir primero)

**Esfuerzo**: 1 hora
**Riesgo**: CERO

---

#### 1.3 Particionamiento por Año
**Concepto**: Dividir MACRODATABASE_V10.csv en múltiples archivos por período.

**Estructura**:
```
/data/processed/MACRODATABASE_V10/
  ├── macrodatabase_1960_1979.csv (80 MB)
  ├── macrodatabase_1980_1999.csv (120 MB)
  ├── macrodatabase_2000_2024.csv (180 MB)
  └── macrodatabase_indices.csv (50 MB - solo índices calculados)
```

**Beneficios**:
- Cargar solo años necesarios (ej. 2000-2024 = 180 MB)
- Queries temporales más eficientes

**Desventajas**:
- Queries multi-período requieren combinar archivos
- Más complejidad en código

**Esfuerzo**: 2-3 días
**Riesgo**: BAJO-MEDIO

---

#### 1.4 Cacheo Inteligente + TTL
**Concepto**: Cache solo variables usadas frecuentemente, con Time-To-Live.

**Implementación**:
```csharp
public class SmartCache
{
    private Dictionary<string, CachedVariable> _cache;

    public void CacheVariable(string varName, TimeSpan ttl)
    {
        _cache[varName] = new CachedVariable
        {
            Data = LoadFromDisk(varName),
            ExpiresAt = DateTime.Now + ttl,
            AccessCount = 0
        };
    }

    // Cache variables SDI frecuentes, descartar variables raras
}
```

**Beneficios**:
- Memoria: ~500 MB (solo variables frecuentes)
- Performance: Similar a cache completo para queries comunes

**Desventajas**:
- Primera query de variable rara: lenta
- Complejidad de gestión de cache

**Esfuerzo**: 3-4 días
**Riesgo**: MEDIO

---

### OPCIÓN 2: Migración a SQLite (Recomendada)

#### 2.1 Por qué SQLite

**Características**:
- Base de datos relacional completa
- Archivo único `.db` (como CSV pero binario)
- No requiere servidor separado
- Muy rápida con índices
- Soporte nativo en .NET

**Comparación**:
| Métrica | CSV Actual | SQLite |
|---------|-----------|--------|
| **Tamaño en disco** | 706 MB | ~400 MB (comprimido internamente) |
| **Tiempo de inicio backend** | 40-75 seg | 5-10 seg (solo abrir conexión) |
| **Memoria RAM** | 2 GB (todo cargado) | 50-200 MB (solo queries activas) |
| **Tiempo de query** | <1 seg (en memoria) | <1 seg (con índices) |
| **Actualización datos** | Reiniciar backend | INSERT/UPDATE directo |
| **Portabilidad** | ✅ Muy alta | ✅ Muy alta (archivo único) |
| **Complejidad** | ✅ Muy simple | ⚠️ Media (SQL) |

---

#### 2.2 Diseño de Schema SQL

```sql
-- Tabla principal
CREATE TABLE macrodata (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    iso3 TEXT NOT NULL,
    country TEXT,
    year INTEGER NOT NULL,

    -- Dimensiones SDI
    CD REAL,
    FD REAL,
    FD_adj REAL,
    PD REAL,
    TD REAL,
    ND REAL,
    DD REAL,
    DD_adj REAL,

    -- Índices
    SDI REAL,
    SDI_v2_0 REAL,
    SMC_index REAL,
    CH_index REAL,
    ESR_v2 REAL,

    -- Variables CH (5)
    CH_fc_debt_ratio REAL,
    CH_fc_debt_inverted REAL,
    CH_sdr_weight REAL,
    CH_swap_access REAL,
    CH_fx_reserves REAL,

    -- Variables ESR (6-8)
    ESR_life_exp REAL,
    ESR_life_exp_norm REAL,
    ESR_education_norm REAL,
    ESR_flfp_norm REAL,
    ESR_mmr_norm REAL,
    ESR_food_norm REAL,

    -- Variables SMC (7)
    SMC_mva REAL,
    SMC_gfcf_public REAL,
    SMC_kaopen REAL,
    SMC_cbi REAL,
    SMC_fdi_regulation REAL,
    SMC_monetary_sov REAL,

    -- ... (resto de 381 variables)

    UNIQUE(iso3, year)
);

-- Índices para queries rápidas
CREATE INDEX idx_year ON macrodata(year);
CREATE INDEX idx_country ON macrodata(iso3);
CREATE INDEX idx_country_year ON macrodata(iso3, year);

-- Tabla de metadatos de variables
CREATE TABLE variable_metadata (
    variable_name TEXT PRIMARY KEY,
    description TEXT,
    source TEXT,
    unit TEXT,
    category TEXT  -- 'SDI', 'CH', 'ESR', 'SMC', 'SRO'
);

-- Tabla de países
CREATE TABLE countries (
    iso3 TEXT PRIMARY KEY,
    name TEXT,
    region TEXT,
    income_group TEXT
);
```

---

#### 2.3 Script de Migración CSV → SQLite

```python
# migrate_csv_to_sqlite.py
import pandas as pd
import sqlite3

# Leer CSV
print("Leyendo MACRODATABASE_V10_with_SRO.csv...")
df = pd.read_csv('data/processed/MACRODATABASE_V10/MACRODATABASE_V10_with_SRO.csv')

# Crear DB
print("Creando macrodatabase.db...")
conn = sqlite3.connect('data/processed/MACRODATABASE_V10/macrodatabase.db')

# Escribir a SQLite
print("Escribiendo datos a SQLite...")
df.to_sql('macrodata', conn, if_exists='replace', index=False)

# Crear índices
print("Creando índices...")
conn.execute('CREATE INDEX idx_year ON macrodata(year)')
conn.execute('CREATE INDEX idx_country ON macrodata(iso3)')
conn.execute('CREATE INDEX idx_country_year ON macrodata(iso3, year)')

# Verificar
print(f"Total filas: {conn.execute('SELECT COUNT(*) FROM macrodata').fetchone()[0]}")

conn.close()
print("✅ Migración completada")
```

**Tiempo de ejecución**: ~2-3 minutos (una sola vez)

---

#### 2.4 Cambios en Backend .NET

```csharp
// Services/MacroDatabaseService.cs
using Microsoft.Data.Sqlite;
using Dapper;

public class MacroDatabaseService
{
    private readonly string _connectionString;

    public MacroDatabaseService(IConfiguration config)
    {
        var dbPath = config["DatabasePath"];
        _connectionString = $"Data Source={dbPath}";
    }

    public async Task<IEnumerable<dynamic>> GetDataAsync(
        string variable,
        int? year = null,
        string country = null)
    {
        using var connection = new SqliteConnection(_connectionString);

        var sql = $"SELECT iso3, year, {variable} FROM macrodata WHERE 1=1";

        if (year.HasValue)
            sql += " AND year = @year";
        if (!string.IsNullOrEmpty(country))
            sql += " AND iso3 = @country";

        return await connection.QueryAsync(sql, new { year, country });
    }

    // Queries específicas con índices son RÁPIDAS
    public async Task<IEnumerable<SDIData>> GetSDIDataAsync(int year)
    {
        using var connection = new SqliteConnection(_connectionString);

        var sql = @"
            SELECT iso3, country, year, SDI_v2_0, SMC_index, CH_index, ESR_v2
            FROM macrodata
            WHERE year = @year AND SDI_v2_0 IS NOT NULL
            ORDER BY SDI_v2_0 DESC
        ";

        return await connection.QueryAsync<SDIData>(sql, new { year });
    }
}
```

**Beneficios**:
- Tiempo de inicio backend: ~5 seg (solo abrir conexión)
- Memoria: ~100 MB
- Queries igual de rápidas con índices

---

#### 2.5 Plan de Implementación SQLite

**FASE 1: Preparación (1 día)**
1. ✅ Crear script de migración CSV → SQLite
2. ✅ Generar macrodatabase.db (una vez)
3. ✅ Verificar que datos estén correctos
4. ✅ Benchmarks de queries (comparar con CSV)

**FASE 2: Backend Migration (1 día)**
1. Instalar paquete: `Microsoft.Data.Sqlite` + `Dapper`
2. Crear `MacroDatabaseService.cs` con queries SQL
3. Actualizar controllers para usar service en lugar de cache
4. Testing exhaustivo

**FASE 3: Rollout Gradual (1 día)**
1. Mantener CSV y SQLite en paralelo (config flag)
2. Testing en producción
3. Si funciona bien: deprecar CSV
4. Si hay problemas: rollback instantáneo a CSV

**Tiempo total**: 2-3 días
**Riesgo**: BAJO (rollback fácil)

---

### OPCIÓN 3: PostgreSQL (Para Futuro - Solo si Necesario)

**Cuándo considerar PostgreSQL:**
- Dashboard público con 100+ usuarios concurrentes
- Expansión a >200 países
- Necesitas análisis complejos (window functions, CTEs avanzados)
- Queries geoespaciales (PostGIS)

**Ventajas sobre SQLite:**
- Mejor para concurrencia (múltiples escrituras simultáneas)
- Análisis avanzados
- Extensiones (PostGIS, TimescaleDB)

**Desventajas:**
- Requiere servidor PostgreSQL corriendo
- Configuración más compleja
- Backup más complejo

**Recomendación**: **NO NECESARIO AHORA**. SQLite cubre perfectamente las necesidades actuales.

---

## 📊 COMPARACIÓN FINAL

| Característica | CSV Actual | CSV Optimizado | SQLite | PostgreSQL |
|----------------|-----------|----------------|--------|------------|
| **Tiempo inicio** | 40-75 seg | 10-20 seg | 5-10 seg | 10-15 seg |
| **Memoria** | 2 GB | 500 MB - 1 GB | 100-200 MB | 150-300 MB |
| **Query time** | <1 seg | <1 seg | <1 seg | <1 seg |
| **Actualización** | Reinicio | Reinicio | Directo | Directo |
| **Portabilidad** | ✅✅✅ | ✅✅✅ | ✅✅ | ⚠️ |
| **Complejidad** | ✅✅✅ | ✅✅ | ✅ | ⚠️ |
| **Escalabilidad** | ⚠️ | ✅ | ✅✅ | ✅✅✅ |
| **Esfuerzo impl.** | 0 días | 1-2 días | 2-3 días | 5-7 días |
| **Riesgo** | - | BAJO | BAJO | MEDIO |

---

## 🎯 RECOMENDACIÓN FINAL

### Para AHORA (Corto Plazo - Próximas 2 semanas):

**ESTRATEGIA: Optimizaciones CSV**
1. ✅ Implementar compresión GZIP (1 hora) - Sin riesgo
2. ✅ Implementar lazy loading (1-2 días) - Bajo riesgo
3. ✅ Benchmarks y medición de mejora

**Resultado esperado:**
- Tiempo de inicio: 40-75 seg → 10-20 seg (50-75% mejora)
- Memoria: 2 GB → 500 MB - 1 GB (50-75% mejora)
- Sin riesgos, sin cambios de arquitectura

---

### Para DESPUÉS (Si Expansión Continúa):

**ESTRATEGIA: Migración gradual a SQLite**

**Trigger**: Si llegas a:
- >80 países, o
- >500 variables, o
- >500 MB RAM de uso, o
- >30 seg tiempo de inicio optimizado

**Plan**:
1. Preparar migración SQLite (2-3 días)
2. Implementar en paralelo (config flag)
3. Testing exhaustivo
4. Rollout gradual
5. Deprecar CSV si todo funciona bien

**Beneficios**:
- Sistema preparado para escalar a 100+ países
- Performance óptima
- Actualizaciones de datos simples
- Bajo riesgo (rollback fácil)

---

### Para FUTURO (Solo si Dashboard es Público):

**PostgreSQL** solo si:
- Dashboard público con muchos usuarios
- Necesitas análisis geoespaciales complejos
- SMC/SDI requieren queries muy complejas

---

## 📝 ACCIÓN INMEDIATA

**Próximos pasos:**
1. [ ] Implementar compresión GZIP del CSV (hoy, 1 hora)
2. [ ] Implementar lazy loading básico (esta semana, 2 días)
3. [ ] Benchmarks antes/después
4. [ ] Preparar script de migración SQLite (cuando sea necesario)
5. [ ] Documentar este plan (✅ ya hecho)

**Responsable**: Claude Code + Emiliano
**Revisión**: Después de implementar optimizaciones CSV
