# Alignator Examples

One before/after code example per Alignator setting, grouped by where the setting applies.

<!--
  Generated file - do not edit by hand. The examples are the embedded resources
  TBN.Alignator.Examples.<KEY>.cs (before) / <KEY>.cs.gold (after) of the Alignator assembly -
  the single source of truth shared by the settings page, the tests and this document.
  Regenerate with ALIGNATOR_REGENERATE_EXAMPLES_MD=1:
  dotnet test src/dotnet/Alignator.Tests/Alignator.Tests.csproj --filter "FullyQualifiedName~ExamplesMdTest"
-->

## INT_ALIGN_INVOCATIONS

| Key | `INT_ALIGN_INVOCATIONS` |
|---|---|
| EditorConfig | `int_align_invocations` |
| Settings UI | Align invocations (built-in ReSharper switch - required for every Alignator alignment) |
| Values | `false` · `true` |

**Before** (`false`, default)

```csharp
[TestCase("Tyrannosaurus", "Rex")]
[TestCase("Velociraptor", "Raptor")]
[TestCase("Moros", "Moros")]
[TestFixture]
class DinosaurTests
{
  public void RegisterDinosaur(string name, string nickname)
  {
  }
}
```

**After** (`true`)

```csharp
[TestCase("Tyrannosaurus", "Rex")]
[TestCase("Velociraptor",  "Raptor")]
[TestCase("Moros",         "Moros")]
[TestFixture]
class DinosaurTests
{
  public void RegisterDinosaur(string name, string nickname)
  {
  }
}
```

## Call-site argument lists

### ALIGN_ARGUMENTS_NAMED

| Key | `ALIGN_ARGUMENTS_NAMED` |
|---|---|
| EditorConfig | `csharp_alignator_align_arguments_named` |
| Settings UI | Align argument names |
| Values | `false` · `true` |

**Before** (`false`, default)

```csharp
static void CallFunctions()
{
  Tyrannosaurus tRex = new(name: "T-Rex",
    diet: "Carnivore",
    weight: 8000,
    isCarnivore: true,
    dietType: Diet.Carnivore,
    park: "Jurassic Park");

  Velociraptor raptor = new(
    name: "Raptor",
    diet: "Carnivore",
    weight: 150,
    isCarnivore: true,
    dietType: Diet.Carnivore,
    park: "Jurassic Park 2 - The Lost World") { Height = 2 };
}
```

**After** (`true`)

```csharp
static void CallFunctions()
{
  Tyrannosaurus tRex = new(name: "T-Rex",
    diet:                        "Carnivore",
    weight:                      8000,
    isCarnivore:                 true,
    dietType:                    Diet.Carnivore,
    park:                        "Jurassic Park");

  Velociraptor raptor = new(
    name:        "Raptor",
    diet:        "Carnivore",
    weight:      150,
    isCarnivore: true,
    dietType:    Diet.Carnivore,
    park:        "Jurassic Park 2 - The Lost World") { Height = 2 };
}
```

### ALIGN_ATTRIBUTE_ARGUMENTS

| Key | `ALIGN_ATTRIBUTE_ARGUMENTS` |
|---|---|
| EditorConfig | `csharp_alignator_align_attribute_arguments` |
| Settings UI | Align arguments in attribute |
| Values | `do_not_change` · `space_after_comma` · `space_before_comma` |

**Before** (`do_not_change`, default)

```csharp
[TestCase("Tyrannosaurus",      "Rex")]
[TestCase("Velociraptor",       "Raptor")]
[TestCase("Moros",              "Moros")]
[TestCase("Pachycephalosaurus", "Pachy")]
[TestFixture]
public void RegisterDinosaur(string name, string nickname)
{
}
```

**After** (`space_after_comma`)

```csharp
[TestCase("Tyrannosaurus",      "Rex")]
[TestCase("Velociraptor",       "Raptor")]
[TestCase("Moros",              "Moros")]
[TestCase("Pachycephalosaurus", "Pachy")]
[TestFixture]
public void RegisterDinosaur(string name, string nickname)
{
}
```

**After** (`space_before_comma`)

```csharp
[TestCase("Tyrannosaurus"     , "Rex")]
[TestCase("Velociraptor"      , "Raptor")]
[TestCase("Moros"             , "Moros")]
[TestCase("Pachycephalosaurus", "Pachy")]
[TestFixture]
public void RegisterDinosaur(string name, string nickname)
{
}
```

