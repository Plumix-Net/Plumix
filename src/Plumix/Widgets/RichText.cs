using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/basic.dart

namespace Plumix.Widgets;

/// A paragraph of rich text.
///
/// The [RichText] widget displays text that uses multiple different styles. The
/// text to display is described using a tree of [TextSpan] objects, each of
/// which has an associated style that is used for that subtree. The text might
/// break across multiple lines or might all be displayed on the same line
/// depending on the layout constraints.
///
/// Text displayed in a [RichText] widget must be explicitly styled. When
/// picking which style to use, consider using [DefaultTextStyle.Of] the current
/// [BuildContext] to provide defaults.
///
/// See also:
///
///  * [TextStyle], which discusses how to style text.
///  * [TextSpan], which is used to describe the text in a paragraph.
///  * [Text], which automatically applies the ambient styles described by a
///    [DefaultTextStyle] to a single string.
public class RichText : MultiChildRenderObjectWidget
{
    /// Creates a paragraph of rich text.
    ///
    /// The [MaxLines] property may be null (and indeed defaults to null), but if
    /// it is not null, it must be greater than zero.
    public RichText(
        InlineSpan text,
        TextAlign textAlign = TextAlign.Start,
        TextDirection? textDirection = null,
        bool softWrap = true,
        TextOverflow overflow = TextOverflow.Clip,
        TextScaler? textScaler = null,
        double textScaleFactor = 1.0,
        int? maxLines = null,
        Locale? locale = null,
        StrutStyle? strutStyle = null,
        TextWidthBasis textWidthBasis = TextWidthBasis.Parent,
        TextHeightBehavior? textHeightBehavior = null,
        ISelectionRegistrar? selectionRegistrar = null,
        Color? selectionColor = null,
        Hyphens hyphens = Hyphens.Manual,
        Key? key = null)
        : base(WidgetSpan.ExtractFromInlineSpan(text, ResolveTextScaler(textScaler, textScaleFactor)), key)
    {
        ArgumentNullException.ThrowIfNull(text);
        DebugAssertions.Assert(maxLines is null or > 0);
        DebugAssertions.Assert(selectionRegistrar is null || selectionColor is not null);
        DebugAssertions.Assert(
            textScaleFactor == 1.0 || textScaler is null || ReferenceEquals(textScaler, Painting.TextScaler.NoScaling),
            "Use textScaler instead.");

        Text = text;
        TextAlign = textAlign;
        TextDirection = textDirection;
        SoftWrap = softWrap;
        Overflow = overflow;
        TextScaler = ResolveTextScaler(textScaler, textScaleFactor);
        MaxLines = maxLines;
        Locale = locale;
        StrutStyle = strutStyle;
        TextWidthBasis = textWidthBasis;
        TextHeightBehavior = textHeightBehavior;
        SelectionRegistrar = selectionRegistrar;
        SelectionColor = selectionColor;
        Hyphens = hyphens;
    }

    /// The text to display in this widget.
    public InlineSpan Text { get; }

    /// How the text should be aligned horizontally.
    public TextAlign TextAlign { get; }

    /// The directionality of the text.
    ///
    /// This decides how [TextAlign.Start], [TextAlign.End] and [TextAlign.Justify]
    /// values are interpreted. Defaults to the ambient [Directionality], if any.
    public TextDirection? TextDirection { get; }

    /// Whether the text should break at soft line breaks.
    public bool SoftWrap { get; }

    /// How visual overflow should be handled.
    public TextOverflow Overflow { get; }

    /// The font scaling strategy to use when laying the text out.
    public TextScaler TextScaler { get; }

    /// The deprecated linear font scale compatibility value.
    public double TextScaleFactor => TextScaler.TextScaleFactor;

    /// An optional maximum number of lines for the text to span.
    public int? MaxLines { get; }

    /// Used to select a font when the same Unicode character can be rendered
    /// differently, depending on the locale.
    ///
    /// It's rarely necessary to set this property. By default its value
    /// is inherited from the enclosing app with `Localizations.maybeLocaleOf(context)`.
    public Locale? Locale { get; }

    /// The strut style to use. Strut style defines the strut, which sets minimum vertical layout metrics.
    public StrutStyle? StrutStyle { get; }

    /// Defines how to measure the width of the rendered text.
    public TextWidthBasis TextWidthBasis { get; }

    /// Defines how to apply [TextStyle.Height] over and under text.
    public TextHeightBehavior? TextHeightBehavior { get; }

    /// The behavior of soft hyphens (U+00AD) at a line break; see [TextPainter.Hyphens].
    public Hyphens Hyphens { get; }

    /// The [ISelectionRegistrar] this rich text subscribes to.
    public ISelectionRegistrar? SelectionRegistrar { get; }

