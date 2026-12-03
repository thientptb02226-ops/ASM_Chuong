using NUnit.Framework;
using SauceDemo.Tests.Core;
using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests.Tests;

[TestFixture]
public class SmokeTests : BaseTest
{
    [Test]
    public void OpenSauceDemo_ShouldDisplaySwagLabsTitle()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds).Open(Settings.BaseUrl);
        Assert.That(loginPage.GetPageTitle(), Is.EqualTo("Swag Labs - Intentional CI Red"));
    }
}
