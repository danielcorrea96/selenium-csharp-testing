using OpenQA.Selenium;
using WebShop.Tests.Support;

namespace WebShop.Tests.Pages.Components;

/// <summary>Ventana "Added!" que aparece al añadir un producto al carrito.</summary>
public sealed class CartModalComponent(IWebDriver driver, TestSettings settings) : BasePage(driver, settings)
{
    private static readonly By Modal = By.Id("cartModal");
    private static readonly By ContinueShopping = By.CssSelector("#cartModal button.close-modal");

    public void ContinueShoppingAfterAdding()
    {
        Visible(Modal);
        Click(ContinueShopping);
        WaitUntilHidden(Modal);
    }
}
