# AI-Powered Test Generation Guide

## Overview
This guide explains the new AI-powered test generation system that uses Claude Vision API to automatically detect UI elements from screenshots and generate robust, self-healing test cases.

## Features

### 🤖 AI Element Detection
- Analyzes screenshots using Claude Vision API
- Automatically identifies buttons, inputs, dropdowns, checkboxes, and links
- Detects iframes, shadow DOM, and dynamic content
- Generates multiple locator strategies for each element

### 🔄 Self-Healing Locators
- Multiple fallback strategies for each element
- Priority-based locator selection
- Automatic retry with different locators if primary fails
- Reduces test maintenance burden

### 🎨 Visual Feedback
- Highlights elements before interaction (red border + yellow background)
- Smooth animations for element focus
- Auto-scrolls elements into view
- Visual confirmation of actions

### 📸 Organized Screenshot Management
- Automatic screenshot capture before/after each action
- Organized in test-specific folders with timestamps
- Proper naming: `TestName_Step_Description_YYYYMMDD_HHMMSS.png`
- Stored in: `tests/{test_type}/results/{TestName}/screenshots/`

### 📊 Comprehensive Logging
- HTML logs with timestamps
- Test execution reports
- Artifact organization by test name
- All results in one place per test

## Architecture

```
Backend Components:
├── ai_element_detector.py       # AI vision analysis
├── test_result_organizer.py     # Results management
└── api_server.py                # API endpoints

Test Base Classes:
├── tests/smoke_tests/generated/TestBase.cs
└── tests/regression_tests/generated/TestBase.cs

Generated Tests:
├── tests/smoke_tests/
│   ├── generated/               # Test .cs files
│   └── results/
│       └── {TestName}/
│           ├── screenshots/     # Timestamped screenshots
│           ├── logs/            # HTML logs
│           └── reports/         # Execution reports
└── tests/regression_tests/
    └── (same structure)
```

## How It Works

### 1. Screenshot Analysis

The AI analyzes your screenshot and identifies:
- **Element Type**: button, input, dropdown, etc.
- **Label/Text**: Visible text on or near the element
- **Location**: Position on the page
- **Attributes**: Placeholders, values, aria-labels
- **Multiple Locators**: ID, name, XPath, CSS selector

Example AI Response:
```json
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
        {"strategy": "xpath_text", "value": "//label[contains(text(),'Username')]/following::input[1]", "priority": 3}
      ],
      "requires_wait": false,
      "in_iframe": false
    }
  ]
}
```

### 2. Self-Healing Code Generation

For each element, the system generates code with multiple fallback locators:

```csharp
// Self-healing locator for: Username input field
IWebElement element = null;
string locatorUsed = "";

try {
    element = driver.FindElement(By.Name("username"));
    locatorUsed = "Name: username";
}
catch { try {
    element = driver.FindElement(By.XPath("//input[@name='username']"));
    locatorUsed = "XPath: //input[@name='username']";
}
catch { try {
    element = driver.FindElement(By.XPath("//label[contains(text(),'Username')]/following::input[1]"));
    locatorUsed = "XPath: //label[contains(text(),'Username')]...";
}
catch {
    throw new NoSuchElementException("Could not find element: Username input field using any locator strategy");
}}}

Console.WriteLine($"Found element using: {locatorUsed}");
```

### 3. Element Highlighting

Every interaction includes visual feedback:

```csharp
private void HighlightElement(IWebElement element)
{
    IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
    string originalStyle = element.GetAttribute("style");

    // Highlight with red border and yellow background
    js.ExecuteScript("arguments[0].setAttribute('style', arguments[1]);",
        element, "border: 3px solid red; background-color: yellow;");
    Thread.Sleep(500);

    // Restore original style
    js.ExecuteScript("arguments[0].setAttribute('style', arguments[1]);",
        element, originalStyle ?? "");
}
```

### 4. Screenshot Capture

Screenshots are automatically taken and organized:

```csharp
private void TakeScreenshot(string stepName)
{
    Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
    string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
    string filename = $"{TestName}_{stepName}_{timestamp}.png";

    // Organized path: tests/smoke_tests/results/TestName/screenshots/
    screenshot.SaveAsFile(filename);
    Console.WriteLine($"Screenshot saved: {filename}");
}
```

## API Endpoints

### 1. AI-Powered Test Generation

```http
POST /api/generate/ai-powered
Content-Type: application/json

{
  "url": "https://example.com",
  "testName": "LoginTest",
  "description": "Test user login functionality",
  "testSteps": "1. Enter username\n2. Enter password\n3. Click sign in",
  "screenshot": "/path/to/screenshot.png",  // or base64 encoded
  "testType": "smoke",
  "username": "testuser",
  "password": "testpass"
}
```

Response:
```json
{
  "success": true,
  "file_info": {
    "name": "LoginTest.cs",
    "path": "/path/to/tests/smoke_tests/generated/LoginTest.cs",
    "testName": "LoginTest",
    "testType": "smoke",
    "aiGenerated": true,
    "elementsFound": 3,
    "analysisPath": "/path/to/LoginTest_analysis.json"
  },
  "message": "Test case 'LoginTest' generated using AI element detection",
  "elements_detected": [...]
}
```

### 2. Get Test Artifacts

