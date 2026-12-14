# DEVELOPERS.md — Alignator Internals

For developers and AI agents working **on** Alignator. User-facing docs: [README.md](README.md).

## How it works

#### Architecture

- Two artifacts, always published together with the same version:
    - The Rider plugin zip (frontend wrapper, `src/rider/` + Gradle)
    - The ReSharper NuGet package (all logic, `net472`, `src/dotnet/`).

#### Alignment rules

- All alignment logic lives in [AlignArgumentsProviderBase.cs](src/dotnet/Alignator/Psi/CodeStyle/Formatting/AlignArgumentsProviderBase.cs) and its seven context subclasses (`ConstructorArgumentsProvider`, `FunctionArgumentsProvider`, `AttributeArgumentsProvider`, `NamedArgumentsProvider`, `CollectionInitializerArgumentsProvider`,
  `ObjectInitializerArgumentsProvider`, `WithExpressionAssignmentsProvider`): each extends `CSharpFormatterInfoProviderPart` via the shared base; together they register 21 `IntAlignRule` rules with priority `100_000` (runs after standard formatting).
- Rules require the built-in `int_align_invocations` switch (`CSharpFormatSettingsKey.INT_ALIGN_INVOCATIONS`) — no Alignator alignment without it.
  The settings page shows this switch at the top of the Alignator group.
- Named-argument alignment takes precedence: comma and paren rules stand back for calls and attribute lists that use named arguments, so no line is padded twice.

#### Alignment keys

- Alignment key = align-key group (`"Params"`, `"ParamsAssign"`, `"Func"`, `"FuncClose"`, `"Attr"`, `"AttrClose"`, `"CollInit"`, `"CollInitClose"`, `"ObjInit"`, `"ArgName"`, `"WithExpr"`) + comma/paren position + argument index + block offset ([NodeHelpers.cs](src/dotnet/Alignator/Helpers/NodeHelpers.cs) `GetContainingBlockOffset`) — alignment never crosses block boundaries.
- The first-argument rules (`FirstArgumentPosition`) align the gap before/after the opening parenthesis with one shared key per block. Their keys are disjoint from the comma-rule keys, so first-argument alignment and comma alignment are independent settings that can be enabled at the same time.
- Per-call rules (named arguments) and per-initializer rules (dictionary entries, with expressions) group by call/initializer offset instead.

#### Settings

- [AlignatorSettingsKey.cs](src/dotnet/Alignator/Psi/CodeStyle/Formatting/AlignatorSettingsKey.cs) — 16 entries with `[EditorConfigEntryAlias]` → `csharp_alignator_*` keys.
- UI: [AlignatorSettingsSchema.cs](src/dotnet/Alignator/Psi/CodeStyle/Formatting/AlignatorSettingsSchema.cs) ("Alignator align arguments" page part, live previews).

