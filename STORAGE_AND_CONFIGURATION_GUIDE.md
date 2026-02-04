# 📁 AItest_Streamlit_Regression_chat - Storage & Configuration Guide

## 🗂️ Complete Directory Structure

```
AItest_Streamlit_Regression_chat/
│
├── 📁 config/                          # Application Settings
│   └── settings.json                   # Browser & AI configuration
│
├── 📁 credentials/                     # Encrypted Credentials Storage
│   └── encrypted_credentials.json      # Encrypted test credentials
│
├── 📁 output/                          # All Generated Data & Results
│   └── test_cases/                     # Test Files Location
│       ├── GeneratedTests/             # ⭐ MAIN: Generated .NET tests
│       │   ├── *.cs                    # Individual test files
│       │   ├── GeneratedTests.csproj   # .NET project file
│       │   ├── bin/                    # Compiled binaries
│       │   ├── obj/                    # Build objects
│       │   └── TestResults/            # ⭐ Test execution results
│       │       ├── *_Report.html       # HTML test reports
│       │       ├── *_Log.html          # Execution logs
│       │       ├── screenshots/        # Test screenshots
│       │       └── *.trx               # Test result XML
│       │
│       ├── regression_tests/           # Regression test suite
│       │   ├── test_files/            # Regression test .cs files
│       │   ├── test_results/          # Regression test results
│       │   └── RegressionTests.csproj # Regression project
│       │
│       └── old_broken_tests/          # Archive of old tests
│
├── 📁 .pids/                           # Process IDs (runtime)
│   ├── backend.pid                    # Backend server PID
│   └── frontend.pid                   # Frontend server PID
│
├── 📁 react-frontend/                  # Frontend Application
│   ├── src/                           # React source code
│   ├── public/                        # Static assets
│   └── package.json                   # Frontend dependencies
│
├── 📁 startup_logs/                    # Server Logs (if exists)
│   ├── backend.log                    # Backend server logs
│   └── frontend.log                   # Frontend server logs
│
├── 📄 .env                             # ⭐ API Keys & Secrets
│   └── ANTHROPIC_API_KEY              # Claude API key
│
└── 📄 *.py                             # Python backend files
    ├── api_server.py                  # Main API server
    └── claude_chat_service.py         # AI service
```

---

## 🔑 Configuration Files

### 1. **settings.json** (Application Settings)
**Location:** `/config/settings.json`

```json
{
  "ai_provider": "claude",           // AI provider (claude/gemini)
  "browser": "Chrome",                // Browser to use
  "headless": false,                  // Run browser visible/invisible
  "implicit_wait": 10,                // Default wait time (seconds)
  "capture_screenshots": true,        // Enable screenshot capture
  "highlight_elements": true          // Highlight elements during test
}
```

**What it controls:**
- ✅ Which AI provider to use (Claude or Gemini)
- ✅ Browser settings (Chrome/Firefox, headless mode)
- ✅ Test behavior (waits, screenshots, highlighting)

**How to modify:**
- Edit the file directly
- Or use the UI Settings page (if available)

---

### 2. **.env** (API Keys & Secrets)
**Location:** `/.env`

```bash
ANTHROPIC_API_KEY=sk-ant-api03-...your-key-here...
```

**What it stores:**
- ✅ Claude API key (required for AI test generation)
- ✅ Gemini API key (if using Gemini)
- ✅ Other environment variables

**Security:**
- ⚠️ **NEVER commit this file to Git**
- ⚠️ This file contains your actual API key
- ✅ Already in `.gitignore`

**How to update:**
1. Get API key from https://console.anthropic.com/
2. Edit `.env` file
3. Replace the key value
4. Restart backend server

---

### 3. **encrypted_credentials.json** (Test Credentials)
**Location:** `/credentials/encrypted_credentials.json`

**Purpose:** Stores encrypted username/passwords for tests

**Example:**
```json
{
  "medjourney": {
    "username": "encrypted_value_here",
    "password": "encrypted_value_here"
  }
}
```

**Security:**
- ✅ Credentials are encrypted
- ✅ Not stored in plain text
- ✅ Safe to commit to Git (encrypted)

---

## 📂 Generated Data Storage

