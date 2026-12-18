# Alignator Examples

This page lists every Alignator setting.  
For each value of a setting (`true` / `false`,`do_not_change`, `space_before_comma`, ...)
there is one example showing the formatted result you can expect from it.

The settings table (settings-store key, .editorconfig key, type, default, UI text) and
ready-to-paste .editorconfig blocks live in [Settings.md](Settings.md).

> [!IMPORTANT]
> Every Alignator setting requires that the built-in ReSharper switch `int_align_invocations` is set to `true`.

<!--
  Generated file - do not edit by hand. The examples are the embedded resources
  TBN.Alignator.Examples.<KEY>.cs (shared before) / <KEY>.<value>.cs.gold (per-value after)
  of the Alignator assembly - the single source of truth shared by the settings page,
  the tests and this document.
  Regenerate with ALIGNATOR_REGENERATE_EXAMPLES_MD=1:
  dotnet test src/dotnet/Alignator.Tests/Alignator.Tests.csproj --filter "FullyQualifiedName~ExamplesMdTest"
-->

## Rider/ReSharper

## Invocations of the same method

> Rider/ReSharper default setting

#### Property names:

`[resharper_]int_align_invocations`

#### Possible values:

`false` | `true`

#### Examples:

`false` (default)

```csharp
class DinosaurTests
{
  [TestCase("T-Rex", 8000)]
  [TestCase("Velociraptor", 150)]
  [TestCase(DangerLevel.Extreme, 4)]
  public void RegisterDinosaur(object name, int weight)
  {
    Caller.FeedDinosaurs("T-Rex", 8000);
    Caller.FeedDinosaurs("Velociraptor", 150);
    Caller.FeedDinosaurs(DangerLevel.Extreme, 4);
  }
}
```

`true`

```csharp
class DinosaurTests
{
  [TestCase("T-Rex",             8000)]
  [TestCase("Velociraptor",      150)]
  [TestCase(DangerLevel.Extreme, 4)]
  public void RegisterDinosaur(object name, int weight)
  {
    Caller.FeedDinosaurs("T-Rex",             8000);
    Caller.FeedDinosaurs("Velociraptor",      150);
    Caller.FeedDinosaurs(DangerLevel.Extreme, 4);
  }
}
```

## Call-site argument lists

### Align argument names

#### Property names:

`[resharper_]csharp_alignator_align_arguments_named`

#### Possible values:

`false` | `true`

#### Examples:

`false` (default)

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

`true`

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

### Align arguments in attribute

#### Property names:

`[resharper_]csharp_alignator_align_attribute_arguments`

#### Possible values:

`do_not_change` | `space_after_comma` | `space_before_comma`

#### Examples:

`do_not_change` (default)

```csharp
[TyrannosaurusTestCase("Tyrannosaurus", "Rex")]
[RaptorTest("Velociraptor", "Raptor")]
[TestCase("Moros", "Moros")]
[PachycephalosaurusTestCase("Pachycephalosaurus", "Pachy")]
[TestFixture]
public void RegisterDinosaur(string name, string nickname)
{
}
```

`space_after_comma`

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

`space_before_comma`

```csharp
[TyrannosaurusTestCase("Tyrannosaurus"          , "Rex")]
[RaptorTest("Velociraptor"                      , "Raptor")]
[TestCase("Moros"                               , "Moros")]
[PachycephalosaurusTestCase("Pachycephalosaurus", "Pachy")]
[TestFixture]
public void RegisterDinosaur(string name, string nickname)
{
}
```

### Align closing parenthesis in attribute

#### Property names:

`[resharper_]csharp_alignator_align_attribute_arguments_closing_paren`

#### Possible values:

`false` | `true`

#### Examples:

`false` (default)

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

`true`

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

### Align first argument in attribute

#### Property names:

`[resharper_]csharp_alignator_align_attribute_arguments_first`

#### Possible values:

`do_not_change` | `space_after_parenthese` | `space_before_parenthese`

#### Examples:

`do_not_change` (default)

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

`space_after_parenthese`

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

`space_before_parenthese`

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

### Align arguments in constructor

#### Property names:

