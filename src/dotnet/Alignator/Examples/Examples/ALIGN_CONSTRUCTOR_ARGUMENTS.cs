static void DefinedType()
{
  var sortIndex = 1;

  var tRex = new Tyrannosaurus("T-Rex", "Carnivore", 8000, true, Diet.Carnivore, "Jurassic Park");
  var blue = new Tyrannosaurus("Blue", "Carnivore", 150, true, Diet.Carnivore, "Jurassic World");
  var echo = new Tyrannosaurus("Echo", "Carnivore", 120, true, Diet.Carnivore, null);
  var moros = new Moros("Moros", "Carnivore", 70, true, Diet.Carnivore, null);
  var raptor = new Velociraptor("Raptor", "Carnivore", 150, true, Diet.Carnivore, "Jurassic Park 2 - The Lost World") { Height = 2 };
  var trike = new Triceratops("Trike", "Herbi", 9000, false, Diet.Herbi, null) { Height = 3 };
  var ankylo = new Brachiosaurus("Ankylo", "Herbi", 6000, false, 250) { Description = "Armored" };
}

static void TargetType()
{
  var sortIndex = 1;

  Tyrannosaurus tRex = new("T-Rex", "Carnivore", 8000, true, Diet.Carnivore, "Jurassic Park");
  Tyrannosaurus blue = new("Blue", "Carnivore", 150, true, Diet.Carnivore, "Jurassic World");
  Tyrannosaurus echo = new("Echo", "Carnivore", 120, true, Diet.Carnivore, null);
  Moros moros = new("Moros", "Carnivore", 70, true, Diet.Carnivore, null);
  Velociraptor raptor = new("Raptor", "Carnivore", 150, true, Diet.Carnivore, "Jurassic Park 2 - The Lost World") { Height = 2 };
  Triceratops trike = new("Trike", "Herbi", 9000, false, Diet.Herbi, null) { Height = 3 };
  Brachiosaurus ankylo = new("Ankylo", "Herbi", 6000, false, 250) { Description = "Armored" };
}
