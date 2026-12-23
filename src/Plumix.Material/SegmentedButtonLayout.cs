using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Path = Plumix.UI.Path;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/segmented_button.dart (_SegmentedButtonRenderWidget, _RenderSegmentedButton)

internal sealed class SegmentedButtonRenderWidget<T> : MultiChildRenderObjectWidget
{
    public SegmentedButtonRenderWidget(
        IReadOnlyList<ButtonSegment<T>> segments,
        OutlinedBorder enabledBorder,
        OutlinedBorder disabledBorder,
        Axis direction,
        TextDirection textDirection,
        double tapTargetVerticalPadding,
        bool isExpanded,
        IReadOnlyList<Widget> children) : base(children)
    {
        DebugAssertions.Assert(children.Count == segments.Count);
        Segments = segments;
        EnabledBorder = enabledBorder;
        DisabledBorder = disabledBorder;
        Direction = direction;
        TextDirection = textDirection;
        TapTargetVerticalPadding = tapTargetVerticalPadding;
        IsExpanded = isExpanded;
    }

    public IReadOnlyList<ButtonSegment<T>> Segments { get; }
    public OutlinedBorder EnabledBorder { get; }
    public OutlinedBorder DisabledBorder { get; }
    public Axis Direction { get; }
    public TextDirection TextDirection { get; }
    public double TapTargetVerticalPadding { get; }
    public bool IsExpanded { get; }

    public override RenderObject CreateRenderObject(BuildContext context) => new RenderSegmentedButton<T>(
        segments: Segments,
        enabledBorder: EnabledBorder,
        disabledBorder: DisabledBorder,
        textDirection: TextDirection,
        direction: Direction,
        tapTargetVerticalPadding: TapTargetVerticalPadding,
        isExpanded: IsExpanded);

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        var segmentedButton = (RenderSegmentedButton<T>)renderObject;
        segmentedButton.Segments = Segments;
        segmentedButton.EnabledBorder = EnabledBorder;
        segmentedButton.DisabledBorder = DisabledBorder;
        segmentedButton.Direction = Direction;
        segmentedButton.TextDirection = TextDirection;
        // Flutter forgets the next two, so there a changed style or expandedInsets keeps the old layout.
        segmentedButton.TapTargetVerticalPadding = TapTargetVerticalPadding;
        segmentedButton.IsExpanded = IsExpanded;
    }
}

internal sealed class SegmentedButtonContainerBoxParentData : ContainerBoxParentData<RenderBox>
{
    public RRect? SurroundingRect { get; set; }
}

