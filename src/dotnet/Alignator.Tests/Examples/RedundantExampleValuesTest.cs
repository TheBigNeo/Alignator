using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TBN.Alignator.Helpers;

namespace TBN.Alignator.Tests.Examples;

/// <summary>
///     Guards against setting values that have no effect: every non-default value of every setting
///     must format its example to something different from the default (off / do_not_change) gold.
///     A value whose gold is byte-identical to the default gold should not be implemented as a
///     separate value - map it to the default instead. The keys and values are enumerated via
///     reflection over <see cref="AlignatorSettingsKey"/> and the golds are read via
///     <see cref="AlignatorExamples"/> (reflection over the embedded resources),
///     so the single source of truth stays the files under src/dotnet/Alignator/Examples/.
/// </summary>
[TestFixture]
public class RedundantExampleValuesTest
{
    [Test]
    public void TestNoValueFormatsIdenticallyToDefault()
    {
        var redundant = new List<string>();

        foreach (var key in ExampleSources.SettingKeys())
        {
            var defaultValue = MdTestUtil.DefaultValueOf(key);
            var defaultGold  = AlignatorExamples.GetAfter(key, defaultValue);

            foreach (var value in MdTestUtil.ValuesOf(key).Where(value => value != defaultValue))
            {
                var gold = AlignatorExamples.GetAfter(key, value);
                if (gold == defaultGold)
                {
                    redundant.Add(key + " = " + value);
                }
            }
        }

        Assert.That(redundant, Is.Empty,
            "These setting values format to exactly the same output as the default (off/do_not_change) value. " +
            "Values that have no effect should not be implemented as separate values - " +
            "map them to the default instead:" + MdTestUtil.NewLine + string.Join(MdTestUtil.NewLine, redundant));
    }
}
