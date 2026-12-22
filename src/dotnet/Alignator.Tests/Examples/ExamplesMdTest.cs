using System;
using System.IO;
using NUnit.Framework;
using TBN.Alignator.Helpers;

namespace TBN.Alignator.Tests.Examples;

/// <summary>
///     Freshness test for <c>docs/Examples.md</c>:
///     the generated document must exist, must contain a section with every example key
///     and every per-value example code block, and must be byte-identical to the output of
///     <see cref="ExamplesMdGenerator"/>.
/// </summary>
[TestFixture]
public class ExamplesMdTest
{
    // Regeneration workflow: with ALIGNATOR_REGENERATE_EXAMPLES_MD=1 the tests rewrite
    // docs/Examples.md from the embedded example resources instead of failing the
    // comparisons below; without the variable they only compare.
    [OneTimeSetUp]
    public void RegenerateExamplesMdIfRequested()
    {
        if (Environment.GetEnvironmentVariable("ALIGNATOR_REGENERATE_EXAMPLES_MD") == "1")
        {
            var path = ExamplesMdPath();
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            MdTestUtil.WriteTextNoBom(path, ExamplesMdGenerator.Generate());
        }
    }

    private static string ExamplesMdPath()
    {
        // The repo root is the directory containing both 'docs' and 'src',
        // found by walking up from the test directory.
        var repoRoot = MdTestUtil.RepoRootFromTestDirectory();
        return Path.Combine(repoRoot, "docs", "Examples.md");
    }

    [Test]
    public void TestExamplesMdExistsAndContainsEveryKeyAndExample()
    {
        var path = ExamplesMdPath();

        Assert.That(File.Exists(path), Is.True,
            $"Missing '{path}' - regenerate it by running the tests with ALIGNATOR_REGENERATE_EXAMPLES_MD=1");

        var markdown = File.ReadAllText(path);

        foreach (var key in ExampleSources.SettingKeysInDocumentationOrder())
        {
            // The built-in switch sits in its own '##' group - every Alignator setting is '###'.
            var headingLevel = key == ExampleSources.BuiltInSwitchKey ? "##" : "###";
            var heading      = headingLevel + " " + ExamplesMdGenerator.UiNameOf(key);
            Assert.That(markdown, Does.Contain(heading),
                $"Examples.md has no section for '{key}' (heading '{heading}')");

            Assert.That(markdown, Does.Contain("`[resharper_]" + MdTestUtil.EditorConfigKeyOf(key) + "`"),
                $"Examples.md has no property-names line for '{key}'");

            foreach (var value in MdTestUtil.ValuesOf(key))
            {
                Assert.That(markdown, Does.Contain(AlignatorExamples.GetAfter(key, value)),
                    $"Examples.md does not contain the '{value}' example of '{key}'");
            }
        }
    }

    [Test]
    public void TestExamplesMdContainsShowcase()
    {
        var path = ExamplesMdPath();

        Assert.That(File.Exists(path), Is.True,
            $"Missing '{path}' - regenerate it by running the tests with ALIGNATOR_REGENERATE_EXAMPLES_MD=1");

        var markdown = File.ReadAllText(path);

        Assert.That(markdown, Does.Contain("## Showcase"), "Examples.md has no showcase section");

        // The recommended .editorconfig block (rendered from the same source as docs/Settings.md).
        var iniLines = DocsGenerator.RenderSection(DocsGenerator.EditorConfigRecommendedTag).Replace("\r\n", "\n").Split('\n');

        foreach (var line in iniLines)
        {
            Assert.That(markdown, Does.Contain(line),
                $"Examples.md showcase does not contain the .editorconfig line '{line}'");
        }

        // The complete gold code of every showcase scenario (same as the README blocks) must be
        // present in a csharp fence - including the final closing brace of the wrapping method.
        // The gold resource is compared as a whole (normalized for line endings only), not line by
        // line: asserting individual lines of the generator output would let a dropped brace pass
        // (the previous bug), because the generator and the test would share the same mistake.
        var normalizedMarkdown = markdown.Replace("\r\n", "\n");
        foreach (var key in ExampleSources.ShowcaseKeys())
        {
            var gold = AlignatorExamples.GetAfter(key).Replace("\r\n", "\n").TrimEnd('\n');

            Assert.That(normalizedMarkdown, Does.Contain("```csharp\n" + gold + "\n```"),
                $"Examples.md showcase does not contain the complete gold code of '{key}' (including its closing brace)");
        }

        // The old per-scenario '// @formatter:' directive labels are gone.
        Assert.That(markdown, Does.Not.Contain("@formatter:"), "Examples.md showcase still contains '@formatter:' directive labels");
    }

    [Test]
    public void TestExamplesMdIsByteIdenticalToGeneratorOutput()
    {
        var path     = ExamplesMdPath();
        var expected = ExamplesMdGenerator.Generate();

        Assert.That(File.Exists(path), Is.True,
            $"Missing '{path}' - regenerate it by running the tests with ALIGNATOR_REGENERATE_EXAMPLES_MD=1");

        var expectedBytes = MdTestUtil.Utf8NoBom.GetBytes(expected);
        Assert.That(File.ReadAllBytes(path), Is.EqualTo(expectedBytes),
            $"'{path}' is not up to date - regenerate it by running the tests with ALIGNATOR_REGENERATE_EXAMPLES_MD=1");
    }
}
