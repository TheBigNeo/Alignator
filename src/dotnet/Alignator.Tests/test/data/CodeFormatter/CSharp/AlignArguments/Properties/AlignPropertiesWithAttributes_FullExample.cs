#nullable enable
using TBN.Alignator.Tests.test.data.CodeFormatter.CSharp.AlignArguments;

namespace TBN.Alignator.Tests.test.data.CodeFormatter.CSharp.AlignArguments.Properties;

/// <seealso cref="AlignatorSettingsKey.ALIGN_PROPERTIES_WITH_ATTRIBUTES"/>
/// <seealso cref="TBN.Alignator.Tests.CodeFormatter.CSharp.AlignArguments.PropertyAttributesFormattingTest.TestAlignPropertiesWithAttributes_FullExample"/>
internal sealed class AlignPropertiesWithAttributes_FullExample
{
  public Diet PaddockType { get; set; }

  [DinoIgnore] public string Feeding => PaddockType.ToString();
  public Velociraptor Raptor { get; set; } = null!;
  public Triceratops Trike { get; set; } = null!;
  public Triceratops TrikeWithArmor { get; set; } = null!;
  [DinoIgnore] public Brachiosaurus? LongNeck { get; set; }
  [DinoIgnore] public Brachiosaurus? LongNeckWithArmor { get; set; }
  [DinoIgnore] public Brachiosaurus? LongNeckNull { get; set; }
  public Moros SmallDino { get; set; } = null!;
  [DinoIgnore] public Spinosaurus? SailBack { get; set; }
  [DinoIgnore] public Spinosaurus? SailBackNull { get; set; }
  public Tyrannosaurus BigRex { get; set; } = null!;
  [DinoIgnore] public Tyrannosaurus? BigRexMinus2 { get; set; }
  [DinoIgnore] public Tyrannosaurus? BigRexNull { get; set; }

  public Tyrannosaurus RexFromTrike { get; set; } = null!;
}
