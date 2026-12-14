#nullable enable

using JetBrains.Application.Components;
using JetBrains.Application.Settings;
using JetBrains.Application.Settings.Calculated.Interface;
using JetBrains.Lifetimes;
using JetBrains.ReSharper.Feature.Services.OptionPages;
using JetBrains.ReSharper.Feature.Services.OptionPages.CodeStyle;
using JetBrains.ReSharper.Features.Altering.CodeFormatter.CSharp;
using JetBrains.ReSharper.Psi.CSharp.CodeStyle.FormatSettings;

namespace TBN.Alignator.Psi.CodeStyle.Formatting;

/// <summary>
///     The <c>Alignator align arguments</c> part of the Others code style page:
///     one entry per Alignator setting,
///     each shown with a live preview that is produced by running the actual formatter
///     over the sample code.
/// </summary>
[FormattingSettingsPresentationComponent]
public class AlignatorSettingsSchema : OthersPageSchemaPart
{
    public AlignatorSettingsSchema(Lifetime lifetime,
        IContextBoundSettingsStoreLive smartContext,
        IValueEditorViewModelFactory itemViewModelFactory,
        IComponentContainer container,
        ISettingsToHide settingsToHide,
        ICalculatedSettingsSchema calculatedSettingsSchema
    )
        : base(lifetime, smartContext, itemViewModelFactory, container, settingsToHide, calculatedSettingsSchema)
    {
    }

    protected override string PagePartName => "Alignator align arguments";

