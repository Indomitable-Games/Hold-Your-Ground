# Project Conventions

Team reads code fluently. Optimize for that — not for explaining the obvious.

This file is generic: it applies to every project that uses it and is copied between them unchanged, so it never names an app, a database, a server or a business feature. Anything specific to one app (which schemas and databases it owns, its authorization policies, its scheduled jobs, which other apps share its data, deploy order, a game's phases and content types) lives in a `<ProjectName>.md` file next to this one, named after the project (the server project's name for a web app, the root namespace for a Unity game). Read that file before working; where it's more specific than this one, it wins. Add new app-specific rules there, not here.

It covers several kinds of project. **All projects** applies everywhere. Then read only the sections for the stacks the project uses:

| Project | Sections |
|---|---|
| Blazor Web App (server + WebAssembly client) | All projects, .NET server, Blazor client |
| .NET MAUI Blazor Hybrid app | All projects, Blazor client, plus .NET server if it ships an API |
| Unity game | All projects, Unity |

Named tools below (Radzen, NSwag, Serilog, Newtonsoft.Json, Cinemachine, TextMesh Pro) are the actual choices of the projects that use this file, kept concrete because the detail is more useful than a vague placeholder.

---

# All projects

## Git
- Never stage, commit, or push unless explicitly asked. That includes `git add`, `git rm`, and `git mv` — move/rename files with a plain filesystem move and leave staging to the user.

## String formatting
- Interpolate: `$"{variable} rest of string"`. No `string.Format`, no `+` concatenation, and no comma-delimited structured-logging placeholders (`logger.LogWarning("User {Email} is locked out.", email)`) — this applies to log calls (`logger.Log*`, `Debug.Log*`) too, not just plain strings.

## Dates
- Every dev-facing date is `yyyy-MM-dd` (`2026-09-16`) so it sorts numerically: comments, TODOs, SQL headers, file and folder names, docs, commit/PR text. Never `9/16/2026`, `16-09-2026`, or `Sep 16`.
- File names that carry a date lead with it: `2026-09-16_<Name>.sql`, not `<Name>_2026-09-16.sql`.
- Generated names (EF migration IDs like `20260916123045_Name`) are exempt — they're already sortable.
- User-facing dates in the UI follow whatever format the page needs; this rule is for developers.
- The current time is always `DateTime.Now`, the server's local time, never `DateTime.UtcNow`, `DateTimeOffset.UtcNow` or a UTC time converted to a zone. Every stored date (`DateAdded`, `DateModified`, log rows) and every comparison uses it, so one table never mixes UTC and local times. `TimeZoneInfo` is only for converting a time that is in another zone (an account's local send time) to server time.

## Null checks
- Never use the null-forgiving operator (`value!`, `value!.Value`, `result.Error!`) in code that runs. A `!` makes the next developer ask whether whoever wrote it checked correctly; an explicit check answers that. Check explicitly and decide what null means at that spot:
  - Use the value through a pattern: `if (drop.TemplateId is not int templateId) return Failed("The drop has no template.");`, then use `templateId`.
  - Or fail with a message that says what was missing: `transaction.Connection ?? throw new InvalidOperationException("...")`.
