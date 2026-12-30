using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/menu_anchor.dart.

public delegate Widget MenuAnchorChildBuilder(BuildContext context, MenuController controller, Widget? child);

/// <summary>Shared metrics, durations and curves for the Material menu family.</summary>
internal static class MenuConstants
{
    public const double DefaultSubmenuIconSize = 24.0;
    public const double LabelItemDefaultSpacing = 12.0;
    public const double LabelItemMinSpacing = 4.0;
    public const double MenuVerticalMinPadding = 8.0;
    public const double MenuViewPadding = 8.0;
    public const double TopLevelMenuHorizontalMinPadding = 4.0;

    public static readonly TimeSpan OpeningDuration = TimeSpan.FromMilliseconds(500);
    public static readonly TimeSpan ClosingDuration = TimeSpan.FromMilliseconds(150);

    /// <summary>Flutter's `kThemeChangeDuration`, used by the menu button defaults.</summary>
    public static readonly TimeSpan ThemeChangeDuration = TimeSpan.FromMilliseconds(200);

    public const double ItemRelativeFadeInDuration = 1.0 / 2.0;
    public const double ItemRelativeFadeOutDuration = 1.0 / 3.0;
    public const double ItemRelativeFadeOutDelay = 1.0 / 3.0;

    public static Curve PanelHeightForwardCurve { get; } = new Cubic(0.3, 0.0, 0.0, 1.0);

    public static Curve PanelHeightReverseCurve { get; } =
        new MenuTweenCurve(0.35, 1.0, curve: new FlippedCurve(Easing.EmphasizedAccelerate));

    public static Curve PanelOpacityForwardCurve { get; } = new Interval(0.0, 50.0 / 500.0);

    public static Curve PanelOpacityReverseCurve { get; } =
        new FlippedCurve(new Interval(100.0 / 150.0, 150.0 / 150.0));

    /// <summary>
    /// The staggered fade curves for menu item <paramref name="index"/> of <paramref name="itemCount"/>.
    /// </summary>
    public static (Curve Forward, Curve Reverse) ItemFadeCurves(int index, int itemCount)
    {
        const double forwardFinalItemOffset = 1.0 - ItemRelativeFadeInDuration;
        const double reverseFinalItemOffset =
            1.0 - ItemRelativeFadeOutDuration - ItemRelativeFadeOutDelay;
        double itemFadeInGap = itemCount > 1 ? forwardFinalItemOffset / (itemCount - 1) : 0.0;
        double itemFadeOutGap = itemCount > 1 ? reverseFinalItemOffset / (itemCount - 1) : 0.0;
        double forwardProgress = itemFadeInGap * index;
        double reverseProgress = itemFadeOutGap * index;
        return (
            new Interval(forwardProgress, Math.Min(1.0, forwardProgress + ItemRelativeFadeInDuration)),
            new Interval(reverseProgress, Math.Min(1.0, reverseProgress + ItemRelativeFadeOutDuration)));
    }

    /// <summary>The shortcut map installed on every Material menu panel and menu bar.</summary>
    public static IReadOnlyDictionary<ShortcutActivator, Intent> TraversalShortcuts { get; } =
        new Dictionary<ShortcutActivator, Intent>
        {
            [new SingleActivator(LogicalKeyboardKey.GameButtonA)] = new ActivateIntent(),
            [new SingleActivator(LogicalKeyboardKey.Escape)] = new DismissIntent(),
            [new SingleActivator(LogicalKeyboardKey.Tab)] = new NextFocusIntent(),
            [new SingleActivator(LogicalKeyboardKey.Tab, shift: true)] = new PreviousFocusIntent(),
            [new SingleActivator(LogicalKeyboardKey.ArrowDown)] = new DirectionalFocusIntent(TraversalDirection.Down),
            [new SingleActivator(LogicalKeyboardKey.ArrowUp)] = new DirectionalFocusIntent(TraversalDirection.Up),
            [new SingleActivator(LogicalKeyboardKey.ArrowLeft)] = new DirectionalFocusIntent(TraversalDirection.Left),
            [new SingleActivator(LogicalKeyboardKey.ArrowRight)] = new DirectionalFocusIntent(TraversalDirection.Right),
        };
}

/// <summary>
/// Dart's private <c>_TweenCurve</c>: the curve is applied first, and the result is then linearly
/// interpolated between <see cref="Begin"/> and <see cref="End"/> (an <see cref="Interval"/> remaps the
/// input instead).
/// </summary>
internal sealed class MenuTweenCurve : Curve
{
    public MenuTweenCurve(double begin, double end, Curve curve)
    {
        DebugAssertions.Assert(begin >= 0.0);
        DebugAssertions.Assert(begin <= 1.0);
        DebugAssertions.Assert(end >= 0.0);
        DebugAssertions.Assert(end <= 1.0);
        DebugAssertions.Assert(end >= begin);
        Begin = begin;
        End = end;
        Curve = curve;
    }

    public double Begin { get; }

    public double End { get; }

    public Curve Curve { get; }

    public override double TransformInternal(double t)
    {
        t = Curve.Transform(t);
        return (Begin * (1.0 - t)) + (End * t);
    }

    public override string ToString() => $"_TweenCurve({Begin}, {End}, {Curve})";
}

public class MenuAnchor : StatefulWidget
{
    public MenuAnchor(
        IReadOnlyList<Widget> menuChildren,
        MenuAnchorChildBuilder? builder = null,
        Widget? child = null,
        MenuController? controller = null,
        FocusNode? childFocusNode = null,
        MenuStyle? style = null,
        Offset? alignmentOffset = null,
        EdgeInsetsGeometry? reservedPadding = null,
        LayerLink? layerLink = null,
        Clip clipBehavior = Clip.HardEdge,
        bool anchorTapClosesMenu = false,
        bool consumeOutsideTap = false,
        Action? onOpen = null,
        Action? onClose = null,
        bool crossAxisUnconstrained = true,
        bool useRootOverlay = false,
        bool animated = false,
        Action<AnimationStatus>? onAnimationStatusChanged = null,
        Key? key = null,
        string? semanticLabel = null) : base(key)
    {
        MenuChildren = menuChildren ?? throw new ArgumentNullException(nameof(menuChildren));
        Builder = builder;
        Child = child;
        Controller = controller;
        ChildFocusNode = childFocusNode;
        Style = style;
        AlignmentOffset = alignmentOffset ?? Offset.Zero;
        ReservedPadding = reservedPadding;
        LayerLink = layerLink;
        ClipBehavior = clipBehavior;
        AnchorTapClosesMenu = anchorTapClosesMenu;
        ConsumeOutsideTap = consumeOutsideTap;
        OnOpen = onOpen;
        OnClose = onClose;
        CrossAxisUnconstrained = crossAxisUnconstrained;
        UseRootOverlay = useRootOverlay;
        Animated = animated;
        OnAnimationStatusChanged = onAnimationStatusChanged;
        SemanticLabel = semanticLabel;
    }

    public IReadOnlyList<Widget> MenuChildren { get; }
    public MenuAnchorChildBuilder? Builder { get; }

    /// <summary>The semantic label of the menu. Defaults to null.</summary>
    public string? SemanticLabel { get; }

    /// <summary>Deprecated in Flutter and without effect; use <see cref="ConsumeOutsideTap"/>.</summary>
    public bool AnchorTapClosesMenu { get; }

    public Widget? Child { get; }
    public MenuController? Controller { get; }

    /// <summary>The focus node of the widget that opens the menu.</summary>
    /// <remarks>
    /// It gets the focus when the top-level menu opens, and again when the menu closes via the Escape key or a
    /// selection. The arrow keys do not move the focus back to it. If null, the focus is not moved.
    /// </remarks>
    public FocusNode? ChildFocusNode { get; }
    public MenuStyle? Style { get; }
    /// <summary>
    /// The offset of the menu relative to the alignment origin. Dart's parameter defaults to zero, and null means
    /// zero too.
    /// </summary>
    public Offset? AlignmentOffset { get; }
    public EdgeInsetsGeometry? ReservedPadding { get; }
    public LayerLink? LayerLink { get; }
    public Clip ClipBehavior { get; }
    public bool ConsumeOutsideTap { get; }
    public Action? OnOpen { get; }
    public Action? OnClose { get; }
    public bool CrossAxisUnconstrained { get; }
    public bool UseRootOverlay { get; }
    public bool Animated { get; }
    public Action<AnimationStatus>? OnAnimationStatusChanged { get; }

    public override State CreateState() => new MenuAnchorState();

    public override List<DiagnosticsNode> DebugDescribeChildren() =>
        [.. MenuChildren.Select(static child => child.ToDiagnosticsNode())];

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new FlagProperty("anchorTapClosesMenu", value: AnchorTapClosesMenu, ifTrue: "AUTO-CLOSE"));
        properties.Add(new DiagnosticsProperty<FocusNode?>("focusNode", ChildFocusNode));
        properties.Add(new DiagnosticsProperty<MenuStyle?>("style", Style));
        properties.Add(new EnumProperty<Clip>("clipBehavior", ClipBehavior));
        properties.Add(new DiagnosticsProperty<Offset?>("alignmentOffset", AlignmentOffset));
    }
}

internal class MenuAnchorState : State<MenuAnchor>
{
    private MenuController? _internalMenuController;
    private AnimationController? _lazyAnimationController;
    private CurvedAnimation? _heightAnimation;
    private CurvedAnimation? _opacityAnimation;
    private List<Widget> _menuChildren = [];
    private List<CurvedAnimation> _cachedAnimations = [];

    /// <summary>The axis the panel of this anchor lays its children out along.</summary>
    internal virtual Axis Orientation => Axis.Vertical;

    internal MenuController MenuController => Widget.Controller ?? _internalMenuController!;

    internal FocusScopeNode MenuScopeNode { get; } = new();

    protected AnimationController AnimationController =>
        _lazyAnimationController ??= new AnimationController(vsync: this);

    internal CurvedAnimation HeightAnimation => _heightAnimation ??= new CurvedAnimation(
        AnimationController,
        MenuConstants.PanelHeightForwardCurve,
        MenuConstants.PanelHeightReverseCurve);

    internal CurvedAnimation OpacityAnimation => _opacityAnimation ??= new CurvedAnimation(
        AnimationController,
        MenuConstants.PanelOpacityForwardCurve,
        MenuConstants.PanelOpacityReverseCurve);

    internal MenuAnchorState? AnchorParent => MaybeOf(Context);

    internal bool IsSubmenu => MenuController.MaybeOf(Context) is not null;

    internal bool IsClosingOrClosed =>
        AnimationController.Status is AnimationStatus.Dismissed or AnimationStatus.Reverse;

    internal bool IsClosing => AnimationController.Status == AnimationStatus.Reverse;

    internal MenuAnchorState RootAnchor
    {
        get
        {
            MenuAnchorState anchor = this;
            while (anchor.AnchorParent is { } parent)
            {
                anchor = parent;
            }

            return anchor;
        }
    }

    public override void InitState()
    {
        base.InitState();
        ResolveAnimationController();
        ResolveMenuItems();
        AnimationController.AddStatusListener(HandleAnimationStatusChanged);

        if (Widget.Controller is null)
        {
            _internalMenuController = new MenuController();
        }
    }

    public override void DidUpdateWidget(MenuAnchor oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        if (!ReferenceEquals(oldWidget.Controller, Widget.Controller))
        {
            _internalMenuController = Widget.Controller is null ? new MenuController() : null;
        }

        if (oldWidget.Animated != Widget.Animated || !ReferenceEquals(Widget.MenuChildren, oldWidget.MenuChildren))
        {
            ResolveMenuItems();
        }

        if (oldWidget.Animated != Widget.Animated)
        {
            ResolveAnimationController();
        }
    }

    public override void Dispose()
    {
        _menuChildren.Clear();
        foreach (CurvedAnimation animation in _cachedAnimations)
        {
            animation.Dispose();
        }

        _internalMenuController = null;
        MenuScopeNode.Dispose();
        HeightAnimation.Dispose();
        OpacityAnimation.Dispose();
        AnimationController.Stop();
        AnimationController.Dispose();
        base.Dispose();
    }

    private void ResolveAnimationController()
    {
        AnimationController.Duration = Widget.Animated ? MenuConstants.OpeningDuration : TimeSpan.Zero;
        AnimationController.ReverseDuration = Widget.Animated ? MenuConstants.ClosingDuration : TimeSpan.Zero;
    }

    private void ResolveMenuItems()
    {
        _menuChildren = [];
        foreach (CurvedAnimation animation in _cachedAnimations)
        {
            animation.Dispose();
        }

        _cachedAnimations = [];
        int itemCount = Widget.MenuChildren.Count;
        if (itemCount == 0)
        {
            return;
        }

        if (!Widget.Animated)
        {
            _menuChildren.AddRange(Widget.MenuChildren);
            return;
        }

        for (int index = 0; index < itemCount; index++)
        {
            (Curve forwardCurve, Curve reverseCurve) = MenuConstants.ItemFadeCurves(index, itemCount);
            var animation = new CurvedAnimation(AnimationController, forwardCurve, reverseCurve);
            _cachedAnimations.Add(animation);
            _menuChildren.Add(new FadeTransition(
                opacity: animation,
                alwaysIncludeSemantics: true,
                child: Widget.MenuChildren[index]));
        }
    }

