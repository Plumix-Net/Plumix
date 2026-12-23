using Plumix.Foundation;

namespace Plumix.Rendering;

// Dart parity source: flutter/packages/flutter/lib/src/rendering/custom_layout.dart

public class MultiChildLayoutParentData : ContainerBoxParentData<RenderBox>
{
    public object? Id { get; set; }

    /// <inheritdoc />
    public override string ToString() => $"{base.ToString()}; id={Id ?? "null"}";
}

/// <summary>Controls the size, constraints, and positions of a custom multi-child layout.</summary>
public abstract class MultiChildLayoutDelegate
{
    // Holds the id of each child during performLayout, so the delegate can address the children by id.
    private Dictionary<object, RenderBox>? _idToChild;
    private HashSet<RenderBox>? _debugChildrenNeedingLayout;

    protected MultiChildLayoutDelegate(IListenable? relayout = null)
    {
        Relayout = relayout;
    }

    internal IListenable? Relayout { get; }

    /// <summary>True if a non-null child was provided for the given id.</summary>
    public bool HasChild(object childId) => _idToChild!.ContainsKey(childId);

    /// <summary>Asks the child with the given id to update its layout within the given constraints.</summary>
    public Size LayoutChild(object childId, BoxConstraints constraints)
    {
        RenderBox? child = _idToChild!.GetValueOrDefault(childId);
        if (Constants.KDebugMode)
        {
            if (child is null)
            {
                throw new FlutterError(
                    $"The {this} custom multichild layout delegate tried to lay out a non-existent child.\n"
                    + $"There is no child with the id \"{childId}\".");
            }

            if (!_debugChildrenNeedingLayout!.Remove(child))
            {
                throw new FlutterError(
                    $"The {this} custom multichild layout delegate tried to lay out the child with id "
                    + $"\"{childId}\" more than once.\n"
                    + "Each child must be laid out exactly once.");
            }

            try
            {
                DebugAssertions.Assert(constraints.DebugAssertIsValid(isAppliedConstraint: true));
            }
            catch (AssertionError exception)
            {
                throw new FlutterError(
                [
                    new ErrorSummary(
                        $"The {this} custom multichild layout delegate provided invalid box constraints for "
                        + $"the child with id \"{childId}\"."),
                    new DiagnosticsProperty<AssertionError>("Exception", exception, showName: false),
                    new ErrorDescription(
                        "The minimum width and height must be greater than or equal to zero.\n"
                        + "The maximum width must be greater than or equal to the minimum width.\n"
                        + "The maximum height must be greater than or equal to the minimum height."),
                ]);
            }
        }

        child!.Layout(constraints, parentUsesSize: true);
        return child.Size;
    }

    /// <summary>Specifies the child's origin relative to this origin.</summary>
    public void PositionChild(object childId, Offset offset)
    {
        RenderBox? child = _idToChild!.GetValueOrDefault(childId);
        if (Constants.KDebugMode && child is null)
        {
            throw new FlutterError(
                $"The {this} custom multichild layout delegate tried to position out a non-existent child:\n"
                + $"There is no child with the id \"{childId}\".");
        }

        ((MultiChildLayoutParentData)child!.parentData!).offset = offset;
    }

    private static DiagnosticsNode DebugDescribeChild(RenderBox child) =>
        new DiagnosticsProperty<RenderBox>($"{((MultiChildLayoutParentData)child.parentData!).Id}", child);

    /// <summary>Dart's <c>_callPerformLayout</c>.</summary>
    internal void CallPerformLayout(Size size, RenderBox? firstChild)
    {
        // A particular layout delegate could be called reentrantly, e.g. if it used
        // by both a parent and a child. So, we must restore the _idToChild map when
        // we return.
        Dictionary<object, RenderBox>? previousIdToChild = _idToChild;
        HashSet<RenderBox>? debugPreviousChildrenNeedingLayout = _debugChildrenNeedingLayout;
        _debugChildrenNeedingLayout = Constants.KDebugMode ? [] : null;

        try
        {
            _idToChild = [];
            RenderBox? child = firstChild;
            while (child is not null)
            {
                var childParentData = (MultiChildLayoutParentData)child.parentData!;
                if (Constants.KDebugMode && childParentData.Id is null)
                {
                    throw new FlutterError(
                    [
                        new ErrorSummary(
                            "Every child of a RenderCustomMultiChildLayoutBox must have an ID in its parent data."),
                        child.DescribeForError("The following child has no ID"),
                    ]);
                }

                _idToChild[childParentData.Id!] = child;
                _debugChildrenNeedingLayout?.Add(child);
                child = childParentData.nextSibling;
            }

            PerformLayout(size);
            if (_debugChildrenNeedingLayout is { Count: > 0 } forgotten)
            {
                throw new FlutterError(
                [
                    new ErrorSummary("Each child must be laid out exactly once."),
                    new DiagnosticsBlock(
                        name: $"The {this} custom multichild layout delegate forgot "
                              + "to lay out the following "
                              + (forgotten.Count > 1 ? "children" : "child"),
                        properties: forgotten.Select(DebugDescribeChild).ToList()),
                ]);
            }
        }
        finally
        {
            _idToChild = previousIdToChild;
            _debugChildrenNeedingLayout = debugPreviousChildrenNeedingLayout;
        }
    }

