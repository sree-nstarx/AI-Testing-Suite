# Quick Test Guide - Screenshot Upload Fix

## ✅ Fixes Applied

1. **New comprehensive screenshot analysis** - AI now finds ALL elements on the page
2. **Increased token limit** - From 4096 to 8192 tokens
3. **Better error handling** - Graceful failures with detailed logs
4. **Enhanced prompt** - Explicit instructions to find 5-15+ elements

---

## 🚀 Quick Test (5 Minutes)

### Step 1: Open Frontend
```
http://localhost:3005
```

### Step 2: Navigate to Screenshot Upload
1. Click **"Input Test Cases"** tab
2. Click **"Screenshot Upload"** button (📸 icon)

### Step 3: Upload a Screenshot

**Option A: Use Existing Screenshot**
```bash
# Navigate to screenshots folder
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat/_Screenshots"
ls -la
```

Pick any screenshot with visible UI elements (buttons, inputs, etc.)

**Option B: Capture New Screenshot**
- Take a screenshot of any login page
- Or any form with multiple input fields

### Step 4: Fill in Details

**Mode:** Choose **"Generate Input Steps"** (easier to verify)

**Form:**
- **Test Name:** `Login Test`
- **URL:** `https://example.com/login`
- **Description:** `Test login functionality`

### Step 5: Upload & Generate

1. Drag and drop your screenshot
2. Verify preview appears
3. Click **"Generate Input Steps from 1 Screenshot(s)"**
4. Wait 30-60 seconds

### Step 6: Verify Results

**Expected Success:**
- ✅ Toast: "Input steps generated from 1 screenshot(s)! 📝"
- ✅ Toast: "Detected X UI elements" (X should be 5+)
- ✅ File downloads: `Login_Test_InputSteps.txt`

**Open Downloaded File:**
```txt
# Test Input Steps: Login Test

## Test Steps

### Screenshot 1 - UI Elements

**Step 1:** Enter email address in the 'Email' field
   - Element: Input field
   - Label/Name: Email

**Step 2:** Enter password in the 'Password' field
   - Element: Input field
   - Label/Name: Password

**Step 3:** Click the 'Sign In' button
   - Element: Button

... (more steps)

## Total Steps: 10
```

---

## 🔍 Detailed Verification

### Check Backend Logs

```bash
tail -f "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat/backend_8005.log"
```

**Look for:**
```
🔍 Analyzing screenshot 1/1
📝 AI Response (first 500 chars): {
  "elements": [
    {
      "step_number": 1,
      ...
✅ Successfully parsed JSON with 15 elements
   Found 15 elements in screenshot 1
✅ Total elements found: 15
```

**If you see this, it's working! ✅**

### Check Generated File

```bash
# Find the generated file
ls -lh "/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat/tests/smoke_tests/"*InputSteps.txt

# View content
cat tests/smoke_tests/Login_Test_InputSteps.txt
```

**Expected:** 5-20 steps with element details

---

## 🧪 Test Case Generation

### Repeat Steps 1-4 Above

**BUT Change Mode:**
- **Mode:** Select **"Generate Test Case"** instead

### Expected Results:

**Success Indicators:**
- ✅ Toast: "Test case generated from 1 screenshot(s)! 🎉"
- ✅ Toast: "Detected X UI elements"
- ✅ Test appears in **"Generated Tests"** tab

**Navigate to Generated Tests Tab:**
1. Click **"Generated Tests"** tab
2. Look for `Login_Test.cs`
3. Click to view code
4. Verify it contains:
   - Multiple `FillField()` calls
   - Multiple `ClickElement()` calls
   - Self-healing locator arrays

**Example Code You Should See:**
```csharp
// Step 1: Email address input field
FillField("Email Address", "test@example.com", new By[] {
    By.Name("email"),
    By.Id("email-input"),
    By.XPath("//input[@name='email']"),
    By.XPath("//label[contains(text(),'Email')]/following::input[1]"),
    By.CssSelector("input[name='email']")
});
```

---

## ❌ Troubleshooting

### Issue: "0 elements detected"

**Check:**
1. **Screenshot Quality:** Is it clear and high-resolution?
2. **API Key:** Is `ANTHROPIC_API_KEY` set?
   ```bash
   grep ANTHROPIC_API_KEY .env
   ```
3. **Backend Logs:** Any errors?
   ```bash
   tail -30 backend_8005.log
   ```

**Solution:**
- Use clearer screenshot with visible UI elements
- Ensure screenshot shows interactive elements (not loading screens)
- Verify API key is configured

### Issue: "500 Internal Server Error"

**Check Backend Logs:**
```bash
tail -50 backend_8005.log | grep -A 10 "Error"
```

**Common Causes:**
1. Claude API error
2. JSON parsing failed
3. File system permissions

**Solution:**
- Check if error message mentions API key
- Verify screenshot is valid image format
- Restart backend if needed

### Issue: "AI Element Detector not available"

**Solution:**
```bash
# Set API key
echo "ANTHROPIC_API_KEY=sk-ant-your-key-here" >> .env

# Restart backend
pkill -f api_server.py
cd backend && python api_server.py --port=8005 &
```

---

## 📊 Success Criteria

### ✅ Feature Working If:

1. **Elements Detected:** 5+ elements per screenshot
2. **Input Steps:** Generated file has multiple steps
3. **Test Case:** Generated .cs file has multiple actions
4. **No Errors:** No 500 errors in console/logs
5. **Toasts Display:** Success notifications appear

### Example Success Output:

**Backend Log:**
```
🔍 Analyzing screenshot 1/1
✅ Successfully parsed JSON with 18 elements
   Found 18 elements in screenshot 1
✅ Total elements found: 18
```

**Frontend Toast:**
```
✅ Input steps generated from 1 screenshot(s)! 📝
ℹ️ Detected 18 UI elements
```

**Downloaded File:**
```
## Total Steps: 18
```

---

## 🎯 Advanced Test: Multiple Screenshots

### Upload 3 Screenshots:

1. Screenshot of login page
2. Screenshot of dashboard
3. Screenshot of profile page

### Expected:
- Total elements: 20-50+
- Input steps span all 3 screenshots
- Test case includes navigation between pages

---

## 📝 Report Results

After testing, note:

**What Worked:**
- [ ] Elements detected (how many?)
- [ ] Input steps generated
- [ ] Test case generated
- [ ] No errors

**What Didn't Work:**
- [ ] Error messages (copy exact text)
- [ ] Number of elements (if 0)
- [ ] Screenshots tried

**Backend Log Sample:**
```bash
# Copy last 50 lines
tail -50 backend_8005.log > test_results_log.txt
```

---

## 🚀 Quick Status Check

```bash
# 1. Check backend is running
curl http://localhost:8005/api/health

# 2. Check frontend is accessible
curl -I http://localhost:3005

# 3. Check AI detector loaded
grep "AI Element Detector" backend_8005.log

# All should return success!
```

---

**Ready to test! Follow this guide and report any issues.** 🎉
