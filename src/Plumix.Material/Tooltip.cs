using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/tooltip.dart

public class Tooltip : StatefulWidget
{
    public Tooltip(
        string? message = null,
        InlineSpan? richMessage = null,
        Widget? child = null,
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
        bool enableTapToDismiss = true,
        TooltipTriggerMode? triggerMode = null,
        bool? enableFeedback = null,
        TooltipTriggeredCallback? onTriggered = null,
        MouseCursor? mouseCursor = null,
        bool? ignorePointer = null,
        TooltipPositionDelegate? positionDelegate = null,
        Key? key = null,
        bool? showOnFocus = null) : base(key)
    {
        if (height.HasValue && constraints.HasValue)
        {
            throw new ArgumentException("Only one of height and constraints may be specified.");
        }

        if ((message is null) == (richMessage is null))
        {
            throw new ArgumentException(
                "Either `message` or `richMessage` must be specified, but not both.",
                nameof(richMessage));
        }

        Message = message;
        RichMessage = richMessage;
        Child = child;
        Height = height;
        Constraints = constraints;
        Padding = padding;
        Margin = margin;
        VerticalOffset = verticalOffset;
        PreferBelow = preferBelow;
        ExcludeFromSemantics = excludeFromSemantics;
        Decoration = decoration;
        TextStyle = textStyle;
        TextAlign = textAlign;
        WaitDuration = waitDuration;
        ShowDuration = showDuration;
        ExitDuration = exitDuration;
        EnableTapToDismiss = enableTapToDismiss;
        TriggerMode = triggerMode;
        EnableFeedback = enableFeedback;
        OnTriggered = onTriggered;
        MouseCursor = mouseCursor;
        IgnorePointer = ignorePointer;
        PositionDelegate = positionDelegate;
        ShowOnFocus = showOnFocus;
    }

    /// The text to display in the tooltip.
    ///
    /// Only one of [Message] and [RichMessage] may be non-null.
    public string? Message { get; }

    /// The rich text to display in the tooltip.
    ///
    /// Only one of [Message] and [RichMessage] may be non-null.
    public InlineSpan? RichMessage { get; }

    public Widget? Child { get; }

    public double? Height { get; }

    public BoxConstraints? Constraints { get; }

    public EdgeInsetsGeometry? Padding { get; }

    public EdgeInsetsGeometry? Margin { get; }

    public double? VerticalOffset { get; }

    public bool? PreferBelow { get; }

    public bool? ExcludeFromSemantics { get; }

    public Decoration? Decoration { get; }

    public TextStyle? TextStyle { get; }

    public TextAlign? TextAlign { get; }

    public TimeSpan? WaitDuration { get; }

    public TimeSpan? ShowDuration { get; }

    public TimeSpan? ExitDuration { get; }

    public bool EnableTapToDismiss { get; }

    public TooltipTriggerMode? TriggerMode { get; }

    public bool? EnableFeedback { get; }

    public TooltipTriggeredCallback? OnTriggered { get; }

    public MouseCursor? MouseCursor { get; }

    public bool? IgnorePointer { get; }

    /// <summary>Whether the tooltip is shown when <see cref="Child"/> receives keyboard focus.</summary>
    /// <remarks>
    /// When true, the tooltip appears when focus moves into <see cref="Child"/> while
    /// <see cref="FocusManager.HighlightMode"/> is <see cref="FocusHighlightMode.Traditional"/>, and hides when focus
    /// leaves. Focus from touch does not show it. Pressing Escape dismisses it without moving focus. If null,
    /// <see cref="TooltipThemeData.ShowOnFocus"/> is used; if that is also null, the default is false.
    /// </remarks>
    public bool? ShowOnFocus { get; }

    public TooltipPositionDelegate? PositionDelegate { get; }

    public static bool DismissAllToolTips() => RawTooltip.DismissAllToolTips();

