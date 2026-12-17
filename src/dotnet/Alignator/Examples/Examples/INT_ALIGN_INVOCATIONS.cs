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
