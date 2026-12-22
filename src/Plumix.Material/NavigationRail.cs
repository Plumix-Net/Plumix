using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/navigation_rail.dart

/// <summary>
/// A Material Design widget that is meant to be displayed at the left or right of an app to navigate between a
/// small number of views, typically between three and five.
/// </summary>
public sealed class NavigationRail : StatefulWidget
{
    public NavigationRail(
        IReadOnlyList<NavigationRailDestination> destinations,
        int? selectedIndex,
        Color? backgroundColor = null,
        bool extended = false,
        Widget? leading = null,
        Widget? trailing = null,
        Action<int>? onDestinationSelected = null,
        double? elevation = null,
        double? groupAlignment = null,
        NavigationRailLabelType? labelType = null,
        TextStyle? unselectedLabelTextStyle = null,
        TextStyle? selectedLabelTextStyle = null,
        IconThemeData? unselectedIconTheme = null,
        IconThemeData? selectedIconTheme = null,
        double? minWidth = null,
        double? minExtendedWidth = null,
        bool? useIndicator = null,
        Color? indicatorColor = null,
        ShapeBorder? indicatorShape = null,
        bool leadingAtTop = true,
        bool trailingAtBottom = false,
        bool scrollable = false,
        MainAxisAlignment? mainAxisAlignment = null,
        Key? key = null) : base(key)
    {
        ArgumentNullException.ThrowIfNull(destinations);
        DebugAssertions.Assert(selectedIndex is null || (0 <= selectedIndex && selectedIndex < destinations.Count));
        DebugAssertions.Assert(elevation is null || elevation > 0);
        DebugAssertions.Assert(minWidth is null || minWidth > 0);
        DebugAssertions.Assert(minExtendedWidth is null || minExtendedWidth > 0);
        DebugAssertions.Assert(minWidth is null || minExtendedWidth is null || minExtendedWidth >= minWidth);
        DebugAssertions.Assert(!extended || labelType is null or NavigationRailLabelType.None);
        Destinations = destinations;
        SelectedIndex = selectedIndex;
        BackgroundColor = backgroundColor;
        Extended = extended;
        Leading = leading;
        Trailing = trailing;
        OnDestinationSelected = onDestinationSelected;
        Elevation = elevation;
        GroupAlignment = groupAlignment;
        LabelType = labelType;
        UnselectedLabelTextStyle = unselectedLabelTextStyle;
        SelectedLabelTextStyle = selectedLabelTextStyle;
        UnselectedIconTheme = unselectedIconTheme;
        SelectedIconTheme = selectedIconTheme;
        MinWidth = minWidth;
        MinExtendedWidth = minExtendedWidth;
        UseIndicator = useIndicator;
        IndicatorColor = indicatorColor;
        IndicatorShape = indicatorShape;
        LeadingAtTop = leadingAtTop;
        TrailingAtBottom = trailingAtBottom;
        Scrollable = scrollable;
        MainAxisAlignment = mainAxisAlignment;
    }

    public Color? BackgroundColor { get; }
    public bool Extended { get; }
    public Widget? Leading { get; }
    public Widget? Trailing { get; }
    public IReadOnlyList<NavigationRailDestination> Destinations { get; }
    public int? SelectedIndex { get; }
    public Action<int>? OnDestinationSelected { get; }
    public double? Elevation { get; }
    public double? GroupAlignment { get; }
    public NavigationRailLabelType? LabelType { get; }
    public TextStyle? UnselectedLabelTextStyle { get; }
    public TextStyle? SelectedLabelTextStyle { get; }
    public IconThemeData? UnselectedIconTheme { get; }
    public IconThemeData? SelectedIconTheme { get; }
    public double? MinWidth { get; }
    public double? MinExtendedWidth { get; }
    public bool? UseIndicator { get; }
    public Color? IndicatorColor { get; }
    public ShapeBorder? IndicatorShape { get; }
    public bool LeadingAtTop { get; }
    public bool TrailingAtBottom { get; }
    public bool Scrollable { get; }
    public MainAxisAlignment? MainAxisAlignment { get; }

    /// <summary>
    /// Returns the animation that controls the <see cref="Extended"/> state: 0 when the rail is collapsed, 1 when
    /// it is extended. Used by the <see cref="Leading"/> and <see cref="Trailing"/> widgets.
    /// </summary>
    public static Animation<double> ExtendedAnimation(BuildContext context) =>
        context.DependOnInheritedWidgetOfExactType<ExtendedNavigationRailAnimation>()!.Animation;

