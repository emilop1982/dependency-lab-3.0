# Dependency Lab 3.0

**Versión**: 3.0 (Desarrollo)
**Base**: Dependency Lab 2.0
**Fecha**: Marzo 2026
**Estado**: 🚧 En Construcción

---

## 🎯 Objetivo

Ambiente de desarrollo aislado para implementar **SDI v2.0** con:
- ✅ Currency Hierarchy (CH) - 5 variables
- ✅ Expanded Social Reproduction (ESR) - 8 variables
- ✅ State Mediating Capacity (SMC) - 7 variables
- ✅ Ampliación a 42 países
- ✅ Matriz SDI × SMC (4 cuadrantes)

---

## 📂 Estructura

```
Dependency_Lab_3.0/
├── backend/           # API .NET (puerto 6000)
├── frontend/          # Dashboard HTML/JS
├── data/              # Databases (con symlinks)
├── scripts/           # Pipeline R completo
├── literature_service # Python service (puerto 6001)
└── docs/              # Documentación
```

---

## 🚀 Quick Start

### 1. Backend (.NET)

```bash
cd backend/API/ResearchAutomation.API
dotnet restore
dotnet run
# → http://localhost:6000
```

### 2. Literature Service (Python)

```bash
cd literature_service
python3 -m venv venv
source venv/bin/activate
pip install -r requirements.txt
python app.py
# → http://localhost:6001
```

### 3. Frontend

```bash
cd frontend/public
open dashboard-v2.html
# o en browser: file:///.../Dependency_Lab_3.0/frontend/public/dashboard-v2.html
```

---

## ⚙️ Configuración

### Backend

Editar `backend/API/ResearchAutomation.API/appsettings.json`:
- Agregar tu Claude API key
- Verificar rutas de datos

### Literature Service

- Usa symlinks a papers y chroma_db del proyecto original
- Puerto configurado: 6001

---

## 📊 Datos

- **MACRODATABASE_V8**: Copiado desde v2.0
- **BACI**: Symlink a v2.0 (no duplicado)
- **Papers**: Symlink a v2.0 (no duplicado)
- **ChromaDB**: Symlink a v2.0 (no duplicado)

**Total espacio usado**: ~500MB (vs ~10GB si se copiara todo)

---

## 🔧 Desarrollo

### Próximos pasos:

1. ✅ Setup completado
2. ⏳ Crear scripts de extracción de datos (CH/ESR/SMC)
3. ⏳ Crear scripts de procesamiento
4. ⏳ Extender backend con nuevos controllers
5. ⏳ Crear dashboard v3 con nuevos tabs

Ver: `docs/PLAN_MAESTRO_SDI_v2.0.md`

---

## ⚠️ IMPORTANTE

- **NO modificar** nada en `/Users/emiliano/Desktop/research_automation_agents`
- **Este es un ambiente de desarrollo aislado**
- **Dependency Lab 2.0 sigue funcionando intacto**

---

## 📝 Changelog

### v3.0-dev (En progreso)
- Setup inicial del ambiente de desarrollo
- Copia de v2.0 funcionando
- Configuración de puertos 6000/6001
- Symlinks para datos pesados

---

**Creado**: Marzo 6, 2026
**Autor**: Emiliano López + Claude Code
