using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JetBrains.Application.Settings;
using JetBrains.ReSharper.Psi.EditorConfig;
using NUnit.Framework;

namespace TBN.Alignator.Tests.Examples;

/// <summary>
///     Shared helpers for the Markdown doc generators and their freshness tests:
///     the pinned CRLF newline (the repo's Markdown files use CRLF), the code-block/line
///     builders, the <see cref="AlignatorSettingsKey"/> field lookup, the repo-root lookup
///     and UTF-8-without-BOM file I/O - so the byte-identical comparisons match exactly.
/// </summary>
public static class MdTestUtil
{
    // The repo's Markdown files use CRLF; pin it so the generator output is platform independent.
    public const           string   NewLine   = "\r\n";
    public static readonly Encoding Utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    public static void Line(StringBuilder sb, string text)
    {
        sb.Append(text).Append(NewLine);
    }

    /// <summary>
    ///     Drops the trailing newline a <see cref="Line"/> call appended -
    ///     the caller (a tag block) adds it back, so generated sections carry no trailing newline.
    /// </summary>
    public static void TrimTrailingNewLine(StringBuilder sb)
    {
        sb.Length -= NewLine.Length;
    }

    public static void CodeBlock(StringBuilder sb, string heading, string code)
    {
        Line(sb, heading);
        Line(sb, "");
        Line(sb, "```csharp");
        sb.Append(code);
        // A gold resource has no trailing newline; keep the closing fence on its own line.
        if (!code.EndsWith("\n"))
        {
            sb.Append(NewLine);
        }

        Line(sb, "```");
    }

    public static FieldInfo Field(string key)
    {
        return typeof(AlignatorSettingsKey).GetField(key, BindingFlags.Public | BindingFlags.Instance)
               ?? throw new InvalidOperationException($"No public field '{key}' on {nameof(AlignatorSettingsKey)}.");
    }

    /// <summary>
    ///     The repo root (the directory containing both <c>docs</c> and <c>src</c>),
    ///     found by walking up from the test directory.
    /// </summary>
    public static string RepoRootFromTestDirectory()
    {
        return ExampleSources.FindRepoRoot(TestContext.CurrentContext.TestDirectory);
    }

    // Reads the file as UTF-8 without a BOM, so byte comparisons match the generator output exactly.
    public static string ReadTextNoBom(string path)
    {
        return Utf8NoBom.GetString(File.ReadAllBytes(path));
    }

    public static void WriteTextNoBom(string path, string text)
    {
        File.WriteAllText(path, text, Utf8NoBom);
    }

    /// <summary>The .editorconfig alias of a settings key, from its [EditorConfigEntryAlias] attribute.</summary>
    public static string EditorConfigAlias(string key)
    {
        return Field(key).GetCustomAttribute<EditorConfigEntryAliasAttribute>()?.Alias
               ?? throw new InvalidOperationException($"Field '{key}' has no EditorConfigEntryAlias attribute.");
    }

    /// <summary>
    ///     The full .editorconfig key (prefix from [EditorConfigKey] on <see cref="AlignatorSettingsKey"/>,
    ///     e.g. <c>csharp_alignator_align_function_arguments</c>); the built-in switch keeps its platform key.
    /// </summary>
    public static string EditorConfigKeyOf(string key)
    {
        if (key == ExampleSources.BuiltInSwitchKey) return "int_align_invocations";

        var prefix = typeof(AlignatorSettingsKey).GetCustomAttributesData()
                         .FirstOrDefault(data => data.AttributeType.Name == "EditorConfigKeyAttribute")
                         ?.ConstructorArguments.FirstOrDefault().Value as string
                     ?? throw new InvalidOperationException($"{nameof(AlignatorSettingsKey)} has no EditorConfigKey attribute.");

        return prefix + "_" + EditorConfigAlias(key);
    }

    /// <summary>The .editorconfig value text of a settings value: true/false for bool, snake_case for enums.</summary>
    public static string ValueText(object value)
    {
        return value switch
        {
            bool b => b ? "true" : "false",
            Enum e => ToSnakeCase(e.ToString()),
            _      => value.ToString() ?? "",
        };
    }

    /// <summary>The raw [SettingsEntry] default value of a key (false for the built-in switch).</summary>
    public static object RawDefaultValue(string key)
    {
        if (key == ExampleSources.BuiltInSwitchKey) return false;

        return Field(key).GetCustomAttribute<SettingsEntryAttribute>()?.DefaultValue
               ?? throw new InvalidOperationException($"Field '{key}' has no SettingsEntry attribute.");
    }

    /// <summary>The .editorconfig value text of a key's default, from its [SettingsEntry] default.</summary>
    public static string DefaultValueOf(string key)
    {
        return ValueText(RawDefaultValue(key));
    }

    /// <summary>All valid values of a key as .editorconfig value texts, default first, declaration order after.</summary>
    public static IReadOnlyList<string> ValuesOf(string key)
    {
        var fieldType = key == ExampleSources.BuiltInSwitchKey ? typeof(bool) : Field(key).FieldType;

        var values = fieldType == typeof(bool)
            ? new[] { "false", "true" }
            : fieldType.IsEnum
                ? Enum.GetValues(fieldType).Cast<object>().Select(ValueText).ToArray()
                : throw new InvalidOperationException($"Field '{key}' is neither bool nor enum.");

        // Order: default first, then the space_after_* variants, then the rest in declaration order.
        var defaultValue = DefaultValueOf(key);
        return values
            .OrderBy(value => value == defaultValue ? 0 : value.StartsWith("space_after", StringComparison.Ordinal) ? 1 : 2)
            .ToArray();
    }

    /// <summary>The first non-default value of a key - the one the README example shows.</summary>
    public static string DemonstratedValueOf(string key)
    {
        var defaultValue = DefaultValueOf(key);
        return ValuesOf(key).First(value => value != defaultValue);
    }

    public static string ToSnakeCase(string name)
    {
        var sb = new StringBuilder();

        foreach (var ch in name)
        {
            if (char.IsUpper(ch) && sb.Length > 0) sb.Append('_');

            sb.Append(char.ToLowerInvariant(ch));
        }

        return sb.ToString();
    }
}
