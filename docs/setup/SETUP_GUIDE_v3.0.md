# Dependency Lab 3.0 - Setup Guide

## Requisitos

### Software
- **.NET SDK** >= 8.0
- **Python** >= 3.8
- **R** >= 4.0
- **Git**

### Cuentas
- Claude API key (Anthropic)

---

## Instalación

### 1. Verificar setup

```bash
cd /Users/emiliano/Desktop/Dependency_Lab_3.0

# Verificar estructura
ls -la
# Deberías ver: backend, frontend, data, scripts, literature_service, docs

# Verificar symlinks
ls -la data/input/baci/raw
ls -la literature_service/papers
ls -la literature_service/chroma_db
```

### 2. Backend

```bash
cd backend/API/ResearchAutomation.API

# Instalar dependencias
dotnet restore

# Configurar API key
nano appsettings.json
# Agregar tu Claude API key en "Claude": { "ApiKey": "sk-ant-..." }

# Ejecutar
dotnet run

# Verificar
curl http://localhost:6000/api/health
```

### 3. Literature Service

```bash
cd literature_service

# Crear virtual environment
python3 -m venv venv
source venv/bin/activate

# Instalar dependencias
pip install -r requirements.txt

# Ejecutar
python app.py

# Verificar
curl http://localhost:6001/health
```

### 4. Frontend

```bash
cd frontend/public

# Abrir en browser
open dashboard-v2.html
# o
firefox dashboard-v2.html
```

---

## Verificación

### Checklist

- [ ] Backend en http://localhost:6000
- [ ] Literature service en http://localhost:6001
- [ ] Dashboard carga correctamente
- [ ] Tabs 1-6 funcionan
- [ ] AI Reports conecta con literatura

---

## Troubleshooting

### Backend no inicia
- Verificar que puerto 6000 esté libre: `lsof -i :6000`
- Verificar rutas en appsettings.json

### Literature service no inicia
- Verificar que puerto 6001 esté libre: `lsof -i :6001`
- Verificar symlinks a papers y chroma_db

### Dashboard no carga datos
- Verificar que backend esté corriendo
- Abrir DevTools (F12) y revisar console

---

## Desarrollo

Una vez verificado que todo funciona como v2.0, proceder a:

1. Crear scripts de extracción (ver `docs/PLAN_MAESTRO_SDI_v2.0.md`)
2. Ejecutar pipeline de datos
3. Extender backend
4. Crear dashboard v3

