using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Cupertino;

// Dart parity source: cupertino_ui/lib/src/segmented_control.dart

/// <summary>An iOS-style, mutually exclusive segmented control.</summary>
public class CupertinoSegmentedControl<T> : StatefulWidget where T : notnull
{
    public CupertinoSegmentedControl(
        IReadOnlyDictionary<T, Widget> children,
        Action<T> onValueChanged,
        T? groupValue = default,
        Color? unselectedColor = null,
        Color? selectedColor = null,
        Color? borderColor = null,
        Color? pressedColor = null,
        Color? disabledColor = null,
        Color? disabledTextColor = null,
        EdgeInsetsGeometry? padding = null,
        IReadOnlySet<T>? disabledChildren = null,
        Key? key = null) : base(key)
    {
        ArgumentNullException.ThrowIfNull(children);
        ArgumentNullException.ThrowIfNull(onValueChanged);
        DebugAssertions.Assert(children.Count >= 2, "CupertinoSegmentedControl requires at least two children.");

        DebugAssertions.Assert(
            groupValue is null || children.Keys.Contains(groupValue),
            "The groupValue must be either null or one of the keys in the children map.");

        Children = children;
        OnValueChanged = onValueChanged;
        GroupValue = groupValue;
        UnselectedColor = unselectedColor;
        SelectedColor = selectedColor;
        BorderColor = borderColor;
        PressedColor = pressedColor;
        DisabledColor = disabledColor;
        DisabledTextColor = disabledTextColor;
        Padding = padding;
        DisabledChildren = disabledChildren ?? EmptyReadOnlySet<T>.Instance;
    }

    public IReadOnlyDictionary<T, Widget> Children { get; }

    public Action<T> OnValueChanged { get; }

    public T? GroupValue { get; }

    public Color? UnselectedColor { get; }

    public Color? SelectedColor { get; }

    public Color? BorderColor { get; }

    public Color? PressedColor { get; }

    public Color? DisabledColor { get; }

    public Color? DisabledTextColor { get; }

    public EdgeInsetsGeometry? Padding { get; }

    public IReadOnlySet<T> DisabledChildren { get; }

    public override State CreateState() => new SegmentedControlState<T>();
}

/// <summary>
/// One segment of a <see cref="CupertinoSegmentedControl{T}"/>, a client of the control's
/// <see cref="RadioGroup{T}"/>. Dart's <c>_SegmentButton</c>.
/// </summary>
internal sealed class SegmentButton<T> : StatefulWidget where T : notnull
{
    public SegmentButton(T value, Widget child, bool enabled, Key? key = null) : base(key)
    {
        Value = value;
        Child = child;
        Enabled = enabled;
    }

    public T Value { get; }

    public Widget Child { get; }

    public bool Enabled { get; }

    public override State CreateState() => new SegmentButtonState<T>();
}

internal sealed class SegmentButtonState<T> : State<SegmentButton<T>>, RadioClient<T> where T : notnull
{
    private FocusNode? _focusNode;
    private RadioGroupRegistry<T>? _registry;

    public override void InitState()
    {
        base.InitState();
        _focusNode = new FocusNode(
            debugLabel: $"CupertinoSegmentedControl<{Diagnostics.DescribeType(typeof(T))}>[{Widget.Value}]");
    }

    public override void DidChangeDependencies()
    {
        base.DidChangeDependencies();
        Registry = Widget.Enabled ? RadioGroup<T>.MaybeOf(Context) : null;
    }

    public override void DidUpdateWidget(SegmentButton<T> oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        if (oldWidget.Enabled != Widget.Enabled)
        {
            Registry = Widget.Enabled ? RadioGroup<T>.MaybeOf(Context) : null;
        }
    }

    public override void Dispose()
    {
        Registry = null;
        _focusNode!.Dispose();
        base.Dispose();
    }

    // Dart's `RadioClient.registry` setter.
    private RadioGroupRegistry<T>? Registry
    {
        set
        {
            if (ReferenceEquals(_registry, value))
            {
                return;
            }

            _registry?.UnregisterClient(this);
            _registry = value;
            _registry?.RegisterClient(this);
        }
    }

