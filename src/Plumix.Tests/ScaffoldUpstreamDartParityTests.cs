using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/scaffold_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ScaffoldUpstreamDartParityTests : UpstreamDartTestBase
{
    // Regression test for https://github.com/flutter/flutter/issues/103741
    [Fact(DisplayName = "extendBodyBehindAppBar change should not cause the body widget lose state")]
    public void ExtendBodyBehindAppBarChangeShouldNotCauseTheBodyWidgetLoseState()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        AddTearDown(() => controller.Dispose());

        Widget BuildFrame(bool extendBodyBehindAppBar)
        {
            return new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Scaffold(
                        extendBodyBehindAppBar: extendBodyBehindAppBar,
                        resizeToAvoidBottomInset: false,
                        body: new SingleChildScrollView(
                            controller: controller,
                            child: new FlutterLogo(size: 1107)))));
        }

        tester.PumpWidget(BuildFrame(extendBodyBehindAppBar: true));
        Assert.Equal(0.0, controller.Position.Pixels);

        controller.JumpTo(100.0);
        tester.Pump();
        Assert.Equal(100.0, controller.Position.Pixels);

        tester.PumpWidget(BuildFrame(extendBodyBehindAppBar: false));
        Assert.Equal(100.0, controller.Position.Pixels);
    }

    [Fact(DisplayName = "keyboardDismissBehavior.OnDrag with drawer tests")]
    public void KeyboardDismissBehaviorOnDragWithDrawerTests()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            drawer: new Container(),
            body: new Column(children: [
                new TextField(),
                new Expanded(child: new SingleChildScrollView(
                    keyboardDismissBehavior: ScrollViewKeyboardDismissBehavior.OnDrag,
                    child: new Container(height: 1000)))
            ]))));

        Assert.False(tester.TestTextInput.IsVisible);
        Finder finder = Find.ByType<TextField>().First;
        tester.Tap(finder);
        Assert.True(tester.TestTextInput.IsVisible);

        tester.Drag(Find.ByType<SingleChildScrollView>().First, new Offset(0.0, -40.0));
        tester.PumpAndSettle();

        Assert.False(tester.TestTextInput.IsVisible);
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.PumpAndSettle();

        Assert.False(tester.TestTextInput.IsVisible);
    }

    [Fact(DisplayName = "Scaffold drawer callback test")]
    public void ScaffoldDrawerCallbackTest()
    {
        using FrameworkDartTester tester = CreateTester();
        bool isDrawerOpen = false;
        bool isEndDrawerOpen = false;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            drawer: new Container(color: MaterialColors.Blue),
            onDrawerChanged: isOpen =>
            {
                isDrawerOpen = isOpen;
            },
            endDrawer: new Container(color: MaterialColors.Green),
            onEndDrawerChanged: isOpen =>
            {
                isEndDrawerOpen = isOpen;
            },
            body: new Container())));

        ScaffoldState scaffoldState = tester.State<ScaffoldState>(Find.ByType<Scaffold>());

        scaffoldState.OpenDrawer();
        tester.PumpAndSettle();
        Assert.True(isDrawerOpen);
        scaffoldState.OpenEndDrawer();
        tester.PumpAndSettle();
        Assert.False(isDrawerOpen);

        scaffoldState.OpenEndDrawer();
        tester.PumpAndSettle();
        Assert.True(isEndDrawerOpen);
        scaffoldState.OpenDrawer();
        tester.PumpAndSettle();
        Assert.False(isEndDrawerOpen);
    }

    [Fact(DisplayName = "Scaffold drawer callback test - only call when changed")]
    public void ScaffoldDrawerCallbackTestOnlyCallWhenChanged()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/87914
        bool onDrawerChangedCalled = false;
        bool onEndDrawerChangedCalled = false;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            drawer: new Container(color: MaterialColors.Blue),
            onDrawerChanged: _ =>
            {
                onDrawerChangedCalled = true;
            },
            endDrawer: new Container(color: MaterialColors.Green),
            onEndDrawerChanged: _ =>
            {
                onEndDrawerChangedCalled = true;
            },
            body: new Container())));

        tester.FlingFrom(Offset.Zero, new Offset(10.0, 0.0), 10.0);
        Assert.False(onDrawerChangedCalled);

        tester.PumpAndSettle();

        double width = tester.GetSize(Find.ByType<MaterialApp>()).Width;
        tester.FlingFrom(new Offset(width - 1, 0.0), new Offset(-10.0, 0.0), 10.0);
        tester.PumpAndSettle();
        Assert.False(onEndDrawerChangedCalled);
    }

    [Fact(DisplayName = "ListView dismiss keyboard onDrag and keep dismissed on drawer opened test")]
    public void ListViewDismissKeyboardOnDragAndKeepDismissedOnDrawerOpenedTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var list = Enumerable.Range(0, 50)
            .Select<int, int>(i => i)
            .ToList();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);

        tester.PumpWidget(new MaterialApp(home: new Center(child: new Scaffold(
            key: scaffoldKey,
            drawer: new Container(),
            body: new Column(children: [
                new TextField(),
                new Expanded(child: new ListView(
                    keyboardDismissBehavior: ScrollViewKeyboardDismissBehavior.OnDrag,
                    children: list.Select<int, Container>(_ =>
                    {
                        return new Container(height: 50);
                    }).ToList()))
            ])))));

        Assert.False(tester.TestTextInput.IsVisible);
        Finder finder = Find.ByType<EditableText>().First;
        tester.Tap(finder);
        Assert.True(tester.TestTextInput.IsVisible);

        tester.Drag(Find.ByType<ListView>().First, new Offset(0.0, -40.0));
        tester.PumpAndSettle();

        Assert.False(tester.TestTextInput.IsVisible);
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.PumpAndSettle();

        Assert.False(tester.TestTextInput.IsVisible);
    }

    [Fact(DisplayName = "Scaffold control test")]
    public void ScaffoldControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        Key bodyKey = new UniqueKey();
        Widget Boilerplate(Widget child)
        {
            return new Localizations(
                locale: new Locale("en", "us"),
                delegates: [DefaultWidgetsLocalizations.Delegate, DefaultMaterialLocalizations.Delegate],
                child: new Directionality(textDirection: TextDirection.Ltr, child: child));
        }

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(title: new Text("Title")),
            body: new Container(key: bodyKey))));
        RenderBox bodyBox = tester.RenderObject<RenderBox>(Find.ByKey(bodyKey));
        Assert.Equal(new Size(800.0, 544.0), bodyBox.Size);

        tester.PumpWidget(Boilerplate(new MediaQuery(
            data: new MediaQueryData(ViewInsets: EdgeInsets.Only(bottom: 100.0)),
            child: new Scaffold(appBar: new AppBar(title: new Text("Title")), body: new Container(key: bodyKey)))));

        bodyBox = tester.RenderObject<RenderBox>(Find.ByKey(bodyKey));
        Assert.Equal(new Size(800.0, 444.0), bodyBox.Size);

        tester.PumpWidget(Boilerplate(new MediaQuery(
            data: new MediaQueryData(ViewInsets: EdgeInsets.Only(bottom: 100.0)),
            child: new Scaffold(
                appBar: new AppBar(title: new Text("Title")),
                body: new Container(key: bodyKey),
                resizeToAvoidBottomInset: false))));

        bodyBox = tester.RenderObject<RenderBox>(Find.ByKey(bodyKey));
        Assert.Equal(new Size(800.0, 544.0), bodyBox.Size);
    }

    [Fact(DisplayName = "Scaffold large bottom padding test")]
    public void ScaffoldLargeBottomPaddingTest()
    {
        using FrameworkDartTester tester = CreateTester();
        Key bodyKey = new UniqueKey();

        Widget Boilerplate(Widget child)
        {
            return new Localizations(
                locale: new Locale("en", "us"),
                delegates: [DefaultWidgetsLocalizations.Delegate, DefaultMaterialLocalizations.Delegate],
                child: new Directionality(textDirection: TextDirection.Ltr, child: child));
        }

        tester.PumpWidget(Boilerplate(new MediaQuery(
            data: new MediaQueryData(ViewInsets: EdgeInsets.Only(bottom: 700.0)),
            child: new Scaffold(body: new Container(key: bodyKey)))));

        RenderBox bodyBox = tester.RenderObject<RenderBox>(Find.ByKey(bodyKey));
        Assert.Equal(new Size(800.0, 0.0), bodyBox.Size);

        tester.PumpWidget(Boilerplate(new MediaQuery(
            data: new MediaQueryData(ViewInsets: EdgeInsets.Only(bottom: 500.0)),
            child: new Scaffold(body: new Container(key: bodyKey)))));

        Assert.Equal(new Size(800.0, 100.0), bodyBox.Size);

        tester.PumpWidget(Boilerplate(new MediaQuery(
            data: new MediaQueryData(ViewInsets: EdgeInsets.Only(bottom: 580.0)),
            child: new Scaffold(appBar: new AppBar(title: new Text("Title")), body: new Container(key: bodyKey)))));

        Assert.Equal(new Size(800.0, 0.0), bodyBox.Size);
    }

    [Fact(DisplayName = "Floating action entrance/exit animation")]
    public void FloatingActionEntranceExitAnimation()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(floatingActionButton: new FloatingActionButton(
            key: new ValueKey<string>("one"),
            onPressed: null,
            child: new Text("1")))));

        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(floatingActionButton: new FloatingActionButton(
            key: new ValueKey<string>("two"),
            onPressed: null,
            child: new Text("2")))));

        Assert.True(SchedulerBinding.Instance.TransientCallbackCount > 0);
        tester.PumpWidget(new Container());
        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);

        tester.PumpWidget(new MaterialApp(home: new Scaffold()));

        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(floatingActionButton: new FloatingActionButton(
            key: new ValueKey<string>("one"),
            onPressed: null,
            child: new Text("1")))));

        Assert.True(SchedulerBinding.Instance.TransientCallbackCount > 0);
    }

    [Fact(DisplayName = "Floating action button shrinks when bottom sheet becomes dominant")]
    public void FloatingActionButtonShrinksWhenBottomSheetBecomesDominant()
    {
        using FrameworkDartTester tester = CreateTester();
        var draggableController = new DraggableScrollableController();
        AddTearDown(() => draggableController.Dispose());
        double kBottomSheetDominatesPercentage = 0.3;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            floatingActionButton: new FloatingActionButton(
                key: new ValueKey<string>("one"),
                onPressed: null,
                child: new Text("1")),
            bottomSheet: new DraggableScrollableSheet(
                expand: false,
                controller: draggableController,
                builder: (_, scrollController) =>
                {
                    return new SingleChildScrollView(controller: scrollController, child: new SizedBox());
                }))));

        double GetScale() => tester.FirstWidget<ScaleTransition>(Find.ByType<ScaleTransition>()).Scale.Value;

        for (double i = 0, extent = i / 10; i <= 10; i++, extent = i / 10)
        {
            draggableController.JumpTo(extent);

            double extentRemaining = 1.0 - extent;
            if (extentRemaining < kBottomSheetDominatesPercentage)
            {
                double visValue = extentRemaining * kBottomSheetDominatesPercentage * 10;
                // since FAB uses easeIn curve, we're testing this by using the fact that
                // easeIn curve is always less than or equal to x=y curve.
                Assert.True(GetScale() <= visValue);
            }
            else
            {
                Assert.Equal(1.0, GetScale());
            }
        }
    }

    [Fact(DisplayName = "Scaffold shows scrim when bottom sheet becomes dominant")]
    public void ScaffoldShowsScrimWhenBottomSheetBecomesDominant()
    {
        using FrameworkDartTester tester = CreateTester();
        var draggableController = new DraggableScrollableController();
        AddTearDown(() => draggableController.Dispose());
        double kBottomSheetDominatesPercentage = 0.3;
        double kMinBottomSheetScrimOpacity = 0.1;
        double kMaxBottomSheetScrimOpacity = 0.6;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomSheet: new DraggableScrollableSheet(
            expand: false,
            controller: draggableController,
            builder: (_, scrollController) =>
            {
                return new SingleChildScrollView(controller: scrollController, child: new SizedBox());
            }))));

        Finder FindModalBarrier() =>
            Find.Descendant(of: Find.ByType<Scaffold>(), matching: Find.ByType<ModalBarrier>());
        double GetOpacity() => tester.FirstWidget<ModalBarrier>(FindModalBarrier()).Color!.Opacity;
        double GetExpectedOpacity(double visValue) =>
            Math.Max(kMinBottomSheetScrimOpacity, kMaxBottomSheetScrimOpacity - visValue);

        for (double i = 0, extent = i / 10; i <= 10; i++, extent = i / 10)
        {
            draggableController.JumpTo(extent);
            tester.Pump();

            double extentRemaining = 1.0 - extent;
            if (extentRemaining < kBottomSheetDominatesPercentage)
            {
                double visValue = extentRemaining * kBottomSheetDominatesPercentage * 10;

                Finds.OneWidget(FindModalBarrier());
                Near(GetExpectedOpacity(visValue), GetOpacity(), 0.02);
            }
            else
            {
                Finds.Nothing(FindModalBarrier());
            }
        }
    }

    [Fact(DisplayName = "Scaffold uses bottomSheetScrimBuilder if defined")]
    public void ScaffoldUsesBottomSheetScrimBuilderIfDefined()
    {
        using FrameworkDartTester tester = CreateTester();
        var draggableController = new DraggableScrollableController();
        AddTearDown(() => draggableController.Dispose());
        double kBottomSheetDominatesPercentage = 0.3;

        var scrimKey = new ValueKey<string>("scrim");

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            bottomSheetScrimBuilder: (_, animation) =>
            {
                return new AnimatedBuilder(
                    animation: animation,
                    builder: (_, _) =>
                    {
                        return new ColoredBox(
                            key: scrimKey,
                            color: MaterialColors.Black.WithOpacity(animation.Value));
                    });
            },
            bottomSheet: new DraggableScrollableSheet(
                expand: false,
                controller: draggableController,
                builder: (_, scrollController) =>
                {
                    return new SingleChildScrollView(controller: scrollController, child: new SizedBox());
                }))));
        Finder FindScrim() => Find.ByKey(scrimKey);
        Finder FindModalBarrier() =>
            Find.Descendant(of: Find.ByType<Scaffold>(), matching: Find.ByType<ModalBarrier>());
        double GetOpacity() => tester.FirstWidget<ColoredBox>(FindScrim()).Color.Opacity;

        for (double i = 0, extent = i / 10; i <= 10; i++, extent = i / 10)
        {
            draggableController.JumpTo(extent);
            tester.Pump();

            double extentRemaining = 1.0 - extent;
            if (extentRemaining < kBottomSheetDominatesPercentage)
            {
                double animationValue = 1 - extentRemaining / kBottomSheetDominatesPercentage;

                Finds.Nothing(FindModalBarrier());
                Finds.OneWidget(FindScrim());
                Near(animationValue, GetOpacity(), 0.02);
            }
            else
            {
                Finds.Nothing(FindScrim());
            }
        }
    }

    [Fact(DisplayName = "Floating action button directionality")]
    public void FloatingActionButtonDirectionality()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget Build(TextDirection textDirection)
        {
            return new Directionality(
                textDirection: textDirection,
                child: new MediaQuery(
                    data: new MediaQueryData(ViewInsets: EdgeInsets.Only(bottom: 200.0)),
                    child: new Scaffold(floatingActionButton: new FloatingActionButton(
                        onPressed: null,
                        child: new Text("1")))));
        }

        tester.PumpWidget(Build(TextDirection.Ltr));

        Assert.Equal(new Offset(756.0, 356.0), tester.GetCenter(Find.ByType<FloatingActionButton>()));

        tester.PumpWidget(Build(TextDirection.Rtl));
        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);

        Assert.Equal(new Offset(44.0, 356.0), tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "Floating Action Button bottom padding not consumed by viewInsets")]
    public void FloatingActionButtonBottomPaddingNotConsumedByViewInsets()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Scaffold(
                resizeToAvoidBottomInset: false,
                body: new Container(),
                floatingActionButton: new Placeholder()));

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(ViewPadding: EdgeInsets.Only(bottom: 20.0)),
            child: child));
        Offset initialPoint = tester.GetCenter(Find.ByType<Placeholder>());
        Near(600.0 - 20.0 - 16.0, tester.GetBottomLeft(Find.ByType<Placeholder>()).Dy);

        // Consume bottom padding - as if by the keyboard opening
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(
                ViewPadding: EdgeInsets.Only(bottom: 20),
                ViewInsets: EdgeInsets.Only(bottom: 300)),
            child: child));
        Offset finalPoint = tester.GetCenter(Find.ByType<Placeholder>());
        Assert.Equal(finalPoint, initialPoint);
    }

    [DebugOnlyFact(DisplayName = "viewPadding change should trigger _ScaffoldLayout re-layout")]
    public void ViewPaddingChangeShouldTriggerScaffoldLayoutReLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(EdgeInsets viewPadding)
        {
            return new MediaQuery(
                data: new MediaQueryData(ViewPadding: viewPadding),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Scaffold(
                        resizeToAvoidBottomInset: false,
                        body: new Container(),
                        floatingActionButton: new Placeholder())));
        }

        tester.PumpWidget(BuildFrame(EdgeInsets.Only(bottom: 300)));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<CustomMultiChildLayout>());
        Assert.False(renderBox.DebugNeedsLayout);

        tester.PumpWidget(BuildFrame(EdgeInsets.Only(bottom: 400)), phase: EnginePhase.Build);

        Assert.True(renderBox.DebugNeedsLayout);
    }

    [Fact(DisplayName = "Drawer scrolling")]
    public void DrawerScrolling()
    {
        using FrameworkDartTester tester = CreateTester();
        Key drawerKey = new UniqueKey();
        double appBarHeight = 256.0;

        var scrollOffset = new ScrollController();
        AddTearDown(() => scrollOffset.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            drawer: new Drawer(
                key: drawerKey,
                child: new ListView(
                    dragStartBehavior: DragStartBehavior.Down,
                    controller: scrollOffset,
                    children: Enumerable.Range(0, 10)
                        .Select<int, Widget>(index => new SizedBox(height: 100.0, child: new Text($"D{index}")))
                        .ToList())),
            body: new CustomScrollView(slivers: [
                new SliverAppBar(
                    pinned: true,
                    expandedHeight: appBarHeight,
                    title: new Text("Title"),
                    flexibleSpace: new FlexibleSpaceBar(title: new Text("Title"))),
                new SliverPadding(
                    padding: EdgeInsets.Only(top: appBarHeight),
                    sliver: SliverList.Builder(
                        itemCount: 10,
                        itemBuilder: (_, index) =>
                        {
                            return new SizedBox(height: 100.0, child: new Text($"B{index}"));
                        }))
            ]))));

        ScaffoldState state = tester.FirstState<ScaffoldState>(Find.ByType<Scaffold>());
        state.OpenDrawer();

        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Equal(0.0, scrollOffset.Offset);

        double scrollDelta = 80.0;
        tester.Drag(Find.ByKey(drawerKey), new Offset(0.0, -scrollDelta));
        tester.Pump();

        Assert.Equal(scrollDelta, scrollOffset.Offset);

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<AppBar>());
        Assert.Equal(appBarHeight, renderBox.Size.Height);
    }

    private static Widget BuildStatusBarTestApp()
    {
        return new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.Only(top: 25.0)),
            child: new Scaffold(body: new CustomScrollView(
                primary: true,
                slivers: [
                    new SliverAppBar(title: new Text("Title")),
                    SliverList.Builder(
                        itemCount: 20,
                        itemBuilder: (_, index) =>
                        {
                            return new SizedBox(height: 100.0, child: new Text($"{index}"));
                        })
                ]))));
    }

    [Theory(DisplayName = "No status bar when primary is false")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void NoStatusBarWhenPrimaryIsFalse(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: PlatformDefaults.DebugTargetPlatformOverride),
            home: new MediaQuery(
                data: new MediaQueryData(Padding: EdgeInsets.Only(top: 25.0)),
                child: new Scaffold(
                    primary: false,
                    body: new CustomScrollView(
                        primary: true,
                        slivers: [
                            new SliverAppBar(title: new Text("Title")),
                            SliverList.Builder(
                                itemCount: 20,
                                itemBuilder: (_, index) =>
                                {
                                    return new SizedBox(height: 100.0, child: new Text($"{index}"));
                                })
                        ])))));
        ScrollableState scrollable = tester.State<ScrollableState>(Find.ByType<Scrollable>());
        scrollable.Position.JumpTo(500.0);
        Assert.Equal(500.0, scrollable.Position.Pixels);
        tester.TapAt(new Offset(100.0, 10.0));
        tester.PumpAndSettle();
        Assert.Equal(500.0, scrollable.Position.Pixels);
    }

    // Regression test for https://github.com/flutter/flutter/issues/175062
    [Theory(DisplayName = "Top of Scaffold is not blocked when primary is false")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void TopOfScaffoldIsNotBlockedWhenPrimaryIsFalse(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        bool receivedTap = false;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: PlatformDefaults.DebugTargetPlatformOverride),
            home: new MediaQuery(
                data: new MediaQueryData(Padding: EdgeInsets.Only(top: MaterialConstants.ToolbarHeight)),
                child: new Scaffold(
                    appBar: new AppBar(
                        primary: false,
                        title: new GestureDetector(
                            onTap: () =>
                            {
                                receivedTap = true;
                            },
                            child: new Text("Title"))),
                    primary: false,
                    body: new Text("Scaffold")))));
        tester.PumpAndSettle();
        tester.Tap(Find.Text("Title"));
        tester.PumpAndSettle();
        Assert.True(receivedTap);
    }

    [Fact(DisplayName = "Tapping the status bar scrolls to top with ease out curve animation")]
    public void TappingTheStatusBarScrollsToTopWithEaseOutCurveAnimation()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.IOS);
        using FrameworkDartTester tester = CreateTester();
        int duration = 1000;
        List<double> stops = [0.842, 0.959, 0.993, 1.0];
        double scrollOffset = 1000;

        tester.PumpWidget(BuildStatusBarTestApp());
        ScrollableState scrollable = tester.State<ScrollableState>(Find.ByType<Scrollable>());
        scrollable.Position.JumpTo(scrollOffset);

        WidgetsBinding.Instance.HandleStatusBarTap();
        tester.Pump(TimeSpan.Zero);
        Assert.Equal(scrollOffset, scrollable.Position.Pixels);

        for (int i = 0; i < stops.Count; i++)
        {
            tester.Pump(Ms((int)(duration / stops.Count)));
            // Scroll pixel position is very long double, compare with floored int
            // pixel position
            Assert.Equal((int)(scrollOffset * (1 - stops[i])), (int)scrollable.Position.Pixels);
        }

        // Finally stops at the top.
        Assert.Equal(0.0, scrollable.Position.Pixels);
    }

    [Fact(DisplayName = "status bar tap only scrolls the foregrounded primary controller")]
    public void StatusBarTapOnlyScrollsTheForegroundedPrimaryController()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.IOS);
        using FrameworkDartTester tester = CreateTester();
        var app = new MaterialApp(
            initialRoute: "a",
            onGenerateInitialRoutes: _ =>
            {
                return [
                    new MaterialPageRoute<object?>(builder: _ => new ScaffoldWithPrimaryScrollView()),
                    new MaterialPageRoute<object?>(builder: _ => new ScaffoldWithPrimaryScrollView())
                ];
            },
            onGenerateRoute: _ => throw new NotImplementedException());
        tester.PumpWidget(app);

        IEnumerable<ScrollableState> scrollables = tester.StateList<ScrollableState>(Find.Descendant(
            of: Find.ByType<ScaffoldWithPrimaryScrollView>(skipOffstage: false),
            matching: Find.ByType<Scrollable>(skipOffstage: false),
            skipOffstage: false));

        ScrollableState[] states = [.. scrollables];
        ScrollableState scrollable1 = states[0];
        ScrollableState scrollable2 = states[1];
        Assert.Equal(1000.0, scrollable1.Position.Pixels);
        Assert.Equal(1000.0, scrollable2.Position.Pixels);

        WidgetsBinding.Instance.HandleStatusBarTap();
        tester.PumpAndSettle();

        Assert.Equal(1000.0, scrollable1.Position.Pixels);
        Assert.Equal(0.0, scrollable2.Position.Pixels);
    }

    [Fact(DisplayName = "Bottom sheet cannot overlap app bar")]
    public void BottomSheetCannotOverlapAppBar()
    {
        using FrameworkDartTester tester = CreateTester();
        Key sheetKey = new UniqueKey();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.Android, useMaterial3: false),
            home: new Scaffold(
                appBar: new AppBar(title: new Text("Title")),
                body: new Builder(builder: context =>
                {
                    return new GestureDetector(
                        onTap: () =>
                        {
                            Scaffold.Of(context).ShowBottomSheet(_ =>
                            {
                                return new Container(key: sheetKey, color: MaterialColors.Blue[500]);
                            });
                        },
                        child: new Text("X"));
                }))));
        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromSeconds(1));

        RenderBox appBarBox = tester.RenderObject<RenderBox>(Find.ByType<AppBar>());
        RenderBox sheetBox = tester.RenderObject<RenderBox>(Find.ByKey(sheetKey));

        Offset appBarBottomRight = appBarBox.LocalToGlobal(appBarBox.Size.BottomRight(Offset.Zero));
        Offset sheetTopRight = sheetBox.LocalToGlobal(sheetBox.Size.TopRight(Offset.Zero));

        Assert.Equal(sheetTopRight, appBarBottomRight);
    }

    [Fact(DisplayName = "BottomSheet bottom padding is not consumed by viewInsets")]
    public void BottomSheetBottomPaddingIsNotConsumedByViewInsets()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Scaffold(
                resizeToAvoidBottomInset: false,
                body: new Container(),
                bottomSheet: new Placeholder()));

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.Only(bottom: 20.0)),
            child: child));
        Offset initialPoint = tester.GetCenter(Find.ByType<Placeholder>());
        // Consume bottom padding - as if by the keyboard opening
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(
                ViewPadding: EdgeInsets.Only(bottom: 20),
                ViewInsets: EdgeInsets.Only(bottom: 300)),
            child: child));
        Offset finalPoint = tester.GetCenter(Find.ByType<Placeholder>());
        Assert.Equal(finalPoint, initialPoint);
    }

    [Fact(DisplayName = "Persistent bottom buttons are persistent")]
    public void PersistentBottomButtonsArePersistent()
    {
        using FrameworkDartTester tester = CreateTester();
        bool didPressButton = false;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            body: new SingleChildScrollView(child: new Container(
                color: MaterialColors.Amber[500],
                height: 5000.0,
                child: new Text("body"))),
            persistentFooterButtons: [
                new TextButton(
                    onPressed: () =>
                    {
                        didPressButton = true;
                    },
                    child: new Text("X"))
            ])));

        tester.Drag(Find.ByType<SingleChildScrollView>(), new Offset(0.0, -1000.0));
        Assert.False(didPressButton);
        tester.Tap(Find.Text("X"));
        Assert.True(didPressButton);
    }

    [Fact(DisplayName = "Persistent bottom buttons alignment")]
    public void PersistentBottomButtonsAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildApp(AlignmentDirectional persistentAlignment)
        {
            return new MaterialApp(home: new Scaffold(
                body: new SingleChildScrollView(child: new Container(
                    color: MaterialColors.Amber[500],
                    height: 5000.0,
                    child: new Text("body"))),
                persistentFooterAlignment: persistentAlignment,
                persistentFooterButtons: [new TextButton(onPressed: () => { }, child: new Text("X"))]));
        }

        tester.PumpWidget(BuildApp(AlignmentDirectional.CenterEnd));
        Finder footerButton = Find.ByType<TextButton>();
        Assert.Equal(800.0 - 8.0, tester.GetTopRight(footerButton).Dx);

        tester.PumpWidget(BuildApp(AlignmentDirectional.Center));
        footerButton = Find.ByType<TextButton>();
        Assert.Equal(800.0 / 2, tester.GetCenter(footerButton).Dx);

        tester.PumpWidget(BuildApp(AlignmentDirectional.CenterStart));
        footerButton = Find.ByType<TextButton>();
        Assert.Equal(8.0, tester.GetTopLeft(footerButton).Dx);
    }

    [Fact(DisplayName = "Persistent bottom buttons apply media padding")]
    public void PersistentBottomButtonsApplyMediaPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(Padding: EdgeInsets.FromLTRB(10.0, 20.0, 30.0, 40.0)),
                child: new Scaffold(
                    body: new SingleChildScrollView(child: new Container(
                        color: MaterialColors.Amber[500],
                        height: 5000.0,
                        child: new Text("body"))),
                    persistentFooterButtons: [new Placeholder()]))));

        Finder buttonsBar = Find.Ancestor(of: Find.ByType<OverflowBar>(), matching: Find.ByType<Padding>()).First;
        Assert.Equal(new Offset(10.0, 560.0), tester.GetBottomLeft(buttonsBar));
        Assert.Equal(new Offset(770.0, 560.0), tester.GetBottomRight(buttonsBar));
    }

    [Fact(DisplayName = "persistentFooterButtons with bottomNavigationBar apply SafeArea properly")]
    public void PersistentFooterButtonsWithBottomNavigationBarApplySafeAreaProperly()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/pull/92039
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new MediaQuery(
                data: new MediaQueryData(ViewPadding: EdgeInsets.FromLTRB(0.0, 0.0, 0.0, 40.0)),
                child: new Scaffold(
                    body: new SingleChildScrollView(child: new Container(
                        color: MaterialColors.Amber[500],
                        height: 5000.0,
                        child: new Text("body"))),
                    bottomNavigationBar: new BottomNavigationBar(items: [
                        new BottomNavigationBarItem(icon: new Icon(Icons.Home), label: "Home"),
                        new BottomNavigationBarItem(icon: new Icon(Icons.Business), label: "Business"),
                        new BottomNavigationBarItem(icon: new Icon(Icons.School), label: "School")
                    ]),
                    persistentFooterButtons: [new Placeholder()]))));

        Finder buttonsBar = Find.Ancestor(of: Find.ByType<OverflowBar>(), matching: Find.ByType<Padding>()).First;
        // The SafeArea of the persistentFooterButtons should not pad below them
        // since they are stacked on top of the bottomNavigationBar. The
        // bottomNavigationBar will handle the padding instead.
        // 488 represents the height of the persistentFooterButtons, with the bottom
        // of the screen being 600. If the 40 pixels of bottom padding were being
        // errantly applied, the buttons would be higher (448).
        Assert.Equal(new Offset(0.0, 488.0), tester.GetTopLeft(buttonsBar));
    }

    [Fact(DisplayName = "Persistent bottom buttons bottom padding is not consumed by viewInsets")]
    public void PersistentBottomButtonsBottomPaddingIsNotConsumedByViewInsets()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Scaffold(
                resizeToAvoidBottomInset: false,
                body: new Container(),
                persistentFooterButtons: [new Placeholder()]));

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.Only(bottom: 20.0)),
            child: child));
        Offset initialPoint = tester.GetCenter(Find.ByType<Placeholder>());
        // Consume bottom padding - as if by the keyboard opening
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(
                ViewPadding: EdgeInsets.Only(bottom: 20),
                ViewInsets: EdgeInsets.Only(bottom: 300)),
            child: child));
        Offset finalPoint = tester.GetCenter(Find.ByType<Placeholder>());
        Assert.Equal(finalPoint, initialPoint);
    }

    [Fact(DisplayName = "Persistent bottom buttons can apply decoration")]
    public void PersistentBottomButtonsCanApplyDecoration()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(Padding: EdgeInsets.FromLTRB(10.0, 20.0, 30.0, 40.0)),
                child: new Scaffold(
                    body: new SingleChildScrollView(child: new Container(
                        color: MaterialColors.Amber[500],
                        height: 5000.0,
                        child: new Text("body"))),
                    persistentFooterDecoration: new BoxDecoration(
                        Border: new Border(top: new BorderSide(color: MaterialColors.Red))),
                    persistentFooterButtons: [new Placeholder()]))));

        Finder persistentFooter = Find.Ancestor(
            of: Find.ByType<OverflowBar>(),
            matching: Find.ByType<Container>()).First;
        Decoration decoration = tester.Widget<Container>(persistentFooter).Decoration!;

        Assert.IsAssignableFrom<BoxDecoration>(decoration);
        Assert.Equal(MaterialColors.Red, (((BoxDecoration)decoration)).Border!.Top.Color);
    }

    private static void ExpectBackIcon(FrameworkDartTester tester, IconData expectedIcon)
    {
        var rootKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
        var routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = _ => new Container(key: rootKey, child: new Text("Home")),
            ["/scaffold"] = _ => new Scaffold(appBar: new AppBar(), body: new Text("Scaffold"))
        };
        tester.PumpWidget(new MaterialApp(routes: routes));

        Navigator.PushNamed(rootKey.CurrentContext!, "/scaffold");
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Icon icon = tester.Widget<Icon>(Find.ByType<Icon>());
        Assert.Equal(expectedIcon, icon.IconData);
    }

    [Theory(DisplayName = "Back arrow uses correct default")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void BackArrowUsesCorrectDefault(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        ExpectBackIcon(tester, Icons.ArrowBack);
    }

    [Theory(DisplayName = "Back arrow uses correct default")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void BackArrowUsesCorrectDefault2(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        ExpectBackIcon(tester, Icons.ArrowBackIosNewRounded);
    }

    private static void ExpectCloseIcon(FrameworkDartTester tester, Func<PageRoute> routeBuilder)
    {
        IconData expectedIcon = Icons.Close;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(appBar: new AppBar(), body: new Text("Page 1"))));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).Push(routeBuilder());

        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Icon icon = tester.Widget<Icon>(Find.ByType<Icon>());
        Assert.Equal(expectedIcon, icon.IconData);
        Finds.OneWidget(Find.ByKey(StandardComponentType.CloseButton.Key()));
    }

    private static PageRoute MaterialRouteBuilder()
    {
        return new MaterialPageRoute<object?>(
            builder: _ =>
            {
                return new Scaffold(appBar: new AppBar(), body: new Text("Page 2"));
            },
            fullscreenDialog: true);
    }

    private static PageRoute PageRouteBuilder()
    {
        return new PageRouteBuilder(
            pageBuilder: (_, _, _) =>
            {
                return new Scaffold(appBar: new AppBar(), body: new Text("Page 2"));
            },
            fullscreenDialog: true);
    }

    private static PageRoute CustomPageRouteBuilder()
    {
        return new CustomPageRoute(
            builder: _ =>
            {
                return new Scaffold(appBar: new AppBar(), body: new Text("Page 2"));
            },
            fullscreenDialog: true);
    }

    [Theory(DisplayName = "Close button shows correctly")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CloseButtonShowsCorrectly(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        ExpectCloseIcon(tester, MaterialRouteBuilder);
    }

    [Theory(DisplayName = "Close button shows correctly with PageRouteBuilder")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CloseButtonShowsCorrectlyWithPageRouteBuilder(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        ExpectCloseIcon(tester, PageRouteBuilder);
    }

    [Theory(DisplayName = "Close button shows correctly with custom page route")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CloseButtonShowsCorrectlyWithCustomPageRoute(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        ExpectCloseIcon(tester, CustomPageRouteBuilder);
    }

    [Fact(DisplayName = "body size with container")]
    public void BodySizeWithContainer()
    {
        using FrameworkDartTester tester = CreateTester();
        Key testKey = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new Scaffold(body: new Container(key: testKey)))));
        Assert.Equal(new Size(800.0, 600.0), tester.Element(Find.ByKey(testKey)).Size);
        Assert.Equal(Offset.Zero, tester.RenderObject<RenderBox>(Find.ByKey(testKey)).LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "body size with sized container")]
    public void BodySizeWithSizedContainer()
    {
        using FrameworkDartTester tester = CreateTester();
        Key testKey = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new Scaffold(body: new Container(key: testKey, height: 100.0)))));
        Assert.Equal(new Size(800.0, 100.0), tester.Element(Find.ByKey(testKey)).Size);
        Assert.Equal(Offset.Zero, tester.RenderObject<RenderBox>(Find.ByKey(testKey)).LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "body size with centered container")]
    public void BodySizeWithCenteredContainer()
    {
        using FrameworkDartTester tester = CreateTester();
        Key testKey = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new Scaffold(body: new Center(child: new Container(key: testKey))))));
        Assert.Equal(new Size(800.0, 600.0), tester.Element(Find.ByKey(testKey)).Size);
        Assert.Equal(Offset.Zero, tester.RenderObject<RenderBox>(Find.ByKey(testKey)).LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "body size with button")]
    public void BodySizeWithButton()
    {
        using FrameworkDartTester tester = CreateTester();
        Key testKey = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new Scaffold(body: new TextButton(key: testKey, onPressed: () => { }, child: new Text(""))))));
        Assert.Equal(new Size(64.0, 48.0), tester.Element(Find.ByKey(testKey)).Size);
        Assert.Equal(Offset.Zero, tester.RenderObject<RenderBox>(Find.ByKey(testKey)).LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "body size with extendBody")]
    public void BodySizeWithExtendBody()
    {
        using FrameworkDartTester tester = CreateTester();
        Key bodyKey = new UniqueKey();
        double mediaQueryBottom = default;

        Widget BuildFrame(bool extendBody, bool? resizeToAvoidBottomInset = null, double viewInsetBottom = 0.0)
        {
            return new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MediaQuery(
                    data: new MediaQueryData(ViewInsets: EdgeInsets.Only(bottom: viewInsetBottom)),
                    child: new Scaffold(
                        resizeToAvoidBottomInset: resizeToAvoidBottomInset,
                        extendBody: extendBody,
                        body: new Builder(builder: context =>
                        {
                            mediaQueryBottom = MediaQuery.PaddingOf(context).Bottom;
                            return new Container(key: bodyKey);
                        }),
                        bottomNavigationBar: new BottomAppBar(child: new SizedBox(height: 48.0)))));
        }

        tester.PumpWidget(BuildFrame(extendBody: true));
        Assert.Equal(new Size(800.0, 600.0), tester.GetSize(Find.ByKey(bodyKey)));
        Assert.Equal(48.0, mediaQueryBottom);

        tester.PumpWidget(BuildFrame(extendBody: false));
        Assert.Equal(new Size(800.0, 552.0), tester.GetSize(Find.ByKey(bodyKey))); // 552 = 600 - 48 (BAB height)
        Assert.Equal(0.0, mediaQueryBottom);

        // If resizeToAvoidBottomInsets is false, same results as if it was unspecified (null).
        tester.PumpWidget(BuildFrame(extendBody: true, resizeToAvoidBottomInset: false, viewInsetBottom: 100.0));
        Assert.Equal(new Size(800.0, 600.0), tester.GetSize(Find.ByKey(bodyKey)));
        Assert.Equal(48.0, mediaQueryBottom);

        tester.PumpWidget(BuildFrame(extendBody: false, resizeToAvoidBottomInset: false, viewInsetBottom: 100.0));
        Assert.Equal(new Size(800.0, 552.0), tester.GetSize(Find.ByKey(bodyKey)));
        Assert.Equal(0.0, mediaQueryBottom);

        // If resizeToAvoidBottomInsets is true and viewInsets.bottom is > the bottom
        // navigation bar's height then the body always resizes and the MediaQuery
        // isn't adjusted. This case corresponds to the keyboard appearing.
        tester.PumpWidget(BuildFrame(extendBody: true, resizeToAvoidBottomInset: true, viewInsetBottom: 100.0));
        Assert.Equal(new Size(800.0, 500.0), tester.GetSize(Find.ByKey(bodyKey)));
        Assert.Equal(0.0, mediaQueryBottom);

        tester.PumpWidget(BuildFrame(extendBody: false, resizeToAvoidBottomInset: true, viewInsetBottom: 100.0));
        Assert.Equal(new Size(800.0, 500.0), tester.GetSize(Find.ByKey(bodyKey)));
        Assert.Equal(0.0, mediaQueryBottom);
    }

    [Fact(DisplayName = "body size with extendBodyBehindAppBar")]
    public void BodySizeWithExtendBodyBehindAppBar()
    {
        using FrameworkDartTester tester = CreateTester();
        Key appBarKey = new UniqueKey();
        Key bodyKey = new UniqueKey();

        double appBarHeight = 100;
        double windowPaddingTop = 24;
        bool fixedHeightAppBar = default;
        double mediaQueryTop = default;

        Widget BuildFrame(bool extendBodyBehindAppBar, bool hasAppBar)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(Padding: EdgeInsets.Only(top: windowPaddingTop)),
                    child: new Builder(builder: _ =>
                    {
                        return new Scaffold(
                            extendBodyBehindAppBar: extendBodyBehindAppBar,
                            appBar: !hasAppBar
                                ? null
                                : new PreferredSize(
                                    key: appBarKey,
                                    preferredSize: Size.FromHeight(appBarHeight),
                                    child: new Container(constraints: new BoxConstraints(
                                        MinHeight: appBarHeight,
                                        MaxHeight: fixedHeightAppBar ? appBarHeight : double.PositiveInfinity))),
                            body: new Builder(builder: context =>
                            {
                                mediaQueryTop = MediaQuery.PaddingOf(context).Top;
                                return new Container(key: bodyKey);
                            }));
                    })));
        }

        fixedHeightAppBar = false;

        // When an appbar is provided, the Scaffold's body is built within a
        // MediaQuery with padding.top = 0, and the appBar's maxHeight is
        // constrained to its preferredSize.height + the original MediaQuery
        // padding.top. When extendBodyBehindAppBar is true, an additional
        // inner MediaQuery is added around the Scaffold's body with padding.top
        // equal to the overall height of the appBar. See _BodyBuilder in
        // material/scaffold.dart.
        tester.PumpWidget(BuildFrame(extendBodyBehindAppBar: true, hasAppBar: true));
        Assert.Equal(new Size(800.0, 600.0), tester.GetSize(Find.ByKey(bodyKey)));
        Assert.Equal(new Size(800.0, appBarHeight + windowPaddingTop), tester.GetSize(Find.ByKey(appBarKey)));
        Assert.Equal(appBarHeight + windowPaddingTop, mediaQueryTop);

        tester.PumpWidget(BuildFrame(extendBodyBehindAppBar: true, hasAppBar: false));
        Assert.Equal(new Size(800.0, 600.0), tester.GetSize(Find.ByKey(bodyKey)));
        Finds.Nothing(Find.ByKey(appBarKey));
        Assert.Equal(windowPaddingTop, mediaQueryTop);

        tester.PumpWidget(BuildFrame(extendBodyBehindAppBar: false, hasAppBar: true));
        Assert.Equal(new Size(800.0, 600.0 - appBarHeight - windowPaddingTop), tester.GetSize(Find.ByKey(bodyKey)));
        Assert.Equal(new Size(800.0, appBarHeight + windowPaddingTop), tester.GetSize(Find.ByKey(appBarKey)));
        Assert.Equal(0.0, mediaQueryTop);

        tester.PumpWidget(BuildFrame(extendBodyBehindAppBar: false, hasAppBar: false));
        Assert.Equal(new Size(800.0, 600.0), tester.GetSize(Find.ByKey(bodyKey)));
        Finds.Nothing(Find.ByKey(appBarKey));
        Assert.Equal(windowPaddingTop, mediaQueryTop);

        fixedHeightAppBar = true;

        tester.PumpWidget(BuildFrame(extendBodyBehindAppBar: true, hasAppBar: true));
        Assert.Equal(new Size(800.0, 600.0), tester.GetSize(Find.ByKey(bodyKey)));
        Assert.Equal(new Size(800.0, appBarHeight), tester.GetSize(Find.ByKey(appBarKey)));
        Assert.Equal(appBarHeight, mediaQueryTop);

        tester.PumpWidget(BuildFrame(extendBodyBehindAppBar: true, hasAppBar: false));
        Assert.Equal(new Size(800.0, 600.0), tester.GetSize(Find.ByKey(bodyKey)));
        Finds.Nothing(Find.ByKey(appBarKey));
        Assert.Equal(windowPaddingTop, mediaQueryTop);

        tester.PumpWidget(BuildFrame(extendBodyBehindAppBar: false, hasAppBar: true));
        Assert.Equal(new Size(800.0, 600.0 - appBarHeight), tester.GetSize(Find.ByKey(bodyKey)));
        Assert.Equal(new Size(800.0, appBarHeight), tester.GetSize(Find.ByKey(appBarKey)));
        Assert.Equal(0.0, mediaQueryTop);

        tester.PumpWidget(BuildFrame(extendBodyBehindAppBar: false, hasAppBar: false));
        Assert.Equal(new Size(800.0, 600.0), tester.GetSize(Find.ByKey(bodyKey)));
        Finds.Nothing(Find.ByKey(appBarKey));
        Assert.Equal(windowPaddingTop, mediaQueryTop);
    }

    [Fact(DisplayName = "Open drawer hides underlying semantics tree")]
    public void OpenDrawerHidesUnderlyingSemanticsTree()
    {
        using FrameworkDartTester tester = CreateTester();
        string bodyLabel = "I am the body";
        string persistentFooterButtonLabel = "a button on the bottom";
        string bottomNavigationBarLabel = "a bar in an app";
        string floatingActionButtonLabel = "I float in space";
        string drawerLabel = "I am the reason for this test";

        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            body: new Text(bodyLabel),
            persistentFooterButtons: [new Text(persistentFooterButtonLabel)],
            bottomNavigationBar: new Text(bottomNavigationBarLabel),
            floatingActionButton: new Text(floatingActionButtonLabel),
            drawer: new Drawer(child: new Text(drawerLabel)))));

        Assert.NotEmpty(semantics.NodesWith(label: bodyLabel));
        Assert.NotEmpty(semantics.NodesWith(label: persistentFooterButtonLabel));
        Assert.NotEmpty(semantics.NodesWith(label: bottomNavigationBarLabel));
        Assert.NotEmpty(semantics.NodesWith(label: floatingActionButtonLabel));
        Assert.Empty(semantics.NodesWith(label: drawerLabel));

        ScaffoldState state = tester.FirstState<ScaffoldState>(Find.ByType<Scaffold>());
        state.OpenDrawer();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Empty(semantics.NodesWith(label: bodyLabel));
        Assert.Empty(semantics.NodesWith(label: persistentFooterButtonLabel));
        Assert.Empty(semantics.NodesWith(label: bottomNavigationBarLabel));
        Assert.Empty(semantics.NodesWith(label: floatingActionButtonLabel));
        Assert.NotEmpty(semantics.NodesWith(label: drawerLabel));

        semantics.Dispose();
    }

    [Fact(DisplayName = "Scaffold and extreme window padding")]
    public void ScaffoldAndExtremeWindowPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        Key appBar = new UniqueKey();
        Key body = new UniqueKey();
        Key floatingActionButton = new UniqueKey();
        Key persistentFooterButton = new UniqueKey();
        Key drawer = new UniqueKey();
        Key bottomNavigationBar = new UniqueKey();
        Key insideAppBar = new UniqueKey();
        Key insideBody = new UniqueKey();
        Key insideFloatingActionButton = new UniqueKey();
        Key insidePersistentFooterButton = new UniqueKey();
        Key insideDrawer = new UniqueKey();
        Key insideBottomNavigationBar = new UniqueKey();
        tester.PumpWidget(new Localizations(
            locale: new Locale("en", "us"),
            delegates: [DefaultWidgetsLocalizations.Delegate, DefaultMaterialLocalizations.Delegate],
            child: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new MediaQuery(
                    data: new MediaQueryData(
                        Padding: EdgeInsets.Only(left: 20.0, top: 30.0, right: 50.0, bottom: 60.0),
                        ViewInsets: EdgeInsets.Only(bottom: 200.0)),
                    child: new Scaffold(
                        drawerDragStartBehavior: DragStartBehavior.Down,
                        appBar: new PreferredSize(
                            preferredSize: new Size(11.0, 13.0),
                            child: new Container(
                                key: appBar,
                                child: new SafeArea(child: new Placeholder(key: insideAppBar)))),
                        body: new Container(key: body, child: new SafeArea(child: new Placeholder(key: insideBody))),
                        floatingActionButton: new SizedBox(
                            key: floatingActionButton,
                            width: 77.0,
                            height: 77.0,
                            child: new SafeArea(child: new Placeholder(key: insideFloatingActionButton))),
                        persistentFooterButtons: [
                            new SizedBox(
                                key: persistentFooterButton,
                                width: 100.0,
                                height: 90.0,
                                child: new SafeArea(child: new Placeholder(key: insidePersistentFooterButton)))
                        ],
                        drawer: new SizedBox(
                            key: drawer,
                            width: 204.0,
                            child: new SafeArea(child: new Placeholder(key: insideDrawer))),
                        bottomNavigationBar: new SizedBox(
                            key: bottomNavigationBar,
                            height: 85.0,
                            child: new SafeArea(child: new Placeholder(key: insideBottomNavigationBar))))))));
        // open drawer
        tester.FlingFrom(new Offset(795.0, 5.0), new Offset(-200.0, 0.0), 10.0);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 800.0, 43.0), tester.GetRect(Find.ByKey(appBar)));
        Assert.Equal(Rect.FromLTRB(0.0, 43.0, 800.0, 400.0), tester.GetRect(Find.ByKey(body)));
        Near(Rect.FromLTRB(36.0, 307.0, 113.0, 384.0), tester.GetRect(Find.ByKey(floatingActionButton)));
        Assert.Equal(
            Rect.FromLTRB(28.0, 417.0, 128.0, 507.0),
            tester.GetRect(Find.ByKey(persistentFooterButton))); // Includes 8px each top/bottom padding.
        Assert.Equal(Rect.FromLTRB(596.0, 0.0, 800.0, 600.0), tester.GetRect(Find.ByKey(drawer)));
        Assert.Equal(Rect.FromLTRB(0.0, 515.0, 800.0, 600.0), tester.GetRect(Find.ByKey(bottomNavigationBar)));
        Assert.Equal(Rect.FromLTRB(20.0, 30.0, 750.0, 43.0), tester.GetRect(Find.ByKey(insideAppBar)));
        Assert.Equal(Rect.FromLTRB(20.0, 43.0, 750.0, 400.0), tester.GetRect(Find.ByKey(insideBody)));
        Near(Rect.FromLTRB(36.0, 307.0, 113.0, 384.0), tester.GetRect(Find.ByKey(insideFloatingActionButton)));
        Assert.Equal(
            Rect.FromLTRB(28.0, 417.0, 128.0, 507.0),
            tester.GetRect(Find.ByKey(insidePersistentFooterButton)));
        Assert.Equal(Rect.FromLTRB(596.0, 30.0, 750.0, 540.0), tester.GetRect(Find.ByKey(insideDrawer)));
        Assert.Equal(Rect.FromLTRB(20.0, 515.0, 750.0, 540.0), tester.GetRect(Find.ByKey(insideBottomNavigationBar)));
    }

    [Fact(DisplayName = "Scaffold and extreme window padding - persistent footer buttons only")]
    public void ScaffoldAndExtremeWindowPaddingPersistentFooterButtonsOnly()
    {
        using FrameworkDartTester tester = CreateTester();
        Key appBar = new UniqueKey();
        Key body = new UniqueKey();
        Key floatingActionButton = new UniqueKey();
        Key persistentFooterButton = new UniqueKey();
        Key drawer = new UniqueKey();
        Key insideAppBar = new UniqueKey();
        Key insideBody = new UniqueKey();
        Key insideFloatingActionButton = new UniqueKey();
        Key insidePersistentFooterButton = new UniqueKey();
        Key insideDrawer = new UniqueKey();
        tester.PumpWidget(new Localizations(
            locale: new Locale("en", "us"),
            delegates: [DefaultWidgetsLocalizations.Delegate, DefaultMaterialLocalizations.Delegate],
            child: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new MediaQuery(
                    data: new MediaQueryData(
                        Padding: EdgeInsets.Only(left: 20.0, top: 30.0, right: 50.0, bottom: 60.0),
                        ViewInsets: EdgeInsets.Only(bottom: 200.0)),
                    child: new Scaffold(
                        appBar: new PreferredSize(
                            preferredSize: new Size(11.0, 13.0),
                            child: new Container(
                                key: appBar,
                                child: new SafeArea(child: new Placeholder(key: insideAppBar)))),
                        body: new Container(key: body, child: new SafeArea(child: new Placeholder(key: insideBody))),
                        floatingActionButton: new SizedBox(
                            key: floatingActionButton,
                            width: 77.0,
                            height: 77.0,
                            child: new SafeArea(child: new Placeholder(key: insideFloatingActionButton))),
                        persistentFooterButtons: [
                            new SizedBox(
                                key: persistentFooterButton,
                                width: 100.0,
                                height: 90.0,
                                child: new SafeArea(child: new Placeholder(key: insidePersistentFooterButton)))
                        ],
                        drawer: new SizedBox(
                            key: drawer,
                            width: 204.0,
                            child: new SafeArea(child: new Placeholder(key: insideDrawer))))))));
        // open drawer
        tester.FlingFrom(new Offset(795.0, 5.0), new Offset(-200.0, 0.0), 10.0);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 800.0, 43.0), tester.GetRect(Find.ByKey(appBar)));
        Assert.Equal(Rect.FromLTRB(0.0, 43.0, 800.0, 400.0), tester.GetRect(Find.ByKey(body)));
        Near(Rect.FromLTRB(36.0, 307.0, 113.0, 384.0), tester.GetRect(Find.ByKey(floatingActionButton)));
        Assert.Equal(
            Rect.FromLTRB(28.0, 442.0, 128.0, 532.0),
            tester.GetRect(Find.ByKey(persistentFooterButton))); // Includes 8px each top/bottom padding.
        Assert.Equal(Rect.FromLTRB(596.0, 0.0, 800.0, 600.0), tester.GetRect(Find.ByKey(drawer)));
        Assert.Equal(Rect.FromLTRB(20.0, 30.0, 750.0, 43.0), tester.GetRect(Find.ByKey(insideAppBar)));
        Assert.Equal(Rect.FromLTRB(20.0, 43.0, 750.0, 400.0), tester.GetRect(Find.ByKey(insideBody)));
        Near(Rect.FromLTRB(36.0, 307.0, 113.0, 384.0), tester.GetRect(Find.ByKey(insideFloatingActionButton)));
        Assert.Equal(
            Rect.FromLTRB(28.0, 442.0, 128.0, 532.0),
            tester.GetRect(Find.ByKey(insidePersistentFooterButton)));
        Assert.Equal(Rect.FromLTRB(596.0, 30.0, 750.0, 540.0), tester.GetRect(Find.ByKey(insideDrawer)));
    }

    [Fact(DisplayName = "bottomNavigationBar")]
    public void BottomNavigationBar()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State<StatefulWidget>>(null);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            body: new Container(),
            bottomNavigationBar: new ConstrainedBox(
                key: key,
                constraints: BoxConstraints.Expand(height: 80.0),
                child: new GeometryListener()))));

        RenderBox navigationBox = tester.RenderObject<RenderBox>(Find.ByKey(key));
        RenderBox appBox = tester.RenderObject<RenderBox>(Find.ByType<MaterialApp>());
        GeometryListenerState listenerState = tester.State<GeometryListenerState>(Find.ByType<GeometryListener>());
        ScaffoldGeometry geometry = listenerState.Cache.Value;

        Assert.Equal(appBox.Size.Height - navigationBox.Size.Height, geometry.BottomNavigationBarTop);
    }

    [Fact(DisplayName = "no bottomNavigationBar")]
    public void NoBottomNavigationBar()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new ConstrainedBox(
            constraints: BoxConstraints.Expand(height: 80.0),
            child: new GeometryListener()))));

        GeometryListenerState listenerState = tester.State<GeometryListenerState>(Find.ByType<GeometryListener>());
        ScaffoldGeometry geometry = listenerState.Cache.Value;

        Assert.Null(geometry.BottomNavigationBarTop);
    }

    [Fact(DisplayName = "Scaffold BottomNavigationBar bottom padding is not consumed by viewInsets.")]
    public void ScaffoldBottomNavigationBarBottomPaddingIsNotConsumedByViewInsets()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget Boilerplate(Widget child)
        {
            return new Localizations(
                locale: new Locale("en", "us"),
                delegates: [DefaultWidgetsLocalizations.Delegate, DefaultMaterialLocalizations.Delegate],
                child: new Directionality(textDirection: TextDirection.Ltr, child: child));
        }

        Widget child = Boilerplate(new Scaffold(
            resizeToAvoidBottomInset: false,
            body: new Placeholder(),
            bottomNavigationBar: new Navigator(onGenerateRoute: _ =>
            {
                return new MaterialPageRoute<object?>(builder: _ =>
                {
                    return new BottomNavigationBar(items: [
                        new BottomNavigationBarItem(icon: new Icon(Icons.Add), label: "test"),
                        new BottomNavigationBarItem(icon: new Icon(Icons.Add), label: "test")
                    ]);
                });
            })));

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.Only(bottom: 20.0)),
            child: child));
        Offset initialPoint = tester.GetCenter(Find.ByType<Placeholder>());
        // Consume bottom padding - as if by the keyboard opening
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(
                ViewPadding: EdgeInsets.Only(bottom: 20),
                ViewInsets: EdgeInsets.Only(bottom: 300)),
            child: child));
        Offset finalPoint = tester.GetCenter(Find.ByType<Placeholder>());
        Assert.Equal(finalPoint, initialPoint);
    }

    [Fact(DisplayName = "floatingActionButton")]
    public void FloatingActionButton()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State<StatefulWidget>>(null);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            body: new Container(),
            floatingActionButton: new FloatingActionButton(
                key: key,
                child: new GeometryListener(),
                onPressed: () => { }))));

        RenderBox floatingActionButtonBox = tester.RenderObject<RenderBox>(Find.ByKey(key));
        GeometryListenerState listenerState = tester.State<GeometryListenerState>(Find.ByType<GeometryListener>());
        ScaffoldGeometry geometry = listenerState.Cache.Value;

        Rect fabRect = floatingActionButtonBox.LocalToGlobal(Offset.Zero) & floatingActionButtonBox.Size;

        Assert.Equal(fabRect, geometry.FloatingActionButtonArea);
    }

    [Fact(DisplayName = "no floatingActionButton")]
    public void NoFloatingActionButton()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new ConstrainedBox(
            constraints: BoxConstraints.Expand(height: 80.0),
            child: new GeometryListener()))));

        GeometryListenerState listenerState = tester.State<GeometryListenerState>(Find.ByType<GeometryListener>());
        ScaffoldGeometry geometry = listenerState.Cache.Value;

        Assert.Null(geometry.FloatingActionButtonArea);
    }

    [Fact(DisplayName = "floatingActionButton entrance/exit animation")]
    public void FloatingActionButtonEntranceExitAnimation()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State<StatefulWidget>>(null);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new ConstrainedBox(
            constraints: BoxConstraints.Expand(height: 80.0),
            child: new GeometryListener()))));

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            body: new Container(),
            floatingActionButton: new FloatingActionButton(
                key: key,
                child: new GeometryListener(),
                onPressed: () => { }))));

        GeometryListenerState listenerState = tester.State<GeometryListenerState>(Find.ByType<GeometryListener>());
        tester.Pump(Ms(50));

        ScaffoldGeometry geometry = listenerState.Cache.Value;
        Rect transitioningFabRect = geometry.FloatingActionButtonArea!.Value;

        double transitioningRotation = tester.Widget<RotationTransition>(Find.ByType<RotationTransition>()).Turns.Value;

        tester.Pump(TimeSpan.FromSeconds(3));
        geometry = listenerState.Cache.Value;
        RenderBox floatingActionButtonBox = tester.RenderObject<RenderBox>(Find.ByKey(key));
        Rect fabRect = floatingActionButtonBox.LocalToGlobal(Offset.Zero) & floatingActionButtonBox.Size;

        double completedRotation = tester.Widget<RotationTransition>(Find.ByType<RotationTransition>()).Turns.Value;

        Assert.True(transitioningRotation < 1.0);

        Assert.Equal(1.0, completedRotation);

        Assert.Equal(fabRect, geometry.FloatingActionButtonArea);

        Assert.Equal(transitioningFabRect.Center, geometry.FloatingActionButtonArea!.Value.Center);

        Assert.True(geometry.FloatingActionButtonArea!.Value.Width > transitioningFabRect.Width);

        Assert.True(geometry.FloatingActionButtonArea!.Value.Height > transitioningFabRect.Height);
    }

    [Fact(DisplayName = "change notifications")]
    public void ChangeNotifications()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State<StatefulWidget>>(null);
        int numNotificationsAtLastFrame = 0;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new ConstrainedBox(
            constraints: BoxConstraints.Expand(height: 80.0),
            child: new GeometryListener()))));

        GeometryListenerState listenerState = tester.State<GeometryListenerState>(Find.ByType<GeometryListener>());

        Assert.True(listenerState.NumNotifications > numNotificationsAtLastFrame);
        numNotificationsAtLastFrame = listenerState.NumNotifications;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            body: new Container(),
            floatingActionButton: new FloatingActionButton(
                key: key,
                child: new GeometryListener(),
                onPressed: () => { }))));

        Assert.True(listenerState.NumNotifications > numNotificationsAtLastFrame);
        numNotificationsAtLastFrame = listenerState.NumNotifications;

        tester.Pump(Ms(50));

        Assert.True(listenerState.NumNotifications > numNotificationsAtLastFrame);
        numNotificationsAtLastFrame = listenerState.NumNotifications;

        tester.Pump(TimeSpan.FromSeconds(3));

        Assert.True(listenerState.NumNotifications > numNotificationsAtLastFrame);
        numNotificationsAtLastFrame = listenerState.NumNotifications;
    }

    [Fact(DisplayName = "Simultaneous drawers on either side")]
    public void SimultaneousDrawersOnEitherSide()
    {
        using FrameworkDartTester tester = CreateTester();
        string bodyLabel = "I am the body";
        string drawerLabel = "I am the label on start side";
        string endDrawerLabel = "I am the label on end side";

        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            body: new Text(bodyLabel),
            drawer: new Drawer(child: new Text(drawerLabel)),
            endDrawer: new Drawer(child: new Text(endDrawerLabel)))));

        Assert.NotEmpty(semantics.NodesWith(label: bodyLabel));
        Assert.Empty(semantics.NodesWith(label: drawerLabel));
        Assert.Empty(semantics.NodesWith(label: endDrawerLabel));

        ScaffoldState state = tester.FirstState<ScaffoldState>(Find.ByType<Scaffold>());
        state.OpenDrawer();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Empty(semantics.NodesWith(label: bodyLabel));
        Assert.NotEmpty(semantics.NodesWith(label: drawerLabel));

        state.OpenEndDrawer();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Empty(semantics.NodesWith(label: bodyLabel));
        Assert.NotEmpty(semantics.NodesWith(label: endDrawerLabel));

        semantics.Dispose();
    }

    [Fact(DisplayName = "Drawer state query correctly")]
    public void DrawerStateQueryCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new SafeArea(
            left: false,
            right: false,
            bottom: false,
            child: new Scaffold(
                endDrawer: new Drawer(child: new Text("endDrawer")),
                drawer: new Drawer(child: new Text("drawer")),
                body: new Text("scaffold body"),
                appBar: new AppBar(centerTitle: true, title: new Text("Title"))))));

        ScaffoldState scaffoldState = tester.State<ScaffoldState>(Find.ByType<Scaffold>());

        Finder drawerOpenButton = Find.ByType<IconButton>().First;
        Finder endDrawerOpenButton = Find.ByType<IconButton>().Last;

        tester.Tap(drawerOpenButton);
        tester.PumpAndSettle();
        Assert.True(scaffoldState.IsDrawerOpen);
        tester.Tap(endDrawerOpenButton); // hits the modal barrier
        tester.PumpAndSettle();
        Assert.False(scaffoldState.IsDrawerOpen);

        tester.Tap(endDrawerOpenButton);
        tester.PumpAndSettle();
        Assert.True(scaffoldState.IsEndDrawerOpen);
        tester.Tap(drawerOpenButton); // hits the modal barrier
        tester.PumpAndSettle();
        Assert.False(scaffoldState.IsEndDrawerOpen);

        scaffoldState.OpenDrawer();
        Assert.True(scaffoldState.IsDrawerOpen);
        tester.Tap(endDrawerOpenButton); // hits the modal barrier
        tester.PumpAndSettle();
        Assert.False(scaffoldState.IsDrawerOpen);

        scaffoldState.OpenEndDrawer();
        Assert.True(scaffoldState.IsEndDrawerOpen);

        scaffoldState.OpenDrawer();
        Assert.True(scaffoldState.IsDrawerOpen);
    }

    [Fact(DisplayName = "Dual Drawer Opening")]
    public void DualDrawerOpening()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new SafeArea(
            left: false,
            right: false,
            bottom: false,
            child: new Scaffold(
                endDrawer: new Drawer(child: new Text("endDrawer")),
                drawer: new Drawer(child: new Text("drawer")),
                body: new Text("scaffold body"),
                appBar: new AppBar(centerTitle: true, title: new Text("Title"))))));

        // Open Drawer, tap on end drawer, which closes the drawer, but does
        // not open the drawer.
        tester.Tap(Find.ByType<IconButton>().First);
        tester.PumpAndSettle();
        tester.Tap(Find.ByType<IconButton>().Last); // hits the modal barrier
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("endDrawer"));
        Finds.Nothing(Find.Text("drawer"));

        // Tapping the first opens the first drawer
        tester.Tap(Find.ByType<IconButton>().First);
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("endDrawer"));
        Finds.OneWidget(Find.Text("drawer"));

        // Tapping on the end drawer and then on the drawer should close the
        // drawer and then reopen it.
        tester.Tap(Find.ByType<IconButton>().Last); // hits the modal barrier
        tester.PumpAndSettle();
        tester.Tap(Find.ByType<IconButton>().First);
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("endDrawer"));
        Finds.OneWidget(Find.Text("drawer"));
    }

    [Fact(DisplayName = "Drawer opens correctly with padding from MediaQuery (LTR)")]
    public void DrawerOpensCorrectlyWithPaddingFromMediaQueryLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        double simulatedNotchSize = 40.0;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            drawer: new Drawer(child: new Text("Drawer")),
            body: new Text("Scaffold Body"),
            appBar: new AppBar(centerTitle: true, title: new Text("Title")))));

        ScaffoldState scaffoldState = tester.State<ScaffoldState>(Find.ByType<Scaffold>());
        Assert.False(scaffoldState.IsDrawerOpen);

        tester.DragFrom(new Offset(simulatedNotchSize + 15.0, 100), new Offset(300, 0));
        tester.PumpAndSettle();
        Assert.False(scaffoldState.IsDrawerOpen);

        tester.PumpWidget(new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.FromLTRB(simulatedNotchSize, 0, 0, 0)),
            child: new Scaffold(
                drawer: new Drawer(child: new Text("Drawer")),
                body: new Text("Scaffold Body"),
                appBar: new AppBar(centerTitle: true, title: new Text("Title"))))));
        scaffoldState = tester.State<ScaffoldState>(Find.ByType<Scaffold>());
        Assert.False(scaffoldState.IsDrawerOpen);

        tester.DragFrom(new Offset(simulatedNotchSize + 15.0, 100), new Offset(300, 0));
        tester.PumpAndSettle();
        Assert.True(scaffoldState.IsDrawerOpen);
    }

    [Fact(DisplayName = "Drawer opens correctly with padding from MediaQuery (RTL)")]
    public void DrawerOpensCorrectlyWithPaddingFromMediaQueryRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        double simulatedNotchSize = 40.0;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            drawer: new Drawer(child: new Text("Drawer")),
            body: new Text("Scaffold Body"),
            appBar: new AppBar(centerTitle: true, title: new Text("Title")))));

        double scaffoldWidth = tester.RenderObject<RenderBox>(Find.ByType<Scaffold>()).Size.Width;
        ScaffoldState scaffoldState = tester.State<ScaffoldState>(Find.ByType<Scaffold>());
        Assert.False(scaffoldState.IsDrawerOpen);

        tester.DragFrom(new Offset(scaffoldWidth - simulatedNotchSize - 15.0, 100), new Offset(-300.0, 0));
        tester.PumpAndSettle();
        Assert.False(scaffoldState.IsDrawerOpen);

        tester.PumpWidget(new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.FromLTRB(0, 0, simulatedNotchSize, 0)),
            child: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Scaffold(
                    drawer: new Drawer(child: new Text("Drawer")),
                    body: new Text("Scaffold body"),
                    appBar: new AppBar(centerTitle: true, title: new Text("Title")))))));
        scaffoldState = tester.State<ScaffoldState>(Find.ByType<Scaffold>());
        Assert.False(scaffoldState.IsDrawerOpen);

        tester.DragFrom(new Offset(scaffoldWidth - simulatedNotchSize - 15.0, 100), new Offset(-300.0, 0));
        tester.PumpAndSettle();
        Assert.True(scaffoldState.IsDrawerOpen);
    }

    [Fact(DisplayName = "Drawer opens correctly with custom edgeDragWidth")]
    public void DrawerOpensCorrectlyWithCustomEdgeDragWidth()
    {
        using FrameworkDartTester tester = CreateTester();
        // The default edge drag width is 20.0.
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            drawer: new Drawer(child: new Text("Drawer")),
            body: new Text("Scaffold body"),
            appBar: new AppBar(centerTitle: true, title: new Text("Title")))));
        ScaffoldState scaffoldState = tester.State<ScaffoldState>(Find.ByType<Scaffold>());
        Assert.False(scaffoldState.IsDrawerOpen);

        tester.DragFrom(new Offset(35, 100), new Offset(300, 0));
        tester.PumpAndSettle();
        Assert.False(scaffoldState.IsDrawerOpen);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            drawer: new Drawer(child: new Text("Drawer")),
            drawerEdgeDragWidth: 40.0,
            body: new Text("Scaffold Body"),
            appBar: new AppBar(centerTitle: true, title: new Text("Title")))));
        scaffoldState = tester.State<ScaffoldState>(Find.ByType<Scaffold>());
        Assert.False(scaffoldState.IsDrawerOpen);

        tester.DragFrom(new Offset(35, 100), new Offset(300, 0));
        tester.PumpAndSettle();
        Assert.True(scaffoldState.IsDrawerOpen);
    }

    [Theory(DisplayName = "Drawer does not open with a drag gesture when it is disabled on mobile")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void DrawerDoesNotOpenWithADragGestureWhenItIsDisabledOnMobile(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            drawer: new Drawer(child: new Text("Drawer")),
            body: new Text("Scaffold Body"),
            appBar: new AppBar(centerTitle: true, title: new Text("Title")))));
        ScaffoldState scaffoldState = tester.State<ScaffoldState>(Find.ByType<Scaffold>());
        Assert.False(scaffoldState.IsDrawerOpen);

        // Test that we can open the drawer with a drag gesture when
        // `Scaffold.drawerEnableDragGesture` is true.
        tester.DragFrom(new Offset(0, 100), new Offset(300, 0));
        tester.PumpAndSettle();
        Assert.True(scaffoldState.IsDrawerOpen);

        tester.DragFrom(new Offset(300, 100), new Offset(-300.0, 0));
        tester.PumpAndSettle();
        Assert.False(scaffoldState.IsDrawerOpen);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            drawer: new Drawer(child: new Text("Drawer")),
            drawerEnableOpenDragGesture: false,
            body: new Text("Scaffold body"),
            appBar: new AppBar(centerTitle: true, title: new Text("Title")))));
        scaffoldState = tester.State<ScaffoldState>(Find.ByType<Scaffold>());
        Assert.False(scaffoldState.IsDrawerOpen);

        // Test that we cannot open the drawer with a drag gesture when
        // `Scaffold.drawerEnableDragGesture` is false.
        tester.DragFrom(new Offset(0, 100), new Offset(300, 0));
        tester.PumpAndSettle();
        Assert.False(scaffoldState.IsDrawerOpen);

        // Test that we can close drawer with a drag gesture when
        // `Scaffold.drawerEnableDragGesture` is false.
        Finder drawerOpenButton = Find.ByType<IconButton>().First;
        tester.Tap(drawerOpenButton);
        tester.PumpAndSettle();
        Assert.True(scaffoldState.IsDrawerOpen);

        tester.DragFrom(new Offset(300, 100), new Offset(-300.0, 0));
        tester.PumpAndSettle();
        Assert.False(scaffoldState.IsDrawerOpen);
    }

    [Theory(DisplayName = "Drawer does not open with a drag gesture on desktop")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void DrawerDoesNotOpenWithADragGestureOnDesktop(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            drawer: new Drawer(child: new Text("Drawer")),
            body: new Text("Scaffold Body"),
            appBar: new AppBar(centerTitle: true, title: new Text("Title")))));
        ScaffoldState scaffoldState = tester.State<ScaffoldState>(Find.ByType<Scaffold>());
        Assert.False(scaffoldState.IsDrawerOpen);

        // Test that we cannot open the drawer with a drag gesture.
        tester.DragFrom(new Offset(0, 100), new Offset(300, 0));
        tester.PumpAndSettle();
        Assert.False(scaffoldState.IsDrawerOpen);

        // Test that we can open the drawer with a tap gesture on drawer icon button.
        Finder drawerOpenButton = Find.ByType<IconButton>().First;
        tester.Tap(drawerOpenButton);
        tester.PumpAndSettle();
        Assert.True(scaffoldState.IsDrawerOpen);

        // Test that we cannot close the drawer with a drag gesture.
        tester.DragFrom(new Offset(300, 100), new Offset(-300.0, 0));
        tester.PumpAndSettle();
        Assert.True(scaffoldState.IsDrawerOpen);

        // Test that we can close the drawer with a tap gesture in the body.
        tester.TapAt(new Offset(500, 300));
        tester.PumpAndSettle();
        Assert.False(scaffoldState.IsDrawerOpen);
    }

    [Fact(DisplayName = "End drawer does not open with a drag gesture when it is disabled")]
    public void EndDrawerDoesNotOpenWithADragGestureWhenItIsDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        double screenWidth = default;
        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context =>
        {
            screenWidth = MediaQuery.SizeOf(context).Width;
            return new Scaffold(
                endDrawer: new Drawer(child: new Text("Drawer")),
                body: new Text("Scaffold Body"),
                appBar: new AppBar(centerTitle: true, title: new Text("Title")));
        })));
        ScaffoldState scaffoldState = tester.State<ScaffoldState>(Find.ByType<Scaffold>());
        Assert.False(scaffoldState.IsEndDrawerOpen);

        // Test that we can open the end drawer with a drag gesture when
        // `Scaffold.endDrawerEnableDragGesture` is true.
        tester.DragFrom(new Offset(screenWidth - 1, 100), new Offset(-300.0, 0));
        tester.PumpAndSettle();
        Assert.True(scaffoldState.IsEndDrawerOpen);

        tester.DragFrom(new Offset(screenWidth - 300, 100), new Offset(300, 0));
        tester.PumpAndSettle();
        Assert.False(scaffoldState.IsEndDrawerOpen);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            endDrawer: new Drawer(child: new Text("Drawer")),
            endDrawerEnableOpenDragGesture: false,
            body: new Text("Scaffold body"),
            appBar: new AppBar(centerTitle: true, title: new Text("Title")))));
        scaffoldState = tester.State<ScaffoldState>(Find.ByType<Scaffold>());
        Assert.False(scaffoldState.IsEndDrawerOpen);

        // Test that we cannot open the end drawer with a drag gesture when
        // `Scaffold.endDrawerEnableDragGesture` is false.
        tester.DragFrom(new Offset(screenWidth - 1, 100), new Offset(-300.0, 0));
        tester.PumpAndSettle();
        Assert.False(scaffoldState.IsEndDrawerOpen);

        // Test that we can close the end drawer a with drag gesture when
        // `Scaffold.endDrawerEnableDragGesture` is false.
        Finder endDrawerOpenButton = Find.ByType<IconButton>().First;
        tester.Tap(endDrawerOpenButton);
        tester.PumpAndSettle();
        Assert.True(scaffoldState.IsEndDrawerOpen);

        tester.DragFrom(new Offset(screenWidth - 300, 100), new Offset(300, 0));
        tester.PumpAndSettle();
        Assert.False(scaffoldState.IsEndDrawerOpen);
    }

    [Fact(DisplayName = "Nested scaffold body insets")]
    public void NestedScaffoldBodyInsets()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/20295
        Key bodyKey = new UniqueKey();

        Widget BuildFrame(bool? innerResizeToAvoidBottomInset, bool? outerResizeToAvoidBottomInset)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(ViewInsets: EdgeInsets.Only(bottom: 100.0)),
                    child: new Builder(builder: _ =>
                    {
                        return new Scaffold(
                            resizeToAvoidBottomInset: outerResizeToAvoidBottomInset,
                            body: new Builder(builder: _ =>
                            {
                                return new Scaffold(
                                    resizeToAvoidBottomInset: innerResizeToAvoidBottomInset,
                                    body: new Container(key: bodyKey));
                            }));
                    })));
        }

        tester.PumpWidget(BuildFrame(true, true));
        Assert.Equal(new Size(800.0, 500.0), tester.GetSize(Find.ByKey(bodyKey)));

        tester.PumpWidget(BuildFrame(false, true));
        Assert.Equal(new Size(800.0, 500.0), tester.GetSize(Find.ByKey(bodyKey)));

        tester.PumpWidget(BuildFrame(true, false));
        Assert.Equal(new Size(800.0, 500.0), tester.GetSize(Find.ByKey(bodyKey)));

        // This is the only case where the body is not bottom inset.
        tester.PumpWidget(BuildFrame(false, false));
        Assert.Equal(new Size(800.0, 600.0), tester.GetSize(Find.ByKey(bodyKey)));

        tester.PumpWidget(BuildFrame(null, null)); // resizeToAvoidBottomInset default is true
        Assert.Equal(new Size(800.0, 500.0), tester.GetSize(Find.ByKey(bodyKey)));

        tester.PumpWidget(BuildFrame(null, false));
        Assert.Equal(new Size(800.0, 500.0), tester.GetSize(Find.ByKey(bodyKey)));

        tester.PumpWidget(BuildFrame(false, null));
        Assert.Equal(new Size(800.0, 500.0), tester.GetSize(Find.ByKey(bodyKey)));
    }

    [DebugOnlyFact(DisplayName = "didUpdate bottomSheet while a previous bottom sheet is still displayed")]
    public void DidUpdateBottomSheetWhileAPreviousBottomSheetIsStillDisplayed()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<ScaffoldState>(null);
        var buttonKey = new ValueKey<string>("button");
        List<FlutterErrorDetails> errors = [];
        FlutterError.OnError = error => errors.Add(error);
        int state = 0;
        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, setState) =>
        {
            return new Scaffold(
                key: key,
                body: new Container(),
                floatingActionButton: new FloatingActionButton(
                    key: buttonKey,
                    onPressed: () =>
                    {
                        state += 1;
                        setState(() => { });
                    }),
                bottomSheet: state == 0 ? null : new SizedBox());
        })));
        key.CurrentState!.ShowBottomSheet(_ => new Container());
        tester.Tap(Find.ByKey(buttonKey));
        tester.Pump();
        Assert.NotEmpty(errors);
        Assert.IsAssignableFrom<FlutterError>(errors.First().Exception);
        var error = (FlutterError)errors.First().Exception!;
        Assert.Equal(2, error.Diagnostics.Count);
        Assert.Equal(DiagnosticLevel.Hint, error.Diagnostics.Last().Level);
        Assert.Equal(
            "Use the PersistentBottomSheetController returned by\n"
                + "showBottomSheet() to close the old bottom sheet before creating a\n"
                + "Scaffold with a (non null) bottomSheet.\n",
            error.Diagnostics.Last().ToStringDeep());
        Assert.Equal(
            "FlutterError\n"
                + "   Scaffold.bottomSheet cannot be specified while a bottom sheet\n"
                + "   displayed with showBottomSheet() is still visible.\n"
                + "   Use the PersistentBottomSheetController returned by\n"
                + "   showBottomSheet() to close the old bottom sheet before creating a\n"
                + "   Scaffold with a (non null) bottomSheet.\n",
            error.ToStringDeep());
        tester.PumpAndSettle();
    }

    [DebugOnlyFact(DisplayName = "Call to Scaffold.of() without context")]
    public void CallToScaffoldOfWithoutContext()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context =>
        {
            Scaffold.Of(context).ShowBottomSheet(_ =>
            {
                return new Container();
            });
            return new Container();
        })));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal(5, error.Diagnostics.Count);
        Assert.Equal(DiagnosticLevel.Hint, error.Diagnostics[2].Level);
        Assert.Equal(
            "There are several ways to avoid this problem. The simplest is to\n"
                + "use a Builder to get a context that is \"under\" the Scaffold. For\n"
                + "an example of this, please see the documentation for\n"
                + "Scaffold.of():\n"
                + "  https://api.flutter.dev/flutter/material/Scaffold/of.html\n",
            FrameworkDartTester.IgnoringHashCodes(error.Diagnostics[2].ToStringDeep()));
        Assert.Equal(DiagnosticLevel.Hint, error.Diagnostics[3].Level);
        Assert.Equal(
            "A more efficient solution is to split your build function into\n"
                + "several widgets. This introduces a new context from which you can\n"
                + "obtain the Scaffold. In this solution, you would have an outer\n"
                + "widget that creates the Scaffold populated by instances of your\n"
                + "new inner widgets, and then in these inner widgets you would use\n"
                + "Scaffold.of().\n"
                + "A less elegant but more expedient solution is assign a GlobalKey\n"
                + "to the Scaffold, then use the key.currentState property to obtain\n"
                + "the ScaffoldState rather than using the Scaffold.of() function.\n",
            FrameworkDartTester.IgnoringHashCodes(error.Diagnostics[3].ToStringDeep()));
        Assert.IsAssignableFrom<DiagnosticsProperty<Element>>(error.Diagnostics[4]);
        Assert.Equal(
            "FlutterError\n"
                + "   Scaffold.of() called with a context that does not contain a\n"
                + "   Scaffold.\n"
                + "   No Scaffold ancestor could be found starting from the context\n"
                + "   that was passed to Scaffold.of(). This usually happens when the\n"
                + "   context provided is from the same StatefulWidget as that whose\n"
                + "   build function actually creates the Scaffold widget being sought.\n"
                + "   There are several ways to avoid this problem. The simplest is to\n"
                + "   use a Builder to get a context that is \"under\" the Scaffold. For\n"
                + "   an example of this, please see the documentation for\n"
                + "   Scaffold.of():\n"
                + "     https://api.flutter.dev/flutter/material/Scaffold/of.html\n"
                + "   A more efficient solution is to split your build function into\n"
                + "   several widgets. This introduces a new context from which you can\n"
                + "   obtain the Scaffold. In this solution, you would have an outer\n"
                + "   widget that creates the Scaffold populated by instances of your\n"
                + "   new inner widgets, and then in these inner widgets you would use\n"
                + "   Scaffold.of().\n"
                + "   A less elegant but more expedient solution is assign a GlobalKey\n"
                + "   to the Scaffold, then use the key.currentState property to obtain\n"
                + "   the ScaffoldState rather than using the Scaffold.of() function.\n"
                + "   The context used was:\n"
                + "     Builder\n",
            error.ToStringDeep());
        tester.PumpAndSettle();
    }

    [DebugOnlyFact(DisplayName = "Call to Scaffold.geometryOf() without context")]
    public void CallToScaffoldGeometryOfWithoutContext()
    {
        using FrameworkDartTester tester = CreateTester();
        IValueListenable<ScaffoldGeometry>? geometry = null;
        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context =>
        {
            geometry = Scaffold.GeometryOf(context);
            return new Container();
        })));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        Assert.Null(geometry);
        var error = (FlutterError)exception!;
        Assert.Equal(5, error.Diagnostics.Count);
        Assert.Equal(DiagnosticLevel.Hint, error.Diagnostics[2].Level);
        Assert.Equal(
            "There are several ways to avoid this problem. The simplest is to\n"
                + "use a Builder to get a context that is \"under\" the Scaffold. For\n"
                + "an example of this, please see the documentation for\n"
                + "Scaffold.of():\n"
                + "  https://api.flutter.dev/flutter/material/Scaffold/of.html\n",
            FrameworkDartTester.IgnoringHashCodes(error.Diagnostics[2].ToStringDeep()));
        Assert.Equal(DiagnosticLevel.Hint, error.Diagnostics[3].Level);
        Assert.Equal(
            "A more efficient solution is to split your build function into\n"
                + "several widgets. This introduces a new context from which you can\n"
                + "obtain the Scaffold. In this solution, you would have an outer\n"
                + "widget that creates the Scaffold populated by instances of your\n"
                + "new inner widgets, and then in these inner widgets you would use\n"
                + "Scaffold.geometryOf().\n",
            FrameworkDartTester.IgnoringHashCodes(error.Diagnostics[3].ToStringDeep()));
        Assert.IsAssignableFrom<DiagnosticsProperty<Element>>(error.Diagnostics[4]);
        Assert.Equal(
            "FlutterError\n"
                + "   Scaffold.geometryOf() called with a context that does not contain\n"
                + "   a Scaffold.\n"
                + "   This usually happens when the context provided is from the same\n"
                + "   StatefulWidget as that whose build function actually creates the\n"
                + "   Scaffold widget being sought.\n"
                + "   There are several ways to avoid this problem. The simplest is to\n"
                + "   use a Builder to get a context that is \"under\" the Scaffold. For\n"
                + "   an example of this, please see the documentation for\n"
                + "   Scaffold.of():\n"
                + "     https://api.flutter.dev/flutter/material/Scaffold/of.html\n"
                + "   A more efficient solution is to split your build function into\n"
                + "   several widgets. This introduces a new context from which you can\n"
                + "   obtain the Scaffold. In this solution, you would have an outer\n"
                + "   widget that creates the Scaffold populated by instances of your\n"
                + "   new inner widgets, and then in these inner widgets you would use\n"
                + "   Scaffold.geometryOf().\n"
                + "   The context used was:\n"
                + "     Builder\n",
            error.ToStringDeep());
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "FloatingActionButton always keeps the same position regardless of extendBodyBehindAppBar")]
    public void FloatingActionButtonAlwaysKeepsTheSamePositionRegardlessOfExtendBodyBehindAppBar()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(),
            floatingActionButton: new FloatingActionButton(onPressed: () => { }, child: new Icon(Icons.Add)),
            floatingActionButtonLocation: FloatingActionButtonLocation.EndTop)));
        Offset defaultOffset = tester.GetCenter(Find.ByType<FloatingActionButton>());

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(),
            floatingActionButton: new FloatingActionButton(onPressed: () => { }, child: new Icon(Icons.Add)),
            floatingActionButtonLocation: FloatingActionButtonLocation.EndTop,
            extendBodyBehindAppBar: true)));
        Offset extendedBodyOffset = tester.GetCenter(Find.ByType<FloatingActionButton>());

        Assert.Equal(extendedBodyOffset.Dy, defaultOffset.Dy);
    }

    [Fact(DisplayName = "ScaffoldMessenger.maybeOf can return null if not found")]
    public void ScaffoldMessengerMaybeOfCanReturnNullIfNotFound()
    {
        using FrameworkDartTester tester = CreateTester();
        ScaffoldMessengerState? scaffoldMessenger = null;
        var tapTarget = new ValueKey<string>("tap-target");
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new Scaffold(body: new Builder(builder: context =>
                {
                    return new GestureDetector(
                        key: tapTarget,
                        onTap: () =>
                        {
                            scaffoldMessenger = ScaffoldMessenger.MaybeOf(context);
                        },
                        behavior: HitTestBehavior.Opaque,
                        child: new SizedBox(height: 100.0, width: 100.0));
                })))));
        tester.Tap(Find.ByKey(tapTarget));
        tester.Pump();
        Assert.Null(scaffoldMessenger);
    }

    [DebugOnlyFact(DisplayName = "ScaffoldMessenger.of will assert if not found")]
    public void ScaffoldMessengerOfWillAssertIfNotFound()
    {
        using FrameworkDartTester tester = CreateTester();
        var tapTarget = new ValueKey<string>("tap-target");

        List<object?> exceptions = [];
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        FlutterError.OnError = details =>
        {
            exceptions.Add(details.Exception);
        };

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Scaffold(body: new Builder(builder: context =>
            {
                return new GestureDetector(
                    key: tapTarget,
                    onTap: () =>
                    {
                        ScaffoldMessenger.Of(context);
                    },
                    behavior: HitTestBehavior.Opaque,
                    child: new SizedBox(height: 100.0, width: 100.0));
            }))));
        tester.Tap(Find.ByKey(tapTarget));
        FlutterError.OnError = oldHandler;

        Assert.Equal(1, exceptions.Count);
        Assert.Equal(typeof(FlutterError), exceptions.Single()!.GetType());
        var error = (FlutterError)exceptions.First()!;
        Assert.Equal(5, error.Diagnostics.Count);
        Assert.IsAssignableFrom<DiagnosticsProperty<Element>>(error.Diagnostics[2]);
        Assert.IsAssignableFrom<DiagnosticsBlock>(error.Diagnostics[3]);
        Assert.Equal(DiagnosticLevel.Hint, error.Diagnostics[4].Level);
        Assert.Equal(
            "Typically, the ScaffoldMessenger widget is introduced by the\n"
                + "MaterialApp at the top of your application widget tree.\n",
            FrameworkDartTester.IgnoringHashCodes(error.Diagnostics[4].ToStringDeep()));
        Assert.StartsWith(
            "FlutterError\n"
                + "   No ScaffoldMessenger widget found.\n"
                + "   Builder widgets require a ScaffoldMessenger widget ancestor.\n"
                + "   The specific widget that could not find a ScaffoldMessenger\n"
                + "   ancestor was:\n"
                + "     Builder\n"
                + "   The ancestors of this widget were:\n",
            error.ToStringDeep());
        Assert.EndsWith(
            "     [root]\n"
                + "   Typically, the ScaffoldMessenger widget is introduced by the\n"
                + "   MaterialApp at the top of your application widget tree.\n",
            error.ToStringDeep());
    }

    [Fact(DisplayName = "ScaffoldMessenger checks for nesting when a new Scaffold is registered")]
    public void ScaffoldMessengerChecksForNestingWhenANewScaffoldIsRegistered()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/77251
        string snackBarContent = "SnackBar Content";
        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context =>
            new Scaffold(body: new Scaffold(body: new TextButton(
            onPressed: () =>
            {
                Navigator.Push(
                    context,
                    new MaterialPageRoute<object?>(builder: context =>
                    {
                        return new Scaffold(body: new Column(children: [
                            new TextButton(
                                onPressed: () =>
                                {
                                    var snackBar = new SnackBar(
                                        content: new Text(snackBarContent),
                                        behavior: SnackBarBehavior.Floating);
                                    ScaffoldMessenger.Of(context).ShowSnackBar(snackBar);
                                },
                                child: new Text("Show SnackBar")),
                            new TextButton(
                                onPressed: () =>
                                {
                                    Navigator.Pop(context);
                                },
                                child: new Text("Pop route"))
                        ]));
                    }));
            },
            child: new Text("Push route")))))));

        Finds.Nothing(Find.Text(snackBarContent));
        tester.Tap(Find.Text("Push route"));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text(snackBarContent));
        Finds.OneWidget(Find.Text("Pop route"));

        // Show SnackBar on second page
        tester.Tap(Find.Text("Show SnackBar"));
        tester.Pump();
        Finds.OneWidget(Find.Text(snackBarContent));
        // Pop the second page, the SnackBar completes a hero animation to the next route.
        // If we have not handled the nested Scaffolds properly, this will throw an
        // exception as duplicate SnackBars on the first route would have a common hero tag.
        tester.Tap(Find.Text("Pop route"));
        tester.Pump();
        // There are SnackBars two during the execution of the hero animation.
        Finds.NWidgets(Find.Text(snackBarContent), 2);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text(snackBarContent));
        // Allow the SnackBar to animate out
        tester.Pump(TimeSpan.FromSeconds(4));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text(snackBarContent));
    }

    [Fact(DisplayName = "Drawer can be dismissed with escape keyboard shortcut")]
    public void DrawerCanBeDismissedWithEscapeKeyboardShortcut()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/106131
        bool isDrawerOpen = false;
        bool isEndDrawerOpen = false;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            drawer: new Container(color: MaterialColors.Blue),
            onDrawerChanged: isOpen =>
            {
                isDrawerOpen = isOpen;
            },
            endDrawer: new Container(color: MaterialColors.Green),
            onEndDrawerChanged: isOpen =>
            {
                isEndDrawerOpen = isOpen;
            },
            body: new Container())));

        ScaffoldState scaffoldState = tester.State<ScaffoldState>(Find.ByType<Scaffold>());

        scaffoldState.OpenDrawer();
        tester.PumpAndSettle();
        Assert.True(isDrawerOpen);
        Assert.False(isEndDrawerOpen);

        // Try to dismiss the drawer with the shortcut key
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.PumpAndSettle();
        Assert.False(isDrawerOpen);
        Assert.False(isEndDrawerOpen);

        scaffoldState.OpenEndDrawer();
        tester.PumpAndSettle();
        Assert.False(isDrawerOpen);
        Assert.True(isEndDrawerOpen);

        // Try to dismiss the drawer with the shortcut key
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.PumpAndSettle();
        Assert.False(isDrawerOpen);
        Assert.False(isEndDrawerOpen);
    }

    [DebugOnlyFact(DisplayName =
        "ScaffoldMessenger showSnackBar throws an intuitive error message if called during build")]
    public void ScaffoldMessengerShowSnackBarThrowsAnIntuitiveErrorMessageIfCalledDuringBuild()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(content: new Text("SnackBar")));
            return SizedBox.Shrink();
        }))));

        var error = (FlutterError)tester.TakeException()!;
        var summary = ((ErrorSummary)error.Diagnostics.First());
        Assert.Equal("The showSnackBar() method cannot be called during build.", summary.ToString());
    }

    [Fact(DisplayName = "Persistent BottomSheet is not dismissible via a11y means")]
    public void PersistentBottomSheetIsNotDismissibleViaA11yMeans()
    {
        using FrameworkDartTester tester = CreateTester();
        Key bottomSheetKey = new UniqueKey();

        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomSheet: new Container(
            key: bottomSheetKey,
            height: 44,
            color: MaterialColors.Blue,
            child: new Text("BottomSheet")))));

        ExpectSemantics(
            tester.GetSemantics(Find.ByKey(bottomSheetKey)),
            MatchesSemantics(label: "BottomSheet", hasDismissAction: false));
    }

    [Fact(DisplayName = "showBottomSheet removes scrim when draggable sheet is dismissed")]
    public void ShowBottomSheetRemovesScrimWhenDraggableSheetIsDismissed()
    {
        using FrameworkDartTester tester = CreateTester();
        var draggableController = new DraggableScrollableController();
        AddTearDown(() => draggableController.Dispose());
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        PersistentBottomSheetController? sheetController = null;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            body: new Center(child: new Text("body")))));

        sheetController = scaffoldKey.CurrentState!.ShowBottomSheet(_ =>
        {
            return new DraggableScrollableSheet(
                expand: false,
                controller: draggableController,
                builder: (_, scrollController) =>
                {
                    return new SingleChildScrollView(controller: scrollController, child: new Placeholder());
                });
        });

        Finder FindModalBarrier() =>
            Find.Descendant(of: Find.ByType<Scaffold>(), matching: Find.ByType<ModalBarrier>());

        tester.Pump();
        Finds.OneWidget(Find.ByType<BottomSheet>());

        // The scrim is not present yet.
        Finds.Nothing(FindModalBarrier());

        // Expand the sheet to 80% of parent height to show the scrim.
        draggableController.JumpTo(0.8);
        tester.Pump();
        Finds.OneWidget(FindModalBarrier());

        // Dismiss the sheet.
        sheetController.Close();
        tester.PumpAndSettle();

        // The scrim should be gone.
        Finds.Nothing(FindModalBarrier());
    }

    [Fact(DisplayName = "Closing bottom sheet & removing FAB at the same time doesn't throw assertion")]
    public void ClosingBottomSheetRemovingFABAtTheSameTimeDoesnTThrowAssertion()
    {
        using FrameworkDartTester tester = CreateTester();
        Key bottomSheetKey = new UniqueKey();
        PersistentBottomSheetController? controller = null;
        bool show = true;

        tester.PumpWidget(new StatefulBuilder(builder: (_, setState) => new MaterialApp(home: new Scaffold(
            body: new Center(child: new Builder(builder: context => new ElevatedButton(
                onPressed: () =>
                {
                    if (controller is null)
                    {
                        controller = MaterialBottomSheets.ShowBottomSheet(
                            context: context,
                            builder: _ => new Container(key: bottomSheetKey, height: 200));
                    }
                    else
                    {
                        controller!.Close();
                        controller = null;
                    }
                },
                child: new Text("BottomSheet")))),
            floatingActionButton: show
                ? new FloatingActionButton(onPressed: () => setState(() => show = false))
                : null))));

        // Show bottom sheet.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));

        // Bottom sheet and FAB are visible.
        Finds.OneWidget(Find.ByType<FloatingActionButton>());
        Finds.OneWidget(Find.ByKey(bottomSheetKey));

        // Close bottom sheet while removing FAB.
        tester.Tap(Find.ByType<FloatingActionButton>());
        tester.Pump(); // start animation
        tester.Tap(Find.ByType<ElevatedButton>());
        // Let the animation finish.
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));

        // Bottom sheet and FAB are gone.
        Finds.Nothing(Find.ByType<FloatingActionButton>());
        Finds.Nothing(Find.ByKey(bottomSheetKey));

        // No exception is thrown.
        Assert.Null(tester.TakeException());
    }

    // Regression test for https://github.com/flutter/flutter/issues/115924.
    [Fact(DisplayName = "Default ScaffoldMessenger can access ambient theme")]
    public void DefaultScaffoldMessengerCanAccessAmbientTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldMessengerKey = new LabeledGlobalKey<ScaffoldMessengerState>(null);

        var colorScheme = ColorScheme.FromSeed(seedColor: MaterialColors.DeepPurple);
        var customTheme = new ThemeData(colorScheme: colorScheme, visualDensity: VisualDensity.Comfortable);

        tester.PumpWidget(new MaterialApp(
            scaffoldMessengerKey: scaffoldMessengerKey,
            theme: customTheme,
            home: SizedBox.Shrink()));

        ThemeData messengerTheme = Theme.Of(scaffoldMessengerKey.CurrentContext!);
        Assert.Equal(colorScheme, messengerTheme.ColorScheme);
        Assert.Equal(VisualDensity.Comfortable, messengerTheme.VisualDensity);
    }

    [Fact(DisplayName = "ScaffoldMessenger showSnackBar default animation")]
    public void ScaffoldMessengerShowSnackBarDefaultAnimation()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            return new ElevatedButton(
                onPressed: () =>
                {
                    ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                        content: new Text("I am a snack bar."),
                        showCloseIcon: true));
                },
                child: new Text("Show SnackBar"));
        }))));

        // Tap the button to show the SnackBar.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.Pump();
        tester.Pump(Ms(125)); // Advance the animation by 125ms.

        // The SnackBar is partially visible.
        Near(576.7, tester.GetTopLeft(Find.Text("I am a snack bar.")).Dy, 0.1);

        tester.Pump(Ms(125)); // Advance the animation by 125ms.

        // The SnackBar is fully visible.
        Near(566, tester.GetTopLeft(Find.Text("I am a snack bar.")).Dy, 0.1);

        // Tap the close button to dismiss the SnackBar.
        tester.Tap(Find.ByType<IconButton>());
        tester.Pump();
        tester.Pump(Ms(125)); // Advance the animation by 125ms.

        // The SnackBar is partially visible.
        Near(576.7, tester.GetTopLeft(Find.Text("I am a snack bar.")).Dy, 0.1);

        tester.Pump(Ms(125)); // Advance the animation by 125ms.

        // The SnackBar is dismissed.
        Near(614, tester.GetTopLeft(Find.Text("I am a snack bar.")).Dy, 0.1);
    }

    [Fact(DisplayName = "ScaffoldMessenger showSnackBar animation can be customized")]
    public void ScaffoldMessengerShowSnackBarAnimationCanBeCustomized()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            return new ElevatedButton(
                onPressed: () =>
                {
                    ScaffoldMessenger.Of(context).ShowSnackBar(
                        new SnackBar(content: new Text("I am a snack bar."), showCloseIcon: true),
                        snackBarAnimationStyle: new AnimationStyle(Duration: Ms(1200), ReverseDuration: Ms(600)));
                },
                child: new Text("Show SnackBar"));
        }))));

        // Tap the button to show the SnackBar.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.Pump();
        tester.Pump(Ms(300)); // Advance the animation by 300ms.

        // The SnackBar is partially visible.
        Near(602.6, tester.GetTopLeft(Find.Text("I am a snack bar.")).Dy, 0.1);

        tester.Pump(Ms(300)); // Advance the animation by 300ms.

        // The SnackBar is partially visible.
        Near(576.7, tester.GetTopLeft(Find.Text("I am a snack bar.")).Dy, 0.1);

        tester.Pump(Ms(600)); // Advance the animation by 600ms.

        // The SnackBar is fully visible.
        Near(566, tester.GetTopLeft(Find.Text("I am a snack bar.")).Dy, 0.1);

        // Tap the close button to dismiss the SnackBar.
        tester.Tap(Find.ByType<IconButton>());
        tester.Pump();
        tester.Pump(Ms(300)); // Advance the animation by 300ns.

        // The SnackBar is partially visible.
        Near(576.7, tester.GetTopLeft(Find.Text("I am a snack bar.")).Dy, 0.1);

        tester.Pump(Ms(300)); // Advance the animation by 300ms.

        // The SnackBar is dismissed.
        Near(614, tester.GetTopLeft(Find.Text("I am a snack bar.")).Dy, 0.1);
    }

    [Fact(DisplayName = "Updated snackBarAnimationStyle updates snack bar animation")]
    public void UpdatedSnackBarAnimationStyleUpdatesSnackBarAnimation()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSnackBar(AnimationStyle snackBarAnimationStyle)
        {
            return new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
            {
                return new ElevatedButton(
                    onPressed: () =>
                    {
                        ScaffoldMessenger.Of(context).ShowSnackBar(
                            new SnackBar(content: new Text("I am a snack bar."), showCloseIcon: true),
                            snackBarAnimationStyle: snackBarAnimationStyle);
                    },
                    child: new Text("Show SnackBar"));
            })));
        }

        // Test custom animation style.
        tester.PumpWidget(BuildSnackBar(new AnimationStyle(Duration: Ms(800), ReverseDuration: Ms(400))));

        // Tap the button to show the SnackBar.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.Pump();
        tester.Pump(Ms(400)); // Advance the animation by 400ms.

        // The SnackBar is partially visible.
        Near(576.7, tester.GetTopLeft(Find.Text("I am a snack bar.")).Dy, 0.1);

        tester.Pump(Ms(400)); // Advance the animation by 400ms.

        // The SnackBar is fully visible.
        Near(566, tester.GetTopLeft(Find.Text("I am a snack bar.")).Dy, 0.1);

        // Tap the close button to dismiss the SnackBar.
        tester.Tap(Find.ByType<IconButton>());
        tester.Pump();
        tester.Pump(Ms(400)); // Advance the animation by 400ms.

        // The SnackBar is dismissed.
        Near(614, tester.GetTopLeft(Find.Text("I am a snack bar.")).Dy, 0.1);

        // Test no animation style.
        tester.PumpWidget(BuildSnackBar(AnimationStyle.NoAnimation));
        tester.PumpAndSettle();

        // Tap the button to show the SnackBar.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.Pump();

        // The SnackBar is fully visible.
        Near(566, tester.GetTopLeft(Find.Text("I am a snack bar.")).Dy, 0.1);

        // Tap the close button to dismiss the SnackBar.
        tester.Tap(Find.ByType<IconButton>());
        tester.Pump();

        // The SnackBar is dismissed.
        Finds.Nothing(Find.Text("I am a snack bar."));
    }

    [Fact(DisplayName = "snackBarAnimationStyle with only reverseDuration uses default forward duration")]
    public void SnackBarAnimationStyleWithOnlyReverseDurationUsesDefaultForwardDuration()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSnackBar(AnimationStyle snackBarAnimationStyle)
        {
            return new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
            {
                return new ElevatedButton(
                    onPressed: () =>
                    {
                        ScaffoldMessenger.Of(context).ShowSnackBar(
                            new SnackBar(content: new Text("I am a snack bar."), showCloseIcon: true),
                            snackBarAnimationStyle: snackBarAnimationStyle);
                    },
                    child: new Text("Show SnackBar"));
            })));
        }

        // Test custom animation style with only reverseDuration.
        tester.PumpWidget(BuildSnackBar(new AnimationStyle(ReverseDuration: Ms(400))));

        // Tap the button to show the SnackBar.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.Pump();
        // Advance the animation by 1/2 of the default forward duration.
        tester.Pump(Ms(125));

        // The SnackBar is partially visible.
        Near(576.7, tester.GetTopLeft(Find.Text("I am a snack bar.")).Dy, 0.1);

        // Advance the animation by 1/2 of the default forward duration.
        tester.Pump(Ms(125)); // Advance the animation by 125ms.

        // The SnackBar is fully visible.
        Near(566, tester.GetTopLeft(Find.Text("I am a snack bar.")).Dy, 0.1);

        // Tap the close button to dismiss the SnackBar.
        tester.Tap(Find.ByType<IconButton>());
        tester.Pump();
        // Advance the animation by 1/2 of the reverse duration.
        tester.Pump(Ms(200));

        // The SnackBar is partially visible.
        Near(576.7, tester.GetTopLeft(Find.Text("I am a snack bar.")).Dy, 0.1);

        // Advance the animation by 1/2 of the reverse duration.
        tester.Pump(Ms(200)); // Advance the animation by 200ms.

        // The SnackBar is dismissed.
        Near(614, tester.GetTopLeft(Find.Text("I am a snack bar.")).Dy, 0.1);
    }

    [Fact(DisplayName = "Scaffold showBottomSheet default animation")]
    public void ScaffoldShowBottomSheetDefaultAnimation()
    {
        using FrameworkDartTester tester = CreateTester();
        Key sheetKey = new UniqueKey();

        // Test default bottom sheet animation.
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            return new GestureDetector(
                onTap: () =>
                {
                    Scaffold.Of(context).ShowBottomSheet(context =>
                    {
                        return SizedBox.Expand(child: new ColoredBox(
                            key: sheetKey,
                            color: Theme.Of(context).ColorScheme.Primary,
                            child: new FilledButton(
                                onPressed: () =>
                                {
                                    Navigator.Pop(context);
                                },
                                child: new Text("Close"))));
                    });
                },
                child: new Text("X"));
        }))));

        // Tap the 'X' to show the bottom sheet.
        tester.Tap(Find.Text("X"));
        tester.Pump();
        // Advance the animation by 1/2 of the default forward duration.
        tester.Pump(Ms(125));

        // The bottom sheet is partially visible.
        Near(134.6, tester.GetTopLeft(Find.ByKey(sheetKey)).Dy, 0.1);

        // Advance the animation by 1/2 of the default forward duration.
        tester.Pump(Ms(125));

        // The bottom sheet is fully visible.
        Assert.Equal(0.0, tester.GetTopLeft(Find.ByKey(sheetKey)).Dy);

        // Dismiss the bottom sheet.
        tester.Tap(Find.WidgetWithText<FilledButton>("Close"));
        tester.Pump();
        // Advance the animation by 1/2 of the default reverse duration.
        tester.Pump(Ms(100));

        // The bottom sheet is partially visible.
        Near(134.6, tester.GetTopLeft(Find.ByKey(sheetKey)).Dy, 0.1);

        // Advance the animation by 1/2 of the default reverse duration.
        tester.Pump(Ms(100));

        // The bottom sheet is dismissed.
        Assert.Equal(600.0, tester.GetTopLeft(Find.ByKey(sheetKey)).Dy);
    }

    [Fact(DisplayName = "Scaffold showBottomSheet animation can be customized")]
    public void ScaffoldShowBottomSheetAnimationCanBeCustomized()
    {
        using FrameworkDartTester tester = CreateTester();
        Key sheetKey = new UniqueKey();

        Widget BuildWidget(AnimationStyle? sheetAnimationStyle = null)
        {
            return new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
            {
                return new GestureDetector(
                    onTap: () =>
                    {
                        Scaffold.Of(context).ShowBottomSheet(
                            context =>
                            {
                                return SizedBox.Expand(child: new ColoredBox(
                                    key: sheetKey,
                                    color: Theme.Of(context).ColorScheme.Primary,
                                    child: new FilledButton(
                                        onPressed: () =>
                                        {
                                            Navigator.Pop(context);
                                        },
                                        child: new Text("Close"))));
                            },
                            sheetAnimationStyle: sheetAnimationStyle);
                    },
                    child: new Text("X"));
            })));
        }

        // Test custom animation style.
        tester.PumpWidget(BuildWidget(sheetAnimationStyle: new AnimationStyle(
            Duration: Ms(800),
            ReverseDuration: Ms(400))));
        tester.Tap(Find.Text("X"));
        tester.Pump();
        // Advance the animation by 1/2 of the custom forward duration.
        tester.Pump(Ms(400));

        // The bottom sheet is partially visible.
        Near(134.6, tester.GetTopLeft(Find.ByKey(sheetKey)).Dy, 0.1);

        // Advance the animation by 1/2 of the custom forward duration.
        tester.Pump(Ms(400));

        // The bottom sheet is fully visible.
        Assert.Equal(0.0, tester.GetTopLeft(Find.ByKey(sheetKey)).Dy);

        // Dismiss the bottom sheet.
        tester.Tap(Find.WidgetWithText<FilledButton>("Close"));
        tester.Pump();
        // Advance the animation by 1/2 of the custom reverse duration.
        tester.Pump(Ms(200));

        // The bottom sheet is partially visible.
        Near(134.6, tester.GetTopLeft(Find.ByKey(sheetKey)).Dy, 0.1);

        // Advance the animation by 1/2 of the custom reverse duration.
        tester.Pump(Ms(200));

        // The bottom sheet is dismissed.
        Assert.Equal(600.0, tester.GetTopLeft(Find.ByKey(sheetKey)).Dy);

        // Test no animation style.
        tester.PumpWidget(BuildWidget(sheetAnimationStyle: AnimationStyle.NoAnimation));
        tester.PumpAndSettle();
        tester.Tap(Find.Text("X"));
        tester.Pump();

        // The bottom sheet is fully visible.
        Assert.Equal(0.0, tester.GetTopLeft(Find.ByKey(sheetKey)).Dy);

        // Dismiss the bottom sheet.
        tester.Tap(Find.WidgetWithText<FilledButton>("Close"));
        tester.Pump();

        // The bottom sheet is dismissed.
        Finds.Nothing(Find.ByKey(sheetKey));
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/145585.
    [Fact(DisplayName = "FAB default entrance and exit animations")]
    public void FABDefaultEntranceAndExitAnimations()
    {
        using FrameworkDartTester tester = CreateTester();
        bool showFab = false;

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, setState) =>
        {
            return new Scaffold(
                body: new ElevatedButton(
                    onPressed: () =>
                    {
                        setState(() =>
                        {
                            showFab = !showFab;
                        });
                    },
                    child: new Text("Toggle FAB")),
                floatingActionButton: !showFab
                    ? null
                    : new FloatingActionButton(onPressed: () => { }, child: new Icon(Icons.Add)));
        })));

        // FAB is not visible.
        Finds.Nothing(Find.ByType<FloatingActionButton>());

        // Tap the button to show the FAB.
        tester.Tap(Find.WidgetWithText<ElevatedButton>("Toggle FAB"));
        tester.Pump();
        tester.Pump(Ms(100)); // Advance the animation by 100ms.
        // FAB is partially animated in.
        Near(743.8, tester.GetTopLeft(Find.ByType<FloatingActionButton>()).Dx, 0.1);

        tester.Pump(Ms(100)); // Advance the animation by 100ms.
        // FAB is fully animated in.
        Assert.Equal(728.0, tester.GetTopLeft(Find.ByType<FloatingActionButton>()).Dx);

        // Tap the button to hide the FAB.
        tester.Tap(Find.WidgetWithText<ElevatedButton>("Toggle FAB"));
        tester.Pump();
        tester.Pump(Ms(100)); // Advance the animation by 100ms.
        // FAB is partially animated out.
        Near(747.1, tester.GetTopLeft(Find.ByType<FloatingActionButton>()).Dx, 0.1);

        tester.Pump(Ms(100)); // Advance the animation by 100ms.
        // FAB is fully animated out.
        Assert.Equal(756.0, tester.GetTopLeft(Find.ByType<FloatingActionButton>()).Dx);

        tester.Pump(Ms(50)); // Advance the animation by 50ms.
        // FAB is not visible.
        Finds.Nothing(Find.ByType<FloatingActionButton>());
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/145585.
    [Fact(DisplayName = "FAB default entrance and exit animations can be disabled")]
    public void FABDefaultEntranceAndExitAnimationsCanBeDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        bool showFab = false;
        FloatingActionButtonLocation fabLocation = FloatingActionButtonLocation.EndFloat;

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, setState) =>
        {
            return new Scaffold(
                floatingActionButtonAnimator: FloatingActionButtonAnimator.NoAnimation,
                floatingActionButtonLocation: fabLocation,
                body: new Column(children: [
                    new ElevatedButton(
                        onPressed: () =>
                        {
                            setState(() =>
                            {
                                showFab = !showFab;
                            });
                        },
                        child: new Text("Toggle FAB")),
                    new ElevatedButton(
                        onPressed: () =>
                        {
                            setState(() =>
                            {
                                fabLocation = FloatingActionButtonLocation.CenterFloat;
                            });
                        },
                        child: new Text("Update FAB Location"))
                ]),
                floatingActionButton: !showFab
                    ? null
                    : new FloatingActionButton(onPressed: () => { }, child: new Icon(Icons.Add)));
        })));

        // FAB is not visible.
        Finds.Nothing(Find.ByType<FloatingActionButton>());

        // Tap the button to show the FAB.
        tester.Tap(Find.WidgetWithText<ElevatedButton>("Toggle FAB"));
        tester.Pump();
        // FAB is visible.
        Assert.Equal(728.0, tester.GetTopLeft(Find.ByType<FloatingActionButton>()).Dx);

        // Tap the button to hide the FAB.
        tester.Tap(Find.WidgetWithText<ElevatedButton>("Toggle FAB"));
        tester.Pump();
        // FAB is not visible.
        Finds.Nothing(Find.ByType<FloatingActionButton>());

        // Tap the button to show the FAB.
        tester.Tap(Find.WidgetWithText<ElevatedButton>("Toggle FAB"));
        tester.Pump();
        // FAB is visible.
        Assert.Equal(728.0, tester.GetTopLeft(Find.ByType<FloatingActionButton>()).Dx);

        // Tap the update location button.
        tester.Tap(Find.WidgetWithText<ElevatedButton>("Update FAB Location"));
        tester.Pump();

        // FAB is visible at the new location.
        Assert.Equal(372.0, tester.GetTopLeft(Find.ByType<FloatingActionButton>()).Dx);

        // Tap the button to hide the FAB.
        tester.Tap(Find.WidgetWithText<ElevatedButton>("Toggle FAB"));
        tester.Pump();
        // FAB is not visible.
        Finds.Nothing(Find.ByType<FloatingActionButton>());
    }

    [Fact(DisplayName = "Scaffold FAB animates without rebuilding")]
    public void ScaffoldFABAnimatesWithoutRebuilding()
    {
        using FrameworkDartTester tester = CreateTester();
        bool? dirty = null;
        bool? CheckDirty()
        {
            Finder finder = Find.Descendant(
                of: Find.ByType<ScrollNotificationObserver>(),
                matching: Find.Ancestor(
                    of: Find.ByType<CustomMultiChildLayout>(),
                    matching: Find.ByWidgetPredicate(widget =>
                    {
                        return widget is AnimatedBuilder || widget is Builder;
                    })));
            return finder.Evaluate(tester).Any() ? tester.Element(finder).Dirty : null;
        }

        var fabLocation = new ValueNotifier<FloatingActionButtonLocation>(FloatingActionButtonLocation.CenterDocked);
        var builderKey = new ValueKey<string>("Builder");
        tester.PumpWidget(new MaterialApp(home: new ValueListenableBuilder<FloatingActionButtonLocation>(
            key: builderKey,
            valueListenable: fabLocation,
            builder: (_, location, _) =>
            {
                dirty = CheckDirty();

                return new Scaffold(
                    body: SizedBox.Expand(),
                    floatingActionButton: new FloatingActionButton(onPressed: () => { }),
                    floatingActionButtonLocation: location);
            })));

        // Switch the FAB location to trigger the animation.
        fabLocation.Value = FloatingActionButtonLocation.EndFloat;
        tester.Pump(Durations.Short1);

        // Trigger a rebuild to update the "dirty" value.
        tester.Element(Find.ByKey(builderKey)).MarkNeedsBuild();
        tester.Pump(Durations.Short1);

        // The element that builds the Scaffold's CustomMultiChildLayout should not be dirty.
        Assert.False(dirty);

        fabLocation.Dispose();
    }

    [Fact(DisplayName =
        "Body height remains Scaffold height when keyboard is smaller than bottomNavigationBar and extendBody is true")]
    public void BodyHeightRemainsScaffoldHeightWhenKeyboardIsSmallerThanBottomNavigationBarAndExtendBodyIs()
    {
        using FrameworkDartTester tester = CreateTester();
        Key bodyKey = new UniqueKey();
        Widget BuildFrame(double keyboardHeight = 0)
        {
            return new MaterialApp(home: new Builder(builder: context =>
            {
                return new MediaQuery(
                    data: MediaQuery.Of(context).CopyWith(viewInsets: EdgeInsets.Only(bottom: keyboardHeight)),
                    child: new Scaffold(
                        extendBody: true,
                        body: SizedBox.Expand(key: bodyKey),
                        bottomNavigationBar: new SizedBox(height: 100)));
            }));
        }

        tester.PumpWidget(BuildFrame());
        Assert.Equal(600.0, tester.GetSize(Find.ByKey(bodyKey)).Height);

        tester.PumpWidget(BuildFrame(keyboardHeight: 100));
        Assert.Equal(600.0, tester.GetSize(Find.ByKey(bodyKey)).Height);

        tester.PumpWidget(BuildFrame(keyboardHeight: 200));
        Assert.Equal(400.0, tester.GetSize(Find.ByKey(bodyKey)).Height);
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/172866.
    [Fact(DisplayName = "BottomAppBar with noAnimation FAB does not throw null error")]
    public void BottomAppBarWithNoAnimationFABDoesNotThrowNullError()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            floatingActionButtonLocation: FloatingActionButtonLocation.CenterDocked,
            floatingActionButtonAnimator: FloatingActionButtonAnimator.NoAnimation,
            body: new SizedBox(),
            bottomNavigationBar: new BottomAppBar(),
            floatingActionButton: new FloatingActionButton(onPressed: () => { }))));

        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<FloatingActionButton>());

        Finds.OneWidget(Find.ByType<BottomAppBar>());
    }

    [Fact(DisplayName = "Scaffold does not crash at zero area")]
    public void ScaffoldDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new Scaffold(
            appBar: new AppBar(),
            body: SizedBox.Shrink())))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<Scaffold>()));
    }

    private static readonly TimeSpan BottomSheetExitDuration = Ms(200);

    private sealed class GeometryListener : StatefulWidget
    {
        public GeometryListener()
        {
        }

        public override GeometryListenerState CreateState() => new GeometryListenerState();
    }

    private sealed class GeometryListenerState : State<GeometryListener>
    {
        public override Widget Build(BuildContext context)
        {
            return new CustomPaint(painter: Cache);
        }

        public int NumNotifications { get; set; } = 0;

        public IValueListenable<ScaffoldGeometry>? GeometryListenable { get; set; }

        public GeometryCachePainter Cache { get; set; } = null!;

        public override void DidChangeDependencies()
        {
            base.DidChangeDependencies();
            IValueListenable<ScaffoldGeometry> newListenable = Scaffold.GeometryOf(Context);
            if (Equals(GeometryListenable, newListenable))
            {
                return;
            }

            GeometryListenable?.RemoveListener(OnGeometryChanged);
            GeometryListenable = With(newListenable, it =>
            {
                it.AddListener(OnGeometryChanged);
            });
            Cache = new GeometryCachePainter(GeometryListenable!);
        }

        public void OnGeometryChanged()
        {
            NumNotifications += 1;
        }
    }

    private sealed class GeometryCachePainter : CustomPainter
    {
        public GeometryCachePainter(
            IValueListenable<ScaffoldGeometry> geometryListenable) : base(repaint: geometryListenable)
        {
            GeometryListenable = geometryListenable;
        }

        public IValueListenable<ScaffoldGeometry> GeometryListenable { get; }

        public ScaffoldGeometry Value { get; set; } = null!;

        public override void Paint(Canvas canvas, Size size)
        {
            Value = GeometryListenable.Value;
        }

        public override bool ShouldRepaint(CustomPainter oldDelegate)
        {
            return true;
        }
    }

    private sealed class CustomPageRoute : PageRoute
    {
        public CustomPageRoute(
            WidgetBuilder builder,
            bool fullscreenDialog = default) : base(fullscreenDialog: fullscreenDialog)
        {
            Builder = builder;
        }

        public WidgetBuilder Builder { get; }

        public override TimeSpan TransitionDuration => Ms(300);

        public override Color? BarrierColor => null;

        public override string? BarrierLabel => null;

        public override Widget BuildPage(BuildContext context) => Builder(context);

        public override Widget BuildTransitions(
            BuildContext context,
            Animation<double> animation,
            Animation<double> secondaryAnimation,
            Widget child)
        {
            return child;
        }
    }

    private sealed class ScaffoldWithPrimaryScrollView : StatefulWidget
    {
        public override State CreateState() => new ScaffoldWithPrimaryScrollViewState();
    }

    private sealed class ScaffoldWithPrimaryScrollViewState : State<ScaffoldWithPrimaryScrollView>
    {
        public ScrollController Controller { get; } = new ScrollController(initialScrollOffset: 1000);

        public override Widget Build(BuildContext context)
        {
            return new MediaQuery(
                data: new MediaQueryData(Padding: EdgeInsets.Only(top: 25.0)),
                child: new PrimaryScrollController(
                    controller: Controller,
                    child: new Scaffold(body: new SingleChildScrollView(
                        primary: true,
                        child: new SizedBox(height: 2000)))));
        }
    }

    // Regression test for https://github.com/flutter/flutter/issues/117004
    [Fact(DisplayName = "can rebuild and remove bottomSheet at the same time")]
    public void CanRebuildAndRemoveBottomSheetAtTheSameTime()
    {
        using FrameworkDartTester tester = CreateTester();
        bool themeIsLight = true;
        bool? defaultBottomSheet = true;
        var bottomSheetKey1 = new LabeledGlobalKey<State<StatefulWidget>>(null);
        var bottomSheetKey2 = new LabeledGlobalKey<State<StatefulWidget>>(null);
        StateSetter setState = null!;

        tester.PumpWidget(new StatefulBuilder(builder: (_, stateSetter) =>
        {
            setState = stateSetter;
            return new MaterialApp(
                theme: themeIsLight ? new ThemeData() : ThemeData.Dark,
                home: new Scaffold(
                    bottomSheet: defaultBottomSheet is null
                        ? null
                        : defaultBottomSheet!.Value
                            ? new Container(
                                key: bottomSheetKey1,
                                width: double.PositiveInfinity,
                                height: 100,
                                color: MaterialColors.Blue,
                                child: new Text("BottomSheet"))
                            : new Container(
                                key: bottomSheetKey2,
                                width: double.PositiveInfinity,
                                height: 100,
                                color: MaterialColors.Red,
                                child: new Text("BottomSheet")),
                    body: new Placeholder()));
        }));

        Finds.OneWidget(Find.ByKey(bottomSheetKey1));
        Finds.Nothing(Find.ByKey(bottomSheetKey2));

        // Change to the other bottomSheet.
        setState(() =>
        {
            defaultBottomSheet = false;
        });
        Finds.OneWidget(Find.ByKey(bottomSheetKey1));
        Finds.Nothing(Find.ByKey(bottomSheetKey2));
        tester.PumpAndSettle();
        Finds.Nothing(Find.ByKey(bottomSheetKey1));
        Finds.OneWidget(Find.ByKey(bottomSheetKey2));

        // Set bottomSheet to null, which starts its exit animation.
        setState(() =>
        {
            defaultBottomSheet = null;
        });
        Finds.Nothing(Find.ByKey(bottomSheetKey1));
        Finds.OneWidget(Find.ByKey(bottomSheetKey2));

        // While the bottomSheet is on the way out, change the theme to cause it to
        // rebuild.
        setState(() =>
        {
            themeIsLight = false;
        });
        Finds.Nothing(Find.ByKey(bottomSheetKey1));
        Finds.OneWidget(Find.ByKey(bottomSheetKey2));

        // The most recent bottomSheet remains on screen during the exit animation.
        tester.Pump(BottomSheetExitDuration);
        Finds.Nothing(Find.ByKey(bottomSheetKey1));
        Finds.OneWidget(Find.ByKey(bottomSheetKey2));

        // After animating out, the bottomSheet is gone.
        tester.PumpAndSettle();
        Finds.Nothing(Find.ByKey(bottomSheetKey1));
        Finds.Nothing(Find.ByKey(bottomSheetKey2));

        Assert.Null(tester.TakeException());
    }
}
