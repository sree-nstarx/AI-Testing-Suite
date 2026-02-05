@echo off
REM AI Testing Suite - Frontend Startup Script (Windows)
REM This ensures proper setup before running the frontend

setlocal enabledelayedexpansion

echo.
echo === AI Testing Suite - React Frontend ===
echo.

REM Check if Node.js is installed
where node >nul 2>nul
if %errorlevel% neq 0 (
    echo Error: Node.js is not installed. Please install Node.js first.
    exit /b 1
)

for /f "tokens=*" %%i in ('node --version') do set NODE_VERSION=%%i
echo [OK] Node.js found: %NODE_VERSION%

REM Install dependencies if node_modules doesn't exist
if not exist "node_modules" (
    echo.
    echo Installing dependencies...
    call npm install
    if %errorlevel% neq 0 (
        echo Error: Failed to install dependencies
        exit /b 1
    )
    echo [OK] Dependencies installed
) else (
    echo [OK] Dependencies already installed
)

REM Check if .env file exists
if not exist ".env" (
    echo.
    echo Warning: .env file not found
    echo Create a .env file with your API configuration
)

REM Start the development server
echo.
echo Starting development server...
echo Frontend will run on http://localhost:3000
echo.
call npm run dev

endlocal
