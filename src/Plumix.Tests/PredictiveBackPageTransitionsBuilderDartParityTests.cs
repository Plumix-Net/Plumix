using Plumix.Foundation;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.PageTransitionTestHelpers;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/predictive_back_page_transitions_builder_test.dart (material_ui 1.11.1).
// Upstream runs every platform but returns before the first gesture on all of them except Android.

[Collection(SchedulerTestCollection.Name)]
public sealed class PredictiveBackPageTransitionsBuilderDartParityTests
{
    private static PageTransitionsBuilder CreateBuilder(bool fullscreen, Color? fallbackColor = null) => fullscreen
        ? new PredictiveBackFullscreenPageTransitionsBuilder(fallbackColor)
        : new PredictiveBackPageTransitionsBuilder(fallbackColor);

    private static void ExpectTransitions(bool fullscreen, int predictive, int fallback)
    {
        Finds.NWidgets(
            fullscreen
                ? Transition<PredictiveBackFullscreenPageTransition>()
                : Transition<PredictiveBackSharedElementPageTransition>(),
            predictive);
        Finds.NWidgets(
            fullscreen ? Transition<ZoomPageTransition>() : Transition<FadeForwardsPageTransition>(),
            fallback);
    }

    private static void PushPageB(FrameworkDartTester tester, bool fullscreen, Widget app)
    {
        tester.PumpWidget(app);
        Finds.OneWidget(Find.Text("push"));
        Finds.Nothing(Find.Text("page b"));
        ExpectTransitions(fullscreen, 0, 1);

        tester.Tap(Find.Text("push"));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("push"));
        Finds.OneWidget(Find.Text("page b"));
        ExpectTransitions(fullscreen, 0, 1);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    public void SupportsPredictiveBackOnAndroid(bool fullscreen, bool commit)
    {
        // Upstream: 'supports predictive back on Android' and 'supports canceling a predictive back gesture'.
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();
        PushPageB(tester, fullscreen, new MaterialApp(
            theme: ThemeWith(CreateBuilder(fullscreen)),
            routes: PushRoutes()));

        StartBackGesture();
        tester.Pump();
        ExpectTransitions(fullscreen, 1, 0);
        double start = tester.GetTopLeft(Find.Text("page b")).Dx;
        Assert.Equal(0.0, start);

        UpdateBackGesture();
        tester.PumpAndSettle();
        ExpectTransitions(fullscreen, 2, 0);
        Assert.True(tester.GetTopLeft(Find.Text("page b")).Dx > start);

        if (commit)
        {
            CommitBackGesture();
        }
        else
        {
            CancelBackGesture();
        }

        tester.PumpAndSettle();
        ExpectTransitions(fullscreen, 0, 1);
        Finds.NWidgets(Find.Text("push"), commit ? 1 : 0);
        Finds.NWidgets(Find.Text("page b"), commit ? 0 : 1);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OnlyOneObserverGetsCalledForAGivenBackGesture(bool fullscreen)
    {
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();
        bool includingNestedNavigator = false;
        Action<Action> setState = null!;
        Dictionary<string, WidgetBuilder> routes = PushRoutes();
        routes["/b"] = _ => new Column(
            crossAxisAlignment: CrossAxisAlignment.Start,
            children:
            [
                new Text("page b"),
                new StatefulBuilder((_, localSetState) =>
                {
                    setState = action => localSetState(action);
                    return !includingNestedNavigator
                        ? new SizedBox(width: 0.0, height: 0.0)
                        : new Expanded(child: new Navigator(
                            initialRouteName: "b/nested",
                            onGenerateRoute: settings => new MaterialPageRoute(
                                builder: _ => new Material.Material(child: new Theme(
                                    ThemeWith(CreateBuilder(fullscreen)),
                                    new Column(children: [new Text("Nested route inside of page b")]))),
                                settings: settings)));
                }),
            ]);
        PushPageB(tester, fullscreen, new MaterialApp(
            theme: ThemeWith(CreateBuilder(fullscreen)),
            routes: routes));

        StartBackGesture();
        tester.Pump();
        ExpectTransitions(fullscreen, 1, 0);

        UpdateBackGesture(progress: 0.3);
        tester.PumpAndSettle();
        ExpectTransitions(fullscreen, 2, 0);
        double updated = tester.GetTopLeft(Find.Text("page b")).Dx;
        Assert.True(updated > 0.0);

        // In the middle of the gesture, add a nested Navigator that includes a new predictive back observer.
        setState(() => includingNestedNavigator = true);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("push"));
        Finds.OneWidget(Find.Text("page b"));
        Finds.OneWidget(Find.Text("Nested route inside of page b"));

        // The original observer still gets the gesture; the new route has not received a start event.
        UpdateBackGesture(x: 110.0);
        tester.PumpAndSettle();
        ExpectTransitions(fullscreen, 2, 1);
        Assert.True(tester.GetTopLeft(Find.Text("page b")).Dx > updated);

        CommitBackGesture();
        tester.PumpAndSettle();
        ExpectTransitions(fullscreen, 0, 1);
        Finds.OneWidget(Find.Text("push"));
        Finds.Nothing(Find.Text("page b"));
        Finds.Nothing(Find.Text("Nested route inside of page b"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TwoBackGesturesBackToBackDismissTwoRoutes(bool fullscreen)
    {
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();

        static WidgetBuilder Push(string label, string route) => context => new Material.Material(
            child: new TextButton(child: new Text(label), onPressed: () => Navigator.Of(context).PushNamed(route)));

        tester.PumpWidget(new MaterialApp(
            theme: ThemeWith(CreateBuilder(fullscreen)),
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/"] = Push("push b", "/b"),
                ["/b"] = Push("push c", "/c"),
                ["/c"] = _ => new Text("page c"),
            }));
        tester.Tap(Find.Text("push b"));
        tester.PumpAndSettle();
        tester.Tap(Find.Text("push c"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page c"));
        ExpectTransitions(fullscreen, 0, 1);

        StartBackGesture();
        tester.Pump();
        ExpectTransitions(fullscreen, 1, 0);
        UpdateBackGesture();
        tester.Pump();
        ExpectTransitions(fullscreen, 2, 0);
        CommitBackGesture();
        tester.Pump();
        // The predictive transitions still exist because the outgoing animation has not yet finished.
        ExpectTransitions(fullscreen, 2, 0);
        Finds.OneWidget(Find.Text("push c"));
        Finds.OneWidget(Find.Text("page c"));

        // Start another system pop gesture, before the first has finished animating out.
        StartBackGesture();
        tester.Pump();
        ExpectTransitions(fullscreen, 2, 0);
        UpdateBackGesture();
        tester.Pump();
        ExpectTransitions(fullscreen, 3, 0);
        CommitBackGesture();
        tester.PumpAndSettle();
        ExpectTransitions(fullscreen, 0, 1);
        Finds.OneWidget(Find.Text("push b"));
        Finds.Nothing(Find.Text("push c"));
        Finds.Nothing(Find.Text("page c"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void UsesDisplayCornerRadiiWhenAvailable(bool fullscreen)
    {
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();
        BorderRadius displayCornerRadii = BorderRadius.Circular(33.3);
        PushPageB(tester, fullscreen, new MaterialApp(
            theme: ThemeWith(CreateBuilder(fullscreen)),
            builder: (context, child) => new MediaQuery(
                MediaQuery.Of(context).ApplyDisplayCornerRadii(displayCornerRadii),
                child!),
            routes: PushRoutes()));
        Finds.Nothing(Find.ByType<ClipRRect>());

        StartBackGesture();
        tester.Pump();
        ExpectTransitions(fullscreen, 1, 0);
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is ClipRRect clip && Equals(clip.BorderRadius, displayCornerRadii)));
    }

    [Theory]
    [MemberData(
        nameof(PageTransitionsThemeDartParityTests.AllPlatforms),
        MemberType = typeof(PageTransitionsThemeDartParityTests))]
    public void UsesFallbackColor(TargetPlatform platform)
    {
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeWith(CreateBuilder(fullscreen: false, MaterialColors.Black)),
            routes: PushRoutes()));
        tester.Tap(Find.Text("push"));
        tester.Pump(Ms(400));
        Assert.Equal(MaterialColors.Black, tester.Widget<ColoredBox>(Find.ByType<ColoredBox>().Last).Color);
        tester.PumpAndSettle();
    }

    [Fact]
    public void FullscreenUsesFallbackColor()
    {
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeWith(CreateBuilder(fullscreen: true, MaterialColors.Black)),
            routes: PushRoutes()));
        ExpectTransitions(fullscreen: true, 0, 1);
        tester.Tap(Find.Text("push"));
        tester.Pump();
        tester.Pump(Ms(125));
        PageTransitionsThemeDartParityTests.AssertPaintsColor(tester, MaterialColors.Black, 0.596);
        tester.PumpAndSettle();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void PassesAllowSnapshottingToTheFallback(bool allowSnapshotting)
    {
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeWith(new PredictiveBackPageTransitionsBuilder(allowSnapshotting: allowSnapshotting)),
            onGenerateRoute: settings => new MaterialPageRoute(builder: _ => new Material.Material(
                child: new Text(settings.Name == "/" ? "Page 1" : "Page 2")))));
        TimeSpan partway = Ms(FadeForwardsPageTransitionsBuilder.TransitionMilliseconds / 10);

        _ = NavigatorOf(tester).PushNamed("/2");
        tester.Pump();
        tester.Pump(partway);
        Finds.Widgets(Transition<FadeForwardsPageTransition>());
        Assert.Equal(allowSnapshotting, IsSnapshotting(tester, "Page 1"));
        Assert.Equal(allowSnapshotting, IsSnapshotting(tester, "Page 2"));
        tester.PumpAndSettle();

        NavigatorOf(tester).Pop();
        tester.Pump();
        tester.Pump(partway);
        Assert.Equal(allowSnapshotting, IsSnapshotting(tester, "Page 2"));
        Assert.Equal(allowSnapshotting, IsSnapshotting(tester, "Page 1"));
        tester.PumpAndSettle();
    }
}
