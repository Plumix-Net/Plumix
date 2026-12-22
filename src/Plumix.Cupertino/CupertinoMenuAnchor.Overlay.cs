using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Cupertino;

// Dart parity source: cupertino_ui/lib/src/menu_anchor.dart

/// <summary>Dart parity source: <c>_MenuOverlay</c>.</summary>
internal sealed class CupertinoMenuOverlay : StatefulWidget
{
    public CupertinoMenuOverlay(
        IReadOnlyList<Widget> children,
        FocusScopeNode focusScopeNode,
        bool consumeOutsideTaps,
        bool constrainCrossAxis,
        BoxConstraints? constraints,
        Size overlaySize,
        EdgeInsetsGeometry overlayPadding,
        Rect anchorRect,
        Offset? anchorPosition,
        object tapRegionGroupId,
        Animation<double> visibilityAnimation,
        IValueListenable<double> swipeDistanceListenable,
        Key? key = null) : base(key)
    {
        Children = children;
        FocusScopeNode = focusScopeNode;
        ConsumeOutsideTaps = consumeOutsideTaps;
        ConstrainCrossAxis = constrainCrossAxis;
        Constraints = constraints;
        OverlaySize = overlaySize;
        OverlayPadding = overlayPadding;
        AnchorRect = anchorRect;
        AnchorPosition = anchorPosition;
        TapRegionGroupId = tapRegionGroupId;
        VisibilityAnimation = visibilityAnimation;
        SwipeDistanceListenable = swipeDistanceListenable;
    }

    public IReadOnlyList<Widget> Children { get; }

    public FocusScopeNode FocusScopeNode { get; }

    public bool ConsumeOutsideTaps { get; }

    public bool ConstrainCrossAxis { get; }

    public BoxConstraints? Constraints { get; }

    public Size OverlaySize { get; }

    public EdgeInsetsGeometry OverlayPadding { get; }

    public Rect AnchorRect { get; }

    public Offset? AnchorPosition { get; }

    public object TapRegionGroupId { get; }

    public Animation<double> VisibilityAnimation { get; }

    public IValueListenable<double> SwipeDistanceListenable { get; }

    public override State CreateState() => new CupertinoMenuOverlayState();
}

/// <summary>Dart parity source: <c>_MenuOverlayState</c>.</summary>
internal sealed class CupertinoMenuOverlayState : State<CupertinoMenuOverlay>, WidgetsBindingObserver
{
    private static readonly Offset KAttachmentOffset = new(0.0, 8.0);

    private static readonly IReadOnlyDictionary<ShortcutActivator, Intent> KMenuTraversalShortcuts =
        new Dictionary<ShortcutActivator, Intent>
        {
            [new SingleActivator(LogicalKeyboardKey.ArrowUp)] = new CupertinoMenuFocusUpIntent(),
            [new SingleActivator(LogicalKeyboardKey.ArrowDown)] = new CupertinoMenuFocusDownIntent(),
            [new SingleActivator(LogicalKeyboardKey.Home)] = new CupertinoMenuFocusFirstIntent(),
            [new SingleActivator(LogicalKeyboardKey.End)] = new CupertinoMenuFocusLastIntent(),
        };

    private static readonly IReadOnlyDictionary<Type, FlutterAction> KActions =
        new Dictionary<Type, FlutterAction>
        {
            [typeof(CupertinoMenuFocusDownIntent)] = new CupertinoMenuFocusDownAction(),
            [typeof(CupertinoMenuFocusUpIntent)] = new CupertinoMenuFocusUpAction(),
            [typeof(CupertinoMenuFocusFirstIntent)] = new CupertinoMenuFocusFirstAction(),
            [typeof(CupertinoMenuFocusLastIntent)] = new CupertinoMenuFocusLastAction(),
        };

    private readonly ScrollController _scrollController = new();
    private readonly ProxyAnimation _scaleAnimation = new();
    private readonly ProxyAnimation _fadeAnimation = new();
    private readonly ProxyAnimation _sizeAnimation = new();
    private AnimationController _swipeAnimationController = null!;
    private Alignment _attachmentPointAlignment;
    private Offset _attachmentPoint;
    private Alignment _menuAlignment;
    private IReadOnlyList<Widget> _children = [];
    private TextDirection? _textDirection;
    private double _swipeTargetDistance;
    private double _swipeCurrentDistance;
    private double _swipeVelocity;
    private Ticker? _swipeTicker;

