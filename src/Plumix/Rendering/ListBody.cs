using Plumix.UI;
using Plumix.Foundation;

namespace Plumix.Rendering;

// Dart parity source: flutter/packages/flutter/lib/src/rendering/list_body.dart

public class ListBodyParentData : ContainerBoxParentData<RenderBox>;

public class RenderListBody : RenderBox,
    IRenderBoxContainerDefaultsMixin<RenderBox, ListBodyParentData>,
    IRenderObjectContainer
{
    private readonly RenderBoxContainerDefaultsMixin<RenderBox, ListBodyParentData> _container;
    private AxisDirection _axisDirection;

    public RenderListBody(List<RenderBox>? children = null, AxisDirection axisDirection = AxisDirection.Down)
    {
        _container = new RenderBoxContainerDefaultsMixin<RenderBox, ListBodyParentData>(this);
        _axisDirection = axisDirection;
        AddAll(children);
    }

    public AxisDirection AxisDirection
    {
        get => _axisDirection;
        set
        {
            if (_axisDirection == value) return;
            _axisDirection = value;
            MarkNeedsLayout();
        }
    }

    public Axis MainAxis => ScrollDirectionUtils.AxisDirectionToAxis(AxisDirection);

    public int ChildCount => _container.ChildCount;

    public RenderBox? FirstChild => _container.FirstChild;

    public RenderBox? LastChild => _container.LastChild;

    public RenderBox? ChildBefore(RenderBox child) => _container.ChildBefore(child);

    public RenderBox? ChildAfter(RenderBox child) => _container.ChildAfter(child);

    public void Add(RenderBox child) => _container.Add(child);

    public void AddAll(List<RenderBox>? children) => _container.AddAll(children);

    public void RemoveAll() => _container.RemoveAll();

    public override void SetupParentData(RenderObject child)
    {
        if (child.parentData is not ListBodyParentData) child.parentData = new ListBodyParentData();
    }

    protected override double ComputeMinIntrinsicWidth(double height)
    {
        return MainAxis == Axis.Horizontal
            ? SumIntrinsic(static (child, extent) => child.GetMinIntrinsicWidth(extent), height)
            : MaxIntrinsic(static (child, extent) => child.GetMinIntrinsicWidth(extent), height);
    }

    protected override double ComputeMaxIntrinsicWidth(double height)
    {
        return MainAxis == Axis.Horizontal
            ? SumIntrinsic(static (child, extent) => child.GetMaxIntrinsicWidth(extent), height)
            : MaxIntrinsic(static (child, extent) => child.GetMaxIntrinsicWidth(extent), height);
    }

    protected override double ComputeMinIntrinsicHeight(double width)
    {
        return MainAxis == Axis.Horizontal
            ? MaxIntrinsic(static (child, extent) => child.GetMinIntrinsicHeight(extent), width)
            : SumIntrinsic(static (child, extent) => child.GetMinIntrinsicHeight(extent), width);
    }

    protected override double ComputeMaxIntrinsicHeight(double width)
    {
        return MainAxis == Axis.Horizontal
            ? MaxIntrinsic(static (child, extent) => child.GetMaxIntrinsicHeight(extent), width)
            : SumIntrinsic(static (child, extent) => child.GetMaxIntrinsicHeight(extent), width);
    }

    protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline)
    {
        DebugAssertions.Assert(DebugCheckConstraints(constraints));
        if (MainAxis == Axis.Horizontal)
        {
            var horizontalChildConstraints = BoxConstraints.TightFor(height: constraints.MaxHeight);
            BaselineOffset baselineOffset = BaselineOffset.NoBaseline;
            for (RenderBox? each = FirstChild; each is not null; each = ChildAfter(each))
            {
                baselineOffset = baselineOffset.MinOf(
                    new BaselineOffset(each.GetDryBaseline(horizontalChildConstraints, baseline)));
            }

            return baselineOffset.Offset;
        }

        bool up = AxisDirection == AxisDirection.Up;
        var childConstraints = BoxConstraints.TightFor(width: constraints.MaxWidth);
        double mainAxisExtent = 0.0;
        for (RenderBox? child = up ? LastChild : FirstChild;
             child is not null;
             child = up ? ChildBefore(child) : ChildAfter(child))
        {
            double? childBaseline = child.GetDryBaseline(childConstraints, baseline);
            if (childBaseline is not null)
            {
                return childBaseline + mainAxisExtent;
            }

            mainAxisExtent += child.GetDryLayout(childConstraints).Height;
        }

        return null;
    }

    protected override Size ComputeDryLayout(BoxConstraints constraints)
    {
        DebugAssertions.Assert(DebugCheckConstraints(constraints));
        bool horizontal = MainAxis == Axis.Horizontal;
        BoxConstraints innerConstraints = horizontal
            ? BoxConstraints.TightFor(height: constraints.MaxHeight)
            : BoxConstraints.TightFor(width: constraints.MaxWidth);
        double mainAxisExtent = 0.0;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            Size childSize = child.GetDryLayout(innerConstraints);
            mainAxisExtent += horizontal ? childSize.Width : childSize.Height;
        }

        return constraints.Constrain(horizontal
            ? new Size(mainAxisExtent, constraints.MaxHeight)
            : new Size(constraints.MaxWidth, mainAxisExtent));
    }

    private bool DebugCheckConstraints(BoxConstraints constraints)
    {
        if (MainAxis == Axis.Horizontal ? constraints.HasBoundedWidth : constraints.HasBoundedHeight)
        {
            throw new FlutterError(
            [
                new ErrorSummary("RenderListBody must have unlimited space along its main axis."),
                new ErrorDescription(
                    "RenderListBody does not clip or resize its children, so it must be "
                    + "placed in a parent that does not constrain the main "
                    + "axis."),
                new ErrorHint(
                    "You probably want to put the RenderListBody inside a "
                    + "RenderViewport with a matching main axis."),
            ]);
        }

        if (MainAxis == Axis.Horizontal ? constraints.HasBoundedHeight : constraints.HasBoundedWidth)
        {
            return true;
        }

        throw new FlutterError(
        [
            new ErrorSummary("RenderListBody must have a bounded constraint for its cross axis."),
            new ErrorDescription(
                "RenderListBody forces its children to expand to fit the RenderListBody's container, "
                + "so it must be placed in a parent that constrains the cross "
                + "axis to a finite dimension."),
            new ErrorHint(
                "If you are attempting to nest a RenderListBody with "
                + "one direction inside one of another direction, you will want to "
                + "wrap the inner one inside a box that fixes the dimension in that direction, "
                + "for example, a RenderIntrinsicWidth or RenderIntrinsicHeight object. "
                + "This is relatively expensive, however."),
        ]);
    }

    protected override void PerformLayout()
    {
        BoxConstraints constraints = Constraints;
        DebugAssertions.Assert(DebugCheckConstraints(constraints));
        bool horizontal = MainAxis == Axis.Horizontal;
        BoxConstraints innerConstraints = horizontal
            ? BoxConstraints.TightFor(height: constraints.MaxHeight)
            : BoxConstraints.TightFor(width: constraints.MaxWidth);
        double mainAxisExtent = 0.0;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            child.Layout(innerConstraints, parentUsesSize: true);
            if (!AxisDirectionIsReversed)
            {
                ((ListBodyParentData)child.parentData!).offset = At(mainAxisExtent);
            }

            mainAxisExtent += Extent(child);
        }

        if (AxisDirectionIsReversed)
        {
            double position = 0.0;
            for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
            {
                position += Extent(child);
                ((ListBodyParentData)child.parentData!).offset = At(mainAxisExtent - position);
            }
        }

        Size = constraints.Constrain(horizontal
            ? new Size(mainAxisExtent, constraints.MaxHeight)
            : new Size(constraints.MaxWidth, mainAxisExtent));
        DebugAssertions.Assert(Size.IsFinite);
        return;

        double Extent(RenderBox child) => horizontal ? child.Size.Width : child.Size.Height;

        Offset At(double position) => horizontal ? new Offset(position, 0.0) : new Offset(0.0, position);
    }

    private bool AxisDirectionIsReversed => AxisDirection is AxisDirection.Left or AxisDirection.Up;

    protected override double? ComputeDistanceToActualBaseline(TextBaseline baseline) =>
        _container.DefaultComputeDistanceToFirstActualBaseline(baseline);

    public override void Paint(PaintingContext ctx, Offset offset) => _container.DefaultPaint(ctx, offset);

    protected override bool HitTestChildren(BoxHitTestResult result, Offset position) =>
        _container.DefaultHitTestChildren(result, position);

    public void DefaultPaint(PaintingContext ctx, Offset offset) => _container.DefaultPaint(ctx, offset);

    public bool DefaultHitTestChildren(BoxHitTestResult result, Offset position) =>
        _container.DefaultHitTestChildren(result, position);

    public override void VisitChildren(Action<RenderObject> visitor)
    {
        for (var child = FirstChild; child is not null; child = ChildAfter(child)) visitor(child);
    }

    public override void VisitChildrenForSemantics(Action<RenderObject> visitor)
    {
        for (var child = FirstChild; child is not null; child = ChildAfter(child))
        {
            visitor(child);
        }
    }

    public void Insert(RenderBox child, RenderBox? after = null) => _container.Insert(child, after);

    public void Move(RenderBox child, RenderBox? after = null) => _container.Move(child, after);

    public void Remove(RenderBox child) => _container.Remove(child);

    bool IRenderObjectContainer.DebugValidateChild(RenderObject child) =>
        DebugValidateChildType<RenderBox>(this, child);

    void IRenderObjectContainer.Insert(RenderObject child, RenderObject? after) =>
        Insert((RenderBox)child, after as RenderBox);

    void IRenderObjectContainer.Move(RenderObject child, RenderObject? after) =>
        Move((RenderBox)child, after as RenderBox);

    void IRenderObjectContainer.Remove(RenderObject child) => Remove((RenderBox)child);

    private double SumIntrinsic(Func<RenderBox, double, double> measure, double extent)
    {
        double result = 0.0;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            result += measure(child, extent);
        }

        return result;
    }

    private double MaxIntrinsic(Func<RenderBox, double, double> measure, double extent)
    {
        double result = 0.0;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            result = Math.Max(result, measure(child, extent));
        }

        return result;
    }

    /// <inheritdoc />
    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new EnumProperty<AxisDirection>("axisDirection", AxisDirection));
    }

    /// <inheritdoc />
    public override List<DiagnosticsNode> DebugDescribeChildren() => _container.DebugDescribeChildren();
}
