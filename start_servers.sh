#!/bin/bash
# Script para iniciar y mantener corriendo Frontend y Backend

BACKEND_DIR="/Users/emiliano/Desktop/Dependency_Lab_3.0/backend/ResearchAutomation.API"
FRONTEND_DIR="/Users/emiliano/Desktop/Dependency_Lab_3.0/frontend/public"
BACKEND_PORT=6001
FRONTEND_PORT=8082

echo "=================================="
echo "DEPENDENCY LAB - Server Starter"
echo "=================================="
echo ""

# Function to check if port is in use
port_in_use() {
    lsof -i :"$1" -sTCP:LISTEN >/dev/null 2>&1
}

# Function to start backend
start_backend() {
    echo "[BACKEND] Starting API on port $BACKEND_PORT..."
    cd "$BACKEND_DIR" || exit 1
    nohup ./bin/Debug/net8.0/ResearchAutomation.API --urls http://localhost:$BACKEND_PORT > api.log 2>&1 &
    echo $! > /tmp/dependency_lab_backend.pid
    sleep 3

    if port_in_use $BACKEND_PORT; then
        echo "[BACKEND] ✓ API started successfully (PID: $(cat /tmp/dependency_lab_backend.pid))"
        echo "[BACKEND] Log: $BACKEND_DIR/api.log"
        return 0
    else
        echo "[BACKEND] ✗ Failed to start API"
        return 1
    fi
}

# Function to start frontend
start_frontend() {
    echo "[FRONTEND] Starting HTTP server on port $FRONTEND_PORT..."
    cd "$FRONTEND_DIR" || exit 1
    nohup python3 -m http.server $FRONTEND_PORT > http_server.log 2>&1 &
    echo $! > /tmp/dependency_lab_frontend.pid
    sleep 2

    if port_in_use $FRONTEND_PORT; then
        echo "[FRONTEND] ✓ HTTP server started successfully (PID: $(cat /tmp/dependency_lab_frontend.pid))"
        echo "[FRONTEND] Log: $FRONTEND_DIR/http_server.log"
        return 0
    else
        echo "[FRONTEND] ✗ Failed to start HTTP server"
        return 1
    fi
}

# Check and start backend
if port_in_use $BACKEND_PORT; then
    echo "[BACKEND] Already running on port $BACKEND_PORT"
else
    start_backend
fi

# Check and start frontend
if port_in_use $FRONTEND_PORT; then
    echo "[FRONTEND] Already running on port $FRONTEND_PORT"
else
    start_frontend
fi

echo ""
echo "=================================="
echo "Server Status:"
echo "=================================="
echo "Backend API:    http://localhost:$BACKEND_PORT"
echo "Frontend:       http://localhost:$FRONTEND_PORT/dashboard-with-sro.html"
echo ""
echo "To stop servers, run: ./stop_servers.sh"
echo "To check status, run: ./check_servers.sh"
echo "=================================="