    public override State CreateState() => new NavigationRailState();
}

internal sealed class NavigationRailState : State<NavigationRail>
{
    private List<AnimationController> _destinationControllers = null!;
    private List<Animation<double>> _destinationAnimations = null!;
    private AnimationController _extendedController = null!;
    private CurvedAnimation _extendedAnimation = null!;

    public override void InitState()
    {
        base.InitState();
        InitControllers();
    }

    public override void Dispose()
    {
        DisposeControllers();
        base.Dispose();
    }

    public override void DidUpdateWidget(NavigationRail oldWidget)
    {
        base.DidUpdateWidget(oldWidget);

        if (Widget.Extended != oldWidget.Extended)
        {
            if (Widget.Extended)
            {
                _extendedController.Forward();
            }
            else
            {
                _extendedController.Reverse();
            }
        }

        // No animated segue if the length of the items list changes.
        if (Widget.Destinations.Count != oldWidget.Destinations.Count)
        {
            ResetState();
            return;
        }

        if (Widget.SelectedIndex != oldWidget.SelectedIndex)
        {
            if (oldWidget.SelectedIndex is { } oldIndex)
            {
                _destinationControllers[oldIndex].Reverse();
            }

            if (Widget.SelectedIndex is { } index)
            {
                _destinationControllers[index].Forward();
            }
        }
    }

