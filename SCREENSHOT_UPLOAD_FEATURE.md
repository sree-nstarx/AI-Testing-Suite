# Screenshot Upload Feature - AI-Powered Test Generation

## Overview

The Screenshot Upload feature allows users to upload screenshots from their application and automatically generate test cases or input steps using AI-powered element detection. This feature uses Claude Vision API to analyze screenshots, detect UI elements, and create test automation code with self-healing locators.

## Features

### 1. **Dual Generation Modes**

#### 🧪 Test Case Mode
- Generates complete, executable C# test code
- Includes self-healing locators with multiple fallback strategies
- Inherits from EnhancedTestBase for automatic element highlighting
- Ready to run directly from the frontend
- Automatic iframe and dynamic element detection

#### 📝 Input Steps Mode
- Generates human-readable test input steps
- Perfect for manual testing or documentation
- Can be used as input in the "Plain Text" tab
- Automatically downloads as a formatted text file

### 2. **AI-Powered Element Detection**

The system uses Claude's Vision API to:
- Identify UI elements (buttons, inputs, dropdowns, checkboxes, etc.)
- Detect element attributes (name, id, placeholder, aria-label)
- Generate multiple locator strategies for each element
- Detect iframes and shadow DOM elements
- Identify dynamic elements requiring wait conditions

### 3. **Self-Healing Locators**

Each detected element gets multiple fallback strategies:
1. **ID locator** (highest priority)
2. **Name attribute**
3. **XPath with text content**
4. **Label-based XPath**
5. **CSS selector**
6. **ARIA attributes**

If one locator fails, the test automatically tries the next strategy.

### 4. **Multi-Screenshot Support**

- Upload up to **10 screenshots** per test
- Each screenshot represents a step in the test flow
- AI analyzes all screenshots sequentially
- Elements are merged into a complete test flow

## How to Use

### Step 1: Navigate to Input Tab

Click on the "Input Test Cases" tab in the frontend.

### Step 2: Select Screenshot Upload Method

Click the **"Screenshot Upload"** button in the input method selector.

![Screenshot Button](docs/screenshot_button.png)

### Step 3: Choose Generation Mode

Select one of two modes from the dropdown:

