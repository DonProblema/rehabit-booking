# Rehabit

> Multi-location appointment booking platform for physiotherapy clinics.

Rehabit lets patients book sessions with a physiotherapist at any location of a
clinic network, while practitioners manage their working hours and time off, and
administrators manage locations, services and staff.

> 🚧 **Work in progress.** This project is being built incrementally, phase by
> phase. See the [roadmap](#roadmap).

## Features (planned)

- **Patients:** browse services, pick a location, practitioner, date and time slot, and book.
- **Practitioners:** working hours per location and day of the week, time off (vacations, lunch breaks).
- **Admins:** manage locations, services, practitioners and schedules; view all appointments.
- **Business rules:** no overlapping appointments, bookings only within working hours and
  outside time off, duration defined by the service, configurable cancellation window.
- **Availability engine:** computes free time slots for a practitioner, service and date.

## Tech stack

| Layer          | Technology                                                      |
| -------------- | --------------------------------------------------------------- |
| Backend        | ASP.NET Core Web API (.NET 10 LTS), Entity Framework Core       |
| Database       | SQL Server                                                      |
| Frontend       | Angular (standalone components, signals), Angular Material      |
| Auth           | ASP.NET Core Identity + JWT (roles: Admin, Practitioner, Patient) |
| Testing        | xUnit, Testcontainers                                           |
| Infrastructure | Docker Compose, GitHub Actions, Azure                           |

## Roadmap

- [x] **Phase 0** — Repository bootstrap and conventions
- [ ] **Phase 1** — Solution structure, domain model, persistence, CI
- [ ] **Phase 2** — REST API, availability engine and booking rules
- [ ] **Phase 3** — Authentication and role-based authorization
- [ ] **Phase 4** — Angular frontend (booking flow, my appointments, admin panel)
- [ ] **Phase 5** — Full Docker setup, documentation and live demo

## Development workflow

This repository follows GitHub Flow with protected `main`, pull requests and
Conventional Commits. See [ADR 0002](docs/adr/0002-branching-strategy.md) and the
other [architecture decision records](docs/adr/).

## License

[MIT](LICENSE)
