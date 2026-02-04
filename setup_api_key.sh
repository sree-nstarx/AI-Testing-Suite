#!/bin/bash

echo "========================================="
echo "  Claude AI API Key Setup"
echo "========================================="
echo ""
echo "This script will help you configure your Anthropic API key."
echo ""
echo "Get your API key from: https://console.anthropic.com/"
echo ""
read -sp "Enter your Anthropic API key (starts with sk-ant-api03-): " API_KEY
echo ""

if [ -z "$API_KEY" ]; then
    echo "❌ No API key entered. Exiting."
    exit 1
fi

# Create or update .env file
cat > .env << EOF
# Anthropic API Key for Claude AI
# Get your key from: https://console.anthropic.com/
ANTHROPIC_API_KEY=$API_KEY
EOF

echo ""
echo "✅ API key saved to .env file"
echo ""
echo "Now restarting the backend server..."
echo ""

# Kill existing backend
BACKEND_PID=$(lsof -ti :8002)
if [ ! -z "$BACKEND_PID" ]; then
    kill $BACKEND_PID
    sleep 2
    echo "✅ Stopped old backend (PID: $BACKEND_PID)"
fi

# Start new backend
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"
source venv/bin/activate
python api_server.py > /tmp/backend_8002.log 2>&1 &
NEW_PID=$!
sleep 3

echo "✅ Backend started (PID: $NEW_PID)"
echo ""
echo "========================================="
echo "  Setup Complete!"
echo "========================================="
echo ""
echo "You can now:"
echo "  1. Use the chat at http://localhost:3002"
echo "  2. Generate tests using Claude AI provider"
echo ""
echo "Backend logs: tail -f /tmp/backend_8002.log"
echo ""
