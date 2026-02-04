# AI-Powered Locator Detection System

## Overview

Your AI Testing Suite **ALREADY HAS** built-in AI-powered XPath/locator detection! The system automatically:

1. **Captures screenshots** of each step
2. **Uses AI** (Gemini/Claude/OpenAI) to analyze screenshots and detect elements
3. **Generates robust XPath locators** for every UI element
4. **Creates fully functional test cases** with real, working locators

## How It Works

### Current Architecture

```
CSV/Plain Instructions
    ↓
CSVParser.parse_dataframe()
    ↓
For each test case:
    ↓
ElementDetector.process_test_case()
    ├─ Navigate to URL
    ├─ Capture screenshots
    ├─ AI analyzes screenshots
    ├─ Extract XPath/CSS locators
    └─ Store locators
    ↓
TestCaseGenerator.generate_test_file()
    └─ Generate .NET C# test with AI-detected XPaths
```

### Key Components

#### 1. **ElementDetector** (`src/services/element_detector.py`)
- Lines 21-41: `process_test_case()` - Main processing method
- Lines 119-160: `_process_step()` - Processes each step with AI
- Line 138: **AI locator extraction happens here**:
```python
locators = self.ai_service.extract_element_locators(
    screenshot_path,
    test_step.element
)
```

#### 2. **AIService** (`src/services/ai_service.py`)
- Lines 141-183: `extract_element_locators()` - AI analyzes screenshots to find XPath, CSS, ID, class, text
- Supports multiple AI providers: Gemini 2.0, Claude 3.5, GPT-4

#### 3. **ScreenshotService** (`src/services/screenshot_service.py`)
- Captures screenshots using Selenium
- Highlights elements for visual verification

## Why Approved_Associates Had Placeholder XPaths

The `Approved_Associates.cs` test you saw with `//body` placeholders was **NOT** generated through the AI detection system. It appears to have been generated:

1. **Without screenshot capture enabled**, OR
2. **Directly from test_case_generator** without running `element_detector.process_test_case()`

## How to Generate Tests with AI Locators

### Method 1: Using Streamlit UI (RECOMMENDED)

1. **Start the Streamlit app:**
```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/Aitesting_4/AItest_Streamlit"
source venv/bin/activate
streamlit run app.py
```

2. **Configure AI Provider:**
   - Select provider: Gemini/Claude/OpenAI
   - Enter API key (already configured in `.env`)

3. **Upload CSV or Enter Instructions:**
   - CSV Format:
     ```
     S.No | Test Case Description | Pre conditions | Test case Steps | Expected Results
     ```
   - Plain Text: Enter step-by-step instructions

4. **Click "Generate Test Cases"**
   - System will:
     ✓ Navigate to URL
     ✓ Capture screenshots for each step
     ✓ Use AI to detect elements and generate XPaths
     ✓ Create fully functional .NET test cases

### Method 2: Using Python Script

```python
from services.ai_service import AIService
from services.screenshot_service import ScreenshotService
from services.element_detector import ElementDetector
from generators.test_case_generator import TestCaseGenerator
from utils.csv_parser import CSVParser

# Initialize services with your API key
ai_service = AIService(provider="claude", api_key="your-api-key")
screenshot_service = ScreenshotService()
element_detector = ElementDetector(ai_service, screenshot_service)
generator = TestCaseGenerator()

# Parse CSV
parser = CSVParser()
test_cases = parser.parse_file("your_test_cases.csv", base_url="https://your-app.com")

# Generate with AI locators
for test_case in test_cases:
    # This is the KEY step - AI detection happens here
    processed_test = element_detector.process_test_case(test_case)

    # Generate .NET test file with AI-detected locators
    output_path = generator.generate_test_file(processed_test)
    print(f"Generated: {output_path}")
```

## CSV Format for Best Results

### Example CSV

| S.No | Test Case Description | Pre conditions | Test case Steps | Expected Results |
|------|----------------------|----------------|-----------------|------------------|
| 1 | Login Test | Navigate to https://example.com/login<br>Username: admin@test.com<br>Password: Test123 | 1. Enter username in email field<br>2. Enter password in password field<br>3. Click login button<br>4. Verify dashboard is displayed | User successfully logged in |
| 2 | Create Approved Associate | Login with credentials (use previous test) | 1. Click on 'My Applications'<br>2. Click 'Provider Global Application'<br>3. Click 'Approved Associates' link<br>4. Click 'Add New Approved Associate'<br>5. Select 5th option from Type dropdown<br>6. Upload file from /path/to/file.jpg<br>7. Fill Title field as "Doctor"<br>8. Fill Comments as "Good to go"<br>9. Click 'Save and Return to list' | Record created successfully |

### Important Instructions Format

For best AI detection, use descriptive step instructions:

