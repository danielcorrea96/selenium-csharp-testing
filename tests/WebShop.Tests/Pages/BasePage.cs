using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using WebShop.Tests.Support;

namespace WebShop.Tests.Pages;

/// <summary>
/// Base de todos los page objects: navegación relativa a <see cref="TestSettings.BaseUrl"/> y
/// esperas explícitas. Ningún page object hace aserciones: devuelven datos y los pasos comprueban.
/// </summary>
public abstract class BasePage(IWebDriver driver, TestSettings settings)
{
    protected IWebDriver Driver { get; } = driver;

    protected TestSettings Settings { get; } = settings;

    protected WebDriverWait Wait
    {
        get
        {
            var wait = new WebDriverWait(Driver, Settings.Timeout);
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            return wait;
        }
    }

    protected void GoTo(string relativePath) => Driver.Navigate().GoToUrl(new Uri(Settings.BaseUrl, relativePath));

    protected IWebElement Visible(By locator) => Wait.Until(d =>
    {
        var element = d.FindElement(locator);
        return element.Displayed ? element : null;
    });

    protected IReadOnlyList<IWebElement> AllVisible(By locator) =>
        [.. Driver.FindElements(locator).Where(e => e.Displayed)];

    protected bool IsVisible(By locator) => AllVisible(locator).Count > 0;

    protected void WaitUntilHidden(By locator) => Wait.Until(_ => !IsVisible(locator));

    protected void Click(By locator) => Click(Visible(locator));

    /// <summary>Hace scroll hasta el elemento y lo pulsa, reintentando si otro elemento lo tapa un momento.</summary>
    protected void Click(IWebElement element)
    {
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
        Wait.Until(_ =>
        {
            try
            {
                element.Click();
                return true;
            }
            catch (ElementClickInterceptedException)
            {
                return false;
            }
        });
    }

    protected void Type(By locator, string text)
    {
        var input = Visible(locator);
        input.Clear();
        input.SendKeys(text);
    }

    /// <summary>XPath literal seguro para textos con comillas simples.</summary>
    protected static string XPathLiteral(string text) =>
        text.Contains('\'', StringComparison.Ordinal) ? $"\"{text}\"" : $"'{text}'";
}
