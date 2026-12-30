using System.Collections.Generic;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity sources:
// material_ui/lib/src/bottom_sheet.dart
// material_ui/lib/src/bottom_sheet_theme.dart

public delegate void BottomSheetDragStartHandler(DragStartDetails details);

public delegate void BottomSheetDragEndHandler(DragEndDetails details, bool isClosing);

public class BottomSheet : StatefulWidget
{
    internal static readonly TimeSpan EnterDuration = TimeSpan.FromMilliseconds(250);
    internal static readonly TimeSpan ExitDuration = TimeSpan.FromMilliseconds(200);

    internal static readonly Curve ModalBottomSheetCurve = Easing.LegacyDecelerate;
    internal const double MinFlingVelocity = 700.0;
    internal const double CloseProgressThreshold = 0.5;

    public BottomSheet(
        Action onClosing,
        WidgetBuilder builder,
        AnimationController? animationController = null,
        bool enableDrag = true,
        bool? showDragHandle = null,
        Color? dragHandleColor = null,
        Size? dragHandleSize = null,
        BottomSheetDragStartHandler? onDragStart = null,
        BottomSheetDragEndHandler? onDragEnd = null,
        Color? backgroundColor = null,
        Color? shadowColor = null,
        double? elevation = null,
        ShapeBorder? shape = null,
        Clip? clipBehavior = null,
        BoxConstraints? constraints = null,
        Key? key = null) : base(key)
    {
        ArgumentNullException.ThrowIfNull(onClosing);
        ArgumentNullException.ThrowIfNull(builder);
        ValidateElevation(elevation, nameof(elevation));
        ValidateHandleSize(dragHandleSize);
        OnClosing = onClosing;
        Builder = builder;
        AnimationController = animationController;
        EnableDrag = enableDrag;
        ShowDragHandle = showDragHandle;
        DragHandleColor = dragHandleColor;
        DragHandleSize = dragHandleSize;
        OnDragStart = onDragStart;
        OnDragEnd = onDragEnd;
        BackgroundColor = backgroundColor;
        ShadowColor = shadowColor;
        Elevation = elevation;
        Shape = shape;
        ClipBehavior = clipBehavior;
        Constraints = constraints;
    }

    // Dart's private `BottomSheet._`, used by the modal bottom sheet.
    internal BottomSheet(
        bool deferClosingAnimation,
        Action onClosing,
        WidgetBuilder builder,
        AnimationController? animationController = null,
        bool enableDrag = true,
        bool? showDragHandle = null,
        BottomSheetDragStartHandler? onDragStart = null,
        BottomSheetDragEndHandler? onDragEnd = null,
        Color? backgroundColor = null,
        double? elevation = null,
        ShapeBorder? shape = null,
        Clip? clipBehavior = null,
        BoxConstraints? constraints = null) : this(
            onClosing: onClosing,
            builder: builder,
            animationController: animationController,
            enableDrag: enableDrag,
            showDragHandle: showDragHandle,
            onDragStart: onDragStart,
            onDragEnd: onDragEnd,
            backgroundColor: backgroundColor,
            elevation: elevation,
            shape: shape,
            clipBehavior: clipBehavior,
            constraints: constraints)
    {
        DeferClosingAnimation = deferClosingAnimation;
    }

    /// <summary>
    /// When true, the end of a drag does not start a closing fling on <see cref="AnimationController"/> before
    /// invoking <see cref="OnClosing"/>, so the owner (the modal bottom sheet) can first check for a pop veto, such
    /// as that of a <see cref="PopScope"/>.
    /// </summary>
    internal bool DeferClosingAnimation { get; }

    public AnimationController? AnimationController { get; }
    public Action OnClosing { get; }
    public WidgetBuilder Builder { get; }
    public bool EnableDrag { get; }
    public bool? ShowDragHandle { get; }
    public Color? DragHandleColor { get; }
    public Size? DragHandleSize { get; }
    public BottomSheetDragStartHandler? OnDragStart { get; }
    public BottomSheetDragEndHandler? OnDragEnd { get; }
    public Color? BackgroundColor { get; }
    public Color? ShadowColor { get; }
    public double? Elevation { get; }
    public ShapeBorder? Shape { get; }
    public Clip? ClipBehavior { get; }
    public BoxConstraints? Constraints { get; }

    public static AnimationController CreateAnimationController(
        ITickerProvider? vsync = null,
        AnimationStyle? sheetAnimationStyle = null) =>
        new(
            duration: sheetAnimationStyle?.Duration ?? EnterDuration,
            reverseDuration: sheetAnimationStyle?.ReverseDuration ?? ExitDuration,
            debugLabel: "BottomSheet",
            vsync: vsync);

    public override State CreateState() => new BottomSheetState();

    /// <summary>The Material 3 token defaults, used regardless of <see cref="ThemeData.UseMaterial3"/>.</summary>
    internal static BottomSheetThemeData Material3Defaults(ThemeData theme) => new(
        BackgroundColor: theme.ColorScheme.SurfaceContainerLow,
        SurfaceTintColor: Colors.Transparent,
        Elevation: 1,
        ModalElevation: 1,
        ShadowColor: Colors.Transparent,
        Shape: new RoundedRectangleBorder(borderRadius: BorderRadius.Only(topLeft: 28.0, topRight: 28.0)),
        DragHandleColor: theme.ColorScheme.OnSurfaceVariant,
        DragHandleSize: new Size(32, 4),
        Constraints: new BoxConstraints(MaxWidth: 640),
        ModalBarrierColor: theme.ColorScheme.Scrim.WithOpacity(0.32));

