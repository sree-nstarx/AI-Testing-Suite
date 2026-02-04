# Testing the Screenshot Upload Feature

## Quick Test Guide

### Prerequisites

1. **Backend Running:**
   ```bash
   cd backend
   python3 api_server.py
   ```

2. **Frontend Running:**
   ```bash
   cd frontend/react-frontend
   npm install
   npm run dev
   ```

3. **Environment Variable Set:**
   ```bash
   export ANTHROPIC_API_KEY="your-api-key-here"
   ```

### Test Scenario 1: Generate Test Case from Screenshots

#### Steps:

1. **Navigate to Frontend:**
   - Open browser to `http://localhost:5173`

2. **Go to Input Tab:**
   - Click "Input Test Cases" tab

3. **Select Screenshot Upload:**
   - Click the "Screenshot Upload" button (with camera icon)

4. **Configure:**
   - **Generation Mode:** Select "🧪 Generate Test Case (Executable C# Code)"
   - **Test Name:** Enter "MedJourney Login Test"
   - **Application URL:** Enter "https://medjourney-dev.nstarxinc.com/signin"
   - **Description:** "Verify user can login with valid credentials"

5. **Upload Screenshots:**
   - Use screenshots from: `/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat/_Screenshots/`
   - Upload 2-3 screenshots showing:
     - Login page
     - After login (dashboard)
     - Profile or other page

6. **Preview:**
   - Verify screenshots appear in preview grid
   - Check they're in correct order (Step 1, Step 2, etc.)

7. **Generate:**
   - Click "Generate Test Case from X Screenshot(s)" button
   - Wait for progress bar (30-60 seconds)

8. **Verify:**
   - Toast notification: "Test case generated from X screenshot(s)! 🎉"
   - Toast notification: "Detected N UI elements"
   - Test appears in "Generated Tests" tab

9. **Check Output:**
   - Navigate to "Generated Tests" tab
   - Find "MedJourney_Login_Test.cs"
   - Click to view code
   - Verify it contains:
     - Proper namespace
     - EnhancedTestBase inheritance
     - FillField() calls for inputs
     - ClickElement() calls for buttons
     - Self-healing locator arrays

10. **Run Test:**
    - Click "Run" button
    - Monitor execution in "Execution Results" tab
    - Check for pass/fail status

### Test Scenario 2: Generate Input Steps from Screenshots

#### Steps:

1. **Select Screenshot Upload Method** (same as above)

2. **Configure:**
   - **Generation Mode:** Select "📝 Generate Input Steps (Human-Readable)"
   - **Test Name:** "Portfolio Document Upload"
   - **Application URL:** "https://medjourney-dev.nstarxinc.com/portfolio"

3. **Upload Screenshots:**
   - Upload screenshots showing:
     - Portfolio page
     - Document upload form
     - Success message

4. **Generate:**
   - Click "Generate Input Steps from X Screenshot(s)"

5. **Verify:**
   - Toast: "Input steps generated from X screenshot(s)! 📝"
   - File automatically downloads: `Portfolio_Document_Upload_InputSteps.txt`

6. **Check Downloaded File:**
   - Open the .txt file
   - Verify format:
     ```
     # Test Input Steps: Portfolio Document Upload
     Generated: [timestamp]
     URL: https://medjourney-dev.nstarxinc.com/portfolio

     ## Description
     [description]

     ## Test Steps

     ### Screenshot 1 - UI Elements

     **Step 1:** Enter text in the 'Institution Name' field
        - Element: Input field
        - Label/Name: Institution Name

     **Step 2:** Click the 'Upload Document' button
        - Element: Button

     ...
     ```

7. **Use Input Steps:**
   - Copy content from .txt file
   - Navigate to "Plain Text" input method
   - Paste into "Test Instructions" field
   - Generate a full test case from these steps

### Test Scenario 3: Multiple Screenshots with Complex Flow

#### Steps:

1. **Prepare Multiple Screenshots:**
   - Take 5-8 screenshots covering complete flow:
     - Step 1: Login page
     - Step 2: Dashboard
     - Step 3: Navigate to Medical School section
     - Step 4: Click "Add New Entry"
     - Step 5: Fill form fields
     - Step 6: Upload certificate
     - Step 7: Submit
     - Step 8: Verification page

2. **Upload All Screenshots:**
   - Drag and drop all 8 files at once
   - Verify all appear in preview grid

3. **Remove/Reorder:**
   - Click "Remove" on any incorrect screenshot
   - Re-upload if needed (order matters)

4. **Generate Test Case:**
   - Should detect 15+ UI elements
   - Creates comprehensive test with all steps

5. **Verify Generated Test:**
   - Check step numbers match screenshot count
   - Verify logical flow (Step 1 → Step 2 → ... → Step 8)
   - Ensure proper waits between steps

### Backend API Test (using curl)

#### Test 1: Health Check

```bash
curl http://localhost:8000/api/health
```

**Expected:**
```json
{
  "status": "healthy",
  "ollama_available": true,
  "pii_detector_available": true
}
```

#### Test 2: Generate from Screenshot (Mock)

