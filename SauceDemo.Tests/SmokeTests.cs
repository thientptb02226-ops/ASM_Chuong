using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests;

[TestFixture]
public class SmokeTests
{
    private IWebDriver _driver = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new ChromeOptions();
        options.AddArgument("--headless=new");
        options.AddArgument("--window-size=1920,1080");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        _driver = new ChromeDriver(options);
    }

    [Test]
    public void OpenSauceDemo_ShouldDisplaySwagLabsTitle()
    {
        var loginPage = new LoginPage(_driver).Open("https://www.saucedemo.com/");
        Assert.That(loginPage.GetPageTitle(), Is.EqualTo("Swag Labs"));
    }

    [TearDown]
    public void TearDown()
    {
        _driver.Quit();
        _driver.Dispose();
    }
}
