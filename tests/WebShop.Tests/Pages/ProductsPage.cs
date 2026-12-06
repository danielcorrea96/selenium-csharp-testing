using OpenQA.Selenium;
using WebShop.Tests.Pages.Components;
using WebShop.Tests.Support;

namespace WebShop.Tests.Pages;

/// <summary>Catálogo: búsqueda, filtros por categoría y marca, y botón "Add to cart" de cada tarjeta.</summary>
public sealed class ProductsPage(IWebDriver driver, TestSettings settings, CartModalComponent cartModal)
    : BasePage(driver, settings)
{
    private static readonly By SectionTitle = By.CssSelector(".features_items h2.title");
    private static readonly By ProductNames = By.CssSelector(".features_items .productinfo p");
    private static readonly By SearchInput = By.Id("search_product");
    private static readonly By SearchButton = By.Id("submit_search");

    public void Open()
    {
        GoTo("/products");
        Visible(SectionTitle);
    }

    public string Title => Visible(SectionTitle).Text.Trim();

    public IReadOnlyList<string> VisibleProductNames => [.. AllVisible(ProductNames).Select(p => p.Text.Trim())];

    public void Search(string term)
    {
        Type(SearchInput, term);
        Click(SearchButton);
        Wait.Until(_ => Title.Equals("Searched Products", StringComparison.OrdinalIgnoreCase));
    }

    public void FilterByCategory(string category, string subcategory)
    {
        Click(By.CssSelector($"#accordian a[href='#{category}']"));
        Click(By.XPath($"//div[@id={XPathLiteral(category)}]//a[normalize-space()={XPathLiteral(subcategory)}]"));
        Wait.Until(_ => Title.Contains($"{category} - {subcategory}", StringComparison.OrdinalIgnoreCase));
    }

    public void FilterByBrand(string brand)
    {
        Click(By.CssSelector($".brands-name a[href='/brand_products/{brand}']"));
        Wait.Until(_ => Title.Contains($"Brand - {brand}", StringComparison.OrdinalIgnoreCase));
    }

    public void AddToCart(string productName)
    {
        Click(ProductCard(productName).FindElement(By.CssSelector(".productinfo a.add-to-cart")));
        cartModal.ContinueShoppingAfterAdding();
    }

    public void OpenDetailsOf(string productName) =>
        Click(ProductCard(productName).FindElement(By.CssSelector(".choose a")));

    private IWebElement ProductCard(string productName) => Visible(By.XPath(
        $"//div[@class='product-image-wrapper'][.//div[contains(@class,'productinfo')]/p[normalize-space()={XPathLiteral(productName)}]]"));
}
