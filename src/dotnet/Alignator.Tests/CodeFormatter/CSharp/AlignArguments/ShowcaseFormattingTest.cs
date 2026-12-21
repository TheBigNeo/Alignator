using System.Collections.Generic;

using JetBrains.ReSharper.Psi.CSharp.CodeStyle.FormatSettings;

using JetBrains.ReSharper.TestFramework;

using NUnit.Framework;

using TBN.Alignator.Tests.Examples;

namespace TBN.Alignator.Tests.CodeFormatter.CSharp.AlignArguments;

/// <summary>
///     Gold-comparison tests for the showcase scenarios:
///     every <c>Examples/Readme/README_SHOWCASE_*.cs.gold</c> of the main Alignator project is the
///     formatted result of the one shared showcase 'before' (<c>README_SHOWCASE_DEFAULT.cs</c>)
///     with the scenario's settings enabled - plus the built-in <c>INT_ALIGN_INVOCATIONS</c>
///     switch - and must match the gold file.
///     One test per scenario: the method name <c>TestREADME_SHOWCASE_*</c> makes <c>DoNamedTest2()</c>
///     pick the matching pair. The README 'readme-showcase-*' blocks and the showcase section of
///     docs/Examples.md are generated from these gold files (see <see cref="DocsGenerator"/> and
///     <see cref="ExamplesMdGenerator"/>), so the documented showcase can never go stale.
/// </summary>
[TestAlignator]
[Category("Formatting")]
[Category("CSharp")]
[TestSetting(typeof(CSharpFormatSettingsKey), nameof(CSharpFormatSettingsKey.WRAP_LINES),            false)]
[TestSetting(typeof(CSharpFormatSettingsKey), nameof(CSharpFormatSettingsKey.INT_ALIGN_INVOCATIONS), true)]
public class ShowcaseFormattingTest : MaterializedExamplesTestBase
{
    protected override IEnumerable<string> ExampleKeys => ExampleSources.ShowcaseKeys();

    protected override string TempDirName => "Alignator.Tests.Showcase";

    // Default settings: the built-in switch alone changes nothing beyond the built-in alignment.
    [Test]
    public void TestREADME_SHOWCASE_DEFAULT()
    {
        DoNamedTest2();
    }

    // The recommended settings (the same profile as the 'recommended' block in docs/Settings.md).
    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_CONSTRUCTOR_ARGUMENTS),             AlignPosition.SpaceAfterComma)]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_FUNCTION_ARGUMENTS),                AlignPosition.SpaceAfterComma)]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_COLLECTION_INITIALIZER_KEY_VALUES), AlignPosition.SpaceAfterComma)]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_ASSIGNMENTS),    true)]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_CLOSING_BRACES), true)]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_OPENING_BRACES),  OpeningBracePosition.SpaceAfterBrace)]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_PROPERTIES_WITH_ATTRIBUTES),        true)]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_WITH_EXPRESSION_ASSIGNMENTS),       true)]
    public void TestREADME_SHOWCASE_RECOMMENDED()
    {
        DoNamedTest2();
    }
}
