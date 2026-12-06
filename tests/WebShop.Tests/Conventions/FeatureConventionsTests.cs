using System.Text.RegularExpressions;
using AwesomeAssertions;
using NUnit.Framework;

namespace WebShop.Tests.Conventions;

/// <summary>Reglas de las features (Gherkin) de docs/CONVENTIONS.md.</summary>
[TestFixture]
[Category("Conventions")]
public sealed partial class FeatureConventionsTests
{
    private static readonly string[] LevelTags = ["@smoke", "@regression"];

    private static IEnumerable<FileInfo> Features => RepositoryPaths.SourceFiles("*.feature");

    [Test]
    public void FeaturesExist() => Features.Should().NotBeEmpty();

    [Test]
    public void FeatureFilesAreKebabCaseInsideADomainFolder() =>
        Features.Select(RepositoryPaths.Relative)
            .Where(path => !FeaturePath().IsMatch(path))
            .Should().BeEmpty("las features van en Features/<dominio>/<nombre-en-kebab-case>.feature");

    [Test]
    public void FeaturesAreWrittenInSpanish() =>
        Features.Where(f => File.ReadLines(f.FullName).First().Trim() != "# language: es")
            .Select(RepositoryPaths.Relative)
            .Should().BeEmpty("la primera línea de cada feature es '# language: es'");

    [Test]
    public void EveryFeatureIsTaggedWithItsDomainFolder() =>
        Features.Where(f => !TagsAbove(f, "Característica:").Contains("@" + f.Directory!.Name))
            .Select(RepositoryPaths.Relative)
            .Should().BeEmpty("cada feature lleva el tag de su carpeta (Features/cart -> @cart)");

    [Test]
    public void EveryScenarioHasExactlyOneLevelTag()
    {
        var offending = new List<string>();
        foreach (var feature in Features)
        {
            var lines = File.ReadAllLines(feature.FullName);
            for (var i = 0; i < lines.Length; i++)
            {
                if (!ScenarioLine().IsMatch(lines[i]))
                {
                    continue;
                }

                var levels = TagsAbove(lines, i).Count(LevelTags.Contains);
                if (levels != 1)
                {
                    offending.Add($"{RepositoryPaths.Relative(feature)}:{i + 1}: {lines[i].Trim()}");
                }
            }
        }

        offending.Should().BeEmpty("cada escenario lleva exactamente un nivel: @smoke o @regression");
    }

    private static List<string> TagsAbove(FileInfo feature, string keyword)
    {
        var lines = File.ReadAllLines(feature.FullName);
        var index = Array.FindIndex(lines, l => l.TrimStart().StartsWith(keyword, StringComparison.Ordinal));
        return index < 0 ? [] : TagsAbove(lines, index);
    }

    private static List<string> TagsAbove(string[] lines, int index)
    {
        var tags = new List<string>();
        for (var i = index - 1; i >= 0 && lines[i].TrimStart().StartsWith('@'); i--)
        {
            tags.AddRange(lines[i].Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }

        return tags;
    }

    [GeneratedRegex(@"^Features/[a-z]+(-[a-z]+)*/[a-z0-9]+(-[a-z0-9]+)*\.feature$")]
    private static partial Regex FeaturePath();

    [GeneratedRegex(@"^\s*(Escenario|Esquema del escenario):")]
    private static partial Regex ScenarioLine();
}
