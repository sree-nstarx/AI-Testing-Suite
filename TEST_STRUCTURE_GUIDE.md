# Test Case Organization Structure

## Overview
This document describes the new organized structure for test case storage and result management in the AI Testing Suite.

## Directory Structure

```
AItest_Streamlit_Regression_chat/
├── tests/
│   ├── smoke_tests/
│   │   ├── generated/              # Generated test .cs files
│   │   │   ├── TestName1.cs
│   │   │   ├── TestName2.cs
│   │   │   └── ...
│   │   └── results/                # Test execution results
│   │       ├── TestName1/          # Folder for each test case
│   │       │   ├── logs/           # Test execution logs
│   │       │   │   ├── TestName1_Log_20260112_143000.html
│   │       │   │   └── TestName1_Log_20260112_150000.html
│   │       │   ├── reports/        # Test execution reports
│   │       │   │   ├── TestName1_Report_20260112_143000.html
│   │       │   │   └── TestName1_Report_20260112_150000.html
│   │       │   ├── screenshots/    # Test screenshots
│   │       │   │   ├── TestName1_Step1_20260112_143000.png
│   │       │   │   └── TestName1_Step2_20260112_143010.png
│   │       │   └── execution_time/ # Execution metrics
│   │       │       ├── TestName1_Execution_20260112_143000.json
│   │       │       └── TestName1_Execution_20260112_150000.json
│   │       └── TestName2/
│   │           ├── logs/
│   │           ├── reports/
│   │           ├── screenshots/
│   │           └── execution_time/
│   │
│   └── regression_tests/
│       ├── generated/              # Generated test .cs files
│       │   ├── RegTestName1.cs
│       │   ├── RegTestName2.cs
│       │   └── ...
│       └── results/                # Test execution results
│           ├── RegTestName1/       # Folder for each test case
│           │   ├── logs/
│           │   ├── reports/
│           │   ├── screenshots/
│           │   └── execution_time/
│           └── RegTestName2/
│               ├── logs/
│               ├── reports/
│               ├── screenshots/
│               └── execution_time/
│
└── backend/
    └── output/                      # Legacy location (backward compatible)
        └── test_cases/
            └── GeneratedTests/      # Old location for tests
```

## Key Features

### 1. Organized by Test Type
- **Smoke Tests**: Located in `tests/smoke_tests/`
- **Regression Tests**: Located in `tests/regression_tests/`

### 2. Test Case Folders
Each test case gets its own dedicated folder inside `results/`, containing:
- **logs/**: HTML log files with timestamps
- **reports/**: HTML test reports with timestamps
- **screenshots/**: PNG screenshots captured during test execution
- **execution_time/**: JSON files with performance metrics

### 3. Timestamped Artifacts
All artifacts are timestamped to track changes over multiple executions:
- Format: `TestName_Type_YYYYMMDD_HHMMSS.extension`
- Example: `LoginTest_Log_20260112_143000.html`

### 4. Test File Naming Convention
- **Generated Files**: Stored in `generated/` folder
- **Test Name**: Sanitized alphanumeric with underscores
- **Extension**: `.cs` for C# test files

## Backend API Integration

### New Endpoints

#### 1. Get Tests by Type
```
GET /api/test-cases/by-type
```
Returns tests organized by smoke/regression type using the new structure.

Response:
```json
{
  "smoke_tests": [
    {
      "name": "LoginTest",
      "path": "/path/to/LoginTest.cs",
      "test_type": "smoke",
      "log_count": 3,
      "report_count": 3,
      "screenshot_count": 5,
      "execution_count": 3,
      "last_modified": "2026-01-12T14:30:00",
      "status": "executed"
    }
  ],
  "regression_tests": [...]
}
```

#### 2. Get Test Artifacts
```
GET /api/test-cases/artifacts/{test_type}/{test_name}
```
Returns all artifacts (logs, reports, screenshots, execution data) for a specific test.

Response:
```json
{
  "logs": [
    {
      "path": "/path/to/log.html",
      "filename": "TestName_Log_20260112_143000.html",
      "timestamp": "2026-01-12T14:30:00"
    }
  ],
  "reports": [...],
  "screenshots": [...],
  "execution_data": [...]
}
```

### Test Result Organizer Utility

The backend includes a new `TestResultOrganizer` class that handles:
- Creating proper directory structure
- Saving test files to correct locations
- Managing timestamped logs, reports, screenshots
- Tracking execution metrics
- Retrieving test artifacts
- Cleaning up old artifacts

Example usage:
```python
from test_result_organizer import TestResultOrganizer

organizer = TestResultOrganizer()

# Save a generated test
test_path = organizer.save_test_file(
    test_name="LoginTest",
    test_type="smoke",
    content=test_code
)

# Save execution artifacts
log_path = organizer.save_log(
    test_name="LoginTest",
    test_type="smoke",
    log_content=html_log
)

screenshot_path = organizer.save_screenshot(
    test_name="LoginTest",
    test_type="smoke",
    screenshot_path=temp_screenshot,
    description="login_page"
)

# Get all artifacts for a test
artifacts = organizer.get_test_artifacts("LoginTest", "smoke")
```

## Frontend Integration

### Test Type Filter Dropdown
The GeneratedTestsTab now includes a dropdown to filter tests by type:
- **All Tests**: Shows all smoke and regression tests
- **Smoke Tests**: Shows only smoke tests
- **Regression Tests**: Shows only regression tests

### Visual Indicators
Each test file displays badges showing:
- **Test Type**: SMOKE or REGRESSION (color-coded)
- **Log Count**: Number of execution logs
- **Screenshot Count**: Number of screenshots captured

### Automatic Organization
When tests are executed:
1. Results are automatically organized into the correct folder
2. Timestamps are added to all artifacts
3. Old artifacts are retained for comparison
4. Frontend refreshes to show updated counts

## Backward Compatibility

The system maintains backward compatibility with the old structure:
- Legacy location: `backend/output/test_cases/GeneratedTests/`
- The `/api/test-cases/organized` endpoint checks both new and old locations
- Existing tests are displayed alongside new tests
- Migration happens automatically when tests are re-generated

## Benefits

1. **Clear Organization**: Smoke and regression tests are clearly separated
2. **Test History**: Timestamped artifacts allow tracking changes over time
3. **Easy Navigation**: Each test has its own folder with all related artifacts
4. **Scalability**: Structure supports large numbers of tests and executions
5. **Debugging**: Easy to find logs, screenshots, and reports for specific test runs
6. **Performance Tracking**: Execution time data allows performance analysis
7. **Frontend Filtering**: Dropdown allows quick filtering by test type

## Migration Notes

To migrate existing tests to the new structure:
1. Tests are automatically organized when regenerated
2. New test executions will use the new structure
3. Old tests remain accessible for backward compatibility
4. Manually move files if needed using the organizer utility

## Cleanup Policy

To prevent disk space issues, the system can automatically clean up old artifacts:
```python
# Keep only the latest 5 executions for each test
organizer.cleanup_old_artifacts("TestName", "smoke", keep_latest=5)
```

This removes older logs, reports, screenshots, and execution data while preserving the most recent ones.

## Future Enhancements

Potential improvements to consider:
1. Test comparison view (compare logs/screenshots across executions)
2. Performance trend charts using execution_time data
3. Automated cleanup based on age or count thresholds
4. Export test results to external reporting tools
5. Test suite grouping and tagging
6. Parallel test execution with proper result isolation
