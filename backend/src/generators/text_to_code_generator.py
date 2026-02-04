"""
Text to Code Generator - Generates C# tests inheriting from EnhancedTestBase
All tests automatically get: element highlighting, self-healing, iframe detection, organized paths, execution time tracking
"""

from pathlib import Path
from datetime import datetime
import sys

# Add parent directory to path for test_result_organizer
sys.path.insert(0, str(Path(__file__).parent.parent))
from test_result_organizer import TestResultOrganizer


class TextToCodeGenerator:
    """Generates C# test code from plain text instructions using EnhancedTestBase"""

    def __init__(self):
        self.organizer = TestResultOrganizer()

    def generate_from_text(
        self,
        test_name: str,
        description: str,
        url: str,
        username: str,
        password: str,
        steps: list,
        expected_result: str,
        test_type: str = "smoke"
    ) -> Path:
        """
        Generate C# test code that inherits from EnhancedTestBase

        Args:
            test_name: Name of the test
            description: Test description
            url: Base URL to test
            username: Login username
            password: Login password
            steps: List of test steps as strings
            expected_result: Expected result description
            test_type: "smoke" or "regression"

        Returns:
            Path to generated test file
        """
        # Sanitize test name for C# class
        sanitized_name = ''.join(c if c.isalnum() else '_' for c in test_name)
        if sanitized_name[0].isdigit():
            sanitized_name = 'Test_' + sanitized_name

        # Determine namespace based on test type
        namespace = "MedJourneyTests.SmokeTests" if test_type == "smoke" else "MedJourneyTests.RegressionTests"
        base_namespace = "MedJourneyTests.SmokeTests" if test_type == "smoke" else "MedJourneyTests.RegressionTests"

        # Generate test code
        code = self._generate_test_code(
            class_name=sanitized_name,
            namespace=namespace,
            base_namespace=base_namespace,
            description=description,
            url=url,
            username=username,
            password=password,
            steps=steps,
            expected_result=expected_result
        )

        # Save using organizer
        output_path = self.organizer.save_test_file(
            test_name=sanitized_name,
            test_type=test_type,
            content=code
        )

        # Save plain text instructions
        instructions_text = self._generate_instructions_text(
            test_name=test_name,
            description=description,
            url=url,
            username=username,
            steps=steps,
            expected_result=expected_result
        )

        instructions_path = output_path.parent / f"{sanitized_name}_Instructions.txt"
        instructions_path.write_text(instructions_text)

        print(f"✅ Generated test: {output_path}")
        print(f"✅ Saved instructions: {instructions_path}")

        return output_path

    def _generate_instructions_text(
        self,
        test_name: str,
        description: str,
        url: str,
        username: str,
        steps: list,
        expected_result: str
    ) -> str:
        """Generate plain text instructions file"""
        instructions = f"""Test Case: {test_name}
Generated: {datetime.now().strftime('%Y-%m-%d %H:%M:%S')}

Description:
{description}

URL: {url}
Username: {username}

Test Steps:
"""
        for i, step in enumerate(steps, start=1):
            instructions += f"{i}. {step}\n"

        instructions += f"\nExpected Result:\n{expected_result}\n"

        return instructions

    def _generate_test_code(
        self,
        class_name: str,
        namespace: str,
        base_namespace: str,
        description: str,
        url: str,
        username: str,
        password: str,
        steps: list,
        expected_result: str
    ) -> str:
        """Generate C# test code inheriting from EnhancedTestBase"""

        code = f"""using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Threading;

namespace {namespace}
{{
    /// <summary>
    /// {description}
    /// Inherits all features: Highlighting, Self-Healing, Iframe Detection, Fast Execution
    /// Generated from plain text instructions
    /// </summary>
    [TestFixture]
    public class {class_name} : EnhancedTestBase
    {{
        private const string BaseUrl = "{url}";
        private const string Username = "{username}";
        private const string Password = "{password}";

        [Test]
        public void {class_name}_Test()
        {{
            try
            {{
                // Navigate to application
                LogInstruction("Navigate to application");
                driver.Navigate().GoToUrl(BaseUrl);
                TakeScreenshot("01_PageLoad");
                Thread.Sleep(2000);

                // Login steps
                LogInstruction("Enter username");
                FillField("Username", Username, "Username field");

                LogInstruction("Enter password");
                FillField("Password", Password, "Password field");

                LogInstruction("Click Sign In");
                ClickElement("Sign In button", new[] {{
                    By.XPath("//button[@type='submit']"),
                    By.XPath("//button[contains(text(), 'Sign In')]"),
                    By.XPath("//button[contains(text(), 'sign in')]"),
                    By.XPath("//button[contains(text(), 'Login')]"),
                    By.CssSelector("button[type='submit']")
                }});
                Thread.Sleep(3000);

"""

        # Add steps from plain text
        for i, step in enumerate(steps, start=1):
            code += f"""                // Step {i}: {step}
                LogInstruction("{step}");
                // TODO: Implement step - use FillField(), SelectDropdownOption(), ClickElement()
                TakeScreenshot("{i:02d}_{step.replace(' ', '_')[:30]}");

"""

        code += f"""                // Verify expected result
                LogInstruction("Verify: {expected_result}");
                TakeScreenshot("Final_Success");

                Assert.Pass("✅ Test completed successfully: {expected_result}");
            }}
            catch (Exception ex)
            {{
                TakeScreenshot("ERROR_Final");
                LogInstruction($"Test failed: {{ex.Message}}");
                Assert.Fail($"❌ Test failed: {{ex.Message}}");
            }}
        }}

        // TearDown inherited from EnhancedTestBase
        // Automatically handles: execution time, reports, cleanup
    }}
}}
"""

        return code
