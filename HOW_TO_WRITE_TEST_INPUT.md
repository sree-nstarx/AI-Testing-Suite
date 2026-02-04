# 📝 How to Write Test Input to Avoid Build Errors

## ✅ Nvi_test Build Error Fixed!

**Issue:** Build error on line 146 - `ScreenshotImageFormat` does not exist in current context

**Root Cause:** The generated code used `ScreenshotImageFormat.Png` which doesn't exist in Selenium 4.x

**Fix Applied:** Changed line 146 from:
```csharp
screenshot.SaveAsFile(screenshotPath, ScreenshotImageFormat.Png);
```
To:
```csharp
screenshot.SaveAsFile(screenshotPath);
```

**Status:** ✅ Build now succeeds with 62 warnings, 0 errors

---

## 🎯 How to Write Proper Test Input

When generating test cases through the frontend, follow these guidelines to avoid build errors and runtime failures:

### 1. **Basic Test Input Format**

```
URL: https://example.com
Test Name: Example_Test
Description: Brief description of what this test does

Instructions:
1. Navigate to login page
2. Enter username: myuser@example.com
3. Enter password: mypassword
4. Click login button
5. Wait for dashboard to load
6. Verify user is logged in

Expected Result: User should be successfully logged in and see dashboard
```

---

### 2. **✅ Good Test Input Structure**

#### Example 1: Login Test (MedJourney)
```
URL: https://medjourney-dev.nstarxinc.com/signin
Test Name: MedJourney_Login
Description: Test login functionality

Instructions:
1. Navigate to signin page
2. Enter username in email field: shree_009
3. Enter password in password field: Shree@369
4. Click sign in button
5. Wait 5 seconds for page to load
6. Verify dashboard is visible
7. Take screenshot of dashboard

Expected Result: User successfully logged in, dashboard displayed
```

**Why this is good:**
- ✅ Clear step-by-step instructions
- ✅ Specific field descriptions (username field, password field)
- ✅ Explicit wait times specified
- ✅ Verification steps included
- ✅ Screenshot requests for evidence

---

#### Example 2: Form Submission Test
```
URL: https://example.com/form
Test Name: Contact_Form_Test
Description: Test contact form submission

Instructions:
1. Go to contact form page
2. Enter name in 'Name' field: John Doe
3. Enter email in 'Email' field: john@example.com
4. Enter message in 'Message' textarea: This is a test message
5. Click submit button
6. Wait 3 seconds
7. Verify success message appears
8. Verify message contains "Thank you"

Expected Result: Form submitted successfully, success message displayed
```

**Why this is good:**
- ✅ Specifies field types (field, textarea)
- ✅ Includes verification of specific text
- ✅ Clear wait times between actions

---

### 3. **❌ Bad Test Input Examples**

#### Bad Example 1: Too Vague
```
URL: https://example.com
Test Name: Test1
Description: Test the site

Instructions:
1. Login
2. Do stuff
3. Check if it works

Expected Result: It should work
```

**Why this is bad:**
- ❌ No specific field names
- ❌ No credentials provided
- ❌ "Do stuff" is not actionable
- ❌ No verification criteria

---

#### Bad Example 2: Missing Wait Times
```
URL: https://example.com/form
Test Name: Fast_Test
Description: Quick test

Instructions:
1. Enter data
2. Submit
3. Check result

Expected Result: Success
```

**Why this is bad:**
- ❌ No wait times (will cause race conditions)
- ❌ No specific selectors or field names
- ❌ Too generic, AI can't generate proper locators

---

### 4. **🔑 Key Elements for Good Test Input**

#### A. **Specific Field Identifiers**
Always describe fields clearly:

✅ **Good:**
- "Enter username in email field"
- "Click the 'Submit' button"
- "Enter text in the 'Message' textarea"
- "Select 'Sofia' from Voice dropdown"

❌ **Bad:**
- "Enter data"
- "Click button"
- "Type something"
- "Select option"

---

#### B. **Explicit Wait Times**
Always specify wait times after actions:

✅ **Good:**
- "Wait 3 seconds for page to load"
- "Wait 5 seconds after clicking login"
- "Thread.Sleep(2000) after entering password"

❌ **Bad:**
- "Wait for page"
- "Let it load"
- No wait specified

**Why:** Without explicit waits, Selenium will try to interact with elements before they're ready, causing "element not found" or "target frame detached" errors.

---

#### C. **Clear Verification Steps**
Always include what to verify:

✅ **Good:**
- "Verify dashboard is visible"
- "Verify URL contains '/dashboard'"
- "Verify success message contains 'Welcome'"
- "Verify dropdown shows 'Sofia' as selected"

❌ **Bad:**
- "Check if it worked"
- "Make sure it's correct"
- No verification

---

#### D. **Proper Credentials**
Always provide actual test credentials:

✅ **Good:**
- "Username: test@example.com"
- "Password: Test@123"
- "Email: shree_009"

❌ **Bad:**
- "Username: your_username"
- "Password: your_password"
- "Use your credentials"

---

### 5. **📋 Complete Template**

Use this template for your test inputs:

