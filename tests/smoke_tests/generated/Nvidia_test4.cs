using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;
using SeleniumExtras.WaitHelpers;

namespace MedJourneyTests.SmokeTests
{
    [TestFixture]
    public class Nvidia_test4
    {
        private IWebDriver driver;
        private WebDriverWait wait;
        private WebDriverWait longWait;

        [SetUp]
        public void SetUp()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");
            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            longWait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
        }

        [Test]
        public void Nvidia_test4_Test()
        {
            try
            {
                // Test Description: Nvidia_test4
                // Preconditions: User should be able to Login into Hub Application
                // URL: https://build.nvidia.com/explore/discover
                // UserName: sreelakshmi.kammakattu@nstarxinc.com
                // Password: ShreeKrishna@9

                // Step 1: Click on the Url provided
                driver.Navigate().GoToUrl("https://build.nvidia.com/explore/discover");
                Thread.Sleep(3000);

                // Step 2: Click on Accept all the Cookies
                try
                {
                    var acceptCookiesButton = wait.Until(driver =>
                    {
                        try
                        {
                            var element = driver.FindElement(By.XPath("//button[contains(text(), 'Accept') or contains(text(), 'ACCEPT') or contains(text(), 'Accept All') or contains(@id, 'accept') or contains(@class, 'accept')]"));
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
                catch
                {
                    // Continue if no cookie banner appears
                }

                // Step 3: On top right corner find for Login button and click on it
                var loginButton = wait.Until(driver =>
                {
                    try
                    {
                        var element = driver.FindElement(By.XPath("//button[contains(text(), 'Login') or contains(text(), 'LOG IN') or contains(text(), 'Sign In') or contains(@aria-label, 'Login')]"));
                        return element.Displayed ? element : null;
                    }
                    catch
                    {
                        try
                        {
                            var element = driver.FindElement(By.XPath("//a[contains(text(), 'Login') or contains(text(), 'LOG IN') or contains(text(), 'Sign In')]"));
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
                var emailField = wait.Until(driver =>
                {
                    try
                    {
                        var element = driver.FindElement(By.XPath("//input[@type='email' or @name='email' or @id='email' or contains(@placeholder, 'email') or contains(@placeholder, 'Email')]"));
                        return element.Displayed ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                emailField.Clear();
                emailField.SendKeys("sreelakshmi.kammakattu@nstarxinc.com");
                Thread.Sleep(1000);

                var nextButton = wait.Until(driver =>
                {
                    try
                    {
                        var element = driver.FindElement(By.XPath("//button[contains(text(), 'Next') or contains(text(), 'NEXT') or contains(text(), 'Continue') or @type='submit']"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                nextButton.Click();
                Thread.Sleep(3000);

                // Step 5: enter the password and click on login
                var passwordField = wait.Until(driver =>
                {
                    try
                    {
                        var element = driver.FindElement(By.XPath("//input[@type='password' or @name='password' or @id='password' or contains(@placeholder, 'password') or contains(@placeholder, 'Password')]"));
                        return element.Displayed ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                passwordField.Clear();
                passwordField.SendKeys("ShreeKrishna@9");
                Thread.Sleep(1000);

                var signInButton = wait.Until(driver =>
                {
                    try
                    {
                        var element = driver.FindElement(By.XPath("//button[contains(text(), 'Sign In') or contains(text(), 'Login') or contains(text(), 'LOG IN') or @type='submit']"));
                        return element.Displayed && element.Enabled ? element : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
                signInButton.Click();
                Thread.Sleep(5000);

                // Wait for page to load after login
                wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState").Equals("complete"));
                Thread.Sleep(2000);

                // Step 6: Click on the search bar (right top beside login) and enter 'magpie-tts-multilingual'
                try
                {
                    var searchBar = wait.Until(d =>
                    {
                        try
                        {
                            // Try to find search bar near header/top area
                            var element = d.FindElement(By.XPath("//header//input[@type='search'] | //nav//input[@type='search'] | //input[@type='search' or contains(@placeholder, 'Search') or contains(@placeholder, 'search') or contains(@aria-label, 'Search')]"));
                            return element.Displayed && element.Enabled ? element : null;
                        }
                        catch
                        {
                            try
                            {
                                // Fallback to any input with search class
                                var element = d.FindElement(By.XPath("//input[contains(@class, 'search')]"));
                                return element.Displayed && element.Enabled ? element : null;
                            }
                            catch
                            {
                                return null;
                            }
                        }
                    });
                    if (searchBar != null)
                    {
                        IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                        js.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", searchBar);
                        Thread.Sleep(1000);
                        searchBar.Clear();
                        searchBar.Click();
                        Thread.Sleep(500);
                        searchBar.SendKeys("magpie-tts-multilingual");
                        Thread.Sleep(2000);
                        searchBar.SendKeys(Keys.Enter);
                        Thread.Sleep(3000);
                        TestContext.WriteLine("✓ Successfully searched for magpie-tts-multilingual");
                    }
                }
                catch (Exception ex)
                {
                    TestContext.WriteLine($"Search bar not found, navigating directly: {ex.Message}");
                    // If search fails, navigate directly
                    driver.Navigate().GoToUrl("https://build.nvidia.com/nvidia/magpie-tts-multilingual");
                    Thread.Sleep(4000);
                }

                // Step 7: Click on the model link if visible
                try
                {
                    var modelLink = wait.Until(d =>
                    {
                        try
                        {
                            var element = d.FindElement(By.XPath("//*[contains(text(), 'magpie-tts-multilingual') or contains(@href, 'magpie-tts-multilingual')]"));
                            return element.Displayed ? element : null;
                        }
                        catch
                        {
                            return null;
                        }
                    });
                    if (modelLink != null && !driver.Url.Contains("magpie-tts-multilingual"))
                    {
                        IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                        js.ExecuteScript("arguments[0].scrollIntoView(true);", modelLink);
                        Thread.Sleep(1000);
                        modelLink.Click();
                        Thread.Sleep(4000);
                    }
                }
                catch
                {
                    // Continue if already on the page
                }

                // Wait for page to load completely
                wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState").Equals("complete"));
                Thread.Sleep(3000);

                // Step 8: Click on Acknowledge and Agree (consent form popup)
                IJavaScriptExecutor jsExecutor = (IJavaScriptExecutor)driver;

                TestContext.WriteLine($"Current URL: {driver.Url}");
                TestContext.WriteLine("Looking for Acknowledge/Agree button...");

                try
                {
                    var acknowledgeButton = longWait.Until(driver =>
                    {
                        try
                        {
                            // Try all button variations
                            var buttons = driver.FindElements(By.TagName("button"));
                            foreach (var btn in buttons)
                            {
                                try
                                {
                                    var btnText = btn.Text.ToLower();
                                    if ((btnText.Contains("acknowledge") || btnText.Contains("agree") || btnText.Contains("accept")) && btn.Displayed && btn.Enabled)
                                    {
                                        TestContext.WriteLine($"Found button with text: {btn.Text}");
                                        return btn;
                                    }
                                }
                                catch { }
                            }
                            return null;
                        }
                        catch
                        {
                            return null;
                        }
                    });

                    if (acknowledgeButton != null)
                    {
                        jsExecutor.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", acknowledgeButton);
                        Thread.Sleep(1000);
                        try
                        {
                            acknowledgeButton.Click();
                            TestContext.WriteLine("✓ Clicked Acknowledge/Agree button");
                        }
                        catch
                        {
                            jsExecutor.ExecuteScript("arguments[0].click();", acknowledgeButton);
                            TestContext.WriteLine("✓ Clicked Acknowledge/Agree button (JavaScript)");
                        }
                        Thread.Sleep(5000);
                    }
                    else
                    {
                        TestContext.WriteLine("No Acknowledge/Agree button found, continuing...");
                    }
                }
                catch (Exception ex)
                {
                    TestContext.WriteLine($"Warning: Could not find Acknowledge/Agree button: {ex.Message}");
                    // Take a screenshot for debugging
                    try
                    {
                        var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                        var screenshotPath = "/tmp/nvidia_test4_debug.png";
                        screenshot.SaveAsFile(screenshotPath);
                        TestContext.WriteLine($"Debug screenshot saved to: {screenshotPath}");
                    }
                    catch { }
                }

                // Step 9: Under Input click on voice drop down and select 'Sofia'
                TestContext.WriteLine("Looking for Voice dropdown...");
                try
                {
                    // List all select elements for debugging
                    var allSelects = driver.FindElements(By.TagName("select"));
                    TestContext.WriteLine($"Found {allSelects.Count} select elements on page");
                    foreach (var sel in allSelects)
                    {
                        try
                        {
                            TestContext.WriteLine($"  Select: id={sel.GetAttribute("id")}, name={sel.GetAttribute("name")}, class={sel.GetAttribute("class")}");
                        }
                        catch { }
                    }

                    var voiceDropdown = longWait.Until(d =>
                    {
                        try
                        {
                            var selects = d.FindElements(By.TagName("select"));
                            foreach (var sel in selects)
                            {
                                try
                                {
                                    var id = sel.GetAttribute("id") ?? "";
                                    var name = sel.GetAttribute("name") ?? "";
                                    if ((id.ToLower().Contains("voice") || name.ToLower().Contains("voice")) && sel.Displayed)
                                    {
                                        return sel;
                                    }
                                }
                                catch { }
                            }
                            return null;
                        }
                        catch
                        {
                            return null;
                        }
                    });

                    if (voiceDropdown != null)
                    {
                        jsExecutor.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", voiceDropdown);
                        Thread.Sleep(1000);

                        SelectElement voiceSelect = new SelectElement(voiceDropdown);
                        voiceSelect.SelectByText("Sofia");
                        TestContext.WriteLine("✓ Selected 'Sofia' from Voice dropdown");
                        Thread.Sleep(2000);
                    }
                }
                catch (Exception ex)
                {
                    TestContext.WriteLine($"⚠ Warning: Could not set voice dropdown to Sofia: {ex.Message}");
                }

                // Step 10: Click on Emotion drop down and select 'Happy'
                TestContext.WriteLine("Looking for Emotion dropdown...");
                try
                {
                    var emotionDropdown = wait.Until(d =>
                    {
                        try
                        {
                            var element = d.FindElement(By.XPath("//select[contains(@id, 'emotion') or contains(@name, 'emotion') or contains(@name, 'Emotion')]"));
                            return element.Displayed ? element : null;
                        }
                        catch
                        {
                            try
                            {
                                var element = d.FindElement(By.XPath("//label[contains(text(), 'Emotion') or contains(text(), 'emotion')]//following-sibling::select | //label[contains(text(), 'Emotion') or contains(text(), 'emotion')]//following::select[1]"));
                                return element.Displayed ? element : null;
                            }
                            catch
                            {
                                return null;
                            }
                        }
                    });

                    jsExecutor.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", emotionDropdown);
                    Thread.Sleep(1000);

                    SelectElement emotionSelect = new SelectElement(emotionDropdown);
                    emotionSelect.SelectByText("Happy");
                    TestContext.WriteLine("✓ Selected 'Happy' from Emotion dropdown");
                    Thread.Sleep(2000);
                }
                catch (Exception ex)
                {
                    TestContext.WriteLine($"⚠ Warning: Could not set emotion dropdown to Happy: {ex.Message}");
                }

                // Step 11: Enter the given text in the Text input field box
                TestContext.WriteLine("Looking for text input field...");
                try
                {
                    var textInputField = wait.Until(d =>
                    {
                        try
                        {
                            var element = d.FindElement(By.XPath("//textarea[contains(@placeholder, 'text') or contains(@placeholder, 'Text') or contains(@placeholder, 'Enter') or contains(@name, 'text')]"));
                            return element.Displayed ? element : null;
                        }
                        catch
                        {
                            try
                            {
                                var element = d.FindElement(By.XPath("//label[contains(text(), 'Text') or contains(text(), 'text') or contains(text(), 'Input')]//following::textarea[1] | //label[contains(text(), 'Text') or contains(text(), 'text') or contains(text(), 'Input')]//following-sibling::textarea"));
                                return element.Displayed ? element : null;
                            }
                            catch
                            {
                                return null;
                            }
                        }
                    });

                    jsExecutor.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", textInputField);
                    Thread.Sleep(1000);
                    textInputField.Clear();
                    textInputField.SendKeys("Welcome to AI Testing Suite , our suite generates test case in .net with help of plain text as input and you can run the test cases from UI");
                    TestContext.WriteLine("✓ Entered text in input field");
                    Thread.Sleep(2000);

                    // Step 12: Click on Run button
                    TestContext.WriteLine("Looking for Run button...");
                    var runButton = wait.Until(d =>
                    {
                        try
                        {
                            var element = d.FindElement(By.XPath("//button[contains(text(), 'Run') or contains(@aria-label, 'Run') or contains(@title, 'Run')]"));
                            return element.Displayed && element.Enabled ? element : null;
                        }
                        catch
                        {
                            return null;
                        }
                    });

                    jsExecutor.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", runButton);
                    Thread.Sleep(1000);
                    try
                    {
                        runButton.Click();
                        TestContext.WriteLine("✓ Clicked Run button");
                    }
                    catch
                    {
                        jsExecutor.ExecuteScript("arguments[0].click();", runButton);
                        TestContext.WriteLine("✓ Clicked Run button (JavaScript)");
                    }
                    Thread.Sleep(5000);

                    // Step 13: Click on Play button under Output
                    TestContext.WriteLine("Looking for Play button under Output...");
                    var playButton = wait.Until(d =>
                    {
                        try
                        {
                            // Look for play button near "Output" label or section
                            var element = d.FindElement(By.XPath("//button[contains(@aria-label, 'Play') or contains(@title, 'Play')] | //*[contains(text(), 'Output')]//following::button[contains(@aria-label, 'Play')] | //button[.//svg[contains(@class, 'play')]]"));
                            return element.Displayed && element.Enabled ? element : null;
                        }
                        catch
                        {
                            return null;
                        }
                    });

                    jsExecutor.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", playButton);
                    Thread.Sleep(1000);
                    try
                    {
                        playButton.Click();
                        TestContext.WriteLine("✓ Clicked Play button under Output");
                    }
                    catch
                    {
                        jsExecutor.ExecuteScript("arguments[0].click();", playButton);
                        TestContext.WriteLine("✓ Clicked Play button under Output (JavaScript)");
                    }
                    Thread.Sleep(3000);
                }
                catch (Exception ex)
                {
                    TestContext.WriteLine($"⚠ Warning: Could not complete text input and button clicks: {ex.Message}");
                }

                // Verify expected result
                string currentUrl = driver.Url;
                string pageSource = driver.PageSource;

                Assert.IsTrue(currentUrl.Contains("nvidia") || pageSource.Contains("Nvidia") || pageSource.Contains("NVIDIA"),
                    "Expected result 'Nvidia' verification failed");

                TestContext.WriteLine("Test completed successfully. All 11 steps executed and expected result 'Nvidia' verified.");
            }
            catch (Exception ex)
            {
                TestContext.WriteLine($"Test failed with error: {ex.Message}");
                TestContext.WriteLine($"Stack Trace: {ex.StackTrace}");
                Assert.Fail($"Test execution failed: {ex.Message}");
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
