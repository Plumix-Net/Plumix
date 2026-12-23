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

// Dart parity source: flutter/packages/flutter/test/widgets/custom_single_child_layout_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CustomSingleChildLayoutUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Control test for CustomSingleChildLayout")]
    public void ControlTestForCustomSingleChildLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TestSingleChildLayoutDelegate();
        tester.PumpWidget(BuildFrame(@delegate));

        Assert.Equal(0.0, @delegate.ConstraintsFromGetSize.MinWidth);
        Assert.Equal(800.0, @delegate.ConstraintsFromGetSize.MaxWidth);
        Assert.Equal(0.0, @delegate.ConstraintsFromGetSize.MinHeight);
        Assert.Equal(600.0, @delegate.ConstraintsFromGetSize.MaxHeight);

        Assert.Equal(0.0, @delegate.ConstraintsFromGetConstraintsForChild!.Value.MinWidth);
        Assert.Equal(800.0, @delegate.ConstraintsFromGetConstraintsForChild!.Value.MaxWidth);
        Assert.Equal(0.0, @delegate.ConstraintsFromGetConstraintsForChild!.Value.MinHeight);
        Assert.Equal(600.0, @delegate.ConstraintsFromGetConstraintsForChild!.Value.MaxHeight);

        Assert.Equal(200.0, @delegate.SizeFromGetPositionForChild.Width);
        Assert.Equal(300.0, @delegate.SizeFromGetPositionForChild.Height);

        Assert.Equal(150.0, @delegate.ChildSizeFromGetPositionForChild.Width);
        Assert.Equal(400.0, @delegate.ChildSizeFromGetPositionForChild.Height);
    }

    [Fact(DisplayName = "Test SingleChildDelegate shouldRelayout method")]
    public void TestSingleChildDelegateShouldRelayoutMethod()
    {
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TestSingleChildLayoutDelegate();
        tester.PumpWidget(BuildFrame(@delegate));

        // Layout happened because the delegate was set.
        Assert.NotNull(@delegate.ConstraintsFromGetConstraintsForChild);
        // i.e. layout happened
        Assert.False(@delegate.ShouldRelayoutCalled);

        // Layout did not happen because shouldRelayout() returned false.
        @delegate = new TestSingleChildLayoutDelegate();
        @delegate.ShouldRelayoutValue = false;
        tester.PumpWidget(BuildFrame(@delegate));
        Assert.True(@delegate.ShouldRelayoutCalled);
        Assert.Null(@delegate.ConstraintsFromGetConstraintsForChild);

        // Layout happened because shouldRelayout() returned true.
        @delegate = new TestSingleChildLayoutDelegate();
        @delegate.ShouldRelayoutValue = true;
        tester.PumpWidget(BuildFrame(@delegate));
        Assert.True(@delegate.ShouldRelayoutCalled);
        Assert.NotNull(@delegate.ConstraintsFromGetConstraintsForChild);
    }

    [Fact(DisplayName = "Delegate can change size")]
    public void DelegateCanChangeSize()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(new FixedSizeLayoutDelegate(new Size(100.0, 200.0))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<CustomSingleChildLayout>());
        Assert.Equal(new Size(100.0, 200.0), box.Size);

        tester.PumpWidget(BuildFrame(new FixedSizeLayoutDelegate(new Size(150.0, 240.0))));

        box = tester.RenderObject<RenderBox>(Find.ByType<CustomSingleChildLayout>());
        Assert.Equal(new Size(150.0, 240.0), box.Size);
    }

    [Fact(DisplayName = "Can use listener for relayout")]
    public void CanUseListenerForRelayout()
    {
        using FrameworkDartTester tester = CreateTester();
        var size = new ValueNotifier<Size>(new Size(100.0, 200.0));

        tester.PumpWidget(BuildFrame(new NotifierLayoutDelegate(size)));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<CustomSingleChildLayout>());
        Assert.Equal(new Size(100.0, 200.0), box.Size);

        size.Value = new Size(150.0, 240.0);
        tester.Pump();

        box = tester.RenderObject<RenderBox>(Find.ByType<CustomSingleChildLayout>());
        Assert.Equal(new Size(150.0, 240.0), box.Size);
    }

    [Fact(DisplayName = "CustomSingleChildLayout does not crash at zero area")]
    public void CustomSingleChildLayoutDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        var size = new ValueNotifier<Size>(new Size(100.0, 200.0));
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new CustomSingleChildLayout(@delegate: new NotifierLayoutDelegate(size)))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<CustomSingleChildLayout>()));
    }

    private sealed class TestSingleChildLayoutDelegate : SingleChildLayoutDelegate
    {
        public BoxConstraints ConstraintsFromGetSize { get; set; }

        public BoxConstraints? ConstraintsFromGetConstraintsForChild { get; set; }

        public Size SizeFromGetPositionForChild { get; set; }

        public Size ChildSizeFromGetPositionForChild { get; set; }

        public bool ShouldRelayoutCalled { get; set; } = false;

        public bool ShouldRelayoutValue { get; set; } = false;

        public override Size GetSize(BoxConstraints constraints)
        {
            if (!RenderObject.DebugCheckingIntrinsics)
            {
                ConstraintsFromGetSize = constraints;
            }
            return new Size(200.0, 300.0);
        }

        public override BoxConstraints GetConstraintsForChild(BoxConstraints constraints)
        {
            if (!RenderObject.DebugCheckingIntrinsics)
            {
                ConstraintsFromGetConstraintsForChild = constraints;
            }
            return new BoxConstraints(MinWidth: 100.0, MaxWidth: 150.0, MinHeight: 200.0, MaxHeight: 400.0);
        }

        public override Offset GetPositionForChild(Size size, Size childSize)
        {
            if (!RenderObject.DebugCheckingIntrinsics)
            {
                SizeFromGetPositionForChild = size;
                ChildSizeFromGetPositionForChild = childSize;
            }
            return Offset.Zero;
        }

        public override bool ShouldRelayout(SingleChildLayoutDelegate _)
        {
            Assert.True(!RenderObject.DebugCheckingIntrinsics);
            ShouldRelayoutCalled = true;
            return ShouldRelayoutValue;
        }
    }

    private sealed class FixedSizeLayoutDelegate : SingleChildLayoutDelegate
    {
        public Size Size { get; }

        public FixedSizeLayoutDelegate(Size size)
        {
            Size = size;
        }

        public override Size GetSize(BoxConstraints constraints) => Size;

        public override BoxConstraints GetConstraintsForChild(BoxConstraints constraints)
        {
            return BoxConstraints.Tight(Size);
        }

        public override bool ShouldRelayout(SingleChildLayoutDelegate oldDelegate)
        {
            return Size != ((FixedSizeLayoutDelegate)oldDelegate).Size;
        }
    }

    private sealed class NotifierLayoutDelegate : SingleChildLayoutDelegate
    {
        public ValueNotifier<Size> Size { get; }

        public NotifierLayoutDelegate(ValueNotifier<Size> size) : base(relayout: size)
        {
            Size = size;
        }

        public override Size GetSize(BoxConstraints constraints) => Size.Value;

        public override BoxConstraints GetConstraintsForChild(BoxConstraints constraints)
        {
            return BoxConstraints.Tight(Size.Value);
        }

        public override bool ShouldRelayout(SingleChildLayoutDelegate oldDelegate)
        {
            return Size != ((NotifierLayoutDelegate)oldDelegate).Size;
        }
    }

    private static Widget BuildFrame(SingleChildLayoutDelegate @delegate)
    {
        return new Center(child: new CustomSingleChildLayout(@delegate: @delegate, child: new Container()));
    }
}
