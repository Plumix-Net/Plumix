using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using BoxShadow = Plumix.Rendering.BoxShadow;
using WidgetTransform = Plumix.Widgets.Transform;

namespace Plumix.Cupertino;

// Dart parity source: cupertino_ui/lib/src/context_menu.dart

/// <summary>A function that builds the child of a <see cref="CupertinoContextMenu"/> from its animation.</summary>
/// <remarks>
/// The animation runs from 0.0 to <see cref="CupertinoContextMenu.AnimationOpensAt"/> while the child is pressed,
/// and from there to 1.0 while the menu opens.
/// </remarks>
public delegate Widget CupertinoContextMenuBuilder(
    BuildContext context,
    Animation<double> animation);

/// <summary>Dart's private <c>_DismissCallback</c>.</summary>
internal delegate void ContextMenuDismissCallback(BuildContext context, double scale, double opacity);

/// <summary>
/// The possible locations of the child on the screen, which decide where the menu goes when it opens.
/// </summary>
internal enum ContextMenuLocation
{
    Center,
    Left,
    Right,
}

/// <summary>The private top-level constants and functions of <c>context_menu.dart</c>.</summary>
internal static class ContextMenuConstants
{
    /// <summary>The scale of the child at the time that the context menu opens.</summary>
    public const double KOpenScale = 1.15;

    /// <summary>The smallest scale of the child, used when it would otherwise leave the screen.</summary>
    public const double KMinScaleFactor = 1.02;

    public const double PreviewBorderRadiusRatio = 12.0;

    public const int PreviewLongPressTimeoutMilliseconds = 800;

    public const int KModalPopupTransitionDurationMilliseconds = 335;

    /// <summary>The total length, in milliseconds, of opening the menu from the first press.</summary>
    public const int AnimationDuration =
        PreviewLongPressTimeoutMilliseconds + KModalPopupTransitionDurationMilliseconds;

    public static readonly TimeSpan KModalPopupTransitionDuration =
        TimeSpan.FromMilliseconds(KModalPopupTransitionDurationMilliseconds);

    public static readonly TimeSpan PreviewLongPressTimeout =
        TimeSpan.FromMilliseconds(PreviewLongPressTimeoutMilliseconds);

    public static readonly CupertinoDynamicColor BorderColor = CupertinoDynamicColor.WithBrightness(
        new Color(0xFFA9A9AF),
        new Color(0xFF57585A));

    /// <summary>The rect of the render object of <paramref name="globalKey"/>, in global coordinates.</summary>
    public static Rect GetRect(GlobalKey globalKey)
    {
        DebugAssertions.Assert(globalKey.CurrentContext is not null);
        var renderBoxContainer = (RenderBox)globalKey.CurrentContext!.FindRenderObject()!;
        return Rect.FromPoints(
            renderBoxContainer.LocalToGlobal(renderBoxContainer.PaintBounds.TopLeft),
            renderBoxContainer.LocalToGlobal(renderBoxContainer.PaintBounds.BottomRight));
    }
}

/// <summary>A full-screen modal route that opens when its child is long-pressed.</summary>
public sealed class CupertinoContextMenu : StatefulWidget
{
    /// <summary>The radius of the child's rounded corners when the menu is open.</summary>
    public const double KOpenBorderRadius = ContextMenuConstants.PreviewBorderRadiusRatio;

    /// <summary>
    /// The value of the builder's animation at which the menu starts to open: until then the child is pressed.
    /// </summary>
    public const double AnimationOpensAt =
        (double)ContextMenuConstants.PreviewLongPressTimeoutMilliseconds / ContextMenuConstants.AnimationDuration;

    /// <summary>The background color of <see cref="CupertinoContextMenuAction"/> and of the menu.</summary>
    public static CupertinoDynamicColor KBackgroundColor { get; } = CupertinoDynamicColor.WithBrightness(
        new Color(0xFFF1F1F1),
        new Color(0xFF212122));

    /// <summary>The shadow under the child once the press animation has finished.</summary>
    public static IReadOnlyList<BoxShadow> KEndBoxShadow { get; } =
    [
        new BoxShadow(color: new Color(0x40000000), blurRadius: 10.0, spreadRadius: 0.5),
    ];

    /// <summary>Creates a context menu whose preview is <paramref name="child"/>.</summary>
    public CupertinoContextMenu(
        IReadOnlyList<Widget> actions,
        Widget child,
        bool enableHapticFeedback = false,
        Key? key = null) : this(actions, (_, _) => child, child, enableHapticFeedback, key)
    {
    }

    private CupertinoContextMenu(
        IReadOnlyList<Widget> actions,
        CupertinoContextMenuBuilder builder,
        Widget? child,
        bool enableHapticFeedback,
        Key? key) : base(key)
    {
        ArgumentNullException.ThrowIfNull(actions);
        if (actions.Count == 0)
        {
            throw new ArgumentException("CupertinoContextMenu actions must not be empty.", nameof(actions));
        }

        Actions = actions;
        Builder = builder ?? throw new ArgumentNullException(nameof(builder));
        Child = child;
        EnableHapticFeedback = enableHapticFeedback;
    }

    /// <summary>
    /// Dart's <c>CupertinoContextMenu.builder</c>: the preview is built by <paramref name="builder"/>.
    /// </summary>
    public static CupertinoContextMenu WithBuilder(
        IReadOnlyList<Widget> actions,
        CupertinoContextMenuBuilder builder,
        bool enableHapticFeedback = false,
        Key? key = null)
    {
        return new CupertinoContextMenu(actions, builder, null, enableHapticFeedback, key);
    }

    /// <summary>Builds the child, at rest, while it is pressed and in the open menu.</summary>
    public CupertinoContextMenuBuilder Builder { get; }

    /// <summary>The widget that can be opened with the menu, or null when <see cref="WithBuilder"/> is used.</summary>
    public Widget? Child { get; }

    /// <summary>The actions shown in the menu; at least one.</summary>
    public IReadOnlyList<Widget> Actions { get; }

