"""
AI-Powered Element Detector
Uses Claude API to analyze screenshots and identify UI elements for test automation
"""

import os
import base64
from typing import Dict, List, Optional, Tuple
from pathlib import Path
import json
import anthropic


class AIElementDetector:
    """Detects and identifies UI elements from screenshots using Claude Vision API"""

    def __init__(self, api_key: Optional[str] = None):
        """
        Initialize the AI element detector

        Args:
            api_key: Anthropic API key (defaults to env var ANTHROPIC_API_KEY)
        """
        self.api_key = api_key or os.getenv("ANTHROPIC_API_KEY")
        if not self.api_key:
            raise ValueError("ANTHROPIC_API_KEY not found in environment variables")

        self.client = anthropic.Anthropic(api_key=self.api_key)

    def encode_image(self, image_path: str) -> str:
        """Encode image to base64"""
        with open(image_path, "rb") as image_file:
            return base64.standard_b64encode(image_file.read()).decode("utf-8")

    def analyze_screenshot_comprehensive(self, screenshot_path: str) -> Dict:
        """
        Comprehensively analyze a screenshot and identify ALL interactive UI elements
        This is used when we don't have predefined test steps

        Args:
            screenshot_path: Path to the screenshot

        Returns:
            Dictionary with all identified elements and their attributes
        """
        # Encode the image
        image_data = self.encode_image(screenshot_path)

        # Determine media type
        image_ext = Path(screenshot_path).suffix.lower()
        media_type_map = {
            '.jpg': 'image/jpeg',
            '.jpeg': 'image/jpeg',
            '.png': 'image/png',
            '.gif': 'image/gif',
            '.webp': 'image/webp'
        }
        media_type = media_type_map.get(image_ext, 'image/png')

        prompt = """Analyze this screenshot and identify ALL interactive UI elements visible on the page.

I need you to find every element that a user could interact with, including:
- Input fields (text, email, password, number, date, etc.)
- Buttons (submit, cancel, action buttons)
- Links (navigation, external links)
- Dropdowns/Select boxes
- Checkboxes
- Radio buttons
- Textareas
- File upload fields
- Any other interactive elements

For EACH element you find, provide:
1. **step_number**: Sequential number (1, 2, 3, etc.)
2. **description**: Clear description of what this element is for (e.g., "Username input field", "Sign in button")
3. **element_type**: Type of element (input, button, link, dropdown, checkbox, radio, textarea, file)
4. **label**: Visible label text or button text (e.g., "Username", "Sign In", "Remember me")
5. **location**: Position on screen (e.g., "top-left", "center", "bottom-right")
6. **attributes**: Object containing:
   - type: For inputs (text, email, password, etc.)
   - placeholder: If visible
   - name: If visible in the element
   - id: If visible
   - value: Current value if any
   - required: If marked as required
7. **locators**: Array of at least 5-10 different locator strategies:
   - {"strategy": "name", "value": "fieldname", "priority": 1}
   - {"strategy": "id", "value": "field-id", "priority": 2}
   - {"strategy": "xpath", "value": "//input[@name='fieldname']", "priority": 3}
   - {"strategy": "xpath_text", "value": "//label[contains(text(),'Label')]/following::input[1]", "priority": 4}
   - {"strategy": "css", "value": "input[name='fieldname']", "priority": 5}
   - {"strategy": "xpath_position", "value": "//form//input[1]", "priority": 6}
   - And more...

IMPORTANT: Analyze the ENTIRE screenshot thoroughly. Look at:
- Top navigation/header elements
- Main content area elements
- Form fields
- Buttons and links
- Footer elements
- Sidebar elements if present

Return ONLY valid JSON in this EXACT format (no additional text):
{
  "elements": [
    {
      "step_number": 1,
      "description": "Email address input field",
      "element_type": "input",
      "label": "Email Address",
      "location": "center-left",
      "attributes": {
        "type": "email",
        "placeholder": "Enter your email",
        "name": "email",
        "required": true
      },
      "locators": [
        {"strategy": "name", "value": "email", "priority": 1},
        {"strategy": "id", "value": "email-input", "priority": 2},
        {"strategy": "xpath", "value": "//input[@name='email']", "priority": 3},
        {"strategy": "xpath_text", "value": "//label[contains(text(),'Email')]/following::input[1]", "priority": 4},
        {"strategy": "css", "value": "input[name='email']", "priority": 5},
        {"strategy": "xpath_type", "value": "//input[@type='email']", "priority": 6}
      ],
      "requires_wait": false,
      "in_iframe": false
    }
  ],
  "page_info": {
    "has_iframes": false,
    "has_shadow_dom": false,
    "dynamic_content": false,
    "requires_scroll": false
  }
}

Be thorough - I want to see AT LEAST 5-15 elements from this screenshot if there are that many visible. Don't skip any interactive elements!"""

        try:
            # Call Claude API with vision
            message = self.client.messages.create(
                model="claude-sonnet-4-5-20250929",  # Claude Sonnet 4.5
                max_tokens=8192,  # Increased for more elements
                messages=[
                    {
                        "role": "user",
                        "content": [
                            {
                                "type": "image",
                                "source": {
                                    "type": "base64",
                                    "media_type": media_type,
                                    "data": image_data,
                                },
                            },
                            {
                                "type": "text",
                                "text": prompt
                            }
                        ],
                    }
                ],
            )

            # Extract the response text
            response_text = message.content[0].text
            print(f"📝 AI Response (first 500 chars): {response_text[:500]}")

            # Try to extract JSON from the response
            # Sometimes Claude wraps JSON in markdown code blocks
            json_str = response_text
            if "```json" in response_text:
                json_start = response_text.find("```json") + 7
                json_end = response_text.find("```", json_start)
                json_str = response_text[json_start:json_end].strip()
            elif "```" in response_text:
                json_start = response_text.find("```") + 3
                json_end = response_text.find("```", json_start)
                json_str = response_text[json_start:json_end].strip()

            # Parse JSON
            result = json.loads(json_str)

            print(f"✅ Successfully parsed JSON with {len(result.get('elements', []))} elements")
            return result

        except json.JSONDecodeError as e:
            print(f"❌ Failed to parse JSON response: {e}")
            print(f"Raw response: {response_text}")
            return {
                "error": "Failed to parse AI response",
                "raw_response": response_text,
                "elements": []
            }
        except Exception as e:
            print(f"❌ Error analyzing screenshot: {e}")
            import traceback
            print(traceback.format_exc())
            return {
                "error": str(e),
                "elements": []
            }

    def analyze_screenshot(self, screenshot_path: str, test_steps: str) -> Dict:
        """
        Analyze a screenshot and identify UI elements needed for test steps

        Args:
            screenshot_path: Path to the screenshot
            test_steps: Description of test steps to perform

        Returns:
            Dictionary with identified elements and their attributes
        """
        # Encode the image
        image_data = self.encode_image(screenshot_path)

        # Determine media type
        image_ext = Path(screenshot_path).suffix.lower()
        media_type_map = {
            '.jpg': 'image/jpeg',
            '.jpeg': 'image/jpeg',
            '.png': 'image/png',
            '.gif': 'image/gif',
            '.webp': 'image/webp'
        }
        media_type = media_type_map.get(image_ext, 'image/png')

        prompt = f"""Analyze this screenshot and identify all UI elements needed for the following test steps:

{test_steps}

For each element needed in the test steps, provide:
1. **Element Type**: (button, input, dropdown, checkbox, link, etc.)
2. **Label/Text**: Visible text on or near the element
3. **Location**: Approximate position (top-left, center, bottom-right, etc.)
4. **Attributes**: Any visible attributes (placeholder, value, aria-label, etc.)
5. **Suggested Locators**: Provide multiple locator strategies in priority order:
   - ID (if visible)
   - Name attribute
   - XPath using text content
   - XPath using position
   - CSS selector
   - Aria-label or other ARIA attributes

Also identify:
- Any iframes or shadow DOM elements
- Dynamic elements that might need waits
- Elements that appear similar and need careful identification

Return the analysis in JSON format:
{{
  "elements": [
    {{
      "step_number": 1,
      "description": "Username input field",
      "element_type": "input",
      "label": "Username",
      "location": "center-left",
      "attributes": {{
        "type": "text",
        "placeholder": "Enter username",
        "name": "username"
      }},
      "locators": [
        {{"strategy": "name", "value": "username", "priority": 1}},
        {{"strategy": "xpath", "value": "//input[@name='username']", "priority": 2}},
        {{"strategy": "xpath_text", "value": "//label[contains(text(),'Username')]/following::input[1]", "priority": 3}},
        {{"strategy": "css", "value": "input[name='username']", "priority": 4}}
      ],
      "requires_wait": false,
      "in_iframe": false
    }}
  ],
  "page_info": {{
    "has_iframes": false,
    "has_shadow_dom": false,
    "dynamic_content": false,
    "requires_scroll": false
  }}
}}

Be thorough and provide as many fallback locators as possible for reliability."""

        try:
            # Call Claude API with vision
            message = self.client.messages.create(
                model="claude-sonnet-4-5-20250929",  # Claude Sonnet 4.5
                max_tokens=4096,
                messages=[
                    {
                        "role": "user",
                        "content": [
                            {
                                "type": "image",
                                "source": {
                                    "type": "base64",
                                    "media_type": media_type,
                                    "data": image_data,
                                },
                            },
                            {
                                "type": "text",
                                "text": prompt
                            }
                        ],
                    }
                ],
            )

            # Extract the response text
            response_text = message.content[0].text

            # Try to extract JSON from the response
            # Sometimes Claude wraps JSON in markdown code blocks
            if "```json" in response_text:
                json_start = response_text.find("```json") + 7
                json_end = response_text.find("```", json_start)
                json_str = response_text[json_start:json_end].strip()
            elif "```" in response_text:
                json_start = response_text.find("```") + 3
                json_end = response_text.find("```", json_start)
                json_str = response_text[json_start:json_end].strip()
            else:
                json_str = response_text

            # Parse JSON
            result = json.loads(json_str)
            return result

        except json.JSONDecodeError as e:
            print(f"Failed to parse JSON response: {e}")
            print(f"Raw response: {response_text}")
            return {
                "error": "Failed to parse AI response",
                "raw_response": response_text
            }
        except Exception as e:
            print(f"Error analyzing screenshot: {e}")
            return {
                "error": str(e)
            }

    def generate_self_healing_locators(self, element_info: Dict) -> str:
        """
        Generate C# code for self-healing element locators with multiple fallback strategies

        Args:
            element_info: Element information from analyze_screenshot

        Returns:
            C# code string for finding the element with fallbacks
        """
        element_desc = element_info.get('description', 'element')
        locators = element_info.get('locators', [])

        if not locators:
            return f"// WARNING: No locators found for {element_desc}"

        # Sort locators by priority
        locators.sort(key=lambda x: x.get('priority', 999))

        code_lines = [
            f"// Self-healing locator for: {element_desc}",
            "IWebElement element = null;",
            "string locatorUsed = \"\";",
            ""
        ]

        for i, locator in enumerate(locators):
            strategy = locator.get('strategy', '')
            value = locator.get('value', '')

            try_block = "try" if i == 0 else "catch { try"

            if strategy == 'id':
                code_lines.append(f"{try_block} {{")
                code_lines.append(f"    element = driver.FindElement(By.Id(\"{value}\"));")
                code_lines.append(f"    locatorUsed = \"ID: {value}\";")
                code_lines.append("}")
            elif strategy == 'name':
                code_lines.append(f"{try_block} {{")
                code_lines.append(f"    element = driver.FindElement(By.Name(\"{value}\"));")
                code_lines.append(f"    locatorUsed = \"Name: {value}\";")
                code_lines.append("}")
            elif strategy in ['xpath', 'xpath_text']:
                # Escape quotes in XPath
                escaped_value = value.replace('"', '\\"')
                code_lines.append(f"{try_block} {{")
                code_lines.append(f"    element = driver.FindElement(By.XPath(\"{escaped_value}\"));")
                code_lines.append(f"    locatorUsed = \"XPath: {value[:50]}...\";")
                code_lines.append("}")
            elif strategy == 'css':
                code_lines.append(f"{try_block} {{")
                code_lines.append(f"    element = driver.FindElement(By.CssSelector(\"{value}\"));")
                code_lines.append(f"    locatorUsed = \"CSS: {value}\";")
                code_lines.append("}")
            elif strategy == 'link_text':
                code_lines.append(f"{try_block} {{")
                code_lines.append(f"    element = driver.FindElement(By.LinkText(\"{value}\"));")
                code_lines.append(f"    locatorUsed = \"LinkText: {value}\";")
                code_lines.append("}")

        # Close all catch blocks
        code_lines.append("} catch {")
        code_lines.append(f"    throw new NoSuchElementException(\"Could not find element: {element_desc} using any locator strategy\");")
        code_lines.append("}")
        code_lines.append("")
        code_lines.append(f"Console.WriteLine($\"Found element using: {{locatorUsed}}\");")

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
        Generate complete C# test code using AI-analyzed elements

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

        # Build using statements
        using_statements = [
            "using System;",
            "using NUnit.Framework;",
            "using OpenQA.Selenium;",
        ]

        # Build test class - INHERITS FROM EnhancedTestBase
        class_name = ''.join(c if c.isalnum() else '_' for c in test_name)
        if class_name[0].isdigit():
            class_name = 'Test_' + class_name

        code = "\n".join(using_statements) + "\n\n"
        code += f"namespace {namespace}\n{{\n"
        code += "    /// <summary>\n"
        code += f"    /// Test: {test_name}\n"
        code += "    /// Generated with AI-powered element detection\n"
        code += "    /// Inherits all features: Highlighting, Self-Healing, Iframe Detection, Fast Execution\n"
        code += "    /// </summary>\n"
        code += "    [TestFixture]\n"
        code += f"    public class {class_name} : EnhancedTestBase\n"
        code += "    {\n"
        code += f"        private const string BaseUrl = \"{url}\";\n\n"

        # No need for SetUp - EnhancedTestBase handles it
        # SetUp is inherited and automatically configures everything


        # No need for helper methods - EnhancedTestBase has them all built-in:
        # - HighlightElement() - Automatic highlighting with red border
        # - TakeScreenshot() - Organized screenshots with timestamps
        # - FillField() - Smart field filling with React support
        # - SelectDropdownOption() - Click dropdown options
        # - ClickElement() - Click with highlighting
        # - FindElementWithAI() - Self-healing locators
        # - SwitchToIframeIfNeeded() - Automatic iframe handling
        # All inherited automatically!


        # Test method using EnhancedTestBase methods
        code += "        [Test]\n"
        code += f"        public void {class_name}_Test()\n"
        code += "        {\n"
        code += "            try\n"
        code += "            {\n"
        code += "                // Navigate to URL\n"
        code += "                LogInstruction(\"Navigate to application\");\n"
        code += "                driver.Navigate().GoToUrl(BaseUrl);\n"
        code += "                TakeScreenshot(\"01_PageLoad\");\n\n"

        # Generate code for each identified element/step using EnhancedTestBase methods
        for idx, element in enumerate(elements, start=1):
            step_num = element.get('step_number', idx)
            description = element.get('description', '')
            element_type = element.get('element_type', '')
            label = element.get('label', description)

            code += f"                // Step {step_num}: {description}\n"

            # Add interaction based on element type using EnhancedTestBase methods
            if element_type == 'input':
                attributes = element.get('attributes', {})
                input_value = attributes.get('example_value', 'test_value')
                code += f"                FillField(\"{label}\", \"{input_value}\", \"{description}\");\n"
                code += f"                TakeScreenshot(\"{step_num:02d}_{description.replace(' ', '_')[:20]}\");\n"

            elif element_type == 'button' or element_type == 'link':
                # Generate locators from AI analysis
                locators_code = "new[] {\n"
                for loc in element.get('locators', []):
                    strategy = loc.get('strategy', '')
                    value = loc.get('value', '').replace('"', '\\"')
                    if strategy == 'id':
                        locators_code += f"                    By.Id(\"{value}\"),\n"
                    elif strategy == 'name':
                        locators_code += f"                    By.Name(\"{value}\"),\n"
                    elif strategy in ['xpath', 'xpath_text']:
                        locators_code += f"                    By.XPath(\"{value}\"),\n"
                    elif strategy == 'css':
                        locators_code += f"                    By.CssSelector(\"{value}\"),\n"
                locators_code += "                }"

                code += f"                ClickElement(\"{description}\", {locators_code});\n"
                code += f"                TakeScreenshot(\"{step_num:02d}_{description.replace(' ', '_')[:20]}\");\n"

            elif element_type == 'dropdown':
                option_value = element.get('attributes', {}).get('example_value', 'Option 1')
                code += f"                SelectDropdownOption(\"{label}\", \"{option_value}\", \"{description}\");\n"
                code += f"                TakeScreenshot(\"{step_num:02d}_{description.replace(' ', '_')[:20]}\");\n"

            code += "\n"

        code += "                TakeScreenshot(\"Final\");\n"
        code += "                LogInstruction(\"Test completed successfully\");\n"
        code += "                Assert.Pass(\"✅ Test completed successfully with AI-powered features\");\n"
        code += "            }\n"
        code += "            catch (Exception ex)\n"
        code += "            {\n"
        code += "                TakeScreenshot(\"ERROR_Final\");\n"
        code += "                LogInstruction($\"Test failed: {ex.Message}\");\n"
        code += "                Assert.Fail($\"❌ Test failed: {ex.Message}\");\n"
        code += "            }\n"
        code += "        }\n\n"

        # No TearDown needed - EnhancedTestBase handles it with:
        # - Execution time tracking
        # - Final screenshot
        # - HTML report generation
        # - JSON execution data
        # - Instructions file
        # All automatic!

        code += "        // TearDown inherited from EnhancedTestBase\n"
        code += "        // Automatically handles: execution time, reports, cleanup\n"
        code += "    }\n"
        code += "}\n"

        return code

    def generate_input_steps_from_screenshots(
        self,
        test_name: str,
        url: str,
        description: str,
        screenshots_analysis: List[Dict]
    ) -> str:
        """
        Generate human-readable test input steps from multiple screenshot analyses

        Args:
            test_name: Name of the test
            url: URL being tested
            description: Test description
            screenshots_analysis: List of analysis results from multiple screenshots

        Returns:
            Formatted text with test input steps
        """
        steps_text = f"""# Test Input Steps: {test_name}
Generated: {os.popen('date').read().strip()}
URL: {url}

## Description
{description if description else 'Test generated from screenshot analysis'}

## Test Steps

"""

        step_counter = 1
        for idx, analysis in enumerate(screenshots_analysis):
            steps_text += f"### Screenshot {idx + 1} - UI Elements\n\n"

            elements = analysis.get('elements', [])
            if not elements:
                steps_text += "No interactive elements detected in this screenshot.\n\n"
                continue

            for element in elements:
                element_type = element.get('element_type', 'element')
                label = element.get('label', 'Unlabeled')
                description_text = element.get('description', '')
                attributes = element.get('attributes', {})

                steps_text += f"**Step {step_counter}:** "

                if element_type == 'input':
                    placeholder = attributes.get('placeholder', '')
                    field_type = attributes.get('type', 'text')
                    if field_type == 'email':
                        steps_text += f"Enter email address in the '{label}' field"
                    elif field_type == 'password':
                        steps_text += f"Enter password in the '{label}' field"
                    else:
                        steps_text += f"Enter text in the '{label}' field"
                    if placeholder:
                        steps_text += f" (placeholder: '{placeholder}')"
                    steps_text += "\n"
                    steps_text += f"   - Element: Input field\n"
                    steps_text += f"   - Label/Name: {label}\n"
                    if description_text:
                        steps_text += f"   - Description: {description_text}\n"

                elif element_type == 'button':
                    button_text = label or attributes.get('text', 'Button')
                    steps_text += f"Click the '{button_text}' button\n"
                    steps_text += f"   - Element: Button\n"
                    if description_text:
                        steps_text += f"   - Description: {description_text}\n"

                elif element_type == 'link':
                    link_text = label or 'Link'
                    steps_text += f"Click the '{link_text}' link\n"
                    steps_text += f"   - Element: Hyperlink\n"
                    if description_text:
                        steps_text += f"   - Description: {description_text}\n"

                elif element_type == 'dropdown':
                    steps_text += f"Select an option from the '{label}' dropdown\n"
                    steps_text += f"   - Element: Dropdown/Select\n"
                    if description_text:
                        steps_text += f"   - Description: {description_text}\n"

                elif element_type == 'checkbox':
                    steps_text += f"Check/Uncheck the '{label}' checkbox\n"
                    steps_text += f"   - Element: Checkbox\n"
                    if description_text:
                        steps_text += f"   - Description: {description_text}\n"

                elif element_type == 'radio':
                    steps_text += f"Select the '{label}' radio button\n"
                    steps_text += f"   - Element: Radio button\n"
                    if description_text:
                        steps_text += f"   - Description: {description_text}\n"

                else:
                    steps_text += f"Interact with '{label}' ({element_type})\n"
                    steps_text += f"   - Element: {element_type}\n"
                    if description_text:
                        steps_text += f"   - Description: {description_text}\n"

                steps_text += "\n"
                step_counter += 1

            # Add page info if available
            page_info = analysis.get('page_info', {})
            if page_info:
                if page_info.get('has_iframe'):
                    steps_text += "   ⚠️ **Note:** This page contains iframes. Elements inside iframes require switching context.\n\n"
                if page_info.get('has_dynamic_elements'):
                    steps_text += "   ⚠️ **Note:** Some elements load dynamically. Wait for elements to appear before interacting.\n\n"

        steps_text += f"""
## Total Steps: {step_counter - 1}

## Expected Result
All steps should execute successfully, and the test should complete without errors.

## Generated With
- AI-powered screenshot analysis
- Claude Vision API element detection
- Self-healing locator strategies
- Iframe and dynamic element detection

---
*These steps can be used as input for test case generation or manual testing.*
"""

        return steps_text

    def generate_test_code_from_screenshots(
        self,
        test_name: str,
        url: str,
        description: str,
        screenshots_analysis: List[Dict],
        namespace: str = "AutomatedTests"
    ) -> str:
        """
        Generate complete C# test code from multiple screenshot analyses

        Args:
            test_name: Name of the test
            url: URL being tested
            description: Test description
            screenshots_analysis: List of analysis results from multiple screenshots
            namespace: C# namespace

        Returns:
            Complete C# test code
        """
        # Merge all elements from all screenshots
        all_elements = []
        has_iframe = False
        has_dynamic = False

        for analysis in screenshots_analysis:
            all_elements.extend(analysis.get('elements', []))
            page_info = analysis.get('page_info', {})
            if page_info.get('has_iframe'):
                has_iframe = True
            if page_info.get('has_dynamic_elements'):
                has_dynamic = True

        # Build using statements
        using_statements = [
            "using System;",
            "using System.Threading;",
            "using NUnit.Framework;",
            "using OpenQA.Selenium;",
            "using OpenQA.Selenium.Support.UI;",
            "using SeleniumExtras.WaitHelpers;"
        ]

        class_name = ''.join(c if c.isalnum() else '_' for c in test_name)
        if class_name[0].isdigit():
            class_name = 'Test_' + class_name

        code = "\n".join(using_statements) + "\n\n"
        code += f"namespace {namespace}\n{{\n"
        code += "    /// <summary>\n"
        code += f"    /// Test: {test_name}\n"
        code += f"    /// Description: {description}\n"
        code += f"    /// Generated from {len(screenshots_analysis)} screenshot(s) using AI element detection\n"
        code += "    /// Features: Element highlighting, Self-healing locators, Iframe detection\n"
        code += "    /// </summary>\n"
        code += "    [TestFixture]\n"
        code += f"    public class {class_name} : EnhancedTestBase\n"
        code += "    {\n"
        code += f"        private const string BaseUrl = \"{url}\";\n\n"

        # Generate test method
        code += "        [Test]\n"
        code += f"        public void {class_name}_Test()\n"
        code += "        {{\n"
        code += "            try\n"
        code += "            {\n"
        code += f"                LogInstruction(\"Starting test: {test_name}\");\n"
        code += "                driver.Navigate().GoToUrl(BaseUrl);\n"
        code += "                Thread.Sleep(2000);\n"
        code += "                TakeScreenshot(\"00_PageLoad\");\n\n"

        # Generate steps for each element
        step_num = 1
        for element in all_elements:
            element_type = element.get('element_type', 'element')
            label = element.get('label', 'Element')
            description_text = element.get('description', label)
            locators = element.get('locators', [])
            attributes = element.get('attributes', {})

            # Build locator arrays
            by_locators = []
            for loc in sorted(locators, key=lambda x: x.get('priority', 999))[:5]:
                strategy = loc.get('strategy', '')
                value = loc.get('value', '').replace('"', '\\"')

                if strategy == 'id':
                    by_locators.append(f'By.Id("{value}")')
                elif strategy == 'name':
                    by_locators.append(f'By.Name("{value}")')
                elif strategy in ['xpath', 'xpath_text']:
                    by_locators.append(f'By.XPath("{value}")')
                elif strategy == 'css':
                    by_locators.append(f'By.CssSelector("{value}")')
                elif strategy == 'link_text':
                    by_locators.append(f'By.LinkText("{value}")')

            if not by_locators:
                by_locators.append(f'By.XPath("//*[contains(text(), \\"{label}\\")]")')

            locators_code = f"new By[] {{ {', '.join(by_locators)} }}"

            code += f"                // Step {step_num}: {description_text}\n"
            code += f"                LogInstruction(\"Step {step_num}: {description_text}\");\n"

            if element_type == 'input':
                field_type = attributes.get('type', 'text')
                example_value = 'test@example.com' if field_type == 'email' else 'TestValue123' if field_type == 'password' else 'Test Input'
                code += f"                FillField(\"{label}\", \"{example_value}\", {locators_code});\n"
                code += f"                TakeScreenshot(\"{step_num:02d}_Fill_{label.replace(' ', '_')[:20]}\");\n\n"

            elif element_type in ['button', 'link']:
                code += f"                ClickElement(\"{description_text}\", {locators_code});\n"
                code += f"                Thread.Sleep(1000);\n"
                code += f"                TakeScreenshot(\"{step_num:02d}_Click_{label.replace(' ', '_')[:20]}\");\n\n"

            elif element_type == 'dropdown':
                code += f"                SelectDropdownOption(\"{label}\", \"Option 1\", \"{description_text}\");\n"
                code += f"                TakeScreenshot(\"{step_num:02d}_Select_{label.replace(' ', '_')[:20]}\");\n\n"

            elif element_type == 'checkbox':
                code += f"                ClickElement(\"{description_text}\", {locators_code});\n"
                code += f"                TakeScreenshot(\"{step_num:02d}_Check_{label.replace(' ', '_')[:20]}\");\n\n"

            step_num += 1

        code += "                TakeScreenshot(\"Final_Result\");\n"
        code += "                LogInstruction(\"Test completed successfully\");\n"
        code += f"                Console.WriteLine(\"✅ {test_name} completed successfully!\");\n"
        code += "                Assert.Pass(\"Test completed successfully\");\n"
        code += "            }\n"
        code += "            catch (Exception ex)\n"
        code += "            {\n"
        code += "                TakeScreenshot(\"Error_Final\");\n"
        code += "                LogInstruction($\"Test failed: {ex.Message}\");\n"
        code += "                Console.WriteLine($\"❌ Test failed: {ex.Message}\");\n"
        code += "                Assert.Fail($\"Test failed: {ex.Message}\");\n"
        code += "            }\n"
        code += "        }\n\n"

        code += "        // SetUp, TearDown, and helper methods inherited from EnhancedTestBase\n"
        code += "    }\n"
        code += "}\n"

        return code
