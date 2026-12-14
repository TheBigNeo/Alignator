#nullable enable

using JetBrains.Application.Settings;
using JetBrains.Application.Settings.Calculated.Interface;
using JetBrains.Application.Threading;
using JetBrains.Lifetimes;
using JetBrains.ReSharper.Psi;
using JetBrains.ReSharper.Psi.CSharp;
using JetBrains.ReSharper.Psi.CSharp.CodeStyle.FormatSettings;
using JetBrains.ReSharper.Psi.CSharp.Parsing;
using JetBrains.ReSharper.Psi.CSharp.Tree;
using System;
using System.Collections.Generic;
using JetBrains.ReSharper.Psi.Format;
using JetBrains.ReSharper.Psi.Impl.CodeStyle;
using JetBrains.ReSharper.Psi.Tree;
using TBN.Alignator.Helpers;

namespace TBN.Alignator.Psi.CodeStyle.Formatting;

/// <summary>
///     Registers the alignment rules for properties in a run of members with attributes
///     (<c>ALIGN_PROPERTIES_WITH_ATTRIBUTES</c>):
///     the declaration starts of all properties of the run - <c>public</c>, the type,
///     the name - share one column at the width of the widest attribute section of the run.
///     <br/>
///     Two rules combine for that:
///     an <see cref="IntAlignRule"/> pads the gap after the attribute section list of attributed properties,
///     and an <see cref="IndentingRule"/> pads the line-leading indent of properties without attributes.
/// </summary>
/// <remarks>
///     The line-leading indent cannot come from the int-align engine:
///     it only pads whitespace gaps that contain no line break,
///     so it can never pad the line-leading whitespace - the extra spaces have to come from the indent stage.
///     <br/>
///     A run is a sequence of member declarations on consecutive lines;
///     a blank line ends the run, so members separated by a blank line stay untouched.
/// </remarks>
/// <example>
///     <code>
///     [DinoIgnore] public string        Kind   => "K";
///                  public int           Number { get; set; }
///     </code>
/// </example>
[Language(typeof(CSharpLanguage))]
public class PropertyAttributesProvider : AlignArgumentsProviderBase
{
    public PropertyAttributesProvider(ISettingsSchema           settingsSchema,
                                      ICalculatedSettingsSchema calculatedSettingsSchema,
                                      IThreading                threading,
                                      Lifetime                  lifetime)
        : base(settingsSchema,
               calculatedSettingsSchema,
               threading,
               lifetime)
    {
    }

    protected override void Initialize()
    {
        base.Initialize();

        ALIGN_PROPERTIES_WITH_ATTRIBUTES_SpaceAfterAttribute();
        ALIGN_PROPERTIES_WITH_ATTRIBUTES_InnerBeforeName();
        ALIGN_PROPERTIES_WITH_ATTRIBUTES_InnerBeforeBrace();
        ALIGN_PROPERTIES_WITH_ATTRIBUTES_Indent();
    }

    /// <summary>
    ///     Aligns the declaration starts of attributed properties by padding after the attribute section list,
    ///     so the declaration starts share one column per run of consecutive member lines -
    ///     <see cref="ALIGN_PROPERTIES_WITH_ATTRIBUTES_Indent"/>,
    ///     which pads the line-leading indent of the properties without attributes to the same column.
    ///     The engine only groups gaps on consecutive lines, so a blank line splits the group.
    /// </summary>
    /// <example>
    ///     <code>
    ///     [DinoIgnore]            public string Kind { get; set; }
    ///     [TyrannosaurusTestCase] public string Diet { get; set; }
    ///     </code>
    /// </example>
    private void ALIGN_PROPERTIES_WITH_ATTRIBUTES_SpaceAfterAttribute()
    {
        DescribeWithExternalKey<AlignatorSettingsKey, IntAlignRule>()
           .Name(nameof(AlignatorSettingsKey.ALIGN_PROPERTIES_WITH_ATTRIBUTES) + "_SpaceAfterAttribute")
           .Where(
                Left().Satisfies((node, _) => node.NodeOrNull is IAttributeSectionList),
                Right().Satisfies((node, _) => true),
                Parent().Satisfies((node, _) => node.NodeOrNull is IPropertyDeclaration { FirstChild: IAttributeSectionList })
            )
           .SwitchOnExternalKey(
                (AlignatorSettingsKey x) => x.ALIGN_PROPERTIES_WITH_ATTRIBUTES,
                When(true).Calculate((formattingRangeContext, _) =>
                    {
                        if (formattingRangeContext is null)
                        {
                            return null;
                        }

                        var ctx = (FormattingRangeContext)formattingRangeContext;

                        if (ctx.Parent.NodeOrNull is not IPropertyDeclaration property)
                        {
                            return null;
                        }

                        var blockOffset = property.GetContainingBlockOffset();

                        if (blockOffset is null)
                        {
                            return null;
                        }

                        return new IntAlignOptionValue(
                            $"PropAttr$AfterAttr$Block{blockOffset}",
                            AlignatorPriority
                        );
                    }
                )
            )
           .Build();
    }

