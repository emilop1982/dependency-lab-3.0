#!/bin/bash
# Script para detener Frontend y Backend

echo "=================================="
echo "DEPENDENCY LAB - Server Stopper"
echo "=================================="
echo ""

# Stop backend
if [ -f /tmp/dependency_lab_backend.pid ]; then
    BACKEND_PID=$(cat /tmp/dependency_lab_backend.pid)
    if ps -p $BACKEND_PID > /dev/null 2>&1; then
        echo "[BACKEND] Stopping API (PID: $BACKEND_PID)..."
        kill $BACKEND_PID
        rm /tmp/dependency_lab_backend.pid
        echo "[BACKEND] ✓ Stopped"
    else
        echo "[BACKEND] Process not found, cleaning up PID file"
        rm /tmp/dependency_lab_backend.pid
    fi
else
    # Fallback: kill by port
    BACKEND_PROC=$(lsof -ti:6001)
    if [ ! -z "$BACKEND_PROC" ]; then
        echo "[BACKEND] Stopping API (PID: $BACKEND_PROC)..."
        kill $BACKEND_PROC
        echo "[BACKEND] ✓ Stopped"
    else
        echo "[BACKEND] Not running"
    fi
fi

# Stop frontend
if [ -f /tmp/dependency_lab_frontend.pid ]; then
    FRONTEND_PID=$(cat /tmp/dependency_lab_frontend.pid)
    if ps -p $FRONTEND_PID > /dev/null 2>&1; then
        echo "[FRONTEND] Stopping HTTP server (PID: $FRONTEND_PID)..."
        kill $FRONTEND_PID
        rm /tmp/dependency_lab_frontend.pid
        echo "[FRONTEND] ✓ Stopped"
    else
        echo "[FRONTEND] Process not found, cleaning up PID file"
        rm /tmp/dependency_lab_frontend.pid
    fi
else
    # Fallback: kill by port
    FRONTEND_PROC=$(lsof -ti:8082)
    if [ ! -z "$FRONTEND_PROC" ]; then
        echo "[FRONTEND] Stopping HTTP server (PID: $FRONTEND_PROC)..."
        kill $FRONTEND_PROC
        echo "[FRONTEND] ✓ Stopped"
    else
        echo "[FRONTEND] Not running"
    fi
fi

echo ""
echo "All servers stopped."
echo "=================================="
