# 0004. Library and tooling choices

- **Status:** Accepted
- **Date:** 2026-12-09

## Context

Several popular .NET libraries (MediatR, AutoMapper, FluentAssertions) moved to
commercial licenses in 2025. An open-source portfolio project should use tools
that any company could adopt without licensing concerns, and should prefer
built-in platform features when they are good enough.

## Decision

| Concern            | Choice                                   | Instead of                         |
| ------------------ | ---------------------------------------- | ---------------------------------- |
| Runtime            | .NET 10 (LTS)                            | .NET 11 (STS, shorter support)     |
| Use case dispatch  | Plain handler classes injected via DI    | MediatR                            |
| Mapping            | Explicit mapping methods                 | AutoMapper                         |
| Validation         | FluentValidation                         | —                                  |
| API docs           | Built-in OpenAPI + Scalar UI             | Swashbuckle                        |
| Test framework     | xUnit v3 on Microsoft.Testing.Platform   | xUnit v2 / VSTest                  |
| Assertions         | Shouldly                                 | FluentAssertions                   |
| Architecture tests | NetArchTest                              | —                                  |
| Integration tests  | WebApplicationFactory + Testcontainers (real SQL Server) | EF Core InMemory provider |
| Package versions   | Central Package Management               | Versions in each `.csproj`         |

## Consequences

- No license risk; fewer "magic" dependencies, so the flow of a request is
  explicit and easy to debug.
- A bit more hand-written code (mapping, handler registration).
- Integration tests need Docker, both locally and in CI.