    public override Widget Build(BuildContext context)
    {
        ThemeData theme = Theme.Of(context);
        NavigationRailThemeData navigationRailTheme = NavigationRailTheme.Of(context);
        NavigationRailThemeData defaults = theme.UseMaterial3
            ? NavigationRailDefaults.M3(theme)
            : NavigationRailDefaults.M2(theme);
        MaterialLocalizations localizations = MaterialLocalizations.Of(context);

        Color backgroundColor =
            Widget.BackgroundColor ?? navigationRailTheme.BackgroundColor ?? defaults.BackgroundColor!;
        double elevation = Widget.Elevation ?? navigationRailTheme.Elevation ?? defaults.Elevation!.Value;
        double minWidth = Widget.MinWidth ?? navigationRailTheme.MinWidth ?? defaults.MinWidth!.Value;
        double minExtendedWidth = Widget.MinExtendedWidth
                                  ?? navigationRailTheme.MinExtendedWidth
                                  ?? defaults.MinExtendedWidth!.Value;
        TextStyle unselectedLabelTextStyle = Widget.UnselectedLabelTextStyle
                                             ?? navigationRailTheme.UnselectedLabelTextStyle
                                             ?? defaults.UnselectedLabelTextStyle!;
        TextStyle selectedLabelTextStyle = Widget.SelectedLabelTextStyle
                                           ?? navigationRailTheme.SelectedLabelTextStyle
                                           ?? defaults.SelectedLabelTextStyle!;
        IconThemeData unselectedIconTheme = Widget.UnselectedIconTheme
                                            ?? navigationRailTheme.UnselectedIconTheme
                                            ?? defaults.UnselectedIconTheme!;
        IconThemeData selectedIconTheme = Widget.SelectedIconTheme
                                          ?? navigationRailTheme.SelectedIconTheme
                                          ?? defaults.SelectedIconTheme!;
        double groupAlignment =
            Widget.GroupAlignment ?? navigationRailTheme.GroupAlignment ?? defaults.GroupAlignment!.Value;
        NavigationRailLabelType labelType =
            Widget.LabelType ?? navigationRailTheme.LabelType ?? defaults.LabelType!.Value;
        bool useIndicator = Widget.UseIndicator ?? navigationRailTheme.UseIndicator ?? defaults.UseIndicator!.Value;
        Color? indicatorColor =
            Widget.IndicatorColor ?? navigationRailTheme.IndicatorColor ?? defaults.IndicatorColor;
        ShapeBorder? indicatorShape =
            Widget.IndicatorShape ?? navigationRailTheme.IndicatorShape ?? defaults.IndicatorShape;

        // For backwards compatibility, in M2 the opacity of the unselected icons needs to be set to the default
        // if it isn't in the given theme. This can be removed when Material 3 is the default.
        IconThemeData effectiveUnselectedIconTheme = theme.UseMaterial3
            ? unselectedIconTheme
            : unselectedIconTheme.CopyWith(
                opacity: unselectedIconTheme.Opacity ?? defaults.UnselectedIconTheme!.Opacity);

        bool isRtlDirection = Directionality.Of(context) == TextDirection.Rtl;

        var destinations = new List<Widget>(Widget.Destinations.Count);
        for (int i = 0; i < Widget.Destinations.Count; i += 1)
        {
            int index = i;
            NavigationRailDestination destination = Widget.Destinations[index];
            bool selected = Widget.SelectedIndex == index;
            destinations.Add(new RailDestination(
                minWidth: minWidth,
                minExtendedWidth: minExtendedWidth,
                extendedTransitionAnimation: _extendedAnimation,
                selected: selected,
                icon: selected ? destination.SelectedIcon : destination.Icon,
                label: destination.Label,
                destinationAnimation: _destinationAnimations[index],
                labelType: labelType,
                iconTheme: selected ? selectedIconTheme : effectiveUnselectedIconTheme,
                labelTextStyle: selected ? selectedLabelTextStyle : unselectedLabelTextStyle,
                padding: destination.Padding,
                useIndicator: useIndicator,
                indicatorColor: useIndicator ? indicatorColor : null,
                indicatorShape: useIndicator ? indicatorShape : null,
                onTap: () => Widget.OnDestinationSelected?.Invoke(index),
                indexLabel: localizations.TabLabel(
                    tabIndex: index + 1,
                    tabCount: Widget.Destinations.Count),
                disabled: destination.Disabled));
        }

        Widget mainGroup = new Column(
            mainAxisSize: Widget.MainAxisAlignment is not null ? MainAxisSize.Max : MainAxisSize.Min,
            mainAxisAlignment: Widget.MainAxisAlignment ?? MainAxisAlignment.Start,
            children:
            [
                .. !Widget.LeadingAtTop && Widget.Leading is not null
                    ? (Widget[])[Widget.Leading, NavigationRailDefaults.VerticalSpacer]
                    : [],
                new Semantics(
                    role: SemanticsRole.TabBar,
                    explicitChildNodes: true,
                    container: true,
                    child: new Column(mainAxisSize: MainAxisSize.Min, children: destinations)),
                .. !Widget.TrailingAtBottom && Widget.Trailing is not null ? (Widget[])[Widget.Trailing] : [],
            ]);

        if (Widget.Scrollable)
        {
            mainGroup = new SingleChildScrollView(child: mainGroup);
        }

        return new Semantics(
            container: true,
            child: new ExtendedNavigationRailAnimation(
                animation: _extendedAnimation,
                child: new Semantics(
                    explicitChildNodes: true,
                    child: new Material(
                        elevation: elevation,
                        color: backgroundColor,
                        child: new SafeArea(
                            right: isRtlDirection,
                            left: !isRtlDirection,
                            child: new Column(children:
                            [
                                NavigationRailDefaults.VerticalSpacer,
                                .. Widget.LeadingAtTop && Widget.Leading is not null
                                    ? (Widget[])[Widget.Leading, NavigationRailDefaults.VerticalSpacer]
                                    : [],
                                new Flexible(child: new Align(
                                    alignment: new Alignment(0, groupAlignment),
                                    child: mainGroup)),
                                .. Widget.TrailingAtBottom && Widget.Trailing is not null
                                    ? (Widget[])[Widget.Trailing]
                                    : [],
                            ]))))));
    }

    private void DisposeControllers()
    {
        foreach (AnimationController controller in _destinationControllers)
        {
            controller.Dispose();
        }

        _extendedController.Dispose();
        _extendedAnimation.Dispose();
    }

    private void InitControllers()
    {
        _destinationControllers = new List<AnimationController>(Widget.Destinations.Count);
        for (int index = 0; index < Widget.Destinations.Count; index += 1)
        {
            var controller = new AnimationController(
                duration: MaterialConstants.ThemeAnimationDuration,
                vsync: this);
            controller.AddListener(Rebuild);
            _destinationControllers.Add(controller);
        }

        _destinationAnimations = _destinationControllers.Select(controller => controller.View).ToList();
        if (Widget.SelectedIndex is { } selectedIndex)
        {
            _destinationControllers[selectedIndex].SetValue(1.0);
        }

        _extendedController = new AnimationController(
            duration: MaterialConstants.ThemeAnimationDuration,
            vsync: this,
            value: Widget.Extended ? 1.0 : 0.0);
        _extendedAnimation = new CurvedAnimation(parent: _extendedController, curve: Curves.EaseInOut);
        _extendedController.AddListener(Rebuild);
    }

    private void ResetState()
    {
        DisposeControllers();
        InitControllers();
    }

