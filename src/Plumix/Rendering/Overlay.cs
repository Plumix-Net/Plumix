using System.Diagnostics;
using Plumix.UI;
using Plumix.Foundation;
using Plumix.Widgets;

namespace Plumix.Rendering;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/overlay.dart (_RenderTheater)

internal sealed class OverlayTheaterParentData : StackParentData
{
    /// <summary>
    /// The entry this child was built for, or <see langword="null"/> for a child adopted from an
    /// <c>OverlayPortal</c>, which is how the theater tells the two apart.
    /// </summary>
    /// <remarks>Flutter's <c>_TheaterParentData.overlayEntry</c>, renamed because C# forbids a member
    /// whose name matches its own type.</remarks>
    public OverlayEntry? Entry { get; set; }

    /// <remarks>Flutter's <c>_TheaterParentData.paintOrderIterator</c>.</remarks>
    internal IEnumerable<RenderDeferredLayoutBox> PaintOrderChildren =>
        Entry?.WidgetState?.PaintOrderChildren ?? [];

    /// <remarks>Flutter's <c>_TheaterParentData.hitTestOrderIterator</c>.</remarks>
    internal IEnumerable<RenderDeferredLayoutBox> HitTestOrderChildren =>
        Entry?.WidgetState?.HitTestOrderChildren ?? [];

    /// <remarks>Flutter's <c>_TheaterParentData.visitOverlayPortalChildrenOnOverlayEntry</c>.</remarks>
    internal void VisitOverlayPortalChildrenOnOverlayEntry(Action<RenderObject> visitor)
    {
        foreach (RenderDeferredLayoutBox child in PaintOrderChildren)
        {
            visitor(child);
        }
    }
}

