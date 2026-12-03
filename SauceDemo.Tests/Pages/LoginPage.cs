using OpenQA.Selenium;

namespace SauceDemo.Tests.Pages;

public class LoginPage : BasePage
{
    private readonly By _usernameInput = By.Id("user-name");
    private readonly By _passwordInput = By.Id("password");
    private readonly By _loginButton = By.Id("login-button");
    private readonly By _errorMessage = By.CssSelector("[data-test='error']");

    public LoginPage(IWebDriver driver, int timeoutSeconds = 15)
        : base(driver, timeoutSeconds)
    {
    }

    public LoginPage Open(string baseUrl)
    {
        Driver.Navigate().GoToUrl(baseUrl);
        WaitVisible(_usernameInput);
        return this;
    }

    public string GetPageTitle() => Driver.Title;

    public void Login(string username, string password)
    {
        Type(_usernameInput, username);
        Type(_passwordInput, password);
        Click(_loginButton);
    }

    public string GetErrorMessage() => GetText(_errorMessage);

    public bool IsErrorDisplayed() => IsElementDisplayed(_errorMessage);
}
