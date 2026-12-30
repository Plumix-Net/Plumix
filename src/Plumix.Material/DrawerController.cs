using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/drawer.dart

public enum DrawerAlignment
{
    Start,
    End,
}

public class DrawerController : StatefulWidget
{
    public DrawerController(
        Widget child,
        DrawerAlignment alignment,
        bool isDrawerOpen = false,
        Action<bool>? drawerCallback = null,
        DragStartBehavior dragStartBehavior = DragStartBehavior.Start,
        Color? scrimColor = null,
        double? edgeDragWidth = null,
        bool enableOpenDragGesture = true,
        bool drawerBarrierDismissible = true,
        Key? key = null) : base(key)
    {
        if (edgeDragWidth.HasValue
            && (!double.IsFinite(edgeDragWidth.Value) || edgeDragWidth.Value <= 0))
        {
            throw new ArgumentOutOfRangeException(
                nameof(edgeDragWidth),
                "Drawer edge drag width must be positive and finite.");
        }

        Child = child ?? throw new ArgumentNullException(nameof(child));
        Alignment = alignment;
        IsDrawerOpen = isDrawerOpen;
        DrawerCallback = drawerCallback;
        DragStartBehavior = dragStartBehavior;
        ScrimColor = scrimColor;
        EdgeDragWidth = edgeDragWidth;
        EnableOpenDragGesture = enableOpenDragGesture;
        DrawerBarrierDismissible = drawerBarrierDismissible;
    }

    public Widget Child { get; }

    public DrawerAlignment Alignment { get; }

    public bool IsDrawerOpen { get; }

    public Action<bool>? DrawerCallback { get; }

    public DragStartBehavior DragStartBehavior { get; }

    /// <summary>The color of the scrim that obscures the primary content while a drawer is open.</summary>
    /// <remarks>
    /// If null, <see cref="DrawerThemeData.ScrimColor"/> is used, then <see cref="ColorScheme.Scrim"/> at 32% opacity
    /// in Material 3 and <see cref="Colors.Black54"/> in Material 2.
    /// </remarks>
    public Color? ScrimColor { get; }

    public double? EdgeDragWidth { get; }

    public bool EnableOpenDragGesture { get; }

    public bool DrawerBarrierDismissible { get; }

    public static DrawerController? MaybeOf(BuildContext context)
    {
        return context.DependOnInheritedWidgetOfExactType<DrawerControllerScope>()?.Controller;
    }

    public static DrawerController Of(BuildContext context)
    {
        return MaybeOf(context)
               ?? throw new InvalidOperationException(
                   "DrawerController.Of() was called with a context that does not contain a DrawerController.");
    }

    public override State CreateState() => new DrawerControllerState();
}

public class DrawerControllerState : State<DrawerController>
{
    private const double Width = 304.0;
    private const double EdgeDragWidth = 20.0;
    private const double MinFlingVelocity = 365.0;
    private static readonly TimeSpan BaseSettleDuration = TimeSpan.FromMilliseconds(246);

    private readonly FocusScopeNode _focusScopeNode = new();
    private readonly LabeledGlobalKey<State> _drawerKey = new("drawer");
    private readonly LabeledGlobalKey<State> _gestureDetectorKey = new("drawer gesture detector");
    private AnimationController _controller = null!;
    private LocalHistoryEntry? _historyEntry;
    private bool _disposed;
    private bool _previouslyOpened;

    public override void InitState()
    {
        base.InitState();
        _controller = new AnimationController(duration: BaseSettleDuration, vsync: this);
        _controller.SetValue(Widget.IsDrawerOpen ? 1.0 : 0.0);
        _controller.AddListener(AnimationChanged);
        _controller.AddStatusListener(AnimationStatusChanged);
    }

    public override void Dispose()
    {
        _disposed = true;
        RemoveHistoryEntry();
        _controller.Dispose();
        _focusScopeNode.Dispose();
        base.Dispose();
    }

    public override void DidUpdateWidget(DrawerController oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        if (_controller.Status.IsAnimating())
        {
            // Don't snap the drawer open or shut while the user is dragging.
            return;
        }

        if (Widget.IsDrawerOpen != oldWidget.IsDrawerOpen)
        {
            _controller.SetValue(Widget.IsDrawerOpen ? 1.0 : 0.0);
        }
    }

