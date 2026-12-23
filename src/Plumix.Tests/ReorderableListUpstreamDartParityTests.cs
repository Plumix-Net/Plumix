using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using static Plumix.Tests.UpstreamDartMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/reorderable_list_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ReorderableListUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly double ItemHeight = 48.0;

    private static readonly List<string> OriginalListItems = ["Item 1", "Item 2", "Item 3", "Item 4"];

    private List<string> _listItems = null!;

    private void OnReorderItem(int oldIndex, int newIndex)
    {
        string element = _listItems.TakeAt(oldIndex);
        _listItems.Insert(newIndex, element);
    }

    private static Widget ListItemToWidget(string listItem)
    {
        return new SizedBox(
            key: new ValueKey<string>(listItem),
            height: ItemHeight,
            width: ItemHeight,
            child: new Text(listItem));
    }

    private Widget Build(
        Widget? header = null,
        Widget? footer = null,
        Axis scrollDirection = Axis.Vertical,
        bool reverse = false,
        EdgeInsets? padding = null,
        TextDirection textDirection = TextDirection.Ltr,
        TargetPlatform? platform = null)
    {
        EdgeInsets paddingValue = padding ?? EdgeInsets.Zero;
        return new MaterialApp(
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
                        padding: paddingValue,
                        children: _listItems.Select<string, Widget>(ListItemToWidget).ToList()))));
    }

    private void SetUp1()
    {
        // Copy the original list into listItems.
        _listItems = OriginalListItems.ToList();
    }

    [Fact(DisplayName = "reorder is not triggered when children length is less or equals to 1")]
    public void ReorderIsNotTriggeredWhenChildrenLengthIsLessOrEqualsTo1()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool onReorderWasCalled = false;
        List<string> currentListItems = _listItems.Take(1).ToList();
        var reorderableListView = new ReorderableListView(
            header: new Text("Header"),
            onReorderItem: (_, _) => onReorderWasCalled = true,
            children: currentListItems.Select<string, Widget>(ListItemToWidget).ToList());
        List<string> currentOriginalListItems = OriginalListItems.Take(1).ToList();
        tester.PumpWidget(new MaterialApp(home: new SizedBox(height: ItemHeight * 10, child: reorderableListView)));
        Assert.Equal(currentOriginalListItems, currentListItems);
        TestGesture drag = tester.StartGesture(tester.GetCenter(Find.Text("Item 1")), PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout + GestureConstants.PressTimeout);
        Assert.Equal(currentOriginalListItems, currentListItems);
        drag.MoveTo(tester.GetBottomLeft(Find.Text("Item 1")) * 2.0);
        Assert.Equal(currentOriginalListItems, currentListItems);
        drag.Up();
        Assert.False(onReorderWasCalled);
        Assert.Equal(new List<string> { "Item 1" }, currentListItems);
    }

    [Fact(DisplayName = "allows reordering inside the middle of the widget")]
    public void AllowsReorderingInsideTheMiddleOfTheWidget()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Build());
        Assert.Equal(OriginalListItems, _listItems);
        LongPressDrag(tester, tester.GetCenter(Find.Text("Item 3")), tester.GetCenter(Find.Text("Item 2")));
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 1", "Item 3", "Item 2", "Item 4" }, _listItems);
    }

    [Fact(DisplayName = "properly reorders with a header")]
    public void ProperlyReordersWithAHeader()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Build(header: new Text("Header Text")));
        Finds.OneWidget(Find.Text("Header Text"));
        Assert.Equal(OriginalListItems, _listItems);
        LongPressDrag(
            tester,
            tester.GetCenter(Find.Text("Item 1")),
            tester.GetCenter(Find.Text("Item 4")) + new Offset(0.0, ItemHeight * 2));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Header Text"));
        Assert.Equal(new List<string> { "Item 2", "Item 3", "Item 4", "Item 1" }, _listItems);
    }

    [Fact(DisplayName = "properly reorders with a footer")]
    public void ProperlyReordersWithAFooter()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Build(footer: new Text("Footer Text")));
        Finds.OneWidget(Find.Text("Footer Text"));
        Assert.Equal(OriginalListItems, _listItems);
        LongPressDrag(
            tester,
            tester.GetCenter(Find.Text("Item 1")),
            tester.GetCenter(Find.Text("Item 4")) + new Offset(0.0, ItemHeight * 2));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Footer Text"));
        Assert.Equal(new List<string> { "Item 2", "Item 3", "Item 4", "Item 1" }, _listItems);
    }

    [Fact(DisplayName = "properly determines the vertical drop area extents")]
    public void ProperlyDeterminesTheVerticalDropAreaExtents()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Widget reorderableListView = new ReorderableListView(
            onReorderItem: (_, _) => { },
            children: [
                new SizedBox(
                    key: new ValueKey<string>("Normal item"),
                    height: ItemHeight,
                    child: new Text("Normal item")),
                new SizedBox(
                    key: new ValueKey<string>("Tall item"),
                    height: ItemHeight * 2,
                    child: new Text("Tall item")),
                new SizedBox(key: new ValueKey<string>("Last item"), height: ItemHeight, child: new Text("Last item"))
            ]);
        tester.PumpWidget(new MaterialApp(home: new SizedBox(height: ItemHeight * 10, child: reorderableListView)));

        double GetListHeight()
        {
            RenderSliverList listScrollView = tester.RenderObject<RenderSliverList>(Find.ByType<SliverList>());
            return listScrollView.Geometry!.MaxPaintExtent;
        }

        double kDraggingListHeight = 4 * ItemHeight;
        // Drag a normal text item
        Assert.Equal(kDraggingListHeight, GetListHeight());
        TestGesture drag = tester.StartGesture(tester.GetCenter(Find.Text("Normal item")), PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout + GestureConstants.PressTimeout);
        tester.PumpAndSettle();
        Assert.Equal(kDraggingListHeight, GetListHeight());

        // Move it
        drag.MoveTo(tester.GetCenter(Find.Text("Last item")));
        tester.PumpAndSettle();
        Assert.Equal(kDraggingListHeight, GetListHeight());

        // Drop it
        drag.Up();
        tester.PumpAndSettle();
        Assert.Equal(kDraggingListHeight, GetListHeight());

        // Drag a tall item
        drag = tester.StartGesture(tester.GetCenter(Find.Text("Tall item")), PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout + GestureConstants.PressTimeout);
        tester.PumpAndSettle();
        Assert.Equal(kDraggingListHeight, GetListHeight());
        // Move it
        drag.MoveTo(tester.GetCenter(Find.Text("Last item")));
        tester.PumpAndSettle();
        Assert.Equal(kDraggingListHeight, GetListHeight());

        // Drop it
        drag.Up();
        tester.PumpAndSettle();
        Assert.Equal(kDraggingListHeight, GetListHeight());
    }

    [Fact(DisplayName = "Test custom ScrollController behavior when set")]
    public void TestCustomScrollControllerBehaviorWhenSet()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var firstBox = new ValueKey<string>("C");
        var secondBox = new ValueKey<string>("B");
        var thirdBox = new ValueKey<string>("A");
        var customController = new ScrollController();
        AddTearDown(() => customController.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new SizedBox(
            height: 150,
            child: new ReorderableListView(
                scrollController: customController,
                onReorderItem: (_, _) => { },
                children: [
                    new SizedBox(width: 100.0, height: 100.0, key: firstBox, child: new Text("C")),
                    new SizedBox(width: 100.0, height: 100.0, key: secondBox, child: new Text("B")),
                    new SizedBox(width: 100.0, height: 100.0, key: thirdBox, child: new Text("A"))
                ])))));

        // Check initial scroll offset of first list item relative to
        // the offset of the list view.
        customController.AnimateTo(40.0, duration: Ms(200), curve: Curves.Linear);
        tester.PumpAndSettle();
        Offset listViewTopLeft = tester.GetTopLeft(Find.ByType<ReorderableListView>());
        Offset firstBoxTopLeft = tester.GetTopLeft(Find.ByKey(firstBox));
        Assert.Equal(listViewTopLeft.Dy - 40.0, firstBoxTopLeft.Dy);

        // Drag the UI to see if the scroll controller updates accordingly
        tester.Drag(Find.Text("B"), new Offset(0.0, -100.0));
        listViewTopLeft = tester.GetTopLeft(Find.ByType<ReorderableListView>());
        firstBoxTopLeft = tester.GetTopLeft(Find.ByKey(firstBox));
        // Initial scroll controller offset: 40.0
        // Drag UI by 100.0 upwards vertically
        // First 20.0 px always ignored, so scroll offset is only
        // shifted by 80.0.
        // Final offset: 40.0 + 80.0 = 120.0
        // The total distance available to scroll is 300.0 - 150.0 = 150.0, or
        // height of the ReorderableListView minus height of the SizedBox. Since
        // The final offset is less than this, it's not limited.
        Assert.Equal(120.0, customController.Offset);
    }

    private IReadOnlyDictionary<CustomSemanticsAction, Action> GetSemanticsActions(int index)
    {
        var semantics = ((Semantics)Find.Ancestor(
            of: Find.ByKey(new ValueKey<string>(_listItems[index])),
            matching: Find.ByType<Semantics>()).Evaluate().First().Widget);
        return semantics.Properties.CustomSemanticsActions!;
    }

    private static readonly CustomSemanticsAction MoveToStart = new(label: "Move to the start");

    private static readonly CustomSemanticsAction MoveToEnd = new(label: "Move to the end");

    private static readonly CustomSemanticsAction MoveUp = new(label: "Move up");

    private static readonly CustomSemanticsAction MoveDown = new(label: "Move down");

    [Fact(DisplayName = "Provides the correct accessibility actions in LTR and RTL modes")]
    public void ProvidesTheCorrectAccessibilityActionsInLTRAndRTLModes()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // The a11y actions for a vertical list are the same in LTR and RTL modes.
        SemanticsHandle handle = tester.EnsureSemantics();
        foreach (TextDirection direction in Enum.GetValues<TextDirection>())
        {
            tester.PumpWidget(Build());

            // The first item can be moved down or to the end.
            IReadOnlyDictionary<CustomSemanticsAction, Action> firstSemanticsActions = GetSemanticsActions(0);
            Assert.Equal(2, firstSemanticsActions.Count);
            Assert.False(firstSemanticsActions.ContainsKey(MoveToStart));
            Assert.False(firstSemanticsActions.ContainsKey(MoveUp));
            Assert.True(firstSemanticsActions.ContainsKey(MoveDown));
            Assert.True(firstSemanticsActions.ContainsKey(MoveToEnd));

            // Items in the middle can be moved to the start, end, up or down.
            for (int i = 1; i < _listItems.Count - 1; i += 1)
            {
                IReadOnlyDictionary<CustomSemanticsAction, Action> ithSemanticsActions = GetSemanticsActions(i);
                Assert.Equal(4, ithSemanticsActions.Count);
                Assert.True(ithSemanticsActions.ContainsKey(MoveToStart));
                Assert.True(ithSemanticsActions.ContainsKey(MoveUp));
                Assert.True(ithSemanticsActions.ContainsKey(MoveDown));
                Assert.True(ithSemanticsActions.ContainsKey(MoveToEnd));
            }

            // The last item can be moved up or to the start.
            IReadOnlyDictionary<CustomSemanticsAction, Action> lastSemanticsActions =
                GetSemanticsActions(_listItems.Count
                - 1);
            Assert.Equal(2, lastSemanticsActions.Count);
            Assert.True(lastSemanticsActions.ContainsKey(MoveToStart));
            Assert.True(lastSemanticsActions.ContainsKey(MoveUp));
            Assert.False(lastSemanticsActions.ContainsKey(MoveDown));
            Assert.False(lastSemanticsActions.ContainsKey(MoveToEnd));
        }
        handle.Dispose();
    }

    [Fact(DisplayName = "First item accessibility (a11y) actions work")]
    public void FirstItemAccessibilityA11yActionsWork()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        Assert.Equal(OriginalListItems, _listItems);

        // Test out move to end: move Item 1 to the end of the list.
        tester.PumpWidget(Build());
        IReadOnlyDictionary<CustomSemanticsAction, Action> firstSemanticsActions = GetSemanticsActions(0);
        firstSemanticsActions[MoveToEnd]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 2", "Item 3", "Item 4", "Item 1" }, _listItems);

        // Test out move after: move Item 2 (the current first item) one space down.
        tester.PumpWidget(Build());
        firstSemanticsActions = GetSemanticsActions(0);
        firstSemanticsActions[MoveDown]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 3", "Item 2", "Item 4", "Item 1" }, _listItems);

        handle.Dispose();
    }

    [Fact(DisplayName = "Middle item accessibility (a11y) actions work")]
    public void MiddleItemAccessibilityA11yActionsWork()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        Assert.Equal(OriginalListItems, _listItems);

        // Test out move to end: move Item 2 to the end of the list.
        tester.PumpWidget(Build());
        IReadOnlyDictionary<CustomSemanticsAction, Action> middleSemanticsActions = GetSemanticsActions(1);
        middleSemanticsActions[MoveToEnd]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 1", "Item 3", "Item 4", "Item 2" }, _listItems);

        // Test out move after: move Item 3 (the current second item) one space down.
        tester.PumpWidget(Build());
        middleSemanticsActions = GetSemanticsActions(1);
        middleSemanticsActions[MoveDown]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 1", "Item 4", "Item 3", "Item 2" }, _listItems);

        // Test out move after: move Item 3 (the current third item) one space up.
        tester.PumpWidget(Build());
        middleSemanticsActions = GetSemanticsActions(2);
        middleSemanticsActions[MoveUp]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 1", "Item 3", "Item 4", "Item 2" }, _listItems);

        // Test out move to start: move Item 4 (the current third item) to the start of the list.
        tester.PumpWidget(Build());
        middleSemanticsActions = GetSemanticsActions(2);
        middleSemanticsActions[MoveToStart]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 4", "Item 1", "Item 3", "Item 2" }, _listItems);

        handle.Dispose();
    }

    [Fact(DisplayName = "Last item accessibility (a11y) actions work")]
    public void LastItemAccessibilityA11yActionsWork()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        Assert.Equal(OriginalListItems, _listItems);

        // Test out move to start: move Item 4 to the start of the list.
        tester.PumpWidget(Build());
        IReadOnlyDictionary<CustomSemanticsAction, Action> lastSemanticsActions = GetSemanticsActions(
            _listItems.Count - 1);
        lastSemanticsActions[MoveToStart]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 4", "Item 1", "Item 2", "Item 3" }, _listItems);

        // Test out move up: move Item 3 (the current last item) one space up.
        tester.PumpWidget(Build());
        lastSemanticsActions = GetSemanticsActions(_listItems.Count - 1);
        lastSemanticsActions[MoveUp]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 4", "Item 1", "Item 3", "Item 2" }, _listItems);

        handle.Dispose();
    }

    [Fact(DisplayName = "Doesn't hide accessibility when a child declares its own semantics")]
    public void DoesnTHideAccessibilityWhenAChildDeclaresItsOwnSemantics()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        Widget reorderableListView = new ReorderableListView(
            onReorderItem: (_, _) => { },
            children: [
                new SizedBox(
                    key: new ValueKey<string>("List tile 1"),
                    height: ItemHeight,
                    child: new Text("List tile 1")),
                new SizedBox(
                    key: new ValueKey<string>("Switch tile"),
                    height: ItemHeight,
                    child: new Material.Material(child: new SwitchListTile(
                        title: new Text("Switch tile"),
                        value: true,
                        onChanged: _ => { },
                        internalAddSemanticForOnTap: true))),
                new SizedBox(
                    key: new ValueKey<string>("List tile 2"),
                    height: ItemHeight,
                    child: new Text("List tile 2"))
            ]);
        tester.PumpWidget(new MaterialApp(home: new SizedBox(height: ItemHeight * 10, child: reorderableListView)));

        // Get the switch tile's semantics:
        SemanticsNode semanticsNode = tester.GetSemantics(Find.ByKey(new ValueKey<string>("Switch tile")));

        // Check for ReorderableListView custom semantics actions.
        ExpectSemantics(
            semanticsNode,
            MatchesSemantics(customActions: [
                new CustomSemanticsAction(label: "Move up"),
                new CustomSemanticsAction(label: "Move down"),
                new CustomSemanticsAction(label: "Move to the end"),
                new CustomSemanticsAction(label: "Move to the start")
            ]));

        // Check for properties of SwitchTile semantics.
        SemanticsNode child = null!;
        semanticsNode.VisitChildren(node =>
        {
            child = node;
            return false;
        });
        ExpectSemantics(
            child,
            MatchesSemantics(
                isButton: true,
                hasToggledState: true,
                isToggled: true,
                isEnabled: true,
                isFocusable: true,
                hasEnabledState: true,
                hasSelectedState: true,
                label: "Switch tile",
                hasTapAction: true,
                hasFocusAction: true));
        handle.Dispose();
    }

    [Fact(DisplayName = "reorder is not triggered when children length is less or equals to 1")]
    public void ReorderIsNotTriggeredWhenChildrenLengthIsLessOrEqualsTo12()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool onReorderWasCalled = false;
        List<string> currentListItems = _listItems.Take(1).ToList();
        var reorderableListView = new ReorderableListView(
            header: new Text("Header"),
            scrollDirection: Axis.Horizontal,
            onReorderItem: (_, _) => onReorderWasCalled = true,
            children: currentListItems.Select<string, Widget>(ListItemToWidget).ToList());
        List<string> currentOriginalListItems = OriginalListItems.Take(1).ToList();
        tester.PumpWidget(new MaterialApp(home: new SizedBox(height: ItemHeight * 10, child: reorderableListView)));
        Assert.Equal(currentOriginalListItems, currentListItems);
        TestGesture drag = tester.StartGesture(tester.GetCenter(Find.Text("Item 1")), PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout + GestureConstants.PressTimeout);
        Assert.Equal(currentOriginalListItems, currentListItems);
        drag.MoveTo(tester.GetBottomLeft(Find.Text("Item 1")) * 2.0);
        Assert.Equal(currentOriginalListItems, currentListItems);
        drag.Up();
        Assert.False(onReorderWasCalled);
        Assert.Equal(new List<string> { "Item 1" }, currentListItems);
    }

    [Fact(DisplayName = "allows reordering inside the middle of the widget")]
    public void AllowsReorderingInsideTheMiddleOfTheWidget2()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Build(scrollDirection: Axis.Horizontal));
        Assert.Equal(OriginalListItems, _listItems);
        LongPressDrag(tester, tester.GetCenter(Find.Text("Item 3")), tester.GetCenter(Find.Text("Item 2")));
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 1", "Item 3", "Item 2", "Item 4" }, _listItems);
    }

    [Fact(DisplayName = "properly reorders with a header")]
    public void ProperlyReordersWithAHeader2()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Build(header: new Text("Header Text"), scrollDirection: Axis.Horizontal));
        Finds.OneWidget(Find.Text("Header Text"));
        Assert.Equal(OriginalListItems, _listItems);
        LongPressDrag(
            tester,
            tester.GetCenter(Find.Text("Item 1")),
            tester.GetCenter(Find.Text("Item 4")) + new Offset(ItemHeight * 2, 0.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Header Text"));
        Assert.Equal(new List<string> { "Item 2", "Item 3", "Item 4", "Item 1" }, _listItems);
        tester.PumpWidget(Build(header: new Text("Header Text"), scrollDirection: Axis.Horizontal));
        LongPressDrag(tester, tester.GetCenter(Find.Text("Item 4")), tester.GetCenter(Find.Text("Item 3")));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Header Text"));
        Assert.Equal(new List<string> { "Item 2", "Item 4", "Item 3", "Item 1" }, _listItems);
    }

    [Fact(DisplayName = "properly reorders with a footer")]
    public void ProperlyReordersWithAFooter2()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Build(footer: new Text("Footer Text"), scrollDirection: Axis.Horizontal));
        Finds.OneWidget(Find.Text("Footer Text"));
        Assert.Equal(OriginalListItems, _listItems);
        LongPressDrag(
            tester,
            tester.GetCenter(Find.Text("Item 1")),
            tester.GetCenter(Find.Text("Item 4")) + new Offset(ItemHeight * 2, 0.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Footer Text"));
        Assert.Equal(new List<string> { "Item 2", "Item 3", "Item 4", "Item 1" }, _listItems);
        tester.PumpWidget(Build(footer: new Text("Footer Text"), scrollDirection: Axis.Horizontal));
        LongPressDrag(tester, tester.GetCenter(Find.Text("Item 4")), tester.GetCenter(Find.Text("Item 3")));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Footer Text"));
        Assert.Equal(new List<string> { "Item 2", "Item 4", "Item 3", "Item 1" }, _listItems);
    }

    [Fact(DisplayName = "properly determines the horizontal drop area extents")]
    public void ProperlyDeterminesTheHorizontalDropAreaExtents()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Widget reorderableListView = new ReorderableListView(
            scrollDirection: Axis.Horizontal,
            onReorderItem: (_, _) => { },
            children: [
                new SizedBox(
                    key: new ValueKey<string>("Normal item"),
                    width: ItemHeight,
                    child: new Text("Normal item")),
                new SizedBox(
                    key: new ValueKey<string>("Tall item"),
                    width: ItemHeight * 2,
                    child: new Text("Tall item")),
                new SizedBox(key: new ValueKey<string>("Last item"), width: ItemHeight, child: new Text("Last item"))
            ]);
        tester.PumpWidget(new MaterialApp(home: new SizedBox(width: ItemHeight * 10, child: reorderableListView)));

        double GetListWidth()
        {
            RenderSliverList listScrollView = tester.RenderObject<RenderSliverList>(Find.ByType<SliverList>());
            return listScrollView.Geometry!.MaxPaintExtent;
        }

        double kDraggingListWidth = 4 * ItemHeight;
        // Drag a normal text item
        Assert.Equal(kDraggingListWidth, GetListWidth());
        TestGesture drag = tester.StartGesture(tester.GetCenter(Find.Text("Normal item")), PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout + GestureConstants.PressTimeout);
        tester.PumpAndSettle();
        Assert.Equal(kDraggingListWidth, GetListWidth());

        // Move it
        drag.MoveTo(tester.GetCenter(Find.Text("Last item")));
        tester.PumpAndSettle();
        Assert.Equal(kDraggingListWidth, GetListWidth());

        // Drop it
        drag.Up();
        tester.PumpAndSettle();
        Assert.Equal(kDraggingListWidth, GetListWidth());

        // Drag a tall item
        drag = tester.StartGesture(tester.GetCenter(Find.Text("Tall item")), PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout + GestureConstants.PressTimeout);
        tester.PumpAndSettle();
        Assert.Equal(kDraggingListWidth, GetListWidth());
        // Move it
        drag.MoveTo(tester.GetCenter(Find.Text("Last item")));
        tester.PumpAndSettle();
        Assert.Equal(kDraggingListWidth, GetListWidth());

        // Drop it
        drag.Up();
        tester.PumpAndSettle();
        Assert.Equal(kDraggingListWidth, GetListWidth());
    }

    private IReadOnlyDictionary<CustomSemanticsAction, Action> GetSemanticsActions2(int index)
    {
        var semantics = ((Semantics)Find.Ancestor(
            of: Find.ByKey(new ValueKey<string>(_listItems[index])),
            matching: Find.ByType<Semantics>()).Evaluate().First().Widget);
        return semantics.Properties.CustomSemanticsActions!;
    }

    private static readonly CustomSemanticsAction MoveToStart2 = new(label: "Move to the start");

    private static readonly CustomSemanticsAction MoveToEnd2 = new(label: "Move to the end");

    private static readonly CustomSemanticsAction MoveLeft = new(label: "Move left");

    private static readonly CustomSemanticsAction MoveRight = new(label: "Move right");

    [Fact(DisplayName = "Provides the correct accessibility actions in LTR mode")]
    public void ProvidesTheCorrectAccessibilityActionsInLTRMode()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();

        tester.PumpWidget(Build(scrollDirection: Axis.Horizontal));

        // The first item can be moved right or to the end.
        IReadOnlyDictionary<CustomSemanticsAction, Action> firstSemanticsActions = GetSemanticsActions2(0);
        Assert.Equal(2, firstSemanticsActions.Count);
        Assert.False(firstSemanticsActions.ContainsKey(MoveToStart2));
        Assert.False(firstSemanticsActions.ContainsKey(MoveLeft));
        Assert.True(firstSemanticsActions.ContainsKey(MoveRight));
        Assert.True(firstSemanticsActions.ContainsKey(MoveToEnd2));

        // Items in the middle can be moved to the start, end, left or right.
        for (int i = 1; i < _listItems.Count - 1; i += 1)
        {
            IReadOnlyDictionary<CustomSemanticsAction, Action> ithSemanticsActions = GetSemanticsActions2(i);
            Assert.Equal(4, ithSemanticsActions.Count);
            Assert.True(ithSemanticsActions.ContainsKey(MoveToStart2));
            Assert.True(ithSemanticsActions.ContainsKey(MoveLeft));
            Assert.True(ithSemanticsActions.ContainsKey(MoveRight));
            Assert.True(ithSemanticsActions.ContainsKey(MoveToEnd2));
        }

        // The last item can be moved left or to the start.
        IReadOnlyDictionary<CustomSemanticsAction, Action> lastSemanticsActions = GetSemanticsActions2(
            _listItems.Count - 1);
        Assert.Equal(2, lastSemanticsActions.Count);
        Assert.True(lastSemanticsActions.ContainsKey(MoveToStart2));
        Assert.True(lastSemanticsActions.ContainsKey(MoveLeft));
        Assert.False(lastSemanticsActions.ContainsKey(MoveRight));
        Assert.False(lastSemanticsActions.ContainsKey(MoveToEnd2));
        handle.Dispose();
    }

    [Fact(DisplayName = "Provides the correct accessibility actions in Right-To-Left directionality")]
    public void ProvidesTheCorrectAccessibilityActionsInRightToLeftDirectionality()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // In RTL mode, the right is the start and the left is the end.
        // The array representation is unchanged (LTR), but the direction of the motion actions is
        // reversed.
        SemanticsHandle handle = tester.EnsureSemantics();

        tester.PumpWidget(Build(scrollDirection: Axis.Horizontal, textDirection: TextDirection.Rtl));

        // The first item can be moved right or to the end.
        IReadOnlyDictionary<CustomSemanticsAction, Action> firstSemanticsActions = GetSemanticsActions2(0);
        Assert.Equal(2, firstSemanticsActions.Count);
        Assert.False(firstSemanticsActions.ContainsKey(MoveToStart2));
        Assert.False(firstSemanticsActions.ContainsKey(MoveRight));
        Assert.True(firstSemanticsActions.ContainsKey(MoveLeft));
        Assert.True(firstSemanticsActions.ContainsKey(MoveToEnd2));

        // Items in the middle can be moved to the start, end, left or right.
        for (int i = 1; i < _listItems.Count - 1; i += 1)
        {
            IReadOnlyDictionary<CustomSemanticsAction, Action> ithSemanticsActions = GetSemanticsActions2(i);
            Assert.Equal(4, ithSemanticsActions.Count);
            Assert.True(ithSemanticsActions.ContainsKey(MoveToStart2));
            Assert.True(ithSemanticsActions.ContainsKey(MoveRight));
            Assert.True(ithSemanticsActions.ContainsKey(MoveLeft));
            Assert.True(ithSemanticsActions.ContainsKey(MoveToEnd2));
        }

        // The last item can be moved left or to the start.
        IReadOnlyDictionary<CustomSemanticsAction, Action> lastSemanticsActions = GetSemanticsActions2(
            _listItems.Count - 1);
        Assert.Equal(2, lastSemanticsActions.Count);
        Assert.True(lastSemanticsActions.ContainsKey(MoveToStart2));
        Assert.True(lastSemanticsActions.ContainsKey(MoveRight));
        Assert.False(lastSemanticsActions.ContainsKey(MoveLeft));
        Assert.False(lastSemanticsActions.ContainsKey(MoveToEnd2));
        handle.Dispose();
    }

    [Fact(DisplayName = "First item accessibility (a11y) actions work in LTR mode")]
    public void FirstItemAccessibilityA11yActionsWorkInLTRMode()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        Assert.Equal(OriginalListItems, _listItems);

        // Test out move to end: move Item 1 to the end of the list.
        tester.PumpWidget(Build(scrollDirection: Axis.Horizontal));
        IReadOnlyDictionary<CustomSemanticsAction, Action> firstSemanticsActions = GetSemanticsActions2(0);
        firstSemanticsActions[MoveToEnd2]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 2", "Item 3", "Item 4", "Item 1" }, _listItems);

        // Test out move after: move Item 2 (the current first item) one space to the right.
        tester.PumpWidget(Build(scrollDirection: Axis.Horizontal));
        firstSemanticsActions = GetSemanticsActions2(0);
        firstSemanticsActions[MoveRight]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 3", "Item 2", "Item 4", "Item 1" }, _listItems);

        handle.Dispose();
    }

    [Fact(DisplayName = "First item accessibility (a11y) actions work in Right-To-Left directionality")]
    public void FirstItemAccessibilityA11yActionsWorkInRightToLeftDirectionality()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // In RTL mode, the right is the start and the left is the end.
        // The array representation is unchanged (LTR), but the direction of the motion actions is
        // reversed.
        SemanticsHandle handle = tester.EnsureSemantics();
        Assert.Equal(OriginalListItems, _listItems);

        // Test out move to end: move Item 1 to the end of the list.
        tester.PumpWidget(Build(scrollDirection: Axis.Horizontal, textDirection: TextDirection.Rtl));
        IReadOnlyDictionary<CustomSemanticsAction, Action> firstSemanticsActions = GetSemanticsActions2(0);
        firstSemanticsActions[MoveToEnd2]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 2", "Item 3", "Item 4", "Item 1" }, _listItems);

        // Test out move after: move Item 2 (the current first item) one space to the left.
        tester.PumpWidget(Build(scrollDirection: Axis.Horizontal, textDirection: TextDirection.Rtl));
        firstSemanticsActions = GetSemanticsActions2(0);
        firstSemanticsActions[MoveLeft]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 3", "Item 2", "Item 4", "Item 1" }, _listItems);

        handle.Dispose();
    }

    [Fact(DisplayName = "Middle item accessibility (a11y) actions work in LTR mode")]
    public void MiddleItemAccessibilityA11yActionsWorkInLTRMode()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        Assert.Equal(OriginalListItems, _listItems);

        // Test out move to end: move Item 2 to the end of the list.
        tester.PumpWidget(Build(scrollDirection: Axis.Horizontal));
        IReadOnlyDictionary<CustomSemanticsAction, Action> middleSemanticsActions = GetSemanticsActions2(1);
        middleSemanticsActions[MoveToEnd2]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 1", "Item 3", "Item 4", "Item 2" }, _listItems);

        // Test out move after: move Item 3 (the current second item) one space to the right.
        tester.PumpWidget(Build(scrollDirection: Axis.Horizontal));
        middleSemanticsActions = GetSemanticsActions2(1);
        middleSemanticsActions[MoveRight]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 1", "Item 4", "Item 3", "Item 2" }, _listItems);

        // Test out move after: move Item 3 (the current third item) one space to the left.
        tester.PumpWidget(Build(scrollDirection: Axis.Horizontal));
        middleSemanticsActions = GetSemanticsActions2(2);
        middleSemanticsActions[MoveLeft]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 1", "Item 3", "Item 4", "Item 2" }, _listItems);

        // Test out move to start: move Item 4 (the current third item) to the start of the list.
        tester.PumpWidget(Build(scrollDirection: Axis.Horizontal));
        middleSemanticsActions = GetSemanticsActions2(2);
        middleSemanticsActions[MoveToStart2]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 4", "Item 1", "Item 3", "Item 2" }, _listItems);

        handle.Dispose();
    }

    [Fact(DisplayName = "Middle item accessibility (a11y) actions work in Right-To-Left directionality")]
    public void MiddleItemAccessibilityA11yActionsWorkInRightToLeftDirectionality()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // In RTL mode, the right is the start and the left is the end.
        // The array representation is unchanged (LTR), but the direction of the motion actions is
        // reversed.
        SemanticsHandle handle = tester.EnsureSemantics();
        Assert.Equal(OriginalListItems, _listItems);

        // Test out move to end: move Item 2 to the end of the list.
        tester.PumpWidget(Build(scrollDirection: Axis.Horizontal, textDirection: TextDirection.Rtl));
        IReadOnlyDictionary<CustomSemanticsAction, Action> middleSemanticsActions = GetSemanticsActions2(1);
        middleSemanticsActions[MoveToEnd2]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 1", "Item 3", "Item 4", "Item 2" }, _listItems);

        // Test out move after: move Item 3 (the current second item) one space to the left.
        tester.PumpWidget(Build(scrollDirection: Axis.Horizontal, textDirection: TextDirection.Rtl));
        middleSemanticsActions = GetSemanticsActions2(1);
        middleSemanticsActions[MoveLeft]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 1", "Item 4", "Item 3", "Item 2" }, _listItems);

        // Test out move after: move Item 3 (the current third item) one space to the right.
        tester.PumpWidget(Build(scrollDirection: Axis.Horizontal, textDirection: TextDirection.Rtl));
        middleSemanticsActions = GetSemanticsActions2(2);
        middleSemanticsActions[MoveRight]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 1", "Item 3", "Item 4", "Item 2" }, _listItems);

        // Test out move to start: move Item 4 (the current third item) to the start of the list.
        tester.PumpWidget(Build(scrollDirection: Axis.Horizontal, textDirection: TextDirection.Rtl));
        middleSemanticsActions = GetSemanticsActions2(2);
        middleSemanticsActions[MoveToStart2]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 4", "Item 1", "Item 3", "Item 2" }, _listItems);

        handle.Dispose();
    }

    [Fact(DisplayName = "Last item accessibility (a11y) actions work in LTR mode")]
    public void LastItemAccessibilityA11yActionsWorkInLTRMode()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        Assert.Equal(OriginalListItems, _listItems);

        // Test out move to start: move Item 4 to the start of the list.
        tester.PumpWidget(Build(scrollDirection: Axis.Horizontal));
        IReadOnlyDictionary<CustomSemanticsAction, Action> lastSemanticsActions = GetSemanticsActions2(
            _listItems.Count - 1);
        lastSemanticsActions[MoveToStart2]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 4", "Item 1", "Item 2", "Item 3" }, _listItems);

        // Test out move before: move Item 3 (the current last item) one space to the left.
        tester.PumpWidget(Build(scrollDirection: Axis.Horizontal));
        lastSemanticsActions = GetSemanticsActions2(_listItems.Count - 1);
        lastSemanticsActions[MoveLeft]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 4", "Item 1", "Item 3", "Item 2" }, _listItems);

        handle.Dispose();
    }

    [Fact(DisplayName = "Last item accessibility (a11y) actions work in Right-To-Left directionality")]
    public void LastItemAccessibilityA11yActionsWorkInRightToLeftDirectionality()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // In RTL mode, the right is the start and the left is the end.
        // The array representation is unchanged (LTR), but the direction of the motion actions is
        // reversed.
        SemanticsHandle handle = tester.EnsureSemantics();
        Assert.Equal(OriginalListItems, _listItems);

        // Test out move to start: move Item 4 to the start of the list.
        tester.PumpWidget(Build(scrollDirection: Axis.Horizontal, textDirection: TextDirection.Rtl));
        IReadOnlyDictionary<CustomSemanticsAction, Action> lastSemanticsActions = GetSemanticsActions2(
            _listItems.Count - 1);
        lastSemanticsActions[MoveToStart2]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 4", "Item 1", "Item 2", "Item 3" }, _listItems);

        // Test out move before: move Item 3 (the current last item) one space to the right.
        tester.PumpWidget(Build(scrollDirection: Axis.Horizontal, textDirection: TextDirection.Rtl));
        lastSemanticsActions = GetSemanticsActions2(_listItems.Count - 1);
        lastSemanticsActions[MoveRight]();
        tester.PumpAndSettle();
        Assert.Equal(new List<string> { "Item 4", "Item 1", "Item 3", "Item 2" }, _listItems);

        handle.Dispose();
    }

    [DebugOnlyFact(DisplayName = "ReorderableListView.builder asserts on negative childCount")]
    public void ReorderableListViewBuilderAssertsOnNegativeChildCount()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Assert.Throws<AssertionError>(() => ReorderableListView.Builder(
            itemBuilder: (_, _) =>
            {
                return new SizedBox();
            },
            itemCount: -1,
            onReorderItem: (_, _) => { }));
    }

    [Fact(DisplayName = "ReorderableListView can be reversed")]
    public void ReorderableListViewCanBeReversed()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Widget reorderableListView = new ReorderableListView(
            reverse: true,
            onReorderItem: (_, _) => { },
            children: [
                new SizedBox(key: new ValueKey<string>("A"), child: new Text("A")),
                new SizedBox(key: new ValueKey<string>("B"), child: new Text("B")),
                new SizedBox(key: new ValueKey<string>("C"), child: new Text("C"))
            ]);
        tester.PumpWidget(new MaterialApp(home: reorderableListView));
        Assert.True(tester.GetCenter(Find.Text("A")).Dy > tester.GetCenter(Find.Text("B")).Dy);
    }

    [Fact(DisplayName = "Animation test when placing an item in place")]
    public void AnimationTestWhenPlacingAnItemInPlace()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var testItemKey = new ValueKey<string>("Test item");
        Widget reorderableListView = new ReorderableListView(
            onReorderItem: (_, _) => { },
            children: [
                new SizedBox(
                    key: new ValueKey<string>("First item"),
                    height: ItemHeight,
                    child: new Text("First item")),
                new SizedBox(key: testItemKey, height: ItemHeight, child: new Text("Test item")),
                new SizedBox(key: new ValueKey<string>("Last item"), height: ItemHeight, child: new Text("Last item"))
            ]);
        tester.PumpWidget(new MaterialApp(home: new SizedBox(height: ItemHeight * 10, child: reorderableListView)));

        Offset GetTestItemPosition()
        {
            RenderBox testItem = tester.RenderObject<RenderBox>(Find.ByKey(testItemKey));
            return testItem.LocalToGlobal(Offset.Zero);
        }

        // Before pick it up.
        Offset startPosition = GetTestItemPosition();

        // Pick it up.
        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.ByKey(testItemKey)), PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout + GestureConstants.PressTimeout);
        Assert.Equal(startPosition, GetTestItemPosition());

        // Put it down.
        gesture.Up();
        tester.Pump();
        Assert.Equal(startPosition, GetTestItemPosition());

        // After put it down.
        tester.PumpAndSettle();
        Assert.Equal(startPosition, GetTestItemPosition());
    }

    [Theory(DisplayName = "ReorderableListView on mobile platforms should not have drag handles")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void ReorderableListViewOnMobilePlatformsShouldNotHaveDragHandles(TargetPlatform platform)
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Build());
        // All four items should have delayed listeners and not drag handles.
        Finds.NWidgets(Find.ByType<ReorderableDelayedDragStartListener>(), 4);
        Finds.Nothing(Find.ByIcon(Icons.DragHandle));
    }

    [Fact(DisplayName = "Vertical list renders drag handle in correct position")]
    public void VerticalListRendersDragHandleInCorrectPosition()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Build(platform: TargetPlatform.MacOS));
        Finder listView = Find.ByType<ReorderableListView>();
        Finder item1 = Find.ByKey(new ValueKey<string>("Item 1"));
        Finder dragHandle = Find.ByIcon(Icons.DragHandle).First;

        // Should be centered vertically within the item and 8 pixels from the right edge of the list.
        Assert.Equal(tester.GetCenter(item1).Dy, tester.GetCenter(dragHandle).Dy);
        Assert.Equal(tester.GetSize(listView).Width - 8, tester.GetTopRight(dragHandle).Dx);
    }

    [Fact(DisplayName = "Horizontal list renders drag handle in correct position")]
    public void HorizontalListRendersDragHandleInCorrectPosition()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Build(scrollDirection: Axis.Horizontal, platform: TargetPlatform.MacOS));
        Finder listView = Find.ByType<ReorderableListView>();
        Finder item1 = Find.ByKey(new ValueKey<string>("Item 1"));
        Finder dragHandle = Find.ByIcon(Icons.DragHandle).First;

        // Should be centered horizontally within the item and 8 pixels from the bottom of the list.
        Assert.Equal(tester.GetCenter(item1).Dx, tester.GetCenter(dragHandle).Dx);
        Assert.Equal(tester.GetSize(listView).Height - 8, tester.GetBottomRight(dragHandle).Dy);
    }

    [Fact(DisplayName = "ReorderableListView calls onReorderStart and onReorderEnd correctly")]
    public void ReorderableListViewCallsOnReorderStartAndOnReorderEndCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        var items = Enumerable.Range(0, 8)
            .Select<int, int>(index => index)
            .ToList();
        int? startIndex = null;
        int? endIndex = null;
        Finder item0 = Find.TextContaining("item 0");

        void HandleReorder(int fromIndex, int toIndex)
        {
            items.Insert(toIndex, items.TakeAt(fromIndex));
        }

        tester.PumpWidget(new MaterialApp(home: ReorderableListView.Builder(
            itemBuilder: (_, index) =>
            {
                return new SizedBox(
                    key: new ValueKey<int>(items[index]),
                    height: 100,
                    child: new ReorderableDragStartListener(
                        index: index,
                        child: new Row(
                            crossAxisAlignment: CrossAxisAlignment.Start,
                            children: [new Text($"item {items[index]}")])));
            },
            buildDefaultDragHandles: false,
            itemCount: items.Count,
            onReorderItem: HandleReorder,
            onReorderStart: index =>
            {
                startIndex = index;
            },
            onReorderEnd: index =>
            {
                endIndex = index;
            })));

        TestGesture drag = tester.StartGesture(tester.GetCenter(item0), PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);
        // Drag enough for move to start.
        drag.MoveBy(new Offset(0, 20));

        Assert.Equal(0, startIndex);
        Assert.Null(endIndex);

        // Move item0 from index 0 to index 3
        drag.MoveBy(new Offset(0, 300));
        tester.PumpAndSettle();
        drag.Up();
        tester.PumpAndSettle();

        Assert.Equal(3, endIndex);

        startIndex = null;
        endIndex = null;

        drag = tester.StartGesture(tester.GetCenter(item0), PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);
        // Drag enough for move to start.
        drag.MoveBy(new Offset(0, 20));

        Assert.Equal(2, startIndex);
        Assert.Null(endIndex);

        // Move item0 from index 2 to index 0
        drag.MoveBy(new Offset(0, -200.0));
        tester.PumpAndSettle();
        drag.Up();
        tester.PumpAndSettle();

        Assert.Equal(0, endIndex);
    }

    [Fact(DisplayName = "ReorderableListView calls old onReorder callback correctly")]
    public void ReorderableListViewCallsOldOnReorderCallbackCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        int itemCount = 5;
        int onReorderCallCount = 0;
        List<Widget> children = [
            ..Enumerable.Range(0, itemCount).Select(index => new SizedBox(
                key: new ValueKey<int>(index),
                height: 100,
                child: new ReorderableDragStartListener(index: index, child: new Text($"item {index}"))))
        ];

        void HandleReorder(int fromIndex, int toIndex)
        {
            onReorderCallCount += 1;

            if (fromIndex < toIndex)
            {
                toIndex -= 1;
            }

            children.Insert(toIndex, children.TakeAt(fromIndex));
        }

        tester.PumpWidget(new MaterialApp(home: new ReorderableListView(
            onReorder: HandleReorder,
            children: children)));

        // Start gesture on the first item.
        TestGesture dragDown = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);

        // Drag enough to move down the first item.
        dragDown.MoveBy(new Offset(0, 50));
        tester.Pump();
        dragDown.Up();
        tester.PumpAndSettle();

        Assert.Equal(1, onReorderCallCount);

        List<int> dragDownItems = [.. children.Select(
            child => child.Key).OfType<ValueKey<int>>().Select(key => key.Value)];

        Assert.Equal(new List<int> { 1, 0, 2, 3, 4 }, dragDownItems);

        // Now do the reverse.
        TestGesture dragUp = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);

        // Drag enough to move up the first item.
        dragUp.MoveBy(new Offset(0, -50.0));
        tester.Pump();
        dragUp.Up();
        tester.PumpAndSettle();

        List<int> dragUpItems = [.. children.Select(
            child => child.Key).OfType<ValueKey<int>>().Select(key => key.Value)];

        Assert.Equal(2, onReorderCallCount);
        Assert.Equal(new List<int> { 0, 1, 2, 3, 4 }, dragUpItems);
    }

    [Fact(DisplayName = "ReorderableListView calls onReorderItem callback correctly")]
    public void ReorderableListViewCallsOnReorderItemCallbackCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        int itemCount = 5;
        List<Widget> children = [
            ..Enumerable.Range(0, itemCount).Select(index => new SizedBox(
                key: new ValueKey<int>(index),
                height: 100,
                child: new ReorderableDragStartListener(index: index, child: new Text($"item {index}"))))
        ];

        void HandleReorderItem(int fromIndex, int toIndex)
        {
            children.Insert(toIndex, children.TakeAt(fromIndex));
        }

        tester.PumpWidget(new MaterialApp(home: new ReorderableListView(
            onReorderItem: HandleReorderItem,
            children: children)));

        // Start gesture on the first item.
        TestGesture dragDown = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);

        // Drag enough to move down the first item.
        dragDown.MoveBy(new Offset(0, 50));
        tester.Pump();
        dragDown.Up();
        tester.PumpAndSettle();

        List<int> dragDownItems = [.. children.Select(
            child => child.Key).OfType<ValueKey<int>>().Select(key => key.Value)];

        Assert.Equal(new List<int> { 1, 0, 2, 3, 4 }, dragDownItems);

        // Now do the reverse.
        TestGesture dragUp = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);

        // Drag enough to move up the first item.
        dragUp.MoveBy(new Offset(0, -50.0));
        tester.Pump();
        dragUp.Up();
        tester.PumpAndSettle();

        List<int> dragUpItems = [.. children.Select(
            child => child.Key).OfType<ValueKey<int>>().Select(key => key.Value)];

        Assert.Equal(new List<int> { 0, 1, 2, 3, 4 }, dragUpItems);
    }

    [DebugOnlyFact(DisplayName = "ReorderableListView asserts if neither onReorder and onReorderItem are provided")]
    public void ReorderableListViewAssertsIfNeitherOnReorderAndOnReorderItemAreProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Throws<AssertionError>(() => new ReorderableListView(children: []));
    }

    [DebugOnlyFact(DisplayName = "ReorderableListView asserts if both onReorder and onReorderItem are provided")]
    public void ReorderableListViewAssertsIfBothOnReorderAndOnReorderItemAreProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Throws<AssertionError>(() => new ReorderableListView(
            onReorder: (_, _) => { },
            onReorderItem: (_, _) => { },
            children: []));
    }

    [Fact(DisplayName = "ReorderableListView.builder calls old onReorder callback correctly")]
    public void ReorderableListViewBuilderCallsOldOnReorderCallbackCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        int itemCount = 5;
        int onReorderCallCount = 0;
        var items = Enumerable.Range(0, itemCount)
            .Select<int, int>(index => index)
            .ToList();

        void HandleReorder(int fromIndex, int toIndex)
        {
            onReorderCallCount += 1;

            if (fromIndex < toIndex)
            {
                toIndex -= 1;
            }

            items.Insert(toIndex, items.TakeAt(fromIndex));
        }

        tester.PumpWidget(new MaterialApp(home: ReorderableListView.Builder(
            itemCount: items.Count,
            itemBuilder: (_, index) =>
            {
                return new SizedBox(
                    key: new ValueKey<int>(items[index]),
                    height: 100,
                    child: new ReorderableDragStartListener(index: index, child: new Text($"item {items[index]}")));
            },
            onReorder: HandleReorder)));

        // Start gesture on the first item.
        TestGesture dragDown = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);

        // Drag enough to move down the first item.
        dragDown.MoveBy(new Offset(0, 50));
        tester.Pump();
        dragDown.Up();
        tester.PumpAndSettle();

        Assert.Equal(1, onReorderCallCount);
        Assert.Equal(new List<int> { 1, 0, 2, 3, 4 }, items);

        // Now do the reverse.
        TestGesture dragUp = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);

        // Drag enough to move up the first item.
        dragUp.MoveBy(new Offset(0, -50.0));
        tester.Pump();
        dragUp.Up();
        tester.PumpAndSettle();

        Assert.Equal(2, onReorderCallCount);
        Assert.Equal(new List<int> { 0, 1, 2, 3, 4 }, items);
    }

    [Fact(DisplayName = "ReorderableListView.builder calls onReorderItem callback correctly")]
    public void ReorderableListViewBuilderCallsOnReorderItemCallbackCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        int itemCount = 5;
        var items = Enumerable.Range(0, itemCount)
            .Select<int, int>(index => index)
            .ToList();

        void HandleReorderItem(int fromIndex, int toIndex)
        {
            items.Insert(toIndex, items.TakeAt(fromIndex));
        }

        tester.PumpWidget(new MaterialApp(home: ReorderableListView.Builder(
            itemCount: items.Count,
            itemBuilder: (_, index) =>
            {
                return new SizedBox(
                    key: new ValueKey<int>(items[index]),
                    height: 100,
                    child: new ReorderableDragStartListener(index: index, child: new Text($"item {items[index]}")));
            },
            onReorderItem: HandleReorderItem)));

        // Start gesture on the first item.
        TestGesture dragDown = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);

        // Drag enough to move down the first item.
        dragDown.MoveBy(new Offset(0, 50));
        tester.Pump();
        dragDown.Up();
        tester.PumpAndSettle();

        Assert.Equal(new List<int> { 1, 0, 2, 3, 4 }, items);

        // Now do the reverse.
        TestGesture dragUp = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);

        // Drag enough to move up the first item.
        dragUp.MoveBy(new Offset(0, -50.0));
        tester.Pump();
        dragUp.Up();
        tester.PumpAndSettle();

        Assert.Equal(new List<int> { 0, 1, 2, 3, 4 }, items);
    }

    [DebugOnlyFact(DisplayName =
        "ReorderableListView.builder asserts if neither onReorder and onReorderItem are provided")]
    public void ReorderableListViewBuilderAssertsIfNeitherOnReorderAndOnReorderItemAreProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Throws<AssertionError>(() => ReorderableListView.Builder(
            itemBuilder: (_, _) => new SizedBox(),
            itemCount: 0));
    }

    [DebugOnlyFact(DisplayName =
        "ReorderableListView.builder asserts if both onReorder and onReorderItem are provided")]
    public void ReorderableListViewBuilderAssertsIfBothOnReorderAndOnReorderItemAreProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Throws<AssertionError>(() => ReorderableListView.Builder(
            itemBuilder: (_, _) => new SizedBox(),
            itemCount: 0,
            onReorder: (_, _) => { },
            onReorderItem: (_, _) => { }));
    }

    [DebugOnlyFact(DisplayName = "ReorderableListView throws an error when key is not passed to its children")]
    public void ReorderableListViewThrowsAnErrorWhenKeyIsNotPassedToItsChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget reorderableListView = ReorderableListView.Builder(
            itemBuilder: (_, index) =>
            {
                return new SizedBox(child: new Text($"Item {index}"));
            },
            itemCount: 3,
            onReorderItem: (_, _) => { });
        tester.PumpWidget(new MaterialApp(home: reorderableListView));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        Assert.Contains("Every item of ReorderableListView must have a key.", exception!.ToString());
    }

    [DebugOnlyFact(DisplayName = "Throws an error if no overlay present")]
    public void ThrowsAnErrorIfNoOverlayPresent()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget reorderableList = new ReorderableListView(
            children: [
                new SizedBox(width: 100.0, height: 100.0, key: new ValueKey<string>("C"), child: new Text("C")),
                new SizedBox(width: 100.0, height: 100.0, key: new ValueKey<string>("B"), child: new Text("B")),
                new SizedBox(width: 100.0, height: 100.0, key: new ValueKey<string>("A"), child: new Text("A"))
            ],
            onReorderItem: (_, _) => { });
        Widget boilerplate = new Localizations(
            locale: new Locale("en"),
            delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
            child: SizedBox.Square(
                dimension: 100.0,
                child: new Directionality(textDirection: TextDirection.Ltr, child: reorderableList)));
        tester.PumpWidget(boilerplate);

        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        Assert.Contains("No Overlay widget found", exception!.ToString());
        Assert.Contains("ReorderableListView widgets require an Overlay widget ancestor", exception!.ToString());
    }

    [DebugOnlyFact(DisplayName = "ReorderableListView asserts on both non-null itemExtent and prototypeItem")]
    public void ReorderableListViewAssertsOnBothNonNullItemExtentAndPrototypeItem()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Throws<AssertionError>(() => new ReorderableListView(
            itemExtent: 30,
            prototypeItem: new SizedBox(),
            onReorderItem: (_, _) => { },
            children: []));
    }

    [DebugOnlyFact(DisplayName = "ReorderableListView.builder asserts on both non-null itemExtent and prototypeItem")]
    public void ReorderableListViewBuilderAssertsOnBothNonNullItemExtentAndPrototypeItem()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> numbers = [0, 1, 2];
        Assert.Throws<AssertionError>(() => ReorderableListView.Builder(
            itemBuilder: (_, index) =>
            {
                return new SizedBox(
                    key: new ValueKey<int>(numbers[index]),
                    height: 20 + numbers[index] * 10.0,
                    child: new ReorderableDragStartListener(
                        index: index,
                        child: new Text(numbers[index].ToString())));
            },
            itemCount: numbers.Count,
            itemExtent: 30,
            prototypeItem: new SizedBox(),
            onReorderItem: (_, _) => { }));
    }

    [Fact(DisplayName = "if itemExtent is non-null, children have same extent in the scroll direction")]
    public void IfItemExtentIsNonNullChildrenHaveSameExtentInTheScrollDirection()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> numbers = [0, 1, 2];

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new StatefulBuilder(builder: (_, _) =>
        {
            return ReorderableListView.Builder(
                itemBuilder: (_, index) =>
                {
                    return new SizedBox(
                        key: new ValueKey<int>(numbers[index]),
                        height: 20 + numbers[index] * 10.0,
                        child: new ReorderableDragStartListener(
                            index: index,
                            child: new Text(numbers[index].ToString())));
                },
                itemCount: numbers.Count,
                itemExtent: 30,
                onReorderItem: (_, _) => { });
        }))));

        double item0Height = tester.GetSize(Find.Text("0").HitTestable()).Height;
        double item1Height = tester.GetSize(Find.Text("1").HitTestable()).Height;
        double item2Height = tester.GetSize(Find.Text("2").HitTestable()).Height;

        Assert.Equal(30.0, item0Height);
        Assert.Equal(30.0, item1Height);
        Assert.Equal(30.0, item2Height);
    }

    [Fact(DisplayName = "if prototypeItem is non-null, children have same extent in the scroll direction")]
    public void IfPrototypeItemIsNonNullChildrenHaveSameExtentInTheScrollDirection()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> numbers = [0, 1, 2];

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new StatefulBuilder(builder: (_, _) =>
        {
            return ReorderableListView.Builder(
                itemBuilder: (_, index) =>
                {
                    return new SizedBox(
                        key: new ValueKey<int>(numbers[index]),
                        height: 20 + numbers[index] * 10.0,
                        child: new ReorderableDragStartListener(
                            index: index,
                            child: new Text(numbers[index].ToString())));
                },
                itemCount: numbers.Count,
                prototypeItem: new SizedBox(height: 30, child: new Text("3")),
                onReorderItem: (_, _) => { });
        }))));

        double item0Height = tester.GetSize(Find.Text("0").HitTestable()).Height;
        double item1Height = tester.GetSize(Find.Text("1").HitTestable()).Height;
        double item2Height = tester.GetSize(Find.Text("2").HitTestable()).Height;

        Assert.Equal(30.0, item0Height);
        Assert.Equal(30.0, item1Height);
        Assert.Equal(30.0, item2Height);
    }

    [DebugOnlyTheory(DisplayName = "Mouse cursor behavior on the drag handle")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void MouseCursorBehaviorOnTheDragHandle(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: ReorderableListView.Builder(
            itemBuilder: (_, index) =>
            {
                return new ReorderableDragStartListener(
                    key: new ValueKey<int>(index),
                    index: index,
                    child: new Text($"{index}"));
            },
            itemCount: 5,
            onReorderItem: (_, _) => { }))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByIcon(Icons.DragHandle).First));
        tester.Pump();
        Assert.Equal(SystemMouseCursors.Grab, ActiveCursor(gesture));
        gesture.Down(tester.GetCenter(Find.ByIcon(Icons.DragHandle).First));
        tester.Pump(GestureConstants.LongPressTimeout);
        Assert.Equal(SystemMouseCursors.Grabbing, ActiveCursor(gesture));
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Grab, ActiveCursor(gesture));
    }

    [DebugOnlyTheory(DisplayName = "Mouse cursor behavior on the drag handle can be provided")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void MouseCursorBehaviorOnTheDragHandleCanBeProvided(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: ReorderableListView.Builder(
            mouseCursor: WidgetStateMouseCursor.FromMap(
            [
                new(WidgetState.Dragged, SystemMouseCursors.Copy),
                new(WidgetStatesConstraint.Any, SystemMouseCursors.ResizeColumn),
            ]),
            itemBuilder: (_, index) =>
            {
                return new ReorderableDragStartListener(
                    key: new ValueKey<int>(index),
                    index: index,
                    child: new Text($"{index}"));
            },
            itemCount: 5,
            onReorderItem: (_, _) => { }))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByIcon(Icons.DragHandle).First));
        tester.Pump();
        Assert.Equal(
            SystemMouseCursors.ResizeColumn,
            ActiveCursor(gesture));
        gesture.Down(tester.GetCenter(Find.ByIcon(Icons.DragHandle).First));
        tester.Pump(GestureConstants.LongPressTimeout);
        Assert.Equal(SystemMouseCursors.Copy, ActiveCursor(gesture));
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(
            SystemMouseCursors.ResizeColumn,
            ActiveCursor(gesture));
    }

    private static void LongPressDrag(FrameworkDartTester tester, Offset start, Offset end)
    {
        TestGesture drag = tester.StartGesture(start, PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout + GestureConstants.PressTimeout);
        drag.MoveTo(end);
        tester.Pump(GestureConstants.PressTimeout);
        drag.Up();
    }

    private sealed class Stateful : StatefulWidget
    {
        public Stateful(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new StatefulState();
    }

    private sealed class StatefulState : State<Stateful>
    {
        public bool? Checked { get; set; } = false;

        public override Widget Build(BuildContext context)
        {
            return SizedBox.Square(
                dimension: 48.0,
                child: new Material.Material(child: new Checkbox(
                    value: Checked,
                    onChanged: newValue => Checked = newValue)));
        }
    }
}
