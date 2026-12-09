# 0002. Branching strategy and commit conventions

- **Status:** Accepted
- **Date:** 2026-12-09

## Context

The project should follow the workflow of a professional team: every change is
reviewed, `main` is always deployable, and the history is easy to read.

## Decision

- **GitHub Flow.** `main` is protected; work happens in short-lived branches
  named `<type>/<short-description>` (e.g. `feat/availability`, `fix/overlap-check`,
  `chore/solution-setup`, `docs/readme`, `ci/github-actions`).
- **Pull requests are mandatory.** Each PR uses the repository template, must
  pass CI and must be reviewed and approved by the code owner before merging.
- **Squash merge.** Each PR becomes a single commit on `main` whose title follows
  Conventional Commits.
- **Conventional Commits** for every commit message
  (`feat:`, `fix:`, `refactor:`, `test:`, `docs:`, `chore:`, `ci:`, `build:`).

GitFlow (with a long-lived `develop` branch) was rejected: it adds ceremony
that only pays off with scheduled releases of multiple versions.

## Consequences

- `main` has a linear, readable history where each commit maps to one PR.
- Every change has a review trail.
- Branch protection rules must be configured on GitHub.
