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
    public class Nvidia_sp
    {
        private IWebDriver driver;
        private WebDriverWait wait;
        private const int DefaultTimeout = 30;

        [SetUp]
        public void SetUp()
        {
            try
            {
                ChromeOptions options = new ChromeOptions();
                options.AddArgument("--start-maximized");
                options.AddArgument("--disable-notifications");
                options.AddArgument("--disable-popup-blocking");
                driver = new ChromeDriver(options);
                wait = new WebDriverWait(driver, TimeSpan.FromSeconds(DefaultTimeout));
                driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
                driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60);
            }
            catch (Exception ex)
            {
                Assert.Fail($"Failed to initialize ChromeDriver: {ex.Message}");
            }
        }

        [Test]
        public void Nvidia_sp_Test()
        {
            try
            {
                // Step 1: Click on the Url provided
                driver.Navigate().GoToUrl("https://build.nvidia.com/explore/discover");
                Thread.Sleep(3000);

                // Step 2: Click on Accept all the Cookies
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

                // Step 3: On top right corner find for Login button and click on it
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

                // Step 4: Enter the email id provided in the email id field and click on next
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

                // Step 5: enter the password and click on login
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

                // Step 6: After login, in url type 'https://build.nvidia.com/nvidia/magpie-tts-multilingual' and click enter
                driver.Navigate().GoToUrl("https://build.nvidia.com/nvidia/magpie-tts-multilingual");
                Thread.Sleep(4000);

                // Step 7: Click on Acknowledge and accept
                try
                {
                    var acknowledgeButton = wait.Until(driver =>
                    {
                        try
                        {
                            var element = driver.FindElement(By.XPath("//button[contains(text(), 'Acknowledge') or contains(text(), 'Accept') or contains(text(), 'I Acknowledge') or contains(text(), 'I Accept')]"));
                            return element.Displayed ? element : null;
                        }
                        catch
                        {
                            return null;
                        }
                    });
                    if (acknowledgeButton != null)
                    {
                        acknowledgeButton.Click();
                        Thread.Sleep(2000);
                    }
                }
                catch
                {
                    // Continue if no acknowledge button appears
                }

                // Step 8: Under Input click on voice drop down and select 'Sofia'
                var voiceDropdown = wait.Until(driver =>
                {
                    try
                    {
                        var element = driver.FindElement(By.XPath("//label[contains(text(), 'Voice') or contains(text(), 'voice')]/following::select[1] | //select[contains(@name, 'voice') or contains(@id, 'voice')] | //div[contains(@class, 'voice') or contains(text(), 'Voice')]//select"));
                        return element.Displayed ? element : null;
                    }
                    catch
                    {
                        try
                        {
                            var element = driver.FindElement(By.XPath("//button[contains(., 'Voice')] | //div[contains(text(), 'Voice')]/following::button[1] | //*[contains(@placeholder, 'Voice')]"));
                            return element.Displayed ? element : null;
                        }
                        catch
                        {
                            return null;
                        }
                    }
                });
                voiceDropdown.Click();
                Thread.Sleep(1000);

                var sofiaOption = wait.Until(driver =>
                {
                    try
                    {
                        var element = driver.FindElement(By.XPath("//option[contains(text(), 'Sofia')] | //li[contains(text(), 'Sofia')] | //div[contains(text(), 'Sofia')] | //*[text()='Sofia']"));
                        return element.Displayed ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                sofiaOption.Click();
                Thread.Sleep(1000);

                // Step 9: Click on Emotion drop down and click 'Happy'
                var emotionDropdown = wait.Until(driver =>
                {
                    try
                    {
                        var element = driver.FindElement(By.XPath("//label[contains(text(), 'Emotion') or contains(text(), 'emotion')]/following::select[1] | //select[contains(@name, 'emotion') or contains(@id, 'emotion')] | //div[contains(@class, 'emotion') or contains(text(), 'Emotion')]//select"));
                        return element.Displayed ? element : null;
                    }
                    catch
                    {
                        try
                        {
                            var element = driver.FindElement(By.XPath("//button[contains(., 'Emotion')] | //div[contains(text(), 'Emotion')]/following::button[1] | //*[contains(@placeholder, 'Emotion')]"));
                            return element.Displayed ? element : null;
                        }
                        catch
                        {
                            return null;
                        }
                    }
                });
                emotionDropdown.Click();
                Thread.Sleep(1000);

                var happyOption = wait.Until(driver =>
                {
                    try
                    {
                        var element = driver.FindElement(By.XPath("//option[contains(text(), 'Happy')] | //li[contains(text(), 'Happy')] | //div[contains(text(), 'Happy')] | //*[text()='Happy']"));
                        return element.Displayed ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                happyOption.Click();
                Thread.Sleep(1000);

                // Step 10: Enter the given text in the Text input field box
                var textInputField = wait.Until(driver =>
                {
                    try
                    {
                        var element = driver.FindElement(By.XPath("//textarea[contains(@placeholder, 'Text') or contains(@name, 'text') or contains(@id, 'text')] | //input[@type='text' and (contains(@placeholder, 'Text') or contains(@name, 'text'))] | //label[contains(text(), 'Text')]/following::textarea[1]"));
                        return element.Displayed ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                textInputField.Clear();
                textInputField.SendKeys("Welcome to AI Testing Suite , our suite generates test case in .net with help of plain text as input and you can run the test cases from UI");
                Thread.Sleep(2000);

                // Verify expected result
                string currentUrl = driver.Url;
                string pageSource = driver.PageSource;
                
                Assert.IsTrue(currentUrl.Contains("nvidia") || pageSource.Contains("Nvidia") || pageSource.Contains("NVIDIA"), 
                    "Expected result 'Nvidia' verification failed");

                TestContext.WriteLine("Test completed successfully. Expected result 'Nvidia' verified.");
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