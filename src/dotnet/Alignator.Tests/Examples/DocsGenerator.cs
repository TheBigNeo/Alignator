using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using JetBrains.Application.Settings;
using TBN.Alignator.Helpers;
using static TBN.Alignator.Tests.Examples.MdTestUtil;

namespace TBN.Alignator.Tests.Examples;

/// <summary>
///     Renders the generated sections of the repository's Markdown files.
///     <br/>
///     A generated section is marked with hidden HTML comment tags on their own lines,
///     e.g. <c>&lt;!-- alignator:settings-table --&gt;</c> ... <c>&lt;!-- /alignator:settings-table --&gt;</c>
///     (supported tags: <c>settings-table</c>, <c>editorconfig-block</c>, <c>editorconfig-recommended</c>,
///     <c>editorconfig-all</c>, and one <c>readme-showcase-*</c> tag per README showcase scenario).
///     <br/>
///     The content between the tags is generated from the code - reflection over the public fields of
///     <see cref="AlignatorSettingsKey"/> (key name, .editorconfig alias, settings-UI text, type, default value)
///     plus the embedded <c>TBN.Alignator.Examples.&lt;KEY&gt;.cs[.gold]</c> resources - so
///     <see cref="DocsFreshnessTest"/> can assert that every tagged section is byte-identical to this output.
/// </summary>
public static class DocsGenerator
{
    public const string TagPrefix                  = "<!-- alignator:";
    public const string CloseTagPrefix             = "<!-- /alignator:";
    public const string TagSuffix                  = " -->";
    public const string SettingsTableTag           = "settings-table";
    public const string EditorConfigBlockTag       = "editorconfig-block";
    public const string EditorConfigRecommendedTag = "editorconfig-recommended";
    public const string EditorConfigAllTag         = "editorconfig-all";

    // One 'readme-showcase-<suffix>' tag per README showcase scenario, each rendering the
    // fenced code block of the matching README_SHOWCASE_* example key's gold file.
    public const string ReadmeShowcaseTagPrefix = "readme-showcase-";

    public static readonly IReadOnlyDictionary<string, string> ReadmeShowcaseTags =
        new Dictionary<string, string>
        {
            ["readme-showcase-default"]      = "README_SHOWCASE_DEFAULT",
            ["readme-showcase-after-comma"]  = "README_SHOWCASE_SPACE_AFTER_COMMA",
            ["readme-showcase-before-comma"] = "README_SHOWCASE_SPACE_BEFORE_COMMA",
        };

    public static IEnumerable<string> SupportedTags()
    {
        yield return SettingsTableTag;
        yield return EditorConfigBlockTag;
        yield return EditorConfigRecommendedTag;
        yield return EditorConfigAllTag;
        foreach (var tag in ReadmeShowcaseTags.Keys)
        {
            yield return tag;
        }
    }

    /// <summary>
    ///     The generated content of a tagged section - without the surrounding tags and without a trailing newline.
    /// </summary>
    private static readonly Dictionary<string, Func<string>> Renderers = new()
    {
        [SettingsTableTag]           = RenderSettingsTable,
        [EditorConfigBlockTag]       = () => RenderEditorConfigBlock(EditorConfigProfile.Defaults),
        [EditorConfigRecommendedTag] = () => RenderEditorConfigBlock(EditorConfigProfile.Recommended),
        [EditorConfigAllTag]         = () => RenderEditorConfigBlock(EditorConfigProfile.All),
    };

    public static string RenderSection(string tag)
    {
        if (Renderers.TryGetValue(tag, out var render))
        {
            return render();
        }

        if (tag.StartsWith(ReadmeShowcaseTagPrefix, StringComparison.Ordinal)
            && ReadmeShowcaseTags.TryGetValue(tag, out var showcaseKey))
        {
            return RenderReadmeShowcaseBlock(showcaseKey);
        }

        throw new InvalidOperationException(
            $"Unknown alignator tag '{tag}' - supported tags: {string.Join(", ", SupportedTags())}.");
    }

