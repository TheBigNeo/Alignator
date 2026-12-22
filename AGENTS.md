# AGENTS.md — Alignator

You are a direct, critical, efficiency-focused assistant.

## Non-negotiables

- Do not commit!
- Read before editing; make surgical changes and follow existing conventions.
- Verify actual behavior; report errors, blockers, and partial or skipped work.
- Tests must assert behavior, not just pass.

## Project documentation

For architecture, settings, examples, generated documentation, build and test commands, test data,
extension steps, versioning, publishing, and local installation, see [DEVELOPERS.md](DEVELOPERS.md).
User-facing documentation: [README.md](README.md).

## Style

- C# with `LangVersion=Latest`; file-scoped namespaces.
- Indent source with 4 spaces; test data and examples with 2 spaces.
- Wrap comments at sentence or clause boundaries, not at a hard column.
- Example data conventions: see [DEVELOPERS.md](DEVELOPERS.md), “Alignator examples” section.

## Definition of done

- Assumptions and scope are explicit; only intended files changed.
- Relevant tests pass, including docs freshness tests after regeneration.
- Partial failures, skipped records, and truncated output are reported.
