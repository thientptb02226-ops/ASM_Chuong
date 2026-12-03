using OpenQA.Selenium;

namespace SauceDemo.Tests.Pages;

public class CartPage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _cartItemNames = By.CssSelector("[data-test='inventory-item-name']");
    private readonly By _checkoutButton = By.CssSelector("[data-test='checkout']");

    public CartPage(IWebDriver driver, int timeoutSeconds = 15)
        : base(driver, timeoutSeconds)
    {
    }

    public bool IsLoaded()
    {
        return WaitUrlContains("cart.html") && GetText(_pageTitle) == "Your Cart";
    }

    public List<string> GetItemNames()
    {
        return Driver.FindElements(_cartItemNames).Select(e => e.Text.Trim()).ToList();
    }

    public CheckoutPage ProceedToCheckout()
    {
        Click(_checkoutButton);
        return new CheckoutPage(Driver);
    }
}
