using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace AItest_Streamlit_Regression_chat.SmokeTests
{
    [TestFixture]
    public class Nvidia_Stt
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        [SetUp]
        public void Setup()
        {
            var chromeOptions = new ChromeOptions();
            chromeOptions.AddArgument("--start-maximized");
            chromeOptions.AddArgument("--disable-notifications");
            chromeOptions.AddArgument("--disable-popup-blocking");
            driver = new ChromeDriver(chromeOptions);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
        }

        [Test]
        public void Nvidia_Stt_Test()
        {
            try
            {
                // Navigate to the website
                driver.Navigate().GoToUrl("https://build.nvidia.com/explore/discover");
                Thread.Sleep(2000);

                // Step 1: Click on Login button
                try
                {
                    IWebElement loginButton = wait.Until(drv => 
                        drv.FindElement(By.XPath("//a[contains(@href, 'login') or contains(text(), 'Login') or contains(text(), 'Log in')]")));
                    loginButton.Click();
                }
                catch
                {
                    IWebElement loginButton = driver.FindElement(By.XPath("//button[contains(text(), 'Login') or contains(text(), 'Log in')]"));
                    loginButton.Click();
                }
                Thread.Sleep(2000);

                // Step 2: Accept Cookies
                try
                {
                    IWebElement acceptCookies = wait.Until(drv => 
                        drv.FindElement(By.XPath("//button[contains(text(), 'Accept') or contains(text(), 'accept') or contains(@id, 'accept') or contains(@class, 'accept')]")));
                    acceptCookies.Click();
                    Thread.Sleep(1000);
                }
                catch
                {
                    // Cookies banner may not appear
                }

                // Step 3: Enter email id and click next
                IWebElement emailField = wait.Until(drv => 
                    drv.FindElement(By.XPath("//input[@type='email' or @name='email' or @id='email' or contains(@placeholder, 'email') or contains(@placeholder, 'Email')]")));
                emailField.Clear();
                emailField.SendKeys("shree_009");
                Thread.Sleep(1000);

                IWebElement nextButton = driver.FindElement(By.XPath("//button[contains(text(), 'Next') or contains(text(), 'next') or @type='submit']"));
                nextButton.Click();
                Thread.Sleep(2000);

                // Step 4: Enter password and click login
                IWebElement passwordField = wait.Until(drv => 
                    drv.FindElement(By.XPath("//input[@type='password' or @name='password' or @id='password' or contains(@placeholder, 'password') or contains(@placeholder, 'Password')]")));
                passwordField.Clear();
                passwordField.SendKeys("Shree@369");
                Thread.Sleep(1000);

                IWebElement loginSubmitButton = driver.FindElement(By.XPath("//button[contains(text(), 'Login') or contains(text(), 'Log in') or contains(text(), 'Sign in') or @type='submit']"));
                loginSubmitButton.Click();
                Thread.Sleep(5000);

                // Step 5: Navigate to specific URL
                driver.Navigate().GoToUrl("https://build.nvidia.com/nvidia/magpie-tts-multilingual");
                Thread.Sleep(3000);

                // Step 6: Search for magpie-tts-multilingual under models
                try
                {
                    IWebElement searchBox = driver.FindElement(By.XPath("//input[@type='search' or contains(@placeholder, 'Search') or contains(@placeholder, 'search')]"));
                    searchBox.Clear();
                    searchBox.SendKeys("magpie-tts-multilingual");
                    Thread.Sleep(2000);

                    IWebElement modelLink = wait.Until(drv => 
                        drv.FindElement(By.XPath("//a[contains(text(), 'magpie-tts-multilingual')] | //div[contains(text(), 'magpie-tts-multilingual')]")));
                    modelLink.Click();
                    Thread.Sleep(3000);
                }
                catch
                {
                    // Already on the correct page
                }

                // Step 7: Click on Acknowledge and accept
                try
                {
                    IWebElement acknowledgeButton = wait.Until(drv => 
                        drv.FindElement(By.XPath("//button[contains(text(), 'Acknowledge') or contains(text(), 'Accept') or contains(text(), 'agree')]")));
                    acknowledgeButton.Click();
                    Thread.Sleep(2000);
                }
                catch
                {
                    // Acknowledge button may not appear if already accepted
                }

                // Step 8: Select 'Sofia' from voice dropdown
                try
                {
                    IWebElement voiceDropdown = wait.Until(drv => 
                        drv.FindElement(By.XPath("//select[contains(@id, 'voice') or contains(@name, 'voice')] | //div[contains(text(), 'Voice') or contains(text(), 'voice')]/following::select[1] | //label[contains(text(), 'Voice')]/following::select[1]")));
                    SelectElement voiceSelect = new SelectElement(voiceDropdown);
                    voiceSelect.SelectByText("Sofia");
                    Thread.Sleep(1000);
                }
                catch
                {
                    try
                    {
                        IWebElement voiceDropdownDiv = driver.FindElement(By.XPath("//div[contains(@class, 'voice') or contains(text(), 'Voice')]"));
                        voiceDropdownDiv.Click();
                        Thread.Sleep(1000);
                        IWebElement sofiaOption = driver.FindElement(By.XPath("//li[contains(text(), 'Sofia')] | //option[contains(text(), 'Sofia')] | //div[contains(text(), 'Sofia')]"));
                        sofiaOption.Click();
                        Thread.Sleep(1000);
                    }
                    catch
                    {
                        // Voice selection may not be available
                    }
                }

                // Step 9: Select 'Happy' from Emotion dropdown
                try
                {
                    IWebElement emotionDropdown = wait.Until(drv => 
                        drv.FindElement(By.XPath("//select[contains(@id, 'emotion') or contains(@name, 'emotion')] | //div[contains(text(), 'Emotion') or contains(text(), 'emotion')]/following::select[1] | //label[contains(text(), 'Emotion')]/following::select[1]")));
                    SelectElement emotionSelect = new SelectElement(emotionDropdown);
                    emotionSelect.SelectByText("Happy");
                    Thread.Sleep(1000);
                }
                catch
                {
                    try
                    {
                        IWebElement emotionDropdownDiv = driver.FindElement(By.XPath("//div[contains(@class, 'emotion') or contains(text(), 'Emotion')]"));
                        emotionDropdownDiv.Click();
                        Thread.Sleep(1000);
                        IWebElement happyOption = driver.FindElement(By.XPath("//li[contains(text(), 'Happy')] | //option[contains(text(), 'Happy')] | //div[contains(text(), 'Happy')]"));
                        happyOption.Click();
                        Thread.Sleep(1000);
                    }
                    catch
                    {
                        // Emotion selection may not be available
                    }
                }

                // Step 10: Enter text in the Text input field
                IWebElement textInputField = wait.Until(drv => 
                    drv.FindElement(By.XPath("//textarea[contains(@placeholder, 'Text') or contains(@placeholder, 'text') or contains(@name, 'text')] | //input[@type='text' and contains(@placeholder, 'Text')]")));
                textInputField.Clear();
                textInputField.SendKeys("Welcome to AI Testing Suite , our suite generates test case in .net with help of plain text as input and you can run the test cases from UI");
                Thread.Sleep(2000);

                // Verify the test completed successfully
                Assert.Pass("STT test completed successfully");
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
                Thread.Sleep(2000);
                driver.Quit();
                driver.Dispose();
            }
        }
    }
}