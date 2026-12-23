using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/heroes_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class HeroesUpstreamDartParityTests
{
    private static Key FirstKey = new ValueKey<string>("first");

    private static Key SecondKey = new ValueKey<string>("second");

    private static Key ThirdKey = new ValueKey<string>("third");

    private static Key SimpleKey = new ValueKey<string>("simple");

    private static Key HomeRouteKey = new ValueKey<string>("homeRoute");

    private static Key RouteTwoKey = new ValueKey<string>("routeTwo");

    private static Key RouteThreeKey = new ValueKey<string>("routeThree");

    private static bool TransitionFromUserGestures = false;

    private static readonly Dictionary<string, WidgetBuilder> Routes = new Dictionary<string, WidgetBuilder>
    {
        ["/"] = (BuildContext context) => new Plumix.Material.Material(child: new ListView(
            key: HomeRouteKey,
            children:
            [
                new SizedBox(height: 100.0, width: 100.0),
                new Card(child: new Hero(
                    tag: "a",
                    transitionOnUserGestures: TransitionFromUserGestures,
                    child: new SizedBox(height: 100.0, width: 100.0, key: FirstKey))),
                new SizedBox(height: 100.0, width: 100.0),
                new TextButton(child: new Text("two"), onPressed: () => Navigator.PushNamed(context, "/two")),
                new TextButton(child: new Text("twoInset"), onPressed: () => Navigator.PushNamed(context, "/twoInset")),
                new TextButton(child: new Text("simple"), onPressed: () => Navigator.PushNamed(context, "/simple")),
            ])),
        ["/two"] = (BuildContext context) => new Plumix.Material.Material(child: new ListView(
            key: RouteTwoKey,
            children:
            [
                new TextButton(child: new Text("pop"), onPressed: () => Navigator.Pop(context)),
                new SizedBox(height: 150.0, width: 150.0),
                new Card(child: new Hero(
                    tag: "a",
                    transitionOnUserGestures: TransitionFromUserGestures,
                    child: new SizedBox(height: 150.0, width: 150.0, key: SecondKey))),
                new SizedBox(height: 150.0, width: 150.0),
                new TextButton(child: new Text("three"), onPressed: () => Navigator.Push(context, new ThreeRoute())),
            ])),
        ["/twoInset"] = (BuildContext context) => new Plumix.Material.Material(child: new ListView(
            key: RouteTwoKey,
            children:
            [
                new TextButton(child: new Text("pop"), onPressed: () => Navigator.Pop(context)),
                new SizedBox(height: 150.0, width: 150.0),
                new Card(child: new Padding(
                    insets: EdgeInsets.Only(left: 50.0),
                    child: new Hero(
                        tag: "a",
                        transitionOnUserGestures: TransitionFromUserGestures,
                        child: new SizedBox(height: 150.0, width: 150.0, key: SecondKey)))),
                new SizedBox(height: 150.0, width: 150.0),
                new TextButton(child: new Text("three"), onPressed: () => Navigator.Push(context, new ThreeRoute())),
            ])),
        ["/simple"] = (BuildContext context) => new CupertinoPageScaffold(child: new Center(child: new Hero(
            tag: "a",
            transitionOnUserGestures: TransitionFromUserGestures,
            child: new SizedBox(height: 150.0, width: 150.0, key: SimpleKey)))),
    };

    private readonly RasterImage _testImage = CreateTestImage();

    private void SetUp()
    {
        TransitionFromUserGestures = false;
    }

    [Fact(DisplayName = "Heroes animate")]
    public void HeroesAnimate()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new MaterialApp(routes: Routes));

        // the initial setup.
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(FirstKey));
        Finds.Nothing(Find.ByKey(SecondKey));

        tester.Tap(Find.Text("two"));
        tester.Pump();
        // begin navigation
        // at this stage, the second route is offstage, so that we can form the
        // hero party.
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsOffstage(Find.ByKey(SecondKey, skipOffstage: false));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(SecondKey, skipOffstage: false));

        tester.Pump();

        // at this stage, the heroes have just gone on their journey, we are
        // seeing them at t=16ms. The original page no longer contains the hero.
        Finds.Nothing(Find.ByKey(FirstKey));

        Finds.OneWidget(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsNotInCard(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(SecondKey));

        tester.Pump();

        // t=32ms for the journey. Surely they are still at it.
        Finds.Nothing(Find.ByKey(FirstKey));

        Finds.OneWidget(Find.ByKey(SecondKey));

        Finds.OneWidget(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsNotInCard(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(SecondKey));

        tester.Pump(TimeSpan.FromSeconds(1));

        // t=1.032s for the journey. The journey has ended (it ends this frame, in
        // fact). The hero should now be in the new page, onstage. The original
        // widget will be back as well now (though not visible).
        Finds.Nothing(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(SecondKey));

        tester.Pump();

        // Should not change anything.
        Finds.Nothing(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(SecondKey));

        // Now move on to view 3
        tester.Tap(Find.Text("three"));
        tester.Pump();
        // begin navigation
        // at this stage, the second route is offstage, so that we can form the
        // hero party.
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsOffstage(Find.ByKey(ThirdKey, skipOffstage: false));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(ThirdKey, skipOffstage: false));

        tester.Pump();

        // at this stage, the heroes have just gone on their journey, we are
        // seeing them at t=16ms. The original page no longer contains the hero.
        Finds.Nothing(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(ThirdKey));
        WidgetsTestUtils.AssertIsNotInCard(Find.ByKey(ThirdKey));

        tester.Pump();

        // t=32ms for the journey. Surely they are still at it.
        Finds.Nothing(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(ThirdKey));
        WidgetsTestUtils.AssertIsNotInCard(Find.ByKey(ThirdKey));

        tester.Pump(TimeSpan.FromSeconds(1));

        // t=1.032s for the journey. The journey has ended (it ends this frame, in
        // fact). The hero should now be in the new page, onstage.
        Finds.Nothing(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(ThirdKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(ThirdKey));

        tester.Pump();

        // Should not change anything.
        Finds.Nothing(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(ThirdKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(ThirdKey));
    }

    [Fact(DisplayName = "Heroes still animate after hero controller is swapped.")]
    public void HeroesStillAnimateAfterHeroControllerIsSwapped()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var key = new LabeledGlobalKey<NavigatorState>(null);
        var heroKey = new UniqueKey();
        var controller1 = new HeroController();
        tester.AddTearDown(() => controller1.Dispose());

        tester.PumpWidget(new HeroControllerScope(
            controller: controller1,
            child: new TestDependencies(child: new Navigator(
                key: key,
                initialRoute: "navigator1",
                onGenerateRoute: s => new MaterialPageRoute<object?>(
                    builder: c => new Hero(
                        tag: "hero",
                        child: new Container(),
                        flightShuttleBuilder: (flightContext, animation, flightDirection, fromHeroContext,
                            toHeroContext) =>
                            new Container(
                            key: heroKey)),
                    settings: s)))));
        key.CurrentState!.Push(new MaterialPageRoute<object?>(builder: c => new Hero(
            tag: "hero",
            child: new Container(),
            flightShuttleBuilder: (flightContext, animation, flightDirection, fromHeroContext, toHeroContext) =>
                new Container(
                key: heroKey))));

        Finds.Nothing(Find.ByKey(heroKey));
        // Begins the navigation
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(30));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(heroKey));
        var controller2 = new HeroController();
        tester.AddTearDown(() => controller2.Dispose());

        // Pumps a new hero controller.
        tester.PumpWidget(new HeroControllerScope(
            controller: controller2,
            child: new TestDependencies(child: new Navigator(
                key: key,
                initialRoute: "navigator1",
                onGenerateRoute: s => new MaterialPageRoute<object?>(
                    builder: c => new Hero(
                        tag: "hero",
                        child: new Container(),
                        flightShuttleBuilder: (flightContext, animation, flightDirection, fromHeroContext,
                            toHeroContext) =>
                            new Container(
                            key: heroKey)),
                    settings: s)))));

        // The original animation still flies.
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(heroKey));
        // Waits for the animation finishes.
        tester.PumpAndSettle();
        Finds.Nothing(Find.ByKey(heroKey));
    }

    [Fact(DisplayName = "Heroes should unhide if no animation")]
    public void HeroesShouldUnhideIfNoAnimation()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        var nav = new LabeledGlobalKey<NavigatorState>(null);
        List<Page> pages =
        [
            new MaterialPage<object?>(
                name: "1",
                child: new Hero(tag: "hero", child: new SizedBox(key: key1, width: 20.0, height: 20.0))),
        ];
        var controller = new HeroController();
        tester.AddTearDown(() => controller.Dispose());
        Widget BuildWidget()
        {
            return new MaterialApp(home: new HeroControllerScope(
                controller: controller,
                child: new Navigator(key: nav, pages: pages, onDidRemovePage: page => { })));
        }

        tester.PumpWidget(BuildWidget());
        Finds.OneWidget(Find.ByKey(key1));

        pages =
        [
            .. pages,
            new MaterialPage<object?>(
                name: "2",
                child: new Hero(tag: "hero", child: new SizedBox(key: key2, width: 20.0, height: 20.0))),
        ];
        tester.PumpWidget(BuildWidget());
        tester.PumpAndSettle();
        Finds.Nothing(Find.ByKey(key1));
        Finds.OneWidget(Find.ByKey(key2));

        MaterialDialogs.ShowDialog<object?>(
            context: nav.CurrentContext!,
            useRootNavigator: false,
            builder: context => new Text("dialog"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("dialog"));

        // Pop the dialog and remove last page at the same time.
        nav.CurrentState!.Pop();
        pages = pages.ToList();
        pages.TakeAt(^1);
        tester.PumpWidget(BuildWidget());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByKey(key1));
    }

    [Fact(DisplayName = "Heroes animate should hide original hero")]
    public void HeroesAnimateShouldHideOriginalHero()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new MaterialApp(routes: Routes));
        // Checks initial state.
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(FirstKey));
        Finds.Nothing(Find.ByKey(SecondKey));

        tester.Tap(Find.Text("two"));
        tester.PumpAndSettle();
        // Waits for transition finishes.
        Finds.Nothing(Find.ByKey(FirstKey));
        Offstage first = tester.Widget<Offstage>(
            Find.Ancestor(
                of: Find.ByKey(FirstKey, skipOffstage: false),
                matching: Find.ByType<Offstage>(skipOffstage: false)).First);
        // Original hero should stay hidden.
        Assert.True(first.IsOffstage);
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(SecondKey));
    }

    [Fact(DisplayName = "Destination hero is rebuilt midflight")]
    public void DestinationHeroIsRebuiltMidflight()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var route = new MutatingRoute();

        tester.PumpWidget(new MaterialApp(home: new Plumix.Material.Material(child: new ListView(
            children:
            [
                new Hero(tag: "a", child: new Text("foo")),
                new Builder(builder: context => new TextButton(
                    child: new Text("two"),
                    onPressed: () => Navigator.Push(context, route))),
            ]))));

        tester.Tap(Find.Text("two"));
        tester.Pump(TimeSpan.FromMilliseconds(10));

        route.MarkNeedsBuild();

        tester.Pump(TimeSpan.FromMilliseconds(10));
        tester.Pump(TimeSpan.FromSeconds(1));
    }

    [Fact(DisplayName = "Default Hero animation is fastOutSlowIn")]
    public void DefaultHeroAnimationIsFastOutSlowIn()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var observer = new TransitionDurationObserver();
        tester.PumpWidget(new MaterialApp(navigatorObservers: [observer], routes: Routes));
        tester.Tap(Find.Text("two"));
        tester.Pump();
        // begin navigation
        // Expect the height of the secondKey Hero to vary from 100 to 150
        // over duration and according to curve.
        TimeSpan duration = observer.TransitionDuration;
        Curve curve = Curves.FastOutSlowIn;
        double initialHeight = tester.GetSize(Find.ByKey(FirstKey, skipOffstage: false)).Height;
        double finalHeight = tester.GetSize(Find.ByKey(SecondKey, skipOffstage: false)).Height;
        double deltaHeight = finalHeight - initialHeight;
        const double epsilon = 0.001;

        tester.Pump(duration * 0.25);
        Assert.Equal(
            curve.Transform(0.25) * deltaHeight + initialHeight,
            tester.GetSize(Find.ByKey(SecondKey)).Height,
            epsilon);

        tester.Pump(duration * 0.25);
        Assert.Equal(
            curve.Transform(0.50) * deltaHeight + initialHeight,
            tester.GetSize(Find.ByKey(SecondKey)).Height,
            epsilon);

        tester.Pump(duration * 0.25);
        Assert.Equal(
            curve.Transform(0.75) * deltaHeight + initialHeight,
            tester.GetSize(Find.ByKey(SecondKey)).Height,
            epsilon);

        tester.Pump(duration * 0.25);
        Assert.Equal(
            curve.Transform(1.0) * deltaHeight + initialHeight,
            tester.GetSize(Find.ByKey(SecondKey)).Height,
            epsilon);
    }

    [Theory(DisplayName = "Heroes animation curve is customizable with curve=X")]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void HeroesAnimationCurveIsCustomizableWithCurveX(int index)
    {
        Curve curve = new Curve[]
        {
            Curves.Linear,
            Curves.Ease,
            Curves.LinearToEaseOut,
            Curves.EaseInOutCubicEmphasized,
            Curves.FastOutSlowIn,
        }[index];
        using var tester = new FrameworkDartTester();
        SetUp();
        var observer = new TransitionDurationObserver();
        tester.PumpWidget(new MaterialApp(
            navigatorObservers: [observer],
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/"] = (BuildContext context) => new Plumix.Material.Material(child: new ListView(
                    children:
                    [
                        new SizedBox(height: 100.0, width: 100.0),
                        new Card(child: new Hero(
                            tag: "a",
                            transitionOnUserGestures: TransitionFromUserGestures,
                            curve: curve,
                            child: new SizedBox(height: 100.0, width: 100.0, key: FirstKey))),
                        new SizedBox(height: 100.0, width: 100.0),
                        new TextButton(child: new Text("two"), onPressed: () => Navigator.PushNamed(context, "/two")),
                    ])),
                ["/two"] = (BuildContext context) => new Plumix.Material.Material(child: new ListView(
                    key: RouteTwoKey,
                    children:
                    [
                        new TextButton(child: new Text("pop"), onPressed: () => Navigator.Pop(context)),
                        new SizedBox(height: 150.0, width: 150.0),
                        new Card(child: new Hero(
                            tag: "a",
                            transitionOnUserGestures: TransitionFromUserGestures,
                            curve: curve,
                            child: new SizedBox(height: 150.0, width: 150.0, key: SecondKey))),
                    ])),
            }));

        tester.Tap(Find.Text("two"));
        tester.Pump();
        // begin navigation
        // Expect the height of the secondKey Hero to vary from 100 to 150
        // over duration and according to curve.
        TimeSpan duration = observer.TransitionDuration;
        double initialHeight = tester.GetSize(Find.ByKey(FirstKey, skipOffstage: false)).Height;
        double finalHeight = tester.GetSize(Find.ByKey(SecondKey, skipOffstage: false)).Height;
        double deltaHeight = finalHeight - initialHeight;
        const double epsilon = 0.001;
        string curveName = curve.ToString()!;

        tester.Pump(duration * 0.25);
        Assert.Equal(
            curve.Transform(0.25) * deltaHeight + initialHeight,
            tester.GetSize(Find.ByKey(SecondKey)).Height,
            epsilon);

        tester.Pump(duration * 0.25);
        Assert.Equal(
            curve.Transform(0.50) * deltaHeight + initialHeight,
            tester.GetSize(Find.ByKey(SecondKey)).Height,
            epsilon);

        tester.Pump(duration * 0.25);
        Assert.Equal(
            curve.Transform(0.75) * deltaHeight + initialHeight,
            tester.GetSize(Find.ByKey(SecondKey)).Height,
            epsilon);

        tester.Pump(duration * 0.25);
        Assert.Equal(
            curve.Transform(1.0) * deltaHeight + initialHeight,
            tester.GetSize(Find.ByKey(SecondKey)).Height,
            epsilon);
    }

    [Fact(DisplayName = "Heroes are not interactive")]
    public void HeroesAreNotInteractive()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        List<string> log = [];

        tester.PumpWidget(new MaterialApp(
            home: new Center(child: new Hero(
                tag: "foo",
                child: new GestureDetector(
                    onTap: () => log.Add("foo"),
                    child: new SizedBox(width: 100.0, height: 100.0, child: new Text("foo"))))),
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/next"] = (BuildContext context) => new Align(
                    alignment: Alignment.TopLeft,
                    child: new Hero(
                        tag: "foo",
                        child: new GestureDetector(
                            onTap: () => log.Add("bar"),
                            child: new SizedBox(width: 100.0, height: 150.0, child: new Text("bar"))))),
            }));

        Assert.Empty(log);
        tester.Tap(Find.Text("foo"));
        Assert.Equal((string[])["foo"], log);
        log.Clear();

        NavigatorState navigator = tester.State<NavigatorState>(Find.ByType<Navigator>());
        navigator.PushNamed("/next");

        Assert.Empty(log);
        tester.Tap(Find.Text("foo", skipOffstage: false));
        Assert.Empty(log);

        tester.Pump(TimeSpan.FromMilliseconds(10));
        tester.Tap(Find.Text("foo", skipOffstage: false));
        Assert.Empty(log);
        tester.Tap(Find.Text("bar", skipOffstage: false));
        Assert.Empty(log);

        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.Nothing(Find.Text("foo"));
        tester.Tap(Find.Text("bar", skipOffstage: false));
        Assert.Empty(log);

        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("foo"));
        tester.Tap(Find.Text("bar"));
        Assert.Equal((string[])["bar"], log);
    }

    [Fact(DisplayName = "Popping on first frame does not cause hero observer to crash")]
    public void PoppingOnFirstFrameDoesNotCauseHeroObserverToCrash()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new MaterialApp(onGenerateRoute: settings => new MaterialPageRoute<object?>(
            settings: settings,
            builder: context => new Hero(tag: "test", child: new Container()))));
        tester.Pump();

        Finder heroes = Find.ByType<Hero>();
        Finds.OneWidget(heroes);

        Navigator.PushNamed(heroes.Evaluate().First(), "test");
        tester.Pump();
        // adds the new page to the tree...
        Navigator.Pop(heroes.Evaluate().First());
        tester.Pump();
    }

    [Fact(DisplayName = "Overlapping starting and ending a hero transition works ok")]
    public void OverlappingStartingAndEndingAHeroTransitionWorksOk()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new MaterialApp(onGenerateRoute: settings => new MaterialPageRoute<object?>(
            settings: settings,
            builder: context => new Hero(tag: "test", child: new Container()))));
        tester.Pump();

        Finder heroes = Find.ByType<Hero>();
        Finds.OneWidget(heroes);

        Navigator.PushNamed(heroes.Evaluate().First(), "test");
        tester.Pump();
        tester.Pump(TimeSpan.FromHours(1));

        Navigator.PushNamed(heroes.Evaluate().First(), "test");
        tester.Pump();
        tester.Pump(TimeSpan.FromHours(1));

        Navigator.Pop(heroes.Evaluate().First());
        tester.Pump();
        Navigator.Pop(heroes.Evaluate().First());
        tester.Pump(TimeSpan.FromHours(1));
        // so the first transition is finished, but the second hasn't started
        tester.Pump();
    }

    [DebugOnlyFact(DisplayName = "One route, two heroes, same tag, throws")]
    public void OneRouteTwoHeroesSameTagThrows()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new MaterialApp(home: new Plumix.Material.Material(child: new ListView(
            children:
            [
                new Hero(tag: "a", child: new Text("a")),
                new Hero(tag: "a", child: new Text("a too")),
                new Builder(builder: context => new TextButton(
                    child: new Text("push"),
                    onPressed: () => Navigator.Push(
                        context,
                        new PageRouteBuilder(pageBuilder: (context, _, _) => new Text("fail"))))),
            ]))));

        tester.Tap(Find.Text("push"));
        tester.Pump();
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal(3, error.Diagnostics.Count);
        DiagnosticsNode last = error.Diagnostics[^1];
        Assert.IsAssignableFrom<DiagnosticsProperty<StatefulElement>>(last);
        Assert.Equal(
            "# Here is the subtree for one of the offending heroes: Hero\n",
            FrameworkDartTester.IgnoringHashCodes(last.ToStringDeep()));
        Assert.Equal(DiagnosticsTreeStyle.Dense, last.Style);
        Assert.Equal(
            "FlutterError\n"
                + "   There are multiple heroes that share the same tag within a\n"
                + "   subtree.\n"
                + "   Within each subtree for which heroes are to be animated (i.e. a\n"
                + "   PageRoute subtree), each Hero must have a unique non-null tag.\n"
                + "   In this case, multiple heroes had the following tag: a\n"
                + "   ├# Here is the subtree for one of the offending heroes: Hero\n",
            FrameworkDartTester.IgnoringHashCodes(error.ToStringDeep()));
    }

    [Fact(DisplayName = "Hero push transition interrupted by a pop")]
    public void HeroPushTransitionInterruptedByAPop()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var observer = new TransitionDurationObserver();
        tester.PumpWidget(new MaterialApp(navigatorObservers: [observer], routes: Routes));

        // Initially the firstKey Card on the '/' route is visible
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(FirstKey));
        Finds.Nothing(Find.ByKey(SecondKey));

        // Pushes MaterialPageRoute '/two'.
        tester.Tap(Find.Text("two"));

        // Start the flight of Hero 'a' from route '/' to route '/two'. Route '/two'
        // is now offstage.
        tester.Pump();

        double initialHeight = tester.GetSize(Find.ByKey(FirstKey)).Height;
        double finalHeight = tester.GetSize(Find.ByKey(SecondKey, skipOffstage: false)).Height;
        Assert.True(finalHeight > initialHeight);
        // simplify the checks below
        // Build the first hero animation frame in the navigator's overlay.
        tester.Pump();

        // At this point the hero widgets have been replaced by placeholders
        // and the destination hero has been moved to the overlay.
        Finds.Nothing(Find.Descendant(of: Find.ByKey(HomeRouteKey), matching: Find.ByKey(FirstKey)));
        Finds.Nothing(Find.Descendant(of: Find.ByKey(RouteTwoKey), matching: Find.ByKey(SecondKey)));
        Finds.Nothing(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(SecondKey));

        tester.Pump(observer.TransitionDuration / 2);
        double heightMidFlight = tester.GetSize(Find.ByKey(SecondKey)).Height;
        Assert.True(heightMidFlight > initialHeight);
        Assert.True(heightMidFlight < finalHeight);

        // Pop route '/two' before the push transition to '/two' has finished.
        tester.Tap(Find.Text("pop"));

        // Restart the flight of Hero 'a'. Now it's flying from route '/two' to
        // route '/'.
        tester.Pump();

        // After flying in the opposite direction for 50ms Hero 'a' will
        // be smaller than it was, but bigger than its initial size.
        tester.Pump(TimeSpan.FromMilliseconds(50));
        double heightBeforeMid = tester.GetSize(Find.ByKey(SecondKey)).Height;
        Assert.True(heightBeforeMid < heightMidFlight);
        Assert.True(finalHeight > heightBeforeMid);

        // Hero a's return flight at 149ms. The outgoing (push) flight took
        // 150ms so we should be just about back to where Hero 'a' started.
        tester.Pump(TimeSpan.FromMilliseconds(99));
        // Dart evaluates this matcher without an expect.
        _ = tester.GetSize(Find.ByKey(SecondKey)).Height - initialHeight;

        // The flight is finished. We're back to where we started.
        tester.Pump(observer.TransitionDuration);
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(FirstKey));
        Finds.Nothing(Find.ByKey(SecondKey));
    }

    [Theory(DisplayName = "Hero pop transition interrupted by a push")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Linux)]
    public void HeroPopTransitionInterruptedByAPush(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        var observer = new TransitionDurationObserver();
        tester.PumpWidget(new MaterialApp(
            routes: Routes,
            navigatorObservers: [observer],
            theme: new ThemeData(
                pageTransitionsTheme: new PageTransitionsTheme(builders: new Dictionary<TargetPlatform,
                    PageTransitionsBuilder>
            {
                [TargetPlatform.Android] = new FadeUpwardsPageTransitionsBuilder(),
            }))));

        // Pushes MaterialPageRoute '/two'.
        tester.Tap(Find.Text("two"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        // Now the secondKey Card on the '/2' route is visible
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(SecondKey));
        Finds.Nothing(Find.ByKey(FirstKey));

        // Pop MaterialPageRoute '/two'.
        tester.Tap(Find.Text("pop"));

        // Start the flight of Hero 'a' from route '/two' to route '/'. Route '/two'
        // is now offstage.
        tester.Pump();

        double initialHeight = tester.GetSize(Find.ByKey(SecondKey)).Height;
        double finalHeight = tester.GetSize(Find.ByKey(FirstKey, skipOffstage: false)).Height;
        Assert.True(finalHeight < initialHeight);
        // simplify the checks below
        // Build the first hero animation frame in the navigator's overlay.
        tester.Pump();

        // At this point the hero widgets have been replaced by placeholders
        // and the destination hero has been moved to the overlay.
        Finds.Nothing(Find.Descendant(of: Find.ByKey(HomeRouteKey), matching: Find.ByKey(FirstKey)));
        Finds.Nothing(Find.Descendant(of: Find.ByKey(RouteTwoKey), matching: Find.ByKey(SecondKey)));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(FirstKey));
        Finds.Nothing(Find.ByKey(SecondKey));

        // The duration of a MaterialPageRoute's transition is 300ms.
        // At 150ms Hero 'a' is mid-flight.
        tester.Pump(TimeSpan.FromMilliseconds(150));
        double height150ms = tester.GetSize(Find.ByKey(FirstKey)).Height;
        Assert.True(height150ms < initialHeight);
        Assert.True(height150ms > finalHeight);

        // Push route '/two' before the pop transition from '/two' has finished.
        tester.Tap(Find.Text("two"));

        // Restart the flight of Hero 'a'. Now it's flying from route '/' to
        // route '/two'.
        tester.Pump();

        // After flying in the opposite direction for 50ms Hero 'a' will
        // be smaller than it was, but bigger than its initial size.
        tester.Pump(TimeSpan.FromMilliseconds(50));
        double height200ms = tester.GetSize(Find.ByKey(FirstKey)).Height;
        Assert.True(height200ms > height150ms);
        Assert.True(finalHeight < height200ms);

        // Hero a's return flight at 149ms. The outgoing (push) flight took
        // 150ms so we should be just about back to where Hero 'a' started.
        tester.Pump(TimeSpan.FromMilliseconds(99));
        // Dart evaluates this matcher without an expect.
        _ = tester.GetSize(Find.ByKey(FirstKey)).Height - initialHeight;

        // The flight is finished. We're back to where we started.
        tester.Pump(observer.TransitionDuration);
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(SecondKey));
        Finds.Nothing(Find.ByKey(FirstKey));
    }

    [Fact(DisplayName = "Destination hero disappears mid-flight")]
    public void DestinationHeroDisappearsMidFlight()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var homeHeroKey = new ValueKey<string>("home hero");
        var routeHeroKey = new ValueKey<string>("route hero");
        var observer = new TransitionDurationObserver();
        bool routeIncludesHero = true;
        StateSetter heroCardSetState = null!;

        // Show a 200x200 Hero tagged 'H', with key routeHeroKey
        var route = new MaterialPageRoute<object?>(builder: context => new Plumix.Material.Material(child: new ListView(
            children:
            [
                new StatefulBuilder(builder: (context, setState) =>
                {
                    heroCardSetState = setState;
                    return new Card(
                        child: routeIncludesHero
                            ? new Hero(tag: "H", child: new SizedBox(key: routeHeroKey, height: 200.0, width: 200.0))
                            : new SizedBox(height: 200.0, width: 200.0));
                }),
                new TextButton(child: new Text("POP"), onPressed: () => Navigator.Pop(context)),
            ])));

        // Show a 100x100 Hero tagged 'H' with key homeHeroKey
        tester.PumpWidget(new MaterialApp(
            navigatorObservers: [observer],
            home: new Scaffold(body: new Builder(builder: context =>
            {
                // Navigator.push() needs context
                return new ListView(
                    children:
                    [
                        new Card(child: new Hero(
                            tag: "H",
                            child: new SizedBox(key: homeHeroKey, height: 100.0, width: 100.0))),
                        new TextButton(child: new Text("PUSH"), onPressed: () => Navigator.Push(context, route)),
                    ]);
            }))));

        // Pushes route
        tester.Tap(Find.Text("PUSH"));
        tester.Pump();
        tester.Pump();
        double initialHeight = tester.GetSize(Find.ByKey(routeHeroKey)).Height;

        tester.Pump(TimeSpan.FromMilliseconds(10));
        double midflightHeight = tester.GetSize(Find.ByKey(routeHeroKey)).Height;
        Assert.True(midflightHeight > initialHeight);
        Assert.True(midflightHeight < 200.0);

        tester.Pump(observer.TransitionDuration);
        tester.Pump();
        double finalHeight = tester.GetSize(Find.ByKey(routeHeroKey)).Height;
        Assert.Equal(200.0, finalHeight);

        // Complete the flight
        tester.Pump(TimeSpan.FromMilliseconds(100));

        // Rebuild route with its Hero
        heroCardSetState(() => routeIncludesHero = true);
        tester.Pump();

        // Pops route
        tester.Tap(Find.Text("POP"));
        tester.Pump();
        tester.Pump();

        tester.Pump(TimeSpan.FromMilliseconds(10));
        midflightHeight = tester.GetSize(Find.ByKey(homeHeroKey)).Height;
        Assert.True(midflightHeight < finalHeight);
        Assert.True(midflightHeight > 100.0);

        // Remove the destination hero midflight
        heroCardSetState(() => routeIncludesHero = false);
        tester.Pump();

        tester.Pump(observer.TransitionDuration);
        finalHeight = tester.GetSize(Find.ByKey(homeHeroKey)).Height;
        Assert.Equal(100.0, finalHeight);
    }

    [Fact(DisplayName = "Destination hero scrolls mid-flight")]
    public void DestinationHeroScrollsMidFlight()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var homeHeroKey = new ValueKey<string>("home hero");
        var routeHeroKey = new ValueKey<string>("route hero");
        var routeContainerKey = new ValueKey<string>("route hero container");
        var observer = new TransitionDurationObserver();

        // Show a 200x200 Hero tagged 'H', with key routeHeroKey
        var route = new MaterialPageRoute<object?>(builder: context => new Plumix.Material.Material(child: new ListView(
            children:
            [
                new SizedBox(height: 100.0),
                new Container(
                    key: routeContainerKey,
                    child: new Hero(tag: "H", child: new SizedBox(key: routeHeroKey, height: 200.0, width: 200.0))),
                new TextButton(child: new Text("POP"), onPressed: () => Navigator.Pop(context)),
                new SizedBox(height: 600.0),
            ])));

        // Show a 100x100 Hero tagged 'H' with key homeHeroKey
        tester.PumpWidget(new MaterialApp(
            navigatorObservers: [observer],
            theme: new ThemeData(
                pageTransitionsTheme: new PageTransitionsTheme(builders: new Dictionary<TargetPlatform,
                    PageTransitionsBuilder>
            {
                [TargetPlatform.Android] = new FadeUpwardsPageTransitionsBuilder(),
            })),
            home: new Scaffold(body: new Builder(builder: context =>
            {
                // Navigator.push() needs context
                return new ListView(
                    children:
                    [
                        new SizedBox(height: 200.0),
                        new Hero(tag: "H", child: new SizedBox(key: homeHeroKey, height: 100.0, width: 100.0)),
                        new TextButton(child: new Text("PUSH"), onPressed: () => Navigator.Push(context, route)),
                        new SizedBox(height: 600.0),
                    ]);
            }))));

        // Pushes route
        tester.Tap(Find.Text("PUSH"));
        tester.Pump();
        tester.Pump();

        double initialY = tester.GetTopLeft(Find.ByKey(routeHeroKey)).Dy;
        Assert.Equal(200.0, initialY);

        tester.Pump(TimeSpan.FromMilliseconds(100));
        double yAt100ms = tester.GetTopLeft(Find.ByKey(routeHeroKey)).Dy;
        Assert.True(yAt100ms < 200.0);
        Assert.True(yAt100ms > 100.0);

        // Scroll the target upwards by 25 pixels. The Hero flight's Y coordinate
        // will be redirected from 100 to 75.
        tester.Drag(Find.ByKey(routeContainerKey), new Offset(0.0, -25.0));
        // the container itself wouldn't be hit
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(10));
        double yAt110ms = tester.GetTopLeft(Find.ByKey(routeHeroKey)).Dy;
        Assert.True(yAt110ms < yAt100ms);
        Assert.True(yAt110ms > 75.0);

        tester.Pump(observer.TransitionDuration);
        tester.Pump();
        double finalHeroY = tester.GetTopLeft(Find.ByKey(routeHeroKey)).Dy;
        Assert.Equal(75.0, finalHeroY);
    }

    [Fact(DisplayName = "Destination hero scrolls out of view mid-flight")]
    public void DestinationHeroScrollsOutOfViewMidFlight()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var homeHeroKey = new ValueKey<string>("home hero");
        var routeHeroKey = new ValueKey<string>("route hero");
        var routeContainerKey = new ValueKey<string>("route hero container");
        var observer = new TransitionDurationObserver();

        // Show a 200x200 Hero tagged 'H', with key routeHeroKey
        var route = new MaterialPageRoute<object?>(builder: context => new Plumix.Material.Material(child: new ListView(
            cacheExtent: 0.0,
            children:
            [
                new SizedBox(height: 100.0),
                new Container(
                    key: routeContainerKey,
                    child: new Hero(tag: "H", child: new SizedBox(key: routeHeroKey, height: 200.0, width: 200.0))),
                new SizedBox(height: 800.0),
            ])));

        // Show a 100x100 Hero tagged 'H' with key homeHeroKey
        tester.PumpWidget(new MaterialApp(
            navigatorObservers: [observer],
            home: new Scaffold(body: new Builder(builder: context =>
            {
                // Navigator.push() needs context
                return new ListView(
                    children:
                    [
                        new SizedBox(height: 200.0),
                        new Hero(tag: "H", child: new SizedBox(key: homeHeroKey, height: 100.0, width: 100.0)),
                        new TextButton(child: new Text("PUSH"), onPressed: () => Navigator.Push(context, route)),
                    ]);
            }))));

        // Pushes route
        tester.Tap(Find.Text("PUSH"));
        tester.Pump();
        tester.Pump();

        double initialY = tester.GetTopLeft(Find.ByKey(routeHeroKey)).Dy;
        Assert.Equal(200.0, initialY);

        tester.Pump(TimeSpan.FromMilliseconds(100));
        double yAt100ms = tester.GetTopLeft(Find.ByKey(routeHeroKey)).Dy;
        Assert.True(yAt100ms < 200.0);
        Assert.True(yAt100ms > 100.0);

        tester.Drag(Find.ByKey(routeContainerKey), new Offset(0.0, -400.0));
        // the container itself wouldn't be hit
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.Nothing(Find.ByKey(routeContainerKey));
        // Scrolled off the top
        // Flight continues (the hero will fade out) even though the destination
        // no longer exists.
        double yAt110ms = tester.GetTopLeft(Find.ByKey(routeHeroKey)).Dy;
        Assert.True(yAt110ms < yAt100ms);
        Assert.True(yAt110ms > 100.0);

        tester.Pump(observer.TransitionDuration);
        Finds.Nothing(Find.ByKey(routeHeroKey));
    }

    [Fact(DisplayName = "Aborted flight")]
    public void AbortedFlight()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // See https://github.com/flutter/flutter/issues/5798
        var heroABKey = new ValueKey<string>("AB hero");
        var heroBCKey = new ValueKey<string>("BC hero");
        var observer = new TransitionDurationObserver();

        // Show a 150x150 Hero tagged 'BC'
        var routeC =
            new MaterialPageRoute<object?>(builder: context => new Plumix.Material.Material(child: new ListView(
            children:
            [
                new Hero(tag: "BC", child: new SizedBox(key: heroBCKey, height: 150.0, child: new Text("Hero"))),
                new SizedBox(height: 800.0),
            ])));

        // Show a height=200 Hero tagged 'AB' and a height=50 Hero tagged 'BC'
        var routeB =
            new MaterialPageRoute<object?>(builder: context => new Plumix.Material.Material(child: new ListView(
            children:
            [
                new SizedBox(height: 100.0),
                new Hero(tag: "AB", child: new SizedBox(key: heroABKey, height: 200.0, child: new Text("Hero"))),
                new TextButton(child: new Text("PUSH C"), onPressed: () => Navigator.Push(context, routeC)),
                new Hero(tag: "BC", child: new SizedBox(height: 150.0, child: new Text("Hero"))),
                new SizedBox(height: 800.0),
            ])));

        // Show a 100x100 Hero tagged 'AB' with key heroABKey
        tester.PumpWidget(new MaterialApp(
            navigatorObservers: [observer],
            home: new Scaffold(body: new Builder(builder: context =>
            {
                // Navigator.push() needs context
                return new ListView(
                    children:
                    [
                        new SizedBox(height: 200.0),
                        new Hero(tag: "AB", child: new SizedBox(height: 100.0, width: 100.0, child: new Text("Hero"))),
                        new TextButton(child: new Text("PUSH B"), onPressed: () => Navigator.Push(context, routeB)),
                    ]);
            }))));

        // Pushes routeB
        tester.Tap(Find.Text("PUSH B"));
        tester.Pump();
        tester.Pump();

        double initialY = tester.GetTopLeft(Find.ByKey(heroABKey)).Dy;
        Assert.Equal(200.0, initialY);

        tester.Pump((observer.TransitionDuration * 2) / 3);
        double yAt200ms = tester.GetTopLeft(Find.ByKey(heroABKey)).Dy;
        // Hero AB is mid flight.
        Assert.True(yAt200ms < 200.0);
        Assert.True(yAt200ms > 100.0);

        // Pushes route C, causes hero AB's flight to abort, hero BC's flight to start
        tester.Tap(Find.Text("PUSH C"));
        tester.Pump();
        tester.Pump();

        // Hero AB's aborted flight finishes where it was expected although
        // it's been faded out.
        tester.Pump(observer.TransitionDuration / 3);
        Assert.Equal(100.0, tester.GetTopLeft(Find.ByKey(heroABKey)).Dy, 0.1);

        bool IsVisible(RenderObject node)
        {
            RenderObject? currentNode = node;
            while (currentNode != null)
            {
                if (currentNode is RenderAnimatedOpacity animatedOpacity && animatedOpacity.Opacity.Value == 0.0)
                {
                    return false;
                }
                currentNode = currentNode.Parent;
            }
            return true;
        }

        // Of all heroes only one should be visible now.
        tester.Pump(TimeSpan.FromMilliseconds(1));
        IEnumerable<RenderObject> renderObjects = Find.Text("Hero").Evaluate().Select(e => e.RenderObject!);
        Assert.Equal(1, renderObjects.Where(IsVisible).Count());

        // Hero BC's flight finishes normally.
        tester.Pump(observer.TransitionDuration);
        Assert.Equal(0.0, tester.GetTopLeft(Find.ByKey(heroBCKey)).Dy);
    }

    [Fact(DisplayName = "Stateful hero child state survives flight")]
    public void StatefulHeroChildStateSurvivesFlight()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var observer = new TransitionDurationObserver();
        var route = new MaterialPageRoute<object?>(builder: context => new Plumix.Material.Material(child: new ListView(
            children:
            [
                new Card(child: new Hero(
                    tag: "H",
                    child: new SizedBox(height: 200.0, child: new MyStatefulWidget(value: "456")))),
                new TextButton(child: new Text("POP"), onPressed: () => Navigator.Pop(context)),
            ])));

        tester.PumpWidget(new MaterialApp(
            navigatorObservers: [observer],
            home: new Scaffold(body: new Builder(builder: context =>
            {
                // Navigator.push() needs context
                return new ListView(
                    children:
                    [
                        new Card(child: new Hero(
                            tag: "H",
                            child: new SizedBox(height: 100.0, child: new MyStatefulWidget(value: "456")))),
                        new TextButton(child: new Text("PUSH"), onPressed: () => Navigator.Push(context, route)),
                    ]);
            }))));

        Finds.OneWidget(Find.Text("456"));

        // Push route.
        tester.Tap(Find.Text("PUSH"));
        tester.Pump();
        tester.Pump();

        // Push flight underway.
        tester.Pump(TimeSpan.FromMilliseconds(100));
        // Visible in the hero animation.
        Finds.OneWidget(Find.Text("456"));

        // Push flight finished.
        tester.Pump(observer.TransitionDuration);
        Finds.OneWidget(Find.Text("456"));

        // Pop route.
        tester.Tap(Find.Text("POP"));
        tester.Pump();
        tester.Pump();

        // Pop flight underway.
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Finds.OneWidget(Find.Text("456"));

        // Pop flight finished
        tester.Pump(observer.TransitionDuration);
        Finds.OneWidget(Find.Text("456"));
    }

    [Fact(DisplayName = "Hero createRectTween")]
    public void HeroCreateRectTween()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        RectTween BuildCreateRectTween(Rect? begin, Rect? end)
        {
            return new MaterialRectCenterArcTween(begin: begin, end: end);
        }

        Dictionary<string, WidgetBuilder> createRectTweenHeroRoutes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new Plumix.Material.Material(child: new Column(
                crossAxisAlignment: CrossAxisAlignment.Start,
                children:
                [
                    new Hero(
                        tag: "a",
                        createRectTween: BuildCreateRectTween,
                        child: new SizedBox(height: 100.0, width: 100.0, key: FirstKey)),
                    new TextButton(child: new Text("two"), onPressed: () => Navigator.PushNamed(context, "/two")),
                ])),
            ["/two"] = (BuildContext context) => new Plumix.Material.Material(child: new Column(
                children:
                [
                    new SizedBox(
                        height: 200.0,
                        child: new TextButton(child: new Text("pop"), onPressed: () => Navigator.Pop(context))),
                    new Hero(
                        tag: "a",
                        createRectTween: BuildCreateRectTween,
                        child: new SizedBox(height: 200.0, width: 100.0, key: SecondKey)),
                ])),
        };

        var observer = new TransitionDurationObserver();
        tester.PumpWidget(new MaterialApp(routes: createRectTweenHeroRoutes, navigatorObservers: [observer]));
        Assert.Equal(new Offset(50.0, 50.0), tester.GetCenter(Find.ByKey(FirstKey)));

        const double epsilon = 0.001;
        TimeSpan duration = observer.TransitionDuration;
        Curve curve = Curves.FastOutSlowIn;
        var pushCenterTween = new MaterialPointArcTween(begin: new Offset(50.0, 50.0), end: new Offset(400.0, 300.0));

        tester.Tap(Find.Text("two"));
        tester.Pump();
        // begin navigation
        // Verify that the center of the secondKey Hero flies along the
        // pushCenterTween arc for the push /two flight.
        tester.Pump();
        Assert.Equal(new Offset(50.0, 50.0), tester.GetCenter(Find.ByKey(SecondKey)));

        tester.Pump(duration * 0.25);
        Offset actualHeroCenter = tester.GetCenter(Find.ByKey(SecondKey));
        Offset predictedHeroCenter = pushCenterTween.Lerp(curve.Transform(0.25));
        DartMatchers.Near(predictedHeroCenter, actualHeroCenter, epsilon);

        tester.Pump(duration * 0.25);
        actualHeroCenter = tester.GetCenter(Find.ByKey(SecondKey));
        predictedHeroCenter = pushCenterTween.Lerp(curve.Transform(0.5));
        DartMatchers.Near(predictedHeroCenter, actualHeroCenter, epsilon);

        tester.Pump(duration * 0.25);
        actualHeroCenter = tester.GetCenter(Find.ByKey(SecondKey));
        predictedHeroCenter = pushCenterTween.Lerp(curve.Transform(0.75));
        DartMatchers.Near(predictedHeroCenter, actualHeroCenter, epsilon);

        tester.PumpAndSettle();
        Assert.Equal(new Offset(400.0, 300.0), tester.GetCenter(Find.ByKey(SecondKey)));

        // Verify that the center of the firstKey Hero flies along the
        // pushCenterTween arc for the pop /two flight.
        tester.Tap(Find.Text("pop"));
        tester.Pump();
        // begin navigation
        var popCenterTween = new MaterialPointArcTween(begin: new Offset(400.0, 300.0), end: new Offset(50.0, 50.0));
        tester.Pump();
        Assert.Equal(new Offset(400.0, 300.0), tester.GetCenter(Find.ByKey(FirstKey)));

        tester.Pump(duration * 0.25);
        actualHeroCenter = tester.GetCenter(Find.ByKey(FirstKey));
        predictedHeroCenter = popCenterTween.Lerp(curve.Transform(0.25));
        DartMatchers.Near(predictedHeroCenter, actualHeroCenter, epsilon);

        tester.Pump(duration * 0.25);
        actualHeroCenter = tester.GetCenter(Find.ByKey(FirstKey));
        predictedHeroCenter = popCenterTween.Lerp(curve.Transform(0.5));
        DartMatchers.Near(predictedHeroCenter, actualHeroCenter, epsilon);

        tester.Pump(duration * 0.25);
        actualHeroCenter = tester.GetCenter(Find.ByKey(FirstKey));
        predictedHeroCenter = popCenterTween.Lerp(curve.Transform(0.75));
        DartMatchers.Near(predictedHeroCenter, actualHeroCenter, epsilon);

        tester.PumpAndSettle();
        Assert.Equal(new Offset(50.0, 50.0), tester.GetCenter(Find.ByKey(FirstKey)));
    }

    [Fact(DisplayName = "Hero createRectTween for Navigator that is not full screen")]
    public void HeroCreateRectTweenForNavigatorThatIsNotFullScreen()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/25272
        RectTween BuildCreateRectTween(Rect? begin, Rect? end)
        {
            return new RectTween(begin: begin, end: end);
        }

        Dictionary<string, WidgetBuilder> createRectTweenHeroRoutes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new Plumix.Material.Material(child: new Column(
                crossAxisAlignment: CrossAxisAlignment.Start,
                children:
                [
                    new Hero(
                        tag: "a",
                        createRectTween: BuildCreateRectTween,
                        child: new SizedBox(height: 100.0, width: 100.0, key: FirstKey)),
                    new TextButton(child: new Text("two"), onPressed: () => Navigator.PushNamed(context, "/two")),
                ])),
            ["/two"] = (BuildContext context) => new Plumix.Material.Material(child: new Column(
                children:
                [
                    new SizedBox(
                        height: 200.0,
                        child: new TextButton(child: new Text("pop"), onPressed: () => Navigator.Pop(context))),
                    new Hero(
                        tag: "a",
                        createRectTween: BuildCreateRectTween,
                        child: new SizedBox(height: 200.0, width: 100.0, key: SecondKey)),
                ])),
        };

        const double leftPadding = 10.0;

        // MaterialApp and its Navigator are offset from the left
        var observer = new TransitionDurationObserver();
        tester.PumpWidget(new Padding(
            insets: EdgeInsets.Only(left: leftPadding),
            child: new MaterialApp(routes: createRectTweenHeroRoutes, navigatorObservers: [observer])));
        Assert.Equal(new Offset(leftPadding + 50.0, 50.0), tester.GetCenter(Find.ByKey(FirstKey)));

        const double epsilon = 0.001;
        TimeSpan duration = observer.TransitionDuration;
        Curve curve = Curves.FastOutSlowIn;
        var pushRectTween = new RectTween(
            begin: Rect.FromLTWH(leftPadding, 0.0, 100.0, 100.0),
            end: Rect.FromLTWH(350.0 + leftPadding / 2.0, 200.0, 100.0, 200.0));

        tester.Tap(Find.Text("two"));
        tester.Pump();
        // begin navigation
        // Verify that the rect of the secondKey Hero transforms as the
        // pushRectTween rect for the push /two flight.
        tester.Pump();
        Assert.Equal(new Offset(50.0 + leftPadding, 50.0), tester.GetCenter(Find.ByKey(SecondKey)));

        tester.Pump(duration * 0.25);
        Rect actualHeroRect = tester.GetRect(Find.ByKey(SecondKey));
        Rect predictedHeroRect = pushRectTween.Lerp(curve.Transform(0.25))!.Value;
        DartMatchers.Near(predictedHeroRect, actualHeroRect, epsilon);

        tester.Pump(duration * 0.25);
        actualHeroRect = tester.GetRect(Find.ByKey(SecondKey));
        predictedHeroRect = pushRectTween.Lerp(curve.Transform(0.5))!.Value;
        DartMatchers.Near(predictedHeroRect, actualHeroRect, epsilon);

        tester.Pump(duration * 0.25);
        actualHeroRect = tester.GetRect(Find.ByKey(SecondKey));
        predictedHeroRect = pushRectTween.Lerp(curve.Transform(0.75))!.Value;
        DartMatchers.Near(predictedHeroRect, actualHeroRect, epsilon);

        tester.PumpAndSettle();
        Assert.Equal(new Offset(400.0 + leftPadding / 2.0, 300.0), tester.GetCenter(Find.ByKey(SecondKey)));

        // Verify that the rect of the firstKey Hero transforms as the
        // pushRectTween rect for the pop /two flight.
        tester.Tap(Find.Text("pop"));
        tester.Pump();
        // begin navigation
        var popRectTween = new RectTween(
            begin: Rect.FromLTWH(350.0 + leftPadding / 2.0, 200.0, 100.0, 200.0),
            end: Rect.FromLTWH(leftPadding, 0.0, 100.0, 100.0));
        tester.Pump();
        Assert.Equal(new Offset(400.0 + leftPadding / 2.0, 300.0), tester.GetCenter(Find.ByKey(FirstKey)));

        tester.Pump(duration * 0.25);
        actualHeroRect = tester.GetRect(Find.ByKey(FirstKey));
        predictedHeroRect = popRectTween.Lerp(curve.Transform(0.25))!.Value;
        DartMatchers.Near(predictedHeroRect, actualHeroRect, epsilon);

        tester.Pump(duration * 0.25);
        actualHeroRect = tester.GetRect(Find.ByKey(FirstKey));
        predictedHeroRect = popRectTween.Lerp(curve.Transform(0.5))!.Value;
        DartMatchers.Near(predictedHeroRect, actualHeroRect, epsilon);

        tester.Pump(duration * 0.25);
        actualHeroRect = tester.GetRect(Find.ByKey(FirstKey));
        predictedHeroRect = popRectTween.Lerp(curve.Transform(0.75))!.Value;
        DartMatchers.Near(predictedHeroRect, actualHeroRect, epsilon);

        tester.PumpAndSettle();
        Assert.Equal(new Offset(50.0 + leftPadding, 50.0), tester.GetCenter(Find.ByKey(FirstKey)));
    }

    [Fact(DisplayName = "Pop interrupts push, reverses flight")]
    public void PopInterruptsPushReversesFlight()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var observer = new TransitionDurationObserver();
        tester.PumpWidget(new MaterialApp(routes: Routes, navigatorObservers: [observer]));
        tester.Tap(Find.Text("twoInset"));
        tester.Pump();
        // begin navigation from / to /twoInset.
        const double epsilon = 0.001;
        TimeSpan duration = observer.TransitionDuration;

        tester.Pump();
        double x0 = tester.GetTopLeft(Find.ByKey(SecondKey)).Dx;

        // Flight begins with the secondKey Hero widget lined up with the firstKey widget.
        Assert.Equal(4.0, x0);

        tester.Pump(duration * 0.1);
        double x1 = tester.GetTopLeft(Find.ByKey(SecondKey)).Dx;

        tester.Pump(duration * 0.1);
        double x2 = tester.GetTopLeft(Find.ByKey(SecondKey)).Dx;

        tester.Pump(duration * 0.1);
        double x3 = tester.GetTopLeft(Find.ByKey(SecondKey)).Dx;

        tester.Pump(duration * 0.1);
        double x4 = tester.GetTopLeft(Find.ByKey(SecondKey)).Dx;

        // Pop route /twoInset before the push transition from / to /twoInset has finished.
        tester.Tap(Find.Text("pop"));

        // We expect the hero to take the same path as it did flying from /
        // to /twoInset as it does now, flying from '/twoInset' back to /. The most
        // important checks below are the first (x4) and last (x0): the hero should
        // not jump from where it was when the push transition was interrupted by a
        // pop, and it should end up where the push started.
        tester.Pump();
        Assert.Equal(x4, tester.GetTopLeft(Find.ByKey(SecondKey)).Dx, epsilon);

        tester.Pump(duration * 0.1);
        Assert.Equal(x3, tester.GetTopLeft(Find.ByKey(SecondKey)).Dx, epsilon);

        tester.Pump(duration * 0.1);
        Assert.Equal(x2, tester.GetTopLeft(Find.ByKey(SecondKey)).Dx, epsilon);

        tester.Pump(duration * 0.1);
        Assert.Equal(x1, tester.GetTopLeft(Find.ByKey(SecondKey)).Dx, epsilon);

        tester.Pump(duration * 0.1);
        Assert.Equal(x0, tester.GetTopLeft(Find.ByKey(SecondKey)).Dx, epsilon);

        // Below: show that a different pop Hero path is in fact taken after
        // a completed push transition.
        // Complete the pop transition and we're back to showing /.
        tester.PumpAndSettle();
        Assert.Equal(4.0, tester.GetTopLeft(Find.ByKey(FirstKey)).Dx);
        // Card contents are inset by 4.0.
        // Push /twoInset and wait for the transition to finish.
        tester.Tap(Find.Text("twoInset"));
        tester.PumpAndSettle();
        Assert.Equal(54.0, tester.GetTopLeft(Find.ByKey(SecondKey)).Dx);

        // Start the pop transition from /twoInset to /.
        tester.Tap(Find.Text("pop"));
        tester.Pump();

        // Now the firstKey widget is the flying hero widget and it starts
        // out lined up with the secondKey widget.
        tester.Pump();
        Assert.Equal(54.0, tester.GetTopLeft(Find.ByKey(FirstKey)).Dx);

        // x0-x4 are the top left x coordinates for the beginning 40% of
        // the incoming flight. Advance the outgoing flight to the same
        // place.
        tester.Pump(duration * 0.6);

        tester.Pump(duration * 0.1);
        Assert.NotEqual(x4, tester.GetTopLeft(Find.ByKey(FirstKey)).Dx, epsilon);

        tester.Pump(duration * 0.1);
        Assert.NotEqual(x3, tester.GetTopLeft(Find.ByKey(FirstKey)).Dx, epsilon);

        // At this point the flight path arcs do start to get pretty close so
        // there's no point in comparing them.
        tester.Pump(duration * 0.1);

        // After the remaining 40% of the incoming flight is complete, we
        // expect to end up where the outgoing flight started.
        tester.Pump(duration * 0.1);
        Assert.Equal(x0, tester.GetTopLeft(Find.ByKey(FirstKey)).Dx);
    }

    [Fact(DisplayName = "Can override flight shuttle in to hero")]
    public void CanOverrideFlightShuttleInToHero()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new MaterialApp(home: new Plumix.Material.Material(child: new ListView(
            children:
            [
                new Hero(tag: "a", child: new Text("foo")),
                new Builder(builder: context => new TextButton(
                    child: new Text("two"),
                    onPressed: () => Navigator.Push(
                        context,
                        new MaterialPageRoute<object?>(builder: context => new Plumix.Material.Material(child: new Hero(
                            tag: "a",
                            child: new Text("bar"),
                            flightShuttleBuilder: (flightContext, animation, flightDirection, fromHeroContext,
                                toHeroContext) =>
                                new Text(
                                "baz"))))))),
            ]))));

        tester.Tap(Find.Text("two"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(10));

        Finds.Nothing(Find.Text("foo"));
        Finds.Nothing(Find.Text("bar"));
        Finds.OneWidget(Find.Text("baz"));
    }

    [Fact(DisplayName = "Can override flight shuttle in from hero")]
    public void CanOverrideFlightShuttleInFromHero()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new MaterialApp(home: new Plumix.Material.Material(child: new ListView(
            children:
            [
                new Hero(
                    tag: "a",
                    child: new Text("foo"),
                    flightShuttleBuilder: (flightContext, animation, flightDirection, fromHeroContext, toHeroContext) =>
                        new Text(
                        "baz")),
                new Builder(builder: context => new TextButton(
                    child: new Text("two"),
                    onPressed: () => Navigator.Push(
                        context,
                        new MaterialPageRoute<object?>(builder: context => new Plumix.Material.Material(child: new Hero(
                            tag: "a",
                            child: new Text("bar"))))))),
            ]))));

        tester.Tap(Find.Text("two"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(10));

        Finds.Nothing(Find.Text("foo"));
        Finds.Nothing(Find.Text("bar"));
        Finds.OneWidget(Find.Text("baz"));
    }

    [Fact(DisplayName = "toHero's shuttle builder over fromHero's shuttle builder")]
    public void ToHerosShuttleBuilderOverFromHerosShuttleBuilder()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new MaterialApp(home: new Plumix.Material.Material(child: new ListView(
            children:
            [
                new Hero(
                    tag: "a",
                    child: new Text("foo"),
                    flightShuttleBuilder: (flightContext, animation, flightDirection, fromHeroContext, toHeroContext) =>
                        new Text(
                        "fromHero text")),
                new Builder(builder: context => new TextButton(
                    child: new Text("two"),
                    onPressed: () => Navigator.Push(
                        context,
                        new MaterialPageRoute<object?>(builder: context => new Plumix.Material.Material(child: new Hero(
                            tag: "a",
                            child: new Text("bar"),
                            flightShuttleBuilder: (flightContext, animation, flightDirection, fromHeroContext,
                                toHeroContext) =>
                                new Text(
                                "toHero text"))))))),
            ]))));

        tester.Tap(Find.Text("two"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(10));

        Finds.Nothing(Find.Text("foo"));
        Finds.Nothing(Find.Text("bar"));
        Finds.Nothing(Find.Text("fromHero text"));
        Finds.OneWidget(Find.Text("toHero text"));
    }

    [Fact(DisplayName = "Can override flight launch pads")]
    public void CanOverrideFlightLaunchPads()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new MaterialApp(home: new Plumix.Material.Material(child: new ListView(
            children:
            [
                new Hero(
                    tag: "a",
                    child: new Text("Batman"),
                    placeholderBuilder: (context, heroSize, child) => new Text("Venom")),
                new Builder(builder: context => new TextButton(
                    child: new Text("two"),
                    onPressed: () => Navigator.Push(
                        context,
                        new MaterialPageRoute<object?>(builder: context => new Plumix.Material.Material(child: new Hero(
                            tag: "a",
                            child: new Text("Wolverine"),
                            placeholderBuilder: (context, size, child) => new Text("Joker"))))))),
            ]))));

        tester.Tap(Find.Text("two"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(10));

        Finds.Nothing(Find.Text("Batman"));
        // This shows up once but in the Hero because by default, the destination
        // Hero child is the widget in flight.
        Finds.OneWidget(Find.Text("Wolverine"));
        Finds.OneWidget(Find.Text("Venom"));
        Finds.OneWidget(Find.Text("Joker"));
    }

    [Theory(DisplayName = "Heroes do not transition on back gestures by default")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void HeroesDoNotTransitionOnBackGesturesByDefault(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new MaterialApp(routes: Routes));

        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(FirstKey));
        Finds.Nothing(Find.ByKey(SecondKey));

        tester.Tap(Find.Text("two"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(501));

        Finds.Nothing(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(SecondKey));

        TestGesture gesture = tester.StartGesture(new Offset(5.0, 200.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(20.0, 0.0));
        gesture.MoveBy(new Offset(180.0, 0.0));
        gesture.Up();
        tester.Pump();

        tester.Pump();

        // Both Heroes exist and are seated in their normal parents.
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(SecondKey));

        // To make sure the hero had all chances of starting.
        tester.Pump(TimeSpan.FromMilliseconds(100));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(SecondKey));
    }

    [Theory(DisplayName = "Heroes can transition on gesture in one frame")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void HeroesCanTransitionOnGestureInOneFrame(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        TransitionFromUserGestures = true;
        tester.PumpWidget(new MaterialApp(routes: Routes));

        tester.Tap(Find.Text("two"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(501));

        Finds.Nothing(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(SecondKey));

        TestGesture gesture = tester.StartGesture(new Offset(5.0, 200.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(200.0, 0.0));
        tester.Pump();

        // We're going to page 1 so page 1's Hero is lifted into flight.
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsNotInCard(Find.ByKey(FirstKey));
        Finds.Nothing(Find.ByKey(SecondKey));

        // Move further along.
        gesture.MoveBy(new Offset(500.0, 0.0));
        tester.Pump();

        // Same results.
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsNotInCard(Find.ByKey(FirstKey));
        Finds.Nothing(Find.ByKey(SecondKey));

        gesture.Up();
        // Finish transition.
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(500));

        // Hero A is back in the card.
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(FirstKey));
        Finds.Nothing(Find.ByKey(SecondKey));
    }

    [Theory(DisplayName = "Heroes animate should hide destination hero and display original hero in case of dismissed")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void HeroesAnimateShouldHideDestinationHeroAndDisplayOriginalHeroInCaseOfDismissed(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        TransitionFromUserGestures = true;
        tester.PumpWidget(new MaterialApp(routes: Routes));

        tester.Tap(Find.Text("two"));
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(SecondKey));

        TestGesture gesture = tester.StartGesture(new Offset(5.0, 200.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(50.0, 0.0));
        tester.Pump();
        // It will only register the drag if we move a second time.
        gesture.MoveBy(new Offset(50.0, 0.0));
        tester.Pump();

        // We're going to page 1 so page 1's Hero is lifted into flight.
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsNotInCard(Find.ByKey(FirstKey));
        Finds.Nothing(Find.ByKey(SecondKey));

        // Dismisses hero transition.
        gesture.Up();
        tester.Pump();
        tester.PumpAndSettle();

        // We goes back to second page.
        Finds.Nothing(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(SecondKey));
    }

    [Fact(DisplayName = "Handles transitions when a non-default initial route is set")]
    public void HandlesTransitionsWhenANonDefaultInitialRouteIsSet()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new MaterialApp(routes: Routes, initialRoute: "/two"));
        Assert.Null(tester.TakeException());
        Finds.Nothing(Find.Text("two"));
        Finds.OneWidget(Find.Text("three"));
    }

    [Fact(DisplayName = "Can push/pop on outer Navigator if nested Navigator contains Heroes")]
    public void CanPushPopOnOuterNavigatorIfNestedNavigatorContainsHeroes()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/28042.
        const string heroTag = "You are my hero!";
        var rootNavigator = new LabeledGlobalKey<NavigatorState>(null);
        var nestedNavigator = new LabeledGlobalKey<NavigatorState>(null);
        Key nestedRouteHeroBottom = new UniqueKey();
        Key nestedRouteHeroTop = new UniqueKey();

        tester.PumpWidget(new MaterialApp(
            navigatorKey: rootNavigator,
            home: new Navigator(
                key: nestedNavigator,
                onGenerateRoute: settings => new MaterialPageRoute<object?>(builder: context => new Hero(
                    tag: heroTag,
                    child: new Placeholder(key: nestedRouteHeroBottom))))));

        nestedNavigator.CurrentState!.Push(new MaterialPageRoute<object?>(builder: context => new Hero(
            tag: heroTag,
            child: new Placeholder(key: nestedRouteHeroTop))));
        tester.PumpAndSettle();

        // Both heroes are in the tree, one is offstage
        Finds.OneWidget(Find.ByKey(nestedRouteHeroTop));
        Finds.Nothing(Find.ByKey(nestedRouteHeroBottom));
        Finds.OneWidget(Find.ByKey(nestedRouteHeroBottom, skipOffstage: false));

        rootNavigator.CurrentState!.Push(new MaterialPageRoute<object?>(builder: context => new Text("Foo")));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Foo"));
        // Both heroes are still in the tree, both are offstage.
        Finds.Nothing(Find.ByKey(nestedRouteHeroBottom));
        Finds.Nothing(Find.ByKey(nestedRouteHeroTop));
        Finds.OneWidget(Find.ByKey(nestedRouteHeroBottom, skipOffstage: false));
        Finds.OneWidget(Find.ByKey(nestedRouteHeroTop, skipOffstage: false));

        // Doesn't crash.
        Assert.Null(tester.TakeException());

        rootNavigator.CurrentState!.Pop();
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Foo"));
        // Both heroes are in the tree, one is offstage
        Finds.OneWidget(Find.ByKey(nestedRouteHeroTop));
        Finds.Nothing(Find.ByKey(nestedRouteHeroBottom));
        Finds.OneWidget(Find.ByKey(nestedRouteHeroBottom, skipOffstage: false));
    }

    [Fact(DisplayName = "Can hero from route in root Navigator to route in nested Navigator")]
    public void CanHeroFromRouteInRootNavigatorToRouteInNestedNavigator()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        const string heroTag = "foo";
        var rootNavigator = new LabeledGlobalKey<NavigatorState>(null);
        Key smallContainer = new UniqueKey();
        Key largeContainer = new UniqueKey();

        tester.PumpWidget(new MaterialApp(
            navigatorKey: rootNavigator,
            home: new Center(child: new Card(child: new Hero(
                tag: heroTag,
                child: new Container(key: largeContainer, color: Colors.Red, height: 200.0, width: 200.0))))));

        // The initial setup.
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(largeContainer));
        Finds.Nothing(Find.ByKey(smallContainer, skipOffstage: false));

        rootNavigator.CurrentState!.Push(
            new MaterialPageRoute<object?>(builder: context => new Center(child: new Card(child: new Hero(
            tag: heroTag,
            child: new Container(key: smallContainer, color: Colors.Red, height: 100.0, width: 100.0))))));
        tester.Pump();

        // The second route exists offstage.
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsOffstage(Find.ByKey(smallContainer, skipOffstage: false));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(smallContainer, skipOffstage: false));

        tester.Pump();

        // The hero started flying.
        Finds.Nothing(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(smallContainer));
        WidgetsTestUtils.AssertIsNotInCard(Find.ByKey(smallContainer));

        tester.Pump(TimeSpan.FromMilliseconds(100));

        // The hero is in-flight.
        Finds.Nothing(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(smallContainer));
        WidgetsTestUtils.AssertIsNotInCard(Find.ByKey(smallContainer));
        Size size = tester.GetSize(Find.ByKey(smallContainer));
        Assert.True(size.Height > 100);
        Assert.True(size.Width > 100);
        Assert.True(size.Height < 200);
        Assert.True(size.Width < 200);

        tester.PumpAndSettle();

        // The transition has ended.
        Finds.Nothing(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(smallContainer));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(smallContainer));
        Assert.Equal(new Size(100.0, 100.0), tester.GetSize(Find.ByKey(smallContainer)));
    }

    [DebugOnlyFact(DisplayName = "Hero within a Hero, throws")]
    public void HeroWithinAHeroThrows()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new MaterialApp(home: new Plumix.Material.Material(child: new Hero(
            tag: "a",
            child: new Hero(tag: "b", child: new Text("Child of a Hero"))))));

        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }

    [Fact(DisplayName = "Can push/pop on outer Navigator if nested Navigators contains same Heroes")]
    public void CanPushPopOnOuterNavigatorIfNestedNavigatorsContainsSameHeroes()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        const string heroTag = "foo";
        var rootNavigator = new LabeledGlobalKey<NavigatorState>(null);
        Key rootRouteHero = new UniqueKey();
        Key nestedRouteHeroOne = new UniqueKey();
        Key nestedRouteHeroTwo = new UniqueKey();
        List<Key> keys = [nestedRouteHeroOne, nestedRouteHeroTwo];

        tester.PumpWidget(new CupertinoApp(
            navigatorKey: rootNavigator,
            home: new CupertinoTabScaffold(
                tabBar: new CupertinoTabBar(
                    items:
                    [
                        new BottomNavigationBarItem(icon: new Icon(Icons.Home)),
                        new BottomNavigationBarItem(icon: new Icon(Icons.Favorite)),
                    ]),
                tabBuilder: (context, index) => new CupertinoTabView(builder: context => new Hero(
                    tag: heroTag,
                    child: new Placeholder(key: keys[index]))))));

        // Show both tabs to init.
        tester.Tap(Find.ByIcon(Icons.Home));
        tester.Pump();

        tester.Tap(Find.ByIcon(Icons.Favorite));
        tester.Pump();

        // Inner heroes are in the tree, one is offstage.
        Finds.OneWidget(Find.ByKey(nestedRouteHeroTwo));
        Finds.Nothing(Find.ByKey(nestedRouteHeroOne));
        Finds.OneWidget(Find.ByKey(nestedRouteHeroOne, skipOffstage: false));

        // Root hero is not in the tree.
        Finds.Nothing(Find.ByKey(rootRouteHero));

        rootNavigator.CurrentState!.Push(new MaterialPageRoute<object?>(builder: context => new Hero(
            tag: heroTag,
            child: new Placeholder(key: rootRouteHero))));

        tester.PumpAndSettle();

        // Inner heroes are still in the tree, both are offstage.
        Finds.Nothing(Find.ByKey(nestedRouteHeroOne));
        Finds.Nothing(Find.ByKey(nestedRouteHeroTwo));
        Finds.OneWidget(Find.ByKey(nestedRouteHeroOne, skipOffstage: false));
        Finds.OneWidget(Find.ByKey(nestedRouteHeroTwo, skipOffstage: false));

        // Root hero is in the tree.
        Finds.OneWidget(Find.ByKey(rootRouteHero));

        // Doesn't crash.
        Assert.Null(tester.TakeException());

        rootNavigator.CurrentState!.Pop();
        tester.PumpAndSettle();

        // Root hero is not in the tree
        Finds.Nothing(Find.ByKey(rootRouteHero));

        // Both heroes are in the tree, one is offstage
        Finds.OneWidget(Find.ByKey(nestedRouteHeroTwo));
        Finds.Nothing(Find.ByKey(nestedRouteHeroOne));
        Finds.OneWidget(Find.ByKey(nestedRouteHeroOne, skipOffstage: false));
    }

    [DebugOnlyFact(DisplayName = "Hero within a Hero subtree, throws")]
    public void HeroWithinAHeroSubtreeThrows()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new MaterialApp(home: new Plumix.Material.Material(child: new Hero(
            tag: "a",
            child: new Hero(tag: "b", child: new Text("Child of a Hero"))))));

        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "Hero within a Hero subtree with Builder, throws")]
    public void HeroWithinAHeroSubtreeWithBuilderThrows()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new MaterialApp(home: new Plumix.Material.Material(child: new Hero(
            tag: "a",
            child: new Builder(builder: context => new Hero(tag: "b", child: new Text("Child of a Hero")))))));

        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "Hero within a Hero subtree with LayoutBuilder, throws")]
    public void HeroWithinAHeroSubtreeWithLayoutBuilderThrows()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new MaterialApp(home: new Plumix.Material.Material(child: new Hero(
            tag: "a",
            child: new LayoutBuilder(builder: (context, constraints) => new Hero(
                tag: "b",
                child: new Text("Child of a Hero")))))));

        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }

    [Fact(DisplayName = "Heroes fly on pushReplacement")]
    public void HeroesFlyOnPushReplacement()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/28041.
        const string heroTag = "foo";
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        Key smallContainer = new UniqueKey();
        Key largeContainer = new UniqueKey();

        tester.PumpWidget(new MaterialApp(
            navigatorKey: navigator,
            home: new Center(child: new Card(child: new Hero(
                tag: heroTag,
                child: new Container(key: largeContainer, color: Colors.Red, height: 200.0, width: 200.0))))));

        // The initial setup.
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(largeContainer));
        Finds.Nothing(Find.ByKey(smallContainer, skipOffstage: false));

        navigator.CurrentState!.PushReplacement(
            new MaterialPageRoute<object?>(builder: context => new Center(child: new Card(child: new Hero(
            tag: heroTag,
            child: new Container(key: smallContainer, color: Colors.Red, height: 100.0, width: 100.0))))));
        tester.Pump();

        // The second route exists offstage.
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsOffstage(Find.ByKey(smallContainer, skipOffstage: false));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(smallContainer, skipOffstage: false));

        tester.Pump();

        // The hero started flying.
        Finds.Nothing(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(smallContainer));
        WidgetsTestUtils.AssertIsNotInCard(Find.ByKey(smallContainer));

        tester.Pump(TimeSpan.FromMilliseconds(100));

        // The hero is in-flight.
        Finds.Nothing(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(smallContainer));
        WidgetsTestUtils.AssertIsNotInCard(Find.ByKey(smallContainer));
        Size size = tester.GetSize(Find.ByKey(smallContainer));
        Assert.True(size.Height > 100);
        Assert.True(size.Width > 100);
        Assert.True(size.Height < 200);
        Assert.True(size.Width < 200);

        tester.PumpAndSettle();

        // The transition has ended.
        Finds.Nothing(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(smallContainer));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(smallContainer));
        Assert.Equal(new Size(100.0, 100.0), tester.GetSize(Find.ByKey(smallContainer)));
    }

    [Fact(DisplayName = "Can add two page with heroes simultaneously using page API.")]
    public void CanAddTwoPageWithHeroesSimultaneouslyUsingPageAPI()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/115358.
        const string heroTag = "foo";
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        Key smallContainer = new UniqueKey();
        Key largeContainer = new UniqueKey();
        var page1 = new MaterialPage<object?>(child: new Center(child: new Card(child: new Hero(
            tag: heroTag,
            child: new Container(key: largeContainer, color: Colors.Red, height: 200.0, width: 200.0)))));
        var page2 = new MaterialPage<object?>(child: new Center(child: new Card(child: new Hero(
            tag: heroTag,
            child: new Container(color: Colors.Red, height: 1000.0, width: 1000.0)))));
        var page3 = new MaterialPage<object?>(child: new Center(child: new Card(child: new Hero(
            tag: heroTag,
            child: new Container(key: smallContainer, color: Colors.Red, height: 100.0, width: 100.0)))));
        var controller = new HeroController();
        tester.AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(
            navigatorKey: navigator,
            home: new Navigator(observers: [controller], pages: [page1], onPopPage: (_, _) => false)));

        // The initial setup.
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(largeContainer));
        Finds.Nothing(Find.ByKey(smallContainer, skipOffstage: false));

        tester.PumpWidget(new MaterialApp(
            navigatorKey: navigator,
            home: new Navigator(observers: [controller], pages: [page1, page2, page3], onPopPage: (_, _) => false)));

        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsOffstage(Find.ByKey(smallContainer, skipOffstage: false));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(smallContainer, skipOffstage: false));

        tester.Pump();

        // The hero started flying.
        Finds.Nothing(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(smallContainer));
        WidgetsTestUtils.AssertIsNotInCard(Find.ByKey(smallContainer));

        tester.Pump(TimeSpan.FromMilliseconds(100));

        // The hero is in-flight.
        Finds.Nothing(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(smallContainer));
        WidgetsTestUtils.AssertIsNotInCard(Find.ByKey(smallContainer));
        Size size = tester.GetSize(Find.ByKey(smallContainer));
        Assert.True(size.Height > 100);
        Assert.True(size.Width > 100);
        Assert.True(size.Height < 200);
        Assert.True(size.Width < 200);

        tester.PumpAndSettle();

        // The transition has ended.
        Finds.Nothing(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(smallContainer));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(smallContainer));
        Assert.Equal(new Size(100.0, 100.0), tester.GetSize(Find.ByKey(smallContainer)));
    }

    [Fact(DisplayName = "Can still trigger hero even if page underneath changes")]
    public void CanStillTriggerHeroEvenIfPageUnderneathChanges()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/88578.
        const string heroTag = "foo";
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        Key smallContainer = new UniqueKey();
        Key largeContainer = new UniqueKey();
        var unrelatedPage1 = new MaterialPage<object?>(
            key: new UniqueKey(),
            child: new Center(child: new Card(child: new Container(
                color: Colors.Red,
                height: 1000.0,
                width: 1000.0))));
        var unrelatedPage2 = new MaterialPage<object?>(
            key: new UniqueKey(),
            child: new Center(child: new Card(child: new Container(
                color: Colors.Red,
                height: 1000.0,
                width: 1000.0))));
        var page1 = new MaterialPage<object?>(
            key: new UniqueKey(),
            child: new Center(child: new Card(child: new Hero(
                tag: heroTag,
                child: new Container(key: largeContainer, color: Colors.Red, height: 200.0, width: 200.0)))));
        var page2 = new MaterialPage<object?>(
            key: new UniqueKey(),
            child: new Center(child: new Card(child: new Hero(
                tag: heroTag,
                child: new Container(key: smallContainer, color: Colors.Red, height: 100.0, width: 100.0)))));
        var controller = new HeroController();
        tester.AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(
            navigatorKey: navigator,
            home: new Navigator(observers: [controller], pages: [unrelatedPage1, page1], onPopPage: (_, _) => false)));

        // The initial setup.
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(largeContainer));
        Finds.Nothing(Find.ByKey(smallContainer, skipOffstage: false));

        tester.PumpWidget(new MaterialApp(
            navigatorKey: navigator,
            home: new Navigator(observers: [controller], pages: [unrelatedPage2, page2], onPopPage: (_, _) => false)));

        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsOffstage(Find.ByKey(smallContainer, skipOffstage: false));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(smallContainer, skipOffstage: false));

        tester.Pump();

        // The hero started flying.
        Finds.Nothing(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(smallContainer));
        WidgetsTestUtils.AssertIsNotInCard(Find.ByKey(smallContainer));

        tester.Pump(TimeSpan.FromMilliseconds(100));

        // The hero is in-flight.
        Finds.Nothing(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(smallContainer));
        WidgetsTestUtils.AssertIsNotInCard(Find.ByKey(smallContainer));
        Size size = tester.GetSize(Find.ByKey(smallContainer));
        Assert.True(size.Height > 100);
        Assert.True(size.Width > 100);
        Assert.True(size.Height < 200);
        Assert.True(size.Width < 200);

        tester.PumpAndSettle();

        // The transition has ended.
        Finds.Nothing(Find.ByKey(largeContainer));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(smallContainer));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(smallContainer));
        Assert.Equal(new Size(100.0, 100.0), tester.GetSize(Find.ByKey(smallContainer)));
    }

    [Fact(DisplayName = "On an iOS back swipe and snap, only a single flight should take place")]
    public void OnAnIOSBackSwipeAndSnapOnlyASingleFlightShouldTakePlace()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        int shuttlesBuilt = 0;
        Widget ShuttleBuilder(
            BuildContext flightContext,
            Animation<double> animation,
            HeroFlightDirection flightDirection,
            BuildContext fromHeroContext,
            BuildContext toHeroContext)
        {
            shuttlesBuilt += 1;
            return new Text("I'm flying in a jetplane");
        }

        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new CupertinoApp(
            navigatorKey: navigatorKey,
            home: new Hero(
                tag: navigatorKey,
                flightShuttleBuilder: ShuttleBuilder,
                transitionOnUserGestures: true,
                child: new Text("1"))));

        var route2 = new CupertinoPageRoute<object?>(builder: context => new CupertinoPageScaffold(child: new Hero(
            tag: navigatorKey,
            transitionOnUserGestures: true,
            child: new Text("2"))));

        navigatorKey.CurrentState!.Push(route2);
        tester.PumpAndSettle();

        Assert.Equal(1, shuttlesBuilt);

        TestGesture gesture = tester.StartGesture(new Offset(5.0, 200.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(500.0, 0.0));
        tester.Pump();
        // Starting the back swipe creates a new hero shuttle.
        Assert.Equal(2, shuttlesBuilt);

        gesture.Up();
        tester.Pump();
        // After the lift, no additional shuttles should be created since it's the
        // same hero flight.
        Assert.Equal(2, shuttlesBuilt);

        // Did go far enough to snap out of this route.
        tester.Pump(TimeSpan.FromMilliseconds(301));
        Finds.Nothing(Find.Text("2"));
        // Still one shuttle.
        Assert.Equal(2, shuttlesBuilt);
    }

    [Fact(DisplayName =
        "From hero's state should be preserved, heroes work well with child widgets that has global keys")]
    public void FromHerosStateShouldBePreservedHeroesWorkWellWithChildWidgetsThatHasGlobalKeys()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        var key1 = new LabeledGlobalKey<SimpleState>(null);
        var key2 = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new CupertinoApp(
            navigatorKey: navigatorKey,
            home: new Row(
                crossAxisAlignment: CrossAxisAlignment.Start,
                children:
                [
                    new Hero(tag: "hero", transitionOnUserGestures: true, child: new SimpleStatefulWidget(key: key1)),
                    new SizedBox(width: 10.0, height: 10.0, child: new Text("1")),
                ])));

        var route2 = new CupertinoPageRoute<object?>(builder: context => new CupertinoPageScaffold(child: new Hero(
            tag: "hero",
            transitionOnUserGestures: true,
            child: new SimpleStatefulWidget(key: key2))));

        SimpleState state1 = key1.CurrentState!;
        state1.State = 1;

        navigatorKey.CurrentState!.Push(route2);
        tester.Pump();

        Assert.True(state1.Mounted);

        tester.PumpAndSettle();
        Assert.Equal(1, state1.State);
        // The element should be mounted and unique.
        Assert.True(state1.Mounted);

        navigatorKey.CurrentState!.Pop();
        tester.PumpAndSettle();

        // State is preserved.
        Assert.Equal(1, state1.State);
        // The element should be mounted and unique.
        Assert.True(state1.Mounted);
    }

    [Fact(DisplayName = "Hero works with images that don't have both width and height specified")]
    public void HeroWorksWithImagesThatDontHaveBothWidthAndHeightSpecified()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        var imageKey1 = new ValueKey<string>("image1");
        var imageKey2 = new ValueKey<string>("image2");
        var imageProvider = new CompletableImageProvider(_testImage);

        tester.PumpWidget(new CupertinoApp(
            navigatorKey: navigatorKey,
            home: new Row(
                crossAxisAlignment: CrossAxisAlignment.Start,
                children:
                [
                    new Hero(
                        tag: "hero",
                        transitionOnUserGestures: true,
                        child: new SizedBox(width: 100.0, child: new Image(image: imageProvider, key: imageKey1))),
                    new SizedBox(width: 10.0, height: 10.0, child: new Text("1")),
                ])));

        var route2 = new CupertinoPageRoute<object?>(builder: context => new CupertinoPageScaffold(child: new Hero(
            tag: "hero",
            transitionOnUserGestures: true,
            child: new Image(image: imageProvider, key: imageKey2))));

        // Load image before measuring the `Rect` of the `RenderImage`.
        imageProvider.Complete();
        tester.Pump();
        RenderImage renderImage = tester.RenderObject<RenderImage>(Find.Descendant(
            of: Find.ByKey(imageKey1),
            matching: Find.ByType<RawImage>()));

        // Before push image1 should be laid out correctly.
        Assert.Equal(new Size(100.0, 100.0), renderImage.Size);

        navigatorKey.CurrentState!.Push(route2);
        tester.Pump();

        TestGesture gesture = tester.StartGesture(new Offset(0.01, 300.0), kind: PointerDeviceKind.Touch);
        tester.Pump();

        // Move (almost) across the screen, to make the animation as close to finish
        // as possible.
        gesture.MoveTo(new Offset(800.0, 200.0));
        tester.Pump();

        // image1 should snap to the top left corner of the Row widget.
        DartMatchers.Near(
            tester.GetTopLeft(Find.WidgetWithText(typeof(Row), "1")) & new Size(100.0, 100.0),
            tester.GetRect(Find.ByKey(imageKey1, skipOffstage: false)),
            0.01);

        // Text should respect the correct final size of image1.
        Assert.Equal(
            tester.GetTopLeft(Find.Text("1")).Dx,
            tester.GetTopRight(Find.ByKey(imageKey1, skipOffstage: false)).Dx,
            0.01);
    }

    [Theory(DisplayName = "Remove user gesture driven flights when the gesture is invalid")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void RemoveUserGestureDrivenFlightsWhenTheGestureIsInvalid(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        TransitionFromUserGestures = true;
        tester.PumpWidget(new MaterialApp(routes: Routes));

        tester.Tap(Find.Text("simple"));
        tester.Pump();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByKey(SimpleKey));

        // Tap once to trigger a flight.
        tester.TapAt(new Offset(10.0, 200.0));
        tester.PumpAndSettle();

        // Wait till the previous gesture is accepted.
        tester.Pump(TimeSpan.FromMilliseconds(500));

        // Tap again to trigger another flight, see if it throws.
        tester.TapAt(new Offset(10.0, 200.0));
        tester.PumpAndSettle();

        // The simple route should still be on top.
        Finds.OneWidget(Find.ByKey(SimpleKey));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Check if previous page is laid out on backswipe gesture before flight")]
    public void CheckIfPreviousPageIsLaidOutOnBackswipeGestureBeforeFlight()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var appKey = new LabeledGlobalKey<DeepLinkAppState>(null);
        tester.PumpWidget(new DeepLinkApp(key: appKey));

        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Home Screen"));
        Finds.Nothing(Find.Text("Last Screen"));

        appKey.CurrentState?.GoToDeepScreen();

        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Home Screen"));
        Finds.OneWidget(Find.Text("Last Screen"));

        TestGesture gesture = tester.StartGesture(new Offset(0.01, 300.0), kind: PointerDeviceKind.Touch);

        gesture.MoveTo(new Offset(10.0, 300.0));
        tester.Pump();
        // Should not throw an assert here for size and finite space.
        gesture.MoveTo(new Offset(500.0, 300.0));
        tester.Pump();

        gesture.Up();
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Home Screen"));
        Finds.OneWidget(Find.Text("Middle Screen"));
        Finds.Nothing(Find.Text("Last Screen"));
    }

    [Fact(DisplayName = "In a pop transition, when fromHero is null, the to hero should eventually become visible")]
    public void InAPopTransitionWhenFromHeroIsNullTheToHeroShouldEventuallyBecomeVisible()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        StateSetter setState = null!;
        bool shouldDisplayHero = true;
        tester.PumpWidget(new CupertinoApp(
            navigatorKey: navigatorKey,
            home: new Hero(tag: navigatorKey, child: new Placeholder())));

        var route2 = new CupertinoPageRoute<object?>(
            builder: context => new CupertinoPageScaffold(child: new StatefulBuilder(builder: (context, setter) =>
        {
            setState = setter;
            return shouldDisplayHero ? new Hero(tag: navigatorKey, child: new Text("text")) : new SizedBox();
        })));

        navigatorKey.CurrentState!.Push(route2);
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("text"));
        Finds.Nothing(Find.ByType<Placeholder>());

        setState(() => shouldDisplayHero = false);
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("text"));

        navigatorKey.CurrentState!.Pop();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<Placeholder>());
    }

    [Fact(DisplayName = "Default popped hero uses fastOutSlowIn curve")]
    public void DefaultPoppedHeroUsesFastOutSlowInCurve()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Key container1 = new UniqueKey();
        Key container2 = new UniqueKey();
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        var observer = new TransitionDurationObserver();

        Animatable<Size?> tween =
            new SizeTween(begin: new Size(200.0, 200.0), end: new Size(100.0, 100.0)).Chain(new CurveTween(
            curve: Curves.FastOutSlowIn));

        tester.PumpWidget(new MaterialApp(
            navigatorKey: navigator,
            navigatorObservers: [observer],
            home: new Scaffold(body: new Center(child: new Hero(
                tag: "test",
                createRectTween: (begin, end) => new RectTween(begin: begin, end: end),
                child: new SizedBox(key: container1, height: 100.0, width: 100.0))))));
        Size originalSize = tester.GetSize(Find.ByKey(container1));
        Assert.Equal(new Size(100.0, 100.0), originalSize);

        navigator.CurrentState!.Push(
            new MaterialPageRoute<object?>(builder: context => new Scaffold(body: new Center(child: new Hero(
            tag: "test",
            createRectTween: (begin, end) => new RectTween(begin: begin, end: end),
            child: new SizedBox(key: container2, height: 200.0, width: 200.0))))));
        tester.PumpAndSettle();
        Size newSize = tester.GetSize(Find.ByKey(container2));
        Assert.Equal(new Size(200.0, 200.0), newSize);

        navigator.CurrentState!.Pop();
        tester.Pump();

        // Jump 25% into the transition.
        tester.Pump(observer.TransitionDuration / 4);
        Size heroSize = tester.GetSize(Find.ByKey(container1));
        Assert.Equal(tween.Transform(0.25), heroSize);

        // Jump to 50% into the transition.
        tester.Pump(observer.TransitionDuration / 4);
        heroSize = tester.GetSize(Find.ByKey(container1));
        Assert.Equal(tween.Transform(0.50), heroSize);

        // Jump to 75% into the transition.
        tester.Pump(observer.TransitionDuration / 4);
        heroSize = tester.GetSize(Find.ByKey(container1));
        Assert.Equal(tween.Transform(0.75), heroSize);

        // Jump to 100% into the transition.
        tester.Pump(observer.TransitionDuration / 4);
        heroSize = tester.GetSize(Find.ByKey(container1));
        Assert.Equal(tween.Transform(1.0), heroSize);
    }

    [Theory(DisplayName = "popped hero curve is customizable with reverseCurve=X")]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void PoppedHeroCurveIsCustomizableWithReverseCurveX(int index)
    {
        Curve reverseCurve = new Curve[]
        {
            Curves.Linear,
            Curves.Ease,
            Curves.LinearToEaseOut,
            Curves.EaseInOutCubicEmphasized,
            Curves.FastOutSlowIn,
        }[index];
        using var tester = new FrameworkDartTester();
        SetUp();
        VerifyPoppedHeroCurve(tester: tester, curve: Curves.Linear, reverseCurve: reverseCurve);
    }

    [Theory(DisplayName = "popped hero uses flipped curve=X when reverseCurve is not specified")]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void PoppedHeroUsesFlippedCurveXWhenReverseCurveIsNotSpecified(int index)
    {
        Curve curve = new Curve[]
        {
            Curves.Linear,
            Curves.Ease,
            Curves.LinearToEaseOut,
            Curves.EaseInOutCubicEmphasized,
            Curves.FastOutSlowIn,
        }[index];
        using var tester = new FrameworkDartTester();
        SetUp();
        VerifyPoppedHeroCurve(tester: tester, curve: curve, reverseCurve: null);
    }

    [Fact(DisplayName = "Heroes in enabled HeroMode do transition")]
    public void HeroesInEnabledHeroModeDoTransition()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new MaterialApp(home: new Plumix.Material.Material(child: new Column(
            children:
            [
                new HeroMode(child: new Card(child: new Hero(
                    tag: "a",
                    child: new SizedBox(height: 100.0, width: 100.0, key: FirstKey)))),
                new Builder(builder: context => new TextButton(
                    child: new Text("push"),
                    onPressed: () => Navigator.Push(
                        context,
                        new PageRouteBuilder(pageBuilder: (context, _, _) => new Card(child: new Hero(
                            tag: "a",
                            child: new SizedBox(height: 150.0, width: 150.0, key: SecondKey))))))),
            ]))));

        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(FirstKey));
        Finds.Nothing(Find.ByKey(SecondKey));

        tester.Tap(Find.Text("push"));
        tester.Pump();

        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsOffstage(Find.ByKey(SecondKey, skipOffstage: false));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(SecondKey, skipOffstage: false));

        tester.Pump();

        Finds.Nothing(Find.ByKey(FirstKey));
        Finds.OneWidget(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsNotInCard(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(SecondKey));

        tester.Pump(TimeSpan.FromSeconds(1));

        Finds.Nothing(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(SecondKey));
    }

    [Fact(DisplayName = "Heroes in disabled HeroMode do not transition")]
    public void HeroesInDisabledHeroModeDoNotTransition()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new MaterialApp(home: new Plumix.Material.Material(child: new Column(
            children:
            [
                new HeroMode(
                    enabled: false,
                    child: new Card(child: new Hero(
                        tag: "a",
                        child: new SizedBox(height: 100.0, width: 100.0, key: FirstKey)))),
                new Builder(builder: context => new TextButton(
                    child: new Text("push"),
                    onPressed: () => Navigator.Push(
                        context,
                        new PageRouteBuilder(pageBuilder: (context, _, _) => new Card(child: new Hero(
                            tag: "a",
                            child: new SizedBox(height: 150.0, width: 150.0, key: SecondKey))))))),
            ]))));

        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(FirstKey));
        Finds.Nothing(Find.ByKey(SecondKey));

        tester.Tap(Find.Text("push"));
        tester.Pump();

        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(FirstKey));
        WidgetsTestUtils.AssertIsOffstage(Find.ByKey(SecondKey, skipOffstage: false));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(SecondKey, skipOffstage: false));

        tester.Pump();

        // When HeroMode is disabled, heroes will not move.
        // So the original page contains the hero.
        Finds.OneWidget(Find.ByKey(FirstKey));

        // The hero should be in the new page, onstage, soon.
        Finds.OneWidget(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(SecondKey));

        tester.Pump(TimeSpan.FromSeconds(1));

        Finds.Nothing(Find.ByKey(FirstKey));

        Finds.OneWidget(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsInCard(Find.ByKey(SecondKey));
        WidgetsTestUtils.AssertIsOnstage(Find.ByKey(SecondKey));
    }

    [Fact(DisplayName = "kept alive Hero does not throw when the transition begins")]
    public void KeptAliveHeroDoesNotThrowWhenTheTransitionBegins()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);

        tester.PumpWidget(new MaterialApp(
            navigatorKey: navigatorKey,
            home: new Scaffold(body: new ListView(
                addAutomaticKeepAlives: false,
                addRepaintBoundaries: false,
                addSemanticIndexes: false,
                children:
                [
                    new KeepAlive(keepAlive: true, child: new Hero(tag: "a", child: new Placeholder())),
                    new Container(height: 1000.0),
                ]))));

        // Scroll to make the Hero invisible.
        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, -1000.0));
        tester.Pump();

        Finds.Nothing(Find.ByType<TextField>());

        navigatorKey.CurrentState?.Push(
            new MaterialPageRoute<object?>(builder: context => new Scaffold(body: new Center(child: new Hero(
            tag: "a",
            child: new Placeholder())))));
        tester.PumpAndSettle();

        Assert.Null(tester.TakeException());
        // The Hero on the new route should be visible .
        Finds.OneWidget(Find.ByType<Placeholder>());
    }

    [Fact(DisplayName = "toHero becomes unpaintable after the transition begins")]
    public void ToHeroBecomesUnpaintableAfterTheTransitionBegins()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        var controller = new ScrollController();
        tester.AddTearDown(() => controller.Dispose());

        RenderAnimatedOpacity? FindRenderAnimatedOpacity()
        {
            RenderObject? parent = tester.RenderObject<RenderObject>(Find.ByType<Placeholder>());
            while (parent is RenderObject && parent is not RenderAnimatedOpacity)
            {
                parent = parent.Parent;
            }
            return parent as RenderAnimatedOpacity;
        }

        tester.PumpWidget(new MaterialApp(
            navigatorKey: navigatorKey,
            home: new Scaffold(body: new ListView(
                controller: controller,
                addAutomaticKeepAlives: false,
                addRepaintBoundaries: false,
                addSemanticIndexes: false,
                children:
                [
                    new KeepAlive(keepAlive: true, child: new Hero(tag: "a", child: new Placeholder())),
                    new Container(height: 1000.0),
                ]))));

        navigatorKey.CurrentState?.Push(
            new MaterialPageRoute<object?>(builder: context => new Scaffold(body: new Center(child: new Hero(
            tag: "a",
            child: new Placeholder())))));
        tester.Pump();
        tester.PumpAndSettle();

        // Pop the new route, and before the animation finishes we scroll the toHero
        // to make it unpaintable.
        navigatorKey.CurrentState?.Pop();
        tester.Pump();
        controller.JumpTo(1000.0);
        // Starts Hero animation and scroll animation almost simultaneously.
        // Scroll to make the Hero invisible.
        tester.Pump();
        Assert.True(FindRenderAnimatedOpacity()?.Opacity.Value is null or 1.0);

        // In this frame the Hero animation finds out the toHero is not paintable,
        // and starts fading.
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(100));

        Assert.True(FindRenderAnimatedOpacity()?.Opacity.Value < 1.0);

        tester.PumpAndSettle();
        // The Hero on the new route should be invisible.
        Finds.Nothing(Find.ByType<Placeholder>());
    }

    [Fact(DisplayName = "diverting to a keepalive but unpaintable hero")]
    public void DivertingToAKeepaliveButUnpaintableHero()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);

        tester.PumpWidget(new CupertinoApp(
            navigatorKey: navigatorKey,
            home: new CupertinoPageScaffold(child: new ListView(
                addAutomaticKeepAlives: false,
                addRepaintBoundaries: false,
                addSemanticIndexes: false,
                children:
                [
                    new KeepAlive(keepAlive: true, child: new Hero(tag: "a", child: new Placeholder())),
                    new Container(height: 1000.0),
                ]))));

        // Scroll to make the Hero invisible.
        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, -1000.0));
        tester.Pump();

        Finds.Nothing(Find.ByType<Placeholder>());
        Finds.OneWidget(Find.ByType<Placeholder>(skipOffstage: false));

        navigatorKey.CurrentState?.Push(
            new MaterialPageRoute<object?>(builder: context => new Scaffold(body: new Center(child: new Hero(
            tag: "a",
            child: new Placeholder())))));
        tester.PumpAndSettle();

        // Yet another route that contains Hero 'a'.
        navigatorKey.CurrentState?.Push(
            new MaterialPageRoute<object?>(builder: context => new Scaffold(body: new Center(child: new Hero(
            tag: "a",
            child: new Placeholder())))));
        tester.PumpAndSettle();

        // Pop both routes.
        navigatorKey.CurrentState?.Pop();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(10));

        navigatorKey.CurrentState?.Pop();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.OneWidget(Find.ByType<Placeholder>());

        tester.PumpAndSettle();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "smooth transition between different incoming data")]
    public void SmoothTransitionBetweenDifferentIncomingData()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(() => tester.View.Reset());

        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        var imageKey1 = new ValueKey<string>("image1");
        var imageKey2 = new ValueKey<string>("image2");
        var imageProvider = new CompletableImageProvider(_testImage);

        tester.View.Padding = FakeViewPadding.Create(top: 50.0);

        var observer = new TransitionDurationObserver();
        tester.PumpWidget(new MaterialApp(
            navigatorKey: navigatorKey,
            navigatorObservers: [observer],
            home: new Scaffold(
                appBar: new AppBar(title: new Text("test")),
                body: new Hero(
                    tag: "imageHero",
                    child: GridView.Count(
                        crossAxisCount: 3,
                        shrinkWrap: true,
                        children: [new Image(image: imageProvider, key: imageKey1)])))));

        var route2 = new MaterialPageRoute<object?>(builder: context => new Scaffold(body: new Hero(
            tag: "imageHero",
            child: GridView.Count(
                crossAxisCount: 3,
                shrinkWrap: true,
                children: [new Image(image: imageProvider, key: imageKey2)]))));

        // Load images.
        imageProvider.Complete();
        tester.Pump();

        double forwardRest = tester.GetTopLeft(Find.ByType<Image>()).Dy;
        navigatorKey.CurrentState!.Push(route2);
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(1));
        Assert.Equal(forwardRest, tester.GetTopLeft(Find.ByType<Image>()).Dy, 0.1);
        tester.PumpAndSettle();

        navigatorKey.CurrentState!.Pop(route2);
        tester.Pump();
        tester.Pump(observer.TransitionDuration);
        Assert.Equal(forwardRest, tester.GetTopLeft(Find.ByType<Image>()).Dy, 0.1);
        tester.PumpAndSettle();
        Assert.Equal(forwardRest, tester.GetTopLeft(Find.ByType<Image>()).Dy, 0.1);
    }

    [Fact(DisplayName = "Hero does not crash at zero area")]
    public void HeroDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new Hero(tag: "imageHero", child: new Text("X"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<Hero>()));
    }

    private static RasterImage CreateTestImage()
    {
        var paint = new Paint();
        paint.Style = PaintingStyle.Stroke;
        paint.StrokeWidth = 1.0;
        var recorder = new PictureRecorder();
        var pictureCanvas = new Canvas(recorder);
        pictureCanvas.DrawCircle(Offset.Zero, 20.0, paint);
        Picture picture = recorder.EndRecording();
        return picture.ToImage(300, 300).Await();
    }

    private static void VerifyPoppedHeroCurve(FrameworkDartTester tester, Curve curve, Curve? reverseCurve)
    {
        Key container1 = new UniqueKey();
        Key container2 = new UniqueKey();
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        var observer = new TransitionDurationObserver();

        tester.PumpWidget(new MaterialApp(
            navigatorKey: navigator,
            navigatorObservers: [observer],
            home: new Scaffold(body: new Center(child: new Hero(
                tag: "test",
                createRectTween: (begin, end) => new RectTween(begin: begin, end: end),
                curve: curve,
                reverseCurve: reverseCurve?.Flipped,
                child: new SizedBox(key: container1, height: 100.0, width: 100.0))))));
        Size originalSize = tester.GetSize(Find.ByKey(container1));
        Assert.Equal(new Size(100.0, 100.0), originalSize);

        navigator.CurrentState!.Push(
            new MaterialPageRoute<object?>(builder: context => new Scaffold(body: new Center(child: new Hero(
            tag: "test",
            createRectTween: (begin, end) => new RectTween(begin: begin, end: end),
            curve: curve,
            reverseCurve: reverseCurve?.Flipped,
            child: new SizedBox(key: container2, height: 200.0, width: 200.0))))));
        tester.PumpAndSettle();
        Size newSize = tester.GetSize(Find.ByKey(container2));
        Assert.Equal(new Size(200.0, 200.0), newSize);

        navigator.CurrentState!.Pop();
        tester.Pump();

        TimeSpan duration = observer.TransitionDuration;
        Curve expectedCurve = reverseCurve ?? curve;
        string expectedCurveName = expectedCurve.ToString()!;
        const double epsilon = 0.001;
        Animatable<Size?> tween = new SizeTween(begin: newSize, end: originalSize).Chain(new CurveTween(
            curve: expectedCurve));

        // Jump 25% into the transition.
        tester.Pump(duration / 4);
        Size heroSize = tester.GetSize(Find.ByKey(container1));
        Size expectedSize = tween.Transform(0.25)!.Value;
        DartMatchers.Near(expectedSize, heroSize, epsilon);

        // Jump to 50% into the transition.
        tester.Pump(duration / 4);
        heroSize = tester.GetSize(Find.ByKey(container1));
        expectedSize = tween.Transform(0.50)!.Value;
        DartMatchers.Near(expectedSize, heroSize, epsilon);

        // Jump to 75% into the transition.
        tester.Pump(duration / 4);
        heroSize = tester.GetSize(Find.ByKey(container1));
        expectedSize = tween.Transform(0.75)!.Value;
        DartMatchers.Near(expectedSize, heroSize, epsilon);

        // Jump to 100% into the transition.
        tester.Pump(duration / 4);
        heroSize = tester.GetSize(Find.ByKey(container1));
        expectedSize = tween.Transform(1.0)!.Value;
        DartMatchers.Near(expectedSize, heroSize, epsilon);
    }

    private sealed class ThreeRoute : MaterialPageRoute<object?>
    {
        public ThreeRoute() : base(builder: context => new Plumix.Material.Material(key: RouteThreeKey,
            child: new ListView(children: [new SizedBox(height: 200.0, width: 200.0),
                new Card(child: new Hero(tag: "a", child: new SizedBox(height: 200.0, width: 200.0, key: ThirdKey))),
                    new SizedBox(height: 200.0, width: 200.0)])))
        {
        }
    }

    private sealed class MutatingRoute : MaterialPageRoute<object?>
    {
        public MutatingRoute() : base(builder: context => new Hero(tag: "a", key: new UniqueKey(),
            child: new Text("MutatingRoute")))
        {
        }

        public void MarkNeedsBuild()
        {
            SetState(() => { });
        }
    }

    private sealed class SimpleStatefulWidget : StatefulWidget
    {
        public SimpleStatefulWidget(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new SimpleState();
    }

    private sealed class SimpleState : State<SimpleStatefulWidget>
    {
        public int State { get; set; } = 0;

        public override Widget Build(BuildContext context) => new Text(State.ToString()!);
    }

    private sealed class MyStatefulWidget : StatefulWidget
    {
        public string Value { get; }

        public MyStatefulWidget(Key? key = null, string value = "123") : base(key: key)
        {
            Value = value;
        }

        public override State CreateState() => new MyStatefulWidgetState();
    }

    private sealed class MyStatefulWidgetState : State<MyStatefulWidget>
    {
        public override Widget Build(BuildContext context) => new Text(Widget.Value);
    }

    private sealed class DeepLinkApp : StatefulWidget
    {
        public static CupertinoPage<object?> HomeScreen = new CupertinoPage<object?>(
            name: "/",
            child: new CupertinoPageScaffold(
                navigationBar: new CupertinoNavigationBar(middle: new Text("First")),
                child: new Center(child: new Text("Home Screen"))));

        public static CupertinoPage<object?> MiddleScreen = new CupertinoPage<object?>(
            name: "/middle",
            child: new CupertinoPageScaffold(
                navigationBar: new CupertinoNavigationBar(middle: new Text("Second")),
                child: new Center(child: new Text("Middle Screen"))));

        public static CupertinoPage<object?> LastScreen = new CupertinoPage<object?>(
            name: "/middle/last",
            child: new CupertinoPageScaffold(
                navigationBar: new CupertinoNavigationBar(middle: new Text("Third")),
                child: new Center(child: new Text("Last Screen"))));

        public DeepLinkApp(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new DeepLinkAppState();
    }

    private sealed class DeepLinkAppState : State<DeepLinkApp>
    {
        private List<Page> _pages = null!;

        public override void InitState()
        {
            base.InitState();
            _pages = [DeepLinkApp.HomeScreen];
        }

        public void GoToDeepScreen()
        {
            SetState(() => _pages = [DeepLinkApp.HomeScreen, DeepLinkApp.MiddleScreen, DeepLinkApp.LastScreen]);
        }

        public override Widget Build(BuildContext context)
        {
            return new CupertinoApp(builder: (context, child) => new Navigator(
                pages: _pages,
                onDidRemovePage: page => SetState(() =>
                {
                    if (_pages.Count > 1)
                    {
                        _pages = DartMatchers.Also(
                            _pages.ToList(),
                            it =>
                            {
                                it.RemoveLast();
                            });
                    }
                })));
        }
    }

    private sealed class TestDependencies : StatelessWidget
    {
        public Widget Child { get; }

        public TestDependencies(Widget child, Key? key = null) : base(key: key)
        {
            Child = child;
        }

        public override Widget Build(BuildContext context)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(data: MediaQueryData.FromView(View.Of(context)), child: Child));
        }
    }

    /// <summary>image_test_utils.dart's <c>TestImageProvider</c>.</summary>
    private sealed class CompletableImageProvider(RasterImage testImage) : ImageProvider<CompletableImageProvider>
    {
        private readonly TaskCompletionSource<ImageInfo> _completer = new();

        public override ValueTask<CompletableImageProvider> ObtainKey(ImageConfiguration configuration) =>
            ValueTask.FromResult(this);

        protected override ImageStreamCompleter LoadImage(CompletableImageProvider key, ImageDecoderCallback decode) =>
            new OneFrameImageStreamCompleter(_completer.Task);

        public ImageInfo Complete()
        {
            var imageInfo = new ImageInfo(image: testImage);
            _completer.SetResult(imageInfo);
            return imageInfo;
        }
    }
}
