using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/tooltip_theme.dart

public sealed partial record TooltipThemeData : IDiagnosticable
{
    public TooltipThemeData(
        double? Height = null,
        BoxConstraints? Constraints = null,
        EdgeInsetsGeometry? Padding = null,
        EdgeInsetsGeometry? Margin = null,
        double? VerticalOffset = null,
        bool? PreferBelow = null,
        bool? ExcludeFromSemantics = null,
        Decoration? Decoration = null,
        TextStyle? TextStyle = null,
        TextAlign? TextAlign = null,
        TimeSpan? WaitDuration = null,
        TimeSpan? ShowDuration = null,
        TimeSpan? ExitDuration = null,
        TooltipTriggerMode? TriggerMode = null,
        bool? EnableFeedback = null,
        bool? IgnorePointer = null,
        bool? ShowOnFocus = null)
    {
        if (Height.HasValue && Constraints.HasValue)
        {
            throw new ArgumentException("Only one of height and constraints may be specified.");
        }

        this.Height = Height;
        this.Constraints = Constraints;
        this.Padding = Padding;
        this.Margin = Margin;
        this.VerticalOffset = VerticalOffset;
        this.PreferBelow = PreferBelow;
        this.ExcludeFromSemantics = ExcludeFromSemantics;
        this.Decoration = Decoration;
        this.TextStyle = TextStyle;
        this.TextAlign = TextAlign;
        this.WaitDuration = WaitDuration;
        this.ShowDuration = ShowDuration;
        this.ExitDuration = ExitDuration;
        this.TriggerMode = TriggerMode;
        this.EnableFeedback = EnableFeedback;
        this.IgnorePointer = IgnorePointer;
        this.ShowOnFocus = ShowOnFocus;
    }

    public double? Height { get; init; }

    public BoxConstraints? Constraints { get; init; }

    public EdgeInsetsGeometry? Padding { get; init; }

    public EdgeInsetsGeometry? Margin { get; init; }

    public double? VerticalOffset { get; init; }

    public bool? PreferBelow { get; init; }

    public bool? ExcludeFromSemantics { get; init; }

    public Decoration? Decoration { get; init; }

    public TextStyle? TextStyle { get; init; }

    public TextAlign? TextAlign { get; init; }

    public TimeSpan? WaitDuration { get; init; }

    public TimeSpan? ShowDuration { get; init; }

    public TimeSpan? ExitDuration { get; init; }

    public TooltipTriggerMode? TriggerMode { get; init; }

    public bool? EnableFeedback { get; init; }

    /// <summary>Whether the tooltip overlay should be invisible to hit testing.</summary>
    /// <remarks>
    /// If <c>false</c>, moving the mouse pointer onto the tooltip overlay keeps the tooltip visible
    /// (satisfying WCAG 1.4.13 Hoverable). This value is used if <see cref="Tooltip.IgnorePointer"/> is null.
    /// </remarks>
    public bool? IgnorePointer { get; init; }

    /// <summary>Whether the tooltip is shown when its widget receives keyboard focus.</summary>
    /// <remarks>
    /// If <c>true</c>, keyboard users can read the tooltip without a mouse (satisfying WCAG 2.1.1 Keyboard). This value
    /// is used if <see cref="Tooltip.ShowOnFocus"/> is null. If this value is null, the default is false.
    /// </remarks>
    public bool? ShowOnFocus { get; init; }

    public TooltipThemeData CopyWith(
        double? height = null,
        BoxConstraints? constraints = null,
        EdgeInsetsGeometry? padding = null,
        EdgeInsetsGeometry? margin = null,
        double? verticalOffset = null,
        bool? preferBelow = null,
        bool? excludeFromSemantics = null,
        Decoration? decoration = null,
        TextStyle? textStyle = null,
        TextAlign? textAlign = null,
        TimeSpan? waitDuration = null,
        TimeSpan? showDuration = null,
        TimeSpan? exitDuration = null,
        TooltipTriggerMode? triggerMode = null,
        bool? enableFeedback = null,
        bool? ignorePointer = null,
        bool? showOnFocus = null)
    {
        return new TooltipThemeData(
            Height: height ?? Height,
            Constraints: constraints ?? Constraints,
            Padding: padding ?? Padding,
            Margin: margin ?? Margin,
            VerticalOffset: verticalOffset ?? VerticalOffset,
            PreferBelow: preferBelow ?? PreferBelow,
            ExcludeFromSemantics: excludeFromSemantics ?? ExcludeFromSemantics,
            Decoration: decoration ?? Decoration,
            TextStyle: textStyle ?? TextStyle,
            TextAlign: textAlign ?? TextAlign,
            WaitDuration: waitDuration ?? WaitDuration,
            ShowDuration: showDuration ?? ShowDuration,
            ExitDuration: exitDuration ?? ExitDuration,
            TriggerMode: triggerMode ?? TriggerMode,
            EnableFeedback: enableFeedback ?? EnableFeedback,
            IgnorePointer: ignorePointer ?? IgnorePointer,
            ShowOnFocus: showOnFocus ?? ShowOnFocus);
    }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        object nullDefault = DiagnosticsDefaults.NullValue;
        properties.Add(new DoubleProperty("height", Height, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<BoxConstraints?>("constraints", Constraints, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry?>("padding", Padding, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry?>("margin", Margin, defaultValue: nullDefault));
        properties.Add(new DoubleProperty("vertical offset", VerticalOffset, defaultValue: nullDefault));
        properties.Add(new FlagProperty("position", PreferBelow, "below", "above", showName: true));
        properties.Add(new FlagProperty("semantics", ExcludeFromSemantics, "excluded", showName: true));
        properties.Add(new DiagnosticsProperty<Decoration?>("decoration", Decoration, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<TextStyle?>("textStyle", TextStyle, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<TextAlign?>("textAlign", TextAlign, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<TimeSpan?>("wait duration", WaitDuration, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<TimeSpan?>("show duration", ShowDuration, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<TimeSpan?>("exit duration", ExitDuration, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<TooltipTriggerMode?>(
            "triggerMode",
            TriggerMode,
            defaultValue: nullDefault));
        properties.Add(new FlagProperty("enableFeedback", EnableFeedback, "true", showName: true));
        properties.Add(new DiagnosticsProperty<bool?>("ignorePointer", IgnorePointer, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<bool?>("showOnFocus", ShowOnFocus, defaultValue: nullDefault));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public class TooltipTheme : InheritedTheme
{
    public TooltipTheme(TooltipThemeData data, Widget child, Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public TooltipThemeData Data { get; }

    public override Widget Wrap(BuildContext context, Widget child) => new TooltipTheme(Data, child);

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((TooltipTheme)oldWidget).Data, Data);
    }

    public static TooltipThemeData Of(BuildContext context)
    {
        return context.DependOnInheritedWidgetOfExactType<TooltipTheme>()?.Data ?? Theme.Of(context).TooltipTheme;
    }
}