    internal static BottomSheetThemeData ResolveDefaults(ThemeData theme) =>
        theme.UseMaterial3 ? Material3Defaults(theme) : new BottomSheetThemeData();

    private static void ValidateElevation(double? value, string name)
    {
        if (value.HasValue && (!double.IsFinite(value.Value) || value.Value < 0))
            throw new ArgumentOutOfRangeException(name);
    }

    private static void ValidateHandleSize(Size? value)
    {
        if (value.HasValue
            && (!double.IsFinite(value.Value.Width) || !double.IsFinite(value.Value.Height)
                || value.Value.Width < 0 || value.Value.Height < 0))
            throw new ArgumentOutOfRangeException(nameof(value));
    }

    private sealed class BottomSheetState : State<BottomSheet>
    {
        private const string MissingControllerMessage =
            "'BottomSheet.animationController' cannot be null when 'BottomSheet.enableDrag' or "
            + "'BottomSheet.showDragHandle' is true. Use 'BottomSheet.createAnimationController' to create one, or "
            + "provide another AnimationController.";

        private readonly GlobalKey _childKey = new LabeledGlobalKey<State>("BottomSheet child");
        private readonly HashSet<WidgetState> _dragHandleStates = [];

        private double ChildHeight => ((RenderBox)_childKey.CurrentContext!.FindRenderObject()!).Size.Height;

        private bool DismissUnderway => Widget.AnimationController!.Status == AnimationStatus.Reverse;

        private void HandleDragStart(DragStartDetails details)
        {
            SetState(() => _dragHandleStates.Add(WidgetState.Dragged));
            Widget.OnDragStart?.Invoke(details);
        }

        private void HandleDragUpdate(DragUpdateDetails details)
        {
            DebugAssertions.Assert(
                (Widget.EnableDrag || (Widget.ShowDragHandle ?? false)) && Widget.AnimationController is not null,
                MissingControllerMessage);
            if (DismissUnderway)
            {
                return;
            }

            AnimationController controller = Widget.AnimationController!;
            controller.SetValue(controller.Value - (details.PrimaryDelta!.Value / ChildHeight));
        }

        private void HandleDragEnd(DragEndDetails details)
        {
            DebugAssertions.Assert(
                (Widget.EnableDrag || (Widget.ShowDragHandle ?? false)) && Widget.AnimationController is not null,
                MissingControllerMessage);
            if (DismissUnderway)
            {
                return;
            }

            SetState(() => _dragHandleStates.Remove(WidgetState.Dragged));
            AnimationController controller = Widget.AnimationController!;
            bool isClosing = false;
            if (details.Velocity.PixelsPerSecond.Dy > MinFlingVelocity)
            {
                double flingVelocity = -details.Velocity.PixelsPerSecond.Dy / ChildHeight;
                if (!Widget.DeferClosingAnimation && controller.Value > 0.0)
                {
                    controller.Fling(flingVelocity);
                }

                if (flingVelocity < 0.0)
                {
                    isClosing = true;
                }
            }
            else if (controller.Value < CloseProgressThreshold)
            {
                if (!Widget.DeferClosingAnimation && controller.Value > 0.0)
                {
                    controller.Fling(-1.0);
                }

                isClosing = true;
            }
            else
            {
                controller.Forward();
            }

            Widget.OnDragEnd?.Invoke(details, isClosing);

            if (isClosing)
            {
                Widget.OnClosing();
            }
        }

        private bool ExtentChanged(DraggableScrollableNotification notification)
        {
            if (Math.Abs(notification.Extent - notification.MinExtent) < Constants.PrecisionErrorTolerance
                && notification.ShouldCloseOnMinExtent)
            {
                Widget.OnClosing();
            }

            return false;
        }

        private void HandleDragHandleHover(bool hovering)
        {
            if (hovering == _dragHandleStates.Contains(WidgetState.Hovered))
            {
                return;
            }

            SetState(() =>
            {
                if (hovering)
                {
                    _dragHandleStates.Add(WidgetState.Hovered);
                }
                else
                {
                    _dragHandleStates.Remove(WidgetState.Hovered);
                }
            });
        }

