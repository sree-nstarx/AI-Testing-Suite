# Claude Chat Usage Guide

## ✅ Backend Fixed and Restarted

The backend has been restarted with all fixes applied. The chat should now work correctly without page refreshes.

## 🔑 API Key Setup

1. **First Time Setup:**
   - When you open http://localhost:3002, you'll see an API key input banner
   - Get your Anthropic API key from: https://console.anthropic.com/
   - Enter the key (starts with `sk-ant-api03-...`)
   - Click "Save Key"
   - The key is saved in browser localStorage

2. **If You Already Have a Key:**
   - The chat will load your saved API key automatically
   - No need to enter it again

## 💬 Using the Chat

### Quick Action Buttons:
- **🔍 Analyze Failure** - Ask Claude to analyze test failures
- **🛠️ Fix Build** - Ask Claude to fix build errors
- **📊 View Results** - Ask Claude to show test results

### What Claude Can Do:

1. **Read Files:**
   - Claude can read any file in the project
   - Example: "Read the api_server.py file"

2. **Write/Fix Files:**
   - Claude can edit or create files
   - Example: "Fix the TypeError in api_server.py line 208"

3. **Execute Commands:**
   - Claude can run bash commands, npm, python, etc.
   - Example: "Run npm run build in the react-frontend folder"

4. **List Files:**
   - Claude can explore directories
   - Example: "List all files in the output/test_cases folder"

### Example Prompts:

```
"The build failed with a TypeError. Can you fix it?"

"Read the latest error log and tell me what went wrong"

"Generate a smoke test for login functionality"

"Run the backend and show me if there are any errors"

"List all test files in the smoke_tests folder"
```

## 🔧 Tool Use Display

When Claude uses tools, you'll see:
```
✅ Actions taken:
🔧 read_file: {"file_path": "api_server.py"}
🔧 write_file: {"file_path": "api_server.py", "content": "..."}
🔧 execute_command: {"command": "npm run build"}
```

## ⚠️ Important Notes

1. **Claude AI vs Template-Based:**
   - In the test generation form, select **"Claude"** as AI Provider
   - DO NOT select "template-based" (will cause 503 errors)
   - Template generation requires missing `generators` module

2. **Chat is Autonomous:**
   - Claude can iterate up to 10 times to solve problems
   - It will read → analyze → fix → test → verify automatically
   - You'll see all tool executions in the chat

3. **No Page Refresh:**
   - The chat should NOT refresh the page
   - If it does, check browser console for errors
   - Backend logs are in `/tmp/backend_8002.log`

## 🚀 Current Status

- **Backend:** Running on port 8002 (PID: 559017) ✅
- **Frontend:** Running on port 3002 ✅
- **Claude Chat Service:** ✅ Enabled with tool use
- **Max Tokens:** 8192 (for complex operations)
- **Agentic Loop:** Up to 10 iterations
- **API Key:** ✅ Configured in .env file
- **Enhanced UI:** ✅ Markdown rendering, syntax highlighting, tool results display
- **Status:** 🟢 READY - Enhanced chat with Claude-like experience!

## 🐛 Troubleshooting

### If Chat Refreshes Page:
1. Open browser DevTools (F12)
2. Check Console tab for errors
3. Check Network tab to see failed requests
4. Backend logs: `tail -f /tmp/backend_8002.log`

### If Chat Returns Error:
- Check if API key is valid
- Check if backend is running: `lsof -i :8002`
- Restart backend if needed

### If Backend Stops:
```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"
source venv/bin/activate
python api_server.py > /tmp/backend_8002.log 2>&1 &
```

## 📝 Features

- ✅ Read/Write files autonomously
- ✅ Execute commands (bash, npm, dotnet, etc.)
- ✅ Analyze test failures
- ✅ Fix code errors
- ✅ Generate test cases
- ✅ Run builds and tests
- ✅ Multi-step problem solving
- ✅ Conversation history
- ✅ Tool execution tracking
