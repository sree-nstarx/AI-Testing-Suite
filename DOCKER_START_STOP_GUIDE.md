# 🐳 Docker Start/Stop Guide

## Quick Reference

```bash
# Navigate to project directory
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"

# START - Option 1 (Automated script)
./docker-start.sh

# START - Option 2 (Manual)
docker compose up -d

# STOP - Option 1 (Automated script)
./docker-stop.sh

# STOP - Option 2 (Manual)
docker compose down
```

---

## ✅ Docker Setup Status

Your Docker setup is **COMPLETE** and includes:

### Files Present:
- ✅ `docker-compose.yml` - Service orchestration
- ✅ `Dockerfile.backend` - Backend container definition
- ✅ `Dockerfile.frontend` - Frontend container definition
- ✅ `docker/nginx.conf` - Nginx reverse proxy config
- ✅ `.dockerignore` - Build optimization
- ✅ `.env` - Environment variables (with your API key)
- ✅ `docker-start.sh` - Automated startup script
- ✅ `docker-stop.sh` - Automated stop script

### Services Configured:
1. **backend** - FastAPI server (port 8005)
2. **frontend** - React + Nginx (port 3005)
3. **ollama** - Local AI (port 11434)
4. **test-executor** - .NET SDK for running tests

### Docker Installed:
- ✅ Docker version 27.3.1
- ✅ Docker Compose version v2.29.7

---

## 🚀 How to START Containers

### Method 1: Using the Automated Script (RECOMMENDED)

```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"
./docker-start.sh
```

**What it does:**
- ✅ Checks Docker is installed
- ✅ Verifies .env file exists
- ✅ Builds all Docker images
- ✅ Starts all containers
- ✅ Runs health checks
- ✅ Shows you status and URLs

**Expected output:**
```
🐳 AI Test Automation Suite - Docker Startup
==============================================

✅ Docker is installed: Docker version 27.3.1
✅ Docker Compose is installed: Docker Compose version v2.29.7

🔨 Building Docker images...
   (This may take 2-5 minutes on first run)

[+] Building 45.2s (23/23) FINISHED
[+] Running 4/4
 ✔ Network ai-test-network              Created
 ✔ Container ai-test-suite-backend      Started
 ✔ Container ai-test-suite-frontend     Started
 ✔ Container ai-test-suite-ollama       Started

✅ Backend is healthy: http://localhost:8005
✅ Frontend is healthy: http://localhost:3005
✅ Ollama is running: http://localhost:11434

🎉 Services Started Successfully!
```

---

### Method 2: Using Docker Compose Directly

```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"

# Start all services in background
docker compose up -d

# Or start with live logs
docker compose up

# Or build and start (if you changed code)
docker compose up -d --build
```

**Flags explained:**
- `-d` = Detached mode (runs in background)
- `--build` = Rebuild images before starting
- No flags = Shows live logs (Ctrl+C to stop)

---

## 🛑 How to STOP Containers

### Method 1: Using the Automated Script (RECOMMENDED)

```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"
./docker-stop.sh
```

**Interactive menu:**
```
Choose stop option:
  1) Stop containers (keeps data, quick restart)
  2) Stop and remove containers (keeps volumes/data)
  3) Stop and remove everything including data (DESTRUCTIVE)
  4) Cancel
```

**Recommendations:**
- **Option 1** - Daily use (fastest restart)
- **Option 2** - When you're done for the day
- **Option 3** - Only if you want to completely reset

---

### Method 2: Using Docker Compose Directly

```bash
# Stop containers (fastest restart)
docker compose stop

# Stop and remove containers (keeps data)
docker compose down

# Stop and remove everything including volumes
docker compose down -v

# Stop specific service
docker compose stop backend
```

---

## 📊 Check Container Status

### View running containers:
```bash
docker compose ps
```

**Expected output:**
```
NAME                        STATUS    PORTS
ai-test-suite-backend       Up        0.0.0.0:8005->8005/tcp
ai-test-suite-frontend      Up        0.0.0.0:3005->3005/tcp
ai-test-suite-ollama        Up        0.0.0.0:11434->11434/tcp
ai-test-suite-executor      Up
```

### View logs:
```bash
# All services
docker compose logs -f

# Specific service
docker compose logs -f backend
docker compose logs -f frontend

# Last 100 lines
docker compose logs --tail=100 backend

# Press Ctrl+C to exit log view
```

### Check health:
```bash
# Backend health
curl http://localhost:8005/api/health

# Frontend
curl http://localhost:3005

# Ollama
curl http://localhost:11434/api/tags
```

---

## 🔄 Restart Containers

```bash
# Restart all services
docker compose restart

# Restart specific service
docker compose restart backend

# Rebuild and restart (after code changes)
docker compose up -d --build backend
```

---

## 🌐 Access Your Application

Once containers are running, access at:

| Service | URL | Description |
|---------|-----|-------------|
| **Frontend (UI)** | http://localhost:3005 | Main web interface |
| **Backend API** | http://localhost:8005 | API server |
| **API Docs** | http://localhost:8005/docs | Interactive API documentation |
| **Ollama** | http://localhost:11434 | Local AI service |

---

## 📦 Download Ollama Model (Optional)

If you want to use free local AI for test generation:

```bash
# Download recommended coding model (4.7 GB)
docker compose exec ollama ollama pull qwen2.5-coder:7b

# Or smaller model (1.9 GB)
docker compose exec ollama ollama pull qwen2.5-coder:3b

# List downloaded models
docker compose exec ollama ollama list

# Test the model
docker compose exec ollama ollama run qwen2.5-coder:3b "Write hello world in C#"
```

---

## 🔧 Common Operations

