# Awards Hub — Visión

> Documento general. El stack indicado es el **actual** y puede cambiar; cada cambio se registra como ADR corto.

## ◆ Qué es

	▸ Plataforma que centraliza nominados y ganadores de premios de música, series, películas y videojuegos.
	▸ Une ese catálogo con el seguimiento personal del usuario y genera recomendaciones, quinielas y resultados en vivo.
	▸ Se construye como **prototipos independientes** (un repo cada uno) que al final se unen en una sola web.

## ◆ Alcance inicial

	▸ Ceremonias: Oscars y The Game Awards (empezando por Oscars).
	▸ Un prototipo a la vez; cada uno funciona y se prueba solo.

## ◆ Stack común

	▸ Lenguaje: C# sobre .NET.
	▸ Base de datos: PostgreSQL (fuente de verdad).
	▸ Escritura: EF Core. Lectura: Dapper (nunca escribe).
	▸ API: Minimal APIs.
	▸ Contenedores: Docker + docker-compose.
	▸ Pruebas: xUnit + Testcontainers; NetArchTest para reglas de dependencias.
	▸ Logs: Serilog.

## ◆ Reglas compartidas

	▸ Lógica en una librería de clases sin ASP.NET Core; el host es delgado.
	▸ Estructura interna igual en todos: `src/Modulo/` y `src/Host/`.
	▸ Un esquema de PostgreSQL por prototipo; sin JOIN entre esquemas.
	▸ Mismos nombres de entidades en todos: edition, category, nomination, work, person.
	▸ Cada prototipo trae su propio seed y no depende de otro para funcionar.
	▸ Todo proceso de ingesta o consumo es idempotente.

## ◆ Repositorios

	▸ `awards-hub-docs`: este documento, un doc por prototipo y el seed compartido.
	▸ `ah-p1-catalogo` ... `ah-p8-orquestacion`: un prototipo cada uno.
	▸ `awards-hub`: la solución final (unión).

---

## ◆ Prototipos

### P1 — Catálogo de Premios

	▸ **Objetivo:** guardar ceremonias, ediciones, categorías, nominaciones, ganadores, obras y personas, y exponerlos por API de lectura. Sirve para saber quién fue nominado y quién ganó en cada edición. Los datos se cargan con un seed manual de Oscars.
	▸ **Stack:** .NET, PostgreSQL, EF Core, Dapper, Minimal APIs.
	▸ **Esquema:** `catalog`.

### P2 — Ingesta de Datos

	▸ **Objetivo:** llenar y mantener el catálogo automáticamente desde fuentes externas, sin carga manual. Reconoce la misma obra o persona en varias fuentes, manda los casos dudosos a una cola de revisión que se resuelve por endpoint admin, y registra cada ejecución. Reejecutarla no duplica datos.
	▸ **Stack:** .NET Worker, HttpClient con reintentos (Polly o equivalente), PostgreSQL con jsonb, Minimal API admin.
	▸ **Fuentes:** Wikidata y TMDB primero; IGDB y MusicBrainz después.
	▸ **Esquema:** `ingestion` (escribe en `catalog` por contrato o evento).

### P3 — Mensajería y Outbox

	▸ **Objetivo:** que un módulo avise a otro cuando ocurre algo (por ejemplo, "nominado ingestado") sin perder ni duplicar mensajes, aunque algo falle a mitad del proceso.
	▸ **Stack:** Wolverine, PostgreSQL, EF Core.
	▸ **Esquema:** `messaging`.
	▸ **Eventos:** NomineeIngested, WinnerAnnounced, UserWatchedItem, GalaStarted.

### P4 — Seguimiento Personal

	▸ **Objetivo:** que el usuario marque obras como vistas, jugadas o escuchadas y consulte su progreso por edición (por ejemplo, 6 de 10 nominados vistos).
	▸ **Stack:** .NET, PostgreSQL, Redis (caché del progreso), identidad simple.
	▸ **Esquema:** `tracking`.
	▸ **Por definir:** proveedor y flujo de identidad.

### P5 — Maratones y Playlists

	▸ **Objetivo:** generar una lista ordenada de obras nominadas según lo que el usuario necesita (tiempo disponible, orden, solo lo no visto) y explicar por qué se recomienda cada una.
	▸ **Stack:** PostgreSQL con pgvector, embeddings, LLM por API, caché de respuestas.
	▸ **Esquema:** `recommendations`.
	▸ **Por definir:** proveedor de embeddings y de LLM, con presupuesto. ML.NET queda para cuando haya suficientes usuarios.

### P6 — Quinielas y Ranking

	▸ **Objetivo:** que los usuarios predigan los ganadores antes de la gala, con bloqueo automático al iniciar (y ajuste manual por admin), y que compitan en un ranking por aciertos. Sin premios en dinero.
	▸ **Stack:** .NET, PostgreSQL, Redis (ranking).
	▸ **Esquema:** `predictions`.

### P7 — Gala en Vivo

	▸ **Objetivo:** cuando un admin confirma un ganador, que llegue al instante a todos los clientes conectados y actualice las quinielas.
	▸ **Stack:** .NET Worker, SignalR, Redis (backplane) y Redis Streams.

### P8 — Orquestación (opcional)

	▸ **Objetivo:** convertir la ingesta en un proceso largo que ingesta, resuelve entidades, espera días la revisión humana y luego publica, retomando donde quedó.
	▸ **Stack:** Temporal.
	▸ **Se hace solo si** el flujo simple de P2 presenta problemas reales.

### Final — Unión

	▸ **Objetivo:** reunir todos los prototipos en una sola solución con dos hosts: Api (HTTP y tiempo real) y Worker (ingesta, mensajería, LLM).
	▸ **Stack:** monolito modular, `git subtree` para traer cada repo, CI/CD con Docker en Linux.
	▸ **Se añade aquí:** API pública con claves y límite de tasa, búsqueda de texto completo, panel admin con auditoría y notificaciones.

---

## ◆ Restricciones

	▸ Respetar términos de uso, atribución y límites de tasa de TMDB, IGDB y MusicBrainz.
	▸ Verificar licencias para uso comercial antes de lanzar.
	▸ Cumplir protección de datos personales (Ecuador y, si aplica, GDPR).
	▸ Redis es efímero: todo lo que guarda debe poder regenerarse desde PostgreSQL.
	▸ Todo uso de LLM: cachear, limitar, validar la salida y registrar modelo y prompt.

## ◆ Decisiones pendientes

	▸ Proveedor de identidad.
	▸ Proveedor de embeddings y de LLM.
	▸ Canales de notificación.
	▸ Quién ejecuta las migraciones al desplegar.
	▸ Categoría canónica entre ediciones.
	▸ Disponibilidad por plataforma de streaming y región (Ecuador incluida).
