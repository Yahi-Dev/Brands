# Prueba Técnica -- Backend (Senior Fullstack .NET Core + React)

Este repositorio contiene la resolución de la prueba técnica solicitada
para la posición **Senior Fullstack .NET Core + React**.

------------------------------------------------------------------------

## 📂 Estructura del proyecto

    brands/
      Brand.Api/             # Proyecto principal de la API (ASP.NET Core Web API)
      Brand.Domain/          # Entidades y DTOs de dominio
      Brand.Infrastructure/  # DbContext, configuración EF Core y migraciones
      Brand.Api.Tests/       # Proyecto de pruebas con xUnit
      docker-compose.yml     # Orquestación de servicios (Postgres + API)

------------------------------------------------------------------------

## 🚀 Requisitos previos

-   [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
-   [PostgreSQL](https://www.postgresql.org/) (si deseas correrlo localmente sin Docker)
-   [Docker Desktop](https://www.docker.com/) (para ejecutar con Docker Compose)

------------------------------------------------------------------------

## ⚙️ Configuración local (sin Docker)

1.  Restaurar paquetes NuGet:

``` bash
dotnet restore
```

2.  Crear la base de datos y aplicar migraciones:

``` bash
dotnet ef migrations add InitialCreate -p .\Brand.Infrastructure\Brand.Infrastructure.csproj -s .\Brand.Api\Brand.Api.csproj
dotnet ef database update -p .\Brand.Infrastructure\Brand.Infrastructure.csproj -s .\Brand.Api\Brand.Api.csproj
```

3.  Ejecutar la API:

``` bash
dotnet run --project .\Brand.Api\Brand.Api.csproj
```

4.  Probar el endpoint en Swagger:

👉 <http://localhost:5000/swagger>\
(o en el puerto que indique la consola, normalmente 5000/5001)

------------------------------------------------------------------------

## 🧪 Ejecución de pruebas

El proyecto incluye **xUnit** + **EF Core InMemory**.

Ejecutar:

``` bash
dotnet test .\Brand.Api.Tests\Brand.Api.Tests.csproj --collect:"XPlat Code Coverage"
```

Esto valida que el endpoint `/api/MarcasAutos` retorna correctamente al
menos tres marcas sembradas.

------------------------------------------------------------------------

## 🐳 Ejecución con Docker Compose

1.  Construir y levantar los contenedores:

``` bash
docker compose up --build
```

2.  Servicios levantados:

-   **db** → PostgreSQL (puerto `5433`)
-   **api** → .NET 8 API (puerto `8080`)

3.  Probar Swagger:

👉 <http://localhost:8080/swagger>

------------------------------------------------------------------------

## ✅ Buenas prácticas aplicadas

-   Uso de **EF Core con migraciones** y **seed** de datos.
-   **DTOs** para exponer datos en el controlador.
-   **AsNoTracking** en queries de solo lectura.
-   **xUnit con WebApplicationFactory** para pruebas de integración
    reales.
-   **Docker Compose** con healthcheck y variables de entorno para la
    cadena de conexión.
-   **Swagger** habilitado para documentar y probar endpoints.
-   Migraciones aplicadas automáticamente al iniciar la API en Docker.

------------------------------------------------------------------------

## 📌 Endpoints principales

-   **GET** `/api/MarcasAutos` → Retorna todas las marcas de autos
    registradas (semilla: Toyota, Honda, Ford).

Ejemplo de respuesta:

``` json
[
  { "id": 1, "nombre": "Toyota" },
  { "id": 2, "nombre": "Honda" },
  { "id": 3, "nombre": "Ford" }
]
```

------------------------------------------------------------------------

## 👨‍💻 Autor

Prueba técnica desarrollada por **Yahinniel A. Torres Vasquez** para la posición
**Senior Fullstack .NET Core + React**.