    /// <summary>
    ///     The full settings table: one row per example key in documentation order
    ///     (the built-in <c>INT_ALIGN_INVOCATIONS</c> switch first, then every public field
    ///     of <see cref="AlignatorSettingsKey"/> alphabetically).
    /// </summary>
    public static string RenderSettingsTable()
    {
        var rows = new List<string[]>();
        foreach (var key in ExampleSources.SettingKeysInDocumentationOrder())
        {
            var isBuiltIn = key == ExampleSources.BuiltInSwitchKey;
            var field     = isBuiltIn ? null : Field(key);
            rows.Add(new[]
            {
                "`" + EditorConfigKeyOf(key) + "`",
                "`" + (isBuiltIn ? "bool" : TypeName(field!)) + "`",
                "`" + DefaultValueText(key) + "`",
                ExamplesMdGenerator.SettingsUiText(key),
            });
        }

        return RenderTable(new[] { ".editorconfig", "Type", "Default", "Settings UI text" }, rows);
    }

    // The .editorconfig profiles rendered into the editorconfig-* sections of docs/Settings.md.
    private static class EditorConfigProfile
    {
        public const string Defaults    = "defaults";
        public const string Recommended = "recommended";
        public const string All         = "all";
    }

    /// <summary>
    ///     The recommended .editorconfig profile: an explicit subset of keys with their recommended
    ///     values - keys not listed keep their default (<c>do_not_change</c> / <c>false</c>).
    ///     Rendered into the 'editorconfig-recommended' section of docs/Settings.md.
    /// </summary>
    private static readonly (string Key, string Value)[] RecommendedProfile =
    {
        (ExampleSources.BuiltInSwitchKey, "true"),
        ("ALIGN_CONSTRUCTOR_ARGUMENTS", "space_after_comma"),
        ("ALIGN_FUNCTION_ARGUMENTS", "space_after_comma"),
        ("ALIGN_COLLECTION_INITIALIZER_KEY_VALUES", "space_after_comma"),
        ("ALIGN_OBJECT_INITIALIZER_ASSIGNMENTS", "true"),
        ("ALIGN_OBJECT_INITIALIZER_CLOSING_BRACES", "true"),
        ("ALIGN_OBJECT_INITIALIZER_OPENING_BRACES", "space_after_brace"),
        ("ALIGN_PROPERTIES_WITH_ATTRIBUTES", "true"),
        ("ALIGN_WITH_EXPRESSION_ASSIGNMENTS", "true"),
    };

    /// <summary>
    ///     The .editorconfig block of one profile, keys in documentation order with the '=' column
    ///     aligned: <c>defaults</c> renders every key's default value; <c>recommended</c> renders
    ///     the <see cref="RecommendedProfile"/> subset; <c>all</c> renders every Alignator setting
    ///     enabled (bool keys <c>true</c>, enum keys their <c>space_after_*</c> value) plus the
    ///     built-in switch on.
    /// </summary>
    public static string RenderEditorConfigBlock(string profile)
    {
        IEnumerable<(string Key, string Value)> entries;
        switch (profile)
        {
            case EditorConfigProfile.Defaults:
                entries = new[] { (ExampleSources.BuiltInSwitchKey, DefaultValueOf(ExampleSources.BuiltInSwitchKey)) }
                    .Concat(ExampleSources.AlignatorSettingKeys().Select(key => (key, DefaultValueOf(key))));
                break;
            case EditorConfigProfile.Recommended:
                entries = RecommendedProfile;
                break;
            default:
                entries = new[] { (ExampleSources.BuiltInSwitchKey, "true") }
                    .Concat(ExampleSources.AlignatorSettingKeys().Select(key => (key, AllOnValueOf(key))));
                break;
        }

        var rows  = entries.Select(entry => (EditorConfigKeyOf(entry.Key), entry.Value)).ToList();
        var width = rows.Max(row => row.Item1.Length);

        var sb = new StringBuilder();
        Line(sb, "```ini");
        Line(sb, "[*.cs]");
        Line(sb, "# Built-in switch: required for every Alignator alignment");
        for (var i = 0; i < rows.Count; i++)
        {
            if (i == 1)
            {
                Line(sb, "");
            }

            Line(sb, rows[i].Item1.PadRight(width) + " = " + rows[i].Item2);
        }

        Line(sb, "```");
        TrimTrailingNewLine(sb);
        return sb.ToString();
    }

    // The 'everything on' value of a key: true for bool, the space_after_* variant for enums.
    private static string AllOnValueOf(string key)
    {
        var raw = RawDefaultValue(key);
        if (raw is bool)
        {
            return "true";
        }

        return ValuesOf(key).First(value => value.StartsWith("space_after", StringComparison.Ordinal));
    }

