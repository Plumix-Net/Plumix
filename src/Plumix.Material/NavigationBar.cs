using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/navigation_bar.dart

/// <summary>Material 3 Navigation Bar component.</summary>
public sealed class NavigationBar : StatelessWidget
{
    public NavigationBar(
        IReadOnlyList<Widget> destinations,
        TimeSpan? animationDuration = null,
        int selectedIndex = 0,
        Action<int>? onDestinationSelected = null,
        Color? backgroundColor = null,
        double? elevation = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        Color? indicatorColor = null,
        ShapeBorder? indicatorShape = null,
        double? height = null,
        NavigationDestinationLabelBehavior? labelBehavior = null,
        IWidgetStateProperty<Color?>? overlayColor = null,
        IWidgetStateProperty<TextStyle?>? labelTextStyle = null,
        EdgeInsetsGeometry? labelPadding = null,
        bool maintainBottomViewPadding = false,
        Key? key = null) : base(key)
    {
        ArgumentNullException.ThrowIfNull(destinations);
        DebugAssertions.Assert(destinations.Count >= 2);
        DebugAssertions.Assert(0 <= selectedIndex && selectedIndex < destinations.Count);
        Destinations = destinations;
        AnimationDuration = animationDuration;
        SelectedIndex = selectedIndex;
        OnDestinationSelected = onDestinationSelected;
        BackgroundColor = backgroundColor;
        Elevation = elevation;
        ShadowColor = shadowColor;
        SurfaceTintColor = surfaceTintColor;
        IndicatorColor = indicatorColor;
        IndicatorShape = indicatorShape;
        Height = height;
        LabelBehavior = labelBehavior;
        OverlayColor = overlayColor;
        LabelTextStyle = labelTextStyle;
        LabelPadding = labelPadding;
        MaintainBottomViewPadding = maintainBottomViewPadding;
    }

    /// <summary>The transition time for each destination as it goes between selected and unselected.</summary>
    public TimeSpan? AnimationDuration { get; }

    /// <summary>Which one of the <see cref="Destinations"/> is currently selected.</summary>
    public int SelectedIndex { get; }

    /// <summary>The list of destinations (usually <see cref="NavigationDestination"/>s) in this bar.</summary>
    public IReadOnlyList<Widget> Destinations { get; }

    /// <summary>Called when one of the <see cref="Destinations"/> is selected.</summary>
    public Action<int>? OnDestinationSelected { get; }

    public Color? BackgroundColor { get; }

    public double? Elevation { get; }

    public Color? ShadowColor { get; }

    public Color? SurfaceTintColor { get; }

    public Color? IndicatorColor { get; }

    public ShapeBorder? IndicatorShape { get; }

    /// <summary>The height of the bar itself, without the bottom safe-area padding.</summary>
    public double? Height { get; }

    public NavigationDestinationLabelBehavior? LabelBehavior { get; }

    /// <summary>The highlight color used to indicate a focused, hovered or pressed destination.</summary>
    public IWidgetStateProperty<Color?>? OverlayColor { get; }

    public IWidgetStateProperty<TextStyle?>? LabelTextStyle { get; }

    public EdgeInsetsGeometry? LabelPadding { get; }

    /// <summary>Whether the bar's <see cref="SafeArea"/> maintains the bottom view padding.</summary>
    public bool MaintainBottomViewPadding { get; }

    private Action HandleTap(int index) =>
        OnDestinationSelected is { } onDestinationSelected ? () => onDestinationSelected(index) : () => { };

