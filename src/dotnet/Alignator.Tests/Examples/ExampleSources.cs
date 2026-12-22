using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using TBN.Alignator.Helpers;

namespace TBN.Alignator.Tests.Examples;

/// <summary>
///     The example keys and the temp-dir materialization shared by the example tests:
///     the <c>Examples/&lt;KEY&gt;.cs</c> (before) and <c>.cs.gold</c> (after) pairs are embedded as
///     resources in the main Alignator assembly (loaded via <see cref="AlignatorExamples"/>) -
///     one pair per public field of <see cref="AlignatorSettingsKey"/>, plus one for the built-in
///     <c>INT_ALIGN_INVOCATIONS</c> switch, plus the <see cref="ShowcaseKeys"/> README showcase
///     scenarios - one shared 'before' and one gold per scenario.
/// </summary>
public static class ExampleSources
{
    public const string BuiltInSwitchKey = "INT_ALIGN_INVOCATIONS";

    // The README/docs showcase scenarios in display order - one gold per scenario.
    // All scenarios share the single 'before' of SharedShowcaseBeforeKey, so the README
    // blocks and the Examples.md showcase can never drift apart (guarded by ExampleResourcesTest).
    public const string SharedShowcaseBeforeKey = "README_SHOWCASE_DEFAULT";

    private static readonly string[] ShowcaseKeyNames =
    {
        "README_SHOWCASE_DEFAULT",
        "README_SHOWCASE_RECOMMENDED",
    };

    // Combined examples: plain KEY.cs / KEY.cs.gold pairs (like the showcase pairs) that show one
    // setting combined with another - rendered into docs/Examples.md as '#### Combined:' blocks
    // after the matching setting's section, and gold-tested in ExampleFormattingTest.
    public const string CombinedKeyPrefix = "COMBINED_";

    private static readonly string[] CombinedKeyNames =
    {
        "COMBINED_CONSTRUCTOR_ARGUMENTS_FIRST",
        "COMBINED_FUNCTION_ARGUMENTS_FIRST",
        "COMBINED_OBJECT_INITIALIZER_CLOSING_BRACES",
        "COMBINED_OBJECT_INITIALIZER_OPENING_BRACES",
    };

    /// <summary>
    ///     The combined example keys in display order.
    /// </summary>
    public static IEnumerable<string> CombinedKeys()
    {
        return CombinedKeyNames;
    }

    /// <summary>
    ///     The settings key a combined example is rendered after in docs/Examples.md
    ///     (COMBINED_CONSTRUCTOR_ARGUMENTS_FIRST renders after ALIGN_CONSTRUCTOR_ARGUMENTS_FIRST).
    /// </summary>
    public static readonly IReadOnlyDictionary<string, string> CombinedToSettingKey =
        new Dictionary<string, string>
        {
            ["COMBINED_CONSTRUCTOR_ARGUMENTS_FIRST"]        = "ALIGN_CONSTRUCTOR_ARGUMENTS_FIRST",
            ["COMBINED_FUNCTION_ARGUMENTS_FIRST"]           = "ALIGN_FUNCTION_ARGUMENTS_FIRST",
            ["COMBINED_OBJECT_INITIALIZER_CLOSING_BRACES"]   = "ALIGN_OBJECT_INITIALIZER_CLOSING_BRACES",
            ["COMBINED_OBJECT_INITIALIZER_OPENING_BRACES"]   = "ALIGN_OBJECT_INITIALIZER_OPENING_BRACES",
        };