    private void HandleAnimationStatusChanged(AnimationStatus status)
    {
        // Rebuild to update IsClosingOrClosed and notify dependents of AnimationStatus changes.
        SetState(static () => { });
        Widget.OnAnimationStatusChanged?.Invoke(status);
    }

    private void HandleMenuOpenRequest(Offset? position, Action showOverlay)
    {
        // If this menu's parent is closing, submenus should not open. This prevents a submenu calling
        // MenuController.Open() after a parent menu has started closing.
        if (AnchorParent?.IsClosing ?? false)
        {
            return;
        }

        showOverlay();
        if (AnimationController.IsForwardOrCompleted)
        {
            return;
        }

        AnimationController.Forward();

        if (IsSubmenu || Widget.ChildFocusNode is not null)
        {
            return;
        }

        FocusScopeNode scope = FocusScope.Of(Context);
        BuildContext? focusedContext = scope.FocusedChild?.Context;
        bool isAnchorFocused = focusedContext is not null
                               && ReferenceEquals(MaybeOf(focusedContext)?.RootAnchor, this);
        if (isAnchorFocused)
        {
            return;
        }

        FocusNode? initialFocus = FocusManager.Instance.PrimaryFocus;
        SchedulerBinding.Instance.AddPostFrameCallback(_ =>
        {
            if (Mounted
                && !IsClosingOrClosed
                && ReferenceEquals(FocusManager.Instance.PrimaryFocus, initialFocus))
            {
                scope.SetFirstFocus(MenuScopeNode);
            }
        });
    }

    private void HandleMenuCloseRequest(Action hideOverlay)
    {
        if (!AnimationController.IsForwardOrCompleted)
        {
            return;
        }

        AnimationController.Reverse().WhenComplete(hideOverlay);
    }

    public override Widget Build(BuildContext context)
    {
        Widget child = new MenuAnchorScope(
            state: this,
            animationStatus: AnimationController.Status,
            child: new RawMenuAnchor(
                onOpenRequested: HandleMenuOpenRequest,
                onCloseRequested: HandleMenuCloseRequest,
                useRootOverlay: Widget.UseRootOverlay,
                onOpen: Widget.OnOpen,
                onClose: Widget.OnClose,
                consumeOutsideTaps: Widget.ConsumeOutsideTap,
                controller: MenuController,
                childFocusNode: Widget.ChildFocusNode,
                overlayBuilder: BuildOverlay,
                builder: Widget.Builder is { } builder ? builder.Invoke : null,
                child: Widget.Child));

        if (Widget.LayerLink is null)
        {
            return child;
        }

        return new CompositedTransformTarget(Widget.LayerLink, child);
    }

    private Widget BuildOverlay(BuildContext context, RawMenuOverlayInfo position)
    {
        Widget submenu = new Submenu(
            fadeAnimation: OpacityAnimation,
            heightAnimation: HeightAnimation,
            layerLink: Widget.LayerLink,
            consumeOutsideTaps: Widget.ConsumeOutsideTap,
            menuScopeNode: MenuScopeNode,
            menuStyle: Widget.Style,
            clipBehavior: Widget.ClipBehavior,
            menuChildren: _menuChildren,
            crossAxisUnconstrained: Widget.CrossAxisUnconstrained,
            menuPosition: position,
            anchor: this,
            alignmentOffset: Widget.AlignmentOffset ?? Offset.Zero,
            reservedPadding: Widget.ReservedPadding ?? EdgeInsets.All(MenuConstants.MenuViewPadding));

        // Only inject the semantics node if a label is provided.
        if (Widget.SemanticLabel is not null)
        {
            submenu = new Semantics(
                container: true,
                explicitChildNodes: true,
                label: Widget.SemanticLabel,
                child: submenu);
        }

        // ExcludeSemantics, ExcludeFocus, and IgnorePointer are used to effectively disable all interactions with
        // the menu while it is closing. An animated menu should behave the same as a menu without animations.
        // Focus should be able to move to a menu as soon as it starts to open, and a menu should not be
        // interactive as soon as it starts to close.
        return new ExcludeSemantics(
            excluding: IsClosingOrClosed,
            child: new IgnorePointer(
                ignoring: IsClosingOrClosed,
                child: new ExcludeFocus(excluding: IsClosingOrClosed, child: submenu)));
    }

    /// <summary>Focuses the widget the menu is anchored to, when one was supplied.</summary>
    internal void FocusButton()
    {
        Widget.ChildFocusNode?.RequestFocus();
    }

    internal void FocusFirstMenuItem()
    {
        if (MenuScopeNode.Context?.Mounted != true)
        {
            return;
        }

        FocusTraversalPolicy policy =
            FocusTraversalGroup.MaybeOf(MenuScopeNode.Context) ?? new ReadingOrderTraversalPolicy();
        policy.FindFirstFocus(MenuScopeNode, ignoreCurrentFocus: true)?.RequestFocus();
    }

    internal void FocusLastMenuItem()
    {
        if (MenuScopeNode.Context?.Mounted != true)
        {
            return;
        }

        FocusTraversalPolicy policy =
            FocusTraversalGroup.MaybeOf(MenuScopeNode.Context) ?? new ReadingOrderTraversalPolicy();
        policy.FindLastFocus(MenuScopeNode, ignoreCurrentFocus: true).RequestFocus();
    }

    /// <summary>Returns the nearest anchor state without creating a dependency.</summary>
    internal static MenuAnchorState? MaybeOf(BuildContext context) =>
        context.GetInheritedWidgetOfExactType<MenuAnchorScope>()?.State;

    /// <summary>Returns the nearest anchor's animation status, creating a dependency on it.</summary>
    internal static AnimationStatus? MaybeAnimationStatusOf(BuildContext context) =>
        context.DependOnInheritedWidgetOfExactType<MenuAnchorScope>()?.AnimationStatus;

    public override string ToString() => Diagnostics.DescribeIdentity(this);
}

/// <summary>Publishes the nearest Material menu anchor and its animation status to descendants.</summary>
internal sealed class MenuAnchorScope : InheritedWidget
{
    public MenuAnchorScope(MenuAnchorState state, AnimationStatus animationStatus, Widget child) : base(child)
    {
        State = state;
        AnimationStatus = animationStatus;
    }

    public MenuAnchorState State { get; }

    public AnimationStatus AnimationStatus { get; }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        var oldScope = (MenuAnchorScope)oldWidget;
        DebugAssertions.Assert(ReferenceEquals(oldScope.State, State), "The state of a MenuAnchor should not change.");
        return oldScope.AnimationStatus != AnimationStatus;
    }
}

/// <summary>The overlay content of an open <see cref="MenuAnchor"/>.</summary>
internal sealed class Submenu : StatelessWidget
{
    public Submenu(
        MenuAnchorState anchor,
        LayerLink? layerLink,
        MenuStyle? menuStyle,
        RawMenuOverlayInfo menuPosition,
        Offset alignmentOffset,
        bool consumeOutsideTaps,
        Clip clipBehavior,
        IReadOnlyList<Widget> menuChildren,
        FocusScopeNode menuScopeNode,
        Animation<double> fadeAnimation,
        Animation<double> heightAnimation,
        EdgeInsetsGeometry reservedPadding,
        bool crossAxisUnconstrained = true)
    {
        Anchor = anchor;
        LayerLink = layerLink;
        MenuStyle = menuStyle;
        MenuPosition = menuPosition;
        AlignmentOffset = alignmentOffset;
        ConsumeOutsideTaps = consumeOutsideTaps;
        ClipBehavior = clipBehavior;
        CrossAxisUnconstrained = crossAxisUnconstrained;
        MenuChildren = menuChildren;
        MenuScopeNode = menuScopeNode;
        FadeAnimation = fadeAnimation;
        HeightAnimation = heightAnimation;
        ReservedPadding = reservedPadding;
    }

    public FocusScopeNode MenuScopeNode { get; }
    public RawMenuOverlayInfo MenuPosition { get; }
    public MenuAnchorState Anchor { get; }
    public LayerLink? LayerLink { get; }
    public MenuStyle? MenuStyle { get; }
    public bool ConsumeOutsideTaps { get; }
    public Offset AlignmentOffset { get; }
    public Clip ClipBehavior { get; }
    public bool CrossAxisUnconstrained { get; }
    public IReadOnlyList<Widget> MenuChildren { get; }
    public Animation<double> FadeAnimation { get; }
    public Animation<double> HeightAnimation { get; }
    public EdgeInsetsGeometry ReservedPadding { get; }

    public override Widget Build(BuildContext context)
    {
        // Use the text direction of the context where the button is.
        TextDirection textDirection = Directionality.Of(context);
        (MenuStyle? themeStyle, MenuStyle defaultStyle) = Anchor.AnchorParent?.Orientation switch
        {
            Axis.Vertical => (MenuTheme.Of(context).Style, new MenuDefaultsM3(context)),
            _ => (MenuBarTheme.Of(context).Style, (MenuStyle)new MenuBarDefaultsM3(context)),
        };
        var style = new MenuStyleResolver(MenuStyle, themeStyle, defaultStyle);

        var mouseCursor = new MenuMouseCursor(
            states => style.EffectiveValue(menuStyle => menuStyle?.MouseCursor?.Resolve(states)));

        VisualDensity visualDensity =
            style.EffectiveValue(menuStyle => menuStyle?.VisualDensity) ?? Theme.Of(context).VisualDensity;
        AlignmentGeometry alignment = style.EffectiveValue(menuStyle => menuStyle?.Alignment)!.Value;
        EdgeInsetsGeometry padding =
            style.Resolve<EdgeInsetsGeometry?>(menuStyle => menuStyle?.Padding) ?? EdgeInsets.Zero;
        Offset densityAdjustment = visualDensity.BaseSizeAdjustment;

        // Per the Material Design team: don't allow the VisualDensity adjustment to reduce the width of the
        // left/right padding. If we did, VisualDensity.Compact, the default for desktop/web, would reduce the
        // horizontal padding to zero.
        double dx = Math.Max(0, densityAdjustment.Dx);
        EdgeInsetsGeometry resolvedPadding = padding
            .Add(EdgeInsets.FromLTRB(dx, 0, dx, 0))
            .Clamp(EdgeInsetsGeometry.Zero, EdgeInsetsGeometry.Infinity);

        Rect anchorRect = LayerLink is null
            ? Rect.FromLTRB(
                MenuPosition.AnchorRect.Left + dx,
                MenuPosition.AnchorRect.Top,
                MenuPosition.AnchorRect.Right,
                MenuPosition.AnchorRect.Bottom)
            : Rect.Zero;

        Widget menuPanel = new TapRegion(
            groupId: MenuPosition.TapRegionGroupId,
            consumeOutsideTaps: Anchor.RootAnchor.MenuController.IsOpen && Anchor.Widget.ConsumeOutsideTap,
            onTapOutside: _ => Anchor.MenuController.Close(),
            child: new MouseRegion(
                cursor: mouseCursor,
                hitTestBehavior: HitTestBehavior.DeferToChild,
                child: new Actions(
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(DismissIntent)] = new DismissMenuAction(Anchor.MenuController),
                    },
                    child: new Shortcuts(
                        shortcuts: MenuConstants.TraversalShortcuts,
                        child: new FocusScope(
                            focusScopeNode: Anchor.MenuScopeNode,
                            skipTraversal: true,
                            child: new FadeTransition(
                                opacity: FadeAnimation,
                                alwaysIncludeSemantics: true,
                                child: new MenuPanel(
                                    menuStyle: MenuStyle,
                                    clipBehavior: ClipBehavior,
                                    orientation: Anchor.Orientation,
                                    crossAxisUnconstrained: CrossAxisUnconstrained,
                                    heightAnimation: HeightAnimation,
                                    children: MenuChildren)))))));

        Widget layout = new Theme(
            data: Theme.Of(context) with { VisualDensity = visualDensity },
            child: new ConstrainedBox(
                BoxConstraints.Loose(MenuPosition.OverlaySize),
                new AnimatedBuilder(
                    animation: HeightAnimation,
                    builder: (builderContext, _) =>
                    {
                        MediaQueryData mediaQuery = MediaQuery.Of(builderContext);
                        return new CustomSingleChildLayout(
                            @delegate: new MenuLayout(
                                anchorRect: anchorRect,
                                textDirection: textDirection,
                                avoidBounds: DisplayFeatureSubScreen.AvoidBounds(mediaQuery).ToHashSet(),
                                menuPadding: resolvedPadding,
                                alignment: alignment,
                                alignmentOffset: AlignmentOffset,
                                menuPosition: MenuPosition.Position,
                                orientation: Anchor.Orientation,
                                parentOrientation: Anchor.AnchorParent?.Orientation ?? Axis.Horizontal,
                                reservedPadding: ReservedPadding,
                                heightFactor: HeightAnimation.Value,
                                mediaQueryData: mediaQuery),
                            child: menuPanel);
                    })));

        if (LayerLink is null)
        {
            return layout;
        }

        return new CompositedTransformFollower(
            link: LayerLink,
            targetAnchor: Alignment.BottomLeft,
            child: layout);
    }
}