    public T RadioValue => Widget.Value;

    public FocusNode FocusNode => _focusNode!;

    public bool Tristate => false;

    public bool Enabled => Widget.Enabled;

    public void RequestFocus()
    {
        if (Widget.Enabled)
        {
            _focusNode!.RequestFocus();
        }
    }

    public override Widget Build(BuildContext context)
    {
        return new Focus(
            focusNode: _focusNode,
            canRequestFocus: Widget.Enabled,
            onKeyEvent: (_, _) => KeyEventResult.Ignored,
            child: Widget.Child);
    }
}

/// <summary>Dart's <c>_SegmentedControlState</c> of <c>segmented_control.dart</c>.</summary>
internal sealed class SegmentedControlState<T> : State<CupertinoSegmentedControl<T>> where T : notnull
{
    // Minimum padding from edges of the segmented control to edges of
    // encompassing widget.
    private static readonly EdgeInsetsGeometry HorizontalItemPadding =
        EdgeInsetsGeometry.Symmetric(horizontal: 16.0);

    // The default color used for the text of the disabled segment.
    private static readonly Color DisableTextColor = Color.FromARGB(115, 122, 122, 122);

    // The duration of the fade animation used to transition when a new widget
    // is selected.
    private static readonly TimeSpan FadeDuration = TimeSpan.FromMilliseconds(165);

    // Boxed, because `T?` cannot hold Dart's null when `T` is a value type.
    private object? _pressedKey;

    private readonly List<AnimationController> _selectionControllers = [];
    private readonly List<ColorTween> _childTweens = [];
    private readonly Dictionary<T, GlobalKey<SegmentButtonState<T>>> _segmentKeys = [];

    private ColorTween _forwardBackgroundColorTween = null!;
    private ColorTween _reverseBackgroundColorTween = null!;
    private ColorTween _textColorTween = null!;

    private Color? _selectedColor;
    private Color? _unselectedColor;
    private Color? _borderColor;
    private Color? _pressedColor;
    private Color? _selectedDisabledColor;
    private Color? _unselectedDisabledColor;
    private Color? _disabledTextColor;

    private AnimationController CreateAnimationController()
    {
        var controller = new AnimationController(duration: FadeDuration, vsync: this);
        controller.AddListener(() => SetState(() =>
        {
            // State of background/text colors has changed
        }));
        return controller;
    }

    private bool UpdateColors()
    {
        DebugAssertions.Assert(Mounted, "This should only be called after didUpdateDependencies");
        bool changed = false;
        Color disabledTextColor = Widget.DisabledTextColor ?? DisableTextColor;
        if (_disabledTextColor != disabledTextColor)
        {
            changed = true;
            _disabledTextColor = disabledTextColor;
        }

        Color selectedColor = Widget.SelectedColor ?? CupertinoTheme.Of(Context).PrimaryColor;
        if (_selectedColor != selectedColor)
        {
            changed = true;
            _selectedColor = selectedColor;
        }

        Color unselectedColor = Widget.UnselectedColor ?? CupertinoTheme.Of(Context).PrimaryContrastingColor;
        if (_unselectedColor != unselectedColor)
        {
            changed = true;
            _unselectedColor = unselectedColor;
        }

        Color selectedDisabledColor = Widget.DisabledColor ?? selectedColor.WithOpacity(0.5);
        Color unselectedDisabledColor = Widget.DisabledColor ?? unselectedColor;
        if (_selectedDisabledColor != selectedDisabledColor || _unselectedDisabledColor != unselectedDisabledColor)
        {
            changed = true;
            _selectedDisabledColor = selectedDisabledColor;
            _unselectedDisabledColor = unselectedDisabledColor;
        }

        Color borderColor = Widget.BorderColor ?? CupertinoTheme.Of(Context).PrimaryColor;
        if (_borderColor != borderColor)
        {
            changed = true;
            _borderColor = borderColor;
        }

        Color pressedColor = Widget.PressedColor ?? CupertinoTheme.Of(Context).PrimaryColor.WithOpacity(0.2);
        if (_pressedColor != pressedColor)
        {
            changed = true;
            _pressedColor = pressedColor;
        }

        _forwardBackgroundColorTween = new ColorTween(begin: _pressedColor, end: _selectedColor);
        _reverseBackgroundColorTween = new ColorTween(begin: _unselectedColor, end: _selectedColor);
        _textColorTween = new ColorTween(begin: _selectedColor, end: _unselectedColor);
        return changed;
    }

