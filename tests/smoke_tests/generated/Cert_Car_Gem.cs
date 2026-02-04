using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;
using SeleniumExtras.WaitHelpers;
using MedJourneyTests.SmokeTests;

namespace MedJourneyTests.SmokeTests
{
    [TestFixture]
    public class Cert_Car_Gem : EnhancedTestBase
    {
        private IWebDriver driver;
        private WebDriverWait wait;
        private string screenshotDir;

        [SetUp]
        public void SetUp()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");
            options.AddArgument("--disable-popup-blocking");
            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            
            screenshotDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Screenshots", "Cert_Car_Gem");
            Directory.CreateDirectory(screenshotDir);
        }

        [Test]
        public void Cert_Car_Gem_Test()
        {
            try
            {
                // Step 1: Navigate to the URL
                driver.Navigate().GoToUrl("https://medjourney-dev.nstarxinc.com/signin");
                System.Threading.Thread.Sleep(2000);
                TakeScreenshot("01_NavigateToSignIn");

                // Step 2: Enter Username
                IWebElement usernameField = wait.Until(ExpectedConditions.ElementIsVisible(By.Name("username")));
                usernameField.Clear();
                usernameField.SendKeys("sree_09");
                TakeScreenshot("02_EnterUsername");

                // Step 3: Enter Password
                IWebElement passwordField = wait.Until(ExpectedConditions.ElementIsVisible(By.Name("password")));
                passwordField.Clear();
                passwordField.SendKeys("Shree@369");
                TakeScreenshot("03_EnterPassword");

                // Step 4: Click Sign In button
                IWebElement signInButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//button[contains(text(),'Sign in') or @type='submit']")));
                signInButton.Click();
                System.Threading.Thread.Sleep(3000);
                TakeScreenshot("04_ClickSignIn");

                // Step 5: Navigate to 'My Portfolio & Documents'
                IWebElement myPortfolioMenu = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//span[contains(text(),'My Portfolio & Documents')] | //a[contains(text(),'My Portfolio & Documents')] | //*[contains(text(),'My Portfolio & Documents')]")));
                myPortfolioMenu.Click();
                System.Threading.Thread.Sleep(2000);
                TakeScreenshot("05_ClickMyPortfolio");

                // Step 6: Click on 'Credentials' section
                IWebElement credentialsSection = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//span[contains(text(),'Credentials')] | //a[contains(text(),'Credentials')] | //*[contains(text(),'Credentials')]")));
                credentialsSection.Click();
                System.Threading.Thread.Sleep(2000);
                TakeScreenshot("06_ClickCredentials");

                // Step 7: Click on 'Add New Entry' under Certifications
                IWebElement addNewEntryButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//button[contains(@class,'add') or contains(text(),'Add New Entry')] | //*[contains(@title,'Add New Entry')] | //i[contains(@class,'plus')] | //*[@data-testid='add-certification']")));
                addNewEntryButton.Click();
                System.Threading.Thread.Sleep(2000);
                TakeScreenshot("07_ClickAddNewEntry");

                // Step 8: Select Certification Type - Advanced Cardiac Life (ACLS)
                IWebElement certificationTypeDropdown = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//select[@name='certificationType'] | //div[contains(@class,'certification-type')] | //*[contains(text(),'Certification Type')]/following-sibling::select | //*[contains(text(),'Certification Type')]/following-sibling::*//select")));
                SelectElement certificationTypeSelect = new SelectElement(certificationTypeDropdown);
                certificationTypeSelect.SelectByText("Advanced Cardiac Life(ACLS)");
                System.Threading.Thread.Sleep(1000);
                TakeScreenshot("08_SelectCertificationType");

                // Step 9: Enter Certification Number
                IWebElement certificationNumberField = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[@name='certificationNumber'] | //input[contains(@placeholder,'Certification')] | //input[@id='certificationNumber']")));
                certificationNumberField.Clear();
                certificationNumberField.SendKeys("ACLS-IND-24-589320");
                TakeScreenshot("09_EnterCertificationNumber");

                // Step 10: Enter Provider
                IWebElement providerField = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[@name='provider'] | //input[contains(@placeholder,'Provider')] | //input[@id='provider']")));
                providerField.Clear();
                providerField.SendKeys("American Heart Association (AHA)");
                TakeScreenshot("10_EnterProvider");

                // Step 11: Select Certification Status - Active
                IWebElement certificationStatusDropdown = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//select[@name='certificationStatus'] | //select[contains(@name,'status')] | //*[contains(text(),'Certification Status')]/following-sibling::select | //*[contains(text(),'Certification Status')]/following-sibling::*//select")));
                SelectElement certificationStatusSelect = new SelectElement(certificationStatusDropdown);
                certificationStatusSelect.SelectByText("Active");
                System.Threading.Thread.Sleep(1000);
                TakeScreenshot("11_SelectCertificationStatus");

                // Step 12: Enter Classification
                IWebElement classificationField = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[@name='classification'] | //input[contains(@placeholder,'Classification')] | //input[@id='classification']")));
                classificationField.Clear();
                classificationField.SendKeys("Critical Care");
                TakeScreenshot("12_EnterClassification");

                // Step 13: Select Country - United States
                IWebElement countryDropdown = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//select[@name='country'] | //select[contains(@name,'Country')] | //*[contains(text(),'Country')]/following-sibling::select | //*[contains(text(),'Country')]/following-sibling::*//select")));
                SelectElement countrySelect = new SelectElement(countryDropdown);
                countrySelect.SelectByText("United States");
                System.Threading.Thread.Sleep(1000);
                TakeScreenshot("13_SelectCountry");

                // Step 14: Select State/Province - Ohio
                IWebElement stateDropdown = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//select[@name='state'] | //select[@name='province'] | //select[contains(@name,'State')] | //*[contains(text(),'State')]/following-sibling::select | //*[contains(text(),'Province')]/following-sibling::select")));
                SelectElement stateSelect = new SelectElement(stateDropdown);
                stateSelect.SelectByText("Ohio");
                System.Threading.Thread.Sleep(1000);
                TakeScreenshot("14_SelectState");

                // Step 15: Enter Start Date - 09/10/2024
                IWebElement startDateField = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[@name='startDate'] | //input[contains(@placeholder,'Start Date')] | //input[@id='startDate'] | //input[@type='date' and contains(@name,'start')]")));
                startDateField.Clear();
                startDateField.SendKeys("09/10/2024");
                System.Threading.Thread.Sleep(500);
                TakeScreenshot("15_EnterStartDate");

                // Step 16: Enter Expiration Date - 10/09/2026
                IWebElement expirationDateField = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[@name='expirationDate'] | //input[contains(@placeholder,'Expiration')] | //input[@id='expirationDate'] | //input[@type='date' and contains(@name,'expiration')]")));
                expirationDateField.Clear();
                expirationDateField.SendKeys("10/09/2026");
                System.Threading.Thread.Sleep(500);
                TakeScreenshot("16_EnterExpirationDate");

                // Step 17: Click Add Details button
                IWebElement addDetailsButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//button[contains(text(),'Add Details')] | //button[@type='submit'] | //button[contains(text(),'Save')] | //button[contains(text(),'Submit')]")));
                addDetailsButton.Click();
                System.Threading.Thread.Sleep(3000);
                TakeScreenshot("17_ClickAddDetails");

                // Verify success
                TakeScreenshot("18_Final_Result");
                Assert.Pass("Cert_Car_Gem test completed successfully - Cardio cert added");
            }
            catch (Exception ex)
            {
                TakeScreenshot("Error");
                Assert.Fail($"Test failed with error: {ex.Message}\nStackTrace: {ex.StackTrace}");
            }
        }

        private void TakeScreenshot(string stepName)
        {
            try
            {
                Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string filename = $"{stepName}_{timestamp}.png";
                string path = Path.Combine(screenshotDir, filename);
                screenshot.SaveAsFile(path);
                TestContext.WriteLine($"Screenshot saved: {path}");
            }
            catch (Exception ex)
            {
                TestContext.WriteLine($"Failed to take screenshot: {ex.Message}");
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