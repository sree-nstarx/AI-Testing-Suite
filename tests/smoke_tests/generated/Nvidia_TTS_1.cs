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
    public class Nvidia_TTS_1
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
        public void TestNvidiaTTS()
        {
            try
            {
                // Step 1: Click on the URL provided
                driver.Navigate().GoToUrl("https://build.nvidia.com/explore/discover");
                Thread.Sleep(3000);

                // Step 2: Click on Accept all the Cookies
                try
                {
                    IWebElement acceptCookies = wait.Until(drv =>
                    {
                        try
                        {
                            return drv.FindElement(By.XPath("//button[contains(text(), 'Accept') or contains(text(), 'accept')]"));
                        }
                        catch
                        {
                            return null;
                        }
                    });
                    if (acceptCookies != null && acceptCookies.Displayed)
                    {
                        acceptCookies.Click();
                        Thread.Sleep(2000);
                    }
                }
                catch (Exception)
                {
                    // Cookie banner might not appear
                }

                // Step 3: On top right corner find for Login button and click on it
                IWebElement loginButton = wait.Until(drv =>
                {
                    try
                    {
                        var element = drv.FindElement(By.XPath("//button[contains(text(), 'Login') or contains(text(), 'login') or contains(text(), 'Sign in') or contains(text(), 'LOG IN')]"));
                        if (element.Displayed) return element;
                    }
                    catch { }
                    try
                    {
                        var element = drv.FindElement(By.XPath("//a[contains(text(), 'Login') or contains(text(), 'login') or contains(text(), 'Sign in') or contains(text(), 'LOG IN')]"));
                        if (element.Displayed) return element;
                    }
                    catch { }
                    return null;
                });
                loginButton.Click();
                Thread.Sleep(3000);

                // Step 4: Enter the email id provided in the email id field and click on next
                IWebElement emailField = wait.Until(drv =>
                {
                    try
                    {
                        return drv.FindElement(By.XPath("//input[@type='email' or @name='email' or contains(@id, 'email') or contains(@placeholder, 'email')]"));
                    }
                    catch
                    {
                        return null;
                    }
                });
                emailField.Clear();
                emailField.SendKeys("sreelakshmi.kammakattu@nstarxinc.com");
                Thread.Sleep(1000);

                IWebElement nextButton = driver.FindElement(By.XPath("//button[contains(text(), 'Next') or contains(text(), 'next') or contains(text(), 'Continue') or @type='submit']"));
                nextButton.Click();
                Thread.Sleep(3000);

                // Step 5: Enter the password and click on login
                // Use retry logic to handle stale element issues
                int retries = 3;
                for (int i = 0; i < retries; i++)
                {
                    try
                    {
                        IWebElement passwordField = wait.Until(drv =>
                        {
                            try
                            {
                                var element = drv.FindElement(By.XPath("//input[@type='password' or @name='password' or contains(@id, 'password')]"));
                                if (element.Displayed && element.Enabled)
                                    return element;
                            }
                            catch { }
                            return null;
                        });
                        passwordField.Clear();
                        Thread.Sleep(300);
                        passwordField.SendKeys("ShreeKrishna@9");
                        Thread.Sleep(1000);
                        break; // Success, exit retry loop
                    }
                    catch (StaleElementReferenceException)
                    {
                        if (i == retries - 1) throw; // Last retry, re-throw exception
                        Thread.Sleep(500); // Wait before retry
                    }
                }

                IWebElement loginSubmitButton = wait.Until(drv =>
                {
                    try
                    {
                        return drv.FindElement(By.XPath("//button[contains(text(), 'Login') or contains(text(), 'Sign in') or contains(text(), 'Log in') or @type='submit']"));
                    }
                    catch
                    {
                        return null;
                    }
                });
                loginSubmitButton.Click();
                Thread.Sleep(5000);

                // Step 6: Click on the search bar and enter 'magpie-tts-multilingual'
                IWebElement searchBar = wait.Until(ExpectedConditions.ElementIsVisible(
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

                // Step 11: Enter the given text in the Text input field box
                IWebElement textInputField = wait.Until(drv =>
                {
                    try
                    {
                        return drv.FindElement(By.XPath("//textarea[contains(@placeholder, 'text') or contains(@placeholder, 'Text') or contains(@class, 'text')]"));
                    }
                    catch
                    {
                        return drv.FindElement(By.XPath("//input[@type='text' and (contains(@placeholder, 'text') or contains(@placeholder, 'Text'))]"));
                    }
                });
                textInputField.Clear();
                textInputField.SendKeys("Welcome to AI Testing Suite , our suite generates test case in .net with help of plain text as input and you can run the test cases from UI");
                Thread.Sleep(2000);

                // Step 12: Click on 'Run' and wait for 4 seconds
                IWebElement runButton = driver.FindElement(By.XPath("//button[contains(text(), 'Run') or contains(text(), 'run') or contains(text(), 'RUN')]"));
                runButton.Click();
                Thread.Sleep(4000);

                // Step 13: Click on Play button under the output and wait for 8 seconds or till the audio clip is played
                IWebElement playButton = wait.Until(drv =>
                {
                    try
                    {
                        return drv.FindElement(By.XPath("//button[contains(@aria-label, 'Play') or contains(@title, 'Play') or .//svg[contains(@class, 'play')]]"));
                    }
                    catch
                    {
                        return drv.FindElement(By.XPath("//*[contains(text(), 'Output') or contains(text(), 'output')]/following::button[1]"));
                    }
                });
                playButton.Click();
                Thread.Sleep(8000);

                // Expected Result: Text to speech
                Assert.Pass("Text to speech test completed successfully");
            }
            catch (Exception ex)
            {
                Assert.Fail($"Test failed with exception: {ex.Message}\nStack Trace: {ex.StackTrace}");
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