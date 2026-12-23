using Plumix.Foundation;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/segmented_button_theme.dart

public sealed partial record SegmentedButtonThemeData(
    ButtonStyle? Style = null,
    Widget? SelectedIcon = null) : IDiagnosticable
{
    public SegmentedButtonThemeData CopyWith(
        ButtonStyle? style = null,
        Widget? selectedIcon = null)
    {
        return new SegmentedButtonThemeData(
            Style: style ?? Style,
            SelectedIcon: selectedIcon ?? SelectedIcon);
    }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new DiagnosticsProperty<ButtonStyle?>(
            "style", Style, defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public sealed class SegmentedButtonTheme : InheritedTheme
{
    public SegmentedButtonTheme(SegmentedButtonThemeData data, Widget child, Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public SegmentedButtonThemeData Data { get; }
    public override Widget Wrap(BuildContext context, Widget child)
    {
        return new SegmentedButtonTheme(Data, child);
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((SegmentedButtonTheme)oldWidget).Data, Data);
    }

    public static SegmentedButtonThemeData Of(BuildContext context)
    {
        return MaybeOf(context) ?? Theme.Of(context).SegmentedButtonTheme;
    }

    public static SegmentedButtonThemeData? MaybeOf(BuildContext context) =>
        context.DependOnInheritedWidgetOfExactType<SegmentedButtonTheme>()?.Data;
}
