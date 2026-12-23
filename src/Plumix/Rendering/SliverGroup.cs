using Plumix.Foundation;

// Dart parity sources:
// flutter/packages/flutter/lib/src/rendering/sliver_group.dart
// flutter/packages/flutter/lib/src/rendering/proxy_sliver.dart

namespace Plumix.Rendering;

public class RenderSliverConstrainedCrossAxis : RenderProxySliver
{
    private double _maxExtent;

    public RenderSliverConstrainedCrossAxis(double maxExtent, RenderSliver? sliver = null) : base(sliver)
    {
        if (maxExtent < 0.0 || double.IsNaN(maxExtent))
        {
            throw new ArgumentOutOfRangeException(nameof(maxExtent), "maxExtent must be nonnegative.");
        }

        _maxExtent = maxExtent;
    }

    public double MaxExtent
    {
        get => _maxExtent;
        set
        {
            if (value < 0.0 || double.IsNaN(value))
            {
                throw new ArgumentOutOfRangeException(nameof(value), "maxExtent must be nonnegative.");
            }

            if (_maxExtent == value)
            {
                return;
            }

            _maxExtent = value;
            MarkNeedsLayout();
        }
    }

    protected override void PerformLayout()
    {
        SliverConstraints constraints = Constraints;
        if (Child == null)
        {
            throw new InvalidOperationException("RenderSliverConstrainedCrossAxis requires a child sliver.");
        }

        double crossAxisExtent = Math.Min(MaxExtent, constraints.CrossAxisExtent);
        Child.Layout(constraints with { CrossAxisExtent = crossAxisExtent }, parentUsesSize: true);
        ((SliverPhysicalParentData)Child.parentData!).PaintOffset = default;
        Geometry = Child.Geometry!.CopyWith(crossAxisExtent: crossAxisExtent);
    }
}