    /// <summary>Whether a heavy impact is played when the press becomes a long press.</summary>
    public bool EnableHapticFeedback { get; }

    public override State CreateState() => new CupertinoContextMenuState();
}

internal sealed class CupertinoContextMenuState : State<CupertinoContextMenu>
{
    private const double Midpoint = CupertinoContextMenu.AnimationOpensAt / 2.0;

    private readonly GlobalKey _childGlobalKey = new LabeledGlobalKey<State>(null);
    private bool _childHidden;

    // Animates the child while it's opening.
    private AnimationController _openController = null!;
    private Rect? _decoyChildEndRect;
    private double _scaleFactor;
    private OverlayEntry? _lastOverlayEntry;
    private ContextMenuRoute<object>? _route;
    private TapGestureRecognizer _tapGestureRecognizer = null!;

    public override void InitState()
    {
        base.InitState();
        _openController = new AnimationController(
            duration: ContextMenuConstants.PreviewLongPressTimeout,
            vsync: this,
            upperBound: CupertinoContextMenu.AnimationOpensAt);
        _openController.AddStatusListener(OnDecoyAnimationStatusChange);
        _tapGestureRecognizer = new TapGestureRecognizer
        {
            OnTapCancel = OnTapCancel,
            OnTapDown = OnTapDown,
            OnTapUp = OnTapUp,
            OnTap = OnTap,
        };
    }

    private void ListenerCallback()
    {
        if (_openController.Status != AnimationStatus.Reverse && _openController.Value >= Midpoint)
        {
            if (Widget.EnableHapticFeedback)
            {
                HapticFeedback.HeavyImpact();
            }

            _tapGestureRecognizer.Resolve(GestureDisposition.Accepted);
            _openController.RemoveListener(ListenerCallback);
        }
    }

    // Determine the location of the child on the screen, which decides where the menu is placed.
    private ContextMenuLocation ContextMenuLocation
    {
        get
        {
            Rect childRect = ContextMenuConstants.GetRect(_childGlobalKey);
            double screenWidth = MediaQuery.WidthOf(Context);

            double center = screenWidth / 2.0;
            bool centerDividesChild = childRect.Left < center && childRect.Right > center;
            double distanceFromCenter = Math.Abs(center - childRect.Center.Dx);
            if (centerDividesChild && distanceFromCenter <= childRect.Width / 4.0)
            {
                return ContextMenuLocation.Center;
            }

            if (childRect.Center.Dx > center)
            {
                return ContextMenuLocation.Right;
            }

            return ContextMenuLocation.Left;
        }
    }

    // The scale the child grows to without leaving the safe area, between the minimum and the open scale.
    private static double GetScaleFactor(Rect childRect, EdgeInsets padding, Size size)
    {
        double leftMaxScale = 2.0 * (childRect.Center.Dx - padding.Left) / childRect.Width;
        double topMaxScale = 2.0 * (childRect.Center.Dy - padding.Top) / childRect.Height;
        double rightMaxScale = 2.0 * (size.Width - padding.Right - childRect.Center.Dx) / childRect.Width;
        double bottomMaxScale = 2.0 * (size.Height - padding.Bottom - childRect.Center.Dy) / childRect.Height;
        double minWidth = Math.Min(leftMaxScale, rightMaxScale);
        double minHeight = Math.Min(topMaxScale, bottomMaxScale);

        // Return the smallest scale factor that is still on screen.
        return BoxConstraints.ClampDouble(
            Math.Min(minWidth, minHeight),
            ContextMenuConstants.KMinScaleFactor,
            ContextMenuConstants.KOpenScale);
    }

    // The default preview builder if none is provided. It makes a rectangle around the child widget with rounded
    // borders, matching the iOS 15+ opening animation.
    private static Widget DefaultPreviewBuilder(BuildContext context, Animation<double> animation, Widget child)
    {
        return new FittedBox(
            fit: BoxFit.Cover,
            child: new ClipRSuperellipse(
                borderRadius: BorderRadius.Circular(
                    ContextMenuConstants.PreviewBorderRadiusRatio * animation.Value),
                child: child));
    }

    // Push the new route and open the CupertinoContextMenu overlay.
    private void OpenContextMenu()
    {
        SetState(() => _childHidden = true);

        _route = new ContextMenuRoute<object>(
            actions: Widget.Actions,
            barrierLabel: CupertinoLocalizations.Of(Context).MenuDismissLabel,
            filter: new ImageFilter.Blur(5.0, 5.0),
            contextMenuLocation: ContextMenuLocation,
            previousChildRect: _decoyChildEndRect!.Value,
            scaleFactor: _scaleFactor,
            builder: (context, animation) =>
            {
                if (Widget.Child is null)
                {
                    Animation<double> localAnimation =
                        new DoubleTween(begin: CupertinoContextMenu.AnimationOpensAt, end: 1.0).Animate(animation);
                    return Widget.Builder(context, localAnimation);
                }

                return DefaultPreviewBuilder(context, animation, Widget.Child);
            });
        Navigator.Of(Context, rootNavigator: true).Push(_route);
        _route.Animation.AddStatusListener(RouteAnimationStatusListener);
    }

    private void RemoveContextMenuDecoy()
    {
        // Keep the decoy on the screen for one extra frame. We have to do this because ContextMenuRoute renders its
        // first frame offscreen. Otherwise there would be a visible flash when nothing is rendered for one frame.
        SchedulerBinding.Instance.AddPostFrameCallback(
            _ =>
            {
                if (Mounted)
                {
                    CloseContextMenu();
                    _openController.Reset();
                }
            },
            debugLabel: "removeContextMenuDecoy");
    }

    private void CloseContextMenu()
    {
        _lastOverlayEntry?.Remove();
        _lastOverlayEntry?.Dispose();
        _lastOverlayEntry = null;
    }

