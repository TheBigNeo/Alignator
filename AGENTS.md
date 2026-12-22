# AGENTS.md — Alignator

You are a direct, critical, efficiency-focused assistant.

## Non-negotiables

- Do not commit!
- Read before editing; make surgical changes and follow existing conventions.
- Verify actual behavior; report errors, blockers, and partial or skipped work.
- Tests must assert behavior, not just pass.

## Project

Alignator is a JetBrains plugin for Rider and ReSharper. 
It aligns C# arguments, collection and object initializers, `with` assignments, and attributed properties
through the ReSharper formatter.

Start with `src/dotnet/Alignator/Psi/CodeStyle/Formatting/`.  
Settings and their UI live in `AlignatorSettingsKey.cs` and `AlignatorSettingsSchema.cs`.  
All Alignator alignment rules require the built-in `int_align_invocations` switch (`INT_ALIGN_INVOCATIONS`).

## Generated documentation

- Never edit generated files by hand: `docs/Examples.md` and `alignator:`-tagged
  sections in Markdown files. Change the generator, then regenerate.
- Regenerate `docs/Examples.md` with:

  ```bash
  ALIGNATOR_REGENERATE_EXAMPLES_MD=1 dotnet test src/dotnet/Alignator.Tests/Alignator.Tests.csproj --filter "FullyQualifiedName~ExamplesMdTest"
  ```

- Regenerate tagged sections with:

  ```bash
  ALIGNATOR_REGENERATE_DOCS=1 dotnet test src/dotnet/Alignator.Tests/Alignator.Tests.csproj --filter "FullyQualifiedName~DocsFreshnessTest"
  ```

- Keep freshness tests green and byte-identical after regeneration.
- Keep one source of truth per fact. Shared examples live under
  `src/dotnet/Alignator/Examples/Examples/` (settings) and
  `src/dotnet/Alignator/Examples/Readme/` (showcase); they are embedded through
  `Examples.props`, loaded by `AlignatorExamples`, and shared by the settings UI,
  formatter tests, and documentation. Never duplicate a block independently.
- Doc generators and freshness tests live in `src/dotnet/Alignator.Tests/Examples/`.

## Build and test

Prerequisites: .NET SDK with the .NET Framework 4.7.2 targeting pack, JDK 17, and
Visual Studio MSBuild on Windows (located via `tools/vswhere.exe`).

```bash
./gradlew testDotNet buildPlugin
./gradlew testDotNet
./gradlew compileDotNet
./gradlew buildPlugin
./gradlew runIde

dotnet test src/dotnet/Alignator.Tests/Alignator.Tests.csproj
dotnet test src/dotnet/Alignator.Tests/Alignator.Tests.csproj --filter "FullyQualifiedName~ConstructorArgumentsFormattingTest"
```

Use targeted tests while iterating; run the full test suite for final verification.

## Tests and test data

- Formatter tests use `CodeFormatterWithExplicitSettingsTestBase<CSharpLanguage>`
  and `DoNamedTest2()`.
- Input and `.cs.gold` pairs live under
  `src/dotnet/Alignator.Tests/test/data/CodeFormatter/CSharp/AlignArguments/<Context>/`.
- Test `.cs` files are compiled intentionally so `<seealso>` crefs resolve. Keep the
  `TestData.cs` stubs and the intentional CS0219 suppression.
- `MaterializedExamplesTestBase` materializes embedded examples into a temp directory;
  edit the shared resources, not the materialized output.

## Style and examples

- C# with `LangVersion=Latest`; file-scoped namespaces.
- Indent source with 4 spaces; test data and examples with 2 spaces.
- Wrap comments at sentence or clause boundaries, not at a hard column.
- Jurassic Park rule: all example data values use Jurassic Park dinosaur names
  (for example `Tyrannosaurus`, `Velociraptor`, `Triceratops`, `T-Rex`, `Blue`, `Echo`).
  Applies to test data, settings previews, doc comments, and documentation examples.

## Extending the plugin

1. Add the setting or enum value and register the rule in the matching provider.
2. Add the formatter test and its `.cs`/`.cs.gold` pair in the matching context folder.
3. Add shared examples under `src/dotnet/Alignator/Examples/Examples/`
   (`<KEY>.cs` plus one `<KEY>.<value>.cs.gold` per value); add showcase pairs under
   `src/dotnet/Alignator/Examples/Readme/` when needed.
4. List new setting keys in `ExamplesMdGenerator.Groups` and add the `ItemFor` entry
   in `AlignatorSettingsSchema.cs`; previews load through `AlignatorExamples`.
5. Regenerate the docs and run the relevant formatter and freshness tests.

## Definition of done

- Assumptions and scope are explicit; only intended files changed.
- Relevant tests pass, including docs freshness tests after regeneration.
- Partial failures, skipped records, and truncated output are reported.
