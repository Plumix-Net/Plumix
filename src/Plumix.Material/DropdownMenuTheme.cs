using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/dropdown_menu_theme.dart

/// <summary>
/// Overrides the defaults of <see cref="DropdownMenu{T}"/> descendants.
/// </summary>
public sealed partial record DropdownMenuThemeData(
    TextStyle? TextStyle = null,
    InputDecorationThemeData? InputDecorationTheme = null,
    MenuStyle? MenuStyle = null,
    Color? DisabledColor = null) : IDiagnosticable
{
    public DropdownMenuThemeData CopyWith(
        TextStyle? textStyle = null,
        InputDecorationThemeData? inputDecorationTheme = null,
        MenuStyle? menuStyle = null,
        Color? disabledColor = null) => this with
    {
        TextStyle = textStyle ?? TextStyle,
        InputDecorationTheme = inputDecorationTheme ?? InputDecorationTheme,
        MenuStyle = menuStyle ?? MenuStyle,
        DisabledColor = disabledColor ?? DisabledColor,
    };

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new DiagnosticsProperty<TextStyle?>(
            "textStyle", TextStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<InputDecorationThemeData?>(
            "inputDecorationThemeData", InputDecorationTheme, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<MenuStyle?>(
            "menuStyle", MenuStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "disabledColor", DisabledColor, defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

/// <summary>
/// An <see cref="InheritedTheme"/> that overrides the default properties of the
/// <see cref="DropdownMenu{T}"/> widgets below it.
/// </summary>
public sealed class DropdownMenuTheme : InheritedTheme
{
    public DropdownMenuTheme(DropdownMenuThemeData data, Widget child, Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public DropdownMenuThemeData Data { get; }
    public override Widget Wrap(BuildContext context, Widget child) => new DropdownMenuTheme(Data, child);

    public override bool UpdateShouldNotify(InheritedWidget oldWidget) =>
        !Equals(Data, ((DropdownMenuTheme)oldWidget).Data);

    public static DropdownMenuThemeData? MaybeOf(BuildContext context) =>
        context.DependOnInheritedWidgetOfExactType<DropdownMenuTheme>()?.Data;

    public static DropdownMenuThemeData Of(BuildContext context) =>
        MaybeOf(context) ?? Theme.Of(context).DropdownMenuTheme;

    /// <summary>
    /// Flutter's `_DropdownMenuDefaultsM3`. It deliberately leaves the menu surface properties
    /// (background/shadow/surface tint/elevation/shape/padding) unset so they resolve through
    /// <see cref="MenuAnchor"/>'s own `_MenuDefaultsM3`, exactly as in Dart.
    /// </summary>
    internal static DropdownMenuThemeData Defaults(BuildContext context)
    {
        var theme = Theme.Of(context);
        return new DropdownMenuThemeData(
            TextStyle: theme.TextTheme.BodyLarge,
            InputDecorationTheme: new InputDecorationThemeData(border: new OutlineInputBorder()),
            MenuStyle: new MenuStyle(
                minimumSize: WidgetStateProperty<Size?>.All(new Size(112.0, 0.0)),
                maximumSize: WidgetStateProperty<Size?>.All(
                    new Size(double.PositiveInfinity, double.PositiveInfinity)),
                visualDensity: VisualDensity.Standard),
            DisabledColor: theme.ColorScheme.OnSurface.WithOpacity(0.38));
    }
}