    private void OnDecoyAnimationStatusChange(AnimationStatus animationStatus)
    {
        switch (animationStatus)
        {
            case AnimationStatus.Dismissed:
                if (_route is null)
                {
                    SetState(() => _childHidden = false);
                }

                CloseContextMenu();
                break;

            case AnimationStatus.Completed:
                OpenContextMenu();
                RemoveContextMenuDecoy();
                break;

            case AnimationStatus.Forward:
            case AnimationStatus.Reverse:
                if (!ModalRoute.Of(Context).IsCurrent)
                {
                    RemoveContextMenuDecoy();
                }

                return;
        }
    }

    // Watch for when the route has been dismissed, to show the child again.
    private void RouteAnimationStatusListener(AnimationStatus status)
    {
        if (!status.IsDismissed())
        {
            return;
        }

        if (Mounted)
        {
            SetState(() => _childHidden = false);
        }

        _route!.Animation.RemoveStatusListener(RouteAnimationStatusListener);
        _route = null;
    }

    private void OnTapCompleted()
    {
        _openController.RemoveListener(ListenerCallback);
        if (_openController.IsAnimating && _openController.Value < Midpoint)
        {
            _openController.Reverse();
        }
    }

    private void OnTap() => OnTapCompleted();

    private void OnTapCancel() => OnTapCompleted();

    private void OnTapUp(TapUpDetails details) => OnTapCompleted();

    private void OnTapDown(TapDownDetails details)
    {
        _openController.AddListener(ListenerCallback);
        SetState(() => _childHidden = true);

        Rect childRect = ContextMenuConstants.GetRect(_childGlobalKey);
        _scaleFactor = GetScaleFactor(childRect, MediaQuery.PaddingOf(Context), MediaQuery.SizeOf(Context));
        _decoyChildEndRect = Rect.FromCenter(
            center: childRect.Center,
            width: childRect.Width * _scaleFactor,
            height: childRect.Height * _scaleFactor);

        // Create a decoy child in an overlay directly on top of the original child.
        _lastOverlayEntry = new OverlayEntry(_ => new DecoyChild(
            beginRect: childRect,
            controller: _openController,
            endRect: _decoyChildEndRect,
            builder: Widget.Builder,
            child: Widget.Child));
        Overlay.Of(Context, rootOverlay: true, debugRequiredFor: Widget).Insert(_lastOverlayEntry);
        _openController.Forward();
    }

    public override Widget Build(BuildContext context)
    {
        return new MouseRegion(
            cursor: PlatformDefaults.IsWeb ? SystemMouseCursors.Click : MouseCursor.Defer,
            child: new Listener(
                onPointerDown: _tapGestureRecognizer.AddPointer,
                child: new TickerMode(
                    enabled: !_childHidden,
                    child: Visibility.Maintain(
                        key: _childGlobalKey,
                        visible: !_childHidden,
                        child: Widget.Builder(context, _openController)))));
    }

    public override void Dispose()
    {
        CloseContextMenu();
        _tapGestureRecognizer.Dispose();
        _openController.Dispose();
        base.Dispose();
    }
}

/// <summary>
/// A floating copy of the <see cref="CupertinoContextMenu"/>'s child, shown and animated while the child is
/// pressed, before the route opens.
/// </summary>
internal sealed class DecoyChild : StatefulWidget
{
    public DecoyChild(
        AnimationController controller,
        Rect? beginRect = null,
        Rect? endRect = null,
        Widget? child = null,
        CupertinoContextMenuBuilder? builder = null,
        Key? key = null) : base(key)
    {
        BeginRect = beginRect;
        Controller = controller;
        EndRect = endRect;
        Child = child;
        Builder = builder;
    }

    public Rect? BeginRect { get; }

    public AnimationController Controller { get; }

    public Rect? EndRect { get; }

    public Widget? Child { get; }

    public CupertinoContextMenuBuilder? Builder { get; }

    public override State CreateState() => new DecoyChildState();
}

internal sealed class DecoyChildState : State<DecoyChild>
{
    private Animation<Rect?> _rect = null!;
    private Animation<Decoration> _boxDecoration = null!;
    private CurvedAnimation _boxDecorationCurvedAnimation = null!;

    public override void InitState()
    {
        base.InitState();

        const double beginPause = 1.0;
        const double openAnimationLength = 5.0;
        const double totalOpenAnimationLength = beginPause + openAnimationLength;
        const double endPause =
            (totalOpenAnimationLength * ContextMenuConstants.AnimationDuration
             / ContextMenuConstants.PreviewLongPressTimeoutMilliseconds) - totalOpenAnimationLength;

        // The timing on the animation was eyeballed from the iOS 13 beta 1 simulator.
        _rect = new TweenSequence<Rect?>(
        [
            new TweenSequenceItem<Rect?>(
                new RectTween(begin: Widget.BeginRect, end: Widget.BeginRect).Chain(new CurveTween(Curves.Linear)),
                beginPause),
            new TweenSequenceItem<Rect?>(
                new RectTween(begin: Widget.BeginRect, end: Widget.EndRect)
                    .Chain(new CurveTween(Curves.EaseOutSine)),
                openAnimationLength),
            new TweenSequenceItem<Rect?>(
                new RectTween(begin: Widget.EndRect, end: Widget.EndRect).Chain(new CurveTween(Curves.Linear)),
                endPause),
        ]).Animate(Widget.Controller);

        _boxDecorationCurvedAnimation = new CurvedAnimation(
            parent: Widget.Controller,
            curve: new Interval(0.0, CupertinoContextMenu.AnimationOpensAt));
        _boxDecoration = new DecorationTween(
            begin: new BoxDecoration(BoxShadows: []),
            end: new BoxDecoration(BoxShadows: CupertinoContextMenu.KEndBoxShadow))
            .Animate(_boxDecorationCurvedAnimation);
    }

    private Widget BuildAnimation(BuildContext context, Widget? child)
    {
        return Positioned.FromRect(
            rect: _rect.Value!.Value,
            child: new Container(decoration: _boxDecoration.Value, child: Widget.Child));
    }

    private Widget BuildBuilder(BuildContext context, Widget? child)
    {
        return Positioned.FromRect(
            rect: _rect.Value!.Value,
            child: Widget.Builder!(context, Widget.Controller));
    }

    public override void Dispose()
    {
        _boxDecorationCurvedAnimation.Dispose();
        base.Dispose();
    }