    private CupertinoMenuOverlay Current => (CupertinoMenuOverlay)StateWidget;

    internal Animation<double> ScaleAnimation => _scaleAnimation;

    internal Animation<double> FadeAnimation => _fadeAnimation;

    internal Animation<double> SizeAnimation => _sizeAnimation;

    public override void InitState()
    {
        WidgetsBinding.Instance.AddObserver(this);
        _swipeAnimationController = AnimationController.Unbounded(value: 1.0, vsync: this);
        Current.SwipeDistanceListenable.AddListener(HandleSwipeDistanceChanged);
        ResolveChildren();
    }

    public override void DidChangeDependencies()
    {
        TextDirection newTextDirection = Directionality.Of(Context);
        if (_textDirection != newTextDirection)
        {
            _textDirection = newTextDirection;
            ResolvePosition();
        }

        ResolveMotion();
    }

    public override void DidUpdateWidget(CupertinoMenuOverlay oldWidget)
    {
        var previous = (CupertinoMenuOverlay)oldWidget;
        if (!ReferenceEquals(previous.SwipeDistanceListenable, Current.SwipeDistanceListenable))
        {
            previous.SwipeDistanceListenable.RemoveListener(HandleSwipeDistanceChanged);
            Current.SwipeDistanceListenable.AddListener(HandleSwipeDistanceChanged);
        }

        if (!ReferenceEquals(previous.VisibilityAnimation, Current.VisibilityAnimation))
        {
            ResolveMotion();
        }

        if (previous.AnchorRect != Current.AnchorRect
            || previous.AnchorPosition != Current.AnchorPosition
            || previous.OverlaySize != Current.OverlaySize)
        {
            ResolvePosition();
        }

        if (!ReferenceEquals(previous.Children, Current.Children))
        {
            ResolveChildren();
        }
    }

    public void DidChangeAccessibilityFeatures() => ResolveMotion();

    public override Widget Build(BuildContext context)
    {
        BoxConstraints constraints;
        if (Current.Constraints is { } explicitConstraints)
        {
            constraints = explicitConstraints;
        }
        else
        {
            bool isLargeTextModeEnabled = CupertinoMenuMetrics.LargeTextModeEnabled(context);
            double screenWidth = MediaQuery.WidthOf(context);
            CupertinoMenuWidth menuWidth = CupertinoMenuWidths.FromScreenWidth(
                screenWidth,
                isLargeTextModeEnabled);
            constraints = BoxConstraints.TightFor(width: menuWidth.Points());
        }

        Widget panel = new AnimatedBuilder(
            animation: _sizeAnimation,
            builder: BuildAlign,
            child: new Semantics(
                explicitChildNodes: true,
                scopesRoute: true,
                child: new ConstrainedBox(
                    constraints,
                    new SingleChildScrollView(
                        clipBehavior: Clip.None,
                        child: new Column(
                            mainAxisSize: MainAxisSize.Min,
                            children: _children)))));
        panel = new CupertinoPopupSurface(child: panel);
        panel = new FadeTransition(
            opacity: _fadeAnimation,
            alwaysIncludeSemantics: true,
            child: panel);
        panel = new CustomPaint(
            painter: new CupertinoMenuShadowPainter(
                CupertinoTheme.MaybeBrightnessOf(context) ?? Brightness.Light,
                _fadeAnimation),
            child: panel);
        panel = new FocusScope(
            focusScopeNode: Current.FocusScopeNode,
            descendantsAreFocusable: true,
            descendantsAreTraversable: true,
            canRequestFocus: true,
            child: panel);
        panel = new Shortcuts(shortcuts: KMenuTraversalShortcuts, child: panel);
        panel = new Actions(actions: KActions, child: panel);
        panel = new TapRegion(
            groupId: Current.TapRegionGroupId,
            consumeOutsideTaps: Current.ConsumeOutsideTaps,
            onTapOutside: HandleOutsideTap,
            child: panel);
        panel = new CupertinoMenuSwipeSurface(child: panel);

        if (!Current.ConstrainCrossAxis)
        {
            panel = new UnconstrainedBox(
                clipBehavior: Clip.HardEdge,
                alignment: AlignmentDirectional.CenterStart,
                constrainedAxis: Axis.Vertical,
                child: panel);
        }

        EdgeInsets overlayPadding = Current.OverlayPadding.Resolve(_textDirection);

        Widget layout = new ValueListenableBuilder<double>(
            valueListenable: _sizeAnimation,
            child: panel,
            builder: (builderContext, value, child) => new CustomSingleChildLayout(
                layoutDelegate: new CupertinoMenuLayoutDelegate(
                    anchorRect: Current.AnchorPosition.HasValue
                        ? (_attachmentPoint & new Size())
                        : Current.AnchorRect,
                    attachmentPoint: _attachmentPoint,
                    avoidBounds: MediaQuery.MaybeDisplayFeaturesOf(builderContext) is { } displayFeatures
                        ? AvoidBounds(displayFeatures)
                        : [],
                    heightFactor: value,
                    menuAlignment: _menuAlignment,
                    overlayPadding: overlayPadding),
                child: child));
        layout = new ScaleTransition(
            scale: _scaleAnimation,
            alignment: _attachmentPointAlignment,
            child: layout);
        return new ConstrainedBox(BoxConstraints.Loose(Current.OverlaySize), layout);
    }

