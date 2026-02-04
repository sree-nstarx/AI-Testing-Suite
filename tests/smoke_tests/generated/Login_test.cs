using System;
using System.IO;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace MedJourneyTests.SmokeTests
{
    [TestFixture]
    public class Login_test
    {
        private IWebDriver driver;
        private WebDriverWait wait;
        private string screenshotDir;

        [SetUp]
        public void SetUp()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");
            options.AddArgument("--disable-popup-blocking");
            
            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            
            screenshotDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, 
                "output", "test_cases", "smoke_tests", "test_results", "screenshots");
            Directory.CreateDirectory(screenshotDir);
        }

        [Test]
        public void LoginTest()
        {
            try
            {
                // Navigate to login page
                driver.Navigate().GoToUrl("https://medjourney-dev.nstarxinc.com/signin");
                TakeScreenshot("01_LoginPage");
                
                // Step 1: Enter username
                IWebElement usernameField = wait.Until(driver =>
                {
                    try
                    {
                        return driver.FindElement(By.XPath("//input[@type='text' or @type='email' or contains(@placeholder, 'sername') or contains(@name, 'user') or contains(@id, 'user')]"));
                    }
                    catch
                    {
                        return driver.FindElement(By.XPath("//input[1]"));
                    }
                });
                usernameField.Clear();
                usernameField.SendKeys("shree_009");
                TakeScreenshot("02_UsernameEntered");
                
                // Step 2: Enter password
                IWebElement passwordField = wait.Until(driver =>
                {
                    try
                    {
                        return driver.FindElement(By.XPath("//input[@type='password']"));
                    }
                    catch
                    {
                        return driver.FindElement(By.XPath("//input[2]"));
                    }
                });
                passwordField.Clear();
                passwordField.SendKeys("Shree@369");
                TakeScreenshot("03_PasswordEntered");
                
                // Step 3: Click toggle password visibility button (optional - if it exists)
                try
                {
                    IWebElement toggleButton = driver.FindElement(By.XPath("//button[contains(@class, 'toggle') or contains(@type, 'button') and ancestor::*[contains(@class, 'password')]]"));
                    toggleButton.Click();
                    TakeScreenshot("04_PasswordVisibilityToggled");
                    System.Threading.Thread.Sleep(500);
                }
                catch (NoSuchElementException)
                {
                    // Toggle button might not exist, continue without error
                    TestContext.WriteLine("Password visibility toggle button not found, skipping step 3");
                }
                
                // Step 6: Click Sign in button
                IWebElement signInButton = wait.Until(driver =>
                {
                    try
                    {
                        return driver.FindElement(By.XPath("//button[contains(text(), 'Sign in') or contains(text(), 'Sign In') or contains(text(), 'LOGIN') or contains(text(), 'Login') or @type='submit']"));
                    }
                    catch
                    {
                        return driver.FindElement(By.XPath("//button[@type='submit']"));
                    }
                });
                signInButton.Click();
                TakeScreenshot("05_SignInClicked");
                
                // Wait for login to complete (adjust based on expected behavior)
                System.Threading.Thread.Sleep(3000);
                
                // Verify login success
                wait.Until(driver => 
                {
                    string currentUrl = driver.Url;
                    return !currentUrl.Contains("/signin") || 
                           driver.FindElements(By.XPath("//*[contains(text(), 'Dashboard') or contains(text(), 'Welcome') or contains(@class, 'dashboard')]")).Count > 0;
                });
                
                TakeScreenshot("06_LoginSuccess");
                
                // Assert that we're no longer on the signin page or that we see expected elements
                Assert.That(driver.Url, Does.Not.Contain("/signin"), "Login failed - still on signin page");
                
                TestContext.WriteLine("Login test completed successfully");
            }
            catch (Exception ex)
            {
                TakeScreenshot("Error_LoginTest");
                TestContext.WriteLine($"Test failed with error: {ex.Message}");
                throw;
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

        private void TakeScreenshot(string fileName)
        {
            try
            {
                Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string path = Path.Combine(screenshotDir, $"{timestamp}_{fileName}.png");
                screenshot.SaveAsFile(path);
                TestContext.WriteLine($"Screenshot saved: {path}");
            }
            catch (Exception ex)
            {
                TestContext.WriteLine($"Failed to take screenshot: {ex.Message}");
            }
        }
    }
}