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
///     <see cref="AlignatorSettingsKey"/> in logical groups - in the layout of the JetBrains
///     .editorconfig property pages: the settings-UI name as heading, then the property names
///     (the .editorconfig key, <see cref="EditorConfigEntryAliasAttribute"/>), the possible values
///     and one example per value (the formatted after code) loaded from the embedded
///     <c>TBN.Alignator.Examples.&lt;KEY&gt;.cs</c> (shared before) / <c>&lt;KEY&gt;.&lt;value&gt;.cs.gold</c>
///     resources of the Alignator assembly, so the document always mirrors the single source of truth.
/// </summary>
public static class ExamplesMdGenerator
{
    // Optional per-setting info callouts rendered as '[!NOTE]' blocks after '#### Possible values:'.
    // Any settings key can get one - add an entry here; keys without an entry render none.
    private static readonly Dictionary<string, string[]> InfoCallouts = new()
    {
        ["ALIGN_CONSTRUCTOR_ARGUMENTS"] = new[]
        {
            "Unlike the built-in ReSharper `int_align_invocations` option, Alignator also aligns arguments across *different* classes.",
        },
        ["ALIGN_FUNCTION_ARGUMENTS"] = new[]
        {
            "Unlike the built-in ReSharper `int_align_invocations` option, Alignator also aligns across *different* methods.",
        },
    };

    // Logical groups of the settings in documentation order - every settings key appears exactly once.
    private static readonly (string Heading, string[] Keys)[] Groups =
    {
        ("Call-site argument lists", new[]
        {
            "ALIGN_ARGUMENTS_NAMED",
            "ALIGN_ATTRIBUTE_ARGUMENTS", "ALIGN_ATTRIBUTE_ARGUMENTS_CLOSING_PAREN", "ALIGN_ATTRIBUTE_ARGUMENTS_FIRST",
            "ALIGN_CONSTRUCTOR_ARGUMENTS", "ALIGN_CONSTRUCTOR_ARGUMENTS_FIRST",
            "ALIGN_FUNCTION_ARGUMENTS", "ALIGN_FUNCTION_ARGUMENTS_FIRST", "ALIGN_FUNCTION_ARGUMENTS_CLOSING_PAREN",
        }),
        ("Collection and object initializers", new[]
        {
            "ALIGN_COLLECTION_INITIALIZER_KEY_VALUES", "ALIGN_COLLECTION_INITIALIZER_CLOSING_BRACES",
            "ALIGN_OBJECT_INITIALIZER_ASSIGNMENTS", "ALIGN_OBJECT_INITIALIZER_CLOSING_BRACES",
            "ALIGN_OBJECT_INITIALIZER_OPENING_BRACES", "ALIGN_OBJECT_INITIALIZER_OPENING_BRACES_DECLARED",
        }),
        ("Member declarations", new[]
        {
            "ALIGN_PROPERTIES_WITH_ATTRIBUTES",
            "ALIGN_WITH_EXPRESSION_ASSIGNMENTS",
        }),
    };

    public static string Generate()
    {
        var grouped    = Groups.SelectMany(group => group.Keys).ToList();
        var missing    = ExampleSources.AlignatorSettingKeys().Where(key => !grouped.Contains(key)).ToList();
        var duplicated = grouped.GroupBy(key => key).Where(group => group.Count() > 1).Select(group => group.Key).ToList();

        if (missing.Count > 0 || duplicated.Count > 0)
        {
            throw new InvalidOperationException(
                "Groups must list every settings key exactly once - " +
                $"missing: [{string.Join(", ", missing)}], duplicated: [{string.Join(", ", duplicated)}]");
        }

        var sb = new StringBuilder();

        Line(sb, "# Alignator Examples");
        Line(sb, "");
        Line(sb, "This page lists every Alignator setting.  ");
        Line(sb, "For each value of a setting (`true` / `false`, `do_not_change`, `space_before_comma`, ...)");
        Line(sb, "there is one example showing the formatted result you can expect from it.");
        Line(sb, "");
        Line(sb, "A compact overview of all settings is here: [Settings.md](Settings.md)");
        Line(sb, "(settings table and ready-to-paste .editorconfig blocks).");
        Line(sb, "");
        Line(sb, "> [!IMPORTANT]");
        Line(sb, "> Every Alignator setting requires that the built-in ReSharper switch `int_align_invocations` is set to `true`.");
        Line(sb, "");
        Line(sb, "<!--");
        Line(sb, "  Generated file - do not edit by hand. The examples are the embedded resources");
        Line(sb, "  TBN.Alignator.Examples.<KEY>.cs (shared before) / <KEY>.<value>.cs.gold (per-value after)");
        Line(sb, "  of the Alignator assembly - the single source of truth shared by the settings page,");
        Line(sb, "  the tests and this document.");
        Line(sb, "  Regenerate with ALIGNATOR_REGENERATE_EXAMPLES_MD=1:");
        Line(sb, "  dotnet test src/dotnet/Alignator.Tests/Alignator.Tests.csproj --filter \"FullyQualifiedName~ExamplesMdTest\"");
        Line(sb, "-->");
        Line(sb, "");

        // The built-in switch gets its own group at the top - every Alignator alignment requires it.
        Line(sb, "## Rider/ReSharper");
        Line(sb, "");
        Section(sb, "##", ExampleSources.BuiltInSwitchKey);
        Line(sb, "");

        foreach (var (heading, keys) in Groups)
        {
            // Groups are '##' headings, the settings inside them '###'.
            Line(sb, "## " + heading);
            Line(sb, "");

            foreach (var key in keys)
            {
                Section(sb, "###", key);
                Line(sb, "");
            }
        }

        Showcase(sb);

        return sb.ToString();
    }

