using System.Diagnostics;
using Plumix.Foundation;
using Plumix.Painting;
using Plumix.UI;
using Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/rendering/wrap.dart

namespace Plumix.Rendering;

public enum WrapAlignment
{
    Start,
    End,
    Center,
    SpaceBetween,
    SpaceAround,
    SpaceEvenly,
}

public enum WrapCrossAlignment
{
    Start,
    End,
    Center,
}

public class WrapParentData : ContainerBoxParentData<RenderBox>
{
}

public class RenderWrap : RenderBox,
    IRenderBoxContainerDefaultsMixin<RenderBox, WrapParentData>,
    IRenderObjectContainer
{
    private readonly RenderBoxContainerDefaultsMixin<RenderBox, WrapParentData> _container;
    private Axis _direction;
    private WrapAlignment _alignment;
    private double _spacing;
    private WrapAlignment _runAlignment;
    private double _runSpacing;
    private WrapCrossAlignment _crossAxisAlignment;
    private TextDirection? _textDirection;
    private VerticalDirection _verticalDirection;
    private Clip _clipBehavior;
    private bool _hasVisualOverflow;

    public RenderWrap(
        List<RenderBox>? children = null,
        Axis direction = Axis.Horizontal,
        WrapAlignment alignment = WrapAlignment.Start,
        double spacing = 0,
        WrapAlignment runAlignment = WrapAlignment.Start,
        double runSpacing = 0,
        WrapCrossAlignment crossAxisAlignment = WrapCrossAlignment.Start,
        TextDirection? textDirection = null,
        VerticalDirection verticalDirection = VerticalDirection.Down,
        Clip clipBehavior = Clip.None)
    {
        _container = new RenderBoxContainerDefaultsMixin<RenderBox, WrapParentData>(this);
        _direction = direction;
        _alignment = alignment;
        _spacing = spacing;
        _runAlignment = runAlignment;
        _runSpacing = runSpacing;
        _crossAxisAlignment = crossAxisAlignment;
        _textDirection = textDirection;
        _verticalDirection = verticalDirection;
        _clipBehavior = clipBehavior;

        if (children is not null)
        {
            AddAll(children);
        }
    }

    public Axis Direction
    {
        get => _direction;
        set => SetLayoutProperty(ref _direction, value);
    }

    public WrapAlignment Alignment
    {
        get => _alignment;
        set => SetLayoutProperty(ref _alignment, value);
    }

    public double Spacing
    {
        get => _spacing;
        set => SetLayoutProperty(ref _spacing, value);
    }

    public WrapAlignment RunAlignment
    {
        get => _runAlignment;
        set => SetLayoutProperty(ref _runAlignment, value);
    }

    public double RunSpacing
    {
        get => _runSpacing;
        set => SetLayoutProperty(ref _runSpacing, value);
    }

    public WrapCrossAlignment CrossAxisAlignment
    {
        get => _crossAxisAlignment;
        set => SetLayoutProperty(ref _crossAxisAlignment, value);
    }

    public TextDirection? TextDirection
    {
        get => _textDirection;
        set => SetLayoutProperty(ref _textDirection, value);
    }

    public VerticalDirection VerticalDirection
    {
        get => _verticalDirection;
        set => SetLayoutProperty(ref _verticalDirection, value);
    }

    public Clip ClipBehavior
    {
        get => _clipBehavior;
        set
        {
            if (_clipBehavior == value)
            {
                return;
            }

            _clipBehavior = value;
            MarkNeedsPaint();
            MarkNeedsSemanticsUpdate();
        }
    }

    public RenderBox? FirstChild => _container.FirstChild;
    public RenderBox? LastChild => _container.LastChild;
    public int ChildCount => _container.ChildCount;

    public void Add(RenderBox child) => _container.Add(child);

    public void AddAll(List<RenderBox>? children) => _container.AddAll(children);

    public void RemoveAll() => _container.RemoveAll();
    public RenderBox? ChildBefore(RenderBox child) => _container.ChildBefore(child);
    public RenderBox? ChildAfter(RenderBox child) => _container.ChildAfter(child);
    public void Insert(RenderBox child, RenderBox? after = null) => _container.Insert(child, after);
    public void Move(RenderBox child, RenderBox? after = null) => _container.Move(child, after);
    public void Remove(RenderBox child) => _container.Remove(child);

    public override void SetupParentData(RenderObject child)
    {
        if (child.parentData is not WrapParentData)
        {
            child.parentData = new WrapParentData();
        }
    }

    private bool DebugHasNecessaryDirections()
    {
        string type = Diagnostics.DescribeType(GetType());
        bool horizontal = Direction == Axis.Horizontal;
        if (FirstChild is not null && !ReferenceEquals(LastChild, FirstChild) && horizontal)
        {
            // i.e. there's more than one child
            DebugAssertions.Assert(
                TextDirection is not null,
                $"Horizontal {type} with multiple children has a null textDirection, so the layout order is "
                + "undefined.");
        }

        if (Alignment is WrapAlignment.Start or WrapAlignment.End && horizontal)
        {
            DebugAssertions.Assert(
                TextDirection is not null,
                $"Horizontal {type} with alignment {Diagnostics.DescribeValue(Alignment)} has a null "
                + "textDirection, so the alignment cannot be resolved.");
        }

        if (RunAlignment is WrapAlignment.Start or WrapAlignment.End && !horizontal)
        {
            DebugAssertions.Assert(
                TextDirection is not null,
                $"Vertical {type} with runAlignment {Diagnostics.DescribeValue(RunAlignment)} has a null "
                + "textDirection, so the alignment cannot be resolved.");
        }

        if (CrossAxisAlignment is WrapCrossAlignment.Start or WrapCrossAlignment.End && !horizontal)
        {
            DebugAssertions.Assert(
                TextDirection is not null,
                $"Vertical {type} with crossAxisAlignment {Diagnostics.DescribeValue(CrossAxisAlignment)} has a "
                + "null textDirection, so the alignment cannot be resolved.");
        }

        return true;
    }

    protected override double ComputeMinIntrinsicWidth(double height)
    {
        return Direction == Axis.Horizontal
            ? MaxOverChildren(child => child.GetMinIntrinsicWidth(double.PositiveInfinity))
            : GetDryLayout(new BoxConstraints(MaxHeight: height)).Width;
    }

    protected override double ComputeMaxIntrinsicWidth(double height)
    {
        return Direction == Axis.Horizontal
            ? SumOverChildren(child => child.GetMaxIntrinsicWidth(double.PositiveInfinity))
            : GetDryLayout(new BoxConstraints(MaxHeight: height)).Width;
    }

    protected override double ComputeMinIntrinsicHeight(double width)
    {
        return Direction == Axis.Horizontal
            ? GetDryLayout(new BoxConstraints(MaxWidth: width)).Height
            : MaxOverChildren(child => child.GetMinIntrinsicHeight(double.PositiveInfinity));
    }

    protected override double ComputeMaxIntrinsicHeight(double width)
    {
        return Direction == Axis.Horizontal
            ? GetDryLayout(new BoxConstraints(MaxWidth: width)).Height
            : SumOverChildren(child => child.GetMaxIntrinsicHeight(double.PositiveInfinity));
    }

    private double MaxOverChildren(Func<RenderBox, double> extent)
    {
        double result = 0.0;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            result = Math.Max(result, extent(child));
        }

        return result;
    }

    private double SumOverChildren(Func<RenderBox, double> extent)
    {
        double result = 0.0;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            result += extent(child);
        }

        return result;
    }

    protected override double? ComputeDistanceToActualBaseline(TextBaseline baseline) =>
        _container.DefaultComputeDistanceToHighestActualBaseline(baseline);

    protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline)
    {
        if (FirstChild is null)
        {
            return null;
        }

        BoxConstraints childConstraints = Direction == Axis.Horizontal
            ? new BoxConstraints(MaxWidth: constraints.MaxWidth)
            : new BoxConstraints(MaxHeight: constraints.MaxHeight);

        (AxisSize childrenAxisSize, List<RunMetrics> runMetrics) = ComputeRuns(
            constraints,
            ChildLayoutHelper.DryLayoutChild);
        AxisSize containerAxisSize = childrenAxisSize.ApplyConstraints(constraints, Direction);

        BaselineOffset baselineOffset = BaselineOffset.NoBaseline;
        PositionChildren(
            runMetrics,
            childrenAxisSize,
            containerAxisSize,
            (offset, child) => baselineOffset = baselineOffset.MinOf(
                new BaselineOffset(child.GetDryBaseline(childConstraints, baseline)) + offset.Dy),
            child => child.GetDryLayout(childConstraints));
        return baselineOffset.Offset;
    }

    protected override Size ComputeDryLayout(BoxConstraints constraints)
    {
        bool horizontal = Direction == Axis.Horizontal;
        BoxConstraints childConstraints = horizontal
            ? new BoxConstraints(MaxWidth: constraints.MaxWidth)
            : new BoxConstraints(MaxHeight: constraints.MaxHeight);
        double mainAxisLimit = horizontal ? constraints.MaxWidth : constraints.MaxHeight;

        double mainAxisExtent = 0.0;
        double crossAxisExtent = 0.0;
        double runMainAxisExtent = 0.0;
        double runCrossAxisExtent = 0.0;
        int childCount = 0;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            AxisSize childSize = AxisSize.FromSize(
                ChildLayoutHelper.DryLayoutChild(child, childConstraints),
                Direction);
            // There must be at least one child before we move on to the next run.
            if (childCount > 0 && runMainAxisExtent + childSize.MainAxisExtent + Spacing > mainAxisLimit)
            {
                mainAxisExtent = Math.Max(mainAxisExtent, runMainAxisExtent);
                crossAxisExtent += runCrossAxisExtent + RunSpacing;
                runMainAxisExtent = 0.0;
                runCrossAxisExtent = 0.0;
                childCount = 0;
            }

            runMainAxisExtent += childSize.MainAxisExtent;
            runCrossAxisExtent = Math.Max(runCrossAxisExtent, childSize.CrossAxisExtent);
            if (childCount > 0)
            {
                runMainAxisExtent += Spacing;
            }

            childCount += 1;
        }

        crossAxisExtent += runCrossAxisExtent;
        mainAxisExtent = Math.Max(mainAxisExtent, runMainAxisExtent);

        return constraints.Constrain(new AxisSize(mainAxisExtent, crossAxisExtent).ToSize(Direction));
    }

    protected override void PerformLayout()
    {
        BoxConstraints constraints = Constraints;
        DebugAssertions.Assert(DebugHasNecessaryDirections());
        if (FirstChild is null)
        {
            Size = constraints.Smallest;
            _hasVisualOverflow = false;
            return;
        }

        (AxisSize childrenAxisSize, List<RunMetrics> runMetrics) = ComputeRuns(
            constraints,
            ChildLayoutHelper.LayoutChild);
        AxisSize containerAxisSize = childrenAxisSize.ApplyConstraints(constraints, Direction);
        Size = containerAxisSize.ToSize(Direction);
        AxisSize freeAxisSize = containerAxisSize - childrenAxisSize;
        _hasVisualOverflow = freeAxisSize.MainAxisExtent < 0.0 || freeAxisSize.CrossAxisExtent < 0.0;
        PositionChildren(
            runMetrics,
            freeAxisSize,
            containerAxisSize,
            static (offset, child) => ((WrapParentData)child.parentData!).offset = offset,
            static child => child.Size);
    }

    private (AxisSize ChildrenSize, List<RunMetrics> RunMetrics) ComputeRuns(
        BoxConstraints constraints,
        ChildLayouter layoutChild)
    {
        bool horizontal = Direction == Axis.Horizontal;
        BoxConstraints childConstraints = horizontal
            ? new BoxConstraints(MaxWidth: constraints.MaxWidth)
            : new BoxConstraints(MaxHeight: constraints.MaxHeight);
        double mainAxisLimit = horizontal ? constraints.MaxWidth : constraints.MaxHeight;

        bool flipMainAxis = AreAxesFlipped().FlipMainAxis;
        var runMetrics = new List<RunMetrics>();

        RunMetrics? currentRun = null;
        AxisSize childrenAxisSize = AxisSize.Empty;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            AxisSize childSize = AxisSize.FromSize(layoutChild(child, childConstraints), Direction);
            RunMetrics? newRun = currentRun is null
                ? new RunMetrics(child, childSize)
                : currentRun.TryAddingNewChild(child, childSize, flipMainAxis, Spacing, mainAxisLimit);
            if (newRun is not null)
            {
                runMetrics.Add(newRun);
                childrenAxisSize += currentRun?.AxisSize.Flipped ?? AxisSize.Empty;
                currentRun = newRun;
            }
        }

        double totalRunSpacing = RunSpacing * (runMetrics.Count - 1);
        childrenAxisSize += new AxisSize(totalRunSpacing, 0.0) + currentRun!.AxisSize.Flipped;
        return (childrenAxisSize.Flipped, runMetrics);
    }

    private void PositionChildren(
        List<RunMetrics> runMetrics,
        AxisSize freeAxisSize,
        AxisSize containerAxisSize,
        Action<Offset, RenderBox> positionChild,
        Func<RenderBox, Size> getChildSize)
    {
        double crossAxisFreeSpace = Math.Max(0.0, freeAxisSize.CrossAxisExtent);

        (bool flipMainAxis, bool flipCrossAxis) = AreAxesFlipped();
        double effectiveCrossAlignment = ResolveCrossAlignment(flipCrossAxis);
        (double runLeadingSpace, double runBetweenSpace) = DistributeSpace(
            RunAlignment,
            crossAxisFreeSpace,
            RunSpacing,
            runMetrics.Count,
            flipCrossAxis);

        double runCrossAxisOffset = runLeadingSpace;
        IEnumerable<RunMetrics> runs = flipCrossAxis ? Enumerable.Reverse(runMetrics) : runMetrics;
        foreach (RunMetrics run in runs)
        {
            double runCrossAxisExtent = run.AxisSize.CrossAxisExtent;
            double mainAxisFreeSpace = Math.Max(
                0.0,
                containerAxisSize.MainAxisExtent - run.AxisSize.MainAxisExtent);
            (double childLeadingSpace, double childBetweenSpace) = DistributeSpace(
                Alignment,
                mainAxisFreeSpace,
                Spacing,
                run.ChildCount,
                flipMainAxis);

            double childMainAxisOffset = childLeadingSpace;
            int remainingChildCount = run.ChildCount;
            for (RenderBox? child = run.LeadingChild;
                 child is not null && remainingChildCount > 0;
                 child = flipMainAxis ? ChildBefore(child) : ChildAfter(child), remainingChildCount -= 1)
            {
                AxisSize childSize = AxisSize.FromSize(getChildSize(child), Direction);
                double childCrossAxisOffset =
                    effectiveCrossAlignment * (runCrossAxisExtent - childSize.CrossAxisExtent);
                positionChild(ToOffset(childMainAxisOffset, runCrossAxisOffset + childCrossAxisOffset), child);
                childMainAxisOffset += childSize.MainAxisExtent + childBetweenSpace;
            }

            runCrossAxisOffset += runCrossAxisExtent + runBetweenSpace;
        }
    }

    private readonly LayerHandle<ClipRectLayer> _clipRectLayer = new();

    /// <inheritdoc />
    public override void Dispose()
    {
        _clipRectLayer.Layer = null;
        base.Dispose();
    }

    public override void Paint(PaintingContext context, Offset offset)
    {
        if (_hasVisualOverflow && ClipBehavior != Clip.None)
        {
            _clipRectLayer.Layer = context.PushClipRect(
                NeedsCompositing,
                offset,
                Offset.Zero & Size,
                DefaultPaint,
                ClipBehavior,
                _clipRectLayer.Layer);
            return;
        }

        _clipRectLayer.Layer = null;
        DefaultPaint(context, offset);
    }

    public override void VisitChildren(Action<RenderObject> visitor)
    {
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            visitor(child);
        }
    }

    public override void VisitChildrenForSemantics(Action<RenderObject> visitor)
    {
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            visitor(child);
        }
    }

    protected override bool HitTestChildren(BoxHitTestResult result, Offset position)
    {
        return DefaultHitTestChildren(result, position);
    }

    public void DefaultPaint(PaintingContext context, Offset offset) => _container.DefaultPaint(context, offset);

    public bool DefaultHitTestChildren(BoxHitTestResult result, Offset position)
    {
        return _container.DefaultHitTestChildren(result, position);
    }

    bool IRenderObjectContainer.DebugValidateChild(RenderObject child) =>
        DebugValidateChildType<RenderBox>(this, child);

    void IRenderObjectContainer.Insert(RenderObject child, RenderObject? after)
    {
        Insert((RenderBox)child, after as RenderBox);
    }

    void IRenderObjectContainer.Move(RenderObject child, RenderObject? after)
    {
        Move((RenderBox)child, after as RenderBox);
    }

    void IRenderObjectContainer.Remove(RenderObject child)
    {
        Remove((RenderBox)child);
    }

    private (bool FlipMainAxis, bool FlipCrossAxis) AreAxesFlipped()
    {
        bool flipHorizontal = (TextDirection ?? UI.TextDirection.Ltr) == UI.TextDirection.Rtl;
        bool flipVertical = VerticalDirection == Painting.VerticalDirection.Up;
        return Direction == Axis.Horizontal
            ? (flipHorizontal, flipVertical)
            : (flipVertical, flipHorizontal);
    }

    private double ResolveCrossAlignment(bool flipCrossAxis)
    {
        double alignment = CrossAxisAlignment switch
        {
            WrapCrossAlignment.Start => 0,
            WrapCrossAlignment.Center => 0.5,
            WrapCrossAlignment.End => 1,
            _ => throw new ArgumentOutOfRangeException(),
        };
        return flipCrossAxis ? 1 - alignment : alignment;
    }

    private static (double LeadingSpace, double BetweenSpace) DistributeSpace(
        WrapAlignment alignment,
        double freeSpace,
        double itemSpacing,
        int itemCount,
        bool flipped)
    {
        return alignment switch
        {
            WrapAlignment.Start => (flipped ? freeSpace : 0, itemSpacing),
            WrapAlignment.End => (flipped ? 0 : freeSpace, itemSpacing),
            WrapAlignment.Center => (freeSpace / 2, itemSpacing),
            WrapAlignment.SpaceBetween when itemCount < 2 =>
                (flipped ? freeSpace : 0, itemSpacing),
            WrapAlignment.SpaceBetween => (0, (freeSpace / (itemCount - 1)) + itemSpacing),
            WrapAlignment.SpaceAround =>
                (freeSpace / itemCount / 2, (freeSpace / itemCount) + itemSpacing),
            WrapAlignment.SpaceEvenly =>
                (freeSpace / (itemCount + 1), (freeSpace / (itemCount + 1)) + itemSpacing),
            _ => throw new ArgumentOutOfRangeException(nameof(alignment)),
        };
    }

    private Offset ToOffset(double mainOffset, double crossOffset) => Direction == Axis.Horizontal
        ? new Offset(mainOffset, crossOffset)
        : new Offset(crossOffset, mainOffset);

    private void SetLayoutProperty<T>(ref T field, T value)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        field = value;
        MarkNeedsLayout();
    }

    // Dart: _AxisSize. A size that uses the wrap's main axis and cross axis as its coordinate axes.
    private readonly record struct AxisSize(double MainAxisExtent, double CrossAxisExtent)
    {
        public static readonly AxisSize Empty = new(0.0, 0.0);

        public static AxisSize FromSize(Size size, Axis direction) => direction == Axis.Horizontal
            ? new AxisSize(size.Width, size.Height)
            : new AxisSize(size.Height, size.Width);

        public AxisSize Flipped => new(CrossAxisExtent, MainAxisExtent);

        public Size ToSize(Axis direction) => direction == Axis.Horizontal
            ? new Size(MainAxisExtent, CrossAxisExtent)
            : new Size(CrossAxisExtent, MainAxisExtent);

        public AxisSize ApplyConstraints(BoxConstraints constraints, Axis direction) =>
            FromSize(constraints.Constrain(ToSize(direction)), direction);

        public static AxisSize operator +(AxisSize a, AxisSize b) =>
            new(a.MainAxisExtent + b.MainAxisExtent, Math.Max(a.CrossAxisExtent, b.CrossAxisExtent));

        public static AxisSize operator -(AxisSize a, AxisSize b) =>
            new(a.MainAxisExtent - b.MainAxisExtent, a.CrossAxisExtent - b.CrossAxisExtent);
    }

    // Dart: _RunMetrics.
    private sealed class RunMetrics(RenderBox leadingChild, AxisSize axisSize)
    {
        public AxisSize AxisSize { get; private set; } = axisSize;

        public int ChildCount { get; private set; } = 1;

        public RenderBox LeadingChild { get; private set; } = leadingChild;

        // Look ahead, creates a new run if incorporating the child would exceed the allowed line width.
        public RunMetrics? TryAddingNewChild(
            RenderBox child,
            AxisSize childSize,
            bool flipMainAxis,
            double spacing,
            double maxMainExtent)
        {
            bool needsNewRun =
                AxisSize.MainAxisExtent + childSize.MainAxisExtent + spacing - maxMainExtent
                > Constants.PrecisionErrorTolerance;
            if (needsNewRun)
            {
                return new RunMetrics(child, childSize);
            }

            AxisSize += childSize + new AxisSize(spacing, 0.0);
            ChildCount += 1;
            if (flipMainAxis)
            {
                LeadingChild = child;
            }

            return null;
        }
    }

    /// <inheritdoc />
    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new EnumProperty<Axis>("direction", Direction));
        properties.Add(new EnumProperty<WrapAlignment>("alignment", Alignment));
        properties.Add(new DoubleProperty("spacing", Spacing));
        properties.Add(new EnumProperty<WrapAlignment>("runAlignment", RunAlignment));
        properties.Add(new DoubleProperty("runSpacing", RunSpacing));
        properties.Add(new DoubleProperty("crossAxisAlignment", RunSpacing));
        properties.Add(new EnumProperty<TextDirection>(
            "textDirection",
            TextDirection,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new EnumProperty<VerticalDirection>(
            "verticalDirection",
            VerticalDirection,
            defaultValue: VerticalDirection.Down));
    }

    /// <inheritdoc />
    public override List<DiagnosticsNode> DebugDescribeChildren() => _container.DebugDescribeChildren();
}
