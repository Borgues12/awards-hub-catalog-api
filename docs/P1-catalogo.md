# P1 — Catálogo de Premios (instrucciones para el agente)

> Lee este documento completo antes de actuar. Contexto general en `VISION.md`.

## ◆ Objetivo

	▸ Guardar ceremonias, ediciones, categorías, nominaciones, ganadores, obras y personas de los Oscars, y exponerlos por una API de **solo lectura**.
	▸ Los datos se cargan con un seed manual. No hay ingesta externa ni CRUD en este prototipo.

## ◆ Ficha

	▸ **Qué hace:** catálogo en PostgreSQL + endpoints de consulta de nominaciones por edición.
	▸ **Stack:** .NET (`net11.0`), PostgreSQL, EF Core (escritura), Dapper (lectura), Minimal APIs, xUnit, Testcontainers, NetArchTest.
	▸ **Datos de entrada:** seed JSON de una edición de Oscars.
	▸ **Esquema PostgreSQL:** `catalog`.
	▸ **Contrato que deja:** DTOs de lectura en `AwardsHub.Catalog.Contracts` y los endpoints descritos abajo.

## ◆ Reglas duras

	▸ **Un paso a la vez.** Al terminar cada paso: ejecuta su verificación, muestra la salida y **detente a esperar confirmación**. No adelantes pasos.
	▸ Todos los proyectos usan `net11.0`. Si un paquete no soporta esa versión, **avisa antes de cambiar nada**.
	▸ `AwardsHub.Catalog` y `AwardsHub.Catalog.Contracts` **no referencian ASP.NET Core** (ningún `Microsoft.AspNetCore.*`).
	▸ **Dapper nunca escribe.** Solo SELECT, solo sobre el esquema `catalog`.
	▸ EF Core se usa solo para escritura y migraciones.
	▸ Sin JOIN a otros esquemas. Sin Redis, Wolverine, Temporal, pgvector ni LLM: están fuera de alcance.
	▸ Minimal APIs. Cada feature (Vertical Slice) registra sus propios endpoints.
	▸ Nombres de entidades y columnas en inglés; tablas y columnas en `snake_case`.
	▸ Paquetes NuGet con versiones estables explícitas; indica cuáles instalaste.
	▸ No inventes datos del seed. Si no estás seguro de un dato, márcalo como ejemplo y avísalo.
	▸ Un commit por paso con mensaje convencional (`feat:`, `chore:`, `test:`).
	▸ Contraseñas locales de desarrollo solo en `appsettings.Development.json` y `docker-compose`; nada de credenciales reales.

## ◆ Estado actual

	▸ Solución creada con 5 proyectos, build limpio:
		▸ `AwardsHub.Catalog` (lógica: dominio, features, persistencia, consultas)
		▸ `AwardsHub.Catalog.Contracts` (DTOs de lectura públicos)
		▸ `AwardsHub.Catalog.Api` (host mínimo)
		▸ `AwardsHub.Catalog.IntegrationTests`
		▸ `AwardsHub.Catalog.ArchitectureTests`
	▸ Referencias: `Api` → `Catalog` y `Contracts`; `Catalog` → `Contracts`; tests → `Catalog` (`IntegrationTests` también → `Api`).

## ◆ Estructura esperada dentro de `AwardsHub.Catalog`

```
Domain/            (entidades y reglas)
Persistence/       (CatalogDbContext, configuraciones EF, migraciones, seed)
Features/
  Ceremonies/ListCeremonies/
  Editions/ListEditions/
  Editions/GetEditionNominations/
                   (cada feature: consulta Dapper + registro del endpoint)
```

## ◆ Modelo de datos (esquema `catalog`)

	▸ **ceremony**: id, name, slug (único), domain, venue, official_site.
	▸ **edition**: id, ceremony_id, year, starts_at (con zona horaria), status; único por (ceremony_id, year).
	▸ **category**: id, edition_id, name, expected_nominee_type, sort_order, canonical_category_id (nullable, sin uso).
	▸ **nomination**: id, category_id, is_winner, status (`active`, `withdrawn`, `disqualified`), note (nullable).
	▸ **nomination_participant**: id, nomination_id, person_id (nullable), work_id (nullable), role, sort_order. Restricción CHECK: exactamente uno de `person_id` / `work_id`. Claves foráneas reales.
	▸ **work**: id, type, title, year, original_title, short_description.
	▸ **person**: id, name, type (`individual` u `organization`).
	▸ **external_link**: id, entity_type, entity_id, source, external_id, url; único por (source, external_id).

