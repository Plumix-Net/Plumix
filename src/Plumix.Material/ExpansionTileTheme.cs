using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/expansion_tile_theme.dart
public sealed partial record ExpansionTileThemeData(
    Color? BackgroundColor = null,
    Color? CollapsedBackgroundColor = null,
    EdgeInsetsGeometry? TilePadding = null,
    AlignmentGeometry? ExpandedAlignment = null,
    EdgeInsetsGeometry? ChildrenPadding = null,
    Color? IconColor = null,
    Color? CollapsedIconColor = null,
    Color? TextColor = null,
    Color? CollapsedTextColor = null,
    ShapeBorder? Shape = null,
    ShapeBorder? CollapsedShape = null,
    Clip? ClipBehavior = null,
    AnimationStyle? ExpansionAnimationStyle = null) : IDiagnosticable
{
    public ExpansionTileThemeData CopyWith(
        Color? backgroundColor = null,
        Color? collapsedBackgroundColor = null,
        EdgeInsetsGeometry? tilePadding = null,
        AlignmentGeometry? expandedAlignment = null,
        EdgeInsetsGeometry? childrenPadding = null,
        Color? iconColor = null,
        Color? collapsedIconColor = null,
        Color? textColor = null,
        Color? collapsedTextColor = null,
        ShapeBorder? shape = null,
        ShapeBorder? collapsedShape = null,
        Clip? clipBehavior = null,
        AnimationStyle? expansionAnimationStyle = null)
    {
        return new ExpansionTileThemeData(
            BackgroundColor: backgroundColor ?? BackgroundColor,
            CollapsedBackgroundColor: collapsedBackgroundColor ?? CollapsedBackgroundColor,
            TilePadding: tilePadding ?? TilePadding,
            ExpandedAlignment: expandedAlignment ?? ExpandedAlignment,
            ChildrenPadding: childrenPadding ?? ChildrenPadding,
            IconColor: iconColor ?? IconColor,
            CollapsedIconColor: collapsedIconColor ?? CollapsedIconColor,
            TextColor: textColor ?? TextColor,
            CollapsedTextColor: collapsedTextColor ?? CollapsedTextColor,
            Shape: shape ?? Shape,
            CollapsedShape: collapsedShape ?? CollapsedShape,
            ClipBehavior: clipBehavior ?? ClipBehavior,
            ExpansionAnimationStyle: expansionAnimationStyle ?? ExpansionAnimationStyle);
    }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new ColorProperty(
            "backgroundColor", BackgroundColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "collapsedBackgroundColor", CollapsedBackgroundColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry?>(
            "tilePadding", TilePadding, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<AlignmentGeometry?>(
            "expandedAlignment", ExpandedAlignment, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry?>(
            "childrenPadding", ChildrenPadding, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty("iconColor", IconColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "collapsedIconColor", CollapsedIconColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty("textColor", TextColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "collapsedTextColor", CollapsedTextColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<ShapeBorder?>(
            "shape", Shape, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<ShapeBorder?>(
            "collapsedShape", CollapsedShape, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<Clip?>(
            "clipBehavior", ClipBehavior, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<AnimationStyle?>(
            "expansionAnimationStyle", ExpansionAnimationStyle, defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public sealed class ExpansionTileTheme : InheritedTheme
{
    public ExpansionTileTheme(
        ExpansionTileThemeData data,
        Widget child,
        Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public ExpansionTileThemeData Data { get; }

    public static ExpansionTileThemeData Of(BuildContext context)
    {
        return context.DependOnInheritedWidgetOfExactType<ExpansionTileTheme>()?.Data
               ?? Theme.Of(context).ExpansionTileTheme;
    }

    public override Widget Wrap(BuildContext context, Widget child)
    {
        return new ExpansionTileTheme(Data, child);
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((ExpansionTileTheme)oldWidget).Data, Data);
    }
}
