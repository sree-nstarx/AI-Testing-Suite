# 🎯 How to Use - Complete Guide

## ⚡ Quick Start (2 Minutes)

### Step 1: Prepare Your CSV File

**Option A: Use the Ready Template**

1. Open: [`sample_inputs/READY_TO_USE_qaverity.csv`](sample_inputs/READY_TO_USE_qaverity.csv)

2. Replace these placeholders with YOUR actual credentials:
   - `PUT_YOUR_USERNAME_HERE` → Your QA Verity username
   - `PUT_YOUR_PASSWORD_HERE` → Your QA Verity password

3. Save the file

**Option B: Create Your Own CSV**

Create a CSV with these columns:
```csv
S.No,Test Case Description,Pre conditions,Test case Steps,Expected Results
1,Login Test,"URL: https://qaverity.veritystream.cloud/SingleInstanceHUB/AUTOQA/userlogin
Username: yourusername
Password: yourpassword","Enter credentials, click login",User logged in
```

### Step 2: Upload to Streamlit

1. **Open browser**: http://localhost:8501

2. **Navigate**:
   - Click on **"Input"** tab
   - Select **"CSV File"** option

3. **Upload**:
   - Click "Choose a CSV file"
   - Select your modified CSV file
   - File will be displayed for verification

4. **Configure** (optional):
   - Base URL: Leave empty (CSV has URLs)
   - .NET Namespace: `AutomatedTests` (default)

5. **Generate**:
   - Click **"🚀 Generate All Test Cases"** button
   - Wait 2-5 minutes (depends on number of test cases)

### Step 3: Monitor Progress

Watch the progress bar and status messages:
```
Processing test case 1/6: Login to QA Verity
Analyzing application...
Generating .NET test case...
✅ Test case generated successfully!
```

### Step 4: View Generated Tests

1. **Go to "Generated Tests" tab**

2. **You'll see**:
   - List of generated .cs files
   - Generated timestamp
   - Download buttons

3. **View Code**:
   - Expand any test case
   - See the complete .NET C# code
   - Download individual files

---

## 📂 Generated Files Location

All files are saved here:
```
/home/skammakattu/Downloads/SmokeTest Case Scripts/Aitesting_4/AItest_Streamlit/output/

test_cases/
├── Login_to_QA_Verity.cs
├── Dashboard_Verification_After_Login.cs
├── Navigation_Menu_Test.cs
├── Search_Functionality_Test.cs
├── User_Profile_Access_Test.cs
├── Logout_Test.cs
└── ElementLocators.cs

screenshots/
├── login_page.png
├── step_0_click.png
├── step_1_enter.png
└── ... (all screenshots with highlighted elements)

logs/
└── TestLog_*.html (HTML execution logs)
```

---

## 🔍 What Happens Behind the Scenes

### 1. **CSV Parsing**
```
Read CSV → Extract from "Pre conditions":
  ✓ URL: https://qaverity.veritystream.cloud/...
  ✓ Username: yourusername
  ✓ Password: yourpassword
  ✓ Test Steps: ["Enter credentials", "click login"]
```

### 2. **Browser Automation**
```
Launch Chrome → Navigate to URL → Capture Screenshot
```

### 3. **AI Element Detection (Fast!)**
```
Send Screenshot to Gemini 2.0 Flash →
ONE AI Call Detects:
  ✓ Username field XPath: //input[@id='username']
  ✓ Password field XPath: //input[@type='password']
  ✓ Login button XPath: //button[@type='submit']
```

### 4. **.NET Code Generation**
```csharp
[TestFixture]
public class Login_to_QA_Verity : BaseTest
{
    [Test]
    public void TestLogin()
    {
        // Navigate to URL (from CSV)
        driver.Navigate().GoToUrl("https://qaverity.veritystream.cloud/...");

        // Login (AI-detected XPaths)
        var usernameField = wait.Until(ExpectedConditions.ElementIsVisible(
            By.XPath("//input[@id='username']")));
        usernameField.SendKeys("yourusername"); // From CSV

        var passwordField = driver.FindElement(By.XPath("//input[@type='password']"));
        passwordField.SendKeys("yourpassword"); // From CSV

        var loginButton = driver.FindElement(By.XPath("//button[@type='submit']"));
        loginButton.Click();

        TakeScreenshot("after_login");

        // Continue with test steps from CSV...
    }
}
```

---

## 📊 Expected Timeline

### For 6 Test Cases (like the sample):

| Step | Duration | What's Happening |
|------|----------|------------------|
| Upload CSV | 1 second | File parsing |
| Test 1 (Login) | 60-90 sec | Navigate, screenshot, AI detection, generate code |
| Tests 2-6 | 30-60 sec each | Reuses login elements, faster |
| **Total** | **5-7 minutes** | All 6 tests generated |

### First test is slowest:
- Browser initialization
- Login element detection (AI call)
- Template generation

### Subsequent tests are faster:
- Reuses login elements
- Browser already open
- Templates cached

---

## ✅ Verify Generated Code

