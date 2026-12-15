using System;
using System.IO;
using System.Reflection;
using System.Text;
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
}