### ALIGN_ATTRIBUTE_ARGUMENTS_CLOSING_PAREN

| Key | `ALIGN_ATTRIBUTE_ARGUMENTS_CLOSING_PAREN` |
|---|---|
| EditorConfig | `csharp_alignator_align_attribute_arguments_closing_paren` |
| Settings UI | Align closing parenthesis in attribute |
| Values | `false` · `true` |

**Before** (`false`, default)

```csharp
[TestCase("Tyrannosaurus",      "Rex")]
[TestCase("Velociraptor",       "Raptor")]
[TestCase("Moros",              "Moros")]
[TestCase("Pachycephalosaurus", "Pachy")]
[TestFixture]
public void RegisterDinosaur(string name, string nickname)
{
}
```

**After** (`true`)

```csharp
[TestCase("Tyrannosaurus",      "Rex"   )]
[TestCase("Velociraptor",       "Raptor")]
[TestCase("Moros",              "Moros" )]
[TestCase("Pachycephalosaurus", "Pachy" )]
[TestFixture]
public void RegisterDinosaur(string name, string nickname)
{
}
```

### ALIGN_ATTRIBUTE_ARGUMENTS_FIRST

| Key | `ALIGN_ATTRIBUTE_ARGUMENTS_FIRST` |
|---|---|
| EditorConfig | `csharp_alignator_align_attribute_arguments_first` |
| Settings UI | Align first argument in attribute |
| Values | `do_not_change` · `space_after_parenthese` · `space_before_parenthese` |

**Before** (`do_not_change`, default)

```csharp
[TyrannosaurusTestCase("Tyrannosaurus", "Rex")]
[RaptorTest("Velociraptor", "Raptor")]
[Test("Moros", "Moros")]
[PachycephalosaurusTestCase("Pachycephalosaurus", "Pachy")]
[TestFixture]
public void RegisterDinosaur(string name, string nickname)
{
}
```

**After** (`space_after_parenthese`)

```csharp
[TyrannosaurusTestCase(     "Tyrannosaurus", "Rex")]
[RaptorTest(                "Velociraptor", "Raptor")]
[Test(                      "Moros", "Moros")]
[PachycephalosaurusTestCase("Pachycephalosaurus", "Pachy")]
[TestFixture]
public void RegisterDinosaur(string name, string nickname)
{
}
```

**After** (`space_before_parenthese`)

```csharp
[TyrannosaurusTestCase     ("Tyrannosaurus", "Rex")]
[RaptorTest                ("Velociraptor", "Raptor")]
[Test                      ("Moros", "Moros")]
[PachycephalosaurusTestCase("Pachycephalosaurus", "Pachy")]
[TestFixture]
public void RegisterDinosaur(string name, string nickname)
{
}
```

### ALIGN_CONSTRUCTOR_ARGUMENTS

| Key | `ALIGN_CONSTRUCTOR_ARGUMENTS` |
|---|---|
| EditorConfig | `csharp_alignator_align_constructor_arguments` |
| Settings UI | Align arguments in constructor |
| Values | `do_not_change` · `space_after_comma` · `space_before_comma` |

**Before** (`do_not_change`, default)