    public override Widget Build(BuildContext context)
    {
        NavigationBarThemeData defaults = NavigationBarDefaults.For(context);

        NavigationBarThemeData navigationBarTheme = NavigationBarTheme.Of(context);
        double effectiveHeight = Height ?? navigationBarTheme.Height ?? defaults.Height!.Value;
        NavigationDestinationLabelBehavior effectiveLabelBehavior =
            LabelBehavior ?? navigationBarTheme.LabelBehavior ?? defaults.LabelBehavior!.Value;

        var children = new List<Widget>(Destinations.Count);
        for (int i = 0; i < Destinations.Count; i++)
        {
            int index = i;
            children.Add(new Expanded(child: new MergeSemantics(child: new Semantics(
                role: SemanticsRole.Tab,
                selected: index == SelectedIndex,
                child: new SelectableAnimatedBuilder(
                    duration: AnimationDuration ?? TimeSpan.FromMilliseconds(500),
                    isSelected: index == SelectedIndex,
                    builder: (_, animation) => new NavigationDestinationInfo(
                        index: index,
                        selectedIndex: SelectedIndex,
                        totalNumberOfDestinations: Destinations.Count,
                        selectedAnimation: animation,
                        labelBehavior: effectiveLabelBehavior,
                        indicatorColor: IndicatorColor,
                        indicatorShape: IndicatorShape,
                        overlayColor: OverlayColor,
                        onTap: HandleTap(index),
                        labelTextStyle: LabelTextStyle,
                        labelPadding: LabelPadding,
                        child: Destinations[index]))))));
        }

        return new Material(
            color: BackgroundColor ?? navigationBarTheme.BackgroundColor ?? defaults.BackgroundColor!,
            elevation: Elevation ?? navigationBarTheme.Elevation ?? defaults.Elevation!.Value,
            shadowColor: ShadowColor ?? navigationBarTheme.ShadowColor ?? defaults.ShadowColor,
            surfaceTintColor: SurfaceTintColor
                              ?? navigationBarTheme.SurfaceTintColor
                              ?? defaults.SurfaceTintColor,
            child: new SafeArea(
                maintainBottomViewPadding: MaintainBottomViewPadding,
                child: new Semantics(
                    role: SemanticsRole.TabBar,
                    explicitChildNodes: true,
                    container: true,
                    child: new SizedBox(
                        height: effectiveHeight,
                        child: new Row(children: children)))));
    }
}

/// <summary>Specifies when each <see cref="NavigationDestination"/>'s label should appear.</summary>
public enum NavigationDestinationLabelBehavior
{
    /// <summary>Always shows all of the labels under each destination, selected and unselected.</summary>
    AlwaysShow,

    /// <summary>Never shows any of the labels under the navigation bar destinations, selected or not.</summary>
    AlwaysHide,

    /// <summary>Only shows the labels of the selected navigation bar destination.</summary>
    OnlyShowSelected,
}

/// <summary>A Material 3 <see cref="NavigationBar"/> destination.</summary>
public sealed class NavigationDestination : StatelessWidget
{
    private static readonly HashSet<WidgetState> SelectedState = [WidgetState.Selected];
    private static readonly HashSet<WidgetState> UnselectedState = [];
    private static readonly HashSet<WidgetState> DisabledState = [WidgetState.Disabled];

    public NavigationDestination(
        Widget icon,
        string label,
        Widget? selectedIcon = null,
        string? tooltip = null,
        bool enabled = true,
        Key? key = null) : base(key)
    {
        Icon = icon ?? throw new ArgumentNullException(nameof(icon));
        Label = label ?? throw new ArgumentNullException(nameof(label));
        SelectedIcon = selectedIcon;
        Tooltip = tooltip;
        Enabled = enabled;
    }

    /// <summary>The <see cref="Widget"/> (usually an <see cref="Widgets.Icon"/>) that's displayed.</summary>
    public Widget Icon { get; }

    /// <summary>The optional widget that's displayed when this destination is selected.</summary>
    public Widget? SelectedIcon { get; }

    /// <summary>The text label that appears below the icon.</summary>
    public string Label { get; }

    /// <summary>The text to display in the tooltip; defaults to <see cref="Label"/>.</summary>
    public string? Tooltip { get; }

    /// <summary>Indicates that this destination is selectable.</summary>
    public bool Enabled { get; }

