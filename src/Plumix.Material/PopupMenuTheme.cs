using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.Widgets;
using Plumix.UI;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/popup_menu_theme.dart

public enum PopupMenuPosition
{
    Over,
    Under,
}

public sealed partial record PopupMenuThemeData : IDiagnosticable
{
    public PopupMenuThemeData(
        Color? Color = null,
        ShapeBorder? Shape = null,
        EdgeInsetsGeometry? MenuPadding = null,
        double? Elevation = null,
        Color? ShadowColor = null,
        Color? SurfaceTintColor = null,
        TextStyle? TextStyle = null,
        IWidgetStateProperty<TextStyle?>? LabelTextStyle = null,
        bool? EnableFeedback = null,
        IWidgetStateProperty<MouseCursor?>? MouseCursor = null,
        PopupMenuPosition? Position = null,
        Color? IconColor = null,
        double? IconSize = null)
    {
        this.Color = Color;
        this.Shape = Shape;
        this.MenuPadding = MenuPadding;
        this.Elevation = Elevation;
        this.ShadowColor = ShadowColor;
        this.SurfaceTintColor = SurfaceTintColor;
        this.TextStyle = TextStyle;
        this.LabelTextStyle = LabelTextStyle;
        this.EnableFeedback = EnableFeedback;
        this.MouseCursor = MouseCursor;
        this.Position = Position;
        this.IconColor = IconColor;
        this.IconSize = IconSize;
    }

    public Color? Color { get; init; }
    public ShapeBorder? Shape { get; init; }
    public EdgeInsetsGeometry? MenuPadding { get; init; }
    public double? Elevation { get; init; }
    public Color? ShadowColor { get; init; }
    public Color? SurfaceTintColor { get; init; }
    public TextStyle? TextStyle { get; init; }
    public IWidgetStateProperty<TextStyle?>? LabelTextStyle { get; init; }
    public bool? EnableFeedback { get; init; }
    public IWidgetStateProperty<MouseCursor?>? MouseCursor { get; init; }
    public PopupMenuPosition? Position { get; init; }
    public Color? IconColor { get; init; }
    public double? IconSize { get; init; }

    public PopupMenuThemeData CopyWith(
        Color? color = null,
        ShapeBorder? shape = null,
        EdgeInsetsGeometry? menuPadding = null,
        double? elevation = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        TextStyle? textStyle = null,
        IWidgetStateProperty<TextStyle?>? labelTextStyle = null,
        bool? enableFeedback = null,
        IWidgetStateProperty<MouseCursor?>? mouseCursor = null,
        PopupMenuPosition? position = null,
        Color? iconColor = null,
        double? iconSize = null)
    {
        return new PopupMenuThemeData(
            Color: color ?? Color,
            Shape: shape ?? Shape,
            MenuPadding: menuPadding ?? MenuPadding,
            Elevation: elevation ?? Elevation,
            ShadowColor: shadowColor ?? ShadowColor,
            SurfaceTintColor: surfaceTintColor ?? SurfaceTintColor,
            TextStyle: textStyle ?? TextStyle,
            LabelTextStyle: labelTextStyle ?? LabelTextStyle,
            EnableFeedback: enableFeedback ?? EnableFeedback,
            MouseCursor: mouseCursor ?? MouseCursor,
            Position: position ?? Position,
            IconColor: iconColor ?? IconColor,
            IconSize: iconSize ?? IconSize);
    }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new ColorProperty("color", Color, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<ShapeBorder?>(
            "shape", Shape, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry?>(
            "menuPadding", MenuPadding, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("elevation", Elevation, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty("shadowColor", ShadowColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "surfaceTintColor", SurfaceTintColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TextStyle?>(
            "text style", TextStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<TextStyle?>?>(
            "labelTextStyle", LabelTextStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<bool?>(
            "enableFeedback", EnableFeedback, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<MouseCursor?>?>(
            "mouseCursor", MouseCursor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new EnumProperty<PopupMenuPosition>(
            "position", Position, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty("iconColor", IconColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("iconSize", IconSize, defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public sealed class PopupMenuTheme : InheritedTheme
{
    public PopupMenuTheme(PopupMenuThemeData data, Widget child, Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public PopupMenuThemeData Data { get; }
    public override Widget Wrap(BuildContext context, Widget child) => new PopupMenuTheme(Data, child);

    public override bool UpdateShouldNotify(InheritedWidget oldWidget) =>
        !Equals(((PopupMenuTheme)oldWidget).Data, Data);

    public static PopupMenuThemeData Of(BuildContext context) =>
        context.DependOnInheritedWidgetOfExactType<PopupMenuTheme>()?.Data ?? Theme.Of(context).PopupMenuTheme;
}
