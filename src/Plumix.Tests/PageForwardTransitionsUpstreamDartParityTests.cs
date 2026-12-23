using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/page_forward_transitions_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PageForwardTransitionsUpstreamDartParityTests
{
    private TimeSpan _kTwoTenthsOfTheTransitionDuration = TimeSpan.FromMilliseconds(30);

    private TimeSpan _kFourTenthsOfTheTransitionDuration = TimeSpan.FromMilliseconds(60);

    [Fact(DisplayName = "Check onstage/offstage handling around transitions")]
    public void CheckOnstageOffstageHandlingAroundTransitions()
    {
        using var tester = new FrameworkDartTester();
        var insideKey = new LabeledGlobalKey<State>(null);
        var heroController = new HeroController();
        tester.AddTearDown(() => heroController.Dispose());

        string BuildState(bool skipOffstage = true)
        {
            string result = "";
            if (tester.Any(Find.Text("A", skipOffstage: skipOffstage)))
            {
                result += "A";
            }
            if (tester.Any(Find.Text("B", skipOffstage: skipOffstage)))
            {
                result += "B";
            }
            if (tester.Any(Find.Text("C", skipOffstage: skipOffstage)))
            {
                result += "C";
            }
            if (tester.Any(Find.Text("D", skipOffstage: skipOffstage)))
            {
                result += "D";
            }
            if (tester.Any(Find.Text("E", skipOffstage: skipOffstage)))
            {
                result += "E";
            }
            if (tester.Any(Find.Text("F", skipOffstage: skipOffstage)))
            {
                result += "F";
            }
            if (tester.Any(Find.Text("G", skipOffstage: skipOffstage)))
            {
                result += "G";
            }
            return result;
        }

        tester.PumpWidget(new TestWidgetsApp(
            initialRoute: "/",
            builder: (context, child) => new HeroControllerScope(controller: heroController, child: child!),
            onGenerateRoute: settings =>
            {
                switch (settings.Name)
                {
                    case "/":
                    {
                        return new TestRoute(
                            settings: settings,
                            child: new Builder(
                                key: insideKey,
                                builder: context =>
                                {
                                    var route = (PageRoute)ModalRoute.Of(context)!;
                                    return new Column(
                                        children:
                                        [
                                            new TestTransition(
                                                childFirstHalf: new Text("A"),
                                                childSecondHalf: new Text("B"),
                                                animation: route.Animation!),
                                            new TestTransition(
                                                childFirstHalf: new Text("C"),
                                                childSecondHalf: new Text("D"),
                                                animation: route.SecondaryAnimation!),
                                        ]);
                                }));
                    }
                    case "/2":
                    {
                        return new TestRoute(settings: settings, child: new Text("E"));
                    }
                    case "/3":
                    {
                        return new TestRoute(settings: settings, child: new Text("F"));
                    }
                    case "/4":
                    {
                        return new TestRoute(settings: settings, child: new Text("G"));
                    }
                }
                return null;
            }));

        NavigatorState navigator = insideKey.CurrentContext!.FindAncestorStateOfType<NavigatorState>()!;

        Assert.Equal("BC", BuildState());
        // transition ->1 is at 1.0
        navigator.PushNamed("/2");
        Assert.Equal("BC", BuildState());
        // transition 1->2 is not yet built
        tester.Pump();
        Assert.Equal("BC", BuildState());
        // transition 1->2 is at 0.0
        Assert.Equal("BCE", BuildState(skipOffstage: false));
        // E is offstage
        tester.Pump(_kFourTenthsOfTheTransitionDuration);
        Assert.Equal("BCE", BuildState());
        // transition 1->2 is at 0.4
        tester.Pump(_kFourTenthsOfTheTransitionDuration);
        Assert.Equal("BDE", BuildState());
        // transition 1->2 is at 0.8
        tester.Pump(_kFourTenthsOfTheTransitionDuration);
        Assert.Equal("E", BuildState());
        // transition 1->2 is at 1.0
        Assert.Equal("E", BuildState(skipOffstage: false));
        // B and C are gone, the route is inactive with maintainState=false
        navigator.Pop();
        Assert.Equal("E", BuildState());
        // transition 1<-2 is at 1.0, just reversed
        tester.Pump();
        tester.Pump();

        Assert.Equal("BDE", BuildState());
        // transition 1<-2 is at 1.0
        tester.Pump(_kFourTenthsOfTheTransitionDuration);
        Assert.Equal("BDE", BuildState());
        // transition 1<-2 is at 0.6
        navigator.PushNamed("/3");
        Assert.Equal("BDE", BuildState());
        // transition 1<-2 is at 0.6
        tester.Pump();
        Assert.Equal("BDE", BuildState());
        // transition 1<-2 is at 0.6, 1->3 is at 0.0
        Assert.Equal("BDEF", BuildState(skipOffstage: false));
        // F is offstage since we're at 0.0
        tester.Pump(_kFourTenthsOfTheTransitionDuration);
        Assert.Equal("BCEF", BuildState());
        // transition 1<-2 is at 0.2, 1->3 is at 0.4
        Assert.Equal("BCEF", BuildState(skipOffstage: false));
        // nothing secret going on here
        tester.Pump(_kFourTenthsOfTheTransitionDuration);
        Assert.Equal("BDF", BuildState());
        // transition 1<-2 is done, 1->3 is at 0.8
        navigator.Pop();
        Assert.Equal("BDF", BuildState());
        // transition 1<-3 is at 0.8, just reversed
        tester.Pump();
        Assert.Equal("BDF", BuildState());
        // transition 1<-3 is at 0.8
        tester.Pump(_kTwoTenthsOfTheTransitionDuration);
        // notice that dT=0.2 here, not 0.4
        Assert.Equal("BDF", BuildState());
        // transition 1<-3 is at 0.6
        tester.Pump(_kFourTenthsOfTheTransitionDuration);
        Assert.Equal("BCF", BuildState());
        // transition 1<-3 is at 0.2
        navigator.PushNamed("/4");
        Assert.Equal("BCF", BuildState());
        // transition 1<-3 is at 0.2, 1->4 is not yet built
        tester.Pump();
        Assert.Equal("BCF", BuildState());
        // transition 1<-3 is at 0.2, 1->4 is at 0.0
        Assert.Equal("BCFG", BuildState(skipOffstage: false));
        // G is offstage
        tester.Pump(_kFourTenthsOfTheTransitionDuration);
        Assert.Equal("BCG", BuildState());
        // transition 1<-3 is done, 1->4 is at 0.4
        tester.Pump(_kFourTenthsOfTheTransitionDuration);
        Assert.Equal("BDG", BuildState());
        // transition 1->4 is at 0.8
        tester.Pump(_kFourTenthsOfTheTransitionDuration);
        Assert.Equal("G", BuildState());
        // transition 1->4 is done
        Assert.Equal("G", BuildState(skipOffstage: false));
    }

    [Fact(DisplayName = "Check onstage/offstage handling of barriers around transitions")]
    public void CheckOnstageOffstageHandlingOfBarriersAroundTransitions()
    {
        using var tester = new FrameworkDartTester();
        var heroController = new HeroController();
        tester.AddTearDown(() => heroController.Dispose());
        tester.PumpWidget(new TestWidgetsApp(
            initialRoute: "/",
            builder: (context, child) => new HeroControllerScope(controller: heroController, child: child!),
            onGenerateRoute: settings => settings.Name switch
            {
                "/" => new TestRoute(settings: settings, child: new Text("A")),
                "/1" => new TestRoute(settings: settings, barrierColor: new Color(0xFFFFFF00), child: new Text("B")),
                _ => null,
            }));
        Finds.OneWidget(Find.ByType<ModalBarrier>());

        tester.State<NavigatorState>(Find.ByType<Navigator>()).PushNamed("/1");
        Finds.OneWidget(Find.ByType<ModalBarrier>());

        tester.Pump();
        Finds.NWidgets(Find.ByType<ModalBarrier>(), 2);
        Assert.Null(tester.Widget<ModalBarrier>(Find.ByType<ModalBarrier>().First).Color);
        Assert.Null(tester.Widget<ModalBarrier>(Find.ByType<ModalBarrier>().Last).Color);

        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.ByType<ModalBarrier>());
        Assert.Equal(new Color(0xFFFFFF00), tester.Widget<ModalBarrier>(Find.ByType<ModalBarrier>()).Color);
    }

    private sealed class TestTransition : AnimatedWidget
    {
        public Widget ChildFirstHalf { get; }

        public Widget ChildSecondHalf { get; }

        public TestTransition(
            Widget childFirstHalf,
            Widget childSecondHalf,
            Animation<double> animation,
            Key? key = null) : base(listenable: animation, key: key)
        {
            ChildFirstHalf = childFirstHalf;
            ChildSecondHalf = childSecondHalf;
        }

        public override Widget Build(BuildContext context)
        {
            var animation = (Animation<double>)Listenable;
            if (animation.Value >= 0.5)
            {
                return ChildSecondHalf;
            }
            return ChildFirstHalf;
        }
    }

    private sealed class TestRoute : PageRoute
    {
        public Widget Child { get; }

        public override Color? BarrierColor { get; }

        public TestRoute(Widget child, RouteSettings settings, Color? barrierColor = null) : base(settings: settings)
        {
            Child = child;
            BarrierColor = barrierColor;
        }

        public override TimeSpan TransitionDuration => TimeSpan.FromMilliseconds(150);

        public override string? BarrierLabel => null;

        public override bool MaintainState => false;

        public override Widget BuildPage(BuildContext context)
        {
            return Child;
        }
    }
}
