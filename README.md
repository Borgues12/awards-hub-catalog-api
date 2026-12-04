<p align="center">
  <img src="assets/awards-banner.jpg" alt="AwardsHub Catalog" width="720">
</p>

# AwardsHub Catalog (P1)

API de solo lectura que guarda y expone nominados y ganadores de los Oscars.
Primer prototipo de Awards Hub: funciona y se prueba solo, sin depender de otros.

**Stack:** .NET 11, PostgreSQL, EF Core (escritura), Dapper (lectura), Minimal APIs, xUnit, Testcontainers, NetArchTest.

## Arquitectura

```
  seed JSON                      cliente HTTP
      |                               |
      v                               v
 +-----------+     +---------------------------------+
 |  EF Core  |     |  Api (host delgado, endpoints)  |
 | escritura |     +---------------------------------+
 +-----------+                       |
      |                              v
      |            +---------------------------------+
      |            |  Catalog / Features (Dapper)    |
      |            |  solo SELECT -> DTOs            |
      |            +---------------------------------+
      |                              |
      v                              v
 +---------------------------------------------------+
 |        PostgreSQL  -  esquema "catalog"           |
 +---------------------------------------------------+
```

Reglas que sigue el proyecto:

- La lógica vive en una librería sin ASP.NET Core; la API solo registra rutas.
- EF Core escribe (migraciones y seed). Dapper solo lee.
- Los DTOs públicos están en `Contracts`, sin referencia a `Catalog`.
- Cada consulta es un Vertical Slice: una carpeta, una consulta, un endpoint.
- Estas reglas se validan automáticamente con pruebas de arquitectura.

## Estructura

```
AwardsHub.Catalog/                  dominio, persistencia (EF Core), consultas (Dapper)
  Domain/                           entidades, una por tabla
  Persistence/                      DbContext, migraciones, seed
  Features/                         ListCeremonies, ListEditions, GetEditionNominations
AwardsHub.Catalog.Contracts/        DTOs de lectura
AwardsHub.Catalog.Api/              host Minimal API, Program.cs, Seed/oscars-96-example.json
AwardsHub.Catalog.ArchitectureTests/  reglas de dependencias (NetArchTest)
AwardsHub.Catalog.IntegrationTests/   API + PostgreSQL real (Testcontainers)
docker/  docs/                      init SQL del esquema y recursos
```

## Inicio rápido

Requisitos: .NET SDK 11.0.100 y Docker.

```powershell
docker compose up -d
dotnet tool restore
$env:ASPNETCORE_ENVIRONMENT='Development'
dotnet tool run dotnet-ef database update --project AwardsHub.Catalog --startup-project AwardsHub.Catalog.Api
dotnet run --project AwardsHub.Catalog.Api -- --seed
dotnet run --project AwardsHub.Catalog.Api --urls http://localhost:5098
```

El seed es idempotente: ejecutarlo dos veces no duplica filas.

## Endpoints

| Método | Ruta | Devuelve |
|---|---|---|
| GET | `/ceremonies` | Ceremonias |
| GET | `/editions?ceremony={slug}` | Ediciones de una ceremonia |
| GET | `/editions/{id}/nominations` | Categorías, nominaciones, participantes y enlaces externos |

```powershell
curl.exe -s "http://localhost:5098/editions?ceremony=oscars"
```

Un empate se representa con varias nominaciones `is_winner = true` en la misma categoría.

## Pruebas

```powershell
dotnet test AwardsHub.Catalog.slnx
```

- **Arquitectura:** `Catalog` y `Contracts` sin ASP.NET Core, `Contracts` sin referencia a `Catalog`, Dapper confinado a `Features/`.
- **Integración:** contenedor PostgreSQL, migraciones, seed y llamadas HTTP; cubre empate, idempotencia y la restricción CHECK de participantes. Requiere Docker en ejecución.

## Notas

- Los datos del seed marcados como "Example" son de prueba, no verificados.
- Credenciales solo locales de desarrollo (`appsettings.Development.json`, `docker-compose.yml`).
- Fuera de alcance: escritura por API, autenticación, ingesta externa, caché.