```http
GET /api/test-cases/artifacts/{test_type}/{test_name}
```

Returns all screenshots, logs, and reports for a specific test.

### 3. Get Tests by Type

```http
GET /api/test-cases/by-type
```

Returns organized lists of smoke and regression tests.

## Usage Examples

### Example 1: Generate Test from Screenshot

```bash
curl -X POST http://localhost:8002/api/generate/ai-powered \
  -H "Content-Type: application/json" \
  -d '{
    "url": "https://medjourney-dev.nstarxinc.com/signin",
    "testName": "LoginTest",
    "description": "Test login functionality",
    "testSteps": "1. Enter username\n2. Enter password\n3. Click sign in\n4. Verify dashboard loads",
    "screenshot": "/path/to/login-page.png",
    "testType": "smoke"
  }'
```

### Example 2: Using TestBase Class

Your generated tests inherit from TestBase for all the built-in features:

```csharp
using MedJourneyTests.SmokeTests;

namespace MedJourneyTests.SmokeTests
{
    [TestFixture]
    public class MyCustomTest : TestBase
    {
        [Test]
        public void MyCustomTest_Test()
        {
            try
            {
                driver.Navigate().GoToUrl("https://example.com");
                TakeScreenshot("PageLoad");

                // Find element with fallback locators
                IWebElement usernameField = FindElementWithFallback(
                    new[] {
                        By.Name("username"),
                        By.Id("username"),
                        By.XPath("//input[@type='text']")
                    },
                    "Username field"
                );

                // Enter text with highlighting and screenshots
                EnterText(usernameField, "testuser", "Username");

                Assert.Pass("Test completed");
            }
            catch (Exception ex)
            {
                TakeScreenshot("Error");
                Assert.Fail($"Test failed: {ex.Message}");
            }
        }
    }
}
```

## TestBase Methods Reference

### Element Interaction
- `HighlightElement(element, description)` - Highlight with visual feedback
- `ClickElement(element, description)` - Click with highlight and screenshots
- `EnterText(element, text, description)` - Enter text with feedback
- `SelectDropdown(element, option, description)` - Select dropdown option

### Element Finding
- `FindElementWithFallback(locators[], description)` - Try multiple locators
- `WaitForElement(locator, timeout)` - Wait for element to be visible

### Screenshot & Logging
- `TakeScreenshot(stepName)` - Capture and save screenshot
- `LogToFile(message, logType)` - Write to HTML log

### Special Cases
- `SwitchToFrameIfNeeded(frameName, frameIndex)` - Handle iframes
- All screenshots/logs automatically organized by test name

## File Naming Conventions

### Generated Tests
- Format: `TestName.cs`
- Location: `tests/{test_type}/generated/`

### Screenshots
- Format: `TestName_StepDescription_YYYYMMDD_HHMMSS.png`
- Location: `tests/{test_type}/results/{TestName}/screenshots/`

### Logs
- Format: `TestName_Log_YYYYMMDD_HHMMSS.html`
- Location: `tests/{test_type}/results/{TestName}/logs/`

### Reports
- Format: `TestName_Report_YYYYMMDD_HHMMSS.html`
- Location: `tests/{test_type}/results/{TestName}/reports/`

## Configuration

### Environment Variables

```bash
# Required for AI-powered generation
export ANTHROPIC_API_KEY=your_api_key_here
```

### Frontend Integration

The frontend dropdown now filters tests by type:
- **All Tests**: Shows all smoke and regression tests
- **Smoke Tests**: Shows only smoke tests
- **Regression Tests**: Shows only regression tests

Each test displays badges for:
- Test type (SMOKE/REGRESSION)
- Number of logs
- Number of screenshots

## Benefits

### 1. Reduced Maintenance
- Self-healing locators reduce test breakage
- Multiple fallback strategies per element
- Automatic recovery from UI changes

### 2. Better Debugging
- Visual feedback shows exactly what's being tested
- Screenshots capture every step
- Organized artifacts make issue investigation easy

### 3. AI-Powered Accuracy
- Claude Vision identifies elements humans might miss
- Suggests multiple locator strategies
- Detects iframes, shadow DOM, and complex scenarios

### 4. Organized Results
- Each test has its own folder
- Timestamped artifacts allow tracking changes over time
- Easy to find specific test execution data

### 5. Standardized Tests
- All tests inherit from TestBase
- Consistent patterns across test suite
- Built-in best practices

## Troubleshooting

### Issue: AI Element Detection Fails
**Solution**: Ensure ANTHROPIC_API_KEY is set and screenshot is clear

### Issue: Element Not Found
**Check**:
1. Element analysis JSON file (`TestName_analysis.json`)
2. Console output showing which locator was tried
3. Screenshots to verify element exists

### Issue: Screenshots Not Saving
**Check**:
1. Results directory permissions
2. Disk space
3. Console output for error messages

### Issue: Test Name Mismatch
**Solution**: The sanitized test name (alphanumeric + underscores) is used for all file operations. Check `TestName` property in generated code.

## Future Enhancements

- Compare screenshots across test runs
- Visual regression testing
- Performance metrics tracking
- AI-powered test result analysis
- Automatic test healing suggestions
- Cross-browser testing support
- Parallel test execution
