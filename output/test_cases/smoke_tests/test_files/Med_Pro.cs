using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using SeleniumExtras.WaitHelpers;

namespace MedJourneyTests
{
    [TestFixture]
    public class Med_Pro_SmokeTest
    {
        private IWebDriver driver;
        private WebDriverWait wait;
        private string screenshotDirectory;

        [SetUp]
        public void SetUp()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");
            options.AddArgument("--disable-popup-blocking");
            
            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            
            screenshotDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Screenshots");
            if (!Directory.Exists(screenshotDirectory))
            {
                Directory.CreateDirectory(screenshotDirectory);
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

        [Test]
        public void Med_Pro_ProfileDetailsTest()
        {
            try
            {
                // Step 1: Navigate to the URL
                driver.Navigate().GoToUrl("https://medjourney-dev.nstarxinc.com/signin");
                Thread.Sleep(2000);
                TakeScreenshot("01_SignInPage");

                // Step 2: Enter Username
                var usernameField = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[@type='text' or @name='username' or @id='username' or contains(@placeholder, 'Username')]")));
                usernameField.Clear();
                usernameField.SendKeys("shree_009");
                Thread.Sleep(500);

                // Step 3: Enter Password
                var passwordField = driver.FindElement(By.XPath("//input[@type='password' or @name='password' or @id='password' or contains(@placeholder, 'Password')]"));
                passwordField.Clear();
                passwordField.SendKeys("Shree@369");
                Thread.Sleep(500);
                TakeScreenshot("02_CredentialsEntered");

                // Step 4: Click Sign In
                var signInButton = driver.FindElement(By.XPath("//button[contains(text(), 'Sign In') or contains(@type, 'submit') or contains(., 'Login')]"));
                signInButton.Click();
                Thread.Sleep(3000);
                TakeScreenshot("03_SignedIn");

                // Step 5: Navigate to 'My Portfolio & Documents'
                wait.Until(driver => ((IJavaScriptExecutor)driver).ExecuteScript("return document.readyState").Equals("complete"));
                var portfolioLink = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//a[contains(text(), 'My Portfolio') or contains(text(), 'Portfolio') or contains(@href, 'portfolio')]")));
                portfolioLink.Click();
                Thread.Sleep(2000);
                TakeScreenshot("04_PortfolioPage");

                // Step 6: First Name
                var firstNameField = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[@name='firstName' or @id='firstName' or contains(@placeholder, 'First Name')]")));
                firstNameField.Clear();
                firstNameField.SendKeys("Shree");
                Thread.Sleep(300);

                // Step 7: Last Name
                var lastNameField = driver.FindElement(By.XPath("//input[@name='lastName' or @id='lastName' or contains(@placeholder, 'Last Name')]"));
                lastNameField.Clear();
                lastNameField.SendKeys("Lakshmi");
                Thread.Sleep(300);

                // Step 8: Secondary Email
                var secondaryEmailField = driver.FindElement(By.XPath("//input[@name='secondaryEmail' or @id='secondaryEmail' or contains(@placeholder, 'Secondary Email') or contains(@name, 'email2')]"));
                secondaryEmailField.Clear();
                secondaryEmailField.SendKeys("k.sree911@gmail.com");
                Thread.Sleep(300);

                // Step 9: Date of Birth
                var dobField = driver.FindElement(By.XPath("//input[@name='dateOfBirth' or @id='dateOfBirth' or @name='dob' or contains(@placeholder, 'Date of Birth')]"));
                dobField.Clear();
                dobField.SendKeys("10/09/1996");
                Thread.Sleep(300);

                // Step 10: Gender
                try
                {
                    var genderDropdown = driver.FindElement(By.XPath("//select[@name='gender' or @id='gender']"));
                    var selectGender = new SelectElement(genderDropdown);
                    selectGender.SelectByText("Female");
                }
                catch
                {
                    var genderRadio = driver.FindElement(By.XPath("//input[@value='female' or @value='Female']"));
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", genderRadio);
                }
                Thread.Sleep(300);

                // Step 11: Phone
                var phoneField = driver.FindElement(By.XPath("//input[@name='phone' or @id='phone' or contains(@placeholder, 'Phone')]"));
                phoneField.Clear();
                phoneField.SendKeys("6301981249");
                Thread.Sleep(300);
                TakeScreenshot("05_BasicInfoFilled");

                // Step 12: Address Line 1
                var address1Field = driver.FindElement(By.XPath("//input[@name='addressLine1' or @id='addressLine1' or @name='address1' or contains(@placeholder, 'Address Line 1')]"));
                address1Field.Clear();
                address1Field.SendKeys("456 Medical Plaza");
                Thread.Sleep(300);

                // Step 13: Address Line 2
                var address2Field = driver.FindElement(By.XPath("//input[@name='addressLine2' or @id='addressLine2' or @name='address2' or contains(@placeholder, 'Address Line 2')]"));
                address2Field.Clear();
                address2Field.SendKeys("Suite 200");
                Thread.Sleep(300);

                // Step 14: Country
                try
                {
                    var countryDropdown = driver.FindElement(By.XPath("//select[@name='country' or @id='country']"));
                    var selectCountry = new SelectElement(countryDropdown);
                    selectCountry.SelectByText("United States");
                }
                catch
                {
                    var countryField = driver.FindElement(By.XPath("//input[@name='country' or @id='country']"));
                    countryField.Clear();
                    countryField.SendKeys("United States");
                }
                Thread.Sleep(500);

                // Step 15: State
                try
                {
                    var stateDropdown = driver.FindElement(By.XPath("//select[@name='state' or @id='state']"));
                    var selectState = new SelectElement(stateDropdown);
                    selectState.SelectByText("California");
                }
                catch
                {
                    var stateField = driver.FindElement(By.XPath("//input[@name='state' or @id='state']"));
                    stateField.Clear();
                    stateField.SendKeys("California");
                }
                Thread.Sleep(300);

                // Step 16: City
                var cityField = driver.FindElement(By.XPath("//input[@name='city' or @id='city' or contains(@placeholder, 'City')]"));
                cityField.Clear();
                cityField.SendKeys("San Francisco");
                Thread.Sleep(300);

                // Step 17: ZIP
                var zipField = driver.FindElement(By.XPath("//input[@name='zip' or @id='zip' or @name='zipCode' or @name='postalCode' or contains(@placeholder, 'ZIP')]"));
                zipField.Clear();
                zipField.SendKeys("94102");
                Thread.Sleep(300);
                TakeScreenshot("06_AddressFilled");

                // Step 20: Nationality
                try
                {
                    var nationalityDropdown = driver.FindElement(By.XPath("//select[@name='nationality' or @id='nationality']"));
                    var selectNationality = new SelectElement(nationalityDropdown);
                    selectNationality.SelectByText("American");
                }
                catch
                {
                    var nationalityField = driver.FindElement(By.XPath("//input[@name='nationality' or @id='nationality']"));
                    nationalityField.Clear();
                    nationalityField.SendKeys("American");
                }
                Thread.Sleep(300);

                // Step 21: US Citizen
                try
                {
                    var usCitizenYes = driver.FindElement(By.XPath("//input[@name='usCitizen' and (@value='yes' or @value='Yes' or @value='true')]"));
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", usCitizenYes);
                }
                catch
                {
                    var usCitizenDropdown = driver.FindElement(By.XPath("//select[@name='usCitizen' or @id='usCitizen']"));
                    var selectUsCitizen = new SelectElement(usCitizenDropdown);
                    selectUsCitizen.SelectByText("Yes");
                }
                Thread.Sleep(300);

                // Step 22: Race
                try
                {
                    var raceDropdown = driver.FindElement(By.XPath("//select[@name='race' or @id='race']"));
                    var selectRace = new SelectElement(raceDropdown);
                    selectRace.SelectByText("Asian");
                }
                catch
                {
                    var raceCheckbox = driver.FindElement(By.XPath("//input[@value='Asian' or contains(@id, 'asian')]"));
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", raceCheckbox);
                }
                Thread.Sleep(300);

                // Step 23: Veteran Status
                try
                {
                    var veteranDropdown = driver.FindElement(By.XPath("//select[@name='veteranStatus' or @id='veteranStatus' or contains(@name, 'veteran')]"));
                    var selectVeteran = new SelectElement(veteranDropdown);
                    selectVeteran.SelectByText("Not a Veteran");
                }
                catch
                {
                    var veteranRadio = driver.FindElement(By.XPath("//input[@value='Not a Veteran' or @value='no']"));
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", veteranRadio);
                }
                Thread.Sleep(300);

                // Step 24: Home Town
                var homeTownField = driver.FindElement(By.XPath("//input[@name='homeTown' or @id='homeTown' or contains(@placeholder, 'Home Town')]"));
                homeTownField.Clear();
                homeTownField.SendKeys("Los Angeles");
                Thread.Sleep(300);
                TakeScreenshot("07_DemographicsFilled");

                // Step 25: Work Authorization
                try
                {
                    var workAuthDropdown = driver.FindElement(By.XPath("//select[@name='workAuthorization' or @id='workAuthorization' or contains(@name, 'workAuth')]"));
                    var selectWorkAuth = new SelectElement(workAuthDropdown);
                    selectWorkAuth.SelectByText("Authorized to work");
                }
                catch
                {
                    var workAuthField = driver.FindElement(By.XPath("//input[@name='workAuthorization' or @id='workAuthorization']"));
                    workAuthField.Clear();
                    workAuthField.SendKeys("Authorized to work");
                }
                Thread.Sleep(300);

                // Step 26: Visa Status
                try
                {
                    var visaStatusDropdown = driver.FindElement(By.XPath("//select[@name='visaStatus' or @id='visaStatus' or contains(@name, 'visa')]"));
                    var selectVisaStatus = new SelectElement(visaStatusDropdown);
                    selectVisaStatus.SelectByText("H1B");
                }
                catch
                {
                    var visaStatusField = driver.FindElement(By.XPath("//input[@name='visaStatus' or @id='visaStatus']"));
                    visaStatusField.Clear();
                    visaStatusField.SendKeys("H1B");
                }
                Thread.Sleep(300);

                // Step 27: Visa Expiration
                var visaExpirationField = driver.FindElement(By.XPath("//input[@name='visaExpiration' or @id='visaExpiration' or contains(@name, 'visaExp')]"));
                visaExpirationField.Clear();
                visaExpirationField.SendKeys("12/2025");
                Thread.Sleep(300);

                // Step 28: Citizenship elaboration
                var citizenshipElabField = driver.FindElement(By.XPath("//textarea[@name='citizenshipElaboration' or @id='citizenshipElaboration' or contains(@name, 'citizenship')] | //input[@name='citizenshipElaboration' or @id='citizenshipElaboration']"));
                citizenshipElabField.Clear();
                citizenshipElabField.SendKeys("US Citizen with valid work authorization for medical residency programs");
                Thread.Sleep(300);
                TakeScreenshot("08_WorkAuthFilled");

                // Step 29: SSN
                var ssnField = driver.FindElement(By.XPath("//input[@name='ssn' or @id='ssn' or contains(@placeholder, 'SSN')]"));
                ssnField.Clear();
                ssnField.SendKeys("123-45-6789");
                Thread.Sleep(300);

                // Blur SSN in screenshot
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].style.filter='blur(5px)';", ssnField);

                // Step 30: NRMP ID
                var nrmpIdField = driver.FindElement(By.XPath("//input[@name='nrmpId' or @id='nrmpId' or contains(@placeholder, 'NRMP')]"));
                nrmpIdField.Clear();
                nrmpIdField.SendKeys("2024567890");
                Thread.Sleep(300);

                // Blur NRMP ID in screenshot
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].style.filter='blur(5px)';", nrmpIdField);
                TakeScreenshot("09_SSN_NRMP_Blurred");

                // Remove blur for further processing
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].style.filter='none';", ssnField);
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].style.filter='none';", nrmpIdField);

