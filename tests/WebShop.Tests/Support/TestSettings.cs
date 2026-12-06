using Microsoft.Extensions.Configuration;

namespace WebShop.Tests.Support;

/// <summary>
/// Configuración de la suite. Prioridad: variables de entorno WebShop__* > appsettings.json.
/// Ejemplo: <c>WebShop__Headless=false dotnet test</c>.
/// </summary>
public sealed class TestSettings
{
    public const string SectionName = "WebShop";

    public Uri BaseUrl { get; init; } = new("about:blank");

    public bool Headless { get; init; } = true;

    public int TimeoutSeconds { get; init; } = 15;

    public int WindowWidth { get; init; } = 1920;

    public int WindowHeight { get; init; } = 1080;

    /// <summary>Hosts de publicidad que el navegador no resuelve, para que los anuncios no tapen la página.</summary>
    public IReadOnlyList<string> BlockedHosts { get; init; } = [];

    public TimeSpan Timeout => TimeSpan.FromSeconds(TimeoutSeconds);

    private static readonly Lazy<TestSettings> Instance = new(Load);

    public static TestSettings Current => Instance.Value;

    private static TestSettings Load()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables()
            .Build();

        var settings = configuration.GetSection(SectionName).Get<TestSettings>()
            ?? throw new InvalidOperationException($"Falta la sección '{SectionName}' en appsettings.json.");
        if (settings.BaseUrl.Scheme is not ("http" or "https"))
        {
            throw new InvalidOperationException($"{SectionName}:BaseUrl debe ser una URL http(s) absoluta.");
        }

        return settings;
    }
}
