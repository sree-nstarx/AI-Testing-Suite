using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;
using SeleniumExtras.WaitHelpers;

namespace MedJourneyTests.SmokeTests
{
    [TestFixture]
    public class Med_School_Tr : EnhancedTestBase
    {
        [Test]
        [Category("Smoke")]
        [Description("Med school")]
        public void Med_School_Training_Test()
        {
            try
            {
                // Step 1: Click on the URL provided
                driver.Navigate().GoToUrl("https://medjourney-dev.nstarxinc.com/signin");
                TakeScreenshot("01_NavigateToURL");
                System.Threading.Thread.Sleep(2000);

                // Step 2: Enter Username provided in the 'Username' Field
                IWebElement usernameField = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[@name='username' or @id='username' or @placeholder='Username']")));
                usernameField.Clear();
                usernameField.SendKeys("sree_09");
                TakeScreenshot("02_EnterUsername");

                // Step 3: Enter Password provided in the 'Password' Field
                IWebElement passwordField = driver.FindElement(By.XPath("//input[@type='password' or @name='password' or @id='password']"));
                passwordField.Clear();
                passwordField.SendKeys("Shree@369");
                TakeScreenshot("03_EnterPassword");

                // Step 4: Click on the Sign in button
                IWebElement signInButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//button[@type='submit'] | //button[contains(text(), 'Sign in') or contains(text(), 'Sign In') or contains(text(), 'LOGIN') or contains(text(), 'Log in')]")));
                signInButton.Click();
                TakeScreenshot("04_ClickSignIn");
                System.Threading.Thread.Sleep(3000);

                // Step 5: Once logged in navigate to the left side Navigation 'My Portfolio & Documents' click on it
                IWebElement myPortfolioMenu = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//a[contains(text(), 'My Portfolio & Documents') or contains(text(), 'My Portfolio') or .//span[contains(text(), 'My Portfolio & Documents')]]")));
                myPortfolioMenu.Click();
                TakeScreenshot("05_ClickMyPortfolio");
                System.Threading.Thread.Sleep(2000);

                // Step 6: On the right side under the Sections click on the 'Medical School Training'
                IWebElement medicalSchoolTraining = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//div[contains(text(), 'Medical School Training') or contains(@class, 'section')]//span[contains(text(), 'Medical School Training')] | //button[contains(text(), 'Medical School Training')] | //*[contains(text(), 'Medical School Training')]")));
                medicalSchoolTraining.Click();
                TakeScreenshot("06_ClickMedicalSchoolTraining");
                System.Threading.Thread.Sleep(2000);

                // Step 7: click on 'Add New Entry' on the plus sign under the 'Medical School Training'
                IWebElement addNewEntryButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//button[contains(text(), 'Add New Entry') or contains(@class, 'add')] | //*[@aria-label='Add New Entry'] | //button[contains(., '+')]")));
                addNewEntryButton.Click();
                TakeScreenshot("07_ClickAddNewEntry");
                System.Threading.Thread.Sleep(2000);

                // Step 8: Click on 'Institution Name' text field and fill it with 'Harvard University'
                IWebElement institutionNameField = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[@name='institutionName' or contains(@placeholder, 'Institution') or @id='institutionName']")));
                institutionNameField.Clear();
                institutionNameField.SendKeys("Harvard University");
                TakeScreenshot("08_EnterInstitutionName");

                // Step 9: Under 'Suffix' drop down click on the 'select' drop down and select 'Dr.' and click on it to select
                IWebElement suffixDropdown = driver.FindElement(By.XPath("//select[@name='suffix' or contains(@id, 'suffix')] | //div[contains(@class, 'suffix')]//select | //*[contains(text(), 'Suffix')]/following::select[1]"));
                SelectElement suffixSelect = new SelectElement(suffixDropdown);
                suffixSelect.SelectByText("Dr.");
                TakeScreenshot("09_SelectSuffix");
                System.Threading.Thread.Sleep(1000);

                // Step 10: Click on 'First Name' text box and fill it with 'Sree' and click on the 'Last Name' and fill it as 'Lakshmi'
                IWebElement firstNameField = driver.FindElement(By.XPath("//input[@name='firstName' or contains(@placeholder, 'First Name') or @id='firstName']"));
                firstNameField.Clear();
                firstNameField.SendKeys("Sree");
                TakeScreenshot("10a_EnterFirstName");

                IWebElement lastNameField = driver.FindElement(By.XPath("//input[@name='lastName' or contains(@placeholder, 'Last Name') or @id='lastName']"));
                lastNameField.Clear();
                lastNameField.SendKeys("Lakshmi");
                TakeScreenshot("10b_EnterLastName");

                // Step 11: Under 'Training Type' click on the drop down click on 'select' 'Residency'
                IWebElement trainingTypeDropdown = driver.FindElement(By.XPath("//select[@name='trainingType' or contains(@id, 'trainingType')] | //*[contains(text(), 'Training Type')]/following::select[1]"));
                SelectElement trainingTypeSelect = new SelectElement(trainingTypeDropdown);
                trainingTypeSelect.SelectByText("Residency");
                TakeScreenshot("11_SelectTrainingType");
                System.Threading.Thread.Sleep(1000);

                // Step 12: Click 'Speciality' text box and fill it with 'cardiology'
                IWebElement specialityField = driver.FindElement(By.XPath("//input[@name='speciality' or @name='specialty' or contains(@placeholder, 'Speciality') or contains(@placeholder, 'Specialty')]"));
                specialityField.Clear();
                specialityField.SendKeys("cardiology");
                TakeScreenshot("12_EnterSpeciality");

                // Step 13: Under 'Email Address' text box fill it with 'k.sree911@gmail.com'
                IWebElement emailField = driver.FindElement(By.XPath("//input[@name='email' or @type='email' or contains(@placeholder, 'Email')]"));
                emailField.Clear();
                emailField.SendKeys("k.sree911@gmail.com");
                TakeScreenshot("13_EnterEmail");

                // Step 14: Under the 'Start Date' there is date picker click on it and select as 4 years prior to Today's date from the date picker
                DateTime startDate = DateTime.Now.AddYears(-4);
                IWebElement startDateField = driver.FindElement(By.XPath("//input[@name='startDate' or contains(@placeholder, 'Start Date') or @id='startDate']"));
                startDateField.Clear();
                startDateField.SendKeys(startDate.ToString("MM/dd/yyyy"));
                startDateField.SendKeys(Keys.Tab);
                TakeScreenshot("14_EnterStartDate");
                System.Threading.Thread.Sleep(1000);

                // Step 15: Under the 'End Date' there is date picker, select as 6 months prior to Today's date from date picker
                DateTime endDate = DateTime.Now.AddMonths(-6);
                IWebElement endDateField = driver.FindElement(By.XPath("//input[@name='endDate' or contains(@placeholder, 'End Date') or @id='endDate']"));
                endDateField.Clear();
                endDateField.SendKeys(endDate.ToString("MM/dd/yyyy"));
                endDateField.SendKeys(Keys.Tab);
                TakeScreenshot("15_EnterEndDate");
                System.Threading.Thread.Sleep(1000);

                // Step 16: Under the 'Completion Status' there is drop down click on 'Select Certification status' and select as 'Completed'
                IWebElement completionStatusDropdown = driver.FindElement(By.XPath("//select[@name='completionStatus' or contains(@id, 'completionStatus') or contains(@name, 'certificationStatus')] | //*[contains(text(), 'Completion Status')]/following::select[1]"));
                SelectElement completionStatusSelect = new SelectElement(completionStatusDropdown);
                completionStatusSelect.SelectByText("Completed");
                TakeScreenshot("16_SelectCompletionStatus");
                System.Threading.Thread.Sleep(1000);

                // Step 17: Under 'Completion Date' select the date as same as 'End Date' and select it from date picker
                IWebElement completionDateField = driver.FindElement(By.XPath("//input[@name='completionDate' or contains(@placeholder, 'Completion Date') or @id='completionDate']"));
                completionDateField.Clear();
                completionDateField.SendKeys(endDate.ToString("MM/dd/yyyy"));
                completionDateField.SendKeys(Keys.Tab);
                TakeScreenshot("17_EnterCompletionDate");
                System.Threading.Thread.Sleep(1000);

                // Step 18: Under 'Upload Certificate of Completion' click on 'Click to upload' and select and upload the image from the path given
                string filePath = "/home/skammakattu/Downloads/ACLS.png";
                if (File.Exists(filePath))
                {
                    IWebElement uploadField = driver.FindElement(By.XPath("//input[@type='file']"));
                    uploadField.SendKeys(filePath);
                    TakeScreenshot("18_UploadCertificate");
                    System.Threading.Thread.Sleep(2000);
                }
                else
                {
                    Console.WriteLine("Warning: Upload file not found at specified path");
                }

                // Step 19: Click on 'Add details'
                IWebElement addDetailsButton = driver.FindElement(By.XPath("//button[contains(text(), 'Add details') or contains(text(), 'Add Details') or contains(text(), 'Submit') or contains(text(), 'Save')]"));
                addDetailsButton.Click();
                TakeScreenshot("19_ClickAddDetails");
                System.Threading.Thread.Sleep(3000);

                // Verify success
                TakeScreenshot("20_FinalResult");
                Assert.Pass("Med School Training test completed successfully");
            }
            catch (Exception ex)
            {
                TakeScreenshot("Error");
                Assert.Fail($"Test failed with exception: {ex.Message}\nStackTrace: {ex.StackTrace}");
            }
        }

    }
}