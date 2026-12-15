using System.IO;
using NUnit.Framework;
using TBN.Alignator.Helpers;

namespace TBN.Alignator.Tests.Examples;

/// <summary>
///     Consistency test: the settings-page previews must read the shared example resources through
///     <see cref="AlignatorExamples"/> instead of carrying inline snippet copies that can drift
///     from the example files. (Resource existence/non-emptiness for every key is guarded by ExampleResourcesTest.) <br/>
///     <c>AlignatorSettingsSchema.cs</c> contains no inline example code anymore and loads its previews via <see cref="AlignatorExamples"/>.
/// </summary>
[TestFixture]
public class SettingsSchemaExamplesTest
{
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
        Assert.That(File.Exists(schemaPath), Is.True, $"Missing '{schemaPath}'");

        var schema = File.ReadAllText(schemaPath);
        // Snippet markers from the old inline raw-string previews:
        // if any of these survive, an example is still duplicated inside the schema.
        Assert.That(schema, Does.Not.Contain("Caller.FeedDinosaurs"),    "AlignatorSettingsSchema.cs still contains an inline example snippet (Caller.FeedDinosaurs)");
        Assert.That(schema, Does.Not.Contain("Tyrannosaurus tRex"),      "AlignatorSettingsSchema.cs still contains an inline example snippet (Tyrannosaurus tRex)");
        Assert.That(schema, Does.Not.Contain("\"\"\""),                  "AlignatorSettingsSchema.cs still contains an inline raw-string snippet");
        Assert.That(schema, Does.Contain("AlignatorExamples.GetBefore"), "AlignatorSettingsSchema.cs does not load its previews via AlignatorExamples.GetBefore");
    }

    private static string SchemaPath()
    {
        var repoRoot = MdTestUtil.RepoRootFromTestDirectory();
        return Path.Combine(repoRoot, "src", "dotnet", "Alignator", "Psi", "CodeStyle", "Formatting", "AlignatorSettingsSchema.cs");
    }
}
