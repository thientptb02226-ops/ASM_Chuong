using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Tests;

[TestFixture]
public class BasicFlowTests
{
    private IWebDriver _driver = null!;
    private WebDriverWait _wait = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new ChromeOptions();
        options.AddArgument("--headless=new");
        options.AddArgument("--window-size=1920,1080");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        _driver = new ChromeDriver(options);
        _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
    }

    private IWebElement WaitVisible(By locator)
    {
        return _wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return el.Displayed ? el : null;
        })!;
    }

    [Test]
    public void Login_WithValidCredentials_ShouldNavigateToInventory()
    {
        _driver.Navigate().GoToUrl("https://www.saucedemo.com/");
        WaitVisible(By.Id("user-name")).SendKeys("standard_user");
        WaitVisible(By.Id("password")).SendKeys("secret_sauce");
        WaitVisible(By.Id("login-button")).Click();

        var title = WaitVisible(By.CssSelector("[data-test='title']")).Text;
        Assert.That(_driver.Url, Does.Contain("inventory.html"));
        Assert.That(title, Is.EqualTo("Products"));
    }

    [Test]
    public void AddProductToCart_AndOpenCart_ShouldContainProduct()
    {
        _driver.Navigate().GoToUrl("https://www.saucedemo.com/");
        WaitVisible(By.Id("user-name")).SendKeys("standard_user");
        WaitVisible(By.Id("password")).SendKeys("secret_sauce");
        WaitVisible(By.Id("login-button")).Click();

        WaitVisible(By.CssSelector("[data-test='add-to-cart-sauce-labs-backpack']")).Click();
        var badge = WaitVisible(By.CssSelector("[data-test='shopping-cart-badge']")).Text;
        Assert.That(badge, Is.EqualTo("1"));

        WaitVisible(By.CssSelector("[data-test='shopping-cart-link']")).Click();
        var itemName = WaitVisible(By.CssSelector("[data-test='inventory-item-name']")).Text;
        Assert.That(_driver.Url, Does.Contain("cart.html"));
        Assert.That(itemName, Is.EqualTo("Sauce Labs Backpack"));
    }

    [Test]
    public void Login_WithPerformanceGlitchUser_ShouldWaitExplicitlyWithoutSleep()
    {
        _driver.Navigate().GoToUrl("https://www.saucedemo.com/");
        WaitVisible(By.Id("user-name")).SendKeys("performance_glitch_user");
        WaitVisible(By.Id("password")).SendKeys("secret_sauce");
        WaitVisible(By.Id("login-button")).Click();

        var title = WaitVisible(By.CssSelector("[data-test='title']")).Text;
        Assert.That(title, Is.EqualTo("Products"));
    }

    [TearDown]
    public void TearDown()
    {
        _driver.Quit();
        _driver.Dispose();
    }
}
