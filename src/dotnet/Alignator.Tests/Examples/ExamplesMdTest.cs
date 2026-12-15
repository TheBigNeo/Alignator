using System;
using System.IO;
using System.Text;
using NUnit.Framework;

namespace TBN.Alignator.Tests.Examples;

/// <summary>
///     Freshness test for <c>docs/Examples.md</c>:
///     the generated document must exist, must contain a section with every example key
///     and every before/after code block, and must be byte-identical to the output of
///     <see cref="ExamplesMdGenerator"/>.
/// </summary>
[TestFixture]
public class ExamplesMdTest
{
    private static string ExamplesMdPath()
    {
        // The repo root is the directory containing both 'docs' and 'src',
        // found by walking up from the test directory.
        var repoRoot = ExampleSources.FindRepoRoot(TestContext.CurrentContext.TestDirectory);
        return Path.Combine(repoRoot, "docs", "Examples.md");
    }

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
            File.WriteAllText(path, ExamplesMdGenerator.Generate(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        }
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
            Assert.That(markdown, Does.Contain("## " + key),
                $"Examples.md has no section for '{key}'");

            Assert.That(markdown, Does.Contain(ExampleSources.ReadExample(key, ".cs")),
                $"Examples.md does not contain the 'before' example of '{key}'");

            Assert.That(markdown, Does.Contain(ExampleSources.ReadExample(key, ".cs.gold")),
                $"Examples.md does not contain the 'after' example of '{key}'");
        }
    }

    [Test]
    public void TestExamplesMdContainsShowcaseWithFormatterDirectives()
    {
        var path = ExamplesMdPath();

        Assert.That(File.Exists(path), Is.True,
            $"Missing '{path}' - regenerate it by running the tests with ALIGNATOR_REGENERATE_EXAMPLES_MD=1");

        var markdown = File.ReadAllText(path);

        Assert.That(markdown, Does.Contain("## Showcase (with @formatter directives)"), "Examples.md has no showcase section");

        foreach (var key in ExampleSources.ShowcaseKeys())
        {
            // The code lines of every showcase scenario (the gold content) must be present.
            var bodyLines = DocsGenerator.ShowcaseBody(key).Replace("\r\n", "\n").Split('\n');

            foreach (var line in bodyLines)
            {
                Assert.That(markdown, Does.Contain(line),
                    $"Examples.md showcase does not contain the line '{line}' of '{key}'");
            }
        }

        Assert.That(markdown, Does.Contain("// @formatter:int_align_invocations true"));
        Assert.That(markdown, Does.Contain("// @formatter:csharp_alignator_align_function_arguments space_before_comma"));
        Assert.That(markdown, Does.Contain("// @formatter:int_align_invocations restore"));
    }

    [Test]
    public void TestExamplesMdIsByteIdenticalToGeneratorOutput()
    {
        var path     = ExamplesMdPath();
        var expected = ExamplesMdGenerator.Generate();

        Assert.That(File.Exists(path), Is.True,
            $"Missing '{path}' - regenerate it by running the tests with ALIGNATOR_REGENERATE_EXAMPLES_MD=1");

        var expectedBytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(expected);
        Assert.That(File.ReadAllBytes(path), Is.EqualTo(expectedBytes),
            $"'{path}' is not up to date - regenerate it by running the tests with ALIGNATOR_REGENERATE_EXAMPLES_MD=1");
    }
}