### Check 1: Login Code Present
Open any `.cs` file and verify it contains:
```csharp
// Navigate to URL
driver.Navigate().GoToUrl("https://qaverity.veritystream.cloud/...");

// Login process
var usernameField = wait.Until(ExpectedConditions.ElementIsVisible(...));
usernameField.SendKeys("yourusername");
```

### Check 2: Element Locators
Open `ElementLocators.cs` and verify:
```csharp
public static class username_field
{
    public static By XPath => By.XPath("//input[@id='username']");
    // AI Description: Located at top of login form...
}
```

### Check 3: Screenshots
Verify screenshots folder contains:
- `login_page.png` - Login page capture
- `step_*_highlighted.png` - Elements with red borders
- `after_login.png` - Post-login state

---

## 🎯 Running the Generated Tests

### Option 1: Visual Studio (Windows)

1. **Create New Project**:
   - File → New → Project
   - "NUnit Test Project (.NET Framework)"
   - Name: `QAVerityTests`

2. **Add Generated Files**:
   ```
   Project/
   ├── BaseTest.cs (copy from templates/)
   ├── Utils/
   │   └── TestLogger.cs (copy from templates/)
   └── Tests/
       ├── Login_to_QA_Verity.cs (from output/)
       ├── Dashboard_Verification.cs
       └── ElementLocators.cs
   ```

3. **Install NuGet Packages**:
   - Right-click project → Manage NuGet Packages
   - Install: NUnit, Selenium.WebDriver, Selenium.Support, ChromeDriver

4. **Build**: Ctrl+Shift+B

5. **Run Tests**: Test → Test Explorer → Run All

### Option 2: Command Line (.NET CLI)

```bash
# Create project
mkdir QAVerityTests && cd QAVerityTests
dotnet new nunit

# Add packages
dotnet add package Selenium.WebDriver
dotnet add package Selenium.Support
dotnet add package Selenium.WebDriver.ChromeDriver
dotnet add package DotNetSeleniumExtras.WaitHelpers

# Copy files
cp ../output/test_cases/*.cs .
cp ../templates/BaseTest.cs .
mkdir Utils && cp ../templates/TestLogger.cs Utils/

# Run
dotnet build
dotnet test
```

---

## 🔧 Troubleshooting

### Issue: "No credentials extracted"

**Check CSV format**:
```csv
✅ Correct:
Pre conditions,"URL: https://example.com
Username: admin
Password: pass123"

❌ Wrong:
Pre conditions,URL example.com user admin pass pass123
```

### Issue: "ChromeDriver error"

**Solution**:
```bash
# Check ChromeDriver installation
which chromedriver
chromedriver --version

# Reinstall if needed
sudo apt install chromium-chromedriver -y
```

### Issue: "AI detection failed"

**Check**:
1. API key is valid in sidebar
2. Internet connection active
3. Screenshots folder has images
4. Fallback locators will be used automatically

### Issue: "Generated test won't compile"

**Check**:
1. BaseTest.cs is in project
2. TestLogger.cs is in Utils/ folder
3. All NuGet packages installed
4. Namespace is "AutomatedTests"

---

## 💡 Pro Tips

### 1. **Organize Test Cases**
Group related tests in your CSV:
```csv
1,Login Test,...
2,Dashboard Test After Login,...
3,Menu Navigation After Login,...
4,Logout Test,...
```

### 2. **Use Descriptive Names**
```csv
✅ Good: "Login with Valid Credentials and Verify Dashboard"
❌ Bad: "Test1"
```

### 3. **Detailed Steps**
More detail = Better AI detection:
```csv
✅ Good: "Locate username field, Enter admin, Locate password field, Enter pass, Click login button"
❌ Bad: "Login"
```

### 4. **Verify Before Full Suite**
Start with 1-2 test cases, verify they work, then generate full suite.

### 5. **Review Generated XPaths**
Check `ElementLocators.cs` - AI generates production-ready locators, but review for your specific app.

---

## 📈 Scaling Up

### For Large Test Suites (50+ tests):

1. **Split CSV Files**: Create multiple smaller CSVs
   ```
   login_tests.csv (10 tests)
   dashboard_tests.csv (20 tests)
   user_management_tests.csv (20 tests)
   ```

2. **Process in Batches**: Upload and generate one CSV at a time

3. **Reuse Login Elements**: After first file, login locators are cached

4. **Organize Output**: Create folders in test project by feature

---

## ✅ Success Checklist

After generating tests, verify:

- [ ] All CSV rows generated .cs files
- [ ] Login code present in each test
- [ ] Username/password from CSV used in code
- [ ] ElementLocators.cs created
- [ ] Screenshots captured
- [ ] HTML logs generated
- [ ] .NET code compiles in Visual Studio
- [ ] Tests run successfully

---

## 🎉 You're Ready!

Your workflow:

1. **Edit CSV** → Add your credentials
2. **Upload** → In Streamlit UI
3. **Wait** → 5-7 minutes for generation
4. **Download** → .NET test files
5. **Run** → In Visual Studio
6. **Execute** → Automated tests!

**Access the UI now**: http://localhost:8501

**Start with**: `READY_TO_USE_qaverity.csv`

---

*Complete Usage Guide*
*AI Testing Suite v1.0*
