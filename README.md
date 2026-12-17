# Alignator

![alignator-192.png](brand/png/alignator-192.png)

Alignator is a plugin for **JetBrains Rider and ReSharper** that pads whitespace in C# code so that related elements line up in clean columns:
arguments of constructor, function, and attribute calls, values of named arguments, dictionary-style entries in collection initializers, object initializers inside collections and in declarations or assignments, and assignments in `with` expressions.

## What can be aligned

For example, arguments of function calls:

**Before**

```csharp
Caller.FeedDinosaurs("T-Rex", "Raptor", "Moros", "Triceratops");
Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor", "Carno", "Spino");
Caller.FeedDinosaurs("Veloci", "Baryo", "Moso", "Dilophosaurus");
```

**After**

```csharp
Caller.FeedDinosaurs("T-Rex",                      "Raptor", "Moros", "Triceratops");
Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor",  "Carno", "Spino");
Caller.FeedDinosaurs("Veloci",                     "Baryo",  "Moso",  "Dilophosaurus");
```

…or arguments of test attributes:

**Before**

```csharp
[TestCase("Tyrannosaurus", "Rex")]
[TestCase("Pachycephalosaurus", "Pachy")]
```

**After**

```csharp
[TestCase("Tyrannosaurus"     , "Rex"   )]
[TestCase("Pachycephalosaurus", "Pachy" )]
```

### Alignment modes

The argument settings (constructor, function, attribute) come in two independent groups:
one for the arguments after the first, one for the first argument. The two settings work
together - they never exclude each other, and each can also be enabled on its own.

Arguments after the first (`csharp_alignator_align_*_arguments`):

- **SpaceAfterComma** — pads after each comma, so arguments start in the same column
- **SpaceBeforeComma** — pads before each comma, so the commas line up vertically

The first argument (`csharp_alignator_align_*_arguments_first`):

- **SpaceBeforeParenthese** — pads before the opening parenthesis, so the parentheses (and with them the first arguments) line up vertically
- **SpaceAfterParenthese** — pads after the opening parenthesis, so the first arguments line up vertically

<!-- alignator:readme-showcase -->
```csharp
// Default Rider/ReSharper
Caller.FeedDinosaurs("T-Rex", "Raptor", "Moros", "Triceratops");
Caller.CountHerdInPaddock("Gallimimus", "Indor", "Carno", "Spino");
Caller.FeedDinosaurs("Ankylo", "Tyrannosaurus", "Indominus rex", "Brachio");

// AlignPosition = SpaceBeforeComma
Caller.FeedDinosaurs("T-Rex"          , "Raptor"       , "Moros"        , "Triceratops");
Caller.CountHerdInPaddock("Gallimimus", "Indor"        , "Carno"        , "Spino");
Caller.FeedDinosaurs("Ankylo"         , "Tyrannosaurus", "Indominus rex", "Brachio");

// FirstArgumentPosition = SpaceBeforeParenthese
Caller.FeedDinosaurs                ("T-Rex", "Raptor", "Moros", "Triceratops");
Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor", "Carno", "Spino");
Caller.FeedDinosaurs                ("Veloci", "Baryo", "Moso", "Dilophosaurus");

// FirstArgumentPosition = SpaceAfterParenthese
Caller.FeedDinosaurs(                "T-Rex", "Raptor", "Moros", "Triceratops");
Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor", "Carno", "Spino");
Caller.FeedDinosaurs(                "Veloci", "Baryo", "Moso", "Dilophosaurus");

// FirstArgumentPosition = SpaceAfterParenthese + AlignPosition = SpaceBeforeComma
Caller.FeedDinosaurs(                "T-Rex"     , "Raptor", "Moros", "Triceratops");
Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor" , "Carno", "Spino");
Caller.FeedDinosaurs(                "Veloci"    , "Baryo" , "Moso" , "Dilophosaurus");
```
<!-- /alignator:readme-showcase -->

> **Note on SpaceBeforeComma:** it is rarely used as the final code style in production.
> But it is handy as a temporary working style — quickly switch to it, make bulk edits where the visible comma columns help, then switch back to your usual style.