### 1. **Generated Test Files**
**Location:** `/output/test_cases/GeneratedTests/`

**What's stored:**
```
GeneratedTests/
├── Nvidia_test3.cs          # Individual test file
├── Nvidia_test4.cs
├── MedJourney_Login.cs
├── GeneratedTests.csproj    # .NET project file
└── ...
```

**When created:**
- When you generate a test via the UI
- AI creates a C# file here

**File format:** C# NUnit test class

**Example filename:** `{TestName}.cs`

---

### 2. **Test Results**
**Location:** `/output/test_cases/GeneratedTests/TestResults/`

**What's stored:**
```
TestResults/
├── Nvidia_test3_Report.html     # ⭐ HTML test report
├── Nvidia_test3_Log.html        # ⭐ Execution log
├── screenshots/
│   ├── Nvidia_test3_step1.png   # Screenshots from test
│   ├── Nvidia_test3_step2.png
│   └── ...
└── TestResults.trx              # XML test results
```

**When created:**
- After each test execution
- Generated automatically

**Contains:**
- ✅ Test pass/fail status
- ✅ Execution time
- ✅ Screenshots at each step
- ✅ Detailed logs with timestamps
- ✅ Error messages (if failed)

---

### 3. **Compiled Test Binaries**
**Location:** `/output/test_cases/GeneratedTests/bin/`

**What's stored:**
```
bin/
└── Debug/
    └── net7.0/              # Or your .NET version
        ├── GeneratedTests.dll
        └── ...
```

**When created:**
- During `dotnet build` command
- Automatically when running tests

**Purpose:**
- Compiled .NET assemblies
- Ready to execute

---

## 🔍 Where Specific Data is Stored

### **Test Case History**
**Storage:** In-memory (backend server)
**API:** `GET http://localhost:8000/api/test-history`

**Persisted?** ❌ No - Lost when backend restarts

**What it tracks:**
```json
{
  "history": [
    {
      "name": "Nvidia_test3",
      "url": "https://build.nvidia.com",
      "description": "Login test",
      "file_path": "/output/test_cases/GeneratedTests/Nvidia_test3.cs",
      "timestamp": "2026-01-08 16:30:45"
    }
  ]
}
```

---

### **Execution Results**
**Storage:** Database/Memory + HTML reports
**Location:** `/output/test_cases/GeneratedTests/TestResults/`

**Files created per test:**
1. `{TestName}_Report.html` - Visual HTML report
2. `{TestName}_Log.html` - Detailed execution log
3. `screenshots/{TestName}_*.png` - Screenshots
4. `TestResults.trx` - XML result file (NUnit format)

---

### **Screenshots**
**Location:** `/output/test_cases/GeneratedTests/TestResults/screenshots/`

**Naming convention:**
```
initial_page_{TestName}_{timestamp}.png
step_1_{TestName}_{timestamp}.png
step_2_{TestName}_{timestamp}.png
final_result_{TestName}_{timestamp}.png
```

**When created:**
- Automatically during test execution
- At each step where `capture_screenshots: true`

---

### **Logs**
**Location:** `/output/test_cases/GeneratedTests/TestResults/`

**Types:**
1. **HTML Logs:** `{TestName}_Log.html`
   - Formatted, color-coded
   - Timestamps for each action
   - INFO/WARNING/ERROR levels

2. **Server Logs:** `/startup_logs/backend.log`
   - Backend server output
   - API requests
   - Errors and warnings

---

## 💾 Data Persistence

### **What is Persisted (Saved to Disk)?**
✅ Generated test files (`.cs`)
✅ Test results (HTML reports, screenshots)
✅ Configuration files (`settings.json`, `.env`)
✅ Encrypted credentials
✅ Compiled binaries

### **What is NOT Persisted (Lost on Restart)?**
❌ Test case history (in-memory only)
❌ Server state
❌ WebSocket connections
❌ Active test runs

---

## 📥 What Happens When You Download/Clone?

When you clone or download this project, you get:

### **Included:**
✅ Application code
✅ Configuration templates
✅ Sample tests (if any)
✅ .gitignore (protects secrets)

### **NOT Included (You must add):**
❌ API keys (`.env` file) - You need to create this
❌ Your generated tests - These are generated when you use it
❌ Test results - Created when tests run
❌ `node_modules/` - Run `npm install`
❌ `venv/` - Run `python -m venv venv`

