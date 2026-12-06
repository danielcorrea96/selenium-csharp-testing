using System.Globalization;

namespace WebShop.Tests.Support;

/// <summary>Convierte los precios de la tienda ("Rs. 1200") en números.</summary>
public static class Price
{
    public static int Parse(string text)
    {
        var digits = new string([.. text.Where(char.IsDigit)]);
        return int.Parse(digits, CultureInfo.InvariantCulture);
    }
}
