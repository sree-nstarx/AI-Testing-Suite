# 🗂️ Folder Reorganization Plan

## Current Issues:
- ❌ 50+ files in root directory (messy!)
- ❌ Multiple MD files scattered everywhere
- ❌ Backup files (.backup) not organized
- ❌ Logs mixed with different test types
- ❌ No clear separation between smoke tests and regression tests
- ❌ Orphaned files everywhere

## New Organized Structure:

```
AItest_Streamlit_Regression_chat/
│
├── 📁 backend/                      # Backend application
│   ├── api_server.py
│   ├── claude_chat_service.py
│   ├── app.py (streamlit)
│   └── logs/
│       ├── backend.log
│       └── api_server.log
│
├── 📁 frontend/                     # Frontend application
│   └── react-frontend/
│
├── 📁 config/                       # Configuration
│   ├── settings.json
│   └── .env
│
├── 📁 credentials/                  # Encrypted credentials
│   ├── encrypted_credentials.json
│   └── .key
│
├── 📁 tests/                        # All test files
│   ├── smoke_tests/                # Smoke test cases
│   │   ├── generated/              # Generated .cs files
│   │   ├── results/                # Test results
│   │   │   ├── reports/           # HTML reports
│   │   │   ├── logs/              # Execution logs
│   │   │   └── screenshots/       # Screenshots
│   │   └── bin/                   # Compiled binaries
│   │
│   └── regression_tests/           # Regression test cases
│       ├── generated/              # Generated .cs files
│       ├── results/                # Test results
│       │   ├── reports/           # HTML reports
│       │   ├── logs/              # Execution logs
│       │   └── screenshots/       # Screenshots
│       └── bin/                   # Compiled binaries
│
├── 📁 docs/                        # All documentation
│   ├── guides/                     # How-to guides
│   ├── status/                     # Status reports
│   └── setup/                      # Setup instructions
│
├── 📁 archive/                     # Old/backup files
│   ├── backups/                   # .backup files
│   ├── old_tests/                 # Deprecated tests
│   └── deprecated/                # No longer used
│
├── 📁 scripts/                     # Utility scripts
│   ├── start_all.sh
│   └── cleanup.sh
│
├── 📄 README.md                    # Main documentation
├── 📄 QUICK_START.md              # Getting started
└── 📄 .gitignore

```

## Reorganization Steps:
1. Create new folder structure
2. Move backend files to /backend
3. Organize documentation to /docs
4. Separate smoke tests and regression tests
5. Move all logs to respective results folders
6. Archive old/backup files
7. Update path references in code
8. Test that everything still works