- Don't rely on an earlier check the compiler can't see (a property like `IsReady` that implies a value isn't null). Check the value itself, so the code stays safe when that property changes.
- The exception is an EF lambda that EF translates to SQL and never runs, like `.ThenInclude(parent => parent!.SegmentTemplate)`. A null there becomes a LEFT JOIN, not an exception, so keep the `!`: it reads more clearly than a workaround.
- Unity objects are the other exception: see Unity → Null checks on Unity objects.

## Comments & naming
- Default: no comment. The team reads code fluently; most things you'd want to comment don't need it. If a name needs a comment to be understood, rename it instead (`LegacyBillingUrl`, not `SiteUrl` + "the legacy billing site").
- Never write a comment that:
  - restates the name, the type, or the code below it (`/// The reporting site URL` on `ReportingSiteUrl`).
  - walks through how the code works, or gives the format/layout it produces. The reader can read the code.
  - explains where a value is used elsewhere, or background the reader doesn't need at this spot ("also serves the product images", "the page reads this").
  - documents a property, class, region, or settings group just because it's there.
- A comment is only for something the code can't say: a business rule that looks arbitrary, a workaround, a footgun, why something non-obvious is the way it is.
- Fields, properties, classes, records and enums: a short inline `//`, at the end of the line or just above it, saying why it exists or what isn't obvious (`public int EmailQuota { get; set; } // records, not dollars`). Never XML.
- A column holding another system's ID with no foreign key in this database says so: which system and table it points at, and why it's kept (`public int? CatalogItemId { get; set; } // Catalog.dbo.Item, another app's database, so no FK; picks the item's artwork`).
- Names that are part of a contract the compiler can't see get a `//` saying so, because renaming them silently breaks something: a route an external service calls, a JSON key, a Unity Animation Event or button target, an Input Action name.
- Functions are the only place for XML, so the note shows when hovering the call from another file in Visual Studio. A comment about a function is never `//` above it: it's XML, or the name is made clear enough to drop it (`RevertSettingsToDefault`, not `RevertSettings` + a comment). Use only the tag that fits:
  - What it returns: `/// <returns>True when the order had no lines left, so it was deleted too.</returns>`, with no empty `<summary>` beside it.
  - A confusing parameter: `/// <param name="customerId">Null for the shared default.</param>`.
  - Anything else about it: `/// <summary>...</summary>`.
  - Never leave empty `<summary>`, `<param>` or `<returns>` tags (the Visual Studio `///` stub).
- Inside a function body, `//` as usual.
- Typos in identifiers, folder names, and JSON keys are bugs. Fix them when touched.
- Before finishing, reread every comment you added and delete or fix the ones that fail these rules.
- Don't narrate that you (an AI) changed something or why you chose an approach — that goes in the commit message or PR description, never in the file.
- TODOs can be multi-line for genuinely unfinished work (a stub third-party integration class, an item behaviour that isn't wired up yet).
- AI-generated responses in chat/PRs: brief. No restating the task, no "Summary" essays.

## `this.`
- Don't qualify members with `this.` — `Ok(...)`, `User`, `Upsert(...)`, not `this.Ok(...)`. The only times it belongs are when the compiler needs it: calling an extension method on the current instance (`this.ExceptionProblem(...)`, `this.LogErrorWithDb(...)` from inside a class that *is* the logger), or disambiguating a field from a same-named parameter/local (`this.name = name`).

## Namespaces
- File-scoped: `namespace Project.Area;`. Never the block form (`namespace X { ... }`), except where an old Unity editor forces it (see Unity → Namespaces).
- Must exactly mirror the physical folder path — no exceptions for hand-written code. If a namespace doesn't match its folder, that's a bug: fix it, don't leave a comment questioning it.
- Generated code (the NSwag client, EF migrations) and third-party code are exempt — they aren't hand-edited to match.

## Regions
- Wrap large logical groupings in `#region WhatThisGroupIs` / `#endregion`, named for the concern (not "Setup", "Stuff"). Nesting regions inside a class is fine (a settings/config static class grouping its properties by source is a good example).
- Applies to any large class/method — `Program.cs` groups into `InitAppSettings`, `API`, `Singletons Services and DBs`, `app crash logging and global error handling`; a Unity scene controller into `Prefab references`, `Scene build`, `Spawn area`; a unit into `Movement`, `Combat`, `RTS commands`.

## Interfaces, models, enums
- An interface with exactly one implementation lives in the *same file* as that implementation. The split into separate files earns its keep only once a second real implementation exists (a test double doesn't count).
  - This colocation is scoped to the interface + its one implementation. A `DbContext` the implementation depends on stays in its own file.
- An enum isn't a model just because a method needs to communicate an outcome. If a caller only ever needs "did this work," return `bool`/`Task<bool>`. Reach for an enum when a caller genuinely needs to branch on more than pass/fail.
- Any string that can only hold one of a known set of values is an enum. Values that come from outside (another system's keys, a JSON file) are parsed into the enum where they enter, and an unknown value is an error. Display labels stay strings; code that branches or filters uses the enum, never the label.
- Prefer `readonly struct`/`record` for small value types passed between layers.

## Dead code & optionality
- Delete commented-out code, unused fields, and second code paths nothing selects (an in-memory database option, an alternate provider, a legacy-input fallback). If it isn't reachable, it's noise that still has to be read.
- Only build the configuration/provider switch a running environment actually needs.
- Don't extract a private helper for something called exactly once just to give it a name; keep it inline in the method that reads top-to-bottom. Extract when it's genuinely called from more than one place.

## Dependency injection
- Primary constructors everywhere — services, controllers, interceptors, factories. Not classic `private readonly` field + constructor-body assignment.
- Injected parameters start with `_` (`IOrderService _orders`, `ILogger<OrderService> _logger`), so a service reads differently from a local or a method parameter. This is for constructor DI only, not a record's or DTO's primary constructor. When you touch a class that doesn't follow it yet, rename all of its injected parameters at once.
- Prefer a factory over a single shared instance for anything that isn't safe/efficient to share across threads or requests — `IDbContextFactory<T>` for DB contexts, `IHttpClientFactory` for HTTP clients.
- Static classes that hold shared state (a logger, config values, a loaded content database) get that state set once, at the startup step where the class becomes usable — a `SetLogger(...)`/`Initialize(...)` pattern called from `Program.cs` (or the game's bootstrap). Don't let a static run with a null logger or database because nobody wired it up. Never a static "Globals" grab-bag.

## Extensions vs Utilities
- `Extensions/`: a class that extends an existing type — a C# `this`-parameter extension method (a `LoggerExtensions` class), or a class that overrides a framework hook to change existing behavior (an EF `SaveChangesInterceptor` override).
- `Utilities/`: plain static helper classes with no such relationship — pure static methods/state (a settings/config static class, an error-alerting helper, JSON options, a data-up runner, a geometry helper).
- Web apps keep both under `GlobalWorkflow/`; Unity games under `Shared/`. If a class doesn't fit its folder under this rule, move it.

---

# .NET server (ASP.NET Core, EF Core, PostgreSQL or SQL Server)

- Home-lab apps run on PostgreSQL (`Npgsql.EntityFrameworkCore.PostgreSQL`); others on SQL Server. The project file says which. Where these rules say `dbo`, read the provider's default schema: `public` on PostgreSQL.

## Program.cs
- Endpoints never live here. Every API route is a controller action — no `app.MapGet(...)`/`app.MapPost(...)` lambdas standing in for a controller, even a tiny one-off.
- A one-off startup step (migrating and seeding the schema that holds `AppSettings`, loading those settings before the rest of `Main` runs) stays inline in `Main`, inside whichever region it belongs to — not pulled into a private helper named after that database/schema. Extract a method only for something called from more than one place — `AddDatabaseService`/`ConfigureDbContext` earn it because every schema's registration goes through them.

## Folder structure
- `Data/<Server>/<Database>/<Schema>/Entities/` — one folder tree per SQL schema.
  - `<Server>`: which physical SQL server this database lives on.
  - `<Database>`: logical database name.
  - `<Schema>`: SQL schema; owns its own `DbContext`, its database service(s) (see Data access services below), an `Entities/` folder, and a `Ups/` folder (see Data-Up types below).
- `Data/GlobalEntities/` — the shared base every schema depends on: `IBaseEntity`, `DataMigrationHistory`. Not tied to any one server/database/schema.
- `Data/DataUp.cs` — the shared `BaseUp<TContext>`/`IDataUp` base every schema's Up classes inherit.
- `Workflows/<Feature>/` — backend feature-specific services and controllers live under the feature name, with a `Models/` subfolder for that feature's own DTOs/enums (e.g. `Workflows/Authentication/AccountController.cs`, `Workflows/Authentication/Models/`).
- `GlobalWorkflow/<Category>/` — cross-cutting shared code, one folder per category (see Extensions vs Utilities).

## IIS hosting config
- Only for IIS-hosted projects — skip it for anything deployed elsewhere.
- `<Project>/IISConfig/` holds the server project's `web.config` per environment as `web.<env>.config` (`web.dev.config`, `web.stg.config`, `web.prod.config`), each wired up in the csproj as `<Content Update="IISConfig\web.<env>.config"><CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory></Content>`.
- Why: IIS only reads a file named `web.config`, and `dotnet publish` regenerates one on every run, so a hand-edited one at the project root is silently clobbered. The tracked per-environment files ride along in the publish output, and that environment's deploy step copies the right one over the generated `web.config`.

## Schemas
- An app only migrates schemas it owns. Anything owned by another app or a legacy system is registered with `useMigrations: false`, and cross-schema entity references use `ExcludeFromMigrations()`. The project file lists which schemas and databases this app owns and which it only reads or writes.
- A schema shared by several apps is owned (migrated) by exactly one of them; the others run their Ups against it but never migrate it. When a change touches a shared schema, deploy its owner first. The Up runner skips (and logs) rather than re-running Ups if a tracking table it expects isn't there yet.
- Each app logs to its own schema and migrates that log schema first thing at startup, so DB logging works before anything else runs.
- Don't add anything to a database's default schema (`dbo`/`public`); a new concern gets its own schema.
- Legacy and other apps' tables keep their names; other systems depend on them.
- `dotnet ef` runs `Program.Main`, so startup migrations must not run at design time: guard them (a build flag or `EF.IsDesignTime`). The project file says which guard this app uses.

## Entities
- Implement `IBaseEntity`. `[Table("Name", Schema = "SchemaName")]`.
- Class name and file name match the table name, except entities are singular: a plural table keeps its trailing plural, the entity drops it (`[Table("Customers")]` → `class Customer` in `Customer.cs`). Everything else matches exactly, prefixes and casing included (`[Table("Log_GenericErrorLog")]` → `Log_GenericErrorLog`, `[Table("ImportSales")]` → `ImportSale`). For a legacy table or one another app owns, rename the class/file to match. Never rename the table.
  - Exception: audit/tracking tables get a `__` prefix so they sort to the top of their schema next to `__EFMigrationsHistory`; the class keeps the unprefixed name. `DataMigrationHistory` maps to `<Schema>.__DataMigrationHistory` in every schema.
- `[Key]` on the ID; `required` on non-nullable required properties.
- `[StringLength(n)]` on every string column.
- Properties match the table's columns 1:1 (plus navigations). No calculated or helper properties.
- Methods are fine when they're standard to that entity and work only on it (and what's loaded on it): converting it to its DTOs (`line.ToOrderLineDto()`, `order.ToDetail(rules)`), reading or setting its own fields (`order.TotalFor(category)`, `line.SetQuantity(quantity, user)`), small rules about it (`line.IsBackordered()`), a factory (`OrderLine.New(...)`). Never a query, a context, or a service call.
- Entities sharing a base class (an order's lines and a saved cart's lines) put the shared methods on the base; each entity adds its own fields to a shared converter with `with`.
- Standard audit fields on every entity: `IsActive`, `AddedBy`, `DateAdded`, `ModifiedBy` (nullable), `DateModified` (nullable).
- Join tables: `<A><B>Map` naming, both sides `required` nav properties, configured via Fluent API in the context (`OnModelCreating`), not data annotations, for relationships/cascade behavior.
- No JSON, comma-separated lists or other serialized values in a column. A set of name/value settings gets its own child table, one row per setting (e.g. `OrderLineOptions`: `OrderLineId`, `OptionType`, `OptionValue`); a list gets one row per item.
- Don't store a value that's already stored elsewhere (a product's category on an order line when the product already has it). Read it from where it lives.
- Store enums by name, not number, so a table reads on its own: `configurationBuilder.Properties<TEnum>().HaveConversion<string>().HaveMaxLength(50)` in the context's `ConfigureConventions`. Seed scripts write the name.
- Enum-valued columns follow All projects → Interfaces, models, enums (`OptionType` is `OrderOptionType`, not `string`).

## DbContext
- One context per schema (e.g. `<Database><Schema>Context`). `HasDefaultSchema(...)` in `OnModelCreating`.
- Each schema owns its own migrations *and* its own migration history: `<Schema>.__EFMigrationsHistory`, living in that schema — never a shared `dbo.__EFMigrationsHistory` for every context in the database. Only `dbo` contexts use `dbo.__EFMigrationsHistory`. The schema passed to `AddDatabaseService` must match the context's `HasDefaultSchema(...)`.
- Identity-backed contexts extend `IdentityUserContext<TUser>`.
- If the schema uses Ups (almost always), the context must also declare `DbSet<DataMigrationHistory> DataMigrationHistory { get; set; }`. Without it, `DataUpRunner` can't find the tracking table and every Up re-runs on every startup instead of once.

## Data access services
- Every database read and write lives in a database service next to its schema's context. Nothing else touches a context: controllers, feature services (`Workflows/<Feature>/Services/`), jobs and components call a database service's interface, and never inject `IDbContextFactory<T>`, a `DbContext`, or build a query themselves.
- Database services only do database work: query, save, and convert entities to DTOs. Business workflows that also call APIs, other systems or several schemas are feature services that call the database services.
- One schema usually has one service: `I<Database><Schema>` + `<Database><Schema>`, both in one `<Database><Schema>.cs` file next to the context.
- A schema big enough to need more is split by area into several services in a `Services/` folder under the schema, each with its own interface (`Data/<Server>/<Database>/Sales/Services/<Database>SalesOrders.cs`, `...Customers.cs`, `...Returns.cs`). Callers inject only the ones they use. Don't use `partial` classes to split one service across files.
- A helper about one object goes on that object, so a call reads as what it acts on: the entity (see Entities), a rules model (`method.ShippingProblem(address, now)` on `ShippingMethodRules`), a DTO (`address.IsPoBox()` on `AddressDto`), or an extension for a framework type (`date.FirstOfMonth()`, `entity.Touch(user)` in `GlobalWorkflow/Extensions/`).
- Only database work more than one of those services needs goes in a shared static class in the same folder (`<Database><Schema>Helpers`, `internal static`), imported with `using static`. Each takes the context its caller is already working in; it never creates its own. A helper only one service uses stays a `private static` in that service.
- Primary constructor injects `IDbContextFactory<TContext>` (not the context directly).
- Every method opens/disposes its own context: `await using var context = await _contextFactory.CreateDbContextAsync();`.
- Register in `Program.cs` with a shared helper:
  `AddDatabaseService<TContext, TInterface, TService>(services, server, database, schema = "dbo", useMigrations = true)`
  — registers `IDbContextFactory<TContext>`, adds `TInterface -> TService` as scoped, and (if `useMigrations`) queues `TContext` for `Database.Migrate()` + `DataUpRunner<TContext>.ApplyAll()` at startup.
  - A schema with several services registers the first through `AddDatabaseService` and the rest with `AddScoped` right after it, so the context and its migrations are registered once.
  - Queuing is only half the job — something in `Program.cs` must loop over that queue after `app.Build()` and invoke `Database.Migrate()` + `DataUpRunner.ApplyAll()` for each queued type (via reflection, since the queue only holds a runtime `Type`). A context that's queued but never drained silently never migrates — check that loop still exists whenever you touch startup.
- Connection options (command timeout, retry-on-failure, `MigrationsHistoryTable("__EFMigrationsHistory", schema)` using the context's own schema) are centralized in one `ConfigureDbContext<T>` helper — don't call `UseNpgsql`/`UseSqlServer` ad hoc per context.
- Entities never leave this file as entities. Convert entity -> DTO/response record inside the service method, before returning — see Models & DTOs below. The boundary is the service method, not the controller.
  - **Exception:** the app-settings service backing the `AppSetting` entity. If the entity carries nothing the app isn't allowed to see, it's allowed to pass through as itself instead of a dedicated model — allowed, not the preferred default. Every other schema's service still converts to a DTO.

## Data-Up types (`Data/<Server>/<Database>/<Schema>/Ups/`)
- Namespace matches the physical schema folder, e.g. `...<Database>.<SchemaA>.Ups` for a class in `<SchemaA>/Ups/` — not a flat shared namespace.
- Class naming: `<Database>Up_<Thing>`, extends `BaseUp<TContext>`. Set `WorkItem` (a unique tracking number per Up — collisions break the "already applied" check) and override `ApplyTyped(TContext context)`.
- **Up classes cannot use constructor DI.** `DataUpRunner` instantiates them via `Activator.CreateInstance` with no parameters — reach for static utilities (a settings/config static class, etc.) instead of injecting anything.
- Helpers available inside `ApplyTyped`, all on `BaseUp<TContext>`:
  - `InsertIfNotExist(context, dbSet, predicate, entityFactory, applyImmediate)` — insert only if nothing matches `predicate`.
  - `Upsert(context, dbSet, predicate, entityFactory, applyImmediate, environment, ignoreNulls)` — update matching row's writable properties (skips nulls by default) or inserts if none found.
  - `UpdateIfExists(context, dbSet, predicate, entityFactory, applyImmediate, environment, ignoreNulls)` — like `Upsert` but does nothing if no row matches.
  - `DeleteIfExists(context, dbSet, predicate, applyImmediate, environment)`.
  - `RunSql(context, sqlOrFile, applyImmediate, environment, parameters)` — pass raw SQL, or a filename ending in `.sql` to load from that Up's own `Ups/Scripts/` folder.
- `environment: Env.Production` (etc., from a shared `Env` enum) scopes an Up to run only in that environment; omit to run everywhere.
- `applyImmediate: true` forces `SaveChanges()` right after that call instead of batching to the end of `ApplyTyped` — use it when a later call in the same Up depends on this one already being persisted (e.g. needs the generated ID).
- Ups must be idempotent — if `DataMigrationHistory` isn't wired up for a context (see DbContext above), they run on every startup, not once.
- An Up runs once, by its name. Editing one that has already run never re-runs it; add a new Up instead.
- Whatever an Up writes to `AddedBy`/`ModifiedBy` is the username of the developer who wrote it, never the Up's, a proc's or the app's name: it's still that person making the change. A proc that writes audit fields takes a required `@User`, and an Up passes its author's name to it.

## EF Migrations
- A migration that moves an existing, populated table into a new schema (splitting one `DbContext`/schema into several) must never be the plain auto-generated `CreateTable` — that creates an empty table alongside the real one and either orphans live data or collides with it. Hand-edit it to move the table if it exists, then create it only where it doesn't exist yet (a fresh dev database):
  - PostgreSQL: `migrationBuilder.Sql(@"DO $$ BEGIN IF EXISTS (...) THEN ALTER TABLE public.the_table SET SCHEMA ""NewSchema""; END IF; END $$;")`, then `CREATE TABLE IF NOT EXISTS`/`CREATE INDEX IF NOT EXISTS`.
  - SQL Server: `ALTER SCHEMA [NewSchema] TRANSFER [dbo].[TheTable]` inside `IF OBJECT_ID(...) IS NOT NULL`, then a create guarded by `IF OBJECT_ID(...) IS NULL`.
- A table that isn't moving — it already lives in the target schema and just needs to exist — is safe to generate as a guarded create; there's nothing to collide with.
- `Down()` on one of these hand-edited migrations stays empty (with a `//` saying why) rather than dropping a table shared with other schemas/contexts — reverting this one migration must not destroy data other code still depends on.
- Applying a migration to a real database (`dotnet ef database update`) is never run unprompted, even after it compiles — it has real, hard-to-reverse effects on shared state. Confirm first.

## SQL scripts (`.sql` files)
- Database work goes through EF first: map the tables it needs (`ExcludeFromMigrations()` for ones the app doesn't own) and query and save through the context.
- Raw SQL in C# is only for what EF can't express (a scalar function, an app lock, calling a proc), and stays a short single statement.
- Work too big or too set-based for EF is a stored proc (a function or procedure on PostgreSQL), called from its schema's database service. It's never a long SQL string in C#, or a loose script file a service reads.
  - In a schema the app migrates, the app deploys the proc itself.
  - In a database the app doesn't manage, the proc goes through that database's own scripts repo.
  - The project file says how each is done.
- An Up's one-time script goes in that Up's `Ups/Scripts/` folder, and `RunSql(context, "...")` references it.
- An Up script's file name starts with the date it was written: `Ups/Scripts/2026-09-16_SyncCustomers.sql` (see Dates).
- Every `.sql` file opens with this header — a required comment block:
  ```sql
  /*
   ======================================
   Name: {First Last Name}
   Date: 2026-09-16
   Description: {description of the purpose of the sql script}
   ======================================
   */
  ```
- `Name` is the author, `Date` matches the file-name date, `Description` says what the script does and why it exists — not a restatement of the file name.
- Schema-qualify every object, never a bare name or the implicit default schema: `"Settings"."AppSetting"` on PostgreSQL, `[Settings].[AppSetting]` on SQL Server.
- PostgreSQL folds unquoted names to lower case, and EF creates its tables with quoted, mixed-case names. Raw SQL against those tables double-quotes every name (`"Settings"."AppSetting"."IsActive"`).

## Controllers
- Primary constructor injects database service and feature service interfaces — never a `DbContext` or `IDbContextFactory<T>` (see Data access services).
- `[ApiController]`, `[Produces("application/json")]`, `[Route("api/[controller]/[action]")]`.
- Pass DTOs straight through from the service to `Ok(...)` — no entity mapping here, that already happened in the service.
- Lives under `Workflows/<Feature>/`, alongside anything else specific to that feature.
- Return type: `IActionResult` when every path is just `Ok()`/`Ok(message)`/`Problem(...)` with no typed payload. `ActionResult<ReturnType>` when the success path actually returns a DTO/record.
- Anywhere you're not returning `Ok(...)`, include a message explaining what happened — `this.ExceptionProblem(ex, "...")` in a catch block, `BadRequest("A role with that name already exists.")` for a business rule — not a bare status code. See Error handling to the front end; it's mandatory.
- Prefer the built-in result helpers (`Ok`, `Problem`, `BadRequest`, `NotFound`, ...) over constructing a status code by hand (`StatusCode(500)`).
- `[Authorize(Policy = GlobalSettings.<Name>Policy)]` for the people who use it. Developer-only tools get the developer-only policy, and a policy made for one external caller is used for nothing else; the project file lists the app's policies.
- API keys are only for external apps calling in. The app never calls its own API over HTTP: no `HttpClient` to its own base URL, no sending its own API key. Call the service, or the action in-process.
- Action names are unique across every controller in the OpenAPI document. NSwag names client methods after them, and a clash renumbers existing methods (`GetAllCustomers2Async`), breaking callers or silently moving them to another endpoint. A controller the front end never calls gets `[ApiExplorerSettings(IgnoreApi = true)]` so it stays out of the client.
- **Exception to the `[action]` route:** an endpoint whose URL is configured on an external service's side (a Stripe webhook, a Google RISC config) can't move when a name changes. Pin the exact literal route (`[HttpPost("/api/stripe/webhook")]`) and put it in its own controller (e.g. `WebhooksController`), so the "this route must never move" constraint lives in one obviously-special file.

## Models & DTOs vs entities
- Entities (`Entities/`, `IBaseEntity` POCOs) hold database columns (see Entities for the methods they may have). They never get passed to the front end, never appear in a controller's return type or an API request/response — except the `AppSetting` case noted above.
- Models/DTOs — including enums — never live inline in a service or controller file. They live under that feature's `Models` folder. A type that starts local sometimes ends up needed elsewhere, and keeping it in `Models` from the start means that never requires reshuffling later.
- Small models that clearly belong to one umbrella share a file in that folder, named for the umbrella: a screen's requests and results (`OrderLineRequests.cs`), one API's DTOs (`PaymentGateway.cs`), a catalog and its parts (`ProductCatalog.cs`), a feature's enums (`Enums.cs`). A model big enough to stand on its own, or with no clear umbrella, keeps its own file. Only merge files from the same folder, so the namespace still matches.
- Requests: plain classes with validation attributes (`[Required]`, `[EmailAddress]`, `[StringLength]`, etc.). Responses: `record`s. Enums: plain `public enum`.
- Conversion happens once, inside the data-access service method that owns the query — not in the controller, not in the component.
- A conversion used in more than one place is written once:
  - DTO to DTO: a static method on the target DTO (`OrderSummary.FromDetail(detail)`, `CartItem.FromProduct(product)`).
  - Values derived from a DTO's own data are calculated properties on it (`OrderDetail.Total`), not fields every builder has to fill in.
  - Entity to DTO: a `ToX()` method on the entity (the server project can see the client's DTOs). The data-access service calls it before returning, so entities still never leave the service.
- A computed property on a DTO returns a value, never an object from the DTO's own data (a section out of its list): the client's JSON reader fills a serialized object property in place over that object, duplicating its contents. Make it a method instead.

## Logging
- Inject `ILogger<T>` (primary constructor) almost everywhere — controllers, feature services, data-access services, jobs, factories — so any class can log a failure. Don't skip it because a class "can't fail"; if it has a catch block or talks to anything external, it needs a logger. The exceptions are classes that can't take DI (Up classes, static utilities — those get a logger via `SetLogger(...)`).
- **No circular logging.** `LogErrorWithDb`/`LogDebugWithDb` write through the app's own logging data service (the project file names it). That service, its `DbContext`, and anything else on the path that persists a log row must only use plain `logger.LogError`/`logger.LogDebug` — never the `*WithDb` variants. A failed log write that calls `LogErrorWithDb` just tries the same broken connection again, recursively.
- `logger.LogErrorWithDb(...)` (a custom `LoggerExtensions` extension method) for any real failure worth someone seeing later — it logs normally *and* persists an error-log row via that logging data service. Use it instead of plain `LogError` anywhere the failure matters beyond the current request.
- `logger.LogDebugWithDb(...)` for "confirm this actually ran" — a scheduled/background job nobody's watching fire in real time, where you want a persisted trail.
- Controllers: always wrapped in try/catch, failures go through `LogErrorWithDb`. Direct DB calls get the same treatment (the app-settings service exception included).
- Data-access services: wrap conditionally, based on whether the call can actually fail. An external dependency (a third-party API, anything over the network — a database call counts) gets a try/catch + `LogErrorWithDb` + `throw;` so the caller still sees the failure. Plain deterministic business logic doesn't need a try/catch wrapped around it just to have one.
- Never log app setting / config values, connection strings, or secrets — server or client, at any level. Log the setting's name if something about it failed, never its value (and don't log an exception object whose message would echo the value back, e.g. a `Convert.ChangeType` failure).
- No routine "loaded"/"initialized"/"no matching property" noise for app settings on the client. Only real failures get logged.

## Error handling to the front end (mandatory)
Every failure must show its real cause — the actual exception, the way you'd see it in the debugger — in the browser's dev-tools console, without opening server logs. A generic "An unexpected error occurred." with nothing behind it is a bug.
- Controllers: every action is wrapped in try/catch. The catch logs with `LogErrorWithDb(message, ex)` and returns `this.ExceptionProblem(ex, "<what was being attempted>")` (`GlobalWorkflow/Extensions/ProblemDetailsExtensions.cs`). Don't hand-build `Problem(...)` from an exception or return a hardcoded message in its place.
- `ExceptionProblem` and the global exception handler in `Program.cs` both return `ProblemDetails` as `application/problem+json`: `title`, `detail` (base exception message — wrappers like EF's `RetryLimitExceededException` hide the real cause), `exceptionType`, `exceptionChain` (every inner exception's type and message), `traceId`, and outside Production the full `exception` (`ex.ToString()`, stack trace included). Don't strip those fields, don't switch back to plain text, and don't add a handler that swallows them. API paths never go through the `/Error` page.
- Business-rule failures with no exception behind them still return a message: `Problem("...")`, `BadRequest("...")`, `NotFound("...")`.
- The client side of this contract is under Blazor client → Client API access.
- Expected "not there yet" conditions (a new customer with no database of its own yet) are not errors — check for them up front and return an empty/default result rather than letting the call throw and retry.

## App settings
- Properties on the `AppSettings` static classes are `{ get; private set; }` and set only by the loader (or `AppSettings.Set` in tests).
- Not nullable unless null means something (an optional override like `TestCustomerOverride`). Every environment is expected to have its settings.
- URLs are base URLs only; page paths live in code (`SiteUrls`), so a moved site is one setting change.

---

# Blazor client (WebAssembly and MAUI Blazor Hybrid)

## Folder structure
- **Frontend mirrors the server's feature grouping**, under `<Project>.Client/Workflows/<Feature>/` (a MAUI Hybrid app uses its shared UI project the same way):
  - `Workflows/<Feature>/Models/` — that feature's DTOs/enums (matches the backend `Models/` folder it talks to).
  - `Workflows/<Feature>/Pages/` — the `.razor`/`.razor.cs`/`.razor.css` pages for that feature.
  - `Workflows/<Feature>/Pages/Components/` — components used only by that feature's pages.
  - `Workflows/<Feature>/Services/` — client-only services specific to that feature.
  - Cross-cutting UI that isn't tied to one feature (site layout/nav, the theme service, the shared nav/permissions utility) stays out of `Workflows/`, under `GlobalWorkflow/` instead.

## Blazor components
- Split three ways, always, no exceptions for "it's small": `Foo.razor` (markup only) + `Foo.razor.cs` (code-behind, class `FooBase : ComponentBase`, `@inherits FooBase` in the `.razor`) + `Foo.razor.css` (component-scoped styles).
- No `@code {}` blocks in a `.razor` file — logic goes in the `.razor.cs`.
- Use the component library (Radzen) instead of raw HTML markup wherever an equivalent component exists (forms, buttons, tables, dropdowns, dialogs, etc.) — for new pages and when touching an old one.
- `[Inject]` the generated API client for every call to the API — never a raw `HttpClient`.
- CSS split by scope, not just by component:
  - Global/shared values (theme variables, colors, fonts, cross-page overrides) live in one `app.css` in the **server** project's `wwwroot/` (the host project's `wwwroot/` in a MAUI app) — the single source of truth for `--color-*`/`--font-*` tokens, referenced via `var(...)` everywhere else.
  - Page/component-specific styling goes in that component's own `Foo.razor.css`, scoped to it, and consumes the shared variables rather than hardcoding values.
- Pages work on narrow screens and phones: no sideways page scrolling, and layout that depends on available room (a row of cards, a sidebar) reacts to its own container's width (`@container`) rather than the window's, since a side menu changes how much room there is.
- Component catch blocks: no empty catches and no silent swallowing. Exceptions that didn't come from an API call (client-side logic) get `Logger.LogError(ex, $"...: {ex.Message}")` so they reach the console too. Showing the error on the page is optional — do it where the user needs to know something failed — but don't `NavigateTo` away on error as if nothing happened.
- Load independent sections of a page independently, each with its own try/catch, so one failing call can't block the rest of the page from working.

## Dark mode
- Every app has a visible light/dark toggle with three choices: System, Light, Dark. **System** is the default.
- Store the choice in the browser's user storage (`localStorage`). If the app already has an account database, store it on the user's account instead, so it follows them between devices (browser storage may still cache it for the signed-out view).
- Apply the saved choice before first paint, so a page never flashes the wrong theme.
- Colors come only from the shared `--color-*` variables (and the component library's matching light/dark theme). Never hardcode a color in a component; check every new page in both themes.

## Client-side shared state
- Cross-cutting client-only data (permission-gated nav links, which pages are public/anonymous-only, etc.) lives in one static utility class under the client project's `GlobalWorkflow/Utilities/` folder — the single source both the nav renderer and route-level authorization checks read from.
- Don't duplicate a permission/page list or its check logic locally in a component — call the shared utility's method instead.

## Client API access
- All calls to the server API go through a generated typed API client (NSwag, under `<Project>.Client/GlobalWorkflow/Services/`) — `[Inject]` it, never construct or call a raw `HttpClient` against the API directly.
- Regenerate it with `nswag run <settings-file>.nswag`, run from the client project's `GlobalWorkflow/Utilities/` folder, with the app running locally (it reads the live OpenAPI doc from your dev URL, e.g. `https://localhost:<port>/openapi/v1.json`).
- Never hand-edit the generated client. Every API change is followed by a regenerate against the app running that code; if it can't run locally, stop and say so instead of writing client methods by hand.
- Build after regenerating. A renamed or removed method shows up as a compile error where it's called; fix the caller (or the clashing action name), never the client.
- If `generateDtoTypes` is off in the nswag config, the generated client reuses your own model classes via `additionalNamespaceUsages`. Whenever a new request/response model namespace is added on the client, add it there, or the regenerated client won't resolve the type.
- `ApiErrorLoggingHandler` (client `GlobalWorkflow/Extensions/`) sits on the `HttpClient` the generated client uses and writes every non-success response to the browser console — error for 5xx, warning for 4xx — with the title, detail, and full exception. Components don't need to re-log API failures. Bypassing the generated client skips the handler.
- `ApiException.Message` (client `GlobalWorkflow/Services/ApiException.cs`, a partial on the generated class) pulls `title`/`detail`/validation errors out of the `ProblemDetails`. Use `ex.Message` when you show or log it — don't parse `ApiException.Response` by hand, and don't catch and rethrow a new exception with a vaguer message.

---

# Unity

## Namespaces
- File-scoped everywhere, `MonoBehaviour`/`ScriptableObject`/`Editor` files included: Unity 6000.7 maps a file-scoped `MonoBehaviour` to its script asset (checked 2026-12-17). Older editors' script parser didn't, so a project on an older editor uses the block form in those files only — the code still compiles there, but the inspector shows "No MonoBehaviour scripts in the file" and every prefab/scene reference to the script breaks. The project file says which applies.
- File-scoped namespaces need C# 10: each assembly carries its own `csc.rsp` with `-langversion:10` (rsp files are per-assembly; one at `Assets/` root only affects `Assembly-CSharp`).
- The root namespace maps to `Assets/_Game/Scripts/`; below that the namespace mirrors the folder path (`Assets/_Game/Scripts/Battle/RTS/BuildPlacement.cs` is `<Root>.Battle.RTS`).

## Folder structure
```
Assets/
  _Game/                    everything we own; sorts to the top of the Project window
    Scripts/<Area>/         one folder per assembly (see Assembly definitions)
    Prefabs/<Area>/         prefabs grouped by the area that spawns them
    Scenes/
    Art/                    Sprites/, Animations/, Tiles/, UI/, and Source/ for raw deliveries
                            (PSDs, Spine files, frames not used yet) kept apart from processed art
    Settings/               URP assets, input actions, physics materials
    Tests/EditMode/, Tests/PlayMode/
  ThirdParty/               asset packs, bought art, vendored libraries — never edited
  Resources/                ONLY what is loaded by string path at runtime. Everything under
                            Resources/ ships in every build whether referenced or not.
```
- Typical `Scripts/` areas: `Content/` (data definitions and the database that loads them), `Core/` (state that carries between scenes, scene loading, bootstrap), `Shared/` (`UI/`, `Utilities/`, `Extensions/`), one folder per game phase or mode, `Editor/`. The project file lists the actual ones.
- Each phase/mode folder is self-contained: its scene controller, its HUD, its gameplay. A phase never references another phase. Anything two phases need moves to `Shared/`, `Core/` or a cross-phase system folder.

## Assembly definitions
- One `.asmdef` per top-level `Scripts/` folder, named `<Root>.<Folder>`, `rootNamespace` set to match. `Editor/` is editor-only (`includePlatforms: ["Editor"]`).
- Dependency direction is enforced by references, lowest first. The project file gives the order. A phase never references another phase: if the compiler says it needs to, the code belongs in a lower layer.
- Unity package references (`Unity.InputSystem`, `Unity.Cinemachine`, `Unity.TextMeshPro`, `Newtonsoft.Json`) are declared per asmdef, only where used.

## MonoBehaviours vs plain classes
- A `MonoBehaviour` is scene glue: it holds Inspector references, reads input, drives an `Update`/`FixedUpdate` loop, and calls into plain C# for anything that is a rule. It does not own the rules. It's the controller; the plain class is the service.
- Gameplay rules — what a tile is worth, which unit gets an order, how a level is generated, what an item does — live in plain C# classes that never touch `GameObject`/`Transform`/`Resources`. They take data in and return data out, so they can run off the main thread, in the editor, or in a test.
- A class that is never attached to a GameObject is a plain class, not a `MonoBehaviour` because the "Create > C# Script" template made one.
- Constructors of plain classes never call Unity APIs (`Resources.Load`, `Instantiate`, `Sprite.Create`, `new Texture2D`). Anything that needs the engine happens in a factory or the MonoBehaviour that owns the scene.
- No empty `Start()`/`Update()`/`Awake()` — Unity still calls them. Delete them.
- Serialized fields: `[SerializeField] private` with a `[Header]` when there's more than a handful. Public fields only when another script genuinely sets them at runtime.
- `[RequireComponent]` for every component a script `GetComponent`s in `Awake`. Cache component lookups in `Awake`, never in `Update`.
- A `MonoBehaviour` that spawns a scene from prefabs (a scene controller) exposes one `Build(Transform parent)` used by both `Start()` and the editor preview button — never two copies of the spawn list.
- A missing Inspector reference is checked once, in `Awake`/`Build`, with `LogError` naming the field — not a null check scattered through `Update`.

## Null checks on Unity objects
- `UnityEngine.Object` overrides `==` so a destroyed object compares equal to null. `?.`, `??`, `??=`, `is null`, `is not null` and `is not Foo foo` skip that override and treat a destroyed object as alive. For anything deriving from `UnityEngine.Object` (components, GameObjects, assets) use `== null`/`!= null` or `if (obj)`.
- Plain C# objects follow All projects → Null checks.

## Scenes built in code
- Every scene is an empty root with one scene controller on it. The controller builds everything else from prefabs and data in code (the world, the level, the enemies); nothing is laid out by hand in the scene.
- Why: generation and spawning stay under code's control, so a loading screen can run on the main thread while it happens, and an encounter can bring its enemies in however it wants instead of all being placed up front.
- Heavy work (generation, bulk spawning) belongs in the controller's build, where a loading screen can spread it over frames, never in `Awake`/`Start` of a spawned object.

## State between scenes
- One plain class in `Core/` (a run/session state) is the *only* thing that carries between scenes, and it is the only mutable game state. Created once at bootstrap.
- Loaded content is held by one content database, immutable after load. Nothing ever writes into a loaded definition or a runtime object built from one.
- Scenes are loaded through a typed scene-flow class with an enum — never `SceneManager.LoadScene("Mining")` with a string in gameplay code.

## Content as data
- Anything a designer or modder should be able to tune — stats, waves, generation settings, camera limits, spawn shapes, build times, ranges — is data (JSON definitions), not an Inspector field and not a literal in code. Inspector fields are for wiring prefabs and purely visual feel, not for balance.
- One definition type per JSON shape, one file per definition, suffix `Def`. Defs are plain settable properties with sensible defaults — **no constructors**, so adding a field never breaks existing JSON. `[JsonProperty("camelCaseKey")]` on every property; keys are camelCase everywhere.
- Every Def has a string `id` (snake_case, stable, what other JSON references). The display `name` is separate and free to change.
- A Def never references a Unity type (`Vector2Int`, `Sprite`, `GameObject`). Sizes are small Defs (`{ "width": 2, "height": 2 }`); assets are referenced by string path or key and resolved after load.
- Loading validates every cross-reference, and a failure names the file, the id, and the bad key. A modder should never see a `KeyNotFoundException`.
- A Def that needs engine assets baked is converted to a runtime object once, inside the content database; gameplay never sees a Def that has a runtime counterpart. A pure-data Def is used as-is.
- Editor sample generators produce the shipped JSON from code so the shape stays in sync with the Defs. Regenerate, don't hand-edit, when a Def changes.

## Input
- New Input System only. All bindings live in one `.inputactions` asset under `Settings/`; scripts read actions by reference or by name from it. Never `Input.GetKey`, `Input.mousePosition`, `Input.GetAxis`, `Input.GetMouseButtonDown`.
- One input reader per phase; other scripts in the phase read state from it rather than subscribing to actions themselves. Subscribe in `OnEnable`, unsubscribe in `OnDisable`.

## Logging
- `Debug.LogError` for anything broken that someone must act on — a missing prefab reference, an unresolvable content id, a state that "can't happen". Include what was expected and what was found: `$"{name}: prefab '{key}' not found in ContentDatabase"`.
- `Debug.LogWarning` for recoverable oddities the player won't notice.
- No `Debug.Log` left in committed gameplay code. Trace logging while debugging is fine; remove it before commit. `Console.WriteLine` prints nothing in Unity — never use it.

## UI (uGUI)
- Every Canvas uses a `CanvasScaler` with a reference resolution and a match mode that keeps the whole layout on screen at any aspect ratio. Check new screens at 16:9, 21:9, 4:3 and a tall window.
- Size UI with anchors and `sizeDelta`, never by scaling a RectTransform; a negative size draws as a red X.
- A button's `OnClick` target and an Animation Event's method name are string contracts: comment them (see Comments & naming) and don't rename them without updating the prefab.

## Editor tooling
- Anything that references `UnityEditor` lives under `Editor/` (its own editor-only asmdef). A `using UnityEditor` in a runtime script breaks the player build, and the compiler won't catch it until you build.
- Custom inspectors are for workflow (a "Preview Setup" button), not for hiding fields that should be data.