    public override void Dispose()
    {
        _scrollController.Dispose();
        Current.SwipeDistanceListenable.RemoveListener(HandleSwipeDistanceChanged);
        _swipeTicker?.Stop();
        _swipeTicker?.Dispose();
        _swipeAnimationController.Stop();
        _swipeAnimationController.Dispose();
        _scaleAnimation.Parent = null;
        _fadeAnimation.Parent = null;
        _sizeAnimation.Parent = null;
        WidgetsBinding.Instance.RemoveObserver(this);

        base.Dispose();
    }

    /// <summary>Dart parity source: <c>_MenuOverlayState._resolveChildren</c>.</summary>
    // Returns the set of bounds that should be avoided when positioning the menu.
    //
    // This is copied from DisplayFeatureSubScreen.
    private static List<Rect> AvoidBounds(IReadOnlyList<DisplayFeature> displayFeatures)
    {
        var bounds = new List<Rect>();
        foreach (DisplayFeature feature in displayFeatures)
        {
            if (feature.Bounds.ShortestSide > 0.0
                || feature.State == DisplayFeatureState.PostureHalfOpened)
            {
                bounds.Add(feature.Bounds);
            }
        }

        return bounds;
    }

    private void ResolveChildren()
    {
        if (Current.Children.Count == 0)
        {
            _children = [];
            return;
        }

        var children = new List<Widget>();
        Widget child = Current.Children[0];
        for (int index = 0; index < Current.Children.Count; index++)
        {
            children.Add(child);
            if (ReferenceEquals(child, Current.Children[^1]))
            {
                break;
            }

            if (child is CupertinoMenuEntry { IsDivider: true })
            {
                child = Current.Children[index + 1];
                continue;
            }

            child = Current.Children[index + 1];
            if (child is CupertinoMenuEntry { IsDivider: true })
            {
                continue;
            }

            children.Add(new CupertinoMenuImplicitDivider());
        }

        _children = children;
    }

    /// <summary>Dart parity source: <c>_MenuOverlayState._resolveMotion</c>.</summary>
    private void ResolveMotion()
    {
        // Behavior of reduce motion is based on iOS 18.5 simulator. Because the
        // disableAnimations accessibility feature is not present on iOS, all
        // animations are disabled when disableAnimations is enabled.
        AccessibilityFeatures accessibilityFeatures = View.Of(Context).PlatformDispatcher.AccessibilityFeatures;
        if (accessibilityFeatures is { DisableAnimations: true })
        {
            _scaleAnimation.Parent = AnimationConstants.KAlwaysCompleteAnimation;
            _fadeAnimation.Parent = AnimationConstants.KAlwaysCompleteAnimation;
            _sizeAnimation.Parent = AnimationConstants.KAlwaysCompleteAnimation;
            return;
        }

        if (accessibilityFeatures is { ReduceMotion: true })
        {
            _scaleAnimation.Parent = _swipeAnimationController.View
                .Drive(new DoubleTween(begin: 0.8, end: 1.0));
            _sizeAnimation.Parent = AnimationConstants.KAlwaysCompleteAnimation;
            _fadeAnimation.Parent = Current.VisibilityAnimation.Drive(
                new CurveTween(Curves.EaseIn).Chain(new CupertinoMenuClampTween(0.0, 1.0)));
            return;
        }

        _scaleAnimation.Parent = new CupertinoMenuAnimationProduct(
            first: Current.VisibilityAnimation,
            next: _swipeAnimationController.View.Drive(new DoubleTween(begin: 0.8, end: 1.0)));
        _sizeAnimation.Parent = Current.VisibilityAnimation
            .Drive(new DoubleTween(begin: 0.8, end: 1.0));
        _fadeAnimation.Parent = Current.VisibilityAnimation.Drive(
            new CurveTween(Curves.EaseIn).Chain(new CupertinoMenuClampTween(0.0, 1.0)));
    }

