using System;
using System.IO;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace MedJourneyTests.SmokeTests
{
    /// <summary>
    /// Base class for all smoke tests with generalized element highlighting and screenshot capture
    /// </summary>
    public abstract class TestBase
    {
        protected IWebDriver driver;
        protected WebDriverWait wait;
        protected string testName;
        protected string resultsBasePath;

        [SetUp]
        public virtual void SetUp()
        {
            // Get test name from derived class
            testName = this.GetType().Name;

            // Set up results directory structure
            string projectRoot = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "../../../../../"));
            resultsBasePath = Path.Combine(projectRoot, "tests", "smoke_tests", "results", testName);

            // Create subdirectories for artifacts
            Directory.CreateDirectory(Path.Combine(resultsBasePath, "screenshots"));
            Directory.CreateDirectory(Path.Combine(resultsBasePath, "logs"));
            Directory.CreateDirectory(Path.Combine(resultsBasePath, "reports"));

            // Initialize Chrome driver
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");
            options.AddArgument("--disable-popup-blocking");
            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);

            Console.WriteLine($"Test started: {testName}");
            Console.WriteLine($"Results path: {resultsBasePath}");
        }

        /// <summary>
        /// Highlight an element with a red border and yellow background
        /// </summary>
        protected void HighlightElement(IWebElement element, string elementDescription = "")
        {
            try
            {
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                string originalStyle = element.GetAttribute("style");

                // Log the element being highlighted
                if (!string.IsNullOrEmpty(elementDescription))
                {
                    Console.WriteLine($"Highlighting: {elementDescription}");
                }

                // Scroll element into view
                js.ExecuteScript("arguments[0].scrollIntoView({behavior: 'auto', block: 'center'});", element);
                System.Threading.Thread.Sleep(100);

                // Highlight with animation
                js.ExecuteScript(@"
                    arguments[0].setAttribute('style', arguments[1]);
                    arguments[0].style.transition = 'all 0.2s ease';
                ", element, "border: 3px solid red !important; background-color: rgba(255, 255, 0, 0.3) !important; box-shadow: 0 0 10px red !important;");

                System.Threading.Thread.Sleep(300); // Reduced from 800ms

                // Restore original style
                js.ExecuteScript("arguments[0].setAttribute('style', arguments[1]);", element, originalStyle ?? "");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Could not highlight element: {ex.Message}");
            }
        }

        /// <summary>
        /// Take a screenshot and save it with timestamp in the organized folder structure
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
                Console.WriteLine($"📸 Screenshot saved: {filename}");

                return screenshotPath;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Failed to take screenshot: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Find element with self-healing locators (tries multiple strategies)
        /// </summary>
        protected IWebElement FindElementWithFallback(By[] locators, string elementDescription = "")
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
                            return driver.FindElement(locator);
                        }
                        catch
                        {
                            return null;
                        }
                    });

                    if (element != null && element.Displayed)
                    {
                        Console.WriteLine($"✅ Found element using: {locator}");
                        return element;
                    }
                }
                catch (Exception ex)
                {
                    lastException = ex;
                    Console.WriteLine($"⚠️  Locator failed: {locator} - {ex.Message}");
                    continue;
                }
            }

            throw new NoSuchElementException(
                $"Could not find element '{elementDescription}' using any of the {locators.Length} locator strategies. " +
                $"Last error: {lastException?.Message}"
            );
        }

        /// <summary>
        /// Click element with highlighting and screenshot
        /// </summary>
        protected void ClickElement(IWebElement element, string elementDescription)
        {
            HighlightElement(element, elementDescription);
            TakeScreenshot($"Before_Click_{elementDescription}");
            element.Click();
            System.Threading.Thread.Sleep(500);
            TakeScreenshot($"After_Click_{elementDescription}");
            Console.WriteLine($"✅ Clicked: {elementDescription}");
        }

        /// <summary>
        /// Enter text into element with highlighting and screenshot
        /// </summary>
        protected void EnterText(IWebElement element, string text, string elementDescription)
        {
            HighlightElement(element, elementDescription);
            TakeScreenshot($"Before_Enter_{elementDescription}");
            element.Clear();
            element.SendKeys(text);
            TakeScreenshot($"After_Enter_{elementDescription}");
            Console.WriteLine($"✅ Entered '{text}' into: {elementDescription}");
        }

        /// <summary>
        /// Select dropdown option with highlighting and screenshot
        /// </summary>
        protected void SelectDropdown(IWebElement element, string optionText, string elementDescription)
        {
            HighlightElement(element, elementDescription);
            TakeScreenshot($"Before_Select_{elementDescription}");

            SelectElement select = new SelectElement(element);
            select.SelectByText(optionText);

            TakeScreenshot($"After_Select_{elementDescription}");
            Console.WriteLine($"✅ Selected '{optionText}' from: {elementDescription}");
        }

        /// <summary>
        /// Wait for element to be visible
        /// </summary>
        protected IWebElement WaitForElement(By locator, int timeoutSeconds = 30)
        {
            WebDriverWait customWait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
            return customWait.Until(driver =>
            {
                try
                {
                    IWebElement element = driver.FindElement(locator);
                    return element.Displayed ? element : null;
                }
                catch
                {
                    return null;
                }
            });
        }

        /// <summary>
        /// Handle iframes - switch to iframe if element is inside one
        /// </summary>
        protected void SwitchToFrameIfNeeded(string frameName = null, int frameIndex = -1)
        {
            try
            {
                driver.SwitchTo().DefaultContent();

                if (!string.IsNullOrEmpty(frameName))
                {
                    driver.SwitchTo().Frame(frameName);
                    Console.WriteLine($"Switched to iframe: {frameName}");
                }
                else if (frameIndex >= 0)
                {
                    driver.SwitchTo().Frame(frameIndex);
                    Console.WriteLine($"Switched to iframe index: {frameIndex}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Could not switch to iframe: {ex.Message}");
            }
        }

        /// <summary>
        /// Write log entry to HTML log file
        /// </summary>
        protected void LogToFile(string message, string logType = "INFO")
        {
            try
            {
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string logFileName = $"{testName}_Log_{timestamp}.html";
                string logPath = Path.Combine(resultsBasePath, "logs", logFileName);

                string logEntry = $@"
                <div class='log-entry log-{logType.ToLower()}'>
                    <span class='timestamp'>{DateTime.Now:yyyy-MM-dd HH:mm:ss}</span>
                    <span class='type'>[{logType}]</span>
                    <span class='message'>{message}</span>
                </div>";

                File.AppendAllText(logPath, logEntry);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Could not write to log file: {ex.Message}");
            }
        }

        [TearDown]
        public virtual void TearDown()
        {
            try
            {
                // Take final screenshot
                TakeScreenshot("Final_State");

                // Generate execution summary
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string reportPath = Path.Combine(resultsBasePath, "reports", $"{testName}_Report_{timestamp}.html");

                string report = $@"
<!DOCTYPE html>
<html>
<head>
    <title>Test Report - {testName}</title>
    <style>
        body {{ font-family: Arial, sans-serif; margin: 20px; }}
        .header {{ background: #4CAF50; color: white; padding: 20px; border-radius: 5px; }}
        .info {{ margin: 20px 0; padding: 15px; background: #f5f5f5; border-radius: 5px; }}
        .status {{ font-weight: bold; color: #4CAF50; }}
    </style>
</head>
<body>
    <div class='header'>
        <h1>Test Execution Report</h1>
        <h2>{testName}</h2>
    </div>
    <div class='info'>
        <p><strong>Execution Time:</strong> {DateTime.Now:yyyy-MM-dd HH:mm:ss}</p>
        <p><strong>Test Status:</strong> <span class='status'>{TestContext.CurrentContext.Result.Outcome.Status}</span></p>
        <p><strong>Results Path:</strong> {resultsBasePath}</p>
    </div>
</body>
</html>";

                File.WriteAllText(reportPath, report);
                Console.WriteLine($"📊 Report saved: {reportPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Error in teardown: {ex.Message}");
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
    }
}
