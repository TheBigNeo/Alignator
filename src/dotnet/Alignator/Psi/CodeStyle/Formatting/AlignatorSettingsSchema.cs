#nullable enable

using JetBrains.Application.Components;

using JetBrains.Application.Settings;

using JetBrains.Application.Settings.Calculated.Interface;

using JetBrains.Lifetimes;

using JetBrains.ReSharper.Feature.Services.OptionPages;

using JetBrains.ReSharper.Feature.Services.OptionPages.CodeStyle;

using JetBrains.ReSharper.Features.Altering.CodeFormatter.CSharp;

using JetBrains.ReSharper.Psi.CSharp.CodeStyle.FormatSettings;

using TBN.Alignator.Helpers;

namespace TBN.Alignator.Psi.CodeStyle.Formatting;

/// <summary>
///     The <c>Alignator align arguments</c> part of the Others code style page:
///     one entry per Alignator setting,
///     each shown with a live preview that is produced by running the actual formatter
///     over the sample code loaded from the embedded example resources
///     via <see cref="AlignatorExamples"/>.
/// </summary>
[FormattingSettingsPresentationComponent]
public class AlignatorSettingsSchema : OthersPageSchemaPart
{

    public AlignatorSettingsSchema(Lifetime lifetime,
        IContextBoundSettingsStoreLive smartContext,
        IValueEditorViewModelFactory itemViewModelFactory,
        IComponentContainer container,
        ISettingsToHide settingsToHide,
        ICalculatedSettingsSchema calculatedSettingsSchema
    )
        : base(lifetime, smartContext, itemViewModelFactory, container, settingsToHide, calculatedSettingsSchema)
    {

    }


    protected override string PagePartName => "Alignator align arguments";


    protected override void DescribePart(SchemaBuilder builder)
    {

        // The formatter runs over the code that is given to the setting inside ItemFor.
        // That code is not inline here: every ItemFor loads the shared example resource
        // Examples/<KEY>.cs of its setting via AlignatorExamples.GetBefore -
        // the same embedded files that the tests and docs/Examples.md read -
        // so the preview can never drift from them.
        // It is used to demo the setting's effect.

        builder
            // The built-in column-alignment engine switch:
            // no Alignator rule takes effect unless 'align invocation arguments in columns' is enabled.
            // ItemFor binds to the original CSharpFormatSettingsKey entry,
            // so this is the same value as on the ReSharper formatting page - one setting, shown in both places.
            .ItemFor((CSharpFormatSettingsKey x) => x.INT_ALIGN_INVOCATIONS,
                AlignatorExamples.GetBefore(nameof(CSharpFormatSettingsKey.INT_ALIGN_INVOCATIONS)),
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_ARGUMENTS_NAMED,
                AlignatorExamples.GetBefore(nameof(AlignatorSettingsKey.ALIGN_ARGUMENTS_NAMED)),
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_ATTRIBUTE_ARGUMENTS,
                AlignatorExamples.GetBefore(nameof(AlignatorSettingsKey.ALIGN_ATTRIBUTE_ARGUMENTS)),
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_ATTRIBUTE_ARGUMENTS_CLOSING_PAREN,
                AlignatorExamples.GetBefore(nameof(AlignatorSettingsKey.ALIGN_ATTRIBUTE_ARGUMENTS_CLOSING_PAREN)),
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_ATTRIBUTE_ARGUMENTS_FIRST,
                AlignatorExamples.GetBefore(nameof(AlignatorSettingsKey.ALIGN_ATTRIBUTE_ARGUMENTS_FIRST)),
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_COLLECTION_INITIALIZER_CLOSING_BRACES,
                AlignatorExamples.GetBefore(nameof(AlignatorSettingsKey.ALIGN_COLLECTION_INITIALIZER_CLOSING_BRACES)),
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_COLLECTION_INITIALIZER_KEY_VALUES,
                AlignatorExamples.GetBefore(nameof(AlignatorSettingsKey.ALIGN_COLLECTION_INITIALIZER_KEY_VALUES)),
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_CONSTRUCTOR_ARGUMENTS,
                AlignatorExamples.GetBefore(nameof(AlignatorSettingsKey.ALIGN_CONSTRUCTOR_ARGUMENTS)),
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_CONSTRUCTOR_ARGUMENTS_FIRST,
                AlignatorExamples.GetBefore(nameof(AlignatorSettingsKey.ALIGN_CONSTRUCTOR_ARGUMENTS_FIRST)),
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_FUNCTION_ARGUMENTS,
                AlignatorExamples.GetBefore(nameof(AlignatorSettingsKey.ALIGN_FUNCTION_ARGUMENTS)),
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_FUNCTION_ARGUMENTS_CLOSING_PAREN,
                AlignatorExamples.GetBefore(nameof(AlignatorSettingsKey.ALIGN_FUNCTION_ARGUMENTS_CLOSING_PAREN)),
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_FUNCTION_ARGUMENTS_FIRST,
                AlignatorExamples.GetBefore(nameof(AlignatorSettingsKey.ALIGN_FUNCTION_ARGUMENTS_FIRST)),
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_OBJECT_INITIALIZER_ASSIGNMENTS,
                AlignatorExamples.GetBefore(nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_ASSIGNMENTS)),
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_OBJECT_INITIALIZER_CLOSING_BRACES,
                AlignatorExamples.GetBefore(nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_CLOSING_BRACES)),
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_OBJECT_INITIALIZER_OPENING_BRACES,
                AlignatorExamples.GetBefore(nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_OPENING_BRACES)),
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_OBJECT_INITIALIZER_OPENING_BRACES_DECLARED,
                AlignatorExamples.GetBefore(nameof(AlignatorSettingsKey.ALIGN_OBJECT_INITIALIZER_OPENING_BRACES_DECLARED)),
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_PROPERTIES_WITH_ATTRIBUTES,
                AlignatorExamples.GetBefore(nameof(AlignatorSettingsKey.ALIGN_PROPERTIES_WITH_ATTRIBUTES)),
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            .ItemFor((AlignatorSettingsKey x) => x.ALIGN_WITH_EXPRESSION_ASSIGNMENTS,
                AlignatorExamples.GetBefore(nameof(AlignatorSettingsKey.ALIGN_WITH_EXPRESSION_ASSIGNMENTS)),
                parseType: PreviewParseType.Member,
                previewFixup: IntAlignFixup)
            ;


        // Don't call Build() here, it will complain.
        // Build() is called in the parent schema's Describe() method.
    }


    /// <summary>
    ///     Fixup applied before every preview of this page: keeps the user's line breaks
    ///     and disables line wrapping, so the sample code keeps its hand-written layout
    ///     and only the alignment settings visibly change the preview.
    /// </summary>
    private static void IntAlignFixup(IContextBoundSettingsStore boundSettingsStore)
    {

        boundSettingsStore.SetValue<CSharpFormatSettingsKey, bool>(key => key.KEEP_USER_LINEBREAKS, true);
        boundSettingsStore.SetValue<CSharpFormatSettingsKey, bool>(key => key.WRAP_LINES,           false);
    }
}