    private void UpdateAnimationControllers()
    {
        DebugAssertions.Assert(Mounted, "This should only be called after didUpdateDependencies");
        foreach (AnimationController controller in _selectionControllers)
        {
            controller.Dispose();
        }

        _selectionControllers.Clear();
        _childTweens.Clear();

        foreach (T key in Widget.Children.Keys)
        {
            AnimationController animationController = CreateAnimationController();
            if (Equals(Widget.GroupValue, key))
            {
                _childTweens.Add(_reverseBackgroundColorTween);
                animationController.SetValue(1.0);
            }
            else
            {
                _childTweens.Add(_forwardBackgroundColorTween);
            }

            _selectionControllers.Add(animationController);
        }
    }

    public override void DidChangeDependencies()
    {
        base.DidChangeDependencies();

        if (UpdateColors())
        {
            UpdateAnimationControllers();
        }
    }

    public override void DidUpdateWidget(CupertinoSegmentedControl<T> oldWidget)
    {
        base.DidUpdateWidget(oldWidget);

        if (UpdateColors() || oldWidget.Children.Count != Widget.Children.Count)
        {
            UpdateAnimationControllers();
        }

        if (!Equals(oldWidget.GroupValue, Widget.GroupValue))
        {
            int index = 0;
            foreach (T key in Widget.Children.Keys)
            {
                if (Equals(Widget.GroupValue, key))
                {
                    _childTweens[index] = _forwardBackgroundColorTween;
                    _selectionControllers[index].Forward();
                }
                else
                {
                    _childTweens[index] = _reverseBackgroundColorTween;
                    _selectionControllers[index].Reverse();
                }

                index += 1;
            }
        }
    }

    public override void Dispose()
    {
        foreach (AnimationController animationController in _selectionControllers)
        {
            animationController.Dispose();
        }

        base.Dispose();
    }

    private void OnTapDown(T currentKey)
    {
        if (_pressedKey is null && !Equals(currentKey, Widget.GroupValue))
        {
            SetState(() => _pressedKey = currentKey);
        }
    }

    private void OnTapCancel() => SetState(() => _pressedKey = null);

    private void OnTap(T currentKey)
    {
        if (!Equals(currentKey, _pressedKey))
        {
            return;
        }

        if (!Widget.DisabledChildren.Contains(currentKey))
        {
            _segmentKeys.GetValueOrDefault(currentKey)?.CurrentState?.RequestFocus();

            if (!Equals(currentKey, Widget.GroupValue))
            {
                Widget.OnValueChanged(currentKey);
            }
        }

        SetState(() => _pressedKey = null);
    }

    internal Color? GetTextColor(int index, T currentKey)
    {
        if (Widget.DisabledChildren.Contains(currentKey))
        {
            return _disabledTextColor;
        }

        if (_selectionControllers[index].IsAnimating)
        {
            return _textColorTween.Evaluate(_selectionControllers[index]);
        }

        return Equals(Widget.GroupValue, currentKey) ? _unselectedColor : _selectedColor;
    }

    internal Color? GetBackgroundColor(int index, T currentKey)
    {
        if (Widget.DisabledChildren.Contains(currentKey))
        {
            return Equals(Widget.GroupValue, currentKey) ? _selectedDisabledColor : _unselectedDisabledColor;
        }

        if (_selectionControllers[index].IsAnimating)
        {
            return _childTweens[index].Evaluate(_selectionControllers[index]);
        }

        if (Equals(Widget.GroupValue, currentKey))
        {
            return _selectedColor;
        }

        return Equals(_pressedKey, currentKey) ? _pressedColor : _unselectedColor;
    }

