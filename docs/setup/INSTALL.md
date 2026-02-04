# 🚀 Installation Instructions

## Quick Installation (Run These Commands)

Your system requires a virtual environment setup. Follow these steps:

### Step 1: Update Package Repository & Install Dependencies

```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/Aitesting_4/AItest_Streamlit"

# Update package lists
sudo apt update

# Install python3-venv
sudo apt install python3-venv python3-pip -y
```

### Step 2: Create Virtual Environment

```bash
# Create virtual environment
python3 -m venv venv

# Activate virtual environment
source venv/bin/activate
```

You should see `(venv)` at the beginning of your terminal prompt.

### Step 3: Install Python Dependencies

```bash
# Upgrade pip first
pip install --upgrade pip

# Install all requirements
pip install -r requirements.txt
```

This will install:
- streamlit (UI framework)
- selenium (browser automation)
- google-generativeai (Gemini AI)
- pandas (data processing)
- pillow (image processing)
- python-dotenv (environment variables)
- And other dependencies...

### Step 4: Run the Application

```bash
# With virtual environment activated
streamlit run app.py
```

Or use the run script:
```bash
./run.sh
```

---

## 📋 Alternative: One-Line Installation

If you want to run everything in one go:

```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/Aitesting_4/AItest_Streamlit" && \
sudo apt update && \
sudo apt install python3-venv python3-pip -y && \
python3 -m venv venv && \
source venv/bin/activate && \
pip install --upgrade pip && \
pip install -r requirements.txt && \
streamlit run app.py
```

---

## 🔍 Verify Installation

After installation, verify everything is working:

```bash
# Activate virtual environment (if not already active)
source venv/bin/activate

# Check Streamlit
streamlit --version

# Check Selenium
python -c "import selenium; print(f'Selenium: {selenium.__version__}')"

# Check Gemini API
python -c "import google.generativeai as genai; print('Gemini API: Ready')"

# Check other packages
python -c "import pandas, PIL; print('All packages: OK')"
```

---

## 🎯 Expected Output When Running

When you run `streamlit run app.py`, you should see:

```
You can now view your Streamlit app in your browser.

  Local URL: http://localhost:8501
  Network URL: http://192.168.x.x:8501
```

The application will automatically open in your default browser.

---

## ⚙️ Configuration

### API Key (Already Configured!)

Your Gemini API keys are already configured in the `.env` file:
- Primary: `AIzaSyAhkDZB7PhYnkZhs6z-7zivkbpPiIyvFUM`
- Backup: `AIzaSyAn4Nf6qqFl51cz4wK-_w7l7O-0glkYGcs`

The key will automatically load when you start the application.

---

## 🛠️ Troubleshooting

### Issue: "python3-venv not found"

```bash
sudo apt update
sudo apt install python3.12-venv -y
```

### Issue: "pip command not found"

```bash
sudo apt install python3-pip -y
```

### Issue: "Permission denied" when running scripts

```bash
chmod +x setup.sh run.sh
```

### Issue: Virtual environment not activating

```bash
# Make sure you're in the correct directory
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/Aitesting_4/AItest_Streamlit"

# Then activate
source venv/bin/activate
```

### Issue: "Module not found" errors

```bash
# Activate venv first
source venv/bin/activate

# Then reinstall requirements
pip install -r requirements.txt
```

---

## 📦 What Gets Installed

### Python Packages (from requirements.txt)

| Package | Version | Purpose |
|---------|---------|---------|
| streamlit | 1.29.0 | Web UI framework |
| selenium | 4.16.0 | Browser automation |
| webdriver-manager | 4.0.1 | Chrome driver management |
| google-generativeai | 0.3.2 | Gemini AI API |
| anthropic | 0.8.1 | Claude AI (optional) |
| openai | 1.6.1 | OpenAI API (optional) |
| Pillow | 10.1.0 | Image processing |
| pandas | 2.1.4 | Data manipulation |
| openpyxl | 3.1.2 | Excel support |
| python-dotenv | 1.0.0 | Environment variables |
| requests | 2.31.0 | HTTP requests |

**Total size**: ~200-300 MB

---

## 🚀 Quick Start After Installation

1. **Open Terminal**

2. **Navigate to project**
   ```bash
   cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/Aitesting_4/AItest_Streamlit"
   ```

3. **Activate virtual environment**
   ```bash
   source venv/bin/activate
   ```

4. **Run application**
   ```bash
   streamlit run app.py
   ```

5. **Use the application**
   - Browser opens automatically
   - API key is pre-loaded
   - Start creating tests!

---

## 🔄 Daily Usage

Once installed, you only need these two commands:

```bash
# Step 1: Activate virtual environment
source venv/bin/activate

# Step 2: Run application
streamlit run app.py
```

Or simply:
```bash
./run.sh
```

---

## 🎉 You're Ready!

After following these steps, your AI Testing Suite will be running and ready to generate .NET test cases!

**Next**: Open browser to `http://localhost:8501` and start creating tests!

---

## 📚 Documentation

- **QUICK_START.md** - 5-minute getting started guide
- **SETUP_GUIDE.md** - Detailed setup instructions
- **GEMINI_SETUP.md** - Gemini API configuration
- **README.md** - Complete documentation

---

*Installation Guide v1.0*
*All dependencies included*
*API keys pre-configured*
