# Architecture & API Flow - AI Test Automation Suite

## Executive Summary

**Yes, you have developed internal Python APIs** that act as orchestration and transformation layers between the frontend and external AI services (Claude/Gemini). These internal APIs handle:
- Request processing and validation
- Code generation orchestration
- File management
- Test execution
- Result organization

**You are NOT using external APIs directly from the frontend** - all AI calls go through your internal Python backend APIs.

---

## Architecture Overview

```
┌─────────────────────────────────────────────────────────────────┐
│                        FRONTEND LAYER                            │
│  React 18.2 + Vite (Port 3005)                                  │
│  - InputTab.jsx: User interface for test input                  │
│  - GeneratedTestsTab.jsx: View and run tests                    │
│  - ExecutionResultsTab.jsx: View test results                   │
└──────────────────────┬──────────────────────────────────────────┘
                       │
                       │ HTTP REST API
                       │ (axios)
                       ▼
┌─────────────────────────────────────────────────────────────────┐
│              INTERNAL PYTHON API LAYER (Backend)                 │
│  FastAPI Server (Port 8005)                                     │
│  File: backend/api_server.py                                    │
│                                                                  │
│  ┌─────────────────────────────────────────────────────┐       │
│  │         API ENDPOINTS (Your Internal APIs)          │       │
│  ├─────────────────────────────────────────────────────┤       │
│  │ POST /api/generate/text                             │       │
│  │ POST /api/generate/screenshot                       │       │
│  │ POST /api/generate/csv                              │       │
│  │ POST /api/generate/json                             │       │
│  │ POST /api/generate/ai-powered                       │       │
│  │ POST /api/build-and-run/{test_name}                 │       │
│  │ POST /api/chat/send                                 │       │
│  │ POST /api/chat/fix-code                             │       │
│  │ GET  /api/health                                    │       │
│  │ GET  /api/files/generated                           │       │
│  │ GET  /api/test-cases/organized                      │       │
│  └─────────────────────────────────────────────────────┘       │
│                                                                  │
│  ┌─────────────────────────────────────────────────────┐       │
│  │      INTERNAL SERVICE LAYER (Python Modules)        │       │
│  ├─────────────────────────────────────────────────────┤       │
│  │ • ClaudeChatService (claude_chat_service.py)        │       │
│  │ • AIElementDetector (ai_element_detector.py)        │       │
│  │ • TextToCodeGenerator (text_to_code_generator.py)   │       │
│  │ • TestResultOrganizer (test_result_organizer.py)    │       │
│  │ • OllamaProvider (ai_providers/ollama_provider.py)  │       │
│  └─────────────────────────────────────────────────────┘       │
└──────────────────────┬──────────────────────────────────────────┘
                       │
                       │ API Calls
                       │
┌──────────────────────┴──────────────────────────────────────────┐
│                   EXTERNAL AI SERVICES                           │
│                                                                  │
│  ┌────────────────┐  ┌────────────────┐  ┌───────────────┐    │
│  │   Claude API   │  │   Gemini API   │  │ Ollama (Local)│    │
│  │ (Anthropic)    │  │   (Google)     │  │   Optional    │    │
│  │ Sonnet 4.5     │  │                │  │               │    │
│  └────────────────┘  └────────────────┘  └───────────────┘    │
└─────────────────────────────────────────────────────────────────┘
                       │
                       │ Generated C# Code
                       ▼
┌─────────────────────────────────────────────────────────────────┐
│                    TEST EXECUTION LAYER                          │
│  .NET 8.0 + NUnit + Selenium WebDriver                          │
│  - Generated C# test files (.cs)                                │
│  - EnhancedTestBase.cs (base class)                             │
│  - dotnet test execution                                        │
└─────────────────────────────────────────────────────────────────┘
```

---

## Internal APIs (Your Python Backend)

### 1. **API Server** (`backend/api_server.py`)

**Purpose:** Main orchestration layer that exposes REST endpoints to the frontend

