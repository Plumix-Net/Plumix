using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/animated_grid_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AnimatedGridDartParityTests
{
    [Fact(DisplayName = "SliverAnimatedGrid.builder respects findChildIndexCallback")]
    public void SliverAnimatedGridBuilderRespectsFindChildIndexCallback()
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
                        new SliverAnimatedGrid(
                            initialItemCount: itemCount,
                            itemBuilder: (context, index, animation) => new Container(
                                key: new ValueKey<string>($"{index}"),
                                height: 2000.0),
                            gridDelegate: new SliverGridDelegateWithMaxCrossAxisExtent(
                                maxCrossAxisExtent: 100.0,
                                mainAxisSpacing: 10.0,
                                crossAxisSpacing: 10.0),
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

    [Fact(DisplayName = "AnimatedGrid")]
    public void AnimatedGridWorks()
    {
        using var tester = new FrameworkDartTester();
        Widget Builder(BuildContext context, int index, Animation<double> animation)
        {
            return new SizedBox(height: 100.0, child: new Center(child: new Text($"item {index}")));
        }

        var listKey = new LabeledGlobalKey<AnimatedGridState>(null);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedGrid(
                key: listKey,
                initialItemCount: 2,
                itemBuilder: Builder,
                gridDelegate: new SliverGridDelegateWithMaxCrossAxisExtent(
                    maxCrossAxisExtent: 100.0,
                    mainAxisSpacing: 10.0,
                    crossAxisSpacing: 10.0))));

        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is SliverAnimatedGrid { InitialItemCount: 2 } list && list.ItemBuilder == Builder));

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

        listKey.CurrentState!.InsertAllItems(0, 2);
        tester.Pump();
        Finds.OneWidget(Find.Text("item 2"));
        Finds.OneWidget(Find.Text("item 3"));

        // Test for removeAllItems.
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

    [Fact(DisplayName = "SliverAnimatedGrid initialItemCount")]
    public void InitialItemCount()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<int, Animation<double>> animations = new Dictionary<int, Animation<double>>();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverAnimatedGrid(
                        initialItemCount: 2,
                        itemBuilder: (context, index, animation) =>
                        {
                            animations[index] = animation;
                            return new SizedBox(height: 100.0, child: new Center(child: new Text($"item {index}")));
                        },
                        gridDelegate: new SliverGridDelegateWithMaxCrossAxisExtent(
                            maxCrossAxisExtent: 100.0,
                            mainAxisSpacing: 10.0,
                            crossAxisSpacing: 10.0)),
                ])));

        Finds.OneWidget(Find.Text("item 0"));
        Finds.OneWidget(Find.Text("item 1"));
        Assert.True(animations.ContainsKey(0));
        Assert.True(animations.ContainsKey(1));
        Assert.Equal(1.0, animations[0]!.Value);
        Assert.Equal(1.0, animations[1]!.Value);
    }

    [Fact(DisplayName = "SliverAnimatedGrid insert")]
    public void Insert()
    {
        using var tester = new FrameworkDartTester();
        var listKey = new LabeledGlobalKey<SliverAnimatedGridState>(null);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverAnimatedGrid(
                        key: listKey,
                        itemBuilder: (context, index, animation) => new ScaleTransition(
                            key: new ValueKey<int>(index),
                            scale: animation,
                            child: new SizedBox(height: 100.0, child: new Center(child: new Text($"item {index}")))),
                        gridDelegate: new SliverGridDelegateWithMaxCrossAxisExtent(maxCrossAxisExtent: 100.0)),
                ])));

        double ItemScale(int index) => tester.Widget<ScaleTransition>(Find.ByKey(
            new ValueKey<int>(index),
            skipOffstage: false)).Scale.Value;
        double ItemLeft(int index) => tester.GetTopLeft(Find.ByKey(new ValueKey<int>(index), skipOffstage: false)).Dx;
        double ItemRight(int index) => tester.GetTopRight(Find.ByKey(new ValueKey<int>(index), skipOffstage: false)).Dx;

        listKey.CurrentState!.InsertItem(0, duration: TimeSpan.FromMilliseconds(100));
        tester.Pump();

        // Newly inserted item 0's scale should animate from 0 to 1
        Assert.Equal(0.0, ItemScale(0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(0.5, ItemScale(0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(1.0, ItemScale(0));

        // The list now contains one fully expanded item at the top:
        Finds.OneWidget(Find.Text("item 0"));
        Assert.Equal(0.0, ItemLeft(0));
        Assert.Equal(100.0, ItemRight(0));

        listKey.CurrentState!.InsertItem(0, duration: TimeSpan.FromMilliseconds(100));
        listKey.CurrentState!.InsertItem(0, duration: TimeSpan.FromMilliseconds(100));
        tester.Pump();

        // The scale of the newly inserted items at index 0 and 1 should animate
        // from 0 to 1.
        // The scale of the original item, now at index 2, should remain 1.
        Assert.Equal(0.0, ItemScale(0));
        Assert.Equal(0.0, ItemScale(1));
        Assert.Equal(1.0, ItemScale(2));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(0.5, ItemScale(0));
        Assert.Equal(0.5, ItemScale(1));
        Assert.Equal(1.0, ItemScale(2));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(1.0, ItemScale(0));
        Assert.Equal(1.0, ItemScale(1));
        Assert.Equal(1.0, ItemScale(2));

        // The newly inserted "item 1" and "item 2" appear above "item 0"
        Finds.OneWidget(Find.Text("item 0"));
        Finds.OneWidget(Find.Text("item 1"));
        Finds.OneWidget(Find.Text("item 2"));
        Assert.Equal(0.0, ItemLeft(0));
        Assert.Equal(100.0, ItemRight(0));
        Assert.Equal(100.0, ItemLeft(1));
        Assert.Equal(200.0, ItemRight(1));
        Assert.Equal(200.0, ItemLeft(2));
        Assert.Equal(300.0, ItemRight(2));
    }

    [Fact(DisplayName = "SliverAnimatedGrid insertAll")]
    public void InsertAll()
    {
        using var tester = new FrameworkDartTester();
        var listKey = new LabeledGlobalKey<SliverAnimatedGridState>(null);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverAnimatedGrid(
                        key: listKey,
                        itemBuilder: (context, index, animation) => new ScaleTransition(
                            key: new ValueKey<int>(index),
                            scale: animation,
                            child: new SizedBox(height: 100.0, child: new Center(child: new Text($"item {index}")))),
                        gridDelegate: new SliverGridDelegateWithMaxCrossAxisExtent(maxCrossAxisExtent: 100.0)),
                ])));

        double ItemScale(int index) => tester.Widget<ScaleTransition>(Find.ByKey(
            new ValueKey<int>(index),
            skipOffstage: false)).Scale.Value;
        double ItemLeft(int index) => tester.GetTopLeft(Find.ByKey(new ValueKey<int>(index), skipOffstage: false)).Dx;
        double ItemRight(int index) => tester.GetTopRight(Find.ByKey(new ValueKey<int>(index), skipOffstage: false)).Dx;

        listKey.CurrentState!.InsertAllItems(0, 2, duration: TimeSpan.FromMilliseconds(100));
        tester.Pump();

        // Newly inserted items 0 & 1's scale should animate from 0 to 1
        Assert.Equal(0.0, ItemScale(0));
        Assert.Equal(0.0, ItemScale(1));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(0.5, ItemScale(0));
        Assert.Equal(0.5, ItemScale(1));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(1.0, ItemScale(0));
        Assert.Equal(1.0, ItemScale(1));

        // The list now contains two fully expanded items at the top:
        Finds.OneWidget(Find.Text("item 0"));
        Finds.OneWidget(Find.Text("item 1"));
        Assert.Equal(0.0, ItemLeft(0));
        Assert.Equal(100.0, ItemRight(0));
        Assert.Equal(100.0, ItemLeft(1));
        Assert.Equal(200.0, ItemRight(1));
    }

    [Fact(DisplayName = "SliverAnimatedGrid remove")]
    public void Remove()
    {
        using var tester = new FrameworkDartTester();
        var listKey = new LabeledGlobalKey<SliverAnimatedGridState>(null);
        List<int> items = [0, 1, 2];

        Widget BuildItem(BuildContext context, int item, Animation<double> animation)
        {
            return new ScaleTransition(
                key: new ValueKey<int>(item),
                scale: animation,
                child: new SizedBox(
                    height: 100.0,
                    child: new Center(child: new Text($"item {item}", textDirection: TextDirection.Ltr))));
        }

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverAnimatedGrid(
                        key: listKey,
                        initialItemCount: 3,
                        itemBuilder: (context, index, animation) => BuildItem(context, items[index], animation),
                        gridDelegate: new SliverGridDelegateWithMaxCrossAxisExtent(maxCrossAxisExtent: 100.0)),
                ])));

        double ItemScale(int index) => tester.Widget<ScaleTransition>(Find.ByKey(
            new ValueKey<int>(index),
            skipOffstage: false)).Scale.Value;
        double ItemLeft(int index) => tester.GetTopLeft(Find.ByKey(new ValueKey<int>(index), skipOffstage: false)).Dx;
        double ItemRight(int index) => tester.GetTopRight(Find.ByKey(new ValueKey<int>(index), skipOffstage: false)).Dx;

        Finds.OneWidget(Find.Text("item 0"));
        Finds.OneWidget(Find.Text("item 1"));
        Finds.OneWidget(Find.Text("item 2"));

        items.RemoveAt(0);
        listKey.CurrentState!.RemoveItem(
            0,
            (context, animation) => BuildItem(context, 0, animation),
            duration: TimeSpan.FromMilliseconds(100));

        // Items 0, 1, 2 at 0, 100, 200. All heights 100.
        Assert.Equal(0.0, ItemLeft(0));
        Assert.Equal(100.0, ItemRight(0));
        Assert.Equal(100.0, ItemLeft(1));
        Assert.Equal(200.0, ItemRight(1));
        Assert.Equal(200.0, ItemLeft(2));
        Assert.Equal(300.0, ItemRight(2));

        // Newly removed item 0's height should animate from 100 to 0 over 100ms
        // Items 0, 1, 2 at 0, 50, 150. Item 0's height is 50.
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(0.5, ItemScale(0));
        Assert.Equal(1.0, ItemScale(1));
        Assert.Equal(1.0, ItemScale(2));

        // Items 1, 2 at 0, 100.
        tester.PumpAndSettle();
        Assert.Equal(0.0, ItemLeft(1));
        Assert.Equal(100.0, ItemRight(1));
        Assert.Equal(100.0, ItemLeft(2));
        Assert.Equal(200.0, ItemRight(2));
    }

    [Fact(DisplayName = "SliverAnimatedGrid removeAll")]
    public void RemoveAll()
    {
        using var tester = new FrameworkDartTester();
        var listKey = new LabeledGlobalKey<SliverAnimatedGridState>(null);
        List<int> items = [0, 1, 2];

        Widget BuildItem(BuildContext context, int item, Animation<double> animation)
        {
            return new ScaleTransition(
                key: new ValueKey<int>(item),
                scale: animation,
                child: new SizedBox(
                    height: 100.0,
                    child: new Center(child: new Text($"item {item}", textDirection: TextDirection.Ltr))));
        }

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverAnimatedGrid(
                        key: listKey,
                        initialItemCount: 3,
                        itemBuilder: (context, index, animation) => BuildItem(context, items[index], animation),
                        gridDelegate: new SliverGridDelegateWithMaxCrossAxisExtent(maxCrossAxisExtent: 100.0)),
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

    [Fact(DisplayName = "SliverAnimatedGrid works in combination with other slivers")]
    public void WorksInCombinationWithOtherSlivers()
    {
        using var tester = new FrameworkDartTester();
        var listKey = new LabeledGlobalKey<SliverAnimatedGridState>(null);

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
                    new SliverAnimatedGrid(
                        key: listKey,
                        initialItemCount: 3,
                        itemBuilder: (context, index, animation) => new SizedBox(
                            height: 100.0,
                            child: new Text($"item {index}")),
                        gridDelegate: new SliverGridDelegateWithMaxCrossAxisExtent(maxCrossAxisExtent: 100.0)),
                ])));

        Assert.Equal(0.0, tester.GetTopLeft(Find.Text("item 0")).Dx);
        Assert.Equal(100.0, tester.GetTopLeft(Find.Text("item 1")).Dx);

        listKey.CurrentState!.InsertItem(3);
        tester.PumpAndSettle();
        Assert.Equal(300.0, tester.GetTopLeft(Find.Text("item 3")).Dx);

        listKey.CurrentState!.RemoveItem(
            0,
            (context, animation) => new ScaleTransition(
                scale: animation,
                key: new ObjectKey("removing"),
                child: new SizedBox(height: 100.0, child: new Text("removing"))),
            duration: TimeSpan.FromSeconds(1));

        tester.Pump();
        Finds.Nothing(Find.Text("item 3"));

        tester.Pump(TimeSpan.FromMilliseconds(500));
        Assert.Equal(
            0.5,
            tester.Widget<ScaleTransition>(Find.ByKey(new ObjectKey("removing"), skipOffstage: false)).Scale.Value);
        Assert.Equal(100.0, tester.GetTopLeft(Find.Text("item 0")).Dx);

        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("removing"));
        Assert.Equal(0.0, tester.GetTopLeft(Find.Text("item 0")).Dx);
    }

    [Fact(DisplayName =
        "SliverAnimatedGrid passes correctly derived index of findChildIndexCallback to the inner "
        + "SliverChildBuilderDelegate")]
    public void PassesCorrectlyDerivedIndexOfFindChildIndexCallbackToTheInnerSliverChildBuilderD()
    {
        using var tester = new FrameworkDartTester();
        List<int> items = [0, 1, 2, 3];
        var listKey = new LabeledGlobalKey<SliverAnimatedGridState>(null);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverAnimatedGrid(
                        key: listKey,
                        initialItemCount: items.Count,
                        itemBuilder: (context, index, animation) => new StatefulListItem(
                            key: new ValueKey<int>(items[index]),
                            index: index),
                        gridDelegate: new SliverGridDelegateWithMaxCrossAxisExtent(
                            maxCrossAxisExtent: 100.0,
                            mainAxisSpacing: 10.0,
                            crossAxisSpacing: 10.0),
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
        "AnimatedGrid.of() and maybeOf called with a context that does not contain AnimatedGrid")]
    public void AnimatedGridOfAndMaybeOfCalledWithAContextThatDoesNotContainAnimatedGrid()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new Container(key: key));
        FlutterError error = null!;
        Assert.Null(AnimatedGrid.MaybeOf(key.CurrentContext!));
        try
        {
            AnimatedGrid.Of(key.CurrentContext!);
        }
        catch (FlutterError e)
        {
            error = e;
        }
        Assert.Equal(4, error.Diagnostics.Count);
        Assert.Equal(DiagnosticLevel.Hint, error.Diagnostics[2].Level);
        Assert.Equal(
            "This can happen when the context provided is from the same\n"
                + "StatefulWidget that built the AnimatedGrid. Please see the\n"
                + "AnimatedGrid documentation for examples of how to refer to an\n"
                + "AnimatedGridState object:\n"
                + "  https://api.flutter.dev/flutter/widgets/AnimatedGridState-class.html\n",
            FrameworkDartTester.IgnoringHashCodes(error.Diagnostics[2].ToStringDeep()));
        Assert.IsAssignableFrom<DiagnosticsProperty<Element>>(error.Diagnostics[3]);
        Assert.Equal(
            "FlutterError\n"
                + "   AnimatedGrid.of() called with a context that does not contain an\n"
                + "   AnimatedGrid.\n"
                + "   No AnimatedGrid ancestor could be found starting from the context\n"
                + "   that was passed to AnimatedGrid.of().\n"
                + "   This can happen when the context provided is from the same\n"
                + "   StatefulWidget that built the AnimatedGrid. Please see the\n"
                + "   AnimatedGrid documentation for examples of how to refer to an\n"
                + "   AnimatedGridState object:\n"
                + "     https://api.flutter.dev/flutter/widgets/AnimatedGridState-class.html\n"
                + "   The context used was:\n"
                + "     Container-[GlobalKey#00000]\n",
            FrameworkDartTester.IgnoringHashCodes(error.ToStringDeep()));
    }

    [Fact(DisplayName = "AnimatedGrid.clipBehavior is forwarded to its inner CustomScrollView")]
    public void AnimatedGridClipBehaviorIsForwardedToItsInnerCustomScrollView()
    {
        using var tester = new FrameworkDartTester();
        Clip clipBehavior = Clip.None;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedGrid(
                initialItemCount: 2,
                clipBehavior: clipBehavior,
                itemBuilder: (context, index, _) => new SizedBox(
                    height: 100.0,
                    child: new Center(child: new Text($"item {index}"))),
                gridDelegate: new SliverGridDelegateWithMaxCrossAxisExtent(
                    maxCrossAxisExtent: 100.0,
                    mainAxisSpacing: 10.0,
                    crossAxisSpacing: 10.0))));

        Assert.Equal(clipBehavior, tester.Widget<CustomScrollView>(Find.ByType<CustomScrollView>()).ClipBehavior);
    }

    [Fact(DisplayName = "AnimatedGrid.scrollCacheExtent is forwarded to its inner CustomScrollView")]
    public void AnimatedGridScrollCacheExtentIsForwardedToItsInnerCustomScrollView()
    {
        using var tester = new FrameworkDartTester();
        var scrollCacheExtent = ScrollCacheExtent.Viewport(2.0);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedGrid(
                initialItemCount: 2,
                scrollCacheExtent: scrollCacheExtent,
                itemBuilder: (context, index, _) => new SizedBox(
                    height: 100.0,
                    child: new Center(child: new Text($"item {index}"))),
                gridDelegate: new SliverGridDelegateWithMaxCrossAxisExtent(
                    maxCrossAxisExtent: 100.0,
                    mainAxisSpacing: 10.0,
                    crossAxisSpacing: 10.0))));

        Assert.Equal(
            scrollCacheExtent,
            tester.Widget<CustomScrollView>(Find.ByType<CustomScrollView>()).ScrollCacheExtent);
    }

    [Fact(DisplayName = "AnimatedGrid.scrollCacheExtent defaults to null")]
    public void AnimatedGridScrollCacheExtentDefaultsToNull()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedGrid(
                initialItemCount: 2,
                itemBuilder: (context, index, _) => new SizedBox(
                    height: 100.0,
                    child: new Center(child: new Text($"item {index}"))),
                gridDelegate: new SliverGridDelegateWithMaxCrossAxisExtent(
                    maxCrossAxisExtent: 100.0,
                    mainAxisSpacing: 10.0,
                    crossAxisSpacing: 10.0))));

        Assert.Null(tester.Widget<CustomScrollView>(Find.ByType<CustomScrollView>()).ScrollCacheExtent);
    }

    [Fact(DisplayName = "AnimatedGrid applies MediaQuery padding")]
    public void AnimatedGridAppliesMediaQueryPadding()
    {
        using var tester = new FrameworkDartTester();
        var padding = EdgeInsets.All(30.0);
        EdgeInsets? innerMediaQueryPadding = null;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(Padding: EdgeInsets.All(30.0)),
                child: new AnimatedGrid(
                    initialItemCount: 6,
                    gridDelegate: new SliverGridDelegateWithFixedCrossAxisCount(crossAxisCount: 2),
                    itemBuilder: (context, index, animation) =>
                    {
                        innerMediaQueryPadding = MediaQuery.PaddingOf(context);
                        return new Placeholder();
                    }))));
        Offset topLeft = tester.GetTopLeft(Find.ByType<Placeholder>().First);
        // Automatically apply the top padding into sliver.
        Assert.Equal(new Offset(0.0, padding.Top), topLeft);

        // Scroll to the bottom.
        tester.Drag(Find.ByType<AnimatedGrid>(), new Offset(0.0, -1000.0));
        tester.PumpAndSettle();

        Offset bottomRight = tester.GetBottomRight(Find.ByType<Placeholder>().Last);
        // Automatically apply the bottom padding into sliver.
        Assert.Equal(new Offset(800.0, 600.0 - padding.Bottom), bottomRight);

        // Verify that the left/right padding is not applied.
        Assert.Equal(EdgeInsets.Symmetric(horizontal: 30.0), innerMediaQueryPadding);
    }

    [Fact(DisplayName = "AnimatedGrid does not crash at zero area")]
    public void AnimatedGridDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new ScrollController();
        tester.AddTearDown(tester.View.Reset);
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new AnimatedGrid(
                controller: controller,
                itemBuilder: (_, index, _) => new Text($"{index}"),
                gridDelegate: new SliverGridDelegateWithFixedCrossAxisCount(crossAxisCount: 2)))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<AnimatedGrid>()));
        controller.AnimateTo(0.0, duration: TimeSpan.FromMilliseconds(250), curve: Curves.EaseIn);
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