| Name (Setting UI)                                            | Type                    | `.editorconfig` key                                                 | Enum Value                                         |
|--------------------------------------------------------------|-------------------------|---------------------------------------------------------------------|----------------------------------------------------|
| Align invocation arguments in columns *(built-in, required)* | `bool`                  | `int_align_invocations`                                             | `CSharpFormatSettingsKey.INT_ALIGN_INVOCATIONS`    |
| Align arguments in constructor                               | `AlignPosition`         | `csharp_alignator_align_constructor_arguments`                      | `ALIGN_CONSTRUCTOR_ARGUMENTS`                      |
| Align argument in function                                   | `AlignPosition`         | `csharp_alignator_align_function_arguments`                         | `ALIGN_FUNCTION_ARGUMENTS`                         |
| Align arguments in attribute                                 | `AlignPosition`         | `csharp_alignator_align_attribute_arguments`                        | `ALIGN_ATTRIBUTE_ARGUMENTS`                        |
| Align first argument in constructor                          | `FirstArgumentPosition` | `csharp_alignator_align_constructor_arguments_first`                | `ALIGN_CONSTRUCTOR_ARGUMENTS_FIRST`                |
| Align first argument in function                             | `FirstArgumentPosition` | `csharp_alignator_align_function_arguments_first`                   | `ALIGN_FUNCTION_ARGUMENTS_FIRST`                   |
| Align first argument in attribute                            | `FirstArgumentPosition` | `csharp_alignator_align_attribute_arguments_first`                  | `ALIGN_ATTRIBUTE_ARGUMENTS_FIRST`                  |
| Align closing parenthesis in attribute                       | `bool`                  | `csharp_alignator_align_attribute_arguments_closing_paren`          | `ALIGN_ATTRIBUTE_ARGUMENTS_CLOSING_PAREN`          |
| Align closing parenthesis in function                        | `bool`                  | `csharp_alignator_align_function_arguments_closing_paren`           | `ALIGN_FUNCTION_ARGUMENTS_CLOSING_PAREN`           |
| Align argument names                                         | `bool`                  | `csharp_alignator_align_arguments_named`                            | `ALIGN_ARGUMENTS_NAMED`                            |
| Align key-values in collection initializer                   | `AlignPosition`         | `csharp_alignator_align_collection_initializer_key_values`          | `ALIGN_COLLECTION_INITIALIZER_KEY_VALUES`          |
| Align closing braces in collection initializer               | `bool`                  | `csharp_alignator_align_collection_initializer_closing_braces`      | `ALIGN_COLLECTION_INITIALIZER_CLOSING_BRACES`      |
| Align opening braces in object initializer                   | `OpeningBracePosition`  | `csharp_alignator_align_object_initializer_opening_braces`          | `ALIGN_OBJECT_INITIALIZER_OPENING_BRACES`          |
| Align opening braces in declared object initializers         | `bool`                  | `csharp_alignator_align_object_initializer_opening_braces_declared` | `ALIGN_OBJECT_INITIALIZER_OPENING_BRACES_DECLARED` |
| Align assignments in object initializer                      | `bool`                  | `csharp_alignator_align_object_initializer_assignments`             | `ALIGN_OBJECT_INITIALIZER_ASSIGNMENTS`             |
| Align closing braces in object initializer                   | `bool`                  | `csharp_alignator_align_object_initializer_closing_braces`          | `ALIGN_OBJECT_INITIALIZER_CLOSING_BRACES`          |
| Align assignments in with expression                         | `bool`                  | `csharp_alignator_align_with_expression_assignments`                | `ALIGN_WITH_EXPRESSION_ASSIGNMENTS`                |

- **Enum Value** is the settings key used in code — `INT_*` fields on `AlignatorSettingsKey`, the built-in switch on `CSharpFormatSettingsKey`.

##### `AlignPosition` (arguments after the first)

| .DotSettings       | `.editorconfig`      |
|--------------------|----------------------|
| `DoNotChange`      | `do_not_change`      |
| `SpaceBeforeComma` | `space_before_comma` |
| `SpaceAfterComma`  | `space_after_comma`  |

##### `FirstArgumentPosition` (the first argument)

| .DotSettings            | `.editorconfig`           |
|-------------------------|---------------------------|
| `DoNotChange`           | `do_not_change`           |
| `SpaceBeforeParenthese` | `space_before_parenthese` |
| `SpaceAfterParenthese`  | `space_after_parenthese`  |

The first-argument settings are independent of the comma settings: both can be enabled at the same time —
the first-argument setting pads the parenthesis gap, the comma setting pads the comma gaps.
The `csharp_alignator_align_collection_initializer_key_values` setting uses `AlignPosition` only (dictionary-style entries have no parentheses).

##### `bool`

| .DotSettings | `.editorconfig` |
|--------------|-----------------|
| `True`       | `true`          |
| `False`      | `false`         |

## Alignator examples (docs/Examples.md)

- Single source of truth: one pair `src/dotnet/Alignator/Examples/<KEY>.cs` (before) / `<KEY>.cs.gold` (after) per setting — `<KEY>` is the `AlignatorSettingsKey` field name, plus `INT_ALIGN_INVOCATIONS` for the built-in switch. The pairs are embedded as resources `TBN.Alignator.Examples.<KEY>.cs[.gold]` in the Alignator assembly (see the `EmbeddedResource` ItemGroup in `Alignator.csproj` / `Alignator.Rider.csproj`; the same folder is excluded from compilation, so no code may live there).
- The same files are shared by the settings-page previews (`AlignatorSettingsSchema` loads them via [AlignatorExamples.cs](src/dotnet/Alignator/Helpers/AlignatorExamples.cs) `GetBefore`), the tests (`ExampleResourcesTest`, `ExampleFormattingTest`, `SettingsSchemaExamplesTest`) and the generated [docs/Examples.md](docs/Examples.md).
- Regenerate `docs/Examples.md` from the embedded resources:

  ```bash
  ALIGNATOR_REGENERATE_EXAMPLES_MD=1 dotnet test src/dotnet/Alignator.Tests/Alignator.Tests.csproj --filter "FullyQualifiedName~ExamplesMdTest"
  ```