**Key Responsibilities:**
- Request validation and processing
- Route requests to appropriate services
- Handle authentication/API keys
- Coordinate between multiple services
- Return standardized responses

**Technology:** FastAPI (Python)

---

## Internal Services (Python Modules)

### 2. **ClaudeChatService** (`backend/claude_chat_service.py`)

**Purpose:** Wrapper service for Claude API interactions

**Responsibilities:**
- Initialize Anthropic client
- Send prompts to Claude API
- Handle conversation history
- Manage tool use (read_file, write_file, run_command)
- Error handling and retries
- Parse Claude responses

**Key Methods:**
```python
class ClaudeChatService:
    def __init__(self, api_key: str)
    def send_message(message: str, context: Dict) -> Dict
    def _build_system_prompt(context: Dict) -> str
    def _execute_tool(tool_name: str, tool_input: Dict) -> Any
```

**Example Usage:**
```python
claude_service = ClaudeChatService(api_key=os.getenv("ANTHROPIC_API_KEY"))
response = claude_service.send_message(prompt)
generated_code = response.get("message")
```

---

### 3. **AIElementDetector** (`backend/ai_element_detector.py`)

**Purpose:** Screenshot analysis and UI element detection using Claude Vision

**Responsibilities:**
- Encode screenshots to base64
- Send images to Claude Vision API
- Parse AI responses for UI elements
- Generate locator strategies (XPath, CSS, ID, etc.)
- Create self-healing locator arrays
- Generate test code from detected elements
- Generate input steps documentation

**Key Methods:**
```python
class AIElementDetector:
    def __init__(self, api_key: str)
    def encode_image(image_path: str) -> str
    def analyze_screenshot_comprehensive(screenshot_path: str) -> Dict
    def analyze_screenshot(screenshot_path: str, steps: List[str]) -> Dict
    def generate_test_code_from_screenshots(
        test_name: str,
        url: str,
        screenshots_analysis: List[Dict]
    ) -> str
    def generate_input_steps_from_screenshots(
        test_name: str,
        url: str,
        screenshots_analysis: List[Dict]
    ) -> str
```

**AI Interaction Flow:**
```python
# 1. Encode screenshot
image_data = self.encode_image(screenshot_path)

# 2. Send to Claude Vision API
message = self.client.messages.create(
    model="claude-sonnet-4-5-20250929",
    max_tokens=8192,
    messages=[{
        "role": "user",
        "content": [
            {
                "type": "image",
                "source": {
                    "type": "base64",
                    "media_type": "image/png",
                    "data": image_data
                }
            },
            {
                "type": "text",
                "text": "Analyze this screenshot and identify ALL UI elements..."
            }
        ]
    }]
)

# 3. Parse response
response_text = message.content[0].text
elements = json.loads(response_text)
```

---

### 4. **TextToCodeGenerator** (`backend/src/generators/text_to_code_generator.py`)

**Purpose:** Template-based C# test code generation (fallback when AI unavailable)

**Responsibilities:**
- Generate C# NUnit test code from structured input
- Create tests inheriting from EnhancedTestBase
- Handle namespacing (smoke vs regression)
- Generate login flows
- Create test step implementations
- Save test files with proper organization

**Key Methods:**
```python
class TextToCodeGenerator:
    def __init__(self)
    def generate_from_text(
        test_name: str,
        description: str,
        url: str,
        username: str,
        password: str,
        steps: List[str],
        expected_result: str,
        test_type: str = "smoke"
    ) -> Path
    def _generate_test_code(...) -> str
    def _generate_instructions_text(...) -> str
```

---

### 5. **TestResultOrganizer** (`backend/test_result_organizer.py`)

**Purpose:** File system organization and management

**Responsibilities:**
- Organize test files by type (smoke/regression)
- Create directory structures
- Save generated test files
- Manage artifacts (screenshots, logs, reports)
- Handle test result storage

