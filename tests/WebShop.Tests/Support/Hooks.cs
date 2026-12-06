using OpenQA.Selenium;
using Reqnroll;
using Reqnroll.BoDi;
using WebShop.Tests.Drivers;

namespace WebShop.Tests.Support;

/// <summary>Un navegador por escenario; captura de pantalla adjunta al informe si el escenario falla.</summary>
[Binding]
public sealed class Hooks(IObjectContainer container, ScenarioContext scenario, IReqnrollOutputHelper output)
{
    private const string ScreenshotsDirectory = "screenshots";

    [BeforeScenario(Order = 0)]
    public void StartBrowser()
    {
        container.RegisterInstanceAs(TestSettings.Current);
        container.RegisterInstanceAs(BrowserFactory.Create(TestSettings.Current));
    }

    [AfterScenario]
    public void StopBrowser()
    {
        if (!container.IsRegistered<IWebDriver>())
        {
            return; // el navegador no llegó a arrancar
        }

        var driver = container.Resolve<IWebDriver>();
        try
        {
            if (scenario.TestError is not null)
            {
                AttachScreenshot(driver);
            }
        }
        finally
        {
            driver.Quit();
        }
    }

    private void AttachScreenshot(IWebDriver driver)
    {
        var directory = Path.Combine(AppContext.BaseDirectory, ScreenshotsDirectory);
        Directory.CreateDirectory(directory);
        var name = string.Concat(scenario.ScenarioInfo.Title.Split(Path.GetInvalidFileNameChars()));
        var path = Path.Combine(directory, $"{name}.png");
        ((ITakesScreenshot)driver).GetScreenshot().SaveAsFile(path);
        output.AddAttachment(path);
    }
}