    public override Widget Build(BuildContext context)
    {
        return new Stack(
            children:
            [
                new AnimatedBuilder(
                    builder: Widget.Child is not null ? BuildAnimation : BuildBuilder,
                    animation: Widget.Controller),
            ]);
    }
}

/// <summary>The open <see cref="CupertinoContextMenu"/> modal.</summary>
internal sealed class ContextMenuRoute<T> : PopupRoute
{
    // The tweens are static in Dart too: only one context menu can be open at a time.
    private static readonly CurveTween CurveForward = new(Curves.EaseOutBack);
    private static readonly CurveTween CurveReverse = new(Curves.EaseInBack);
    private static readonly RectTween RectTween = new();
    private static readonly Animatable<Rect?> RectAnimatable = RectTween.Chain(CurveForward);
    private static readonly RectTween RectTweenReverse = new();
    private static readonly Animatable<Rect?> RectAnimatableReverse = RectTweenReverse.Chain(CurveReverse);
    private static readonly RectTween SheetRectTween = new();
    private static readonly DoubleTween SheetScaleTween = new();
    private static readonly Animatable<double> SheetScaleAnimatable = SheetScaleTween.Chain(CurveForward);
    private static readonly Animatable<double> SheetScaleAnimatableReverse = SheetScaleTween.Chain(CurveReverse);

    // Barrier color for a Cupertino modal barrier.
    private static readonly Color KModalBarrierColor = new(0x6604040F);

    private readonly IReadOnlyList<Widget> _actions;
    private readonly CupertinoContextMenuBuilder? _builder;
    private readonly GlobalKey _childGlobalKey = new LabeledGlobalKey<State>(null);
    private readonly ContextMenuLocation _contextMenuLocation;
    private readonly double _scaleFactor;

    // The Rect of the child at the moment that the CupertinoContextMenu opens.
    private readonly Rect _previousChildRect;
    private readonly GlobalKey _sheetGlobalKey = new LabeledGlobalKey<State>(null);
    private readonly Animatable<Rect?> _sheetRectAnimatable = SheetRectTween.Chain(CurveForward);
    private readonly Animatable<Rect?> _sheetRectAnimatableReverse = SheetRectTween.Chain(CurveReverse);
    private readonly DoubleTween _opacityTween = new(begin: 0.0, end: 1.0);

    private bool _externalOffstage;
    private bool _internalOffstage;
    private Orientation? _lastOrientation;
    private double? _scale = 1.0;
    private Animation<double> _sheetOpacity = null!;
    private CurvedAnimation? _curvedAnimation;
    private CurvedAnimation? _sheetOpacityCurvedAnimation;

    public ContextMenuRoute(
        IReadOnlyList<Widget> actions,
        ContextMenuLocation contextMenuLocation,
        Rect previousChildRect,
        double scaleFactor,
        string? barrierLabel = null,
        CupertinoContextMenuBuilder? builder = null,
        ImageFilter? filter = null) : base(filter: filter)
    {
        DebugAssertions.Assert(actions.Count > 0);
        _actions = actions;
        _contextMenuLocation = contextMenuLocation;
        BarrierLabel = barrierLabel;
        _builder = builder;
        _previousChildRect = previousChildRect;
        _scaleFactor = scaleFactor;
    }

    public override string? BarrierLabel { get; }

    public override Color? BarrierColor => KModalBarrierColor;

    public override bool BarrierDismissible => true;

    public override bool SemanticsDismissible => false;

    public override TimeSpan TransitionDuration => ContextMenuConstants.KModalPopupTransitionDuration;

    // Get the final rect of the child, taking into account the scale.
    private static Rect GetScaledRect(GlobalKey globalKey, double scale)
    {
        Rect childRect = ContextMenuConstants.GetRect(globalKey);
        Size sizeScaled = childRect.Size * scale;
        var offsetScaled = new Offset(
            childRect.Left + ((childRect.Size.Width - sizeScaled.Width) / 2.0),
            childRect.Top + ((childRect.Size.Height - sizeScaled.Height) / 2.0));
        return offsetScaled & sizeScaled;
    }

    // Get the alignment for the ContextMenuSheet's Transform.Scale based on the ContextMenuLocation.
    internal static AlignmentDirectional GetSheetAlignment(
        ContextMenuLocation contextMenuLocation,
        Orientation orientation)
    {
        return contextMenuLocation switch
        {
            ContextMenuLocation.Center when orientation == Orientation.Landscape => AlignmentDirectional.TopStart,
            ContextMenuLocation.Center => AlignmentDirectional.TopCenter,
            ContextMenuLocation.Right => AlignmentDirectional.TopEnd,
            _ => AlignmentDirectional.TopStart,
        };
    }

    // The place to start the sheet rect from.
    private static Rect GetSheetRectBegin(
        Orientation? orientation,
        ContextMenuLocation contextMenuLocation,
        Rect childRect,
        Rect sheetRect)
    {
        switch (contextMenuLocation)
        {
            case ContextMenuLocation.Center:
            {
                Offset target = orientation == Orientation.Portrait ? childRect.BottomCenter : childRect.TopCenter;
                Offset centered = target - new Offset(sheetRect.Width / 2.0, 0.0);
                return centered & sheetRect.Size;
            }

            case ContextMenuLocation.Right:
            {
                Offset target = orientation == Orientation.Portrait ? childRect.BottomRight : childRect.TopRight;
                return (target - new Offset(sheetRect.Width, 0.0)) & sheetRect.Size;
            }

            default:
            {
                Offset target = orientation == Orientation.Portrait ? childRect.BottomLeft : childRect.TopLeft;
                return target & sheetRect.Size;
            }
        }
    }

    private void OnDismiss(BuildContext context, double scale, double opacity)
    {
        _scale = scale;
        _opacityTween.End = opacity;
        _sheetOpacityCurvedAnimation = new CurvedAnimation(parent: Animation, curve: new Interval(0.9, 1.0));
        _sheetOpacity = _opacityTween.Animate(_sheetOpacityCurvedAnimation);
        Widgets.Navigator.Of(context).Pop();
    }