/// <summary>
/// Dart's local `effectiveValue` and `resolve` functions, which `_MenuPanelState.build` and `_Submenu.build`
/// repeat: the first non-null answer of the widget's, the theme's and the default style wins.
/// </summary>
internal readonly struct MenuStyleResolver(MenuStyle? widgetStyle, MenuStyle? themeStyle, MenuStyle defaultStyle)
{
    private static readonly IReadOnlySet<WidgetState> NoStates = new HashSet<WidgetState>();

    /// <summary><typeparamref name="T"/> is always a nullable type.</summary>
    public T EffectiveValue<T>(Func<MenuStyle?, T> getProperty)
    {
        T value = getProperty(widgetStyle);
        if (value is null)
        {
            value = getProperty(themeStyle);
        }

        return value is null ? getProperty(defaultStyle) : value;
    }

    public T Resolve<T>(Func<MenuStyle?, IWidgetStateProperty<T>?> getProperty) =>
        EffectiveValue(style => getProperty(style) is { } property ? property.Resolve(NoStates) : default!);
}

/// <summary>
/// Dart's `_MouseCursor`: wraps the menu's state-resolving cursor so that it falls back to
/// <see cref="MouseCursor.Uncontrolled"/> when no style in the chain supplies one.
/// </summary>
internal sealed class MenuMouseCursor(Func<IReadOnlySet<WidgetState>, MouseCursor?> resolveCallback)
    : WidgetStateMouseCursor("Menu_MouseCursor")
{
    public override MouseCursor Resolve(IReadOnlySet<WidgetState> states) =>
        resolveCallback(states) ?? MouseCursor.Uncontrolled;
}

/// <summary>The Material surface that hosts a menu's children.</summary>
internal sealed class MenuPanel : StatefulWidget
{
    public MenuPanel(
        MenuStyle? menuStyle,
        Clip clipBehavior,
        Axis orientation,
        IReadOnlyList<Widget> children,
        bool crossAxisUnconstrained = true,
        Animation<double>? heightAnimation = null,
        Key? key = null) : base(key)
    {
        MenuStyle = menuStyle;
        ClipBehavior = clipBehavior;
        Orientation = orientation;
        Children = children;
        CrossAxisUnconstrained = crossAxisUnconstrained;
        HeightAnimation = heightAnimation;
    }

    public MenuStyle? MenuStyle { get; }
    public Clip ClipBehavior { get; }
    public Axis Orientation { get; }
    public IReadOnlyList<Widget> Children { get; }
    public bool CrossAxisUnconstrained { get; }
    public Animation<double>? HeightAnimation { get; }

    public override State CreateState() => new MenuPanelState();
}

internal sealed class MenuPanelState : State<MenuPanel>
{
    private readonly ScrollController _scrollController = new();

    public override void Dispose()
    {
        _scrollController.Dispose();
        base.Dispose();
    }

    public override Widget Build(BuildContext context)
    {
        (MenuStyle? themeStyle, MenuStyle defaultStyle) = Widget.Orientation switch
        {
            Axis.Horizontal => (MenuBarTheme.Of(context).Style, (MenuStyle)new MenuBarDefaultsM3(context)),
            _ => (MenuTheme.Of(context).Style, new MenuDefaultsM3(context)),
        };
        var style = new MenuStyleResolver(Widget.MenuStyle, themeStyle, defaultStyle);

        Color? backgroundColor = style.Resolve<Color?>(menuStyle => menuStyle?.BackgroundColor);
        Color? shadowColor = style.Resolve<Color?>(menuStyle => menuStyle?.ShadowColor);
        Color? surfaceTintColor = style.Resolve<Color?>(menuStyle => menuStyle?.SurfaceTintColor);
        double elevation = style.Resolve<double?>(menuStyle => menuStyle?.Elevation) ?? 0;
        Size? minimumSize = style.Resolve<Size?>(menuStyle => menuStyle?.MinimumSize);
        Size? fixedSize = style.Resolve<Size?>(menuStyle => menuStyle?.FixedSize);
        Size? maximumSize = style.Resolve<Size?>(menuStyle => menuStyle?.MaximumSize);
        BorderSide? side = style.Resolve<BorderSide?>(menuStyle => menuStyle?.Side);
        OutlinedBorder shape = style.Resolve<OutlinedBorder?>(menuStyle => menuStyle?.Shape)!.CopyWith(side: side);
        VisualDensity visualDensity =
            style.EffectiveValue(menuStyle => menuStyle?.VisualDensity) ?? VisualDensity.Standard;
        EdgeInsetsGeometry padding =
            style.Resolve<EdgeInsetsGeometry?>(menuStyle => menuStyle?.Padding) ?? EdgeInsets.Zero;
        Offset densityAdjustment = visualDensity.BaseSizeAdjustment;

        // Scrollbar uses the `MediaQuery.Padding` as its painter padding by default. Menu overlays are already
        // positioned within the safe area, so applying that padding again shortens the scrollbar track and
        // stops the thumb from reaching the end of the menu. Remove the padding only for the Scrollbar and
        // restore the ambient MediaQuery for menu children.
        MediaQueryData ambientMediaQuery = MediaQuery.Of(context);
        MediaQueryData scrollbarMediaQuery = ambientMediaQuery.RemovePadding(
            removeLeft: true,
            removeTop: true,
            removeRight: true,
            removeBottom: true);

        // Per the Material Design team: don't allow the VisualDensity adjustment to reduce the width of the
        // left/right padding. If we did, VisualDensity.Compact, the default for desktop/web, would reduce the
        // horizontal padding to zero. Vertical padding is not affected at all.
        double dx = Math.Max(0, densityAdjustment.Dx);
        EdgeInsetsGeometry resolvedPadding = padding
            .Add(EdgeInsets.Symmetric(horizontal: dx))
            .Clamp(EdgeInsetsGeometry.Zero, EdgeInsetsGeometry.Infinity);

        BoxConstraints effectiveConstraints = visualDensity.EffectiveConstraints(
            new BoxConstraints(
                MinWidth: minimumSize?.Width ?? 0,
                MinHeight: minimumSize?.Height ?? 0,
                MaxWidth: maximumSize?.Width ?? double.PositiveInfinity,
                MaxHeight: maximumSize?.Height ?? double.PositiveInfinity));
        if (fixedSize is not null)
        {
            Size size = effectiveConstraints.Constrain(fixedSize.Value);
            if (double.IsFinite(size.Width))
            {
                effectiveConstraints = effectiveConstraints with { MinWidth = size.Width, MaxWidth = size.Width };
            }

            if (double.IsFinite(size.Height))
            {
                effectiveConstraints = effectiveConstraints with { MinHeight = size.Height, MaxHeight = size.Height };
            }
        }

        // If the menu panel is horizontal, then the children should be wrapped in an IntrinsicWidth widget to
        // ensure that the children are as wide as the widest child.
        IReadOnlyList<Widget> children = Widget.Children;
        if (Widget.Orientation == Axis.Horizontal)
        {
            children = [.. children.Select(static child => new IntrinsicWidth(child: child))];
        }

        bool displayScrollbar = MenuAnchorState.MaybeAnimationStatusOf(context) == AnimationStatus.Completed;

        Widget menuPanel = new Padding(
            resolvedPadding,
            new ScrollConfiguration(
                behavior: ScrollConfiguration.Of(context).CopyWith(
                    scrollbars: false,
                    overscroll: false,
                    physics: new ClampingScrollPhysics()),
                child: new PrimaryScrollController(
                    controller: _scrollController,
                    child: new MediaQuery(
                        data: scrollbarMediaQuery,
                        child: new Scrollbar(
                            thumbVisibility: displayScrollbar,
                            child: new MediaQuery(
                                data: ambientMediaQuery,
                                child: new SingleChildScrollView(
                                    controller: _scrollController,
                                    scrollDirection: Widget.Orientation,
                                    child: new Flex(
                                        crossAxisAlignment: CrossAxisAlignment.Start,
                                        textDirection: Directionality.Of(context),
                                        direction: Widget.Orientation,
                                        mainAxisSize: MainAxisSize.Min,
                                        children: children))))))));

        if (Widget.HeightAnimation is not null)
        {
            // An AnimatedBuilder is used instead of SizeTransition because Material already introduces its own
            // ClipRRect for the shape.
            menuPanel = new AnimatedBuilder(
                animation: Widget.HeightAnimation,
                builder: BuildAnimatedHeight,
                child: menuPanel);
        }

        menuPanel = IntrinsicCrossSize(new Material(
            elevation: elevation,
            shape: shape,
            color: backgroundColor,
            shadowColor: shadowColor,
            surfaceTintColor: surfaceTintColor,
            type: backgroundColor is null ? MaterialType.Transparency : MaterialType.Canvas,
            clipBehavior: Widget.ClipBehavior,
            child: menuPanel));

        if (Widget.CrossAxisUnconstrained)
        {
            menuPanel = new UnconstrainedBox(
                constrainedAxis: Widget.Orientation,
                clipBehavior: Clip.HardEdge,
                alignment: AlignmentDirectional.CenterStart,
                child: menuPanel);
        }

        return new ConstrainedBox(effectiveConstraints, menuPanel);
    }

    private Widget IntrinsicCrossSize(Widget child) => Widget.Orientation switch
    {
        Axis.Horizontal => new IntrinsicHeight(child: child),
        _ => new IntrinsicWidth(child: child),
    };

    private Widget BuildAnimatedHeight(BuildContext context, Widget? child) => new Align(
        alignment: AlignmentDirectional.TopStart,
        heightFactor: Widget.HeightAnimation!.Value,
        widthFactor: 1,
        child: child);
}

/// <summary>Flutter's `_MenuBarDefaultsM3`: the Material 3 defaults for a <see cref="MenuBar"/> strip.</summary>
internal sealed class MenuBarDefaultsM3 : MenuStyle
{
    internal static readonly RoundedRectangleBorder DefaultMenuBorder =
        new(borderRadius: BorderRadius.Circular(4.0));

    private readonly BuildContext _context;
    private ColorScheme? _colorScheme;

    public MenuBarDefaultsM3(BuildContext context) : base(
        elevation: WidgetStateProperty<double?>.All(3.0),
        shape: WidgetStateProperty<OutlinedBorder?>.All(DefaultMenuBorder),
        alignment: AlignmentDirectional.BottomStart)
    {
        _context = context;
    }

    private ColorScheme ColorRoles => _colorScheme ??= Theme.Of(_context).ColorScheme;

    public override IWidgetStateProperty<Color?>? BackgroundColor =>
        WidgetStateProperty<Color?>.All(ColorRoles.SurfaceContainer);

    public override IWidgetStateProperty<Color?>? ShadowColor =>
        WidgetStateProperty<Color?>.All(ColorRoles.Shadow);

    public override IWidgetStateProperty<Color?>? SurfaceTintColor =>
        WidgetStateProperty<Color?>.All(Colors.Transparent);

    public override WidgetStateProperty<EdgeInsetsGeometry?>? Padding =>
        WidgetStateProperty<EdgeInsetsGeometry?>.All(
            EdgeInsetsGeometry.DirectionalSymmetric(
                horizontal: MenuConstants.TopLevelMenuHorizontalMinPadding));

    public override VisualDensity? VisualDensity => Theme.Of(_context).VisualDensity;
}

/// <summary>Flutter's `_MenuDefaultsM3`: the Material 3 defaults for a dropped-down menu panel.</summary>
internal sealed class MenuDefaultsM3 : MenuStyle
{
    private readonly BuildContext _context;
    private ColorScheme? _colorScheme;

    public MenuDefaultsM3(BuildContext context) : base(
        elevation: WidgetStateProperty<double?>.All(3.0),
        shape: WidgetStateProperty<OutlinedBorder?>.All(MenuBarDefaultsM3.DefaultMenuBorder),
        alignment: AlignmentDirectional.TopEnd)
    {
        _context = context;
    }

    private ColorScheme ColorRoles => _colorScheme ??= Theme.Of(_context).ColorScheme;

    public override IWidgetStateProperty<Color?>? BackgroundColor =>
        WidgetStateProperty<Color?>.All(ColorRoles.SurfaceContainer);

    public override IWidgetStateProperty<Color?>? SurfaceTintColor =>
        WidgetStateProperty<Color?>.All(Colors.Transparent);

    public override IWidgetStateProperty<Color?>? ShadowColor =>
        WidgetStateProperty<Color?>.All(ColorRoles.Shadow);

    public override WidgetStateProperty<EdgeInsetsGeometry?>? Padding =>
        WidgetStateProperty<EdgeInsetsGeometry?>.All(
            EdgeInsetsGeometry.DirectionalSymmetric(
                vertical: MenuConstants.MenuVerticalMinPadding));

    public override VisualDensity? VisualDensity => Theme.Of(_context).VisualDensity;
}

/// <summary>Flutter's `_LocalizedShortcutLabeler`: renders a menu item's shortcut as label text.</summary>
internal sealed class LocalizedShortcutLabeler
{
    /// <summary>Flutter's `_shortcutGraphicEquivalents`.</summary>
    private static readonly IReadOnlyDictionary<LogicalKeyboardKey, string> GraphicEquivalents =
        new Dictionary<LogicalKeyboardKey, string>
        {
            [LogicalKeyboardKey.ArrowLeft] = "←",
            [LogicalKeyboardKey.ArrowRight] = "→",
            [LogicalKeyboardKey.ArrowUp] = "↑",
            [LogicalKeyboardKey.ArrowDown] = "↓",
            [LogicalKeyboardKey.Enter] = "↵",
        };

    private static LocalizedShortcutLabeler? _instance;

