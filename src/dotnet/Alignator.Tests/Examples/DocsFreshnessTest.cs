using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

using NUnit.Framework;

namespace TBN.Alignator.Tests.Examples;

/// <summary>
///     Freshness test for the repository's Markdown files:
///     every section marked with a hidden alignator tag (see <see cref="DocsGenerator"/>)
///     in README.md and in every other MD file of the repo root/docs must be byte-identical
///     to the content generated from the code.
///     <br/>
///     Regeneration workflow: with ALIGNATOR_REGENERATE_DOCS=1 the tagged sections are rewritten
///     from the generator output instead of failing the comparisons below
///     (same pattern as <see cref="ExamplesMdTest"/> and ALIGNATOR_REGENERATE_EXAMPLES_MD).
/// </summary>
[TestFixture]
public class DocsFreshnessTest
{

    private static string RepoRoot()
    {

        // The repo root is the directory containing both 'docs' and 'src',
        // found by walking up from the test directory.
        return ExampleSources.FindRepoRoot(TestContext.CurrentContext.TestDirectory);
    }

    private static List<string> TaggedMarkdownFiles()
    {

        var root = RepoRoot();

        var candidates = Directory.GetFiles(root, "*.md", SearchOption.TopDirectoryOnly)
            .Concat(Directory.GetFiles(Path.Combine(root, "docs"), "*.md", SearchOption.AllDirectories));

        return candidates
            .Where(file => DocsGenerator.ParseSections(ReadText(file)).Count > 0)
            .OrderBy(file => file, StringComparer.Ordinal)
            .ToList();
    }

    // Reads the file as UTF-8 without a BOM, so the byte comparison below matches the generator output exactly.
    private static string ReadText(string path)
    {

        return new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetString(File.ReadAllBytes(path));
    }

    [OneTimeSetUp]
    public void RegenerateDocsIfRequested()
    {

        if (Environment.GetEnvironmentVariable("ALIGNATOR_REGENERATE_DOCS") == "1")
        {

            foreach (var file in TaggedMarkdownFiles())
            {

                var text     = ReadText(file);
                var rendered = DocsGenerator.WithSectionsRendered(text);

                if (rendered != text)
                {
                    File.WriteAllText(file, rendered, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                }
            }
        }
    }

    [Test]
    public void TestReadmeContainsAlignatorSections()
    {

        var readme = Path.Combine(RepoRoot(), "README.md");

        Assert.That(File.Exists(readme), Is.True, $"Missing '{readme}'");

        Assert.That(DocsGenerator.ParseSections(ReadText(readme)).Count, Is.GreaterThan(0),
            $"no alignator sections found in README.md - mark the generated sections with hidden tags on their own lines " +
            $"('{DocsGenerator.TagPrefix}examples{DocsGenerator.TagSuffix}' ... '{DocsGenerator.CloseTagPrefix}examples{DocsGenerator.TagSuffix}')");
    }

    [Test]
    public void TestReadmeShowcaseSectionMatchesGoldFiles()
    {
        var readme   = Path.Combine(RepoRoot(), "README.md");
        var sections = DocsGenerator.ParseSections(ReadText(readme));
        var showcase = sections.FirstOrDefault(section => section.Name == DocsGenerator.ReadmeShowcaseTag);

        Assert.That(showcase, Is.Not.Null,
            $"README.md has no '{DocsGenerator.ReadmeShowcaseTag}' section - mark the showcase code block with hidden tags");

        // The showcase block must be exactly the gold files of the README_SHOWCASE_* pairs -
        // the same resources the ShowcaseFormattingTest gold comparisons verify.
        foreach (var key in ExampleSources.ShowcaseKeys())
        {
            Assert.That(showcase!.Content, Does.Contain(DocsGenerator.ShowcaseBody(key)),
                $"README.md '{DocsGenerator.ReadmeShowcaseTag}' section does not contain the gold content of '{key}'");
        }
    }

    [Test]
    public void TestTaggedSectionsAreByteIdenticalToGeneratorOutput()
    {

        var files = TaggedMarkdownFiles();

        Assert.That(files, Is.Not.Empty,
            "no Markdown file in the repo root/docs contains alignator sections - README.md must contain at least one");

        foreach (var file in files)
        {

            var text     = ReadText(file);
            var sections = DocsGenerator.ParseSections(text);

            foreach (var section in sections)
            {

                Assert.That(DocsGenerator.SupportedTags(), Does.Contain(section.Name),
                    $"unknown alignator tag '{section.Name}' in '{file}' - supported tags: {string.Join(", ", DocsGenerator.SupportedTags())}");
            }

            var rendered = DocsGenerator.WithSectionsRendered(text);

            Assert.That(rendered, Is.EqualTo(text),
                $"'{file}' has stale alignator sections - regenerate them by running the tests with ALIGNATOR_REGENERATE_DOCS=1");

            var expectedBytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(rendered);

            Assert.That(File.ReadAllBytes(file), Is.EqualTo(expectedBytes),
                $"'{file}' is not byte-identical (UTF-8) to the generator output - regenerate it by running the tests with ALIGNATOR_REGENERATE_DOCS=1");
        }
    }
}