    private void AnimationChanged()
    {
        SetState(() =>
        {
            // The animation controller's state is our build state, and it changed already.
        });
    }

    private void EnsureHistoryEntry()
    {
        if (_historyEntry is not null || ModalRoute.MaybeOf(Context) is not { } route)
        {
            return;
        }

        _historyEntry = new LocalHistoryEntry(onRemove: HandleHistoryEntryRemoved, impliesAppBarDismissal: false);
        route.AddLocalHistoryEntry(_historyEntry);
        FocusScope.Of(Context).SetFirstFocus(_focusScopeNode);
    }

    private void RemoveHistoryEntry()
    {
        _historyEntry?.Remove();
        _historyEntry = null;
    }

    private void AnimationStatusChanged(AnimationStatus status)
    {
        switch (status)
        {
            case AnimationStatus.Forward:
                EnsureHistoryEntry();
                break;
            case AnimationStatus.Reverse:
            case AnimationStatus.Dismissed:
                RemoveHistoryEntry();
                break;
        }
    }

    private void HandleHistoryEntryRemoved()
    {
        _historyEntry = null;
        if (_disposed || !Mounted)
        {
            return;
        }

        if (_controller.Status is not (AnimationStatus.Dismissed or AnimationStatus.Reverse))
        {
            Close();
        }
    }

    private void HandleDragDown(DragDownDetails details)
    {
        _ = details;
        _controller.Stop();
        EnsureHistoryEntry();
    }

    private void HandleDragCancel()
    {
        if (_controller.Status == AnimationStatus.Dismissed || _controller.IsAnimating)
        {
            return;
        }

        if (_controller.Value < 0.5)
        {
            Close();
        }
        else
        {
            Open();
        }
    }

    // The width is only an estimate until the drawer has been laid out.
    private double DrawerWidth => _drawerKey.CurrentContext?.FindRenderObject() is RenderBox box
        ? box.Size.Width
        : Width;

    private int DirectionFactor => (Directionality.Of(Context), Widget.Alignment) switch
    {
        (TextDirection.Rtl, DrawerAlignment.Start) => -1,
        (TextDirection.Rtl, _) => 1,
        (_, DrawerAlignment.Start) => 1,
        _ => -1,
    };

    private void Move(DragUpdateDetails details)
    {
        _controller.SetValue(_controller.Value + (details.PrimaryDelta!.Value / DrawerWidth * DirectionFactor));

        bool opened = _controller.Value > 0.5;
        if (opened != _previouslyOpened)
        {
            Widget.DrawerCallback?.Invoke(opened);
        }

        _previouslyOpened = opened;
    }

    private void Settle(DragEndDetails details)
    {
        if (_controller.Status == AnimationStatus.Dismissed)
        {
            return;
        }

        double xVelocity = details.Velocity.PixelsPerSecond.Dx;
        if (Math.Abs(xVelocity) >= MinFlingVelocity)
        {
            double visualVelocity = xVelocity / DrawerWidth * DirectionFactor;
            _controller.Fling(visualVelocity);
            if (visualVelocity < 0.0)
            {
                // We explicitly remove the history entry here because the drawer may already be animating closed
                // (AnimationStatus.Reverse) when the drag begins. In that case, flinging it closed again does not
                // change the animation status, so the status listener will not fire.
                RemoveHistoryEntry();
            }

            Widget.DrawerCallback?.Invoke(visualVelocity > 0.0);
        }
        else if (_controller.Value < 0.5)
        {
            Close();
        }
        else
        {
            Open();
        }
    }

    /// <summary>
    /// Starts an animation to open the drawer. Typically called by <see cref="ScaffoldState.OpenDrawer"/>.
    /// </summary>
    public void Open()
    {
        _controller.Fling();
        Widget.DrawerCallback?.Invoke(true);
    }

    /// <summary>Starts an animation to close the drawer.</summary>
    public void Close()
    {
        _controller.Fling(velocity: -1.0);
        // Explicitly removed here for the same reason as in Settle.
        RemoveHistoryEntry();
        Widget.DrawerCallback?.Invoke(false);
    }

    private AlignmentDirectional DrawerOuterAlignment => Widget.Alignment == DrawerAlignment.Start
        ? AlignmentDirectional.CenterStart
        : AlignmentDirectional.CenterEnd;

    private AlignmentDirectional DrawerInnerAlignment => Widget.Alignment == DrawerAlignment.Start
        ? AlignmentDirectional.CenterEnd
        : AlignmentDirectional.CenterStart;