    private void Rebuild()
    {
        SetState(() =>
        {
            // Rebuilding when any of the controllers tick, i.e. when the items are animating.
        });
    }
}

/// <summary>Dart's private <c>_RailDestination</c>.</summary>
internal sealed class RailDestination : StatefulWidget
{
    public RailDestination(
        double minWidth,
        double minExtendedWidth,
        Widget icon,
        Widget label,
        Animation<double> destinationAnimation,
        Animation<double> extendedTransitionAnimation,
        NavigationRailLabelType labelType,
        bool selected,
        IconThemeData iconTheme,
        TextStyle labelTextStyle,
        Action onTap,
        string indexLabel,
        bool useIndicator,
        EdgeInsetsGeometry? padding = null,
        Color? indicatorColor = null,
        ShapeBorder? indicatorShape = null,
        bool disabled = false)
    {
        MinWidth = minWidth;
        MinExtendedWidth = minExtendedWidth;
        Icon = icon;
        Label = label;
        DestinationAnimation = destinationAnimation;
        ExtendedTransitionAnimation = extendedTransitionAnimation;
        LabelType = labelType;
        Selected = selected;
        IconTheme = iconTheme;
        LabelTextStyle = labelTextStyle;
        OnTap = onTap;
        IndexLabel = indexLabel;
        UseIndicator = useIndicator;
        Padding = padding;
        IndicatorColor = indicatorColor;
        IndicatorShape = indicatorShape;
        Disabled = disabled;
    }

    public double MinWidth { get; }
    public double MinExtendedWidth { get; }
    public Widget Icon { get; }
    public Widget Label { get; }
    public Animation<double> DestinationAnimation { get; }
    public NavigationRailLabelType LabelType { get; }
    public bool Selected { get; }
    public Animation<double> ExtendedTransitionAnimation { get; }
    public IconThemeData IconTheme { get; }
    public TextStyle LabelTextStyle { get; }
    public Action OnTap { get; }
    public string IndexLabel { get; }
    public EdgeInsetsGeometry? Padding { get; }
    public bool UseIndicator { get; }
    public Color? IndicatorColor { get; }
    public ShapeBorder? IndicatorShape { get; }
    public bool Disabled { get; }

    public override State CreateState() => new RailDestinationState();
}

internal sealed class RailDestinationState : State<RailDestination>
{
    private CurvedAnimation _positionAnimation = null!;

    public override void InitState()
    {
        base.InitState();
        SetPositionAnimation();
    }

    public override void DidUpdateWidget(RailDestination oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        if (!ReferenceEquals(Widget.DestinationAnimation, oldWidget.DestinationAnimation))
        {
            _positionAnimation.Dispose();
            SetPositionAnimation();
        }
    }

    private void SetPositionAnimation()
    {
        _positionAnimation = new CurvedAnimation(
            parent: new ReverseAnimation(Widget.DestinationAnimation),
            curve: Curves.EaseInOut,
            reverseCurve: Curves.EaseInOut.Flipped);
    }

    public override void Dispose()
    {
        _positionAnimation.Dispose();
        base.Dispose();
    }