public class RenderSliverCrossAxisGroup : RenderSliver,
    IContainerRenderObjectMixin<RenderSliver, SliverPhysicalContainerParentData>, IRenderObjectContainer
{
    private readonly ContainerRenderObjectMixin<RenderSliver, SliverPhysicalContainerParentData> _container;

    public RenderSliverCrossAxisGroup()
    {
        _container = new ContainerRenderObjectMixin<RenderSliver, SliverPhysicalContainerParentData>(this);
    }

    public int ChildCount => _container.ChildCount;

    public RenderSliver? FirstChild => _container.FirstChild;

    public RenderSliver? LastChild => _container.LastChild;

    public void Insert(RenderSliver child, RenderSliver? after = null) => _container.Insert(child, after);

    public void Move(RenderSliver child, RenderSliver? after = null) => _container.Move(child, after);

    public void Remove(RenderSliver child) => _container.Remove(child);

    public void Add(RenderSliver child) => _container.Add(child);

    public void AddAll(List<RenderSliver>? children) => _container.AddAll(children);

    public void RemoveAll() => _container.RemoveAll();

    public RenderSliver? ChildAfter(RenderSliver child) => _container.ChildAfter(child);

    public RenderSliver? ChildBefore(RenderSliver child) => _container.ChildBefore(child);

    bool IRenderObjectContainer.DebugValidateChild(RenderObject child) =>
        DebugValidateChildType<RenderSliver>(this, child);

    void IRenderObjectContainer.Insert(RenderObject child, RenderObject? after) =>
        Insert((RenderSliver)child, (RenderSliver?)after);

    void IRenderObjectContainer.Move(RenderObject child, RenderObject? after) =>
        Move((RenderSliver)child, (RenderSliver?)after);

    void IRenderObjectContainer.Remove(RenderObject child) => Remove((RenderSliver)child);

    public override void SetupParentData(RenderObject child)
    {
        if (child.parentData is not SliverPhysicalContainerParentData)
        {
            child.parentData = new SliverPhysicalContainerParentData { CrossAxisFlex = 1 };
        }
    }

    public override void ApplyPaintTransform(RenderObject child, Plumix.UI.Matrix4 transform)
    {
        ((SliverPhysicalParentData)child.parentData!).ApplyPaintTransform(transform);
    }

    public override double ChildMainAxisPosition(RenderObject child)
    {
        return 0.0;
    }

    public override double ChildCrossAxisPosition(RenderObject child)
    {
        Offset paintOffset = ((SliverPhysicalParentData)child.parentData!).PaintOffset;
        return Constraints.Axis == Axis.Vertical ? paintOffset.Dx : paintOffset.Dy;
    }

    public override void VisitChildren(Action<RenderObject> visitor)
    {
        for (RenderSliver? child = FirstChild; child != null; child = ChildAfter(child))
        {
            visitor(child);
        }
    }

    protected override void PerformLayout()
    {
        SliverConstraints constraints = Constraints;
        double crossAxisExtent = constraints.CrossAxisExtent;
        if (!double.IsFinite(crossAxisExtent))
        {
            throw new InvalidOperationException("SliverCrossAxisGroup requires a finite cross-axis extent.");
        }

        int totalFlex = 0;
        double remainingExtent = crossAxisExtent;
        for (RenderSliver? child = FirstChild; child != null; child = ChildAfter(child))
        {
            var parentData = (SliverPhysicalParentData)child.parentData!;
            int flex = parentData.CrossAxisFlex ?? 0;
            if (flex == 0)
            {
                EnsureExtentAvailable(remainingExtent);
                child.Layout(constraints with { CrossAxisExtent = remainingExtent }, parentUsesSize: true);
                double childCrossAxisExtent = child.Geometry!.CrossAxisExtent
                    ?? throw new InvalidOperationException(
                        "A non-flex SliverCrossAxisGroup child must provide CrossAxisExtent geometry.");
                remainingExtent = Math.Max(0.0, remainingExtent - childCrossAxisExtent);
            }
            else
            {
                totalFlex += flex;
            }
        }

        double extentPerFlexValue = totalFlex == 0 ? 0.0 : remainingExtent / totalFlex;
        Geometry = SliverGeometry.Zero;
        for (RenderSliver? child = FirstChild; child != null; child = ChildAfter(child))
        {
            var parentData = (SliverPhysicalParentData)child.parentData!;
            int flex = parentData.CrossAxisFlex ?? 0;
            if (flex != 0)
            {
                double childExtent = extentPerFlexValue * flex;
                EnsureExtentAvailable(childExtent);
                child.Layout(constraints with { CrossAxisExtent = childExtent }, parentUsesSize: true);
            }

            if (Geometry!.ScrollExtent < child.Geometry!.ScrollExtent)
            {
                Geometry = child.Geometry;
            }
        }

        double crossAxisOffset = 0.0;
        for (RenderSliver? child = FirstChild; child != null; child = ChildAfter(child))
        {
            var parentData = (SliverPhysicalParentData)child.parentData!;
            SliverGeometry childGeometry = child.Geometry!;
            double remainingScrollExtent = Geometry!.ScrollExtent - constraints.ScrollOffset;
            double paintCorrection = childGeometry.PaintExtent > remainingScrollExtent
                ? childGeometry.PaintExtent - remainingScrollExtent
                : 0.0;
            double childExtent = childGeometry.CrossAxisExtent
                ?? extentPerFlexValue * (parentData.CrossAxisFlex ?? 0);
            parentData.PaintOffset = constraints.Axis == Axis.Vertical
                ? new Offset(crossAxisOffset, -paintCorrection)
                : new Offset(-paintCorrection, crossAxisOffset);
            crossAxisOffset += childExtent;
        }
    }

    public override void Paint(PaintingContext context, Offset offset)
    {
        for (RenderSliver? child = FirstChild; child != null; child = ChildAfter(child))
        {
            if (!child.Geometry!.Visible)
            {
                continue;
            }

            var parentData = (SliverPhysicalParentData)child.parentData!;
            context.PaintChild(child, offset + parentData.PaintOffset);
        }
    }

    protected override bool HitTestChildren(
        SliverHitTestResult result,
        double mainAxisPosition,
        double crossAxisPosition)
    {
        RenderSliver? child = LastChild;
        while (child != null)
        {
            Offset paintOffset = ((SliverPhysicalParentData)child.parentData!).PaintOffset;
            bool isHit = result.AddWithAxisOffset(
                mainAxisPosition: mainAxisPosition,
                crossAxisPosition: crossAxisPosition,
                paintOffset: paintOffset,
                mainAxisOffset: ChildMainAxisPosition(child),
                crossAxisOffset: ChildCrossAxisPosition(child),
                hitTest: child.HitTest);
            if (isHit)
            {
                return true;
            }

            child = ChildBefore(child);
        }

        return false;
    }

    public override void VisitChildrenForSemantics(Action<RenderObject> visitor)
    {
        for (RenderSliver? child = FirstChild; child != null; child = ChildAfter(child))
        {
            visitor(child);
        }
    }

    private static void EnsureExtentAvailable(double extent)
    {
        if (Constants.KDebugMode && extent <= 0.0)
        {
            throw new FlutterError(
            [
                new ErrorSummary("SliverCrossAxisGroup ran out of extent before child could be laid out."),
                new ErrorDescription(
                    "SliverCrossAxisGroup lays out any slivers with a constrained cross "
                    + "axis before laying out those which expand. In this case, cross axis "
                    + "extent was used up before the next sliver could be laid out."),
                new ErrorHint(
                    "Make sure that the total amount of extent allocated by constrained "
                    + "child slivers does not exceed the cross axis extent that is available "
                    + "for the SliverCrossAxisGroup."),
            ]);
        }
    }

    /// <inheritdoc />
    public override List<DiagnosticsNode> DebugDescribeChildren() => _container.DebugDescribeChildren();
}