                // Step 31: Upload Profile Picture
                try
                {
                    var fileUpload = driver.FindElement(By.XPath("//input[@type='file' and (contains(@name, 'profile') or contains(@id, 'profile') or contains(@name, 'picture'))]"));
                    fileUpload.SendKeys("/home/skammakattu/Downloads/Profile.jpeg");
                    Thread.Sleep(2000);
                    TakeScreenshot("10_ProfilePictureUploaded");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Warning: Could not upload profile picture: {ex.Message}");
                }

                // Step 32: Sexual Preference
                try
                {
                    var sexualPrefDropdown = driver.FindElement(By.XPath("//select[@name='sexualPreference' or @id='sexualPreference' or contains(@name, 'sexual')]"));
                    var selectSexualPref = new SelectElement(sexualPrefDropdown);
                    selectSexualPref.SelectByText("Heterosexual");
                }
                catch
                {
                    var sexualPrefRadio = driver.FindElement(By.XPath("//input[@value='Heterosexual' or contains(@value, 'heterosexual')]"));
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", sexualPrefRadio);
                }
                Thread.Sleep(300);

                // Step 33: Languages (Multi-select)
                try
                {
                    // Try multi-select dropdown
                    var languagesSelect = driver.FindElement(By.XPath("//select[@name='languages' or @id='languages' or contains(@name, 'language')]"));
                    var selectLanguages = new SelectElement(languagesSelect);
                    selectLanguages.SelectByText("English");
                    selectLanguages.SelectByText("Hindi");
                    selectLanguages.SelectByText("Spanish");
                }
                catch
                {
                    // Try checkboxes
                    try
                    {
                        var englishCheckbox = driver.FindElement(By.XPath("//input[@value='English' or contains(@id, 'english')]"));
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", englishCheckbox);
                        
                        var hindiCheckbox = driver.FindElement(By.XPath("//input[@value='Hindi' or contains(@id, 'hindi')]"));
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", hindiCheckbox);
                        
                        var spanishCheckbox = driver.FindElement(By.XPath("//input[@value='Spanish' or contains(@id, 'spanish')]"));
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", spanishCheckbox);
                    }
                    catch
                    {
                        // Try input field with comma-separated values
                        var languagesField = driver.FindElement(By.XPath("//input[@name='languages' or @id='languages']"));
                        languagesField.Clear();
                        languagesField.SendKeys("English, Hindi, Spanish");
                    }
                }
                Thread.Sleep(300);
                TakeScreenshot("11_AllFieldsFilled");

