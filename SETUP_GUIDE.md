# 🚀 AI Testing Suite with Claude Chat - Setup Guide

Complete step-by-step instructions to set up and run the AI Testing Suite with integrated Claude AI chat functionality.

## ✨ New Features

- **🤖 Claude AI Chat Integration** - Interactive chat to fix code, analyze failures, and run tests
- **📁 Organized Test Structure** - Separate folders for smoke tests and regression tests
- **🔄 Test Execution from Chat** - Run tests directly from the chat interface
- **🛠️ Automatic Code Fixing** - Claude analyzes errors and provides fixes
- **📊 Enhanced Reports** - Better organization of screenshots, logs, and results

## 📋 Prerequisites Checklist

Before starting, ensure you have:

- [ ] Python 3.12 or higher installed
- [ ] .NET SDK 8.0 installed (for running generated tests)
- [ ] Google Chrome browser installed
- [ ] Internet connection
- [ ] **Anthropic API Key** (for Claude chat integration)

---

## Step 1: Verify Python Installation

```bash
python --version
# or
python3 --version
```

Should show Python 3.8 or higher. If not installed, download from: https://www.python.org/downloads/

---

## Step 2: Navigate to Project Directory

```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"
```

---

## Step 3: Install Python Dependencies

### Using virtual environment (Recommended)

```bash
# Create virtual environment
python3 -m venv venv

# Activate virtual environment
# On Linux/Mac:
source venv/bin/activate
# On Windows:
venv\Scripts\activate

# Install required packages
pip install fastapi uvicorn python-multipart opencv-python-headless cryptography anthropic
```

**Required packages:**
- **fastapi** - Web framework for backend API
- **uvicorn** - ASGI server
- **python-multipart** - For file uploads
- **opencv-python-headless** - Image processing for PII detection
- **cryptography** - For secure credential storage
- **anthropic** - Claude AI API client

---

## Step 4: Get Anthropic API Key

The Claude Chat feature requires an Anthropic API key:

1. Visit: **https://console.anthropic.com/**
2. Sign up for an account (or log in)
3. Navigate to **API Keys** section
4. Click **Create Key**
5. Copy the API key (starts with `sk-ant-`)

**Note:** Anthropic offers free tier credits for testing. Check current pricing at https://anthropic.com/pricing

---

## Step 5: Configure API Key

Create a `.env` file in the project root:

```bash
# Create .env file
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"
nano .env
```

Add your API key:
```
ANTHROPIC_API_KEY=sk-ant-your_actual_api_key_here
```

**Important:**
- Never commit `.env` file to version control
- Keep your API key secure
- The key should start with `sk-ant-`

---

## Step 6: Install Frontend Dependencies

```bash
cd react-frontend
npm install
```

**Note:** node_modules already exists, but run this to ensure all dependencies are up to date.

---

## Step 7: Run the Application

### Terminal 1: Start Backend

```bash
# From project root with venv activated
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"
source venv/bin/activate
python api_server.py
```

**Expected output**:
```
✅ Claude Chat Service initialized
🚀 Starting AI Testing Suite API Server...
📝 API Documentation: http://localhost:8000/docs
🌐 React Frontend: http://localhost:3001
INFO:     Uvicorn running on http://0.0.0.0:8000
```

### Terminal 2: Start Frontend

```bash
# From project root in a NEW terminal
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat/react-frontend"
npm run dev
```

**Expected output**:
```
VITE v5.4.21  ready in 588 ms

➜  Local:   http://localhost:3001/
➜  Network: use --host to expose
```

### Access the Application

Open your browser and navigate to: **http://localhost:3001**

---

## Step 8: Using Claude Chat Feature

### 🎯 Overview

The Claude Chat window appears in the **bottom-right corner** of the screen. It's your AI assistant for:
- Analyzing test failures
- Fixing code errors
- Running tests
- Getting suggestions

### 💬 Starting a Conversation

