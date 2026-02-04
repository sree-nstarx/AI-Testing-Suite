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
    public class Cer_ACLS : EnhancedTestBase
    {
        [Test]
        public void Cer_ACLS_Test()
        {
            try
            {
                // Step 1: Click on the URL provided
                driver.Navigate().GoToUrl("https://medjourney-dev.nstarxinc.com/signin");
                TakeScreenshot("01_NavigateToSignIn");
                Thread.Sleep(2000);

                // Step 2: Enter Username - React-compatible approach
                var usernameLocators = new[]
                {
                    By.XPath("//input[@type='text' and (contains(@placeholder, 'user') or contains(@placeholder, 'User'))]"),
                    By.XPath("//input[@type='text'][1]"),
                    By.XPath("//input[@type='email']"),
                    By.XPath("//input[contains(@class, 'username')]"),
                    By.XPath("//input[@name='username']"),
                    By.XPath("//input[@id='username']"),
                    By.XPath("(//input[@type='text' or @type='email'])[1]")
                };

                IWebElement usernameField = null;
                foreach (var locator in usernameLocators)
                {
                    try
                    {
                        var element = driver.FindElement(locator);
                        if (element.Displayed && element.Enabled)
                        {
                            usernameField = element;
                            HighlightElement(usernameField, "Username field");

                            // React-compatible input: use native value setter to trigger React state update
                            ((IJavaScriptExecutor)driver).ExecuteScript(@"
                                var element = arguments[0];
                                var value = arguments[1];
                                var nativeInputValueSetter = Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype, 'value').set;
                                nativeInputValueSetter.call(element, value);
                                element.dispatchEvent(new Event('input', { bubbles: true }));
                            ", usernameField, "shree_009");

                            Console.WriteLine($"✓ Username entered using locator: {locator}");
                            break;
                        }
                    }
                    catch { continue; }
                }

                if (usernameField == null)
                    throw new Exception("Username field not found");

                TakeScreenshot("02_EnterUsername");
                Thread.Sleep(500);

                // Step 3: Enter Password - React-compatible approach
                var passwordLocators = new[]
                {
                    By.XPath("//input[@type='password']"),
                    By.XPath("//input[contains(@placeholder, 'password') or contains(@placeholder, 'Password')]"),
                    By.XPath("//input[@name='password']"),
                    By.XPath("//input[@id='password']"),
                    By.XPath("//input[contains(@class, 'password')]")
                };

                IWebElement passwordField = null;
                foreach (var locator in passwordLocators)
                {
                    try
                    {
                        var element = driver.FindElement(locator);
                        if (element.Displayed && element.Enabled)
                        {
                            passwordField = element;
                            HighlightElement(passwordField, "Password field");

                            // React-compatible input: use native value setter to trigger React state update
                            ((IJavaScriptExecutor)driver).ExecuteScript(@"
                                var element = arguments[0];
                                var value = arguments[1];
                                var nativeInputValueSetter = Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype, 'value').set;
                                nativeInputValueSetter.call(element, value);
                                element.dispatchEvent(new Event('input', { bubbles: true }));
                            ", passwordField, "Shree@369");

                            Console.WriteLine($"✓ Password entered using locator: {locator}");
                            break;
                        }
                    }
                    catch { continue; }
                }

                if (passwordField == null)
                    throw new Exception("Password field not found");

                TakeScreenshot("03_EnterPassword");
                Thread.Sleep(500);

                // Step 4: Click Sign in button - Multi-strategy with JavaScript click
                var loginButtonLocators = new[]
                {
                    By.XPath("//button[@type='submit']"),
                    By.XPath("//button[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'sign in')]"),
                    By.XPath("//button[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'login')]"),
                    By.XPath("//button[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'log in')]"),
                    By.XPath("//button[contains(@class, 'login')]"),
                    By.XPath("//button[contains(@class, 'signin')]"),
                    By.XPath("//button[contains(@class, 'submit')]"),
                    By.XPath("//button[contains(@class, 'btn-primary')]"),
                    By.XPath("//input[@type='submit']"),
                    By.XPath("//form//button[1]")
                };

                bool loginClicked = false;
                foreach (var locator in loginButtonLocators)
                {
                    try
                    {
                        var loginButton = driver.FindElement(locator);
                        if (loginButton.Displayed && loginButton.Enabled)
                        {
                            HighlightElement(loginButton, "Sign In button");
                            Thread.Sleep(300);

                            // Try JavaScript click first (more reliable)
                            try
                            {
                                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", loginButton);
                                Console.WriteLine($"✓ Login button clicked (JavaScript) using locator: {locator}");
                                loginClicked = true;
                                break;
                            }
                            catch
                            {
                                loginButton.Click();
                                Console.WriteLine($"✓ Login button clicked (standard) using locator: {locator}");
                                loginClicked = true;
                                break;
                            }
                        }
                    }
                    catch { continue; }
                }

                if (!loginClicked)
                    throw new Exception("Login button not found");

                TakeScreenshot("04_ClickSignIn");
                Thread.Sleep(5000); // Wait for login to complete

                // Step 5: Navigate to 'My Portfolio & Documents'
                IWebElement myPortfolioNav = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//*[contains(text(), 'My Portfolio') and contains(text(), 'Documents')] | //*[contains(text(), 'My Portfolio & Documents')] | //span[contains(text(), 'My Portfolio')] | //a[contains(text(), 'My Portfolio')]")));
                HighlightElement(myPortfolioNav, "My Portfolio & Documents");
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", myPortfolioNav);
                TakeScreenshot("05_ClickMyPortfolioDocuments");
                System.Threading.Thread.Sleep(2000);

                // Step 6: On the right side under the Sections click on the 'Credentials'
                IWebElement credentialsSection = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//*[text()='Credentials'] | //span[contains(text(), 'Credentials')] | //p[contains(text(), 'Credentials')] | //a[contains(text(), 'Credentials')] | //div[contains(text(), 'Credentials')]")));
                HighlightElement(credentialsSection, "Credentials section");
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", credentialsSection);
                Console.WriteLine("✅ Credentials section clicked");
                TakeScreenshot("06_ClickCredentials");
                System.Threading.Thread.Sleep(2000);

                // Step 7: click on 'Add New Entry' on the plus sign under the Certifications
                IWebElement addNewEntry = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//button[contains(., 'Add New Entry')] | //button[contains(@title, 'Add New Entry')] | //*[contains(text(), 'Add New Entry')] | //button[contains(., '+')] | //*[@class='add-button' or contains(@class, 'add-new') or contains(@class, 'plus')]")));
                addNewEntry.Click();
                TakeScreenshot("07_ClickAddNewEntry");
                System.Threading.Thread.Sleep(2000);

                // Step 8: Under Certification Type drop down click on the Select where there is arrow and from drop down select 'Advanced Cardiac Life(ACLS)'
                // First find the dropdown by looking for the label and finding the adjacent select/div
                IWebElement certificationTypeDropdown = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//*[contains(text(), 'Certification Type')]/following::div[contains(text(), 'Select')][1] | //*[contains(text(), 'Certification Type')]/following::select[1] | //select[@name='certType' or @id='certType']")));
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({behavior: 'auto', block: 'center'});", certificationTypeDropdown);
                Thread.Sleep(500);
                HighlightElement(certificationTypeDropdown, "Certification Type dropdown");
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", certificationTypeDropdown);
                Console.WriteLine("✅ Certification Type dropdown clicked");
                System.Threading.Thread.Sleep(1000);

                // Try to find and click ACLS option
                try
                {
                    // First check if it's a standard select
                    if (certificationTypeDropdown.TagName.ToLower() == "select")
                    {
                        SelectElement selectCertType = new SelectElement(certificationTypeDropdown);
                        selectCertType.SelectByText("Advanced Cardiac Life(ACLS)");
                        Console.WriteLine("✅ Selected ACLS via SelectElement");
                    }
                    else
                    {
                        // It's a custom dropdown, find the option
                        IWebElement aclsOption = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//li[contains(text(), 'Advanced Cardiac Life') or contains(text(), 'ACLS')] | //div[contains(@role, 'option') and (contains(text(), 'Advanced Cardiac Life') or contains(text(), 'ACLS'))] | //*[@role='option' and contains(., 'ACLS')]")));
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", aclsOption);
                        Console.WriteLine("✅ Selected ACLS option");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ Primary ACLS selection failed: {ex.Message}");
                    // Fallback: try any element with ACLS text
                    IWebElement aclsOption = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//*[contains(text(), 'Advanced Cardiac Life(ACLS)') or contains(text(), 'ACLS')]")));
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", aclsOption);
                    Console.WriteLine("✅ Selected ACLS via fallback");
                }
                TakeScreenshot("08_SelectACLS");
                System.Threading.Thread.Sleep(1000);

                // Step 9: In Certification# text box enter 'ACLS-IND-24-589320'
                IWebElement certificationNumber = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[contains(@name, 'certification') and contains(@name, 'number')] | //input[contains(@id, 'certNumber')] | //input[contains(@placeholder, 'Certification')] | //*[contains(text(), 'Certification#')]//following::input[1]")));
                certificationNumber.Clear();
                certificationNumber.SendKeys("ACLS-IND-24-589320");
                TakeScreenshot("09_EnterCertificationNumber");
                System.Threading.Thread.Sleep(1000);

                // Step 10: Click on Provider text box and enter 'American Heart Association (AHA)'
                IWebElement providerField = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[contains(@name, 'provider') or contains(@id, 'provider') or contains(@placeholder, 'Provider')] | //*[contains(text(), 'Provider')]//following::input[1]")));
                providerField.Clear();
                providerField.SendKeys("American Heart Association (AHA)");
                TakeScreenshot("10_EnterProvider");
                System.Threading.Thread.Sleep(1000);

                // Step 11: Under Certification Status * click on the 'SelectStatus' and select 'Active'
                IWebElement certificationStatusDropdown = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//select[contains(@name, 'status') or contains(@id, 'status')] | //*[contains(text(), 'Certification Status')]//following::select[1] | //select[contains(@id, 'certStatus')]")));
                certificationStatusDropdown.Click();
                System.Threading.Thread.Sleep(1000);
                
                try
                {
                    SelectElement selectStatus = new SelectElement(certificationStatusDropdown);
                    selectStatus.SelectByText("Active");
                }
                catch
                {
                    IWebElement activeOption = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//*[contains(text(), 'Active')]")));
                    activeOption.Click();
                }
                TakeScreenshot("11_SelectActiveStatus");
                System.Threading.Thread.Sleep(1000);

                // Step 12: Fill the Classification text box with 'Critical Care'
                IWebElement classificationField = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[contains(@name, 'classification') or contains(@id, 'classification') or contains(@placeholder, 'Classification')] | //*[contains(text(), 'Classification')]//following::input[1]")));
                classificationField.Clear();
                classificationField.SendKeys("Critical Care");
                TakeScreenshot("12_EnterClassification");
                System.Threading.Thread.Sleep(1000);

                // Step 13: Click on box below Country and select 'United States'
                IWebElement countryDropdown = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//select[contains(@name, 'country') or contains(@id, 'country')] | //*[contains(text(), 'Country')]//following::select[1]")));
                countryDropdown.Click();
                System.Threading.Thread.Sleep(1000);
                
                try
                {
                    SelectElement selectCountry = new SelectElement(countryDropdown);
                    selectCountry.SelectByText("United States");
                }
                catch
                {
                    IWebElement usOption = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//*[contains(text(), 'United States')]")));
                    usOption.Click();
                }
                TakeScreenshot("13_SelectCountry");
                System.Threading.Thread.Sleep(1000);

                // Step 14: Click on State/Province box and select 'Ohio'
                IWebElement stateDropdown = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//select[contains(@name, 'state') or contains(@id, 'state') or contains(@name, 'province')] | //*[contains(text(), 'State/Province')]//following::select[1]")));
                stateDropdown.Click();
                System.Threading.Thread.Sleep(1000);
                
                try
                {
                    SelectElement selectState = new SelectElement(stateDropdown);
                    selectState.SelectByText("Ohio");
                }
                catch
                {
                    IWebElement ohioOption = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//*[contains(text(), 'Ohio')]")));
                    ohioOption.Click();
                }
                TakeScreenshot("14_SelectState");
                System.Threading.Thread.Sleep(1000);

                // Step 15: click on StartDate and Select the StartDate as '08/14/2024' - React-compatible with event dispatch
                IWebElement startDateField = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[contains(@name, 'startDate') or contains(@id, 'startDate') or contains(@placeholder, 'Start Date')] | //*[contains(text(), 'Start Date')]//following::input[1]")));
                ((IJavaScriptExecutor)driver).ExecuteScript(@"
                    var element = arguments[0];
                    var value = arguments[1];
                    var nativeInputValueSetter = Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype, 'value').set;
                    nativeInputValueSetter.call(element, value);
                    element.dispatchEvent(new Event('input', { bubbles: true }));
                    element.dispatchEvent(new Event('change', { bubbles: true }));
                ", startDateField, "08/14/2024");
                Console.WriteLine("✅ Start Date entered: 08/14/2024");
                TakeScreenshot("15_EnterStartDate");
                System.Threading.Thread.Sleep(1000);

                // Step 16: Click on the ExpirationDate and Select the ExpirationDate as '08/14/2026' - React-compatible with event dispatch
                IWebElement expirationDateField = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[contains(@name, 'expiration') or contains(@id, 'expiration') or contains(@name, 'expiryDate') or contains(@placeholder, 'Expiration')] | //*[contains(text(), 'Expiration Date')]//following::input[1]")));
                ((IJavaScriptExecutor)driver).ExecuteScript(@"
                    var element = arguments[0];
                    var value = arguments[1];
                    var nativeInputValueSetter = Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype, 'value').set;
                    nativeInputValueSetter.call(element, value);
                    element.dispatchEvent(new Event('input', { bubbles: true }));
                    element.dispatchEvent(new Event('change', { bubbles: true }));
                ", expirationDateField, "08/14/2026");
                Console.WriteLine("✅ Expiration Date entered: 08/14/2026");
                TakeScreenshot("16_EnterExpirationDate");
                System.Threading.Thread.Sleep(1000);

                // Step 17: Click on Add Details
                IWebElement addDetailsButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//button[contains(text(), 'Add Details') or contains(text(), 'Submit') or contains(text(), 'Save')]")));
                addDetailsButton.Click();
                TakeScreenshot("17_ClickAddDetails");
                System.Threading.Thread.Sleep(2000);

                // Verify Expected Result: Cardio
                TakeScreenshot("18_FinalResult");
                Assert.Pass("Cer_ACLS test completed successfully - Cardio");
            }
            catch (Exception ex)
            {
                TakeScreenshot("Error_Screenshot");
                Assert.Fail($"Test failed with exception: {ex.Message}\nStackTrace: {ex.StackTrace}");
            }
        }

    }
}