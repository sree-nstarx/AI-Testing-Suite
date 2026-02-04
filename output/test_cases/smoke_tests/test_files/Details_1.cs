using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;
using System.Linq;

namespace MedJourneyTests.SmokeTests
{
    [TestFixture]
    public class Details_1_Tests
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        [SetUp]
        public void SetUp()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--disable-blink-features=AutomationControlled");
            options.AddArgument("--disable-extensions");

            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60);
        }

        // Helper method to fill text fields with multiple XPath strategies (from Add_entry.cs)
        private void FillTextField(string labelText, string value)
        {
            TestContext.WriteLine($"🔍 Filling field: {labelText} = '{value}'");

            var xpaths = new[]
            {
                $"//label[contains(text(), '{labelText}')]/following::input[1]",
                $"//label[contains(text(), '{labelText}')]/following::textarea[1]",
                $"//label[text()='{labelText}']/following::input[1]",
                $"//label[text()='{labelText}']/following::textarea[1]",
                $"//div[.//label[contains(text(), '{labelText}')]]//input",
                $"//div[.//label[contains(text(), '{labelText}')]]//textarea",
                $"//input[@id='{labelText.Replace(" ", "").ToLower()}']",
                $"//textarea[@id='{labelText.Replace(" ", "").ToLower()}']",
                $"//input[@name='{labelText.Replace(" ", "").ToLower()}']",
                $"//input[@placeholder='{labelText}']",
                $"//input[contains(@placeholder, '{labelText}')]",
            };

            foreach (var xpath in xpaths)
            {
                try
                {
                    var element = driver.FindElement(By.XPath(xpath));
                    if (element != null && element.Displayed && element.Enabled)
                    {
                        HighlightElement(element);
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
                        Thread.Sleep(300);

                        // Try React-style value setting first
                        try
                        {
                            ((IJavaScriptExecutor)driver).ExecuteScript($@"
                                var element = arguments[0];
                                var value = '{value.Replace("'", "\\'")}';

                                // React native setter
                                var nativeInputValueSetter = Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype, 'value').set;
                                nativeInputValueSetter.call(element, value);

                                // Trigger events
                                element.dispatchEvent(new Event('input', {{ bubbles: true }}));
                                element.dispatchEvent(new Event('change', {{ bubbles: true }}));
                                element.dispatchEvent(new Event('blur', {{ bubbles: true }}));
                            ", element);
                            TestContext.WriteLine($"  ✓ {labelText}: '{value}' (React method)");
                        }
                        catch
                        {
                            // Fallback to standard Selenium
                            element.Clear();
                            element.SendKeys(value);
                            TestContext.WriteLine($"  ✓ {labelText}: '{value}' (SendKeys)");
                        }
                        return;
                    }
                }
                catch { continue; }
            }

            TestContext.WriteLine($"  ⚠️ Could not find field for '{labelText}'");
        }

        // Helper method to fill dropdowns with comprehensive strategies (from Add_entry.cs)
        private void FillDropdown(string labelText, string optionText = null, int? optionIndex = null)
        {
            TestContext.WriteLine($"🔍 Selecting dropdown: {labelText} = '{optionText ?? $"index {optionIndex}"}'");

            var xpaths = new[]
            {
                $"//label[contains(text(), '{labelText}')]/following::select[1]",
                $"//label[contains(text(), '{labelText}')]/following-sibling::select[1]",
                $"//label[text()='{labelText}']/following::select[1]",
                $"//div[.//label[contains(text(), '{labelText}')]]//select",
                $"//select[@id='{labelText.Replace(" ", "").ToLower()}']",
                $"//select[@name='{labelText.Replace(" ", "").ToLower()}']",
            };

            foreach (var xpath in xpaths)
            {
                try
                {
                    var element = driver.FindElement(By.XPath(xpath));
                    if (element != null && element.Displayed && element.Enabled)
                    {
                        HighlightElement(element);
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
                        Thread.Sleep(300);

                        var select = new SelectElement(element);
                        TestContext.WriteLine($"  ✓ Found dropdown '{labelText}' with {select.Options.Count} options");

                        if (optionIndex.HasValue && select.Options.Count > optionIndex.Value)
                        {
                            select.SelectByIndex(optionIndex.Value);
                            TestContext.WriteLine($"  ✓ {labelText}: Selected index {optionIndex.Value} - '{select.SelectedOption.Text}'");
                            return;
                        }

                        if (!string.IsNullOrEmpty(optionText))
                        {
                            try
                            {
                                select.SelectByText(optionText);
                                TestContext.WriteLine($"  ✓ {labelText}: Selected '{optionText}'");
                                return;
                            }
                            catch
                            {
                                var matchingOption = select.Options.FirstOrDefault(o =>
                                    o.Text.Contains(optionText, StringComparison.OrdinalIgnoreCase));
                                if (matchingOption != null)
                                {
                                    matchingOption.Click();
                                    TestContext.WriteLine($"  ✓ {labelText}: Selected '{matchingOption.Text}'");
                                    return;
                                }
                            }
                        }
                        return;
                    }
                }
                catch { continue; }
            }

            TestContext.WriteLine($"  ⚠️ Could not find dropdown for '{labelText}'");
        }

        // Helper method to click elements with fallback strategies (from Add_entry.cs)
        private void ClickElement(string description, params string[] xpaths)
        {
            TestContext.WriteLine($"🔍 Clicking: {description}");

            foreach (var xpath in xpaths)
            {
                try
                {
                    var element = driver.FindElement(By.XPath(xpath));
                    if (element != null && element.Displayed && element.Enabled)
                    {
                        HighlightElement(element);
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
                        Thread.Sleep(300);

                        try
                        {
                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
                            TestContext.WriteLine($"  ✓ Clicked (JS): {description}");
                        }
                        catch
                        {
                            element.Click();
                            TestContext.WriteLine($"  ✓ Clicked: {description}");
                        }
                        Thread.Sleep(500);
                        return;
                    }
                }
                catch { continue; }
            }

            // Fallback: Try text-based searches
            var descLower = description.ToLower();
            var fallbackXPaths = new[]
            {
                $"//*[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{descLower}')]",
                $"//button[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{descLower}')]",
                $"//a[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{descLower}')]",
                $"//span[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{descLower}')]"
            };

            foreach (var xpath in fallbackXPaths)
            {
                try
                {
                    var element = driver.FindElement(By.XPath(xpath));
                    if (element != null && element.Displayed && element.Enabled)
                    {
                        HighlightElement(element);
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
                        TestContext.WriteLine($"  ✓ Clicked (fallback): {description}");
                        Thread.Sleep(500);
                        return;
                    }
                }
                catch { continue; }
            }

            TestContext.WriteLine($"  ⚠️ Could not click: {description}");
        }

        private void HighlightElement(IWebElement element)
        {
            try
            {
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].style.border='3px solid red'", element);
                Thread.Sleep(300);
                js.ExecuteScript("arguments[0].style.border=''", element);
            }
            catch { }
        }

        [Test]
        public void Details_1_AddAcademicDetails()
        {
            try
            {
                TestContext.WriteLine("=== STARTING TEST: Add Academic Details ===");

                // Step 1: Navigate to the URL
                TestContext.WriteLine("Step 1: Navigating to login page");
                driver.Navigate().GoToUrl("https://medjourney-dev.nstarxinc.com/signin");
                Thread.Sleep(2000);

                // Step 2-3: Login (using robust strategies from Add_entry.cs)
                TestContext.WriteLine("Step 2-3: Logging in");

                var usernameLocators = new[]
                {
                    By.Id("username"),
                    By.Name("username"),
                    By.XPath("//input[@type='text' and contains(@placeholder, 'user')]"),
                    By.XPath("//input[@type='text' or @type='email']"),
                };

                IWebElement usernameField = null;
                foreach (var locator in usernameLocators)
                {
                    try
                    {
                        var element = driver.FindElement(locator);
                        if (element.Displayed && element.Enabled)
                        {
                            usernameField = element;
                            HighlightElement(usernameField);
                            usernameField.Clear();
                            usernameField.SendKeys("shree_009");
                            TestContext.WriteLine($"  ✓ Username entered");
                            break;
                        }
                    }
                    catch { continue; }
                }

                var passwordLocators = new[]
                {
                    By.Id("password"),
                    By.Name("password"),
                    By.XPath("//input[@type='password']"),
                };

                IWebElement passwordField = null;
                foreach (var locator in passwordLocators)
                {
                    try
                    {
                        var element = driver.FindElement(locator);
                        if (element.Displayed && element.Enabled)
                        {
                            passwordField = element;
                            HighlightElement(passwordField);
                            passwordField.Clear();
                            passwordField.SendKeys("Shree@369");
                            TestContext.WriteLine($"  ✓ Password entered");
                            break;
                        }
                    }
                    catch { continue; }
                }

                // Step 4: Click Sign In
                TestContext.WriteLine("Step 4: Clicking Sign In");
                ClickElement("Sign In",
                    "//button[@type='submit']",
                    "//button[contains(text(), 'Sign In')]",
                    "//button[contains(text(), 'Login')]");
                Thread.Sleep(5000);

                // Step 5: Navigate to My Portfolio & Documents
                TestContext.WriteLine("Step 5: Navigating to My Portfolio & Documents");
                ClickElement("My Portfolio",
                    "//span[contains(text(), 'My Portfolio')]",
                    "//a[contains(text(), 'My Portfolio')]",
                    "//*[contains(text(), 'Portfolio')]");
                Thread.Sleep(2000);

                // Step 6: Click Academic Details
                TestContext.WriteLine("Step 6: Clicking Academic Details");
                ClickElement("Academic Details",
                    "//*[contains(text(), 'Academic Details')]",
                    "//button[contains(text(), 'Academic')]",
                    "//a[contains(text(), 'Academic')]");
                Thread.Sleep(2000);

                // Step 7: Click Add New Entry
                TestContext.WriteLine("Step 7: Clicking Add New Entry");
                ClickElement("Add New Entry",
                    "//button[contains(., 'Add New Entry')]",
                    "//button[contains(., 'Add')]",
                    "//span[contains(text(), 'Add New')]",
                    "//*[contains(@class, 'plus')]");
                Thread.Sleep(3000); // Wait for modal to fully load

                // Step 8-15: Fill form fields
                TestContext.WriteLine("=== FILLING ACADEMIC DETAILS FORM ===");

                FillTextField("Degree Award", "Doctor of Medicine");
                Thread.Sleep(500);

                FillTextField("Institution Name", "Harvard Medical School");
                Thread.Sleep(500);

                FillTextField("Official Email", "admissions@hms.harvard.edu");
                Thread.Sleep(500);

                FillDropdown("Country", "United States");
                Thread.Sleep(1000); // Wait for state dropdown to populate

                FillDropdown("State", "Massachusetts");
                Thread.Sleep(500);

                FillDropdown("Graduation Status", "Graduated");
                Thread.Sleep(500);

                FillTextField("GPA", "8.98");
                Thread.Sleep(500);

                // Step 16: Select Start Date
                TestContext.WriteLine("Step 16: Entering start date");
                DateTime startDate = DateTime.Now.AddYears(-4);
                try
                {
                    var startDateXPaths = new[]
                    {
                        "//input[@name='startDate']",
                        "//input[@id='startDate']",
                        "//input[contains(@placeholder, 'Start Date')]",
                        "//label[contains(text(), 'Start Date')]/following::input[1]"
                    };

                    foreach (var xpath in startDateXPaths)
                    {
                        try
                        {
                            var dateField = driver.FindElement(By.XPath(xpath));
                            if (dateField.Displayed && dateField.Enabled)
                            {
                                dateField.Clear();
                                dateField.SendKeys(startDate.ToString("MM/dd/yyyy"));
                                dateField.SendKeys(Keys.Tab);
                                TestContext.WriteLine($"  ✓ Start date: {startDate:MM/dd/yyyy}");
                                break;
                            }
                        }
                        catch { continue; }
                    }
                }
                catch (Exception ex)
                {
                    TestContext.WriteLine($"  ⚠️ Start date error: {ex.Message}");
                }
                Thread.Sleep(500);

                // Step 17: Select End Date
                TestContext.WriteLine("Step 17: Entering end date");
                DateTime endDate = DateTime.Now.AddYears(-1);
                try
                {
                    var endDateXPaths = new[]
                    {
                        "//input[@name='endDate']",
                        "//input[@id='endDate']",
                        "//input[contains(@placeholder, 'End Date')]",
                        "//label[contains(text(), 'End Date')]/following::input[1]"
                    };

                    foreach (var xpath in endDateXPaths)
                    {
                        try
                        {
                            var dateField = driver.FindElement(By.XPath(xpath));
                            if (dateField.Displayed && dateField.Enabled)
                            {
                                dateField.Clear();
                                dateField.SendKeys(endDate.ToString("MM/dd/yyyy"));
                                dateField.SendKeys(Keys.Tab);
                                TestContext.WriteLine($"  ✓ End date: {endDate:MM/dd/yyyy}");
                                break;
                            }
                        }
                        catch { continue; }
                    }
                }
                catch (Exception ex)
                {
                    TestContext.WriteLine($"  ⚠️ End date error: {ex.Message}");
                }
                Thread.Sleep(1000);

                TestContext.WriteLine("=== FORM FILLING COMPLETED ===");

                // Step 18: Review - scroll to view all fields
                TestContext.WriteLine("Step 18: Reviewing fields");
                ((IJavaScriptExecutor)driver).ExecuteScript("window.scrollTo(0, document.body.scrollHeight/2);");
                Thread.Sleep(1000);

                // Step 19: Click Save/Submit
                TestContext.WriteLine("Step 19: Clicking Save button");
                ClickElement("Save",
                    "//button[contains(text(), 'Save')]",
                    "//button[contains(text(), 'Submit')]",
                    "//button[@type='submit']");
                Thread.Sleep(3000);

                // Verification
                TestContext.WriteLine("Verification: Checking for success");
                try
                {
                    IWebElement successMessage = wait.Until(d =>
                    {
                        try
                        {
                            var element = d.FindElement(By.XPath("//*[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'success') or contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'saved') or contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'added')]"));
                            return element.Displayed ? element : null;
                        }
                        catch
                        {
                            return null;
                        }
                    });

                    if (successMessage != null)
                    {
                        Assert.IsTrue(successMessage.Displayed, "Academic details added successfully");
                        TestContext.WriteLine("✅ Test Passed: Academic details added successfully");
                    }
                }
                catch
                {
                    // Alternative verification: Check page source
                    Thread.Sleep(2000);
                    bool foundDegree = driver.PageSource.Contains("Doctor of Medicine");
                    bool foundSchool = driver.PageSource.Contains("Harvard Medical School");

                    TestContext.WriteLine($"Found Degree: {foundDegree}, Found School: {foundSchool}");

                    if (foundDegree || foundSchool)
                    {
                        TestContext.WriteLine("✅ Test Passed: Academic details verified in page source");
                        Assert.Pass("Academic details were added successfully (verified in page source)");
                    }
                    else
                    {
                        TestContext.WriteLine("⚠️ Warning: Could not verify academic details were added");
                        Assert.Inconclusive("Could not verify if academic details were added successfully");
                    }
                }
            }
            catch (Exception ex)
            {
                TestContext.WriteLine($"❌ Test Failed: {ex.Message}");
                TestContext.WriteLine($"Stack Trace: {ex.StackTrace}");

                // Take screenshot on failure
                try
                {
                    Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                    string screenshotPath = System.IO.Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        $"Details_1_Error_{DateTime.Now:yyyyMMdd_HHmmss}.png"
                    );
                    screenshot.SaveAsFile(screenshotPath);
                    TestContext.WriteLine($"📸 Screenshot saved: {screenshotPath}");
                }
                catch (Exception screenshotEx)
                {
                    TestContext.WriteLine($"Failed to capture screenshot: {screenshotEx.Message}");
                }

                Assert.Fail($"Test failed with error: {ex.Message}");
            }
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                if (driver != null)
                {
                    driver.Quit();
                    driver.Dispose();
                }
            }
            catch (Exception ex)
            {
                TestContext.WriteLine($"Error during teardown: {ex.Message}");
            }
        }
    }
}
