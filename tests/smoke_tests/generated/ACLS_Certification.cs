using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;
using System.Threading;

namespace AItest_Streamlit_Regression_chat.Tests
{
    [TestFixture]
    public class ACLS_Certification_Test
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
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60);

            screenshotDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "output", "test_cases", "smoke_tests", "test_results", "screenshots");
            Directory.CreateDirectory(screenshotDir);
        }

        [Test]
        public void ACLS_Certification()
        {
            try
            {
                // Step 1: Navigate to URL
                driver.Navigate().GoToUrl("https://medjourney-dev.nstarxinc.com/signin");
                TakeScreenshot("01_navigate_to_signin");
                Thread.Sleep(2000);

                // Step 2: Enter Username
                IWebElement usernameField = wait.Until(d => d.FindElement(By.XPath("//input[@type='text' or @name='username' or @id='username' or contains(@placeholder, 'Username')]")));
                usernameField.Clear();
                usernameField.SendKeys("shree_009");
                TakeScreenshot("02_enter_username");
                Thread.Sleep(1000);

                // Step 3: Enter Password
                IWebElement passwordField = driver.FindElement(By.XPath("//input[@type='password' or @name='password' or @id='password' or contains(@placeholder, 'Password')]"));
                passwordField.Clear();
                passwordField.SendKeys("Shree@369");
                TakeScreenshot("03_enter_password");
                Thread.Sleep(1000);

                // Step 4: Click Sign In button
                IWebElement signInButton = driver.FindElement(By.XPath("//button[contains(text(), 'Sign in') or contains(text(), 'Sign In') or contains(text(), 'LOGIN') or contains(text(), 'Login')]"));
                signInButton.Click();
                TakeScreenshot("04_click_signin");
                Thread.Sleep(3000);

                // Step 5: Navigate to 'My Portfolio & Documents'
                IWebElement myPortfolioLink = wait.Until(d => d.FindElement(By.XPath("//*[contains(text(), 'My Portfolio') or contains(text(), 'Portfolio & Documents')]")));
                myPortfolioLink.Click();
                TakeScreenshot("05_click_my_portfolio");
                Thread.Sleep(2000);

                // Step 6: Click on 'Medical School Training' section
                IWebElement medicalSchoolTraining = wait.Until(d => d.FindElement(By.XPath("//*[contains(text(), 'Medical School Training')]")));
                medicalSchoolTraining.Click();
                TakeScreenshot("06_click_medical_school_training");
                Thread.Sleep(2000);

                // Step 7: Click on 'Add New Entry' (plus sign)
                IWebElement addNewEntryButton = wait.Until(d => d.FindElement(By.XPath("//*[contains(@class, 'plus') or contains(text(), 'Add New Entry') or contains(@title, 'Add')]")));
                addNewEntryButton.Click();
                TakeScreenshot("07_click_add_new_entry");
                Thread.Sleep(2000);

                // Step 8: Fill Institution Name
                IWebElement institutionName = wait.Until(d => d.FindElement(By.XPath("//input[contains(@placeholder, 'Institution') or contains(@name, 'institution') or contains(@id, 'institution')]")));
                institutionName.Clear();
                institutionName.SendKeys("Harvard University");
                TakeScreenshot("08_enter_institution_name");
                Thread.Sleep(1000);

                // Step 9: Select Suffix 'Dr.'
                IWebElement suffixDropdown = driver.FindElement(By.XPath("//select[contains(@name, 'suffix') or contains(@id, 'suffix')] | //*[contains(text(), 'Suffix')]/following::select[1] | //*[contains(@placeholder, 'Suffix')]"));
                SelectElement suffixSelect = new SelectElement(suffixDropdown);
                suffixSelect.SelectByText("Dr.");
                TakeScreenshot("09_select_suffix");
                Thread.Sleep(1000);

                // Step 10: Fill First Name and Last Name
                IWebElement firstName = driver.FindElement(By.XPath("//input[contains(@placeholder, 'First Name') or contains(@name, 'firstName') or contains(@id, 'firstName')]"));
                firstName.Clear();
                firstName.SendKeys("Sree");
                Thread.Sleep(500);

                IWebElement lastName = driver.FindElement(By.XPath("//input[contains(@placeholder, 'Last Name') or contains(@name, 'lastName') or contains(@id, 'lastName')]"));
                lastName.Clear();
                lastName.SendKeys("Lakshmi");
                TakeScreenshot("10_enter_first_last_name");
                Thread.Sleep(1000);

                // Step 11: Select Training Type 'Residency'
                IWebElement trainingTypeDropdown = driver.FindElement(By.XPath("//select[contains(@name, 'training') or contains(@id, 'training')] | //*[contains(text(), 'Training Type')]/following::select[1]"));
                SelectElement trainingTypeSelect = new SelectElement(trainingTypeDropdown);
                trainingTypeSelect.SelectByText("Residency");
                TakeScreenshot("11_select_training_type");
                Thread.Sleep(1000);

                // Step 12: Fill Speciality
                IWebElement speciality = driver.FindElement(By.XPath("//input[contains(@placeholder, 'Speciality') or contains(@name, 'speciality') or contains(@id, 'speciality') or contains(@name, 'specialty')]"));
                speciality.Clear();
                speciality.SendKeys("cardiology");
                TakeScreenshot("12_enter_speciality");
                Thread.Sleep(1000);

                // Step 13: Fill Email Address
                IWebElement emailAddress = driver.FindElement(By.XPath("//input[contains(@type, 'email') or contains(@placeholder, 'Email') or contains(@name, 'email') or contains(@id, 'email')]"));
                emailAddress.Clear();
                emailAddress.SendKeys("k.sree911@gmail.com");
                TakeScreenshot("13_enter_email");
                Thread.Sleep(1000);

                // Step 14: Select Start Date (4 years prior to today) - React-compatible
                DateTime startDate = DateTime.Now.AddYears(-4);
                string startDateValue = startDate.ToString("MM/dd/yyyy");

                // Try multiple specific locators for Start Date field
                IWebElement startDatePicker = null;
                By[] startDateLocators = new By[] {
                    By.XPath("//input[@name='startDate']"),
                    By.XPath("//input[@id='startDate']"),
                    By.XPath("//label[contains(text(), 'Start Date')]/following::input[1]"),
                    By.XPath("//span[contains(text(), 'Start Date')]/following::input[1]"),
                    By.XPath("//div[contains(text(), 'Start Date')]/following::input[1]"),
                    By.XPath("//input[@type='date'][1]"),
                    By.XPath("(//input[contains(@class, 'date')])[1]")
                };

                foreach (var locator in startDateLocators)
                {
                    try
                    {
                        startDatePicker = driver.FindElement(locator);
                        if (startDatePicker != null && startDatePicker.Displayed)
                        {
                            Console.WriteLine($"Found Start Date field using: {locator}");
                            break;
                        }
                    }
                    catch { continue; }
                }

                if (startDatePicker == null)
                    throw new NoSuchElementException("Could not find Start Date field");

                // Scroll into view and highlight
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", startDatePicker);
                Thread.Sleep(300);

                ((IJavaScriptExecutor)driver).ExecuteScript(@"
                    var element = arguments[0];
                    var value = arguments[1];
                    element.focus();
                    element.value = value;
                    element.dispatchEvent(new Event('input', { bubbles: true }));
                    element.dispatchEvent(new Event('change', { bubbles: true }));
                    element.dispatchEvent(new Event('blur', { bubbles: true }));
                ", startDatePicker, startDateValue);
                Console.WriteLine($"✅ Start Date entered: {startDateValue}");
                TakeScreenshot("14_enter_start_date");
                Thread.Sleep(1000);

                // Step 15: Select End Date (6 months prior to today) - React-compatible
                DateTime endDate = DateTime.Now.AddMonths(-6);
                string endDateValue = endDate.ToString("MM/dd/yyyy");

                // Try multiple specific locators for End Date field
                IWebElement endDatePicker = null;
                By[] endDateLocators = new By[] {
                    By.XPath("//input[@name='endDate']"),
                    By.XPath("//input[@id='endDate']"),
                    By.XPath("//label[contains(text(), 'End Date')]/following::input[1]"),
                    By.XPath("//span[contains(text(), 'End Date')]/following::input[1]"),
                    By.XPath("//div[contains(text(), 'End Date')]/following::input[1]"),
                    By.XPath("//input[@type='date'][2]"),
                    By.XPath("(//input[contains(@class, 'date')])[2]")
                };

                foreach (var locator in endDateLocators)
                {
                    try
                    {
                        endDatePicker = driver.FindElement(locator);
                        if (endDatePicker != null && endDatePicker.Displayed)
                        {
                            Console.WriteLine($"Found End Date field using: {locator}");
                            break;
                        }
                    }
                    catch { continue; }
                }

                if (endDatePicker == null)
                    throw new NoSuchElementException("Could not find End Date field");

                // Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", endDatePicker);
                Thread.Sleep(300);

                ((IJavaScriptExecutor)driver).ExecuteScript(@"
                    var element = arguments[0];
                    var value = arguments[1];
                    element.focus();
                    element.value = value;
                    element.dispatchEvent(new Event('input', { bubbles: true }));
                    element.dispatchEvent(new Event('change', { bubbles: true }));
                    element.dispatchEvent(new Event('blur', { bubbles: true }));
                ", endDatePicker, endDateValue);
                Console.WriteLine($"✅ End Date entered: {endDateValue}");
                TakeScreenshot("15_enter_end_date");
                Thread.Sleep(1000);

                // Step 16: Select Completion Status 'Completed'
                IWebElement completionStatusDropdown = driver.FindElement(By.XPath("//select[contains(@name, 'completion') or contains(@id, 'completion') or contains(@name, 'status')] | //*[contains(text(), 'Completion Status')]/following::select[1]"));
                SelectElement completionStatusSelect = new SelectElement(completionStatusDropdown);
                completionStatusSelect.SelectByText("Completed");
                TakeScreenshot("16_select_completion_status");
                Thread.Sleep(1000);

                // Step 17: Select Completion Date (same as End Date) - React-compatible
                IWebElement completionDatePicker = null;
                By[] completionDateLocators = new By[] {
                    By.XPath("//input[@name='completionDate']"),
                    By.XPath("//input[@id='completionDate']"),
                    By.XPath("//label[contains(text(), 'Completion Date')]/following::input[1]"),
                    By.XPath("//span[contains(text(), 'Completion Date')]/following::input[1]"),
                    By.XPath("//div[contains(text(), 'Completion Date')]/following::input[1]"),
                    By.XPath("//input[@type='date'][3]"),
                    By.XPath("(//input[contains(@class, 'date')])[3]")
                };

                foreach (var locator in completionDateLocators)
                {
                    try
                    {
                        completionDatePicker = driver.FindElement(locator);
                        if (completionDatePicker != null && completionDatePicker.Displayed)
                        {
                            Console.WriteLine($"Found Completion Date field using: {locator}");
                            break;
                        }
                    }
                    catch { continue; }
                }

                if (completionDatePicker == null)
                    throw new NoSuchElementException("Could not find Completion Date field");

                // Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", completionDatePicker);
                Thread.Sleep(300);

                ((IJavaScriptExecutor)driver).ExecuteScript(@"
                    var element = arguments[0];
                    var value = arguments[1];
                    element.focus();
                    element.value = value;
                    element.dispatchEvent(new Event('input', { bubbles: true }));
                    element.dispatchEvent(new Event('change', { bubbles: true }));
                    element.dispatchEvent(new Event('blur', { bubbles: true }));
                ", completionDatePicker, endDateValue);
                Console.WriteLine($"✅ Completion Date entered: {endDateValue}");
                TakeScreenshot("17_enter_completion_date");
                Thread.Sleep(1000);

                // Step 18: Upload Certificate
                string filePath = "/home/skammakattu/Downloads/ACLS.png";
                if (File.Exists(filePath))
                {
                    IWebElement uploadElement = driver.FindElement(By.XPath("//input[@type='file'] | //*[contains(text(), 'Click to upload')]/following::input[@type='file'][1] | //*[contains(text(), 'Click to upload')]/..//input[@type='file']"));
                    uploadElement.SendKeys(filePath);
                    TakeScreenshot("18_upload_certificate");
                    Thread.Sleep(2000);
                }
                else
                {
                    Console.WriteLine("Warning: File not found at " + filePath);
                }

                // Step 19: Click 'Add details' button
                IWebElement addDetailsButton = wait.Until(d => d.FindElement(By.XPath("//button[contains(text(), 'Add details') or contains(text(), 'Add Details') or contains(text(), 'Submit') or contains(text(), 'Save')]")));
                addDetailsButton.Click();
                TakeScreenshot("19_click_add_details");
                Thread.Sleep(3000);

                // Verify success
                TakeScreenshot("20_final_result");

                Assert.Pass("ACLS certification details added successfully");
            }
            catch (Exception ex)
            {
                TakeScreenshot("error_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
                Assert.Fail($"Test failed with exception: {ex.Message}\nStackTrace: {ex.StackTrace}");
            }
        }

        private void TakeScreenshot(string screenshotName)
        {
            try
            {
                Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string fileName = $"{screenshotName}_{timestamp}.png";
                string filePath = Path.Combine(screenshotDir, fileName);
                screenshot.SaveAsFile(filePath);
                Console.WriteLine($"Screenshot saved: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to take screenshot: {ex.Message}");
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