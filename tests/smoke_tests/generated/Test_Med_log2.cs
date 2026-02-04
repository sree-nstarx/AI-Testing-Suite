using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using NUnit.Framework;
using System;
using System.Threading;
using System.Threading.Tasks;

[TestFixture]
public class MedLog2Tests
{
    private IWebDriver driver;
    
    [SetUp]
    public async Task Initialize()
    {
        var chromeOptions = new ChromeOptions();
        chromeOptions.AddArgument("--start-maximized");
        chromeOptions.AddArgument("--disable-notifications");

        try
        {
            driver = await DriverChromeAsync(chromeOptions);
        }
        catch (OpenQA.Selenium.WebDriverException ex)
        {
            Assert.Fail($"Initialization failed: {ex.Message}");
        }
    }
    
    [Test]
    public async Task Test_MedLog2()
    {
        var driver = new ChromeDriver();
        
        try
        {
            await SetupPage(driver); // Method to navigate and set up the page (not shown here)
            
            Assert.IsTrue("Hello World!".Equals((string)await GetTextFromElementAsync(By.Id("myPortfolioAndDocuments"))), "The text on the element should match 'Hello World!'");
        }
        catch (OpenQA.Selenium.NoSuchElementException ex)
        {
            Assert.Fail($"Expected to find an existing element but none was found: {ex.Message}");
        }
        
        finally
        {
            driver.Quit(); // Cleanup and close the browser after test execution
        }
    }
    
    private async Task SetupPage(IWebDriver driver)
    {
        await NavigateToUrlAsync("https://medjourney-dev.nstarxinc.com/signin"); // Method to navigate (not shown here)

        var usernameField = FindElementById<IWebElement>("@usernameInputId"); // Replace with actual ID or locator strategy for the input field
        await EnterTextAsync(usernameField, "yourUsername");
    }

    private async Task NavigateToUrlAsync(string url)
    {
        await Task.Run(() => driver.Navigate().GoToUrl(url));
    }

    private T FindElementById<T>(string id) where T : IWebElement
    {
        return (T)driver.FindElement(By.Id(id));
    }

    private async Task EnterTextAsync(IWebElement element, string text)
    {
        await Task.Run(() => element.SendKeys(text));
    }

    private async Task<string> GetTextFromElementAsync(By locator)
    {
        return await Task.Run(() => driver.FindElement(locator).Text);
    }

    private async Task<IWebDriver> DriverChromeAsync(ChromeOptions options)
    {
        return await Task.Run(() => (IWebDriver)new ChromeDriver(options));
    }

    [TearDown]
    public void Cleanup()
    {
        driver?.Quit();
    }
}