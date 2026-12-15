using System;
using System.Collections.Generic;
using System.IO;
using JetBrains.ReSharper.FeaturesTestFramework.Formatter;
using JetBrains.ReSharper.Psi.CSharp;
using JetBrains.TestFramework.Utils;
using NUnit.Framework;
using TBN.Alignator.Tests.Examples;

namespace TBN.Alignator.Tests.CodeFormatter.CSharp.AlignArguments;

/// <summary>
///     Base class for the gold-comparison tests over the embedded example resources
///     (<c>Examples/&lt;KEY&gt;.cs</c> / <c>.cs.gold</c> pairs of the main Alignator project):
///     the pairs are materialized into a temp directory (see <see cref="ExampleSources.MaterializeExamples"/>)
///     because the test framework resolves test data on the real file system, and
///     <see cref="RelativeTestDataPath"/> points there - the embedded resources stay the
///     single source of truth, nothing is copied in the repo.
///     One test per key: the method name <c>Test&lt;KEY&gt;</c> makes <c>DoNamedTest2()</c>
///     pick the <c>&lt;KEY&gt;.cs</c> / <c>&lt;KEY&gt;.cs.gold</c> pair.
/// </summary>
public abstract class MaterializedExamplesTestBase : CodeFormatterWithExplicitSettingsTestBase<CSharpLanguage>
{
    private string? myExamplesDir;

    /// <summary>The example keys this fixture formats (one test method per key).</summary>
    protected abstract IEnumerable<string> ExampleKeys { get; }

    /// <summary>The temp directory name for the materialized pairs.</summary>
    protected abstract string TempDirName { get; }

    private static     string TestDataBase         => TestUtil.GetTestDataPathBase(typeof(MaterializedExamplesTestBase).Assembly).FullPath;
    private            string ExamplesDir          => myExamplesDir ??= ExampleSources.MaterializeExamples(TestDataBase, ExampleKeys, TempDirName);
    protected override string RelativeTestDataPath => ExampleSources.MakeRelativePath(TestDataBase, ExamplesDir);

    [OneTimeTearDown]
    public void RemoveMaterializedExamples()
    {
        try
        {
            if (Environment.GetEnvironmentVariable("ALIGNATOR_KEEP_EXAMPLES") != "1")
            {
                Directory.Delete(Path.GetDirectoryName(ExamplesDir)!, recursive: true);
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // best effort - the temp directory is recreated on the next run anyway
        }
    }
}
