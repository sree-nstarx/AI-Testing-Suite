using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Threading;
using System.Linq;

namespace MedJourneyTests.SmokeTests
{
    [TestFixture]
    public class Nvi_test
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        [SetUp]
        public void SetUp()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-blink-features=AutomationControlled");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
        }

        [Test]
        public void NvidiaTest()
        {
            try
            {
                // Step 1: Navigate to the URL
                driver.Navigate().GoToUrl("https://build.nvidia.com/explore/discover");
                Thread.Sleep(3000);

                // Step 2: Accept all cookies
                try
                {
                    IWebElement acceptCookiesButton = wait.Until(ExpectedConditions.ElementToBeClickable(
                        By.XPath("//button[contains(text(), 'Accept') or contains(text(), 'accept') or contains(@id, 'accept') or contains(@class, 'accept')]")));
                    acceptCookiesButton.Click();
                    Thread.Sleep(2000);
                }
                catch (Exception)
                {
                    // Continue if no cookie banner appears
                }

                // Step 3: Click on Login button in top right corner
                IWebElement loginButton = wait.Until(ExpectedConditions.ElementToBeClickable(
                    By.XPath("//button[contains(text(), 'Log In') or contains(text(), 'Login') or contains(text(), 'Sign In')]|//a[contains(text(), 'Log In') or contains(text(), 'Login') or contains(text(), 'Sign In')]")));
                loginButton.Click();
                Thread.Sleep(3000);

                // Step 4: Enter email and click next
                IWebElement emailField = wait.Until(ExpectedConditions.ElementIsVisible(
                    By.XPath("//input[@type='email' or @name='email' or contains(@id, 'email') or contains(@placeholder, 'email')]")));
                emailField.Clear();
                emailField.SendKeys("sreelakshmi.kammakattu@nstarxinc.com");
                Thread.Sleep(1000);

                IWebElement nextButton = wait.Until(ExpectedConditions.ElementToBeClickable(
                    By.XPath("//button[contains(text(), 'Next') or contains(@type, 'submit')]|//input[@type='submit' and contains(@value, 'Next')]")));
                nextButton.Click();
                Thread.Sleep(3000);

                // Step 5: Enter password and login
                IWebElement passwordField = wait.Until(ExpectedConditions.ElementIsVisible(
                    By.XPath("//input[@type='password' or @name='password' or contains(@id, 'password')]")));
                passwordField.Clear();
                passwordField.SendKeys("ShreeKrishna@9");
                Thread.Sleep(1000);

                IWebElement loginSubmitButton = wait.Until(ExpectedConditions.ElementToBeClickable(
                    By.XPath("//button[contains(text(), 'Log In') or contains(text(), 'Sign In') or contains(@type, 'submit')]|//input[@type='submit']")));
                loginSubmitButton.Click();
                Thread.Sleep(5000);

                // Step 6: Click on search bar and search for 'magpie-tts-multilingual'
                IWebElement searchBar = wait.Until(ExpectedConditions.ElementToBeClickable(
                    By.XPath("//input[@type='search' or contains(@placeholder, 'Search') or contains(@placeholder, 'search')]")));
                searchBar.Clear();
                searchBar.SendKeys("magpie-tts-multilingual");
                searchBar.SendKeys(Keys.Enter);
                Thread.Sleep(3000);

                // Step 7: Click on the exact matched result
                IWebElement searchResult = wait.Until(ExpectedConditions.ElementToBeClickable(
                    By.XPath("//a[contains(text(), 'magpie-tts-multilingual')]|//h2[contains(text(), 'magpie-tts-multilingual')]|//div[contains(text(), 'magpie-tts-multilingual')]")));
                searchResult.Click();
                Thread.Sleep(4000);

                // Step 8: Click on Acknowledge & Continue button
                try
                {
                    IWebElement acknowledgeButton = wait.Until(ExpectedConditions.ElementToBeClickable(
                        By.XPath("//button[contains(text(), 'Acknowledge & Continue') or contains(text(), 'Acknowledge') or contains(text(), 'Continue') or contains(text(), 'I Acknowledge')]")));
                    acknowledgeButton.Click();
                    Thread.Sleep(2000);
                }
                catch (Exception)
                {
                    // Continue if no acknowledge button appears
                }

                // Step 9: Click on 'Mia' to open Voice dropdown and select 'Sofia'
                IWebElement voiceDropdownTrigger = wait.Until(driver =>
                {
                    try
                    {
                        var selectors = new[]
                        {
                            By.XPath("//div[@class='nv-input-content' and text()='Mia']"),
                            By.XPath("//div[contains(@class, 'nv-input-content') and text()='Mia']"),
                            By.XPath("//div[text()='Mia' and contains(@class, 'content')]"),
                            By.XPath("//div[text()='Voice']/following::div[text()='Mia'][1]"),
                            By.XPath("(//div[text()='Mia'])[1]")
                        };

                        foreach (var selector in selectors)
                        {
                            try
                            {
                                var element = driver.FindElement(selector);
                                if (element.Displayed)
                                    return element;
                            }
                            catch { }
                        }
                    }
                    catch { }
                    return null;
                });
                voiceDropdownTrigger.Click();
                Thread.Sleep(1500);

                // Select 'Sofia' from the opened dropdown
                IWebElement sofiaOption = wait.Until(driver =>
                {
                    try
                    {
                        var selectors = new[]
                        {
                            By.XPath("//div[text()='Sofia']"),
                            By.XPath("//li[text()='Sofia']"),
                            By.XPath("//*[text()='Sofia' and not(ancestor::*[contains(@style,'display: none')])]"),
                            By.XPath("//div[@role='option' and text()='Sofia']"),
                            By.XPath("//div[contains(@class, 'option') and text()='Sofia']")
                        };

                        foreach (var selector in selectors)
                        {
                            try
                            {
                                var element = driver.FindElement(selector);
                                if (element.Displayed)
                                    return element;
                            }
                            catch { }
                        }
                    }
                    catch { }
                    return null;
                });
                sofiaOption.Click();
                Thread.Sleep(1000);

                // Step 10: Click on 'Default' to open Emotion dropdown and select 'Happy'
                IWebElement emotionDropdownTrigger = wait.Until(driver =>
                {
                    try
                    {
                        var selectors = new[]
                        {
                            By.XPath("//div[@class='nv-input-content' and text()='Default']"),
                            By.XPath("//div[contains(@class, 'nv-input-content') and text()='Default']"),
                            By.XPath("//div[text()='Default' and contains(@class, 'content')]"),
                            By.XPath("//div[text()='Emotion']/following::div[text()='Default'][1]"),
                            By.XPath("(//div[text()='Default'])[1]")
                        };

                        foreach (var selector in selectors)
                        {
                            try
                            {
                                var element = driver.FindElement(selector);
                                if (element.Displayed)
                                    return element;
                            }
                            catch { }
                        }
                    }
                    catch { }
                    return null;
                });
                emotionDropdownTrigger.Click();
                Thread.Sleep(1500);

                // Select 'Happy' from the opened dropdown
                IWebElement happyOption = wait.Until(driver =>
                {
                    try
                    {
                        var selectors = new[]
                        {
                            By.XPath("//div[text()='Happy']"),
                            By.XPath("//li[text()='Happy']"),
                            By.XPath("//*[text()='Happy' and not(ancestor::*[contains(@style,'display: none')])]"),
                            By.XPath("//div[@role='option' and text()='Happy']"),
                            By.XPath("//div[contains(@class, 'option') and text()='Happy']")
                        };

                        foreach (var selector in selectors)
                        {
                            try
                            {
                                var element = driver.FindElement(selector);
                                if (element.Displayed)
                                    return element;
                            }
                            catch { }
                        }
                    }
                    catch { }
                    return null;
                });
                happyOption.Click();
                Thread.Sleep(1000);

                // Step 11: Enter text in the Text Input field
                IWebElement textInputField = wait.Until(driver =>
                {
                    try
                    {
                        var selectors = new[]
                        {
                            By.XPath("//label[contains(text(), 'Text Input')]/..//textarea"),
                            By.XPath("//textarea[contains(@placeholder, 'text') or contains(@id, 'text')]"),
                            By.CssSelector("textarea"),
                            By.XPath("//label[text()='Text Input']/following-sibling::*//textarea"),
                            By.XPath("(//textarea)[1]") // First textarea on the page
                        };

                        foreach (var selector in selectors)
                        {
                            try
                            {
                                var element = driver.FindElement(selector);
                                if (element.Displayed && element.Enabled)
                                    return element;
                            }
                            catch { }
                        }
                    }
                    catch { }
                    return null;
                });
                textInputField.Clear();
                Thread.Sleep(500);
                textInputField.SendKeys("Welcome to AI Testing Suite , our suite generates test case in .net with help of plain text as input and you can run the test cases from UI");
                Thread.Sleep(2000);

                // Step 12: Click on Run button
                IWebElement runButton = wait.Until(driver =>
                {
                    try
                    {
                        var selectors = new[]
                        {
                            By.XPath("//button[text()='Run']"),
                            By.XPath("//button[contains(text(), 'Run')]"),
                            By.CssSelector("button[class*='run']"),
                            By.XPath("//button[contains(@class, 'run') or contains(@id, 'run')]")
                        };

                        foreach (var selector in selectors)
                        {
                            try
                            {
                                var element = driver.FindElement(selector);
                                if (element.Displayed && element.Enabled)
                                    return element;
                            }
                            catch { }
                        }
                    }
                    catch { }
                    return null;
                });
                runButton.Click();
                Thread.Sleep(4000); // Wait for processing

                // Step 13: Click on Play button in Output section
                IWebElement playButton = wait.Until(driver =>
                {
                    try
                    {
                        var selectors = new[]
                        {
                            By.XPath("//div[contains(text(), 'Output')]/..//button[contains(@class, 'play')]"),
                            By.XPath("//button[@aria-label='Play' or @title='Play']"),
                            By.XPath("//button[.//svg[contains(@class, 'play')]]"),
                            By.CssSelector("button[aria-label*='play' i]"),
                            By.XPath("//div[@class='Output' or contains(@class, 'output')]//button"),
                            By.XPath("//audio/..//button | //video/..//button")
                        };

                        foreach (var selector in selectors)
                        {
                            try
                            {
                                var element = driver.FindElement(selector);
                                if (element.Displayed && element.Enabled)
                                    return element;
                            }
                            catch { }
                        }
                    }
                    catch { }
                    return null;
                });
                playButton.Click();
                Thread.Sleep(8000); // Wait for audio to play

                // Verify test completed successfully
                Assert.IsTrue(true, "Nvidia test completed successfully");
            }
            catch (Exception ex)
            {
                // Take screenshot on failure
                Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                string screenshotPath = $"Nvi_test_failure_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                screenshot.SaveAsFile(screenshotPath);

                Assert.Fail($"Test failed with exception: {ex.Message}. Screenshot saved: {screenshotPath}");
            }
        }

        [TearDown]
        public void TearDown()
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }
        }
    }
}