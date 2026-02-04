"""
Gemini AI Provider - Google's Generative AI Integration
Provides element detection, self-healing locators, iframe detection, and test generation
using Google's Gemini API with vision capabilities
"""

import os
import base64
import json
import requests
from typing import Dict, List, Optional
from pathlib import Path


class GeminiProvider:
    """Provider for Google Gemini AI with vision capabilities for element detection"""

    def __init__(self, api_key: Optional[str] = None):
        """
        Initialize Gemini provider

        Args:
            api_key: Google API key (defaults to env var GOOGLE_API_KEY)
        """
        self.api_key = api_key or os.getenv("GOOGLE_API_KEY")
        self.base_url = "https://generativelanguage.googleapis.com/v1beta"
        self.model = "gemini-2.0-flash"  # Using 2.0 flash for faster responses with vision capabilities

    def is_available(self) -> bool:
        """
        Check if Gemini API is configured and accessible

        Returns:
            bool: True if Gemini is available, False otherwise
        """
        if not self.api_key:
            return False

        try:
            # Test with a simple request
            url = f"{self.base_url}/models/{self.model}?key={self.api_key}"
            response = requests.get(url, timeout=5)
            return response.status_code == 200
        except Exception as e:
            print(f"Gemini availability check failed: {e}")
            return False

    def encode_image(self, image_path: str) -> tuple:
        """
        Encode image to base64 and get mime type

        Args:
            image_path: Path to the image file

        Returns:
            Tuple of (base64_data, mime_type)
        """
        with open(image_path, "rb") as image_file:
            image_data = base64.standard_b64encode(image_file.read()).decode("utf-8")

        # Determine mime type
        ext = Path(image_path).suffix.lower()
        mime_map = {
            '.jpg': 'image/jpeg',
            '.jpeg': 'image/jpeg',
            '.png': 'image/png',
            '.gif': 'image/gif',
            '.webp': 'image/webp'
        }
        mime_type = mime_map.get(ext, 'image/png')

        return image_data, mime_type

    def _extract_json_from_response(self, text: str) -> Dict:
        """Extract JSON from response text that may be wrapped in markdown"""
        json_str = text

        # Remove markdown code fences
        if "```json" in text:
            start = text.find("```json") + 7
            end = text.find("```", start)
            json_str = text[start:end].strip()
        elif "```" in text:
            start = text.find("```") + 3
            end = text.find("```", start)
            json_str = text[start:end].strip()

        return json.loads(json_str)

    def analyze_screenshot(self, screenshot_path: str, test_steps: str = "") -> Dict:
        """
        Analyze a screenshot using Gemini Vision to identify UI elements

        Args:
            screenshot_path: Path to the screenshot file
            test_steps: Optional test steps to focus the analysis

        Returns:
            Dictionary with identified elements and their attributes
        """
        if not self.api_key:
            return {"error": "GOOGLE_API_KEY not configured", "elements": []}

        image_data, mime_type = self.encode_image(screenshot_path)

        prompt = self._build_element_detection_prompt(test_steps)

        try:
            url = f"{self.base_url}/models/{self.model}:generateContent?key={self.api_key}"

            payload = {
                "contents": [{
                    "parts": [
                        {
                            "inline_data": {
                                "mime_type": mime_type,
                                "data": image_data
                            }
                        },
                        {
                            "text": prompt
                        }
                    ]
                }],
                "generationConfig": {
                    "temperature": 0.2,
                    "maxOutputTokens": 8192
                }
            }

            response = requests.post(url, json=payload, timeout=60)

            if response.status_code != 200:
                return {
                    "error": f"Gemini API error: {response.status_code} - {response.text}",
                    "elements": []
                }

            result = response.json()
            response_text = result['candidates'][0]['content']['parts'][0]['text']

            # Parse JSON from response
            analysis = self._extract_json_from_response(response_text)
            print(f"✅ Gemini found {len(analysis.get('elements', []))} elements")
            return analysis

        except json.JSONDecodeError as e:
            print(f"❌ Failed to parse Gemini JSON response: {e}")
            return {"error": "Failed to parse response", "elements": [], "raw_response": response_text}
        except Exception as e:
            print(f"❌ Gemini analysis error: {e}")
            return {"error": str(e), "elements": []}

    def analyze_screenshot_comprehensive(self, screenshot_path: str) -> Dict:
        """
        Comprehensively analyze a screenshot to find ALL interactive elements

        Args:
            screenshot_path: Path to the screenshot

        Returns:
            Dictionary with all identified elements
        """
        return self.analyze_screenshot(screenshot_path, test_steps="")

    def _build_element_detection_prompt(self, test_steps: str = "") -> str:
        """Build the prompt for element detection"""

        context = ""
        if test_steps:
            context = f"""Focus on finding elements needed for these test steps:
{test_steps}

"""

        return f"""{context}Analyze this screenshot and identify ALL interactive UI elements visible on the page.

Find every element a user could interact with:
- Input fields (text, email, password, number, date, etc.)
- Buttons (submit, cancel, action buttons)
- Links (navigation, external links)
- Dropdowns/Select boxes
- Checkboxes and Radio buttons
- Textareas and File uploads
- Any other clickable/interactive elements

For EACH element, provide:
1. **step_number**: Sequential number (1, 2, 3, etc.)
2. **description**: Clear description (e.g., "Username input field", "Sign in button")
3. **element_type**: Type (input, button, link, dropdown, checkbox, radio, textarea, file)
4. **label**: Visible label or button text
5. **location**: Position (top-left, center, bottom-right, etc.)
6. **attributes**: Object with type, placeholder, name, id, value, required
7. **locators**: Array of 5-10 locator strategies with priority:
   - {{"strategy": "id", "value": "field-id", "priority": 1}}
   - {{"strategy": "name", "value": "fieldname", "priority": 2}}
   - {{"strategy": "xpath", "value": "//input[@name='fieldname']", "priority": 3}}
   - {{"strategy": "xpath_text", "value": "//label[contains(text(),'Label')]/following::input[1]", "priority": 4}}
   - {{"strategy": "css", "value": "input[name='fieldname']", "priority": 5}}
8. **requires_wait**: true if element loads dynamically
9. **in_iframe**: true if element appears to be in an iframe

IMPORTANT DETECTION TASKS:
- **Iframe Detection**: Look for embedded content areas that might be iframes
- **Self-Healing Locators**: Provide MULTIPLE locator strategies for each element
- **Dynamic Elements**: Identify elements that may load asynchronously
- **Shadow DOM**: Note if elements appear to be in shadow DOM

Return ONLY valid JSON in this exact format:
{{
  "elements": [
    {{
      "step_number": 1,
      "description": "Email address input field",
      "element_type": "input",
      "label": "Email Address",
      "location": "center-left",
      "attributes": {{
        "type": "email",
        "placeholder": "Enter your email",
        "name": "email",
        "required": true
      }},
      "locators": [
        {{"strategy": "name", "value": "email", "priority": 1}},
        {{"strategy": "id", "value": "email-input", "priority": 2}},
        {{"strategy": "xpath", "value": "//input[@name='email']", "priority": 3}},
        {{"strategy": "xpath_text", "value": "//label[contains(text(),'Email')]/following::input[1]", "priority": 4}},
        {{"strategy": "css", "value": "input[name='email']", "priority": 5}},
        {{"strategy": "xpath_type", "value": "//input[@type='email']", "priority": 6}}
      ],
      "requires_wait": false,
      "in_iframe": false
    }}
  ],
  "page_info": {{
    "has_iframes": false,
    "iframe_count": 0,
    "iframe_descriptions": [],
    "has_shadow_dom": false,
    "dynamic_content": false,
    "requires_scroll": false,
    "page_title_guess": "Page Title"
  }}
}}

Be thorough - find AT LEAST 5-15 elements if visible. Don't skip any interactive elements!"""

    def detect_iframes(self, screenshot_path: str) -> Dict:
        """
        Specifically analyze screenshot to detect iframes and embedded content

        Args:
            screenshot_path: Path to the screenshot

        Returns:
            Dictionary with iframe detection results
        """
        if not self.api_key:
            return {"error": "GOOGLE_API_KEY not configured", "iframes": []}

        image_data, mime_type = self.encode_image(screenshot_path)

        prompt = """Analyze this screenshot specifically for IFRAMES and EMBEDDED CONTENT.

Look for:
1. **Embedded content areas** - Content that looks like it's loaded from another source
2. **Payment forms** - Often embedded in iframes for security
3. **Social media widgets** - Embedded tweets, Facebook posts, etc.
4. **Video players** - YouTube, Vimeo, or custom video embeds
5. **Maps** - Google Maps, Mapbox, etc.
6. **Chat widgets** - Customer support chat boxes
7. **Captchas** - reCAPTCHA, hCaptcha, etc.
8. **Advertisement areas** - Banner ads, video ads
9. **Third-party forms** - Newsletter signups, surveys
10. **Document viewers** - PDF viewers, document embeds

For each potential iframe, provide:
1. **iframe_id**: Sequential ID (1, 2, 3)
2. **description**: What the iframe contains
3. **location**: Position on page
4. **estimated_source**: Likely source (payment, social, video, etc.)
5. **interaction_type**: What users can do with it
6. **locators**: Ways to switch to this iframe:
   - By index: frame[0], frame[1]
   - By name/id: if visible
   - By CSS/XPath: based on container

Return JSON:
{
  "has_iframes": true/false,
  "iframe_count": number,
  "iframes": [
    {
      "iframe_id": 1,
      "description": "Payment card entry form",
      "location": "center",
      "estimated_source": "stripe",
      "interaction_type": "credit card input",
      "locators": [
        {"strategy": "index", "value": "0"},
        {"strategy": "name", "value": "payment-frame"},
        {"strategy": "xpath", "value": "//iframe[contains(@src,'stripe')]"}
      ],
      "elements_inside": ["card number", "expiry", "cvv", "submit"]
    }
  ],
  "recommendations": [
    "Switch to iframe before interacting with payment form",
    "Wait for iframe to load completely"
  ]
}"""

        try:
            url = f"{self.base_url}/models/{self.model}:generateContent?key={self.api_key}"

            payload = {
                "contents": [{
                    "parts": [
                        {"inline_data": {"mime_type": mime_type, "data": image_data}},
                        {"text": prompt}
                    ]
                }],
                "generationConfig": {"temperature": 0.2, "maxOutputTokens": 4096}
            }

            response = requests.post(url, json=payload, timeout=60)

            if response.status_code != 200:
                return {"error": f"API error: {response.status_code}", "iframes": []}

            result = response.json()
            response_text = result['candidates'][0]['content']['parts'][0]['text']

            return self._extract_json_from_response(response_text)

        except Exception as e:
            print(f"❌ Iframe detection error: {e}")
            return {"error": str(e), "iframes": []}

    def generate_self_healing_locators(self, element_info: Dict) -> Dict:
        """
        Generate robust self-healing locator strategies for an element

        Args:
            element_info: Element information from analysis

        Returns:
            Dictionary with multiple locator strategies
        """
        locators = element_info.get('locators', [])
        description = element_info.get('description', 'element')
        label = element_info.get('label', '')
        element_type = element_info.get('element_type', '')
        attributes = element_info.get('attributes', {})

        # Sort by priority
        locators.sort(key=lambda x: x.get('priority', 999))

        # Generate C# code for self-healing
        csharp_code = self._generate_csharp_self_healing(locators, description)

        return {
            "element_description": description,
            "locators_by_priority": locators,
            "recommended_primary": locators[0] if locators else None,
            "fallback_count": len(locators) - 1,
            "csharp_code": csharp_code,
            "healing_tips": [
                f"Primary locator: {locators[0]['strategy']}={locators[0]['value']}" if locators else "No locators",
                f"{len(locators)} fallback strategies available",
                "Self-healing will automatically try next strategy on failure"
            ]
        }

    def _generate_csharp_self_healing(self, locators: List[Dict], description: str) -> str:
        """Generate C# self-healing locator code"""
        if not locators:
            return f"// WARNING: No locators found for {description}"

        code_lines = [
            f"// Self-healing locator for: {description}",
            "IWebElement element = null;",
            "string locatorUsed = \"\";",
            "Exception lastException = null;",
            "",
            "// Try each locator strategy in priority order"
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

            if i == 0:
                code_lines.append("try {")
            else:
                code_lines.append("if (element == null) { try {")

            code_lines.append(f"    element = driver.FindElement({by_code});")
            code_lines.append(f'    locatorUsed = "{strategy}: {value[:40]}...";')

            if i == 0:
                code_lines.append("} catch (Exception ex) { lastException = ex; }")
            else:
                code_lines.append("} catch (Exception ex) { lastException = ex; } }")

        code_lines.extend([
            "",
            "if (element == null) {",
            f'    throw new NoSuchElementException($"Could not find element: {description}. Last error: {{lastException?.Message}}");',
            "}",
            "",
            'Console.WriteLine($"Found element using: {locatorUsed}");'
        ])

        return "\n".join(code_lines)

    def generate_test_code(
        self,
        model: str,
        prompt: str,
        test_type: str = "smoke"
    ) -> str:
        """
        Generate C# Selenium test code using Gemini

        Args:
            model: Model name (not used for Gemini, kept for interface compatibility)
            prompt: Test generation prompt
            test_type: Type of test ("smoke" or "regression")

        Returns:
            str: Generated C# test code
        """
        if not self.api_key:
            raise Exception("GOOGLE_API_KEY not configured")

        system_prompt = f"""You are an expert C# Selenium test automation engineer.
Generate a complete, executable C# Selenium WebDriver test case based on the requirements.

IMPORTANT REQUIREMENTS:
1. Generate ONLY C# code - no explanations, no markdown code fences
2. Use NUnit framework with proper attributes [TestFixture], [Test], [SetUp], [TearDown]
3. Include all necessary using statements
4. Create a complete class with Setup, TearDown, and test method
5. Use explicit waits (WebDriverWait) for reliability
6. Add meaningful comments explaining each action
7. Include proper exception handling with try-catch
8. Implement self-healing locators with multiple fallback strategies
9. Generate clean, production-ready code
10. Include screenshot capture on success and failure
11. Inherit from EnhancedTestBase for advanced features

The test should be a {test_type} test with proper assertions and validation.

Generate the test code now:"""

        try:
            url = f"{self.base_url}/models/{self.model}:generateContent?key={self.api_key}"

            payload = {
                "contents": [{
                    "parts": [
                        {"text": system_prompt + "\n\n" + prompt}
                    ]
                }],
                "generationConfig": {
                    "temperature": 0.3,
                    "maxOutputTokens": 4096
                }
            }

            response = requests.post(url, json=payload, timeout=120)

            if response.status_code != 200:
                raise Exception(f"Gemini API error: {response.status_code}")

            result = response.json()
            generated_text = result['candidates'][0]['content']['parts'][0]['text']

            # Clean up code fences if present
            if "```csharp" in generated_text:
                parts = generated_text.split("```csharp")
                if len(parts) > 1:
                    generated_text = parts[1].split("```")[0].strip()
            elif "```" in generated_text:
                parts = generated_text.split("```")
                if len(parts) >= 3:
                    generated_text = parts[1].strip()

            return generated_text

        except Exception as e:
            raise Exception(f"Failed to generate test code with Gemini: {str(e)}")

    def generate_test_code_from_analysis(
        self,
        test_name: str,
        url: str,
        elements_analysis: Dict,
        test_steps: str,
        namespace: str = "AutomatedTests"
    ) -> str:
        """
        Generate complete C# test code using Gemini-analyzed elements

        Args:
            test_name: Name of the test
            url: URL to test
            elements_analysis: Result from analyze_screenshot
            test_steps: Original test steps description
            namespace: C# namespace

        Returns:
            Complete C# test code
        """
        elements = elements_analysis.get('elements', [])
        page_info = elements_analysis.get('page_info', {})

        # Build prompt with element info
        element_descriptions = []
        for el in elements:
            desc = f"- {el.get('description', 'element')}: {el.get('element_type', 'unknown')} "
            desc += f"with {len(el.get('locators', []))} locator strategies"
            element_descriptions.append(desc)

        prompt = f"""Generate a complete C# Selenium test for:

Test Name: {test_name}
URL: {url}
Namespace: {namespace}

Test Steps:
{test_steps}

Detected UI Elements:
{chr(10).join(element_descriptions)}

Page Info:
- Has iframes: {page_info.get('has_iframes', False)}
- Has dynamic content: {page_info.get('dynamic_content', False)}
- Requires scroll: {page_info.get('requires_scroll', False)}

Requirements:
1. Inherit from EnhancedTestBase
2. Use self-healing locators for each element
3. Add screenshot capture after each major step
4. Handle iframes if present
5. Add explicit waits for dynamic content
6. Include proper error handling"""

        return self.generate_test_code(self.model, prompt)


# Create global instance
gemini_provider = GeminiProvider()