internal sealed class RenderSegmentedButton<T> : RenderBox,
    IRenderBoxContainerDefaultsMixin<RenderBox, SegmentedButtonContainerBoxParentData>,
    IRenderObjectContainer
{
    private readonly RenderBoxContainerDefaultsMixin<RenderBox, SegmentedButtonContainerBoxParentData> _children;
    private IReadOnlyList<ButtonSegment<T>> _segments;
    private OutlinedBorder _enabledBorder;
    private OutlinedBorder _disabledBorder;
    private TextDirection _textDirection;
    private Axis _direction;
    private double _tapTargetVerticalPadding;
    private bool _isExpanded;

    public RenderSegmentedButton(
        IReadOnlyList<ButtonSegment<T>> segments,
        OutlinedBorder enabledBorder,
        OutlinedBorder disabledBorder,
        TextDirection textDirection,
        double tapTargetVerticalPadding,
        bool isExpanded,
        Axis direction)
    {
        _children = new RenderBoxContainerDefaultsMixin<RenderBox, SegmentedButtonContainerBoxParentData>(this);
        _segments = segments;
        _enabledBorder = enabledBorder;
        _disabledBorder = disabledBorder;
        _textDirection = textDirection;
        _tapTargetVerticalPadding = tapTargetVerticalPadding;
        _isExpanded = isExpanded;
        _direction = direction;
    }

    public IReadOnlyList<ButtonSegment<T>> Segments
    {
        get => _segments;
        set
        {
            if (_segments.SequenceEqual(value))
            {
                return;
            }

            _segments = value;
            MarkNeedsLayout();
        }
    }

    public OutlinedBorder EnabledBorder
    {
        get => _enabledBorder;
        set
        {
            if (Equals(_enabledBorder, value))
            {
                return;
            }

            _enabledBorder = value;
            MarkNeedsLayout();
        }
    }

    public OutlinedBorder DisabledBorder
    {
        get => _disabledBorder;
        set
        {
            if (Equals(_disabledBorder, value))
            {
                return;
            }

            _disabledBorder = value;
            MarkNeedsLayout();
        }
    }

    public TextDirection TextDirection
    {
        get => _textDirection;
        set
        {
            if (value == _textDirection)
            {
                return;
            }

            _textDirection = value;
            MarkNeedsLayout();
        }
    }

    public Axis Direction
    {
        get => _direction;
        set
        {
            if (value == _direction)
            {
                return;
            }

            _direction = value;
            MarkNeedsLayout();
        }
    }

    public double TapTargetVerticalPadding
    {
        get => _tapTargetVerticalPadding;
        set
        {
            if (value == _tapTargetVerticalPadding)
            {
                return;
            }

            _tapTargetVerticalPadding = value;
            MarkNeedsLayout();
        }
    }

    public bool IsExpanded
    {
        get => _isExpanded;
        set
        {
            if (value == _isExpanded)
            {
                return;
            }

            _isExpanded = value;
            MarkNeedsLayout();
        }
    }

    public int ChildCount => _children.ChildCount;
    public RenderBox? FirstChild => _children.FirstChild;
    public RenderBox? LastChild => _children.LastChild;

    protected override double ComputeMinIntrinsicWidth(double height) =>
        MaxOfChildren(child => child.GetMinIntrinsicWidth(height)) * ChildCount;

    protected override double ComputeMaxIntrinsicWidth(double height) =>
        MaxOfChildren(child => child.GetMaxIntrinsicWidth(height)) * ChildCount;

    protected override double ComputeMinIntrinsicHeight(double width) =>
        MaxOfChildren(child => child.GetMinIntrinsicHeight(width));

    protected override double ComputeMaxIntrinsicHeight(double width) =>
        MaxOfChildren(child => child.GetMaxIntrinsicHeight(width));

    private double MaxOfChildren(Func<RenderBox, double> extentOf)
    {
        double extent = 0.0;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            extent = Math.Max(extent, extentOf(child));
        }

        return extent;
    }

    protected override double? ComputeDistanceToActualBaseline(TextBaseline baseline) =>
        _children.DefaultComputeDistanceToHighestActualBaseline(baseline);

    public override void SetupParentData(RenderObject child)
    {
        if (child.parentData is not SegmentedButtonContainerBoxParentData)
        {
            child.parentData = new SegmentedButtonContainerBoxParentData();
        }
    }

    private static SegmentedButtonContainerBoxParentData DataOf(RenderBox child) =>
        (SegmentedButtonContainerBoxParentData)child.parentData!;

    private void LayoutRects(Func<RenderBox, RenderBox?> nextChild, RenderBox? leftChild)
    {
        double start = 0.0;
        for (RenderBox? child = leftChild; child is not null; child = nextChild(child))
        {
            SegmentedButtonContainerBoxParentData childParentData = DataOf(child);
            if (Direction == Axis.Vertical)
            {
                childParentData.offset = new Offset(0.0, start);
                start += child.Size.Height;
            }
            else
            {
                childParentData.offset = new Offset(start, 0.0);
                start += child.Size.Width;
            }

            childParentData.SurroundingRect = RRect.FromRectAndCorners(childParentData.offset & child.Size);
        }
    }

    private Size CalculateChildSize(BoxConstraints constraints) => Direction == Axis.Horizontal
        ? CalculateHorizontalChildSize(constraints)
        : CalculateVerticalChildSize(constraints);

    private Size CalculateHorizontalChildSize(BoxConstraints constraints)
    {
        double childWidth;
        if (_isExpanded)
        {
            childWidth = constraints.MaxWidth / ChildCount;
        }
        else
        {
            childWidth = Math.Max(
                constraints.MinWidth / ChildCount,
                MaxOfChildren(static child => child.GetMaxIntrinsicWidth(double.PositiveInfinity)));
            childWidth = Math.Min(childWidth, constraints.MaxWidth / ChildCount);
        }

        return new Size(childWidth, MaxOfChildren(child => child.GetMaxIntrinsicHeight(childWidth)));
    }

    private Size CalculateVerticalChildSize(BoxConstraints constraints)
    {
        double childHeight;
        if (_isExpanded)
        {
            childHeight = constraints.MaxHeight / ChildCount;
        }
        else
        {
            childHeight = Math.Max(
                constraints.MinHeight / ChildCount,
                MaxOfChildren(static child => child.GetMaxIntrinsicHeight(double.PositiveInfinity)));
            childHeight = Math.Min(childHeight, constraints.MaxHeight / ChildCount);
        }

        double maxWidth = 0.0;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            maxWidth = Math.Max(maxWidth, child.GetMaxIntrinsicWidth(maxWidth));
        }

        // When the parent provides a tight width constraint in the vertical
        // direction, use that width for layout so the visual size and the
        // interactive area match. This preserves the intrinsic (shrink-wrap)
        // sizing behavior when the width is unconstrained.
        if (constraints.HasTightWidth && maxWidth < constraints.MaxWidth)
        {
            maxWidth = constraints.MaxWidth;
        }

        return new Size(maxWidth, childHeight);
    }

    private Size ComputeOverallSizeFromChildSize(Size childSize, BoxConstraints constraints) =>
        constraints.Constrain(Direction == Axis.Vertical
            ? new Size(childSize.Width, childSize.Height * ChildCount)
            : new Size(childSize.Width * ChildCount, childSize.Height));

    // Flutter constrains to the last layout's constraints here, which are not available before the first layout.
    protected override Size ComputeDryLayout(BoxConstraints constraints) =>
        ComputeOverallSizeFromChildSize(CalculateChildSize(constraints), constraints);

    protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline)
    {
        BoxConstraints childConstraints = BoxConstraints.Tight(CalculateChildSize(constraints));
        BaselineOffset baselineOffset = BaselineOffset.NoBaseline;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            baselineOffset = baselineOffset.MinOf(
                new BaselineOffset(child.GetDryBaseline(childConstraints, baseline)));
        }

        return baselineOffset.Offset;
    }

    protected override void PerformLayout()
    {
        Size childSize = CalculateChildSize(Constraints);
        BoxConstraints childConstraints = BoxConstraints.TightFor(width: childSize.Width, height: childSize.Height);
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            child.Layout(childConstraints, parentUsesSize: true);
        }

        switch (TextDirection)
        {
            case TextDirection.Rtl:
                LayoutRects(ChildBefore, LastChild);
                break;
            case TextDirection.Ltr:
                LayoutRects(ChildAfter, FirstChild);
                break;
        }

        Size = ComputeOverallSizeFromChildSize(childSize, Constraints);
    }

    public override void Paint(PaintingContext context, Offset offset)
    {
        Rect borderRect = (offset + new Offset(0.0, TapTargetVerticalPadding / 2))
            & new Size(Size.Width, Size.Height - TapTargetVerticalPadding);
        Path borderClipPath = EnabledBorder.GetInnerPath(borderRect, textDirection: TextDirection);
        RenderBox? previousChild = null;
        int index = 0;
        Path? enabledClipPath = null;
        Path? disabledClipPath = null;

        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            SegmentedButtonContainerBoxParentData childParentData = DataOf(child);
            Rect childRect = childParentData.SurroundingRect!.Value.OuterRect.Shift(offset);

            context.Canvas.Save();
            context.Canvas.ClipPath(borderClipPath);
            context.PaintChild(child, childParentData.offset + offset);
            context.Canvas.Restore();

            // Compute a clip rect for the outer border of the child.
            double segmentLeft;
            double segmentRight;
            double dividerPos;
            double borderOutset = Math.Max(EnabledBorder.Side.StrokeOutset, DisabledBorder.Side.StrokeOutset);
            if (TextDirection == TextDirection.Rtl)
            {
                segmentLeft = child == LastChild ? borderRect.Left - borderOutset : childRect.Left;
                segmentRight = child == FirstChild ? borderRect.Right + borderOutset : childRect.Right;
                dividerPos = segmentRight;
            }
            else
            {
                segmentLeft = child == FirstChild ? borderRect.Left - borderOutset : childRect.Left;
                segmentRight = child == LastChild ? borderRect.Right + borderOutset : childRect.Right;
                dividerPos = segmentLeft;
            }

            Rect segmentClipRect = Rect.FromLTRB(
                segmentLeft,
                borderRect.Top - borderOutset,
                segmentRight,
                borderRect.Bottom + borderOutset);

            // Add the clip rect to the appropriate border clip path.
            if (Segments[index].Enabled)
            {
                (enabledClipPath ??= new Path()).AddRect(segmentClipRect);
            }
            else
            {
                (disabledClipPath ??= new Path()).AddRect(segmentClipRect);
            }

            // Paint the divider between this segment and the previous one.
            if (previousChild is not null)
            {
                BorderSide divider = Segments[index - 1].Enabled || Segments[index].Enabled
                    ? EnabledBorder.Side.CopyWith(strokeAlign: 0.0)
                    : DisabledBorder.Side.CopyWith(strokeAlign: 0.0);
                if (Direction == Axis.Horizontal)
                {
                    var top = new Offset(dividerPos, borderRect.Top);
                    var bottom = new Offset(dividerPos, borderRect.Bottom);
                    context.Canvas.DrawLine(top, bottom, divider.ToPaint());
                }
                else
                {
                    var start = new Offset(borderRect.Left, childRect.Top);
                    var end = new Offset(borderRect.Right, childRect.Top);
                    context.Canvas.Save();
                    context.Canvas.ClipPath(borderClipPath);
                    context.Canvas.DrawLine(start, end, divider.ToPaint());
                    context.Canvas.Restore();
                }
            }

            previousChild = child;
            index += 1;
        }

        // Paint the outer border for both disabled and enabled clip rect if needed.
        if (disabledClipPath is null)
        {
            // Just paint the enabled border with no clip.
            EnabledBorder.Paint(context.Canvas, borderRect, textDirection: TextDirection);
        }
        else if (enabledClipPath is null)
        {
            // Just paint the disabled border with no clip.
            DisabledBorder.Paint(context.Canvas, borderRect, textDirection: TextDirection);
        }
        else
        {
            // Paint both of them clipped appropriately for the children segments.
            context.Canvas.Save();
            context.Canvas.ClipPath(enabledClipPath);
            EnabledBorder.Paint(context.Canvas, borderRect, textDirection: TextDirection);
            context.Canvas.Restore();
            context.Canvas.Save();
            context.Canvas.ClipPath(disabledClipPath);
            DisabledBorder.Paint(context.Canvas, borderRect, textDirection: TextDirection);
            context.Canvas.Restore();
        }
    }

    protected override bool HitTestChildren(BoxHitTestResult result, Offset position)
    {
        for (RenderBox? child = LastChild; child is not null; child = ChildBefore(child))
        {
            SegmentedButtonContainerBoxParentData childParentData = DataOf(child);
            if (childParentData.SurroundingRect!.Value.Contains(position))
            {
                RenderBox hitChild = child;
                return result.AddWithPaintOffset(
                    offset: childParentData.offset,
                    position: position,
                    hitTest: (hitResult, localOffset) =>
                    {
                        DebugAssertions.Assert(localOffset == position - childParentData.offset);
                        return hitChild.HitTest(hitResult, localOffset);
                    });
            }
        }

        return false;
    }

    public void Add(RenderBox child) => _children.Add(child);

    public void AddAll(List<RenderBox>? children) => _children.AddAll(children);
    public void RemoveAll() => _children.RemoveAll();
    public RenderBox? ChildBefore(RenderBox child) => _children.ChildBefore(child);
    public RenderBox? ChildAfter(RenderBox child) => _children.ChildAfter(child);
    public void DefaultPaint(PaintingContext context, Offset offset) => _children.DefaultPaint(context, offset);
    public bool DefaultHitTestChildren(BoxHitTestResult result, Offset position) =>
        _children.DefaultHitTestChildren(result, position);

    public override void VisitChildren(Action<RenderObject> visitor) => _children.VisitChildren(visitor);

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
