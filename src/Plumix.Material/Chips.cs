using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity sources:
// material_ui/lib/src/chip.dart
// material_ui/lib/src/action_chip.dart
// material_ui/lib/src/choice_chip.dart

internal enum ChipVariant
{
    Flat,
    Elevated,
}

public sealed class ActionChip : StatelessWidget,
    IChipAttributes,
    ITappableChipAttributes,
    IDisabledChipAttributes
{
    public ActionChip(
        Widget label,
        Action? onPressed = null,
        Widget? avatar = null,
        TextStyle? labelStyle = null,
        EdgeInsetsGeometry? labelPadding = null,
        double? pressElevation = null,
        string? tooltip = null,
        WidgetStateBorderSide? side = null,
        OutlinedBorder? shape = null,
        Clip clipBehavior = Clip.None,
        FocusNode? focusNode = null,
        bool autofocus = false,
        IWidgetStateProperty<Color?>? color = null,
        Color? backgroundColor = null,
        Color? disabledColor = null,
        EdgeInsetsGeometry? padding = null,
        VisualDensity? visualDensity = null,
        MaterialTapTargetSize? materialTapTargetSize = null,
        double? elevation = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        IconThemeData? iconTheme = null,
        BoxConstraints? avatarBoxConstraints = null,
        ChipAnimationStyle? chipAnimationStyle = null,
        MouseCursor? mouseCursor = null,
        Key? key = null) : this(
            label, onPressed, avatar, labelStyle, labelPadding, pressElevation, tooltip, side, shape,
            clipBehavior, focusNode, autofocus, color, backgroundColor, disabledColor, padding,
            visualDensity, materialTapTargetSize, elevation, shadowColor, surfaceTintColor, iconTheme,
            avatarBoxConstraints, chipAnimationStyle, mouseCursor, ChipVariant.Flat, key)
    {
    }

    private ActionChip(
        Widget label,
        Action? onPressed,
        Widget? avatar,
        TextStyle? labelStyle,
        EdgeInsetsGeometry? labelPadding,
        double? pressElevation,
        string? tooltip,
        WidgetStateBorderSide? side,
        OutlinedBorder? shape,
        Clip clipBehavior,
        FocusNode? focusNode,
        bool autofocus,
        IWidgetStateProperty<Color?>? color,
        Color? backgroundColor,
        Color? disabledColor,
        EdgeInsetsGeometry? padding,
        VisualDensity? visualDensity,
        MaterialTapTargetSize? materialTapTargetSize,
        double? elevation,
        Color? shadowColor,
        Color? surfaceTintColor,
        IconThemeData? iconTheme,
        BoxConstraints? avatarBoxConstraints,
        ChipAnimationStyle? chipAnimationStyle,
        MouseCursor? mouseCursor,
        ChipVariant variant,
        Key? key) : base(key)
    {
        Label = label ?? throw new ArgumentNullException(nameof(label));
        ValidateElevation(pressElevation, nameof(pressElevation));
        ValidateElevation(elevation, nameof(elevation));
        Avatar = avatar;
        OnPressed = onPressed;
        LabelStyle = labelStyle;
        LabelPadding = labelPadding;
        PressElevation = pressElevation;
        Tooltip = tooltip;
        Side = side;
        Shape = shape;
        ClipBehavior = clipBehavior;
        FocusNode = focusNode;
        Autofocus = autofocus;
        Color = color;
        BackgroundColor = backgroundColor;
        DisabledColor = disabledColor;
        Padding = padding;
        VisualDensity = visualDensity;
        MaterialTapTargetSize = materialTapTargetSize;
        Elevation = elevation;
        ShadowColor = shadowColor;
        SurfaceTintColor = surfaceTintColor;
        IconTheme = iconTheme;
        AvatarBoxConstraints = avatarBoxConstraints;
        ChipAnimationStyle = chipAnimationStyle;
        MouseCursor = mouseCursor;
        Variant = variant;
    }

    public static ActionChip Elevated(
        Widget label,
        Action? onPressed = null,
        Widget? avatar = null,
        TextStyle? labelStyle = null,
        EdgeInsetsGeometry? labelPadding = null,
        double? pressElevation = null,
        string? tooltip = null,
        WidgetStateBorderSide? side = null,
        OutlinedBorder? shape = null,
        Clip clipBehavior = Clip.None,
        FocusNode? focusNode = null,
        bool autofocus = false,
        IWidgetStateProperty<Color?>? color = null,
        Color? backgroundColor = null,
        Color? disabledColor = null,
        EdgeInsetsGeometry? padding = null,
        VisualDensity? visualDensity = null,
        MaterialTapTargetSize? materialTapTargetSize = null,
        double? elevation = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        IconThemeData? iconTheme = null,
        BoxConstraints? avatarBoxConstraints = null,
        ChipAnimationStyle? chipAnimationStyle = null,
        MouseCursor? mouseCursor = null,
        Key? key = null)
    {
        return new ActionChip(
            label, onPressed, avatar, labelStyle, labelPadding, pressElevation, tooltip, side, shape,
            clipBehavior, focusNode, autofocus, color, backgroundColor, disabledColor, padding,
            visualDensity, materialTapTargetSize, elevation, shadowColor, surfaceTintColor, iconTheme,
            avatarBoxConstraints, chipAnimationStyle, mouseCursor, ChipVariant.Elevated, key);
    }

    public Widget? Avatar { get; }
    public Widget Label { get; }
    public TextStyle? LabelStyle { get; }
    public EdgeInsetsGeometry? LabelPadding { get; }
    public Action? OnPressed { get; }
    public double? PressElevation { get; }
    public string? Tooltip { get; }
    public WidgetStateBorderSide? Side { get; }
    public OutlinedBorder? Shape { get; }
    public Clip ClipBehavior { get; }
    public FocusNode? FocusNode { get; }
    public bool Autofocus { get; }
    public IWidgetStateProperty<Color?>? Color { get; }
    public Color? BackgroundColor { get; }
    public Color? DisabledColor { get; }
    public EdgeInsetsGeometry? Padding { get; }
    public VisualDensity? VisualDensity { get; }
    public MaterialTapTargetSize? MaterialTapTargetSize { get; }
    public double? Elevation { get; }
    public Color? ShadowColor { get; }
    public Color? SurfaceTintColor { get; }
    public IconThemeData? IconTheme { get; }
    public BoxConstraints? AvatarBoxConstraints { get; }
    public ChipAnimationStyle? ChipAnimationStyle { get; }
    public MouseCursor? MouseCursor { get; }
    internal ChipVariant Variant { get; }

    public bool IsEnabled => OnPressed is not null;

    public override Widget Build(BuildContext context)
    {
        DebugAssertions.Assert(MaterialDebug.DebugCheckHasMaterial(context));
        ChipThemeData? defaults = Theme.Of(context).UseMaterial3
            ? ActionChipDefaultsM3.Of(context, IsEnabled, Variant)
            : null;
        return new RawChip(
            avatar: Avatar,
            label: Label,
            labelStyle: LabelStyle,
            labelPadding: LabelPadding,
            onPressed: OnPressed,
            pressElevation: PressElevation,
            tooltip: Tooltip,
            side: Side,
            shape: Shape,
            clipBehavior: ClipBehavior,
            focusNode: FocusNode,
            autofocus: Autofocus,
            color: Color,
            backgroundColor: BackgroundColor,
            disabledColor: DisabledColor,
            padding: Padding,
            visualDensity: VisualDensity,
            isEnabled: IsEnabled,
            materialTapTargetSize: MaterialTapTargetSize,
            elevation: Elevation,
            shadowColor: ShadowColor,
            surfaceTintColor: SurfaceTintColor,
            iconTheme: IconTheme,
            avatarBoxConstraints: AvatarBoxConstraints,
            chipAnimationStyle: ChipAnimationStyle,
            mouseCursor: MouseCursor,
            defaultProperties: defaults);
    }

    private static void ValidateElevation(double? value, string name)
    {
        if (value.HasValue && (!double.IsFinite(value.Value) || value.Value < 0))
        {
            throw new ArgumentOutOfRangeException(name, "Chip elevation must be non-negative and finite.");
        }
    }
}

