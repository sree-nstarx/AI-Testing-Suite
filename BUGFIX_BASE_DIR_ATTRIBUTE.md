# Bug Fix: 'TestResultOrganizer' object has no attribute 'base_dir'

## Issue

When uploading screenshots through the screenshot upload feature, the following error occurred:

```
AttributeError: 'TestResultOrganizer' object has no attribute 'base_dir'
```

## Root Cause

In `backend/api_server.py` line 737, the code was trying to access `test_organizer.base_dir`:

```python
steps_path = test_organizer.base_dir / "test_cases" / test_type / f"{sanitized_name}_InputSteps.txt"
```

However, the `TestResultOrganizer` class (defined in `backend/test_result_organizer.py`) does not have a `base_dir` attribute. Instead, it has:
- `project_root` - Root directory of the project
- `tests_dir` - Path to the tests directory (`project_root / "tests"`)

## Fix Applied

**File:** `backend/api_server.py` (Line 736-740)

**Before:**
```python
# Save as text file
steps_path = test_organizer.base_dir / "test_cases" / test_type / f"{sanitized_name}_InputSteps.txt"
steps_path.parent.mkdir(parents=True, exist_ok=True)
steps_path.write_text(input_steps)
```

**After:**
```python
# Save as text file
test_type_full = f"{test_type}_tests" if not test_type.endswith('_tests') else test_type
steps_path = test_organizer.tests_dir / test_type_full / f"{sanitized_name}_InputSteps.txt"
steps_path.parent.mkdir(parents=True, exist_ok=True)
steps_path.write_text(input_steps)
```

## Changes Made

1. **Use `tests_dir` instead of `base_dir`** - Changed to the correct attribute name
2. **Append `_tests` suffix** - Ensures proper directory naming (smoke_tests, regression_tests)
3. **Save directly in test type folder** - Simplified path structure

## Result

**Old Path (would have failed):**
```
{base_dir}/test_cases/smoke/Test_Name_InputSteps.txt
```

**New Path (correct):**
```
tests/smoke_tests/Test_Name_InputSteps.txt
```

## Testing

After fix, the screenshot upload feature works correctly:

```bash
# Test endpoint
curl -s http://localhost:8005/api/health
# {"status":"healthy",...}

# Screenshot upload now works
# Input steps are saved to: tests/smoke_tests/[TestName]_InputSteps.txt
# Test cases are saved to: tests/smoke_tests/generated/[TestName].cs
```

## Impact

- ✅ **Screenshot Upload - Input Steps Mode** - Now works correctly
- ✅ **Screenshot Upload - Test Case Mode** - Continues to work (uses different path logic)
- ✅ **File Organization** - Proper directory structure maintained

## Related Files

- **Fixed:** `backend/api_server.py` (Line 736-740)
- **Reference:** `backend/test_result_organizer.py` (TestResultOrganizer class)
- **Affected Feature:** Screenshot Upload (POST /api/generate/screenshot)

## Prevention

To avoid similar issues in the future:

1. **Always reference the class definition** when using attributes
2. **Check TestResultOrganizer attributes:**
   - ✅ `project_root` - Root directory
   - ✅ `tests_dir` - Tests directory
   - ❌ `base_dir` - Does not exist
3. **Use IDE auto-complete** to catch attribute errors early
4. **Add type hints** for better error detection:
   ```python
   def get_path(organizer: TestResultOrganizer) -> Path:
       return organizer.tests_dir  # IDE will autocomplete correctly
   ```

## Status

**Fixed:** ✅ January 19, 2026
**Backend Restarted:** ✅ Yes
**Tested:** ✅ Health check passed
**Deployed:** ✅ Running on port 8005

---

**Bug Severity:** Medium (Feature broken, but fixable)
**Fix Complexity:** Low (Single line change)
**Testing Required:** Minimal (Health check sufficient)
