# Test Reports Display in Frontend - User Guide

## Date: 2025-12-16

---

## ✅ **TEST REPORTS NOW AVAILABLE IN FRONTEND!**

The test execution reports, screenshots, and HTML logs are now fully integrated into the frontend and accessible through the **Reports** tab.

---

## 🎯 **How to Access Test Reports**

### 1. **Navigate to Reports Tab**

1. Open your browser: `http://localhost:3000`
2. Click on the **"Reports"** tab in the navigation (📊 icon)
3. The Reports page will load automatically

### 2. **View Screenshots**

**Location**: Left side of Reports page

**Features**:
- 📸 All test screenshots displayed in a grid
- Click any screenshot to view full-size
- Shows screenshot name and timestamp
- Auto-refreshes every 10 seconds
- Most recent screenshots appear first

**Screenshots Include**:
- Step-by-step test execution screenshots
- Error screenshots (if any)
- Final result screenshots
- Security-sensitive screenshots (SSN/NRMP - currently unblurred, fix pending)

**Current Screenshot Count**: 267MB+ of screenshots from all test runs

### 3. **View HTML Test Logs**

**Location**: Right side of Reports page

**Features**:
- 📄 List of all HTML test execution logs
- Sorted by date (most recent first)
- Click any log to view inline in iframe
- "Open in New Tab" button for full-screen viewing
- Color-coded test steps (INFO, WARNING, ERROR)

**Logs Include**:
- Complete test execution timeline
- All test steps with timestamps
- Success/failure status for each step
- Error messages and stack traces
- Screenshot references

---

## 🔄 **Backend API Endpoints**

The following API endpoints are now available:

### Screenshots API:
```
GET /api/files/screenshots
```
Returns list of all available screenshots with metadata.

```
GET /api/files/screenshot/{filename}
```
Serves individual screenshot image file.

### Logs API:
```
GET /api/files/logs
```
Returns list of all HTML test logs with metadata.

```
GET /api/files/log/{filename}
```
Serves individual HTML log file.

---

## 📂 **File Locations**

The backend API automatically scans multiple locations:

### Screenshots:
1. `/output/test_cases/GeneratedTests/bin/Debug/net8.0/screenshots/` (Primary)
2. `/output/screenshots/` (Fallback)

### Logs:
1. `/output/test_cases/GeneratedTests/bin/Debug/net8.0/logs/` (Primary - contains TestLog__*.html files)
2. `/output/logs/` (Fallback)

---

## 📊 **Current Available Reports**

### Latest Test Run: `med_sec` (2025-12-16 04:24)

**Test Log**: `TestLog__20251216_041856.html`

**Screenshots from Latest Run**:
- `step_33_languages_20251216_042402.png` ✅ Shows Languages: English, Hindi, Spanish
- `step_34_verify_address_20251216_042404.png` ✅ Shows City: San Francisco
- `step_29_ssn_20251216_041839.png` ❌ **WARNING: SSN visible (not blurred)**
- `step_30_nrmp_20251216_041837.png` ❌ **WARNING: NRMP visible (not blurred)**
- `final_result_20251216_041856.png` - Final form state

**Test Steps**: 35 total steps
**Status**: ✅ Passed
**Duration**: ~1.8 minutes

---

## 🎨 **Reports Tab Features**

### Auto-Refresh
- Screenshots and logs refresh every 10 seconds
- No need to manually reload
- New test results appear automatically

### Screenshot Viewer
- Click any screenshot to open lightbox view
- Full-size image display
- Filename and timestamp shown
- Click outside or ✕ button to close

### Log Viewer
- Inline HTML rendering in iframe
- Preserves original formatting and colors
- Scrollable content
- External link to open in new tab

### Responsive Design
- Screenshots grid adjusts to screen size
- Mobile-friendly layout
- Smooth animations and transitions

---

## 🔧 **Technical Details**

### Frontend Components:
- **File**: `/react-frontend/src/components/tabs/ReportsTab.jsx`
- **Framework**: React + Framer Motion
- **Styling**: Custom CSS with animations
- **Icons**: React Icons (FaCamera, FaFileAlt, etc.)

### Backend Configuration:
- **File**: `/api_server.py`
- **Server**: FastAPI + Uvicorn
- **Port**: 8000
- **Auto-reload**: Enabled for development

### API Response Format:

**Screenshots**:
```json
{
  "screenshots": [
    {
      "name": "step_33_languages_20251216_042402.png",
      "path": "/full/path/to/file.png",
      "url": "/api/files/screenshot/file.png",
      "timestamp": "2025-12-16T04:24:02.123456",
      "size": 145234
    }
  ]
}
```

**Logs**:
```json
{
  "logs": [
    {
      "name": "TestLog__20251216_041856.html",
      "path": "/full/path/to/log.html",
      "url": "/api/files/log/log.html",
      "timestamp": "2025-12-16T04:18:56.789012",
      "size": 52341
    }
  ]
}
```

---

## ✅ **What's Working**

1. ✅ **Screenshots Display**
   - Grid view with thumbnails
   - Lightbox for full-size viewing
   - Auto-refresh every 10 seconds
   - Sorted by timestamp (newest first)

2. ✅ **HTML Logs Display**
   - List view with clickable items
   - Inline iframe viewer
   - External link to open in new tab
   - Syntax highlighting preserved

3. ✅ **API Integration**
   - Multiple directory scanning
   - File metadata (size, timestamp)
   - Proper error handling
   - CORS enabled for frontend

4. ✅ **User Experience**
   - Smooth animations
   - Responsive design
   - Loading states
   - Empty states with helpful messages

---

## 🚀 **How to Use**

### Viewing Latest Test Results:

