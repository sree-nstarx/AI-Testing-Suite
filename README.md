# 🤖 AI Testing Suite

Enterprise-level AI-powered test case generator for .NET with Streamlit UI

## 📋 Overview

This AI Testing Suite automatically generates .NET C# test cases from natural language descriptions, CSV files, or JSON inputs. It uses AI (Gemini/Claude/OpenAI) to:

- 🔍 Detect web elements automatically
- 📸 Capture screenshots with highlighted elements
- 🎯 Generate robust XPath and CSS selectors
- 📝 Create production-ready .NET test cases
- 📊 Generate HTML logs and reports

## 🏗️ Architecture

```
Frontend: Streamlit (Python) - Interactive UI for input
Backend: AI Services - Element detection and analysis
Output: .NET C# Test Cases - Production-ready test automation
```

## 📁 Folder Structure

```
AItest_Streamlit/
├── app.py                          # Main Streamlit application
├── requirements.txt                # Python dependencies
├── .env.example                    # Environment variables template
│
├── src/
│   ├── ui/
│   │   └── main_ui.py             # Streamlit UI components
│   │
│   ├── services/
│   │   ├── ai_service.py          # AI provider integration (Gemini/Claude/OpenAI)
│   │   ├── screenshot_service.py  # Screenshot capture with Selenium
│   │   └── element_detector.py    # AI-powered element detection
│   │
│   ├── generators/
│   │   ├── test_case_generator.py # .NET C# test case generator
│   │   └── locators_generator.py  # Element locators repository generator
│   │
│   ├── models/
│   │   └── test_case.py           # Test case data models
│   │
│   └── utils/
│       ├── csv_parser.py          # CSV input parser
│       └── logger.py              # HTML logging utility
│
├── templates/                      # .NET supporting files
│   ├── BaseTest.cs                # Base class for all tests
│   ├── TestLogger.cs              # .NET logging utility
│   ├── AutomatedTests.csproj      # .NET project file
│   └── packages.config            # NuGet packages
│
├── sample_inputs/                  # Sample test case files
│   ├── sample_test_cases.csv
│   └── sample_test_cases.json
│
├── config/                         # Configuration files
│
└── output/                         # Generated files
    ├── test_cases/                # Generated .NET test files (.cs)
    ├── screenshots/               # Element screenshots
    ├── logs/                      # HTML execution logs
    └── reports/                   # Test reports
```

## 🚀 Quick Start

### Prerequisites

1. **Python 3.8+**
2. **.NET Framework 4.8 or .NET 6+** (for running generated tests)
3. **Google Chrome** (for Selenium automation)
4. **AI API Key** (Gemini, Claude, or OpenAI)

### Installation

1. **Clone or navigate to the project directory**

```bash
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/Aitesting_4/AItest_Streamlit"
```

2. **Install Python dependencies**

```bash
pip install -r requirements.txt
```

3. **Set up environment variables**

```bash
cp .env.example .env
# Edit .env and add your API keys
```

4. **Get API Keys**

   - **Gemini**: https://makersuite.google.com/app/apikey
   - **Claude**: https://console.anthropic.com/
   - **OpenAI**: https://platform.openai.com/api-keys

### Running the Application

```bash
streamlit run app.py
```

The application will open in your browser at `http://localhost:8501`

## 📖 Usage Guide

### Method 1: Plain Text Input

1. Select "Plain Text" input method
2. Enter application URL
3. Enter test credentials (if needed)
4. Describe your test in natural language
5. Click "Generate Test Case"

**Example:**
```
URL: https://example.com
Test Name: Login Test
Instructions:
1. Navigate to login page
2. Enter username "testuser"
3. Enter password "password123"
4. Click login button
5. Verify dashboard is displayed
```

### Method 2: CSV File Upload

1. Select "CSV File" input method
2. Prepare CSV with columns:
   - S.No
   - Test Case Description
   - Pre conditions
   - Test case Steps
   - Expected Results

3. Upload the CSV file
4. Enter base URL
5. Click "Generate All Test Cases"

**Sample CSV:**

| S.No | Test Case Description | Pre conditions | Test case Steps | Expected Results |
|------|----------------------|----------------|-----------------|------------------|
| 1 | Login Test | Navigate to https://example.com | Enter username<br>Enter password<br>Click login | User logged in successfully |

### Method 3: JSON File Upload

1. Select "JSON File" input method
2. Prepare JSON file:

```json
{
  "test_cases": [
    {
      "id": 1,
      "name": "Login Test",
      "preconditions": "Navigate to https://example.com",
      "steps": ["Enter username", "Enter password", "Click login"],
      "expected_result": "User logged in"
    }
  ]
}
```

3. Upload JSON file
4. Click "Generate All Test Cases"

## 🎯 Generated .NET Test Cases

### Output Structure

Each test case generates:

