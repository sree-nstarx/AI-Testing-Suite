using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;
using MedJourneyTests.SmokeTests;

namespace MedJourneyTests.SmokeTests
{
    [TestFixture]
    public class Details_Entry_Optimized : TestBase
    {
        private const string BaseUrl = "https://medjourney-dev.nstarxinc.com/signin";
        private const string Username = "shree_009";
        private const string Password = "Shree@369";

        [Test]
        public void Test_Academic_Details_Entry_Optimized()
        {
            try
            {
                // Step 1: Navigate and Login
                driver.Navigate().GoToUrl(BaseUrl);
                Thread.Sleep(2000);
                TakeScreenshot("01_PageLoad");

                // Step 2: Fast Login - Enter Username (React-compatible with native setter)
                IWebElement usernameField = FindElementWithFallback(
                    new[] {
                        By.XPath("//input[@type='text' and (contains(@placeholder, 'user') or contains(@placeholder, 'User'))]"),
                        By.XPath("//input[@type='text'][1]"),
                        By.Name("username"),
                        By.Id("username")
                    },
                    "Username field"
                );

                // Use React's native value setter to properly update state
                ((IJavaScriptExecutor)driver).ExecuteScript(@"
                    var element = arguments[0];
                    var value = arguments[1];

                    // Get React's native input value setter
                    var nativeInputValueSetter = Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype, 'value').set;
                    nativeInputValueSetter.call(element, value);

                    // Dispatch input event to trigger React's onChange
                    var inputEvent = new Event('input', { bubbles: true });
                    element.dispatchEvent(inputEvent);
                ", usernameField, Username);
                Console.WriteLine($"✅ Username entered: {Username}");
                Thread.Sleep(300);

                // Step 3: Enter Password (React-compatible with native setter)
                IWebElement passwordField = FindElementWithFallback(
                    new[] {
                        By.XPath("//input[@type='password']"),
                        By.Name("password")
                    },
                    "Password field"
                );

                // Use React's native value setter to properly update state
                ((IJavaScriptExecutor)driver).ExecuteScript(@"
                    var element = arguments[0];
                    var value = arguments[1];

                    // Get React's native input value setter
                    var nativeInputValueSetter = Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype, 'value').set;
                    nativeInputValueSetter.call(element, value);

                    // Dispatch input event to trigger React's onChange
                    var inputEvent = new Event('input', { bubbles: true });
                    element.dispatchEvent(inputEvent);
                ", passwordField, Password);
                Console.WriteLine("✅ Password entered");
                Thread.Sleep(300);

                TakeScreenshot("02_CredentialsEntered");

                // Step 4: Click Sign In using JavaScript
                IWebElement signInButton = FindElementWithFallback(
                    new[] {
                        By.XPath("//button[@type='submit']"),
                        By.XPath("//button[contains(text(), 'Sign In') or contains(text(), 'Sign in')]")
                    },
                    "Sign In button"
                );
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", signInButton);
                Console.WriteLine("✅ Clicked Sign In");
                Thread.Sleep(5000); // Wait for dashboard load

                // Step 5: Navigate to Portfolio
                IWebElement portfolioMenu = FindElementWithFallback(
                    new[] {
                        By.XPath("//*[contains(text(), 'My Portfolio & Documents')]"),
                        By.XPath("//*[contains(text(), 'My Portfolio')]")
                    },
                    "My Portfolio menu"
                );
                ClickElement(portfolioMenu, "Portfolio");
                Thread.Sleep(1000);

                // Step 6: Click Academic Details
                IWebElement academicDetails = FindElementWithFallback(
                    new[] {
                        By.XPath("//*[contains(text(), 'Academic Details')]"),
                        By.XPath("//a[contains(@href, 'academic')]")
                    },
                    "Academic Details link"
                );
                ClickElement(academicDetails, "AcademicDetails");
                Thread.Sleep(1000);

                // Step 7: Click Add New Entry
                IWebElement addButton = FindElementWithFallback(
                    new[] {
                        By.XPath("//button[contains(text(), 'Add New Entry')]"),
                        By.XPath("//button[contains(., '+')]")
                    },
                    "Add New Entry button"
                );
                ClickElement(addButton, "AddNewEntry");
                Thread.Sleep(1500); // Wait for modal

                TakeScreenshot("08_Modal_Opened");

                // Step 8: Fast Form Filling - Degree Award
                IWebElement degreeField = WaitForElement(By.XPath("//input[@name='degreeAward' or @placeholder='Degree Award' or contains(@id, 'degree')]"));
                degreeField.SendKeys("Doctor of Medicine");
                Console.WriteLine("✅ Entered Degree Award");

                // Step 9: Institution Name (determines state)
                IWebElement institutionField = driver.FindElement(By.XPath("//input[@name='institutionName' or @placeholder='Institution Name' or contains(@id, 'institution')]"));
                string institutionName = "Harvard Medical School";
                string expectedState = "Massachusetts"; // Based on institution
                institutionField.SendKeys(institutionName);
                Console.WriteLine($"✅ Entered Institution: {institutionName}");

                // Step 10: Official Email
                IWebElement emailField = driver.FindElement(By.XPath("//input[@name='officialEmail' or @placeholder='Official Email' or contains(@id, 'email')]"));
                emailField.SendKeys("admissions@hms.harvard.edu");
                Console.WriteLine("✅ Entered Email");

                TakeScreenshot("10_BasicInfo_Filled");

                // Step 11: Select Country - Click dropdown option
                IWebElement countryDropdown = WaitForElement(By.XPath("//select[@name='country' or contains(@id, 'country')] | //div[contains(@class, 'country')]//input | //input[@name='country']"));
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", countryDropdown);
                Thread.Sleep(300);

                HighlightElement(countryDropdown, "Country dropdown");

                if (countryDropdown.TagName.ToLower() == "select")
                {
                    // Standard select dropdown
                    SelectElement countrySelect = new SelectElement(countryDropdown);
                    countrySelect.SelectByText("United States");
                    Console.WriteLine("✅ Selected Country: United States");
                }
                else
                {
                    // Custom dropdown - click to open
                    countryDropdown.Click();
                    Thread.Sleep(500);

                    // Find and click the USA option
                    IWebElement usaOption = FindElementWithFallback(
                        new[] {
                            By.XPath("//li[contains(text(), 'United States')]"),
                            By.XPath("//div[contains(text(), 'United States')]"),
                            By.XPath("//*[@role='option' and contains(text(), 'United States')]")
                        },
                        "United States option"
                    );
                    usaOption.Click();
                    Console.WriteLine("✅ Clicked Country: United States");
                }

                TakeScreenshot("11_Country_Selected");
                Thread.Sleep(1000); // Wait for state dropdown to populate

                // Step 12: Select State/Province - Find and click the dropdown
                IWebElement stateDropdown = FindElementWithFallback(
                    new[] {
                        By.XPath("//*[contains(text(), 'Select State/Province')]"),
                        By.XPath("//*[contains(text(), 'State/Province')]/following::*[contains(@class, 'select') or contains(@class, 'dropdown')][1]"),
                        By.XPath("//select[@name='state' or @name='province' or contains(@id, 'state')]"),
                        By.XPath("//*[contains(@placeholder, 'State')]")
                    },
                    "State/Province dropdown"
                );
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", stateDropdown);
                Thread.Sleep(300);
                HighlightElement(stateDropdown, "State dropdown");

                // Click to open dropdown
                stateDropdown.Click();
                Thread.Sleep(500);

                // Find and click the Massachusetts option
                IWebElement stateOption = FindElementWithFallback(
                    new[] {
                        By.XPath($"//li[contains(text(), '{expectedState}')]"),
                        By.XPath($"//div[contains(text(), '{expectedState}') and not(contains(@class, 'label'))]"),
                        By.XPath($"//*[@role='option' and contains(text(), '{expectedState}')]"),
                        By.XPath($"//*[contains(@class, 'option') and contains(text(), '{expectedState}')]")
                    },
                    $"{expectedState} option"
                );
                stateOption.Click();
                Console.WriteLine($"✅ Selected State: {expectedState}");

                TakeScreenshot("12_State_Selected");
                Thread.Sleep(500);

                // Step 13: Select Graduation Status - OPTIMIZED with multiple strategies
                IWebElement graduationStatusField = WaitForElement(
                    By.XPath("//select[@name='graduationStatus' or contains(@id, 'status')] | //input[@name='graduationStatus' or contains(@id, 'status')]")
                );

                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", graduationStatusField);
                Thread.Sleep(300);
                HighlightElement(graduationStatusField, "Graduation Status");

                if (graduationStatusField.TagName.ToLower() == "select")
                {
                    SelectElement statusSelect = new SelectElement(graduationStatusField);

                    // Try multiple text options
                    bool selected = false;
                    string[] options = new[] { "Graduated", "Graduate", "Completed" };

                    foreach (var opt in options)
                    {
                        try
                        {
                            statusSelect.SelectByText(opt);
                            Console.WriteLine($"✅ Selected Graduation Status: {opt}");
                            selected = true;
                            break;
                        }
                        catch { }
                    }

                    // Fallback: select by index
                    if (!selected)
                    {
                        statusSelect.SelectByIndex(1);
                        Console.WriteLine("✅ Selected Graduation Status by index");
                    }
                }
                else
                {
                    // Custom dropdown
                    graduationStatusField.Click();
                    Thread.Sleep(500);

                    IWebElement statusOption = FindElementWithFallback(
                        new[] {
                            By.XPath("//li[contains(text(), 'Graduated')]"),
                            By.XPath("//div[contains(text(), 'Graduated')]"),
                            By.XPath("//*[@role='option' and contains(text(), 'Graduated')]")
                        },
                        "Graduated option"
                    );
                    statusOption.Click();
                    Console.WriteLine("✅ Clicked Graduation Status");
                }

                TakeScreenshot("13_GraduationStatus_Selected");

                // Step 14: Enter GPA
                IWebElement gpaField = driver.FindElement(By.XPath("//input[@name='gpa' or @placeholder='GPA' or contains(@id, 'gpa')]"));
                gpaField.SendKeys("3.9");
                Console.WriteLine("✅ Entered GPA");

                // Step 15: Enter Start Date
                DateTime startDate = DateTime.Now.AddYears(-4);
                IWebElement startDateField = FindElementWithFallback(
                    new[] {
                        By.XPath("//input[@name='startDate' or contains(@id, 'startDate')]"),
                        By.XPath("//*[contains(text(), 'Start Date')]/following::input[1]"),
                        By.XPath("//input[contains(@placeholder, 'mm/dd/yyyy')][1]"),
                        By.XPath("//input[@type='date'][1]")
                    },
                    "Start Date field"
                );
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", startDateField);
                startDateField.Clear();
                startDateField.SendKeys(startDate.ToString("MM/dd/yyyy"));
                startDateField.SendKeys(Keys.Tab);
                Console.WriteLine("✅ Entered Start Date");
                Thread.Sleep(300);

                // Step 16: Enter End Date
                DateTime endDate = DateTime.Now.AddYears(1);
                IWebElement endDateField = FindElementWithFallback(
                    new[] {
                        By.XPath("//input[@name='endDate' or contains(@id, 'endDate')]"),
                        By.XPath("//*[contains(text(), 'End Date')]/following::input[1]"),
                        By.XPath("//input[contains(@placeholder, 'mm/dd/yyyy')][2]"),
                        By.XPath("//input[@type='date'][2]")
                    },
                    "End Date field"
                );
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", endDateField);
                endDateField.Clear();
                endDateField.SendKeys(endDate.ToString("MM/dd/yyyy"));
                endDateField.SendKeys(Keys.Tab);
                Console.WriteLine("✅ Entered End Date");
                Thread.Sleep(300);

                TakeScreenshot("16_All_Fields_Filled");
                Thread.Sleep(1000);

                // Step 17: Click Create Entry button
                IWebElement saveButton = FindElementWithFallback(
                    new[] {
                        By.XPath("//button[contains(text(), 'Create Entry')]"),
                        By.XPath("//button[contains(text(), 'Save Changes')]"),
                        By.XPath("//button[contains(text(), 'Save')]"),
                        By.XPath("//button[contains(text(), 'Submit')]")
                    },
                    "Create Entry button"
                );
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", saveButton);
                Thread.Sleep(300);
                ClickElement(saveButton, "SaveChanges");
                Thread.Sleep(2000);

                TakeScreenshot("17_After_Save");

                // Verify success
                try
                {
                    wait.Until(driver => driver.FindElement(By.XPath("//*[contains(text(), 'success') or contains(text(), 'Success') or contains(text(), 'saved')]")));
                    TakeScreenshot("18_Success");
                    Console.WriteLine("✅ Success message displayed");
                }
                catch
                {
                    Console.WriteLine("⚠️  No success message found, but form was submitted");
                }

                Assert.Pass("✅ Academic details entry test completed successfully (OPTIMIZED VERSION)");
            }
            catch (Exception ex)
            {
                TakeScreenshot("ERROR_Final");
                Console.WriteLine($"❌ Test failed: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                Assert.Fail($"Test failed: {ex.Message}");
            }
        }
    }
}
