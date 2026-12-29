# Convenciones — selenium-csharp-testing

> **Fuente única de verdad** de las reglas de este proyecto. `CLAUDE.md` solo apunta aquí.
> Cambiar una regla = editar este archivo (y, si está automatizada, su comprobación).

## 1. Lenguaje y estilo
- C# sobre **.NET 10** (`global.json`). Opciones comunes en `Directory.Build.props`:
  `Nullable`, analizadores `latest-recommended` y **warnings como errores**.
- **Todas las versiones de NuGet en `Directory.Packages.props`** (gestión central); los `.csproj` no llevan versiones.
- Features en Gherkin **en español** (`# language: es`: Característica, Escenario, Dado, Cuando, Entonces).
  Código (clases, métodos, variables) en inglés; comentarios y documentación en español.
- Formato: UTF-8, LF, sin espacios finales, 4 espacios en C# y 2 en JSON/YAML/features (`.editorconfig`).

### Qué verifica cada herramienta
| Regla | Comprobación |
|---|---|
| Formato y estilo de C# (`.editorconfig`) | `dotnet format --verify-no-changes` |
| Sin warnings, usings sin usar, analizadores de NUnit | `dotnet build` (`TreatWarningsAsErrors`) |
| Los page objects no hacen aserciones (no usan NUnit, AwesomeAssertions ni Reqnroll) | `ArchitectureConventionsTests.PagesDoNotAssert` |
| Los pasos no usan Selenium directamente | `ArchitectureConventionsTests.StepsDoNotUseSeleniumDirectly` |
| Los localizadores (`By`) solo están en `Pages/` | `ArchitectureConventionsTests.LocatorsLiveOnlyInPages` |
| Clases de `Pages/` terminan en `Page` o `Component` | `ArchitectureConventionsTests.PageObjectsAreNamedPageOrComponent` |
| Clases de `StepDefinitions/` terminan en `Steps` y llevan `[Binding]` | `ArchitectureConventionsTests.StepClassesAreBindingsNamedSteps` |
| Sin `Thread.Sleep` ni `Task.Delay` | `SourceConventionsTests.NoFixedWaits` |
| Sin esperas implícitas | `SourceConventionsTests.NoImplicitWaits` |
| Sin XPath absolutos (`/html/...`) | `SourceConventionsTests.NoAbsoluteXPath` |
| Sin URLs escritas en código ni features (solo en `appsettings.json`) | `SourceConventionsTests.NoHardcodedUrls` |
| Features en `Features/<dominio>/<kebab-case>.feature` | `FeatureConventionsTests.FeatureFilesAreKebabCaseInsideADomainFolder` |
| Primera línea de cada feature: `# language: es` | `FeatureConventionsTests.FeaturesAreWrittenInSpanish` |
| Cada feature lleva el tag de su carpeta (`Features/cart` → `@cart`) | `FeatureConventionsTests.EveryFeatureIsTaggedWithItsDomainFolder` |
| Cada escenario lleva exactamente un nivel: `@smoke` o `@regression` | `FeatureConventionsTests.EveryScenarioHasExactlyOneLevelTag` |

Todo lo anterior corre sin navegador con `dotnet format --verify-no-changes && dotnet test --filter Category=Conventions`
y en el job "Formato, compilación y convenciones" de CI.

## 2. Estructura
```
tests/WebShop.Tests/
├── Features/<dominio>/      # .feature en español, un directorio por área (cart, products, account)
├── StepDefinitions/         # Pasos finos: llaman a page objects y hacen las aserciones
├── Pages/                   # Page objects: localizadores + acciones + lectura de datos
│   └── Components/          # Piezas reutilizables entre páginas (p. ej. la ventana del carrito)
├── Drivers/                 # Creación del navegador
├── Support/                 # Hooks, configuración y modelos (records)
└── Conventions/             # Tests que comprueban este documento
```
- **Reutilizar antes de crear:** buscar un paso o un método de página parecido antes de añadir uno nuevo.
- Un page object por página; si una pieza aparece en varias páginas, va a `Components/`.

## 3. Page objects
- Heredan de `BasePage`. Navegan con rutas relativas (`GoTo("/products")`), nunca con URLs completas.
- Localizadores `private static readonly By`. Preferencia: `data-qa` / `id` > CSS > XPath relativo
  (solo cuando hay que buscar por texto).
- Esperas siempre explícitas con los helpers de `BasePage` (`Visible`, `Click`, `WaitUntilHidden`).
- **Sin aserciones:** devuelven datos (`string`, `CartLine`, listas) y el paso decide.

## 4. Escenarios
- Un comportamiento por escenario; escenarios independientes (cada uno abre su propio navegador
  y empieza con el carrito vacío). Las features corren en paralelo (`Support/AssemblyInfo.cs`).
- Tags: dominio en la feature (`@cart`, `@products`, `@account`) y nivel en cada escenario (`@smoke` / `@regression`).
  Reqnroll los convierte en categorías de NUnit: `dotnet test --filter Category=smoke`.
- Datos variables con `Esquema del escenario` + `Ejemplos` o con tablas.
- Aserciones con AwesomeAssertions (`Should()`), sobre datos estables de la web (nombres, títulos, precios × cantidad).

## 5. Configuración y secretos
- `appsettings.json` (sección `WebShop`) con valores por defecto; se sobrescriben con variables de entorno
  `WebShop__Clave` (p. ej. `WebShop__Headless=false`).
- No hay credenciales: el escenario de login usa un correo aleatorio de `example.com`.
- Nunca subir `.env`, rutas locales, binarios, `bin/`, `obj/`, informes ni los `.feature.cs` generados (`.gitignore`).

## 6. Git y CI
- Commits con Conventional Commits (`feat:`, `fix:`, `ci:`, `docs:`, `chore:`), en español.
- Ramas cortas y PR a `main`; CI en verde antes del merge.
- CI: job `conventions` (formato + compilación + convenciones) bloquea; job `e2e` corre después
  y también cada día a las 07:00 UTC. El informe HTML de Reqnroll y las capturas de fallos quedan como artefacto.
- E2E: los escenarios que fallan se repiten **una vez** en el mismo job (la web de práctica falla a ratos);
  el job solo falla si vuelven a fallar, y el resumen muestra los dos intentos.