    public override Widget Build(BuildContext context)
    {
        NavigationDestinationInfo info = NavigationDestinationInfo.Of(context);
        NavigationBarThemeData navigationBarTheme = NavigationBarTheme.Of(context);
        NavigationBarThemeData defaults = NavigationBarDefaults.For(context);
        Animation<double> animation = info.SelectedAnimation;

        IconThemeData IconThemeFor(HashSet<WidgetState> states) =>
            navigationBarTheme.IconTheme?.Resolve(states) ?? defaults.IconTheme!.Resolve(states)!;

        TextStyle? LabelStyleFor(HashSet<WidgetState> states) =>
            info.LabelTextStyle?.Resolve(states)
            ?? navigationBarTheme.LabelTextStyle?.Resolve(states)
            ?? defaults.LabelTextStyle!.Resolve(states);

        return new NavigationBarDestinationBuilder(
            label: Label,
            tooltip: Tooltip,
            enabled: Enabled,
            buildIcon: _ =>
            {
                Widget selectedIconWidget = IconTheme.Merge(
                    data: IconThemeFor(Enabled ? SelectedState : DisabledState),
                    child: SelectedIcon ?? Icon);
                Widget unselectedIconWidget = IconTheme.Merge(
                    data: IconThemeFor(Enabled ? UnselectedState : DisabledState),
                    child: Icon);

                return new Stack(
                    alignment: Alignment.Center,
                    children:
                    [
                        new NavigationIndicator(
                            animation: animation,
                            color: info.IndicatorColor
                                   ?? navigationBarTheme.IndicatorColor
                                   ?? defaults.IndicatorColor!,
                            shape: info.IndicatorShape
                                   ?? navigationBarTheme.IndicatorShape
                                   ?? defaults.IndicatorShape!),
                        new StatusTransitionWidgetBuilder(
                            animation: animation,
                            builder: (_, _) => animation.Status.IsForwardOrCompleted()
                                ? selectedIconWidget
                                : unselectedIconWidget),
                    ]);
            },
            buildLabel: _ =>
            {
                EdgeInsetsGeometry labelPadding =
                    info.LabelPadding ?? navigationBarTheme.LabelPadding ?? defaults.LabelPadding!.Value;
                TextStyle? textStyle = LabelStyleFor(
                    !Enabled ? DisabledState
                    : animation.Status.IsForwardOrCompleted() ? SelectedState
                    : UnselectedState);

                return new Padding(
                    labelPadding,
                    // Set the maximum text scale factor for the label to keep the visual hierarchy the
                    // same even with larger font sizes. To opt out, wrap the label widget in a
                    // MediaQuery widget with a different TextScaler.
                    child: MediaQuery.WithClampedTextScaling(
                        maxScaleFactor: NavigationBarDefaults.MaxLabelTextScaleFactor,
                        child: new Text(Label, style: textStyle)));
            });
    }
}

/// <summary>
/// Dart's private <c>_NavigationDestinationBuilder</c>: builds a destination (icon, label, semantics, tooltip and
/// ink) out of icon and label builders.
/// </summary>
internal sealed class NavigationBarDestinationBuilder : StatefulWidget
{
    public NavigationBarDestinationBuilder(
        WidgetBuilder buildIcon,
        WidgetBuilder buildLabel,
        string label,
        string? tooltip = null,
        bool enabled = true)
    {
        BuildIcon = buildIcon;
        BuildLabel = buildLabel;
        Label = label;
        Tooltip = tooltip;
        Enabled = enabled;
    }

    public WidgetBuilder BuildIcon { get; }
    public WidgetBuilder BuildLabel { get; }
    public string Label { get; }
    public string? Tooltip { get; }
    public bool Enabled { get; }

    public override State CreateState() => new NavigationBarDestinationBuilderState();
}

internal sealed class NavigationBarDestinationBuilderState : State<NavigationBarDestinationBuilder>
{
    private readonly GlobalKey _iconKey = new LabeledGlobalKey<State>(null);

    public override Widget Build(BuildContext context)
    {
        NavigationDestinationInfo info = NavigationDestinationInfo.Of(context);
        NavigationBarThemeData navigationBarTheme = NavigationBarTheme.Of(context);
        NavigationBarThemeData defaults = NavigationBarDefaults.For(context);

        return new NavigationBarDestinationSemantics(
            enabled: Widget.Enabled,
            child: new NavigationBarDestinationTooltip(
                message: Widget.Tooltip ?? Widget.Label,
                child: new NavigationBarIndicatorInkWell(
                    iconKey: _iconKey,
                    labelBehavior: info.LabelBehavior,
                    customBorder: info.IndicatorShape
                                  ?? navigationBarTheme.IndicatorShape
                                  ?? defaults.IndicatorShape,
                    overlayColor: info.OverlayColor ?? navigationBarTheme.OverlayColor,
                    onTap: Widget.Enabled ? info.OnTap : null,
                    child: new Row(children:
                    [
                        new Expanded(child: new NavigationBarDestinationLayout(
                            icon: Widget.BuildIcon(context),
                            iconKey: _iconKey,
                            label: Widget.BuildLabel(context))),
                    ]))));
    }
}

