using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/rendering/semantics_layout_sized_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SemanticsLayoutSizedUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "semantics size updates when layout size changes")]
    public void SemanticsSizeUpdatesWhenLayoutSizeChanges()
    {
        // The parent won't use child's size, so child is a relayout boundary.
        // The child also sets itself as a semantic boundary.
        var child = new RenderTestLayoutSemanticsBoundary();
        child.IsSemanticBoundary = true;
        var parent = new RenderTestParent(child: child);

        TestRenderingFlutterBinding.Instance.PipelineOwner.EnsureSemantics();
        Layout(parent, phase: EnginePhase.FlushSemantics);

        // Verify initial state.
        Assert.Equal(new Size(100.0, 100.0), child.Size);
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 100.0, 100.0), child.DebugSemantics!.Rect);

        // Change size.
        child.TargetSize = new Size(200.0, 200.0);
        child.MarkNeedsLayout();

        PumpFrame(phase: EnginePhase.FlushSemantics);

        // Verify updated state.
        Assert.Equal(new Size(200.0, 200.0), child.Size);
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 200.0, 200.0), child.DebugSemantics!.Rect);
    }

    [DebugOnlyFact(DisplayName = "semantics blocksemantics corner case")]
    public void SemanticsBlocksemanticsCornerCase()
    {
        var child = new RenderTestLayoutSemanticsBoundary();
        var middle1 = new RenderTestParent(child: child);
        middle1.IsSemanticBoundary = true;
        middle1.ExplicitChildNode = true;
        var middle2 = new RenderTestParent(child: middle1);
        var parent = new RenderTestMultiChildParent(children: [middle2]);
        parent.ExplicitChildNode = true;

        TestRenderingFlutterBinding.Instance.PipelineOwner.EnsureSemantics();
        Layout(parent, phase: EnginePhase.FlushSemantics);

        // Verify initial state.
        Assert.Equal(new Size(100.0, 100.0), child.Size);
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 100.0, 100.0), child.DebugSemantics!.Rect);
        middle1.MarkNeedsLayout();
        middle2.MarkNeedsLayout();
        child.MarkNeedsLayout();

        var child2 = new RenderBlockSemanticsBoundary();
        parent.Add(child2);
        PumpFrame(phase: EnginePhase.FlushSemantics);

        middle1.MarkNeedsLayout();
        child.MarkNeedsLayout();
        PumpFrame(phase: EnginePhase.FlushSemantics);
    }

    [DebugOnlyFact(DisplayName = "semantics size updates to zero size")]
    public void SemanticsSizeUpdatesToZeroSize()
    {
        var child = new RenderTestLayoutSemanticsBoundary();
        child.IsSemanticBoundary = true;
        var parent = new RenderTestParent(child: child);
        parent.IsSemanticBoundary = true;

        TestRenderingFlutterBinding.Instance.PipelineOwner.EnsureSemantics();
        Layout(parent, phase: EnginePhase.FlushSemantics);

        // Verify initial state.
        Assert.Equal(new Size(100.0, 100.0), child.Size);
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 100.0, 100.0), child.DebugSemantics!.Rect);

        // Change size.
        child.TargetSize = Size.Zero;
        child.MarkNeedsLayout();

        PumpFrame(phase: EnginePhase.FlushSemantics);
    }

    [DebugOnlyFact(
        DisplayName = "semantics updates when child changes in RenderTestLastChildSemanticsMultiChildParent")]
    public void SemanticsUpdatesWhenChildChangesInRenderTestLastChildSemanticsMultiChildParent()
    {
        var childOfChild = new RenderTestLayoutSemanticsBoundary();
        var originalChild = new RenderTestParent(child: childOfChild);
        originalChild.IsSemanticBoundary = true;
        originalChild.ExplicitChildNode = true;

        var parent = new RenderTestLastChildSemanticsMultiChildParent(children: [originalChild]);
        parent.ExplicitChildNode = true;

        TestRenderingFlutterBinding.Instance.PipelineOwner.EnsureSemantics();
        // RenderTestLastChildSemanticsMultiChildParent is the parent.
        Layout(parent, phase: EnginePhase.FlushSemantics);

        SemanticsNode parentSemantics = parent.DebugSemantics!;

        // Initial state: exposes originalChild.
        Assert.Equal(1, parentSemantics.Children.Count);

        // Add new child.
        var newChild = new RenderTestLayoutSemanticsBoundary();
        newChild.IsSemanticBoundary = true;
        parent.Add(newChild);

        PumpFrame(phase: EnginePhase.FlushSemantics);

        // This adds originalChild to the dirty list, but shouldn't be updated.
        childOfChild.MarkNeedsLayout();
        PumpFrame(phase: EnginePhase.FlushSemantics);

        // Remove the new child.
        parent.Remove(newChild);

        PumpFrame(phase: EnginePhase.FlushSemantics);

        // State after removal: exposes originalChild again.
        Assert.Equal(1, parentSemantics.Children.Count);
    }

    [DebugOnlyFact(DisplayName = "Skip update for invisible child being dropped from tree")]
    public void SkipUpdateForInvisibleChildBeingDroppedFromTree()
    {
        var child = new RenderTestLayoutSemanticsBoundary();
        child.IsSemanticBoundary = true;
        child.TargetSize = Size.Zero;
        // Geometry will be invisible.
        var parent = new RenderTestParentUsesSize(child: child);
        parent.IsSemanticBoundary = true;
        parent.ExplicitChildNode = true;

        var grandParent = new RenderTestLastChildSemanticsMultiChildParent(children: [parent]);
        grandParent.ExplicitChildNode = true;

        TestRenderingFlutterBinding.Instance.PipelineOwner.EnsureSemantics();
        Layout(grandParent, phase: EnginePhase.FlushSemantics);

        // Initial state: grandParent visits parent (because parent is the last child).
        // parent visits child. Thus all nodes are in the semantics tree.
        Assert.Equal(1, grandParent.DebugSemantics!.Children.Count);

        // To trigger the scenario, we need grandParent to drop parent,
        // explicitly marking parent and child as needing semantics update.
        parent.MarkNeedsLayout();
        child.MarkNeedsLayout();

        // Adding a new child to grandParent makes it the new `lastChild`.
        // Because grandParent only visits `lastChild` in `visitChildrenForSemantics`,
        // the original `parent` and `child` will be dropped from the semantics tree
        // without their parentDataDirty flags being cleared during the update phase.
        var newChild = new RenderTestLayoutSemanticsBoundary();
        newChild.IsSemanticBoundary = true;
        grandParent.Add(newChild);

        PumpFrame(phase: EnginePhase.FlushSemantics);
    }

    private sealed class RenderTestParentUsesSize : RenderTestParent
    {
        public RenderTestParentUsesSize(RenderBox? child = null) : base(child: child)
        {
        }

        protected override void PerformLayout()
        {
            if (Child != null)
            {
                Child!.Layout(Constraints.Loosen(), parentUsesSize: true);
            }
            Size = Constraints.Biggest;
        }
    }

    // Dart mixins: RenderObjectWithChildMixin
    private class RenderTestParent : RenderProxyBox
    {
        public bool IsSemanticBoundary { get; set; } = false;

        public bool ExplicitChildNode { get; set; } = false;

        public RenderTestParent(RenderBox? child = null)
        {
            this.Child = child;
        }

        public override void SetupParentData(RenderObject child)
        {
            if (child.parentData is not BoxParentData)
            {
                child.parentData = new BoxParentData();
            }
        }

        protected override void PerformLayout()
        {
            if (Child != null)
            {
                Child!.Layout(Constraints.Loosen());
            }
            Size = Constraints.Biggest;
        }

        public override void Paint(PaintingContext context, Offset offset)
        {
            if (Child != null)
            {
                context.PaintChild(Child!, offset);
            }
        }

        protected override bool HitTestChildren(BoxHitTestResult result, Offset position)
        {
            if (Child != null)
            {
                return Child!.HitTest(result, position: position);
            }
            return false;
        }

        protected override void DescribeSemanticsConfiguration(SemanticsConfiguration config)
        {
            base.DescribeSemanticsConfiguration(config);
            config.ExplicitChildNodes = ExplicitChildNode;
            config.IsSemanticBoundary = IsSemanticBoundary;
            config.Label = "Test Parent";
            config.TextDirection = TextDirection.Ltr;
        }
    }

    private sealed class TestParentData : ContainerBoxParentData<RenderBox>
    {
    }

    // Dart mixins: ContainerRenderObjectMixin, RenderBoxContainerDefaultsMixin
    private sealed class RenderTestMultiChildParent : RenderBox
    {
        private readonly RenderBoxContainerDefaultsMixin<RenderBox, TestParentData> _children;

        public int ChildCount => _children.ChildCount;

        public RenderBox? FirstChild => _children.FirstChild;

        public RenderBox? LastChild => _children.LastChild;

        public RenderBox? ChildAfter(RenderBox child) => _children.ChildAfter(child);

        public RenderBox? ChildBefore(RenderBox child) => _children.ChildBefore(child);

        public void Add(RenderBox child) => _children.Add(child);

        public void AddAll(List<RenderBox>? children) => _children.AddAll(children);

        public void Remove(RenderBox child) => _children.Remove(child);

        public override void VisitChildren(Action<RenderObject> visitor) => _children.VisitChildren(visitor);

        private void DefaultPaint(PaintingContext context, Offset offset) => _children.DefaultPaint(context, offset);

        private bool DefaultHitTestChildren(BoxHitTestResult result, Offset position) =>
            _children.DefaultHitTestChildren(result, position);

        public bool ExplicitChildNode { get; set; } = false;

        public RenderTestMultiChildParent(List<RenderBox>? children = null)
        {
            _children = new RenderBoxContainerDefaultsMixin<RenderBox, TestParentData>(this);
            if (children != null)
            {
                AddAll(children);
            }
        }

        public override void SetupParentData(RenderObject child)
        {
            if (child.parentData is not TestParentData)
            {
                child.parentData = new TestParentData();
            }
        }

        protected override void PerformLayout()
        {
            RenderBox? child = FirstChild;
            while (child != null)
            {
                child.Layout(Constraints.Loosen());
                child = ChildAfter(child);
            }
            Size = Constraints.Biggest;
        }

        public override void Paint(PaintingContext context, Offset offset)
        {
            DefaultPaint(context, offset);
        }

        protected override bool HitTestChildren(BoxHitTestResult result, Offset position)
        {
            return DefaultHitTestChildren(result, position: position);
        }

        protected override void DescribeSemanticsConfiguration(SemanticsConfiguration config)
        {
            base.DescribeSemanticsConfiguration(config);
            config.IsSemanticBoundary = true;
            config.ExplicitChildNodes = ExplicitChildNode;
            config.Label = "Test Parent";
            config.TextDirection = TextDirection.Ltr;
        }
    }

    // Dart mixins: ContainerRenderObjectMixin, RenderBoxContainerDefaultsMixin
    private sealed class RenderTestLastChildSemanticsMultiChildParent : RenderBox
    {
        private readonly RenderBoxContainerDefaultsMixin<RenderBox, TestParentData> _children;

        public int ChildCount => _children.ChildCount;

        public RenderBox? FirstChild => _children.FirstChild;

        public RenderBox? LastChild => _children.LastChild;

        public RenderBox? ChildAfter(RenderBox child) => _children.ChildAfter(child);

        public RenderBox? ChildBefore(RenderBox child) => _children.ChildBefore(child);

        public void Add(RenderBox child) => _children.Add(child);

        public void AddAll(List<RenderBox>? children) => _children.AddAll(children);

        public void Remove(RenderBox child) => _children.Remove(child);

        public override void VisitChildren(Action<RenderObject> visitor) => _children.VisitChildren(visitor);

        private void DefaultPaint(PaintingContext context, Offset offset) => _children.DefaultPaint(context, offset);

        private bool DefaultHitTestChildren(BoxHitTestResult result, Offset position) =>
            _children.DefaultHitTestChildren(result, position);

        public bool ExplicitChildNode { get; set; } = false;

        public RenderTestLastChildSemanticsMultiChildParent(List<RenderBox>? children = null)
        {
            _children = new RenderBoxContainerDefaultsMixin<RenderBox, TestParentData>(this);
            if (children != null)
            {
                AddAll(children);
            }
        }

        public override void SetupParentData(RenderObject child)
        {
            if (child.parentData is not TestParentData)
            {
                child.parentData = new TestParentData();
            }
        }

        protected override void PerformLayout()
        {
            RenderBox? child = FirstChild;
            while (child != null)
            {
                child.Layout(Constraints.Loosen());
                child = ChildAfter(child);
            }
            Size = Constraints.Biggest;
        }

        public override void Paint(PaintingContext context, Offset offset)
        {
            DefaultPaint(context, offset);
        }

        protected override bool HitTestChildren(BoxHitTestResult result, Offset position)
        {
            return DefaultHitTestChildren(result, position: position);
        }

        protected override void DescribeSemanticsConfiguration(SemanticsConfiguration config)
        {
            base.DescribeSemanticsConfiguration(config);
            config.IsSemanticBoundary = true;
            config.ExplicitChildNodes = ExplicitChildNode;
            config.Label = "Test Parent";
            config.TextDirection = TextDirection.Ltr;
        }

        public override void VisitChildrenForSemantics(Action<RenderObject> visitor)
        {
            if (LastChild != null)
            {
                visitor(LastChild!);
            }
        }
    }

    private sealed class RenderTestLayoutSemanticsBoundary : RenderBox
    {
        public Size TargetSize { get; set; } = new Size(100.0, 100.0);

        public bool IsSemanticBoundary { get; set; } = false;

        protected override void PerformLayout()
        {
            Size = Constraints.Constrain(TargetSize);
        }

        protected override void DescribeSemanticsConfiguration(SemanticsConfiguration config)
        {
            base.DescribeSemanticsConfiguration(config);
            config.IsSemanticBoundary = IsSemanticBoundary;
            config.Label = "Test Node";
            config.TextDirection = TextDirection.Ltr;
        }
    }

    private sealed class RenderBlockSemanticsBoundary : RenderBox
    {
        protected override void PerformLayout()
        {
            Size = Constraints.Constrain(new Size(100.0, 100.0));
        }

        protected override void DescribeSemanticsConfiguration(SemanticsConfiguration config)
        {
            base.DescribeSemanticsConfiguration(config);
            config.IsSemanticBoundary = true;
            config.IsBlockingSemanticsOfPreviouslyPaintedNodes = true;
            config.Label = "Test Node2";
            config.TextDirection = TextDirection.Ltr;
        }
    }
}
