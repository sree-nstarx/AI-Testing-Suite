# Getting Started - AI Test Automation Suite

## Quick Start Guide

This guide will walk you through starting the frontend and backend servers for the AI Test Automation Suite.

---

## Table of Contents
1. [Prerequisites](#prerequisites)
2. [Project Structure](#project-structure)
3. [Backend Setup](#backend-setup)
4. [Frontend Setup](#frontend-setup)
5. [Starting the Application](#starting-the-application)
6. [Verification](#verification)
7. [Troubleshooting](#troubleshooting)
8. [Stopping the Application](#stopping-the-application)

---

## Prerequisites

Before starting, ensure you have the following installed:

### Required Software

```bash
# 1. Python 3.10 or higher
python3 --version
# Should output: Python 3.10.x or higher

# 2. Node.js 18.x or higher
node --version
# Should output: v18.x.x or higher

# 3. npm (comes with Node.js)
npm --version
# Should output: 8.x.x or higher

# 4. .NET 8.0 SDK (for test execution)
dotnet --version
# Should output: 8.0.x
```

### Required API Keys

You need at least one AI provider API key:

- **Claude API Key** (Recommended): Get from https://console.anthropic.com
- **Gemini API Key** (Alternative): Get from https://aistudio.google.com/app/apikey
- **Ollama** (Local, Optional): Install from https://ollama.ai

---

## Project Structure

```
/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat/
├── backend/                          # Backend Python API
│   ├── api_server.py                # Main FastAPI server
│   ├── claude_chat_service.py       # Claude AI integration
│   ├── ai_element_detector.py       # Screenshot analysis
│   ├── test_result_organizer.py     # File management
│   ├── requirements.txt             # Python dependencies
│   └── .env                         # Environment variables (API keys)
│
├── frontend/
│   └── react-frontend/              # Frontend React app
│       ├── src/
│       │   └── components/
│       │       └── tabs/
│       │           ├── InputTab.jsx         # Test input UI
│       │           ├── GeneratedTestsTab.jsx # Test list UI
│       │           └── ExecutionResultsTab.jsx # Results UI
│       ├── package.json             # Node dependencies
│       └── vite.config.js          # Vite configuration (port 3005)
│
├── tests/
│   ├── smoke_tests/                 # Smoke test files
│   │   ├── generated/              # Generated test files (.cs)
│   │   ├── results/                # Test execution results
│   │   └── GeneratedTests.csproj   # .NET project
│   └── regression_tests/            # Regression test files
│
└── venv/                            # Python virtual environment
```

---

## Backend Setup

### Step 1: Navigate to Project Directory

```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"
```

**Explanation:** This changes your current directory to the project root.

---

### Step 2: Create Python Virtual Environment (If Not Exists)

```bash
# Check if venv exists
if [ ! -d "venv" ]; then
    echo "Creating virtual environment..."
    python3 -m venv venv
else
    echo "Virtual environment already exists"
fi
```

**Explanation:**
- Creates an isolated Python environment to avoid conflicts with system packages
- Only needs to be done once
- `venv` folder will be created in the project root

---

### Step 3: Activate Virtual Environment

```bash
# On Linux/Mac
source venv/bin/activate

# On Windows (Git Bash)
source venv/Scripts/activate

# On Windows (Command Prompt)
venv\Scripts\activate.bat

# On Windows (PowerShell)
venv\Scripts\Activate.ps1
```

**Explanation:**
- Activates the virtual environment
- Your prompt will change to show `(venv)` prefix
- All Python commands will now use packages from venv

**Verify activation:**
```bash
which python3
# Should output: /home/skammakattu/.../venv/bin/python3
```

---

### Step 4: Install Python Dependencies

```bash
cd backend

# Install required packages
pip install --upgrade pip
pip install -r requirements.txt
```

**Explanation:**
- Upgrades pip to latest version
- Installs all required Python packages from requirements.txt:
  - FastAPI (web framework)
  - uvicorn (ASGI server)
  - anthropic (Claude SDK)
  - google-generativeai (Gemini SDK)
  - python-dotenv (environment variables)
  - pydantic (data validation)

**Expected output:**
```
Successfully installed fastapi-0.104.1 uvicorn-0.24.0 anthropic-0.50.0 ...
```

---

### Step 5: Configure Environment Variables

```bash
# Create .env file if it doesn't exist
if [ ! -f ".env" ]; then
    cat > .env << 'EOF'
# Required: Claude API Key (Primary AI Provider)
ANTHROPIC_API_KEY=your-claude-api-key-here

# Optional: Alternative AI Providers
GOOGLE_API_KEY=your-gemini-api-key-here
OPENAI_API_KEY=your-openai-api-key-here

# Optional: Configuration
ALLOWED_ORIGINS=http://localhost:3005,http://localhost:3000
EOF
    echo ".env file created. Please edit it with your API keys."
else
    echo ".env file already exists"
fi
```

**Explanation:**
- Creates `.env` file to store sensitive API keys
- Never commit this file to Git (it's in .gitignore)
- You need to replace `your-claude-api-key-here` with your actual key

**Edit .env file:**
```bash
# Open with your favorite editor
nano .env
# OR
vi .env
# OR
code .env  # VS Code
```

**Example .env file:**
```
ANTHROPIC_API_KEY=sk-ant-api03-AbCdEf123456789...
GOOGLE_API_KEY=AIzaSyAbc123...
```

**Get API Keys:**
- **Claude:** https://console.anthropic.com → Create API Key
- **Gemini:** https://aistudio.google.com/app/apikey → Get API Key

---

### Step 6: Verify Backend Files

```bash
# Check if main server file exists
ls -lh api_server.py
# Should show: -rw-rw-r-- ... api_server.py

# Check if required modules exist
ls -lh *.py
# Should list: api_server.py, claude_chat_service.py, ai_element_detector.py, etc.
```

---

## Frontend Setup

### Step 1: Navigate to Frontend Directory

```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat/frontend/react-frontend"
```

**Explanation:** Changes to the React frontend directory.

---

### Step 2: Install Node Dependencies

```bash
# Install all packages from package.json
npm install
```

**Explanation:**
- Installs all required npm packages:
  - react, react-dom (UI framework)
  - vite (build tool)
  - axios (HTTP client)
  - react-dropzone (file upload)
  - react-toastify (notifications)
  - framer-motion (animations)

**Expected output:**
```
added 234 packages, and audited 235 packages in 15s
```

**If you get errors:**
```bash
# Clear npm cache and try again
npm cache clean --force
rm -rf node_modules package-lock.json
npm install
```

---

### Step 3: Verify Frontend Configuration

```bash
# Check vite.config.js
cat vite.config.js
```

**Should show:**
```javascript
export default defineConfig({
  plugins: [react()],
  server: {
    port: 3005,  // Frontend port
    proxy: {
      '/api': {
        target: 'http://localhost:8005',  // Backend API
        changeOrigin: true,
      }
    }
  }
})
```

**Explanation:**
- Frontend runs on port **3005**
- API requests to `/api/*` are proxied to backend on port **8005**

---

## Starting the Application

### Method 1: Start Backend and Frontend Separately (Recommended for Development)

#### Terminal 1: Start Backend

```bash
# Navigate to backend directory
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat/backend"

# Activate virtual environment (if not already activated)
source ../venv/bin/activate

# Start backend server
python api_server.py --port=8005
```

**Explanation:**
- Starts FastAPI server on port 8005
- `--port=8005` flag specifies the port (default is 8005)
- Server will run in foreground (you'll see logs)

**Expected output:**
```
✅ AI Element Detector loaded
✅ TextToCodeGenerator loaded
INFO:     Started server process [12345]
INFO:     Waiting for application startup.
INFO:     Application startup complete.
INFO:     Uvicorn running on http://0.0.0.0:8005 (Press CTRL+C to quit)
```

**Keep this terminal open!**

---

#### Terminal 2: Start Frontend

Open a **new terminal window/tab** and run:

```bash
# Navigate to frontend directory
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat/frontend/react-frontend"

# Start frontend development server
npm run dev
```

**Explanation:**
- Starts Vite development server on port 3005
- Hot module replacement enabled (auto-refresh on code changes)
- Server will run in foreground

**Expected output:**
```
  VITE v6.0.7  ready in 432 ms

  ➜  Local:   http://localhost:3005/
  ➜  Network: use --host to expose
  ➜  press h + enter to show help
```

**Keep this terminal open too!**

---

### Method 2: Start in Background (For Long-Running Sessions)

#### Start Backend in Background

```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat/backend"
source ../venv/bin/activate

# Start backend in background, redirect logs to file
nohup python api_server.py --port=8005 > ../backend_8005.log 2>&1 &

# Save the process ID
echo $! > ../backend.pid

# View logs in real-time
tail -f ../backend_8005.log
```

**Explanation:**
- `nohup` - Keeps process running after terminal closes
- `> ../backend_8005.log` - Redirects output to log file
- `2>&1` - Redirects errors to same log file
- `&` - Runs in background
- `echo $!` - Saves process ID for later stopping

**To stop watching logs:** Press `Ctrl+C` (process keeps running)

---

#### Start Frontend in Background

```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat/frontend/react-frontend"

# Start frontend in background
nohup npm run dev > ../../frontend_3005.log 2>&1 &

# Save the process ID
echo $! > ../../frontend.pid

# View logs in real-time
tail -f ../../frontend_3005.log
```

---

### Method 3: Using Screen/Tmux (Advanced)

#### Using Screen

```bash
# Install screen if not available
sudo apt-get install screen  # Ubuntu/Debian
# OR
brew install screen  # macOS

# Start backend in screen session
screen -S backend
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat/backend"
source ../venv/bin/activate
python api_server.py --port=8005

# Detach: Press Ctrl+A, then D

# Start frontend in another screen session
screen -S frontend
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat/frontend/react-frontend"
npm run dev

# Detach: Press Ctrl+A, then D

# List sessions
screen -ls

# Reattach to backend
screen -r backend

# Reattach to frontend
screen -r frontend
```

---

## Verification

### Step 1: Check Backend is Running

```bash
# Health check
curl http://localhost:8005/api/health

# Expected output:
{
  "status": "healthy",
  "timestamp": "2026-01-20T10:30:00",
  "services": {
    "generator": "available",
    "executor": "available",
    "ollama": "unavailable",
    "pii_detector": "unavailable"
  }
}
```

**If it fails:**
- Backend is not running
- Wrong port
- Firewall blocking

---

### Step 2: Check Frontend is Running

```bash
# Check if frontend responds
curl -I http://localhost:3005

# Expected output:
HTTP/1.1 200 OK
Content-Type: text/html
...
```

**Or open in browser:**
```bash
# Linux
xdg-open http://localhost:3005

# macOS
open http://localhost:3005

# Windows
start http://localhost:3005
```

---

### Step 3: Check Processes

```bash
# Check if processes are running
ps aux | grep -E "api_server|vite"

# Expected output:
user  12345  ... python api_server.py --port=8005
user  12346  ... node ... vite
```

---

### Step 4: Check Ports

```bash
# Check if ports are listening
netstat -tuln | grep -E "3005|8005"

# Expected output:
tcp  0  0  0.0.0.0:8005  0.0.0.0:*  LISTEN
tcp  0  0  0.0.0.0:3005  0.0.0.0:*  LISTEN

# Alternative command
lsof -i :3005
lsof -i :8005
```

---

### Step 5: Test Full Stack

1. **Open browser:** http://localhost:3005
2. **You should see:** AI Test Automation Suite UI with 3 tabs
3. **Click "Input Test Cases" tab**
4. **Try uploading a screenshot** or entering text input
5. **Generate a test**
6. **Check "Generated Tests" tab** for the new test

---

## Troubleshooting

### Backend Issues

#### Issue: "Address already in use"
```bash
# Port 8005 is already taken
# Find what's using it
lsof -i :8005

# Kill the process
kill -9 <PID>

# Or use different port
python api_server.py --port=8006
```

---

#### Issue: "ANTHROPIC_API_KEY not found"
```bash
# Check if .env exists
ls -la backend/.env

# Check if it has the key
cat backend/.env | grep ANTHROPIC

# If missing, add it:
echo 'ANTHROPIC_API_KEY=sk-ant-api03-your-key-here' >> backend/.env
```

---

#### Issue: "ModuleNotFoundError"
```bash
# Virtual environment not activated
source venv/bin/activate

# Or reinstall dependencies
cd backend
pip install -r requirements.txt
```

---

#### Issue: Backend logs show errors
```bash
# View full logs
tail -100 backend_8005.log

# Or in real-time
tail -f backend_8005.log

# Check Python errors
cd backend
python api_server.py --port=8005
# Will show error in terminal
```

---

### Frontend Issues

#### Issue: "Port 3005 already in use"
```bash
# Find what's using port 3005
lsof -i :3005

# Kill the process
kill -9 <PID>

# Or change port in vite.config.js
# Edit: server.port = 3006
```

---

#### Issue: "npm install fails"
```bash
# Clear cache and reinstall
cd frontend/react-frontend
rm -rf node_modules package-lock.json
npm cache clean --force
npm install
```

---

#### Issue: "Cannot connect to backend"
```bash
# 1. Check backend is running
curl http://localhost:8005/api/health

# 2. Check proxy configuration in vite.config.js
cat vite.config.js | grep -A5 "proxy"

# Should show:
# proxy: {
#   '/api': {
#     target: 'http://localhost:8005',
#     ...

# 3. Check CORS in backend
# Backend should allow localhost:3005
```

---

#### Issue: Frontend shows blank page
```bash
# Check browser console for errors
# Open browser DevTools: F12 or Ctrl+Shift+I

# Check frontend logs
tail -f frontend_3005.log

# Restart frontend
pkill -f vite
cd frontend/react-frontend
npm run dev
```

---

### General Issues

#### Issue: "Cannot find Python/Node"
```bash
# Install Python 3.10+
sudo apt-get install python3.10 python3-pip  # Ubuntu
brew install python@3.10  # macOS

# Install Node.js 18+
# Download from: https://nodejs.org/
# Or use nvm:
curl -o- https://raw.githubusercontent.com/nvm-sh/nvm/v0.39.0/install.sh | bash
nvm install 18
nvm use 18
```

---

#### Issue: "Permission denied"
```bash
# Give execute permissions
chmod +x backend/api_server.py

# Or run with python explicitly
python3 backend/api_server.py --port=8005
```

---

## Stopping the Application

### Method 1: If Running in Foreground

**In the terminal windows where servers are running:**
- Press `Ctrl+C` to stop each server

---

### Method 2: If Running in Background

```bash
# Using saved PIDs
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"

# Stop backend
if [ -f backend.pid ]; then
    kill $(cat backend.pid)
    rm backend.pid
    echo "Backend stopped"
fi

# Stop frontend
if [ -f frontend.pid ]; then
    kill $(cat frontend.pid)
    rm frontend.pid
    echo "Frontend stopped"
fi
```

---

### Method 3: Kill by Process Name

```bash
# Stop backend
pkill -f "api_server.py"

# Stop frontend
pkill -f "vite"

# Verify they're stopped
ps aux | grep -E "api_server|vite"
# Should show no results
```

---

### Method 4: Kill by Port

```bash
# Stop process on port 8005 (backend)
lsof -ti:8005 | xargs kill -9

# Stop process on port 3005 (frontend)
lsof -ti:3005 | xargs kill -9
```

---

## Quick Reference Commands

### Start Everything

```bash
#!/bin/bash
# Save as: start.sh

cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"

# Start backend
cd backend
source ../venv/bin/activate
nohup python api_server.py --port=8005 > ../backend_8005.log 2>&1 &
echo $! > ../backend.pid
echo "✅ Backend started on port 8005"

# Start frontend
cd ../frontend/react-frontend
nohup npm run dev > ../../frontend_3005.log 2>&1 &
echo $! > ../../frontend.pid
echo "✅ Frontend started on port 3005"

echo ""
echo "🚀 Application is starting..."
echo "📊 Backend:  http://localhost:8005/api/health"
echo "🎨 Frontend: http://localhost:3005"
echo ""
echo "View logs:"
echo "  Backend:  tail -f backend_8005.log"
echo "  Frontend: tail -f frontend_3005.log"
```

**Make executable and run:**
```bash
chmod +x start.sh
./start.sh
```

---

### Stop Everything

```bash
#!/bin/bash
# Save as: stop.sh

cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"

# Stop backend
if [ -f backend.pid ]; then
    kill $(cat backend.pid) 2>/dev/null
    rm backend.pid
    echo "✅ Backend stopped"
else
    pkill -f "api_server.py"
    echo "✅ Backend processes killed"
fi

# Stop frontend
if [ -f frontend.pid ]; then
    kill $(cat frontend.pid) 2>/dev/null
    rm frontend.pid
    echo "✅ Frontend stopped"
else
    pkill -f "vite"
    echo "✅ Frontend processes killed"
fi

echo "🛑 Application stopped"
```

**Make executable and run:**
```bash
chmod +x stop.sh
./stop.sh
```

---

### Check Status

```bash
#!/bin/bash
# Save as: status.sh

echo "🔍 Checking Application Status..."
echo ""

# Check backend
if curl -s http://localhost:8005/api/health > /dev/null 2>&1; then
    echo "✅ Backend:  Running on port 8005"
    curl -s http://localhost:8005/api/health | python3 -m json.tool
else
    echo "❌ Backend:  Not running on port 8005"
fi

echo ""

# Check frontend
if curl -s http://localhost:3005 > /dev/null 2>&1; then
    echo "✅ Frontend: Running on port 3005"
else
    echo "❌ Frontend: Not running on port 3005"
fi

echo ""

# Check processes
echo "Running processes:"
ps aux | grep -E "api_server|vite" | grep -v grep

echo ""

# Check ports
echo "Listening ports:"
netstat -tuln 2>/dev/null | grep -E "3005|8005" || lsof -i :3005 -i :8005
```

**Make executable and run:**
```bash
chmod +x status.sh
./status.sh
```

---

## Summary

### Quick Start (Copy-Paste)

```bash
# 1. Navigate to project
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"

# 2. Start backend (Terminal 1)
source venv/bin/activate
cd backend
python api_server.py --port=8005

# 3. Start frontend (Terminal 2 - new window)
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat/frontend/react-frontend"
npm run dev

# 4. Open browser
# http://localhost:3005
```

### Ports Summary

- **Backend API:** http://localhost:8005
- **Frontend UI:** http://localhost:3005
- **API Docs:** http://localhost:8005/docs
- **Health Check:** http://localhost:8005/api/health

### Key Files

- **Backend config:** `backend/.env` (API keys)
- **Frontend config:** `frontend/react-frontend/vite.config.js`
- **Backend logs:** `backend_8005.log`
- **Frontend logs:** `frontend_3005.log`

### Next Steps

1. ✅ Start backend and frontend
2. ✅ Open http://localhost:3005
3. ✅ Click "Input Test Cases" tab
4. ✅ Try "Screenshot Upload" feature
5. ✅ Generate a test
6. ✅ View in "Generated Tests" tab
7. ✅ Run the test
8. ✅ View results in "Execution Results" tab

**🎉 You're ready to use the AI Test Automation Suite!**