1. **Look for the chat widget** (bottom-right corner with 🤖 icon)
2. **Click to expand** if minimized
3. **Type your message** or click a suggested prompt

### 📝 Example Use Cases

#### Use Case 1: Test Failed - Need Fix

**Scenario:** A test you generated is failing.

```
You: "The Add_new_entry test failed. Can you help fix it?"

Claude: *Reads the test file and log*
"I found the issue. The test is looking for 'it' instead of '+ Add New Entry'.
Here's the fix:..."

You: "Apply the fix"

Claude: *Updates the code*
"Fixed! The test now looks for the correct element. Run it again?"

You: "Yes, run the test"

Claude: *Executes test*
"✅ Test passed! All steps completed successfully."
```

#### Use Case 2: Build Errors

**Scenario:** C# code won't compile.

```
You: "I'm getting build errors. Can you check?"

Claude: *Analyzes build output*
"Found 3 compilation errors:
1. Line 26: Missing semicolon
2. Line 45: Unescaped string
3. Line 60: Wrong method signature

Here are the fixes:..."
```

#### Use Case 3: Run Tests from Chat

```
You: "Run all smoke tests"

Claude: "Starting execution of smoke tests..."
*Shows progress*
"Results:
- LoginTest: ✅ Passed
- SearchTest: ✅ Passed
- AddEntryTest: ❌ Failed

Would you like me to analyze the AddEntryTest failure?"
```

### 🚀 Quick Action Buttons

The chat has quick action buttons:

- **🔍 Analyze Failure** - Instantly analyze the most recent failure
- **🛠️ Fix Build** - Check and fix compilation errors
- **📊 View Results** - Show summary of all test results

### 💡 Suggested Prompts

On first load, Claude suggests common prompts:
- "Analyze the latest test failure"
- "Fix the build errors"
- "Show me all failed tests"
- "Run smoke tests"
- "Help me debug this test"

### 🔄 Workflow Example

**Complete workflow from failure to fix:**

1. **Generate test** using Input tab
2. **Test fails** on execution
3. **Open Claude chat**
4. **Type**: "Why did my test fail?"
5. **Claude analyzes** logs and code
6. **Claude provides** fix with explanation
7. **Ask Claude** to apply the fix
8. **Claude updates** the test file
9. **Ask Claude** to run the test again
10. **Test passes** ✅

---

## Step 9: Test Organization (Smoke vs Regression)

### Folder Structure

Tests are now organized by type:

```
output/test_cases/
├── smoke_tests/              # Quick validation tests
│   ├── test_files/          # .cs files
│   └── test_results/        # Results per test
│       └── TestName/
│           ├── screenshots/
│           ├── logs/
│           └── reports/
└── regression_tests/         # Comprehensive tests
    ├── test_files/
    └── test_results/
```

### Setting Test Type

**In Sidebar:**
1. Find **"Test Type"** dropdown
2. Select **"Smoke"** or **"Regression"**
3. Generate your test
4. Test is automatically saved to correct folder

### Viewing Organized Results

**In Reports Tab:**
1. Tests are grouped by type
2. Select test from dropdown
3. View screenshots, logs, and reports
4. All results organized by test name

---

## Step 8: View Generated Files

Navigate to the output directory:

```bash
cd output/

# View generated test cases
ls test_cases/

# View screenshots
ls screenshots/

# View logs
ls logs/
```

---

## Step 9: Run Generated .NET Tests

### Method A: Using Visual Studio (Windows)

1. **Open Visual Studio**

2. **Create New Project**:
   - File → New → Project
   - Select "NUnit Test Project (.NET Framework)"
   - Name: `AutomatedTests`
   - Click Create

3. **Add Generated Files**:
   - Copy files from `output/test_cases/` to project
   - Add `templates/BaseTest.cs` to project
   - Add `templates/Utils/TestLogger.cs` to project (create Utils folder)