    /// <summary>
    ///     The settings each combined example enables, as (key, value) pairs - the same pairs the
    ///     ExampleFormattingTest sets via [TestSetting] and docs/Examples.md shows in the
    ///     '#### Combined:' settings fence, so test and docs can never drift apart.
    /// </summary>
    public static readonly IReadOnlyDictionary<string, (string Key, object Value)[]> CombinedScenarioSettings =
        new Dictionary<string, (string, object)[]>
        {
            ["COMBINED_CONSTRUCTOR_ARGUMENTS_FIRST"] = new[]
            {
                ("ALIGN_CONSTRUCTOR_ARGUMENTS",       (object)AlignPosition.SpaceAfterComma),
                ("ALIGN_CONSTRUCTOR_ARGUMENTS_FIRST", (object)FirstArgumentPosition.SpaceAfterParenthese),
            },
            ["COMBINED_FUNCTION_ARGUMENTS_FIRST"] = new[]
            {
                ("ALIGN_FUNCTION_ARGUMENTS",      (object)AlignPosition.SpaceAfterComma),
                ("ALIGN_FUNCTION_ARGUMENTS_FIRST", (object)FirstArgumentPosition.SpaceAfterParenthese),
            },
            ["COMBINED_OBJECT_INITIALIZER_CLOSING_BRACES"] = new[]
            {
                ("ALIGN_OBJECT_INITIALIZER_CLOSING_BRACES", (object)true),
                ("ALIGN_OBJECT_INITIALIZER_ASSIGNMENTS",    (object)true),
            },
            ["COMBINED_OBJECT_INITIALIZER_OPENING_BRACES"] = new[]
            {
                ("ALIGN_OBJECT_INITIALIZER_OPENING_BRACES", (object)OpeningBracePosition.SpaceAfterBrace),
                ("ALIGN_OBJECT_INITIALIZER_ASSIGNMENTS",    (object)true),
                ("ALIGN_OBJECT_INITIALIZER_CLOSING_BRACES", (object)true),
            },
        };

    /// <summary>
    ///     The README showcase example keys in display order.
    /// </summary>
    public static IEnumerable<string> ShowcaseKeys()
    {
        return ShowcaseKeyNames;
    }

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
    ///     The Alignator settings keys only - every public field of <see cref="AlignatorSettingsKey"/>
    ///     (alphabetical), without the built-in switch.
    /// </summary>
    public static IEnumerable<string> AlignatorSettingKeys()
    {
        return SettingKeys().Where(key => key != BuiltInSwitchKey);
    }

    /// <summary>
    ///     The keys in documentation order: the built-in switch first, then the settings keys alphabetically.
    /// </summary>
    public static IEnumerable<string> SettingKeysInDocumentationOrder()
    {
        return new[] { BuiltInSwitchKey }.Concat(AlignatorSettingKeys());
    }