internal sealed class RenderOverlayTheater : RenderBox,
    IRenderBoxContainerDefaultsMixin<RenderBox, OverlayTheaterParentData>,
    IRenderObjectContainer
{
    private readonly RenderBoxContainerDefaultsMixin<RenderBox, OverlayTheaterParentData> _container;
    private Alignment? _alignmentCache;
    private TextDirection _textDirection;
    private int _skipCount;
    private Clip _clipBehavior;
    private bool _alwaysSizeToContent;
    private bool _layingOutSizeDeterminingChild;

    /// <summary>
    /// Adding or removing a deferred child does not affect the layout of the other children or of the
    /// overlay itself, so <see cref="MarkNeedsLayout"/> is suppressed while one is in flight.
    /// </summary>
    /// <remarks>
    /// Flutter's <c>_RenderTheater._outstandingDeferredChildUpdateCalls</c>. It is a counter rather
    /// than a flag because <c>attach</c>/<c>detach</c> can nest inside a theater tree walk.
    /// </remarks>
    private int _outstandingDeferredChildUpdateCalls;

    public RenderOverlayTheater(
        TextDirection textDirection,
        int skipCount,
        Clip clipBehavior,
        bool alwaysSizeToContent)
    {
        DebugAssertions.Assert(skipCount >= 0);
        _container = new RenderBoxContainerDefaultsMixin<RenderBox, OverlayTheaterParentData>(this);
        _textDirection = textDirection;
        _skipCount = skipCount;
        _clipBehavior = clipBehavior;
        _alwaysSizeToContent = alwaysSizeToContent;
    }

    /// <remarks>Flutter's <c>_RenderTheater._resolvedAlignment</c>.</remarks>
    internal Alignment ResolvedAlignment =>
        _alignmentCache ??= AlignmentDirectional.TopStart.Resolve(TextDirection);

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
            _alignmentCache = null;
            MarkNeedsLayout();
        }
    }

    /// <summary>How many of the leading children are offstage - hidden behind an opaque entry but
    /// kept alive by <c>OverlayEntry.MaintainState</c>.</summary>
    /// <remarks>Flutter's <c>_RenderTheater.skipCount</c>.</remarks>
    public int SkipCount
    {
        get => _skipCount;
        set
        {
            if (_skipCount == value)
            {
                return;
            }

            _skipCount = value;
            MarkNeedsLayout();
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

    public bool AlwaysSizeToContent
    {
        get => _alwaysSizeToContent;
        set
        {
            if (_alwaysSizeToContent == value)
            {
                return;
            }

            _alwaysSizeToContent = value;
            MarkNeedsLayout();
        }
    }

    public int ChildCount => _container.ChildCount;

    public RenderBox? FirstChild => _container.FirstChild;

    public RenderBox? LastChild => _container.LastChild;

    public override void SetupParentData(RenderObject child)
    {
        if (child.parentData is not OverlayTheaterParentData)
        {
            child.parentData = new OverlayTheaterParentData();
        }
    }

    protected override double ComputeMinIntrinsicWidth(double height) =>
        RenderStack.GetIntrinsicDimension(FirstOnstageChild, child => child.GetMinIntrinsicWidth(height));

    protected override double ComputeMaxIntrinsicWidth(double height) =>
        RenderStack.GetIntrinsicDimension(FirstOnstageChild, child => child.GetMaxIntrinsicWidth(height));

    protected override double ComputeMinIntrinsicHeight(double width) =>
        RenderStack.GetIntrinsicDimension(FirstOnstageChild, child => child.GetMinIntrinsicHeight(width));

    protected override double ComputeMaxIntrinsicHeight(double width) =>
        RenderStack.GetIntrinsicDimension(FirstOnstageChild, child => child.GetMaxIntrinsicHeight(width));

    protected override Size ComputeDryLayout(BoxConstraints constraints) =>
        !AlwaysSizeToContent && constraints.Biggest.IsFinite
            ? constraints.Biggest
            : FindSizeDeterminingChild(constraints).GetDryLayout(constraints);

    protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline)
    {
        Size size = ComputeDryLayout(constraints);
        BoxConstraints dryChildConstraints = BoxConstraints.Tight(size);
        BaselineOffset baselineOffset = BaselineOffset.NoBaseline;
        foreach (RenderBox child in ChildrenInPaintOrder())
        {
            baselineOffset = baselineOffset.MinOf(new BaselineOffset(RenderStack.BaselineForChild(
                child,
                dryChildConstraints,
                size,
                ResolvedAlignment,
                baseline)));
        }

        return baselineOffset.Offset;
    }

    /// <remarks>Flutter's <c>_RenderTheaterMixin.computeDistanceToActualBaseline</c>.</remarks>
    protected override double? ComputeDistanceToActualBaseline(TextBaseline baseline)
    {
        BaselineOffset baselineOffset = BaselineOffset.NoBaseline;
        foreach (RenderBox child in ChildrenInPaintOrder())
        {
            baselineOffset = baselineOffset.MinOf(
                new BaselineOffset(child.GetDistanceToActualBaseline(baseline))
                + ((StackParentData)child.parentData!).offset.Dy);
        }

        return baselineOffset.Offset;
    }

    /// <remarks>Flutter's <c>_RenderTheater.performLayout</c>.</remarks>
    protected override void PerformLayout()
    {
        BoxConstraints constraints = Constraints;
        RenderBox? sizeDeterminingChild = null;
        if (!AlwaysSizeToContent && constraints.Biggest.IsFinite)
        {
            Size = constraints.Biggest;
        }
        else
        {
            sizeDeterminingChild = FindSizeDeterminingChild(constraints);
            _layingOutSizeDeterminingChild = true;
            LayoutTheaterChild(sizeDeterminingChild, constraints, Size.Zero, ResolvedAlignment);
            _layingOutSizeDeterminingChild = false;
            Size = sizeDeterminingChild.Size;
        }

        // Equivalent to BoxConstraints used by RenderStack for StackFit.Expand. Laying out a deferred
        // child only resizes it: `RenderDeferredLayoutBox.Layout` leaves the real work to the pipeline
        // owner, so it runs after both the theater and the portal's own layout surrogate are done.
        NonPositionedChildConstraints = BoxConstraints.Tight(Size);
        foreach (RenderBox child in ChildrenInPaintOrder())
        {
            if (!ReferenceEquals(child, sizeDeterminingChild))
            {
                LayoutTheaterChild(child, NonPositionedChildConstraints, Size, ResolvedAlignment);
            }
        }
    }

    /// <remarks>Flutter's <c>_RenderTheaterMixin.layoutChild</c>. Static because the deferred layout
    /// box and the overlay-child layout builder mix the same body in over their own single child.
    /// </remarks>
    internal static void LayoutTheaterChild(
        RenderBox child,
        BoxConstraints nonPositionedChildConstraints,
        Size hostSize,
        Alignment alignment)
    {
        var childParentData = (StackParentData)child.parentData!;
        if (!childParentData.IsPositioned)
        {
            child.Layout(nonPositionedChildConstraints, parentUsesSize: true);
            childParentData.offset = Offset.Zero;
        }
        else
        {
            DebugAssertions.Assert(
                child is not RenderDeferredLayoutBox,
                "all RenderDeferredLayoutBoxes must be non-positioned children.");
            RenderStack.LayoutPositionedChild(child, childParentData, hostSize, alignment);
        }

        DebugAssertions.Assert(ReferenceEquals(child.parentData, childParentData));
    }

    /// <summary>Whether the theater is currently laying out the child that determines its size.</summary>
    /// <remarks>Flutter's <c>_RenderTheater._layingOutSizeDeterminingChild</c>.</remarks>
    internal bool LayingOutSizeDeterminingChild => _layingOutSizeDeterminingChild;

    /// <summary>
    /// The constraints of the deferred layout boxes and the other non-positioned children that do not
    /// determine the theater's size.
    /// </summary>
    /// <remarks>
    /// Flutter's <c>_RenderTheater._nonPositionedChildConstraints</c>. Adding a deferred child does not
    /// relayout the theater, so the portal's layout surrogate reads the value of the last layout from here.
    /// </remarks>
    internal BoxConstraints NonPositionedChildConstraints { get; private set; }

    /// <remarks>Flutter's <c>_RenderTheater.markNeedsLayout</c>.</remarks>
    public override void MarkNeedsLayout()
    {
        if (_outstandingDeferredChildUpdateCalls == 0)
        {
            base.MarkNeedsLayout();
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
        if (_clipBehavior == Clip.None)
        {
            _clipRectLayer.Layer = null;
            PaintOnstageChildren(context, offset);
            return;
        }

        _clipRectLayer.Layer = context.PushClipRect(
            NeedsCompositing,
            offset,
            (new Offset(0, 0) & Size),
            PaintOnstageChildren,
            _clipBehavior,
            _clipRectLayer.Layer);
    }

    protected override bool HitTestChildren(BoxHitTestResult result, Offset position)
    {
        foreach (RenderBox child in ChildrenInHitTestOrder())
        {
            var parentData = (OverlayTheaterParentData)child.parentData!;
            RenderBox localChild = child;
            bool isHit = result.AddWithPaintOffset(
                parentData.offset,
                position,
                (hitResult, transformed) => localChild.HitTest(hitResult, transformed));
            if (isHit)
            {
                return true;
            }
        }

        return false;
    }

    protected override Rect? DescribeApproximatePaintClip(RenderObject? child)
    {
        return _clipBehavior == Clip.None
            ? null
            : (new Offset() & Size);
    }

    /// <remarks>
    /// Flutter's <c>_RenderTheater.visitChildren</c>: every entry, on- and offstage, followed by the
    /// overlay children hosted on it. Deferred children are adopted but never listed in the sibling
    /// chain, so this is the only walk that reaches them - and, because Plumix routes attach, detach
    /// and redepth through <see cref="VisitChildren"/>, it also stands in for Dart's separate
    /// <c>attach</c>/<c>detach</c>/<c>redepthChildren</c> overrides.
    /// </remarks>
    public override void VisitChildren(Action<RenderObject> visitor)
    {
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            var parentData = (OverlayTheaterParentData)child.parentData!;
            visitor(child);
            parentData.VisitOverlayPortalChildrenOnOverlayEntry(visitor);
        }
    }

    /// <remarks>Flutter's <c>_RenderTheater.visitChildrenForSemantics</c>: the same walk, starting at
    /// the first onstage entry so entries hidden behind an opaque one - and their overlay children -
    /// contribute nothing.</remarks>
    public override void VisitChildrenForSemantics(Action<RenderObject> visitor)
    {
        for (RenderBox? child = FirstOnstageChild; child is not null; child = ChildAfter(child))
        {
            var parentData = (OverlayTheaterParentData)child.parentData!;
            visitor(child);
            parentData.VisitOverlayPortalChildrenOnOverlayEntry(visitor);
        }
    }

    public void Add(RenderBox child) => _container.Add(child);

    public void AddAll(List<RenderBox>? children) => _container.AddAll(children);

    public void RemoveAll() => _container.RemoveAll();

    public RenderBox? ChildBefore(RenderBox child) => _container.ChildBefore(child);

    public RenderBox? ChildAfter(RenderBox child) => _container.ChildAfter(child);

    public void Insert(RenderBox child, RenderBox? after = null) => _container.Insert(child, after);

    public void Move(RenderBox child, RenderBox? after = null) => _container.Move(child, after);

    public void Remove(RenderBox child) => _container.Remove(child);

    public void DefaultPaint(PaintingContext context, Offset offset)
    {
        _container.DefaultPaint(context, offset);
    }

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

    /// <remarks>
    /// Flutter's <c>_RenderTheater._addDeferredChild</c>. The box is adopted without being inserted
    /// into the sibling chain, so <see cref="ChildCount"/>, <see cref="FirstChild"/> and
    /// <see cref="LastChild"/> never see it; its position among the theater's children comes from the
    /// hosting entry's child model instead. Adopting it must not dirty the theater's layout, so the
    /// <c>MarkNeedsLayout</c> inside <c>AdoptChild</c> is swallowed by the counter and the repaint is
    /// requested explicitly.
    /// </remarks>
    internal void AddDeferredChild(RenderDeferredLayoutBox child)
    {
        _outstandingDeferredChildUpdateCalls += 1;
        AdoptChild(child);
        MarkNeedsPaint();
        _outstandingDeferredChildUpdateCalls -= 1;
        DebugAssertions.Assert(_outstandingDeferredChildUpdateCalls >= 0);

        child.LayoutSurrogate.MarkNeedsLayout();
    }

    /// <remarks>Flutter's <c>_RenderTheater._removeDeferredChild</c>.</remarks>
    internal void RemoveDeferredChild(RenderDeferredLayoutBox child)
    {
        _outstandingDeferredChildUpdateCalls += 1;
        DropChild(child);
        MarkNeedsPaint();
        _outstandingDeferredChildUpdateCalls -= 1;
        DebugAssertions.Assert(_outstandingDeferredChildUpdateCalls >= 0);
    }

    /// <remarks>
    /// Flutter's <c>_RenderTheater._findSizeDeterminingChild</c>. The constraints are passed in because
    /// a dry layout has no current ones to report.
    /// </remarks>
    private RenderBox FindSizeDeterminingChild(BoxConstraints constraints)
    {
        for (RenderBox? child = LastOnstageChild; child is not null; child = ChildBefore(child))
        {
            var childParentData = (OverlayTheaterParentData)child.parentData!;
            if (childParentData.Entry is { CanSizeOverlay: true } && !childParentData.IsPositioned)
            {
                return child;
            }
        }

        if (AlwaysSizeToContent)
        {
            throw new FlutterError(
            [
                new ErrorSummary(
                    "Overlay was asked to size itself to content but does not have a suitable child."),
                new ErrorDescription(
                    "When `alwaysSizeToContent` is true, the Overlay requires at least one "
                    + "non-positioned `OverlayEntry` with `canSizeOverlay` set to true to determine its size."),
                new ErrorHint(
                    "Try removing alwaysSizeToContent=true or provide a suitable child that can size the Overlay"),
            ]);
        }

        throw new FlutterError(
        [
            new ErrorSummary(
                "Overlay was given infinite constraints and cannot be sized by a suitable child."),
            new ErrorDescription(
                $"The constraints given to the overlay ({constraints}) would result in an illegal "
                + $"infinite size ({constraints.Biggest}). To avoid that, the Overlay tried to size "
                + "itself to one of its children, but no suitable non-positioned child that belongs to an "
                + "OverlayEntry with canSizeOverlay set to true could be found."),
            new ErrorHint(
                "Try wrapping the Overlay in a SizedBox to give it a finite size or "
                + "use an OverlayEntry with canSizeOverlay set to true."),
        ]);
    }

    private void PaintOnstageChildren(PaintingContext context, Offset offset)
    {
        foreach (RenderBox child in ChildrenInPaintOrder())
        {
            var parentData = (OverlayTheaterParentData)child.parentData!;
            context.PaintChild(child, parentData.offset + offset);
        }
    }

    /// <remarks>Flutter's <c>_RenderTheater._firstOnstageChild</c>.</remarks>
    private RenderBox? FirstOnstageChild
    {
        get
        {
            if (_skipCount == ChildCount)
            {
                return null;
            }

            RenderBox? child = FirstChild;
            for (int toSkip = _skipCount; toSkip > 0; toSkip--)
            {
                child = ChildAfter(child!);
                DebugAssertions.Assert(child is not null);
            }

            return child;
        }
    }

    /// <remarks>Flutter's <c>_RenderTheater._lastOnstageChild</c>.</remarks>
    private RenderBox? LastOnstageChild => _skipCount == ChildCount ? null : LastChild;

    /// <remarks>
    /// Flutter's <c>_RenderTheater._childrenInPaintOrder</c>: each onstage entry, then the overlay
    /// children hosted on it in ascending z-order, so an overlay child paints above its host entry and
    /// below the next one. Lazy, because the walk has to tolerate a child being added or removed while
    /// layout is running.
    /// </remarks>
    internal IEnumerable<RenderBox> ChildrenInPaintOrder()
    {
        for (RenderBox? child = FirstOnstageChild; child is not null; child = ChildAfter(child))
        {
            var parentData = (OverlayTheaterParentData)child.parentData!;
            yield return child;
            foreach (RenderDeferredLayoutBox overlayChild in parentData.PaintOrderChildren)
            {
                yield return overlayChild;
            }
        }
    }

    /// <remarks>Flutter's <c>_RenderTheater._childrenInHitTestOrder</c>: the exact reverse of the paint
    /// order, and lazy so hit testing stops at the first hit.</remarks>
    private IEnumerable<RenderBox> ChildrenInHitTestOrder()
    {
        RenderBox? child = LastOnstageChild;
        int childLeft = ChildCount - _skipCount;
        while (child is not null)
        {
            var parentData = (OverlayTheaterParentData)child.parentData!;
            foreach (RenderDeferredLayoutBox overlayChild in parentData.HitTestOrderChildren)
            {
                yield return overlayChild;
            }

            yield return child;

            childLeft -= 1;
            child = childLeft <= 0 ? null : ChildBefore(child);
        }
    }

    /// <inheritdoc />
    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new IntProperty("skipCount", SkipCount));
        properties.Add(new EnumProperty<TextDirection>("textDirection", TextDirection));
    }

    /// <remarks>
    /// Flutter's <c>_RenderTheater.debugDescribeChildren</c>: entries are numbered from the first
    /// onstage one, and each entry's overlay children follow it as <c>onstage N - M</c>.
    /// </remarks>
    public override List<DiagnosticsNode> DebugDescribeChildren()
    {
        var onstageChildren = new List<DiagnosticsNode>();
        var offstageChildren = new List<DiagnosticsNode>();
        RenderBox? firstOnstageChild = FirstOnstageChild;
        int count = 1;
        bool onstage = false;

        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            var parentData = (OverlayTheaterParentData)child.parentData!;
            if (ReferenceEquals(child, firstOnstageChild))
            {
                onstage = true;
                count = 1;
            }

            if (onstage)
            {
                onstageChildren.Add(child.ToDiagnosticsNode(name: $"onstage {count}"));
            }
            else
            {
                offstageChildren.Add(
                    child.ToDiagnosticsNode(name: $"offstage {count}", style: DiagnosticsTreeStyle.Offstage));
            }

            int subcount = 1;
            foreach (RenderDeferredLayoutBox overlayChild in parentData.PaintOrderChildren)
            {
                if (onstage)
                {
                    onstageChildren.Add(overlayChild.ToDiagnosticsNode(name: $"onstage {count} - {subcount}"));
                }
                else
                {
                    offstageChildren.Add(
                        overlayChild.ToDiagnosticsNode(
                            name: $"offstage {count} - {subcount}",
                            style: DiagnosticsTreeStyle.Offstage));
                }

                subcount += 1;
            }

            count += 1;
        }

        if (offstageChildren.Count > 0)
        {
            onstageChildren.AddRange(offstageChildren);
        }
        else
        {
            onstageChildren.Add(
                DiagnosticsNode.Message("no offstage children", style: DiagnosticsTreeStyle.Offstage));
        }

        return onstageChildren;
    }
}