```csharp
static void DefinedType()
{
  var sortIndex = 1;

  var tRex = new Tyrannosaurus("T-Rex", "Carnivore", 8000, true, Diet.Carnivore, "Jurassic Park");
  var moros = new Moros("Moros", "Carnivore", 70, true, Diet.Carnivore, null);
  var raptor = new Velociraptor("Raptor", "Carnivore", 150, true, Diet.Carnivore, "Jurassic Park 2 - The Lost World") { Height = 2 };
  var trike = new Triceratops("Triceratops", "Herbi", 9000, false, Diet.Herbi) { Height = 3 };
  var ankylo = new Brachiosaurus("Ankylo", "Herbi", 6000, false, 250) { Description = "Armored" };
  var brachio = new Tyrannosaurus("Brachio", "Herbi", 30000, false) { Description = "Long neck" };
  var galli = new Velociraptor("Gallimimus", "Omnivore", 200, true, 4444);
  var spino = new Triceratops("Spino", "Carnivore", 7000, true, Diet.Carnivore, null);
  var diloph = new Brachiosaurus("Dilophosaurus", "Carnivore", 500, true, Diet.Carnivore, null);
}

static void TargetType()
{
  var sortIndex = 1;

  Tyrannosaurus tRex = new("T-Rex", "Carnivore", 8000, true, Diet.Carnivore, "Jurassic Park");
  Moros moros = new("Moros", "Carnivore", 70, true, Diet.Carnivore, null);
  Velociraptor raptor = new("Raptor", "Carnivore", 150, true, Diet.Carnivore, "Jurassic Park 2 - The Lost World") { Height = 2 };
  Triceratops trike = new("Triceratops", "Herbi", 9000, false, Diet.Herbi) { Height = 3 };
  Brachiosaurus ankylo = new("Ankylo", "Herbi", 6000, false, 250) { Description = "Armored" };
  Tyrannosaurus brachio = new("Brachio", "Herbi", 30000, false) { Description = "Long neck" };
  Velociraptor galli = new("Gallimimus", "Omnivore", 200, true, 4444);
  Triceratops spino = new("Spino", "Carnivore", 7000, true, Diet.Carnivore, null);
  Brachiosaurus diloph = new("Dilophosaurus", "Carnivore", 500, true, Diet.Carnivore, null);
}
```

**After** (`space_after_comma`)

```csharp
static void DefinedType()
{
  var sortIndex = 1;

  var tRex = new Tyrannosaurus("T-Rex",           "Carnivore", 8000,  true,  Diet.Carnivore, "Jurassic Park");
  var moros = new Moros("Moros",                  "Carnivore", 70,    true,  Diet.Carnivore, null);
  var raptor = new Velociraptor("Raptor",         "Carnivore", 150,   true,  Diet.Carnivore, "Jurassic Park 2 - The Lost World") { Height = 2 };
  var trike = new Triceratops("Triceratops",      "Herbi",     9000,  false, Diet.Herbi) { Height = 3 };
  var ankylo = new Brachiosaurus("Ankylo",        "Herbi",     6000,  false, 250) { Description = "Armored" };
  var brachio = new Tyrannosaurus("Brachio",      "Herbi",     30000, false) { Description = "Long neck" };
  var galli = new Velociraptor("Gallimimus",      "Omnivore",  200,   true, 4444);
  var spino = new Triceratops("Spino",            "Carnivore", 7000,  true, Diet.Carnivore, null);
  var diloph = new Brachiosaurus("Dilophosaurus", "Carnivore", 500,   true, Diet.Carnivore, null);
}

static void TargetType()
{
  var sortIndex = 1;

  Tyrannosaurus tRex = new("T-Rex",           "Carnivore", 8000,  true,  Diet.Carnivore, "Jurassic Park");
  Moros moros = new("Moros",                  "Carnivore", 70,    true,  Diet.Carnivore, null);
  Velociraptor raptor = new("Raptor",         "Carnivore", 150,   true,  Diet.Carnivore, "Jurassic Park 2 - The Lost World") { Height = 2 };
  Triceratops trike = new("Triceratops",      "Herbi",     9000,  false, Diet.Herbi) { Height = 3 };
  Brachiosaurus ankylo = new("Ankylo",        "Herbi",     6000,  false, 250) { Description = "Armored" };
  Tyrannosaurus brachio = new("Brachio",      "Herbi",     30000, false) { Description = "Long neck" };
  Velociraptor galli = new("Gallimimus",      "Omnivore",  200,   true, 4444);
  Triceratops spino = new("Spino",            "Carnivore", 7000,  true, Diet.Carnivore, null);
  Brachiosaurus diloph = new("Dilophosaurus", "Carnivore", 500,   true, Diet.Carnivore, null);
}
```

**After** (`space_before_comma`)

