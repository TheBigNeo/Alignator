# DEVELOPERS.md — Alignator Internals

For developers and AI agents working **on** Alignator. User-facing docs: [README.md](README.md).

## How it works

#### Architecture

- Two artifacts, always published together with the same version:
    - The Rider plugin zip (frontend wrapper, `src/rider/` + Gradle)
    - The ReSharper NuGet package (all logic, `net472`, `src/dotnet/`).

#### Alignment rules

- All alignment logic lives in [AlignArgumentsProviderBase.cs](src/dotnet/Alignator/Psi/CodeStyle/Formatting/AlignArgumentsProviderBase.cs) and its eight context subclasses (`ConstructorArgumentsProvider`, `FunctionArgumentsProvider`, `AttributeArgumentsProvider`, `NamedArgumentsProvider`, `CollectionInitializerArgumentsProvider`,
  `ObjectInitializerArgumentsProvider`, `WithExpressionAssignmentsProvider`, `PropertyAttributesProvider`): each extends `CSharpFormatterInfoProviderPart` via the shared base; together they register the alignment rules with priority `100_000` (runs after standard formatting).
- Rules require the built-in `int_align_invocations` switch (`CSharpFormatSettingsKey.INT_ALIGN_INVOCATIONS`) — no Alignator alignment without it.
  The settings page shows this switch at the top of the Alignator group.
- Named-argument alignment takes precedence: comma and paren rules stand back for calls and attribute lists that use named arguments, so no line is padded twice.

#### Alignment keys

- Alignment key = align-key group (`"Params"`, `"ParamsAssign"`, `"Func"`, `"FuncClose"`, `"Attr"`, `"AttrClose"`, `"CollInit"`, `"CollInitClose"`, `"ObjInit"`, `"ArgName"`, `"WithExpr"`) + comma/paren position + argument index + block offset ([NodeHelpers.cs](src/dotnet/Alignator/Helpers/NodeHelpers.cs) `GetContainingBlockOffset`) — alignment never crosses block boundaries.
- The first-argument rules (`FirstArgumentPosition`) align the gap before/after the opening parenthesis with one shared key per block. Their keys are disjoint from the comma-rule keys, so first-argument alignment and comma alignment are independent settings that can be enabled at the same time.
- Per-call rules (named arguments) and per-initializer rules (dictionary entries, with expressions) group by call/initializer offset instead.

#### Settings

- [AlignatorSettingsKey.cs](src/dotnet/Alignator/Psi/CodeStyle/Formatting/AlignatorSettingsKey.cs) — Alignator settings entries with `[EditorConfigEntryAlias]` → `csharp_alignator_*` keys.
- UI: [AlignatorSettingsSchema.cs](src/dotnet/Alignator/Psi/CodeStyle/Formatting/AlignatorSettingsSchema.cs) ("Alignator align arguments" page part, live previews).

The full settings table — UI text, type, `.editorconfig` key, default — lives in
[docs/Settings.md](docs/Settings.md) as a generated, test-verified section (`DocsFreshnessTest`),
and [docs/Examples.md](docs/Examples.md) lists every key with an example per value.

## Alignator examples (docs/Examples.md)

- Single source of truth: shared settings examples live under `src/dotnet/Alignator/Examples/Examples/`.
  Each setting has one `<KEY>.cs` (before) file and one `<KEY>.<value>.cs.gold` (after) file per value;
  `<KEY>` is the `AlignatorSettingsKey` field name. `INT_ALIGN_INVOCATIONS` provides the built-in switch example.
  Combined examples use `<KEY>.cs` / `<KEY>.cs.gold`; showcase pairs live under `src/dotnet/Alignator/Examples/Readme/`.
  The files are embedded as resources `TBN.Alignator.Examples.<KEY>.cs[.gold]` in the Alignator assembly
  (see the `EmbeddedResource` ItemGroup in [Examples.props](src/dotnet/Alignator/Examples.props), imported by both
  `Alignator.csproj` and `Alignator.Rider.csproj`; the same folder is excluded from compilation, so no code may live there).
- The same files are shared by the settings-page previews (`AlignatorSettingsSchema` loads them via
  [AlignatorExamples.cs](src/dotnet/Alignator/Helpers/AlignatorExamples.cs) `GetBefore`), the tests
  (`ExampleResourcesTest`, `ExampleFormattingTest`, `ShowcaseFormattingTest`, `SettingsSchemaExamplesTest`)
  and the generated [docs/Examples.md](docs/Examples.md). Keep one source of truth per fact; never duplicate a block independently.
