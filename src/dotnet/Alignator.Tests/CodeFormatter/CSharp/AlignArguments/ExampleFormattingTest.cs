using System;
using System.IO;
using System.Text;
using JetBrains.ReSharper.FeaturesTestFramework.Formatter;
using JetBrains.ReSharper.Psi.CSharp;
using JetBrains.ReSharper.Psi.CSharp.CodeStyle.FormatSettings;
using JetBrains.ReSharper.TestFramework;
using JetBrains.TestFramework.Utils;
using NUnit.Framework;
using TBN.Alignator.Tests.Examples;

namespace TBN.Alignator.Tests.CodeFormatter.CSharp.AlignArguments;

/// <summary>
///     Gold-comparison tests for the shared example sources of Alignator#16 (phase 2):
///     every <c>Examples/&lt;KEY&gt;.cs</c> of the main Alignator project is formatted by the real formatter
///     with its setting enabled - plus the built-in <c>INT_ALIGN_INVOCATIONS</c> switch - and must match
///     <c>Examples/&lt;KEY&gt;.cs.gold</c>.
///     One test per key: the method name <c>Test&lt;KEY&gt;</c> makes <c>DoNamedTest2()</c>
///     pick the <c>&lt;KEY&gt;.cs</c> / <c>&lt;KEY&gt;.cs.gold</c> pair.
/// </summary>
[TestAlignator]
[Category("Formatting"), Category("CSharp")]
[TestSetting(typeof(CSharpFormatSettingsKey), nameof(CSharpFormatSettingsKey.WRAP_LINES),            false)]
[TestSetting(typeof(CSharpFormatSettingsKey), nameof(CSharpFormatSettingsKey.INT_ALIGN_INVOCATIONS), true)]
public class ExampleFormattingTest : CodeFormatterWithExplicitSettingsTestBase<CSharpLanguage>
{
    // The test framework resolves test data as BaseTestDataPath/RelativeTestDataPath/<TestName>.cs(.gold)
    // on the real file system and locates nuget.config by walking up from that path.
    // So the example pairs are materialized from the embedded resources into a temp directory
    // (with its own nuget.config pointing at the repo-local packages folder) and RelativeTestDataPath
    // points there - the embedded resources stay the single source of truth, nothing is copied in the repo.
    private static readonly string ourExamplesDir = MaterializeExamples();