public sealed class ChoiceChip : StatelessWidget,
    IChipAttributes,
    ISelectableChipAttributes,
    ICheckmarkableChipAttributes,
    IDisabledChipAttributes
{
    public ChoiceChip(
        Widget label,
        bool selected,
        Action<bool>? onSelected = null,
        Widget? avatar = null,
        TextStyle? labelStyle = null,
        EdgeInsetsGeometry? labelPadding = null,
        double? pressElevation = null,
        Color? selectedColor = null,
        Color? disabledColor = null,
        string? tooltip = null,
        WidgetStateBorderSide? side = null,
        OutlinedBorder? shape = null,
        Clip clipBehavior = Clip.None,
        FocusNode? focusNode = null,
        bool autofocus = false,
        IWidgetStateProperty<Color?>? color = null,
        Color? backgroundColor = null,
        EdgeInsetsGeometry? padding = null,
        VisualDensity? visualDensity = null,
        MaterialTapTargetSize? materialTapTargetSize = null,
        double? elevation = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        IconThemeData? iconTheme = null,
        Color? selectedShadowColor = null,
        bool? showCheckmark = null,
        Color? checkmarkColor = null,
        ShapeBorder? avatarBorder = null,
        BoxConstraints? avatarBoxConstraints = null,
        ChipAnimationStyle? chipAnimationStyle = null,
        MouseCursor? mouseCursor = null,
        Key? key = null) : this(
            label, selected, onSelected, avatar, labelStyle, labelPadding, pressElevation,
            selectedColor, disabledColor, tooltip, side, shape, clipBehavior, focusNode, autofocus,
            color, backgroundColor, padding, visualDensity, materialTapTargetSize, elevation,
            shadowColor, surfaceTintColor, iconTheme, selectedShadowColor, showCheckmark,
            checkmarkColor, avatarBorder, avatarBoxConstraints, chipAnimationStyle, mouseCursor,
            ChipVariant.Flat, key)
    {
    }

    private ChoiceChip(
        Widget label,
        bool selected,
        Action<bool>? onSelected,
        Widget? avatar,
        TextStyle? labelStyle,
        EdgeInsetsGeometry? labelPadding,
        double? pressElevation,
        Color? selectedColor,
        Color? disabledColor,
        string? tooltip,
        WidgetStateBorderSide? side,
        OutlinedBorder? shape,
        Clip clipBehavior,
        FocusNode? focusNode,
        bool autofocus,
        IWidgetStateProperty<Color?>? color,
        Color? backgroundColor,
        EdgeInsetsGeometry? padding,
        VisualDensity? visualDensity,
        MaterialTapTargetSize? materialTapTargetSize,
        double? elevation,
        Color? shadowColor,
        Color? surfaceTintColor,
        IconThemeData? iconTheme,
        Color? selectedShadowColor,
        bool? showCheckmark,
        Color? checkmarkColor,
        ShapeBorder? avatarBorder,
        BoxConstraints? avatarBoxConstraints,
        ChipAnimationStyle? chipAnimationStyle,
        MouseCursor? mouseCursor,
        ChipVariant variant,
        Key? key) : base(key)
    {
        Label = label ?? throw new ArgumentNullException(nameof(label));
        if (pressElevation.HasValue && (!double.IsFinite(pressElevation.Value) || pressElevation.Value < 0))
        {
            throw new ArgumentOutOfRangeException(nameof(pressElevation));
        }
        if (elevation.HasValue && (!double.IsFinite(elevation.Value) || elevation.Value < 0))
        {
            throw new ArgumentOutOfRangeException(nameof(elevation));
        }

        Selected = selected;
        OnSelected = onSelected;
        Avatar = avatar;
        LabelStyle = labelStyle;
        LabelPadding = labelPadding;
        PressElevation = pressElevation;
        SelectedColor = selectedColor;
        DisabledColor = disabledColor;
        Tooltip = tooltip;
        Side = side;
        Shape = shape;
        ClipBehavior = clipBehavior;
        FocusNode = focusNode;
        Autofocus = autofocus;
        Color = color;
        BackgroundColor = backgroundColor;
        Padding = padding;
        VisualDensity = visualDensity;
        MaterialTapTargetSize = materialTapTargetSize;
        Elevation = elevation;
        ShadowColor = shadowColor;
        SurfaceTintColor = surfaceTintColor;
        IconTheme = iconTheme;
        SelectedShadowColor = selectedShadowColor;
        ShowCheckmark = showCheckmark;
        CheckmarkColor = checkmarkColor;
        AvatarBorder = avatarBorder ?? new CircleBorder();
        AvatarBoxConstraints = avatarBoxConstraints;
        ChipAnimationStyle = chipAnimationStyle;
        MouseCursor = mouseCursor;
        Variant = variant;
    }

    public static ChoiceChip Elevated(
        Widget label,
        bool selected,
        Action<bool>? onSelected = null,
        Widget? avatar = null,
        TextStyle? labelStyle = null,
        EdgeInsetsGeometry? labelPadding = null,
        double? pressElevation = null,
        Color? selectedColor = null,
        Color? disabledColor = null,
        string? tooltip = null,
        WidgetStateBorderSide? side = null,
        OutlinedBorder? shape = null,
        Clip clipBehavior = Clip.None,
        FocusNode? focusNode = null,
        bool autofocus = false,
        IWidgetStateProperty<Color?>? color = null,
        Color? backgroundColor = null,
        EdgeInsetsGeometry? padding = null,
        VisualDensity? visualDensity = null,
        MaterialTapTargetSize? materialTapTargetSize = null,
        double? elevation = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        IconThemeData? iconTheme = null,
        Color? selectedShadowColor = null,
        bool? showCheckmark = null,
        Color? checkmarkColor = null,
        ShapeBorder? avatarBorder = null,
        BoxConstraints? avatarBoxConstraints = null,
        ChipAnimationStyle? chipAnimationStyle = null,
        MouseCursor? mouseCursor = null,
        Key? key = null)
    {
        return new ChoiceChip(
            label, selected, onSelected, avatar, labelStyle, labelPadding, pressElevation,
            selectedColor, disabledColor, tooltip, side, shape, clipBehavior, focusNode, autofocus,
            color, backgroundColor, padding, visualDensity, materialTapTargetSize, elevation,
            shadowColor, surfaceTintColor, iconTheme, selectedShadowColor, showCheckmark,
            checkmarkColor, avatarBorder, avatarBoxConstraints, chipAnimationStyle, mouseCursor,
            ChipVariant.Elevated, key);
    }

    public Widget? Avatar { get; }
    public Widget Label { get; }
    public TextStyle? LabelStyle { get; }
    public EdgeInsetsGeometry? LabelPadding { get; }
    public Action<bool>? OnSelected { get; }
    public double? PressElevation { get; }
    public bool Selected { get; }
    public Color? DisabledColor { get; }
    public Color? SelectedColor { get; }
    public string? Tooltip { get; }
    public WidgetStateBorderSide? Side { get; }
    public OutlinedBorder? Shape { get; }
    public Clip ClipBehavior { get; }
    public FocusNode? FocusNode { get; }
    public bool Autofocus { get; }
    public IWidgetStateProperty<Color?>? Color { get; }
    public Color? BackgroundColor { get; }
    public EdgeInsetsGeometry? Padding { get; }
    public VisualDensity? VisualDensity { get; }
    public MaterialTapTargetSize? MaterialTapTargetSize { get; }
    public double? Elevation { get; }
    public Color? ShadowColor { get; }
    public Color? SurfaceTintColor { get; }
    public Color? SelectedShadowColor { get; }
    public bool? ShowCheckmark { get; }
    public Color? CheckmarkColor { get; }
    public ShapeBorder AvatarBorder { get; }
    public IconThemeData? IconTheme { get; }
    public BoxConstraints? AvatarBoxConstraints { get; }
    public ChipAnimationStyle? ChipAnimationStyle { get; }
    public MouseCursor? MouseCursor { get; }
    internal ChipVariant Variant { get; }

    public bool IsEnabled => OnSelected is not null;

    public override Widget Build(BuildContext context)
    {
        DebugAssertions.Assert(MaterialDebug.DebugCheckHasMaterial(context));
        ChipThemeData chipTheme = ChipTheme.Of(context);
        ChipThemeData? defaults = Theme.Of(context).UseMaterial3
            ? ChoiceChipDefaultsM3.Of(context, IsEnabled, Selected, Variant)
            : null;
        return new RawChip(
            avatar: Avatar,
            label: Label,
            labelStyle: LabelStyle ?? (Selected ? chipTheme.SecondaryLabelStyle : null),
            labelPadding: LabelPadding,
            onSelected: OnSelected,
            pressElevation: PressElevation,
            selected: Selected,
            showCheckmark: ShowCheckmark ?? chipTheme.ShowCheckmark ?? Theme.Of(context).UseMaterial3,
            checkmarkColor: CheckmarkColor,
            tooltip: Tooltip,
            side: Side,
            shape: Shape,
            clipBehavior: ClipBehavior,
            focusNode: FocusNode,
            autofocus: Autofocus,
            disabledColor: DisabledColor,
            selectedColor: SelectedColor ?? chipTheme.SecondarySelectedColor,
            color: Color,
            backgroundColor: BackgroundColor,
            padding: Padding,
            visualDensity: VisualDensity,
            isEnabled: IsEnabled,
            materialTapTargetSize: MaterialTapTargetSize,
            elevation: Elevation,
            shadowColor: ShadowColor,
            surfaceTintColor: SurfaceTintColor,
            selectedShadowColor: SelectedShadowColor,
            avatarBorder: AvatarBorder,
            iconTheme: IconTheme,
            avatarBoxConstraints: AvatarBoxConstraints,
            chipAnimationStyle: ChipAnimationStyle,
            mouseCursor: MouseCursor,
            defaultProperties: defaults);
    }
}