    public override State CreateState() => new TooltipState();

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new StringProperty(
            "message",
            Message,
            showName: Message is null,
            defaultValue: Message is null ? DiagnosticsDefaults.NullValue : DiagnosticsDefaults.NoDefaultValue));
        properties.Add(new StringProperty(
            "richMessage",
            RichMessage?.ToPlainText(),
            showName: RichMessage is null,
            defaultValue: RichMessage is null
                ? DiagnosticsDefaults.NullValue
                : DiagnosticsDefaults.NoDefaultValue));
        properties.Add(new DoubleProperty("height", Height, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<BoxConstraints?>(
            "constraints",
            Constraints,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry?>(
            "padding",
            Padding,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry?>(
            "margin",
            Margin,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty(
            "vertical offset",
            VerticalOffset,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new FlagProperty("position", PreferBelow, "below", "above", showName: true));
        properties.Add(new FlagProperty("semantics", ExcludeFromSemantics, "excluded", showName: true));
        properties.Add(new DiagnosticsProperty<TimeSpan?>(
            "wait duration",
            WaitDuration,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TimeSpan?>(
            "show duration",
            ShowDuration,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TimeSpan?>(
            "exit duration",
            ExitDuration,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TooltipTriggerMode?>(
            "triggerMode",
            TriggerMode,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new FlagProperty("enableFeedback", EnableFeedback, "true", showName: true));
        properties.Add(new DiagnosticsProperty<TextAlign?>(
            "textAlign",
            TextAlign,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<bool?>(
            "showOnFocus",
            ShowOnFocus,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TooltipPositionDelegate?>(
            "positionDelegate",
            PositionDelegate,
            defaultValue: DiagnosticsDefaults.NullValue));
    }
}

/// <summary>
/// Contains the state for a <see cref="Tooltip"/>. This class can be used to programmatically show the
/// tooltip, see the <see cref="EnsureTooltipVisible"/> method.
/// </summary>
public class TooltipState : State<Tooltip>
{
    private const double DefaultVerticalOffset = 24.0;
    private const bool DefaultPreferBelow = true;
    private static readonly EdgeInsetsGeometry DefaultMargin = EdgeInsetsGeometry.Zero;
    private static readonly TimeSpan DefaultShowDuration = TimeSpan.FromMilliseconds(1500);
    private static readonly TimeSpan DefaultExitDuration = TimeSpan.FromMilliseconds(100);
    private static readonly TimeSpan DefaultWaitDuration = TimeSpan.Zero;
    private const bool DefaultExcludeFromSemantics = false;
    private const TooltipTriggerMode DefaultTriggerMode = TooltipTriggerMode.LongPress;
    private const bool DefaultEnableFeedback = true;
    private const TextAlign DefaultTextAlign = TextAlign.Start;
    private const bool DefaultShowOnFocus = false;

    private readonly GlobalKey<RawTooltipState> _tooltipKey = new LabeledGlobalKey<RawTooltipState>(null);

    // Whether the child subtree currently has focus.
    private bool _hasFocus;

    // Whether the tooltip was shown because the child gained keyboard focus.
    private bool _shownForFocus;

    // From InheritedWidgets
    private bool _visible;
    private TooltipThemeData _tooltipTheme = null!;

    /// <summary>The plain text message for this tooltip.</summary>
    /// <remarks>
    /// This value will either come from <see cref="Tooltip.Message"/> or
    /// <see cref="Tooltip.RichMessage"/>.
    /// </remarks>
    private string TooltipMessage => Widget.Message ?? Widget.RichMessage!.ToPlainText();

    /// <summary>
    /// Shows the tooltip if it is not already visible. Returns <c>false</c> when the tooltip shouldn't be
    /// shown or when the tooltip was already visible.
    /// </summary>
    public bool EnsureTooltipVisible() => _tooltipKey.CurrentState?.EnsureTooltipVisible() ?? false;

    private void HandleFocusChange(bool hasFocus)
    {
        _hasFocus = hasFocus;
        if (!hasFocus)
        {
            if (_shownForFocus)
            {
                _shownForFocus = false;
                Tooltip.DismissAllToolTips();
            }

            return;
        }

        if (FocusManager.Instance.HighlightMode != FocusHighlightMode.Traditional)
        {
            return;
        }

        // Show after the frame so that, when focus moves between two tooltips, the dismiss from the one losing focus
        // runs first.
        SchedulerBinding.Instance.AddPostFrameCallback(_ =>
        {
            if (Mounted && _hasFocus)
            {
                _shownForFocus = EnsureTooltipVisible();
            }
        });
        SchedulerBinding.Instance.EnsureVisualUpdate();
    }

    public override void DidChangeDependencies()
    {
        base.DidChangeDependencies();
        _visible = TooltipVisibility.Of(Context);
        _tooltipTheme = TooltipTheme.Of(Context);
    }

    private static bool IsDesktop(TargetPlatform platform) => platform
        is TargetPlatform.MacOS or TargetPlatform.Linux or TargetPlatform.Windows;

    // https://material.io/components/tooltips#specs
    private double GetDefaultTooltipHeight() => IsDesktop(Theme.Of(Context).Platform) ? 24.0 : 32.0;

    private EdgeInsets GetDefaultPadding() => IsDesktop(Theme.Of(Context).Platform)
        ? EdgeInsets.Symmetric(horizontal: 8.0, vertical: 4.0)
        : EdgeInsets.Symmetric(horizontal: 16.0, vertical: 4.0);

    private static double GetDefaultFontSize(TargetPlatform platform) => IsDesktop(platform) ? 12.0 : 14.0;

    private Offset GetDefaultPositionDelegate(TooltipPositionContext context)
    {
        double effectiveVerticalOffset =
            Widget.VerticalOffset ?? _tooltipTheme.VerticalOffset ?? DefaultVerticalOffset;
        bool effectivePreferBelow = Widget.PreferBelow ?? _tooltipTheme.PreferBelow ?? DefaultPreferBelow;
        TooltipPositionContext resolvedContext = context with
        {
            VerticalOffset = effectiveVerticalOffset,
            PreferBelow = effectivePreferBelow,
        };
        return Widget.PositionDelegate?.Invoke(resolvedContext)
               ?? RawTooltipPositionLayoutDelegate.PositionDependentBox(
                   size: context.OverlaySize,
                   childSize: context.TooltipSize,
                   target: context.Target,
                   verticalOffset: effectiveVerticalOffset,
                   preferBelow: effectivePreferBelow);
    }

    public override Widget Build(BuildContext context)
    {
        // If no message is provided, there is no need to create a tooltip overlay
        // to show an empty container. In this case, just return the wrapped child
        // as is, or SizedBox.Shrink if a child is not provided.
        if (TooltipMessage.Length == 0)
        {
            return Widget.Child ?? SizedBox.Shrink();
        }

        ThemeData theme = Theme.Of(context);
        bool dark = theme.Brightness == Brightness.Dark;
        TextStyle defaultTextStyle = theme.TextTheme.BodyMedium!.CopyWith(
            color: dark ? Colors.Black : Colors.White,
            fontSize: GetDefaultFontSize(theme.Platform));
        var defaultDecoration = new BoxDecoration(
            Color: (dark ? Colors.White : Colors.Grey[700]!).WithOpacity(0.9),
            BorderRadius: BorderRadius.All(Radius.Circular(4)));
        var defaultConstraints = new BoxConstraints(
            MinHeight: Widget.Height ?? _tooltipTheme.Height ?? GetDefaultTooltipHeight());

        Widget tooltipBox = new TooltipBox(
            constraints: Widget.Constraints ?? _tooltipTheme.Constraints ?? defaultConstraints,
            textStyle: Widget.TextStyle ?? _tooltipTheme.TextStyle ?? defaultTextStyle,
            textAlign: Widget.TextAlign ?? _tooltipTheme.TextAlign ?? DefaultTextAlign,
            decoration: Widget.Decoration ?? _tooltipTheme.Decoration ?? defaultDecoration,
            padding: Widget.Padding ?? _tooltipTheme.Padding ?? GetDefaultPadding(),
            margin: Widget.Margin ?? _tooltipTheme.Margin ?? DefaultMargin,
            richMessage: Widget.RichMessage ?? new TextSpan(text: Widget.Message));

        Widget effectiveChild = new MouseRegion(
            cursor: Widget.MouseCursor ?? MouseCursor.Defer,
            child: Widget.Child ?? SizedBox.Shrink());

        bool excludeFromSemantics = Widget.ExcludeFromSemantics
                                    ?? _tooltipTheme.ExcludeFromSemantics
                                    ?? DefaultExcludeFromSemantics;

        if (_visible)
        {
            if (Widget.ShowOnFocus ?? _tooltipTheme.ShowOnFocus ?? DefaultShowOnFocus)
            {
                effectiveChild = new Focus(
                    canRequestFocus: false,
                    skipTraversal: true,
                    includeSemantics: false,
                    onFocusChange: HandleFocusChange,
                    child: effectiveChild);
            }

            effectiveChild = new RawTooltip(
                key: _tooltipKey,
                semanticsTooltip: excludeFromSemantics ? null : TooltipMessage,
                tooltipBuilder: (_, animation) => new FadeTransition(opacity: animation, child: tooltipBox),
                touchDelay: Widget.ShowDuration ?? _tooltipTheme.ShowDuration ?? DefaultShowDuration,
                triggerMode: Widget.TriggerMode ?? _tooltipTheme.TriggerMode ?? DefaultTriggerMode,
                enableFeedback: Widget.EnableFeedback ?? _tooltipTheme.EnableFeedback ?? DefaultEnableFeedback,
                hoverDelay: Widget.WaitDuration ?? _tooltipTheme.WaitDuration ?? DefaultWaitDuration,
                enableTapToDismiss: Widget.EnableTapToDismiss,
                onTriggered: Widget.OnTriggered,
                dismissDelay: Widget.ExitDuration ?? _tooltipTheme.ExitDuration ?? DefaultExitDuration,
                positionDelegate: GetDefaultPositionDelegate,
                ignorePointer: Widget.IgnorePointer ?? _tooltipTheme.IgnorePointer ?? Widget.Message is not null,
                child: effectiveChild);
        }

        return effectiveChild;
    }
}

/// <summary>Dart's <c>_TooltipBox</c>.</summary>
internal sealed class TooltipBox(
    BoxConstraints constraints,
    TextStyle textStyle,
    TextAlign textAlign,
    Decoration? decoration,
    EdgeInsetsGeometry? padding,
    EdgeInsetsGeometry? margin,
    InlineSpan richMessage) : StatelessWidget
{
    public override Widget Build(BuildContext context) => new ConstrainedBox(
        constraints: constraints,
        child: new DefaultTextStyle(
            style: textStyle,
            textAlign: textAlign,
            child: new Container(
                decoration: decoration,
                padding: padding,
                margin: margin,
                child: new Center(
                    widthFactor: 1.0,
                    heightFactor: 1.0,
                    child: Text.Rich(richMessage, style: textStyle, textAlign: textAlign)))));
}