    /// <summary>
    ///     The label of each showcase scenario in docs/Examples.md (same wording as the README labels).
    /// </summary>
    private static readonly Dictionary<string, string> ShowcaseScenarioLabels = new()
    {
        ["README_SHOWCASE_DEFAULT"]     = "Default Rider/ReSharper",
        ["README_SHOWCASE_RECOMMENDED"] = "Alignator with the recommended settings",
    };

    /// <summary>
    ///     The showcase section of docs/Examples.md: the recommended .editorconfig block first
    ///     (rendered from the same source as docs/Settings.md), then one code block per showcase
    ///     scenario rendered exactly like the README showcase blocks (same keys, same
    ///     <see cref="DocsGenerator.ShowcaseCode"/>)
    ///     - so the two documents can never drift.
    /// </summary>
    private static void Showcase(StringBuilder sb)
    {
        Line(sb, "## Showcase");
        Line(sb, "");
        Line(sb, "One mixed example - default Rider/ReSharper vs. the recommended Alignator settings.");
        Line(sb, "The `.editorconfig` block is the `recommended` profile (same as in [Settings.md](Settings.md));");
        Line(sb, "both code blocks are the same as the README showcase blocks (gold-verified by `ShowcaseFormattingTest`).");
        Line(sb, "");
        Line(sb, DocsGenerator.RenderSection(DocsGenerator.EditorConfigRecommendedTag));

        foreach (var key in ExampleSources.ShowcaseKeys())
        {
            Line(sb, "");
            Line(sb, "**" + ShowcaseScenarioLabels[key] + "**");
            Line(sb, "");
            Line(sb, "```csharp");
            sb.Append(DocsGenerator.ShowcaseCode(key)).Append(NewLine);
            Line(sb, "```");
        }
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
            return "Align invocations";
        }

        return Field(key).GetCustomAttribute<SettingsEntryAttribute>()?.Description
               ?? throw new InvalidOperationException($"Field '{key}' has no SettingsEntry attribute.");
    }

    /// <summary>
    ///     The settings-UI name used as a section heading - the same name the Rider settings UI
    ///     shows for the property: the real Rider name of the built-in switch
    ///     ("Invocations of the same method"), the <see cref="SettingsEntryAttribute"/> description otherwise.
    /// </summary>
    public static string UiNameOf(string key)
    {
        if (key == ExampleSources.BuiltInSwitchKey)
        {
            return "Invocations of the same method";
        }

        return SettingsUiText(key);
    }

    // One section per setting, in the layout of the JetBrains .editorconfig property pages:
    // '<heading level> <UI name>', '#### Property names:', '#### Possible values:', '#### Examples:' -
    // then one labeled code block per value, the default marked at its example label only.
    private static void Section(StringBuilder sb, string headingLevel, string key)
    {
        var defaultValue = DefaultValueOf(key);
        var values       = ValuesOf(key);

        Line(sb, headingLevel + " " + UiNameOf(key));
        Line(sb, "");

        // The built-in switch is a Rider/ReSharper default setting, not an Alignator one - say so.
        if (key == ExampleSources.BuiltInSwitchKey)
        {
            Line(sb, "> Rider/ReSharper default setting");
            Line(sb, "");
        }

        Line(sb, "#### Property names:");
        Line(sb, "");
        Line(sb, "`[resharper_]" + EditorConfigKeyOf(key) + "`");
        Line(sb, "");
        Line(sb, "#### Possible values:");
        Line(sb, "");
        Line(sb, string.Join(" | ", values.Select(value => "`" + value + "`")));
        Line(sb, "");

        // Optional per-setting info callouts - one '[!NOTE]' block per entry.
        if (InfoCallouts.TryGetValue(key, out var callouts))
        {
            foreach (var callout in callouts)
            {
                Line(sb, "> [!NOTE]");
                foreach (var calloutLine in callout.Replace("\r\n", "\n").Split('\n'))
                {
                    Line(sb, "> " + calloutLine);
                }

                Line(sb, "");
            }
        }

        Line(sb, "#### Examples:");
        Line(sb, "");

        // One labeled code block per value, default first - the default is marked here only.
        var first = true;

        foreach (var value in values)
        {
            if (!first)
            {
                Line(sb, "");
            }

            first = false;
            CodeBlock(sb, "`" + value + "`" + (value == defaultValue ? " (default)" : ""), AlignatorExamples.GetAfter(key, value));
        }

        // A combined example (this setting together with another) renders after the value blocks.
        var combinedKey = ExampleSources.CombinedToSettingKey.FirstOrDefault(pair => pair.Value == key).Key;
        if (combinedKey != null)
        {
            Line(sb, "");
            Line(sb, "#### Combined:");
            Line(sb, "");
            Line(sb, "```");
            foreach (var (settingKey, settingValue) in ExampleSources.CombinedScenarioSettings[combinedKey])
            {
                Line(sb, EditorConfigKeyOf(settingKey) + " = " + ValueText(settingValue));
            }

            Line(sb, "```");
            Line(sb, "");
            Line(sb, "```csharp");
            var combined = AlignatorExamples.GetAfter(combinedKey);
            sb.Append(combined);
            if (!combined.EndsWith("\n"))
            {
                sb.Append(NewLine);
            }

            Line(sb, "```");
        }
    }
}
