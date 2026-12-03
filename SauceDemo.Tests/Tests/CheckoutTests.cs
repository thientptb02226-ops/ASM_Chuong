using NUnit.Framework;
using SauceDemo.Tests.Core;
using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests.Tests;

[TestFixture]
public class CheckoutTests : BaseTest
{
    [Test]
    public void Checkout_WithValidCustomerInfo_ShouldCompleteOrder()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds).Open(Settings.BaseUrl);
        loginPage.Login("standard_user", "secret_sauce");

        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);
        inventoryPage.AddBackpackToCart();

        var cartPage = inventoryPage.OpenCart();
        var checkoutPage = cartPage.ProceedToCheckout();

        checkoutPage
            .FillCustomerInfo("Nguyen", "Van A", "700000")
            .FinishOrder();

        Assert.That(checkoutPage.GetCompleteHeader(), Is.EqualTo("Thank you for your order!"));
    }

    [Test]
    public void Checkout_WithMissingPostalCode_ShouldDisplayErrorMessage()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds).Open(Settings.BaseUrl);
        loginPage.Login("standard_user", "secret_sauce");

        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);
        inventoryPage.AddBackpackToCart();

        var cartPage = inventoryPage.OpenCart();
        var checkoutPage = cartPage.ProceedToCheckout();

        checkoutPage.FillCustomerInfo("Nguyen", "Van A", "");

        Assert.That(checkoutPage.GetErrorMessage(), Does.Contain("Postal Code is required"));
    }
}