/// <summary>
/// A box as large as the theater whose one child is laid out, painted and hit tested as a stack child.
/// </summary>
/// <remarks>
/// Flutter's <c>_RenderTheaterMixin</c> as <c>_RenderDeferredLayoutBox</c> and
/// <c>_RenderLayoutBuilder</c> apply it over <c>RenderProxyBox</c>. The mixin comes after
/// <c>RenderProxyBoxMixin</c>, so its version of every method below wins.
/// </remarks>
internal abstract class RenderTheaterProxyBox : RenderProxyBox
{
    internal abstract RenderOverlayTheater Theater { get; }

    protected override bool SizedByParent => true;

    protected override void PerformResize() => Size = Constraints.Biggest;

    protected void LayoutChild(RenderBox child) =>
        RenderOverlayTheater.LayoutTheaterChild(child, Constraints, Size, Theater.ResolvedAlignment);

    public override void ApplyPaintTransform(RenderObject child, Matrix4 transform)
    {
        Offset offset = ((BoxParentData)child.parentData!).offset;
        transform.TranslateByDouble(offset.Dx, offset.Dy, 0, 1);
    }

    public override void SetupParentData(RenderObject child)
    {
        if (child.parentData is not StackParentData)
        {
            child.parentData = new StackParentData();
        }
    }

