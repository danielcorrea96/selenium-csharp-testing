using System.Text.RegularExpressions;
using AwesomeAssertions;
using NUnit.Framework;

namespace WebShop.Tests.Conventions;

/// <summary>Reglas de docs/CONVENTIONS.md que se comprueban leyendo el código fuente.</summary>
[TestFixture]
[Category("Conventions")]
public sealed partial class SourceConventionsTests
{
    [Test]
    public void NoFixedWaits() =>
        Offending("*.cs", FixedWait()).Should().BeEmpty("se usan esperas explícitas (WebDriverWait), nunca pausas fijas");

    [Test]
    public void NoImplicitWaits() =>
        Offending("*.cs", ImplicitWait()).Should().BeEmpty("mezclar esperas implícitas y explícitas da tiempos impredecibles");

    [Test]
    public void NoAbsoluteXPath() =>
        Offending("*.cs", AbsoluteXPath()).Should().BeEmpty("un XPath absoluto se rompe con cualquier cambio de maquetación");

    [Test]
    public void NoHardcodedUrls() =>
        Offending("*.cs", Url()).Concat(Offending("*.feature", Url()))
            .Should().BeEmpty("la URL base solo vive en appsettings.json y los page objects usan rutas relativas");

    private static string[] Offending(string pattern, Regex regex) =>
        [.. RepositoryPaths.SourceFiles(pattern)
            .Where(f => !RepositoryPaths.Relative(f).StartsWith("Conventions/", StringComparison.Ordinal))
            .SelectMany(f => File.ReadLines(f.FullName).Select((line, i) => (f, line, i)))
            .Where(x => regex.IsMatch(x.line))
            .Select(x => $"{RepositoryPaths.Relative(x.f)}:{x.i + 1}: {x.line.Trim()}")];

    [GeneratedRegex(@"Thread\.Sleep|Task\.Delay")]
    private static partial Regex FixedWait();

    [GeneratedRegex(@"ImplicitWait")]
    private static partial Regex ImplicitWait();

    [GeneratedRegex(@"By\.XPath\(\s*\$?""/(html|body)")]
    private static partial Regex AbsoluteXPath();

    [GeneratedRegex(@"https?://(?!example\.com)")]
    private static partial Regex Url();
}