### Access container shell:
```bash
# Backend container
docker compose exec backend bash

# Frontend container (Alpine Linux - uses sh)
docker compose exec frontend sh

# Ollama container
docker compose exec ollama bash

# Exit shell with: exit
```

### Run commands inside containers:
```bash
# Check Python version in backend
docker compose exec backend python --version

# List backend files
docker compose exec backend ls -la

# Check Ollama models
docker compose exec ollama ollama list
```

### View resource usage:
```bash
docker stats
```

### Clean up Docker resources:
```bash
# Remove stopped containers
docker container prune

# Remove unused images
docker image prune

# Remove unused volumes
docker volume prune

# Remove everything (CAREFUL!)
docker system prune -a
```

---

## 🔍 Troubleshooting

### Problem: Port already in use

**Error:** `bind: address already in use`

**Solution:**
```bash
# Find process using port 8005
lsof -i :8005

# Kill the process
kill -9 <PID>

# Or change port in docker-compose.yml
ports:
  - "8006:8005"  # Change 8005 to 8006
```

---

### Problem: Containers won't start

**Solution 1: Check logs**
```bash
docker compose logs backend
docker compose logs frontend
```

**Solution 2: Rebuild from scratch**
```bash
docker compose down
docker compose up -d --build --force-recreate
```

**Solution 3: Check Docker is running**
```bash
docker ps
# If error: sudo systemctl start docker
```

---

### Problem: Changes not reflecting

**Solution:**
```bash
# Rebuild specific service
docker compose up -d --build backend

# Or rebuild without cache
docker compose build --no-cache backend
docker compose up -d backend
```

---

### Problem: Out of disk space

**Solution:**
```bash
# Check disk usage
docker system df

# Clean up
docker system prune -a
docker volume prune
```

---

## 📝 Complete Workflow Example

### Starting a Development Session:

```bash
# 1. Navigate to project
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"

# 2. Start containers
./docker-start.sh

# 3. Open browser
google-chrome http://localhost:3005 &

# 4. View logs (optional)
docker compose logs -f backend
```

---

### Making Code Changes:

```bash
# 1. Edit backend code
nano backend/api_server.py

# 2. Rebuild and restart backend
docker compose up -d --build backend

# 3. Check logs
docker compose logs -f backend

# 4. Refresh browser to test
```

---

### Ending a Development Session:

```bash
# Option 1: Just stop (fastest restart tomorrow)
docker compose stop

# Option 2: Stop and clean up
docker compose down
```

---

## 💡 Best Practices

### Daily Development:
1. **Morning:** `docker compose up -d` or `./docker-start.sh`
2. **Work:** Make changes, rebuild specific services
3. **Evening:** `docker compose stop` (keeps everything for tomorrow)

### After Code Changes:
```bash
# Backend changes
docker compose up -d --build backend

# Frontend changes
docker compose up -d --build frontend

# Both changed
docker compose up -d --build
```

### Weekly Maintenance:
```bash
# Clean up unused resources
docker system prune

# Update base images
docker compose pull
docker compose up -d --build
```

---

## 📊 What's Running?

After `docker compose up -d`, you have:

| Container | Purpose | Port | Status |
|-----------|---------|------|--------|
| **ai-test-suite-backend** | FastAPI server | 8005 | Running |
| **ai-test-suite-frontend** | React + Nginx | 3005 | Running |
| **ai-test-suite-ollama** | Local AI | 11434 | Running |
| **ai-test-suite-executor** | .NET SDK | - | Running |

**Networks:** `ai-test-network` (bridge)

**Volumes:**
- `backend-logs` - Persistent logs
- `ollama-data` - Ollama models (survives container restarts)

---

## 🎯 Quick Command Reference

```bash
# START
docker compose up -d                    # Start all
./docker-start.sh                       # Start with checks

# STOP
docker compose stop                     # Stop (quick restart)
docker compose down                     # Stop + remove containers
./docker-stop.sh                        # Stop with menu

# STATUS
docker compose ps                       # Running containers
docker compose logs -f                  # Live logs
docker stats                            # Resource usage

# RESTART
docker compose restart                  # Restart all
docker compose restart backend          # Restart one

# REBUILD
docker compose up -d --build            # Rebuild all
docker compose up -d --build backend    # Rebuild one

# ACCESS
docker compose exec backend bash        # Backend shell
docker compose exec ollama bash         # Ollama shell

# CLEAN
docker compose down -v                  # Remove everything
docker system prune -a                  # Clean Docker
```

---

## 🔐 Environment Variables

Your `.env` file contains:
```bash
ANTHROPIC_API_KEY=sk-ant-api03-...   # ✅ Configured
GOOGLE_API_KEY=                       # Optional
OPENAI_API_KEY=                       # Optional
```

To update:
```bash
nano .env
# Then restart:
docker compose restart backend
```

---

## 📚 Documentation

- **This file:** Quick start/stop guide
- **DOCKER_QUICK_START.md:** Detailed quick start
- **DOCKER_SETUP.md:** Complete Docker documentation
- **GETTING_STARTED.md:** Non-Docker manual setup

---

## ✅ Summary

### To START:
```bash
./docker-start.sh
# OR
docker compose up -d
```

### To STOP:
```bash
./docker-stop.sh
# OR
docker compose down
```

### To VIEW:
- Frontend: http://localhost:3005
- Backend: http://localhost:8005/docs
- Logs: `docker compose logs -f`

### To RESTART:
```bash
docker compose restart
```

### To REBUILD:
```bash
docker compose up -d --build
```

---

## 🎉 You're Ready!

Your Docker setup is **100% complete**. Just run:

```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"
./docker-start.sh
```

Then open http://localhost:3005 and start generating tests! 🚀
