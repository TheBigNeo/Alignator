using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
    [OneTimeSetUp]
    public void RegenerateDocsIfRequested()
    {
        if (Environment.GetEnvironmentVariable("ALIGNATOR_REGENERATE_DOCS") == "1")
        {
            foreach (var file in TaggedMarkdownFiles())
            {
                var text     = MdTestUtil.ReadTextNoBom(file);
                var rendered = DocsGenerator.WithSectionsRendered(text);
                if (rendered != text)
                {
                    MdTestUtil.WriteTextNoBom(file, rendered);
                }
            }
        }
    }

    private static List<string> TaggedMarkdownFiles()
    {
        var root = MdTestUtil.RepoRootFromTestDirectory();
        var candidates = Directory.GetFiles(root, "*.md", SearchOption.TopDirectoryOnly)
            .Concat(Directory.GetFiles(Path.Combine(root, "docs"), "*.md", SearchOption.AllDirectories));
        return candidates
            .Where(file => DocsGenerator.ParseSections(MdTestUtil.ReadTextNoBom(file)).Count > 0)
            .OrderBy(file => file, StringComparer.Ordinal)
            .ToList();
    }

    [Test]
    public void TestReadmeContainsAlignatorSections()
    {
        var readme = Path.Combine(MdTestUtil.RepoRootFromTestDirectory(), "README.md");
        Assert.That(File.Exists(readme), Is.True, $"Missing '{readme}'");
        Assert.That(DocsGenerator.ParseSections(MdTestUtil.ReadTextNoBom(readme)).Count, Is.GreaterThan(0),
            $"no alignator sections found in README.md - mark the generated sections with hidden tags on their own lines " +
            $"('{DocsGenerator.TagPrefix}readme-showcase-recommended{DocsGenerator.TagSuffix}' ... '{DocsGenerator.CloseTagPrefix}readme-showcase-recommended{DocsGenerator.TagSuffix}')");
    }

    [Test]
    public void TestReadmeShowcaseSectionsMatchGoldFiles()
    {
        var readme   = Path.Combine(MdTestUtil.RepoRootFromTestDirectory(), "README.md");
        var sections = DocsGenerator.ParseSections(MdTestUtil.ReadTextNoBom(readme));

        // Every 'readme-showcase-*' tag must exist in README.md and contain exactly the gold
        // content of its README_SHOWCASE_* pair - the same resources the ShowcaseFormattingTest
        // gold comparisons verify.
        foreach (var pair in DocsGenerator.ReadmeShowcaseTags)
        {
            var tag  = pair.Key;
            var key  = pair.Value;
            var section = sections.FirstOrDefault(candidate => candidate.Name == tag);
            Assert.That(section, Is.Not.Null,
                $"README.md has no '{tag}' section - mark the showcase code block with hidden tags");
            Assert.That(section!.Content, Is.EqualTo(DocsGenerator.RenderSection(tag)),
                $"README.md '{tag}' section does not match the gold content of '{key}'");
        }
    }

    [Test]
    public void TestTaggedSectionsAreByteIdenticalToGeneratorOutput()
    {
        var files = TaggedMarkdownFiles();
        Assert.That(files, Is.Not.Empty, "no Markdown file in the repo root/docs contains alignator sections - README.md must contain at least one");
        foreach (var file in files)
        {
            var text     = MdTestUtil.ReadTextNoBom(file);
            var sections = DocsGenerator.ParseSections(text);
            foreach (var section in sections)
            {
                Assert.That(DocsGenerator.SupportedTags(), Does.Contain(section.Name),
                    $"unknown alignator tag '{section.Name}' in '{file}' - supported tags: {string.Join(", ", DocsGenerator.SupportedTags())}");
            }

            var rendered = DocsGenerator.WithSectionsRendered(text);
            Assert.That(rendered, Is.EqualTo(text),
                $"'{file}' has stale alignator sections - regenerate them by running the tests with ALIGNATOR_REGENERATE_DOCS=1");
            var expectedBytes = MdTestUtil.Utf8NoBom.GetBytes(rendered);
            Assert.That(File.ReadAllBytes(file), Is.EqualTo(expectedBytes),
                $"'{file}' is not byte-identical (UTF-8) to the generator output - regenerate it by running the tests with ALIGNATOR_REGENERATE_DOCS=1");
        }
    }
}
