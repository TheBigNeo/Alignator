using TBN.Alignator.Tests.test.data.CodeFormatter.CSharp.AlignArguments;

namespace TBN.Alignator.Tests.test.data.CodeFormatter.CSharp.AlignArguments.Properties;

/// <seealso cref="AlignatorSettingsKey.ALIGN_PROPERTIES_WITH_ATTRIBUTES"/>
/// <seealso cref="TBN.Alignator.Tests.CodeFormatter.CSharp.AlignArguments.PropertyAttributesFormattingTest.TestAlignPropertiesWithAttributes_SettingOff"/>
internal class AlignPropertiesWithAttributes_SettingOff
{
  [DinoIgnore] public string Kind { get; set; }
  public int HerdSize { get; set; }
  [DinoIgnore] public string Diet { get; set; }
}