    public override Widget Build(BuildContext context)
    {
        DebugAssertions.Assert(
            Widget.UseIndicator || Widget.IndicatorColor is null,
            "[NavigationRail.indicatorColor] does not have an effect when [NavigationRail.useIndicator] is false");

        ThemeData theme = Theme.Of(context);
        TextDirection textDirection = Directionality.Of(context);
        bool material3 = theme.UseMaterial3;
        EdgeInsets destinationPadding = (Widget.Padding ?? EdgeInsets.Zero).Resolve(textDirection);
        Offset indicatorOffset;
        bool applyXOffset = false;

        Widget themedIcon = new IconTheme(
            data: Widget.Disabled
                ? Widget.IconTheme.CopyWith(color: theme.ColorScheme.OnSurface.WithOpacity(0.38))
                : Widget.IconTheme,
            child: Widget.Icon);
        Widget styledLabel = new DefaultTextStyle(
            style: Widget.Disabled
                ? Widget.LabelTextStyle.CopyWith(color: theme.ColorScheme.OnSurface.WithOpacity(0.38))
                : Widget.LabelTextStyle,
            child: Widget.Label);

        Widget content;

        // The indicator height is fixed and equal to IndicatorHeight. When the icon height is larger than the
        // indicator height the indicator vertical offset is used to vertically center the indicator.
        bool isLargeIconSize = Widget.IconTheme.Size > NavigationRailDefaults.IndicatorHeight;
        double indicatorVerticalOffset = isLargeIconSize
            ? (Widget.IconTheme.Size!.Value - NavigationRailDefaults.IndicatorHeight) / 2
            : 0;

        switch (Widget.LabelType)
        {
            case NavigationRailLabelType.None:
            {
                // Split the destination spacing across the top and bottom to keep the icon centered.
                Widget[] spacing = material3
                    ? [new SizedBox(height: NavigationRailDefaults.VerticalDestinationSpacingM3 / 2)]
                    : [];
                indicatorOffset = new Offset(
                    (Widget.MinWidth / 2) + destinationPadding.Left,
                    (NavigationRailDefaults.VerticalDestinationSpacingM3 / 2)
                    + destinationPadding.Top
                    + indicatorVerticalOffset);
                Widget iconPart = new Column(children:
                [
                    .. spacing,
                    new SizedBox(
                        width: Widget.MinWidth,
                        height: material3 ? null : Widget.MinWidth,
                        child: new Center(child: new AddIndicator(
                            addIndicator: Widget.UseIndicator,
                            indicatorColor: Widget.IndicatorColor,
                            indicatorShape: Widget.IndicatorShape,
                            isCircular: !material3,
                            indicatorAnimation: Widget.DestinationAnimation,
                            child: themedIcon))),
                    .. spacing,
                ]);
                if (Widget.ExtendedTransitionAnimation.Value == 0)
                {
                    content = new Padding(
                        Widget.Padding ?? EdgeInsets.Zero,
                        child: new Stack(children:
                        [
                            iconPart,
                            // For semantics when label is not showing,
                            SizedBox.Shrink(child: Visibility.Maintain(visible: false, child: Widget.Label)),
                        ]));
                }
                else
                {
                    Animation<double> labelFadeAnimation = Widget.ExtendedTransitionAnimation.Drive(
                        new CurveTween(curve: new Interval(0.0, 0.25)));
                    applyXOffset = true;
                    content = new Padding(
                        Widget.Padding ?? EdgeInsets.Zero,
                        child: new ConstrainedBox(
                            constraints: new BoxConstraints(MinWidth: SizeTween.LerpDouble(
                                Widget.MinWidth,
                                Widget.MinExtendedWidth,
                                Widget.ExtendedTransitionAnimation.Value)),
                            child: new ClipRect(child: new Row(
                                mainAxisSize: MainAxisSize.Min,
                                children:
                                [
                                    iconPart,
                                    new Flexible(child: new Align(
                                        heightFactor: 1.0,
                                        widthFactor: Widget.ExtendedTransitionAnimation.Value,
                                        alignment: AlignmentDirectional.CenterStart,
                                        child: new FadeTransition(
                                            alwaysIncludeSemantics: true,
                                            opacity: labelFadeAnimation,
                                            child: styledLabel))),
                                    new SizedBox(width: NavigationRailDefaults.HorizontalDestinationPadding
                                                        * Widget.ExtendedTransitionAnimation.Value),
                                ]))));
                }

                break;
            }

            case NavigationRailLabelType.Selected:
            {
                double appearingAnimationValue = 1 - _positionAnimation.Value;
                double verticalPadding = SizeTween.LerpDouble(
                    NavigationRailDefaults.VerticalDestinationPaddingNoLabel,
                    NavigationRailDefaults.VerticalDestinationPaddingWithLabel,
                    appearingAnimationValue);
                var interval = Widget.Selected ? new Interval(0.25, 0.75) : new Interval(0.75, 1.0);
                Animation<double> labelFadeAnimation = Widget.DestinationAnimation.Drive(
                    new CurveTween(curve: interval));
                double minHeight = material3 ? 0 : Widget.MinWidth;
                Widget topSpacing = new SizedBox(height: material3 ? 0 : verticalPadding);
                Widget labelSpacing = new SizedBox(height: material3
                    ? SizeTween.LerpDouble(
                        0,
                        NavigationRailDefaults.VerticalIconLabelSpacingM3,
                        appearingAnimationValue)
                    : 0);
                Widget bottomSpacing = new SizedBox(
                    height: material3 ? NavigationRailDefaults.VerticalDestinationSpacingM3 : verticalPadding);
                indicatorOffset = LabelIndicatorOffset(destinationPadding, indicatorVerticalOffset);
                content = new ConstrainedBox(
                    constraints: new BoxConstraints(MinWidth: Widget.MinWidth, MinHeight: minHeight),
                    child: new Padding(
                        Widget.Padding
                        ?? EdgeInsets.Symmetric(horizontal: NavigationRailDefaults.HorizontalDestinationPadding),
                        child: new ClipRect(child: new Column(
                            mainAxisSize: MainAxisSize.Min,
                            mainAxisAlignment: MainAxisAlignment.Center,
                            children:
                            [
                                topSpacing,
                                new AddIndicator(
                                    addIndicator: Widget.UseIndicator,
                                    indicatorColor: Widget.IndicatorColor,
                                    indicatorShape: Widget.IndicatorShape,
                                    isCircular: false,
                                    indicatorAnimation: Widget.DestinationAnimation,
                                    child: themedIcon),
                                labelSpacing,
                                new Align(
                                    alignment: Alignment.TopCenter,
                                    heightFactor: appearingAnimationValue,
                                    widthFactor: 1.0,
                                    child: new FadeTransition(
                                        alwaysIncludeSemantics: true,
                                        opacity: labelFadeAnimation,
                                        child: styledLabel)),
                                bottomSpacing,
                            ]))));
                break;
            }

            default:
            {
                double minHeight = material3 ? 0 : Widget.MinWidth;
                Widget topSpacing = new SizedBox(
                    height: material3 ? 0 : NavigationRailDefaults.VerticalDestinationPaddingWithLabel);
                Widget labelSpacing = new SizedBox(
                    height: material3 ? NavigationRailDefaults.VerticalIconLabelSpacingM3 : 0);
                Widget bottomSpacing = new SizedBox(height: material3
                    ? NavigationRailDefaults.VerticalDestinationSpacingM3
                    : NavigationRailDefaults.VerticalDestinationPaddingWithLabel);
                indicatorOffset = LabelIndicatorOffset(destinationPadding, indicatorVerticalOffset);
                content = new ConstrainedBox(
                    constraints: new BoxConstraints(MinWidth: Widget.MinWidth, MinHeight: minHeight),
                    child: new Padding(
                        Widget.Padding
                        ?? EdgeInsets.Symmetric(horizontal: NavigationRailDefaults.HorizontalDestinationPadding),
                        child: new Column(children:
                        [
                            topSpacing,
                            new AddIndicator(
                                addIndicator: Widget.UseIndicator,
                                indicatorColor: Widget.IndicatorColor,
                                indicatorShape: Widget.IndicatorShape,
                                isCircular: false,
                                indicatorAnimation: Widget.DestinationAnimation,
                                child: themedIcon),
                            labelSpacing,
                            styledLabel,
                            bottomSpacing,
                        ])));
                break;
            }
        }

        ColorScheme colors = theme.ColorScheme;
        bool primaryColorAlphaModified = colors.Primary.Alpha < 255.0;
        Color effectiveSplashColor = primaryColorAlphaModified ? colors.Primary : colors.Primary.WithOpacity(0.12);
        Color effectiveHoverColor = primaryColorAlphaModified ? colors.Primary : colors.Primary.WithOpacity(0.04);
        return new MergeSemantics(child: new Semantics(
            role: SemanticsRole.Tab,
            selected: Widget.Selected,
            enabled: Widget.Disabled ? false : null,
            child: new Stack(children:
            [
                new Material(
                    type: MaterialType.Transparency,
                    child: new NavigationRailIndicatorInkWell(
                        onTap: Widget.Disabled ? null : Widget.OnTap,
                        borderRadius: BorderRadius.Circular(Widget.MinWidth / 2.0),
                        customBorder: Widget.IndicatorShape,
                        splashColor: effectiveSplashColor,
                        hoverColor: effectiveHoverColor,
                        useMaterial3: material3,
                        indicatorOffset: indicatorOffset,
                        applyXOffset: applyXOffset,
                        textDirection: textDirection,
                        child: content)),
                .. Constants.KIsWeb ? (Widget[])[] : [new Semantics(label: Widget.IndexLabel)],
            ])));
    }

