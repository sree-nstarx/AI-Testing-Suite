#!/bin/bash

# AI Testing Suite - Frontend Startup Script
# This ensures proper setup before running the frontend

set -e

# Colors for output
GREEN='\033[0;32m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

echo -e "${BLUE}=== AI Testing Suite - React Frontend ===${NC}"

# Check if Node.js is installed
if ! command -v node &> /dev/null; then
    echo "Error: Node.js is not installed. Please install Node.js first."
    exit 1
fi

echo -e "${GREEN}✓ Node.js found: $(node --version)${NC}"

# Install dependencies if node_modules doesn't exist
if [ ! -d "node_modules" ]; then
    echo -e "${BLUE}Installing dependencies...${NC}"
    npm install
    echo -e "${GREEN}✓ Dependencies installed${NC}"
else
    echo -e "${GREEN}✓ Dependencies already installed${NC}"
fi

# Check if .env file exists
if [ ! -f ".env" ]; then
    echo -e "${BLUE}Warning: .env file not found${NC}"
    echo "Create a .env file with your API configuration"
fi

# Start the development server
echo -e "${BLUE}Starting development server...${NC}"
echo -e "${GREEN}Frontend will run on http://localhost:3000${NC}"
npm run dev
