using System.IO;
using NUnit.Framework;
using TBN.Alignator.Helpers;

namespace TBN.Alignator.Tests.Examples;

/// <summary>
///     Behavioral test for <see cref="AlignatorExamples"/>: an unknown example key must throw
///     <see cref="FileNotFoundException"/> instead of silently returning wrong content.
///     (Resource existence/non-emptiness for every key is guarded by ExampleResourcesTest.)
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
}
