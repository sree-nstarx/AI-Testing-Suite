using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;
using SeleniumExtras.WaitHelpers;

namespace NvidiaTests
{
    [TestFixture]
    public class Nvidia_test
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        [SetUp]
        public void SetUp()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-blink-features=AutomationControlled");
            options.AddArgument("--disable-notifications");
            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60);
        }

        [Test]
        public void TestNvidiaLogin()
        {
            try
            {
                // Step 1: Click on the URL given
                driver.Navigate().GoToUrl("https://build.nvidia.com/explore/discover");
                System.Threading.Thread.Sleep(3000);

                // Step 2: On top right corner find for Login button and click on it
                try
                {
                    IWebElement loginButton = wait.Until(d =>
                    {
                        try
                        {
                            return d.FindElement(By.XPath("//button[contains(text(), 'Login') or contains(text(), 'Log in') or contains(text(), 'Sign in') or contains(@aria-label, 'Login')]"));
                        }
                        catch
                        {
                            try
                            {
                                return d.FindElement(By.XPath("//a[contains(text(), 'Login') or contains(text(), 'Log in') or contains(text(), 'Sign in')]"));
                            }
                            catch
                            {
                                return d.FindElement(By.CssSelector("button[data-testid*='login'], a[data-testid*='login'], button.login, a.login"));
                            }
                        }
                    });
                    loginButton.Click();
                    System.Threading.Thread.Sleep(2000);
                }
                catch
                {
                    // Try alternative locators
                    IWebElement loginButton = driver.FindElement(By.XPath("//button | //a[contains(translate(., 'LOGIN', 'login'), 'login') or contains(translate(., 'SIGNIN', 'signin'), 'sign in')]"));
                    loginButton.Click();
                    System.Threading.Thread.Sleep(2000);
                }

                // Step 3: Enter the email id provided in the email id field
                IWebElement emailField = wait.Until(d =>
                {
                    try
                    {
                        return d.FindElement(By.XPath("//input[@type='email' or @name='email' or @id='email' or contains(@placeholder, 'email') or contains(@placeholder, 'Email')]"));
                    }
                    catch
                    {
                        try
                        {
                            return d.FindElement(By.CssSelector("input[type='email'], input[name='email'], input#email"));
                        }
                        catch
                        {
                            return d.FindElement(By.XPath("//input[contains(@id, 'email') or contains(@name, 'email')]"));
                        }
                    }
                });
                emailField.Clear();
                emailField.SendKeys("sreelakshmi.kammakattu@nstarxinc.com");
                System.Threading.Thread.Sleep(1000);

                // Click Next or Continue button if present
                try
                {
                    IWebElement nextButton = driver.FindElement(By.XPath("//button[contains(text(), 'Next') or contains(text(), 'Continue') or @type='submit']"));
                    nextButton.Click();
                    System.Threading.Thread.Sleep(2000);
                }
                catch
                {
                    // If no Next button, continue
                }

                // Step 4: If asked for password enter the password
                try
                {
                    IWebElement passwordField = wait.Until(d =>
                    {
                        try
                        {
                            return d.FindElement(By.XPath("//input[@type='password' or @name='password' or @id='password' or contains(@placeholder, 'password') or contains(@placeholder, 'Password')]"));
                        }
                        catch
                        {
                            return d.FindElement(By.CssSelector("input[type='password'], input[name='password'], input#password"));
                        }
                    });
                    passwordField.Clear();
                    passwordField.SendKeys("ShreeKrishna@9");
                    System.Threading.Thread.Sleep(1000);

                    // Click Sign In or Login button
                    try
                    {
                        IWebElement signInButton = driver.FindElement(By.XPath("//button[@type='submit' or contains(text(), 'Sign in') or contains(text(), 'Log in') or contains(text(), 'Login')]"));
                        signInButton.Click();
                        System.Threading.Thread.Sleep(5000);
                    }
                    catch
                    {
                        passwordField.SendKeys(Keys.Enter);
                        System.Threading.Thread.Sleep(5000);
                    }
                }
                catch
                {
                    // Password field not found, continue
                    System.Threading.Thread.Sleep(3000);
                }

                // Wait for page to load after login
                wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState").Equals("complete"));
                System.Threading.Thread.Sleep(3000);

                // Step 5: Click on the search bar and enter 'magpie-tts-multilingual' in the search bar and click enter
                IWebElement searchBar = wait.Until(d =>
                {
                    try
                    {
                        return d.FindElement(By.XPath("//input[@type='search' or @placeholder='Search' or contains(@placeholder, 'search') or @role='searchbox']"));
                    }
                    catch
                    {
                        try
                        {
                            return d.FindElement(By.CssSelector("input[type='search'], input[placeholder*='Search'], input[role='searchbox']"));
                        }
                        catch
                        {
                            return d.FindElement(By.XPath("//input[contains(@class, 'search') or contains(@id, 'search')]"));
                        }
                    }
                });
                searchBar.Clear();
                searchBar.Click();
                System.Threading.Thread.Sleep(500);
                searchBar.SendKeys("magpie-tts-multilingual");
                System.Threading.Thread.Sleep(1000);
                searchBar.SendKeys(Keys.Enter);
                System.Threading.Thread.Sleep(3000);

                // Step 6: Search for the given words exactly matched and click on that link
                IWebElement resultLink = wait.Until(d =>
                {
                    try
                    {
                        return d.FindElement(By.XPath("//a[contains(text(), 'magpie-tts-multilingual') or contains(@href, 'magpie-tts-multilingual')]"));
                    }
                    catch
                    {
                        try
                        {
                            return d.FindElement(By.XPath("//*[contains(text(), 'magpie-tts-multilingual')]/ancestor::a"));
                        }
                        catch
                        {
                            return d.FindElement(By.XPath("//div[contains(text(), 'magpie-tts-multilingual')]/parent::*"));
                        }
                    }
                });
                
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", resultLink);
                System.Threading.Thread.Sleep(500);
                resultLink.Click();
                System.Threading.Thread.Sleep(3000);

                // Verify test completion
                wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState").Equals("complete"));
                Assert.IsTrue(driver.Url.Contains("magpie-tts-multilingual") || driver.PageSource.Contains("magpie-tts-multilingual"), "Expected result page not found");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Test failed with exception: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                
                // Take screenshot on failure
                try
                {
                    Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                    string screenshotPath = $"nvidia_test_failure_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                    screenshot.SaveAsFile(screenshotPath);
                    Console.WriteLine($"Screenshot saved: {screenshotPath}");
                }
                catch { }
                
                throw;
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
                Console.WriteLine($"Error during teardown: {ex.Message}");
            }
        }
    }
}