    // Take measurements on the child and ContextMenuSheet and update the animation tweens to match.
    private void UpdateTweenRects()
    {
        Rect childRect = _scale is { } scale
            ? GetScaledRect(_childGlobalKey, scale)
            : ContextMenuConstants.GetRect(_childGlobalKey);
        RectTween.Begin = _previousChildRect;
        RectTween.End = childRect;

        // When opening, the transition happens from the end of the child's bounce animation to the final state. When
        // closing, it goes from the final state to the original position before the bounce.
        Rect childRectOriginal = Rect.FromCenter(
            center: _previousChildRect.Center,
            width: _previousChildRect.Width / _scaleFactor,
            height: _previousChildRect.Height / _scaleFactor);

        Rect sheetRect = ContextMenuConstants.GetRect(_sheetGlobalKey);
        Rect sheetRectBegin = GetSheetRectBegin(
            _lastOrientation,
            _contextMenuLocation,
            childRectOriginal,
            sheetRect);
        SheetRectTween.Begin = sheetRectBegin;
        SheetRectTween.End = sheetRect;
        SheetScaleTween.Begin = 0.0;
        SheetScaleTween.End = _scale;

        RectTweenReverse.Begin = childRectOriginal;
        RectTweenReverse.End = childRect;
    }

    private void SetOffstageInternally()
    {
        base.Offstage = _externalOffstage || _internalOffstage;
        // It's necessary to call ChangedInternalState to get the backdrop to update.
        ChangedInternalState();
    }

    public override bool DidPop(object? result)
    {
        UpdateTweenRects();
        return base.DidPop(result);
    }

    public override bool Offstage
    {
        get => base.Offstage;
        set
        {
            _externalOffstage = value;
            SetOffstageInternally();
        }
    }

    public override TickerFuture DidPush()
    {
        _internalOffstage = true;
        SetOffstageInternally();

        // Render one frame offstage in the final position so that we can take measurements of its layout and then
        // animate to them.
        SchedulerBinding.Instance.AddPostFrameCallback(
            _ =>
            {
                UpdateTweenRects();
                _internalOffstage = false;
                SetOffstageInternally();
            },
            debugLabel: "renderContextMenuRouteOffstage");
        return base.DidPush();
    }

    protected override Animation<double> CreateAnimation()
    {
        Animation<double> animation = base.CreateAnimation();
        if (_curvedAnimation?.Parent != animation)
        {
            _curvedAnimation?.Dispose();
            _curvedAnimation = new CurvedAnimation(parent: animation, curve: Curves.Linear);
        }

        _sheetOpacity = _opacityTween.Animate(_curvedAnimation!);
        return animation;
    }

    // This is usually used to build the "page", which is then passed to BuildTransitions as child, the idea being that
    // BuildTransitions will animate the entire page into the scene. In the case of ContextMenuRoute, two individual
    // pieces of the page are animated into the scene in BuildTransitions, and a SizedBox is returned here.
    public override Widget BuildPage(BuildContext context) => SizedBox.Shrink();

    public override Widget BuildTransitions(
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        Widget child)
    {
        return new OrientationBuilder((builderContext, orientation) =>
        {
            _lastOrientation = orientation;

            // While the animation is running, render everything in a Stack so that they're movable.
            if (!animation.Status.IsCompleted())
            {
                bool reverse = animation.Status == AnimationStatus.Reverse;
                Rect rect = reverse
                    ? RectAnimatableReverse.Evaluate(animation)!.Value
                    : RectAnimatable.Evaluate(animation)!.Value;
                Rect sheetRect = reverse
                    ? _sheetRectAnimatableReverse.Evaluate(animation)!.Value
                    : _sheetRectAnimatable.Evaluate(animation)!.Value;
                double sheetScale = reverse
                    ? SheetScaleAnimatableReverse.Evaluate(animation)
                    : SheetScaleAnimatable.Evaluate(animation);
                return new Stack(
                    children:
                    [
                        Positioned.FromRect(
                            rect: sheetRect,
                            child: new FadeTransition(
                                opacity: _sheetOpacity,
                                child: WidgetTransform.Scale(
                                    alignment: GetSheetAlignment(_contextMenuLocation, orientation),
                                    scale: sheetScale,
                                    child: new ContextMenuSheet(
                                        key: _sheetGlobalKey,
                                        actions: _actions,
                                        contextMenuLocation: _contextMenuLocation,
                                        orientation: orientation)))),
                        Positioned.FromRect(
                            key: _childGlobalKey,
                            rect: rect,
                            child: _builder!(builderContext, animation)),
                    ]);
            }

            // When the animation is done, just render everything in a static layout in the final position.
            return new ContextMenuRouteStatic(
                actions: _actions,
                childGlobalKey: _childGlobalKey,
                contextMenuLocation: _contextMenuLocation,
                onDismiss: OnDismiss,
                orientation: orientation,
                sheetGlobalKey: _sheetGlobalKey,
                childRect: _previousChildRect,
                child: _builder!(builderContext, animation));
        });
    }

    public override void Dispose()
    {
        _curvedAnimation?.Dispose();
        _sheetOpacityCurvedAnimation?.Dispose();
        base.Dispose();
    }
}

/// <summary>The final state of the <see cref="ContextMenuRoute{T}"/>, after animating in and before out.</summary>
internal sealed class ContextMenuRouteStatic : StatefulWidget
{
    public ContextMenuRouteStatic(
        Widget child,
        ContextMenuLocation contextMenuLocation,
        Orientation orientation,
        Rect childRect,
        IReadOnlyList<Widget>? actions = null,
        GlobalKey? childGlobalKey = null,
        ContextMenuDismissCallback? onDismiss = null,
        GlobalKey? sheetGlobalKey = null,
        Key? key = null) : base(key)
    {
        Actions = actions;
        Child = child;
        ChildGlobalKey = childGlobalKey;
        ContextMenuLocation = contextMenuLocation;
        OnDismiss = onDismiss;
        Orientation = orientation;
        SheetGlobalKey = sheetGlobalKey;
        ChildRect = childRect;
    }