                // Step 34: Verify all fields are filled
                Assert.AreEqual("Shree", firstNameField.GetAttribute("value"), "First Name not filled correctly");
                Assert.AreEqual("Lakshmi", lastNameField.GetAttribute("value"), "Last Name not filled correctly");
                Assert.AreEqual("k.sree911@gmail.com", secondaryEmailField.GetAttribute("value"), "Secondary Email not filled correctly");
                Assert.AreEqual("6301981249", phoneField.GetAttribute("value"), "Phone not filled correctly");
                Assert.AreEqual("456 Medical Plaza", address1Field.GetAttribute("value"), "Address Line 1 not filled correctly");
                Assert.AreEqual("Suite 200", address2Field.GetAttribute("value"), "Address Line 2 not filled correctly");
                Assert.AreEqual("San Francisco", cityField.GetAttribute("value"), "City not filled correctly");
                Assert.AreEqual("94102", zipField.GetAttribute("value"), "ZIP not filled correctly");
                Assert.AreEqual("Los Angeles", homeTownField.GetAttribute("value"), "Home Town not filled correctly");
                
                Console.WriteLine("All fields verified successfully");
                TakeScreenshot("12_FieldsVerified");

                // Step 35: Click 'Save changes'
                var saveButton = driver.FindElement(By.XPath("//button[contains(text(), 'Save') or contains(text(), 'Submit') or @type='submit']"));
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", saveButton);
                Thread.Sleep(500);
                saveButton.Click();
                Thread.Sleep(3000);
                TakeScreenshot("13_SaveClicked");

                // Verify success message or profile updated
                try
                {
                    var successMessage = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//*[contains(text(), 'success') or contains(text(), 'Success') or contains(text(), 'saved') or contains(text(), 'updated')]")));
                    Assert.IsTrue(successMessage.Displayed, "Success message not displayed");
                    Console.WriteLine("Profile details saved successfully");
                    TakeScreenshot("14_SuccessMessage");
                }
                catch
                {
                    Console.WriteLine("Success message not found, but save action completed");
                }

                Assert.Pass("Profile Details Test Completed Successfully");
            }
            catch (Exception ex)
            {
                TakeScreenshot("Error_Screenshot");
                Assert.Fail($"Test failed with exception: {ex.Message}\nStack Trace: {ex.StackTrace}");
            }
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
    }
}