    // The offset Dart computes, identically, in the `selected` and `all` branches.
    private Offset LabelIndicatorOffset(EdgeInsets destinationPadding, double indicatorVerticalOffset)
    {
        double indicatorHorizontalPadding = (destinationPadding.Left / 2) - (destinationPadding.Right / 2);
        double indicatorVerticalPadding = destinationPadding.Top;
        double dx = Widget.MinWidth < NavigationRailDefaults.MinWidthM2
            ? (Widget.MinWidth / 2) + NavigationRailDefaults.HorizontalDestinationSpacingM3
            : (Widget.MinWidth / 2) + indicatorHorizontalPadding;
        return new Offset(dx, indicatorVerticalPadding + indicatorVerticalOffset);
    }
}

/// <summary>Dart's private <c>_IndicatorInkWell</c> of navigation_rail.dart.</summary>
internal sealed class NavigationRailIndicatorInkWell : InkResponse
{
    public NavigationRailIndicatorInkWell(
        bool useMaterial3,
        Offset indicatorOffset,
        bool applyXOffset,
        TextDirection textDirection,
        Widget? child = null,
        Action? onTap = null,
        ShapeBorder? customBorder = null,
        BorderRadius? borderRadius = null,
        Color? splashColor = null,
        Color? hoverColor = null)
        : base(
            child: child,
            onTap: onTap,
            splashColor: splashColor,
            hoverColor: hoverColor,
            containedInkWell: true,
            highlightShape: BoxShape.Rectangle,
            borderRadius: useMaterial3 ? null : borderRadius,
            customBorder: useMaterial3 ? customBorder : null)
    {
        UseMaterial3 = useMaterial3;
        IndicatorOffset = indicatorOffset;
        ApplyXOffset = applyXOffset;
        TextDirection = textDirection;
    }

