using Plumix.Foundation;
using Plumix.UI;

// Dart parity source: flutter/packages/flutter/lib/src/rendering/flow.dart

namespace Plumix.Rendering;

/// <summary>Context exposed to <see cref="FlowDelegate.PaintChildren"/> during flow painting.</summary>
public abstract class FlowPaintingContext
{
    public abstract Size Size { get; }

    public abstract int ChildCount { get; }

    public abstract Size? GetChildSize(int index);

    public abstract void PaintChild(int index, Matrix4? transform = null, double opacity = 1.0);
}

/// <summary>Controls the size, child constraints, and paint transforms of a <see cref="RenderFlow"/>.</summary>
public abstract class FlowDelegate
{
    protected FlowDelegate(IListenable? repaint = null)
    {
        Repaint = repaint;
    }

    internal IListenable? Repaint { get; }

    public virtual Size GetSize(BoxConstraints constraints) => constraints.Biggest;

    public virtual BoxConstraints GetConstraintsForChild(int index, BoxConstraints constraints) => constraints;

    public abstract void PaintChildren(FlowPaintingContext context);

    public virtual bool ShouldRelayout(FlowDelegate oldDelegate) => false;

    public abstract bool ShouldRepaint(FlowDelegate oldDelegate);
}

public class FlowParentData : ContainerBoxParentData<RenderBox>
{
    internal Matrix4? Transform { get; set; }
}

