using NUnit.Framework;
using SauceDemo.Tests.Core;
using SauceDemo.Tests.Pages;
using SauceDemo.Tests.TestData;

namespace SauceDemo.Tests.Tests;

[TestFixture]
public class LoginTests : BaseTest
{
    [TestCaseSource(typeof(LoginTestData), nameof(LoginTestData.GetLoginCases))]
    public void Login_DataDriven_ShouldMatchExpectedOutcome(LoginCase data)
    {
        Log($"Running login case: {data.CaseName} (user='{data.Username}')");

        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds).Open(Settings.BaseUrl);
        loginPage.Login(data.Username, data.Password);

        if (data.ExpectSuccess)
        {
            var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);
            Assert.That(inventoryPage.IsLoaded(), Is.True, "Expected to navigate to Inventory page.");
        }
        else
        {
            Assert.That(loginPage.IsErrorDisplayed(), Is.True, "Expected login error banner to be visible.");
            Assert.That(loginPage.GetErrorMessage(), Does.Contain(data.ExpectedError));
        }
    }
}
