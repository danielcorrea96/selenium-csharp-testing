using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using WebShop.Tests.Support;

namespace WebShop.Tests.Drivers;

/// <summary>
/// Crea el navegador. Selenium Manager (incluido en Selenium 4) descarga el driver que corresponde
/// a la versión de Chrome instalada: no hace falta ningún paquete de ChromeDriver.
/// </summary>
public static class BrowserFactory
{
    public static IWebDriver Create(TestSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var options = new ChromeOptions
        {
            PageLoadStrategy = PageLoadStrategy.Eager,
        };
        if (settings.Headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument($"--window-size={settings.WindowWidth},{settings.WindowHeight}");
        options.AddArgument("--disable-notifications");
        options.AddArgument("--disable-search-engine-choice-screen");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");

        if (settings.BlockedHosts.Count > 0)
        {
            var rules = string.Join(", ", settings.BlockedHosts.Select(host => $"MAP {host} ~NOTFOUND"));
            options.AddArgument($"--host-resolver-rules={rules}");
        }

        var driver = new ChromeDriver(options);
        driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60);
        return driver;
    }
}
