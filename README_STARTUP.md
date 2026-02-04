# 🚀 AI Testing Suite - Startup Guide

## How to Run Frontend and Backend Together

This guide explains how to start all components of the AI Testing Suite.

---

## 📋 Prerequisites

### 1. Python Environment
```bash
# Ensure Python 3.8+ is installed
python --version

# Ensure virtual environment is activated
source venv/bin/activate  # Linux/Mac
# OR
.\venv\Scripts\activate   # Windows
```

### 2. Node.js Environment (for React Frontend)
```bash
# Ensure Node.js 16+ is installed
node --version
npm --version
```

### 3. .NET SDK (for running tests)
```bash
# Ensure .NET 8.0 SDK is installed
dotnet --version
```

---

## 🎯 Quick Start (All-in-One)

### Option 1: Using the Startup Script (Recommended)

I'll create an automated startup script for you:

```bash
# Make script executable
chmod +x start_all.sh

# Run all services
./start_all.sh
```

### Option 2: Manual Startup (3 Terminals)

#### Terminal 1: FastAPI Backend
```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/Aitesting_4/AItest_Streamlit_ignore"
source venv/bin/activate
python api_server.py
```
**Access:** http://localhost:8000
**API Docs:** http://localhost:8000/docs

#### Terminal 2: React Frontend
```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/Aitesting_4/AItest_Streamlit_ignore/react-frontend"
npm run dev
```
**Access:** http://localhost:3000 (or http://localhost:5173 for Vite)

#### Terminal 3: Streamlit UI (Optional)
```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/Aitesting_4/AItest_Streamlit_ignore"
source venv/bin/activate
streamlit run app.py
```
**Access:** http://localhost:8501

---

## 🔧 Detailed Startup Instructions

### Step 1: Prepare Environment

```bash
# Navigate to project directory
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/Aitesting_4/AItest_Streamlit_ignore"

# Activate Python virtual environment
source venv/bin/activate

# Verify environment variables are set
cat .env | grep API_KEY
```

### Step 2: Start Backend (FastAPI)

```bash
# In first terminal window
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/Aitesting_4/AItest_Streamlit_ignore"
source venv/bin/activate

# Start FastAPI server
python api_server.py
```

**Expected Output:**
```
🚀 Starting AI Testing Suite API Server...
📝 API Documentation: http://localhost:8000/docs
🌐 React Frontend: http://localhost:3000
INFO:     Started server process [12345]
INFO:     Waiting for application startup.
INFO:     Application startup complete.
INFO:     Uvicorn running on http://0.0.0.0:8000 (Press CTRL+C to quit)
```

**Verify Backend:**
```bash
# In another terminal
curl http://localhost:8000/api/health
```

Should return:
```json
{
  "status": "healthy",
  "timestamp": "2025-12-11T...",
  "services": {
    "generator": "available"
  }
}
```

### Step 3: Start Frontend (React)

```bash
# In second terminal window
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/Aitesting_4/AItest_Streamlit_ignore/react-frontend"

# Install dependencies (first time only)
npm install

# Start development server
npm run dev
```

**Expected Output:**
```
  VITE v5.x.x  ready in XXX ms

  ➜  Local:   http://localhost:5173/
  ➜  Network: http://192.168.x.x:5173/
  ➜  press h + enter to show help
```

**Access Frontend:**
Open browser to http://localhost:3000 or http://localhost:5173

### Step 4: Start Streamlit UI (Optional)

```bash
# In third terminal window
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/Aitesting_4/AItest_Streamlit_ignore"
source venv/bin/activate

# Start Streamlit
streamlit run app.py
```

**Expected Output:**
```
  You can now view your Streamlit app in your browser.

  Local URL: http://localhost:8501
  Network URL: http://192.168.x.x:8501
```

---

## 🌐 Service Ports & URLs

| Service | Port | URL | Purpose |
|---------|------|-----|---------|
| FastAPI Backend | 8000 | http://localhost:8000 | REST API for test generation |
| API Docs (Swagger) | 8000 | http://localhost:8000/docs | Interactive API documentation |
| React Frontend | 3000/5173 | http://localhost:3000 | Modern web interface |
| Streamlit UI | 8501 | http://localhost:8501 | Alternative Python-based UI |

---

## 🔍 Troubleshooting

### Backend Won't Start

**Problem:** `Address already in use` error on port 8000

**Solution:**
```bash
# Find process using port 8000
lsof -i :8000
# OR
netstat -tlnp | grep 8000

# Kill the process
kill -9 <PID>

# Or use a different port
uvicorn api_server:app --host 0.0.0.0 --port 8001
```

### Frontend Won't Start

**Problem:** `EADDRINUSE: address already in use :::3000`

**Solution:**
```bash
# Kill process on port 3000
lsof -i :3000
kill -9 <PID>

# Or Vite will automatically use next available port (5173, 5174, etc.)
```

### Python Dependencies Missing

**Solution:**
```bash
source venv/bin/activate
pip install -r requirements.txt
```

