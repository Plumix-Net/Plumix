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

// Dart parity source: flutter/packages/flutter/test/rendering/slivers_block_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RenderingSliversBlockUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "SliverList - no zero scroll offset correction")]
    public void SliverListNoZeroScrollOffsetCorrection()
    {
        RenderSliverList inner = null!;
        RenderBox a = null!;
        var childManager = new TestRenderSliverBoxChildManager(
            children:
            [
                a = new RenderSizedBox(new Size(100.0, 400.0)),
                new RenderSizedBox(new Size(100.0, 400.0)),
                new RenderSizedBox(new Size(100.0, 400.0)),
                new RenderSizedBox(new Size(100.0, 400.0)),
                new RenderSizedBox(new Size(100.0, 400.0)),
            ]);
        var root = new RenderViewport(
            crossAxisDirection: AxisDirection.Right,
            offset: ViewportOffset.Zero(),
            children: [inner = childManager.CreateRenderObject()]);
        Layout(root);

        var parentData = (SliverMultiBoxAdaptorParentData)a.parentData!;
        parentData.LayoutOffset = 0.001;

        root.Offset = ViewportOffset.Fixed(900.0);
        PumpFrame();

        root.Offset = ViewportOffset.Fixed(0.0);
        PumpFrame();

        Assert.Null(inner.Geometry?.ScrollOffsetCorrection);
    }

    [Fact(DisplayName = "SliverList - no correction when tiny double precision error")]
    public void SliverListNoCorrectionWhenTinyDoublePrecisionError()
    {
        RenderSliverList inner = null!;
        RenderBox a = null!;
        var childManager = new TestRenderSliverBoxChildManager(
            children:
            [
                a = new RenderSizedBox(new Size(100.0, 400.0)),
                new RenderSizedBox(new Size(100.0, 400.0)),
                new RenderSizedBox(new Size(100.0, 400.0)),
                new RenderSizedBox(new Size(100.0, 400.0)),
                new RenderSizedBox(new Size(100.0, 400.0)),
            ]);
        inner = childManager.CreateRenderObject();
        var root = new RenderViewport(
            crossAxisDirection: AxisDirection.Right,
            offset: ViewportOffset.Zero(),
            children: [inner]);
        Layout(root);

        var parentData = (SliverMultiBoxAdaptorParentData)a.parentData!;
        // Simulate double precision error.
        parentData.LayoutOffset = -0.0000000000001;

        root.Offset = ViewportOffset.Fixed(900.0);
        PumpFrame();

        var spy = new ViewportOffsetSpy(0.0);
        root.Offset = spy;
        PumpFrame();

        Assert.False(spy.Corrected);
    }

    private sealed class TestRenderSliverBoxChildManager : IRenderSliverBoxChildManager
    {
        private RenderSliverList _renderObject = null!;

        public List<RenderBox> Children { get; set; }

        private int? _currentlyUpdatingChildIndex;

        public TestRenderSliverBoxChildManager(List<RenderBox> children)
        {
            Children = children;
        }

        public RenderSliverList CreateRenderObject()
        {
            _renderObject = new RenderSliverList(childManager: this);
            return _renderObject;
        }

        public void CreateChild(int index, RenderBox? after)
        {
            if (index < 0 || index >= Children.Count)
            {
                return;
            }
            try
            {
                _currentlyUpdatingChildIndex = index;
                _renderObject.Insert(Children[index], after: after);
            }
            finally
            {
                _currentlyUpdatingChildIndex = null;
            }
        }

        public void RemoveChild(RenderBox child)
        {
            _renderObject.Remove(child);
        }

        public double EstimateMaxScrollOffset(
            SliverConstraints constraints,
            int? firstIndex = null,
            int? lastIndex = null,
            double? leadingScrollOffset = null,
            double? trailingScrollOffset = null)
        {
            Assert.True(lastIndex! >= firstIndex!);
            return Children.Count * (trailingScrollOffset!.Value - leadingScrollOffset!.Value) / (
                lastIndex!.Value - firstIndex!.Value + 1);
        }

        public int ChildCount => Children.Count;

        public void DidAdoptChild(RenderBox child)
        {
            Assert.True(_currentlyUpdatingChildIndex != null);
            var childParentData = (SliverMultiBoxAdaptorParentData)child.parentData!;
            childParentData.Index = _currentlyUpdatingChildIndex;
        }

        public void SetDidUnderflow(bool value)
        {
        }
    }

    private sealed class ViewportOffsetSpy : ViewportOffset
    {
        private double _pixels;

        public bool Corrected { get; set; } = false;

        public ViewportOffsetSpy(double pixels)
        {
            _pixels = pixels;
        }

        public override double Pixels => _pixels;

        public override bool HasPixels => true;

        public override bool ApplyViewportDimension(double viewportDimension) => true;

        public override bool ApplyContentDimensions(double minScrollExtent, double maxScrollExtent) => true;

        public override void CorrectBy(double correction)
        {
            _pixels += correction;
            Corrected = true;
        }

        public override void JumpTo(double pixels)
        {
        }

        public override Task AnimateTo(double to, TimeSpan duration, Curve? curve) => Task.CompletedTask;

        public override ScrollDirection UserScrollDirection => ScrollDirection.Idle;

        public override bool AllowImplicitScrolling => false;
    }
}