**Directory Structure:**
```
tests/
├── smoke_tests/
│   ├── generated/
│   │   ├── Login_test.cs
│   │   ├── Login_test_Instructions.txt
│   │   └── Login_test_analysis.json
│   ├── results/
│   │   └── Login_test/
│   │       ├── build.log
│   │       ├── test_output.log
│   │       └── screenshots/
│   └── GeneratedTests.csproj
└── regression_tests/
    └── (same structure)
```

---

## API Request Flow Examples

### Flow 1: Text Input → Claude → C# Test Case

```
┌─────────┐   POST /api/generate/text      ┌──────────────┐
│ Frontend│─────────────────────────────────▶│  API Server  │
│ React   │   {testName, instructions,      │  api_server  │
└─────────┘    aiProvider: "claude"}        └──────┬───────┘
                                                    │
                                                    │ 1. Validate request
                                                    │ 2. Check AI provider
                                                    │
                                                    ▼
                                            ┌──────────────────┐
                                            │ ClaudeChatService│
                                            │ (Internal Module)│
                                            └────────┬─────────┘
                                                     │
                                                     │ Build prompt with:
                                                     │ - Test requirements
                                                     │ - Steps
                                                     │ - C# code template
                                                     │
                                                     ▼
                                            ┌──────────────────┐
                                            │   Claude API     │
                                            │   (External)     │
                                            │ anthropic.client │
                                            │ .messages.create │
                                            └────────┬─────────┘
                                                     │
                                                     │ Returns:
                                                     │ Complete C# code
                                                     │
                                                     ▼
                                            ┌──────────────────┐
                                            │ ClaudeChatService│
                                            │ Parse & Clean    │
                                            └────────┬─────────┘
                                                     │
                                                     │ Remove ```csharp
                                                     │ Extract code
                                                     │
                                                     ▼
                                            ┌──────────────────────┐
                                            │ TestResultOrganizer  │
                                            │ Save test file       │
                                            └────────┬─────────────┘
                                                     │
                                                     │ Save to:
                                                     │ tests/smoke_tests/
                                                     │ generated/Test.cs
                                                     │
                                                     ▼
┌─────────┐   Response {success, file_info} ┌──────────────┐
│ Frontend│◀─────────────────────────────────│  API Server  │
│ React   │                                  └──────────────┘
└─────────┘
```

**Code Snippet:**
```python
# In api_server.py - POST /api/generate/text
@app.post("/api/generate/text")
async def generate_from_text(request: TextGenerateRequest):
    if request.config.aiProvider == 'claude':
        # Use internal service
        claude_service = ClaudeChatService(api_key=os.getenv("ANTHROPIC_API_KEY"))

        # Build prompt
        prompt = f"""Generate C# test for:
        Test Name: {request.testName}
        URL: {request.url}
        Steps: {request.instructions}
        """

        # Call external Claude API via internal service
        response = claude_service.send_message(prompt)
        generated_code = response.get("message")

        # Save using internal organizer
        output_path = test_organizer.save_test_file(
            test_name=sanitized_name,
            test_type=request.testType,
            content=generated_code
        )

        return {"success": True, "file_info": {...}}