        public override Widget Build(BuildContext context)
        {
            BottomSheetThemeData bottomSheetTheme = Theme.Of(context).BottomSheetTheme;
            BottomSheetThemeData defaults = ResolveDefaults(Theme.Of(context));
            BoxConstraints? constraints = Widget.Constraints ?? bottomSheetTheme.Constraints ?? defaults.Constraints;
            Color? color = Widget.BackgroundColor ?? bottomSheetTheme.BackgroundColor ?? defaults.BackgroundColor;
            Color? surfaceTintColor = bottomSheetTheme.SurfaceTintColor ?? defaults.SurfaceTintColor;
            Color? shadowColor = Widget.ShadowColor ?? bottomSheetTheme.ShadowColor ?? defaults.ShadowColor;
            double elevation = Widget.Elevation ?? bottomSheetTheme.Elevation ?? defaults.Elevation ?? 0;
            ShapeBorder? shape = Widget.Shape ?? bottomSheetTheme.Shape ?? defaults.Shape;
            Clip clipBehavior = Widget.ClipBehavior ?? bottomSheetTheme.ClipBehavior ?? Clip.None;
            bool showDragHandle = Widget.ShowDragHandle
                                  ?? (Widget.EnableDrag && (bottomSheetTheme.ShowDragHandle ?? false));

            Widget? dragHandle = null;
            if (showDragHandle)
            {
                dragHandle = new DragHandle(
                    onSemanticsTap: Widget.OnClosing,
                    handleHover: HandleDragHandleHover,
                    states: _dragHandleStates,
                    dragHandleColor: Widget.DragHandleColor,
                    dragHandleSize: Widget.DragHandleSize);

                // Only add BottomSheetGestureDetector to the drag handle when the rest of the bottom sheet is not
                // draggable. If the whole bottom sheet is draggable, no need to add it.
                if (!Widget.EnableDrag)
                {
                    dragHandle = new BottomSheetGestureDetector(
                        onVerticalDragStart: HandleDragStart,
                        onVerticalDragUpdate: HandleDragUpdate,
                        onVerticalDragEnd: HandleDragEnd,
                        child: dragHandle);
                }
            }

            Widget bottomSheet = new Material(
                key: _childKey,
                color: color,
                elevation: elevation,
                surfaceTintColor: surfaceTintColor,
                shadowColor: shadowColor,
                shape: shape,
                clipBehavior: clipBehavior,
                child: new NotificationListener<DraggableScrollableNotification>(
                    onNotification: ExtentChanged,
                    child: !showDragHandle
                        ? Widget.Builder(context)
                        : new Stack(
                            alignment: Alignment.TopCenter,
                            children:
                            [
                                dragHandle!,
                                new Padding(
                                    EdgeInsets.Only(top: WidgetConstants.MinInteractiveDimension),
                                    Widget.Builder(context)),
                            ])));

            if (constraints is { } boxConstraints)
            {
                bottomSheet = new Align(
                    alignment: Alignment.BottomCenter,
                    heightFactor: 1.0,
                    child: new ConstrainedBox(boxConstraints, bottomSheet));
            }

            return !Widget.EnableDrag
                ? bottomSheet
                : new BottomSheetGestureDetector(
                    onVerticalDragStart: HandleDragStart,
                    onVerticalDragUpdate: HandleDragUpdate,
                    onVerticalDragEnd: HandleDragEnd,
                    child: bottomSheet);
        }
    }
}

internal sealed class DragHandle : StatelessWidget
{
    public DragHandle(
        Action? onSemanticsTap,
        Action<bool> handleHover,
        IReadOnlySet<WidgetState> states,
        Color? dragHandleColor = null,
        Size? dragHandleSize = null,
        Key? key = null) : base(key)
    {
        OnSemanticsTap = onSemanticsTap;
        HandleHover = handleHover ?? throw new ArgumentNullException(nameof(handleHover));
        States = states;
        DragHandleColor = dragHandleColor;
        DragHandleSize = dragHandleSize;
    }

    public Action? OnSemanticsTap { get; }
    public Action<bool> HandleHover { get; }
    public IReadOnlySet<WidgetState> States { get; }
    public Color? DragHandleColor { get; }
    public Size? DragHandleSize { get; }

    public override Widget Build(BuildContext context)
    {
        BottomSheetThemeData bottomSheetTheme = Theme.Of(context).BottomSheetTheme;
        BottomSheetThemeData m3Defaults = BottomSheet.Material3Defaults(Theme.Of(context));
        Size handleSize = DragHandleSize ?? bottomSheetTheme.DragHandleSize ?? m3Defaults.DragHandleSize!.Value;
        Color? color = WidgetStateProperty<Color?>.ResolveAs(DragHandleColor, States)
                      ?? WidgetStateProperty<Color?>.ResolveAs(bottomSheetTheme.DragHandleColor, States)
                      ?? m3Defaults.DragHandleColor;

        return new MouseRegion(
            onEnter: _ => HandleHover(true),
            onExit: _ => HandleHover(false),
            child: new Semantics(
                label: MaterialLocalizations.Of(context).ModalBarrierDismissLabel,
                button: true,
                container: true,
                onTap: OnSemanticsTap,
                child: new SizedBox(
                    width: Math.Max(handleSize.Width, WidgetConstants.MinInteractiveDimension),
                    height: Math.Max(handleSize.Height, WidgetConstants.MinInteractiveDimension),
                    child: new Center(
                        child: new Container(
                            width: handleSize.Width,
                            height: handleSize.Height,
                            decoration: new BoxDecoration(
                                Color: color,
                                BorderRadius: BorderRadius.Circular(handleSize.Height / 2)))))));
    }
}

internal sealed class BottomSheetGestureDetector : StatelessWidget
{
    public BottomSheetGestureDetector(
        Widget child,
        Action<DragStartDetails> onVerticalDragStart,
        Action<DragUpdateDetails> onVerticalDragUpdate,
        Action<DragEndDetails> onVerticalDragEnd,
        Key? key = null) : base(key)
    {
        Child = child ?? throw new ArgumentNullException(nameof(child));
        OnVerticalDragStart = onVerticalDragStart;
        OnVerticalDragUpdate = onVerticalDragUpdate;
        OnVerticalDragEnd = onVerticalDragEnd;
    }

    public Widget Child { get; }
    public Action<DragStartDetails> OnVerticalDragStart { get; }
    public Action<DragUpdateDetails> OnVerticalDragUpdate { get; }
    public Action<DragEndDetails> OnVerticalDragEnd { get; }

