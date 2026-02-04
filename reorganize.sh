#!/bin/bash

# AItest_Streamlit_Regression_chat Folder Reorganization Script
# This script will organize the messy folder structure into a clean, logical layout

set -e  # Exit on error

PROJECT_ROOT="/home/skammakattu/Downloads/SmokeTest Case Scripts/AItest_Streamlit_Regression_chat"
cd "$PROJECT_ROOT"

echo "🗂️  Starting folder reorganization..."
echo "================================================"
echo ""

# Create backup first!
BACKUP_DIR="backup_before_reorganization_$(date +%Y%m%d_%H%M%S)"
echo "📦 Creating backup: $BACKUP_DIR"
mkdir -p "../$BACKUP_DIR"
cp -r . "../$BACKUP_DIR/" 2>/dev/null || true
echo "   ✅ Backup created"
echo ""

# Step 1: Create new folder structure
echo "Step 1: Creating new folder structure..."
mkdir -p backend/logs
mkdir -p frontend
mkdir -p tests/smoke_tests/{generated,results/{reports,logs,screenshots},bin}
mkdir -p tests/regression_tests/{generated,results/{reports,logs,screenshots},bin}
mkdir -p docs/{guides,status,setup,api}
mkdir -p archive/{backups,old_tests,deprecated}
mkdir -p scripts
echo "   ✅ Folders created"
echo ""

# Step 2: Move backend files
echo "Step 2: Organizing backend files..."
mv api_server.py backend/ 2>/dev/null || true
mv api_server_backup.py backend/ 2>/dev/null || true
mv claude_chat_service.py backend/ 2>/dev/null || true
mv app.py backend/ 2>/dev/null || true
mv api_server.log backend/logs/ 2>/dev/null || true
mv backend.log backend/logs/ 2>/dev/null || true
echo "   ✅ Backend files organized"
echo ""

# Step 3: Move frontend
echo "Step 3: Organizing frontend..."
if [ -d "react-frontend" ]; then
    mv react-frontend frontend/ 2>/dev/null || true
fi
echo "   ✅ Frontend organized"
echo ""

# Step 4: Move configuration files
echo "Step 4: Organizing configuration..."
# .env and credentials already in right place
echo "   ✅ Configuration organized"
echo ""

# Step 5: Organize documentation
echo "Step 5: Organizing documentation..."

# Guides
mv AI_LOCATOR_DETECTION_GUIDE.md docs/guides/ 2>/dev/null || true
mv BROWSER_TESTING_GUIDE.md docs/guides/ 2>/dev/null || true
mv BUILD_ERROR_GUIDE.md docs/guides/ 2>/dev/null || true
mv CHAT_USAGE_GUIDE.md docs/guides/ 2>/dev/null || true
mv CHROMEDRIVER_FIX.md docs/guides/ 2>/dev/null || true
mv HOW_TO_USE_CHAT.md docs/guides/ 2>/dev/null || true
mv HOW_TO_USE.md docs/guides/ 2>/dev/null || true
mv LIVE_SECURITY_DEMO.md docs/guides/ 2>/dev/null || true

# Setup docs
mv API_KEY_SETUP.md docs/setup/ 2>/dev/null || true
mv GEMINI_SETUP.md docs/setup/ 2>/dev/null || true
mv INSTALL.md docs/setup/ 2>/dev/null || true
mv OLLAMA_MODELS_GUIDE.md docs/setup/ 2>/dev/null || true

# Status docs
mv COMPLETE_STATUS.md docs/status/ 2>/dev/null || true
mv DETAILS_1_FIX_SUMMARY.md docs/status/ 2>/dev/null || true
mv ENCRYPTION_PROOF.md docs/status/ 2>/dev/null || true
mv FINAL_TEST_REPORT.md docs/status/ 2>/dev/null || true
mv FIXES_AND_IMPROVEMENTS.md docs/status/ 2>/dev/null || true
mv FIXES_IMPLEMENTED.md docs/status/ 2>/dev/null || true
mv IMPLEMENTATION_COMPLETE.md docs/status/ 2>/dev/null || true
mv IMPLEMENTATION_GUIDE.md docs/status/ 2>/dev/null || true
mv IMPLEMENTATION_SUMMARY.md docs/status/ 2>/dev/null || true
mv SECURITY_STATUS.md docs/status/ 2>/dev/null || true

# API docs
mv CHAT_CAPABILITIES.md docs/api/ 2>/dev/null || true
mv CLAUDE_CODE_DIFF_FEATURE.md docs/api/ 2>/dev/null || true

echo "   ✅ Documentation organized"
echo ""

# Step 6: Organize test files
echo "Step 6: Organizing test files..."

