using System;
using System.Reflection;
using System.Text;
using JetBrains.Application.Settings;
using JetBrains.ReSharper.Psi.EditorConfig;

namespace TBN.Alignator.Tests.Examples;

/// <summary>
///     Renders <c>docs/Examples.md</c> (Alignator#16, phase 2): one section per example key -
///     the built-in <c>INT_ALIGN_INVOCATIONS</c> switch first, then every public field of
///     <see cref="AlignatorSettingsKey"/> alphabetically - with the key name, its .editorconfig
///     alias (<see cref="EditorConfigEntryAliasAttribute"/>) and its settings-UI text
///     (<see cref="SettingsEntryAttribute"/>), followed by the before/after example loaded from
///     the embedded <c>TBN.Alignator.Examples.&lt;KEY&gt;.cs</c> / <c>.cs.gold</c> resources of the
///     Alignator assembly, so the document always mirrors the single source of truth.
/// </summary>
public static class ExamplesMdGenerator
{
    // The repo's Markdown files use CRLF; pin it so the output is platform independent.
    private const string NewLine = "\r\n";

    public static string Generate()
    {
        var sb = new StringBuilder();

        Line(sb, "# Alignator Examples");
        Line(sb, "");
        Line(sb, "One before/after code example per Alignator setting, taken from the embedded resources");
        Line(sb, "`TBN.Alignator.Examples.<KEY>.cs` (before) and `TBN.Alignator.Examples.<KEY>.cs.gold` (after)");
        Line(sb, "in the Alignator assembly - the single source of truth shared by the settings page,");
        Line(sb, "the tests and this document.");
        Line(sb, "");
        Line(sb, "This file is generated - do not edit it by hand. To regenerate it from the embedded");
        Line(sb, "resources, run the tests with the environment variable `ALIGNATOR_REGENERATE_EXAMPLES_MD=1`:");
        Line(sb, "");
        Line(sb, "    dotnet test src/dotnet/Alignator.Tests/Alignator.Tests.csproj --filter \"FullyQualifiedName~ExamplesMdTest\"");
        Line(sb, "");

        var first = true;

        foreach (var key in ExampleSources.SettingKeysInDocumentationOrder())
        {
            if (!first) Line(sb, "");

            first = false;
            Section(sb, key);
        }

        return sb.ToString();
    }

    /// <summary>
    ///     The .editorconfig key of an example key: the <see cref="EditorConfigEntryAliasAttribute"/>
    ///     alias of the matching <see cref="AlignatorSettingsKey"/> field, or the built-in
    ///     <c>int_align_invocations</c> switch for <see cref="ExampleSources.BuiltInSwitchKey"/>.
    /// </summary>
    public static string EditorConfigAlias(string key)
    {
        if (key == ExampleSources.BuiltInSwitchKey) return "int_align_invocations";

        return Field(key).GetCustomAttribute<EditorConfigEntryAliasAttribute>()?.Alias
               ?? throw new InvalidOperationException($"Field '{key}' has no EditorConfigEntryAlias attribute.");
    }

    /// <summary>
    ///     The settings-UI text of an example key: the <see cref="SettingsEntryAttribute"/>
    ///     description of the matching <see cref="AlignatorSettingsKey"/> field, or a fixed
    ///     text for the built-in switch.
    /// </summary>
    public static string SettingsUiText(string key)
    {
        if (key == ExampleSources.BuiltInSwitchKey)
        {
            return "Align invocations (built-in ReSharper switch - required for every Alignator alignment)";
        }

        return Field(key).GetCustomAttribute<SettingsEntryAttribute>()?.Description
               ?? throw new InvalidOperationException($"Field '{key}' has no SettingsEntry attribute.");
    }

    private static FieldInfo Field(string key)
    {
        return typeof(AlignatorSettingsKey).GetField(key, BindingFlags.Public | BindingFlags.Instance)
               ?? throw new InvalidOperationException($"No public field '{key}' on {nameof(AlignatorSettingsKey)}.");
    }

    private static void Section(StringBuilder sb, string key)
    {
        Line(sb, "## " + key);
        Line(sb, "");
        Line(sb, "- .editorconfig key: `" + EditorConfigAlias(key) + "`");
        Line(sb, "- Settings UI text: " + SettingsUiText(key));
        Line(sb, "");
        CodeBlock(sb, "### Before", ExampleSources.ReadExample(key, ".cs"));
        Line(sb, "");
        CodeBlock(sb, "### After", ExampleSources.ReadExample(key, ".cs.gold"));
    }

    private static void CodeBlock(StringBuilder sb, string heading, string code)
    {
        Line(sb, heading);
        Line(sb, "");
        Line(sb, "```csharp");
        sb.Append(code);

        // A gold resource has no trailing newline; keep the closing fence on its own line.
        if (!code.EndsWith("\n")) sb.Append(NewLine);

        Line(sb, "```");
    }

    private static void Line(StringBuilder sb, string text)
    {
        sb.Append(text).Append(NewLine);
    }
}
