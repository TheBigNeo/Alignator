[TyrannosaurusTestCase("Tyrannosaurus", "Rex")]
[RaptorTest("Velociraptor", "Raptor")]
static void MixedShowcase()
{
    // Function calls
    Caller.FeedDinosaurs("T-Rex", "Raptor", "Moros", "Triceratops");
    Caller.FeedDinosaurs("Indominus Rex", "Raptor", "Moros", "Triceratops");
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
}
