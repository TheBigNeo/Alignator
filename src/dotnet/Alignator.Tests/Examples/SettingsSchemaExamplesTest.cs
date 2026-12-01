using System.IO;

using NUnit.Framework;

using TBN.Alignator.Helpers;

namespace TBN.Alignator.Tests.Examples;

/// <summary>
///     Consistency test for Alignator#16 (phase 3): the settings-page previews must read the
///     shared example resources through <see cref="AlignatorExamples"/> instead of carrying
///     inline snippet copies that can silently drift from the example files.
///     (a) For every public field of <see cref="AlignatorSettingsKey"/> plus the built-in
///         <c>INT_ALIGN_INVOCATIONS</c> switch, <see cref="AlignatorExamples.GetBefore"/> /
///         <see cref="AlignatorExamples.GetAfter"/> return exactly the embedded resource contents.
///     (b) <c>AlignatorSettingsSchema.cs</c> contains no inline example code anymore and loads
///         its previews via <see cref="AlignatorExamples"/>.
/// </summary>
[TestFixture]

public class SettingsSchemaExamplesTest
{

    [TestCaseSource(typeof(ExampleSources), nameof(ExampleSources.SettingKeys))]
    public void TestLoaderReturnsEmbeddedResourceContents(string key)
    {

        Assert.That(AlignatorExamples.GetBefore(key), Is.EqualTo(ExampleSources.ReadExample(key, ".cs")),
            $"GetBefore(\"{key}\") does not match the embedded resource '{ExampleSources.ResourcePrefix}{key}.cs'");

        Assert.That(AlignatorExamples.GetAfter(key), Is.EqualTo(ExampleSources.ReadExample(key, ".cs.gold")),
            $"GetAfter(\"{key}\") does not match the embedded resource '{ExampleSources.ResourcePrefix}{key}.cs.gold'");
    }

    [Test]
    public void TestLoaderThrowsForUnknownKey()
    {

        Assert.Throws<FileNotFoundException>(() => AlignatorExamples.GetBefore("NO_SUCH_EXAMPLE_KEY"));
        Assert.Throws<FileNotFoundException>(() => AlignatorExamples.GetAfter("NO_SUCH_EXAMPLE_KEY"));
    }

    [Test]
    public void TestSchemaHasNoInlineExampleCodeAndUsesAlignatorExamples()
    {

        var schemaPath = SchemaPath();

        Assert.That(File.Exists(schemaPath), Is.True,
            $"Missing '{schemaPath}'");

        var schema = File.ReadAllText(schemaPath);

        // Snippet markers from the old inline raw-string previews:
        // if any of these survive, an example is still duplicated inside the schema.
        Assert.That(schema, Does.Not.Contain("Caller.FeedDinosaurs"),
            "AlignatorSettingsSchema.cs still contains an inline example snippet (Caller.FeedDinosaurs)");
        Assert.That(schema, Does.Not.Contain("Tyrannosaurus tRex"),
            "AlignatorSettingsSchema.cs still contains an inline example snippet (Tyrannosaurus tRex)");
        Assert.That(schema, Does.Not.Contain("\"\"\""),
            "AlignatorSettingsSchema.cs still contains an inline raw-string snippet");

        Assert.That(schema, Does.Contain("AlignatorExamples.GetBefore"),
            "AlignatorSettingsSchema.cs does not load its previews via AlignatorExamples.GetBefore");
    }

    private static string SchemaPath()
    {
        // The repo root is the directory containing both 'docs' and 'src',
        // found by walking up from the test directory.
        var repoRoot = ExampleSources.FindRepoRoot(TestContext.CurrentContext.TestDirectory);
        return Path.Combine(repoRoot, "src", "dotnet", "Alignator", "Psi", "CodeStyle", "Formatting",
            "AlignatorSettingsSchema.cs");
    }
}