    public IReadOnlyList<Widget>? Actions { get; }

    public Widget Child { get; }

    public GlobalKey? ChildGlobalKey { get; }

    public ContextMenuLocation ContextMenuLocation { get; }

    public ContextMenuDismissCallback? OnDismiss { get; }

    public Orientation Orientation { get; }

    public GlobalKey? SheetGlobalKey { get; }

    public Rect ChildRect { get; }

    public override State CreateState() => new ContextMenuRouteStaticState();
}

internal sealed class ContextMenuRouteStaticState : State<ContextMenuRouteStatic>
{
    // The child is scaled down as it is dragged down until it hits this minimum value.
    private const double KMinScale = 0.8;

    // The CupertinoContextMenuSheet disappears at this scale.
    private const double KSheetScaleThreshold = 0.9;
    internal const double KPadding = 20.0;
    private const double KDamping = 400.0;
    private static readonly TimeSpan KMoveControllerDuration = TimeSpan.FromMilliseconds(600);

    private Offset _dragOffset;
    private double _lastScale = 1.0;
    private AnimationController _moveController = null!;
    private CurvedAnimation _moveCurvedAnimation = null!;
    private AnimationController _sheetController = null!;
    private CurvedAnimation _sheetCurvedAnimation = null!;
    private Animation<Offset> _moveAnimation = null!;
    private Animation<double> _sheetScaleAnimation = null!;
    private Animation<double> _sheetOpacityAnimation = null!;

    // The scale of the child changes as a function of the distance it is dragged.
    private static double GetScale(Orientation orientation, double maxDragDistance, double dy)
    {
        double dyDirectional = dy <= 0.0 ? dy : -dy;
        return Math.Max(KMinScale, (maxDragDistance + dyDirectional) / maxDragDistance);
    }

    private void OnPanStart(DragStartDetails details)
    {
        _moveController.SetValue(1.0);
        SetDragOffset(Offset.Zero);
    }

    private void OnPanUpdate(DragUpdateDetails details) => SetDragOffset(_dragOffset + details.Delta);

    private void OnPanEnd(DragEndDetails details)
    {
        // If flung, animate a bit before handling the potential dismiss.
        if (Math.Abs(details.Velocity.PixelsPerSecond.Dy) >= GestureConstants.MinFlingVelocity)
        {
            bool flingIsAway = details.Velocity.PixelsPerSecond.Dy > 0.0;
            double finalPosition = flingIsAway ? _moveAnimation.Value.Dy + 100.0 : 0.0;

            if (flingIsAway && _sheetController.Status != AnimationStatus.Forward)
            {
                _sheetController.Forward();
            }
            else if (!flingIsAway && _sheetController.Status != AnimationStatus.Reverse)
            {
                _sheetController.Reverse();
            }

            _moveAnimation = new Tween<Offset>(
                begin: new Offset(0.0, _moveAnimation.Value.Dy),
                end: new Offset(0.0, finalPosition)).Animate(_moveController);
            _moveController.Reset();
            _moveController.Duration = TimeSpan.FromMilliseconds(64);
            _moveController.Forward();
            _moveController.AddStatusListener(FlingStatusListener);
            return;
        }

        // Dismiss if the drag is enough to scale down all the way.
        if (_lastScale == KMinScale)
        {
            Widget.OnDismiss!(Context, _lastScale, _sheetOpacityAnimation.Value);
            return;
        }

        // Otherwise animate back home.
        _moveController.AddListener(MoveListener);
        _moveController.Reverse();
    }

    private void MoveListener()
    {
        // When the scale passes the threshold, animate the sheet back in.
        if (_lastScale > KSheetScaleThreshold)
        {
            _moveController.RemoveListener(MoveListener);
            if (!_sheetController.Status.IsDismissed())
            {
                _sheetController.Reverse();
            }
        }
    }

    private void FlingStatusListener(AnimationStatus status)
    {
        if (!status.IsCompleted())
        {
            return;
        }

        // Reset the duration back to its original value.
        _moveController.Duration = KMoveControllerDuration;

        _moveController.RemoveStatusListener(FlingStatusListener);
        // If it was a fling back to the start, it has reset itself, and it should not be dismissed.
        if (_moveAnimation.Value.Dy == 0.0)
        {
            return;
        }

        Widget.OnDismiss!(Context, _lastScale, _sheetOpacityAnimation.Value);
    }

    private void SetDragOffset(Offset dragOffset)
    {
        // Allow horizontal and negative vertical movement, but damp it.
        double endX = KPadding * dragOffset.Dx / KDamping;
        double endY = dragOffset.Dy >= 0.0 ? dragOffset.Dy : KPadding * dragOffset.Dy / KDamping;
        SetState(() =>
        {
            _dragOffset = dragOffset;
            _moveAnimation = new Tween<Offset>(
                begin: Offset.Zero,
                end: new Offset(BoxConstraints.ClampDouble(endX, -KPadding, KPadding), endY))
                .Animate(_moveCurvedAnimation);

            // Fade the ContextMenuSheet out or in, if needed.
            if (_lastScale <= KSheetScaleThreshold
                && _sheetController.Status != AnimationStatus.Forward
                && _sheetScaleAnimation.Value != 0.0)
            {
                _sheetController.Forward();
            }
            else if (_lastScale > KSheetScaleThreshold
                     && _sheetController.Status != AnimationStatus.Reverse
                     && _sheetScaleAnimation.Value != 1.0)
            {
                _sheetController.Reverse();
            }
        });
    }

