"""
Multi-Provider AI Element Detector
Unified interface for element detection, self-healing locators, and iframe detection
Supports: Claude (Anthropic), Gemini (Google), Ollama (Local)
"""

import os
import base64
import json
from typing import Dict, List, Optional, Tuple
from pathlib import Path
from enum import Enum


class AIProvider(Enum):
    """Supported AI providers"""
    CLAUDE = "claude"
    GEMINI = "gemini"
    OLLAMA = "ollama"


class MultiProviderDetector:
    """
    Multi-provider AI element detector supporting Claude, Gemini, and Ollama

    Features:
    - Element detection from screenshots
    - Self-healing locator generation
    - iFrame detection
    - XPath/CSS generation
    - Test code generation
    """

    def __init__(self, default_provider: str = "claude"):
        """
        Initialize the multi-provider detector

        Args:
            default_provider: Default AI provider to use ("claude", "gemini", "ollama")
        """
        self.default_provider = default_provider
        self._claude_client = None
        self._gemini_provider = None
        self._ollama_provider = None

        # Initialize providers lazily
        self._init_providers()

    def _init_providers(self):
        """Initialize available providers"""
        # Try Claude
        try:
            anthropic_key = os.getenv("ANTHROPIC_API_KEY")
            if anthropic_key:
                import anthropic
                self._claude_client = anthropic.Anthropic(api_key=anthropic_key)
                print("✅ Claude (Anthropic) provider initialized")
        except Exception as e:
            print(f"⚠️ Claude provider not available: {e}")

        # Try Gemini
        try:
            from ai_providers.gemini_provider import gemini_provider
            if gemini_provider.is_available():
                self._gemini_provider = gemini_provider
                print("✅ Gemini (Google) provider initialized")
        except Exception as e:
            print(f"⚠️ Gemini provider not available: {e}")

        # Try Ollama
        try:
            from ai_providers.ollama_provider import ollama_provider
            if ollama_provider.is_available():
                self._ollama_provider = ollama_provider
                print("✅ Ollama (Local) provider initialized")
        except Exception as e:
            print(f"⚠️ Ollama provider not available: {e}")

    def get_available_providers(self) -> List[str]:
        """Get list of available providers"""
        providers = []
        if self._claude_client:
            providers.append("claude")
        if self._gemini_provider and self._gemini_provider.is_available():
            providers.append("gemini")
        if self._ollama_provider and self._ollama_provider.is_available():
            providers.append("ollama")
        return providers

    def is_provider_available(self, provider: str) -> bool:
        """Check if a specific provider is available"""
        return provider.lower() in self.get_available_providers()

    def _encode_image(self, image_path: str) -> Tuple[str, str]:
        """Encode image to base64 and determine mime type"""
        with open(image_path, "rb") as f:
            data = base64.standard_b64encode(f.read()).decode("utf-8")

        ext = Path(image_path).suffix.lower()
        mime_map = {
            '.jpg': 'image/jpeg',
            '.jpeg': 'image/jpeg',
            '.png': 'image/png',
            '.gif': 'image/gif',
            '.webp': 'image/webp'
        }
        return data, mime_map.get(ext, 'image/png')

    def _build_element_detection_prompt(self, test_steps: str = "") -> str:
        """Build comprehensive element detection prompt"""
        context = ""
        if test_steps:
            context = f"Focus on elements needed for these test steps:\n{test_steps}\n\n"

        return f"""{context}Analyze this screenshot and identify ALL interactive UI elements.

Find every element a user could interact with:
- Input fields (text, email, password, number, date, search, tel)
- Buttons (submit, cancel, action buttons, icon buttons)
- Links (navigation, external, anchor links)
- Dropdowns/Select boxes
- Checkboxes and Radio buttons
- Textareas
- File upload inputs
- Sliders and range inputs
- Date/time pickers
- Tabs and accordions
- Modal triggers
- Menu items

For EACH element, provide:
1. **step_number**: Sequential number (1, 2, 3...)
2. **description**: Clear description (e.g., "Username input field", "Submit button")
3. **element_type**: input, button, link, dropdown, checkbox, radio, textarea, file, slider, tab
4. **label**: Visible label text or button text
5. **location**: Position on page (top-left, top-center, top-right, center-left, center, center-right, bottom-left, bottom-center, bottom-right)
6. **attributes**: Object containing visible attributes:
   - type: For inputs (text, email, password, etc.)
   - placeholder: Placeholder text if visible
   - name: Name attribute if visible
   - id: ID if visible
   - value: Current value if any
   - required: true if marked required
   - disabled: true if disabled
   - class: Main CSS classes if visible
7. **locators**: Array of 5-10 locator strategies with priority (1 = best):
   - {{"strategy": "id", "value": "element-id", "priority": 1}}
   - {{"strategy": "name", "value": "element-name", "priority": 2}}
   - {{"strategy": "xpath", "value": "//input[@name='field']", "priority": 3}}
   - {{"strategy": "xpath_text", "value": "//label[contains(text(),'Label')]/following::input[1]", "priority": 4}}
   - {{"strategy": "css", "value": "input[name='field']", "priority": 5}}
   - {{"strategy": "xpath_type", "value": "//input[@type='email']", "priority": 6}}
   - {{"strategy": "xpath_position", "value": "//form//input[1]", "priority": 7}}
   - {{"strategy": "class", "value": "form-control", "priority": 8}}
8. **requires_wait**: true if element loads dynamically/asynchronously
9. **in_iframe**: true if element appears to be inside an iframe
10. **iframe_info**: If in_iframe=true, include {{name, index, xpath}} for switching

CRITICAL DETECTION TASKS:
- **iFrame Detection**: Identify embedded content areas (payment forms, captchas, videos, maps)
- **Self-Healing Locators**: Provide MULTIPLE strategies per element for resilience
- **Dynamic Elements**: Mark elements that load via JavaScript/AJAX
- **Shadow DOM**: Note if elements might be in Shadow DOM
- **Scroll Detection**: Note if scrolling needed to see all elements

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
        "id": "email-input",
        "required": true
      }},
      "locators": [
        {{"strategy": "id", "value": "email-input", "priority": 1}},
        {{"strategy": "name", "value": "email", "priority": 2}},
        {{"strategy": "xpath", "value": "//input[@name='email']", "priority": 3}},
        {{"strategy": "xpath_text", "value": "//label[contains(text(),'Email')]/following::input[1]", "priority": 4}},
        {{"strategy": "css", "value": "#email-input", "priority": 5}},
        {{"strategy": "xpath_type", "value": "//input[@type='email']", "priority": 6}}
      ],
      "requires_wait": false,
      "in_iframe": false,
      "iframe_info": null
    }}
  ],
  "page_info": {{
    "has_iframes": false,
    "iframe_count": 0,
    "iframe_descriptions": [],
    "has_shadow_dom": false,
    "dynamic_content": false,
    "requires_scroll": false,
    "estimated_element_count": 10,
    "page_type": "login_form",
    "detected_frameworks": ["React", "Bootstrap"]
  }}
}}

Be THOROUGH - find AT LEAST 5-20 elements if visible on the page. Don't skip any interactive elements!"""

    def analyze_screenshot(
        self,
        screenshot_path: str,
        test_steps: str = "",
        provider: Optional[str] = None
    ) -> Dict:
        """
        Analyze a screenshot to identify UI elements

        Args:
            screenshot_path: Path to the screenshot file
            test_steps: Optional test steps to focus the analysis
            provider: AI provider to use ("claude", "gemini", "ollama") or None for default

        Returns:
            Dictionary with identified elements and page info
        """
        provider = (provider or self.default_provider).lower()

        if provider == "claude":
            return self._analyze_with_claude(screenshot_path, test_steps)
        elif provider == "gemini":
            return self._analyze_with_gemini(screenshot_path, test_steps)
        elif provider == "ollama":
            return self._analyze_with_ollama(screenshot_path, test_steps)
        else:
            # Try in order: Claude, Gemini, Ollama
            for p in ["claude", "gemini", "ollama"]:
                if self.is_provider_available(p):
                    return self.analyze_screenshot(screenshot_path, test_steps, p)

            return {"error": "No AI provider available", "elements": []}

    def _analyze_with_claude(self, screenshot_path: str, test_steps: str) -> Dict:
        """Analyze screenshot with Claude Vision"""
        if not self._claude_client:
            return {"error": "Claude not configured", "elements": []}

        try:
            image_data, media_type = self._encode_image(screenshot_path)
            prompt = self._build_element_detection_prompt(test_steps)

            message = self._claude_client.messages.create(
                model="claude-sonnet-4-5-20250929",
                max_tokens=8192,
                messages=[{
                    "role": "user",
                    "content": [
                        {
                            "type": "image",
                            "source": {
                                "type": "base64",
                                "media_type": media_type,
                                "data": image_data
                            }
                        },
                        {"type": "text", "text": prompt}
                    ]
                }]
            )

            response_text = message.content[0].text
            result = self._extract_json(response_text)
            result['provider'] = 'claude'
            print(f"✅ Claude found {len(result.get('elements', []))} elements")
            return result

        except Exception as e:
            print(f"❌ Claude analysis error: {e}")
            return {"error": str(e), "elements": [], "provider": "claude"}

    def _analyze_with_gemini(self, screenshot_path: str, test_steps: str) -> Dict:
        """Analyze screenshot with Gemini Vision"""
        if not self._gemini_provider:
            return {"error": "Gemini not configured", "elements": []}

        result = self._gemini_provider.analyze_screenshot(screenshot_path, test_steps)
        result['provider'] = 'gemini'
        return result

    def _analyze_with_ollama(self, screenshot_path: str, test_steps: str) -> Dict:
        """Analyze screenshot with Ollama"""
        if not self._ollama_provider:
            return {"error": "Ollama not running", "elements": []}

        result = self._ollama_provider.analyze_screenshot(screenshot_path, test_steps)
        result['provider'] = 'ollama'
        return result

    def _extract_json(self, text: str) -> Dict:
        """Extract JSON from response text"""
        json_str = text.strip()

        if "```json" in json_str:
            start = json_str.find("```json") + 7
            end = json_str.find("```", start)
            json_str = json_str[start:end].strip()
        elif "```" in json_str:
            start = json_str.find("```") + 3
            end = json_str.find("```", start)
            json_str = json_str[start:end].strip()

        return json.loads(json_str)

    def detect_iframes(
        self,
        screenshot_path: str,
        provider: Optional[str] = None
    ) -> Dict:
        """
        Detect iframes and embedded content in a screenshot

        Args:
            screenshot_path: Path to the screenshot
            provider: AI provider to use

        Returns:
            Dictionary with iframe detection results
        """
        provider = (provider or self.default_provider).lower()

        if provider == "gemini" and self._gemini_provider:
            return self._gemini_provider.detect_iframes(screenshot_path)
        elif provider == "ollama" and self._ollama_provider:
            return self._ollama_provider.detect_iframes(screenshot_path)
        elif provider == "claude" and self._claude_client:
            return self._detect_iframes_with_claude(screenshot_path)
        else:
            # Try any available provider
            for p in ["claude", "gemini", "ollama"]:
                if self.is_provider_available(p):
                    return self.detect_iframes(screenshot_path, p)

            return {"error": "No provider available", "iframes": []}

    def _detect_iframes_with_claude(self, screenshot_path: str) -> Dict:
        """Detect iframes using Claude"""
        try:
            image_data, media_type = self._encode_image(screenshot_path)

            prompt = """Analyze this screenshot specifically for IFRAMES and EMBEDDED CONTENT.

Look for:
1. Payment forms (Stripe, PayPal, Square)
2. Video players (YouTube, Vimeo, custom)
3. Maps (Google Maps, Mapbox, OpenStreetMap)
4. Chat widgets (Intercom, Drift, Zendesk)
5. Captchas (reCAPTCHA, hCaptcha)
6. Social media embeds (Twitter, Facebook, Instagram)
7. Advertisement areas
8. Document viewers (PDF, Office docs)
9. Third-party forms (newsletter, surveys)
10. Authentication widgets (OAuth, SSO)

For each potential iframe, provide:
1. iframe_id: Sequential number
2. description: What the iframe contains
3. location: Position on page
4. estimated_source: Likely source/provider
5. interaction_type: What users can do
6. locators: Ways to switch to this iframe
7. elements_inside: Key elements within the iframe

Return JSON:
{
  "has_iframes": true/false,
  "iframe_count": number,
  "iframes": [
    {
      "iframe_id": 1,
      "description": "Credit card payment form",
      "location": "center",
      "estimated_source": "stripe",
      "interaction_type": "payment input",
      "locators": [
        {"strategy": "index", "value": "0"},
        {"strategy": "name", "value": "stripe-frame"},
        {"strategy": "xpath", "value": "//iframe[contains(@src,'stripe')]"},
        {"strategy": "css", "value": "iframe.stripe-iframe"}
      ],
      "elements_inside": ["card number", "expiry date", "CVC", "submit button"]
    }
  ],
  "recommendations": [
    "Switch to iframe using driver.SwitchTo().Frame() before interacting",
    "Wait for iframe to fully load before switching",
    "Switch back to default content after iframe interaction"
  ]
}"""

            message = self._claude_client.messages.create(
                model="claude-sonnet-4-5-20250929",
                max_tokens=4096,
                messages=[{
                    "role": "user",
                    "content": [
                        {
                            "type": "image",
                            "source": {"type": "base64", "media_type": media_type, "data": image_data}
                        },
                        {"type": "text", "text": prompt}
                    ]
                }]
            )

            response_text = message.content[0].text
            result = self._extract_json(response_text)
            result['provider'] = 'claude'
            return result

        except Exception as e:
            print(f"❌ Claude iframe detection error: {e}")
            return {"error": str(e), "iframes": [], "provider": "claude"}

    def generate_self_healing_locators(
        self,
        element_info: Dict,
        provider: Optional[str] = None
    ) -> Dict:
        """
        Generate robust self-healing locator strategies for an element

        Args:
            element_info: Element information from analysis
            provider: AI provider for additional locator generation

        Returns:
            Dictionary with enhanced locators and C# code
        """
        locators = element_info.get('locators', [])
        description = element_info.get('description', 'element')
        label = element_info.get('label', '')
        element_type = element_info.get('element_type', '')
        attributes = element_info.get('attributes', {})

        # Sort by priority
        locators.sort(key=lambda x: x.get('priority', 999))

        # Enhance locators
        enhanced = self._enhance_locators(locators, label, element_type, attributes)

        # Generate C# code
        csharp_code = self._generate_csharp_self_healing(enhanced, description)

        return {
            "element": description,
            "original_count": len(locators),
            "enhanced_count": len(enhanced),
            "locators": enhanced,
            "csharp_code": csharp_code,
            "recommendations": [
                f"Primary: {enhanced[0]['strategy']}={enhanced[0]['value'][:50]}" if enhanced else "No locators",
                f"{len(enhanced)} fallback strategies available",
                "Use explicit waits before locating elements",
                "Implement retry logic for flaky elements"
            ]
        }

    def _enhance_locators(self, locators: List[Dict], label: str, element_type: str, attributes: Dict) -> List[Dict]:
        """Add additional locator strategies"""
        enhanced = list(locators)
        seen = {(l['strategy'], l['value']) for l in locators}

        additions = []

        # Add ID locator
        if attributes.get('id') and ('id', attributes['id']) not in seen:
            additions.append({"strategy": "id", "value": attributes['id'], "priority": 1})

        # Add name locator
        if attributes.get('name') and ('name', attributes['name']) not in seen:
            additions.append({"strategy": "name", "value": attributes['name'], "priority": 2})

        # Add CSS by ID
        if attributes.get('id'):
            css = f"#{attributes['id']}"
            if ('css', css) not in seen:
                additions.append({"strategy": "css", "value": css, "priority": 3})

        # Add XPath by label text
        if label:
            xpath = f"//label[contains(text(),'{label}')]/following::*[1]"
            if ('xpath_text', xpath) not in seen:
                additions.append({"strategy": "xpath_text", "value": xpath, "priority": 5})

        # Add link text for links
        if element_type == 'link' and label:
            if ('link_text', label) not in seen:
                additions.append({"strategy": "link_text", "value": label, "priority": 3})

        # Add type-based XPath for inputs
        if element_type == 'input' and attributes.get('type'):
            xpath = f"//input[@type='{attributes['type']}']"
            if ('xpath_type', xpath) not in seen:
                additions.append({"strategy": "xpath_type", "value": xpath, "priority": 6})

        # Add placeholder-based XPath
        if attributes.get('placeholder'):
            xpath = f"//*[@placeholder='{attributes['placeholder']}']"
            if ('xpath_placeholder', xpath) not in seen:
                additions.append({"strategy": "xpath_placeholder", "value": xpath, "priority": 7})

        enhanced.extend(additions)
        enhanced.sort(key=lambda x: x.get('priority', 999))

        return enhanced[:10]  # Limit to top 10

    def _generate_csharp_self_healing(self, locators: List[Dict], description: str) -> str:
        """Generate C# self-healing locator code"""
        if not locators:
            return f"// WARNING: No locators for {description}"

        lines = [
            "/// <summary>",
            f"/// Self-healing element finder for: {description}",
            f"/// Tries {len(locators)} locator strategies in priority order",
            "/// </summary>",
            f"public IWebElement Find_{description.replace(' ', '_').replace('-', '_')}()",
            "{",
            "    By[] locators = new By[]",
            "    {"
        ]

        for loc in locators:
            strategy = loc['strategy']
            value = loc['value'].replace('"', '\\"').replace('\n', ' ')

            if strategy == 'id':
                lines.append(f'        By.Id("{value}"),')
            elif strategy == 'name':
                lines.append(f'        By.Name("{value}"),')
            elif strategy in ['xpath', 'xpath_text', 'xpath_type', 'xpath_placeholder', 'xpath_position']:
                lines.append(f'        By.XPath("{value}"),')
            elif strategy == 'css':
                lines.append(f'        By.CssSelector("{value}"),')
            elif strategy == 'link_text':
                lines.append(f'        By.LinkText("{value}"),')
            elif strategy == 'class':
                lines.append(f'        By.ClassName("{value}"),')

        lines.extend([
            "    };",
            "",
            "    foreach (By locator in locators)",
            "    {",
            "        try",
            "        {",
            "            var element = driver.FindElement(locator);",
            "            Console.WriteLine($\"Found using: {locator}\");",
            "            return element;",
            "        }",
            "        catch (NoSuchElementException) { }",
            "    }",
            "",
            f'    throw new NoSuchElementException("Could not find: {description}");',
            "}"
        ])

        return "\n".join(lines)

    def generate_test_code(
        self,
        test_name: str,
        url: str,
        elements_analysis: Dict,
        test_steps: str,
        namespace: str = "AutomatedTests",
        provider: Optional[str] = None
    ) -> str:
        """
        Generate complete C# test code from element analysis

        Args:
            test_name: Name of the test
            url: URL to test
            elements_analysis: Result from analyze_screenshot
            test_steps: Original test steps
            namespace: C# namespace
            provider: AI provider for code generation

        Returns:
            Complete C# Selenium test code
        """
        provider = (provider or self.default_provider).lower()

        if provider == "gemini" and self._gemini_provider:
            return self._gemini_provider.generate_test_code_from_analysis(
                test_name, url, elements_analysis, test_steps, namespace
            )
        elif provider == "ollama" and self._ollama_provider:
            return self._ollama_provider.generate_test_code_from_analysis(
                test_name, url, elements_analysis, test_steps, namespace
            )
        else:
            # Use Claude or fall back to template
            return self._generate_test_code_template(
                test_name, url, elements_analysis, test_steps, namespace
            )

    def _generate_test_code_template(
        self,
        test_name: str,
        url: str,
        elements_analysis: Dict,
        test_steps: str,
        namespace: str
    ) -> str:
        """Generate test code using template"""
        elements = elements_analysis.get('elements', [])
        page_info = elements_analysis.get('page_info', {})
        provider = elements_analysis.get('provider', 'unknown')

        class_name = ''.join(c if c.isalnum() else '_' for c in test_name)
        if class_name[0].isdigit():
            class_name = 'Test_' + class_name

        code = f"""using System;
using System.Threading;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace {namespace}
{{
    /// <summary>
    /// Test: {test_name}
    /// Generated with {provider.upper()} AI element detection
    /// Features: Self-healing locators, iframe handling, screenshots
    /// </summary>
    [TestFixture]
    public class {class_name} : EnhancedTestBase
    {{
        private const string BaseUrl = "{url}";

        [Test]
        public void {class_name}_Test()
        {{
            try
            {{
                // Test Steps: {test_steps[:100]}...
                LogInstruction("Starting test: {test_name}");

                // Navigate to URL
                driver.Navigate().GoToUrl(BaseUrl);
                Thread.Sleep(2000);
                TakeScreenshot("00_PageLoad");
"""

        # Generate steps for each element
        for idx, element in enumerate(elements, 1):
            el_type = element.get('element_type', 'element')
            desc = element.get('description', 'element')
            label = element.get('label', desc)
            locators = element.get('locators', [])
            in_iframe = element.get('in_iframe', False)

            # Build locator array
            by_locators = []
            for loc in sorted(locators, key=lambda x: x.get('priority', 999))[:5]:
                strategy = loc.get('strategy', '')
                value = loc.get('value', '').replace('"', '\\"')

                if strategy == 'id':
                    by_locators.append(f'By.Id("{value}")')
                elif strategy == 'name':
                    by_locators.append(f'By.Name("{value}")')
                elif strategy in ['xpath', 'xpath_text', 'xpath_type']:
                    by_locators.append(f'By.XPath("{value}")')
                elif strategy == 'css':
                    by_locators.append(f'By.CssSelector("{value}")')

            if not by_locators:
                by_locators.append(f'By.XPath("//*[contains(text(),\\"{label}\\")]")')

            locators_code = f"new By[] {{ {', '.join(by_locators)} }}"

            code += f"\n                // Step {idx}: {desc}\n"
            code += f'                LogInstruction("Step {idx}: {desc}");\n'

            if in_iframe:
                code += f"                SwitchToIframeIfNeeded();\n"

            if el_type == 'input':
                attrs = element.get('attributes', {})
                input_type = attrs.get('type', 'text')
                value = 'test@example.com' if input_type == 'email' else 'TestValue123' if input_type == 'password' else 'Test Input'
                code += f'                FillField("{label}", "{value}", {locators_code});\n'
            elif el_type in ['button', 'link']:
                code += f'                ClickElement("{desc}", {locators_code});\n'
            elif el_type == 'dropdown':
                code += f'                SelectDropdownOption("{label}", "Option 1", "{desc}");\n'
            elif el_type == 'checkbox':
                code += f'                ClickElement("{desc}", {locators_code});\n'

            code += f'                TakeScreenshot("{idx:02d}_{desc[:20].replace(" ", "_")}");\n'

            if in_iframe:
                code += f"                driver.SwitchTo().DefaultContent();\n"

        code += f"""
                TakeScreenshot("Final_Result");
                LogInstruction("Test completed successfully");
                Assert.Pass("✅ {test_name} completed successfully");
            }}
            catch (Exception ex)
            {{
                TakeScreenshot("Error_Final");
                LogInstruction($"Test failed: {{ex.Message}}");
                Assert.Fail($"❌ Test failed: {{ex.Message}}");
            }}
        }}
    }}
}}
"""
        return code


# Create global instance
multi_provider_detector = MultiProviderDetector()
