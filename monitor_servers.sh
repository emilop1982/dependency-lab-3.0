#!/bin/bash
# Script de monitoreo continuo - reinicia servidores si se caen

BACKEND_DIR="/Users/emiliano/Desktop/Dependency_Lab_3.0/backend/ResearchAutomation.API"
FRONTEND_DIR="/Users/emiliano/Desktop/Dependency_Lab_3.0/frontend/public"
BACKEND_PORT=6001
FRONTEND_PORT=8082
CHECK_INTERVAL=30  # segundos

echo "=================================="
echo "DEPENDENCY LAB - Server Monitor"
echo "=================================="
echo "Checking every $CHECK_INTERVAL seconds..."
echo "Press Ctrl+C to stop monitoring"
echo "=================================="
echo ""

# Function to check if port is in use
port_in_use() {
    lsof -i :"$1" -sTCP:LISTEN >/dev/null 2>&1
}

# Function to start backend
start_backend() {
    echo "[$(date '+%Y-%m-%d %H:%M:%S')] [BACKEND] Starting API on port $BACKEND_PORT..."
    cd "$BACKEND_DIR" || return 1
    nohup ./bin/Debug/net8.0/ResearchAutomation.API --urls http://localhost:$BACKEND_PORT > api.log 2>&1 &
    echo $! > /tmp/dependency_lab_backend.pid
    sleep 3

    if port_in_use $BACKEND_PORT; then
        echo "[$(date '+%Y-%m-%d %H:%M:%S')] [BACKEND] ✓ API restarted successfully"
        return 0
    else
        echo "[$(date '+%Y-%m-%d %H:%M:%S')] [BACKEND] ✗ Failed to restart API"
        return 1
    fi
}

# Function to start frontend
start_frontend() {
    echo "[$(date '+%Y-%m-%d %H:%M:%S')] [FRONTEND] Starting HTTP server on port $FRONTEND_PORT..."
    cd "$FRONTEND_DIR" || return 1
    nohup python3 -m http.server $FRONTEND_PORT > http_server.log 2>&1 &
    echo $! > /tmp/dependency_lab_frontend.pid
    sleep 2

    if port_in_use $FRONTEND_PORT; then
        echo "[$(date '+%Y-%m-%d %H:%M:%S')] [FRONTEND] ✓ HTTP server restarted successfully"
        return 0
    else
        echo "[$(date '+%Y-%m-%d %H:%M:%S')] [FRONTEND] ✗ Failed to restart HTTP server"
        return 1
    fi
}

# Monitor loop
while true; do
    # Check backend
    if ! port_in_use $BACKEND_PORT; then
        echo "[$(date '+%Y-%m-%d %H:%M:%S')] [BACKEND] ⚠ API DOWN - attempting restart..."
        start_backend
    fi

    # Check frontend
    if ! port_in_use $FRONTEND_PORT; then
        echo "[$(date '+%Y-%m-%d %H:%M:%S')] [FRONTEND] ⚠ HTTP server DOWN - attempting restart..."
        start_frontend
    fi

    sleep $CHECK_INTERVAL
done
