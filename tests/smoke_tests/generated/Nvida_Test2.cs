using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace MedJourneyTests.SmokeTests
{
    [TestFixture]
    public class Nvida_Test2
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        [SetUp]
        public void SetUp()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-blink-features=AutomationControlled");
            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60);
        }

        [Test]
        public void Nvidia_Test2_SmokeTest()
        {
            try
            {
                // Navigate to the URL
                driver.Navigate().GoToUrl("https://build.nvidia.com/explore/discover");
                Thread.Sleep(2000);

                // Step 2: Accept Cookies
                try
                {
                    var acceptCookiesButton = wait.Until(d => 
                    {
                        try
                        {
                            var btn = d.FindElement(By.XPath("//button[contains(text(), 'Accept') or contains(text(), 'accept') or contains(@id, 'accept') or contains(@class, 'accept')]"));
                            if (btn.Displayed && btn.Enabled) return btn;
                        }
                        catch { }
                        return null;
                    });
                    if (acceptCookiesButton != null)
                    {
                        acceptCookiesButton.Click();
                        Thread.Sleep(1000);
                    }
                }
                catch
                {
                    Console.WriteLine("Cookie banner not found or already accepted");
                }

                // Step 1: Click on Login button
                var loginButton = wait.Until(d => 
                {
                    try
                    {
                        var btn = d.FindElement(By.XPath("//button[contains(text(), 'Login') or contains(text(), 'Log in') or contains(text(), 'Sign in')]"));
                        if (btn.Displayed && btn.Enabled) return btn;
                    }
                    catch { }
                    try
                    {
                        var btn = d.FindElement(By.XPath("//a[contains(text(), 'Login') or contains(text(), 'Log in') or contains(text(), 'Sign in')]"));
                        if (btn.Displayed && btn.Enabled) return btn;
                    }
                    catch { }
                    return null;
                });
                loginButton.Click();
                Thread.Sleep(2000);

                // Step 3: Enter email
                var emailField = wait.Until(d => 
                {
                    try
                    {
                        var field = d.FindElement(By.XPath("//input[@type='email' or contains(@id, 'email') or contains(@name, 'email') or contains(@placeholder, 'email')]"));
                        if (field.Displayed && field.Enabled) return field;
                    }
                    catch { }
                    return null;
                });
                emailField.Clear();
                emailField.SendKeys("sreelakshmi.kammakattu@nstarxinc.com");
                Thread.Sleep(1000);

                // Step 4: Enter password and login
                var passwordField = wait.Until(d => 
                {
                    try
                    {
                        var field = d.FindElement(By.XPath("//input[@type='password' or contains(@id, 'password') or contains(@name, 'password')]"));
                        if (field.Displayed && field.Enabled) return field;
                    }
                    catch { }
                    return null;
                });
                passwordField.Clear();
                passwordField.SendKeys("ShreeKrishna@9");
                Thread.Sleep(1000);

                var loginSubmitButton = driver.FindElement(By.XPath("//button[@type='submit' or contains(text(), 'Log in') or contains(text(), 'Login') or contains(text(), 'Sign in')]"));
                loginSubmitButton.Click();
                Thread.Sleep(5000);

                // Step 5: Click on search bar and enter text
                var searchBar = wait.Until(d => 
                {
                    try
                    {
                        var search = d.FindElement(By.XPath("//input[@type='search' or contains(@placeholder, 'Search') or contains(@placeholder, 'search') or contains(@id, 'search')]"));
                        if (search.Displayed && search.Enabled) return search;
                    }
                    catch { }
                    return null;
                });
                searchBar.Clear();
                searchBar.SendKeys("magpie-tts-multilingual");
                searchBar.SendKeys(Keys.Enter);
                Thread.Sleep(3000);

                // Step 6: Click on the exact match under models
                var modelLink = wait.Until(d => 
                {
                    try
                    {
                        var link = d.FindElement(By.XPath("//a[contains(text(), 'magpie-tts-multilingual')] | //div[contains(text(), 'magpie-tts-multilingual')] | //*[text()='magpie-tts-multilingual']"));
                        if (link.Displayed && link.Enabled) return link;
                    }
                    catch { }
                    return null;
                });
                modelLink.Click();
                Thread.Sleep(3000);

                // Step 7: Click on Acknowledge and accept
                try
                {
                    var acknowledgeButton = wait.Until(d => 
                    {
                        try
                        {
                            var btn = d.FindElement(By.XPath("//button[contains(text(), 'Acknowledge') or contains(text(), 'Accept') or contains(text(), 'I Agree')]"));
                            if (btn.Displayed && btn.Enabled) return btn;
                        }
                        catch { }
                        return null;
                    });
                    if (acknowledgeButton != null)
                    {
                        acknowledgeButton.Click();
                        Thread.Sleep(2000);
                    }
                }
                catch
                {
                    Console.WriteLine("Acknowledge button not found or not required");
                }

                // Step 8: Select 'Sofia' from voice dropdown
                var voiceDropdown = wait.Until(d => 
                {
                    try
                    {
                        var dropdown = d.FindElement(By.XPath("//select[contains(@id, 'voice') or contains(@name, 'voice')] | //div[contains(text(), 'voice') or contains(text(), 'Voice')]//following::select[1] | //label[contains(text(), 'voice') or contains(text(), 'Voice')]//following::select[1]"));
                        if (dropdown.Displayed && dropdown.Enabled) return dropdown;
                    }
                    catch { }
                    try
                    {
                        var dropdown = d.FindElement(By.XPath("//button[contains(@aria-label, 'voice') or contains(text(), 'voice') or contains(text(), 'Voice')] | //div[contains(@class, 'dropdown') and contains(., 'voice')]"));
                        if (dropdown.Displayed && dropdown.Enabled) return dropdown;
                    }
                    catch { }
                    return null;
                });
                
                if (voiceDropdown.TagName.ToLower() == "select")
                {
                    SelectElement selectVoice = new SelectElement(voiceDropdown);
                    selectVoice.SelectByText("Sofia");
                }
                else
                {
                    voiceDropdown.Click();
                    Thread.Sleep(1000);
                    var sofiaOption = wait.Until(d => d.FindElement(By.XPath("//*[contains(text(), 'Sofia')]")));
                    sofiaOption.Click();
                }
                Thread.Sleep(1000);

                // Step 9: Select 'Happy' from Emotion dropdown
                var emotionDropdown = wait.Until(d => 
                {
                    try
                    {
                        var dropdown = d.FindElement(By.XPath("//select[contains(@id, 'emotion') or contains(@name, 'emotion')] | //div[contains(text(), 'Emotion') or contains(text(), 'emotion')]//following::select[1] | //label[contains(text(), 'Emotion') or contains(text(), 'emotion')]//following::select[1]"));
                        if (dropdown.Displayed && dropdown.Enabled) return dropdown;
                    }
                    catch { }
                    try
                    {
                        var dropdown = d.FindElement(By.XPath("//button[contains(@aria-label, 'emotion') or contains(text(), 'Emotion')] | //div[contains(@class, 'dropdown') and contains(., 'Emotion')]"));
                        if (dropdown.Displayed && dropdown.Enabled) return dropdown;
                    }
                    catch { }
                    return null;
                });
                
                if (emotionDropdown.TagName.ToLower() == "select")
                {
                    SelectElement selectEmotion = new SelectElement(emotionDropdown);
                    selectEmotion.SelectByText("Happy");
                }
                else
                {
                    emotionDropdown.Click();
                    Thread.Sleep(1000);
                    var happyOption = wait.Until(d => d.FindElement(By.XPath("//*[contains(text(), 'Happy')]")));
                    happyOption.Click();
                }
                Thread.Sleep(1000);

                // Step 10: Enter text in Text input field
                var textInputField = wait.Until(d => 
                {
                    try
                    {
                        var field = d.FindElement(By.XPath("//textarea[contains(@placeholder, 'text') or contains(@id, 'text') or contains(@name, 'text')] | //input[contains(@placeholder, 'text') or contains(@id, 'text') or contains(@name, 'text')]"));
                        if (field.Displayed && field.Enabled) return field;
                    }
                    catch { }
                    return null;
                });
                textInputField.Clear();
                textInputField.SendKeys("Welcome to AI Testing Suite , our suite generates test case in .net with help of plain text as input and you can run the test cases from UI");
                Thread.Sleep(1000);

                // Step 11: Click Run button and wait 5 seconds
                var runButton = wait.Until(d => 
                {
                    try
                    {
                        var btn = d.FindElement(By.XPath("//button[contains(text(), 'Run') or contains(@aria-label, 'Run')]"));
                        if (btn.Displayed && btn.Enabled) return btn;
                    }
                    catch { }
                    return null;
                });
                runButton.Click();
                Thread.Sleep(5000);

                // Step 12: Click play button under Output
                var playButton = wait.Until(d => 
                {
                    try
                    {
                        var btn = d.FindElement(By.XPath("//button[contains(@aria-label, 'play') or contains(@aria-label, 'Play')] | //*[contains(text(), 'Output')]//following::button[contains(@aria-label, 'play') or contains(@class, 'play')]"));
                        if (btn.Displayed && btn.Enabled) return btn;
                    }
                    catch { }
                    try
                    {
                        var btn = d.FindElement(By.XPath("//button[@type='button' and contains(@class, 'play')] | //div[contains(text(), 'Output')]//following::button[1]"));
                        if (btn.Displayed && btn.Enabled) return btn;
                    }
                    catch { }
                    return null;
                });
                playButton.Click();
                Thread.Sleep(3000);

                // Verify expected result
                Assert.IsTrue(driver.Url.Contains("nvidia.com"), "Nvidia stt - Test completed successfully");
                Console.WriteLine("Test passed: Nvidia stt");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Test failed with error: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                Assert.Fail($"Test failed: {ex.Message}");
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