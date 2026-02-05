# Frontend Setup & Execution Guide

## Quick Start

### Linux/Mac
```bash
cd frontend/react-frontend
./start.sh
```

### Windows
```cmd
cd frontend\react-frontend
start.bat
```

---

## What the Startup Scripts Do

The `start.sh` (Linux/Mac) and `start.bat` (Windows) scripts automatically:

1. ✅ Check if Node.js is installed
2. ✅ Install dependencies (only if `node_modules/` doesn't exist)
3. ✅ Check for `.env` configuration file
4. ✅ Start the development server on `http://localhost:3000`

**This prevents `node_modules/` from being accidentally committed to git!**

---

## Folder Protection: `.gitignore`

We have multiple layers of `.gitignore` protection:

### 1. **Root `.gitignore`** (`/AI-Testing-Suite/.gitignore`)
Ignores: `react-frontend/node_modules/` and other project-wide files

### 2. **Frontend-specific `.gitignore`** (`/frontend/react-frontend/.gitignore`)
Ignores:
- `node_modules/` - All npm packages
- `dist/` - Build output
- `.env` - Environment variables
- `.vscode/`, `.idea/` - IDE files
- Logs and cache files

---

## Safe Development Workflow

### First Time Setup
```bash
./start.sh
# Script installs dependencies automatically
```

### Subsequent Runs
```bash
./start.sh
# Script detects dependencies exist, skips installation
```

### Manual Installation (if needed)
```bash
npm install
npm run dev
```

---

## Adding New Dependencies

When you add a new package:
```bash
npm install package-name
```

This updates:
- ✅ `package.json` - commit this
- ✅ `package-lock.json` - commit this
- ❌ `node_modules/` - automatically ignored

**Only these 2 files should be committed**, not the `node_modules/` folder.

---

## Troubleshooting

### `node_modules/` keeps appearing in git status

If it was previously committed:
```bash
git rm -r --cached react-frontend/node_modules/
git commit -m "Remove node_modules from tracking"
```

Then it will be properly ignored going forward.

### Dependencies not installing

Delete `node_modules/` and try again:
```bash
rm -rf node_modules
./start.sh
```

### Port 3000 already in use

Edit `package.json` dev script or use a different port:
```bash
npm run dev -- --port 3001
```

---

## Summary

✅ **Always use** `./start.sh` or `start.bat` to run the frontend  
✅ **`.gitignore` files protect** `node_modules/` from being committed  
✅ **Only commit** `package.json` and `package-lock.json`  
✅ **Team members** can clone and run `./start.sh` to get started instantly