    public override void Paint(PaintingContext context, Offset offset)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (Child is { } child)
        {
            context.PaintChild(child, ((StackParentData)child.parentData!).offset + offset);
        }
    }

    protected override bool HitTestChildren(BoxHitTestResult result, Offset position)
    {
        if (Child is not { } child)
        {
            return false;
        }

        var childParentData = (StackParentData)child.parentData!;
        return result.AddWithPaintOffset(
            childParentData.offset,
            position,
            (hitResult, transformed) => child.HitTest(hitResult, transformed));
    }

    protected override double? ComputeDistanceToActualBaseline(TextBaseline baseline)
    {
        if (Child is not { } child)
        {
            return null;
        }

        double? childBaseline = child.GetDistanceToActualBaseline(baseline);
        return childBaseline is null
            ? null
            : childBaseline + ((StackParentData)child.parentData!).offset.Dy;
    }
}

/// <summary>
/// The overlay child's own render object: a relayout boundary under the theater whose real layout is
/// deferred until both the theater and the <see cref="RenderOverlayPortalSurrogate"/> are laid out.
/// </summary>
/// <remarks>
/// Flutter's <c>_RenderDeferredLayoutBox</c>. It guarantees that it only lays out after the sizes of
/// the render objects from its layout surrogate (a descendant of the theater) up through the theater
/// are known. To that end it is a relayout boundary, adding it to the theater never dirties the
/// theater, and <see cref="Layout"/> is overridden so a tree walk only resizes it and re-enqueues it
/// on the pipeline owner instead of laying its subtree out prematurely. When the pipeline owner
/// reaches it, it behaves like an overlay with a single entry.
/// </remarks>
internal sealed class RenderDeferredLayoutBox : RenderTheaterProxyBox
{
    private readonly RenderOverlayPortalSurrogate _layoutSurrogate;
    private object? _childIdentifier;
    private bool _doingLayoutFromTreeWalk;

