using TBN.Alignator.Tests.test.data.CodeFormatter.CSharp.AlignArguments;

namespace TBN.Alignator.Tests.test.data.CodeFormatter.CSharp.AlignArguments.Properties;

/// <seealso cref="AlignatorSettingsKey.ALIGN_PROPERTIES_WITH_ATTRIBUTES"/>
/// <seealso cref="TBN.Alignator.Tests.CodeFormatter.CSharp.AlignArguments.PropertyAttributesFormattingTest.TestAlignPropertiesWithAttributes_BlankLineEndsRun"/>
internal class AlignPropertiesWithAttributes_BlankLineEndsRun
{
  [DinoIgnore] public string Kind { get; set; }

  public int HerdSize { get; set; }

  [DinoIgnore] public string Diet { get; set; }
  public bool IsCarnivore { get; set; }
}