    public override Widget Build(BuildContext context)
    {
        var gestureChildren = new List<Widget>();
        var backgroundColors = new List<Color>();
        int index = 0;
        int? selectedIndex = null;
        int? pressedIndex = null;
        foreach (T currentKey in Widget.Children.Keys)
        {
            selectedIndex = Equals(Widget.GroupValue, currentKey) ? index : selectedIndex;
            pressedIndex = Equals(_pressedKey, currentKey) ? index : pressedIndex;

            TextStyle textStyle = DefaultTextStyle.Of(context).Style
                .CopyWith(color: GetTextColor(index, currentKey));
            var iconTheme = new IconThemeData(Color: GetTextColor(index, currentKey));

            Widget child = new Center(child: Widget.Children[currentKey]);

            bool isEnabled = !Widget.DisabledChildren.Contains(currentKey);

            if (!_segmentKeys.TryGetValue(currentKey, out GlobalKey<SegmentButtonState<T>>? segmentKey))
            {
                segmentKey = new LabeledGlobalKey<SegmentButtonState<T>>(null);
                _segmentKeys[currentKey] = segmentKey;
            }

            child = new SegmentButton<T>(
                key: segmentKey,
                value: currentKey,
                enabled: isEnabled,
                child: new MouseRegion(
                    cursor: PlatformDefaults.IsWeb ? SystemMouseCursors.Click : MouseCursor.Defer,
                    child: new GestureDetector(
                        behavior: HitTestBehavior.Opaque,
                        onTapDown: isEnabled ? _ => OnTapDown(currentKey) : null,
                        onTapCancel: isEnabled ? OnTapCancel : null,
                        onTap: () =>
                        {
                            if (isEnabled)
                            {
                                _segmentKeys.GetValueOrDefault(currentKey)?.CurrentState?.RequestFocus();
                            }

                            OnTap(currentKey);
                        },
                        child: new IconTheme(
                            data: iconTheme,
                            child: new DefaultTextStyle(
                                style: textStyle,
                                child: new Semantics(
                                    button: true,
                                    inMutuallyExclusiveGroup: true,
                                    selected: Equals(Widget.GroupValue, currentKey),
                                    child: child))))));

            backgroundColors.Add(GetBackgroundColor(index, currentKey)!);
            gestureChildren.Add(child);
            index += 1;
        }

        Widget box = new SegmentedControlRenderWidget<T>(
            selectedIndex: selectedIndex,
            pressedIndex: pressedIndex,
            backgroundColors: backgroundColors,
            borderColor: _borderColor!,
            children: gestureChildren);

        return new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(VoidCallbackIntent)] = new VoidCallbackAction(),
            },
            child: new RadioGroup<T>(
                groupValue: Widget.GroupValue,
                onChanged: value =>
                {
                    if (value is not null && !Widget.DisabledChildren.Contains(value))
                    {
                        Widget.OnValueChanged(value);
                    }
                },
                child: new Padding(
                    Widget.Padding ?? HorizontalItemPadding,
                    new UnconstrainedBox(constrainedAxis: Axis.Horizontal, child: box))));
    }
}

internal sealed class SegmentedControlRenderWidget<T> : MultiChildRenderObjectWidget where T : notnull
{
    public SegmentedControlRenderWidget(
        IReadOnlyList<Widget> children,
        int? selectedIndex,
        int? pressedIndex,
        IReadOnlyList<Color> backgroundColors,
        Color borderColor) : base(children)
    {
        SelectedIndex = selectedIndex;
        PressedIndex = pressedIndex;
        BackgroundColors = backgroundColors;
        BorderColor = borderColor;
    }

    public int? SelectedIndex { get; }

    public int? PressedIndex { get; }

    public IReadOnlyList<Color> BackgroundColors { get; }

    public Color BorderColor { get; }