/// <summary>Dart's private <c>_IndicatorInkWell</c> of navigation_bar.dart.</summary>
internal sealed class NavigationBarIndicatorInkWell : InkResponse
{
    public NavigationBarIndicatorInkWell(
        GlobalKey iconKey,
        NavigationDestinationLabelBehavior labelBehavior,
        IWidgetStateProperty<Color?>? overlayColor = null,
        ShapeBorder? customBorder = null,
        Action? onTap = null,
        Widget? child = null)
        : base(
            child: child,
            onTap: onTap,
            containedInkWell: true,
            highlightColor: Colors.Transparent,
            overlayColor: overlayColor,
            customBorder: customBorder)
    {
        IconKey = iconKey;
        LabelBehavior = labelBehavior;
    }

    public GlobalKey IconKey { get; }

    public NavigationDestinationLabelBehavior LabelBehavior { get; }

    public override RectCallback? GetRectCallback(RenderBox referenceBox)
    {
        return () =>
        {
            var iconBox = (RenderBox)IconKey.CurrentContext!.FindRenderObject()!;
            Rect iconRect = iconBox.LocalToGlobal(Offset.Zero) & iconBox.Size;
            return referenceBox.GlobalToLocal(iconRect.TopLeft) & iconBox.Size;
        };
    }
}

/// <summary>
/// Dart's private <c>_NavigationDestinationInfo</c>: inherited widget for passing data from the
/// <see cref="NavigationBar"/> to the descendants.
/// </summary>
internal sealed class NavigationDestinationInfo : InheritedWidget
{
    public NavigationDestinationInfo(
        int index,
        int selectedIndex,
        int totalNumberOfDestinations,
        Animation<double> selectedAnimation,
        NavigationDestinationLabelBehavior labelBehavior,
        Color? indicatorColor,
        ShapeBorder? indicatorShape,
        IWidgetStateProperty<Color?>? overlayColor,
        Action onTap,
        Widget child,
        IWidgetStateProperty<TextStyle?>? labelTextStyle = null,
        EdgeInsetsGeometry? labelPadding = null) : base(child)
    {
        Index = index;
        SelectedIndex = selectedIndex;
        TotalNumberOfDestinations = totalNumberOfDestinations;
        SelectedAnimation = selectedAnimation;
        LabelBehavior = labelBehavior;
        IndicatorColor = indicatorColor;
        IndicatorShape = indicatorShape;
        OverlayColor = overlayColor;
        OnTap = onTap;
        LabelTextStyle = labelTextStyle;
        LabelPadding = labelPadding;
    }

    public int Index { get; }
    public int SelectedIndex { get; }
    public int TotalNumberOfDestinations { get; }
    public Animation<double> SelectedAnimation { get; }
    public NavigationDestinationLabelBehavior LabelBehavior { get; }
    public Color? IndicatorColor { get; }
    public ShapeBorder? IndicatorShape { get; }
    public IWidgetStateProperty<Color?>? OverlayColor { get; }
    public Action OnTap { get; }
    public IWidgetStateProperty<TextStyle?>? LabelTextStyle { get; }
    public EdgeInsetsGeometry? LabelPadding { get; }

    public static NavigationDestinationInfo Of(BuildContext context)
    {
        NavigationDestinationInfo? result = context.DependOnInheritedWidgetOfExactType<NavigationDestinationInfo>();
        DebugAssertions.Assert(
            result is not null,
            "Navigation destinations need a _NavigationDestinationInfo parent, "
            + "which is usually provided by NavigationBar.");
        return result!;
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        var old = (NavigationDestinationInfo)oldWidget;
        return Index != old.Index
               || TotalNumberOfDestinations != old.TotalNumberOfDestinations
               || !ReferenceEquals(SelectedAnimation, old.SelectedAnimation)
               || LabelBehavior != old.LabelBehavior
               || OnTap != old.OnTap;
    }
}

/// <summary>Selection indicator of the Material 3 <see cref="NavigationBar"/> and rail.</summary>
public sealed class NavigationIndicator : StatelessWidget
{
    public NavigationIndicator(
        Animation<double> animation,
        Color? color = null,
        double width = NavigationBarDefaults.IndicatorWidth,
        double height = NavigationBarDefaults.IndicatorHeight,
        BorderRadius? borderRadius = null,
        ShapeBorder? shape = null,
        Key? key = null) : base(key)
    {
        Animation = animation ?? throw new ArgumentNullException(nameof(animation));
        Color = color;
        Width = width;
        Height = height;
        BorderRadius = borderRadius ?? Rendering.BorderRadius.Circular(16);
        Shape = shape;
    }

