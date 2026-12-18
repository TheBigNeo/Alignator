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
    // The settings each README showcase scenario demonstrates, as (key, value) pairs.
    // The @formatter lines are rendered from the real .editorconfig keys and values
    // (see DirectiveLine), so they can never drift from AlignatorSettingsKey.
    // The two Alignator scenarios enable every alignment at once - only the comma/brace
    // position differs - so one showcase block covers the full settings surface.
    private static readonly Dictionary<string, (string Key, object Value)[]> ShowcaseScenarioSettings = new()
    {
        ["README_SHOWCASE_DEFAULT"]             = new[] { (ExampleSources.BuiltInSwitchKey, (object)true) },
        ["README_SHOWCASE_SPACE_AFTER_COMMA"]   = new[]
        {
            (ExampleSources.BuiltInSwitchKey,                          (object)true),
            ("ALIGN_CONSTRUCTOR_ARGUMENTS",                            (object)AlignPosition.SpaceAfterComma),
            ("ALIGN_CONSTRUCTOR_ARGUMENTS_FIRST",                        (object)FirstArgumentPosition.SpaceAfterParenthese),
            ("ALIGN_FUNCTION_ARGUMENTS",                               (object)AlignPosition.SpaceAfterComma),
            ("ALIGN_FUNCTION_ARGUMENTS_FIRST",                           (object)FirstArgumentPosition.SpaceAfterParenthese),
            ("ALIGN_ATTRIBUTE_ARGUMENTS",                              (object)AlignPosition.SpaceAfterComma),
            ("ALIGN_ATTRIBUTE_ARGUMENTS_FIRST",                         (object)FirstArgumentPosition.SpaceAfterParenthese),
            ("ALIGN_COLLECTION_INITIALIZER_KEY_VALUES",                (object)AlignPosition.SpaceAfterComma),
            ("ALIGN_ARGUMENTS_NAMED",                                  (object)true),
            ("ALIGN_FUNCTION_ARGUMENTS_CLOSING_PAREN",                 (object)true),
            ("ALIGN_ATTRIBUTE_ARGUMENTS_CLOSING_PAREN",                (object)true),
            ("ALIGN_COLLECTION_INITIALIZER_CLOSING_BRACES",            (object)true),
            ("ALIGN_OBJECT_INITIALIZER_ASSIGNMENTS",                   (object)true),
            ("ALIGN_OBJECT_INITIALIZER_CLOSING_BRACES",                (object)true),
            ("ALIGN_OBJECT_INITIALIZER_OPENING_BRACES",                 (object)OpeningBracePosition.SpaceAfterBrace),
            ("ALIGN_OBJECT_INITIALIZER_OPENING_BRACES_DECLARED",       (object)true),
            ("ALIGN_WITH_EXPRESSION_ASSIGNMENTS",                      (object)true),
        },
        ["README_SHOWCASE_SPACE_BEFORE_COMMA"]  = new[]
        {
            (ExampleSources.BuiltInSwitchKey,                          (object)true),
            ("ALIGN_CONSTRUCTOR_ARGUMENTS",                            (object)AlignPosition.SpaceBeforeComma),
            ("ALIGN_CONSTRUCTOR_ARGUMENTS_FIRST",                        (object)FirstArgumentPosition.SpaceAfterParenthese),
            ("ALIGN_FUNCTION_ARGUMENTS",                               (object)AlignPosition.SpaceBeforeComma),
            ("ALIGN_FUNCTION_ARGUMENTS_FIRST",                           (object)FirstArgumentPosition.SpaceAfterParenthese),
            ("ALIGN_ATTRIBUTE_ARGUMENTS",                              (object)AlignPosition.SpaceBeforeComma),
            ("ALIGN_ATTRIBUTE_ARGUMENTS_FIRST",                         (object)FirstArgumentPosition.SpaceAfterParenthese),
            ("ALIGN_COLLECTION_INITIALIZER_KEY_VALUES",                (object)AlignPosition.SpaceBeforeComma),
            ("ALIGN_ARGUMENTS_NAMED",                                  (object)true),
            ("ALIGN_FUNCTION_ARGUMENTS_CLOSING_PAREN",                 (object)true),
            ("ALIGN_ATTRIBUTE_ARGUMENTS_CLOSING_PAREN",                (object)true),
            ("ALIGN_COLLECTION_INITIALIZER_CLOSING_BRACES",            (object)true),
            ("ALIGN_OBJECT_INITIALIZER_ASSIGNMENTS",                   (object)true),
            ("ALIGN_OBJECT_INITIALIZER_CLOSING_BRACES",                (object)true),
            ("ALIGN_OBJECT_INITIALIZER_OPENING_BRACES",                 (object)OpeningBracePosition.SpaceBeforeBrace),
            ("ALIGN_OBJECT_INITIALIZER_OPENING_BRACES_DECLARED",       (object)true),
            ("ALIGN_WITH_EXPRESSION_ASSIGNMENTS",                      (object)true),
        },
    };

    // The comment label of each showcase scenario in docs/Examples.md.
    private static readonly Dictionary<string, string> ShowcaseScenarioLabels = new()
    {
        ["README_SHOWCASE_DEFAULT"]            = "Default Rider/ReSharper",
        ["README_SHOWCASE_SPACE_AFTER_COMMA"]  = "Alignator: space_after_comma, all settings on",
        ["README_SHOWCASE_SPACE_BEFORE_COMMA"] = "Alignator: space_before_comma, all settings on",
    };

    // Optional per-setting info callouts rendered as '[!NOTE]' blocks after '#### Possible values:'.
    // Any settings key can get one - add an entry here; keys without an entry render none.
    private static readonly Dictionary<string, string[]> InfoCallouts = new()
    {
        ["ALIGN_CONSTRUCTOR_ARGUMENTS"] = new[]
        {
            "Unlike the built-in ReSharper `int_align_invocations` option, Alignator also aligns arguments across *different* classes.",
            "To also align the first argument (the gap around the opening parenthesis), see [Align first argument in constructor](#align-first-argument-in-constructor).",
        },
        ["ALIGN_FUNCTION_ARGUMENTS"] = new[]
        {
            "Unlike the built-in ReSharper `int_align_invocations` option, Alignator also aligns across *different* methods.",
            "To also align the first argument (the gap around the opening parenthesis), see [Align first argument in function](#align-first-argument-in-function).",
        },
    };

    private static string DirectiveLine(string key, object value)
    {
        return "// @formatter:" + EditorConfigKeyOf(key) + " " + ValueText(value);
    }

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
        Line(sb, "For each value of a setting (`true` / `false`,`do_not_change`, `space_before_comma`, ...)");
        Line(sb, "there is one example showing the formatted result you can expect from it.");
        Line(sb, "");
        Line(sb, "The settings table (settings-store key, .editorconfig key, type, default, UI text) and");
        Line(sb, "ready-to-paste .editorconfig blocks live in [Settings.md](Settings.md).");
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

    // The restore lines of a scenario: each open directive reversed, value replaced by 'restore'.
    // The DEFAULT scenario restores nothing itself - the single int_align_invocations restore
    // is rendered once after the last block.
    private static IEnumerable<string> CloseDirectives(string key)
    {
        if (key == "README_SHOWCASE_DEFAULT") return Array.Empty<string>();

        return OpenDirectives(key).Reverse().Select(open => open.Substring(0, open.LastIndexOf(' ')) + " restore");
    }

    private static IEnumerable<string> OpenDirectives(string key)
    {
        return ShowcaseScenarioSettings[key].Select(setting => DirectiveLine(setting.Key, setting.Value));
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

            // Label comment first, then the scenario's directive lines, then the code.
            Line(sb, "// " + ShowcaseScenarioLabels[key]);

            foreach (var open in OpenDirectives(key))
            {
                Line(sb, open);
            }

            sb.Append(DocsGenerator.ShowcaseBody(key)).Append(NewLine);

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
