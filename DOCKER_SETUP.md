# Docker Setup - AI Test Automation Suite 🐳

## Complete Docker-Based Deployment

This guide provides a complete Docker setup for easy deployment, scaling, and management of the AI Test Automation Suite.

---

## Table of Contents
1. [Architecture Overview](#architecture-overview)
2. [Prerequisites](#prerequisites)
3. [Quick Start](#quick-start)
4. [Docker Services](#docker-services)
5. [Configuration](#configuration)
6. [Docker Commands](#docker-commands)
7. [Development vs Production](#development-vs-production)
8. [Scaling](#scaling)
9. [Troubleshooting](#troubleshooting)
10. [Cloud Deployment](#cloud-deployment)

---

## Architecture Overview

```
┌─────────────────────────────────────────────────────────────────┐
│                        Docker Compose Setup                      │
│                                                                  │
│  ┌──────────────┐   ┌──────────────┐   ┌──────────────┐       │
│  │   Frontend   │   │   Backend    │   │    Ollama    │       │
│  │  (React+Nginx│───│  (FastAPI)   │───│  (Optional)  │       │
│  │   Port 3005) │   │  (Port 8005) │   │ (Port 11434) │       │
│  └──────────────┘   └──────────────┘   └──────────────┘       │
│         │                   │                   │               │
│         └───────────────────┴───────────────────┘               │
│                             │                                    │
│                   ┌─────────▼─────────┐                         │
│                   │  ai-test-network  │                         │
│                   │  (Bridge Network) │                         │
│                   └───────────────────┘                         │
│                                                                  │
│  ┌──────────────┐   ┌──────────────┐                          │
│  │    Volumes   │   │ Test Executor│                          │
│  │ - tests/     │   │  (.NET SDK)  │                          │
│  │ - ollama-data│   │  (Optional)  │                          │
│  │ - logs/      │   │              │                          │
│  └──────────────┘   └──────────────┘                          │
└─────────────────────────────────────────────────────────────────┘
```

---

## Prerequisites

### 1. Install Docker

```bash
# Ubuntu/Debian
curl -fsSL https://get.docker.com -o get-docker.sh
sudo sh get-docker.sh
sudo usermod -aG docker $USER
newgrp docker

# macOS
brew install docker
# Or download Docker Desktop from: https://www.docker.com/products/docker-desktop

# Windows
# Download Docker Desktop from: https://www.docker.com/products/docker-desktop
```

### 2. Install Docker Compose

```bash
# Linux
sudo apt-get install docker-compose-plugin

# macOS (included with Docker Desktop)
# Windows (included with Docker Desktop)

# Verify installation
docker compose version
# Should output: Docker Compose version v2.x.x
```

---

## Quick Start

### Step 1: Navigate to Project Directory

```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"
```

---

### Step 2: Configure Environment Variables

```bash
# Copy example env file
cp .env.example .env

# Edit with your API keys
nano .env
# OR
vi .env
# OR
code .env
```

**Required: Add your API key**
```bash
ANTHROPIC_API_KEY=sk-ant-api03-YOUR-ACTUAL-KEY-HERE
```

---

### Step 3: Build and Start All Services

```bash
# Build and start in detached mode
docker compose up -d --build

# View logs (optional)
docker compose logs -f
```

**Expected Output:**
```
[+] Building 45.2s (23/23) FINISHED
[+] Running 4/4
 ✔ Network ai-test-suite_ai-test-network  Created
 ✔ Container ai-test-suite-backend        Started
 ✔ Container ai-test-suite-ollama         Started
 ✔ Container ai-test-suite-frontend       Started
```

---

### Step 4: Verify Services are Running

```bash
# Check status
docker compose ps

# Expected output:
NAME                        STATUS    PORTS
ai-test-suite-backend       Up        0.0.0.0:8005->8005/tcp
ai-test-suite-frontend      Up        0.0.0.0:3005->3005/tcp
ai-test-suite-ollama        Up        0.0.0.0:11434->11434/tcp
```

---

### Step 5: Access the Application

**Frontend:** http://localhost:3005
**Backend API:** http://localhost:8005/api/health
**API Docs:** http://localhost:8005/docs

---

## Docker Services

### Service 1: Backend (FastAPI)

**Container:** `ai-test-suite-backend`
**Port:** 8005
**Image:** Custom (built from Dockerfile.backend)

**Features:**
- FastAPI REST API server
- Claude/Gemini integration
- Screenshot analysis
- Test generation
- Auto-restart on failure

**Volumes:**
- `./backend` → `/app` (code)
- `./tests` → `/app/tests` (test files)
- `backend-logs` → `/app/logs` (logs)

---

### Service 2: Frontend (React + Nginx)

**Container:** `ai-test-suite-frontend`
**Port:** 3005
**Image:** Custom (multi-stage build)

**Features:**
- React 18.2 SPA
- Nginx web server
- Gzip compression
- API proxy to backend
- Production-optimized build

**Build Process:**
1. Stage 1: Build React app with Node.js
2. Stage 2: Serve static files with Nginx

---

### Service 3: Ollama (Optional - Local LLM)

**Container:** `ai-test-suite-ollama`
**Port:** 11434
**Image:** `ollama/ollama:latest`

**Features:**
- Local LLM runtime
- No API costs
- Offline capability
- GPU support (optional)

**Volumes:**
- `ollama-data` → `/root/.ollama` (models)

**Download Models:**
```bash
# Download model into container
docker compose exec ollama ollama pull qwen2.5-coder:7b

# List models
docker compose exec ollama ollama list
```

---

### Service 4: Test Executor (Optional)

**Container:** `ai-test-suite-executor`
**Image:** `mcr.microsoft.com/dotnet/sdk:8.0`

**Purpose:** Run .NET tests inside container

**Usage:**
```bash
# Run tests
docker compose exec test-executor dotnet test /tests/smoke_tests

# Build tests
docker compose exec test-executor dotnet build /tests/smoke_tests
```

---

## Configuration

### Environment Variables (.env)

Create `.env` file in project root:

```bash
# Required
ANTHROPIC_API_KEY=sk-ant-api03-your-key-here

# Optional
GOOGLE_API_KEY=AIza-your-key-here
OPENAI_API_KEY=sk-your-key-here

# CORS
ALLOWED_ORIGINS=http://localhost:3005,http://localhost:3000
```

---

### Docker Compose Override

Create `docker-compose.override.yml` for local customizations:

```yaml
version: '3.8'

services:
  backend:
    environment:
      - DEBUG=true
    ports:
      - "8006:8005"  # Use different port

  frontend:
    ports:
      - "3006:3005"
```

---

## Docker Commands

### Starting Services

```bash
# Start all services
docker compose up -d

# Start specific service
docker compose up -d backend

# Build and start
docker compose up -d --build

# View logs
docker compose logs -f

# View logs for specific service
docker compose logs -f backend
```

---

### Stopping Services

```bash
# Stop all services
docker compose stop

# Stop specific service
docker compose stop backend

# Stop and remove containers
docker compose down

# Stop, remove containers, and delete volumes
docker compose down -v
```

---

### Managing Services

```bash
# Check status
docker compose ps

# Restart service
docker compose restart backend

# Rebuild service
docker compose up -d --build backend

# Scale service
docker compose up -d --scale backend=3
```

---

### Accessing Containers

```bash
# Execute command in container
docker compose exec backend bash

# Run Python command
docker compose exec backend python -c "print('Hello')"

# View backend logs
docker compose exec backend tail -f /app/logs/api.log

# Check Ollama models
docker compose exec ollama ollama list
```

---

### Viewing Logs

```bash
# All services
docker compose logs -f

# Specific service
docker compose logs -f backend

# Last 100 lines
docker compose logs --tail=100 backend

# Since timestamp
docker compose logs --since 2024-01-20T10:00:00 backend
```

---

### Resource Usage

```bash
# View resource usage
docker compose stats

# Expected output:
CONTAINER               CPU %   MEM USAGE / LIMIT   MEM %
ai-test-suite-backend   2.5%    250MiB / 4GiB      6.25%
ai-test-suite-frontend  0.1%    10MiB / 4GiB       0.25%
ai-test-suite-ollama    45%     2GiB / 4GiB        50.00%
```

---

## Development vs Production

### Development Mode

**docker-compose.dev.yml:**
```yaml
version: '3.8'

services:
  backend:
    build:
      context: .
      dockerfile: Dockerfile.backend
    volumes:
      - ./backend:/app  # Hot reload
    environment:
      - DEBUG=true
      - LOG_LEVEL=debug
    command: uvicorn api_server:app --host 0.0.0.0 --port 8005 --reload

  frontend:
    build:
      context: .
      dockerfile: Dockerfile.frontend.dev
    volumes:
      - ./frontend/react-frontend/src:/app/src  # Hot reload
    command: npm run dev
```

**Start in dev mode:**
```bash
docker compose -f docker-compose.yml -f docker-compose.dev.yml up
```

---

### Production Mode

**docker-compose.prod.yml:**
```yaml
version: '3.8'

services:
  backend:
    restart: always
    environment:
      - DEBUG=false
      - LOG_LEVEL=info
    deploy:
      resources:
        limits:
          cpus: '2'
          memory: 2G

  frontend:
    restart: always
    deploy:
      resources:
        limits:
          cpus: '0.5'
          memory: 512M

  # Add load balancer
  nginx:
    image: nginx:alpine
    ports:
      - "80:80"
      - "443:443"
    volumes:
      - ./nginx-prod.conf:/etc/nginx/nginx.conf
      - ./ssl:/etc/nginx/ssl
    depends_on:
      - frontend
```

**Start in prod mode:**
```bash
docker compose -f docker-compose.yml -f docker-compose.prod.yml up -d
```

---

## Scaling

### Horizontal Scaling

```bash
# Scale backend to 3 instances
docker compose up -d --scale backend=3

# Add load balancer
# Use nginx or traefik to distribute load
```

### Load Balancer Configuration

**nginx-lb.conf:**
```nginx
upstream backend_servers {
    server backend:8005;
    server backend:8006;
    server backend:8007;
}

server {
    listen 80;
    location /api {
        proxy_pass http://backend_servers;
    }
}
```

---

## Troubleshooting

### Issue: Container won't start

```bash
# Check logs
docker compose logs backend

# Check container status
docker compose ps

# Rebuild container
docker compose up -d --build --force-recreate backend
```

---

### Issue: Port already in use

```bash
# Find process using port
lsof -i :8005

# Kill process
kill -9 <PID>

# Or change port in docker-compose.yml
ports:
  - "8006:8005"
```

---

### Issue: API key not working

```bash
# Check environment variables
docker compose exec backend env | grep ANTHROPIC

# Update .env file
nano .env

# Restart container
docker compose restart backend
```

---

### Issue: Out of disk space

```bash
# Clean up unused resources
docker system prune -a

# Remove unused volumes
docker volume prune

# Check disk usage
docker system df
```

---

### Issue: Backend can't reach Ollama

```bash
# Check network
docker compose exec backend ping ollama

# Check Ollama is running
docker compose ps ollama

# Restart Ollama
docker compose restart ollama
```

---

## Cloud Deployment

### AWS ECS (Elastic Container Service)

```bash
# 1. Push images to ECR
aws ecr get-login-password --region us-east-1 | docker login --username AWS --password-stdin <account>.dkr.ecr.us-east-1.amazonaws.com

docker tag ai-test-suite-backend:latest <account>.dkr.ecr.us-east-1.amazonaws.com/ai-test-suite-backend:latest
docker push <account>.dkr.ecr.us-east-1.amazonaws.com/ai-test-suite-backend:latest

# 2. Create ECS task definition
# 3. Create ECS service
# 4. Configure load balancer
```

---

### Google Cloud Run

```bash
# 1. Build and push to GCR
gcloud builds submit --tag gcr.io/PROJECT-ID/ai-test-suite-backend

# 2. Deploy to Cloud Run
gcloud run deploy ai-test-suite-backend \
  --image gcr.io/PROJECT-ID/ai-test-suite-backend \
  --platform managed \
  --region us-central1 \
  --allow-unauthenticated
```

---

### Azure Container Instances

```bash
# 1. Push to ACR
az acr build --registry myregistry --image ai-test-suite-backend:latest .

# 2. Deploy to ACI
az container create \
  --resource-group myResourceGroup \
  --name ai-test-suite-backend \
  --image myregistry.azurecr.io/ai-test-suite-backend:latest \
  --dns-name-label ai-test-suite \
  --ports 8005
```

---

### Kubernetes (K8s)

**deployment.yaml:**
```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: ai-test-suite-backend
spec:
  replicas: 3
  selector:
    matchLabels:
      app: backend
  template:
    metadata:
      labels:
        app: backend
    spec:
      containers:
      - name: backend
        image: ai-test-suite-backend:latest
        ports:
        - containerPort: 8005
        env:
        - name: ANTHROPIC_API_KEY
          valueFrom:
            secretKeyRef:
              name: ai-keys
              key: anthropic-key
---
apiVersion: v1
kind: Service
metadata:
  name: backend-service
spec:
  selector:
    app: backend
  ports:
  - port: 80
    targetPort: 8005
  type: LoadBalancer
```

**Deploy:**
```bash
kubectl apply -f deployment.yaml
```

---

## Benefits of Docker Setup

### ✅ Easy Deployment
- Single command to start everything
- No manual dependency installation
- Consistent environment across machines

### ✅ Isolation
- Services run in isolated containers
- No conflicts with system packages
- Clean removal with `docker compose down`

### ✅ Scalability
- Scale services independently
- Load balancing support
- Horizontal scaling ready

### ✅ Portability
- Works on Linux, macOS, Windows
- Easy to move between environments
- Cloud deployment ready

### ✅ Development Efficiency
- Hot reload in dev mode
- Quick service restart
- Easy debugging with logs

---

## Quick Reference

```bash
# Start everything
docker compose up -d

# Stop everything
docker compose down

# View logs
docker compose logs -f

# Restart service
docker compose restart backend

# Rebuild and start
docker compose up -d --build

# Check status
docker compose ps

# Access container
docker compose exec backend bash

# Scale service
docker compose up -d --scale backend=3
```

---

## Summary

**Docker Setup Includes:**
- ✅ Backend (FastAPI) - Port 8005
- ✅ Frontend (React+Nginx) - Port 3005
- ✅ Ollama (Optional) - Port 11434
- ✅ Test Executor (.NET) - Optional
- ✅ Persistent volumes for data
- ✅ Health checks
- ✅ Auto-restart
- ✅ Network isolation
- ✅ Production-ready configuration

**Start Command:**
```bash
docker compose up -d --build
```

**Access:**
- Frontend: http://localhost:3005
- Backend: http://localhost:8005
- API Docs: http://localhost:8005/docs

🐳 **Your application is now containerized and ready for deployment!**