    /// <summary>Determines the scale of the indicator: 0 is unselected, 1 is selected.</summary>
    public Animation<double> Animation { get; }

    /// <summary>The fill color; defaults to <see cref="ColorScheme.Secondary"/>.</summary>
    public Color? Color { get; }

    public double Width { get; }

    public double Height { get; }

    /// <summary>The border radius of the indicator's default shape; unused when <see cref="Shape"/> is set.</summary>
    public BorderRadius BorderRadius { get; }

    public ShapeBorder? Shape { get; }

    public override Widget Build(BuildContext context)
    {
        return new AnimatedBuilder(
            animation: Animation,
            builder: (context, child) =>
            {
                // The scale should be 0 when the animation is unselected, as soon as the animation starts,
                // the scale jumps to 40%, and then animates to 100% along a curve.
                double scale = Animation.Status.IsDismissed()
                    ? 0.0
                    : new DoubleTween(begin: 0.4, end: 1.0).Transform(
                        new CurveTween(curve: Curves.EaseInOutCubicEmphasized).Transform(Animation.Value));

                // The indicator is drawn by the Ink widget below, which paints on the nearest ancestor
                // Material rather than locally. When the animation ticks without an accompanying pointer
                // interaction (for example, the selected index was changed programmatically), that Material
                // is not otherwise notified and would keep showing the indicator's previous frame.
                Material.Of(context).MarkNeedsPaint();

                return new Transform(
                    alignment: Alignment.Center,
                    // Scale in the X direction only.
                    transform: Matrix4.Diagonal3Values(scale, 1.0, 1.0),
                    child: child);
            },
            // Fade should be a 100ms animation whenever the parent animation changes direction.
            child: new StatusTransitionWidgetBuilder(
                animation: Animation,
                builder: (_, _) => new SelectableAnimatedBuilder(
                    isSelected: Animation.Status.IsForwardOrCompleted(),
                    duration: TimeSpan.FromMilliseconds(100),
                    alwaysDoFullAnimation: true,
                    builder: (context, fadeAnimation) => new FadeTransition(
                        opacity: fadeAnimation,
                        child: new Ink(
                            width: Width,
                            height: Height,
                            decoration: new ShapeDecoration(
                                Shape: Shape ?? new RoundedRectangleBorder(borderRadius: BorderRadius),
                                Color: Color ?? Theme.Of(context).ColorScheme.Secondary))))));
    }
}

/// <summary>
/// Dart's private <c>_NavigationBarDestinationLayout</c>: lays out the icon and label, animating them with
/// <see cref="DestinationLayoutAnimationBuilder"/>.
/// </summary>
internal sealed class NavigationBarDestinationLayout : StatelessWidget
{
    public NavigationBarDestinationLayout(Widget icon, GlobalKey iconKey, Widget label)
    {
        Icon = icon;
        IconKey = iconKey;
        Label = label;
    }

    public Widget Icon { get; }
    public GlobalKey IconKey { get; }
    public Widget Label { get; }

    public override Widget Build(BuildContext context)
    {
        return new DestinationLayoutAnimationBuilder(builder: (_, animation) => new CustomMultiChildLayout(
            @delegate: new NavigationDestinationLayoutDelegate(animation),
            children:
            [
                new LayoutId(
                    id: NavigationDestinationLayoutDelegate.IconId,
                    // The key is used by the NavigationBarIndicatorInkWell to query the icon position.
                    child: new KeyedSubtree(key: IconKey, child: Icon)),
                new LayoutId(
                    id: NavigationDestinationLayoutDelegate.LabelId,
                    child: new FadeTransition(alwaysIncludeSemantics: true, opacity: animation, child: Label)),
            ]));
    }
}

/// <summary>
/// Dart's private <c>_DestinationLayoutAnimationBuilder</c>: determines the appropriate curve and direction of the
/// layout animation, based on <see cref="NavigationDestinationInfo.LabelBehavior"/>.
/// </summary>
internal sealed class DestinationLayoutAnimationBuilder : StatelessWidget
{
    public DestinationLayoutAnimationBuilder(Func<BuildContext, Animation<double>, Widget> builder)
    {
        Builder = builder;
    }

    public Func<BuildContext, Animation<double>, Widget> Builder { get; }

