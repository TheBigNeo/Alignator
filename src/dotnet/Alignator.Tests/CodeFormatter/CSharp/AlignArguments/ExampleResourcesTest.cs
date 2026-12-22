using NUnit.Framework;
using TBN.Alignator.Helpers;
using TBN.Alignator.Tests.Examples;

namespace TBN.Alignator.Tests.CodeFormatter.CSharp.AlignArguments;

/// <summary>
///     Guards the shared example sources embedded in the main Alignator assembly
///     (loaded via <see cref="AlignatorExamples"/>), so the settings page, the tests and the
///     Examples.md generator all read the same files:
///     every README showcase scenario has its own <c>&lt;KEY&gt;.cs.gold</c> after while all scenarios
///     share the single 'before' of <see cref="ExampleSources.SharedShowcaseBeforeKey"/>, and every
///     (settings key, value) pair of <see cref="ExampleSources.SettingKeyValues"/> must have the
///     shared <c>&lt;KEY&gt;.cs</c> before plus a <c>&lt;KEY&gt;.&lt;value&gt;.cs.gold</c> after.
/// </summary>
[TestFixture]
public class ExampleResourcesTest
{
    [TestCaseSource(typeof(ExampleSources), nameof(ExampleSources.ShowcaseKeys))]
    public void TestShowcaseResourcesExist(string key)
    {
        // All showcase scenarios format the one shared 'before'; only the gold differs per scenario.
        AssertExampleResourcesExist(ExampleSources.SharedShowcaseBeforeKey, key, null);
    }

    [TestCaseSource(typeof(ExampleSources), nameof(ExampleSources.CombinedKeys))]
    public void TestCombinedResourcesExist(string key)
    {
        AssertExampleResourcesExist(key, key, null);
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

    [TestCaseSource(typeof(ExampleSources), nameof(ExampleSources.SettingKeyValues))]
    public void TestSettingValueResourcesExist((string Key, string Value) pair)
    {
        var (key, value) = pair;
        AssertExampleResourcesExist(key, key, value);
    }

    // The 'before'/'after' resources of one example must exist and be non-empty -
    // GetBefore/GetAfter throw a FileNotFoundException naming the missing resource.
    // A null afterValue selects the plain <KEY>.cs.gold overload instead of <KEY>.<value>.cs.gold.
    private static void AssertExampleResourcesExist(string beforeKey, string afterKey, string afterValue)
    {
        Assert.DoesNotThrow(() => AlignatorExamples.GetBefore(beforeKey), $"Missing 'before' example for '{beforeKey}'");
        Assert.That(AlignatorExamples.GetBefore(beforeKey),               Is.Not.Empty, $"'before' example of '{beforeKey}' is empty");

        if (afterValue == null)
        {
            Assert.DoesNotThrow(() => AlignatorExamples.GetAfter(afterKey), $"Missing 'after' example for '{afterKey}'");
            Assert.That(AlignatorExamples.GetAfter(afterKey),               Is.Not.Empty, $"'after' example of '{afterKey}' is empty");
        }
        else
        {
            Assert.DoesNotThrow(() => AlignatorExamples.GetAfter(afterKey, afterValue), $"Missing '{afterValue}' example for '{afterKey}'");
            Assert.That(AlignatorExamples.GetAfter(afterKey,               afterValue), Is.Not.Empty, $"'{afterValue}' example of '{afterKey}' is empty");
        }
    }
}
