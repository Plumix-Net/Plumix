using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/reorderable_list_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class WidgetsReorderableListUpstreamDartParityTests
{
    private static readonly Color KRedColor = new Color(0xFFFF0000);

    private static readonly Color KGreenColor = new Color(0xFF00FF00);

    private static readonly IconData KDragHandleIconData = new IconData(0xe25d, FontFamily: "MaterialIcons");

    [Fact(DisplayName = "SliverReorderableList works well when having gestureSettings")]
    public void SliverReorderableListWorksWellWhenHavingGestureSettings()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/103404
        const int itemCount = 5;
        int onReorderCallCount = 0;
        var items = Enumerable.Range(0, itemCount).Select((int index) => index).ToList();

        void HandleReorder(int fromIndex, int toIndex)
        {
            onReorderCallCount += 1;
            items.Insert(toIndex, items.TakeAt(fromIndex));
        }

        // The list has five elements of height 100
        tester.PumpWidget(new TestWidgetsApp(home: new MediaQuery(
            data: new MediaQueryData(GestureSettings: new DeviceGestureSettings(TouchSlop: 8.0)),
            child: new CustomScrollView(
                slivers:
                [
                    new SliverReorderableList(
                        itemCount: itemCount,
                        itemBuilder: (context, index) => new SizedBox(
                            key: new ValueKey<int>(items[index]),
                            height: 100.0,
                            child: new ReorderableDragStartListener(
                                index: index,
                                child: new Text($"item {items[index]}"))),
                        onReorderItem: HandleReorder),
                ]))));

        // Start gesture on first item
        TestGesture drag = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);

        // Drag a little bit to make `ImmediateMultiDragGestureRecognizer` compete with `VerticalDragGestureRecognizer`
        drag.MoveBy(new Offset(0.0, 10.0));
        tester.Pump();
        // Drag enough to move down the first item
        drag.MoveBy(new Offset(0.0, 40.0));
        tester.Pump();
        drag.Up();
        tester.PumpAndSettle();

        Assert.Equal(1, onReorderCallCount);
        Assert.Equal((int[])[1, 0, 2, 3, 4], items);
    }

    [Fact(DisplayName = "SliverReorderableList item has correct semantics")]
    public void SliverReorderableListItemHasCorrectSemantics()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        const int itemCount = 5;
        int onReorderCallCount = 0;
        var items = Enumerable.Range(0, itemCount).Select((int index) => index).ToList();

        void HandleReorder(int fromIndex, int toIndex)
        {
            onReorderCallCount += 1;
            items.Insert(toIndex, items.TakeAt(fromIndex));
        }

        // The list has five elements of height 100
        tester.PumpWidget(new TestWidgetsApp(home: new MediaQuery(
            data: new MediaQueryData(GestureSettings: new DeviceGestureSettings(TouchSlop: 8.0)),
            child: new CustomScrollView(
                slivers:
                [
                    new SliverReorderableList(
                        itemCount: itemCount,
                        itemBuilder: (context, index) => new SizedBox(
                            key: new ValueKey<int>(items[index]),
                            height: 100.0,
                            child: new ReorderableDragStartListener(
                                index: index,
                                child: new Text($"item {items[index]}"))),
                        onReorderItem: HandleReorder),
                ]))));

        semantics.ExpectIncludesNodeWith(label: "item 0", actions: SemanticsActions.CustomAction);
        SemanticsNode node = tester.GetSemantics(Find.Text("item 0"));

        // perform custom action 'move down'.
        int customActionId = CustomSemanticsAction.GetIdentifier(new CustomSemanticsAction(label: "Move down"));
        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(
            node.Id,
            SemanticsActions.CustomAction,
            customActionId);
        tester.PumpAndSettle();

        Assert.Equal(1, onReorderCallCount);
        Assert.Equal((int[])[1, 0, 2, 3, 4], items);

        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverReorderableList custom semantics action has correct label")]
    public void SliverReorderableListCustomSemanticsActionHasCorrectLabel()
    {
        using var tester = new FrameworkDartTester();
        const int itemCount = 5;
        var items = Enumerable.Range(0, itemCount).Select((int index) => index).ToList();
        // The list has five elements of height 100
        tester.PumpWidget(new TestWidgetsApp(home: new MediaQuery(
            data: new MediaQueryData(GestureSettings: new DeviceGestureSettings(TouchSlop: 8.0)),
            child: new CustomScrollView(
                slivers:
                [
                    new SliverReorderableList(
                        itemCount: itemCount,
                        itemBuilder: (context, index) => new SizedBox(
                            key: new ValueKey<int>(items[index]),
                            height: 100.0,
                            child: new ReorderableDragStartListener(
                                index: index,
                                child: new Text($"item {items[index]}"))),
                        onReorderItem: (_, _) => { }),
                ]))));
        SemanticsNode node = tester.GetSemantics(Find.Text("item 0"));
        SemanticsData data = node.GetSemanticsData();
        Assert.Equal(2, data.CustomSemanticsActionIds!.Count);
        CustomSemanticsAction action1 = CustomSemanticsAction.GetAction(data.CustomSemanticsActionIds![0])!;
        Assert.Equal("Move down", action1.Label);
        CustomSemanticsAction action2 = CustomSemanticsAction.GetAction(data.CustomSemanticsActionIds![1])!;
        Assert.Equal("Move to the end", action2.Label);
    }

    [Fact(DisplayName = "SliverReorderableList.builder respects findChildIndexCallback")]
    public void SliverReorderableListBuilderRespectsFindChildIndexCallback()
    {
        using var tester = new FrameworkDartTester();
        bool finderCalled = false;
        int itemCount = 7;
        StateSetter stateSetter = null!;

        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (context, setState) =>
        {
            stateSetter = setState;
            return new CustomScrollView(
                slivers:
                [
                    new SliverReorderableList(
                        itemCount: itemCount,
                        itemBuilder: (_, index) => new Container(key: new ValueKey<string>($"{index}"), height: 2000.0),
                        findChildIndexCallback: key =>
                        {
                            finderCalled = true;
                            return null;
                        },
                        onReorderItem: (_, _) => { }),
                ]);
        })));
        Assert.False(finderCalled);

        // Trigger update.
        stateSetter(() => itemCount = 77);
        tester.Pump();

        Assert.True(finderCalled);
    }

    [Fact(DisplayName = "Do not crash when dragging with two fingers simultaneously")]
    public void DoNotCrashWhenDraggingWithTwoFingersSimultaneously()
    {
        using var tester = new FrameworkDartTester();
        var items = Enumerable.Range(0, 3).Select((int index) => index).ToList();
        void HandleReorder(int fromIndex, int toIndex)
        {
            items.Insert(toIndex, items.TakeAt(fromIndex));
        }

        tester.PumpWidget(new TestWidgetsApp(home: new ReorderableList(
            itemBuilder: (context, index) => new ReorderableDragStartListener(
                index: index,
                key: new ValueKey<int>(items[index]),
                child: new SizedBox(
                    height: 100.0,
                    child: new Row(
                        crossAxisAlignment: CrossAxisAlignment.Start,
                        children: [new Text($"item {items[index]}")]))),
            itemCount: items.Count,
            onReorderItem: HandleReorder)));

        TestGesture drag1 = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), kind: PointerDeviceKind.Touch);
        TestGesture drag2 = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout);

        drag1.MoveBy(new Offset(0.0, 100.0));
        drag2.MoveBy(new Offset(0.0, 100.0));
        tester.PumpAndSettle();

        drag1.Up();
        drag2.Up();
        tester.PumpAndSettle();

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "zero itemCount should not build widget")]
    public void ZeroItemCountShouldNotBuildWidget()
    {
        using var tester = new FrameworkDartTester();
        List<int> items = [1, 2, 3];
        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (outerContext,
            setState) => new CustomScrollView(
            slivers:
            [
                SliverFixedExtentList.FromChildren(
                    itemExtent: 50.0,
                    children: [new Text("before")]),
                new SliverReorderableList(
                    itemCount: 0,
                    onReorderItem: (fromIndex, toIndex) => setState(() => items.Insert(
                        toIndex,
                        items.TakeAt(fromIndex))),
                    itemBuilder: (context, index) => new SizedBox(
                        height: 100.0,
                        child: new Text($"item {items[index]}"))),
                SliverFixedExtentList.FromChildren(
                    itemExtent: 50.0,
                    children: [new Text("after")]),
            ]))));

        Finds.OneWidget(Find.Text("before"));
        Finds.Nothing(Find.ByType<SliverReorderableList>());
        Finds.OneWidget(Find.Text("after"));
    }

    [Fact(DisplayName = "SliverReorderableList, drag and drop, fixed height items")]
    public void SliverReorderableListDragAndDropFixedHeightItems()
    {
        using var tester = new FrameworkDartTester();
        var items = Enumerable.Range(0, 8).Select((int index) => index).ToList();

        void PressDragRelease(Offset start, Offset delta)
        {
            TestGesture drag = tester.StartGesture(start, kind: PointerDeviceKind.Touch);
            tester.Pump(GestureConstants.PressTimeout);
            drag.MoveBy(delta);
            tester.Pump(GestureConstants.PressTimeout);
            drag.Up();
            tester.PumpAndSettle();
        }

        void Check(IReadOnlyList<int>? visible = null, IReadOnlyList<int>? hidden = null)
        {
            visible ??= [];
            hidden ??= [];
            foreach (int i in visible)
            {
                Finds.OneWidget(Find.Text($"item {i}"));
            }
            foreach (int i in hidden)
            {
                Finds.Nothing(Find.Text($"item {i}"));
            }
        }

        // The SliverReorderableList is 800x600, 8 items, each item is 800x100 with
        // an "item $index" text widget at the item's origin.  Drags are initiated by
        // a simple press on the text widget.
        tester.PumpWidget(new TestList(items: items));
        Check(visible: [0, 1, 2, 3, 4, 5], hidden: [6, 7]);

        // Drag item 0 downwards less than halfway and let it snap back. List
        // should remain as it is.
        PressDragRelease(new Offset(12.0, 50.0), new Offset(12.0, 60.0));
        Check(visible: [0, 1, 2, 3, 4, 5], hidden: [6, 7]);
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.Text("item 0")));
        Assert.Equal(new Offset(0.0, 100.0), tester.GetTopLeft(Find.Text("item 1")));
        Assert.Equal((int[])[0, 1, 2, 3, 4, 5, 6, 7], items);

        // Drag item 0 downwards more than halfway to displace item 1.
        PressDragRelease(tester.GetCenter(Find.Text("item 0")), new Offset(0.0, 51.0));
        Check(visible: [0, 1, 2, 3, 4, 5], hidden: [6, 7]);
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.Text("item 1")));
        Assert.Equal(new Offset(0.0, 100.0), tester.GetTopLeft(Find.Text("item 0")));
        Assert.Equal((int[])[1, 0, 2, 3, 4, 5, 6, 7], items);

        // Drag item 0 back to where it was.
        PressDragRelease(tester.GetCenter(Find.Text("item 0")), new Offset(0.0, -51.0));
        Check(visible: [0, 1, 2, 3, 4, 5], hidden: [6, 7]);
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.Text("item 0")));
        Assert.Equal(new Offset(0.0, 100.0), tester.GetTopLeft(Find.Text("item 1")));
        Assert.Equal((int[])[0, 1, 2, 3, 4, 5, 6, 7], items);

        // Drag item 1 to item 3
        PressDragRelease(tester.GetCenter(Find.Text("item 1")), new Offset(0.0, 151.0));
        Check(visible: [0, 1, 2, 3, 4, 5], hidden: [6, 7]);
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.Text("item 0")));
        Assert.Equal(new Offset(0.0, 300.0), tester.GetTopLeft(Find.Text("item 1")));
        Assert.Equal(new Offset(0.0, 200.0), tester.GetTopLeft(Find.Text("item 3")));
        Assert.Equal((int[])[0, 2, 3, 1, 4, 5, 6, 7], items);

        // Drag item 1 back to where it was
        PressDragRelease(tester.GetCenter(Find.Text("item 1")), new Offset(0.0, -200.0));
        Check(visible: [0, 1, 2, 3, 4, 5], hidden: [6, 7]);
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.Text("item 0")));
        Assert.Equal(new Offset(0.0, 100.0), tester.GetTopLeft(Find.Text("item 1")));
        Assert.Equal(new Offset(0.0, 300.0), tester.GetTopLeft(Find.Text("item 3")));
        Assert.Equal((int[])[0, 1, 2, 3, 4, 5, 6, 7], items);
    }

    [Fact(DisplayName = "SliverReorderableList, items inherit DefaultTextStyle, IconTheme")]
    public void SliverReorderableListItemsInheritDefaultTextStyleIconTheme()
    {
        using var tester = new FrameworkDartTester();
        var textColor = new Color(0xffffffff);
        var iconColor = new Color(0xff0000ff);

        TextStyle GetIconStyle()
        {
            return tester.Widget<RichText>(Find.Descendant(
                of: Find.ByType<Icon>(),
                matching: Find.ByType<RichText>())).Text.Style!;
        }

        TextStyle GetTextStyle()
        {
            return tester.Widget<RichText>(Find.Descendant(
                of: Find.Text("item 0"),
                matching: Find.ByType<RichText>())).Text.Style!;
        }

        // This SliverReorderableList has just one item: "item 0".
        tester.PumpWidget(new TestList(items: ((int[])[0]).ToList(), textColor: textColor, iconColor: iconColor));
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.Text("item 0")));
        Assert.Equal(iconColor, GetIconStyle().Color);
        Assert.Equal(textColor, GetTextStyle().Color);

        // Dragging item 0 causes it to be reparented in the overlay. The item
        // should still inherit the IconTheme and DefaultTextStyle because they are
        // InheritedThemes.
        TestGesture drag = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);
        drag.MoveBy(new Offset(0.0, 50.0));
        tester.Pump(GestureConstants.PressTimeout);
        Assert.Equal(new Offset(0.0, 50.0), tester.GetTopLeft(Find.Text("item 0")));
        Assert.Equal(iconColor, GetIconStyle().Color);
        Assert.Equal(textColor, GetTextStyle().Color);

        // Drag is complete, item 0 returns to where it was.
        drag.Up();
        tester.PumpAndSettle();
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.Text("item 0")));
        Assert.Equal(iconColor, GetIconStyle().Color);
        Assert.Equal(textColor, GetTextStyle().Color);
    }

    [Fact(DisplayName = "SliverReorderableList - custom proxyDecorator")]
    public void SliverReorderableListCustomProxyDecorator()
    {
        using var tester = new FrameworkDartTester();
        var fadeTransitionKey = new ValueKey<string>("reordered-fade");

        tester.PumpWidget(new TestList(
            items: ((int[])[0, 1, 2, 3]).ToList(),
            proxyDecorator: (child, index, animation) => new AnimatedBuilder(
                animation: animation,
                builder: (context, child) =>
                {
                    var fadeValues = new Tween<double>(begin: 1.0, end: 0.5);
                    Animation<double> fadeAnimation = animation.Drive(fadeValues);
                    return new FadeTransition(key: fadeTransitionKey, opacity: fadeAnimation, child: child);
                },
                child: child)));

        Finder GetItemFadeTransition() => Find.ByKey(fadeTransitionKey);

        Finds.Nothing(GetItemFadeTransition());

        // Start gesture on first item
        TestGesture drag = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);

        // Drag enough for transition animation defined in proxyDecorator to start.
        drag.MoveBy(new Offset(0.0, 50.0));
        tester.Pump();

        // At the start, opacity should be at 1.0.
        Finds.OneWidget(GetItemFadeTransition());
        FadeTransition fadeTransition = tester.Widget<FadeTransition>(GetItemFadeTransition());
        Assert.Equal(1.0, fadeTransition.Opacity.Value);

        // Let animation run halfway.
        tester.Pump(TimeSpan.FromMilliseconds(125));
        fadeTransition = tester.Widget<FadeTransition>(GetItemFadeTransition());
        Assert.True(fadeTransition.Opacity.Value > 0.5);
        Assert.True(fadeTransition.Opacity.Value < 1.0);

        // Allow animation to run to the end.
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByKey(fadeTransitionKey));
        fadeTransition = tester.Widget<FadeTransition>(GetItemFadeTransition());
        Assert.Equal(0.5, fadeTransition.Opacity.Value);

        // Finish reordering.
        drag.Up();
        tester.PumpAndSettle();
        Finds.Nothing(GetItemFadeTransition());
    }

    [Fact(DisplayName = "ReorderableList supports items with nested list views without throwing layout exception.")]
    public void ReorderableListSupportsItemsWithNestedListViewsWithoutThrowingLayoutException()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(
            builder: (context, child) => new MediaQuery(
                data: MediaQuery.Of(context).CopyWith(padding: EdgeInsets.Only(top: 50.0)),
                child: child!),
            home: new ReorderableList(
                itemCount: 10,
                itemBuilder: (context, index) => new ReorderableDragStartListener(
                    index: index,
                    key: new ValueKey<int>(index),
                    child: new Column(
                        children:
                        [
                            new ListView(
                                shrinkWrap: true,
                                physics: new ClampingScrollPhysics(),
                                children: [new Text("Other data"), new Text("Other data"), new Text("Other data")]),
                        ])),
                onReorderItem: (_, _) => { })));

        // Start gesture on first item
        TestGesture drag = tester.StartGesture(
            tester.GetCenter(Find.ByKey(new ValueKey<int>(0))),
            kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);

        // Drag enough for move to start
        drag.MoveBy(new Offset(0.0, 50.0));
        tester.PumpAndSettle();

        // There shouldn't be a layout overflow exception.
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "ReorderableList supports items with nested list views without throwing layout exception.")]
    public void ReorderableListSupportsItemsWithNestedListViewsWithoutThrowingLayoutException2()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/83224.
        tester.PumpWidget(new TestWidgetsApp(
            builder: (context, child) => new MediaQuery(
                data: MediaQuery.Of(context).CopyWith(padding: EdgeInsets.Only(top: 50.0)),
                child: child!),
            home: new ReorderableList(
                itemCount: 10,
                itemBuilder: (context, index) => new ReorderableDragStartListener(
                    index: index,
                    key: new ValueKey<int>(index),
                    child: new Column(
                        children:
                        [
                            new ListView(
                                shrinkWrap: true,
                                physics: new ClampingScrollPhysics(),
                                children: [new Text("Other data"), new Text("Other data"), new Text("Other data")]),
                        ])),
                onReorderItem: (_, _) => { })));

        // Start gesture on first item.
        TestGesture drag = tester.StartGesture(
            tester.GetCenter(Find.ByKey(new ValueKey<int>(0))),
            kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);

        // Drag enough for move to start.
        drag.MoveBy(new Offset(0.0, 50.0));
        tester.PumpAndSettle();

        // There shouldn't be a layout overflow exception.
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "SliverReorderableList - properly animates the drop in a reversed list")]
    public void SliverReorderableListProperlyAnimatesTheDropInAReversedList()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/110949
        var items = Enumerable.Range(0, 8).Select((int index) => index).ToList();

        void PressDragRelease(Offset start, Offset delta)
        {
            TestGesture drag = tester.StartGesture(start, kind: PointerDeviceKind.Touch);
            tester.Pump(GestureConstants.PressTimeout);
            drag.MoveBy(delta);
            tester.PumpAndSettle();
            drag.Up();
            tester.Pump();
        }

        // The TestList is 800x600 SliverReorderableList with 8 items 800x100 each.
        // Each item has a text widget with 'item $index' that can be moved by a
        // press and drag gesture. For this test we are reversing the order so
        // the first item is at the bottom.
        tester.PumpWidget(new TestList(items: items, reverse: true));

        Assert.Equal(new Offset(0.0, 500.0), tester.GetTopLeft(Find.Text("item 0")));
        Assert.Equal(new Offset(0.0, 300.0), tester.GetTopLeft(Find.Text("item 2")));

        // Drag item 0 up and insert it between item 1 and item 2. It should
        // smoothly animate.
        PressDragRelease(tester.GetCenter(Find.Text("item 0")), new Offset(0.0, -50.0));
        Assert.Equal(new Offset(0.0, 450.0), tester.GetTopLeft(Find.Text("item 0")));
        Assert.Equal(new Offset(0.0, 500.0), tester.GetTopLeft(Find.Text("item 1")));
        Assert.Equal(new Offset(0.0, 300.0), tester.GetTopLeft(Find.Text("item 2")));

        // After the first several frames we should be moving closer to the final position,
        // not further away as was the case with the original bug.
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Assert.True(tester.GetTopLeft(Find.Text("item 0")).Dy < 450);
        Assert.True(tester.GetTopLeft(Find.Text("item 0")).Dy > 400);

        // Sample the middle (don't use exact values as it depends on the internal
        // curve being used).
        tester.Pump(TimeSpan.FromMilliseconds(125));
        Assert.True(tester.GetTopLeft(Find.Text("item 0")).Dy < 450);
        Assert.True(tester.GetTopLeft(Find.Text("item 0")).Dy > 400);

        // Sample the end of the animation.
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.True(tester.GetTopLeft(Find.Text("item 0")).Dy < 450);
        Assert.True(tester.GetTopLeft(Find.Text("item 0")).Dy > 400);

        // Wait for it to finish, it should be back to the original position
        tester.PumpAndSettle();
        Assert.Equal(new Offset(0.0, 400.0), tester.GetTopLeft(Find.Text("item 0")));
    }

    [Fact(DisplayName = "SliverReorderableList - properly animates the drop at starting position in a reversed list")]
    public void SliverReorderableListProperlyAnimatesTheDropAtStartingPositionInAReversedList()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/84625
        var items = Enumerable.Range(0, 8).Select((int index) => index).ToList();

        void PressDragRelease(Offset start, Offset delta)
        {
            TestGesture drag = tester.StartGesture(start, kind: PointerDeviceKind.Touch);
            tester.Pump(GestureConstants.PressTimeout);
            drag.MoveBy(delta);
            tester.PumpAndSettle();
            drag.Up();
            tester.Pump();
        }

        // The TestList is 800x600 SliverReorderableList with 8 items 800x100 each.
        // Each item has a text widget with 'item $index' that can be moved by a
        // press and drag gesture. For this test we are reversing the order so
        // the first item is at the bottom.
        tester.PumpWidget(new TestList(items: items, reverse: true));

        Assert.Equal(new Offset(0.0, 500.0), tester.GetTopLeft(Find.Text("item 0")));
        Assert.Equal(new Offset(0.0, 400.0), tester.GetTopLeft(Find.Text("item 1")));

        // Drag item 0 downwards off the edge and let it snap back. It should
        // smoothly animate back up.
        PressDragRelease(tester.GetCenter(Find.Text("item 0")), new Offset(0.0, 50.0));
        Assert.Equal(new Offset(0.0, 550.0), tester.GetTopLeft(Find.Text("item 0")));
        Assert.Equal(new Offset(0.0, 400.0), tester.GetTopLeft(Find.Text("item 1")));

        // After the first several frames we should be moving closer to the final position,
        // not further away as was the case with the original bug.
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Assert.True(tester.GetTopLeft(Find.Text("item 0")).Dy < 550);

        // Sample the middle (don't use exact values as it depends on the internal
        // curve being used).
        tester.Pump(TimeSpan.FromMilliseconds(125));
        Assert.True(tester.GetTopLeft(Find.Text("item 0")).Dy < 550);

        // Wait for it to finish, it should be back to the original position
        tester.PumpAndSettle();
        Assert.Equal(new Offset(0.0, 500.0), tester.GetTopLeft(Find.Text("item 0")));
    }

    [Fact(DisplayName = "SliverReorderableList - properly animates the drop at starting position")]
    public void SliverReorderableListProperlyAnimatesTheDropAtStartingPosition()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/150843
        // This tests the overshoot case where an item is dragged back 110% of the way
        var items = Enumerable.Range(0, 3).Select((int index) => index).ToList();

        // The TestList is 300x100 SliverReorderableList with 3 items 100x100 each.
        // Each item has a text widget with 'item $index' that can be moved by a
        // press and drag gesture. For this test the first item is at the top
        tester.PumpWidget(new TestList(items: items));

        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.Text("item 0")));
        Assert.Equal(new Offset(0.0, 100.0), tester.GetTopLeft(Find.Text("item 1")));

        // Drag item 0 downwards and then upwards.
        TestGesture drag = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);
        drag.MoveBy(new Offset(0.0, 100.0));
        tester.PumpAndSettle();
        drag.MoveBy(new Offset(0.0, -110.0));
        tester.Pump();
        Assert.Equal(new Offset(0.0, -10.0), tester.GetTopLeft(Find.Text("item 0")));
        Assert.Equal(new Offset(0.0, 100.0), tester.GetTopLeft(Find.Text("item 1")));

        // Now leave the drag, it should go to index 0.
        drag.Up();
        tester.Pump();

        // It should not go to index 1 and come back
        tester.Pump(TimeSpan.FromMilliseconds(200));
        Assert.True(tester.GetTopLeft(Find.Text("item 0")).Dy < 50);
    }

    [Fact(DisplayName = "SliverReorderableList - properly animates the drop at starting position with reverse:true")]
    public void SliverReorderableListProperlyAnimatesTheDropAtStartingPositionWithReverseTrue()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/150843
        // This tests the overshoot case where an item is dragged back 110% of the way in a reverse list
        var items = Enumerable.Range(0, 3).Select((int index) => index).ToList();

        // The TestList is 300x100 SliverReorderableList with 3 items 100x100 each.
        // Each item has a text widget with 'item $index' that can be moved by a
        // press and drag gesture. For this test the first item is at the top
        tester.PumpWidget(new TestList(items: items, reverse: true));

        Assert.Equal(new Offset(0.0, 300.0), tester.GetTopLeft(Find.Text("item 2")));
        Assert.Equal(new Offset(0.0, 400.0), tester.GetTopLeft(Find.Text("item 1")));

        // Drag item 2 downwards and then upwards.
        TestGesture drag = tester.StartGesture(tester.GetCenter(Find.Text("item 2")), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);
        drag.MoveBy(new Offset(0.0, 100.0));
        tester.PumpAndSettle();
        drag.MoveBy(new Offset(0.0, -110.0));
        tester.Pump();
        Assert.Equal(new Offset(0.0, 290.0), tester.GetTopLeft(Find.Text("item 2")));
        Assert.Equal(new Offset(0.0, 300.0), tester.GetTopLeft(Find.Text("item 1")));

        // Now leave the drag, it should go to index 1.
        drag.Up();
        tester.Pump();

        // It should not go to index 0 and come back
        tester.Pump(TimeSpan.FromMilliseconds(200));
        Assert.True(tester.GetTopLeft(Find.Text("item 2")).Dy > 350);
    }

    [Fact(DisplayName = "SliverReorderableList - properly animates the drop at starting position (undershoot)")]
    public void SliverReorderableListProperlyAnimatesTheDropAtStartingPositionUndershoot()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/88331
        // This tests the edge case where an item is dragged back only 90% of the way
        var items = Enumerable.Range(0, 3).Select((int index) => index).ToList();

        // The TestList is 300x100 SliverReorderableList with 3 items 100x100 each.
        // Each item has a text widget with 'item $index' that can be moved by a
        // press and drag gesture. For this test the first item is at the top
        tester.PumpWidget(new TestList(items: items));

        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.Text("item 0")));
        Assert.Equal(new Offset(0.0, 100.0), tester.GetTopLeft(Find.Text("item 1")));

        // Drag item 0 downwards and then upwards (but not all the way back).
        TestGesture drag = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);
        drag.MoveBy(new Offset(0.0, 100.0));
        tester.PumpAndSettle();
        drag.MoveBy(new Offset(0.0, -90.0));
        tester.Pump();
        Assert.Equal(new Offset(0.0, 10.0), tester.GetTopLeft(Find.Text("item 0")));
        Assert.Equal(new Offset(0.0, 100.0), tester.GetTopLeft(Find.Text("item 1")));

        // Now leave the drag, it should go to index 0.
        drag.Up();
        tester.Pump();

        // It should animate back to the original position
        tester.Pump(TimeSpan.FromMilliseconds(200));
        Assert.True(tester.GetTopLeft(Find.Text("item 0")).Dy < 10);
    }

    [Fact(DisplayName =
        "SliverReorderableList - properly animates the drop at starting position with reverse:true (undershoot)")]
    public void SliverReorderableListProperlyAnimatesTheDropAtStartingPositionWithReverseTrueUnd()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/88331
        // This tests the edge case where an item is dragged back only 90% of the way in a reverse list
        var items = Enumerable.Range(0, 3).Select((int index) => index).ToList();

        // The TestList is 300x100 SliverReorderableList with 3 items 100x100 each.
        // Each item has a text widget with 'item $index' that can be moved by a
        // press and drag gesture. For this test the first item is at the top
        tester.PumpWidget(new TestList(items: items, reverse: true));

        Assert.Equal(new Offset(0.0, 300.0), tester.GetTopLeft(Find.Text("item 2")));
        Assert.Equal(new Offset(0.0, 400.0), tester.GetTopLeft(Find.Text("item 1")));

        // Drag item 2 downwards and then upwards (but not all the way back).
        TestGesture drag = tester.StartGesture(tester.GetCenter(Find.Text("item 2")), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);
        drag.MoveBy(new Offset(0.0, 100.0));
        tester.PumpAndSettle();
        drag.MoveBy(new Offset(0.0, -90.0));
        tester.Pump();
        Assert.Equal(new Offset(0.0, 310.0), tester.GetTopLeft(Find.Text("item 2")));
        Assert.Equal(new Offset(0.0, 300.0), tester.GetTopLeft(Find.Text("item 1")));

        // Now leave the drag, it should go to index 1.
        drag.Up();
        tester.Pump();

        // It should animate back to the original position
        tester.Pump(TimeSpan.FromMilliseconds(200));
        Assert.Equal(300.0, tester.GetTopLeft(Find.Text("item 2")).Dy, 10.0);
    }

    [Fact(DisplayName = "ReorderableList animation jumping on interruption")]
    public void ReorderableListAnimationJumpingOnInterruption()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/173243
        var items = Enumerable.Range(0, 3).Select((int index) => index).ToList();

        tester.PumpWidget(new TestList(items: items));
        tester.PumpAndSettle();

        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.Text("item 0")));
        Assert.Equal(new Offset(0.0, 100.0), tester.GetTopLeft(Find.Text("item 1")));

        TestGesture drag = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);

        // Drag item 0 down past the swap threshold at 50px.
        for (int i = 0; i < 6; i++)
        {
            drag.MoveBy(new Offset(0.0, 10.0));
            tester.Pump(TimeSpan.FromMilliseconds(50));
        }

        double item1YBeforeInterrupt = tester.GetCenter(Find.Text("item 1")).Dy;

        // Drag back to trigger swap reversal.
        drag.MoveBy(new Offset(0.0, -10.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));

        double item1YAfterInterrupt = tester.GetCenter(Find.Text("item 1")).Dy;

        // Position should not jump when animation is interrupted.
        Assert.Equal(item1YBeforeInterrupt, item1YAfterInterrupt, 5.0);

        for (int i = 0; i < 5; i++)
        {
            drag.MoveBy(new Offset(0.0, -10.0));
            tester.Pump(TimeSpan.FromMilliseconds(50));
        }

        drag.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "SliverReorderableList calls onReorderStart and onReorderEnd correctly")]
    public void SliverReorderableListCallsOnReorderStartAndOnReorderEndCorrectly()
    {
        using var tester = new FrameworkDartTester();
        var items = Enumerable.Range(0, 8).Select((int index) => index).ToList();
        int? startIndex = null;
        int? endIndex = null;
        Finder item0 = Find.TextContaining("item 0");

        tester.PumpWidget(new TestList(
            items: items,
            onReorderStart: index => startIndex = index,
            onReorderEnd: index => endIndex = index));

        TestGesture drag = tester.StartGesture(tester.GetCenter(item0), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);
        // Drag enough for move to start.
        drag.MoveBy(new Offset(0.0, 20.0));

        Assert.Equal(0, startIndex);
        Assert.Null(endIndex);

        // Move item0 from index 0 to index 3
        drag.MoveBy(new Offset(0.0, 300.0));
        tester.PumpAndSettle();
        drag.Up();
        tester.PumpAndSettle();

        Assert.Equal(3, endIndex);

        startIndex = null;
        endIndex = null;

        drag = tester.StartGesture(tester.GetCenter(item0), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);
        // Drag enough for move to start.
        drag.MoveBy(new Offset(0.0, 20.0));

        Assert.Equal(2, startIndex);
        Assert.Null(endIndex);

        // Move item0 from index 2 to index 0
        drag.MoveBy(new Offset(0.0, -200.0));
        tester.PumpAndSettle();
        drag.Up();
        tester.PumpAndSettle();

        Assert.Equal(0, endIndex);
    }

    [Fact(DisplayName = "ReorderableList calls onReorderStart and onReorderEnd correctly")]
    public void ReorderableListCallsOnReorderStartAndOnReorderEndCorrectly()
    {
        using var tester = new FrameworkDartTester();
        var items = Enumerable.Range(0, 8).Select((int index) => index).ToList();
        int? startIndex = null;
        int? endIndex = null;
        Finder item0 = Find.TextContaining("item 0");

        void HandleReorder(int fromIndex, int toIndex)
        {
            items.Insert(toIndex, items.TakeAt(fromIndex));
        }

        tester.PumpWidget(new TestWidgetsApp(home: new ReorderableList(
            itemCount: items.Count,
            itemBuilder: (context, index) => new SizedBox(
                key: new ValueKey<int>(items[index]),
                height: 100.0,
                child: new ReorderableDelayedDragStartListener(index: index, child: new Text($"item {items[index]}"))),
            onReorderItem: HandleReorder,
            onReorderStart: index => startIndex = index,
            onReorderEnd: index => endIndex = index)));

        TestGesture drag = tester.StartGesture(tester.GetCenter(item0), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout);
        // Drag enough for move to start.
        drag.MoveBy(new Offset(0.0, 20.0));

        Assert.Equal(0, startIndex);
        Assert.Null(endIndex);

        // Move item0 from index 0 to index 3
        drag.MoveBy(new Offset(0.0, 300.0));
        tester.PumpAndSettle();
        drag.Up();
        tester.PumpAndSettle();

        Assert.Equal(3, endIndex);

        startIndex = null;
        endIndex = null;

        drag = tester.StartGesture(tester.GetCenter(item0), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout);
        // Drag enough for move to start.
        drag.MoveBy(new Offset(0.0, 20.0));

        Assert.Equal(2, startIndex);
        Assert.Null(endIndex);

        // Move item0 from index 2 to index 0
        drag.MoveBy(new Offset(0.0, -200.0));
        tester.PumpAndSettle();
        drag.Up();
        tester.PumpAndSettle();

        Assert.Equal(0, endIndex);
    }

    [Fact(DisplayName = "SliverReorderableList calls old onReorder callback correctly")]
    public void SliverReorderableListCallsOldOnReorderCallbackCorrectly()
    {
        using var tester = new FrameworkDartTester();
        const int itemCount = 5;
        int onReorderCallCount = 0;
        var items = Enumerable.Range(0, itemCount).Select((int index) => index).ToList();

        void HandleReorder(int fromIndex, int toIndex)
        {
            onReorderCallCount += 1;

            if (fromIndex < toIndex)
            {
                toIndex -= 1;
            }

            items.Insert(toIndex, items.TakeAt(fromIndex));
        }

        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            slivers:
            [
                new SliverReorderableList(
                    itemCount: items.Count,
                    itemBuilder: (context, index) => new SizedBox(
                        key: new ValueKey<int>(items[index]),
                        height: 100.0,
                        child: new ReorderableDragStartListener(index: index, child: new Text($"item {items[index]}"))),
                    onReorder: HandleReorder),
            ])));

        // Start gesture on the first item.
        TestGesture dragDown = tester.StartGesture(
            tester.GetCenter(Find.Text("item 0")),
            kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);

        // Drag enough to move down the first item.
        dragDown.MoveBy(new Offset(0.0, 50.0));
        tester.Pump();
        dragDown.Up();
        tester.PumpAndSettle();

        Assert.Equal(1, onReorderCallCount);
        Assert.Equal((int[])[1, 0, 2, 3, 4], items);

        // Now do the reverse.
        TestGesture dragUp = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);

        // Drag enough to move up the first item.
        dragUp.MoveBy(new Offset(0.0, -50.0));
        tester.Pump();
        dragUp.Up();
        tester.PumpAndSettle();

        Assert.Equal(2, onReorderCallCount);
        Assert.Equal((int[])[0, 1, 2, 3, 4], items);
    }

    [Fact(DisplayName = "SliverReorderableList calls onReorderItem callback correctly")]
    public void SliverReorderableListCallsOnReorderItemCallbackCorrectly()
    {
        using var tester = new FrameworkDartTester();
        const int itemCount = 5;
        var items = Enumerable.Range(0, itemCount).Select((int index) => index).ToList();

        void HandleReorderItem(int fromIndex, int toIndex)
        {
            items.Insert(toIndex, items.TakeAt(fromIndex));
        }

        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            slivers:
            [
                new SliverReorderableList(
                    itemCount: items.Count,
                    itemBuilder: (context, index) => new SizedBox(
                        key: new ValueKey<int>(items[index]),
                        height: 100.0,
                        child: new ReorderableDragStartListener(index: index, child: new Text($"item {items[index]}"))),
                    onReorderItem: HandleReorderItem),
            ])));

        // Start gesture on the first item.
        TestGesture dragDown = tester.StartGesture(
            tester.GetCenter(Find.Text("item 0")),
            kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);

        // Drag enough to move down the first item.
        dragDown.MoveBy(new Offset(0.0, 50.0));
        tester.Pump();
        dragDown.Up();
        tester.PumpAndSettle();

        Assert.Equal((int[])[1, 0, 2, 3, 4], items);

        // Now do the reverse.
        TestGesture dragUp = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);

        // Drag enough to move up the first item.
        dragUp.MoveBy(new Offset(0.0, -50.0));
        tester.Pump();
        dragUp.Up();
        tester.PumpAndSettle();

        Assert.Equal((int[])[0, 1, 2, 3, 4], items);
    }

    [DebugOnlyFact(DisplayName = "SliverReorderableList asserts if neither onReorder and onReorderItem are provided")]
    public void SliverReorderableListAssertsIfNeitherOnReorderAndOnReorderItemAreProvided()
    {
        using var tester = new FrameworkDartTester();
        Assert.ThrowsAny<AssertionError>(() => new SliverReorderableList(
            itemBuilder: (_, _) => new SizedBox(),
            itemCount: 0));
    }

    [DebugOnlyFact(DisplayName = "SliverReorderableList asserts if both onReorder and onReorderItem are provided")]
    public void SliverReorderableListAssertsIfBothOnReorderAndOnReorderItemAreProvided()
    {
        using var tester = new FrameworkDartTester();
        Assert.ThrowsAny<AssertionError>(() => new SliverReorderableList(
            onReorder: (_, _) => { },
            onReorderItem: (_, _) => { },
            itemBuilder: (_, _) => new SizedBox(),
            itemCount: 0));
    }

    [Fact(DisplayName = "ReorderableList calls old onReorder callback correctly")]
    public void ReorderableListCallsOldOnReorderCallbackCorrectly()
    {
        using var tester = new FrameworkDartTester();
        const int itemCount = 5;
        int onReorderCallCount = 0;
        var items = Enumerable.Range(0, itemCount).Select((int index) => index).ToList();

        void HandleReorder(int fromIndex, int toIndex)
        {
            onReorderCallCount += 1;

            if (fromIndex < toIndex)
            {
                toIndex -= 1;
            }

            items.Insert(toIndex, items.TakeAt(fromIndex));
        }

        tester.PumpWidget(new TestWidgetsApp(home: new ReorderableList(
            itemCount: items.Count,
            itemBuilder: (context, index) => new SizedBox(
                key: new ValueKey<int>(items[index]),
                height: 100.0,
                child: new ReorderableDragStartListener(index: index, child: new Text($"item {items[index]}"))),
            onReorder: HandleReorder)));

        // Start gesture on the first item.
        TestGesture dragDown = tester.StartGesture(
            tester.GetCenter(Find.Text("item 0")),
            kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);

        // Drag enough to move down the first item.
        dragDown.MoveBy(new Offset(0.0, 50.0));
        tester.Pump();
        dragDown.Up();
        tester.PumpAndSettle();

        Assert.Equal(1, onReorderCallCount);
        Assert.Equal((int[])[1, 0, 2, 3, 4], items);

        // Now do the reverse.
        TestGesture dragUp = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);

        // Drag enough to move up the first item.
        dragUp.MoveBy(new Offset(0.0, -50.0));
        tester.Pump();
        dragUp.Up();
        tester.PumpAndSettle();

        Assert.Equal(2, onReorderCallCount);
        Assert.Equal((int[])[0, 1, 2, 3, 4], items);
    }

    [Fact(DisplayName = "ReorderableList calls onReorderItem callback correctly")]
    public void ReorderableListCallsOnReorderItemCallbackCorrectly()
    {
        using var tester = new FrameworkDartTester();
        const int itemCount = 5;
        var items = Enumerable.Range(0, itemCount).Select((int index) => index).ToList();

        void HandleReorderItem(int fromIndex, int toIndex)
        {
            items.Insert(toIndex, items.TakeAt(fromIndex));
        }

        tester.PumpWidget(new TestWidgetsApp(home: new ReorderableList(
            itemCount: items.Count,
            itemBuilder: (context, index) => new SizedBox(
                key: new ValueKey<int>(items[index]),
                height: 100.0,
                child: new ReorderableDragStartListener(index: index, child: new Text($"item {items[index]}"))),
            onReorderItem: HandleReorderItem)));

        // Start gesture on the first item.
        TestGesture dragDown = tester.StartGesture(
            tester.GetCenter(Find.Text("item 0")),
            kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);

        // Drag enough to move down the first item.
        dragDown.MoveBy(new Offset(0.0, 50.0));
        tester.Pump();
        dragDown.Up();
        tester.PumpAndSettle();

        Assert.Equal((int[])[1, 0, 2, 3, 4], items);

        // Now do the reverse.
        TestGesture dragUp = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);

        // Drag enough to move up the first item.
        dragUp.MoveBy(new Offset(0.0, -50.0));
        tester.Pump();
        dragUp.Up();
        tester.PumpAndSettle();

        Assert.Equal((int[])[0, 1, 2, 3, 4], items);
    }

    [DebugOnlyFact(DisplayName = "ReorderableList asserts if neither onReorder and onReorderItem are provided")]
    public void ReorderableListAssertsIfNeitherOnReorderAndOnReorderItemAreProvided()
    {
        using var tester = new FrameworkDartTester();
        Assert.ThrowsAny<AssertionError>(() => new ReorderableList(
            itemBuilder: (_, _) => new SizedBox(),
            itemCount: 0));
    }

    [DebugOnlyFact(DisplayName = "ReorderableList asserts if both onReorder and onReorderItem are provided")]
    public void ReorderableListAssertsIfBothOnReorderAndOnReorderItemAreProvided()
    {
        using var tester = new FrameworkDartTester();
        Assert.ThrowsAny<AssertionError>(() => new ReorderableList(
            onReorder: (_, _) => { },
            onReorderItem: (_, _) => { },
            itemBuilder: (_, _) => new SizedBox(),
            itemCount: 0));
    }

    [DebugOnlyFact(DisplayName = "ReorderableList asserts on both non-null itemExtent and prototypeItem")]
    public void ReorderableListAssertsOnBothNonNullItemExtentAndPrototypeItem()
    {
        using var tester = new FrameworkDartTester();
        List<int> numbers = [0, 1, 2];
        Assert.ThrowsAny<AssertionError>(() => new ReorderableList(
            itemBuilder: (context, index) => new SizedBox(
                key: new ValueKey<int>(numbers[index]),
                height: 20.0 + numbers[index] * 10.0,
                child: new ReorderableDragStartListener(index: index, child: new Text(numbers[index].ToString()!))),
            itemCount: numbers.Count,
            itemExtent: 30.0,
            prototypeItem: new SizedBox(),
            onReorderItem: (_, _) => { }));
    }

    [Fact(DisplayName = "ReorderableList passes itemExtentBuilder to SliverReorderableList")]
    public void ReorderableListPassesItemExtentBuilderToSliverReorderableList()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/155936
        const int itemCount = 5;
        List<double> items = [10.0, 20.0, 30.0, 40.0, 50.0];

        void HandleReorder(int fromIndex, int toIndex)
        {
            items.Insert(toIndex, items.TakeAt(fromIndex));
        }

        // The list has five elements, that indicate the extent for the item at the given index.
        tester.PumpWidget(new TestWidgetsApp(home: new ReorderableList(
            itemBuilder: (_, index) => new SizedBox(
                key: new ValueKey<double>(items[index]),
                child: new Text($"Item {index}")),
            itemCount: itemCount,
            onReorderItem: HandleReorder,
            itemExtentBuilder: (index, dimensions) => items[index])));

        Dictionary<int, double> expectedExtents = new Dictionary<int, double>
        {
            [0] = 10.0,
            [1] = 20.0,
            [2] = 30.0,
            [3] = 40.0,
            [4] = 50.0,
        };

        Dictionary<int, double> itemExtents =
        new Dictionary<int, double>((IEnumerable<KeyValuePair<int, double>>)[
            .. Enumerable.Range(0, itemCount).Select(
                i => new KeyValuePair<int, double>(i, tester.GetSize(Find.Text($"Item {i}")).Height)),
        ]);

        Assert.Equal(expectedExtents, itemExtents);
    }

    [DebugOnlyFact(DisplayName = "SliverReorderableList asserts on both non-null itemExtent and prototypeItem")]
    public void SliverReorderableListAssertsOnBothNonNullItemExtentAndPrototypeItem()
    {
        using var tester = new FrameworkDartTester();
        List<int> numbers = [0, 1, 2];
        Assert.ThrowsAny<AssertionError>(() => new SliverReorderableList(
            itemBuilder: (context, index) => new SizedBox(
                key: new ValueKey<int>(numbers[index]),
                height: 20.0 + numbers[index] * 10.0,
                child: new ReorderableDragStartListener(index: index, child: new Text(numbers[index].ToString()!))),
            itemCount: numbers.Count,
            itemExtent: 30.0,
            prototypeItem: new SizedBox(),
            onReorderItem: (_, _) => { }));
    }

    [Fact(DisplayName = "if itemExtent is non-null, children have same extent in the scroll direction")]
    public void IfItemExtentIsNonNullChildrenHaveSameExtentInTheScrollDirection()
    {
        using var tester = new FrameworkDartTester();
        List<int> numbers = [0, 1, 2];

        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (context,
            setState) => new ReorderableList(
            itemBuilder: (context, index) => new SizedBox(
                key: new ValueKey<int>(numbers[index]),
                height: 20.0 + numbers[index] * 10.0,
                child: new ReorderableDragStartListener(index: index, child: new Text(numbers[index].ToString()!))),
            itemCount: numbers.Count,
            itemExtent: 30.0,
            onReorderItem: (fromIndex, toIndex) =>
            {
                int value = numbers.TakeAt(fromIndex);
                numbers.Insert(toIndex, value);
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
        using var tester = new FrameworkDartTester();
        List<int> numbers = [0, 1, 2];

        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (context,
            setState) => new ReorderableList(
            itemBuilder: (context, index) => new SizedBox(
                key: new ValueKey<int>(numbers[index]),
                height: 20.0 + numbers[index] * 10.0,
                child: new ReorderableDragStartListener(index: index, child: new Text(numbers[index].ToString()!))),
            itemCount: numbers.Count,
            prototypeItem: new SizedBox(height: 30.0, child: new Text("3")),
            onReorderItem: (_, _) => { }))));

        double item0Height = tester.GetSize(Find.Text("0").HitTestable()).Height;
        double item1Height = tester.GetSize(Find.Text("1").HitTestable()).Height;
        double item2Height = tester.GetSize(Find.Text("2").HitTestable()).Height;

        Assert.Equal(30.0, item0Height);
        Assert.Equal(30.0, item1Height);
        Assert.Equal(30.0, item2Height);
    }

    [Fact(DisplayName = "ReorderableDragStartListener It should allow the item to be dragged when enabled is true")]
    public void ItShouldAllowTheItemToBeDraggedWhenEnabledIsTrue()
    {
        using var tester = new FrameworkDartTester();
        const int itemCount = 5;
        int onReorderCallCount = 0;
        var items = Enumerable.Range(0, itemCount).Select((int index) => index).ToList();

        void HandleReorder(int fromIndex, int toIndex)
        {
            onReorderCallCount += 1;
            items.Insert(toIndex, items.TakeAt(fromIndex));
        }

        // The list has five elements of height 100
        tester.PumpWidget(new TestWidgetsApp(home: new ReorderableList(
            itemCount: itemCount,
            itemBuilder: (context, index) => new SizedBox(
                key: new ValueKey<int>(items[index]),
                height: 100.0,
                child: new ReorderableDragStartListener(index: index, child: new Text($"item {items[index]}"))),
            onReorderItem: HandleReorder)));

        // Start gesture on first item
        TestGesture drag = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);

        // Drag enough to move down the first item
        drag.MoveBy(new Offset(0.0, 50.0));
        tester.Pump();
        drag.Up();
        tester.PumpAndSettle();

        Assert.Equal(1, onReorderCallCount);
        Assert.Equal((int[])[1, 0, 2, 3, 4], items);
    }

    [Fact(DisplayName =
        "ReorderableDragStartListener It should not allow the item to be dragged when enabled is false")]
    public void ItShouldNotAllowTheItemToBeDraggedWhenEnabledIsFalse()
    {
        using var tester = new FrameworkDartTester();
        const int itemCount = 5;
        int onReorderCallCount = 0;
        var items = Enumerable.Range(0, itemCount).Select((int index) => index).ToList();

        void HandleReorder(int fromIndex, int toIndex)
        {
            onReorderCallCount += 1;
            items.Insert(toIndex, items.TakeAt(fromIndex));
        }

        // The list has five elements of height 100
        tester.PumpWidget(new TestWidgetsApp(home: new ReorderableList(
            itemCount: itemCount,
            itemBuilder: (context, index) => new SizedBox(
                key: new ValueKey<int>(items[index]),
                height: 100.0,
                child: new ReorderableDragStartListener(
                    index: index,
                    enabled: false,
                    child: new Text($"item {items[index]}"))),
            onReorderItem: HandleReorder)));

        // Start gesture on first item
        TestGesture drag = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout);

        // Drag enough to move down the first item
        drag.MoveBy(new Offset(0.0, 50.0));
        tester.Pump();
        drag.Up();
        tester.PumpAndSettle();

        Assert.Equal(0, onReorderCallCount);
        Assert.Equal((int[])[0, 1, 2, 3, 4], items);
    }

    [Fact(DisplayName =
        "ReorderableDelayedDragStartListener It should allow the item to be dragged when enabled is true")]
    public void ReorderableDelayedDragStartListenerItShouldAllowTheItemToBeDraggedWhenEnabledIsT()
    {
        using var tester = new FrameworkDartTester();
        const int itemCount = 5;
        int onReorderCallCount = 0;
        var items = Enumerable.Range(0, itemCount).Select((int index) => index).ToList();

        void HandleReorder(int fromIndex, int toIndex)
        {
            onReorderCallCount += 1;
            items.Insert(toIndex, items.TakeAt(fromIndex));
        }

        // The list has five elements of height 100
        tester.PumpWidget(new TestWidgetsApp(home: new ReorderableList(
            itemCount: itemCount,
            itemBuilder: (context, index) => new SizedBox(
                key: new ValueKey<int>(items[index]),
                height: 100.0,
                child: new ReorderableDelayedDragStartListener(index: index, child: new Text($"item {items[index]}"))),
            onReorderItem: HandleReorder)));
        tester.PumpAndSettle();

        // Start gesture on first item
        TestGesture drag = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout);

        // Drag enough to move down the first item
        drag.MoveBy(new Offset(0.0, 50.0));
        tester.Pump();
        drag.Up();
        tester.PumpAndSettle();

        Assert.Equal(1, onReorderCallCount);
        Assert.Equal((int[])[1, 0, 2, 3, 4], items);
    }

    [Fact(DisplayName =
        "ReorderableDelayedDragStartListener It should not allow the item to be dragged when enabled is false")]
    public void ReorderableDelayedDragStartListenerItShouldNotAllowTheItemToBeDraggedWhenEnabled()
    {
        using var tester = new FrameworkDartTester();
        const int itemCount = 5;
        int onReorderCallCount = 0;
        var items = Enumerable.Range(0, itemCount).Select((int index) => index).ToList();

        void HandleReorder(int fromIndex, int toIndex)
        {
            onReorderCallCount += 1;
            items.Insert(toIndex, items.TakeAt(fromIndex));
        }

        // The list has five elements of height 100
        tester.PumpWidget(new TestWidgetsApp(home: new ReorderableList(
            itemCount: itemCount,
            itemBuilder: (context, index) => new SizedBox(
                key: new ValueKey<int>(items[index]),
                height: 100.0,
                child: new ReorderableDelayedDragStartListener(
                    index: index,
                    enabled: false,
                    child: new Text($"item {items[index]}"))),
            onReorderItem: HandleReorder)));

        // Start gesture on first item
        TestGesture drag = tester.StartGesture(tester.GetCenter(Find.Text("item 0")), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout);

        // Drag enough to move down the first item
        drag.MoveBy(new Offset(0.0, 50.0));
        tester.Pump();
        drag.Up();
        tester.PumpAndSettle();

        Assert.Equal(0, onReorderCallCount);
        Assert.Equal((int[])[0, 1, 2, 3, 4], items);
    }

    [Fact(DisplayName = "SliverReorderableList properly disposes items")]
    public void SliverReorderableListProperlyDisposesItems()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/105010
        const int itemCount = 5;
        var items = Enumerable.Range(0, itemCount).Select((int index) => index).ToList();
        bool showList = false;

        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (context, setState) =>
        {
            if (!showList)
            {
                return new GestureDetector(onTap: () => setState(() => showList = true), child: new Text("Show list"));
            }
            return new Column(
                children:
                [
                    new Expanded(child: new CustomScrollView(
                        slivers:
                        [
                            new SliverReorderableList(
                                itemCount: itemCount,
                                itemBuilder: (context, index) => new ReorderableDragStartListener(
                                    key: new ValueKey<string>($"item-{index}"),
                                    index: index,
                                    child: new TestListTile(title: new Text($"item {items[index]}"))),
                                onReorderItem: (_, _) => { }),
                        ])),
                    new GestureDetector(onTap: () => setState(() => showList = false), child: new Text("Close list")),
                ]);
        })));

        tester.Tap(Find.Text("Show list"));
        tester.PumpAndSettle();

        Finder item0 = Find.Text("item 0");
        Finds.OneWidget(item0);

        // Start gesture on first item without drag up event.
        TestGesture drag = tester.StartGesture(tester.GetCenter(item0), kind: PointerDeviceKind.Touch);
        drag.MoveBy(new Offset(0.0, 200.0));
        tester.Pump();

        tester.Tap(Find.Text("Close list"));
        tester.PumpAndSettle();

        Finds.Nothing(item0);
    }

    [Fact(DisplayName = "SliverReorderableList auto scrolls speed is configurable")]
    public void SliverReorderableListAutoScrollsSpeedIsConfigurable()
    {
        using var tester = new FrameworkDartTester();
        void PumpFor(TimeSpan duration, TimeSpan? interval = null)
        {
            TimeSpan effectiveInterval = interval ?? TimeSpan.FromMilliseconds(50);
            tester.Pump();

            int times = (int)Math.Ceiling(((double)duration.TotalMilliseconds / effectiveInterval.TotalMilliseconds));
            while (times > 0)
            {
                tester.Pump(effectiveInterval + TimeSpan.FromMilliseconds(1));
                tester.Idle();
                times--;
            }
        }

        double PumpListAndDrag(double autoScrollerVelocityScalar)
        {
            var items = Enumerable.Range(0, 10).Select((int index) => index).ToList();
            var scrollController = new ScrollController();
            tester.AddTearDown(() => scrollController.Dispose());

            tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
                controller: scrollController,
                slivers:
                [
                    new SliverReorderableList(
                        itemBuilder: (context, index) => new Container(
                            key: new ValueKey<int>(items[index]),
                            height: 100.0,
                            color: items[index] % 2 != 0 ? KRedColor : KGreenColor,
                            child: new ReorderableDragStartListener(
                                index: index,
                                child: new Row(
                                    crossAxisAlignment: CrossAxisAlignment.Start,
                                    children: [new Text($"item {items[index]}"), new Icon(KDragHandleIconData)]))),
                        itemCount: items.Count,
                        onReorderItem: (_, _) => { },
                        autoScrollerVelocityScalar: autoScrollerVelocityScalar),
                ])));

            Assert.Equal(0.0, scrollController.Offset);

            Finder item = Find.Text("item 0");
            TestGesture drag = tester.StartGesture(tester.GetCenter(item), kind: PointerDeviceKind.Touch);

            // Drag just enough to touch the edge but not surpass it, so the
            // auto scroller is not yet triggered
            drag.MoveBy(new Offset(0.0, 500.0));
            PumpFor(duration: TimeSpan.FromMilliseconds(200));

            Assert.Equal(0.0, scrollController.Offset);

            // Now drag a little bit more so the auto scroller triggers
            drag.MoveBy(new Offset(0.0, 50.0));
            PumpFor(
                duration: TimeSpan.FromMilliseconds(600),
                interval: TimeSpan.FromMilliseconds((int)Math.Round((1000.0 / autoScrollerVelocityScalar))));

            return scrollController.Offset;
        }

        const double fastVelocityScalar = 20.0;
        double offsetForFastScroller = PumpListAndDrag(autoScrollerVelocityScalar: fastVelocityScalar);

        // Reset widget tree
        tester.PumpWidget(new SizedBox());

        const double slowVelocityScalar = 5.0;
        double offsetForSlowScroller = PumpListAndDrag(autoScrollerVelocityScalar: slowVelocityScalar);

        Assert.Equal(fastVelocityScalar / slowVelocityScalar, offsetForFastScroller / offsetForSlowScroller);
    }

    [Fact(DisplayName = "Null check error when dragging and dropping last element into last index with reverse:true")]
    public void NullCheckErrorWhenDraggingAndDroppingLastElementIntoLastIndexWithReverseTrue()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/132077
        const int itemCount = 5;
        var items = Enumerable.Range(0, itemCount).Select((int index) => $"Item {index + 1}").ToList();

        tester.PumpWidget(new TestWidgetsApp(home: new ReorderableList(
            onReorderItem: (oldIndex, newIndex) =>
            {
                string item = items.TakeAt(oldIndex);
                items.Insert(newIndex, item);
            },
            itemCount: items.Count,
            reverse: true,
            itemBuilder: (context, index) => new ReorderableDragStartListener(
                key: new ValueKey<string>($"{index}"),
                index: index,
                child: new TestListTile(title: new Text(items[index]))))));

        // Start gesture on last item
        TestGesture drag = tester.StartGesture(tester.GetCenter(Find.Text("Item 5")), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout);

        // Drag to move up the last item, and drop at the last index
        drag.MoveBy(new Offset(0.0, -50.0));
        tester.Pump();
        drag.Up();
        tester.PumpAndSettle();

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "When creating a new item, be in the correct position")]
    public void WhenCreatingANewItemBeInTheCorrectPosition()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(home: new LayoutBuilder(builder: (_, view) =>
        {
            // The third one just appears on the screen
            double itemSize = view.MaxWidth / 2.0 - 20.0;
            return new CustomScrollView(
                scrollDirection: Axis.Horizontal,
                cacheExtent: 0.0,
                slivers:
                [
                    new SliverReorderableList(
                        itemBuilder: (context, index) => new ReorderableDragStartListener(
                            key: new ValueKey<int>(index),
                            index: index,
                            child: new Builder(builder: context => new SizedBox(
                                width: itemSize,
                                child: new Text($"{index}")))),
                        itemCount: 4,
                        onReorderItem: (_, _) => { }),
                ]);
        })));
        TestGesture drag = tester.StartGesture(tester.GetCenter(Find.Text("0")), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout);
        drag.MoveBy(new Offset(20.0, 0.0));
        tester.Pump();
        Finds.Nothing(Find.Text("3").HitTestable(at: Alignment.TopLeft));
        drag.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Tests the correctness of the drop animation in various scenarios")]
    public void TestsTheCorrectnessOfTheDropAnimationInVariousScenarios()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/138994
        Size screenSize = default;
        List<double> itemSizes = [20.0, 50.0, 30.0, 80.0, 100.0, 30.0];
        void PumpFor(bool reverse, Axis scrollDirection)
        {
            tester.PumpWidget(new TestWidgetsApp(home: new Builder(builder: context =>
            {
                screenSize = MediaQuery.SizeOf(context);
                return new CustomScrollView(
                    reverse: reverse,
                    scrollDirection: scrollDirection,
                    slivers:
                    [
                        new SliverReorderableList(
                            itemBuilder: (context, index) => new ReorderableDragStartListener(
                                key: new ValueKey<int>(index),
                                index: index,
                                child: new Builder(builder: context => new SizedBox(
                                    height: scrollDirection == Axis.Vertical
                                        ? itemSizes[index]
                                        : double.PositiveInfinity,
                                    width: scrollDirection == Axis.Horizontal
                                        ? itemSizes[index]
                                        : double.PositiveInfinity,
                                    child: new Text($"{index}")))),
                            itemCount: itemSizes.Count,
                            onReorderItem: (_, _) => { }),
                    ]);
            })));
        }

        void TestMove(int from, int to, bool reverse = false, Axis scrollDirection = Axis.Vertical)
        {
            PumpFor(reverse, scrollDirection);
            double targetOffset = (DartMatchers.Also(
                itemSizes.ToList(),
                it =>
                {
                    it.RemoveAt(from);
                }))[0..to].Sum();
            var targetPosition = reverse
                ? (scrollDirection == Axis.Vertical
                    ? new Offset(0.0, screenSize.Height - targetOffset - itemSizes[from])
                    : new Offset(screenSize.Width - targetOffset - itemSizes[from], 0.0))
                : (scrollDirection == Axis.Vertical ? new Offset(0.0, targetOffset) : new Offset(targetOffset, 0.0));
            Offset moveOffset = targetPosition - tester.GetTopLeft(Find.Text($"{from}"));
            tester.TimedDrag(Find.Text($"{from}"), moveOffset, TimeSpan.FromSeconds(1));
            // Before the drop animation starts
            Offset animationBeginOffset = tester.GetTopLeft(Find.Text($"{from}"));
            // Halfway through the animation
            tester.Pump(TimeSpan.FromMilliseconds(125));
            Assert.Equal(
                Offset.Lerp(animationBeginOffset, targetPosition, 0.5),
                tester.GetTopLeft(Find.Text($"{from}")));
            // Animation ends
            tester.Pump(TimeSpan.FromMilliseconds(125));
            Assert.Equal(targetPosition, tester.GetTopLeft(Find.Text($"{from}")));
            tester.PumpAndSettle();
        }

        List<(int, int)> testCases = [(3, 1), (3, 3), (3, 5), (0, 5), (5, 0)];
        foreach (var element in testCases)
        {
            TestMove(element.Item1, element.Item2);
            TestMove(element.Item1, element.Item2, reverse: true);
            TestMove(element.Item1, element.Item2, scrollDirection: Axis.Horizontal);
            TestMove(element.Item1, element.Item2, reverse: true, scrollDirection: Axis.Horizontal);
        }
    }

    [Fact(DisplayName = "Tests that the item position is correct when prototypeItem or itemExtent are set")]
    public void TestsThatTheItemPositionIsCorrectWhenPrototypeItemOrItemExtentAreSet()
    {
        using var tester = new FrameworkDartTester();
        void PumpFor(Widget? prototypeItem = null, double? itemExtent = null)
        {
            tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
                slivers:
                [
                    new SliverReorderableList(
                        itemBuilder: (context, index) => new ReorderableDragStartListener(
                            key: new ValueKey<int>(index),
                            index: index,
                            child: new SizedBox(height: 100.0, child: new Text($"{index}"))),
                        itemCount: 5,
                        itemExtent: itemExtent,
                        prototypeItem: prototypeItem,
                        onReorderItem: (_, _) => { }),
                ])));
        }

        void TestFor(Widget? prototypeItem = null, double? itemExtent = null)
        {
            PumpFor(prototypeItem: prototypeItem, itemExtent: itemExtent);
            TestGesture drag = tester.StartGesture(tester.GetCenter(Find.Text("0")), kind: PointerDeviceKind.Touch);
            tester.Pump(GestureConstants.LongPressTimeout);
            drag.MoveBy(new Offset(0.0, 20.0));
            tester.Pump();
            Assert.Equal(new Offset(0.0, 100.0), tester.GetTopLeft(Find.Text("1")));
            drag.Up();
            tester.PumpAndSettle();
        }

        TestFor();
        TestFor(prototypeItem: new SizedBox(height: 100.0, width: 100.0, child: new Text("prototype")));
        TestFor(itemExtent: 100.0);
    }

    [Fact(DisplayName = "The item being dragged will not be affected by layout constraints.")]
    public void TheItemBeingDraggedWillNotBeAffectedByLayoutConstraints()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<int, BoxConstraints> itemLayoutConstraints = new Dictionary<int, BoxConstraints>();
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            slivers:
            [
                new SliverReorderableList(
                    itemBuilder: (context, index) => new LayoutBuilder(
                        key: new ValueKey<int>(index),
                        builder: (context, constraints) =>
                        {
                            itemLayoutConstraints[index] = constraints;
                            return new SizedBox(
                                height: 100.0,
                                child: new ReorderableDragStartListener(index: index, child: new Text($"{index}")));
                        }),
                    itemCount: 5,
                    onReorderItem: (_, _) => { }),
            ])));
        var preDragLayoutConstraints = new Dictionary<int, BoxConstraints>(itemLayoutConstraints);
        itemLayoutConstraints.Clear();
        TestGesture drag = tester.StartGesture(tester.GetCenter(Find.Text("0")), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout);
        drag.MoveBy(new Offset(0.0, 20.0));
        tester.Pump();
        Assert.Equal(preDragLayoutConstraints, itemLayoutConstraints);
        drag.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "DragBoundary defines the boundary for ReorderableList.")]
    public void DragBoundaryDefinesTheBoundaryForReorderableList()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new Container(
                margin: EdgeInsets.Only(top: 100.0),
                height: 300.0,
                child: new DragBoundary(child: new CustomScrollView(
                    slivers:
                    [
                        new SliverReorderableList(
                            itemBuilder: (context, index) => new ReorderableDragStartListener(
                                key: new ValueKey<int>(index),
                                index: index,
                                child: new Text($"{index}")),
                            itemCount: 5,
                            onReorderItem: (_, _) => { }),
                    ]))))));
        TestGesture drag = tester.StartGesture(tester.GetCenter(Find.Text("0")), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout);
        drag.MoveBy(new Offset(0.0, -400.0));
        tester.PumpAndSettle();
        Assert.Equal(new Offset(0.0, 100.0), tester.GetTopLeft(Find.Text("0")));
        drag.Up();
        tester.PumpAndSettle();

        drag = tester.StartGesture(tester.GetCenter(Find.Text("0")), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout);
        drag.MoveBy(new Offset(0.0, 800.0));
        tester.PumpAndSettle();
        Assert.Equal(new Offset(0.0, 400.0), tester.GetBottomLeft(Find.Text("0")));
        drag.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "ReorderableList does not crash at zero area")]
    public void ReorderableListDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: SizedBox.Shrink(child: new ReorderableList(
            itemBuilder: (_, _) => new Text("X", key: new ValueKey<string>("x")),
            itemCount: 3,
            onReorderItem: (_, _) => { })))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<ReorderableList>()));
    }

    [Fact(DisplayName = "ReorderableDragStartListener does not crash at zero area")]
    public void ReorderableDragStartListenerDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(
            home: new Center(child: SizedBox.Shrink(child: new ReorderableDragStartListener(
            index: 1,
            child: new Text("X"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<ReorderableDragStartListener>()));
    }

    [Fact(DisplayName = "ReorderableDelayedDragStartListener does not crash at zero area")]
    public void ReorderableDelayedDragStartListenerDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(
            home: new Center(child: SizedBox.Shrink(child: new ReorderableDelayedDragStartListener(
            index: 1,
            child: new Text("X"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<ReorderableDelayedDragStartListener>()));
    }

    private sealed class TestList : StatelessWidget
    {
        public List<int> Items { get; }

        public Color? TextColor { get; }

        public Color? IconColor { get; }

        public ReorderItemProxyDecorator? ProxyDecorator { get; }

        public bool Reverse { get; }

        public Action<int>? OnReorderStart { get; }

        public Action<int>? OnReorderEnd { get; }

        public double? AutoScrollerVelocityScalar { get; }

        public TestList(
            List<int> items,
            Key? key = null,
            Color? textColor = null,
            Color? iconColor = null,
            ReorderItemProxyDecorator? proxyDecorator = null,
            bool reverse = false,
            Action<int>? onReorderStart = null,
            Action<int>? onReorderEnd = null,
            double? autoScrollerVelocityScalar = null) : base(key: key)
        {
            TextColor = textColor;
            IconColor = iconColor;
            ProxyDecorator = proxyDecorator;
            Items = items;
            Reverse = reverse;
            OnReorderStart = onReorderStart;
            OnReorderEnd = onReorderEnd;
            AutoScrollerVelocityScalar = autoScrollerVelocityScalar;
        }

        public override Widget Build(BuildContext context)
        {
            return new TestWidgetsApp(home: new DefaultTextStyle(
                style: new TextStyle(Color: TextColor),
                child: new IconTheme(
                    data: new IconThemeData(Color: IconColor),
                    child: new StatefulBuilder(builder: (outerContext, setState) =>
                    {
                        List<int> items = this.Items;
                        return new CustomScrollView(
                            reverse: Reverse,
                            slivers:
                            [
                                new SliverReorderableList(
                                    itemBuilder: (context, index) => new Container(
                                        key: new ValueKey<int>(items[index]),
                                        height: 100.0,
                                        color: items[index] % 2 != 0 ? KRedColor : KGreenColor,
                                        child: new ReorderableDragStartListener(
                                            index: index,
                                            child: new Row(
                                                crossAxisAlignment: CrossAxisAlignment.Start,
                                                children:
                                                [
                                                    new Text($"item {items[index]}"),
                                                    new Icon(KDragHandleIconData),
                                                ]))),
                                    itemCount: items.Count,
                                    onReorderItem: (fromIndex, toIndex) => setState(() => items.Insert(
                                        toIndex,
                                        items.TakeAt(fromIndex))),
                                    proxyDecorator: ProxyDecorator,
                                    onReorderStart: OnReorderStart,
                                    onReorderEnd: OnReorderEnd,
                                    autoScrollerVelocityScalar: AutoScrollerVelocityScalar),
                            ]);
                    }))));
        }
    }
}
