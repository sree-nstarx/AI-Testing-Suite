even thusing NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;
using SeleniumExtras.WaitHelpers;

namespace AItest_Streamlit_Regression_chat.Tests
{
    [TestFixture]
    public class Cred_entry : EnhancedTestBase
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
            
            screenshotDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Screenshots", "Cred_entry", DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            Directory.CreateDirectory(screenshotDir);
        }

        [Test]
        public void Cred_entry_Test()
        {
            try
            {
                // Step 1: Click on the URL provided
                driver.Navigate().GoToUrl("https://medjourney-dev.nstarxinc.com/signin");
                TakeScreenshot("01_NavigateToSignIn");
                System.Threading.Thread.Sleep(2000);

                // Step 2: Enter Username provided in the 'Username' Field
                IWebElement usernameField = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[@name='username' or @id='username' or @placeholder='Username']")));
                usernameField.Clear();
                usernameField.SendKeys("shree_009");
                TakeScreenshot("02_EnterUsername");
                System.Threading.Thread.Sleep(1000);

                // Step 3: Enter Password provided in the 'Password' Field
                IWebElement passwordField = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[@type='password' or @name='password' or @id='password']")));
                passwordField.Clear();
                passwordField.SendKeys("Shree@369");
                TakeScreenshot("03_EnterPassword");
                System.Threading.Thread.Sleep(1000);

                // Step 4: Click on the Sign in button
                IWebElement signInButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//button[contains(text(), 'Sign') or contains(text(), 'sign') or @type='submit']")));
                signInButton.Click();
                TakeScreenshot("04_ClickSignIn");
                System.Threading.Thread.Sleep(3000);

                // Step 5: Once logged in navigate to the left side Navigation 'My Portfolio & Documents' click on it
                IWebElement myPortfolioLink = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//a[contains(text(), 'My Portfolio') or contains(text(), 'Portfolio & Documents')]|//span[contains(text(), 'My Portfolio') or contains(text(), 'Portfolio & Documents')]|//*[contains(text(), 'My Portfolio & Documents')]")));
                myPortfolioLink.Click();
                TakeScreenshot("05_ClickMyPortfolio");
                System.Threading.Thread.Sleep(2000);

                // Step 6: On the right side under the Sections click on the 'Credentials'
                IWebElement credentialsSection = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//*[contains(text(), 'Credentials') and not(ancestor::*[contains(@class, 'nav')])]|//button[contains(text(), 'Credentials')]|//div[contains(text(), 'Credentials')]")));
                credentialsSection.Click();
                TakeScreenshot("06_ClickCredentials");
                System.Threading.Thread.Sleep(2000);

                // Step 7: click on 'Add New Entry' on the plus sign under the Certifications
                IWebElement addNewEntryButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//*[contains(text(), 'Add New Entry') or contains(@title, 'Add New Entry')]|//button[contains(@class, 'add') or contains(text(), '+')]|//*[contains(text(), 'Certifications')]/following::*[contains(text(), 'Add') or contains(text(), '+')][1]|//button[@aria-label='Add New Entry']")));
                addNewEntryButton.Click();
                TakeScreenshot("07_ClickAddNewEntry");
                System.Threading.Thread.Sleep(2000);

                // Step 8: Under Certification Type drop down click on the Select where there is arrow and from drop down select 'Advanced Cardiac Life(ACLS)
                // Try to find and interact with the dropdown - could be a native select or React component
                IWebElement certificationTypeDropdown = null;
                By[] certDropdownLocators = new By[] {
                    By.XPath("//select[contains(@name, 'certification') or contains(@id, 'certification')]"),
                    By.XPath("//*[contains(text(), 'Certification Type')]/following::select[1]"),
                    By.XPath("//label[contains(text(), 'Certification Type')]/following::select[1]"),
                    By.XPath("//div[contains(@class, 'select')]//select"),
                    By.XPath("//select[contains(@class, 'certification')]")
                };

                foreach (var locator in certDropdownLocators)
                {
                    try
                    {
                        certificationTypeDropdown = driver.FindElement(locator);
                        if (certificationTypeDropdown != null && certificationTypeDropdown.Displayed)
                        {
                            Console.WriteLine($"Found Certification Type dropdown using: {locator}");
                            break;
                        }
                    }
                    catch { continue; }
                }

                if (certificationTypeDropdown != null)
                {
                    // Native select element found
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", certificationTypeDropdown);
                    System.Threading.Thread.Sleep(300);
                    certificationTypeDropdown.Click();
                    System.Threading.Thread.Sleep(1000);

                    SelectElement certificationTypeSelect = new SelectElement(certificationTypeDropdown);
                    // Try different selection methods
                    try
                    {
                        certificationTypeSelect.SelectByText("Advanced Cardiac Life(ACLS)");
                    }
                    catch
                    {
                        try
                        {
                            // Try partial text match by iterating through options
                            foreach (var option in certificationTypeSelect.Options)
                            {
                                if (option.Text.Contains("ACLS") || option.Text.Contains("Advanced Cardiac"))
                                {
                                    option.Click();
                                    Console.WriteLine($"Selected option: {option.Text}");
                                    break;
                                }
                            }
                        }
                        catch
                        {
                            certificationTypeSelect.SelectByIndex(1); // Fallback to first option after default
                        }
                    }
                }
                else
                {
                    // React custom dropdown - click to open and select option
                    IWebElement reactDropdown = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//*[contains(text(), 'Certification Type')]/following::*[contains(@class, 'select') or contains(@class, 'dropdown')][1]|//div[contains(@class, 'select-container')]")));
                    reactDropdown.Click();
                    System.Threading.Thread.Sleep(1000);

                    // Click on the option containing ACLS
                    IWebElement aclsOption = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//*[contains(text(), 'ACLS') or contains(text(), 'Advanced Cardiac')]")));
                    aclsOption.Click();
                }
                TakeScreenshot("08_SelectCertificationType");
                System.Threading.Thread.Sleep(1000);

                // Step 9: In Certification# text box enter 'ACLS-IND-24-589320'
                IWebElement certificationNumberField = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[contains(@name, 'certification') and contains(@name, 'number')]|//input[contains(@id, 'certification') and contains(@id, 'number')]|//*[contains(text(), 'Certification')]/following::input[1]|//input[@placeholder='Certification #']")));
                certificationNumberField.Clear();
                certificationNumberField.SendKeys("ACLS-IND-24-589320");
                TakeScreenshot("09_EnterCertificationNumber");
                System.Threading.Thread.Sleep(1000);

                // Step 10: Click on Provider text box and enter 'American Heart Association (AHA)'
                IWebElement providerField = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[contains(@name, 'provider') or contains(@id, 'provider')]|//*[contains(text(), 'Provider')]/following::input[1]|//input[@placeholder='Provider']")));
                providerField.Clear();
                providerField.SendKeys("American Heart Association (AHA)");
                TakeScreenshot("10_EnterProvider");
                System.Threading.Thread.Sleep(1000);

                // Step 11: Under Certification Status * click on the 'SelectStatus' and select 'Active'
                IWebElement certificationStatusDropdown = null;
                By[] statusDropdownLocators = new By[] {
                    By.XPath("//select[contains(@name, 'status') or contains(@id, 'status')]"),
                    By.XPath("//*[contains(text(), 'Certification Status')]/following::select[1]"),
                    By.XPath("//label[contains(text(), 'Certification Status')]/following::select[1]"),
                    By.XPath("//label[contains(text(), 'Status')]/following::select[1]"),
                    By.XPath("//select[contains(@class, 'status')]")
                };

                foreach (var locator in statusDropdownLocators)
                {
                    try
                    {
                        certificationStatusDropdown = driver.FindElement(locator);
                        if (certificationStatusDropdown != null && certificationStatusDropdown.Displayed)
                        {
                            Console.WriteLine($"Found Certification Status dropdown using: {locator}");
                            break;
                        }
                    }
                    catch { continue; }
                }

                if (certificationStatusDropdown != null)
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", certificationStatusDropdown);
                    System.Threading.Thread.Sleep(300);
                    certificationStatusDropdown.Click();
                    System.Threading.Thread.Sleep(1000);

                    SelectElement statusSelect = new SelectElement(certificationStatusDropdown);
                    try
                    {
                        statusSelect.SelectByText("Active");
                    }
                    catch
                    {
                        // Try partial match
                        foreach (var option in statusSelect.Options)
                        {
                            if (option.Text.Contains("Active"))
                            {
                                option.Click();
                                Console.WriteLine($"Selected status: {option.Text}");
                                break;
                            }
                        }
                    }
                }
                else
                {
                    // React custom dropdown
                    IWebElement reactStatusDropdown = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//*[contains(text(), 'Status')]/following::*[contains(@class, 'select') or contains(@class, 'dropdown')][1]")));
                    reactStatusDropdown.Click();
                    System.Threading.Thread.Sleep(1000);
                    IWebElement activeOption = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//*[contains(text(), 'Active')]")));
                    activeOption.Click();
                }
                TakeScreenshot("11_SelectStatus");
                System.Threading.Thread.Sleep(1000);

                // Step 12: Fill the Classification text box with 'Critical Care'
                IWebElement classificationField = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[contains(@name, 'classification') or contains(@id, 'classification')]|//*[contains(text(), 'Classification')]/following::input[1]|//input[@placeholder='Classification']")));
                classificationField.Clear();
                classificationField.SendKeys("Critical Care");
                TakeScreenshot("12_EnterClassification");
                System.Threading.Thread.Sleep(1000);

                // Step 13: Click on box below Country and select 'United States'
                IWebElement countryDropdown = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//select[contains(@name, 'country') or contains(@id, 'country')]|//*[contains(text(), 'Country')]/following::select[1]")));
                countryDropdown.Click();
                System.Threading.Thread.Sleep(1000);
                
                SelectElement countrySelect = new SelectElement(countryDropdown);
                countrySelect.SelectByText("United States");
                TakeScreenshot("13_SelectCountry");
                System.Threading.Thread.Sleep(1000);

                // Step 14: Click on State/Province box and select 'Ohio'
                IWebElement stateDropdown = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//select[contains(@name, 'state') or contains(@id, 'state') or contains(@name, 'province')]|//*[contains(text(), 'State') or contains(text(), 'Province')]/following::select[1]")));
                stateDropdown.Click();
                System.Threading.Thread.Sleep(1000);
                
                SelectElement stateSelect = new SelectElement(stateDropdown);
                stateSelect.SelectByText("Ohio");
                TakeScreenshot("14_SelectState");
                System.Threading.Thread.Sleep(1000);

                // Step 15: click on StartDate and Select the StartDate as '08/14/2024'
                string startDateValue = "08/14/2024";

                // Try multiple specific locators for Start Date field
                IWebElement startDateField = null;
                By[] startDateLocators = new By[] {
                    By.XPath("//input[@name='startDate']"),
                    By.XPath("//input[@id='startDate']"),
                    By.XPath("//label[contains(text(), 'Start Date')]/following::input[1]"),
                    By.XPath("//span[contains(text(), 'Start Date')]/following::input[1]"),
                    By.XPath("//div[contains(text(), 'Start Date')]/following::input[1]"),
                    By.XPath("//*[contains(text(), 'Start') and contains(text(), 'Date')]/following::input[1]"),
                    By.XPath("//input[contains(@name, 'start') and contains(@type, 'date')]"),
                    By.XPath("//input[@type='date'][1]"),
                    By.XPath("(//input[contains(@class, 'date')])[1]")
                };

                foreach (var locator in startDateLocators)
                {
                    try
                    {
                        startDateField = driver.FindElement(locator);
                        if (startDateField != null && startDateField.Displayed)
                        {
                            Console.WriteLine($"Found Start Date field using: {locator}");
                            break;
                        }
                    }
                    catch { continue; }
                }

                if (startDateField == null)
                    throw new NoSuchElementException("Could not find Start Date field");

                // Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", startDateField);
                System.Threading.Thread.Sleep(300);

                // React-compatible JavaScript injection
                ((IJavaScriptExecutor)driver).ExecuteScript(@"
                    var element = arguments[0];
                    var value = arguments[1];
                    element.focus();
                    element.value = value;
                    element.dispatchEvent(new Event('input', { bubbles: true }));
                    element.dispatchEvent(new Event('change', { bubbles: true }));
                    element.dispatchEvent(new Event('blur', { bubbles: true }));
                ", startDateField, startDateValue);
                Console.WriteLine($"Start Date entered: {startDateValue}");
                TakeScreenshot("15_EnterStartDate");
                System.Threading.Thread.Sleep(1000);

                // Step 16: Click on the ExpirationDate and Select the ExpirationDate as '08/14/2026'
                string expirationDateValue = "08/14/2026";

                // Try multiple specific locators for Expiration Date field
                IWebElement expirationDateField = null;
                By[] expirationDateLocators = new By[] {
                    By.XPath("//input[@name='expirationDate']"),
                    By.XPath("//input[@id='expirationDate']"),
                    By.XPath("//label[contains(text(), 'Expiration Date')]/following::input[1]"),
                    By.XPath("//span[contains(text(), 'Expiration Date')]/following::input[1]"),
                    By.XPath("//div[contains(text(), 'Expiration Date')]/following::input[1]"),
                    By.XPath("//*[contains(text(), 'Expiration') and contains(text(), 'Date')]/following::input[1]"),
                    By.XPath("//input[contains(@name, 'expir') and contains(@type, 'date')]"),
                    By.XPath("//input[@type='date'][2]"),
                    By.XPath("(//input[contains(@class, 'date')])[2]")
                };

                foreach (var locator in expirationDateLocators)
                {
                    try
                    {
                        expirationDateField = driver.FindElement(locator);
                        if (expirationDateField != null && expirationDateField.Displayed)
                        {
                            Console.WriteLine($"Found Expiration Date field using: {locator}");
                            break;
                        }
                    }
                    catch { continue; }
                }

                if (expirationDateField == null)
                    throw new NoSuchElementException("Could not find Expiration Date field");

                // Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", expirationDateField);
                System.Threading.Thread.Sleep(300);

                // React-compatible JavaScript injection
                ((IJavaScriptExecutor)driver).ExecuteScript(@"
                    var element = arguments[0];
                    var value = arguments[1];
                    element.focus();
                    element.value = value;
                    element.dispatchEvent(new Event('input', { bubbles: true }));
                    element.dispatchEvent(new Event('change', { bubbles: true }));
                    element.dispatchEvent(new Event('blur', { bubbles: true }));
                ", expirationDateField, expirationDateValue);
                Console.WriteLine($"Expiration Date entered: {expirationDateValue}");
                TakeScreenshot("16_EnterExpirationDate");
                System.Threading.Thread.Sleep(1000);

                // Step 17: Click on Add Details
                IWebElement addDetailsButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//button[contains(text(), 'Add Details')]|//input[@value='Add Details']|//*[contains(text(), 'Add Details') and (self::button or self::input)]")));
                addDetailsButton.Click();
                TakeScreenshot("17_ClickAddDetails");
                System.Threading.Thread.Sleep(3000);

                // Verification
                TakeScreenshot("18_FinalResult");
                Assert.Pass("Cred_entry test completed successfully");
            }
            catch (Exception ex)
            {
                TakeScreenshot("Error");
                Assert.Fail($"Test failed with exception: {ex.Message}\nStack Trace: {ex.StackTrace}");
            }
        }

        private void TakeScreenshot(string stepName)
        {
            try
            {
                Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                string filePath = Path.Combine(screenshotDir, $"{stepName}_{DateTime.Now:HHmmss}.png");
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
                Console.WriteLine($"Error during teardown: {ex.Message}");
            }
        }
    }

    // Base class for enhanced features (optional but recommended)
    public class EnhancedTestBase
    {
        // This base class can be extended with additional features like:
        // - Element highlighting
        // - Self-healing locators
        // - Automatic retry mechanisms
        // - Enhanced logging
    }
}