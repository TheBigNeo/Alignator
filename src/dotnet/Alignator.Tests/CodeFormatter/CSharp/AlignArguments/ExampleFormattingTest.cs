using System.Collections.Generic;
using System.Linq;
using JetBrains.ReSharper.Psi.CSharp.CodeStyle.FormatSettings;
using JetBrains.ReSharper.TestFramework;
using NUnit.Framework;
using TBN.Alignator.Tests.Examples;

namespace TBN.Alignator.Tests.CodeFormatter.CSharp.AlignArguments;

/// <summary>
///     Gold-comparison tests for the shared example sources:
///     every <c>Examples/&lt;KEY&gt;.cs</c> of the main Alignator project is formatted by the real formatter
///     with its setting enabled - plus the built-in <c>INT_ALIGN_INVOCATIONS</c> switch - and must match
///     <c>Examples/&lt;KEY&gt;.cs.gold</c>.
///     One test per key: the method name <c>Test&lt;KEY&gt;</c> makes <c>DoNamedTest2()</c>
///     pick the <c>&lt;KEY&gt;.cs</c> / <c>&lt;KEY&gt;.cs.gold</c> pair.
/// </summary>
[TestAlignator]
[Category("Formatting")]
[Category("CSharp")]
[TestSetting(typeof(CSharpFormatSettingsKey), nameof(CSharpFormatSettingsKey.WRAP_LINES),            false)]
[TestSetting(typeof(CSharpFormatSettingsKey), nameof(CSharpFormatSettingsKey.INT_ALIGN_INVOCATIONS), true)]
public class ExampleFormattingTest : MaterializedExamplesTestBase
{
    protected override IEnumerable<string> ExampleKeys => ExampleSources.SettingKeys().Concat(ExampleSources.CombinedKeys());
    protected override string              TempDirName => "Alignator.Tests.Examples";

