using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/sheet_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoSheetUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "showDragHandle adds a drag handle to the top of the sheet")]
    public void ShowDragHandleAddsADragHandleToTheTopOfTheSheet()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<State<StatefulWidget>>(null);

        tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
            key: scaffoldKey,
            child: new Center(child: new Column(children: [
                new Text("Page 1"),
                new CupertinoButton(
                    onPressed: () =>
                    {
                        Navigator.Push(
                            scaffoldKey.CurrentContext!,
                            new CupertinoSheetRoute<object?>(
                                showDragHandle: true,
                                builder: _ =>
                                {
                                    return new CupertinoPageScaffold(child: new Text("Page 2"));
                                }));
                    },
                    child: new Text("Push Page 2"))
            ])))));

        Finds.OneWidget(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 2"));

        tester.Tap(Find.Text("Push Page 2"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Page 2"));
        Finder dragHandleFinder = Find.ByWidgetPredicate(widget =>
        {
            return widget is DecoratedBox decoratedBox && decoratedBox.Decoration is ShapeDecoration
                && Equals(((ShapeDecoration)decoratedBox.Decoration).Color, CupertinoColors.TertiaryLabel);
        });
        Finds.OneWidget(dragHandleFinder);
    }

    [Fact(DisplayName = "Previous route moves slight downward when sheet route is pushed")]
    public void PreviousRouteMovesSlightDownwardWhenSheetRouteIsPushed()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<State<StatefulWidget>>(null);

        tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
            key: scaffoldKey,
            child: new Column(children: [
                new Text("Page 1"),
                new CupertinoButton(
                    onPressed: () =>
                    {
                        Navigator.Push(
                            scaffoldKey.CurrentContext!,
                            new CupertinoSheetRoute<object?>(builder: _ =>
                            {
                                return new CupertinoPageScaffold(child: new Text("Page 2"));
                            }));
                    },
                    child: new Text("Push Page 2"))
            ]))));

        Finds.OneWidget(Find.Text("Page 1"));
        Assert.Equal(
            0.0,
            tester.GetTopLeft(Find.Ancestor(
                of: Find.Text("Page 1"),
                matching: Find.ByType<CupertinoPageScaffold>())).Dy);
        Finds.Nothing(Find.Text("Page 2"));

        tester.Tap(Find.Text("Push Page 2"));
        tester.PumpAndSettle();

        // Previous page is still visible behind the new sheet.
        Finds.OneWidget(Find.Text("Page 1"));
        Offset pageOneOffset = tester.GetTopLeft(Find.Ancestor(
            of: Find.Text("Page 1"),
            matching: Find.ByType<CupertinoPageScaffold>()));
        Assert.True(pageOneOffset.Dy > 0.0);
        Assert.True(pageOneOffset.Dx > 0.0);
        Finds.OneWidget(Find.Text("Page 2"));
        double pageTwoYOffset = tester.GetTopLeft(Find.Ancestor(
            of: Find.Text("Page 2"),
            matching: Find.ByType<CupertinoPageScaffold>())).Dy;
        Assert.True(pageTwoYOffset > pageOneOffset.Dy);
    }

    [Fact(DisplayName = "If a sheet covers another sheet, then the previous sheet moves slightly upwards")]
    public void IfASheetCoversAnotherSheetThenThePreviousSheetMovesSlightlyUpwards()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<State<StatefulWidget>>(null);

        tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
            key: scaffoldKey,
            child: new Column(children: [
                new Text("Page 1"),
                new CupertinoButton(
                    onPressed: () =>
                    {
                        Navigator.Push(
                            scaffoldKey.CurrentContext!,
                            new CupertinoSheetRoute<object?>(builder: _ =>
                            {
                                return new CupertinoPageScaffold(child: new Column(children: [
                                    new Text("Page 2"),
                                    new CupertinoButton(
                                        onPressed: () =>
                                        {
                                            Navigator.Push(
                                                scaffoldKey.CurrentContext!,
                                                new CupertinoSheetRoute<object?>(builder: _ =>
                                                {
                                                    return new CupertinoPageScaffold(child: new Text("Page 3"));
                                                }));
                                        },
                                        child: new Text("Push Page 3"))
                                ]));
                            }));
                    },
                    child: new Text("Push Page 2"))
            ]))));

        Finds.OneWidget(Find.Text("Page 1"));
        Assert.Equal(
            0.0,
            tester.GetTopLeft(Find.Ancestor(
                of: Find.Text("Page 1"),
                matching: Find.ByType<CupertinoPageScaffold>())).Dy);
        Finds.Nothing(Find.Text("Page 2"));
        Finds.Nothing(Find.Text("Page 3"));

        tester.Tap(Find.Text("Push Page 2"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Page 2"));
        Finds.Nothing(Find.Text("Page 3"));
        double previousPageTwoDY = tester.GetTopLeft(Find.Ancestor(
            of: Find.Text("Page 2"),
            matching: Find.ByType<CupertinoPageScaffold>())).Dy;

        tester.Tap(Find.Text("Push Page 3"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Page 3"));
        Assert.True(previousPageTwoDY > 0.0);
        Assert.True(previousPageTwoDY > tester.GetTopLeft(Find.Ancestor(
            of: Find.Text("Page 2"),
            matching: Find.ByType<CupertinoPageScaffold>())).Dy);
    }

    [Fact(DisplayName = "useNestedNavigation set to true enables nested navigation")]
    public void UseNestedNavigationSetToTrueEnablesNestedNavigation()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<State<StatefulWidget>>(null);

        Widget SheetScaffoldContent(BuildContext context)
        {
            return new Column(children: [
                new Text("Page 2"),
                new CupertinoButton(
                    onPressed: () =>
                    {
                        Navigator.Push(
                            context,
                            new CupertinoPageRoute<object?>(builder: _ =>
                            {
                                return new CupertinoPageScaffold(child: new Column(children: [
                                    new Text("Page 3"),
                                    new CupertinoButton(onPressed: () => { }, child: new Text("Pop Page 3"))
                                ]));
                            }));
                    },
                    child: new Text("Push Page 3"))
            ]);
        }

        tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
            key: scaffoldKey,
            child: new Center(child: new Column(children: [
                new Text("Page 1"),
                new CupertinoButton(
                    onPressed: () =>
                    {
                        CupertinoSheets.ShowCupertinoSheet<object?>(
                            context: scaffoldKey.CurrentContext!,
                            useNestedNavigation: true,
                            pageBuilder: context =>
                            {
                                return new CupertinoPageScaffold(child: SheetScaffoldContent(context));
                            });
                    },
                    child: new Text("Push Page 2"))
            ])))));

        Finds.OneWidget(Find.Text("Page 1"));

        tester.Tap(Find.Text("Push Page 2"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Page 2"));
        Finds.Nothing(Find.Text("Page 3"));

        double pageTwoDY = tester.GetTopLeft(Find.Ancestor(
            of: Find.Text("Page 2"),
            matching: Find.ByType<CupertinoPageScaffold>())).Dy;
        Assert.True(pageTwoDY > 0.0);

        tester.Tap(Find.Text("Push Page 3"));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Page 2"));
        Finds.OneWidget(Find.Text("Page 3"));

        // New route should be at the same height as the previous route.
        double pageThreeDY = tester.GetTopLeft(Find.Ancestor(
            of: Find.Text("Page 3"),
            matching: Find.ByType<CupertinoPageScaffold>())).Dy;
        Assert.True(pageThreeDY > 0.0);
        Assert.Equal(pageTwoDY, pageThreeDY);
    }

    private static Widget DraggableScrollableApp(
        GlobalKey<State<StatefulWidget>> homeScaffoldKey,
        GlobalKey<State<StatefulWidget>> sheetScaffoldKey)
    {
        return new CupertinoApp(home: new CupertinoPageScaffold(
            key: homeScaffoldKey,
            child: new Center(child: new Column(children: [
                new Text("Page 1"),
                new CupertinoButton(
                    onPressed: () =>
                    {
                        CupertinoSheets.ShowCupertinoSheet<object?>(
                            context: homeScaffoldKey.CurrentContext!,
                            scrollableBuilder: (_, controller) =>
                            {
                                return new CupertinoPageScaffold(
                                    key: sheetScaffoldKey,
                                    child: new CustomScrollView(
                                        controller: controller,
                                        primary: false,
                                        slivers: [
                                            new SliverList(@delegate: new SliverChildBuilderDelegate(
                                                (_, index) =>
                                                {
                                                    return new Container(
                                                        alignment: Alignment.Center,
                                                        height: 100,
                                                        child: new Text($"Scroll Item {index}"));
                                                },
                                                childCount: 20))
                                        ]));
                            });
                    },
                    child: new Text("Push Page 2"))
            ]))));
    }

    [Fact(DisplayName = "Sheet slides down on downwards drag when scrollable content is at the top")]
    public void SheetSlidesDownOnDownwardsDragWhenScrollableContentIsAtTheTop()
    {
        using FrameworkDartTester tester = CreateTester();
        var homeKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
        var sheetKey = new LabeledGlobalKey<State<StatefulWidget>>(null);

        tester.PumpWidget(DraggableScrollableApp(homeKey, sheetKey));

        tester.Tap(Find.Text("Push Page 2"));
        tester.PumpAndSettle();

        var box = (RenderBox)tester.RenderObject<RenderObject>(Find.ByKey(sheetKey));
        double initialSheetPosition = box.LocalToGlobal(Offset.Zero).Dy;

        box = (RenderBox)tester.RenderObject<RenderObject>(Find.Text("Scroll Item 3"));
        double initialScrollPosition = box.LocalToGlobal(Offset.Zero).Dy;

        TestGesture gesture = tester.StartGesture(new Offset(100, 300), PointerDeviceKind.Touch);
        // Do a small drag first to win the gesture arena.
        gesture.MoveBy(new Offset(0, 30));
        gesture.MoveBy(new Offset(0, 100));
        tester.Pump();

        box = (RenderBox)tester.RenderObject<RenderObject>(Find.ByKey(sheetKey));
        double finalSheetPosition = box.LocalToGlobal(Offset.Zero).Dy;

        box = (RenderBox)tester.RenderObject<RenderObject>(Find.Text("Scroll Item 3"));
        double finalScrollPosition = box.LocalToGlobal(Offset.Zero).Dy;

        Assert.True(finalSheetPosition > initialSheetPosition);
        // Scroll should move down with sheet.
        Assert.True(finalScrollPosition > initialScrollPosition);
        Near(finalSheetPosition - initialSheetPosition, finalScrollPosition - initialScrollPosition, 0.0005);

        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "sheet uses default topGap when not specified")]
    public void SheetUsesDefaultTopGapWhenNotSpecified()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<State<StatefulWidget>>(null);

        tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
            key: scaffoldKey,
            child: new Center(child: new Column(children: [
                new Text("Page 1"),
                new CupertinoButton(
                    onPressed: () =>
                    {
                        Navigator.Push(
                            scaffoldKey.CurrentContext!,
                            new CupertinoSheetRoute<object?>(builder: _ =>
                            {
                                return new CupertinoPageScaffold(child: new Text("Page 2"));
                            }));
                    },
                    child: new Text("Push Page 2"))
            ])))));

        tester.Tap(Find.Text("Push Page 2"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Page 2"));

        double sheetTopOffset = tester.GetTopLeft(Find.Ancestor(
            of: Find.Text("Page 2"),
            matching: Find.ByType<CupertinoPageScaffold>())).Dy;

        // Should use default topGap ratio (8% of screen height = 0.08 * 600.0 = 48.0)
        Assert.Equal(600.0 * KTopGapRatio, sheetTopOffset);
    }

    [Fact(DisplayName = "showCupertinoSheet accepts topGap parameter")]
    public void ShowCupertinoSheetAcceptsTopGapParameter()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<State<StatefulWidget>>(null);

        tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
            key: scaffoldKey,
            child: new Center(child: new Column(children: [
                new Text("Page 1"),
                new CupertinoButton(
                    onPressed: () =>
                    {
                        CupertinoSheets.ShowCupertinoSheet<object?>(
                            context: scaffoldKey.CurrentContext!,
                            topGap: 0.15,
                            builder: _ =>
                            {
                                return new CupertinoPageScaffold(child: new Text("Page 2"));
                            });
                    },
                    child: new Text("Push Page 2"))
            ])))));

        tester.Tap(Find.Text("Push Page 2"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Page 2"));

        double sheetTopOffset = tester.GetTopLeft(Find.Ancestor(
            of: Find.Text("Page 2"),
            matching: Find.ByType<CupertinoPageScaffold>())).Dy;

        Assert.Equal(600.0 * 0.15, sheetTopOffset);
    }

    [Fact(DisplayName = "custom topGap disables delegated transitions")]
    public void CustomTopGapDisablesDelegatedTransitions()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<State<StatefulWidget>>(null);

        tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
            key: scaffoldKey,
            child: new Column(children: [
                new Text("Page 1"),
                new CupertinoButton(
                    onPressed: () =>
                    {
                        Navigator.Push(
                            scaffoldKey.CurrentContext!,
                            new CupertinoSheetRoute<object?>(builder: _ =>
                            {
                                return new CupertinoPageScaffold(child: new Column(children: [
                                    new Text("Page 2"),
                                    new CupertinoButton(
                                        onPressed: () =>
                                        {
                                            Navigator.Push(
                                                scaffoldKey.CurrentContext!,
                                                new CupertinoSheetRoute<object?>(
                                                    builder: _ =>
                                                    {
                                                        return new CupertinoPageScaffold(child: new Text("Page 3"));
                                                    },
                                                    topGap: 0.1));
                                        },
                                        child: new Text("Push Page 3"))
                                ]));
                            }));
                    },
                    child: new Text("Push Page 2"))
            ]))));

        tester.Tap(Find.Text("Push Page 2"));
        tester.PumpAndSettle();

        double pageTwoYBeforePage3 = tester.GetTopLeft(Find.Ancestor(
            of: Find.Text("Page 2"),
            matching: Find.ByType<CupertinoPageScaffold>())).Dy;

        tester.Tap(Find.Text("Push Page 3"));
        tester.PumpAndSettle();

        double pageTwoYAfterPage3 = tester.GetTopLeft(Find.Ancestor(
            of: Find.Text("Page 2"),
            matching: Find.ByType<CupertinoPageScaffold>())).Dy;

        // Page 2 should remain at the same position because custom topGap disables transitions
        Assert.Equal(pageTwoYBeforePage3, pageTwoYAfterPage3);

        double pageThreeY = tester.GetTopLeft(Find.Ancestor(
            of: Find.Text("Page 3"),
            matching: Find.ByType<CupertinoPageScaffold>())).Dy;

        Assert.Equal(600.0 * 0.1, pageThreeY);
    }

    [Fact(DisplayName = "default topGap allows delegated transitions")]
    public void DefaultTopGapAllowsDelegatedTransitions()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<State<StatefulWidget>>(null);

        tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
            key: scaffoldKey,
            child: new Column(children: [
                new Text("Page 1"),
                new CupertinoButton(
                    onPressed: () =>
                    {
                        Navigator.Push(
                            scaffoldKey.CurrentContext!,
                            new CupertinoSheetRoute<object?>(builder: _ =>
                            {
                                return new CupertinoPageScaffold(child: new Column(children: [
                                    new Text("Page 2"),
                                    new CupertinoButton(
                                        onPressed: () =>
                                        {
                                            Navigator.Push(
                                                scaffoldKey.CurrentContext!,
                                                new CupertinoSheetRoute<object?>(builder: _ =>
                                                {
                                                    return new CupertinoPageScaffold(child: new Text("Page 3"));
                                                }));
                                        },
                                        child: new Text("Push Page 3"))
                                ]));
                            }));
                    },
                    child: new Text("Push Page 2"))
            ]))));

        tester.Tap(Find.Text("Push Page 2"));
        tester.PumpAndSettle();

        double pageTwoYBeforePage3 = tester.GetTopLeft(Find.Ancestor(
            of: Find.Text("Page 2"),
            matching: Find.ByType<CupertinoPageScaffold>())).Dy;

        tester.Tap(Find.Text("Push Page 3"));
        tester.PumpAndSettle();

        double pageTwoYAfterPage3 = tester.GetTopLeft(Find.Ancestor(
            of: Find.Text("Page 2"),
            matching: Find.ByType<CupertinoPageScaffold>())).Dy;

        // Page 2 should move upward because default topGap allows delegated transitions
        Assert.True(pageTwoYAfterPage3 < pageTwoYBeforePage3);
    }

    [Fact(DisplayName = "topGap affects drag gesture calculations")]
    public void TopGapAffectsDragGestureCalculations()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<State<StatefulWidget>>(null);

        Widget DragGestureAppWithTopGap(double topGap)
        {
            return new CupertinoApp(home: new CupertinoPageScaffold(
                key: scaffoldKey,
                child: new Center(child: new Column(children: [
                    new Text("Page 1"),
                    new CupertinoButton(
                        onPressed: () =>
                        {
                            CupertinoSheets.ShowCupertinoSheet<object?>(
                                context: scaffoldKey.CurrentContext!,
                                topGap: topGap,
                                pageBuilder: _ =>
                                {
                                    return new CupertinoPageScaffold(child: new Center(child: new Text("Page 2")));
                                });
                        },
                        child: new Text("Push Page 2"))
                ]))));
        }

        // Test with custom topGap of 0.3
        tester.PumpWidget(DragGestureAppWithTopGap(0.3));

        tester.Tap(Find.Text("Push Page 2"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Page 2"));

        double sheetTopOffset = tester.GetTopLeft(Find.Ancestor(
            of: Find.Text("Page 2"),
            matching: Find.ByType<CupertinoPageScaffold>())).Dy;

        Assert.Equal(600.0 * 0.3, sheetTopOffset);

        // Test that drag still works with custom topGap
        TestGesture gesture = tester.StartGesture(new Offset(100, 300), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0, 100));
        tester.Pump();

        double draggedPosition = tester.GetTopLeft(Find.Ancestor(
            of: Find.Text("Page 2"),
            matching: Find.ByType<CupertinoPageScaffold>())).Dy;

        // Sheet should move down when dragged
        Assert.True(draggedPosition > sheetTopOffset);

        gesture.Up();
        tester.PumpAndSettle();
    }

    private static readonly double KTopGapRatio = 0.08;
}