    protected override void DescribePart(SchemaBuilder builder)
    {
        // The formatter runs over the code that is given to the setting inside ItemFor.
        // It is used to demo the setting's effect.

        builder
            // The built-in column-alignment engine switch:
            // no Alignator rule takes effect unless 'align invocation arguments in columns' is enabled.
            // ItemFor binds to the original CSharpFormatSettingsKey entry,
            // so this is the same value as on the ReSharper formatting page - one setting, shown in both places.
            .ItemFor((CSharpFormatSettingsKey x) => x.INT_ALIGN_INVOCATIONS,
                """
                static void CallFunctions()
                {
                  Caller.FeedDinosaurs("T-Rex", "Raptor", "Moros", "Triceratops");
                  Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor", "Carno", "Spino");
                  Caller.FeedDinosaurs("Veloci", "Baryo", "Moso", "Dilophosaurus");
                }
                """,
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_ARGUMENTS_NAMED,
                """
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
                """,
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_ATTRIBUTE_ARGUMENTS,
                """
                [TestCase("Tyrannosaurus", "Rex")]
                [TestCase("Velociraptor", "Raptor")]
                [TestCase("Moros", "Moros")]
                [TestCase("Pachycephalosaurus", "Pachy")]
                [TestFixture]
                public void MyTest(string name, string nickname) { }
                """,
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_ATTRIBUTE_ARGUMENTS_CLOSING_PAREN,
                """
                [TestCase("Tyrannosaurus", "Rex")]
                [TestCase("Velociraptor", "Raptor")]
                [TestCase("Moros", "Moros")]
                [TestCase("Pachycephalosaurus", "Pachy")]
                [TestFixture]
                public void MyTest(string name, string nickname) { }
                """,
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_ATTRIBUTE_ARGUMENTS_FIRST,
                """
                [TyrannosaurusTestCase("Tyrannosaurus", "Rex")]
                [RaptorTest("Velociraptor", "Raptor")]
                [Test("Moros", "Moros")]
                [PachycephalosaurusTestCase("Pachycephalosaurus", "Pachy")]
                [TestFixture]
                public void MyTest(string name, string nickname) { }
                """,
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_COLLECTION_INITIALIZER_CLOSING_BRACES,
                """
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
                """,
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_COLLECTION_INITIALIZER_KEY_VALUES,
                """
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
                """,
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_CONSTRUCTOR_ARGUMENTS,
                """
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
                """,
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_CONSTRUCTOR_ARGUMENTS_FIRST,
                """
                static void DefinedType()
                {
                  var tRex = new Tyrannosaurus("T-Rex", "Carnivore", 8000, true, Diet.Carnivore, "Jurassic Park");
                  var moros = new Moros("Moros", "Carnivore", 70, true, Diet.Carnivore, null);
                  var raptor = new Velociraptor("Raptor", "Carnivore", 150, true, Diet.Carnivore, "Jurassic Park 2 - The Lost World") { Height = 2 };
                  var trike = new Triceratops("Triceratops", "Herbi", 9000, false, Diet.Herbi, null) { Height = 3 };
                  var diloph = new Brachiosaurus("Dilophosaurus", "Carnivore", 500, true, Diet.Carnivore, null);
                }
                """,
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_FUNCTION_ARGUMENTS,
                """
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
                """,
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_FUNCTION_ARGUMENTS_CLOSING_PAREN,
                """
                static void CallFunctions()
                {
                  Caller.FeedDinosaurs("T-Rex", "Raptor", "Moros", "Triceratops");
                  Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor", "Carno", "Spino");
                  Caller.FeedDinosaurs("Veloci", "Baryo", "Moso", "Dilophosaurus");
                }
                """,
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_FUNCTION_ARGUMENTS_FIRST,
                """
                static void CallFunctions()
                {
                  Caller.FeedDinosaurs("T-Rex",  "Raptor",        "Moros",         "Triceratops");
                  Caller.TransportDinosaursToIslaSorna("Gallimimus", "Indor", "Carno", "Spino");
                  Caller.FeedDinosaurs("Veloci", "Baryo", "Moso", "Dilophosaurus");
                }
                """,
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_OBJECT_INITIALIZER_ASSIGNMENTS,
                """
                static void Paddock()
                {
                  Tyrannosaurus[] paddock =
                  [
                    new Tyrannosaurus("T-Rex") { Height = 2, Description = "Alpha" },
                    new Tyrannosaurus("Velociraptor") { Height = 1, Description = "Beta" },
                    new Tyrannosaurus("Indominus Rex") { Height = 4, Description = "Hybrid" },
                  ];
                }
                """,
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_OBJECT_INITIALIZER_CLOSING_BRACES,
                """
                static void Paddock()
                {
                  Tyrannosaurus[] paddock =
                  [
                    new Tyrannosaurus("T-Rex") { Height = 2 },
                    new Tyrannosaurus("Velociraptor") { Height = 1, Description = "Beta" },
                    new Tyrannosaurus("Indominus Rex") { Height = 4, Description = "Hybrid" },
                  ];
                }
                """,
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_OBJECT_INITIALIZER_OPENING_BRACES,
                """
                static void Paddock()
                {
                  Tyrannosaurus[] paddock =
                  [
                    new Tyrannosaurus("T-Rex") { Height = 2, Description = "Alpha" },
                    new Tyrannosaurus("Velociraptor") { Height = 1, Description = "Beta" },
                    new Tyrannosaurus("Indominus Rex") { Height = 4, Description = "Hybrid" },
                  ];
                }
                """,
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_OBJECT_INITIALIZER_OPENING_BRACES_DECLARED,
                """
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
                """,
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_PROPERTIES_WITH_ATTRIBUTES,
                """
                internal class Paddock
                {
                  public string Name { get; set; }
                  [DinoIgnore] public int Number { get; set; }
                  public int Capacity { get; set; }
                  [DinoIgnore] public string Diet { get; set; }
                }
                """,
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_WITH_EXPRESSION_ASSIGNMENTS,
                """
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
                """,
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            ;

        // Don't call Build() here, it will complain.
        // Build() is called in the parent schema's Describe() method.
    }

    /// <summary>
    ///     Fixup applied before every preview of this page: keeps the user's line breaks
    ///     and disables line wrapping, so the sample code keeps its hand-written layout
    ///     and only the alignment settings visibly change the preview.
    /// </summary>
    private static void IntAlignFixup(IContextBoundSettingsStore boundSettingsStore)
    {
        boundSettingsStore.SetValue<CSharpFormatSettingsKey, bool>(key => key.KEEP_USER_LINEBREAKS, true);
        boundSettingsStore.SetValue<CSharpFormatSettingsKey, bool>(key => key.WRAP_LINES,           false);
    }
}
