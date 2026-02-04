using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace AItest_Streamlit_Regression_chat.Tests
{
    /// <summary>
    /// UNIVERSAL Enhanced Test Base with AI-powered features
    /// ALL generated tests inherit from this to get:
    /// - Element Highlighting
    /// - AI Self-Healing Locators
    /// - Iframe Detection & Handling
    /// - FAST Execution (minimal waits)
    /// - React Component Handling
    /// - Organized Screenshots & Logs
    /// </summary>
    public abstract class EnhancedTestBase
    {
        protected IWebDriver driver;
        protected WebDriverWait wait;
        protected string testName;
        protected string resultsBasePath;
        protected DateTime testStartTime;
        protected List<string> testInstructions;

        // Configurable settings for speed
        protected int DefaultWaitMs = 200;  // Fast default wait
        protected int HighlightMs = 150;    // Quick highlight
        protected int WaitTimeoutSeconds = 15; // Shorter timeout

        [SetUp]
        public virtual void SetUp()
        {
            testStartTime = DateTime.Now;
            testName = this.GetType().Name;
            testInstructions = new List<string>();

            // Set up results directory structure
            string projectRoot = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "../../../../../"));
            resultsBasePath = Path.Combine(projectRoot, "tests", "smoke_tests", "results", testName);

            Directory.CreateDirectory(Path.Combine(resultsBasePath, "screenshots"));
            Directory.CreateDirectory(Path.Combine(resultsBasePath, "logs"));
            Directory.CreateDirectory(Path.Combine(resultsBasePath, "reports"));

            // Initialize Chrome with SPEED optimizations
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");
            options.AddArgument("--disable-popup-blocking");
            options.AddArgument("--disable-blink-features=AutomationControlled");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--disable-gpu");
            options.AddArgument("--disable-extensions");
            options.AddArgument("--disable-infobars");
            // Speed optimizations
            options.AddArgument("--disable-logging");
            options.AddArgument("--log-level=3");
            options.PageLoadStrategy = PageLoadStrategy.Eager; // Don't wait for all resources

            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(WaitTimeoutSeconds));
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60); // Increased for slow pages

            Console.WriteLine($"\n{'=',-60}");
            Console.WriteLine($"🧪 TEST: {testName}");
            Console.WriteLine($"⏰ Started: {testStartTime:HH:mm:ss}");
            Console.WriteLine($"{'=',-60}\n");
        }

        #region AI SELF-HEALING LOCATORS - Multiple fallback strategies

        /// <summary>
        /// AI-powered element finder with self-healing and iFrame detection
        /// </summary>
        protected IWebElement FindElementWithAI(By[] locators, string elementDescription = "", bool checkIframes = true)
        {
            // First try in current context (fast path)
            var element = TryFindInCurrentContext(locators, elementDescription);
            if (element != null) return element;

            // If not found and iFrame check enabled, search in iFrames
            if (checkIframes)
            {
                element = TryFindInIframes(locators, elementDescription);
                if (element != null) return element;
            }

            throw new NoSuchElementException($"❌ Could not find '{elementDescription}' using {locators.Length} strategies");
        }

        private IWebElement TryFindInCurrentContext(By[] locators, string elementDescription)
        {
            foreach (var locator in locators)
            {
                try
                {
                    var element = driver.FindElement(locator);
                    if (element != null && element.Displayed)
                    {
                        Console.WriteLine($"✅ Found '{elementDescription}' via: {GetLocatorShortName(locator)}");
                        return element;
                    }
                }
                catch { continue; }
            }
            return null;
        }

        private IWebElement TryFindInIframes(By[] locators, string elementDescription)
        {
            try
            {
                // Save current context
                driver.SwitchTo().DefaultContent();

                var iframes = driver.FindElements(By.TagName("iframe"));
                if (iframes.Count == 0) return null;

                foreach (var iframe in iframes)
                {
                    try
                    {
                        driver.SwitchTo().Frame(iframe);
                        var element = TryFindInCurrentContext(locators, elementDescription);
                        if (element != null)
                        {
                            Console.WriteLine($"📦 Found in iFrame");
                            return element;
                        }
                        driver.SwitchTo().ParentFrame();
                    }
                    catch { try { driver.SwitchTo().DefaultContent(); } catch { } }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ iFrame search skipped: {ex.Message}");
            }
            return null;
        }

        private string GetLocatorShortName(By locator)
        {
            string str = locator.ToString();
            if (str.Length > 50) return str.Substring(0, 47) + "...";
            return str;
        }

        /// <summary>
        /// Generate smart locators for any element type
        /// </summary>
        protected By[] GenerateLocators(string fieldType, string identifier, string labelText = null)
        {
            var locators = new List<By>();
            string id = identifier?.Replace(" ", "").ToLower() ?? "";

            // Label-based locators (most reliable)
            if (!string.IsNullOrEmpty(labelText))
            {
                locators.Add(By.XPath($"//label[contains(text(),'{labelText}')]/following::input[1]"));
                locators.Add(By.XPath($"//label[contains(text(),'{labelText}')]/following::select[1]"));
                locators.Add(By.XPath($"//label[contains(text(),'{labelText}')]/following::textarea[1]"));
                locators.Add(By.XPath($"//*[contains(text(),'{labelText}')]/following::input[1]"));
                locators.Add(By.XPath($"//*[contains(text(),'{labelText}')]/following::select[1]"));
            }

            // ID/Name based
            locators.Add(By.Id(identifier));
            locators.Add(By.Name(identifier));
            locators.Add(By.XPath($"//*[@id='{identifier}']"));
            locators.Add(By.XPath($"//*[@name='{identifier}']"));

            // Partial matches
            locators.Add(By.XPath($"//input[contains(@name,'{id}')]"));
            locators.Add(By.XPath($"//input[contains(@id,'{id}')]"));
            locators.Add(By.XPath($"//select[contains(@name,'{id}')]"));
            locators.Add(By.XPath($"//input[contains(@placeholder,'{identifier}')]"));

            // Type-specific
            if (fieldType.ToLower().Contains("date"))
            {
                locators.Insert(0, By.XPath($"//input[@type='date' and contains(@name,'{id}')]"));
                locators.Insert(0, By.XPath($"//input[contains(@class,'date')]"));
            }
            else if (fieldType.ToLower().Contains("password"))
            {
                locators.Insert(0, By.XPath("//input[@type='password']"));
            }
            else if (fieldType.ToLower().Contains("email"))
            {
                locators.Insert(0, By.XPath("//input[@type='email']"));
            }

            return locators.ToArray();
        }

        #endregion

        #region FAST INTERACTION METHODS

        /// <summary>
        /// Fill field with React-compatible fast input
        /// </summary>
        protected void FillField(string labelText, string value, string identifier = null)
        {
            Console.WriteLine($"📝 Fill: {labelText} = '{value}'");
            var locators = GenerateLocators("input", identifier ?? labelText, labelText);
            var field = FindElementWithAI(locators, labelText);

            ScrollAndHighlight(field);

            // React-compatible fast input
            ((IJavaScriptExecutor)driver).ExecuteScript(@"
                var el = arguments[0], val = arguments[1];
                el.focus();
                el.value = val;
                el.dispatchEvent(new Event('input', {bubbles:true}));
                el.dispatchEvent(new Event('change', {bubbles:true}));
            ", field, value);

            System.Threading.Thread.Sleep(DefaultWaitMs);
        }

        /// <summary>
        /// Fill date field with React-compatible handling
        /// </summary>
        protected void FillDateField(string labelText, string dateValue, string identifier = null)
        {
            Console.WriteLine($"📅 Date: {labelText} = '{dateValue}'");
            var locators = GenerateLocators("date", identifier ?? labelText, labelText);
            var field = FindElementWithAI(locators, labelText);

            ScrollAndHighlight(field);

            // React-compatible date input
            ((IJavaScriptExecutor)driver).ExecuteScript(@"
                var el = arguments[0], val = arguments[1];
                el.focus();
                el.value = val;
                el.dispatchEvent(new Event('input', {bubbles:true}));
                el.dispatchEvent(new Event('change', {bubbles:true}));
                el.dispatchEvent(new Event('blur', {bubbles:true}));
            ", field, dateValue);

            System.Threading.Thread.Sleep(DefaultWaitMs);
        }

        /// <summary>
        /// Select dropdown option - handles native and React selects
        /// </summary>
        protected void SelectDropdown(string labelText, string optionText, string identifier = null)
        {
            Console.WriteLine($"🔽 Select: {labelText} = '{optionText}'");
            var locators = GenerateLocators("select", identifier ?? labelText, labelText);

            IWebElement dropdown;
            try
            {
                dropdown = FindElementWithAI(locators, labelText);
            }
            catch
            {
                // Try React dropdown
                SelectReactDropdown(labelText, optionText);
                return;
            }

            ScrollAndHighlight(dropdown);

            if (dropdown.TagName.ToLower() == "select")
            {
                SelectFromNative(dropdown, optionText);
            }
            else
            {
                SelectFromCustom(dropdown, optionText);
            }

            System.Threading.Thread.Sleep(DefaultWaitMs);
        }

        private void SelectFromNative(IWebElement select, string optionText)
        {
            var sel = new SelectElement(select);

            // Try exact match
            try { sel.SelectByText(optionText); return; } catch { }

            // Try partial match
            foreach (var opt in sel.Options)
            {
                if (opt.Text.Contains(optionText) || optionText.Contains(opt.Text))
                {
                    opt.Click();
                    Console.WriteLine($"  → Selected: {opt.Text}");
                    return;
                }
            }

            // Fallback to index
            if (sel.Options.Count > 1)
            {
                sel.SelectByIndex(1);
                Console.WriteLine($"  → Fallback select: {sel.Options[1].Text}");
            }
        }

        private void SelectFromCustom(IWebElement dropdown, string optionText)
        {
            dropdown.Click();
            System.Threading.Thread.Sleep(300);

            var optLocators = new[]
            {
                By.XPath($"//*[contains(text(),'{optionText}')]"),
                By.XPath($"//li[contains(text(),'{optionText}')]"),
                By.XPath($"//div[contains(@class,'option') and contains(text(),'{optionText}')]")
            };

            var option = FindElementWithAI(optLocators, optionText, false);
            option.Click();
        }

        private void SelectReactDropdown(string labelText, string optionText)
        {
            var reactLocators = new[]
            {
                By.XPath($"//*[contains(text(),'{labelText}')]/following::*[contains(@class,'select')][1]"),
                By.XPath($"//*[contains(text(),'{labelText}')]/following::*[contains(@class,'dropdown')][1]"),
                By.XPath($"//div[contains(@class,'select-container')]")
            };

            var dropdown = FindElementWithAI(reactLocators, labelText);
            ScrollAndHighlight(dropdown);
            dropdown.Click();
            System.Threading.Thread.Sleep(300);

            var optLocators = new[]
            {
                By.XPath($"//*[contains(text(),'{optionText}')]"),
                By.XPath($"//div[contains(@class,'option') and contains(text(),'{optionText}')]")
            };

            var option = FindElementWithAI(optLocators, optionText, false);
            option.Click();
        }

        /// <summary>
        /// Click element by description
        /// </summary>
        protected void ClickElement(string description, By[] locators = null)
        {
            Console.WriteLine($"🖱️ Click: {description}");

            if (locators == null)
            {
                locators = new[]
                {
                    By.XPath($"//*[contains(text(),'{description}')]"),
                    By.XPath($"//button[contains(text(),'{description}')]"),
                    By.XPath($"//a[contains(text(),'{description}')]"),
                    By.XPath($"//*[@title='{description}']"),
                    By.XPath($"//*[contains(@class,'{description.ToLower().Replace(" ", "-")}')]")
                };
            }

            var element = FindElementWithAI(locators, description);
            ScrollAndHighlight(element);

            try { element.Click(); }
            catch { ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element); }

            System.Threading.Thread.Sleep(DefaultWaitMs);
        }

        /// <summary>
        /// Navigate to URL with retry logic
        /// </summary>
        protected void NavigateTo(string url, int maxRetries = 3)
        {
            Console.WriteLine($"🌐 Navigate: {url}");
            Exception lastException = null;

            for (int retry = 0; retry < maxRetries; retry++)
            {
                try
                {
                    driver.Navigate().GoToUrl(url);
                    WaitForPageLoad();
                    Console.WriteLine($"✅ Page loaded successfully");
                    return;
                }
                catch (Exception ex)
                {
                    lastException = ex;
                    Console.WriteLine($"⚠️ Navigation attempt {retry + 1} failed: {ex.Message}");
                    if (retry < maxRetries - 1)
                    {
                        System.Threading.Thread.Sleep(2000);
                        Console.WriteLine($"🔄 Retrying...");
                    }
                }
            }

            throw new Exception($"Failed to navigate to {url} after {maxRetries} attempts: {lastException?.Message}");
        }

        #endregion

        #region HELPER METHODS

        protected void ScrollAndHighlight(IWebElement element)
        {
            var js = (IJavaScriptExecutor)driver;

            // Scroll into view
            js.ExecuteScript("arguments[0].scrollIntoView({block:'center'});", element);
            System.Threading.Thread.Sleep(100);

            // Quick highlight
            string origStyle = element.GetAttribute("style") ?? "";
            js.ExecuteScript("arguments[0].style.cssText='border:3px solid red !important;background:rgba(255,255,0,0.3) !important;';", element);
            System.Threading.Thread.Sleep(HighlightMs);
            js.ExecuteScript($"arguments[0].style.cssText='{origStyle}';", element);
        }

        protected void WaitForPageLoad(int timeoutSeconds = 30)
        {
            try
            {
                var pageLoadWait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
                pageLoadWait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState").Equals("complete"));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Page load wait: {ex.Message}");
            }
            System.Threading.Thread.Sleep(500); // Give page time to stabilize
        }

        protected void Wait(int ms = 500)
        {
            System.Threading.Thread.Sleep(ms);
        }

        protected void TakeScreenshot(string stepName)
        {
            try
            {
                var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                string filename = $"{testName}_{stepName}_{DateTime.Now:HHmmss}.png";
                string path = Path.Combine(resultsBasePath, "screenshots", filename);
                screenshot.SaveAsFile(path);
                Console.WriteLine($"📸 {filename}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Screenshot failed: {ex.Message}");
            }
        }

        protected void SwitchToIframe(string identifier = null)
        {
            if (string.IsNullOrEmpty(identifier))
            {
                var iframes = driver.FindElements(By.TagName("iframe"));
                if (iframes.Count > 0)
                {
                    driver.SwitchTo().Frame(iframes[0]);
                    Console.WriteLine("📦 Switched to first iFrame");
                }
            }
            else
            {
                try { driver.SwitchTo().Frame(identifier); }
                catch { driver.SwitchTo().Frame(driver.FindElement(By.XPath($"//iframe[contains(@name,'{identifier}') or contains(@id,'{identifier}')]"))); }
                Console.WriteLine($"📦 Switched to iFrame: {identifier}");
            }
        }

        protected void SwitchToMainContent()
        {
            driver.SwitchTo().DefaultContent();
        }

        #endregion

        [TearDown]
        public virtual void TearDown()
        {
            var execTime = (DateTime.Now - testStartTime).TotalSeconds;
            var status = TestContext.CurrentContext.Result.Outcome.Status.ToString();

            Console.WriteLine($"\n{'=',-60}");
            Console.WriteLine($"{(status == "Passed" ? "✅" : "❌")} {testName}: {status} ({execTime:F1}s)");
            Console.WriteLine($"{'=',-60}\n");

            try { TakeScreenshot("Final"); } catch { }

            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }
        }
    }
}

// Alias for tests using the MedJourneyTests.SmokeTests namespace
namespace MedJourneyTests.SmokeTests
{
    public abstract class EnhancedTestBase : AItest_Streamlit_Regression_chat.Tests.EnhancedTestBase
    {
        // Backward compatibility: expose HighlightElement with element+description signature
        protected void HighlightElement(OpenQA.Selenium.IWebElement element, string description = "")
        {
            ScrollAndHighlight(element);
        }
    }
}
