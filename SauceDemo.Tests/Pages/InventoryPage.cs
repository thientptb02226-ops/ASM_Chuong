using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Tests.Pages;

public class InventoryPage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _cartBadge = By.CssSelector("[data-test='shopping-cart-badge']");
    private readonly By _cartLink = By.CssSelector("[data-test='shopping-cart-link']");
    private readonly By _sortDropdown = By.CssSelector("[data-test='product-sort-container']");
    private readonly By _itemPrices = By.CssSelector("[data-test='inventory-item-price']");
    private readonly By _addBackpackButton = By.CssSelector("[data-test='add-to-cart-sauce-labs-backpack']");
    private readonly By _addBikeLightButton = By.CssSelector("[data-test='add-to-cart-sauce-labs-bike-light']");

    public InventoryPage(IWebDriver driver, int timeoutSeconds = 15)
        : base(driver, timeoutSeconds)
    {
    }

    public bool IsLoaded()
    {
        return WaitUrlContains("inventory.html") && GetText(_pageTitle) == "Products";
    }

    public string GetTitle() => GetText(_pageTitle);

    public InventoryPage AddBackpackToCart()
    {
        Click(_addBackpackButton);
        return this;
    }

    public InventoryPage AddBikeLightToCart()
    {
        Click(_addBikeLightButton);
        return this;
    }

    public int GetCartBadgeCount()
    {
        if (!IsElementDisplayed(_cartBadge))
        {
            return 0;
        }
        return int.Parse(GetText(_cartBadge));
    }

    public CartPage OpenCart()
    {
        Click(_cartLink);
        return new CartPage(Driver);
    }

    public InventoryPage SortByValue(string optionValue)
    {
        var select = new SelectElement(WaitVisible(_sortDropdown));
        select.SelectByValue(optionValue);
        return this;
    }

    public List<decimal> GetDisplayedPrices()
    {
        WaitVisible(_itemPrices);
        return Driver.FindElements(_itemPrices)
            .Select(e => decimal.Parse(e.Text.Replace("$", "").Trim(), System.Globalization.CultureInfo.InvariantCulture))
            .ToList();
    }
}