    protected override string RelativeTestDataPath =>
        MakeRelativePath(TestUtil.GetTestDataPathBase(typeof(ExampleFormattingTest).Assembly).FullPath, ourExamplesDir);

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_ARGUMENTS_NAMED), true)]
    public void TestALIGN_ARGUMENTS_NAMED()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_ATTRIBUTE_ARGUMENTS), AlignPosition.SpaceAfterComma)]
    public void TestALIGN_ATTRIBUTE_ARGUMENTS()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_ATTRIBUTE_ARGUMENTS_CLOSING_PAREN), true)]
    public void TestALIGN_ATTRIBUTE_ARGUMENTS_CLOSING_PAREN()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_ATTRIBUTE_ARGUMENTS_FIRST), FirstArgumentPosition.SpaceBeforeParenthese)]
    public void TestALIGN_ATTRIBUTE_ARGUMENTS_FIRST()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_COLLECTION_INITIALIZER_CLOSING_BRACES), true)]
    public void TestALIGN_COLLECTION_INITIALIZER_CLOSING_BRACES()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_COLLECTION_INITIALIZER_KEY_VALUES), AlignPosition.SpaceAfterComma)]
    public void TestALIGN_COLLECTION_INITIALIZER_KEY_VALUES()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_CONSTRUCTOR_ARGUMENTS), AlignPosition.SpaceAfterComma)]
    public void TestALIGN_CONSTRUCTOR_ARGUMENTS()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_CONSTRUCTOR_ARGUMENTS_FIRST), FirstArgumentPosition.SpaceBeforeParenthese)]
    public void TestALIGN_CONSTRUCTOR_ARGUMENTS_FIRST()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_FUNCTION_ARGUMENTS), AlignPosition.SpaceAfterComma)]
    public void TestALIGN_FUNCTION_ARGUMENTS()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_FUNCTION_ARGUMENTS_CLOSING_PAREN), true)]
    public void TestALIGN_FUNCTION_ARGUMENTS_CLOSING_PAREN()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_FUNCTION_ARGUMENTS_FIRST), FirstArgumentPosition.SpaceBeforeParenthese)]
    public void TestALIGN_FUNCTION_ARGUMENTS_FIRST()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_ASSIGNMENTS), true)]
    public void TestALIGN_OBJECT_INITIALIZER_ASSIGNMENTS()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_CLOSING_BRACES), true)]
    public void TestALIGN_OBJECT_INITIALIZER_CLOSING_BRACES()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_OPENING_BRACES), OpeningBracePosition.SpaceBeforeBrace)]
    public void TestALIGN_OBJECT_INITIALIZER_OPENING_BRACES()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_OPENING_BRACES_DECLARED), true)]
    public void TestALIGN_OBJECT_INITIALIZER_OPENING_BRACES_DECLARED()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_PROPERTIES_WITH_ATTRIBUTES), true)]
    public void TestALIGN_PROPERTIES_WITH_ATTRIBUTES()
    {
        DoNamedTest2();
    }

    [Test]
    [TestSetting(typeof(AlignatorSettingsKey), nameof(AlignatorSettingsKey.ALIGN_WITH_EXPRESSION_ASSIGNMENTS), true)]
    public void TestALIGN_WITH_EXPRESSION_ASSIGNMENTS()
    {
        DoNamedTest2();
    }

    // The built-in switch alone changes nothing - the example pair documents that
    // no Alignator alignment takes effect without any Alignator setting enabled.
    [Test]
    public void TestINT_ALIGN_INVOCATIONS()
    {
        DoNamedTest2();
    }

    [OneTimeTearDown]
    public void RemoveMaterializedExamples()
    {
        try
        {
            if (Environment.GetEnvironmentVariable("ALIGNATOR_KEEP_EXAMPLES") != "1") Directory.Delete(Path.GetDirectoryName(ourExamplesDir)!, recursive: true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // best effort - the temp directory is recreated on the next run anyway
        }
    }

    private static string MaterializeExamples()
    {
        var testDataBase = TestUtil.GetTestDataPathBase(typeof(ExampleFormattingTest).Assembly).FullPath;
        var repoRoot     = ExampleSources.FindRepoRoot(testDataBase).Replace('\\', '/');

        var root        = Path.Combine(Path.GetTempPath(), "Alignator.Tests.Examples");
        var examplesDir = Path.Combine(root,               "Examples");
        Directory.CreateDirectory(examplesDir);

        // nuget.config next to the materialized data, so the framework's NuGet restore
        // resolves the same repo-local packages folder as the regular test data.
        File.WriteAllText(Path.Combine(root, "nuget.config"),
            "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + Environment.NewLine +
            "<configuration>" + Environment.NewLine +
            "  <config>" + Environment.NewLine +
            "    <add key=\"repositorypath\" value=\"" + repoRoot + "/packages\" />" + Environment.NewLine +
            "  </config>" + Environment.NewLine +
            "</configuration>" + Environment.NewLine);

        foreach (var key in ExampleSources.SettingKeys())
        {
            foreach (var suffix in new[] { ".cs", ".cs.gold" })
            {
                using var resource = ExampleSources.OpenExample(key, suffix);
                using var file     = File.Create(Path.Combine(examplesDir, key + suffix));
                resource.CopyTo(file);
            }
        }

        return examplesDir;
    }

    private static string MakeRelativePath(string fromDir, string toDir)
    {
        var fromParts = fromDir.Replace('\\', '/').Split('/');
        var toParts   = toDir.Replace('\\', '/').Split('/');

        var common = 0;
        while (common < fromParts.Length && common < toParts.Length && string.Equals(fromParts[common], toParts[common], StringComparison.OrdinalIgnoreCase))
        {
            common++;
        }

        var sb = new StringBuilder();

        for (var i = common; i < fromParts.Length; i++)
        {
            sb.Append("../");
        }

        for (var i = common; i < toParts.Length; i++)
        {
            sb.Append(toParts[i]).Append('/');
        }

        return sb.ToString().TrimEnd('/');
    }
}
