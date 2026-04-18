# Dependency Lab - Server Management

## Quick Start

Para iniciar el dashboard completo, ejecutá:

```bash
cd /Users/emiliano/Desktop/Dependency_Lab_3.0
./start_servers.sh
```

Luego abrí en el navegador: **http://localhost:8082/dashboard-with-sro.html**

---

## Scripts Disponibles

### 1. **start_servers.sh** - Iniciar servidores

```bash
./start_servers.sh
```

Inicia ambos servidores (Backend API + Frontend HTTP) si no están corriendo.

**Puertos:**
- Backend API: `6001`
- Frontend HTTP: `8082`

**Logs:**
- Backend: `/Users/emiliano/Desktop/Dependency_Lab_3.0/backend/ResearchAutomation.API/api.log`
- Frontend: `/Users/emiliano/Desktop/Dependency_Lab_3.0/frontend/public/http_server.log`

---

### 2. **check_servers.sh** - Verificar estado

```bash
./check_servers.sh
```

Muestra:
- ✅ Estado de cada servidor (RUNNING / NOT RUNNING)
- ✅ PID de los procesos
- ✅ Resultado de test de endpoints principales

**Endpoints verificados:**
- `GET /api/SDI/components`
- `GET /api/SMC/components`
- `GET /api/SRO/data`
- `GET /api/SRO/indices`
- `GET /api/Descriptive/variables`
- `GET /api/Network/countries`

---

### 3. **stop_servers.sh** - Detener servidores

```bash
./stop_servers.sh
```

Detiene ambos servidores de forma segura usando los PIDs guardados.

---

### 4. **monitor_servers.sh** - Monitoreo automático

```bash
./monitor_servers.sh
```

**Monitoreo continuo** que verifica cada 30 segundos si los servidores están corriendo.
Si algún servidor se cae, **lo reinicia automáticamente**.

Para dejarlo corriendo en segundo plano:

```bash
nohup ./monitor_servers.sh > monitor.log 2>&1 &
```

Para detener el monitor:

```bash
ps aux | grep monitor_servers.sh | grep -v grep | awk '{print $2}' | xargs kill
```

---

## Solución de Problemas

### El dashboard no carga

1. Verificá el estado:
   ```bash
   ./check_servers.sh
   ```

2. Si algún servidor no está corriendo:
   ```bash
   ./start_servers.sh
   ```

3. Si sigue fallando, reiniciá todo:
   ```bash
   ./stop_servers.sh
   ./start_servers.sh
   ```

### El backend API no responde

1. Verificá que el puerto 6001 esté libre:
   ```bash
   lsof -i :6001
   ```

2. Revisá los logs:
   ```bash
   tail -f backend/ResearchAutomation.API/api.log
   ```

3. Reiniciá manualmente:
   ```bash
   cd backend/ResearchAutomation.API
   ./bin/Debug/net8.0/ResearchAutomation.API --urls http://localhost:6001
   ```

### Error "Connection Refused" en el navegador

Esto significa que el **backend API no está corriendo**. Ejecutá:

```bash
./start_servers.sh
```

Y recargá la página (F5).

---

## Iniciar automáticamente al boot (macOS)

Para que los servidores se inicien automáticamente cuando prendés la computadora:

1. Crear LaunchAgent:
   ```bash
   cat > ~/Library/LaunchAgents/com.dependencylab.servers.plist << 'EOF'
   <?xml version="1.0" encoding="UTF-8"?>
   <!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
   <plist version="1.0">
   <dict>
       <key>Label</key>
       <string>com.dependencylab.servers</string>
       <key>ProgramArguments</key>
       <array>
           <string>/Users/emiliano/Desktop/Dependency_Lab_3.0/start_servers.sh</string>
       </array>
       <key>RunAtLoad</key>
       <true/>
       <key>KeepAlive</key>
       <true/>
       <key>StandardOutPath</key>
       <string>/tmp/dependency_lab_startup.log</string>
       <key>StandardErrorPath</key>
       <string>/tmp/dependency_lab_startup_error.log</string>
   </dict>
   </plist>
   EOF
   ```

2. Cargar el LaunchAgent:
   ```bash
   launchctl load ~/Library/LaunchAgents/com.dependencylab.servers.plist
   ```

3. Para desactivar:
   ```bash
   launchctl unload ~/Library/LaunchAgents/com.dependencylab.servers.plist
   ```

---

## Arquitectura

```
┌─────────────────────────────────────────────────┐
│  Browser: http://localhost:8082                 │
│  dashboard-with-sro.html                        │
└─────────────────┬───────────────────────────────┘
                  │
                  │ HTTP Requests
                  │
┌─────────────────▼───────────────────────────────┐
│  Frontend HTTP Server (Python)                  │
│  Port: 8082                                     │
│  Serves: Static HTML/JS/CSS                     │
└─────────────────────────────────────────────────┘
                  │
                  │ API Calls
                  │ (fetch to localhost:6001)
                  │
┌─────────────────▼───────────────────────────────┐
│  Backend API (.NET 8)                           │
│  Port: 6001                                     │
│  Endpoints: /api/SDI, /api/SMC, /api/SRO       │
│  Database: MACRODATABASE_V10 (CSV 706MB)       │
└─────────────────────────────────────────────────┘
```

---

## Endpoints Completos

| Endpoint | Método | Descripción | Estado |
|----------|--------|-------------|--------|
| `/api/SDI/components` | GET | Componentes del SDI por año | ✅ 200 |
| `/api/SMC/components` | GET | Componentes del SMC por año | ✅ 200 |
| `/api/SRO/data` | GET | Datos SRO por país/año | ✅ 200 |
| `/api/SRO/indices` | GET | Índices SRO calculados | ✅ 200 |
| `/api/SRO/countries` | GET | Lista países SRO disponibles | ✅ 200 |
| `/api/SRO/dimensions` | GET | Dimensiones SRO (L1-L4) | ✅ 200 |
| `/api/SRO/timeseries/{country}/{var}` | GET | Serie temporal de variable | ⚠️ WIP |
| `/api/Descriptive/variables` | GET | Variables disponibles | ✅ 200 |
| `/api/Descriptive/statistics` | POST | Estadísticas descriptivas | ✅ |
| `/api/Descriptive/correlations` | POST | Matriz de correlaciones | ✅ |
| `/api/Econometric/ols` | POST | Regresión OLS | ✅ |
| `/api/Network/countries` | GET | Países red comercial | ✅ 200 |
| `/api/Network/build` | POST | Construir red | ✅ |

---

## Notas

- Los servidores **NO se inician automáticamente** al reiniciar la computadora (excepto si configuraste LaunchAgent)
- Siempre ejecutá `./check_servers.sh` antes de trabajar
- Si vas a estar trabajando varias horas, considerá usar `./monitor_servers.sh` para que los servidores se reinicien automáticamente si se caen