> Whether closing brackets are aligned too is decided by separate settings:
> `csharp_alignator_align_attribute_arguments_closing_paren` for the `)` of attributes, `csharp_alignator_align_function_arguments_closing_paren` for the `)` of function calls, and `csharp_alignator_align_collection_initializer_closing_braces` for the `}` of dictionary-style entries,
> as well as `csharp_alignator_align_object_initializer_closing_braces` for the `}` of object initializer entries inside collections.

## Settings

Open **[File | Settings | Editor | Code Style | C#](jetbrains://Rider/settings?name=Editor--Code+Style--C%23)**, tab **Others**, section **Alignator align arguments**.
In Visual Studio with ReSharper: **ReSharper | Options | Code Editing | C# | Code Style | Others**.

> **Important:** All Alignator alignments are driven by ReSharper's built-in column-alignment engine.  
> They only take effect when the built-in `int_align_invocations` switch is enabled (`true`) —  
> `int_align_variables` alone does not enable them.  
> For convenience, the switch is also shown at the top of the Alignator settings group —  
> it is the same value as in ReSharper's own formatting settings,  
> so changing it in either place updates the single stored value.

Every setting — settings-store key, `.editorconfig` alias, valid values and a before/after
example — is listed in [docs/Examples.md](docs/Examples.md).
That file is generated from the code and verified by a unit test, so it can never go stale.

<!-- alignator:settings-table -->
| Setting                                            | .editorconfig key                                                   | Type                    | Default       | Settings UI text                                                                       |
|----------------------------------------------------|---------------------------------------------------------------------|-------------------------|---------------|----------------------------------------------------------------------------------------|
| `INT_ALIGN_INVOCATIONS`                            | `int_align_invocations`                                             | `bool`                  | `false`       | Align invocations (built-in ReSharper switch - required for every Alignator alignment) |
| `ALIGN_ARGUMENTS_NAMED`                            | `csharp_alignator_align_arguments_named`                            | `bool`                  | `false`       | Align argument names                                                                   |
| `ALIGN_ATTRIBUTE_ARGUMENTS`                        | `csharp_alignator_align_attribute_arguments`                        | `AlignPosition`         | `DoNotChange` | Align arguments in attribute                                                           |
| `ALIGN_ATTRIBUTE_ARGUMENTS_CLOSING_PAREN`          | `csharp_alignator_align_attribute_arguments_closing_paren`          | `bool`                  | `false`       | Align closing parenthesis in attribute                                                 |
| `ALIGN_ATTRIBUTE_ARGUMENTS_FIRST`                  | `csharp_alignator_align_attribute_arguments_first`                  | `FirstArgumentPosition` | `DoNotChange` | Align first argument in attribute                                                      |
| `ALIGN_COLLECTION_INITIALIZER_CLOSING_BRACES`      | `csharp_alignator_align_collection_initializer_closing_braces`      | `bool`                  | `false`       | Align closing braces in collection initializer                                         |
| `ALIGN_COLLECTION_INITIALIZER_KEY_VALUES`          | `csharp_alignator_align_collection_initializer_key_values`          | `AlignPosition`         | `DoNotChange` | Align key-values in collection initializer                                             |
| `ALIGN_CONSTRUCTOR_ARGUMENTS`                      | `csharp_alignator_align_constructor_arguments`                      | `AlignPosition`         | `DoNotChange` | Align arguments in constructor                                                         |
| `ALIGN_CONSTRUCTOR_ARGUMENTS_FIRST`                | `csharp_alignator_align_constructor_arguments_first`                | `FirstArgumentPosition` | `DoNotChange` | Align first argument in constructor                                                    |
| `ALIGN_FUNCTION_ARGUMENTS`                         | `csharp_alignator_align_function_arguments`                         | `AlignPosition`         | `DoNotChange` | Align argument in function                                                             |
| `ALIGN_FUNCTION_ARGUMENTS_CLOSING_PAREN`           | `csharp_alignator_align_function_arguments_closing_paren`           | `bool`                  | `false`       | Align closing parenthesis in function                                                  |
| `ALIGN_FUNCTION_ARGUMENTS_FIRST`                   | `csharp_alignator_align_function_arguments_first`                   | `FirstArgumentPosition` | `DoNotChange` | Align first argument in function                                                       |
| `ALIGN_OBJECT_INITIALIZER_ASSIGNMENTS`             | `csharp_alignator_align_object_initializer_assignments`             | `bool`                  | `false`       | Align assignments in object initializer                                                |
| `ALIGN_OBJECT_INITIALIZER_CLOSING_BRACES`          | `csharp_alignator_align_object_initializer_closing_braces`          | `bool`                  | `false`       | Align closing braces in object initializer                                             |
| `ALIGN_OBJECT_INITIALIZER_OPENING_BRACES`          | `csharp_alignator_align_object_initializer_opening_braces`          | `OpeningBracePosition`  | `DoNotChange` | Align opening braces in object initializer                                             |
| `ALIGN_OBJECT_INITIALIZER_OPENING_BRACES_DECLARED` | `csharp_alignator_align_object_initializer_opening_braces_declared` | `bool`                  | `false`       | Align opening braces in declared object initializers                                   |
| `ALIGN_PROPERTIES_WITH_ATTRIBUTES`                 | `csharp_alignator_align_properties_with_attributes`                 | `bool`                  | `false`       | Align properties with attributes                                                       |
| `ALIGN_WITH_EXPRESSION_ASSIGNMENTS`                | `csharp_alignator_align_with_expression_assignments`                | `bool`                  | `false`       | Align assignments in with expression                                                   |
<!-- /alignator:settings-table -->

## Configuration via .editorconfig

The same settings can be configured in `.editorconfig` (the `csharp_alignator_*` keys plus the
built-in `int_align_invocations`); machines without the plugin simply ignore them.
[docs/Examples.md](docs/Examples.md) shows each key next to its before/after example.

<!-- alignator:editorconfig-block -->
```ini
[*.cs]
# Built-in switch: required for every Alignator alignment
int_align_invocations = false

csharp_alignator_align_arguments_named = false
csharp_alignator_align_attribute_arguments = do_not_change
csharp_alignator_align_attribute_arguments_closing_paren = false
csharp_alignator_align_attribute_arguments_first = do_not_change
csharp_alignator_align_collection_initializer_closing_braces = false
csharp_alignator_align_collection_initializer_key_values = do_not_change
csharp_alignator_align_constructor_arguments = do_not_change
csharp_alignator_align_constructor_arguments_first = do_not_change
csharp_alignator_align_function_arguments = do_not_change
csharp_alignator_align_function_arguments_closing_paren = false
csharp_alignator_align_function_arguments_first = do_not_change
csharp_alignator_align_object_initializer_assignments = false
csharp_alignator_align_object_initializer_closing_braces = false
csharp_alignator_align_object_initializer_opening_braces = do_not_change
csharp_alignator_align_object_initializer_opening_braces_declared = false
csharp_alignator_align_properties_with_attributes = false
csharp_alignator_align_with_expression_assignments = false
```

<!-- /alignator:editorconfig-block -->

Valid values for the `AlignPosition` settings: `do_not_change`, `space_before_comma`, `space_after_comma`.
Bool settings take `true` / `false`.
Valid values for the `FirstArgumentPosition` settings: `do_not_change`, `space_before_parenthese`,
`space_after_parenthese`.
Valid values for the `OpeningBracePosition` setting: `do_not_change`, `space_before_brace`, `space_after_brace`.
Each first-argument setting combines freely with its comma counterpart,
and the collection-initializer setting has no first-argument counterpart (dictionary-style entries have no parentheses).

## Examples

> All examples assume `int_align_invocations = true`.
> This built-in switch is required for every Alignator alignment.

Three representative examples — function arguments, attributes and a collection initializer —
rendered from the embedded example resources, the single source of truth shared by the settings
page, the tests and this document:

<!-- alignator:examples -->
### Align argument in function

> `csharp_alignator_align_function_arguments` (`ALIGN_FUNCTION_ARGUMENTS`)

**Before**

```csharp
static void CallFunctions()
{
  Caller.FeedDinosaurs("T-Rex",  "Raptor",        "Moros",         "Triceratops");
  Caller.FeedDinosaurs("Ankylo", "Tyrannosaurus", "Indominus rex", "Brachio");
  Caller.TrackPack("Gallimimus", "Indor", "Carno", "Spino");
  Caller.FeedDinosaurs("Veloci", "Baryo", "Moso", "Dilophosaurus");
  Caller.CountHerdInPaddock("T-Rex", "Raptor", "Moros", "Triceratops");
  Caller.FeedDinosaurs("Ankylo", "Tyrannosaurus", "Indominus rex", "Brachio");
  Caller.Scan("Gallimimus", "Indor", "Carno", "Spino");
  Caller.FeedDinosaurs("Veloci", "Baryo", "Moso", "Dilophosaurus");
}
```

**After** (`space_after_comma`)

```csharp
static void CallFunctions()
{
  Caller.FeedDinosaurs("T-Rex",      "Raptor",        "Moros",         "Triceratops");
  Caller.FeedDinosaurs("Ankylo",     "Tyrannosaurus", "Indominus rex", "Brachio");
  Caller.TrackPack("Gallimimus",     "Indor",         "Carno",         "Spino");
  Caller.FeedDinosaurs("Veloci",     "Baryo",         "Moso",          "Dilophosaurus");
  Caller.CountHerdInPaddock("T-Rex", "Raptor",        "Moros",         "Triceratops");
  Caller.FeedDinosaurs("Ankylo",     "Tyrannosaurus", "Indominus rex", "Brachio");
  Caller.Scan("Gallimimus",          "Indor",         "Carno",         "Spino");
  Caller.FeedDinosaurs("Veloci",     "Baryo",         "Moso",          "Dilophosaurus");
}
```

### Align arguments in attribute

> `csharp_alignator_align_attribute_arguments` (`ALIGN_ATTRIBUTE_ARGUMENTS`)

**Before**

```csharp
[TyrannosaurusTestCase("Tyrannosaurus", "Rex")]
[RaptorTest("Velociraptor", "Raptor")]
[TestCase("Moros", "Moros")]
[PachycephalosaurusTestCase("Pachycephalosaurus", "Pachy")]
[TestFixture]
public void RegisterDinosaur(string name, string nickname) { }
```

**After** (`space_after_comma`)

```csharp
[TyrannosaurusTestCase("Tyrannosaurus",           "Rex")]
[RaptorTest("Velociraptor",                       "Raptor")]
[TestCase("Moros",                                "Moros")]
[PachycephalosaurusTestCase("Pachycephalosaurus", "Pachy")]
[TestFixture]
public void RegisterDinosaur(string name, string nickname)
{
}
```

### Align key-values in collection initializer

> `csharp_alignator_align_collection_initializer_key_values` (`ALIGN_COLLECTION_INITIALIZER_KEY_VALUES`)

**Before**

```csharp
static void DinoFacts()
{
  Dictionary<string, string> indominusRexFacts = new()
  {
    {"Name", "Indominus Rex"},
    {"Diet", "Carnivore"},
    {"Period", "Cretaceous"},
    {"Weight", "8,000 kg"},
    {"Enclosure", "Paddock 11"},
    {"Genome", "T-Rex, Velociraptor, Cuttlefish, Tree Frog"},
  };
}
```

**After** (`space_after_comma`)

```csharp
static void DinoFacts()
{
  Dictionary<string, string> indominusRexFacts = new()
  {
    { "Name",      "Indominus Rex" },
    { "Diet",      "Carnivore" },
    { "Period",    "Cretaceous" },
    { "Weight",    "8,000 kg" },
    { "Enclosure", "Paddock 11" },
    { "Genome",    "T-Rex, Velociraptor, Cuttlefish, Tree Frog" },
  };
}
```

<!-- /alignator:examples -->

The tagged section is generated — do not edit it by hand.
`DocsFreshnessTest` verifies it byte-identical against the generator output and rewrites it when
the tests run with `ALIGNATOR_REGENERATE_DOCS=1` (see [DEVELOPERS.md](DEVELOPERS.md)).

[docs/Examples.md](docs/Examples.md) shows a before/after pair for every setting.

## License

Alignator is released under the [MIT License](LICENSE).

---

> **For developers and AI agents:** everything about how this project works — architecture, build, versioning, publishing, and installation —
> is documented in [DEVELOPERS.md](DEVELOPERS.md).