    /// <remarks>
    /// Flutter's <c>_RenderDeferredLayoutBox._needsLayout</c> deliberately shadows
    /// <c>RenderObject._needsLayout</c>; C# has no field shadowing across a private field, so this is
    /// the separately named copy the tree-walk protocol reads.
    /// </remarks>
    private bool _deferredNeedsLayout = true;

    public RenderDeferredLayoutBox(RenderOverlayPortalSurrogate layoutSurrogate, object? childIdentifier)
    {
        _layoutSurrogate = layoutSurrogate;
        _childIdentifier = childIdentifier;
    }

    internal RenderOverlayPortalSurrogate LayoutSurrogate => _layoutSurrogate;

    /// <summary>
    /// The <c>OverlayPortal</c> state this subtree is traversed under in the semantics tree, wherever
    /// the theater ends up painting it.
    /// </summary>
    /// <remarks>
    /// Flutter's <c>_RenderDeferredLayoutBox.childIdentifier</c>. Dart's setter compares the field
    /// with its own getter, so it never assigns; the value is the owning <c>_OverlayPortalState</c>
    /// and cannot change for a given render object, so the assignment here is equivalent and marks
    /// semantics dirty for the case Dart's setter cannot reach.
    /// </remarks>
    internal object? ChildIdentifier
    {
        get => _childIdentifier;
        set
        {
            if (Equals(_childIdentifier, value))
            {
                return;
            }

            _childIdentifier = value;
            MarkNeedsSemanticsUpdate();
        }
    }

