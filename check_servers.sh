#!/bin/bash
# Script para verificar el estado de Frontend y Backend

BACKEND_PORT=6001
FRONTEND_PORT=8082

echo "=================================="
echo "DEPENDENCY LAB - Server Status"
echo "=================================="
echo ""

# Function to check if port is in use
port_in_use() {
    lsof -i :"$1" -sTCP:LISTEN >/dev/null 2>&1
}

# Function to test HTTP endpoint
test_endpoint() {
    local url=$1
    local name=$2
    local response=$(curl -s -o /dev/null -w "%{http_code}" "$url" 2>/dev/null)

    if [ "$response" = "200" ]; then
        echo "  ✓ $name: OK (HTTP $response)"
        return 0
    elif [ "$response" = "000" ]; then
        echo "  ✗ $name: Connection refused"
        return 1
    else
        echo "  ⚠ $name: HTTP $response"
        return 1
    fi
}

# Check backend
echo "[BACKEND API - Port $BACKEND_PORT]"
if port_in_use $BACKEND_PORT; then
    PID=$(lsof -ti:$BACKEND_PORT)
    echo "  Status: RUNNING (PID: $PID)"
    echo ""
    echo "  Testing endpoints:"
    test_endpoint "http://localhost:$BACKEND_PORT/api/SDI/components?year=2023" "SDI components"
    test_endpoint "http://localhost:$BACKEND_PORT/api/SMC/components?year=2023" "SMC components"
    test_endpoint "http://localhost:$BACKEND_PORT/api/SRO/data?year=2023&countries=VNM" "SRO data"
    test_endpoint "http://localhost:$BACKEND_PORT/api/SRO/indices?year=2023" "SRO indices"
    test_endpoint "http://localhost:$BACKEND_PORT/api/Descriptive/variables" "Descriptive vars"
    test_endpoint "http://localhost:$BACKEND_PORT/api/Network/countries" "Network countries"
else
    echo "  Status: NOT RUNNING"
    echo "  Run ./start_servers.sh to start"
fi

echo ""
echo "[FRONTEND HTTP - Port $FRONTEND_PORT]"
if port_in_use $FRONTEND_PORT; then
    PID=$(lsof -ti:$FRONTEND_PORT)
    echo "  Status: RUNNING (PID: $PID)"
    echo ""
    echo "  Testing endpoints:"
    test_endpoint "http://localhost:$FRONTEND_PORT/dashboard-with-sro.html" "Dashboard HTML"
else
    echo "  Status: NOT RUNNING"
    echo "  Run ./start_servers.sh to start"
fi

echo ""
echo "=================================="
echo "Quick Links:"
echo "  Backend API: http://localhost:$BACKEND_PORT"
echo "  Frontend:    http://localhost:$FRONTEND_PORT/dashboard-with-sro.html"
echo "  API Docs:    http://localhost:$BACKEND_PORT/swagger"
echo "=================================="