    public bool UseMaterial3 { get; }

    /// <summary>The offset used to position the ink highlight.</summary>
    public Offset IndicatorOffset { get; }

    /// <summary>
    /// Whether the ink highlight uses the horizontal offset of <see cref="IndicatorOffset"/>; otherwise it is
    /// centered horizontally.
    /// </summary>
    public bool ApplyXOffset { get; }

    /// <summary>The text direction used to adjust the indicator horizontal offset.</summary>
    public TextDirection TextDirection { get; }

    public override RectCallback? GetRectCallback(RenderBox referenceBox)
    {
        if (!UseMaterial3)
        {
            return null;
        }

        double boxWidth = referenceBox.Size.Width;
        double indicatorHorizontalCenter = ApplyXOffset ? IndicatorOffset.Dx : boxWidth / 2;
        if (TextDirection == TextDirection.Rtl)
        {
            indicatorHorizontalCenter = boxWidth - indicatorHorizontalCenter;
        }

        return () => Rect.FromLTWH(
            indicatorHorizontalCenter - (NavigationRailDefaults.CircularIndicatorDiameter / 2),
            IndicatorOffset.Dy,
            NavigationRailDefaults.CircularIndicatorDiameter,
            NavigationRailDefaults.IndicatorHeight);
    }
}

/// <summary>
/// Dart's private <c>_AddIndicator</c>: when <see cref="ShouldAddIndicator"/> is true, puts a
/// <see cref="NavigationIndicator"/> behind the child.
/// </summary>
internal sealed class AddIndicator : StatelessWidget
{
    public AddIndicator(
        bool addIndicator,
        bool isCircular,
        Color? indicatorColor,
        ShapeBorder? indicatorShape,
        Animation<double> indicatorAnimation,
        Widget child)
    {
        ShouldAddIndicator = addIndicator;
        IsCircular = isCircular;
        IndicatorColor = indicatorColor;
        IndicatorShape = indicatorShape;
        IndicatorAnimation = indicatorAnimation;
        Child = child;
    }

    public bool ShouldAddIndicator { get; }
    public bool IsCircular { get; }
    public Color? IndicatorColor { get; }
    public ShapeBorder? IndicatorShape { get; }
    public Animation<double> IndicatorAnimation { get; }
    public Widget Child { get; }

    public override Widget Build(BuildContext context)
    {
        if (!ShouldAddIndicator)
        {
            return Child;
        }

        Widget indicator = IsCircular
            ? new NavigationIndicator(
                animation: IndicatorAnimation,
                height: NavigationRailDefaults.CircularIndicatorDiameter,
                width: NavigationRailDefaults.CircularIndicatorDiameter,
                borderRadius: BorderRadius.Circular(NavigationRailDefaults.CircularIndicatorDiameter / 2),
                color: IndicatorColor)
            : new NavigationIndicator(
                animation: IndicatorAnimation,
                width: NavigationRailDefaults.CircularIndicatorDiameter,
                shape: IndicatorShape,
                color: IndicatorColor);

        return new Stack(alignment: Alignment.Center, children: [indicator, Child]);
    }
}

/// <summary>Defines the behavior of the labels of a <see cref="NavigationRail"/>.</summary>
public enum NavigationRailLabelType
{
    None,
    Selected,
    All,
}