`[resharper_]csharp_alignator_align_constructor_arguments`

#### Possible values:

`do_not_change` | `space_after_comma` | `space_before_comma`

> [!NOTE]
> Unlike the built-in ReSharper `int_align_invocations` option, Alignator also aligns arguments across *different* classes.

> [!NOTE]
> To also align the first argument (the gap around the opening parenthesis),
> see [Align first argument in constructor](#align-first-argument-in-constructor).

#### Examples:

`do_not_change` (default)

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

`space_after_comma`

```csharp
static void DefinedType()
{
  var sortIndex = 1;

  var tRex = new Tyrannosaurus("T-Rex",  "Carnivore", 8000, true,  Diet.Carnivore, "Jurassic Park");
  var blue = new Tyrannosaurus("Blue",   "Carnivore", 150,  true,  Diet.Carnivore, "Jurassic World");
  var echo = new Tyrannosaurus("Echo",   "Carnivore", 120,  true,  Diet.Carnivore, null);
  var moros = new Moros("Moros",          "Carnivore", 70,   true,  Diet.Carnivore, null);
  var raptor = new Velociraptor("Raptor",  "Carnivore", 150,  true,  Diet.Carnivore, "Jurassic Park 2 - The Lost World") { Height = 2 };
  var trike = new Triceratops("Trike",     "Herbi",     9000, false, Diet.Herbi,     null) { Height = 3 };
  var ankylo = new Brachiosaurus("Ankylo", "Herbi",    6000, false, 250,            null) { Description = "Armored" };
}

static void TargetType()
{
  var sortIndex = 1;

  Tyrannosaurus tRex = new("T-Rex",  "Carnivore", 8000, true,  Diet.Carnivore, "Jurassic Park");
  Tyrannosaurus blue = new("Blue",  "Carnivore", 150,  true,  Diet.Carnivore, "Jurassic World");
  Tyrannosaurus echo = new("Echo",  "Carnivore", 120,  true,  Diet.Carnivore, null);
  Moros moros = new("Moros",        "Carnivore", 70,   true,  Diet.Carnivore, null);
  Velociraptor raptor = new("Raptor", "Carnivore", 150, true,  Diet.Carnivore, "Jurassic Park 2 - The Lost World") { Height = 2 };
  Triceratops trike = new("Trike",   "Herbi",     9000, false, Diet.Herbi,     null) { Height = 3 };
  Brachiosaurus ankylo = new("Ankylo", "Herbi",   6000, false, 250,           null) { Description = "Armored" };
}
```

`space_before_comma`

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

### Align first argument in constructor

#### Property names:

`[resharper_]csharp_alignator_align_constructor_arguments_first`

#### Possible values:

`do_not_change` | `space_after_parenthese` | `space_before_parenthese`

#### Examples:

`do_not_change` (default)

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

`space_after_parenthese`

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

`space_before_parenthese`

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

#### Combined:

```
csharp_alignator_align_constructor_arguments       = space_after_comma
csharp_alignator_align_constructor_arguments_first = space_after_parenthese
```

```csharp
static void DefinedType()
{
  var tRex = new Tyrannosaurus( "T-Rex",         "Carnivore", 8000, true, Diet.Carnivore, "Jurassic Park");
  var moros = new Moros(         "Moros",         "Carnivore", 70,   true, Diet.Carnivore, null);
  var raptor = new Velociraptor( "Raptor",        "Carnivore", 150,  true, Diet.Carnivore, "Jurassic Park 2 - The Lost World") { Height = 2 };
  var diloph = new Brachiosaurus( "Dilophosaurus", "Carnivore", 500, true, Diet.Carnivore, null);
}

static void TargetType()
{
  Tyrannosaurus tRex = new( "T-Rex",         "Carnivore", 8000, true, Diet.Carnivore, "Jurassic Park");
  Moros moros = new(         "Moros",         "Carnivore", 70,   true, Diet.Carnivore, null);
  Velociraptor raptor = new( "Raptor",        "Carnivore", 150,  true, Diet.Carnivore, "Jurassic Park 2 - The Lost World") { Height = 2 };
  Brachiosaurus diloph = new( "Dilophosaurus", "Carnivore", 500, true, Diet.Carnivore, null);
}
```

### Align argument in function

#### Property names:

`[resharper_]csharp_alignator_align_function_arguments`

#### Possible values:

`do_not_change` | `space_after_comma` | `space_before_comma`

> [!NOTE]
> Unlike the built-in ReSharper `int_align_invocations` option, Alignator also aligns across *different* methods.

> [!NOTE]
> To also align the first argument (the gap around the opening parenthesis),
> see [Align first argument in function](#align-first-argument-in-function).

#### Examples:

`do_not_change` (default)

```csharp
static void CallFunctions()
{
  Caller.FeedDinosaurs("T-Rex",  "Raptor",        "Moros",         "Triceratops");
  Caller.FeedDinosaurs("Ankylo", "Tyrannosaurus", "Indominus rex", "Brachio");
  Caller.FeedDinosaurs("Ankylo", "Tyrannosaurus", "Indominus rex", "Brachio");
  Caller.TrackPack("Gallimimus", "Indor", "Carno", "Spino");
  Caller.FeedDinosaurs("Veloci", "Baryo", "Moso", "Dilophosaurus");
  Caller.CountHerdInPaddock("T-Rex", "Raptor", "Moros", "Triceratops");
  Caller.FeedDinosaurs("Ankylo", "Tyrannosaurus", "Indominus rex", "Brachio");
  Caller.Scan("Gallimimus", "Indor", "Carno", "Spino");
  Caller.FeedDinosaurs("Veloci", "Baryo", "Moso", "Dilophosaurus");
}
```

`space_after_comma`

```csharp
static void CallFunctions()
{
  Caller.FeedDinosaurs("T-Rex",      "Raptor",        "Moros",         "Triceratops");
  Caller.FeedDinosaurs("Ankylo",     "Tyrannosaurus", "Indominus rex", "Brachio");
  Caller.FeedDinosaurs("Ankylo",     "Tyrannosaurus", "Indominus rex", "Brachio");
  Caller.TrackPack("Gallimimus",     "Indor",         "Carno",         "Spino");
  Caller.FeedDinosaurs("Veloci",     "Baryo",         "Moso",          "Dilophosaurus");
  Caller.CountHerdInPaddock("T-Rex", "Raptor",        "Moros",         "Triceratops");
  Caller.FeedDinosaurs("Ankylo",     "Tyrannosaurus", "Indominus rex", "Brachio");
  Caller.Scan("Gallimimus",          "Indor",         "Carno",         "Spino");
  Caller.FeedDinosaurs("Veloci",     "Baryo",         "Moso",          "Dilophosaurus");
}
```

`space_before_comma`

```csharp
static void CallFunctions()
{
  Caller.FeedDinosaurs("T-Rex"     , "Raptor"       , "Moros"        , "Triceratops");
  Caller.FeedDinosaurs("Ankylo"    , "Tyrannosaurus", "Indominus rex", "Brachio");
  Caller.FeedDinosaurs("Ankylo"    , "Tyrannosaurus", "Indominus rex", "Brachio");
  Caller.TrackPack("Gallimimus"    , "Indor"        , "Carno"        , "Spino");
  Caller.FeedDinosaurs("Veloci"    , "Baryo"        , "Moso"         , "Dilophosaurus");
  Caller.CountHerdInPaddock("T-Rex", "Raptor"       , "Moros"        , "Triceratops");
  Caller.FeedDinosaurs("Ankylo"    , "Tyrannosaurus", "Indominus rex", "Brachio");
  Caller.Scan("Gallimimus"         , "Indor"        , "Carno"        , "Spino");
  Caller.FeedDinosaurs("Veloci"    , "Baryo"        , "Moso"         , "Dilophosaurus");
}
```

### Align first argument in function

#### Property names:

`[resharper_]csharp_alignator_align_function_arguments_first`

#### Possible values:

`do_not_change` | `space_after_parenthese` | `space_before_parenthese`

#### Examples:

`do_not_change` (default)

```csharp
static void CallFunctions()
{
  Caller.FeedDinosaurs("T-Rex", "Raptor", "Moros", "Triceratops");
  Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor", "Carno", "Spino");
  Caller.FeedDinosaurs("Veloci", "Baryo", "Moso", "Dilophosaurus");
}
```

`space_after_parenthese`

```csharp
static void CallFunctions()
{
  Caller.FeedDinosaurs(                "T-Rex", "Raptor", "Moros", "Triceratops");
  Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor", "Carno", "Spino");
  Caller.FeedDinosaurs(                "Veloci", "Baryo", "Moso", "Dilophosaurus");
}
```

`space_before_parenthese`

```csharp
static void CallFunctions()
{
  Caller.FeedDinosaurs                ("T-Rex", "Raptor", "Moros", "Triceratops");
  Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor", "Carno", "Spino");
  Caller.FeedDinosaurs                ("Veloci", "Baryo", "Moso", "Dilophosaurus");
}
```

#### Combined:

```
csharp_alignator_align_function_arguments       = space_after_comma
csharp_alignator_align_function_arguments_first = space_after_parenthese
```

```csharp
static void CallFunctions()
{
  Caller.FeedDinosaurs(                "T-Rex",      "Raptor", "Moros", "Triceratops");
  Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor",  "Carno", "Spino");
  Caller.FeedDinosaurs(                "Veloci",     "Baryo",  "Moso",  "Dilophosaurus");
}
```

### Align closing parenthesis in function

#### Property names:

`[resharper_]csharp_alignator_align_function_arguments_closing_paren`

#### Possible values:

`false` | `true`

#### Examples:

`false` (default)

```csharp
static void CallFunctions()
{
  Caller.FeedDinosaurs("T-Rex", "Raptor", "Moros", "Triceratops");
  Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor", "Carno", "Spino");
  Caller.FeedDinosaurs("Veloci", "Baryo", "Moso", "Dilophosaurus");
}
```

`true`

```csharp
static void CallFunctions()
{
  Caller.FeedDinosaurs("T-Rex", "Raptor", "Moros", "Triceratops"              );
  Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor", "Carno", "Spino");
  Caller.FeedDinosaurs("Veloci", "Baryo", "Moso", "Dilophosaurus"             );
}
```

## Collection and object initializers

### Align key-values in collection initializer

#### Property names:

`[resharper_]csharp_alignator_align_collection_initializer_key_values`

#### Possible values:

`do_not_change` | `space_after_comma` | `space_before_comma`

#### Examples:

`do_not_change` (default)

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

`space_after_comma`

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

`space_before_comma`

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

### Align closing braces in collection initializer

#### Property names:

`[resharper_]csharp_alignator_align_collection_initializer_closing_braces`

#### Possible values:

`false` | `true`

#### Examples:

`false` (default)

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

`true`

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

### Align assignments in object initializer

#### Property names:

`[resharper_]csharp_alignator_align_object_initializer_assignments`

#### Possible values:

`false` | `true`

#### Examples:

`false` (default)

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

`true`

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

### Align closing braces in object initializer

#### Property names:

`[resharper_]csharp_alignator_align_object_initializer_closing_braces`

#### Possible values:

`false` | `true`

#### Examples:

`false` (default)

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

`true`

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

#### Combined:

```
csharp_alignator_align_object_initializer_closing_braces = true
csharp_alignator_align_object_initializer_assignments    = true
```

```csharp
static void Paddock()
{
  Tyrannosaurus[] paddock =
  [
    new Tyrannosaurus("T-Rex") { Height      = 2, Description = "Alpha"         },
    new Tyrannosaurus("Velociraptor") { Height      = 1, Description = "Beta"    },
    new Tyrannosaurus("Indominus Rex") { Height      = 4, Description = "Hybrid" },
  ];
}
```

### Align opening braces in object initializer

#### Property names:

`[resharper_]csharp_alignator_align_object_initializer_opening_braces`

#### Possible values:

`do_not_change` | `space_after_brace` | `space_before_brace`

#### Examples:

`do_not_change` (default)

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

`space_after_brace`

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

`space_before_brace`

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

#### Combined:

```
csharp_alignator_align_object_initializer_opening_braces = space_after_brace
csharp_alignator_align_object_initializer_assignments    = true
csharp_alignator_align_object_initializer_closing_braces = true
```

```csharp
static void Paddock()
{
  Tyrannosaurus[] paddock =
  [
    new Tyrannosaurus("T-Rex")         {          Height      = 2, Description = "Alpha"  },
    new Tyrannosaurus("Velociraptor")  {          Height      = 1, Description = "Beta"   },
    new Tyrannosaurus("Indominus Rex") {          Height      = 4, Description = "Hybrid" },
  ];
}
```

### Align opening braces in declared object initializers

#### Property names:

`[resharper_]csharp_alignator_align_object_initializer_opening_braces_declared`

#### Possible values:

`false` | `true`

#### Examples:

`false` (default)

```csharp
static void Paddock()
{
  Velociraptor raptor = new("Raptor", "Carnivore", 150, true, Diet.Carnivore, "Jurassic Park") { Height = 2, Weight = 150 };
  Triceratops trike = new("Triceratops", "Herbi", 9000, false, Diet.Herbi, null) { Height = 3, Weight = 9000 };
}

class Paddock
{
  private Velociraptor _raptor = new Velociraptor("Raptor", "Carnivore", 150) { Height = 2, Weight = 150 };
  private Triceratops _trike = new Triceratops("Triceratops", "Herbi", 9000) { Height = 3, Weight = 9000 };
  public Tyrannosaurus TRex { get; } = new Tyrannosaurus("T-Rex", "Carnivore", 8000) { Height = 5, Weight = 8000 };
}
```

`true`

```csharp
static void Paddock()
{
  Velociraptor raptor = new("Raptor", "Carnivore", 150, true, Diet.Carnivore, "Jurassic Park") { Height = 2, Weight = 150 };
  Triceratops trike = new("Triceratops", "Herbi", 9000, false, Diet.Herbi, null)               { Height = 3, Weight = 9000 };
}

class Paddock
{
  private Velociraptor _raptor = new Velociraptor("Raptor", "Carnivore", 150)        { Height = 2, Weight = 150 };
  private Triceratops _trike = new Triceratops("Triceratops", "Herbi", 9000)         { Height = 3, Weight = 9000 };
  public Tyrannosaurus TRex { get; } = new Tyrannosaurus("T-Rex", "Carnivore", 8000) { Height = 5, Weight = 8000 };
}
```

## Member declarations

### Align properties with attributes

#### Property names:

`[resharper_]csharp_alignator_align_properties_with_attributes`

#### Possible values:

`false` | `true`

#### Examples:

`false` (default)

```csharp
internal class Paddock
{
  public string Name { get; set; }
  [DinoIgnore] public int Number { get; set; }
  public int Capacity { get; set; }
  [DinoIgnore] public string Diet { get; set; }
}
```

`true`

```csharp
internal class Paddock
{
               public string Name { get; set; }
  [DinoIgnore] public int Number { get; set; }
               public int Capacity { get; set; }
  [DinoIgnore] public string Diet { get; set; }
}
```

### Align assignments in with expression

#### Property names:

`[resharper_]csharp_alignator_align_with_expression_assignments`

#### Possible values:

`false` | `true`

#### Examples:

`false` (default)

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

`true`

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

// Alignator: space_after_comma, all settings on
// @formatter:int_align_invocations true
// @formatter:csharp_alignator_align_constructor_arguments space_after_comma
// @formatter:csharp_alignator_align_constructor_arguments_first space_after_parenthese
// @formatter:csharp_alignator_align_function_arguments space_after_comma
// @formatter:csharp_alignator_align_function_arguments_first space_after_parenthese
// @formatter:csharp_alignator_align_attribute_arguments space_after_comma
// @formatter:csharp_alignator_align_attribute_arguments_first space_after_parenthese
// @formatter:csharp_alignator_align_collection_initializer_key_values space_after_comma
// @formatter:csharp_alignator_align_arguments_named true
// @formatter:csharp_alignator_align_function_arguments_closing_paren true
// @formatter:csharp_alignator_align_attribute_arguments_closing_paren true
// @formatter:csharp_alignator_align_collection_initializer_closing_braces true
// @formatter:csharp_alignator_align_object_initializer_assignments true
// @formatter:csharp_alignator_align_object_initializer_closing_braces true
// @formatter:csharp_alignator_align_object_initializer_opening_braces space_after_brace
// @formatter:csharp_alignator_align_object_initializer_opening_braces_declared true
// @formatter:csharp_alignator_align_with_expression_assignments true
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
// @formatter:csharp_alignator_align_with_expression_assignments restore
// @formatter:csharp_alignator_align_object_initializer_opening_braces_declared restore
// @formatter:csharp_alignator_align_object_initializer_opening_braces restore
// @formatter:csharp_alignator_align_object_initializer_closing_braces restore
// @formatter:csharp_alignator_align_object_initializer_assignments restore
// @formatter:csharp_alignator_align_collection_initializer_closing_braces restore
// @formatter:csharp_alignator_align_attribute_arguments_closing_paren restore
// @formatter:csharp_alignator_align_function_arguments_closing_paren restore
// @formatter:csharp_alignator_align_arguments_named restore
// @formatter:csharp_alignator_align_collection_initializer_key_values restore
// @formatter:csharp_alignator_align_attribute_arguments_first restore
// @formatter:csharp_alignator_align_attribute_arguments restore
// @formatter:csharp_alignator_align_function_arguments_first restore
// @formatter:csharp_alignator_align_function_arguments restore
// @formatter:csharp_alignator_align_constructor_arguments_first restore
// @formatter:csharp_alignator_align_constructor_arguments restore
// @formatter:int_align_invocations restore

// Alignator: space_before_comma, all settings on
// @formatter:int_align_invocations true
// @formatter:csharp_alignator_align_constructor_arguments space_before_comma
// @formatter:csharp_alignator_align_constructor_arguments_first space_after_parenthese
// @formatter:csharp_alignator_align_function_arguments space_before_comma
// @formatter:csharp_alignator_align_function_arguments_first space_after_parenthese
// @formatter:csharp_alignator_align_attribute_arguments space_before_comma
// @formatter:csharp_alignator_align_attribute_arguments_first space_after_parenthese
// @formatter:csharp_alignator_align_collection_initializer_key_values space_before_comma
// @formatter:csharp_alignator_align_arguments_named true
// @formatter:csharp_alignator_align_function_arguments_closing_paren true
// @formatter:csharp_alignator_align_attribute_arguments_closing_paren true
// @formatter:csharp_alignator_align_collection_initializer_closing_braces true
// @formatter:csharp_alignator_align_object_initializer_assignments true
// @formatter:csharp_alignator_align_object_initializer_closing_braces true
// @formatter:csharp_alignator_align_object_initializer_opening_braces space_before_brace
// @formatter:csharp_alignator_align_object_initializer_opening_braces_declared true
// @formatter:csharp_alignator_align_with_expression_assignments true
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
// @formatter:csharp_alignator_align_with_expression_assignments restore
// @formatter:csharp_alignator_align_object_initializer_opening_braces_declared restore
// @formatter:csharp_alignator_align_object_initializer_opening_braces restore
// @formatter:csharp_alignator_align_object_initializer_closing_braces restore
// @formatter:csharp_alignator_align_object_initializer_assignments restore
// @formatter:csharp_alignator_align_collection_initializer_closing_braces restore
// @formatter:csharp_alignator_align_attribute_arguments_closing_paren restore
// @formatter:csharp_alignator_align_function_arguments_closing_paren restore
// @formatter:csharp_alignator_align_arguments_named restore
// @formatter:csharp_alignator_align_collection_initializer_key_values restore
// @formatter:csharp_alignator_align_attribute_arguments_first restore
// @formatter:csharp_alignator_align_attribute_arguments restore
// @formatter:csharp_alignator_align_function_arguments_first restore
// @formatter:csharp_alignator_align_function_arguments restore
// @formatter:csharp_alignator_align_constructor_arguments_first restore
// @formatter:csharp_alignator_align_constructor_arguments restore
// @formatter:int_align_invocations restore

// @formatter:int_align_invocations restore
```