# Move smoke test files from GeneratedTests
if [ -d "output/test_cases/GeneratedTests" ]; then
    # Move .cs files
    find output/test_cases/GeneratedTests -maxdepth 1 -name "*.cs" -exec mv {} tests/smoke_tests/generated/ \; 2>/dev/null || true

    # Move project file
    mv output/test_cases/GeneratedTests/GeneratedTests.csproj tests/smoke_tests/ 2>/dev/null || true

    # Move test results
    if [ -d "output/test_cases/GeneratedTests/TestResults" ]; then
        find output/test_cases/GeneratedTests/TestResults -name "*_Report.html" -exec mv {} tests/smoke_tests/results/reports/ \; 2>/dev/null || true
        find output/test_cases/GeneratedTests/TestResults -name "*_Log.html" -exec mv {} tests/smoke_tests/results/logs/ \; 2>/dev/null || true
        find output/test_cases/GeneratedTests/TestResults -name "*.png" -exec mv {} tests/smoke_tests/results/screenshots/ \; 2>/dev/null || true
    fi

    # Move bin/obj folders
    mv output/test_cases/GeneratedTests/bin tests/smoke_tests/ 2>/dev/null || true
    mv output/test_cases/GeneratedTests/obj tests/smoke_tests/ 2>/dev/null || true
fi

# Move regression test files
if [ -d "output/test_cases/regression_tests" ]; then
    # Move .cs files
    find output/test_cases/regression_tests/test_files -name "*.cs" -exec mv {} tests/regression_tests/generated/ \; 2>/dev/null || true

    # Move project file
    mv output/test_cases/regression_tests/RegressionTests.csproj tests/regression_tests/ 2>/dev/null || true

    # Move test results
    if [ -d "output/test_cases/regression_tests/test_results" ]; then
        find output/test_cases/regression_tests/test_results -name "*_Report.html" -exec mv {} tests/regression_tests/results/reports/ \; 2>/dev/null || true
        find output/test_cases/regression_tests/test_results -name "*_Log.html" -exec mv {} tests/regression_tests/results/logs/ \; 2>/dev/null || true
        find output/test_cases/regression_tests/test_results -name "*.png" -exec mv {} tests/regression_tests/results/screenshots/ \; 2>/dev/null || true
    fi
fi

# Move old/broken tests to archive
if [ -d "output/test_cases/old_broken_tests" ]; then
    mv output/test_cases/old_broken_tests/* archive/old_tests/ 2>/dev/null || true
fi

echo "   ✅ Test files organized"
echo ""

# Step 7: Move all logs from output/logs
echo "Step 7: Organizing logs..."
if [ -d "output/logs" ]; then
    # Separate smoke test logs and regression test logs
    find output/logs -name "*_Log_*.html" | while read log; do
        basename=$(basename "$log")
        # Determine if smoke or regression based on naming pattern
        if [[ "$basename" == *"Med"* ]] || [[ "$basename" == *"App"* ]] || [[ "$basename" == *"Academic"* ]]; then
            mv "$log" tests/smoke_tests/results/logs/ 2>/dev/null || true
        else
            mv "$log" tests/regression_tests/results/logs/ 2>/dev/null || true
        fi
    done
fi
echo "   ✅ Logs organized"
echo ""

# Step 8: Archive backup files
echo "Step 8: Archiving backup files..."
find . -name "*.backup" -exec mv {} archive/backups/ \; 2>/dev/null || true
find output/test_cases -name "*.cs.backup" -exec mv {} archive/backups/ \; 2>/dev/null || true
echo "   ✅ Backup files archived"
echo ""

# Step 9: Move scripts
echo "Step 9: Organizing scripts..."
mv start_all.sh scripts/ 2>/dev/null || true
mv stop_all.sh scripts/ 2>/dev/null || true
mv cleanup.sh scripts/ 2>/dev/null || true
echo "   ✅ Scripts organized"
echo ""

# Step 10: Clean up empty directories
echo "Step 10: Cleaning up empty directories..."
find output -type d -empty -delete 2>/dev/null || true
rmdir output/test_cases/GeneratedTests 2>/dev/null || true
rmdir output/test_cases/regression_tests/test_files 2>/dev/null || true
rmdir output/test_cases/regression_tests/test_results 2>/dev/null || true
rmdir output/test_cases/regression_tests 2>/dev/null || true
rmdir output/test_cases 2>/dev/null || true
rmdir output/logs 2>/dev/null || true
rmdir output 2>/dev/null || true
echo "   ✅ Empty directories removed"
echo ""

# Step 11: Keep important root files
echo "Step 11: Organizing root files..."
# Keep README, QUICK_START, ORGANIZATION_STRUCTURE at root
# Move this reorganization plan to docs
mv REORGANIZATION_PLAN.md docs/ 2>/dev/null || true
echo "   ✅ Root files organized"
echo ""

echo "================================================"
echo "✅ Reorganization complete!"
echo ""
echo "📊 Summary:"
echo "  ✅ Backend files → /backend"
echo "  ✅ Frontend → /frontend/react-frontend"
echo "  ✅ Smoke tests → /tests/smoke_tests"
echo "  ✅ Regression tests → /tests/regression_tests"
echo "  ✅ Documentation → /docs"
echo "  ✅ Old files → /archive"
echo "  ✅ Scripts → /scripts"
echo ""
echo "📦 Backup location: ../$BACKUP_DIR"
echo ""
echo "⚠️  NEXT STEPS:"
echo "1. Update path references in code (if any)"
echo "2. Test backend: cd backend && python api_server.py"
echo "3. Test frontend: cd frontend/react-frontend && npm run dev"
echo "4. Verify tests still compile"
echo ""
