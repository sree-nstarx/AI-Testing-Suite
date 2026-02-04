using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System.Drawing.Imaging;
using MedJourneyTests.SmokeTests;

[TestFixture]
public class Med_Status_Ollama : EnhancedTestBase
{
    private IWebDriver driver;

    [SetUp]
    public void Setup()
    {
        driver = new ChromeDriver();
        driver.Manage().Window.Maximize();
    }

    [TearDown]
    public void TearDown()
    {
        if (driver != null)
            driver.Quit();
    }

    [Test]
    public void Med_Status_Ollama_Smoke_Test()
    {
        try
        {
            // Navigate to the status page
            driver.Navigate().GoToUrl("https://medjourney.app/status");

            // Verify the title of the page
            string expectedTitle = "MedJourney Status";
            string actualTitle = driver.Title;
            Console.WriteLine($"Expected Title: {expectedTitle}, Actual Title: {actualTitle}");
            Assert.AreEqual(expectedTitle, actualTitle);

            // Check if the status shows Active
            IWebElement statusElement = driver.FindElement(By.Id("status"));
            string statusText = statusElement.Text.Trim();
            Console.WriteLine($"Status Text: {statusText}");
            Assert.IsTrue(statusText.Contains("Active"), "Status is not 'Active'");

            // Click refresh button (assuming it has a specific ID or class)
            IWebElement refreshButton = driver.FindElement(By.Id("refresh-button"));
            refreshButton.Click();

            // Wait for the page to update
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.Title.Contains("Updated"));

            // Verify updates (assuming there's a specific element that changes after refresh)
            IWebElement updatedStatusElement = driver.FindElement(By.Id("updated-status"));
            string updatedStatusText = updatedStatusElement.Text.Trim();
            Console.WriteLine($"Updated Status Text: {updatedStatusText}");
            Assert.AreNotEqual(statusText, updatedStatusText, "Status has not changed");

            // Take screenshot
            Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
            screenshot.SaveAsFile("Med_Status_Ollama_Screenshot.png");

        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
            // Optionally, take a screenshot in case of failure
            Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
            screenshot.SaveAsFile("Med_Status_Ollama_Failure_Screenshot.png");
        }
    }
}