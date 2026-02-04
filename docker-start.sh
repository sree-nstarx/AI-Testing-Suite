#!/bin/bash
# Docker Quick Start Script for AI Test Automation Suite

set -e

echo "🐳 AI Test Automation Suite - Docker Startup"
echo "=============================================="
echo ""

# Check if Docker is installed
if ! command -v docker &> /dev/null; then
    echo "❌ Docker is not installed!"
    echo "   Install from: https://docs.docker.com/get-docker/"
    exit 1
fi

# Check if Docker Compose is available
if ! docker compose version &> /dev/null; then
    echo "❌ Docker Compose is not available!"
    echo "   Install Docker Compose plugin"
    exit 1
fi

echo "✅ Docker is installed: $(docker --version)"
echo "✅ Docker Compose is installed: $(docker compose version)"
echo ""

# Check if .env file exists
if [ ! -f .env ]; then
    echo "⚠️  .env file not found!"
    echo ""
    echo "Creating .env file template..."
    cat > .env << 'EOF'
# Required: Add your Anthropic API key
ANTHROPIC_API_KEY=sk-ant-api03-YOUR-KEY-HERE

# Optional: Additional AI providers
GOOGLE_API_KEY=
OPENAI_API_KEY=

# CORS (default is fine)
ALLOWED_ORIGINS=http://localhost:3005,http://localhost:3000
EOF
    echo "✅ Created .env file"
    echo ""
    echo "⚠️  IMPORTANT: Edit .env and add your ANTHROPIC_API_KEY!"
    echo "   Run: nano .env"
    echo ""
    read -p "Press Enter after you've added your API key..."
fi

# Check if API key is configured
if grep -q "YOUR-KEY-HERE" .env 2>/dev/null; then
    echo "⚠️  Warning: .env file still contains placeholder API key"
    echo "   Please update ANTHROPIC_API_KEY in .env file"
    echo ""
    read -p "Continue anyway? (y/N) " -n 1 -r
    echo ""
    if [[ ! $REPLY =~ ^[Yy]$ ]]; then
        echo "Exiting. Please configure .env first."
        exit 1
    fi
fi

echo "🔨 Building Docker images..."
echo "   (This may take 2-5 minutes on first run)"
echo ""

# Build and start services
docker compose up -d --build

echo ""
echo "⏳ Waiting for services to start..."
sleep 5

# Check service status
echo ""
echo "📊 Service Status:"
docker compose ps

echo ""
echo "🔍 Health Checks:"

# Check backend health
if curl -s http://localhost:8005/api/health > /dev/null 2>&1; then
    echo "✅ Backend is healthy: http://localhost:8005"
    curl -s http://localhost:8005/api/health | python3 -m json.tool 2>/dev/null || echo "   (API responding)"
else
    echo "⚠️  Backend is starting... (may take a few more seconds)"
fi

echo ""

# Check frontend
if curl -s http://localhost:3005 > /dev/null 2>&1; then
    echo "✅ Frontend is healthy: http://localhost:3005"
else
    echo "⚠️  Frontend is starting... (may take a few more seconds)"
fi

echo ""

# Check Ollama
if curl -s http://localhost:11434/api/tags > /dev/null 2>&1; then
    echo "✅ Ollama is running: http://localhost:11434"
    MODEL_COUNT=$(curl -s http://localhost:11434/api/tags | python3 -c "import sys, json; data=json.load(sys.stdin); print(len(data.get('models', [])))" 2>/dev/null || echo "0")
    echo "   Models available: $MODEL_COUNT"
    if [ "$MODEL_COUNT" -eq "0" ]; then
        echo "   💡 Tip: Download a model with:"
        echo "      docker compose exec ollama ollama pull qwen2.5-coder:7b"
    fi
else
    echo "⚠️  Ollama is starting..."
fi

echo ""
echo "=============================================="
echo "🎉 Services Started Successfully!"
echo "=============================================="
echo ""
echo "📍 Access Points:"
echo "   Frontend:  http://localhost:3005"
echo "   Backend:   http://localhost:8005"
echo "   API Docs:  http://localhost:8005/docs"
echo "   Ollama:    http://localhost:11434"
echo ""
echo "📝 Useful Commands:"
echo "   View logs:        docker compose logs -f"
echo "   Stop services:    docker compose stop"
echo "   Restart:          docker compose restart"
echo "   Rebuild:          docker compose up -d --build"
echo "   Shell access:     docker compose exec backend bash"
echo ""
echo "📚 Documentation:"
echo "   Quick Start:  DOCKER_QUICK_START.md"
echo "   Full Guide:   DOCKER_SETUP.md"
echo ""
echo "🔧 Troubleshooting:"
echo "   If services don't respond, wait 30 seconds and check:"
echo "   docker compose logs -f"
echo ""
