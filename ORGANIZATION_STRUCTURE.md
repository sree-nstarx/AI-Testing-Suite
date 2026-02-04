# Test Case Organization Structure

## Overview
All test cases now have their own organized folders with screenshots, logs, and reports separated for better organization.

## New Folder Structure

```
output/
└── test_results/
    ├── Test_med_sec/                    # Test case folder
    │   ├── screenshots/                 # All screenshots for this test
    │   │   ├── initial_page_20250117_143022.png
    │   │   ├── step_1_20250117_143025.png
    │   │   └── ...
    │   │   └── masked/                  # Auto-generated blurred versions
    │   │       └── masked_*.png
    │   ├── logs/                        # Test execution logs
    │   │   └── test_log_20250117_143022.html
    │   └── reports/                     # Test reports
    │       └── test_report_20250117_143022.html
    │
    ├── Test_login_flow/                 # Another test case
    │   ├── screenshots/
    │   ├── logs/
    │   └── reports/
    │
    └── Test_registration/               # Another test case
        ├── screenshots/
        ├── logs/
        └── reports/
```

## How It Works

### 1. Test Generation
When you generate a test case, the system automatically:
- Creates a folder named after the test case
- Creates subdirectories: `screenshots/`, `logs/`, `reports/`

### 2. Test Execution
When a C# test runs:
- **Screenshots** → Saved to `test_results/{TestName}/screenshots/`
- **Logs** → Saved to `test_results/{TestName}/logs/`
- **Reports** → Saved to `test_results/{TestName}/reports/`

### 3. Frontend Display
The React frontend provides:
- **Dropdown filter** to select specific test cases
- **Organized view** showing screenshots/logs/reports by test
- **Count badges** showing number of files in each category

## Key Features

### Automatic Organization
✅ Each test case gets its own folder  
✅ Screenshots, logs, and reports are separated  
✅ No manual organization needed  

### PII Protection
🔒 Screenshots automatically blurred before display  
🔒 Form input fields detected and masked  
🔒 Masked versions cached for performance  

### Easy Navigation
🔍 Dropdown to filter by test case  
📊 Shows file counts per test case  
🗂️ Collapsible sections for each test  

## API Endpoints

### Get All Test Cases
```http
GET /api/files/test-cases
```
Returns list of all test cases with counts.

### Get Screenshots (Filtered)
```http
GET /api/files/screenshots?test_case=Test_med_sec
```
Returns screenshots for specific test case.

### Get Logs (Filtered)
```http
GET /api/files/logs?test_case=Test_med_sec
```
Returns logs and reports for specific test case.

## Migration from Old Structure

The system supports **backward compatibility**:
- Old flat structure still works
- Legacy screenshots/logs are detected
- Automatically migrates to new structure on next test run

## Benefits

1. **Better Organization** - Each test case has dedicated folders
2. **Easy to Find** - Dropdown filter for quick access
3. **Scalable** - Works with hundreds of test cases
4. **Clean** - Separates concerns (screenshots/logs/reports)
5. **Secure** - PII protection built-in

## Example Usage

### Frontend
1. Open Reports tab
2. Use dropdown: "Select Test Case"
3. Choose from list (shows counts)
4. View organized screenshots/logs

### Backend
Test cases automatically create structure:
```csharp
// In SetUp() method:
string baseOutputPath = Path.Combine(
    Directory.GetCurrentDirectory(),
    "output", "test_results", "Test_med_sec"
);

screenshotPath = Path.Combine(baseOutputPath, "screenshots");
logsPath = Path.Combine(baseOutputPath, "logs");
reportsPath = Path.Combine(baseOutputPath, "reports");
```

---
**Version**: 2.0  
**Last Updated**: 2025-01-17