    public override Widget Build(BuildContext context)
    {
        NavigationDestinationInfo info = NavigationDestinationInfo.Of(context);
        return info.LabelBehavior switch
        {
            NavigationDestinationLabelBehavior.AlwaysShow =>
                Builder(context, AnimationConstants.KAlwaysCompleteAnimation),
            NavigationDestinationLabelBehavior.AlwaysHide =>
                Builder(context, AnimationConstants.KAlwaysDismissedAnimation),
            _ => new CurvedAnimationBuilder(
                animation: info.SelectedAnimation,
                curve: Curves.EaseInOutCubicEmphasized,
                reverseCurve: Curves.EaseInOutCubicEmphasized.Flipped,
                builder: Builder),
        };
    }
}

/// <summary>Dart's private <c>_NavigationBarDestinationSemantics</c>.</summary>
internal sealed class NavigationBarDestinationSemantics : StatelessWidget
{
    public NavigationBarDestinationSemantics(bool enabled, Widget child)
    {
        Enabled = enabled;
        Child = child;
    }

    public bool Enabled { get; }
    public Widget Child { get; }

    public override Widget Build(BuildContext context)
    {
        MaterialLocalizations localizations = MaterialLocalizations.Of(context);
        NavigationDestinationInfo destinationInfo = NavigationDestinationInfo.Of(context);
        // The StatusTransitionWidgetBuilder makes sure that the semantics update to "selected" when the
        // animation status changes.
        return new StatusTransitionWidgetBuilder(
            animation: destinationInfo.SelectedAnimation,
            builder: (_, child) => new Semantics(enabled: Enabled, button: true, child: child),
            child: Constants.KIsWeb
                ? Child
                : new Stack(
                    alignment: Alignment.Center,
                    children:
                    [
                        Child,
                        new Semantics(label: localizations.TabLabel(
                            tabIndex: destinationInfo.Index + 1,
                            tabCount: destinationInfo.TotalNumberOfDestinations)),
                    ]));
    }
}

/// <summary>
/// Dart's private <c>_NavigationBarDestinationTooltip</c>: a tooltip with the bar's default style properties.
/// </summary>
internal sealed class NavigationBarDestinationTooltip : StatelessWidget
{
    public NavigationBarDestinationTooltip(string message, Widget child)
    {
        Message = message;
        Child = child;
    }

    public string Message { get; }
    public Widget Child { get; }

    public override Widget Build(BuildContext context)
    {
        return new Tooltip(
            message: Message,
            verticalOffset: 42,
            excludeFromSemantics: true,
            preferBelow: false,
            child: Child);
    }
}

/// <summary>Dart's private <c>_NavigationDestinationLayoutDelegate</c>: shifts the icon and label vertically.</summary>
internal sealed class NavigationDestinationLayoutDelegate : MultiChildLayoutDelegate
{
    /// <summary>ID for the icon widget child.</summary>
    public const int IconId = 1;

    /// <summary>ID for the label widget child.</summary>
    public const int LabelId = 2;

    public NavigationDestinationLayoutDelegate(Animation<double> animation) : base(animation)
    {
        Animation = animation;
    }

    /// <summary>1 is fully selected (the icon and label both show), 0 has the icon centered.</summary>
    public Animation<double> Animation { get; }

    public override void PerformLayout(Size size)
    {
        static double HalfWidth(Size size) => size.Width / 2;
        static double HalfHeight(Size size) => size.Height / 2;

        Size iconSize = LayoutChild(IconId, BoxConstraints.Loose(size));
        Size labelSize = LayoutChild(LabelId, BoxConstraints.Loose(size));

        double yPositionOffset = new DoubleTween(
            // When unselected, the icon is centered vertically.
            begin: HalfHeight(iconSize),
            // When selected, the icon and label are centered vertically.
            end: HalfHeight(iconSize) + HalfHeight(labelSize)).Transform(Animation.Value);
        double iconYPosition = HalfHeight(size) - yPositionOffset;

        // Center the icon horizontally.
        PositionChild(IconId, new Offset(HalfWidth(size) - HalfWidth(iconSize), iconYPosition));

        // Center the label horizontally; it always appears directly below the icon.
        PositionChild(
            LabelId,
            new Offset(HalfWidth(size) - HalfWidth(labelSize), iconYPosition + iconSize.Height));
    }

    public override bool ShouldRelayout(MultiChildLayoutDelegate oldDelegate) =>
        !ReferenceEquals(((NavigationDestinationLayoutDelegate)oldDelegate).Animation, Animation);
}