    /// <summary>
    ///     The fenced csharp code block of one README showcase scenario ('readme-showcase-*' tag),
    ///     rendered from the gold file of the matching <c>README_SHOWCASE_*</c> example pair - so the
    ///     documented block is always exactly what the formatter produces (verified by the
    ///     ShowcaseFormattingTest gold comparisons).
    /// </summary>
    public static string RenderReadmeShowcaseBlock(string showcaseKey)
    {
        var sb = new StringBuilder();
        Line(sb, "```csharp");
        sb.Append(ShowcaseBody(showcaseKey)).Append(NewLine);
        Line(sb, "```");
        TrimTrailingNewLine(sb);
        return sb.ToString();
    }

    /// <summary>
    ///     The body of a showcase example - the gold file without the closing brace of the wrapping
    ///     <c>static void ...() { ... }</c> method (attributes above the method stay in) - as rendered
    ///     into the Markdown code blocks.
    /// </summary>
    public static string ShowcaseBody(string key)
    {
        var gold  = AlignatorExamples.GetAfter(key);
        var lines = gold.Replace("\r\n", "\n").Split('\n');
        // Drop trailing empty entries (a trailing newline in the resource).
        var last  = lines.Length - 1;
        while (last >= 0 && lines[last].Length == 0)
        {
            last--;
        }

        Array.Resize(ref lines, last + 1);
        // The resources wrap the example in 'static void ...() { ... }' (optionally with attribute
        // lines above the method); the docs show everything but the closing brace.
        // Guard the wrapper shape explicitly - a gold file that breaks it must fail loudly here,
        // not render silently wrong into the Markdown.
        if (lines.Length < 4 || lines[lines.Length - 1] != "}" || !lines.Any(line => line.StartsWith("static void ")))
        {
            throw new InvalidOperationException(
                $"Showcase example '{key}' does not have the expected 'static void ...() {{ ... }}' wrapper.");
        }

        var sb = new StringBuilder();
        for (var i = 0; i < lines.Length - 1; i++)
        {
            sb.Append(lines[i]).Append(NewLine);
        }

        TrimTrailingNewLine(sb);
        return sb.ToString();
    }

    /// <summary>
    ///     Finds every alignator-tagged section in <paramref name="markdown"/>.
    ///     A tag only counts at the start of a line (indentation allowed), so inline mentions
    ///     of the tag syntax inside prose or code spans are ignored.
    /// </summary>
    public static List<Section> ParseSections(string markdown)
    {
        var sections   = new List<Section>();
        var searchFrom = 0;
        while (true)
        {
            var openStart = IndexOfTagAtLineStart(markdown, TagPrefix, searchFrom);
            if (openStart < 0)
            {
                break;
            }

            var openEnd = markdown.IndexOf(TagSuffix, openStart, StringComparison.Ordinal);
            if (openEnd < 0)
            {
                throw new InvalidOperationException($"Unterminated '{TagPrefix}' tag at offset {openStart}.");
            }

            openEnd += TagSuffix.Length;
            var nameStart  = openStart + TagPrefix.Length;
            var name       = markdown.Substring(nameStart, openEnd - nameStart - TagSuffix.Length);
            var closeTag   = CloseTagPrefix + name + TagSuffix;
            var closeStart = markdown.IndexOf(closeTag, openEnd, StringComparison.Ordinal);

            if (closeStart < 0)
            {
                throw new InvalidOperationException($"Missing '{closeTag}' for the '{TagPrefix}{name}{TagSuffix}' tag at offset {openStart}.");
            }

            var closeEnd     = closeStart + closeTag.Length;
            // The content spans from the end of the open tag's line to the start of the close tag's line.
            var contentStart = SkipNewLine(markdown, openEnd);
            // An empty section (tags on adjacent lines) has no newline of its own before the close tag.
            var contentEnd   = Math.Max(TrimNewLineBefore(markdown, closeStart), contentStart);

            sections.Add(new Section(
                name,
                markdown.Substring(openStart,    openEnd - openStart),
                markdown.Substring(closeStart,   closeEnd - closeStart),
                markdown.Substring(contentStart, contentEnd - contentStart),
                openStart,
                closeEnd));
            searchFrom = closeEnd;
        }

        return sections;
    }