    public override Widget Build(BuildContext context) => new RawGestureDetector(
        excludeFromSemantics: true,
        gestures: new Dictionary<Type, IGestureRecognizerFactory>
        {
            [typeof(VerticalDragGestureRecognizer)] =
                new GestureRecognizerFactoryWithHandlers<VerticalDragGestureRecognizer>(
                    () => new VerticalDragGestureRecognizer(debugOwner: this),
                    recognizer =>
                    {
                        recognizer.OnStart = OnVerticalDragStart;
                        recognizer.OnUpdate = OnVerticalDragUpdate;
                        recognizer.OnEnd = OnVerticalDragEnd;
                        recognizer.OnlyAcceptDragOnThreshold = true;
                    }),
        },
        child: Child);
}

internal sealed class BottomSheetLayoutWithSizeListener : SingleChildRenderObjectWidget
{
    public BottomSheetLayoutWithSizeListener(
        Action<Size> onChildSizeChanged,
        double animationValue,
        bool isScrollControlled,
        double scrollControlDisabledMaxHeightRatio,
        Widget child) : base(child)
    {
        OnChildSizeChanged = onChildSizeChanged ?? throw new ArgumentNullException(nameof(onChildSizeChanged));
        AnimationValue = animationValue;
        IsScrollControlled = isScrollControlled;
        ScrollControlDisabledMaxHeightRatio = scrollControlDisabledMaxHeightRatio;
    }

    public Action<Size> OnChildSizeChanged { get; }
    public double AnimationValue { get; }
    public bool IsScrollControlled { get; }
    public double ScrollControlDisabledMaxHeightRatio { get; }

    public override RenderObject CreateRenderObject(BuildContext context) =>
        new RenderBottomSheetLayoutWithSizeListener(
            OnChildSizeChanged,
            AnimationValue,
            IsScrollControlled,
            ScrollControlDisabledMaxHeightRatio);

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        var layout = (RenderBottomSheetLayoutWithSizeListener)renderObject;
        layout.OnChildSizeChanged = OnChildSizeChanged;
        layout.AnimationValue = AnimationValue;
        layout.IsScrollControlled = IsScrollControlled;
        layout.ScrollControlDisabledMaxHeightRatio = ScrollControlDisabledMaxHeightRatio;
    }
}

internal sealed class RenderBottomSheetLayoutWithSizeListener : RenderShiftedBox
{
    private Size _lastSize;
    private Action<Size> _onChildSizeChanged;
    private double _animationValue;
    private bool _isScrollControlled;
    private double _scrollControlDisabledMaxHeightRatio;

    public RenderBottomSheetLayoutWithSizeListener(
        Action<Size> onChildSizeChanged,
        double animationValue,
        bool isScrollControlled,
        double scrollControlDisabledMaxHeightRatio) : base(null)
    {
        _onChildSizeChanged = onChildSizeChanged;
        _animationValue = animationValue;
        _isScrollControlled = isScrollControlled;
        _scrollControlDisabledMaxHeightRatio = scrollControlDisabledMaxHeightRatio;
    }

    public Action<Size> OnChildSizeChanged
    {
        get => _onChildSizeChanged;
        set
        {
            if (_onChildSizeChanged == value) return;
            _onChildSizeChanged = value;
            MarkNeedsLayout();
        }
    }

    public double AnimationValue
    {
        get => _animationValue;
        set
        {
            if (_animationValue.Equals(value)) return;
            _animationValue = value;
            MarkNeedsLayout();
        }
    }

    public bool IsScrollControlled
    {
        get => _isScrollControlled;
        set
        {
            if (_isScrollControlled == value) return;
            _isScrollControlled = value;
            MarkNeedsLayout();
        }
    }

    public double ScrollControlDisabledMaxHeightRatio
    {
        get => _scrollControlDisabledMaxHeightRatio;
        set
        {
            if (_scrollControlDisabledMaxHeightRatio.Equals(value)) return;
            _scrollControlDisabledMaxHeightRatio = value;
            MarkNeedsLayout();
        }
    }

    protected override double ComputeMinIntrinsicWidth(double height) => 0.0;

    protected override double ComputeMaxIntrinsicWidth(double height) => 0.0;

    protected override double ComputeMinIntrinsicHeight(double width) => 0.0;

    protected override double ComputeMaxIntrinsicHeight(double width) => 0.0;

    protected override Size ComputeDryLayout(BoxConstraints constraints) => constraints.Biggest;

    protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline)
    {
        if (Child is not { } child)
        {
            return null;
        }

        BoxConstraints childConstraints = GetConstraintsForChild(constraints);
        if (child.GetDryBaseline(childConstraints, baseline) is not { } result)
        {
            return null;
        }

        Size childSize = childConstraints.IsTight ? childConstraints.Smallest : child.GetDryLayout(childConstraints);
        return result + GetPositionForChild(constraints.Biggest, childSize).Dy;
    }

    protected override void PerformLayout()
    {
        Size = Constraints.Biggest;
        if (Child is null) return;
        BoxConstraints childConstraints = GetConstraintsForChild(Constraints);
        DebugAssertions.Assert(childConstraints.DebugAssertIsValid(isAppliedConstraint: true));
        Child.Layout(childConstraints, parentUsesSize: !childConstraints.IsTight);
        Size childSize = childConstraints.IsTight ? childConstraints.Smallest : Child.Size;
        ((BoxParentData)Child.parentData!).offset = GetPositionForChild(Size, childSize);
        if (_lastSize == childSize) return;
        _lastSize = childSize;
        OnChildSizeChanged(_lastSize);
    }

    private BoxConstraints GetConstraintsForChild(BoxConstraints constraints) => new(
        MinWidth: constraints.MaxWidth,
        MaxWidth: constraints.MaxWidth,
        MaxHeight: IsScrollControlled
            ? constraints.MaxHeight
            : constraints.MaxHeight * ScrollControlDisabledMaxHeightRatio);

    private Offset GetPositionForChild(Size size, Size childSize) =>
        new(0.0, size.Height - (childSize.Height * AnimationValue));
}

