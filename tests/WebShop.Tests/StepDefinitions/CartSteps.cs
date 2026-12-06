using AwesomeAssertions;
using Reqnroll;
using WebShop.Tests.Pages;
using WebShop.Tests.Support;

namespace WebShop.Tests.StepDefinitions;

[Binding]
public sealed class CartSteps(ProductsPage products, CartPage cart)
{
    [When("añade al carrito estos productos:")]
    public void WhenAddingProducts(DataTable table)
    {
        var rows = table.Rows.Select(r => new ProductRow(r["categoría"], r["subcategoría"], r["producto"]));
        foreach (var row in rows)
        {
            products.FilterByCategory(row.Category, row.Subcategory);
            products.AddToCart(row.Product);
        }
    }

    [When("el cliente elimina todos los productos del carrito")]
    public void WhenRemovingEverything()
    {
        cart.Open();
        cart.RemoveAll();
    }

    [Then("el carrito tiene {int} productos")]
    public void ThenTheCartHasProducts(int count)
    {
        cart.Open();
        cart.Lines.Sum(line => line.Quantity).Should().Be(count);
    }

    [Then("el carrito contiene {string} con cantidad {int}")]
    public void ThenTheCartContains(string product, int quantity)
    {
        cart.Open();
        cart.Lines.Should().ContainSingle(line => line.Name == product)
            .Which.Quantity.Should().Be(quantity);
    }

    [Then("el total de cada fila es el precio por la cantidad")]
    public void ThenEachTotalIsPriceTimesQuantity() =>
        cart.Lines.Should().NotBeEmpty().And.AllSatisfy(line =>
            line.Total.Should().Be(line.UnitPrice * line.Quantity, $"es el total de '{line.Name}'"));

    [Then("el carrito está vacío")]
    public void ThenTheCartIsEmpty()
    {
        cart.IsEmpty.Should().BeTrue();
        cart.Lines.Should().BeEmpty();
    }
}
