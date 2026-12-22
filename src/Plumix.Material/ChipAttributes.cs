using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/chip.dart (the attribute interfaces)

/// <summary>The attributes that all Material Design chips have. Dart's <c>ChipAttributes</c>.</summary>
public interface IChipAttributes
{
    Widget Label { get; }
    Widget? Avatar { get; }
    TextStyle? LabelStyle { get; }
    WidgetStateProperty<BorderSide?>? Side { get; }
    WidgetStateProperty<ShapeBorder?>? Shape { get; }
    Clip ClipBehavior { get; }
    FocusNode? FocusNode { get; }
    bool Autofocus { get; }
    IWidgetStateProperty<Color?>? Color { get; }
    Color? BackgroundColor { get; }
    EdgeInsetsGeometry? Padding { get; }
    VisualDensity? VisualDensity { get; }
    EdgeInsetsGeometry? LabelPadding { get; }
    MaterialTapTargetSize? MaterialTapTargetSize { get; }
    double? Elevation { get; }
    Color? ShadowColor { get; }
    Color? SurfaceTintColor { get; }
    IconThemeData? IconTheme { get; }
    BoxConstraints? AvatarBoxConstraints { get; }
    ChipAnimationStyle? ChipAnimationStyle { get; }
    MouseCursor? MouseCursor { get; }
}

/// <summary>The attributes of a chip that can be deleted. Dart's <c>DeletableChipAttributes</c>.</summary>
public interface IDeletableChipAttributes
{
    Widget? DeleteIcon { get; }
    Action? OnDeleted { get; }
    Color? DeleteIconColor { get; }
    string? DeleteButtonTooltipMessage { get; }
    BoxConstraints? DeleteIconBoxConstraints { get; }
}

/// <summary>The attributes of a chip that can have a checkmark. Dart's <c>CheckmarkableChipAttributes</c>.</summary>
public interface ICheckmarkableChipAttributes
{
    bool? ShowCheckmark { get; }
    Color? CheckmarkColor { get; }
}

/// <summary>The attributes of a chip that can be selected. Dart's <c>SelectableChipAttributes</c>.</summary>
public interface ISelectableChipAttributes
{
    bool Selected { get; }
    Action<bool>? OnSelected { get; }
    double? PressElevation { get; }
    Color? SelectedColor { get; }
    Color? SelectedShadowColor { get; }
    string? Tooltip { get; }
    ShapeBorder AvatarBorder { get; }
}

/// <summary>The attributes of a chip that can be enabled and disabled. Dart's <c>DisabledChipAttributes</c>.</summary>
public interface IDisabledChipAttributes
{
    bool IsEnabled { get; }
    Color? DisabledColor { get; }
}

/// <summary>The attributes of a chip that can be tapped. Dart's <c>TappableChipAttributes</c>.</summary>
public interface ITappableChipAttributes
{
    Action? OnPressed { get; }
    double? PressElevation { get; }
    string? Tooltip { get; }
}
