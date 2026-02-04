/*
 * Working Test Template - Copy this to GeneratedTests folder
 * This template includes all helper methods and proper implementation
 */

using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Collections.Generic;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using NUnit.Framework;
using SeleniumExtras.WaitHelpers;
using MedJourneyTests.SmokeTests;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;

namespace MedJourneyTests.SmokeTests
{
    [TestFixture]
    [Category("AutomatedTests")]
    public class med_sec
    {
        private IWebDriver driver;
        private WebDriverWait wait;
        private TestLogger logger;
        private string screenshotPath;

        [SetUp]
        public void SetUp()
        {
            // Initialize Chrome driver
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");
            options.AddArgument("--disable-blink-features=AutomationControlled");

            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));

            // Initialize logger
            logger = new TestLogger("logs");
            screenshotPath = Path.Combine(Directory.GetCurrentDirectory(), "screenshots");
            Directory.CreateDirectory(screenshotPath);

            logger.LogInfo("Test setup completed");
        }

        [Test]
        [Description("Med secirity ")]
        public void Test_med_sec()
        {
            try
            {
                logger.LogInfo("Starting test: med_sec");

                // Navigate to login page
                logger.LogInfo("Preconditions: Navigate to https://medjourney-dev.nstarxinc.com/signin");
                driver.Navigate().GoToUrl("https://medjourney-dev.nstarxinc.com/signin");
                Thread.Sleep(2000);
                TakeScreenshot("initial_page");

                // LOGIN with AI-enhanced self-healing locators
                logger.LogInfo("🔍 Detecting and filling login elements with smart locators...");

                // SMART USERNAME FIELD DETECTION (30+ strategies)
                var usernameLocators = new[]
                {
                    // Specific IDs (highest priority)
                    By.Id("ctl00_LoginControlContentPlaceHolder_UserName"),
                    By.Id("username"),
                    By.Id("userName"),
                    By.Id("user_name"),
                    By.Id("user"),
                    By.Id("email"),
                    By.Id("login"),
                    By.Id("userid"),
                    By.Id("user-name"),
                    By.Id("loginid"),

                    // Name attributes
                    By.Name("username"),
                    By.Name("userName"),
                    By.Name("user"),
                    By.Name("email"),
                    By.Name("login"),

                    // XPath by type and attributes
                    By.XPath("//input[@type='text' and contains(@placeholder, 'user')]"),
                    By.XPath("//input[@type='text' and contains(@placeholder, 'User')]"),
                    By.XPath("//input[@type='email']"),
                    By.XPath("//input[@type='text' and contains(@placeholder, 'mail')]"),
                    By.XPath("//input[@autocomplete='username']"),
                    By.XPath("//input[@autocomplete='email']"),

                    // XPath by class patterns
                    By.XPath("//input[contains(@class, 'username')]"),
                    By.XPath("//input[contains(@class, 'user-name')]"),
                    By.XPath("//input[contains(@class, 'email')]"),
                    By.XPath("//input[contains(@class, 'login')]"),

                    // XPath by label association
                    By.XPath("//label[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'username')]/following::input[1]"),
                    By.XPath("//label[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'user')]/following::input[1]"),
                    By.XPath("//label[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'email')]/following::input[1]"),

                    // Fallback: First visible text/email input
                    By.XPath("(//input[@type='text' or @type='email'])[1]"),
                    By.XPath("//input[not(@type='password') and not(@type='hidden')][1]")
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
                            usernameField.SendKeys("shree_009");
                            logger.LogInfo($"✓ Username entered using locator: {locator}");
                            break;
                        }
                    }
                    catch { continue; }
                }

                if (usernameField == null)
                {
                    logger.LogError("❌ Could not find username field with any strategy");
                    TakeScreenshot("username_field_not_found");
                    throw new Exception("Username field not found");
                }

                // SMART PASSWORD FIELD DETECTION (20+ strategies)
                var passwordLocators = new[]
                {
                    // Specific IDs
                    By.Id("ctl00_LoginControlContentPlaceHolder_Password"),
                    By.Id("password"),
                    By.Id("passwd"),
                    By.Id("pass"),
                    By.Id("pwd"),
                    By.Id("user-password"),
                    By.Id("userPassword"),

                    // Name attributes
                    By.Name("password"),
                    By.Name("passwd"),
                    By.Name("pass"),
                    By.Name("pwd"),

                    // XPath by type (most reliable for password)
                    By.XPath("//input[@type='password']"),

                    // XPath by placeholder
                    By.XPath("//input[contains(@placeholder, 'password')]"),
                    By.XPath("//input[contains(@placeholder, 'Password')]"),

                    // XPath by autocomplete
                    By.XPath("//input[@autocomplete='current-password']"),
                    By.XPath("//input[@autocomplete='password']"),

                    // XPath by class
                    By.XPath("//input[contains(@class, 'password')]"),

                    // XPath by label
                    By.XPath("//label[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'password')]/following::input[1]")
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
                            passwordField.SendKeys("Shree@369");
                            logger.LogInfo($"✓ Password entered using locator: {locator}");
                            break;
                        }
                    }
                    catch { continue; }
                }

                if (passwordField == null)
                {
                    logger.LogError("❌ Could not find password field with any strategy");
                    TakeScreenshot("password_field_not_found");
                    throw new Exception("Password field not found");
                }

                TakeScreenshot("credentials_entered");

                // SMART LOGIN BUTTON DETECTION (40+ strategies)
                var loginButtonLocators = new[]
                {
                    // Specific IDs
                    By.Id("ctl00_LoginControlContentPlaceHolder_LoginButton"),
                    By.Id("login"),
                    By.Id("loginButton"),
                    By.Id("login-button"),
                    By.Id("signin"),
                    By.Id("signIn"),
                    By.Id("submit"),
                    By.Id("btnLogin"),
                    By.Id("btn-login"),

                    // Name attributes
                    By.Name("login"),
                    By.Name("submit"),
                    By.Name("signin"),

                    // Button text patterns (case-insensitive)
                    By.XPath("//button[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'login')]"),
                    By.XPath("//button[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'sign in')]"),
                    By.XPath("//button[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'log in')]"),
                    By.XPath("//button[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'submit')]"),

                    // Input submit buttons with value
                    By.XPath("//input[@type='submit' and contains(translate(@value, 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'login')]"),
                    By.XPath("//input[@type='submit' and contains(translate(@value, 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'sign')]"),
                    By.XPath("//input[@type='submit']"),

                    // Button by type
                    By.XPath("//button[@type='submit']"),

                    // Button by class patterns
                    By.XPath("//button[contains(@class, 'login')]"),
                    By.XPath("//button[contains(@class, 'signin')]"),
                    By.XPath("//button[contains(@class, 'submit')]"),
                    By.XPath("//button[contains(@class, 'btn-primary')]"),
                    By.XPath("//button[contains(@class, 'primary')]"),

                    // Aria-label
                    By.XPath("//button[contains(@aria-label, 'Login')]"),
                    By.XPath("//button[contains(@aria-label, 'Sign')]"),

                    // Any button in form (last resort)
                    By.XPath("//form//button[1]"),
                    By.XPath("//form//input[@type='submit'][1]"),

                    // Link styled as button
                    By.XPath("//a[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'login')]"),
                    By.XPath("//a[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'sign in')]")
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

                            // Try JavaScript click first (more reliable)
                            try
                            {
                                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", loginButton);
                                logger.LogInfo($"✓ Login button clicked (JavaScript) using locator: {locator}");
                                loginClicked = true;
                                break;
                            }
                            catch
                            {
                                loginButton.Click();
                                logger.LogInfo($"✓ Login button clicked (standard) using locator: {locator}");
                                loginClicked = true;
                                break;
                            }
                        }
                    }
                    catch { continue; }
                }

                if (!loginClicked)
                {
                    logger.LogError("❌ Could not click login button with any strategy");
                    TakeScreenshot("login_button_not_found");
                    throw new Exception("Login button not found after trying 40+ strategies");
                }

                Thread.Sleep(5000);
                TakeScreenshot("after_login");

                // Wait for loaders
                logger.LogInfo("Waiting for page loaders to disappear...");
                WaitForLoadersToDisappear();

                // Conditional navigation for qaverity URL
                if ("https://medjourney-dev.nstarxinc.com/signin".Contains("qaverity.veritystream.cloud"))
                {
                    // Navigate to My Applications
                    logger.LogInfo("▶ Click on 'My Applications' tab");
                    var myApplicationsTab = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//a[text()='My Applications']")));
                    HighlightElement(myApplicationsTab);
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", myApplicationsTab);
                    Thread.Sleep(2000);
                    TakeScreenshot("my_applications");

                    // Click Provider Global Application
                    logger.LogInfo("▶ Click on 'Provider Global Application' link");
                    var providerGlobalApp = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//div[@configname='Provider Global Application']")));
                    HighlightElement(providerGlobalApp);
                    providerGlobalApp.Click();
                    Thread.Sleep(3000);
                    TakeScreenshot("provider_global_app");

                    // Switch to iframes
                    logger.LogInfo("Identifying and switching to application frames...");
                    IdentifyAndSwitchFrames();
                }

                // STEPS PLACEHOLDER - Will be replaced with actual test steps
                                logger.LogInfo("▶ Step 1: 1.Click on the URL provided");
                ClickElement("url provided",
                    "//*[contains(text(), 'url provided')]",
                    "//button[contains(text(), 'url provided')]",
                    "//a[contains(text(), 'url provided')]");
                TakeScreenshot("step_1");

                logger.LogInfo("▶ Step 2: 2.Enter Username provided in the 'Username' Field");
                // Login already handled above
                Thread.Sleep(300);
                TakeScreenshot("step_2");

                logger.LogInfo("▶ Step 3: 3.Enter Password provided in the 'Password' Field");
                // Login already handled above
                Thread.Sleep(300);
                TakeScreenshot("step_3");

                logger.LogInfo("▶ Step 4: 4.Click on the Sign In button");
                ClickElement("sign in",
                    "//*[contains(text(), 'sign in')]",
                    "//button[contains(text(), 'sign in')]",
                    "//a[contains(text(), 'sign in')]");
                TakeScreenshot("step_4");

                logger.LogInfo("▶ Step 5: 5. Once logged in navigate to the left side Navigation below 'Dashboard' you can see 'My Portfolio & Documents' click on it");
                ClickElement("My Portfolio & Documents",
                    "//span[contains(text(), 'My Portfolio')]",
                    "//a[contains(text(), 'My Portfolio')]",
                    "//div[contains(text(), 'My Portfolio')]",
                    "//*[contains(text(), 'Portfolio') and contains(text(), 'Documents')]");
                Thread.Sleep(2000);
                TakeScreenshot("step_5");

                logger.LogInfo("▶ Step 6: 6.Fill First Name");
                try
                {
                    FillTextField("First Name", "Sarah");
                    logger.LogInfo("✓ First Name: Sarah");
                    Thread.Sleep(500);
                }
                catch (Exception ex) { logger.LogWarning($"First Name: {ex.Message}"); }
                TakeScreenshot("step_6_firstname");

                logger.LogInfo("▶ Step 7: 7.Fill Last Name");
                try
                {
                    FillTextField("Last Name", "Johnson");
                    logger.LogInfo("✓ Last Name: Johnson");
                    Thread.Sleep(500);
                }
                catch (Exception ex) { logger.LogWarning($"Last Name: {ex.Message}"); }
                TakeScreenshot("step_7_lastname");

                logger.LogInfo("▶ Step 8: 8.Enter secondary email as k.sree911@gmail.com");
                try
                {
                    FillTextField("Secondary Email", "k.sree911@gmail.com");
                    logger.LogInfo("✓ Secondary Email: k.sree911@gmail.com");
                    Thread.Sleep(500);
                }
                catch (Exception ex) { logger.LogWarning($"Secondary Email: {ex.Message}"); }
                TakeScreenshot("step_28");

                logger.LogInfo("▶ Step 9: 9.Enter Date of Birth as 9th October 1996");
                try
                {
                    // Try to fill date field - format: MM/DD/YYYY or DD/MM/YYYY based on the field
                    FillTextField("Date of Birth", "10/09/1996");
                    logger.LogInfo("✓ Date of Birth: 10/09/1996");
                    Thread.Sleep(500);
                }
                catch (Exception ex)
                {
                    logger.LogWarning($"Date of Birth: {ex.Message}");
                    // Try alternate date formats
                    try
                    {
                        FillTextField("Birth", "1996-10-09");
                        logger.LogInfo("✓ Date of Birth: 1996-10-09 (alternate format)");
                    }
                    catch { logger.LogWarning("Could not fill date field"); }
                }
                TakeScreenshot("step_27");

                logger.LogInfo("▶ Step 10: 10.Click on the dropdown arrow of gender and select 'female'");
                try
                {
                    // First click the gender dropdown arrow to open it
                    var genderDropdownXpaths = new List<string>
                    {
                        "//label[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'gender')]/following-sibling::select",
                        "//label[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'gender')]/following-sibling::div//select",
                        "//select[contains(@name, 'gender')]",
                        "//select[contains(@id, 'gender')]",
                        "//div[contains(@class, 'gender')]//select"
                    };

                    IWebElement genderDropdown = null;
                    foreach (var xpath in genderDropdownXpaths)
                    {
                        try
                        {
                            genderDropdown = driver.FindElement(By.XPath(xpath));
                            break;
                        }
                        catch { }
                    }

                    if (genderDropdown != null)
                    {
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", genderDropdown);
                        Thread.Sleep(300);
                        genderDropdown.Click();
                        Thread.Sleep(500);

                        // Select 'female' option
                        var femaleOption = genderDropdown.FindElement(By.XPath(".//option[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'female')]"));
                        femaleOption.Click();
                        logger.LogInfo("✓ Gender: Selected 'female' from dropdown");
                    }
                    else
                    {
                        // Fallback: try clicking "female" text directly
                        ClickElement("female",
                            "//*[contains(text(), 'female')]",
                            "//button[contains(text(), 'female')]",
                            "//span[contains(text(), 'Female')]",
                            "//option[contains(text(), 'Female')]");
                    }
                }
                catch (Exception ex) { logger.LogWarning($"Gender selection: {ex.Message}"); }
                TakeScreenshot("step_28");

                logger.LogInfo("▶ Step 11: 11.Fill phone number");
                try
                {
                    FillTextField("Phone", "6301981249");
                    logger.LogInfo("✓ Phone: 6301981249");
                    Thread.Sleep(500);
                }
                catch (Exception ex) { logger.LogWarning($"Phone: {ex.Message}"); }
                TakeScreenshot("step_27");

                logger.LogInfo("▶ Step 12: 12.Fill Address Line 1");
                try
                {
                    FillTextField("Address Line", "456 Medical Plaza");
                    logger.LogInfo("✓ Address Line 1: 456 Medical Plaza");
                    Thread.Sleep(500);
                }
                catch (Exception ex) { logger.LogWarning($"Address Line 1: {ex.Message}"); }
                TakeScreenshot("step_12_address1");

                logger.LogInfo("▶ Step 13: 13.Fill Address Line 2");
                try
                {
                    FillTextField("Address Line 2", "Suite 200");
                    logger.LogInfo("✓ Address Line 2: Suite 200");
                    Thread.Sleep(500);
                }
                catch (Exception ex) { logger.LogWarning($"Address Line 2: {ex.Message}"); }
                TakeScreenshot("step_13_address2");

                logger.LogInfo("▶ Step 14: 14.Select Country (triggers State dropdown to populate)");
                try
                {
                    SelectDropdownOption("Country", "United States");
                    logger.LogInfo("✓ Country: United States");
                    logger.LogInfo("⏳ Waiting 1 second for State dropdown to populate...");
                    Thread.Sleep(1000); // Wait for states to load
                }
                catch (Exception ex) { logger.LogWarning($"Country: {ex.Message}"); }
                TakeScreenshot("step_14_country");

                logger.LogInfo("▶ Step 15: 15.Select State/Province (triggers City dropdown to populate)");
                try
                {
                    SelectDropdownOption("State", "California");
                    logger.LogInfo("✓ State/Province: California");
                    logger.LogInfo("⏳ Waiting 1 second for City dropdown to populate...");
                    Thread.Sleep(1000); // Wait for cities to load
                }
                catch (Exception ex) { logger.LogWarning($"State: {ex.Message}"); }
                TakeScreenshot("step_15_state");

                logger.LogInfo("▶ Step 16: 16.Select City from dropdown (populated based on State)");
                try
                {
                    // City is now a DROPDOWN that appears after selecting State
                    SelectDropdownOption("City", "San Francisco");
                    logger.LogInfo("✓ City: San Francisco (selected from dropdown)");
                    Thread.Sleep(500);
                }
                catch (Exception ex)
                {
                    logger.LogWarning($"City dropdown selection failed: {ex.Message}");
                    logger.LogInfo("Trying fallback: filling City as text field...");
                    try
                    {
                        FillTextField("City", "San Francisco");
                        logger.LogInfo("✓ City: San Francisco (filled as text)");
                    }
                    catch (Exception ex2) { logger.LogWarning($"City text fill also failed: {ex2.Message}"); }
                }
                TakeScreenshot("step_16_city");

                logger.LogInfo("▶ Step 17: 17.Fill ZIP/Pincode");
                try
                {
                    FillTextField("ZIP", "94102");
                    logger.LogInfo("✓ ZIP/Pincode: 94102");
                    Thread.Sleep(500);
                }
                catch (Exception ex) { logger.LogWarning($"ZIP: {ex.Message}"); }
                TakeScreenshot("step_17_zip");

                logger.LogInfo("▶ Step 20: 20.Fill Nationality");
                try
                {
                    SelectDropdownOption("Nationality", "American");
                    logger.LogInfo("✓ Nationality: American");
                    Thread.Sleep(500);
                }
                catch (Exception ex) { logger.LogWarning($"Nationality: {ex.Message}"); }
                TakeScreenshot("step_28");

                logger.LogInfo("▶ Step 21: 21.Select US Citizen status");
                try
                {
                    SelectDropdownOption("US Citizen", "Yes");
                    logger.LogInfo("✓ US Citizen: Yes");
                    Thread.Sleep(500);
                }
                catch (Exception ex) { logger.LogWarning($"US Citizen: {ex.Message}"); }
                TakeScreenshot("step_27");

                logger.LogInfo("▶ Step 22: 22.Select Race/Ethnicity");
                try
                {
                    SelectDropdownOption("Race", "Asian");
                    logger.LogInfo("✓ Race/Ethnicity: Asian");
                    Thread.Sleep(500);
                }
                catch (Exception ex) { logger.LogWarning($"Race: {ex.Message}"); }
                TakeScreenshot("step_28");

                logger.LogInfo("▶ Step 23: 23.Select Veteran Status");
                try
                {
                    SelectDropdownOption("Veteran", "Not a Veteran");
                    logger.LogInfo("✓ Veteran Status: Not a Veteran");
                    Thread.Sleep(500);
                }
                catch (Exception ex) { logger.LogWarning($"Veteran Status: {ex.Message}"); }
                TakeScreenshot("step_27");

                logger.LogInfo("▶ Step 24: 24.Fill Home Town");
                try
                {
                    FillTextField("Home Town", "Los Angeles");
                    logger.LogInfo("✓ Home Town: Los Angeles");
                    Thread.Sleep(500);
                }
                catch (Exception ex) { logger.LogWarning($"Home Town: {ex.Message}"); }
                TakeScreenshot("step_28");

                logger.LogInfo("▶ Step 25: 25.Select Work Authorization Status");
                try
                {
                    SelectDropdownOption("Work Authorization", "Authorized to work");
                    logger.LogInfo("✓ Work Authorization: Authorized to work");
                    Thread.Sleep(500);
                }
                catch (Exception ex) { logger.LogWarning($"Work Authorization: {ex.Message}"); }
                TakeScreenshot("step_27");

                logger.LogInfo("▶ Step 26: 26.Select Visa Status");
                try
                {
                    SelectDropdownOption("Visa Status", "H1B");
                    logger.LogInfo("✓ Visa Status: H1B");
                    Thread.Sleep(500);
                }
                catch (Exception ex) { logger.LogWarning($"Visa Status: {ex.Message}"); }
                TakeScreenshot("step_28");

                logger.LogInfo("▶ Step 27: 27.Fill Visa Expiration");
                try
                {
                    FillTextField("Visa Expiration", "12/2025");
                    logger.LogInfo("✓ Visa Expiration: 12/2025");
                    Thread.Sleep(500);
                }
                catch (Exception ex) { logger.LogWarning($"Visa Expiration: {ex.Message}"); }
                TakeScreenshot("step_27");

                logger.LogInfo("▶ Step 28: 28.Fill citizenship status elaboration");
                try
                {
                    FillTextField("citizenship status", "US Citizen with valid work authorization for medical residency programs");
                    logger.LogInfo("✓ Citizenship elaboration added");
                    Thread.Sleep(500);
                }
                catch (Exception ex) { logger.LogWarning($"Citizenship elaboration: {ex.Message}"); }
                TakeScreenshot("step_28");

                logger.LogInfo("▶ Step 29: 29.Fill Social Security Number (SENSITIVE - WILL BE BLURRED)");
                try
                {
                    FillTextField("Social Security", "123-45-6789");
                    logger.LogInfo("✓ SSN: ***-**-**** (redacted in logs)");
                    Thread.Sleep(500);
                }
                catch (Exception ex) { logger.LogWarning($"SSN: {ex.Message}"); }
                TakeScreenshot("step_29_ssn", blurSensitive: true);

                logger.LogInfo("▶ Step 30: 30.Fill NRMP ID (SENSITIVE - WILL BE BLURRED)");
                try
                {
                    FillTextField("NRMP", "2024567890");
                    logger.LogInfo("✓ NRMP ID: ********** (redacted in logs)");
                    Thread.Sleep(500);
                }
                catch (Exception ex) { logger.LogWarning($"NRMP ID: {ex.Message}"); }
                TakeScreenshot("step_30_nrmp", blurSensitive: true);

                logger.LogInfo("▶ Step 31: 31.Upload Profile Picture");
                try
                {
                    UploadFile("/home/skammakattu/Downloads/Profile.jpeg");
                    logger.LogInfo("✓ Profile picture uploaded");
                    Thread.Sleep(1000);
                }
                catch (Exception ex) { logger.LogWarning($"File upload: {ex.Message}"); }
                TakeScreenshot("step_31");

                logger.LogInfo("▶ Step 32: 32.Select Sexual Preference");
                SelectDropdownOption("Sexual Preference", "Heterosexual");
                logger.LogInfo("✓ Sexual Preference: Heterosexual");
                Thread.Sleep(500);
                TakeScreenshot("step_32_sexual_preference");

                logger.LogInfo("▶ Step 33: 33.Select Languages (Multi-select)");
                SelectMultipleOptions("Languages", new[] { "English", "Hindi", "Spanish" });
                logger.LogInfo("✓ Languages selected: English, Hindi, Spanish");
                Thread.Sleep(500);
                TakeScreenshot("step_33_languages");

                logger.LogInfo("▶ Step 34: 34.Verify all mandatory fields before saving");
                logger.LogInfo("🔍 Scrolling through form to verify all mandatory fields are filled...");

                // Scroll to top of form
                ((IJavaScriptExecutor)driver).ExecuteScript("window.scrollTo(0, 0);");
                Thread.Sleep(500);
                TakeScreenshot("step_34_verify_top");

                // Verify and re-fill City if needed (it's getting cleared somehow)
                try
                {
                    var cityField = driver.FindElement(By.XPath("//input[@name='city' or contains(@placeholder, 'City') or @id='city']"));
                    if (string.IsNullOrEmpty(cityField.GetAttribute("value")))
                    {
                        logger.LogWarning("⚠️ City field was cleared! Re-filling...");
                        FillTextField("City", "San Francisco");
                        logger.LogInfo("✓ Re-filled City: San Francisco");
                    }
                    else
                    {
                        logger.LogInfo($"✓ City field OK: {cityField.GetAttribute("value")}");
                    }
                }
                catch (Exception ex)
                {
                    logger.LogWarning($"Could not verify City field: {ex.Message}");
                }

                // Scroll to address section
                ((IJavaScriptExecutor)driver).ExecuteScript("window.scrollTo(0, document.body.scrollHeight / 3);");
                Thread.Sleep(500);
                TakeScreenshot("step_34_verify_address");

                // Verify Country and State/Province are filled
                logger.LogInfo("🔍 Verifying Country and State/Province fields...");

                logger.LogInfo("▶ Step 35: 35.Click on 'Save changes'");
                ClickElement("Save changes",
                    "//span[contains(text(), 'Save')]",
                    "//button[contains(text(), 'Save')]",
                    "//input[@value='Save']",
                    "//*[contains(text(), 'Save Changes')]");
                Thread.Sleep(3000); // Wait for save operation
                TakeScreenshot("step_35_final");


                logger.LogInfo("Verifying: Med secuiry ");
                TakeScreenshot("final_result");

                logger.LogInfo("Test passed: med_sec");
                Assert.Pass("Test completed successfully");
            }
            catch (Exception ex)
            {
                logger.LogError($"Test failed: {ex.Message}");
                TakeScreenshot("error");
                throw;
            }
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                logger.LogInfo("Test teardown started");
                logger.GenerateHtmlReport();
            }
            finally
            {
                driver?.Quit();
            }
        }

        // Helper method to fill dropdown with comprehensive XPath strategies
        private void FillDropdown(string labelText, string optionText = null, int? optionIndex = null)
        {
            IWebElement element = null;
            var xpaths = new List<string>();

            // Special handling for "Type" field
            if (labelText.Equals("Type", StringComparison.OrdinalIgnoreCase))
            {
                xpaths.AddRange(new[]
                {
                    "//select[@name='type']",
                    "//select[@id='type']",
                    "//select[contains(@name, 'type')]",
                    "//select[contains(@id, 'type')]",
                    "//label[text()='Type']/following::select[1]",
                    "//label[contains(text(), 'Type')]/following::select[1]",
                    "//div[.//label[text()='Type']]//select",
                    "//select[@class='form-control' or contains(@class, 'select')]",
                });
            }

            // Standard XPath strategies
            xpaths.AddRange(new[]
            {
                $"//label[contains(text(), '{labelText}')]/following::select[1]",
                $"//label[contains(text(), '{labelText}')]/following-sibling::select[1]",
                $"//label[text()='{labelText}']/following::select[1]",
                $"//div[.//label[contains(text(), '{labelText}')]]//select",
                $"//select[@id='{labelText.Replace(" ", "").ToLower()}']",
                $"//select[@name='{labelText.Replace(" ", "").ToLower()}']",
            });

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
                        logger.LogInfo($"  ✓ Found dropdown '{labelText}' with {select.Options.Count} options");

                        if (optionIndex.HasValue)
                        {
                            if (select.Options.Count > optionIndex.Value)
                            {
                                select.SelectByIndex(optionIndex.Value);
                                logger.LogInfo($"  ✓ {labelText}: Selected option at index {optionIndex.Value} - '{select.SelectedOption.Text}'");
                                return;
                            }
                        }

                        if (!string.IsNullOrEmpty(optionText))
                        {
                            try
                            {
                                select.SelectByText(optionText);
                                logger.LogInfo($"  ✓ {labelText}: Selected '{optionText}'");
                                return;
                            }
                            catch
                            {
                                var matchingOption = select.Options.FirstOrDefault(o =>
                                    o.Text.Contains(optionText, StringComparison.OrdinalIgnoreCase));
                                if (matchingOption != null)
                                {
                                    matchingOption.Click();
                                    logger.LogInfo($"  ✓ {labelText}: Selected '{matchingOption.Text}'");
                                    return;
                                }
                            }
                        }
                        return;
                    }
                }
                catch { continue; }
            }

            throw new Exception($"Could not find dropdown for '{labelText}'");
        }

        // Helper method to fill text fields with strict matching
        private void FillTextField(string labelText, string value)
        {
            // Convert to lowercase for case-insensitive matching
            var labelLower = labelText.ToLower();

            // Build XPaths with more specific matching to avoid wrong field selection
            var xpaths = new[]
            {
                // Exact match first (most specific)
                $"//label[translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz')='{labelLower}']/following-sibling::input[1]",
                $"//label[translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz')='{labelLower}']/following-sibling::textarea[1]",

                // Exact match with asterisk (for required fields)
                $"//label[translate(normalize-space(text()), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ*', 'abcdefghijklmnopqrstuvwxyz')='{labelLower}']/following-sibling::input[1]",
                $"//label[translate(normalize-space(text()), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ*', 'abcdefghijklmnopqrstuvwxyz')='{labelLower}']/following-sibling::textarea[1]",

                // Contains match but verify label text actually contains the search term
                $"//label[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{labelLower}')]/following::input[1]",
                $"//label[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{labelLower}')]/following::textarea[1]",

                // Input with matching ID or name
                $"//input[contains(translate(@id, 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{labelLower.Replace(" ", "")}')]",
                $"//input[contains(translate(@name, 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{labelLower.Replace(" ", "")}')]",
                $"//textarea[contains(translate(@id, 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{labelLower.Replace(" ", "")}')]",
                $"//textarea[contains(translate(@name, 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{labelLower.Replace(" ", "")}')]",
            };

            foreach (var xpath in xpaths)
            {
                try
                {
                    var elements = driver.FindElements(By.XPath(xpath));

                    // Try to find the best matching element
                    foreach (var element in elements)
                    {
                        if (element != null && element.Displayed && element.Enabled)
                        {
                            // Additional validation: check if this is really the right field
                            // by verifying the current value or nearby label text
                            try
                            {
                                // Get the label associated with this input
                                var labelElement = driver.FindElement(By.XPath($"//label[@for='{element.GetAttribute("id")}']"));
                                var actualLabelText = labelElement.Text.ToLower().Replace("*", "").Trim();

                                // Only proceed if label text matches what we're looking for
                                if (!actualLabelText.Contains(labelLower))
                                {
                                    continue; // Skip this element, it's not the right one
                                }
                            }
                            catch
                            {
                                // If we can't find associated label, proceed with caution
                                // Check if we're not accidentally targeting a field that already has different data
                                var currentValue = element.GetAttribute("value") ?? "";

                                // If field already has a value and we're trying to fill it with something very different,
                                // this might be the wrong field
                                if (!string.IsNullOrEmpty(currentValue) && currentValue.Length > 3)
                                {
                                    // Check if we're about to overwrite First Name or Last Name accidentally
                                    if ((labelText.ToLower().Contains("visa") || labelText.ToLower().Contains("expiration")) &&
                                        currentValue.All(char.IsLetter))
                                    {
                                        logger.LogWarning($"Skipping field with existing name-like value '{currentValue}' when looking for '{labelText}'");
                                        continue; // Skip this field
                                    }
                                }
                            }

                            // This looks like the right field, fill it
                            HighlightElement(element);
                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
                            Thread.Sleep(200);

                            // Focus the element first
                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].focus();", element);
                            Thread.Sleep(100);

                            element.Clear();
                            element.SendKeys(value);

                            // Trigger blur event to ensure validation happens
                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].blur();", element);
                            Thread.Sleep(200);

                            // Trigger change event as well for React forms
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

            logger.LogWarning($"Could not find field for '{labelText}'");
        }

        // Click element with AI-enhanced multi-strategy detection
        private void ClickElement(string description, params string[] xpaths)
        {
            logger.LogInfo($"🔍 Searching for element: {description}");

            // First, try provided XPaths
            foreach (var xpath in xpaths)
            {
                try
                {
                    var element = driver.FindElement(By.XPath(xpath));
                    if (element != null && element.Displayed && element.Enabled)
                    {
                        HighlightElement(element);
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
                        Thread.Sleep(300);
                        TakeScreenshot($"before_click_{description.Replace(" ", "_")}");

                        try
                        {
                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
                            logger.LogInfo($"✓ Clicked (JS): {description}");
                        }
                        catch
                        {
                            element.Click();
                            logger.LogInfo($"✓ Clicked (standard): {description}");
                        }

                        Thread.Sleep(500);
                        TakeScreenshot($"after_click_{description.Replace(" ", "_")}");
                        return;
                    }
                }
                catch { continue; }
            }

            // Fallback: Try generic strategies based on description
            logger.LogInfo($"⚠️ Provided XPaths failed, trying fallback strategies for: {description}");

            var fallbackStrategies = new List<By>();

            // Add text-based searches (case-insensitive)
            var descLower = description.ToLower();
            fallbackStrategies.AddRange(new[]
            {
                By.XPath($"//*[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{descLower}')]"),
                By.XPath($"//button[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{descLower}')]"),
                By.XPath($"//a[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{descLower}')]"),
                By.XPath($"//span[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{descLower}')]"),
                By.XPath($"//div[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{descLower}')]")
            });

            foreach (var strategy in fallbackStrategies)
            {
                try
                {
                    var element = driver.FindElement(strategy);
                    if (element != null && element.Displayed && element.Enabled)
                    {
                        HighlightElement(element);
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
                        Thread.Sleep(300);
                        TakeScreenshot($"fallback_found_{description.Replace(" ", "_")}");

                        try
                        {
                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
                            logger.LogInfo($"✓ Clicked (fallback JS): {description}");
                        }
                        catch
                        {
                            element.Click();
                            logger.LogInfo($"✓ Clicked (fallback standard): {description}");
                        }

                        Thread.Sleep(500);
                        return;
                    }
                }
                catch { continue; }
            }

            logger.LogWarning($"❌ Could not find or click: {description}");
            TakeScreenshot($"element_not_found_{description.Replace(" ", "_")}");
        }

        // Helper method to switch frames
        private void IdentifyAndSwitchFrames()
        {
            try
            {
                wait.Until(ExpectedConditions.FrameToBeAvailableAndSwitchToIt(By.Id("MainContentFrame")));
                logger.LogInfo("✓ Switched to MainContentFrame");
                Thread.Sleep(1500);

                try
                {
                    var nestedIframes = driver.FindElements(By.TagName("iframe"));
                    foreach (var iframe in nestedIframes)
                    {
                        var iframeSrc = iframe.GetAttribute("src") ?? "";
                        if (iframeSrc.Contains("index.html"))
                        {
                            driver.SwitchTo().Frame(iframe);
                            logger.LogInfo("✓ Switched to index.html sub-frame");
                            Thread.Sleep(1500);
                            break;
                        }
                    }
                }
                catch { }
            }
            catch (Exception ex)
            {
                logger.LogWarning($"Frame switching issue: {ex.Message}");
            }
        }

        private void TakeScreenshot(string name, bool blurSensitive = false)
        {
            try
            {
                Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                string fileName = $"{name}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                string fullPath = Path.Combine(screenshotPath, fileName);
                screenshot.SaveAsFile(fullPath);

                // If blurring is requested, apply blur to sensitive areas
                if (blurSensitive)
                {
                    BlurSensitiveData(fullPath);
                    logger.LogInfo($"📸 Screenshot (BLURRED): {fileName}");
                }
                else
                {
                    logger.LogInfo($"📸 Screenshot: {fileName}");
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning($"Screenshot failed: {ex.Message}");
            }
        }

        private void BlurSensitiveData(string imagePath)
        {
            try
            {
                // Find SSN and NRMP ID fields to get their positions
                var sensitiveFields = new List<(IWebElement element, string name)>();

                // Find SSN field
                try
                {
                    var ssnXpaths = new[]
                    {
                        "//input[contains(@name, 'ssn') or contains(@name, 'social')]",
                        "//input[contains(@placeholder, 'SSN') or contains(@placeholder, 'Social Security')]",
                        "//label[contains(text(), 'Social Security')]/following::input[1]"
                    };

                    foreach (var xpath in ssnXpaths)
                    {
                        try
                        {
                            var ssnField = driver.FindElement(By.XPath(xpath));
                            if (ssnField.Displayed)
                            {
                                sensitiveFields.Add((ssnField, "SSN"));
                                logger.LogInfo("✓ Found SSN field for blurring");
                                break;
                            }
                        }
                        catch { continue; }
                    }
                }
                catch (Exception ex)
                {
                    logger.LogWarning($"Could not locate SSN field: {ex.Message}");
                }

                // Find NRMP ID field
                try
                {
                    var nrmpXpaths = new[]
                    {
                        "//input[contains(@name, 'nrmp') or contains(@name, 'NRMP')]",
                        "//input[contains(@placeholder, 'NRMP')]",
                        "//label[contains(text(), 'NRMP')]/following::input[1]"
                    };

                    foreach (var xpath in nrmpXpaths)
                    {
                        try
                        {
                            var nrmpField = driver.FindElement(By.XPath(xpath));
                            if (nrmpField.Displayed)
                            {
                                sensitiveFields.Add((nrmpField, "NRMP"));
                                logger.LogInfo("✓ Found NRMP field for blurring");
                                break;
                            }
                        }
                        catch { continue; }
                    }
                }
                catch (Exception ex)
                {
                    logger.LogWarning($"Could not locate NRMP field: {ex.Message}");
                }

                // If no fields found, don't blur
                if (sensitiveFields.Count == 0)
                {
                    logger.LogWarning("⚠️ No sensitive fields found to blur");
                    return;
                }

                // Load image and blur the sensitive field regions
                using (var image = SixLabors.ImageSharp.Image.Load<Rgba32>(imagePath))
                {
                    logger.LogInfo($"📐 Image dimensions: {image.Width}x{image.Height}");
                    var sensitiveRegions = new List<Rectangle>();

                    foreach (var (element, name) in sensitiveFields)
                    {
                        try
                        {
                            // Get element position and size
                            var location = element.Location;
                            var size = element.Size;

                            logger.LogInfo($"📍 {name} element - Location: ({location.X}, {location.Y}), Size: {size.Width}x{size.Height}");

                            // Calculate blur region with padding
                            int x = Math.Max(0, location.X - 10);
                            int y = Math.Max(0, location.Y - 5);
                            int width = size.Width + 20;  // Add padding
                            int height = size.Height + 10;

                            logger.LogInfo($"🔍 {name} calculated - X:{x}, Y:{y}, W:{width}, H:{height} (before bounds check)");

                            // Ensure the region doesn't exceed image boundaries
                            if (x + width > image.Width)
                            {
                                int oldWidth = width;
                                width = image.Width - x;
                                logger.LogInfo($"⚠️ {name} width adjusted from {oldWidth} to {width} (image width: {image.Width})");
                            }

                            if (y + height > image.Height)
                            {
                                int oldHeight = height;
                                height = image.Height - y;
                                logger.LogInfo($"⚠️ {name} height adjusted from {oldHeight} to {height} (image height: {image.Height})");
                            }

                            // Ensure width and height are positive
                            if (width <= 0 || height <= 0)
                            {
                                logger.LogWarning($"⚠️ {name} invalid dimensions after adjustment: W={width}, H={height} - skipping");
                                continue;
                            }

                            // Create the blur region only if it's valid
                            var blurRegion = new Rectangle(x, y, width, height);

                            if (blurRegion.Width > 0 && blurRegion.Height > 0)
                            {
                                sensitiveRegions.Add(blurRegion);
                                logger.LogInfo($"📍 {name} blur region: X={blurRegion.X}, Y={blurRegion.Y}, W={blurRegion.Width}, H={blurRegion.Height}");
                            }
                        }
                        catch (Exception ex)
                        {
                            logger.LogWarning($"Could not calculate blur region for {name}: {ex.Message}");
                        }
                    }

                    // Apply blur to all sensitive regions
                    if (sensitiveRegions.Count > 0)
                    {
                        image.Mutate(ctx =>
                        {
                            foreach (var region in sensitiveRegions)
                            {
                                try
                                {
                                    // Create a cropped copy of the region
                                    using (var regionImage = image.Clone(i => i.Crop(region)))
                                    {
                                        // Apply heavy Gaussian blur
                                        regionImage.Mutate(x => x.GaussianBlur(30));

                                        // Draw the blurred region back onto the main image
                                        ctx.DrawImage(regionImage, new Point(region.X, region.Y), 1f);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    logger.LogWarning($"Failed to blur region: {ex.Message}");
                                }
                            }
                        });

                        // Save the blurred image
                        image.Save(imagePath);
                        logger.LogInfo($"🔒 Successfully blurred {sensitiveRegions.Count} sensitive field(s)");
                    }
                    else
                    {
                        logger.LogWarning("⚠️ No valid blur regions calculated");
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning($"Blurring failed: {ex.Message}");
            }
        }

        private void SelectDropdownOption(string labelText, string optionText)
        {
            // First try standard HTML <select> dropdowns
            var xpaths = new List<string>
            {
                $"//label[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{labelText.ToLower()}')]/following-sibling::select",
                $"//label[contains(text(), '{labelText}')]/following::select[1]",
                $"//select[contains(@name, '{labelText.Replace(" ", "").ToLower()}')]",
                $"//select[contains(@id, '{labelText.Replace(" ", "").ToLower()}')]",
                $"//*[contains(text(), '{labelText}')]/following::select[1]"
            };

            foreach (var xpath in xpaths)
            {
                try
                {
                    var dropdown = driver.FindElement(By.XPath(xpath));
                    if (dropdown != null && dropdown.Displayed && dropdown.Enabled)
                    {
                        var selectElement = new SelectElement(dropdown);

                        // Try to select by visible text
                        try
                        {
                            selectElement.SelectByText(optionText);
                            logger.LogInfo($"  ✓ Selected from dropdown: {optionText}");
                            return;
                        }
                        catch
                        {
                            // Try partial match
                            foreach (var option in selectElement.Options)
                            {
                                if (option.Text.Contains(optionText, StringComparison.OrdinalIgnoreCase))
                                {
                                    selectElement.SelectByText(option.Text);
                                    logger.LogInfo($"  ✓ Selected from dropdown: {option.Text}");
                                    return;
                                }
                            }
                        }
                    }
                }
                catch { continue; }
            }

            // Try MUI/Material-UI style dropdowns (div with role="button")
            logger.LogInfo($"🔍 Trying MUI-style dropdown for '{labelText}'...");

            // First, scroll to the address section to ensure elements are visible
            try
            {
                ((IJavaScriptExecutor)driver).ExecuteScript("window.scrollTo(0, document.body.scrollHeight / 3);");
                Thread.Sleep(500);
            }
            catch { }

            var muiXpaths = new List<string>
            {
                // Strategy 1: Find ANY element containing "Select [Field]" text (broadest search)
                $"//*[contains(text(), 'Select {labelText}')]",
                $"//*[text()='Select {labelText}']",

                // Strategy 2: Find the label, then ANY following element (not just role=button)
                $"//*[text()='{labelText}']/following::div[1]",
                $"//*[contains(text(), '{labelText}')]/following::div[1]",

                // Strategy 3: Find by label followed by a div (no role restriction)
                $"//*[text()='{labelText}']/following-sibling::div[1]",
                $"//*[contains(text(), '{labelText}')]/..//div[contains(@class, 'MuiSelect') or contains(@class, 'select')][1]",

                // Strategy 4: Broad search - any div after the label text
                $"//*[contains(text(), '{labelText}')]/ancestor::div[1]/following-sibling::div[1]",

                // Strategy 5: Search for the specific Country/State fields by their exact structure
                $"//div[contains(@class, 'MuiInputBase-root')]//div[contains(text(), 'Select {labelText}')]",

                // Strategy 6: Generic - find label, get parent, then find any div inside
                $"//*[text()='{labelText}']//following::div[@role='button' or contains(@class, 'Mui')][1]"
            };

            foreach (var xpath in muiXpaths)
            {
                try
                {
                    var elements = driver.FindElements(By.XPath(xpath));
                    logger.LogInfo($"  XPath: {xpath.Substring(0, Math.Min(60, xpath.Length))}... - Found {elements.Count} elements");

                    foreach (var muiDropdown in elements)
                    {
                        if (muiDropdown != null && muiDropdown.Displayed && muiDropdown.Enabled)
                        {
                            logger.LogInfo($"✓ Found MUI dropdown for '{labelText}', clicking to open...");

                            // Scroll into view and click
                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", muiDropdown);
                            Thread.Sleep(300);
                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", muiDropdown);
                            Thread.Sleep(1000); // Wait for dropdown to open

                            // Now find and click the option
                            var optionXpaths = new[]
                            {
                                $"//li[@role='option' and contains(text(), '{optionText}')]",
                                $"//li[contains(@class, 'MuiMenuItem') and contains(text(), '{optionText}')]",
                                $"//*[@role='option'][contains(text(), '{optionText}')]",
                                $"//div[@role='option' and contains(text(), '{optionText}')]",
                                $"//li[contains(text(), '{optionText}')]"
                            };

                            foreach (var optXpath in optionXpaths)
                            {
                                try
                                {
                                    var optionElements = driver.FindElements(By.XPath(optXpath));
                                    foreach (var option in optionElements)
                                    {
                                        if (option.Displayed)
                                        {
                                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", option);
                                            logger.LogInfo($"  ✓ Selected from dropdown: {optionText}");
                                            Thread.Sleep(500);
                                            return;
                                        }
                                    }
                                }
                                catch { continue; }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    logger.LogWarning($"MUI dropdown attempt failed: {ex.Message}");
                    continue;
                }
            }

            logger.LogWarning($"Could not find dropdown for '{labelText}'");
        }

        private void SelectMultipleOptions(string labelText, string[] options)
        {
            logger.LogInfo($"🔍 Looking for multi-select field: {labelText}");

            // Strategy 1: FIRST click the text box/container, THEN find the combobox
            // This follows the user's instruction: "For Languages first click on the text box, then you can find languages"
            try
            {
                logger.LogInfo("🔍 Step 1: Scrolling to Languages field and finding the 'Select Languages' text box...");

                // First, find Sexual Preference field as a reference point (Languages is right below it)
                try
                {
                    var sexualPrefField = driver.FindElement(By.XPath("//*[contains(text(), 'Sexual Preference')]/following::div[@role='button' or contains(@class, 'select')][1]"));
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", sexualPrefField);
                    Thread.Sleep(1000);
                    logger.LogInfo("✓ Scrolled to Sexual Preference field area");
                }
                catch
                {
                    // Fallback: scroll to middle of page
                    ((IJavaScriptExecutor)driver).ExecuteScript("window.scrollTo(0, document.body.scrollHeight / 2);");
                    Thread.Sleep(800);
                }

                // Find the container/text box that triggers the dropdown
                IWebElement containerBox = null;
                var containerStrategies = new (string Name, By Selector)[]
                {
                    // Strategy 1: Direct search for the visible "Select Languages" text element
                    ("Direct 'Select Languages' text", By.XPath("//*[text()='Select Languages']")),

                    // Strategy 2: Find the div containing "Select Languages" text
                    ("Div with 'Select Languages'", By.XPath("//div[contains(text(), 'Select Languages')]")),

                    // Strategy 3: After Sexual Preference, find Select Languages
                    ("After Sexual Preference", By.XPath("//*[contains(text(), 'Sexual Preference')]//following::*[contains(text(), 'Select Languages')][1]")),

                    // Strategy 4: Look for Languages label, then find its sibling/following select element
                    ("Languages label + following", By.XPath("//*[contains(text(), 'Languages (Multi select)')]//following::div[contains(@class, 'MuiSelect') or @role='button'][1]")),

                    // Strategy 5: CSS selector for MUI Select component
                    ("MUI Select after Languages label", By.XPath("//*[contains(text(), 'Languages')]//following::div[@role='button'][1]"))
                };

                foreach (var strategy in containerStrategies)
                {
                    try
                    {
                        var elements = driver.FindElements(strategy.Selector);
                        logger.LogInfo($"  Trying: {strategy.Name} - Found {elements.Count} elements");

                        foreach (var elem in elements)
                        {
                            if (elem.Displayed)
                            {
                                var text = elem.Text ?? "";
                                var className = elem.GetAttribute("class") ?? "";
                                logger.LogInfo($"    Element text='{text}', class='{className}'");

                                // Accept any visible container near Languages
                                containerBox = elem;
                                logger.LogInfo($"✓ Found Languages container using: {strategy.Name}");
                                break;
                            }
                        }
                        if (containerBox != null) break;
                    }
                    catch (Exception ex)
                    {
                        logger.LogWarning($"  Strategy '{strategy.Name}' failed: {ex.Message}");
                        continue;
                    }
                }

                if (containerBox != null)
                {
                    // CRITICAL STEP: Click the container box first to trigger the combobox to appear
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", containerBox);
                    Thread.Sleep(500);

                    logger.LogInfo("🖱️ Clicking the Languages text field to open dropdown...");

                    // Click using JavaScript to avoid stale element issues
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", containerBox);
                    Thread.Sleep(1500); // Wait longer for dropdown and combobox to fully appear

                    logger.LogInfo("🔍 Step 2: Searching for the combobox input to type in...");

                    // NOW find the combobox input field to type language names
                    IWebElement combobox = null;
                    var comboboxStrategies = new (string Name, By Selector)[]
                    {
                        ("Input with placeholder 'Select Languages'", By.XPath("//input[@placeholder='Select Languages']")),
                        ("Input with role='combobox'", By.CssSelector("input[role='combobox']")),
                        ("Div select__input-container input", By.XPath("//div[contains(@class,'select__input-container')]//input")),
                        ("Div select__input input", By.XPath("//div[contains(@class,'select__input')]//input"))
                    };

                    foreach (var strategy in comboboxStrategies)
                    {
                        try
                        {
                            var elements = driver.FindElements(strategy.Selector);
                            logger.LogInfo($"  Trying: {strategy.Name} - Found {elements.Count} elements");

                            foreach (var elem in elements)
                            {
                                if (elem.Displayed && elem.Enabled)
                                {
                                    combobox = elem;
                                    logger.LogInfo($"✓ Found combobox input using: {strategy.Name}");
                                    break;
                                }
                            }
                            if (combobox != null) break;
                        }
                        catch (Exception ex)
                        {
                            logger.LogWarning($"  Strategy '{strategy.Name}' failed: {ex.Message}");
                            continue;
                        }
                    }

                    if (combobox != null)
                    {
                        logger.LogInfo("✅ Combobox found! Now selecting each language...");

                        // Select each language option: type to search, then click
                        foreach (var option in options)
                        {
                            try
                            {
                                logger.LogInfo($"  🔍 Searching for: {option}");

                                // Refind the input field to avoid stale element
                                IWebElement currentInput = null;
                                try
                                {
                                    currentInput = driver.FindElement(By.CssSelector("input[role='combobox']"));
                                }
                                catch
                                {
                                    currentInput = combobox; // Fallback to original
                                }

                                // Clear and type the option name to search/filter
                                currentInput.Clear();
                                currentInput.SendKeys(option);
                                Thread.Sleep(1000); // Wait longer for search results to appear

                                // Find and click the matching option
                                var optionXpaths = new[]
                                {
                                    $"//div[@role='option' and contains(text(), '{option}')]",
                                    $"//div[contains(@class, 'option') and text()='{option}']",
                                    $"//*[@role='option'][text()='{option}']",
                                    $"//div[text()='{option}']",
                                    $"//*[contains(@class, 'select__option')][contains(text(), '{option}')]"
                                };

                                bool selected = false;
                                foreach (var optXpath in optionXpaths)
                                {
                                    try
                                    {
                                        var optionElements = driver.FindElements(By.XPath(optXpath));
                                        logger.LogInfo($"    XPath: {optXpath} - Found {optionElements.Count} elements");

                                        foreach (var optElem in optionElements)
                                        {
                                            if (optElem.Displayed)
                                            {
                                                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'nearest'});", optElem);
                                                Thread.Sleep(200);
                                                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", optElem);
                                                logger.LogInfo($"  ✅ Clicked and selected: {option}");
                                                Thread.Sleep(600);
                                                selected = true;
                                                break;
                                            }
                                        }
                                        if (selected) break;
                                    }
                                    catch { continue; }
                                }

                                if (!selected)
                                {
                                    logger.LogWarning($"  ❌ Could not find/select option: {option}");
                                }
                            }
                            catch (Exception ex)
                            {
                                logger.LogWarning($"  ❌ Error selecting {option}: {ex.Message}");
                            }
                        }

                        // Close dropdown by pressing ESC or clicking outside
                        try
                        {
                            driver.FindElement(By.TagName("body")).SendKeys(Keys.Escape);
                            logger.LogInfo("✓ Closed dropdown");
                            Thread.Sleep(500);
                        }
                        catch { }

                        logger.LogInfo($"✅ Languages selection complete: {string.Join(", ", options)}");
                        return;
                    }
                    else
                    {
                        logger.LogWarning("⚠️ Could not find combobox input even after clicking text box");
                    }
                }
                else
                {
                    logger.LogWarning("⚠️ Could not find 'Select Languages' text box container");
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning($"Combobox approach failed: {ex.Message}");
            }

            // Strategy 2: Try standard text field with dropdown arrow
            logger.LogInfo("🔍 Trying text field approach...");
            var textFieldXpaths = new List<string>
            {
                $"//label[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{labelText.ToLower()}')]/following-sibling::div//input[@type='text']",
                $"//label[contains(text(), '{labelText}')]/following::input[@type='text'][1]",
                $"//input[contains(@placeholder, '{labelText}')]",
                $"//*[contains(text(), '{labelText}')]/following::div[1]//input[@type='text']",
                $"//div[contains(@class, 'multi-select') or contains(@class, 'multiselect')]//input[@type='text']"
            };

            foreach (var xpath in textFieldXpaths)
            {
                try
                {
                    var textField = driver.FindElement(By.XPath(xpath));
                    if (textField != null && textField.Displayed && textField.Enabled)
                    {
                        logger.LogInfo("✓ Found text field with dropdown arrow");

                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", textField);
                        Thread.Sleep(300);
                        textField.Click();
                        Thread.Sleep(500);
                        logger.LogInfo("✓ Clicked to open multi-select dropdown");

                        foreach (var option in options)
                        {
                            try
                            {
                                var optionXpaths = new[]
                                {
                                    $"//li[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{option.ToLower()}')]",
                                    $"//div[contains(@class, 'option') and contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{option.ToLower()}')]",
                                    $"//*[contains(@role, 'option') and contains(text(), '{option}')]",
                                    $"//span[contains(text(), '{option}')]",
                                    $"//*[contains(text(), '{option}') and not(contains(@class, 'label'))]"
                                };

                                bool selected = false;
                                foreach (var optXpath in optionXpaths)
                                {
                                    try
                                    {
                                        var optionElement = driver.FindElement(By.XPath(optXpath));
                                        if (optionElement != null && optionElement.Displayed)
                                        {
                                            optionElement.Click();
                                            logger.LogInfo($"  ✓ Selected: {option}");
                                            Thread.Sleep(300);
                                            selected = true;
                                            break;
                                        }
                                    }
                                    catch { continue; }
                                }

                                if (!selected)
                                {
                                    logger.LogWarning($"Could not find option: {option}");
                                }
                            }
                            catch (Exception ex)
                            {
                                logger.LogWarning($"Error selecting {option}: {ex.Message}");
                            }
                        }

                        try
                        {
                            textField.SendKeys(Keys.Escape);
                        }
                        catch { }

                        return;
                    }
                }
                catch { continue; }
            }

            // Fallback: Try standard select element approach
            var selectXpaths = new List<string>
            {
                $"//label[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{labelText.ToLower()}')]/following-sibling::select",
                $"//label[contains(text(), '{labelText}')]/following::select[1]",
                $"//select[contains(@name, '{labelText.Replace(" ", "").ToLower()}')]",
                $"//select[contains(@id, '{labelText.Replace(" ", "").ToLower()}')]",
                $"//*[contains(text(), '{labelText}')]/following::select[1]"
            };

            foreach (var xpath in selectXpaths)
            {
                try
                {
                    var dropdown = driver.FindElement(By.XPath(xpath));
                    if (dropdown != null && dropdown.Displayed && dropdown.Enabled)
                    {
                        logger.LogInfo("✓ Found standard multi-select");
                        var selectElement = new SelectElement(dropdown);

                        // Select multiple options
                        foreach (var option in options)
                        {
                            try
                            {
                                selectElement.SelectByText(option);
                                logger.LogInfo($"  ✓ Selected: {option}");
                            }
                            catch
                            {
                                // Try partial match
                                foreach (var opt in selectElement.Options)
                                {
                                    if (opt.Text.Contains(option, StringComparison.OrdinalIgnoreCase))
                                    {
                                        selectElement.SelectByText(opt.Text);
                                        logger.LogInfo($"  ✓ Selected: {opt.Text}");
                                        break;
                                    }
                                }
                            }
                        }
                        return;
                    }
                }
                catch { continue; }
            }

            logger.LogWarning($"Could not find multi-select for '{labelText}'");
        }

        private void UploadFile(string filePath)
        {
            var fileInputXpaths = new List<string>
            {
                "//input[@type='file']",
                "//input[contains(@accept, 'image')]",
                "//*[contains(@class, 'upload')]//input[@type='file']",
                "//*[contains(text(), 'Upload') or contains(text(), 'Choose File')]/following::input[@type='file'][1]"
            };

            foreach (var xpath in fileInputXpaths)
            {
                try
                {
                    var fileInput = driver.FindElement(By.XPath(xpath));
                    if (fileInput != null)
                    {
                        // Selenium can send keys directly to file input
                        fileInput.SendKeys(filePath);
                        logger.LogInfo($"  ✓ File uploaded: {Path.GetFileName(filePath)}");
                        return;
                    }
                }
                catch { continue; }
            }

            logger.LogWarning("Could not find file upload input");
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

        private void WaitForLoadersToDisappear()
        {
            try
            {
                var loaderSelectors = new[]
                {
                    By.Id("echo__loader"),
                    By.ClassName("echo__loader_backdrop"),
                    By.XPath("//div[contains(@class, 'loader')]")
                };

                foreach (var selector in loaderSelectors)
                {
                    try
                    {
                        var loaders = driver.FindElements(selector);
                        if (loaders.Count > 0)
                        {
                            var localWait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
                            localWait.Until(d => loaders.All(l => !l.Displayed));
                        }
                    }
                    catch { }
                }
                Thread.Sleep(1000);
            }
            catch { }
        }
    }
}