    internal override RenderOverlayTheater Theater => Parent as RenderOverlayTheater
        ?? throw new FlutterError($"{Parent} of {this} is not a {nameof(RenderOverlayTheater)}");

    /// <remarks>
    /// Flutter's <c>_RenderDeferredLayoutBox.debugLayoutParent</c>: mutation permissions are checked
    /// against the layout surrogate, not the theater, because that is the node that lays this one out.
    /// </remarks>
    protected override RenderObject? DebugLayoutParent =>
        Constants.KDebugMode ? _layoutSurrogate : null;

    protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline) =>
        Child is { } child
            ? RenderStack.BaselineForChild(
                child,
                constraints,
                constraints.Biggest,
                Theater.ResolvedAlignment,
                baseline)
            : null;

    /// <remarks>
    /// Flutter's <c>_RenderDeferredLayoutBox.describeSemanticsConfiguration</c>. Naming a traversal
    /// child identifier both keeps the theater from absorbing this subtree's semantics and grafts it
    /// under the <c>OverlayPortal</c>'s own node, which names the same identifier as its traversal
    /// parent.
    /// </remarks>
    protected override void DescribeSemanticsConfiguration(SemanticsConfiguration configuration)
    {
        base.DescribeSemanticsConfiguration(configuration);
        if (_childIdentifier is not null)
        {
            configuration.TraversalChildIdentifier = _childIdentifier;
        }
    }

    /// <remarks>
    /// Flutter's <c>_RenderDeferredLayoutBox.redepthChildren</c>. The surrogate can be adopted after
    /// this box enters the theater; until then it cannot redepth this child, and its own
    /// <c>RedepthChildren</c> restores the invariant once it is adopted. Dart spells the guard
    /// <c>_layoutSurrogate.attached</c>; what <c>redepthChild</c> actually requires is that the two
    /// share an owner, and Plumix builds whole render subtrees before attaching them, so the guard is
    /// the owner comparison Dart's version stands in for.
    /// </remarks>
    protected override void RedepthChildren()
    {
        if (ReferenceEquals(_layoutSurrogate.Owner, Owner))
        {
            _layoutSurrogate.RedepthDeferredChild(this);
        }

        base.RedepthChildren();
    }

    public override void MarkNeedsLayout()
    {
        _deferredNeedsLayout = true;
        base.MarkNeedsLayout();
    }

    /// <remarks>
    /// Flutter's <c>_RenderDeferredLayoutBox.layout</c>. <c>parentUsesSize</c> is ignored because this
    /// box is sized by its parent.
    /// </remarks>
    public override void Layout(IConstraints constraints, bool parentUsesSize = false)
    {
        DoLayoutFrom(Parent!, (BoxConstraints)constraints);
    }

    /// <remarks>Flutter's <c>_RenderDeferredLayoutBox._doLayoutFrom</c>.</remarks>
    internal void DoLayoutFrom(RenderObject treeWalkParent, BoxConstraints constraints)
    {
        bool shouldAddToDirtyList = _deferredNeedsLayout
                                    || !HasBoxConstraints
                                    || !CurrentBoxConstraints.Equals(constraints);
        DebugAssertions.Assert(!_doingLayoutFromTreeWalk);
        _doingLayoutFromTreeWalk = true;
        base.Layout(constraints);
        _doingLayoutFromTreeWalk = false;
        _deferredNeedsLayout = false;

        if (!shouldAddToDirtyList)
        {
            return;
        }

        // Rather than laying this subtree out through the tree walk, put it on the pipeline owner's
        // dirty list. That way (1) it is laid out after the two nodes it depends on - the theater and
        // the layout surrogate - because its depth is greater than theirs, and (2) by the time its
        // child lays out, every node from the surrogate up to the theater has finished laying out, so
        // the child can read their sizes and compute the portal's paint transform inside the overlay.
        // Going through a layout callback lets the node merge back into the dirty list in the right
        // order when it is not already dirty, so the subtree is never laid out twice.
        treeWalkParent.InvokeLayoutCallbackOnTreeWalkParent(MarkNeedsLayout);
    }

    protected override void PerformLayout()
    {
        if (_doingLayoutFromTreeWalk)
        {
            _deferredNeedsLayout = false;
            return;
        }

        // Reached either from `PipelineOwner.FlushLayout` or from the layout surrogate's PerformLayout.
        DebugAssertions.Assert(Parent is not null);
        RenderBox? child = Child;
        if (child is null)
        {
            _deferredNeedsLayout = false;
            return;
        }

        DebugAssertions.Assert(Constraints.IsTight);
        LayoutChild(child);
        _deferredNeedsLayout = false;
    }
}

