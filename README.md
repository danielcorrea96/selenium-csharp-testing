# selenium-csharp-testing

[![CI](https://github.com/danielcorrea96/selenium-csharp-testing/actions/workflows/ci.yml/badge.svg)](https://github.com/danielcorrea96/selenium-csharp-testing/actions/workflows/ci.yml)

Automatización web **E2E** con **Selenium 4**, **C# / .NET 10** y **Reqnroll** (BDD, sucesor de SpecFlow),
sobre la tienda de práctica [automationexercise.com](https://automationexercise.com).
Escenarios en Gherkin en español, page objects y CI con GitHub Actions.

## Qué demuestra

- **BDD con Reqnroll 3**: features en español, tablas de datos, `Esquema del escenario` y tags por dominio y nivel.
- **Page Object Model** limpio: localizadores privados, esperas explícitas y **sin aserciones en las páginas**;
  componentes reutilizables (la ventana "Added!" del carrito).
- **Inyección de dependencias** de Reqnroll: cada escenario recibe su propio navegador y sus páginas por constructor.
- **Ejecución en paralelo** por feature (NUnit) y Chrome headless.
- **Selenium Manager**: sin paquetes de ChromeDriver; el driver correcto se descarga solo.
- **Anuncios bloqueados** a nivel de DNS del navegador (`--host-resolver-rules`) para que no tapen la página.
- **Informe HTML de Reqnroll** con capturas de pantalla de los fallos, y resumen en cada ejecución de CI.
- **Convenciones comprobadas en CI**: `dotnet format`, analizadores con warnings como errores y tests de
  arquitectura con **ArchUnitNET** (ver [docs/CONVENTIONS.md](docs/CONVENTIONS.md)).

## Stack

| Componente | Versión |
|---|---|
| .NET | 10 (`global.json`) |
| Selenium WebDriver | 4.54 |
| Reqnroll | 3.3 (NUnit) |
| NUnit | 4.6 |
| AwesomeAssertions | 9.6 |
| ArchUnitNET | 0.13 |

Las versiones viven en `Directory.Packages.props` (gestión central de paquetes).

## Escenarios

| Feature | Escenarios |
|---|---|
| `cart/add-to-cart.feature` | Añadir productos de varias categorías, comprobar totales y vaciar el carrito · añadir con cantidad desde la ficha · añadir dos veces el mismo producto |
| `products/search-products.feature` | Búsqueda con varios términos · búsqueda sin resultados · filtro por categoría · filtro por marca |
| `account/login.feature` | Login con un correo no registrado muestra un error |

Un escenario se lee como una especificación:

```gherkin
@smoke
Escenario: Añadir productos de varias categorías y vaciar el carrito
  Cuando añade al carrito estos productos:
    | categoría | subcategoría | producto           |
    | Women     | Dress        | Sleeveless Dress   |
    | Men       | Jeans        | Soft Stretch Jeans |
  Entonces el carrito tiene 2 productos
  Y el total de cada fila es el precio por la cantidad
  Cuando el cliente elimina todos los productos del carrito
  Entonces el carrito está vacío
```

## Estructura

```
├── SeleniumCsharpTesting.slnx
├── Directory.Build.props          # .NET 10, nullable, analizadores, warnings = errores
├── Directory.Packages.props       # Versiones de NuGet
└── tests/WebShop.Tests/
    ├── Features/                  # cart/, products/, account/
    ├── StepDefinitions/           # Pasos (llaman a páginas y hacen aserciones)
    ├── Pages/                     # Page objects + Components/
    ├── Drivers/BrowserFactory.cs  # Chrome (headless, ventana, bloqueo de anuncios)
    ├── Support/                   # Hooks, configuración, modelos
    ├── Conventions/               # Tests de arquitectura y de features
    ├── appsettings.json           # URL base, headless, timeouts
    └── reqnroll.json              # Idioma de las features e informe HTML
```

## Cómo ejecutar

Necesitas el **SDK de .NET 10** y **Google Chrome**.

```bash
# Toda la suite (convenciones + E2E)
dotnet test

# Solo las comprobaciones rápidas, sin navegador
dotnet format --verify-no-changes
dotnet test --filter Category=Conventions

# Solo E2E, o solo los smoke, o una feature
dotnet test --filter "Category!=Conventions"
dotnet test --filter Category=smoke
dotnet test --filter Category=cart

# Ver el navegador
WebShop__Headless=false dotnet test --filter Category=smoke
```

El informe HTML queda en `tests/WebShop.Tests/bin/<Debug|Release>/net10.0/reports/reqnroll-report.html`
y las capturas de los escenarios fallidos en `.../screenshots/`.

## CI

[`.github/workflows/ci.yml`](.github/workflows/ci.yml) corre en cada push y PR, y cada día a las 07:00 UTC:

1. **Formato, compilación y convenciones**: `dotnet format`, build con warnings como errores y tests de convenciones.
2. **E2E en Chrome**: todos los escenarios en headless. Los que fallan se repiten una vez, porque la web de
   práctica falla a ratos; el job solo falla si vuelven a fallar. El resumen sale en la página de la ejecución y el
   informe de Reqnroll con las capturas se publica como artefacto (`reqnroll-report`).

## Historia

Este repositorio empezó en 2024 como `SeleniumWithC` (.NET 6, SpecFlow, ExtentReports y una colección de Postman).
En 2026 se migró a .NET 10 y Reqnroll (SpecFlow dejó de mantenerse), se rehízo con page objects y CI,
y la colección de Postman se quitó: las pruebas de API están en
[karate-api-testing](https://github.com/danielcorrea96/karate-api-testing).
