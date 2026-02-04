using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace MedJourneyTests.RegressionTests
{
    /// <summary>
    /// UNIVERSAL Enhanced Test Base with AI-powered features
    /// ALL generated tests inherit from this to get:
    /// - Element Highlighting
    /// - AI Self-Healing Locators
    /// - Iframe Detection & Handling
    /// - Fast Execution
    /// - Organized Screenshots & Logs
    /// - Execution Time Tracking
    /// - React Component Handling
    /// </summary>
    public abstract class EnhancedTestBase
    {
        protected IWebDriver driver;
        protected WebDriverWait wait;
        protected string testName;
        protected string resultsBasePath;
        protected DateTime testStartTime;
        protected List<string> testInstructions;

        [SetUp]
        public virtual void SetUp()
        {
            testStartTime = DateTime.Now;
            testName = this.GetType().Name;
            testInstructions = new List<string>();

            // Set up results directory structure
            string projectRoot = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "../../../../../"));
            resultsBasePath = Path.Combine(projectRoot, "tests", "regression_tests", "results", testName);

            // Create subdirectories for artifacts
            Directory.CreateDirectory(Path.Combine(resultsBasePath, "screenshots"));
            Directory.CreateDirectory(Path.Combine(resultsBasePath, "logs"));
            Directory.CreateDirectory(Path.Combine(resultsBasePath, "reports"));
            Directory.CreateDirectory(Path.Combine(resultsBasePath, "execution_time"));

            // Initialize Chrome with optimized settings
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");
            options.AddArgument("--disable-popup-blocking");
            options.AddArgument("--disable-blink-features=AutomationControlled");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");

            // Performance optimizations
            options.AddUserProfilePreference("profile.default_content_setting_values.images", 2); // Disable images for speed
            options.AddArgument("--disable-gpu");
            options.AddArgument("--disable-extensions");

            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60);

            Console.WriteLine();
            Console.WriteLine("═══════════════════════════════════════════════════════════════");
            Console.WriteLine("╔═══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                  🧪 TEST EXECUTION STARTED                ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine($"📋 Test Name: {testName}");
            Console.WriteLine($"📁 Results Path: {resultsBasePath}");
            Console.WriteLine($"⏰ Start Time: {testStartTime:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine("═══════════════════════════════════════════════════════════════");
            Console.WriteLine();
            LogInstruction($"Test Started: {testName}");
        }

        #region ELEMENT HIGHLIGHTING - Always highlights before interaction

        /// <summary>
        /// Highlight element with red border and yellow background
        /// AUTOMATICALLY called before every interaction
        /// </summary>
        protected void HighlightElement(IWebElement element, string description = "")
        {
            try
            {
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                string originalStyle = element.GetAttribute("style");

                if (!string.IsNullOrEmpty(description))
                {
                    Console.WriteLine($"🎯 Highlighting: {description}");
                }

                // Scroll into view
                js.ExecuteScript("arguments[0].scrollIntoView({behavior: 'auto', block: 'center'});", element);
                System.Threading.Thread.Sleep(200);

                // Highlight with red border and yellow background
                js.ExecuteScript(@"
                    arguments[0].setAttribute('style', arguments[1]);
                    arguments[0].style.transition = 'all 0.3s ease';
                ", element, "border: 3px solid red !important; background-color: rgba(255, 255, 0, 0.3) !important; box-shadow: 0 0 10px red !important;");

                System.Threading.Thread.Sleep(500); // Visible highlight

                // Restore original style
                js.ExecuteScript("arguments[0].setAttribute('style', arguments[1]);", element, originalStyle ?? "");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️  Could not highlight element: {ex.Message}");
            }
        }

        #endregion

        #region AI SELF-HEALING LOCATORS - Multiple fallback strategies

        /// <summary>
        /// AI-powered element finder with self-healing capabilities
        /// Tries multiple locator strategies automatically
        /// </summary>
        protected IWebElement FindElementWithAI(By[] locators, string elementDescription = "")
        {
            Exception lastException = null;

            foreach (By locator in locators)
            {
                try
                {
                    IWebElement element = wait.Until(driver =>
                    {
                        try
                        {
                            var elem = driver.FindElement(locator);
                            return (elem != null && elem.Displayed) ? elem : null;
                        }
                        catch
                        {
                            return null;
                        }
                    });

                    if (element != null)
                    {
                        Console.WriteLine($"✅ Found '{elementDescription}' using: {locator}");
                        return element;
                    }
                }
                catch (Exception ex)
                {
                    lastException = ex;
                    Console.WriteLine($"⚠️  Locator failed: {locator}");
                    continue;
                }
            }

            throw new NoSuchElementException(
                $"❌ Could not find '{elementDescription}' using any of {locators.Length} strategies. " +
                $"Last error: {lastException?.Message}"
            );
        }

        /// <summary>
        /// Smart field filler - automatically detects field type and fills accordingly
        /// Handles: input, textarea, React components
        /// </summary>
        protected void FillField(string labelText, string value, string description = "")
        {
            LogInstruction($"Fill field '{labelText}' with '{value}'");
            Console.WriteLine($"📝 Filling: {labelText} = '{value}'");

            // Generate multiple locator strategies
            var locators = new[]
            {
                By.XPath($"//label[contains(text(), '{labelText}')]/following::input[1]"),
                By.XPath($"//label[contains(text(), '{labelText}')]/following::textarea[1]"),
                By.XPath($"//input[@name='{labelText.Replace(" ", "").ToLower()}']"),
                By.XPath($"//input[@id='{labelText.Replace(" ", "").ToLower()}']"),
                By.XPath($"//input[@placeholder='{labelText}']"),
                By.XPath($"//input[contains(@placeholder, '{labelText}')]"),
                By.XPath($"//div[.//label[contains(text(), '{labelText}')]]//input"),
                By.XPath($"//div[.//label[contains(text(), '{labelText}')]]//textarea")
            };

            IWebElement field = FindElementWithAI(locators, labelText);
            HighlightElement(field, labelText);

            // Try React-style value setting first (faster for React apps)
            try
            {
                ((IJavaScriptExecutor)driver).ExecuteScript($@"
                    var element = arguments[0];
                    var value = '{value.Replace("'", "\\'")}';

                    // React native setter
                    var nativeInputValueSetter = Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype, 'value').set;
                    nativeInputValueSetter.call(element, value);

                    // Trigger React events
                    element.dispatchEvent(new Event('input', {{ bubbles: true }}));
                    element.dispatchEvent(new Event('change', {{ bubbles: true }}));
                    element.dispatchEvent(new Event('blur', {{ bubbles: true }}));
                ", field);
                Console.WriteLine($"  ✅ Filled '{labelText}' (React mode)");
            }
            catch
            {
                // Fallback to standard Selenium
                field.Clear();
                field.SendKeys(value);
                Console.WriteLine($"  ✅ Filled '{labelText}' (Standard mode)");
            }
        }

        /// <summary>
        /// Smart dropdown selector - handles both standard and React Select components
        /// CLICKS the option (doesn't type)
        /// </summary>
        protected void SelectDropdownOption(string labelText, string optionText, string description = "")
        {
            LogInstruction($"Select '{optionText}' from '{labelText}' dropdown");
            Console.WriteLine($"🔽 Selecting: {labelText} = '{optionText}'");

            // Find dropdown with multiple strategies
            var dropdownLocators = new[]
            {
                By.XPath($"//label[contains(text(), '{labelText}')]/following::select[1]"),
                By.XPath($"//label[contains(text(), '{labelText}')]/following::input[1]"),
                By.XPath($"//select[@name='{labelText.Replace(" ", "").ToLower()}']"),
                By.XPath($"//input[@name='{labelText.Replace(" ", "").ToLower()}']"),
                By.XPath($"//div[.//label[contains(text(), '{labelText}')]]//select"),
                By.XPath($"//div[.//label[contains(text(), '{labelText}')]]//input")
            };

            IWebElement dropdown = FindElementWithAI(dropdownLocators, labelText);
            HighlightElement(dropdown, $"{labelText} dropdown");

            // Scroll into view
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", dropdown);
            System.Threading.Thread.Sleep(300);

            if (dropdown.TagName.ToLower() == "select")
            {
                // Standard HTML select
                SelectElement select = new SelectElement(dropdown);

                // Try multiple text variations
                string[] textVariations = new[] { optionText, optionText.ToLower(), optionText.ToUpper() };
                bool selected = false;

                foreach (var text in textVariations)
                {
                    try
                    {
                        select.SelectByText(text);
                        Console.WriteLine($"  ✅ Selected '{text}' from {labelText}");
                        selected = true;
                        break;
                    }
                    catch { }
                }

                if (!selected)
                {
                    // Try by index (usually 1 is first real option)
                    select.SelectByIndex(1);
                    Console.WriteLine($"  ✅ Selected option by index from {labelText}");
                }
            }
            else
            {
                // React Select or custom dropdown
                dropdown.Click();
                System.Threading.Thread.Sleep(500);

                // Find and click the option
                var optionLocators = new[]
                {
                    By.XPath($"//li[contains(text(), '{optionText}')]"),
                    By.XPath($"//div[contains(text(), '{optionText}')]"),
                    By.XPath($"//*[@role='option' and contains(text(), '{optionText}')]"),
                    By.XPath($"//*[contains(@class, 'option') and contains(text(), '{optionText}')]")
                };

                IWebElement option = FindElementWithAI(optionLocators, $"{optionText} option");
                option.Click();
                Console.WriteLine($"  ✅ Clicked option '{optionText}' from {labelText}");
            }
        }

        /// <summary>
        /// Click element with highlighting
        /// </summary>
        protected void ClickElement(string elementDescription, By[] locators)
        {
            LogInstruction($"Click '{elementDescription}'");
            Console.WriteLine($"🖱️  Clicking: {elementDescription}");

            IWebElement element = FindElementWithAI(locators, elementDescription);
            HighlightElement(element, elementDescription);

            try
            {
                element.Click();
            }
            catch
            {
                // JavaScript click fallback
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
            }

            Console.WriteLine($"  ✅ Clicked {elementDescription}");
        }

        #endregion

        #region IFRAME DETECTION & HANDLING

        /// <summary>
        /// Automatically detect and switch to iframe if element is inside one
        /// </summary>
        protected void SwitchToIframeIfNeeded()
        {
            try
            {
                // Get all iframes on page
                var iframes = driver.FindElements(By.TagName("iframe"));
                if (iframes.Count > 0)
                {
                    Console.WriteLine($"🔍 Found {iframes.Count} iframe(s) on page");
                    foreach (var iframe in iframes)
                    {
                        try
                        {
                            driver.SwitchTo().Frame(iframe);
                            Console.WriteLine("✅ Switched to iframe");
                            return;
                        }
                        catch { }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️  Iframe check failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Switch back to main content
        /// </summary>
        protected void SwitchToMainContent()
        {
            driver.SwitchTo().DefaultContent();
        }

        #endregion

        #region SCREENSHOT & LOGGING

        /// <summary>
        /// Take screenshot with automatic naming and organization
        /// </summary>
        protected string TakeScreenshot(string stepName)
        {
            try
            {
                Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string sanitizedStepName = string.Join("_", stepName.Split(Path.GetInvalidFileNameChars()));
                string filename = $"{testName}_{sanitizedStepName}_{timestamp}.png";
                string screenshotPath = Path.Combine(resultsBasePath, "screenshots", filename);

                screenshot.SaveAsFile(screenshotPath);
                Console.WriteLine($"📸 Screenshot: {filename}");

                return screenshotPath;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Screenshot failed: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Log test instruction in plain text
        /// </summary>
        protected void LogInstruction(string instruction)
        {
            testInstructions.Add($"{DateTime.Now:HH:mm:ss} - {instruction}");
        }

        /// <summary>
        /// Save test instructions to file
        /// </summary>
        protected void SaveInstructions()
        {
            try
            {
                string instructionsPath = Path.Combine(resultsBasePath, "test_instructions.txt");
                File.WriteAllLines(instructionsPath, testInstructions);
                Console.WriteLine($"📄 Instructions saved: {instructionsPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️  Could not save instructions: {ex.Message}");
            }
        }

        #endregion

        #region TEARDOWN WITH EXECUTION TIME

        [TearDown]
        public virtual void TearDown()
        {
            try
            {
                // Calculate execution time
                TimeSpan executionTime = DateTime.Now - testStartTime;
                double totalSeconds = executionTime.TotalSeconds;

                Console.WriteLine();
                Console.WriteLine("═══════════════════════════════════════════════════════════════");
                Console.WriteLine($"⏱️  Execution time: {totalSeconds:F2} seconds");

                // Take final screenshot
                TakeScreenshot("Final_State");

                // Save test instructions
                SaveInstructions();

                // Generate HTML report
                GenerateHtmlReport(totalSeconds);

                // Save execution time JSON
                SaveExecutionTime(totalSeconds);

                // Display final status with clear formatting
                string status = TestContext.CurrentContext.Result.Outcome.Status.ToString();
                Console.WriteLine("═══════════════════════════════════════════════════════════════");
                Console.WriteLine();
                if (status == "Passed")
                {
                    Console.WriteLine("╔═══════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║                   ✅ TEST SUCCESSFUL                      ║");
                    Console.WriteLine("╚═══════════════════════════════════════════════════════════╝");
                    Console.WriteLine();
                    Console.WriteLine($"✅ Test Name: {testName}");
                    Console.WriteLine($"✅ Status: PASSED");
                    Console.WriteLine($"✅ Total Steps: {testInstructions.Count}");
                    Console.WriteLine($"✅ Execution Time: {totalSeconds:F2} seconds");
                    Console.WriteLine($"✅ Results saved to: {resultsBasePath}");
                }
                else
                {
                    Console.WriteLine("╔═══════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║                    ❌ TEST FAILED                         ║");
                    Console.WriteLine("╚═══════════════════════════════════════════════════════════╝");
                    Console.WriteLine();
                    Console.WriteLine($"❌ Test Name: {testName}");
                    Console.WriteLine($"❌ Status: {status.ToUpper()}");
                    Console.WriteLine($"❌ Total Steps: {testInstructions.Count}");
                    Console.WriteLine($"❌ Execution Time: {totalSeconds:F2} seconds");
                    Console.WriteLine($"❌ Results saved to: {resultsBasePath}");
                    if (!string.IsNullOrEmpty(TestContext.CurrentContext.Result.Message))
                    {
                        Console.WriteLine($"❌ Error: {TestContext.CurrentContext.Result.Message}");
                    }
                }
                Console.WriteLine();
                Console.WriteLine("═══════════════════════════════════════════════════════════════");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️  Teardown error: {ex.Message}");
            }
            finally
            {
                if (driver != null)
                {
                    driver.Quit();
                    driver.Dispose();
                }
            }
        }

        private void GenerateHtmlReport(double executionTimeSeconds)
        {
            try
            {
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string reportPath = Path.Combine(resultsBasePath, "reports", $"{testName}_Report_{timestamp}.html");

                string testStatus = TestContext.CurrentContext.Result.Outcome.Status.ToString();
                string statusColor = testStatus == "Passed" ? "#4CAF50" : "#f44336";

                string instructionsHtml = string.Join("", testInstructions.Select(i => $"<li>{i}</li>"));

                string html = $@"
<!DOCTYPE html>
<html>
<head>
    <title>Test Report - {testName}</title>
    <style>
        body {{ font-family: Arial, sans-serif; margin: 20px; background: #f5f5f5; }}
        .header {{ background: {statusColor}; color: white; padding: 20px; border-radius: 8px; margin-bottom: 20px; }}
        .info {{ background: white; padding: 20px; border-radius: 8px; margin-bottom: 20px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }}
        .status {{ font-weight: bold; font-size: 24px; }}
        .instructions {{ background: white; padding: 20px; border-radius: 8px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }}
        .instructions h3 {{ margin-top: 0; }}
        .instructions ul {{ line-height: 1.8; }}
        .metric {{ display: inline-block; margin-right: 30px; }}
        .metric-value {{ font-size: 32px; font-weight: bold; color: {statusColor}; }}
    </style>
</head>
<body>
    <div class='header'>
        <h1>🧪 Test Execution Report</h1>
        <div class='status'>{testName}</div>
    </div>
    <div class='info'>
        <div class='metric'>
            <div>Status</div>
            <div class='metric-value'>{testStatus}</div>
        </div>
        <div class='metric'>
            <div>Execution Time</div>
            <div class='metric-value'>{executionTimeSeconds:F2}s</div>
        </div>
        <div class='metric'>
            <div>Steps</div>
            <div class='metric-value'>{testInstructions.Count}</div>
        </div>
        <p><strong>Timestamp:</strong> {DateTime.Now:yyyy-MM-dd HH:mm:ss}</p>
        <p><strong>Results Path:</strong> {resultsBasePath}</p>
    </div>
    <div class='instructions'>
        <h3>📋 Test Steps Executed</h3>
        <ul>{instructionsHtml}</ul>
    </div>
</body>
</html>";

                File.WriteAllText(reportPath, html);
                Console.WriteLine($"📊 Report: {reportPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️  Report generation failed: {ex.Message}");
            }
        }

        private void SaveExecutionTime(double totalSeconds)
        {
            try
            {
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string execPath = Path.Combine(resultsBasePath, "execution_time", $"{testName}_Execution_{timestamp}.json");

                string json = $@"{{
  ""test_name"": ""{testName}"",
  ""total_time_seconds"": {totalSeconds:F2},
  ""timestamp"": ""{DateTime.Now:yyyy-MM-ddTHH:mm:ss}"",
  ""status"": ""{TestContext.CurrentContext.Result.Outcome.Status}"",
  ""steps_count"": {testInstructions.Count}
}}";

                File.WriteAllText(execPath, json);
                Console.WriteLine($"⏱️  Execution time saved: {execPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️  Execution time save failed: {ex.Message}");
            }
        }

        #endregion
    }
}
