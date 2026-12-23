using Plumix.Foundation;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/action_icons_theme.dart

public sealed partial record ActionIconThemeData(
    Func<BuildContext, Widget>? BackButtonIconBuilder = null,
    Func<BuildContext, Widget>? CloseButtonIconBuilder = null,
    Func<BuildContext, Widget>? DrawerButtonIconBuilder = null,
    Func<BuildContext, Widget>? EndDrawerButtonIconBuilder = null) : IDiagnosticable
{
    public ActionIconThemeData CopyWith(
        Func<BuildContext, Widget>? backButtonIconBuilder = null,
        Func<BuildContext, Widget>? closeButtonIconBuilder = null,
        Func<BuildContext, Widget>? drawerButtonIconBuilder = null,
        Func<BuildContext, Widget>? endDrawerButtonIconBuilder = null)
    {
        return new ActionIconThemeData(
            BackButtonIconBuilder: backButtonIconBuilder ?? BackButtonIconBuilder,
            CloseButtonIconBuilder: closeButtonIconBuilder ?? CloseButtonIconBuilder,
            DrawerButtonIconBuilder: drawerButtonIconBuilder ?? DrawerButtonIconBuilder,
            EndDrawerButtonIconBuilder: endDrawerButtonIconBuilder ?? EndDrawerButtonIconBuilder);
    }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new DiagnosticsProperty<Func<BuildContext, Widget>?>(
            "backButtonIconBuilder", BackButtonIconBuilder, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<Func<BuildContext, Widget>?>(
            "closeButtonIconBuilder", CloseButtonIconBuilder, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<Func<BuildContext, Widget>?>(
            "drawerButtonIconBuilder", DrawerButtonIconBuilder, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<Func<BuildContext, Widget>?>(
            "endDrawerButtonIconBuilder", EndDrawerButtonIconBuilder, defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public sealed class ActionIconTheme : InheritedTheme
{
    public ActionIconTheme(
        ActionIconThemeData data,
        Widget child,
        Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public ActionIconThemeData Data { get; }

    public override Widget Wrap(BuildContext context, Widget child) => new ActionIconTheme(Data, child);

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((ActionIconTheme)oldWidget).Data, Data);
    }

    public static ActionIconThemeData? Of(BuildContext context)
    {
        return context.DependOnInheritedWidgetOfExactType<ActionIconTheme>()?.Data
               ?? Theme.Of(context).ActionIconTheme;
    }
}
