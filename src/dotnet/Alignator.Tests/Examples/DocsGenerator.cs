using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using JetBrains.Application.Settings;

namespace TBN.Alignator.Tests.Examples;

/// <summary>
///     Renders the generated sections of the repository's Markdown files.
///     <br/>
///     A generated section is marked with hidden HTML comment tags on their own lines,
///     e.g. <c>&lt;!-- alignator:settings-table --&gt;</c> ... <c>&lt;!-- /alignator:settings-table --&gt;</c>
///     (supported tags: <c>settings-table</c>, <c>editorconfig-block</c>, <c>examples</c>).
///     <br/>
///     The content between the tags is generated from the code - reflection over the public fields of
///     <see cref="AlignatorSettingsKey"/> (key name, .editorconfig alias, settings-UI text, type, default value)
///     plus the embedded <c>TBN.Alignator.Examples.&lt;KEY&gt;.cs[.gold]</c> resources - so
///     <see cref="DocsFreshnessTest"/> can assert that every tagged section is byte-identical to this output.
/// </summary>
public static class DocsGenerator
{
    // The repo's Markdown files use CRLF; pin it so the output is platform independent.
    private const string NewLine = "\r\n";

    public const string TagPrefix = "<!-- alignator:";
    public const string CloseTagPrefix = "<!-- /alignator:";
    public const string TagSuffix = " -->";

    public const string SettingsTableTag = "settings-table";
    public const string EditorConfigBlockTag = "editorconfig-block";
    public const string ExamplesTag = "examples";
    public const string ReadmeShowcaseTag = "readme-showcase";

    // The full .editorconfig key prefix comes from [EditorConfigKey("csharp")] on AlignatorSettingsKey.
    private const string EditorConfigKeyPrefix = "csharp_";

    // The example keys rendered into an 'examples' section (README.md):
    // function arguments, attributes and a collection initializer cover most settings.
    public static readonly string[] ExamplesTagKeys =
    {
        "ALIGN_FUNCTION_ARGUMENTS",
        "ALIGN_ATTRIBUTE_ARGUMENTS",
        "ALIGN_COLLECTION_INITIALIZER_KEY_VALUES",
    };

    public static IEnumerable<string> SupportedTags()
    {
        yield return SettingsTableTag;
        yield return EditorConfigBlockTag;
        yield return ExamplesTag;
        yield return ReadmeShowcaseTag;
    }