```csharp
static void DefinedType()
{
  var sortIndex = 1;

  var tRex = new Tyrannosaurus("T-Rex"          , "Carnivore", 8000 , true , Diet.Carnivore, "Jurassic Park");
  var moros = new Moros("Moros"                 , "Carnivore", 70   , true , Diet.Carnivore, null);
  var raptor = new Velociraptor("Raptor"        , "Carnivore", 150  , true , Diet.Carnivore, "Jurassic Park 2 - The Lost World") { Height = 2 };
  var trike = new Triceratops("Triceratops"     , "Herbi"    , 9000 , false, Diet.Herbi) { Height = 3 };
  var ankylo = new Brachiosaurus("Ankylo"       , "Herbi"    , 6000 , false, 250) { Description = "Armored" };
  var brachio = new Tyrannosaurus("Brachio"     , "Herbi"    , 30000, false) { Description = "Long neck" };
  var galli = new Velociraptor("Gallimimus"     , "Omnivore" , 200  , true, 4444);
  var spino = new Triceratops("Spino"           , "Carnivore", 7000 , true, Diet.Carnivore, null);
  var diloph = new Brachiosaurus("Dilophosaurus", "Carnivore", 500  , true, Diet.Carnivore, null);
}

static void TargetType()
{
  var sortIndex = 1;

  Tyrannosaurus tRex = new("T-Rex"          , "Carnivore", 8000 , true , Diet.Carnivore, "Jurassic Park");
  Moros moros = new("Moros"                 , "Carnivore", 70   , true , Diet.Carnivore, null);
  Velociraptor raptor = new("Raptor"        , "Carnivore", 150  , true , Diet.Carnivore, "Jurassic Park 2 - The Lost World") { Height = 2 };
  Triceratops trike = new("Triceratops"     , "Herbi"    , 9000 , false, Diet.Herbi) { Height = 3 };
  Brachiosaurus ankylo = new("Ankylo"       , "Herbi"    , 6000 , false, 250) { Description = "Armored" };
  Tyrannosaurus brachio = new("Brachio"     , "Herbi"    , 30000, false) { Description = "Long neck" };
  Velociraptor galli = new("Gallimimus"     , "Omnivore" , 200  , true, 4444);
  Triceratops spino = new("Spino"           , "Carnivore", 7000 , true, Diet.Carnivore, null);
  Brachiosaurus diloph = new("Dilophosaurus", "Carnivore", 500  , true, Diet.Carnivore, null);
}
```

### ALIGN_CONSTRUCTOR_ARGUMENTS_FIRST

| Key | `ALIGN_CONSTRUCTOR_ARGUMENTS_FIRST` |
|---|---|
| EditorConfig | `csharp_alignator_align_constructor_arguments_first` |
| Settings UI | Align first argument in constructor |
| Values | `do_not_change` · `space_after_parenthese` · `space_before_parenthese` |

**Before** (`do_not_change`, default)

```csharp
static void DefinedType()
{
  var tRex = new Tyrannosaurus("T-Rex", "Carnivore", 8000, true, Diet.Carnivore, "Jurassic Park");
  var moros = new Moros("Moros", "Carnivore", 70, true, Diet.Carnivore, null);
  var raptor = new Velociraptor("Raptor", "Carnivore", 150, true, Diet.Carnivore, "Jurassic Park 2 - The Lost World") { Height = 2 };
  var trike = new Triceratops("Triceratops", "Herbi", 9000, false, Diet.Herbi, null) { Height = 3 };
  var diloph = new Brachiosaurus("Dilophosaurus", "Carnivore", 500, true, Diet.Carnivore, null);
}
```

**After** (`space_after_parenthese`)

```csharp
static void DefinedType()
{
  var tRex = new Tyrannosaurus(  "T-Rex", "Carnivore", 8000, true, Diet.Carnivore, "Jurassic Park");
  var moros = new Moros(         "Moros", "Carnivore", 70, true, Diet.Carnivore, null);
  var raptor = new Velociraptor( "Raptor", "Carnivore", 150, true, Diet.Carnivore, "Jurassic Park 2 - The Lost World") { Height = 2 };
  var trike = new Triceratops(   "Triceratops", "Herbi", 9000, false, Diet.Herbi, null) { Height = 3 };
  var diloph = new Brachiosaurus("Dilophosaurus", "Carnivore", 500, true, Diet.Carnivore, null);
}
```

**After** (`space_before_parenthese`)

```csharp
static void DefinedType()
{
  var tRex = new Tyrannosaurus  ("T-Rex", "Carnivore", 8000, true, Diet.Carnivore, "Jurassic Park");
  var moros = new Moros         ("Moros", "Carnivore", 70, true, Diet.Carnivore, null);
  var raptor = new Velociraptor ("Raptor", "Carnivore", 150, true, Diet.Carnivore, "Jurassic Park 2 - The Lost World") { Height = 2 };
  var trike = new Triceratops   ("Triceratops", "Herbi", 9000, false, Diet.Herbi, null) { Height = 3 };
  var diloph = new Brachiosaurus("Dilophosaurus", "Carnivore", 500, true, Diet.Carnivore, null);
}
```

