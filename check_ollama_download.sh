#!/bin/bash
# Check Ollama Model Download Status

echo "🔍 Checking Ollama Model Download Status..."
echo ""

# Check if Ollama is running
if curl -s http://localhost:11434/api/tags > /dev/null 2>&1; then
    echo "✅ Ollama is running"
else
    echo "❌ Ollama is NOT running"
    echo "   Start with: ollama serve"
    exit 1
fi

echo ""

# List downloaded models
echo "📦 Downloaded Models:"
ollama list

echo ""

# Check if any models exist
MODEL_COUNT=$(ollama list | tail -n +2 | wc -l)

if [ $MODEL_COUNT -eq 0 ]; then
    echo "⏳ No models downloaded yet"
    echo ""
    echo "Download in progress? Check with:"
    echo "   tail -f /tmp/claude/-home-skammakattu-Downloads-SmokeTest-Case-Scripts/tasks/b4a8167.output"
    echo ""
    echo "Or download manually:"
    echo "   ollama pull qwen2.5-coder:7b"
else
    echo "✅ $MODEL_COUNT model(s) available"
    echo ""
    echo "Test the model:"
    MODEL_NAME=$(ollama list | tail -n +2 | head -1 | awk '{print $1}')
    echo "   ollama run $MODEL_NAME \"Write a hello world function\""
fi

echo ""

# Check backend API
echo "🔧 Backend API Status:"
if curl -s http://localhost:8005/api/ollama/models > /dev/null 2>&1; then
    echo "✅ Backend is responding"
    curl -s http://localhost:8005/api/ollama/models | python3 -m json.tool
else
    echo "❌ Backend is not responding on port 8005"
    echo "   Start with: cd backend && python api_server.py --port=8005"
fi

echo ""
echo "🎨 Frontend: http://localhost:3005"
echo "📊 Backend:  http://localhost:8005/api/health"
