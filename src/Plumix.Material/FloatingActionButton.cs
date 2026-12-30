using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/floating_action_button.dart (and generated/fab_defaults_m3.g.dart).
// The Material 3 Expressive button and its defaults are in FloatingActionButtonM3E.cs.

/// <summary>Dart's private <c>_DefaultHeroTag</c>.</summary>
internal sealed class DefaultHeroTag
{
    public static readonly DefaultHeroTag Instance = new();

    private DefaultHeroTag()
    {
    }

    public override string ToString() => "<default FloatingActionButton tag>";
}

/// <summary>Dart's private <c>_FloatingActionButtonType</c>.</summary>
internal enum FloatingActionButtonType
{
    Regular,
    Small,
    Large,
    Extended,
}

/// <summary>
/// A Material Design floating action button: a circular (Material 2) or rounded (Material 3) icon button that hovers
/// over content to promote a primary action in the application.
/// </summary>
/// <remarks>
/// Leaving <c>heroTag</c> out uses a default tag shared by all floating action buttons, like in Flutter; passing
/// <see langword="null"/> explicitly turns the hero off. <c>heroTagExpression</c> only tells the two apart and is
/// filled in by the compiler.
/// <para>To use the Material 3 Expressive style, set <see cref="FloatingActionButtonThemeData.Variant"/> to
/// <see cref="StyleVariant.Material3Expressive"/>.</para>
/// </remarks>
public class FloatingActionButton : StatelessWidget
{
    /// <summary>Creates a floating action button, 56 pixels large or 40 when <paramref name="mini"/>.</summary>
    public FloatingActionButton(
        Action? onPressed,
        Widget? child = null,
        string? tooltip = null,
        Color? foregroundColor = null,
        Color? backgroundColor = null,
        Color? focusColor = null,
        Color? hoverColor = null,
        Color? splashColor = null,
        object? heroTag = null,
        double? elevation = null,
        double? focusElevation = null,
        double? hoverElevation = null,
        double? highlightElevation = null,
        double? disabledElevation = null,
        MouseCursor? mouseCursor = null,
        bool mini = false,
        ShapeBorder? shape = null,
        Clip clipBehavior = Clip.None,
        FocusNode? focusNode = null,
        bool autofocus = false,
        MaterialTapTargetSize? materialTapTargetSize = null,
        bool isExtended = false,
        bool? enableFeedback = null,
        Key? key = null,
        [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(heroTag))]
        string? heroTagExpression = null) : this(
            type: mini ? FloatingActionButtonType.Small : FloatingActionButtonType.Regular,
            isExtended: isExtended,
            extendedLabel: null,
            onPressed: onPressed,
            child: child,
            tooltip: tooltip,
            foregroundColor: foregroundColor,
            backgroundColor: backgroundColor,
            focusColor: focusColor,
            hoverColor: hoverColor,
            splashColor: splashColor,
            heroTag: heroTagExpression is null ? DefaultHeroTag.Instance : heroTag,
            elevation: elevation,
            focusElevation: focusElevation,
            hoverElevation: hoverElevation,
            highlightElevation: highlightElevation,
            disabledElevation: disabledElevation,
            mouseCursor: mouseCursor,
            shape: shape,
            clipBehavior: clipBehavior,
            focusNode: focusNode,
            autofocus: autofocus,
            materialTapTargetSize: materialTapTargetSize,
            enableFeedback: enableFeedback,
            extendedIconLabelSpacing: null,
            extendedPadding: null,
            extendedTextStyle: null,
            key: key)
    {
    }

    private FloatingActionButton(
        FloatingActionButtonType type,
        bool isExtended,
        Widget? extendedLabel,
        Action? onPressed,
        Widget? child,
        string? tooltip,
        Color? foregroundColor,
        Color? backgroundColor,
        Color? focusColor,
        Color? hoverColor,
        Color? splashColor,
        object? heroTag,
        double? elevation,
        double? focusElevation,
        double? hoverElevation,
        double? highlightElevation,
        double? disabledElevation,
        MouseCursor? mouseCursor,
        ShapeBorder? shape,
        Clip clipBehavior,
        FocusNode? focusNode,
        bool autofocus,
        MaterialTapTargetSize? materialTapTargetSize,
        bool? enableFeedback,
        double? extendedIconLabelSpacing,
        EdgeInsetsGeometry? extendedPadding,
        TextStyle? extendedTextStyle,
        Key? key) : base(key)
    {
        DebugAssertions.Assert(elevation is null || elevation >= 0.0);
        DebugAssertions.Assert(focusElevation is null || focusElevation >= 0.0);
        DebugAssertions.Assert(hoverElevation is null || hoverElevation >= 0.0);
        DebugAssertions.Assert(highlightElevation is null || highlightElevation >= 0.0);
        DebugAssertions.Assert(disabledElevation is null || disabledElevation >= 0.0);

        Type = type;
        Mini = type == FloatingActionButtonType.Small;
        ExtendedLabel = extendedLabel;
        IsExtended = isExtended;
        OnPressed = onPressed;
        Child = child;
        Tooltip = tooltip;
        ForegroundColor = foregroundColor;
        BackgroundColor = backgroundColor;
        FocusColor = focusColor;
        HoverColor = hoverColor;
        SplashColor = splashColor;
        HeroTag = heroTag;
        Elevation = elevation;
        FocusElevation = focusElevation;
        HoverElevation = hoverElevation;
        HighlightElevation = highlightElevation;
        DisabledElevation = disabledElevation;
        MouseCursor = mouseCursor;
        Shape = shape;
        ClipBehavior = clipBehavior;
        FocusNode = focusNode;
        Autofocus = autofocus;
        MaterialTapTargetSize = materialTapTargetSize;
        EnableFeedback = enableFeedback;
        ExtendedIconLabelSpacing = extendedIconLabelSpacing;
        ExtendedPadding = extendedPadding;
        ExtendedTextStyle = extendedTextStyle;
    }

    /// <summary>
    /// Creates a small floating action button, 40 pixels large. Dart's <c>FloatingActionButton.small</c>.
    /// </summary>
    public static FloatingActionButton Small(
        Action? onPressed,
        Widget? child = null,
        string? tooltip = null,
        Color? foregroundColor = null,
        Color? backgroundColor = null,
        Color? focusColor = null,
        Color? hoverColor = null,
        Color? splashColor = null,
        object? heroTag = null,
        double? elevation = null,
        double? focusElevation = null,
        double? hoverElevation = null,
        double? highlightElevation = null,
        double? disabledElevation = null,
        MouseCursor? mouseCursor = null,
        ShapeBorder? shape = null,
        Clip clipBehavior = Clip.None,
        FocusNode? focusNode = null,
        bool autofocus = false,
        MaterialTapTargetSize? materialTapTargetSize = null,
        bool? enableFeedback = null,
        Key? key = null,
        [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(heroTag))]
        string? heroTagExpression = null) => new(
        type: FloatingActionButtonType.Small,
        isExtended: false,
        extendedLabel: null,
        onPressed: onPressed,
        child: child,
        tooltip: tooltip,
        foregroundColor: foregroundColor,
        backgroundColor: backgroundColor,
        focusColor: focusColor,
        hoverColor: hoverColor,
        splashColor: splashColor,
        heroTag: heroTagExpression is null ? DefaultHeroTag.Instance : heroTag,
        elevation: elevation,
        focusElevation: focusElevation,
        hoverElevation: hoverElevation,
        highlightElevation: highlightElevation,
        disabledElevation: disabledElevation,
        mouseCursor: mouseCursor,
        shape: shape,
        clipBehavior: clipBehavior,
        focusNode: focusNode,
        autofocus: autofocus,
        materialTapTargetSize: materialTapTargetSize,
        enableFeedback: enableFeedback,
        extendedIconLabelSpacing: null,
        extendedPadding: null,
        extendedTextStyle: null,
        key: key);

    /// <summary>
    /// Creates a large floating action button, 96 pixels large. Dart's <c>FloatingActionButton.large</c>.
    /// </summary>
    public static FloatingActionButton Large(
        Action? onPressed,
        Widget? child = null,
        string? tooltip = null,
        Color? foregroundColor = null,
        Color? backgroundColor = null,
        Color? focusColor = null,
        Color? hoverColor = null,
        Color? splashColor = null,
        object? heroTag = null,
        double? elevation = null,
        double? focusElevation = null,
        double? hoverElevation = null,
        double? highlightElevation = null,
        double? disabledElevation = null,
        MouseCursor? mouseCursor = null,
        ShapeBorder? shape = null,
        Clip clipBehavior = Clip.None,
        FocusNode? focusNode = null,
        bool autofocus = false,
        MaterialTapTargetSize? materialTapTargetSize = null,
        bool? enableFeedback = null,
        Key? key = null,
        [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(heroTag))]
        string? heroTagExpression = null) => new(
        type: FloatingActionButtonType.Large,
        isExtended: false,
        extendedLabel: null,
        onPressed: onPressed,
        child: child,
        tooltip: tooltip,
        foregroundColor: foregroundColor,
        backgroundColor: backgroundColor,
        focusColor: focusColor,
        hoverColor: hoverColor,
        splashColor: splashColor,
        heroTag: heroTagExpression is null ? DefaultHeroTag.Instance : heroTag,
        elevation: elevation,
        focusElevation: focusElevation,
        hoverElevation: hoverElevation,
        highlightElevation: highlightElevation,
        disabledElevation: disabledElevation,
        mouseCursor: mouseCursor,
        shape: shape,
        clipBehavior: clipBehavior,
        focusNode: focusNode,
        autofocus: autofocus,
        materialTapTargetSize: materialTapTargetSize,
        enableFeedback: enableFeedback,
        extendedIconLabelSpacing: null,
        extendedPadding: null,
        extendedTextStyle: null,
        key: key);

    /// <summary>
    /// Creates a wider, stadium (Material 2) or rounded (Material 3) floating action button with an optional
    /// <paramref name="icon"/> and a <paramref name="label"/>. Dart's <c>FloatingActionButton.extended</c>.
    /// </summary>
    public static FloatingActionButton Extended(
        Widget label,
        Action? onPressed,
        Widget? icon = null,
        string? tooltip = null,
        Color? foregroundColor = null,
        Color? backgroundColor = null,
        Color? focusColor = null,
        Color? hoverColor = null,
        Color? splashColor = null,
        object? heroTag = null,
        double? elevation = null,
        double? focusElevation = null,
        double? hoverElevation = null,
        double? highlightElevation = null,
        double? disabledElevation = null,
        MouseCursor? mouseCursor = null,
        ShapeBorder? shape = null,
        bool isExtended = true,
        Clip clipBehavior = Clip.None,
        FocusNode? focusNode = null,
        bool autofocus = false,
        double? extendedIconLabelSpacing = null,
        EdgeInsetsGeometry? extendedPadding = null,
        TextStyle? extendedTextStyle = null,
        MaterialTapTargetSize? materialTapTargetSize = null,
        bool? enableFeedback = null,
        Key? key = null,
        [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(heroTag))]
        string? heroTagExpression = null)
    {
        ArgumentNullException.ThrowIfNull(label);
        return new FloatingActionButton(
            type: FloatingActionButtonType.Extended,
            isExtended: isExtended,
            extendedLabel: label,
            onPressed: onPressed,
            child: icon,
            tooltip: tooltip,
            foregroundColor: foregroundColor,
            backgroundColor: backgroundColor,
            focusColor: focusColor,
            hoverColor: hoverColor,
            splashColor: splashColor,
            heroTag: heroTagExpression is null ? DefaultHeroTag.Instance : heroTag,
            elevation: elevation,
            focusElevation: focusElevation,
            hoverElevation: hoverElevation,
            highlightElevation: highlightElevation,
            disabledElevation: disabledElevation,
            mouseCursor: mouseCursor,
            shape: shape,
            clipBehavior: clipBehavior,
            focusNode: focusNode,
            autofocus: autofocus,
            materialTapTargetSize: materialTapTargetSize,
            enableFeedback: enableFeedback,
            extendedIconLabelSpacing: extendedIconLabelSpacing,
            extendedPadding: extendedPadding,
            extendedTextStyle: extendedTextStyle,
            key: key);
    }

    public Widget? Child { get; }

    public string? Tooltip { get; }

    /// <summary>The default foreground color for icons and text within the button.</summary>
    /// <remarks>
    /// In Material 3 Expressive, the default <see cref="SplashColor"/>, <see cref="FocusColor"/> and
    /// <see cref="HoverColor"/> are derived from this color.
    /// </remarks>
    public Color? ForegroundColor { get; }

    public Color? BackgroundColor { get; }

    /// <summary>The color to use for filling the button when it has input focus.</summary>
    /// <remarks>
    /// In Material 3, defaults to <see cref="ColorScheme.OnPrimaryContainer"/> with opacity 0.1. In Material 2, it
    /// defaults to <see cref="ThemeData.FocusColor"/>. In Material 3 Expressive, defaults to the effective
    /// <see cref="ForegroundColor"/> with opacity 0.1.
    /// </remarks>
    public Color? FocusColor { get; }

    /// <summary>The color to use for filling the button when a pointer is hovering over it.</summary>
    /// <remarks>
    /// In Material 3, defaults to <see cref="ColorScheme.OnPrimaryContainer"/> with opacity 0.08. In Material 2, it
    /// defaults to <see cref="ThemeData.HoverColor"/>. In Material 3 Expressive, defaults to the effective
    /// <see cref="ForegroundColor"/> with opacity 0.08.
    /// </remarks>
    public Color? HoverColor { get; }

    /// <summary>The splash color for this button's <see cref="InkWell"/>.</summary>
    /// <remarks>
    /// In Material 3, defaults to <see cref="ColorScheme.OnPrimaryContainer"/> with opacity 0.1. In Material 2, it
    /// defaults to <see cref="ThemeData.SplashColor"/>. In Material 3 Expressive, defaults to the effective
    /// <see cref="ForegroundColor"/> with opacity 0.1.
    /// </remarks>
    public Color? SplashColor { get; }

    public object? HeroTag { get; }

    public Action? OnPressed { get; }

    public MouseCursor? MouseCursor { get; }

    public double? Elevation { get; }

    /// <summary>The z-coordinate at which to place this button when it has the input focus. Defaults to 6.</summary>
    public double? FocusElevation { get; }

    public double? HoverElevation { get; }

    /// <summary>The z-coordinate at which to place this button when the user is touching it.</summary>
    /// <remarks>In Material 3 and Material 3 Expressive, defaults to 6. In Material 2, defaults to 12.</remarks>
    public double? HighlightElevation { get; }

    public double? DisabledElevation { get; }

    public bool Mini { get; }

    /// <summary>The shape of the button's <see cref="Material"/>.</summary>
    /// <remarks>In Material 3 Expressive, this must be an <see cref="OutlinedBorder"/>.</remarks>
    public ShapeBorder? Shape { get; }

    public Clip ClipBehavior { get; }

    public bool IsExtended { get; }

    public FocusNode? FocusNode { get; }

    public bool Autofocus { get; }

    public MaterialTapTargetSize? MaterialTapTargetSize { get; }

    public bool? EnableFeedback { get; }

    public double? ExtendedIconLabelSpacing { get; }

    /// <summary>The padding between the start and end of an extended button and its content.</summary>
    /// <remarks>
    /// Defaults to 16 (with an icon) or 20 at the start and 20 at the end. In Material 3 Expressive, the default is 16
    /// on both sides.
    /// </remarks>
    public EdgeInsetsGeometry? ExtendedPadding { get; }

    /// <summary>The text style for an extended button's label.</summary>
    /// <remarks>
    /// Defaults to <see cref="TextTheme.LabelLarge"/>, with a letter spacing of 1.2 in Material 2. In Material 3
    /// Expressive, <see cref="TextTheme.TitleMedium"/> is used.
    /// </remarks>
    public TextStyle? ExtendedTextStyle { get; }

    private FloatingActionButtonType Type { get; }

    private Widget? ExtendedLabel { get; }

    public override Widget Build(BuildContext context)
    {
        bool useMaterial3Expressive = Theme.Of(context).UseMaterial3
                                      && FloatingActionButtonTheme.VariantOf(context)
                                      == StyleVariant.Material3Expressive;
        Widget result = useMaterial3Expressive
            ? BuildMaterial3Expressive(context)
            : BuildRawMaterialButton(context);

        if (Tooltip is not null)
        {
            result = new Tooltip(message: Tooltip, child: result);
        }

        if (HeroTag is not null)
        {
            result = new Hero(tag: HeroTag, child: result);
        }

        return new MergeSemantics(child: result);
    }

    private Widget BuildMaterial3Expressive(BuildContext context)
    {
        DebugAssertions.Assert(
            Shape is null or OutlinedBorder,
            "In Material 3 Expressive, FloatingActionButton.Shape must be an OutlinedBorder.");
        FloatingActionButtonThemeData fabTheme = FloatingActionButtonTheme.Of(context);
        bool isExtendedType = Type == FloatingActionButtonType.Extended;
        Widget? resolvedChild = Child;
        if (isExtendedType)
        {
            double iconLabelSpacing = ExtendedIconLabelSpacing
                                      ?? fabTheme.ExtendedIconLabelSpacing
                                      ?? FloatingActionButtonDefaultsM3E.ExtendedIconLabelSpacing;
            resolvedChild = new ChildOverflowBox(
                child: new Row(mainAxisSize: MainAxisSize.Min, children: ExtendedChildren(iconLabelSpacing)));
        }

        return new FloatingActionButtonM3E(
            type: Type,
            foregroundColor: ForegroundColor,
            onPressed: OnPressed,
            style: FloatingActionButtonM3E.StyleM3E(
                foregroundColor: ForegroundColor,
                backgroundColor: BackgroundColor,
                focusColor: FocusColor,
                hoverColor: HoverColor,
                splashColor: SplashColor,
                elevation: Elevation,
                focusElevation: FocusElevation,
                hoverElevation: HoverElevation,
                highlightElevation: HighlightElevation,
                // As in Material 3, a DisabledElevation from the theme takes precedence over the widget's elevation.
                disabledElevation: DisabledElevation ?? (fabTheme.DisabledElevation is null ? Elevation : null),
                shape: Shape,
                padding: isExtendedType ? ExtendedPadding : null,
                textStyle: isExtendedType ? ExtendedTextStyle : null,
                mouseCursor: MouseCursor is null
                    ? null
                    : WidgetStateProperty<MouseCursor?>.ResolveWith(states =>
                        WidgetStateProperty<MouseCursor?>.ResolveAs(MouseCursor, states)),
                tapTargetSize: MaterialTapTargetSize,
                enableFeedback: EnableFeedback),
            focusNode: FocusNode,
            autofocus: Autofocus,
            clipBehavior: ClipBehavior,
            child: resolvedChild);
    }

    private List<Widget> ExtendedChildren(double iconLabelSpacing)
    {
        List<Widget> children = [];
        if (Child is not null)
        {
            children.Add(Child);
            if (IsExtended)
            {
                children.Add(new SizedBox(width: iconLabelSpacing));
            }
        }

        if (IsExtended)
        {
            children.Add(ExtendedLabel!);
        }

        return children;
    }

    private Widget BuildRawMaterialButton(BuildContext context)
    {
        ThemeData theme = Theme.Of(context);
        FloatingActionButtonThemeData fabTheme = FloatingActionButtonTheme.Of(context);
        FloatingActionButtonThemeData defaults = theme.UseMaterial3
            ? FloatingActionButtonDefaults.M3(context, Type, Child is not null)
            : FloatingActionButtonDefaults.M2(context, Type, Child is not null);

        Color foregroundColor = ForegroundColor ?? fabTheme.ForegroundColor ?? defaults.ForegroundColor!;
        Color backgroundColor = BackgroundColor ?? fabTheme.BackgroundColor ?? defaults.BackgroundColor!;
        Color focusColor = FocusColor ?? fabTheme.FocusColor ?? defaults.FocusColor!;
        Color hoverColor = HoverColor ?? fabTheme.HoverColor ?? defaults.HoverColor!;
        Color splashColor = SplashColor ?? fabTheme.SplashColor ?? defaults.SplashColor!;
        double elevation = Elevation ?? fabTheme.Elevation ?? defaults.Elevation!.Value;
        double focusElevation = FocusElevation ?? fabTheme.FocusElevation ?? defaults.FocusElevation!.Value;
        double hoverElevation = HoverElevation ?? fabTheme.HoverElevation ?? defaults.HoverElevation!.Value;
        double disabledElevation = DisabledElevation
                                   ?? fabTheme.DisabledElevation
                                   ?? defaults.DisabledElevation
                                   ?? elevation;
        double highlightElevation = HighlightElevation
                                    ?? fabTheme.HighlightElevation
                                    ?? defaults.HighlightElevation!.Value;
        MaterialTapTargetSize materialTapTargetSize = MaterialTapTargetSize ?? theme.MaterialTapTargetSize;
        bool enableFeedback = EnableFeedback ?? fabTheme.EnableFeedback ?? defaults.EnableFeedback!.Value;
        double iconSize = fabTheme.IconSize ?? defaults.IconSize!.Value;
        TextStyle extendedTextStyle = (ExtendedTextStyle ?? fabTheme.ExtendedTextStyle ?? defaults.ExtendedTextStyle!)
            .CopyWith(color: foregroundColor);
        ShapeBorder shape = Shape ?? fabTheme.Shape ?? defaults.Shape!;

        BoxConstraints sizeConstraints;
        Widget? resolvedChild = Child is not null
            ? IconTheme.Merge(data: new IconThemeData(Size: iconSize), child: Child)
            : Child;
        switch (Type)
        {
            case FloatingActionButtonType.Small:
                sizeConstraints = fabTheme.SmallSizeConstraints ?? defaults.SmallSizeConstraints!.Value;
                break;
            case FloatingActionButtonType.Large:
                sizeConstraints = fabTheme.LargeSizeConstraints ?? defaults.LargeSizeConstraints!.Value;
                break;
            case FloatingActionButtonType.Extended:
                sizeConstraints = fabTheme.ExtendedSizeConstraints ?? defaults.ExtendedSizeConstraints!.Value;
                double iconLabelSpacing = ExtendedIconLabelSpacing ?? fabTheme.ExtendedIconLabelSpacing ?? 8.0;
                EdgeInsetsGeometry padding = ExtendedPadding
                                             ?? fabTheme.ExtendedPadding
                                             ?? defaults.ExtendedPadding!.Value;
                resolvedChild = new ChildOverflowBox(
                    child: new Padding(
                        padding,
                        child: new Row(
                            mainAxisSize: MainAxisSize.Min,
                            children: ExtendedChildren(iconLabelSpacing))));
                break;
            default:
                sizeConstraints = fabTheme.SizeConstraints ?? defaults.SizeConstraints!.Value;
                break;
        }

        return new RawMaterialButton(
            onPressed: OnPressed,
            mouseCursor: new FloatingActionButtonEffectiveMouseCursor(MouseCursor, fabTheme.MouseCursor),
            elevation: elevation,
            focusElevation: focusElevation,
            hoverElevation: hoverElevation,
            highlightElevation: highlightElevation,
            disabledElevation: disabledElevation,
            constraints: sizeConstraints,
            materialTapTargetSize: materialTapTargetSize,
            fillColor: backgroundColor,
            focusColor: focusColor,
            hoverColor: hoverColor,
            splashColor: splashColor,
            textStyle: extendedTextStyle,
            shape: shape,
            clipBehavior: ClipBehavior,
            focusNode: FocusNode,
            autofocus: Autofocus,
            enableFeedback: enableFeedback,
            child: resolvedChild);
    }

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        object nullDefault = DiagnosticsDefaults.NullValue;
        base.DebugFillProperties(properties);
        properties.Add(new ObjectFlagProperty<Action>("onPressed", OnPressed, ifNull: "disabled"));
        properties.Add(new StringProperty("tooltip", Tooltip, defaultValue: nullDefault));
        properties.Add(new ColorProperty("foregroundColor", ForegroundColor, defaultValue: nullDefault));
        properties.Add(new ColorProperty("backgroundColor", BackgroundColor, defaultValue: nullDefault));
        properties.Add(new ColorProperty("focusColor", FocusColor, defaultValue: nullDefault));
        properties.Add(new ColorProperty("hoverColor", HoverColor, defaultValue: nullDefault));
        properties.Add(new ColorProperty("splashColor", SplashColor, defaultValue: nullDefault));
        properties.Add(new ObjectFlagProperty<object>("heroTag", HeroTag, ifPresent: "hero"));
        properties.Add(new DoubleProperty("elevation", Elevation, defaultValue: nullDefault));
        properties.Add(new DoubleProperty("focusElevation", FocusElevation, defaultValue: nullDefault));
        properties.Add(new DoubleProperty("hoverElevation", HoverElevation, defaultValue: nullDefault));
        properties.Add(new DoubleProperty("highlightElevation", HighlightElevation, defaultValue: nullDefault));
        properties.Add(new DoubleProperty("disabledElevation", DisabledElevation, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<ShapeBorder>("shape", Shape, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<FocusNode>("focusNode", FocusNode, defaultValue: nullDefault));
        properties.Add(new FlagProperty("isExtended", value: IsExtended, ifTrue: "extended"));
        properties.Add(new DiagnosticsProperty<MaterialTapTargetSize?>(
            "materialTapTargetSize",
            MaterialTapTargetSize,
            defaultValue: nullDefault));
    }
}

