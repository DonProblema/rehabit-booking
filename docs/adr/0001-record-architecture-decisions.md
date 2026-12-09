# 0001. Record architecture decisions

- **Status:** Accepted
- **Date:** 2026-12-09

## Context

Decisions about architecture, libraries and conventions are easy to forget and
hard to rediscover from code alone. Future contributors (and reviewers) need to
know not only *what* was chosen but *why*, and which alternatives were rejected.

## Decision

We will keep Architecture Decision Records (ADRs) in `docs/adr/`, one Markdown
file per decision, numbered sequentially. An ADR is added in the same pull
request that introduces the decision.

## Consequences

- The reasoning behind the design is versioned together with the code.
- Superseded decisions are kept and marked as such, preserving history.
- Small overhead per significant decision; trivial choices do not need an ADR.
