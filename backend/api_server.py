"""
FastAPI Backend Server for React Frontend - Simplified Version
Communicates with existing Python test generation services
"""

from fastapi import FastAPI, HTTPException
from fastapi.middleware.cors import CORSMiddleware
from fastapi.responses import FileResponse
from pydantic import BaseModel
from typing import List, Optional, Dict, Any
import sys
import os
import json
import base64
from pathlib import Path
from datetime import datetime
import traceback
from dotenv import load_dotenv

# Load environment variables from .env file
load_dotenv()

# Add src to path to import existing services (if available)
sys.path.insert(0, str(Path(__file__).parent / "src"))

# Import test result organizer
from test_result_organizer import TestResultOrganizer

# Import AI element detector
try:
    from ai_element_detector import AIElementDetector
    ai_element_detector = AIElementDetector()
    print("✅ AI Element Detector loaded")
except Exception as e:
    print(f"⚠️  AI Element Detector not available: {e}")
    ai_element_detector = None

# Try to import test generation modules (optional, individually)
TextToCodeGenerator = None
TestCaseGenerator = None
TestCase = None
TestExecutor = None
Logger = None

try:
    from generators.text_to_code_generator import TextToCodeGenerator
    print("✅ TextToCodeGenerator loaded")
except ImportError as e:
    print(f"⚠️  TextToCodeGenerator not available: {e}")

try:
    from generators.test_case_generator import TestCaseGenerator
    print("✅ TestCaseGenerator loaded")
except ImportError:
    pass  # Optional, not critical

try:
    from models.test_case import TestCase
    from services.test_executor import TestExecutor
    from utils.logger import Logger
    print("✅ Additional modules loaded")
except ImportError:
    pass  # Optional, not critical

# NEW: Import Ollama provider and PII detector (optional)
try:
    from ai_providers.ollama_provider import ollama_provider
    from utils.pii_detector import pii_detector
    print("✅ PII detector and Ollama provider loaded")
except ImportError as e:
    print(f"⚠️  PII detector and Ollama not available: {e}")
    ollama_provider = None
    pii_detector = None

app = FastAPI(title="AI Testing Suite API", version="1.0.0")

# Initialize test result organizer
test_organizer = TestResultOrganizer()

# Initialize test executor (if available)
test_executor = TestExecutor() if TestExecutor else None

# Test case history storage
test_case_history = []

