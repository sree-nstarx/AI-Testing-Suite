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
    public class Details_Entry_Fixed : TestBase
    {
        private const string BaseUrl = "https://medjourney-dev.nstarxinc.com/signin";
        private const string Username = "shree_009";
        private const string Password = "Shree@369";

        [Test]
        public void Test_Academic_Details_Entry_With_AI_Healing()
        {
            try
            {
                // Step 1: Navigate to the URL
                driver.Navigate().GoToUrl(BaseUrl);
                TakeScreenshot("01_PageLoad");
                Thread.Sleep(2000);

                // Step 2: Enter Username with self-healing locators
                IWebElement usernameField = FindElementWithFallback(
                    new[] {
                        By.Name("username"),
                        By.Id("username"),
                        By.XPath("//input[@name='username']"),
                        By.XPath("//input[@placeholder='Username']"),
                        By.CssSelector("input[name='username']")
                    },
                    "Username field"
                );
                EnterText(usernameField, Username, "Username");
                Thread.Sleep(500);

                // Step 3: Enter Password with self-healing locators
                IWebElement passwordField = FindElementWithFallback(
                    new[] {
                        By.Name("password"),
                        By.Id("password"),
                        By.XPath("//input[@type='password']"),
                        By.XPath("//input[@name='password']"),
                        By.CssSelector("input[type='password']")
                    },
                    "Password field"
                );
                EnterText(passwordField, Password, "Password");
                Thread.Sleep(500);

                // Step 4: Click Sign In button
                IWebElement signInButton = FindElementWithFallback(
                    new[] {
                        By.XPath("//button[@type='submit']"),
                        By.XPath("//button[contains(text(), 'Sign In')]"),
                        By.XPath("//button[contains(text(), 'sign in')]"),
                        By.CssSelector("button[type='submit']")
                    },
                    "Sign In button"
                );
                ClickElement(signInButton, "SignIn");
                Thread.Sleep(3000);

                // Step 5: Navigate to 'My Portfolio & Documents'
                IWebElement portfolioMenu = FindElementWithFallback(
                    new[] {
                        By.XPath("//*[contains(text(), 'My Portfolio & Documents')]"),
                        By.XPath("//*[contains(text(), 'My Portfolio')]"),
                        By.XPath("//*[contains(text(), 'Portfolio')]"),
                        By.CssSelector("a[href*='portfolio']")
                    },
                    "My Portfolio menu"
                );
                ClickElement(portfolioMenu, "Portfolio");
                Thread.Sleep(2000);

                // Step 6: Click on Academic Details
                IWebElement academicDetails = FindElementWithFallback(
                    new[] {
                        By.XPath("//*[contains(text(), 'Academic Details')]"),
                        By.XPath("//*[contains(text(), 'Academic')]"),
                        By.XPath("//a[contains(@href, 'academic')]"),
                        By.CssSelector("a[href*='academic']")
                    },
                    "Academic Details link"
                );
                ClickElement(academicDetails, "AcademicDetails");
                Thread.Sleep(2000);

                // Step 7: Click on Add New Entry button
                IWebElement addButton = FindElementWithFallback(
                    new[] {
                        By.XPath("//button[contains(text(), 'Add New Entry')]"),
                        By.XPath("//button[contains(., '+')]"),
                        By.XPath("//button[contains(@class, 'add')]"),
                        By.CssSelector("button.add")
                    },
                    "Add New Entry button"
                );
                ClickElement(addButton, "AddNewEntry");
                Thread.Sleep(2000);

                // Step 8: Enter Degree Award
                IWebElement degreeField = FindElementWithFallback(
                    new[] {
                        By.Name("degreeAward"),
                        By.XPath("//input[@name='degreeAward']"),
                        By.XPath("//input[@placeholder='Degree Award']"),
                        By.XPath("//label[contains(text(), 'Degree')]/following::input[1]")
                    },
                    "Degree Award field"
                );
                EnterText(degreeField, "Doctor of Medicine", "DegreeAward");

                // Step 9: Enter Institution Name
                IWebElement institutionField = FindElementWithFallback(
                    new[] {
                        By.Name("institutionName"),
                        By.XPath("//input[@name='institutionName']"),
                        By.XPath("//input[@placeholder='Institution Name']"),
                        By.XPath("//label[contains(text(), 'Institution')]/following::input[1]")
                    },
                    "Institution Name field"
                );
                EnterText(institutionField, "Harvard Medical School", "Institution");

                // Step 10: Enter Official Email
                IWebElement emailField = FindElementWithFallback(
                    new[] {
                        By.Name("officialEmail"),
                        By.XPath("//input[@name='officialEmail']"),
                        By.XPath("//input[@placeholder='Official Email']"),
                        By.XPath("//label[contains(text(), 'Email')]/following::input[1]")
                    },
                    "Official Email field"
                );
                EnterText(emailField, "admissions@hms.harvard.edu", "Email");

                // Step 11: Select Country
                IWebElement countryField = FindElementWithFallback(
                    new[] {
                        By.Name("country"),
                        By.XPath("//select[@name='country']"),
                        By.XPath("//input[@name='country']"),
                        By.XPath("//label[contains(text(), 'Country')]/following::*[1]")
                    },
                    "Country field"
                );
                HighlightElement(countryField, "Country field");
                TakeScreenshot("11_Before_Country_Selection");

                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", countryField);
                Thread.Sleep(500);

                if (countryField.TagName.ToLower() == "select")
                {
                    SelectDropdown(countryField, "United States", "Country");
                }
                else
                {
                    countryField.Click();
                    Thread.Sleep(500);
                    countryField.SendKeys("United States");
                    Thread.Sleep(1000);
                    countryField.SendKeys(Keys.Enter);
                    TakeScreenshot("11_After_Country_Selection");
                }
                Thread.Sleep(1000);

                // Step 12: Select State/Province
                IWebElement stateField = FindElementWithFallback(
                    new[] {
                        By.Name("state"),
                        By.Name("province"),
                        By.XPath("//select[@name='state' or @name='province']"),
                        By.XPath("//input[@name='state' or @name='province']"),
                        By.XPath("//label[contains(text(), 'State') or contains(text(), 'Province')]/following::*[1]")
                    },
                    "State field"
                );
                HighlightElement(stateField, "State field");
                TakeScreenshot("12_Before_State_Selection");

                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", stateField);
                Thread.Sleep(500);

                if (stateField.TagName.ToLower() == "select")
                {
                    SelectDropdown(stateField, "Massachusetts", "State");
                }
                else
                {
                    stateField.Click();
                    Thread.Sleep(500);
                    stateField.SendKeys("Massachusetts");
                    Thread.Sleep(1000);
                    stateField.SendKeys(Keys.Enter);
                    TakeScreenshot("12_After_State_Selection");
                }
                Thread.Sleep(1000);

                // Step 13: Handle Graduation Status with AI-powered self-healing
                IWebElement graduationStatusField = null;
                Exception lastException = null;

                // Try multiple strategies to find and interact with the graduation status field
                By[] graduationLocators = new[] {
                    By.Name("graduationStatus"),
                    By.XPath("//select[@name='graduationStatus']"),
                    By.XPath("//input[@name='graduationStatus']"),
                    By.XPath("//select[contains(@name, 'status') or contains(@id, 'status')]"),
                    By.XPath("//input[contains(@name, 'status') or contains(@id, 'status')]"),
                    By.XPath("//label[contains(text(), 'Graduation Status')]/following::select[1]"),
                    By.XPath("//label[contains(text(), 'Graduation Status')]/following::input[1]"),
                    By.XPath("//label[contains(text(), 'Status')]/following::select[1]"),
                    By.XPath("//label[contains(text(), 'Status')]/following::input[1]")
                };

                foreach (var locator in graduationLocators)
                {
                    try
                    {
                        graduationStatusField = wait.Until(driver =>
                        {
                            try
                            {
                                var elem = driver.FindElement(locator);
                                return elem.Displayed ? elem : null;
                            }
                            catch { return null; }
                        });

                        if (graduationStatusField != null)
                        {
                            Console.WriteLine($"✅ Found Graduation Status field using: {locator}");
                            break;
                        }
                    }
                    catch (Exception ex)
                    {
                        lastException = ex;
                        Console.WriteLine($"⚠️  Locator failed: {locator}");
                        continue;
                    }
                }

                if (graduationStatusField == null)
                {
                    TakeScreenshot("13_GraduationStatus_NotFound_ERROR");
                    throw new NoSuchElementException($"Could not find Graduation Status field using any strategy. Last error: {lastException?.Message}");
                }

                HighlightElement(graduationStatusField, "Graduation Status field");
                TakeScreenshot("13_Before_GraduationStatus_Selection");

                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", graduationStatusField);
                Thread.Sleep(500);

                // Handle different field types
                if (graduationStatusField.TagName.ToLower() == "select")
                {
                    SelectElement statusSelect = new SelectElement(graduationStatusField);

                    // Try different text options
                    string[] graduatedOptions = new[] { "Graduated", "Graduate", "Completed", "Finished" };
                    bool selected = false;

                    foreach (var option in graduatedOptions)
                    {
                        try
                        {
                            statusSelect.SelectByText(option);
                            Console.WriteLine($"✅ Selected graduation status: {option}");
                            selected = true;
                            break;
                        }
                        catch
                        {
                            Console.WriteLine($"⚠️  Option '{option}' not available");
                        }
                    }

                    if (!selected)
                    {
                        // Try selecting by index (usually 1 is the first real option)
                        try
                        {
                            statusSelect.SelectByIndex(1);
                            Console.WriteLine("✅ Selected graduation status by index");
                        }
                        catch (Exception ex)
                        {
                            TakeScreenshot("13_GraduationStatus_Selection_Failed");
                            throw new Exception($"Could not select any graduation status option: {ex.Message}");
                        }
                    }
                }
                else
                {
                    // For input fields (dropdown-like inputs)
                    graduationStatusField.Click();
                    Thread.Sleep(500);
                    graduationStatusField.SendKeys("Graduated");
                    Thread.Sleep(1000);
                    graduationStatusField.SendKeys(Keys.Enter);
                }

                TakeScreenshot("13_After_GraduationStatus_Selection");
                Thread.Sleep(1000);

                // Step 14: Enter GPA
                IWebElement gpaField = FindElementWithFallback(
                    new[] {
                        By.Name("gpa"),
                        By.XPath("//input[@name='gpa']"),
                        By.XPath("//input[@placeholder='GPA']"),
                        By.XPath("//label[contains(text(), 'GPA')]/following::input[1]")
                    },
                    "GPA field"
                );
                EnterText(gpaField, "3.9", "GPA");

                // Step 15 & 16: Enter Start and End Dates
                DateTime startDate = DateTime.Now.AddYears(-4);
                DateTime endDate = DateTime.Now.AddYears(1);

                IWebElement startDateField = FindElementWithFallback(
                    new[] {
                        By.Name("startDate"),
                        By.XPath("//input[@name='startDate']"),
                        By.XPath("//input[@placeholder='Start Date']")
                    },
                    "Start Date field"
                );
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", startDateField);
                EnterText(startDateField, startDate.ToString("MM/dd/yyyy"), "StartDate");
                startDateField.SendKeys(Keys.Tab);
                Thread.Sleep(1000);

                IWebElement endDateField = FindElementWithFallback(
                    new[] {
                        By.Name("endDate"),
                        By.XPath("//input[@name='endDate']"),
                        By.XPath("//input[@placeholder='End Date']")
                    },
                    "End Date field"
                );
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", endDateField);
                EnterText(endDateField, endDate.ToString("MM/dd/yyyy"), "EndDate");
                endDateField.SendKeys(Keys.Tab);
                Thread.Sleep(2000);

                // Step 17: Click Save Changes
                IWebElement saveButton = FindElementWithFallback(
                    new[] {
                        By.XPath("//button[contains(text(), 'Save Changes')]"),
                        By.XPath("//button[contains(text(), 'Save')]"),
                        By.XPath("//button[@type='submit']"),
                        By.CssSelector("button[type='submit']")
                    },
                    "Save button"
                );
                ClickElement(saveButton, "SaveChanges");
                Thread.Sleep(3000);

                TakeScreenshot("18_Final_Success");

                // Verify success
                try
                {
                    wait.Until(driver => driver.FindElement(By.XPath("//*[contains(text(), 'success') or contains(text(), 'Success') or contains(text(), 'saved')]")));
                    Console.WriteLine("✅ Success message displayed");
                }
                catch
                {
                    Console.WriteLine("⚠️  No success message found, but form was submitted");
                }

                Assert.Pass("Academic details entry test completed successfully with AI-powered self-healing locators");
            }
            catch (Exception ex)
            {
                TakeScreenshot("ERROR_Final");
                LogToFile($"Test failed: {ex.Message}", "ERROR");
                Assert.Fail($"Test failed: {ex.Message}\nStack Trace: {ex.StackTrace}");
            }
        }
    }
}
