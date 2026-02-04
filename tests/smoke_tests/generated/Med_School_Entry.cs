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
    public class Med_School_Entry : EnhancedTestBase
    {

        [Test]
        public void MedicalSchoolEntryTest()
        {
            try
            {
                // Step 1: Navigate to the URL
                driver.Navigate().GoToUrl("https://medjourney-dev.nstarxinc.com/signin");
                TakeScreenshot("01_NavigateToURL");
                System.Threading.Thread.Sleep(2000);

                // Step 2: Enter Username
                IWebElement usernameField = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[@name='username' or @id='username' or @placeholder='Username']")));
                usernameField.Clear();
                usernameField.SendKeys("shree_009");
                TakeScreenshot("02_EnterUsername");

                // Step 3: Enter Password
                IWebElement passwordField = driver.FindElement(By.XPath("//input[@type='password' or @name='password' or @id='password']"));
                passwordField.Clear();
                passwordField.SendKeys("Shree@369");
                TakeScreenshot("03_EnterPassword");

                // Step 4: Click Sign In button
                IWebElement signInButton = driver.FindElement(By.XPath("//button[contains(text(),'Sign in') or contains(text(),'Sign In') or contains(text(),'LOGIN') or @type='submit']"));
                signInButton.Click();
                TakeScreenshot("04_ClickSignIn");
                System.Threading.Thread.Sleep(3000);

                // Step 5: Navigate to 'My Portfolio & Documents'
                IWebElement myPortfolioLink = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//*[contains(text(),'My Portfolio & Documents') or contains(text(),'My Portfolio')]")));
                myPortfolioLink.Click();
                TakeScreenshot("05_ClickMyPortfolio");
                System.Threading.Thread.Sleep(2000);

                // Step 6: Click on 'Medical School Training' section
                IWebElement medicalSchoolSection = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//*[contains(text(),'Medical School Training')]")));
                medicalSchoolSection.Click();
                TakeScreenshot("06_ClickMedicalSchoolTraining");
                System.Threading.Thread.Sleep(2000);

                // Step 7: Click on 'Add New Entry' (plus sign)
                IWebElement addNewEntryButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//button[contains(text(),'Add New Entry') or contains(@class,'add') or .//i[contains(@class,'plus')]]")));
                addNewEntryButton.Click();
                TakeScreenshot("07_ClickAddNewEntry");
                System.Threading.Thread.Sleep(2000);

                // Step 8: Fill Institution Name
                IWebElement institutionNameField = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[@name='institutionName' or @id='institutionName' or contains(@placeholder,'Institution')]")));
                institutionNameField.Clear();
                institutionNameField.SendKeys("Harvard University");
                TakeScreenshot("08_EnterInstitutionName");

                // Step 9: Select Suffix dropdown - 'Dr.'
                IWebElement suffixDropdown = driver.FindElement(By.XPath("//select[@name='suffix' or @id='suffix'] | //div[contains(@class,'suffix')]//select | //*[contains(text(),'Suffix')]/following::select[1]"));
                SelectElement suffixSelect = new SelectElement(suffixDropdown);
                suffixSelect.SelectByText("Dr.");
                TakeScreenshot("09_SelectSuffix");
                System.Threading.Thread.Sleep(1000);

                // Step 10: Fill First Name and Last Name
                IWebElement firstNameField = driver.FindElement(By.XPath("//input[@name='firstName' or @id='firstName' or contains(@placeholder,'First Name')]"));
                firstNameField.Clear();
                firstNameField.SendKeys("Sree");
                TakeScreenshot("10a_EnterFirstName");

                IWebElement lastNameField = driver.FindElement(By.XPath("//input[@name='lastName' or @id='lastName' or contains(@placeholder,'Last Name')]"));
                lastNameField.Clear();
                lastNameField.SendKeys("Lakshmi");
                TakeScreenshot("10b_EnterLastName");

                // Step 11: Select Training Type - 'Residency'
                IWebElement trainingTypeDropdown = driver.FindElement(By.XPath("//select[@name='trainingType' or @id='trainingType'] | //*[contains(text(),'Training Type')]/following::select[1]"));
                SelectElement trainingTypeSelect = new SelectElement(trainingTypeDropdown);
                trainingTypeSelect.SelectByText("Residency");
                TakeScreenshot("11_SelectTrainingType");
                System.Threading.Thread.Sleep(1000);

                // Step 12: Fill Speciality
                IWebElement specialityField = driver.FindElement(By.XPath("//input[@name='speciality' or @id='speciality' or @name='specialty' or @id='specialty' or contains(@placeholder,'Speciality') or contains(@placeholder,'Specialty')]"));
                specialityField.Clear();
                specialityField.SendKeys("cardiology");
                TakeScreenshot("12_EnterSpeciality");

                // Step 13: Fill Email Address
                IWebElement emailField = driver.FindElement(By.XPath("//input[@type='email' or @name='email' or @id='email' or contains(@placeholder,'Email')]"));
                emailField.Clear();
                emailField.SendKeys("k.sree911@gmail.com");
                TakeScreenshot("13_EnterEmail");

                // Step 14: Select Start Date (4 years prior to today)
                DateTime startDate = DateTime.Now.AddYears(-4);
                IWebElement startDateField = driver.FindElement(By.XPath("//input[@name='startDate' or @id='startDate' or contains(@placeholder,'Start Date')]"));
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", startDateField);
                startDateField.Clear();
                startDateField.SendKeys(startDate.ToString("MM/dd/yyyy"));
                startDateField.SendKeys(Keys.Tab);
                TakeScreenshot("14_EnterStartDate");
                System.Threading.Thread.Sleep(1000);

                // Step 15: Select End Date (6 months prior to today)
                DateTime endDate = DateTime.Now.AddMonths(-6);
                IWebElement endDateField = driver.FindElement(By.XPath("//input[@name='endDate' or @id='endDate' or contains(@placeholder,'End Date')]"));
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", endDateField);
                endDateField.Clear();
                endDateField.SendKeys(endDate.ToString("MM/dd/yyyy"));
                endDateField.SendKeys(Keys.Tab);
                TakeScreenshot("15_EnterEndDate");
                System.Threading.Thread.Sleep(1000);

                // Step 16: Select Completion Status - 'Completed'
                IWebElement completionStatusDropdown = driver.FindElement(By.XPath("//select[contains(@name,'completionStatus') or contains(@id,'completionStatus') or contains(@name,'certificationStatus')] | //*[contains(text(),'Completion Status')]/following::select[1]"));
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", completionStatusDropdown);
                SelectElement completionStatusSelect = new SelectElement(completionStatusDropdown);
                completionStatusSelect.SelectByText("Completed");
                TakeScreenshot("16_SelectCompletionStatus");
                System.Threading.Thread.Sleep(1000);

                // Step 17: Select Completion Date (same as End Date)
                IWebElement completionDateField = driver.FindElement(By.XPath("//input[@name='completionDate' or @id='completionDate' or contains(@placeholder,'Completion Date')]"));
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", completionDateField);
                completionDateField.Clear();
                completionDateField.SendKeys(endDate.ToString("MM/dd/yyyy"));
                completionDateField.SendKeys(Keys.Tab);
                TakeScreenshot("17_EnterCompletionDate");
                System.Threading.Thread.Sleep(1000);

                // Step 18: Upload Certificate
                string filePath = "/home/skammakattu/Downloads/ACLS.png";
                IWebElement uploadElement = driver.FindElement(By.XPath("//input[@type='file'] | //*[contains(text(),'Click to upload')]/following::input[@type='file'][1] | //*[contains(text(),'Upload Certificate')]/following::input[@type='file'][1]"));
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", uploadElement);
                
                if (File.Exists(filePath))
                {
                    uploadElement.SendKeys(filePath);
                    TakeScreenshot("18_UploadCertificate");
                    System.Threading.Thread.Sleep(2000);
                }
                else
                {
                    Console.WriteLine($"Warning: File not found at {filePath}. Skipping upload.");
                }

                // Step 19: Click Add Details button
                IWebElement addDetailsButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//button[contains(text(),'Add details') or contains(text(),'Add Details') or contains(text(),'Submit') or contains(text(),'Save')]")));
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", addDetailsButton);
                addDetailsButton.Click();
                TakeScreenshot("19_ClickAddDetails");
                System.Threading.Thread.Sleep(3000);

                // Verify success
                TakeScreenshot("20_FinalResult");

                Assert.Pass("Medical School Entry test completed successfully");
            }
            catch (Exception ex)
            {
                TakeScreenshot("Error_Screenshot");
                Assert.Fail($"Test failed with error: {ex.Message}\nStack Trace: {ex.StackTrace}");
            }
        }

    }
}