    public override RenderObject CreateRenderObject(BuildContext context) => new RenderSegmentedControl<T>(
        textDirection: Directionality.Of(context),
        selectedIndex: SelectedIndex,
        pressedIndex: PressedIndex,
        backgroundColors: BackgroundColors,
        borderColor: BorderColor);

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        var segmentedControl = (RenderSegmentedControl<T>)renderObject;
        segmentedControl.TextDirection = Directionality.Of(context);
        segmentedControl.SelectedIndex = SelectedIndex;
        segmentedControl.PressedIndex = PressedIndex;
        segmentedControl.BackgroundColors = BackgroundColors;
        segmentedControl.BorderColor = BorderColor;
    }
}

internal sealed class SegmentedControlContainerBoxParentData : ContainerBoxParentData<RenderBox>
{
    public RSuperellipse? SurroundingRect { get; set; }
}

/// <summary>Dart's <c>_RenderSegmentedControl</c> of <c>segmented_control.dart</c>.</summary>
internal sealed class RenderSegmentedControl<T> : RenderBox,
    IRenderBoxContainerDefaultsMixin<RenderBox, SegmentedControlContainerBoxParentData>,
    IRenderObjectContainer where T : notnull
{
    // Minimum height of the segmented control.
    private const double MinSegmentedControlHeight = 28.0;

    private readonly RenderBoxContainerDefaultsMixin<RenderBox, SegmentedControlContainerBoxParentData> _children;
    private int? _selectedIndex;
    private int? _pressedIndex;
    private TextDirection _textDirection;
    private IReadOnlyList<Color> _backgroundColors;
    private Color _borderColor;

    public RenderSegmentedControl(
        int? selectedIndex,
        int? pressedIndex,
        TextDirection textDirection,
        IReadOnlyList<Color> backgroundColors,
        Color borderColor)
    {
        _children = new RenderBoxContainerDefaultsMixin<RenderBox, SegmentedControlContainerBoxParentData>(this);
        _selectedIndex = selectedIndex;
        _pressedIndex = pressedIndex;
        _textDirection = textDirection;
        _backgroundColors = backgroundColors;
        _borderColor = borderColor;
    }

    public int? SelectedIndex
    {
        get => _selectedIndex;
        set
        {
            if (_selectedIndex == value)
            {
                return;
            }

            _selectedIndex = value;
            MarkNeedsPaint();
        }
    }

    public int? PressedIndex
    {
        get => _pressedIndex;
        set
        {
            if (_pressedIndex == value)
            {
                return;
            }

            _pressedIndex = value;
            MarkNeedsPaint();
        }
    }

    public TextDirection TextDirection
    {
        get => _textDirection;
        set
        {
            if (_textDirection == value)
            {
                return;
            }

            _textDirection = value;
            MarkNeedsLayout();
        }
    }

    public IReadOnlyList<Color> BackgroundColors
    {
        get => _backgroundColors;
        set
        {
            if (ReferenceEquals(_backgroundColors, value))
            {
                return;
            }

            _backgroundColors = value;
            MarkNeedsPaint();
        }
    }

    public Color BorderColor
    {
        get => _borderColor;
        set
        {
            if (_borderColor == value)
            {
                return;
            }

            _borderColor = value;
            MarkNeedsPaint();
        }
    }

    protected override double ComputeMinIntrinsicWidth(double height)
    {
        double minWidth = 0.0;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            minWidth = Math.Max(minWidth, child.GetMinIntrinsicWidth(height));
        }

        return minWidth * ChildCount;
    }

    protected override double ComputeMaxIntrinsicWidth(double height)
    {
        double maxWidth = 0.0;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            maxWidth = Math.Max(maxWidth, child.GetMaxIntrinsicWidth(height));
        }

        return maxWidth * ChildCount;
    }

    protected override double ComputeMinIntrinsicHeight(double width)
    {
        double minHeight = 0.0;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            minHeight = Math.Max(minHeight, child.GetMinIntrinsicHeight(width));
        }

        return minHeight;
    }

    protected override double ComputeMaxIntrinsicHeight(double width)
    {
        double maxHeight = 0.0;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            maxHeight = Math.Max(maxHeight, child.GetMaxIntrinsicHeight(width));
        }

        return maxHeight;
    }

    protected override double? ComputeDistanceToActualBaseline(TextBaseline baseline) =>
        _children.DefaultComputeDistanceToHighestActualBaseline(baseline);

    public override void SetupParentData(RenderObject child)
    {
        if (child.parentData is not SegmentedControlContainerBoxParentData)
        {
            child.parentData = new SegmentedControlContainerBoxParentData();
        }
    }

    private void LayoutRects(Func<RenderBox, RenderBox?> nextChild, RenderBox? leftChild, RenderBox? rightChild)
    {
        RenderBox? child = leftChild;
        double start = 0.0;
        while (child is not null)
        {
            var childParentData = (SegmentedControlContainerBoxParentData)child.parentData!;
            childParentData.offset = new Offset(start, 0.0);
            Rect childRect = Rect.FromLTWH(start, 0.0, child.Size.Width, child.Size.Height);
            RSuperellipse rChildRect;
            if (ReferenceEquals(child, leftChild))
            {
                rChildRect = RSuperellipse.FromRectAndCorners(
                    childRect,
                    topLeft: Radius.Circular(3.0),
                    bottomLeft: Radius.Circular(3.0));
            }
            else if (ReferenceEquals(child, rightChild))
            {
                rChildRect = RSuperellipse.FromRectAndCorners(
                    childRect,
                    topRight: Radius.Circular(3.0),
                    bottomRight: Radius.Circular(3.0));
            }
            else
            {
                rChildRect = RSuperellipse.FromRectAndCorners(childRect);
            }

            childParentData.SurroundingRect = rChildRect;
            start += child.Size.Width;
            child = nextChild(child);
        }
    }

    private Size CalculateChildSize(BoxConstraints constraints)
    {
        double maxHeight = MinSegmentedControlHeight;
        double childWidth = constraints.MinWidth / ChildCount;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            childWidth = Math.Max(childWidth, child.GetMaxIntrinsicWidth(double.PositiveInfinity));
        }

        childWidth = Math.Min(childWidth, constraints.MaxWidth / ChildCount);
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            maxHeight = Math.Max(maxHeight, child.GetMaxIntrinsicHeight(childWidth));
        }

        return new Size(childWidth, maxHeight);
    }

    // Dart reads the render object's own `constraints` here even for a dry layout, which throws before
    // the first layout; the constraints of the pass are used instead.
    private Size ComputeOverallSizeFromChildSize(Size childSize, BoxConstraints constraints) =>
        constraints.Constrain(new Size(childSize.Width * ChildCount, childSize.Height));

    protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline)
    {
        Size childSize = CalculateChildSize(constraints);
        BoxConstraints childConstraints = BoxConstraints.Tight(childSize);

        BaselineOffset baselineOffset = BaselineOffset.NoBaseline;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            baselineOffset = baselineOffset.MinOf(
                new BaselineOffset(child.GetDryBaseline(childConstraints, baseline)));
        }

        return baselineOffset.Offset;
    }

    protected override Size ComputeDryLayout(BoxConstraints constraints) =>
        ComputeOverallSizeFromChildSize(CalculateChildSize(constraints), constraints);

    protected override void PerformLayout()
    {
        BoxConstraints constraints = Constraints;
        Size childSize = CalculateChildSize(constraints);

        BoxConstraints childConstraints = BoxConstraints.TightFor(
            width: childSize.Width,
            height: childSize.Height);

        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            child.Layout(childConstraints, parentUsesSize: true);
        }

        switch (TextDirection)
        {
            case TextDirection.Rtl:
                LayoutRects(ChildBefore, LastChild, FirstChild);
                break;
            case TextDirection.Ltr:
                LayoutRects(ChildAfter, FirstChild, LastChild);
                break;
        }

        Size = ComputeOverallSizeFromChildSize(childSize, constraints);
    }

    public override void Paint(PaintingContext context, Offset offset)
    {
        int index = 0;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            PaintChild(context, offset, child, index);
            index += 1;
        }
    }

    private void PaintChild(PaintingContext context, Offset offset, RenderBox child, int childIndex)
    {
        var childParentData = (SegmentedControlContainerBoxParentData)child.parentData!;

        context.Canvas.DrawRSuperellipse(
            childParentData.SurroundingRect!.Value.Shift(offset),
            new Paint { Color = BackgroundColors[childIndex], Style = PaintingStyle.Fill });
        context.Canvas.DrawRSuperellipse(
            childParentData.SurroundingRect!.Value.Shift(offset),
            new Paint { Color = BorderColor, StrokeWidth = 1.0, Style = PaintingStyle.Stroke });

        context.PaintChild(child, childParentData.offset + offset);
    }

    protected override bool HitTestChildren(BoxHitTestResult result, Offset position)
    {
        for (RenderBox? child = LastChild; child is not null; child = ChildBefore(child))
        {
            var childParentData = (SegmentedControlContainerBoxParentData)child.parentData!;
            if (childParentData.SurroundingRect!.Value.OuterRect.Contains(position))
            {
                RenderBox hitChild = child;
                return result.AddWithPaintOffset(
                    childParentData.offset,
                    position,
                    (boxResult, localOffset) =>
                    {
                        DebugAssertions.Assert(localOffset == position - childParentData.offset);
                        return hitChild.HitTest(boxResult, localOffset);
                    });
            }
        }

        return false;
    }

    public int ChildCount => _children.ChildCount;

    public RenderBox? FirstChild => _children.FirstChild;

    public RenderBox? LastChild => _children.LastChild;

    public void Add(RenderBox child) => _children.Add(child);

    public void AddAll(List<RenderBox>? children) => _children.AddAll(children);

    public void RemoveAll() => _children.RemoveAll();

    public RenderBox? ChildBefore(RenderBox child) => _children.ChildBefore(child);

    public RenderBox? ChildAfter(RenderBox child) => _children.ChildAfter(child);

    public void DefaultPaint(PaintingContext context, Offset offset) => _children.DefaultPaint(context, offset);

    public bool DefaultHitTestChildren(BoxHitTestResult result, Offset position) =>
        _children.DefaultHitTestChildren(result, position);

    public override void VisitChildren(Action<RenderObject> visitor)
    {
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            visitor(child);
        }
    }

    public override void VisitChildrenForSemantics(Action<RenderObject> visitor) => VisitChildren(visitor);

    public void Insert(RenderBox child, RenderBox? after = null) => _children.Insert(child, after);

    public void Move(RenderBox child, RenderBox? after = null) => _children.Move(child, after);

    public void Remove(RenderBox child) => _children.Remove(child);

    bool IRenderObjectContainer.DebugValidateChild(RenderObject child) =>
        DebugValidateChildType<RenderBox>(this, child);

    void IRenderObjectContainer.Insert(RenderObject child, RenderObject? after) =>
        Insert((RenderBox)child, after as RenderBox);

    void IRenderObjectContainer.Move(RenderObject child, RenderObject? after) =>
        Move((RenderBox)child, after as RenderBox);

    void IRenderObjectContainer.Remove(RenderObject child) => Remove((RenderBox)child);
}

internal sealed class EmptyReadOnlySet<T> : IReadOnlySet<T>
{
    public static EmptyReadOnlySet<T> Instance { get; } = new();

    public int Count => 0;

    public bool Contains(T item) => false;

    public bool IsProperSubsetOf(IEnumerable<T> other) => other.Any();

    public bool IsProperSupersetOf(IEnumerable<T> other) => false;

    public bool IsSubsetOf(IEnumerable<T> other) => true;

    public bool IsSupersetOf(IEnumerable<T> other) => !other.Any();

    public bool Overlaps(IEnumerable<T> other) => false;

    public bool SetEquals(IEnumerable<T> other) => !other.Any();

    public IEnumerator<T> GetEnumerator() => Enumerable.Empty<T>().GetEnumerator();

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}