# CORS middleware
app.add_middleware(
    CORSMiddleware,
    allow_origins=["http://localhost:3000", "http://localhost:3001", "http://localhost:3002", "http://localhost:3005", "http://localhost:5173"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

# Request/Response Models
class ConfigModel(BaseModel):
    aiProvider: str
    apiKey: Optional[str] = ""  # Not needed for Ollama
    ollamaModel: Optional[str] = "qwen2.5-coder:7b"  # NEW: Ollama model selection
    testType: Optional[str] = "smoke"  # NEW: "smoke" or "regression"
    browser: str
    headless: bool
    implicitWait: int
    captureScreenshots: bool
    highlightElements: bool
    autoExecute: bool

class TextGenerateRequest(BaseModel):
    url: str
    username: Optional[str] = ""
    password: Optional[str] = ""
    testName: str
    description: str
    instructions: str
    expectedResult: str
    testType: Optional[str] = "smoke"  # NEW: "smoke" or "regression"
    config: ConfigModel

class CSVGenerateRequest(BaseModel):
    csvData: List[Dict[str, Any]]
    baseUrl: str
    namespace: str = "AutomatedTests"
    config: Optional[ConfigModel] = None

class JSONGenerateRequest(BaseModel):
    jsonData: Dict[str, Any]
    config: ConfigModel

class ExecuteRequest(BaseModel):
    testNames: List[str]

class AITestGenerateRequest(BaseModel):
    url: str
    testName: str
    description: str
    testSteps: str
    screenshot: Optional[str] = None  # Base64 encoded screenshot or path
    testType: str = "smoke"  # "smoke" or "regression"
    username: Optional[str] = ""
    password: Optional[str] = ""

output_dir = Path(__file__).parent / "output"

@app.get("/")
async def root():
    return {
        "message": "AI Testing Suite API - Simplified",
        "version": "1.0.0",
        "status": "running"
    }

@app.post("/api/generate/text")
async def generate_from_text(request: TextGenerateRequest):
    """Generate test case from plain text input using AI or Template"""
    try:
        print(f"Received request for test: {request.testName}")
        print(f"AI Provider: {request.config.aiProvider}, Test Type: {request.testType}")

        # If using Claude AI, generate with Claude
        if request.config.aiProvider == 'claude':
            from claude_chat_service import ClaudeChatService

            api_key = os.getenv("ANTHROPIC_API_KEY")
            if not api_key:
                raise HTTPException(
                    status_code=503,
                    detail="Claude API key not configured. Set ANTHROPIC_API_KEY environment variable."
                )

            print("Using Claude AI for test generation...")
            claude_service = ClaudeChatService(api_key=api_key)

            prompt = f"""Generate a complete C# NUnit test using Selenium WebDriver for the following requirements:

Test Name: {request.testName}
Website URL: {request.url}
Description: {request.description or 'Automated test'}
Test Type: {request.testType or 'smoke'}

Test Steps:
{request.instructions}

Expected Result: {request.expectedResult or 'Test completes successfully'}

Requirements:
1. Use NUnit.Framework and OpenQA.Selenium
2. Include [TestFixture] class attribute
3. Include [SetUp] method to initialize ChromeDriver
4. Include [TearDown] method to quit driver
5. Include [Test] method with the test logic
6. Use proper element locators (By.Id, By.Name, By.XPath, etc.)
7. Add proper waits and error handling
8. Make the code production-ready and complete
9. Username: {request.username or 'automationhub05@yopmail.com'}
10. Password: {request.password or 'Healthstream@04'}
11. IMPORTANT: For screenshots use ONLY: screenshot.SaveAsFile(path);
    DO NOT use ScreenshotImageFormat parameter (it's deprecated)
12. RECOMMENDED: Inherit from EnhancedTestBase for automatic features like element highlighting, self-healing locators, and organized screenshots

Return ONLY the complete C# code, no explanations."""

            import time

            # Retry logic with exponential backoff
            max_retries = 3
            retry_delay = 2  # seconds
            response = None

            for attempt in range(max_retries):
                try:
                    start_time = time.time()
                    response = claude_service.send_message(prompt)
                    elapsed_time = time.time() - start_time
                    print(f"⏱️  Claude API call took {elapsed_time:.2f} seconds")

                    if response.get("success"):
                        print(f"✅ Claude response received successfully")
                        break
                    else:
                        error_msg = response.get('error', 'Unknown error')
                        print(f"⚠️  Attempt {attempt + 1}/{max_retries} failed: {error_msg}")

                        # Check if error is retryable (overloaded, rate limit, etc.)
                        if "overloaded" in error_msg.lower() or "529" in error_msg:
                            if attempt < max_retries - 1:
                                wait_time = retry_delay * (2 ** attempt)  # Exponential backoff
                                print(f"⏳ Waiting {wait_time}s before retry...")
                                time.sleep(wait_time)
                            else:
                                print(f"❌ All retries exhausted. Falling back to template generation.")
                        else:
                            # Non-retryable error, break immediately
                            print(f"❌ Non-retryable error, falling back to template generation.")
                            break
                except Exception as e:
                    print(f"⚠️  Exception on attempt {attempt + 1}/{max_retries}: {str(e)}")
                    if attempt < max_retries - 1:
                        wait_time = retry_delay * (2 ** attempt)
                        print(f"⏳ Waiting {wait_time}s before retry...")
                        time.sleep(wait_time)

            # If Claude failed after all retries, fall back to template generation
            if not response or not response.get("success"):
                error_msg = response.get('error', 'Claude API unavailable') if response else 'No response from Claude'
                print(f"⚠️  Claude AI unavailable: {error_msg}")
                print(f"🔄 Falling back to template-based generation...")

                if TextToCodeGenerator is None:
                    raise HTTPException(
                        status_code=503,
                        detail=f"Claude AI unavailable and template generator not found. Error: {error_msg}"
                    )

                # Use template fallback
                text_generator = TextToCodeGenerator()
                steps = [s.strip() for s in request.instructions.split('\n') if s.strip()]
                output_path = text_generator.generate_from_text(
                    test_name=request.testName,
                    description=request.description or "Generated test",
                    url=request.url,
                    username=request.username or "automationhub05@yopmail.com",
                    password=request.password or "Healthstream@04",
                    steps=steps,
                    expected_result=request.expectedResult or "Test completed",
                    test_type=request.testType or "smoke"
                )

                return {
                    "success": True,
                    "file_info": {
                        "name": output_path.name,
                        "path": str(output_path),
                        "testName": request.testName,
                        "testType": request.testType,
                        "timestamp": datetime.now().isoformat(),
                        "url": request.url,
                        "description": request.description,
                        "aiProvider": "template-fallback"
                    },
                    "message": f"Test case '{request.testName}' generated using template (Claude unavailable)",
                    "warning": f"Claude API was unavailable: {error_msg}"
                }

            generated_code = response.get("message", "")

            # Clean up code blocks
            generated_code = generated_code.replace('```csharp', '').replace('```c#', '').replace('```', '').strip()

            # Sanitize test name
            sanitized_name = ''.join(c if c.isalnum() else '_' for c in request.testName)
            if sanitized_name[0].isdigit():
                sanitized_name = 'Test_' + sanitized_name

            # Save the generated test using organizer
            output_path = test_organizer.save_test_file(
                test_name=sanitized_name,
                test_type=request.testType or "smoke",
                content=generated_code
            )

            # Save plain text instructions
            instructions_text = f"""Test Case: {request.testName}
Generated: {datetime.now().strftime('%Y-%m-%d %H:%M:%S')}
AI Provider: Claude (Anthropic)

Description:
{request.description or 'Generated from plain text'}

URL: {request.url}
Username: {request.username or 'Not specified'}

Instructions:
{request.instructions}

Expected Result:
{request.expectedResult or 'Test completed successfully'}

Features:
- Inherits from EnhancedTestBase
- Element highlighting (red border + yellow background)
- Self-healing locators (multiple fallback strategies)
- Automatic iframe detection
- Organized screenshots and logs
- Execution time tracking
"""
            instructions_path = output_path.parent / f"{sanitized_name}_Instructions.txt"
            instructions_path.write_text(instructions_text)
            print(f"✓ Instructions saved at: {instructions_path}")

            print(f"✓ Claude generated test at: {output_path}")

            return {
                "success": True,
                "file_info": {
                    "name": f"{sanitized_name}.cs",
                    "path": str(output_path),
                    "testName": request.testName,
                    "testType": request.testType,
                    "timestamp": datetime.now().isoformat(),
                    "url": request.url,
                    "description": request.description,
                    "aiProvider": "claude"
                },
                "message": f"Test case '{request.testName}' generated successfully using Claude AI"
            }

        # If using Gemini, generate with AI
        elif request.config.aiProvider == 'gemini':
            try:
                from ai_providers.gemini_provider import gemini_provider
            except ImportError:
                raise HTTPException(
                    status_code=503,
                    detail="Gemini provider not available. Please check installation."
                )

            if not gemini_provider.is_available():
                raise HTTPException(
                    status_code=503,
                    detail="Gemini API not configured. Set GOOGLE_API_KEY environment variable."
                )

            print(f"Using Gemini AI for test generation...")

            # Build prompt for Gemini
            prompt = f"""Generate a complete C# NUnit test using Selenium WebDriver for the following requirements:

Test Name: {request.testName}
Website URL: {request.url}
Description: {request.description or 'Automated test'}
Test Type: {request.testType or 'smoke'}

Test Steps:
{request.instructions}

Expected Result: {request.expectedResult or 'Test completes successfully'}

Requirements:
1. Use NUnit.Framework and OpenQA.Selenium
2. Include [TestFixture] class attribute
3. Include [SetUp] method to initialize ChromeDriver
4. Include [TearDown] method to quit driver
5. Include [Test] method with the test logic
6. Use proper element locators (By.Id, By.Name, By.XPath, etc.)
7. Add proper waits and error handling
8. Make the code production-ready and complete
9. Username: {request.username or 'automationhub05@yopmail.com'}
10. Password: {request.password or 'Healthstream@04'}
11. IMPORTANT: For screenshots use ONLY: screenshot.SaveAsFile(path);
    DO NOT use ScreenshotImageFormat parameter (it's deprecated)
12. RECOMMENDED: Inherit from EnhancedTestBase for automatic features like element highlighting, self-healing locators, and organized screenshots

Return ONLY the complete C# code, no explanations or markdown."""

            try:
                generated_code = gemini_provider.generate_test_code(
                    model=gemini_provider.model,
                    prompt=prompt,
                    test_type=request.testType or "smoke"
                )

                # Clean up generated code (remove markdown if present)
                generated_code = generated_code.replace('```csharp', '').replace('```c#', '').replace('```', '').strip()

                # Validate generated code
                is_valid = (
                    'using NUnit.Framework' in generated_code and
                    'using OpenQA.Selenium' in generated_code and
                    '[TestFixture]' in generated_code and
                    '[Test]' in generated_code and
                    len(generated_code) > 500
                )

                if not is_valid:
                    print("⚠️  Gemini generated invalid code, falling back to template")
                    raise Exception("Generated code validation failed")

                # Save the generated code
                sanitized_name = ''.join(c if c.isalnum() else '_' for c in request.testName)
                if sanitized_name[0].isdigit():
                    sanitized_name = 'Test_' + sanitized_name

                output_path = test_organizer.save_test_file(
                    test_name=sanitized_name,
                    test_type=request.testType or "smoke",
                    content=generated_code
                )

                # Save instructions file
                instructions_text = f"""Test Case: {request.testName}
Generated: {datetime.now().strftime('%Y-%m-%d %H:%M:%S')}
AI Provider: Gemini ({gemini_provider.model})

Description:
{request.description or 'Generated from plain text'}

URL: {request.url}
Username: {request.username or 'Not specified'}

Instructions:
{request.instructions}

Expected Result:
{request.expectedResult or 'Test completed successfully'}

Features:
- Generated with Google Gemini AI
- Inherits from EnhancedTestBase
- Element highlighting (red border + yellow background)
- Self-healing locators (multiple fallback strategies)
- Automatic iframe detection
- Organized screenshots and logs
"""
                instructions_path = output_path.parent / f"{sanitized_name}_Instructions.txt"
                instructions_path.write_text(instructions_text)

                print(f"✅ Generated test: {output_path}")
                print(f"✅ Saved instructions: {instructions_path}")

                return {
                    "success": True,
                    "file_info": {
                        "name": output_path.name,
                        "path": str(output_path),
                        "testName": request.testName,
                        "testType": request.testType or "smoke",
                        "timestamp": datetime.now().isoformat(),
                        "url": request.url,
                        "description": request.description,
                        "aiProvider": "gemini"
                    },
                    "message": f"Test case '{request.testName}' generated successfully using Gemini AI"
                }

            except Exception as e:
                print(f"⚠️  Gemini generation failed: {str(e)}")
                print(f"🔄 Falling back to template-based generation...")

                # Use template-based generation as fallback
                if TextToCodeGenerator is None:
                    raise HTTPException(
                        status_code=503,
                        detail=f"Gemini AI failed ({str(e)}) and template generator not available."
                    )

                text_generator = TextToCodeGenerator()
                steps = [s.strip() for s in request.instructions.split('\n') if s.strip()]

                output_path = text_generator.generate_from_text(
                    test_name=request.testName or "PlainTextTest",
                    description=request.description or "Generated from plain text",
                    url=request.url,
                    username=request.username or "automationhub05@yopmail.com",
                    password=request.password or "Healthstream@04",
                    steps=steps,
                    expected_result=request.expectedResult or "Test completed successfully"
                )

                print(f"✅ Generated test (template fallback): {output_path}")

                return {
                    "success": True,
                    "file_info": {
                        "name": Path(output_path).name,
                        "path": str(output_path),
                        "testName": request.testName,
                        "testType": request.testType or "smoke",
                        "timestamp": datetime.now().isoformat(),
                        "url": request.url,
                        "description": request.description,
                        "aiProvider": "template (gemini fallback)"
                    },
                    "message": f"Test case '{request.testName}' generated using template (Gemini rate limited)"
                }

        # If using Ollama, generate with AI
        elif request.config.aiProvider == 'ollama' and ollama_provider:
            if not ollama_provider.is_available():
                raise HTTPException(
                    status_code=503,
                    detail="Ollama server is not running. Please start with: ollama serve"
                )

            model = request.config.ollamaModel or "phi3.5:latest"
            print(f"Using Ollama model: {model}")

            # ===== PII SECURITY: Mask sensitive data before sending to AI =====
            masked_instructions, pii_mapping = pii_detector.mask_pii_in_text(request.instructions)
            masked_url = request.url if not pii_mapping else request.url  # URL typically doesn't have PII

            # Build improved prompt for test generation (with masked PII)
            prompt = f"""Write complete C# NUnit test using Selenium WebDriver.

Test Name: {request.testName}
Website: {masked_url}
Steps: {masked_instructions}

Requirements:
1. using NUnit.Framework;
2. using OpenQA.Selenium;
3. using OpenQA.Selenium.Chrome;
4. [TestFixture] class
5. [SetUp] to init driver
6. [TearDown] to quit driver
7. [Test] method with steps
8. Use FindElement with By locators
9. NO async - synchronous only
10. Complete working code
11. If you see placeholders like [SSN_1], [EMAIL_1], keep them as-is in the code
12. CRITICAL: For screenshots use ONLY: screenshot.SaveAsFile(path);
    DO NOT use ScreenshotImageFormat parameter (it's deprecated and will cause build errors)
13. RECOMMENDED: Inherit from EnhancedTestBase for automatic features

Return ONLY C# code."""

            # Generate code using Ollama
            print(f"Generating with Ollama...")
            generated_code = ollama_provider.generate_test_code(
                model=model,
                prompt=prompt,
                test_type=request.testType or "smoke"
            )

            # Clean up generated code
            generated_code = generated_code.replace('```csharp', '').replace('```c#', '').replace('```', '').strip()

            # ===== PII SECURITY: Restore real values in generated code =====
            generated_code = pii_detector.unmask_pii_in_code(generated_code, pii_mapping)

            # Validate generated code
            is_valid = (
                'using NUnit.Framework' in generated_code and
                'using OpenQA.Selenium' in generated_code and
                '[TestFixture]' in generated_code and
                '[Test]' in generated_code and
                'IWebDriver' in generated_code and
                len(generated_code) > 500
            )

            if not is_valid:
                print("⚠️  Generated code invalid")
                if TextToCodeGenerator is None:
                    raise HTTPException(
                        status_code=500,
                        detail="Generated code is invalid and template generator is not available. Please check the AI-generated code."
                    )

                print("Using template fallback")
                text_generator = TextToCodeGenerator()
                steps = [s.strip() for s in request.instructions.split('\n') if s.strip()]
                output_path = text_generator.generate_from_text(
                    test_name=request.testName,
                    description=request.description or "Generated test",
                    url=request.url,
                    username=request.username or "automationhub05@yopmail.com",
                    password=request.password or "Healthstream@04",
                    steps=steps,
                    expected_result=request.expectedResult or "Test completed"
                )
            else:
                # Save validated code
                sanitized_name = ''.join(c if c.isalnum() else '_' for c in request.testName)
                if sanitized_name[0].isdigit():
                    sanitized_name = 'Test_' + sanitized_name

                # Save using organizer
                output_path = test_organizer.save_test_file(
                    test_name=sanitized_name,
                    test_type=request.testType or "smoke",
                    content=generated_code
                )

                # Save plain text instructions
                instructions_text = f"""Test Case: {request.testName}
Generated: {datetime.now().strftime('%Y-%m-%d %H:%M:%S')}
AI Provider: Ollama ({model})

Description:
{request.description or 'Generated from plain text'}

URL: {request.url}
Username: {request.username or 'Not specified'}

Instructions:
{request.instructions}

Expected Result:
{request.expectedResult or 'Test completed successfully'}

Features:
- Inherits from EnhancedTestBase
- Element highlighting (red border + yellow background)
- Self-healing locators (multiple fallback strategies)
- Automatic iframe detection
- Organized screenshots and logs
- Execution time tracking
"""
                instructions_path = output_path.parent / f"{sanitized_name}_Instructions.txt"
                instructions_path.write_text(instructions_text)
                print(f"✓ Instructions saved at: {instructions_path}")

            print(f"✓ Generated test at: {output_path}")

        else:
            # Use template-based generation (original behavior)
            print("Using template-based generation")

            if TextToCodeGenerator is None:
                raise HTTPException(
                    status_code=503,
                    detail="Template-based generation not available. Please install test generation modules or use Claude AI provider."
                )

            text_generator = TextToCodeGenerator()
            steps = [s.strip() for s in request.instructions.split('\n') if s.strip()]

            output_path = text_generator.generate_from_text(
                test_name=request.testName or "PlainTextTest",
                description=request.description or "Generated from plain text",
                url=request.url,
                username=request.username or "automationhub05@yopmail.com",
                password=request.password or "Healthstream@04",
                steps=steps,
                expected_result=request.expectedResult or "Test completed successfully"
            )

            print(f"Generated template test file at: {output_path}")

        file_info = {
            "name": f"{request.testName}.cs",
            "path": str(output_path),
            "testName": request.testName,
            "timestamp": datetime.now().isoformat(),
            "url": request.url,
            "description": request.description
        }

        # Add to history
        test_case_history.append(file_info)

        return {
            "success": True,
            "message": f"Test case generated successfully using {request.config.aiProvider}",
            "file": file_info
        }

    except HTTPException:
        raise
    except Exception as e:
        error_detail = traceback.format_exc()
        print(f"ERROR: {error_detail}")
        raise HTTPException(status_code=500, detail=str(e))

@app.post("/api/generate/ai-powered")
async def generate_from_ai_analysis(request: AITestGenerateRequest):
    """Generate test case using AI vision to analyze screenshot and identify elements"""
    try:
        if not ai_element_detector:
            raise HTTPException(
                status_code=503,
                detail="AI Element Detector not available. Please configure ANTHROPIC_API_KEY."
            )

        print(f"🤖 AI-powered test generation for: {request.testName}")

        # Handle screenshot
        screenshot_path = None
        if request.screenshot:
            if request.screenshot.startswith('data:image'):
                # Base64 encoded screenshot
                import base64
                import tempfile

                # Extract base64 data
                header, encoded = request.screenshot.split(',', 1)
                data = base64.b64decode(encoded)

                # Save to temporary file
                with tempfile.NamedTemporaryFile(delete=False, suffix='.png') as f:
                    f.write(data)
                    screenshot_path = f.name
            else:
                # File path
                screenshot_path = request.screenshot

        if not screenshot_path or not Path(screenshot_path).exists():
            raise HTTPException(
                status_code=400,
                detail="Screenshot is required for AI-powered generation. Please provide a screenshot of the page."
            )

        print(f"📸 Analyzing screenshot: {screenshot_path}")

        # Analyze screenshot with AI
        elements_analysis = ai_element_detector.analyze_screenshot(
            screenshot_path,
            request.testSteps
        )

        if 'error' in elements_analysis:
            raise HTTPException(
                status_code=500,
                detail=f"AI analysis failed: {elements_analysis['error']}"
            )

        print(f"✅ Found {len(elements_analysis.get('elements', []))} elements")

        # Generate test code using AI-identified elements
        generated_code = ai_element_detector.generate_test_code_from_analysis(
            test_name=request.testName,
            url=request.url,
            elements_analysis=elements_analysis,
            test_steps=request.testSteps,
            namespace="MedJourneyTests.SmokeTests" if request.testType == "smoke" else "MedJourneyTests.RegressionTests"
        )

        # Sanitize test name
        sanitized_name = ''.join(c if c.isalnum() else '_' for c in request.testName)
        if sanitized_name[0].isdigit():
            sanitized_name = 'Test_' + sanitized_name

        # Save using organizer
        output_path = test_organizer.save_test_file(
            test_name=sanitized_name,
            test_type=request.testType,
            content=generated_code
        )

        print(f"✓ AI-generated test saved at: {output_path}")

        # Save plain text instructions
        instructions_text = f"""Test Case: {request.testName}
Generated: {datetime.now().strftime('%Y-%m-%d %H:%M:%S')}
AI-Powered with Element Detection

Description:
{request.description or 'AI-generated test with element detection'}

URL: {request.url}

Test Steps:
{request.testSteps}

Elements Detected: {len(elements_analysis.get('elements', []))}

Features:
- Element highlighting (red border + yellow background)
- Self-healing locators (multiple fallback strategies)
- Automatic iframe detection
- Organized screenshots and logs
- Execution time tracking
"""
        instructions_path = output_path.parent / f"{sanitized_name}_Instructions.txt"
        instructions_path.write_text(instructions_text)
        print(f"✓ Instructions saved at: {instructions_path}")

        # Save the analysis for reference
        analysis_path = output_path.parent / f"{sanitized_name}_analysis.json"
        analysis_path.write_text(json.dumps(elements_analysis, indent=2))

        return {
            "success": True,
            "file_info": {
                "name": f"{sanitized_name}.cs",
                "path": str(output_path),
                "testName": request.testName,
                "testType": request.testType,
                "timestamp": datetime.now().isoformat(),
                "url": request.url,
                "description": request.description,
                "aiGenerated": True,
                "elementsFound": len(elements_analysis.get('elements', [])),
                "analysisPath": str(analysis_path)
            },
            "message": f"Test case '{request.testName}' generated using AI element detection",
            "elements_detected": elements_analysis.get('elements', [])
        }

    except HTTPException:
        raise
    except Exception as e:
        error_detail = traceback.format_exc()
        print(f"ERROR: {error_detail}")
        raise HTTPException(status_code=500, detail=str(e))

@app.post("/api/generate/screenshot")
async def generate_from_screenshot(request: dict):
    """Generate test case or input steps from uploaded screenshots with AI analysis

    Supports two modes:
    - 'test_case': Generate complete executable C# test code
    - 'input_steps': Generate human-readable test steps for manual use
    """
    try:
        generation_mode = request.get('generationMode', 'test_case')
        test_name = request.get('testName', 'Screenshot_Test')
        test_type = request.get('testType', 'smoke')
        description = request.get('description', '')
        url = request.get('url', '')
        screenshots = request.get('screenshots', [])  # List of base64 screenshots

        if not screenshots:
            raise HTTPException(
                status_code=400,
                detail="At least one screenshot is required"
            )

        if not ai_element_detector:
            raise HTTPException(
                status_code=503,
                detail="AI Element Detector not available. Please configure ANTHROPIC_API_KEY."
            )

        print(f"📸 Screenshot-based generation: {test_name}")
        print(f"   Mode: {generation_mode}")
        print(f"   Screenshots: {len(screenshots)}")

        # Process screenshots
        screenshot_paths = []
        for idx, screenshot_data in enumerate(screenshots):
            import base64
            import tempfile

            if screenshot_data.startswith('data:image'):
                header, encoded = screenshot_data.split(',', 1)
                data = base64.b64decode(encoded)

                with tempfile.NamedTemporaryFile(delete=False, suffix=f'_step{idx+1}.png') as f:
                    f.write(data)
                    screenshot_paths.append(f.name)
            else:
                screenshot_paths.append(screenshot_data)

        # Analyze all screenshots with AI
        all_elements = []
        all_analysis = []

        for idx, screenshot_path in enumerate(screenshot_paths):
            print(f"🔍 Analyzing screenshot {idx+1}/{len(screenshot_paths)}")

            # Use comprehensive analysis to find ALL elements on the page
            elements_analysis = ai_element_detector.analyze_screenshot_comprehensive(screenshot_path)

            if 'error' not in elements_analysis:
                all_analysis.append(elements_analysis)
                all_elements.extend(elements_analysis.get('elements', []))
                print(f"   Found {len(elements_analysis.get('elements', []))} elements in screenshot {idx+1}")
            else:
                print(f"   ⚠️ Error in screenshot {idx+1}: {elements_analysis.get('error', 'Unknown error')}")

        print(f"✅ Total elements found: {len(all_elements)}")

        # Sanitize test name
        sanitized_name = ''.join(c if c.isalnum() else '_' for c in test_name)
        if sanitized_name[0].isdigit():
            sanitized_name = 'Test_' + sanitized_name

        if generation_mode == 'input_steps':
            # Generate human-readable test input steps
            input_steps = ai_element_detector.generate_input_steps_from_screenshots(
                test_name=test_name,
                url=url,
                description=description,
                screenshots_analysis=all_analysis
            )

            # Save as text file
            test_type_full = f"{test_type}_tests" if not test_type.endswith('_tests') else test_type
            steps_path = test_organizer.tests_dir / test_type_full / f"{sanitized_name}_InputSteps.txt"
            steps_path.parent.mkdir(parents=True, exist_ok=True)
            steps_path.write_text(input_steps)

            print(f"✓ Input steps saved at: {steps_path}")

            return {
                "success": True,
                "mode": "input_steps",
                "file_info": {
                    "name": f"{sanitized_name}_InputSteps.txt",
                    "path": str(steps_path),
                    "testName": test_name,
                    "testType": test_type,
                    "timestamp": datetime.now().isoformat()
                },
                "input_steps": input_steps,
                "elements_detected": all_elements,
                "message": f"Input steps generated from {len(screenshots)} screenshot(s)"
            }

        else:  # test_case mode
            # Generate complete C# test code
            generated_code = ai_element_detector.generate_test_code_from_screenshots(
                test_name=test_name,
                url=url,
                description=description,
                screenshots_analysis=all_analysis,
                namespace="MedJourneyTests.SmokeTests" if test_type == "smoke" else "MedJourneyTests.RegressionTests"
            )

            # Save using organizer
            output_path = test_organizer.save_test_file(
                test_name=sanitized_name,
                test_type=test_type,
                content=generated_code
            )

            print(f"✓ Test case saved at: {output_path}")

            # Save analysis
            analysis_path = output_path.parent / f"{sanitized_name}_analysis.json"
            analysis_path.write_text(json.dumps({
                "screenshots_analyzed": len(screenshots),
                "elements_found": len(all_elements),
                "analysis": all_analysis
            }, indent=2))

            return {
                "success": True,
                "mode": "test_case",
                "file_info": {
                    "name": f"{sanitized_name}.cs",
                    "path": str(output_path),
                    "testName": test_name,
                    "testType": test_type,
                    "timestamp": datetime.now().isoformat(),
                    "url": url,
                    "description": description,
                    "aiGenerated": True,
                    "elementsFound": len(all_elements),
                    "analysisPath": str(analysis_path)
                },
                "message": f"Test case generated from {len(screenshots)} screenshot(s)",
                "elements_detected": all_elements
            }

    except HTTPException:
        raise
    except Exception as e:
        error_detail = traceback.format_exc()
        print(f"ERROR: {error_detail}")
        raise HTTPException(status_code=500, detail=str(e))

@app.post("/api/generate/csv")
async def generate_from_csv(request: CSVGenerateRequest):
    """Generate test cases from CSV data"""
    try:
        print(f"Received CSV with {len(request.csvData)} rows")

        generated_files = []
        output_dir_path = output_dir / "test_cases" / "GeneratedTests"
        output_dir_path.mkdir(parents=True, exist_ok=True)

        for idx, row in enumerate(request.csvData):
            test_name = row.get('Test Case Description', f'Test_{idx}').strip()
            # Clean test name for use as class name
            class_name = ''.join(c if c.isalnum() or c == '_' else '_' for c in test_name)
            if class_name[0].isdigit():
                class_name = 'Test_' + class_name

            description = row.get('Test Case Description', '')
            preconditions = row.get('Pre conditions', '')
            steps_text = row.get('Test case Steps', '')
            expected_result = row.get('Expected Results', '')

            # Parse steps
            steps = [s.strip() for s in steps_text.split('\n') if s.strip()]

            print(f"Generating: {test_name} ({class_name})")

            # Generate C# test file content
            test_content = f"""using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace {request.namespace or 'AItest_Streamlit_Regression_chat'}.GeneratedTests
{{
    [TestFixture]
    public class {class_name}
    {{
        private IWebDriver driver;
        private WebDriverWait wait;

        [SetUp]
        public void SetUp()
        {{
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");
            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
        }}

        [Test]
        public void {class_name}_Test()
        {{
            try
            {{
                // Test Description: {description}
                // Preconditions: {preconditions}

                // Navigate to URL
                driver.Navigate().GoToUrl("{request.baseUrl or 'https://example.com'}");
                Thread.Sleep(2000);

"""

            # Add test steps as comments and placeholder code
            for i, step in enumerate(steps, 1):
                test_content += f"""                // Step {i}: {step}
                // TODO: Implement step {i}
                Thread.Sleep(1000);

"""

            test_content += f"""
                // Expected Result: {expected_result}
                Assert.Pass("{class_name} test completed. Expected: {expected_result}");
            }}
            catch (Exception ex)
            {{
                Assert.Fail($"Test failed with exception: {{ex.Message}}\\nStack Trace: {{ex.StackTrace}}");
            }}
        }}

        [TearDown]
        public void TearDown()
        {{
            if (driver != null)
            {{
                driver.Quit();
                driver.Dispose();
            }}
        }}
    }}
}}
"""

            # Write file
            output_file = output_dir_path / f"{class_name}.cs"
            with open(output_file, 'w') as f:
                f.write(test_content)

            generated_files.append({
                "name": f"{class_name}.cs",
                "path": str(output_file),
                "testName": f"{class_name}_Test",
                "timestamp": datetime.now().isoformat()
            })

        print(f"Generated {len(generated_files)} files")

        # Add to history
        test_case_history.extend(generated_files)

        return {
            "success": True,
            "message": f"Generated {len(generated_files)} test case(s) from CSV",
            "files": generated_files
        }

    except Exception as e:
        error_detail = traceback.format_exc()
        print(f"ERROR: {error_detail}")
        raise HTTPException(status_code=500, detail=str(e))

@app.post("/api/generate/json")
async def generate_from_json(request: JSONGenerateRequest):
    """Generate test cases from JSON data"""
    try:
        test_cases = []

        for tc in request.jsonData.get('test_cases', []):
            test_case = TestCase(
                id=tc.get('id', 0),
                name=tc.get('name', 'Test'),
                description=tc.get('description', ''),
                preconditions=tc.get('preconditions', ''),
                steps=tc.get('steps', []),
                expected_result=tc.get('expected_result', ''),
                url=tc.get('url', '')
            )
            test_cases.append(test_case)

        generator = TestCaseGenerator()

        generated_files = []

        for test_case in test_cases:
            output_path = generator.generate_test_file(test_case)

            generated_files.append({
                "name": f"{test_case.name}.cs",
                "path": str(output_path),
                "testName": f"Test_{test_case.name.replace(' ', '_')}",
                "timestamp": datetime.now().isoformat()
            })

        return {
            "success": True,
            "message": f"Generated {len(generated_files)} test case(s)",
            "files": generated_files
        }

    except Exception as e:
        error_detail = traceback.format_exc()
        print(f"ERROR: {error_detail}")
        raise HTTPException(status_code=500, detail=str(e))

@app.post("/api/build")
async def build_project():
    """Build the .NET test project"""
    try:
        print("🔨 Building .NET test project...")

        build_success, build_output = test_executor.build_project()

        return {
            "success": build_success,
            "output": build_output,
            "message": "Build successful" if build_success else "Build failed"
        }

    except Exception as e:
        error_detail = traceback.format_exc()
        print(f"ERROR: {error_detail}")
        raise HTTPException(status_code=500, detail=str(e))

@app.post("/api/execute")
async def execute_tests(request: ExecuteRequest):
    """Execute generated .NET tests - REAL execution with dotnet test"""
    try:
        print(f"🚀 Executing {len(request.testNames)} tests...")

        # Execute tests using TestExecutor
        execution_results = test_executor.run_all_tests(request.testNames)

        # Generate summary report
        logger = Logger()
        report_path = logger.generate_test_report({
            "total": execution_results["tests_run"],
            "passed": execution_results["tests_passed"],
            "failed": execution_results["tests_failed"]
        })

        print(f"✅ Execution complete: {execution_results['tests_passed']}/{execution_results['tests_run']} passed")

        return {
            "success": execution_results["success"],
            "message": f"Executed {execution_results['tests_run']} tests",
            "results": execution_results,
            "report_path": report_path
        }

    except Exception as e:
        error_detail = traceback.format_exc()
        print(f"ERROR: {error_detail}")
        raise HTTPException(status_code=500, detail=str(e))

@app.get("/api/test-history")
async def get_test_history():
    """Get test case generation history"""
    return {"history": test_case_history}

@app.get("/api/files/generated")
async def get_generated_files():
    """Get list of generated test files from all directories"""
    try:
        files = []
        test_seen = set()  # Track seen files to avoid duplicates

        # NEW PATHS: Search reorganized test structure first
        project_root = output_dir.parent.parent
        tests_base_dir = project_root / "tests"

        search_dirs = [
            # New organized structure
            (tests_base_dir / "smoke_tests" / "generated", "smoke"),
            (tests_base_dir / "regression_tests" / "generated", "regression"),
            # Legacy locations
            (output_dir / "test_cases" / "GeneratedTests", "generated"),
            (output_dir / "test_cases" / "smoke_tests" / "test_files", "smoke"),
            (output_dir / "test_cases" / "regression_tests" / "test_files", "regression")
        ]

        for test_dir, test_type in search_dirs:
            if not test_dir.exists():
                continue

            for file_path in test_dir.glob("*.cs"):
                # Skip helper files
                if file_path.name in ["TestLogger.cs", "GlobalUsings.cs"]:
                    continue

                # Skip duplicates (prefer earlier directories)
                if file_path.name in test_seen:
                    continue

                test_seen.add(file_path.name)

                files.append({
                    "name": file_path.name,
                    "path": str(file_path),
                    "size": file_path.stat().st_size,
                    "modified": datetime.fromtimestamp(file_path.stat().st_mtime).isoformat(),
                    "testName": file_path.stem,  # Filename without extension
                    "testType": test_type  # Mark which directory it came from
                })

        # Sort by modification time (newest first)
        files.sort(key=lambda x: x["modified"], reverse=True)

        return {"files": files}

    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@app.get("/api/files/content")
async def get_file_content(path: str):
    """Get file content"""
    try:
        file_path = Path(path)
        if not file_path.exists():
            raise HTTPException(status_code=404, detail="File not found")

        with open(file_path, 'r') as f:
            content = f.read()

        return {"content": content}

    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@app.get("/api/files/test-cases")
async def get_test_cases():
    """Get list of all test cases with their organized structure"""
    try:
        test_cases = []
        test_case_map = {}  # To avoid duplicates

        # Check multiple possible locations for organized test results
        possible_locations = [
            output_dir / "test_results",  # Direct output/test_results
            output_dir / "test_cases" / "GeneratedTests" / "bin" / "Debug" / "net8.0" / "output" / "test_results",  # Build output
        ]

        for test_results_dir in possible_locations:
            if test_results_dir.exists():
                for test_case_dir in test_results_dir.iterdir():
                    if test_case_dir.is_dir() and test_case_dir.name not in ['__pycache__', '.git']:
                        # Count files in each category
                        screenshots_dir = test_case_dir / "screenshots"
                        logs_dir = test_case_dir / "logs"
                        reports_dir = test_case_dir / "reports"

                        screenshot_count = len(list(screenshots_dir.glob("*.png"))) if screenshots_dir.exists() else 0
                        log_count = len(list(logs_dir.glob("*.html"))) if logs_dir.exists() else 0
                        report_count = len(list(reports_dir.glob("*.html"))) if reports_dir.exists() else 0

                        # Use test case name as key to avoid duplicates
                        test_name = test_case_dir.name
                        if test_name not in test_case_map or test_case_dir.stat().st_mtime > test_case_map[test_name]['mtime']:
                            test_case_map[test_name] = {
                                "name": test_name,
                                "path": str(test_case_dir),
                                "screenshotCount": screenshot_count,
                                "logCount": log_count,
                                "reportCount": report_count,
                                "lastModified": datetime.fromtimestamp(test_case_dir.stat().st_mtime).isoformat(),
                                "mtime": test_case_dir.stat().st_mtime
                            }

        # Convert map to list and remove mtime field
        test_cases = []
        for tc_data in test_case_map.values():
            del tc_data['mtime']
            test_cases.append(tc_data)

        # Sort by last modified (most recent first)
        test_cases.sort(key=lambda x: x['lastModified'], reverse=True)

        return {"testCases": test_cases}

    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@app.get("/api/files/screenshots")
async def get_screenshots(test_case: str = None):
    """Get list of screenshot files, optionally filtered by test case"""
    try:
        screenshots_by_test = {}
        all_screenshots = []

        # NEW PATHS: Check reorganized test structure first
        project_root = output_dir.parent.parent
        tests_base_dir = project_root / "tests"

        # Check new organized locations first - UPDATED to scan individual test result directories
        new_results_base_dirs = [
            tests_base_dir / "smoke_tests" / "results",
            tests_base_dir / "regression_tests" / "results",
        ]

        # Scan individual test result directories (e.g., results/Certifications_4/screenshots/)
        for results_base in new_results_base_dirs:
            if results_base.exists():
                for test_dir in results_base.iterdir():
                    if test_dir.is_dir() and test_dir.name not in ['__pycache__', '.git', 'logs', 'reports']:
                        screenshots_dir = test_dir / "screenshots"
                        if screenshots_dir.exists():
                            test_name = test_dir.name
                            if test_name not in screenshots_by_test:
                                screenshots_by_test[test_name] = []

                            for file_path in screenshots_dir.glob("*.png"):
                                if file_path.is_file():
                                    screenshot_info = {
                                        "name": file_path.name,
                                        "path": str(file_path),
                                        "url": f"/api/files/screenshot/{test_name}/{file_path.name}",
                                        "testCase": test_name,
                                        "timestamp": datetime.fromtimestamp(file_path.stat().st_mtime).isoformat(),
                                        "size": file_path.stat().st_size
                                    }
                                    screenshots_by_test[test_name].append(screenshot_info)
                                    all_screenshots.append(screenshot_info)

        # Also check build output directories (where tests generate screenshots during execution)
        build_screenshot_dirs = [
            tests_base_dir / "smoke_tests" / "bin" / "Debug" / "net8.0" / "screenshots",
            tests_base_dir / "regression_tests" / "bin" / "Debug" / "net8.0" / "screenshots",
        ]

        for screenshots_dir in build_screenshot_dirs:
            if screenshots_dir.exists():
                for file_path in screenshots_dir.glob("*.png"):
                    if file_path.is_file():
                        # Extract test name from filename (format: TestName_*.png)
                        filename = file_path.stem
                        parts = filename.split('_')
                        if len(parts) > 0:
                            test_name = parts[0]

                            if test_name not in screenshots_by_test:
                                screenshots_by_test[test_name] = []

                            screenshot_info = {
                                "name": file_path.name,
                                "path": str(file_path),
                                "url": f"/api/files/screenshot/{test_name}/{file_path.name}",
                                "testCase": test_name,
                                "timestamp": datetime.fromtimestamp(file_path.stat().st_mtime).isoformat(),
                                "size": file_path.stat().st_size
                            }
                            screenshots_by_test[test_name].append(screenshot_info)
                            all_screenshots.append(screenshot_info)

        # LEGACY: Check old organized test results locations
        possible_locations = [
            output_dir / "test_results",  # Direct output/test_results
            output_dir / "test_cases" / "GeneratedTests" / "bin" / "Debug" / "net8.0" / "output" / "test_results",  # Build output
        ]

        for test_results_dir in possible_locations:
            if test_results_dir.exists():
                test_dirs = [test_results_dir / test_case] if test_case else list(test_results_dir.iterdir())

                for test_dir in test_dirs:
                    if test_dir.is_dir() and test_dir.name not in ['__pycache__', '.git']:
                        screenshots_dir = test_dir / "screenshots"
                        if screenshots_dir.exists():
                            test_name = test_dir.name
                            if test_name not in screenshots_by_test:
                                screenshots_by_test[test_name] = []

                            for file_path in screenshots_dir.glob("*.png"):
                                screenshot_info = {
                                    "name": file_path.name,
                                    "path": str(file_path),
                                    "url": f"/api/files/screenshot/{test_name}/{file_path.name}",
                                    "testCase": test_name,
                                    "timestamp": datetime.fromtimestamp(file_path.stat().st_mtime).isoformat(),
                                    "size": file_path.stat().st_size
                                }
                                screenshots_by_test[test_name].append(screenshot_info)
                                all_screenshots.append(screenshot_info)

        # Legacy locations (for backward compatibility)
        legacy_dirs = [
            output_dir / "test_cases" / "GeneratedTests" / "bin" / "Debug" / "net8.0" / "screenshots",
            output_dir / "screenshots"
        ]

        for screenshots_dir in legacy_dirs:
            if screenshots_dir.exists():
                # First, check for subdirectories (organized by test name)
                for test_dir in screenshots_dir.iterdir():
                    if test_dir.is_dir() and test_dir.name not in ['masked', '__pycache__', '.git']:
                        test_name = test_dir.name
                        if test_name not in screenshots_by_test:
                            screenshots_by_test[test_name] = []

                        for file_path in test_dir.glob("*.png"):
                            screenshot_info = {
                                "name": file_path.name,
                                "path": str(file_path),
                                "url": f"/api/files/screenshot/{test_name}/{file_path.name}",
                                "testCase": test_name,
                                "timestamp": datetime.fromtimestamp(file_path.stat().st_mtime).isoformat(),
                                "size": file_path.stat().st_size
                            }
                            screenshots_by_test[test_name].append(screenshot_info)
                            all_screenshots.append(screenshot_info)

                # Also check for flat files in screenshots directory (test_name_*.png format)
                for file_path in screenshots_dir.glob("*.png"):
                    if file_path.is_file():
                        # Extract test name from filename (format: TestName_description_timestamp.png)
                        filename = file_path.stem
                        # Split by underscore and take the first part as test name
                        parts = filename.split('_')
                        if len(parts) > 0:
                            test_name = parts[0]

                            if test_name not in screenshots_by_test:
                                screenshots_by_test[test_name] = []

                            screenshot_info = {
                                "name": file_path.name,
                                "path": str(file_path),
                                "url": f"/api/files/screenshot/{file_path.name}",
                                "testCase": test_name,
                                "timestamp": datetime.fromtimestamp(file_path.stat().st_mtime).isoformat(),
                                "size": file_path.stat().st_size
                            }
                            screenshots_by_test[test_name].append(screenshot_info)
                            all_screenshots.append(screenshot_info)

        # Sort each test case's screenshots by timestamp
        for test_case in screenshots_by_test:
            screenshots_by_test[test_case].sort(key=lambda x: x['timestamp'], reverse=True)

        all_screenshots.sort(key=lambda x: x['timestamp'], reverse=True)

        return {
            "screenshots": all_screenshots,
            "screenshotsByTest": screenshots_by_test
        }

    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@app.get("/api/files/screenshot/{filename:path}")
async def get_screenshot(filename: str):
    """Serve a screenshot file with automatic PII blurring (supports nested paths)"""
    # Determine if this is a regression test (skip PII masking for regression tests)
    is_regression_test = False
    if '/' in filename:
        test_case = filename.split('/', 1)[0]
        is_regression_test = test_case.lower().startswith('reg') or 'regression' in test_case.lower()

    # NEW PATHS: Check reorganized test structure first
    project_root = output_dir.parent.parent
    tests_base_dir = project_root / "tests"

    # Try new structure first (test_case/filename format)
    if '/' in filename:
        test_case, file_name = filename.split('/', 1)

        # Check new organized locations - UPDATED to check individual test directories
        for test_type in ["smoke_tests", "regression_tests"]:
            # Check both build output and results directories
            possible_paths = [
                # New organized structure: results/TestName/screenshots/
                tests_base_dir / test_type / "results" / test_case / "screenshots" / file_name,
                # Legacy flat structure
                tests_base_dir / test_type / "bin" / "Debug" / "net8.0" / "screenshots" / file_name,
                tests_base_dir / test_type / "results" / "screenshots" / file_name,
            ]

            for screenshot_path in possible_paths:
                if not screenshot_path.exists():
                    continue
                # Skip PII blurring for regression tests
                if is_regression_test:
                    return FileResponse(screenshot_path)

                # Apply automatic PII blurring for smoke tests only
                try:
                    masked_dir = screenshot_path.parent / "masked"
                    masked_dir.mkdir(exist_ok=True)
                    masked_path = masked_dir / f"masked_{screenshot_path.name}"

                    blurred_path = pii_detector.auto_blur_form_fields(
                        input_path=screenshot_path,
                        output_path=masked_path,
                        blur_strength=25
                    )

                    return FileResponse(blurred_path)
                except Exception as e:
                    print(f"Warning: PII blurring failed for {filename}: {e}")
                    return FileResponse(screenshot_path)

    # LEGACY: Check old organized test results locations
    possible_locations = [
        output_dir / "test_results",
        output_dir / "test_cases" / "GeneratedTests" / "bin" / "Debug" / "net8.0" / "output" / "test_results",
    ]

    # Try old structure (test_case/filename format)
    if '/' in filename:
        test_case, file_name = filename.split('/', 1)

        for test_results_dir in possible_locations:
            screenshot_path = test_results_dir / test_case / "screenshots" / file_name
            if screenshot_path.exists():
                # Skip PII blurring for regression tests
                if is_regression_test:
                    return FileResponse(screenshot_path)

                # Apply automatic PII blurring for smoke tests only
                try:
                    masked_dir = screenshot_path.parent / "masked"
                    masked_dir.mkdir(exist_ok=True)
                    masked_path = masked_dir / f"masked_{screenshot_path.name}"

                    blurred_path = pii_detector.auto_blur_form_fields(
                        input_path=screenshot_path,
                        output_path=masked_path,
                        blur_strength=25
                    )

                    return FileResponse(blurred_path)
                except Exception as e:
                    print(f"Warning: PII blurring failed for {filename}: {e}")
                    return FileResponse(screenshot_path)

    # Legacy locations
    screenshot_paths = [
        output_dir / "test_cases" / "GeneratedTests" / "bin" / "Debug" / "net8.0" / "screenshots" / filename,
        output_dir / "screenshots" / filename
    ]

    for screenshot_path in screenshot_paths:
        if screenshot_path.exists():
            # Skip PII blurring for regression tests (check filename)
            if is_regression_test or filename.lower().startswith('reg') or 'regression' in filename.lower():
                return FileResponse(screenshot_path)

            # Apply PII blurring for smoke tests only
            try:
                masked_dir = screenshot_path.parent / "masked"
                masked_dir.mkdir(exist_ok=True)
                masked_path = masked_dir / f"masked_{screenshot_path.name}"

                blurred_path = pii_detector.auto_blur_form_fields(
                    input_path=screenshot_path,
                    output_path=masked_path,
                    blur_strength=25
                )

                return FileResponse(blurred_path)
            except Exception as e:
                print(f"Warning: PII blurring failed for {filename}: {e}")
                return FileResponse(screenshot_path)

    raise HTTPException(status_code=404, detail="Screenshot not found")

@app.get("/api/files/logs")
async def get_logs(test_case: str = None):
    """Get list of log files, optionally filtered by test case"""
    try:
        logs_by_test = {}
        all_logs = []

        # NEW PATHS: Check reorganized test structure first
        project_root = output_dir.parent.parent
        tests_base_dir = project_root / "tests"

        # Check new organized locations first - UPDATED to scan individual test result directories
        for test_type in ["smoke_tests", "regression_tests"]:
            results_base = tests_base_dir / test_type / "results"

            if results_base.exists():
                # Scan individual test result directories (e.g., results/Certifications_4/logs/, results/Certifications_4/reports/)
                for test_dir in results_base.iterdir():
                    if test_dir.is_dir() and test_dir.name not in ['__pycache__', '.git', 'screenshots']:
                        test_name = test_dir.name
                        logs_dir = test_dir / "logs"
                        reports_dir = test_dir / "reports"

                        if test_name not in logs_by_test:
                            logs_by_test[test_name] = []

                        # Get log files from test directory
                        if logs_dir.exists():
                            for file_path in logs_dir.glob("*.html"):
                                log_info = {
                                    "name": file_path.name,
                                    "path": str(file_path),
                                    "url": f"/api/files/log/{test_name}/{file_path.name}",
                                    "testCase": test_name,
                                    "type": "log",
                                    "timestamp": datetime.fromtimestamp(file_path.stat().st_mtime).isoformat(),
                                    "size": file_path.stat().st_size
                                }
                                logs_by_test[test_name].append(log_info)
                                all_logs.append(log_info)

                            # Also check for .log files (plain text logs)
                            for file_path in logs_dir.glob("*.log"):
                                log_info = {
                                    "name": file_path.name,
                                    "path": str(file_path),
                                    "url": f"/api/files/log/{test_name}/{file_path.name}",
                                    "testCase": test_name,
                                    "type": "log",
                                    "timestamp": datetime.fromtimestamp(file_path.stat().st_mtime).isoformat(),
                                    "size": file_path.stat().st_size
                                }
                                logs_by_test[test_name].append(log_info)
                                all_logs.append(log_info)

                        # Get report files from test directory
                        if reports_dir.exists():
                            for file_path in reports_dir.glob("*.html"):
                                log_info = {
                                    "name": file_path.name,
                                    "path": str(file_path),
                                    "url": f"/api/files/log/{test_name}/{file_path.name}",
                                    "testCase": test_name,
                                    "type": "report",
                                    "timestamp": datetime.fromtimestamp(file_path.stat().st_mtime).isoformat(),
                                    "size": file_path.stat().st_size
                                }
                                logs_by_test[test_name].append(log_info)
                                all_logs.append(log_info)

                        # Also check for test_output.log in root of test directory
                        test_output_log = test_dir / "test_output.log"
                        if test_output_log.exists():
                            log_info = {
                                "name": test_output_log.name,
                                "path": str(test_output_log),
                                "url": f"/api/files/log/{test_name}/{test_output_log.name}",
                                "testCase": test_name,
                                "type": "output",
                                "timestamp": datetime.fromtimestamp(test_output_log.stat().st_mtime).isoformat(),
                                "size": test_output_log.stat().st_size
                            }
                            logs_by_test[test_name].append(log_info)
                            all_logs.append(log_info)

        # LEGACY: Check old organized test results locations
        possible_locations = [
            output_dir / "test_results",
            output_dir / "test_cases" / "GeneratedTests" / "bin" / "Debug" / "net8.0" / "output" / "test_results",
        ]

        for test_results_dir in possible_locations:
            if test_results_dir.exists():
                test_dirs = [test_results_dir / test_case] if test_case else list(test_results_dir.iterdir())

                for test_dir in test_dirs:
                    if test_dir.is_dir() and test_dir.name not in ['__pycache__', '.git']:
                        logs_dir = test_dir / "logs"
                        reports_dir = test_dir / "reports"

                        test_name = test_dir.name
                        if test_name not in logs_by_test:
                            logs_by_test[test_name] = []

                        # Get log files
                        if logs_dir.exists():
                            for file_path in logs_dir.glob("*.html"):
                                log_info = {
                                    "name": file_path.name,
                                    "path": str(file_path),
                                    "url": f"/api/files/log/{test_name}/{file_path.name}",
                                    "testCase": test_name,
                                    "type": "log",
                                    "timestamp": datetime.fromtimestamp(file_path.stat().st_mtime).isoformat(),
                                    "size": file_path.stat().st_size
                                }
                                logs_by_test[test_name].append(log_info)
                                all_logs.append(log_info)

                        # Get report files
                        if reports_dir.exists():
                            for file_path in reports_dir.glob("*.html"):
                                log_info = {
                                    "name": file_path.name,
                                    "path": str(file_path),
                                    "url": f"/api/files/log/{test_name}/{file_path.name}",
                                    "testCase": test_name,
                                    "type": "report",
                                    "timestamp": datetime.fromtimestamp(file_path.stat().st_mtime).isoformat(),
                                    "size": file_path.stat().st_size
                                }
                                logs_by_test[test_name].append(log_info)
                                all_logs.append(log_info)

        # Legacy locations (for backward compatibility)
        legacy_dirs = [
            output_dir / "test_cases" / "GeneratedTests" / "bin" / "Debug" / "net8.0" / "logs",
            output_dir / "logs"
        ]

        for logs_dir in legacy_dirs:
            if logs_dir.exists():
                for file_path in logs_dir.glob("*.html"):
                    # Extract test case name from filename (e.g., "Academic_Log_20251215_155159.html" -> "Academic")
                    test_case_name = "legacy"
                    filename = file_path.stem  # Remove .html extension
                    if "_Log_" in filename:
                        # Extract test name before "_Log_"
                        test_case_name = filename.split("_Log_")[0]

                    log_info = {
                        "name": file_path.name,
                        "path": str(file_path),
                        "url": f"/api/files/log/{file_path.name}",
                        "testCase": test_case_name,
                        "type": "log",
                        "timestamp": datetime.fromtimestamp(file_path.stat().st_mtime).isoformat(),
                        "size": file_path.stat().st_size
                    }

                    # Add to grouped logs by test case
                    if test_case_name not in logs_by_test:
                        logs_by_test[test_case_name] = []
                    logs_by_test[test_case_name].append(log_info)

                    all_logs.append(log_info)

        # Sort each test case's logs by timestamp
        for test_case in logs_by_test:
            logs_by_test[test_case].sort(key=lambda x: x['timestamp'], reverse=True)

        all_logs.sort(key=lambda x: x['timestamp'], reverse=True)

        return {
            "logs": all_logs,
            "logsByTest": logs_by_test
        }

    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@app.get("/api/files/log/{filename:path}")
async def get_log(filename: str):
    """Serve a log file (supports nested paths like test_case/log.html)"""
    # NEW PATHS: Check reorganized test structure first
    project_root = output_dir.parent.parent
    tests_base_dir = project_root / "tests"

    # Try new structure first (test_case/filename format)
    if '/' in filename:
        test_case, file_name = filename.split('/', 1)

        # Check new organized locations - UPDATED to check individual test directories
        for test_type in ["smoke_tests", "regression_tests"]:
            # New structure: results/TestName/logs/, results/TestName/reports/, results/TestName/test_output.log
            new_structure_paths = [
                tests_base_dir / test_type / "results" / test_case / "logs" / file_name,
                tests_base_dir / test_type / "results" / test_case / "reports" / file_name,
                tests_base_dir / test_type / "results" / test_case / file_name,  # Files in root of test directory
                # Legacy flat structure
                tests_base_dir / test_type / "results" / "logs" / file_name,
                tests_base_dir / test_type / "results" / "reports" / file_name
            ]

            for log_path in new_structure_paths:
                if log_path.exists():
                    return FileResponse(log_path)

    # LEGACY: Check old organized structure
    test_results_dir = output_dir / "test_results"

    # Try old structure (test_case/filename format)
    if '/' in filename:
        test_case, file_name = filename.split('/', 1)
        old_structure_paths = [
            test_results_dir / test_case / "logs" / file_name,
            test_results_dir / test_case / "reports" / file_name
        ]

        for log_path in old_structure_paths:
            if log_path.exists():
                return FileResponse(log_path)

    # Legacy locations
    log_paths = [
        output_dir / "test_cases" / "GeneratedTests" / "bin" / "Debug" / "net8.0" / "logs" / filename,
        output_dir / "logs" / filename
    ]

    for log_path in log_paths:
        if log_path.exists():
            return FileResponse(log_path)

    raise HTTPException(status_code=404, detail="Log not found")

@app.get("/api/files/reports")
async def get_reports():
    """Get list of report files"""
    try:
        reports_dir = output_dir / "reports"
        if not reports_dir.exists():
            return {"reports": []}

        reports = []
        for file_path in reports_dir.glob("*.html"):
            reports.append({
                "name": file_path.name,
                "path": str(file_path),
                "url": f"/api/files/report/{file_path.name}",
                "timestamp": datetime.fromtimestamp(file_path.stat().st_mtime).isoformat()
            })

        return {"reports": reports}

    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@app.get("/api/files/report/{filename}")
async def get_report(filename: str):
    """Serve a report file"""
    report_path = output_dir / "reports" / filename
    if not report_path.exists():
        raise HTTPException(status_code=404, detail="Report not found")

    return FileResponse(report_path)

def extract_class_name_from_cs_file(file_path: Path) -> str:
    """Extract the actual class name from a C# file"""
    try:
        content = file_path.read_text()
        # Look for [TestFixture] followed by public class ClassName
        import re
        pattern = r'\[TestFixture\]\s+public\s+class\s+(\w+)'
        match = re.search(pattern, content)
        if match:
            return match.group(1)
        # Fallback: just look for public class
        pattern = r'public\s+class\s+(\w+)'
        match = re.search(pattern, content)
        if match:
            return match.group(1)
    except Exception as e:
        print(f"Warning: Could not extract class name from {file_path}: {e}")
    # Return filename without extension as fallback
    return file_path.stem

@app.post("/api/build-and-run/{test_name}")
async def build_and_run_test(test_name: str):
    """Build the project and run a specific test"""
    try:
        import subprocess
        import os
        import re

        print(f"🔨 Building and running test: {test_name}")

        # NEW PATHS: Search reorganized test structure first
        # Handle Docker environment where backend code is at /app
        if Path(__file__).parent == Path('/app'):
            # In Docker: tests are at /app/tests
            tests_base_dir = Path('/app/tests')
        else:
            # On host: tests are relative to project root
            project_root = output_dir.parent.parent
            tests_base_dir = project_root / "tests"

        # Search for the test file in all possible directories
        search_dirs = [
            # New organized structure
            (tests_base_dir / "smoke_tests" / "generated", tests_base_dir / "smoke_tests", "smoke"),
            (tests_base_dir / "regression_tests" / "generated", tests_base_dir / "regression_tests", "regression"),
            # Legacy locations
            (output_dir / "test_cases" / "GeneratedTests", output_dir / "test_cases" / "GeneratedTests", "generated"),
            (output_dir / "test_cases" / "smoke_tests" / "test_files", output_dir / "test_cases" / "smoke_tests", "smoke"),
            (output_dir / "test_cases" / "regression_tests" / "test_files", output_dir / "test_cases" / "regression_tests", "regression")
        ]

        test_project_dir = None
        test_file_path = None
        test_type = None

        for search_dir, project_dir, ttype in search_dirs:
            potential_file = search_dir / f"{test_name}.cs"
            if potential_file.exists():
                test_project_dir = project_dir
                test_file_path = potential_file
                test_type = ttype
                print(f"✅ Found test file: {test_file_path}")
                print(f"📁 Project directory: {test_project_dir}")
                print(f"🏷️  Test type: {test_type}")
                break

        if not test_project_dir or not test_project_dir.exists():
            raise HTTPException(status_code=404, detail=f"Test file {test_name}.cs not found in any test directory")

        # Build directory is the project directory (contains .csproj)
        build_dir = test_project_dir
        print(f"📁 Building from: {build_dir}")

        # Determine test results directory based on test type
        if test_type == "smoke":
            if "tests/smoke_tests" in str(test_project_dir):
                # New structure
                test_results_dir = test_project_dir / "results"
            else:
                # Legacy structure
                test_results_dir = output_dir / "test_cases" / "smoke_tests" / "test_results"
        elif test_type == "regression":
            if "tests/regression_tests" in str(test_project_dir):
                # New structure
                test_results_dir = test_project_dir / "results"
            else:
                # Legacy structure
                test_results_dir = output_dir / "test_cases" / "regression_tests" / "test_results"
        else:
            test_results_dir = output_dir / "test_results"

        test_results_dir.mkdir(parents=True, exist_ok=True)
        print(f"📊 Test results will be saved to: {test_results_dir}")

        # Track execution start time
        import time
        start_time = time.time()

        # Check if running in Docker (backend container doesn't have .NET SDK)
        in_docker = Path(__file__).parent == Path('/app')

        # Extract the actual class name from the C# file BEFORE building
        actual_class_name = extract_class_name_from_cs_file(test_file_path)
        print(f"📝 Actual class name in file: {actual_class_name}")

        # Use the actual class name for the test filter
        test_filter = f"FullyQualifiedName~{actual_class_name}"

        if in_docker:
            # In Docker: use test-executor container which has .NET SDK
            # The tests are mounted at /tests in the test-executor container
            # Convert /app/tests/... to /tests/...
            docker_build_dir = str(build_dir).replace('/app/tests', '/tests')
            print(f"🐳 Running in Docker - using test-executor container")
            print(f"📁 Docker build dir: {docker_build_dir}")

            # Step 1: Build the project using docker exec
            print("🔨 Step 1: Building project in test-executor container...")
            build_start = time.time()
            build_process = subprocess.run(
                ["docker", "exec", "ai-test-suite-executor", "dotnet", "build", docker_build_dir],
                capture_output=True,
                text=True,
                timeout=120
            )
            build_time = time.time() - build_start

            build_output = build_process.stdout + build_process.stderr
            build_success = build_process.returncode == 0

            if not build_success:
                return {
                    "success": False,
                    "stage": "build",
                    "message": "Build failed",
                    "build_output": build_output,
                    "test_output": None
                }

            print("✅ Build successful")

            # Step 2: Run the specific test using docker exec
            print(f"🚀 Step 2: Running test with filter: {test_filter}")

            test_start = time.time()
            test_process = subprocess.run(
                ["docker", "exec", "ai-test-suite-executor", "dotnet", "test", docker_build_dir,
                 "--filter", test_filter, "--logger", "console;verbosity=detailed"],
                capture_output=True,
                text=True,
                timeout=300
            )
        else:
            # On host: run dotnet directly
            # Step 1: Build the project
            print("🔨 Step 1: Building project...")
            build_start = time.time()
            build_process = subprocess.run(
                ["dotnet", "build"],
                cwd=str(build_dir),
                capture_output=True,
                text=True,
                timeout=120
            )
            build_time = time.time() - build_start

            build_output = build_process.stdout + build_process.stderr
            build_success = build_process.returncode == 0

            if not build_success:
                return {
                    "success": False,
                    "stage": "build",
                    "message": "Build failed",
                    "build_output": build_output,
                    "test_output": None
                }

            print("✅ Build successful")

            # Step 2: Run the specific test
            print(f"🚀 Step 2: Running test with filter: {test_filter}")

            test_start = time.time()
            test_process = subprocess.run(
                ["dotnet", "test", "--filter", test_filter, "--logger", "console;verbosity=detailed"],
                cwd=str(build_dir),
                capture_output=True,
                text=True,
                timeout=300
            )
        test_time = time.time() - test_start
        total_time = time.time() - start_time

        test_output = test_process.stdout + test_process.stderr
        test_success = test_process.returncode == 0

        # Extract test results from output
        tests_run = 0
        tests_passed = 0
        tests_failed = 0

        if "Total tests:" in test_output:
            for line in test_output.split('\n'):
                if "Total tests:" in line:
                    parts = line.split()
                    for i, part in enumerate(parts):
                        if part == "tests:" and i + 1 < len(parts):
                            try:
                                tests_run = int(parts[i + 1])
                            except ValueError:
                                print(f"⚠️  Could not parse total count from: {parts[i + 1]}")
                if "Passed:" in line:
                    parts = line.split()
                    for i, part in enumerate(parts):
                        if part == "Passed:" and i + 1 < len(parts):
                            try:
                                tests_passed = int(parts[i + 1])
                            except ValueError:
                                print(f"⚠️  Could not parse passed count from: {parts[i + 1]}")
                if "Failed:" in line:
                    parts = line.split()
                    for i, part in enumerate(parts):
                        if part == "Failed:" and i + 1 < len(parts):
                            try:
                                tests_failed = int(parts[i + 1])
                            except ValueError:
                                # Sometimes output has text like "Cannot" instead of number
                                print(f"⚠️  Could not parse failed count from: {parts[i + 1]}")
                                tests_failed = 1  # Assume failed if can't parse

        print(f"✅ Test execution complete: {tests_passed}/{tests_run} passed")

        # Save build and test output to results directory
        test_case_result_dir = test_results_dir / test_name
        test_case_result_dir.mkdir(parents=True, exist_ok=True)

        # Save build output
        build_log_path = test_case_result_dir / "build.log"
        with open(build_log_path, "w") as f:
            f.write(build_output)

        # Save test output
        test_log_path = test_case_result_dir / "test_output.log"
        with open(test_log_path, "w") as f:
            f.write(test_output)

        print(f"💾 Results saved to: {test_case_result_dir}")
        print(f"⏱️  Execution time: Build={build_time:.2f}s, Test={test_time:.2f}s, Total={total_time:.2f}s")

        # Save execution time data using organizer
        execution_data = {
            "test_name": test_name,
            "build_time_seconds": round(build_time, 2),
            "test_time_seconds": round(test_time, 2),
            "total_time_seconds": round(total_time, 2),
            "tests_run": tests_run,
            "tests_passed": tests_passed,
            "tests_failed": tests_failed,
            "success": test_success
        }

        try:
            test_organizer.save_execution_time(
                test_name=test_name,
                test_type=test_type,
                execution_data=execution_data
            )
        except Exception as e:
            print(f"Warning: Could not save execution time: {e}")

        return {
            "success": test_success,
            "stage": "complete",
            "message": f"Test {'passed' if test_success else 'failed'}",
            "build_output": build_output,
            "test_output": test_output,
            "execution_time": {
                "build_seconds": round(build_time, 2),
                "test_seconds": round(test_time, 2),
                "total_seconds": round(total_time, 2),
                "total_formatted": f"{int(total_time // 60)}m {int(total_time % 60)}s"
            },
            "results": {
                "tests_run": tests_run,
                "tests_passed": tests_passed,
                "tests_failed": tests_failed
            }
        }

    except subprocess.TimeoutExpired:
        return {
            "success": False,
            "stage": "timeout",
            "message": "Test execution timed out",
            "build_output": None,
            "test_output": None
        }
    except Exception as e:
        error_detail = traceback.format_exc()
        print(f"ERROR: {error_detail}")
        raise HTTPException(status_code=500, detail=str(e))

@app.get("/api/ollama/models")
async def list_ollama_models():
    """Get list of installed Ollama models"""
    try:
        if not ollama_provider or not ollama_provider.is_available():
            return {
                "success": False,
                "error": "Ollama server not running. Start with: ollama serve",
                "models": []
            }

        models = ollama_provider.list_models()
        return {
            "success": True,
            "models": models,
            "recommended": ["qwen2.5-coder:7b", "phi3.5:latest", "codellama:7b-code", "deepseek-coder:6.7b", "codegemma:7b", "mistral:7b-instruct"]
        }
    except Exception as e:
        return {"success": False, "error": str(e), "models": []}

@app.get("/api/ollama/status")
async def check_ollama_status():
    """Check if Ollama is running and ready"""
    try:
        is_running = ollama_provider.is_available() if ollama_provider else False
        models_list = ollama_provider.list_models() if is_running else []
        return {
            "running": is_running,
            "url": ollama_provider.base_url if ollama_provider else "http://localhost:11434",
            "models_count": len(models_list),
            "models": models_list
        }
    except Exception as e:
        return {"running": False, "error": str(e)}

@app.get("/api/health")
async def health_check():
    """Health check endpoint"""
    ollama_status = "unknown"
    if ollama_provider:
        ollama_status = "available" if ollama_provider.is_available() else "unavailable"

    # Check Gemini status
    gemini_status = "unknown"
    try:
        from ai_providers.gemini_provider import gemini_provider
        gemini_status = "available" if gemini_provider.is_available() else "unavailable"
    except:
        gemini_status = "not_configured"

    return {
        "status": "healthy",
        "timestamp": datetime.now().isoformat(),
        "services": {
            "generator": "available",
            "executor": "mock",
            "ollama": ollama_status,
            "gemini": gemini_status,
            "pii_detector": "available" if pii_detector else "unavailable"
        }
    }

# ============================================================================
# GEMINI AI PROVIDER ENDPOINTS
# ============================================================================

@app.get("/api/gemini/status")
async def check_gemini_status():
    """Check if Gemini API is configured and available"""
    try:
        from ai_providers.gemini_provider import gemini_provider
        is_available = gemini_provider.is_available()
        return {
            "available": is_available,
            "model": gemini_provider.model if is_available else None,
            "api_configured": bool(os.getenv("GOOGLE_API_KEY")),
            "features": ["element_detection", "iframe_detection", "test_generation", "self_healing_locators"] if is_available else []
        }
    except Exception as e:
        return {"available": False, "error": str(e)}

@app.post("/api/gemini/analyze-screenshot")
async def gemini_analyze_screenshot(request: dict):
    """Analyze screenshot using Gemini AI to detect UI elements"""
    try:
        from ai_providers.gemini_provider import gemini_provider

        if not gemini_provider.is_available():
            raise HTTPException(status_code=503, detail="Gemini API not configured. Set GOOGLE_API_KEY environment variable.")

        screenshot = request.get('screenshot')
        test_steps = request.get('testSteps', '')

        if not screenshot:
            raise HTTPException(status_code=400, detail="Screenshot is required")

        # Handle base64 screenshot
        import tempfile
        if screenshot.startswith('data:image'):
            header, encoded = screenshot.split(',', 1)
            data = base64.b64decode(encoded)
            with tempfile.NamedTemporaryFile(delete=False, suffix='.png') as f:
                f.write(data)
                screenshot_path = f.name
        else:
            screenshot_path = screenshot

        # Analyze with Gemini
        result = gemini_provider.analyze_screenshot(screenshot_path, test_steps)

        # Clean up temp file
        if screenshot.startswith('data:image'):
            os.unlink(screenshot_path)

        return {
            "success": True,
            "provider": "gemini",
            "elements": result.get('elements', []),
            "page_info": result.get('page_info', {}),
            "element_count": len(result.get('elements', []))
        }

    except HTTPException:
        raise
    except Exception as e:
        print(f"Gemini analysis error: {e}")
        raise HTTPException(status_code=500, detail=str(e))

@app.post("/api/gemini/detect-iframes")
async def gemini_detect_iframes(request: dict):
    """Detect iframes in screenshot using Gemini AI"""
    try:
        from ai_providers.gemini_provider import gemini_provider

        if not gemini_provider.is_available():
            raise HTTPException(status_code=503, detail="Gemini API not configured")

        screenshot = request.get('screenshot')

        if not screenshot:
            raise HTTPException(status_code=400, detail="Screenshot is required")

        # Handle base64 screenshot
        import tempfile
        if screenshot.startswith('data:image'):
            header, encoded = screenshot.split(',', 1)
            data = base64.b64decode(encoded)
            with tempfile.NamedTemporaryFile(delete=False, suffix='.png') as f:
                f.write(data)
                screenshot_path = f.name
        else:
            screenshot_path = screenshot

        # Detect iframes
        result = gemini_provider.detect_iframes(screenshot_path)

        # Clean up
        if screenshot.startswith('data:image'):
            os.unlink(screenshot_path)

        return {
            "success": True,
            "provider": "gemini",
            **result
        }

    except HTTPException:
        raise
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@app.post("/api/gemini/generate-test")
async def gemini_generate_test(request: dict):
    """Generate test code using Gemini AI"""
    try:
        from ai_providers.gemini_provider import gemini_provider

        if not gemini_provider.is_available():
            raise HTTPException(status_code=503, detail="Gemini API not configured")

        test_name = request.get('testName', 'GeminiTest')
        url = request.get('url', '')
        test_steps = request.get('testSteps', '')
        test_type = request.get('testType', 'smoke')
        namespace = request.get('namespace', 'AutomatedTests')

        prompt = f"""Generate a C# Selenium test case.

Test Name: {test_name}
URL: {url}
Test Type: {test_type}

Test Steps:
{test_steps}

Requirements:
- Inherit from EnhancedTestBase
- Use NUnit framework
- Include self-healing locators
- Add screenshot capture
- Handle exceptions properly"""

        generated_code = gemini_provider.generate_test_code(
            model=gemini_provider.model,
            prompt=prompt,
            test_type=test_type
        )

        # Save the test file
        sanitized_name = ''.join(c if c.isalnum() else '_' for c in test_name)
        output_path = test_organizer.save_test_file(
            test_name=sanitized_name,
            test_type=test_type,
            content=generated_code
        )

        return {
            "success": True,
            "provider": "gemini",
            "file_info": {
                "name": f"{sanitized_name}.cs",
                "path": str(output_path),
                "testName": test_name,
                "testType": test_type
            },
            "message": f"Test '{test_name}' generated with Gemini AI"
        }

    except HTTPException:
        raise
    except Exception as e:
        print(f"Gemini test generation error: {e}")
        raise HTTPException(status_code=500, detail=str(e))

# ============================================================================
# OLLAMA ELEMENT DETECTION ENDPOINTS
# ============================================================================

@app.post("/api/ollama/analyze-screenshot")
async def ollama_analyze_screenshot(request: dict):
    """Analyze screenshot using Ollama to detect UI elements"""
    try:
        if not ollama_provider or not ollama_provider.is_available():
            raise HTTPException(status_code=503, detail="Ollama server not running")

        screenshot = request.get('screenshot')
        test_steps = request.get('testSteps', '')
        model = request.get('model')

        if not screenshot:
            raise HTTPException(status_code=400, detail="Screenshot is required")

        # Handle base64 screenshot
        import tempfile
        if screenshot.startswith('data:image'):
            header, encoded = screenshot.split(',', 1)
            data = base64.b64decode(encoded)
            with tempfile.NamedTemporaryFile(delete=False, suffix='.png') as f:
                f.write(data)
                screenshot_path = f.name
        else:
            screenshot_path = screenshot

        # Check for vision models
        vision_models = ollama_provider.get_vision_models()
        if not vision_models:
            # Fall back to text-based inference
            result = ollama_provider.analyze_screenshot(screenshot_path, test_steps, model)
            result['warning'] = "No vision model available. Using text-based inference. For better results, install llava or bakllava model."
        else:
            result = ollama_provider.analyze_screenshot(screenshot_path, test_steps, model)

        # Clean up
        if screenshot.startswith('data:image'):
            os.unlink(screenshot_path)

        return {
            "success": True,
            "provider": "ollama",
            "elements": result.get('elements', []),
            "page_info": result.get('page_info', {}),
            "element_count": len(result.get('elements', [])),
            "vision_models": vision_models,
            "warning": result.get('warning')
        }

    except HTTPException:
        raise
    except Exception as e:
        print(f"Ollama analysis error: {e}")
        raise HTTPException(status_code=500, detail=str(e))

@app.post("/api/ollama/detect-iframes")
async def ollama_detect_iframes(request: dict):
    """Detect iframes using Ollama"""
    try:
        if not ollama_provider or not ollama_provider.is_available():
            raise HTTPException(status_code=503, detail="Ollama not running")

        screenshot = request.get('screenshot')

        # Handle base64 screenshot
        import tempfile
        if screenshot and screenshot.startswith('data:image'):
            header, encoded = screenshot.split(',', 1)
            data = base64.b64decode(encoded)
            with tempfile.NamedTemporaryFile(delete=False, suffix='.png') as f:
                f.write(data)
                screenshot_path = f.name
        else:
            screenshot_path = screenshot

        result = ollama_provider.detect_iframes(screenshot_path)

        if screenshot and screenshot.startswith('data:image'):
            os.unlink(screenshot_path)

        return {
            "success": True,
            "provider": "ollama",
            **result
        }

    except HTTPException:
        raise
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@app.get("/api/ollama/vision-models")
async def get_ollama_vision_models():
    """Get available vision-capable Ollama models"""
    try:
        if not ollama_provider or not ollama_provider.is_available():
            return {"available": False, "vision_models": [], "message": "Ollama not running"}

        vision_models = ollama_provider.get_vision_models()
        all_models = ollama_provider.list_models()

        return {
            "available": True,
            "vision_models": vision_models,
            "has_vision": len(vision_models) > 0,
            "all_models": all_models,
            "recommended_vision": ["llava:latest", "bakllava:latest", "moondream:latest"],
            "install_command": "ollama pull llava" if not vision_models else None
        }
    except Exception as e:
        return {"available": False, "error": str(e)}

# ============================================================================
# MULTI-PROVIDER ELEMENT DETECTION ENDPOINTS
# ============================================================================

@app.get("/api/ai-providers/status")
async def get_ai_providers_status():
    """Get status of all AI providers"""
    providers = {}

    # Claude
    providers['claude'] = {
        "available": bool(os.getenv("ANTHROPIC_API_KEY")),
        "type": "cloud",
        "features": ["element_detection", "iframe_detection", "test_generation", "self_healing", "vision"]
    }

    # Gemini
    try:
        from ai_providers.gemini_provider import gemini_provider
        providers['gemini'] = {
            "available": gemini_provider.is_available(),
            "type": "cloud",
            "model": gemini_provider.model,
            "features": ["element_detection", "iframe_detection", "test_generation", "self_healing", "vision"]
        }
    except:
        providers['gemini'] = {"available": False, "type": "cloud", "error": "Not configured"}

    # Ollama
    if ollama_provider:
        providers['ollama'] = {
            "available": ollama_provider.is_available(),
            "type": "local",
            "models": ollama_provider.list_models() if ollama_provider.is_available() else [],
            "vision_models": ollama_provider.get_vision_models() if ollama_provider.is_available() else [],
            "features": ["test_generation", "element_detection", "iframe_detection", "self_healing"]
        }
    else:
        providers['ollama'] = {"available": False, "type": "local"}

    return {
        "providers": providers,
        "recommended": "claude" if providers['claude']['available'] else ("gemini" if providers.get('gemini', {}).get('available') else "ollama")
    }

@app.post("/api/ai-providers/analyze")
async def multi_provider_analyze(request: dict):
    """Analyze screenshot using best available AI provider"""
    try:
        from ai_providers.multi_provider_detector import multi_provider_detector

        screenshot = request.get('screenshot')
        test_steps = request.get('testSteps', '')
        preferred_provider = request.get('provider')  # Optional: claude, gemini, ollama

        if not screenshot:
            raise HTTPException(status_code=400, detail="Screenshot is required")

        # Handle base64 screenshot
        import tempfile
        if screenshot.startswith('data:image'):
            header, encoded = screenshot.split(',', 1)
            data = base64.b64decode(encoded)
            with tempfile.NamedTemporaryFile(delete=False, suffix='.png') as f:
                f.write(data)
                screenshot_path = f.name
        else:
            screenshot_path = screenshot

        # Analyze with best available provider
        result = multi_provider_detector.analyze_screenshot(
            screenshot_path,
            test_steps,
            provider=preferred_provider
        )

        # Clean up
        if screenshot.startswith('data:image'):
            os.unlink(screenshot_path)

        return {
            "success": True,
            "provider": result.get('provider', 'unknown'),
            "elements": result.get('elements', []),
            "page_info": result.get('page_info', {}),
            "element_count": len(result.get('elements', [])),
            "available_providers": multi_provider_detector.get_available_providers()
        }

    except HTTPException:
        raise
    except Exception as e:
        print(f"Multi-provider analysis error: {e}")
        raise HTTPException(status_code=500, detail=str(e))

@app.post("/api/ai-providers/generate-locators")
async def generate_self_healing_locators(request: dict):
    """Generate self-healing locators for an element"""
    try:
        from ai_providers.multi_provider_detector import multi_provider_detector

        element_info = request.get('element')
        if not element_info:
            raise HTTPException(status_code=400, detail="Element info is required")

        result = multi_provider_detector.generate_self_healing_locators(element_info)

        return {
            "success": True,
            **result
        }

    except HTTPException:
        raise
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@app.post("/api/ai-providers/detect-iframes")
async def multi_provider_detect_iframes(request: dict):
    """Detect iframes using best available AI provider"""
    try:
        from ai_providers.multi_provider_detector import multi_provider_detector

        screenshot = request.get('screenshot')
        preferred_provider = request.get('provider')

        if not screenshot:
            raise HTTPException(status_code=400, detail="Screenshot is required")

        # Handle base64
        import tempfile
        if screenshot.startswith('data:image'):
            header, encoded = screenshot.split(',', 1)
            data = base64.b64decode(encoded)
            with tempfile.NamedTemporaryFile(delete=False, suffix='.png') as f:
                f.write(data)
                screenshot_path = f.name
        else:
            screenshot_path = screenshot

        result = multi_provider_detector.detect_iframes(screenshot_path, preferred_provider)

        if screenshot.startswith('data:image'):
            os.unlink(screenshot_path)

        return {
            "success": True,
            **result
        }

    except HTTPException:
        raise
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

# ============================================================================
# CLAUDE CHAT INTEGRATION ENDPOINTS
# ============================================================================

# Initialize Claude Chat Service (will be created per-request with API key from frontend)
try:
    from claude_chat_service import ClaudeChatService
    print("✅ Claude Chat Service module loaded")
except Exception as e:
    print(f"⚠️  Claude Chat Service module not available: {e}")
    ClaudeChatService = None

class ChatMessage(BaseModel):
    message: str
    api_key: str  # API key from frontend
    context: Optional[Dict[str, Any]] = None

class CodeFixRequest(BaseModel):
    test_name: str
    test_type: str  # "smoke" or "regression"
    api_key: str  # API key from frontend
    error_message: Optional[str] = None
    file_path: Optional[str] = None

class TestExecutionRequest(BaseModel):
    test_name: str
    test_type: str  # "smoke" or "regression"

@app.post("/api/chat/send")
async def send_chat_message(request: ChatMessage):
    """Send a message to Claude and get intelligent response"""
    if not ClaudeChatService:
        raise HTTPException(status_code=503, detail="Claude Chat Service not available.")

    try:
        # Create a new Claude service instance with the provided API key
        claude_service = ClaudeChatService(api_key=request.api_key)
        response = claude_service.send_message(request.message, request.context)
        return response
    except ValueError as e:
        raise HTTPException(status_code=400, detail=f"Invalid API key: {str(e)}")
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@app.post("/api/chat/analyze-failure")
async def analyze_test_failure(request: CodeFixRequest):
    """Analyze a test failure and provide fix suggestions"""
    if not claude_service:
        raise HTTPException(status_code=503, detail="Claude Chat Service not available")

    try:
        # Determine test folder path based on test type
        test_folder = output_dir / "test_cases" / request.test_type / "test_results" / request.test_name

        # Read log file if available
        log_content = ""
        logs_dir = test_folder / "logs"
        if logs_dir.exists():
            log_files = list(logs_dir.glob("*.html"))
            if log_files:
                log_content = log_files[0].read_text()

        response = claude_service.analyze_test_failure(
            test_name=request.test_name,
            test_type=request.test_type,
            log_content=log_content[:5000]  # First 5000 chars
        )

        return response
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@app.post("/api/chat/fix-code")
async def fix_code_issue(request: CodeFixRequest):
    """Request code fix from Claude"""
    if not claude_service:
        raise HTTPException(status_code=503, detail="Claude Chat Service not available")

    try:
        # Read the test file
        file_path = Path(request.file_path) if request.file_path else None
        if not file_path or not file_path.exists():
            # Try to find the file based on test name
            possible_paths = [
                output_dir / "test_cases" / request.test_type / "test_files" / f"{request.test_name}.cs",
                output_dir / "test_cases" / "GeneratedTests" / f"{request.test_name}.cs"
            ]

            for p in possible_paths:
                if p.exists():
                    file_path = p
                    break

        if not file_path or not file_path.exists():
            raise HTTPException(status_code=404, detail=f"Test file not found for {request.test_name}")

        code_content = file_path.read_text()

        response = claude_service.fix_code_issue(
            test_name=request.test_name,
            test_type=request.test_type,
            code_content=code_content,
            error_message=request.error_message or "Code issue detected"
        )

        # Include file path in response
        response["file_path"] = str(file_path)

        return response
    except HTTPException:
        raise
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@app.post("/api/chat/execute-test")
async def execute_test_from_chat(request: TestExecutionRequest):
    """Execute a specific test case from chat interface"""
    try:
        # Determine test file path based on test type
        test_file_paths = [
            output_dir / "test_cases" / request.test_type / "test_files" / f"{request.test_name}.cs",
            output_dir / "test_cases" / "GeneratedTests" / f"{request.test_name}.cs"
        ]

        test_file = None
        for path in test_file_paths:
            if path.exists():
                test_file = path
                break

        if not test_file:
            raise HTTPException(status_code=404, detail=f"Test file not found: {request.test_name}")

        # Execute the test
        result = await execute_test(ExecuteRequest(testNames=[request.test_name]))

        return result
    except HTTPException:
        raise
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@app.get("/api/chat/history")
async def get_chat_history():
    """Get conversation history"""
    if not claude_service:
        return {"history": []}

    return {"history": claude_service.get_conversation_history()}

@app.post("/api/chat/clear")
async def clear_chat_history():
    """Clear conversation history"""
    if claude_service:
        claude_service.clear_conversation()

    return {"success": True, "message": "Conversation history cleared"}

@app.get("/api/test-cases/by-type")
async def get_test_cases_by_type():
    """Get test cases organized by type using the new structure"""
    try:
        smoke_tests = test_organizer.list_test_files("smoke")
        regression_tests = test_organizer.list_test_files("regression")

        return {
            "smoke_tests": smoke_tests,
            "regression_tests": regression_tests
        }
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@app.get("/api/test-cases/artifacts/{test_type}/{test_name}")
async def get_test_artifacts(test_type: str, test_name: str):
    """Get all artifacts for a specific test"""
    try:
        artifacts = test_organizer.get_test_artifacts(test_name, test_type)
        return artifacts
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@app.get("/api/test-cases/organized")
async def get_organized_test_cases():
    """Get test cases organized by type (smoke/regression) - includes both generated files and executed results

    This endpoint uses the new test organizer and also provides backward compatibility with legacy locations.
    """
    try:
        # Use the new organizer to get tests
        smoke_tests = test_organizer.list_test_files("smoke")
        regression_tests = test_organizer.list_test_files("regression")

        organized = {
            "smoke_tests": smoke_tests,
            "regression_tests": regression_tests
        }

        # LEGACY SUPPORT: Also check old locations for backward compatibility
        project_root = output_dir.parent.parent
        tests_base_dir = project_root / "tests"

        # Track which tests we've already added to avoid duplicates
        smoke_test_names = {t["name"] for t in smoke_tests}
        regression_test_names = {t["name"] for t in regression_tests}

        # Check legacy backend/output/test_cases/GeneratedTests location
        generated_tests_dir = output_dir / "test_cases" / "GeneratedTests"
        legacy_logs_dir = output_dir / "logs"

        test_files = []
        if generated_tests_dir.exists():
            test_files = list(generated_tests_dir.glob("*.cs"))

        # Process each test file from legacy location
        for test_file in test_files:
            # Skip utility files
            if test_file.stem in ['GlobalUsings', 'TestLogger']:
                continue

            # Determine if this is a smoke test or regression test based on naming
            # Regression tests typically start with "Reg" or contain "Regression"
            is_regression = (
                test_file.stem.startswith('Reg') or
                'Regression' in test_file.stem or
                'regression' in test_file.stem
            )
            test_type = "regression_tests" if is_regression else "smoke_tests"

            # Skip if already added from new location
            if any(t["name"] == test_file.stem for t in organized[test_type]):
                continue

            # Count logs from legacy logs directory
            log_count = 0
            if legacy_logs_dir.exists():
                log_pattern = f"{test_file.stem}_Log_*.html"
                log_count = len(list(legacy_logs_dir.glob(log_pattern)))

            # Check for screenshots in multiple locations
            screenshot_count = 0

            # Location 1: Organized by test name in subdirectories
            screenshots_dir = output_dir / "test_cases" / "GeneratedTests" / "bin" / "Debug" / "net8.0" / "screenshots" / test_file.stem
            if screenshots_dir.exists():
                screenshot_count += len(list(screenshots_dir.glob("*.png")))

            # Location 2: Flat screenshots directory with test_name prefix
            flat_screenshots_dir = output_dir / "screenshots"
            if flat_screenshots_dir.exists():
                # Count files that start with test name (e.g., "Academic_*.png")
                pattern = f"{test_file.stem}_*.png"
                screenshot_count += len(list(flat_screenshots_dir.glob(pattern)))

            status = "executed" if (log_count > 0 or screenshot_count > 0) else "generated"

            organized[test_type].append({
                "name": test_file.stem,
                "path": str(test_file),
                "status": status,
                "screenshotCount": screenshot_count,
                "logCount": log_count,
                "reportCount": 0,
                "lastModified": datetime.fromtimestamp(test_file.stat().st_mtime).isoformat()
            })

        # Also check smoke_tests and regression_tests folders for any additional tests
        for test_type in ["smoke_tests", "regression_tests"]:
            test_files_folder = output_dir / "test_cases" / test_type / "test_files"

            if test_files_folder.exists():
                for test_file in test_files_folder.glob("*.cs"):
                    # Skip if already added from GeneratedTests
                    if any(t["name"] == test_file.stem for t in organized[test_type]):
                        continue

                    # Count logs from legacy logs directory
                    log_count = 0
                    if legacy_logs_dir.exists():
                        log_pattern = f"{test_file.stem}_Log_*.html"
                        log_count = len(list(legacy_logs_dir.glob(log_pattern)))

                    status = "executed" if log_count > 0 else "generated"

                    organized[test_type].append({
                        "name": test_file.stem,
                        "path": str(test_file),
                        "status": status,
                        "screenshotCount": 0,
                        "logCount": log_count,
                        "reportCount": 0,
                        "lastModified": datetime.fromtimestamp(test_file.stat().st_mtime).isoformat()
                    })

        # Add orphaned logs (logs without corresponding test files)
        if legacy_logs_dir.exists():
            existing_test_names = set()
            for test_type in ["smoke_tests", "regression_tests"]:
                existing_test_names.update(t["name"] for t in organized[test_type])

            # Get all unique test names from logs
            for log_file in legacy_logs_dir.glob("*_Log_*.html"):
                if log_file.stem.endswith('.backup'):
                    continue

                # Extract test name from log filename (e.g., "Academic_Log_20251215_155159" -> "Academic")
                test_name = log_file.stem.split("_Log_")[0]

                # Skip if already in our test list
                if test_name in existing_test_names:
                    continue

                # Determine if regression or smoke test
                is_regression = test_name.startswith('Reg') or test_name.startswith('reg')
                test_type = "regression_tests" if is_regression else "smoke_tests"

                # Count all logs for this test name
                log_pattern = f"{test_name}_Log_*.html"
                log_count = len([f for f in legacy_logs_dir.glob(log_pattern) if not f.stem.endswith('.backup')])

                # Get the most recent log file timestamp
                log_files = sorted(legacy_logs_dir.glob(log_pattern), key=lambda x: x.stat().st_mtime, reverse=True)
                last_modified = datetime.fromtimestamp(log_files[0].stat().st_mtime).isoformat() if log_files else None

                organized[test_type].append({
                    "name": test_name,
                    "path": "",  # No test file exists
                    "status": "executed",
                    "screenshotCount": 0,
                    "logCount": log_count,
                    "reportCount": 0,
                    "lastModified": last_modified
                })

                existing_test_names.add(test_name)

        # Sort test cases alphabetically by name
        organized["smoke_tests"] = sorted(organized["smoke_tests"], key=lambda x: x["name"].lower())
        organized["regression_tests"] = sorted(organized["regression_tests"], key=lambda x: x["name"].lower())

        return organized
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@app.get("/api/test-cases/content/{test_type}/{test_name}")
async def get_test_case_content(test_type: str, test_name: str):
    """Get the content of a generated test file"""
    try:
        # Try multiple locations for the test file
        possible_locations = [
            output_dir / "test_cases" / "GeneratedTests" / f"{test_name}.cs",
            output_dir / "test_cases" / test_type / "test_files" / f"{test_name}.cs",
        ]

        test_file = None
        for location in possible_locations:
            if location.exists():
                test_file = location
                break

        if not test_file:
            raise HTTPException(status_code=404, detail=f"Test file not found: {test_name}")

        content = test_file.read_text()

        return {
            "name": test_name,
            "type": test_type,
            "content": content,
            "path": str(test_file),
            "size": test_file.stat().st_size,
            "lastModified": datetime.fromtimestamp(test_file.stat().st_mtime).isoformat()
        }
    except FileNotFoundError:
        raise HTTPException(status_code=404, detail=f"Test file not found: {test_name}")
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

if __name__ == "__main__":
    import uvicorn
    import sys

    # Allow port to be specified as command line argument
    port = 8005
    if len(sys.argv) > 1 and sys.argv[1].startswith('--port='):
        port = int(sys.argv[1].split('=')[1])

    print("🚀 Starting AI Testing Suite API Server...")
    print(f"📝 API Documentation: http://localhost:{port}/docs")
    print("🌐 React Frontend: Configure frontend to use this port")
    uvicorn.run(app, host="0.0.0.0", port=port, log_level="info")
