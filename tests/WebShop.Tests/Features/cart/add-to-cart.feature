# language: es
@cart
Característica: Carrito de compras
  Como cliente de la tienda
  Quiero añadir productos al carrito
  Para comprarlos juntos

  Antecedentes:
    Dado que el cliente está en la página de productos

  @smoke
  Escenario: Añadir productos de varias categorías y vaciar el carrito
    Cuando añade al carrito estos productos:
      | categoría | subcategoría | producto                      |
      | Women     | Dress        | Sleeveless Dress              |
      | Men       | Jeans        | Soft Stretch Jeans            |
      | Kids      | Dress        | Cotton Mull Embroidered Dress |
      | Men       | Tshirts      | Men Tshirt                    |
    Entonces el carrito tiene 4 productos
    Y el total de cada fila es el precio por la cantidad
    Cuando el cliente elimina todos los productos del carrito
    Entonces el carrito está vacío

  @regression
  Escenario: Añadir un producto con cantidad desde su ficha
    Cuando abre la ficha del producto "Blue Top"
    Y lo añade al carrito con cantidad 4
    Entonces el carrito contiene "Blue Top" con cantidad 4
    Y el total de cada fila es el precio por la cantidad

  @regression
  Escenario: Añadir dos veces el mismo producto suma la cantidad
    Cuando añade al carrito estos productos:
      | categoría | subcategoría | producto   |
      | Men       | Tshirts      | Men Tshirt |
      | Men       | Tshirts      | Men Tshirt |
    Entonces el carrito contiene "Men Tshirt" con cantidad 2
