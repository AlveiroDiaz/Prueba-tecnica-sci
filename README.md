# Products API — Prueba Técnica SCI

API REST en **ASP.NET Core 8** para la gestión de Productos, con acceso a datos 100% basado en **Stored Procedures de SQL Server** y consumo de una **API pública de tasas de cambio** para convertir el precio de un producto a otra moneda.

## Contenido

- [Arquitectura](#arquitectura)
- [Stack técnico](#stack-técnico)
- [Cómo ejecutar el proyecto](#cómo-ejecutar-el-proyecto)
  - [Opción A: Docker Compose (recomendada)](#opción-a-docker-compose-recomendada)
  - [Opción B: manual, con SQL Server local](#opción-b-manual-con-sql-server-local)
- [Endpoints](#endpoints)
- [Ejecutar los tests](#ejecutar-los-tests)
- [Decisiones de diseño](#decisiones-de-diseño)

## Arquitectura

Solución organizada en capas (Clean Architecture simplificada), con inyección de dependencias en cada capa:

```
ProductsApi.sln
├── src/
│   ├── ProductsApi.Domain          → Entidades e interfaces del dominio (sin dependencias)
│   ├── ProductsApi.Application     → DTOs, servicios (casos de uso), validadores, mapeo, patrón Result
│   ├── ProductsApi.Infrastructure  → Acceso a datos con Dapper (Stored Procedures) y cliente HTTP externo
│   └── ProductsApi.API             → Web API (Controllers), middleware, Swagger
├── tests/
│   └── ProductsApi.Application.Tests → Tests unitarios de la capa de servicios (xUnit + Moq)
├── database/
│   ├── 01_CreateDatabase.sql
│   ├── 02_StoredProcedures.sql
│   └── 03_SeedData.sql (opcional)
├── Dockerfile                      → Build multi-stage de la API para contenedor
└── docker-compose.yml              → Levanta SQL Server + inicializa la BD + corre la API
```

Flujo de dependencias: `API → Application → Domain` y `Infrastructure → Application → Domain`. La API depende de abstracciones (`IProductService`, `IProductRepository`, `ICurrencyExchangeService`), nunca de sus implementaciones concretas.

## Stack técnico

| Capa | Tecnología |
|---|---|
| Framework | .NET 8 / ASP.NET Core Web API |
| Acceso a datos | Dapper + Microsoft.Data.SqlClient (100% Stored Procedures, sin EF Core) |
| Validación | FluentValidation |
| Mapeo | Métodos de extensión explícitos (`ProductMappingExtensions`) |
| Cliente HTTP externo | `IHttpClientFactory` + Polly (retry con backoff exponencial) |
| Documentación | Swagger / OpenAPI |
| Tests | xUnit + Moq |

## Cómo ejecutar el proyecto

Hay dos formas de levantar el proyecto. La opción A no requiere tener SQL Server instalado; la B sí.

### Opción A: Docker Compose (recomendada)

**Requisitos**: [Docker Desktop](https://www.docker.com/products/docker-desktop/) corriendo. No necesitas .NET SDK ni SQL Server instalados.

```bash
docker compose up -d --build
```

Esto levanta 3 contenedores, en orden:

1. **`sqlserver`** — SQL Server 2022 Developer Edition (gratuita), expuesto en `localhost:1433`.
2. **`db-init`** — espera a que `sqlserver` esté sano y ejecuta los 3 scripts de `database/` (crea la BD, los Stored Procedures y los datos de ejemplo). Termina y sale con código 0; es normal verlo como "Exited" en `docker ps`.
3. **`api`** — compila y corre la Web API, esperando a que `db-init` haya terminado. Publicada en `http://localhost:8080`.

Verifica que todo quedó arriba:

```bash
docker compose ps
```

La API queda en `http://localhost:8080` y Swagger UI en:

```
http://localhost:8080/swagger
```

La contraseña del usuario `sa` usada por los contenedores es `Products@Api2026` por defecto (variable `SA_PASSWORD`, ver `docker-compose.yml`); solo aplica dentro de tu Docker local, no se expone a nada externo. Puedes cambiarla exportando `SA_PASSWORD` antes de levantar el stack.

Para bajar todo (y borrar los datos del contenedor de SQL Server):

```bash
docker compose down -v
```

### Opción B: manual, con SQL Server local

**Requisitos**:
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (local, Express, Developer o LocalDB) con `sqlcmd` disponible
- (Opcional) [Azure Data Studio](https://azure.microsoft.com/products/data-studio) / SSMS para ejecutar los scripts SQL

**1. Base de datos** — ejecuta los scripts en `database/` **en orden**, contra tu instancia de SQL Server:

```bash
sqlcmd -S <tu_servidor> -i database/01_CreateDatabase.sql
sqlcmd -S <tu_servidor> -i database/02_StoredProcedures.sql
sqlcmd -S <tu_servidor> -i database/03_SeedData.sql   # opcional, datos de ejemplo
```

También puedes abrir cada archivo en SSMS / Azure Data Studio y ejecutarlo (`F5`) contra tu servidor.

Esto crea la base de datos `ProductsDb`, la tabla `dbo.Products` (`Id`, `Name`, `Description`, `Price`, `CreatedDate`) y los Stored Procedures `sp_Product_Create`, `sp_Product_GetAll`, `sp_Product_GetById`, `sp_Product_Update`, `sp_Product_Delete`.

**2. Configuración** — edita `src/ProductsApi.API/appsettings.json` (o mejor, usa user-secrets para no versionar credenciales) con tu cadena de conexión:

```json
{
  "ConnectionStrings": {
    "ProductsDb": "Server=localhost;Database=ProductsDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "ExchangeRateApi": {
    "BaseUrl": "https://open.er-api.com/v6/"
  }
}
```

> La API pública usada es [open.er-api.com](https://open.er-api.com) (tasas de cambio, gratuita y **sin API key**). No requiere configuración adicional.

Para no versionar la cadena de conexión real, puedes usar user-secrets:

```bash
cd src/ProductsApi.API
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:ProductsDb" "Server=localhost;Database=ProductsDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

**3. Ejecutar**:

```bash
dotnet restore
dotnet build
dotnet run --project src/ProductsApi.API
```

La API queda disponible en `https://localhost:{puerto}` y Swagger UI en `https://localhost:{puerto}/swagger` (el puerto exacto se imprime en consola al iniciar; también configurable en `src/ProductsApi.API/Properties/launchSettings.json`).

## Endpoints

### Productos (CRUD vía Stored Procedures)

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/products` | Lista todos los productos |
| GET | `/api/products/{id}` | Obtiene un producto por Id |
| POST | `/api/products` | Crea un producto |
| PUT | `/api/products/{id}` | Actualiza un producto |
| DELETE | `/api/products/{id}` | Elimina un producto |

Ejemplo `POST /api/products`:

```json
{
  "name": "Wireless Mouse",
  "description": "Ergonomic 2.4GHz wireless mouse",
  "price": 19.99
}
```

### Consumo de API externa (tasas de cambio)

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/exchangerates/{baseCurrency}` | Tasas de cambio actuales para una moneda base (ej. `USD`) |
| GET | `/api/products/{id}/converted-price?targetCurrency=EUR` | Precio del producto convertido a la moneda destino usando la tasa de cambio actual |

Este último endpoint es el **caso de uso real** que integra el CRUD de Productos con el consumo de la API pública: obtiene el producto desde la base de datos (Stored Procedure) y su precio en USD se convierte en vivo a la moneda solicitada.

Ejemplo probado contra el stack de Docker Compose:

```bash
curl "http://localhost:8080/api/products/1/converted-price?targetCurrency=EUR"
# {"id":1,"name":"Wireless Mouse","price":19.99,"baseCurrency":"USD","targetCurrency":"EUR","exchangeRate":0.867784,"convertedPrice":17.35,...}
```

## Ejecutar los tests

```bash
dotnet test
```

Incluye tests unitarios de `ProductService` (capa Application) con el repositorio simulado (Moq), cubriendo casos de éxito y de "no encontrado".

## Decisiones de diseño

- **Sin EF Core / Dapper**: el enunciado exige que toda operación de datos pase por Stored Procedures. Dapper mapea los resultados de los SPs a objetos sin generar SQL dinámico, cumpliendo el requisito de forma explícita.
- **Repository pattern** (`IProductRepository` / `ProductRepository`): aísla el acceso a datos; la capa Application solo conoce la abstracción.
- **Service layer** (`IProductService` / `ProductService`): concentra la lógica de negocio y validación, independiente de HTTP.
- **Result pattern** (`Result<T>`): los servicios devuelven un resultado explícito (éxito / no encontrado / error de validación) en lugar de lanzar excepciones para flujos esperados; los controllers traducen eso a códigos HTTP.
- **DTOs + mapeo explícito**: la API nunca expone la entidad de dominio directamente; el mapeo se hace con métodos de extensión simples (se evitó AutoMapper para no depender de una librería con licencia comercial en versiones recientes y una vulnerabilidad conocida en la 12.x, innecesaria para un mapeo tan simple).
- **FluentValidation**: valida los DTOs de entrada antes de llegar a la capa de negocio.
- **Adapter para la API externa** (`ICurrencyExchangeService`): aísla el detalle de `open.er-api.com` detrás de una interfaz, para poder cambiar de proveedor sin tocar el resto del código.
- **Typed HttpClient + Polly**: reintentos con backoff exponencial ante fallos transitorios de la API externa.
- **Middleware de manejo de excepciones**: captura errores no controlados y devuelve respuestas `ProblemDetails` consistentes.
- **Docker Compose de 3 servicios** (`sqlserver` → `db-init` → `api`, encadenados con `depends_on`/healthchecks): permite levantar todo el stack con un solo comando, sin depender de tener SQL Server instalado en la máquina del evaluador. Los scripts SQL que corre `db-init` son los mismos de `database/`, no hay una versión paralela.
