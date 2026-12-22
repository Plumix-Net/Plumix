using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// C#-only regression coverage (no Dart counterpart) for the early return of `_RenderObjectSemantics._updateGeometry`
// in flutter/packages/flutter/lib/src/rendering/object.dart: the hidden flag has to follow a node back on screen.
[Collection(SchedulerTestCollection.Name)]
public sealed class SemanticsHiddenDuringTransitionTests
{
    private const int RowCount = 40;
    private const double RowHeight = 48;

    /// <summary>The page arrives in one long frame, and the list changes its own semantics in that frame.</summary>
    [Theory]
    [InlineData("clip", true)]
    [InlineData("clip", false)]
    [InlineData("pages", true)]
    [InlineData("pages", false)]
    [InlineData("none", true)]
    [InlineData("none", false)]
    public void RowsBuiltWhileThePageIsOffScreenAreNotHiddenAfterTheTransition(
        string ancestor,
        bool changeInTheArrivalFrame)
    {
        using var tester = new FrameworkDartTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var page = new ListPage(ancestor);
        PushPage(tester, page);
        page.Rows.Value = RowCount;
        tester.Pump();
        tester.Pump();
        Assert.True(tester.GetSemantics(Find.Text("Row 0", skipOffstage: false)).IsHidden);

        if (changeInTheArrivalFrame)
        {
            page.Status.Value = "ready";
        }

        tester.Pump(TimeSpan.FromSeconds(1));
        tester.PumpAndSettle();
        AssertRowVisibility(tester, firstOffset: 0);
        handle.Dispose();
    }

    [Theory]
    [InlineData(16)]
    [InlineData(100)]
    [InlineData(250)]
    [InlineData(400)]
    public void RowsThatArriveInTheMiddleOfTheTransitionAreNotHiddenAfterIt(int arrivalMilliseconds)
    {
        using var tester = new FrameworkDartTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var page = new ListPage("clip");
        PushPage(tester, page);
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(arrivalMilliseconds));

        page.Rows.Value = RowCount;
        tester.Pump();
        page.Status.Value = "ready";
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.PumpAndSettle();
        AssertRowVisibility(tester, firstOffset: 0);
        handle.Dispose();
    }

    [Fact]
    public void RowsThatLeaveTheScreenBecomeHiddenAgain()
    {
        using var tester = new FrameworkDartTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var page = new ListPage("clip");
        PushPage(tester, page);
        page.Rows.Value = RowCount;
        tester.PumpAndSettle();
        AssertRowVisibility(tester, firstOffset: 0);

        page.Controller.JumpTo(RowHeight * 4);
        page.Status.Value = "scrolled";
        tester.PumpAndSettle();
        AssertRowVisibility(tester, firstOffset: RowHeight * 4);

        page.Controller.JumpTo(0);
        page.Status.Value = "back";
        tester.PumpAndSettle();
        AssertRowVisibility(tester, firstOffset: 0);
        handle.Dispose();
    }

    /// <summary>
    /// The window that a tall node shows through the viewport moves without changing its size, so only the
    /// position of the visible rect tells that its children entered or left the screen.
    /// </summary>
    [Fact]
    public void ChildrenOfATallNestedNodeFollowTheScrollOffset()
    {
        using var tester = new FrameworkDartTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var controller = new ScrollController();
        Widget rows = new Column(children:
        [
            .. Enumerable.Range(0, RowCount).Select(static index => new SizedBox(
                height: RowHeight,
                child: new Semantics(container: true, child: new Text($"Row {index}")))),
        ]);
        tester.PumpWidget(new MaterialApp(home: new SizedBox(height: 600, child: new SingleChildScrollView(
            controller: controller,
            child: new Semantics(
                container: true,
                explicitChildNodes: true,
                child: new Semantics(container: true, explicitChildNodes: true, child: rows))))));

        controller.JumpTo(RowHeight * 10);
        tester.PumpAndSettle();
        controller.JumpTo(RowHeight * 20);
        tester.PumpAndSettle();
        Assert.True(tester.GetSemantics(Find.Text("Row 11", skipOffstage: false)).IsHidden);
        Assert.False(tester.GetSemantics(Find.Text("Row 25", skipOffstage: false)).IsHidden);
        Assert.False(tester.GetSemantics(Find.Text("Row 31", skipOffstage: false)).IsHidden);

        controller.JumpTo(RowHeight * 10);
        tester.PumpAndSettle();
        Assert.False(tester.GetSemantics(Find.Text("Row 11", skipOffstage: false)).IsHidden);
        Assert.True(tester.GetSemantics(Find.Text("Row 31", skipOffstage: false)).IsHidden);
        handle.Dispose();
    }

    private static void AssertRowVisibility(FrameworkDartTester tester, double firstOffset)
    {
        double viewHeight = tester.GetSize(Find.ByType<ListView>()).Height;
        int visible = 0;
        int hidden = 0;
        for (int index = 0; index < RowCount; index++)
        {
            Finder row = Find.Text($"Row {index}", skipOffstage: false);
            if (!row.Evaluate().Any())
            {
                continue;
            }

            double top = index * RowHeight - firstOffset;
            bool onScreen = top < viewHeight && top + RowHeight > 0;
            Assert.True(
                tester.GetSemantics(row).IsHidden == !onScreen,
                $"Row {index} at {top} of {viewHeight}: IsHidden = {onScreen}");
            visible += onScreen ? 1 : 0;
            hidden += onScreen ? 0 : 1;
        }

        Assert.True(visible > 0, "No row is on the screen.");
        Assert.True(hidden > 0, "No row is in the cache area.");
    }

    /// <summary>
    /// Pushes <paramref name="page"/> on a nested navigator: unlike the root one of an app
    /// (<c>Clip.none</c>), it clips, which is what makes the rows of a page outside of it hidden.
    /// </summary>
    private static void PushPage(FrameworkDartTester tester, ListPage page)
    {
        var navigatorKey = new LabeledGlobalKey<NavigatorState>("navigator");
        tester.PumpWidget(new MaterialApp(
            home: new Navigator(
                key: navigatorKey,
                onGenerateRoute: static _ => new CupertinoPageRoute<object?>(
                    builder: static _ => new Center(child: new Text("Home"))))));
        navigatorKey.CurrentState!.Push(new CupertinoPageRoute<object?>(builder: _ => page.Build()));
    }

    private sealed class ListPage(string ancestor)
    {
        public ValueNotifier<int> Rows { get; } = new(0);

        public ValueNotifier<string> Status { get; } = new("loading");

        public ScrollController Controller { get; } = new();

        public Widget Build() => new Scaffold(
            appBar: new AppBar(title: new Text("Files")),
            body: new ValueListenableBuilder<int>(
                valueListenable: Rows,
                builder: (_, count, _) => count == 0 ? new Center(child: new Text("Loading")) : ancestor switch
                {
                    "clip" => new ClipRect(child: List(count)),
                    "pages" => new PageView(children: [List(count)]),
                    _ => List(count),
                }));

        // The container puts the scrollable's node one level below the node that the slide moves.
        private Widget List(int count) => new Semantics(
            container: true,
            explicitChildNodes: true,
            child: ListView.Builder(
                controller: Controller,
                itemExtent: RowHeight,
                itemCount: count,
                itemBuilder: (_, index) => index == 6
                    ? new Row(children: [new Text("Row 6"), StatusText()])
                    : new Text($"Row {index}")));

        private Widget StatusText() => new ValueListenableBuilder<string>(
            valueListenable: Status,
            builder: static (_, status, _) => new Text(status));
    }
}
