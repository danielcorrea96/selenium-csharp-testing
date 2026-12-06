# language: es
@products
Característica: Búsqueda y filtros del catálogo
  Como cliente de la tienda
  Quiero buscar y filtrar productos
  Para encontrar rápido lo que quiero comprar

  Antecedentes:
    Dado que el cliente está en la página de productos

  @smoke
  Esquema del escenario: Buscar "<término>" muestra "<producto>"
    Cuando busca "<término>"
    Entonces ve el título "Searched Products"
    Y entre los resultados está "<producto>"

    Ejemplos:
      | término | producto                           |
      | jeans   | Soft Stretch Jeans                 |
      | top     | Blue Top                           |
      | saree   | Cotton Silk Hand Block Print Saree |

  @regression
  Escenario: Buscar un producto que no existe no muestra resultados
    Cuando busca "producto-que-no-existe"
    Entonces ve el título "Searched Products"
    Y no ve ningún producto

  @regression
  Escenario: Filtrar por categoría muestra solo esa categoría
    Cuando filtra por la categoría "Women" y la subcategoría "Dress"
    Entonces ve el título "Women - Dress Products"
    Y entre los resultados está "Sleeveless Dress"

  @regression
  Escenario: Filtrar por marca muestra los productos de la marca
    Cuando filtra por la marca "Polo"
    Entonces ve el título "Brand - Polo Products"
    Y ve al menos un producto
