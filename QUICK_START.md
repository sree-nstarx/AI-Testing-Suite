# ⚡ QUICK START GUIDE

## 🚀 Start Everything (Easiest)

```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/Aitesting_4/AItest_Streamlit_ignore"

# Option 1: Interactive menu
./start_all.sh

# Option 2: Direct start
./start_all.sh start
```

---

## 🎯 Manual Start (3 Terminals)

### Terminal 1: Backend
```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/Aitesting_4/AItest_Streamlit_ignore"
source venv/bin/activate
python api_server.py
```
**Access:** http://localhost:8000/docs

### Terminal 2: Frontend
```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/Aitesting_4/AItest_Streamlit_ignore/react-frontend"
npm run dev
```
**Access:** http://localhost:3000 or http://localhost:5173

### Terminal 3: Streamlit (Optional)
```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/Aitesting_4/AItest_Streamlit_ignore"
source venv/bin/activate
streamlit run app.py
```
**Access:** http://localhost:8501

---

## 🔍 Quick Commands

```bash
# Start all services
./start_all.sh start

# Stop all services
./start_all.sh stop

# Check status
./start_all.sh status

# View logs
tail -f startup_logs/backend.log
tail -f startup_logs/frontend.log
```

---

## 🌐 URLs

| Service | URL | Purpose |
|---------|-----|---------|
| **React Frontend** | http://localhost:3000 | Main web interface |
| **API Backend** | http://localhost:8000 | REST API |
| **API Docs** | http://localhost:8000/docs | Swagger documentation |
| **Streamlit** | http://localhost:8501 | Alternative UI |

---

## ❌ Stop Everything

```bash
# Using script
./start_all.sh stop

# Or manually
pkill -f "python api_server.py"
pkill -f "npm run dev"
pkill -f "streamlit run"

# Or press Ctrl+C in each terminal
```

---

## 🐛 Troubleshooting

### Port Already in Use
```bash
# Kill process on port 8000 (backend)
lsof -i :8000
kill -9 <PID>

# Kill process on port 3000 (frontend)
lsof -i :3000
kill -9 <PID>
```

### Dependencies Missing
```bash
# Python
source venv/bin/activate
pip install -r requirements.txt

# Node
cd react-frontend
npm install
```

### Check Logs
```bash
# All logs are in startup_logs/
tail -f startup_logs/backend.log
tail -f startup_logs/frontend.log
tail -f startup_logs/streamlit.log
```

---

## 📝 First Time Setup

1. **Install dependencies:**
   ```bash
   # Python
   python -m venv venv
   source venv/bin/activate
   pip install -r requirements.txt

   # Node
   cd react-frontend
   npm install
   cd ..
   ```

2. **Configure API keys:**
   ```bash
   # Edit .env file
   nano .env

   # Add your API keys:
   GEMINI_API_KEY=your_key_here
   CLAUDE_API_KEY=your_key_here
   ```

3. **Run security setup:**
   ```bash
   python setup_security.py
   ```

4. **Start services:**
   ```bash
   ./start_all.sh
   ```

---

## ✅ Verify Everything Works

After starting:

1. ✅ Backend: Visit http://localhost:8000/docs
2. ✅ Frontend: Visit http://localhost:3000
3. ✅ Create a test using the web interface
4. ✅ Check generated code
5. ✅ Execute test (optional)

---

## 📚 Full Documentation

- **Startup Guide:** [README_STARTUP.md](README_STARTUP.md)
- **Security Guide:** [SECURITY.md](SECURITY.md)
- **API Documentation:** http://localhost:8000/docs (when running)

---

**Need help?** Check the logs in `startup_logs/` directory