internal sealed class ModalBottomSheet<T> : StatefulWidget
{
    public ModalBottomSheet(
        ModalBottomSheetRoute<T> route,
        Color? backgroundColor = null,
        double? elevation = null,
        ShapeBorder? shape = null,
        Clip? clipBehavior = null,
        BoxConstraints? constraints = null,
        bool isScrollControlled = false,
        double scrollControlDisabledMaxHeightRatio =
            ModalBottomSheetRoute<T>.DefaultScrollControlDisabledMaxHeightRatio,
        bool enableDrag = true,
        bool showDragHandle = false,
        AnimationStyle? animationStyle = null,
        Key? key = null) : base(key)
    {
        Route = route ?? throw new ArgumentNullException(nameof(route));
        BackgroundColor = backgroundColor;
        Elevation = elevation;
        Shape = shape;
        ClipBehavior = clipBehavior;
        Constraints = constraints;
        IsScrollControlled = isScrollControlled;
        ScrollControlDisabledMaxHeightRatio = scrollControlDisabledMaxHeightRatio;
        EnableDrag = enableDrag;
        ShowDragHandle = showDragHandle;
        AnimationStyle = animationStyle;
    }

    public ModalBottomSheetRoute<T> Route { get; }
    public Color? BackgroundColor { get; }
    public double? Elevation { get; }
    public ShapeBorder? Shape { get; }
    public Clip? ClipBehavior { get; }
    public BoxConstraints? Constraints { get; }
    public bool IsScrollControlled { get; }
    public double ScrollControlDisabledMaxHeightRatio { get; }
    public bool EnableDrag { get; }
    public bool ShowDragHandle { get; }
    public AnimationStyle? AnimationStyle { get; }

    public override State CreateState() => new ModalBottomSheetState<T>();
}

internal sealed class ModalBottomSheetState<T> : State<ModalBottomSheet<T>>
{
    private CurvedAnimation _curvedSheetAnimation = null!;
    private ProxyAnimation _sheetAnimation = null!;

    // The CurvedAnimation created for the most recent drag end, tracked so it can
    // be disposed when it is replaced or the state is disposed.
    private CurvedAnimation? _dragEndCurvedAnimation;
    private int _dragSession;

    public override void InitState()
    {
        base.InitState();
        _curvedSheetAnimation = new CurvedAnimation(
            Widget.Route.Animation,
            curve: Widget.AnimationStyle?.Curve ?? BottomSheet.ModalBottomSheetCurve,
            reverseCurve: Widget.AnimationStyle?.ReverseCurve ?? BottomSheet.ModalBottomSheetCurve);
        _sheetAnimation = new ProxyAnimation(_curvedSheetAnimation);
    }

    public override void DidUpdateWidget(ModalBottomSheet<T> oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        DebugAssertions.Assert(ReferenceEquals(oldWidget.Route, Widget.Route));
        DebugAssertions.Assert(Equals(
            _curvedSheetAnimation.Curve,
            Widget.AnimationStyle?.Curve ?? BottomSheet.ModalBottomSheetCurve));
        DebugAssertions.Assert(Equals(
            _curvedSheetAnimation.ReverseCurve,
            Widget.AnimationStyle?.ReverseCurve ?? BottomSheet.ModalBottomSheetCurve));
    }

    public override void Dispose()
    {
        // Detach to avoid leaking listeners on the route animation.
        _sheetAnimation.Parent = AnimationConstants.KAlwaysDismissedAnimation;
        _curvedSheetAnimation.Dispose();
        _dragEndCurvedAnimation?.Dispose();
        base.Dispose();
    }

    public override Widget Build(BuildContext context)
    {
        DebugAssertions.Assert(WidgetsDebug.DebugCheckHasMediaQuery(context));
        DebugAssertions.Assert(MaterialDebug.DebugCheckHasMaterialLocalizations(context));
        string routeLabel = GetRouteLabel(MaterialLocalizations.Of(context));

        return new AnimatedBuilder(
            animation: _sheetAnimation,
            child: new BottomSheet(
                deferClosingAnimation: true,
                animationController: Widget.Route.SheetAnimationController,
                onClosing: HandleClosing,
                builder: Widget.Route.Builder,
                backgroundColor: Widget.BackgroundColor,
                elevation: Widget.Elevation,
                shape: Widget.Shape,
                clipBehavior: Widget.ClipBehavior,
                constraints: Widget.Constraints,
                enableDrag: Widget.EnableDrag,
                showDragHandle: Widget.ShowDragHandle,
                onDragStart: HandleDragStart,
                onDragEnd: HandleDragEnd),
            builder: (_, child) => new Semantics(
                label: routeLabel,
                scopesRoute: true,
                namesRoute: true,
                explicitChildNodes: true,
                child: new ClipRect(
                    child: new BottomSheetLayoutWithSizeListener(
                        onChildSizeChanged: size =>
                            Widget.Route.DidChangeBarrierSemanticsClip(EdgeInsets.FromLTRB(0, 0, 0, size.Height)),
                        animationValue: _sheetAnimation.Value,
                        isScrollControlled: Widget.IsScrollControlled,
                        scrollControlDisabledMaxHeightRatio: Widget.ScrollControlDisabledMaxHeightRatio,
                        child: child!))));
    }

