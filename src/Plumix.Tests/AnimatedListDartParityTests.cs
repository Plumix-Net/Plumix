using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/animated_list_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AnimatedListDartParityTests
{
    [Fact(DisplayName = "SliverAnimatedList.builder respects findChildIndexCallback")]
    public void SliverAnimatedListBuilderRespectsFindChildIndexCallback()
    {
        using var tester = new FrameworkDartTester();
        bool finderCalled = false;
        int itemCount = 7;
        StateSetter stateSetter = null!;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new StatefulBuilder(builder: (context, setState) =>
            {
                stateSetter = setState;
                return new CustomScrollView(
                    slivers:
                    [
                        new SliverAnimatedList(
                            initialItemCount: itemCount,
                            itemBuilder: (context, index, animation) => new Container(
                                key: new ValueKey<string>($"{index}"),
                                height: 2000.0),
                            findChildIndexCallback: key =>
                            {
                                finderCalled = true;
                                return null;
                            }),
                    ]);
            })));
        Assert.False(finderCalled);

        // Trigger update.
        stateSetter(() => itemCount = 77);
        tester.Pump();

        Assert.True(finderCalled);
    }

    [Fact(DisplayName = "AnimatedList")]
    public void AnimatedListWorks()
    {
        using var tester = new FrameworkDartTester();
        Widget Builder(BuildContext context, int index, Animation<double> animation)
        {
            return new SizedBox(height: 100.0, child: new Center(child: new Text($"item {index}")));
        }

        var listKey = new LabeledGlobalKey<AnimatedListState>(null);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedList(key: listKey, initialItemCount: 2, itemBuilder: Builder)));

        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is SliverAnimatedList { InitialItemCount: 2 } list && list.ItemBuilder == Builder));

        listKey.CurrentState!.InsertItem(0);
        tester.Pump();
        Finds.OneWidget(Find.Text("item 2"));

        listKey.CurrentState!.RemoveItem(
            2,
            (context, animation) => new SizedBox(height: 100.0, child: new Center(child: new Text("removing item"))),
            duration: TimeSpan.FromMilliseconds(100));

        tester.Pump();
        Finds.OneWidget(Find.Text("removing item"));
        Finds.Nothing(Find.Text("item 2"));

        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("removing item"));

        // Test for insertAllItems
        listKey.CurrentState!.InsertAllItems(0, 2);
        tester.Pump();
        Finds.OneWidget(Find.Text("item 2"));
        Finds.OneWidget(Find.Text("item 3"));

        // Test for removeAllItems
        listKey.CurrentState!.RemoveAllItems(
            (context, animation) => new SizedBox(height: 100.0, child: new Center(child: new Text("removing item"))),
            duration: TimeSpan.FromMilliseconds(100));

        tester.Pump();
        Finds.Widgets(Find.Text("removing item"));
        Finds.Nothing(Find.Text("item 0"));
        Finds.Nothing(Find.Text("item 1"));
        Finds.Nothing(Find.Text("item 2"));
        Finds.Nothing(Find.Text("item 3"));

        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("removing item"));
    }

    [Fact(DisplayName = "AnimatedList should safely execute removeAllItems during long removal of one item")]
    public void AnimatedListShouldSafelyExecuteRemoveAllItemsDuringLongRemovalOfOneItem()
    {
        using var tester = new FrameworkDartTester();
        Widget Builder(BuildContext context, int index, Animation<double> animation)
        {
            return new SizedBox(height: 100.0, child: new Center(child: new Text($"item {index}")));
        }

        var listKey = new LabeledGlobalKey<AnimatedListState>(null);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedList(key: listKey, initialItemCount: 2, itemBuilder: Builder)));

        // Check that one AnimatedList with 2 items (item 0, item 1).
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is SliverAnimatedList { InitialItemCount: 2 } list && list.ItemBuilder == Builder));
        Finds.NWidgets(Find.ByType<Text>(), 2);
        Finds.OneWidget(Find.Text("item 0"));
        Finds.OneWidget(Find.Text("item 1"));

        // Insert 1 item and check state (item 0, item 1, item 2).
        listKey.CurrentState!.InsertItem(0, duration: TimeSpan.FromMilliseconds(200));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Finds.NWidgets(Find.ByType<Text>(), 3);
        Finds.OneWidget(Find.Text("item 0"));
        Finds.OneWidget(Find.Text("item 1"));
        Finds.OneWidget(Find.Text("item 2"));

        // Removing item 2 and check state (item 0, item 1, removing item 2).
        listKey.CurrentState!.RemoveItem(
            2,
            (context, animation) => new SizedBox(height: 100.0, child: new Center(child: new Text("removing item 2"))),
            duration: TimeSpan.FromMilliseconds(200));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Finds.NWidgets(Find.ByType<Text>(), 3);
        Finds.OneWidget(Find.Text("item 0"));
        Finds.OneWidget(Find.Text("item 1"));
        Finds.OneWidget(Find.Text("removing item 2"));
        Finds.Nothing(Find.Text("item 2"));

        // Call removeAllItems and check state (removing all items, removing all items, removing item 2).
        listKey.CurrentState!.RemoveAllItems(
            (context, animation) => new SizedBox(
                height: 100.0,
                child: new Center(child: new Text("removing all items"))),
            duration: TimeSpan.FromMilliseconds(100));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Finds.NWidgets(Find.ByType<Text>(), 3);
        Finds.NWidgets(Find.Text("removing all items"), 2);
        Finds.Widgets(Find.Text("removing item 2"));
        Finds.Nothing(Find.Text("item 0"));
        Finds.Nothing(Find.Text("item 1"));
        Finds.Nothing(Find.Text("item 2"));

        // After animation is done completed, list should be empty.
        tester.PumpAndSettle();
        Finds.Nothing(Find.ByType<Text>());
        Finds.Nothing(Find.Text("removing one item"));
        Finds.Nothing(Find.Text("removing all items"));
    }

    [Fact(DisplayName = "SliverAnimatedList initialItemCount")]
    public void InitialItemCount()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<int, Animation<double>> animations = new Dictionary<int, Animation<double>>();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverAnimatedList(
                        initialItemCount: 2,
                        itemBuilder: (context, index, animation) =>
                        {
                            animations[index] = animation;
                            return new SizedBox(height: 100.0, child: new Center(child: new Text($"item {index}")));
                        }),
                ])));

        Finds.OneWidget(Find.Text("item 0"));
        Finds.OneWidget(Find.Text("item 1"));
        Assert.True(animations.ContainsKey(0));
        Assert.True(animations.ContainsKey(1));
        Assert.Equal(1.0, animations[0]!.Value);
        Assert.Equal(1.0, animations[1]!.Value);
    }

    [Fact(DisplayName = "SliverAnimatedList insert")]
    public void Insert()
    {
        using var tester = new FrameworkDartTester();
        var listKey = new LabeledGlobalKey<SliverAnimatedListState>(null);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverAnimatedList(
                        key: listKey,
                        itemBuilder: (context, index, animation) => new SizeTransition(
                            key: new ValueKey<int>(index),
                            sizeFactor: animation,
                            child: new SizedBox(height: 100.0, child: new Center(child: new Text($"item {index}"))))),
                ])));

        double ItemHeight(int index) =>
            tester.GetSize(Find.ByKey(new ValueKey<int>(index), skipOffstage: false)).Height;
        double ItemTop(int index) => tester.GetTopLeft(Find.ByKey(new ValueKey<int>(index), skipOffstage: false)).Dy;
        double ItemBottom(int index) => tester.GetBottomLeft(Find.ByKey(
            new ValueKey<int>(index),
            skipOffstage: false)).Dy;

        listKey.CurrentState!.InsertItem(0, duration: TimeSpan.FromMilliseconds(100));
        tester.Pump();

        // Newly inserted item 0's height should animate from 0 to 100
        Assert.Equal(0.0, ItemHeight(0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(50.0, ItemHeight(0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(100.0, ItemHeight(0));

        // The list now contains one fully expanded item at the top:
        Finds.OneWidget(Find.Text("item 0"));
        Assert.Equal(0.0, ItemTop(0));
        Assert.Equal(100.0, ItemBottom(0));

        listKey.CurrentState!.InsertItem(0, duration: TimeSpan.FromMilliseconds(100));
        listKey.CurrentState!.InsertItem(0, duration: TimeSpan.FromMilliseconds(100));
        tester.Pump();

        // The height of the newly inserted items at index 0 and 1 should animate
        // from 0 to 100.
        // The height of the original item, now at index 2, should remain 100.
        Assert.Equal(0.0, ItemHeight(0));
        Assert.Equal(0.0, ItemHeight(1));
        Assert.Equal(100.0, ItemHeight(2));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(50.0, ItemHeight(0));
        Assert.Equal(50.0, ItemHeight(1));
        Assert.Equal(100.0, ItemHeight(2));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(100.0, ItemHeight(0));
        Assert.Equal(100.0, ItemHeight(1));
        Assert.Equal(100.0, ItemHeight(2));

        // The newly inserted "item 1" and "item 2" appear above "item 0"
        Finds.OneWidget(Find.Text("item 0"));
        Finds.OneWidget(Find.Text("item 1"));
        Finds.OneWidget(Find.Text("item 2"));
        Assert.Equal(0.0, ItemTop(0));
        Assert.Equal(100.0, ItemBottom(0));
        Assert.Equal(100.0, ItemTop(1));
        Assert.Equal(200.0, ItemBottom(1));
        Assert.Equal(200.0, ItemTop(2));
        Assert.Equal(300.0, ItemBottom(2));
    }

    [Fact(DisplayName = "SliverAnimatedList insertAll")]
    public void InsertAll()
    {
        using var tester = new FrameworkDartTester();
        var listKey = new LabeledGlobalKey<SliverAnimatedListState>(null);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverAnimatedList(
                        key: listKey,
                        itemBuilder: (context, index, animation) => new SizeTransition(
                            key: new ValueKey<int>(index),
                            sizeFactor: animation,
                            child: new SizedBox(height: 100.0, child: new Center(child: new Text($"item {index}"))))),
                ])));

        double ItemHeight(int index) =>
            tester.GetSize(Find.ByKey(new ValueKey<int>(index), skipOffstage: false)).Height;
        double ItemTop(int index) => tester.GetTopLeft(Find.ByKey(new ValueKey<int>(index), skipOffstage: false)).Dy;
        double ItemBottom(int index) => tester.GetBottomLeft(Find.ByKey(
            new ValueKey<int>(index),
            skipOffstage: false)).Dy;

        listKey.CurrentState!.InsertAllItems(0, 2, duration: TimeSpan.FromMilliseconds(100));
        tester.Pump();

        // Newly inserted item 0 & 1's height should animate from 0 to 100
        Assert.Equal(0.0, ItemHeight(0));
        Assert.Equal(0.0, ItemHeight(1));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(50.0, ItemHeight(0));
        Assert.Equal(50.0, ItemHeight(1));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(100.0, ItemHeight(0));
        Assert.Equal(100.0, ItemHeight(1));

        // The list now contains two fully expanded items at the top:
        Finds.OneWidget(Find.Text("item 0"));
        Finds.OneWidget(Find.Text("item 1"));
        Assert.Equal(0.0, ItemTop(0));
        Assert.Equal(100.0, ItemBottom(0));
        Assert.Equal(100.0, ItemTop(1));
        Assert.Equal(200.0, ItemBottom(1));
    }

    [Fact(DisplayName = "SliverAnimatedList remove")]
    public void Remove()
    {
        using var tester = new FrameworkDartTester();
        var listKey = new LabeledGlobalKey<SliverAnimatedListState>(null);
        List<int> items = [0, 1, 2];

        Widget BuildItem(BuildContext context, int item, Animation<double> animation)
        {
            return new SizeTransition(
                key: new ValueKey<int>(item),
                sizeFactor: animation,
                child: new SizedBox(
                    height: 100.0,
                    child: new Center(child: new Text($"item {item}", textDirection: TextDirection.Ltr))));
        }

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverAnimatedList(
                        key: listKey,
                        initialItemCount: 3,
                        itemBuilder: (context, index, animation) => BuildItem(context, items[index], animation)),
                ])));

        double ItemTop(int index) => tester.GetTopLeft(Find.ByKey(new ValueKey<int>(index))).Dy;
        double ItemBottom(int index) => tester.GetBottomLeft(Find.ByKey(new ValueKey<int>(index))).Dy;

        Finds.OneWidget(Find.Text("item 0"));
        Finds.OneWidget(Find.Text("item 1"));
        Finds.OneWidget(Find.Text("item 2"));

        items.RemoveAt(0);
        listKey.CurrentState!.RemoveItem(
            0,
            (context, animation) => BuildItem(context, 0, animation),
            duration: TimeSpan.FromMilliseconds(100));

        // Items 0, 1, 2 at 0, 100, 200. All heights 100.
        Assert.Equal(0.0, ItemTop(0));
        Assert.Equal(100.0, ItemBottom(0));
        Assert.Equal(100.0, ItemTop(1));
        Assert.Equal(200.0, ItemBottom(1));
        Assert.Equal(200.0, ItemTop(2));
        Assert.Equal(300.0, ItemBottom(2));

        // Newly removed item 0's height should animate from 100 to 0 over 100ms
        // Items 0, 1, 2 at 0, 50, 150. Item 0's height is 50.
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(0.0, ItemTop(0));
        Assert.Equal(50.0, ItemBottom(0));
        Assert.Equal(50.0, ItemTop(1));
        Assert.Equal(150.0, ItemBottom(1));
        Assert.Equal(150.0, ItemTop(2));
        Assert.Equal(250.0, ItemBottom(2));

        // Items 1, 2 at 0, 100.
        tester.PumpAndSettle();
        Assert.Equal(0.0, ItemTop(1));
        Assert.Equal(100.0, ItemBottom(1));
        Assert.Equal(100.0, ItemTop(2));
        Assert.Equal(200.0, ItemBottom(2));
    }

    [Fact(DisplayName = "SliverAnimatedList removeAll")]
    public void RemoveAll()
    {
        using var tester = new FrameworkDartTester();
        var listKey = new LabeledGlobalKey<SliverAnimatedListState>(null);
        List<int> items = [0, 1, 2];

        Widget BuildItem(BuildContext context, int item, Animation<double> animation)
        {
            return new SizeTransition(
                key: new ValueKey<int>(item),
                sizeFactor: animation,
                child: new SizedBox(
                    height: 100.0,
                    child: new Center(child: new Text($"item {item}", textDirection: TextDirection.Ltr))));
        }

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverAnimatedList(
                        key: listKey,
                        initialItemCount: 3,
                        itemBuilder: (context, index, animation) => BuildItem(context, items[index], animation)),
                ])));

        Finds.OneWidget(Find.Text("item 0"));
        Finds.OneWidget(Find.Text("item 1"));
        Finds.OneWidget(Find.Text("item 2"));

        items.Clear();
        listKey.CurrentState!.RemoveAllItems(
            (context, animation) => BuildItem(context, 0, animation),
            duration: TimeSpan.FromMilliseconds(100));

        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("item 0"));
        Finds.Nothing(Find.Text("item 1"));
        Finds.Nothing(Find.Text("item 2"));
    }

    [Fact(DisplayName = "SliverAnimatedList works in combination with other slivers")]
    public void WorksInCombinationWithOtherSlivers()
    {
        using var tester = new FrameworkDartTester();
        var listKey = new LabeledGlobalKey<SliverAnimatedListState>(null);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverList(new SliverChildListDelegate(
                    [
                        new SizedBox(height: 100.0),
                        new SizedBox(height: 100.0),
                    ])),
                    new SliverAnimatedList(
                        key: listKey,
                        initialItemCount: 3,
                        itemBuilder: (context, index, animation) => new SizedBox(
                            height: 100.0,
                            child: new Text($"item {index}"))),
                ])));

        Assert.Equal(200.0, tester.GetTopLeft(Find.Text("item 0")).Dy);
        Assert.Equal(300.0, tester.GetTopLeft(Find.Text("item 1")).Dy);

        listKey.CurrentState!.InsertItem(3);
        tester.PumpAndSettle();
        Assert.Equal(500.0, tester.GetTopLeft(Find.Text("item 3")).Dy);

        listKey.CurrentState!.RemoveItem(
            0,
            (context, animation) => new SizeTransition(
                sizeFactor: animation,
                key: new ObjectKey("removing"),
                child: new SizedBox(height: 100.0, child: new Text("removing"))),
            duration: TimeSpan.FromSeconds(1));

        tester.Pump();
        Finds.Nothing(Find.Text("item 3"));

        tester.Pump(TimeSpan.FromMilliseconds(500));
        Assert.Equal(50.0, tester.GetSize(Find.ByKey(new ObjectKey("removing"))).Height);
        Assert.Equal(250.0, tester.GetTopLeft(Find.Text("item 0")).Dy);

        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("removing"));
        Assert.Equal(200.0, tester.GetTopLeft(Find.Text("item 0")).Dy);
    }

    [Fact(DisplayName =
        "SliverAnimatedList passes correctly derived index of findChildIndexCallback to the inner "
        + "SliverChildBuilderDelegate")]
    public void PassesCorrectlyDerivedIndexOfFindChildIndexCallbackToTheInnerSliverChildBuilderD()
    {
        using var tester = new FrameworkDartTester();
        List<int> items = [0, 1, 2, 3];
        var listKey = new LabeledGlobalKey<SliverAnimatedListState>(null);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverAnimatedList(
                        key: listKey,
                        initialItemCount: items.Count,
                        itemBuilder: (context, index, animation) => new StatefulListItem(
                            key: new ValueKey<int>(items[index]),
                            index: index),
                        findChildIndexCallback: key =>
                        {
                            int index = items.IndexOf(((ValueKey<int>)key).Value);
                            return index == -1 ? null : index;
                        }),
                ])));

        // get all list entries in order
        List<Text> listEntries = Find.ByType<Text>().Evaluate().Select(e => (Text)e.Widget).ToList();

        // check that the list is rendered in the correct order
        Assert.Equal("item 0", listEntries[0].Data);
        Assert.Equal("item 1", listEntries[1].Data);
        Assert.Equal("item 2", listEntries[2].Data);
        Assert.Equal("item 3", listEntries[3].Data);

        // delete one item
        listKey.CurrentState?.RemoveItem(0, (context, animation) => new Container());

        // delete from list
        items.RemoveAt(0);

        // reorder list
        items.Insert(0, items.RemoveLast());

        // render with new list order
        tester.PumpAndSettle();

        // get all list entries in order
        List<Text> reorderedListEntries = Find.ByType<Text>().Evaluate().Select(e => (Text)e.Widget).ToList();

        // check that the stateful items of the list are rendered in the order provided by findChildIndexCallback
        Assert.Equal("item 3", reorderedListEntries[0].Data);
        Assert.Equal("item 1", reorderedListEntries[1].Data);
        Assert.Equal("item 2", reorderedListEntries[2].Data);
    }

    [DebugOnlyFact(DisplayName =
        "AnimatedList.of() and maybeOf called with a context that does not contain AnimatedList")]
    public void AnimatedListOfAndMaybeOfCalledWithAContextThatDoesNotContainAnimatedList()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new Container(key: key));
        FlutterError error = null!;
        Assert.Null(AnimatedList.MaybeOf(key.CurrentContext!));
        try
        {
            AnimatedList.Of(key.CurrentContext!);
        }
        catch (FlutterError e)
        {
            error = e;
        }
        Assert.Equal(4, error.Diagnostics.Count);
        Assert.Equal(DiagnosticLevel.Hint, error.Diagnostics[2].Level);
        Assert.Equal(
            "This can happen when the context provided is from the same\n"
                + "StatefulWidget that built the AnimatedList. Please see the\n"
                + "AnimatedList documentation for examples of how to refer to an\n"
                + "AnimatedListState object:\n"
                + "  https://api.flutter.dev/flutter/widgets/AnimatedListState-class.html\n",
            FrameworkDartTester.IgnoringHashCodes(error.Diagnostics[2].ToStringDeep()));
        Assert.IsAssignableFrom<DiagnosticsProperty<Element>>(error.Diagnostics[3]);
        Assert.Equal(
            "FlutterError\n"
                + "   AnimatedList.of() called with a context that does not contain an\n"
                + "   AnimatedList.\n"
                + "   No AnimatedList ancestor could be found starting from the context\n"
                + "   that was passed to AnimatedList.of().\n"
                + "   This can happen when the context provided is from the same\n"
                + "   StatefulWidget that built the AnimatedList. Please see the\n"
                + "   AnimatedList documentation for examples of how to refer to an\n"
                + "   AnimatedListState object:\n"
                + "     https://api.flutter.dev/flutter/widgets/AnimatedListState-class.html\n"
                + "   The context used was:\n"
                + "     Container-[GlobalKey#00000]\n",
            FrameworkDartTester.IgnoringHashCodes(error.ToStringDeep()));
    }

    [Fact(DisplayName = "AnimatedList.clipBehavior is forwarded to its inner CustomScrollView")]
    public void AnimatedListClipBehaviorIsForwardedToItsInnerCustomScrollView()
    {
        using var tester = new FrameworkDartTester();
        Clip clipBehavior = Clip.None;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedList(
                initialItemCount: 2,
                clipBehavior: clipBehavior,
                itemBuilder: (context, index, _) => new SizedBox(
                    height: 100.0,
                    child: new Center(child: new Text($"item {index}"))))));

        Assert.Equal(clipBehavior, tester.Widget<CustomScrollView>(Find.ByType<CustomScrollView>()).ClipBehavior);
    }

    [Fact(DisplayName = "AnimatedList.shrinkwrap is forwarded to its inner CustomScrollView")]
    public void AnimatedListShrinkwrapIsForwardedToItsInnerCustomScrollView()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/115040
        var controller = new ScrollController();

        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedList(
                controller: controller,
                initialItemCount: 2,
                shrinkWrap: true,
                itemBuilder: (context, index, _) => new SizedBox(
                    height: 100.0,
                    child: new Center(child: new Text($"Item {index}"))))));

        Assert.True(tester.Widget<CustomScrollView>(Find.ByType<CustomScrollView>()).ShrinkWrap);
    }

    [Fact(DisplayName = "AnimatedList.scrollCacheExtent is forwarded to its inner CustomScrollView")]
    public void AnimatedListScrollCacheExtentIsForwardedToItsInnerCustomScrollView()
    {
        using var tester = new FrameworkDartTester();
        var scrollCacheExtent = ScrollCacheExtent.Viewport(2.0);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedList(
                initialItemCount: 2,
                scrollCacheExtent: scrollCacheExtent,
                itemBuilder: (context, index, _) => new SizedBox(
                    height: 100.0,
                    child: new Center(child: new Text($"item {index}"))))));

        Assert.Equal(
            scrollCacheExtent,
            tester.Widget<CustomScrollView>(Find.ByType<CustomScrollView>()).ScrollCacheExtent);
    }

    [Fact(DisplayName = "AnimatedList.scrollCacheExtent defaults to null")]
    public void AnimatedListScrollCacheExtentDefaultsToNull()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedList(
                initialItemCount: 2,
                itemBuilder: (context, index, _) => new SizedBox(
                    height: 100.0,
                    child: new Center(child: new Text($"item {index}"))))));

        Assert.Null(tester.Widget<CustomScrollView>(Find.ByType<CustomScrollView>()).ScrollCacheExtent);
    }

    [Fact(DisplayName = "AnimatedList applies MediaQuery padding")]
    public void AnimatedListAppliesMediaQueryPadding()
    {
        using var tester = new FrameworkDartTester();
        var padding = EdgeInsets.All(30.0);
        EdgeInsets? innerMediaQueryPadding = null;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(Padding: EdgeInsets.All(30.0)),
                child: new AnimatedList(
                    initialItemCount: 3,
                    itemBuilder: (context, index, animation) =>
                    {
                        innerMediaQueryPadding = MediaQuery.PaddingOf(context);
                        return new Placeholder();
                    }))));
        Offset topLeft = tester.GetTopLeft(Find.ByType<Placeholder>().First);
        // Automatically apply the top padding into sliver.
        Assert.Equal(new Offset(0.0, padding.Top), topLeft);

        // Scroll to the bottom.
        tester.Drag(Find.ByType<AnimatedList>(), new Offset(0.0, -1000.0));
        tester.PumpAndSettle();

        Offset bottomLeft = tester.GetBottomLeft(Find.ByType<Placeholder>().Last);
        // Automatically apply the bottom padding into sliver.
        Assert.Equal(new Offset(0.0, 600.0 - padding.Bottom), bottomLeft);

        // Verify that the left/right padding is not applied.
        Assert.Equal(EdgeInsets.Symmetric(horizontal: 30.0), innerMediaQueryPadding);
    }

    [DebugOnlyFact(DisplayName = "AnimatedList.separated")]
    public void AnimatedListSeparated()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = new Size(600.0, 1800.0);
        tester.View.DevicePixelRatio = 1.0;
        tester.AddTearDown(tester.View.Reset);

        Widget Builder(BuildContext context, int index, Animation<double> animation)
        {
            return new SizedBox(height: 100.0, child: new Center(child: new Text($"item {index}")));
        }

        Widget SeparatorBuilder(BuildContext context, int index, Animation<double> animation)
        {
            return new SizedBox(height: 100.0, child: new Center(child: new Text($"separator after item {index}")));
        }

        Widget ItemRemovalBuilder(BuildContext context, int? index, Animation<double> animation)
        {
            string text = index != null ? $"removing item {index}" : "removing item";
            return new SizedBox(height: 100.0, child: new Center(child: new Text(text)));
        }

        // Helper function to wrap itemRemovalBuilder with index
        // to allow testing removal of an item at the expected index.
        // Null index is necessary for removeAllItems.
        AnimatedRemovedItemBuilder ItemRemovalBuilderWrapper(int? index = null)
        {
            return (BuildContext context, Animation<double> animation) => ItemRemovalBuilder(
                context,
                index,
                animation);
        }

        Widget SeparatorRemovalBuilder(BuildContext context, int index, Animation<double> animation)
        {
            return new SizedBox(
                height: 100.0,
                child: new Center(child: new Text($"removing separator after item {index}")));
        }

        List<Text> GetItemsSeparatorsTexts(FrameworkDartTester tester)
        {
            Finder itemsSeparators = Find.Descendant(
                of: Find.ByType<SliverAnimatedList>(),
                matching: Find.ByType<Text>());
            return itemsSeparators.AllCandidates(tester).Select(e => e.Widget).OfType<Text>().ToList();
        }

        var listKey = new LabeledGlobalKey<AnimatedListState>(null);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: AnimatedList.Separated(
                key: listKey,
                initialItemCount: 2,
                itemBuilder: Builder,
                separatorBuilder: SeparatorBuilder,
                removedSeparatorBuilder: SeparatorRemovalBuilder)));

        Finder sliverAnimatedList = Find.ByType<SliverAnimatedList>();
        Finds.OneWidget(sliverAnimatedList);
        Assert.Equal(3, ((SliverAnimatedList)sliverAnimatedList.Evaluate().First().Widget).InitialItemCount);
        // 2 items + 1 separator
        List<Text> itemsSeparatorsTexts = null!;

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(3, itemsSeparatorsTexts.Count);
        Assert.Equal("item 0", itemsSeparatorsTexts[0].Data);
        Assert.Equal("separator after item 0", itemsSeparatorsTexts[1].Data);
        Assert.Equal("item 1", itemsSeparatorsTexts[2].Data);

        tester.PumpAndSettle();

        // Begin testing
        // insertItem - Insert at beginning of list
        listKey.CurrentState!.InsertItem(0);
        tester.Pump();

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(5, itemsSeparatorsTexts.Count);
        Assert.Equal("item 0", itemsSeparatorsTexts[0].Data);
        Assert.Equal("separator after item 0", itemsSeparatorsTexts[1].Data);
        Assert.Equal("item 1", itemsSeparatorsTexts[2].Data);
        Assert.Equal("separator after item 1", itemsSeparatorsTexts[3].Data);
        Assert.Equal("item 2", itemsSeparatorsTexts[4].Data);

        tester.PumpAndSettle();

        // insertItem - Insert at end of list
        listKey.CurrentState!.InsertItem(3);
        tester.Pump();

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(7, itemsSeparatorsTexts.Count);
        Assert.Equal("item 0", itemsSeparatorsTexts[0].Data);
        Assert.Equal("separator after item 0", itemsSeparatorsTexts[1].Data);
        Assert.Equal("item 1", itemsSeparatorsTexts[2].Data);
        Assert.Equal("separator after item 1", itemsSeparatorsTexts[3].Data);
        Assert.Equal("item 2", itemsSeparatorsTexts[4].Data);
        Assert.Equal("separator after item 2", itemsSeparatorsTexts[5].Data);
        Assert.Equal("item 3", itemsSeparatorsTexts[6].Data);

        tester.PumpAndSettle();

        // insertItem - Insert in middle of list
        listKey.CurrentState!.InsertItem(2);
        tester.Pump();

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(9, itemsSeparatorsTexts.Count);
        Assert.Equal("item 0", itemsSeparatorsTexts[0].Data);
        Assert.Equal("separator after item 0", itemsSeparatorsTexts[1].Data);
        Assert.Equal("item 1", itemsSeparatorsTexts[2].Data);
        Assert.Equal("separator after item 1", itemsSeparatorsTexts[3].Data);
        Assert.Equal("item 2", itemsSeparatorsTexts[4].Data);
        Assert.Equal("separator after item 2", itemsSeparatorsTexts[5].Data);
        Assert.Equal("item 3", itemsSeparatorsTexts[6].Data);
        Assert.Equal("separator after item 3", itemsSeparatorsTexts[7].Data);
        Assert.Equal("item 4", itemsSeparatorsTexts[8].Data);

        tester.PumpAndSettle();

        // insertItem - Insert at negative index
        Assert.ThrowsAny<AssertionError>(() => listKey.CurrentState!.InsertItem(-1));

        // insertItem - Insert at index greater than itemCount
        Assert.ThrowsAny<AssertionError>(() => listKey.CurrentState!.InsertItem(42));

        // removeItem - Remove at beginning of list
        listKey.CurrentState!.RemoveItem(
            0,
            ItemRemovalBuilderWrapper(index: 0),
            duration: TimeSpan.FromMilliseconds(100));
        tester.Pump();

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(9, itemsSeparatorsTexts.Count);
        Assert.Equal("removing item 0", itemsSeparatorsTexts[0].Data);
        Assert.Equal("removing separator after item 0", itemsSeparatorsTexts[1].Data);
        Assert.Equal("item 0", itemsSeparatorsTexts[2].Data);
        Assert.Equal("separator after item 0", itemsSeparatorsTexts[3].Data);
        Assert.Equal("item 1", itemsSeparatorsTexts[4].Data);
        Assert.Equal("separator after item 1", itemsSeparatorsTexts[5].Data);
        Assert.Equal("item 2", itemsSeparatorsTexts[6].Data);
        Assert.Equal("separator after item 2", itemsSeparatorsTexts[7].Data);
        Assert.Equal("item 3", itemsSeparatorsTexts[8].Data);

        tester.PumpAndSettle();

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(7, itemsSeparatorsTexts.Count);
        Assert.Equal("item 0", itemsSeparatorsTexts[0].Data);
        Assert.Equal("separator after item 0", itemsSeparatorsTexts[1].Data);
        Assert.Equal("item 1", itemsSeparatorsTexts[2].Data);
        Assert.Equal("separator after item 1", itemsSeparatorsTexts[3].Data);
        Assert.Equal("item 2", itemsSeparatorsTexts[4].Data);
        Assert.Equal("separator after item 2", itemsSeparatorsTexts[5].Data);
        Assert.Equal("item 3", itemsSeparatorsTexts[6].Data);

        // removeItem - Remove at end of list
        listKey.CurrentState!.RemoveItem(
            3,
            ItemRemovalBuilderWrapper(index: 3),
            duration: TimeSpan.FromMilliseconds(100));

        tester.Pump();

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(7, itemsSeparatorsTexts.Count);
        Assert.Equal("item 0", itemsSeparatorsTexts[0].Data);
        Assert.Equal("separator after item 0", itemsSeparatorsTexts[1].Data);
        Assert.Equal("item 1", itemsSeparatorsTexts[2].Data);
        Assert.Equal("separator after item 1", itemsSeparatorsTexts[3].Data);
        Assert.Equal("item 2", itemsSeparatorsTexts[4].Data);
        Assert.Equal("removing separator after item 2", itemsSeparatorsTexts[5].Data);
        Assert.Equal("removing item 3", itemsSeparatorsTexts[6].Data);

        tester.PumpAndSettle();

        // removeItem - Remove in middle of list
        listKey.CurrentState!.RemoveItem(
            1,
            ItemRemovalBuilderWrapper(index: 1),
            duration: TimeSpan.FromMilliseconds(100));

        tester.Pump();

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(5, itemsSeparatorsTexts.Count);
        Assert.Equal("item 0", itemsSeparatorsTexts[0].Data);
        Assert.Equal("separator after item 0", itemsSeparatorsTexts[1].Data);
        Assert.Equal("removing item 1", itemsSeparatorsTexts[2].Data);
        Assert.Equal("removing separator after item 1", itemsSeparatorsTexts[3].Data);
        Assert.Equal("item 1", itemsSeparatorsTexts[4].Data);

        tester.PumpAndSettle();

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(3, itemsSeparatorsTexts.Count);
        Assert.Equal("item 0", itemsSeparatorsTexts[0].Data);
        Assert.Equal("separator after item 0", itemsSeparatorsTexts[1].Data);
        Assert.Equal("item 1", itemsSeparatorsTexts[2].Data);

        // removeItem - Remove at negative index
        Assert.ThrowsAny<AssertionError>(() => listKey.CurrentState!.RemoveItem(
            -1,
            ItemRemovalBuilderWrapper(index: -1),
            duration: TimeSpan.FromMilliseconds(100)));

        // removeItem - Remove at index greater than itemCount
        Assert.ThrowsAny<AssertionError>(() => listKey.CurrentState!.RemoveItem(
            42,
            ItemRemovalBuilderWrapper(index: 42),
            duration: TimeSpan.FromMilliseconds(100)));

        // insertAllItems - Insert no items
        listKey.CurrentState!.InsertAllItems(0, 0);
        tester.Pump();

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(3, itemsSeparatorsTexts.Count);
        Assert.Equal("item 0", itemsSeparatorsTexts[0].Data);
        Assert.Equal("separator after item 0", itemsSeparatorsTexts[1].Data);
        Assert.Equal("item 1", itemsSeparatorsTexts[2].Data);

        tester.PumpAndSettle();

        // insertAllItems - Insert negative number of items
        listKey.CurrentState!.InsertAllItems(0, -1);
        tester.Pump();

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(3, itemsSeparatorsTexts.Count);
        Assert.Equal("item 0", itemsSeparatorsTexts[0].Data);
        Assert.Equal("separator after item 0", itemsSeparatorsTexts[1].Data);
        Assert.Equal("item 1", itemsSeparatorsTexts[2].Data);

        tester.PumpAndSettle();

        // insertAllItems - Insert at beginning of list
        listKey.CurrentState!.InsertAllItems(0, 2);
        tester.Pump();

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(7, itemsSeparatorsTexts.Count);
        Assert.Equal("item 0", itemsSeparatorsTexts[0].Data);
        Assert.Equal("separator after item 0", itemsSeparatorsTexts[1].Data);
        Assert.Equal("item 1", itemsSeparatorsTexts[2].Data);
        Assert.Equal("separator after item 1", itemsSeparatorsTexts[3].Data);
        Assert.Equal("item 2", itemsSeparatorsTexts[4].Data);
        Assert.Equal("separator after item 2", itemsSeparatorsTexts[5].Data);
        Assert.Equal("item 3", itemsSeparatorsTexts[6].Data);

        tester.PumpAndSettle();

        // insertAllItems - Insert at end of list
        listKey.CurrentState!.InsertAllItems(4, 2);
        tester.Pump();

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(11, itemsSeparatorsTexts.Count);
        Assert.Equal("item 0", itemsSeparatorsTexts[0].Data);
        Assert.Equal("separator after item 0", itemsSeparatorsTexts[1].Data);
        Assert.Equal("item 1", itemsSeparatorsTexts[2].Data);
        Assert.Equal("separator after item 1", itemsSeparatorsTexts[3].Data);
        Assert.Equal("item 2", itemsSeparatorsTexts[4].Data);
        Assert.Equal("separator after item 2", itemsSeparatorsTexts[5].Data);
        Assert.Equal("item 3", itemsSeparatorsTexts[6].Data);
        Assert.Equal("separator after item 3", itemsSeparatorsTexts[7].Data);
        Assert.Equal("item 4", itemsSeparatorsTexts[8].Data);
        Assert.Equal("separator after item 4", itemsSeparatorsTexts[9].Data);
        Assert.Equal("item 5", itemsSeparatorsTexts[10].Data);

        tester.PumpAndSettle();

        // insertAllItems - Insert in middle of list
        listKey.CurrentState!.InsertAllItems(3, 2);
        tester.Pump();

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(15, itemsSeparatorsTexts.Count);
        Assert.Equal("item 0", itemsSeparatorsTexts[0].Data);
        Assert.Equal("separator after item 0", itemsSeparatorsTexts[1].Data);
        Assert.Equal("item 1", itemsSeparatorsTexts[2].Data);
        Assert.Equal("separator after item 1", itemsSeparatorsTexts[3].Data);
        Assert.Equal("item 2", itemsSeparatorsTexts[4].Data);
        Assert.Equal("separator after item 2", itemsSeparatorsTexts[5].Data);
        Assert.Equal("item 3", itemsSeparatorsTexts[6].Data);
        Assert.Equal("separator after item 3", itemsSeparatorsTexts[7].Data);
        Assert.Equal("item 4", itemsSeparatorsTexts[8].Data);
        Assert.Equal("separator after item 4", itemsSeparatorsTexts[9].Data);
        Assert.Equal("item 5", itemsSeparatorsTexts[10].Data);
        Assert.Equal("separator after item 5", itemsSeparatorsTexts[11].Data);
        Assert.Equal("item 6", itemsSeparatorsTexts[12].Data);
        Assert.Equal("separator after item 6", itemsSeparatorsTexts[13].Data);
        Assert.Equal("item 7", itemsSeparatorsTexts[14].Data);

        tester.PumpAndSettle();

        // insertAllItems - Insert at negative index
        Assert.ThrowsAny<AssertionError>(() => listKey.CurrentState!.InsertAllItems(-1, 2));

        // insertAllItems - Insert at index greater than itemCount
        Assert.ThrowsAny<AssertionError>(() => listKey.CurrentState!.InsertAllItems(42, 2));

        // removeAllItems - Remove all items from list with multiple items
        listKey.CurrentState!.RemoveAllItems(ItemRemovalBuilderWrapper(), duration: TimeSpan.FromMilliseconds(100));

        tester.Pump();

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(15, itemsSeparatorsTexts.Count);
        Assert.Equal("removing item", itemsSeparatorsTexts[0].Data);
        Assert.Equal("removing separator after item 0", itemsSeparatorsTexts[1].Data);
        Assert.Equal("removing item", itemsSeparatorsTexts[2].Data);
        Assert.Equal("removing separator after item 1", itemsSeparatorsTexts[3].Data);
        Assert.Equal("removing item", itemsSeparatorsTexts[4].Data);
        Assert.Equal("removing separator after item 2", itemsSeparatorsTexts[5].Data);
        Assert.Equal("removing item", itemsSeparatorsTexts[6].Data);
        Assert.Equal("removing separator after item 3", itemsSeparatorsTexts[7].Data);
        Assert.Equal("removing item", itemsSeparatorsTexts[8].Data);
        Assert.Equal("removing separator after item 4", itemsSeparatorsTexts[9].Data);
        Assert.Equal("removing item", itemsSeparatorsTexts[10].Data);
        Assert.Equal("removing separator after item 5", itemsSeparatorsTexts[11].Data);
        Assert.Equal("removing item", itemsSeparatorsTexts[12].Data);
        Assert.Equal("removing separator after item 6", itemsSeparatorsTexts[13].Data);
        Assert.Equal("removing item", itemsSeparatorsTexts[14].Data);

        tester.PumpAndSettle();

        // removeItem - Remove from empty list
        Assert.ThrowsAny<AssertionError>(() => listKey.CurrentState!.RemoveItem(
            0,
            ItemRemovalBuilderWrapper(index: 0),
            duration: TimeSpan.FromMilliseconds(100)));

        // removeItem - Remove item from list with single item
        // Prepare
        listKey.CurrentState!.InsertItem(0);

        tester.PumpAndSettle();

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(1, itemsSeparatorsTexts.Count);
        Assert.Equal("item 0", itemsSeparatorsTexts[0].Data);

        // Test
        listKey.CurrentState!.RemoveItem(
            0,
            ItemRemovalBuilderWrapper(index: 0),
            duration: TimeSpan.FromMilliseconds(100));

        tester.Pump();

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(1, itemsSeparatorsTexts.Count);
        Assert.Equal("removing item 0", itemsSeparatorsTexts[0].Data);

        tester.PumpAndSettle();

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(0, itemsSeparatorsTexts.Count);

        // removeAllItems - Remove all items from empty list
        listKey.CurrentState!.RemoveAllItems(ItemRemovalBuilderWrapper(), duration: TimeSpan.FromMilliseconds(100));

        tester.Pump();

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(0, itemsSeparatorsTexts.Count);

        tester.PumpAndSettle();

        // removeAllItems - Remove all items from list with single item
        // Prepare
        listKey.CurrentState!.InsertItem(0);
        tester.PumpAndSettle();

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(1, itemsSeparatorsTexts.Count);
        Assert.Equal("item 0", itemsSeparatorsTexts[0].Data);

        // Test
        listKey.CurrentState!.RemoveAllItems(ItemRemovalBuilderWrapper(), duration: TimeSpan.FromMilliseconds(100));

        tester.Pump();

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(1, itemsSeparatorsTexts.Count);
        Assert.Equal("removing item", itemsSeparatorsTexts[0].Data);

        tester.PumpAndSettle();

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(0, itemsSeparatorsTexts.Count);

        // insertAllItems - Insert into empty list
        listKey.CurrentState!.InsertAllItems(0, 2);
        tester.Pump();

        itemsSeparatorsTexts = GetItemsSeparatorsTexts(tester);

        Assert.Equal(3, itemsSeparatorsTexts.Count);
        Assert.Equal("item 0", itemsSeparatorsTexts[0].Data);
        Assert.Equal("separator after item 0", itemsSeparatorsTexts[1].Data);
        Assert.Equal("item 1", itemsSeparatorsTexts[2].Data);
    }

    [Fact(DisplayName = "AnimatedList.separated can remove the last item while another item is still animating out")]
    public void AnimatedListSeparatedCanRemoveTheLastItemWhileAnotherItemIsStillAnimatingOut()
    {
        using var tester = new FrameworkDartTester();
        Widget ItemBuilder(BuildContext context, int index, Animation<double> animation)
        {
            return new SizedBox(height: 100.0, child: new Center(child: new Text($"item {index}")));
        }

        Widget SeparatorBuilder(BuildContext context, int index, Animation<double> animation)
        {
            return new SizedBox(height: 10.0, child: new Center(child: new Text($"separator {index}")));
        }

        Widget RemovedSeparatorBuilder(BuildContext context, int index, Animation<double> animation)
        {
            return new SizedBox(height: 10.0, child: new Center(child: new Text($"removing separator {index}")));
        }

        AnimatedRemovedItemBuilder RemovedItemBuilder(int index)
        {
            return (BuildContext context, Animation<double> animation) => new SizedBox(
                height: 100.0,
                child: new Center(child: new Text($"removing item {index}")));
        }

        var listKey = new LabeledGlobalKey<AnimatedListState>(null);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: AnimatedList.Separated(
                key: listKey,
                initialItemCount: 3,
                itemBuilder: ItemBuilder,
                separatorBuilder: SeparatorBuilder,
                removedSeparatorBuilder: RemovedSeparatorBuilder)));

        // Start removing a non-last item (index 0) with a long animation.
        listKey.CurrentState!.RemoveItem(0, RemovedItemBuilder(0), duration: TimeSpan.FromSeconds(10));
        tester.Pump(TimeSpan.FromMilliseconds(50));

        // While the first removal is still animating, remove the new last item.
        // Before the fix this triggered an "itemIndex >= 0 && itemIndex < _itemsCount"
        // assertion inside _SliverAnimatedMultiBoxAdaptorState.removeItem.
        listKey.CurrentState!.RemoveItem(1, RemovedItemBuilder(2), duration: TimeSpan.FromMilliseconds(100));
        tester.Pump();

        Assert.Null(tester.TakeException());
        Finds.OneWidget(Find.Text("removing item 0"));
        Finds.OneWidget(Find.Text("removing item 2"));
        // The surviving item is the originally-middle item. The itemBuilder
        // rebuilds with its current user-facing index, which is 0 now.
        Finds.OneWidget(Find.Text("item 0"));
        Finds.Nothing(Find.Text("item 1"));
        Finds.Nothing(Find.Text("item 2"));

        tester.PumpAndSettle();

        // All removal animations finished and the surviving item is alone.
        Finds.Nothing(Find.Text("removing item 0"));
        Finds.Nothing(Find.Text("removing item 2"));
        Finds.OneWidget(Find.Text("item 0"));
        Finds.Nothing(Find.Text("item 1"));
        Finds.Nothing(Find.Text("item 2"));
    }

    [Fact(DisplayName = "AnimatedList does not crash at zero area")]
    public void AnimatedListDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new ScrollController();
        tester.AddTearDown(tester.View.Reset);
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new AnimatedList(
                controller: controller,
                itemBuilder: (_, i, _) => new Text($"{i}")))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<AnimatedList>()));
        controller.AnimateTo(0.0, duration: TimeSpan.FromMilliseconds(250), curve: Curves.BounceIn);
        tester.Pump();
    }

    private sealed class StatefulListItem : StatefulWidget
    {
        public int Index { get; }

        public StatefulListItem(int index, Key? key = null) : base(key: key)
        {
            Index = index;
        }

        public override State CreateState() => new StatefulListItemState();
    }

    private sealed class StatefulListItemState : State<StatefulListItem>
    {
        private int? _number;

        // Dart: `late int number = widget.index`.
        private int Number => _number ??= Widget.Index;

        public override Widget Build(BuildContext context)
        {
            return new Text($"item {Number}");
        }
    }
}
