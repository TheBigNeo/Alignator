using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using JetBrains.Application.Settings;
using JetBrains.ReSharper.Psi.EditorConfig;
using TBN.Alignator.Helpers;
using static TBN.Alignator.Tests.Examples.MdTestUtil;

namespace TBN.Alignator.Tests.Examples;

/// <summary>
///     Renders <c>docs/Examples.md</c>: one section per example key -
///     the built-in <c>INT_ALIGN_INVOCATIONS</c> switch first, then every public field of
///     <see cref="AlignatorSettingsKey"/> alphabetically - with the key name, its .editorconfig
///     alias (<see cref="EditorConfigEntryAliasAttribute"/>) and its settings-UI text
///     (<see cref="SettingsEntryAttribute"/>), followed by the before/after example loaded from
///     the embedded <c>TBN.Alignator.Examples.&lt;KEY&gt;.cs</c> / <c>.cs.gold</c> resources of the
///     Alignator assembly, so the document always mirrors the single source of truth.
/// </summary>
public static class ExamplesMdGenerator
{
    // The @formatter directive lines shown per README showcase scenario below.
    // Only the built-in int_align_invocations switch is a real @formatter tag;
    // the csharp_alignator_* keys are set via settings/.editorconfig.
    // The matching restore lines are derived in CloseDirectives().
    private static readonly Dictionary<string, string[]> ShowcaseDirectives = new()
    {
        ["README_SHOWCASE_DEFAULT"]                  = new[] { "// @formatter:int_align_invocations true" },
        ["README_SHOWCASE_SPACE_BEFORE_COMMA"]       = new[] { "// @formatter:csharp_alignator_align_function_arguments space_before_comma" },
        ["README_SHOWCASE_FIRST_SPACE_BEFORE_PAREN"] = new[] { "// @formatter:csharp_alignator_align_function_arguments_first space_before_parenthese" },
        ["README_SHOWCASE_FIRST_SPACE_AFTER_PAREN"]  = new[] { "// @formatter:csharp_alignator_align_function_arguments_first space_after_parenthese" },
        ["README_SHOWCASE_COMBINED"] = new[]
        {
            "// @formatter:csharp_alignator_align_function_arguments space_before_comma",
            "// @formatter:csharp_alignator_align_function_arguments_first space_after_parenthese",
        },
    };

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
            if (!first)
            {
                Line(sb, "");
            }

            first = false;
            Section(sb, key);
        }

        Line(sb, "");
        Showcase(sb);

        return sb.ToString();
    }

    // The restore lines of a scenario: each open directive reversed and with ' restore' appended.
    // The DEFAULT scenario restores nothing itself - the single int_align_invocations restore
    // is rendered once after the last block.
    private static IEnumerable<string> CloseDirectives(string key)
    {
        if (key == "README_SHOWCASE_DEFAULT")
        {
            return Array.Empty<string>();
        }

        // A "// @formatter:<key> <value>" line restores as "// @formatter:<key> restore".
        return Enumerable.Reverse(ShowcaseDirectives[key]).Select(open => open.Substring(0, open.LastIndexOf(' ')) + " restore");
    }

    /// <summary>
    ///     The README showcase as one code block with the settings written as @formatter directive
    ///     lines per scenario. The code itself is the gold (after) content of the README_SHOWCASE_*
    ///     pairs, so this section always mirrors what the formatter really produces.
    /// </summary>
    private static void Showcase(StringBuilder sb)
    {
        Line(sb, "## Showcase (with @formatter directives)");
        Line(sb, "");
        Line(sb, "The README showcase as one block, each scenario labeled with its settings as `// @formatter:`");
        Line(sb, "comment lines. Only the built-in `int_align_invocations` switch is a real `@formatter:` tag -");
        Line(sb, "the `csharp_alignator_*` keys are set via the settings or .editorconfig. The code shown is the");
        Line(sb, "gold (after) content of the `README_SHOWCASE_*` pairs, verified by the ShowcaseFormattingTest");
        Line(sb, "gold comparisons.");
        Line(sb, "");
        Line(sb, "```csharp");

        var first = true;

        foreach (var key in ExampleSources.ShowcaseKeys())
        {
            if (!first)
            {
                Line(sb, "");
            }

            first = false;

            var bodyLines = DocsGenerator.ShowcaseBody(key).Replace("\r\n", "\n").Split('\n');

            // Label comment first, then the scenario's directive lines, then the code.
            Line(sb, bodyLines[0]);

            foreach (var open in ShowcaseDirectives[key])
            {
                Line(sb, open);
            }

            for (var i = 1; i < bodyLines.Length; i++)
            {
                Line(sb, bodyLines[i]);
            }

            foreach (var close in CloseDirectives(key))
            {
                Line(sb, close);
            }
        }

        Line(sb, "");
        Line(sb, "// @formatter:int_align_invocations restore");
        Line(sb, "```");
    }

    /// <summary>
    ///     The .editorconfig key of an example key: the <see cref="EditorConfigEntryAliasAttribute"/>
    ///     alias of the matching <see cref="AlignatorSettingsKey"/> field, or the built-in
    ///     <c>int_align_invocations</c> switch for <see cref="ExampleSources.BuiltInSwitchKey"/>.
    /// </summary>
    public static string EditorConfigAlias(string key)
    {
        if (key == ExampleSources.BuiltInSwitchKey)
        {
            return "int_align_invocations";
        }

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

    private static void Section(StringBuilder sb, string key)
    {
        Line(sb, "## " + key);
        Line(sb, "");
        Line(sb, "- .editorconfig key: `" + EditorConfigAlias(key) + "`");
        Line(sb, "- Settings UI text: " + SettingsUiText(key));
        Line(sb, "");
        CodeBlock(sb, "### Before", AlignatorExamples.GetBefore(key));
        Line(sb, "");
        CodeBlock(sb, "### After", AlignatorExamples.GetAfter(key));
    }
}
