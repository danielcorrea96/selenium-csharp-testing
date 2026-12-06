using OpenQA.Selenium;
using WebShop.Tests.Support;

namespace WebShop.Tests.Pages;

/// <summary>Carrito: filas con precio, cantidad y total, y botón para eliminar cada fila.</summary>
public sealed class CartPage(IWebDriver driver, TestSettings settings) : BasePage(driver, settings)
{
    private static readonly By Rows = By.CssSelector("#cart_info_table tbody tr[id^='product-']");
    private static readonly By DeleteButtons = By.CssSelector("#cart_info_table a.cart_quantity_delete");
    private static readonly By EmptyMessage = By.Id("empty_cart");
    private static readonly By Breadcrumb = By.CssSelector(".breadcrumbs");

    public void Open()
    {
        GoTo("/view_cart");
        Visible(Breadcrumb);
    }

    public IReadOnlyList<CartLine> Lines => [.. Driver.FindElements(Rows).Select(ToLine)];

    public bool IsEmpty => IsVisible(EmptyMessage);

    public void RemoveAll()
    {
        while (Driver.FindElements(DeleteButtons).Count > 0)
        {
            var before = Driver.FindElements(Rows).Count;
            Click(Driver.FindElements(DeleteButtons)[0]);
            Wait.Until(d => d.FindElements(Rows).Count < before);
        }

        Visible(EmptyMessage);
    }

    private static CartLine ToLine(IWebElement row) => new(
        Name: row.FindElement(By.CssSelector(".cart_description h4 a")).Text.Trim(),
        UnitPrice: Price.Parse(row.FindElement(By.CssSelector(".cart_price p")).Text),
        Quantity: int.Parse(row.FindElement(By.CssSelector(".cart_quantity button")).Text, System.Globalization.CultureInfo.InvariantCulture),
        Total: Price.Parse(row.FindElement(By.CssSelector(".cart_total p")).Text));
}