    /// The color to use when painting the selection.
    public Color? SelectionColor { get; }

    public override RenderObject CreateRenderObject(BuildContext context)
    {
        DebugAssertions.Assert(TextDirection is not null || WidgetsDebug.DebugCheckHasDirectionality(context));
        return new RenderParagraph(
            Text,
            textAlign: TextAlign,
            textDirection: TextDirection ?? Directionality.Of(context),
            softWrap: SoftWrap,
            overflow: Overflow,
            textScaler: TextScaler,
            maxLines: MaxLines,
            strutStyle: StrutStyle,
            textWidthBasis: TextWidthBasis,
            textHeightBehavior: TextHeightBehavior,
            locale: ResolveLocale(context),
            registrar: SelectionRegistrar,
            selectionColor: SelectionColor,
            devicePixelRatio: GetDevicePixelRatio(context),
            hyphens: Hyphens);
    }

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        DebugAssertions.Assert(TextDirection is not null || WidgetsDebug.DebugCheckHasDirectionality(context));
        var paragraph = (RenderParagraph)renderObject;
        paragraph.Text = Text;
        paragraph.TextAlign = TextAlign;
        paragraph.TextDirection = TextDirection ?? Directionality.Of(context);
        paragraph.SoftWrap = SoftWrap;
        paragraph.Overflow = Overflow;
        paragraph.TextScaler = TextScaler;
        paragraph.MaxLines = MaxLines;
        paragraph.Locale = ResolveLocale(context);
        paragraph.StrutStyle = StrutStyle;
        paragraph.TextWidthBasis = TextWidthBasis;
        paragraph.TextHeightBehavior = TextHeightBehavior;
        paragraph.Hyphens = Hyphens;
        paragraph.SelectionColor = SelectionColor;
        paragraph.Registrar = SelectionRegistrar;
        paragraph.DevicePixelRatio = GetDevicePixelRatio(context);
    }

    // Dart's `locale ?? Localizations.maybeLocaleOf(context)`; the paragraph carries the locale as a
    // BCP-47 tag (see docs/ai/DIVERGENCES.md, TextStyle row).
    private string? ResolveLocale(BuildContext context)
    {
        return (Locale ?? Localizations.MaybeLocaleOf(context))?.ToLanguageTag();
    }

    /// <inheritdoc />
    /// <remarks>Flutter's <c>RichText.debugFillProperties</c>.</remarks>
    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new EnumProperty<TextAlign>("textAlign", TextAlign, defaultValue: UI.TextAlign.Start));
        properties.Add(new EnumProperty<TextDirection>(
            "textDirection",
            TextDirection,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new FlagProperty(
            "softWrap",
            value: SoftWrap,
            ifTrue: "wrapping at box width",
            ifFalse: "no wrapping except at line break characters",
            showName: true));
        properties.Add(new EnumProperty<TextOverflow>("overflow", Overflow, defaultValue: TextOverflow.Clip));
        properties.Add(new DiagnosticsProperty<TextScaler>(
            "textScaler",
            TextScaler,
            defaultValue: Painting.TextScaler.NoScaling));
        properties.Add(new IntProperty("maxLines", MaxLines, ifNull: "unlimited"));
        properties.Add(new EnumProperty<TextWidthBasis>(
            "textWidthBasis",
            TextWidthBasis,
            defaultValue: UI.TextWidthBasis.Parent));
        properties.Add(new StringProperty("text", Text.ToPlainText()));
        properties.Add(new DiagnosticsProperty<Locale>("locale", Locale, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<StrutStyle>(
            "strutStyle",
            StrutStyle,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TextHeightBehavior?>(
            "textHeightBehavior",
            TextHeightBehavior,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new EnumProperty<Hyphens>("hyphens", Hyphens, defaultValue: UI.Hyphens.Manual));
    }

    private static double GetDevicePixelRatio(BuildContext context)
    {
        return MediaQuery.MaybeDevicePixelRatioOf(context)
               ?? View.MaybeOf(context)?.DevicePixelRatio
               ?? 1.0;
    }

    private static TextScaler ResolveTextScaler(TextScaler? textScaler, double textScaleFactor)
    {
        return (textScaler, textScaleFactor) switch
        {
            (null, 1.0) => Painting.TextScaler.NoScaling,
            (null, _) => Painting.TextScaler.Linear(textScaleFactor),
            _ when !ReferenceEquals(textScaler, Painting.TextScaler.NoScaling) => textScaler,
            _ when textScaleFactor == 1.0 => Painting.TextScaler.NoScaling,
            _ => Painting.TextScaler.Linear(textScaleFactor),
        };
    }
}