    private static string GetRouteLabel(MaterialLocalizations localizations) =>
        PlatformDefaults.TargetPlatform is TargetPlatform.IOS or TargetPlatform.MacOS
            ? string.Empty
            : localizations.DialogLabel;

    private void HandleDragStart(DragStartDetails details)
    {
        _dragSession++;
        // Allow the sheet to track the user's finger accurately.
        _sheetAnimation.Parent = Widget.Route.Animation;
        // The CurvedAnimation from the previous drag end is no longer the parent of
        // _sheetAnimation, so dispose it to avoid leaking its listeners on the route animation.
        _dragEndCurvedAnimation?.Dispose();
        _dragEndCurvedAnimation = null;
    }

    private void RebindSheetAnimation()
    {
        double currentProgress = Widget.Route.Animation.Value;

        // Rebind the animation using CurvedAnimation and Split so the remaining transition continues smoothly from
        // the exact point where the drag gesture ended.
        CurvedAnimation? oldDragEndCurvedAnimation = _dragEndCurvedAnimation;
        _dragEndCurvedAnimation = new CurvedAnimation(
            Widget.Route.Animation,
            curve: new Split(
                currentProgress,
                endCurve: Widget.AnimationStyle?.Curve ?? BottomSheet.ModalBottomSheetCurve),
            reverseCurve: new Split(
                currentProgress,
                endCurve: Widget.AnimationStyle?.ReverseCurve ?? BottomSheet.ModalBottomSheetCurve));
        _sheetAnimation.Parent = _dragEndCurvedAnimation;
        // Dispose the previous drag-end CurvedAnimation only after detaching it from _sheetAnimation.
        oldDragEndCurvedAnimation?.Dispose();
    }

    private void HandleDragEnd(DragEndDetails details, bool isClosing)
    {
        // When closing, defer rebinding until the pop attempt resolves so the CurvedAnimation locks onto the final
        // animation direction (reverse if popped, forward if vetoed).
        if (isClosing)
        {
            return;
        }

        RebindSheetAnimation();
    }

    private void HandleClosing() => EventLoop.RunAsync(async () =>
    {
        int dragSession = _dragSession;
        if (Widget.Route.IsCurrent)
        {
            await Navigator.MaybePop(Context);
        }

        if (!Mounted || _dragSession != dragSession)
        {
            return;
        }

        AnimationController controller = Widget.Route.SheetAnimationController;
        if (Widget.Route.IsActive && !controller.IsCompleted)
        {
            controller.Forward();
        }

        if (ReferenceEquals(_sheetAnimation.Parent, Widget.Route.Animation))
        {
            RebindSheetAnimation();
        }
    });
}

public class ModalBottomSheetRoute<T> : PopupRoute
{
    internal override Type ResultType => typeof(T);

    public const double DefaultScrollControlDisabledMaxHeightRatio = 9.0 / 16.0;

    private readonly ValueNotifier<EdgeInsets> _clipDetailsNotifier = new(default);
    private AnimationController? _animationController;

    public ModalBottomSheetRoute(
        WidgetBuilder builder,
        bool isScrollControlled,
        CapturedThemes? capturedThemes = null,
        double scrollControlDisabledMaxHeightRatio = DefaultScrollControlDisabledMaxHeightRatio,
        string? barrierLabel = null,
        string? barrierOnTapHint = null,
        Color? backgroundColor = null,
        double? elevation = null,
        ShapeBorder? shape = null,
        Clip? clipBehavior = null,
        BoxConstraints? constraints = null,
        Color? modalBarrierColor = null,
        bool isDismissible = true,
        bool enableDrag = true,
        bool? showDragHandle = null,
        bool useSafeArea = false,
        Offset? anchorPoint = null,
        RouteSettings? settings = null,
        AnimationController? transitionAnimationController = null,
        AnimationStyle? sheetAnimationStyle = null,
        bool? requestFocus = null) : base(settings, requestFocus: requestFocus)
    {
        ArgumentNullException.ThrowIfNull(builder);
        if (!double.IsFinite(scrollControlDisabledMaxHeightRatio) || scrollControlDisabledMaxHeightRatio <= 0)
            throw new ArgumentOutOfRangeException(nameof(scrollControlDisabledMaxHeightRatio));
        if (elevation.HasValue && (!double.IsFinite(elevation.Value) || elevation.Value < 0))
            throw new ArgumentOutOfRangeException(nameof(elevation));
        Builder = builder;
        IsScrollControlled = isScrollControlled;
        ScrollControlDisabledMaxHeightRatio = scrollControlDisabledMaxHeightRatio;
        BackgroundColor = backgroundColor;
        Elevation = elevation;
        Shape = shape;
        ClipBehavior = clipBehavior;
        Constraints = constraints;
        ModalBarrierColor = modalBarrierColor;
        IsDismissible = isDismissible;
        EnableDrag = enableDrag;
        ShowDragHandle = showDragHandle;
        UseSafeArea = useSafeArea;
        AnchorPoint = anchorPoint;
        BarrierLabel = barrierLabel;
        BarrierOnTapHint = barrierOnTapHint;
        CapturedThemes = capturedThemes;
        TransitionAnimationController = transitionAnimationController;
        SheetAnimationStyle = sheetAnimationStyle;
    }