/// <summary>
/// The overlay child of an <c>OverlayPortal.WithLayoutBuilder</c>: it rebuilds during its own layout
/// with the anchor geometry the theater and the layout surrogate have just produced.
/// </summary>
/// <remarks>
/// Flutter's <c>_RenderLayoutBuilder</c> in <c>overlay.dart</c> (not the one in
/// <c>layout_builder.dart</c>). It has the same size and paint transform as its parent and its
/// theater, it is a relayout boundary marked dirty every frame - through a transient frame callback
/// that does not schedule a frame of its own - and it runs a layout callback in
/// <see cref="PerformLayout"/>.
/// </remarks>
internal sealed class RenderOverlayPortalLayoutBuilder : RenderTheaterProxyBox, IRenderObjectWithLayoutCallback
{
    private Action<OverlayChildLayoutInfo>? _callback;
    private OverlayChildLayoutInfo? _layoutInfo;
    private int? _callbackId;

    internal override RenderOverlayTheater Theater => (Parent as RenderDeferredLayoutBox)?.Theater
        ?? throw new FlutterError($"{Parent} of {this} is not a {nameof(RenderDeferredLayoutBox)}");

    /// <remarks>Flutter's <c>RenderAbstractLayoutBuilderMixin.layoutInfo</c>.</remarks>
    internal OverlayChildLayoutInfo LayoutInfo => _layoutInfo
        ?? throw new InvalidOperationException(
            "OverlayPortal layout information is only available while the layout callback runs.");

    internal void UpdateCallback(Action<OverlayChildLayoutInfo> callback)
    {
        if (_callback == callback)
        {
            return;
        }

        _callback = callback;
        ScheduleLayoutCallback();
    }

