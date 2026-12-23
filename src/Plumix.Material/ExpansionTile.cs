using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/expansion_tile.dart
public sealed class ExpansionTile : StatefulWidget
{
    public ExpansionTile(
        Widget title,
        Widget? leading = null,
        Widget? subtitle = null,
        Action<bool>? onExpansionChanged = null,
        IReadOnlyList<Widget>? children = null,
        Widget? trailing = null,
        bool showTrailingIcon = true,
        bool initiallyExpanded = false,
        bool maintainState = false,
        EdgeInsetsGeometry? tilePadding = null,
        CrossAxisAlignment? expandedCrossAxisAlignment = null,
        AlignmentGeometry? expandedAlignment = null,
        EdgeInsetsGeometry? childrenPadding = null,
        Color? backgroundColor = null,
        Color? collapsedBackgroundColor = null,
        Color? textColor = null,
        Color? collapsedTextColor = null,
        Color? iconColor = null,
        Color? collapsedIconColor = null,
        ShapeBorder? shape = null,
        ShapeBorder? collapsedShape = null,
        Clip? clipBehavior = null,
        ListTileControlAffinity? controlAffinity = null,
        ExpansibleController? controller = null,
        bool? dense = null,
        Color? splashColor = null,
        VisualDensity? visualDensity = null,
        double? minTileHeight = null,
        bool? enableFeedback = true,
        bool enabled = true,
        AnimationStyle? expansionAnimationStyle = null,
        bool internalAddSemanticForOnTap = false,
        WidgetStatesController? statesController = null,
        Key? key = null) : base(key)
    {
        DebugAssertions.Assert(
            expandedCrossAxisAlignment != CrossAxisAlignment.Baseline,
            "CrossAxisAlignment.baseline is not supported since the expanded children "
            + "are aligned in a column, not a row. Try to use another constant.");

        Title = title ?? throw new ArgumentNullException(nameof(title));
        Leading = leading;
        Subtitle = subtitle;
        OnExpansionChanged = onExpansionChanged;
        Children = children ?? [];
        Trailing = trailing;
        ShowTrailingIcon = showTrailingIcon;
        InitiallyExpanded = initiallyExpanded;
        MaintainState = maintainState;
        TilePadding = tilePadding;
        ExpandedCrossAxisAlignment = expandedCrossAxisAlignment;
        ExpandedAlignment = expandedAlignment;
        ChildrenPadding = childrenPadding;
        BackgroundColor = backgroundColor;
        CollapsedBackgroundColor = collapsedBackgroundColor;
        TextColor = textColor;
        CollapsedTextColor = collapsedTextColor;
        IconColor = iconColor;
        CollapsedIconColor = collapsedIconColor;
        Shape = shape;
        CollapsedShape = collapsedShape;
        ClipBehavior = clipBehavior;
        ControlAffinity = controlAffinity;
        Controller = controller;
        Dense = dense;
        SplashColor = splashColor;
        VisualDensity = visualDensity;
        MinTileHeight = minTileHeight;
        EnableFeedback = enableFeedback;
        Enabled = enabled;
        ExpansionAnimationStyle = expansionAnimationStyle;
        InternalAddSemanticForOnTap = internalAddSemanticForOnTap;
        StatesController = statesController;
    }

