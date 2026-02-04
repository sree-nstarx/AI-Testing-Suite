"""
Claude Chat Service - Handles AI-powered code fixing and test case management
Integrates with Claude API for intelligent test failure analysis and code corrections
"""

import os
import anthropic
from pathlib import Path
from typing import Dict, List, Optional, Any
import subprocess
import json
from datetime import datetime

class ClaudeChatService:
    """Service for interacting with Claude API to fix code and manage tests"""

    def __init__(self, api_key: Optional[str] = None):
        """
        Initialize Claude Chat Service

        Args:
            api_key: Anthropic API key (defaults to ANTHROPIC_API_KEY env var)
        """
        self.api_key = api_key or os.getenv("ANTHROPIC_API_KEY")
        if not self.api_key:
            raise ValueError("Anthropic API key is required. Set ANTHROPIC_API_KEY environment variable.")

        self.client = anthropic.Anthropic(api_key=self.api_key)
        self.conversation_history: List[Dict[str, Any]] = []
        self.project_root = Path(__file__).parent

    def send_message(self, message: str, context: Optional[Dict[str, Any]] = None) -> Dict[str, Any]:
        """
        Send a message to Claude and get a response with tool use capabilities

        Args:
            message: User message
            context: Additional context (test failures, code snippets, etc.)

        Returns:
            Dict with response and any actions taken
        """
        # Build the system prompt with context about the testing suite
        system_prompt = self._build_system_prompt(context)

        # Add user message to history
        self.conversation_history.append({
            "role": "user",
            "content": message
        })

        try:
            # Define tools Claude can use
            tools = [
                {
                    "name": "read_file",
                    "description": "Read the contents of a file from the project",
                    "input_schema": {
                        "type": "object",
                        "properties": {
                            "file_path": {
                                "type": "string",
                                "description": "Path to the file to read (relative to project root)"
                            }
                        },
                        "required": ["file_path"]
                    }
                },
                {
                    "name": "write_file",
                    "description": "Write or update a file in the project",
                    "input_schema": {
                        "type": "object",
                        "properties": {
                            "file_path": {
                                "type": "string",
                                "description": "Path to the file to write (relative to project root)"
                            },
                            "content": {
                                "type": "string",
                                "description": "Content to write to the file"
                            }
                        },
                        "required": ["file_path", "content"]
                    }
                },
                {
                    "name": "execute_command",
                    "description": "Execute a shell command (bash, npm, dotnet, etc.)",
                    "input_schema": {
                        "type": "object",
                        "properties": {
                            "command": {
                                "type": "string",
                                "description": "The command to execute"
                            }
                        },
                        "required": ["command"]
                    }
                },
                {
                    "name": "list_files",
                    "description": "List files in a directory",
                    "input_schema": {
                        "type": "object",
                        "properties": {
                            "directory": {
                                "type": "string",
                                "description": "Directory path (relative to project root)"
                            }
                        },
                        "required": ["directory"]
                    }
                }
            ]

            all_tool_results = []
            final_response = ""

            # Agentic loop - allow Claude to use tools iteratively
            max_iterations = 10
            for iteration in range(max_iterations):
                # Call Claude API with tools
                response = self.client.messages.create(
                    model="claude-sonnet-4-5-20250929",
                    max_tokens=8192,  # Increased for complex operations
                    system=system_prompt,
                    tools=tools,
                    messages=self.conversation_history
                )

                # Check if Claude wants to use tools
                if response.stop_reason == "tool_use":
                    # Extract tool uses and text
                    tool_uses = [block for block in response.content if block.type == "tool_use"]
                    text_blocks = [block.text for block in response.content if hasattr(block, "text")]

                    if text_blocks:
                        final_response = "\n".join(text_blocks)

                    # Add assistant's tool use to history
                    self.conversation_history.append({
                        "role": "assistant",
                        "content": response.content
                    })

                    # Execute each tool
                    tool_results = []
                    for tool_use in tool_uses:
                        result = self._execute_tool(tool_use.name, tool_use.input)
                        tool_results.append({
                            "type": "tool_result",
                            "tool_use_id": tool_use.id,
                            "content": json.dumps(result) if isinstance(result, dict) else str(result)
                        })
                        all_tool_results.append({
                            "tool": tool_use.name,
                            "input": tool_use.input,
                            "result": result
                        })

                    # Add tool results to history
                    self.conversation_history.append({
                        "role": "user",
                        "content": tool_results
                    })

                else:
                    # No more tool use, extract final response
                    final_response = response.content[0].text if response.content else ""

                    # Add final response to history
                    self.conversation_history.append({
                        "role": "assistant",
                        "content": final_response
                    })
                    break

            return {
                "success": True,
                "message": final_response,
                "tool_results": all_tool_results,
                "timestamp": datetime.now().isoformat()
            }

        except Exception as e:
            return {
                "success": False,
                "error": str(e),
                "timestamp": datetime.now().isoformat()
            }

    def _execute_tool(self, tool_name: str, tool_input: Dict[str, Any]) -> Any:
        """Execute a tool and return the result"""
        try:
            if tool_name == "read_file":
                file_path = self.project_root / tool_input["file_path"]
                if file_path.exists():
                    content = file_path.read_text()
                    return {"success": True, "content": content, "path": str(file_path)}
                else:
                    return {"success": False, "error": f"File not found: {file_path}"}

            elif tool_name == "write_file":
                file_path = self.project_root / tool_input["file_path"]
                file_path.parent.mkdir(parents=True, exist_ok=True)
                file_path.write_text(tool_input["content"])
                return {"success": True, "message": f"File written: {file_path}"}

            elif tool_name == "execute_command":
                result = subprocess.run(
                    tool_input["command"],
                    shell=True,
                    cwd=self.project_root,
                    capture_output=True,
                    text=True,
                    timeout=300
                )
                return {
                    "success": result.returncode == 0,
                    "stdout": result.stdout,
                    "stderr": result.stderr,
                    "returncode": result.returncode
                }

            elif tool_name == "list_files":
                directory = self.project_root / tool_input["directory"]
                if directory.exists() and directory.is_dir():
                    files = [str(f.relative_to(self.project_root)) for f in directory.iterdir()]
                    return {"success": True, "files": files}
                else:
                    return {"success": False, "error": f"Directory not found: {directory}"}

            else:
                return {"success": False, "error": f"Unknown tool: {tool_name}"}

        except Exception as e:
            return {"success": False, "error": str(e)}

    def _build_system_prompt(self, context: Optional[Dict[str, Any]] = None) -> str:
        """Build system prompt with project context"""
        base_prompt = """You are an expert AI testing engineer assistant integrated into an automated testing suite. You have access to tools to read files, write files, execute commands, and list directories.

Your role:
1. Analyze test failures and identify root causes by reading actual log files
2. Fix code errors by reading the problematic files and writing corrected versions
3. Execute builds and tests to verify fixes
4. Help organize test results and reports
5. Provide guidance on test automation best practices

Project Structure:
- Project root: AItest_Streamlit_Regression_chat/
- Test cases organized in: output/test_cases/smoke_tests/ and output/test_cases/regression_tests/
- Each test type has: test_files/ (generated code) and test_results/ (execution results)
- Test results contain: screenshots/, logs/, and reports/
- Backend API: api_server.py (Python FastAPI)
- Frontend: react-frontend/ (React + Vite)
- Test generation uses Python generators

IMPORTANT - When asked to fix build errors or test failures:
1. Use read_file to examine the actual error logs and source files
2. Use list_files to explore the project structure if needed
3. Use write_file to fix the code
4. Use execute_command to rebuild/retest and verify the fix
5. Report the results with specific details

When executing commands:
- For Python backend: use `python api_server.py` or `pip install <package>`
- For React frontend: use `npm install`, `npm run dev`, `npm run build`
- For file operations: use relative paths from project root

Be proactive and actually fix the issues - don't just suggest what to do."""

        if context:
            base_prompt += "\n\nCurrent Context:\n"
            if "test_name" in context:
                base_prompt += f"- Test Name: {context['test_name']}\n"
            if "test_type" in context:
                base_prompt += f"- Test Type: {context['test_type']}\n"
            if "error_message" in context:
                base_prompt += f"- Error: {context['error_message']}\n"
            if "log_file" in context:
                base_prompt += f"- Log File: {context['log_file']}\n"
            if "code_snippet" in context:
                base_prompt += f"\nCode Snippet:\n```\n{context['code_snippet']}\n```\n"

        return base_prompt

    def _parse_response_for_actions(self, response: str) -> List[Dict[str, Any]]:
        """Parse Claude's response for actionable items"""
        actions = []

        # Check for code fixes (look for code blocks)
        if "```csharp" in response or "```c#" in response:
            actions.append({
                "type": "code_fix",
                "description": "Code fix provided in response"
            })

        # Check for file operations
        if "read the file" in response.lower() or "check the file" in response.lower():
            actions.append({
                "type": "file_read",
                "description": "Need to read file"
            })

        # Check for test execution
        if "run the test" in response.lower() or "execute" in response.lower():
            actions.append({
                "type": "test_execution",
                "description": "Should execute test"
            })

        # Check for build commands
        if "dotnet build" in response.lower() or "compile" in response.lower():
            actions.append({
                "type": "build",
                "description": "Need to build project"
            })

        return actions

    def analyze_test_failure(self, test_name: str, test_type: str, log_content: str) -> Dict[str, Any]:
        """
        Analyze a test failure and provide fix suggestions

        Args:
            test_name: Name of the failed test
            test_type: Type of test (smoke/regression)
            log_content: Content of the test log file

        Returns:
            Analysis results with fix suggestions
        """
        context = {
            "test_name": test_name,
            "test_type": test_type,
            "error_message": self._extract_error_from_log(log_content)
        }

        message = f"""The test '{test_name}' ({test_type}) has failed.

Log excerpt:
{log_content[:2000]}

Please analyze this failure and suggest how to fix it."""

        return self.send_message(message, context)

    def fix_code_issue(self, test_name: str, test_type: str, code_content: str, error_message: str) -> Dict[str, Any]:
        """
        Request code fix from Claude

        Args:
            test_name: Name of test
            test_type: Type of test
            code_content: Current code content
            error_message: Error message from build/test

        Returns:
            Fix suggestions and corrected code
        """
        context = {
            "test_name": test_name,
            "test_type": test_type,
            "error_message": error_message,
            "code_snippet": code_content[:3000]  # First 3000 chars
        }

        message = f"""The test '{test_name}' has a code issue:

Error: {error_message}

Current code:
```csharp
{code_content[:3000]}
```

Please provide the corrected code and explain the fix."""

        return self.send_message(message, context)

    def _extract_error_from_log(self, log_content: str) -> str:
        """Extract error message from log content"""
        # Look for common error patterns
        error_markers = ["Error:", "Exception:", "Failed:", "Assert.Fail"]

        for line in log_content.split("\n"):
            for marker in error_markers:
                if marker in line:
                    return line.strip()

        return "Error details not found in log"

    def get_conversation_history(self) -> List[Dict[str, Any]]:
        """Get the full conversation history"""
        return self.conversation_history

    def clear_conversation(self):
        """Clear conversation history"""
        self.conversation_history = []

    def execute_command(self, command: str, cwd: Optional[Path] = None) -> Dict[str, Any]:
        """
        Execute a shell command and return results

        Args:
            command: Command to execute
            cwd: Working directory

        Returns:
            Command execution results
        """
        try:
            result = subprocess.run(
                command,
                shell=True,
                cwd=cwd or self.project_root,
                capture_output=True,
                text=True,
                timeout=300  # 5 minute timeout
            )

            return {
                "success": result.returncode == 0,
                "stdout": result.stdout,
                "stderr": result.stderr,
                "returncode": result.returncode
            }
        except subprocess.TimeoutExpired:
            return {
                "success": False,
                "error": "Command timed out after 5 minutes"
            }
        except Exception as e:
            return {
                "success": False,
                "error": str(e)
            }

    def read_file(self, file_path: Path) -> Optional[str]:
        """Read file content"""
        try:
            return file_path.read_text()
        except Exception as e:
            return None

    def write_file(self, file_path: Path, content: str) -> bool:
        """Write content to file"""
        try:
            file_path.parent.mkdir(parents=True, exist_ok=True)
            file_path.write_text(content)
            return True
        except Exception as e:
            return False
