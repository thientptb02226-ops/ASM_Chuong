using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Tests.Pages;

public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(IWebDriver driver, int timeoutSeconds = 15)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        Wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    protected IWebElement WaitVisible(By locator)
    {
        return Wait.Until(d =>
        {
            var element = d.FindElement(locator);
            return element.Displayed ? element : null;
        })!;
    }

    protected IWebElement WaitClickable(By locator)
    {
        return Wait.Until(d =>
        {
            var element = d.FindElement(locator);
            return element.Displayed && element.Enabled ? element : null;
        })!;
    }

    protected void Click(By locator)
    {
        WaitClickable(locator).Click();
    }

    protected void Type(By locator, string text)
    {
        var element = WaitVisible(locator);
        element.Clear();
        if (!string.IsNullOrEmpty(text))
        {
            element.SendKeys(text);
        }
    }

    protected string GetText(By locator)
    {
        return WaitVisible(locator).Text.Trim();
    }

    protected bool IsElementDisplayed(By locator)
    {
        try
        {
            var elements = Driver.FindElements(locator);
            return elements.Count > 0 && elements[0].Displayed;
        }
        catch (StaleElementReferenceException)
        {
            return false;
        }
    }

    protected bool WaitUrlContains(string partialUrl)
    {
        return Wait.Until(d => d.Url.Contains(partialUrl, StringComparison.OrdinalIgnoreCase));
    }
}
