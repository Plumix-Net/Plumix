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

// Dart parity source: flutter/packages/flutter/test/rendering/sliver_fixed_extent_layout_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliverFixedExtentLayoutUpstreamDartParityTests : UpstreamDartTestBase
{
    private const double GenericItemExtent = 600.0;

    private const double ExtraValueToNotHaveRoundingIssues = 1e-10;

    private const double ExtraValueToHaveRoundingIssues = 1e-11;

    [Fact(DisplayName = "getMaxChildIndexForScrollOffset should be 0 when offset is 0")]
    public void ShouldBe0WhenOffsetIs0()
    {
        int actual = TestGetMaxChildIndexForScrollOffset(0.0, GenericItemExtent);
        Assert.Equal(0, actual);
    }

    [Fact(DisplayName = "getMaxChildIndexForScrollOffset should be 0 when offset is equal to item extent")]
    public void ShouldBe0WhenOffsetIsEqualToItemExtent()
    {
        int actual = TestGetMaxChildIndexForScrollOffset(GenericItemExtent, GenericItemExtent);
        Assert.Equal(0, actual);
    }

    [Fact(DisplayName = "getMaxChildIndexForScrollOffset should be 1 when offset is greater than item extent")]
    public void ShouldBe1WhenOffsetIsGreaterThanItemExtent()
    {
        int actual = TestGetMaxChildIndexForScrollOffset(GenericItemExtent + 1.0, GenericItemExtent);
        Assert.Equal(1, actual);
    }

    [Fact(DisplayName = "getMaxChildIndexForScrollOffset should be 1 when offset is slightly greater than item extent")]
    public void ShouldBe1WhenOffsetIsSlightlyGreaterThanItemExtent()
    {
        int actual = TestGetMaxChildIndexForScrollOffset(
            GenericItemExtent + ExtraValueToNotHaveRoundingIssues,
            GenericItemExtent);
        Assert.Equal(1, actual);
    }

    [Fact(DisplayName =
        "getMaxChildIndexForScrollOffset should be 4 when offset is four times and a half greater than item extent")]
    public void ShouldBe4WhenOffsetIsFourTimesAndAHalfGreaterThanItemExtent()
    {
        int actual = TestGetMaxChildIndexForScrollOffset(GenericItemExtent * 4.5, GenericItemExtent);
        Assert.Equal(4, actual);
    }

    [Fact(DisplayName = "getMaxChildIndexForScrollOffset should be 5 when offset is 6 times greater than item extent")]
    public void ShouldBe5WhenOffsetIs6TimesGreaterThanItemExtent()
    {
        const double anotherGenericItemExtent = 414.0;
        int actual = TestGetMaxChildIndexForScrollOffset(anotherGenericItemExtent * 6.0, anotherGenericItemExtent);
        Assert.Equal(5, actual);
    }

    [Fact(DisplayName =
        "getMaxChildIndexForScrollOffset should be 5 when offset is 6 times greater than a specific item "
        + "extent where the division will return more than 13 zero decimals")]
    public void ShouldBe5WhenOffsetIs6TimesGreaterThanASpecificItemExtentWhereTheDivisionWillRet()
    {
        const double itemExtentSpecificForAProblematicScreenSize = 411.42857142857144;
        int actual = TestGetMaxChildIndexForScrollOffset(
            itemExtentSpecificForAProblematicScreenSize * 6.0 + ExtraValueToHaveRoundingIssues,
            itemExtentSpecificForAProblematicScreenSize);
        Assert.Equal(5, actual);
    }

    [Fact(DisplayName = "getMaxChildIndexForScrollOffset should be 0 when offset is a bit greater than item extent")]
    public void ShouldBe0WhenOffsetIsABitGreaterThanItemExtent()
    {
        int actual = TestGetMaxChildIndexForScrollOffset(
            GenericItemExtent + ExtraValueToHaveRoundingIssues,
            GenericItemExtent);
        Assert.Equal(0, actual);
    }

    [Fact(DisplayName = "Implements paintsChild correctly")]
    public void ImplementsPaintsChildCorrectly()
    {
        List<RenderBox> children =
        [
            new RenderSizedBox(new Size(400.0, 100.0)),
            new RenderSizedBox(new Size(400.0, 100.0)),
            new RenderSizedBox(new Size(400.0, 100.0)),
        ];
        var childManager = new TestRenderSliverBoxChildManager(children: children);
        var root = new RenderViewport(
            crossAxisDirection: AxisDirection.Right,
            offset: ViewportOffset.Zero(),
            scrollCacheExtent: ScrollCacheExtent.Pixels(0.0),
            children: [childManager.CreateRenderSliverFillViewport()]);
        Layout(root);
        Assert.IsAssignableFrom<RenderSliverMultiBoxAdaptor>(children[0].Parent);

        var parent = (RenderSliverMultiBoxAdaptor)children[0].Parent!;
        Assert.True(parent.PaintsChild(children[0]));
        Assert.False(parent.PaintsChild(children[1]));
        Assert.False(parent.PaintsChild(children[2]));

        root.Offset = ViewportOffset.Fixed(600.0);
        PumpFrame();
        Assert.False(parent.PaintsChild(children[0]));
        Assert.True(parent.PaintsChild(children[1]));
        Assert.False(parent.PaintsChild(children[2]));

        root.Offset = ViewportOffset.Fixed(1200.0);
        PumpFrame();
        Assert.False(parent.PaintsChild(children[0]));
        Assert.False(parent.PaintsChild(children[1]));
        Assert.True(parent.PaintsChild(children[2]));
    }

    private static int TestGetMaxChildIndexForScrollOffset(double scrollOffset, double itemExtent)
    {
        var renderSliver = new TestRenderSliverFixedExtentBoxAdaptor(itemExtent: itemExtent);
        return renderSliver.GetMaxChildIndexForScrollOffset(scrollOffset, itemExtent);
    }

    private sealed class TestRenderSliverBoxChildManager : IRenderSliverBoxChildManager
    {
        private RenderSliverMultiBoxAdaptor? _renderObject;

        public List<RenderBox> Children { get; set; }

        private int? _currentlyUpdatingChildIndex;

        public TestRenderSliverBoxChildManager(List<RenderBox> children)
        {
            Children = children;
        }

        public RenderSliverFillViewport CreateRenderSliverFillViewport()
        {
            Assert.True(_renderObject == null);
            _renderObject = new RenderSliverFillViewport(childManager: this);
            return (RenderSliverFillViewport)_renderObject!;
        }

        public RenderSliverFixedExtentList CreateRenderSliverFixedExtentList(double itemExtent)
        {
            Assert.True(_renderObject == null);
            _renderObject = new RenderSliverFixedExtentList(childManager: this, itemExtent: itemExtent);
            return (RenderSliverFixedExtentList)_renderObject!;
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
                _renderObject!.Insert(Children[index], after: after);
            }
            finally
            {
                _currentlyUpdatingChildIndex = null;
            }
        }

        public void RemoveChild(RenderBox child)
        {
            _renderObject!.Remove(child);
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

    private sealed class TestRenderSliverFixedExtentBoxAdaptor : RenderSliverFixedExtentBoxAdaptor
    {
        private readonly double _itemExtent;

        public TestRenderSliverFixedExtentBoxAdaptor(
            double itemExtent) : base(childManager: new TestRenderSliverBoxChildManager(children: []))
        {
            _itemExtent = itemExtent;
        }

        public override int GetMaxChildIndexForScrollOffset(double scrollOffset, double itemExtent)
        {
            return base.GetMaxChildIndexForScrollOffset(scrollOffset, itemExtent);
        }

        public override double? ItemExtent => _itemExtent;
    }
}
