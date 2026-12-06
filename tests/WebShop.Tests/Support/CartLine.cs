namespace WebShop.Tests.Support;

/// <summary>Una fila del carrito tal como la muestra la página.</summary>
public sealed record CartLine(string Name, int UnitPrice, int Quantity, int Total);
