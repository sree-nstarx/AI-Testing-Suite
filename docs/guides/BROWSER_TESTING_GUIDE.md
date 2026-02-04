# Browser Testing Guide - Chrome Will Open!

## ✅ Browser Configuration

### NO HEADLESS MODE - Browser is VISIBLE! 

The generated tests are configured to show the browser window during execution:

```csharp
ChromeOptions options = new ChromeOptions();
options.AddArgument("--start-maximized");  // Opens maximized
options.AddArgument("--disable-notifications");  // No popups
// NO --headless argument = Browser VISIBLE!

driver = new ChromeDriver(options);
```

## 🚀 How to See Test Execution

### Step 1: Generate a Test
1. Go to **Input Tab**
2. Enter test details with a REAL URL:
   ```
   URL: https://www.google.com
   Test Name: GoogleSearchTest
   Description: Test Google search
   
   Instructions:
   1. Navigate to Google
   2. Enter search term "Selenium WebDriver"
   3. Click search button
   4. Verify results appear
   
   Expected Result: Search results displayed
   ```

### Step 2: Build & Run Tests
1. Go to **Generated Tests Tab**
2. Click **"Build & Run Tests"** button
3. Watch the console for:
   - 🔨 Building .NET project...
   - ✅ Build successful!
   - 🚀 Running tests...

### Step 3: Watch Chrome Browser Open
When the test runs, you will see:
1. **Chrome browser window opens** (maximized)
2. Browser navigates to the URL you specified
3. Test steps execute **visibly**
4. Elements **highlight** (yellow background + red border) when clicked
5. Browser stays open during entire test
6. Browser closes after test completes

## 📊 View Results

### Execution Results Tab
- Shows pass/fail metrics
- Pie chart visualization
- Individual test results
- Duration for each test

### Reports Tab (NEW!)
- **Screenshots Grid**: All captured images during test execution
- **Logs Sidebar**: List of all execution logs
- **Log Viewer**: Inline HTML log display (click a log to view)
- **Auto-refresh**: Updates every 10 seconds

## 🎯 What You'll See During Test Execution

```
1. Chrome opens (maximized window)
   ↓
2. Browser navigates to your URL
   ↓
3. For each test step:
   - Element highlights (yellow + red border)
   - Screenshot captured
   - Action performed (click/type/select)
   - 500ms pause (visible highlight)
   ↓
4. Final screenshot captured
   ↓
5. Browser closes
   ↓
6. Results displayed in React UI
```

## 🔍 Example: Google Search Test

When you run a Google search test, you'll SEE:

1. **Chrome opens** - Full window, maximized
2. **Navigate to google.com** - Page loads visibly
3. **Search box highlights** - Yellow background, red border for 500ms
4. **"Selenium WebDriver" types** - You see each character
5. **Search button highlights** - Yellow + red
6. **Button clicks** - Visible action
7. **Results page loads** - You see the results
8. **Screenshot captured** - Final state
9. **Browser closes** - Test complete

## 📸 Screenshots Captured

The system captures screenshots at:
- Initial page load
- After each step
- When elements are highlighted
- Final result
- On errors

All screenshots appear in:
- **Reports Tab** → Screenshots section
- Grid view with thumbnails
- Click to enlarge

## 📝 Execution Logs

HTML logs show:
- Timestamp for each action
- Color-coded entries (INFO/WARNING/ERROR)
- Screenshot references
- Element locators used
- Test pass/fail status

View logs in:
- **Reports Tab** → Logs section
- Select a log from the sidebar
- View inline in the right panel
- Or click "Open in New Tab"

## ⚙️ Configuration (Sidebar)

```
Browser: Chrome (selected)
Headless Mode: OFF (browser visible)
Implicit Wait: 10 seconds
Screenshots: Enabled
Element Highlighting: Enabled
```

## �� Troubleshooting

### Browser Not Opening?

1. **Check Chrome is installed:**
   ```bash
   google-chrome --version
   ```

2. **Check ChromeDriver is installed:**
   ```bash
   chromedriver --version
   ```

3. **Install if missing:**
   ```bash
   # Ubuntu/Debian
   sudo apt-get install google-chrome-stable
   
   # ChromeDriver (auto-installed by Selenium)
   # Or manually: https://chromedriver.chromium.org/
   ```

### Browser Opens But Closes Immediately?

- Check test has actual steps (not just comments)
- Verify URL is valid and accessible
- Check generated test file in Generated Tests tab
- Look for errors in Execution Results tab

### Can't See Element Highlighting?

- Highlighting duration: 500ms
- Watch carefully during fast execution
- Screenshots will show highlighted elements
- Check screenshots in Reports tab

## 📁 Where to Find Everything

```
output/
├── screenshots/           # All captured images
│   ├── initial_page_*.png
│   ├── step_1_*.png
│   └── final_result_*.png
│
├── logs/                  # HTML execution logs
│   └── TestName_Log_*.html
│
└── test_cases/           # Generated C# files
    └── GeneratedTests/
        └── YourTest.cs
```

## 🎓 Pro Tips

1. **Slow Down Execution**: Add wait time in sidebar (increase from 10s to 20s)
2. **Watch Element Highlighting**: 500ms flash shows exactly what's being clicked
3. **Check Screenshots**: If you missed it, screenshots capture every step
4. **View Logs**: HTML logs show complete execution timeline
5. **Debug Mode**: Keep browser open longer by adding breakpoints in generated code

## ✅ Summary

- ✅ Browser opens in NON-HEADLESS mode (visible)
- ✅ Window maximized automatically  
- ✅ Elements highlight before interaction (yellow + red)
- ✅ Screenshots captured at every step
- ✅ HTML logs with timestamps
- ✅ Reports tab shows everything inline
- ✅ Auto-refresh for real-time updates

**You WILL see the browser window and watch tests execute!**

The system is ready to go! Just:
1. Generate a test with a real URL
2. Click "Build & Run Tests"
3. Watch Chrome open and execute your test!