### ALIGN_FUNCTION_ARGUMENTS

| Key | `ALIGN_FUNCTION_ARGUMENTS` |
|---|---|
| EditorConfig | `csharp_alignator_align_function_arguments` |
| Settings UI | Align argument in function |
| Values | `do_not_change` · `space_after_comma` · `space_before_comma` |

**Before** (`do_not_change`, default)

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

**After** (`space_before_comma`)

```csharp
static void CallFunctions()
{
  Caller.FeedDinosaurs("T-Rex"     , "Raptor"       , "Moros"        , "Triceratops");
  Caller.FeedDinosaurs("Ankylo"    , "Tyrannosaurus", "Indominus rex", "Brachio");
  Caller.TrackPack("Gallimimus"    , "Indor"        , "Carno"        , "Spino");
  Caller.FeedDinosaurs("Veloci"    , "Baryo"        , "Moso"         , "Dilophosaurus");
  Caller.CountHerdInPaddock("T-Rex", "Raptor"       , "Moros"        , "Triceratops");
  Caller.FeedDinosaurs("Ankylo"    , "Tyrannosaurus", "Indominus rex", "Brachio");
  Caller.Scan("Gallimimus"         , "Indor"        , "Carno"        , "Spino");
  Caller.FeedDinosaurs("Veloci"    , "Baryo"        , "Moso"         , "Dilophosaurus");
}
```

### ALIGN_FUNCTION_ARGUMENTS_CLOSING_PAREN

| Key | `ALIGN_FUNCTION_ARGUMENTS_CLOSING_PAREN` |
|---|---|
| EditorConfig | `csharp_alignator_align_function_arguments_closing_paren` |
| Settings UI | Align closing parenthesis in function |
| Values | `false` · `true` |

**Before** (`false`, default)

```csharp
static void CallFunctions()
{
  Caller.FeedDinosaurs("T-Rex", "Raptor", "Moros", "Triceratops");
  Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor", "Carno", "Spino");
  Caller.FeedDinosaurs("Veloci", "Baryo", "Moso", "Dilophosaurus");
}
```

**After** (`true`)

```csharp
static void CallFunctions()
{
  Caller.FeedDinosaurs("T-Rex", "Raptor", "Moros", "Triceratops"              );
  Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor", "Carno", "Spino");
  Caller.FeedDinosaurs("Veloci", "Baryo", "Moso", "Dilophosaurus"             );
}
```

### ALIGN_FUNCTION_ARGUMENTS_FIRST

| Key | `ALIGN_FUNCTION_ARGUMENTS_FIRST` |
|---|---|
| EditorConfig | `csharp_alignator_align_function_arguments_first` |
| Settings UI | Align first argument in function |
| Values | `do_not_change` · `space_after_parenthese` · `space_before_parenthese` |

**Before** (`do_not_change`, default)

```csharp
static void CallFunctions()
{
  Caller.FeedDinosaurs("T-Rex", "Raptor", "Moros", "Triceratops");
  Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor", "Carno", "Spino");
  Caller.FeedDinosaurs("Veloci", "Baryo", "Moso", "Dilophosaurus");
}
```

**After** (`space_after_parenthese`)

```csharp
static void CallFunctions()
{
  Caller.FeedDinosaurs(                "T-Rex", "Raptor", "Moros", "Triceratops");
  Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor", "Carno", "Spino");
  Caller.FeedDinosaurs(                "Veloci", "Baryo", "Moso", "Dilophosaurus");
}
```

**After** (`space_before_parenthese`)

```csharp
static void CallFunctions()
{
  Caller.FeedDinosaurs                ("T-Rex", "Raptor", "Moros", "Triceratops");
  Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor", "Carno", "Spino");
  Caller.FeedDinosaurs                ("Veloci", "Baryo", "Moso", "Dilophosaurus");
}
```

## Collection and object initializers

### ALIGN_COLLECTION_INITIALIZER_CLOSING_BRACES

| Key | `ALIGN_COLLECTION_INITIALIZER_CLOSING_BRACES` |
|---|---|
| EditorConfig | `csharp_alignator_align_collection_initializer_closing_braces` |
| Settings UI | Align closing braces in collection initializer |
| Values | `false` · `true` |

**Before** (`false`, default)