    /// <summary>Dart parity source: <c>_MenuOverlayState._resolvePosition</c>.</summary>
    private void ResolvePosition()
    {
        Offset anchorMidpoint = Current.AnchorPosition.HasValue
            ? Current.AnchorRect.TopLeft + Current.AnchorPosition.Value
            : Current.AnchorRect.Center;
        double xMidpointRatio = anchorMidpoint.Dx / Current.OverlaySize.Width;
        double yMidpointRatio = anchorMidpoint.Dy / Current.OverlaySize.Height;
        double dy = yMidpointRatio < 0.55 ? 1.0 : -1.0;
        double dx = xMidpointRatio < 0.4 ? -1.0 : xMidpointRatio > 0.6 ? 1.0 : 0.0;
        _menuAlignment = new Alignment(dx, -dy);

        Offset transformOrigin;
        if (Current.AnchorPosition.HasValue)
        {
            _attachmentPoint = Current.AnchorRect.TopLeft + Current.AnchorPosition.Value;
            transformOrigin = _attachmentPoint;
        }
        else
        {
            Offset offset = KAttachmentOffset * dy;
            _attachmentPoint = new Alignment(dx, dy).WithinRect(Current.AnchorRect) + offset;
            transformOrigin = new Alignment(0.0, dy).WithinRect(Current.AnchorRect) + offset;
        }

        _attachmentPointAlignment = new Alignment(
            (transformOrigin.Dx / Current.OverlaySize.Width * 2.0) - 1.0,
            (transformOrigin.Dy / Current.OverlaySize.Height * 2.0) - 1.0);
    }

    private Widget BuildAlign(BuildContext context, Widget? child) => new Align(
        alignment: Alignment.TopCenter,
        heightFactor: _sizeAnimation.Value,
        widthFactor: 1.0,
        child: child);

    private void HandleOutsideTap(PointerDownEvent evt) => MenuController.MaybeOf(Context)!.Close();

    /// <summary>Dart parity source: <c>_MenuOverlayState._handleSwipeDistanceChanged</c>.</summary>
    private void HandleSwipeDistanceChanged()
    {
        _swipeTargetDistance = Math.Clamp(Current.SwipeDistanceListenable.Value, 0.0, 150.0);
        if (_swipeCurrentDistance == _swipeTargetDistance)
        {
            return;
        }

        _swipeTicker ??= CreateTicker(UpdateSwipeScale);
        if (!_swipeTicker.IsActive)
        {
            _swipeTicker.Start();
        }
    }

    /// <summary>Dart parity source: <c>_MenuOverlayState._updateSwipeScale</c>.</summary>
    private void UpdateSwipeScale(TimeSpan elapsed)
    {
        const double maxVelocity = 20.0;
        const double minVelocity = 8.0;
        const double maxSwipeDistance = 150.0;
        const double accelerationRate = 0.12;
        const double decelerationDistanceThreshold = 80.0;
        const double remainingDistanceSnapThreshold = 1.0;
        const double terminationDistanceThreshold = 5.0;

        double distance = _swipeTargetDistance - _swipeCurrentDistance;
        double absoluteDistance = Math.Abs(distance);
        double proximityFactor = Math.Min(absoluteDistance / decelerationDistanceThreshold, 1.0);
        _swipeVelocity += accelerationRate * proximityFactor;
        _swipeVelocity = Math.Clamp(_swipeVelocity, minVelocity, maxVelocity);
        double finalVelocity = _swipeVelocity * proximityFactor;
        double distanceReduction = Math.Sign(distance) * finalVelocity;
        _swipeCurrentDistance += distanceReduction;
        if (absoluteDistance < remainingDistanceSnapThreshold)
        {
            _swipeCurrentDistance = _swipeTargetDistance;
            _swipeVelocity = 0.0;
            if (_swipeTargetDistance < terminationDistanceThreshold)
            {
                _swipeTicker!.Stop();
            }
        }

        _swipeAnimationController.SetValue(1.0 - (_swipeCurrentDistance / maxSwipeDistance));
    }
}