    public Widget? Leading { get; }
    public Widget Title { get; }
    public Widget? Subtitle { get; }
    public Action<bool>? OnExpansionChanged { get; }
    public IReadOnlyList<Widget> Children { get; }
    public Widget? Trailing { get; }
    public bool ShowTrailingIcon { get; }
    public bool InitiallyExpanded { get; }
    public bool MaintainState { get; }
    public EdgeInsetsGeometry? TilePadding { get; }
    public CrossAxisAlignment? ExpandedCrossAxisAlignment { get; }
    public AlignmentGeometry? ExpandedAlignment { get; }
    public EdgeInsetsGeometry? ChildrenPadding { get; }
    public Color? BackgroundColor { get; }
    public Color? CollapsedBackgroundColor { get; }
    public Color? TextColor { get; }
    public Color? CollapsedTextColor { get; }
    public Color? IconColor { get; }
    public Color? CollapsedIconColor { get; }
    public ShapeBorder? Shape { get; }
    public ShapeBorder? CollapsedShape { get; }
    public Clip? ClipBehavior { get; }
    public ListTileControlAffinity? ControlAffinity { get; }
    public ExpansibleController? Controller { get; }
    public bool? Dense { get; }
    public Color? SplashColor { get; }
    public VisualDensity? VisualDensity { get; }
    public double? MinTileHeight { get; }
    public bool? EnableFeedback { get; }
    public bool Enabled { get; }
    public AnimationStyle? ExpansionAnimationStyle { get; }
    public bool InternalAddSemanticForOnTap { get; }
    public WidgetStatesController? StatesController { get; }

    public override State CreateState() => new ExpansionTileState();

    private sealed class ExpansionTileState : State<ExpansionTile>
    {
        private static readonly Animatable<double> EaseInTween = new CurveTween(Curves.EaseIn);
        private static readonly Animatable<double> EaseOutTween = new CurveTween(Curves.EaseOut);
        private static readonly Animatable<double> HalfTween = new Tween<double>(0.0, 0.5);

        private readonly ShapeBorderTween _borderTween = new();
        private readonly ColorTween _headerColorTween = new();
        private readonly ColorTween _iconColorTween = new();
        private readonly ColorTween _backgroundColorTween = new();

        private ExpansionTileThemeData _expansionTileTheme = null!;
        private ExpansibleController _tileController = null!;
        private Timer? _timer;
        private Curve _curve = Curves.EaseIn;
        private Curve? _reverseCurve;
        private TimeSpan _duration = TimeSpan.FromMilliseconds(200);

        public override void InitState()
        {
            base.InitState();
            _tileController = Widget.Controller ?? new ExpansibleController();
            if (Widget.InitiallyExpanded)
            {
                _tileController.Expand();
            }

            _tileController.AddListener(OnExpansionChanged);
        }

        public override void Dispose()
        {
            _tileController.RemoveListener(OnExpansionChanged);
            if (Widget.Controller is null)
            {
                _tileController.Dispose();
            }

            _timer?.Cancel();
            _timer = null;
            base.Dispose();
        }

        private void OnExpansionChanged()
        {
            TextDirection textDirection = WidgetsLocalizations.Of(Context).TextDirection;
            MaterialLocalizations localizations = MaterialLocalizations.Of(Context);
            string stateHint = _tileController.IsExpanded ? localizations.CollapsedHint : localizations.ExpandedHint;

            if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS)
            {
                // VoiceOver interrupts an announcement made right away (flutter/flutter#122101).
                _timer?.Cancel();
                _timer = new Timer(TimeSpan.FromSeconds(1), () =>
                {
                    SendAnnouncement(View.Of(Context), stateHint, textDirection);
                    _timer?.Cancel();
                    _timer = null;
                });
            }
            // Android announces through the live region of the header.
            else if (PlatformDefaults.TargetPlatform != TargetPlatform.Android)
            {
                SendAnnouncement(View.Of(Context), stateHint, textDirection);
            }

            Widget.OnExpansionChanged?.Invoke(_tileController.IsExpanded);
        }

        private static void SendAnnouncement(FlutterView view, string message, TextDirection textDirection)
        {
            Task announcement = SemanticsService.SendAnnouncement(view, message, textDirection);
            EventLoop.RunAsync(async () =>
            {
                try
                {
                    await announcement;
                }
                catch (Exception exception)
                {
                    FlutterError.ReportError(new FlutterErrorDetails(
                        exception: exception,
                        stack: exception.StackTrace,
                        library: "material library",
                        context: new ErrorDescription("while sending semantics announcement")));
                }
            });
        }

