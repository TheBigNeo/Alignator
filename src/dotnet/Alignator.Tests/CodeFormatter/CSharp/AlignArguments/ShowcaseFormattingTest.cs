using System.Collections.Generic;
using JetBrains.ReSharper.Psi.CSharp.CodeStyle.FormatSettings;
using JetBrains.ReSharper.TestFramework;
using NUnit.Framework;
using TBN.Alignator.Tests.Examples;

namespace TBN.Alignator.Tests.CodeFormatter.CSharp.AlignArguments;

/// <summary>
///     Gold-comparison tests for the README showcase scenarios:
///     every <c>Examples/README_SHOWCASE_*.cs</c> of the main Alignator project is formatted by the real
///     formatter with the scenario's setting enabled - plus the built-in <c>INT_ALIGN_INVOCATIONS</c>
///     switch - and must match <c>Examples/README_SHOWCASE_*.cs.gold</c>.
///     One test per scenario: the method name <c>TestREADME_SHOWCASE_*</c> makes <c>DoNamedTest2()</c>
///     pick the matching pair. The README 'readme-showcase' section and the showcase section of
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

    // Default settings: the built-in switch alone changes nothing.
    [Test]
    public void TestREADME_SHOWCASE_DEFAULT()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_FUNCTION_ARGUMENTS), AlignPosition.SpaceBeforeComma)]
    public void TestREADME_SHOWCASE_SPACE_BEFORE_COMMA()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_FUNCTION_ARGUMENTS_FIRST), FirstArgumentPosition.SpaceBeforeParenthese)]
    public void TestREADME_SHOWCASE_FIRST_SPACE_BEFORE_PAREN()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_FUNCTION_ARGUMENTS_FIRST), FirstArgumentPosition.SpaceAfterParenthese)]
    public void TestREADME_SHOWCASE_FIRST_SPACE_AFTER_PAREN()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_FUNCTION_ARGUMENTS),       AlignPosition.SpaceBeforeComma)]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_FUNCTION_ARGUMENTS_FIRST), FirstArgumentPosition.SpaceAfterParenthese)]
    public void TestREADME_SHOWCASE_COMBINED()
    {
        DoNamedTest2();
    }
}