/// <summary>Dart parity source: <c>_ShadowPainter</c>.</summary>
internal sealed class CupertinoMenuShadowPainter : CustomPainter
{
    private static readonly Radius KRadius = Radius.Circular(13.0);

    private const double KShadowOpacity = 0.12;

    public CupertinoMenuShadowPainter(Brightness brightness, Animation<double> repaint)
        : base(repaint)
    {
        Brightness = brightness;
        RepaintAnimation = repaint;
    }

    public Brightness Brightness { get; }

    public Animation<double> RepaintAnimation { get; }

    public double ShadowAnimation => Math.Clamp(RepaintAnimation.Value, 0.0, 1.0);

    public override void Paint(PaintingContext context, Size size)
    {
        double shadowAnimation = ShadowAnimation;
        var rect = Offset.Zero & size;
        RSuperellipse roundedRect = RSuperellipse.FromRectAndRadius(rect, KRadius);
        double blurSigma = shadowAnimation * 50.0;
        Color shadowColor = Plumix.UI.Color.FromRGBO(0, 0, 10, shadowAnimation * shadowAnimation * KShadowOpacity);

        var maskPath = new Plumix.UI.Path { FillType = PathFillType.EvenOdd };
        maskPath.AddRect(rect.Inflate(200.0));
        maskPath.AddRRect(RRect.FromRectAndRadius(rect, KRadius));

        Canvas canvas = context.Canvas;
        canvas.Save();
        canvas.ClipPath(maskPath);
        canvas.DrawRSuperellipseBlur(roundedRect.Inflate(50.0), shadowColor, blurSigma);
        canvas.Restore();
    }

    public override bool ShouldRepaint(CustomPainter oldDelegate) =>
        oldDelegate is not CupertinoMenuShadowPainter old
        || old.Brightness != Brightness
        || !ReferenceEquals(old.RepaintAnimation, RepaintAnimation);
}

/// <summary>Dart parity source: <c>_MenuLayoutDelegate</c>.</summary>
internal sealed class CupertinoMenuLayoutDelegate : SingleChildLayoutDelegate
{
    public CupertinoMenuLayoutDelegate(
        Rect anchorRect,
        Offset attachmentPoint,
        IReadOnlyList<Rect> avoidBounds,
        double heightFactor,
        Alignment menuAlignment,
        EdgeInsets overlayPadding)
    {
        AnchorRect = anchorRect;
        AttachmentPoint = attachmentPoint;
        AvoidBounds = avoidBounds;
        HeightFactor = heightFactor;
        MenuAlignment = menuAlignment;
        OverlayPadding = overlayPadding;
    }

    public Rect AnchorRect { get; }

    public Offset AttachmentPoint { get; }

    public IReadOnlyList<Rect> AvoidBounds { get; }

    public double HeightFactor { get; }

    public Alignment MenuAlignment { get; }

    public EdgeInsets OverlayPadding { get; }

    public override BoxConstraints GetConstraintsForChild(BoxConstraints constraints) =>
        BoxConstraints.Loose(constraints.Biggest).Deflate(OverlayPadding);

    public override Offset GetPositionForChild(Size size, Size childSize)
    {
        double inverseHeightFactor = HeightFactor > 0.01 ? 1.0 / HeightFactor : 0.0;
        double finalHeight = Math.Min(childSize.Height * inverseHeightFactor, size.Height);
        var finalSize = new Size(childSize.Width, finalHeight);
        Offset desired = AttachmentPoint - MenuAlignment.AlongSize(finalSize);
        Rect screen = FindClosestScreen(size, AnchorRect.Center, AvoidBounds);
        Offset finalPosition = PositionChild(screen, finalSize, desired, AnchorRect);
        double x = finalPosition.Dx;
        double y = finalPosition.Dy;

        if (y + finalHeight <= AnchorRect.Center.Dy)
        {
            return new Offset(x, y + finalHeight - childSize.Height);
        }

        double startY = AnchorRect.Bottom;
        return new Offset(x, startY + ((y - startY) * HeightFactor));
    }

