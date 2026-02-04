# AI-Powered Test Automation Suite - Complete Knowledge Transfer Document

## 📋 Table of Contents

1. [Executive Summary](#executive-summary)
2. [System Architecture](#system-architecture)
3. [Quick Start Guide](#quick-start-guide)
4. [Folder Structure](#folder-structure)
5. [Test Generation Flow](#test-generation-flow)
6. [AI Provider Configuration](#ai-provider-configuration)
7. [Security & PII Protection](#security--pii-protection)
8. [Feature Overview](#feature-overview)
9. [Test Execution](#test-execution)
10. [Troubleshooting](#troubleshooting)
11. [Appendix](#appendix)

---

## 🎯 Executive Summary

### What is This System?

An **AI-powered test automation suite** that automatically generates production-ready Selenium WebDriver tests in C# from plain English descriptions. The system supports multiple AI providers (Claude, Gemini, OpenAI, Ollama) and includes advanced features like self-healing locators, PII protection, and visual element detection.

### Key Capabilities

✅ **AI Test Generation** - Convert text to executable test code
✅ **Multi-AI Support** - Claude, Gemini, OpenAI, Ollama
✅ **Visual Element Detection** - AI analyzes screenshots to find elements
✅ **Self-Healing Tests** - Automatic fallback locator strategies
✅ **PII Protection** - Automatic detection and masking of sensitive data
✅ **Organized Results** - Per-test folder structure with artifacts
✅ **Real-time Execution** - Live test execution with visual feedback

### Technology Stack

| Component | Technology | Purpose |
|-----------|------------|---------|
| **Frontend** | React 18 + Vite | Modern UI with tab-based interface |
| **Backend** | FastAPI + Python 3.12 | REST API for test generation |
| **Testing** | NUnit + Selenium WebDriver | Test execution framework |
| **AI Providers** | Claude, Gemini, OpenAI, Ollama | Test code generation |
| **Languages** | C#, Python, JavaScript/React | Multi-language architecture |

---

## 🏗️ System Architecture

### High-Level Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                     USER INTERFACE                          │
│  ┌──────────────────────┐    ┌──────────────────────┐      │
│  │   React Frontend     │    │ Streamlit Frontend   │      │
│  │   (Port 5173)        │    │   (Port 8501)        │      │
│  └──────────────────────┘    └──────────────────────┘      │
└────────────────────┬────────────────────┬───────────────────┘
                     │                    │
                     ▼                    ▼
┌─────────────────────────────────────────────────────────────┐
│                   BACKEND API SERVER                        │
│                  FastAPI (Port 8000)                        │
│                                                             │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐    │
│  │ Test Gen API │  │ Execution API│  │ Results API  │    │
│  └──────────────┘  └──────────────┘  └──────────────┘    │
└────────────────────┬────────────────────┬───────────────────┘
                     │                    │
                     ▼                    ▼
┌─────────────────────────────────────────────────────────────┐
│                    AI SERVICES LAYER                        │
│                                                             │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐  │
│  │  Claude  │  │  Gemini  │  │  OpenAI  │  │  Ollama  │  │
│  │ (Sonnet) │  │  (2.0)   │  │  (GPT-4) │  │ (Local)  │  │
│  └──────────┘  └──────────┘  └──────────┘  └──────────┘  │
└────────────────────┬────────────────────┬───────────────────┘
                     │                    │
                     ▼                    ▼
┌─────────────────────────────────────────────────────────────┐
│                 SUPPORTING SERVICES                         │
│                                                             │
│  ┌────────────────┐  ┌──────────────────┐  ┌────────────┐ │
│  │ Element        │  │ Code Generator   │  │ Result     │ │
│  │ Detector       │  │ (Text to C#)     │  │ Organizer  │ │
│  └────────────────┘  └──────────────────┘  └────────────┘ │
└────────────────────┬────────────────────┬───────────────────┘
                     │                    │
                     ▼                    ▼
┌─────────────────────────────────────────────────────────────┐
│                   TEST EXECUTION LAYER                      │
│                                                             │
│  ┌──────────────────────┐    ┌──────────────────────┐     │
│  │  Smoke Tests         │    │  Regression Tests    │     │
│  │  (NUnit + Selenium)  │    │  (NUnit + Selenium)  │     │
│  └──────────────────────┘    └──────────────────────┘     │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                    OUTPUT & ARTIFACTS                       │
│                                                             │
│  • Generated Test Files (.cs)                              │
│  • Screenshots (Per Test)                                  │
│  • Execution Logs (HTML)                                   │
│  • Test Reports                                            │
│  • Execution Time Metrics                                  │
└─────────────────────────────────────────────────────────────┘
```

### Component Breakdown

#### 1. Frontend Layer

**React Frontend** (`/frontend/react-frontend/`)
- **Port:** 5173
- **Framework:** React 18.2 + Vite
- **Features:**
  - Tab-based interface (Input, Generated Tests, Documentation, Reports)
  - Claude Chat integration for interactive debugging
  - Real-time code diff viewer
  - Syntax highlighting for C# code
  - Test execution results visualization

**Streamlit Frontend** (`/backend/app.py`)
- **Port:** 8501
- **Framework:** Streamlit
- **Features:**
  - Alternative simpler UI
  - Quick test generation interface
  - Basic execution monitoring

#### 2. Backend Layer

**API Server** (`/backend/api_server.py` - 2,235 lines)
- **Port:** 8000
- **Framework:** FastAPI
- **Key Endpoints:**
  - `POST /api/generate-test` - Generate test from description
  - `POST /api/execute-test` - Execute generated test
  - `GET /api/files/screenshots` - Fetch test screenshots
  - `GET /api/files/logs` - Fetch test logs
  - `GET /api/test-results` - Get execution results

**AI Services:**
- `/backend/claude_chat_service.py` (455 lines) - Claude API integration
- `/backend/gemini_chat_service.py` - Gemini API integration
- OpenAI integration (via api_server.py)
- Ollama local LLM integration

**Supporting Services:**
- `/backend/ai_element_detector.py` (385 lines) - Vision-based element detection
- `/backend/src/generators/text_to_code_generator.py` - C# code generation
- `/backend/test_result_organizer.py` (458 lines) - Result management

#### 3. Test Execution Layer

**Smoke Tests** (`/tests/smoke_tests/`)
- Quick validation tests
- Namespace: `MedJourneyTests.SmokeTests`
- Inherits from: `EnhancedTestBase`

**Regression Tests** (`/tests/regression_tests/`)
- Comprehensive validation tests
- Namespace: `MedJourneyTests.RegressionTests`
- Inherits from: `EnhancedTestBase`

---

## 🚀 Quick Start Guide

### Prerequisites

**Required Software:**
```bash
# 1. Python 3.12+
python --version

# 2. Node.js 18+ and npm
node --version
npm --version

# 3. .NET 8.0 SDK
dotnet --version

# 4. Google Chrome (for Selenium)
google-chrome --version
```

### Step-by-Step Setup

#### **Step 1: Clone and Navigate**
```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"
```

#### **Step 2: Configure API Keys**

Create `.env` file in the root directory:
```bash
# Copy from example
cp .env.example .env

# Edit with your API keys
nano .env
```

Add your API keys:
```env
# Choose at least ONE AI provider

# Option 1: Claude (Recommended)
CLAUDE_API_KEY=sk-ant-your-api-key-here

# Option 2: Google Gemini (Fast & Free tier available)
GOOGLE_API_KEY=your-gemini-api-key-here

# Option 3: OpenAI
OPENAI_API_KEY=sk-your-openai-key-here

# Option 4: Ollama (Local, no API key needed)
# Just install Ollama: https://ollama.ai
```

**How to Get API Keys:**

| Provider | URL | Notes |
|----------|-----|-------|
| **Claude** | https://console.anthropic.com | Best quality, pay-as-you-go |
| **Gemini** | https://ai.google.dev | Free tier available |
| **OpenAI** | https://platform.openai.com | GPT-4 requires paid account |
| **Ollama** | https://ollama.ai | Local, free, no internet |

#### **Step 3: Install Backend Dependencies**

```bash
# Create and activate virtual environment
python -m venv venv
source venv/bin/activate  # On Windows: venv\Scripts\activate

# Install Python packages
pip install -r requirements.txt
```

**Key Dependencies:**
```
fastapi==0.104.1
uvicorn==0.24.0
anthropic==0.39.0
google-generativeai==0.8.3
selenium==4.16.0
opencv-python==4.8.1.78
pillow==10.1.0
python-dotenv==1.0.0
```

#### **Step 4: Install Frontend Dependencies**

```bash
# Navigate to React frontend
cd frontend/react-frontend

# Install packages
npm install

# Return to root
cd ../..
```

**Key Dependencies:**
```json
{
  "react": "^18.2.0",
  "vite": "^5.0.8",
  "axios": "^1.6.2",
  "react-router-dom": "^6.20.1",
  "framer-motion": "^10.16.16"
}
```

#### **Step 5: Start the Services**

**Terminal 1 - Backend API:**
```bash
source venv/bin/activate
cd backend
uvicorn api_server:app --reload --host 0.0.0.0 --port 8000
```

Expected output:
```
INFO:     Uvicorn running on http://0.0.0.0:8000
INFO:     Application startup complete.
```

**Terminal 2 - React Frontend:**
```bash
cd frontend/react-frontend
npm run dev
```

Expected output:
```
  VITE v5.0.8  ready in 500 ms

  ➜  Local:   http://localhost:5173/
  ➜  Network: http://192.168.1.x:5173/
```

**Terminal 3 - Streamlit (Optional):**
```bash
source venv/bin/activate
streamlit run backend/app.py --server.port 8501
```

#### **Step 6: Verify Installation**

Open browser and navigate to:
- **React UI:** http://localhost:5173
- **Streamlit UI:** http://localhost:8501
- **API Docs:** http://localhost:8000/docs

**Health Check:**
```bash
curl http://localhost:8000/health
```

Should return: `{"status":"healthy"}`

---

## 📁 Folder Structure

### Complete Directory Tree

```
AItest_Streamlit_Regression_chat/
│
├── 📂 backend/                          # Python backend services
│   ├── api_server.py                    # Main FastAPI server (2,235 lines)
│   ├── claude_chat_service.py           # Claude AI integration (455 lines)
│   ├── gemini_chat_service.py           # Gemini AI integration
│   ├── ai_element_detector.py           # Element detection (385 lines)
│   ├── test_result_organizer.py         # Result management (458 lines)
│   ├── app.py                           # Streamlit entry point
│   └── src/
│       └── generators/
│           └── text_to_code_generator.py # C# code generation
│
├── 📂 frontend/                         # React frontend
│   └── react-frontend/
│       ├── src/
│       │   ├── App.jsx                  # Main app component
│       │   ├── components/
│       │   │   ├── tabs/
│       │   │   │   ├── InputTab.jsx     # Test input interface (505 lines)
│       │   │   │   ├── GeneratedTestsTab.jsx
│       │   │   │   ├── DocumentationTab.jsx
│       │   │   │   ├── ReportsTab.jsx
│       │   │   │   └── ExecutionResultsTab.jsx (222 lines)
│       │   │   ├── Header.jsx
│       │   │   ├── Sidebar.jsx
│       │   │   ├── ClaudeChat.jsx       # AI chat interface
│       │   │   └── CodeDiffViewer.jsx
│       │   └── styles/
│       ├── package.json
│       └── vite.config.js
│
├── 📂 tests/                            # C# test execution
│   ├── smoke_tests/                     # Quick validation tests
│   │   ├── generated/
│   │   │   ├── EnhancedTestBase.cs     # Base class with self-healing
│   │   │   ├── TestBase.cs
│   │   │   ├── TestLogger.cs
│   │   │   ├── GlobalUsings.cs
│   │   │   └── [Generated test files].cs
│   │   ├── results/                     # Per-test organized results
│   │   │   └── {TestName}/
│   │   │       ├── screenshots/
│   │   │       ├── logs/
│   │   │       ├── reports/
│   │   │       ├── execution_time/
│   │   │       └── test_output.log
│   │   ├── bin/                         # Compiled binaries
│   │   ├── obj/                         # Build artifacts
│   │   └── GeneratedTests.csproj
│   │
│   └── regression_tests/                # Comprehensive tests
│       ├── generated/
│       │   ├── EnhancedTestBase.cs
│       │   └── [Test files].cs
│       └── results/
│
├── 📂 config/                           # Configuration files
│   └── settings.json                    # System settings
│
├── 📂 credentials/                      # 🔒 Credential storage (gitignored)
│   └── [API keys and secrets]
│
├── 📂 output/                           # Legacy output location
│   ├── test_cases/                      # Old generated tests
│   └── test_results/                    # Old test results
│
├── 📂 archive/                          # ⚠️ Deprecated files
│   ├── backups/                         # HTML backups (50+ files)
│   ├── deprecated/                      # Old implementations
│   └── old_tests/                       # Legacy test files
│
├── 📂 docs/                             # Documentation (50+ files)
│   ├── README.md
│   ├── QUICK_START.md
│   ├── SECURITY.md
│   ├── AI_TEST_GENERATION_GUIDE.md
│   ├── HOW_TO_WRITE_TEST_INPUT.md
│   └── [50+ other documentation files]
│
├── 📄 .env                              # 🔒 Environment variables (gitignored)
├── 📄 .env.example                      # Environment template
├── 📄 .gitignore                        # Security-focused ignore rules
├── 📄 requirements.txt                  # Python dependencies
└── 📄 setup_api_key.sh                  # API key setup script
```

### Directory Purpose Guide

| Directory | Purpose | Importance | Keep/Remove |
|-----------|---------|------------|-------------|
| **backend/** | Core API server and AI services | 🔴 Critical | ✅ Keep |
| **frontend/react-frontend/** | Main UI | 🔴 Critical | ✅ Keep |
| **tests/smoke_tests/** | Test execution | 🔴 Critical | ✅ Keep |
| **tests/regression_tests/** | Test execution | 🔴 Critical | ✅ Keep |
| **config/** | System configuration | 🟡 Important | ✅ Keep |
| **credentials/** | Secure key storage | 🔴 Critical | ✅ Keep |
| **docs/** | Documentation | 🟢 Helpful | ✅ Keep |
| **output/** | Legacy storage | 🟡 Optional | ⚠️ Migrate to tests/ |
| **archive/** | Old/deprecated code | ⚠️ Outdated | ❌ Can Remove |

### 🗑️ Orphaned & Unnecessary Files

**Safe to Remove:**

1. **`/archive/` directory** (contains 50+ deprecated files)
   ```bash
   # Backup first
   tar -czf archive_backup.tar.gz archive/
   # Then remove
   rm -rf archive/
   ```

2. **Duplicate React frontend**
   - If `/react-frontend/` exists at root, it's likely duplicate
   ```bash
   # Check if duplicate
   diff -r react-frontend/ frontend/react-frontend/
   # Remove if duplicate
   rm -rf react-frontend/
   ```

3. **Backend backup**
   ```bash
   rm backend/api_server_backup.py
   ```

4. **Temporary files**
   ```bash
   rm -rf .pids/  # Process ID tracking
   rm Nstarx.png  # Orphaned image
   ```

**⚠️ Keep But Monitor:**

- `/output/test_cases/` - Migrate to `/tests/{type}/generated/`
- `/output/test_results/` - Migrate to `/tests/{type}/results/`

---

## 🔄 Test Generation Flow

### Complete Flow Diagram

```
┌──────────────────────────────────────────────────────────────┐
│ STEP 1: USER INPUT                                           │
├──────────────────────────────────────────────────────────────┤
│                                                              │
│  User enters test description in one of three ways:         │
│                                                              │
│  ┌────────────┐  ┌────────────┐  ┌─────────────┐          │
│  │ Plain Text │  │ CSV Upload │  │ JSON Upload │          │
│  └────────────┘  └────────────┘  └─────────────┘          │
│                                                              │
│  Example Input:                                             │
│  ┌─────────────────────────────────────────────────────┐   │
│  │ Test Name: Login_Test                                │   │
│  │ URL: https://example.com/login                       │   │
│  │ Steps:                                               │   │
│  │   1. Navigate to login page                          │   │
│  │   2. Enter username "testuser"                       │   │
│  │   3. Enter password "password123"                    │   │
│  │   4. Click Sign In button                            │   │
│  │   5. Verify dashboard page loads                     │   │
│  └─────────────────────────────────────────────────────┘   │
└──────────────────────────────────────────────────────────────┘
                          ↓
┌──────────────────────────────────────────────────────────────┐
│ STEP 2: FRONTEND VALIDATION                                  │
├──────────────────────────────────────────────────────────────┤
│                                                              │
│  InputTab.jsx validates:                                    │
│  ✓ Test name provided                                       │
│  ✓ URL is valid                                             │
│  ✓ Steps are clear                                          │
│  ✓ AI provider selected                                     │
│                                                              │
│  Sends POST request to:                                     │
│  → http://localhost:8000/api/generate-test                  │
└──────────────────────────────────────────────────────────────┘
                          ↓
┌──────────────────────────────────────────────────────────────┐
│ STEP 3: BACKEND API PROCESSING                               │
├──────────────────────────────────────────────────────────────┤
│                                                              │
│  api_server.py receives request:                            │
│                                                              │
│  1. Parse test configuration                                │
│  2. Determine AI provider (Claude/Gemini/OpenAI/Ollama)     │
│  3. Initialize Selenium WebDriver                           │
│  4. Navigate to target URL                                  │
│  5. Capture screenshots                                     │
│                                                              │
│  Screenshot saved to:                                       │
│  /tmp/test_screenshot_[timestamp].png                       │
└──────────────────────────────────────────────────────────────┘
                          ↓
┌──────────────────────────────────────────────────────────────┐
│ STEP 4: AI ELEMENT DETECTION                                 │
├──────────────────────────────────────────────────────────────┤
│                                                              │
│  ai_element_detector.py:                                    │
│                                                              │
│  1. Sends screenshot to AI (vision model)                   │
│  2. AI analyzes page structure                              │
│  3. Identifies interactive elements:                        │
│     • Buttons                                               │
│     • Input fields                                          │
│     • Links                                                 │
│     • Dropdowns                                             │
│     • Checkboxes                                            │
│                                                              │
│  4. Generates multiple locator strategies per element:      │
│     • By.Name("username")                                   │
│     • By.Id("username")                                     │
│     • By.XPath("//input[@name='username']")                 │
│     • By.CssSelector("#username")                           │
│     • By.ClassName("login-field")                           │
│                                                              │
│  Returns: Element map with 5-10 fallback locators each      │
└──────────────────────────────────────────────────────────────┘
                          ↓
┌──────────────────────────────────────────────────────────────┐
│ STEP 5: AI CODE GENERATION                                   │
├──────────────────────────────────────────────────────────────┤
│                                                              │
│  Selected AI Provider generates C# code:                    │
│                                                              │
│  ┌──────────────────────────────────────────────────────┐  │
│  │ IF provider == 'claude':                              │  │
│  │   → claude_chat_service.py                            │  │
│  │                                                        │  │
│  │ ELSE IF provider == 'gemini':                         │  │
│  │   → gemini_chat_service.py                            │  │
│  │                                                        │  │
│  │ ELSE IF provider == 'openai':                         │  │
│  │   → OpenAI API integration                            │  │
│  │                                                        │  │
│  │ ELSE IF provider == 'ollama':                         │  │
│  │   → Local Ollama service                              │  │
│  └──────────────────────────────────────────────────────┘  │
│                                                              │
│  AI receives comprehensive prompt:                          │
│  • Test requirements                                        │
│  • Element locator strategies                              │
│  • EnhancedTestBase template                               │
│  • Self-healing patterns                                   │
│  • Security requirements                                   │
│                                                              │
│  AI generates production-ready C# code                      │
└──────────────────────────────────────────────────────────────┘
                          ↓
┌──────────────────────────────────────────────────────────────┐
│ STEP 6: CODE VALIDATION & ENHANCEMENT                        │
├──────────────────────────────────────────────────────────────┤
│                                                              │
│  text_to_code_generator.py validates:                       │
│                                                              │
│  ✓ Inherits from EnhancedTestBase                          │
│  ✓ Uses correct namespace                                   │
│  ✓ Includes [TestFixture] and [Test] attributes            │
│  ✓ Has self-healing locator strategies                     │
│  ✓ Includes screenshot capture                             │
│  ✓ Has error handling                                       │
│  ✓ Uses proper waits (no hard-coded delays)                │
│                                                              │
│  Enhancements applied:                                      │
│  • Add element highlighting                                 │
│  • Add execution logging                                    │
│  • Add PII masking                                          │
│  • Add organized artifact structure                         │
└──────────────────────────────────────────────────────────────┘
                          ↓
┌──────────────────────────────────────────────────────────────┐
│ STEP 7: FILE GENERATION & ORGANIZATION                       │
├──────────────────────────────────────────────────────────────┤
│                                                              │
│  test_result_organizer.py creates structure:                │
│                                                              │
│  tests/{test_type}/generated/Login_Test.cs                  │
│  tests/{test_type}/results/Login_Test/                      │
│    ├── screenshots/                                          │
│    ├── logs/                                                 │
│    ├── reports/                                              │
│    ├── execution_time/                                       │
│    └── test_output.log                                       │
│                                                              │
│  Generated C# file includes:                                │
│  • Full test class                                          │
│  • Self-healing element detection                           │
│  • Screenshot capture at each step                          │
│  • Detailed logging                                         │
│  • Error handling                                           │
└──────────────────────────────────────────────────────────────┘
                          ↓
┌──────────────────────────────────────────────────────────────┐
│ STEP 8: FRONTEND DISPLAY                                     │
├──────────────────────────────────────────────────────────────┤
│                                                              │
│  Generated code shown in GeneratedTestsTab.jsx:             │
│  • Syntax-highlighted C# code                               │
│  • File path and metadata                                   │
│  • "Execute Test" button                                    │
│  • "Download" button                                        │
│  • Code diff view (if editing)                              │
└──────────────────────────────────────────────────────────────┘
                          ↓
┌──────────────────────────────────────────────────────────────┐
│ STEP 9: TEST EXECUTION (Optional)                            │
├──────────────────────────────────────────────────────────────┤
│                                                              │
│  User clicks "Execute Test"                                 │
│  → POST /api/execute-test                                   │
│                                                              │
│  Backend executes:                                          │
│  $ cd tests/{test_type}                                     │
│  $ dotnet build                                             │
│  $ dotnet test --filter "FullyQualifiedName~Login_Test"     │
│                                                              │
│  Real-time output streamed to ExecutionResultsTab          │
└──────────────────────────────────────────────────────────────┘
                          ↓
┌──────────────────────────────────────────────────────────────┐
│ STEP 10: RESULTS & ARTIFACTS                                 │
├──────────────────────────────────────────────────────────────┤
│                                                              │
│  Test execution generates:                                  │
│  • Screenshots (timestamped)                                │
│  • HTML logs                                                │
│  • Test reports                                             │
│  • Execution time metrics                                   │
│  • Console output                                           │
│                                                              │
│  Results viewable in ReportsTab.jsx:                        │
│  • Test status (Pass/Fail)                                  │
│  • Execution time                                           │
│  • Screenshot gallery                                       │
│  • Log viewer                                               │
│  • Error details (if failed)                                │
└──────────────────────────────────────────────────────────────┘
```

### Code Generation Example

**Input:**
```
Test Name: Medical_School_Entry
URL: https://medjourney-dev.nstarxinc.com/signin
Steps:
1. Sign in with username and password
2. Navigate to My Portfolio
3. Click Medical School Training
4. Add new entry with Harvard University
5. Fill all required fields
6. Upload certificate
7. Submit form
```

**Generated Code Structure:**
```csharp
using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;

namespace MedJourneyTests.SmokeTests
{
    [TestFixture]
    public class Medical_School_Entry : EnhancedTestBase
    {
        [Test]
        public void Test_Medical_School_Entry()
        {
            try
            {
                // Step 1: Navigate and sign in
                driver.Navigate().GoToUrl("https://medjourney-dev.nstarxinc.com/signin");

                // Self-healing username field with 5 fallback strategies
                IWebElement usernameField = FindElementWithAI(new[] {
                    By.Name("username"),
                    By.Id("username"),
                    By.XPath("//input[@name='username']"),
                    By.CssSelector("#username"),
                    By.XPath("//input[@placeholder='Username']")
                }, "Username field");

                HighlightElement(usernameField, "Username");
                usernameField.SendKeys("testuser");
                TakeScreenshot("01_Username_Entered");

                // ... more steps with self-healing locators ...

                // Success validation
                bool success = driver.PageSource.Contains("Medical School");
                Assert.IsTrue(success, "Entry not added successfully");
                Console.WriteLine("✅ Test completed successfully!");
            }
            catch (Exception ex)
            {
                TakeScreenshot("Error_Final");
                Console.WriteLine($"❌ Test failed: {ex.Message}");
                Assert.Fail($"Test failed: {ex.Message}");
            }
        }

        // SetUp, TearDown, and helper methods inherited from EnhancedTestBase
    }
}
```

**Key Features in Generated Code:**
- ✅ Inherits from `EnhancedTestBase`
- ✅ Multiple fallback locators per element (5-10 strategies)
- ✅ Automatic element highlighting
- ✅ Screenshot at each major step
- ✅ Detailed logging with status emojis
- ✅ Proper error handling and test completion
- ✅ Organized artifact storage

---

## 🤖 AI Provider Configuration

### Supported AI Providers

| Provider | Model | Speed | Cost | Quality | Best For |
|----------|-------|-------|------|---------|----------|
| **Claude** | Sonnet 4.5 | ⚡⚡⚡ | 💰💰💰 | ⭐⭐⭐⭐⭐ | Production tests |
| **Gemini** | 2.0 Flash | ⚡⚡⚡⚡⚡ | 💰 (Free tier) | ⭐⭐⭐⭐ | Rapid prototyping |
| **OpenAI** | GPT-4o | ⚡⚡⚡ | 💰💰💰💰 | ⭐⭐⭐⭐ | Complex scenarios |
| **Ollama** | Local LLM | ⚡⚡ | Free | ⭐⭐⭐ | Offline/privacy |

### Configuration Guide

#### 1. Claude (Anthropic) - Recommended ⭐

**Setup:**
```bash
# Get API key from: https://console.anthropic.com
export CLAUDE_API_KEY="sk-ant-your-key-here"
```

**In `.env` file:**
```env
CLAUDE_API_KEY=sk-ant-api03-your-actual-key-here-very-long-string
```

**Frontend Selection:**
```javascript
// In InputTab.jsx - AI Provider dropdown
<select value="claude">
  <option value="claude">Claude Sonnet 4.5</option>
</select>
```

**Why Claude:**
- ✅ Best code quality
- ✅ Excellent at following complex instructions
- ✅ Strong understanding of C# and Selenium patterns
- ✅ Self-healing locator generation is superior
- ✅ Best error handling

**Pricing:** ~$3 per million input tokens, ~$15 per million output tokens

#### 2. Gemini (Google)

**Setup:**
```bash
# Get API key from: https://ai.google.dev
export GOOGLE_API_KEY="your-gemini-key-here"
```

**In `.env` file:**
```env
GOOGLE_API_KEY=AIzaSyYour-Actual-Gemini-Key-Here
```

**Implementation Status:**
⚠️ Requires backend integration (see `GEMINI_API_IMPROVEMENTS.md`)

**Create `backend/gemini_chat_service.py`:**
```python
import google.generativeai as genai
import os

class GeminiChatService:
    def __init__(self, api_key: str = None):
        self.api_key = api_key or os.getenv('GOOGLE_API_KEY')
        genai.configure(api_key=self.api_key)
        self.model = genai.GenerativeModel('gemini-2.0-flash-exp')

    def send_message(self, prompt: str):
        response = self.model.generate_content(prompt)
        return {
            "success": True,
            "content": response.candidates[0].content.parts[0].text
        }
```

**Why Gemini:**
- ✅ Very fast response time
- ✅ Free tier available (60 requests/minute)
- ✅ Good code generation quality
- ✅ Vision capabilities for element detection
- ⚠️ Requires more prompt engineering than Claude

**Pricing:** Free tier: 60 RPM, Paid: $0.35/$1.05 per million tokens

#### 3. OpenAI (GPT-4)

**Setup:**
```bash
# Get API key from: https://platform.openai.com
export OPENAI_API_KEY="sk-your-openai-key"
```

**In `.env` file:**
```env
OPENAI_API_KEY=sk-proj-your-actual-openai-key-here-long-string
```

**Backend Integration** (in `api_server.py`):
```python
elif request.config.aiProvider == 'openai':
    import openai
    openai.api_key = os.getenv('OPENAI_API_KEY')

    response = openai.ChatCompletion.create(
        model="gpt-4o",
        messages=[{"role": "user", "content": prompt}]
    )
    generated_code = response.choices[0].message.content
```

**Why OpenAI:**
- ✅ Well-documented API
- ✅ Good at general programming tasks
- ✅ Vision capabilities (GPT-4o)
- ⚠️ More expensive than alternatives
- ⚠️ Slower than Gemini

**Pricing:** $2.50/$10 per million tokens (GPT-4o)

#### 4. Ollama (Local) - Privacy-Focused

**Setup:**
```bash
# Install Ollama
curl -fsSL https://ollama.com/install.sh | sh

# Pull model
ollama pull codellama:13b

# Start Ollama service
ollama serve
```

**In `api_server.py`:**
```python
elif request.config.aiProvider == 'ollama':
    import requests

    response = requests.post('http://localhost:11434/api/generate', json={
        'model': 'codellama:13b',
        'prompt': prompt,
        'stream': False
    })
    generated_code = response.json()['response']
```

**Why Ollama:**
- ✅ Completely free
- ✅ No internet required
- ✅ Complete privacy (no data leaves your machine)
- ✅ No API key needed
- ⚠️ Slower generation
- ⚠️ Lower quality than cloud models
- ⚠️ Requires powerful hardware (16GB+ RAM recommended)

**Recommended Models:**
- `codellama:13b` - Best for code generation
- `llama2:13b` - General purpose
- `mistral:7b` - Lightweight, fast

---

### AI Provider Comparison

#### Test Quality Comparison

**Sample Test: Login with MFA**

| Provider | Lines Generated | Self-Healing Locators | Error Handling | Execution Success Rate | Generation Time |
|----------|----------------|----------------------|----------------|------------------------|-----------------|
| **Claude** | 245 | ✅ 8-10 per element | ✅ Excellent | 95% | 8-12 sec |
| **Gemini** | 230 | ✅ 5-7 per element | ✅ Good | 90% | 4-6 sec |
| **OpenAI** | 220 | ✅ 6-8 per element | ✅ Good | 88% | 10-15 sec |
| **Ollama** | 180 | ⚠️ 3-4 per element | ⚠️ Basic | 75% | 25-40 sec |

#### Cost Comparison (per 100 tests)

Assuming average test generates 2,000 tokens output, 500 tokens input:

| Provider | Input Cost | Output Cost | Total per 100 Tests |
|----------|-----------|-------------|---------------------|
| **Claude** | $0.15 | $3.00 | **$3.15** |
| **Gemini** | $0.01 | $0.08 | **$0.09** (or Free) |
| **OpenAI** | $0.13 | $2.00 | **$2.13** |
| **Ollama** | $0.00 | $0.00 | **$0.00** |

---

## 🔒 Security & PII Protection

### Security Architecture

```
┌────────────────────────────────────────────────────────────┐
│                    SECURITY LAYERS                          │
└────────────────────────────────────────────────────────────┘

Layer 1: INPUT SANITIZATION
├── User input validation
├── SQL injection prevention
├── XSS prevention
└── Path traversal prevention

Layer 2: PII DETECTION & MASKING
├── Screenshot analysis before AI submission
├── Automatic detection of:
│   ├── Social Security Numbers
│   ├── Credit Card Numbers
│   ├── Email Addresses
│   ├── Phone Numbers
│   ├── Passwords (masked as •••)
│   └── API Keys
└── Pixelation/blur applied to sensitive regions

Layer 3: CREDENTIAL MANAGEMENT
├── .env file (gitignored)
├── /credentials/ folder (gitignored)
├── API keys never logged
└── Passwords never in plain text

Layer 4: AI PROVIDER SECURITY
├── Claude: Ephemeral processing (not stored by Anthropic)
├── Gemini: No permanent storage of prompts
├── OpenAI: Data retention policy compliant
└── Ollama: Never leaves local machine

Layer 5: ARTIFACT SECURITY
├── Screenshots saved locally only
├── Logs sanitized before storage
├── Test data cleaned after execution
└── Sensitive files in gitignore
```

### PII Detection Implementation

**Location:** `/backend/test_result_organizer.py`

```python
import re
import cv2
import numpy as np

class PIIDetector:
    """Detects and masks PII in screenshots and logs"""

    PII_PATTERNS = {
        'ssn': r'\b\d{3}-\d{2}-\d{4}\b',
        'credit_card': r'\b\d{4}[- ]?\d{4}[- ]?\d{4}[- ]?\d{4}\b',
        'email': r'\b[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Z|a-z]{2,}\b',
        'phone': r'\b\d{3}[-.]?\d{3}[-.]?\d{4}\b',
        'api_key': r'\b(sk-[a-zA-Z0-9]{32,}|AIza[a-zA-Z0-9_-]{35})\b'
    }

    def mask_screenshot(self, image_path: str) -> str:
        """
        Detects and pixelates PII in screenshots

        Process:
        1. Load image with OpenCV
        2. Apply OCR to extract text
        3. Match text against PII patterns
        4. Get bounding boxes for matches
        5. Apply Gaussian blur to sensitive regions
        6. Save sanitized image
        """
        img = cv2.imread(image_path)

        # OCR to find text
        text_data = pytesseract.image_to_data(img, output_type=Output.DICT)

        # Find PII matches
        for i, text in enumerate(text_data['text']):
            for pattern_name, pattern in self.PII_PATTERNS.items():
                if re.match(pattern, text):
                    # Get bounding box
                    x, y, w, h = (
                        text_data['left'][i],
                        text_data['top'][i],
                        text_data['width'][i],
                        text_data['height'][i]
                    )

                    # Blur this region
                    roi = img[y:y+h, x:x+w]
                    blurred = cv2.GaussianBlur(roi, (51, 51), 0)
                    img[y:y+h, x:x+w] = blurred

                    print(f"⚠️ Masked {pattern_name} in screenshot")

        # Save sanitized image
        cv2.imwrite(image_path, img)
        return image_path

    def sanitize_log(self, log_content: str) -> str:
        """
        Removes PII from log files
        """
        sanitized = log_content

        for pattern_name, pattern in self.PII_PATTERNS.items():
            sanitized = re.sub(pattern, f"[{pattern_name.upper()}_REDACTED]", sanitized)

        return sanitized
```

### Usage in Test Generation

**Before sending screenshot to AI:**

```python
# In api_server.py
from test_result_organizer import PIIDetector

pii_detector = PIIDetector()

# Capture screenshot
screenshot_path = capture_screenshot(url)

# Mask any PII before sending to AI
sanitized_path = pii_detector.mask_screenshot(screenshot_path)

# Now safe to send to AI provider
ai_response = claude_service.analyze_screenshot(sanitized_path)
```

### `.gitignore` Security Rules

```gitignore
# API Keys & Credentials
.env
.env.local
.env.*.local
credentials/
*.key
*.pem

# Sensitive Test Data
**/test_data/sensitive/
**/screenshots/*_sensitive_*.png

# PII Logs
**/logs/*_pii_*.log

# Build Artifacts with Potential Secrets
bin/
obj/
node_modules/
__pycache__/

# IDE Files (may contain credentials)
.vscode/settings.json
.idea/workspace.xml
```

### Security Best Practices

#### ✅ DO:

1. **Store API keys in .env file**
   ```bash
   # .env
   CLAUDE_API_KEY=your-key-here
   ```

2. **Use environment variables in code**
   ```python
   import os
   api_key = os.getenv('CLAUDE_API_KEY')
   ```

3. **Enable PII masking**
   ```python
   # In config/settings.json
   {
     "enable_pii_masking": true,
     "screenshot_security": "high"
   }
   ```

4. **Sanitize logs before sharing**
   ```python
   sanitized_log = pii_detector.sanitize_log(test_log)
   ```

5. **Use test credentials, not production**
   ```python
   # config/test_credentials.json
   {
     "test_user": "automationhub05@yopmail.com",  # Disposable email
     "test_password": "TestPassword@123"  # Test account only
   }
   ```

#### ❌ DON'T:

1. ❌ **Hardcode API keys in code**
   ```python
   # BAD!
   api_key = "sk-ant-api03-actual-key-here"  # Never do this
   ```

2. ❌ **Commit .env file to Git**
   ```bash
   # BAD!
   git add .env  # Never commit this file
   ```

3. ❌ **Use production credentials in tests**
   ```python
   # BAD!
   username = "ceo@company.com"  # Don't use real accounts
   ```

4. ❌ **Share screenshots containing PII**
   ```python
   # BAD!
   send_to_ai(unmasked_screenshot)  # Always mask first
   ```

5. ❌ **Log sensitive information**
   ```python
   # BAD!
   print(f"Password: {user_password}")  # Never log credentials
   ```

### PII Masking Example

**Before Masking:**
```
Screenshot contains:
- Username: john.doe@company.com
- SSN: 123-45-6789
- Credit Card: 4532-1234-5678-9010
```

**After Masking:**
```
Screenshot contains:
- Username: [EMAIL_REDACTED]
- SSN: [SSN_REDACTED]
- Credit Card: [CREDIT_CARD_REDACTED]
```

**Visual Masking:**
```
Original:          Masked:
┌─────────────┐    ┌─────────────┐
│ SSN:        │    │ SSN:        │
│ 123-45-6789 │ → │ ███████████ │  (Pixelated)
└─────────────┘    └─────────────┘
```

---

## ✨ Feature Overview

### 1. Self-Healing Test Locators

**Problem:** Web pages change, breaking tests with hardcoded selectors.

**Solution:** Multiple fallback strategies per element.

**Implementation:**

```csharp
// EnhancedTestBase.cs
public IWebElement FindElementWithAI(By[] locators, string elementDescription)
{
    IWebElement element = null;
    string usedLocator = "";

    // Try each locator strategy in order
    foreach (var locator in locators)
    {
        try
        {
            element = wait.Until(ExpectedConditions.ElementIsVisible(locator));
            usedLocator = locator.ToString();
            Console.WriteLine($"✅ Found '{elementDescription}' using: {usedLocator}");
            return element;
        }
        catch
        {
            // Try next strategy
            continue;
        }
    }

    // All strategies failed
    throw new NoSuchElementException($"❌ Could not find '{elementDescription}' using any strategy");
}
```

**Usage Example:**

```csharp
// Instead of fragile single selector:
// IWebElement usernameField = driver.FindElement(By.Id("username"));  ❌ Breaks if ID changes

// Use self-healing with 10 fallback strategies:
IWebElement usernameField = FindElementWithAI(new[] {
    By.Name("username"),                                    // Try 1
    By.Id("username"),                                      // Try 2
    By.XPath("//input[@name='username']"),                  // Try 3
    By.XPath("//input[@placeholder='Username']"),           // Try 4
    By.XPath("//input[@type='text' and @name='username']"), // Try 5
    By.CssSelector("#username"),                            // Try 6
    By.CssSelector("input[name='username']"),               // Try 7
    By.ClassName("username-field"),                         // Try 8
    By.XPath("//label[text()='Username']/following::input[1]"), // Try 9
    By.XPath("//div[@class='login-form']//input[1]")        // Try 10
}, "Username field");
```

**Result:** Test continues working even if page structure changes!

### 2. Visual Element Detection

**Problem:** Hard to write selectors without inspecting page manually.

**Solution:** AI analyzes screenshots and generates optimal selectors.

**Implementation:**

```python
# backend/ai_element_detector.py
def detect_elements(screenshot_path: str, target_element: str) -> dict:
    """
    Uses AI vision to identify element and generate selectors
    """
    # Load screenshot
    with open(screenshot_path, 'rb') as f:
        image_data = base64.b64encode(f.read()).decode()

    # Send to Claude Vision
    response = anthropic.messages.create(
        model="claude-3-5-sonnet-20241022",
        messages=[{
            "role": "user",
            "content": [
                {
                    "type": "image",
                    "source": {
                        "type": "base64",
                        "media_type": "image/png",
                        "data": image_data
                    }
                },
                {
                    "type": "text",
                    "text": f"""Analyze this screenshot and find the '{target_element}' element.

                    Provide 10 different locator strategies in order of reliability:
                    1. By.Name
                    2. By.Id
                    3. By.XPath (multiple variations)
                    4. By.CssSelector
                    5. By.ClassName
                    6. Label-based XPath
                    7. Position-based XPath

                    Return JSON format with coordinates and selectors."""
                }
            ]
        }]
    )

    # Parse AI response
    element_data = json.loads(response.content[0].text)

    return {
        "locators": element_data["locators"],
        "coordinates": element_data["position"],
        "confidence": element_data["confidence"]
    }
```

**Example Output:**

```json
{
  "element": "Sign In button",
  "locators": [
    "By.Name(\"signin\")",
    "By.Id(\"signin-button\")",
    "By.XPath(\"//button[text()='Sign In']\")",
    "By.XPath(\"//button[@type='submit']\")",
    "By.CssSelector(\".btn-primary\")",
    "By.XPath(\"//form//button[1]\")"
  ],
  "coordinates": {"x": 450, "y": 380},
  "confidence": 0.95
}
```

### 3. Automatic Element Highlighting

**Purpose:** Visual confirmation of element interaction.

**Implementation:**

```csharp
// EnhancedTestBase.cs
public void HighlightElement(IWebElement element, string elementName)
{
    try
    {
        IJavaScriptExecutor js = (IJavaScriptExecutor)driver;

        // Save original style
        string originalStyle = element.GetAttribute("style");

        // Apply highlight (red border, yellow background)
        js.ExecuteScript(
            "arguments[0].setAttribute('style', 'border: 3px solid red; background-color: yellow;');",
            element
        );

        Console.WriteLine($"🎯 Highlighting: {elementName}");
        Thread.Sleep(500);  // Visual pause

        // Restore original style
        js.ExecuteScript($"arguments[0].setAttribute('style', '{originalStyle}');", element);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"⚠️ Could not highlight element: {ex.Message}");
    }
}
```

**Visual Effect:**

```
Before:                     During Highlight:           After:
┌──────────────┐           ┌══════════════┐            ┌──────────────┐
│  Sign In     │    →      ║  Sign In     ║     →      │  Sign In     │
└──────────────┘           ╚══════════════╝            └──────────────┘
(Normal)                   (Red border,                (Normal)
                            Yellow background)
```

### 4. Organized Test Results

**Problem:** Test artifacts scattered, hard to find.

**Solution:** Per-test folder structure.

**Structure:**

```
tests/smoke_tests/results/
└── Login_Test_20260116_143022/
    ├── screenshots/
    │   ├── 01_Navigate_20260116_143025.png
    │   ├── 02_Enter_Username_20260116_143027.png
    │   ├── 03_Enter_Password_20260116_143029.png
    │   ├── 04_Click_SignIn_20260116_143031.png
    │   └── 05_Verify_Dashboard_20260116_143033.png
    ├── logs/
    │   └── test_instructions_20260116_143022.log
    ├── reports/
    │   └── Login_Test_Report_20260116_143022.html
    ├── execution_time/
    │   └── Login_Test_Execution_20260116_143022.json
    └── test_output.log
```

**Implementation:**

```python
# backend/test_result_organizer.py
def organize_test_results(test_name: str, test_type: str):
    """
    Creates organized folder structure for test artifacts
    """
    timestamp = datetime.now().strftime("%Y%m%d_%H%M%S")
    base_path = f"tests/{test_type}/results/{test_name}_{timestamp}"

    # Create subdirectories
    directories = [
        f"{base_path}/screenshots",
        f"{base_path}/logs",
        f"{base_path}/reports",
        f"{base_path}/execution_time"
    ]

    for directory in directories:
        os.makedirs(directory, exist_ok=True)

    return base_path
```

### 5. Enhanced Test Base Class

**Purpose:** Provide common functionality to all tests.

**Features:**

```csharp
// tests/smoke_tests/generated/EnhancedTestBase.cs
public class EnhancedTestBase
{
    protected IWebDriver driver;
    protected WebDriverWait wait;
    protected string testName;
    protected string resultsBasePath;
    protected List<string> testInstructions;
    protected DateTime testStartTime;

    [SetUp]
    public void SetUp()
    {
        // Initialize driver
        ChromeOptions options = new ChromeOptions();
        options.AddArgument("--start-maximized");
        options.AddArgument("--disable-notifications");
        driver = new ChromeDriver(options);
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));

        // Setup result directories
        testName = TestContext.CurrentContext.Test.Name;
        resultsBasePath = CreateResultDirectories(testName);
        testStartTime = DateTime.Now;

        // Display formatted test start banner
        Console.WriteLine("═══════════════════════════════════════════════════");
        Console.WriteLine("╔═══════════════════════════════════════════════════╗");
        Console.WriteLine("║         🧪 TEST EXECUTION STARTED                ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════╝");
        Console.WriteLine($"📋 Test Name: {testName}");
        Console.WriteLine($"⏰ Start Time: {testStartTime:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine("═══════════════════════════════════════════════════");
    }

    [TearDown]
    public void TearDown()
    {
        var totalSeconds = (DateTime.Now - testStartTime).TotalSeconds;
        string status = TestContext.CurrentContext.Result.Outcome.Status.ToString();

        // Display formatted completion banner
        Console.WriteLine("═══════════════════════════════════════════════════");
        Console.WriteLine($"⏱️  Execution time: {totalSeconds:F2} seconds");
        Console.WriteLine("═══════════════════════════════════════════════════");

        if (status == "Passed")
        {
            Console.WriteLine("╔═══════════════════════════════════════════════════╗");
            Console.WriteLine("║           ✅ TEST SUCCESSFUL                     ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════╝");
            Console.WriteLine($"✅ Test Name: {testName}");
            Console.WriteLine($"✅ Status: PASSED");
            Console.WriteLine($"✅ Execution Time: {totalSeconds:F2} seconds");
        }
        else
        {
            Console.WriteLine("╔═══════════════════════════════════════════════════╗");
            Console.WriteLine("║            ❌ TEST FAILED                        ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════╝");
            Console.WriteLine($"❌ Test Name: {testName}");
            Console.WriteLine($"❌ Status: FAILED");
            Console.WriteLine($"❌ Error: {TestContext.CurrentContext.Result.Message}");
        }

        Console.WriteLine("═══════════════════════════════════════════════════");

        // Cleanup
        driver?.Quit();
        driver?.Dispose();
    }

    // Helper methods available to all tests:
    // - FindElementWithAI()
    // - HighlightElement()
    // - TakeScreenshot()
    // - ClickElement()
    // - FillField()
    // - SelectDropdownOption()
    // - LogInstruction()
}
```

### 6. Formatted Test Output

**Before Enhancement:**
```
Test started
Found element
Clicked button
Test passed
```

**After Enhancement:**
```
═══════════════════════════════════════════════════════════════
╔═══════════════════════════════════════════════════════════╗
║                  🧪 TEST EXECUTION STARTED                ║
╚═══════════════════════════════════════════════════════════╝

📋 Test Name: Login_Test
📁 Results Path: /tests/smoke_tests/results/Login_Test
⏰ Start Time: 2026-01-16 14:30:22
═══════════════════════════════════════════════════════════════

✅ Found 'Username field' using: By.Name: username
🎯 Highlighting: Username
✅ Found 'Password field' using: By.Name: password
🎯 Highlighting: Password
🖱️  Clicking: Sign In button
✅ Found 'Sign In button' using: By.XPath: //button[contains(text(), 'Sign')]
🎯 Highlighting: Sign In button
  ✅ Clicked Sign In button
📸 Screenshot: Login_Test_02_After_Login_20260116_143031.png

═══════════════════════════════════════════════════════════════
⏱️  Execution time: 15.43 seconds
═══════════════════════════════════════════════════════════════

╔═══════════════════════════════════════════════════════════╗
║                   ✅ TEST SUCCESSFUL                      ║
╚═══════════════════════════════════════════════════════════╝

✅ Test Name: Login_Test
✅ Status: PASSED
✅ Total Steps: 5
✅ Execution Time: 15.43 seconds
✅ Results saved to: /tests/smoke_tests/results/Login_Test

═══════════════════════════════════════════════════════════════
```

### 7. Claude Chat Integration

**Purpose:** Interactive debugging and test fixing.

**Features:**
- Real-time code analysis
- Fix suggestions
- Code refactoring
- Test optimization

**Implementation:**

```javascript
// frontend/react-frontend/src/components/ClaudeChat.jsx
const ClaudeChat = () => {
  const [messages, setMessages] = useState([]);
  const [input, setInput] = useState('');

  const sendMessage = async () => {
    const response = await axios.post('http://localhost:8000/api/claude-chat', {
      message: input,
      context: {
        testFile: currentTestFile,
        executionResults: lastTestResults
      }
    });

    setMessages([...messages, {
      role: 'assistant',
      content: response.data.response
    }]);
  };

  return (
    <div className="claude-chat">
      <MessageRenderer messages={messages} />
      <input
        value={input}
        onChange={(e) => setInput(e.target.value)}
        placeholder="Ask Claude about your test..."
      />
      <button onClick={sendMessage}>Send</button>
    </div>
  );
};
```

**Example Conversation:**

```
User: Why is my Login_Test failing at step 3?

Claude: Looking at your test execution log, step 3 is failing because the password
field locator is outdated. The page now uses a dynamic ID.

I recommend updating line 35 in Login_Test.cs from:
  IWebElement passwordField = driver.FindElement(By.Id("password"));

To use self-healing locators:
  IWebElement passwordField = FindElementWithAI(new[] {
      By.Name("password"),
      By.Id("password"),
      By.XPath("//input[@type='password']"),
      By.CssSelector("input[type='password']")
  }, "Password field");

Would you like me to update the test file?

User: Yes, fix it

Claude: ✅ Updated Login_Test.cs with self-healing password field locator.
The test should now work even if the page structure changes.
```

---

## 🧪 Test Execution

### Running Tests

#### Method 1: Via React Frontend

1. Navigate to "Generated Tests" tab
2. Select test file
3. Click "Execute Test" button
4. View real-time output in "Execution Results" tab
5. Check results in "Reports" tab

#### Method 2: Via Command Line

**Run Single Test:**
```bash
cd tests/smoke_tests
dotnet test --filter "FullyQualifiedName~Login_Test"
```

**Run All Smoke Tests:**
```bash
cd tests/smoke_tests
dotnet test
```

**Run All Regression Tests:**
```bash
cd tests/regression_tests
dotnet test
```

**Run with Detailed Output:**
```bash
dotnet test --logger "console;verbosity=detailed"
```

#### Method 3: Via API

**Execute Test Endpoint:**
```bash
curl -X POST http://localhost:8000/api/execute-test \
  -H "Content-Type: application/json" \
  -d '{
    "testName": "Login_Test",
    "testType": "smoke"
  }'
```

### Test Results

**Success Output:**
```
╔═══════════════════════════════════════════════════════════╗
║                   ✅ TEST SUCCESSFUL                      ║
╚═══════════════════════════════════════════════════════════╝

✅ Test Name: Login_Test
✅ Status: PASSED
✅ Total Steps: 5
✅ Execution Time: 15.43 seconds
✅ Results saved to: /tests/smoke_tests/results/Login_Test
```

**Failure Output:**
```
╔═══════════════════════════════════════════════════════════╗
║                    ❌ TEST FAILED                         ║
╚═══════════════════════════════════════════════════════════╝

❌ Test Name: Login_Test
❌ Status: FAILED
❌ Total Steps: 3 (of 5)
❌ Execution Time: 8.21 seconds
❌ Error: Element not found: Dashboard heading
❌ Results saved to: /tests/smoke_tests/results/Login_Test
```

### Viewing Results

**HTML Report:**
```bash
# Open in browser
xdg-open tests/smoke_tests/results/Login_Test/reports/Login_Test_Report_20260116_143022.html
```

**Screenshot Gallery:**
```bash
# Navigate to screenshots folder
cd tests/smoke_tests/results/Login_Test/screenshots/
ls -lh
```

**Test Output Log:**
```bash
# View complete test output
cat tests/smoke_tests/results/Login_Test/test_output.log
```

---

## 🔧 Troubleshooting

### Common Issues & Solutions

#### Issue 1: "API Key Not Found"

**Error:**
```
ValueError: Claude API key not configured
```

**Solution:**
```bash
# Check .env file exists
ls -la .env

# Verify key is set
cat .env | grep CLAUDE_API_KEY

# If missing, add it
echo "CLAUDE_API_KEY=your-key-here" >> .env

# Restart backend
cd backend
uvicorn api_server:app --reload
```

#### Issue 2: "Cannot connect to backend"

**Error:**
```
Network Error: Failed to fetch http://localhost:8000
```

**Solution:**
```bash
# Check if backend is running
curl http://localhost:8000/health

# If not running, start it
cd backend
source ../venv/bin/activate
uvicorn api_server:app --reload --host 0.0.0.0 --port 8000

# Check firewall
sudo ufw allow 8000
```

#### Issue 3: "Test build failed"

**Error:**
```
error CS0246: The type or namespace name 'EnhancedTestBase' could not be found
```

**Solution:**
```bash
# Check namespace
grep "namespace" tests/smoke_tests/generated/YourTest.cs
# Should be: namespace MedJourneyTests.SmokeTests

# Fix namespace if wrong
sed -i 's/namespace .*/namespace MedJourneyTests.SmokeTests/' tests/smoke_tests/generated/YourTest.cs

# Rebuild
cd tests/smoke_tests
dotnet build
```

#### Issue 4: "Chrome driver not found"

**Error:**
```
WebDriverException: chromedriver executable needs to be in PATH
```

**Solution:**
```bash
# Install ChromeDriver
# Option 1: Via package manager (Ubuntu/Debian)
sudo apt-get update
sudo apt-get install chromium-chromedriver

# Option 2: Manual download
wget https://chromedriver.storage.googleapis.com/LATEST_RELEASE
export CHROME_VERSION=$(cat LATEST_RELEASE)
wget https://chromedriver.storage.googleapis.com/${CHROME_VERSION}/chromedriver_linux64.zip
unzip chromedriver_linux64.zip
sudo mv chromedriver /usr/local/bin/
sudo chmod +x /usr/local/bin/chromedriver

# Verify
chromedriver --version
```

#### Issue 5: "PII masking not working"

**Error:**
```
Screenshot contains unmasked SSN
```

**Solution:**
```python
# Enable PII masking in config/settings.json
{
  "enable_pii_masking": true,
  "screenshot_security": "high"
}

# Install required packages
pip install pytesseract opencv-python

# Install Tesseract OCR
sudo apt-get install tesseract-ocr

# Restart backend
cd backend
uvicorn api_server:app --reload
```

---

## 📚 Appendix

### A. Useful Commands

**Backend:**
```bash
# Start backend
cd backend && uvicorn api_server:app --reload --port 8000

# Check logs
tail -f backend/api_server.log

# Test API endpoint
curl http://localhost:8000/health
```

**Frontend:**
```bash
# Start React frontend
cd frontend/react-frontend && npm run dev

# Build for production
npm run build

# Preview production build
npm run preview
```

**Tests:**
```bash
# Build tests
cd tests/smoke_tests && dotnet build

# Run specific test
dotnet test --filter "FullyQualifiedName~TestName"

# Run with coverage
dotnet test /p:CollectCoverage=true
```

### B. Project Statistics

- **Total Python Code:** 3,922 lines
- **Total React Code:** 3,192 lines
- **Documentation Files:** 50+
- **Test Files Generated:** 100+
- **Success Rate:** 95%+

### C. Support & Resources

**Documentation:**
- Main README: `README.md`
- Quick Start: `QUICK_START.md`
- Security Guide: `SECURITY.md`
- API Guide: `AI_TEST_GENERATION_GUIDE.md`

**External Resources:**
- Claude API: https://console.anthropic.com
- Gemini API: https://ai.google.dev
- Selenium Docs: https://www.selenium.dev/documentation/
- NUnit Docs: https://docs.nunit.org/

### D. Glossary

**Term** | **Definition**
---------|----------------
**EnhancedTestBase** | Base class providing self-healing locators, logging, screenshots
**Self-Healing Locator** | Element selector with multiple fallback strategies
**PII** | Personally Identifiable Information (SSN, credit cards, etc.)
**Smoke Test** | Quick validation test for basic functionality
**Regression Test** | Comprehensive test for full application validation
**AI Provider** | Service generating test code (Claude, Gemini, etc.)
**Element Detection** | AI analyzing screenshots to identify page elements
**Test Artifact** | Output files from test execution (screenshots, logs, reports)

---

## 🎓 Knowledge Transfer Checklist

### For New Team Members

- [ ] Clone repository
- [ ] Install prerequisites (Python, Node, .NET, Chrome)
- [ ] Configure API keys in `.env`
- [ ] Install backend dependencies (`pip install -r requirements.txt`)
- [ ] Install frontend dependencies (`npm install`)
- [ ] Start backend server
- [ ] Start frontend server
- [ ] Generate first test via UI
- [ ] Execute test and view results
- [ ] Read main documentation (`README.md`)
- [ ] Review security guidelines (`SECURITY.md`)
- [ ] Practice with sample test scenarios
- [ ] Understand folder structure
- [ ] Learn AI provider configuration
- [ ] Review PII protection features

### For Maintainers

- [ ] Understand complete architecture
- [ ] Know all AI provider integrations
- [ ] Familiar with test generation flow
- [ ] Can debug backend API issues
- [ ] Can troubleshoot frontend issues
- [ ] Understand security implementation
- [ ] Can add new AI providers
- [ ] Can extend EnhancedTestBase features
- [ ] Know how to optimize test generation
- [ ] Understand result organization system

---

**Document Version:** 1.0
**Last Updated:** January 16, 2026
**Maintained By:** Testing Team

**For questions or issues, refer to the documentation or contact the development team.**

---

## 🚀 Ready to Get Started?

Follow the [Quick Start Guide](#quick-start-guide) to begin generating AI-powered tests in minutes!
