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

// Dart parity source: flutter/packages/flutter/test/widgets/custom_multi_child_layout_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CustomMultiChildLayoutUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Control test for CustomMultiChildLayout")]
    public void ControlTestForCustomMultiChildLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TestMultiChildLayoutDelegate();
        tester.PumpWidget(BuildFrame(@delegate));

        Assert.Equal(0.0, @delegate.GetSizeConstraints.MinWidth);
        Assert.Equal(800.0, @delegate.GetSizeConstraints.MaxWidth);
        Assert.Equal(0.0, @delegate.GetSizeConstraints.MinHeight);
        Assert.Equal(600.0, @delegate.GetSizeConstraints.MaxHeight);

        Assert.Equal(200.0, @delegate.PerformLayoutSize!.Value.Width);
        Assert.Equal(300.0, @delegate.PerformLayoutSize!.Value.Height);
        Assert.Equal(150.0, @delegate.PerformLayoutSize0.Width);
        Assert.Equal(100.0, @delegate.PerformLayoutSize0.Height);
        Assert.Equal(100.0, @delegate.PerformLayoutSize1.Width);
        Assert.Equal(200.0, @delegate.PerformLayoutSize1.Height);
        Assert.False(@delegate.PerformLayoutIsChild);
    }

    [Fact(DisplayName = "Test MultiChildDelegate shouldRelayout method")]
    public void TestMultiChildDelegateShouldRelayoutMethod()
    {
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TestMultiChildLayoutDelegate();
        tester.PumpWidget(BuildFrame(@delegate));

        // Layout happened because the delegate was set.
        Assert.NotNull(@delegate.PerformLayoutSize);
        // i.e. layout happened
        Assert.False(@delegate.ShouldRelayoutCalled);

        // Layout did not happen because shouldRelayout() returned false.
        @delegate = new TestMultiChildLayoutDelegate();
        @delegate.ShouldRelayoutValue = false;
        tester.PumpWidget(BuildFrame(@delegate));
        Assert.True(@delegate.ShouldRelayoutCalled);
        Assert.Null(@delegate.PerformLayoutSize);

        // Layout happened because shouldRelayout() returned true.
        @delegate = new TestMultiChildLayoutDelegate();
        @delegate.ShouldRelayoutValue = true;
        tester.PumpWidget(BuildFrame(@delegate));
        Assert.True(@delegate.ShouldRelayoutCalled);
        Assert.NotNull(@delegate.PerformLayoutSize);
    }

    [Fact(DisplayName = "Nested CustomMultiChildLayouts")]
    public void NestedCustomMultiChildLayouts()
    {
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TestMultiChildLayoutDelegate();
        tester.PumpWidget(new Center(child: new CustomMultiChildLayout(
            @delegate: @delegate,
            children:
            [
                new LayoutId(
                    id: 0,
                    child: new CustomMultiChildLayout(
                        @delegate: @delegate,
                        children:
                        [
                            new LayoutId(id: 0, child: new SizedBox(width: 150.0, height: 100.0)),
                            new LayoutId(id: 1, child: new SizedBox(width: 100.0, height: 200.0)),
                        ])),
                new LayoutId(id: 1, child: new SizedBox(width: 100.0, height: 200.0)),
            ])));
    }

    [Fact(DisplayName = "Loose constraints")]
    public void LooseConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key = new UniqueKey();
        tester.PumpWidget(new Center(child: new CustomMultiChildLayout(
            key: key,
            @delegate: new PreferredSizeDelegate(preferredSize: new Size(300.0, 200.0)))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByKey(key));
        Assert.Equal(300.0, box.Size.Width);
        Assert.Equal(200.0, box.Size.Height);

        tester.PumpWidget(new Center(child: new CustomMultiChildLayout(
            key: key,
            @delegate: new PreferredSizeDelegate(preferredSize: new Size(350.0, 250.0)))));

        Assert.Equal(350.0, box.Size.Width);
        Assert.Equal(250.0, box.Size.Height);
    }

    [Fact(DisplayName = "Can use listener for relayout")]
    public void CanUseListenerForRelayout()
    {
        using FrameworkDartTester tester = CreateTester();
        var size = new ValueNotifier<Size>(new Size(100.0, 200.0));

        tester.PumpWidget(new Center(child: new CustomMultiChildLayout(@delegate: new NotifierLayoutDelegate(size))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<CustomMultiChildLayout>());
        Assert.Equal(new Size(100.0, 200.0), box.Size);

        size.Value = new Size(150.0, 240.0);
        tester.Pump();

        box = tester.RenderObject<RenderBox>(Find.ByType<CustomMultiChildLayout>());
        Assert.Equal(new Size(150.0, 240.0), box.Size);
    }

    private static Widget BuildSingleChildFrame(MultiChildLayoutDelegate @delegate)
    {
        return new Center(child: new CustomMultiChildLayout(
            @delegate: @delegate,
            children: [new LayoutId(id: 0, child: new SizedBox())]));
    }

    private static void ExpectFlutterErrorMessage(
        FrameworkDartTester tester,
        string message,
        Widget? widget = null,
        MultiChildLayoutDelegate? @delegate = null)
    {
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        List<FlutterErrorDetails> errors = [];
        FlutterError.OnError = error => errors.Add(error);
        try
        {
            tester.PumpWidget(widget ?? BuildSingleChildFrame(@delegate!));
        }
        finally
        {
            FlutterError.OnError = oldHandler;
        }
        Assert.NotEqual(0, errors.Count);
        Assert.NotNull(errors[0]);
        Assert.IsAssignableFrom<FlutterError>(errors[0].Exception);
        DartMatchers.DumpEquals(message, ((FlutterError)errors[0].Exception).ToStringDeep());
    }

    [DebugOnlyFact(DisplayName = "performLayout error control test layoutChild on non existent child")]
    public void LayoutChildOnNonExistentChild()
    {
        using FrameworkDartTester tester = CreateTester();
        ExpectFlutterErrorMessage(
            tester: tester,
            @delegate: new ZeroAndOneIdLayoutDelegate(),
            message: "FlutterError\n"
                + "   The ZeroAndOneIdLayoutDelegate custom multichild layout delegate\n"
                + "   tried to lay out a non-existent child.\n"
                + "   There is no child with the id \"1\".\n");
    }

    [DebugOnlyFact(DisplayName = "performLayout error control test layoutChild more than once")]
    public void LayoutChildMoreThanOnce()
    {
        using FrameworkDartTester tester = CreateTester();
        ExpectFlutterErrorMessage(
            tester: tester,
            @delegate: new DuplicateLayoutDelegate(),
            message: "FlutterError\n"
                + "   The DuplicateLayoutDelegate custom multichild layout delegate\n"
                + "   tried to lay out the child with id \"0\" more than once.\n"
                + "   Each child must be laid out exactly once.\n");
    }

    [DebugOnlyFact(DisplayName = "performLayout error control test layoutChild on invalid size constraint")]
    public void LayoutChildOnInvalidSizeConstraint()
    {
        using FrameworkDartTester tester = CreateTester();
        ExpectFlutterErrorMessage(
            tester: tester,
            @delegate: new InvalidConstraintsChildLayoutDelegate(),
            message: "FlutterError\n"
                + "   The InvalidConstraintsChildLayoutDelegate custom multichild\n"
                + "   layout delegate provided invalid box constraints for the child\n"
                + "   with id \"0\".\n"
                + "   FlutterError\n"
                + "   The minimum width and height must be greater than or equal to\n"
                + "   zero.\n"
                + "   The maximum width must be greater than or equal to the minimum\n"
                + "   width.\n"
                + "   The maximum height must be greater than or equal to the minimum\n"
                + "   height.\n");
    }

    [DebugOnlyFact(DisplayName = "performLayout error control test positionChild on non existent child")]
    public void PositionChildOnNonExistentChild()
    {
        using FrameworkDartTester tester = CreateTester();
        ExpectFlutterErrorMessage(
            tester: tester,
            @delegate: new NonExistentPositionDelegate(),
            message: "FlutterError\n"
                + "   The NonExistentPositionDelegate custom multichild layout delegate\n"
                + "   tried to position out a non-existent child:\n"
                + "   There is no child with the id \"1\".\n");
    }

    [DebugOnlyFact(DisplayName = "performLayout error control test _callPerformLayout on child that doesn't have id")]
    public void CallPerformLayoutOnChildThatDoesntHaveId()
    {
        using FrameworkDartTester tester = CreateTester();
        ExpectFlutterErrorMessage(
            widget: new Center(child: new CustomMultiChildLayout(
                @delegate: new PreferredSizeDelegate(preferredSize: new Size(10.0, 10.0)),
                children: [new LayoutWithMissingId(child: new Container(width: 100.0))])),
            tester: tester,
            message: "FlutterError\n"
                + "   Every child of a RenderCustomMultiChildLayoutBox must have an ID\n"
                + "   in its parent data.\n"
                + "   The following child has no ID: RenderConstrainedBox#00000 NEEDS-LAYOUT NEEDS-PAINT:\n"
                + "     creator: ConstrainedBox ← Container ← LayoutWithMissingId ←\n"
                + "       CustomMultiChildLayout ← Center ← _FocusInheritedScope ←\n"
                + "       _FocusScopeWithExternalFocusNode ← _FocusInheritedScope ← Focus\n"
                + "       ← FocusTraversalGroup ← MediaQuery ← _MediaQueryFromView ← ⋯\n"
                + "     parentData: offset=Offset(0.0, 0.0); id=null\n"
                + "     constraints: MISSING\n"
                + "     size: MISSING\n"
                + "     additionalConstraints: BoxConstraints(w=100.0, 0.0<=h<=Infinity)\n");
    }

    [DebugOnlyFact(DisplayName = "performLayout error control test performLayout did not layout a child")]
    public void PerformLayoutDidNotLayoutAChild()
    {
        using FrameworkDartTester tester = CreateTester();
        ExpectFlutterErrorMessage(
            widget: new Center(child: new CustomMultiChildLayout(
                @delegate: new ZeroAndOneIdLayoutDelegate(),
                children:
                [
                    new LayoutId(id: 0, child: new Container(width: 100.0)),
                    new LayoutId(id: 1, child: new Container(width: 100.0)),
                    new LayoutId(id: 2, child: new Container(width: 100.0)),
                ])),
            tester: tester,
            message: "FlutterError\n"
                + "   Each child must be laid out exactly once.\n"
                + "   The ZeroAndOneIdLayoutDelegate custom multichild layout delegate"
                + " forgot to lay out the following child:\n"
                + "     2: RenderConstrainedBox#62a34 NEEDS-LAYOUT NEEDS-PAINT\n");
    }

    [DebugOnlyFact(DisplayName = "performLayout error control test performLayout did not layout multiple child")]
    public void PerformLayoutDidNotLayoutMultipleChild()
    {
        using FrameworkDartTester tester = CreateTester();
        ExpectFlutterErrorMessage(
            widget: new Center(child: new CustomMultiChildLayout(
                @delegate: new ZeroAndOneIdLayoutDelegate(),
                children:
                [
                    new LayoutId(id: 0, child: new Container(width: 100.0)),
                    new LayoutId(id: 1, child: new Container(width: 100.0)),
                    new LayoutId(id: 2, child: new Container(width: 100.0)),
                    new LayoutId(id: 3, child: new Container(width: 100.0)),
                ])),
            tester: tester,
            message: "FlutterError\n"
                + "   Each child must be laid out exactly once.\n"
                + "   The ZeroAndOneIdLayoutDelegate custom multichild layout delegate"
                + " forgot to lay out the following children:\n"
                + "     2: RenderConstrainedBox#62a34 NEEDS-LAYOUT NEEDS-PAINT\n"
                + "     3: RenderConstrainedBox#62a34 NEEDS-LAYOUT NEEDS-PAINT\n");
    }

    [Fact(DisplayName = "CustomMultiChildLayout does not crash at zero area")]
    public void CustomMultiChildLayoutDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        var size = new ValueNotifier<Size>(new Size(100.0, 200.0));
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new CustomMultiChildLayout(@delegate: new NotifierLayoutDelegate(size)))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<CustomMultiChildLayout>()));
    }

    private sealed class TestMultiChildLayoutDelegate : MultiChildLayoutDelegate
    {
        public BoxConstraints GetSizeConstraints { get; set; }

        public Size? PerformLayoutSize { get; set; }

        public Size PerformLayoutSize0 { get; set; }

        public Size PerformLayoutSize1 { get; set; }

        public bool PerformLayoutIsChild { get; set; }

        public bool ShouldRelayoutCalled { get; set; } = false;

        public bool ShouldRelayoutValue { get; set; } = false;

        public override Size GetSize(BoxConstraints constraints)
        {
            if (!RenderObject.DebugCheckingIntrinsics)
            {
                GetSizeConstraints = constraints;
            }
            return new Size(200.0, 300.0);
        }

        public override void PerformLayout(Size size)
        {
            Assert.True(!RenderObject.DebugCheckingIntrinsics);
            ((Action)(() =>
            {
                PerformLayoutSize = size;
                var constraints = BoxConstraints.Loose(size);
                PerformLayoutSize0 = LayoutChild(0, constraints);
                PerformLayoutSize1 = LayoutChild(1, constraints);
                PerformLayoutIsChild = HasChild("fred");
            }))();
        }

        public override bool ShouldRelayout(MultiChildLayoutDelegate _)
        {
            Assert.True(!RenderObject.DebugCheckingIntrinsics);
            ShouldRelayoutCalled = true;
            return ShouldRelayoutValue;
        }
    }

    private static Widget BuildFrame(MultiChildLayoutDelegate @delegate)
    {
        return new Center(child: new CustomMultiChildLayout(
            @delegate: @delegate,
            children:
            [
                new LayoutId(id: 0, child: new SizedBox(width: 150.0, height: 100.0)),
                new LayoutId(id: 1, child: new SizedBox(width: 100.0, height: 200.0)),
            ]));
    }

    private sealed class PreferredSizeDelegate : MultiChildLayoutDelegate
    {
        public Size PreferredSize { get; }

        public PreferredSizeDelegate(Size preferredSize)
        {
            PreferredSize = preferredSize;
        }

        public override Size GetSize(BoxConstraints constraints) => PreferredSize;

        public override void PerformLayout(Size size)
        {
        }

        public override bool ShouldRelayout(MultiChildLayoutDelegate oldDelegate)
        {
            return PreferredSize != ((PreferredSizeDelegate)oldDelegate).PreferredSize;
        }
    }

    private sealed class NotifierLayoutDelegate : MultiChildLayoutDelegate
    {
        public ValueNotifier<Size> Size { get; }

        public NotifierLayoutDelegate(ValueNotifier<Size> size) : base(relayout: size)
        {
            Size = size;
        }

        public override Size GetSize(BoxConstraints constraints) => Size.Value;

        public override void PerformLayout(Size size)
        {
        }

        public override bool ShouldRelayout(MultiChildLayoutDelegate oldDelegate)
        {
            return Size != ((NotifierLayoutDelegate)oldDelegate).Size;
        }
    }

    private sealed class ZeroAndOneIdLayoutDelegate : MultiChildLayoutDelegate
    {
        public override void PerformLayout(Size size)
        {
            var constraints = BoxConstraints.Loose(size);
            LayoutChild(0, constraints);
            LayoutChild(1, constraints);
        }

        public override bool ShouldRelayout(MultiChildLayoutDelegate oldDelegate) => true;
    }

    private sealed class DuplicateLayoutDelegate : MultiChildLayoutDelegate
    {
        public override void PerformLayout(Size size)
        {
            var constraints = BoxConstraints.Loose(size);
            LayoutChild(0, constraints);
            LayoutChild(0, constraints);
        }

        public override bool ShouldRelayout(MultiChildLayoutDelegate oldDelegate) => true;
    }

    private sealed class NonExistentPositionDelegate : MultiChildLayoutDelegate
    {
        public override void PerformLayout(Size size)
        {
            PositionChild(0, Offset.Zero);
            PositionChild(1, Offset.Zero);
        }

        public override bool ShouldRelayout(MultiChildLayoutDelegate oldDelegate) => true;
    }

    private sealed class InvalidConstraintsChildLayoutDelegate : MultiChildLayoutDelegate
    {
        public override void PerformLayout(Size size)
        {
            var constraints = BoxConstraints.Loose(new Size(-1.0, -1.0));
            LayoutChild(0, constraints);
        }

        public override bool ShouldRelayout(MultiChildLayoutDelegate oldDelegate) => true;
    }

    private sealed class LayoutWithMissingId : ParentDataWidget<MultiChildLayoutParentData>
    {
        public LayoutWithMissingId(Widget child, Key? key = null) : base(key: key, child: child)
        {
        }

        public override void ApplyParentData(RenderObject renderObject)
        {
        }

        public override Type DebugTypicalAncestorWidgetClass => typeof(CustomMultiChildLayout);
    }
}