    /// <summary>
    ///     Every (settings key, value) pair - each value of every setting key, default first.
    ///     The per-value gold resources are <c>&lt;KEY&gt;.&lt;value&gt;.cs.gold</c>; the shared
    ///     before resource is <c>&lt;KEY&gt;.cs</c>.
    /// </summary>
    public static IEnumerable<(string Key, string Value)> SettingKeyValues()
    {
        foreach (var key in SettingKeys())
        {
            foreach (var value in MdTestUtil.ValuesOf(key))
            {
                yield return (key, value);
            }
        }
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

    /// <summary>
    ///     Materializes the embedded example pairs of <paramref name="keys"/> into a temp directory
    ///     (with its own nuget.config pointing at the repo-local packages folder) and returns the
    ///     directory - the formatter test framework resolves test data on the real file system,
    ///     so <c>RelativeTestDataPath</c> points there and the embedded resources stay the
    ///     single source of truth.
    /// </summary>
    public static string MaterializeExamples(string testDataBase, IEnumerable<string> keys, string tempDirName)
    {
        var repoRoot    = FindRepoRoot(testDataBase).Replace('\\', '/');
        // The process id keeps parallel test runs on the same machine from racing on the temp dir.
        var root        = Path.Combine(Path.GetTempPath(), tempDirName + "." + Process.GetCurrentProcess().Id);
        var examplesDir = Path.Combine(root,               "Examples");
        Directory.CreateDirectory(examplesDir);
        // nuget.config next to the materialized data, so the framework's NuGet restore
        // resolves the same repo-local packages folder and feeds as the regular test data.
        File.WriteAllText(Path.Combine(root, "nuget.config"),
            "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + Environment.NewLine +
            "<configuration>" + Environment.NewLine +
            "  <config>" + Environment.NewLine +
            "    <add key=\"repositorypath\" value=\"" + repoRoot + "/packages\" />" + Environment.NewLine +
            "  </config>" + Environment.NewLine +
            "  <packageSources>" + Environment.NewLine +
            "    <clear />" + Environment.NewLine +
            "    <add key=\"resharper-platform\" value=\"https://resharper-platform.jetbrains.com/api/v2/\" />" + Environment.NewLine +
            "    <add key=\"nuget.org\" value=\"https://www.nuget.org/api/v2/\" />" + Environment.NewLine +
            "  </packageSources>" + Environment.NewLine +
            "</configuration>" + Environment.NewLine);
        foreach (var key in keys)
        {
            if (key.StartsWith("README_SHOWCASE_", StringComparison.Ordinal))
            {
                // Showcase pairs are plain KEY.cs / KEY.cs.gold; every scenario formats the
                // same shared 'before' (SharedShowcaseBeforeKey), only the gold differs.
                File.WriteAllText(Path.Combine(examplesDir, key + ".cs"),      AlignatorExamples.GetBefore(SharedShowcaseBeforeKey));
                File.WriteAllText(Path.Combine(examplesDir, key + ".cs.gold"), AlignatorExamples.GetAfter(key));
            }
            else if (key.StartsWith(CombinedKeyPrefix, StringComparison.Ordinal))
            {
                // Combined pairs are plain KEY.cs / KEY.cs.gold with their own 'before'.
                File.WriteAllText(Path.Combine(examplesDir, key + ".cs"),      AlignatorExamples.GetBefore(key));
                File.WriteAllText(Path.Combine(examplesDir, key + ".cs.gold"), AlignatorExamples.GetAfter(key));
            }
            else
            {
                // Setting keys expand to one test-data pair per value: KEY_value.cs (the shared
                // before) and KEY_value.cs.gold (the per-value after resource KEY.value.cs.gold).
                var before = AlignatorExamples.GetBefore(key);

                foreach (var value in MdTestUtil.ValuesOf(key))
                {
                    var fileBase = key + "_" + value;
                    File.WriteAllText(Path.Combine(examplesDir, fileBase + ".cs"),      before);
                    File.WriteAllText(Path.Combine(examplesDir, fileBase + ".cs.gold"), AlignatorExamples.GetAfter(key, value));
                }
            }
        }

        return examplesDir;
    }

    /// <summary>
    ///     A relative path from <paramref name="fromDir"/> to <paramref name="toDir"/> ('../' segments),
    ///     for <c>RelativeTestDataPath</c>. Falls back to the absolute <paramref name="toDir"/>
    ///     when the two directories are on different drives.
    /// </summary>
    public static string MakeRelativePath(string fromDir, string toDir)
    {
        var fromParts = fromDir.Replace('\\', '/').Split('/');
        var toParts   = toDir.Replace('\\', '/').Split('/');
        if (!string.Equals(fromParts[0], toParts[0], StringComparison.OrdinalIgnoreCase))
        {
            return toDir;
        }

        var common = 0;
        while (common < fromParts.Length && common < toParts.Length && string.Equals(fromParts[common], toParts[common], StringComparison.OrdinalIgnoreCase))
        {
            common++;
        }

        var sb = new StringBuilder();
        for (var i = common; i < fromParts.Length; i++)
        {
            sb.Append("../");
        }

        for (var i = common; i < toParts.Length; i++)
        {
            sb.Append(toParts[i]).Append('/');
        }

        return sb.ToString().TrimEnd('/');
    }
}