    public WidgetBuilder Builder { get; }
    public bool IsScrollControlled { get; }
    public double ScrollControlDisabledMaxHeightRatio { get; }
    public Color? BackgroundColor { get; }
    public double? Elevation { get; }
    public ShapeBorder? Shape { get; }
    public Clip? ClipBehavior { get; }
    public BoxConstraints? Constraints { get; }
    public Color? ModalBarrierColor { get; }
    public bool IsDismissible { get; }

    /// <summary>
    /// Whether the bottom sheet can be dragged up and down and dismissed by swiping downwards. Defaults to true.
    /// </summary>
    /// <remarks>
    /// If the route can't be popped, for example because a <see cref="PopScope"/> in the bottom sheet has
    /// <c>canPop</c> set to false, a drag or fling that would dismiss the bottom sheet instead animates it back to
    /// its open position, and <c>onPopInvokedWithResult</c> is called with <c>didPop</c> set to false. Use this to
    /// show a confirmation dialog before the bottom sheet is dismissed. This applies to the content below the drag
    /// handle, if <see cref="ShowDragHandle"/> is true.
    /// </remarks>
    public bool EnableDrag { get; }
    public bool? ShowDragHandle { get; }
    public bool UseSafeArea { get; }
    public Offset? AnchorPoint { get; }
    public override string? BarrierLabel { get; }
    public string? BarrierOnTapHint { get; }

    /// <summary>
    /// The inherited themes captured where the sheet was requested, which wrap its content; null when the content
    /// uses the themes of the navigator that shows it.
    /// </summary>
    public CapturedThemes? CapturedThemes { get; }

    /// <summary>
    /// The controller of the sheet's entrance and exit. The route does not dispose it.
    /// </summary>
    public AnimationController? TransitionAnimationController { get; }

    /// <summary>Overrides the duration and the curve of the sheet's entrance and exit.</summary>
    public AnimationStyle? SheetAnimationStyle { get; }

    private Task<T?>? _typedCompleted;
    private Task<T?>? _typedPopped;

    /// <summary>Completes after the reverse transition and overlay disposal.</summary>
    public new Task<T?> Completed => _typedCompleted ??= CompletedAs<T>();
    public new Task<T?> Popped => _typedPopped ??= PoppedAs<T>();

    public override bool BarrierDismissible => IsDismissible;

    public override Color? BarrierColor => ModalBarrierColor ?? Colors.Black54;

    public override TimeSpan TransitionDuration => TransitionAnimationController?.Duration
                                                   ?? SheetAnimationStyle?.Duration
                                                   ?? BottomSheet.EnterDuration;

    public override TimeSpan ReverseTransitionDuration => TransitionAnimationController?.ReverseDuration
                                                          ?? TransitionAnimationController?.Duration
                                                          ?? SheetAnimationStyle?.ReverseDuration
                                                          ?? BottomSheet.ExitDuration;

    internal AnimationController SheetAnimationController => _animationController
        ?? throw new InvalidOperationException("The bottom sheet animation is unavailable before it is installed.");

    protected override AnimationController CreateAnimationController()
    {
        DebugAssertions.Assert(_animationController is null);
        if (TransitionAnimationController is not null)
        {
            _animationController = TransitionAnimationController;
            WillDisposeAnimationController = false;
        }
        else
        {
            _animationController = BottomSheet.CreateAnimationController(Navigator, SheetAnimationStyle);
        }

        return _animationController;
    }

    public override Widget BuildPage(BuildContext context)
    {
        Widget content = new DisplayFeatureSubScreen(
            anchorPoint: AnchorPoint,
            child: new Builder(routeContext =>
            {
                BottomSheetThemeData sheetTheme = Theme.Of(routeContext).BottomSheetTheme;
                BottomSheetThemeData defaults = BottomSheet.ResolveDefaults(Theme.Of(routeContext));
                Widget sheet = new ModalBottomSheet<T>(
                    route: this,
                    backgroundColor: BackgroundColor
                                     ?? sheetTheme.ModalBackgroundColor
                                     ?? sheetTheme.BackgroundColor
                                     ?? defaults.BackgroundColor,
                    elevation: Elevation
                               ?? sheetTheme.ModalElevation
                               ?? sheetTheme.Elevation
                               ?? defaults.ModalElevation,
                    shape: Shape,
                    clipBehavior: ClipBehavior,
                    constraints: Constraints,
                    isScrollControlled: IsScrollControlled,
                    scrollControlDisabledMaxHeightRatio: ScrollControlDisabledMaxHeightRatio,
                    enableDrag: EnableDrag,
                    showDragHandle: ShowDragHandle ?? (EnableDrag && (sheetTheme.ShowDragHandle ?? false)),
                    animationStyle: SheetAnimationStyle);

                // Wrap the sheet in a SafeArea (or strip the top padding) inside the DisplayFeatureSubScreen's
                // Builder so it receives the sub-screen's adjusted MediaQueryData rather than the root window
                // padding: safe areas from the opposite half of a foldable or multi-screen device are then not
                // subtracted from this sheet.
                return UseSafeArea
                    ? new SafeArea(bottom: false, child: sheet)
                    : MediaQuery.RemovePadding(routeContext, sheet, removeTop: true);
            }));

        // Prevent clicks inside the bottom sheet from passing through to the barrier.
        Widget bottomSheet = new Semantics(hitTestBehavior: SemanticsHitTestBehavior.Opaque, child: content);

        return CapturedThemes?.Wrap(bottomSheet) ?? bottomSheet;
    }