```csharp
static void DinoFacts()
{
  Dictionary<string, string> indominusRexFacts = new()
  {
    { "Name", "Indominus Rex" },
    { "Diet", "Carnivore" },
    { "Period", "Cretaceous" },
    { "Weight", "8,000 kg" },
    { "Enclosure", "Paddock 11" },
    { "Genome", "T-Rex, Velociraptor, Cuttlefish, Tree Frog" },
  };
}
```

**After** (`true`)

```csharp
static void DinoFacts()
{
  Dictionary<string, string> indominusRexFacts = new()
  {
    { "Name", "Indominus Rex"                                },
    { "Diet", "Carnivore"                                    },
    { "Period", "Cretaceous"                                 },
    { "Weight", "8,000 kg"                                   },
    { "Enclosure", "Paddock 11"                              },
    { "Genome", "T-Rex, Velociraptor, Cuttlefish, Tree Frog" },
  };
}
```

### ALIGN_COLLECTION_INITIALIZER_KEY_VALUES

| Key | `ALIGN_COLLECTION_INITIALIZER_KEY_VALUES` |
|---|---|
| EditorConfig | `csharp_alignator_align_collection_initializer_key_values` |
| Settings UI | Align key-values in collection initializer |
| Values | `do_not_change` · `space_after_comma` · `space_before_comma` |

**Before** (`do_not_change`, default)

```csharp
static void DinoFacts()
{
  Dictionary<string, string> indominusRexFacts = new()
  {
    { "Name", "Indominus Rex" },
    { "Diet", "Carnivore" },
    { "Period", "Cretaceous" },
    { "Weight", "8,000 kg" },
    { "Enclosure", "Paddock 11" },
    { "Genome", "T-Rex, Velociraptor, Cuttlefish, Tree Frog" },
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

**After** (`space_before_comma`)

```csharp
static void DinoFacts()
{
  Dictionary<string, string> indominusRexFacts = new()
  {
    { "Name"     , "Indominus Rex" },
    { "Diet"     , "Carnivore" },
    { "Period"   , "Cretaceous" },
    { "Weight"   , "8,000 kg" },
    { "Enclosure", "Paddock 11" },
    { "Genome"   , "T-Rex, Velociraptor, Cuttlefish, Tree Frog" },
  };
}
```

### ALIGN_OBJECT_INITIALIZER_ASSIGNMENTS

| Key | `ALIGN_OBJECT_INITIALIZER_ASSIGNMENTS` |
|---|---|
| EditorConfig | `csharp_alignator_align_object_initializer_assignments` |
| Settings UI | Align assignments in object initializer |
| Values | `false` · `true` |

**Before** (`false`, default)

```csharp
static void Paddock()
{
  Tyrannosaurus[] paddock =
  [
    new Tyrannosaurus("T-Rex") { Height = 2, Description = "Alpha" },
    new Tyrannosaurus("Velociraptor") { Height = 1, Description = "Beta" },
    new Tyrannosaurus("Indominus Rex") { Height = 4, Description = "Hybrid" },
  ];
}
```

**After** (`true`)

```csharp
static void Paddock()
{
  Tyrannosaurus[] paddock =
  [
    new Tyrannosaurus("T-Rex") { Height         = 2, Description = "Alpha" },
    new Tyrannosaurus("Velociraptor") { Height  = 1, Description = "Beta" },
    new Tyrannosaurus("Indominus Rex") { Height = 4, Description = "Hybrid" },
  ];
}
```

### ALIGN_OBJECT_INITIALIZER_CLOSING_BRACES

| Key | `ALIGN_OBJECT_INITIALIZER_CLOSING_BRACES` |
|---|---|
| EditorConfig | `csharp_alignator_align_object_initializer_closing_braces` |
| Settings UI | Align closing braces in object initializer |
| Values | `false` · `true` |

**Before** (`false`, default)

```csharp
static void Paddock()
{
  Tyrannosaurus[] paddock =
  [
    new Tyrannosaurus("T-Rex") { Height = 2 },
    new Tyrannosaurus("Velociraptor") { Height = 1, Description = "Beta" },
    new Tyrannosaurus("Indominus Rex") { Height = 4, Description = "Hybrid" },
  ];
}
```

**After** (`true`)

```csharp
static void Paddock()
{
  Tyrannosaurus[] paddock =
  [
    new Tyrannosaurus("T-Rex") { Height = 2                                 },
    new Tyrannosaurus("Velociraptor") { Height = 1, Description = "Beta"    },
    new Tyrannosaurus("Indominus Rex") { Height = 4, Description = "Hybrid" },
  ];
}
```

### ALIGN_OBJECT_INITIALIZER_OPENING_BRACES

| Key | `ALIGN_OBJECT_INITIALIZER_OPENING_BRACES` |
|---|---|
| EditorConfig | `csharp_alignator_align_object_initializer_opening_braces` |
| Settings UI | Align opening braces in object initializer |
| Values | `do_not_change` · `space_after_brace` · `space_before_brace` |

**Before** (`do_not_change`, default)

```csharp
static void Paddock()
{
  Tyrannosaurus[] paddock =
  [
    new Tyrannosaurus("T-Rex") { Height = 2, Description = "Alpha" },
    new Tyrannosaurus("Velociraptor") { Height = 1, Description = "Beta" },
    new Tyrannosaurus("Indominus Rex") { Height = 4, Description = "Hybrid" },
  ];
}
```

**After** (`space_after_brace`)

```csharp
static void Paddock()
{
  Tyrannosaurus[] paddock =
  [
    new Tyrannosaurus("T-Rex") {         Height = 2, Description = "Alpha" },
    new Tyrannosaurus("Velociraptor") {  Height = 1, Description = "Beta" },
    new Tyrannosaurus("Indominus Rex") { Height = 4, Description = "Hybrid" },
  ];
}
```

**After** (`space_before_brace`)

```csharp
static void Paddock()
{
  Tyrannosaurus[] paddock =
  [
    new Tyrannosaurus("T-Rex")         { Height = 2, Description = "Alpha" },
    new Tyrannosaurus("Velociraptor")  { Height = 1, Description = "Beta" },
    new Tyrannosaurus("Indominus Rex") { Height = 4, Description = "Hybrid" },
  ];
}
```

### ALIGN_OBJECT_INITIALIZER_OPENING_BRACES_DECLARED

| Key | `ALIGN_OBJECT_INITIALIZER_OPENING_BRACES_DECLARED` |
|---|---|
| EditorConfig | `csharp_alignator_align_object_initializer_opening_braces_declared` |
| Settings UI | Align opening braces in declared object initializers |
| Values | `false` · `true` |

**Before** (`false`, default)

```csharp
static void Paddock()
{
  Velociraptor raptor = new("Raptor", "Carnivore", 150, true, Diet.Carnivore, "Jurassic Park") { Height = 2 };
  Triceratops trike = new("Triceratops", "Herbi", 9000, false, Diet.Herbi, null) { Height = 3 };
}

