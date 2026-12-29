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

    // Además de los del sistema, los artefactos de GitHub Actions no aceptan estos caracteres en los nombres.
    private static readonly char[] UnsafeFileNameChars =
        [.. Path.GetInvalidFileNameChars(), '"', ':', '<', '>', '|', '*', '?', '\r', '\n'];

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
                // La URL y el título dicen si la web sirvió otra página (error, caída) o solo tardó.
                output.WriteLine($"Página al fallar: {driver.Url} (título: \"{driver.Title}\")");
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
        // Los ejemplos de un esquema comparten título: sus argumentos separan una captura de otra.
        var arguments = scenario.ScenarioInfo.Arguments.Values.Cast<object>().ToList();
        var title = arguments.Count == 0
            ? scenario.ScenarioInfo.Title
            : $"{scenario.ScenarioInfo.Title} - {string.Join(", ", arguments)}";
        var name = string.Join('_', title.Split(UnsafeFileNameChars));
        var path = Path.Combine(directory, $"{name}.png");
        ((ITakesScreenshot)driver).GetScreenshot().SaveAsFile(path);
        output.AddAttachment(path);
    }
}
