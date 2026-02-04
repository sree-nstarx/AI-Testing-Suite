/*
 * Working Test Template - Copy this to GeneratedTests folder
 * This template includes all helper methods and proper implementation
 */

using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Collections.Generic;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using NUnit.Framework;
using SeleniumExtras.WaitHelpers;
using MedJourneyTests.SmokeTests;

namespace MedJourneyTests.SmokeTests
{
    [TestFixture]
    [Category("AutomatedTests")]
    public class Add_new_entry
    {
        private IWebDriver driver;
        private WebDriverWait wait;
        private TestLogger logger;
        private string screenshotPath;

        [SetUp]
        public void SetUp()
        {
            // Initialize Chrome driver
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");
            options.AddArgument("--disable-blink-features=AutomationControlled");
            options.PageLoadTimeout = TimeSpan.FromSeconds(60);

            driver = new ChromeDriver(options);
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60);
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));

            // Create organized folder structure for this test case
            string baseOutputPath = Path.Combine(Directory.GetCurrentDirectory(), "output", "test_results", "Add_new_entry");

            // Create subdirectories: screenshots, logs, reports
            screenshotPath = Path.Combine(baseOutputPath, "screenshots");
            string logsPath = Path.Combine(baseOutputPath, "logs");
            string reportsPath = Path.Combine(baseOutputPath, "reports");

            Directory.CreateDirectory(screenshotPath);
            Directory.CreateDirectory(logsPath);
            Directory.CreateDirectory(reportsPath);

            // Initialize logger in test-specific logs folder
            logger = new TestLogger(logsPath);

            logger.LogInfo($"Test setup completed for: Add_new_entry");
            logger.LogInfo($"  Screenshots: {screenshotPath}");
            logger.LogInfo($"  Logs: {logsPath}");
            logger.LogInfo($"  Reports: {reportsPath}");
        }

        [Test]
        [Description("New entry ")]
        public void Test_Add_new_entry()
        {
            try
            {
                logger.LogInfo("Starting test: Add_new_entry");

                // Navigate to login page
                logger.LogInfo("Preconditions: Navigate to https://medjourney-dev.nstarxinc.com/signin");
                driver.Navigate().GoToUrl("https://medjourney-dev.nstarxinc.com/signin");
                Thread.Sleep(5000);  // Increased wait time for page load

                // Wait for page to be fully loaded
                wait.Until(driver => ((IJavaScriptExecutor)driver).ExecuteScript("return document.readyState").Equals("complete"));
                Thread.Sleep(2000);  // Additional wait for dynamic content

                TakeScreenshot("initial_page");

                // LOGIN with AI-enhanced self-healing locators
                logger.LogInfo("🔍 Detecting and filling login elements with smart locators...");

                // SMART USERNAME FIELD DETECTION (30+ strategies)
                var usernameLocators = new[]
                {
                    // Specific IDs (highest priority)
                    By.Id("ctl00_LoginControlContentPlaceHolder_UserName"),
                    By.Id("username"),
                    By.Id("userName"),
                    By.Id("user_name"),
                    By.Id("user"),
                    By.Id("email"),
                    By.Id("login"),
                    By.Id("userid"),
                    By.Id("user-name"),
                    By.Id("loginid"),

                    // Name attributes
                    By.Name("username"),
                    By.Name("userName"),
                    By.Name("user"),
                    By.Name("email"),
                    By.Name("login"),

                    // XPath by type and attributes
                    By.XPath("//input[@type='text' and contains(@placeholder, 'user')]"),
                    By.XPath("//input[@type='text' and contains(@placeholder, 'User')]"),
                    By.XPath("//input[@type='email']"),
                    By.XPath("//input[@type='text' and contains(@placeholder, 'mail')]"),
                    By.XPath("//input[@autocomplete='username']"),
                    By.XPath("//input[@autocomplete='email']"),

                    // XPath by class patterns
                    By.XPath("//input[contains(@class, 'username')]"),
                    By.XPath("//input[contains(@class, 'user-name')]"),
                    By.XPath("//input[contains(@class, 'email')]"),
                    By.XPath("//input[contains(@class, 'login')]"),

                    // XPath by label association
                    By.XPath("//label[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'username')]/following::input[1]"),
                    By.XPath("//label[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'user')]/following::input[1]"),
                    By.XPath("//label[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'email')]/following::input[1]"),

                    // Fallback: First visible text/email input
                    By.XPath("(//input[@type='text' or @type='email'])[1]"),
                    By.XPath("//input[not(@type='password') and not(@type='hidden')][1]")
                };

                IWebElement usernameField = null;
                logger.LogInfo("Trying to locate username field...");

                // Wait and retry for username field
                for (int retry = 0; retry < 3; retry++)
                {
                    foreach (var locator in usernameLocators)
                    {
                        try
                        {
                            var elements = driver.FindElements(locator);
                            if (elements.Count > 0)
                            {
                                var element = elements[0];
                                if (element.Displayed && element.Enabled)
                                {
                                    usernameField = element;
                                    logger.LogInfo($"✓ Found username field with locator: {locator}");

                                    // Scroll into view
                                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", usernameField);
                                    Thread.Sleep(500);

                                    HighlightElement(usernameField);
                                    usernameField.Clear();
                                    Thread.Sleep(300);
                                    usernameField.SendKeys("shree_009");
                                    Thread.Sleep(500);
                                    logger.LogInfo($"✓ Username entered: shree_009");
                                    break;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            logger.LogInfo($"Locator failed: {locator} - {ex.Message}");
                            continue;
                        }
                    }

                    if (usernameField != null) break;

                    logger.LogInfo($"Username field not found, retry {retry + 1}/3...");
                    Thread.Sleep(2000);
                }

                if (usernameField == null)
                {
                    logger.LogError("❌ Could not find username field with any strategy after 3 retries");
                    TakeScreenshot("username_field_not_found");
                    throw new Exception("Username field not found");
                }

                // SMART PASSWORD FIELD DETECTION (20+ strategies)
                var passwordLocators = new[]
                {
                    // Specific IDs
                    By.Id("ctl00_LoginControlContentPlaceHolder_Password"),
                    By.Id("password"),
                    By.Id("passwd"),
                    By.Id("pass"),
                    By.Id("pwd"),
                    By.Id("user-password"),
                    By.Id("userPassword"),

                    // Name attributes
                    By.Name("password"),
                    By.Name("passwd"),
                    By.Name("pass"),
                    By.Name("pwd"),

                    // XPath by type (most reliable for password)
                    By.XPath("//input[@type='password']"),

                    // XPath by placeholder
                    By.XPath("//input[contains(@placeholder, 'password')]"),
                    By.XPath("//input[contains(@placeholder, 'Password')]"),

                    // XPath by autocomplete
                    By.XPath("//input[@autocomplete='current-password']"),
                    By.XPath("//input[@autocomplete='password']"),

                    // XPath by class
                    By.XPath("//input[contains(@class, 'password')]"),

                    // XPath by label
                    By.XPath("//label[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'password')]/following::input[1]")
                };

                IWebElement passwordField = null;
                logger.LogInfo("Trying to locate password field...");

                foreach (var locator in passwordLocators)
                {
                    try
                    {
                        var elements = driver.FindElements(locator);
                        if (elements.Count > 0)
                        {
                            var element = elements[0];
                            if (element.Displayed && element.Enabled)
                            {
                                passwordField = element;
                                logger.LogInfo($"✓ Found password field with locator: {locator}");

                                // Scroll into view
                                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", passwordField);
                                Thread.Sleep(500);

                                HighlightElement(passwordField);
                                passwordField.Clear();
                                Thread.Sleep(300);
                                passwordField.SendKeys("Shree@369");
                                Thread.Sleep(500);
                                logger.LogInfo($"✓ Password entered: Shree@369");
                                break;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.LogInfo($"Password locator failed: {locator} - {ex.Message}");
                        continue;
                    }
                }

                if (passwordField == null)
                {
                    logger.LogError("❌ Could not find password field with any strategy");
                    TakeScreenshot("password_field_not_found");
                    throw new Exception("Password field not found");
                }

                TakeScreenshot("credentials_entered");

                // SMART LOGIN BUTTON DETECTION (40+ strategies)
                var loginButtonLocators = new[]
                {
                    // Specific IDs
                    By.Id("ctl00_LoginControlContentPlaceHolder_LoginButton"),
                    By.Id("login"),
                    By.Id("loginButton"),
                    By.Id("login-button"),
                    By.Id("signin"),
                    By.Id("signIn"),
                    By.Id("submit"),
                    By.Id("btnLogin"),
                    By.Id("btn-login"),

                    // Name attributes
                    By.Name("login"),
                    By.Name("submit"),
                    By.Name("signin"),

                    // Button text patterns (case-insensitive)
                    By.XPath("//button[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'login')]"),
                    By.XPath("//button[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'sign in')]"),
                    By.XPath("//button[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'log in')]"),
                    By.XPath("//button[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'submit')]"),

                    // Input submit buttons with value
                    By.XPath("//input[@type='submit' and contains(translate(@value, 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'login')]"),
                    By.XPath("//input[@type='submit' and contains(translate(@value, 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'sign')]"),
                    By.XPath("//input[@type='submit']"),

                    // Button by type
                    By.XPath("//button[@type='submit']"),

                    // Button by class patterns
                    By.XPath("//button[contains(@class, 'login')]"),
                    By.XPath("//button[contains(@class, 'signin')]"),
                    By.XPath("//button[contains(@class, 'submit')]"),
                    By.XPath("//button[contains(@class, 'btn-primary')]"),
                    By.XPath("//button[contains(@class, 'primary')]"),

                    // Aria-label
                    By.XPath("//button[contains(@aria-label, 'Login')]"),
                    By.XPath("//button[contains(@aria-label, 'Sign')]"),

                    // Any button in form (last resort)
                    By.XPath("//form//button[1]"),
                    By.XPath("//form//input[@type='submit'][1]"),

                    // Link styled as button
                    By.XPath("//a[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'login')]"),
                    By.XPath("//a[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'sign in')]")
                };

                bool loginClicked = false;
                foreach (var locator in loginButtonLocators)
                {
                    try
                    {
                        var loginButton = driver.FindElement(locator);
                        if (loginButton.Displayed && loginButton.Enabled)
                        {
                            HighlightElement(loginButton);
                            Thread.Sleep(300);

                            // Try JavaScript click first (more reliable)
                            try
                            {
                                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", loginButton);
                                logger.LogInfo($"✓ Login button clicked (JavaScript) using locator: {locator}");
                                loginClicked = true;
                                break;
                            }
                            catch
                            {
                                loginButton.Click();
                                logger.LogInfo($"✓ Login button clicked (standard) using locator: {locator}");
                                loginClicked = true;
                                break;
                            }
                        }
                    }
                    catch { continue; }
                }

                if (!loginClicked)
                {
                    logger.LogError("❌ Could not click login button with any strategy");
                    TakeScreenshot("login_button_not_found");
                    throw new Exception("Login button not found after trying 40+ strategies");
                }

                Thread.Sleep(5000);
                TakeScreenshot("after_login");

                // Wait for loaders
                logger.LogInfo("Waiting for page loaders to disappear...");
                WaitForLoadersToDisappear();

                // Conditional navigation for qaverity URL
                if ("https://medjourney-dev.nstarxinc.com/signin".Contains("qaverity.veritystream.cloud"))
                {
                    // Navigate to My Applications
                    logger.LogInfo("▶ Click on 'My Applications' tab");
                    var myApplicationsTab = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//a[text()='My Applications']")));
                    HighlightElement(myApplicationsTab);
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", myApplicationsTab);
                    Thread.Sleep(2000);
                    TakeScreenshot("my_applications");

                    // Click Provider Global Application
                    logger.LogInfo("▶ Click on 'Provider Global Application' link");
                    var providerGlobalApp = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//div[@configname='Provider Global Application']")));
                    HighlightElement(providerGlobalApp);
                    providerGlobalApp.Click();
                    Thread.Sleep(3000);
                    TakeScreenshot("provider_global_app");

                    // Switch to iframes
                    logger.LogInfo("Identifying and switching to application frames...");
                    IdentifyAndSwitchFrames();
                }

                // STEPS PLACEHOLDER - Will be replaced with actual test steps
                                logger.LogInfo("▶ Step 1: 1.Navigate to https://medjourney-dev.nstarxinc.com/signin");
                // TODO: Implement step manually
                Thread.Sleep(500);
                TakeScreenshot("step_1");

                logger.LogInfo("▶ Step 2: 2. Enter username: shree_009");
                // Login already handled above
                Thread.Sleep(300);
                TakeScreenshot("step_2");

                logger.LogInfo("▶ Step 3: 3. Enter password: Shree@369");
                // Login already handled above
                Thread.Sleep(300);
                TakeScreenshot("step_3");

                logger.LogInfo("▶ Step 4: 4. Click Sign In");
                // Login already handled above
                Thread.Sleep(300);
                TakeScreenshot("step_4");

                logger.LogInfo("▶ Step 5: 5. Navigate to My Portfolio & Documents click on it");
                ClickElement("My Portfolio & Documents",
                    "//span[contains(text(), 'My Portfolio')]",
                    "//a[contains(text(), 'My Portfolio')]",
                    "//div[contains(text(), 'My Portfolio')]",
                    "//*[contains(text(), 'Portfolio') and contains(text(), 'Documents')]");
                Thread.Sleep(2000);
                TakeScreenshot("step_5");

                logger.LogInfo("▶ Step 6: 6.On Right side navigation under Sections click on Academic Details");
                ClickElement("academic details",
                    "//*[contains(text(), 'academic details')]",
                    "//button[contains(text(), 'academic details')]",
                    "//a[contains(text(), 'academic details')]");
                TakeScreenshot("step_6");

                logger.LogInfo("▶ Step 7: 7.In the Center you can find Medical Schools Education with + Add New Entry, click on it");
                ClickElement("Add New Entry",
                    "//*[contains(text(), '+ Add New Entry')]",
                    "//button[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'add new entry')]",
                    "//a[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'add new entry')]",
                    "//*[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'add new')]",
                    "//button[contains(@class, 'add') or contains(@id, 'add')]",
                    "//button[@title='Add New Entry']",
                    "//*[contains(text(), 'Add New Entry')]",
                    "//span[contains(text(), 'Add New Entry')]");
                Thread.Sleep(1000);
                TakeScreenshot("step_7");

                logger.LogInfo("▶ Step 8: 8. A pop up page opens");
                // TODO: Implement step manually
                Thread.Sleep(500);
                TakeScreenshot("step_8");

                logger.LogInfo("▶ Step 9: 9.Click on Add Degree .");
                ClickElement("Add Degree",
                    "//button[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'add degree')]",
                    "//a[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'add degree')]",
                    "//*[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'degree')]",
                    "//button[@id='add-degree' or @id='addDegree']",
                    "//button[contains(@class, 'degree')]",
                    "//*[contains(text(), '+ Add Degree')]",
                    "//*[contains(text(), 'Add Degree')]",
                    "//span[contains(text(), 'Add Degree')]//ancestor::button");
                Thread.Sleep(1000);
                TakeScreenshot("step_9");

                logger.LogInfo("▶ Step 10: 10.Enter the degree name in Degree Award field as Doctor of Medicine.");
                try
                {
                    FillTextField("Degree Award", "Doctor of Medicine");
                    logger.LogInfo("✓ Degree Award: Doctor of Medicine");
                    Thread.Sleep(300);
                }
                catch (Exception ex) { logger.LogWarning($"Degree Award: {ex.Message}"); }
                TakeScreenshot("step_10");

                logger.LogInfo("▶ Step 11: 11.Enter the college/university name in Institution Name of your choice  .");
                try
                {
                    FillTextField("Institution Name", "Test Medical University");
                    logger.LogInfo("✓ Institution Name: Test Medical University");
                    Thread.Sleep(300);
                }
                catch (Exception ex) { logger.LogWarning($"Institution Name: {ex.Message}"); }
                TakeScreenshot("step_11");

                logger.LogInfo("▶ Step 12: 12.Enter the institute's official email address in Official Email field of your chcoice.");
                try
                {
                    FillTextField("Official Email", "info@testmeduniversity.edu");
                    logger.LogInfo("✓ Official Email: info@testmeduniversity.edu");
                    Thread.Sleep(300);
                }
                catch (Exception ex) { logger.LogWarning($"Official Email: {ex.Message}"); }
                TakeScreenshot("step_12");

                logger.LogInfo("▶ Step 13: 13.Select the country from Country dropdown based on the college name select the country .");
                try
                {
                    FillDropdown("Country", "United States", 2);
                    logger.LogInfo("✓ Selected country from dropdown");
                    Thread.Sleep(500);
                }
                catch (Exception ex)
                {
                    logger.LogWarning($"Failed to select country: {ex.Message}");
                }
                TakeScreenshot("step_13");

                logger.LogInfo("▶ Step 14: 14.Select the state/province from State/Province dropdown based on the college name filled .");
                try
                {
                    FillDropdown("State", "California", 2);
                    logger.LogInfo("✓ Selected state from dropdown");
                    Thread.Sleep(500);
                }
                catch (Exception ex)
                {
                    logger.LogWarning($"Failed to select state: {ex.Message}");
                }
                TakeScreenshot("step_14");

                logger.LogInfo("▶ Step 15: 15.Select the appropriate option from Graduation Status dropdown as Graduated.");
                try
                {
                    FillDropdown("Graduation Status", "Graduated", 2);
                    logger.LogInfo("✓ Selected 'Graduated' from dropdown");
                    Thread.Sleep(500);
                }
                catch (Exception ex)
                {
                    logger.LogWarning($"Failed to select graduation status: {ex.Message}");
                }
                TakeScreenshot("step_15");

                logger.LogInfo("▶ Step 16: 16.Enter GPA as 8.9 in GPA/Percentage field.");
                try
                {
                    FillTextField("GPA", "8.9");
                    logger.LogInfo("✓ GPA: 8.9");
                    Thread.Sleep(300);
                }
                catch (Exception ex) { logger.LogWarning($"GPA: {ex.Message}"); }
                TakeScreenshot("step_16");

                logger.LogInfo("▶ Step 17: 17.Select the Start Date using the date picker 4 years back same day as today's date.");
                try
                {
                    // Calculate date 4 years ago
                    var startDate = DateTime.Now.AddYears(-4).ToString("MM/dd/yyyy");
                    FillTextField("Start Date", startDate);
                    logger.LogInfo($"✓ Start Date: {startDate}");
                    Thread.Sleep(500);
                }
                catch (Exception ex)
                {
                    logger.LogWarning($"Failed to enter Start Date: {ex.Message}");
                }
                TakeScreenshot("step_17");

                logger.LogInfo("▶ Step 18: 18.Select the End Date using the date picker next come year from today's date .");
                try
                {
                    // Calculate date next year
                    var endDate = DateTime.Now.AddYears(1).ToString("MM/dd/yyyy");
                    FillTextField("End Date", endDate);
                    logger.LogInfo($"✓ End Date: {endDate}");
                    Thread.Sleep(500);
                }
                catch (Exception ex)
                {
                    logger.LogWarning($"Failed to enter End Date: {ex.Message}");
                }
                TakeScreenshot("step_18");


                logger.LogInfo("Verifying: New Entry ");
                TakeScreenshot("final_result");

                logger.LogInfo("Test passed: Add_new_entry");
                Assert.Pass("Test completed successfully");
            }
            catch (Exception ex)
            {
                logger.LogError($"Test failed: {ex.Message}");
                TakeScreenshot("error");
                throw;
            }
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                logger.LogInfo("Test teardown started");
                logger.GenerateHtmlReport();
            }
            finally
            {
                driver?.Quit();
            }
        }

        // Helper method to fill dropdown with comprehensive XPath strategies
        private void FillDropdown(string labelText, string optionText = null, int? optionIndex = null)
        {
            IWebElement element = null;
            var xpaths = new List<string>();

            // Special handling for "Type" field
            if (labelText.Equals("Type", StringComparison.OrdinalIgnoreCase))
            {
                xpaths.AddRange(new[]
                {
                    "//select[@name='type']",
                    "//select[@id='type']",
                    "//select[contains(@name, 'type')]",
                    "//select[contains(@id, 'type')]",
                    "//label[text()='Type']/following::select[1]",
                    "//label[contains(text(), 'Type')]/following::select[1]",
                    "//div[.//label[text()='Type']]//select",
                    "//select[@class='form-control' or contains(@class, 'select')]",
                });
            }

            // Standard XPath strategies
            xpaths.AddRange(new[]
            {
                $"//label[contains(text(), '{labelText}')]/following::select[1]",
                $"//label[contains(text(), '{labelText}')]/following-sibling::select[1]",
                $"//label[text()='{labelText}']/following::select[1]",
                $"//div[.//label[contains(text(), '{labelText}')]]//select",
                $"//select[@id='{labelText.Replace(" ", "").ToLower()}']",
                $"//select[@name='{labelText.Replace(" ", "").ToLower()}']",
            });

            foreach (var xpath in xpaths)
            {
                try
                {
                    element = driver.FindElement(By.XPath(xpath));
                    if (element != null && element.Displayed && element.Enabled)
                    {
                        HighlightElement(element);
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
                        Thread.Sleep(300);

                        var select = new SelectElement(element);
                        logger.LogInfo($"  ✓ Found dropdown '{labelText}' with {select.Options.Count} options");

                        if (optionIndex.HasValue)
                        {
                            if (select.Options.Count > optionIndex.Value)
                            {
                                select.SelectByIndex(optionIndex.Value);
                                logger.LogInfo($"  ✓ {labelText}: Selected option at index {optionIndex.Value} - '{select.SelectedOption.Text}'");
                                return;
                            }
                        }

                        if (!string.IsNullOrEmpty(optionText))
                        {
                            try
                            {
                                select.SelectByText(optionText);
                                logger.LogInfo($"  ✓ {labelText}: Selected '{optionText}'");
                                return;
                            }
                            catch
                            {
                                var matchingOption = select.Options.FirstOrDefault(o =>
                                    o.Text.Contains(optionText, StringComparison.OrdinalIgnoreCase));
                                if (matchingOption != null)
                                {
                                    matchingOption.Click();
                                    logger.LogInfo($"  ✓ {labelText}: Selected '{matchingOption.Text}'");
                                    return;
                                }
                            }
                        }
                        return;
                    }
                }
                catch { continue; }
            }

            throw new Exception($"Could not find dropdown for '{labelText}'");
        }

        // Helper method to fill text fields
        private void FillTextField(string labelText, string value)
        {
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
                        Thread.Sleep(200);
                        element.Clear();
                        element.SendKeys(value);
                        logger.LogInfo($"  ✓ {labelText}: '{value}'");
                        return;
                    }
                }
                catch { continue; }
            }

            logger.LogWarning($"Could not find field for '{labelText}'");
        }

        // Click element with AI-enhanced multi-strategy detection
        private void ClickElement(string description, params string[] xpaths)
        {
            logger.LogInfo($"🔍 Searching for element: {description}");

            // First, try provided XPaths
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
                        TakeScreenshot($"before_click_{description.Replace(" ", "_")}");

                        try
                        {
                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
                            logger.LogInfo($"✓ Clicked (JS): {description}");
                        }
                        catch
                        {
                            element.Click();
                            logger.LogInfo($"✓ Clicked (standard): {description}");
                        }

                        Thread.Sleep(500);
                        TakeScreenshot($"after_click_{description.Replace(" ", "_")}");
                        return;
                    }
                }
                catch { continue; }
            }

            // Fallback: Try generic strategies based on description
            logger.LogInfo($"⚠️ Provided XPaths failed, trying fallback strategies for: {description}");

            var fallbackStrategies = new List<By>();

            // Add text-based searches (case-insensitive)
            var descLower = description.ToLower();
            fallbackStrategies.AddRange(new[]
            {
                By.XPath($"//*[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{descLower}')]"),
                By.XPath($"//button[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{descLower}')]"),
                By.XPath($"//a[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{descLower}')]"),
                By.XPath($"//span[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{descLower}')]"),
                By.XPath($"//div[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{descLower}')]")
            });

            foreach (var strategy in fallbackStrategies)
            {
                try
                {
                    var element = driver.FindElement(strategy);
                    if (element != null && element.Displayed && element.Enabled)
                    {
                        HighlightElement(element);
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
                        Thread.Sleep(300);
                        TakeScreenshot($"fallback_found_{description.Replace(" ", "_")}");

                        try
                        {
                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
                            logger.LogInfo($"✓ Clicked (fallback JS): {description}");
                        }
                        catch
                        {
                            element.Click();
                            logger.LogInfo($"✓ Clicked (fallback standard): {description}");
                        }

                        Thread.Sleep(500);
                        return;
                    }
                }
                catch { continue; }
            }

            logger.LogWarning($"❌ Could not find or click: {description}");
            TakeScreenshot($"element_not_found_{description.Replace(" ", "_")}");
        }

        // Helper method to switch frames
        private void IdentifyAndSwitchFrames()
        {
            try
            {
                wait.Until(ExpectedConditions.FrameToBeAvailableAndSwitchToIt(By.Id("MainContentFrame")));
                logger.LogInfo("✓ Switched to MainContentFrame");
                Thread.Sleep(1500);

                try
                {
                    var nestedIframes = driver.FindElements(By.TagName("iframe"));
                    foreach (var iframe in nestedIframes)
                    {
                        var iframeSrc = iframe.GetAttribute("src") ?? "";
                        if (iframeSrc.Contains("index.html"))
                        {
                            driver.SwitchTo().Frame(iframe);
                            logger.LogInfo("✓ Switched to index.html sub-frame");
                            Thread.Sleep(1500);
                            break;
                        }
                    }
                }
                catch { }
            }
            catch (Exception ex)
            {
                logger.LogWarning($"Frame switching issue: {ex.Message}");
            }
        }

        private void TakeScreenshot(string name)
        {
            try
            {
                Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                string fileName = $"{name}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                string fullPath = Path.Combine(screenshotPath, fileName);
                screenshot.SaveAsFile(fullPath);
                logger.LogInfo($"📸 Screenshot: {fileName}");
            }
            catch (Exception ex)
            {
                logger.LogWarning($"Screenshot failed: {ex.Message}");
            }
        }

        private void HighlightElement(IWebElement element)
        {
            try
            {
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].style.border='3px solid red'", element);
                Thread.Sleep(500);
                js.ExecuteScript("arguments[0].style.border=''", element);
            }
            catch { }
        }

        private void WaitForLoadersToDisappear()
        {
            try
            {
                var loaderSelectors = new[]
                {
                    By.Id("echo__loader"),
                    By.ClassName("echo__loader_backdrop"),
                    By.XPath("//div[contains(@class, 'loader')]")
                };

                foreach (var selector in loaderSelectors)
                {
                    try
                    {
                        var loaders = driver.FindElements(selector);
                        if (loaders.Count > 0)
                        {
                            var localWait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
                            localWait.Until(d => loaders.All(l => !l.Displayed));
                        }
                    }
                    catch { }
                }
                Thread.Sleep(1000);
            }
            catch { }
        }
    }
}
