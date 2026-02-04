"""
Ollama Provider - Local LLM Integration
Provides interface to Ollama running locally on port 11434
Includes: Element Detection, Self-Healing Locators, iFrame Detection, XPath Generation
"""

import requests
import json
import base64
from typing import List, Dict, Optional
from pathlib import Path


class OllamaProvider:
    """Provider for Ollama local LLM"""

    def __init__(self, base_url: str = "http://localhost:11434"):
        """
        Initialize Ollama provider

        Args:
            base_url: Ollama server URL (default: http://localhost:11434)
        """
        self.base_url = base_url
        self.api_url = f"{base_url}/api"

    def is_available(self) -> bool:
        """
        Check if Ollama is running and accessible

        Returns:
            bool: True if Ollama is available, False otherwise
        """
        try:
            response = requests.get(f"{self.api_url}/tags", timeout=2)
            return response.status_code == 200
        except (requests.exceptions.ConnectionError, requests.exceptions.Timeout):
            return False
        except Exception as e:
            print(f"Error checking Ollama availability: {e}")
            return False

    def list_models(self) -> List[str]:
        """
        List all available models in Ollama

        Returns:
            List[str]: List of model names
        """
        try:
            response = requests.get(f"{self.api_url}/tags", timeout=5)
            if response.status_code == 200:
                data = response.json()
                models = data.get("models", [])
                return [model.get("name", "") for model in models]
            return []
        except Exception as e:
            print(f"Error listing Ollama models: {e}")
            return []

    def generate(
        self,
        model: str,
        prompt: str,
        system: Optional[str] = None,
        temperature: float = 0.7,
        max_tokens: int = 2048
    ) -> Dict:
        """
        Generate text using Ollama model

        Args:
            model: Model name (e.g., "qwen2.5-coder:7b")
            prompt: User prompt
            system: System prompt (optional)
            temperature: Sampling temperature
            max_tokens: Maximum tokens to generate

        Returns:
            Dict with response and metadata
        """
        try:
            payload = {
                "model": model,
                "prompt": prompt,
                "stream": False,
                "options": {
                    "temperature": temperature,
                    "num_predict": max_tokens
                }
            }

            if system:
                payload["system"] = system

            response = requests.post(
                f"{self.api_url}/generate",
                json=payload,
                timeout=300  # 5 minutes for generation (Ollama can be slow)
            )

            if response.status_code == 200:
                data = response.json()
                return {
                    "success": True,
                    "response": data.get("response", ""),
                    "model": data.get("model", model),
                    "done": data.get("done", False),
                    "total_duration": data.get("total_duration", 0),
                    "eval_count": data.get("eval_count", 0)
                }
            else:
                return {
                    "success": False,
                    "error": f"HTTP {response.status_code}: {response.text}"
                }

        except requests.exceptions.Timeout:
            return {
                "success": False,
                "error": "Request timeout - generation took too long"
            }
        except Exception as e:
            return {
                "success": False,
                "error": str(e)
            }

    def pull_model(self, model: str) -> Dict:
        """
        Pull (download) a model from Ollama library

        Args:
            model: Model name to pull (e.g., "qwen2.5-coder:7b")

        Returns:
            Dict with success status
        """
        try:
            response = requests.post(
                f"{self.api_url}/pull",
                json={"name": model},
                timeout=600  # 10 minutes for download
            )

            if response.status_code == 200:
                return {
                    "success": True,
                    "message": f"Model {model} pulled successfully"
                }
            else:
                return {
                    "success": False,
                    "error": f"HTTP {response.status_code}: {response.text}"
                }

        except Exception as e:
            return {
                "success": False,
                "error": str(e)
            }

    def get_model_info(self, model: str) -> Dict:
        """
        Get information about a specific model

        Args:
            model: Model name

        Returns:
            Dict with model information
        """
        try:
            response = requests.post(
                f"{self.api_url}/show",
                json={"name": model},
                timeout=5
            )

            if response.status_code == 200:
                return response.json()
            else:
                return {
                    "success": False,
                    "error": f"HTTP {response.status_code}"
                }

        except Exception as e:
            return {
                "success": False,
                "error": str(e)
            }

    def generate_test_code(
        self,
        model: str,
        prompt: str,
        test_type: str = "smoke"
    ) -> str:
        """
        Generate C# Selenium test code using Ollama

        Args:
            model: Model name (e.g., "qwen2.5-coder:3b")
            prompt: Test generation prompt with instructions
            test_type: Type of test ("smoke" or "regression")

        Returns:
            str: Generated C# test code
        """
        system_prompt = f"""You are an expert C# Selenium test automation engineer.
Generate a complete, executable C# Selenium WebDriver test case based on the user's requirements.

IMPORTANT REQUIREMENTS:
1. Generate ONLY C# code - no explanations, no markdown, no code fences
2. Use NUnit framework with proper attributes
3. Include all necessary using statements
4. Create a complete class with Setup, TearDown, and test method
5. Use explicit waits (WebDriverWait) for reliability
6. Add meaningful comments explaining each action
7. Include proper exception handling
8. Use Page Object Model pattern where appropriate
9. Generate clean, production-ready code

The test should be a {test_type} test with proper assertions and validation."""

        try:
            result = self.generate(
                model=model,
                prompt=prompt,
                system=system_prompt,
                temperature=0.3,  # Lower temperature for more deterministic code
                max_tokens=2048   # Reduced to improve speed (was 4096)
            )

            if result.get("success"):
                generated_text = result.get("response", "")

                # Clean up the generated code
                # Remove markdown code fences if present
                if "```csharp" in generated_text:
                    # Extract code from markdown
                    parts = generated_text.split("```csharp")
                    if len(parts) > 1:
                        code_part = parts[1].split("```")[0]
                        generated_text = code_part.strip()
                elif "```" in generated_text:
                    # Generic code fence
                    parts = generated_text.split("```")
                    if len(parts) >= 3:
                        generated_text = parts[1].strip()

                return generated_text
            else:
                error_msg = result.get("error", "Unknown error")
                raise Exception(f"Ollama generation failed: {error_msg}")

        except Exception as e:
            raise Exception(f"Failed to generate test code with Ollama: {str(e)}")

    def _extract_json_from_response(self, text: str) -> Dict:
        """Extract JSON from response that may have markdown formatting"""
        json_str = text.strip()

        # Remove markdown code fences
        if "```json" in json_str:
            start = json_str.find("```json") + 7
            end = json_str.find("```", start)
            json_str = json_str[start:end].strip()
        elif "```" in json_str:
            start = json_str.find("```") + 3
            end = json_str.find("```", start)
            json_str = json_str[start:end].strip()

        return json.loads(json_str)

    def get_vision_models(self) -> List[str]:
        """
        Get list of vision-capable models available in Ollama

        Returns:
            List[str]: List of vision model names
        """
        all_models = self.list_models()
        # Known vision-capable models
        vision_capable = ['llava', 'bakllava', 'moondream', 'llava-llama3', 'llava-phi3']

        vision_models = []
        for model in all_models:
            model_lower = model.lower()
            if any(v in model_lower for v in vision_capable):
                vision_models.append(model)

        return vision_models

    def has_vision_model(self) -> bool:
        """Check if any vision-capable model is available"""
        return len(self.get_vision_models()) > 0

    def analyze_screenshot(
        self,
        screenshot_path: str,
        test_steps: str = "",
        model: Optional[str] = None
    ) -> Dict:
        """
        Analyze a screenshot to identify UI elements using Ollama vision models

        NOTE: Requires a vision-capable model like llava, bakllava, or moondream
        If no vision model is available, falls back to text-based element inference

        Args:
            screenshot_path: Path to the screenshot file
            test_steps: Optional test steps to focus the analysis
            model: Vision model to use (auto-detected if not specified)

        Returns:
            Dictionary with identified elements and their attributes
        """
        # Check for vision models
        vision_models = self.get_vision_models()

        if vision_models and model is None:
            model = vision_models[0]  # Use first available vision model
            print(f"Using vision model: {model}")

        if model and any(v in model.lower() for v in ['llava', 'bakllava', 'moondream']):
            # Use vision-capable model with image
            return self._analyze_with_vision(screenshot_path, test_steps, model)
        else:
            # Fall back to text-based inference
            print("⚠️ No vision model available. Using text-based element inference.")
            return self._analyze_without_vision(test_steps)

    def _analyze_with_vision(self, screenshot_path: str, test_steps: str, model: str) -> Dict:
        """Analyze screenshot with a vision-capable model"""
        try:
            # Encode image to base64
            with open(screenshot_path, "rb") as f:
                image_data = base64.standard_b64encode(f.read()).decode("utf-8")

            prompt = self._build_element_detection_prompt(test_steps)

            # Ollama vision API format
            payload = {
                "model": model,
                "prompt": prompt,
                "images": [image_data],
                "stream": False,
                "options": {
                    "temperature": 0.2,
                    "num_predict": 4096
                }
            }

            response = requests.post(
                f"{self.api_url}/generate",
                json=payload,
                timeout=180  # 3 minutes for vision analysis
            )

            if response.status_code != 200:
                return {"error": f"Ollama API error: {response.status_code}", "elements": []}

            result = response.json()
            response_text = result.get("response", "")

            # Parse JSON from response
            analysis = self._extract_json_from_response(response_text)
            print(f"✅ Ollama vision found {len(analysis.get('elements', []))} elements")
            return analysis

        except json.JSONDecodeError as e:
            print(f"❌ Failed to parse JSON: {e}")
            return {"error": "Failed to parse response", "elements": []}
        except Exception as e:
            print(f"❌ Vision analysis error: {e}")
            return {"error": str(e), "elements": []}

    def _analyze_without_vision(self, test_steps: str) -> Dict:
        """Infer elements from test steps without vision (fallback)"""
        if not test_steps:
            return {
                "elements": [],
                "page_info": {"has_iframes": False, "dynamic_content": False},
                "warning": "No vision model and no test steps provided"
            }

        # Use a coding model to infer elements from test steps
        models = self.list_models()
        model = models[0] if models else "qwen2.5-coder:3b"

        prompt = f"""Based on these test steps, infer what UI elements are needed:

Test Steps:
{test_steps}

Infer the elements that would be needed and generate locator strategies.
Return JSON format:
{{
  "elements": [
    {{
      "step_number": 1,
      "description": "element description",
      "element_type": "input/button/link/dropdown/checkbox",
      "label": "visible label",
      "locators": [
        {{"strategy": "id", "value": "element-id", "priority": 1}},
        {{"strategy": "name", "value": "element-name", "priority": 2}},
        {{"strategy": "xpath", "value": "//element[@attr='value']", "priority": 3}}
      ],
      "requires_wait": false,
      "in_iframe": false
    }}
  ],
  "page_info": {{
    "has_iframes": false,
    "dynamic_content": false
  }}
}}

Return ONLY valid JSON, no explanations."""

        try:
            result = self.generate(model=model, prompt=prompt, temperature=0.2, max_tokens=2048)

            if result.get("success"):
                return self._extract_json_from_response(result.get("response", "{}"))
            else:
                return {"error": result.get("error"), "elements": []}
        except Exception as e:
            return {"error": str(e), "elements": []}

    def _build_element_detection_prompt(self, test_steps: str = "") -> str:
        """Build the prompt for element detection"""
        context = ""
        if test_steps:
            context = f"""Focus on finding elements needed for these test steps:
{test_steps}

"""

        return f"""{context}Analyze this screenshot and identify ALL interactive UI elements.

Find every element a user could interact with:
- Input fields (text, email, password, number, date)
- Buttons (submit, cancel, action buttons)
- Links (navigation, external)
- Dropdowns/Select boxes
- Checkboxes and Radio buttons
- Textareas
- File uploads

For EACH element provide:
1. step_number: Sequential number
2. description: Clear description
3. element_type: input, button, link, dropdown, checkbox, radio, textarea
4. label: Visible label or button text
5. location: Position (top-left, center, bottom-right)
6. attributes: type, placeholder, name, id, required
7. locators: Array of 5+ strategies:
   - {{"strategy": "id", "value": "field-id", "priority": 1}}
   - {{"strategy": "name", "value": "fieldname", "priority": 2}}
   - {{"strategy": "xpath", "value": "//input[@name='field']", "priority": 3}}
   - {{"strategy": "css", "value": "input[name='field']", "priority": 4}}
8. requires_wait: true if loads dynamically
9. in_iframe: true if in iframe

Return ONLY valid JSON:
{{
  "elements": [
    {{
      "step_number": 1,
      "description": "Email input field",
      "element_type": "input",
      "label": "Email",
      "location": "center",
      "attributes": {{"type": "email", "name": "email", "required": true}},
      "locators": [
        {{"strategy": "name", "value": "email", "priority": 1}},
        {{"strategy": "xpath", "value": "//input[@name='email']", "priority": 2}},
        {{"strategy": "css", "value": "input[name='email']", "priority": 3}}
      ],
      "requires_wait": false,
      "in_iframe": false
    }}
  ],
  "page_info": {{
    "has_iframes": false,
    "iframe_count": 0,
    "dynamic_content": false,
    "requires_scroll": false
  }}
}}"""

    def analyze_screenshot_comprehensive(self, screenshot_path: str, model: Optional[str] = None) -> Dict:
        """Comprehensively analyze screenshot for all elements"""
        return self.analyze_screenshot(screenshot_path, test_steps="", model=model)

    def detect_iframes(self, screenshot_path: str, model: Optional[str] = None) -> Dict:
        """
        Detect iframes and embedded content in a screenshot

        Args:
            screenshot_path: Path to screenshot
            model: Vision model to use

        Returns:
            Dictionary with iframe detection results
        """
        vision_models = self.get_vision_models()

        if not vision_models:
            return self._detect_iframes_from_context()

        model = model or vision_models[0]

        try:
            with open(screenshot_path, "rb") as f:
                image_data = base64.standard_b64encode(f.read()).decode("utf-8")

            prompt = """Analyze this screenshot for IFRAMES and EMBEDDED CONTENT.

Look for:
1. Payment forms (Stripe, PayPal)
2. Video players (YouTube, Vimeo)
3. Maps (Google Maps)
4. Chat widgets
5. Captchas (reCAPTCHA)
6. Social media embeds
7. Advertisement areas
8. Document viewers

For each iframe found, provide:
- iframe_id: Sequential number
- description: What it contains
- location: Position on page
- estimated_source: Likely source
- locators: Ways to switch to iframe

Return JSON:
{
  "has_iframes": true/false,
  "iframe_count": number,
  "iframes": [
    {
      "iframe_id": 1,
      "description": "Payment form",
      "location": "center",
      "estimated_source": "stripe",
      "locators": [
        {"strategy": "index", "value": "0"},
        {"strategy": "xpath", "value": "//iframe[contains(@src,'stripe')]"}
      ]
    }
  ],
  "recommendations": ["Switch to iframe before interacting"]
}"""

            payload = {
                "model": model,
                "prompt": prompt,
                "images": [image_data],
                "stream": False,
                "options": {"temperature": 0.2, "num_predict": 2048}
            }

            response = requests.post(f"{self.api_url}/generate", json=payload, timeout=120)

            if response.status_code == 200:
                result = response.json()
                return self._extract_json_from_response(result.get("response", "{}"))
            else:
                return {"error": f"API error: {response.status_code}", "iframes": []}

        except Exception as e:
            print(f"❌ Iframe detection error: {e}")
            return {"error": str(e), "iframes": []}

    def _detect_iframes_from_context(self) -> Dict:
        """Fallback iframe detection when no vision model available"""
        return {
            "has_iframes": False,
            "iframe_count": 0,
            "iframes": [],
            "warning": "No vision model available. Manual iframe detection recommended.",
            "recommendations": [
                "Use browser DevTools to inspect for iframes",
                "Check for <iframe> tags in page source",
                "Look for payment forms, video embeds, captchas"
            ]
        }

    def generate_self_healing_locators(self, element_info: Dict) -> Dict:
        """
        Generate robust self-healing locator strategies

        Args:
            element_info: Element information with existing locators

        Returns:
            Dictionary with enhanced locator strategies and C# code
        """
        locators = element_info.get('locators', [])
        description = element_info.get('description', 'element')
        label = element_info.get('label', '')
        element_type = element_info.get('element_type', '')
        attributes = element_info.get('attributes', {})

        # Sort by priority
        locators.sort(key=lambda x: x.get('priority', 999))

        # Generate additional locators if needed
        enhanced_locators = self._enhance_locators(locators, label, element_type, attributes)

        # Generate C# code
        csharp_code = self._generate_csharp_self_healing(enhanced_locators, description)

        return {
            "element_description": description,
            "original_locators": locators,
            "enhanced_locators": enhanced_locators,
            "locator_count": len(enhanced_locators),
            "csharp_code": csharp_code,
            "healing_capabilities": [
                "Automatic fallback on element not found",
                f"{len(enhanced_locators)} locator strategies",
                "Logs which strategy succeeded",
                "Throws descriptive error if all fail"
            ]
        }

    def _enhance_locators(self, locators: List[Dict], label: str, element_type: str, attributes: Dict) -> List[Dict]:
        """Enhance existing locators with additional strategies"""
        enhanced = list(locators)
        existing_strategies = {(l['strategy'], l['value']) for l in locators}

        # Add locators based on attributes
        if attributes.get('id') and ('id', attributes['id']) not in existing_strategies:
            enhanced.append({"strategy": "id", "value": attributes['id'], "priority": 1})

        if attributes.get('name') and ('name', attributes['name']) not in existing_strategies:
            enhanced.append({"strategy": "name", "value": attributes['name'], "priority": 2})

        if label:
            # Add text-based XPath
            xpath_text = f"//label[contains(text(),'{label}')]/following::*[1]"
            if ('xpath_text', xpath_text) not in existing_strategies:
                enhanced.append({"strategy": "xpath_text", "value": xpath_text, "priority": 5})

            # Add link text for links
            if element_type == 'link':
                enhanced.append({"strategy": "link_text", "value": label, "priority": 3})

        # Add type-based XPath for inputs
        if element_type == 'input' and attributes.get('type'):
            input_type = attributes['type']
            xpath_type = f"//input[@type='{input_type}']"
            enhanced.append({"strategy": "xpath_type", "value": xpath_type, "priority": 6})

        # Sort by priority
        enhanced.sort(key=lambda x: x.get('priority', 999))

        return enhanced

    def _generate_csharp_self_healing(self, locators: List[Dict], description: str) -> str:
        """Generate C# self-healing locator code"""
        if not locators:
            return f"// WARNING: No locators found for {description}"

        code_lines = [
            f"/// <summary>",
            f"/// Self-healing locator for: {description}",
            f"/// Automatically tries {len(locators)} strategies until one succeeds",
            f"/// </summary>",
            "private IWebElement FindElement_SelfHealing()",
            "{",
            "    IWebElement element = null;",
            "    string locatorUsed = \"\";",
            "    Exception lastException = null;",
            ""
        ]

        for i, loc in enumerate(locators):
            strategy = loc.get('strategy', '')
            value = loc.get('value', '').replace('"', '\\"').replace('\n', ' ')

            by_code = ""
            if strategy == 'id':
                by_code = f'By.Id("{value}")'
            elif strategy == 'name':
                by_code = f'By.Name("{value}")'
            elif strategy in ['xpath', 'xpath_text', 'xpath_type', 'xpath_position']:
                by_code = f'By.XPath("{value}")'
            elif strategy == 'css':
                by_code = f'By.CssSelector("{value}")'
            elif strategy == 'link_text':
                by_code = f'By.LinkText("{value}")'
            elif strategy == 'class':
                by_code = f'By.ClassName("{value}")'
            else:
                continue

            code_lines.append(f"    // Strategy {i+1}: {strategy}")
            code_lines.append(f"    if (element == null)")
            code_lines.append(f"    {{")
            code_lines.append(f"        try")
            code_lines.append(f"        {{")
            code_lines.append(f"            element = driver.FindElement({by_code});")
            code_lines.append(f'            locatorUsed = "{strategy}";')
            code_lines.append(f"        }}")
            code_lines.append(f"        catch (Exception ex) {{ lastException = ex; }}")
            code_lines.append(f"    }}")
            code_lines.append("")

        code_lines.extend([
            "    if (element == null)",
            "    {",
            f'        throw new NoSuchElementException($"Self-healing failed for: {description}. Last error: {{lastException?.Message}}");',
            "    }",
            "",
            '    Console.WriteLine($"✅ Found element using: {locatorUsed}");',
            "    return element;",
            "}"
        ])

        return "\n".join(code_lines)

    def generate_test_code_from_analysis(
        self,
        test_name: str,
        url: str,
        elements_analysis: Dict,
        test_steps: str,
        namespace: str = "AutomatedTests"
    ) -> str:
        """
        Generate complete C# test code from element analysis

        Args:
            test_name: Name of the test
            url: URL to test
            elements_analysis: Result from analyze_screenshot
            test_steps: Original test steps
            namespace: C# namespace

        Returns:
            Complete C# test code
        """
        elements = elements_analysis.get('elements', [])
        page_info = elements_analysis.get('page_info', {})

        # Build element descriptions for prompt
        element_descriptions = []
        for el in elements:
            desc = f"- {el.get('description', 'element')}: {el.get('element_type', 'unknown')}"
            if el.get('locators'):
                desc += f" (locators: {', '.join([l['strategy'] for l in el['locators'][:3]])})"
            element_descriptions.append(desc)

        prompt = f"""Generate a complete C# NUnit Selenium test case.

Test Name: {test_name}
URL: {url}
Namespace: {namespace}

Test Steps:
{test_steps}

UI Elements Found:
{chr(10).join(element_descriptions) if element_descriptions else 'No specific elements detected'}

Page Information:
- Has iframes: {page_info.get('has_iframes', False)}
- Dynamic content: {page_info.get('dynamic_content', False)}
- Requires scroll: {page_info.get('requires_scroll', False)}

Requirements:
1. Inherit from EnhancedTestBase
2. Include using statements: System, NUnit.Framework, OpenQA.Selenium
3. Use self-healing locators with multiple fallback strategies
4. Add screenshot capture after each step using TakeScreenshot()
5. Handle iframes with SwitchToIframeIfNeeded() if needed
6. Add explicit waits for dynamic content
7. Include try-catch with error screenshot
8. Use FillField(), ClickElement(), SelectDropdownOption() helper methods

Generate the complete C# test class now."""

        # Use available model
        models = self.list_models()
        model = models[0] if models else "qwen2.5-coder:3b"

        return self.generate_test_code(model, prompt)


# Create global instance
ollama_provider = OllamaProvider()