    /// <summary>
    ///     Aligns the gap between the type and the declared name of every accessor-bodied property,
    ///     whose run contains an attributed property, with one shared key per block,
    ///     so the names of the whole run share one column.
    ///     The built-in property alignment can split a mixed run into per-attribute subsections
    ///     (attribute lines carry the extra after-attribute gap of
    ///     <see cref="ALIGN_PROPERTIES_WITH_ATTRIBUTES_SpaceAfterAttribute"/>);
    ///     this rule matches every property line of the run with the same key,
    ///     so the engine groups the whole run into one column again.
    ///     Expression-bodied properties (no accessor brace) are left to the built-in rules.
    /// </summary>
    private void ALIGN_PROPERTIES_WITH_ATTRIBUTES_InnerBeforeName()
    {
        DescribeWithExternalKey<AlignatorSettingsKey, IntAlignRule>()
           .Name(nameof(AlignatorSettingsKey.ALIGN_PROPERTIES_WITH_ATTRIBUTES) + "_InnerBeforeName")
           .Where(
                Left().Satisfies((_, _) => true),
                Right().Satisfies((node, _) => node.NodeOrNull is IIdentifier),
                Parent().Satisfies((node, _) => node.NodeOrNull is IPropertyDeclaration)
            )
           .Switch(
                (CSharpFormatSettingsKey x) => x.INT_ALIGN_PROPERTIES,
                When<AlignatorSettingsKey, bool>(true).SwitchOnExternalKey(
                    (AlignatorSettingsKey x) => x.ALIGN_PROPERTIES_WITH_ATTRIBUTES,
                    When(true).Calculate((formattingRangeContext, _) => CalculateInnerColumnKey(formattingRangeContext, "BeforeName"))
                )
            )
           .Build();
    }

    /// <summary>
    ///     Aligns the gap between the declared name and the opening brace
    ///     of the accessor list of every accessor-bodied property whose run contains an attributed property,
    ///     with one shared key per block, so the braces of the whole run share one column -
    ///     see <see cref="ALIGN_PROPERTIES_WITH_ATTRIBUTES_InnerBeforeName"/>.
    /// </summary>
    private void ALIGN_PROPERTIES_WITH_ATTRIBUTES_InnerBeforeBrace()
    {
        DescribeWithExternalKey<AlignatorSettingsKey, IntAlignRule>()
           .Name(nameof(AlignatorSettingsKey.ALIGN_PROPERTIES_WITH_ATTRIBUTES) + "_InnerBeforeBrace")
           .Where(
                Left().Satisfies((node, _) => node.NodeOrNull is IIdentifier),
                Right().HasType(CSharpTokenType.LBRACE),
                Parent().Satisfies((node, _) => node.NodeOrNull is IPropertyDeclaration || node.NodeOrNull?.Parent is IPropertyDeclaration)
            )
           .Switch(
                (CSharpFormatSettingsKey x) => x.INT_ALIGN_PROPERTIES,
                When<AlignatorSettingsKey, bool>(true).SwitchOnExternalKey(
                    (AlignatorSettingsKey x) => x.ALIGN_PROPERTIES_WITH_ATTRIBUTES,
                    When(true).Calculate((formattingRangeContext, _) => CalculateInnerColumnKey(formattingRangeContext, "BeforeBrace"))
                )
            )
           .Build();
    }

    /// <summary>
    ///     Shared key calculation of the inner-column rules: resolves the property of the gap,
    ///     and returns one shared key per block when the property is accessor-bodied
    ///     and its run contains an attributed property - so all property lines of the run form one alignment group,
    ///     whatever the built-in rules did with the attribute lines.
    /// </summary>
    private static IntAlignOptionValue? CalculateInnerColumnKey(object? formattingRangeContext, string keyPart)
    {
        if (formattingRangeContext is not FormattingRangeContext ctx)
        {
            return null;
        }

        var property = ctx.Parent.NodeOrNull as IPropertyDeclaration
                       ?? ctx.Parent.NodeOrNull?.Parent as IPropertyDeclaration;

        if (property is null || !HasAccessorBrace(property))
        {
            return null;
        }

        var blockOffset = property.GetContainingBlockOffset();

        if (blockOffset is null || ComputeRunAttributeWidth(property) <= 0)
        {
            return null;
        }

        return new IntAlignOptionValue(
            $"PropAttr$Inner${keyPart}$Block{blockOffset}",
            AlignatorPriority
        );
    }

