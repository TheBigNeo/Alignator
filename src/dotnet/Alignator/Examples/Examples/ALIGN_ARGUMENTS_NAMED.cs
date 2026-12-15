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