4. **Install NuGet Packages**:
   - Right-click project → Manage NuGet Packages
   - Install:
     - `NUnit` (3.14.0+)
     - `NUnit3TestAdapter` (4.5.0+)
     - `Selenium.WebDriver` (4.16.0+)
     - `Selenium.Support` (4.16.0+)
     - `Selenium.WebDriver.ChromeDriver` (latest)
     - `DotNetSeleniumExtras.WaitHelpers` (3.11.0+)

5. **Build Project**:
   - Build → Build Solution (or Ctrl+Shift+B)

6. **Run Tests**:
   - Test → Test Explorer
   - Click "Run All"

### Method B: Using dotnet CLI (Cross-platform)

1. **Create .NET Project**:

```bash
# Create directory
mkdir AutomatedTests
cd AutomatedTests

# Create NUnit project
dotnet new nunit -f net6.0
```

2. **Add NuGet Packages**:

```bash
dotnet add package NUnit
dotnet add package NUnit3TestAdapter
dotnet add package Selenium.WebDriver
dotnet add package Selenium.Support
dotnet add package Selenium.WebDriver.ChromeDriver
dotnet add package DotNetSeleniumExtras.WaitHelpers
```

3. **Copy Files**:

```bash
# Copy generated test cases
cp ../output/test_cases/*.cs .

# Copy base classes
cp ../templates/BaseTest.cs .
mkdir Utils
cp ../templates/TestLogger.cs Utils/
```

4. **Build and Run**:

```bash
# Build project
dotnet build

# Run tests
dotnet test

# Run with detailed output
dotnet test --logger "console;verbosity=detailed"
```

---

## Step 10: Process Multiple Test Cases (CSV)

1. **Prepare CSV File**:
   - Use sample file: `sample_inputs/sample_test_cases.csv`
   - Or create your own with columns:
     - S.No
     - Test Case Description
     - Pre conditions
     - Test case Steps
     - Expected Results

2. **In Streamlit UI**:
   - Go to "Input" tab
   - Select "CSV File"
   - Upload your CSV file
   - Enter Base URL
   - Click "Generate All Test Cases"

3. **Wait for processing** (may take 5-10 minutes for multiple tests)

4. **Check "Generated Tests" tab** for all generated files

---

## 🎯 Workflow Diagram

```
┌─────────────────────────────────────────────────────────┐
│                  STREAMLIT UI (Python)                  │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐ │
│  │ Plain Text   │  │  CSV Upload  │  │ JSON Upload  │ │
│  │    Input     │  │              │  │              │ │
│  └──────┬───────┘  └──────┬───────┘  └──────┬───────┘ │
│         └─────────────────┴─────────────────┘          │
│                           │                             │
└───────────────────────────┼─────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────┐
│              AI PROCESSING BACKEND (Python)             │
│  ┌─────────────────────────────────────────────────┐   │
│  │  1. Parse Input (CSV/JSON/Plain Text)          │   │
│  └────────────────────┬────────────────────────────┘   │
│                       ▼                                 │
│  ┌─────────────────────────────────────────────────┐   │
│  │  2. Launch Selenium Browser                     │   │
│  │     - Navigate to URL                           │   │
│  │     - Capture Screenshots                       │   │
│  └────────────────────┬────────────────────────────┘   │
│                       ▼                                 │
│  ┌─────────────────────────────────────────────────┐   │
│  │  3. AI Element Detection                        │   │
│  │     - Gemini/Claude/OpenAI analyzes screenshots │   │
│  │     - Identifies elements                       │   │
│  │     - Generates XPath/CSS selectors             │   │
│  └────────────────────┬────────────────────────────┘   │
│                       ▼                                 │
│  ┌─────────────────────────────────────────────────┐   │
│  │  4. Generate .NET Test Cases                    │   │
│  │     - Create .cs files with NUnit tests         │   │
│  │     - Include locators repository               │   │
│  │     - Add logging and screenshots               │   │
│  └────────────────────┬────────────────────────────┘   │
└────────────────────────┼───────────────────────────────┘
                         ▼
┌─────────────────────────────────────────────────────────┐
│              OUTPUT (.NET Test Cases)                   │
│  ┌──────────────────┐  ┌─────────────────────────┐     │
│  │  TestCase1.cs    │  │  ElementLocators.cs    │     │
│  │  TestCase2.cs    │  │  (XPath/CSS/AI info)   │     │
│  │  TestCase3.cs    │  └─────────────────────────┘     │
│  └──────────────────┘                                   │
│  ┌──────────────────┐  ┌─────────────────────────┐     │
│  │  Screenshots/    │  │  Logs/ (HTML)          │     │
│  │  (with highlights)│  │  Reports/ (HTML)       │     │
│  └──────────────────┘  └─────────────────────────┘     │
└────────────────────────┼───────────────────────────────┘
                         ▼
┌─────────────────────────────────────────────────────────┐
│          EXECUTION (.NET/Visual Studio)                 │
│  1. Import .cs files to .NET project                    │
│  2. Build project with NuGet packages                   │
│  3. Run tests with NUnit Test Explorer                  │
│  4. View results, logs, and screenshots                 │
└─────────────────────────────────────────────────────────┘
```

