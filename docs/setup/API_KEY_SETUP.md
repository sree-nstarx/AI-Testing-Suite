# 🔑 API Key Setup Guide

## Option 1: Automated Setup (Recommended)

Run the setup script which will securely save your API key:

```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"
./setup_api_key.sh
```

The script will:
1. Ask for your Anthropic API key
2. Save it to `.env` file (which is gitignored)
3. Restart the backend automatically

---

## Option 2: Manual Setup

### Step 1: Edit the .env file

```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"
nano .env
```

Replace `your-api-key-here` with your actual API key:

```
ANTHROPIC_API_KEY=sk-ant-api03-xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
```

Save and exit (Ctrl+X, then Y, then Enter)

### Step 2: Restart the backend

```bash
# Kill old backend
kill $(lsof -ti :8002)

# Start new backend
source venv/bin/activate
python api_server.py > /tmp/backend_8002.log 2>&1 &
```

---

## Where to Get Your API Key

1. Go to: https://console.anthropic.com/
2. Sign in to your account
3. Navigate to "API Keys" section
4. Create a new key or copy an existing one
5. The key starts with: `sk-ant-api03-`

---

## How the Chat Works (Like Claude Extension)

The chat frontend at http://localhost:3002 uses **TWO API keys**:

### 1. **Frontend Chat** (localStorage)
- You enter this in the chat UI (the 🔑 banner)
- Stored in browser's localStorage
- Used for interactive chat with Claude

### 2. **Backend Test Generation** (.env file)
- Stored in `.env` file (this setup)
- Used when generating tests via the form
- Used by the backend API

---

## Verification

After setup, verify everything works:

```bash
# Check backend is running
lsof -i :8002

# Check backend logs
tail -f /tmp/backend_8002.log

# Test API key is loaded
curl http://localhost:8002/docs
```

---

## Making Chat Work Like Claude Extension

The chat currently has basic tool use. To make it work EXACTLY like this Claude extension, we need to:

### ✅ Already Implemented:
- File reading/writing capabilities
- Command execution
- Directory listing
- Agentic loop (up to 10 iterations)
- Tool execution tracking
- Conversation history

### 🔧 To Enhance:
1. **Better error handling** - Show clear error messages
2. **Streaming responses** - Real-time response display
3. **Better tool result display** - Format output nicely
4. **File tree view** - Show project structure
5. **Inline file editing** - Edit files directly in chat
6. **Command output** - Better formatting for terminal output

---

## Current Chat Capabilities

The chat can already:
- Read any file in the project
- Write/modify files
- Execute bash commands (npm, python, dotnet, etc.)
- List directory contents
- Analyze test failures
- Fix code errors
- Run builds and tests
- Multi-step problem solving

---

## Troubleshooting

### Chat returns rate limit error:
- Wait 60 seconds before trying again
- Your limit: 30,000 tokens/minute
- Contact Anthropic for higher limits

### Chat returns 503 error:
- Make sure backend is running: `lsof -i :8002`
- Check logs: `tail -f /tmp/backend_8002.log`
- Restart backend if needed

### API key not working:
- Verify the key in `.env` file
- Make sure there are no extra spaces
- Restart the backend after changing `.env`

---

## Security Notes

⚠️ **IMPORTANT:**
- Never commit `.env` file to git
- Never share your API key publicly
- The `.env` file is already in `.gitignore`
- Frontend API key is stored in browser only

---

## Next Steps

After setup, you can:

1. **Use the chat**: http://localhost:3002
2. **Generate tests**: Select "Claude" as AI Provider in the form
3. **Let Claude fix errors**: Ask in chat "Fix the build errors"
4. **Run commands**: "Run npm run build in the react-frontend folder"

Enjoy your AI-powered testing suite! 🚀
