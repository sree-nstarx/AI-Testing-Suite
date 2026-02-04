using System;
using System.IO;
using System.Threading;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace MedJourneyTests.SmokeTests
{
    [TestFixture]
    public class ACLS_Cert : TestBase
    {
        [Test]
        public void TestACLS_Certificate()
        {
            try
            {
                // Step 1: Navigate to the URL
                driver.Navigate().GoToUrl("https://medjourney-dev.nstarxinc.com/signin");
                System.Threading.Thread.Sleep(2000);
                TakeScreenshot("01_NavigateToSignIn");

                // Step 2: Enter Username - React-compatible with native setter
                IWebElement usernameField = wait.Until(ExpectedConditions.ElementIsVisible(
                    By.XPath("//input[@type='text' and (contains(@placeholder, 'user') or contains(@placeholder, 'User'))] | //input[@type='text'][1]")));
                ((IJavaScriptExecutor)driver).ExecuteScript(@"
                    var element = arguments[0];
                    var value = arguments[1];
                    var nativeInputValueSetter = Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype, 'value').set;
                    nativeInputValueSetter.call(element, value);
                    element.dispatchEvent(new Event('input', { bubbles: true }));
                ", usernameField, "shree_009");
                TakeScreenshot("02_EnterUsername");
                Console.WriteLine("✅ Username entered: shree_009");
                Thread.Sleep(300);

                // Step 3: Enter Password - React-compatible with native setter
                IWebElement passwordField = driver.FindElement(By.XPath("//input[@type='password']"));
                ((IJavaScriptExecutor)driver).ExecuteScript(@"
                    var element = arguments[0];
                    var value = arguments[1];
                    var nativeInputValueSetter = Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype, 'value').set;
                    nativeInputValueSetter.call(element, value);
                    element.dispatchEvent(new Event('input', { bubbles: true }));
                ", passwordField, "Shree@369");
                TakeScreenshot("03_EnterPassword");
                Console.WriteLine("✅ Password entered");
                Thread.Sleep(300);

                // Step 4: Click Sign In button using JavaScript
                IWebElement signInButton = driver.FindElement(By.XPath("//button[@type='submit']"));
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", signInButton);
                TakeScreenshot("04_ClickSignIn");
                Console.WriteLine("✅ Sign In clicked");
                Thread.Sleep(5000);

                // Step 5: Navigate to 'My Portfolio & Documents'
                IWebElement portfolioMenu = wait.Until(d => d.FindElement(By.XPath("//span[contains(text(), 'My Portfolio & Documents')] | //a[contains(text(), 'My Portfolio & Documents')] | //*[contains(text(), 'My Portfolio & Documents')]")));
                portfolioMenu.Click();
                System.Threading.Thread.Sleep(2000);
                TakeScreenshot("05_ClickMyPortfolio");

                // Step 6: Click on 'Medical School Training' section
                IWebElement medicalSchoolSection = wait.Until(d => d.FindElement(By.XPath("//h3[contains(text(), 'Medical School Training')] | //div[contains(text(), 'Medical School Training')] | //*[contains(text(), 'Medical School Training')]")));
                medicalSchoolSection.Click();
                System.Threading.Thread.Sleep(2000);
                TakeScreenshot("06_ClickMedicalSchoolTraining");

                // Step 7: Click on 'Add New Entry' (plus sign)
                IWebElement addNewEntryButton = wait.Until(d => d.FindElement(By.XPath("//button[contains(text(), 'Add New Entry')] | //button[contains(@class, 'add')] | //*[contains(text(), 'Add New Entry')] | //button[@title='Add New Entry']")));
                addNewEntryButton.Click();
                System.Threading.Thread.Sleep(2000);
                TakeScreenshot("07_ClickAddNewEntry");

                // Step 8: Enter Institution Name
                IWebElement institutionField = wait.Until(d => d.FindElement(By.XPath("//input[@name='institutionName'] | //input[@placeholder='Institution Name'] | //label[contains(text(), 'Institution Name')]/following::input[1]")));
                institutionField.Clear();
                institutionField.SendKeys("Harvard University");
                TakeScreenshot("08_EnterInstitutionName");

                // Step 9: Select Suffix 'Dr.'
                IWebElement suffixDropdown = driver.FindElement(By.XPath("//select[@name='suffix'] | //label[contains(text(), 'Suffix')]/following::select[1] | //*[contains(text(), 'Suffix')]/following::select[1]"));
                SelectElement suffixSelect = new SelectElement(suffixDropdown);
                suffixSelect.SelectByText("Dr.");
                System.Threading.Thread.Sleep(1000);
                TakeScreenshot("09_SelectSuffix");

                // Step 10: Enter First Name and Last Name
                IWebElement firstNameField = driver.FindElement(By.XPath("//input[@name='firstName'] | //input[@placeholder='First Name'] | //label[contains(text(), 'First Name')]/following::input[1]"));
                firstNameField.Clear();
                firstNameField.SendKeys("Sree");
                System.Threading.Thread.Sleep(500);
                
                IWebElement lastNameField = driver.FindElement(By.XPath("//input[@name='lastName'] | //input[@placeholder='Last Name'] | //label[contains(text(), 'Last Name')]/following::input[1]"));
                lastNameField.Clear();
                lastNameField.SendKeys("Vani");
                TakeScreenshot("10_EnterFirstAndLastName");

                // Step 11: Select Training Type 'Residency'
                IWebElement trainingTypeDropdown = driver.FindElement(By.XPath("//select[@name='trainingType'] | //label[contains(text(), 'Training Type')]/following::select[1]"));
                SelectElement trainingTypeSelect = new SelectElement(trainingTypeDropdown);
                trainingTypeSelect.SelectByText("Residency");
                System.Threading.Thread.Sleep(1000);
                TakeScreenshot("11_SelectTrainingType");

                // Step 12: Enter Speciality
                IWebElement specialityField = driver.FindElement(By.XPath("//input[@name='speciality'] | //input[@name='specialty'] | //input[@placeholder='Speciality'] | //label[contains(text(), 'Speciality') or contains(text(), 'Specialty')]/following::input[1]"));
                specialityField.Clear();
                specialityField.SendKeys("cardiology");
                TakeScreenshot("12_EnterSpeciality");

                // Step 13: Enter Email Address
                IWebElement emailField = driver.FindElement(By.XPath("//input[@name='email'] | //input[@type='email'] | //input[@placeholder='Email'] | //label[contains(text(), 'Email')]/following::input[1]"));
                emailField.Clear();
                emailField.SendKeys("dr.srivani@gmail.com");
                TakeScreenshot("13_EnterEmail");

                // Step 14: Select Start Date (4 years prior to today) - React-compatible with event dispatch
                DateTime startDate = DateTime.Now.AddYears(-4);
                string startDateValue = startDate.ToString("yyyy-MM-dd");
                IWebElement startDateField = driver.FindElement(By.XPath("//input[@name='startDate'] | //label[contains(text(), 'Start Date')]/following::input[1]"));
                ((IJavaScriptExecutor)driver).ExecuteScript(@"
                    var element = arguments[0];
                    var value = arguments[1];
                    element.value = value;
                    element.dispatchEvent(new Event('input', { bubbles: true }));
                    element.dispatchEvent(new Event('change', { bubbles: true }));
                ", startDateField, startDateValue);
                Console.WriteLine($"✅ Start Date entered: {startDateValue}");
                System.Threading.Thread.Sleep(1000);
                TakeScreenshot("14_EnterStartDate");

                // Step 15: Select End Date (6 months prior to today) - React-compatible with event dispatch
                DateTime endDate = DateTime.Now.AddMonths(-6);
                string endDateValue = endDate.ToString("yyyy-MM-dd");
                IWebElement endDateField = driver.FindElement(By.XPath("//input[@name='endDate'] | //label[contains(text(), 'End Date')]/following::input[1]"));
                ((IJavaScriptExecutor)driver).ExecuteScript(@"
                    var element = arguments[0];
                    var value = arguments[1];
                    element.value = value;
                    element.dispatchEvent(new Event('input', { bubbles: true }));
                    element.dispatchEvent(new Event('change', { bubbles: true }));
                ", endDateField, endDateValue);
                Console.WriteLine($"✅ End Date entered: {endDateValue}");
                System.Threading.Thread.Sleep(1000);
                TakeScreenshot("15_EnterEndDate");

                // Step 16: Select Completion Status 'Completed'
                IWebElement completionStatusDropdown = driver.FindElement(By.XPath("//select[@name='completionStatus'] | //label[contains(text(), 'Completion Status')]/following::select[1]"));
                SelectElement completionStatusSelect = new SelectElement(completionStatusDropdown);
                completionStatusSelect.SelectByText("Completed");
                System.Threading.Thread.Sleep(1000);
                TakeScreenshot("16_SelectCompletionStatus");

                // Step 17: Select Completion Date (same as End Date) - React-compatible with event dispatch
                IWebElement completionDateField = driver.FindElement(By.XPath("//input[@name='completionDate'] | //label[contains(text(), 'Completion Date')]/following::input[1]"));
                ((IJavaScriptExecutor)driver).ExecuteScript(@"
                    var element = arguments[0];
                    var value = arguments[1];
                    element.value = value;
                    element.dispatchEvent(new Event('input', { bubbles: true }));
                    element.dispatchEvent(new Event('change', { bubbles: true }));
                ", completionDateField, endDateValue);
                Console.WriteLine($"✅ Completion Date entered: {endDateValue}");
                System.Threading.Thread.Sleep(1000);
                TakeScreenshot("17_EnterCompletionDate");

                // Step 18: Upload Certificate
                string filePath = "/home/skammakattu/Downloads/ACLS.png";
                IWebElement uploadElement = driver.FindElement(By.XPath("//input[@type='file'] | //label[contains(text(), 'Click to upload')]/following::input[@type='file'][1] | //*[contains(text(), 'Click to upload')]/following::input[@type='file'][1]"));
                uploadElement.SendKeys(filePath);
                System.Threading.Thread.Sleep(2000);
                TakeScreenshot("18_UploadCertificate");

                // Step 19: Click on 'Add details'
                IWebElement addDetailsButton = driver.FindElement(By.XPath("//button[contains(text(), 'Add details')] | //button[contains(text(), 'Add Details')] | //button[@type='submit']"));
                addDetailsButton.Click();
                System.Threading.Thread.Sleep(3000);
                TakeScreenshot("19_ClickAddDetails");

                // Verify success
                TakeScreenshot("20_Final_Result");

                Console.WriteLine("✅ ACLS Certificate test completed successfully");
            }
            catch (NUnit.Framework.SuccessException)
            {
                // Re-throw success exceptions to let them propagate
                throw;
            }
            catch (Exception ex)
            {
                TakeScreenshot("Error");
                Console.WriteLine($"❌ Test failed: {ex.Message}");
                Assert.Fail($"Test failed: {ex.Message}\n{ex.StackTrace}");
            }
        }
    }
}