```

---

### Flow 2: Screenshot Upload → Vision Analysis → Test Case

```
┌─────────┐   POST /api/generate/screenshot  ┌──────────────┐
│ Frontend│──────────────────────────────────▶│  API Server  │
│ React   │   {screenshots: [base64...],     │  api_server  │
└─────────┘    generationMode: "test_case"}  └──────┬───────┘
                                                     │
                                                     │ 1. Decode base64
                                                     │ 2. Save temp files
                                                     │
                                                     ▼
                                            ┌──────────────────┐
                                            │ AIElementDetector│
                                            │ (Internal Module)│
                                            └────────┬─────────┘
                                                     │
                                                     │ For each screenshot:
                                                     │
                                                     ▼
                                            ┌──────────────────────┐
                                            │ encode_image()       │
                                            │ Read file → base64   │
                                            └────────┬─────────────┘
                                                     │
                                                     ▼
                                            ┌──────────────────────┐
                                            │ Claude Vision API    │
                                            │ (External)           │
                                            │ anthropic.client     │
                                            │ .messages.create     │
                                            │   + image content    │
                                            └────────┬─────────────┘
                                                     │
                                                     │ Returns:
                                                     │ {elements: [
                                                     │   {type: "input",
                                                     │    label: "Username",
                                                     │    locators: [...]
                                                     │   }
                                                     │ ]}
                                                     │
                                                     ▼
                                            ┌──────────────────────────┐
                                            │ AIElementDetector        │
                                            │ generate_test_code_from_ │
                                            │ screenshots()            │
                                            └────────┬─────────────────┘
                                                     │
                                                     │ Transform elements
                                                     │ into C# code:
                                                     │ - FillField()
                                                     │ - ClickElement()
                                                     │ - Self-healing By[]
                                                     │
                                                     ▼
                                            ┌──────────────────────┐
                                            │ TestResultOrganizer  │
                                            │ Save test file       │
                                            └────────┬─────────────┘
                                                     │
                                                     ▼
┌─────────┐   Response {success, test_code}  ┌──────────────┐
│ Frontend│◀──────────────────────────────────│  API Server  │
└─────────┘                                   └──────────────┘
```

**Code Snippet:**
```python
# In api_server.py - POST /api/generate/screenshot
@app.post("/api/generate/screenshot")
async def generate_from_screenshot(request: dict):
    screenshots = request.get('screenshots', [])

    # Decode and save temp files
    screenshot_paths = []
    for idx, screenshot_data in enumerate(screenshots):
        data = base64.b64decode(encoded)
        with tempfile.NamedTemporaryFile(delete=False) as f:
            f.write(data)
            screenshot_paths.append(f.name)

    # Use internal AI service
    all_analysis = []
    for screenshot_path in screenshot_paths:
        # This calls Claude Vision API internally
        elements_analysis = ai_element_detector.analyze_screenshot_comprehensive(
            screenshot_path
        )
        all_analysis.append(elements_analysis)

    # Generate C# code from analysis
    if generation_mode == 'test_case':
        test_code = ai_element_detector.generate_test_code_from_screenshots(
            test_name=test_name,
            url=url,
            screenshots_analysis=all_analysis
        )

        # Save using organizer
        output_path = test_organizer.save_test_file(
            test_name=sanitized_name,
            test_type=test_type,
            content=test_code
        )
```

---

### Flow 3: Build and Run Test

```
┌─────────┐   POST /api/build-and-run/{test} ┌──────────────┐
│ Frontend│───────────────────────────────────▶│  API Server  │
└─────────┘                                    │  api_server  │
                                               └──────┬───────┘
                                                      │
                                                      │ 1. Find test file
                                                      │ 2. Determine test type
                                                      │
                                                      ▼
                                               ┌─────────────────┐
                                               │ subprocess.run  │
                                               │ dotnet build    │
                                               └────────┬────────┘
                                                        │
                                                        │ Build output
                                                        │
                                                        ▼
                                               ┌─────────────────┐
                                               │ subprocess.run  │
                                               │ dotnet test     │
                                               │ --filter Test   │
                                               └────────┬────────┘
                                                        │
                                                        │ Test results
                                                        │
                                                        ▼
                                               ┌──────────────────────┐
                                               │ TestResultOrganizer  │
                                               │ Save logs/results    │
                                               └────────┬─────────────┘
                                                        │
                                                        ▼
