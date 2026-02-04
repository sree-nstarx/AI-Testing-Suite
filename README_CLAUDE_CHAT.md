# 🤖 AI Testing Suite with Claude Chat Integration

## 🚀 Quick Start

### 1. Install Dependencies

```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"

# Create virtual environment
python3 -m venv venv
source venv/bin/activate

# Install packages
pip install fastapi uvicorn python-multipart opencv-python-headless cryptography anthropic
```

### 2. Set API Key

```bash
# Create .env file
echo "ANTHROPIC_API_KEY=your_key_here" > .env
```

Get your API key at: https://console.anthropic.com/

### 3. Start Services

**Terminal 1 - Backend:**
```bash
source venv/bin/activate
python api_server.py
```

**Terminal 2 - Frontend:**
```bash
cd react-frontend
npm run dev
```

### 4. Access Application

Open: **http://localhost:3001**

---

## ✨ Key Features

### 🤖 Claude AI Chat
- **Bottom-right chat widget** for instant help
- Fix failing tests automatically
- Analyze build errors
- Run tests from chat
- Get code suggestions

### 📁 Organized Structure
- **Smoke tests**: `output/test_cases/smoke_tests/`
- **Regression tests**: `output/test_cases/regression_tests/`
- Each test has its own folder with screenshots, logs, reports

### 💬 Chat Commands

```
"Fix the Add_new_entry test"
"Why did my test fail?"
"Run all smoke tests"
"Analyze the latest failure"
"Show me build errors"
```

---

## 📋 Folder Structure

```
AItest_Streamlit_Regression_chat/
├── api_server.py              # Backend with Claude integration
├── claude_chat_service.py     # Claude AI service
├── output/
│   └── test_cases/
│       ├── smoke_tests/       # Quick tests
│       │   ├── test_files/
│       │   └── test_results/
│       └── regression_tests/  # Comprehensive tests
│           ├── test_files/
│           └── test_results/
├── react-frontend/
│   └── src/
│       ├── components/
│       │   ├── ClaudeChat.jsx    # Chat component
│       │   └── ClaudeChat.css
│       └── App.jsx                # Main app
└── .env                          # API key (create this)
```

---

## 🔧 Troubleshooting

### Claude Chat Not Working

```bash
# Check API key is set
cat .env

# Restart backend
source venv/bin/activate
python api_server.py
```

### Tests Not Organized

```bash
# Create folder structure
mkdir -p output/test_cases/{smoke_tests,regression_tests}/{test_files,test_results}
```

---

## 📚 Full Documentation

See **SETUP_GUIDE.md** for complete setup instructions and examples.

---

## 🎯 Workflow Example

1. **Generate Test** (Input Tab)
2. **Test Fails** (Execute Tab)
3. **Chat with Claude** (Bottom-right widget)
4. **Claude Fixes Code** (Automatically)
5. **Run Again** (From chat)
6. **Test Passes** ✅
7. **View Results** (Reports Tab)

---

**Backend:** http://localhost:8000  
**Frontend:** http://localhost:3001  
**API Docs:** http://localhost:8000/docs
