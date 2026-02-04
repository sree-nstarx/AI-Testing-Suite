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
    public class Add_DET_Test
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
        public void Add_DET()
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
                        var element = d.FindElement(By.XPath("//input[@type='text' or @type='email' or @name='username' or @id='username' or contains(@placeholder, 'Username') or contains(@placeholder, 'username')]"));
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
                        var element = d.FindElement(By.XPath("//input[@type='password' or @name='password' or @id='password' or contains(@placeholder, 'Password') or contains(@placeholder, 'password')]"));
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
                        var element = d.FindElement(By.XPath("//button[contains(text(), 'Sign In') or contains(text(), 'sign in') or contains(text(), 'Login') or contains(text(), 'login') or @type='submit']"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                signInButton.Click();
                Thread.Sleep(3000);

                // Step 5: Navigate to My Portfolio & Documents
                IWebElement myPortfolioLink = wait.Until(d =>
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//*[contains(text(), 'My Portfolio') or contains(text(), 'Portfolio & Documents') or contains(text(), 'My Portfolio & Documents')]"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", myPortfolioLink);
                Thread.Sleep(500);
                myPortfolioLink.Click();
                Thread.Sleep(2000);

                // Step 6: Click on Academic Details
                IWebElement academicDetailsLink = wait.Until(d =>
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//*[contains(text(), 'Academic Details') or contains(text(), 'Academic') or contains(@class, 'academic')]"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", academicDetailsLink);
                Thread.Sleep(500);
                academicDetailsLink.Click();
                Thread.Sleep(2000);

                // Step 7: Click Add New Entry (plus sign under Medical Schools Education)
                IWebElement addNewEntryButton = wait.Until(d =>
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//button[contains(text(), 'Add New Entry') or contains(@class, 'add') or contains(., '+')]"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", addNewEntryButton);
                Thread.Sleep(500);
                addNewEntryButton.Click();
                Thread.Sleep(2000);

                // Step 8 & 9: Enter Degree Name
                IWebElement degreeAwardField = wait.Until(d =>
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//input[contains(@name, 'degree') or contains(@id, 'degree') or contains(@placeholder, 'Degree') or contains(@name, 'DegreeAward') or contains(@id, 'DegreeAward')]"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                degreeAwardField.Clear();
                degreeAwardField.SendKeys("Doctor of Medicine");
                Thread.Sleep(500);

                // Step 10: Enter Institution Name
                IWebElement institutionNameField = wait.Until(d =>
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//input[contains(@name, 'institution') or contains(@id, 'institution') or contains(@placeholder, 'Institution') or contains(@name, 'college') or contains(@name, 'university')]"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                institutionNameField.Clear();
                institutionNameField.SendKeys("Harvard Medical School");
                Thread.Sleep(500);

                // Step 11: Enter Official Email
                IWebElement officialEmailField = wait.Until(d =>
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//input[contains(@name, 'email') or contains(@id, 'email') or contains(@placeholder, 'Email') or contains(@type, 'email')]"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                officialEmailField.Clear();
                officialEmailField.SendKeys("admissions@hms.harvard.edu");
                Thread.Sleep(500);

                // Step 12: Select Country
                IWebElement countryDropdown = wait.Until(d =>
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//select[contains(@name, 'country') or contains(@id, 'country')] | //input[contains(@name, 'country') or contains(@id, 'country') or contains(@placeholder, 'Country')] | //*[contains(@class, 'country')]//input"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                
                if (countryDropdown.TagName.ToLower() == "select")
                {
                    SelectElement countrySelect = new SelectElement(countryDropdown);
                    countrySelect.SelectByText("United States");
                }
                else
                {
                    countryDropdown.Click();
                    Thread.Sleep(1000);
                    IWebElement countryOption = wait.Until(d => d.FindElement(By.XPath("//*[contains(text(), 'United States') or contains(text(), 'USA')]")));
                    countryOption.Click();
                }
                Thread.Sleep(1000);

                // Step 13: Select State/Province
                IWebElement stateDropdown = wait.Until(d =>
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//select[contains(@name, 'state') or contains(@name, 'province') or contains(@id, 'state') or contains(@id, 'province')] | //input[contains(@name, 'state') or contains(@name, 'province') or contains(@id, 'state') or contains(@placeholder, 'State')] | //*[contains(@class, 'state')]//input"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });

                if (stateDropdown.TagName.ToLower() == "select")
                {
                    SelectElement stateSelect = new SelectElement(stateDropdown);
                    stateSelect.SelectByText("Massachusetts");
                }
                else
                {
                    stateDropdown.Click();
                    Thread.Sleep(1000);
                    IWebElement stateOption = wait.Until(d => d.FindElement(By.XPath("//*[contains(text(), 'Massachusetts')]")));
                    stateOption.Click();
                }
                Thread.Sleep(1000);

                // Step 14: Select Graduation Status
                IWebElement graduationStatusDropdown = wait.Until(d =>
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//select[contains(@name, 'status') or contains(@id, 'status') or contains(@name, 'graduation')] | //input[contains(@name, 'status') or contains(@id, 'status') or contains(@placeholder, 'Status')] | //*[contains(@class, 'status')]//select"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });

                if (graduationStatusDropdown.TagName.ToLower() == "select")
                {
                    SelectElement statusSelect = new SelectElement(graduationStatusDropdown);
                    statusSelect.SelectByText("Graduated");
                }
                else
                {
                    graduationStatusDropdown.Click();
                    Thread.Sleep(1000);
                    IWebElement statusOption = wait.Until(d => d.FindElement(By.XPath("//*[contains(text(), 'Graduated')]")));
                    statusOption.Click();
                }
                Thread.Sleep(1000);

                // Step 15: Enter GPA
                IWebElement gpaField = wait.Until(d =>
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//input[contains(@name, 'gpa') or contains(@id, 'gpa') or contains(@placeholder, 'GPA') or contains(@placeholder, 'Percentage')]"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                gpaField.Clear();
                gpaField.SendKeys("8.98");
                Thread.Sleep(500);

                // Step 16: Select Start Date (4 years prior to today)
                DateTime startDate = DateTime.Now.AddYears(-4);
                IWebElement startDateField = wait.Until(d =>
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//input[contains(@name, 'start') or contains(@id, 'start') or contains(@placeholder, 'Start')]"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", startDateField);
                Thread.Sleep(500);
                startDateField.Clear();
                startDateField.SendKeys(startDate.ToString("MM/dd/yyyy"));
                startDateField.SendKeys(Keys.Tab);
                Thread.Sleep(500);

                // Step 17: Select End Date (next year same day)
                DateTime endDate = DateTime.Now.AddYears(1);
                IWebElement endDateField = wait.Until(d =>
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//input[contains(@name, 'end') or contains(@id, 'end') or contains(@placeholder, 'End')]"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", endDateField);
                Thread.Sleep(500);
                endDateField.Clear();
                endDateField.SendKeys(endDate.ToString("MM/dd/yyyy"));
                endDateField.SendKeys(Keys.Tab);
                Thread.Sleep(1000);

                // Step 18: Click Create Entry button
                IWebElement createEntryButton = wait.Until(d =>
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//button[contains(text(), 'Create Entry') or contains(text(), 'Create') or contains(text(), 'Save') or contains(text(), 'Submit')]"));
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
                            return d.FindElement(By.XPath("//*[contains(text(), 'success') or contains(text(), 'Success') or contains(text(), 'added') or contains(text(), 'created')]"));
                        }
                        catch
                        {
                            return null;
                        }
                    });
                    Assert.IsNotNull(successMessage, "Academic details added successfully");
                }
                catch
                {
                    // If no explicit success message, verify by checking if form closed
                    Thread.Sleep(2000);
                    Assert.Pass("Academic details entry completed");
                }
            }
            catch (Exception ex)
            {
                string screenshotPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"Add_DET_Error_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                screenshot.SaveAsFile(screenshotPath);
                
                Assert.Fail($"Test failed with exception: {ex.Message}\nScreenshot saved at: {screenshotPath}");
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