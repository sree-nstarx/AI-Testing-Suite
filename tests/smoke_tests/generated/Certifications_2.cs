using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace MedJourneyTests.SmokeTests
{
    [TestFixture]
    public class Certifications_2_SmokeTest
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
        public void Certifications_2_Test()
        {
            try
            {
                // Step 1: Navigate to the URL
                driver.Navigate().GoToUrl("https://medjourney-dev.nstarxinc.com/signin");
                Thread.Sleep(2000);

                // Step 2: Enter Username
                IWebElement usernameField = wait.Until(d => d.FindElement(By.XPath("//input[@type='text' or @name='username' or @id='username' or contains(@placeholder, 'Username')]")));
                usernameField.Clear();
                usernameField.SendKeys("shree_009");
                Thread.Sleep(500);

                // Step 3: Enter Password
                IWebElement passwordField = driver.FindElement(By.XPath("//input[@type='password' or @name='password' or @id='password' or contains(@placeholder, 'Password')]"));
                passwordField.Clear();
                passwordField.SendKeys("Shree@369");
                Thread.Sleep(500);

                // Step 4: Click Sign in button
                IWebElement signInButton = driver.FindElement(By.XPath("//button[contains(text(), 'Sign in') or contains(text(), 'Sign In') or contains(text(), 'LOGIN') or contains(text(), 'Login')]"));
                signInButton.Click();
                Thread.Sleep(3000);

                // Step 5: Navigate to 'My Portfolio & Documents'
                IWebElement myPortfolioLink = wait.Until(d => d.FindElement(By.XPath("//*[contains(text(), 'My Portfolio & Documents') or contains(text(), 'My Portfolio') or contains(text(), 'Portfolio & Documents')]")));
                myPortfolioLink.Click();
                Thread.Sleep(2000);

                // Step 6: Click on 'Credentials' section
                IWebElement credentialsSection = wait.Until(d => d.FindElement(By.XPath("//*[contains(text(), 'Credentials')]")));
                credentialsSection.Click();
                Thread.Sleep(2000);

                // Step 7: Click on 'Add New Entry' under Certifications
                IWebElement addNewEntryButton = wait.Until(d => d.FindElement(By.XPath("//button[contains(., 'Add New Entry') or contains(@class, 'add')] | //*[contains(text(), 'Certifications')]/following::*[contains(@class, 'plus') or contains(text(), '+')]")));
                addNewEntryButton.Click();
                Thread.Sleep(2000);

                // Step 8: Select Certification Type
                IWebElement certificationTypeDropdown = wait.Until(d => d.FindElement(By.XPath("//select[contains(@name, 'certificationType') or contains(@id, 'certificationType')] | //label[contains(text(), 'Certification Type')]/following::select[1] | //*[contains(text(), 'Certification Type')]/following::select[1]")));
                SelectElement certificationTypeSelect = new SelectElement(certificationTypeDropdown);
                certificationTypeSelect.SelectByText("Advanced Cardiac Life(ACLS)");
                Thread.Sleep(1000);

                // Step 9: Enter Certification Number
                IWebElement certificationNumberField = driver.FindElement(By.XPath("//input[contains(@name, 'certification') and contains(@name, 'number') or contains(@id, 'certificationNumber') or contains(@placeholder, 'Certification')] | //label[contains(text(), 'Certification')]/following::input[1]"));
                certificationNumberField.Clear();
                certificationNumberField.SendKeys("ACLS-IND-24-589320");
                Thread.Sleep(500);

                // Step 10: Enter Provider
                IWebElement providerField = driver.FindElement(By.XPath("//input[contains(@name, 'provider') or contains(@id, 'provider') or contains(@placeholder, 'Provider')] | //label[contains(text(), 'Provider')]/following::input[1]"));
                providerField.Clear();
                providerField.SendKeys("American Heart Association (AHA)");
                Thread.Sleep(500);

                // Step 11: Select Certification Status
                IWebElement certificationStatusDropdown = driver.FindElement(By.XPath("//select[contains(@name, 'status') or contains(@id, 'status')] | //label[contains(text(), 'Certification Status')]/following::select[1] | //*[contains(text(), 'SelectStatus')]/parent::select"));
                SelectElement certificationStatusSelect = new SelectElement(certificationStatusDropdown);
                certificationStatusSelect.SelectByText("Active");
                Thread.Sleep(1000);

                // Step 12: Fill Classification
                IWebElement classificationField = driver.FindElement(By.XPath("//input[contains(@name, 'classification') or contains(@id, 'classification') or contains(@placeholder, 'Classification')] | //label[contains(text(), 'Classification')]/following::input[1]"));
                classificationField.Clear();
                classificationField.SendKeys("Critical Care");
                Thread.Sleep(500);

                // Step 13: Select Country
                IWebElement countryDropdown = driver.FindElement(By.XPath("//select[contains(@name, 'country') or contains(@id, 'country')] | //label[contains(text(), 'Country')]/following::select[1]"));
                SelectElement countrySelect = new SelectElement(countryDropdown);
                countrySelect.SelectByText("United States");
                Thread.Sleep(1000);

                // Step 14: Select State/Province
                IWebElement stateDropdown = wait.Until(d => d.FindElement(By.XPath("//select[contains(@name, 'state') or contains(@name, 'province') or contains(@id, 'state')] | //label[contains(text(), 'State') or contains(text(), 'Province')]/following::select[1]")));
                SelectElement stateSelect = new SelectElement(stateDropdown);
                stateSelect.SelectByText("Ohio");
                Thread.Sleep(1000);

                // Step 15: Enter Start Date
                IWebElement startDateField = driver.FindElement(By.XPath("//input[contains(@name, 'startDate') or contains(@id, 'startDate') or contains(@placeholder, 'Start Date')] | //label[contains(text(), 'Start Date') or contains(text(), 'StartDate')]/following::input[1]"));
                startDateField.Clear();
                startDateField.SendKeys("08/14/2024");
                Thread.Sleep(500);

                // Step 16: Enter Expiration Date
                IWebElement expirationDateField = driver.FindElement(By.XPath("//input[contains(@name, 'expirationDate') or contains(@name, 'expiration') or contains(@id, 'expirationDate') or contains(@placeholder, 'Expiration')] | //label[contains(text(), 'Expiration Date') or contains(text(), 'ExpirationDate')]/following::input[1]"));
                expirationDateField.Clear();
                expirationDateField.SendKeys("08/14/2026");
                Thread.Sleep(500);

                // Step 17: Click Add Details button
                IWebElement addDetailsButton = driver.FindElement(By.XPath("//button[contains(text(), 'Add Details') or contains(text(), 'Submit') or contains(text(), 'Save')]"));
                addDetailsButton.Click();
                Thread.Sleep(3000);

                // Verify certification was added
                IWebElement successMessage = wait.Until(d => d.FindElement(By.XPath("//*[contains(text(), 'ACLS-IND-24-589320') or contains(text(), 'success') or contains(text(), 'Success') or contains(text(), 'added')]")));
                Assert.IsNotNull(successMessage, "Certification detail was not added successfully");

                TestContext.WriteLine("Test Passed: Certification detail added successfully");
            }
            catch (Exception ex)
            {
                TestContext.WriteLine($"Test Failed: {ex.Message}");
                TestContext.WriteLine($"Stack Trace: {ex.StackTrace}");
                
                // Take screenshot on failure
                try
                {
                    Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                    string screenshotPath = $"Certifications_2_Failure_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                    screenshot.SaveAsFile(screenshotPath);
                    TestContext.WriteLine($"Screenshot saved: {screenshotPath}");
                }
                catch (Exception screenshotEx)
                {
                    TestContext.WriteLine($"Failed to capture screenshot: {screenshotEx.Message}");
                }
                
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
    }
}