- Never edit generated files by hand: `docs/Examples.md` and `alignator:`-tagged sections in Markdown files.
  Change the generator, then regenerate.
- Regenerate `docs/Examples.md` from the embedded resources:

  ```bash
  ALIGNATOR_REGENERATE_EXAMPLES_MD=1 dotnet test src/dotnet/Alignator.Tests/Alignator.Tests.csproj --filter "FullyQualifiedName~ExamplesMdTest"
  ```
- Tagged sections in other Markdown files are marked with hidden `<!-- alignator:... -->` tags and verified
  byte-identical by `DocsFreshnessTest` (`DocsGenerator` renders them from the same sources). Currently these are
  the showcase sections in [README.md](README.md) and the settings/editorconfig sections in [docs/Settings.md](docs/Settings.md).
  Regenerate them with:

  ```bash
  ALIGNATOR_REGENERATE_DOCS=1 dotnet test src/dotnet/Alignator.Tests/Alignator.Tests.csproj --filter "FullyQualifiedName~DocsFreshnessTest"
  ```

  Keep freshness tests green and byte-identical after regeneration.
- Doc generators and freshness tests live in `src/dotnet/Alignator.Tests/Examples/`.
- Jurassic Park rule: all example data values use Jurassic Park dinosaur names (for example `Tyrannosaurus`,
  `Velociraptor`, `Triceratops`, `T-Rex`, `Blue`, `Echo`). Applies to test data, settings previews, doc comments,
  and documentation examples.

## Extending the plugin

1. Add the setting or enum value and register the rule in the matching provider.
2. Add the formatter test and its `.cs`/`.cs.gold` pair in the matching context folder.
3. Add shared examples under `src/dotnet/Alignator/Examples/Examples/`
   (`<KEY>.cs` plus one `<KEY>.<value>.cs.gold` per value); add showcase pairs under
   `src/dotnet/Alignator/Examples/Readme/` when needed.
4. List new setting keys in `ExamplesMdGenerator.Groups` and add the `ItemFor` entry
   in `AlignatorSettingsSchema.cs`; previews load through `AlignatorExamples`.
5. Regenerate the docs and run the relevant formatter and freshness tests.

## Tests and test data

- Formatter tests use `CodeFormatterWithExplicitSettingsTestBase<CSharpLanguage>` and `DoNamedTest2()`.
- Input and `.cs.gold` pairs live under `src/dotnet/Alignator.Tests/test/data/CodeFormatter/CSharp/AlignArguments/<Context>/`.
- Test `.cs` files are compiled intentionally so `<seealso>` crefs resolve. Keep the `TestData.cs` stubs
  and the intentional CS0219 suppression.
- `MaterializedExamplesTestBase` materializes embedded examples into a temp directory;
  edit the shared resources, not the materialized output.
- Use targeted tests while iterating; run the full test suite for final verification.

## Where to find what

| Topic                                         | Where                                                                                                                                                                              |
|-----------------------------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| .NET solution (plugin + tests)                | [Alignator.sln](Alignator.sln)                                                                                                                                                     |
| Gradle build (`buildPlugin`, `publishPlugin`) | [build.gradle.kts](build.gradle.kts)                                                                                                                                               |
| Plugin and Rider product versions             | [gradle.properties](gradle.properties)                                                                                                                                             |
| `SdkVersion`                                  | [src/dotnet/Plugin.props](src/dotnet/Plugin.props)                                                                                                                                 |
| Rider plugin descriptor                       | [src/rider/main/resources/META-INF/plugin.xml](src/rider/main/resources/META-INF/plugin.xml)                                                                                       |
| Release notes source                          | [CHANGELOG.md](CHANGELOG.md)                                                                                                                                                       |
| .NET-only pack/publish via MSBuild            | [publishPlugin.ps1](publishPlugin.ps1), [buildPlugin.ps1](buildPlugin.ps1)                                                                                                         |
| Workflow rules for implementation tasks       | [docs/PlanRules.md](docs/PlanRules.md)                                                                                                                                             |
| AI agent rules                                | [AGENTS.md](AGENTS.md)                                                                                                                                                             |
| Formatter tests                               | [Formatting tests](src/dotnet/Alignator.Tests/CodeFormatter/CSharp/AlignArguments/) — one test class per context + `MixedContextsFormattingTest` + `AllSettingsAtOnceCoverageTest` |
| Test data (`.cs` / `.cs.gold` pairs)          | [test/data](src/dotnet/Alignator.Tests/test/data/CodeFormatter/CSharp/AlignArguments/)                                                                                             |

