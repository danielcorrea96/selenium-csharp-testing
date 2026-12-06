using AwesomeAssertions;
using Reqnroll;
using WebShop.Tests.Pages;

namespace WebShop.Tests.StepDefinitions;

[Binding]
public sealed class ProductSteps(ProductsPage products, ProductDetailsPage details)
{
    [Given("que el cliente está en la página de productos")]
    public void GivenTheCustomerIsOnTheProductsPage() => products.Open();

    [When("busca {string}")]
    public void WhenSearching(string term) => products.Search(term);

    [When("filtra por la categoría {string} y la subcategoría {string}")]
    public void WhenFilteringByCategory(string category, string subcategory) =>
        products.FilterByCategory(category, subcategory);

    [When("filtra por la marca {string}")]
    public void WhenFilteringByBrand(string brand) => products.FilterByBrand(brand);

    [When("abre la ficha del producto {string}")]
    public void WhenOpeningProductDetails(string product)
    {
        products.OpenDetailsOf(product);
        details.ProductName.Should().Be(product);
    }

    [When("lo añade al carrito con cantidad {int}")]
    public void WhenAddingWithQuantity(int quantity) => details.AddToCart(quantity);

    [Then("ve el título {string}")]
    public void ThenTheTitleIs(string title) => products.Title.Should().BeEquivalentTo(title);

    [Then("entre los resultados está {string}")]
    public void ThenResultsContain(string product) => products.VisibleProductNames.Should().Contain(product);

    [Then("ve al menos un producto")]
    public void ThenAtLeastOneProduct() => products.VisibleProductNames.Should().NotBeEmpty();

    [Then("no ve ningún producto")]
    public void ThenNoProducts() => products.VisibleProductNames.Should().BeEmpty();
}
