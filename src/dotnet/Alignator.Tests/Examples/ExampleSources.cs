using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace TBN.Alignator.Tests.Examples;

/// <summary>
///     Loads the shared example sources:
///     the <c>TBN.Alignator.Examples.&lt;KEY&gt;.cs</c> (before) and <c>.cs.gold</c> (after) pairs
///     embedded as resources in the main Alignator assembly -
///     one pair per public field of <see cref="AlignatorSettingsKey"/>,
///     plus one for the built-in <c>INT_ALIGN_INVOCATIONS</c> switch.
/// </summary>
public static class ExampleSources
{
    public const string ResourcePrefix = "TBN.Alignator.Examples.";

    public const string BuiltInSwitchKey = "INT_ALIGN_INVOCATIONS";

    // The README showcase scenarios in display order - one pair per scenario,
    // rendered into the 'readme-showcase' section of README.md and the showcase
    // section of docs/Examples.md (there with @formatter directive lines).
    private static readonly string[] ShowcaseKeyNames =
    {
        "README_SHOWCASE_DEFAULT",
        "README_SHOWCASE_SPACE_BEFORE_COMMA",
        "README_SHOWCASE_FIRST_SPACE_BEFORE_PAREN",
        "README_SHOWCASE_FIRST_SPACE_AFTER_PAREN",
        "README_SHOWCASE_COMBINED",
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
        var root        = Path.Combine(Path.GetTempPath(), tempDirName);
        var examplesDir = Path.Combine(root,               "Examples");
        Directory.CreateDirectory(examplesDir);

        // nuget.config next to the materialized data, so the framework's NuGet restore
        // resolves the same repo-local packages folder as the regular test data.
        File.WriteAllText(Path.Combine(root, "nuget.config"),
            "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + Environment.NewLine +
            "<configuration>" + Environment.NewLine +
            "  <config>" + Environment.NewLine +
            "    <add key=\"repositorypath\" value=\"" + repoRoot + "/packages\" />" + Environment.NewLine +
            "  </config>" + Environment.NewLine +
            "</configuration>" + Environment.NewLine);

        foreach (var key in keys)
        {
            foreach (var suffix in new[] { ".cs", ".cs.gold" })
            {
                using var resource = OpenExample(key, suffix);
                using var file     = File.Create(Path.Combine(examplesDir, key + suffix));
                resource.CopyTo(file);
            }
        }

        return examplesDir;
    }

    /// <summary>
    ///     A relative path from <paramref name="fromDir"/> to <paramref name="toDir"/> ('../' segments),
    ///     for <c>RelativeTestDataPath</c>.
    /// </summary>
    public static string MakeRelativePath(string fromDir, string toDir)
    {
        var fromParts = fromDir.Replace('\\', '/').Split('/');
        var toParts   = toDir.Replace('\\', '/').Split('/');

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