- **🧪 Generate Test Case (Executable C# Code)** - Creates runnable test code
- **📝 Generate Input Steps (Human-Readable)** - Creates formatted text document

### Step 4: Fill in Basic Information

Provide the following required fields:

- **Test Name** - Name of the test (e.g., "Login Flow Test")
- **Application URL** - The URL being tested (e.g., "https://example.com")
- **Test Description** (optional) - Describe what the test verifies

### Step 5: Upload Screenshots

**Drag and drop** or **click to select** screenshots:

- Supported formats: PNG, JPG, JPEG, GIF, WEBP
- Maximum: 10 screenshots
- Sequential order represents test flow steps

### Step 6: Preview and Remove

- Preview all uploaded screenshots in a grid layout
- Each screenshot shows as "Step 1", "Step 2", etc.
- Click **"Remove"** button to remove individual screenshots

### Step 7: Generate

Click the **"Generate"** button to start AI analysis:

- **Test Case Mode**: Test file is generated and appears in "Generated Tests" tab
- **Input Steps Mode**: Text file automatically downloads to your computer

## Backend API

### Endpoint: `POST /api/generate/screenshot`

#### Request Body

```json
{
  "screenshots": ["data:image/png;base64,...", "data:image/png;base64,..."],
  "testName": "Login Flow Test",
  "url": "https://example.com",
  "description": "Verify login functionality",
  "testType": "smoke",
  "generationMode": "test_case"
}
```

#### Parameters

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `screenshots` | array | Yes | Array of base64-encoded screenshots |
| `testName` | string | Yes | Name of the test |
| `url` | string | Yes | Application URL |
| `description` | string | No | Test description |
| `testType` | string | No | "smoke" or "regression" (default: "smoke") |
| `generationMode` | string | No | "test_case" or "input_steps" (default: "test_case") |

#### Response - Test Case Mode

```json
{
  "success": true,
  "mode": "test_case",
  "file_info": {
    "name": "Login_Flow_Test.cs",
    "path": "/path/to/test.cs",
    "testName": "Login Flow Test",
    "testType": "smoke",
    "timestamp": "2026-01-19T10:30:00",
    "url": "https://example.com",
    "description": "Verify login functionality",
    "aiGenerated": true,
    "elementsFound": 15,
    "analysisPath": "/path/to/analysis.json"
  },
  "message": "Test case generated from 3 screenshot(s)",
  "elements_detected": [
    {
      "step_number": 1,
      "description": "Username input field",
      "element_type": "input",
      "label": "Username",
      "locators": [...]
    }
  ]
}
```

#### Response - Input Steps Mode

```json
{
  "success": true,
  "mode": "input_steps",
  "file_info": {
    "name": "Login_Flow_Test_InputSteps.txt",
    "path": "/path/to/steps.txt",
    "testName": "Login Flow Test",
    "testType": "smoke",
    "timestamp": "2026-01-19T10:30:00"
  },
  "input_steps": "# Test Input Steps: Login Flow Test\n...",
  "elements_detected": [...],
  "message": "Input steps generated from 3 screenshot(s)"
}
```

## AI Element Detection

### AIElementDetector Class

Located in: `backend/ai_element_detector.py`

#### Key Methods

##### `analyze_screenshot(screenshot_path, test_steps)`
Analyzes a single screenshot using Claude Vision API.

**Returns:**
```python
{
  "elements": [
    {
      "step_number": 1,
      "description": "Username input field",
      "element_type": "input",
      "label": "Username",
      "location": "center-left",
      "attributes": {
        "type": "text",
        "placeholder": "Enter username",
        "name": "username"
      },
      "locators": [
        {"strategy": "name", "value": "username", "priority": 1},
        {"strategy": "xpath", "value": "//input[@name='username']", "priority": 2},
        {"strategy": "xpath_text", "value": "//label[text()='Username']/following::input", "priority": 3}
      ]
    }
  ],
  "page_info": {
    "has_iframe": false,
    "has_dynamic_elements": true
  }
}
```

##### `generate_test_code_from_screenshots(test_name, url, description, screenshots_analysis, namespace)`
Generates complete C# test code from multiple screenshot analyses.

**Example Output:**
```csharp
using System;
using System.Threading;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace MedJourneyTests.SmokeTests
{
    /// <summary>
    /// Test: Login Flow Test
    /// Description: Verify login functionality
    /// Generated from 3 screenshot(s) using AI element detection
    /// Features: Element highlighting, Self-healing locators, Iframe detection
    /// </summary>
    [TestFixture]
    public class Login_Flow_Test : EnhancedTestBase
    {
        private const string BaseUrl = "https://example.com";

        [Test]
        public void Login_Flow_Test_Test()
        {
            try
            {
                LogInstruction("Starting test: Login Flow Test");
                driver.Navigate().GoToUrl(BaseUrl);
                Thread.Sleep(2000);
                TakeScreenshot("00_PageLoad");

                // Step 1: Username input field
                LogInstruction("Step 1: Username input field");
                FillField("Username", "TestValue123", new By[] {
                    By.Name("username"),
                    By.XPath("//input[@name='username']"),
                    By.XPath("//label[contains(text(), 'Username')]/following::input[1]")
                });
                TakeScreenshot("01_Fill_Username");

                // Step 2: Password input field
                LogInstruction("Step 2: Password input field");
                FillField("Password", "TestValue123", new By[] {
                    By.Name("password"),
                    By.XPath("//input[@type='password']")
                });
                TakeScreenshot("02_Fill_Password");

                // Step 3: Login button
                LogInstruction("Step 3: Login button");
                ClickElement("Login button", new By[] {
                    By.XPath("//button[contains(text(), 'Login')]"),
                    By.Id("login-btn")
                });
                Thread.Sleep(1000);
                TakeScreenshot("03_Click_Login");

                TakeScreenshot("Final_Result");
                LogInstruction("Test completed successfully");
                Console.WriteLine("✅ Login Flow Test completed successfully!");
                Assert.Pass("Test completed successfully");
            }
            catch (Exception ex)
            {
                TakeScreenshot("Error_Final");
                LogInstruction($"Test failed: {ex.Message}");
                Console.WriteLine($"❌ Test failed: {ex.Message}");
                Assert.Fail($"Test failed: {ex.Message}");
            }
        }

        // SetUp, TearDown, and helper methods inherited from EnhancedTestBase
    }
}
```

##### `generate_input_steps_from_screenshots(test_name, url, description, screenshots_analysis)`
Generates human-readable test input steps.

**Example Output:**
```markdown
# Test Input Steps: Login Flow Test
Generated: 2026-01-19 10:30:00
URL: https://example.com

## Description
Verify login functionality

## Test Steps

### Screenshot 1 - UI Elements

**Step 1:** Enter text in the 'Username' field
   - Element: Input field
   - Label/Name: Username
   - Description: Username input field

**Step 2:** Enter password in the 'Password' field
   - Element: Input field
   - Label/Name: Password
   - Description: Password input field

**Step 3:** Click the 'Login' button
   - Element: Button
   - Description: Login button

### Screenshot 2 - UI Elements

**Step 4:** Interact with 'Dashboard' (link)
   - Element: link
   - Description: Navigate to dashboard

## Total Steps: 4

## Expected Result
All steps should execute successfully, and the test should complete without errors.

## Generated With
- AI-powered screenshot analysis
- Claude Vision API element detection
- Self-healing locator strategies
- Iframe and dynamic element detection

---
*These steps can be used as input for test case generation or manual testing.*
```

## File Structure

```
AItest_Streamlit_Regression_chat/
├── backend/
│   ├── api_server.py (NEW: /api/generate/screenshot endpoint)
│   └── ai_element_detector.py (NEW: generate_*_from_screenshots methods)
├── frontend/react-frontend/src/components/tabs/
│   └── InputTab.jsx (NEW: Screenshot upload UI)
└── tests/
    └── smoke_tests/ or regression_tests/
        └── [Generated_Test_Name].cs (Output)
```

## Example Workflow

### Scenario: Testing a Login Flow

1. **Capture Screenshots:**
   - Screenshot 1: Login page with username/password fields
   - Screenshot 2: After clicking login, showing dashboard
   - Screenshot 3: Profile page

2. **Upload to System:**
   - Select "Screenshot Upload" method
   - Choose "Generate Test Case" mode
   - Enter test name: "User Login Flow"
   - Enter URL: "https://myapp.com/login"
   - Drag and drop 3 screenshots

3. **AI Analysis:**
   - Claude Vision analyzes each screenshot
   - Detects: 2 input fields, 1 button, 2 links
   - Generates XPath, CSS, and ID locators for each
   - Creates self-healing locator arrays

4. **Generated Test:**
   - Complete C# test file created
   - Test appears in "Generated Tests" tab
   - Click "Run" to execute the test
   - View results, screenshots, and logs

5. **Alternative: Generate Input Steps:**
   - Change mode to "Generate Input Steps"
   - Upload same screenshots
   - Download formatted text document
   - Use in Plain Text tab or share with team

## Benefits

### 1. **Faster Test Creation**
- No manual coding required
- AI identifies elements automatically
- Multiple screenshots = complete test flow

### 2. **Robust Tests**
- Self-healing locators reduce maintenance
- Multiple fallback strategies per element
- Automatic iframe detection

### 3. **Dual Purpose**
- Generate executable tests OR
- Generate documentation/manual steps

### 4. **Team Collaboration**
- Non-technical users can upload screenshots
- Testers can generate input steps
- Developers get runnable code

### 5. **Visual Verification**
- Preview all screenshots before generation
- Ensure correct sequence
- Remove/reorder as needed

## Troubleshooting

### Issue: "AI Element Detector not available"

**Cause:** ANTHROPIC_API_KEY not configured

**Solution:**
```bash
export ANTHROPIC_API_KEY="your-api-key-here"
# Or add to .env file
echo "ANTHROPIC_API_KEY=your-api-key" >> backend/.env
```

### Issue: No elements detected

**Cause:** Screenshot quality too low or elements not visible

**Solution:**
- Use high-resolution screenshots (1920x1080 or higher)
- Ensure UI elements are fully visible
- Avoid cropped screenshots
- Include labels and context around elements

### Issue: Generated test fails to run

**Cause:** Element locators don't match actual page

**Solution:**
- Verify URL is correct
- Check if page structure changed
- Review generated XPath locators
- Add manual waits if elements load dynamically

### Issue: Upload fails or times out

**Cause:** Screenshots too large or too many files

**Solution:**
- Compress images before upload
- Use PNG or JPEG format
- Limit to 10 screenshots maximum
- Each screenshot should be < 5MB

## API Rate Limits

### Claude API (Anthropic)

- **Free tier:** 50 requests/day
- **Paid tier:** Higher limits based on plan
- Each screenshot analysis = 1 API call
- Uploading 5 screenshots = 5 API calls

### Recommendations

- Combine related steps in single screenshots
- Use "Input Steps" mode to save API calls
- Cache analysis results for reuse

## Security

### Screenshot Handling

- Screenshots are temporarily saved during processing
- Base64 data sent to Claude API over HTTPS
- Temporary files deleted after generation
- No screenshots stored permanently on server

### PII Protection

- AI analysis may detect sensitive data
- Use PII masking features in system
- Review generated tests before sharing
- Avoid screenshots with real user data

## Future Enhancements

### Planned Features

1. **Folder Upload:** Upload entire screenshot folders
2. **Video Recording:** Convert video to screenshots
3. **Annotation Tool:** Draw on screenshots to highlight elements
4. **Element Editing:** Manually adjust detected elements
5. **Template Library:** Save common patterns for reuse
6. **Batch Processing:** Generate multiple tests from folder structure

## Support

For issues or questions:

1. Check `/api/health` endpoint for system status
2. Review backend logs: `backend/test_generation.log`
3. Verify Claude API key is configured
4. Open issue at: [GitHub Issues](https://github.com/your-repo/issues)

## License

This feature is part of the AItest_Streamlit_Regression_chat suite and follows the same license.

---

**Generated with AI-Powered Screenshot Analysis** 📸🤖
