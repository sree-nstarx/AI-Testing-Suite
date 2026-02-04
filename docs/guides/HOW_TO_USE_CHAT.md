# 🤖 How to Use Claude Chat - Frontend API Key Entry

## ✅ **Setup Complete!**

The system is now configured to accept your Anthropic API key directly from the frontend. No need to create a `.env` file!

---

## 🚀 **Quick Start**

### 1. **Access the Application**

Open your browser and go to: **http://localhost:3002**

### 2. **Enter Your API Key**

When you first open the chat (bottom-right corner 🤖 icon):

1. You'll see a **purple banner** asking for your API key
2. Click the link to get your key: [console.anthropic.com](https://console.anthropic.com/)
3. **Paste your API key** (starts with `sk-ant-`)
4. Click **"Save Key"** button

Your API key is saved in your browser's local storage and will persist between sessions!

---

## 🔑 **Getting Your Anthropic API Key**

### Step-by-Step:

1. **Visit**: https://console.anthropic.com/
2. **Sign up** or **Log in**
3. Click **"API Keys"** in the left sidebar
4. Click **"Create Key"** button
5. **Copy the key** (it looks like: `sk-ant-api03-...`)
6. **Paste it** into the chat window

💡 **Free tier credits** are available for testing!

---

## 💬 **Using the Chat**

### Once Your Key is Saved:

1. **Type your message** in the input box
2. **Press Send** or hit Enter
3. **Claude will respond** with intelligent answers

### Example Commands:

```
"Analyze the latest test failure"
"Fix the build errors"
"Why did Add_new_entry test fail?"
"Run all smoke tests"
"Help me debug this test"
```

---

## 🔒 **Security Notes**

✅ **Your API key is stored locally** in your browser (localStorage)
✅ **Sent securely** to the backend only when needed
✅ **Not stored** on the server
✅ **Can be cleared** by clearing browser data

### To Reset Your API Key:

1. Click the **🗑️** button in the chat header
2. Or clear your browser's localStorage
3. Enter a new key

---

## 📊 **Current Services Running**

| Service | URL | Status |
|---------|-----|--------|
| **Frontend** | http://localhost:3002 | ✅ Running |
| **Backend API** | http://localhost:8002 | ✅ Running |
| **API Docs** | http://localhost:8002/docs | ✅ Available |

---

## 🎯 **Features**

### What Claude Can Do:

- 🔍 **Analyze test failures** - Reads logs and identifies issues
- 🛠️ **Fix code errors** - Provides corrected code with explanations
- 🚀 **Run tests** - Executes tests directly from chat
- 📊 **View results** - Shows test outcomes and screenshots
- 💡 **Suggestions** - Best practices and improvements

### Quick Actions:

- **🔍 Analyze Failure** - Quick button for failure analysis
- **🛠️ Fix Build** - Check compilation errors
- **📊 View Results** - See all test results

---

## 📁 **Test Organization**

Tests are organized in two categories:

```
output/test_cases/
├── smoke_tests/       # Quick validation tests
│   ├── test_files/
│   └── test_results/
│       └── TestName/
│           ├── screenshots/
│           ├── logs/
│           └── reports/
│
└── regression_tests/  # Comprehensive tests
    ├── test_files/
    └── test_results/
```

---

## 🎉 **You're All Set!**

1. ✅ Both services running (ports 3002 and 8002)
2. ✅ Chat widget ready in bottom-right corner
3. ✅ Just need to enter your API key
4. ✅ Start chatting with Claude!

**Open http://localhost:3002 and enter your API key to begin!** 🚀
