# Docker Quick Start Guide 🚀

## Prerequisites Check

```bash
# Check Docker is installed
docker --version
# Should show: Docker version 20.x or higher

# Check Docker Compose is installed
docker compose version
# Should show: Docker Compose version v2.x.x
```

If not installed, see [DOCKER_SETUP.md](DOCKER_SETUP.md#prerequisites) for installation instructions.

---

## Step 1: Configure Environment Variables

```bash
# Navigate to project directory
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"

# Create .env file (if not exists)
cat > .env << 'EOF'
# Required: Add your Anthropic API key
ANTHROPIC_API_KEY=sk-ant-api03-YOUR-KEY-HERE

# Optional: Additional AI providers
GOOGLE_API_KEY=
OPENAI_API_KEY=

# CORS (default is fine)
ALLOWED_ORIGINS=http://localhost:3005,http://localhost:3000
EOF

# Edit with your actual API key
nano .env
```

**IMPORTANT:** Replace `YOUR-KEY-HERE` with your actual Anthropic API key!

---

## Step 2: Build and Start All Services

```bash
# Build and start in detached mode (runs in background)
docker compose up -d --build
```

**What this does:**
- Builds backend Docker image (Python + FastAPI)
- Builds frontend Docker image (React + Nginx)
- Pulls Ollama image (if using local AI)
- Creates network for inter-service communication
- Starts all containers

**Expected output:**
```
[+] Building 45.2s (23/23) FINISHED
[+] Running 4/4
 ✔ Network ai-test-suite_ai-test-network  Created
 ✔ Container ai-test-suite-backend        Started
 ✔ Container ai-test-suite-ollama         Started
 ✔ Container ai-test-suite-frontend       Started
```

**Time:** First build takes 2-5 minutes. Subsequent starts are instant.

---

## Step 3: Verify Services are Running

```bash
# Check container status
docker compose ps
```

**Expected output:**
```
NAME                        STATUS    PORTS
ai-test-suite-backend       Up        0.0.0.0:8005->8005/tcp
ai-test-suite-frontend      Up        0.0.0.0:3005->3005/tcp
ai-test-suite-ollama        Up        0.0.0.0:11434->11434/tcp
```

All containers should show `Up` status.

---

## Step 4: Test the Application

### Test Backend API
```bash
curl http://localhost:8005/api/health
```

**Expected response:**
```json
{
  "status": "healthy",
  "timestamp": "2026-01-21T...",
  "services": {
    "ollama": "available"
  }
}
```

### Test Frontend
```bash
curl http://localhost:3005
```

Should return HTML content (React app).

### Open in Browser
- **Frontend:** http://localhost:3005
- **Backend API Docs:** http://localhost:8005/docs
- **Backend Health:** http://localhost:8005/api/health

---

## Step 5: View Logs (Optional)

```bash
# View all logs (live)
docker compose logs -f

# View specific service logs
docker compose logs -f backend
docker compose logs -f frontend

# View last 100 lines
docker compose logs --tail=100 backend

# Press Ctrl+C to exit log view
```

---

## Common Operations

### Stop Services
```bash
# Stop all containers (keeps data)
docker compose stop

# Stop and remove containers (keeps volumes)
docker compose down

# Stop and remove everything including volumes
docker compose down -v
```

### Restart Services
```bash
# Restart all services
docker compose restart

# Restart specific service
docker compose restart backend
```

### Rebuild After Code Changes
```bash
# Rebuild and restart
docker compose up -d --build

# Rebuild specific service
docker compose up -d --build backend
```

### Access Container Shell
```bash
# Access backend container
docker compose exec backend bash

# Access frontend container
docker compose exec frontend sh

# Run commands inside container
docker compose exec backend python -c "print('Hello from container')"
```

---

## Troubleshooting

### Issue: Port already in use

**Error:**
```
Error: bind: address already in use
```

**Solution:**
```bash
# Find process using port 8005
lsof -i :8005

# Kill the process
kill -9 <PID>

# Or change port in docker-compose.yml
ports:
  - "8006:8005"  # Use 8006 instead of 8005
```

---

### Issue: Container won't start

**Solution:**
```bash
# Check logs for errors
docker compose logs backend

# Rebuild from scratch
docker compose down
docker compose up -d --build --force-recreate
```

---

### Issue: Changes not reflecting

**Solution:**
```bash
# Rebuild the container
docker compose up -d --build backend

# Or rebuild without cache
docker compose build --no-cache backend
docker compose up -d backend
```

---

### Issue: Out of disk space

**Solution:**
```bash
# Clean up unused Docker resources
docker system prune -a

# Remove unused volumes
docker volume prune

# Check disk usage
docker system df
```

---

## Using Ollama (Optional)

Ollama provides **free, local AI** without API costs.

### Download a model:
```bash
# Download recommended coding model (4.7 GB)
docker compose exec ollama ollama pull qwen2.5-coder:7b

# Or download smaller model (2.6 GB)
docker compose exec ollama ollama pull phi3.5:latest

# Check downloaded models
docker compose exec ollama ollama list
```

### Test the model:
```bash
docker compose exec ollama ollama run qwen2.5-coder:7b "Write a hello world function in Python"
```

### Use in frontend:
1. Open http://localhost:3005
2. Go to "Input Test Cases" tab
3. Configuration → AI Provider: Select **"Ollama"**
4. Model: Select **"qwen2.5-coder:7b"**

---

## Scaling (Optional)

### Run multiple backend instances:
```bash
# Scale to 3 backend containers
docker compose up -d --scale backend=3

# Add Nginx load balancer (see DOCKER_SETUP.md for config)
```

---

## Production Deployment

### Use production configuration:
```bash
# Create docker-compose.prod.yml
docker compose -f docker-compose.yml -f docker-compose.prod.yml up -d
```

See [DOCKER_SETUP.md](DOCKER_SETUP.md#production-mode) for full production setup.

---

## Stopping and Cleaning Up

### Temporary stop (keeps everything):
```bash
docker compose stop
```

### Full cleanup (removes containers but keeps volumes):
```bash
docker compose down
```

### Complete cleanup (removes EVERYTHING including data):
```bash
docker compose down -v
docker system prune -a
```

**WARNING:** The last command removes all Docker data including volumes!

---

## Summary of Commands

```bash
# Start
docker compose up -d

# Stop
docker compose down

# Logs
docker compose logs -f

# Status
docker compose ps

# Restart
docker compose restart

# Rebuild
docker compose up -d --build

# Access container
docker compose exec backend bash

# Download Ollama model
docker compose exec ollama ollama pull qwen2.5-coder:7b
```

---

## What's Running?

After `docker compose up -d`, you have:

| Service | Port | Purpose | URL |
|---------|------|---------|-----|
| **Frontend** | 3005 | React UI | http://localhost:3005 |
| **Backend** | 8005 | FastAPI | http://localhost:8005 |
| **Ollama** | 11434 | Local AI | http://localhost:11434 |

---

## Benefits of Docker Setup

✅ **One Command Deployment** - `docker compose up -d`
✅ **Consistent Environment** - Works same on all machines
✅ **Easy Updates** - `docker compose up -d --build`
✅ **Isolation** - No conflicts with system packages
✅ **Scalability** - Scale services independently
✅ **Portability** - Deploy anywhere Docker runs
✅ **Easy Cleanup** - `docker compose down`

---

## Next Steps

1. ✅ **Start services:** `docker compose up -d --build`
2. ✅ **Open frontend:** http://localhost:3005
3. ✅ **Add API key:** Update `.env` file
4. ✅ **Generate tests:** Use the web interface
5. ✅ **(Optional) Download Ollama model** for free AI

---

## Need Help?

- **Full Docker Guide:** [DOCKER_SETUP.md](DOCKER_SETUP.md)
- **Getting Started:** [GETTING_STARTED.md](GETTING_STARTED.md)
- **Security:** [COMPREHENSIVE_SECURITY_ARCHITECTURE.md](COMPREHENSIVE_SECURITY_ARCHITECTURE.md)
- **Ollama Setup:** [OLLAMA_INTEGRATION_FIX.md](OLLAMA_INTEGRATION_FIX.md)

---

## Troubleshooting Resources

| Issue | Check |
|-------|-------|
| Container won't start | `docker compose logs backend` |
| Port conflict | `lsof -i :8005` |
| API key not working | `docker compose exec backend env \| grep ANTHROPIC` |
| Frontend not loading | `curl http://localhost:3005` |
| Backend not responding | `curl http://localhost:8005/api/health` |

---

🐳 **Your AI Test Automation Suite is now containerized!**

Start with: `docker compose up -d --build`
