using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/lib/src/reorderable_list.dart
// Mirrors material-ui-src/test/reorderable_list_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class ReorderableListViewDartParityTests : IDisposable
{
    private const double ItemHeight = 48.0;

    // kLongPressTimeout + kPressTimeout.
    private static readonly TimeSpan LongPress = TimeSpan.FromMilliseconds(600);
    private static readonly TimeSpan PressTimeout = TimeSpan.FromMilliseconds(100);

    private static readonly CustomSemanticsAction MoveToStart = new(label: "Move to the start");
    private static readonly CustomSemanticsAction MoveToEnd = new(label: "Move to the end");
    private static readonly CustomSemanticsAction MoveUp = new(label: "Move up");
    private static readonly CustomSemanticsAction MoveDown = new(label: "Move down");
    private static readonly CustomSemanticsAction MoveLeft = new(label: "Move left");
    private static readonly CustomSemanticsAction MoveRight = new(label: "Move right");

    private readonly FrameworkDartTester _tester;
    private readonly List<string> _listItems = ["Item 1", "Item 2", "Item 3", "Item 4"];

    public ReorderableListViewDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        // flutter_test: defaultTargetPlatform == android.
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
        _tester = new FrameworkDartTester(fakeGestureTimers: true, semanticsEnabled: true);
    }

    public void Dispose()
    {
        _tester.Dispose();
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    private static Finder ByKey(string key) => Find.ByKey(new ValueKey<string>(key));

    private void OnReorderItem(int oldIndex, int newIndex)
    {
        string element = _listItems[oldIndex];
        _listItems.RemoveAt(oldIndex);
        _listItems.Insert(newIndex, element);
    }

    private static Widget Box(string label, double? width = null, double? height = null) =>
        new SizedBox(key: new ValueKey<string>(label), width: width, height: height, child: new Text(label));

    private Widget BuildList(
        Widget? header = null,
        Widget? footer = null,
        Axis scrollDirection = Axis.Vertical,
        bool reverse = false,
        EdgeInsets padding = default,
        TextDirection textDirection = TextDirection.Ltr,
        TargetPlatform? platform = null) =>
        new MaterialApp(
            theme: new ThemeData(platform: platform),
            home: new Directionality(
                textDirection: textDirection,
                child: SizedBox.Square(
                    dimension: ItemHeight * 10,
                    child: new ReorderableListView(
                        header: header,
                        footer: footer,
                        scrollDirection: scrollDirection,
                        onReorderItem: OnReorderItem,
                        reverse: reverse,
                        padding: padding,
                        children: [.. _listItems.Select(item => Box(item, ItemHeight, ItemHeight))]))));

    private static Widget Home(Widget list, double height = ItemHeight * 10) =>
        new MaterialApp(home: new SizedBox(height: height, child: list));

    private TestGesture StartGesture(Offset location, PointerDeviceKind kind = PointerDeviceKind.Touch)
    {
        TestGesture gesture = _tester.CreateGesture(kind: kind);
        gesture.Down(location);
        return gesture;
    }

    private void LongPressDrag(Offset start, Offset end)
    {
        TestGesture drag = StartGesture(start);
        _tester.Pump(LongPress);
        drag.MoveTo(end);
        _tester.Pump(PressTimeout);
        drag.Up();
        _tester.PumpAndSettle();
    }

    private Offset CenterOf(string text) => _tester.GetCenter(Find.Text(text));

    [Fact]
    public void ReorderIsNotTriggeredWithASingleChild()
    {
        bool called = false;
        _tester.PumpWidget(Home(new ReorderableListView(
            header: new Text("Header"),
            onReorderItem: (_, _) => called = true,
            children: [Box("Item 1", ItemHeight, ItemHeight)])));
        TestGesture drag = StartGesture(CenterOf("Item 1"));
        _tester.Pump(LongPress);
        drag.MoveTo(_tester.GetBottomLeft(Find.Text("Item 1")) * 2.0);
        drag.Up();
        Assert.False(called);
        _tester.PumpAndSettle();
        Assert.False(called);
    }

    [Fact]
    public void ReordersItsContentsOnlyWhenADragFinishes()
    {
        string[] original = [.. _listItems];
        _tester.PumpWidget(BuildList());
        TestGesture drag = StartGesture(CenterOf("Item 1"));
        _tester.Pump(LongPress);
        Assert.Equal(original, _listItems);
        drag.MoveTo(CenterOf("Item 4"));
        Assert.Equal(original, _listItems);
        drag.Up();
        _tester.PumpAndSettle();
        Assert.Equal(["Item 2", "Item 3", "Item 1", "Item 4"], _listItems);
    }

    [Theory]
    [InlineData(Axis.Vertical, null)]
    [InlineData(Axis.Vertical, "Header")]
    [InlineData(Axis.Vertical, "Footer")]
    [InlineData(Axis.Horizontal, null)]
    [InlineData(Axis.Horizontal, "Header")]
    [InlineData(Axis.Horizontal, "Footer")]
    public void ReordersFromTheTopToTheBottom(Axis axis, string? edge)
    {
        Widget List() => BuildList(
            header: edge == "Header" ? new Text(edge) : null,
            footer: edge == "Footer" ? new Text(edge) : null,
            scrollDirection: axis);
        _tester.PumpWidget(List());
        Offset beyond = axis == Axis.Vertical ? new Offset(0.0, ItemHeight * 2) : new Offset(ItemHeight * 2, 0.0);
        LongPressDrag(CenterOf("Item 1"), CenterOf("Item 4") + beyond);
        Assert.Equal(["Item 2", "Item 3", "Item 4", "Item 1"], _listItems);

        _tester.PumpWidget(List());
        LongPressDrag(CenterOf("Item 4"), CenterOf("Item 3"));
        Assert.Equal(["Item 2", "Item 4", "Item 3", "Item 1"], _listItems);
        if (edge is not null)
        {
            Assert.True(_tester.Any(Find.Text(edge)));
        }
    }

    [Theory]
    [InlineData(Axis.Vertical, 4, 1, new[] { 4, 1, 2, 3 })]
    [InlineData(Axis.Vertical, 3, 2, new[] { 1, 3, 2, 4 })]
    [InlineData(Axis.Horizontal, 4, 1, new[] { 4, 1, 2, 3 })]
    [InlineData(Axis.Horizontal, 3, 2, new[] { 1, 3, 2, 4 })]
    public void ReordersUpwards(Axis axis, int from, int to, int[] expected)
    {
        _tester.PumpWidget(BuildList(scrollDirection: axis));
        LongPressDrag(CenterOf($"Item {from}"), CenterOf($"Item {to}"));
        Assert.Equal(expected.Select(i => $"Item {i}"), _listItems);
    }

    [Theory]
    [InlineData(Axis.Vertical)]
    [InlineData(Axis.Horizontal)]
    public void TheDropAreaKeepsTheListExtent(Axis axis)
    {
        Widget Item(string label, double extent) => axis == Axis.Vertical
            ? Box(label, height: extent)
            : Box(label, width: extent);
        Widget list = new ReorderableListView(
            scrollDirection: axis,
            onReorderItem: (_, _) => { },
            children:
            [
                Item("Normal item", ItemHeight),
                Item("Tall item", ItemHeight * 2),
                Item("Last item", ItemHeight),
            ]);
        _tester.PumpWidget(new MaterialApp(home: axis == Axis.Vertical
            ? new SizedBox(height: ItemHeight * 10, child: list)
            : new SizedBox(width: ItemHeight * 10, child: list)));

        void ExpectExtent() => Assert.Equal(
            4 * ItemHeight,
            _tester.RenderObject<RenderSliverList>(Find.ByType<SliverList>()).Geometry!.MaxPaintExtent);
        ExpectExtent();
        foreach (string dragged in (string[])["Normal item", "Tall item"])
        {
            TestGesture drag = StartGesture(CenterOf(dragged));
            _tester.Pump(LongPress);
            _tester.PumpAndSettle();
            ExpectExtent();
            drag.MoveTo(CenterOf("Last item"));
            _tester.PumpAndSettle();
            ExpectExtent();
            drag.Up();
            _tester.PumpAndSettle();
            ExpectExtent();
        }
    }

    [Theory]
    [InlineData(Axis.Vertical)]
    [InlineData(Axis.Horizontal)]
    public void PreservesChildrenStatesWhenTheParentChangesTheOrder(Axis axis)
    {
        Widget List(params string[] keys) => new MaterialApp(home: new ReorderableListView(
            scrollDirection: axis,
            onReorderItem: (_, _) => { },
            children: [.. keys.Select(key => new CheckedItem(new ValueKey<string>(key)))]));
        bool Checked(string key) => ((CheckedItemState)((StatefulElement)_tester.Element(ByKey(key))).State).Checked;

        _tester.PumpWidget(List("A", "B", "C"));
        _tester.Tap(ByKey("A"));
        _tester.PumpAndSettle();
        Assert.True(Checked("A"));
        Assert.False(Checked("B"));

        _tester.PumpWidget(List("B", "C", "A"));
        Assert.False(Checked("B"));
        Assert.False(Checked("C"));
        Assert.True(Checked("A"));
    }

    [Theory]
    [InlineData(Axis.Vertical)]
    [InlineData(Axis.Horizontal)]
    public void PreservesChildElementsWhenRebuilt(Axis axis)
    {
        Widget List() => new MaterialApp(home: SizedBox.Square(
            dimension: 100.0,
            child: new ReorderableListView(
                scrollDirection: axis,
                onReorderItem: (_, _) => { },
                children: [new SizedBox(key: new ValueKey<string>("key"), width: 10.0, height: 10.0)])));
        _tester.PumpWidget(List());
        Element before = _tester.Element(ByKey("key"));
        _tester.PumpWidget(List());
        Assert.Same(before, _tester.Element(ByKey("key")));
    }

    [Fact]
    public void UsesThePrimaryScrollControllerWhenAvailable()
    {
        Widget list = new ReorderableListView(
            onReorderItem: (_, _) => { },
            children: [Box("C", 100.0, 100.0), Box("B", 100.0, 100.0), Box("A", 100.0, 100.0)]);
        for (int i = 0; i < 2; i++)
        {
            var controller = new ScrollController();
            _tester.PumpWidget(new MaterialApp(home: new PrimaryScrollController(
                controller: controller,
                child: new SizedBox(width: 100.0, height: 100.0, child: list))));
            Assert.Same(controller, _tester.Widget<Scrollable>(Find.ByType<Scrollable>()).Controller);
        }
    }

    [Fact]
    public void CustomScrollControllerIsUsedForScrollingAndDragging()
    {
        using var controller = new ScrollController();
        _tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new SizedBox(
            height: 150.0,
            child: new ReorderableListView(
                scrollController: controller,
                onReorderItem: (_, _) => { },
                children: [Box("C", 100.0, 100.0), Box("B", 100.0, 100.0), Box("A", 100.0, 100.0)])))));

        controller.AnimateTo(40.0, TimeSpan.FromMilliseconds(200), Curves.Linear);
        _tester.PumpAndSettle();
        double listTop = _tester.GetTopLeft(Find.ByType<ReorderableListView>()).Dy;
        Assert.Equal(listTop - 40.0, _tester.GetTopLeft(ByKey("C")).Dy, 6);

        _tester.Drag(Find.Text("B"), new Offset(0.0, -100.0));
        Assert.Equal(120.0, controller.Offset, 6);
    }

    [Fact]
    public void AutoScrollingIsFastEnough()
    {
        using var controller = new ScrollController();
        _tester.PumpWidget(new MaterialApp(home: new Scaffold(body: ReorderableListView.Builder(
            scrollController: controller,
            itemCount: 100,
            itemBuilder: (_, index) => new Text("data", key: new ValueKey<int>(index)),
            onReorderItem: (_, _) => { }))));

        TestGesture drag = StartGesture(_tester.GetCenter(Find.ByKey(new ValueKey<int>(0))));
        _tester.Pump(LongPress);
        Offset bottomRight = _tester.GetBottomRight(Find.ByType<ReorderableListView>());
        // Drag enough for move to start.
        drag.MoveTo(new Offset(bottomRight.Dx / 2.0, bottomRight.Dy));
        _tester.Pump();
        // A fixed value makes sure the default velocity scalar is bigger than a certain amount.
        const double minimumDistancePer5Ms = 1.7;
        for (int i = 1; i <= 4; i++)
        {
            _tester.Pump(TimeSpan.FromMilliseconds(5));
            Assert.True(controller.Offset > minimumDistancePer5Ms * i, $"{controller.Offset} after {i * 5} ms");
        }

        drag.Up();
        _tester.PumpAndSettle();
    }

    private static Widget Bare(Widget child) => new Localizations(
        locale: new Locale("en"),
        delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
        child: SizedBox.Square(
            dimension: 100.0,
            child: new Directionality(textDirection: TextDirection.Ltr, child: child)));

    private static ReorderableListView SmallList() => new(
        onReorderItem: (_, _) => { },
        children: [Box("C", 100.0, 100.0), Box("B", 100.0, 100.0), Box("A", 100.0, 100.0)]);

    [Fact]
    public void BuildsWithoutAPrimaryScrollController()
    {
        _tester.PumpWidget(Bare(new Overlay(initialEntries: [new OverlayEntry(builder: _ => SmallList())])));
        Assert.Null(_tester.TakeException());
        Assert.True(_tester.Any(ByKey("C")));
    }

    [DebugOnlyFact]
    public void ThrowsWithoutAnOverlay()
    {
        _tester.PumpWidget(Bare(SmallList()));
        FlutterError error = Assert.IsType<FlutterError>(_tester.TakeException());
        Assert.Contains("No Overlay widget found", error.ToString());
        Assert.Contains("ReorderableListView widgets require an Overlay widget ancestor", error.ToString());
    }

    [DebugOnlyFact]
    public void ThrowsWhenAChildHasNoKey()
    {
        _tester.PumpWidget(new MaterialApp(home: ReorderableListView.Builder(
            itemBuilder: (_, index) => new SizedBox(child: new Text($"Item {index}")),
            itemCount: 3,
            onReorderItem: (_, _) => { })));
        FlutterError error = Assert.IsType<FlutterError>(_tester.TakeException());
        Assert.Contains("Every item of ReorderableListView must have a key.", error.ToString());
    }

    private IReadOnlyDictionary<CustomSemanticsAction, Action> SemanticsActions(int index) =>
        _tester.Widget<Semantics>(
            Find.Ancestor(of: ByKey(_listItems[index]), matching: Find.ByType<Semantics>()).First)
            .Properties.CustomSemanticsActions!;

    private void InvokeAction(int index, CustomSemanticsAction action, params int[] expected)
    {
        SemanticsActions(index)[action]();
        _tester.PumpAndSettle();
        Assert.Equal(expected.Select(i => $"Item {i}"), _listItems);
    }

    [Theory]
    [InlineData(Axis.Vertical, TextDirection.Ltr)]
    [InlineData(Axis.Vertical, TextDirection.Rtl)]
    [InlineData(Axis.Horizontal, TextDirection.Ltr)]
    [InlineData(Axis.Horizontal, TextDirection.Rtl)]
    public void ProvidesAndRunsTheAccessibilityActions(Axis axis, TextDirection direction)
    {
        void Pump() => _tester.PumpWidget(BuildList(scrollDirection: axis, textDirection: direction));
        (CustomSemanticsAction before, CustomSemanticsAction after) = (axis, direction) switch
        {
            (Axis.Vertical, _) => (MoveUp, MoveDown),
            (_, TextDirection.Ltr) => (MoveLeft, MoveRight),
            _ => (MoveRight, MoveLeft),
        };

        Pump();
        Assert.Equal(
            new HashSet<CustomSemanticsAction> { after, MoveToEnd },
            SemanticsActions(0).Keys.ToHashSet());
        for (int i = 1; i < 3; i++)
        {
            Assert.Equal(
                new HashSet<CustomSemanticsAction> { MoveToStart, before, after, MoveToEnd },
                SemanticsActions(i).Keys.ToHashSet());
        }

        Assert.Equal(
            new HashSet<CustomSemanticsAction> { MoveToStart, before },
            SemanticsActions(3).Keys.ToHashSet());

        InvokeAction(0, MoveToEnd, 2, 3, 4, 1);
        Pump();
        InvokeAction(0, after, 3, 2, 4, 1);
        Pump();
        InvokeAction(1, MoveToEnd, 3, 4, 1, 2);
        Pump();
        InvokeAction(1, after, 3, 1, 4, 2);
        Pump();
        InvokeAction(2, before, 3, 4, 1, 2);
        Pump();
        InvokeAction(2, MoveToStart, 1, 3, 4, 2);
        Pump();
        InvokeAction(3, MoveToStart, 2, 1, 3, 4);
        Pump();
        InvokeAction(3, before, 2, 1, 4, 3);
    }

    [Fact]
    public void DoesNotHideTheSemanticsOfAChild()
    {
        _tester.PumpWidget(Home(new ReorderableListView(
            onReorderItem: (_, _) => { },
            children:
            [
                Box("List tile 1", height: ItemHeight),
                new SizedBox(
                    key: new ValueKey<string>("Switch tile"),
                    height: ItemHeight,
                    child: new global::Plumix.Material.Material(child: new SwitchListTile(
                        title: new Text("Switch tile"),
                        value: true,
                        onChanged: _ => { }))),
                Box("List tile 2", height: ItemHeight),
            ])));
        SemanticsNode node = _tester.GetSemantics(ByKey("Switch tile"));
        Assert.Equal(4, node.GetSemanticsData().CustomSemanticsActionIds!.Count);
        Assert.Equal("Switch tile", _tester.GetSemantics(Find.Text("Switch tile")).GetSemanticsData().Label);
    }

    [DebugOnlyFact]
    public void BuilderAssertsOnANegativeItemCount() => Assert.Throws<AssertionError>(() =>
        ReorderableListView.Builder((_, _) => new SizedBox(), itemCount: -1, onReorderItem: (_, _) => { }));

    [Fact]
    public void BuilderOnlyCreatesTheChildrenItNeeds()
    {
        var created = new SortedSet<int>();
        _tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(fontFamily: TestFonts.Ahem),
            home: ReorderableListView.Builder(
                itemBuilder: (_, index) =>
                {
                    created.Add(index);
                    return new SizedBox(key: new ValueKey<int>(index), height: ItemHeight);
                },
                itemCount: 1000,
                scrollCacheExtent: ScrollCacheExtent.Viewport(0.8),
                onReorderItem: (_, _) => { })));
        // (600 + the cache extent of 0.8 viewports) / 48.
        Assert.Equal(Enumerable.Range(0, 23), created);
    }

    [Theory]
    [InlineData(Axis.Vertical, null, false, null, new double[] { 10, 20, 770, 68 }, new double[] { 10, 164, 770, 212 })]
    [InlineData(
        Axis.Horizontal, null, false, null, new double[] { 10, 20, 58, 560 }, new double[] { 154, 20, 202, 560 })]
    [InlineData(
        Axis.Vertical, "header", false,
        new double[] { 10, 20, 770, 30 }, new double[] { 10, 30, 770, 78 }, new double[] { 10, 174, 770, 222 })]
    [InlineData(
        Axis.Vertical, "footer", false,
        new double[] { 10, 212, 770, 222 }, new double[] { 10, 20, 770, 68 }, new double[] { 10, 164, 770, 212 })]
    [InlineData(
        Axis.Vertical, "header", true,
        new double[] { 10, 550, 770, 560 }, new double[] { 10, 502, 770, 550 }, new double[] { 10, 358, 770, 406 })]
    [InlineData(
        Axis.Vertical, "footer", true,
        new double[] { 10, 358, 770, 368 }, new double[] { 10, 512, 770, 560 }, new double[] { 10, 368, 770, 416 })]
    [InlineData(
        Axis.Horizontal, "header", false,
        new double[] { 10, 20, 20, 560 }, new double[] { 20, 20, 68, 560 }, new double[] { 164, 20, 212, 560 })]
    [InlineData(
        Axis.Horizontal, "footer", false,
        new double[] { 202, 20, 212, 560 }, new double[] { 10, 20, 58, 560 }, new double[] { 154, 20, 202, 560 })]
    [InlineData(
        Axis.Horizontal, "header", true,
        new double[] { 760, 20, 770, 560 }, new double[] { 712, 20, 760, 560 }, new double[] { 568, 20, 616, 560 })]
    [InlineData(
        Axis.Horizontal, "footer", true,
        new double[] { 568, 20, 578, 560 }, new double[] { 722, 20, 770, 560 }, new double[] { 578, 20, 626, 560 })]
    public void PaddingIsSplitBetweenHeaderListAndFooter(
        Axis axis,
        string? edge,
        bool reverse,
        double[]? edgeRect,
        double[] first,
        double[] last)
    {
        Widget? Edge(string name) => edge == name
            ? new SizedBox(
                key: new ValueKey<string>(name),
                width: axis == Axis.Horizontal ? 10.0 : null,
                height: axis == Axis.Vertical ? 10.0 : null)
            : null;
        _tester.PumpWidget(BuildList(
            header: Edge("header"),
            footer: Edge("footer"),
            scrollDirection: axis,
            reverse: reverse,
            padding: EdgeInsets.FromLTRB(10, 20, 30, 40)));

        void ExpectRect(double[] expected, string key)
        {
            Rect rect = _tester.GetRect(ByKey(key));
            Assert.Equal(expected, new[] { rect.Left, rect.Top, rect.Right, rect.Bottom });
        }

        if (edge is not null)
        {
            ExpectRect(edgeRect!, edge);
        }

        ExpectRect(first, "Item 1");
        ExpectRect(last, "Item 4");
    }

    [Fact]
    public void CanBeReversed()
    {
        _tester.PumpWidget(new MaterialApp(home: new ReorderableListView(
            reverse: true,
            onReorderItem: (_, _) => { },
            children: [Box("A"), Box("B"), Box("C")])));
        Assert.True(CenterOf("A").Dy > CenterOf("B").Dy);
    }

    [Fact]
    public void OneItemInFlexibleDoesNotAssertWhenDraggedToTheEdge()
    {
        _tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Column(children:
        [
            new Flexible(child: new ReorderableListView(
                onReorderItem: (_, _) => { },
                children: [new ListTile(key: new ValueKey<string>("Item 1"), title: new Text("Item 1"))])),
        ]))));
        _tester.PumpAndSettle();
        TestGesture gesture = StartGesture(_tester.GetCenter(ByKey("Item 1")));
        _tester.Pump();
        gesture.MoveTo(_tester.GetBottomRight(Find.ByType<Scaffold>()) - new Offset(10.0, 10.0));
        _tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Null(_tester.TakeException());
        gesture.Up();
        _tester.PumpAndSettle();
    }

    [Fact]
    public void AnItemPutBackInPlaceDoesNotMove()
    {
        _tester.PumpWidget(Home(new ReorderableListView(
            onReorderItem: (_, _) => { },
            children:
            [
                Box("First item", height: ItemHeight),
                Box("Test item", height: ItemHeight),
                Box("Last item", height: ItemHeight),
            ])));
        Offset Position() => _tester.GetTopLeft(ByKey("Test item"));
        Offset start = Position();
        TestGesture gesture = StartGesture(_tester.GetCenter(ByKey("Test item")));
        _tester.Pump(LongPress);
        Assert.Equal(start, Position());
        gesture.Up();
        _tester.Pump();
        Assert.Equal(start, Position());
        _tester.PumpAndSettle();
        Assert.Equal(start, Position());
    }

    [Theory]
    [InlineData(TargetPlatform.Linux, true)]
    [InlineData(TargetPlatform.MacOS, true)]
    [InlineData(TargetPlatform.Windows, true)]
    [InlineData(TargetPlatform.Android, false)]
    [InlineData(TargetPlatform.IOS, false)]
    [InlineData(TargetPlatform.Fuchsia, false)]
    public void OnlyDesktopPlatformsHaveDragHandles(TargetPlatform platform, bool handles)
    {
        PlatformDefaults.DebugTargetPlatformOverride = platform;
        _tester.PumpWidget(BuildList());
        Finds.NWidgets(Find.ByIcon(Icons.DragHandle), handles ? 4 : 0);
        Finds.NWidgets(Find.ByType<ReorderableDelayedDragStartListener>(), handles ? 0 : 4);
    }

    [Theory]
    [InlineData(Axis.Vertical)]
    [InlineData(Axis.Horizontal)]
    public void DragHandlesAreEightPixelsFromTheEdge(Axis axis)
    {
        _tester.PumpWidget(BuildList(scrollDirection: axis, platform: TargetPlatform.MacOS));
        Finder handle = Find.ByIcon(Icons.DragHandle).First;
        Size list = _tester.GetSize(Find.ByType<ReorderableListView>());
        Offset item = _tester.GetCenter(ByKey("Item 1"));
        if (axis == Axis.Vertical)
        {
            Assert.Equal(item.Dy, _tester.GetCenter(handle).Dy);
            Assert.Equal(list.Width - 8.0, _tester.GetTopRight(handle).Dx);
        }
        else
        {
            Assert.Equal(item.Dx, _tester.GetCenter(handle).Dx);
            Assert.Equal(list.Height - 8.0, _tester.GetBottomRight(handle).Dy);
        }
    }

    private static Widget PressItem(int item, int index) => new SizedBox(
        key: new ValueKey<int>(item),
        height: 100.0,
        child: new ReorderableDragStartListener(
            index: index,
            child: new Row(
                crossAxisAlignment: CrossAxisAlignment.Start,
                children: [new Text($"item {item}")])));

    // Regression test for https://github.com/flutter/flutter/issues/74840
    [Fact]
    public void TheDraggedItemMayBeUnmountedAndRebuiltDuringTheDrag()
    {
        List<int> items = [.. Enumerable.Range(0, 100)];
        _tester.PumpWidget(new MaterialApp(home: ReorderableListView.Builder(
            itemBuilder: (_, index) => PressItem(items[index], index),
            buildDefaultDragHandles: false,
            itemCount: items.Count,
            onReorderItem: (from, to) =>
            {
                int item = items[from];
                items.RemoveAt(from);
                items.Insert(to, item);
            })));

        // Off the bottom of the screen, which should autoscroll until we hit the end of the list.
        TestGesture drag = StartGesture(CenterOf("item 0"));
        _tester.Pump(PressTimeout);
        drag.MoveBy(new Offset(0.0, 700.0));
        _tester.Pump(TimeSpan.FromSeconds(30));
        _tester.PumpAndSettle();
        for (int i = 95; i < 100; i++)
        {
            Assert.True(_tester.Any(Find.Text($"item {i}")), $"item {i}");
        }

        // Back off the top of the list; the contents should not be in both places.
        drag.MoveBy(new Offset(0.0, -1400.0));
        _tester.Pump(TimeSpan.FromSeconds(30));
        _tester.PumpAndSettle();
        drag.Up();
        _tester.PumpAndSettle();
        for (int i = 0; i < 6; i++)
        {
            Finds.OneWidget(Find.Text($"item {i}"));
        }

        Assert.Equal(Enumerable.Range(0, 100), items);
    }

    [Fact]
    public void ReportsTheStartAndTheEnd()
    {
        List<int> items = [.. Enumerable.Range(0, 8)];
        int? startIndex = null;
        int? endIndex = null;
        _tester.PumpWidget(new MaterialApp(home: ReorderableListView.Builder(
            itemBuilder: (_, index) => PressItem(items[index], index),
            buildDefaultDragHandles: false,
            itemCount: items.Count,
            onReorderItem: (from, to) =>
            {
                int item = items[from];
                items.RemoveAt(from);
                items.Insert(to, item);
            },
            onReorderStart: index => startIndex = index,
            onReorderEnd: index => endIndex = index)));

        void DragItem0(double dy, int expectedStart, int expectedEnd)
        {
            startIndex = endIndex = null;
            TestGesture drag = StartGesture(CenterOf("item 0"));
            _tester.Pump(PressTimeout);
            // Drag enough for move to start.
            drag.MoveBy(new Offset(0.0, 20.0));
            Assert.Equal(expectedStart, startIndex);
            Assert.Null(endIndex);
            drag.MoveBy(new Offset(0.0, dy));
            _tester.PumpAndSettle();
            drag.Up();
            _tester.PumpAndSettle();
            Assert.Equal(expectedEnd, endIndex);
        }

        // From index 0 to index 3: the insertion index still counts the dragged item.
        DragItem0(300.0, 0, 3);
        DragItem0(-200.0, 2, 0);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ItemExtentAndPrototypeItemFixTheExtent(bool prototype)
    {
        _tester.PumpWidget(new MaterialApp(home: new Scaffold(body: ReorderableListView.Builder(
            itemBuilder: (_, index) => new SizedBox(
                key: new ValueKey<int>(index),
                height: 20.0 + index * 10.0,
                child: new ReorderableDragStartListener(index: index, child: new Text($"{index}"))),
            itemCount: 3,
            itemExtent: prototype ? null : 30.0,
            prototypeItem: prototype ? new SizedBox(height: 30.0) : null,
            onReorderItem: (_, _) => { }))));
        for (int i = 0; i < 3; i++)
        {
            Assert.Equal(30.0, _tester.GetSize(Find.ByKey(new ValueKey<int>(i))).Height);
        }
    }

    [Fact]
    public void AutoScrollSpeedIsConfigurable()
    {
        double Scroll(double scalar)
        {
            using var controller = new ScrollController();
            _tester.PumpWidget(new MaterialApp(home: ReorderableListView.Builder(
                itemBuilder: (_, index) => PressItem(index, index),
                itemCount: 10,
                onReorderItem: (_, _) => { },
                scrollController: controller,
                autoScrollerVelocityScalar: scalar)));
            TestGesture drag = StartGesture(CenterOf("item 0"));

            // Just enough to touch the edge, so the auto scroller is not yet triggered.
            drag.MoveBy(new Offset(0.0, 500.0));
            PumpFor(200, 50);
            Assert.Equal(0.0, controller.Offset);

            // A little bit more so the auto scroller triggers.
            drag.MoveBy(new Offset(0.0, 50.0));
            PumpFor(600, (int)Math.Round(1000.0 / scalar));
            drag.Up();
            double offset = controller.Offset;
            _tester.PumpWidget(new SizedBox());
            return offset;
        }

        void PumpFor(int duration, int interval)
        {
            _tester.Pump();
            for (int times = (int)Math.Ceiling((double)duration / interval); times > 0; times--)
            {
                _tester.Pump(TimeSpan.FromMilliseconds(interval + 1));
            }
        }

        Assert.Equal(4.0, Scroll(20.0) / Scroll(5.0), 6);
    }

    [Fact]
    public void DragBoundaryDefinesTheBoundary()
    {
        _tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Container(
            margin: EdgeInsets.Only(top: 100.0),
            height: 300.0,
            child: new DragBoundary(child: ReorderableListView.Builder(
                itemBuilder: (_, index) => new ReorderableDragStartListener(
                    key: new ValueKey<int>(index),
                    index: index,
                    child: new Text($"{index}")),
                itemCount: 5,
                onReorderItem: (_, _) => { }))))));

        void DragTo(double dy, Func<Offset> position, Offset expected)
        {
            TestGesture drag = StartGesture(CenterOf("0"));
            _tester.Pump(TimeSpan.FromMilliseconds(500));
            drag.MoveBy(new Offset(0.0, dy));
            _tester.PumpAndSettle();
            Assert.Equal(expected, position());
            drag.Up();
            _tester.PumpAndSettle();
        }

        DragTo(-400.0, () => _tester.GetTopLeft(Find.Text("0")), new Offset(0.0, 100.0));
        DragTo(800.0, () => _tester.GetBottomLeft(Find.Text("0")), new Offset(0.0, 400.0));
    }

    [Theory]
    [InlineData(TargetPlatform.Linux, false)]
    [InlineData(TargetPlatform.MacOS, false)]
    [InlineData(TargetPlatform.Windows, false)]
    [InlineData(TargetPlatform.MacOS, true)]
    public void TheDragHandleCursorFollowsTheDraggedState(TargetPlatform platform, bool custom)
    {
        PlatformDefaults.DebugTargetPlatformOverride = platform;
        MouseCursor idle = custom ? SystemMouseCursors.ResizeColumn : SystemMouseCursors.Grab;
        MouseCursor dragged = custom ? SystemMouseCursors.Copy : SystemMouseCursors.Grabbing;
        _tester.PumpWidget(new MaterialApp(home: new Scaffold(body: ReorderableListView.Builder(
            mouseCursor: custom
                ? WidgetStateMouseCursor.ResolveWith(states => states.Contains(WidgetState.Dragged) ? dragged : idle)
                : null,
            itemBuilder: (_, index) => new ReorderableDragStartListener(
                key: new ValueKey<int>(index),
                index: index,
                child: new Text($"{index}")),
            itemCount: 5,
            onReorderItem: (_, _) => { }))));

        MouseCursor Cursor() => _tester.Widget<MouseRegion>(Find.Ancestor(
            of: Find.ByIcon(Icons.DragHandle).First,
            matching: Find.ByType<MouseRegion>()).First).Cursor;
        Assert.Same(idle, Cursor());
        TestGesture gesture = StartGesture(
            _tester.GetCenter(Find.ByIcon(Icons.DragHandle).First),
            PointerDeviceKind.Mouse);
        _tester.Pump(TimeSpan.FromMilliseconds(500));
        Assert.Same(dragged, Cursor());
        gesture.Up();
        _tester.PumpAndSettle();
        Assert.Same(idle, Cursor());
    }

    [Fact]
    public void DoesNotCrashAtZeroArea()
    {
        _tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(
            child: new ReorderableListView(
                onReorderItem: (_, _) => { },
                children:
                [
                    new Text("X", key: new ValueKey<string>("x")),
                    new Text("Y", key: new ValueKey<string>("y")),
                ])))));
        Assert.Equal(default, _tester.GetSize(Find.ByType<ReorderableListView>()));
    }

    private sealed class CheckedItem(Key key) : StatefulWidget(key)
    {
        public override State CreateState() => new CheckedItemState();
    }

    private sealed class CheckedItemState : State<CheckedItem>
    {
        public bool Checked { get; private set; }

        public override Widget Build(BuildContext context) => SizedBox.Square(
            dimension: 48.0,
            child: new global::Plumix.Material.Material(
                child: new Checkbox(value: Checked, onChanged: value => Checked = value ?? false)));
    }
}
