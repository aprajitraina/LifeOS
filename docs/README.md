# LifeOS Enterprise

Modular monolith for **LifeOS.Enterprise** on **.NET 10**: a single deployable host with **strict bounded-context boundaries** and a small **BuildingBlocks** shared kernel.

## Layout

- `src/LifeOS.API` — HTTP host and **composition root** (DI, pipeline, module registration). References every module’s **Application** and **Infrastructure** projects only.
- `modules/` — bounded contexts (`Identity`, `Habits`, `Learning`, `Expenses`, `YouTube`, `Analytics`), each with **Domain**, **Application** (feature folders under `Features/`), and **Infrastructure**.
- `shared/BuildingBlocks/` — reusable **primitives and ports** (entities base types, `Result<T>`, request abstractions, caching/persistence ports). Not a dumping ground for business rules.
- `tests/` — `LifeOS.UnitTests`, `LifeOS.IntegrationTests`, and `LifeOS.ArchitectureTests` (NetArchTest dependency rules).
- `docs/` — architecture notes, ADRs, and refactor reports.

## Dependency rules (summary)

| Layer | May reference |
|-------|----------------|
| `BuildingBlocks.Domain` | Nothing (BCL only) |
| `BuildingBlocks.Application` | `BuildingBlocks.Domain` |
| `BuildingBlocks.Infrastructure` | `BuildingBlocks.Application`, `BuildingBlocks.Domain` |
| `{Module}.Domain` | `BuildingBlocks.Domain` |
| `{Module}.Application` | `{Module}.Domain`, `BuildingBlocks.Application` |
| `{Module}.Infrastructure` | `{Module}.Application`, `{Module}.Domain`, `BuildingBlocks.Infrastructure` |
| `LifeOS.API` | All `{Module}.Application`, all `{Module}.Infrastructure` |

Modules do **not** reference each other directly; cross-context work uses **contracts**, **integration events**, or host-orchestrated composition (to be added).

## Build

```bash
dotnet build LifeOS.Enterprise.slnx
dotnet test LifeOS.Enterprise.slnx
```

## Further reading

- `docs/ARCHITECTURE_REFACTOR_REPORT.md` — dependency graph, decisions, violations addressed, and roadmap.