/// <summary>
/// Dart's private <c>_EffectiveMouseCursor</c>: the widget's cursor, the theme's one or the adaptive clickable cursor,
/// resolved by <see cref="RawMaterialButton"/> against the button's current states.
/// </summary>
internal sealed class FloatingActionButtonEffectiveMouseCursor(
    MouseCursor? widgetCursor,
    IWidgetStateProperty<MouseCursor?>? themeCursor)
    : WidgetStateMouseCursor("WidgetStateMouseCursor(FloatActionButton)")
{
    public MouseCursor? WidgetCursor { get; } = widgetCursor;

    public IWidgetStateProperty<MouseCursor?>? ThemeCursor { get; } = themeCursor;

    public override MouseCursor Resolve(IReadOnlySet<WidgetState> states) =>
        WidgetStateProperty<MouseCursor?>.ResolveAs(WidgetCursor, states)
        ?? ThemeCursor?.Resolve(states)
        ?? AdaptiveClickable.Resolve(states);
}

/// <summary>
/// Dart's private <c>_ChildOverflowBox</c>: a widget that lets its child overflow the parent's constraints, so that the
/// button's transition between extended and collapsed (a hero flight) does not report overflow.
/// </summary>
internal sealed class ChildOverflowBox(Widget? child = null) : SingleChildRenderObjectWidget(child)
{
    public override RenderObject CreateRenderObject(BuildContext context) =>
        new RenderChildOverflowBox(Directionality.Of(context));

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject) =>
        ((RenderChildOverflowBox)renderObject).TextDirection = Directionality.Of(context);
}

