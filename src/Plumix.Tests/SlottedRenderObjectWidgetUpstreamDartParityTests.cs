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

// Dart parity source: flutter/packages/flutter/test/widgets/slotted_render_object_widget_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SlottedRenderObjectWidgetUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly Color Green = new Color(0xFF00FF00);

    private static readonly Color Yellow = new Color(0xFFFFFF00);

    [Fact(DisplayName = "SlottedRenderObjectWidget test")]
    public void SlottedRenderObjectWidgetTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildWidget(
            topLeft: new Container(height: 100.0, width: 80.0, color: Yellow, child: new Text("topLeft")),
            bottomRight: new Container(height: 120.0, width: 110.0, color: Green, child: new Text("bottomRight"))));

        Finds.OneWidget(Find.Text("topLeft"));
        Finds.OneWidget(Find.Text("bottomRight"));
        Assert.Equal(new Size(80.0 + 110.0, 100.0 + 120.0), tester.GetSize(Find.ByType<Diagonal>()));
        PaintAssert.Paints(
            Find.ByType<Diagonal>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTWH(0.0, 0.0, 80.0, 100.0), color: Yellow)
                .Rect(rect: Rect.FromLTWH(80.0, 100.0, 110.0, 120.0), color: Green));

        tester.PumpWidget(BuildWidget(
            topLeft: new Container(height: 200.0, width: 100.0, color: Yellow, child: new Text("topLeft")),
            bottomRight: new Container(height: 220.0, width: 210.0, color: Green, child: new Text("bottomRight"))));

        Finds.OneWidget(Find.Text("topLeft"));
        Finds.OneWidget(Find.Text("bottomRight"));
        Assert.Equal(new Size(100.0 + 210.0, 200.0 + 220.0), tester.GetSize(Find.ByType<Diagonal>()));
        PaintAssert.Paints(
            Find.ByType<Diagonal>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTWH(0.0, 0.0, 100.0, 200.0), color: Yellow)
                .Rect(rect: Rect.FromLTWH(100.0, 200.0, 210.0, 220.0), color: Green));

        tester.PumpWidget(BuildWidget(
            topLeft: new Container(height: 200.0, width: 100.0, color: Yellow, child: new Text("topLeft")),
            bottomRight: new Container(
                key: new UniqueKey(),
                height: 230.0,
                width: 220.0,
                color: Green,
                child: new Text("bottomRight"))));

        Finds.OneWidget(Find.Text("topLeft"));
        Finds.OneWidget(Find.Text("bottomRight"));
        Assert.Equal(new Size(100.0 + 220.0, 200.0 + 230.0), tester.GetSize(Find.ByType<Diagonal>()));
        PaintAssert.Paints(
            Find.ByType<Diagonal>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTWH(0.0, 0.0, 100.0, 200.0), color: Yellow)
                .Rect(rect: Rect.FromLTWH(100.0, 200.0, 220.0, 230.0), color: Green));

        tester.PumpWidget(BuildWidget(topLeft: new Container(
            height: 200.0,
            width: 100.0,
            color: Yellow,
            child: new Text("topLeft"))));

        Finds.OneWidget(Find.Text("topLeft"));
        Finds.Nothing(Find.Text("bottomRight"));
        Assert.Equal(new Size(100.0, 200.0), tester.GetSize(Find.ByType<Diagonal>()));
        PaintAssert.Paints(
            Find.ByType<Diagonal>(),
            PaintPattern.Paints.Rect(rect: Rect.FromLTWH(0.0, 0.0, 100.0, 200.0), color: Yellow));

        tester.PumpWidget(BuildWidget());
        Finds.Nothing(Find.Text("topLeft"));
        Finds.Nothing(Find.Text("bottomRight"));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<Diagonal>()));
        PaintAssert.PaintsNothing(Find.ByType<Diagonal>());

        tester.PumpWidget(new Container());
        Finds.Nothing(Find.ByType<Diagonal>());
    }

    [DebugOnlyFact(DisplayName = "key reparenting")]
    public void KeyReparenting()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget widget1 = new SizedBox(key: new ValueKey<string>("smol"), height: 10.0, width: 10.0);
        Widget widget2 = new SizedBox(key: new ValueKey<string>("big"), height: 100.0, width: 100.0);
        Widget nullWidget = new SizedBox(key: new ValueKey<string>("null"), height: 50.0, width: 50.0);

        tester.PumpWidget(BuildWidget(topLeft: widget1, bottomRight: widget2, nullSlot: nullWidget));
        RenderDiagonal renderObject = tester.RenderObject<RenderDiagonal>(Find.ByType<Diagonal>());
        Assert.Equal(new Size(10.0, 10.0), renderObject.TopLeft!.Size);
        Assert.Equal(new Size(100.0, 100.0), renderObject.BottomRight!.Size);
        Assert.Equal(new Size(50.0, 50.0), renderObject.NullSlot!.Size);

        Element widget1Element = tester.Element(Find.ByWidget(widget1));
        Element widget2Element = tester.Element(Find.ByWidget(widget2));
        Element nullWidgetElement = tester.Element(Find.ByWidget(nullWidget));

        // Swapping 1 and 2.
        tester.PumpWidget(BuildWidget(topLeft: widget2, bottomRight: widget1, nullSlot: nullWidget));
        Assert.Equal(new Size(100.0, 100.0), renderObject.TopLeft!.Size);
        Assert.Equal(new Size(10.0, 10.0), renderObject.BottomRight!.Size);
        Assert.Equal(new Size(50.0, 50.0), renderObject.NullSlot!.Size);
        Assert.Same(tester.Element(Find.ByWidget(widget1)), widget1Element);
        Assert.Same(tester.Element(Find.ByWidget(widget2)), widget2Element);
        Assert.Same(tester.Element(Find.ByWidget(nullWidget)), nullWidgetElement);

        // Shifting slots
        tester.PumpWidget(BuildWidget(topLeft: nullWidget, bottomRight: widget2, nullSlot: widget1));
        Assert.Equal(new Size(50.0, 50.0), renderObject.TopLeft!.Size);
        Assert.Equal(new Size(100.0, 100.0), renderObject.BottomRight!.Size);
        Assert.Equal(new Size(10.0, 10.0), renderObject.NullSlot!.Size);
        Assert.Same(tester.Element(Find.ByWidget(widget1)), widget1Element);
        Assert.Same(tester.Element(Find.ByWidget(widget2)), widget2Element);
        Assert.Same(tester.Element(Find.ByWidget(nullWidget)), nullWidgetElement);

        // Moving + Deleting.
        tester.PumpWidget(BuildWidget(bottomRight: widget2));
        Assert.Null(renderObject.TopLeft);
        Assert.Equal(new Size(100.0, 100.0), renderObject.BottomRight!.Size);
        Assert.Null(renderObject.NullSlot);
        Assert.True(widget1Element.DebugIsDefunct);
        Assert.True(nullWidgetElement.DebugIsDefunct);
        Assert.Same(tester.Element(Find.ByWidget(widget2)), widget2Element);

        // Moving.
        tester.PumpWidget(BuildWidget(topLeft: widget2));
        Assert.Equal(new Size(100.0, 100.0), renderObject.TopLeft!.Size);
        Assert.Null(renderObject.BottomRight);
        Assert.Same(tester.Element(Find.ByWidget(widget2)), widget2Element);
    }

    [DebugOnlyFact(DisplayName = "duplicated key error message")]
    public void DuplicatedKeyErrorMessage()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget widget1 = new SizedBox(key: new ValueKey<string>("widget 1"), height: 10.0, width: 10.0);
        Widget widget2 = new SizedBox(key: new ValueKey<string>("widget 1"), height: 100.0, width: 100.0);
        Widget widget3 = new SizedBox(key: new ValueKey<string>("widget 1"), height: 50.0, width: 50.0);

        tester.PumpWidget(BuildWidget(topLeft: widget1, bottomRight: widget2, nullSlot: widget3));

        DartMatchers.DumpEquals(
            "Multiple widgets used the same key in Diagonal.\n"
                + "The key [<'widget 1'>] was used by multiple widgets. The offending widgets were:\n"
                + "  - SizedBox-[<'widget 1'>](width: 50.0, height: 50.0, renderObject: RenderConstrainedBox#00000 "
                + "NEEDS-LAYOUT NEEDS-PAINT)\n"
                + "  - SizedBox-[<'widget 1'>](width: 10.0, height: 10.0, renderObject: RenderConstrainedBox#00000 "
                + "NEEDS-LAYOUT NEEDS-PAINT)\n"
                + "  - SizedBox-[<'widget 1'>](width: 100.0, height: 100.0, renderObject: "
                + "RenderConstrainedBox#a4685 NEEDS-LAYOUT NEEDS-PAINT)\n"
                + "A key can only be specified on one widget at a time in the same parent widget.",
            ((FlutterError)tester.TakeException()!).ToString());
    }

    [DebugOnlyFact(DisplayName = "debugDescribeChildren")]
    public void DebugDescribeChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildWidget(
            topLeft: new SizedBox(height: 100.0, width: 80.0),
            bottomRight: new SizedBox(height: 120.0, width: 110.0)));

        DartMatchers.DumpEquals(
            "RenderDiagonal#00000 relayoutBoundary=up1\n"
                + " │ creator: Diagonal ← Align ← Directionality ←\n"
                + " │   FocusInheritedScope ← FocusScopeWithExternalFocusNode ←\n"
                + " │   FocusInheritedScope ← Focus ← FocusTraversalGroup ← MediaQuery\n"
                + " │   ← MediaQueryFromView ← PipelineOwnerScope ← ViewScope ← ⋯\n"
                + " │ parentData: offset=Offset(0.0, 0.0) (can use size)\n"
                + " │ constraints: BoxConstraints(0.0<=w<=800.0, 0.0<=h<=600.0)\n"
                + " │ size: Size(190.0, 220.0)\n"
                + " │\n"
                + " ├─topLeft: RenderConstrainedBox#00000 relayoutBoundary=up2\n"
                + " │   creator: SizedBox ← Diagonal ← Align ← Directionality ←\n"
                + " │     FocusInheritedScope ← FocusScopeWithExternalFocusNode ←\n"
                + " │     FocusInheritedScope ← Focus ← FocusTraversalGroup ← MediaQuery\n"
                + " │     ← MediaQueryFromView ← PipelineOwnerScope ← ⋯\n"
                + " │   parentData: offset=Offset(0.0, 0.0) (can use size)\n"
                + " │   constraints: BoxConstraints(unconstrained)\n"
                + " │   size: Size(80.0, 100.0)\n"
                + " │   additionalConstraints: BoxConstraints(w=80.0, h=100.0)\n"
                + " │\n"
                + " └─bottomRight: RenderConstrainedBox#00000 relayoutBoundary=up2\n"
                + "     creator: SizedBox ← Diagonal ← Align ← Directionality ←\n"
                + "       FocusInheritedScope ← FocusScopeWithExternalFocusNode ←\n"
                + "       FocusInheritedScope ← Focus ← FocusTraversalGroup ← MediaQuery\n"
                + "       ← MediaQueryFromView ← PipelineOwnerScope ← ⋯\n"
                + "     parentData: offset=Offset(80.0, 100.0) (can use size)\n"
                + "     constraints: BoxConstraints(unconstrained)\n"
                + "     size: Size(110.0, 120.0)\n"
                + "     additionalConstraints: BoxConstraints(w=110.0, h=120.0)\n",
            tester.RenderObject<RenderObject>(Find.ByType<Diagonal>()).ToStringDeep());
    }

    private static Widget BuildWidget(Widget? topLeft = null, Widget? bottomRight = null, Widget? nullSlot = null)
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Align(
                alignment: Alignment.TopLeft,
                child: new Diagonal(topLeft: topLeft, bottomRight: bottomRight, nullSlot: nullSlot)));
    }

    public enum DiagonalSlot
    {
        Null,
        TopLeft,
        BottomRight,
    }

    private sealed class Diagonal : SlottedMultiChildRenderObjectWidget<DiagonalSlot>
    {
        public Widget? TopLeft { get; }

        public Widget? BottomRight { get; }

        public Widget? NullSlot { get; }

        public Diagonal(Widget? topLeft = null, Widget? bottomRight = null, Widget? nullSlot = null)
        {
            TopLeft = topLeft;
            BottomRight = bottomRight;
            NullSlot = nullSlot;
        }

        public override IReadOnlyList<DiagonalSlot> Slots => Enum.GetValues<DiagonalSlot>();

        public override Widget? ChildForSlot(DiagonalSlot slot)
        {
            return slot switch
            {
                DiagonalSlot.Null => NullSlot,
                DiagonalSlot.TopLeft => TopLeft,
                DiagonalSlot.BottomRight => BottomRight,
                _ => throw new ArgumentOutOfRangeException(nameof(slot)),
            };
        }

        public override RenderObject CreateRenderObject(BuildContext context)
        {
            return new RenderDiagonal();
        }
    }

    // Dart mixes in SlottedContainerRenderObjectMixin; C# render objects keep the slots themselves, and the
    // null slot of the Dart test is a value of the enum here.
    private sealed class RenderDiagonal : RenderBox, ISlottedRenderObjectContainer
    {
        private readonly Dictionary<DiagonalSlot, RenderBox> _slotToChild = [];

        private RenderBox? ChildForSlot(DiagonalSlot slot) => _slotToChild.GetValueOrDefault(slot);

        public void SetChild(RenderObject? child, object slot)
        {
            if (_slotToChild.Remove((DiagonalSlot)slot, out RenderBox? oldChild))
            {
                DropChild(oldChild);
            }

            if (child is not null)
            {
                _slotToChild[(DiagonalSlot)slot] = (RenderBox)child;
                AdoptChild(child);
            }
        }

        public override void VisitChildren(Action<RenderObject> visitor)
        {
            foreach (RenderBox child in _slotToChild.Values)
            {
                visitor(child);
            }
        }

        public override List<DiagnosticsNode> DebugDescribeChildren() =>
            [.. _slotToChild.Select(entry => entry.Value.ToDiagnosticsNode(name: Diagnostics.EnumName(entry.Key)))];

        internal RenderBox? TopLeft => ChildForSlot(DiagonalSlot.TopLeft);

        internal RenderBox? BottomRight => ChildForSlot(DiagonalSlot.BottomRight);

        internal RenderBox? NullSlot => ChildForSlot(DiagonalSlot.Null);

        protected override void PerformLayout()
        {
            var childConstraints = BoxConstraints.Unbounded;

            Size topLeftSize = Size.Zero;
            if (TopLeft != null)
            {
                TopLeft!.Layout(childConstraints, parentUsesSize: true);
                PositionChild(TopLeft!, Offset.Zero);
                topLeftSize = TopLeft!.Size;
            }

            Size bottomRightSize = Size.Zero;
            if (BottomRight != null)
            {
                BottomRight!.Layout(childConstraints, parentUsesSize: true);
                PositionChild(BottomRight!, new Offset(topLeftSize.Width, topLeftSize.Height));
                bottomRightSize = BottomRight!.Size;
            }

            Size nullSlotSize = Size.Zero;
            RenderBox? nullSlot = NullSlot;
            if (nullSlot != null)
            {
                nullSlot.Layout(childConstraints, parentUsesSize: true);
                PositionChild(nullSlot, Offset.Zero);
                nullSlotSize = nullSlot.Size;
            }

            Size = Constraints.Constrain(new Size(
                topLeftSize.Width + bottomRightSize.Width + nullSlotSize.Width,
                topLeftSize.Height + bottomRightSize.Height + nullSlotSize.Height));
        }

        private void PositionChild(RenderBox child, Offset offset)
        {
            ((BoxParentData)child.parentData!).offset = offset;
        }

        public override void Paint(PaintingContext context, Offset offset)
        {
            if (TopLeft != null)
            {
                PaintChild(TopLeft!, context, offset);
            }
            if (BottomRight != null)
            {
                PaintChild(BottomRight!, context, offset);
            }
        }

        private void PaintChild(RenderBox child, PaintingContext context, Offset offset)
        {
            var childParentData = (BoxParentData)child.parentData!;
            context.PaintChild(child, childParentData.offset + offset);
        }
    }
}