## Build and test

```bash
./gradlew testDotNet buildPlugin  # .NET compile + formatter tests, zip + nupkg → output/
./gradlew build                   # Gradle assemble/check only (no .NET compile, no packaging)
./gradlew buildPlugin             # zip + nupkg → output/
./gradlew compileDotNet           # .NET only
./gradlew testDotNet              # formatter tests
./gradlew runIde                  # Rider sandbox with the plugin
dotnet test src/dotnet/Alignator.Tests/Alignator.Tests.csproj
dotnet test src/dotnet/Alignator.Tests/Alignator.Tests.csproj --filter "FullyQualifiedName~ConstructorArgumentsFormattingTest"
```

- Prerequisites: .NET SDK, net472 targeting pack, JDK 17, and Visual Studio MSBuild on Windows (found via `tools/vswhere.exe`).

## Versioning

Steps to prepare a new version:

1. Bump `PluginVersion` in [gradle.properties](gradle.properties) — it flows into the zip and the nupkg (the PowerShell scripts take `-Version` instead).
2. Add a section for the release in [CHANGELOG.md](CHANGELOG.md) — the build extracts the topmost section as release notes.

Rules to know:

- Marketplace checks SemVer (`MAJOR.MINOR.PATCH`, on by default for new plugins): <https://plugins.jetbrains.com/docs/marketplace/semver.html>
- IDE compatibility comes from the `Wave` NuGet dependency, derived from `SdkVersion` in [Plugin.props](src/dotnet/Plugin.props).
  The Rider frontend uses `ProductVersion` in [gradle.properties](gradle.properties); check both when changing the targeted IDE version.

## Publish

1. Set `PublishToken` in [gradle.properties](gradle.properties) — a permanent token from your JetBrains Marketplace profile.
2. First release only: upload the plugin manually on <https://plugins.jetbrains.com> (`publishPlugin` only works for updates) and replace the template placeholders (checklist below).
3. Run `./gradlew publishPlugin` — runs tests, builds both artifacts, pushes both:
   zip via the Marketplace upload API, nupkg via `dotnet nuget push` ([.NET upload docs](https://plugins.jetbrains.com/docs/marketplace/plugin-upload.html)).
4. Alternative, .NET only: `.\publishPlugin.ps1 -Version 1.0.0 -ApiKey <token>`.
5. Plugins must be signed before upload: <https://plugins.jetbrains.com/docs/marketplace/plugin-signing.html>

Placeholder checklist for the first release:

- [plugin.xml](src/rider/main/resources/META-INF/plugin.xml): `<version>`, `since-build`/`until-build` are patched by the Gradle build; the real `<description>` is in place (Marketplace approval checks this).
- [Plugin.props](src/dotnet/Plugin.props): `Description`, `Authors`, `PackageProjectUrl` and the MIT license (`PackageLicenseExpression`, [LICENSE](LICENSE)) are in place.
- Consider a `Company.Package` package ID (e.g. `ReSharperPlugin.Alignator`) — the ReSharper DevGuide requires a `.` in extension package IDs.

## Local installation

1. Rider (local build): **File | Settings | Plugins** → ⚙ → *Install Plugin from Disk…* → `output/Alignator-<version>.zip`.
2. ReSharper (local build): add the `output` folder as a package source in **ReSharper | Options | Environment | Extension Manager**, then install via Extension Manager.
3. Dev sandbox: `./gradlew runIde`.

## Requiring the plugin in a repository

Rider/ReSharper have no hard "this repo requires plugin X" enforcement. The repository can enforce the formatting configuration:

1. Commit the Alignator keys to the repository's `.editorconfig` (see [README.md](README.md#configuration-via-editorconfig)). Machines without the plugin simply ignore them.
2. Optionally host the nupkg on a private NuGet feed and add that feed in **ReSharper | Options | Environment | Extension Manager**.
3. Optionally verify alignment in CI (e.g. compare formatted output).
