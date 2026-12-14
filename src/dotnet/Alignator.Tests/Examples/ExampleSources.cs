using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace TBN.Alignator.Tests.Examples;

/// <summary>
///     Loads the shared example sources of Alignator#16 (phase 1):
///     the <c>TBN.Alignator.Examples.&lt;KEY&gt;.cs</c> (before) and <c>.cs.gold</c> (after) pairs
///     embedded as resources in the main Alignator assembly -
///     one pair per public field of <see cref="AlignatorSettingsKey"/>,
///     plus one for the built-in <c>INT_ALIGN_INVOCATIONS</c> switch.
/// </summary>
public static class ExampleSources
{
    public const string ResourcePrefix = "TBN.Alignator.Examples.";

    public const string BuiltInSwitchKey = "INT_ALIGN_INVOCATIONS";

    /// <summary>
    ///     Every example key: the public fields of <see cref="AlignatorSettingsKey"/> (alphabetical)
    ///     plus <see cref="BuiltInSwitchKey"/>.
    /// </summary>
    public static IEnumerable<string> SettingKeys()
    {
        return typeof(AlignatorSettingsKey)
            .GetFields(BindingFlags.Public | BindingFlags.Instance)
            .Select(field => field.Name)
            .Concat(new[] { BuiltInSwitchKey })
            .OrderBy(name => name);
    }

    /// <summary>
    ///     The keys in documentation order: the built-in switch first, then the settings keys alphabetically.
    /// </summary>
    public static IEnumerable<string> SettingKeysInDocumentationOrder()
    {
        return new[] { BuiltInSwitchKey }
            .Concat(SettingKeys().Where(key => key != BuiltInSwitchKey));
    }

    public static Stream OpenExample(string key, string suffix)
    {
        var resourceName = ResourcePrefix + key + suffix;
        var stream       = typeof(AlignatorSettingsKey).Assembly.GetManifestResourceStream(resourceName);

        if (stream == null)
        {
            throw new FileNotFoundException(
                $"Missing embedded resource '{resourceName}' in {typeof(AlignatorSettingsKey).Assembly.GetName().Name}.dll");
        }

        return stream;
    }

    public static string ReadExample(string key, string suffix)
    {
        using var stream = OpenExample(key, suffix);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    /// <summary>
    ///     Locates the repository root - the directory containing both <c>docs</c> and <c>src</c> -
    ///     by walking up from <paramref name="startDir"/>.
    /// </summary>
    public static string FindRepoRoot(string startDir)
    {
        var dir = new DirectoryInfo(startDir);

        while (dir != null)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "docs")) && Directory.Exists(Path.Combine(dir.FullName, "src")))
            {
                return dir.FullName;
            }

            dir = dir.Parent;
        }

        throw new DirectoryNotFoundException(
            $"Could not locate the repo root (the directory containing 'docs' and 'src') above '{startDir}'.");
    }
}