---

## 🔒 Security & .gitignore

### **Protected from Git (NOT committed):**
```gitignore
.env                    # API keys
venv/                   # Python virtual environment
node_modules/           # Node packages
__pycache__/           # Python cache
*.pyc                   # Compiled Python
.pids/                  # Process IDs
startup_logs/          # Runtime logs
output/test_cases/GeneratedTests/bin/   # Compiled binaries
output/test_cases/GeneratedTests/obj/   # Build objects
TestResults/           # Test results (optional)
```

### **Committed to Git (SAFE):**
```
config/settings.json                    # No secrets
credentials/encrypted_credentials.json  # Encrypted (safe)
*.py                                    # Source code
react-frontend/src/                     # Frontend code
README.md, *.md                        # Documentation
```

---

## 🗑️ Cleaning Up Old Data

### **To Clean Test Results:**
```bash
rm -rf output/test_cases/GeneratedTests/TestResults/*
```

### **To Clean Generated Tests:**
```bash
rm -rf output/test_cases/GeneratedTests/*.cs
```

### **To Clean Build Artifacts:**
```bash
cd output/test_cases/GeneratedTests
dotnet clean
```

### **To Clean Everything:**
```bash
# Careful! This removes all generated data
rm -rf output/test_cases/GeneratedTests/TestResults/*
rm -rf output/test_cases/GeneratedTests/bin/
rm -rf output/test_cases/GeneratedTests/obj/
rm -rf output/test_cases/GeneratedTests/*.cs
```

---

## 📊 Backup Recommendations

### **What to Backup:**
1. ✅ **Generated test files:** `output/test_cases/GeneratedTests/*.cs`
2. ✅ **Configuration:** `config/settings.json`
3. ✅ **API keys:** `.env` (backup securely!)
4. ⚠️ **Test results** (optional): `TestResults/` if you want history

### **Backup Script:**
```bash
#!/bin/bash
BACKUP_DIR="backup_$(date +%Y%m%d_%H%M%S)"
mkdir -p "$BACKUP_DIR"

# Backup generated tests
cp -r output/test_cases/GeneratedTests/*.cs "$BACKUP_DIR/" 2>/dev/null

# Backup config
cp config/settings.json "$BACKUP_DIR/"

# Backup .env (securely!)
cp .env "$BACKUP_DIR/.env.backup"

echo "Backup created in $BACKUP_DIR"
```

---

## 🔄 Moving to Another Machine

### **What to Copy:**
1. Entire project folder
2. Create new `.env` with your API key
3. Run setup:
```bash
# Install Python dependencies
python -m venv venv
source venv/bin/activate
pip install -r requirements.txt

# Install frontend dependencies
cd react-frontend
npm install
cd ..

# Start servers
./start_all.sh
```

### **What NOT to Copy:**
- `venv/` - Recreate on new machine
- `node_modules/` - Run `npm install`
- `.pids/` - Runtime files
- `bin/`, `obj/` - Rebuild with `dotnet build`

---

## 📍 Quick Reference

| What? | Where? | Type |
|-------|--------|------|
| **API Keys** | `.env` | Secret |
| **Browser Settings** | `config/settings.json` | Config |
| **Generated Tests** | `output/test_cases/GeneratedTests/*.cs` | Code |
| **Test Results** | `TestResults/*.html` | Reports |
| **Screenshots** | `TestResults/screenshots/*.png` | Images |
| **Logs** | `TestResults/*_Log.html` | HTML |
| **Credentials** | `credentials/encrypted_credentials.json` | Encrypted |
| **Backend Code** | `*.py` | Code |
| **Frontend Code** | `react-frontend/src/` | Code |

---

## 💡 Best Practices

1. **Never commit `.env`** - Keep API keys secret
2. **Backup generated tests** - You worked hard on them!
3. **Clean old test results** - They can take up space
4. **Version control test files** - Commit `.cs` files to Git
5. **Document test changes** - Use meaningful commit messages
6. **Secure credentials** - Use encrypted storage
7. **Regular backups** - Especially before major changes

---

**That's everything! All your configurations, generated tests, and results are stored in these locations.** 📁