        // Platform or null affinity defaults to trailing.
        private ListTileControlAffinity EffectiveAffinity()
        {
            ListTileThemeData listTileTheme = ListTileTheme.Of(Context);
            ListTileControlAffinity affinity =
                Widget.ControlAffinity ?? listTileTheme.ControlAffinity ?? ListTileControlAffinity.Trailing;
            return affinity == ListTileControlAffinity.Leading
                ? ListTileControlAffinity.Leading
                : ListTileControlAffinity.Trailing;
        }

        private static Widget BuildIcon(Animation<double> animation) => new RotationTransition(
            turns: animation.Drive(HalfTween.Chain(EaseInTween)),
            child: new Icon(Icons.ExpandMore));

        private Widget? BuildLeadingIcon(Animation<double> animation) =>
            EffectiveAffinity() == ListTileControlAffinity.Leading ? BuildIcon(animation) : null;

        private Widget? BuildTrailingIcon(Animation<double> animation) =>
            EffectiveAffinity() == ListTileControlAffinity.Trailing ? BuildIcon(animation) : null;

        private Widget BuildHeader(BuildContext context, Animation<double> animation)
        {
            Animation<Color?> iconColor = animation.Drive(_iconColorTween.Chain(EaseInTween));
            Animation<Color?> headerColor = animation.Drive(_headerColorTween.Chain(EaseInTween));
            MaterialLocalizations localizations = MaterialLocalizations.Of(context);
            string onTapHint = _tileController.IsExpanded
                ? localizations.ExpansionTileExpandedTapHint
                : localizations.ExpansionTileCollapsedTapHint;
            string semanticsHint = PlatformDefaults.TargetPlatform switch
            {
                TargetPlatform.IOS or TargetPlatform.MacOS => _tileController.IsExpanded
                    ? $"{localizations.CollapsedHint}\n {localizations.ExpansionTileExpandedHint}"
                    : $"{localizations.ExpandedHint}\n {localizations.ExpansionTileCollapsedHint}",
                _ => _tileController.IsExpanded ? localizations.CollapsedHint : localizations.ExpandedHint,
            };

            Widget child = ListTileTheme.Merge(
                iconColor: iconColor.Value ?? _expansionTileTheme.IconColor,
                textColor: headerColor.Value,
                child: new ListTile(
                    enabled: Widget.Enabled,
                    onTap: _tileController.IsExpanded ? _tileController.Collapse : _tileController.Expand,
                    dense: Widget.Dense,
                    splashColor: Widget.SplashColor,
                    visualDensity: Widget.VisualDensity,
                    enableFeedback: Widget.EnableFeedback,
                    contentPadding: Widget.TilePadding ?? _expansionTileTheme.TilePadding,
                    leading: Widget.Leading ?? BuildLeadingIcon(animation),
                    title: Widget.Title,
                    subtitle: Widget.Subtitle,
                    trailing: Widget.ShowTrailingIcon ? Widget.Trailing ?? BuildTrailingIcon(animation) : null,
                    minTileHeight: Widget.MinTileHeight,
                    internalAddSemanticForOnTap: Widget.InternalAddSemanticForOnTap,
                    statesController: Widget.StatesController));

            child = new Semantics(hint: semanticsHint, onTapHint: onTapHint, child: child);
            return PlatformDefaults.TargetPlatform == TargetPlatform.Android
                ? new Semantics(
                    container: true,
                    label: semanticsHint,
                    liveRegion: true,
                    accessibilityFocusBlockType: AccessibilityFocusBlockType.BlockNode,
                    child: child)
                : child;
        }