    private readonly Dictionary<MaterialLocalizations, Dictionary<LogicalKeyboardKey, string>>
        _cachedShortcutKeys = [];

    private LocalizedShortcutLabeler()
    {
    }

    public static LocalizedShortcutLabeler Instance => _instance ??= new LocalizedShortcutLabeler();

    /// <summary>Flutter's `_usesSymbolicModifiers`: Apple platforms use ⌃⌥⇧⌘ joined by a space.</summary>
    internal static bool UsesSymbolicModifiers(TargetPlatform platform) =>
        platform is TargetPlatform.IOS or TargetPlatform.MacOS;

    public string GetShortcutLabel(
        IMenuSerializableShortcut shortcut,
        MaterialLocalizations localizations)
    {
        TargetPlatform platform = PlatformDefaults.TargetPlatform;
        ShortcutSerialization serialized = shortcut.SerializeForMenu();
        bool symbolic = UsesSymbolicModifiers(platform);
        string keySeparator = symbolic ? " " : "+";
        var parts = new List<string>();

        if (serialized.Trigger is not null)
        {
            AddModifiers(parts, serialized, localizations, platform, symbolic, includeShift: true);
            LogicalKeyboardKey trigger = serialized.Trigger;
            // Without a graphic equivalent, look the trigger up, and if there is no translation for it, fall
            // back to the key label.
            string shortcutTrigger = GraphicEquivalents.GetValueOrDefault(trigger)
                                     ?? GetLocalizedName(trigger, localizations)
                                     ?? trigger.KeyLabel;
            if (shortcutTrigger.Length > 0)
            {
                parts.Add(shortcutTrigger);
            }

            return string.Join(keySeparator, parts);
        }

        if (serialized.Character is not null)
        {
            // A character encodes its own shift state, so shift is never emitted here.
            AddModifiers(parts, serialized, localizations, platform, symbolic, includeShift: false);
            parts.Add(serialized.Character);
            return string.Join(keySeparator, parts);
        }

        throw new NotSupportedException(
            "Shortcut labels for shortcut activators that do not implement IMenuSerializableShortcut "
            + "(that is, activators other than SingleActivator or CharacterActivator) are not supported.");
    }

    private static void AddModifiers(
        List<string> parts,
        ShortcutSerialization serialized,
        MaterialLocalizations localizations,
        TargetPlatform platform,
        bool symbolic,
        bool includeShift)
    {
        if (symbolic)
        {
            // Apple ordering: control, alt, shift, meta — ⌘ always last.
            AddModifier(parts, serialized.Control, "Control", localizations, platform);
            AddModifier(parts, serialized.Alt, "Alt", localizations, platform);
            if (includeShift)
            {
                AddModifier(parts, serialized.Shift, "Shift", localizations, platform);
            }

            AddModifier(parts, serialized.Meta, "Meta", localizations, platform);
            return;
        }

        // Non-Apple ordering, matching Flutter's LogicalKeySet order.
        AddModifier(parts, serialized.Alt, "Alt", localizations, platform);
        AddModifier(parts, serialized.Control, "Control", localizations, platform);
        AddModifier(parts, serialized.Meta, "Meta", localizations, platform);
        if (includeShift)
        {
            AddModifier(parts, serialized.Shift, "Shift", localizations, platform);
        }
    }

    private static void AddModifier(
        List<string> parts,
        bool? pressed,
        string modifier,
        MaterialLocalizations localizations,
        TargetPlatform platform)
    {
        if (pressed == true)
        {
            parts.Add(GetModifierLabel(modifier, localizations, platform));
        }
    }

    /// <summary>Flutter's `_getModifierLabel`.</summary>
    internal static string GetModifierLabel(
        string modifier,
        MaterialLocalizations localizations,
        TargetPlatform platform)
    {
        bool apple = UsesSymbolicModifiers(platform);
        return modifier switch
        {
            "Meta" => apple
                ? "⌘"
                : platform == TargetPlatform.Windows
                    ? localizations.KeyboardKeyMetaWindows
                    : localizations.KeyboardKeyMeta,
            "Alt" => apple ? "⌥" : localizations.KeyboardKeyAlt,
            "Control" => apple ? "⌃" : localizations.KeyboardKeyControl,
            "Shift" => apple ? "⇧" : localizations.KeyboardKeyShift,
            _ => throw new ArgumentException($"Keyboard key {modifier} is not a modifier.", nameof(modifier))
        };
    }

    /// <summary>Flutter's `_getLocalizedName`; returns null for keys without a localized name.</summary>
    private string? GetLocalizedName(LogicalKeyboardKey key, MaterialLocalizations localizations)
    {
        if (!_cachedShortcutKeys.TryGetValue(localizations, out Dictionary<LogicalKeyboardKey, string>? names))
        {
            names = new Dictionary<LogicalKeyboardKey, string>
            {
                [LogicalKeyboardKey.AltGraph] = localizations.KeyboardKeyAltGraph,
                [LogicalKeyboardKey.Backspace] = localizations.KeyboardKeyBackspace,
                [LogicalKeyboardKey.CapsLock] = localizations.KeyboardKeyCapsLock,
                [LogicalKeyboardKey.ChannelDown] = localizations.KeyboardKeyChannelDown,
                [LogicalKeyboardKey.ChannelUp] = localizations.KeyboardKeyChannelUp,
                [LogicalKeyboardKey.Delete] = localizations.KeyboardKeyDelete,
                [LogicalKeyboardKey.Eject] = localizations.KeyboardKeyEject,
                [LogicalKeyboardKey.End] = localizations.KeyboardKeyEnd,
                [LogicalKeyboardKey.Escape] = localizations.KeyboardKeyEscape,
                [LogicalKeyboardKey.Fn] = localizations.KeyboardKeyFn,
                [LogicalKeyboardKey.Home] = localizations.KeyboardKeyHome,
                [LogicalKeyboardKey.Insert] = localizations.KeyboardKeyInsert,
                [LogicalKeyboardKey.NumLock] = localizations.KeyboardKeyNumLock,
                [LogicalKeyboardKey.Numpad1] = localizations.KeyboardKeyNumpad1,
                [LogicalKeyboardKey.Numpad2] = localizations.KeyboardKeyNumpad2,
                [LogicalKeyboardKey.Numpad3] = localizations.KeyboardKeyNumpad3,
                [LogicalKeyboardKey.Numpad4] = localizations.KeyboardKeyNumpad4,
                [LogicalKeyboardKey.Numpad5] = localizations.KeyboardKeyNumpad5,
                [LogicalKeyboardKey.Numpad6] = localizations.KeyboardKeyNumpad6,
                [LogicalKeyboardKey.Numpad7] = localizations.KeyboardKeyNumpad7,
                [LogicalKeyboardKey.Numpad8] = localizations.KeyboardKeyNumpad8,
                [LogicalKeyboardKey.Numpad9] = localizations.KeyboardKeyNumpad9,
                [LogicalKeyboardKey.Numpad0] = localizations.KeyboardKeyNumpad0,
                [LogicalKeyboardKey.NumpadAdd] = localizations.KeyboardKeyNumpadAdd,
                [LogicalKeyboardKey.NumpadComma] = localizations.KeyboardKeyNumpadComma,
                [LogicalKeyboardKey.NumpadDecimal] = localizations.KeyboardKeyNumpadDecimal,
                [LogicalKeyboardKey.NumpadDivide] = localizations.KeyboardKeyNumpadDivide,
                [LogicalKeyboardKey.NumpadEnter] = localizations.KeyboardKeyNumpadEnter,
                [LogicalKeyboardKey.NumpadEqual] = localizations.KeyboardKeyNumpadEqual,
                [LogicalKeyboardKey.NumpadMultiply] = localizations.KeyboardKeyNumpadMultiply,
                [LogicalKeyboardKey.NumpadParenLeft] = localizations.KeyboardKeyNumpadParenLeft,
                [LogicalKeyboardKey.NumpadParenRight] = localizations.KeyboardKeyNumpadParenRight,
                [LogicalKeyboardKey.NumpadSubtract] = localizations.KeyboardKeyNumpadSubtract,
                [LogicalKeyboardKey.PageDown] = localizations.KeyboardKeyPageDown,
                [LogicalKeyboardKey.PageUp] = localizations.KeyboardKeyPageUp,
                [LogicalKeyboardKey.Power] = localizations.KeyboardKeyPower,
                [LogicalKeyboardKey.PowerOff] = localizations.KeyboardKeyPowerOff,
                [LogicalKeyboardKey.PrintScreen] = localizations.KeyboardKeyPrintScreen,
                [LogicalKeyboardKey.ScrollLock] = localizations.KeyboardKeyScrollLock,
                [LogicalKeyboardKey.Select] = localizations.KeyboardKeySelect,
                [LogicalKeyboardKey.Space] = localizations.KeyboardKeySpace,
            };
            _cachedShortcutKeys[localizations] = names;
        }

        return names.GetValueOrDefault(key);
    }
}

/// <summary>Flutter's `_MenuItemLabel`: the leading/label/shortcut/submenu row of a menu button.</summary>
internal sealed class MenuItemLabel : StatelessWidget
{
    public MenuItemLabel(
        bool hasSubmenu,
        bool showDecoration = true,
        Widget? leadingIcon = null,
        Widget? trailingIcon = null,
        IMenuSerializableShortcut? shortcut = null,
        Widget? submenuIcon = null,
        string? semanticsLabel = null,
        Axis overflowAxis = Axis.Vertical,
        Widget? child = null,
        Key? key = null) : base(key)
    {
        HasSubmenu = hasSubmenu;
        ShowDecoration = showDecoration;
        LeadingIcon = leadingIcon;
        TrailingIcon = trailingIcon;
        Shortcut = shortcut;
        SubmenuIcon = submenuIcon;
        SemanticsLabel = semanticsLabel;
        OverflowAxis = overflowAxis;
        Child = child;
    }

    public bool HasSubmenu { get; }
    public bool ShowDecoration { get; }
    public Widget? LeadingIcon { get; }
    public Widget? TrailingIcon { get; }
    public IMenuSerializableShortcut? Shortcut { get; }
    public Widget? SubmenuIcon { get; }
    public string? SemanticsLabel { get; }
    public Axis OverflowAxis { get; }
    public Widget? Child { get; }

    public override Widget Build(BuildContext context)
    {
        VisualDensity density = Theme.Of(context).VisualDensity;
        double horizontalPadding = Math.Max(
            MenuConstants.LabelItemMinSpacing,
            MenuConstants.LabelItemDefaultSpacing + (density.Horizontal * 2));
        EdgeInsetsGeometry startPadding = EdgeInsetsGeometry.Directional(start: horizontalPadding);

        var leadingChildren = new List<Widget>();
        if (LeadingIcon is not null)
        {
            leadingChildren.Add(LeadingIcon);
        }

        if (Child is not null)
        {
            Widget label = new Padding(LeadingIcon is not null ? startPadding : EdgeInsets.Zero, Child);
            leadingChildren.Add(OverflowAxis == Axis.Vertical
                ? new Expanded(child: new ClipRect(child: label))
                : label);
        }

        Widget leadings = new Row(mainAxisSize: MainAxisSize.Min, children: leadingChildren);
        if (OverflowAxis == Axis.Vertical)
        {
            leadings = new Expanded(child: leadings);
        }

        var children = new List<Widget> { leadings };
        if (TrailingIcon is not null)
        {
            children.Add(new Padding(startPadding, TrailingIcon));
        }

        if (ShowDecoration && Shortcut is not null)
        {
            children.Add(new Padding(
                startPadding,
                new Text(LocalizedShortcutLabeler.Instance.GetShortcutLabel(
                    Shortcut,
                    MaterialLocalizations.Of(context)))));
        }

        if (ShowDecoration && HasSubmenu)
        {
            children.Add(new Padding(startPadding, SubmenuIcon));
        }

        Widget menuItemLabel = new Row(
            mainAxisAlignment: MainAxisAlignment.SpaceBetween,
            children: children);
        if (SemanticsLabel is not null)
        {
            menuItemLabel = new Semantics(
                label: SemanticsLabel,
                excludeSemantics: true,
                child: menuItemLabel);
        }

        return menuItemLabel;
    }

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new DiagnosticsProperty<IMenuSerializableShortcut?>(
            "shortcut", Shortcut, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<bool>("hasSubmenu", HasSubmenu));
        properties.Add(new DiagnosticsProperty<bool>("showDecoration", ShowDecoration));
    }
}

