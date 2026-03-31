# FUNCIONALIDADES DEL DASHBOARD ORIGINAL (dependency-lab)

## Controllers Backend (Todos funcionaban)

1. **AnalysisController.cs** ✅
2. **DescriptiveController.cs** ✅
3. **EconometricController.cs** ✅ (con Agents completos)
4. **NetworkController.cs** ✅ (con datos BACI)
5. **ReportController.cs** ✅ (con Agents de Claude)
6. **SDIController.cs** ✅ (SDI v1.5)

## Pestañas Frontend (Original dependency-lab)

Detectadas en el dashboard:
1. SDI Interactive Map
2. Descriptive Statistics
3. Correlation Analysis
4. Econometric Analysis
5. Network Analysis
6. Bilateral Trade
7. SDI Components
8. AI Reports

## Funcionalidades que NO deben eliminarse

❌ **NO ELIMINAR:**
- Econometric Analysis (aunque use Agents)
- Network Analysis (aunque use BACI)
- Bilateral Trade
- Correlation Analysis (pestaña separada)
- AI Reports con Claude

## Estrategia de Migración

### Opción A: Copiar todo funcional del original
**Copiar controllers completos:**
- EconometricController.cs (con Agents)
- NetworkController.cs (con BACI logic)
- ReportController.cs (con Agents)

**Copiar Agents:**
- Toda la carpeta Core/Agents
- ResearchAutomation.Agents.csproj

**Copiar frontend funcional:**
- Todo el HTML de pestañas que funcionan
- Mantener toda funcionalidad existente

### Opción B: Actualizar gradualmente
**Mantener funcional:**
- Backend original funcionando
- Frontend original funcionando
- Añadir NUEVAS pestañas (CH, ESR, SMC)
- Actualizar SDI Map a v2.0
- Añadir SDI v2.0 SIN eliminar v1.5

## DECISIÓN REQUERIDA

¿Qué enfoque prefieres?

**A) Copiar TODO del original + añadir nuevas funcionalidades SDI v2.0**
- Ventaja: Nada se rompe, todo sigue funcionando
- Ventaja: Añadimos CH, ESR, SMC como NUEVAS pestañas
- Desventaja: Requiere copiar Agents completos

**B) Reconstruir sin Agents (lo que estábamos haciendo)**
- Ventaja: Código más limpio, sin dependencias complejas
- Desventaja: Perdemos Econometric y Network funcionales
- Desventaja: Perdemos AI Reports funcionales

**C) Híbrido: Copiar backend original completo, actualizar solo frontend**
- Copiar todo dependency-lab/backend a Dependency_Lab_3.0
- Mantener todos los Agents funcionando
- Actualizar frontend para usar SDI v2.0
- Añadir nuevas pestañas CH, ESR, SMC
- Mantener todas las pestañas originales

## Recomendación: OPCIÓN C (Híbrido)

1. **Backend:** Copiar TODO de dependency-lab (Agents incluidos)
2. **Frontend:** Actualizar dashboard con:
   - SDI v2.0 en mapa (mantener v1.5 disponible)
   - AÑADIR pestañas: CH, ESR, SMC
   - MANTENER pestañas: Econometric, Network, Bilateral Trade, AI Reports
3. **Datos:** Actualizar a MACRODATABASE_V9

### Pestañas finales (12 total):

1. SDI Interactive Map (actualizar a v2.0)
2. Descriptive Statistics ✓
3. Correlation Analysis ✓
4. Econometric Analysis ✓ (mantener)
5. Network Analysis ✓ (mantener)
6. Bilateral Trade ✓ (mantener)
7. SDI Components (actualizar a v2.0)
8. **Currency Hierarchy** (NUEVO)
9. **Social Reproduction** (NUEVO)
10. **State Capacity** (NUEVO)
11. AI Reports ✓ (mantener)
12. **Methodology** (NUEVO)

¿Procedo con Opción C (Híbrido)?
