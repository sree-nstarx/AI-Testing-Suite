# Complete End-to-End Architecture - AI Test Automation Suite

## Table of Contents
1. [Architecture Overview](#architecture-overview)
2. [Layer-by-Layer Breakdown](#layer-by-layer-breakdown)
3. [Security Architecture](#security-architecture)
4. [Data Flow](#data-flow)
5. [API Gateway & Routing](#api-gateway--routing)
6. [Authentication & Authorization](#authentication--authorization)
7. [Error Handling & Resilience](#error-handling--resilience)
8. [Deployment Architecture](#deployment-architecture)
9. [Monitoring & Logging](#monitoring--logging)
10. [Technology Stack](#technology-stack)

---

## Architecture Overview

```
┌─────────────────────────────────────────────────────────────────────────────────────────┐
│                                  USER INTERFACE LAYER                                    │
│  ┌─────────────────────────────────────────────────────────────────────────────────┐   │
│  │  Web Browser (Chrome/Firefox/Edge)                                               │   │
│  │  - HTTPS Connection                                                              │   │
│  │  - Session Management                                                            │   │
│  │  - Local Storage (Test Config)                                                   │   │
│  └─────────────────────────────────────────────────────────────────────────────────┘   │
└────────────────────────────────────────┬────────────────────────────────────────────────┘
                                         │
                                         │ HTTPS (Port 3005)
                                         │ React SPA
                                         │
┌────────────────────────────────────────▼────────────────────────────────────────────────┐
│                              PRESENTATION LAYER (Frontend)                               │
│  ┌─────────────────────────────────────────────────────────────────────────────────┐   │
│  │  React 18.2 + Vite Development Server                                            │   │
│  │  Port: 3005                                                                      │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  Components Layer                                                         │   │   │
│  │  │  ├── InputTab.jsx              (Test Input Forms)                        │   │   │
│  │  │  ├── GeneratedTestsTab.jsx     (Test List & Management)                  │   │   │
│  │  │  ├── ExecutionResultsTab.jsx   (Test Results Display)                    │   │   │
│  │  │  ├── ScreenshotUpload.jsx      (Drag & Drop Upload)                      │   │   │
│  │  │  └── ConfigurationPanel.jsx    (AI Provider Selection)                   │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  State Management                                                         │   │   │
│  │  │  ├── useState (Component State)                                           │   │   │
│  │  │  ├── useEffect (Side Effects)                                             │   │   │
│  │  │  └── Context API (Global Config)                                          │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  HTTP Client Layer                                                        │   │   │
│  │  │  ├── axios (HTTP requests)                                                │   │   │
│  │  │  ├── Interceptors (Error handling)                                        │   │   │
│  │  │  └── Base URL: http://localhost:8005/api                                  │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  UI Libraries                                                             │   │   │
│  │  │  ├── react-dropzone (File Upload)                                         │   │   │
│  │  │  ├── react-toastify (Notifications)                                       │   │   │
│  │  │  ├── framer-motion (Animations)                                           │   │   │
│  │  │  └── react-icons (Icons)                                                  │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  └─────────────────────────────────────────────────────────────────────────────────┘   │
└────────────────────────────────────────┬────────────────────────────────────────────────┘
                                         │
                                         │ HTTP REST API
                                         │ JSON Payload
                                         │ Base64 Images
                                         │
┌────────────────────────────────────────▼────────────────────────────────────────────────┐
│                               API GATEWAY LAYER (CORS & Routing)                         │
│  ┌─────────────────────────────────────────────────────────────────────────────────┐   │
│  │  FastAPI Middleware Stack                                                        │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  CORS Middleware                                                          │   │   │
│  │  │  - Allowed Origins: localhost:3000, 3001, 3002, 3005, 5173               │   │   │
│  │  │  - Allowed Methods: GET, POST, PUT, DELETE, OPTIONS                       │   │   │
│  │  │  - Allowed Headers: Content-Type, Authorization                           │   │   │
│  │  │  - Credentials: true                                                      │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  Request Validation                                                       │   │   │
│  │  │  - Pydantic Models (Schema Validation)                                    │   │   │
│  │  │  - Type Checking                                                          │   │   │
│  │  │  - Required Field Validation                                              │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  Error Handling Middleware                                                │   │   │
│  │  │  - HTTP Exception Handler                                                 │   │   │
│  │  │  - Generic Exception Handler                                              │   │   │
│  │  │  - Error Logging                                                          │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  └─────────────────────────────────────────────────────────────────────────────────┘   │
└────────────────────────────────────────┬────────────────────────────────────────────────┘
                                         │
                                         │
┌────────────────────────────────────────▼────────────────────────────────────────────────┐
│                           APPLICATION LAYER (Backend API)                                │
│  ┌─────────────────────────────────────────────────────────────────────────────────┐   │
│  │  FastAPI Server - Port 8005                                                      │   │
│  │  File: backend/api_server.py                                                     │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  REST API Endpoints (25+ endpoints)                                      │   │   │
│  │  │                                                                           │   │   │
│  │  │  ┌─────────────────────────────────────────────────────────────┐        │   │   │
│  │  │  │  Test Generation Endpoints                                  │        │   │   │
│  │  │  │  POST /api/generate/text           - Text to Test           │        │   │   │
│  │  │  │  POST /api/generate/screenshot     - Screenshot to Test     │        │   │   │
│  │  │  │  POST /api/generate/csv            - CSV to Test            │        │   │   │
│  │  │  │  POST /api/generate/json           - JSON to Test           │        │   │   │
│  │  │  │  POST /api/generate/ai-powered     - AI Analysis to Test    │        │   │   │
│  │  │  └─────────────────────────────────────────────────────────────┘        │   │   │
│  │  │  ┌─────────────────────────────────────────────────────────────┐        │   │   │
│  │  │  │  Test Execution Endpoints                                   │        │   │   │
│  │  │  │  POST /api/build                   - Build Test Project     │        │   │   │
│  │  │  │  POST /api/execute                 - Execute Test           │        │   │   │
│  │  │  │  POST /api/build-and-run/{name}    - Build + Run Test       │        │   │   │
│  │  │  └─────────────────────────────────────────────────────────────┘        │   │   │
│  │  │  ┌─────────────────────────────────────────────────────────────┐        │   │   │
│  │  │  │  File Management Endpoints                                  │        │   │   │
│  │  │  │  GET  /api/files/generated         - List Generated Tests   │        │   │   │
│  │  │  │  GET  /api/files/content           - Get Test File Content  │        │   │   │
│  │  │  │  GET  /api/files/screenshots       - List Screenshots       │        │   │   │
│  │  │  │  GET  /api/files/logs              - List Log Files         │        │   │   │
│  │  │  │  GET  /api/files/reports           - List Reports           │        │   │   │
│  │  │  │  GET  /api/test-cases/organized    - Organized Test List    │        │   │   │
│  │  │  │  GET  /api/test-cases/by-type      - Tests by Type          │        │   │   │
│  │  │  └─────────────────────────────────────────────────────────────┘        │   │   │
│  │  │  ┌─────────────────────────────────────────────────────────────┐        │   │   │
│  │  │  │  Chat & AI Interaction Endpoints                            │        │   │   │
│  │  │  │  POST /api/chat/send               - Chat with AI           │        │   │   │
│  │  │  │  POST /api/chat/analyze-failure    - Analyze Failed Test    │        │   │   │
│  │  │  │  POST /api/chat/fix-code           - Auto-fix Test Code     │        │   │   │
│  │  │  │  POST /api/chat/execute-test       - Execute via Chat       │        │   │   │
│  │  │  │  GET  /api/chat/history            - Chat History           │        │   │   │
│  │  │  │  POST /api/chat/clear              - Clear History          │        │   │   │
│  │  │  └─────────────────────────────────────────────────────────────┘        │   │   │
│  │  │  ┌─────────────────────────────────────────────────────────────┐        │   │   │
│  │  │  │  System Endpoints                                           │        │   │   │
│  │  │  │  GET  /api/health                  - Health Check           │        │   │   │
│  │  │  │  GET  /api/ollama/status           - Ollama Status          │        │   │   │
│  │  │  │  GET  /api/ollama/models           - Available Models       │        │   │   │
│  │  │  └─────────────────────────────────────────────────────────────┘        │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  └─────────────────────────────────────────────────────────────────────────────────┘   │
└────────────────────────────────────────┬────────────────────────────────────────────────┘
                                         │
                                         │
┌────────────────────────────────────────▼────────────────────────────────────────────────┐
│                              BUSINESS LOGIC LAYER (Services)                             │
│  ┌─────────────────────────────────────────────────────────────────────────────────┐   │
│  │  Internal Python Services (Your Custom Code)                                     │   │
│  │                                                                                   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  1. ClaudeChatService (claude_chat_service.py)                           │   │   │
│  │  │  ┌────────────────────────────────────────────────────────────────────┐  │   │   │
│  │  │  │  Purpose: AI Chat & Code Generation Wrapper                       │  │   │   │
│  │  │  │  ├── Initialize Anthropic Client                                  │  │   │   │
│  │  │  │  ├── Manage Conversation History                                  │  │   │   │
│  │  │  │  ├── Build System Prompts                                         │  │   │   │
│  │  │  │  ├── Send Messages to Claude API                                  │  │   │   │
│  │  │  │  ├── Handle Tool Use (read_file, write_file, run_command)         │  │   │   │
│  │  │  │  ├── Parse AI Responses                                           │  │   │   │
│  │  │  │  ├── Error Handling & Retry Logic                                 │  │   │   │
│  │  │  │  └── Response Streaming Support                                   │  │   │   │
│  │  │  └────────────────────────────────────────────────────────────────────┘  │   │   │
│  │  │  Key Methods:                                                             │   │   │
│  │  │  - send_message(message: str, context: Dict) -> Dict                     │   │   │
│  │  │  - _build_system_prompt(context: Dict) -> str                            │   │   │
│  │  │  - _execute_tool(tool_name: str, tool_input: Dict) -> Any                │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  │                                                                                   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  2. AIElementDetector (ai_element_detector.py)                           │   │   │
│  │  │  ┌────────────────────────────────────────────────────────────────────┐  │   │   │
│  │  │  │  Purpose: Screenshot Analysis & Element Detection                 │  │   │   │
│  │  │  │  ├── Image Encoding (Base64)                                      │  │   │   │
│  │  │  │  ├── Claude Vision API Integration                                │  │   │   │
│  │  │  │  ├── Comprehensive Element Analysis                               │  │   │   │
│  │  │  │  ├── UI Element Detection (Inputs, Buttons, Links, etc.)          │  │   │   │
│  │  │  │  ├── Self-Healing Locator Generation                              │  │   │   │
│  │  │  │  ├── Multi-Strategy Locators (XPath, CSS, ID, Name)               │  │   │   │
│  │  │  │  ├── Test Code Generation from Elements                           │  │   │   │
│  │  │  │  └── Input Steps Documentation Generation                         │  │   │   │
│  │  │  └────────────────────────────────────────────────────────────────────┘  │   │   │
│  │  │  Key Methods:                                                             │   │   │
│  │  │  - analyze_screenshot_comprehensive(path: str) -> Dict                   │   │   │
│  │  │  - analyze_screenshot(path: str, steps: List) -> Dict                    │   │   │
│  │  │  - generate_test_code_from_screenshots(name, url, analysis) -> str       │   │   │
│  │  │  - generate_input_steps_from_screenshots(name, url, analysis) -> str     │   │   │
│  │  │  - encode_image(image_path: str) -> str                                  │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  │                                                                                   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  3. TextToCodeGenerator (src/generators/text_to_code_generator.py)       │   │   │
│  │  │  ┌────────────────────────────────────────────────────────────────────┐  │   │   │
│  │  │  │  Purpose: Template-Based Code Generation (Fallback)               │  │   │   │
│  │  │  │  ├── Generate C# NUnit Tests                                      │  │   │   │
│  │  │  │  ├── EnhancedTestBase Inheritance                                 │  │   │   │
│  │  │  │  ├── Namespace Management (Smoke/Regression)                      │  │   │   │
│  │  │  │  ├── Login Flow Generation                                        │  │   │   │
│  │  │  │  ├── Test Step Implementation                                     │  │   │   │
│  │  │  │  ├── Element Locator Strategies                                   │  │   │   │
│  │  │  │  ├── Screenshot Integration                                       │  │   │   │
│  │  │  │  └── Instructions File Generation                                 │  │   │   │
│  │  │  └────────────────────────────────────────────────────────────────────┘  │   │   │
│  │  │  Key Methods:                                                             │   │   │
│  │  │  - generate_from_text(name, desc, url, steps, ...) -> Path               │   │   │
│  │  │  - _generate_test_code(...) -> str                                        │   │   │
│  │  │  - _generate_instructions_text(...) -> str                                │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  │                                                                                   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  4. TestResultOrganizer (test_result_organizer.py)                       │   │   │
│  │  │  ┌────────────────────────────────────────────────────────────────────┐  │   │   │
│  │  │  │  Purpose: File System Organization & Management                   │  │   │   │
│  │  │  │  ├── Project Structure Management                                 │  │   │   │
│  │  │  │  ├── Test Type Organization (Smoke/Regression)                    │  │   │   │
│  │  │  │  ├── Directory Creation                                           │  │   │   │
│  │  │  │  ├── Test File Storage                                            │  │   │   │
│  │  │  │  ├── Result Storage (Logs, Screenshots, Reports)                  │  │   │   │
│  │  │  │  ├── Artifact Management                                          │  │   │   │
│  │  │  │  └── Execution Time Tracking                                      │  │   │   │
│  │  │  └────────────────────────────────────────────────────────────────────┘  │   │   │
│  │  │  Directory Structure:                                                     │   │   │
│  │  │  tests/                                                                   │   │   │
│  │  │  ├── smoke_tests/                                                         │   │   │
│  │  │  │   ├── generated/           (Generated test files)                     │   │   │
│  │  │  │   ├── results/             (Test execution results)                   │   │   │
│  │  │  │   └── GeneratedTests.csproj                                            │   │   │
│  │  │  └── regression_tests/                                                    │   │   │
│  │  │      └── (same structure)                                                 │   │   │
│  │  │                                                                            │   │   │
│  │  │  Key Methods:                                                             │   │   │
│  │  │  - save_test_file(test_name, test_type, content) -> Path                 │   │   │
│  │  │  - get_organized_structure() -> Dict                                      │   │   │
│  │  │  - get_test_files_by_type(test_type) -> List                              │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  │                                                                                   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  5. OllamaProvider (ai_providers/ollama_provider.py) [Optional]          │   │   │
│  │  │  ┌────────────────────────────────────────────────────────────────────┐  │   │   │
│  │  │  │  Purpose: Local LLM Integration                                   │  │   │   │
│  │  │  │  ├── Ollama HTTP API Client                                       │  │   │   │
│  │  │  │  ├── Model Selection                                               │  │   │   │
│  │  │  │  ├── Offline Code Generation                                      │  │   │   │
│  │  │  │  └── No API Key Required                                          │  │   │   │
│  │  │  └────────────────────────────────────────────────────────────────────┘  │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  │                                                                                   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  6. PIIDetector (utils/pii_detector.py) [Optional]                       │   │   │
│  │  │  ┌────────────────────────────────────────────────────────────────────┐  │   │   │
│  │  │  │  Purpose: Personally Identifiable Information Detection           │  │   │   │
│  │  │  │  ├── Detect Sensitive Data (Email, SSN, Phone, etc.)              │  │   │   │
│  │  │  │  ├── Redact PII from Logs                                         │  │   │   │
│  │  │  │  └── Security Compliance                                          │  │   │   │
│  │  │  └────────────────────────────────────────────────────────────────────┘  │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  └─────────────────────────────────────────────────────────────────────────────────┘   │
└────────────────────────────────────────┬────────────────────────────────────────────────┘
                                         │
                                         │ API Calls
                                         │
┌────────────────────────────────────────▼────────────────────────────────────────────────┐
│                           EXTERNAL AI INTEGRATION LAYER                                  │
│  ┌─────────────────────────────────────────────────────────────────────────────────┐   │
│  │  External AI Service Providers                                                   │   │
│  │                                                                                   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  Claude API (Anthropic)                                                   │   │   │
│  │  │  ┌────────────────────────────────────────────────────────────────────┐  │   │   │
│  │  │  │  Endpoint: https://api.anthropic.com/v1/messages                  │  │   │   │
│  │  │  │  Model: claude-sonnet-4-5-20250929                                │  │   │   │
│  │  │  │  Authentication: API Key (ANTHROPIC_API_KEY)                      │  │   │   │
│  │  │  │  Capabilities:                                                    │  │   │   │
│  │  │  │  ├── Text Generation (Code, Documentation)                        │  │   │   │
│  │  │  │  ├── Vision Analysis (Screenshot Understanding)                   │  │   │   │
│  │  │  │  ├── Tool Use (Function Calling)                                  │  │   │   │
│  │  │  │  ├── Long Context (200K tokens)                                   │  │   │   │
│  │  │  │  └── JSON Output Mode                                             │  │   │   │
│  │  │  │  Pricing:                                                         │  │   │   │
│  │  │  │  ├── Input: $3/million tokens                                     │  │   │   │
│  │  │  │  └── Output: $15/million tokens                                   │  │   │   │
│  │  │  │  Rate Limits:                                                     │  │   │   │
│  │  │  │  ├── Tier 1: 50 requests/minute                                   │  │   │   │
│  │  │  │  └── Tier 2+: Higher limits with usage                            │  │   │   │
│  │  │  └────────────────────────────────────────────────────────────────────┘  │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  │                                                                                   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  Gemini API (Google)                                                      │   │   │
│  │  │  ┌────────────────────────────────────────────────────────────────────┐  │   │   │
│  │  │  │  Endpoint: https://generativelanguage.googleapis.com/v1/models    │  │   │   │
│  │  │  │  Model: gemini-1.5-pro or gemini-2.0-flash                        │  │   │   │
│  │  │  │  Authentication: API Key (GOOGLE_API_KEY)                         │  │   │   │
│  │  │  │  Capabilities:                                                    │  │   │   │
│  │  │  │  ├── Text Generation                                              │  │   │   │
│  │  │  │  ├── Vision Analysis                                              │  │   │   │
│  │  │  │  ├── Function Calling                                             │  │   │   │
│  │  │  │  └── JSON Mode                                                    │  │   │   │
│  │  │  │  Pricing:                                                         │  │   │   │
│  │  │  │  ├── Input: $0.125-$3.50/million tokens (model dependent)        │  │   │   │
│  │  │  │  └── Output: $0.375-$10.50/million tokens                         │  │   │   │
│  │  │  └────────────────────────────────────────────────────────────────────┘  │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  │                                                                                   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  Ollama (Local/Self-Hosted) [Optional]                                    │   │   │
│  │  │  ┌────────────────────────────────────────────────────────────────────┐  │   │   │
│  │  │  │  Endpoint: http://localhost:11434/api/generate                    │  │   │   │
│  │  │  │  Models: qwen2.5-coder:7b, codellama, mistral, etc.               │  │   │   │
│  │  │  │  Authentication: None (Local)                                     │  │   │   │
│  │  │  │  Capabilities:                                                    │  │   │   │
│  │  │  │  ├── Text Generation (Offline)                                    │  │   │   │
│  │  │  │  ├── Code Generation                                              │  │   │   │
│  │  │  │  ├── No API Key Required                                          │  │   │   │
│  │  │  │  └── Full Privacy (No data leaves server)                         │  │   │   │
│  │  │  │  Benefits:                                                        │  │   │   │
│  │  │  │  ├── Free (No per-token costs)                                    │  │   │   │
│  │  │  │  ├── No Rate Limits                                               │  │   │   │
│  │  │  │  └── Works Offline                                                │  │   │   │
│  │  │  └────────────────────────────────────────────────────────────────────┘  │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  └─────────────────────────────────────────────────────────────────────────────────┘   │
└────────────────────────────────────────┬────────────────────────────────────────────────┘
                                         │
                                         │ Generated Code
                                         │
┌────────────────────────────────────────▼────────────────────────────────────────────────┐
│                              CODE TRANSFORMATION LAYER                                   │
│  ┌─────────────────────────────────────────────────────────────────────────────────┐   │
│  │  Code Processing Pipeline                                                        │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  Step 1: AI Response Parsing                                             │   │   │
│  │  │  ├── Extract code from markdown blocks (```csharp)                       │   │   │
│  │  │  ├── Remove explanatory text                                             │   │   │
│  │  │  ├── Clean formatting                                                    │   │   │
│  │  │  └── Validate syntax                                                     │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  Step 2: Code Enhancement                                                │   │   │
│  │  │  ├── Add using statements                                                │   │   │
│  │  │  ├── Add namespace declaration                                           │   │   │
│  │  │  ├── Inject EnhancedTestBase inheritance                                 │   │   │
│  │  │  ├── Add screenshot calls                                                │   │   │
│  │  │  └── Add logging statements                                              │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  Step 3: File Organization                                               │   │   │
│  │  │  ├── Determine test type (smoke/regression)                              │   │   │
│  │  │  ├── Sanitize test name                                                  │   │   │
│  │  │  ├── Generate file paths                                                 │   │   │
│  │  │  └── Create directory structure                                          │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  Step 4: File Writing                                                    │   │   │
│  │  │  ├── Write .cs test file                                                 │   │   │
│  │  │  ├── Write _Instructions.txt                                             │   │   │
│  │  │  ├── Write _analysis.json (for screenshots)                              │   │   │
│  │  │  └── Update .csproj if needed                                            │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  └─────────────────────────────────────────────────────────────────────────────────┘   │
└────────────────────────────────────────┬────────────────────────────────────────────────┘
                                         │
                                         │
┌────────────────────────────────────────▼────────────────────────────────────────────────┐
│                                DATA PERSISTENCE LAYER                                    │
│  ┌─────────────────────────────────────────────────────────────────────────────────┐   │
│  │  File System Storage                                                             │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  Test Files (.cs)                                                         │   │   │
│  │  │  Location: tests/{smoke|regression}_tests/generated/                     │   │   │
│  │  │  Format: C# NUnit test files                                             │   │   │
│  │  │  Naming: {TestName}.cs                                                   │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  Instructions Files (.txt)                                               │   │   │
│  │  │  Location: tests/{smoke|regression}_tests/generated/                     │   │   │
│  │  │  Format: Plain text markdown                                             │   │   │
│  │  │  Content: Original test requirements and steps                           │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  Analysis Files (.json)                                                  │   │   │
│  │  │  Location: tests/{smoke|regression}_tests/generated/                     │   │   │
│  │  │  Format: JSON                                                            │   │   │
│  │  │  Content: Screenshot analysis results, detected elements                 │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  Test Results                                                            │   │   │
│  │  │  Location: tests/{smoke|regression}_tests/results/{TestName}/            │   │   │
│  │  │  ├── build.log                  (Build output)                           │   │   │
│  │  │  ├── test_output.log            (Test execution logs)                    │   │   │
│  │  │  ├── screenshots/               (Test screenshots)                       │   │   │
│  │  │  └── execution_time/            (Performance metrics)                    │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  Configuration Files                                                     │   │   │
│  │  │  ├── .env                       (Environment variables, API keys)        │   │   │
│  │  │  ├── vite.config.js            (Frontend build config)                  │   │   │
│  │  │  ├── GeneratedTests.csproj     (.NET project file)                      │   │   │
│  │  │  └── EnhancedTestBase.cs       (Base test class)                        │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  └─────────────────────────────────────────────────────────────────────────────────┘   │
└────────────────────────────────────────┬────────────────────────────────────────────────┘
                                         │
                                         │
┌────────────────────────────────────────▼────────────────────────────────────────────────┐
│                              TEST EXECUTION LAYER (.NET)                                 │
│  ┌─────────────────────────────────────────────────────────────────────────────────┐   │
│  │  .NET 8.0 Runtime + NUnit + Selenium                                             │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  Build Process (dotnet build)                                            │   │   │
│  │  │  ├── Restore NuGet packages                                              │   │   │
│  │  │  ├── Compile C# code                                                     │   │   │
│  │  │  ├── Validate syntax                                                     │   │   │
│  │  │  └── Generate assembly (.dll)                                            │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  Test Execution (dotnet test)                                            │   │   │
│  │  │  ├── Initialize NUnit runner                                             │   │   │
│  │  │  ├── Load test assemblies                                                │   │   │
│  │  │  ├── Execute [SetUp] methods                                             │   │   │
│  │  │  ├── Run [Test] methods                                                  │   │   │
│  │  │  ├── Execute [TearDown] methods                                          │   │   │
│  │  │  └── Generate test results                                               │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  EnhancedTestBase Features                                               │   │   │
│  │  │  ├── Driver Initialization (ChromeDriver)                                │   │   │
│  │  │  ├── Self-Healing Locators (5-10 fallback strategies)                    │   │   │
│  │  │  ├── Element Highlighting (Visual feedback)                              │   │   │
│  │  │  ├── Iframe Auto-Detection & Switching                                   │   │   │
│  │  │  ├── Smart Waits (Explicit + Implicit)                                   │   │   │
│  │  │  ├── Screenshot Capture (Auto + Manual)                                  │   │   │
│  │  │  ├── Organized File Paths                                                │   │   │
│  │  │  └── Execution Time Tracking                                             │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  │  ┌──────────────────────────────────────────────────────────────────────────┐   │   │
│  │  │  Selenium WebDriver                                                      │   │   │
│  │  │  ├── Chrome/Firefox/Edge Driver                                          │   │   │
│  │  │  ├── Browser Automation                                                  │   │   │
│  │  │  ├── Element Location (By.Id, By.XPath, By.CSS)                          │   │   │
│  │  │  ├── User Actions (Click, SendKeys, Submit)                              │   │   │
│  │  │  ├── Waits (Explicit, Implicit, Fluent)                                  │   │   │
│  │  │  └── Screenshot Capture                                                  │   │   │
│  │  └──────────────────────────────────────────────────────────────────────────┘   │   │
│  └─────────────────────────────────────────────────────────────────────────────────┘   │
└────────────────────────────────────────┬────────────────────────────────────────────────┘
                                         │
                                         │
┌────────────────────────────────────────▼────────────────────────────────────────────────┐
│                                 BROWSER LAYER                                            │
│  ┌─────────────────────────────────────────────────────────────────────────────────┐   │
│  │  Web Browser (Chrome/Firefox/Edge)                                               │   │
│  │  ├── Navigate to URLs                                                            │   │
│  │  ├── Render HTML/CSS/JavaScript                                                  │   │
│  │  ├── Execute user interactions                                                   │   │
│  │  └── Capture screenshots                                                         │   │
│  └─────────────────────────────────────────────────────────────────────────────────┘   │
└────────────────────────────────────────┬────────────────────────────────────────────────┘
                                         │
                                         │
┌────────────────────────────────────────▼────────────────────────────────────────────────┐
│                          APPLICATION UNDER TEST (AUT)                                    │
│  ┌─────────────────────────────────────────────────────────────────────────────────┐   │
│  │  Target Application (e.g., MedJourney)                                           │   │
│  │  URL: https://medjourney-dev.nstarxinc.com                                       │   │
│  │  ├── Login Page                                                                  │   │
│  │  ├── Dashboard                                                                   │   │
│  │  ├── Forms & Data Entry                                                          │   │
│  │  └── Various Features                                                            │   │
│  └─────────────────────────────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────────────────────────────┘
```

---

## Security Architecture

```
┌─────────────────────────────────────────────────────────────────────────────────────────┐
│                               SECURITY LAYERS                                            │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  1. Environment Variable Security                                                 │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Sensitive Data Storage (.env file)                                        │  │  │
│  │  │  ├── ANTHROPIC_API_KEY=sk-ant-api03-...                                   │  │  │
│  │  │  ├── GOOGLE_API_KEY=AIza...                                                │  │  │
│  │  │  ├── OPENAI_API_KEY=sk-...                                                 │  │  │
│  │  │  └── Never committed to Git (.gitignore)                                   │  │  │
│  │  │                                                                             │  │  │
│  │  │  Access Pattern:                                                           │  │  │
│  │  │  Backend: os.getenv("ANTHROPIC_API_KEY")                                   │  │  │
│  │  │  Frontend: Never has access to API keys                                    │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  2. CORS (Cross-Origin Resource Sharing)                                          │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  FastAPI CORS Middleware                                                   │  │  │
│  │  │  allow_origins = [                                                         │  │  │
│  │  │      "http://localhost:3000",  # Development                               │  │  │
│  │  │      "http://localhost:3005",  # Current frontend                          │  │  │
│  │  │      "http://localhost:5173"   # Vite default                              │  │  │
│  │  │  ]                                                                          │  │  │
│  │  │  allow_credentials = True                                                  │  │  │
│  │  │  allow_methods = ["GET", "POST", "PUT", "DELETE"]                          │  │  │
│  │  │  allow_headers = ["Content-Type", "Authorization"]                         │  │  │
│  │  │                                                                             │  │  │
│  │  │  Security:                                                                 │  │  │
│  │  │  ✅ Only specified origins allowed                                         │  │  │
│  │  │  ✅ Prevents unauthorized domains                                          │  │  │
│  │  │  ✅ Configurable for production                                            │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  3. Input Validation                                                               │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Pydantic Model Validation                                                 │  │  │
│  │  │  class TextGenerateRequest(BaseModel):                                     │  │  │
│  │  │      testName: str                    # Required                           │  │  │
│  │  │      url: str                         # Required                           │  │  │
│  │  │      instructions: str                # Required                           │  │  │
│  │  │      config: ConfigModel              # Required                           │  │  │
│  │  │      username: Optional[str]          # Optional                           │  │  │
│  │  │                                                                             │  │  │
│  │  │  Security Benefits:                                                        │  │  │
│  │  │  ✅ Type checking                                                          │  │  │
│  │  │  ✅ Required field validation                                              │  │  │
│  │  │  ✅ Prevents injection attacks                                             │  │  │
│  │  │  ✅ Automatic 422 errors for invalid data                                  │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  4. File Path Sanitization                                                        │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Prevent Directory Traversal                                               │  │  │
│  │  │  # Sanitize test name                                                      │  │  │
│  │  │  sanitized_name = ''.join(                                                 │  │  │
│  │  │      c if c.isalnum() else '_' for c in test_name                          │  │  │
│  │  │  )                                                                          │  │  │
│  │  │                                                                             │  │  │
│  │  │  Security:                                                                 │  │  │
│  │  │  ✅ Removes ../../../ patterns                                             │  │  │
│  │  │  ✅ Only alphanumeric + underscore allowed                                 │  │  │
│  │  │  ✅ Prevents path traversal attacks                                        │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  5. PII Detection (Optional)                                                      │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Sensitive Data Redaction                                                  │  │  │
│  │  │  - Detects: Emails, SSN, Phone numbers, Credit cards                       │  │  │
│  │  │  - Redacts from logs and screenshots                                       │  │  │
│  │  │  - Regex-based pattern matching                                            │  │  │
│  │  │  - GDPR/CCPA compliance                                                    │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  6. Error Handling (No Sensitive Data Leaks)                                      │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Safe Error Messages                                                       │  │  │
│  │  │  try:                                                                       │  │  │
│  │  │      response = claude_service.send_message(prompt)                        │  │  │
│  │  │  except Exception as e:                                                     │  │  │
│  │  │      # Never expose API keys or internal paths                             │  │  │
│  │  │      raise HTTPException(                                                   │  │  │
│  │  │          status_code=503,                                                   │  │  │
│  │  │          detail="AI service unavailable"  # Generic message                │  │  │
│  │  │      )                                                                      │  │  │
│  │  │                                                                             │  │  │
│  │  │  Security:                                                                 │  │  │
│  │  │  ✅ No stack traces to client                                              │  │  │
│  │  │  ✅ No API key exposure                                                    │  │  │
│  │  │  ✅ Generic error messages                                                 │  │  │
│  │  │  ✅ Detailed logs server-side only                                         │  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
│                                                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────────────┐  │
│  │  7. Credential Management in Tests                                                │  │
│  │  ┌────────────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Test Credentials                                                          │  │  │
│  │  │  - Stored in: .env file or secure vault                                    │  │  │
│  │  │  - Never hardcoded in test files                                           │  │  │
│  │  │  - Masked in logs: "shree_009" → "shre***"                                 │  │  │
│  │  │  - Redacted from screenshots                                               │  │  │
│  │  │                                                                             │  │  │
│  │  │  Best Practice:                                                            │  │  │
│  │  │  private string Username => Environment.GetEnvironmentVariable("TEST_USER");│  │  │
│  │  │  private string Password => Environment.GetEnvironmentVariable("TEST_PASS");│  │  │
│  │  └────────────────────────────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────────────────────────────┘
```

---

## Data Flow - Complete Request Lifecycle

### Example: Screenshot Upload → Test Generation → Execution

```
┌─────────────┐
│   USER      │
│  Browser    │
└──────┬──────┘
       │
       │ 1. User uploads screenshot via drag & drop
       │
       ▼
┌──────────────────────────────────────┐
│  InputTab.jsx (React Component)      │
│  - handleScreenshotUpload()          │
│  - Convert File to Base64            │
│  - Build request payload             │
└──────┬───────────────────────────────┘
       │
       │ 2. POST /api/generate/screenshot
       │    {
       │      screenshots: ["data:image/png;base64,..."],
       │      testName: "Login_test",
       │      url: "https://example.com",
       │      generationMode: "test_case",
       │      testType: "smoke"
       │    }
       │
       ▼
┌──────────────────────────────────────┐
│  FastAPI Server (api_server.py)      │
│  - Validate request with Pydantic    │
│  - Extract screenshots array         │
└──────┬───────────────────────────────┘
       │
       │ 3. Decode Base64 images
       │    Save to temp files
       │
       ▼
┌──────────────────────────────────────┐
│  AIElementDetector Service           │
│  - For each screenshot:              │
│    └─ analyze_screenshot_            │
│       comprehensive()                │
└──────┬───────────────────────────────┘
       │
       │ 4. Send to Claude Vision API
       │
       ▼
┌──────────────────────────────────────┐
│  Claude API (Anthropic)              │
│  - Analyze image                     │
│  - Identify UI elements              │
│  - Return JSON:                      │
│    {                                 │
│      "elements": [                   │
│        {                             │
│          "type": "input",            │
│          "label": "Username",        │
│          "locators": [...]           │
│        }                             │
│      ]                               │
│    }                                 │
└──────┬───────────────────────────────┘
       │
       │ 5. Return analysis
       │
       ▼
┌──────────────────────────────────────┐
│  AIElementDetector Service           │
│  - Parse JSON response               │
│  - Collect all elements              │
│  - generate_test_code_from_          │
│    screenshots()                     │
│  - Transform elements to C# code     │
└──────┬───────────────────────────────┘
       │
       │ 6. Generated C# code:
       │    - NUnit test class
       │    - Self-healing locators
       │    - EnhancedTestBase inheritance
       │
       ▼
┌──────────────────────────────────────┐
│  TestResultOrganizer Service         │
│  - Sanitize test name                │
│  - Determine file path               │
│  - Create directories                │
│  - Save Login_test.cs                │
│  - Save Login_test_analysis.json     │
└──────┬───────────────────────────────┘
       │
       │ 7. Return success response
       │    {
       │      "success": true,
       │      "file_info": {
       │        "name": "Login_test.cs",
       │        "path": "tests/smoke_tests/generated/",
       │        "elements_detected": 6
       │      }
       │    }
       │
       ▼
┌──────────────────────────────────────┐
│  InputTab.jsx (React)                │
│  - Show success toast                │
│  - Refresh test list                 │
│  - Display "Test generated!"         │
└──────┬───────────────────────────────┘
       │
       │ 8. User navigates to "Generated Tests" tab
       │
       ▼
┌──────────────────────────────────────┐
│  GeneratedTestsTab.jsx               │
│  - GET /api/test-cases/organized     │
│  - Display Login_test in list        │
│  - User clicks "Run" button          │
└──────┬───────────────────────────────┘
       │
       │ 9. POST /api/build-and-run/Login_test
       │
       ▼
┌──────────────────────────────────────┐
│  FastAPI Server (api_server.py)      │
│  - Find test file                    │
│  - Execute subprocess                │
│    └─ dotnet build                   │
│    └─ dotnet test --filter           │
└──────┬───────────────────────────────┘
       │
       │ 10. Build C# project
       │
       ▼
┌──────────────────────────────────────┐
│  .NET Build Process                  │
│  - Compile Login_test.cs             │
│  - Restore NuGet packages            │
│  - Generate assembly                 │
└──────┬───────────────────────────────┘
       │
       │ 11. Execute test
       │
       ▼
┌──────────────────────────────────────┐
│  NUnit Test Runner                   │
│  - Initialize EnhancedTestBase       │
│  - Create ChromeDriver                │
│  - Run test steps:                   │
│    1. Navigate to URL                │
│    2. Find username field (5 locators)│
│    3. Enter "shree_009"              │
│    4. Find password field            │
│    5. Enter password                 │
│    6. Click Sign In                  │
│    7. Verify login success           │
│  - Take screenshots at each step     │
│  - Save results                      │
└──────┬───────────────────────────────┘
       │
       │ 12. Test completes
       │     - build.log
       │     - test_output.log
       │     - screenshots/
       │
       ▼
┌──────────────────────────────────────┐
│  TestResultOrganizer                 │
│  - Save logs to results/Login_test/  │
│  - Organize screenshots              │
│  - Track execution time              │
└──────┬───────────────────────────────┘
       │
       │ 13. Return test results
       │     {
       │       "success": true,
       │       "passed": 1,
       │       "failed": 0,
       │       "execution_time": "17.2s",
       │       "log_path": "..."
       │     }
       │
       ▼
┌──────────────────────────────────────┐
│  GeneratedTestsTab.jsx               │
│  - Update test status ✅             │
│  - Show execution time               │
│  - Enable "View Results" button      │
└──────┬───────────────────────────────┘
       │
       │ 14. User clicks "View Results"
       │
       ▼
┌──────────────────────────────────────┐
│  ExecutionResultsTab.jsx             │
│  - GET /api/files/logs               │
│  - Display test output               │
│  - Show screenshots                  │
│  - Show pass/fail status             │
└──────────────────────────────────────┘
```

---

## Error Handling & Resilience

```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                          ERROR HANDLING STRATEGY                                 │
│                                                                                  │
│  ┌───────────────────────────────────────────────────────────────────────────┐  │
│  │  1. AI Service Failures                                                    │  │
│  │  ┌─────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Retry Logic with Exponential Backoff                               │  │  │
│  │  │                                                                      │  │  │
│  │  │  max_retries = 3                                                     │  │  │
│  │  │  retry_delay = 2  # seconds                                          │  │  │
│  │  │                                                                      │  │  │
│  │  │  for attempt in range(max_retries):                                 │  │  │
│  │  │      try:                                                            │  │  │
│  │  │          response = claude_service.send_message(prompt)             │  │  │
│  │  │          break  # Success                                            │  │  │
│  │  │      except OverloadedError:                                         │  │  │
│  │  │          wait_time = retry_delay * (2 ** attempt)                   │  │  │
│  │  │          time.sleep(wait_time)  # 2s, 4s, 8s                        │  │  │
│  │  │                                                                      │  │  │
│  │  │  Fallback: Use TextToCodeGenerator (template-based)                 │  │  │
│  │  │                                                                      │  │  │
│  │  │  Errors Handled:                                                    │  │  │
│  │  │  ✅ 529 Overloaded                                                   │  │  │
│  │  │  ✅ 429 Rate Limit                                                   │  │  │
│  │  │  ✅ 500 Server Error                                                 │  │  │
│  │  │  ✅ Network Timeout                                                  │  │  │
│  │  │  ✅ 404 Model Not Found → Update model name                         │  │  │
│  │  └─────────────────────────────────────────────────────────────────────┘  │  │
│  └───────────────────────────────────────────────────────────────────────────┘  │
│                                                                                  │
│  ┌───────────────────────────────────────────────────────────────────────────┐  │
│  │  2. Frontend Error Handling                                               │  │
│  │  ┌─────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Axios Interceptors                                                  │  │  │
│  │  │                                                                      │  │  │
│  │  │  axios.interceptors.response.use(                                   │  │  │
│  │  │      response => response,                                           │  │  │
│  │  │      error => {                                                      │  │  │
│  │  │          if (error.response?.status === 503) {                       │  │  │
│  │  │              toast.error("AI service unavailable, using template")  │  │  │
│  │  │          } else if (error.response?.status === 500) {                │  │  │
│  │  │              toast.error("Server error, please try again")          │  │  │
│  │  │          } else {                                                    │  │  │
│  │  │              toast.error("Request failed")                          │  │  │
│  │  │          }                                                           │  │  │
│  │  │          return Promise.reject(error)                                │  │  │
│  │  │      }                                                               │  │  │
│  │  │  )                                                                   │  │  │
│  │  │                                                                      │  │  │
│  │  │  Benefits:                                                           │  │  │
│  │  │  ✅ User-friendly error messages                                     │  │  │
│  │  │  ✅ Toast notifications                                              │  │  │
│  │  │  ✅ Graceful degradation                                             │  │  │
│  │  └─────────────────────────────────────────────────────────────────────┘  │  │
│  └───────────────────────────────────────────────────────────────────────────┘  │
│                                                                                  │
│  ┌───────────────────────────────────────────────────────────────────────────┐  │
│  │  3. Test Execution Failures                                               │  │
│  │  ┌─────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Self-Healing Locators                                               │  │  │
│  │  │                                                                      │  │  │
│  │  │  By[] locators = new By[] {                                          │  │  │
│  │  │      By.Name("username"),           // Priority 1                   │  │  │
│  │  │      By.Id("user-input"),           // Priority 2                   │  │  │
│  │  │      By.XPath("//input[@name='username']"),  // Priority 3          │  │  │
│  │  │      By.CssSelector("input[type='text']"),   // Priority 4          │  │  │
│  │  │      By.XPath("//input[1]")         // Fallback                     │  │  │
│  │  │  };                                                                  │  │  │
│  │  │                                                                      │  │  │
│  │  │  // Try each locator until one works                                │  │  │
│  │  │  IWebElement element = FindElement(locators);                        │  │  │
│  │  │                                                                      │  │  │
│  │  │  Benefits:                                                           │  │  │
│  │  │  ✅ Handles DOM changes                                              │  │  │
│  │  │  ✅ Multiple fallback strategies                                     │  │  │
│  │  │  ✅ Reduces test fragility                                           │  │  │
│  │  └─────────────────────────────────────────────────────────────────────┘  │  │
│  └───────────────────────────────────────────────────────────────────────────┘  │
│                                                                                  │
│  ┌───────────────────────────────────────────────────────────────────────────┐  │
│  │  4. Build Failures                                                        │  │
│  │  ┌─────────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Syntax Validation                                                   │  │  │
│  │  │                                                                      │  │  │
│  │  │  - Validate C# syntax before saving                                  │  │  │
│  │  │  - Check for missing braces                                          │  │  │
│  │  │  - Verify class/method structure                                     │  │  │
│  │  │  - Return build errors to frontend                                   │  │  │
│  │  │                                                                      │  │  │
│  │  │  If build fails:                                                     │  │  │
│  │  │  - Parse error messages                                              │  │  │
│  │  │  - Identify problematic lines                                        │  │  │
│  │  │  - Offer auto-fix via /api/chat/fix-code                            │  │  │
│  │  └─────────────────────────────────────────────────────────────────────┘  │  │
│  └───────────────────────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────────────────────┘
```

---

## Deployment Architecture

```
┌──────────────────────────────────────────────────────────────────────────────┐
│                        DEPLOYMENT OPTIONS                                     │
│                                                                               │
│  ┌────────────────────────────────────────────────────────────────────────┐  │
│  │  Option 1: Local Development (Current)                                 │  │
│  │  ┌──────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Frontend: npm run dev (Port 3005)                               │  │  │
│  │  │  Backend: python api_server.py --port=8005                        │  │  │
│  │  │  Test Execution: dotnet test (local .NET runtime)                 │  │  │
│  │  │  Browser: Local ChromeDriver                                      │  │  │
│  │  │                                                                    │  │  │
│  │  │  Pros:                                                             │  │  │
│  │  │  ✅ Fast iteration                                                 │  │  │
│  │  │  ✅ Easy debugging                                                 │  │  │
│  │  │  ✅ No deployment complexity                                       │  │  │
│  │  │                                                                    │  │  │
│  │  │  Cons:                                                             │  │  │
│  │  │  ❌ Not accessible remotely                                        │  │  │
│  │  │  ❌ Requires local setup                                           │  │  │
│  │  └──────────────────────────────────────────────────────────────────┘  │  │
│  └────────────────────────────────────────────────────────────────────────┘  │
│                                                                               │
│  ┌────────────────────────────────────────────────────────────────────────┐  │
│  │  Option 2: Docker Containerization                                     │  │
│  │  ┌──────────────────────────────────────────────────────────────────┐  │  │
│  │  │  docker-compose.yml                                               │  │  │
│  │  │                                                                    │  │  │
│  │  │  services:                                                         │  │  │
│  │  │    frontend:                                                       │  │  │
│  │  │      build: ./frontend/react-frontend                             │  │  │
│  │  │      ports: ["3005:3005"]                                          │  │  │
│  │  │                                                                    │  │  │
│  │  │    backend:                                                        │  │  │
│  │  │      build: ./backend                                              │  │  │
│  │  │      ports: ["8005:8005"]                                          │  │  │
│  │  │      environment:                                                  │  │  │
│  │  │        - ANTHROPIC_API_KEY=${ANTHROPIC_API_KEY}                   │  │  │
│  │  │      volumes:                                                      │  │  │
│  │  │        - ./tests:/app/tests                                        │  │  │
│  │  │                                                                    │  │  │
│  │  │    selenium:                                                       │  │  │
│  │  │      image: selenium/standalone-chrome                            │  │  │
│  │  │      ports: ["4444:4444"]                                          │  │  │
│  │  │                                                                    │  │  │
│  │  │  Pros:                                                             │  │  │
│  │  │  ✅ Consistent environment                                         │  │  │
│  │  │  ✅ Easy deployment                                                │  │  │
│  │  │  ✅ Scalable                                                       │  │  │
│  │  │  ✅ Isolated dependencies                                          │  │  │
│  │  └──────────────────────────────────────────────────────────────────┘  │  │
│  └────────────────────────────────────────────────────────────────────────┘  │
│                                                                               │
│  ┌────────────────────────────────────────────────────────────────────────┐  │
│  │  Option 3: Cloud Deployment (AWS/Azure/GCP)                            │  │
│  │  ┌──────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Frontend: AWS S3 + CloudFront (Static Hosting)                   │  │  │
│  │  │  Backend: AWS ECS/Fargate (Containerized API)                     │  │  │
│  │  │  Database: AWS RDS (PostgreSQL for test history)                  │  │  │
│  │  │  File Storage: AWS S3 (Screenshots, reports)                      │  │  │
│  │  │  Secrets: AWS Secrets Manager (API keys)                          │  │  │
│  │  │  CI/CD: GitHub Actions → AWS CodeDeploy                           │  │  │
│  │  │                                                                    │  │  │
│  │  │  Architecture:                                                     │  │  │
│  │  │  User → CloudFront → S3 (Frontend)                                │  │  │
│  │  │  User → API Gateway → ECS (Backend) → RDS                         │  │  │
│  │  │                                                                    │  │  │
│  │  │  Pros:                                                             │  │  │
│  │  │  ✅ Global availability                                            │  │  │
│  │  │  ✅ Auto-scaling                                                   │  │  │
│  │  │  ✅ Managed services                                               │  │  │
│  │  │  ✅ High availability                                              │  │  │
│  │  └──────────────────────────────────────────────────────────────────┘  │  │
│  └────────────────────────────────────────────────────────────────────────┘  │
└──────────────────────────────────────────────────────────────────────────────┘
```

---

## Monitoring & Logging

```
┌──────────────────────────────────────────────────────────────────────────────┐
│                        OBSERVABILITY STACK                                    │
│                                                                               │
│  ┌────────────────────────────────────────────────────────────────────────┐  │
│  │  1. Application Logging                                                │  │
│  │  ┌──────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Backend Logs (Python)                                            │  │  │
│  │  │  File: backend_8005.log                                           │  │  │
│  │  │                                                                    │  │  │
│  │  │  Format:                                                           │  │  │
│  │  │  [2026-01-19 15:49:36] INFO: Received request for test: Login    │  │  │
│  │  │  [2026-01-19 15:49:36] DEBUG: AI Provider: claude                │  │  │
│  │  │  [2026-01-19 15:49:53] INFO: ⏱️ Claude API call took 17.80s      │  │  │
│  │  │  [2026-01-19 15:49:53] INFO: ✅ Claude response received         │  │  │
│  │  │                                                                    │  │  │
│  │  │  Levels:                                                           │  │  │
│  │  │  - DEBUG: Detailed debugging info                                 │  │  │
│  │  │  - INFO: General informational messages                           │  │  │
│  │  │  - WARNING: Warning messages                                      │  │  │
│  │  │  - ERROR: Error messages with stack traces                        │  │  │
│  │  └──────────────────────────────────────────────────────────────────┘  │  │
│  │  ┌──────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Test Execution Logs (.NET)                                       │  │  │
│  │  │  File: tests/{type}_tests/results/{test}/test_output.log         │  │  │
│  │  │                                                                    │  │  │
│  │  │  Content:                                                          │  │  │
│  │  │  - Build output (dotnet build)                                     │  │  │
│  │  │  - Test execution output (dotnet test)                             │  │  │
│  │  │  - Console.WriteLine from tests                                    │  │  │
│  │  │  - Exception stack traces                                          │  │  │
│  │  │  - NUnit test results                                              │  │  │
│  │  └──────────────────────────────────────────────────────────────────┘  │  │
│  └────────────────────────────────────────────────────────────────────────┘  │
│                                                                               │
│  ┌────────────────────────────────────────────────────────────────────────┐  │
│  │  2. Performance Monitoring                                             │  │
│  │  ┌──────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Execution Time Tracking                                          │  │  │
│  │  │  File: tests/.../results/{test}/execution_time/{test}_Execution_*│  │  │
│  │  │                                                                    │  │  │
│  │  │  Metrics:                                                          │  │  │
│  │  │  {                                                                 │  │  │
│  │  │      "test_name": "Login_test",                                   │  │  │
│  │  │      "build_time_seconds": 1.01,                                  │  │  │
│  │  │      "test_execution_seconds": 18.44,                             │  │  │
│  │  │      "total_time_seconds": 19.45,                                 │  │  │
│  │  │      "timestamp": "2026-01-19T15:49:40"                           │  │  │
│  │  │  }                                                                 │  │  │
│  │  │                                                                    │  │  │
│  │  │  API Response Times:                                               │  │  │
│  │  │  - Screenshot analysis: 30-60s                                     │  │  │
│  │  │  - Text generation: 10-20s                                         │  │  │
│  │  │  - Test execution: Varies                                          │  │  │
│  │  └──────────────────────────────────────────────────────────────────┘  │  │
│  └────────────────────────────────────────────────────────────────────────┘  │
│                                                                               │
│  ┌────────────────────────────────────────────────────────────────────────┐  │
│  │  3. Screenshot Capture                                                 │  │
│  │  ┌──────────────────────────────────────────────────────────────────┐  │  │
│  │  │  Automated Screenshots                                            │  │  │
│  │  │  Location: tests/.../results/{test}/screenshots/                  │  │  │
│  │  │                                                                    │  │  │
│  │  │  Naming: YYYYMMDD_HHMMSS_StepName.png                             │  │  │
│  │  │                                                                    │  │  │
│  │  │  Captured at:                                                      │  │  │
│  │  │  - Each test step                                                  │  │  │
│  │  │  - On errors/failures                                              │  │  │
│  │  │  - Before/after actions                                            │  │  │
│  │  │                                                                    │  │  │
│  │  │  Benefits:                                                         │  │  │
│  │  │  ✅ Visual debugging                                               │  │  │
│  │  │  ✅ Failure investigation                                          │  │  │
│  │  │  ✅ Test evidence/audit trail                                      │  │  │
│  │  └──────────────────────────────────────────────────────────────────┘  │  │
│  └────────────────────────────────────────────────────────────────────────┘  │
│                                                                               │
│  ┌────────────────────────────────────────────────────────────────────────┐  │
│  │  4. Health Checks                                                      │  │
│  │  ┌──────────────────────────────────────────────────────────────────┐  │  │
│  │  │  GET /api/health                                                   │  │  │
│  │  │                                                                    │  │  │
│  │  │  Response:                                                         │  │  │
│  │  │  {                                                                 │  │  │
│  │  │      "status": "healthy",                                         │  │  │
│  │  │      "timestamp": "2026-01-19T15:49:40",                          │  │  │
│  │  │      "services": {                                                │  │  │
│  │  │          "generator": "available",                                │  │  │
│  │  │          "executor": "available",                                 │  │  │
│  │  │          "ollama": "unavailable",                                 │  │  │
│  │  │          "pii_detector": "unavailable"                            │  │  │
│  │  │      }                                                             │  │  │
│  │  │  }                                                                 │  │  │
│  │  │                                                                    │  │  │
│  │  │  Monitored:                                                        │  │  │
│  │  │  - API server status                                               │  │  │
│  │  │  - Service availability                                            │  │  │
│  │  │  - File system access                                              │  │  │
│  │  │  - AI service connectivity                                         │  │  │
│  │  └──────────────────────────────────────────────────────────────────┘  │  │
│  └────────────────────────────────────────────────────────────────────────┘  │
└──────────────────────────────────────────────────────────────────────────────┘
```

---

## Technology Stack Summary

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                           COMPLETE TECH STACK                                │
│                                                                              │
│  ┌───────────────────────────────────────────────────────────────────────┐  │
│  │  Frontend                                                              │  │
│  │  ├── React 18.2.0               (UI Framework)                         │  │
│  │  ├── Vite 6.0.7                 (Build Tool)                           │  │
│  │  ├── axios 1.7.9                (HTTP Client)                          │  │
│  │  ├── react-dropzone 14.3.5      (File Upload)                          │  │
│  │  ├── react-toastify 11.0.3      (Notifications)                        │  │
│  │  ├── framer-motion 11.18.0      (Animations)                           │  │
│  │  └── react-icons 5.4.0          (Icons)                                │  │
│  └───────────────────────────────────────────────────────────────────────┘  │
│                                                                              │
│  ┌───────────────────────────────────────────────────────────────────────┐  │
│  │  Backend                                                               │  │
│  │  ├── Python 3.10+               (Language)                             │  │
│  │  ├── FastAPI 0.104+             (Web Framework)                        │  │
│  │  ├── uvicorn 0.24+              (ASGI Server)                          │  │
│  │  ├── pydantic 2.5+              (Data Validation)                      │  │
│  │  ├── anthropic 0.50+            (Claude SDK)                           │  │
│  │  ├── google-generativeai        (Gemini SDK)                           │  │
│  │  ├── python-dotenv              (Environment Variables)                │  │
│  │  └── pathlib                    (File System)                          │  │
│  └───────────────────────────────────────────────────────────────────────┘  │
│                                                                              │
│  ┌───────────────────────────────────────────────────────────────────────┐  │
│  │  Test Execution                                                        │  │
│  │  ├── .NET 8.0                   (Runtime)                              │  │
│  │  ├── NUnit 3.x                  (Test Framework)                       │  │
│  │  ├── Selenium WebDriver 4.x     (Browser Automation)                   │  │
│  │  ├── ChromeDriver               (Browser Driver)                       │  │
│  │  └── C# 12                      (Language)                             │  │
│  └───────────────────────────────────────────────────────────────────────┘  │
│                                                                              │
│  ┌───────────────────────────────────────────────────────────────────────┐  │
│  │  External AI Services                                                  │  │
│  │  ├── Claude Sonnet 4.5          (Primary AI)                           │  │
│  │  ├── Gemini 1.5 Pro/2.0 Flash   (Alternative AI)                       │  │
│  │  └── Ollama                     (Local LLM - Optional)                 │  │
│  └───────────────────────────────────────────────────────────────────────┘  │
│                                                                              │
│  ┌───────────────────────────────────────────────────────────────────────┐  │
│  │  Development Tools                                                     │  │
│  │  ├── Git                        (Version Control)                      │  │
│  │  ├── VS Code                    (IDE)                                  │  │
│  │  ├── Chrome DevTools            (Debugging)                            │  │
│  │  ├── Postman                    (API Testing)                          │  │
│  │  └── Docker (Optional)          (Containerization)                     │  │
│  └───────────────────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────────────────┘
```

---

## Summary

This is a **7-layer architecture** with:

1. **User Interface Layer** - Browser
2. **Presentation Layer** - React Frontend
3. **API Gateway Layer** - CORS & Routing
4. **Application Layer** - FastAPI Backend
5. **Business Logic Layer** - Python Services
6. **External AI Layer** - Claude/Gemini APIs
7. **Test Execution Layer** - .NET + Selenium

**Security** is handled at multiple levels (environment variables, CORS, validation, sanitization, PII detection).

**Resilience** is achieved through retry logic, self-healing locators, template fallbacks, and comprehensive error handling.

**Observability** is ensured via logging, performance tracking, screenshots, and health checks.

**Your internal APIs** orchestrate everything - they are the brain of the system!
