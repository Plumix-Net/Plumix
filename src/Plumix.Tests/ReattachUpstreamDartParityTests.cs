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

// Dart parity source: flutter/packages/flutter/test/rendering/reattach_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ReattachUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "objects can be detached and re-attached: layout")]
    public void ObjectsCanBeDetachedAndReAttachedLayout()
    {
        var testTree = new TestTree();
        // Lay out
        Layout(testTree.Root);
        Assert.Equal(new Size(20.0, 20.0), testTree.Child.Size);
        // Remove testTree from the custom render view
        TestRenderingFlutterBinding.Instance.RenderView.Child = null;
        Assert.Null(testTree.Child.Owner);
        // Dirty one of the elements
        testTree.Child.AdditionalConstraints = BoxConstraints.TightFor(height: 5.0, width: 5.0);
        // Lay out again
        Layout(testTree.Root);
        Assert.Equal(new Size(5.0, 5.0), testTree.Child.Size);
    }

    [Fact(DisplayName = "objects can be detached and re-attached: compositingBits")]
    public void ObjectsCanBeDetachedAndReAttachedCompositingBits()
    {
        var testTree = new TestCompositingBitsTree();
        // Lay out, composite, and paint
        Layout(testTree.Root, phase: EnginePhase.Paint);
        Assert.True(testTree.Painted);
        // Remove testTree from the custom render view
        TestRenderingFlutterBinding.Instance.RenderView.Child = null;
        Assert.Null(testTree.Child.Owner);
        // Dirty one of the elements
        testTree.Compositor._alwaysComposite = true;
        testTree.Child.MarkNeedsCompositingBitsUpdate();
        testTree.Painted = false;
        // Lay out, composite, and paint again
        Layout(testTree.Root, phase: EnginePhase.Paint);
        Assert.True(testTree.Painted);
    }

    [Fact(DisplayName = "objects can be detached and re-attached: paint")]
    public void ObjectsCanBeDetachedAndReAttachedPaint()
    {
        var testTree = new TestTree();
        // Lay out, composite, and paint
        Layout(testTree.Root, phase: EnginePhase.Paint);
        Assert.True(testTree.Painted);
        // Remove testTree from the custom render view
        TestRenderingFlutterBinding.Instance.RenderView.Child = null;
        Assert.Null(testTree.Child.Owner);
        // Dirty one of the elements
        testTree.Child.MarkNeedsPaint();
        testTree.Painted = false;
        // Lay out, composite, and paint again
        Layout(testTree.Root, phase: EnginePhase.Paint);
        Assert.True(testTree.Painted);
    }

    [Fact(DisplayName = "objects can be detached and re-attached: semantics (no change)")]
    public void ObjectsCanBeDetachedAndReAttachedSemanticsNoChange()
    {
        var testTree = new TestTree();
        int semanticsUpdateCount = 0;
        SemanticsHandle semanticsHandle = TestRenderingFlutterBinding.Instance.EnsureSemantics();
        TestRenderingFlutterBinding.Instance.PipelineOwner.SemanticsOwner!.AddListener(() => ++semanticsUpdateCount);
        // Lay out, composite, paint, and update semantics
        Layout(testTree.Root, phase: EnginePhase.FlushSemantics);
        Assert.Equal(1, semanticsUpdateCount);
        // Remove testTree from the custom render view
        TestRenderingFlutterBinding.Instance.RenderView.Child = null;
        Assert.Null(testTree.Child.Owner);
        // Dirty one of the elements
        semanticsUpdateCount = 0;
        testTree.Child.MarkNeedsSemanticsUpdate();
        Assert.Equal(0, semanticsUpdateCount);
        // Lay out, composite, paint, and update semantics again
        Layout(testTree.Root, phase: EnginePhase.FlushSemantics);
        Assert.Equal(0, semanticsUpdateCount);
        // no semantics have changed.
        semanticsHandle.Dispose();
    }

    [Fact(DisplayName = "objects can be detached and re-attached: semantics (with change)")]
    public void ObjectsCanBeDetachedAndReAttachedSemanticsWithChange()
    {
        var testTree = new TestTree();
        int semanticsUpdateCount = 0;
        SemanticsHandle semanticsHandle = TestRenderingFlutterBinding.Instance.EnsureSemantics();
        TestRenderingFlutterBinding.Instance.PipelineOwner.SemanticsOwner!.AddListener(() => ++semanticsUpdateCount);
        // Lay out, composite, paint, and update semantics
        Layout(testTree.Root, phase: EnginePhase.FlushSemantics);
        Assert.Equal(1, semanticsUpdateCount);
        // Remove testTree from the custom render view
        TestRenderingFlutterBinding.Instance.RenderView.Child = null;
        Assert.Null(testTree.Child.Owner);
        // Dirty one of the elements
        semanticsUpdateCount = 0;
        testTree.Child.AdditionalConstraints = BoxConstraints.TightFor(height: 20.0, width: 30.0);
        testTree.Child.MarkNeedsSemanticsUpdate();
        Assert.Equal(0, semanticsUpdateCount);
        // Lay out, composite, paint, and update semantics again
        Layout(testTree.Root, phase: EnginePhase.FlushSemantics);
        Assert.Equal(1, semanticsUpdateCount);
        // semantics have changed.
        semanticsHandle.Dispose();
    }

    private sealed class TestTree
    {
        public RenderBox Root { get; set; } = null!;

        public RenderConstrainedBox Child { get; set; } = null!;

        public bool Painted { get; set; } = false;

        public TestTree()
        {
            // incoming constraints are tight 800x600
            Root = new RenderPositionedBox(child: new RenderConstrainedBox(
                additionalConstraints: BoxConstraints.TightFor(width: 800.0),
                child: new RenderRepaintBoundary(child: new RenderConstrainedBox(
                    additionalConstraints: BoxConstraints.TightFor(height: 20.0, width: 20.0),
                    child: new RenderRepaintBoundary(child: new RenderCustomPaint(
                        painter: new TestCallbackPainter(onPaint: () => Painted = true),
                        child: new RenderPositionedBox(child: Child = new RenderConstrainedBox(
                            additionalConstraints: BoxConstraints.TightFor(height: 20.0, width: 20.0),
                            child: new RenderSemanticsAnnotations(
                                textDirection: TextDirection.Ltr,
                                properties: new SemanticsProperties(label: "Hello there foo"))))))))));
        }
    }

    private sealed class MutableCompositor : RenderProxyBox
    {
        internal bool _alwaysComposite = false;

        public MutableCompositor(RenderBox child) : base(child)
        {
        }

        public override bool AlwaysNeedsCompositing => _alwaysComposite;
    }

    private sealed class TestCompositingBitsTree
    {
        public RenderBox Root { get; set; } = null!;

        public MutableCompositor Compositor { get; set; } = null!;

        public RenderConstrainedBox Child { get; set; } = null!;

        public bool Painted { get; set; } = false;

        public TestCompositingBitsTree()
        {
            // incoming constraints are tight 800x600
            Root = new RenderPositionedBox(child: new RenderConstrainedBox(
                additionalConstraints: BoxConstraints.TightFor(width: 800.0),
                child: new RenderRepaintBoundary(child: Compositor = new MutableCompositor(child: new RenderCustomPaint(
                    painter: new TestCallbackPainter(onPaint: () => Painted = true),
                    child: Child = new RenderConstrainedBox(additionalConstraints: BoxConstraints.TightFor(
                        height: 20.0,
                        width: 20.0)))))));
        }
    }
}