/// <summary>
/// Dart's private <c>_StatusTransitionWidgetBuilder</c> (declared by both navigation_bar.dart and
/// navigation_drawer.dart): a <see cref="StatusTransitionWidget"/> with a builder.
/// </summary>
internal sealed class StatusTransitionWidgetBuilder : StatusTransitionWidget
{
    public StatusTransitionWidgetBuilder(
        Animation<double> animation,
        TransitionBuilder builder,
        Widget? child = null) : base(animation)
    {
        Builder = builder;
        Child = child;
    }

    /// <summary>Called every time the <see cref="AnimationStatus"/> changes.</summary>
    public TransitionBuilder Builder { get; }

    /// <summary>The child passed to the <see cref="Builder"/>.</summary>
    public Widget? Child { get; }

    public override Widget Build(BuildContext context) => Builder(context, Child);
}

/// <summary>
/// Dart's private <c>_SelectableAnimatedBuilder</c> (declared by both navigation_bar.dart and
/// navigation_drawer.dart): manages an <see cref="AnimationController"/> that goes from 0 (unselected) to 1
/// (selected) and passes it down through the builder.
/// </summary>
internal sealed class SelectableAnimatedBuilder : StatefulWidget
{
    public SelectableAnimatedBuilder(
        bool isSelected,
        Func<BuildContext, Animation<double>, Widget> builder,
        TimeSpan? duration = null,
        bool alwaysDoFullAnimation = false)
    {
        IsSelected = isSelected;
        Builder = builder;
        Duration = duration ?? TimeSpan.FromMilliseconds(200);
        AlwaysDoFullAnimation = alwaysDoFullAnimation;
    }

    /// <summary>When true the controller animates from 0 to 1, when false from 1 to 0.</summary>
    public bool IsSelected { get; }

    public TimeSpan Duration { get; }

    /// <summary>If true, the animation always goes all the way from 0 to 1 (or 1 to 0) when it changes.</summary>
    public bool AlwaysDoFullAnimation { get; }

    public Func<BuildContext, Animation<double>, Widget> Builder { get; }

    public override State CreateState() => new SelectableAnimatedBuilderState();
}

internal sealed class SelectableAnimatedBuilderState : State<SelectableAnimatedBuilder>
{
    private AnimationController _controller = null!;

    public override void InitState()
    {
        base.InitState();
        _controller = new AnimationController(vsync: this) { Duration = Widget.Duration };
        _controller.SetValue(Widget.IsSelected ? 1.0 : 0.0);
    }

    public override void DidUpdateWidget(SelectableAnimatedBuilder oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        if (oldWidget.Duration != Widget.Duration)
        {
            _controller.Duration = Widget.Duration;
        }

        if (oldWidget.IsSelected != Widget.IsSelected)
        {
            if (Widget.IsSelected)
            {
                _controller.Forward(from: Widget.AlwaysDoFullAnimation ? 0 : null);
            }
            else
            {
                _controller.Reverse(from: Widget.AlwaysDoFullAnimation ? 1 : null);
            }
        }
    }

    public override void Dispose()
    {
        _controller.Dispose();
        base.Dispose();
    }

    public override Widget Build(BuildContext context) => Widget.Builder(context, _controller);
}

/// <summary>
/// Dart's private <c>_CurvedAnimationBuilder</c>: provides the curved version of <see cref="Animation"/>, keeping
/// the curve of the direction the animation started in until it finishes.
/// </summary>
internal sealed class CurvedAnimationBuilder : StatefulWidget
{
    public CurvedAnimationBuilder(
        Animation<double> animation,
        Curve curve,
        Curve reverseCurve,
        Func<BuildContext, Animation<double>, Widget> builder)
    {
        Animation = animation;
        Curve = curve;
        ReverseCurve = reverseCurve;
        Builder = builder;
    }

    public Animation<double> Animation { get; }
    public Curve Curve { get; }
    public Curve ReverseCurve { get; }
    public Func<BuildContext, Animation<double>, Widget> Builder { get; }

    public override State CreateState() => new CurvedAnimationBuilderState();
}

internal sealed class CurvedAnimationBuilderState : State<CurvedAnimationBuilder>
{
    private AnimationStatus _animationDirection;
    private AnimationStatus? _preservedDirection;

    public override void InitState()
    {
        base.InitState();
        _animationDirection = Widget.Animation.Status;
        UpdateStatus(Widget.Animation.Status);
        Widget.Animation.AddStatusListener(UpdateStatus);
    }

