using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.NUnit;
using NUnit.Framework;
using WebShop.Tests.Pages;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace WebShop.Tests.Conventions;

/// <summary>Reglas de arquitectura de docs/CONVENTIONS.md, comprobadas con ArchUnitNET.</summary>
[TestFixture]
[Category("Conventions")]
public sealed class ArchitectureConventionsTests
{
    private const string PagesNamespace = "WebShop.Tests.Pages";
    private const string StepsNamespace = "WebShop.Tests.StepDefinitions";

    private static readonly Architecture Architecture = new ArchLoader()
        .LoadAssemblies(typeof(BasePage).Assembly, typeof(OpenQA.Selenium.By).Assembly, typeof(Reqnroll.BindingAttribute).Assembly)
        .Build();

    [Test]
    public void PagesDoNotAssert() =>
        Types().That().ResideInNamespaceMatching($@"^{PagesNamespace}(\..*)?$")
            .Should().NotDependOnAnyTypesThat().ResideInNamespaceMatching(@"^(NUnit|AwesomeAssertions|Reqnroll)(\..*)?$")
            .Because("los page objects devuelven datos; las aserciones van en los pasos")
            .Check(Architecture);

    [Test]
    public void StepsDoNotUseSeleniumDirectly() =>
        Types().That().ResideInNamespace(StepsNamespace)
            .Should().NotDependOnAnyTypesThat().ResideInNamespaceMatching(@"^OpenQA\.Selenium(\..*)?$")
            .Because("los pasos hablan con page objects, nunca con WebDriver ni localizadores")
            .Check(Architecture);

    [Test]
    public void LocatorsLiveOnlyInPages() =>
        Types().That().ResideInNamespaceMatching(@"^WebShop\.Tests(\..*)?$")
            .And().DoNotResideInNamespace("WebShop.Tests.Conventions")
            .And().DependOnAny(typeof(OpenQA.Selenium.By))
            .Should().ResideInNamespaceMatching($@"^{PagesNamespace}(\..*)?$")
            .Because("los localizadores (By) solo se declaran en page objects y componentes")
            .Check(Architecture);

    [Test]
    public void PageObjectsAreNamedPageOrComponent() =>
        Classes().That().ResideInNamespaceMatching($@"^{PagesNamespace}(\..*)?$").And().AreNotNested()
            .Should().HaveNameEndingWith("Page").OrShould().HaveNameEndingWith("Component")
            .Check(Architecture);

    [Test]
    public void StepClassesAreBindingsNamedSteps() =>
        Classes().That().ResideInNamespace(StepsNamespace).And().AreNotNested()
            .Should().HaveNameEndingWith("Steps")
            .AndShould().HaveAnyAttributes(typeof(Reqnroll.BindingAttribute))
            .Check(Architecture);
}
