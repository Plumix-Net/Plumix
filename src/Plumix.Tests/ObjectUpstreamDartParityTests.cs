using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using Path = Plumix.UI.Path;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/rendering/object_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ObjectUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "nodesNeedingLayout updated with layout changes")]
    public void NodesNeedingLayoutUpdatedWithLayoutChanges()
    {
        var owner = new TestPipelineOwner();
        var renderObject = new TestRenderObject();
        renderObject.RepaintBoundary = true;
        renderObject.Attach(owner);
        Assert.Empty(owner.NeedLayout);

        renderObject.Layout(BoxConstraints.TightForFinite());
        renderObject.MarkNeedsLayout();
        Assert.Contains(renderObject, owner.NeedLayout);

        owner.FlushLayout();
        Assert.Empty(owner.NeedLayout);
    }

    [Fact(DisplayName = "nodesNeedingPaint updated with paint changes")]
    public void NodesNeedingPaintUpdatedWithPaintChanges()
    {
        var owner = new TestPipelineOwner();
        var renderObject = new TestRenderObject(allowPaintBounds: true);
        renderObject.RepaintBoundary = true;
        var layer = new OffsetLayer();
        layer.Attach(owner);
        renderObject.Attach(owner);
        Assert.Empty(owner.NeedPaint);

        renderObject.MarkNeedsPaint();
        renderObject.ScheduleInitialPaint(layer);
        Assert.Contains(renderObject, owner.NeedPaint);

        owner.FlushPaint();
        Assert.Empty(owner.NeedPaint);
    }

    [Fact(DisplayName = "onSemanticsUpdate is called during flushSemantics.")]
    public void OnSemanticsUpdateIsCalledDuringFlushSemantics()
    {
        int onSemanticsUpdateCallCount = 0;
        var owner = new PipelineOwner(onSemanticsUpdate: update => onSemanticsUpdateCallCount += 1);
        owner.EnsureSemantics();

        Assert.Equal(0, onSemanticsUpdateCallCount);

        var renderObject = new TestRenderObject();
        owner.RootNode = renderObject;
        renderObject.Layout(BoxConstraints.TightForFinite());
        owner.FlushSemantics();

        Assert.Equal(1, onSemanticsUpdateCallCount);
    }

    [DebugOnlyFact(DisplayName = "Enabling semantics without configuring onSemanticsUpdate is invalid.")]
    public void EnablingSemanticsWithoutConfiguringOnSemanticsUpdateIsInvalid()
    {
        var pipelineOwner = new PipelineOwner();
        Assert.ThrowsAny<AssertionError>(() => pipelineOwner.EnsureSemantics());
    }

    [Fact(DisplayName = "onSemanticsUpdate during sendSemanticsUpdate.")]
    public void OnSemanticsUpdateDuringSendSemanticsUpdate()
    {
        int onSemanticsUpdateCallCount = 0;
        var owner = new SemanticsOwner(onSemanticsUpdate: _ => onSemanticsUpdateCallCount += 1);

        var node = SemanticsNode.Root(owner: owner);
        node.Rect = Rect.Largest;

        Assert.Equal(0, onSemanticsUpdateCallCount);

        owner.SendSemanticsUpdate();

        Assert.Equal(1, onSemanticsUpdateCallCount);
    }

    [Fact(DisplayName = "detached RenderObject does not do semantics")]
    public void DetachedRenderObjectDoesNotDoSemantics()
    {
        var renderObject = new TestRenderObject();
        Assert.False(renderObject.Attached);
        Assert.Equal(0, renderObject.DescribeSemanticsConfigurationCallCount);

        renderObject.MarkNeedsSemanticsUpdate();
        Assert.Equal(0, renderObject.DescribeSemanticsConfigurationCallCount);
    }

    [DebugOnlyFact(DisplayName = "ensure errors processing render objects are well formatted")]
    public void EnsureErrorsProcessingRenderObjectsAreWellFormatted()
    {
        FlutterErrorDetails errorDetails = null!;
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        FlutterError.OnError = details => errorDetails = details;
        var owner = new PipelineOwner();
        var renderObject = new TestThrowingRenderObject();
        try
        {
            renderObject.Attach(owner);
            renderObject.Layout(BoxConstraints.Unbounded);
        }
        finally
        {
            FlutterError.OnError = oldHandler;
        }

        Assert.NotNull(errorDetails);
        Assert.NotNull(errorDetails.Stack);
        // Check the ErrorDetails without the stack trace
        List<string> lines = errorDetails.ToString().Split("\n").ToList();
        // The lines in the middle of the error message contain the stack trace
        // which will change depending on where the test is run.
        Assert.True(lines.Count > 8);
        Assert.Equal(
            "══╡ EXCEPTION CAUGHT BY RENDERING LIBRARY "
                + "╞══════════════════════\n"
                + "The following assertion was thrown during performLayout():\n"
                + "TestThrowingRenderObject does not support performLayout.\n",
            FrameworkDartTester.IgnoringHashCodes(string.Join("\n", lines.Take(4))));

        Assert.Equal(
            "\n"
                + "The following RenderObject was being processed when the exception was fired:\n"
                + "  TestThrowingRenderObject#00000 NEEDS-PAINT:\n"
                + "  parentData: MISSING\n"
                + "  constraints: BoxConstraints(unconstrained)\n"
                + "This RenderObject has no descendants.\n"
                + "════════════════════════════════"
                + "════════════════"
                + "═════════════════\n",
            FrameworkDartTester.IgnoringHashCodes(string.Join("\n", lines.GetRange(lines.Count - 8, 8))));
    }

    [DebugOnlyFact(DisplayName = "ContainerParentDataMixin requires nulled out pointers to siblings before detach")]
    public void ContainerParentDataMixinRequiresNulledOutPointersToSiblingsBeforeDetach()
    {
        new TestParentData().Detach();

        var data1 = new TestParentData();
        data1.nextSibling = new RenderOpacity();
        data1.previousSibling = new RenderOpacity();
        Assert.ThrowsAny<AssertionError>(() => data1.Detach());

        var data2 = new TestParentData();
        data2.previousSibling = new RenderOpacity();
        Assert.ThrowsAny<AssertionError>(() => data2.Detach());

        var data3 = new TestParentData();
        data3.nextSibling = new RenderOpacity();
        Assert.ThrowsAny<AssertionError>(() => data3.Detach());
    }

    [DebugOnlyFact(DisplayName = "RenderObject.getTransformTo asserts if target not in the same render tree")]
    public void RenderObjectGetTransformToAssertsIfTargetNotInTheSameRenderTree()
    {
        var owner = new PipelineOwner();
        var renderObject1 = new TestRenderObject();
        renderObject1.Attach(owner);
        var renderObject2 = new TestRenderObject();
        renderObject2.Attach(owner);
        Assert.ThrowsAny<AssertionError>(() => renderObject1.GetTransformTo(renderObject2));
    }

    [Fact(DisplayName = "RenderObject.getTransformTo works for siblings and descendants")]
    public void RenderObjectGetTransformToWorksForSiblingsAndDescendants()
    {
        var owner = new PipelineOwner();
        var renderObject1 = new TestRenderObject();
        renderObject1.Attach(owner);
        var renderObject11 = new TestRenderObject();
        var renderObject12 = new TestRenderObject();

        renderObject1.Add(renderObject11);
        renderObject1.Add(renderObject12);
        Assert.Equal(Matrix4.Identity(), renderObject11.GetTransformTo(renderObject12));
        Assert.Equal(Matrix4.Identity(), renderObject1.GetTransformTo(renderObject11));
        Assert.Equal(Matrix4.Identity(), renderObject1.GetTransformTo(renderObject12));
        Assert.Equal(Matrix4.Identity(), renderObject11.GetTransformTo(renderObject1));
        Assert.Equal(Matrix4.Identity(), renderObject12.GetTransformTo(renderObject1));

        Assert.Equal(Matrix4.Identity(), renderObject1.GetTransformTo(renderObject1));
        Assert.Equal(Matrix4.Identity(), renderObject11.GetTransformTo(renderObject11));
        Assert.Equal(Matrix4.Identity(), renderObject12.GetTransformTo(renderObject12));
    }

    [Fact(DisplayName = "RenderObject.getTransformTo gets the correct paint transform")]
    public void RenderObjectGetTransformToGetsTheCorrectPaintTransform()
    {
        var owner = new PipelineOwner();
        var renderObject0 = new TestRenderObject();
        renderObject0.Attach(owner);
        var renderObject1 = new TestRenderObject();
        var renderObject2 = new TestRenderObject();
        renderObject0.Add(renderObject1);
        renderObject0.Add(renderObject2);
        renderObject0.PaintTransform = Matrix4.Diagonal3Values(9.0, 4.0, 1.0);

        var renderObject11 = new TestRenderObject();
        var renderObject21 = new TestRenderObject();
        renderObject1.Add(renderObject11);
        renderObject1.PaintTransform = Matrix4.TranslationValues(8.0, 16.0, 32.0);
        renderObject2.Add(renderObject21);
        renderObject2.PaintTransform = Matrix4.TranslationValues(32.0, 64.0, 128.0);

        Assert.Equal(
            Matrix4.TranslationValues((8 - 32) * 9.0, (16 - 64) * 4.0, 32.0 - 128.0),
            renderObject11.GetTransformTo(renderObject21));
        // Turn one of the paint transforms into a singular matrix and getTransformTo
        // should return Matrix4.zero().
        renderObject0.PaintTransform = new Matrix4(
            1.0,
            1.0,
            1.0,
            1.0,
            2.0,
            2.0,
            2.0,
            2.0,
            3.0,
            3.0,
            3.0,
            3.0,
            4.0,
            4.0,
            4.0,
            4.0);
        // Not a full rank matrix, so it has to be singular.
        Assert.Equal(Matrix4.Zero(), renderObject11.GetTransformTo(renderObject21));
    }

    [Fact(DisplayName = "PaintingContext.pushClipRect reuses the layer")]
    public void PaintingContextPushClipRectReusesTheLayer()
    {
        TestPaintingContextLayerReuse<ClipRectLayer>((painter, context, offset, oldLayer) => context.PushClipRect(
            true,
            offset,
            Rect.Zero,
            painter,
            oldLayer: (ClipRectLayer?)oldLayer));
    }

    [Fact(DisplayName = "PaintingContext.pushClipRRect reuses the layer")]
    public void PaintingContextPushClipRRectReusesTheLayer()
    {
        TestPaintingContextLayerReuse<ClipRRectLayer>((painter, context, offset, oldLayer) => context.PushClipRRect(
            true,
            offset,
            Rect.Zero,
            RRect.FromRectAndRadius(Rect.Zero, Radius.Circular(1.0)),
            painter,
            oldLayer: (ClipRRectLayer?)oldLayer));
    }

    [Fact(DisplayName = "PaintingContext.pushClipRSuperellipse reuses the layer")]
    public void PaintingContextPushClipRSuperellipseReusesTheLayer()
    {
        TestPaintingContextLayerReuse<ClipRSuperellipseLayer>((painter, context, offset,
            oldLayer) => context.PushClipRSuperellipse(
            true,
            offset,
            Rect.Zero,
            RSuperellipse.FromRectAndRadius(Rect.Zero, Radius.Circular(1.0)),
            painter,
            oldLayer: (ClipRSuperellipseLayer?)oldLayer));
    }

    [Fact(DisplayName = "PaintingContext.pushClipPath reuses the layer")]
    public void PaintingContextPushClipPathReusesTheLayer()
    {
        TestPaintingContextLayerReuse<ClipPathLayer>((painter, context, offset, oldLayer) => context.PushClipPath(
            true,
            offset,
            Rect.Zero,
            new Path(),
            painter,
            oldLayer: (ClipPathLayer?)oldLayer));
    }

    [Fact(DisplayName = "PaintingContext.pushColorFilter reuses the layer")]
    public void PaintingContextPushColorFilterReusesTheLayer()
    {
        TestPaintingContextLayerReuse<ColorFilterLayer>((painter, context, offset, oldLayer) => context.PushColorFilter(
            offset,
            new ColorFilter.Mode(Color.FromRGBO(0, 0, 0, 1.0), BlendMode.Clear),
            painter,
            oldLayer: (ColorFilterLayer?)oldLayer));
    }

    [Fact(DisplayName = "RenderObject.dispose sets debugDisposed to true")]
    public void RenderObjectDisposeSetsDebugDisposedToTrue()
    {
        var renderObject = new TestRenderObject();
        Assert.False(renderObject.DebugDisposed);
        renderObject.Dispose();
        Assert.True(renderObject.DebugDisposed);
        Assert.Contains("DISPOSED", renderObject.ToStringShort());
    }

    [Fact(DisplayName = "RenderObject.dispose null the layer on repaint boundaries")]
    public void RenderObjectDisposeNullTheLayerOnRepaintBoundaries()
    {
        var renderObject = new TestRenderObject(allowPaintBounds: true);
        // Force a layer to get set.
        renderObject.RepaintBoundary = true;
        PaintingContext.RepaintCompositedChild(renderObject, debugAlsoPaintedParent: true);
        Assert.IsAssignableFrom<OffsetLayer>(renderObject.DebugLayer);

        // Dispose with repaint boundary still being true.
        renderObject.Dispose();
        Assert.Null(renderObject.DebugLayer);
    }

    [Fact(DisplayName = "RenderObject.dispose nulls the layer on non-repaint boundaries")]
    public void RenderObjectDisposeNullsTheLayerOnNonRepaintBoundaries()
    {
        var renderObject = new TestRenderObject(allowPaintBounds: true);
        // Force a layer to get set.
        renderObject.RepaintBoundary = true;
        PaintingContext.RepaintCompositedChild(renderObject, debugAlsoPaintedParent: true);

        // Dispose with repaint boundary being false.
        renderObject.RepaintBoundary = false;
        renderObject.Dispose();
        Assert.Null(renderObject.DebugLayer);
    }

    [DebugOnlyFact(DisplayName =
        "Change isRepaintBoundary after both markNeedsCompositedLayerUpdate and markNeedsPaint")]
    public void ChangeIsRepaintBoundaryAfterBothMarkNeedsCompositedLayerUpdateAndMarkNeedsPaint()
    {
        List<FlutterErrorDetails>? caughtErrors = null;
        TestRenderingFlutterBinding.Instance.OnErrors =
            () => caughtErrors = TestRenderingFlutterBinding.Instance.TakeAllFlutterErrorDetails().ToList();
        var @object = new TestRenderObject(allowPaintBounds: true);
        @object.RepaintBoundary = true;
        @object.Attach(TestRenderingFlutterBinding.Instance.PipelineOwner);
        @object.Layout(BoxConstraints.TightForFinite());
        PaintingContext.RepaintCompositedChild(@object, debugAlsoPaintedParent: true);

        @object.MarkNeedsCompositedLayerUpdate();
        @object.MarkNeedsPaint();
        @object.RepaintBoundary = false;
        @object.MarkNeedsCompositingBitsUpdate();
        TestRenderingFlutterBinding.Instance.PumpCompleteFrame();
        Assert.Null(caughtErrors);
    }

    [DebugOnlyFact(DisplayName = "ContainerParentDataMixin asserts parentData type")]
    public void ContainerParentDataMixinAssertsParentDataType()
    {
        TestRenderObject renderObject = new TestRenderObjectWithoutSetupParentData();
        var child = new TestRenderObject();
        AssertionError error1 = Assert.ThrowsAny<AssertionError>(() => renderObject.Add(child));
        Assert.Contains(
            "A child of TestRenderObjectWithoutSetupParentData has parentData of type ParentData, "
                + "which does not conform to TestRenderObjectParentData. Class using ContainerRenderObjectMixin "
                + "should override setupParentData() to set parentData to type TestRenderObjectParentData.",
            error1.ToString());
    }

    [Fact(DisplayName = "PictureRecorder getter")]
    public void PictureRecorderGetter()
    {
        var context = new PaintingContext(new ContainerLayer(), Rect.Zero);
        Assert.True(context.Recorder.IsRecording);
    }

    private static void TestPaintingContextLayerReuse<L>(
        Func<PaintingContextCallback, PaintingContext, Offset, Layer?, Layer?> painter)
    {
        var box = new TestCustomLayerBox(painter);
        Layout(box, phase: EnginePhase.Paint);

        // Force a repaint. Otherwise, pumpFrame is a noop.
        box.MarkNeedsPaint();
        PumpFrame(phase: EnginePhase.Paint);
        Assert.Equal(2, box.PaintedLayers.Count);
        Assert.IsAssignableFrom<L>(box.PaintedLayers[0]);
        Assert.Same(box.PaintedLayers[1], box.PaintedLayers[0]);
    }

    private sealed class TestCustomLayerBox : RenderBox
    {
        public Func<PaintingContextCallback, PaintingContext, Offset, Layer?, Layer?> Painter { get; }

        public List<Layer> PaintedLayers { get; } = [];

        public TestCustomLayerBox(Func<PaintingContextCallback, PaintingContext, Offset, Layer?, Layer?> painter)
        {
            Painter = painter;
        }

        public override bool IsRepaintBoundary => false;

        protected override void PerformLayout()
        {
            Size = Constraints.Smallest;
        }

        public override void Paint(PaintingContext context, Offset offset)
        {
            Layer paintedLayer = Painter(base.Paint, context, offset, Layer)!;
            PaintedLayers.Add(paintedLayer);
            Layer = (ContainerLayer)paintedLayer;
        }
    }

    // Dart mixins: ContainerParentDataMixin
    private sealed class TestParentData : ParentData, IContainerParentDataMixin<RenderBox>
    {
        private readonly ContainerParentDataMixin<RenderBox> _siblings = new();

        public RenderBox? previousSibling
        {
            get => _siblings.previousSibling;
            set => _siblings.previousSibling = value;
        }

        public RenderBox? nextSibling
        {
            get => _siblings.nextSibling;
            set => _siblings.nextSibling = value;
        }

        public override void Detach()
        {
            _siblings.Detach();
            base.Detach();
        }
    }

    // Dart mixins: ContainerParentDataMixin
    private sealed class TestRenderObjectParentData : ParentData, IContainerParentDataMixin<TestRenderObject>
    {
        private readonly ContainerParentDataMixin<TestRenderObject> _siblings = new();

        public TestRenderObject? previousSibling
        {
            get => _siblings.previousSibling;
            set => _siblings.previousSibling = value;
        }

        public TestRenderObject? nextSibling
        {
            get => _siblings.nextSibling;
            set => _siblings.nextSibling = value;
        }

        public override void Detach()
        {
            _siblings.Detach();
            base.Detach();
        }
    }

    // Dart mixins: ContainerRenderObjectMixin
    private class TestRenderObject : RenderObject
    {
        private readonly ContainerRenderObjectMixin<TestRenderObject, TestRenderObjectParentData> _children;

        public int ChildCount => _children.ChildCount;

        public TestRenderObject? FirstChild => _children.FirstChild;

        public TestRenderObject? LastChild => _children.LastChild;

        public TestRenderObject? ChildAfter(TestRenderObject child) => _children.ChildAfter(child);

        public TestRenderObject? ChildBefore(TestRenderObject child) => _children.ChildBefore(child);

        public void Add(TestRenderObject child) => _children.Add(child);

        public void AddAll(List<TestRenderObject>? children) => _children.AddAll(children);

        public void Remove(TestRenderObject child) => _children.Remove(child);

        public override void VisitChildren(Action<RenderObject> visitor) => _children.VisitChildren(visitor);

        public bool AllowPaintBounds { get; }

        public bool RepaintBoundary { get; set; }

        public override bool IsRepaintBoundary => RepaintBoundary;

        public Matrix4 PaintTransform { get; set; } = Matrix4.Identity();

        public int DescribeSemanticsConfigurationCallCount { get; set; } = 0;

        public TestRenderObject(bool allowPaintBounds = false)
        {
            _children = new ContainerRenderObjectMixin<TestRenderObject, TestRenderObjectParentData>(this);
            AllowPaintBounds = allowPaintBounds;
        }

        protected override void DebugAssertDoesMeetConstraints()
        {
        }

        public override Rect PaintBounds
        {
            get
            {
                Assert.True(AllowPaintBounds);
                // For some tests, this should not get called.
                return Rect.Zero;
            }
        }

        public override void ApplyPaintTransform(RenderObject child, Matrix4 transform)
        {
            base.ApplyPaintTransform(child, transform);
            transform.Multiply(PaintTransform);
        }

        public override void SetupParentData(RenderObject child)
        {
            if (child.parentData is not TestRenderObjectParentData)
            {
                child.parentData = new TestRenderObjectParentData();
            }
        }

        protected override void PerformLayout()
        {
        }

        protected override void PerformResize()
        {
        }

        protected override Rect SemanticBounds => Rect.FromLTWH(0.0, 0.0, 10.0, 20.0);

        protected override void DescribeSemanticsConfiguration(SemanticsConfiguration config)
        {
            base.DescribeSemanticsConfiguration(config);
            config.IsSemanticBoundary = true;
            DescribeSemanticsConfigurationCallCount++;
        }
    }

    private sealed class TestRenderObjectWithoutSetupParentData : TestRenderObject
    {
        public override void SetupParentData(RenderObject child)
        {
            // Use a mismatched parent data type.
            if (child.parentData is not ParentData)
            {
                child.parentData = new ParentData();
            }
        }
    }

    private sealed class TestThrowingRenderObject : RenderObject
    {
        protected override void PerformLayout()
        {
            throw new FlutterError("TestThrowingRenderObject does not support performLayout.");
        }

        protected override void DebugAssertDoesMeetConstraints()
        {
        }

        public override Rect PaintBounds
        {
            get
            {
                Assert.True(false);
                // The test shouldn't call this.
                return Rect.Zero;
            }
        }

        protected override void PerformResize()
        {
        }

        protected override Rect SemanticBounds
        {
            get
            {
                Assert.True(false);
                // The test shouldn't call this.
                return Rect.Zero;
            }
        }
    }

    private sealed class TestPipelineOwner : PipelineOwner
    {
        public IEnumerable<RenderObject> NeedLayout => NodesNeedingLayout;

        public IEnumerable<RenderObject> NeedPaint => NodesNeedingPaint;
    }
}
