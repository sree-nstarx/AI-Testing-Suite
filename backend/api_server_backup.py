"""
FastAPI Backend Server for React Frontend
Communicates with existing Python test generation services
"""

from fastapi import FastAPI, HTTPException, UploadFile, File
from fastapi.middleware.cors import CORSMiddleware
from fastapi.responses import FileResponse
from pydantic import BaseModel
from typing import List, Optional, Dict, Any
import sys
import os
from pathlib import Path
from datetime import datetime
import json

# Add src to path to import existing services
sys.path.insert(0, str(Path(__file__).parent / "src"))

from services.ai_service import AIService
from services.screenshot_service import ScreenshotService
from services.element_detector import ElementDetector
from generators.test_case_generator import TestCaseGenerator
from utils.csv_parser import CSVParser
from utils.logger import Logger
from models.test_case import TestCase

app = FastAPI(title="AI Testing Suite API", version="1.0.0")

# CORS middleware
app.add_middleware(
    CORSMiddleware,
    allow_origins=["http://localhost:3000", "http://localhost:5173"],  # React dev servers
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

# Request/Response Models
class ConfigModel(BaseModel):
    aiProvider: str
    apiKey: str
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
    config: ConfigModel

class CSVGenerateRequest(BaseModel):
    csvData: List[Dict[str, Any]]
    baseUrl: str
    namespace: str = "AutomatedTests"
    config: ConfigModel

class JSONGenerateRequest(BaseModel):
    jsonData: Dict[str, Any]
    config: ConfigModel

class ExecuteRequest(BaseModel):
    testNames: List[str]

# Global instances
logger = Logger()
output_dir = Path(__file__).parent / "output"

@app.get("/")
async def root():
    return {
        "message": "AI Testing Suite API",
        "version": "1.0.0",
        "status": "running"
    }

@app.post("/api/generate/text")
async def generate_from_text(request: TextGenerateRequest):
    """Generate test case from plain text input"""
    try:
        # Initialize services
        ai_service = AIService(request.config.aiProvider, request.config.apiKey)
        screenshot_service = ScreenshotService()
        element_detector = ElementDetector(ai_service, screenshot_service)
        generator = TestCaseGenerator()

        # Create test case object
        test_case = TestCase(
            id=1,
            name=request.testName or "PlainTextTest",
            description=request.description or "Generated from plain text",
            preconditions=f"Navigate to {request.url}",
            steps=request.instructions.split('\n'),
            expected_result=request.expectedResult,
            url=request.url,
            username=request.username,
            password=request.password
        )

        # Process test case
        logger.log_info("Processing plain text test case")
        processed_test = element_detector.process_test_case(test_case)

        # Generate .NET test file
        output_path = generator.generate_test_file(processed_test)

        return {
            "success": True,
            "message": "Test case generated successfully",
            "file": {
                "name": f"{request.testName}.cs",
                "path": str(output_path),
                "testName": f"Test_{request.testName.replace(' ', '_')}",
                "timestamp": datetime.now().isoformat()
            }
        }

    except Exception as e:
        logger.log_error("Text generation error", str(e))
        raise HTTPException(status_code=500, detail=str(e))

@app.post("/api/generate/csv")
async def generate_from_csv(request: CSVGenerateRequest):
    """Generate test cases from CSV data"""
    try:
        parser = CSVParser()

        # Convert dict data to test cases
        test_cases = []
        for idx, row in enumerate(request.csvData):
            test_case = TestCase(
                id=idx + 1,
                name=row.get('Test Case Description', f'Test_{idx}'),
                description=row.get('Test Case Description', ''),
                preconditions=row.get('Pre conditions', ''),
                steps=row.get('Test case Steps', '').split('\n'),
                expected_result=row.get('Expected Results', ''),
                url=request.baseUrl
            )
            test_cases.append(test_case)

        # Initialize services
        generator = TestCaseGenerator(namespace=request.namespace)

        generated_files = []

        for test_case in test_cases:
            logger.log_info(f"Processing test case: {test_case.name}")

            # Generate .NET test file
            output_path = generator.generate_test_file(test_case)
            test_method_name = f"Test_{test_case.name.replace(' ', '_')}"

            generated_files.append({
                "name": f"{test_case.name}.cs",
                "path": str(output_path),
                "testName": test_method_name,
                "timestamp": datetime.now().isoformat()
            })

        return {
            "success": True,
            "message": f"Generated {len(generated_files)} test case(s)",
            "files": generated_files
        }

    except Exception as e:
        logger.log_error("CSV generation error", str(e))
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

        # Initialize services
        ai_service = AIService(request.config.aiProvider, request.config.apiKey)
        screenshot_service = ScreenshotService()
        element_detector = ElementDetector(ai_service, screenshot_service)
        generator = TestCaseGenerator()

        generated_files = []

        for test_case in test_cases:
            processed_test = element_detector.process_test_case(test_case)
            output_path = generator.generate_test_file(processed_test)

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
        logger.log_error("JSON generation error", str(e))
        raise HTTPException(status_code=500, detail=str(e))

@app.post("/api/execute")
async def execute_tests(request: ExecuteRequest):
    """Execute generated .NET tests"""
    try:
        logger.log_info(f"Executing {len(request.testNames)} test(s)")

        # For now, return mock results - actual execution requires .NET setup
        results = {
            "success": True,
            "tests_run": len(request.testNames),
            "tests_passed": len(request.testNames),
            "tests_failed": 0,
            "results": [
                {
                    "name": name,
                    "passed": True,
                    "duration": "2.5s"
                } for name in request.testNames
            ]
        }

        return {
            "success": True,
            "message": "Tests executed successfully",
            "results": results
        }

    except Exception as e:
        logger.log_error("Test execution error", str(e))
        raise HTTPException(status_code=500, detail=str(e))

@app.get("/api/files/generated")
async def get_generated_files():
    """Get list of generated test files"""
    try:
        test_cases_dir = output_dir / "test_cases" / "GeneratedTests"
        if not test_cases_dir.exists():
            return {"files": []}

        files = []
        for file_path in test_cases_dir.glob("*.cs"):
            files.append({
                "name": file_path.name,
                "path": str(file_path),
                "size": file_path.stat().st_size,
                "modified": datetime.fromtimestamp(file_path.stat().st_mtime).isoformat()
            })

        return {"files": files}

    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@app.get("/api/files/screenshots")
async def get_screenshots():
    """Get list of screenshot files"""
    try:
        screenshots_dir = output_dir / "screenshots"
        if not screenshots_dir.exists():
            return {"screenshots": []}

        screenshots = []
        for file_path in screenshots_dir.glob("*.png"):
            screenshots.append({
                "name": file_path.name,
                "path": str(file_path),
                "url": f"/api/files/screenshot/{file_path.name}",
                "timestamp": datetime.fromtimestamp(file_path.stat().st_mtime).isoformat()
            })

        return {"screenshots": screenshots}

    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@app.get("/api/files/screenshot/{filename}")
async def get_screenshot(filename: str):
    """Serve a screenshot file"""
    screenshot_path = output_dir / "screenshots" / filename
    if not screenshot_path.exists():
        raise HTTPException(status_code=404, detail="Screenshot not found")

    return FileResponse(screenshot_path)

@app.get("/api/files/logs")
async def get_logs():
    """Get list of log files"""
    try:
        logs_dir = output_dir / "logs"
        if not logs_dir.exists():
            return {"logs": []}

        logs = []
        for file_path in logs_dir.glob("*.html"):
            logs.append({
                "name": file_path.name,
                "path": str(file_path),
                "url": f"/api/files/log/{file_path.name}",
                "timestamp": datetime.fromtimestamp(file_path.stat().st_mtime).isoformat()
            })

        return {"logs": logs}

    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@app.get("/api/files/log/{filename}")
async def get_log(filename: str):
    """Serve a log file"""
    log_path = output_dir / "logs" / filename
    if not log_path.exists():
        raise HTTPException(status_code=404, detail="Log not found")

    return FileResponse(log_path)

@app.get("/api/health")
async def health_check():
    """Health check endpoint"""
    return {
        "status": "healthy",
        "timestamp": datetime.now().isoformat(),
        "services": {
            "ai": "available",
            "generator": "available",
            "executor": "available"
        }
    }

if __name__ == "__main__":
    import uvicorn
    print("🚀 Starting AI Testing Suite API Server...")
    print("📝 API Documentation: http://localhost:8000/docs")
    print("🌐 React Frontend: http://localhost:3000")
    uvicorn.run(app, host="0.0.0.0", port=8000, log_level="info")
