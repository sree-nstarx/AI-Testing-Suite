#!/bin/bash
# Docker Stop Script for AI Test Automation Suite

echo "🛑 Stopping AI Test Automation Suite..."
echo ""

# Check if Docker Compose is available
if ! docker compose version &> /dev/null; then
    echo "❌ Docker Compose is not available!"
    exit 1
fi

# Check if any containers are running
if [ -z "$(docker compose ps -q)" ]; then
    echo "ℹ️  No containers are running"
    exit 0
fi

echo "📊 Current Status:"
docker compose ps
echo ""

# Ask user what they want to do
echo "Choose stop option:"
echo "  1) Stop containers (keeps data, quick restart)"
echo "  2) Stop and remove containers (keeps volumes/data)"
echo "  3) Stop and remove everything including data (DESTRUCTIVE)"
echo "  4) Cancel"
echo ""
read -p "Enter choice (1-4): " choice

case $choice in
    1)
        echo ""
        echo "🛑 Stopping containers..."
        docker compose stop
        echo "✅ Containers stopped"
        echo "   Restart with: docker compose start"
        ;;
    2)
        echo ""
        echo "🛑 Stopping and removing containers..."
        docker compose down
        echo "✅ Containers removed (volumes preserved)"
        echo "   Restart with: docker compose up -d"
        ;;
    3)
        echo ""
        echo "⚠️  WARNING: This will delete ALL data including:"
        echo "   - Ollama models"
        echo "   - Backend logs"
        echo "   - Generated tests"
        echo ""
        read -p "Are you sure? Type 'yes' to confirm: " confirm
        if [ "$confirm" = "yes" ]; then
            echo ""
            echo "🛑 Stopping and removing everything..."
            docker compose down -v
            echo "✅ Everything removed"
            echo "   Fresh start with: docker compose up -d --build"
        else
            echo "Cancelled"
        fi
        ;;
    4)
        echo "Cancelled"
        exit 0
        ;;
    *)
        echo "❌ Invalid choice"
        exit 1
        ;;
esac

echo ""
echo "📊 Current Status:"
if [ -z "$(docker compose ps -q)" ]; then
    echo "✅ All containers stopped"
else
    docker compose ps
fi