/// <summary>Dart's private <c>_RenderChildOverflowBox</c>.</summary>
internal sealed class RenderChildOverflowBox(TextDirection? textDirection = null)
    : RenderAligningShiftedBox(Plumix.Rendering.Alignment.Center, textDirection)
{
    protected override double ComputeMinIntrinsicWidth(double height) => 0.0;

    protected override double ComputeMinIntrinsicHeight(double width) => 0.0;

    protected override Size ComputeDryLayout(BoxConstraints constraints) => Child is { } child
        ? SizeFor(constraints, child.GetDryLayout(BoxConstraints.Unbounded))
        : constraints.Biggest;

    protected override void PerformLayout()
    {
        BoxConstraints constraints = Constraints;
        if (Child is { } child)
        {
            child.Layout(BoxConstraints.Unbounded, parentUsesSize: true);
            Size = SizeFor(constraints, child.Size);
            AlignChild();
        }
        else
        {
            Size = constraints.Biggest;
        }
    }

    private static Size SizeFor(BoxConstraints constraints, Size childSize) => new(
        Math.Max(constraints.MinWidth, Math.Min(constraints.MaxWidth, childSize.Width)),
        Math.Max(constraints.MinHeight, Math.Min(constraints.MaxHeight, childSize.Height)));
}