### Node Dependencies Missing

**Solution:**
```bash
cd react-frontend
npm install
```

### .NET Tests Won't Build

**Solution:**
```bash
cd output/test_cases/GeneratedTests
dotnet restore
dotnet build
```

---

## 📊 System Architecture

```
┌─────────────────────────────────────────────────────────┐
│                    USER INTERFACES                       │
├──────────────────────┬──────────────────────────────────┤
│  React Frontend      │  Streamlit UI                    │
│  (Port 3000/5173)    │  (Port 8501)                     │
│  Modern Web UI       │  Python-based UI                 │
└──────────┬───────────┴──────────────┬───────────────────┘
           │                          │
           └──────────┬───────────────┘
                      │
           ┌──────────▼──────────┐
           │   FastAPI Backend   │
           │    (Port 8000)      │
           │  - Test Generation  │
           │  - Test Execution   │
           │  - File Management  │
           └──────────┬──────────┘
                      │
        ┌─────────────┼─────────────┐
        │             │             │
┌───────▼────┐ ┌─────▼─────┐ ┌────▼────┐
│ AI Services│ │   .NET    │ │  File   │
│ (Claude/   │ │  Test     │ │ Storage │
│  Gemini)   │ │ Executor  │ │         │
└────────────┘ └───────────┘ └─────────┘
```

---

## 🛠️ Development Workflow

### 1. Start Services
```bash
# Terminal 1: Backend
python api_server.py

# Terminal 2: Frontend
cd react-frontend && npm run dev
```

### 2. Make Changes
- Backend changes: Edit Python files, server auto-reloads
- Frontend changes: Edit React files, Vite auto-reloads

### 3. Test Changes
- Backend: Visit http://localhost:8000/docs
- Frontend: Visit http://localhost:3000

### 4. Generate a Test
1. Open frontend: http://localhost:3000
2. Fill in test details (URL, username, steps)
3. Click "Generate Test"
4. View generated C# test code
5. Execute test (if enabled)
6. View logs, reports, screenshots

---

## 📝 Environment Configuration

### Required Environment Variables (.env)

```bash
# AI Provider API Keys
GEMINI_API_KEY=your_gemini_api_key_here
CLAUDE_API_KEY=your_claude_api_key_here

# Default Configuration
DEFAULT_AI_PROVIDER=claude
DEFAULT_BROWSER=chrome
HEADLESS_MODE=false
```

### Backend Configuration (api_server.py)

```python
# CORS Origins
allow_origins=["http://localhost:3000", "http://localhost:5173"]

# Server Host & Port
uvicorn.run(app, host="0.0.0.0", port=8000)
```

### Frontend Configuration (react-frontend/.env)

```bash
VITE_API_URL=http://localhost:8000
```

---

## 🔒 Security Considerations

### Before Starting Services:

1. **Secure API Keys:**
   ```bash
   # Run security setup
   python setup_security.py
   ```

2. **Check .gitignore:**
   ```bash
   # Verify .env is ignored
   git check-ignore .env
   ```

3. **Verify Credentials:**
   ```bash
   # Use encrypted credentials
   from src.utils.credential_manager import CredentialManager
   cm = CredentialManager()
   username, password = cm.get_credential("test_user")
   ```

### Production Considerations:

1. **Change host binding:**
   ```python
   # api_server.py - Bind to localhost only
   uvicorn.run(app, host="127.0.0.1", port=8000)
   ```

2. **Enable HTTPS:**
   ```bash
   # Use reverse proxy (nginx, Apache)
   # Or SSL certificates with uvicorn
   uvicorn api_server:app --ssl-keyfile=key.pem --ssl-certfile=cert.pem
   ```

3. **Use environment-specific configs:**
   ```bash
   # .env.development
   # .env.production
   ```

---

## 🎬 Quick Start Commands Reference

### All Services
```bash
# Backend
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/Aitesting_4/AItest_Streamlit_ignore" && source venv/bin/activate && python api_server.py

# Frontend
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/Aitesting_4/AItest_Streamlit_ignore/react-frontend" && npm run dev

# Streamlit (optional)
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/Aitesting_4/AItest_Streamlit_ignore" && source venv/bin/activate && streamlit run app.py
```

### Stop Services
```bash
# Press Ctrl+C in each terminal
# Or kill all processes:
pkill -f "python api_server.py"
pkill -f "streamlit run"
pkill -f "npm run dev"
```

---

## 📚 Next Steps

After starting services:

1. ✅ Verify all services are running
2. ✅ Open React frontend in browser
3. ✅ Test API endpoints via Swagger docs
4. ✅ Generate your first test
5. ✅ Review generated code
6. ✅ Execute test and view results

---

## 🆘 Support

- **Documentation:** See [SECURITY.md](SECURITY.md) for security setup
- **API Reference:** http://localhost:8000/docs (when backend running)
- **Issues:** Check terminal output for error messages
- **Logs:** Check `output/logs/` directory

---

**Last Updated:** 2025-12-11
**Version:** 1.0
