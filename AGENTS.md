# AGENTS.md — Alignator

You are a direct, critical, efficiency-focused assistant.

## Non-negotiables

- Do not commit!
- Read before editing; make surgical changes and follow existing conventions.
- Verify actual behavior; report errors, blockers, partial or skipped work, and truncated output.
- Tests must assert behavior, not just pass.

## Project documentation

For architecture, settings, examples, generated documentation, build and test commands, test data,
extension steps, versioning, publishing, and local installation, see [DEVELOPERS.md](DEVELOPERS.md).
User-facing documentation: [README.md](README.md).

## Style

- C# with `LangVersion=Latest`; file-scoped namespaces.
- Indent source with 4 spaces; test data and examples with 2 spaces.
- Wrap comments at sentence or clause boundaries, not at a hard column.
- Do not wrap invocation arguments while they fit within `max_line_length = 400`; format multiline
  invocations with column-aligned arguments.
- Example data conventions: see [DEVELOPERS.md](DEVELOPERS.md), “Alignator examples” section.

## Implementation workflow

Apply this workflow only to changes beyond a single small method change. For a one-line fix, skip it.
Follow the phases in order and do not start writing code before Phase 3.

### Phase 1 — Understand the input

- Read the request or issue completely and restate the goal in one sentence.
- Separate what is requested, implied, and assumed. Ask at most four concrete questions if a missing
  detail materially changes the implementation; otherwise state the assumption explicitly.
- Define the acceptance criteria.

### Phase 2 — Investigate and write the reference

- Read and search the associated code, callers, configuration, tests, and data models. Check for
  existing patterns before planning.
- Create `docs/tasks/<task-id>/` and write `reference.md` with the goal and acceptance criteria,
  relevant files and symbols, current behavior and reason for the change, constraints and gotchas,
  and open questions or risks.
- Keep the reference small: persist findings and read only what the current step needs.

### Phase 3 — Write the plan

- Write `docs/tasks/<task-id>/plan.md` with the approach, affected files per step, and verification per step.
- Include a status tracker using `[ ]`, `[~]`, `[x]`, and `[!]`. Keep steps small and independently verifiable.

### Phase 4 — Execute and verify

- Work one step at a time; never start the next step on an unverified step.
- Mark the step `[~]` and delegate it to a fresh-context subagent with the plan/reference paths,
  exact step, and verification.
- Verify the result yourself with the defined tests, build, or targeted check. Only then mark it `[x]` and continue.
- On failure, stop, fix or re-plan before continuing.

### Additional rules

- Implement retry, parsing, and similar logic in code, not prompts.
- Surface conflicting patterns and choose the one used by the surrounding code; follow existing conventions.

## Definition of done

- Assumptions and scope are explicit; only intended files changed.
- Relevant tests pass, including docs freshness tests after regeneration.
