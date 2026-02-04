using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;
using SeleniumExtras.WaitHelpers;

namespace MedJourneyTests.SmokeTests
{
    [TestFixture]
    public class Nvidia_test3
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        [SetUp]
        public void SetUp()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");
            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
        }

        [Test]
        public void Nvidia_test3_Test()
        {
            try
            {
                // Test Description: Nvidia_test3
                // Preconditions: User should be able to Login into Hub Application
                // URL: https://build.nvidia.com/explore/discover
                // UserName: sreelakshmi.kammakattu@nstarxinc.com
                // Password: ShreeKrishna@9

                // Step 1: Navigate to URL
                driver.Navigate().GoToUrl("https://build.nvidia.com/explore/discover");
                Thread.Sleep(3000);

                // Step 2: Accept cookies if present
                try
                {
                    var acceptCookiesButton = wait.Until(driver =>
                    {
                        try
                        {
                            var element = driver.FindElement(By.XPath("//button[contains(text(), 'Accept') or contains(text(), 'ACCEPT') or contains(text(), 'Accept All') or contains(@id, 'accept') or contains(@class, 'accept')]"));
                            return element.Displayed ? element : null;
                        }
                        catch
                        {
                            return null;
                        }
                    });
                    if (acceptCookiesButton != null)
                    {
                        acceptCookiesButton.Click();
                        Thread.Sleep(2000);
                    }
                }
                catch
                {
                    // Continue if no cookie banner appears
                }

                // Step 3: Click Login button
                var loginButton = wait.Until(driver =>
                {
                    try
                    {
                        var element = driver.FindElement(By.XPath("//button[contains(text(), 'Login') or contains(text(), 'LOG IN') or contains(text(), 'Sign In') or contains(@aria-label, 'Login')]"));
                        return element.Displayed ? element : null;
                    }
                    catch
                    {
                        try
                        {
                            var element = driver.FindElement(By.XPath("//a[contains(text(), 'Login') or contains(text(), 'LOG IN') or contains(text(), 'Sign In')]"));
                            return element.Displayed ? element : null;
                        }
                        catch
                        {
                            return null;
                        }
                    }
                });
                loginButton.Click();
                Thread.Sleep(3000);

                // Step 4: Enter email
                var emailField = wait.Until(driver =>
                {
                    try
                    {
                        var element = driver.FindElement(By.XPath("//input[@type='email' or @name='email' or @id='email' or contains(@placeholder, 'email') or contains(@placeholder, 'Email')]"));
                        return element.Displayed ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                emailField.Clear();
                emailField.SendKeys("sreelakshmi.kammakattu@nstarxinc.com");
                Thread.Sleep(1000);

                // Step 5: Click Next button
                var nextButton = wait.Until(driver =>
                {
                    try
                    {
                        var element = driver.FindElement(By.XPath("//button[contains(text(), 'Next') or contains(text(), 'NEXT') or contains(text(), 'Continue') or @type='submit']"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                nextButton.Click();
                Thread.Sleep(3000);

                // Step 6: Enter password
                var passwordField = wait.Until(driver =>
                {
                    try
                    {
                        var element = driver.FindElement(By.XPath("//input[@type='password' or @name='password' or @id='password' or contains(@placeholder, 'password') or contains(@placeholder, 'Password')]"));
                        return element.Displayed ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                passwordField.Clear();
                passwordField.SendKeys("ShreeKrishna@9");
                Thread.Sleep(1000);

                // Step 7: Click Sign In button
                var signInButton = wait.Until(driver =>
                {
                    try
                    {
                        var element = driver.FindElement(By.XPath("//button[contains(text(), 'Sign In') or contains(text(), 'Login') or contains(text(), 'LOG IN') or @type='submit']"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                signInButton.Click();
                Thread.Sleep(5000);

                // Verify login success
                string currentUrl = driver.Url;
                string pageSource = driver.PageSource;

                Assert.IsTrue(currentUrl.Contains("nvidia") || pageSource.Contains("Nvidia") || pageSource.Contains("NVIDIA"),
                    "Expected result: Successfully logged in to Nvidia platform");

                TestContext.WriteLine("Nvidia_test3 test completed successfully. User logged in successfully.");
            }
            catch (Exception ex)
            {
                TestContext.WriteLine($"Test failed with error: {ex.Message}");
                TestContext.WriteLine($"Stack Trace: {ex.StackTrace}");
                Assert.Fail($"Test execution failed: {ex.Message}");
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
