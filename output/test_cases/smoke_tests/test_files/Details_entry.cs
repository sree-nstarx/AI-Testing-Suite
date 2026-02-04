using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace MedJourneyTests
{
    [TestFixture]
    public class Details_entry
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
        public void TestDetailsEntry()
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

                // Step 4: Click Sign In button
                IWebElement signInButton = driver.FindElement(By.XPath("//button[contains(text(), 'Sign In') or contains(text(), 'sign in') or contains(text(), 'Login') or @type='submit']"));
                signInButton.Click();
                Thread.Sleep(3000);

                // Step 5: Navigate to 'My Portfolio & Documents'
                IWebElement myPortfolioLink = wait.Until(d => d.FindElement(By.XPath("//*[contains(text(), 'My Portfolio') or contains(text(), 'Portfolio & Documents')]")));
                myPortfolioLink.Click();
                Thread.Sleep(2000);

                // Step 6: Click on Academic Details section
                IWebElement academicDetailsSection = wait.Until(d => d.FindElement(By.XPath("//*[contains(text(), 'Academic Details') or contains(text(), 'Academic')]")));
                academicDetailsSection.Click();
                Thread.Sleep(2000);

                // Step 7: Click on 'Add New Entry' plus sign under Medical Schools Education
                IWebElement addNewEntryButton = wait.Until(d => d.FindElement(By.XPath("//button[contains(@class, 'add') or contains(., '+') or contains(text(), 'Add New Entry')]//*[name()='svg'] | //button[contains(text(), 'Add New Entry')] | //*[contains(@aria-label, 'add') or contains(@title, 'Add')]")));
                addNewEntryButton.Click();
                Thread.Sleep(2000);

                // Step 8: Click on Add Degree or Degree Award field
                IWebElement degreeAwardField = wait.Until(d => d.FindElement(By.XPath("//input[@name='degreeAward' or @id='degreeAward' or contains(@placeholder, 'Degree') or @name='degree']")));
                degreeAwardField.Click();
                Thread.Sleep(500);

                // Step 9: Enter degree name as 'Doctor of Medicine'
                degreeAwardField.Clear();
                degreeAwardField.SendKeys("Doctor of Medicine");
                Thread.Sleep(500);

                // Step 10: Enter institution name
                IWebElement institutionNameField = driver.FindElement(By.XPath("//input[@name='institutionName' or @id='institutionName' or contains(@placeholder, 'Institution') or contains(@placeholder, 'College') or contains(@placeholder, 'University')]"));
                institutionNameField.Clear();
                institutionNameField.SendKeys("Harvard Medical School");
                Thread.Sleep(500);

                // Step 11: Enter official email address
                IWebElement officialEmailField = driver.FindElement(By.XPath("//input[@name='officialEmail' or @id='officialEmail' or contains(@placeholder, 'Email') or @type='email']"));
                officialEmailField.Clear();
                officialEmailField.SendKeys("admissions@hms.harvard.edu");
                Thread.Sleep(500);

                // Step 12: Select country from dropdown
                IWebElement countryDropdown = driver.FindElement(By.XPath("//select[@name='country' or @id='country'] | //div[contains(@class, 'country') or contains(text(), 'Country')]//select | //*[contains(@name, 'country')]"));
                SelectElement countrySelect = new SelectElement(countryDropdown);
                countrySelect.SelectByText("United States");
                Thread.Sleep(1000);

                // Step 13: Select state/province from dropdown
                IWebElement stateDropdown = wait.Until(d => d.FindElement(By.XPath("//select[@name='state' or @id='state' or @name='stateProvince' or @id='stateProvince'] | //div[contains(@class, 'state') or contains(text(), 'State')]//select")));
                SelectElement stateSelect = new SelectElement(stateDropdown);
                stateSelect.SelectByText("Massachusetts");
                Thread.Sleep(500);

                // Step 14: Select Graduation Status as 'Graduated'
                IWebElement graduationStatusDropdown = driver.FindElement(By.XPath("//select[@name='graduationStatus' or @id='graduationStatus' or contains(@name, 'status')] | //div[contains(text(), 'Graduation Status')]//select"));
                SelectElement graduationStatusSelect = new SelectElement(graduationStatusDropdown);
                graduationStatusSelect.SelectByText("Graduated");
                Thread.Sleep(500);

                // Step 15: Enter GPA as 8.98
                IWebElement gpaField = driver.FindElement(By.XPath("//input[@name='gpa' or @id='gpa' or contains(@placeholder, 'GPA') or contains(@placeholder, 'Percentage')]"));
                gpaField.Clear();
                gpaField.SendKeys("8.98");
                Thread.Sleep(500);

                // Step 16: Select Start Date (four years prior to today)
                DateTime startDate = DateTime.Now.AddYears(-4);
                IWebElement startDateField = driver.FindElement(By.XPath("//input[@name='startDate' or @id='startDate' or contains(@placeholder, 'Start Date')]"));
                startDateField.Clear();
                startDateField.SendKeys(startDate.ToString("MM/dd/yyyy"));
                startDateField.SendKeys(Keys.Tab);
                Thread.Sleep(500);

                // Step 17: Select End Date (next year same day)
                DateTime endDate = DateTime.Now.AddYears(1);
                IWebElement endDateField = driver.FindElement(By.XPath("//input[@name='endDate' or @id='endDate' or contains(@placeholder, 'End Date')]"));
                endDateField.Clear();
                endDateField.SendKeys(endDate.ToString("MM/dd/yyyy"));
                endDateField.SendKeys(Keys.Tab);
                Thread.Sleep(1000);

                // Step 18: Review all entered details (implicit validation)
                Thread.Sleep(2000);

                // Step 19: Click Save/Submit button
                IWebElement saveButton = driver.FindElement(By.XPath("//button[contains(text(), 'Save') or contains(text(), 'Submit') or @type='submit']"));
                saveButton.Click();
                Thread.Sleep(3000);

                // Verify success
                IWebElement successMessage = wait.Until(d => d.FindElement(By.XPath("//*[contains(text(), 'success') or contains(text(), 'Success') or contains(text(), 'saved') or contains(text(), 'added')]")));
                Assert.IsNotNull(successMessage, "Details entry was not successful");
                
                Console.WriteLine("Test Passed: Details entry completed successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Test Failed: {ex.Message}");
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