    public override void Dispose()
    {
        Widget.Animation.RemoveStatusListener(UpdateStatus);
        base.Dispose();
    }

    // Keeps track of the current animation status, as well as the "preserved direction" when the animation
    // changes direction mid animation. The preserved direction is reset when the animation finishes in either
    // direction.
    private void UpdateStatus(AnimationStatus status)
    {
        if (_animationDirection != status)
        {
            SetState(() => _animationDirection = status);
        }

        switch (status)
        {
            case AnimationStatus.Forward or AnimationStatus.Reverse when _preservedDirection is not null:
                break;
            case AnimationStatus.Forward or AnimationStatus.Reverse:
                SetState(() => _preservedDirection = status);
                break;
            case AnimationStatus.Completed or AnimationStatus.Dismissed:
                SetState(() => _preservedDirection = null);
                break;
        }
    }

    public override Widget Build(BuildContext context)
    {
        bool shouldUseForwardCurve = (_preservedDirection ?? _animationDirection) != AnimationStatus.Reverse;

        Animation<double> curvedAnimation = new CurveTween(
            curve: shouldUseForwardCurve ? Widget.Curve : Widget.ReverseCurve).Animate(Widget.Animation);

        return Widget.Builder(context, curvedAnimation);
    }
}

/// <summary>
/// Dart's private <c>_defaultsFor</c>, <c>_NavigationBarDefaultsM2</c> and <c>_NavigationBarDefaultsM3</c>, and the
/// file's constants.
/// </summary>
internal static class NavigationBarDefaults
{
    public const double IndicatorHeight = 32;
    public const double IndicatorWidth = 64;
    public const double MaxLabelTextScaleFactor = 1.3;

    public static NavigationBarThemeData For(BuildContext context)
    {
        ThemeData theme = Theme.Of(context);
        return theme.UseMaterial3 ? M3(theme) : M2(theme);
    }

    // Hand coded defaults based on Material Design 2.
    private static NavigationBarThemeData M2(ThemeData theme)
    {
        ColorScheme colors = theme.ColorScheme;
        return new NavigationBarThemeData(
            Height: 80.0,
            Elevation: 0.0,
            IndicatorShape: new RoundedRectangleBorder(borderRadius: BorderRadius.Circular(16)),
            LabelBehavior: NavigationDestinationLabelBehavior.AlwaysShow,
            // With Material 2, the NavigationBar uses an overlay blend for the default color regardless of
            // light/dark mode.
            BackgroundColor: ElevationOverlay.ColorWithOverlay(colors.Surface, colors.OnSurface, 3.0),
            IconTheme: WidgetStateProperty<IconThemeData?>.All(
                new IconThemeData(Size: 24, Color: colors.OnSurface)),
            IndicatorColor: colors.Secondary.WithOpacity(0.24),
            LabelTextStyle: WidgetStateProperty<TextStyle?>.All(
                theme.TextTheme.LabelSmall.CopyWith(color: colors.OnSurface)),
            LabelPadding: EdgeInsets.Only(top: 4));
    }

    private static NavigationBarThemeData M3(ThemeData theme)
    {
        ColorScheme colors = theme.ColorScheme;
        return new NavigationBarThemeData(
            Height: 80.0,
            Elevation: 3.0,
            LabelBehavior: NavigationDestinationLabelBehavior.AlwaysShow,
            BackgroundColor: colors.SurfaceContainer,
            ShadowColor: Colors.Transparent,
            SurfaceTintColor: Colors.Transparent,
            IconTheme: WidgetStateProperty<IconThemeData?>.ResolveWith(states => new IconThemeData(
                Size: 24.0,
                Color: states.Contains(WidgetState.Disabled)
                    ? colors.OnSurfaceVariant.WithOpacity(0.38)
                    : states.Contains(WidgetState.Selected)
                        ? colors.OnSecondaryContainer
                        : colors.OnSurfaceVariant)),
            IndicatorColor: colors.SecondaryContainer,
            IndicatorShape: new StadiumBorder(),
            LabelTextStyle: WidgetStateProperty<TextStyle?>.ResolveWith(states => theme.TextTheme.LabelMedium.Apply(
                color: states.Contains(WidgetState.Disabled)
                    ? colors.OnSurfaceVariant.WithOpacity(0.38)
                    : states.Contains(WidgetState.Selected)
                        ? colors.OnSurface
                        : colors.OnSurfaceVariant)),
            LabelPadding: EdgeInsets.Only(top: 4));
    }
}
