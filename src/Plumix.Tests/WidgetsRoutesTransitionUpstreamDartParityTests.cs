using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/routes_transition_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class WidgetsRoutesTransitionUpstreamDartParityTests
{
    [Fact(DisplayName = "navigating with transitions of different lengths")]
    public void NavigatingWithTransitionsOfDifferentLengths()
    {
        using var tester = new FrameworkDartTester();
        var observer = new TransitionDurationObserver();

        tester.PumpWidget(new MaterialApp(
            navigatorObservers: [observer],
            onGenerateRoute: settings => settings.Name switch
            {
                "/" =>
                    new MaterialPageRoute<object?>(builder: context => new Scaffold(body: new Center(child: new Column(
                    children:
                    [
                        new Text("Page 1"),
                        new TextButton(onPressed: () => Navigator.PushNamed(context, "/2"), child: new Text("Next")),
                    ])))),
                "/2" => new TestTransitionRoute<object?>(
                    transitionDurationOverride: TimeSpan.FromMilliseconds(456),
                    reverseTransitionDurationOverride: TimeSpan.FromMilliseconds(567),
                    pageTransitionsBuilder: new ZoomPageTransitionsBuilder(),
                    builder: context => new Scaffold(body: new Center(child: new Column(
                        children:
                        [
                            new Text("Page 2"),
                            new TextButton(
                                onPressed: () => Navigator.PushNamed(context, "/3"),
                                child: new Text("Next")),
                            new TextButton(onPressed: () => Navigator.Pop(context), child: new Text("Back")),
                        ])))),
                "/3" => new TestTransitionRoute<object?>(
                    pageTransitionsBuilder: new FadeForwardsPageTransitionsBuilder(),
                    builder: context => new Scaffold(body: new Center(child: new Column(
                        children:
                        [
                            new Text("Page 3"),
                            new TextButton(onPressed: () => Navigator.Pop(context), child: new Text("Back")),
                        ])))),
                _ => throw new Exception("Invalid route."),
            }));

        Finds.OneWidget(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 2"));
        Finds.Nothing(Find.Text("Page 3"));

        tester.Tap(Find.Text("Next"));

        observer.PumpPastTransition(tester);

        Finds.Nothing(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 2"));
        Finds.Nothing(Find.Text("Page 3"));

        tester.Tap(Find.Text("Next"));

        observer.PumpPastTransition(tester);

        Finds.Nothing(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 2"));
        Finds.OneWidget(Find.Text("Page 3"));

        tester.Tap(Find.Text("Back"));

        observer.PumpPastTransition(tester);

        Finds.Nothing(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 2"));
        Finds.Nothing(Find.Text("Page 3"));

        tester.Tap(Find.Text("Back"));

        observer.PumpPastTransition(tester);

        Finds.OneWidget(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 2"));
        Finds.Nothing(Find.Text("Page 3"));
    }

    private sealed class TestTransitionRoute<T> : MaterialPageRoute<T>
    {
        public PageTransitionsBuilder PageTransitionsBuilder { get; }

        public TimeSpan? TransitionDurationOverride { get; }

        public TimeSpan? ReverseTransitionDurationOverride { get; }

        public TestTransitionRoute(
            WidgetBuilder builder,
            PageTransitionsBuilder pageTransitionsBuilder,
            TimeSpan? transitionDurationOverride = null,
            TimeSpan? reverseTransitionDurationOverride = null) : base(builder: builder)
        {
            PageTransitionsBuilder = pageTransitionsBuilder;
            TransitionDurationOverride = transitionDurationOverride;
            ReverseTransitionDurationOverride = reverseTransitionDurationOverride;
        }

        public override Widget BuildTransitions(
            BuildContext context,
            Animation<double> animation,
            Animation<double> secondaryAnimation,
            Widget child)
        {
            return PageTransitionsBuilder.BuildTransitions(this, context, animation, secondaryAnimation, child);
        }

        public override TimeSpan TransitionDuration => TransitionDurationOverride
            ?? PageTransitionsBuilder.TransitionDuration;

        public override TimeSpan ReverseTransitionDuration => ReverseTransitionDurationOverride
            ?? PageTransitionsBuilder.ReverseTransitionDuration;
    }
}
