using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/loading_indicator_theme.dart

/// <summary>Defines default property values for descendant <see cref="LoadingIndicator"/> widgets.</summary>
/// <remarks>
/// Descendant widgets obtain the current object using <see cref="LoadingIndicatorTheme.Of"/>. Typically it is specified
/// as part of the overall <see cref="Theme"/> with <see cref="ThemeData.LoadingIndicatorTheme"/>. All properties are
/// null by default; when null, the <see cref="LoadingIndicator"/> provides its own defaults.
/// </remarks>
/// <param name="Color">
/// Overrides the default value for <see cref="LoadingIndicator.Color"/>. Applies to both the default and the contained
/// loading indicators, even though their own defaults differ.
/// </param>
/// <param name="ContainerColor">
/// Overrides the default value for <see cref="LoadingIndicator.ContainerColor"/>. Only used by the contained loading
/// indicator.
/// </param>
/// <param name="ContainerShape">
/// Overrides the default value for <see cref="LoadingIndicator.ContainerShape"/>. Only used by the contained loading
/// indicator.
/// </param>
/// <param name="Constraints">Overrides the default value for <see cref="LoadingIndicator.Constraints"/>.</param>
public sealed partial record LoadingIndicatorThemeData(
    Color? Color = null,
    Color? ContainerColor = null,
    ShapeBorder? ContainerShape = null,
    BoxConstraints? Constraints = null) : IDiagnosticable
{
    /// <summary>Creates a copy of this object with the given fields replaced with the new values.</summary>
    public LoadingIndicatorThemeData CopyWith(
        Color? color = null,
        Color? containerColor = null,
        ShapeBorder? containerShape = null,
        BoxConstraints? constraints = null)
    {
        return new LoadingIndicatorThemeData(
            Color: color ?? Color,
            ContainerColor: containerColor ?? ContainerColor,
            ContainerShape: containerShape ?? ContainerShape,
            Constraints: constraints ?? Constraints);
    }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new ColorProperty("color", Color, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "containerColor", ContainerColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<ShapeBorder?>(
            "containerShape", ContainerShape, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<BoxConstraints?>(
            "constraints", Constraints, defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

/// <summary>
/// An inherited widget that defines the configuration for <see cref="LoadingIndicator"/>s in this widget's subtree.
/// Values specified here are used for <see cref="LoadingIndicator"/> properties that are not given an explicit
/// non-null value.
/// </summary>
public class LoadingIndicatorTheme : InheritedTheme
{
    /// <summary>
    /// Creates a theme that controls the configurations for <see cref="LoadingIndicator"/>s in this widget's subtree.
    /// </summary>
    public LoadingIndicatorTheme(
        LoadingIndicatorThemeData data,
        Widget child,
        Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    /// <summary>The properties for descendant <see cref="LoadingIndicator"/> widgets.</summary>
    public LoadingIndicatorThemeData Data { get; }

    /// <summary>
    /// Retrieves the data from the closest enclosing <see cref="LoadingIndicatorTheme"/>, or
    /// <see cref="ThemeData.LoadingIndicatorTheme"/> if there is none.
    /// </summary>
    public static LoadingIndicatorThemeData Of(BuildContext context)
    {
        return context.DependOnInheritedWidgetOfExactType<LoadingIndicatorTheme>()?.Data
               ?? Theme.Of(context).LoadingIndicatorTheme;
    }

    public override Widget Wrap(BuildContext context, Widget child)
    {
        return new LoadingIndicatorTheme(data: Data, child: child);
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((LoadingIndicatorTheme)oldWidget).Data, Data);
    }
}