**Good:**
- ✅ "Click on 'My Applications' tab"
- ✅ "Enter username in the Email field"
- ✅ "Select 5th option from Type dropdown"
- ✅ "Upload file from /home/user/Downloads/test.jpg"
- ✅ "Fill Title field as Doctor"

**Bad:**
- ❌ "Click button" (too vague)
- ❌ "Enter data" (no element specified)
- ❌ "Fill form" (not specific)

## Current AI Detection Capabilities

The AI service can detect:

1. **XPath locators** - Primary locator strategy
2. **CSS selectors** - Alternative locator
3. **Element ID** - If available
4. **Element name** - If available
5. **Element class** - If available
6. **Visible text** - For buttons/links
7. **Element description** - AI-generated description

### Example AI-Detected Locators

```json
{
  "xpath": "//button[@id='login-btn' and contains(text(), 'Sign In')]",
  "css": "#login-btn",
  "id": "login-btn",
  "text": "Sign In",
  "ai_description": "Blue rectangular button in bottom-right of login form"
}
```

## Supported Actions

The AI detector automatically recognizes these actions from step descriptions:

| Action | Keywords | Generated Code |
|--------|----------|----------------|
| Click | click, press, tap | `element.Click()` |
| Enter | enter, type, input, fill | `element.SendKeys(data)` |
| Select | select, choose, pick | `SelectElement.SelectByText()` |
| Upload | upload, attach, browse | `element.SendKeys(filePath)` |
| Verify | verify, check, assert, confirm | `Assert.IsTrue()` |

## File Upload Support

For file uploads, specify the path in the instruction:

```
Upload file from /home/skammakattu/Downloads/new.jpg
```

The system will:
1. Detect `//input[@type='file']` element
2. Generate `fileInput.SendKeys("/home/skammakattu/Downloads/new.jpg")`

## Dropdown Selection

For dropdowns, you can specify:

**By index:**
```
Select 5th option from Type dropdown
```
Generates: `select.SelectByIndex(5)`

**By text:**
```
Select "Non-Clinical Staff" from Type dropdown
```
Generates: `select.SelectByText("Non-Clinical Staff")`

## Configuration

### API Keys (.env file)

```
GEMINI_API_KEY=AIzaSyAhkDZB7PhYnkZhs6z-7zivkbpPiIyvFUM
CLAUDE_API_KEY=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
DEFAULT_AI_PROVIDER=claude
```

### Provider Comparison

| Provider | Model | Best For |
|----------|-------|----------|
| Gemini | 2.0 Flash Exp | Fast, cost-effective, good accuracy |
| Claude | 3.5 Sonnet | Most accurate, best XPath quality |
| OpenAI | GPT-4o | Good balance, reliable |

**Recommendation:** Use **Claude** for best XPath locator quality.

## Troubleshooting

### Issue: Test generated with `//body` placeholders

**Cause:** Test was generated without AI detection

**Solution:** Use the Streamlit UI or ensure `element_detector.process_test_case()` is called

### Issue: Screenshot service not working

**Cause:** ChromeDriver not installed or Selenium issues

**Solution:**
```bash
# Install ChromeDriver
sudo apt-get update
sudo apt-get install chromium-chromedriver

# Or use webdriver-manager
pip install webdriver-manager
```

### Issue: AI detection returns generic locators

**Cause:** Screenshot quality or AI provider limitations

**Solution:**
1. Try Claude provider (most accurate)
2. Ensure screenshots are captured properly
3. Make step descriptions more specific

## Example: Complete Flow

```python
import os
from dotenv import load_dotenv
load_dotenv()

# 1. Parse CSV
parser = CSVParser()
test_cases = parser.parse_file(
    "approved_associates.csv",
    base_url="https://qaverity.veritystream.cloud/SingleInstanceHUB/AUTOQA/userlogin"
)

# 2. Initialize AI services
ai_service = AIService(
    provider="claude",
    api_key=os.getenv("CLAUDE_API_KEY")
)
screenshot_service = ScreenshotService()
element_detector = ElementDetector(ai_service, screenshot_service)
generator = TestCaseGenerator(namespace="AutomatedTests")

# 3. Generate tests with AI-detected locators
for test_case in test_cases:
    print(f"Processing: {test_case.name}")

    # AI detection happens here - screenshots captured, elements analyzed
    processed_test = element_detector.process_test_case(test_case)

    # Generate .NET test with real XPaths (not //body!)
    output_path = generator.generate_test_file(processed_test)

    print(f"✓ Generated: {output_path}")
    print(f"  Detected {len(processed_test.locators)} elements")
```

## Next Steps

To generate the Approved_Associates test with proper AI-detected XPaths:

1. **Create CSV file** with the test case instructions
2. **Run through Streamlit UI** with Claude provider
3. **System will automatically:**
   - Navigate and take screenshots
   - Use AI to find XPaths for every element
   - Generate fully functional test case

**The system is ready - no code changes needed!** Just use the proper generation flow through the UI or with `element_detector.process_test_case()`.
