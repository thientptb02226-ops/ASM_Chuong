using NUnit.Framework;
using SauceDemo.Tests.Core;
using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests.Tests;

[TestFixture]
public class InventoryCartTests : BaseTest
{
    [Test]
    public void AddTwoProductsToCart_ShouldUpdateBadgeAndDisplayInCart()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds).Open(Settings.BaseUrl);
        loginPage.Login("standard_user", "secret_sauce");

        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);
        Assert.That(inventoryPage.IsLoaded(), Is.True);

        inventoryPage
            .AddBackpackToCart()
            .AddBikeLightToCart();

        Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo(2));

        var cartPage = inventoryPage.OpenCart();
        Assert.That(cartPage.IsLoaded(), Is.True);

        var items = cartPage.GetItemNames();
        Assert.That(items, Does.Contain("Sauce Labs Backpack"));
        Assert.That(items, Does.Contain("Sauce Labs Bike Light"));
    }

    [Test]
    public void SortProductsByPriceLowToHigh_ShouldOrderPricesAscending()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds).Open(Settings.BaseUrl);
        loginPage.Login("standard_user", "secret_sauce");

        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);
        Assert.That(inventoryPage.IsLoaded(), Is.True);

        inventoryPage.SortByValue("lohi");
        var prices = inventoryPage.GetDisplayedPrices();
        var sorted = prices.OrderBy(p => p).ToList();

        Assert.That(prices, Is.EqualTo(sorted));
    }
}