/// <summary>Flutter's `_MenuButtonDefaultsM3`: the Material 3 defaults for menu buttons.</summary>
internal static class MenuButtonDefaults
{
    public static ButtonStyle M3(BuildContext context)
    {
        ThemeData theme = Theme.Of(context);
        ColorScheme colors = theme.ColorScheme;
        return new ButtonStyle(
            BackgroundColor: WidgetStateProperty<Color?>.All(Colors.Transparent),
            Elevation: WidgetStateProperty<double?>.All(0.0),
            ForegroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
            {
                if (states.Contains(WidgetState.Disabled))
                {
                    return colors.OnSurface.WithOpacity(0.38);
                }

                if (states.Contains(WidgetState.Pressed))
                {
                    return colors.OnSurface;
                }

                if (states.Contains(WidgetState.Hovered))
                {
                    return colors.OnSurface;
                }

                if (states.Contains(WidgetState.Focused))
                {
                    return colors.OnSurface;
                }

                return colors.OnSurface;
            }),
            IconColor: WidgetStateProperty<Color?>.ResolveWith(states =>
            {
                if (states.Contains(WidgetState.Disabled))
                {
                    return colors.OnSurface.WithOpacity(0.38);
                }

                if (states.Contains(WidgetState.Pressed))
                {
                    return colors.OnSurfaceVariant;
                }

                if (states.Contains(WidgetState.Hovered))
                {
                    return colors.OnSurfaceVariant;
                }

                if (states.Contains(WidgetState.Focused))
                {
                    return colors.OnSurfaceVariant;
                }

                return colors.OnSurfaceVariant;
            }),
            IconSize: WidgetStateProperty<double?>.All(24.0),
            MaximumSize: WidgetStateProperty<Size?>.All(
                new Size(double.PositiveInfinity, double.PositiveInfinity)),
            MinimumSize: WidgetStateProperty<Size?>.All(new Size(64.0, 48.0)),
            MouseCursor: WidgetStateProperty<MouseCursor?>.ResolveWith(states =>
                WidgetStateMouseCursor.AdaptiveClickable.Resolve(states)),
            OverlayColor: WidgetStateProperty<Color?>.ResolveWith(states =>
            {
                if (states.Contains(WidgetState.Pressed))
                {
                    return colors.OnSurface.WithOpacity(0.1);
                }

                if (states.Contains(WidgetState.Hovered))
                {
                    return colors.OnSurface.WithOpacity(0.08);
                }

                if (states.Contains(WidgetState.Focused))
                {
                    return colors.OnSurface.WithOpacity(0.1);
                }

                return Colors.Transparent;
            }),
            Padding: WidgetStateProperty<EdgeInsetsGeometry?>.All(ScaledPadding(context)),
            Shape: WidgetStateProperty<OutlinedBorder?>.All(new RoundedRectangleBorder()),
            SplashFactory: theme.SplashFactory,
            TapTargetSize: theme.MaterialTapTargetSize,
            TextStyle: WidgetStateProperty<TextStyle?>.All(theme.TextTheme.LabelLarge),
            VisualDensity: theme.VisualDensity,
            Alignment: AlignmentDirectional.CenterStart,
            AnimationDuration: MenuConstants.ThemeChangeDuration,
            EnableFeedback: true);
    }

    /// <summary>Flutter's `_scaledPadding`: horizontal-only padding that shrinks with text scale.</summary>
    internal static EdgeInsets ScaledPadding(BuildContext context)
    {
        ThemeData theme = Theme.Of(context);
        VisualDensity density = theme.VisualDensity;
        if (density.Horizontal > 0)
        {
            density = new VisualDensity(vertical: density.Vertical);
        }

        double fontSizeRatio = ButtonStyleButton.EffectiveTextScale(
            context,
            theme.TextTheme.LabelLarge!.FontSize);
        double densityDx = density.BaseSizeAdjustment.Dx;
        return ButtonStyleButton.ScaledPadding(
            EdgeInsets.Symmetric(
                horizontal: Math.Max(MenuConstants.MenuViewPadding, MenuConstants.LabelItemDefaultSpacing + densityDx)),
            EdgeInsets.Symmetric(horizontal: Math.Max(MenuConstants.MenuViewPadding, 8.0 + densityDx)),
            EdgeInsets.Symmetric(horizontal: MenuConstants.MenuViewPadding),
            fontSizeRatio).Resolve(Directionality.Of(context));
    }
}

public class MenuItemButton : StatefulWidget
{
    public MenuItemButton(
        Widget? child = null,
        Action? onPressed = null,
        Action<bool>? onHover = null,
        bool requestFocusOnHover = true,
        Action<bool>? onFocusChange = null,
        FocusNode? focusNode = null,
        bool autofocus = false,
        IMenuSerializableShortcut? shortcut = null,
        string? semanticsLabel = null,
        ButtonStyle? style = null,
        WidgetStatesController? statesController = null,
        Clip clipBehavior = Clip.None,
        Widget? leadingIcon = null,
        Widget? trailingIcon = null,
        bool closeOnActivate = true,
        Axis overflowAxis = Axis.Horizontal,
        Key? key = null) : base(key)
    {
        Child = child;
        OnPressed = onPressed;
        OnHover = onHover;
        RequestFocusOnHover = requestFocusOnHover;
        OnFocusChange = onFocusChange;
        FocusNode = focusNode;
        Autofocus = autofocus;
        Shortcut = shortcut;
        SemanticsLabel = semanticsLabel;
        Style = style;
        StatesController = statesController;
        ClipBehavior = clipBehavior;
        LeadingIcon = leadingIcon;
        TrailingIcon = trailingIcon;
        CloseOnActivate = closeOnActivate;
        OverflowAxis = overflowAxis;
    }

    public Widget? Child { get; }
    public Action? OnPressed { get; }
    public Action<bool>? OnHover { get; }
    public bool RequestFocusOnHover { get; }
    public Action<bool>? OnFocusChange { get; }
    public FocusNode? FocusNode { get; }
    public bool Autofocus { get; }

    /// <summary>
    /// The shortcut label shown at the end of the item. As in Flutter, this is display-only: the
    /// activator is never registered, so the owner must handle the key binding itself.
    /// </summary>
    public IMenuSerializableShortcut? Shortcut { get; }

    public string? SemanticsLabel { get; }
    public ButtonStyle? Style { get; }
    public WidgetStatesController? StatesController { get; }
    public Clip ClipBehavior { get; }
    public Widget? LeadingIcon { get; }
    public Widget? TrailingIcon { get; }
    public bool CloseOnActivate { get; }
    public Axis OverflowAxis { get; }
    public bool Enabled => OnPressed is not null;

    /// <summary>
    /// A static convenience method that constructs a menu item button <see cref="ButtonStyle"/> given simple values, as
    /// <see cref="TextButton.StyleFrom"/> does.
    /// </summary>
    public static ButtonStyle StyleFrom(
        Color? foregroundColor = null,
        Color? backgroundColor = null,
        Color? disabledForegroundColor = null,
        Color? disabledBackgroundColor = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        Color? iconColor = null,
        double? iconSize = null,
        Color? disabledIconColor = null,
        TextStyle? textStyle = null,
        Color? overlayColor = null,
        double? elevation = null,
        EdgeInsetsGeometry? padding = null,
        Size? minimumSize = null,
        Size? fixedSize = null,
        Size? maximumSize = null,
        MouseCursor? enabledMouseCursor = null,
        MouseCursor? disabledMouseCursor = null,
        BorderSide? side = null,
        OutlinedBorder? shape = null,
        VisualDensity? visualDensity = null,
        MaterialTapTargetSize? tapTargetSize = null,
        TimeSpan? animationDuration = null,
        bool? enableFeedback = null,
        AlignmentGeometry? alignment = null,
        InteractiveInkFeatureFactory? splashFactory = null)
    {
        return TextButton.StyleFrom(
            foregroundColor: foregroundColor,
            backgroundColor: backgroundColor,
            disabledForegroundColor: disabledForegroundColor,
            disabledBackgroundColor: disabledBackgroundColor,
            shadowColor: shadowColor,
            surfaceTintColor: surfaceTintColor,
            iconColor: iconColor,
            iconSize: iconSize,
            disabledIconColor: disabledIconColor,
            textStyle: textStyle,
            overlayColor: overlayColor,
            elevation: elevation,
            padding: padding,
            minimumSize: minimumSize,
            fixedSize: fixedSize,
            maximumSize: maximumSize,
            enabledMouseCursor: enabledMouseCursor,
            disabledMouseCursor: disabledMouseCursor,
            side: side,
            shape: shape,
            visualDensity: visualDensity,
            tapTargetSize: tapTargetSize,
            animationDuration: animationDuration,
            enableFeedback: enableFeedback,
            alignment: alignment,
            splashFactory: splashFactory);
    }

    /// <summary>Flutter's `MenuItemButton.defaultStyleOf`.</summary>
    public ButtonStyle DefaultStyleOf(BuildContext context) => MenuButtonDefaults.M3(context);

    /// <summary>Flutter's `MenuItemButton.themeStyleOf`.</summary>
    public ButtonStyle? ThemeStyleOf(BuildContext context) => MenuButtonTheme.Of(context).Style;