        private Widget BuildBody(BuildContext context, Animation<double> animation) => new Align(
            alignment: Widget.ExpandedAlignment ?? _expansionTileTheme.ExpandedAlignment ?? Alignment.Center,
            child: new Padding(
                Widget.ChildrenPadding ?? _expansionTileTheme.ChildrenPadding ?? EdgeInsetsGeometry.Zero,
                new Column(
                    crossAxisAlignment: Widget.ExpandedCrossAxisAlignment ?? CrossAxisAlignment.Center,
                    children: Widget.Children)));

        private Widget BuildExpansible(BuildContext context, Widget header, Widget body, Animation<double> animation)
        {
            Animation<Color?> animatedBackgroundColor = animation.Drive(_backgroundColorTween.Chain(EaseOutTween));
            Animation<ShapeBorder?> border = animation.Drive(_borderTween.Chain(EaseOutTween));
            Color backgroundColor =
                animatedBackgroundColor.Value ?? _expansionTileTheme.BackgroundColor ?? Colors.Transparent;
            ShapeBorder expansionTileBorder = border.Value ?? TransparentBorder();
            Clip clipBehavior = Widget.ClipBehavior ?? _expansionTileTheme.ClipBehavior ?? Clip.AntiAlias;

            Decoration decoration = new ShapeDecoration(expansionTileBorder, backgroundColor);
            Widget tile = new Padding(
                decoration.Padding,
                new Column(mainAxisSize: MainAxisSize.Min, children: [header, body]));

            bool isShapeProvided = Widget.Shape is not null
                || _expansionTileTheme.Shape is not null
                || Widget.CollapsedShape is not null
                || _expansionTileTheme.CollapsedShape is not null;
            if (isShapeProvided)
            {
                return new Material(
                    clipBehavior: clipBehavior,
                    color: backgroundColor,
                    shape: expansionTileBorder,
                    child: tile);
            }

            if (backgroundColor.A > 0)
            {
                // Lets the header's ink show over the background color.
                tile = new Material(type: MaterialType.Transparency, child: tile);
            }

            return new DecoratedBox(decoration: decoration, child: tile);
        }

        public override void DidUpdateWidget(ExpansionTile oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            ThemeData theme = Theme.Of(Context);
            _expansionTileTheme = ExpansionTileTheme.Of(Context);
            ExpansionTileThemeData defaults = ResolveDefaults(theme);
            if (!Equals(Widget.CollapsedShape, oldWidget.CollapsedShape) || !Equals(Widget.Shape, oldWidget.Shape))
            {
                UpdateShapeBorder(theme);
            }

            if (Widget.CollapsedTextColor != oldWidget.CollapsedTextColor || Widget.TextColor != oldWidget.TextColor)
            {
                UpdateHeaderColor(defaults);
            }

            if (Widget.CollapsedIconColor != oldWidget.CollapsedIconColor || Widget.IconColor != oldWidget.IconColor)
            {
                UpdateIconColor(defaults);
            }

            if (Widget.BackgroundColor != oldWidget.BackgroundColor
                || Widget.CollapsedBackgroundColor != oldWidget.CollapsedBackgroundColor)
            {
                UpdateBackgroundColor();
            }

            if (!Equals(Widget.ExpansionAnimationStyle, oldWidget.ExpansionAnimationStyle))
            {
                UpdateAnimationDuration();
                UpdateHeightFactorCurve();
            }

            if (!ReferenceEquals(Widget.Controller, oldWidget.Controller))
            {
                _tileController.RemoveListener(OnExpansionChanged);
                if (oldWidget.Controller is null)
                {
                    _tileController.Dispose();
                }

                _tileController = Widget.Controller ?? new ExpansibleController();
                _tileController.AddListener(OnExpansionChanged);
            }
        }

        public override void DidChangeDependencies()
        {
            ThemeData theme = Theme.Of(Context);
            _expansionTileTheme = ExpansionTileTheme.Of(Context);
            ExpansionTileThemeData defaults = ResolveDefaults(theme);
            UpdateAnimationDuration();
            UpdateShapeBorder(theme);
            UpdateHeaderColor(defaults);
            UpdateIconColor(defaults);
            UpdateBackgroundColor();
            UpdateHeightFactorCurve();
            base.DidChangeDependencies();
        }

