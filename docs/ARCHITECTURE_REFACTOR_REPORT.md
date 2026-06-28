# LifeOS Enterprise — Modular Monolith Refactor Report

Date: 2026-06-21  
Scope: Structural refactor to a **module-centric modular monolith** with **BuildingBlocks** shared kernel, **executable architecture tests**, and **no cross-module project references**.

---

## 1. Old vs new dependency graph

### Before (initial / transitional layout)

- `LifeOS.API` referenced a shared **`LifeOS.Application`** / **`LifeOS.Infrastructure`** stack plus all module **Application** projects.
- Shared **`LifeOS.Domain`** acted as a second “business kernel,” blurring ownership between global shared code and bounded contexts.
- Composition risk: shared application layer becomes a **catch-all** for cross-module orchestration and hidden coupling.

```mermaid
flowchart TB
  API[LifeOS.API]
  LA[LifeOS.Application]
  LI[LifeOS.Infrastructure]
  LD[LifeOS.Domain]
  subgraph modules [Modules]
    IA[Identity.Application]
    II[Identity.Infrastructure]
    other[... other modules]
  end
  API --> LA
  API --> LI
  API --> IA
  API --> other
  LI --> LA
  LI --> LD
  LA --> LD
  IA --> LD
```

### After (target modular monolith)

- **`LifeOS.API`** is the only project under `src/` and is the **composition root**: it references **each module’s Application + Infrastructure** only.
- **`shared/BuildingBlocks`** holds **primitives and ports** (DDD building blocks, request/pipeline abstractions, caching/persistence ports).
- Each **module** owns **Domain / Application / Infrastructure** and references **BuildingBlocks** instead of a monolithic `LifeOS.Application` / `LifeOS.Domain`.

```mermaid
flowchart TB
  API[LifeOS.API]
  subgraph BB [BuildingBlocks]
    BBD[BuildingBlocks.Domain]
    BBA[BuildingBlocks.Application]
    BBI[BuildingBlocks.Infrastructure]
    BBA --> BBD
    BBI --> BBA
    BBI --> BBD
  end
  subgraph Identity [Identity module]
    ID[Identity.Domain]
    IA[Identity.Application]
    II[Identity.Infrastructure]
    IA --> ID
    IA --> BBA
    II --> IA
    II --> ID
    II --> BBI
    ID --> BBD
  end
  API --> IA
  API --> II
```

The same pattern repeats for **Habits**, **Learning**, **Expenses**, **YouTube**, and **Analytics**. **No module project references another module’s assembly.**

---

## 2. Architecture decisions

| Decision | Rationale |
|----------|-----------|
| Remove `LifeOS.Domain` / `LifeOS.Application` / `LifeOS.Infrastructure` as business layers | Bounded contexts should own behavior; a second “global” application/domain encourages cross-module leakage. |
| Introduce `BuildingBlocks` (Domain / Application / Infrastructure) | Centralize **reusable primitives** and **technical abstractions** without becoming a business layer. |
| API references all module Application + Infrastructure | **Composition root** pattern: the host wires DI, modules stay independently testable; no module references `LifeOS.API`. |
| Feature folders under each `*.Application/Features` | Vertical slice layout for CQRS/MediatR growth; anchors document intent without shipping handlers yet. |
| NetArchTest in `LifeOS.ArchitectureTests` | Encode dependency rules as **CI-enforced** tests to prevent regressions. |
| `Result<T>`, `IRequest<T>`, `IPipelineBehavior<,>` in BuildingBlocks | Decouple modules from MediatR until adapters are introduced; keeps upgrade paths explicit. |

---

## 3. Violations found (design / codebase)