class Paddock
{
  private Velociraptor _raptor = new Velociraptor("Raptor", "Carnivore", 150) { Height = 2 };
  private Triceratops _trike = new Triceratops("Triceratops", "Herbi", 9000) { Height = 3 };
  public Tyrannosaurus TRex { get; } = new Tyrannosaurus("T-Rex", "Carnivore", 8000) { Height = 5 };
}
```

**After** (`true`)

```csharp
static void Paddock()
{
  Velociraptor raptor = new("Raptor", "Carnivore", 150, true, Diet.Carnivore, "Jurassic Park") { Height = 2 };
  Triceratops trike = new("Triceratops", "Herbi", 9000, false, Diet.Herbi, null)               { Height = 3 };
}

class Paddock
{
  private Velociraptor _raptor = new Velociraptor("Raptor", "Carnivore", 150)        { Height = 2 };
  private Triceratops _trike = new Triceratops("Triceratops", "Herbi", 9000)         { Height = 3 };
  public Tyrannosaurus TRex { get; } = new Tyrannosaurus("T-Rex", "Carnivore", 8000) { Height = 5 };
}
```

## Member declarations

### ALIGN_PROPERTIES_WITH_ATTRIBUTES

| Key | `ALIGN_PROPERTIES_WITH_ATTRIBUTES` |
|---|---|
| EditorConfig | `csharp_alignator_align_properties_with_attributes` |
| Settings UI | Align properties with attributes |
| Values | `false` · `true` |

**Before** (`false`, default)

```csharp
internal class Paddock
{
  public string Name { get; set; }
  [DinoIgnore] public int Number { get; set; }
  public int Capacity { get; set; }
  [DinoIgnore] public string Diet { get; set; }
}
```

**After** (`true`)

```csharp
internal class Paddock
{
               public string Name { get; set; }
  [DinoIgnore] public int Number { get; set; }
               public int Capacity { get; set; }
  [DinoIgnore] public string Diet { get; set; }
}
```

### ALIGN_WITH_EXPRESSION_ASSIGNMENTS

| Key | `ALIGN_WITH_EXPRESSION_ASSIGNMENTS` |
|---|---|
| EditorConfig | `csharp_alignator_align_with_expression_assignments` |
| Settings UI | Align assignments in with expression |
| Values | `false` · `true` |

**Before** (`false`, default)

```csharp
static void IndominusRex()
{
  DinosaurRecord indominusRex = GetDinosaurRecord(ParkSettings.Instance)
    with
    {
      Name = "Indominus Rex",
      Diet = "Carnivore",
      PaddockNumber = 11,
      DangerLevel = DangerLevel.Extreme,
      ThermalCamouflageEnabled = true,
    };
}
```

**After** (`true`)

```csharp
static void IndominusRex()
{
  DinosaurRecord indominusRex = GetDinosaurRecord(ParkSettings.Instance)
    with
    {
      Name                     = "Indominus Rex",
      Diet                     = "Carnivore",
      PaddockNumber            = 11,
      DangerLevel              = DangerLevel.Extreme,
      ThermalCamouflageEnabled = true,
    };
}
```

## Showcase (with @formatter directives)

The README showcase as one block, each scenario labeled with its settings as `// @formatter:`
comment lines. Only the built-in `int_align_invocations` switch is a real `@formatter:` tag -
the `csharp_alignator_*` keys are set via the settings or .editorconfig. The code shown is the
gold (after) content of the `README_SHOWCASE_*` pairs, verified by the ShowcaseFormattingTest
gold comparisons.