    private double ResolveDragAreaWidth(BuildContext context)
    {
        if (Widget.EdgeDragWidth is { } edgeDragWidth)
        {
            return edgeDragWidth;
        }

        EdgeInsets padding = MediaQuery.PaddingOf(context);
        bool isOnLeft = (Widget.Alignment == DrawerAlignment.Start)
                        == (Directionality.Of(context) == TextDirection.Ltr);
        return EdgeDragWidth + (isOnLeft ? padding.Left : padding.Right);
    }

    private Widget BuildDrawer(BuildContext context)
    {
        bool isDesktop = Theme.Of(context).Platform
            is TargetPlatform.MacOS or TargetPlatform.Linux or TargetPlatform.Windows;
        double dragAreaWidth = ResolveDragAreaWidth(context);

        if (_controller.Status == AnimationStatus.Dismissed)
        {
            if (!Widget.EnableOpenDragGesture || isDesktop)
            {
                return SizedBox.Shrink();
            }

            return new Align(
                alignment: DrawerOuterAlignment,
                child: new GestureDetector(
                    key: _gestureDetectorKey,
                    onHorizontalDragUpdate: Move,
                    onHorizontalDragEnd: Settle,
                    behavior: HitTestBehavior.Translucent,
                    excludeFromSemantics: true,
                    dragStartBehavior: Widget.DragStartBehavior,
                    child: new LimitedBox(
                        maxHeight: 0.0,
                        child: new SizedBox(width: dragAreaWidth, height: double.PositiveInfinity))));
        }

        bool platformHasBackButton = PlatformDefaults.TargetPlatform == TargetPlatform.Android;
        ThemeData theme = Theme.Of(context);
        Color scrimColor = Widget.ScrimColor
                           ?? DrawerTheme.Of(context).ScrimColor
                           ?? (theme.UseMaterial3 ? Drawer.DefaultM3ScrimColor(theme) : Colors.Black54);
        Widget drawerScrim = new ColoredBox(
            color: scrimColor.WithValues(alpha: scrimColor.A * _controller.Value),
            child: new LimitedBox(maxWidth: 0.0, maxHeight: 0.0, child: SizedBox.Expand()));

        Widget child = new DrawerControllerScope(
            controller: Widget,
            child: new RepaintBoundary(
                child: new Stack(
                    children:
                    [
                        new BlockSemantics(
                            // On Android, the back button is used to dismiss a modal.
                            child: new ExcludeSemantics(
                                excluding: platformHasBackButton,
                                child: new GestureDetector(
                                    onTap: Widget.DrawerBarrierDismissible ? Close : null,
                                    child: new Semantics(
                                        label: MaterialLocalizations.Of(context).ModalBarrierDismissLabel,
                                        child: drawerScrim)))),
                        new Align(
                            alignment: DrawerOuterAlignment,
                            child: new Align(
                                alignment: DrawerInnerAlignment,
                                widthFactor: _controller.Value,
                                child: new RepaintBoundary(
                                    child: new FocusScope(
                                        key: _drawerKey,
                                        focusScopeNode: _focusScopeNode,
                                        child: Widget.Child)))),
                    ])));

        if (isDesktop)
        {
            return child;
        }

        return new GestureDetector(
            key: _gestureDetectorKey,
            onHorizontalDragDown: HandleDragDown,
            onHorizontalDragUpdate: Move,
            onHorizontalDragEnd: Settle,
            onHorizontalDragCancel: HandleDragCancel,
            excludeFromSemantics: true,
            dragStartBehavior: Widget.DragStartBehavior,
            child: child);
    }

    public override Widget Build(BuildContext context)
    {
        DebugAssertions.Assert(MaterialDebug.DebugCheckHasMaterialLocalizations(context));
        return ListTileTheme.Merge(style: ListTileStyle.Drawer, child: BuildDrawer(context));
    }
}

internal sealed class DrawerControllerScope : InheritedWidget
{
    public DrawerControllerScope(
        DrawerController controller,
        Widget child,
        Key? key = null) : base(child, key)
    {
        Controller = controller ?? throw new ArgumentNullException(nameof(controller));
    }

    public DrawerController Controller { get; }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !ReferenceEquals(((DrawerControllerScope)oldWidget).Controller, Controller);
    }
}