1. **{TestName}.cs** - Complete NUnit test class
2. **ElementLocators.cs** - Repository of all element locators
3. **Screenshots/** - Element screenshots with highlights
4. **Logs/** - HTML execution logs

### Example Generated Test Case

```csharp
[TestFixture]
public class LoginTest : BaseTest
{
    [Test]
    public void TestLogin()
    {
        // Navigate to application
        NavigateToUrl("https://example.com");

        // Enter username
        var usernameField = wait.Until(ExpectedConditions.ElementIsVisible(
            By.XPath("//input[@id='username']")));
        HighlightElement(usernameField);
        usernameField.SendKeys("testuser");

        // Enter password
        var passwordField = driver.FindElement(By.XPath("//input[@type='password']"));
        HighlightElement(passwordField);
        passwordField.SendKeys("password123");

        // Click login button
        var loginButton = driver.FindElement(By.XPath("//button[@type='submit']"));
        loginButton.Click();

        TakeScreenshot("after_login");
        Assert.Pass("Test completed successfully");
    }
}
```

## 🔧 Running Generated .NET Tests

### Option 1: Visual Studio

1. Open Visual Studio
2. Create new **Class Library (.NET Framework 4.8)** project
3. Copy generated files from `output/test_cases/` to project
4. Copy `templates/BaseTest.cs` and `templates/TestLogger.cs` to project
5. Install NuGet packages:
   ```
   NUnit
   NUnit3TestAdapter
   Selenium.WebDriver
   Selenium.Support
   Selenium.WebDriver.ChromeDriver
   DotNetSeleniumExtras.WaitHelpers
   ```
6. Build and run tests using **Test Explorer**

### Option 2: Command Line (dotnet CLI)

```bash
# Navigate to test project directory
cd output/test_cases/

# Restore packages
dotnet restore

# Build project
dotnet build

# Run tests
dotnet test
```

### Option 3: NUnit Console Runner

```bash
# Install NUnit Console
# Download from: https://github.com/nunit/nunit-console/releases

# Run tests
nunit3-console.exe AutomatedTests.dll
```

## ⚙️ Configuration

### Streamlit UI Configuration

- **AI Provider**: Gemini, Claude, or OpenAI
- **Browser**: Chrome, Firefox, Edge
- **Headless Mode**: Run browser in background
- **Implicit Wait**: Default wait time for elements
- **Screenshot Settings**: Capture and highlight options

### Modifying Generated Tests

All generated test cases inherit from `BaseTest.cs`, which provides:

- `NavigateToUrl(url)` - Navigate to URL
- `ClickElement(locator, name)` - Click with highlighting
- `EnterText(locator, text, name)` - Enter text in field
- `VerifyElementVisible(locator, name)` - Verify element is displayed
- `TakeScreenshot(name)` - Capture screenshot
- `HighlightElement(element)` - Highlight element with red border

## 📊 Logs and Reports

### HTML Execution Logs

Located in `output/logs/`, includes:
- Timestamp for each action
- Info/Warning/Error levels
- Detailed execution trace
- Color-coded for easy reading

### Screenshots

Located in `output/screenshots/`, organized by test name:
- Initial page state
- Before/after each action
- Highlighted elements
- Error screenshots

### Test Reports

Located in `output/reports/`:
- Test execution summary
- Pass/Fail statistics
- Execution time
- Visual charts

## 🤖 AI Features

### Element Detection

The AI analyzes screenshots to:
- Identify interactive elements (buttons, inputs, links)
- Generate robust XPath selectors
- Create fallback CSS selectors
- Provide natural language descriptions

### Smart Locator Strategy

1. **AI Vision Analysis** - Understands element context
2. **XPath Generation** - Creates reliable XPath expressions
3. **CSS Selector Backup** - Provides alternative locators
4. **ID/Name Detection** - Uses fastest locators when available

### Adaptive Learning

The AI adapts to:
- Different UI frameworks (React, Angular, Vue)
- Dynamic IDs and classes
- Shadow DOM elements
- Iframes and nested structures

## 🔍 Troubleshooting

### Issue: API Key Error

**Solution**: Ensure API key is correctly set in sidebar or `.env` file

### Issue: Element Not Found

**Solution**:
- AI generates multiple locator strategies
- Check `ElementLocators.cs` for alternative locators
- Increase implicit wait time in settings

### Issue: Screenshot Capture Fails

**Solution**:
- Ensure Chrome/ChromeDriver is installed
- Check browser permissions
- Try disabling headless mode

### Issue: Generated Test Won't Compile

**Solution**:
- Ensure all NuGet packages are installed
- Copy `BaseTest.cs` and `TestLogger.cs` to project
- Check namespace matches your project

## 📚 Advanced Features

### Custom Element Locator Strategies

Edit `element_detector.py` to add custom detection logic:

```python
def detect_custom_element(self, description):
    # Your custom logic here
    pass
```

### Custom .NET Test Templates

Modify `test_case_generator.py` to customize generated test structure:

```python
def _generate_custom_step(self, step):
    # Your custom code generation
    pass
```

### Batch Processing

Process multiple CSV/JSON files:

```python
import glob
for file in glob.glob("inputs/*.csv"):
    process_csv(file)
```

## 🤝 Contributing

To extend the AI Testing Suite:

1. **Add new AI provider**: Implement in `ai_service.py`
2. **Add new browser**: Update `screenshot_service.py`
3. **Custom templates**: Modify files in `templates/`
4. **New output formats**: Extend `generators/`

## 📄 License

This project is for enterprise use. Modify as needed for your organization.

## 🆘 Support

For issues or questions:
- Check the troubleshooting section
- Review sample files in `sample_inputs/`
- Examine generated code in `output/test_cases/`

## 🎉 Features Summary

✅ Natural language test case input
✅ CSV/JSON bulk import
✅ AI-powered element detection
✅ Automatic screenshot capture
✅ Element highlighting
✅ Robust XPath generation
✅ .NET C# test case generation
✅ NUnit framework integration
✅ HTML logs and reports
✅ Multiple AI provider support
✅ Headless browser option
✅ Production-ready code

---

**Generated by AI Testing Suite** | Built with ❤️ using Streamlit, Selenium, and AI
