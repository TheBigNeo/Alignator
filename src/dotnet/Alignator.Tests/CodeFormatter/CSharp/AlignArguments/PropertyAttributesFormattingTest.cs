using JetBrains.ReSharper.FeaturesTestFramework.Formatter;
using JetBrains.ReSharper.Psi.CSharp;
using JetBrains.ReSharper.Psi.CSharp.CodeStyle.FormatSettings;
using JetBrains.ReSharper.TestFramework;
using NUnit.Framework;

namespace TBN.Alignator.Tests.CodeFormatter.CSharp.AlignArguments;

[TestAlignator]
[Category("Formatting")]
[Category("CSharp")]
[TestSetting(typeof(CSharpFormatSettingsKey), nameof(CSharpFormatSettingsKey.WRAP_LINES),            false)]
[TestSetting(typeof(CSharpFormatSettingsKey), nameof(CSharpFormatSettingsKey.INT_ALIGN_INVOCATIONS), true)]
public class PropertyAttributesFormattingTest : CodeFormatterWithExplicitSettingsTestBase<CSharpLanguage>
{
    protected override string RelativeTestDataPath => "CodeFormatter/CSharp/AlignArguments/Properties";

    /// <seealso cref="TBN.Alignator.Tests.test.data.CodeFormatter.CSharp.AlignArguments.Properties.AlignPropertiesWithAttributes"/>
    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_PROPERTIES_WITH_ATTRIBUTES), true)]
    public void TestAlignPropertiesWithAttributes()
    {
        DoNamedTest2();
    }

    /// <seealso cref="TBN.Alignator.Tests.test.data.CodeFormatter.CSharp.AlignArguments.Properties.AlignPropertiesWithAttributes_BlankLineEndsRun"/>
    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_PROPERTIES_WITH_ATTRIBUTES), true)]
    public void TestAlignPropertiesWithAttributes_BlankLineEndsRun()
    {
        DoNamedTest2();
    }

    /// <seealso cref="TBN.Alignator.Tests.test.data.CodeFormatter.CSharp.AlignArguments.Properties.AlignPropertiesWithAttributes_NoAttributedMember"/>
    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_PROPERTIES_WITH_ATTRIBUTES), true)]
    public void TestAlignPropertiesWithAttributes_NoAttributedMember()
    {
        DoNamedTest2();
    }

    /// <seealso cref="TBN.Alignator.Tests.test.data.CodeFormatter.CSharp.AlignArguments.Properties.AlignPropertiesWithAttributes_WidestAttributeWins"/>
    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_PROPERTIES_WITH_ATTRIBUTES), true)]
    public void TestAlignPropertiesWithAttributes_WidestAttributeWins()
    {
        DoNamedTest2();
    }

    /// <seealso cref="TBN.Alignator.Tests.test.data.CodeFormatter.CSharp.AlignArguments.Properties.AlignPropertiesWithAttributes_MultipleAttributes"/>
    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_PROPERTIES_WITH_ATTRIBUTES), true)]
    public void TestAlignPropertiesWithAttributes_MultipleAttributes()
    {
        DoNamedTest2();
    }

    /// <seealso cref="TBN.Alignator.Tests.test.data.CodeFormatter.CSharp.AlignArguments.Properties.AlignPropertiesWithAttributes_FullExample"/>
    [Test]
    [TestSetting(typeof(CSharpFormatSettingsKey), nameof(CSharpFormatSettingsKey.INT_ALIGN_PROPERTIES),          true)]
    [TestSetting(typeof(AlignatorSettingsKey),    nameof(AlignatorSettingsKey.ALIGN_PROPERTIES_WITH_ATTRIBUTES), true)]
    public void TestAlignPropertiesWithAttributes_FullExample()
    {
        DoNamedTest2();
    }

    /// <seealso cref="TBN.Alignator.Tests.test.data.CodeFormatter.CSharp.AlignArguments.Properties.AlignPropertiesWithAttributes_SettingOff"/>
    [Test]
    public void TestAlignPropertiesWithAttributes_SettingOff()
    {
        DoNamedTest2();
    }
}
