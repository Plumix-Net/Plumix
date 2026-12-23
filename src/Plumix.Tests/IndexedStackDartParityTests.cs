using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/indexed_stack_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class IndexedStackDartParityTests
{
    [Fact(DisplayName = "Can construct an empty IndexedStack")]
    public void CanConstructAnEmptyIndexedStack()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Ltr, child: new IndexedStack()));
    }

    [Fact(DisplayName = "Can construct an empty Centered IndexedStack")]
    public void CanConstructAnEmptyCenteredIndexedStack()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new IndexedStack())));
    }

    [Fact(DisplayName = "Can construct an IndexedStack")]
    public void CanConstructAnIndexedStack()
    {
        using var tester = new FrameworkDartTester();
        const int itemCount = 3;
        List<int> itemsPainted = null!;

        Widget BuildFrame(int index)
        {
            itemsPainted = [];
            var items = Enumerable.Range(0, itemCount).Select((int i) => new CustomPaint(
                painter: new TestCallbackPainter(onPaint: () => itemsPainted.Add(i)),
                child: new Text($"{i}", textDirection: TextDirection.Ltr))).ToList();
            return new Center(child: new IndexedStack(alignment: Alignment.TopLeft, index: index, children: items));
        }

        void ExpectFindsChild(int n)
        {
            for (int i = 0; i < 3; i++)
            {
                Finds.OneWidget(Find.Text($"{i}", skipOffstage: false));

                if (i == n)
                {
                    Finds.OneWidget(Find.Text($"{i}"));
                }
                else
                {
                    Finds.Nothing(Find.Text($"{i}"));
                }
            }
        }

        tester.PumpWidget(BuildFrame(0));
        ExpectFindsChild(0);
        Assert.Equal((int[])[0], itemsPainted);

        tester.PumpWidget(BuildFrame(1));
        ExpectFindsChild(1);
        Assert.Equal((int[])[1], itemsPainted);

        tester.PumpWidget(BuildFrame(2));
        ExpectFindsChild(2);
        Assert.Equal((int[])[2], itemsPainted);
    }

    [Fact(DisplayName = "Can hit test an IndexedStack")]
    public void CanHitTestAnIndexedStack()
    {
        using var tester = new FrameworkDartTester();
        var key = new ValueKey<string>("indexedStack");
        const int itemCount = 3;
        List<int> itemsTapped = null!;

        Widget BuildFrame(int index)
        {
            itemsTapped = [];
            var items = Enumerable.Range(0, itemCount).Select((int i) => new GestureDetector(
                child: new Text($"{i}", textDirection: TextDirection.Ltr),
                onTap: () => itemsTapped.Add(i))).ToList();
            return new Center(child: new IndexedStack(
                alignment: Alignment.TopLeft,
                key: key,
                index: index,
                children: items));
        }

        tester.PumpWidget(BuildFrame(0));
        Assert.Empty(itemsTapped);
        tester.Tap(Find.ByKey(key));
        Assert.Equal((int[])[0], itemsTapped);

        tester.PumpWidget(BuildFrame(2));
        Assert.Empty(itemsTapped);
        tester.Tap(Find.ByKey(key));
        Assert.Equal((int[])[2], itemsTapped);
    }

    [Fact(DisplayName = "IndexedStack sets non-selected indexes to visible=false")]
    public void IndexedStackSetsNonSelectedIndexesToVisibleFalse()
    {
        using var tester = new FrameworkDartTester();
        Widget BuildStack(int itemCount, int? selectedIndex)
        {
            var children = Enumerable.Range(0, itemCount).Select((int i) => new ShowVisibility(index: i)).ToList();
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new IndexedStack(index: selectedIndex, children: children));
        }

        tester.PumpWidget(BuildStack(itemCount: 3, selectedIndex: null));
        Finds.OneWidget(Find.Text("index 0 is visible ? false", skipOffstage: false));
        Finds.OneWidget(Find.Text("index 1 is visible ? false", skipOffstage: false));
        Finds.OneWidget(Find.Text("index 2 is visible ? false", skipOffstage: false));

        tester.PumpWidget(BuildStack(itemCount: 3, selectedIndex: 0));
        Finds.OneWidget(Find.Text("index 0 is visible ? true", skipOffstage: false));
        Finds.OneWidget(Find.Text("index 1 is visible ? false", skipOffstage: false));
        Finds.OneWidget(Find.Text("index 2 is visible ? false", skipOffstage: false));

        tester.PumpWidget(BuildStack(itemCount: 3, selectedIndex: 1));
        Finds.OneWidget(Find.Text("index 0 is visible ? false", skipOffstage: false));
        Finds.OneWidget(Find.Text("index 1 is visible ? true", skipOffstage: false));
        Finds.OneWidget(Find.Text("index 2 is visible ? false", skipOffstage: false));

        tester.PumpWidget(BuildStack(itemCount: 3, selectedIndex: 2));
        Finds.OneWidget(Find.Text("index 0 is visible ? false", skipOffstage: false));
        Finds.OneWidget(Find.Text("index 1 is visible ? false", skipOffstage: false));
        Finds.OneWidget(Find.Text("index 2 is visible ? true", skipOffstage: false));
    }

    [Fact(DisplayName = "IndexedStack with null index")]
    public void IndexedStackWithNullIndex()
    {
        using var tester = new FrameworkDartTester();
        bool? tapped = null;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new IndexedStack(
                index: null,
                children:
                [
                    new GestureDetector(
                        behavior: HitTestBehavior.Opaque,
                        onTap: () => tapped = true,
                        child: new SizedBox(width: 200.0, height: 200.0)),
                ]))));

        tester.Tap(Find.ByType<IndexedStack>());
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<IndexedStack>());
        Assert.Equal(new Size(200.0, 200.0), box.Size);
        Assert.Null(tapped);
    }

    [Fact(DisplayName = "IndexedStack reports hidden children as offstage")]
    public void IndexedStackReportsHiddenChildrenAsOffstage()
    {
        using var tester = new FrameworkDartTester();
        List<Widget> children = [.. Enumerable.Range(0, 5).Select(i => new Text($"child {i}"))];

        void PumpIndexedStack(int? activeIndex)
        {
            tester.PumpWidget(new Directionality(
                textDirection: TextDirection.Ltr,
                child: new IndexedStack(index: activeIndex, children: children)));
        }

        Finder finder = Find.ByType<Text>();
        Finder finderIncludingOffstage = Find.ByType<Text>(skipOffstage: false);

        PumpIndexedStack(null);
        Finds.Nothing(finder);
        // IndexedStack with null index shows nothing
        Finds.NWidgets(finderIncludingOffstage, 5);

        for (int i = 0; i < 5; i++)
        {
            PumpIndexedStack(i);

            Finds.OneWidget(finder);
            Finds.NWidgets(finderIncludingOffstage, 5);

            Finds.OneWidget(Find.Text($"child {i}"));
        }
    }

    [Fact(DisplayName = "IndexedStack excludes focus for hidden children")]
    public void IndexedStackExcludesFocusForHiddenChildren()
    {
        using var tester = new FrameworkDartTester();
        List<Widget> children = [new Focus(child: new Text("child 0")), new Focus(child: new Text("child 1"))];

        void PumpIndexedStack(int? activeIndex)
        {
            tester.PumpWidget(new Directionality(
                textDirection: TextDirection.Ltr,
                child: new IndexedStack(index: activeIndex, children: children)));
        }

        void RequestFocusAndPump(FocusNode node)
        {
            node.RequestFocus();
            tester.Pump();
        }

        PumpIndexedStack(0);

        Element child0 = tester.Element(Find.Text("child 0", skipOffstage: false));
        Element child1 = tester.Element(Find.Text("child 1", skipOffstage: false));
        FocusNode child0FocusNode = Focus.Of(child0);
        FocusNode child1FocusNode = Focus.Of(child1);

        RequestFocusAndPump(child0FocusNode);

        Assert.True(child0FocusNode.HasFocus);
        Assert.False(child1FocusNode.HasFocus);

        RequestFocusAndPump(child1FocusNode);

        Assert.True(child0FocusNode.HasFocus);
        Assert.False(child1FocusNode.HasFocus);

        PumpIndexedStack(1);
        RequestFocusAndPump(child1FocusNode);

        Assert.False(child0FocusNode.HasFocus);
        Assert.True(child1FocusNode.HasFocus);

        RequestFocusAndPump(child0FocusNode);

        Assert.False(child0FocusNode.HasFocus);
        Assert.True(child1FocusNode.HasFocus);
    }

    [Fact(DisplayName = "IndexedStack: hidden children can not receive tap events")]
    public void IndexedStackHiddenChildrenCanNotReceiveTapEvents()
    {
        using var tester = new FrameworkDartTester();
        bool tapped = false;
        List<Widget> children =
        [
            new Text("child"),
            new GestureDetector(onTap: () => tapped = true, child: new Text("hiddenChild")),
        ];

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new IndexedStack(children: children)));

        tester.Tap(Find.Text("hiddenChild", skipOffstage: false));
        tester.Pump();

        Assert.False(tapped);
    }

    [Fact(DisplayName = "IndexedStack supports Positioned children")]
    public void IndexedStackSupportsPositionedChildren()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/127553.
        var positionedKey = new ValueKey<string>("positioned-child");
        var siblingKey = new ValueKey<string>("sibling-child");
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new IndexedStack(
                children:
                [
                    new Positioned(
                        left: 10.0,
                        top: 20.0,
                        width: 30.0,
                        height: 40.0,
                        child: new SizedBox(key: positionedKey)),
                    new SizedBox(key: siblingKey, width: 50.0, height: 50.0),
                ])));

        Assert.Null(tester.TakeException());

        RenderBox positionedBox = tester.RenderObject<RenderBox>(Find.ByKey(positionedKey, skipOffstage: false));
        var parentData = (StackParentData)positionedBox.parentData!;
        Assert.Equal(10.0, parentData.Left);
        Assert.Equal(20.0, parentData.Top);
        Assert.Equal(30.0, parentData.Width);
        Assert.Equal(40.0, parentData.Height);
        Assert.Equal(new Size(30.0, 40.0), positionedBox.Size);

        // The Positioned render object must be a direct child of the
        // RenderIndexedStack; no render object should sit between them.
        Assert.IsAssignableFrom<RenderIndexedStack>(positionedBox.Parent);

        // Non-Positioned siblings still report correct visibility.
        Element siblingElement = tester.Element(Find.ByKey(siblingKey, skipOffstage: false));
        Assert.False(Visibility.Of(siblingElement));
    }

    [Fact(DisplayName = "Can update clipBehavior of IndexedStack")]
    public void CanUpdateClipBehaviorOfIndexedStack()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new IndexedStack(textDirection: TextDirection.Ltr));
        RenderIndexedStack renderObject = tester.RenderObject<RenderIndexedStack>(Find.ByType<IndexedStack>());
        Assert.Equal(Clip.HardEdge, renderObject.ClipBehavior);

        // Update clipBehavior to Clip.antiAlias
        tester.PumpWidget(new IndexedStack(textDirection: TextDirection.Ltr, clipBehavior: Clip.AntiAlias));
        RenderIndexedStack renderIndexedObject = tester.RenderObject<RenderIndexedStack>(Find.ByType<IndexedStack>());
        Assert.Equal(Clip.AntiAlias, renderIndexedObject.ClipBehavior);
    }

    [Fact(DisplayName = "IndexedStack sizing: explicit")]
    public void IndexedStackSizingExplicit()
    {
        using var tester = new FrameworkDartTester();
        List<string> logs = [];
        Widget BuildIndexedStack(StackFit sizing)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new ConstrainedBox(
                    constraints: new BoxConstraints(MinWidth: 2.0, MaxWidth: 3.0, MinHeight: 5.0, MaxHeight: 7.0),
                    child: new IndexedStack(
                        sizing: sizing,
                        children:
                        [
                            new LayoutBuilder(builder: (context, constraints) =>
                            {
                                logs.Add(constraints.ToString());
                                return new Placeholder();
                            }),
                        ]))));
        }

        tester.PumpWidget(BuildIndexedStack(StackFit.Loose));
        logs.Add("=1=");
        tester.PumpWidget(BuildIndexedStack(StackFit.Expand));
        logs.Add("=2=");
        tester.PumpWidget(BuildIndexedStack(StackFit.Passthrough));
        Assert.Equal(
            (string[])
            [
                "BoxConstraints(0.0<=w<=3.0, 0.0<=h<=7.0)",
                "=1=",
                "BoxConstraints(w=3.0, h=7.0)",
                "=2=",
                "BoxConstraints(2.0<=w<=3.0, 5.0<=h<=7.0)",
            ],
            logs);
    }

    [Fact(DisplayName = "IndexedStack does not assert with the default parameters")]
    public void IndexedStackDoesNotAssertWithTheDefaultParameters()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Ltr, child: new IndexedStack()));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "IndexedStack does not assert when index is null")]
    public void IndexedStackDoesNotAssertWhenIndexIsNull()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new IndexedStack(index: null, children: [SizedBox.Shrink(), SizedBox.Shrink()])));

        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "IndexedStack asserts when index is negative")]
    public void IndexedStackAssertsWhenIndexIsNegative()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new IndexedStack(index: -1, children: [SizedBox.Shrink(), SizedBox.Shrink()])));

        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "IndexedStack asserts when index is not in children range")]
    public void IndexedStackAssertsWhenIndexIsNotInChildrenRange()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new IndexedStack(index: 2, children: [SizedBox.Shrink(), SizedBox.Shrink()])));

        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }

    private sealed class ShowVisibility : StatelessWidget
    {
        public int Index { get; }

        public ShowVisibility(int index)
        {
            Index = index;
        }

        public override Widget Build(BuildContext context)
        {
            return new Text($"index {Index} is visible ? {(Visibility.Of(context) ? "true" : "false")}");
        }
    }

    // rendering_tester.dart `TestCallbackPainter`.
    private sealed class TestCallbackPainter(Action onPaint) : CustomPainter
    {
        public override void Paint(Canvas canvas, Size size) => onPaint();

        public override bool ShouldRepaint(CustomPainter oldDelegate) => true;
    }
}