    // The order and alignment of the ContextMenuSheet and the child depend on both the orientation of the screen as
    // well as the position on the screen of the original child.
    private Widget GetChild(Orientation orientation, ContextMenuLocation contextMenuLocation)
    {
        Size screenSize = MediaQuery.SizeOf(Context);
        EdgeInsets padding = MediaQuery.PaddingOf(Context);
        Rect screenBounds = Rect.FromLTWH(
            0.0,
            0.0,
            screenSize.Width - padding.Left - padding.Right,
            screenSize.Height - padding.Top - padding.Bottom);

        Widget sheet = new AnimatedBuilder(
            animation: _sheetController,
            builder: BuildSheetAnimation,
            child: new ContextMenuSheet(
                key: Widget.SheetGlobalKey,
                actions: Widget.Actions!,
                contextMenuLocation: Widget.ContextMenuLocation,
                orientation: Widget.Orientation));
        return new ContextMenuAlignedChildren(
            targetRect: Widget.ChildRect,
            screenBounds: screenBounds,
            sheet: sheet,
            contextMenuLocation: contextMenuLocation,
            orientation: Widget.Orientation,
            child: new AnimatedBuilder(
                animation: _moveController,
                builder: BuildChildAnimation,
                child: Widget.Child));
    }

    // Build the animation for the ContextMenuSheet.
    private Widget BuildSheetAnimation(BuildContext context, Widget? child)
    {
        return WidgetTransform.Scale(
            alignment: ContextMenuRoute<object>.GetSheetAlignment(Widget.ContextMenuLocation, Widget.Orientation),
            scale: _sheetScaleAnimation.Value,
            child: new FadeTransition(opacity: _sheetOpacityAnimation, child: child));
    }

    // Build the animation for the child.
    private Widget BuildChildAnimation(BuildContext context, Widget? child)
    {
        _lastScale = GetScale(Widget.Orientation, MediaQuery.HeightOf(context), _moveAnimation.Value.Dy);
        return WidgetTransform.Scale(key: Widget.ChildGlobalKey, scale: _lastScale, child: child);
    }

    // Build the animation for the overall draggable dismissible content.
    private Widget BuildAnimation(BuildContext context, Widget? child)
    {
        return WidgetTransform.Translate(offset: _moveAnimation.Value, child: child);
    }

    public override void InitState()
    {
        base.InitState();
        _moveController = new AnimationController(duration: KMoveControllerDuration, value: 1.0, vsync: this);
        _moveCurvedAnimation = new CurvedAnimation(parent: _moveController, curve: Curves.ElasticIn);
        _sheetController = new AnimationController(
            duration: TimeSpan.FromMilliseconds(100),
            reverseDuration: TimeSpan.FromMilliseconds(300),
            vsync: this);
        _sheetCurvedAnimation = new CurvedAnimation(
            parent: _sheetController,
            curve: Curves.Linear,
            reverseCurve: Curves.EaseInBack);
        _sheetScaleAnimation = new DoubleTween(begin: 1.0, end: 0.0).Animate(_sheetCurvedAnimation);
        _sheetOpacityAnimation = new DoubleTween(begin: 1.0, end: 0.0).Animate(_sheetController);
        SetDragOffset(Offset.Zero);
    }

    public override void Dispose()
    {
        _moveController.Dispose();
        _moveCurvedAnimation.Dispose();
        _sheetController.Dispose();
        _sheetCurvedAnimation.Dispose();
        base.Dispose();
    }

    public override Widget Build(BuildContext context)
    {
        Widget child = GetChild(Widget.Orientation, Widget.ContextMenuLocation);

        return new SafeArea(
            child: new Align(
                alignment: Alignment.TopLeft,
                child: new GestureDetector(
                    onPanEnd: OnPanEnd,
                    onPanStart: OnPanStart,
                    onPanUpdate: OnPanUpdate,
                    child: new AnimatedBuilder(
                        animation: _moveController,
                        builder: BuildAnimation,
                        child: child))));
    }
}

/// <summary>
/// The menu that displays when <see cref="CupertinoContextMenu"/> is open: a list of actions that are typically
/// <see cref="CupertinoContextMenuAction"/>s.
/// </summary>
internal sealed class ContextMenuSheet : StatefulWidget
{
    public ContextMenuSheet(
        IReadOnlyList<Widget> actions,
        ContextMenuLocation contextMenuLocation,
        Orientation orientation,
        Key? key = null) : base(key)
    {
        DebugAssertions.Assert(actions.Count > 0);
        Actions = actions;
        ContextMenuLocation = contextMenuLocation;
        Orientation = orientation;
    }

    public IReadOnlyList<Widget> Actions { get; }

    public ContextMenuLocation ContextMenuLocation { get; }

    public Orientation Orientation { get; }

    public override State CreateState() => new ContextMenuSheetState();
}

internal sealed class ContextMenuSheetState : State<ContextMenuSheet>
{
    // Eyeballed on a context menu on an iOS 15 simulator running on an iPhone.
    internal const double KMenuWidth = 250.0;
    private const double KScrollbarMainAxisMargin = 13.0;

    private ScrollController _controller = null!;

    public override void InitState()
    {
        base.InitState();
        _controller = new ScrollController();
    }

    public override void Dispose()
    {
        _controller.Dispose();
        base.Dispose();
    }

    public override Widget Build(BuildContext context)
    {
        return new SizedBox(
            width: KMenuWidth,
            child: new IntrinsicHeight(
                child: new ClipRSuperellipse(
                    borderRadius: BorderRadius.Circular(13.0),
                    child: new ColoredBox(
                        color: CupertinoDynamicColor.Resolve(CupertinoContextMenu.KBackgroundColor, context),
                        child: new ScrollConfiguration(
                            behavior: ScrollConfiguration.Of(context).CopyWith(scrollbars: false),
                            child: new CupertinoScrollbar(
                                mainAxisMargin: KScrollbarMainAxisMargin,
                                controller: _controller,
                                child: new SingleChildScrollView(
                                    controller: _controller,
                                    child: new Column(
                                        crossAxisAlignment: CrossAxisAlignment.Stretch,
                                        children:
                                        [
                                            Widget.Actions[0],
                                            .. Widget.Actions.Skip(1)
                                                .Select(action => BuildSeparatedAction(context, action)),
                                        ]))))))));
    }

    private static Widget BuildSeparatedAction(BuildContext context, Widget action)
    {
        return new DecoratedBox(
            decoration: new BoxDecoration(
                Border: new Border(
                    top: new BorderSide(
                        color: CupertinoDynamicColor.Resolve(ContextMenuConstants.BorderColor, context),
                        width: 0.4))),
            position: DecorationPosition.Foreground,
            child: action);
    }
}

