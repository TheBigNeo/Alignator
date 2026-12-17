#nullable enable

using System.IO;

namespace TBN.Alignator.Helpers;

/// <summary>
///     Loads the shared example sources:<br/>
///     the <c>TBN.Alignator.Examples.&lt;KEY&gt;.cs</c> (before) and <c>.cs.gold</c> (after) pairs embedded as resources in this assembly -
///     one pair per public field of <see cref="Psi.CodeStyle.Formatting.AlignatorSettingsKey"/>,
///     plus one for the built-in <c>INT_ALIGN_INVOCATIONS</c> switch.<br/>
///     The settings-page previews load them through this class, so the settings page,
///     the tests and <c>docs/Examples.md</c> all read the same single source of truth.
/// </summary>
public static class AlignatorExamples
{
    public const string ResourcePrefix = "TBN.Alignator.Examples.";

    /// <summary>
    ///     The "before" code of an example: the <c>TBN.Alignator.Examples.&lt;key&gt;.cs</c> resource.
    /// </summary>
    /// <param name="key">The example key - the settings field name, or <c>INT_ALIGN_INVOCATIONS</c>.</param>
    /// <returns>The resource text.</returns>
    /// <exception cref="FileNotFoundException">No embedded resource for <paramref name="key"/>.</exception>
    public static string GetBefore(string key)
    {
        return Read(key, ".cs");
    }

    /// <summary>
    ///     The "after" (formatted) code of one value of a setting example:
    ///     the <c>TBN.Alignator.Examples.&lt;key&gt;.&lt;value&gt;.cs.gold</c> resource.
    /// </summary>
    /// <param name="key">The settings field name, or <c>INT_ALIGN_INVOCATIONS</c>.</param>
    /// <param name="value">The .editorconfig value text, e.g. <c>space_before_comma</c>.</param>
    /// <exception cref="FileNotFoundException">No embedded resource for <paramref name="key"/>.</exception>
    public static string GetAfter(string key, string value)
    {
        return Read(key + "." + value, ".cs.gold");
    }

    /// <summary>
    ///     The "after" (formatted) code of an example: the <c>TBN.Alignator.Examples.&lt;key&gt;.cs.gold</c> resource.
    /// </summary>
    /// <param name="key">The example key - the settings field name, or <c>INT_ALIGN_INVOCATIONS</c>.</param>
    /// <returns>The resource text.</returns>
    /// <exception cref="FileNotFoundException">No embedded resource for <paramref name="key"/>.</exception>
    public static string GetAfter(string key)
    {
        return Read(key, ".cs.gold");
    }

    private static string Read(string key, string suffix)
    {
        var       resourceName = ResourcePrefix + key + suffix;
        var       assembly     = typeof(AlignatorExamples).Assembly;
        using var stream       = assembly.GetManifestResourceStream(resourceName);
        if (stream == null)
        {
            throw new FileNotFoundException($"Missing embedded resource '{resourceName}' in {assembly.GetName().Name}.dll");
        }

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