    /// <summary>
    ///     The generated content of a tagged section - without the surrounding tags and without a trailing newline.
    /// </summary>
    public static string RenderSection(string tag)
    {
        switch (tag)
        {
            case SettingsTableTag: return RenderSettingsTable();
            case EditorConfigBlockTag: return RenderEditorConfigBlock();
            case ExamplesTag: return RenderExamples();
            case ReadmeShowcaseTag: return RenderReadmeShowcase();
            default:
                throw new InvalidOperationException(
                    $"Unknown alignator tag '{tag}' - supported tags: {string.Join(", ", SupportedTags())}.");
        }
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
                "`" + key + "`",
                "`" + FullEditorConfigKey(key) + "`",
                "`" + (isBuiltIn ? "bool" : TypeName(field!)) + "`",
                "`" + DefaultValueText(key) + "`",
                ExamplesMdGenerator.SettingsUiText(key),
            });
        }

        return RenderTable(new[] { "Setting", ".editorconfig key", "Type", "Default", "Settings UI text" }, rows);
    }

    /// <summary>
    ///     The .editorconfig block: every key with its default value, in documentation order.
    /// </summary>
    public static string RenderEditorConfigBlock()
    {
        var sb = new StringBuilder();

        Line(sb, "```ini");
        Line(sb, "[*.cs]");
        Line(sb, "# Built-in switch: required for every Alignator alignment");
        Line(sb, FullEditorConfigKey(ExampleSources.BuiltInSwitchKey) + " = " + EditorConfigValueText(ExampleSources.BuiltInSwitchKey));
        Line(sb, "");

        foreach (var key in ExampleSources.SettingKeys().Where(key => key != ExampleSources.BuiltInSwitchKey))
        {
            Line(sb, FullEditorConfigKey(key) + " = " + EditorConfigValueText(key));
        }

        Line(sb, "```");

        return sb.ToString();
    }

    /// <summary>
    ///     The 'examples' section: one before/after pair per key of <see cref="ExamplesTagKeys"/>,
    ///     rendered from the embedded example resources.
    /// </summary>
    public static string RenderExamples()
    {
        var sb    = new StringBuilder();
        var first = true;

        foreach (var key in ExamplesTagKeys)
        {
            if (!first)
            {
                Line(sb, "");
            }

            first = false;
            Line(sb, "### " + ExamplesMdGenerator.SettingsUiText(key));
            Line(sb, "");
            Line(sb, "> `" + FullEditorConfigKey(key) + "` (`" + key + "`)");
            Line(sb, "");
            CodeBlock(sb, "**Before**", ExampleSources.ReadExample(key, ".cs"));
            Line(sb, "");
            CodeBlock(sb, "**After**", ExampleSources.ReadExample(key, ".cs.gold"));
        }

        return sb.ToString();
    }

    /// <summary>
    ///     The 'readme-showcase' section of README.md: the showcase scenarios as one csharp code block,
    ///     rendered from the gold files of the <c>README_SHOWCASE_*</c> example pairs - so the
    ///     documented block is always exactly what the formatter produces (verified by the
    ///     ShowcaseFormattingTest gold comparisons).
    /// </summary>
    public static string RenderReadmeShowcase()
    {
        var sb    = new StringBuilder();
        var first = true;

        Line(sb, "```csharp");

        foreach (var key in ExampleSources.ShowcaseKeys())
        {
            if (!first)
            {
                Line(sb, "");
            }

            first = false;
            sb.Append(ShowcaseBody(key)).Append(NewLine);
        }

        Line(sb, "```");

        // Drop the trailing newline - the caller (the tag block) adds it back.
        sb.Length -= NewLine.Length;

        return sb.ToString();
    }

    /// <summary>
    ///     The body of a showcase example - the gold file without the surrounding method wrapper,
    ///     dedented by one level - as rendered into the Markdown code blocks.
    /// </summary>
    public static string ShowcaseBody(string key)
    {
        var gold  = ExampleSources.ReadExample(key, ".cs.gold");
        var lines = gold.Replace("\r\n", "\n").Split('\n');

        // The resources wrap the example in 'static void ...() { ... }'; the docs show only the body.
        var sb = new StringBuilder();

        for (var i = 2; i < lines.Length - 1; i++)
        {
            var line = lines[i].StartsWith("  ") ? lines[i].Substring(2) : lines[i];
            sb.Append(line).Append(NewLine);
        }

        sb.Length -= NewLine.Length;
        return sb.ToString();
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

        public string Name { get; }
        public string OpenTag { get; }
        public string CloseTag { get; }

        /// <summary>The file content between the open tag's line and the close tag's line.</summary>
        public string Content { get; }

        /// <summary>The offset of the open tag within the parsed text.</summary>
        public int Start { get; }

        /// <summary>The offset just past the close tag within the parsed text.</summary>
        public int End { get; }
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
            var name       = markdown.Substring(openStart + TagPrefix.Length, openEnd - openStart - TagPrefix.Length - TagSuffix.Length);
            var closeTag   = CloseTagPrefix + name + TagSuffix;
            var closeStart = markdown.IndexOf(closeTag, openEnd, StringComparison.Ordinal);

            if (closeStart < 0)
            {
                throw new InvalidOperationException($"Missing '{closeTag}' for the '{TagPrefix}{name}{TagSuffix}' tag at offset {openStart}.");
            }

            var closeEnd = closeStart + closeTag.Length;

            // The content spans from the end of the open tag's line to the start of the close tag's line.
            var contentStart = SkipNewLine(markdown, openEnd);

            // An empty section (tags on adjacent lines) has no newline of its own before the close tag.
            var contentEnd = Math.Max(TrimNewLineBefore(markdown, closeStart), contentStart);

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
            var block   = section.OpenTag + NewLine + RenderSection(section.Name) + NewLine + section.CloseTag;

            sb.Remove(section.Start, section.End - section.Start);
            sb.Insert(section.Start, block);
        }

        return sb.ToString();
    }

    private static string FullEditorConfigKey(string key)
    {
        if (key == ExampleSources.BuiltInSwitchKey)
        {
            return "int_align_invocations";
        }

        return EditorConfigKeyPrefix + ExamplesMdGenerator.EditorConfigAlias(key);
    }

    private static FieldInfo Field(string key)
    {
        return typeof(AlignatorSettingsKey).GetField(key, BindingFlags.Public | BindingFlags.Instance)
               ?? throw new InvalidOperationException($"No public field '{key}' on {nameof(AlignatorSettingsKey)}.");
    }

    // The C# keyword for the field type where one exists (bool, not Boolean).
    private static string TypeName(FieldInfo field)
    {
        return field.FieldType == typeof(bool) ? "bool" : field.FieldType.Name;
    }

    private static object DefaultValue(string key)
    {
        if (key == ExampleSources.BuiltInSwitchKey)
        {
            return false;
        }

        return Field(key).GetCustomAttribute<SettingsEntryAttribute>()?.DefaultValue
               ?? throw new InvalidOperationException($"Field '{key}' has no SettingsEntry attribute.");
    }

    // The .DotSettings-style default: the enum value name, or true/false for bool settings.
    private static string DefaultValueText(string key)
    {
        return DefaultValue(key) switch
        {
            bool b => b ? "true" : "false",
            Enum e => e.ToString(),
            var v => v.ToString() ?? "",
        };
    }

    // The .editorconfig-style value: true/false for bool settings, snake_case for enums.
    private static string EditorConfigValueText(string key)
    {
        return DefaultValue(key) switch
        {
            bool b => b ? "true" : "false",
            Enum e => ToSnakeCase(e.ToString()),
            var v => v.ToString() ?? "",
        };
    }

    private static string ToSnakeCase(string name)
    {
        var sb = new StringBuilder();

        foreach (var ch in name)
        {
            if (char.IsUpper(ch) && sb.Length > 0)
            {
                sb.Append('_');
            }

            sb.Append(char.ToLowerInvariant(ch));
        }

        return sb.ToString();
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

        // Drop the trailing newline - the caller (the tag block) adds it back.
        sb.Length -= NewLine.Length;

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

    private static void CodeBlock(StringBuilder sb, string heading, string code)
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

    private static void Line(StringBuilder sb, string text)
    {
        sb.Append(text).Append(NewLine);
    }
}