- Keep Jurassic Park dinosaur names in the examples (see [AGENTS.md](AGENTS.md)).

## Where to find what

| Topic                                         | Where                                                                                                                                                                              |
|-----------------------------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| .NET solution (plugin + tests)                | [Alignator.sln](Alignator.sln)                                                                                                                                                     |
| Gradle build (`buildPlugin`, `publishPlugin`) | [build.gradle.kts](build.gradle.kts)                                                                                                                                               |
| Plugin version, SDK version                   | [gradle.properties](gradle.properties)                                                                                                                                             |
| `SdkVersion` (sync with `ProductVersion`)     | [src/dotnet/Plugin.props](src/dotnet/Plugin.props)                                                                                                                                 |
| Rider plugin descriptor                       | [src/rider/main/resources/META-INF/plugin.xml](src/rider/main/resources/META-INF/plugin.xml)                                                                                       |
| Release notes source                          | [CHANGELOG.md](CHANGELOG.md)                                                                                                                                                       |
| .NET-only pack/publish via MSBuild            | [publishPlugin.ps1](publishPlugin.ps1), [buildPlugin.ps1](buildPlugin.ps1)                                                                                                         |
| Workflow rules for implementation tasks       | [docs/PlanRules.md](docs/PlanRules.md)                                                                                                                                             |
| AI agent rules (incl. dinosaur names)         | [AGENTS.md](AGENTS.md)                                                                                                                                                             |
| Formatter tests                               | [Formatting tests](src/dotnet/Alignator.Tests/CodeFormatter/CSharp/AlignArguments/) — one test class per context + `MixedContextsFormattingTest` + `AllSettingsAtOnceCoverageTest` |
| Test data (`.cs` / `.cs.gold` pairs)          | [test/data](src/dotnet/Alignator.Tests/test/data/CodeFormatter/CSharp/AlignArguments/)                                                                                             |

## Build and test

```bash
./gradlew build          # compile + zip + nupkg → output/ (formatter tests run via testDotNet, also as part of publishPlugin)
./gradlew buildPlugin    # zip only
./gradlew compileDotNet  # .NET only
./gradlew testDotNet     # formatter tests --warning-mode all
./gradlew runIde         # Rider sandbox with the plugin
dotnet test src/dotnet/Alignator.Tests/Alignator.Tests.csproj
```

- Prerequisites: .NET SDK, net472 targeting pack, JDK 17+, Visual Studio MSBuild (found via `tools/vswhere.exe`).
- New test = `.cs` input + `.cs.gold` expected output under `test/data/...` + a `DoNamedTest2()` method.

## Versioning

Steps to prepare a new version:

1. Bump `PluginVersion` in [gradle.properties](gradle.properties) — it flows into the zip and the nupkg (the PowerShell scripts take `-Version` instead).
2. Add a section for the release in [CHANGELOG.md](CHANGELOG.md) — the build extracts the topmost section as release notes.

Rules to know:

- Marketplace checks SemVer (`MAJOR.MINOR.PATCH`, on by default for new plugins): <https://plugins.jetbrains.com/docs/marketplace/semver.html>
- IDE compatibility comes from the `Wave` NuGet dependency (`253.0.0` ⇔ Rider/ReSharper 2025.3), derived from `SdkVersion` in [Plugin.props](src/dotnet/Plugin.props).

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

## Install

1. Rider (released): **File | Settings | Plugins** → Marketplace → search "Alignator".
2. ReSharper (released): **ReSharper | Extension Manager** → search "Alignator".
3. Rider (local build): **File | Settings | Plugins** → ⚙ → *Install Plugin from Disk…* → `output/Alignator-<version>.zip`.
4. ReSharper (local build): add the `output` folder as a package source in **ReSharper | Options | Environment | Extension Manager**, then install via Extension Manager.
5. Dev sandbox: `./gradlew runIde`.

## Requiring the plugin in a repository

- Rider/ReSharper have no hard "this repo requires plugin X" enforcement.
- Commit the Alignator keys to the repo's `.editorconfig` (see [README.md](README.md#configuration-via-editorconfig)) — machines without the plugin simply ignore them.
- Optionally host the nupkg on a private NuGet feed listed in **ReSharper | Options | Environment | Extension Manager**.
- Optionally verify alignment in CI (e.g. compare formatted output).