```csharp
// Default Rider/ReSharper
// @formatter:int_align_invocations true
Caller.FeedDinosaurs("T-Rex", "Raptor", "Moros", "Triceratops");
Caller.CountHerdInPaddock("Gallimimus", "Indor", "Carno", "Spino");
Caller.FeedDinosaurs("Ankylo", "Tyrannosaurus", "Indominus rex", "Brachio");

// AlignPosition = SpaceBeforeComma
// @formatter:csharp_alignator_align_function_arguments space_before_comma
Caller.FeedDinosaurs("T-Rex"          , "Raptor"       , "Moros"        , "Triceratops");
Caller.CountHerdInPaddock("Gallimimus", "Indor"        , "Carno"        , "Spino");
Caller.FeedDinosaurs("Ankylo"         , "Tyrannosaurus", "Indominus rex", "Brachio");
// @formatter:csharp_alignator_align_function_arguments restore

// FirstArgumentPosition = SpaceBeforeParenthese
// @formatter:csharp_alignator_align_function_arguments_first space_before_parenthese
Caller.FeedDinosaurs                ("T-Rex", "Raptor", "Moros", "Triceratops");
Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor", "Carno", "Spino");
Caller.FeedDinosaurs                ("Veloci", "Baryo", "Moso", "Dilophosaurus");
// @formatter:csharp_alignator_align_function_arguments_first restore

// FirstArgumentPosition = SpaceAfterParenthese
// @formatter:csharp_alignator_align_function_arguments_first space_after_parenthese
Caller.FeedDinosaurs(                "T-Rex", "Raptor", "Moros", "Triceratops");
Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor", "Carno", "Spino");
Caller.FeedDinosaurs(                "Veloci", "Baryo", "Moso", "Dilophosaurus");
// @formatter:csharp_alignator_align_function_arguments_first restore

// FirstArgumentPosition = SpaceAfterParenthese + AlignPosition = SpaceBeforeComma
// @formatter:csharp_alignator_align_function_arguments space_before_comma
// @formatter:csharp_alignator_align_function_arguments_first space_after_parenthese
Caller.FeedDinosaurs(                "T-Rex"     , "Raptor", "Moros", "Triceratops");
Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor" , "Carno", "Spino");
Caller.FeedDinosaurs(                "Veloci"    , "Baryo" , "Moso" , "Dilophosaurus");
// @formatter:csharp_alignator_align_function_arguments_first restore
// @formatter:csharp_alignator_align_function_arguments restore

// @formatter:int_align_invocations restore
```