/// <summary>Defines a <see cref="NavigationRail"/> button that represents one "destination" view.</summary>
public sealed class NavigationRailDestination
{
    public NavigationRailDestination(
        Widget icon,
        Widget label,
        Widget? selectedIcon = null,
        Color? indicatorColor = null,
        ShapeBorder? indicatorShape = null,
        EdgeInsetsGeometry? padding = null,
        bool disabled = false)
    {
        Icon = icon ?? throw new ArgumentNullException(nameof(icon));
        SelectedIcon = selectedIcon ?? icon;
        IndicatorColor = indicatorColor;
        IndicatorShape = indicatorShape;
        Label = label ?? throw new ArgumentNullException(nameof(label));
        Padding = padding;
        Disabled = disabled;
    }

    public Widget Icon { get; }
    public Widget SelectedIcon { get; }
    public Color? IndicatorColor { get; }
    public ShapeBorder? IndicatorShape { get; }
    public Widget Label { get; }
    public EdgeInsetsGeometry? Padding { get; }
    public bool Disabled { get; }
}

/// <summary>Dart's private <c>_ExtendedNavigationRailAnimation</c>.</summary>
internal sealed class ExtendedNavigationRailAnimation : InheritedWidget
{
    public ExtendedNavigationRailAnimation(Animation<double> animation, Widget child) : base(child)
    {
        Animation = animation;
    }

    public Animation<double> Animation { get; }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget) =>
        !ReferenceEquals(Animation, ((ExtendedNavigationRailAnimation)oldWidget).Animation);
}

/// <summary>The file's constants, <c>_NavigationRailDefaultsM2</c> and <c>_NavigationRailDefaultsM3</c>.</summary>
internal static class NavigationRailDefaults
{
    public const double CircularIndicatorDiameter = 56;
    public const double IndicatorHeight = 32;
    public const double MinWidthM2 = 72.0;

    // There don't appear to be tokens for these values, but they are shown in the spec.
    public const double HorizontalDestinationPadding = 8.0;
    public const double VerticalDestinationPaddingNoLabel = 24.0;
    public const double VerticalDestinationPaddingWithLabel = 16.0;
    public const double VerticalIconLabelSpacingM3 = 4.0;
    public const double VerticalDestinationSpacingM3 = 12.0;
    public const double HorizontalDestinationSpacingM3 = 12.0;

    public static readonly Widget VerticalSpacer = new SizedBox(height: 8.0);

    // Hand coded defaults based on Material Design 2.
    public static NavigationRailThemeData M2(ThemeData theme)
    {
        ColorScheme colors = theme.ColorScheme;
        TextStyle bodyLarge = theme.TextTheme.BodyLarge;
        return new NavigationRailThemeData(
            Elevation: 0,
            GroupAlignment: -1,
            LabelType: NavigationRailLabelType.None,
            UseIndicator: false,
            MinWidth: MinWidthM2,
            MinExtendedWidth: 256,
            BackgroundColor: colors.Surface,
            UnselectedLabelTextStyle: bodyLarge.CopyWith(color: colors.OnSurface.WithOpacity(0.64)),
            SelectedLabelTextStyle: bodyLarge.CopyWith(color: colors.Primary),
            UnselectedIconTheme: new IconThemeData(Size: 24.0, Color: colors.OnSurface, Opacity: 0.64),
            SelectedIconTheme: new IconThemeData(Size: 24.0, Color: colors.Primary, Opacity: 1.0));
    }

    public static NavigationRailThemeData M3(ThemeData theme)
    {
        ColorScheme colors = theme.ColorScheme;
        TextStyle labelMedium = theme.TextTheme.LabelMedium;
        return new NavigationRailThemeData(
            Elevation: 0.0,
            GroupAlignment: -1,
            LabelType: NavigationRailLabelType.None,
            UseIndicator: true,
            MinWidth: 80.0,
            MinExtendedWidth: 256,
            BackgroundColor: colors.Surface,
            UnselectedLabelTextStyle: labelMedium.CopyWith(color: colors.OnSurface),
            SelectedLabelTextStyle: labelMedium.CopyWith(color: colors.OnSurface),
            UnselectedIconTheme: new IconThemeData(Size: 24.0, Color: colors.OnSurfaceVariant),
            SelectedIconTheme: new IconThemeData(Size: 24.0, Color: colors.OnSecondaryContainer),
            IndicatorColor: colors.SecondaryContainer,
            IndicatorShape: new StadiumBorder());
    }
}
