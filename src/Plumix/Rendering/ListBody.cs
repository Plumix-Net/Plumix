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

    public RenderListBody(AxisDirection axisDirection = AxisDirection.Down)
    {
        _container = new RenderBoxContainerDefaultsMixin<RenderBox, ListBodyParentData>(this);
        _axisDirection = axisDirection;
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

    protected override void PerformLayout()
    {
        ValidateConstraints();
        double mainAxisExtent = 0.0;
        var child = FirstChild;

        if (MainAxis == Axis.Horizontal)
        {
            double crossAxisExtent = Constraints.HasBoundedHeight
                ? Constraints.MaxHeight
                : MeasureCrossAxis(horizontal: true);
            var childConstraints = BoxConstraints.TightFor(height: crossAxisExtent);
            while (child is not null)
            {
                child.Layout(childConstraints, parentUsesSize: true);
                ((ListBodyParentData)child.parentData!).offset = new Offset(mainAxisExtent, 0);
                mainAxisExtent += child.Size.Width;
                child = ChildAfter(child);
            }

            Size = Constraints.Constrain(new Size(mainAxisExtent, crossAxisExtent));
            if (AxisDirection == AxisDirection.Left) ReverseOffsets(horizontal: true, mainAxisExtent);
            return;
        }

        double verticalCrossAxisExtent = Constraints.HasBoundedWidth
            ? Constraints.MaxWidth
            : MeasureCrossAxis(horizontal: false);
        var verticalChildConstraints = BoxConstraints.TightFor(width: verticalCrossAxisExtent);
        while (child is not null)
        {
            child.Layout(verticalChildConstraints, parentUsesSize: true);
            ((ListBodyParentData)child.parentData!).offset = new Offset(0, mainAxisExtent);
            mainAxisExtent += child.Size.Height;
            child = ChildAfter(child);
        }

        Size = Constraints.Constrain(new Size(verticalCrossAxisExtent, mainAxisExtent));
        if (AxisDirection == AxisDirection.Up) ReverseOffsets(horizontal: false, mainAxisExtent);
    }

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

    private void ValidateConstraints()
    {
        bool boundedMainAxis = MainAxis == Axis.Horizontal
            ? Constraints.HasBoundedWidth
            : Constraints.HasBoundedHeight;
        if (boundedMainAxis)
        {
            throw new InvalidOperationException("RenderListBody must have unlimited space along its main axis.");
        }

    }

    private double MeasureCrossAxis(bool horizontal)
    {
        double extent = 0.0;
        BoxConstraints probe = BoxConstraints.Unbounded;
        for (var child = FirstChild; child is not null; child = ChildAfter(child))
        {
            child.Layout(probe, parentUsesSize: true);
            extent = Math.Max(extent, horizontal ? child.Size.Height : child.Size.Width);
        }

        return extent;
    }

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

    private void ReverseOffsets(bool horizontal, double mainAxisExtent)
    {
        for (var child = FirstChild; child is not null; child = ChildAfter(child))
        {
            var parentData = (ListBodyParentData)child.parentData!;
            parentData.offset = horizontal
                ? new Offset(mainAxisExtent - parentData.offset.Dx - child.Size.Width, 0)
                : new Offset(0, mainAxisExtent - parentData.offset.Dy - child.Size.Height);
        }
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