/// <summary>Dart's private <c>_FABDefaultsM2</c> and <c>_FABDefaultsM3</c>.</summary>
internal static class FloatingActionButtonDefaults
{
    public static FloatingActionButtonThemeData M2(BuildContext context, FloatingActionButtonType type, bool hasChild)
    {
        ThemeData theme = Theme.Of(context);
        ColorScheme colors = theme.ColorScheme;
        return new FloatingActionButtonThemeData(
            Elevation: 6,
            FocusElevation: 6,
            HoverElevation: 8,
            HighlightElevation: 12,
            EnableFeedback: true,
            SizeConstraints: BoxConstraints.TightFor(width: 56.0, height: 56.0),
            SmallSizeConstraints: BoxConstraints.TightFor(width: 40.0, height: 40.0),
            LargeSizeConstraints: BoxConstraints.TightFor(width: 96.0, height: 96.0),
            ExtendedSizeConstraints: BoxConstraints.TightFor(height: 48.0),
            ExtendedIconLabelSpacing: 8.0,
            ForegroundColor: colors.OnSecondary,
            BackgroundColor: colors.Secondary,
            FocusColor: theme.FocusColor,
            HoverColor: theme.HoverColor,
            SplashColor: theme.SplashColor,
            Shape: type == FloatingActionButtonType.Extended ? new StadiumBorder() : new CircleBorder(),
            IconSize: type == FloatingActionButtonType.Large ? 36.0 : 24.0,
            ExtendedPadding: ExtendedPadding(type, hasChild),
            ExtendedTextStyle: theme.TextTheme.LabelLarge!.CopyWith(letterSpacing: 1.2));
    }

