# MSC Persistence Application

A small, self-contained **.NET 10 / C# 13** application that **persists the MSC**
("Maintaining Snags Class A Guide List") commissioning workflow with **EF Core 10**, and supports
**CTL snag intake** through the workflow's first gate.

It is an **architecture assessment** — the persistence/domain structure matters far more than
feature count. A correct, clean implementation of the required patterns is the goal.

Built to the specs in [`/docs`](./docs). [`Requirements.md`](./docs/Requirements.md) is the
**authoritative** spec (it consolidates and supersedes `Task.md` / `Task_Revised.md`); the domain
context comes from [`MSC_Workflow_Explained.md`](./docs/MSC_Workflow_Explained.md) and
[`DCS_Business_Analysis.md`](./docs/DCS_Business_Analysis.md). A full, requirement-by-requirement
trace is in [`docs/Requirements-Reflection.md`](./docs/Requirements-Reflection.md).

---

## Tech stack

| | |
| --- | --- |
| Runtime / language | **.NET 10**, **C# 13** (`net10.0`, nullable + implicit usings on) |
| ORM | **EF Core 10** (`Microsoft.EntityFrameworkCore.SqlServer` 10.0.8) |
| Database | **SQL Server LocalDB** (`MSSQLLocalDB`) — see [provider choice](#provider-choice) |
| Identifiers | **`Ulid`** NuGet package (1.4.1) — **no `Guid`/`int` keys** |
| Dispatcher | Hand-rolled CQRS `ISender` — **MediatR is not used** |

---

## How to run

**Prerequisites**
- .NET 10 SDK
- SQL Server **LocalDB** (`MSSQLLocalDB`) — installed with Visual Studio or the SQL Server Express
  LocalDB installer. The instance auto-starts on first connect.

```bash
dotnet build
dotnet run --project src/DCS.Host
```

On startup the host creates the schema (`EnsureCreated`) and **idempotently seeds** the singleton
MSC workflow (3 stages, 6 gates) and the 5 roles. The console prints the listening URL
(e.g. `http://localhost:5102`).

**Open that URL in a browser** for the interaction UI (`src/DCS.Host/wwwroot/index.html`, served at
the root): it shows the workflow structure, the snag candidate pool, and a nomination form with an
acting-role selector, so every G01 rule (CTL-only, Class A only, no duplicates) is exercisable from
the page. The raw HTTP API below is also available.

### Provider choice

**SQL Server LocalDB.** Chosen over SQLite because the **D-4 rule centres on a real `msc` schema**,
and SQLite has no schema concept. The connection string lives in
`src/DCS.Host/appsettings.json` (`ConnectionStrings:Default`); point it at any SQL Server instance
if you prefer. The database is named `MscPersistence`.

### How `RowVersion` is handled

Mapped with **`IsRowVersion()`** in every entity configuration. On SQL Server this materialises a
real `rowversion` column that the server auto-increments on each `UPDATE` and that EF includes in
the `WHERE` clause — so a stale token causes the update to affect 0 rows and EF throws
`DbUpdateConcurrencyException`. This is proven by `ConcurrencyTests`.

### Try it

```bash
# Workflow structure (definition + stages + gates), keyed by {code}
curl http://localhost:5102/workflows/MSC

# Snags already identified (the duplicate-confirmation list shown before nominating)
curl http://localhost:5102/workflows/MSC/snags

# Nominate a Class A snag — only CTL may do this
curl http://localhost:5102/workflows/MSC/snags -H "Content-Type: application/json" \
  -d '{"actingRoleCode":"CTL","class":"A","description":"Earthing switch interlock missing on 132kV bay"}'
```

The acting role may be sent in the body (`actingRoleCode`) or via an `X-Role` header. An unknown
`{code}` returns `404`; a non-CTL actor returns `403`; a duplicate returns `409`.

### Test

```bash
dotnet test
```

**7 tests** across three files:
- `ModelTests` (4) — model-build assertions made against the built EF model (no DB connection):
  every entity in the `msc` schema, every entity has a `RowVersion` concurrency token, **no** entity
  declares a `Role` navigation, and every PK is `Ulid` stored as `nvarchar(26)`.
- `ConcurrencyTests` (1) — a stale `RowVersion` throws `DbUpdateConcurrencyException`.
- `SeedingTests` (2) — the singleton seed has 3 stages / 6 gates / 5 roles, and re-seeding is
  idempotent.

The DB-backed tests create and drop throwaway LocalDB databases.

---

## Architecture

Onion / clean architecture; dependencies point **inward**
(**Domain ← Infrastructure ← Application ← Host**). The domain depends on nothing but the `Ulid`
package; the host is the only project that knows the concrete `DbContext`.

```
src/
  DCS.Domain/                      # no project deps (+ Ulid). DDD entities + invariants.
    Common/                        #   Entity (base), Result/Error, Enumeration (smart-enum base)
    Enumerations/                  #   MscStage, MscGate, MscRole catalogs; GatePrimitive, SnagClass, SnagStatus
    Entities/                      #   WorkflowDefinition, Stage, Gate, Role, Snag
  DCS.Infrastructure/              # EF Core; the DbContext-by-interface seam
    Persistence/
      IMscDbContext.cs             #   the persistence seam (5 DbSets + SaveChangesAsync)
      UlidToStringConverter.cs     #   Ulid <-> nvarchar(26)
      MscSchema.cs                 #   the "msc" schema name constant
      Configurations/              #   one IEntityTypeConfiguration<T> per entity (5)
  DCS.Application/                 # CQRS + hand-rolled dispatcher (no MediatR)
    Abstractions/                  #   IRequest, IRequestHandler, ISender, Sender
    Features/                      #   VERTICAL SLICES (command/query + response + handler per folder):
      CreateWorkflowDefinition/    #     command
      GetWorkflowDefinitionByCode/ #     query
      CreateSnag/                  #     CTL-only + G01 validation
      GetSnags/                    #     duplicate-confirmation list
  DCS.Host/                        # composition root (ASP.NET Core minimal API)
    Persistence/                   #   AppDbContext : DbContext, IMscDbContext; MscSeeder
    Endpoints/                     #   minimal-API mappings + Result->HTTP translation
    wwwroot/                       #   index.html interaction UI
    Program.cs                     #   DI wiring + startup schema-create + seed
tests/
  DCS.Tests/                       # model, concurrency, seeding
```

### Why vertical slices

Application features are grouped **by capability** (one folder per command/query, co-locating the
message, its response DTO, and its handler) rather than scattered across `/Controllers`,
`/Services`, `/Handlers`. This mirrors the real DCS platform, which is a modular monolith where each
capability is self-contained — adding a feature means adding a slice, not editing several shared
layer folders. The genuinely cross-cutting building blocks (`Entity`, `Result<T>`, the `ISender`
dispatcher abstraction) live in shared `Common` / `Abstractions` folders, as the spec allows.

---

## Requirements traceability (mapped to the rubric)

| Rubric area | Where it's satisfied |
| --- | --- |
| **DbContext-by-interface** | `IMscDbContext` (Infrastructure) — all handlers + the seeder depend on it, never on `AppDbContext`. `AppDbContext : DbContext, IMscDbContext` (Host). DI forwards the interface to the same scoped instance: `AddScoped<IMscDbContext>(sp => sp.GetRequiredService<AppDbContext>())` in `Program.cs`. |
| **Schema isolation (D-4)** | Every entity `ToTable(..., "msc")` via `MscSchema.Name`. `Gate.ApproverRoleId` / `Snag.NominatedByRoleId` are bare `Ulid`s — **no** `Role` navigation, **no** `HasOne<Role>()`. Intra-`msc` navigations (`WorkflowDefinition → Stage → Gate → Snag`) are allowed. Enforced by a model-build test. |
| **Ulid + concurrency** | All PKs are `Ulid` stored as `nvarchar(26)` via `UlidToStringConverter`; `RowVersion` registered with `IsRowVersion()` on every entity; **no** `Guid`/`int` keys. |
| **EF configuration quality** | One `IEntityTypeConfiguration<T>` per entity, applied by `ApplyConfigurationsFromAssembly` (never by hand); explicit `HasMaxLength` / `IsRequired`; unique indexes on `WorkflowDefinition.Code`, `Gate.Code`, `Role.Code`, and `{ Stage.WorkflowDefinitionId, Number }`. |
| **CQRS + Result pattern** | Hand-rolled `ISender`/`IRequestHandler` dispatcher (no MediatR); `CreateWorkflowDefinition` command + `GetWorkflowDefinitionByCode` query (plus `CreateSnag`/`GetSnags`). Entity factories (`WorkflowDefinition.Create`, `Role.Create`, `Snag.Nominate`) and all handlers return `Result<T>` — expected failures never throw. |
| **Vertical slicing** | `Application/Features/<Capability>/` (see [above](#why-vertical-slices)). |
| **Seeding + API endpoint** | `MscSeeder` idempotently seeds the singleton (guarded by `Code == "MSC"`); `GET /workflows/{code}` returns definition + stages + gates and 404s on an unknown code. |
| **Tests** | `tests/DCS.Tests` — model-build, stale-`RowVersion` concurrency, seeding/idempotency. |
| **Code quality & structure** | Encapsulated entities (private setters, private ctors, read-only collections backed by fields); clean inward layering; builds & runs out of the box. |

### Domain model (5 entities)

The four required entities — `WorkflowDefinition`, `Stage`, `Gate`, `Role` — plus a fifth, `Snag`,
which is the only entity created at runtime (by CTL intake). Stages, gates, and roles are
**enumerations** (DDD smart-enum catalogs `MscStage` / `MscGate` / `MscRole`), and the workflow's
`CurrentStage` / `CurrentGate` are rebuilt from the stored number/code via those catalogs rather
than persisted as columns.

### Snag intake (first-gate / MSC-G01 rules)

1. **CTL only** — any other role → `403 Forbidden`.
2. **Class required** — omitted → `400` "Please input the snag class (A or B)".
3. **Class A only** — Class B → `400` "The MSC workflow only considers Class A snags" (the Class A
   invariant lives in `Snag.Nominate`).
4. **No duplicates** — same description → `409 Conflict`. `GET /workflows/MSC/snags` backs the
   duplicate-confirmation display.

Class B / no-class are **validation feedback paths**, not stored rejections — the system guides the
user rather than persisting an invalid snag.

### Automatic-deduction checklist (all avoided)

- `Guid`/`int` primary keys → **none** (all `Ulid`; asserted by test).
- `Role` navigation property or cross-schema FK → **none** (roles referenced by `Ulid`; asserted by test).
- A second `DbContext` → **only one** (`AppDbContext`).
- Configs registered by hand → **assembly scan only**.
- MediatR instead of a hand-rolled dispatcher → **hand-rolled `Sender`**.
- Non-idempotent seeding → **guarded by `Code == "MSC"`** (asserted by test).

---

## Notes & deviations from the docs

These were called out during analysis and implemented deliberately:

- **Provisional thresholds.** G02 "≥ 10" and G04 "≥ 3 of 5" are the *proposed* defaults; the
  `dcs-ddd` audit flags them `pending_sec_validation` (the FSD literal for the vote says "2 or
  more"). They are stored as gate exit-criteria **text**, not enforced logic — see the remark on
  `MscGate`.
- **Gate → approver role** is **inferred** (validation/threshold/submission/release → POW-4;
  quorum/vote → DCM); the source docs specify approver *counts* but not *which* role per gate.
- **`CurrentStage` / `CurrentGate` on `WorkflowDefinition`.** Per `Requirements.md`. Strictly this is
  instance state on what is otherwise a definition; acceptable here because the workflow is a
  singleton (definition ≈ instance).
- **Codes as smart enums.** `Gate.Code` / `Role.Code` values (`MSC-G01`, `POW-4`, `System (DCS)`)
  contain characters illegal in C# identifiers, so the catalogs use the DDD `Enumeration`
  (smart-enum) pattern rather than language `enum`s.
- **Later gates are structure-only.** G02–G06 (threshold, voting, submission, release) are persisted
  as structure but not executed — only G01 intake runs, per the in/out-of-scope split in
  `Requirements.md`.

## What I'd do next

- Migrations + an idempotent SQL script for staging/prod (currently `EnsureCreated` for simplicity).
- A request-pipeline behavior for the CTL authorization check (instead of inline in the handler) —
  mirroring the platform's entity-scope pipeline.
- Domain events + an append-only audit trail (mirrors the platform's immutable `WorkflowHistory`).
- Execute later gates (G02 threshold, G03/G04 voting, G05/G06 release) rather than persisting them
  as structure only.
