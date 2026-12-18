using NUnit.Framework;

using TBN.Alignator.Helpers;
using TBN.Alignator.Tests.Examples;

namespace TBN.Alignator.Tests.CodeFormatter.CSharp.AlignArguments;

/// <summary>
///     Guards the shared example sources embedded in the main Alignator assembly
///     (loaded via <see cref="AlignatorExamples"/>), so the settings page, the tests and the
///     Examples.md generator all read the same files:
///     every README showcase key must have a <c>&lt;KEY&gt;.cs</c> / <c>&lt;KEY&gt;.cs.gold</c> pair,
///     and every (settings key, value) pair of <see cref="ExampleSources.SettingKeyValues"/>
///     must have the shared <c>&lt;KEY&gt;.cs</c> before plus a <c>&lt;KEY&gt;.&lt;value&gt;.cs.gold</c> after.
/// </summary>
[TestFixture]
public class ExampleResourcesTest
{
    [TestCaseSource(typeof(ExampleSources), nameof(ExampleSources.ShowcaseKeys))]
    public void TestShowcaseResourcesExist(string key)
    {
        // GetBefore/GetAfter throw a FileNotFoundException naming the missing resource.
        Assert.DoesNotThrow(() => AlignatorExamples.GetBefore(key), $"Missing 'before' example for '{key}'");
        Assert.DoesNotThrow(() => AlignatorExamples.GetAfter(key),  $"Missing 'after' example for '{key}'");
        Assert.That(AlignatorExamples.GetBefore(key), Is.Not.Empty, $"'before' example of '{key}' is empty");
        Assert.That(AlignatorExamples.GetAfter(key),  Is.Not.Empty, $"'after' example of '{key}' is empty");
    }

    [TestCaseSource(typeof(ExampleSources), nameof(ExampleSources.CombinedKeys))]
    public void TestCombinedResourcesExist(string key)
    {
        Assert.DoesNotThrow(() => AlignatorExamples.GetBefore(key), $"Missing 'before' example for '{key}'");
        Assert.DoesNotThrow(() => AlignatorExamples.GetAfter(key),  $"Missing 'after' example for '{key}'");
        Assert.That(AlignatorExamples.GetBefore(key), Is.Not.Empty, $"'before' example of '{key}' is empty");
        Assert.That(AlignatorExamples.GetAfter(key),  Is.Not.Empty, $"'after' example of '{key}' is empty");
    }

    [Test]
    public void TestCombinedKeysMapToSettingKeys()
    {
        // Every combined key must render after an existing setting section in docs/Examples.md.
        foreach (var pair in ExampleSources.CombinedToSettingKey)
        {
            Assert.That(ExampleSources.SettingKeys(), Does.Contain(pair.Value),
                $"Combined key '{pair.Key}' maps to unknown setting key '{pair.Value}'");
            Assert.That(ExampleSources.CombinedScenarioSettings.Keys, Does.Contain(pair.Key),
                $"Combined key '{pair.Key}' has no scenario settings");
        }
    }

    [Test]
    public void TestShowcaseBeforeFilesAreIdentical()
    {
        // All README showcase scenarios format the same 'before' - the per-key .cs resources
        // must be identical copies of the shared one, so the documented blocks never drift apart.
        var shared = AlignatorExamples.GetBefore(ExampleSources.SharedShowcaseBeforeKey);
        foreach (var key in ExampleSources.ShowcaseKeys())
        {
            Assert.That(AlignatorExamples.GetBefore(key), Is.EqualTo(shared),
                $"The 'before' example of '{key}' differs from '{ExampleSources.SharedShowcaseBeforeKey}.cs' - " +
                "all showcase scenarios must share one 'before' file.");
        }
    }

    [TestCaseSource(typeof(ExampleSources), nameof(ExampleSources.SettingKeyValues))]
    public void TestSettingValueResourcesExist((string Key, string Value) pair)
    {
        var (key, value) = pair;

        Assert.DoesNotThrow(() => AlignatorExamples.GetBefore(key), $"Missing 'before' example for '{key}'");
        Assert.DoesNotThrow(() => AlignatorExamples.GetAfter(key, value), $"Missing '{value}' example for '{key}'");
        Assert.That(AlignatorExamples.GetBefore(key), Is.Not.Empty, $"'before' example of '{key}' is empty");
        Assert.That(AlignatorExamples.GetAfter(key, value), Is.Not.Empty, $"'{value}' example of '{key}' is empty");
    }
}