    public static FloatingActionButtonThemeData M3(BuildContext context, FloatingActionButtonType type, bool hasChild)
    {
        ThemeData theme = Theme.Of(context);
        ColorScheme colors = theme.ColorScheme;
        return new FloatingActionButtonThemeData(
            Elevation: 6.0,
            FocusElevation: 6.0,
            HoverElevation: 8.0,
            HighlightElevation: 6.0,
            EnableFeedback: true,
            SizeConstraints: BoxConstraints.TightFor(width: 56.0, height: 56.0),
            SmallSizeConstraints: BoxConstraints.TightFor(width: 40.0, height: 40.0),
            LargeSizeConstraints: BoxConstraints.TightFor(width: 96.0, height: 96.0),
            ExtendedSizeConstraints: BoxConstraints.TightFor(height: 56.0),
            ExtendedIconLabelSpacing: 8.0,
            ForegroundColor: colors.OnPrimaryContainer,
            BackgroundColor: colors.PrimaryContainer,
            SplashColor: colors.OnPrimaryContainer.WithOpacity(0.1),
            FocusColor: colors.OnPrimaryContainer.WithOpacity(0.1),
            HoverColor: colors.OnPrimaryContainer.WithOpacity(0.08),
            Shape: new RoundedRectangleBorder(borderRadius: BorderRadius.Circular(type switch
            {
                FloatingActionButtonType.Small => 12.0,
                FloatingActionButtonType.Large => 28.0,
                _ => 16.0,
            })),
            IconSize: type == FloatingActionButtonType.Large ? 36.0 : 24.0,
            ExtendedPadding: ExtendedPadding(type, hasChild),
            ExtendedTextStyle: theme.TextTheme.LabelLarge);
    }

    private static EdgeInsetsGeometry ExtendedPadding(FloatingActionButtonType type, bool hasChild) =>
        EdgeInsetsGeometry.Directional(
            start: hasChild && type == FloatingActionButtonType.Extended ? 16.0 : 20.0,
            end: 20.0);
}