/// <summary>Delegate-driven multi-child layout whose children are positioned during paint.</summary>
public class RenderFlow : RenderBox,
    IRenderBoxContainerDefaultsMixin<RenderBox, FlowParentData>,
    IRenderObjectContainer
{
    private readonly RenderBoxContainerDefaultsMixin<RenderBox, FlowParentData> _container;
    private readonly List<RenderBox> _randomAccessChildren = [];
    private readonly List<int> _lastPaintOrder = [];
    private FlowDelegate _delegate;
    private Clip _clipBehavior;
    private PaintingContext? _paintingContext;
    private Offset? _paintingOffset;

    public RenderFlow(
        FlowDelegate @delegate,
        List<RenderBox>? children = null,
        Clip clipBehavior = Clip.HardEdge)
    {
        _delegate = @delegate ?? throw new ArgumentNullException(nameof(@delegate));
        _clipBehavior = clipBehavior;
        _container = new RenderBoxContainerDefaultsMixin<RenderBox, FlowParentData>(this);
        if (children is not null)
        {
            AddAll(children);
        }
    }

    public FlowDelegate Delegate
    {
        get => _delegate;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            if (ReferenceEquals(_delegate, value))
            {
                return;
            }

            FlowDelegate oldDelegate = _delegate;
            _delegate = value;
            if (value.GetType() != oldDelegate.GetType() || value.ShouldRelayout(oldDelegate))
            {
                MarkNeedsLayout();
            }
            else if (value.ShouldRepaint(oldDelegate))
            {
                MarkNeedsPaint();
            }

            if (Attached)
            {
                oldDelegate.Repaint?.RemoveListener(MarkNeedsPaint);
                value.Repaint?.AddListener(MarkNeedsPaint);
            }
        }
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

    public override bool IsRepaintBoundary => true;

    public RenderBox? FirstChild => _container.FirstChild;
    public RenderBox? LastChild => _container.LastChild;
    public int ChildCount => _container.ChildCount;

    public void AddAll(List<RenderBox>? children) => _container.AddAll(children);

    public void RemoveAll() => _container.RemoveAll();
    public RenderBox? ChildBefore(RenderBox child) => _container.ChildBefore(child);
    public RenderBox? ChildAfter(RenderBox child) => _container.ChildAfter(child);
    public void Insert(RenderBox child, RenderBox? after = null) => _container.Insert(child, after);
    public void Move(RenderBox child, RenderBox? after = null) => _container.Move(child, after);
    public void Remove(RenderBox child) => _container.Remove(child);

    public override void SetupParentData(RenderObject child)
    {
        if (child.parentData is FlowParentData parentData)
        {
            parentData.Transform = null;
            return;
        }

        child.parentData = new FlowParentData();
    }

    protected override void OnAttach()
    {
        base.OnAttach();
        _delegate.Repaint?.AddListener(MarkNeedsPaint);
    }

    protected override void OnDetach()
    {
        _delegate.Repaint?.RemoveListener(MarkNeedsPaint);
        base.OnDetach();
    }

    protected override void PerformLayout()
    {
        Size = GetSize(Constraints);
        _randomAccessChildren.Clear();
        int index = 0;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            _randomAccessChildren.Add(child);
            BoxConstraints childConstraints = _delegate.GetConstraintsForChild(index, Constraints);
            if (!childConstraints.IsNormalized)
            {
                throw new InvalidOperationException("FlowDelegate returned non-normalized child constraints.");
            }

            child.Layout(childConstraints, parentUsesSize: true);
            var parentData = (FlowParentData)child.parentData!;
            parentData.offset = default;
            index += 1;
        }
    }

    protected override double ComputeMinIntrinsicWidth(double height) => ComputeIntrinsicWidth(height);

    protected override double ComputeMaxIntrinsicWidth(double height) => ComputeIntrinsicWidth(height);

    protected override double ComputeMinIntrinsicHeight(double width) => ComputeIntrinsicHeight(width);

    protected override double ComputeMaxIntrinsicHeight(double width) => ComputeIntrinsicHeight(width);

    protected override Size ComputeDryLayout(BoxConstraints constraints) => GetSize(constraints);

    private Size GetSize(BoxConstraints constraints)
    {
        return constraints.Constrain(_delegate.GetSize(constraints));
    }

    private double ComputeIntrinsicWidth(double height)
    {
        double width = GetSize(BoxConstraints.TightForFinite(height: height)).Width;
        return double.IsFinite(width) ? width : 0.0;
    }

    private double ComputeIntrinsicHeight(double width)
    {
        double height = GetSize(BoxConstraints.TightForFinite(width: width)).Height;
        return double.IsFinite(height) ? height : 0.0;
    }

    public Size? GetChildSize(int index)
    {
        return index < 0 || index >= _randomAccessChildren.Count
            ? null
            : _randomAccessChildren[index].Size;
    }

    public void PaintChild(int index, Matrix4? transform = null, double opacity = 1.0)
    {
        if (index < 0 || index >= _randomAccessChildren.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        if (!double.IsFinite(opacity) || opacity < 0.0 || opacity > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(opacity));
        }

        if (_paintingContext is null || !_paintingOffset.HasValue)
        {
            throw new InvalidOperationException("Flow children can only be painted from FlowDelegate.PaintChildren.");
        }

        RenderBox child = _randomAccessChildren[index];
        var parentData = (FlowParentData)child.parentData!;
        if (parentData.Transform is not null)
        {
            throw new InvalidOperationException("A FlowDelegate cannot paint the same child more than once.");
        }

        Matrix4 childTransform = transform ?? Matrix4.Identity();
        parentData.Transform = childTransform;
        _lastPaintOrder.Add(index);
        if (opacity == 0.0)
        {
            return;
        }

        void Painter(PaintingContext context, Offset painterOffset)
        {
            context.PaintChild(child, painterOffset);
        }

        Offset paintOffset = _paintingOffset.Value;
        if (opacity == 1.0)
        {
            _paintingContext.PushTransform(NeedsCompositing, paintOffset, childTransform, Painter);
            return;
        }

        int alpha = (int)Math.Round(Math.Clamp(opacity, 0.0, 1.0) * 255.0);
        _paintingContext.PushOpacity(
            paintOffset,
            alpha,
            (context, opacityOffset) =>
                context.PushTransform(NeedsCompositing, opacityOffset, childTransform, Painter));
    }

    public override void Paint(PaintingContext context, Offset offset)
    {
        void PaintWithDelegate(PaintingContext paintingContext, Offset paintingOffset)
        {
            _lastPaintOrder.Clear();
            _paintingContext = paintingContext;
            _paintingOffset = paintingOffset;
            foreach (RenderBox child in _randomAccessChildren)
            {
                ((FlowParentData)child.parentData!).Transform = null;
            }

            try
            {
                _delegate.PaintChildren(new RenderFlowPaintingContext(this));
            }
            finally
            {
                _paintingContext = null;
                _paintingOffset = null;
            }
        }

        if (ClipBehavior == Clip.None)
        {
            _clipRectLayer.Layer = null;
            PaintWithDelegate(context, offset);
            return;
        }

        _clipRectLayer.Layer = context.PushClipRect(
            NeedsCompositing,
            offset,
            (new Offset(0, 0) & Size),
            PaintWithDelegate,
            ClipBehavior,
            _clipRectLayer.Layer);
    }

    private readonly LayerHandle<ClipRectLayer> _clipRectLayer = new();

    /// <inheritdoc />
    public override void Dispose()
    {
        _clipRectLayer.Layer = null;
        base.Dispose();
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

    public override void ApplyPaintTransform(RenderObject child, Matrix4 transform)
    {
        if (((FlowParentData)child.parentData!).Transform is { } childTransform)
        {
            transform.Multiply(childTransform);
        }

        base.ApplyPaintTransform(child, transform);
    }

    protected override Rect? DescribeApproximatePaintClip(RenderObject? child)
    {
        return ClipBehavior == Clip.None ? null : (Offset.Zero & Size);
    }

    protected override bool HitTestChildren(BoxHitTestResult result, Offset position)
    {
        for (int orderIndex = _lastPaintOrder.Count - 1; orderIndex >= 0; orderIndex--)
        {
            int childIndex = _lastPaintOrder[orderIndex];
            if (childIndex >= _randomAccessChildren.Count)
            {
                continue;
            }

            RenderBox child = _randomAccessChildren[childIndex];
            Matrix4? transform = ((FlowParentData)child.parentData!).Transform;
            if (transform is null)
            {
                continue;
            }

            bool absorbed = result.AddWithPaintTransform(
                transform,
                position,
                (hitResult, hitPosition) => child.HitTest(hitResult, hitPosition));
            if (absorbed)
            {
                return true;
            }
        }

        return false;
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

    private sealed class RenderFlowPaintingContext(RenderFlow owner) : FlowPaintingContext
    {
        public override Size Size => owner.Size;

        public override int ChildCount => owner.ChildCount;

        public override Size? GetChildSize(int index) => owner.GetChildSize(index);

        public override void PaintChild(int index, Matrix4? transform = null, double opacity = 1.0)
        {
            owner.PaintChild(index, transform, opacity);
        }
    }

    /// <inheritdoc />
    public override List<DiagnosticsNode> DebugDescribeChildren() => _container.DebugDescribeChildren();
}