    public override bool ShouldRelayout(SingleChildLayoutDelegate oldDelegate)
    {
        if (oldDelegate is not CupertinoMenuLayoutDelegate old)
        {
            return true;
        }

        return old.AnchorRect != AnchorRect
               || old.AttachmentPoint != AttachmentPoint
               || old.HeightFactor != HeightFactor
               || old.MenuAlignment != MenuAlignment
               || old.OverlayPadding != OverlayPadding
               || !old.AvoidBounds.SequenceEqual(AvoidBounds);
    }

    // Finds the closest screen to the anchor position.
    private static Rect FindClosestScreen(Size parentSize, Offset point, IReadOnlyList<Rect> avoidBounds)
    {
        List<Rect> screens = DisplayFeatureSubScreen.SubScreensInBounds(Offset.Zero & parentSize, avoidBounds);
        Rect? closest = null;
        double closestSquaredDistance = 0.0;
        foreach (Rect screen in screens)
        {
            // If the point is inside the screen, return that screen.
            if (screen.Contains(point))
            {
                return screen;
            }

            // Otherwise, find the closest screen by calculating the distance from the
            // point to the screen.
            double squaredDistance = CupertinoMenuMetrics.ComputeSquaredDistanceToRect(point, screen);
            if (closest is null || squaredDistance < closestSquaredDistance)
            {
                closest = screen;
                closestSquaredDistance = squaredDistance;
            }
        }

        return closest!.Value;
    }

    private Offset PositionChild(Rect screen, Size childSize, Offset position, Rect anchor)
    {
        double x = position.Dx;
        double y = position.Dy;
        bool OverLeft(double value) => value < screen.Left + OverlayPadding.Left;
        bool OverRight(double value) =>
            value > screen.Right - childSize.Width - OverlayPadding.Right;
        bool OverTop(double value) => value < screen.Top + OverlayPadding.Top;
        bool OverBottom(double value) =>
            value > screen.Bottom - childSize.Height - OverlayPadding.Bottom;

        bool hasHorizontalAnchorOverlap = childSize.Width >= screen.Width;
        if (hasHorizontalAnchorOverlap)
        {
            x = screen.Left + OverlayPadding.Left;
        }
        else if (OverLeft(x))
        {
            double flipped = (anchor.Center.Dx * 2.0) - position.Dx - childSize.Width;
            hasHorizontalAnchorOverlap = OverRight(flipped);
            x = hasHorizontalAnchorOverlap || OverLeft(flipped)
                ? screen.Left + OverlayPadding.Left
                : flipped;
        }
        else if (OverRight(x))
        {
            double flipped = (anchor.Center.Dx * 2.0) - position.Dx - childSize.Width;
            hasHorizontalAnchorOverlap = OverLeft(flipped);
            x = hasHorizontalAnchorOverlap || OverRight(flipped)
                ? screen.Right - childSize.Width - OverlayPadding.Right
                : flipped;
        }

        if (childSize.Height >= screen.Height)
        {
            return new Offset(x, screen.Top + OverlayPadding.Top);
        }

        if (hasHorizontalAnchorOverlap && anchor.Width > 0.0 && anchor.Height > 0.0)
        {
            double below = anchor.Bottom - y;
            double above = y + childSize.Height - anchor.Top;
            if (below > 0.0 && above > 0.0)
            {
                y = below > above ? anchor.Top - childSize.Height : anchor.Bottom;
            }
        }

        if (OverTop(y))
        {
            double flipped = (anchor.Center.Dy * 2.0) - position.Dy - childSize.Height;
            y = OverTop(flipped) || OverBottom(flipped)
                ? screen.Top + OverlayPadding.Top
                : flipped;
        }
        else if (OverBottom(y))
        {
            double flipped = (anchor.Center.Dy * 2.0) - position.Dy - childSize.Height;
            y = OverTop(flipped) || OverBottom(flipped)
                ? screen.Bottom - childSize.Height - OverlayPadding.Bottom
                : flipped;
        }

        return new Offset(x, y);
    }
}