public class RenderSliverMainAxisGroup : RenderSliver,
    IContainerRenderObjectMixin<RenderSliver, SliverPhysicalContainerParentData>, IRenderObjectContainer
{
    private readonly ContainerRenderObjectMixin<RenderSliver, SliverPhysicalContainerParentData> _container;

    public RenderSliverMainAxisGroup()
    {
        _container = new ContainerRenderObjectMixin<RenderSliver, SliverPhysicalContainerParentData>(this);
    }

    public int ChildCount => _container.ChildCount;

    public RenderSliver? FirstChild => _container.FirstChild;

    public RenderSliver? LastChild => _container.LastChild;

    public void Insert(RenderSliver child, RenderSliver? after = null) => _container.Insert(child, after);

    public void Move(RenderSliver child, RenderSliver? after = null) => _container.Move(child, after);

    public void Remove(RenderSliver child) => _container.Remove(child);

    public void Add(RenderSliver child) => _container.Add(child);

    public void AddAll(List<RenderSliver>? children) => _container.AddAll(children);

    public void RemoveAll() => _container.RemoveAll();

    public RenderSliver? ChildAfter(RenderSliver child) => _container.ChildAfter(child);

    public RenderSliver? ChildBefore(RenderSliver child) => _container.ChildBefore(child);

    bool IRenderObjectContainer.DebugValidateChild(RenderObject child) =>
        DebugValidateChildType<RenderSliver>(this, child);

    void IRenderObjectContainer.Insert(RenderObject child, RenderObject? after) =>
        Insert((RenderSliver)child, (RenderSliver?)after);

    void IRenderObjectContainer.Move(RenderObject child, RenderObject? after) =>
        Move((RenderSliver)child, (RenderSliver?)after);

    void IRenderObjectContainer.Remove(RenderObject child) => Remove((RenderSliver)child);

    public override void SetupParentData(RenderObject child)
    {
        if (child.parentData is not SliverPhysicalContainerParentData)
        {
            child.parentData = new SliverPhysicalContainerParentData();
        }
    }

    public override void ApplyPaintTransform(RenderObject child, Plumix.UI.Matrix4 transform)
    {
        ((SliverPhysicalParentData)child.parentData!).ApplyPaintTransform(transform);
    }

    public override void VisitChildren(Action<RenderObject> visitor)
    {
        for (RenderSliver? child = FirstChild; child != null; child = ChildAfter(child))
        {
            visitor(child);
        }
    }

    protected override void PerformLayout()
    {
        SliverConstraints constraints = Constraints;
        double scrollOffset = 0.0;
        double layoutOffset = 0.0;
        double maxPaintExtent = 0.0;
        double paintOffset = constraints.Overlap;
        double maxScrollObstructionExtent = 0.0;
        double cacheOrigin = constraints.CacheOrigin;
        double remainingCacheExtent = constraints.RemainingCacheExtent;

        RenderSliver? leadingChild = constraints.GrowthDirection == GrowthDirection.Forward
            ? FirstChild
            : LastChild;
        Func<RenderSliver, RenderSliver?> advance = constraints.GrowthDirection == GrowthDirection.Forward
            ? ChildAfter
            : ChildBefore;

        for (RenderSliver? child = leadingChild; child != null; child = advance(child))
        {
            double beforeOffsetPaintExtent = CalculatePaintOffset(constraints, from: 0.0, to: scrollOffset);
            double childScrollOffset = Math.Max(0.0, constraints.ScrollOffset - scrollOffset);
            double correctedCacheOrigin = Math.Max(cacheOrigin, -childScrollOffset);
            double cacheExtentCorrection = cacheOrigin - correctedCacheOrigin;
            child.Layout(constraints with
            {
                ScrollOffset = childScrollOffset,
                CacheOrigin = correctedCacheOrigin,
                Overlap = Math.Max(0.0, FixPrecisionError(paintOffset - beforeOffsetPaintExtent)),
                RemainingPaintExtent = FixPrecisionError(
                    constraints.RemainingPaintExtent - beforeOffsetPaintExtent),
                RemainingCacheExtent = Math.Max(
                    0.0,
                    FixPrecisionError(remainingCacheExtent + cacheExtentCorrection)),
                PrecedingScrollExtent = scrollOffset + constraints.PrecedingScrollExtent,
            }, parentUsesSize: true);

            SliverGeometry childGeometry = child.Geometry!;
            if (childGeometry.ScrollOffsetCorrection is double correction)
            {
                Geometry = new SliverGeometry(ScrollOffsetCorrection: correction);
                return;
            }

            double childPaintOffset = layoutOffset + childGeometry.PaintOrigin;
            var parentData = (SliverPhysicalParentData)child.parentData!;
            parentData.PaintOffset = constraints.Axis == Axis.Vertical
                ? new Offset(0.0, childPaintOffset)
                : new Offset(childPaintOffset, 0.0);
            scrollOffset += childGeometry.ScrollExtent;
            layoutOffset += childGeometry.LayoutExtent;
            maxPaintExtent += childGeometry.MaxPaintExtent;
            maxScrollObstructionExtent += childGeometry.MaxScrollObstructionExtent;
            paintOffset = Math.Max(childPaintOffset + childGeometry.PaintExtent, paintOffset);
            if (childGeometry.CacheExtent != 0.0)
            {
                remainingCacheExtent = FixPrecisionError(
                    remainingCacheExtent - childGeometry.CacheExtent - cacheExtentCorrection);
                cacheOrigin = Math.Min(correctedCacheOrigin + childGeometry.CacheExtent, 0.0);
            }

            if (Constants.KDebugMode && advance(child) != null && double.IsPositiveInfinity(maxPaintExtent))
            {
                throw new FlutterError(
                    "Unreachable sliver found, you may have a sliver following a sliver with an infinite extent. ");
            }
        }

        double remainingExtent = Math.Max(0.0, scrollOffset - constraints.ScrollOffset);
        if (paintOffset > remainingExtent)
        {
            bool pinnedChildrenOverflow =
                maxScrollObstructionExtent > remainingExtent - constraints.Overlap;
            double paintCorrection = paintOffset - remainingExtent;
            paintOffset = remainingExtent;
            for (RenderSliver? child = FirstChild; child != null; child = ChildAfter(child))
            {
                SliverGeometry childGeometry = child.Geometry!;
                var parentData = (SliverPhysicalParentData)child.parentData!;
                double childMainAxisPaintOffset = constraints.Axis == Axis.Vertical
                    ? parentData.PaintOffset.Dy
                    : parentData.PaintOffset.Dx;
                double childPaintEnd = childMainAxisPaintOffset + childGeometry.PaintExtent;
                bool childIsPinned = childGeometry.MaxScrollObstructionExtent > 0.0;
                if (childPaintEnd > remainingExtent || pinnedChildrenOverflow && childIsPinned)
                {
                    parentData.PaintOffset = constraints.Axis == Axis.Vertical
                        ? new Offset(0.0, parentData.PaintOffset.Dy - paintCorrection)
                        : new Offset(parentData.PaintOffset.Dx - paintCorrection, 0.0);
                }
            }
        }

        double cacheExtent = CalculateCacheOffset(
            constraints,
            from: Math.Min(constraints.ScrollOffset, 0.0),
            to: scrollOffset);
        double paintExtent = Math.Clamp(paintOffset, 0.0, constraints.RemainingPaintExtent);
        Geometry = new SliverGeometry(
            ScrollExtent: scrollOffset,
            PaintExtent: paintExtent,
            LayoutExtent: paintExtent,
            CacheExtent: cacheExtent,
            MaxPaintExtent: maxPaintExtent,
            HasVisualOverflow: scrollOffset > constraints.RemainingPaintExtent
                || constraints.ScrollOffset > 0.0);

        for (RenderSliver? child = leadingChild; child != null; child = advance(child))
        {
            var parentData = (SliverPhysicalParentData)child.parentData!;
            AxisDirection effectiveDirection = ApplyGrowthDirectionToAxisDirection(
                constraints.AxisDirection,
                constraints.GrowthDirection);
            parentData.PaintOffset = effectiveDirection switch
            {
                AxisDirection.Up => new Offset(
                    0.0,
                    paintExtent - parentData.PaintOffset.Dy - child.Geometry!.PaintExtent),
                AxisDirection.Left => new Offset(
                    paintExtent - parentData.PaintOffset.Dx - child.Geometry!.PaintExtent,
                    0.0),
                _ => parentData.PaintOffset,
            };
        }
    }

    public override void Paint(PaintingContext context, Offset offset)
    {
        for (RenderSliver? child = LastChild; child != null; child = ChildBefore(child))
        {
            if (!child.Geometry!.Visible)
            {
                continue;
            }

            var parentData = (SliverPhysicalParentData)child.parentData!;
            context.PaintChild(child, offset + parentData.PaintOffset);
        }
    }

    protected override bool HitTestChildren(
        SliverHitTestResult result,
        double mainAxisPosition,
        double crossAxisPosition)
    {
        RenderSliver? child = FirstChild;
        while (child != null)
        {
            Offset paintOffset = ((SliverPhysicalParentData)child.parentData!).PaintOffset;
            bool isHit = result.AddWithAxisOffset(
                mainAxisPosition: mainAxisPosition,
                crossAxisPosition: crossAxisPosition,
                paintOffset: paintOffset,
                mainAxisOffset: ChildMainAxisPosition(child),
                crossAxisOffset: ChildCrossAxisPosition(child),
                hitTest: child.HitTest);
            if (isHit)
            {
                return true;
            }

            child = ChildAfter(child);
        }

        return false;
    }

    public override void VisitChildrenForSemantics(Action<RenderObject> visitor)
    {
        for (RenderSliver? child = FirstChild; child != null; child = ChildAfter(child))
        {
            if (!child.Geometry!.Visible && child.Geometry!.CacheExtent <= 0.0 && !child.EnsureSemantics)
            {
                continue;
            }

            visitor(child);
        }
    }

    public override double ChildMainAxisPosition(RenderObject child)
    {
        var sliver = (RenderSliver)child;
        Offset paintOffset = ((SliverPhysicalParentData)child.parentData!).PaintOffset;
        AxisDirection effectiveDirection = ApplyGrowthDirectionToAxisDirection(
            sliver.Constraints.AxisDirection,
            sliver.Constraints.GrowthDirection);
        return effectiveDirection switch
        {
            AxisDirection.Down => paintOffset.Dy,
            AxisDirection.Right => paintOffset.Dx,
            AxisDirection.Up => Geometry!.PaintExtent - sliver.Geometry!.PaintExtent - paintOffset.Dy,
            AxisDirection.Left => Geometry!.PaintExtent - sliver.Geometry!.PaintExtent - paintOffset.Dx,
            _ => paintOffset.Dy,
        };
    }

    public override double ChildCrossAxisPosition(RenderObject child)
    {
        return 0.0;
    }

    public override double? ChildScrollOffset(RenderObject renderChild)
    {
        var child = (RenderSliver)renderChild;
        if (!ReferenceEquals(child.Parent, this))
        {
            throw new ArgumentException("The child does not belong to this group.", nameof(renderChild));
        }

        double obstructionExtent = MaxScrollObstructionExtentBefore(child);
        double offset = 0.0;
        if (Constraints.GrowthDirection == GrowthDirection.Forward)
        {
            for (RenderSliver? current = ChildBefore(child); current != null; current = ChildBefore(current))
            {
                offset += current.Geometry!.ScrollExtent;
            }
        }
        else
        {
            for (RenderSliver? current = ChildAfter(child); current != null; current = ChildAfter(current))
            {
                offset -= current.Geometry!.ScrollExtent;
            }
        }

        return offset - obstructionExtent;
    }

    private double MaxScrollObstructionExtentBefore(RenderSliver child)
    {
        double pinnedExtent = 0.0;
        if (child.Constraints.GrowthDirection == GrowthDirection.Forward)
        {
            for (RenderSliver? current = FirstChild;
                 current != null && !ReferenceEquals(current, child);
                 current = ChildAfter(current))
            {
                pinnedExtent += current.Geometry!.MaxScrollObstructionExtent;
            }
        }
        else
        {
            for (RenderSliver? current = LastChild;
                 current != null && !ReferenceEquals(current, child);
                 current = ChildBefore(current))
            {
                pinnedExtent += current.Geometry!.MaxScrollObstructionExtent;
            }
        }

        return pinnedExtent;
    }

    private static AxisDirection ApplyGrowthDirectionToAxisDirection(
        AxisDirection axisDirection,
        GrowthDirection growthDirection)
    {
        if (growthDirection == GrowthDirection.Forward)
        {
            return axisDirection;
        }

        return axisDirection switch
        {
            AxisDirection.Up => AxisDirection.Down,
            AxisDirection.Right => AxisDirection.Left,
            AxisDirection.Down => AxisDirection.Up,
            AxisDirection.Left => AxisDirection.Right,
            _ => axisDirection,
        };
    }

    private static double FixPrecisionError(double number)
    {
        return Math.Abs(number) < Constants.PrecisionErrorTolerance ? 0.0 : number;
    }

    /// <inheritdoc />
    public override List<DiagnosticsNode> DebugDescribeChildren() => _container.DebugDescribeChildren();
}