---

## 🔧 Troubleshooting Common Issues

### Issue 1: "streamlit: command not found"

**Solution**:
```bash
# Ensure pip installation directory is in PATH
export PATH="$PATH:$HOME/.local/bin"

# Or install with --user flag
pip install --user streamlit
```

### Issue 2: "ChromeDriver version mismatch"

**Solution**:
```bash
# Update webdriver-manager
pip install --upgrade webdriver-manager

# Or manually download ChromeDriver matching your Chrome version
```

### Issue 3: "API key invalid" error

**Solution**:
- Verify API key is correct
- Check for extra spaces in .env file
- Ensure API key has proper permissions
- Check API quota hasn't been exceeded

### Issue 4: "Element not found" in generated tests

**Solution**:
- Check screenshots in `output/screenshots/` to see what AI detected
- Review `ElementLocators.cs` for alternative locators
- Increase implicit wait time in Selenium
- Page might need more load time - add explicit waits

### Issue 5: Generated .NET test won't compile

**Solution**:
```bash
# Ensure all dependencies are installed
dotnet restore

# Check namespace matches
# In generated .cs files, namespace should be "AutomatedTests"

# Verify BaseTest.cs and TestLogger.cs are in project
```

### Issue 6: Port 8501 already in use

**Solution**:
```bash
# Kill existing streamlit process
pkill -f streamlit

# Or run on different port
streamlit run app.py --server.port 8502
```

---

## 📚 Next Steps

1. ✅ **Test with simple scenarios first** (like Google search)
2. ✅ **Review generated code** to understand the structure
3. ✅ **Customize BaseTest.cs** for your needs
4. ✅ **Create test data files** (CSV/JSON) for your application
5. ✅ **Run tests regularly** and build your test suite
6. ✅ **Integrate with CI/CD** pipeline

---

## 🆘 Getting Help

If you encounter issues:

1. **Check logs**: `output/logs/` for detailed execution traces
2. **Review screenshots**: `output/screenshots/` to see what AI detected
3. **Examine generated code**: `output/test_cases/` for the .NET files
4. **Test with samples**: Use provided `sample_inputs/` files first

---

## ✅ Success Checklist

After setup, you should be able to:

- [ ] Launch Streamlit UI successfully
- [ ] Enter API key and configure settings
- [ ] Generate a simple test case
- [ ] See .NET .cs file in output/test_cases/
- [ ] View screenshots with highlighted elements
- [ ] Import generated tests to .NET project
- [ ] Compile and run .NET tests
- [ ] View HTML logs and reports

---

**Congratulations! 🎉** You're now ready to use the AI Testing Suite!

Start with simple test cases and gradually build your automated test suite.
