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

// Dart parity source: flutter/packages/flutter/test/rendering/pipeline_owner_tree_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PipelineOwnerTreeUpstreamDartParityTests : UpstreamDartTestBase
{
    private readonly FlutterExceptionHandler _presentError = FlutterError.PresentError;

    public PipelineOwnerTreeUpstreamDartParityTests()
    {
        FlutterError.PresentError = details => throw (Exception)details.Exception;
    }

    public override void Dispose()
    {
        FlutterError.PresentError = _presentError;
        base.Dispose();
    }

    [Fact(DisplayName = "parent's render objects are laid out before child's render objects")]
    public void ParentsRenderObjectsAreLaidOutBeforeChildsRenderObjects()
    {
        var manifold = new TestPipelineManifold();
        List<string> log = [];

        var rootRenderObject = new TestRenderObject(onLayout: () => log.Add("layout parent"));
        var root = new PipelineOwner();
        root.RootNode = rootRenderObject;
        rootRenderObject.ScheduleInitialLayout();

        var childRenderObject = new TestRenderObject(onLayout: () => log.Add("layout child"));
        var child = new PipelineOwner();
        child.RootNode = childRenderObject;
        childRenderObject.ScheduleInitialLayout();

        root.AdoptChild(child);
        root.Attach(manifold);
        Assert.Empty(log);

        root.FlushLayout();
        Assert.Equal((string[])["layout parent", "layout child"], log);
    }

    [DebugOnlyFact(DisplayName = "child cannot dirty parent's render object during flushLayout")]
    public void ChildCannotDirtyParentsRenderObjectDuringFlushLayout()
    {
        var manifold = new TestPipelineManifold();

        var rootRenderObject = new TestRenderObject();
        var root = new PipelineOwner();
        root.RootNode = rootRenderObject;
        rootRenderObject.ScheduleInitialLayout();

        bool childLayoutExecuted = false;
        var childRenderObject = new TestRenderObject(onLayout: () =>
        {
            childLayoutExecuted = true;
            Assert.ThrowsAny<FlutterError>(() => rootRenderObject.MarkNeedsLayout());
        });
        var child = new PipelineOwner();
        child.RootNode = childRenderObject;
        childRenderObject.ScheduleInitialLayout();

        root.AdoptChild(child);
        root.Attach(manifold);

        root.FlushLayout();
        Assert.True(childLayoutExecuted);
    }

    [DebugOnlyFact(DisplayName = "child paint cannot dirty parent's render object")]
    public void ChildPaintCannotDirtyParentsRenderObject()
    {
        var manifold = new TestPipelineManifold();

        var rootRenderObject = new TestRenderObject();
        var root = new PipelineOwner();
        root.RootNode = rootRenderObject;
        var rootLayer = new OffsetLayer();
        rootLayer.Attach(rootRenderObject);
        rootRenderObject.ScheduleInitialLayout();
        rootRenderObject.ScheduleInitialPaint(rootLayer);

        bool childPaintExecuted = false;
        var childRenderObject = new TestRenderObject(onPaint: () =>
        {
            childPaintExecuted = true;
            Assert.ThrowsAny<AssertionError>(() => rootRenderObject.MarkNeedsPaint());
        });
        var child = new PipelineOwner();
        child.RootNode = childRenderObject;
        var childLayer = new OffsetLayer();
        childLayer.Attach(childRenderObject);
        childRenderObject.ScheduleInitialLayout();
        childRenderObject.ScheduleInitialPaint(childLayer);

        root.AdoptChild(child);
        root.Attach(manifold);
        root.FlushLayout();
        // Can't paint with invalid layout.
        root.FlushPaint();
        Assert.True(childPaintExecuted);
    }

    [Fact(DisplayName = "child cannot mark parent's render object dirty during flushSemantics")]
    public void ChildCannotMarkParentsRenderObjectDirtyDuringFlushSemantics()
    {
        var manifold = new TestPipelineManifold();
        manifold.SemanticsEnabled = true;

        var rootRenderObject = new TestRenderObject();
        var root = new PipelineOwner(
            onSemanticsOwnerCreated: () => rootRenderObject.ScheduleInitialSemantics(),
            onSemanticsUpdate: update => { });
        root.RootNode = rootRenderObject;

        bool childSemanticsCalled = false;
        var childRenderObject = new TestRenderObject(onSemantics: () =>
        {
            childSemanticsCalled = true;
            rootRenderObject.MarkNeedsSemanticsUpdate();
        });
        var child = new PipelineOwner(
            onSemanticsOwnerCreated: () => childRenderObject.ScheduleInitialSemantics(),
            onSemanticsUpdate: update => { });
        child.RootNode = childRenderObject;

        root.AdoptChild(child);
        root.Attach(manifold);
        rootRenderObject.Layout(BoxConstraints.Unbounded);
        childRenderObject.Layout(BoxConstraints.Unbounded);
        rootRenderObject.MarkNeedsSemanticsUpdate();
        childRenderObject.MarkNeedsSemanticsUpdate();
        root.FlushSemantics();

        Assert.True(childSemanticsCalled);
    }

    [Fact(DisplayName = "when manifold enables semantics all PipelineOwners in tree create SemanticsOwner")]
    public void WhenManifoldEnablesSemanticsAllPipelineOwnersInTreeCreateSemanticsOwner()
    {
        var manifold = new TestPipelineManifold();

        int rootOnSemanticsOwnerCreatedCount = 0;
        int rootOnSemanticsOwnerDisposed = 0;
        var root = new PipelineOwner(
            onSemanticsOwnerCreated: () => rootOnSemanticsOwnerCreatedCount++,
            onSemanticsUpdate: update => { },
            onSemanticsOwnerDisposed: () => rootOnSemanticsOwnerDisposed++);

        int childOnSemanticsOwnerCreatedCount = 0;
        int childOnSemanticsOwnerDisposed = 0;
        var child = new PipelineOwner(
            onSemanticsOwnerCreated: () => childOnSemanticsOwnerCreatedCount++,
            onSemanticsUpdate: update => { },
            onSemanticsOwnerDisposed: () => childOnSemanticsOwnerDisposed++);

        root.AdoptChild(child);
        root.Attach(manifold);
        Assert.Equal(0, rootOnSemanticsOwnerCreatedCount);
        Assert.Equal(0, childOnSemanticsOwnerCreatedCount);
        Assert.Equal(0, rootOnSemanticsOwnerDisposed);
        Assert.Equal(0, childOnSemanticsOwnerDisposed);
        Assert.Null(root.SemanticsOwner);
        Assert.Null(child.SemanticsOwner);

        manifold.SemanticsEnabled = true;

        Assert.Equal(1, rootOnSemanticsOwnerCreatedCount);
        Assert.Equal(1, childOnSemanticsOwnerCreatedCount);
        Assert.Equal(0, rootOnSemanticsOwnerDisposed);
        Assert.Equal(0, childOnSemanticsOwnerDisposed);
        Assert.NotNull(root.SemanticsOwner);
        Assert.NotNull(child.SemanticsOwner);

        manifold.SemanticsEnabled = false;

        Assert.Equal(1, rootOnSemanticsOwnerCreatedCount);
        Assert.Equal(1, childOnSemanticsOwnerCreatedCount);
        Assert.Equal(1, rootOnSemanticsOwnerDisposed);
        Assert.Equal(1, childOnSemanticsOwnerDisposed);
        Assert.Null(root.SemanticsOwner);
        Assert.Null(child.SemanticsOwner);
    }

    [Fact(DisplayName =
        "when manifold enables semantics all PipelineOwners in tree that did not have a SemanticsOwner create one")]
    public void WhenManifoldEnablesSemanticsAllPipelineOwnersInTreeThatDidNotHaveASemanticsOwner()
    {
        var manifold = new TestPipelineManifold();

        int rootOnSemanticsOwnerCreatedCount = 0;
        int rootOnSemanticsOwnerDisposed = 0;
        var root = new PipelineOwner(
            onSemanticsOwnerCreated: () => rootOnSemanticsOwnerCreatedCount++,
            onSemanticsUpdate: update => { },
            onSemanticsOwnerDisposed: () => rootOnSemanticsOwnerDisposed++);

        int childOnSemanticsOwnerCreatedCount = 0;
        int childOnSemanticsOwnerDisposed = 0;
        var child = new PipelineOwner(
            onSemanticsOwnerCreated: () => childOnSemanticsOwnerCreatedCount++,
            onSemanticsUpdate: update => { },
            onSemanticsOwnerDisposed: () => childOnSemanticsOwnerDisposed++);

        root.AdoptChild(child);
        root.Attach(manifold);

        SemanticsHandle childSemantics = child.EnsureSemantics();
        Assert.Equal(0, rootOnSemanticsOwnerCreatedCount);
        Assert.Equal(1, childOnSemanticsOwnerCreatedCount);
        Assert.Equal(0, rootOnSemanticsOwnerDisposed);
        Assert.Equal(0, childOnSemanticsOwnerDisposed);
        Assert.Null(root.SemanticsOwner);
        Assert.NotNull(child.SemanticsOwner);

        manifold.SemanticsEnabled = true;

        Assert.Equal(1, rootOnSemanticsOwnerCreatedCount);
        Assert.Equal(1, childOnSemanticsOwnerCreatedCount);
        Assert.Equal(0, rootOnSemanticsOwnerDisposed);
        Assert.Equal(0, childOnSemanticsOwnerDisposed);
        Assert.NotNull(root.SemanticsOwner);
        Assert.NotNull(child.SemanticsOwner);

        manifold.SemanticsEnabled = false;

        Assert.Equal(1, rootOnSemanticsOwnerCreatedCount);
        Assert.Equal(1, childOnSemanticsOwnerCreatedCount);
        Assert.Equal(1, rootOnSemanticsOwnerDisposed);
        Assert.Equal(0, childOnSemanticsOwnerDisposed);
        Assert.Null(root.SemanticsOwner);
        Assert.NotNull(child.SemanticsOwner);

        childSemantics.Dispose();

        Assert.Equal(1, rootOnSemanticsOwnerCreatedCount);
        Assert.Equal(1, childOnSemanticsOwnerCreatedCount);
        Assert.Equal(1, rootOnSemanticsOwnerDisposed);
        Assert.Equal(1, childOnSemanticsOwnerDisposed);
        Assert.Null(root.SemanticsOwner);
        Assert.Null(child.SemanticsOwner);
    }

    private sealed class TestPipelineManifold : ChangeNotifier, PipelineManifold
    {
        public int RequestVisualUpdateCount { get; set; } = 0;

        private bool _semanticsEnabled = false;

        public void RequestVisualUpdate()
        {
            RequestVisualUpdateCount++;
        }

        public bool SemanticsEnabled
        {
            get => _semanticsEnabled;
            set
            {
                if (value == _semanticsEnabled)
                {
                    return;
                }
                _semanticsEnabled = value;
                NotifyListeners();
            }
        }
    }

    private sealed class TestRenderObject : RenderObject
    {
        public Action? OnLayout { get; }

        public Action? OnPaint { get; }

        public Action? OnSemantics { get; }

        public TestRenderObject(Action? onLayout = null, Action? onPaint = null, Action? onSemantics = null)
        {
            OnLayout = onLayout;
            OnPaint = onPaint;
            OnSemantics = onSemantics;
        }

        public override bool IsRepaintBoundary => true;

        protected override void DebugAssertDoesMeetConstraints()
        {
        }

        public override Rect PaintBounds => Rect.Zero;

        protected override void PerformLayout()
        {
            OnLayout?.Invoke();
        }

        public override void Paint(PaintingContext context, Offset offset)
        {
            OnPaint?.Invoke();
        }

        protected override void DescribeSemanticsConfiguration(SemanticsConfiguration config)
        {
            OnSemantics?.Invoke();
        }

        protected override void PerformResize()
        {
        }

        protected override Rect SemanticBounds => Rect.Zero;
    }
}