    /// <remarks>Flutter's <c>_LayoutBuilderElement.unmount</c> assigns <c>_callback = null</c> directly,
    /// without scheduling another callback run.</remarks>
    internal void ClearCallback() => _callback = null;

    // This render object is a child of RenderDeferredLayoutBox which in turn is a child of the theater.
    // None of them do speculative layout and deferred layout boxes don't participate in the theater's
    // intrinsics calculations. Since the layout callback may mutate the live render tree during layout,
    // intrinsic calculations are neither available nor needed.
    private const string SpeculativeLayoutErrorMessage =
        "This RenderObject should not be reachable in intrinsic dimension calculations.";

    private double IntrinsicDimensionUnavailable()
    {
        DebugCannotComputeDryLayout(reason: SpeculativeLayoutErrorMessage);
        return 0.0;
    }

    protected override double ComputeMinIntrinsicWidth(double height) => IntrinsicDimensionUnavailable();

    protected override double ComputeMaxIntrinsicWidth(double height) => IntrinsicDimensionUnavailable();

    protected override double ComputeMinIntrinsicHeight(double width) => IntrinsicDimensionUnavailable();

    protected override double ComputeMaxIntrinsicHeight(double width) => IntrinsicDimensionUnavailable();

    protected override Size ComputeDryLayout(BoxConstraints constraints)
    {
        DebugCannotComputeDryLayout(reason: SpeculativeLayoutErrorMessage);
        return Size.Zero;
    }

    protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline)
    {
        DebugCannotComputeDryLayout(
            reason: "Calculating the dry baseline would require running the layout callback "
                    + "speculatively, which might mutate the live render object tree.");
        return null;
    }

    void IRenderObjectWithLayoutCallback.LayoutCallback()
    {
        _layoutInfo = ComputeNewLayoutInfo();
        _callback!(_layoutInfo);
    }

    protected override void PerformLayout()
    {
        RunLayoutCallback();
        if (Child is { } child)
        {
            LayoutChild(child);
        }

        DebugAssertions.Assert(_callbackId is null);
        _callbackId = SchedulerBinding.Instance.ScheduleFrameCallback(HandleFrameCallback, scheduleNewFrame: false);
    }

    /// <inheritdoc />
    public override void Dispose()
    {
        if (_callbackId is { } callbackId)
        {
            SchedulerBinding.Instance.CancelFrameCallbackWithId(callbackId);
            _callbackId = null;
        }

        base.Dispose();
    }

    private void HandleFrameCallback(TimeSpan timeStamp)
    {
        _callbackId = null;
        MarkNeedsLayout();
    }

    /// <remarks>Flutter's <c>_RenderLayoutBuilder._computeNewLayoutInfo</c>.</remarks>
    private OverlayChildLayoutInfo ComputeNewLayoutInfo()
    {
        var parent = (RenderDeferredLayoutBox)Parent!;
        RenderOverlayPortalSurrogate layoutSurrogate = parent.LayoutSurrogate;
        RenderOverlayTheater theater = parent.Theater;
        DebugCheckPaintTransformIsReliable(layoutSurrogate, theater);
        DebugAssertions.Assert(layoutSurrogate.HasSize);
        DebugAssertions.Assert(layoutSurrogate.Child is null || layoutSurrogate.Child.Size == layoutSurrogate.Size);
        DebugAssertions.Assert(Size == theater.Size);

        // The paint transform we're about to compute is only useful if this RenderBox
        // uses the same coordinates as the theater.
        DebugAssertions.Assert(GetTransformTo(theater).IsIdentity());
        return new OverlayChildLayoutInfo(
            layoutSurrogate.Size,
            layoutSurrogate.GetTransformTo(theater),
            Size);
    }
    private static void DebugCheckPaintTransformIsReliable(
        RenderOverlayPortalSurrogate layoutSurrogate,
        RenderOverlayTheater theater)
    {
        if (!Constants.KDebugMode)
        {
            return;
        }

        for (RenderObject? node = layoutSurrogate; node is not null && node != theater; node = node.Parent)
        {
            if (node is RenderFollowerLayer)
            {
                throw new FlutterError(
                [
                    new ErrorSummary(
                        "The paint transform cannot be reliably computed because of RenderFollowerLayer(s)"),
                    node.DescribeForError("The RenderFollowerLayer was"),
                    new ErrorDescription(
                        "RenderFollowerLayer establishes its paint transform only after the layout phase."),
                    new ErrorHint(
                        "Consider replacing the corresponding CompositedTransformFollower with "
                        + "OverlayPortal.overlayChildLayoutBuilder if possible."),
                ]);
            }

            DebugAssertions.Assert(node.Depth > theater.Depth);
        }
    }
}
