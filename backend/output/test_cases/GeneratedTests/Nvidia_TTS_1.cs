using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace SmokeTests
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
                IWebElement passwordField = wait.Until(drv =>
                {
                    try
                    {
                        return drv.FindElement(By.XPath("//input[@type='password' or @name='password' or contains(@id, 'password')]"));
                    }
                    catch
                    {
                        return null;
                    }
                });
                passwordField.Clear();
                passwordField.SendKeys("ShreeKrishna@9");
                Thread.Sleep(1000);

                IWebElement loginSubmitButton = driver.FindElement(By.XPath("//button[contains(text(), 'Login') or contains(text(), 'Sign in') or contains(text(), 'Log in') or @type='submit']"));
                loginSubmitButton.Click();
                Thread.Sleep(5000);

                // Step 6: Click on the search bar and enter 'magpie-tts-multilingual' in the search bar and click enter
                IWebElement searchBar = wait.Until(drv =>
                {
                    try
                    {
                        return drv.FindElement(By.XPath("//input[@type='search' or contains(@placeholder, 'Search') or contains(@placeholder, 'search') or contains(@class, 'search')]"));
                    }
                    catch
                    {
                        return null;
                    }
                });
                searchBar.Click();
                Thread.Sleep(1000);
                searchBar.Clear();
                searchBar.SendKeys("magpie-tts-multilingual");
                searchBar.SendKeys(Keys.Enter);
                Thread.Sleep(3000);

                // Step 7: Search for the given words exactly matched and click on that link clickable link
                IWebElement magpieLink = wait.Until(drv =>
                {
                    try
                    {
                        return drv.FindElement(By.XPath("//a[contains(text(), 'magpie-tts-multilingual') or contains(@href, 'magpie-tts-multilingual')]"));
                    }
                    catch
                    {
                        return null;
                    }
                });
                magpieLink.Click();
                Thread.Sleep(4000);

                // Step 8: Click on Acknowledge & continue
                try
                {
                    IWebElement acknowledgeButton = wait.Until(drv =>
                    {
                        try
                        {
                            return drv.FindElement(By.XPath("//button[contains(text(), 'Acknowledge') or contains(text(), 'acknowledge')]"));
                        }
                        catch
                        {
                            return null;
                        }
                    });
                    if (acknowledgeButton != null && acknowledgeButton.Displayed)
                    {
                        acknowledgeButton.Click();
                        Thread.Sleep(2000);
                    }
                }
                catch (Exception)
                {
                    // Acknowledge button might not appear
                }

                // Step 9: Click on 'Mia' which is under Voice drop down and select 'Sofia'
                IWebElement voiceDropdown = wait.Until(drv =>
                {
                    try
                    {
                        return drv.FindElement(By.XPath("//div[contains(text(), 'Mia') or contains(@class, 'voice') or preceding-sibling::*[contains(text(), 'Voice')]]"));
                    }
                    catch
                    {
                        try
                        {
                            return drv.FindElement(By.XPath("//*[contains(text(), 'Voice')]/following-sibling::*//select | //*[contains(text(), 'Voice')]/following-sibling::select"));
                        }
                        catch
                        {
                            return drv.FindElement(By.XPath("//button[contains(text(), 'Mia')]"));
                        }
                    }
                });
                voiceDropdown.Click();
                Thread.Sleep(1500);

                IWebElement sofiaOption = driver.FindElement(By.XPath("//*[contains(text(), 'Sofia') or @value='Sofia' or @value='sofia']"));
                sofiaOption.Click();
                Thread.Sleep(2000);

                // Step 10: Click on 'Default' under Emotion drop down and click 'Happy'
                IWebElement emotionDropdown = wait.Until(drv =>
                {
                    try
                    {
                        return drv.FindElement(By.XPath("//div[contains(text(), 'Default') or contains(@class, 'emotion') or preceding-sibling::*[contains(text(), 'Emotion')]]"));
                    }
                    catch
                    {
                        try
                        {
                            return drv.FindElement(By.XPath("//*[contains(text(), 'Emotion')]/following-sibling::*//select | //*[contains(text(), 'Emotion')]/following-sibling::select"));
                        }
                        catch
                        {
                            return drv.FindElement(By.XPath("//button[contains(text(), 'Default')]"));
                        }
                    }
                });
                emotionDropdown.Click();
                Thread.Sleep(1500);

                IWebElement happyOption = driver.FindElement(By.XPath("//*[contains(text(), 'Happy') or @value='Happy' or @value='happy']"));
                happyOption.Click();
                Thread.Sleep(2000);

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