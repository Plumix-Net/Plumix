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

// Dart parity source: material_ui/test/will_pop_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class WillPopUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ModalRoute scopedWillPopupCallback can inhibit back button")]
    public void ModalRouteScopedWillPopupCallbackCanInhibitBackButton()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(title: new Text("Home")),
            body: new Builder(builder: context =>
            {
                return new Center(child: new TextButton(
                    child: new Text("X"),
                    onPressed: () =>
                    {
                        MaterialDialogs.ShowDialog<object?>(context: context, builder: _ => new SamplePage());
                    }));
            }))));

        Finds.Nothing(Find.ByTooltip("Back"));
        Finds.Nothing(Find.Text("Sample Page"));

        tester.Tap(Find.Text("X"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Finds.OneWidget(Find.Text("Sample Page"));

        WillPopValue = false;
        tester.Tap(Find.ByTooltip("Back"));
        tester.Pump();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("Sample Page"));

        // Use didPopRoute() to simulate the system back button. Check that
        // didPopRoute() indicates that the notification was handled.
        var widgetsAppState = (WidgetsBindingObserver)tester.State<State>(Find.ByType<WidgetsApp>());
        Assert.True(Await(widgetsAppState.DidPopRoute()));
        Finds.OneWidget(Find.Text("Sample Page"));

        WillPopValue = true;
        tester.Tap(Find.ByTooltip("Back"));
        tester.Pump();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("Sample Page"));
    }

    [Fact(DisplayName = "willPop will only pop if the callback returns true")]
    public void WillPopWillOnlyPopIfTheCallbackReturnsTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame()
        {
            return new MaterialApp(home: new Scaffold(
                appBar: new AppBar(title: new Text("Home")),
                body: new Builder(builder: context =>
                {
                    return new Center(child: new TextButton(
                        child: new Text("X"),
                        onPressed: () =>
                        {
                            Navigator.Of(context).Push(new MaterialPageRoute<object?>(builder: _ =>
                            {
                                return new SampleForm(callback: () => Task.FromResult(WillPopValue));
                            }));
                        }));
                })));
        }

        tester.PumpWidget(BuildFrame());
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Sample Form"));

        // Should pop if callback returns true
        WillPopValue = true;
        tester.Tap(Find.ByTooltip("Back"));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Sample Form"));
    }

    [Fact(DisplayName = "Form.willPop can inhibit back button")]
    public void FormWillPopCanInhibitBackButton()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame()
        {
            return new MaterialApp(home: new Scaffold(
                appBar: new AppBar(title: new Text("Home")),
                body: new Builder(builder: context =>
                {
                    return new Center(child: new TextButton(
                        child: new Text("X"),
                        onPressed: () =>
                        {
                            Navigator.Of(context).Push(new MaterialPageRoute<object?>(builder: _ =>
                            {
                                return new SampleForm(callback: () => Task.FromResult(WillPopValue));
                            }));
                        }));
                })));
        }

        tester.PumpWidget(BuildFrame());

        tester.Tap(Find.Text("X"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Finds.OneWidget(Find.Text("Sample Form"));

        WillPopValue = false;
        WillPopCount = 0;
        tester.Tap(Find.ByTooltip("Back"));
        tester.Pump(); // Start the pop "back" operation.
        tester.Pump(); // Complete the willPop() Future.
        tester.Pump(TimeSpan.FromSeconds(1)); // Wait until it has finished.
        Finds.OneWidget(Find.Text("Sample Form"));
        Assert.Equal(1, WillPopCount);

        WillPopValue = true;
        WillPopCount = 0;
        tester.Tap(Find.ByTooltip("Back"));
        tester.Pump(); // Start the pop "back" operation.
        tester.Pump(); // Complete the willPop() Future.
        tester.Pump(TimeSpan.FromSeconds(1)); // Wait until it has finished.
        Finds.Nothing(Find.Text("Sample Form"));
        Assert.Equal(1, WillPopCount);
    }

    [Fact(DisplayName = "Form.willPop callbacks do not accumulate")]
    public void FormWillPopCallbacksDoNotAccumulate()
    {
        using FrameworkDartTester tester = CreateTester();
        async Task<bool> ShowYesNoAlert(BuildContext context)
        {
            return await MaterialDialogs.ShowDialog<bool>(
                context: context,
                builder: context =>
                {
                    return new AlertDialog(actions: [
                        new TextButton(
                            child: new Text("YES"),
                            onPressed: () =>
                            {
                                Navigator.Of(context).Pop(true);
                            }),
                        new TextButton(
                            child: new Text("NO"),
                            onPressed: () =>
                            {
                                Navigator.Of(context).Pop(false);
                            })
                    ]);
                });
        }

        Widget BuildFrame()
        {
            return new MaterialApp(home: new Scaffold(
                appBar: new AppBar(title: new Text("Home")),
                body: new Builder(builder: context =>
                {
                    return new Center(child: new TextButton(
                        child: new Text("X"),
                        onPressed: () =>
                        {
                            Navigator.Of(context).Push(new MaterialPageRoute<object?>(builder: context =>
                            {
                                return new SampleForm(callback: () => ShowYesNoAlert(context));
                            }));
                        }));
                })));
        }

        tester.PumpWidget(BuildFrame());

        tester.Tap(Find.Text("X"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Finds.OneWidget(Find.Text("Sample Form"));

        // Press the Scaffold's back button. This causes the willPop callback
        // to run, which shows the YES/NO Alert Dialog. Veto the back operation
        // by pressing the Alert's NO button.
        tester.Tap(Find.ByTooltip("Back"));
        tester.Pump(); // Start the pop "back" operation.
        tester.Pump(); // Call willPop which will show an Alert.
        tester.Tap(Find.Text("NO"));
        tester.Pump(); // Start the dismiss animation.
        tester.Pump(); // Resolve the willPop callback.
        tester.Pump(TimeSpan.FromSeconds(1)); // Wait until it has finished.
        Finds.OneWidget(Find.Text("Sample Form"));

        // Do it again.
        // Each time the Alert is shown and dismissed the FormState's
        // didChangeDependencies() method runs. We're making sure that the
        // didChangeDependencies() method doesn't add an extra willPop callback.
        tester.Tap(Find.ByTooltip("Back"));
        tester.Pump(); // Start the pop "back" operation.
        tester.Pump(); // Call willPop which will show an Alert.
        tester.Tap(Find.Text("NO"));
        tester.Pump(); // Start the dismiss animation.
        tester.Pump(); // Resolve the willPop callback.
        tester.Pump(TimeSpan.FromSeconds(1)); // Wait until it has finished.
        Finds.OneWidget(Find.Text("Sample Form"));

        // This time really dismiss the SampleForm by pressing the Alert's
        // YES button.
        tester.Tap(Find.ByTooltip("Back"));
        tester.Pump(); // Start the pop "back" operation.
        tester.Pump(); // Call willPop which will show an Alert.
        tester.Tap(Find.Text("YES"));
        tester.Pump(); // Start the dismiss animation.
        tester.Pump(); // Resolve the willPop callback.
        tester.Pump(TimeSpan.FromSeconds(1)); // Wait until it has finished.
        Finds.Nothing(Find.Text("Sample Form"));
    }

    [Fact(DisplayName = "Route.scopedWillPop callbacks do not accumulate")]
    public void RouteScopedWillPopCallbacksDoNotAccumulate()
    {
        using FrameworkDartTester tester = CreateTester();
        StateSetter contentsSetState = null!; // call this to rebuild the route's SampleForm contents
        bool contentsEmpty = false; // when true, don't include the SampleForm in the route

        var route = new TestPageRoute<object?>(builder: _ =>
        {
            return new StatefulBuilder(builder: (_, setState) =>
            {
                contentsSetState = setState;
                return contentsEmpty ? new Container() : new SampleForm(
                    key: new UniqueKey(),
                    callback: () => Task.FromResult(false));
            });
        });

        Widget BuildFrame()
        {
            return new MaterialApp(home: new Scaffold(
                appBar: new AppBar(title: new Text("Home")),
                body: new Builder(builder: context =>
                {
                    return new Center(child: new TextButton(
                        child: new Text("X"),
                        onPressed: () =>
                        {
                            Navigator.Of(context).Push(route);
                        }));
                })));
        }

        tester.PumpWidget(BuildFrame());

        tester.Tap(Find.Text("X"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Finds.OneWidget(Find.Text("Sample Form"));
        Assert.True(route.HasCallback);

        // Rebuild the route's SampleForm child an additional 3x for good measure.
        contentsSetState(() => { });
        tester.Pump();
        contentsSetState(() => { });
        tester.Pump();
        contentsSetState(() => { });
        tester.Pump();

        // Now build the route's contents without the sample form.
        contentsEmpty = true;
        contentsSetState(() => { });
        tester.Pump();

        Assert.False(route.HasCallback);
    }

    [Fact(DisplayName = "should handle new route if page moved from one navigator to another")]
    public void ShouldHandleNewRouteIfPageMovedFromOneNavigatorToAnother()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/89133
        StateSetter contentsSetState = null!;
        bool moveToAnotherNavigator = false;

        List<Page> pages = [
            new TestPage(
                key: new UniqueKey(),
                builder: _ =>
                {
                    return new WillPopScope(onWillPop: () => Task.FromResult(true), child: new Text("anchor"));
                })
        ];

        Widget BuildNavigator(Key? key, List<Page> pages)
        {
            return new Navigator(
                key: key,
                pages: pages,
                onPopPage: (route, result) =>
                {
                    return route.DidPop(result);
                });
        }

        Widget BuildFrame()
        {
            return new MaterialApp(home: new Scaffold(body: new StatefulBuilder(builder: (_, setState) =>
            {
                contentsSetState = setState;
                if (moveToAnotherNavigator)
                {
                    return BuildNavigator(new ValueKey<int>(1), pages);
                }
                return BuildNavigator(new ValueKey<int>(2), pages);
            })));
        }

        tester.PumpWidget(BuildFrame());
        tester.Pump();
        var route1 = ((TestPageRoute<object?>)ModalRoute.Of(tester.Element(Find.Text("anchor")))!);
        Assert.True(route1.HasCallback);
        moveToAnotherNavigator = true;
        contentsSetState(() => { });

        tester.Pump();
        var route2 = ((TestPageRoute<object?>)ModalRoute.Of(tester.Element(Find.Text("anchor")))!);

        Assert.False(route1.HasCallback);
        Assert.True(route2.HasCallback);
    }

    private static bool WillPopValue = false;

    private sealed class SamplePage : StatefulWidget
    {
        public SamplePage(Key? key = null) : base(key: key)
        {
        }

        public override SamplePageState CreateState() => new SamplePageState();
    }

    private sealed class SamplePageState : State<SamplePage>
    {
        private ModalRoute? _route;

        private Task<bool> Callback() => Task.FromResult(WillPopValue);

        public override void DidChangeDependencies()
        {
            base.DidChangeDependencies();
            _route?.RemoveScopedWillPopCallback(Callback);
            _route = ModalRoute.Of(Context);
            _route?.AddScopedWillPopCallback(Callback);
        }

        public override void Dispose()
        {
            base.Dispose();
            _route?.RemoveScopedWillPopCallback(Callback);
        }

        public override Widget Build(BuildContext context)
        {
            return new Scaffold(appBar: new AppBar(title: new Text("Sample Page")));
        }
    }

    private static int WillPopCount = 0;

    private sealed class SampleForm : StatelessWidget
    {
        public SampleForm(WillPopCallback callback, Key? key = null) : base(key: key)
        {
            Callback = callback;
        }

        public WillPopCallback Callback { get; }

        public override Widget Build(BuildContext context)
        {
            return new Scaffold(
                appBar: new AppBar(title: new Text("Sample Form")),
                body: SizedBox.Expand(child: new Form(
                    onWillPop: () =>
                    {
                        WillPopCount += 1;
                        return Callback();
                    },
                    child: new TextField())));
        }
    }

    private sealed class TestPageRoute<T> : MaterialPageRoute<T>
    {
        public TestPageRoute(
            WidgetBuilder builder,
            RouteSettings? settings = null) : base(settings: settings, builder: builder, maintainState: true)
        {
        }

        public bool HasCallback => base.HasScopedWillPopCallback;
    }

    private sealed record TestPage : Page
    {
        public TestPage(WidgetBuilder builder, LocalKey key) : base(key: key)
        {
            Builder = builder;
            _key = new LabeledGlobalKey<State>(null);
        }

        public WidgetBuilder Builder { get; }

        private readonly GlobalKey _key;

        public override Route CreateRoute(BuildContext context)
        {
            return new TestPageRoute<object?>(
                settings: this,
                builder: context =>
                {
                    // keep state during move to another location in tree
                    return new KeyedSubtree(key: _key, child: Builder(context));
                });
        }
    }
}