    public override State CreateState() => new MenuItemButtonState();

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new FlagProperty("enabled", value: OnPressed != null, ifFalse: "DISABLED"));
        properties.Add(new DiagnosticsProperty<ButtonStyle?>(
            "style", Style, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IMenuSerializableShortcut?>(
            "shortcut", Shortcut, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<FocusNode?>(
            "focusNode", FocusNode, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new EnumProperty<Clip>("clipBehavior", ClipBehavior, defaultValue: Clip.None));
        properties.Add(new DiagnosticsProperty<WidgetStatesController?>(
            "statesController", StatesController, defaultValue: DiagnosticsDefaults.NullValue));
    }
}

internal sealed class MenuItemButtonState : State<MenuItemButton>
{
    // If a focus node isn't given to the widget, then we have to manage our own.
    private FocusNode? _internalFocusNode;
    private bool _isHovered;

    private FocusNode FocusNode => Widget.FocusNode ?? _internalFocusNode!;

    private MenuAnchorState? Anchor => MenuAnchorState.MaybeOf(Context);

    public override void InitState()
    {
        base.InitState();
        CreateInternalFocusNodeIfNeeded();
        FocusNode.AddListener(HandleFocusChange);
    }

    public override void Dispose()
    {
        FocusNode.RemoveListener(HandleFocusChange);
        _internalFocusNode?.Dispose();
        _internalFocusNode = null;
        base.Dispose();
    }

    public override void DidUpdateWidget(MenuItemButton oldWidget)
    {
        if (!ReferenceEquals(Widget.FocusNode, oldWidget.FocusNode))
        {
            (oldWidget.FocusNode ?? _internalFocusNode)?.RemoveListener(HandleFocusChange);
            if (Widget.FocusNode is not null)
            {
                _internalFocusNode?.Dispose();
                _internalFocusNode = null;
            }

            CreateInternalFocusNodeIfNeeded();
            FocusNode.AddListener(HandleFocusChange);
        }

        base.DidUpdateWidget(oldWidget);
    }

    public override Widget Build(BuildContext context)
    {
        // Since we don't want to use the theme style or default style from the TextButton, we merge the styles,
        // merging them in the right order when each type of style exists. Each "*StyleOf" function is only
        // called once.
        ButtonStyle mergedStyle = Widget.ThemeStyleOf(context)?.Merge(Widget.DefaultStyleOf(context))
                                  ?? Widget.DefaultStyleOf(context);
        if (Widget.Style is not null)
        {
            mergedStyle = Widget.Style.Merge(mergedStyle);
        }

        Widget child = new TextButton(
            onPressed: Widget.Enabled ? HandleSelect : null,
            onFocusChange: Widget.Enabled ? Widget.OnFocusChange : null,
            focusNode: FocusNode,
            style: mergedStyle,
            autofocus: Widget.Enabled && Widget.Autofocus,
            statesController: Widget.StatesController,
            clipBehavior: Widget.ClipBehavior,
            isSemanticButton: PlatformDefaults.IsWeb ? true : null,
            child: new MenuItemLabel(
                leadingIcon: Widget.LeadingIcon,
                shortcut: Widget.Shortcut,
                semanticsLabel: Widget.SemanticsLabel,
                trailingIcon: Widget.TrailingIcon,
                hasSubmenu: false,
                overflowAxis: Anchor?.Orientation ?? Widget.OverflowAxis,
                child: Widget.Child));

        if (MenuAcceleratorLabel.PlatformSupportsAccelerators && Widget.Enabled)
        {
            child = new MenuAcceleratorCallbackBinding(onInvoke: HandleSelect, child: child);
        }

        if (Widget.OnHover is not null || Widget.RequestFocusOnHover)
        {
            child = new MouseRegion(onHover: HandlePointerHover, onExit: HandlePointerExit, child: child);
        }

        return new MergeSemantics(child: child);
    }

    private void HandleFocusChange()
    {
        if (!FocusNode.HasPrimaryFocus)
        {
            // Close any child menus of this button's menu.
            MenuController.MaybeOf(Context)?.CloseChildren();
        }
    }

    private void HandlePointerExit(PointerExitEvent @event)
    {
        if (_isHovered)
        {
            Widget.OnHover?.Invoke(false);
            _isHovered = false;
        }
    }

    // TextButton.onHover and MouseRegion.onHover can't be used without triggering focus on scroll.
    private void HandlePointerHover(PointerHoverEvent @event)
    {
        if (!_isHovered)
        {
            _isHovered = true;
            Widget.OnHover?.Invoke(true);
            if (Widget.RequestFocusOnHover)
            {
                FocusNode.RequestFocus();

                // Without invalidating the focus policy, switching to directional focus may not originate at
                // this node.
                FocusTraversalGroup.Of(Context).InvalidateScopeData(FocusScope.Of(Context));
            }
        }
    }

    private void HandleSelect()
    {
        if (Widget.CloseOnActivate)
        {
            Anchor?.RootAnchor.MenuController.Close();
        }

        // Delay the call to onPressed until post-frame so that the focus is restored to what it was before the
        // menu was opened before the action is executed.
        SchedulerBinding.Instance.AddPostFrameCallback(
            _ =>
            {
                FocusManager.Instance.ApplyFocusChangesIfNeeded();
                Widget.OnPressed?.Invoke();
            },
            debugLabel: "MenuAnchor.onPressed");
    }

    private void CreateInternalFocusNodeIfNeeded()
    {
        if (Widget.FocusNode is null)
        {
            _internalFocusNode = new FocusNode();
            if (Constants.KDebugMode)
            {
                _internalFocusNode.DebugLabel = $"{nameof(MenuItemButton)}({Widget.Child})";
            }
        }
    }
}

/// <summary>A menu item that combines a <see cref="Checkbox"/> with a <see cref="MenuItemButton"/>.</summary>
/// <remarks>Dart parity source: material_ui/lib/src/menu_anchor.dart.</remarks>
public class CheckboxMenuButton : StatelessWidget
{
    public CheckboxMenuButton(
        bool? value,
        Action<bool?>? onChanged,
        Widget? child,
        bool tristate = false,
        bool isError = false,
        Action<bool>? onHover = null,
        Action<bool>? onFocusChange = null,
        FocusNode? focusNode = null,
        IMenuSerializableShortcut? shortcut = null,
        ButtonStyle? style = null,
        WidgetStatesController? statesController = null,
        Clip clipBehavior = Clip.None,
        Widget? trailingIcon = null,
        bool closeOnActivate = true,
        Key? key = null) : base(key)
    {
        Value = value;
        OnChanged = onChanged;
        Child = child;
        Tristate = tristate;
        IsError = isError;
        OnHover = onHover;
        OnFocusChange = onFocusChange;
        FocusNode = focusNode;
        Shortcut = shortcut;
        Style = style;
        StatesController = statesController;
        ClipBehavior = clipBehavior;
        TrailingIcon = trailingIcon;
        CloseOnActivate = closeOnActivate;
    }

    public bool? Value { get; }
    public Action<bool?>? OnChanged { get; }
    public Widget? Child { get; }
    public bool Tristate { get; }
    public bool IsError { get; }
    public Action<bool>? OnHover { get; }
    public Action<bool>? OnFocusChange { get; }
    public FocusNode? FocusNode { get; }
    public IMenuSerializableShortcut? Shortcut { get; }
    public ButtonStyle? Style { get; }
    public WidgetStatesController? StatesController { get; }
    public Clip ClipBehavior { get; }
    public Widget? TrailingIcon { get; }
    public bool CloseOnActivate { get; }
    public bool Enabled => OnChanged is not null;

    public override Widget Build(BuildContext context)
    {
        return new MenuItemButton(
            child: Child,
            onPressed: OnChanged is null ? null : HandleChanged,
            onHover: OnHover,
            onFocusChange: OnFocusChange,
            focusNode: FocusNode,
            shortcut: Shortcut,
            style: Style,
            statesController: StatesController,
            clipBehavior: ClipBehavior,
            leadingIcon: new ExcludeFocus(
                new IgnorePointer(
                    child: new ConstrainedBox(
                        new BoxConstraints(MaxWidth: Checkbox.Width, MaxHeight: Checkbox.Width),
                        new Checkbox(
                            value: Value,
                            onChanged: OnChanged,
                            tristate: Tristate,
                            isError: IsError)))),
            trailingIcon: TrailingIcon,
            closeOnActivate: CloseOnActivate,
            key: Key);
    }

    private void HandleChanged()
    {
        bool? nextValue = Value switch
        {
            false => true,
            true => Tristate ? null : false,
            null => false,
        };
        OnChanged!(nextValue);
    }
}

/// <summary>A menu item that combines a <see cref="Radio{T}"/> with a <see cref="MenuItemButton"/>.</summary>
/// <remarks>Dart parity source: material_ui/lib/src/menu_anchor.dart.</remarks>
public class RadioMenuButton<T> : StatelessWidget
{
    public RadioMenuButton(
        T value,
        T? groupValue,
        Action<T?>? onChanged,
        Widget? child,
        bool toggleable = false,
        Action<bool>? onHover = null,
        Action<bool>? onFocusChange = null,
        FocusNode? focusNode = null,
        IMenuSerializableShortcut? shortcut = null,
        ButtonStyle? style = null,
        WidgetStatesController? statesController = null,
        Clip clipBehavior = Clip.None,
        Widget? trailingIcon = null,
        bool closeOnActivate = true,
        Key? key = null) : base(key)
    {
        Value = value;
        GroupValue = groupValue;
        OnChanged = onChanged;
        Child = child;
        Toggleable = toggleable;
        OnHover = onHover;
        OnFocusChange = onFocusChange;
        FocusNode = focusNode;
        Shortcut = shortcut;
        Style = style;
        StatesController = statesController;
        ClipBehavior = clipBehavior;
        TrailingIcon = trailingIcon;
        CloseOnActivate = closeOnActivate;
    }

    public T Value { get; }
    public T? GroupValue { get; }
    public Action<T?>? OnChanged { get; }
    public Widget? Child { get; }
    public bool Toggleable { get; }
    public Action<bool>? OnHover { get; }
    public Action<bool>? OnFocusChange { get; }
    public FocusNode? FocusNode { get; }
    public IMenuSerializableShortcut? Shortcut { get; }
    public ButtonStyle? Style { get; }
    public WidgetStatesController? StatesController { get; }
    public Clip ClipBehavior { get; }
    public Widget? TrailingIcon { get; }
    public bool CloseOnActivate { get; }
    public bool Enabled => OnChanged is not null;

    public override Widget Build(BuildContext context)
    {
        return new MenuItemButton(
            child: Child,
            onPressed: OnChanged is null ? null : HandleChanged,
            onHover: OnHover,
            onFocusChange: OnFocusChange,
            focusNode: FocusNode,
            shortcut: Shortcut,
            style: Style,
            statesController: StatesController,
            clipBehavior: ClipBehavior,
            leadingIcon: new ExcludeFocus(
                new IgnorePointer(
                    child: new ConstrainedBox(
                        new BoxConstraints(MaxWidth: Checkbox.Width, MaxHeight: Checkbox.Width),
                        new Radio<T>(
                            value: Value,
                            groupValue: GroupValue,
                            onChanged: OnChanged,
                            toggleable: Toggleable)))),
            trailingIcon: TrailingIcon,
            closeOnActivate: CloseOnActivate,
            key: Key);
    }

    private void HandleChanged()
    {
        bool selected = EqualityComparer<T?>.Default.Equals(GroupValue, Value);
        OnChanged!(Toggleable && selected ? default : Value);
    }
}

/// <summary>A horizontal collection of top-level <see cref="SubmenuButton"/> controls.</summary>
/// <remarks>Dart parity source: material_ui/lib/src/menu_anchor.dart (MenuBar).</remarks>
public class MenuBar : StatelessWidget
{
    public MenuBar(
        IReadOnlyList<Widget> children,
        MenuStyle? style = null,
        Clip clipBehavior = Clip.None,
        MenuController? controller = null,
        Key? key = null) : base(key)
    {
        Children = children ?? throw new ArgumentNullException(nameof(children));
        Style = style;
        ClipBehavior = clipBehavior;
        Controller = controller;
    }

    public IReadOnlyList<Widget> Children { get; }
    public MenuStyle? Style { get; }
    public Clip ClipBehavior { get; }
    public MenuController? Controller { get; }

    public override Widget Build(BuildContext context)
    {
        DebugAssertions.Assert(WidgetsDebug.DebugCheckHasOverlay(context));
        return new MenuBarAnchor(
            controller: Controller,
            clipBehavior: ClipBehavior,
            style: Style,
            menuChildren: Children);
    }

    public override List<DiagnosticsNode> DebugDescribeChildren() =>
        [.. Children.Select(static child => child.ToDiagnosticsNode())];

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new DiagnosticsProperty<MenuStyle?>(
            "style", Style, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<Clip?>(
            "clipBehavior", ClipBehavior, defaultValue: DiagnosticsDefaults.NullValue));
    }
}

/// <summary>The anchor a <see cref="MenuBar"/> builds; its panel is the bar itself.</summary>
internal sealed class MenuBarAnchor : MenuAnchor
{
    public MenuBarAnchor(
        IReadOnlyList<Widget> menuChildren,
        MenuController? controller = null,
        Clip clipBehavior = Clip.None,
        MenuStyle? style = null,
        Key? key = null) : base(
        menuChildren: menuChildren,
        controller: controller,
        clipBehavior: clipBehavior,
        style: style,
        key: key)
    {
    }

    public override State CreateState() => new MenuBarAnchorState();
}

internal sealed class MenuBarAnchorState : MenuAnchorState
{
    private Dictionary<Type, FlutterAction>? _actions;

    private Dictionary<Type, FlutterAction> MenuActions => _actions ??= new Dictionary<Type, FlutterAction>
    {
        [typeof(DismissIntent)] = new DismissMenuAction(MenuController),
    };

    internal override Axis Orientation => Axis.Horizontal;

    public override Widget Build(BuildContext context)
    {
        Widget child = new Actions(
            actions: MenuActions,
            child: new Shortcuts(
                shortcuts: MenuConstants.TraversalShortcuts,
                child: new MenuPanel(
                    menuStyle: Widget.Style,
                    clipBehavior: Widget.ClipBehavior,
                    orientation: Orientation,
                    children: Widget.MenuChildren)));
        return new MenuAnchorScope(
            state: this,
            animationStatus: AnimationController.Status,
            child: new RawMenuAnchorGroup(
                controller: MenuController,
                child: new Builder(builder: groupContext =>
                {
                    bool isOpen = MenuController.MaybeIsOpenOf(groupContext) ?? false;
                    return new FocusScope(
                        focusScopeNode: MenuScopeNode,
                        skipTraversal: !isOpen,
                        canRequestFocus: isOpen,
                        descendantsAreFocusable: true,
                        child: new ExcludeFocus(excluding: !isOpen, child: child));
                })));
    }
}

/// <summary>A menu button that opens a nested vertical menu.</summary>
/// <remarks>Dart parity source: material_ui/lib/src/menu_anchor.dart (SubmenuButton).</remarks>
public class SubmenuButton : StatefulWidget
{
    public SubmenuButton(
        IReadOnlyList<Widget> menuChildren,
        Widget? child,
        Action<bool>? onHover = null,
        Action<bool>? onFocusChange = null,
        Action? onOpen = null,
        Action? onClose = null,
        MenuController? controller = null,
        ButtonStyle? style = null,
        MenuStyle? menuStyle = null,
        Offset? alignmentOffset = null,
        Clip clipBehavior = Clip.HardEdge,
        FocusNode? focusNode = null,
        WidgetStatesController? statesController = null,
        Widget? leadingIcon = null,
        Widget? trailingIcon = null,
        WidgetStateProperty<Widget?>? submenuIcon = null,
        bool useRootOverlay = false,
        TimeSpan? hoverOpenDelay = null,
        bool animated = false,
        Action<AnimationStatus>? onAnimationStatusChanged = null,
        Key? key = null) : base(key)
    {
        MenuChildren = menuChildren ?? throw new ArgumentNullException(nameof(menuChildren));
        Child = child;
        OnHover = onHover;
        OnFocusChange = onFocusChange;
        OnOpen = onOpen;
        OnClose = onClose;
        Controller = controller;
        Style = style;
        MenuStyle = menuStyle;
        AlignmentOffset = alignmentOffset;
        ClipBehavior = clipBehavior;
        FocusNode = focusNode;
        StatesController = statesController;
        LeadingIcon = leadingIcon;
        TrailingIcon = trailingIcon;
        SubmenuIcon = submenuIcon;
        UseRootOverlay = useRootOverlay;
        HoverOpenDelay = hoverOpenDelay ?? TimeSpan.Zero;
        Animated = animated;
        OnAnimationStatusChanged = onAnimationStatusChanged;
    }

    public IReadOnlyList<Widget> MenuChildren { get; }
    public Widget? Child { get; }
    public Action<bool>? OnHover { get; }
    public Action<bool>? OnFocusChange { get; }
    public Action? OnOpen { get; }
    public Action? OnClose { get; }
    public MenuController? Controller { get; }
    public ButtonStyle? Style { get; }
    public MenuStyle? MenuStyle { get; }
    public Offset? AlignmentOffset { get; }
    public Clip ClipBehavior { get; }
    public FocusNode? FocusNode { get; }
    public WidgetStatesController? StatesController { get; }
    public Widget? LeadingIcon { get; }
    public Widget? TrailingIcon { get; }
    public WidgetStateProperty<Widget?>? SubmenuIcon { get; }
    public bool UseRootOverlay { get; }
    public TimeSpan HoverOpenDelay { get; }
    public bool Animated { get; }
    public Action<AnimationStatus>? OnAnimationStatusChanged { get; }

