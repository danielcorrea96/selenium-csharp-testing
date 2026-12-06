using OpenQA.Selenium;
using WebShop.Tests.Support;

namespace WebShop.Tests.Pages;

/// <summary>Formulario de inicio de sesión (localizadores data-qa que la propia web expone).</summary>
public sealed class LoginPage(IWebDriver driver, TestSettings settings) : BasePage(driver, settings)
{
    private static readonly By Email = By.CssSelector("[data-qa='login-email']");
    private static readonly By Password = By.CssSelector("[data-qa='login-password']");
    private static readonly By Submit = By.CssSelector("[data-qa='login-button']");
    private static readonly By Error = By.CssSelector("form[action='/login'] p");

    public void Open()
    {
        GoTo("/login");
        Visible(Email);
    }

    public void LogIn(string email, string password)
    {
        Type(Email, email);
        Type(Password, password);
        Click(Submit);
    }

    public string ErrorMessage => Visible(Error).Text.Trim();
}