        private void UpdateAnimationDuration()
        {
            _duration = Widget.ExpansionAnimationStyle?.Duration
                ?? _expansionTileTheme.ExpansionAnimationStyle?.Duration
                ?? TimeSpan.FromMilliseconds(200);
        }

        private void UpdateShapeBorder(ThemeData theme)
        {
            _borderTween.Begin = Widget.CollapsedShape ?? _expansionTileTheme.CollapsedShape ?? TransparentBorder();
            _borderTween.End = Widget.Shape
                ?? _expansionTileTheme.Shape
                ?? new Plumix.Rendering.Border(
                    top: new BorderSide(theme.DividerColor),
                    bottom: new BorderSide(theme.DividerColor));
        }

        private void UpdateHeaderColor(ExpansionTileThemeData defaults)
        {
            _headerColorTween.Begin = Widget.CollapsedTextColor
                ?? _expansionTileTheme.CollapsedTextColor
                ?? defaults.CollapsedTextColor;
            _headerColorTween.End = Widget.TextColor ?? _expansionTileTheme.TextColor ?? defaults.TextColor;
        }

        private void UpdateIconColor(ExpansionTileThemeData defaults)
        {
            _iconColorTween.Begin = Widget.CollapsedIconColor
                ?? _expansionTileTheme.CollapsedIconColor
                ?? defaults.CollapsedIconColor;
            _iconColorTween.End = Widget.IconColor ?? _expansionTileTheme.IconColor ?? defaults.IconColor;
        }

        private void UpdateBackgroundColor()
        {
            _backgroundColorTween.Begin =
                Widget.CollapsedBackgroundColor ?? _expansionTileTheme.CollapsedBackgroundColor;
            _backgroundColorTween.End = Widget.BackgroundColor ?? _expansionTileTheme.BackgroundColor;
        }

        private void UpdateHeightFactorCurve()
        {
            _curve = Widget.ExpansionAnimationStyle?.Curve
                ?? _expansionTileTheme.ExpansionAnimationStyle?.Curve
                ?? Curves.EaseIn;
            _reverseCurve = Widget.ExpansionAnimationStyle?.ReverseCurve
                ?? _expansionTileTheme.ExpansionAnimationStyle?.ReverseCurve;
        }

        private static Plumix.Rendering.Border TransparentBorder() => new(
            top: new BorderSide(Colors.Transparent),
            bottom: new BorderSide(Colors.Transparent));

        // Dart's _ExpansionTileDefaultsM3 and _ExpansionTileDefaultsM2.
        private static ExpansionTileThemeData ResolveDefaults(ThemeData theme) => theme.UseMaterial3
            ? new ExpansionTileThemeData(
                TextColor: theme.ColorScheme.OnSurface,
                IconColor: theme.ColorScheme.Primary,
                CollapsedTextColor: theme.ColorScheme.OnSurface,
                CollapsedIconColor: theme.ColorScheme.OnSurfaceVariant)
            : new ExpansionTileThemeData(
                TextColor: theme.ColorScheme.Primary,
                IconColor: theme.ColorScheme.Primary,
                CollapsedTextColor: theme.TextTheme.TitleMedium.Color,
                CollapsedIconColor: theme.UnselectedWidgetColor);

        public override Widget Build(BuildContext context) => new Expansible(
            controller: _tileController,
#pragma warning disable CS0618 // Dart passes the deprecated parameters.
            curve: _curve,
            duration: _duration,
            reverseCurve: _reverseCurve,
#pragma warning restore CS0618
            maintainState: Widget.MaintainState,
            headerBuilder: BuildHeader,
            bodyBuilder: BuildBody,
            expansibleBuilder: BuildExpansible);
    }
}