    /// <summary>
    /// A static convenience method that constructs a submenu button <see cref="ButtonStyle"/> given simple values, as
    /// <see cref="TextButton.StyleFrom"/> does.
    /// </summary>
    public static ButtonStyle StyleFrom(
        Color? foregroundColor = null,
        Color? backgroundColor = null,
        Color? disabledForegroundColor = null,
        Color? disabledBackgroundColor = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        Color? iconColor = null,
        double? iconSize = null,
        Color? disabledIconColor = null,
        TextStyle? textStyle = null,
        Color? overlayColor = null,
        double? elevation = null,
        EdgeInsetsGeometry? padding = null,
        Size? minimumSize = null,
        Size? fixedSize = null,
        Size? maximumSize = null,
        MouseCursor? enabledMouseCursor = null,
        MouseCursor? disabledMouseCursor = null,
        BorderSide? side = null,
        OutlinedBorder? shape = null,
        VisualDensity? visualDensity = null,
        MaterialTapTargetSize? tapTargetSize = null,
        TimeSpan? animationDuration = null,
        bool? enableFeedback = null,
        AlignmentGeometry? alignment = null,
        InteractiveInkFeatureFactory? splashFactory = null)
    {
        return TextButton.StyleFrom(
            foregroundColor: foregroundColor,
            backgroundColor: backgroundColor,
            disabledForegroundColor: disabledForegroundColor,
            disabledBackgroundColor: disabledBackgroundColor,
            shadowColor: shadowColor,
            surfaceTintColor: surfaceTintColor,
            iconColor: iconColor,
            iconSize: iconSize,
            disabledIconColor: disabledIconColor,
            textStyle: textStyle,
            overlayColor: overlayColor,
            elevation: elevation,
            padding: padding,
            minimumSize: minimumSize,
            fixedSize: fixedSize,
            maximumSize: maximumSize,
            enabledMouseCursor: enabledMouseCursor,
            disabledMouseCursor: disabledMouseCursor,
            side: side,
            shape: shape,
            visualDensity: visualDensity,
            tapTargetSize: tapTargetSize,
            animationDuration: animationDuration,
            enableFeedback: enableFeedback,
            alignment: alignment,
            splashFactory: splashFactory);
    }

    /// <summary>Flutter's `SubmenuButton.defaultStyleOf`.</summary>
    public ButtonStyle DefaultStyleOf(BuildContext context) => MenuButtonDefaults.M3(context);

    /// <summary>Flutter's `SubmenuButton.themeStyleOf`.</summary>
    public ButtonStyle? ThemeStyleOf(BuildContext context) => MenuButtonTheme.Of(context).Style;

    public override State CreateState() => new SubmenuButtonState();

    public override List<DiagnosticsNode> DebugDescribeChildren() =>
        [.. MenuChildren.Select(static child => child.ToDiagnosticsNode())];

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new DiagnosticsProperty<FocusNode?>("focusNode", FocusNode));
        properties.Add(new DiagnosticsProperty<MenuStyle?>(
            "menuStyle", MenuStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<Offset?>("alignmentOffset", AlignmentOffset));
        properties.Add(new EnumProperty<Clip>("clipBehavior", ClipBehavior));
    }
}

internal sealed class SubmenuButtonState : State<SubmenuButton>
{
    private readonly LabeledGlobalKey<MenuAnchorState> _anchorKey = new(null);
    private Dictionary<Type, FlutterAction>? _actions;
    private bool _waitingToFocusMenu;
    private bool _isOpenOnFocusEnabled = true;
    private MenuController? _internalMenuController;
    private FocusNode? _internalFocusNode;
    private bool _isHovered;
    private AnimationStatus _animationStatus = AnimationStatus.Dismissed;
    private Timer? _hoverOpenTimer;

    private Dictionary<Type, FlutterAction> MenuActions => _actions ??= new Dictionary<Type, FlutterAction>
    {
        [typeof(DirectionalFocusIntent)] = new SubmenuDirectionalFocusAction(submenu: this),
    };

    internal MenuController MenuController => Widget.Controller ?? _internalMenuController!;

    internal MenuAnchorState? Parent => MenuAnchorState.MaybeOf(Context);

    internal MenuAnchorState? AnchorState => _anchorKey.CurrentState;

    internal FocusNode ButtonFocusNode => Widget.FocusNode ?? _internalFocusNode!;

    private bool Enabled => Widget.MenuChildren.Count > 0;

    public override void InitState()
    {
        base.InitState();
        if (Widget.FocusNode is null)
        {
            CreateInternalFocusNode();
        }

        if (Widget.Controller is null)
        {
            _internalMenuController = new MenuController();
        }

        ButtonFocusNode.AddListener(HandleFocusChange);
    }

    public override void DidChangeDependencies()
    {
        base.DidChangeDependencies();
        DebugAssertions.Assert(DebugValidateHoverOpenDelay());
    }

    public override void Dispose()
    {
        ClearHoverOpenTimer();
        ButtonFocusNode.RemoveListener(HandleFocusChange);
        _internalFocusNode?.Dispose();
        _internalFocusNode = null;
        base.Dispose();
    }

    public override void DidUpdateWidget(SubmenuButton oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        DebugAssertions.Assert(DebugValidateHoverOpenDelay());
        if (!ReferenceEquals(Widget.FocusNode, oldWidget.FocusNode))
        {
            if (oldWidget.FocusNode is null)
            {
                _internalFocusNode?.RemoveListener(HandleFocusChange);
                _internalFocusNode?.Dispose();
                _internalFocusNode = null;
            }
            else
            {
                oldWidget.FocusNode.RemoveListener(HandleFocusChange);
            }

            if (Widget.FocusNode is null)
            {
                CreateInternalFocusNode();
            }

            ButtonFocusNode.AddListener(HandleFocusChange);
        }

        if (!ReferenceEquals(Widget.Controller, oldWidget.Controller))
        {
            _internalMenuController = oldWidget.Controller is null ? null : new MenuController();
        }
    }

    private void CreateInternalFocusNode()
    {
        _internalFocusNode ??= new FocusNode();
        if (Constants.KDebugMode)
        {
            _internalFocusNode.DebugLabel = $"{nameof(SubmenuButton)}({Widget.Child})";
        }
    }

    public override Widget Build(BuildContext context)
    {
        Offset menuPaddingOffset = Widget.AlignmentOffset ?? Offset.Zero;
        EdgeInsets menuPadding = ComputeMenuPadding(context);
        Axis orientation = Parent?.Orientation ?? Axis.Vertical;

        // Move the submenu over by the size of the menu padding, so that the first menu item aligns with the
        // submenu button that opens it.
        menuPaddingOffset += (orientation, Directionality.Of(context)) switch
        {
            (Axis.Horizontal, TextDirection.Rtl) => new Offset(menuPadding.Right, 0),
            (Axis.Horizontal, TextDirection.Ltr) => new Offset(-menuPadding.Left, 0),
            _ => new Offset(0, -menuPadding.Top),
        };
        var states = new HashSet<WidgetState>();
        if (!Enabled)
        {
            states.Add(WidgetState.Disabled);
        }

        if (_isHovered)
        {
            states.Add(WidgetState.Hovered);
        }

        if (ButtonFocusNode.HasFocus)
        {
            states.Add(WidgetState.Focused);
        }

        // The default icon switches automatically with the text direction.
        Widget submenuIcon = Widget.SubmenuIcon?.Resolve(states)
                             ?? MenuTheme.Of(context).SubmenuIcon?.Resolve(states)
                             ?? new Icon(Icons.ArrowRight, size: MenuConstants.DefaultSubmenuIconSize);

        return new Actions(
            actions: MenuActions,
            child: new MenuAnchor(
                key: _anchorKey,
                onAnimationStatusChanged: HandleAnimationStatusChanged,
                controller: MenuController,
                childFocusNode: ButtonFocusNode,
                alignmentOffset: menuPaddingOffset,
                clipBehavior: Widget.ClipBehavior,
                onClose: HandleClose,
                onOpen: HandleOpen,
                style: Widget.MenuStyle,
                useRootOverlay: Widget.UseRootOverlay,
                animated: Widget.Animated,
                builder: (anchorContext, controller, child) =>
                    BuildAnchorChild(anchorContext, controller, child, submenuIcon),
                menuChildren: Widget.MenuChildren,
                child: Widget.Child));
    }

    /// <summary>The closure Dart's `_SubmenuButtonState.build` passes as `MenuAnchor.builder`.</summary>
    private Widget BuildAnchorChild(BuildContext context, MenuController controller, Widget? child, Widget submenuIcon)
    {
        // Since we don't want to use the theme style or default style from the TextButton, we merge the styles,
        // merging them in the right order when each type of style exists. Each "*StyleOf" function is only
        // called once.
        ButtonStyle mergedStyle = Widget.ThemeStyleOf(context)?.Merge(Widget.DefaultStyleOf(context))
                                  ?? Widget.DefaultStyleOf(context);
        mergedStyle = Widget.Style?.Merge(mergedStyle) ?? mergedStyle;

        void ToggleShowMenu()
        {
            if (!Mounted)
            {
                return;
            }

            if (_animationStatus.IsForwardOrCompleted())
            {
                controller.Close();
            }
            else
            {
                controller.Open();
            }
        }

        void HandlePointerExit(PointerExitEvent @event)
        {
            if (_isHovered)
            {
                Widget.OnHover?.Invoke(false);
                _isHovered = false;
                ClearHoverOpenTimer();
            }
        }

        // MouseRegion.onEnter and TextButton.onHover are called if a button is hovered after scrolling. This
        // interferes with focus traversal and scroll position. MouseRegion.onHover avoids this issue.
        void HandlePointerHover(PointerHoverEvent @event)
        {
            if (!_isHovered)
            {
                _isHovered = true;
                Widget.OnHover?.Invoke(true);
                MenuAnchorState root = MenuAnchorState.MaybeOf(context)!.RootAnchor;

                // Don't open the root menu bar menus on hover unless a sibling menu is already open. This means
                // that the user has to first click to open a menu on the menu bar before hovering allows them to
                // traverse it.
                if (Parent?.Orientation == Axis.Horizontal && !root.MenuController.IsOpen)
                {
                    return;
                }

                if (ButtonFocusNode.HasPrimaryFocus)
                {
                    ClearHoverOpenTimer();
                    MaybeOpenMenuOnHoverOrFocus();
                }
                else
                {
                    ButtonFocusNode.RequestFocus();
                }
            }
        }

        child = new MergeSemantics(
            child: new Semantics(
                expanded: Enabled && _animationStatus.IsForwardOrCompleted(),
                child: new TextButton(
                    style: mergedStyle,
                    focusNode: ButtonFocusNode,
                    onFocusChange: Enabled ? Widget.OnFocusChange : null,
                    onPressed: Enabled ? ToggleShowMenu : null,
                    isSemanticButton: PlatformDefaults.IsWeb ? true : null,
                    child: new MenuItemLabel(
                        leadingIcon: Widget.LeadingIcon,
                        trailingIcon: Widget.TrailingIcon,
                        hasSubmenu: true,
                        showDecoration: (Parent?.Orientation ?? Axis.Horizontal) == Axis.Vertical,
                        submenuIcon: submenuIcon,
                        child: child))));

        if (!Enabled)
        {
            return child;
        }

        child = new MouseRegion(onHover: HandlePointerHover, onExit: HandlePointerExit, child: child);

        if (MenuAcceleratorLabel.PlatformSupportsAccelerators)
        {
            return new MenuAcceleratorCallbackBinding(onInvoke: ToggleShowMenu, hasSubmenu: true, child: child);
        }

        return child;
    }

    private void HandleAnimationStatusChanged(AnimationStatus status)
    {
        SetState(() => _animationStatus = status);
        Widget.OnAnimationStatusChanged?.Invoke(status);
    }

    private void HandleClose()
    {
        // After closing the children of this submenu, this submenu button will regain focus. Because submenu
        // buttons open on focus, this submenu will immediately reopen. To prevent this from happening, we prevent
        // focus on SubmenuButtons that do not already have focus using the _isOpenOnFocusEnabled flag. This flag
        // is reset after one frame.
        if (!ButtonFocusNode.HasFocus)
        {
            _isOpenOnFocusEnabled = false;
            SchedulerBinding.Instance.AddPostFrameCallback(
                _ =>
                {
                    FocusManager.Instance.ApplyFocusChangesIfNeeded();
                    _isOpenOnFocusEnabled = true;
                },
                debugLabel: "MenuAnchor.preventOpenOnFocus");
        }

        Widget.OnClose?.Invoke();
    }

    private void HandleOpen()
    {
        if (!_waitingToFocusMenu)
        {
            SchedulerBinding.Instance.AddPostFrameCallback(
                _ =>
                {
                    if (Mounted)
                    {
                        ButtonFocusNode.RequestFocus();
                        _waitingToFocusMenu = false;
                    }
                },
                debugLabel: "MenuAnchor.focus");
            _waitingToFocusMenu = true;
        }

        // Rebuild with updated controller.IsOpen value.
        SetState(static () => { });
        Widget.OnOpen?.Invoke();
    }

    private EdgeInsets ComputeMenuPadding(BuildContext context)
    {
        WidgetStateProperty<EdgeInsetsGeometry?> insets = Widget.MenuStyle?.Padding
                                                          ?? MenuTheme.Of(context).Style?.Padding
                                                          ?? new MenuDefaultsM3(context).Padding!;
        return insets
            .Resolve(Widget.StatesController?.Value ?? new HashSet<WidgetState>())!
            .Value
            .Resolve(Directionality.Of(context));
    }

    private void HandleFocusChange()
    {
        ClearHoverOpenTimer();
        if (!ButtonFocusNode.HasPrimaryFocus)
        {
            if (!AnchorState!.MenuScopeNode.HasFocus && _animationStatus.IsForwardOrCompleted())
            {
                MenuController.Close();
            }

            return;
        }

        MaybeOpenMenuOnHoverOrFocus();
    }

