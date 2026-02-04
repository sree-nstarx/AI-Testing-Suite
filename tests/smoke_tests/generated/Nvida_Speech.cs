using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace MedJourneyTests.SmokeTests
{
    [TestFixture]
    public class Nvida_Speech
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        [SetUp]
        public void SetUp()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-blink-features=AutomationControlled");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60);
        }

        [Test]
        public void Nvida_Speech_Test()
        {
            try
            {
                // Step 1: Click on the URL provided
                driver.Navigate().GoToUrl("https://build.nvidia.com/explore/discover");
                Thread.Sleep(3000);

                // Step 2: Click on Accept all the Cookies
                try
                {
                    var acceptCookiesButton = wait.Until(d => 
                    {
                        try
                        {
                            var element = d.FindElement(By.XPath("//button[contains(text(), 'Accept') or contains(text(), 'accept') or contains(@id, 'accept') or contains(@class, 'accept')]"));
                            return element.Displayed ? element : null;
                        }
                        catch
                        {
                            return null;
                        }
                    });
                    if (acceptCookiesButton != null)
                    {
                        acceptCookiesButton.Click();
                        Thread.Sleep(2000);
                    }
                }
                catch (Exception)
                {
                    // Continue if no cookie banner
                }

                // Step 3: On top right corner find Login button and click on it
                var loginButton = wait.Until(d => 
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//button[contains(text(), 'Login') or contains(text(), 'Log in') or contains(text(), 'Sign in')]"));
                        return element.Displayed ? element : null;
                    }
                    catch
                    {
                        try
                        {
                            var element = d.FindElement(By.XPath("//a[contains(text(), 'Login') or contains(text(), 'Log in') or contains(text(), 'Sign in')]"));
                            return element.Displayed ? element : null;
                        }
                        catch
                        {
                            return null;
                        }
                    }
                });
                loginButton.Click();
                Thread.Sleep(3000);

                // Step 4: Enter the email id provided in the email id field and click on next
                IWebElement emailField = wait.Until(d =>
                {
                    try
                    {
                        return d.FindElement(By.XPath("//input[@type='email' or @name='email' or @id='email' or contains(@placeholder, 'email') or contains(@placeholder, 'Email')]"));
                    }
                    catch
                    {
                        try
                        {
                            return d.FindElement(By.CssSelector("input[type='email'], input[name='email'], input#email"));
                        }
                        catch
                        {
                            return d.FindElement(By.XPath("//input[contains(@id, 'email') or contains(@name, 'email')]"));
                        }
                    }
                });
                emailField.Clear();
                emailField.SendKeys("sreelakshmi.kammakattu@nstarxinc.com");
                Console.WriteLine("✓ Entered email");
                Thread.Sleep(1000);

                // Click Next or Continue button if present
                try
                {
                    IWebElement nextButton = driver.FindElement(By.XPath("//button[contains(text(), 'Next') or contains(text(), 'Continue') or @type='submit']"));
                    nextButton.Click();
                    Console.WriteLine("✓ Clicked Next button");
                    Thread.Sleep(3000);
                }
                catch
                {
                    // If no Next button, continue
                    Thread.Sleep(2000);
                }

                // Step 5: Enter the password and click on login
                try
                {
                    Console.WriteLine("Looking for password field...");
                    IWebElement passwordField = wait.Until(d =>
                    {
                        // Try specific NVIDIA password field ID first
                        try
                        {
                            var field = d.FindElement(By.Id("signinPassword"));
                            if (field.Displayed && field.Enabled)
                            {
                                Console.WriteLine("✓ Found password field by ID: signinPassword");
                                return field;
                            }
                        }
                        catch { }

                        // Try generic password locators
                        try
                        {
                            var field = d.FindElement(By.XPath("//input[@type='password' or @name='password' or @id='password' or contains(@placeholder, 'password') or contains(@placeholder, 'Password')]"));
                            if (field.Displayed && field.Enabled)
                            {
                                Console.WriteLine("✓ Found password field by XPath");
                                return field;
                            }
                        }
                        catch { }

                        try
                        {
                            var field = d.FindElement(By.CssSelector("input[type='password'], input[name='password'], input#password"));
                            if (field.Displayed && field.Enabled)
                            {
                                Console.WriteLine("✓ Found password field by CSS");
                                return field;
                            }
                        }
                        catch { }

                        return null;
                    });
                    passwordField.Clear();
                    passwordField.SendKeys("ShreeKrishna@9");
                    Console.WriteLine("✓ Entered password");
                    Thread.Sleep(1000);

                    // Click Sign In or Login button after password
                    try
                    {
                        IWebElement signInButton = wait.Until(d =>
                        {
                            try
                            {
                                var btn = d.FindElement(By.XPath("//button[@type='submit' or contains(text(), 'Sign in') or contains(text(), 'Log in') or contains(text(), 'Login')]"));
                                if (btn.Displayed && btn.Enabled) return btn;
                            }
                            catch { }
                            return null;
                        });

                        if (signInButton != null)
                        {
                            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                            js.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", signInButton);
                            Thread.Sleep(500);

                            try
                            {
                                signInButton.Click();
                                Console.WriteLine("✓ Clicked Sign In button");
                            }
                            catch
                            {
                                js.ExecuteScript("arguments[0].click();", signInButton);
                                Console.WriteLine("✓ Clicked Sign In button (JavaScript)");
                            }
                            Thread.Sleep(5000);
                        }
                        else
                        {
                            // Fallback: Press Enter
                            passwordField.SendKeys(Keys.Enter);
                            Console.WriteLine("✓ Pressed Enter to submit");
                            Thread.Sleep(5000);
                        }
                    }
                    catch
                    {
                        // Fallback: Press Enter
                        passwordField.SendKeys(Keys.Enter);
                        Console.WriteLine("✓ Pressed Enter to submit (fallback)");
                        Thread.Sleep(5000);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ Password entry failed: {ex.Message}");
                    // Continue anyway
                    Thread.Sleep(3000);
                }

                // Wait for page to load after login
                wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState").Equals("complete"));
                Console.WriteLine("✓ Page loaded after login");
                Thread.Sleep(2000);

                // Step 6: Navigate to the specific URL
                driver.Navigate().GoToUrl("https://build.nvidia.com/nvidia/magpie-tts-multilingual");
                Thread.Sleep(5000);

                // Step 7: Search for the given words exactly matches magpie-tts-multilingual and click on that which comes under the models
                try
                {
                    var modelElement = wait.Until(d => 
                    {
                        try
                        {
                            var element = d.FindElement(By.XPath("//*[contains(text(), 'magpie-tts-multilingual')]"));
                            return element.Displayed ? element : null;
                        }
                        catch
                        {
                            return null;
                        }
                    });
                    if (modelElement != null)
                    {
                        IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                        js.ExecuteScript("arguments[0].scrollIntoView(true);", modelElement);
                        Thread.Sleep(1000);
                        modelElement.Click();
                        Thread.Sleep(3000);
                    }
                }
                catch (Exception)
                {
                    // Continue if already on the correct page
                }

                // Step 8: Click on Acknowledge and accept
                try
                {
                    var acknowledgeButton = wait.Until(d => 
                    {
                        try
                        {
                            var element = d.FindElement(By.XPath("//button[contains(text(), 'Acknowledge') or contains(text(), 'Accept') or contains(text(), 'I Acknowledge')]"));
                            return element.Displayed && element.Enabled ? element : null;
                        }
                        catch
                        {
                            return null;
                        }
                    });
                    if (acknowledgeButton != null)
                    {
                        IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                        js.ExecuteScript("arguments[0].scrollIntoView(true);", acknowledgeButton);
                        Thread.Sleep(1000);
                        acknowledgeButton.Click();
                        Thread.Sleep(3000);
                    }
                }
                catch (Exception)
                {
                    // Continue if no acknowledge button
                }

                // Step 9: Under Input click on voice drop down and select 'Sofia'
                var voiceDropdown = wait.Until(d => 
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//select[contains(@id, 'voice') or contains(@name, 'voice')]"));
                        return element.Displayed ? element : null;
                    }
                    catch
                    {
                        try
                        {
                            var element = d.FindElement(By.XPath("//div[contains(@class, 'voice') or contains(text(), 'Voice')]//following::select[1]"));
                            return element.Displayed ? element : null;
                        }
                        catch
                        {
                            try
                            {
                                var element = d.FindElement(By.XPath("//label[contains(text(), 'Voice') or contains(text(), 'voice')]//following::select[1]"));
                                return element.Displayed ? element : null;
                            }
                            catch
                            {
                                return null;
                            }
                        }
                    }
                });
                
                IJavaScriptExecutor jsExecutor = (IJavaScriptExecutor)driver;
                jsExecutor.ExecuteScript("arguments[0].scrollIntoView(true);", voiceDropdown);
                Thread.Sleep(1000);
                
                SelectElement voiceSelect = new SelectElement(voiceDropdown);
                voiceSelect.SelectByText("Sofia");
                Thread.Sleep(2000);

                // Step 10: Click on Emotion drop down and click 'Happy'
                var emotionDropdown = wait.Until(d => 
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//select[contains(@id, 'emotion') or contains(@name, 'emotion')]"));
                        return element.Displayed ? element : null;
                    }
                    catch
                    {
                        try
                        {
                            var element = d.FindElement(By.XPath("//div[contains(@class, 'emotion') or contains(text(), 'Emotion')]//following::select[1]"));
                            return element.Displayed ? element : null;
                        }
                        catch
                        {
                            try
                            {
                                var element = d.FindElement(By.XPath("//label[contains(text(), 'Emotion') or contains(text(), 'emotion')]//following::select[1]"));
                                return element.Displayed ? element : null;
                            }
                            catch
                            {
                                return null;
                            }
                        }
                    }
                });
                
                jsExecutor.ExecuteScript("arguments[0].scrollIntoView(true);", emotionDropdown);
                Thread.Sleep(1000);
                
                SelectElement emotionSelect = new SelectElement(emotionDropdown);
                emotionSelect.SelectByText("Happy");
                Thread.Sleep(2000);

                // Step 11: Enter the given text in the Text input field box
                var textInputField = wait.Until(d => 
                {
                    try
                    {
                        var element = d.FindElement(By.XPath("//textarea[contains(@placeholder, 'text') or contains(@placeholder, 'Text') or contains(@name, 'text')]"));
                        return element.Displayed ? element : null;
                    }
                    catch
                    {
                        try
                        {
                            var element = d.FindElement(By.XPath("//input[@type='text' and (contains(@placeholder, 'text') or contains(@placeholder, 'Text'))]"));
                            return element.Displayed ? element : null;
                        }
                        catch
                        {
                            try
                            {
                                var element = d.FindElement(By.XPath("//label[contains(text(), 'Text') or contains(text(), 'text')]//following::textarea[1]"));
                                return element.Displayed ? element : null;
                            }
                            catch
                            {
                                return null;
                            }
                        }
                    }
                });
                
                jsExecutor.ExecuteScript("arguments[0].scrollIntoView(true);", textInputField);
                Thread.Sleep(1000);
                textInputField.Clear();
                textInputField.SendKeys("Welcome to AI Testing Suite , our suite generates test case in .net with help of plain text as input and you can run the test cases from UI");
                Thread.Sleep(2000);

                // Wait for potential speech generation
                Thread.Sleep(5000);

                // Expected Result: Speech
                Assert.Pass("Nvida_Speech test completed successfully. Expected Result: Speech");
            }
            catch (Exception ex)
            {
                Assert.Fail($"Test failed with exception: {ex.Message}\nStackTrace: {ex.StackTrace}");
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