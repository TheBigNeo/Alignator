using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;

namespace TBN.Alignator.Tests.CodeFormatter.CSharp.AlignArguments;

/// <summary>
///     Guards the shared example sources of Alignator#16 (phase 1):
///     every public field of <see cref="AlignatorSettingsKey"/> - plus the built-in
///     <c>INT_ALIGN_INVOCATIONS</c> switch - must have a loadable, non-empty
///     <c>Examples/&lt;KEY&gt;.cs</c> (before) and <c>Examples/&lt;KEY&gt;.cs.gold</c> (after)
///     pair as embedded resources in the main Alignator assembly,
///     so the settings page, the tests and the Examples.md generator all read the same files.
/// </summary>
[TestFixture]
public class ExampleResourcesTest
{
    private const string ResourcePrefix = "TBN.Alignator.Examples.";

    public static IEnumerable<string> SettingKeys()
    {
        return typeof(AlignatorSettingsKey)
          .GetFields(BindingFlags.Public | BindingFlags.Instance)
          .Select(field => field.Name)
          .Concat(new[] { "INT_ALIGN_INVOCATIONS" })
          .OrderBy(name => name);
    }

    [TestCaseSource(nameof(SettingKeys))]
    public void TestExampleResourcesExist(string key)
    {
        var assembly = typeof(AlignatorSettingsKey).Assembly;

        foreach (var suffix in new[] { ".cs", ".cs.gold" })
        {
            var resourceName = ResourcePrefix + key + suffix;

            using var stream = assembly.GetManifestResourceStream(resourceName);
            Assert.That(stream, Is.Not.Null,
                $"Missing embedded resource '{resourceName}' in {assembly.GetName().Name}.dll");

            using var reader = new StreamReader(stream);
            var content = reader.ReadToEnd();
            Assert.That(content, Is.Not.Empty,
                $"Embedded resource '{resourceName}' is empty");
        }
    }
}