    private void MaybeOpenMenuOnHoverOrFocus()
    {
        if (!_isOpenOnFocusEnabled)
        {
            return;
        }

        if (MenuController.IsOpen)
        {
            if (_animationStatus != AnimationStatus.Reverse)
            {
                // If the menu isn't closing, there's no reason to reopen it.
                return;
            }

            if (_isHovered)
            {
                // If the button is hovered, avoid reopening the menu that the user deliberately closed.
                return;
            }

            if (Parent?.Orientation == Axis.Horizontal)
            {
                // Top-level (horizontal) buttons in a menubar will try to reopen when closed, since focus
                // returns to their button.
                return;
            }
        }

        if (Widget.HoverOpenDelay == TimeSpan.Zero)
        {
            MenuController.Open();
            return;
        }

        // The menu controller could change, so this can't be a method group.
        _hoverOpenTimer = new Timer(Widget.HoverOpenDelay, () => MenuController.Open());
    }

    private void ClearHoverOpenTimer()
    {
        _hoverOpenTimer?.Cancel();
        _hoverOpenTimer = null;
    }

    private bool DebugValidateHoverOpenDelay()
    {
        if (Parent?.Orientation == Axis.Horizontal && Widget.HoverOpenDelay > TimeSpan.Zero)
        {
            throw new FlutterError([
                new ErrorSummary(
                    "A non-zero hoverOpenDelay was used in a top-level SubmenuButton situated in a MenuBar."),
                new ErrorDescription(
                    "MenuBar children can only be opened by hover if a sibling SubmenuButton is already open. When "
                    + "the hoverOpenDelay for a SubmenuButton is longer than the closing animation of a sibling "
                    + "SubmenuButton, that sibling will close before this SubmenuButton begins opening, leading to "
                    + "this SubmenuButton never opening."),
                Context.DescribeElement("The affected SubmenuButton is"),
            ]);
        }

        return true;
    }
}

/// <summary>Flutter's `_SubmenuDirectionalFocusAction`: arrow keys traverse, open and close submenus.</summary>
internal sealed class SubmenuDirectionalFocusAction(SubmenuButtonState submenu) : DirectionalFocusAction
{
    private MenuAnchorState? Parent => submenu.Parent;

    private MenuAnchorState? AnchorState => submenu.AnchorState;

    private MenuController Controller => submenu.MenuController;

    private Axis? Orientation => Parent?.Orientation;

    private bool IsSubmenu => submenu.ButtonFocusNode.HasPrimaryFocus;

    private FocusNode Button => submenu.ButtonFocusNode;

    public override object? Invoke(DirectionalFocusIntent intent)
    {
        TextDirection directionality = Directionality.Of(submenu.Context);
        switch (Orientation, directionality, intent.Direction)
        {
            case (Axis.Horizontal, TextDirection.Ltr, TraversalDirection.Left):
            case (Axis.Horizontal, TextDirection.Rtl, TraversalDirection.Right):
                // Focus this MenuBar SubmenuButton, then move focus to the previous focusable MenuBar item.
                Button.RequestFocus();
                Button.PreviousFocus();
                return null;
            case (Axis.Horizontal, TextDirection.Ltr, TraversalDirection.Right):
            case (Axis.Horizontal, TextDirection.Rtl, TraversalDirection.Left):
                // Focus this MenuBar SubmenuButton, then move focus to the next focusable MenuBar item.
                Button.RequestFocus();
                Button.NextFocus();
                return null;
            case (Axis.Horizontal, _, TraversalDirection.Down):
                if (IsSubmenu)
                {
                    // If this is a top-level (horizontal) button in a menubar, focus the first item in this
                    // button's submenu.
                    AnchorState?.FocusFirstMenuItem();
                    return null;
                }

                break;
            case (Axis.Horizontal, _, TraversalDirection.Up):
                if (IsSubmenu)
                {
                    // If this is a top-level (horizontal) button in a menubar, focus the last item in this
                    // button's submenu. This makes navigating into upward-oriented submenus more intuitive.
                    AnchorState?.FocusLastMenuItem();
                    return null;
                }

                break;
            case (Axis.Vertical, TextDirection.Ltr, TraversalDirection.Left):
            case (Axis.Vertical, TextDirection.Rtl, TraversalDirection.Right):
                if (Parent?.AnchorParent?.Orientation == Axis.Horizontal)
                {
                    if (IsSubmenu)
                    {
                        FocusNode? parentButton = Parent!.Widget.ChildFocusNode;
                        parentButton?.RequestFocus();
                        parentButton?.PreviousFocus();
                    }
                    else
                    {
                        // MenuBar SubmenuButton => SubmenuButton => child
                        // Focus the parent SubmenuButton anchor attached to this child.
                        AnchorState?.FocusButton();
                    }
                }
                else
                {
                    if (IsSubmenu)
                    {
                        if (Parent?.AnchorParent is null)
                        {
                            // Moving in the closing direction while focused on a SubmenuButton within a root
                            // MenuAnchor menu should not close the menu.
                            return null;
                        }

                        Parent.FocusButton();
                        Parent.MenuController.Close();
                    }
                    else
                    {
                        // If focus is not on a submenu button, closing the anchor this item presides in will
                        // close the menu and focus the anchor button.
                        Controller.Close();
                    }
                }

                return null;
            case (Axis.Vertical, TextDirection.Ltr, TraversalDirection.Right) when IsSubmenu:
            case (Axis.Vertical, TextDirection.Rtl, TraversalDirection.Left) when IsSubmenu:
                if (Controller.IsOpen)
                {
                    AnchorState?.FocusFirstMenuItem();
                }
                else
                {
                    Controller.Open();
                    SchedulerBinding.Instance.AddPostFrameCallback(_ =>
                    {
                        if (Controller.IsOpen)
                        {
                            AnchorState?.FocusFirstMenuItem();
                        }
                    });
                }

                return null;
        }

        Actions.MaybeInvoke(submenu.Context, intent);
        return null;
    }
}

/// <summary>Flutter's `_MenuLayout`: places an open menu panel relative to its anchor.</summary>
internal sealed class MenuLayout : SingleChildLayoutDelegate
{
    public MenuLayout(
        Rect anchorRect,
        TextDirection textDirection,
        AlignmentGeometry alignment,
        Offset alignmentOffset,
        Offset? menuPosition,
        EdgeInsetsGeometry menuPadding,
        Axis orientation,
        Axis parentOrientation,
        EdgeInsetsGeometry reservedPadding,
        IReadOnlySet<Rect> avoidBounds,
        double heightFactor,
        MediaQueryData mediaQueryData)
    {
        AnchorRect = anchorRect;
        TextDirection = textDirection;
        Alignment = alignment;
        AlignmentOffset = alignmentOffset;
        MenuPosition = menuPosition;
        MenuPadding = menuPadding;
        Orientation = orientation;
        ParentOrientation = parentOrientation;
        ReservedPadding = reservedPadding;
        AvoidBounds = avoidBounds;
        HeightFactor = heightFactor;
        MediaQueryData = mediaQueryData;
    }

    /// <summary>The anchor's rect, relative to the overlay the menu is placed in.</summary>
    public Rect AnchorRect { get; }

    public TextDirection TextDirection { get; }

    public AlignmentGeometry Alignment { get; }

    public Offset AlignmentOffset { get; }

    /// <summary>The position passed to <see cref="MenuController.Open"/>, if any.</summary>
    public Offset? MenuPosition { get; }

    /// <summary>The menu panel's own padding. Only <see cref="ShouldRelayout"/> reads it, as in Dart.</summary>
    public EdgeInsetsGeometry MenuPadding { get; }

    public Axis Orientation { get; }

    public Axis ParentOrientation { get; }

    public EdgeInsetsGeometry ReservedPadding { get; }

    /// <summary>The rectangles that we should avoid overlapping: unusable screen area.</summary>
    public IReadOnlySet<Rect> AvoidBounds { get; }

    /// <summary>The fraction of the panel's full height that is currently revealed.</summary>
    public double HeightFactor { get; }

    /// <summary>
    /// Used to ensure the menu is positioned within the safe area and respects view insets such as the software
    /// keyboard.
    /// </summary>
    public MediaQueryData MediaQueryData { get; }

    public override BoxConstraints GetConstraintsForChild(BoxConstraints constraints)
    {
        return BoxConstraints.Loose(constraints.Biggest).Deflate(ReservedPadding);
    }

    public override Offset GetPositionForChild(Size size, Size childSize)
    {
        Rect overlayRect = MediaQueryData.Padding.DeflateRect(
            MediaQueryData.ViewInsets.DeflateRect(Offset.Zero & size));

        // Position the menu using its *unfolded* height so a growing panel does not slide across
        // the screen while it opens.
        double unconstrainedHeight = HeightFactor > 0.01 ? childSize.Height / HeightFactor : 0.0;
        double childHeightEstimate = Math.Min(unconstrainedHeight, size.Height);
        var childSizeEstimate = new Size(childSize.Width, childHeightEstimate);
        Offset finalPosition = PositionChild(childSizeEstimate, overlayRect);

        if (MenuPosition.HasValue)
        {
            return finalPosition;
        }

        bool growsUp = finalPosition.Dy + childSizeEstimate.Height <= AnchorRect.Center.Dy;
        if (growsUp)
        {
            return new Offset(finalPosition.Dx, finalPosition.Dy + (childHeightEstimate - childSize.Height));
        }

        var initialPosition = new Offset(finalPosition.Dx, AnchorRect.Bottom);
        return Offset.Lerp(initialPosition, finalPosition, HeightFactor);
    }

    public override bool ShouldRelayout(SingleChildLayoutDelegate oldDelegate)
    {
        if (oldDelegate is not MenuLayout oldLayout)
        {
            return true;
        }

        return AnchorRect != oldLayout.AnchorRect
               || TextDirection != oldLayout.TextDirection
               || Alignment != oldLayout.Alignment
               || AlignmentOffset != oldLayout.AlignmentOffset
               || MenuPosition != oldLayout.MenuPosition
               || MenuPadding != oldLayout.MenuPadding
               || Orientation != oldLayout.Orientation
               || ParentOrientation != oldLayout.ParentOrientation
               || ReservedPadding != oldLayout.ReservedPadding
               || HeightFactor != oldLayout.HeightFactor
               || !AvoidBounds.SetEquals(oldLayout.AvoidBounds);
    }

    private Offset PositionChild(Size childSize, Rect overlayRect)
    {
        double x;
        double y;
        if (!MenuPosition.HasValue)
        {
            Alignment resolved = Alignment.Resolve(TextDirection);
            Offset desiredPosition = resolved.WithinRect(AnchorRect);
            Offset directionalOffset = Alignment.IsDirectional && TextDirection == TextDirection.Rtl
                ? new Offset(-AlignmentOffset.Dx, AlignmentOffset.Dy)
                : AlignmentOffset;
            x = desiredPosition.Dx + directionalOffset.Dx;
            y = desiredPosition.Dy + directionalOffset.Dy;
            if (TextDirection == TextDirection.Rtl)
            {
                x -= childSize.Width;
            }
        }
        else
        {
            x = MenuPosition.Value.Dx + AnchorRect.Left;
            y = MenuPosition.Value.Dy + AnchorRect.Top;
        }

        List<Rect> subScreens = DisplayFeatureSubScreen.SubScreensInBounds(overlayRect, AvoidBounds);
        Rect allowedRect = ClosestScreen(subScreens, AnchorRect.Center);

        bool OffLeftSide(double value) => value < allowedRect.Left;
        bool OffRightSide(double value) => value + childSize.Width > allowedRect.Right;
        bool OffTop(double value) => value < allowedRect.Top;
        bool OffBottom(double value) => value + childSize.Height > allowedRect.Bottom;

        if (childSize.Width >= allowedRect.Width)
        {
            x = allowedRect.Left;
        }
        else if (OffLeftSide(x))
        {
            if (ParentOrientation != Orientation)
            {
                x = allowedRect.Left;
            }
            else
            {
                double newX = AnchorRect.Right + AlignmentOffset.Dx;
                x = !OffRightSide(newX) ? newX : allowedRect.Left;
            }
        }
        else if (OffRightSide(x))
        {
            if (ParentOrientation != Orientation)
            {
                x = allowedRect.Right - childSize.Width;
            }
            else
            {
                double newX = AnchorRect.Left - childSize.Width - AlignmentOffset.Dx;
                x = !OffLeftSide(newX) ? newX : allowedRect.Right - childSize.Width;
            }
        }

        if (childSize.Height >= allowedRect.Height)
        {
            y = allowedRect.Top;
        }
        else if (OffTop(y))
        {
            double newY = AnchorRect.Bottom;
            y = !OffBottom(newY) ? newY : allowedRect.Top;
        }
        else if (OffBottom(y))
        {
            double newY = AnchorRect.Top - childSize.Height;
            if (!OffTop(newY))
            {
                y = ParentOrientation == Axis.Horizontal ? newY - AlignmentOffset.Dy : newY;
            }
            else
            {
                y = allowedRect.Bottom - childSize.Height;
            }
        }

        return new Offset(x, y);
    }

    private static Rect ClosestScreen(IReadOnlyList<Rect> screens, Offset point)
    {
        Rect closest = screens[0];
        foreach (Rect screen in screens)
        {
            if ((screen.Center - point).Distance < (closest.Center - point).Distance)
            {
                closest = screen;
            }
        }

        return closest;
    }
}
