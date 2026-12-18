# Alignator

![alignator-192.png](brand/png/alignator-192.png)

> **TL;DR:** Alignator pads whitespace so that related parts of C# code line up in clean columns.

Alignator picks up where Rider/ReSharper's built-in formatting stops: it builds on the existing
code-formatting rules and extends them with new alignment options. The goal is code that is easier
to read and scan — so mistakes are spotted faster, bulk edits are simpler to make, and your inner
monk can sleep more peacefully.

## What it looks like

The same code, three ways:

**Default Rider/ReSharper**

<!-- alignator:readme-showcase-default -->
```csharp
[TyrannosaurusTestCase("Tyrannosaurus", "Rex")]
[RaptorTest("Velociraptor", "Raptor")]
static void MixedShowcase()
{
  // Function calls
  Caller.FeedDinosaurs("T-Rex", "Raptor", "Moros", "Triceratops");
  Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor", "Carno", "Spino");

  // Constructor calls
  Tyrannosaurus tRex = new("T-Rex", "Carnivore", 8000, true);
  Velociraptor raptor = new("Raptor", "Carnivore", 150, true);

  // Named arguments
  Caller.FeedDinosaurs(rex: "T-Rex",
    raptor: "Blue",
    spino: "Spino");

  // Dictionary-style entries
  Dictionary<string, string> facts = new()
  {
    { "Name", "Indominus Rex" },
    { "Diet", "Carnivore" },
    { "Period", "Cretaceous" },
  };

  // Object initializers in a collection
  Tyrannosaurus[] paddock =
  [
    new Tyrannosaurus("T-Rex") { Height = 2, Diet = "Carnivore" },
    new Tyrannosaurus("Indominus Rex") { Height = 4, Diet = "Carnivore" },
  ];

  // With expression
  DinosaurRecord indominus = trex with
  {
    Name = "Indominus Rex",
    Diet = "Carnivore",
    PaddockNumber = 11,
  };
```
<!-- /alignator:readme-showcase-default -->

**Alignator with `space_after_comma` (all Alignator settings on)**

<!-- alignator:readme-showcase-after-comma -->
```csharp
[TyrannosaurusTestCase("Tyrannosaurus", "Rex"   )]
[RaptorTest(           "Velociraptor",  "Raptor")]
static void MixedShowcase()
{
  // Function calls
  Caller.FeedDinosaurs(                "T-Rex",      "Raptor", "Moros", "Triceratops");
  Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor",  "Carno", "Spino"      );

  // Constructor calls
  Tyrannosaurus tRex = new( "T-Rex",  "Carnivore", 8000, true);
  Velociraptor raptor = new("Raptor", "Carnivore", 150,  true);

  // Named arguments
  Caller.FeedDinosaurs(rex: "T-Rex",
    raptor:                 "Blue",
    spino:                  "Spino");

  // Dictionary-style entries
  Dictionary<string, string> facts = new()
  {
    { "Name",   "Indominus Rex" },
    { "Diet",   "Carnivore"     },
    { "Period", "Cretaceous"    },
  };

  // Object initializers in a collection
  Tyrannosaurus[] paddock =
  [
    new Tyrannosaurus("T-Rex") {         Height = 2, Diet = "Carnivore" },
    new Tyrannosaurus("Indominus Rex") { Height = 4, Diet = "Carnivore" },
  ];

  // With expression
  DinosaurRecord indominus = trex with
  {
    Name          = "Indominus Rex",
    Diet          = "Carnivore",
    PaddockNumber = 11,
  };
```
<!-- /alignator:readme-showcase-after-comma -->

**Alignator with `space_before_comma` (all Alignator settings on)**

<!-- alignator:readme-showcase-before-comma -->
```csharp
[TyrannosaurusTestCase("Tyrannosaurus", "Rex"   )]
[RaptorTest(           "Velociraptor" , "Raptor")]
static void MixedShowcase()
{
  // Function calls
  Caller.FeedDinosaurs(                "T-Rex"     , "Raptor", "Moros", "Triceratops");
  Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor" , "Carno", "Spino"      );

  // Constructor calls
  Tyrannosaurus tRex = new( "T-Rex" , "Carnivore", 8000, true);
  Velociraptor raptor = new("Raptor", "Carnivore", 150 , true);

  // Named arguments
  Caller.FeedDinosaurs(rex: "T-Rex",
    raptor:                 "Blue",
    spino:                  "Spino");

  // Dictionary-style entries
  Dictionary<string, string> facts = new()
  {
    { "Name"  , "Indominus Rex" },
    { "Diet"  , "Carnivore"     },
    { "Period", "Cretaceous"    },
  };

  // Object initializers in a collection
  Tyrannosaurus[] paddock =
  [
    new Tyrannosaurus("T-Rex")         { Height = 2, Diet = "Carnivore" },
    new Tyrannosaurus("Indominus Rex") { Height = 4, Diet = "Carnivore" },
  ];

  // With expression
  DinosaurRecord indominus = trex with
  {
    Name          = "Indominus Rex",
    Diet          = "Carnivore",
    PaddockNumber = 11,
  };
```
<!-- /alignator:readme-showcase-before-comma -->

> **Note on `space_before_comma`:** this is rarely a style you want to commit as-is.
> Its purpose is as a temporary working style — switch it on, do your bulk edits with the
> visible comma columns, then switch back to your usual style.

The three blocks above are generated from the embedded example resources and verified
byte-identical by a unit test (`DocsFreshnessTest`) — regenerate with `ALIGNATOR_REGENERATE_DOCS=1`.

## What can be aligned

- arguments of constructor, function and attribute calls — after the first argument, the first argument, and the closing parenthesis
- values of named arguments
- dictionary-style `{"Key", Value}` entries in collection initializers
- object initializers inside collections
- assignments in `with` expressions
- properties with attributes

Examples for every setting and value: [docs/Examples.md](docs/Examples.md).

## Settings

- **Rider:** [File | Settings | Editor | Code Style | C#](jetbrains://Rider/settings?name=Editor--Code+Style--C%23) → tab **Others** → section **Alignator align arguments**
- **Visual Studio with ReSharper:** ReSharper | Options | Code Editing | C# | Code Style | **Others** → section **Alignator align arguments**

> **Important:** All Alignator alignments are driven by ReSharper's built-in column-alignment engine.  
> They only take effect when the built-in `int_align_invocations` switch is enabled (`true`) —  
> `int_align_variables` alone does not enable them.  
> For convenience, the switch is also shown at the top of the Alignator settings group —  
> it is the same value as in ReSharper's own formatting settings,  
> so changing it in either place updates the single stored value.

The full settings table (settings-store key, .editorconfig key, type, default, settings-UI text)
and ready-to-paste `.editorconfig` blocks (defaults / recommended / everything on) live in
[docs/Settings.md](docs/Settings.md) — generated from the code and verified by a unit test,
so they can never go stale.

## Configuration via .editorconfig

The same settings can also be set in `.editorconfig` — one `csharp_alignator_*` key per setting,
plus the built-in `int_align_invocations`. Editors without the plugin ignore unknown keys,
so the file is harmless there.

```ini
[*.cs]
int_align_invocations = true
csharp_alignator_align_function_arguments = space_after_comma
```

All keys with their valid values — as defaults, as a recommended set and as an everything-enabled
block — are in [docs/Settings.md](docs/Settings.md).

## License

Alignator is released under the [MIT License](LICENSE).

---

> **For developers and AI agents:** everything about how this project works — architecture, build, versioning, publishing, and installation —
> is documented in [DEVELOPERS.md](DEVELOPERS.md).
