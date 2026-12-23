using Plumix.Cupertino;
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

// Dart parity source: cupertino_ui/test/route_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoRouteUpstreamDartParityTests : UpstreamDartTestBase
{
    private MockNavigatorObserver _navigatorObserver = null!;

    private void SetUp1()
    {
        _navigatorObserver = new MockNavigatorObserver();
    }

    [Fact(DisplayName = "positioning with anchorPoint")]
    public void PositioningWithAnchorPoint()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(
            builder: (_, child) =>
            {
                return new MediaQuery(
                    data: new MediaQueryData(
                        Size: new Size(800, 600),
                        DisplayFeatures: [
                            new DisplayFeature(
                                Bounds: Rect.FromLTRB(390, 0, 410, 600),
                                Type: DisplayFeatureType.Hinge,
                                State: DisplayFeatureState.Unknown)
                        ]),
                    child: child!);
            },
            home: new Center(child: new Text("Test"))));
        BuildContext context = tester.Element(Find.Text("Test"));

        CupertinoDialogs.ShowCupertinoDialog<object?>(
            context: context,
            builder: _ =>
            {
                return new Placeholder();
            },
            anchorPoint: new Offset(1000, 0));
        tester.PumpAndSettle();

        // Should take the right side of the screen
        Assert.Equal(new Offset(410.0, 0.0), tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Offset(800.0, 600.0), tester.GetBottomRight(Find.ByType<Placeholder>()));
    }

    [Fact(DisplayName = "positioning with Directionality")]
    public void PositioningWithDirectionality()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(
            builder: (_, child) =>
            {
                return new MediaQuery(
                    data: new MediaQueryData(
                        Size: new Size(800, 600),
                        DisplayFeatures: [
                            new DisplayFeature(
                                Bounds: Rect.FromLTRB(390, 0, 410, 600),
                                Type: DisplayFeatureType.Hinge,
                                State: DisplayFeatureState.Unknown)
                        ]),
                    child: new Directionality(textDirection: TextDirection.Rtl, child: child!));
            },
            home: new Center(child: new Text("Test"))));
        BuildContext context = tester.Element(Find.Text("Test"));

        CupertinoDialogs.ShowCupertinoDialog<object?>(
            context: context,
            builder: _ =>
            {
                return new Placeholder();
            });
        tester.PumpAndSettle();

        // Since this is RTL, it should place the dialog on the right screen
        Assert.Equal(new Offset(410.0, 0.0), tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Offset(800.0, 600.0), tester.GetBottomRight(Find.ByType<Placeholder>()));
    }

    [Fact(DisplayName = "positioning by default")]
    public void PositioningByDefault()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(
            builder: (_, child) =>
            {
                return new MediaQuery(
                    data: new MediaQueryData(
                        Size: new Size(800, 600),
                        DisplayFeatures: [
                            new DisplayFeature(
                                Bounds: Rect.FromLTRB(390, 0, 410, 600),
                                Type: DisplayFeatureType.Hinge,
                                State: DisplayFeatureState.Unknown)
                        ]),
                    child: child!);
            },
            home: new Center(child: new Text("Test"))));
        BuildContext context = tester.Element(Find.Text("Test"));

        CupertinoDialogs.ShowCupertinoDialog<object?>(
            context: context,
            builder: _ =>
            {
                return new Placeholder();
            });
        tester.PumpAndSettle();

        // By default it should place the dialog on the left screen
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Offset(390.0, 600.0), tester.GetBottomRight(Find.ByType<Placeholder>()));
    }

    [Fact(DisplayName = "positioning using anchorPoint")]
    public void PositioningUsingAnchorPoint()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(
            builder: (_, child) =>
            {
                return new MediaQuery(
                    data: new MediaQueryData(
                        Size: new Size(800, 600),
                        DisplayFeatures: [
                            new DisplayFeature(
                                Bounds: Rect.FromLTRB(390, 0, 410, 600),
                                Type: DisplayFeatureType.Hinge,
                                State: DisplayFeatureState.Unknown)
                        ]),
                    child: child!);
            },
            home: new Center(child: new Text("Test"))));

        BuildContext context = tester.Element(Find.Text("Test"));
        CupertinoDialogs.ShowCupertinoModalPopup<object?>(
            context: context,
            builder: _ =>
            {
                return new Placeholder();
            },
            anchorPoint: new Offset(1000, 0));
        tester.PumpAndSettle();

        // Should take the right side of the screen
        Assert.Equal(410.0, tester.GetTopLeft(Find.ByType<Placeholder>()).Dx);
        Assert.Equal(800.0, tester.GetBottomRight(Find.ByType<Placeholder>()).Dx);
    }

    [Fact(DisplayName = "positioning using Directionality")]
    public void PositioningUsingDirectionality()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(
            builder: (_, child) =>
            {
                return new MediaQuery(
                    data: new MediaQueryData(
                        Size: new Size(800, 600),
                        DisplayFeatures: [
                            new DisplayFeature(
                                Bounds: Rect.FromLTRB(390, 0, 410, 600),
                                Type: DisplayFeatureType.Hinge,
                                State: DisplayFeatureState.Unknown)
                        ]),
                    child: new Directionality(textDirection: TextDirection.Rtl, child: child!));
            },
            home: new Center(child: new Text("Test"))));

        BuildContext context = tester.Element(Find.Text("Test"));
        CupertinoDialogs.ShowCupertinoModalPopup<object?>(
            context: context,
            builder: _ =>
            {
                return new Placeholder();
            });
        tester.PumpAndSettle();

        // This is RTL, so it should place the dialog on the right screen
        Assert.Equal(410.0, tester.GetTopLeft(Find.ByType<Placeholder>()).Dx);
        Assert.Equal(800.0, tester.GetBottomRight(Find.ByType<Placeholder>()).Dx);
    }

    [Fact(DisplayName = "default positioning")]
    public void DefaultPositioning()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(
            builder: (_, child) =>
            {
                return new MediaQuery(
                    data: new MediaQueryData(
                        Size: new Size(800, 600),
                        DisplayFeatures: [
                            new DisplayFeature(
                                Bounds: Rect.FromLTRB(390, 0, 410, 600),
                                Type: DisplayFeatureType.Hinge,
                                State: DisplayFeatureState.Unknown)
                        ]),
                    child: child!);
            },
            home: new Center(child: new Text("Test"))));

        BuildContext context = tester.Element(Find.Text("Test"));
        CupertinoDialogs.ShowCupertinoModalPopup<object?>(
            context: context,
            builder: _ =>
            {
                return new Placeholder();
            });
        tester.PumpAndSettle();

        // By default it should place the dialog on the left screen
        Assert.Equal(0.0, tester.GetTopLeft(Find.ByType<Placeholder>()).Dx);
        Assert.Equal(390.0, tester.GetBottomRight(Find.ByType<Placeholder>()).Dx);
    }

    [Fact(DisplayName = "Fullscreen route does not leak CurveAnimation")]
    public void FullscreenRouteDoesNotLeakCurveAnimation()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Builder(builder: context =>
        {
            return new CupertinoButton(
                child: new Text("Button"),
                onPressed: () =>
                {
                    Navigator.Push(
                        context,
                        new CupertinoPageRoute<object?>(
                            fullscreenDialog: true,
                            builder: context =>
                            {
                                return new Column(children: [
                                    new Placeholder(),
                                    new CupertinoButton(
                                        child: new Text("Close"),
                                        onPressed: () =>
                                        {
                                            Navigator.Pop(context);
                                        })
                                ]);
                            }));
                });
        })));

        // Enter animation.
        tester.Tap(Find.Text("Button"));
        tester.Pump();

        tester.Pump(Ms(400));

        // Exit animation
        tester.Tap(Find.Text("Close"));
        tester.Pump();

        tester.Pump(Ms(400));
    }

    [Fact(DisplayName = "CupertinoModalPopupRoute does not leak CurveAnimation")]
    public void CupertinoModalPopupRouteDoesNotLeakCurveAnimation()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Navigator(onGenerateRoute: _ =>
        {
            return new PageRouteBuilder(pageBuilder: (context, _, _) =>
            {
                return new GestureDetector(
                    onTap: () =>
                    {
                        CupertinoDialogs.ShowCupertinoModalPopup<object?>(
                            context: context,
                            semanticsDismissible: true,
                            builder: _ => new SizedBox());
                    },
                    child: new Text("tap"));
            });
        })));

        // Push the route.
        tester.Tap(Find.Text("tap"));
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "CupertinoDialogRoute does not leak CurveAnimation")]
    public void CupertinoDialogRouteDoesNotLeakCurveAnimation()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Navigator(onGenerateRoute: _ =>
        {
            return new PageRouteBuilder(pageBuilder: (context, _, _) =>
            {
                return new GestureDetector(
                    onTap: () =>
                    {
                        CupertinoDialogs.ShowCupertinoDialog<object?>(
                            context: context,
                            useRootNavigator: false,
                            builder: _ => new SizedBox());
                    },
                    child: new Text("tap"));
            });
        })));

        // Open the dialog.
        tester.Tap(Find.Text("tap"));
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "has correct transitionDuration of 500ms")]
    public void HasCorrectTransitionDurationOf500ms()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var builder = new CupertinoPageTransitionsBuilder();

        // CupertinoRouteTransitionMixin.kTransitionDuration is 500ms
        Assert.Equal(Ms(500), builder.TransitionDuration);
    }

    [Fact(DisplayName = "has delegatedTransition")]
    public void HasDelegatedTransition()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var builder = new CupertinoPageTransitionsBuilder();

        Assert.NotNull(builder.DelegatedTransition);
        Assert.Equal(CupertinoPageTransition.DelegatedTransition, builder.DelegatedTransition);
    }

    private sealed class MockNavigatorObserver : NavigatorObserver
    {
        public List<NavigatorInvocation> Invocations { get; } = [];

        public override void DidStartUserGesture(Route route, Route? previousRoute)
        {
            Invocations.Add(NavigatorInvocation.DidStartUserGesture);
        }

        public override void DidPop(Route route, Route? previousRoute)
        {
            Invocations.Add(NavigatorInvocation.DidPop);
        }

        public override void DidPush(Route route, Route? previousRoute)
        {
            Invocations.Add(NavigatorInvocation.DidPush);
        }

        public override void DidStopUserGesture()
        {
            Invocations.Add(NavigatorInvocation.DidStopUserGesture);
        }
    }

    private enum NavigatorInvocation
    {
        DidStartUserGesture,
        DidPop,
        DidPush,
        DidStopUserGesture,
    }

    private sealed class TestPageUpdate : StatefulWidget
    {
        public TestPageUpdate()
        {
        }

        public override State CreateState() => new TestPageUpdateState();
    }

    private sealed class TestPageUpdateState : State<TestPageUpdate>
    {
        public bool UpdatePages { get; set; } = false;

        public override Widget Build(BuildContext context)
        {
            var navKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
#pragma warning disable CS0618 // The upstream test uses the deprecated onPopPage.
            return new CupertinoApp(home: new Navigator(
                key: navKey,
                pages: UpdatePages
                    ? [
                        new CupertinoPage<object?>(name: "/home", child: new Text("home")),
                        new CupertinoPage<object?>(name: "/home/new", child: new Text("New page"))
                    ]
                    : [
                        new CupertinoPage<object?>(name: "/home", child: new Text("home")),
                        new CupertinoPage<object?>(name: "/home/old", child: BuildMainPage())
                    ],
                onPopPage: (_, _) =>
                {
                    return false;
                }));
        }

        public Widget BuildMainPage()
        {
            return new CupertinoPageScaffold(child: new Center(child: new Column(
                mainAxisAlignment: MainAxisAlignment.Center,
                children: [
                    new Text("Main"),
                    new CupertinoButton(
                        onPressed: () =>
                        {
                            _ = new Timer(TimeSpan.FromSeconds(2), () =>
                                {
                                    SetState(() =>
                                    {
                                        UpdatePages = true;
                                    });
                                });
                        },
                        child: new Text("Update Pages"))
                ])));
#pragma warning restore CS0618
        }
    }

    private sealed class TestPostRouteCancel : StatefulWidget
    {
        public TestPostRouteCancel()
        {
        }

        public override State CreateState() => new TestPostRouteCancelState();
    }

    private sealed class TestPostRouteCancelState : State<TestPostRouteCancel>
    {
        public int Counter { get; set; } = 0;

        private Widget BuildHome(BuildContext context)
        {
            return new Center(child: new CupertinoButton(
                child: new Text($"PointerCancelEvents: {Counter}"),
                onPressed: () => Navigator.PushNamed(context, "sub")));
        }

        private Widget BuildSub(BuildContext context)
        {
            return new Listener(
                onPointerDown: pointerEvent =>
                {
                    _ = new Timer(TimeSpan.FromSeconds(1), () =>
                    {
                        Navigator.Pop(context);
                    });
                },
                onPointerCancel: _ =>
                {
                    SetState(() =>
                    {
                        Counter += 1;
                    });
                },
                child: new Center(child: new Text("Hold", style: new TextStyle(Color: CupertinoColors.ActiveBlue))));
        }

        public override Widget Build(BuildContext context)
        {
            return new CupertinoApp(
                initialRoute: "home",
                onGenerateRoute: settings => new CupertinoPageRoute<object?>(
                    settings: settings,
                    builder: context => settings.Name switch
                    {
                        "home" => BuildHome(context),
                        "sub" => BuildSub(context),
                        _ => throw new NotImplementedException(),
                    }));
        }
    }
}
