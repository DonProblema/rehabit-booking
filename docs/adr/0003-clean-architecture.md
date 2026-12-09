# 0003. Clean Architecture with feature folders

- **Status:** Accepted
- **Date:** 2026-12-09

## Context

The booking domain has non-trivial rules (no overlapping appointments, working
hours per location, time off, cancellation windows). Those rules must be easy to
test in isolation and must not leak into controllers or the database layer.

## Decision

The backend is split into four projects with dependencies pointing inwards:

```
Rehabit.Api  ──►  Rehabit.Infrastructure  ──►  Rehabit.Application  ──►  Rehabit.Domain
     └──────────────────────────────────────────────►┘
```

- **Domain:** entities, value objects and business rules. No dependency on
  EF Core, ASP.NET Core or any other layer.
- **Application:** use cases (commands/queries and their handlers), DTOs,
  validation and the interfaces the use cases need (e.g. repositories, clock).
- **Infrastructure:** EF Core `DbContext`, migrations, repositories and other
  implementations of Application interfaces.
- **Api:** controllers, authentication, OpenAPI, composition root.

Inside `Application` (and later `Api`), code is organized **by feature**
(`Appointments/`, `Availability/`, `Locations/`…) rather than by technical type,
so a change to one use case stays in one folder.

The dependency rule is **enforced by architecture tests** (NetArchTest) that run
in CI, not only by convention.

## Alternatives considered

- **Single project / vertical slices only:** less ceremony, but the business
  rules are the core of this project and benefit from an isolated Domain.
- **MediatR for CQRS:** rejected, see [ADR 0004](0004-library-choices.md).

## Consequences

- Business rules are unit-testable without a database or web server.
- More projects and some mapping code between layers.
- Layer violations fail the build pipeline.
