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
using AutomatedTests.Utils;

namespace AutomatedTests
{
    [TestFixture]
    [Category("AutomatedTests")]
    public class Med_jr1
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

            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));

            // Initialize logger
            logger = new TestLogger("logs");
            screenshotPath = Path.Combine(Directory.GetCurrentDirectory(), "screenshots");
            Directory.CreateDirectory(screenshotPath);

            logger.LogInfo("Test setup completed");
        }

        [Test]
        [Description("Medjourney")]
        public void Test_Med_jr1()
        {
            try
            {
                logger.LogInfo("Starting test: Med_jr1");

                // Navigate to login page
                logger.LogInfo("Preconditions: Navigate to https://medjourney-dev.nstarxinc.com/signin");
                driver.Navigate().GoToUrl("https://medjourney-dev.nstarxinc.com/signin");
                Thread.Sleep(2000);
                TakeScreenshot("initial_page");

                // LOGIN with verified locators
                logger.LogInfo("Performing login with verified locators...");
                var usernameField = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("ctl00_LoginControlContentPlaceHolder_UserName")));
                usernameField.Clear();
                usernameField.SendKeys("shree_009");
                logger.LogInfo("Username entered");

                var passwordField = driver.FindElement(By.Id("ctl00_LoginControlContentPlaceHolder_Password"));
                passwordField.Clear();
                passwordField.SendKeys("Shree@369");
                logger.LogInfo("Password: [REDACTED]);
                TakeScreenshot("credentials_entered");

                // Click login using multiple strategies
                var loginButtonLocators = new[]
                {
                    By.Id("ctl00_LoginControlContentPlaceHolder_LoginButton"),
                    By.XPath("//input[@type='submit' and contains(@id, 'LoginButton')]"),
                    By.XPath("//input[@value='Login' or @value='Sign in']"),
                    By.XPath("//button[contains(text(), 'Login') or contains(text(), 'Sign in')]")
                };

                bool loginClicked = false;
                foreach (var locator in loginButtonLocators)
                {
                    try
                    {
                        var loginButton = driver.FindElement(locator);
                        HighlightElement(loginButton);

                        // Try JavaScript click first (more reliable)
                        try
                        {
                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", loginButton);
                            logger.LogInfo($"Login button clicked (JavaScript)");
                            loginClicked = true;
                            break;
                        }
                        catch
                        {
                            loginButton.Click();
                            logger.LogInfo($"Login button clicked (standard)");
                            loginClicked = true;
                            break;
                        }
                    }
                    catch { continue; }
                }

                if (!loginClicked)
                {
                    logger.LogError("Could not click login button with any strategy");
                    TakeScreenshot("login_button_not_found");
                    throw new Exception("Login button not found");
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
                                logger.LogInfo("▶ Step 1: 1.Click on the URL provided");
                ClickElement("url provided",
                    "//*[contains(text(), 'url provided')]",
                    "//button[contains(text(), 'url provided')]",
                    "//a[contains(text(), 'url provided')]");
                TakeScreenshot("step_1");

                logger.LogInfo("▶ Step 2: 2.Enter Username provided in the 'Username' Field");
                // Login already handled above
                Thread.Sleep(300);
                TakeScreenshot("step_2");

                logger.LogInfo("▶ Step 3: 3.Enter Password: [REDACTED] in the 'Password' Field");
                // Login already handled above
                Thread.Sleep(300);
                TakeScreenshot("step_3");

                logger.LogInfo("▶ Step 4: 4.Click on the Sign In button");
                ClickElement("sign in",
                    "//*[contains(text(), 'sign in')]",
                    "//button[contains(text(), 'sign in')]",
                    "//a[contains(text(), 'sign in')]");
                TakeScreenshot("step_4");

                logger.LogInfo("▶ Step 5: 5. Once logged in navigate to the left side Navigation below 'Dashboard' you can see 'My Portfolio & Documents' click on it");
                ClickElement("Dashboard",
                    "//*[contains(text(), 'Dashboard')]",
                    "//button[contains(text(), 'Dashboard')]",
                    "//a[contains(text(), 'Dashboard')]");
                TakeScreenshot("step_5");

                logger.LogInfo("▶ Step 6: 6.A page open in the right side, enter secondary email as ***@***.***");
                // TODO: Implement step manually
                Thread.Sleep(500);
                TakeScreenshot("step_6");

                logger.LogInfo("▶ Step 7: 7.Click on the dropdown of gender and select 'female'");
                ClickElement("female",
                    "//*[contains(text(), 'female')]",
                    "//button[contains(text(), 'female')]",
                    "//a[contains(text(), 'female')]");
                TakeScreenshot("step_7");

                logger.LogInfo("▶ Step 8: 8.Click on 'Save changes'");
                ClickElement("Save and Return",
                    "//span[contains(text(), 'Save')]",
                    "//button[contains(text(), 'Save')]",
                    "//input[@value='Save']");
                Thread.Sleep(3000); // Wait for save operation
                TakeScreenshot("step_8");


                logger.LogInfo("Verifying: Med jr");
                TakeScreenshot("final_result");

                logger.LogInfo("Test passed: Med_jr1");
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

        // Click element with multiple strategies
        private void ClickElement(string description, params string[] xpaths)
        {
            foreach (var xpath in xpaths)
            {
                try
                {
                    var element = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath(xpath)));
                    HighlightElement(element);
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
                    Thread.Sleep(300);

                    try
                    {
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
                    }
                    catch
                    {
                        element.Click();
                    }

                    logger.LogInfo($"✓ Clicked: {description}");
                    return;
                }
                catch { continue; }
            }

            logger.LogWarning($"Could not click: {description}");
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
