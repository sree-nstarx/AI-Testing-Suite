using System;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace MedJourneyTests.SmokeTests
{
    [TestFixture]
    public class Add_det
    {
        private IWebDriver driver;
        private WebDriverWait wait;
        private const string BaseUrl = "https://medjourney-dev.nstarxinc.com/signin";
        private const string Username = "shree_009";
        private const string Password = "Shree@369";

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
        public void Test_Add_Academic_Details()
        {
            try
            {
                // Step 1: Navigate to the URL
                driver.Navigate().GoToUrl(BaseUrl);
                wait.Until(ExpectedConditions.ElementIsVisible(By.Name("username")));

                // Step 2: Enter Username
                IWebElement usernameField = driver.FindElement(By.Name("username"));
                usernameField.Clear();
                usernameField.SendKeys(Username);

                // Step 3: Enter Password
                IWebElement passwordField = driver.FindElement(By.Name("password"));
                passwordField.Clear();
                passwordField.SendKeys(Password);

                // Step 4: Click Sign In button
                IWebElement signInButton = driver.FindElement(By.XPath("//button[@type='submit' or contains(text(), 'Sign In') or contains(text(), 'sign in')]"));
                signInButton.Click();

                System.Threading.Thread.Sleep(3000);

                // Step 5: Navigate to My Portfolio & Documents
                wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//span[contains(text(), 'My Portfolio & Documents') or contains(text(), 'My Portfolio')]")));
                IWebElement portfolioMenu = driver.FindElement(By.XPath("//span[contains(text(), 'My Portfolio & Documents') or contains(text(), 'My Portfolio')]"));
                portfolioMenu.Click();

                System.Threading.Thread.Sleep(2000);

                // Step 6: Click on Academic Details
                wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//span[contains(text(), 'Academic Details') or contains(text(), 'Academic')]")));
                IWebElement academicDetails = driver.FindElement(By.XPath("//span[contains(text(), 'Academic Details') or contains(text(), 'Academic')]"));
                academicDetails.Click();

                System.Threading.Thread.Sleep(2000);

                // Step 7: Click on Add New Entry (Plus sign under Medical Schools Education)
                wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//button[contains(@class, 'add') or contains(., '+') or contains(., 'Add New Entry')]")));
                IWebElement addNewEntry = driver.FindElement(By.XPath("//button[contains(@class, 'add') or contains(., '+') or contains(., 'Add New Entry')]"));
                addNewEntry.Click();

                System.Threading.Thread.Sleep(2000);

                // Step 8 & 9: Enter Degree Award
                wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[@name='degreeAward' or @placeholder='Degree Award' or contains(@id, 'degree')]")));
                IWebElement degreeField = driver.FindElement(By.XPath("//input[@name='degreeAward' or @placeholder='Degree Award' or contains(@id, 'degree')]"));
                degreeField.Clear();
                degreeField.SendKeys("Doctor of Medicine");

                // Step 10: Enter Institution Name
                IWebElement institutionField = driver.FindElement(By.XPath("//input[@name='institutionName' or @placeholder='Institution Name' or contains(@id, 'institution')]"));
                institutionField.Clear();
                institutionField.SendKeys("Harvard Medical School");

                // Step 11: Enter Official Email
                IWebElement emailField = driver.FindElement(By.XPath("//input[@name='officialEmail' or @placeholder='Official Email' or contains(@id, 'email')]"));
                emailField.Clear();
                emailField.SendKeys("student@hms.harvard.edu");

                // Step 12: Select Country
                IWebElement countryDropdown = driver.FindElement(By.XPath("//select[@name='country' or contains(@id, 'country')] | //div[contains(@class, 'country')]//input"));
                if (countryDropdown.TagName == "select")
                {
                    SelectElement countrySelect = new SelectElement(countryDropdown);
                    countrySelect.SelectByText("United States");
                }
                else
                {
                    countryDropdown.Click();
                    System.Threading.Thread.Sleep(1000);
                    IWebElement countryOption = driver.FindElement(By.XPath("//li[contains(text(), 'United States')] | //div[contains(text(), 'United States')]"));
                    countryOption.Click();
                }

                System.Threading.Thread.Sleep(1000);

                // Step 11 (second): Select State/Province
                IWebElement stateDropdown = driver.FindElement(By.XPath("//select[@name='state' or @name='province' or contains(@id, 'state')] | //div[contains(@class, 'state')]//input"));
                if (stateDropdown.TagName == "select")
                {
                    SelectElement stateSelect = new SelectElement(stateDropdown);
                    stateSelect.SelectByText("Massachusetts");
                }
                else
                {
                    stateDropdown.Click();
                    System.Threading.Thread.Sleep(1000);
                    IWebElement stateOption = driver.FindElement(By.XPath("//li[contains(text(), 'Massachusetts')] | //div[contains(text(), 'Massachusetts')]"));
                    stateOption.Click();
                }

                System.Threading.Thread.Sleep(1000);

                // Step 12 (second): Select Graduation Status
                IWebElement graduationStatusDropdown = driver.FindElement(By.XPath("//select[@name='graduationStatus' or contains(@id, 'graduation')] | //div[contains(@class, 'graduation')]//input"));
                if (graduationStatusDropdown.TagName == "select")
                {
                    SelectElement graduationSelect = new SelectElement(graduationStatusDropdown);
                    graduationSelect.SelectByText("Graduated");
                }
                else
                {
                    graduationStatusDropdown.Click();
                    System.Threading.Thread.Sleep(1000);
                    IWebElement graduationOption = driver.FindElement(By.XPath("//li[contains(text(), 'Graduated')] | //div[contains(text(), 'Graduated')]"));
                    graduationOption.Click();
                }

                System.Threading.Thread.Sleep(1000);

                // Step 13: Enter GPA/Percentage
                IWebElement gpaField = driver.FindElement(By.XPath("//input[@name='gpa' or @placeholder='GPA' or contains(@id, 'gpa')]"));
                gpaField.Clear();
                gpaField.SendKeys("8.98");

                // Step 14: Select Start Date (4 years prior to today)
                DateTime startDate = DateTime.Now.AddYears(-4);
                IWebElement startDateField = driver.FindElement(By.XPath("//input[@name='startDate' or contains(@id, 'startDate') or @placeholder='Start Date']"));
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", startDateField);
                startDateField.Click();
                System.Threading.Thread.Sleep(1000);
                startDateField.Clear();
                startDateField.SendKeys(startDate.ToString("MM/dd/yyyy"));
                startDateField.SendKeys(Keys.Tab);

                System.Threading.Thread.Sleep(1000);

                // Step 15: Select End Date (next year same day)
                DateTime endDate = DateTime.Now.AddYears(1);
                IWebElement endDateField = driver.FindElement(By.XPath("//input[@name='endDate' or contains(@id, 'endDate') or @placeholder='End Date']"));
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", endDateField);
                endDateField.Click();
                System.Threading.Thread.Sleep(1000);
                endDateField.Clear();
                endDateField.SendKeys(endDate.ToString("MM/dd/yyyy"));
                endDateField.SendKeys(Keys.Tab);

                System.Threading.Thread.Sleep(2000);

                // Step 16: Review all entered details (implicit step)
                System.Threading.Thread.Sleep(1000);

                // Step 17: Click on Save Changes
                IWebElement saveButton = driver.FindElement(By.XPath("//button[contains(text(), 'Save Changes') or contains(text(), 'Save') or @type='submit']"));
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", saveButton);
                System.Threading.Thread.Sleep(500);
                saveButton.Click();

                System.Threading.Thread.Sleep(3000);

                // Verify success
                wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//*[contains(text(), 'success') or contains(text(), 'Success') or contains(text(), 'saved') or contains(text(), 'Saved')]")));

                Assert.Pass("Academic details added successfully");
            }
            catch (Exception ex)
            {
                // Take screenshot on failure
                Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                string screenshotPath = $"screenshot_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                screenshot.SaveAsFile(screenshotPath);

                Assert.Fail($"Test failed: {ex.Message}\nScreenshot saved: {screenshotPath}");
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