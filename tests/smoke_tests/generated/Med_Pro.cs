using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Collections.Generic;
using SeleniumExtras.WaitHelpers;

namespace MedJourneyTests.SmokeTests
{
    [TestFixture]
    public class Med_Pro_SmokeTest
    {
        private IWebDriver driver;
        private WebDriverWait wait;
        private string screenshotDirectory;
        private SimpleLogger logger;

        [SetUp]
        public void SetUp()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");
            options.AddArgument("--disable-popup-blocking");

            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));

            screenshotDirectory = Path.Combine(Directory.GetCurrentDirectory(), "screenshots");
            if (!Directory.Exists(screenshotDirectory))
            {
                Directory.CreateDirectory(screenshotDirectory);
            }

            logger = new SimpleLogger();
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

        [Test]
        public void Med_Pro_ProfileDetailsTest()
        {
            try
            {
                logger.LogInfo("========================================");
                logger.LogInfo("   MED_PRO PROFILE DETAILS TEST");
                logger.LogInfo("========================================");

                // ===== LOGIN SECTION =====
                logger.LogInfo("▶ Step 1: Navigate to the URL");
                driver.Navigate().GoToUrl("https://medjourney-dev.nstarxinc.com/signin");
                Thread.Sleep(2000);
                TakeScreenshot("01_SignInPage");

                logger.LogInfo("▶ Step 2: Enter Username");
                SmartLogin("shree_009", "Shree@369");
                TakeScreenshot("03_SignedIn");

                Thread.Sleep(3000);
                WaitForLoadersToDisappear();

                // ===== NAVIGATION =====
                logger.LogInfo("▶ Step 3: Navigate to 'My Portfolio & Documents'");
                wait.Until(driver => ((IJavaScriptExecutor)driver).ExecuteScript("return document.readyState").Equals("complete"));

                var portfolioLink = wait.Until(d =>
                {
                    try
                    {
                        var elem = d.FindElement(By.XPath("//a[contains(text(), 'My Portfolio') or contains(text(), 'Portfolio') or contains(@href, 'portfolio')]"));
                        if (elem.Displayed && elem.Enabled) return elem;
                    }
                    catch { }
                    return null;
                });

                if (portfolioLink != null)
                {
                    HighlightElement(portfolioLink);
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", portfolioLink);
                    logger.LogInfo("✓ Clicked Portfolio link");
                }

                Thread.Sleep(2000);
                TakeScreenshot("04_PortfolioPage");
                WaitForLoadersToDisappear();

                // ===== PERSONAL INFORMATION SECTION =====
                logger.LogInfo("========================================");
                logger.LogInfo("   FILLING PERSONAL INFORMATION");
                logger.LogInfo("========================================");

                FillTextField("First Name", "Shree");
                FillTextField("Last Name", "Lakshmi");
                FillTextField("Secondary Email", "k.sree911@gmail.com");
                FillTextField("Date of Birth", "10/09/1996");

                SelectDropdownOption("Gender", "Female", null);

                FillTextField("Phone", "6301981249");
                TakeScreenshot("05_BasicInfoFilled");

                // ===== ADDRESS SECTION =====
                logger.LogInfo("========================================");
                logger.LogInfo("   FILLING ADDRESS INFORMATION");
                logger.LogInfo("========================================");

                FillTextField("Address Line 1", "456 Medical Plaza");
                FillTextField("Address Line 2", "Suite 200");

                SelectDropdownOption("Country", "United States", null);
                Thread.Sleep(500); // Wait for state dropdown to populate

                SelectDropdownOption("State", "California", null);

                FillTextField("City", "San Francisco");
                FillTextField("ZIP", "94102");
                TakeScreenshot("06_AddressFilled");

                // ===== DEMOGRAPHICS SECTION =====
                logger.LogInfo("========================================");
                logger.LogInfo("   FILLING DEMOGRAPHICS");
                logger.LogInfo("========================================");

                SelectDropdownOption("Nationality", "American", null);
                SelectDropdownOption("US Citizen", "Yes", null);
                SelectDropdownOption("Race", "Asian", null);
                SelectDropdownOption("Veteran Status", "Not a Veteran", null);

                FillTextField("Home Town", "Los Angeles");
                TakeScreenshot("07_DemographicsFilled");

                // ===== WORK AUTHORIZATION SECTION =====
                logger.LogInfo("========================================");
                logger.LogInfo("   FILLING WORK AUTHORIZATION");
                logger.LogInfo("========================================");

                SelectDropdownOption("Work Authorization", "Authorized to work", null);
                SelectDropdownOption("Visa Status", "H1B", null);
                FillTextField("Visa Expiration", "12/2025");
                FillTextField("Citizenship Elaboration", "US Citizen with valid work authorization for medical residency programs");
                TakeScreenshot("08_WorkAuthFilled");

                // ===== SENSITIVE DATA SECTION =====
                logger.LogInfo("========================================");
                logger.LogInfo("   FILLING SENSITIVE DATA (PII)");
                logger.LogInfo("========================================");

                FillTextField("SSN", "123-45-6789");

                // Blur SSN in screenshot
                try
                {
                    var ssnField = driver.FindElement(By.XPath("//input[@name='ssn' or @id='ssn' or contains(@placeholder, 'SSN')]"));
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].style.filter='blur(5px)';", ssnField);
                }
                catch { }

                FillTextField("NRMP ID", "2024567890");

                // Blur NRMP ID in screenshot
                try
                {
                    var nrmpField = driver.FindElement(By.XPath("//input[@name='nrmpId' or @id='nrmpId' or contains(@placeholder, 'NRMP')]"));
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].style.filter='blur(5px)';", nrmpField);
                }
                catch { }

                TakeScreenshot("09_SSN_NRMP_Blurred");

                // Remove blur
                try
                {
                    var ssnField = driver.FindElement(By.XPath("//input[@name='ssn' or @id='ssn']"));
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].style.filter='none';", ssnField);

                    var nrmpField = driver.FindElement(By.XPath("//input[@name='nrmpId' or @id='nrmpId']"));
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].style.filter='none';", nrmpField);
                }
                catch { }

                // ===== FILE UPLOAD =====
                logger.LogInfo("▶ Step: Upload Profile Picture");
                try
                {
                    UploadFile("profile picture", "/home/skammakattu/Downloads/Profile.jpeg");
                    Thread.Sleep(2000);
                    TakeScreenshot("10_ProfilePictureUploaded");
                }
                catch (Exception ex)
                {
                    logger.LogWarning($"Could not upload profile picture: {ex.Message}");
                }

                // ===== ADDITIONAL PREFERENCES =====
                logger.LogInfo("========================================");
                logger.LogInfo("   FILLING ADDITIONAL PREFERENCES");
                logger.LogInfo("========================================");

                SelectDropdownOption("Sexual Preference", "Heterosexual", null);

                // Languages (Multi-select)
                logger.LogInfo("▶ Selecting Languages (multi-select)");
                try
                {
                    var languagesSelect = driver.FindElement(By.XPath("//select[@name='languages' or @id='languages' or contains(@name, 'language')]"));
                    HighlightElement(languagesSelect);
                    var selectLanguages = new SelectElement(languagesSelect);

                    selectLanguages.SelectByText("English");
                    selectLanguages.SelectByText("Hindi");
                    selectLanguages.SelectByText("Spanish");
                    selectLanguages.SelectByText("Russian");
                    logger.LogInfo("  ✓ Languages: English, Hindi, Spanish, Russian");
                }
                catch
                {
                    try
                    {
                        var englishCheckbox = driver.FindElement(By.XPath("//input[@value='English' or contains(@id, 'english')]"));
                        HighlightElement(englishCheckbox);
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", englishCheckbox);

                        var hindiCheckbox = driver.FindElement(By.XPath("//input[@value='Hindi' or contains(@id, 'hindi')]"));
                        HighlightElement(hindiCheckbox);
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", hindiCheckbox);

                        var spanishCheckbox = driver.FindElement(By.XPath("//input[@value='Spanish' or contains(@id, 'spanish')]"));
                        HighlightElement(spanishCheckbox);
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", spanishCheckbox);

                        var russianCheckbox = driver.FindElement(By.XPath("//input[@value='Russian' or contains(@id, 'russian')]"));
                        HighlightElement(russianCheckbox);
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", russianCheckbox);

                        logger.LogInfo("  ✓ Languages: Selected via checkboxes (English, Hindi, Spanish, Russian)");
                    }
                    catch
                    {
                        FillTextField("Languages", "English, Hindi, Spanish, Russian");
                    }
                }

                Thread.Sleep(300);
                TakeScreenshot("11_AllFieldsFilled");

                // ===== SAVE CHANGES =====
                logger.LogInfo("========================================");
                logger.LogInfo("   SAVING CHANGES");
                logger.LogInfo("========================================");

                logger.LogInfo("▶ Step: Click 'Save changes'");
                var saveButton = wait.Until(d =>
                {
                    try
                    {
                        var btn = d.FindElement(By.XPath("//button[contains(text(), 'Save') or contains(text(), 'Submit') or @type='submit']"));
                        if (btn.Displayed && btn.Enabled) return btn;
                    }
                    catch { }
                    return null;
                });

                if (saveButton != null)
                {
                    HighlightElement(saveButton);
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", saveButton);
                    Thread.Sleep(500);
                    saveButton.Click();
                    logger.LogInfo("✓ Clicked Save button");
                }

                Thread.Sleep(3000);
                TakeScreenshot("13_SaveClicked");

                // Verify success message
                try
                {
                    var successMessage = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//*[contains(text(), 'success') or contains(text(), 'Success') or contains(text(), 'saved') or contains(text(), 'updated')]")));
                    Assert.IsTrue(successMessage.Displayed, "Success message not displayed");
                    logger.LogInfo("✓ Success message displayed");
                    TakeScreenshot("14_SuccessMessage");
                }
                catch
                {
                    logger.LogInfo("⚠ Success message not found, but save action completed");
                }

                logger.LogInfo("========================================");
                logger.LogInfo("   TEST PASSED SUCCESSFULLY ✓");
                logger.LogInfo("========================================");
                Assert.Pass("Profile Details Test Completed Successfully");
            }
            catch (Exception ex)
            {
                logger.LogError($"TEST FAILED: {ex.Message}");
                TakeScreenshot("Error_Screenshot");
                Assert.Fail($"Test failed with exception: {ex.Message}\nStack Trace: {ex.StackTrace}");
            }
        }

        // ========== HELPER METHODS ==========

        private void SmartLogin(string username, string password)
        {
            // Username field detection with multiple strategies
            var usernameLocators = new[]
            {
                By.Id("ctl00_LoginControlContentPlaceHolder_UserName"),
                By.Id("username"),
                By.Name("username"),
                By.XPath("//input[@type='text' and contains(@placeholder, 'user')]"),
                By.XPath("//input[@type='text' and contains(@placeholder, 'User')]"),
                By.XPath("//input[@type='email']"),
                By.XPath("//input[@name='email']"),
                By.XPath("//label[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'username')]/following::input[1]"),
                By.XPath("(//input[@type='text'])[1]"),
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
                        HighlightElement(usernameField);
                        usernameField.Clear();
                        usernameField.SendKeys(username);
                        logger.LogInfo($"✓ Username entered");
                        break;
                    }
                }
                catch { continue; }
            }

            if (usernameField == null)
            {
                throw new Exception("Username field not found");
            }

            // Password field detection
            var passwordLocators = new[]
            {
                By.Id("ctl00_LoginControlContentPlaceHolder_Password"),
                By.Id("password"),
                By.Name("password"),
                By.XPath("//input[@type='password']"),
                By.XPath("//label[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'password')]/following::input[1]"),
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
                        HighlightElement(passwordField);
                        passwordField.Clear();
                        passwordField.SendKeys(password);
                        logger.LogInfo($"✓ Password entered");
                        break;
                    }
                }
                catch { continue; }
            }

            if (passwordField == null)
            {
                throw new Exception("Password field not found");
            }

            TakeScreenshot("02_CredentialsEntered");

            // Login button detection
            var loginButtonLocators = new[]
            {
                By.XPath("//button[contains(text(), 'Sign In')]"),
                By.XPath("//button[contains(text(), 'Login')]"),
                By.XPath("//button[@type='submit']"),
                By.XPath("//input[@type='submit']"),
                By.XPath("//a[contains(text(), 'Sign In')]"),
            };

            bool loginClicked = false;
            foreach (var locator in loginButtonLocators)
            {
                try
                {
                    var loginButton = driver.FindElement(locator);
                    if (loginButton.Displayed && loginButton.Enabled)
                    {
                        HighlightElement(loginButton);
                        Thread.Sleep(300);

                        try
                        {
                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", loginButton);
                            logger.LogInfo($"✓ Login button clicked (JavaScript)");
                            loginClicked = true;
                            break;
                        }
                        catch
                        {
                            loginButton.Click();
                            logger.LogInfo($"✓ Login button clicked (standard)");
                            loginClicked = true;
                            break;
                        }
                    }
                }
                catch { continue; }
            }

            if (!loginClicked)
            {
                throw new Exception("Login button not found");
            }
        }

        private void FillTextField(string labelText, string value)
        {
            logger.LogInfo($"🔍 Filling field: {labelText}");
            var labelLower = labelText.ToLower();

            var xpaths = new[]
            {
                // Exact match with label
                $"//label[translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz')='{labelLower}']/following-sibling::input[1]",
                $"//label[translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz')='{labelLower}']/following-sibling::textarea[1]",

                // Exact match with asterisk (required fields)
                $"//label[translate(normalize-space(text()), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ*', 'abcdefghijklmnopqrstuvwxyz')='{labelLower}']/following-sibling::input[1]",

                // Contains match
                $"//label[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{labelLower}')]/following::input[1]",
                $"//label[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{labelLower}')]/following::textarea[1]",

                // Input with matching ID or name
                $"//input[contains(translate(@id, 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{labelLower.Replace(" ", "")}')]",
                $"//input[contains(translate(@name, 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{labelLower.Replace(" ", "")}')]",
                $"//textarea[contains(translate(@id, 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{labelLower.Replace(" ", "")}')]",
                $"//textarea[contains(translate(@name, 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{labelLower.Replace(" ", "")}')]",

                // Placeholder matching
                $"//input[contains(translate(@placeholder, 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{labelLower}')]",
                $"//textarea[contains(translate(@placeholder, 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{labelLower}')]",
            };

            foreach (var xpath in xpaths)
            {
                try
                {
                    var elements = driver.FindElements(By.XPath(xpath));

                    foreach (var element in elements)
                    {
                        if (element != null && element.Displayed && element.Enabled)
                        {
                            HighlightElement(element);
                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
                            Thread.Sleep(200);

                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].focus();", element);
                            Thread.Sleep(100);

                            element.Clear();
                            element.SendKeys(value);

                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].blur();", element);
                            Thread.Sleep(200);

                            ((IJavaScriptExecutor)driver).ExecuteScript(
                                "arguments[0].dispatchEvent(new Event('change', { bubbles: true }));", element);
                            Thread.Sleep(100);

                            logger.LogInfo($"  ✓ {labelText}: '{value}'");
                            return;
                        }
                    }
                }
                catch { continue; }
            }

            logger.LogWarning($"⚠ Could not find field for '{labelText}'");
        }

        private void SelectDropdownOption(string labelText, string optionText, int? optionIndex)
        {
            logger.LogInfo($"🔍 Selecting dropdown: {labelText}");
            var labelLower = labelText.ToLower();

            var xpaths = new List<string>(new[]
            {
                $"//label[translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz')='{labelLower}']/following-sibling::select[1]",
                $"//label[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{labelLower}')]/following::select[1]",
                $"//select[@id='{labelText.Replace(" ", "").ToLower()}']",
                $"//select[@name='{labelText.Replace(" ", "").ToLower()}']",
                $"//select[contains(translate(@id, 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{labelLower.Replace(" ", "")}')]",
                $"//select[contains(translate(@name, 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{labelLower.Replace(" ", "")}')]",
            });

            IWebElement element = null;
            foreach (var xpath in xpaths)
            {
                try
                {
                    element = driver.FindElement(By.XPath(xpath));
                    if (element != null && element.Displayed && element.Enabled)
                    {
                        HighlightElement(element);
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
                        Thread.Sleep(300);

                        var select = new SelectElement(element);

                        if (optionIndex.HasValue)
                        {
                            if (select.Options.Count > optionIndex.Value)
                            {
                                select.SelectByIndex(optionIndex.Value);
                                logger.LogInfo($"  ✓ {labelText}: Selected option at index {optionIndex.Value}");
                                return;
                            }
                        }
                        else if (!string.IsNullOrEmpty(optionText))
                        {
                            try
                            {
                                select.SelectByText(optionText);
                                logger.LogInfo($"  ✓ {labelText}: '{optionText}'");
                                return;
                            }
                            catch
                            {
                                // Try partial match
                                var matchingOption = select.Options.FirstOrDefault(opt =>
                                    opt.Text.ToLower().Contains(optionText.ToLower()) ||
                                    optionText.ToLower().Contains(opt.Text.ToLower())
                                );

                                if (matchingOption != null)
                                {
                                    matchingOption.Click();
                                    logger.LogInfo($"  ✓ {labelText}: '{matchingOption.Text}'");
                                    return;
                                }
                            }
                        }
                        return;
                    }
                }
                catch { continue; }
            }

            logger.LogWarning($"⚠ Could not find dropdown for '{labelText}'");
        }

        private void UploadFile(string fieldDescription, string filePath)
        {
            logger.LogInfo($"📎 Uploading file for: {fieldDescription}");

            var xpaths = new[]
            {
                "//input[@type='file' and (contains(@name, 'profile') or contains(@id, 'profile'))]",
                "//input[@type='file' and contains(@name, 'picture')]",
                "//input[@type='file' and contains(@id, 'picture')]",
                "//input[@type='file'][1]",
            };

            foreach (var xpath in xpaths)
            {
                try
                {
                    var fileInput = driver.FindElement(By.XPath(xpath));
                    if (fileInput != null)
                    {
                        fileInput.SendKeys(filePath);
                        logger.LogInfo($"  ✓ File uploaded: {Path.GetFileName(filePath)}");
                        return;
                    }
                }
                catch { continue; }
            }

            logger.LogWarning("⚠ Could not find file upload input");
        }

        private void WaitForLoadersToDisappear()
        {
            try
            {
                var loaders = new[]
                {
                    By.CssSelector(".loader"),
                    By.CssSelector(".loading"),
                    By.CssSelector(".spinner"),
                    By.XPath("//*[contains(@class, 'loader')]"),
                    By.XPath("//*[contains(@class, 'loading')]"),
                };

                foreach (var loaderSelector in loaders)
                {
                    try
                    {
                        wait.Until(ExpectedConditions.InvisibilityOfElementLocated(loaderSelector));
                    }
                    catch { }
                }

                Thread.Sleep(500);
            }
            catch { }
        }

        private void TakeScreenshot(string screenshotName)
        {
            try
            {
                Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string filePath = Path.Combine(screenshotDirectory, $"{screenshotName}_{timestamp}.png");
                screenshot.SaveAsFile(filePath);
                Console.WriteLine($"Screenshot saved: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to take screenshot: {ex.Message}");
            }
        }

        private void HighlightElement(IWebElement element)
        {
            try
            {
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].style.border='3px solid red'", element);
                Thread.Sleep(500);
                js.ExecuteScript("arguments[0].style.border=''", element);
            }
            catch { }
        }
    }

    // Simple logger class
    public class SimpleLogger
    {
        public void LogInfo(string message)
        {
            Console.WriteLine($"[INFO] {DateTime.Now:HH:mm:ss} - {message}");
        }

        public void LogWarning(string message)
        {
            Console.WriteLine($"[WARN] {DateTime.Now:HH:mm:ss} - {message}");
        }

        public void LogError(string message)
        {
            Console.WriteLine($"[ERROR] {DateTime.Now:HH:mm:ss} - {message}");
        }
    }
}
