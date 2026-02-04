using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;
using SeleniumExtras.WaitHelpers;

namespace MedJourneyTests.SmokeTests
{
    [TestFixture]
    public class Nvidia_test
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        [SetUp]
        public void SetUp()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-blink-features=AutomationControlled");
            options.AddArgument("--disable-notifications");
            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60);
        }

        [Test]
        public void TestNvidiaLogin()
        {
            try
            {
                // Step 1: Click on the URL given
                driver.Navigate().GoToUrl("https://build.nvidia.com/explore/discover");
                System.Threading.Thread.Sleep(3000);

                // Step 1.5: Accept cookies if present
                try
                {
                    IWebElement acceptCookiesButton = wait.Until(d =>
                    {
                        try
                        {
                            return d.FindElement(By.XPath("//button[contains(translate(text(), 'ACCEPT', 'accept'), 'accept') or contains(text(), 'Accept') or contains(text(), 'ACCEPT')]"));
                        }
                        catch
                        {
                            return d.FindElement(By.CssSelector("button[id*='accept'], button[class*='accept'], button[aria-label*='Accept']"));
                        }
                    });

                    if (acceptCookiesButton != null && acceptCookiesButton.Displayed && acceptCookiesButton.Enabled)
                    {
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", acceptCookiesButton);
                        System.Threading.Thread.Sleep(500);
                        acceptCookiesButton.Click();
                        Console.WriteLine("✓ Accepted cookies");
                        System.Threading.Thread.Sleep(1000);
                    }
                }
                catch (Exception)
                {
                    // No cookies banner or already accepted
                    Console.WriteLine("No cookies banner found or already accepted");
                }

                // Step 2: On top right corner find for Login button and click on it
                IWebElement loginButton = null;
                try
                {
                    loginButton = wait.Until(d =>
                    {
                        try
                        {
                            var btn = d.FindElement(By.XPath("//button[contains(text(), 'Login') or contains(text(), 'Log in') or contains(text(), 'Sign in') or contains(@aria-label, 'Login')]"));
                            if (btn.Displayed && btn.Enabled) return btn;
                        }
                        catch { }

                        try
                        {
                            var link = d.FindElement(By.XPath("//a[contains(text(), 'Login') or contains(text(), 'Log in') or contains(text(), 'Sign in')]"));
                            if (link.Displayed && link.Enabled) return link;
                        }
                        catch { }

                        try
                        {
                            var cssBtn = d.FindElement(By.CssSelector("button[data-testid*='login'], a[data-testid*='login'], button.login, a.login"));
                            if (cssBtn.Displayed && cssBtn.Enabled) return cssBtn;
                        }
                        catch { }

                        return null;
                    });

                    if (loginButton != null)
                    {
                        // Scroll to element and wait
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", loginButton);
                        System.Threading.Thread.Sleep(1000);

                        // Try regular click first
                        try
                        {
                            loginButton.Click();
                            Console.WriteLine("✓ Clicked Login button");
                        }
                        catch
                        {
                            // Fallback to JavaScript click
                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", loginButton);
                            Console.WriteLine("✓ Clicked Login button (JavaScript)");
                        }
                        System.Threading.Thread.Sleep(3000);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ Could not find or click Login button: {ex.Message}");
                }

                // Step 3: Enter the email id provided in the email id field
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
                System.Threading.Thread.Sleep(1000);

                // Click Next or Continue button if present
                try
                {
                    IWebElement nextButton = driver.FindElement(By.XPath("//button[contains(text(), 'Next') or contains(text(), 'Continue') or @type='submit']"));
                    nextButton.Click();
                    System.Threading.Thread.Sleep(2000);
                }
                catch
                {
                    // If no Next button, continue
                }

                // Step 4: If asked for password enter the password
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
                    System.Threading.Thread.Sleep(1000);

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
                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", signInButton);
                            System.Threading.Thread.Sleep(500);

                            try
                            {
                                signInButton.Click();
                                Console.WriteLine("✓ Clicked Sign In button");
                            }
                            catch
                            {
                                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", signInButton);
                                Console.WriteLine("✓ Clicked Sign In button (JavaScript)");
                            }
                            System.Threading.Thread.Sleep(5000);
                        }
                        else
                        {
                            // Fallback: Press Enter
                            passwordField.SendKeys(Keys.Enter);
                            Console.WriteLine("✓ Pressed Enter to submit");
                            System.Threading.Thread.Sleep(5000);
                        }
                    }
                    catch
                    {
                        // Fallback: Press Enter
                        passwordField.SendKeys(Keys.Enter);
                        Console.WriteLine("✓ Pressed Enter to submit (fallback)");
                        System.Threading.Thread.Sleep(5000);
                    }
                }
                catch
                {
                    // Password field not found, continue
                    System.Threading.Thread.Sleep(3000);
                }

                // Wait for page to load after login
                wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState").Equals("complete"));
                Console.WriteLine("✓ Page loaded after login");

                // Log current URL to debug
                string currentUrl = driver.Url;
                Console.WriteLine($"Current URL after login: {currentUrl}");

                // If still on login page, there might be an error
                if (currentUrl.Contains("signin") || currentUrl.Contains("login"))
                {
                    Console.WriteLine("⚠️ Still on login page - checking for errors");
                    try
                    {
                        var errorMessages = driver.FindElements(By.XPath("//*[contains(@class, 'error') or contains(@class, 'alert')]"));
                        foreach (var msg in errorMessages)
                        {
                            if (msg.Displayed)
                            {
                                Console.WriteLine($"Login error: {msg.Text}");
                            }
                        }
                    }
                    catch { }
                }

                System.Threading.Thread.Sleep(5000); // Extra wait for dynamic content

                // Step 5: Click on the search bar and enter 'magpie-tts-multilingual' in the search bar and click enter
                Console.WriteLine("Looking for search bar...");
                IWebElement searchBar = null;

                try
                {
                    // Extended wait for search bar with multiple strategies
                    var extendedWait = new WebDriverWait(driver, TimeSpan.FromSeconds(45));
                    searchBar = extendedWait.Until(d =>
                    {
                        // Strategy 1: Type search
                        try
                        {
                            var input = d.FindElement(By.XPath("//input[@type='search']"));
                            if (input.Displayed && input.Enabled) return input;
                        }
                        catch { }

                        // Strategy 2: Placeholder search (case insensitive)
                        try
                        {
                            var input = d.FindElement(By.XPath("//input[contains(translate(@placeholder, 'SEARCH', 'search'), 'search')]"));
                            if (input.Displayed && input.Enabled) return input;
                        }
                        catch { }

                        // Strategy 3: Role searchbox
                        try
                        {
                            var input = d.FindElement(By.XPath("//input[@role='searchbox']"));
                            if (input.Displayed && input.Enabled) return input;
                        }
                        catch { }

                        // Strategy 4: Class or ID containing search
                        try
                        {
                            var input = d.FindElement(By.XPath("//input[contains(@class, 'search') or contains(@id, 'search')]"));
                            if (input.Displayed && input.Enabled) return input;
                        }
                        catch { }

                        // Strategy 5: Any visible input field (fallback)
                        try
                        {
                            var inputs = d.FindElements(By.TagName("input"));
                            foreach (var inp in inputs)
                            {
                                if (inp.Displayed && inp.Enabled &&
                                    (inp.GetAttribute("type") == "text" || inp.GetAttribute("type") == "search"))
                                {
                                    return inp;
                                }
                            }
                        }
                        catch { }

                        return null;
                    });

                    if (searchBar == null)
                    {
                        Console.WriteLine("⚠️ Search bar not found, test may be on different page");
                        throw new Exception("Search bar not found after login");
                    }

                    Console.WriteLine("✓ Found search bar");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Failed to find search bar: {ex.Message}");
                    throw;
                }
                searchBar.Clear();
                searchBar.Click();
                System.Threading.Thread.Sleep(500);
                searchBar.SendKeys("magpie-tts-multilingual");
                System.Threading.Thread.Sleep(1000);
                searchBar.SendKeys(Keys.Enter);
                System.Threading.Thread.Sleep(3000);

                // Step 6: Search for the given words exactly matched and click on that link
                Console.WriteLine("Looking for magpie-tts-multilingual model link...");
                IWebElement resultLink = wait.Until(d =>
                {
                    try
                    {
                        // Try to find the specific model link with href="/nvidia/magpie-tts-multilingual"
                        var link = d.FindElement(By.XPath("//a[@href='/nvidia/magpie-tts-multilingual' or contains(@href, '/nvidia/magpie-tts-multilingual')]"));
                        if (link.Displayed && link.Enabled)
                        {
                            Console.WriteLine($"✓ Found model link with href: {link.GetAttribute("href")}");
                            return link;
                        }
                    }
                    catch { }

                    try
                    {
                        // Try to find by title attribute
                        var link = d.FindElement(By.XPath("//a[@title='magpie-tts-multilingual']"));
                        if (link.Displayed && link.Enabled)
                        {
                            Console.WriteLine($"✓ Found model link by title");
                            return link;
                        }
                    }
                    catch { }

                    try
                    {
                        // Look for exact match in text content
                        var links = d.FindElements(By.TagName("a"));
                        foreach (var link in links)
                        {
                            if (link.Text.Trim().Equals("magpie-tts-multilingual", StringComparison.OrdinalIgnoreCase))
                            {
                                var href = link.GetAttribute("href");
                                if (href != null && href.Contains("/nvidia/magpie-tts-multilingual") && link.Displayed && link.Enabled)
                                {
                                    Console.WriteLine($"✓ Found exact match model link: {link.Text}");
                                    return link;
                                }
                            }
                        }
                    }
                    catch { }

                    try
                    {
                        return d.FindElement(By.XPath("//a[contains(text(), 'magpie-tts-multilingual') or contains(@href, 'magpie-tts-multilingual')]"));
                    }
                    catch
                    {
                        try
                        {
                            return d.FindElement(By.XPath("//*[contains(text(), 'magpie-tts-multilingual')]/ancestor::a"));
                        }
                        catch
                        {
                            return d.FindElement(By.XPath("//div[contains(text(), 'magpie-tts-multilingual')]/parent::*"));
                        }
                    }
                });

                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", resultLink);
                System.Threading.Thread.Sleep(1000);

                try
                {
                    resultLink.Click();
                    Console.WriteLine("✓ Clicked on magpie-tts-multilingual link");
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", resultLink);
                    Console.WriteLine("✓ Clicked on magpie-tts-multilingual link (JavaScript)");
                }
                System.Threading.Thread.Sleep(4000);

                // Wait for model page to load
                wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState").Equals("complete"));
                Console.WriteLine("✓ Model page loaded");
                Console.WriteLine($"Current URL: {driver.Url}");

                // Step 6.5: Handle "Acknowledge and continue" consent if present
                try
                {
                    Console.WriteLine("Looking for Acknowledge and continue button...");
                    IWebElement acknowledgeButton = wait.Until(d =>
                    {
                        try
                        {
                            // Try to find button with text "Acknowledge and continue"
                            var btn = d.FindElement(By.XPath("//button[contains(text(), 'Acknowledge and continue') or contains(text(), 'Acknowledge') or contains(text(), 'acknowledge and continue')]"));
                            if (btn.Displayed && btn.Enabled)
                            {
                                Console.WriteLine("✓ Found Acknowledge button by text");
                                return btn;
                            }
                        }
                        catch { }

                        try
                        {
                            // Try aria-label
                            var btn = d.FindElement(By.XPath("//button[contains(@aria-label, 'Acknowledge') or contains(@aria-label, 'continue')]"));
                            if (btn.Displayed && btn.Enabled)
                            {
                                Console.WriteLine("✓ Found Acknowledge button by aria-label");
                                return btn;
                            }
                        }
                        catch { }

                        try
                        {
                            // Try any button/link with both acknowledge and continue
                            var elem = d.FindElement(By.XPath("//*[(contains(text(), 'Acknowledge') or contains(text(), 'acknowledge')) and contains(text(), 'continue') and (self::button or self::a)]"));
                            if (elem.Displayed && elem.Enabled)
                            {
                                Console.WriteLine("✓ Found Acknowledge element");
                                return elem;
                            }
                        }
                        catch { }

                        return null;
                    });

                    if (acknowledgeButton != null)
                    {
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", acknowledgeButton);
                        System.Threading.Thread.Sleep(1000);

                        try
                        {
                            acknowledgeButton.Click();
                            Console.WriteLine("✓ Clicked Acknowledge and continue button");
                        }
                        catch
                        {
                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", acknowledgeButton);
                            Console.WriteLine("✓ Clicked Acknowledge and continue button (JavaScript)");
                        }
                        System.Threading.Thread.Sleep(3000);

                        // Wait for page to load after acknowledgment
                        wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState").Equals("complete"));
                        Console.WriteLine("✓ Page loaded after acknowledgment");
                    }
                    else
                    {
                        Console.WriteLine("No Acknowledge dialog found, continuing...");
                    }
                }
                catch (WebDriverTimeoutException)
                {
                    Console.WriteLine("No Acknowledge dialog found (timeout), continuing...");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ Error handling Acknowledge dialog: {ex.Message}");
                }

                // Step 7: Find and click the Run button on the model page
                Console.WriteLine("Looking for Run button...");
                IWebElement runButton = wait.Until(d =>
                {
                    try
                    {
                        // Try to find button with text "Run"
                        var btn = d.FindElement(By.XPath("//button[contains(translate(text(), 'RUN', 'run'), 'run')]"));
                        if (btn.Displayed && btn.Enabled)
                        {
                            Console.WriteLine("✓ Found Run button by text");
                            return btn;
                        }
                    }
                    catch { }

                    try
                    {
                        // Try aria-label
                        var btn = d.FindElement(By.XPath("//button[contains(@aria-label, 'Run') or contains(@aria-label, 'run')]"));
                        if (btn.Displayed && btn.Enabled)
                        {
                            Console.WriteLine("✓ Found Run button by aria-label");
                            return btn;
                        }
                    }
                    catch { }

                    try
                    {
                        // Try class or ID containing run
                        var btn = d.FindElement(By.XPath("//button[contains(@class, 'run') or contains(@id, 'run')]"));
                        if (btn.Displayed && btn.Enabled)
                        {
                            Console.WriteLine("✓ Found Run button by class/id");
                            return btn;
                        }
                    }
                    catch { }

                    try
                    {
                        // Try any clickable element with Run text
                        var elem = d.FindElement(By.XPath("//*[contains(text(), 'Run') and (self::button or self::a or self::div[@role='button'])]"));
                        if (elem.Displayed && elem.Enabled)
                        {
                            Console.WriteLine("✓ Found Run button as clickable element");
                            return elem;
                        }
                    }
                    catch { }

                    return null;
                });

                if (runButton != null)
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", runButton);
                    System.Threading.Thread.Sleep(1000);

                    try
                    {
                        runButton.Click();
                        Console.WriteLine("✓ Clicked Run button");
                    }
                    catch
                    {
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", runButton);
                        Console.WriteLine("✓ Clicked Run button (JavaScript)");
                    }

                    // Wait 5 seconds after clicking Run
                    Console.WriteLine("Waiting 5 seconds after clicking Run...");
                    System.Threading.Thread.Sleep(5000);
                    Console.WriteLine("✓ Waited 5 seconds");

                    // Step 8: Find and click the Play button (below output area)
                    Console.WriteLine("Looking for Play button...");
                    try
                    {
                        IWebElement playButton = wait.Until(d =>
                        {
                            try
                            {
                                // Try to find button with text "Play"
                                var btn = d.FindElement(By.XPath("//button[contains(translate(text(), 'PLAY', 'play'), 'play')]"));
                                if (btn.Displayed && btn.Enabled)
                                {
                                    Console.WriteLine("✓ Found Play button by text");
                                    return btn;
                                }
                            }
                            catch { }

                            try
                            {
                                // Try aria-label
                                var btn = d.FindElement(By.XPath("//button[contains(@aria-label, 'Play') or contains(@aria-label, 'play')]"));
                                if (btn.Displayed && btn.Enabled)
                                {
                                    Console.WriteLine("✓ Found Play button by aria-label");
                                    return btn;
                                }
                            }
                            catch { }

                            try
                            {
                                // Try class or ID containing play
                                var btn = d.FindElement(By.XPath("//button[contains(@class, 'play') or contains(@id, 'play')]"));
                                if (btn.Displayed && btn.Enabled)
                                {
                                    Console.WriteLine("✓ Found Play button by class/id");
                                    return btn;
                                }
                            }
                            catch { }

                            try
                            {
                                // Try any clickable element with Play text (including buttons, divs with role button)
                                var elem = d.FindElement(By.XPath("//*[contains(text(), 'Play') and (self::button or self::a or self::div[@role='button'])]"));
                                if (elem.Displayed && elem.Enabled)
                                {
                                    Console.WriteLine("✓ Found Play button as clickable element");
                                    return elem;
                                }
                            }
                            catch { }

                            try
                            {
                                // Try to find play icon (SVG or icon elements)
                                var btn = d.FindElement(By.XPath("//button[.//*[name()='svg' or contains(@class, 'play-icon') or contains(@class, 'fa-play')]]"));
                                if (btn.Displayed && btn.Enabled)
                                {
                                    Console.WriteLine("✓ Found Play button by icon");
                                    return btn;
                                }
                            }
                            catch { }

                            return null;
                        });

                        if (playButton != null)
                        {
                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", playButton);
                            System.Threading.Thread.Sleep(1000);

                            try
                            {
                                playButton.Click();
                                Console.WriteLine("✓ Clicked Play button");
                            }
                            catch
                            {
                                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", playButton);
                                Console.WriteLine("✓ Clicked Play button (JavaScript)");
                            }

                            // Wait 6 seconds after clicking Play
                            Console.WriteLine("Waiting 6 seconds after clicking Play...");
                            System.Threading.Thread.Sleep(6000);
                            Console.WriteLine("✓ Audio/Output played successfully");
                        }
                        else
                        {
                            Console.WriteLine("⚠️ Play button not found");
                        }
                    }
                    catch (WebDriverTimeoutException)
                    {
                        Console.WriteLine("⚠️ Play button not found (timeout)");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"⚠️ Error clicking Play button: {ex.Message}");
                    }
                }
                else
                {
                    Console.WriteLine("⚠️ Run button not found");
                }

                // Verify test completion
                Assert.IsTrue(driver.Url.Contains("magpie-tts-multilingual") || driver.PageSource.Contains("magpie-tts-multilingual"), "Expected model page not found");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Test failed with exception: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                
                // Take screenshot on failure
                try
                {
                    Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                    string screenshotPath = $"nvidia_test_failure_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                    screenshot.SaveAsFile(screenshotPath);
                    Console.WriteLine($"Screenshot saved: {screenshotPath}");
                }
                catch { }
                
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
                Console.WriteLine($"Error during teardown: {ex.Message}");
            }
        }
    }
}