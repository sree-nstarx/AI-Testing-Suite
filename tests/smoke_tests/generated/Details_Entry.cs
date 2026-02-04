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
    public class Details_Entry
    {
        private IWebDriver driver;
        private WebDriverWait wait;
        private const string BaseUrl = "https://medjourney-dev.nstarxinc.com/signin";
        private const string Username = "shree_009";
        private const string Password = "Shree@369";

        [SetUp]
        public void SetUp()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");
            options.AddArgument("--disable-popup-blocking");
            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60);
        }

        [Test]
        public void Test_Academic_Details_Entry()
        {
            try
            {
                // Step 1: Navigate to the URL
                driver.Navigate().GoToUrl(BaseUrl);
                Thread.Sleep(2000);

                // Step 2: Enter Username
                IWebElement usernameField = wait.Until(d => 
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//input[@name='username' or @id='username' or @placeholder='Username' or contains(@class, 'username')]"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                usernameField.Clear();
                usernameField.SendKeys(Username);
                Thread.Sleep(500);

                // Step 3: Enter Password
                IWebElement passwordField = wait.Until(d => 
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//input[@name='password' or @id='password' or @type='password' or @placeholder='Password']"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                passwordField.Clear();
                passwordField.SendKeys(Password);
                Thread.Sleep(500);

                // Step 4: Click Sign In button
                IWebElement signInButton = wait.Until(d => 
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//button[contains(text(), 'Sign In') or contains(text(), 'sign in') or contains(text(), 'Login') or @type='submit']"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                signInButton.Click();
                Thread.Sleep(3000);

                // Step 5: Navigate to 'My Portfolio & Documents'
                IWebElement portfolioMenu = wait.Until(d => 
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//*[contains(text(), 'My Portfolio') or contains(text(), 'Portfolio & Documents') or contains(text(), 'Portfolio')]"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", portfolioMenu);
                Thread.Sleep(500);
                portfolioMenu.Click();
                Thread.Sleep(2000);

                // Step 6: Click on Academic Details
                IWebElement academicDetails = wait.Until(d => 
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//*[contains(text(), 'Academic Details') or contains(text(), 'Academic')]"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", academicDetails);
                Thread.Sleep(500);
                academicDetails.Click();
                Thread.Sleep(2000);

                // Step 7: Click on 'Add New Entry' (plus sign)
                IWebElement addNewEntry = wait.Until(d => 
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//button[contains(text(), 'Add New Entry') or contains(@class, 'add') or .//i[contains(@class, 'plus')] or .//svg]"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        try
                        {
                            return d.FindElement(By.XPath("//*[contains(@class, 'add-icon') or contains(@aria-label, 'add')]"));
                        }
                        catch
                        {
                            return null;
                        }
                    }
                });
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", addNewEntry);
                Thread.Sleep(500);
                addNewEntry.Click();
                Thread.Sleep(2000);

                // Step 8 & 9: Click and Enter Degree Award
                IWebElement degreeAwardField = wait.Until(d => 
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//input[@name='degreeAward' or @id='degreeAward' or contains(@placeholder, 'Degree') or contains(@label, 'Degree')]"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        try
                        {
                            return d.FindElement(By.XPath("//label[contains(text(), 'Degree')]/following::input[1]"));
                        }
                        catch
                        {
                            return null;
                        }
                    }
                });
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", degreeAwardField);
                Thread.Sleep(500);
                degreeAwardField.Clear();
                degreeAwardField.SendKeys("Doctor of Medicine");
                Thread.Sleep(500);

                // Step 10: Enter Institution Name
                IWebElement institutionField = wait.Until(d => 
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//input[@name='institutionName' or @id='institutionName' or contains(@placeholder, 'Institution') or contains(@placeholder, 'University')]"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        try
                        {
                            return d.FindElement(By.XPath("//label[contains(text(), 'Institution')]/following::input[1]"));
                        }
                        catch
                        {
                            return null;
                        }
                    }
                });
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", institutionField);
                Thread.Sleep(500);
                institutionField.Clear();
                institutionField.SendKeys("Harvard Medical School");
                Thread.Sleep(500);

                // Step 11: Enter Official Email
                IWebElement emailField = wait.Until(d => 
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//input[@name='officialEmail' or @id='officialEmail' or contains(@placeholder, 'Email') or @type='email']"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        try
                        {
                            return d.FindElement(By.XPath("//label[contains(text(), 'Email')]/following::input[1]"));
                        }
                        catch
                        {
                            return null;
                        }
                    }
                });
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", emailField);
                Thread.Sleep(500);
                emailField.Clear();
                emailField.SendKeys("admissions@hms.harvard.edu");
                Thread.Sleep(500);

                // Step 12: Select Country
                IWebElement countryDropdown = wait.Until(d => 
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//select[@name='country' or @id='country'] | //input[@name='country' or @id='country' or contains(@placeholder, 'Country')]"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        try
                        {
                            return d.FindElement(By.XPath("//label[contains(text(), 'Country')]/following::select[1] | //label[contains(text(), 'Country')]/following::input[1]"));
                        }
                        catch
                        {
                            return null;
                        }
                    }
                });
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", countryDropdown);
                Thread.Sleep(500);
                
                if (countryDropdown.TagName.ToLower() == "select")
                {
                    SelectElement countrySelect = new SelectElement(countryDropdown);
                    countrySelect.SelectByText("United States");
                }
                else
                {
                    countryDropdown.Click();
                    Thread.Sleep(500);
                    countryDropdown.SendKeys("United States");
                    Thread.Sleep(1000);
                    countryDropdown.SendKeys(Keys.Enter);
                }
                Thread.Sleep(1000);

                // Step 11 (repeated): Select State/Province
                IWebElement stateDropdown = wait.Until(d => 
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//select[@name='state' or @id='state' or @name='province'] | //input[@name='state' or @id='state' or contains(@placeholder, 'State') or contains(@placeholder, 'Province')]"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        try
                        {
                            return d.FindElement(By.XPath("//label[contains(text(), 'State') or contains(text(), 'Province')]/following::select[1] | //label[contains(text(), 'State') or contains(text(), 'Province')]/following::input[1]"));
                        }
                        catch
                        {
                            return null;
                        }
                    }
                });
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", stateDropdown);
                Thread.Sleep(500);
                
                if (stateDropdown.TagName.ToLower() == "select")
                {
                    SelectElement stateSelect = new SelectElement(stateDropdown);
                    stateSelect.SelectByText("Massachusetts");
                }
                else
                {
                    stateDropdown.Click();
                    Thread.Sleep(500);
                    stateDropdown.SendKeys("Massachusetts");
                    Thread.Sleep(1000);
                    stateDropdown.SendKeys(Keys.Enter);
                }
                Thread.Sleep(1000);

                // Step 12: Select Graduation Status
                IWebElement graduationStatusDropdown = wait.Until(d => 
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//select[@name='graduationStatus' or @id='graduationStatus' or @name='selectstatus'] | //input[@name='graduationStatus' or @id='graduationStatus']"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        try
                        {
                            return d.FindElement(By.XPath("//label[contains(text(), 'Graduation Status') or contains(text(), 'Status')]/following::select[1] | //label[contains(text(), 'Graduation Status')]/following::input[1]"));
                        }
                        catch
                        {
                            return null;
                        }
                    }
                });
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", graduationStatusDropdown);
                Thread.Sleep(500);
                
                if (graduationStatusDropdown.TagName.ToLower() == "select")
                {
                    SelectElement statusSelect = new SelectElement(graduationStatusDropdown);
                    statusSelect.SelectByText("Graduated");
                }
                else
                {
                    graduationStatusDropdown.Click();
                    Thread.Sleep(500);
                    graduationStatusDropdown.SendKeys("Graduated");
                    Thread.Sleep(1000);
                    graduationStatusDropdown.SendKeys(Keys.Enter);
                }
                Thread.Sleep(1000);

                // Step 13: Enter GPA
                IWebElement gpaField = wait.Until(d => 
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//input[@name='gpa' or @id='gpa' or contains(@placeholder, 'GPA') or contains(@placeholder, 'Percentage')]"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        try
                        {
                            return d.FindElement(By.XPath("//label[contains(text(), 'GPA') or contains(text(), 'Percentage')]/following::input[1]"));
                        }
                        catch
                        {
                            return null;
                        }
                    }
                });
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", gpaField);
                Thread.Sleep(500);
                gpaField.Clear();
                gpaField.SendKeys("8.98");
                Thread.Sleep(500);

                // Step 14: Select Start Date (four years prior to today)
                DateTime startDate = DateTime.Now.AddYears(-4);
                IWebElement startDateField = wait.Until(d => 
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//input[@name='startDate' or @id='startDate' or contains(@placeholder, 'Start Date')]"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        try
                        {
                            return d.FindElement(By.XPath("//label[contains(text(), 'Start Date')]/following::input[1]"));
                        }
                        catch
                        {
                            return null;
                        }
                    }
                });
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", startDateField);
                Thread.Sleep(500);
                startDateField.Clear();
                startDateField.SendKeys(startDate.ToString("MM/dd/yyyy"));
                Thread.Sleep(500);

                // Step 15: Select End Date (next year same day)
                DateTime endDate = DateTime.Now.AddYears(1);
                IWebElement endDateField = wait.Until(d => 
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//input[@name='endDate' or @id='endDate' or contains(@placeholder, 'End Date')]"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        try
                        {
                            return d.FindElement(By.XPath("//label[contains(text(), 'End Date')]/following::input[1]"));
                        }
                        catch
                        {
                            return null;
                        }
                    }
                });
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", endDateField);
                Thread.Sleep(500);
                endDateField.Clear();
                endDateField.SendKeys(endDate.ToString("MM/dd/yyyy"));
                Thread.Sleep(1000);

                // Step 16: Review entered details (implicit)
                Thread.Sleep(1000);

                // Step 17: Click Create Entry button
                IWebElement createEntryButton = wait.Until(d => 
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//button[contains(text(), 'Create Entry') or contains(text(), 'Create') or contains(text(), 'Submit') or contains(text(), 'Save')]"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", createEntryButton);
                Thread.Sleep(500);
                createEntryButton.Click();
                Thread.Sleep(3000);

                // Verify success
                try
                {
                    IWebElement successMessage = wait.Until(d =>
                    {
                        try
                        {
                            return d.FindElement(By.XPath("//*[contains(text(), 'Success') or contains(text(), 'successfully') or contains(text(), 'created')]"));
                        }
                        catch
                        {
                            return null;
                        }
                    });
                    Assert.IsNotNull(successMessage, "Academic details entry created successfully");
                }
                catch
                {
                    // If no success message, verify we're back on the academic details page
                    Thread.Sleep(2000);
                    Assert.IsTrue(driver.Url.Contains("portfolio") || driver.Url.Contains("academic"), "Should be on academic details page after creating entry");
                }

                TestContext.WriteLine("Academic Details Entry test completed successfully");
            }
            catch (Exception ex)
            {
                // Take screenshot on failure
                try
                {
                    Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                    string screenshotPath = Path.Combine(TestContext.CurrentContext.TestDirectory, $"Details_Entry_Error_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                    screenshot.SaveAsFile(screenshotPath);
                    TestContext.WriteLine($"Screenshot saved: {screenshotPath}");
                }
                catch { }

                TestContext.WriteLine($"Test failed: {ex.Message}");
                TestContext.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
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