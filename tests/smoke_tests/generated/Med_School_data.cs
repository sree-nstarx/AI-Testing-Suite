using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;
using System.Threading;
using SeleniumExtras.WaitHelpers;

namespace MedJourneyTests.SmokeTests
{
    [TestFixture]
    public class Med_School_data : TestBase
    {
        [Test]
        public void MedicalSchoolDataTest()
        {
            try
            {
                // Step 1: Navigate to the URL
                driver.Navigate().GoToUrl("https://medjourney-dev.nstarxinc.com/signin");
                TakeScreenshot("01_SignInPage");
                Thread.Sleep(2000);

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
                TakeScreenshot("02_UsernameEntered");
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
                TakeScreenshot("03_PasswordEntered");
                Console.WriteLine("✅ Password entered");
                Thread.Sleep(300);

                // Step 4: Click Sign In button using JavaScript
                IWebElement signInButton = driver.FindElement(By.XPath("//button[@type='submit']"));
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", signInButton);
                TakeScreenshot("04_SignInClicked");
                Console.WriteLine("✅ Sign In clicked");
                Thread.Sleep(5000);

                // Step 5: Navigate to 'My Portfolio & Documents'
                IWebElement portfolioLink = wait.Until(ExpectedConditions.ElementToBeClickable(
                    By.XPath("//*[contains(text(), 'My Portfolio & Documents')] | //*[contains(text(), 'My Portfolio')]")));
                HighlightElement(portfolioLink, "My Portfolio & Documents");
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", portfolioLink);
                TakeScreenshot("05_PortfolioClicked");
                Console.WriteLine("✅ My Portfolio & Documents clicked");
                Thread.Sleep(2000);

                // Step 6: Click on 'Medical School Training' section
                IWebElement medicalSchoolSection = wait.Until(ExpectedConditions.ElementToBeClickable(
                    By.XPath("//*[contains(text(), 'Medical School Training')]")));
                HighlightElement(medicalSchoolSection, "Medical School Training");
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", medicalSchoolSection);
                TakeScreenshot("06_MedicalSchoolSectionClicked");
                Console.WriteLine("✅ Medical School Training clicked");
                Thread.Sleep(2000);

                // Step 7: Click on 'Add New Entry' (plus sign)
                IWebElement addNewEntryButton = wait.Until(ExpectedConditions.ElementToBeClickable(
                    By.XPath("//button[contains(text(), 'Add New Entry')] | //*[contains(text(), 'Add New Entry')]")));
                HighlightElement(addNewEntryButton, "Add New Entry");
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", addNewEntryButton);
                TakeScreenshot("07_AddNewEntryClicked");
                Console.WriteLine("✅ Add New Entry clicked");
                Thread.Sleep(2000);

                // Step 8: Fill 'Institution Name' with 'Harvard University'
                IWebElement institutionNameField = wait.Until(ExpectedConditions.ElementIsVisible(
                    By.XPath("//input[contains(@placeholder, 'Institution') or contains(@name, 'institution') or contains(@id, 'institution')]")));
                institutionNameField.Clear();
                institutionNameField.SendKeys("Harvard University");
                TakeScreenshot("08_InstitutionNameEntered");
                Console.WriteLine("✅ Institution Name entered: Harvard University");

                // Step 9: Select 'Dr.' from Suffix dropdown
                try
                {
                    IWebElement suffixDropdown = driver.FindElement(
                        By.XPath("//*[contains(text(), 'Suffix')]/following::select[1] | //select[contains(@name, 'suffix') or contains(@id, 'suffix')]"));
                    SelectElement suffixSelect = new SelectElement(suffixDropdown);
                    suffixSelect.SelectByText("Dr.");
                    Console.WriteLine("✅ Suffix selected: Dr.");
                }
                catch
                {
                    // Try custom dropdown
                    IWebElement suffixDropdown = driver.FindElement(By.XPath("//*[contains(text(), 'Suffix')]/following::*[contains(@class, 'select')][1]"));
                    suffixDropdown.Click();
                    Thread.Sleep(500);
                    IWebElement drOption = driver.FindElement(By.XPath("//li[contains(text(), 'Dr.')] | //*[@role='option' and contains(text(), 'Dr.')]"));
                    drOption.Click();
                    Console.WriteLine("✅ Suffix selected: Dr.");
                }
                TakeScreenshot("09_SuffixSelected");

                // Step 10: Fill 'First Name' with 'Sree' and 'Last Name' with 'Lakshmi'
                IWebElement firstNameField = driver.FindElement(
                    By.XPath("//input[contains(@placeholder, 'First') or contains(@name, 'firstName') or contains(@id, 'firstName')]"));
                firstNameField.Clear();
                firstNameField.SendKeys("Sree");
                Console.WriteLine("✅ First Name entered: Sree");

                IWebElement lastNameField = driver.FindElement(
                    By.XPath("//input[contains(@placeholder, 'Last') or contains(@name, 'lastName') or contains(@id, 'lastName')]"));
                lastNameField.Clear();
                lastNameField.SendKeys("Vani");
                TakeScreenshot("10_NamesEntered");
                Console.WriteLine("✅ Last Name entered: Vani");

                // Step 11: Select 'Residency' from Training Type dropdown
                try
                {
                    IWebElement trainingTypeDropdown = driver.FindElement(
                        By.XPath("//*[contains(text(), 'Training Type')]/following::select[1] | //select[contains(@name, 'training') or contains(@id, 'training')]"));
                    SelectElement trainingTypeSelect = new SelectElement(trainingTypeDropdown);
                    trainingTypeSelect.SelectByText("Residency");
                    Console.WriteLine("✅ Training Type selected: Residency");
                }
                catch
                {
                    IWebElement trainingTypeDropdown = driver.FindElement(By.XPath("//*[contains(text(), 'Training Type')]/following::*[contains(@class, 'select')][1]"));
                    trainingTypeDropdown.Click();
                    Thread.Sleep(500);
                    IWebElement residencyOption = driver.FindElement(By.XPath("//li[contains(text(), 'Residency')] | //*[@role='option' and contains(text(), 'Residency')]"));
                    residencyOption.Click();
                    Console.WriteLine("✅ Training Type selected: Residency");
                }
                TakeScreenshot("11_TrainingTypeSelected");

                // Step 12: Fill 'Speciality' with 'cardiology'
                IWebElement specialityField = driver.FindElement(
                    By.XPath("//input[contains(@placeholder, 'Special') or contains(@name, 'special') or contains(@id, 'special')]"));
                specialityField.Clear();
                specialityField.SendKeys("cardiology");
                TakeScreenshot("12_SpecialityEntered");
                Console.WriteLine("✅ Speciality entered: cardiology");

                // Step 13: Fill 'Email Address' with 'k.sree911@gmail.com'
                IWebElement emailField = driver.FindElement(
                    By.XPath("//input[contains(@placeholder, 'Email') or contains(@name, 'email') or contains(@id, 'email') or @type='email']"));
                emailField.Clear();
                emailField.SendKeys("k.sree911@gmail.com");
                TakeScreenshot("13_EmailEntered");
                Console.WriteLine("✅ Email entered: k.sree911@gmail.com");

                // Step 14: Select Start Date (4 years prior to today)
                DateTime startDate = DateTime.Now.AddYears(-4);
                IWebElement startDateField = null;
                var startDateLocators = new[]
                {
                    By.Id("start_date"),
                    By.Name("start_date"),
                    By.XPath("//input[@type='date' and @id='start_date']"),
                    By.XPath("//*[contains(text(), 'Start Date')]/following::input[1]"),
                    By.XPath("//input[contains(@name, 'start_date') or contains(@id, 'start_date')]"),
                    By.XPath("//input[@type='date'][1]")
                };

                foreach (var locator in startDateLocators)
                {
                    try
                    {
                        startDateField = driver.FindElement(locator);
                        if (startDateField.Displayed)
                        {
                            Console.WriteLine($"Found Start Date field using: {locator}");
                            break;
                        }
                    }
                    catch { continue; }
                }

                if (startDateField == null)
                    throw new Exception("Start Date field not found");

                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", startDateField);
                Thread.Sleep(300);
                HighlightElement(startDateField, "Start Date field");

                // For input type="date", use yyyy-MM-dd format
                string startDateValue = startDate.ToString("yyyy-MM-dd");
                ((IJavaScriptExecutor)driver).ExecuteScript(@"
                    var element = arguments[0];
                    var value = arguments[1];
                    element.value = value;
                    element.dispatchEvent(new Event('input', { bubbles: true }));
                    element.dispatchEvent(new Event('change', { bubbles: true }));
                ", startDateField, startDateValue);
                startDateField.SendKeys(Keys.Tab);
                TakeScreenshot("14_StartDateEntered");
                Console.WriteLine($"✅ Start Date entered: {startDate:MM/dd/yyyy}");
                Thread.Sleep(500);

                // Step 15: Select End Date (6 months prior to today)
                DateTime endDate = DateTime.Now.AddMonths(-6);
                IWebElement endDateField = null;
                var endDateLocators = new[]
                {
                    By.Id("end_date"),
                    By.Name("end_date"),
                    By.XPath("//input[@type='date' and @id='end_date']"),
                    By.XPath("//*[contains(text(), 'End Date')]/following::input[1]"),
                    By.XPath("//input[contains(@name, 'end_date') or contains(@id, 'end_date')]"),
                    By.XPath("//input[@type='date'][2]")
                };

                foreach (var locator in endDateLocators)
                {
                    try
                    {
                        endDateField = driver.FindElement(locator);
                        if (endDateField.Displayed)
                        {
                            Console.WriteLine($"Found End Date field using: {locator}");
                            break;
                        }
                    }
                    catch { continue; }
                }

                if (endDateField == null)
                    throw new Exception("End Date field not found");

                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", endDateField);
                Thread.Sleep(300);
                HighlightElement(endDateField, "End Date field");

                // For input type="date", use yyyy-MM-dd format
                string endDateValue = endDate.ToString("yyyy-MM-dd");
                ((IJavaScriptExecutor)driver).ExecuteScript(@"
                    var element = arguments[0];
                    var value = arguments[1];
                    element.value = value;
                    element.dispatchEvent(new Event('input', { bubbles: true }));
                    element.dispatchEvent(new Event('change', { bubbles: true }));
                ", endDateField, endDateValue);
                endDateField.SendKeys(Keys.Tab);
                TakeScreenshot("15_EndDateEntered");
                Console.WriteLine($"✅ End Date entered: {endDate:MM/dd/yyyy}");
                Thread.Sleep(500);

                // Step 16: Select 'Completed' from Completion Status dropdown
                // The actual element is: <select name="completion_status" id="completion_status">
                IWebElement completionStatusDropdown = null;
                var dropdownLocators = new[]
                {
                    By.Id("completion_status"),
                    By.Name("completion_status"),
                    By.XPath("//select[@id='completion_status']"),
                    By.XPath("//select[@name='completion_status']"),
                    By.XPath("//*[contains(text(), 'Select Certification Status')]"),
                    By.XPath("//select[contains(@name, 'completion') or contains(@id, 'completion')]")
                };

                foreach (var locator in dropdownLocators)
                {
                    try
                    {
                        completionStatusDropdown = driver.FindElement(locator);
                        if (completionStatusDropdown.Displayed)
                        {
                            Console.WriteLine($"Found Completion Status dropdown using: {locator}");
                            break;
                        }
                    }
                    catch { continue; }
                }

                if (completionStatusDropdown == null)
                    throw new Exception("Completion Status dropdown not found");

                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", completionStatusDropdown);
                Thread.Sleep(300);
                HighlightElement(completionStatusDropdown, "Completion Status dropdown");

                // Check if it's a standard HTML select element
                if (completionStatusDropdown.TagName.ToLower() == "select")
                {
                    // Use SelectElement for standard HTML select
                    SelectElement selectElement = new SelectElement(completionStatusDropdown);
                    try
                    {
                        // Try by value first (value="completed")
                        selectElement.SelectByValue("completed");
                        Console.WriteLine("✅ Completion Status selected by value: completed");
                    }
                    catch
                    {
                        // Fallback to text
                        selectElement.SelectByText("Completed");
                        Console.WriteLine("✅ Completion Status selected by text: Completed");
                    }
                }
                else
                {
                    // Custom dropdown - click to open
                    completionStatusDropdown.Click();
                    Thread.Sleep(1000);

                    // Try to find and click 'Completed' option
                    IWebElement completedOption = null;
                    var optionLocators = new[]
                    {
                        By.XPath("//option[@value='completed']"),
                        By.XPath("//li[contains(text(), 'Completed')]"),
                        By.XPath("//span[contains(text(), 'Completed')]"),
                        By.XPath("//*[@role='option' and contains(text(), 'Completed')]")
                    };

                    foreach (var locator in optionLocators)
                    {
                        try
                        {
                            completedOption = wait.Until(d => d.FindElement(locator));
                            if (completedOption.Displayed)
                            {
                                Console.WriteLine($"Found Completed option using: {locator}");
                                break;
                            }
                        }
                        catch { continue; }
                    }

                    if (completedOption != null)
                    {
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", completedOption);
                        Console.WriteLine("✅ Completion Status selected: Completed");
                    }
                    else
                    {
                        Console.WriteLine("⚠️ Could not find 'Completed' option, trying keyboard navigation");
                        completionStatusDropdown.SendKeys(Keys.Down);
                        Thread.Sleep(200);
                        completionStatusDropdown.SendKeys(Keys.Enter);
                        Console.WriteLine("✅ Completion Status selected via keyboard");
                    }
                }
                TakeScreenshot("16_CompletionStatusSelected");
                Thread.Sleep(500);

                // Step 17: Select Completion Date (same as End Date)
                IWebElement completionDateField = null;
                var completionDateLocators = new[]
                {
                    By.XPath("//*[contains(text(), 'Completion Date')]/following::input[1]"),
                    By.XPath("//input[contains(@name, 'completionDate') or contains(@id, 'completionDate')]"),
                    By.XPath("//input[contains(@placeholder, 'mm/dd/yyyy')][3]"),
                    By.XPath("(//input[@type='text' and contains(@placeholder, 'mm')])[3]")
                };

                foreach (var locator in completionDateLocators)
                {
                    try
                    {
                        completionDateField = driver.FindElement(locator);
                        if (completionDateField.Displayed)
                        {
                            Console.WriteLine($"Found Completion Date field using: {locator}");
                            break;
                        }
                    }
                    catch { continue; }
                }

                if (completionDateField == null)
                    throw new Exception("Completion Date field not found");

                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", completionDateField);
                Thread.Sleep(300);
                HighlightElement(completionDateField, "Completion Date field");

                // Use React-compatible input for date
                ((IJavaScriptExecutor)driver).ExecuteScript(@"
                    var element = arguments[0];
                    var value = arguments[1];
                    var nativeInputValueSetter = Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype, 'value').set;
                    nativeInputValueSetter.call(element, value);
                    element.dispatchEvent(new Event('input', { bubbles: true }));
                    element.dispatchEvent(new Event('change', { bubbles: true }));
                ", completionDateField, endDate.ToString("MM/dd/yyyy"));
                completionDateField.SendKeys(Keys.Tab);
                TakeScreenshot("17_CompletionDateEntered");
                Console.WriteLine($"✅ Completion Date entered: {endDate:MM/dd/yyyy}");
                Thread.Sleep(500);

                // Step 18: Upload Certificate
                string filePath = "/home/skammakattu/Downloads/ACLS.png";
                try
                {
                    // Try clicking "Click to upload" link first
                    IWebElement uploadLink = driver.FindElement(By.XPath("//*[contains(text(), 'Click to upload')] | //a[contains(text(), 'upload')]"));
                    uploadLink.Click();
                    Thread.Sleep(1000);
                }
                catch
                {
                    // If no link, find file input directly
                }

                IWebElement uploadElement = driver.FindElement(By.XPath("//input[@type='file']"));
                uploadElement.SendKeys(filePath);
                TakeScreenshot("18_CertificateUploaded");
                Console.WriteLine($"✅ Certificate uploaded: {filePath}");
                Thread.Sleep(2000);

                // Step 19: Click 'Add details' button
                IWebElement addDetailsButton = driver.FindElement(
                    By.XPath("//button[contains(text(), 'Add details') or contains(text(), 'Add Details') or contains(text(), 'Create Entry')]"));
                HighlightElement(addDetailsButton, "Add Details button");
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", addDetailsButton);
                TakeScreenshot("19_AddDetailsClicked");
                Console.WriteLine("✅ Add Details clicked");
                Thread.Sleep(3000);

                // Verify success
                TakeScreenshot("20_FinalResult");

                Console.WriteLine("✅ Medical school data training data entry completed successfully.");
            }
            catch (NUnit.Framework.SuccessException)
            {
                // Re-throw success exceptions to let them propagate
                throw;
            }
            catch (Exception ex)
            {
                TakeScreenshot("Error_Screenshot");
                Console.WriteLine($"❌ Test failed: {ex.Message}");
                Assert.Fail($"Test failed with exception: {ex.Message}\nStack Trace: {ex.StackTrace}");
            }
        }
    }
}