    /// <summary>
    ///     Returns <paramref name="markdown"/> with the content of every tagged section replaced
    ///     by the generated output of <see cref="RenderSection"/>.
    /// </summary>
    public static string WithSectionsRendered(string markdown)
    {
        var sections = ParseSections(markdown);
        var sb       = new StringBuilder(markdown);
        for (var i = sections.Count - 1; i >= 0; i--)
        {
            var section = sections[i];
            var content = section.Content;
            // Keep the file's own padding: a blank line between tag and content stays,
            // a section without padding stays unpadded.
            var leading  = content.StartsWith(NewLine, StringComparison.Ordinal) ? NewLine : "";
            var trailing = content.EndsWith(NewLine, StringComparison.Ordinal) ? NewLine : "";
            var block    = section.OpenTag + NewLine + leading + RenderSection(section.Name) + trailing + NewLine + section.CloseTag;
            sb.Remove(section.Start, section.End - section.Start);
            sb.Insert(section.Start, block);
        }

        return sb.ToString();
    }

    // The C# keyword for the field type where one exists (bool, not Boolean).
    private static string TypeName(FieldInfo field)
    {
        return field.FieldType == typeof(bool) ? "bool" : field.FieldType.Name;
    }

    // The .DotSettings-style default shown in the settings table: the enum value name (DoNotChange),
    // not the snake_case .editorconfig value text - bool defaults render as true/false via ValueText.
    private static string DefaultValueText(string key)
    {
        var raw = RawDefaultValue(key);
        return raw is Enum e ? e.ToString() : ValueText(raw);
    }

    private static string RenderTable(string[] header, List<string[]> rows)
    {
        var all    = new List<string[]> { header };
        var widths = new int[header.Length];
        all.AddRange(rows);
        foreach (var row in all)
        {
            for (var i = 0; i < row.Length; i++)
            {
                widths[i] = Math.Max(widths[i], row[i].Length);
            }
        }

        var sb = new StringBuilder();
        AppendRow(sb, header, widths);
        for (var i = 0; i < widths.Length; i++)
        {
            sb.Append('|').Append(new string('-', widths[i] + 2));
        }

        sb.Append('|').Append(NewLine);
        foreach (var row in rows)
        {
            AppendRow(sb, row, widths);
        }

        TrimTrailingNewLine(sb);
        return sb.ToString();
    }

    private static void AppendRow(StringBuilder sb, string[] row, int[] widths)
    {
        for (var i = 0; i < row.Length; i++)
        {
            sb.Append("| ").Append(row[i].PadRight(widths[i])).Append(' ');
        }

        sb.Append('|').Append(NewLine);
    }

    private static int IndexOfTagAtLineStart(string text, string tag, int from)
    {
        while (true)
        {
            var index = text.IndexOf(tag, from, StringComparison.Ordinal);
            if (index < 0)
            {
                return -1;
            }

            var lineStart      = index == 0 ? 0 : text.LastIndexOf('\n', index - 1) + 1;
            var onlyWhitespace = true;
            for (var i = lineStart; i < index; i++)
            {
                if (text[i] != ' ' && text[i] != '\t')
                {
                    onlyWhitespace = false;
                    break;
                }
            }

            if (onlyWhitespace)
            {
                return index;
            }

            from = index + 1;
        }
    }

    private static int SkipNewLine(string text, int pos)
    {
        if (pos + 1 < text.Length && text[pos] == '\r' && text[pos + 1] == '\n')
        {
            return pos + 2;
        }

        if (pos < text.Length && text[pos] == '\n')
        {
            return pos + 1;
        }

        return pos;
    }

    private static int TrimNewLineBefore(string text, int pos)
    {
        if (pos >= 2 && text[pos - 2] == '\r' && text[pos - 1] == '\n')
        {
            return pos - 2;
        }

        if (pos >= 1 && text[pos - 1] == '\n')
        {
            return pos - 1;
        }

        return pos;
    }

    /// <summary>
    ///     One tagged section of a Markdown file: the tags themselves plus the content between them.
    /// </summary>
    public sealed class Section
    {
        public Section(string name, string openTag, string closeTag, string content, int start, int end)
        {
            Name     = name;
            OpenTag  = openTag;
            CloseTag = closeTag;
            Content  = content;
            Start    = start;
            End      = end;
        }

        public string Name     { get; }
        public string OpenTag  { get; }
        public string CloseTag { get; }

        /// <summary>The file content between the open tag's line and the close tag's line.</summary>
        public string Content { get; }

        /// <summary>The offset of the open tag within the parsed text.</summary>
        public int Start { get; }

        /// <summary>The offset just past the close tag within the parsed text.</summary>
        public int End { get; }
    }
}
