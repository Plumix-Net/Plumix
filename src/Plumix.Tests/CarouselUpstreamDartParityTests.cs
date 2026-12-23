using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/carousel_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class CarouselUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "CarouselView defaults")]
    public void CarouselViewDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        ColorScheme colorScheme = theme.ColorScheme;

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new CarouselView(
                itemExtent: 200,
                children: Enumerable.Range(0, 10)
                    .Select<int, Widget>(index =>
                    {
                        return new Center(child: new Text($"Item {index}"));
                    })
                    .ToList()))));

        Finder carouselViewMaterial = Find.Descendant(
            of: Find.ByType<CarouselView>(),
            matching: Find.ByType<Material.Material>()).First;

        Material.Material material = tester.Widget<Material.Material>(carouselViewMaterial);
        Assert.Equal(Clip.AntiAlias, material.ClipBehavior);
        Assert.Equal(colorScheme.Surface, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(28.0))),
            material.Shape);
    }

    [Fact(DisplayName = "CarouselView items customization")]
    public void CarouselViewItemsCustomization()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key = new UniqueKey();
        var theme = new ThemeData();

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new CarouselView(
                padding: EdgeInsets.All(20.0),
                backgroundColor: MaterialColors.Amber,
                elevation: 10.0,
                shape: new StadiumBorder(),
                overlayColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Pressed))
                    {
                        return MaterialColors.Yellow;
                    }
                    if (states.Contains(WidgetState.Hovered))
                    {
                        return MaterialColors.Red;
                    }
                    if (states.Contains(WidgetState.Focused))
                    {
                        return MaterialColors.Purple;
                    }
                    return null;
                }),
                itemExtent: 200,
                children: Enumerable.Range(0, 10)
                    .Select<int, Widget>(index =>
                    {
                        if (index == 0)
                        {
                            return new Center(key: key, child: new Center(child: new Text($"Item {index}")));
                        }
                        return new Center(child: new Text($"Item {index}"));
                    })
                    .ToList()))));

        Finder carouselViewMaterial = Find.Descendant(
            of: Find.ByType<CarouselView>(),
            matching: Find.ByType<Material.Material>()).First;

        Assert.Equal(200 - 20 - 20, tester.GetSize(carouselViewMaterial).Width); // Padding is 20 on both side.
        Material.Material material = tester.Widget<Material.Material>(carouselViewMaterial);
        Assert.Equal(MaterialColors.Amber, material.Color);
        Assert.Equal(10.0, material.Elevation);
        Assert.Equal(new StadiumBorder(), material.Shape);

        RenderObject inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);

        // On hovered.
        TestGesture gesture = HoverPointerOverCarouselItem(tester, key);
        tester.PumpAndSettle();
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Rect(color: MaterialColors.Red.WithOpacity(1.0)));

        // On pressed.
        tester.PumpAndSettle();
        gesture.Down(tester.GetCenter(Find.ByKey(key)));
        tester.PumpAndSettle();
        inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        PaintAssert.Paints(
            inkFeatures,
            PaintPattern.Paints
                .Rect()
                .Rect(color: MaterialColors.Yellow.WithOpacity(1.0)));

        tester.PumpAndSettle();
        gesture.Up();
        gesture.RemovePointer();

        // On focused.
        Element inkWellElement = tester.Element(Find.Descendant(
            of: carouselViewMaterial,
            matching: Find.ByType<InkWell>()));
        Assert.IsAssignableFrom<InkWell>(inkWellElement.Widget);
        var inkWell = ((InkWell)inkWellElement.Widget);

        WidgetState state = WidgetState.Focused;

        // Check overlay color in focused state.
        Assert.Equal(MaterialColors.Purple, inkWell.OverlayColor?.Resolve(new HashSet<WidgetState> { state }));
    }

    [Fact(DisplayName = "CarouselView respects onTap")]
    public void CarouselViewRespectsOnTap()
    {
        using FrameworkDartTester tester = CreateTester();
        var keys = Enumerable.Range(0, 10)
            .Select<int, Key>(_ => new UniqueKey())
            .ToList();
        var theme = new ThemeData();
        int tapIndex = 0;

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new CarouselView(
                itemExtent: 50,
                onTap: index =>
                {
                    tapIndex = index;
                },
                children: Enumerable.Range(0, 10)
                    .Select<int, Widget>(index =>
                    {
                        return new Center(key: keys[index], child: new Text($"Item {index}"));
                    })
                    .ToList()))));

        Finder item1 = Find.ByKey(keys[1]);
        tester.Tap(Find.Ancestor(of: item1, matching: Find.ByType<Stack>()));
        tester.Pump();
        Assert.Equal(1, tapIndex);

        Finder item2 = Find.ByKey(keys[2]);
        tester.Tap(Find.Ancestor(of: item2, matching: Find.ByType<Stack>()));
        tester.Pump();
        Assert.Equal(2, tapIndex);
    }

    [Fact(DisplayName = "CarouselView layout (Uncontained layout)")]
    public void CarouselViewLayoutUncontainedLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CarouselView(
            itemExtent: 250,
            children: Enumerable.Range(0, 10)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));

        Size viewportSize = MediaQuery.SizeOf(tester.Element(Find.ByType<CarouselView>()));
        Assert.Equal(new Size(800, 600), viewportSize);

        Finds.OneWidget(Find.Text("Item 0"));
        Rect rect0 = tester.GetRect(GetItem(0));
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 250.0, 600.0), rect0);

        Finds.OneWidget(Find.Text("Item 1"));
        Rect rect1 = tester.GetRect(GetItem(1));
        Assert.Equal(Rect.FromLTRB(250.0, 0.0, 500.0, 600.0), rect1);

        Finds.OneWidget(Find.Text("Item 2"));
        Rect rect2 = tester.GetRect(GetItem(2));
        Assert.Equal(Rect.FromLTRB(500.0, 0.0, 750.0, 600.0), rect2);

        Finds.OneWidget(Find.Text("Item 3"));
        Rect rect3 = tester.GetRect(GetItem(3));
        Assert.Equal(Rect.FromLTRB(750.0, 0.0, 800.0, 600.0), rect3);

        Finds.Nothing(Find.Text("Item 4"));
    }

    [Fact(DisplayName = "CarouselView.weighted layout")]
    public void CarouselViewWeightedLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildCarouselView(List<int> weights)
        {
            return new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
                flexWeights: weights,
                children: Enumerable.Range(0, 10)
                    .Select<int, Widget>(index =>
                    {
                        return new Center(child: new Text($"Item {index}"));
                    })
                    .ToList())));
        }

        tester.PumpWidget(BuildCarouselView(weights: [4, 3, 2, 1]));

        Size viewportSize = MediaQuery.Of(tester.Element(Find.ByType<CarouselView>())).Size;
        Assert.Equal(new Size(800, 600), viewportSize);

        Finds.OneWidget(Find.Text("Item 0"));
        Rect rect0 = tester.GetRect(GetItem(0));
        // Item width is 4/10 of the viewport.
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 320.0, 600.0), rect0);

        Finds.OneWidget(Find.Text("Item 1"));
        Rect rect1 = tester.GetRect(GetItem(1));
        // Item width is 3/10 of the viewport.
        Assert.Equal(Rect.FromLTRB(320.0, 0.0, 560.0, 600.0), rect1);

        Finds.OneWidget(Find.Text("Item 2"));
        Rect rect2 = tester.GetRect(GetItem(2));
        // Item width is 2/10 of the viewport.
        Assert.Equal(Rect.FromLTRB(560.0, 0.0, 720.0, 600.0), rect2);

        Finds.OneWidget(Find.Text("Item 3"));
        Rect rect3 = tester.GetRect(GetItem(3));
        // Item width is 1/10 of the viewport.
        Assert.Equal(Rect.FromLTRB(720.0, 0.0, 800.0, 600.0), rect3);

        Finds.Nothing(Find.Text("Item 4"));

        // Test shorter weight list.
        tester.PumpWidget(BuildCarouselView(weights: [7, 1]));
        tester.PumpAndSettle();
        Assert.Equal(new Size(800, 600), viewportSize);

        Finds.OneWidget(Find.Text("Item 0"));
        rect0 = tester.GetRect(GetItem(0));
        // Item width is 7/8 of the viewport.
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 700.0, 600.0), rect0);

        Finds.OneWidget(Find.Text("Item 1"));
        rect1 = tester.GetRect(GetItem(1));
        // Item width is 1/8 of the viewport.
        Assert.Equal(Rect.FromLTRB(700.0, 0.0, 800.0, 600.0), rect1);

        Finds.Nothing(Find.Text("Item 2"));
    }

    [Fact(DisplayName = "CarouselController initialItem")]
    public void CarouselControllerInitialItem()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new CarouselController(initialItem: 5);
        AddTearDown(controller.Dispose);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CarouselView(
            controller: controller,
            itemExtent: 400,
            children: Enumerable.Range(0, 10)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));

        Size viewportSize = MediaQuery.SizeOf(tester.Element(Find.ByType<CarouselView>()));
        Assert.Equal(new Size(800, 600), viewportSize);

        Finds.OneWidget(Find.Text("Item 5"));
        Rect rect5 = tester.GetRect(GetItem(5));
        // Item width is 400.
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 400.0, 600.0), rect5);

        Finds.OneWidget(Find.Text("Item 6"));
        Rect rect6 = tester.GetRect(GetItem(6));
        // Item width is 400.
        Assert.Equal(Rect.FromLTRB(400.0, 0.0, 800.0, 600.0), rect6);

        Finds.Nothing(Find.Text("Item 4"));
        Finds.Nothing(Find.Text("Item 7"));
    }

    [Fact(DisplayName = "CarouselView.weighted respects CarouselController.initialItem")]
    public void CarouselViewWeightedRespectsCarouselControllerInitialItem()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new CarouselController(initialItem: 5);
        AddTearDown(controller.Dispose);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
            controller: controller,
            flexWeights: [7, 1],
            children: Enumerable.Range(0, 10)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));

        Size viewportSize = MediaQuery.Of(tester.Element(Find.ByType<CarouselView>())).Size;
        Assert.Equal(new Size(800, 600), viewportSize);

        Finds.OneWidget(Find.Text("Item 5"));
        Rect rect5 = tester.GetRect(GetItem(5));
        // Item width is 7/8 of the viewport.
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 700.0, 600.0), rect5);

        Finds.OneWidget(Find.Text("Item 6"));
        Rect rect6 = tester.GetRect(GetItem(6));
        // Item width is 1/8 of the viewport.
        Assert.Equal(Rect.FromLTRB(700.0, 0.0, 800.0, 600.0), rect6);

        Finds.Nothing(Find.Text("Item 4"));
        Finds.Nothing(Find.Text("Item 7"));
    }

    [Fact(DisplayName = "The initialItem should be the first item with expanded size(max extent)")]
    public void TheInitialItemShouldBeTheFirstItemWithExpandedSizeMaxExtent()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new CarouselController(initialItem: 5);
        AddTearDown(controller.Dispose);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
            controller: controller,
            flexWeights: [1, 8, 1],
            children: Enumerable.Range(0, 10)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));

        Size viewportSize = MediaQuery.Of(tester.Element(Find.ByType<CarouselView>())).Size;
        Assert.Equal(new Size(800, 600), viewportSize);

        // Item 5 should have be the expanded item.
        Finds.OneWidget(Find.Text("Item 5"));
        Rect rect5 = tester.GetRect(GetItem(5));
        // Item width is 8/10 of the viewport.
        Assert.Equal(Rect.FromLTRB(80.0, 0.0, 720.0, 600.0), rect5);

        Finds.OneWidget(Find.Text("Item 6"));
        Rect rect6 = tester.GetRect(GetItem(6));
        // Item width is 1/10 of the viewport.
        Assert.Equal(Rect.FromLTRB(720.0, 0.0, 800.0, 600.0), rect6);

        Finds.OneWidget(Find.Text("Item 4"));
        Rect rect4 = tester.GetRect(GetItem(4));
        // Item width is 1/10 of the viewport.
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 80.0, 600.0), rect4);

        Finds.Nothing(Find.Text("Item 7"));
    }

    [Fact(DisplayName = "CarouselView respects itemSnapping")]
    public void CarouselViewRespectsItemSnapping()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CarouselView(
            itemSnapping: true,
            itemExtent: 300,
            children: Enumerable.Range(0, 10)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));

        void CheckOriginalExpectations()
        {
            Finds.OneWidget(GetItem(0));
            Finds.OneWidget(GetItem(1));
            Finds.OneWidget(GetItem(2));
            Finds.Nothing(GetItem(3));
        }

        CheckOriginalExpectations();

        // Snap back to the original item.
        tester.Drag(GetItem(0), new Offset(-150.0, 0));
        tester.PumpAndSettle();

        CheckOriginalExpectations();

        // Snap back to the original item.
        tester.Drag(GetItem(0), new Offset(100, 0));
        tester.PumpAndSettle();

        CheckOriginalExpectations();

        // Snap to the next item.
        tester.Drag(GetItem(0), new Offset(-200.0, 0));
        tester.PumpAndSettle();

        Finds.Nothing(GetItem(0));
        Finds.OneWidget(GetItem(1));
        Finds.OneWidget(GetItem(2));
        Finds.OneWidget(GetItem(3));
    }

    [Fact(DisplayName = "CarouselView.weighted respects itemSnapping")]
    public void CarouselViewWeightedRespectsItemSnapping()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
            itemSnapping: true,
            consumeMaxWeight: false,
            flexWeights: [1, 7],
            children: Enumerable.Range(0, 10)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));

        void CheckOriginalExpectations()
        {
            Finds.OneWidget(GetItem(0));
            Finds.OneWidget(GetItem(1));
            Finds.Nothing(GetItem(2));
        }

        CheckOriginalExpectations();

        // Snap back to the original item.
        tester.Drag(GetItem(0), new Offset(-20.0, 0));
        tester.PumpAndSettle();

        CheckOriginalExpectations();

        // Snap back to the original item.
        tester.Drag(GetItem(0), new Offset(50, 0));
        tester.PumpAndSettle();

        CheckOriginalExpectations();

        // Snap to the next item.
        tester.Drag(GetItem(0), new Offset(-70.0, 0));
        tester.PumpAndSettle();

        Finds.Nothing(GetItem(0));
        Finds.OneWidget(GetItem(1));
        Finds.OneWidget(GetItem(2));
        Finds.Nothing(GetItem(3));
    }

    [Fact(DisplayName = "CarouselView respect itemSnapping when fling")]
    public void CarouselViewRespectItemSnappingWhenFling()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CarouselView(
            itemSnapping: true,
            itemExtent: 300,
            children: Enumerable.Range(0, 10)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));

        // Show item 0, 1, and 2.
        Finds.OneWidget(GetItem(0));
        Finds.OneWidget(GetItem(1));
        Finds.OneWidget(GetItem(2));
        Finds.Nothing(GetItem(3));

        // Snap to the next item. Show item 1, 2 and 3.
        tester.Fling(GetItem(0), new Offset(-100.0, 0), 800);
        tester.PumpAndSettle();

        Finds.Nothing(GetItem(0));
        Finds.OneWidget(GetItem(1));
        Finds.OneWidget(GetItem(2));
        Finds.OneWidget(GetItem(3));
        Finds.Nothing(GetItem(4));

        // Snap to the next item. Show item 2, 3 and 4.
        tester.Fling(GetItem(1), new Offset(-100.0, 0), 800);
        tester.PumpAndSettle();

        Finds.Nothing(GetItem(0));
        Finds.Nothing(GetItem(1));
        Finds.OneWidget(GetItem(2));
        Finds.OneWidget(GetItem(3));
        Finds.OneWidget(GetItem(4));
        Finds.Nothing(GetItem(5));

        // Fling back to the previous item. Show item 1, 2 and 3.
        tester.Fling(GetItem(2), new Offset(100, 0), 800);
        tester.PumpAndSettle();

        Finds.OneWidget(GetItem(1));
        Finds.OneWidget(GetItem(2));
        Finds.OneWidget(GetItem(3));
        Finds.Nothing(GetItem(4));
    }

    [Fact(DisplayName = "CarouselView.weighted respect itemSnapping when fling")]
    public void CarouselViewWeightedRespectItemSnappingWhenFling()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
            itemSnapping: true,
            consumeMaxWeight: false,
            flexWeights: [1, 8, 1],
            children: Enumerable.Range(0, 10)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"{index}"));
                })
                .ToList()))));
        tester.PumpAndSettle();

        Finder GetItem(int index) =>
            Find.Descendant(
                of: Find.ByType<CarouselView>(),
                matching: Find.Ancestor(of: Find.Text($"{index}"), matching: Find.ByType<Padding>()));

        // Show item 0, 1, and 2.
        Finds.OneWidget(GetItem(0));
        Finds.OneWidget(GetItem(1));
        Finds.OneWidget(GetItem(2));
        Finds.Nothing(GetItem(3));

        // Should snap to item 2 because of a long drag(-100). Show item 2, 3 and 4.
        tester.Fling(GetItem(0), new Offset(-100.0, 0), 800);
        tester.PumpAndSettle();

        Finds.Nothing(GetItem(0));
        Finds.Nothing(GetItem(1));
        Finds.OneWidget(GetItem(2));
        Finds.OneWidget(GetItem(3));
        Finds.OneWidget(GetItem(4));

        // Fling to the next item (item 3). Show item 3, 4 and 5.
        tester.Fling(GetItem(2), new Offset(-50.0, 0), 800);
        tester.PumpAndSettle();

        Finds.Nothing(GetItem(2));
        Finds.OneWidget(GetItem(3));
        Finds.OneWidget(GetItem(4));
        Finds.OneWidget(GetItem(5));

        // Fling back to the previous item. Show item 2, 3 and 4.
        tester.Fling(GetItem(3), new Offset(50, 0), 800);
        tester.PumpAndSettle();

        Finds.OneWidget(GetItem(2));
        Finds.OneWidget(GetItem(3));
        Finds.OneWidget(GetItem(4));
        Finds.Nothing(GetItem(5));
    }

    [Fact(DisplayName = "CarouselView respects scrollingDirection: Axis.vertical")]
    public void CarouselViewRespectsScrollingDirectionAxisVertical()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CarouselView(
            itemExtent: 200,
            padding: EdgeInsets.Zero,
            scrollDirection: Axis.Vertical,
            children: Enumerable.Range(0, 10)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));
        tester.PumpAndSettle();

        Finds.OneWidget(GetItem(0));
        Finds.OneWidget(GetItem(1));
        Finds.OneWidget(GetItem(2));
        Finds.Nothing(GetItem(3));
        Rect rect0 = tester.GetRect(GetItem(0));
        // Item width is 200 of the viewport.
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 800.0, 200.0), rect0);

        // Simulate a scroll up
        tester.Drag(Find.ByType<CarouselView>(), new Offset(0, -200.0), kind: PointerDeviceKind.Trackpad);
        tester.PumpAndSettle();
        Finds.Nothing(GetItem(0));
        Finds.OneWidget(GetItem(3));
    }

    [Fact(DisplayName = "CarouselView.weighted respects scrollingDirection: Axis.vertical")]
    public void CarouselViewWeightedRespectsScrollingDirectionAxisVertical()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
            flexWeights: [3, 2, 1],
            padding: EdgeInsets.Zero,
            scrollDirection: Axis.Vertical,
            children: Enumerable.Range(0, 10)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));
        tester.PumpAndSettle();

        Finds.OneWidget(GetItem(0));
        Finds.OneWidget(GetItem(1));
        Finds.OneWidget(GetItem(2));
        Finds.Nothing(GetItem(3));
        Rect rect0 = tester.GetRect(GetItem(0));
        // Item width is 3/6 of the viewport.
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 800.0, 300.0), rect0);

        // Simulate a scroll up
        tester.Drag(Find.ByType<CarouselView>(), new Offset(0, -300.0), kind: PointerDeviceKind.Trackpad);
        tester.PumpAndSettle();
        Finds.Nothing(GetItem(0));
        Finds.OneWidget(GetItem(3));
    }

    [Fact(DisplayName = "CarouselView.weighted respects scrollingDirection: Axis.vertical + itemSnapping: true")]
    public void CarouselViewWeightedRespectsScrollingDirectionAxisVerticalItemSnappingTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
            itemSnapping: true,
            flexWeights: [3, 2, 1],
            scrollDirection: Axis.Vertical,
            children: Enumerable.Range(0, 10)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));
        tester.PumpAndSettle();

        Finds.OneWidget(GetItem(0));
        Finds.OneWidget(GetItem(1));
        Finds.OneWidget(GetItem(2));
        Finds.Nothing(GetItem(3));
        Rect rect0 = tester.GetRect(GetItem(0));
        // Item width is 3/6 of the viewport.
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 800.0, 300.0), rect0);

        // Simulate a scroll up but less than half of the leading item, the leading
        // item should go back to the original position because itemSnapping is set
        // to true.
        tester.Drag(Find.ByType<CarouselView>(), new Offset(0, -149.0), kind: PointerDeviceKind.Trackpad);
        tester.PumpAndSettle();
        Finds.OneWidget(GetItem(0));
        Finds.OneWidget(GetItem(1));
        Finds.OneWidget(GetItem(2));
        Finds.Nothing(GetItem(3));

        // Simulate a scroll up more than half of the leading item, the leading
        // item continue to scrolling and will disappear when animation ends because
        // itemSnapping is set to true.
        tester.Drag(Find.ByType<CarouselView>(), new Offset(0, -151.0), kind: PointerDeviceKind.Trackpad);
        tester.PumpAndSettle();
        Finds.Nothing(GetItem(0));
        Finds.OneWidget(GetItem(3));
    }

    [Fact(DisplayName = "CarouselView respects reverse")]
    public void CarouselViewRespectsReverse()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CarouselView(
            itemExtent: 200,
            reverse: true,
            children: Enumerable.Range(0, 10)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));
        tester.PumpAndSettle();

        Finds.OneWidget(GetItem(0));
        Rect rect0 = tester.GetRect(GetItem(0));
        // Item 0 should be placed on the end of the screen.
        Assert.Equal(Rect.FromLTRB(600.0, 0.0, 800.0, 600.0), rect0);

        Finds.OneWidget(GetItem(1));
        Rect rect1 = tester.GetRect(GetItem(1));
        // Item 1 should be placed before item 0.
        Assert.Equal(Rect.FromLTRB(400.0, 0.0, 600.0, 600.0), rect1);

        Finds.OneWidget(GetItem(2));
        Rect rect2 = tester.GetRect(GetItem(2));
        // Item 2 should be placed before item 1.
        Assert.Equal(Rect.FromLTRB(200.0, 0.0, 400.0, 600.0), rect2);

        Finds.OneWidget(GetItem(3));
        Rect rect3 = tester.GetRect(GetItem(3));
        // Item 3 should be placed before item 2.
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 200.0, 600.0), rect3);
    }

    [Fact(DisplayName = "CarouselView.weighted respects reverse")]
    public void CarouselViewWeightedRespectsReverse()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
            flexWeights: [4, 3, 2, 1],
            reverse: true,
            children: Enumerable.Range(0, 10)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));
        tester.PumpAndSettle();

        Finds.OneWidget(GetItem(0));
        Rect rect0 = tester.GetRect(GetItem(0));
        // Item 0 should be placed on the end of the screen.
        int item0Width = 80 * 4;
        Assert.Equal(Rect.FromLTRB(800.0 - item0Width, 0.0, 800.0, 600.0), rect0);

        Finds.OneWidget(GetItem(1));
        Rect rect1 = tester.GetRect(GetItem(1));
        // Item 1 should be placed before item 0.
        int item1Width = 80 * 3;
        Assert.Equal(Rect.FromLTRB(800.0 - item0Width - item1Width, 0.0, 800.0 - item0Width, 600.0), rect1);

        Finds.OneWidget(GetItem(2));
        Rect rect2 = tester.GetRect(GetItem(2));
        // Item 2 should be placed before item 1.
        int item2Width = 80 * 2;
        Assert.Equal(
            Rect.FromLTRB(800.0 - item0Width - item1Width - item2Width, 0.0, 800.0 - item0Width - item1Width, 600.0),
            rect2);

        Finds.OneWidget(GetItem(3));
        Rect rect3 = tester.GetRect(GetItem(3));
        // Item 3 should be placed before item 2.
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 800.0 - item0Width - item1Width - item2Width, 600.0), rect3);
    }

    [Fact(DisplayName = "CarouselView.weighted respects reverse + vertical scroll direction")]
    public void CarouselViewWeightedRespectsReverseVerticalScrollDirection()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
            reverse: true,
            flexWeights: [4, 3, 2, 1],
            scrollDirection: Axis.Vertical,
            children: Enumerable.Range(0, 10)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));
        tester.PumpAndSettle();

        Finds.OneWidget(GetItem(0));
        Rect rect0 = tester.GetRect(GetItem(0));
        // Item 0 should be placed on the end of the screen.
        int item0Height = 60 * 4;
        Assert.Equal(Rect.FromLTRB(0.0, 600.0 - item0Height, 800.0, 600.0), rect0);

        Finds.OneWidget(GetItem(1));
        Rect rect1 = tester.GetRect(GetItem(1));
        // Item 1 should be placed before item 0.
        int item1Height = 60 * 3;
        Assert.Equal(Rect.FromLTRB(0.0, 600.0 - item0Height - item1Height, 800.0, 600.0 - item0Height), rect1);

        Finds.OneWidget(GetItem(2));
        Rect rect2 = tester.GetRect(GetItem(2));
        // Item 2 should be placed before item 1.
        int item2Height = 60 * 2;
        Assert.Equal(
            Rect.FromLTRB(
                0.0,
                600.0 - item0Height - item1Height - item2Height,
                800.0,
                600.0 - item0Height - item1Height),
            rect2);

        Finds.OneWidget(GetItem(3));
        Rect rect3 = tester.GetRect(GetItem(3));
        // Item 3 should be placed before item 2.
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 800.0, 600.0 - item0Height - item1Height - item2Height), rect3);
    }

    [Fact(DisplayName = "CarouselView.weighted respects reverse + vertical scroll direction + itemSnapping")]
    public void CarouselViewWeightedRespectsReverseVerticalScrollDirectionItemSnapping()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
            reverse: true,
            flexWeights: [4, 3, 2, 1],
            scrollDirection: Axis.Vertical,
            itemSnapping: true,
            children: Enumerable.Range(0, 10)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));
        tester.PumpAndSettle();

        Finds.OneWidget(GetItem(0));
        Finds.OneWidget(GetItem(1));
        Finds.OneWidget(GetItem(2));
        Finds.OneWidget(GetItem(3));
        Finds.Nothing(GetItem(4));
        Rect rect0 = tester.GetRect(GetItem(0));
        // Item height is 4/10 of the viewport.
        Assert.Equal(Rect.FromLTRB(0.0, 360.0, 800.0, 600.0), rect0);

        // Simulate a scroll down but less than half of the leading item, the leading
        // item should go back to the original position because itemSnapping is set
        // to true.
        tester.Drag(Find.ByType<CarouselView>(), new Offset(0, 240 / 2.0 - 1), kind: PointerDeviceKind.Trackpad);
        tester.PumpAndSettle();
        Finds.OneWidget(GetItem(0));
        Finds.OneWidget(GetItem(1));
        Finds.OneWidget(GetItem(2));
        Finds.OneWidget(GetItem(3));
        Finds.Nothing(GetItem(4));

        // Simulate a scroll down more than half of the leading item, the leading
        // item continue to scrolling and will disappear when animation ends because
        // itemSnapping is set to true.
        tester.Drag(Find.ByType<CarouselView>(), new Offset(0, 240 / 2.0 + 1), kind: PointerDeviceKind.Trackpad);
        tester.PumpAndSettle();
        Finds.Nothing(GetItem(0));
        Finds.OneWidget(GetItem(4));
    }

    [Fact(DisplayName = "CarouselView.weighted respects consumeMaxWeight")]
    public void CarouselViewWeightedRespectsConsumeMaxWeight()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
            flexWeights: [1, 2, 4, 2, 1],
            itemSnapping: true,
            children: Enumerable.Range(0, 10)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));

        // The initial item is item 0. To make sure the layout stays the same, the
        // first item should be placed at the middle of the screen and there are some
        // white space as if there are two more shinked items before the first item.
        Rect rect0 = tester.GetRect(GetItem(0));
        Assert.Equal(Rect.FromLTRB(240.0, 0.0, 560.0, 600.0), rect0);

        for (int i = 0; i < 7; i++)
        {
            tester.Drag(Find.ByType<CarouselView>(), new Offset(-80.0, 0.0));
            tester.PumpAndSettle();
        }

        // After scrolling the carousel 7 times, the last item(item 9) should be on
        // the end of the screen.
        Finds.OneWidget(GetItem(9));
        Assert.Equal(Rect.FromLTRB(720.0, 0.0, 800.0, 600.0), tester.GetRect(GetItem(9)));

        // Keep snapping twice. Item 9 should be fully expanded to the max size.
        for (int i = 0; i < 2; i++)
        {
            tester.Drag(Find.ByType<CarouselView>(), new Offset(-80.0, 0.0));
            tester.PumpAndSettle();
        }
        Finds.OneWidget(GetItem(9));
        Assert.Equal(Rect.FromLTRB(240.0, 0.0, 560.0, 600.0), tester.GetRect(GetItem(9)));
    }

    [Fact(DisplayName = "The initialItem stays when the flexWeights is updated")]
    public void TheInitialItemStaysWhenTheFlexWeightsIsUpdated()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new CarouselController(initialItem: 3);
        AddTearDown(controller.Dispose);

        Widget BuildCarousel(List<int> flexWeights)
        {
            return new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
                controller: controller,
                flexWeights: flexWeights,
                itemSnapping: true,
                children: Enumerable.Range(0, 20)
                    .Select<int, Widget>(index =>
                    {
                        return new Center(child: new Text($"Item {index}"));
                    })
                    .ToList())));
        }

        tester.PumpWidget(BuildCarousel([1, 1, 6, 1, 1]));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Item 0"));
        for (int i = 1; i <= 5; i++)
        {
            Finds.OneWidget(Find.Text($"Item {i}"));
        }
        Rect rect3 = tester.GetRect(GetItem(3));
        Assert.Equal(400.0, rect3.Center.Dx);
        Assert.Equal(300.0, rect3.Center.Dy);

        Finds.Nothing(Find.Text("Item 6"));

        tester.PumpWidget(BuildCarousel([7, 1]));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Item 2"));
        Finds.OneWidget(Find.Text("Item 3"));
        Finds.OneWidget(Find.Text("Item 4"));
        Finds.Nothing(Find.Text("Item 5"));

        rect3 = tester.GetRect(GetItem(3));
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 700.0, 600.0), rect3);
        Rect rect4 = tester.GetRect(GetItem(4));
        Assert.Equal(Rect.FromLTRB(700.0, 0.0, 800.0, 600.0), rect4);
    }

    [Fact(DisplayName = "The item that currently occupies max weight stays when the flexWeights is updated")]
    public void TheItemThatCurrentlyOccupiesMaxWeightStaysWhenTheFlexWeightsIsUpdated()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new CarouselController(initialItem: 3);
        AddTearDown(controller.Dispose);

        Widget BuildCarousel(List<int> flexWeights)
        {
            return new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
                controller: controller,
                flexWeights: flexWeights,
                itemSnapping: true,
                children: Enumerable.Range(0, 20)
                    .Select<int, Widget>(index =>
                    {
                        return new Center(child: new Text($"Item {index}"));
                    })
                    .ToList())));
        }

        tester.PumpWidget(BuildCarousel([1, 1, 6, 1, 1]));
        tester.PumpAndSettle();
        // Item 3 is centered.
        Rect rect3 = tester.GetRect(GetItem(3));
        Assert.Equal(400.0, rect3.Center.Dx);
        Assert.Equal(300.0, rect3.Center.Dy);

        // Simulate scroll to right and show item 4 to be the centered max item.
        tester.Drag(Find.ByType<CarouselView>(), new Offset(-80.0, 0.0));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Item 1"));
        for (int i = 2; i <= 6; i++)
        {
            Finds.OneWidget(Find.Text($"Item {i}"));
        }
        Rect rect4 = tester.GetRect(GetItem(4));
        Assert.Equal(400.0, rect4.Center.Dx);
        Assert.Equal(300.0, rect4.Center.Dy);

        tester.PumpWidget(BuildCarousel([7, 1]));
        tester.PumpAndSettle();

        rect4 = tester.GetRect(GetItem(4));
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 700.0, 600.0), rect4);
        Rect rect5 = tester.GetRect(GetItem(5));
        Assert.Equal(Rect.FromLTRB(700.0, 0.0, 800.0, 600.0), rect5);
    }

    [Fact(DisplayName = "The initialItem stays when the itemExtent is updated")]
    public void TheInitialItemStaysWhenTheItemExtentIsUpdated()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new CarouselController(initialItem: 3);
        AddTearDown(controller.Dispose);

        Widget BuildCarousel(double itemExtent)
        {
            return new MaterialApp(home: new Scaffold(body: new CarouselView(
                controller: controller,
                itemExtent: itemExtent,
                itemSnapping: true,
                children: Enumerable.Range(0, 20)
                    .Select<int, Widget>(index =>
                    {
                        return new Center(child: new Text($"Item {index}"));
                    })
                    .ToList())));
        }

        tester.PumpWidget(BuildCarousel(234.0));
        tester.PumpAndSettle();

        Offset rect3BottomRight = tester.GetRect(GetItem(3)).BottomRight;
        Assert.Equal(234.0, rect3BottomRight.Dx);
        Assert.Equal(600.0, rect3BottomRight.Dy);

        tester.PumpWidget(BuildCarousel(400.0));
        tester.PumpAndSettle();

        rect3BottomRight = tester.GetRect(GetItem(3)).BottomRight;
        Assert.Equal(400.0, rect3BottomRight.Dx);
        Assert.Equal(600.0, rect3BottomRight.Dy);

        tester.PumpWidget(BuildCarousel(100.0));
        tester.PumpAndSettle();

        rect3BottomRight = tester.GetRect(GetItem(3)).BottomRight;
        Assert.Equal(100.0, rect3BottomRight.Dx);
        Assert.Equal(600.0, rect3BottomRight.Dy);
    }

    [Fact(DisplayName = "While scrolling, one extra item will show at the end of the screen during items transition")]
    public void WhileScrollingOneExtraItemWillShowAtTheEndOfTheScreenDuringItemsTransition()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
            flexWeights: [1, 2, 4, 2, 1],
            consumeMaxWeight: false,
            children: Enumerable.Range(0, 10)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));
        tester.PumpAndSettle();

        for (int i = 0; i < 5; i++)
        {
            Finds.OneWidget(GetItem(i));
        }

        // Drag the first item to the middle. So the progress for the first item size change
        // is 50%, original width is 80.
        tester.Drag(GetItem(0), new Offset(-40.0, 0.0), kind: PointerDeviceKind.Trackpad);
        tester.Pump();
        Assert.Equal(40.0, tester.GetRect(GetItem(0)).Width);

        // The size of item 1 is changing to the size of item 0, so the size of item 1
        // now should be item1.originalExtent - 50% * (item1.extent - item0.extent).
        // Item1 originally should be 2/(1+2+4+2+1) * 800 = 160.0.
        Assert.Equal(160 - 0.5 * (160 - 80), tester.GetRect(GetItem(1)).Width);

        // The extent of item 2 should be: item2.originalExtent - 50% * (item2.extent - item1.extent).
        // the extent of item 2 originally should be 4/(1+2+4+2+1) * 800 = 320.0.
        Assert.Equal(320 - 0.5 * (320 - 160), tester.GetRect(GetItem(2)).Width);

        // The extent of item 3 should be: item3.originalExtent + 50% * (item2.extent - item3.extent).
        // the extent of item 3 originally should be 2/(1+2+4+2+1) * 800 = 160.0.
        Assert.Equal(160 + 0.5 * (320 - 160), tester.GetRect(GetItem(3)).Width);

        // The extent of item 4 should be: item4.originalExtent + 50% * (item3.extent - item4.extent).
        // the extent of item 4 originally should be 1/(1+2+4+2+1) * 800 = 80.0.
        Assert.Equal(80 + 0.5 * (160 - 80), tester.GetRect(GetItem(4)).Width);

        // The sum of the first 5 items during transition is less than the screen width.
        double sum = 0;
        for (int i = 0; i < 5; i++)
        {
            sum += tester.GetRect(GetItem(i)).Width;
        }
        Assert.True(sum < MediaQuery.Of(tester.Element(Find.ByType<CarouselView>())).Size.Width);
        double difference = MediaQuery.Of(tester.Element(Find.ByType<CarouselView>())).Size.Width - sum;

        // One more item should show on screen to fill the rest of the viewport.
        Finds.OneWidget(GetItem(5));
        Assert.Equal(difference, tester.GetRect(GetItem(5)).Width);
    }

    [Fact(DisplayName = "Updating CarouselView does not cause exception")]
    public void UpdatingCarouselViewDoesNotCauseException()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/152787
        bool isLight = true;
        tester.PumpWidget(new StatefulBuilder(builder: (context, setState) =>
        {
            return new MaterialApp(
                theme: Theme.Of(context).CopyWith(brightness: isLight ? Brightness.Light : Brightness.Dark),
                home: new Scaffold(
                    appBar: new AppBar(actions: [
                        new Switch(
                            value: isLight,
                            onChanged: value =>
                            {
                                setState(() =>
                                {
                                    isLight = value;
                                });
                            })
                    ]),
                    body: new CarouselView(
                        itemExtent: 100,
                        children: Enumerable.Range(0, 10)
                            .Select<int, Widget>(index =>
                            {
                                return new Center(child: new Text($"Item {index}"));
                            })
                            .ToList())));
        }));
        tester.PumpAndSettle();
        tester.Tap(Find.ByType<Switch>());
        tester.PumpAndSettle();

        // No exception.
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "The shrinkExtent should keep the same when the item is tapped")]
    public void TheShrinkExtentShouldKeepTheSameWhenTheItemIsTapped()
    {
        using FrameworkDartTester tester = CreateTester();
        var children = Enumerable.Range(0, 20)
            .Select<int, Widget>(index =>
            {
                return new Center(child: new Text($"Item {index}"));
            })
            .ToList();

        tester.PumpWidget(new StatefulBuilder(builder: (_, setState) =>
        {
            return new MaterialApp(home: new Scaffold(body: new Center(child: new ConstrainedBox(
                constraints: new BoxConstraints(MaxHeight: 200),
                child: new CarouselView(itemExtent: 330, onTap: _ => setState(() => { }), children: children)))));
        }));

        tester.PumpAndSettle();

        Assert.Equal(330.0, tester.GetRect(GetItem(0)).Width);

        Finder item1 = Find.Text("Item 1");
        tester.Tap(Find.Ancestor(of: item1, matching: Find.ByType<Stack>()));

        tester.PumpAndSettle();

        Assert.Equal(330.0, tester.GetRect(GetItem(0)).Width);
        Assert.Equal(330.0, tester.GetRect(GetItem(1)).Width);
        // This should be less than 330.0 because the item is shrunk; width is 800.0 - 330.0 - 330.0
        Assert.Equal(140.0, tester.GetRect(GetItem(2)).Width);
    }

    [Fact(DisplayName = "CarouselView onTap is clickable")]
    public void CarouselViewOnTapIsClickable()
    {
        using FrameworkDartTester tester = CreateTester();
        int tappedIndex = -1;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CarouselView(
            itemExtent: 350,
            onTap: index =>
            {
                tappedIndex = index;
            },
            children: Enumerable.Range(0, 3)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));

        tester.PumpAndSettle();

        Finder carouselItem = Find.Text("Item 1");
        tester.Tap(carouselItem);
        tester.PumpAndSettle();

        // Verify that the onTap callback was called with the correct index.
        Assert.Equal(1, tappedIndex);

        // Tap another item.
        Finder anotherCarouselItem = Find.Text("Item 2");
        tester.Tap(anotherCarouselItem);
        tester.PumpAndSettle();

        // Verify that the onTap callback was called with the new index.
        Assert.Equal(2, tappedIndex);
    }

    [Fact(DisplayName = "CarouselView with enableSplash true - children are not directly interactive")]
    public void CarouselViewWithEnableSplashTrueChildrenAreNotDirectlyInteractive()
    {
        using FrameworkDartTester tester = CreateTester();
        bool buttonPressed = false;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CarouselView(
            itemExtent: 350,
            children: Enumerable.Range(0, 3)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new ElevatedButton(
                        onPressed: () => buttonPressed = true,
                        child: new Text($"Button {index}")));
                })
                .ToList()))));
        tester.PumpAndSettle();

        tester.Tap(Find.Text("Button 1"));
        Assert.False(buttonPressed);
    }

    [Fact(DisplayName = "CarouselView with enableSplash false - children are directly interactive")]
    public void CarouselViewWithEnableSplashFalseChildrenAreDirectlyInteractive()
    {
        using FrameworkDartTester tester = CreateTester();
        bool buttonPressed = false;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CarouselView(
            itemExtent: 350,
            enableSplash: false,
            children: Enumerable.Range(0, 3)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new ElevatedButton(
                        onPressed: () => buttonPressed = true,
                        child: new Text($"Button {index}")));
                })
                .ToList()))));
        tester.PumpAndSettle();

        tester.Tap(Find.Text("Button 1"));
        Assert.True(buttonPressed);
    }

    [Fact(DisplayName =
        "CarouselView with enableSplash false - container is clickable without triggering children onTap")]
    public void CarouselViewWithEnableSplashFalseContainerIsClickableWithoutTriggeringChildrenOnTap()
    {
        using FrameworkDartTester tester = CreateTester();
        int tappedIndex = -1;
        bool buttonPressed = false;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CarouselView(
            itemExtent: 350,
            enableSplash: false,
            onTap: index =>
            {
                tappedIndex = index;
            },
            children: Enumerable.Range(0, 3)
                .Select<int, Widget>(index =>
                {
                    return new Column(children: [
                        new Text($"Item {index}"),
                        new ElevatedButton(onPressed: () => buttonPressed = true, child: new Text($"Button {index}"))
                    ]);
                })
                .ToList()))));
        tester.PumpAndSettle();

        Finder carouselItem = Find.Text("Item 1");
        tester.Tap(carouselItem);
        tester.PumpAndSettle();

        Assert.Equal(1, tappedIndex);
        Assert.False(buttonPressed);

        Finder anotherCarouselItem = Find.Text("Item 2");
        tester.Tap(anotherCarouselItem);
        tester.PumpAndSettle();

        Assert.Equal(2, tappedIndex);
        Assert.False(buttonPressed);

        tester.Tap(Find.Text("Button 1"));
        Assert.True(buttonPressed);
    }

    // Regression test for https://github.com/flutter/flutter/issues/160679
    [Fact(DisplayName = "CarouselView does not crash if itemExtent is zero")]
    public void CarouselViewDoesNotCrashIfItemExtentIsZero()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new SizedBox(
            width: 100,
            child: new CarouselView(
                itemExtent: 0,
                children: [new Container(color: MaterialColors.Red, width: 100, height: 100)])))));

        Assert.Null(tester.TakeException());
    }

    // Regression test for https://github.com/flutter/flutter/issues/166067.
    [Fact(DisplayName = "CarouselView should not crash when using PageStorageKey")]
    public void CarouselViewShouldNotCrashWhenUsingPageStorageKey()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new NestedScrollView(
            headerSliverBuilder: (_, _) =>
            {
                return [new SliverAppBar()];
            },
            body: new CustomScrollView(
                key: new PageStorageKey<string>("key1"),
                slivers: [
                    new SliverToBoxAdapter(child: new ConstrainedBox(
                        constraints: new BoxConstraints(MaxHeight: 50),
                        child: CarouselView.Weighted(
                            flexWeights: [1, 2],
                            consumeMaxWeight: false,
                            children: Enumerable.Range(0, 20)
                                .Select<int, Widget>(index =>
                                {
                                    return new ColoredBox(
                                        color: MaterialColors.Primaries[index
                                            % MaterialColors.Primaries.Count].WithValues(alpha: 0.8),
                                        child: SizedBox.Expand());
                                })
                                .ToList())))
                ])))));

        Assert.Null(tester.TakeException());
    }

    // Regression test for https://github.com/flutter/flutter/issues/160679.
    [Fact(DisplayName = "Does not crash when parent size is zero")]
    public void DoesNotCrashWhenParentSizeIsZero()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new SizedBox(
            width: 0,
            child: new CarouselView(itemExtent: 40.0, children: [new FlutterLogo()])))));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "itemExtent can be set to double.infinity")]
    public void ItemExtentCanBeSetToDoubleInfinity()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CarouselView(
            itemExtent: double.PositiveInfinity,
            children: [new FlutterLogo()]))));

        // Item extent is clamped to screen size.
        Size logoSize = tester.GetSize(Find.ByType<FlutterLogo>());
        double itemHorizontalPadding = 8.0; // Default padding.
        Assert.Equal(800.0 - itemHorizontalPadding, logoSize.Width);
    }

    // Regression test for https://github.com/flutter/flutter/issues/163436.
    [Fact(DisplayName = "Does not crash when initial viewport dimension is zero and itemExtent is fixed")]
    public void DoesNotCrashWhenInitialViewportDimensionIsZeroAndItemExtentIsFixed()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.Binding.SetSurfaceSize(Size.Zero);
        AddTearDown(() => tester.Binding.SetSurfaceSize(null));

        double fixedItemExtent = 60.0;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CarouselView(
            itemExtent: fixedItemExtent,
            children: [new FlutterLogo()]))));

        Assert.Null(tester.TakeException());
    }

    // Regression test for https://github.com/flutter/flutter/issues/163436.
    [Fact(DisplayName = "Does not crash when initial viewport dimension is zero and itemExtent is infinite")]
    public void DoesNotCrashWhenInitialViewportDimensionIsZeroAndItemExtentIsInfinite()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.Binding.SetSurfaceSize(Size.Zero);
        AddTearDown(() => tester.Binding.SetSurfaceSize(null));

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CarouselView(
            itemExtent: double.PositiveInfinity,
            children: [new FlutterLogo()]))));

        Assert.Null(tester.TakeException());
    }

    // Regression test for https://github.com/flutter/flutter/issues/163436.
    [Fact(DisplayName = "itemExtent is applied when viewport dimension is updated")]
    public void ItemExtentIsAppliedWhenViewportDimensionIsUpdated()
    {
        using FrameworkDartTester tester = CreateTester();
        AddTearDown(() => tester.Binding.SetSurfaceSize(null));

        double itemExtent = 60.0;
        bool showScrollbars = false;

        void UpdateSurfaceSizeAndPump(Size size)
        {
            tester.Binding.SetSurfaceSize(size);

            // At startup, a warm-up frame can be produced before the Flutter engine has reported the
            // initial view metrics. As a result, the first frame can be produced with a size of zero.
            // This leads to several instances of _CarouselPosition being created and
            // _CarouselPosition.absorb to be called.
            // To correctly simulate this behavior in the test environment, one solution is to
            // update the ScrollConfiguration. For instance by changing the ScrollBehavior.scrollbars
            // value on each build.
            showScrollbars = !showScrollbars;

            tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new ScrollConfiguration(
                behavior: new ScrollBehavior().CopyWith(scrollbars: showScrollbars),
                child: new CarouselView(itemExtent: itemExtent, children: [new FlutterLogo()]))))));
        }

        // Simulate an initial zero viewport dimension.
        UpdateSurfaceSizeAndPump(Size.Zero);
        UpdateSurfaceSizeAndPump(new Size(500, 400));

        Size logoSize = tester.GetSize(Find.ByType<FlutterLogo>());
        double itemHorizontalPadding = 8.0; // Default padding.
        Assert.Equal(itemExtent - itemHorizontalPadding, logoSize.Width);
    }

    // Regression test for https://github.com/flutter/flutter/issues/167621.
    [Fact(DisplayName = "CarouselView.weighted does not crash when parent size is zero")]
    public void CarouselViewWeightedDoesNotCrashWhenParentSizeIsZero()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new SizedBox(
            width: 0,
            child: CarouselView.Weighted(flexWeights: [1, 2], children: [new FlutterLogo(), new FlutterLogo()])))));

        Assert.Null(tester.TakeException());
    }

    // Regression test for https://github.com/flutter/flutter/issues/167621.
    [Fact(DisplayName = "CarouselView.weighted does not crash when initial viewport dimension is zero")]
    public void CarouselViewWeightedDoesNotCrashWhenInitialViewportDimensionIsZero()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.Binding.SetSurfaceSize(Size.Zero);
        AddTearDown(() => tester.Binding.SetSurfaceSize(null));

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
            flexWeights: [1, 2],
            children: [new FlutterLogo(), new FlutterLogo()]))));

        Assert.Null(tester.TakeException());
    }

    // Regression test for https://github.com/flutter/flutter/issues/167621.
    [Fact(DisplayName = "CarouselView.weighted weights are applied when viewport dimension is updated")]
    public void CarouselViewWeightedWeightsAreAppliedWhenViewportDimensionIsUpdated()
    {
        using FrameworkDartTester tester = CreateTester();
        AddTearDown(() => tester.Binding.SetSurfaceSize(null));
        var controller = new CarouselController(initialItem: 1);
        AddTearDown(controller.Dispose);

        int firstWeight = 2;
        int secondWeight = 3;
        bool showScrollbars = false;

        void UpdateSurfaceSizeAndPump(Size size)
        {
            tester.Binding.SetSurfaceSize(size);

            // At startup, a warm-up frame can be produced before the Flutter engine has reported the
            // initial view metrics. As a result, the first frame can be produced with a size of zero.
            // This leads to several instances of _CarouselPosition being created and
            // _CarouselPosition.absorb to be called.
            // To correctly simulate this behavior in the test environment, one solution is to
            // update the ScrollConfiguration. For instance by changing the ScrollBehavior.scrollbars
            // value on each build.
            showScrollbars = !showScrollbars;

            tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new ScrollConfiguration(
                behavior: new ScrollBehavior().CopyWith(scrollbars: showScrollbars),
                child: CarouselView.Weighted(
                    controller: controller,
                    flexWeights: [firstWeight, secondWeight],
                    children: Enumerable.Range(0, 20)
                        .Select<int, Widget>(index =>
                        {
                            return new Center(child: new Text($"Item {index}"));
                        })
                        .ToList()))))));
        }

        // Simulate an initial zero viewport dimension.
        UpdateSurfaceSizeAndPump(Size.Zero);
        double surfaceWidth = 500;
        UpdateSurfaceSizeAndPump(new Size(surfaceWidth, 400));

        int totalWeight = firstWeight + secondWeight;

        Finds.OneWidget(Find.Text("Item 0"));
        Finds.OneWidget(Find.Text("Item 1"));

        double firstItemWidth = tester.GetRect(GetItem(0)).Width;
        Assert.Equal(surfaceWidth * firstWeight / totalWeight, firstItemWidth);
        double secondItemWidth = tester.GetRect(GetItem(1)).Width;
        Assert.Equal(surfaceWidth * secondWeight / totalWeight, secondItemWidth);
    }

    [Fact(DisplayName = "CarouselView.builder creates items lazily")]
    public void CarouselViewBuilderCreatesItemsLazily()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> builtItems = [];

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.Builder(
            itemExtent: 300.0,
            itemCount: 1000,
            itemBuilder: (_, index) =>
            {
                builtItems.Add(index);
                return new Container(
                    color: MaterialColors.Blue[index % 9 * 100],
                    child: new Center(child: new Text($"Item {index}")));
            }))));

        // Only visible items should be built initially.
        Assert.True(builtItems.Count < 10);
        Assert.Contains(0, builtItems);
        Assert.Contains(1, builtItems);

        // Scroll to a far item.
        tester.Drag(Find.ByType<CarouselView>(), new Offset(-2000.0, 0.0));
        tester.PumpAndSettle();

        // Clear built items to see what's built after scrolling.
        builtItems.Clear();

        // Force rebuild by scrolling a bit more.
        tester.Drag(Find.ByType<CarouselView>(), new Offset(-300.0, 0.0));
        tester.Pump();

        // Should have built new items, not the initial ones.
        Assert.NotEmpty(builtItems);
        Assert.True(builtItems.All(index => index > 3));
    }

    [Fact(DisplayName = "CarouselView.weighted horizontal, not reversed, flexWeights [7,1]")]
    public void CarouselViewWeightedHorizontalNotReversedFlexWeights71()
    {
        using FrameworkDartTester tester = CreateTester();
        RunCarouselTest(
            tester: tester,
            flexWeights: [7, 1],
            numberOfChildren: 20,
            scrollDirection: Axis.Horizontal,
            reverse: false);
    }

    [Fact(DisplayName = "CarouselView.weighted horizontal, reversed, flexWeights [7,1]")]
    public void CarouselViewWeightedHorizontalReversedFlexWeights71()
    {
        using FrameworkDartTester tester = CreateTester();
        RunCarouselTest(
            tester: tester,
            flexWeights: [7, 1],
            numberOfChildren: 20,
            scrollDirection: Axis.Horizontal,
            reverse: true);
    }

    [Fact(DisplayName = "CarouselView.weighted vertical, not reversed, flexWeights [7,1]")]
    public void CarouselViewWeightedVerticalNotReversedFlexWeights71()
    {
        using FrameworkDartTester tester = CreateTester();
        RunCarouselTest(
            tester: tester,
            flexWeights: [7, 1],
            numberOfChildren: 20,
            scrollDirection: Axis.Vertical,
            reverse: false);
    }

    [Fact(DisplayName = "CarouselView.weighted vertical, reversed, flexWeights [7,1]")]
    public void CarouselViewWeightedVerticalReversedFlexWeights71()
    {
        using FrameworkDartTester tester = CreateTester();
        RunCarouselTest(
            tester: tester,
            flexWeights: [7, 1],
            numberOfChildren: 20,
            scrollDirection: Axis.Vertical,
            reverse: true);
    }

    [Fact(DisplayName = "CarouselView.weighted horizontal, not reversed, flexWeights [1,7] and consumeMaxWeight false")]
    public void CarouselViewWeightedHorizontalNotReversedFlexWeights17AndConsumeMaxWeightFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        RunCarouselTest(
            tester: tester,
            flexWeights: [1, 7],
            numberOfChildren: 20,
            scrollDirection: Axis.Horizontal,
            reverse: false,
            consumeMaxWeight: false);
    }

    [Fact(DisplayName = "CarouselView.weighted horizontal, reversed, flexWeights [1,7]")]
    public void CarouselViewWeightedHorizontalReversedFlexWeights17()
    {
        using FrameworkDartTester tester = CreateTester();
        RunCarouselTest(
            tester: tester,
            flexWeights: [1, 7],
            numberOfChildren: 20,
            scrollDirection: Axis.Horizontal,
            reverse: true);
    }

    [Fact(DisplayName = "CarouselView.weighted vertical, not reversed, flexWeights [1,7] and consumeMaxWeight false")]
    public void CarouselViewWeightedVerticalNotReversedFlexWeights17AndConsumeMaxWeightFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        RunCarouselTest(
            tester: tester,
            flexWeights: [1, 7],
            numberOfChildren: 20,
            scrollDirection: Axis.Vertical,
            consumeMaxWeight: false,
            reverse: false);
    }

    [Fact(DisplayName = "CarouselView.weighted vertical, reversed, flexWeights [1,7] and consumeMaxWeight false")]
    public void CarouselViewWeightedVerticalReversedFlexWeights17AndConsumeMaxWeightFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        RunCarouselTest(
            tester: tester,
            flexWeights: [1, 7],
            numberOfChildren: 20,
            scrollDirection: Axis.Vertical,
            consumeMaxWeight: false,
            reverse: true);
    }

    [Fact(DisplayName = "CarouselView.weighted vertical, reversed, flexWeights [1,7] and consumeMaxWeight")]
    public void CarouselViewWeightedVerticalReversedFlexWeights17AndConsumeMaxWeight()
    {
        using FrameworkDartTester tester = CreateTester();
        RunCarouselTest(
            tester: tester,
            flexWeights: [1, 7],
            numberOfChildren: 20,
            scrollDirection: Axis.Vertical,
            reverse: true);
    }

    [Fact(DisplayName = "CarouselView.weightedBuilder creates items lazily with flex weights")]
    public void CarouselViewWeightedBuilderCreatesItemsLazilyWithFlexWeights()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> builtItems = [];

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.WeightedBuilder(
            flexWeights: [2, 3, 1],
            itemCount: 1000,
            itemBuilder: (_, index) =>
            {
                builtItems.Add(index);
                return new Container(
                    color: MaterialColors.Blue[index % 9 * 100],
                    child: new Center(child: new Text($"Item {index}")));
            }))));

        // Only visible items should be built initially.
        Assert.True(builtItems.Count < 10);
        Assert.Contains(0, builtItems);
        Assert.Contains(1, builtItems);

        // Scroll to a far item.
        tester.Drag(Find.ByType<CarouselView>(), new Offset(-2000.0, 0.0));
        tester.PumpAndSettle();

        // Clear built items to see what's built after scrolling.
        builtItems.Clear();

        // Force rebuild by scrolling a bit more.
        tester.Drag(Find.ByType<CarouselView>(), new Offset(-300.0, 0.0));
        tester.Pump();

        // Should have built new items, not the initial ones.
        Assert.NotEmpty(builtItems);
        Assert.True(builtItems.All(index => index > 3));
    }

    [Fact(DisplayName = "CarouselView horizontal, not reversed")]
    public void CarouselViewHorizontalNotReversed()
    {
        using FrameworkDartTester tester = CreateTester();
        RunCarouselTest(tester: tester, numberOfChildren: 20, scrollDirection: Axis.Horizontal, reverse: false);
    }

    [Fact(DisplayName = "CarouselView horizontal, reversed")]
    public void CarouselViewHorizontalReversed()
    {
        using FrameworkDartTester tester = CreateTester();
        RunCarouselTest(tester: tester, numberOfChildren: 10, scrollDirection: Axis.Horizontal, reverse: true);
    }

    [Fact(DisplayName = "CarouselView vertical, not reversed")]
    public void CarouselViewVerticalNotReversed()
    {
        using FrameworkDartTester tester = CreateTester();
        RunCarouselTest(tester: tester, numberOfChildren: 10, scrollDirection: Axis.Vertical, reverse: false);
    }

    [Fact(DisplayName = "CarouselView vertical, reversed")]
    public void CarouselViewVerticalReversed()
    {
        using FrameworkDartTester tester = CreateTester();
        RunCarouselTest(tester: tester, numberOfChildren: 10, scrollDirection: Axis.Vertical, reverse: true);
    }

    [Fact(DisplayName = "CarouselView positions items correctly")]
    public void CarouselViewPositionsItemsCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        int numberOfChildren = 5;
        var controller = new CarouselController();
        AddTearDown(controller.Dispose);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
            flexWeights: [2, 3, 1],
            controller: controller,
            itemSnapping: true,
            children: Enumerable.Range(0, numberOfChildren)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));
        tester.PumpAndSettle();

        // Get the RenderBox of the CarouselView to determine its position and boundaries.
        RenderBox carouselBox = tester.RenderObject<RenderBox>(Find.ByType<CarouselView>());
        Offset carouselPos = carouselBox.LocalToGlobal(Offset.Zero);
        double carouselLeft = carouselPos.Dx;
        double carouselRight = carouselLeft + carouselBox.Size.Width;

        for (int i = 0; i < numberOfChildren; i++)
        {
            controller.AnimateToItem(i, curve: Curves.EaseInOut);
            tester.PumpAndSettle();

            Finds.OneWidget(Find.Text($"Item {i}"));

            // Get the item's RenderBox and determine its position.
            RenderBox itemBox = tester.RenderObject<RenderBox>(Find.Text($"Item {i}"));
            Rect itemRect = itemBox.LocalToGlobal(Offset.Zero) & itemBox.Size;

            // Validate that the item is positioned within the CarouselView boundaries.
            Assert.True(itemRect.Left >= carouselLeft);
            Assert.True(itemRect.Right <= carouselRight);
        }
    }

    [Fact(DisplayName = "CarouselView infinite scrolling")]
    public void CarouselViewInfiniteScrolling()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CarouselView(
            itemExtent: 200,
            infinite: true,
            children: Enumerable.Range(0, 3)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));

        Size viewportSize = MediaQuery.SizeOf(tester.Element(Find.ByType<CarouselView>()));
        Assert.Equal(new Size(800, 600), viewportSize);

        // Initial state: viewport is 800 wide, each item is 200 wide.
        // Visible items: Item 0 at [0-200], Item 1 at [200-400], Item 2 at [400-600], Item 0 at
        // [600-800] (wraps).
        Finds.NWidgets(Find.Text("Item 0"), 2); // Item 0 appears twice due to wrap.
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 2"));

        Rect rect0 = tester.GetRect(GetItem(0).First);
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 200.0, 600.0), rect0);
        Rect rect1 = tester.GetRect(GetItem(1).First);
        Assert.Equal(Rect.FromLTRB(200.0, 0.0, 400.0, 600.0), rect1);
        Rect rect2 = tester.GetRect(GetItem(2).First);
        Assert.Equal(Rect.FromLTRB(400.0, 0.0, 600.0, 600.0), rect2);

        // Scroll forward by 400 pixels (dragging left).
        tester.Drag(Find.ByType<CarouselView>(), new Offset(-400.0, 0));
        tester.PumpAndSettle();

        // After scrolling 400 pixels:
        // Visible items: Item 2 at [0-200], Item 0 at [200-400], Item 1 at [400-600], Item 2 at
        // [600-800].
        Finds.OneWidget(Find.Text("Item 0"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.NWidgets(Find.Text("Item 2"), 2); // Item 2 appears twice.

        rect2 = tester.GetRect(GetItem(2).First);
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 200.0, 600.0), rect2);
        rect0 = tester.GetRect(GetItem(0).First);
        Assert.Equal(Rect.FromLTRB(200.0, 0.0, 400.0, 600.0), rect0);
        rect1 = tester.GetRect(GetItem(1).First);
        Assert.Equal(Rect.FromLTRB(400.0, 0.0, 600.0, 600.0), rect1);
    }

    [Fact(DisplayName = "CarouselView infinite scrolling supports bidirectional scrolling")]
    public void CarouselViewInfiniteScrollingSupportsBidirectionalScrolling()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CarouselView(
            itemExtent: 200,
            infinite: true,
            children: Enumerable.Range(0, 3)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));

        Finds.NWidgets(Find.Text("Item 0"), 2);
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 2"));

        double initialItem0Left = tester.GetRect(GetItem(0).First).Left;

        tester.Drag(Find.ByType<CarouselView>(), new Offset(200, 0));
        tester.PumpAndSettle();

        // After scrolling backward, Item 2 should now appear twice.
        Finds.NWidgets(Find.Text("Item 2"), 2);
        Finds.OneWidget(Find.Text("Item 0"));
        Finds.OneWidget(Find.Text("Item 1"));

        double afterItem2Left = tester.GetRect(GetItem(2).First).Left;
        Near(initialItem0Left, afterItem2Left, 10.0);

        tester.Drag(Find.ByType<CarouselView>(), new Offset(-200.0, 0));
        tester.PumpAndSettle();

        // Should be back to initial state.
        Finds.NWidgets(Find.Text("Item 0"), 2);
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 2"));
    }

    [Fact(DisplayName = "CarouselView.weighted infinite scrolling")]
    public void CarouselViewWeightedInfiniteScrolling()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
            flexWeights: [1, 2, 1],
            infinite: true,
            children: Enumerable.Range(0, 3)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));

        Size viewportSize = MediaQuery.SizeOf(tester.Element(Find.ByType<CarouselView>()));
        Assert.Equal(new Size(800, 600), viewportSize);

        // With flexWeights [1, 2, 1], total weight = 4, viewport = 800.
        // Item widths: small = 1/4 * 800 = 200, large = 2/4 * 800 = 400.
        // With consumeMaxWeight (default true), Item 0 is placed at the max weight position (index 1).
        // With infinite scrolling, items wrap to fill the entire viewport:
        // Item 2 (small) at [0, 200], Item 0 (large) at [200, 600], Item 1 (small) at [600, 800].
        Finds.OneWidget(Find.Text("Item 0"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 2")); // Wraps to fill the padding area

        Rect rect2 = tester.GetRect(GetItem(2).First);
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 200.0, 600.0), rect2);
        Rect rect0 = tester.GetRect(GetItem(0).First);
        Assert.Equal(Rect.FromLTRB(200.0, 0.0, 600.0, 600.0), rect0);
        Rect rect1 = tester.GetRect(GetItem(1).First);
        Assert.Equal(Rect.FromLTRB(600.0, 0.0, 800.0, 600.0), rect1);

        // Scroll forward by 400 pixels (one large item width).
        tester.Drag(Find.ByType<CarouselView>(), new Offset(-400.0, 0));
        tester.PumpAndSettle();

        // After scrolling, items shift and cycle infinitely.
        // With only 3 items and infinite scroll, items wrap around.
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 2"));
    }

    [Fact(DisplayName = "CarouselView.weighted with hero layout (1,7,1) and infinite scrolling")]
    public void CarouselViewWeightedWithHeroLayout171AndInfiniteScrolling()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
            flexWeights: [1, 7, 1],
            infinite: true,
            children: Enumerable.Range(0, 6)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));

        Size viewportSize = MediaQuery.SizeOf(tester.Element(Find.ByType<CarouselView>()));
        Assert.Equal(new Size(800, 600), viewportSize);

        // With flexWeights [1, 7, 1], total weight = 9, viewport = 800.
        // Item widths: small ≈ 88.89, large ≈ 622.22.
        // With consumeMaxWeight (default true), Item 0 is placed at the max weight position (index 1).
        // Initial layout: [padding small] Item 0 (large), Item 1 (small).
        Finds.OneWidget(Find.Text("Item 0"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.Nothing(Find.Text("Item 2"));

        // Verify Item 0 is in the large/hero position with correct width.
        Rect rect0 = tester.GetRect(GetItem(0).First);
        Near(800.0 / 9, rect0.Left, 0.1); // ~88.89
        Near(800.0 * 7 / 9, rect0.Width, 0.1); // ~622.22

        // Scroll forward - should continue infinitely and show different items.
        tester.Drag(Find.ByType<CarouselView>(), new Offset(-622.0, 0));
        tester.PumpAndSettle();

        // After scrolling, later items should be visible.
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 2"));

        // Scroll backward to return to initial position.
        tester.Drag(Find.ByType<CarouselView>(), new Offset(622, 0));
        tester.PumpAndSettle();

        // Should show Item 0 again in the hero position.
        Finds.OneWidget(Find.Text("Item 0"));
        Finds.OneWidget(Find.Text("Item 1"));

        // Scroll backward beyond initial position - should work due to infinite.
        // This tests true bidirectional infinite scrolling.
        tester.Drag(Find.ByType<CarouselView>(), new Offset(200, 0));
        tester.PumpAndSettle();

        // After scrolling backward, items from the "end" of the list should appear
        // (wrapping around). With 6 items, scrolling backward from Item 0 shows Item 5.
        Finds.OneWidget(Find.Text("Item 5"));
    }

    [Fact(DisplayName = "CarouselView.weighted with multi-browse layout and infinite scrolling")]
    public void CarouselViewWeightedWithMultiBrowseLayoutAndInfiniteScrolling()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
            flexWeights: [1, 2, 3, 2, 1],
            infinite: true,
            consumeMaxWeight: false,
            children: Enumerable.Range(0, 10)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));

        Size viewportSize = MediaQuery.SizeOf(tester.Element(Find.ByType<CarouselView>()));
        Assert.Equal(new Size(800, 600), viewportSize);

        // With flexWeights [1, 2, 3, 2, 1] and consumeMaxWeight = false, multiple items are visible.
        // Items have varying widths based on the weight cycle.
        Finds.OneWidget(Find.Text("Item 0"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 2"));

        // Scroll forward by one item worth (first item extent = 800 * 1/9 ≈ 88.89 pixels).
        tester.Drag(Find.ByType<CarouselView>(), new Offset(-89.0, 0));
        tester.PumpAndSettle();

        // Items should have shifted, with later items now visible.
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 2"));
        Finds.OneWidget(Find.Text("Item 3"));

        // Scroll backward beyond initial position (should still work due to infinite).
        tester.Drag(Find.ByType<CarouselView>(), new Offset(200, 0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Item 0"));
    }

    [Fact(DisplayName = "CarouselView infinite leadingItem wraps correctly when scrolling forwards")]
    public void CarouselViewInfiniteLeadingItemWrapsCorrectlyWhenScrollingForwards()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new CarouselController();
        AddTearDown(controller.Dispose);
        List<int> reportedIndices = [];

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CarouselView(
            itemExtent: 200,
            itemSnapping: true,
            infinite: true,
            controller: controller,
            onIndexChanged: index =>
            {
                reportedIndices.Add(index);
            },
            children: Enumerable.Range(0, 5)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));

        int initialItem = controller.LeadingItem;

        // Scroll forward by dragging left. Each 200px drag moves one item.
        // We'll scroll through all items and verify the leadingItem wraps correctly.
        for (int i = 1; i <= 7; i++)
        {
            tester.Drag(Find.ByType<CarouselView>(), new Offset(-200.0, 0));
            tester.PumpAndSettle();
            // The leadingItem should wrap to [0, itemCount - 1] range.
            Assert.Equal((initialItem + i) % 5, controller.LeadingItem);
        }

        // Verify the onIndexChanged callback was invoked with correct wrapped indices.
        Assert.True(reportedIndices.Count >= 7);
        foreach (int index in reportedIndices)
        {
            Assert.InRange(index, 0, 4);
        }
    }

    [Fact(DisplayName = "CarouselView infinite leadingItem wraps correctly when scrolling backwards")]
    public void CarouselViewInfiniteLeadingItemWrapsCorrectlyWhenScrollingBackwards()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new CarouselController();
        AddTearDown(controller.Dispose);
        List<int> reportedIndices = [];

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CarouselView(
            itemExtent: 200,
            itemSnapping: true,
            infinite: true,
            controller: controller,
            onIndexChanged: index =>
            {
                reportedIndices.Add(index);
            },
            children: Enumerable.Range(0, 5)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));

        int initialItem = controller.LeadingItem;

        // Scroll backward by dragging right. Each 200px drag moves one item backwards.
        // We'll scroll backward through items and verify the leadingItem wraps correctly.
        for (int i = 1; i <= 7; i++)
        {
            tester.Drag(Find.ByType<CarouselView>(), new Offset(200, 0));
            tester.PumpAndSettle();
            // When scrolling backwards, wrap negative indices to positive.
            // (initialItem - i) % 5 handles wrapping for negative values in Dart.
            int expectedItem = ((initialItem - i) % 5 + 5) % 5;
            Assert.Equal(expectedItem, controller.LeadingItem);
        }

        // Verify the onIndexChanged callback was invoked with correct wrapped indices.
        Assert.True(reportedIndices.Count >= 7);
        foreach (int index in reportedIndices)
        {
            Assert.InRange(index, 0, 4);
        }
    }

    [Fact(DisplayName = "CarouselView infinite animateToItem scrolls forward to next item")]
    public void CarouselViewInfiniteAnimateToItemScrollsForwardToNextItem()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new CarouselController();
        AddTearDown(controller.Dispose);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CarouselView(
            itemExtent: 200,
            itemSnapping: true,
            infinite: true,
            controller: controller,
            children: Enumerable.Range(0, 5)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));

        double initialOffset = controller.Offset;
        int initialItem = controller.LeadingItem;

        // Animate forward by one item. The offset should increase (scroll forward),
        // not decrease (scroll backward).
        controller.AnimateToItem(initialItem + 1, duration: Ms(200), curve: Curves.Linear);
        tester.PumpAndSettle();

        Assert.Equal((initialItem + 1) % 5, controller.LeadingItem);
        Assert.True(controller.Offset > initialOffset);
    }

    [Fact(DisplayName = "CarouselView.weighted infinite animateToItem scrolls forward to next item")]
    public void CarouselViewWeightedInfiniteAnimateToItemScrollsForwardToNextItem()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new CarouselController();
        AddTearDown(controller.Dispose);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
            flexWeights: [1, 7, 1],
            itemSnapping: true,
            infinite: true,
            controller: controller,
            children: Enumerable.Range(0, 5)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));

        double initialOffset = controller.Offset;

        // With consumeMaxWeight and [1,7,1], animateToItem(1) places item 1 in the
        // max-weight position. This is one item forward from initial (item 0 in hero).
        // The offset should increase (scroll forward), not decrease (scroll backward).
        controller.AnimateToItem(1, duration: Ms(200), curve: Curves.Linear);
        tester.PumpAndSettle();

        Assert.True(controller.Offset > initialOffset);
        // Item 1 should now be visible in the hero position.
        Finds.OneWidget(Find.Text("Item 1"));
    }

    [Fact(DisplayName = "CarouselView infinite animateToItem scrolls forward even to item just behind")]
    public void CarouselViewInfiniteAnimateToItemScrollsForwardEvenToItemJustBehind()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new CarouselController();
        AddTearDown(controller.Dispose);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CarouselView(
            itemExtent: 200,
            itemSnapping: true,
            infinite: true,
            controller: controller,
            children: Enumerable.Range(0, 5)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));

        // First scroll forward to item 2.
        controller.AnimateToItem(2, duration: Ms(200), curve: Curves.Linear);
        tester.PumpAndSettle();
        Assert.Equal(2, controller.LeadingItem);

        double offsetAtItem2 = controller.Offset;

        // Now animate to item 1 which is just behind. In infinite mode this should
        // scroll forward through items 3 → 4 → 0 → 1, not backward.
        controller.AnimateToItem(1, duration: Ms(200), curve: Curves.Linear);
        tester.PumpAndSettle();

        Assert.Equal(1, controller.LeadingItem);
        Assert.True(controller.Offset > offsetAtItem2);
    }

    [Fact(DisplayName = "CarouselView.weighted infinite animateToItem scrolls forward even to item just behind")]
    public void CarouselViewWeightedInfiniteAnimateToItemScrollsForwardEvenToItemJustBehind()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new CarouselController();
        AddTearDown(controller.Dispose);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
            flexWeights: [1, 7, 1],
            itemSnapping: true,
            infinite: true,
            controller: controller,
            children: Enumerable.Range(0, 5)
                .Select<int, Widget>(index =>
                {
                    return new Center(child: new Text($"Item {index}"));
                })
                .ToList()))));

        // First scroll forward to item 2 (in hero position).
        controller.AnimateToItem(2, duration: Ms(200), curve: Curves.Linear);
        tester.PumpAndSettle();

        double offsetAtItem2 = controller.Offset;

        // Now animate to item 1 which is just behind. In infinite mode this should
        // scroll forward through the remaining items, not backward.
        controller.AnimateToItem(1, duration: Ms(200), curve: Curves.Linear);
        tester.PumpAndSettle();

        Assert.True(controller.Offset > offsetAtItem2);
        Finds.OneWidget(Find.Text("Item 1"));
    }

    private static Widget BuildCarousel(
        CarouselController controller,
        Action<int>? onIndexChanged = null,
        bool weighted = false,
        bool reverse = false,
        bool itemSnapping = false,
        List<int>? flexWeights = null,
        int itemCount = 6)
    {
        return new MaterialApp(home: new Scaffold(body: weighted
            ? CarouselView.Weighted(
                flexWeights: flexWeights!,
                reverse: reverse,
                itemSnapping: itemSnapping,
                controller: controller,
                onIndexChanged: onIndexChanged,
                children: Enumerable.Range(0, itemCount)
                    .Select<int, Widget>(i => new Text($"Item {i}"))
                    .ToList())
            : new CarouselView(
                itemExtent: 300,
                reverse: reverse,
                itemSnapping: itemSnapping,
                controller: controller,
                onIndexChanged: onIndexChanged,
                children: Enumerable.Range(0, itemCount)
                    .Select<int, Widget>(i => new Text($"Item {i}"))
                    .ToList())));
    }

    [Fact(DisplayName = "CarouselView shows correct item after animation")]
    public void CarouselViewShowsCorrectItemAfterAnimation()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new CarouselController();
        AddTearDown(controller.Dispose);
        int leadingIndex = 0;

        tester.PumpWidget(BuildCarousel(controller: controller, onIndexChanged: i => leadingIndex = i));
        tester.PumpAndSettle();

        controller.AnimateToItem(3, duration: Ms(200), curve: Curves.Linear);
        tester.PumpAndSettle();

        Assert.Equal(3, controller.LeadingItem);
        Assert.Equal(3, leadingIndex);

        controller.AnimateToItem(1, duration: Ms(200), curve: Curves.Linear);
        tester.PumpAndSettle();
        Assert.Equal(1, controller.LeadingItem);
        Assert.Equal(1, leadingIndex);
    }

    [Fact(DisplayName = "CarouselView.weighted shows correct item after animation with symmetric flexWeights")]
    public void CarouselViewWeightedShowsCorrectItemAfterAnimationWithSymmetricFlexWeights()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new CarouselController();
        AddTearDown(controller.Dispose);
        int leadingIndex = 0;

        tester.PumpWidget(BuildCarousel(
            weighted: true,
            flexWeights: [2, 5, 2],
            controller: controller,
            onIndexChanged: i => leadingIndex = i));
        tester.PumpAndSettle();

        // Animate the carousel so item 4 is placed in the first position with max weight (5)
        // in `flexWeights`, resulting in item 3 as the leading item.
        controller.AnimateToItem(4, duration: Ms(200), curve: Curves.Linear);
        tester.PumpAndSettle();

        Assert.Equal(3, controller.LeadingItem);
        Assert.Equal(3, leadingIndex);
        Finds.OneWidget(Find.Text("Item 3"));
    }

    [Fact(DisplayName = "CarouselView.weighted shows correct item after animation with asymmetric flexWeights")]
    public void CarouselViewWeightedShowsCorrectItemAfterAnimationWithAsymmetricFlexWeights()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new CarouselController();
        AddTearDown(controller.Dispose);
        int leadingIndex = 0;

        tester.PumpWidget(BuildCarousel(
            weighted: true,
            flexWeights: [1, 2, 3, 4],
            controller: controller,
            onIndexChanged: i => leadingIndex = i));
        tester.PumpAndSettle();

        controller.AnimateToItem(2, duration: Ms(200), curve: Curves.Linear);
        tester.PumpAndSettle();

        Assert.Equal(0, controller.LeadingItem);
        Assert.Equal(0, leadingIndex);
    }

    [Fact(DisplayName = "CarouselView shows the correct item after dragging")]
    public void CarouselViewShowsTheCorrectItemAfterDragging()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new CarouselController();
        AddTearDown(controller.Dispose);
        int leadingIndex = 0;

        tester.PumpWidget(BuildCarousel(
            weighted: true,
            flexWeights: [2, 5, 2],
            itemSnapping: true,
            itemCount: 5,
            controller: controller,
            onIndexChanged: i => leadingIndex = i));
        tester.PumpAndSettle();

        tester.Drag(Find.ByType<CarouselView>(), new Offset(-300.0, 0));
        tester.PumpAndSettle();

        Assert.Equal(1, controller.LeadingItem);
        Assert.Equal(1, leadingIndex);
    }

    [Fact(DisplayName = "CarouselView with reverse=true reports correct leading item after animation")]
    public void CarouselViewWithReverseTrueReportsCorrectLeadingItemAfterAnimation()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new CarouselController();
        AddTearDown(controller.Dispose);
        int leadingIndex = 0;

        tester.PumpWidget(BuildCarousel(
            reverse: true,
            controller: controller,
            onIndexChanged: i => leadingIndex = i));
        tester.PumpAndSettle();

        controller.AnimateToItem(2, duration: Ms(200), curve: Curves.Linear);
        tester.PumpAndSettle();

        Assert.Equal(2, controller.LeadingItem);
        Assert.Equal(2, leadingIndex);
    }

    [Fact(DisplayName = "CarouselView.weighted with reverse=true reports correct leading item after drag")]
    public void CarouselViewWeightedWithReverseTrueReportsCorrectLeadingItemAfterDrag()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new CarouselController();
        AddTearDown(controller.Dispose);
        int leadingIndex = 0;

        tester.PumpWidget(BuildCarousel(
            weighted: true,
            reverse: true,
            itemSnapping: true,
            itemCount: 5,
            flexWeights: [2, 5, 2],
            controller: controller,
            onIndexChanged: i => leadingIndex = i));
        tester.PumpAndSettle();

        tester.Drag(Find.ByType<CarouselView>(), new Offset(300, 0));
        tester.PumpAndSettle();

        Assert.Equal(1, controller.LeadingItem);
        Assert.Equal(1, leadingIndex);
    }

    [Fact(DisplayName = "CarouselView Item clipBehavior defaults to Clip.antiAlias")]
    public void CarouselViewItemClipBehaviorDefaultsToClipAntiAlias()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CarouselView(
            itemExtent: 350,
            children: Enumerable.Range(0, 3)
                .Select<int, Widget>(index =>
                {
                    return new Text($"Item {index}");
                })
                .ToList()))));

        Material.Material material = tester.FirstWidget<Material.Material>(Find.Ancestor(
            of: Find.Text("Item 0"),
            matching: Find.ByType<Material.Material>()));

        Assert.Equal(Clip.AntiAlias, material.ClipBehavior);
    }

    [Fact(DisplayName = "CarouselView.weighted Item clipBehavior defaults to Clip.antiAlias")]
    public void CarouselViewWeightedItemClipBehaviorDefaultsToClipAntiAlias()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
            flexWeights: [1, 1, 1],
            children: Enumerable.Range(0, 3)
                .Select<int, Widget>(index =>
                {
                    return new Text($"Item {index}");
                })
                .ToList()))));

        Material.Material material = tester.FirstWidget<Material.Material>(Find.Ancestor(
            of: Find.Text("Item 0"),
            matching: Find.ByType<Material.Material>()));

        Assert.Equal(Clip.AntiAlias, material.ClipBehavior);
    }

    [Fact(DisplayName = "CarouselView Item clipBehavior respects theme")]
    public void CarouselViewItemClipBehaviorRespectsTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(carouselViewTheme: new CarouselViewThemeData(ItemClipBehavior: Clip.HardEdge));
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new CarouselView(
                itemExtent: 350,
                children: Enumerable.Range(0, 3)
                    .Select<int, Widget>(index =>
                    {
                        return new Text($"Item {index}");
                    })
                    .ToList()))));

        Material.Material material = tester.FirstWidget<Material.Material>(Find.Ancestor(
            of: Find.Text("Item 0"),
            matching: Find.ByType<Material.Material>()));

        Assert.Equal(Clip.HardEdge, material.ClipBehavior);
    }

    [Fact(DisplayName = "CarouselView.weighted item clipBehavior respects theme")]
    public void CarouselViewWeightedItemClipBehaviorRespectsTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(carouselViewTheme: new CarouselViewThemeData(ItemClipBehavior: Clip.HardEdge));
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: CarouselView.Weighted(
                flexWeights: [1, 1, 1],
                children: Enumerable.Range(0, 3)
                    .Select<int, Widget>(index =>
                    {
                        return new Text($"Item {index}");
                    })
                    .ToList()))));

        Material.Material material = tester.FirstWidget<Material.Material>(Find.Ancestor(
            of: Find.Text("Item 0"),
            matching: Find.ByType<Material.Material>()));

        Assert.Equal(Clip.HardEdge, material.ClipBehavior);
    }

    [Fact(DisplayName = "CarouselView item clipBehavior respects custom itemClipBehavior")]
    public void CarouselViewItemClipBehaviorRespectsCustomItemClipBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CarouselView(
            itemExtent: 350,
            itemClipBehavior: Clip.HardEdge,
            children: Enumerable.Range(0, 3)
                .Select<int, Widget>(index =>
                {
                    return new Text($"Item {index}");
                })
                .ToList()))));

        Material.Material material = tester.FirstWidget<Material.Material>(Find.Ancestor(
            of: Find.Text("Item 0"),
            matching: Find.ByType<Material.Material>()));

        Assert.Equal(Clip.HardEdge, material.ClipBehavior);
    }

    [Fact(DisplayName = "CarouselView.weighted item clipBehavior respects custom itemClipBehavior")]
    public void CarouselViewWeightedItemClipBehaviorRespectsCustomItemClipBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
            flexWeights: [1, 1, 1],
            itemClipBehavior: Clip.HardEdge,
            children: Enumerable.Range(0, 3)
                .Select<int, Widget>(index =>
                {
                    return new Text($"Item {index}");
                })
                .ToList()))));

        Material.Material material = tester.FirstWidget<Material.Material>(Find.Ancestor(
            of: Find.Text("Item 0"),
            matching: Find.ByType<Material.Material>()));

        Assert.Equal(Clip.HardEdge, material.ClipBehavior);
    }

    [Fact(DisplayName = "scrolls correctly in RTL")]
    public void ScrollsCorrectlyInRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Scaffold(body: new CarouselView(
                itemExtent: 600.0,
                children: [
                    new Center(key: new ValueKey<int>(0), child: new Text("Item 0")),
                    new Center(key: new ValueKey<int>(1), child: new Text("Item 1"))
                ])))));

        tester.PumpAndSettle();

        Finder item0 = Find.ByKey(new ValueKey<int>(0));
        double before = tester.GetCenter(item0).Dx;

        tester.Drag(Find.ByType<CarouselView>(), new Offset(500, 0));
        tester.PumpAndSettle();

        double after = tester.GetCenter(item0).Dx;
        Assert.True(after > before);

        ScrollableState scrollable = tester.State<ScrollableState>(Find.ByType<Scrollable>());
        Assert.Equal(AxisDirection.Left, scrollable.AxisDirection);
    }

    [Fact(DisplayName = "scrolls correctly in RTL with reverse")]
    public void ScrollsCorrectlyInRTLWithReverse()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Scaffold(body: new CarouselView(
                reverse: true,
                itemExtent: 600.0,
                children: [
                    new Center(key: new ValueKey<int>(0), child: new Text("Item 0")),
                    new Center(key: new ValueKey<int>(1), child: new Text("Item 1"))
                ])))));

        tester.PumpAndSettle();

        Finder item0 = Find.ByKey(new ValueKey<int>(0));
        double before = tester.GetCenter(item0).Dx;

        tester.Drag(Find.ByType<CarouselView>(), new Offset(-500.0, 0));
        tester.PumpAndSettle();

        double after = tester.GetCenter(item0).Dx;
        Assert.True(after < before);

        ScrollableState scrollable = tester.State<ScrollableState>(Find.ByType<Scrollable>());
        Assert.Equal(AxisDirection.Right, scrollable.AxisDirection);
    }

    [Fact(DisplayName = "snaps back to item boundary after partial scroll")]
    public void SnapsBackToItemBoundaryAfterPartialScroll()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CarouselView(
            itemExtent: 600.0,
            itemSnapping: true,
            children: [
                new SizedBox(key: new ValueKey<int>(0), width: 600, height: 600),
                new SizedBox(key: new ValueKey<int>(1), width: 600, height: 600)
            ]))));

        tester.Drag(Find.ByType<CarouselView>(), new Offset(-100.0, 0));

        tester.PumpAndSettle();

        ScrollPosition position = tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position;

        Assert.Equal(0.0, position.Pixels);
    }

    [Fact(DisplayName = "CarouselView.weighted does not crash at finite trailing scroll offset")]
    public void CarouselViewWeightedDoesNotCrashAtFiniteTrailingScrollOffset()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new CarouselController();
        AddTearDown(controller.Dispose);

        // Set the exact viewport size that caused the crash: 750 main axis extent.
        tester.Binding.SetSurfaceSize(new Size(750, 1000));
        AddTearDown(() => tester.Binding.SetSurfaceSize(null));

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: CarouselView.Weighted(
            controller: controller,
            flexWeights: [1, 7],
            children: Enumerable.Range(0, 5)
                .Select<int, Widget>(_ => new FlutterLogo())
                .ToList()))));

        Assert.Null(tester.TakeException());

        // Jump exactly to the scroll offset from the crash log (461.5)
        // to trigger the boundary geometry layout logic calculation.
        controller.JumpTo(461.5);
        tester.Pump();

        // Verify no SliverGeometry exception was thrown.
        Assert.Null(tester.TakeException());
    }

    private static Finder GetItem(int index)
    {
        return Find.Descendant(
            of: Find.ByType<CarouselView>(),
            matching: Find.Ancestor(of: Find.Text($"Item {index}"), matching: Find.ByType<Padding>()));
    }

    private static TestGesture HoverPointerOverCarouselItem(FrameworkDartTester tester, Key key)
    {
        Offset center = tester.GetCenter(Find.ByKey(key));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);

        // On hovered.
        gesture.AddPointer();
        gesture.MoveTo(center);
        return gesture;
    }

    private static void RunCarouselTest(
        FrameworkDartTester tester,
        int numberOfChildren,
        Axis scrollDirection,
        bool reverse,
        List<int>? flexWeights = null,
        bool consumeMaxWeight = true)
    {
        List<int> flexWeightsValue = flexWeights ?? [];
        var controller = new CarouselController();
        AddTearDown(controller.Dispose);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: flexWeightsValue.Count == 0
            ? new CarouselView(
                scrollDirection: scrollDirection,
                reverse: reverse,
                controller: controller,
                itemSnapping: true,
                itemExtent: 300,
                children: Enumerable.Range(0, numberOfChildren)
                    .Select<int, Widget>(index =>
                    {
                        return new Center(child: new Text($"Item {index}"));
                    })
                    .ToList())
            : CarouselView.Weighted(
                flexWeights: flexWeightsValue,
                scrollDirection: scrollDirection,
                reverse: reverse,
                controller: controller,
                itemSnapping: true,
                consumeMaxWeight: consumeMaxWeight,
                children: Enumerable.Range(0, numberOfChildren)
                    .Select<int, Widget>(index =>
                    {
                        return new Center(child: new Text($"Item {index}"));
                    })
                    .ToList()))));

        double RealOffset()
        {
            return tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position.Pixels;
        }

        // Calculate the index of the middle item.
        // The calculation depends on the scroll direction (normal or reverse).
        // For reverse scrolling, the middle item is calculated taking into account the end of the list,
        // reversing the calculation so that the item that appears in the middle when scrolling is the
        // correct one.
        // For normal scrolling, we simply get the middle item.
        int middleIndex = reverse
            ? (numberOfChildren - 1 - (int)Math.Round((numberOfChildren / 2.0)))
            : (int)Math.Round((numberOfChildren / 2.0));

        controller.AnimateToItem(middleIndex, duration: Ms(100), curve: Curves.EaseInOut);
        tester.PumpAndSettle();

        // Verify that the middle item is visible.
        Finds.OneWidget(Find.Text($"Item {middleIndex}"));
        Assert.Equal(controller.Offset, RealOffset());

        // Scroll to the first item.
        controller.AnimateToItem(0, duration: Ms(100), curve: Curves.EaseInOut);
        tester.PumpAndSettle();

        // Verify that the first item is visible.
        Finds.OneWidget(Find.Text("Item 0"));
        Assert.Equal(controller.Offset, RealOffset());
    }
}
