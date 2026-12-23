using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/chip_theme.dart

public sealed partial record ChipThemeData(
    IWidgetStateProperty<Color?>? Color = null,
    Color? BackgroundColor = null,
    Color? DeleteIconColor = null,
    Color? DisabledColor = null,
    Color? SelectedColor = null,
    Color? SecondarySelectedColor = null,
    Color? ShadowColor = null,
    Color? SurfaceTintColor = null,
    Color? SelectedShadowColor = null,
    bool? ShowCheckmark = null,
    Color? CheckmarkColor = null,
    EdgeInsetsGeometry? LabelPadding = null,
    EdgeInsetsGeometry? Padding = null,
    WidgetStateBorderSide? Side = null,
    OutlinedBorder? Shape = null,
    TextStyle? LabelStyle = null,
    TextStyle? SecondaryLabelStyle = null,
    Brightness? Brightness = null,
    double? Elevation = null,
    double? PressElevation = null,
    IconThemeData? IconTheme = null,
    BoxConstraints? AvatarBoxConstraints = null,
    BoxConstraints? DeleteIconBoxConstraints = null) : IDiagnosticable
{
    public ChipThemeData() : this(Color: null)
    {
    }

    public ChipThemeData CopyWith(
        IWidgetStateProperty<Color?>? color = null,
        Color? backgroundColor = null,
        Color? deleteIconColor = null,
        Color? disabledColor = null,
        Color? selectedColor = null,
        Color? secondarySelectedColor = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        Color? selectedShadowColor = null,
        bool? showCheckmark = null,
        Color? checkmarkColor = null,
        EdgeInsetsGeometry? labelPadding = null,
        EdgeInsetsGeometry? padding = null,
        WidgetStateBorderSide? side = null,
        OutlinedBorder? shape = null,
        TextStyle? labelStyle = null,
        TextStyle? secondaryLabelStyle = null,
        Brightness? brightness = null,
        double? elevation = null,
        double? pressElevation = null,
        IconThemeData? iconTheme = null,
        BoxConstraints? avatarBoxConstraints = null,
        BoxConstraints? deleteIconBoxConstraints = null)
    {
        return new ChipThemeData(
            Color: color ?? Color,
            BackgroundColor: backgroundColor ?? BackgroundColor,
            DeleteIconColor: deleteIconColor ?? DeleteIconColor,
            DisabledColor: disabledColor ?? DisabledColor,
            SelectedColor: selectedColor ?? SelectedColor,
            SecondarySelectedColor: secondarySelectedColor ?? SecondarySelectedColor,
            ShadowColor: shadowColor ?? ShadowColor,
            SurfaceTintColor: surfaceTintColor ?? SurfaceTintColor,
            SelectedShadowColor: selectedShadowColor ?? SelectedShadowColor,
            ShowCheckmark: showCheckmark ?? ShowCheckmark,
            CheckmarkColor: checkmarkColor ?? CheckmarkColor,
            LabelPadding: labelPadding ?? LabelPadding,
            Padding: padding ?? Padding,
            Side: side ?? Side,
            Shape: shape ?? Shape,
            LabelStyle: labelStyle ?? LabelStyle,
            SecondaryLabelStyle: secondaryLabelStyle ?? SecondaryLabelStyle,
            Brightness: brightness ?? Brightness,
            Elevation: elevation ?? Elevation,
            PressElevation: pressElevation ?? PressElevation,
            IconTheme: iconTheme ?? IconTheme,
            AvatarBoxConstraints: avatarBoxConstraints ?? AvatarBoxConstraints,
            DeleteIconBoxConstraints: deleteIconBoxConstraints ?? DeleteIconBoxConstraints);
    }

    public static ChipThemeData FromDefaults(
        Color secondaryColor,
        TextStyle labelStyle,
        Brightness? brightness = null,
        Color? primaryColor = null)
    {
        if (brightness.HasValue == (primaryColor != null))
        {
            throw new ArgumentException("Exactly one of brightness and primaryColor must be provided.");
        }

        Brightness effectiveBrightness = brightness
                                         ?? ThemeData.EstimateBrightnessForColor(primaryColor!);
        Color baseColor = primaryColor
                          ?? (effectiveBrightness == global::Plumix.UI.Brightness.Light
                              ? Colors.Black
                              : Colors.White);
        return new ChipThemeData(
            BackgroundColor: WithAlpha(baseColor, 0x1f),
            DeleteIconColor: WithAlpha(baseColor, 0xde),
            DisabledColor: WithAlpha(baseColor, 0x0c),
            SelectedColor: WithAlpha(baseColor, 0x3d),
            SecondarySelectedColor: WithAlpha(secondaryColor, 0x3d),
            ShadowColor: Colors.Black,
            SelectedShadowColor: Colors.Black,
            ShowCheckmark: true,
            Padding: EdgeInsets.All(4),
            LabelStyle: labelStyle.CopyWith(color: WithAlpha(baseColor, 0xde)),
            SecondaryLabelStyle: labelStyle.CopyWith(color: WithAlpha(secondaryColor, 0xde)),
            Brightness: effectiveBrightness,
            Elevation: 0.0,
            PressElevation: 8.0,
            IconTheme: new IconThemeData(Size: 18.0));
    }

    private static Color WithAlpha(Color color, int alpha) => color.WithAlpha(alpha);

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<Color?>?>(
            "color", Color, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "backgroundColor", BackgroundColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "deleteIconColor", DeleteIconColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "disabledColor", DisabledColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "selectedColor", SelectedColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "secondarySelectedColor", SecondarySelectedColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty("shadowColor", ShadowColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "surfaceTintColor", SurfaceTintColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "selectedShadowColor", SelectedShadowColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<bool?>(
            "showCheckmark", ShowCheckmark, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "checkMarkColor", CheckmarkColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry?>(
            "labelPadding", LabelPadding, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry?>(
            "padding", Padding, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<WidgetStateBorderSide?>(
            "side", Side, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<OutlinedBorder?>(
            "shape", Shape, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TextStyle?>(
            "labelStyle", LabelStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TextStyle?>(
            "secondaryLabelStyle", SecondaryLabelStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new EnumProperty<Brightness>(
            "brightness", Brightness, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("elevation", Elevation, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty(
            "pressElevation", PressElevation, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IconThemeData?>(
            "iconTheme", IconTheme, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<BoxConstraints?>(
            "avatarBoxConstraints", AvatarBoxConstraints, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<BoxConstraints?>(
            "deleteIconBoxConstraints", DeleteIconBoxConstraints, defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public sealed class ChipTheme : InheritedTheme
{
    public ChipTheme(ChipThemeData data, Widget child, Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public ChipThemeData Data { get; }

    public override Widget Wrap(BuildContext context, Widget child)
    {
        return new ChipTheme(Data, child);
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((ChipTheme)oldWidget).Data, Data);
    }

    public static ChipThemeData Of(BuildContext context)
    {
        return context.DependOnInheritedWidgetOfExactType<ChipTheme>()?.Data ?? Theme.Of(context).ChipTheme;
    }
}