┌─────────┐   Response {success, results}     ┌──────────────┐
│ Frontend│◀───────────────────────────────────│  API Server  │
└─────────┘                                    └──────────────┘
```

---

## Key Points

### ✅ You HAVE Internal APIs

1. **FastAPI Server** (`api_server.py`) - Main orchestration API
2. **ClaudeChatService** - Claude API wrapper
3. **AIElementDetector** - Screenshot analysis service
4. **TextToCodeGenerator** - Template-based code generator
5. **TestResultOrganizer** - File management service

### ✅ External AI Services Used

1. **Claude API (Anthropic)** - Primary AI provider
   - Model: `claude-sonnet-4-5-20250929`
   - Used for: Text → Code, Screenshot → Elements, Code fixes
   - Accessed via: `anthropic.Anthropic` client

2. **Gemini API (Google)** - Alternative provider (optional)
   - Used for: Text → Code generation
   - Accessed via: Google AI SDK

3. **Ollama (Local)** - Optional local LLM
   - Used for: Offline testing
   - No API key required

### ✅ Why Internal APIs are Important

1. **Abstraction** - Frontend doesn't know about AI providers
2. **Security** - API keys never exposed to frontend
3. **Orchestration** - Coordinate multiple services
4. **Fallback** - Template generation when AI unavailable
5. **Transformation** - Convert AI output to C# code
6. **File Management** - Organize generated tests
7. **Validation** - Ensure code correctness
8. **Retry Logic** - Handle AI failures gracefully

---

## API Endpoint Summary

| Endpoint | Purpose | Internal Services Used | External API |
|----------|---------|------------------------|--------------|
| `POST /api/generate/text` | Text → Test | ClaudeChatService → TestResultOrganizer | Claude API |
| `POST /api/generate/screenshot` | Screenshots → Test | AIElementDetector → TestResultOrganizer | Claude Vision |
| `POST /api/generate/csv` | CSV → Test | ClaudeChatService → TestResultOrganizer | Claude API |
| `POST /api/generate/json` | JSON → Test | ClaudeChatService → TestResultOrganizer | Claude API |
| `POST /api/build-and-run/{test}` | Execute Test | subprocess (dotnet) → TestResultOrganizer | None |
| `POST /api/chat/send` | Chat with AI | ClaudeChatService | Claude API |
| `POST /api/chat/fix-code` | Fix failing test | ClaudeChatService | Claude API |
| `GET /api/health` | System health | All services check | None |
| `GET /api/files/generated` | List tests | TestResultOrganizer | None |

---

## Authentication & Configuration

### API Keys (Environment Variables)

```bash
# Required for Claude
ANTHROPIC_API_KEY=sk-ant-api03-...

# Optional for Gemini
GOOGLE_API_KEY=AIza...

# Optional for OpenAI
OPENAI_API_KEY=sk-...
```

### Frontend Configuration (Selected in UI)

```javascript
const config = {
    aiProvider: 'claude',  // or 'gemini', 'ollama'
    testType: 'smoke',     // or 'regression'
    browser: 'chrome'
}
```

---

## Technology Stack

### Frontend
- **Framework:** React 18.2
- **Build:** Vite
- **HTTP Client:** axios
- **Port:** 3005

### Backend
- **Framework:** FastAPI (Python)
- **AI Client:** anthropic-sdk, google-generativeai
- **Port:** 8005

### External AI
- **Claude:** Anthropic API
- **Gemini:** Google Generative AI
- **Ollama:** Local (optional)

### Test Execution
- **Language:** C# (.NET 8.0)
- **Framework:** NUnit 3
- **Browser:** Selenium WebDriver

---

## Summary

**You have a 3-layer architecture:**

1. **Frontend Layer** (React) - User interface
2. **Internal API Layer** (Python FastAPI) - Your custom APIs
3. **External AI Layer** (Claude/Gemini) - AI providers

**The flow is always:**
```
Frontend → Your Internal API → Your Services → External AI → Back through your API → Frontend
```

**Your internal APIs handle:**
- Request routing
- AI provider abstraction
- Code transformation
- File management
- Test execution
- Result organization

This gives you **full control** over the AI integration while keeping your frontend clean and provider-agnostic!