```
URL: [Full URL including https://]
Test Name: [Descriptive_Name_Without_Spaces]
Description: [One-line description of test purpose]

Instructions:
1. Navigate to [specific page]
2. Wait [X] seconds for page to load
3. Enter [value] in [field description] (e.g., email field, username field)
4. Enter [value] in [field description]
5. Click [button description] (e.g., Login button, Submit button)
6. Wait [X] seconds for [expected behavior]
7. Verify [specific condition]
8. Take screenshot
9. [Additional steps as needed]

Expected Result: [Specific expected outcome]
```

---

### 6. **🎯 Nvidia Test Example (Fixed)**

**Correct Input Format:**

```
URL: https://build.nvidia.com/explore/discover
Test Name: Nvidia_TTS_Test
Description: Test Nvidia Magpie TTS multilingual model

Instructions:
1. Navigate to Nvidia explore page
2. Wait 3 seconds
3. Click 'Accept' button for cookies if present
4. Wait 2 seconds
5. Click 'Log In' button in top right corner
6. Wait 3 seconds
7. Enter email: sreelakshmi.kammakattu@nstarxinc.com
8. Click 'Next' button
9. Wait 3 seconds
10. Enter password: ShreeKrishna@9
11. Click 'Log In' button
12. Wait 5 seconds for dashboard to load
13. Click on search bar
14. Enter search term: magpie-tts-multilingual
15. Press Enter
16. Wait 3 seconds
17. Click on 'magpie-tts-multilingual' result
18. Wait 4 seconds
19. Click 'Acknowledge' button if present
20. Wait 2 seconds
21. Click on Voice dropdown
22. Select 'Sofia' from dropdown
23. Wait 1 second
24. Click on Emotion dropdown
25. Select 'Happy' from dropdown
26. Wait 1 second
27. Enter text in Text input field: Welcome to AI Testing Suite
28. Take screenshot
29. Verify text field contains entered text

Expected Result: Successfully navigated through TTS model, selected voice and emotion, entered text
```

---

### 7. **🚫 Common Issues and How to Avoid Them**

#### Issue 1: "Target Frame Detached"
**Cause:** Page navigation or popup closes before action completes

**Solution:**
- Add longer wait times after login (5+ seconds)
- Wait after clicking buttons that trigger navigation
- Add explicit waits: "Wait 5 seconds after clicking login"

---

#### Issue 2: "Element Not Found"
**Cause:** Element hasn't loaded yet or wrong selector

**Solution:**
- Add wait times: "Wait 3 seconds for element to appear"
- Be more specific: "Click the blue 'Submit' button on the right side"
- Describe element location: "Click Login button in top right corner"

---

#### Issue 3: "Stale Element Reference"
**Cause:** Element was found but page reloaded

**Solution:**
- Re-find elements after page changes
- Add: "Wait for page to reload"
- Add: "Find element again after page loads"

---

#### Issue 4: Build Errors
**Common causes:**
- Using deprecated Selenium APIs
- Wrong method names
- Missing using statements

**Solution:**
- The AI will handle most of this
- If you see build errors, report them
- Avoid requesting very complex custom code

---

### 8. **✅ Quick Checklist Before Submitting Test Input**

Before generating your test case, verify:

- [ ] URL is complete and valid (starts with https://)
- [ ] Test name has no spaces (use underscores)
- [ ] All credentials are provided (no placeholders)
- [ ] Each step has specific field descriptions
- [ ] Wait times are specified (especially after clicks)
- [ ] Verification steps are included
- [ ] Expected result is clear and specific
- [ ] Steps are numbered and in logical order
- [ ] All button names and field names are specific

---

### 9. **📊 Summary: Do's and Don'ts**

#### ✅ **Do:**
- Use specific field names and button text
- Include explicit wait times (in seconds)
- Provide actual credentials
- Number your steps
- Include verification steps
- Describe element locations
- Request screenshots
- Be verbose and detailed

#### ❌ **Don't:**
- Use vague terms like "do stuff"
- Skip wait times
- Use placeholder credentials
- Rush through steps
- Skip verification
- Assume AI knows your website
- Be too brief

---

### 10. **🎯 Test Input Quality Levels**

#### ⭐ **Level 1: Basic (May cause errors)**
```
URL: example.com
Test: login
Do: login and check page
```

#### ⭐⭐⭐ **Level 3: Good (Should work)**
```
URL: https://example.com/login
Test Name: Login_Test
Instructions:
1. Enter username
2. Enter password
3. Click login
4. Verify logged in
```

#### ⭐⭐⭐⭐⭐ **Level 5: Excellent (Will work reliably)**
```
URL: https://example.com/login
Test Name: User_Login_Test
Description: Verify user can login successfully

Instructions:
1. Navigate to login page
2. Wait 2 seconds for page to load
3. Enter email in 'Email' field: test@example.com
4. Enter password in 'Password' field: Test@123
5. Click blue 'Login' button (top right of form)
6. Wait 5 seconds for dashboard to load
7. Verify URL contains '/dashboard'
8. Verify username 'Test User' appears in top right
9. Take screenshot of dashboard
10. Verify no error messages are displayed

Expected Result: User successfully logged in, redirected to dashboard, username visible
```

---

## 🎯 Final Notes

The **Nvi_test** build error has been fixed. The test now compiles successfully.

**To run the test:**
```bash
cd tests/smoke_tests
dotnet test --filter "FullyQualifiedName~Nvi_test"
```

**Remember:** Good test input = Reliable test generation = Fewer errors!