### Reglas del modelo

	▸ Un empate = varias nominaciones con `is_winner = true` en la misma categoría.
	▸ La categoría usa el nombre estándar de su edición.
	▸ Historial de migraciones de EF en el esquema `catalog` (`__ef_migrations_history`).

## ◆ Endpoints (solo lectura)

	▸ `GET /ceremonies`
	▸ `GET /editions?ceremony={slug}`
	▸ `GET /editions/{id}/nominations`: categorías en orden, cada una con sus nominaciones, y cada nominación con sus participantes (rol, persona u obra, enlaces externos).

Los DTOs de respuesta viven en `AwardsHub.Catalog.Contracts`.

## ◆ Pasos

### Paso 0 — Verificar el punto de partida

	▸ Ejecutar `dotnet --list-sdks`, comprobar `TargetFramework` en los 5 `.csproj` y `dotnet build`.
	▸ **Verificación:** build limpio y los 5 proyectos en `net11.0`.

### Paso 1 — PostgreSQL local

	▸ `docker-compose.yml` en la raíz del repo con PostgreSQL, volumen, healthcheck y puerto local.
	▸ Script de inicio que cree el esquema `catalog`.
	▸ **Verificación:** `docker compose up -d` y listar esquemas (`\dn`) mostrando `catalog`.

### Paso 2 — Paquetes

	▸ `Catalog`: EF Core para PostgreSQL (Npgsql), Dapper.
	▸ `Catalog` o `Api` según corresponda: `Microsoft.EntityFrameworkCore.Design` y herramienta `dotnet-ef`.
	▸ Tests: xUnit, Testcontainers para PostgreSQL, NetArchTest.
	▸ **Verificación:** `dotnet build` limpio. Reportar si algún paquete no soporta `net11.0`.

### Paso 3 — Pruebas de arquitectura

	▸ `Catalog` y `Contracts` no dependen de `Microsoft.AspNetCore.*`.
	▸ `Contracts` no depende de `Catalog`.
	▸ El uso de Dapper está confinado a las clases de consulta de `Features/`.
	▸ **Verificación:** `dotnet test` en `ArchitectureTests` en verde.

### Paso 4 — Dominio y persistencia

	▸ Entidades, `CatalogDbContext` (esquema `catalog`), configuraciones, restricciones únicas y el CHECK del participante.
	▸ Migración inicial y aplicarla a la base local.
	▸ **Verificación:** listar tablas del esquema `catalog` y confirmar las restricciones (`\d catalog.nomination_participant`).

### Paso 5 — Seed

	▸ Comando de seed (por ejemplo, `dotnet run --project AwardsHub.Catalog.Api -- --seed`) que cargue desde un JSON una edición de Oscars acotada: 4 a 5 categorías, 3 a 5 nominados cada una, al menos una categoría con empate, nominaciones de obra y de persona, y algunos enlaces externos.
	▸ El seed es idempotente: ejecutarlo dos veces no duplica filas.
	▸ **Verificación:** ejecutar el seed dos veces y comparar conteos por tabla.

### Paso 6 — Endpoints de lectura

	▸ Los tres endpoints con Dapper, cada uno en su feature.
	▸ DTOs en `Contracts`.
	▸ **Verificación:** llamadas reales a los endpoints y revisión de la respuesta (incluido el empate).

### Paso 7 — Pruebas de integración

	▸ Testcontainers con PostgreSQL real: aplicar migraciones, seed, probar los endpoints con `WebApplicationFactory`.
	▸ Casos: respuesta completa de una edición, empate con dos ganadores, seed idempotente, rechazo de un participante con persona y obra a la vez (o con ninguno).
	▸ **Verificación:** `dotnet test` de toda la solución en verde.

### Paso 8 — Cierre

	▸ `README.md` con cómo levantar la base, aplicar migraciones, ejecutar el seed y ver los endpoints.
	▸ **Verificación:** seguir el README desde cero en una carpeta limpia.

## ◆ Fuera de alcance

	▸ Cualquier escritura por API, autenticación, ingesta externa, mensajería, caché, búsqueda de texto completo.
	▸ The Game Awards, IGDB, MusicBrainz, TMDB.

## ◆ Criterio de terminado

	▸ Una edición de Oscars cargada por seed, idempotente.
	▸ `GET /editions/{id}/nominations` devuelve categorías, nominaciones, participantes, obras y personas, con el empate representado.
	▸ Pruebas de arquitectura e integración en verde con PostgreSQL real.
	▸ README reproducible.

## ◆ Decisiones tomadas para P1

	▸ Migraciones: se aplican manualmente con `dotnet ef database update` (la decisión definitiva para despliegue queda para después).
	▸ Seed: comando propio, no se ejecuta al arrancar la API.
