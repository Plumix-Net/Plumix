using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/tree_shape_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TreeShapeDartParityTests
{
    private Color _red = new Color(0xffffff00);

    private Color _green = new Color(0xff00ff00);

    private Color _yellow = new Color(0xfffffde7);

    [DebugOnlyFact(DisplayName = "Providing a RenderObjectWidget directly to the RootWidget fails")]
    public void ProvidingARenderObjectWidgetDirectlyToTheRootWidgetFails()
    {
        using var tester = new FrameworkDartTester();
        // No render tree exists to attach the RenderObjectWidget to.
        tester.PumpWidget(new ColoredBox(color: _red), wrapWithView: false);

        Assert.StartsWith(
            "The render object for ColoredBox cannot find ancestor render object to attach to.",
            TakeErrorMessage(tester));
    }

    [DebugOnlyFact(DisplayName = "Moving a RenderObjectWidget to the RootWidget via GlobalKey fails")]
    public void MovingARenderObjectWidgetToTheRootWidgetViaGlobalKeyFails()
    {
        using var tester = new FrameworkDartTester();
        Widget globalKeyedWidget = new ColoredBox(key: new LabeledGlobalKey<State>(null), color: _red);

        tester.PumpWidget(new View(view: tester.View, child: globalKeyedWidget), wrapWithView: false);
        Assert.Null(tester.TakeException());

        tester.PumpWidget(globalKeyedWidget, wrapWithView: false);

        Assert.Contains(
            "cannot find ancestor render object to attach to.",
            TakeErrorMessage(tester));
    }

    [DebugOnlyFact(DisplayName = "A View cannot be a child of a render object widget")]
    public void AViewCannotBeAChildOfARenderObjectWidget()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Center(child: new View(view: FakeView.Create(tester.View), child: new Container())));

        Assert.Contains(
            "cannot maintain an independent render tree at its current location.",
            TakeErrorMessage(tester));
    }

    [DebugOnlyFact(DisplayName = "The child of a ViewAnchor cannot be a View")]
    public void TheChildOfAViewAnchorCannotBeAView()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new ViewAnchor(child: new View(view: FakeView.Create(tester.View), child: new Container())));

        Assert.Contains(
            "cannot maintain an independent render tree at its current location.",
            TakeErrorMessage(tester));
    }

    [DebugOnlyFact(DisplayName = "A View can not be moved via GlobalKey to be a child of a RenderObject")]
    public void AViewCanNotBeMovedViaGlobalKeyToBeAChildOfARenderObject()
    {
        using var tester = new FrameworkDartTester();
        Widget globalKeyedView = new View(
            key: new LabeledGlobalKey<State>(null),
            view: FakeView.Create(tester.View),
            child: new ColoredBox(color: _red));

        tester.PumpWidget(globalKeyedView, wrapWithView: false);
        Assert.Null(tester.TakeException());

        tester.PumpWidget(new View(view: tester.View, child: globalKeyedView), wrapWithView: false);

        Assert.Contains(
            "cannot maintain an independent render tree at its current location.",
            TakeErrorMessage(tester));
    }

    [DebugOnlyFact(DisplayName = "The view property of a ViewAnchor cannot be a render object widget")]
    public void TheViewPropertyOfAViewAnchorCannotBeARenderObjectWidget()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new ViewAnchor(view: new ColoredBox(color: _red), child: new Container()));

        Assert.StartsWith(
            "The render object for ColoredBox cannot find ancestor render object to attach to.",
            TakeErrorMessage(tester));
    }

    [DebugOnlyFact(DisplayName = "A RenderObject cannot be moved into the view property of a ViewAnchor via GlobalKey")]
    public void ARenderObjectCannotBeMovedIntoTheViewPropertyOfAViewAnchorViaGlobalKey()
    {
        using var tester = new FrameworkDartTester();
        Widget globalKeyedWidget = new ColoredBox(key: new LabeledGlobalKey<State>(null), color: _red);

        tester.PumpWidget(new ViewAnchor(child: globalKeyedWidget));
        Assert.Null(tester.TakeException());

        tester.PumpWidget(new ViewAnchor(view: globalKeyedWidget, child: new SizedBox()));

        Assert.Contains(
            "cannot find ancestor render object to attach to.",
            TakeErrorMessage(tester));
    }

    [DebugOnlyFact(DisplayName = "ViewAnchor cannot be used at the top of the widget tree (outside of View)")]
    public void ViewAnchorCannotBeUsedAtTheTopOfTheWidgetTreeOutsideOfView()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new ViewAnchor(child: new SizedBox()), wrapWithView: false);

        Assert.StartsWith(
            "The render object for SizedBox cannot find ancestor render object to attach to.",
            TakeErrorMessage(tester));
    }

    [DebugOnlyFact(DisplayName =
        "ViewAnchor cannot be moved to the top of the widget tree (outside of View) via GlobalKey")]
    public void ViewAnchorCannotBeMovedToTheTopOfTheWidgetTreeOutsideOfViewViaGlobalKey()
    {
        using var tester = new FrameworkDartTester();
        Widget globalKeyedViewAnchor = new ViewAnchor(key: new LabeledGlobalKey<State>(null), child: new SizedBox());

        tester.PumpWidget(new View(view: tester.View, child: globalKeyedViewAnchor), wrapWithView: false);
        Assert.Null(tester.TakeException());

        tester.PumpWidget(globalKeyedViewAnchor, wrapWithView: false);

        Assert.Contains(
            "cannot find ancestor render object to attach to.",
            TakeErrorMessage(tester));
    }

    [Fact(DisplayName = "View can be used at the top of the widget tree")]
    public void ViewCanBeUsedAtTheTopOfTheWidgetTree()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new View(view: tester.View, child: new Container()), wrapWithView: false);

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "View can be moved to the top of the widget tree view GlobalKey")]
    public void ViewCanBeMovedToTheTopOfTheWidgetTreeViewGlobalKey()
    {
        using var tester = new FrameworkDartTester();
        Widget globalKeyView = new View(view: FakeView.Create(tester.View), child: new ColoredBox(color: _red));

        tester.PumpWidget(
            new View(view: tester.View, child: new ViewAnchor(view: globalKeyView, child: new SizedBox())),
            wrapWithView: false);
        Assert.Null(tester.TakeException());
        Finds.OneWidget(Find.ByType<SizedBox>());
        Finds.OneWidget(Find.ByType<ColoredBox>());

        tester.PumpWidget(globalKeyView, wrapWithView: false);
        Assert.Null(tester.TakeException());
        Finds.Nothing(Find.ByType<SizedBox>());
        Finds.OneWidget(Find.ByType<ColoredBox>());
    }

    [Fact(DisplayName = "ViewCollection can be used at the top of the widget tree")]
    public void ViewCollectionCanBeUsedAtTheTopOfTheWidgetTree()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(
            new ViewCollection(views: [new View(view: tester.View, child: new Container())]),
            wrapWithView: false);

        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "ViewCollection cannot be used inside a View")]
    public void ViewCollectionCannotBeUsedInsideAView()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new ViewCollection(
            views: [new View(view: FakeView.Create(tester.View), child: new Container())]));

        Assert.StartsWith(
            "The Element for ViewCollection cannot be inserted into slot \"null\" of its ancestor.",
            TakeErrorMessage(tester));
    }

    [Fact(DisplayName = "ViewCollection can be used as ViewAnchor.view")]
    public void ViewCollectionCanBeUsedAsViewAnchorView()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new ViewAnchor(
            view: new ViewCollection(views: [new View(view: FakeView.Create(tester.View), child: new Container())]),
            child: new Container()));

        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "ViewCollection cannot have render object widgets as children")]
    public void ViewCollectionCannotHaveRenderObjectWidgetsAsChildren()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new ViewCollection(views: [new ColoredBox(color: _red)]), wrapWithView: false);

        Assert.StartsWith(
            "The render object for ColoredBox cannot find ancestor render object to attach to.",
            TakeErrorMessage(tester));
    }

    [Fact(DisplayName = "Views can be moved in and out of ViewCollections via GlobalKey")]
    public void ViewsCanBeMovedInAndOutOfViewCollectionsViaGlobalKey()
    {
        using var tester = new FrameworkDartTester();
        Widget greenView = new View(
            key: new LabeledGlobalKey<State>("green"),
            view: tester.View,
            child: new ColoredBox(color: _green));
        Widget redView = new View(
            key: new LabeledGlobalKey<State>("red"),
            view: FakeView.Create(tester.View),
            child: new ColoredBox(color: _red));

        tester.PumpWidget(
            new ViewCollection(views: [greenView, new ViewCollection(views: [redView])]),
            wrapWithView: false);
        Assert.Null(tester.TakeException());
        Finds.NWidgets(Find.ByType<ColoredBox>(), 2);

        tester.PumpWidget(
            new ViewCollection(views: [redView, new ViewCollection(views: [greenView])]),
            wrapWithView: false);
        Assert.Null(tester.TakeException());
        Finds.NWidgets(Find.ByType<ColoredBox>(), 2);
    }

    [Fact(DisplayName = "Can move stuff between views via global key: viewA -> viewB")]
    public void CanMoveStuffBetweenViewsViaGlobalKeyViewAViewB()
    {
        using var tester = new FrameworkDartTester();
        FlutterView greenView = tester.View;
        FlutterView redView = FakeView.Create(tester.View);
        Widget globalKeyChild = new SizedBox(key: new LabeledGlobalKey<State>(null));

        Dictionary<int, RenderObject> CollectLeafRenderObjects()
        {
            Dictionary<int, RenderObject> result = new Dictionary<int, RenderObject>();
            foreach (RenderView renderView in RendererBinding.Instance.RenderViews)
            {
                void Visit(RenderObject @object)
                {
                    result[renderView.FlutterView.ViewId] = @object;
                    @object.VisitChildren(Visit);
                }

                Visit(renderView);
            }
            return result;
        }

        tester.PumpWidget(
            new ViewCollection(
                views:
                [
                    new View(view: greenView, child: new ColoredBox(color: _green, child: globalKeyChild)),
                    new View(view: redView, child: new ColoredBox(color: _red)),
                ]),
            wrapWithView: false);
        Finds.OneWidget(Find.Descendant(of: FindsColoredBox(_green), matching: Find.ByType<SizedBox>()));
        Finds.Nothing(Find.Descendant(of: FindsColoredBox(_red), matching: Find.ByType<SizedBox>()));
        RenderObject boxWithGlobalKey = tester.RenderObject<RenderObject>(Find.ByKey(globalKeyChild.Key!));

        Dictionary<int, RenderObject> leafRenderObject = CollectLeafRenderObjects();
        Assert.IsAssignableFrom<RenderConstrainedBox>(leafRenderObject[greenView.ViewId]);
        Assert.IsNotType<RenderConstrainedBox>(leafRenderObject[redView.ViewId]);

        // Move the child.
        tester.PumpWidget(
            new ViewCollection(
                views:
                [
                    new View(view: greenView, child: new ColoredBox(color: _green)),
                    new View(view: redView, child: new ColoredBox(color: _red, child: globalKeyChild)),
                ]),
            wrapWithView: false);

        Finds.Nothing(Find.Descendant(of: FindsColoredBox(_green), matching: Find.ByType<SizedBox>()));
        Finds.OneWidget(Find.Descendant(of: FindsColoredBox(_red), matching: Find.ByType<SizedBox>()));
        Assert.Equal(boxWithGlobalKey, tester.RenderObject<RenderObject>(Find.ByKey(globalKeyChild.Key!)));

        leafRenderObject = CollectLeafRenderObjects();
        Assert.IsNotType<RenderConstrainedBox>(leafRenderObject[greenView.ViewId]);
        Assert.IsAssignableFrom<RenderConstrainedBox>(leafRenderObject[redView.ViewId]);
    }

    [Fact(DisplayName = "Can move stuff between views via global key: viewB -> viewA")]
    public void CanMoveStuffBetweenViewsViaGlobalKeyViewBViewA()
    {
        using var tester = new FrameworkDartTester();
        FlutterView greenView = tester.View;
        FlutterView redView = FakeView.Create(tester.View);
        Widget globalKeyChild = new SizedBox(key: new LabeledGlobalKey<State>(null));

        Dictionary<int, RenderObject> CollectLeafRenderObjects()
        {
            Dictionary<int, RenderObject> result = new Dictionary<int, RenderObject>();
            foreach (RenderView renderView in RendererBinding.Instance.RenderViews)
            {
                void Visit(RenderObject @object)
                {
                    result[renderView.FlutterView.ViewId] = @object;
                    @object.VisitChildren(Visit);
                }

                Visit(renderView);
            }
            return result;
        }

        tester.PumpWidget(
            new ViewCollection(
                views:
                [
                    new View(view: greenView, child: new ColoredBox(color: _green)),
                    new View(view: redView, child: new ColoredBox(color: _red, child: globalKeyChild)),
                ]),
            wrapWithView: false);
        Finds.OneWidget(Find.Descendant(of: FindsColoredBox(_red), matching: Find.ByType<SizedBox>()));
        Finds.Nothing(Find.Descendant(of: FindsColoredBox(_green), matching: Find.ByType<SizedBox>()));
        RenderObject boxWithGlobalKey = tester.RenderObject<RenderObject>(Find.ByKey(globalKeyChild.Key!));

        Dictionary<int, RenderObject> leafRenderObject = CollectLeafRenderObjects();
        Assert.IsAssignableFrom<RenderConstrainedBox>(leafRenderObject[redView.ViewId]);
        Assert.IsNotType<RenderConstrainedBox>(leafRenderObject[greenView.ViewId]);

        // Move the child.
        tester.PumpWidget(
            new ViewCollection(
                views:
                [
                    new View(view: greenView, child: new ColoredBox(color: _green, child: globalKeyChild)),
                    new View(view: redView, child: new ColoredBox(color: _red)),
                ]),
            wrapWithView: false);

        Finds.Nothing(Find.Descendant(of: FindsColoredBox(_red), matching: Find.ByType<SizedBox>()));
        Finds.OneWidget(Find.Descendant(of: FindsColoredBox(_green), matching: Find.ByType<SizedBox>()));
        Assert.Equal(boxWithGlobalKey, tester.RenderObject<RenderObject>(Find.ByKey(globalKeyChild.Key!)));

        leafRenderObject = CollectLeafRenderObjects();
        Assert.IsNotType<RenderConstrainedBox>(leafRenderObject[redView.ViewId]);
        Assert.IsAssignableFrom<RenderConstrainedBox>(leafRenderObject[greenView.ViewId]);
    }

    [Fact(DisplayName = "Can move stuff out of a view that is going away, viewA -> ViewB")]
    public void CanMoveStuffOutOfAViewThatIsGoingAwayViewAViewB()
    {
        using var tester = new FrameworkDartTester();
        FlutterView greenView = tester.View;
        Key greenKey = new UniqueKey();
        FlutterView redView = FakeView.Create(tester.View);
        Key redKey = new UniqueKey();
        Widget globalKeyChild = new SizedBox(key: new LabeledGlobalKey<State>(null));

        tester.PumpWidget(
            new ViewCollection(
                views:
                [
                    new View(key: greenKey, view: greenView, child: new ColoredBox(color: _green)),
                    new View(key: redKey, view: redView, child: new ColoredBox(color: _red, child: globalKeyChild)),
                ]),
            wrapWithView: false);
        Finds.OneWidget(Find.Descendant(of: FindsColoredBox(_red), matching: Find.ByType<SizedBox>()));
        Finds.Nothing(Find.Descendant(of: FindsColoredBox(_green), matching: Find.ByType<SizedBox>()));
        RenderObject boxWithGlobalKey = tester.RenderObject<RenderObject>(Find.ByKey(globalKeyChild.Key!));

        // Move the child and remove its view.
        tester.PumpWidget(
            new ViewCollection(
                views:
                [
                    new View(
                        key: greenKey,
                        view: greenView,
                        child: new ColoredBox(color: _green, child: globalKeyChild)),
                ]),
            wrapWithView: false);

        Finds.Nothing(FindsColoredBox(_red));
        Finds.OneWidget(Find.Descendant(of: FindsColoredBox(_green), matching: Find.ByType<SizedBox>()));
        Assert.Equal(boxWithGlobalKey, tester.RenderObject<RenderObject>(Find.ByKey(globalKeyChild.Key!)));
    }

    [Fact(DisplayName = "Can move stuff out of a view that is going away, viewB -> ViewA")]
    public void CanMoveStuffOutOfAViewThatIsGoingAwayViewBViewA()
    {
        using var tester = new FrameworkDartTester();
        FlutterView greenView = tester.View;
        Key greenKey = new UniqueKey();
        FlutterView redView = FakeView.Create(tester.View);
        Key redKey = new UniqueKey();
        Widget globalKeyChild = new SizedBox(key: new LabeledGlobalKey<State>(null));

        tester.PumpWidget(
            new ViewCollection(
                views:
                [
                    new View(
                        key: greenKey,
                        view: greenView,
                        child: new ColoredBox(color: _green, child: globalKeyChild)),
                    new View(key: redKey, view: redView, child: new ColoredBox(color: _red)),
                ]),
            wrapWithView: false);
        Finds.OneWidget(Find.Descendant(of: FindsColoredBox(_green), matching: Find.ByType<SizedBox>()));
        Finds.Nothing(Find.Descendant(of: FindsColoredBox(_red), matching: Find.ByType<SizedBox>()));
        RenderObject boxWithGlobalKey = tester.RenderObject<RenderObject>(Find.ByKey(globalKeyChild.Key!));

        // Move the child and remove its view.
        tester.PumpWidget(
            new ViewCollection(
                views:
                [
                    new View(key: redKey, view: redView, child: new ColoredBox(color: _red, child: globalKeyChild)),
                ]),
            wrapWithView: false);

        Finds.Nothing(FindsColoredBox(_green));
        Finds.OneWidget(Find.Descendant(of: FindsColoredBox(_red), matching: Find.ByType<SizedBox>()));
        Assert.Equal(boxWithGlobalKey, tester.RenderObject<RenderObject>(Find.ByKey(globalKeyChild.Key!)));
    }

    [Fact(DisplayName = "Can move stuff out of a view that is moving itself, stuff ends up before view")]
    public void CanMoveStuffOutOfAViewThatIsMovingItselfStuffEndsUpBeforeView()
    {
        using var tester = new FrameworkDartTester();
        Key key1 = new UniqueKey();
        Key key2 = new UniqueKey();
        Key key3 = new UniqueKey();
        Key key4 = new UniqueKey();

        var viewKey = new LabeledGlobalKey<State>(null);
        var childKey = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new Column(
            children:
            [
                new SizedBox(key: key1),
                new ViewAnchor(
                    key: key2,
                    view: new View(
                        key: viewKey,
                        view: FakeView.Create(tester.View),
                        child: new SizedBox(child: new ColoredBox(key: childKey, color: _green))),
                    child: new SizedBox()),
                new ViewAnchor(key: key3, child: new SizedBox()),
                new SizedBox(key: key4),
            ]));

        tester.PumpWidget(new Column(
            children:
            [
                new SizedBox(key: key1, child: new ColoredBox(key: childKey, color: _green)),
                new ViewAnchor(key: key2, child: new SizedBox()),
                new ViewAnchor(
                    key: key3,
                    view: new View(key: viewKey, view: FakeView.Create(tester.View), child: new SizedBox()),
                    child: new SizedBox()),
                new SizedBox(key: key4),
            ]));

        tester.PumpWidget(new Column(
            children:
            [
                new SizedBox(key: key1),
                new ViewAnchor(
                    key: key2,
                    view: new View(
                        key: viewKey,
                        view: FakeView.Create(tester.View),
                        child: new SizedBox(child: new ColoredBox(key: childKey, color: _green))),
                    child: new SizedBox()),
                new ViewAnchor(key: key3, child: new SizedBox()),
                new SizedBox(key: key4),
            ]));
    }

    [Fact(DisplayName = "Can move stuff out of a view that is moving itself, stuff ends up after view")]
    public void CanMoveStuffOutOfAViewThatIsMovingItselfStuffEndsUpAfterView()
    {
        using var tester = new FrameworkDartTester();
        Key key1 = new UniqueKey();
        Key key2 = new UniqueKey();
        Key key3 = new UniqueKey();
        Key key4 = new UniqueKey();

        var viewKey = new LabeledGlobalKey<State>(null);
        var childKey = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new Column(
            children:
            [
                new SizedBox(key: key1),
                new ViewAnchor(
                    key: key2,
                    view: new View(
                        key: viewKey,
                        view: FakeView.Create(tester.View),
                        child: new SizedBox(child: new ColoredBox(key: childKey, color: _green))),
                    child: new SizedBox()),
                new ViewAnchor(key: key3, child: new SizedBox()),
                new SizedBox(key: key4),
            ]));

        tester.PumpWidget(new Column(
            children:
            [
                new SizedBox(key: key1),
                new ViewAnchor(key: key2, child: new SizedBox()),
                new ViewAnchor(
                    key: key3,
                    view: new View(key: viewKey, view: FakeView.Create(tester.View), child: new SizedBox()),
                    child: new SizedBox()),
                new SizedBox(key: key4, child: new ColoredBox(key: childKey, color: _green)),
            ]));

        tester.PumpWidget(new Column(
            children:
            [
                new SizedBox(key: key1),
                new ViewAnchor(
                    key: key2,
                    view: new View(
                        key: viewKey,
                        view: FakeView.Create(tester.View),
                        child: new SizedBox(child: new ColoredBox(key: childKey, color: _green))),
                    child: new SizedBox()),
                new ViewAnchor(key: key3, child: new SizedBox()),
                new SizedBox(key: key4),
            ]));
    }

    [Fact(DisplayName = "Can globalkey move down the tree from a view that is going away")]
    public void CanGlobalkeyMoveDownTheTreeFromAViewThatIsGoingAway()
    {
        using var tester = new FrameworkDartTester();
        FlutterView anchorView = FakeView.Create(tester.View);
        Widget globalKeyChild = new SizedBox(key: new LabeledGlobalKey<State>(null));

        tester.PumpWidget(new ColoredBox(
            color: _green,
            child: new ViewAnchor(
                view: new View(view: anchorView, child: new ColoredBox(color: _yellow, child: globalKeyChild)),
                child: new ColoredBox(color: _red))));

        Finds.OneWidget(FindsColoredBox(_green));
        Finds.OneWidget(FindsColoredBox(_yellow));
        Finds.OneWidget(Find.Descendant(of: FindsColoredBox(_yellow), matching: Find.ByType<SizedBox>()));
        Finds.OneWidget(FindsColoredBox(_red));
        Finds.Nothing(Find.Descendant(of: FindsColoredBox(_red), matching: Find.ByType<SizedBox>()));
        Finds.OneWidget(Find.ByType<SizedBox>());
        RenderObject boxWithGlobalKey = tester.RenderObject<RenderObject>(Find.ByKey(globalKeyChild.Key!));

        tester.PumpWidget(new ColoredBox(
            color: _green,
            child: new ViewAnchor(child: new ColoredBox(color: _red, child: globalKeyChild))));
        Finds.OneWidget(FindsColoredBox(_green));
        Finds.Nothing(FindsColoredBox(_yellow));
        Finds.Nothing(Find.Descendant(of: FindsColoredBox(_yellow), matching: Find.ByType<SizedBox>()));
        Finds.OneWidget(FindsColoredBox(_red));
        Finds.OneWidget(Find.Descendant(of: FindsColoredBox(_red), matching: Find.ByType<SizedBox>()));
        Finds.OneWidget(Find.ByType<SizedBox>());
        Assert.Equal(boxWithGlobalKey, tester.RenderObject<RenderObject>(Find.ByKey(globalKeyChild.Key!)));
    }

    [Fact(DisplayName = "RenderObjects are disposed when a view goes away from a ViewAnchor")]
    public void RenderObjectsAreDisposedWhenAViewGoesAwayFromAViewAnchor()
    {
        using var tester = new FrameworkDartTester();
        FlutterView anchorView = FakeView.Create(tester.View);

        tester.PumpWidget(new ColoredBox(
            color: _green,
            child: new ViewAnchor(
                view: new View(view: anchorView, child: new ColoredBox(color: _yellow)),
                child: new ColoredBox(color: _red))));

        RenderObject box = tester.RenderObject<RenderObject>(FindsColoredBox(_yellow));

        tester.PumpWidget(new ColoredBox(color: _green, child: new ViewAnchor(child: new ColoredBox(color: _red))));

        Assert.True(box.DebugDisposed);
    }

    [Fact(DisplayName = "RenderObjects are disposed when a view goes away from a ViewCollection")]
    public void RenderObjectsAreDisposedWhenAViewGoesAwayFromAViewCollection()
    {
        using var tester = new FrameworkDartTester();
        FlutterView redView = tester.View;
        FlutterView greenView = FakeView.Create(tester.View);

        tester.PumpWidget(
            new ViewCollection(
                views:
                [
                    new View(view: redView, child: new ColoredBox(color: _red)),
                    new View(view: greenView, child: new ColoredBox(color: _green)),
                ]),
            wrapWithView: false);

        Finds.OneWidget(FindsColoredBox(_green));
        Finds.OneWidget(FindsColoredBox(_red));
        RenderObject box = tester.RenderObject<RenderObject>(FindsColoredBox(_green));

        tester.PumpWidget(
            new ViewCollection(views: [new View(view: redView, child: new ColoredBox(color: _red))]),
            wrapWithView: false);

        Finds.Nothing(FindsColoredBox(_green));
        Finds.OneWidget(FindsColoredBox(_red));
        Assert.True(box.DebugDisposed);
    }

    [Fact(DisplayName = "View can be wrapped and unwrapped")]
    public void ViewCanBeWrappedAndUnwrapped()
    {
        using var tester = new FrameworkDartTester();
        Widget view = new View(view: tester.View, child: new SizedBox());

        tester.PumpWidget(view, wrapWithView: false);

        RenderObject renderView = tester.RenderObject<RenderObject>(Find.ByType<View>());
        RenderObject renderSizedBox = tester.RenderObject<RenderObject>(Find.ByType<SizedBox>());

        tester.PumpWidget(new ViewCollection(views: [view]), wrapWithView: false);

        Assert.Same(renderView, tester.RenderObject<RenderObject>(Find.ByType<View>()));
        Assert.Same(renderSizedBox, tester.RenderObject<RenderObject>(Find.ByType<SizedBox>()));

        tester.PumpWidget(view, wrapWithView: false);

        Assert.Same(renderView, tester.RenderObject<RenderObject>(Find.ByType<View>()));
        Assert.Same(renderSizedBox, tester.RenderObject<RenderObject>(Find.ByType<SizedBox>()));
    }

    [Fact(DisplayName = "ViewAnchor with View can be wrapped and unwrapped")]
    public void ViewAnchorWithViewCanBeWrappedAndUnwrapped()
    {
        using var tester = new FrameworkDartTester();
        Widget viewAnchor = new ViewAnchor(
            view: new View(view: FakeView.Create(tester.View), child: new SizedBox()),
            child: new ColoredBox(color: _green));

        tester.PumpWidget(viewAnchor);

        List<RenderObject> renderViews = tester.RenderObjectList<RenderObject>(Find.ByType<View>()).ToList();
        RenderObject renderSizedBox = tester.RenderObject<RenderObject>(Find.ByType<SizedBox>());

        tester.PumpWidget(new ColoredBox(color: _yellow, child: viewAnchor));

        Assert.Equal(renderViews, tester.RenderObjectList<RenderObject>(Find.ByType<View>()));
        Assert.Same(renderSizedBox, tester.RenderObject<RenderObject>(Find.ByType<SizedBox>()));

        tester.PumpWidget(viewAnchor);

        Assert.Equal(renderViews, tester.RenderObjectList<RenderObject>(Find.ByType<View>()));
        Assert.Same(renderSizedBox, tester.RenderObject<RenderObject>(Find.ByType<SizedBox>()));
    }

    [DebugOnlyFact(DisplayName = "Moving a View keeps its semantics tree stable")]
    public void MovingAViewKeepsItsSemanticsTreeStable()
    {
        using var tester = new FrameworkDartTester();
        Widget view = new View(
            view: tester.View,
            child: new Semantics(textDirection: TextDirection.Ltr, label: "Hello", child: new SizedBox()));
        tester.PumpWidget(view, wrapWithView: false);

        RenderObject renderSemantics = tester.RenderObject<RenderObject>(Find.BySemanticsLabel("Hello"));
        SemanticsNode semantics = tester.GetSemantics(Find.BySemanticsLabel("Hello"));
        Assert.Equal(1, semantics.Id);
        Assert.Same(semantics, renderSemantics.DebugSemantics);

        tester.PumpWidget(new ViewCollection(views: [view]), wrapWithView: false);

        RenderObject renderSemanticsAfterMove = tester.RenderObject<RenderObject>(Find.BySemanticsLabel("Hello"));
        SemanticsNode semanticsAfterMove = tester.GetSemantics(Find.BySemanticsLabel("Hello"));
        Assert.Same(renderSemantics, renderSemanticsAfterMove);
        Assert.Equal(1, semanticsAfterMove.Id);
        Assert.Same(semantics, semanticsAfterMove);
    }

    private static Finder FindsColoredBox(Color color)
    {
        return Find.ByWidgetPredicate(widget => widget is ColoredBox box && box.Color == color);
    }

    private static string TakeErrorMessage(FrameworkDartTester tester) =>
        Assert.IsType<FlutterError>(tester.TakeException()).Message;
}