    // Combined examples: the setting together with another one - one test per COMBINED_* pair,
    // with the same settings docs/Examples.md lists in its '#### Combined:' fence
    // (see ExampleSources.CombinedScenarioSettings, so test and docs cannot drift apart).

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_CONSTRUCTOR_ARGUMENTS),       AlignPosition.SpaceAfterComma)]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_CONSTRUCTOR_ARGUMENTS_FIRST), FirstArgumentPosition.SpaceAfterParenthese)]
    public void TestCOMBINED_CONSTRUCTOR_ARGUMENTS_FIRST()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_FUNCTION_ARGUMENTS),      AlignPosition.SpaceAfterComma)]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_FUNCTION_ARGUMENTS_FIRST), FirstArgumentPosition.SpaceAfterParenthese)]
    public void TestCOMBINED_FUNCTION_ARGUMENTS_FIRST()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_CLOSING_BRACES), true)]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_ASSIGNMENTS),    true)]
    public void TestCOMBINED_OBJECT_INITIALIZER_CLOSING_BRACES()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_OPENING_BRACES), OpeningBracePosition.SpaceAfterBrace)]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_ASSIGNMENTS),    true)]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_CLOSING_BRACES),  true)]
    public void TestCOMBINED_OBJECT_INITIALIZER_OPENING_BRACES()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(CSharpFormatSettingsKey), nameof(CSharpFormatSettingsKey.INT_ALIGN_INVOCATIONS), false)]
    public void TestINT_ALIGN_INVOCATIONS_false()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(CSharpFormatSettingsKey), nameof(CSharpFormatSettingsKey.INT_ALIGN_INVOCATIONS),   true)]
    [TestSetting(typeof(CSharpFormatSettingsKey), nameof(CSharpFormatSettingsKey.ALLOW_FAR_ALIGNMENT),       true)]
    public void TestINT_ALIGN_INVOCATIONS_true()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_ARGUMENTS_NAMED), false)]
    public void TestALIGN_ARGUMENTS_NAMED_false()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_ARGUMENTS_NAMED), true)]
    public void TestALIGN_ARGUMENTS_NAMED_true()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_ATTRIBUTE_ARGUMENTS), AlignPosition.DoNotChange)]
    public void TestALIGN_ATTRIBUTE_ARGUMENTS_do_not_change()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_ATTRIBUTE_ARGUMENTS), AlignPosition.SpaceBeforeComma)]
    public void TestALIGN_ATTRIBUTE_ARGUMENTS_space_before_comma()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_ATTRIBUTE_ARGUMENTS), AlignPosition.SpaceAfterComma)]
    public void TestALIGN_ATTRIBUTE_ARGUMENTS_space_after_comma()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_ATTRIBUTE_ARGUMENTS_CLOSING_PAREN), false)]
    public void TestALIGN_ATTRIBUTE_ARGUMENTS_CLOSING_PAREN_false()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_ATTRIBUTE_ARGUMENTS_CLOSING_PAREN), true)]
    public void TestALIGN_ATTRIBUTE_ARGUMENTS_CLOSING_PAREN_true()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_ATTRIBUTE_ARGUMENTS_FIRST), FirstArgumentPosition.DoNotChange)]
    public void TestALIGN_ATTRIBUTE_ARGUMENTS_FIRST_do_not_change()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_ATTRIBUTE_ARGUMENTS_FIRST), FirstArgumentPosition.SpaceBeforeParenthese)]
    public void TestALIGN_ATTRIBUTE_ARGUMENTS_FIRST_space_before_parenthese()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_ATTRIBUTE_ARGUMENTS_FIRST), FirstArgumentPosition.SpaceAfterParenthese)]
    public void TestALIGN_ATTRIBUTE_ARGUMENTS_FIRST_space_after_parenthese()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_COLLECTION_INITIALIZER_CLOSING_BRACES), false)]
    public void TestALIGN_COLLECTION_INITIALIZER_CLOSING_BRACES_false()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_COLLECTION_INITIALIZER_CLOSING_BRACES), true)]
    public void TestALIGN_COLLECTION_INITIALIZER_CLOSING_BRACES_true()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_COLLECTION_INITIALIZER_KEY_VALUES), AlignPosition.DoNotChange)]
    public void TestALIGN_COLLECTION_INITIALIZER_KEY_VALUES_do_not_change()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_COLLECTION_INITIALIZER_KEY_VALUES), AlignPosition.SpaceBeforeComma)]
    public void TestALIGN_COLLECTION_INITIALIZER_KEY_VALUES_space_before_comma()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_COLLECTION_INITIALIZER_KEY_VALUES), AlignPosition.SpaceAfterComma)]
    public void TestALIGN_COLLECTION_INITIALIZER_KEY_VALUES_space_after_comma()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_CONSTRUCTOR_ARGUMENTS), AlignPosition.DoNotChange)]
    public void TestALIGN_CONSTRUCTOR_ARGUMENTS_do_not_change()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_CONSTRUCTOR_ARGUMENTS), AlignPosition.SpaceBeforeComma)]
    public void TestALIGN_CONSTRUCTOR_ARGUMENTS_space_before_comma()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_CONSTRUCTOR_ARGUMENTS), AlignPosition.SpaceAfterComma)]
    public void TestALIGN_CONSTRUCTOR_ARGUMENTS_space_after_comma()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_CONSTRUCTOR_ARGUMENTS_FIRST), FirstArgumentPosition.DoNotChange)]
    public void TestALIGN_CONSTRUCTOR_ARGUMENTS_FIRST_do_not_change()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_CONSTRUCTOR_ARGUMENTS_FIRST), FirstArgumentPosition.SpaceBeforeParenthese)]
    public void TestALIGN_CONSTRUCTOR_ARGUMENTS_FIRST_space_before_parenthese()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_CONSTRUCTOR_ARGUMENTS_FIRST), FirstArgumentPosition.SpaceAfterParenthese)]
    public void TestALIGN_CONSTRUCTOR_ARGUMENTS_FIRST_space_after_parenthese()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_FUNCTION_ARGUMENTS), AlignPosition.DoNotChange)]
    public void TestALIGN_FUNCTION_ARGUMENTS_do_not_change()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_FUNCTION_ARGUMENTS), AlignPosition.SpaceBeforeComma)]
    public void TestALIGN_FUNCTION_ARGUMENTS_space_before_comma()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_FUNCTION_ARGUMENTS), AlignPosition.SpaceAfterComma)]
    public void TestALIGN_FUNCTION_ARGUMENTS_space_after_comma()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_FUNCTION_ARGUMENTS_CLOSING_PAREN), false)]
    public void TestALIGN_FUNCTION_ARGUMENTS_CLOSING_PAREN_false()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_FUNCTION_ARGUMENTS_CLOSING_PAREN), true)]
    public void TestALIGN_FUNCTION_ARGUMENTS_CLOSING_PAREN_true()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_FUNCTION_ARGUMENTS_FIRST), FirstArgumentPosition.DoNotChange)]
    public void TestALIGN_FUNCTION_ARGUMENTS_FIRST_do_not_change()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_FUNCTION_ARGUMENTS_FIRST), FirstArgumentPosition.SpaceBeforeParenthese)]
    public void TestALIGN_FUNCTION_ARGUMENTS_FIRST_space_before_parenthese()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_FUNCTION_ARGUMENTS_FIRST), FirstArgumentPosition.SpaceAfterParenthese)]
    public void TestALIGN_FUNCTION_ARGUMENTS_FIRST_space_after_parenthese()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_ASSIGNMENTS), false)]
    public void TestALIGN_OBJECT_INITIALIZER_ASSIGNMENTS_false()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_ASSIGNMENTS), true)]
    public void TestALIGN_OBJECT_INITIALIZER_ASSIGNMENTS_true()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_CLOSING_BRACES), false)]
    public void TestALIGN_OBJECT_INITIALIZER_CLOSING_BRACES_false()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_CLOSING_BRACES), true)]
    public void TestALIGN_OBJECT_INITIALIZER_CLOSING_BRACES_true()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_OPENING_BRACES), OpeningBracePosition.DoNotChange)]
    public void TestALIGN_OBJECT_INITIALIZER_OPENING_BRACES_do_not_change()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_OPENING_BRACES), OpeningBracePosition.SpaceBeforeBrace)]
    public void TestALIGN_OBJECT_INITIALIZER_OPENING_BRACES_space_before_brace()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_OPENING_BRACES), OpeningBracePosition.SpaceAfterBrace)]
    public void TestALIGN_OBJECT_INITIALIZER_OPENING_BRACES_space_after_brace()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_OPENING_BRACES_DECLARED), false)]
    public void TestALIGN_OBJECT_INITIALIZER_OPENING_BRACES_DECLARED_false()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_OPENING_BRACES_DECLARED), true)]
    public void TestALIGN_OBJECT_INITIALIZER_OPENING_BRACES_DECLARED_true()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_PROPERTIES_WITH_ATTRIBUTES), false)]
    public void TestALIGN_PROPERTIES_WITH_ATTRIBUTES_false()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_PROPERTIES_WITH_ATTRIBUTES), true)]
    public void TestALIGN_PROPERTIES_WITH_ATTRIBUTES_true()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_WITH_EXPRESSION_ASSIGNMENTS), false)]
    public void TestALIGN_WITH_EXPRESSION_ASSIGNMENTS_false()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_WITH_EXPRESSION_ASSIGNMENTS), true)]
    public void TestALIGN_WITH_EXPRESSION_ASSIGNMENTS_true()
    {
        DoNamedTest2();
    }
}