    /// <summary>
    ///     Returns whether the property has an accessor list with an opening brace (not expression-bodied).
    /// </summary>
    private static bool HasAccessorBrace(IPropertyDeclaration property)
    {
        for (var child = property.FirstChild; child != null; child = child.NextSibling)
        {
            if (child is ITokenNode token && token.GetTokenType() == CSharpTokenType.LBRACE)
            {
                return true;
            }

            for (var grandChild = child.FirstChild; grandChild != null; grandChild = grandChild.NextSibling)
            {
                if (grandChild is ITokenNode grandToken && grandToken.GetTokenType() == CSharpTokenType.LBRACE)
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    ///     Pads the line-leading indent of every property declaration without attributes
    ///     by the width of the widest attribute section list (+ the space behind it)
    ///     of the attributed properties in the same run of consecutive member lines,
    ///     so the declaration starts of all properties of the run share one column -
    ///     together with <see cref="ALIGN_PROPERTIES_WITH_ATTRIBUTES_SpaceAfterAttribute"/>,
    ///     which pads the gap after the attribute section list of the attributed properties
    ///     to the same column.
    ///     Like every Alignator rule this additionally requires the built-in
    ///     <c>INT_ALIGN_INVOCATIONS</c> switch.
    /// </summary>
    private void ALIGN_PROPERTIES_WITH_ATTRIBUTES_Indent()
    {
        Describe<IndentingRule>()
           .Name(nameof(AlignatorSettingsKey.ALIGN_PROPERTIES_WITH_ATTRIBUTES))
           .Priority(AlignatorPriority)
           .Where(
                Node().Satisfies((node, _) => node.NodeOrNull is IPropertyDeclaration { FirstChild: not IAttributeSectionList })
            )
           .Switch(
                (CSharpFormatSettingsKey x) => x.INT_ALIGN_INVOCATIONS,
                When<AlignatorSettingsKey, bool>(true).SwitchOnExternalKey(
                    (AlignatorSettingsKey x) => x.ALIGN_PROPERTIES_WITH_ATTRIBUTES,
                    When(true).Calculate((node, _) =>
                        {
                            if (node is not VirtNode virtNode || virtNode.NodeOrNull is not IPropertyDeclaration property)
                            {
                                return null;
                            }

                            var extraIndent = ComputeRunAttributeWidth(property);

                            if (extraIndent <= 0)
                            {
                                return null;
                            }

                            // External with multiplier 0 keeps the enclosing body's indent
                            // and adds the attribute width on top of it
                            return new ConstantOptionNode(
                                new IndentOptionValue(IndentType.External, 0, new Whitespace(0, extraIndent)));
                        }
                    )
                )
            )
           .Build();
    }

    /// <summary>
    ///     Returns the width the widest attribute section list of the run around the given property
    ///     occupies on its last line, plus the one space behind the closing bracket -
    ///     i.e. the column offset the attributed properties' declaration starts have.
    ///     A property with several attribute sections (<c>[A][B]</c>) counts the whole list.
    ///     The run is the maximal sequence of member declarations around the property
    ///     whose gaps contain exactly one line break; a blank line ends the run.
    ///     Returns 0 when the property's run contains no attributed property.
    /// </summary>
    private static int ComputeRunAttributeWidth(IPropertyDeclaration property)
    {
        var body = property.Parent;

        if (body is null || body.Parent is not ITypeDeclaration)
        {
            return 0;
        }

        // Collect the member declarations of the body in order,
        // each with the number of line breaks in the gap before it
        var members = new List<(ITreeNode Node, int GapLineBreaks)>();
        var gapLineBreaks = 0;

        for (var child = body.FirstChild; child != null; child = child.NextSibling)
        {
            if (child is ITypeMemberDeclaration member)
            {
                members.Add((member, gapLineBreaks));
                gapLineBreaks = 0;
            }
            else
            {
                gapLineBreaks += CountLineBreaks(child.GetText());
            }
        }

        var index = members.FindIndex(m => ReferenceEquals(m.Node, property));

        if (index < 0)
        {
            return 0;
        }

        // Expand to the run of members on consecutive lines around the property
        var start = index;
        while (start > 0 && members[start].GapLineBreaks == 1)
        {
            start--;
        }

        var end = index;
        while (end < members.Count - 1 && members[end + 1].GapLineBreaks == 1)
        {
            end++;
        }

        var maxWidth = 0;

        for (var i = start; i <= end; i++)
        {
            if (members[i].Node is IPropertyDeclaration { FirstChild: IAttributeSectionList attributeSectionList })
            {
                maxWidth = Math.Max(maxWidth, AttributeSectionListWidth(attributeSectionList));
            }
        }

        return maxWidth;
    }

    /// <summary>
    ///     Returns the column width an attribute section list occupies on its last line,
    ///     plus the one space behind the closing bracket.
    ///     Several sections (<c>[A][B]</c>) are measured section by section plus one space between the sections,
    ///     which the formatter inserts between them.
    /// </summary>
    private static int AttributeSectionListWidth(IAttributeSectionList attributeSectionList)
    {
        var width = 0;
        var sections = 0;

        for (var child = attributeSectionList.FirstChild; child != null; child = child.NextSibling)
        {
            if (child is IAttributeSection section)
            {
                width += LastLineLength(section.GetText());
                sections++;
            }
        }

        if (sections == 0)
        {
            return 0;
        }

        // one space between the sections plus one space behind the closing bracket
        return width + sections;
    }

    private static int CountLineBreaks(string text)
    {
        var count = 0;
        foreach (var c in text)
        {
            if (c == '\n')
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>Returns the length of the last line of the text - the column the text ends at.</summary>
    private static int LastLineLength(string text)
    {
        var lastLineBreak = text.LastIndexOf('\n');
        return text.Length - lastLineBreak - 1;
    }
}
