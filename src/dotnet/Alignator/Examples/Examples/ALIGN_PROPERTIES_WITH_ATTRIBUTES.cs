internal class Paddock
{
  public string Name { get; set; }
  [DinoIgnore] public int Number { get; set; }
  public int Capacity { get; set; }
  [DinoIgnore] public string Diet { get; set; }
}