1. **Run a test** (e.g., `dotnet test --filter med_sec`)
2. Test generates screenshots and HTML log
3. **Open frontend**: `http://localhost:3000`
4. Click **"Reports"** tab
5. Screenshots and logs appear automatically
6. Click any log to view detailed test execution report

### Viewing Specific Test Run:

1. Go to **Reports** tab
2. Find the log with desired timestamp (e.g., `TestLog__20251216_041856.html`)
3. Click to view inline
4. OR click "Open in New Tab" icon for full-screen view

### Finding Specific Screenshots:

1. Scroll through screenshot grid
2. Look for step names (e.g., "step_33_languages", "step_29_ssn")
3. Check timestamps to find specific test run
4. Click to enlarge and inspect details

---

## ⚠️ **Known Issues**

### 🔴 SSN/NRMP Screenshots Show PII
**Impact**: Security vulnerability

**Screenshots Affected**:
- `step_29_ssn_*.png` - Shows unblurred SSN
- `step_30_nrmp_*.png` - Shows unblurred NRMP ID

**Status**: Blurring code implemented but currently failing

**Action**: Do NOT share these screenshots until blurring is fixed

---

## 📝 **Test Report Contents**

Each HTML test log contains:

### Header Section:
- Test name and class
- Start/end timestamps
- Total duration
- Pass/Fail status

### Step-by-Step Execution:
- [INFO] Step descriptions
- [WARNING] Non-critical issues
- [ERROR] Critical failures
- Timestamps for each action

### Screenshots References:
- Links to captured screenshots
- Step associations
- Security annotations (BLURRED/SENSITIVE)

### Summary Section:
- Total steps executed
- Success count
- Failure count
- Final verdict

---

## 🎯 **Example Usage Scenarios**

### Scenario 1: Debug Test Failure
1. Go to Reports tab
2. Find latest log with error
3. Click to open inline viewer
4. Scroll to [ERROR] entries
5. Note the failing step number
6. Find corresponding screenshot in grid
7. Click screenshot to see visual state at failure point

### Scenario 2: Verify Form Completion
1. Run test (e.g., `med_sec`)
2. Open Reports tab
3. Find `final_result_*.png` screenshot
4. Click to enlarge
5. Verify all form fields are filled correctly
6. Check for "mandatory fields missing" warning

### Scenario 3: Security Audit
1. Open Reports tab
2. Find SSN/NRMP screenshots
3. Verify sensitive data is blurred
4. If not blurred, flag as security issue
5. Review HTML log for PII redaction

---

## 🔄 **Refresh Behavior**

### Automatic Refresh:
- **Interval**: 10 seconds
- **Triggers**: Component mount, timer interval
- **Data**: Screenshots list, Logs list

### Manual Refresh:
- Click **"Refresh"** button (🔄 icon) at top-right
- Immediately fetches latest data
- Resets auto-refresh timer

---

## 📱 **Mobile/Responsive**

The Reports tab is fully responsive:
- **Desktop**: Side-by-side layout (screenshots left, logs right)
- **Tablet**: Stacked layout with scroll
- **Mobile**: Single column, tap to expand

---

## 🎨 **UI/UX Features**

### Visual Feedback:
- ✅ Hover effects on clickable items
- ✅ Loading spinners during fetch
- ✅ Empty state messages
- ✅ Badge counts (number of screenshots/logs)
- ✅ Smooth scroll animations

### Accessibility:
- Semantic HTML elements
- Alt text for screenshots
- ARIA labels for icons
- Keyboard navigation support

---

## 🏆 **Success Metrics**

### Current Status:
- ✅ 100+ test screenshots available
- ✅ 20+ HTML test logs available
- ✅ Auto-refresh working
- ✅ Inline log viewer functional
- ✅ Screenshot lightbox working
- ✅ API endpoints responding correctly

---

## 📚 **Related Documentation**

- [FINAL_TEST_REPORT.md](file:///home/skammakattu/Downloads/SmokeTest%20Case%20Scripts/Aitesting_4/AItest_Streamlit_ignore/FINAL_TEST_REPORT.md) - Latest test results
- [FIXES_IMPLEMENTED.md](file:///home/skammakattu/Downloads/SmokeTest%20Case%20Scripts/Aitesting_4/AItest_Streamlit_ignore/FIXES_IMPLEMENTED.md) - Bug fixes documentation
- [SECURITY_AND_FIXES_SUMMARY.md](file:///home/skammakattu/Downloads/SmokeTest%20Case%20Scripts/Aitesting_4/AItest_Streamlit_ignore/SECURITY_AND_FIXES_SUMMARY.md) - Security measures

---

## 🚀 **Quick Start**

```bash
# 1. Start backend (if not already running)
cd "/home/skammakattu/Downloads/SmokeTest Case Scripts/Aitesting_4/AItest_Streamlit_ignore"
python -m uvicorn api_server:app --reload --host 0.0.0.0 --port 8000

# 2. Start frontend (if not already running)
cd react-frontend
npm run dev

# 3. Open browser
http://localhost:3000

# 4. Navigate to Reports tab
Click the "Reports" (📊) icon in navigation
```

---

## ✅ **Summary**

**✅ Test reports are NOW VISIBLE in the frontend!**

- Screenshots displayed in grid view
- HTML logs viewable inline or in new tab
- Auto-refresh every 10 seconds
- Latest test results always available
- Full integration with backend API

**Next Steps**:
1. Open `http://localhost:3000` in your browser
2. Click "Reports" tab
3. View your test execution screenshots and logs
4. Inspect latest `med_sec` test results

---

*Last Updated: 2025-12-16 04:30 UTC*
*Backend: Running on port 8000*
*Frontend: Running on port 3000*