    public override void Dispose()
    {
        _clipDetailsNotifier.Dispose();
        base.Dispose();
    }

    /// <summary>Updates the details of the barrier's semantics clip; returns whether they changed.</summary>
    internal bool DidChangeBarrierSemanticsClip(EdgeInsets newClipDetails)
    {
        if (_clipDetailsNotifier.Value == newClipDetails)
        {
            return false;
        }

        _clipDetailsNotifier.Value = newClipDetails;
        return true;
    }

    public override Widget BuildModalBarrier()
    {
        if (!Offstage && BarrierColor is { Alpha: not 0 } barrierColor)
        {
            return new AnimatedModalBarrier(
                color: CreateBarrierColorAnimation(barrierColor),
                dismissible: BarrierDismissible,
                semanticsLabel: BarrierLabel,
                barrierSemanticsDismissible: SemanticsDismissible,
                clipDetailsNotifier: _clipDetailsNotifier,
                semanticsOnTapHint: BarrierOnTapHint);
        }

        return new ModalBarrier(
            dismissible: BarrierDismissible,
            semanticsLabel: BarrierLabel,
            barrierSemanticsDismissible: SemanticsDismissible,
            clipDetailsNotifier: _clipDetailsNotifier,
            semanticsOnTapHint: BarrierOnTapHint);
    }
}

public static class MaterialBottomSheets
{
    public static Task<T?> ShowModalBottomSheet<T>(
        BuildContext context,
        WidgetBuilder builder,
        Color? backgroundColor = null,
        string? barrierLabel = null,
        double? elevation = null,
        ShapeBorder? shape = null,
        Clip? clipBehavior = null,
        BoxConstraints? constraints = null,
        Color? barrierColor = null,
        bool isScrollControlled = false,
        double scrollControlDisabledMaxHeightRatio = ModalBottomSheetRoute<T>.DefaultScrollControlDisabledMaxHeightRatio,
        bool useRootNavigator = false,
        bool isDismissible = true,
        bool enableDrag = true,
        bool? showDragHandle = null,
        bool useSafeArea = false,
        Offset? anchorPoint = null,
        RouteSettings? routeSettings = null,
        AnimationController? transitionAnimationController = null,
        AnimationStyle? sheetAnimationStyle = null,
        bool? requestFocus = null)
    {
        DebugAssertions.Assert(WidgetsDebug.DebugCheckHasMediaQuery(context));
        DebugAssertions.Assert(MaterialDebug.DebugCheckHasMaterialLocalizations(context));
        NavigatorState navigator = Navigator.Of(context, rootNavigator: useRootNavigator);
        MaterialLocalizations localizations = MaterialLocalizations.Of(context);
        ThemeData theme = Theme.Of(context);
        var route = new ModalBottomSheetRoute<T>(
            builder: builder,
            capturedThemes: InheritedTheme.Capture(from: context, to: navigator.Context),
            isScrollControlled: isScrollControlled,
            scrollControlDisabledMaxHeightRatio: scrollControlDisabledMaxHeightRatio,
            barrierLabel: barrierLabel ?? localizations.ScrimLabel,
            barrierOnTapHint: localizations.ScrimOnTapHint(localizations.BottomSheetLabel),
            backgroundColor: backgroundColor,
            elevation: elevation,
            shape: shape,
            clipBehavior: clipBehavior,
            constraints: constraints,
            isDismissible: isDismissible,
            modalBarrierColor: barrierColor
                               ?? theme.BottomSheetTheme.ModalBarrierColor
                               ?? BottomSheet.ResolveDefaults(theme).ModalBarrierColor
                               ?? Colors.Black54,
            enableDrag: enableDrag,
            showDragHandle: showDragHandle,
            settings: routeSettings,
            transitionAnimationController: transitionAnimationController,
            anchorPoint: anchorPoint,
            useSafeArea: useSafeArea,
            sheetAnimationStyle: sheetAnimationStyle,
            requestFocus: requestFocus);
        navigator.Push(route);
        return route.Popped;
    }

    public static PersistentBottomSheetController ShowBottomSheet(
        BuildContext context,
        WidgetBuilder builder,
        Color? backgroundColor = null,
        double? elevation = null,
        ShapeBorder? shape = null,
        Clip? clipBehavior = null,
        BoxConstraints? constraints = null,
        bool? enableDrag = null,
        bool? showDragHandle = null,
        AnimationController? transitionAnimationController = null,
        AnimationStyle? sheetAnimationStyle = null)
    {
        DebugAssertions.Assert(MaterialDebug.DebugCheckHasScaffold(context));
        return Scaffold.Of(context).ShowBottomSheet(
            builder,
            backgroundColor,
            elevation,
            shape,
            clipBehavior,
            constraints,
            enableDrag,
            showDragHandle,
            transitionAnimationController,
            sheetAnimationStyle);
    }
}