    /// <summary>Override this method to return the size of this object given the incoming constraints.</summary>
    public virtual Size GetSize(BoxConstraints constraints) => constraints.Biggest;

    /// <summary>
    /// Override this method to lay out and position all children given this widget's size, with
    /// <see cref="LayoutChild"/> and <see cref="PositionChild"/>.
    /// </summary>
    public abstract void PerformLayout(Size size);

    /// <summary>Override this method to return true when the children need to be laid out.</summary>
    public abstract bool ShouldRelayout(MultiChildLayoutDelegate oldDelegate);

    /// <inheritdoc />
    public override string ToString() => Diagnostics.ObjectRuntimeType(this, "MultiChildLayoutDelegate");
}

/// <summary>Defers the layout of multiple children to a <see cref="MultiChildLayoutDelegate"/>.</summary>
public class RenderCustomMultiChildLayoutBox : RenderBox,
    IRenderBoxContainerDefaultsMixin<RenderBox, MultiChildLayoutParentData>,
    IRenderObjectContainer
{
    private readonly RenderBoxContainerDefaultsMixin<RenderBox, MultiChildLayoutParentData> _container;
    private MultiChildLayoutDelegate _delegate;

    public RenderCustomMultiChildLayoutBox(
        MultiChildLayoutDelegate @delegate,
        List<RenderBox>? children = null)
    {
        _delegate = @delegate ?? throw new ArgumentNullException(nameof(@delegate));
        _container = new RenderBoxContainerDefaultsMixin<RenderBox, MultiChildLayoutParentData>(this);
        if (children is not null)
        {
            AddAll(children);
        }
    }

    public MultiChildLayoutDelegate Delegate
    {
        get => _delegate;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            if (ReferenceEquals(_delegate, value))
            {
                return;
            }

            MultiChildLayoutDelegate oldDelegate = _delegate;
            if (value.GetType() != oldDelegate.GetType() || value.ShouldRelayout(oldDelegate))
            {
                MarkNeedsLayout();
            }

            if (Attached)
            {
                oldDelegate.Relayout?.RemoveListener(MarkNeedsLayout);
                value.Relayout?.AddListener(MarkNeedsLayout);
            }

            _delegate = value;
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
        if (child.parentData is not MultiChildLayoutParentData)
        {
            child.parentData = new MultiChildLayoutParentData();
        }
    }

    protected override void OnAttach()
    {
        base.OnAttach();
        _delegate.Relayout?.AddListener(MarkNeedsLayout);
    }

    protected override void OnDetach()
    {
        _delegate.Relayout?.RemoveListener(MarkNeedsLayout);
        base.OnDetach();
    }

    protected override void PerformLayout()
    {
        Size = GetSize(Constraints);
        _delegate.CallPerformLayout(Size, FirstChild);
    }

    protected override double ComputeMinIntrinsicWidth(double height) => ComputeIntrinsicWidth(height);

    protected override double ComputeMaxIntrinsicWidth(double height) => ComputeIntrinsicWidth(height);

    protected override double ComputeMinIntrinsicHeight(double width) => ComputeIntrinsicHeight(width);

    protected override double ComputeMaxIntrinsicHeight(double width) => ComputeIntrinsicHeight(width);

    protected override Size ComputeDryLayout(BoxConstraints constraints) => GetSize(constraints);

    private Size GetSize(BoxConstraints constraints)
    {
        DebugAssertions.Assert(constraints.DebugAssertIsValid());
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

    public override void Paint(PaintingContext context, Offset offset)
    {
        DefaultPaint(context, offset);
    }

    protected override bool HitTestChildren(BoxHitTestResult result, Offset position)
    {
        return DefaultHitTestChildren(result, position);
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
            var parentData = (MultiChildLayoutParentData)child.parentData!;
            visitor(child);
        }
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

    /// <inheritdoc />
    public override List<DiagnosticsNode> DebugDescribeChildren() => _container.DebugDescribeChildren();
}