```bash
# Convert screenshot to base64
base64 /path/to/screenshot.png > screenshot_base64.txt

# Send request
curl -X POST http://localhost:8000/api/generate/screenshot \
  -H "Content-Type: application/json" \
  -d '{
    "screenshots": ["data:image/png;base64,'$(cat screenshot_base64.txt)'"],
    "testName": "Test Case",
    "url": "https://example.com",
    "description": "Test description",
    "testType": "smoke",
    "generationMode": "test_case"
  }'
```

**Expected:**
```json
{
  "success": true,
  "mode": "test_case",
  "file_info": {
    "name": "Test_Case.cs",
    "path": "/path/to/Test_Case.cs",
    ...
  },
  "message": "Test case generated from 1 screenshot(s)",
  "elements_detected": [...]
}
```

## Expected Results

### Test Case Mode

✅ **Generated File:**
- Location: `tests/smoke_tests/generated/[Test_Name].cs`
- Format: Valid C# code
- Namespace: `MedJourneyTests.SmokeTests` or `MedJourneyTests.RegressionTests`
- Inheritance: `EnhancedTestBase`

✅ **Test Structure:**
```csharp
[TestFixture]
public class Test_Name : EnhancedTestBase
{
    [Test]
    public void Test_Name_Test()
    {
        // Navigate to URL
        // For each element:
        //   - FillField() or ClickElement() with self-healing locators
        //   - TakeScreenshot()
        // Assert.Pass()
    }
}
```

✅ **Features:**
- Self-healing locators (3-5 strategies per element)
- Element highlighting (inherited)
- Screenshot capture at each step
- Organized logs
- Execution time tracking

### Input Steps Mode

✅ **Downloaded File:**
- Format: Markdown-style text file
- Name: `[Test_Name]_InputSteps.txt`
- Content: Human-readable steps with element details

✅ **File Content:**
```
# Test Input Steps: [Name]
Generated: [timestamp]
URL: [url]

## Description
[description]

## Test Steps

### Screenshot 1 - UI Elements

**Step 1:** [Action] in the '[Element Label]' field
   - Element: [Type]
   - Label/Name: [Label]
   - Description: [Description]

...

## Total Steps: [N]

## Expected Result
All steps should execute successfully

## Generated With
- AI-powered screenshot analysis
- Claude Vision API element detection
- Self-healing locator strategies
- Iframe and dynamic element detection
```

## Common Issues & Solutions

### Issue 1: "AI Element Detector not available"

**Symptoms:**
- Error 503 from API
- Toast notification with error

**Fix:**
```bash
# Check if ANTHROPIC_API_KEY is set
echo $ANTHROPIC_API_KEY

# If empty, set it
export ANTHROPIC_API_KEY="sk-ant-..."

# Restart backend
cd backend
python3 api_server.py
```

### Issue 2: Screenshots not uploading

**Symptoms:**
- Dropzone not accepting files
- No preview showing

**Fix:**
- Verify file format (PNG, JPG, JPEG, GIF, WEBP)
- Check file size (< 10MB each)
- Clear browser cache
- Check browser console for errors

### Issue 3: No elements detected

**Symptoms:**
- Toast: "Detected 0 UI elements"
- Generated test has no steps

**Fix:**
- Use higher resolution screenshots
- Ensure UI elements are visible and not cropped
- Verify screenshot shows interactive elements (not loading screens)
- Check Claude API response in backend logs

### Issue 4: Generated test won't compile

**Symptoms:**
- Build errors in "Generated Tests" tab
- CS errors shown

**Fix:**
```bash
# Check namespace
grep "namespace" tests/smoke_tests/generated/[Test_Name].cs
# Should be: MedJourneyTests.SmokeTests

# Verify EnhancedTestBase exists
ls tests/smoke_tests/EnhancedTestBase.cs

# Build manually
cd tests/smoke_tests
dotnet build
```

### Issue 5: Test generated but won't run

**Symptoms:**
- Test appears in list but Run button fails
- Execution error

**Fix:**
- Check URL is accessible
- Verify element locators match actual page
- Review generated XPaths in code
- Add manual waits if page loads slowly

## Success Criteria

✅ **Feature is working if:**

1. Screenshot upload button appears in Input Tab
2. Dropzone accepts image files
3. Preview grid shows uploaded screenshots
4. Generation mode dropdown has 2 options
5. Generate button creates either:
   - C# test file in tests/smoke_tests/generated/
   - Text file download with input steps
6. Generated test appears in "Generated Tests" tab
7. Test can be run from frontend
8. Execution results appear in "Execution Results" tab
9. Element detection info shows in toast notifications
10. No console errors in browser or backend logs

## Performance Benchmarks

- **Upload time:** < 2 seconds for 5 screenshots
- **AI analysis:** 10-20 seconds per screenshot
- **Total generation:** 30-90 seconds for 5 screenshots
- **File creation:** < 1 second
- **Frontend response:** Immediate (non-blocking)

## Next Steps After Testing

1. **Document any bugs** found during testing
2. **Create example screenshots** for demo
3. **Update user documentation** with screenshots
4. **Train team** on new feature
5. **Monitor API usage** (Claude API calls)
6. **Collect feedback** from users
7. **Plan enhancements** based on feedback

---

**Test completed:** ✅ or ❌
**Date:** ___________
**Tester:** ___________
**Notes:** ___________