/// <summary>The slots of <see cref="ContextMenuAlignedChildren"/>.</summary>
internal enum ContextMenuChild
{
    Child,
    MenuSheet,
}

/// <summary>Lays out the preview and the menu around the original position of the child.</summary>
internal sealed class ContextMenuAlignedChildren : StatelessWidget
{
    public ContextMenuAlignedChildren(
        Rect targetRect,
        Rect screenBounds,
        Widget child,
        Widget sheet,
        Orientation orientation,
        ContextMenuLocation contextMenuLocation,
        Key? key = null) : base(key)
    {
        TargetRect = targetRect;
        ScreenBounds = screenBounds;
        Child = child;
        Sheet = sheet;
        Orientation = orientation;
        ContextMenuLocation = contextMenuLocation;
    }

    public Rect TargetRect { get; }

    public Rect ScreenBounds { get; }

    public Widget Child { get; }

    public Widget Sheet { get; }

    public Orientation Orientation { get; }

    public ContextMenuLocation ContextMenuLocation { get; }

    public override Widget Build(BuildContext context)
    {
        return new CustomMultiChildLayout(
            @delegate: new ContextMenuAlignedChildrenDelegate(
                targetRect: TargetRect,
                screenBounds: ScreenBounds,
                orientation: Orientation,
                contextMenuLocation: ContextMenuLocation),
            children:
            [
                new LayoutId(id: ContextMenuChild.Child, child: Child),
                new LayoutId(id: ContextMenuChild.MenuSheet, child: Sheet),
            ]);
    }
}

internal sealed class ContextMenuAlignedChildrenDelegate(
    Rect targetRect,
    Rect screenBounds,
    Orientation orientation,
    ContextMenuLocation contextMenuLocation) : MultiChildLayoutDelegate
{
    public Rect TargetRect { get; } = targetRect;

    public Rect ScreenBounds { get; } = screenBounds;

    public Orientation Orientation { get; } = orientation;

    public ContextMenuLocation ContextMenuLocation { get; } = contextMenuLocation;

    public override void PerformLayout(Size size)
    {
        const double padding = ContextMenuRouteStaticState.KPadding;
        BoxConstraints constraints = BoxConstraints.Loose(size);

        double availableHeightForChild = ScreenBounds.Height - padding;
        double availableWidth = ScreenBounds.Width - (padding * 2.0);
        double availableWidthForChild = Orientation == Orientation.Portrait
            ? availableWidth
            : availableWidth - ContextMenuSheetState.KMenuWidth;
        DebugAssertions.Assert(availableWidthForChild >= 0.0);
        DebugAssertions.Assert(availableHeightForChild >= 0.0);

        Size childSize = LayoutChild(
            ContextMenuChild.Child,
            constraints.CopyWith(maxHeight: availableHeightForChild, maxWidth: availableWidthForChild));

        double availableHeightForMenu = Orientation == Orientation.Portrait
            ? availableHeightForChild - (childSize.Height + padding)
            : availableHeightForChild;

        Size menuSize = LayoutChild(
            ContextMenuChild.MenuSheet,
            constraints.CopyWith(maxHeight: availableHeightForMenu));

        double initialChildLeft;
        double initialChildTop;
        double maxClampedLeft;
        double maxClampedTop;
        Offset secondChildOffset;
        bool menuBeforeChild;
        if (Orientation == Orientation.Portrait)
        {
            menuBeforeChild = false;
            double totalHeight = childSize.Height + menuSize.Height + padding;
            double totalWidth = childSize.Width + padding;
            initialChildLeft = TargetRect.Center.Dx - (childSize.Width / 2.0);
            initialChildTop = TargetRect.Center.Dy - childSize.Height;
            double secondChildDx = ContextMenuLocation switch
            {
                ContextMenuLocation.Center => (childSize.Width / 2.0) - (menuSize.Width / 2.0),
                ContextMenuLocation.Left => 0.0,
                _ => childSize.Width - menuSize.Width,
            };
            secondChildOffset = new Offset(secondChildDx, childSize.Height + padding);
            maxClampedLeft = ScreenBounds.Right - totalWidth;
            maxClampedTop = ScreenBounds.Bottom - totalHeight;
        }
        else
        {
            menuBeforeChild = ContextMenuLocation == ContextMenuLocation.Right;
            double totalWidth = childSize.Width + menuSize.Width + padding;
            initialChildLeft = ScreenBounds.Center.Dx - (totalWidth / 2.0);
            initialChildTop = ScreenBounds.Center.Dy - (Math.Max(childSize.Height, menuSize.Height) / 2.0);
            double secondChildDx = menuBeforeChild ? menuSize.Width : childSize.Width;
            secondChildOffset = new Offset(secondChildDx + padding, 0.0);
            maxClampedLeft = ScreenBounds.Right - totalWidth;
            maxClampedTop = ScreenBounds.Bottom;
        }

        double clampedLeft =
            BoxConstraints.ClampDouble(initialChildLeft, ScreenBounds.Left + padding, maxClampedLeft);
        double clampedTop = BoxConstraints.ClampDouble(initialChildTop, ScreenBounds.Top + padding, maxClampedTop);
        var firstPosition = new Offset(clampedLeft, clampedTop);
        Offset secondPosition = firstPosition + secondChildOffset;

        PositionChild(ContextMenuChild.Child, menuBeforeChild ? secondPosition : firstPosition);
        PositionChild(ContextMenuChild.MenuSheet, menuBeforeChild ? firstPosition : secondPosition);
    }

    public override bool ShouldRelayout(MultiChildLayoutDelegate oldDelegate)
    {
        var old = (ContextMenuAlignedChildrenDelegate)oldDelegate;
        return old.TargetRect != TargetRect
               || old.ScreenBounds != ScreenBounds
               || old.Orientation != Orientation
               || old.ContextMenuLocation != ContextMenuLocation;
    }
}
