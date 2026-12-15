using System.Collections.Generic;
using NUnit.Framework;
using TBN.Alignator.Helpers;
using TBN.Alignator.Tests.Examples;

namespace TBN.Alignator.Tests.CodeFormatter.CSharp.AlignArguments;

/// <summary>
///     Guards the shared example sources:
///     every example key of <see cref="ExampleSources.AllExampleKeys"/> - every public field of
///     <see cref="AlignatorSettingsKey"/>, the built-in <c>INT_ALIGN_INVOCATIONS</c> switch and the
///     README showcase keys - must have a loadable, non-empty <c>Examples/&lt;KEY&gt;.cs</c> (before)
///     and <c>Examples/&lt;KEY&gt;.cs.gold</c> (after) pair embedded in the main Alignator assembly
///     (loaded via <see cref="AlignatorExamples"/>), so the settings page, the tests and the
///     Examples.md generator all read the same files.
/// </summary>
[TestFixture]
public class ExampleResourcesTest
{
    public static IEnumerable<string> ExampleKeys()
    {
        return ExampleSources.AllExampleKeys();
    }

    [TestCaseSource(nameof(ExampleKeys))]
    public void TestExampleResourcesExist(string key)
    {
        // GetBefore/GetAfter throw a FileNotFoundException naming the missing resource.
        Assert.DoesNotThrow(() => AlignatorExamples.GetBefore(key), $"Missing 'before' example for '{key}'");
        Assert.DoesNotThrow(() => AlignatorExamples.GetAfter(key),  $"Missing 'after' example for '{key}'");
        Assert.That(AlignatorExamples.GetBefore(key), Is.Not.Empty, $"'before' example of '{key}' is empty");
        Assert.That(AlignatorExamples.GetAfter(key),  Is.Not.Empty, $"'after' example of '{key}' is empty");
    }
}
