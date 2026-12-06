using OpenQA.Selenium;
using WebShop.Tests.Pages.Components;
using WebShop.Tests.Support;

namespace WebShop.Tests.Pages;

/// <summary>Ficha de un producto: nombre, cantidad y botón "Add to cart".</summary>
public sealed class ProductDetailsPage(IWebDriver driver, TestSettings settings, CartModalComponent cartModal)
    : BasePage(driver, settings)
{
    private static readonly By Name = By.CssSelector(".product-information h2");
    private static readonly By Quantity = By.Id("quantity");
    private static readonly By AddToCartButton = By.CssSelector(".product-information button.cart");

    public string ProductName => Visible(Name).Text.Trim();

    public void AddToCart(int quantity)
    {
        Type(Quantity, quantity.ToString(System.Globalization.CultureInfo.InvariantCulture));
        Click(AddToCartButton);
        cartModal.ContinueShoppingAfterAdding();
    }
}
