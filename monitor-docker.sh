#!/bin/bash
# Docker Download Monitor - Shows progress in real-time

echo "🐳 Docker Download Monitor"
echo "=========================="
echo ""
echo "Monitoring Docker Compose pull progress..."
echo "Press Ctrl+C to stop monitoring"
echo ""

cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"

while true; do
    clear
    echo "╔══════════════════════════════════════════════════════════════════╗"
    echo "║           DOCKER DOWNLOAD PROGRESS MONITOR                       ║"
    echo "╚══════════════════════════════════════════════════════════════════╝"
    echo ""
    date
    echo ""

    echo "📦 Downloaded Images:"
    echo "────────────────────────────────────────────────────────────"
    docker images | grep -E "REPOSITORY|ollama|dotnet|python|node" | head -10
    echo ""

    echo "🔄 Running Containers:"
    echo "────────────────────────────────────────────────────────────"
    docker compose ps 2>/dev/null || echo "No containers running yet"
    echo ""

    echo "💾 Docker Disk Usage:"
    echo "────────────────────────────────────────────────────────────"
    docker system df | grep -E "TYPE|Images|Containers"
    echo ""

    echo "Press Ctrl+C to exit monitor"
    sleep 5
done
