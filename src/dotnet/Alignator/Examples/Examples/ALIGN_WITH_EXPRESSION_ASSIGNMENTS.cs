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