| Issue | Severity | Resolution |
|-------|----------|------------|
| Shared `LifeOS.*` layers competed with modules for ownership of “core” logic | High | Removed from solution layout; replaced with **BuildingBlocks** + module ownership. |
| Risk of cross-module references via shared application services | High | **Forbidden** by architecture tests (module assemblies may not depend on foreign module names). |
| `LifeOS.Tests` referenced obsolete `LifeOS.Application` | Medium | Removed legacy test project; split into **Unit**, **Integration**, and **Architecture** suites. |
| BuildingBlocks assemblies were empty (no compile-time kernel) | Medium | Added documented primitives (`EntityBase`, `AggregateRoot`, `DomainEvent`, `ValueObject`, `Result<T>`, ports, request/pipeline markers). |

No remaining **project-reference** violations between bounded contexts were detected after the refactor; NetArchTest rules guard against future drift.

---

## 4. Changes performed

- Added **`shared/BuildingBlocks`** with:
  - **Domain:** `EntityBase`, `AggregateRoot`, `IDomainEvent`, `DomainEvent`, `ValueObject`, `Result<T>`, XML docs.
  - **Application:** `IRequest<T>`, `IRequest`, `Unit`, `IRequestHandler<,>`, `IPipelineBehavior<,>`, `IClock`, `ICurrentUserAccessor`, XML docs.
  - **Infrastructure:** `ICacheStore`, `IUnitOfWork`, `IReadOnlySession`, XML docs.
- Wired **module** `.csproj` references to BuildingBlocks per dependency matrix.
- **`LifeOS.API`** references only module Application + Infrastructure assemblies; **health endpoint** preserved.
- **`Features/**` slice anchors** retained/aligned** per module (Identity, Habits, Learning, Expenses, YouTube, Analytics).
- **`tests/LifeOS.ArchitectureTests`**: NetArchTest rules for domain/application/infrastructure layering and **no foreign module** dependencies; BuildingBlocks.Domain isolation rule.
- **`tests/LifeOS.UnitTests`** / **`LifeOS.IntegrationTests`**: lightweight smoke tests; UnitTests reference API for `ApiAssemblyMarker` visibility.
- **`docs/README.md`** updated to describe the new layout and rules.
- Removed legacy **`src/LifeOS.Domain`**, **`src/LifeOS.Application`**, **`src/LifeOS.Infrastructure`**, and **`tests/LifeOS.Tests`** from the tree.

---

## 5. Future roadmap

1. **MediatR** — Implement `IRequest<>` / `IPipelineBehavior<,>` adapters in the API composition root; keep modules on BuildingBlocks abstractions or add thin adapter interfaces.
2. **FluentValidation** — Add `AbstractValidator<>` per feature folder; register via assembly scanning from each module.
3. **Serilog** — Structured logging with enrichers (`CorrelationId`, `UserId`); sink configuration only in API/Infrastructure composition.
4. **OpenTelemetry** — Traces/metrics for HTTP, EF Core, Redis; export to OTLP in production.
5. **EF Core + MySQL** — One DbContext per module (or schema-separated) with **migrations owned** by each `*.Infrastructure`; avoid cross-context navigation properties.
6. **Redis** — Implement `ICacheStore` in BuildingBlocks-backed infrastructure; namespaced keys per module.
7. **Outbox pattern** — Persist integration events in the same transaction as domain changes; dispatcher in background worker or polling hosted service.
8. **Contracts assembly** (optional) — Per-module `*.Contracts` NuGet-style projects for **stable DTOs/events** if other teams consume APIs without referencing Application.
9. **GitHub Actions** — `dotnet build`, `dotnet test`, optional `dotnet format`, publish artifacts, container image for `LifeOS.API`.

---

## 6. Verification

Run locally:

```bash
dotnet build LifeOS.Enterprise.slnx
dotnet test LifeOS.Enterprise.slnx
```

Architecture tests fail if a developer adds a forbidden project reference (for example `Identity.Application` → `Habits.Application`).

---

## 7. Notes on communication between modules

Today, **no direct module references** are allowed. Recommended next steps (non-code in this phase):

- **Integration events** + **outbox** for async cross-context workflows.
- **In-process facades** behind interfaces defined in a small **Contracts** project if synchronous orchestration is unavoidable—still no reference from one Application project to another’s internals.

This keeps the monolith **modular** until a true service split is justified by scaling or team topology.
