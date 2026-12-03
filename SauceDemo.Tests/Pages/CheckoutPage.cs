using OpenQA.Selenium;

namespace SauceDemo.Tests.Pages;

public class CheckoutPage : BasePage
{
    private readonly By _firstNameInput = By.CssSelector("[data-test='firstName']");
    private readonly By _lastNameInput = By.CssSelector("[data-test='lastName']");
    private readonly By _postalCodeInput = By.CssSelector("[data-test='postalCode']");
    private readonly By _continueButton = By.CssSelector("[data-test='continue']");
    private readonly By _finishButton = By.CssSelector("[data-test='finish']");
    private readonly By _errorMessage = By.CssSelector("[data-test='error']");
    private readonly By _completeHeader = By.CssSelector("[data-test='complete-header']");

    public CheckoutPage(IWebDriver driver, int timeoutSeconds = 15)
        : base(driver, timeoutSeconds)
    {
    }

    public CheckoutPage FillCustomerInfo(string firstName, string lastName, string postalCode)
    {
        Type(_firstNameInput, firstName);
        Type(_lastNameInput, lastName);
        Type(_postalCodeInput, postalCode);
        Click(_continueButton);
        return this;
    }

    public CheckoutPage FinishOrder()
    {
        WaitUrlContains("checkout-step-two.html");
        Click(_finishButton);
        return this;
    }

    public string GetCompleteHeader()
    {
        WaitUrlContains("checkout-complete.html");
        return GetText(_completeHeader);
    }

    public string GetErrorMessage() => GetText(_errorMessage);
}
